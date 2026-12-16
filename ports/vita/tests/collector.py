"""Execute the linked NativeAOT collector on Cortex-A9, with modeled kernel/CRT services."""
from collections import Counter, deque
from unicorn import UC_HOOK_CODE
import sys
from struct import pack, unpack, iter_unpack
from arm import Arm, UC_ARM_REG_LR, UC_ARM_REG_PC, UC_ARM_REG_SP, UC_ARM_REG_R0, UC_ARM_REG_R1
from unicorn import UC_HOOK_MEM_INVALID

from threads import Threads

full = '--full' in sys.argv
package = sys.argv[2] if len(sys.argv) > 2 and not sys.argv[2].startswith('--') else None
arm = Arm(sys.argv[1], package, '--rebase' in sys.argv)
framebuffer = 0x90000000
cpu = arm.cpu
threads = arm.threads = Threads(arm) if full else None
blocks = {}
events = {}
mutexes = {}
conditions = {}
uid = 100
time = 0
high = 0x88000000
budget = 128 << 20
last = deque(maxlen=6)
heap = 0x84000000
cpu.mem_map(heap, 16 << 20)
cpu.mem_map(0x83000000, 4096)
# main() runs after the VitaSDK CRT has set up newlib's per-thread reent.
cpu.mem_write(0x83000000 + 137 * 4, pack('<I', arm.symbols['_impure_data']))


def where(addr):
    return max(((v, k) for k, v in arm.symbols.items() if v <= addr and not k.startswith('$')), default=(0, '??'))


