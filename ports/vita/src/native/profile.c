// Keep the Unix BCL's per-application data (including X.509 stores) separate.
#ifdef VITA_NATIVE_HEAP_MIB
// newlib's default reservation is independent of the NativeAOT GC heap.
unsigned int _newlib_heap_size_user = VITA_NATIVE_HEAP_MIB * 1024u * 1024u;
#endif

const char VitaUserProfile[] = "/ux0:/data/" VITA_TITLE_ID;
