#include "common.h"
#include "gcenv.h"
#include "gcenv.ee.h"
#include "gcheaputilities.h"
#include "gcconfig.h"
#include "RhConfig.h"
extern "C" {
    RhConfig::Config g_compilerEmbeddedKnobsBlob = {0};
    RhConfig::Config g_compilerEmbeddedSettingsBlob = {0};
}
// This native-only test has no managed exception dispatcher. Any attempt
// to throw or rethrow fails the test immediately.
extern "C" [[noreturn]] void RhThrowHwEx() { abort(); }
extern "C" [[noreturn]] void RhThrowEx() { abort(); }
extern "C" [[noreturn]] void RhRethrow() { abort(); }
#include "gchandleutilities.h"
#include "thread.h"
#include "threadstore.h"
#include "threadstore.inl"
#include "thread.inl"
#include "RestrictedCallouts.h"

bool InitializeGCHeap();

int main()
{
    GCConfig::Initialize();
    if (!GCToOSInterface::Initialize()) return 1;
    if (!RestrictedCallouts::Initialize()) return 2;
    if (!RuntimeInstance::Initialize(nullptr)) return 3;
    if (!InitializeGCHeap()) return 4;
    ThreadStore::AttachCurrentThread();
    Thread* thread = ThreadStore::GetCurrentThread();
    thread->DeferTransitionFrame();
    thread->DisablePreemptiveMode();
    auto heap = GCHeapUtilities::GetGCHeap();
    auto handles = GCHandleUtilities::GetGCHandleManager();
    auto alloc = thread->GetAllocContext();
    // Use the ARM32 NativeAOT MethodTable prefix of a pointer-free type.
    alignas(8) static MethodTable type;
    uint32_t prefix[] = {0, 32};
    memcpy(&type, prefix, sizeof(prefix));
    Object* o = heap->Alloc(alloc, type.GetBaseSize(), 0);
    if (!o) return 5;
    o->RawSetMethodTable(&type);
    reinterpret_cast<uint32_t*>(o)[1] = 0x5aa5b00b;
    auto strong = handles->CreateGlobalHandleOfType(o, HNDTYPE_STRONG);
    auto weak = handles->CreateGlobalHandleOfType(o, HNDTYPE_WEAK_SHORT);
    if (!strong || !weak) return 6;
    if (heap->GarbageCollect(2, false, collection_blocking | collection_compacting) != S_OK) return 7;
    auto live = *reinterpret_cast<Object**>(weak);
    if (!live || live != *reinterpret_cast<Object**>(strong)) return 8;
    if (reinterpret_cast<uint32_t*>(live)[1] != 0x5aa5b00b) return 9;
    handles->DestroyHandleOfType(strong, HNDTYPE_STRONG);
    if (heap->GarbageCollect(2, false, collection_blocking | collection_compacting) != S_OK) return 10;
    if (*reinterpret_cast<Object**>(weak) != nullptr) return 11;
    handles->DestroyHandleOfType(weak, HNDTYPE_WEAK_SHORT);
    if (heap->CollectionCount(2) < 2) return 12;
    thread->EnablePreemptiveMode();
    return 0;
}
