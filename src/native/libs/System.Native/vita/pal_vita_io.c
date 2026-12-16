// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include <fcntl.h>
#include <unistd.h>
#include <sys/stat.h>
#include <strings.h>
#include <poll.h>
#include <psp2/kernel/threadmgr.h>
#include <psp2/kernel/clib.h>
#include <psp2/kernel/rng.h>
#include <psp2/kernel/sysmem.h>
#include "pal_io.h"
#include "pal_uid.h"
#include <psp2/appmgr.h>
#include <sys/time.h>
#include "pal_time.h"
#include "pal_mount.h"
#include "pal_console.h"
#include "pal_process.h"

// Keep room for Vita device names and directory components.
enum { VitaPathSize = 1024 };

// Managed paths are normalized with Unix rules. At the root '/app0:/...'
// and '/ux0:/...' denote Vita devices. Unqualified paths start on app0.
static const char* NativePath(const char* path, char* local)
{
    if (!path) { errno = EINVAL; return NULL; }
    if (path[0] == '/') path++;
    const char* colon = strchr(path, ':');
    const char* slash = strchr(path, '/');
    if (colon && (!slash || colon < slash))
        return path;
    if (snprintf(local, VitaPathSize, "app0:/%s", path) >= VitaPathSize)
    {
        errno = ENAMETOOLONG;
        return NULL;
    }
    return local;
}

static unsigned char s_ioLock;
static char s_cwd[VitaPathSize] = "/";

static void LockIoState(void)
{
    while (__atomic_test_and_set(&s_ioLock, __ATOMIC_ACQUIRE))
        sceKernelDelayThread(1);
}

#include "pal_vita_files.h"
#include "pal_vita_notify.h"

char* SystemNative_GetCwd(char* buffer, int32_t length)
{
    LockIoState();
    size_t count = strlen(s_cwd) + 1;
    bool fits = length > 0 && count <= (size_t)length;
    if (fits) memcpy(buffer, s_cwd, count);
    __atomic_clear(&s_ioLock, __ATOMIC_RELEASE);
    if (!fits) { errno = ERANGE; return NULL; }
    return buffer;
}

int32_t SystemNative_ChDir(const char* path)
{
    // System.IO passes an absolute normalized path. Keep this logical Unix
    // directory separate from newlib's per-device working directories.
    if (!path || path[0] != '/') { errno = EINVAL; return -1; }
    if (strlen(path) >= VitaPathSize) { errno = ENAMETOOLONG; return -1; }
    FileStatus info;
    if (SystemNative_Stat(path, &info)) return -1;
    if (!S_ISDIR(info.Mode)) { errno = ENOTDIR; return -1; }
    LockIoState();
    strcpy(s_cwd, path);
    __atomic_clear(&s_ioLock, __ATOMIC_RELEASE);
    return 0;
}

char* SystemNative_MkdTemp(char* pattern)
{
    size_t size = strlen(pattern);
    if (size < 6 || strcmp(pattern + size - 6, "XXXXXX")) { errno = EINVAL; return NULL; }
    // newlib's mkdtemp may report ENOSYS. Let mkdir reserve the name
    // atomically, with random names and bounded retries on collisions.
    for (int attempt = 0; attempt < 128; ++attempt)
    {
        uint8_t random[6];
        if (sceKernelGetRandomNumber(random, sizeof(random)) < 0) { errno = EIO; return NULL; }
        for (int i = 0; i < 6; ++i)
            pattern[size - 6 + i] = "abcdefghijklmnopqrstuvwxyz234567"[random[i] & 31];
        if (SystemNative_MkDir(pattern, 0700) == 0) return pattern;
        if (errno != EEXIST) return NULL;
    }
    errno = EEXIST;
    return NULL;
}

intptr_t SystemNative_MksTemps(char* pattern, int32_t suffixLength)
{
    if (suffixLength < 0) { errno = EINVAL; return -1; }
    char local[VitaPathSize];
    char* path = (char*)NativePath(pattern, local);
    if (!path) return -1;
    int fd = mkstemps(path, suffixLength);
    if (fd >= 0 && path == local) strcpy(pattern, local + strlen("app0:/"));
    fd = TrackFile(fd, path);
    if (fd >= 0) NotifyPath(path, VitaCreate);
    return fd;
}

