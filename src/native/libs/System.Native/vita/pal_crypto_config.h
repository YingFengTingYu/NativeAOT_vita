// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

#pragma once
#include <time.h>
#include <stdint.h>
#include <errno.h>
#include <dirent.h>

#ifndef NAME_MAX
#define NAME_MAX (sizeof(((struct dirent*)0)->d_name) - 1)
#endif

// OpenSSL supplies a normalized UTC date for OCSP. A local-time mktime
// conversion would incorrectly apply the device's time zone.
static inline time_t VitaAsn1TimeUtc(const struct tm* t)
{
    static const int beforeMonth[] = { 0,31,59,90,120,151,181,212,243,273,304,334 };
    int year = t->tm_year + 1900;
    if (year < 1 || year > 9999 || (unsigned)t->tm_mon >= 12) { errno = EINVAL; return (time_t)-1; }
    int prev = year - 1;
    int leap = year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
    int64_t days = 365LL * prev + prev / 4 - prev / 100 + prev / 400 - 719162;
    days += beforeMonth[t->tm_mon] + (leap && t->tm_mon >= 2) + t->tm_mday - 1;
    int64_t seconds = days * 86400 + t->tm_hour * 3600 + t->tm_min * 60 + t->tm_sec;
    if ((int64_t)(time_t)seconds != seconds) { errno = EOVERFLOW; return (time_t)-1; }
    return (time_t)seconds;
}
#define timegm VitaAsn1TimeUtc

// Features of the SHA-256 pinned VitaSDK OpenSSL 1.1.1 build.
#define HAVE_OPENSSL_EC2M 1
#define HAVE_OPENSSL_ALPN 1
#define HAVE_OPENSSL_CHACHA20POLY1305 1
#define HAVE_OPENSSL_SHA3_SQUEEZE 0
#define HAVE_OPENSSL_EVP_PKEY_SIGN_MESSAGE_INIT 0
#define HAVE_OPENSSL_ENGINE 0
