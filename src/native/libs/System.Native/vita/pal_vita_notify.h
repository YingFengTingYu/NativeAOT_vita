// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// .NET's Unix watcher consumes inotify records. Vita has no inotify service.
// Report successful operations performed through this process's file PAL.
// A byte in a real newlib pipe wakes the managed reader for a nonempty queue.
enum
{
    VitaAccess = 1, VitaModify = 2, VitaAttrib = 4, VitaFrom = 64, VitaTo = 128,
    VitaCreate = 256, VitaDelete = 512, VitaMoveSelf = 2048, VitaOverflow = 16384,
    VitaIgnored = 32768, VitaDir = 0x40000000
};

typedef struct VitaDirectoryWatch
{
    int id;
    uint32_t mask;
    char path[VitaPathSize];
    struct VitaDirectoryWatch* next;
} VitaDirectoryWatch;

typedef struct VitaNotice
{
    int32_t id;
    uint32_t mask, cookie, length;
} VitaNotice;

typedef struct VitaNotifications
{
    int readFd, writeFd, lastId;
    VitaDirectoryWatch* watches;
    struct VitaNotifications* next;
    unsigned used;
    unsigned char data[16384];
} VitaNotifications;

static VitaNotifications* s_notifiers;
static uint32_t s_moveCookie;

static VitaNotifications* FindNotifications(int fd)
{
    for (VitaNotifications* n = s_notifiers; n; n = n->next)
        if (n->readFd == fd) return n;
    return NULL;
}

static void WakeReader(VitaNotifications* n)
{
    int result;
    do { result = write(n->writeFd, "w", 1); } while (result < 0 && errno == EINTR);
    // EOF is observable if a broken pipe can no longer deliver events.
    if (result != 1 && n->writeFd >= 0)
    {
        close(n->writeFd);
        n->writeFd = -1;
    }
}

static void QueueNotice(VitaNotifications* n, int id, uint32_t event, uint32_t cookie, const char* name)
{
    bool wake = n->used == 0;
    size_t length = name ? strlen(name) + 1 : 0;
    VitaNotice header = { id, event, cookie, (uint32_t)length };
    if (sizeof(header) + length > sizeof(n->data) - n->used)
    {
        // The BCL reports InternalBufferOverflowException and tears down this stream.
        n->used = 0;
        length = 0;
        header = (VitaNotice){-1, VitaOverflow, 0, 0};
    }
    memcpy(n->data + n->used, &header, sizeof(header));
    n->used += sizeof(header);
    if (length)
    {
        memcpy(n->data + n->used, name, length);
        n->used += length;
    }
    if (wake) WakeReader(n);
}

intptr_t SystemNative_INotifyInit(void)
{
    VitaNotifications* n = calloc(1, sizeof(*n));
    if (!n) { errno = ENOMEM; return -1; }
    int ends[2];
    if (pipe(ends) < 0) { free(n); return -1; }
    n->readFd = ends[0];
    n->writeFd = ends[1];
    LockIoState();
    n->next = s_notifiers;
    s_notifiers = n;
    UnlockIoState();
    return ends[0];
}

int32_t SystemNative_INotifyAddWatch(intptr_t fd, const char* name, uint32_t mask)
{
    char local[VitaPathSize];
    const char* path = NativePath(name, local);
    if (!path) return -1;
    struct stat state;
    if (stat(path, &state)) return -1;
    if (!S_ISDIR(state.st_mode)) { errno = ENOTDIR; return -1; }
    size_t length = strlen(path);
    while (length && path[length - 1] == '/') length--;
    if (!length || length >= VitaPathSize) { errno = ENAMETOOLONG; return -1; }
    LockIoState();
    VitaNotifications* n = FindNotifications(fd);
    if (!n) { UnlockIoState(); errno = EBADF; return -1; }
    for (VitaDirectoryWatch* w = n->watches; w; w = w->next)
    {
        if (strlen(w->path) == length && !strncasecmp(w->path, path, length))
        {
            w->mask |= mask;
            int id = w->id;
            UnlockIoState();
            return id;
        }
    }
    if (n->lastId == INT_MAX) { UnlockIoState(); errno = ENOSPC; return -1; }
    VitaDirectoryWatch* w = calloc(1, sizeof(*w));
    if (!w) { UnlockIoState(); errno = ENOMEM; return -1; }
    memcpy(w->path, path, length);
    w->mask = mask;
    int id = w->id = ++n->lastId;
    w->next = n->watches;
    n->watches = w;
    UnlockIoState();
    return id;
}