int32_t SystemNative_GetSpaceInfoForMountPoint(const char* name, MountPointInformation* info)
{
    char local[VitaPathSize];
    const char* path = NativePath(name, local);
    if (!path) return -1;
    const char* colon = strchr(path, ':');
    char device[32];
    if (!colon || colon == path || colon - path > sizeof(device) - 2) { errno = EINVAL; return -1; }
    size_t n = (size_t)(colon - path + 1);
    memcpy(device, path, n);
    device[n] = 0;
    uint64_t total = 0, available = 0;
    if (sceAppMgrGetDevInfo(device, &total, &available) < 0) { errno = ENODEV; return -1; }
    if (!total || available > total) { errno = EIO; return -1; }
    info->AvailableFreeSpace = info->TotalFreeSpace = available;
    info->TotalSize = total;
    return 0;
}

static int CheckTimes(TimeSpec* times)
{
    for (int i = 0; i < 2; ++i)
    {
        if ((time_t)times[i].tv_sec != times[i].tv_sec) { errno = EOVERFLOW; return -1; }
        if ((uint64_t)times[i].tv_nsec >= 1000000000) { errno = EINVAL; return -1; }
    }
    return 0;
}

int32_t SystemNative_UTimensat(const char* path, TimeSpec* times)
{
    char local[VitaPathSize];
    const char* p = NativePath(path, local);
    if (!p || CheckTimes(times)) return -1;
    struct timeval values[2];
    for (int i = 0; i < 2; ++i)
        values[i] = (struct timeval){times[i].tv_sec, times[i].tv_nsec / 1000};
    if (utimes(p, values)) return -1;
    // The managed watcher dispatches one inotify event type per record.
    NotifyPath(p, VitaAttrib);
    return 0;
}

int32_t SystemNative_FUTimens(intptr_t fd, TimeSpec* times)
{
    if (CheckTimes(times)) return -1;
    struct timespec values[2];
    for (int i = 0; i < 2; ++i)
        values[i] = (struct timespec){times[i].tv_sec, times[i].tv_nsec};
    if (futimens(fd, values)) return -1;
    NotifyFd(fd, VitaAttrib);
    return 0;
}

int32_t SystemNative_Access(const char* path, int32_t mode)
{
    char local[VitaPathSize];
    const char* p = NativePath(path, local);
    return p ? access(p, mode) : -1;
}

intptr_t SystemNative_Open(const char* path, int32_t flags, int32_t mode)
{
    int f;
    switch (flags & PAL_O_ACCESS_MODE_MASK)
    {
        case PAL_O_RDONLY: f = O_RDONLY; break;
        case PAL_O_WRONLY: f = O_WRONLY; break;
        case PAL_O_RDWR: f = O_RDWR; break;
        default: errno = EINVAL; return -1;
    }
    // No exec or symbolic links on these Vita mounts.
    if (flags & ~(PAL_O_ACCESS_MODE_MASK | PAL_O_CREAT | PAL_O_TRUNC | PAL_O_EXCL |
                  PAL_O_CLOEXEC | PAL_O_NOFOLLOW | PAL_O_SYNC))
    {
        errno = ENOTSUP;
        return -1;
    }
    if (flags & PAL_O_CREAT) f |= O_CREAT;
    if (flags & PAL_O_EXCL) f |= O_EXCL;
    if (flags & PAL_O_TRUNC) f |= O_TRUNC;
    if (flags & PAL_O_SYNC) f |= O_SYNC;
    char local[VitaPathSize];
    const char* p = NativePath(path, local);
    if (!p) return -1;
    bool created = (f & O_CREAT) && ((f & O_EXCL) || access(p, F_OK) < 0);
    int fd = TrackFile(open(p, f, mode), p);
    if (fd >= 0 && created) NotifyPath(p, VitaCreate);
    else if (fd >= 0 && (f & O_TRUNC)) NotifyPath(p, VitaModify);
    return fd;
}

static void ConvertStat(const struct stat* s, FileStatus* output)
{
    *output = (FileStatus){
        .Mode = s->st_mode, .Uid = s->st_uid, .Gid = s->st_gid, .Size = s->st_size,
        .ATime = s->st_atime, .MTime = s->st_mtime, .CTime = s->st_ctime,
        .Dev = s->st_dev, .RDev = s->st_rdev, .Ino = s->st_ino, .HardLinkCount = s->st_nlink
    };
}

