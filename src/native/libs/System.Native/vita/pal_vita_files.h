// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// Vita mounts have neither usable inodes nor POSIX byte-range locks.
// Track file identity for descriptors opened through this process's PAL.
// A lock only coordinates callers of FileStream.Lock in the same title.
typedef struct VitaRange
{
    uint64_t start, end;
    int type;
    struct VitaRange* next;
} VitaRange;

typedef struct VitaFile
{
    int fd;
    char path[VitaPathSize];
    VitaRange* ranges;
    struct VitaFile* next;
} VitaFile;

static VitaFile* s_files;

static void UnlockIoState(void) { __atomic_clear(&s_ioLock, __ATOMIC_RELEASE); }

static VitaFile* FindFile(int fd)
{
    for (VitaFile* p = s_files; p; p = p->next)
        if (p->fd == fd) return p;
    return NULL;
}

static bool RememberFile(int fd, const char* path)
{
    if (strlen(path) >= VitaPathSize) { errno = ENAMETOOLONG; return false; }
    VitaFile* entry = calloc(1, sizeof(*entry));
    if (!entry) { errno = ENOMEM; return false; }
    entry->fd = fd;
    strcpy(entry->path, path);
    LockIoState();
    entry->next = s_files;
    s_files = entry;
    UnlockIoState();
    return true;
}

static int TrackFile(int fd, const char* path)
{
    if (fd < 0 || RememberFile(fd, path)) return fd;
    int error = errno;
    close(fd);
    errno = error;
    return -1;
}

static void ForgetFile(int fd)
{
    LockIoState();
    VitaFile** slot = &s_files;
    while (*slot && (*slot)->fd != fd) slot = &(*slot)->next;
    VitaFile* file = *slot;
    if (file) *slot = file->next;
    UnlockIoState();
    if (!file) return;
    while (file->ranges)
    {
        VitaRange* next = file->ranges->next;
        free(file->ranges);
        file->ranges = next;
    }
    free(file);
}

static bool SameOrChild(const char* name, const char* root, size_t len)
{
    return !strncasecmp(name, root, len) && (!name[len] || name[len] == '/');
}

static void UpdatePaths(const char* oldPath, const char* newPath)
{
    size_t oldLen = strlen(oldPath);
    size_t newLen = newPath ? strlen(newPath) : 0;
    LockIoState();
    for (VitaFile* p = s_files; p; p = p->next)
    {
        if (SameOrChild(p->path, oldPath, oldLen))
        {
            size_t rest = strlen(p->path + oldLen) + 1;
            if (newPath && newLen + rest <= sizeof(p->path))
            {
                memmove(p->path + newLen, p->path + oldLen, rest);
                memcpy(p->path, newPath, newLen);
            }
            else p->path[0] = 0;
        }
        else if (newPath && !strcasecmp(p->path, newPath))
            p->path[0] = 0; // previous destination remains open but unlinked
    }
    UnlockIoState();
}

static int AdjustRanges(VitaFile* file, uint64_t start, uint64_t end, int type)
{
    if (type != 2 && file->path[0])
    {
        for (VitaFile* other = s_files; other; other = other->next)
        {
            if (other == file || !other->ranges || strcasecmp(file->path, other->path)) continue;
            for (VitaRange* r = other->ranges; r; r = r->next)
                if ((type || r->type) && start < r->end && end > r->start) return EAGAIN;
        }
    }

    // Keep own ranges disjoint. Allocate before modifying a range, so an
    // allocation failure cannot release a previously held lock.
    VitaRange* add = type != 2 ? malloc(sizeof(*add)) : NULL;
    if (type != 2 && !add) return ENOMEM;
    VitaRange** slot = &file->ranges;
    while (*slot)
    {
        VitaRange* r = *slot;
        if (start < r->end && end > r->start)
        {
            if (r->start < start && end < r->end)
            {
                VitaRange* tail = malloc(sizeof(*tail));
                if (!tail) { free(add); return ENOMEM; }
                *tail = (VitaRange){end, r->end, r->type, r->next};
                r->end = start;
                r->next = tail;
                break;
            }
            if (r->start < start) r->end = start;
            else if (r->end > end) r->start = end;
            else
            {
                *slot = r->next;
                free(r);
                continue;
            }
        }
        slot = &r->next;
    }
    if (add)
    {
        *add = (VitaRange){start, end, type, file->ranges};
        file->ranges = add;
    }
    return 0;
}

int32_t SystemNative_LockFileRegion(intptr_t fd, int64_t offset, int64_t length, int16_t type)
{
    if (offset < 0 || length < 0 || type < 0 || type > 2) { errno = EINVAL; return -1; }
    uint64_t end = length ? (uint64_t)offset + (uint64_t)length : UINT64_MAX;
    LockIoState();
    VitaFile* file = FindFile(fd);
    int error = file ? AdjustRanges(file, offset, end, type) : ENOTSUP;
    UnlockIoState();
    if (error) { errno = error; return -1; }
    return 0;
}
