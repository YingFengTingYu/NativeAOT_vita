"""Build a little-endian ICU CmnD v1 object from the VitaSDK loose data files."""
from pathlib import Path
import struct
import sys


def align(n):
    return (n + 15) & ~15


def pack(root, target):
    # ICU data entries are sorted by byte name. All offsets are relative to
    # the item count immediately following the UDataHeader.
    entries = sorted((f.relative_to(root.parent).as_posix().encode("ascii"), f)
                     for f in root.rglob("*") if f.is_file())
    records = bytearray(struct.pack("<I", len(entries)))
    names = bytearray()
    start = 4 + len(entries) * 8
    offset = align(start + sum(len(name) + 1 for name, _ in entries))
    for name, f in entries:
        records += struct.pack("<II", start + len(names), offset)
        names += name + b"\0"
        offset = align(offset + f.stat().st_size)
    with target.open("wb") as out:
        out.write(struct.pack("<H2sHH4s4s4s4s8x", 32, b"\xda\x27", 20, 0,
                              bytes([0, 0, 2, 0]), b"CmnD", bytes([1, 0, 0, 0]), bytes([3, 0, 0, 0])))
        out.write(records + names)
        out.write(bytes(align(out.tell()) - out.tell()))
        for _, f in entries:
            out.write(f.read_bytes())
            out.write(bytes(align(out.tell()) - out.tell()))
        if out.tell() != offset + 32:
            raise ValueError("inconsistent ICU data offsets")


if __name__ == "__main__":
    pack(Path(sys.argv[1]), Path(sys.argv[2]))