int32_t SystemNative_Stat(const char* path, FileStatus* output)
{
    char local[VitaPathSize];
    const char* p = NativePath(path, local);
    struct stat s;
    if (!p || stat(p, &s) < 0) return -1;
    ConvertStat(&s, output);
    return 0;
}

int32_t SystemNative_LStat(const char* path, FileStatus* output)
{
    return SystemNative_Stat(path, output);
}

// newlib fstat fails for Vita message pipes. Track only descriptors that
// were actually created by pipe() or duplicated from one of those endpoints.
typedef struct PipeEnd
{
    int fd;
    struct PipeEnd* next;
} PipeEnd;
static PipeEnd* s_pipeEnds;

static bool TrackPipe(int fd)
{
    PipeEnd* end = malloc(sizeof(*end));
    if (!end) return false;
    LockIoState();
    *end = (PipeEnd){fd, s_pipeEnds};
    s_pipeEnds = end;
    __atomic_clear(&s_ioLock, __ATOMIC_RELEASE);
    return true;
}

static bool IsPipe(int fd, bool remove)
{
    LockIoState();
    PipeEnd** slot = &s_pipeEnds;
    while (*slot && (*slot)->fd != fd) slot = &(*slot)->next;
    PipeEnd* found = *slot;
    bool present = found != NULL;
    if (remove && present) *slot = found->next;
    __atomic_clear(&s_ioLock, __ATOMIC_RELEASE);
    if (remove) free(found);
    return present;
}

int32_t SystemNative_FStat(intptr_t fd, FileStatus* output)
{
    if (IsPipe(fd, false))
    {
        *output = (FileStatus){ .Mode = S_IFIFO | 0600 };
        return 0;
    }
    struct stat s;
    if (fstat(fd, &s) < 0) return -1;
    ConvertStat(&s, output);
    return 0;
}

// Vita storage has no hard links. FileSystem.LinkOrCopyFile explicitly
// handles EOPNOTSUPP by copying into a newly created destination.
int32_t SystemNative_Link(const char* source, const char* target)
{
    errno = EOPNOTSUPP;
    return -1;
}

int32_t SystemNative_CopyFile(intptr_t source, intptr_t destination, int64_t size)
{
    if (size < 0) { errno = EINVAL; return -1; }
    unsigned char bytes[4096];
    while (size > 0)
    {
        ssize_t count;
        do { count = read(source, bytes, size < sizeof(bytes) ? (size_t)size : sizeof(bytes)); }
        while (count < 0 && errno == EINTR);
        if (count < 0) return -1;
        if (count == 0) { errno = EIO; return -1; }
        for (ssize_t offset = 0; offset < count;)
        {
            ssize_t done = write(destination, bytes + offset, count - offset);
            if (done < 0 && errno == EINTR) continue;
            if (done < 0) return -1;
            if (done == 0) { errno = EIO; return -1; }
            offset += done;
        }
        size -= count;
    }
    NotifyFd(destination, VitaModify);
    return 0;
}

intptr_t SystemNative_Dup(intptr_t fd)
{
    int copy = dup(fd);
    if (copy >= 0 && IsPipe(fd, false) && !TrackPipe(copy))
    {
        close(copy);
        errno = ENOMEM;
        return -1;
    }
    return copy;
}

int32_t SystemNative_Pipe(int32_t ends[2], int32_t flags)
{
    if (flags & ~(PAL_O_CLOEXEC | PAL_O_NONBLOCK_READ | PAL_O_NONBLOCK_WRITE))
    {
        errno = EINVAL;
        return -1;
    }
    // Vita applications cannot exec a child. Neither endpoint can be inherited.
    int fds[2];
    if (pipe(fds) < 0) return -1;
    for (int i = 0; i < 2; ++i)
    {
        if (flags & (i ? PAL_O_NONBLOCK_WRITE : PAL_O_NONBLOCK_READ))
        {
            int mode = fcntl(fds[i], F_GETFL, 0);
            if (mode < 0 || fcntl(fds[i], F_SETFL, mode | O_NONBLOCK) < 0)
            {
                int error = errno;
                close(fds[0]);
                close(fds[1]);
                errno = error;
                return -1;
            }
        }
        ends[i] = fds[i];
    }
    if (!TrackPipe(fds[0]) || !TrackPipe(fds[1]))
    {
        IsPipe(fds[0], true);
        close(fds[0]);
        close(fds[1]);
        errno = ENOMEM;
        return -1;
    }
    return 0;
}

