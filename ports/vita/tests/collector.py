"""Execute the linked NativeAOT collector on Cortex-A9, with modeled kernel/CRT services."""
from collections import deque
import sys
from struct import pack, unpack
from arm import Arm, UC_ARM_REG_LR, UC_ARM_REG_PC, UC_ARM_REG_SP, UC_ARM_REG_R1
from unicorn import UC_HOOK_MEM_INVALID

arm = Arm(sys.argv[1])
cpu = arm.cpu
blocks = {}
events = {}
mutexes = {}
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
    if name == 'sceKernelGetFreeMemorySize':
        free = budget - sum(size for _, size in blocks.values())
        cpu.mem_write(a, pack('<IIII', 16, free, 0, 0))
    elif name == 'sceKernelAllocMemBlock':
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
    elif name in ('sceKernelWaitEventFlag', 'sceKernelPollEventFlag'):
        if not events[a] & b:
            if name == 'sceKernelPollEventFlag':
                return 0x800280e3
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
        assert a == 10 and cpu.mem_read(b, 4) == pack('<I', 128)
        cpu.mem_write(b + 52, pack('<II', arm.stack, 0x100000))
    elif name == 'sceKernelGetThreadId':
        return 10
    elif name == 'sceKernelGetThreadCpuAffinityMask':
        return 0x70000
    elif name == 'sceKernelGetTLSAddr':
        assert a < 1024
        return 0x83000000 + a * 4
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
for name in arm.symbols:
    if name.startswith(('sceKernel', 'sceClib')) or name in ('abort', '_sbrk_r', 'getenv'):
        arm.intercept(name, service)
try:
    for ptr in range(arm.symbols['__init_array_start'], arm.symbols['__init_array_end'], 4):
        arm.symbols['constructor'], = unpack('<I', cpu.mem_read(ptr, 4))
        arm.call('constructor')
    result = arm.call('main', count=120000000)
    assert result == 0, result
    assert not any(mutexes.values())
    print('PASS ARM32 Workstation GC: strong survival, weak clearing, two full collections, blocks',
          [n for _, n in blocks.values()])
except Exception:
    print(list(last))
    for reg in (UC_ARM_REG_PC, UC_ARM_REG_LR):
        addr = cpu.reg_read(reg)
        print(hex(addr), where(addr))
    raise