int32_t SystemNative_INotifyRemoveWatch(intptr_t fd, int32_t id)
{
    LockIoState();
    VitaNotifications* n = FindNotifications(fd);
    if (!n) { UnlockIoState(); errno = EBADF; return -1; }
    VitaDirectoryWatch** slot = &n->watches;
    while (*slot && (*slot)->id != id) slot = &(*slot)->next;
    VitaDirectoryWatch* w = *slot;
    if (!w) { UnlockIoState(); errno = EINVAL; return -1; }
    *slot = w->next;
    QueueNotice(n, id, VitaIgnored, 0, NULL);
    UnlockIoState();
    free(w);
    return 0;
}

static void CloseNotifications(int fd)
{
    LockIoState();
    VitaNotifications** slot = &s_notifiers;
    while (*slot && (*slot)->readFd != fd) slot = &(*slot)->next;
    VitaNotifications* n = *slot;
    if (n) *slot = n->next;
    UnlockIoState();
    if (!n) return;
    if (n->writeFd >= 0) close(n->writeFd);
    while (n->watches)
    {
        VitaDirectoryWatch* w = n->watches;
        n->watches = w->next;
        free(w);
    }
    free(n);
}

// Caller holds the registry lock. A rename queues its two records together.
static void EmitPath(const char* path, uint32_t event, uint32_t cookie)
{
    if (!path || !*path) return;
    const char* slash = strrchr(path, '/');
    if (!slash || !slash[1]) return;
    size_t parent = (size_t)(slash - path);
    for (VitaNotifications* n = s_notifiers; n; n = n->next)
    {
        for (VitaDirectoryWatch* w = n->watches; w; w = w->next)
        {
            if ((event & w->mask & ~VitaDir) && strlen(w->path) == parent && !strncasecmp(path, w->path, parent))
                QueueNotice(n, w->id, event, cookie, slash + 1);
            if ((event & VitaDir) && !strcasecmp(w->path, path))
            {
                if ((event & VitaFrom) && (w->mask & VitaMoveSelf))
                    QueueNotice(n, w->id, VitaMoveSelf, 0, NULL);
                if (event & VitaDelete) QueueNotice(n, w->id, VitaIgnored, 0, NULL);
            }
        }
    }
}

static void NotifyPath(const char* path, uint32_t event)
{
    LockIoState();
    if (s_notifiers) EmitPath(path, event, 0);
    UnlockIoState();
}

static void NotifyFd(int fd, uint32_t event)
{
    LockIoState();
    if (s_notifiers)
    {
        VitaFile* file = FindFile(fd);
        if (file) EmitPath(file->path, event, 0);
    }
    UnlockIoState();
}

static int ReadWithNotifications(int fd, void* buffer, int size)
{
    LockIoState();
    VitaNotifications* n = FindNotifications(fd);
    UnlockIoState();
    if (!n || size <= 0) return read(fd, buffer, size);
    // SafeFileHandle keeps the reader open through this call.
    char wake;
    int status = read(fd, &wake, 1);
    if (status <= 0) return status;
    LockIoState();
    unsigned bytes = 0;
    while (bytes < n->used)
    {
        VitaNotice header;
        memcpy(&header, n->data + bytes, sizeof(header));
        size_t record = sizeof(header) + header.length;
        if (bytes + record > (unsigned)size) break;
        bytes += record;
    }
    memcpy(buffer, n->data, bytes);
    n->used -= bytes;
    if (n->used)
    {
        memmove(n->data, n->data + bytes, n->used);
        WakeReader(n);
    }
    UnlockIoState();
    if (!bytes) { errno = EINVAL; return -1; }
    return (int)bytes;
}
