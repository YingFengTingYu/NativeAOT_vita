"""Exercise the code in the packed SELF. This is a CPU/ABI test, not a Vita loader."""
from pathlib import Path
from struct import unpack_from, pack, iter_unpack
from zipfile import ZipFile
import sys
import zlib

from elftools.elf.elffile import ELFFile
from unicorn import Uc, UC_ARCH_ARM, UC_MODE_ARM, UC_HOOK_CODE
from unicorn.arm_const import (UC_CPU_ARM_CORTEX_A9, UC_ARM_REG_R0, UC_ARM_REG_R1,
                               UC_ARM_REG_R2, UC_ARM_REG_SP, UC_ARM_REG_LR, UC_ARM_REG_PC,
                               UC_ARM_REG_FPEXC, UC_ARM_REG_C1_C0_2)

root = Path(__file__).resolve().parents[1]
work = Path(sys.argv[1]) if len(sys.argv) > 1 else root / 'artifacts/probe'
vpk = Path(sys.argv[2]) if len(sys.argv) > 2 else root / 'artifacts/publish/Hello.vpk'
with ZipFile(vpk) as archive:
    assert archive.testzip() is None
    assert set(archive.namelist()) == {
        'eboot.bin', 'sce_sys/param.sfo', 'sce_sys/icon0.png',
        'sce_sys/livearea/contents/bg.png', 'sce_sys/livearea/contents/startup.png',
        'sce_sys/livearea/contents/template.xml'}
    exe = archive.read('eboot.bin')
    sfo = archive.read('sce_sys/param.sfo')
    assert sfo[:4] == b'\0PSF'
    key, val, count = unpack_from('<III', sfo, 8)
    fields = {}
    for i in range(count):
        k, fmt, length, size, pos = unpack_from('<HHIII', sfo, 20 + i * 16)
        fields[sfo[key+k:].split(b'\0', 1)[0]] = sfo[val+pos:val+pos+length].rstrip(b'\0')
    assert fields[b'TITLE_ID'] == b'NAOT00001' and fields[b'APP_VER'] == b'01.00'
    for name, dims in [('icon0', (128, 128)), ('livearea/contents/bg', (840, 500)),
                       ('livearea/contents/startup', (280, 158))]:
        png = archive.read(f'sce_sys/{name}.png')
        assert unpack_from('>IIBB', png, 16) == (*dims, 8, 3)

assert exe[:4] == b'SCE\0' and len(exe) == unpack_from('<Q', exe, 32)[0]
eh, ph = unpack_from('<QQ', exe, 64)
segments, = unpack_from('<Q', exe, 88)
assert exe[eh:eh+4] == b'\x7fELF' and unpack_from('<HH', exe, eh+16) == (0xfe04, 40)
assert unpack_from('<HH', exe, eh+42) == (32, 3)
with (work / 'Hello.elf').open('rb') as file:
    elf = ELFFile(file)
    symbols = {s.name: s['st_value'] for s in elf.get_section_by_name('.symtab').iter_symbols()}
    managed = elf.get_section_by_name('__managedcode')
    code = managed.data()
    start = managed['sh_addr']
assert symbols['__managed__Main'] & 1 and symbols['Hello_Program__Main'] & 1
assert 'Hello, PS Vita!'.encode('utf-16le') in exe

FB, STACK, END = 0x90000000, 0x70000000, 0x60000000

def relocate(cpu, blob, bases):
    # VitaSDK sce-elf.h, full SCE RELA records. No optimized/packed formats.
    # Exercise the same cross-segment fixups that -Wl,-q must preserve.
    mov = 0
    for header, addend, offset in iter_unpack('<III', blob):
        assert header & 0xfff0000f == 0, 'unexpected relocation format'
        src, kind, dest = (header >> 4) & 15, (header >> 8) & 255, (header >> 16) & 15
        addr = bases[dest] + offset
        target = (bases[src] + addend) & 0xffffffff
        if kind in (2, 38):  # ABS32, TARGET1
            cpu.mem_write(addr, pack('<I', target))
        elif kind == 3:  # REL32
            cpu.mem_write(addr, pack('<I', (target - addr) & 0xffffffff))
        elif kind in (10, 42):  # THM_CALL, PREL31 are invariant within one segment
            assert src == dest
        elif kind in (47, 48):  # THM_MOVW_ABS_NC and THM_MOVT_ABS
            a, b = unpack_from('<HH', cpu.mem_read(addr, 4))
            assert a & 0xfbf0 == (0xf240 if kind == 47 else 0xf2c0)
            imm = (target >> (16 if kind == 48 else 0)) & 0xffff
            a = (a & 0xfbf0) | (imm >> 12) | ((imm >> 1) & 0x400)
            b = (b & 0x8f00) | ((imm << 4) & 0x7000) | (imm & 0xff)
            cpu.mem_write(addr, pack('<HH', a, b))
            mov += src != dest
        else:
            raise AssertionError(f'unknown ARM relocation {kind}')
    assert mov > 0, 'no cross-segment MOVW/MOVT in SELF'


