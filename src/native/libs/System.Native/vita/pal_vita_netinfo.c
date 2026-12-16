// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#include <arpa/inet.h>
#include <psp2/net/netctl.h>
#include "pal_errno.h"
#include "pal_interfaceaddresses.h"
#include "pal_networkchange.h"

// NetCtl exposes the default connection only. Do not invent MAC addresses,
// interface indices, transfer speeds or additional interfaces.
int32_t SystemNative_GetNetworkInterfaces(int32_t* count, NetworkInterfaceInfo** interfaces,
                                         int32_t* addresses, IpAddressInfo** list)
{
    if (!count || !interfaces || !addresses || !list) { errno = EFAULT; return -1; }
    *count = *addresses = 0;
    *interfaces = NULL;
    *list = NULL;
    SceNetCtlInfo info;
    struct in_addr addr, mask;
    if (sceNetCtlInetGetInfo(SCE_NETCTL_INFO_GET_IP_ADDRESS, &info) < 0 ||
        inet_pton(AF_INET, info.ip_address, &addr) != 1 ||
        sceNetCtlInetGetInfo(SCE_NETCTL_INFO_GET_NETMASK, &info) < 0 ||
        inet_pton(AF_INET, info.netmask, &mask) != 1)
    {
        errno = ENETDOWN;
        return -1;
    }
    if (addr.s_addr == 0) return 0;
    uint32_t bits = ntohl(mask.s_addr);
    if ((~bits & (~bits + 1)) != 0) { errno = EINVAL; return -1; }
    NetworkInterfaceInfo* nic = calloc(1, sizeof(*nic) + sizeof(IpAddressInfo));
    if (!nic) { errno = ENOMEM; return -1; }
    strcpy(nic->Name, "netctl-default");
    nic->HardwareType = NetworkInterfaceType_Unknown;
    nic->OperationalState = OperationalStatus_Up;
    nic->Speed = -1;
    if (sceNetCtlInetGetInfo(SCE_NETCTL_INFO_GET_MTU, &info) == 0) nic->Mtu = info.mtu;
    IpAddressInfo* ip = (IpAddressInfo*)(nic + 1);
    memcpy(ip->AddressBytes, &addr, 4);
    ip->NumAddressBytes = 4;
    ip->PrefixLength = (uint8_t)__builtin_popcount(bits);
    *count = *addresses = 1;
    *interfaces = nic;
    *list = ip;
    return 0;
}

// SceNetCtl events are not Unix routing sockets.
Error SystemNative_CreateNetworkChangeListenerSocket(intptr_t* fd)
{
    if (!fd) return Error_EFAULT;
    *fd = -1;
    return Error_ENOTSUP;
}
Error SystemNative_ReadEvents(intptr_t fd, NetworkChangeEvent callback) { return Error_ENOTSUP; }