int32_t SystemNative_IsAtomicNonInheritablePipeCreationSupported(void) { return 0; }
int32_t SystemNative_FcntlCanGetSetPipeSz(void) { return 0; }
int32_t SystemNative_FcntlGetPipeSz(intptr_t fd) { errno = ENOTSUP; return -1; }
int32_t SystemNative_FcntlSetPipeSz(intptr_t fd, int32_t bytes) { errno = ENOTSUP; return -1; }

int32_t SystemNative_StdinReady(void)
{
    struct pollfd item = {.fd = STDIN_FILENO, .events = POLLIN};
    return poll(&item, 1, 0) > 0 && (item.revents & POLLIN) != 0;
}

void SystemNative_SysLog(SysLogPriority priority, const char* message, const char* arg)
{
    const char* text = arg ? arg : message;
    if (text) sceClibPrintf("%s", text);
}

void VitaRemoveDescriptor(int fd);
int32_t SystemNative_Close(intptr_t fd)
{
    CloseNotifications(fd);
    ForgetFile(fd);
    IsPipe(fd, true);
    VitaRemoveDescriptor(fd);
    return close(fd);
}
int32_t SystemNative_FSync(intptr_t fd) { return fsync(fd); }
int32_t SystemNative_FTruncate(intptr_t fd, int64_t length)
{
    if (length != (off_t)length) { errno = EOVERFLOW; return -1; }
    if (ftruncate(fd, (off_t)length)) return -1;
    NotifyFd(fd, VitaModify);
    return 0;
}

int64_t SystemNative_LSeek(intptr_t fd, int64_t offset, int32_t whence)
{
    if (offset != (off_t)offset) { errno = EOVERFLOW; return -1; }
    return lseek(fd, (off_t)offset, whence);
}

int32_t SystemNative_PRead(intptr_t fd, void* buffer, int32_t size, int64_t offset)
{
    if (offset != (off_t)offset) { errno = EOVERFLOW; return -1; }
    int result = pread(fd, buffer, size, (off_t)offset);
    if (result > 0) NotifyFd(fd, VitaAccess);
    return result;
}

int32_t SystemNative_PWrite(intptr_t fd, void* buffer, int32_t size, int64_t offset)
{
    if (offset != (off_t)offset) { errno = EOVERFLOW; return -1; }
    int result = pwrite(fd, buffer, size, (off_t)offset);
    if (result > 0) NotifyFd(fd, VitaModify);
    return result;
}

int32_t SystemNative_Read(intptr_t fd, void* buffer, int32_t size)
{
    if (size < 0) { errno = EINVAL; return -1; }
    int result = ReadWithNotifications(fd, buffer, size);
    if (result > 0) NotifyFd(fd, VitaAccess);
    return result;
}
int32_t SystemNative_Write(intptr_t fd, const void* buffer, int32_t size)
{
    if (fd == STDOUT_FILENO || fd == STDERR_FILENO)
    {
        // The format is fixed. Text supplied by an app is never interpreted.
        if (!size) return 0;
        int written = sceClibPrintf("%.*s", size, (const char*)buffer);
        if (written < 0) { errno = EIO; return -1; }
        return size;
    }
    int result = write(fd, buffer, size);
    if (result > 0) NotifyFd(fd, VitaModify);
    return result;
}

int32_t SystemNative_ReadFromNonblocking(intptr_t fd, void* buffer, int32_t size)
{
    return SystemNative_Read(fd, buffer, size);
}

int32_t SystemNative_WriteToNonblocking(intptr_t fd, const void* buffer, int32_t size)
{
    return SystemNative_Write(fd, buffer, size);
}

int32_t SystemNative_FcntlGetFD(intptr_t fd) { return fcntl(fd, F_GETFD); }
int32_t SystemNative_FcntlSetIsNonBlocking(intptr_t fd, int32_t value)
{
    int flags = fcntl(fd, F_GETFL);
    if (flags < 0) return -1;
    return fcntl(fd, F_SETFL, value ? flags | O_NONBLOCK : flags & ~O_NONBLOCK);
}

int32_t SystemNative_FcntlGetIsNonBlocking(intptr_t fd, int32_t* value)
{
    int flags = fcntl(fd, F_GETFL);
    if (flags < 0) return -1;
    *value = (flags & O_NONBLOCK) != 0;
    return 0;
}

