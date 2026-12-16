// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

// VitaSDK exposes poll on newlib descriptors. Managed socket engines expect
// edge-triggered notifications. Rearm a direction on would-block as in libnx.
#include <psp2/kernel/threadmgr.h>
#include <poll.h>

static const size_t SocketEventBufferElementSize = sizeof(SocketEvent);

typedef struct VitaWatch
{
    int fd;
    int interest;
    int armed;
    uintptr_t data;
    struct VitaWatch* next;
} VitaWatch;

typedef struct VitaPort
{
    int id;
    VitaWatch* head;
    struct VitaPort* next;
} VitaPort;

static VitaPort* s_ports;
static unsigned char s_lock;
static int s_nextId;

static void LockPorts(void)
{
    while (__atomic_test_and_set(&s_lock, __ATOMIC_ACQUIRE))
        sceKernelDelayThread(1);
}

static void UnlockPorts(void) { __atomic_clear(&s_lock, __ATOMIC_RELEASE); }

static VitaPort* FindPort(int id)
{
    for (VitaPort* p = s_ports; p; p = p->next)
        if (p->id == id) return p;
    return NULL;
}

static int32_t CreateSocketEventPortInner(int32_t* id)
{
    *id = -1;
    VitaPort* p = calloc(1, sizeof(*p));
    if (!p) return Error_ENOMEM;
    LockPorts();
    do
    {
        s_nextId = s_nextId == INT_MAX ? 1 : s_nextId + 1;
    } while (FindPort(s_nextId));
    *id = p->id = s_nextId;
    p->next = s_ports;
    s_ports = p;
    UnlockPorts();
    return Error_SUCCESS;
}

static int32_t CloseSocketEventPortInner(int32_t id)
{
    LockPorts();
    VitaPort** link = &s_ports;
    while (*link && (*link)->id != id) link = &(*link)->next;
    VitaPort* p = *link;
    if (p) *link = p->next;
    UnlockPorts();
    if (!p) return Error_EBADF;
    while (p->head)
    {
        VitaWatch* w = p->head;
        p->head = w->next;
        free(w);
    }
    free(p);
    return Error_SUCCESS;
}

static int32_t TryChangeSocketEventRegistrationInner(int32_t id, int32_t fd, SocketEvents current,
                                                     SocketEvents requested, uintptr_t data)
{
    LockPorts();
    VitaPort* p = FindPort(id);
    if (!p) { UnlockPorts(); return Error_EBADF; }
    VitaWatch** link = &p->head;
    while (*link && (*link)->fd != fd) link = &(*link)->next;
    if (!requested)
    {
        VitaWatch* w = *link;
        if (w) { *link = w->next; free(w); }
    }
    else
    {
        if (!*link) *link = calloc(1, sizeof(VitaWatch));
        if (!*link) { UnlockPorts(); return Error_ENOMEM; }
        (*link)->fd = fd;
        (*link)->data = data;
        (*link)->interest = (*link)->armed = requested;
    }
    UnlockPorts();
    return Error_SUCCESS;
}

static void VitaRearm(int fd, int direction)
{
    int saved = errno;
    if (saved != EAGAIN && saved != EWOULDBLOCK && saved != EINPROGRESS) return;
    LockPorts();
    for (VitaPort* p = s_ports; p; p = p->next)
        for (VitaWatch* w = p->head; w; w = w->next)
            if (w->fd == fd) w->armed |= w->interest & direction;
    UnlockPorts();
    errno = saved;
}

void VitaRemoveDescriptor(int fd)
{
    LockPorts();
    for (VitaPort* p = s_ports; p; p = p->next)
    {
        VitaWatch** link = &p->head;
        while (*link && (*link)->fd != fd) link = &(*link)->next;
        VitaWatch* w = *link;
        if (w) { *link = w->next; free(w); }
    }
    UnlockPorts();
}

static int32_t WaitForSocketEventsInner(int32_t id, SocketEvent* output, int32_t* count)
{
    if (*count <= 0) return Error_EINVAL;
    for (;;)
    {
        LockPorts();
        VitaPort* p = FindPort(id);
        if (!p) { UnlockPorts(); return Error_EBADF; }
        int n = 0;
        bool active = false;
        for (VitaWatch* w = p->head; w && n < *count; w = w->next)
        {
            struct pollfd item = { .fd = w->fd };
            if (w->armed & (SocketEvents_SA_READ | SocketEvents_SA_READCLOSE)) item.events |= POLLIN;
            if (w->armed & SocketEvents_SA_WRITE) item.events |= POLLOUT;
            if (!item.events) continue;
            active = true;
            // Keep the descriptor alive through the nonblocking poll only.
            if (poll(&item, 1, 0) < 0)
            {
                int32_t error = SystemNative_ConvertErrorPlatformToPal(errno);
                if (error == Error_EINTR) continue;
                UnlockPorts();
                return error;
            }
            int events = 0;
            if (item.revents & POLLIN) events |= SocketEvents_SA_READ;
            if (item.revents & POLLOUT) events |= SocketEvents_SA_WRITE;
            if (item.revents & POLLHUP) events |= SocketEvents_SA_CLOSE;
            if (item.revents & (POLLERR | POLLNVAL)) events |= SocketEvents_SA_ERROR;
            if (!events) continue;
            output[n++] = (SocketEvent){ .Data = w->data, .Events = events };
            w->armed &= ~events;
            if (events & SocketEvents_SA_READ) w->armed &= ~SocketEvents_SA_READCLOSE;
            if (events & (SocketEvents_SA_CLOSE | SocketEvents_SA_ERROR)) w->armed = 0;
        }
        UnlockPorts();
        if (n) { *count = n; return Error_SUCCESS; }
        if (sceKernelDelayThread(active ? 2000 : 10000) < 0) return Error_EIO;
    }
}