def service(name, a, b, c, d):
    global uid, time, high, heap
    last.append((name, hex(a), hex(b), hex(c)))
    uid += 1
    if name == 'sceKernelGetModuleIdByAddr':
        assert any(start <= a < start + size for start, size in arm.segments)
        return 45
    elif name == 'sceKernelGetModuleInfo':
        assert a == 45 and cpu.mem_read(b, 4) == pack('<I', 0x1b8)
        cpu.mem_write(b + 92, b'app0:eboot.bin\0')
        for i, (start, size) in enumerate(arm.segments):
            cpu.mem_write(b + 348 + 24 * i, pack('<4I', 24, 5 if i == 0 else 6, start, size))
    elif name == 'sceKernelGetRandomNumber':
        assert 0 < b <= 64
        cpu.mem_write(a, bytes((i * 71 + uid) & 255 for i in range(b)))
    elif name == 'sceKernelGetCpuId':
        return 0
    elif name == 'sceKernelCreateThread':
        return threads.create(a, b, c, d)
    elif name == 'sceKernelStartThread':
        threads.start(a, b, c)
    elif name == 'sceKernelGetFreeMemorySize':
        free = budget - sum(size for _, size in blocks.values())
        cpu.mem_write(a, pack('<IIII', 16, free, 0, 0))
    elif name == 'sceKernelAllocMemBlock':
        if b == 0x09408060:
            assert c == 0x200000 and package
            cpu.mem_map(framebuffer, c)
            blocks[uid] = framebuffer, c
            return uid
        assert b == 0x0c20d060 and c % 4096 == 0
        align = unpack('<I', cpu.mem_read(d + 8, 4))[0] if d else 4096
        base = (high + align - 1) & -align
        assert base + c <= 0x88000000 + budget
        blocks[uid] = base, c
        high = base + c
        cpu.mem_map(base, c)
        return uid
    elif name == 'sceKernelGetMemBlockBase':
        cpu.mem_write(b, pack('<I', blocks[a][0]))
    elif name == 'sceKernelFreeMemBlock':
        cpu.mem_unmap(*blocks.pop(a))
    elif name == 'sceKernelLockLwMutex':
        mutexes[a] = mutexes.get(a, 0) + b
    elif name == 'sceKernelUnlockLwMutex':
        assert mutexes[a] >= b
        mutexes[a] -= b
    elif name == 'sceKernelCreateCond':
        assert c in mutexes
        conditions[uid] = c
        return uid
    elif name == 'sceKernelDeleteCond':
        del conditions[a]
    elif name == 'sceKernelSignalCond':
        assert mutexes[conditions[a]]
        if threads:
            threads.signal(a, {a: 1})
    elif name == 'sceKernelWaitCond':
        assert mutexes[conditions[a]]
        if b:
            return 0x80028005
        threads.wait(a, 0, 0)
    elif name == 'sceKernelCreateMutex':
        mutexes[uid] = c
        return uid
    elif name == 'sceKernelLockMutex':
        mutexes[a] += b
    elif name == 'sceKernelUnlockMutex':
        assert mutexes[a] >= b
        mutexes[a] -= b
    elif name == 'sceKernelDeleteMutex':
        assert mutexes.pop(a) == 0
    elif name == 'sceKernelCreateEventFlag':
        events[uid] = c
        return uid
    elif name == 'sceKernelDeleteEventFlag':
        del events[a]
    elif name == 'sceKernelSetEventFlag':
        events[a] |= b
        if threads:
            threads.signal(a, events)
    elif name in ('sceKernelWaitEventFlag', 'sceKernelPollEventFlag'):
        if not events[a] & b:
            if name == 'sceKernelPollEventFlag':
                return 0x800280e3
            if threads and not unpack('<I', cpu.mem_read(cpu.reg_read(UC_ARM_REG_SP), 4))[0]:
                threads.wait(a, c, d)
                return 0
            assert unpack('<I', cpu.mem_read(cpu.reg_read(UC_ARM_REG_SP), 4))[0], 'would block'
            return 0x80028005
        if d:
            cpu.mem_write(d, pack('<I', events[a]))
        if c & 2:
            events[a] = 0
    elif name == 'sceKernelGetProcessTimeWide':
        time += 10
        cpu.reg_write(UC_ARM_REG_R1, time >> 32)
        return time
    elif name == 'sceKernelDelayThread':
        time += a
    elif name == 'sceKernelGetThreadInfo':
        assert a in (10, 11) and cpu.mem_read(b, 4) == pack('<I', 128)
        if a == 11:
            cpu.mem_write(b + 8, b'.NET Finalizer\0')
            cpu.mem_write(b + 52, pack('<II', threads.stack, 0x40000))
        else:
            cpu.mem_write(b + 52, pack('<II', arm.stack, 0x100000))
    elif name == 'sceKernelGetThreadId':
        return threads.current if threads else 10
    elif name == 'sceKernelGetThreadCpuAffinityMask':
        return 0x70000
    elif name == 'sceDisplaySetFrameBuf':
        assert b == 1 and unpack('<6I', cpu.mem_read(a, 24)) == (24, framebuffer, 960, 0, 960, 544)
        calls[name] += 1
    elif name == 'sceDisplayWaitVblankStart':
        calls[name] += 1
    elif name == 'sceCtrlPeekBufferPositive':
        assert a == 0 and c == 1
        cpu.mem_write(b, pack('<QI20x', 1, 8))
        calls[name] += 1
        return 1
    elif name == 'sceKernelGetTLSAddr':
        assert a < 1024
        return (0x83100000 if threads and threads.current == 11 else 0x83000000) + a * 4
    elif name in ('sceClibMemcpy', 'sceClibMemmove'):
        cpu.mem_write(a, bytes(cpu.mem_read(b, c)))
        return a
    elif name == 'getenv':
        return 0
    elif name == '_sbrk_r':
        base = heap
        heap += b
        assert 0x84000000 <= heap < 0x85000000
        return base
    else:
        raise AssertionError(name)
    return 0


def invalid(cpu, access, addr, size, value, data):
    print('invalid', hex(addr), access, size)
    return False


cpu.hook_add(UC_HOOK_MEM_INVALID, invalid)
calls = Counter()
def trace(cpu, pc, size, name):
    calls[name] += 1
    if name == 'RhCollect':
        calls['generation', cpu.reg_read(UC_ARM_REG_R0)] += 1
for name, addr in arm.symbols.items():
    if name in ('RhInitialize', 'InitializeModules', 'Heap_Heap__Main', 'Hello_Program__Main', 'GC_Initialize', 'ProcessFinalizers', 'RhpNewFast', 'RhpAssignRef', 'RhpNewArrayFast', 'RhCollect', '__managed__Main', 'RhpGcAlloc') or 'EnumGcRefsInRegionConservatively' in name:
        arm.cpu.hook_add(UC_HOOK_CODE, trace, name, addr & ~1, addr & ~1)