int32_t SystemNative_ReadLink(const char* path, char* output, int32_t size)
{
    // Vita mounts do not expose symbolic links. Preserve ENOENT for
    // missing paths and report EINVAL for an existing non-link.
    FileStatus status;
    if (SystemNative_Stat(path, &status) == 0) errno = EINVAL;
    return -1;
}

int32_t SystemNative_Unlink(const char* path)
{
    char local[VitaPathSize];
    const char* p = NativePath(path, local);
    if (!p || unlink(p)) return -1;
    UpdatePaths(p, NULL);
    NotifyPath(p, VitaDelete);
    return 0;
}

int32_t SystemNative_Rename(const char* oldPath, const char* newPath)
{
    char one[VitaPathSize], two[VitaPathSize];
    const char* from = NativePath(oldPath, one);
    const char* to = NativePath(newPath, two);
    if (!from || !to) return -1;
    struct stat state;
    uint32_t directory = !stat(from, &state) && S_ISDIR(state.st_mode) ? VitaDir : 0;
    if (rename(from, to)) return -1;
    UpdatePaths(from, to);
    LockIoState();
    if (++s_moveCookie == 0) ++s_moveCookie;
    EmitPath(from, VitaFrom | directory, s_moveCookie);
    EmitPath(to, VitaTo | directory, s_moveCookie);
    UnlockIoState();
    return 0;
}

int32_t SystemNative_MkDir(const char* path, int32_t mode)
{
    char local[VitaPathSize];
    const char* p = NativePath(path, local);
    if (!p || mkdir(p, mode)) return -1;
    NotifyPath(p, VitaCreate | VitaDir);
    return 0;
}

int32_t SystemNative_RmDir(const char* path)
{
    char local[VitaPathSize];
    const char* p = NativePath(path, local);
    if (!p || rmdir(p)) return -1;
    NotifyPath(p, VitaDelete | VitaDir);
    return 0;
}

DIR* SystemNative_OpenDir(const char* path)
{
    char local[VitaPathSize];
    const char* p = NativePath(path, local);
    return p ? opendir(p) : NULL;
}

int32_t SystemNative_CloseDir(DIR* dir) { return closedir(dir); }
int32_t SystemNative_ReadDir(DIR* dir, DirectoryEntry* output)
{
    errno = 0;
    struct dirent* entry = readdir(dir);
    *output = (DirectoryEntry){0};
    if (!entry) return errno ? errno : -1;
    output->Name = entry->d_name;
    output->NameLength = (int32_t)strlen(output->Name);
    output->InodeType = SCE_S_ISDIR(entry->d_stat.st_mode) ? PAL_DT_DIR : PAL_DT_REG;
    return 0;
}

// No Unix file locking, advisory prefetch or allocation reservations on Vita.
uint32_t SystemNative_FileSystemSupportsLocking(intptr_t fd, int32_t op, int32_t writeAccess) { return 0; }
int32_t SystemNative_FLock(intptr_t fd, int32_t op) { errno = ENOTSUP; return -1; }
int32_t SystemNative_FAllocate(intptr_t fd, int64_t offset, int64_t length) { errno = ENOTSUP; return -1; }
int32_t SystemNative_PosixFAdvise(intptr_t fd, int64_t offset, int64_t length, int32_t advice) { return ENOTSUP; }
int32_t SystemNative_LChflagsCanSetHiddenFlag(void) { return 0; }
int32_t SystemNative_CanGetHiddenFlag(void) { return 0; }

// Vita has no Unix account database or supplementary groups. The ownership
// model matches newlib's stat metadata on the application and user mounts.
uint32_t SystemNative_GetEUid(void) { return 0; }
uint32_t SystemNative_GetEGid(void) { return 0; }
int32_t SystemNative_GetGroups(int32_t count, uint32_t* groups)
{
    if (count < 0) { errno = EINVAL; return -1; }
    return 0;
}
int32_t SystemNative_GetPwUidR(uint32_t uid, Passwd* pwd, char* buf, int32_t len)
{
    // Vita has no Unix account database. Map the sole local user to the
    // title's writable directory, following the getpwuid_r buffer contract.
    extern const char VitaUserProfile[];
    static const char user[] = "vita";
    if (!pwd || !buf || len < 0) return EINVAL;
    *pwd = (Passwd){0};
    if (uid != SystemNative_GetEUid()) return -1;
    size_t homeSize = strlen(VitaUserProfile) + 1;
    if ((size_t)len < sizeof(user) + homeSize) return ERANGE;
    pwd->Name = memcpy(buf, user, sizeof(user));
    pwd->HomeDirectory = memcpy(buf + sizeof(user), VitaUserProfile, homeSize);
    pwd->UserId = uid;
    pwd->GroupId = SystemNative_GetEGid();
    return 0;
}

