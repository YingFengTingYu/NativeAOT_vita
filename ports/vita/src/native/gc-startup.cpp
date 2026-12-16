// Single-mutator host for the experimental Vita.CoreLib profile.
#include "common.h"
#include "gcenv.h"
#include "gcenv.ee.h"
#include "gcheaputilities.h"
#include "gcconfig.h"
#include "threadstore.h"
#include "RestrictedCallouts.h"

bool InitializeGCHeap();
extern "C" int __managed__Main(int, char**);

// This system module has no managed exception dispatcher or finalizer.
// Fail closed on faults, including unsuccessful allocations.
extern "C" [[noreturn]] void RhThrowHwEx() { abort(); }
extern "C" [[noreturn]] void RhThrowEx() { abort(); }
extern "C" [[noreturn]] void RhRethrow() { abort(); }
extern "C" [[noreturn]] void RhExceptionHandling_FailedAllocation() { abort(); }

int main(int argc, char** argv)
{
    GCConfig::Initialize();
    if (!GCToOSInterface::Initialize()) return -11;
    if (!RestrictedCallouts::Initialize()) return -12;
    if (!RuntimeInstance::Initialize(nullptr)) return -13;
    if (!InitializeGCHeap()) return -14;
    if (!GetRuntimeInstance()->IsConservativeStackReportingEnabled()) return -15;
    ThreadStore::AttachCurrentThread();
    return __managed__Main(argc, argv);
}