for name in arm.symbols:
    if '$' in name:
        continue
    if name.startswith(('sceKernel', 'sceClib', 'sceDisplay', 'sceCtrl')) or name in ('abort', '_sbrk_r', 'getenv'):
        arm.intercept(name, service)
try:
    for ptr in range(arm.symbols['__init_array_start'], arm.symbols['__init_array_end'], 4):
        arm.symbols['constructor'], = unpack('<I', cpu.mem_read(ptr, 4))
        arm.call('constructor')
    result = arm.call('main', count=120000000)
    assert result == 0, result
    assert not any(mutexes.values())
    if full:
        assert threads.started and threads.switches >= 2
        assert calls['RhInitialize'] == calls['InitializeModules'] == calls['__managed__Main'] == 1
        if '--hello' in sys.argv:
            assert calls['Hello_Program__Main'] == 1
            assert calls['sceDisplaySetFrameBuf'] == calls['sceDisplayWaitVblankStart'] == calls['sceCtrlPeekBufferPositive'] == 1
            for y in range(7):
                for x in range(5):
                    offset = ((64 + y * 4) * 960 + 48 + x * 4) * 4
                    color = 0xffbfe764 if x in (0, 4) or y == 3 else 0xff2c1a0e
                    assert cpu.mem_read(framebuffer + offset, 16) == pack('<I', color) * 4
            digest = 2166136261
            for pixel, in iter_unpack('<I', cpu.mem_read(framebuffer, 960 * 544 * 4)):
                digest = ((digest ^ pixel) * 16777619) & 0xffffffff
            assert digest == 0x52ce8745, hex(digest)
            print(f'PASS full CoreLib Hello, display, START, frame {digest:08x}')
        else:
            assert calls['Heap_Heap__Main'] == 1
            assert calls['RhCollect'] >= 1 and calls['RhpNewArrayFast'] >= 128
            print('PASS full CoreLib List<byte[]> and GC.Collect()', calls['RhpNewArrayFast'], 'array helper calls')
    elif package:
        assert calls['__managed__Main'] == 1 and calls['RhpNewArrayFast'] == 2048
        assert calls['RhpNewFast'] == 16 and calls['RhpAssignRef'] == 2079
        assert 0 < calls['RhpGcAlloc'] < calls['RhpNewArrayFast'] + calls['RhpNewFast']
        assert calls['RhCollect'] == 17
        assert calls['generation', 0] == 8 and calls['generation', 2] == 9
        scans = sum(v for k, v in calls.items() if 'EnumGcRefsInRegionConservatively' in k)
        assert scans >= 17
        assert calls['sceDisplaySetFrameBuf'] == calls['sceDisplayWaitVblankStart'] == calls['sceCtrlPeekBufferPositive'] == 1
        assert high - 0x88000000 < 13 << 20
        # Check the bitmap of "GC OK" in the submitted scanout buffer.
        glyphs = bytes.fromhex('3e41495172 3e41414122 0000000000 3e4141413e 7f08142241')
        for i, bits in enumerate(glyphs):
            x = 48 + (i // 5) * 24 + (i % 5) * 4
            for row in range(7):
                address = framebuffer + ((64 + row * 4) * 960 + x) * 4
                color = 0xffbfe764 if bits & (1 << row) else 0xff2c1a0e
                assert cpu.mem_read(address, 16) == pack('<I', color) * 4
        print('PASS packed Heap', 'relocated' if '--rebase' in sys.argv else 'original',
              '16 nodes, 2048 arrays, 2079 write barriers, 8 gen0 and 9 full collections,', scans, 'stack scans, GC OK display, START')
    else:
        print('PASS ARM32 strong survival and weak clearing after two full collections')
    print('Reservations', [n for addr, n in blocks.values() if addr != framebuffer])
except Exception:
    print(calls)
    print(list(last))
    for reg in (UC_ARM_REG_PC, UC_ARM_REG_LR):
        addr = cpu.reg_read(reg)
        print(hex(addr), where(addr))
    raise