// Console streams are redirected to the Vita debug channel. There is no
// interactive termios device, terminal capability database or SIGWINCH.
int32_t SystemNative_InitializeTerminalAndSignalHandling(void)
{
    return setvbuf(stdout, NULL, _IONBF, 0) == 0 && setvbuf(stderr, NULL, _IONBF, 0) == 0;
}
void SystemNative_UninitializeTerminal(void) { fflush(stdout); fflush(stderr); }
int32_t SystemNative_IsATty(intptr_t fd) { errno = ENOTTY; return 0; }
int32_t SystemNative_GetWindowSize(intptr_t fd, WinSize* output) { errno = ENOTTY; return -1; }
void SystemNative_SetKeypadXmit(intptr_t fd, const char* text) { errno = ENOTTY; }
void SystemNative_SetTerminalInvalidationHandler(void (*handler)(void)) { errno = ENOTTY; }
void SystemNative_InitializeConsoleBeforeRead(uint8_t minimum, uint8_t timeout) { errno = ENOTTY; }
void SystemNative_UninitializeConsoleAfterRead(void) { errno = ENOTTY; }
void SystemNative_GetControlCharacters(int32_t* names, uint8_t* values, int32_t count, uint8_t* disabled)
{
    *disabled = 0xff;
    if (count > 0) memset(values, *disabled, count);
    errno = ENOTTY;
}
int32_t SystemNative_ReadStdin(void* buffer, int32_t size) { return read(STDIN_FILENO, buffer, size); }
int32_t SystemNative_Poll(PollEvent* events, uint32_t count, int32_t ms, uint32_t* ready)
{
    return Common_Poll(events, count, ms, ready);
}

// The SDK has scalar positional I/O but lacks readv/writev. A short
// transfer terminates the operation, including EOF and partial writes.
static int64_t Transfer(intptr_t fd, IOVector* vectors, int32_t count, int64_t offset, bool writeData, bool positional)
{
    if (count < 0 || (count > 0 && !vectors) || (positional && offset < 0)) { errno = EINVAL; return -1; }
    int64_t total = 0;
    for (int32_t i = 0; i < count; i++)
    {
        uintptr_t size = vectors[i].Count;
        if (size == 0) continue;
        if (size > INT_MAX || offset > INT64_MAX - total - size)
        {
            errno = EOVERFLOW;
            return total ? total : -1;
        }
        uint8_t* p = vectors[i].Base;
        int32_t n;
        if (positional)
            n = writeData ? SystemNative_PWrite(fd, p, size, offset + total) : SystemNative_PRead(fd, p, size, offset + total);
        else
            n = writeData ? SystemNative_Write(fd, p, size) : SystemNative_Read(fd, p, size);
        if (n < 0) return total ? total : -1;
        total += n;
        if ((uintptr_t)n < size) break;
    }
    return total;
}
int64_t SystemNative_PReadV(intptr_t fd, IOVector* v, int32_t n, int64_t offset) { return Transfer(fd, v, n, offset, false, true); }
int64_t SystemNative_PWriteV(intptr_t fd, IOVector* v, int32_t n, int64_t offset) { return Transfer(fd, v, n, offset, true, true); }
int64_t SystemNative_ReadV(intptr_t fd, IOVector* v, int32_t n) { return Transfer(fd, v, n, 0, false, false); }
int64_t SystemNative_WriteV(intptr_t fd, IOVector* v, int32_t n) { return Transfer(fd, v, n, 0, true, false); }

int32_t SystemNative_ChMod(const char* path, int32_t mode)
{
    char local[VitaPathSize];
    const char* p = NativePath(path, local);
    return p ? chmod(p, mode) : -1;
}
int32_t SystemNative_FChMod(intptr_t fd, int32_t mode) { return fchmod(fd, mode); }
int32_t SystemNative_FcntlSetFD(intptr_t fd, int32_t flags) { return fcntl(fd, F_SETFD, flags); }

