"""Run upstream GC memory APIs in ARM code, intercept only Vita kernel imports."""
import sys
from struct import pack, unpack
from arm import Arm


def test(mode):
    arm = Arm(sys.argv[1])
    blocks = {}
    counts = [0, 0]
    budget = 16 * 1024 * 1024

    def kernel(name, a, b, c, d):
        cpu = arm.cpu
        if name == 'sceKernelGetFreeMemorySize':
            assert cpu.mem_read(a, 4) == pack('<I', 16)
            if mode == 1 or (mode == 6 and blocks):
                return -1
            free = budget - sum(size for _, size in blocks.values())
            cpu.mem_write(a, pack('<IIII', 16, free, 0x1000000, 0x2000000))
        elif name == 'sceKernelAllocMemBlock':
            assert b == 0x0c20d060
            if not blocks:
                assert c == 12288 and unpack('<III', cpu.mem_read(d, 12)) == (64, 4, 65536)
            else:
                assert c == 4096 and d == 0
            if mode == 2:
                return -2
            counts[0] += 1
            uid = counts[0]
            base = 0x88000000 + uid * 0x10000 + (4096 if mode == 4 else 0)
            cpu.mem_map(base, c)
            cpu.mem_write(base, b'\xcc' * c)
            blocks[uid] = base, c
            return uid
        elif name == 'sceKernelGetMemBlockBase':
            if mode == 3:
                return -3
            cpu.mem_write(b, pack('<I', blocks[a][0]))
        elif name == 'sceKernelFreeMemBlock':
            if mode == 5 and not counts[1]:
                counts[1] += 1
                return -5
            cpu.mem_unmap(*blocks.pop(a))
        else:
            raise AssertionError(name)
        return 0

    for name in ('sceKernelAllocMemBlock', 'sceKernelGetMemBlockBase', 'sceKernelFreeMemBlock',
                 'sceKernelGetFreeMemorySize', 'abort'):
        arm.intercept(name, kernel)
    line = arm.call('main', mode)
    assert line == 0, (mode, 'memory.cpp', line)
    assert not blocks
    assert counts[0] == [2, 0, 0, 1, 1, 2, 2][mode]


for case in range(7):
    test(case)
print('PASS ARM32 GC memory: 7 cases including failed queries, allocation, mapping, alignment and release')
