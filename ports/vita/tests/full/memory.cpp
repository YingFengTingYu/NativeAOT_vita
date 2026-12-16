#include "gcenv.h"
#include "gcenv.unix.inl"

#define REQUIRE(expr) do { if (!(expr)) return __LINE__; } while (0)

int main(int mode, char**)
{
    using OS = GCToOSInterface;
    if (mode == 1)
    {
        REQUIRE(!OS::Initialize());
        return 0;
    }
    REQUIRE(OS::Initialize());
    bool restricted = false;
    REQUIRE(OS::GetPhysicalMemoryLimit(&restricted) == 16 * 1024 * 1024 && restricted);
    REQUIRE(OS::GetPageSize() == 4096);
    REQUIRE(!OS::VirtualReserve(0, 0, 0));
    REQUIRE(!OS::VirtualReserve(SIZE_MAX, 0, 0));
    REQUIRE(!OS::VirtualReserve(4096, 8191, 0));
    REQUIRE(!OS::VirtualReserve(4096, 0, VirtualReserveFlags::WriteWatch));
    REQUIRE(!OS::VirtualReserve(4096, 0, 0, 1));
    REQUIRE(!OS::SupportsWriteWatch());

    auto p = static_cast<uint8_t*>(OS::VirtualReserve(8193, 65536, 0));
    if (mode >= 2 && mode <= 4)
    {
        REQUIRE(p == nullptr);
        OS::Shutdown();
        return 0;
    }

    REQUIRE(p && !(reinterpret_cast<uintptr_t>(p) & 65535));
    REQUIRE(OS::VirtualCommit(p, 12288));
    REQUIRE(!OS::VirtualCommit(p + 4096, 8193));
    REQUIRE(!OS::VirtualCommit(p, SIZE_MAX));
    REQUIRE(!OS::VirtualDecommit(reinterpret_cast<void*>(reinterpret_cast<uintptr_t>(p) - 1), 1));
    REQUIRE(!OS::VirtualReset(p + 12288, 1, false));
    for (int i = 0; i < 12288; ++i)
        REQUIRE(p[i] == 0);
    memset(p, 0x5a, 12288);
    REQUIRE(OS::VirtualCommit(p, 8192) && p[0] == 0x5a);
    REQUIRE(OS::VirtualDecommit(p + 4096, 4096));
    REQUIRE(OS::VirtualCommit(p + 4096, 4096));
    for (int i = 0; i < 12288; ++i)
        REQUIRE(p[i] == (i >= 4096 && i < 8192 ? 0 : 0x5a));
    REQUIRE(OS::VirtualReset(p, 4096, true) && p[0] == 0 && p[8192] == 0x5a);

    void* q = OS::VirtualReserve(4096, 0, 0);
    REQUIRE(q && q != p);
    uint64_t available, commit;
    uint32_t load;
    OS::GetMemoryStatus(32768, &load, &available, &commit);
    if (mode == 6)
        REQUIRE(load == 100 && !available && !commit);
    else
        REQUIRE(load == 50 && available == 16384 && commit == available);
    REQUIRE(!OS::VirtualRelease(p + 4096, 8192));
    REQUIRE(!OS::VirtualRelease(p, 4096));
    if (mode == 5)
    {
        REQUIRE(!OS::VirtualRelease(p, 8193));
        REQUIRE(OS::VirtualCommit(p, 4096));
    }
    REQUIRE(OS::VirtualRelease(p, 8193));
    REQUIRE(!OS::VirtualRelease(p, 8193) && !OS::VirtualCommit(p, 4096));
    REQUIRE(OS::VirtualCommit(q, 4096));
    OS::Shutdown();
    REQUIRE(!OS::VirtualCommit(q, 4096));
    return 0;
}