int64_t SystemNative_SysConf(int32_t name)
{
    if (name == PAL_SC_PAGESIZE) return 4096;
    if (name == PAL_SC_CLK_TCK) return CLOCKS_PER_SEC;
    errno = EINVAL;
    return -1;
}

// Vita does not support POSIX shared memory or memfd.
int32_t SystemNative_IsMemfdSupported(void) { return 0; }
intptr_t SystemNative_MemfdCreate(const char* name, int32_t readOnly) { errno = ENOTSUP; return -1; }
intptr_t SystemNative_ShmOpen(const char* name, int32_t flags, int32_t mode) { errno = ENOTSUP; return -1; }
int32_t SystemNative_ShmUnlink(const char* name) { errno = ENOTSUP; return -1; }
int32_t SystemNative_MAdvise(void* p, uint64_t size, int32_t advice) { errno = ENOTSUP; return -1; }
// Vita has no page-fault backed mapping. Materialize the requested range
// eagerly. A private view owns its copy and must never write it back.
typedef struct VitaView
{
    void* base;
    size_t size;
    SceUID block;
    struct VitaView* next;
} VitaView;
static VitaView* s_views;

void* VitaMapFile(uint64_t length, int32_t protection, int32_t flags, intptr_t fd, int64_t offset)
{
    if (offset < 0 || (offset & 4095) || !length || length > UINT32_MAX - 4095)
    {
        errno = EINVAL;
        return NULL;
    }
    if (fd < 0 || (protection != PAL_PROT_READ && protection != (PAL_PROT_READ | PAL_PROT_WRITE)) ||
        (flags != PAL_MAP_PRIVATE && !(flags == PAL_MAP_SHARED && protection == PAL_PROT_READ)))
    {
        errno = ENOTSUP;
        return NULL;
    }
    struct stat st;
    if (fstat(fd, &st) != 0) return NULL;
    if (!S_ISREG(st.st_mode) || offset >= st.st_size) { errno = EINVAL; return NULL; }
    size_t available = (uint64_t)(st.st_size - offset) < length ? (size_t)(st.st_size - offset) : (size_t)length;
    size_t rounded = ((size_t)length + 4095) & ~(size_t)4095;
    VitaView* v = calloc(1, sizeof(*v));
    if (!v) { errno = ENOMEM; return NULL; }
    v->block = sceKernelAllocMemBlock("NativeAOT.View", SCE_KERNEL_MEMBLOCK_TYPE_USER_MAIN_RW, rounded, NULL);
    if (v->block < 0 || sceKernelGetMemBlockBase(v->block, &v->base) < 0)
    {
        if (v->block >= 0) sceKernelFreeMemBlock(v->block);
        free(v);
        errno = ENOMEM;
        return NULL;
    }
    for (size_t pos = 0; pos < available;)
    {
        size_t left = available - pos;
        int32_t n = SystemNative_PRead(fd, (uint8_t*)v->base + pos, (int32_t)(left > 65536 ? 65536 : left), offset + pos);
        if (n < 0 && errno == EINTR) continue;
        if (n <= 0)
        {
            int error = n == 0 ? EIO : errno;
            sceKernelFreeMemBlock(v->block);
            free(v);
            errno = error;
            return NULL;
        }
        pos += n;
    }
    memset((uint8_t*)v->base + available, 0, rounded - available);
    v->size = (size_t)length;
    LockIoState();
    v->next = s_views;
    s_views = v;
    UnlockIoState();
    return v->base;
}

bool VitaUnmapFile(void* base, uint64_t length)
{
    LockIoState();
    VitaView** slot = &s_views;
    while (*slot && ((*slot)->base != base || (*slot)->size != length)) slot = &(*slot)->next;
    VitaView* v = *slot;
    if (v) *slot = v->next;
    UnlockIoState();
    if (!v) return false;
    int status = sceKernelFreeMemBlock(v->block);
    free(v);
    return status >= 0;
}

int32_t SystemNative_MSync(void* p, uint64_t size, int32_t flags)
{
    // Neither a read-only nor a copy-on-write view has dirty backing pages.
    LockIoState();
    for (VitaView* view = s_views; view; view = view->next)
    {
        if (view->base == p && size <= view->size)
        {
            UnlockIoState();
            return 0;
        }
    }
    UnlockIoState();
    errno = ENOTSUP;
    return -1;
}