def execute(fail=None, rebase=False):
    cpu = Uc(UC_ARCH_ARM, UC_MODE_ARM)
    cpu.ctl_set_cpu_model(UC_CPU_ARM_CORTEX_A9)
    cpu.reg_write(UC_ARM_REG_C1_C0_2, 0xf << 20)
    cpu.reg_write(UC_ARM_REG_FPEXC, 1 << 30)
    bases = []
    for i in range(3):
        kind, _, addr, _, size, memsz = unpack_from('<6I', exe, ph + 32*i)
        offset, length, compression, encryption = unpack_from('<4Q', exe, segments + 32*i)
        assert size == length and compression == 1 and encryption == 2 and offset + size <= len(exe)
        if i == 2:
            assert kind == 0x60000000 and size > 0
            break
        assert kind == 1
        if i == 0:
            text_base = addr
        bases.append((0x82000000, 0x84000000)[i] if rebase else addr)
        cpu.mem_map(bases[i], (memsz + 4095) & ~4095)
        cpu.mem_write(bases[i], exe[offset:offset+size])
    slide = bases[0] - text_base
    assert cpu.mem_read(start + slide, len(code)) == code
    if rebase:
        relocate(cpu, exe[offset:offset+size], bases)
    cpu.mem_map(FB, 0x200000)
    cpu.mem_map(STACK, 0x10000)
    cpu.mem_map(END, 4096)
    cpu.reg_write(UC_ARM_REG_SP, STACK + 0x10000)
    cpu.reg_write(UC_ARM_REG_LR, END | 1)
    events = []

    def intercept(uc, addr, size, name):
        events.append(name)
        if name in ('__managed__Main', 'Hello_Program__Main'):
            return
        assert uc.reg_read(UC_ARM_REG_SP) % 8 == 0
        a, b, c = (uc.reg_read(reg) for reg in (UC_ARM_REG_R0, UC_ARM_REG_R1, UC_ARM_REG_R2))
        result = 0
        if name == fail:
            result = -42
        elif name == 'sceKernelGetThreadId':
            result = 101
        elif name == 'sceKernelAllocMemBlock':
            assert (b, c) == (0x09408060, 0x200000)
            result = 77
        elif name == 'sceKernelGetMemBlockBase':
            assert a == 77
            uc.mem_write(b, pack('<I', FB))
        elif name == 'sceDisplaySetFrameBuf':
            assert b == 1
            assert unpack_from('<6I', uc.mem_read(a, 24)) == (24, FB, 960, 0, 960, 544)
        elif name == 'sceCtrlPeekBufferPositive':
            assert a == 0 and c == 1
            buttons = 8 if events.count(name) == 2 else 0
            uc.mem_write(b, pack('<QI20x', 1, buttons))
            result = 1
        elif name != 'sceDisplayWaitVblankStart':
            raise AssertionError(name)
        uc.reg_write(UC_ARM_REG_R0, result & 0xffffffff)
        uc.reg_write(UC_ARM_REG_PC, uc.reg_read(UC_ARM_REG_LR))

    for name in ('__managed__Main', 'Hello_Program__Main', 'abort', 'sceKernelGetThreadId',
                 'sceKernelAllocMemBlock', 'sceKernelGetMemBlockBase', 'sceDisplaySetFrameBuf',
                 'sceDisplayWaitVblankStart', 'sceCtrlPeekBufferPositive'):
        pc = (symbols[name] + slide) & ~1
        cpu.hook_add(UC_HOOK_CODE, intercept, name, pc, pc)
    cpu.emu_start(symbols['main'] + slide, END, count=10000000)
    assert cpu.reg_read(UC_ARM_REG_PC) == END and cpu.reg_read(UC_ARM_REG_SP) == STACK + 0x10000
    assert events[:3] == ['sceKernelGetThreadId', '__managed__Main', 'sceKernelGetThreadId']
    assert events.count('Hello_Program__Main') == 1
    result = cpu.reg_read(UC_ARM_REG_R0)
    if fail:
        assert fail in events and result == (-2 if fail == 'sceKernelAllocMemBlock' else -42) & 0xffffffff
        return
    assert result == 0
    assert [s for s in events if s.startswith(('sceDisplay', 'sceCtrl'))] == [
        'sceDisplaySetFrameBuf', 'sceDisplayWaitVblankStart', 'sceCtrlPeekBufferPositive',
        'sceDisplayWaitVblankStart', 'sceCtrlPeekBufferPositive']
    pixels = bytes(cpu.mem_read(FB, 960*544*4))
    # Check the first glyph independently of the runtime font data.
    for y in range(7):
        for x in range(5):
            color, = unpack_from('<I', pixels, ((64+y*4)*960+48+x*4)*4)
            assert color == (0xffbfe764 if x in (0, 4) or y == 3 else 0xff2c1a0e)
    def chunk(tag, data):
        return pack('>I', len(data)) + tag + data + pack('>I', zlib.crc32(tag + data))
    scanlines = b''.join(b'\0' + pixels[i:i+3840] for i in range(0, len(pixels), 3840))
    png = b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', pack('>IIBBBBB', 960, 544, 8, 6, 0, 0, 0))
    (work / 'frame.png').write_bytes(png + chunk(b'IDAT', zlib.compress(scanlines)) + chunk(b'IEND', b''))
    return pixels

reference = execute()
assert execute(rebase=True) == reference
for error in ('sceKernelAllocMemBlock', 'sceDisplaySetFrameBuf', 'sceCtrlPeekBufferPositive'):
    execute(error, rebase=True)
print('PASS: VPK/SFO, original + relocated SELF main -> C# -> framebuffer, START, three error paths (simulated OS imports)')
