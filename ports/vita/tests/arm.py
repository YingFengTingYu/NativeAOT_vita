"""Cortex-A9 test harness for linked VitaSDK ELF files, without a Vita OS."""
from zipfile import ZipFile
from struct import unpack_from
from self_loader import relocate
from elftools.elf.elffile import ELFFile
from unicorn import Uc, UC_ARCH_ARM, UC_MODE_ARM, UC_HOOK_CODE
from unicorn.arm_const import (UC_CPU_ARM_CORTEX_A9, UC_ARM_REG_R0, UC_ARM_REG_R1,
                               UC_ARM_REG_R2, UC_ARM_REG_R3, UC_ARM_REG_SP, UC_ARM_REG_LR,
                               UC_ARM_REG_PC, UC_ARM_REG_FPEXC, UC_ARM_REG_C1_C0_2)


if not __debug__:
    raise RuntimeError('Run the CPU checks with Python assertions enabled.')


class Arm:
    stop = 0x60000000
    stack = 0x70000000

    def __init__(self, filename, vpk=None, rebase=False):
        self.threads = None
        self.segments = []
        self.cpu = cpu = Uc(UC_ARCH_ARM, UC_MODE_ARM)
        cpu.ctl_set_cpu_model(UC_CPU_ARM_CORTEX_A9)
        cpu.reg_write(UC_ARM_REG_C1_C0_2, 0xf << 20)
        cpu.reg_write(UC_ARM_REG_FPEXC, 1 << 30)
        with open(filename, 'rb') as f:
            elf = ELFFile(f)
            self.symbols = {s.name: s['st_value'] for s in elf.get_section_by_name('.symtab').iter_symbols()}
            if vpk:
                self.load_vpk(vpk, rebase)
            for s in (() if vpk else elf.iter_segments()):
                if s['p_type'] != 'PT_LOAD':
                    continue
                addr = s['p_vaddr']
                self.segments.append((addr, s['p_memsz']))
                start = addr & ~4095
                cpu.mem_map(start, (addr - start + s['p_memsz'] + 4095) & ~4095)
                cpu.mem_write(addr, s.data())
        cpu.mem_map(self.stack, 0x100000)
        cpu.mem_map(self.stop, 4096)

    def load_vpk(self, filename, rebase):
        with ZipFile(filename) as archive:
            assert archive.testzip() is None
            exe = archive.read('eboot.bin')
            assert b'\0TITLE_ID\0' in archive.read('sce_sys/param.sfo')
        assert exe[:4] == b'SCE\0' and len(exe) == unpack_from('<Q', exe, 32)[0]
        eh, ph = unpack_from('<QQ', exe, 64)
        segments, = unpack_from('<Q', exe, 88)
        assert unpack_from('<HH', exe, eh+42) == (32, 3)
        bases = []
        for i in range(3):
            kind, _, addr, _, size, memsz = unpack_from('<6I', exe, ph + 32*i)
            offset, length, compression, encryption = unpack_from('<4Q', exe, segments + 32*i)
            assert size == length and compression == 1 and encryption == 2 and offset + size <= len(exe)
            data = exe[offset:offset+size]
            if i == 2:
                assert kind == 0x60000000
                if rebase:
                    relocate(self.cpu, data, bases)
                break
            assert kind == 1
            base = (0x82000000, 0x86000000)[i] if rebase else addr
            self.segments.append((base, memsz))
            bases.append(base)
            self.cpu.mem_map(base, (memsz + 4095) & ~4095)
            self.cpu.mem_write(base, data)
            for name, value in self.symbols.items():
                if addr <= value < addr + memsz:
                    self.symbols[name] = base + value - addr

    def intercept(self, name, fn):
        def hook(cpu, pc, size, data):
            args = [cpu.reg_read(reg) for reg in (UC_ARM_REG_R0, UC_ARM_REG_R1, UC_ARM_REG_R2, UC_ARM_REG_R3)]
            result = fn(name, *args)
            cpu.reg_write(UC_ARM_REG_R0, result & 0xffffffff)
            cpu.reg_write(UC_ARM_REG_PC, cpu.reg_read(UC_ARM_REG_LR))
        pc = self.symbols[name] & ~1
        self.cpu.hook_add(UC_HOOK_CODE, hook, None, pc, pc)

    def call(self, name, *args, count=10000000):
        cpu = self.cpu
        sp = self.stack + 0x100000
        assert len(args) <= 4
        for i, reg in enumerate((UC_ARM_REG_R0, UC_ARM_REG_R1, UC_ARM_REG_R2, UC_ARM_REG_R3)):
            cpu.reg_write(reg, args[i] if i < len(args) else 0)
        cpu.reg_write(UC_ARM_REG_SP, sp)
        cpu.reg_write(UC_ARM_REG_LR, self.stop | 1)
        if self.threads:
            self.threads.run(self.symbols[name], count)
        else:
            cpu.emu_start(self.symbols[name], self.stop, count=count)
        pc = cpu.reg_read(UC_ARM_REG_PC)
        assert pc == self.stop and cpu.reg_read(UC_ARM_REG_SP) == sp, (name, hex(pc))
        return cpu.reg_read(UC_ARM_REG_R0)
