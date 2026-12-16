"""Cortex-A9 test harness for linked VitaSDK ELF files, without a Vita OS."""
from elftools.elf.elffile import ELFFile
from unicorn import Uc, UC_ARCH_ARM, UC_MODE_ARM, UC_HOOK_CODE
from unicorn.arm_const import (UC_CPU_ARM_CORTEX_A9, UC_ARM_REG_R0, UC_ARM_REG_R1,
                               UC_ARM_REG_R2, UC_ARM_REG_R3, UC_ARM_REG_SP, UC_ARM_REG_LR,
                               UC_ARM_REG_PC, UC_ARM_REG_FPEXC, UC_ARM_REG_C1_C0_2)


class Arm:
    stop = 0x60000000
    stack = 0x70000000

    def __init__(self, filename):
        self.cpu = cpu = Uc(UC_ARCH_ARM, UC_MODE_ARM)
        cpu.ctl_set_cpu_model(UC_CPU_ARM_CORTEX_A9)
        cpu.reg_write(UC_ARM_REG_C1_C0_2, 0xf << 20)
        cpu.reg_write(UC_ARM_REG_FPEXC, 1 << 30)
        with open(filename, 'rb') as f:
            elf = ELFFile(f)
            self.symbols = {s.name: s['st_value'] for s in elf.get_section_by_name('.symtab').iter_symbols()}
            for s in elf.iter_segments():
                if s['p_type'] != 'PT_LOAD':
                    continue
                addr = s['p_vaddr']
                start = addr & ~4095
                cpu.mem_map(start, (addr - start + s['p_memsz'] + 4095) & ~4095)
                cpu.mem_write(addr, s.data())
        cpu.mem_map(self.stack, 0x100000)
        cpu.mem_map(self.stop, 4096)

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
        cpu.emu_start(self.symbols[name], self.stop, count=count)
        pc = cpu.reg_read(UC_ARM_REG_PC)
        assert pc == self.stop and cpu.reg_read(UC_ARM_REG_SP) == sp, (name, hex(pc))
        return cpu.reg_read(UC_ARM_REG_R0)
