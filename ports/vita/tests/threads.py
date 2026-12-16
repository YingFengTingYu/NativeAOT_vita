"""Deterministic two-thread model. Switch only at modeled kernel calls."""
from struct import pack, unpack
from unicorn.arm_const import UC_ARM_REG_LR, UC_ARM_REG_R0, UC_ARM_REG_R1, UC_ARM_REG_SP, UC_ARM_REG_PC


class Threads:
    def __init__(self, arm):
        self.arm = arm
        self.cpu = arm.cpu
        self.current = 10
        self.worker = 11
        self.contexts = {}
        self.waiting = {}
        self.pending = None
        self.started = False
        self.next = None
        self.switches = 0
        self.stack = 0x71000000
        self.cpu.mem_map(self.stack, 0x40000)
        self.cpu.mem_map(0x83100000, 0x20000)
        # A second instance of initialized newlib per-thread state.
        self.cpu.mem_write(0x83101000, bytes(self.cpu.mem_read(arm.symbols['_impure_data'], 0x400)))
        self.cpu.mem_write(0x83100000 + 137 * 4, pack('<I', 0x83101000))

    def create(self, name, entry, priority, size):
        assert bytes(self.cpu.mem_read(name, 15)) == b'.NET Finalizer\0'
        assert size == 0x40000 and not self.started
        self.entry = entry
        return self.worker

    def start(self, tid, size, args):
        assert tid == self.worker and size == 8 and not self.started
        self.started = True
        self.pending = bytes(self.cpu.mem_read(args, size))
        self.next = self.worker
        self.cpu.emu_stop()

    def wait(self, event, mode, output):
        self.waiting[event] = self.current, mode, output
        self.next = 10 if self.current == self.worker else self.worker
        assert self.next not in [x[0] for x in self.waiting.values()], 'both threads blocked'
        self.cpu.emu_stop()

    def signal(self, event, flags):
        if event in self.waiting:
            tid, mode, output = self.waiting.pop(event)
            if output:
                self.cpu.mem_write(output, pack('<I', flags[event]))
            if mode & 2:
                flags[event] = 0
            self.next = tid
            self.cpu.emu_stop()

    def run(self, pc, count):
        cpu = self.cpu
        while True:
            cpu.emu_start(pc, self.arm.stop, count=count)
            if self.next is None:
                assert self.current == 10
                return
            self.switches += 1
            assert self.switches < 512
            self.contexts[self.current] = cpu.context_save()
            self.current = self.next
            self.next = None
            if self.pending is not None:
                assert self.current == self.worker
                sp = self.stack + 0x40000 - len(self.pending)
                cpu.mem_write(sp, self.pending)
                cpu.reg_write(UC_ARM_REG_R0, len(self.pending))
                cpu.reg_write(UC_ARM_REG_R1, sp)
                cpu.reg_write(UC_ARM_REG_SP, sp)
                cpu.reg_write(UC_ARM_REG_LR, self.arm.stop | 1)
                pc = self.entry
                self.pending = None
            else:
                cpu.context_restore(self.contexts[self.current])
                pc = cpu.reg_read(UC_ARM_REG_PC) | (cpu.reg_read(UC_ARM_REG_LR) & 1)
