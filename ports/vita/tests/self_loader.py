from struct import unpack_from, pack, iter_unpack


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
        elif kind == 41:  # Bare-metal TARGET2 is relative here (.ARM.extab).
            assert src == dest and unpack_from("<I", cpu.mem_read(addr, 4))[0] == (target - addr) & 0xffffffff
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
