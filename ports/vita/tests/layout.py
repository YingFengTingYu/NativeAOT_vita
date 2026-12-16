"""Run only the managed layout check. Device imports are link-tested separately."""
from pathlib import Path
from elftools.elf.elffile import ELFFile
from unicorn import Uc, UC_ARCH_ARM, UC_MODE_ARM
from unicorn.arm_const import UC_CPU_ARM_CORTEX_A9, UC_ARM_REG_SP, UC_ARM_REG_LR, UC_ARM_REG_PC, UC_ARM_REG_R0

cpu = Uc(UC_ARCH_ARM, UC_MODE_ARM)
cpu.ctl_set_cpu_model(UC_CPU_ARM_CORTEX_A9)
with (Path(__file__).resolve().parents[1] / 'artifacts/bindings/Check.elf').open('rb') as f:
    elf = ELFFile(f)
    entry = elf.get_section_by_name('.symtab').get_symbol_by_name('probe_layout')[0]['st_value']
    for seg in elf.iter_segments('PT_LOAD'):
        cpu.mem_map(seg['p_vaddr'], (seg['p_memsz'] + 4095) & ~4095)
        cpu.mem_write(seg['p_vaddr'], seg.data())
cpu.mem_map(0x70000000, 0x10000)
cpu.reg_write(UC_ARM_REG_SP, 0x70010000)
cpu.reg_write(UC_ARM_REG_LR, 0x70000001)
cpu.reg_write(UC_ARM_REG_R0, 99)
cpu.emu_start(entry, 0x70000000, count=10000)
assert cpu.reg_read(UC_ARM_REG_PC) == 0x70000000
assert cpu.reg_read(UC_ARM_REG_R0) == 0, cpu.reg_read(UC_ARM_REG_R0)
print('PASS: five ARM32 managed structure sizes and offsets')
