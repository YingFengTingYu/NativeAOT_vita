using Vita;
using System.Runtime.CompilerServices;
static unsafe class Program
{
    static int Main(string[] args)
    {
        int i = args.Length - 10000;
        switch (i >> 6)
        {
            case 0: Batch0(i); break;
            case 1: Batch1(i); break;
            case 2: Batch2(i); break;
            case 3: Batch3(i); break;
            case 4: Batch4(i); break;
            case 5: Batch5(i); break;
            case 6: Batch6(i); break;
            case 7: Batch7(i); break;
            case 8: Batch8(i); break;
            case 9: Batch9(i); break;
            case 10: Batch10(i); break;
            case 11: Batch11(i); break;
            case 12: Batch12(i); break;
            case 13: Batch13(i); break;
            case 14: Batch14(i); break;
            case 15: Batch15(i); break;
            case 16: Batch16(i); break;
            case 17: Batch17(i); break;
            case 18: Batch18(i); break;
            case 19: Batch19(i); break;
            case 20: Batch20(i); break;
            case 21: Batch21(i); break;
            case 22: Batch22(i); break;
            case 23: Batch23(i); break;
            case 24: Batch24(i); break;
            case 25: Batch25(i); break;
            case 26: Batch26(i); break;
            case 27: Batch27(i); break;
            case 28: Batch28(i); break;
            case 29: Batch29(i); break;
            case 30: Batch30(i); break;
            case 31: Batch31(i); break;
            case 32: Batch32(i); break;
            case 33: Batch33(i); break;
            case 34: Batch34(i); break;
            case 35: Batch35(i); break;
            case 36: Batch36(i); break;
        }
        return 0;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch0(int i)
    {
        switch (i)
        {
            case 0: Native.@__sceAppMgrGetAppState(default, default, default); break;
            case 1: Native.@__sceKernelCreateLwMutex(default, default, default, default); break;
            case 2: Native.@__stack_chk_fail(); break;
            case 3: Native.@_sceAppMgrAddContAddMount(default, default); break;
            case 4: Native.@_sceAppMgrAddContMount(default, default); break;
            case 5: Native.@_sceAppMgrAppDataMount(default, default); break;
            case 6: Native.@_sceAppMgrAppDataMountById(default, default, default, default); break;
            case 7: Native.@_sceAppMgrAppParamGetString(default, default, default, default); break;
            case 8: Native.@_sceAppMgrCheckRifGD(default, default, default); break;
            case 9: Native.@_sceAppMgrContentInstallPeriodStart(); break;
            case 10: Native.@_sceAppMgrContentInstallPeriodStop(); break;
            case 11: Native.@_sceAppMgrConvertVs0UserDrivePath(default, default, default, default); break;
            case 12: Native.@_sceAppMgrDeclareShellProcess2(default, default); break;
            case 13: Native.@_sceAppMgrForceUmount(default); break;
            case 14: Native.@_sceAppMgrGameDataMount(default, default, default, default); break;
            case 15: Native.@_sceAppMgrGetAppInfo(default, default, default); break;
            case 16: Native.@_sceAppMgrGetAppMgrState(default); break;
            case 17: Native.@_sceAppMgrGetAppParam(default, default); break;
            case 18: Native.@_sceAppMgrGetAppState(default, default, default); break;
            case 19: Native.@_sceAppMgrGetBootParam(default, default, default); break;
            case 20: Native.@_sceAppMgrGetCurrentBgmState(default, default); break;
            case 21: Native.@_sceAppMgrGetIdByName(default, default, default); break;
            case 22: Native.@_sceAppMgrGetNameById(default, default, default); break;
            case 23: Native.@_sceAppMgrGetRawPath(default, default, default, default); break;
            case 24: Native.@_sceAppMgrGetRawPathOfApp0ByAppIdForShell(default, default); break;
            case 25: Native.@_sceAppMgrGetSaveDataInfo(default, default, default, default); break;
            case 26: Native.@_sceAppMgrGetSaveDataInfoForSpecialExport(default, default, default); break;
            case 27: Native.@_sceAppMgrGetStatusByAppId(default, default); break;
            case 28: Native.@_sceAppMgrGetStatusById(default, default); break;
            case 29: Native.@_sceAppMgrGetStatusByName(default, default, default); break;
            case 30: Native.@_sceAppMgrGetSystemDataFilePlayReady(default, default); break;
            case 31: Native.@_sceAppMgrGetUserDirPath(default, default, default, default); break;
            case 32: Native.@_sceAppMgrGetVs0UserDataDrive(default); break;
            case 33: Native.@_sceAppMgrGetVs0UserModuleDrive(default); break;
            case 34: Native.@_sceAppMgrLaunchAppByUri2(default, default, default); break;
            case 35: Native.@_sceAppMgrLaunchVideoStreamingApp(default, default, default); break;
            case 36: Native.@_sceAppMgrLoadExec(default, default, default, default); break;
            case 37: Native.@_sceAppMgrLoadSaveDataSystemFile(default, default, default, default); break;
            case 38: Native.@_sceAppMgrLoopBackMount(default, default, default, default); break;
            case 39: Native.@_sceAppMgrMmsMount(default, default); break;
            case 40: Native.@_sceAppMgrPhotoMount(default, default); break;
            case 41: Native.@_sceAppMgrPspSaveDataRootMount(default); break;
            case 42: Native.@_sceAppMgrReceiveEvent(default); break;
            case 43: Native.@_sceAppMgrReceiveEventNum(default); break;
            case 44: Native.@_sceAppMgrReceiveSystemEvent(default); break;
            case 45: Native.@_sceAppMgrSaveDataAddMount(default); break;
            case 46: Native.@_sceAppMgrSetNetworkDisconnectionWarningDialogState(default, default); break;
            case 47: Native.@_sceAppMgrSetSystemDataFilePlayReady(default, default, default, default); break;
            case 48: Native.@_sceAppMgrThemeDataMount(default, default, default, default); break;
            case 49: Native.@_sceAppMgrTrophyMount(default, default, default); break;
            case 50: Native.@_sceAppMgrTrophyMountById(default, default, default, default); break;
            case 51: Native.@_sceAppMgrUmount(default); break;
            case 52: Native.@_sceAppMgrUpdateSaveDataParam(default, default); break;
            case 53: Native.@_sceAppMgrWorkDirMount(default, default); break;
            case 54: Native.@_sceAppMgrWorkDirMountById(default, default, default, default); break;
            case 55: Native.@_sceCommonDialogSetMagicNumber(default); break;
            case 56: Native.@_sceDisplayGetFrameBuf(default, default, default); break;
            case 57: Native.@_sceDisplayGetFrameBufInternal(default, default, default, default); break;
            case 58: Native.@_sceDisplayGetMaximumFrameBufResolution(default, default); break;
            case 59: Native.@_sceDisplayGetResolutionInfoInternal(default, default, default); break;
            case 60: Native.@_sceDisplaySetFrameBuf(default, default, default); break;
            case 61: Native.@_sceDisplaySetFrameBufForCompat(default, default, default, default); break;
            case 62: Native.@_sceDisplaySetFrameBufInternal(default, default, default, default); break;
            case 63: Native.@_sceDrmBridgeIsAllowRemotePlayDebug(); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch1(int i)
    {
        switch (i)
        {
            case 64: Native.@_sceDrmBridgeMlnpsnlAuth1(default, default, default, default); break;
            case 65: Native.@_sceErrorGetExternalString(default, default); break;
            case 66: Native.@_sceErrorHistoryClearError(default); break;
            case 67: Native.@_sceErrorHistoryGetError(default, default); break;
            case 68: Native.@_sceErrorHistoryPostError(default); break;
            case 69: Native.@_sceErrorHistorySetDefaultFormat(default); break;
            case 70: Native.@_sceErrorHistoryUpdateSequenceInfo(default, default); break;
            case 71: Native.@_sceFiberInitializeImpl(default, default, default, default, default, default, default); break;
            case 72: Native.@_sceFiosKernelOverlayAdd(default, default); break;
            case 73: Native.@_sceFiosKernelOverlayAddForProcess(default, default, default); break;
            case 74: Native.@_sceFiosKernelOverlayDHChstatSync(default, default, default); break;
            case 75: Native.@_sceFiosKernelOverlayDHCloseSync(default); break;
            case 76: Native.@_sceFiosKernelOverlayDHOpenSync(default, default, default, default); break;
            case 77: Native.@_sceFiosKernelOverlayDHReadSync(default, default); break;
            case 78: Native.@_sceFiosKernelOverlayDHStatSync(default, default); break;
            case 79: Native.@_sceFiosKernelOverlayDHSyncSync(default, default); break;
            case 80: Native.@_sceFiosKernelOverlayGetInfo(default, default); break;
            case 81: Native.@_sceFiosKernelOverlayGetInfoForProcess(default, default, default); break;
            case 82: Native.@_sceFiosKernelOverlayGetList(default, default, default, default); break;
            case 83: Native.@_sceFiosKernelOverlayGetRecommendedScheduler(default, default, default); break;
            case 84: Native.@_sceFiosKernelOverlayModify(default, default); break;
            case 85: Native.@_sceFiosKernelOverlayModifyForProcess(default, default, default); break;
            case 86: Native.@_sceFiosKernelOverlayRemove(default); break;
            case 87: Native.@_sceFiosKernelOverlayRemoveForProcess(default, default); break;
            case 88: Native.@_sceFiosKernelOverlayResolveSync(default, default, default, default); break;
            case 89: Native.@_sceFiosKernelOverlayResolveWithRangeSync(default, default, default, default); break;
            case 90: Native.@_sceFiosKernelOverlayThreadIsDisabled(); break;
            case 91: Native.@_sceFiosKernelOverlayThreadSetDisabled(default); break;
            case 92: Native.@_sceGpsClose(); break;
            case 93: Native.@_sceGpsGetData(default, default); break;
            case 94: Native.@_sceGpsGetDeviceInfo(default); break;
            case 95: Native.@_sceGpsGetState(default); break;
            case 96: Native.@_sceGpsIoctl(default, default, default, default); break;
            case 97: Native.@_sceGpsIsDevice(); break;
            case 98: Native.@_sceGpsOpen(default); break;
            case 99: Native.@_sceGpsResumeCallback(); break;
            case 100: Native.@_sceGpsSelectDevice(default); break;
            case 101: Native.@_sceGpsStart(default); break;
            case 102: Native.@_sceGpsStop(); break;
            case 103: Native.@_sceIoChstat(default, default, default, default); break;
            case 104: Native.@_sceIoChstatByFd(default, default, default); break;
            case 105: Native.@_sceIoDevctl(default, default, default, default); break;
            case 106: Native.@_sceIoDopen(default, default); break;
            case 107: Native.@_sceIoDread(default, default); break;
            case 108: Native.@_sceIoGetstat(default, default, default); break;
            case 109: Native.@_sceIoGetstatByFd(default, default); break;
            case 110: Native.@_sceIoMkdir(default, default, default); break;
            case 111: Native.@_sceIoOpen(default, default, default, default); break;
            case 112: Native.@_sceIoRemove(default, default); break;
            case 113: Native.@_sceIoRename(default, default, default); break;
            case 114: Native.@_sceIoRmdir(default, default); break;
            case 115: Native.@_sceIoSync(default, default, default); break;
            case 116: Native.@_sceKernelBacktrace(default, default, default, default); break;
            case 117: Native.@_sceKernelCloseModule(default, default, default, default); break;
            case 118: Native.@_sceKernelExitProcessForUser(default); break;
            case 119: Native.@_sceKernelGetMutexInfo(default, default, default); break;
            case 120: Native.@_sceKernelGetOpenPsId(default); break;
            case 121: Native.@_sceKernelGetRandomNumber(default, default, default); break;
            case 122: Native.@_sceKernelGetThreadInfo(default, default, default); break;
            case 123: Native.@_sceKernelLoadModule(default, default, default); break;
            case 124: Native.@_sceKernelLoadStartModule(default, default, default, default); break;
            case 125: Native.@_sceKernelOpenModule(default, default, default, default); break;
            case 126: Native.@_sceKernelPaAddArmTraceByKey(default, default); break;
            case 127: Native.@_sceKernelPaAddCounterTraceByKey(default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch2(int i)
    {
        switch (i)
        {
            case 128: Native.@_sceKernelPaAddGpuTraceByKey(default, default); break;
            case 129: Native.@_sceKernelPaGetGpuSampledData(default); break;
            case 130: Native.@_sceKernelPaSetupTraceBufferByKey(default, default); break;
            case 131: Native.@_sceKernelRegisterLibkernelAddresses(default); break;
            case 132: Native.@_sceKernelRegisterThreadEventHandler(default, default, default, default); break;
            case 133: Native.@_sceKernelStartModule(default, default, default, default); break;
            case 134: Native.@_sceKernelStopModule(default, default, default, default); break;
            case 135: Native.@_sceKernelStopUnloadModule(default, default, default, default); break;
            case 136: Native.@_sceKernelUnloadModule(default, default, default); break;
            case 137: Native.@_sceNpDrmCheckActData(default, default, default, default); break;
            case 138: Native.@_sceNpDrmCheckDrmReset(default, default, default); break;
            case 139: Native.@_sceNpDrmGetFixedRifName(default, default); break;
            case 140: Native.@_sceNpDrmGetRifInfo(default, default, default, default); break;
            case 141: Native.@_sceNpDrmGetRifName(default, default); break;
            case 142: Native.@_sceNpDrmGetRifNameForInstall(default, default, default); break;
            case 143: Native.@_sceNpDrmPackageCheck(default, default, default, default); break;
            case 144: Native.@_sceNpDrmPackageDecrypt(default, default, default); break;
            case 145: Native.@_sceNpDrmPackageInstallFinished(default, default, default, default); break;
            case 146: Native.@_sceNpDrmPackageInstallStarted(default, default, default, default); break;
            case 147: Native.@_sceNpDrmPackageTransform(default, default, default, default); break;
            case 148: Native.@_sceNpDrmPackageUninstallFinished(default, default, default, default); break;
            case 149: Native.@_sceNpDrmPackageUninstallStarted(default, default, default, default); break;
            case 150: Native.@_sceNpDrmPresetRifProvisionalFlag(default); break;
            case 151: Native.@_sceNpDrmRemoveActData(default); break;
            case 152: Native.@_sceNpDrmSaveDataFormatFinished(default, default, default, default); break;
            case 153: Native.@_sceNpDrmSaveDataFormatStarted(default, default, default, default); break;
            case 154: Native.@_sceNpDrmSaveDataInstallFinished(default, default, default, default); break;
            case 155: Native.@_sceNpDrmSaveDataInstallStarted(default, default, default, default); break;
            case 156: Native.@_sceRtcConvertLocalTimeToUtc(default, default); break;
            case 157: Native.@_sceRtcConvertUtcToLocalTime(default, default); break;
            case 158: Native.@_sceRtcFormatRFC2822(default, default, default, default); break;
            case 159: Native.@_sceRtcFormatRFC2822LocalTime(default, default, default); break;
            case 160: Native.@_sceRtcFormatRFC3339(default, default, default, default); break;
            case 161: Native.@_sceRtcFormatRFC3339LocalTime(default, default, default); break;
            case 162: Native.@_sceSblACMgrIsGameProgram(default); break;
            case 163: Native.@_sceSblGcAuthMgrGetMediaIdType01(default, default); break;
            case 164: Native.@_sceSblGcAuthMgrPcactActivation(default, default); break;
            case 165: Native.@_sceSblGcAuthMgrPcactGetChallenge(default, default, default, default); break;
            case 166: Native.@_sceSblGcAuthMgrPkgVry(default, default, default); break;
            case 167: Native.@_sceSharedFbOpen(default, default); break;
            case 168: Native.@_sceUlobjMgrRegisterLibultProtocolRevision(default); break;
            case 169: Native.@_sceUlobjMgrStartSupportingUserlevelObject(default, default, default); break;
            case 170: Native.@_sceUlobjMgrStopSupportingUserlevelObject(); break;
            case 171: Native.@_vshAppMgrAcInstGetAcdirParam(default, default, default); break;
            case 172: Native.@_vshAppMgrBgdlSetQueueStatus(default); break;
            case 173: Native.@_vshAppMgrCheckPfsMounted(default, default); break;
            case 174: Native.@_vshAppMgrCloudDataCreateHeader(default, default, default, default); break;
            case 175: Native.@_vshIoChstat(default, default, default, default); break;
            case 176: Native.@_vshIoDread(default, default); break;
            case 177: Native.@_vshIoGetstat(default, default, default); break;
            case 178: Native.@_vshIoMount(default, default, default, default); break;
            case 179: Native.@_vshKernelGetCompiledSdkVersionByPid(default, default); break;
            case 180: Native.@_vshKernelSearchModuleByName(default, default); break;
            case 181: Native.@_vshNpDrmEbootSigConvert(default, default, default); break;
            case 182: Native.@_vshNpDrmEbootSigGenMultiDisc(default, default, default, default); break;
            case 183: Native.@_vshNpDrmEbootSigGenPs1(default, default, default, default); break;
            case 184: Native.@_vshNpDrmEbootSigGenPsp(default, default, default, default); break;
            case 185: Native.@_vshNpDrmEbootSigVerify(default, default, default); break;
            case 186: Native.@_vshNpDrmGetLegacyDocKey(default, default, default, default); break;
            case 187: Native.@_vshNpDrmPspEbootSigGen(default, default, default); break;
            case 188: Native.@_vshNpDrmPspEbootVerify(default, default, default); break;
            case 189: Native.@_vshSblAimgrGetConsoleId(default); break;
            case 190: Native.@_vshSblAimgrGetPscode(default); break;
            case 191: Native.@_vshSblAimgrGetPscode2(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch3(int i)
    {
        switch (i)
        {
            case 192: Native.@_vshSblAimgrGetSMI(default); break;
            case 193: Native.@_vshSblAimgrGetVisibleId(default); break;
            case 194: Native.@_vshSblAuthMgrVerifySpsfo(default, default, default, default); break;
            case 195: Native.@_vshSblGetSystemSwVersion(default); break;
            case 196: Native.@_vshSblSsCreatePassPhrase(default, default, default); break;
            case 197: Native.@_vshSysconGetManufacturesStatus(default); break;
            case 198: Native.@pss_code_mem_alloc(default); break;
            case 199: Native.@pss_code_mem_flush_icache(default, default); break;
            case 200: Native.@pss_code_mem_lock(); break;
            case 201: Native.@pss_code_mem_unlock(); break;
            case 202: Native.@pss_crypto_close(default); break;
            case 203: Native.@pss_crypto_open(default, default); break;
            case 204: Native.@pss_crypto_read(default, default); break;
            case 205: Native.@sceAVConfigGetDisplayMaxBrightness(default); break;
            case 206: Native.@sceAVConfigGetShutterVol(default); break;
            case 207: Native.@sceAVConfigGetSystemVol(default); break;
            case 208: Native.@sceAVConfigMuteOn(); break;
            case 209: Native.@sceAVConfigSetDisplayBrightness(default); break;
            case 210: Native.@sceAVConfigSetDisplayColorSpaceMode(default); break;
            case 211: Native.@sceAVConfigSetSystemVol(default); break;
            case 212: Native.@sceAppMgrAcquireBgmPort(); break;
            case 213: Native.@sceAppMgrActivateApp(default); break;
            case 214: Native.@sceAppMgrAppDataMount(default, default); break;
            case 215: Native.@sceAppMgrAppDataMountById(default, default, default); break;
            case 216: Native.@sceAppMgrAppParamGetString(default, default, default, default); break;
            case 217: Native.@sceAppMgrConvertVs0UserDrivePath(default, default, default); break;
            case 218: Native.@sceAppMgrDestroyAppByAppId(default); break;
            case 219: Native.@sceAppMgrDestroyAppByName(default); break;
            case 220: Native.@sceAppMgrDestroyOtherApp(); break;
            case 221: Native.@sceAppMgrDrmOpen(default); break;
            case 222: Native.@sceAppMgrGameDataMount(default, default, default, default); break;
            case 223: Native.@sceAppMgrGetAppInfo(default, default); break;
            case 224: Native.@sceAppMgrGetAppParam(default); break;
            case 225: Native.@sceAppMgrGetBudgetInfo(default); break;
            case 226: Native.@sceAppMgrGetCoredumpStateForShell(default); break;
            case 227: Native.@sceAppMgrGetDevInfo(default, default, default); break;
            case 228: Native.@sceAppMgrGetIdByName(default, default); break;
            case 229: Native.@sceAppMgrGetNameById(default, default); break;
            case 230: Native.@sceAppMgrGetProcessIdByAppIdForShell(default); break;
            case 231: Native.@sceAppMgrGetRawPath(default, default, default); break;
            case 232: Native.@sceAppMgrGetRawPathOfApp0ByAppIdForShell(default, default); break;
            case 233: Native.@sceAppMgrGetRunningAppIdListForShell(default, default); break;
            case 234: Native.@sceAppMgrLaunchAppByName(default, default, default); break;
            case 235: Native.@sceAppMgrLaunchAppByName2(default, default, default); break;
            case 236: Native.@sceAppMgrLaunchAppByName2ForShell(default, default, default); break;
            case 237: Native.@sceAppMgrLaunchAppByUri(default, default); break;
            case 238: Native.@sceAppMgrLoadExec(default, default, default); break;
            case 239: Native.@sceAppMgrMmsMount(default, default); break;
            case 240: Native.@sceAppMgrPspSaveDataRootMount(default); break;
            case 241: Native.@sceAppMgrReceiveSystemEvent(default); break;
            case 242: Native.@sceAppMgrReleaseBgmPort(); break;
            case 243: Native.@sceAppMgrSaveDataDataRemove(default); break;
            case 244: Native.@sceAppMgrSaveDataDataSave(default); break;
            case 245: Native.@sceAppMgrSaveDataSlotCreate(default); break;
            case 246: Native.@sceAppMgrSaveDataSlotDelete(default); break;
            case 247: Native.@sceAppMgrSaveDataSlotGetParam(default); break;
            case 248: Native.@sceAppMgrSaveDataSlotSetParam(default); break;
            case 249: Native.@sceAppMgrSetInfobarState(default, default, default); break;
            case 250: Native.@sceAppMgrUmount(default); break;
            case 251: Native.@sceAppMgrWorkDirMount(default, default); break;
            case 252: Native.@sceAppMgrWorkDirMountById(default, default, default); break;
            case 253: Native.@sceAppUtilAppEventParseLiveArea(default, default); break;
            case 254: Native.@sceAppUtilAppParamGetInt(default, default); break;
            case 255: Native.@sceAppUtilBgdlGetStatus(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch4(int i)
    {
        switch (i)
        {
            case 256: Native.@sceAppUtilCacheMount(); break;
            case 257: Native.@sceAppUtilCacheUmount(); break;
            case 258: Native.@sceAppUtilInit(default, default); break;
            case 259: Native.@sceAppUtilLaunchWebBrowser(default); break;
            case 260: Native.@sceAppUtilLoadSafeMemory(default, default, default); break;
            case 261: Native.@sceAppUtilMusicMount(); break;
            case 262: Native.@sceAppUtilMusicUmount(); break;
            case 263: Native.@sceAppUtilPhotoMount(); break;
            case 264: Native.@sceAppUtilPhotoUmount(); break;
            case 265: Native.@sceAppUtilReceiveAppEvent(default); break;
            case 266: Native.@sceAppUtilSaveDataDataRemove(default, default, default, default); break;
            case 267: Native.@sceAppUtilSaveDataDataSave(default, default, default, default, default); break;
            case 268: Native.@sceAppUtilSaveDataSlotCreate(default, default, default); break;
            case 269: Native.@sceAppUtilSaveDataSlotDelete(default, default); break;
            case 270: Native.@sceAppUtilSaveDataSlotGetParam(default, default, default); break;
            case 271: Native.@sceAppUtilSaveDataSlotSetParam(default, default, default); break;
            case 272: Native.@sceAppUtilSaveSafeMemory(default, default, default); break;
            case 273: Native.@sceAppUtilShutdown(); break;
            case 274: Native.@sceAppUtilStoreBrowse(default); break;
            case 275: Native.@sceAppUtilSystemParamGetInt(default, default); break;
            case 276: Native.@sceAppUtilSystemParamGetString(default, default, default); break;
            case 277: Native.@sceAtracAddStreamData(default, default); break;
            case 278: Native.@sceAtracCreateDecoderGroup(default, default, default, default); break;
            case 279: Native.@sceAtracDecode(default, default, default, default); break;
            case 280: Native.@sceAtracDeleteDecoderGroup(default, default); break;
            case 281: Native.@sceAtracGetContentInfo(default, default); break;
            case 282: Native.@sceAtracGetDecoderGroupInfo(default, default, default); break;
            case 283: Native.@sceAtracGetDecoderStatus(default, default); break;
            case 284: Native.@sceAtracGetInternalError(default, default); break;
            case 285: Native.@sceAtracGetLoopInfo(default, default, default); break;
            case 286: Native.@sceAtracGetNextOutputPosition(default, default); break;
            case 287: Native.@sceAtracGetOutputSamples(default, default); break;
            case 288: Native.@sceAtracGetOutputableSamples(default, default); break;
            case 289: Native.@sceAtracGetRemainSamples(default, default); break;
            case 290: Native.@sceAtracGetStreamInfo(default, default); break;
            case 291: Native.@sceAtracGetSubBufferInfo(default, default, default, default); break;
            case 292: Native.@sceAtracGetVacantSize(default, default); break;
            case 293: Native.@sceAtracIsSubBufferNeeded(default); break;
            case 294: Native.@sceAtracQueryDecoderGroupMemSize(default, default); break;
            case 295: Native.@sceAtracReleaseHandle(default); break;
            case 296: Native.@sceAtracResetNextOutputPosition(default, default); break;
            case 297: Native.@sceAtracSetDataAndAcquireHandle(default, default, default); break;
            case 298: Native.@sceAtracSetLoopNum(default, default); break;
            case 299: Native.@sceAtracSetOutputSamples(default, default); break;
            case 300: Native.@sceAtracSetSubBuffer(default, default, default); break;
            case 301: Native.@sceAudioInGetAdopt(default); break;
            case 302: Native.@sceAudioInGetInput(); break;
            case 303: Native.@sceAudioInGetMicGain(default); break;
            case 304: Native.@sceAudioInGetStatus(default); break;
            case 305: Native.@sceAudioInInput(default, default); break;
            case 306: Native.@sceAudioInInputWithInputDeviceState(default, default, default); break;
            case 307: Native.@sceAudioInOpenPort(default, default, default, default); break;
            case 308: Native.@sceAudioInOpenPortForDiag(default, default, default, default); break;
            case 309: Native.@sceAudioInReleasePort(default); break;
            case 310: Native.@sceAudioInSelectInput(default); break;
            case 311: Native.@sceAudioInSetMicGain(default, default); break;
            case 312: Native.@sceAudioInSetMute(default); break;
            case 313: Native.@sceAudioOutGetAdopt(default); break;
            case 314: Native.@sceAudioOutGetConfig(default, default); break;
            case 315: Native.@sceAudioOutGetPortVolume_forUser(default); break;
            case 316: Native.@sceAudioOutGetRestSample(default); break;
            case 317: Native.@sceAudioOutOpenExtPort(default, default); break;
            case 318: Native.@sceAudioOutOpenPort(default, default, default, default); break;
            case 319: Native.@sceAudioOutOutput(default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch5(int i)
    {
        switch (i)
        {
            case 320: Native.@sceAudioOutReleasePort(default); break;
            case 321: Native.@sceAudioOutSetAdoptMode(default); break;
            case 322: Native.@sceAudioOutSetAdopt_forUser(default, default, default, default); break;
            case 323: Native.@sceAudioOutSetAlcMode(default); break;
            case 324: Native.@sceAudioOutSetCompress(default, default); break;
            case 325: Native.@sceAudioOutSetConfig(default, default, default, default); break;
            case 326: Native.@sceAudioOutSetEffectType(default); break;
            case 327: Native.@sceAudioOutSetPortVolume_forUser(default, default, default); break;
            case 328: Native.@sceAudioOutSetVolume(default, default, default); break;
            case 329: Native.@sceAudiodecClearContext(default); break;
            case 330: Native.@sceAudiodecCreateDecoder(default, default); break;
            case 331: Native.@sceAudiodecCreateDecoderExternal(default, default, default, default); break;
            case 332: Native.@sceAudiodecDecode(default); break;
            case 333: Native.@sceAudiodecDecodeNFrames(default, default); break;
            case 334: Native.@sceAudiodecDecodeNStreams(default, default); break;
            case 335: Native.@sceAudiodecDeleteDecoder(default); break;
            case 336: Native.@sceAudiodecDeleteDecoderExternal(default, default); break;
            case 337: Native.@sceAudiodecGetContextSize(default, default); break;
            case 338: Native.@sceAudiodecGetInternalError(default, default); break;
            case 339: Native.@sceAudiodecInitLibrary(default, default); break;
            case 340: Native.@sceAudiodecTermLibrary(default); break;
            case 341: Native.@sceAudioencClearContext(default); break;
            case 342: Native.@sceAudioencCreateEncoder(default, default); break;
            case 343: Native.@sceAudioencDeleteEncoder(default); break;
            case 344: Native.@sceAudioencEncode(default); break;
            case 345: Native.@sceAudioencGetInternalError(default, default); break;
            case 346: Native.@sceAudioencGetOptInfo(default); break;
            case 347: Native.@sceAudioencInitLibrary(default, default); break;
            case 348: Native.@sceAudioencTermLibrary(default); break;
            case 349: Native.@sceAvPlayerAddSource(default, default); break;
            case 350: Native.@sceAvPlayerClose(default); break;
            case 351: Native.@sceAvPlayerCurrentTime(default); break;
            case 352: Native.@sceAvPlayerGetAudioData(default, default); break;
            case 353: Native.@sceAvPlayerGetStreamInfo(default, default, default); break;
            case 354: Native.@sceAvPlayerGetVideoData(default, default); break;
            case 355: Native.@sceAvPlayerInit(default); break;
            case 356: Native.@sceAvPlayerIsActive(default); break;
            case 357: Native.@sceAvPlayerJumpToTime(default, default); break;
            case 358: Native.@sceAvPlayerPause(default); break;
            case 359: Native.@sceAvPlayerResume(default); break;
            case 360: Native.@sceAvPlayerSetLooping(default, default); break;
            case 361: Native.@sceAvPlayerSetTrickSpeed(default, default); break;
            case 362: Native.@sceAvPlayerStart(default); break;
            case 363: Native.@sceAvPlayerStop(default); break;
            case 364: Native.@sceAvcdecCreateDecoder(default, default, default); break;
            case 365: Native.@sceAvcdecDecode(default, default, default); break;
            case 366: Native.@sceAvcdecDecodeStop(default, default); break;
            case 367: Native.@sceAvcdecDeleteDecoder(default); break;
            case 368: Native.@sceAvcdecQueryDecoderMemSize(default, default, default); break;
            case 369: Native.@sceBgAppUtilStartBgApp(default); break;
            case 370: Native.@sceCameraClose(default); break;
            case 371: Native.@sceCameraGetAntiFlicker(default, default); break;
            case 372: Native.@sceCameraGetAutoControlHold(default, default); break;
            case 373: Native.@sceCameraGetBacklight(default, default); break;
            case 374: Native.@sceCameraGetBrightness(default, default); break;
            case 375: Native.@sceCameraGetContrast(default, default); break;
            case 376: Native.@sceCameraGetDeviceLocation(default, default); break;
            case 377: Native.@sceCameraGetEV(default, default); break;
            case 378: Native.@sceCameraGetEffect(default, default); break;
            case 379: Native.@sceCameraGetExposureCeiling(default, default); break;
            case 380: Native.@sceCameraGetGain(default, default); break;
            case 381: Native.@sceCameraGetISO(default, default); break;
            case 382: Native.@sceCameraGetImageQuality(default, default); break;
            case 383: Native.@sceCameraGetNightmode(default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch6(int i)
    {
        switch (i)
        {
            case 384: Native.@sceCameraGetNoiseReduction(default, default); break;
            case 385: Native.@sceCameraGetReverse(default, default); break;
            case 386: Native.@sceCameraGetSaturation(default, default); break;
            case 387: Native.@sceCameraGetSharpness(default, default); break;
            case 388: Native.@sceCameraGetSharpnessOff(default, default); break;
            case 389: Native.@sceCameraGetWhiteBalance(default, default); break;
            case 390: Native.@sceCameraGetZoom(default, default); break;
            case 391: Native.@sceCameraIsActive(default); break;
            case 392: Native.@sceCameraOpen(default, default); break;
            case 393: Native.@sceCameraRead(default, default); break;
            case 394: Native.@sceCameraSetAntiFlicker(default, default); break;
            case 395: Native.@sceCameraSetAutoControlHold(default, default); break;
            case 396: Native.@sceCameraSetBacklight(default, default); break;
            case 397: Native.@sceCameraSetBrightness(default, default); break;
            case 398: Native.@sceCameraSetContrast(default, default); break;
            case 399: Native.@sceCameraSetEV(default, default); break;
            case 400: Native.@sceCameraSetEffect(default, default); break;
            case 401: Native.@sceCameraSetExposureCeiling(default, default); break;
            case 402: Native.@sceCameraSetGain(default, default); break;
            case 403: Native.@sceCameraSetISO(default, default); break;
            case 404: Native.@sceCameraSetImageQuality(default, default); break;
            case 405: Native.@sceCameraSetNightmode(default, default); break;
            case 406: Native.@sceCameraSetNoiseReduction(default, default); break;
            case 407: Native.@sceCameraSetReverse(default, default); break;
            case 408: Native.@sceCameraSetSaturation(default, default); break;
            case 409: Native.@sceCameraSetSharpness(default, default); break;
            case 410: Native.@sceCameraSetSharpnessOff(default, default); break;
            case 411: Native.@sceCameraSetWhiteBalance(default, default); break;
            case 412: Native.@sceCameraSetZoom(default, default); break;
            case 413: Native.@sceCameraStart(default); break;
            case 414: Native.@sceCameraStop(default); break;
            case 415: Native.@sceClibAbort(); break;
            case 416: Native.@sceClibDprintf(default, default); break;
            case 417: Native.@sceClibLookCtypeTable(default); break;
            case 418: Native.@sceClibMemchr(default, default, default); break;
            case 419: Native.@sceClibMemcmp(default, default, default); break;
            case 420: Native.@sceClibMemcpy(default, default, default); break;
            case 421: Native.@sceClibMemcpy_safe(default, default, default); break;
            case 422: Native.@sceClibMemmove(default, default, default); break;
            case 423: Native.@sceClibMemset(default, default, default); break;
            case 424: Native.@sceClibMspaceCalloc(default, default, default); break;
            case 425: Native.@sceClibMspaceCreate(default, default); break;
            case 426: Native.@sceClibMspaceDestroy(default); break;
            case 427: Native.@sceClibMspaceFree(default, default); break;
            case 428: Native.@sceClibMspaceIsHeapEmpty(default); break;
            case 429: Native.@sceClibMspaceMalloc(default, default); break;
            case 430: Native.@sceClibMspaceMallocStats(default, default); break;
            case 431: Native.@sceClibMspaceMallocStatsFast(default, default); break;
            case 432: Native.@sceClibMspaceMallocUsableSize(default); break;
            case 433: Native.@sceClibMspaceMemalign(default, default, default); break;
            case 434: Native.@sceClibMspaceRealloc(default, default, default); break;
            case 435: Native.@sceClibMspaceReallocalign(default, default, default, default); break;
            case 436: Native.@sceClibPrintf(default); break;
            case 437: Native.@sceClibSnprintf(default, default, default); break;
            case 438: Native.@sceClibStrchr(default, default); break;
            case 439: Native.@sceClibStrcmp(default, default); break;
            case 440: Native.@sceClibStrncasecmp(default, default, default); break;
            case 441: Native.@sceClibStrncat(default, default, default); break;
            case 442: Native.@sceClibStrncmp(default, default, default); break;
            case 443: Native.@sceClibStrncpy(default, default, default); break;
            case 444: Native.@sceClibStrnlen(default, default); break;
            case 445: Native.@sceClibStrrchr(default, default); break;
            case 446: Native.@sceClibStrstr(default, default); break;
            case 447: Native.@sceClibTolower(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch7(int i)
    {
        switch (i)
        {
            case 448: Native.@sceClibToupper(default); break;
            case 449: Native.@sceClibVprintf(default, default); break;
            case 450: Native.@sceClibVsnprintf(default, default, default, default); break;
            case 451: Native.@sceCommonDialogConfigParamInit(default); break;
            case 452: Native.@sceCommonDialogSetConfigParam(default); break;
            case 453: Native.@sceCommonDialogUpdate(default); break;
            case 454: Native.@sceCompatAllocCdramWithHole(default); break;
            case 455: Native.@sceCompatAvailableColorSpaceSetting(); break;
            case 456: Native.@sceCompatCache(default, default, default); break;
            case 457: Native.@sceCompatCheckPocketStation(); break;
            case 458: Native.@sceCompatDatRead(default, default, default, default); break;
            case 459: Native.@sceCompatFrameBufferInit(default); break;
            case 460: Native.@sceCompatGetCurrentSecureTick(default); break;
            case 461: Native.@sceCompatGetDevInf(default); break;
            case 462: Native.@sceCompatGetPeripheralState(default); break;
            case 463: Native.@sceCompatGetPrimaryHead(); break;
            case 464: Native.@sceCompatGetPspSystemSoftwareVersion(); break;
            case 465: Native.@sceCompatGetStatus(); break;
            case 466: Native.@sceCompatGetTitleList(default, default); break;
            case 467: Native.@sceCompatGetUpdateState(); break;
            case 468: Native.@sceCompatIdStorageLookup(default, default, default, default); break;
            case 469: Native.@sceCompatInitEx(default); break;
            case 470: Native.@sceCompatInterrupt(default); break;
            case 471: Native.@sceCompatIsPocketStationTitle(); break;
            case 472: Native.@sceCompatLCDCSync(); break;
            case 473: Native.@sceCompatReadShared32(default, default); break;
            case 474: Native.@sceCompatSetDisplayConfig(default, default); break;
            case 475: Native.@sceCompatSetRif(default); break;
            case 476: Native.@sceCompatSetSuspendSema(default, default); break;
            case 477: Native.@sceCompatSetUpdateState(default); break;
            case 478: Native.@sceCompatStart(); break;
            case 479: Native.@sceCompatStop(); break;
            case 480: Native.@sceCompatSuspendResume(default); break;
            case 481: Native.@sceCompatUninit(); break;
            case 482: Native.@sceCompatWaitAndGetRequest(default, default); break;
            case 483: Native.@sceCompatWaitSpecialRequest(default); break;
            case 484: Native.@sceCompatWriteShared32(default, default); break;
            case 485: Native.@sceCompatWriteSharedCtrl(default); break;
            case 486: Native.@sceCoredumpRegisterCoredumpHandler(default, default, default); break;
            case 487: Native.@sceCoredumpUnregisterCoredumpHandler(); break;
            case 488: Native.@sceCoredumpWriteUserData(default, default); break;
            case 489: Native.@sceCtrlClearRapidFire(default, default); break;
            case 490: Native.@sceCtrlGetBatteryInfo(default, default); break;
            case 491: Native.@sceCtrlGetButtonIntercept(default); break;
            case 492: Native.@sceCtrlGetControllerPortInfo(default); break;
            case 493: Native.@sceCtrlGetSamplingMode(default); break;
            case 494: Native.@sceCtrlIsMultiControllerSupported(); break;
            case 495: Native.@sceCtrlPeekBufferNegative(default, default, default); break;
            case 496: Native.@sceCtrlPeekBufferNegative2(default, default, default); break;
            case 497: Native.@sceCtrlPeekBufferPositive(default, default, default); break;
            case 498: Native.@sceCtrlPeekBufferPositive2(default, default, default); break;
            case 499: Native.@sceCtrlPeekBufferPositiveExt(default, default, default); break;
            case 500: Native.@sceCtrlPeekBufferPositiveExt2(default, default, default); break;
            case 501: Native.@sceCtrlReadBufferNegative(default, default, default); break;
            case 502: Native.@sceCtrlReadBufferNegative2(default, default, default); break;
            case 503: Native.@sceCtrlReadBufferPositive(default, default, default); break;
            case 504: Native.@sceCtrlReadBufferPositive2(default, default, default); break;
            case 505: Native.@sceCtrlReadBufferPositiveExt(default, default, default); break;
            case 506: Native.@sceCtrlReadBufferPositiveExt2(default, default, default); break;
            case 507: Native.@sceCtrlSetActuator(default, default); break;
            case 508: Native.@sceCtrlSetButtonIntercept(default); break;
            case 509: Native.@sceCtrlSetLightBar(default, default, default, default); break;
            case 510: Native.@sceCtrlSetRapidFire(default, default, default); break;
            case 511: Native.@sceCtrlSetSamplingMode(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch8(int i)
    {
        switch (i)
        {
            case 512: Native.@sceCtrlSetSamplingModeExt(default); break;
            case 513: Native.@sceDbgAssertionHandler(default, default, default, default, default); break;
            case 514: Native.@sceDbgLoggingHandler(default, default, default, default, default); break;
            case 515: Native.@sceDbgSetBreakOnErrorState(default); break;
            case 516: Native.@sceDbgSetBreakOnWarningState(default); break;
            case 517: Native.@sceDbgSetMinimumLogLevel(default); break;
            case 518: Native.@sceDebugLedInvokeHandle0(default, default, default, default); break;
            case 519: Native.@sceDebugLedInvokeHandle1(default, default, default, default); break;
            case 520: Native.@sceDisplayGetFrameBuf(default, default); break;
            case 521: Native.@sceDisplayGetMaximumFrameBufResolution(default, default); break;
            case 522: Native.@sceDisplayGetPrimaryHead(); break;
            case 523: Native.@sceDisplayGetRefreshRate(default); break;
            case 524: Native.@sceDisplayGetVcount(); break;
            case 525: Native.@sceDisplayGetVcountInternal(default); break;
            case 526: Native.@sceDisplayRegisterVblankStartCallback(default); break;
            case 527: Native.@sceDisplaySetFrameBuf(default, default); break;
            case 528: Native.@sceDisplayUnregisterVblankStartCallback(default); break;
            case 529: Native.@sceDisplayWaitSetFrameBuf(); break;
            case 530: Native.@sceDisplayWaitSetFrameBufCB(); break;
            case 531: Native.@sceDisplayWaitSetFrameBufMulti(default); break;
            case 532: Native.@sceDisplayWaitSetFrameBufMultiCB(default); break;
            case 533: Native.@sceDisplayWaitVblankStart(); break;
            case 534: Native.@sceDisplayWaitVblankStartCB(); break;
            case 535: Native.@sceDisplayWaitVblankStartMulti(default); break;
            case 536: Native.@sceDisplayWaitVblankStartMultiCB(default); break;
            case 537: Native.@sceDmacMemcpy(default, default, default); break;
            case 538: Native.@sceDmacMemset(default, default, default); break;
            case 539: Native.@sceFiberFinalize(default); break;
            case 540: Native.@sceFiberGetInfo(default, default); break;
            case 541: Native.@sceFiberGetSelf(default); break;
            case 542: Native.@sceFiberOptParamInitialize(default); break;
            case 543: Native.@sceFiberReturnToThread(default, default); break;
            case 544: Native.@sceFiberRun(default, default, default); break;
            case 545: Native.@sceFiberSwitch(default, default, default); break;
            case 546: Native.@sceFiosKernelOverlayAddForProcess02(default, default, default); break;
            case 547: Native.@sceFiosKernelOverlayGetInfoForProcess02(default, default, default); break;
            case 548: Native.@sceFiosKernelOverlayGetList02(default, default, default, default); break;
            case 549: Native.@sceFiosKernelOverlayGetRecommendedScheduler02(default, default, default); break;
            case 550: Native.@sceFiosKernelOverlayModifyForProcess02(default, default, default); break;
            case 551: Native.@sceFiosKernelOverlayRemoveForProcess02(default, default); break;
            case 552: Native.@sceFiosKernelOverlayResolveSync02(default, default, default, default); break;
            case 553: Native.@sceFiosKernelOverlayResolveWithRangeSync02(default, default, default, default); break;
            case 554: Native.@sceFiosKernelOverlayThreadIsDisabled02(); break;
            case 555: Native.@sceFiosKernelOverlayThreadSetDisabled02(default); break;
            case 556: Native.@sceFontClose(default); break;
            case 557: Native.@sceFontDoneLib(default); break;
            case 558: Native.@sceFontFindFont(default, default, default); break;
            case 559: Native.@sceFontFindOptimumFont(default, default, default); break;
            case 560: Native.@sceFontFlush(default); break;
            case 561: Native.@sceFontGetCharGlyphImage(default, default, default); break;
            case 562: Native.@sceFontGetCharGlyphImage_Clip(default, default, default, default, default, default, default); break;
            case 563: Native.@sceFontGetCharImageRect(default, default, default); break;
            case 564: Native.@sceFontGetCharInfo(default, default, default); break;
            case 565: Native.@sceFontGetFontInfo(default, default); break;
            case 566: Native.@sceFontGetFontInfoByIndexNumber(default, default, default, default); break;
            case 567: Native.@sceFontGetFontList(default, default, default); break;
            case 568: Native.@sceFontGetNumFontList(default, default); break;
            case 569: Native.@sceFontNewLib(default, default); break;
            case 570: Native.@sceFontOpen(default, default, default, default); break;
            case 571: Native.@sceFontOpenUserFile(default, default, default, default); break;
            case 572: Native.@sceFontOpenUserMemory(default, default, default, default); break;
            case 573: Native.@sceFontPixelToPointH(default, default, default); break;
            case 574: Native.@sceFontPixelToPointV(default, default, default); break;
            case 575: Native.@sceFontPointToPixelH(default, default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch9(int i)
    {
        switch (i)
        {
            case 576: Native.@sceFontPointToPixelV(default, default, default); break;
            case 577: Native.@sceFontSetAltCharacterCode(default, default); break;
            case 578: Native.@sceFontSetResolution(default, default, default); break;
            case 579: Native.@sceGxmBeginCommandList(default); break;
            case 580: Native.@sceGxmBeginScene(default, default, default, default, default, default, default, default); break;
            case 581: Native.@sceGxmColorSurfaceGetClip(default, default, default, default, default); break;
            case 582: Native.@sceGxmColorSurfaceGetData(default); break;
            case 583: Native.@sceGxmColorSurfaceGetDitherMode(default); break;
            case 584: Native.@sceGxmColorSurfaceGetFormat(default); break;
            case 585: Native.@sceGxmColorSurfaceGetGammaMode(default); break;
            case 586: Native.@sceGxmColorSurfaceGetScaleMode(default); break;
            case 587: Native.@sceGxmColorSurfaceGetStrideInPixels(default); break;
            case 588: Native.@sceGxmColorSurfaceGetType(default); break;
            case 589: Native.@sceGxmColorSurfaceInit(default, default, default, default, default, default, default, default, default); break;
            case 590: Native.@sceGxmColorSurfaceInitDisabled(default); break;
            case 591: Native.@sceGxmColorSurfaceIsEnabled(default); break;
            case 592: Native.@sceGxmColorSurfaceSetClip(default, default, default, default, default); break;
            case 593: Native.@sceGxmColorSurfaceSetData(default, default); break;
            case 594: Native.@sceGxmColorSurfaceSetDitherMode(default, default); break;
            case 595: Native.@sceGxmColorSurfaceSetFormat(default, default); break;
            case 596: Native.@sceGxmColorSurfaceSetGammaMode(default, default); break;
            case 597: Native.@sceGxmColorSurfaceSetScaleMode(default, default); break;
            case 598: Native.@sceGxmCreateContext(default, default); break;
            case 599: Native.@sceGxmCreateDeferredContext(default, default); break;
            case 600: Native.@sceGxmCreateRenderTarget(default, default); break;
            case 601: Native.@sceGxmDepthStencilSurfaceGetBackgroundDepth(default); break;
            case 602: Native.@sceGxmDepthStencilSurfaceGetBackgroundStencil(default); break;
            case 603: Native.@sceGxmDepthStencilSurfaceGetForceLoadMode(default); break;
            case 604: Native.@sceGxmDepthStencilSurfaceGetForceStoreMode(default); break;
            case 605: Native.@sceGxmDepthStencilSurfaceGetFormat(default); break;
            case 606: Native.@sceGxmDepthStencilSurfaceGetStrideInSamples(default); break;
            case 607: Native.@sceGxmDepthStencilSurfaceInit(default, default, default, default, default, default); break;
            case 608: Native.@sceGxmDepthStencilSurfaceInitDisabled(default); break;
            case 609: Native.@sceGxmDepthStencilSurfaceIsEnabled(default); break;
            case 610: Native.@sceGxmDepthStencilSurfaceSetBackgroundDepth(default, default); break;
            case 611: Native.@sceGxmDepthStencilSurfaceSetBackgroundStencil(default, default); break;
            case 612: Native.@sceGxmDepthStencilSurfaceSetForceLoadMode(default, default); break;
            case 613: Native.@sceGxmDepthStencilSurfaceSetForceStoreMode(default, default); break;
            case 614: Native.@sceGxmDestroyContext(default); break;
            case 615: Native.@sceGxmDestroyDeferredContext(default); break;
            case 616: Native.@sceGxmDestroyRenderTarget(default); break;
            case 617: Native.@sceGxmDisplayQueueAddEntry(default, default, default); break;
            case 618: Native.@sceGxmDisplayQueueFinish(); break;
            case 619: Native.@sceGxmDraw(default, default, default, default, default); break;
            case 620: Native.@sceGxmDrawInstanced(default, default, default, default, default, default); break;
            case 621: Native.@sceGxmDrawPrecomputed(default, default); break;
            case 622: Native.@sceGxmEndCommandList(default, default); break;
            case 623: Native.@sceGxmEndScene(default, default, default); break;
            case 624: Native.@sceGxmExecuteCommandList(default, default); break;
            case 625: Native.@sceGxmFinish(default); break;
            case 626: Native.@sceGxmFragmentProgramGetProgram(default); break;
            case 627: Native.@sceGxmGetNotificationRegion(); break;
            case 628: Native.@sceGxmGetPrecomputedDrawSize(default); break;
            case 629: Native.@sceGxmGetPrecomputedFragmentStateSize(default); break;
            case 630: Native.@sceGxmGetPrecomputedVertexStateSize(default); break;
            case 631: Native.@sceGxmGetRenderTargetMemSize(default, default); break;
            case 632: Native.@sceGxmInitialize(default); break;
            case 633: Native.@sceGxmMapFragmentUsseMemory(default, default, default); break;
            case 634: Native.@sceGxmMapMemory(default, default, default); break;
            case 635: Native.@sceGxmMapVertexUsseMemory(default, default, default); break;
            case 636: Native.@sceGxmMidSceneFlush(default, default, default, default); break;
            case 637: Native.@sceGxmNotificationWait(default); break;
            case 638: Native.@sceGxmPadHeartbeat(default, default); break;
            case 639: Native.@sceGxmPadTriggerGpuPaTrace(); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch10(int i)
    {
        switch (i)
        {
            case 640: Native.@sceGxmPopUserMarker(default); break;
            case 641: Native.@sceGxmPrecomputedDrawInit(default, default, default); break;
            case 642: Native.@sceGxmPrecomputedDrawSetAllVertexStreams(default, default); break;
            case 643: Native.@sceGxmPrecomputedDrawSetParams(default, default, default, default, default); break;
            case 644: Native.@sceGxmPrecomputedDrawSetParamsInstanced(default, default, default, default, default, default); break;
            case 645: Native.@sceGxmPrecomputedDrawSetVertexStream(default, default, default); break;
            case 646: Native.@sceGxmPrecomputedFragmentStateGetDefaultUniformBuffer(default); break;
            case 647: Native.@sceGxmPrecomputedFragmentStateInit(default, default, default); break;
            case 648: Native.@sceGxmPrecomputedFragmentStateSetAllTextures(default, default); break;
            case 649: Native.@sceGxmPrecomputedFragmentStateSetAllUniformBuffers(default, default); break;
            case 650: Native.@sceGxmPrecomputedFragmentStateSetDefaultUniformBuffer(default, default); break;
            case 651: Native.@sceGxmPrecomputedFragmentStateSetTexture(default, default, default); break;
            case 652: Native.@sceGxmPrecomputedFragmentStateSetUniformBuffer(default, default, default); break;
            case 653: Native.@sceGxmPrecomputedVertexStateGetDefaultUniformBuffer(default); break;
            case 654: Native.@sceGxmPrecomputedVertexStateInit(default, default, default); break;
            case 655: Native.@sceGxmPrecomputedVertexStateSetAllTextures(default, default); break;
            case 656: Native.@sceGxmPrecomputedVertexStateSetAllUniformBuffers(default, default); break;
            case 657: Native.@sceGxmPrecomputedVertexStateSetDefaultUniformBuffer(default, default); break;
            case 658: Native.@sceGxmPrecomputedVertexStateSetTexture(default, default, default); break;
            case 659: Native.@sceGxmPrecomputedVertexStateSetUniformBuffer(default, default, default); break;
            case 660: Native.@sceGxmProgramCheck(default); break;
            case 661: Native.@sceGxmProgramFindParameterByName(default, default); break;
            case 662: Native.@sceGxmProgramFindParameterBySemantic(default, default, default); break;
            case 663: Native.@sceGxmProgramGetDefaultUniformBufferSize(default); break;
            case 664: Native.@sceGxmProgramGetParameter(default, default); break;
            case 665: Native.@sceGxmProgramGetParameterCount(default); break;
            case 666: Native.@sceGxmProgramGetSize(default); break;
            case 667: Native.@sceGxmProgramGetType(default); break;
            case 668: Native.@sceGxmProgramIsDepthReplaceUsed(default); break;
            case 669: Native.@sceGxmProgramIsDiscardUsed(default); break;
            case 670: Native.@sceGxmProgramIsSpriteCoordUsed(default); break;
            case 671: Native.@sceGxmProgramParameterGetArraySize(default); break;
            case 672: Native.@sceGxmProgramParameterGetCategory(default); break;
            case 673: Native.@sceGxmProgramParameterGetComponentCount(default); break;
            case 674: Native.@sceGxmProgramParameterGetContainerIndex(default); break;
            case 675: Native.@sceGxmProgramParameterGetIndex(default, default); break;
            case 676: Native.@sceGxmProgramParameterGetName(default); break;
            case 677: Native.@sceGxmProgramParameterGetResourceIndex(default); break;
            case 678: Native.@sceGxmProgramParameterGetSemantic(default); break;
            case 679: Native.@sceGxmProgramParameterGetSemanticIndex(default); break;
            case 680: Native.@sceGxmProgramParameterGetType(default); break;
            case 681: Native.@sceGxmProgramParameterIsSamplerCube(default); break;
            case 682: Native.@sceGxmPushUserMarker(default, default); break;
            case 683: Native.@sceGxmRenderTargetGetDriverMemBlock(default, default); break;
            case 684: Native.@sceGxmReserveFragmentDefaultUniformBuffer(default, default); break;
            case 685: Native.@sceGxmReserveVertexDefaultUniformBuffer(default, default); break;
            case 686: Native.@sceGxmSetBackDepthBias(default, default, default); break;
            case 687: Native.@sceGxmSetBackDepthFunc(default, default); break;
            case 688: Native.@sceGxmSetBackDepthWriteEnable(default, default); break;
            case 689: Native.@sceGxmSetBackFragmentProgramEnable(default, default); break;
            case 690: Native.@sceGxmSetBackLineFillLastPixelEnable(default, default); break;
            case 691: Native.@sceGxmSetBackPointLineWidth(default, default); break;
            case 692: Native.@sceGxmSetBackPolygonMode(default, default); break;
            case 693: Native.@sceGxmSetBackStencilFunc(default, default, default, default, default, default, default); break;
            case 694: Native.@sceGxmSetBackStencilRef(default, default); break;
            case 695: Native.@sceGxmSetBackVisibilityTestEnable(default, default); break;
            case 696: Native.@sceGxmSetBackVisibilityTestIndex(default, default); break;
            case 697: Native.@sceGxmSetBackVisibilityTestOp(default, default); break;
            case 698: Native.@sceGxmSetCullMode(default, default); break;
            case 699: Native.@sceGxmSetDefaultRegionClipAndViewport(default, default, default); break;
            case 700: Native.@sceGxmSetFragmentDefaultUniformBuffer(default, default); break;
            case 701: Native.@sceGxmSetFragmentProgram(default, default); break;
            case 702: Native.@sceGxmSetFragmentTexture(default, default, default); break;
            case 703: Native.@sceGxmSetFragmentUniformBuffer(default, default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch11(int i)
    {
        switch (i)
        {
            case 704: Native.@sceGxmSetFrontDepthBias(default, default, default); break;
            case 705: Native.@sceGxmSetFrontDepthFunc(default, default); break;
            case 706: Native.@sceGxmSetFrontDepthWriteEnable(default, default); break;
            case 707: Native.@sceGxmSetFrontFragmentProgramEnable(default, default); break;
            case 708: Native.@sceGxmSetFrontLineFillLastPixelEnable(default, default); break;
            case 709: Native.@sceGxmSetFrontPointLineWidth(default, default); break;
            case 710: Native.@sceGxmSetFrontPolygonMode(default, default); break;
            case 711: Native.@sceGxmSetFrontStencilFunc(default, default, default, default, default, default, default); break;
            case 712: Native.@sceGxmSetFrontStencilRef(default, default); break;
            case 713: Native.@sceGxmSetFrontVisibilityTestEnable(default, default); break;
            case 714: Native.@sceGxmSetFrontVisibilityTestIndex(default, default); break;
            case 715: Native.@sceGxmSetFrontVisibilityTestOp(default, default); break;
            case 716: Native.@sceGxmSetPrecomputedFragmentState(default, default); break;
            case 717: Native.@sceGxmSetPrecomputedVertexState(default, default); break;
            case 718: Native.@sceGxmSetRegionClip(default, default, default, default, default, default); break;
            case 719: Native.@sceGxmSetTwoSidedEnable(default, default); break;
            case 720: Native.@sceGxmSetUniformDataF(default, default, default, default, default); break;
            case 721: Native.@sceGxmSetUserMarker(default, default); break;
            case 722: Native.@sceGxmSetValidationEnable(default, default); break;
            case 723: Native.@sceGxmSetVertexDefaultUniformBuffer(default, default); break;
            case 724: Native.@sceGxmSetVertexProgram(default, default); break;
            case 725: Native.@sceGxmSetVertexStream(default, default, default); break;
            case 726: Native.@sceGxmSetVertexTexture(default, default, default); break;
            case 727: Native.@sceGxmSetVertexUniformBuffer(default, default, default); break;
            case 728: Native.@sceGxmSetViewport(default, default, default, default, default, default, default); break;
            case 729: Native.@sceGxmSetViewportEnable(default, default); break;
            case 730: Native.@sceGxmSetVisibilityBuffer(default, default, default); break;
            case 731: Native.@sceGxmSetWBufferEnable(default, default); break;
            case 732: Native.@sceGxmSetWClampEnable(default, default); break;
            case 733: Native.@sceGxmSetWClampValue(default, default); break;
            case 734: Native.@sceGxmSetYuvProfile(default, default, default); break;
            case 735: Native.@sceGxmShaderPatcherAddRefFragmentProgram(default, default); break;
            case 736: Native.@sceGxmShaderPatcherAddRefVertexProgram(default, default); break;
            case 737: Native.@sceGxmShaderPatcherCreate(default, default); break;
            case 738: Native.@sceGxmShaderPatcherCreateFragmentProgram(default, default, default, default, default, default, default); break;
            case 739: Native.@sceGxmShaderPatcherCreateMaskUpdateFragmentProgram(default, default); break;
            case 740: Native.@sceGxmShaderPatcherCreateVertexProgram(default, default, default, default, default, default, default); break;
            case 741: Native.@sceGxmShaderPatcherDestroy(default); break;
            case 742: Native.@sceGxmShaderPatcherForceUnregisterProgram(default, default); break;
            case 743: Native.@sceGxmShaderPatcherGetBufferMemAllocated(default); break;
            case 744: Native.@sceGxmShaderPatcherGetFragmentProgramRefCount(default, default, default); break;
            case 745: Native.@sceGxmShaderPatcherGetFragmentUsseMemAllocated(default); break;
            case 746: Native.@sceGxmShaderPatcherGetHostMemAllocated(default); break;
            case 747: Native.@sceGxmShaderPatcherGetProgramFromId(default); break;
            case 748: Native.@sceGxmShaderPatcherGetUserData(default); break;
            case 749: Native.@sceGxmShaderPatcherGetVertexProgramRefCount(default, default, default); break;
            case 750: Native.@sceGxmShaderPatcherGetVertexUsseMemAllocated(default); break;
            case 751: Native.@sceGxmShaderPatcherRegisterProgram(default, default, default); break;
            case 752: Native.@sceGxmShaderPatcherReleaseFragmentProgram(default, default); break;
            case 753: Native.@sceGxmShaderPatcherReleaseVertexProgram(default, default); break;
            case 754: Native.@sceGxmShaderPatcherSetUserData(default, default); break;
            case 755: Native.@sceGxmShaderPatcherUnregisterProgram(default, default); break;
            case 756: Native.@sceGxmSyncObjectCreate(default); break;
            case 757: Native.@sceGxmSyncObjectDestroy(default); break;
            case 758: Native.@sceGxmTerminate(); break;
            case 759: Native.@sceGxmTextureGetData(default); break;
            case 760: Native.@sceGxmTextureGetFormat(default); break;
            case 761: Native.@sceGxmTextureGetGammaMode(default); break;
            case 762: Native.@sceGxmTextureGetHeight(default); break;
            case 763: Native.@sceGxmTextureGetLodBias(default); break;
            case 764: Native.@sceGxmTextureGetMagFilter(default); break;
            case 765: Native.@sceGxmTextureGetMinFilter(default); break;
            case 766: Native.@sceGxmTextureGetMipFilter(default); break;
            case 767: Native.@sceGxmTextureGetMipmapCount(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch12(int i)
    {
        switch (i)
        {
            case 768: Native.@sceGxmTextureGetPalette(default); break;
            case 769: Native.@sceGxmTextureGetStride(default); break;
            case 770: Native.@sceGxmTextureGetType(default); break;
            case 771: Native.@sceGxmTextureGetUAddrMode(default); break;
            case 772: Native.@sceGxmTextureGetVAddrMode(default); break;
            case 773: Native.@sceGxmTextureGetWidth(default); break;
            case 774: Native.@sceGxmTextureInitCube(default, default, default, default, default, default); break;
            case 775: Native.@sceGxmTextureInitLinear(default, default, default, default, default, default); break;
            case 776: Native.@sceGxmTextureInitLinearStrided(default, default, default, default, default, default); break;
            case 777: Native.@sceGxmTextureInitSwizzled(default, default, default, default, default, default); break;
            case 778: Native.@sceGxmTextureInitSwizzledArbitrary(default, default, default, default, default, default); break;
            case 779: Native.@sceGxmTextureInitTiled(default, default, default, default, default, default); break;
            case 780: Native.@sceGxmTextureSetData(default, default); break;
            case 781: Native.@sceGxmTextureSetFormat(default, default); break;
            case 782: Native.@sceGxmTextureSetGammaMode(default, default); break;
            case 783: Native.@sceGxmTextureSetHeight(default, default); break;
            case 784: Native.@sceGxmTextureSetLodBias(default, default); break;
            case 785: Native.@sceGxmTextureSetMagFilter(default, default); break;
            case 786: Native.@sceGxmTextureSetMinFilter(default, default); break;
            case 787: Native.@sceGxmTextureSetMipFilter(default, default); break;
            case 788: Native.@sceGxmTextureSetMipmapCount(default, default); break;
            case 789: Native.@sceGxmTextureSetPalette(default, default); break;
            case 790: Native.@sceGxmTextureSetStride(default, default); break;
            case 791: Native.@sceGxmTextureSetUAddrMode(default, default); break;
            case 792: Native.@sceGxmTextureSetVAddrMode(default, default); break;
            case 793: Native.@sceGxmTextureSetWidth(default, default); break;
            case 794: Native.@sceGxmTextureValidate(default); break;
            case 795: Native.@sceGxmTransferCopy(default, default, default, default, default, default, default, default, default, default, default, default, default, default, default, default, default, default, default, default); break;
            case 796: Native.@sceGxmTransferDownscale(default, default, default, default, default, default, default, default, default, default, default, default, default, default, default); break;
            case 797: Native.@sceGxmTransferFill(default, default, default, default, default, default, default, default, default, default, default); break;
            case 798: Native.@sceGxmTransferFinish(); break;
            case 799: Native.@sceGxmUnmapFragmentUsseMemory(default); break;
            case 800: Native.@sceGxmUnmapMemory(default); break;
            case 801: Native.@sceGxmUnmapVertexUsseMemory(default); break;
            case 802: Native.@sceGxmVertexProgramGetProgram(default); break;
            case 803: Native.@sceGxmVshInitialize(default); break;
            case 804: Native.@sceGxtGetDataAddress(default); break;
            case 805: Native.@sceHidKeyboardEnumerate(default, default); break;
            case 806: Native.@sceHidKeyboardPeek(default, default, default); break;
            case 807: Native.@sceHidKeyboardRead(default, default, default); break;
            case 808: Native.@sceHidMouseEnumerate(default, default); break;
            case 809: Native.@sceHidMouseRead(default, default, default); break;
            case 810: Native.@sceHttpAbortRequest(default); break;
            case 811: Native.@sceHttpAddCookie(default, default, default); break;
            case 812: Native.@sceHttpAddRequestHeader(default, default, default, default); break;
            case 813: Native.@sceHttpCreateConnection(default, default, default, default, default); break;
            case 814: Native.@sceHttpCreateConnectionWithURL(default, default, default); break;
            case 815: Native.@sceHttpCreateRequest(default, default, default, default); break;
            case 816: Native.@sceHttpCreateRequestWithURL(default, default, default, default); break;
            case 817: Native.@sceHttpCreateTemplate(default, default, default); break;
            case 818: Native.@sceHttpDeleteConnection(default); break;
            case 819: Native.@sceHttpDeleteRequest(default); break;
            case 820: Native.@sceHttpDeleteTemplate(default); break;
            case 821: Native.@sceHttpGetAllResponseHeaders(default, default, default); break;
            case 822: Native.@sceHttpGetAuthEnabled(default, default); break;
            case 823: Native.@sceHttpGetAutoRedirect(default, default); break;
            case 824: Native.@sceHttpGetCookie(default, default, default, default, default); break;
            case 825: Native.@sceHttpGetCookieEnabled(default, default); break;
            case 826: Native.@sceHttpGetMemoryPoolStats(default); break;
            case 827: Native.@sceHttpGetResponseContentLength(default, default); break;
            case 828: Native.@sceHttpGetStatusCode(default, default); break;
            case 829: Native.@sceHttpInit(default); break;
            case 830: Native.@sceHttpParseResponseHeader(default, default, default, default, default); break;
            case 831: Native.@sceHttpParseStatusLine(default, default, default, default, default, default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch13(int i)
    {
        switch (i)
        {
            case 832: Native.@sceHttpReadData(default, default, default); break;
            case 833: Native.@sceHttpRemoveRequestHeader(default, default); break;
            case 834: Native.@sceHttpSendRequest(default, default, default); break;
            case 835: Native.@sceHttpSetAuthEnabled(default, default); break;
            case 836: Native.@sceHttpSetAuthInfoCallback(default, default, default); break;
            case 837: Native.@sceHttpSetAutoRedirect(default, default); break;
            case 838: Native.@sceHttpSetConnectTimeOut(default, default); break;
            case 839: Native.@sceHttpSetCookieEnabled(default, default); break;
            case 840: Native.@sceHttpSetCookieRecvCallback(default, default, default); break;
            case 841: Native.@sceHttpSetCookieSendCallback(default, default, default); break;
            case 842: Native.@sceHttpSetRecvTimeOut(default, default); break;
            case 843: Native.@sceHttpSetRedirectCallback(default, default, default); break;
            case 844: Native.@sceHttpSetRequestContentLength(default, default); break;
            case 845: Native.@sceHttpSetResolveRetry(default, default); break;
            case 846: Native.@sceHttpSetResolveTimeOut(default, default); break;
            case 847: Native.@sceHttpSetResponseHeaderMaxSize(default, default); break;
            case 848: Native.@sceHttpSetSendTimeOut(default, default); break;
            case 849: Native.@sceHttpTerm(); break;
            case 850: Native.@sceHttpUriBuild(default, default, default, default, default); break;
            case 851: Native.@sceHttpUriEscape(default, default, default, default); break;
            case 852: Native.@sceHttpUriMerge(default, default, default, default, default, default); break;
            case 853: Native.@sceHttpUriParse(default, default, default, default, default); break;
            case 854: Native.@sceHttpUriSweepPath(default, default, default); break;
            case 855: Native.@sceHttpUriUnescape(default, default, default, default); break;
            case 856: Native.@sceHttpsDisableOption(default); break;
            case 857: Native.@sceHttpsEnableOption(default); break;
            case 858: Native.@sceHttpsFreeCaList(default); break;
            case 859: Native.@sceHttpsGetCaList(default); break;
            case 860: Native.@sceHttpsGetSslError(default, default, default); break;
            case 861: Native.@sceHttpsLoadCert(default, default, default, default); break;
            case 862: Native.@sceHttpsSetSslCallback(default, default, default); break;
            case 863: Native.@sceHttpsUnloadCert(); break;
            case 864: Native.@sceImeClose(); break;
            case 865: Native.@sceImeDialogAbort(); break;
            case 866: Native.@sceImeDialogGetResult(default); break;
            case 867: Native.@sceImeDialogGetStatus(); break;
            case 868: Native.@sceImeDialogInit(default); break;
            case 869: Native.@sceImeDialogParamInit(default); break;
            case 870: Native.@sceImeDialogTerm(); break;
            case 871: Native.@sceImeOpen(default); break;
            case 872: Native.@sceImeParamInit(default); break;
            case 873: Native.@sceImeSetCaret(default); break;
            case 874: Native.@sceImeSetPreeditGeometry(default); break;
            case 875: Native.@sceImeSetText(default, default); break;
            case 876: Native.@sceImeUpdate(); break;
            case 877: Native.@sceIncomingDialogClose(); break;
            case 878: Native.@sceIncomingDialogFinish(); break;
            case 879: Native.@sceIncomingDialogGetStatus(); break;
            case 880: Native.@sceIncomingDialogInitialize(default); break;
            case 881: Native.@sceIncomingDialogOpen(default); break;
            case 882: Native.@sceIncomingDialogParamInit(default); break;
            case 883: Native.@sceIncomingDialogSwitchToDialog(); break;
            case 884: Native.@sceIoCancel(default); break;
            case 885: Native.@sceIoChstat(default, default, default); break;
            case 886: Native.@sceIoChstatByFd(default, default, default); break;
            case 887: Native.@sceIoClose(default); break;
            case 888: Native.@sceIoDclose(default); break;
            case 889: Native.@sceIoDevctl(default, default, default, default, default, default); break;
            case 890: Native.@sceIoDopen(default); break;
            case 891: Native.@sceIoDread(default, default); break;
            case 892: Native.@sceIoGetPriority(default); break;
            case 893: Native.@sceIoGetProcessDefaultPriority(); break;
            case 894: Native.@sceIoGetThreadDefaultPriority(); break;
            case 895: Native.@sceIoGetstat(default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch14(int i)
    {
        switch (i)
        {
            case 896: Native.@sceIoGetstatByFd(default, default); break;
            case 897: Native.@sceIoIoctl(default, default, default, default, default, default); break;
            case 898: Native.@sceIoIoctlAsync(default, default, default, default, default, default); break;
            case 899: Native.@sceIoLseek(default, default, default); break;
            case 900: Native.@sceIoLseek32(default, default, default); break;
            case 901: Native.@sceIoMkdir(default, default); break;
            case 902: Native.@sceIoOpen(default, default, default); break;
            case 903: Native.@sceIoPread(default, default, default, default); break;
            case 904: Native.@sceIoPwrite(default, default, default, default); break;
            case 905: Native.@sceIoRead(default, default, default); break;
            case 906: Native.@sceIoRemove(default); break;
            case 907: Native.@sceIoRename(default, default); break;
            case 908: Native.@sceIoRmdir(default); break;
            case 909: Native.@sceIoSetPriority(default, default); break;
            case 910: Native.@sceIoSetProcessDefaultPriority(default); break;
            case 911: Native.@sceIoSetThreadDefaultPriority(default); break;
            case 912: Native.@sceIoSync(default, default); break;
            case 913: Native.@sceIoSyncByFd(default, default); break;
            case 914: Native.@sceIoWrite(default, default, default); break;
            case 915: Native.@sceJpegArmDecodeMJpeg(default, default, default, default, default, default, default); break;
            case 916: Native.@sceJpegArmDecodeMJpegYCbCr(default, default, default, default, default, default, default); break;
            case 917: Native.@sceJpegArmEncoderEncode(default, default); break;
            case 918: Native.@sceJpegArmEncoderEnd(default); break;
            case 919: Native.@sceJpegArmEncoderGetContextSize(); break;
            case 920: Native.@sceJpegArmEncoderInit(default, default, default, default, default, default); break;
            case 921: Native.@sceJpegArmEncoderSetCompressionRatio(default, default); break;
            case 922: Native.@sceJpegArmEncoderSetHeaderMode(default, default); break;
            case 923: Native.@sceJpegArmEncoderSetOutputAddr(default, default, default); break;
            case 924: Native.@sceJpegArmEncoderSetValidRegion(default, default, default); break;
            case 925: Native.@sceJpegArmGetOutputInfo(default, default, default, default, default); break;
            case 926: Native.@sceJpegDecodeMJpegYCbCr(default, default, default, default, default, default, default); break;
            case 927: Native.@sceJpegEncoderCsc(default, default, default, default, default); break;
            case 928: Native.@sceJpegEncoderEncode(default, default); break;
            case 929: Native.@sceJpegEncoderEnd(default); break;
            case 930: Native.@sceJpegEncoderGetContextSize(); break;
            case 931: Native.@sceJpegEncoderInit(default, default, default, default, default, default); break;
            case 932: Native.@sceJpegEncoderInitWithParam(default, default); break;
            case 933: Native.@sceJpegEncoderSetCompressionRatio(default, default); break;
            case 934: Native.@sceJpegEncoderSetHeaderMode(default, default); break;
            case 935: Native.@sceJpegEncoderSetOutputAddr(default, default, default); break;
            case 936: Native.@sceJpegEncoderSetValidRegion(default, default, default); break;
            case 937: Native.@sceJpegFinishMJpeg(); break;
            case 938: Native.@sceJpegGetOutputInfo(default, default, default, default, default); break;
            case 939: Native.@sceJpegInitMJpeg(default); break;
            case 940: Native.@sceJpegInitMJpegWithParam(default); break;
            case 941: Native.@sceJpegMJpegCsc(default, default, default, default, default, default); break;
            case 942: Native.@sceKernelAllocMemBlock(default, default, default, default); break;
            case 943: Native.@sceKernelAllocMemBlockForVM(default, default); break;
            case 944: Native.@sceKernelAllocUnmapMemBlock(default, default); break;
            case 945: Native.@sceKernelAtomicAddAndGet16(default, default); break;
            case 946: Native.@sceKernelAtomicAddAndGet32(default, default); break;
            case 947: Native.@sceKernelAtomicAddAndGet64(default, default); break;
            case 948: Native.@sceKernelAtomicAddAndGet8(default, default); break;
            case 949: Native.@sceKernelAtomicAddUnless16(default, default, default); break;
            case 950: Native.@sceKernelAtomicAddUnless32(default, default, default); break;
            case 951: Native.@sceKernelAtomicAddUnless64(default, default, default); break;
            case 952: Native.@sceKernelAtomicAddUnless8(default, default, default); break;
            case 953: Native.@sceKernelAtomicAndAndGet16(default, default); break;
            case 954: Native.@sceKernelAtomicAndAndGet32(default, default); break;
            case 955: Native.@sceKernelAtomicAndAndGet64(default, default); break;
            case 956: Native.@sceKernelAtomicAndAndGet8(default, default); break;
            case 957: Native.@sceKernelAtomicClearAndGet16(default, default); break;
            case 958: Native.@sceKernelAtomicClearAndGet32(default, default); break;
            case 959: Native.@sceKernelAtomicClearAndGet64(default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch15(int i)
    {
        switch (i)
        {
            case 960: Native.@sceKernelAtomicClearAndGet8(default, default); break;
            case 961: Native.@sceKernelAtomicClearMask16(default, default); break;
            case 962: Native.@sceKernelAtomicClearMask32(default, default); break;
            case 963: Native.@sceKernelAtomicClearMask64(default, default); break;
            case 964: Native.@sceKernelAtomicClearMask8(default, default); break;
            case 965: Native.@sceKernelAtomicCompareAndSet16(default, default, default); break;
            case 966: Native.@sceKernelAtomicCompareAndSet32(default, default, default); break;
            case 967: Native.@sceKernelAtomicCompareAndSet64(default, default, default); break;
            case 968: Native.@sceKernelAtomicCompareAndSet8(default, default, default); break;
            case 969: Native.@sceKernelAtomicDecIfPositive16(default); break;
            case 970: Native.@sceKernelAtomicDecIfPositive32(default); break;
            case 971: Native.@sceKernelAtomicDecIfPositive64(default); break;
            case 972: Native.@sceKernelAtomicDecIfPositive8(default); break;
            case 973: Native.@sceKernelAtomicGetAndAdd16(default, default); break;
            case 974: Native.@sceKernelAtomicGetAndAdd32(default, default); break;
            case 975: Native.@sceKernelAtomicGetAndAdd64(default, default); break;
            case 976: Native.@sceKernelAtomicGetAndAdd8(default, default); break;
            case 977: Native.@sceKernelAtomicGetAndAnd16(default, default); break;
            case 978: Native.@sceKernelAtomicGetAndAnd32(default, default); break;
            case 979: Native.@sceKernelAtomicGetAndAnd64(default, default); break;
            case 980: Native.@sceKernelAtomicGetAndAnd8(default, default); break;
            case 981: Native.@sceKernelAtomicGetAndClear16(default, default); break;
            case 982: Native.@sceKernelAtomicGetAndClear32(default, default); break;
            case 983: Native.@sceKernelAtomicGetAndClear64(default, default); break;
            case 984: Native.@sceKernelAtomicGetAndClear8(default, default); break;
            case 985: Native.@sceKernelAtomicGetAndOr16(default, default); break;
            case 986: Native.@sceKernelAtomicGetAndOr32(default, default); break;
            case 987: Native.@sceKernelAtomicGetAndOr64(default, default); break;
            case 988: Native.@sceKernelAtomicGetAndOr8(default, default); break;
            case 989: Native.@sceKernelAtomicGetAndSet16(default, default); break;
            case 990: Native.@sceKernelAtomicGetAndSet32(default, default); break;
            case 991: Native.@sceKernelAtomicGetAndSet64(default, default); break;
            case 992: Native.@sceKernelAtomicGetAndSet8(default, default); break;
            case 993: Native.@sceKernelAtomicGetAndSub16(default, default); break;
            case 994: Native.@sceKernelAtomicGetAndSub32(default, default); break;
            case 995: Native.@sceKernelAtomicGetAndSub64(default, default); break;
            case 996: Native.@sceKernelAtomicGetAndSub8(default, default); break;
            case 997: Native.@sceKernelAtomicGetAndXor16(default, default); break;
            case 998: Native.@sceKernelAtomicGetAndXor32(default, default); break;
            case 999: Native.@sceKernelAtomicGetAndXor64(default, default); break;
            case 1000: Native.@sceKernelAtomicGetAndXor8(default, default); break;
            case 1001: Native.@sceKernelAtomicOrAndGet16(default, default); break;
            case 1002: Native.@sceKernelAtomicOrAndGet32(default, default); break;
            case 1003: Native.@sceKernelAtomicOrAndGet64(default, default); break;
            case 1004: Native.@sceKernelAtomicOrAndGet8(default, default); break;
            case 1005: Native.@sceKernelAtomicSet16(default, default); break;
            case 1006: Native.@sceKernelAtomicSet32(default, default); break;
            case 1007: Native.@sceKernelAtomicSet64(default, default); break;
            case 1008: Native.@sceKernelAtomicSet8(default, default); break;
            case 1009: Native.@sceKernelAtomicSubAndGet16(default, default); break;
            case 1010: Native.@sceKernelAtomicSubAndGet32(default, default); break;
            case 1011: Native.@sceKernelAtomicSubAndGet64(default, default); break;
            case 1012: Native.@sceKernelAtomicSubAndGet8(default, default); break;
            case 1013: Native.@sceKernelAtomicXorAndGet16(default, default); break;
            case 1014: Native.@sceKernelAtomicXorAndGet32(default, default); break;
            case 1015: Native.@sceKernelAtomicXorAndGet64(default, default); break;
            case 1016: Native.@sceKernelAtomicXorAndGet8(default, default); break;
            case 1017: Native.@sceKernelBacktrace(default, default, default, default, default); break;
            case 1018: Native.@sceKernelBacktraceSelf(default, default, default, default); break;
            case 1019: Native.@sceKernelCancelCallback(default); break;
            case 1020: Native.@sceKernelCancelMsgPipe(default, default, default); break;
            case 1021: Native.@sceKernelCancelMutex(default, default, default); break;
            case 1022: Native.@sceKernelCancelSema(default, default, default); break;
            case 1023: Native.@sceKernelCancelTimer(default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch16(int i)
    {
        switch (i)
        {
            case 1024: Native.@sceKernelChangeCurrentThreadAttr(default, default); break;
            case 1025: Native.@sceKernelChangeThreadCpuAffinityMask(default, default); break;
            case 1026: Native.@sceKernelChangeThreadPriority(default, default); break;
            case 1027: Native.@sceKernelChangeThreadVfpException(default, default); break;
            case 1028: Native.@sceKernelCheckCallback(); break;
            case 1029: Native.@sceKernelCheckModelCapability(default); break;
            case 1030: Native.@sceKernelCheckThreadStack(); break;
            case 1031: Native.@sceKernelClearEventFlag(default, default); break;
            case 1032: Native.@sceKernelCloseCond(default); break;
            case 1033: Native.@sceKernelCloseMemBlock(default); break;
            case 1034: Native.@sceKernelCloseMutex(default); break;
            case 1035: Native.@sceKernelCloseRWLock(default); break;
            case 1036: Native.@sceKernelCloseSema(default); break;
            case 1037: Native.@sceKernelCloseVMDomain(); break;
            case 1038: Native.@sceKernelCreateCallback(default, default, default, default); break;
            case 1039: Native.@sceKernelCreateCond(default, default, default, default); break;
            case 1040: Native.@sceKernelCreateEventFlag(default, default, default, default); break;
            case 1041: Native.@sceKernelCreateLwCond(default, default, default, default, default); break;
            case 1042: Native.@sceKernelCreateLwMutex(default, default, default, default, default); break;
            case 1043: Native.@sceKernelCreateMsgPipe(default, default, default, default, default); break;
            case 1044: Native.@sceKernelCreateMutex(default, default, default, default); break;
            case 1045: Native.@sceKernelCreateRWLock(default, default, default); break;
            case 1046: Native.@sceKernelCreateSema(default, default, default, default, default); break;
            case 1047: Native.@sceKernelCreateThread(default, default, default, default, default, default, default); break;
            case 1048: Native.@sceKernelCreateThreadForUser(default, default, default, default); break;
            case 1049: Native.@sceKernelDeci4pClose(default); break;
            case 1050: Native.@sceKernelDeci4pDisableWatchpoint(); break;
            case 1051: Native.@sceKernelDeci4pEnableWatchpoint(); break;
            case 1052: Native.@sceKernelDeci4pIsProcessAttached(); break;
            case 1053: Native.@sceKernelDeci4pOpen(default, default, default); break;
            case 1054: Native.@sceKernelDeci4pRead(default, default, default, default); break;
            case 1055: Native.@sceKernelDeci4pRegisterCallback(default, default); break;
            case 1056: Native.@sceKernelDeci4pWrite(default, default, default, default); break;
            case 1057: Native.@sceKernelDelayThread(default); break;
            case 1058: Native.@sceKernelDelayThreadCB(default); break;
            case 1059: Native.@sceKernelDeleteCallback(default); break;
            case 1060: Native.@sceKernelDeleteCond(default); break;
            case 1061: Native.@sceKernelDeleteEventFlag(default); break;
            case 1062: Native.@sceKernelDeleteLwCond(default); break;
            case 1063: Native.@sceKernelDeleteLwMutex(default); break;
            case 1064: Native.@sceKernelDeleteMsgPipe(default); break;
            case 1065: Native.@sceKernelDeleteMutex(default); break;
            case 1066: Native.@sceKernelDeleteRWLock(default); break;
            case 1067: Native.@sceKernelDeleteSema(default); break;
            case 1068: Native.@sceKernelDeleteThread(default); break;
            case 1069: Native.@sceKernelExitDeleteThread(default); break;
            case 1070: Native.@sceKernelExitProcess(default); break;
            case 1071: Native.@sceKernelExitThread(default); break;
            case 1072: Native.@sceKernelFindMemBlockByAddr(default, default); break;
            case 1073: Native.@sceKernelFreeMemBlock(default); break;
            case 1074: Native.@sceKernelFreeMemBlockForVM(default); break;
            case 1075: Native.@sceKernelGetAllowedSdkVersionOnSystem(); break;
            case 1076: Native.@sceKernelGetCallbackCount(default); break;
            case 1077: Native.@sceKernelGetCallbackInfo(default, default); break;
            case 1078: Native.@sceKernelGetCpuId(); break;
            case 1079: Native.@sceKernelGetCurrentProcess(); break;
            case 1080: Native.@sceKernelGetEventFlagInfo(default, default); break;
            case 1081: Native.@sceKernelGetFreeMemorySize(default); break;
            case 1082: Native.@sceKernelGetGPI(); break;
            case 1083: Native.@sceKernelGetLibraryInfoByNID(default, default, default); break;
            case 1084: Native.@sceKernelGetMemBlockBase(default, default); break;
            case 1085: Native.@sceKernelGetMemBlockInfoByAddr(default, default); break;
            case 1086: Native.@sceKernelGetMemBlockInfoByRange(default, default, default); break;
            case 1087: Native.@sceKernelGetModel(); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch17(int i)
    {
        switch (i)
        {
            case 1088: Native.@sceKernelGetModelForCDialog(); break;
            case 1089: Native.@sceKernelGetModuleIdByAddr(default); break;
            case 1090: Native.@sceKernelGetModuleInfo(default, default); break;
            case 1091: Native.@sceKernelGetModuleList(default, default, default); break;
            case 1092: Native.@sceKernelGetMsgPipeInfo(default, default); break;
            case 1093: Native.@sceKernelGetMutexInfo(default, default); break;
            case 1094: Native.@sceKernelGetOpenPsId(default); break;
            case 1095: Native.@sceKernelGetProcessId(); break;
            case 1096: Native.@sceKernelGetProcessParam(); break;
            case 1097: Native.@sceKernelGetProcessTime(default); break;
            case 1098: Native.@sceKernelGetProcessTimeCore(default); break;
            case 1099: Native.@sceKernelGetProcessTimeLow(); break;
            case 1100: Native.@sceKernelGetProcessTimeLowCore(); break;
            case 1101: Native.@sceKernelGetProcessTimeWide(); break;
            case 1102: Native.@sceKernelGetProcessTimeWideCore(); break;
            case 1103: Native.@sceKernelGetRWLockInfo(default, default); break;
            case 1104: Native.@sceKernelGetRandomNumber(default, default); break;
            case 1105: Native.@sceKernelGetRemoteProcessTime(default, default); break;
            case 1106: Native.@sceKernelGetSemaInfo(default, default); break;
            case 1107: Native.@sceKernelGetStderr(); break;
            case 1108: Native.@sceKernelGetStdin(); break;
            case 1109: Native.@sceKernelGetStdout(); break;
            case 1110: Native.@sceKernelGetSubbudgetInfo(default, default); break;
            case 1111: Native.@sceKernelGetSystemInfo(default); break;
            case 1112: Native.@sceKernelGetSystemSwVersion(default); break;
            case 1113: Native.@sceKernelGetSystemTimeWide(); break;
            case 1114: Native.@sceKernelGetTLSAddr(default); break;
            case 1115: Native.@sceKernelGetThreadCpuAffinityMask(default); break;
            case 1116: Native.@sceKernelGetThreadCurrentPriority(); break;
            case 1117: Native.@sceKernelGetThreadExitStatus(default, default); break;
            case 1118: Native.@sceKernelGetThreadId(); break;
            case 1119: Native.@sceKernelGetThreadInfo(default, default); break;
            case 1120: Native.@sceKernelGetThreadRunStatus(default, default); break;
            case 1121: Native.@sceKernelGetThreadStackFreeSize(default); break;
            case 1122: Native.@sceKernelGetThreadTLSAddr(default, default); break;
            case 1123: Native.@sceKernelGetThreadmgrUIDClass(default); break;
            case 1124: Native.@sceKernelGetTimerBase(default, default); break;
            case 1125: Native.@sceKernelGetTimerEventRemainingTime(default, default); break;
            case 1126: Native.@sceKernelGetTimerInfo(default, default); break;
            case 1127: Native.@sceKernelGetTimerTime(default, default); break;
            case 1128: Native.@sceKernelIsCDialogAvailable(); break;
            case 1129: Native.@sceKernelIsCalledFromSysModule(default); break;
            case 1130: Native.@sceKernelIsGameBudget(); break;
            case 1131: Native.@sceKernelIsPSVitaTV(); break;
            case 1132: Native.@sceKernelLibcClock(); break;
            case 1133: Native.@sceKernelLibcGettimeofday(default, default); break;
            case 1134: Native.@sceKernelLibcTime(default); break;
            case 1135: Native.@sceKernelLoadModule(default, default, default); break;
            case 1136: Native.@sceKernelLoadStartModule(default, default, default, default, default, default); break;
            case 1137: Native.@sceKernelLockLwMutex(default, default, default); break;
            case 1138: Native.@sceKernelLockMutex(default, default, default); break;
            case 1139: Native.@sceKernelLockMutexCB(default, default, default); break;
            case 1140: Native.@sceKernelLockReadRWLock(default, default); break;
            case 1141: Native.@sceKernelLockReadRWLockCB(default, default); break;
            case 1142: Native.@sceKernelLockWriteRWLock(default, default); break;
            case 1143: Native.@sceKernelLockWriteRWLockCB(default, default); break;
            case 1144: Native.@sceKernelNotifyCallback(default, default); break;
            case 1145: Native.@sceKernelOpenCond(default); break;
            case 1146: Native.@sceKernelOpenMemBlock(default, default); break;
            case 1147: Native.@sceKernelOpenMutex(default); break;
            case 1148: Native.@sceKernelOpenRWLock(default); break;
            case 1149: Native.@sceKernelOpenSema(default); break;
            case 1150: Native.@sceKernelOpenVMDomain(); break;
            case 1151: Native.@sceKernelPaGetIoBaseAddress(); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch18(int i)
    {
        switch (i)
        {
            case 1152: Native.@sceKernelPaGetTimebaseFrequency(); break;
            case 1153: Native.@sceKernelPaGetTimebaseValue(); break;
            case 1154: Native.@sceKernelPaGetTraceBufferSize(default); break;
            case 1155: Native.@sceKernelPaGetTraceBufferStatus(); break;
            case 1156: Native.@sceKernelPaGetWritePointer(); break;
            case 1157: Native.@sceKernelPaInsertBookmark(default, default, default); break;
            case 1158: Native.@sceKernelPaRegister(); break;
            case 1159: Native.@sceKernelPaRemoveArmTraceByKey(default); break;
            case 1160: Native.@sceKernelPaRemoveCounterTraceByKey(default); break;
            case 1161: Native.@sceKernelPaRemoveGpuTraceByKey(default); break;
            case 1162: Native.@sceKernelPaSetBookmarkChannelEnableByKey(default, default, default); break;
            case 1163: Native.@sceKernelPaStartByKey(default); break;
            case 1164: Native.@sceKernelPaStopByKey(default); break;
            case 1165: Native.@sceKernelPaUnregister(default); break;
            case 1166: Native.@sceKernelPerfArmPmonClose(); break;
            case 1167: Native.@sceKernelPerfArmPmonOpen(); break;
            case 1168: Native.@sceKernelPerfArmPmonReset(default); break;
            case 1169: Native.@sceKernelPerfArmPmonSelectEvent(default, default, default); break;
            case 1170: Native.@sceKernelPerfArmPmonSetCounterValue(default, default, default); break;
            case 1171: Native.@sceKernelPerfArmPmonStart(default); break;
            case 1172: Native.@sceKernelPerfArmPmonStop(default); break;
            case 1173: Native.@sceKernelPollEventFlag(default, default, default, default); break;
            case 1174: Native.@sceKernelPollSema(default, default); break;
            case 1175: Native.@sceKernelPowerLock(default); break;
            case 1176: Native.@sceKernelPowerTick(default); break;
            case 1177: Native.@sceKernelPowerUnlock(default); break;
            case 1178: Native.@sceKernelPrintBacktrace(default, default); break;
            case 1179: Native.@sceKernelReceiveMsgPipe(default, default, default, default, default, default); break;
            case 1180: Native.@sceKernelReceiveMsgPipeCB(default, default, default, default, default, default); break;
            case 1181: Native.@sceKernelRegisterProcessTerminationCallback(default, default); break;
            case 1182: Native.@sceKernelRegisterThreadEventHandler(default, default, default, default, default); break;
            case 1183: Native.@sceKernelSendMsgPipe(default, default, default, default, default, default); break;
            case 1184: Native.@sceKernelSendMsgPipeCB(default, default, default, default, default, default); break;
            case 1185: Native.@sceKernelSendSignal(default); break;
            case 1186: Native.@sceKernelSetEventFlag(default, default); break;
            case 1187: Native.@sceKernelSetGPO(default); break;
            case 1188: Native.@sceKernelSetTimerEvent(default, default, default, default); break;
            case 1189: Native.@sceKernelSetTimerTime(default, default); break;
            case 1190: Native.@sceKernelSignalCond(default); break;
            case 1191: Native.@sceKernelSignalCondAll(default); break;
            case 1192: Native.@sceKernelSignalCondTo(default, default); break;
            case 1193: Native.@sceKernelSignalLwCond(default); break;
            case 1194: Native.@sceKernelSignalLwCondAll(default); break;
            case 1195: Native.@sceKernelSignalLwCondTo(default, default); break;
            case 1196: Native.@sceKernelSignalSema(default, default); break;
            case 1197: Native.@sceKernelStartModule(default, default, default, default, default, default); break;
            case 1198: Native.@sceKernelStartThread(default, default, default); break;
            case 1199: Native.@sceKernelStopModule(default, default, default, default, default, default); break;
            case 1200: Native.@sceKernelStopUnloadModule(default, default, default, default, default, default); break;
            case 1201: Native.@sceKernelSyncVMDomain(default, default, default); break;
            case 1202: Native.@sceKernelTryLockLwMutex(default, default); break;
            case 1203: Native.@sceKernelTryLockMutex(default, default); break;
            case 1204: Native.@sceKernelTryLockReadRWLock(default); break;
            case 1205: Native.@sceKernelTryLockWriteRWLock(default); break;
            case 1206: Native.@sceKernelTryReceiveMsgPipe(default, default, default, default, default); break;
            case 1207: Native.@sceKernelTrySendMsgPipe(default, default, default, default, default); break;
            case 1208: Native.@sceKernelUnloadModule(default, default, default); break;
            case 1209: Native.@sceKernelUnlockLwMutex(default, default); break;
            case 1210: Native.@sceKernelUnlockMutex(default, default); break;
            case 1211: Native.@sceKernelUnlockReadRWLock(default); break;
            case 1212: Native.@sceKernelUnlockWriteRWLock(default); break;
            case 1213: Native.@sceKernelUnregisterProcessTerminationCallback(default, default); break;
            case 1214: Native.@sceKernelUnregisterThreadEventHandler(default); break;
            case 1215: Native.@sceKernelWaitCond(default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch19(int i)
    {
        switch (i)
        {
            case 1216: Native.@sceKernelWaitCondCB(default, default); break;
            case 1217: Native.@sceKernelWaitEvent(default, default, default, default, default); break;
            case 1218: Native.@sceKernelWaitEventFlag(default, default, default, default, default); break;
            case 1219: Native.@sceKernelWaitEventFlagCB(default, default, default, default, default); break;
            case 1220: Native.@sceKernelWaitLwCond(default, default); break;
            case 1221: Native.@sceKernelWaitSema(default, default, default); break;
            case 1222: Native.@sceKernelWaitSemaCB(default, default, default); break;
            case 1223: Native.@sceKernelWaitSignal(default, default, default); break;
            case 1224: Native.@sceKernelWaitThreadEnd(default, default, default); break;
            case 1225: Native.@sceKernelWaitThreadEndCB(default, default, default); break;
            case 1226: Native.@sceLibSspStackChkFail(); break;
            case 1227: Native.@sceLiveAreaEnableBgAppMode(); break;
            case 1228: Native.@sceLiveAreaGetFrameRevision(default, default); break;
            case 1229: Native.@sceLiveAreaGetFrameUserData(default, default, default); break;
            case 1230: Native.@sceLiveAreaGetRevision(default); break;
            case 1231: Native.@sceLiveAreaGetStatus(); break;
            case 1232: Native.@sceLiveAreaReplaceAllAsync(default); break;
            case 1233: Native.@sceLiveAreaReplaceAllForTitleAsync(default, default, default); break;
            case 1234: Native.@sceLiveAreaReplaceAllForTitleSync(default, default, default); break;
            case 1235: Native.@sceLiveAreaReplaceAllSync(default); break;
            case 1236: Native.@sceLiveAreaUpdateFrameAsync(default, default, default, default, default); break;
            case 1237: Native.@sceLiveAreaUpdateFrameForTitleAsync(default, default, default, default, default, default); break;
            case 1238: Native.@sceLiveAreaUpdateFrameForTitleSync(default, default, default, default, default, default); break;
            case 1239: Native.@sceLiveAreaUpdateFrameSync(default, default, default, default, default); break;
            case 1240: Native.@sceLiveAreaUpdateFramesForTitleAsync(default, default, default, default, default, default); break;
            case 1241: Native.@sceLiveAreaUpdateFramesForTitleSync(default, default, default, default, default, default); break;
            case 1242: Native.@sceLocationCancelGetLocation(default); break;
            case 1243: Native.@sceLocationClose(default); break;
            case 1244: Native.@sceLocationConfirm(default); break;
            case 1245: Native.@sceLocationConfirmAbort(default); break;
            case 1246: Native.@sceLocationConfirmGetResult(default, default); break;
            case 1247: Native.@sceLocationConfirmGetStatus(default, default); break;
            case 1248: Native.@sceLocationGetHeading(default, default); break;
            case 1249: Native.@sceLocationGetLocation(default, default); break;
            case 1250: Native.@sceLocationGetMethod(default, default, default); break;
            case 1251: Native.@sceLocationGetPermission(default, default); break;
            case 1252: Native.@sceLocationOpen(default, default, default); break;
            case 1253: Native.@sceLocationReopen(default, default, default); break;
            case 1254: Native.@sceLocationSetGpsEmulationFile(default); break;
            case 1255: Native.@sceLocationStartHeadingCallback(default, default, default, default); break;
            case 1256: Native.@sceLocationStartLocationCallback(default, default, default, default); break;
            case 1257: Native.@sceLocationStopHeadingCallback(default); break;
            case 1258: Native.@sceLocationStopLocationCallback(default); break;
            case 1259: Native.@sceLsdbAppDatabaseBeginTransaction(default); break;
            case 1260: Native.@sceLsdbAppDatabaseEnd(default); break;
            case 1261: Native.@sceLsdbAppDatabaseEnd2(default); break;
            case 1262: Native.@sceLsdbAppDatabaseEndTransaction(default, default); break;
            case 1263: Native.@sceLsdbAppDatabaseInit(default); break;
            case 1264: Native.@sceLsdbAppDatabaseInit2(default); break;
            case 1265: Native.@sceLsdbAppInfoExists(default, default); break;
            case 1266: Native.@sceLsdbClearNewEventFlags(default); break;
            case 1267: Native.@sceLsdbClearNewEventPopup(default, default); break;
            case 1268: Native.@sceLsdbClearNewEventPopups(default); break;
            case 1269: Native.@sceLsdbClearPendingNewEventNotification(default); break;
            case 1270: Native.@sceLsdbClose(); break;
            case 1271: Native.@sceLsdbDeleteAllThemes(default); break;
            case 1272: Native.@sceLsdbDeleteIconByTitleId(default, default); break;
            case 1273: Native.@sceLsdbDeleteLiveArea(default); break;
            case 1274: Native.@sceLsdbDeleteLiveAreaSfEntry(default, default, default); break;
            case 1275: Native.@sceLsdbDeleteNewEvents(default); break;
            case 1276: Native.@sceLsdbDeletePage(default, default); break;
            case 1277: Native.@sceLsdbDeleteTheme(default, default); break;
            case 1278: Native.@sceLsdbDeleteTitleData(default, default, default, default); break;
            case 1279: Native.@sceLsdbGetAdNetworkRtcTick(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch20(int i)
    {
        switch (i)
        {
            case 1280: Native.@sceLsdbGetAllAppInfo(default, default, default); break;
            case 1281: Native.@sceLsdbGetAppInfoFromDatabase(default, default, default); break;
            case 1282: Native.@sceLsdbGetAppInfoValue(default, default, default); break;
            case 1283: Native.@sceLsdbGetAppInfoValueFromDatabase(default, default, default, default); break;
            case 1284: Native.@sceLsdbGetAppMetadataLocationType(default); break;
            case 1285: Native.@sceLsdbGetAppVer(default); break;
            case 1286: Native.@sceLsdbGetAttribute(default); break;
            case 1287: Native.@sceLsdbGetBackgroundTitleId(default); break;
            case 1288: Native.@sceLsdbGetBootInstallDir(default); break;
            case 1289: Native.@sceLsdbGetBootParamAttribute(default); break;
            case 1290: Native.@sceLsdbGetBootable(default); break;
            case 1291: Native.@sceLsdbGetCategory(default); break;
            case 1292: Native.@sceLsdbGetConfigInt64FromDatabase(default, default, default); break;
            case 1293: Native.@sceLsdbGetConfigStringFromDatabase(default, default, default); break;
            case 1294: Native.@sceLsdbGetContentId(default); break;
            case 1295: Native.@sceLsdbGetContentLocation(default); break;
            case 1296: Native.@sceLsdbGetCountedIconCount(default); break;
            case 1297: Native.@sceLsdbGetCountry(default); break;
            case 1298: Native.@sceLsdbGetCurrentRtcTick(default); break;
            case 1299: Native.@sceLsdbGetDatabaseLanguageIndex(); break;
            case 1300: Native.@sceLsdbGetDiscId(default); break;
            case 1301: Native.@sceLsdbGetExtendedMemoryMode(default); break;
            case 1302: Native.@sceLsdbGetFilteredTitleIdsFromDatabase(default, default, default, default); break;
            case 1303: Native.@sceLsdbGetFirstPopupNewEvent(default, default); break;
            case 1304: Native.@sceLsdbGetFolderPageNosByTitle(default, default, default); break;
            case 1305: Native.@sceLsdbGetForegroundTitleId(default); break;
            case 1306: Native.@sceLsdbGetGameDataId(default); break;
            case 1307: Native.@sceLsdbGetIconCountInPageRange(default, default, default); break;
            case 1308: Native.@sceLsdbGetIconInfoById(default, default, default, default); break;
            case 1309: Native.@sceLsdbGetIconInfoByTitleId(default, default, default, default, default); break;
            case 1310: Native.@sceLsdbGetIconReservedBlob(default, default, default); break;
            case 1311: Native.@sceLsdbGetIconsInPageRange(default, default, default, default); break;
            case 1312: Native.@sceLsdbGetInstallDirSavedataAdd1(default); break;
            case 1313: Native.@sceLsdbGetLastAppDatabaseError(); break;
            case 1314: Native.@sceLsdbGetLastLaunchTime(default); break;
            case 1315: Native.@sceLsdbGetLiveAreaActivityDisabled(default); break;
            case 1316: Native.@sceLsdbGetLiveAreaCompatibilityMode(default); break;
            case 1317: Native.@sceLsdbGetLiveAreaContentsPath(default); break;
            case 1318: Native.@sceLsdbGetLiveAreaFrameUserData(default, default, default, default, default); break;
            case 1319: Native.@sceLsdbGetLiveAreaFrames(default, default, default, default); break;
            case 1320: Native.@sceLsdbGetLiveAreaModifiedDate(default, default, default); break;
            case 1321: Native.@sceLsdbGetLiveAreaPath(); break;
            case 1322: Native.@sceLsdbGetLiveAreaPccInfo(default, default, default); break;
            case 1323: Native.@sceLsdbGetLiveAreaPreviewDisabled(default); break;
            case 1324: Native.@sceLsdbGetLiveAreaRevision(default, default, default, default); break;
            case 1325: Native.@sceLsdbGetLiveAreaSystemVersion(default); break;
            case 1326: Native.@sceLsdbGetLiveAreaTitleIdNotInList(default, default, default); break;
            case 1327: Native.@sceLsdbGetLiveAreaType(default); break;
            case 1328: Native.@sceLsdbGetName(default); break;
            case 1329: Native.@sceLsdbGetNewEvent(default, default); break;
            case 1330: Native.@sceLsdbGetNewEventActionTypeHigh(default, default); break;
            case 1331: Native.@sceLsdbGetNewEventIconData(default, default, default); break;
            case 1332: Native.@sceLsdbGetNewEventPopupCount(default); break;
            case 1333: Native.@sceLsdbGetNewEvents(default, default, default, default, default, default); break;
            case 1334: Native.@sceLsdbGetNpCommunicationId(default); break;
            case 1335: Native.@sceLsdbGetNpEnvironment(); break;
            case 1336: Native.@sceLsdbGetNpLanguage(); break;
            case 1337: Native.@sceLsdbGetOriginalPath(default); break;
            case 1338: Native.@sceLsdbGetPageCount(default); break;
            case 1339: Native.@sceLsdbGetPageInfo(default, default, default, default); break;
            case 1340: Native.@sceLsdbGetParentalLevel(default); break;
            case 1341: Native.@sceLsdbGetPhysicalContiguousMemoryBudget(default); break;
            case 1342: Native.@sceLsdbGetPic0Path(default); break;
            case 1343: Native.@sceLsdbGetPromoteAttribute(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch21(int i)
    {
        switch (i)
        {
            case 1344: Native.@sceLsdbGetRecentlyUsedTitleIdsByCategoriesFromDatabase(default, default, default, default, default); break;
            case 1345: Native.@sceLsdbGetRegion(); break;
            case 1346: Native.@sceLsdbGetSelfPath(default); break;
            case 1347: Native.@sceLsdbGetShellApplicationType(default); break;
            case 1348: Native.@sceLsdbGetStitle(default); break;
            case 1349: Native.@sceLsdbGetStitleKeyForLanguage(default); break;
            case 1350: Native.@sceLsdbGetSupportUri(default); break;
            case 1351: Native.@sceLsdbGetSystemLanguageIndex(); break;
            case 1352: Native.@sceLsdbGetSystemVersion(default); break;
            case 1353: Native.@sceLsdbGetThemeCount(default); break;
            case 1354: Native.@sceLsdbGetTitle(default); break;
            case 1355: Native.@sceLsdbGetTitleId(default); break;
            case 1356: Native.@sceLsdbGetTotalMemoryBudget(default); break;
            case 1357: Native.@sceLsdbGetType(default); break;
            case 1358: Native.@sceLsdbGetUpdateStatus(default); break;
            case 1359: Native.@sceLsdbGetUriPrefixesFromDatabase(default, default, default, default); break;
            case 1360: Native.@sceLsdbGetUserContentRating(); break;
            case 1361: Native.@sceLsdbHasPendingNewEventNotification(default); break;
            case 1362: Native.@sceLsdbIconLayoutClose(); break;
            case 1363: Native.@sceLsdbIconLayoutDeleteEntry(default); break;
            case 1364: Native.@sceLsdbIconLayoutDeleteFile(); break;
            case 1365: Native.@sceLsdbIconLayoutFileExists(); break;
            case 1366: Native.@sceLsdbIconLayoutGetEntry(default, default); break;
            case 1367: Native.@sceLsdbIconLayoutGetSpecialPageCount(); break;
            case 1368: Native.@sceLsdbIconLayoutOpen(); break;
            case 1369: Native.@sceLsdbIconLayoutPositionExists(default, default); break;
            case 1370: Native.@sceLsdbIconLayoutSetEntry(default, default); break;
            case 1371: Native.@sceLsdbIconLayoutSetWritesDisabled(default); break;
            case 1372: Native.@sceLsdbIconLayoutShiftPages(default, default); break;
            case 1373: Native.@sceLsdbIconLayoutUpdateParentByPageNo(default, default, default, default); break;
            case 1374: Native.@sceLsdbInsertApplication(default, default, default, default, default); break;
            case 1375: Native.@sceLsdbInsertIcon(default, default, default); break;
            case 1376: Native.@sceLsdbInsertIconWithParent(default, default, default, default, default, default); break;
            case 1377: Native.@sceLsdbInsertNewEvent(default, default); break;
            case 1378: Native.@sceLsdbInsertPage(default, default, default, default); break;
            case 1379: Native.@sceLsdbIsCategoryGda(default); break;
            case 1380: Native.@sceLsdbIsCurrentTimeInRange(default, default, default); break;
            case 1381: Native.@sceLsdbIsGameCategoryOrLiveAreaSystemVersion1Or2(default); break;
            case 1382: Native.@sceLsdbIsGameOrEgCategory(default); break;
            case 1383: Native.@sceLsdbIsLiveAreaActivitySupported(default); break;
            case 1384: Native.@sceLsdbLiveAreaFrameGetItem(default, default); break;
            case 1385: Native.@sceLsdbLiveAreaFrameInit(default); break;
            case 1386: Native.@sceLsdbLiveAreaFrameListEnd(default); break;
            case 1387: Native.@sceLsdbLiveAreaFrameListInit(default); break;
            case 1388: Native.@sceLsdbLiveAreaParserEnd(default); break;
            case 1389: Native.@sceLsdbLiveAreaParserInit(default, default, default, default); break;
            case 1390: Native.@sceLsdbLiveAreaParserSetDefaultTemplate(default); break;
            case 1391: Native.@sceLsdbLiveAreaParserSetLocale(default, default, default, default); break;
            case 1392: Native.@sceLsdbLiveAreaSfEntryExists(default, default, default); break;
            case 1393: Native.@sceLsdbMapLanguageIndex(default, default); break;
            case 1394: Native.@sceLsdbMarkNewEventsDeleted(default, default); break;
            case 1395: Native.@sceLsdbMoveIcons(default, default, default, default, default); break;
            case 1396: Native.@sceLsdbNewEventDatabaseClose(default); break;
            case 1397: Native.@sceLsdbNewEventDatabaseInit(default); break;
            case 1398: Native.@sceLsdbNewEventDatabaseInit2(default); break;
            case 1399: Native.@sceLsdbNewEventDatabaseOpen(default); break;
            case 1400: Native.@sceLsdbNormalizeBool(default); break;
            case 1401: Native.@sceLsdbOpen(default); break;
            case 1402: Native.@sceLsdbParseLiveAreaFrame(default, default, default, default, default, default, default, default); break;
            case 1403: Native.@sceLsdbParseLiveAreaTemplate(default); break;
            case 1404: Native.@sceLsdbParseVersion(default); break;
            case 1405: Native.@sceLsdbParseVersion2(default); break;
            case 1406: Native.@sceLsdbQueryAppInfoExists(default, default); break;
            case 1407: Native.@sceLsdbQueryContextClose(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch22(int i)
    {
        switch (i)
        {
            case 1408: Native.@sceLsdbQueryContextEnd(default); break;
            case 1409: Native.@sceLsdbQueryContextEnd2(default); break;
            case 1410: Native.@sceLsdbQueryContextInit(default); break;
            case 1411: Native.@sceLsdbQueryContextInit2(default); break;
            case 1412: Native.@sceLsdbQueryContextOpen(default); break;
            case 1413: Native.@sceLsdbQueryContextTestAndClearFlag(default, default); break;
            case 1414: Native.@sceLsdbQueryGetAppInfo(default, default, default); break;
            case 1415: Native.@sceLsdbQueryGetAppInfoValue(default, default, default, default); break;
            case 1416: Native.@sceLsdbQueryGetConfigInt64(default, default, default); break;
            case 1417: Native.@sceLsdbQueryGetConfigString(default, default, default); break;
            case 1418: Native.@sceLsdbQueryGetFilteredTitleIds(default, default, default, default); break;
            case 1419: Native.@sceLsdbQueryGetIconInfo(default, default, default, default); break;
            case 1420: Native.@sceLsdbQueryGetRecentlyUsedTitleIdsByCategories(default, default, default, default, default); break;
            case 1421: Native.@sceLsdbQueryGetTheme(default, default, default, default); break;
            case 1422: Native.@sceLsdbQueryGetThemeIds(default, default); break;
            case 1423: Native.@sceLsdbQueryGetTotalThemeSize(default); break;
            case 1424: Native.@sceLsdbQueryGetUriPrefixes(default, default, default, default); break;
            case 1425: Native.@sceLsdbQueryResolveUriTitleId(default, default, default, default); break;
            case 1426: Native.@sceLsdbRefreshAppInfo(default); break;
            case 1427: Native.@sceLsdbRefreshLiveAreaRecords(default, default); break;
            case 1428: Native.@sceLsdbRegisterAppInfoObserver(default, default, default); break;
            case 1429: Native.@sceLsdbReopen(); break;
            case 1430: Native.@sceLsdbReplaceApplication(default, default, default, default, default); break;
            case 1431: Native.@sceLsdbReplaceIconsInPages(default, default, default); break;
            case 1432: Native.@sceLsdbReplaceLiveAreaContents(default, default, default, default, default, default, default); break;
            case 1433: Native.@sceLsdbReplaceTheme(default, default, default, default); break;
            case 1434: Native.@sceLsdbResetNewEventsAndLiveArea(); break;
            case 1435: Native.@sceLsdbResolveUriTitleIdFromDatabase(default, default, default, default); break;
            case 1436: Native.@sceLsdbSetAppInfoValueMasked(default, default, default, default); break;
            case 1437: Native.@sceLsdbSetAppInfoValueMaskedFromDatabase(default, default, default, default, default); break;
            case 1438: Native.@sceLsdbSetConfigInt64Masked(default, default, default); break;
            case 1439: Native.@sceLsdbSetConfigInt64MaskedFromDatabase(default, default, default, default); break;
            case 1440: Native.@sceLsdbSetConfigString(default, default); break;
            case 1441: Native.@sceLsdbSetConfigStringFromDatabase(default, default, default); break;
            case 1442: Native.@sceLsdbSetContentRatingCallback(default); break;
            case 1443: Native.@sceLsdbSetLiveAreaModifiedDate(default, default, default); break;
            case 1444: Native.@sceLsdbSetLiveAreaPath(default); break;
            case 1445: Native.@sceLsdbSetLiveAreaSfEntry(default, default, default); break;
            case 1446: Native.@sceLsdbUnregisterAppInfoObserver(default); break;
            case 1447: Native.@sceLsdbUpdateApplication(default, default, default, default); break;
            case 1448: Native.@sceLsdbUpdateIconInfo(default, default, default, default, default, default); break;
            case 1449: Native.@sceLsdbUpdateLiveAreaFrames(default, default, default, default, default, default, default, default); break;
            case 1450: Native.@sceLsdbUpdateLiveAreaFromContents(default, default); break;
            case 1451: Native.@sceLsdbUpdateLiveAreaPccInfo(default, default, default, default, default); break;
            case 1452: Native.@sceLsdbUpdateLocalizedData(default); break;
            case 1453: Native.@sceLsdbUpdateNewEventFlags(default, default, default); break;
            case 1454: Native.@sceLsdbUpdateNewEvents(default, default, default); break;
            case 1455: Native.@sceLsdbUpdatePages(default, default, default); break;
            case 1456: Native.@sceLsdbUpdateThemeLayout(default, default, default); break;
            case 1457: Native.@sceLsdb_29B275BA(default, default); break;
            case 1458: Native.@sceM4vdecCreateDecoder(default, default, default); break;
            case 1459: Native.@sceM4vdecDecode(default, default, default); break;
            case 1460: Native.@sceM4vdecDecodeStop(default, default); break;
            case 1461: Native.@sceM4vdecDeleteDecoder(default); break;
            case 1462: Native.@sceM4vdecQueryDecoderMemSize(default, default, default); break;
            case 1463: Native.@sceMotionDevGetAccCalibData(default); break;
            case 1464: Native.@sceMotionDevGetAccCalibData2(default, default); break;
            case 1465: Native.@sceMotionDevGetCalibrationData(default, default, default); break;
            case 1466: Native.@sceMotionDevGetCalibrationHeader(default, default); break;
            case 1467: Native.@sceMotionDevGetCurrentMagnCalibData(default); break;
            case 1468: Native.@sceMotionDevGetCurrentMagnStabilityLevel(default); break;
            case 1469: Native.@sceMotionDevGetDeviceInfo(default); break;
            case 1470: Native.@sceMotionDevGetDeviceLocation(default); break;
            case 1471: Native.@sceMotionDevGetFactoryMagnCalibData(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch23(int i)
    {
        switch (i)
        {
            case 1472: Native.@sceMotionDevGetGyroBias(default); break;
            case 1473: Native.@sceMotionDevGetGyroBias2(default, default); break;
            case 1474: Native.@sceMotionDevGetGyroCalibData(default); break;
            case 1475: Native.@sceMotionDevGetGyroCalibData2(default, default); break;
            case 1476: Native.@sceMotionDevGetMeasMode(default); break;
            case 1477: Native.@sceMotionDevIsReady(); break;
            case 1478: Native.@sceMotionDevMagnSamplingStart(); break;
            case 1479: Native.@sceMotionDevMagnSamplingStop(); break;
            case 1480: Native.@sceMotionDevRead(default, default, default); break;
            case 1481: Native.@sceMotionDevRead2(default, default, default, default); break;
            case 1482: Native.@sceMotionDevReadForMagnCalib(default, default); break;
            case 1483: Native.@sceMotionDevSamplingStart(); break;
            case 1484: Native.@sceMotionDevSamplingStart2(default); break;
            case 1485: Native.@sceMotionDevSamplingStop(); break;
            case 1486: Native.@sceMotionDevSamplingStop2(default); break;
            case 1487: Native.@sceMotionDevSetSamplingMode(default); break;
            case 1488: Native.@sceMotionDevUpdateMagnCalibData(default, default); break;
            case 1489: Native.@sceMotionDevUpdateMagnStabilityLevel(default); break;
            case 1490: Native.@sceMotionGetAngleThreshold(); break;
            case 1491: Native.@sceMotionGetBasicOrientation(default); break;
            case 1492: Native.@sceMotionGetDeadband(); break;
            case 1493: Native.@sceMotionGetDeviceLocation(default); break;
            case 1494: Native.@sceMotionGetGyroBiasCorrection(); break;
            case 1495: Native.@sceMotionGetMagnetometerState(); break;
            case 1496: Native.@sceMotionGetSensorState(default, default); break;
            case 1497: Native.@sceMotionGetState(default); break;
            case 1498: Native.@sceMotionGetTiltCorrection(); break;
            case 1499: Native.@sceMotionMagnetometerOff(); break;
            case 1500: Native.@sceMotionMagnetometerOn(); break;
            case 1501: Native.@sceMotionReset(); break;
            case 1502: Native.@sceMotionRotateYaw(default); break;
            case 1503: Native.@sceMotionSetAngleThreshold(default); break;
            case 1504: Native.@sceMotionSetDeadband(default); break;
            case 1505: Native.@sceMotionSetGyroBiasCorrection(default); break;
            case 1506: Native.@sceMotionSetTiltCorrection(default); break;
            case 1507: Native.@sceMotionStartSampling(); break;
            case 1508: Native.@sceMotionStopSampling(); break;
            case 1509: Native.@sceMp4RecAddAudioSample(default, default, default); break;
            case 1510: Native.@sceMp4RecAddVideoSample(default, default, default); break;
            case 1511: Native.@sceMp4RecCreateRecorder(default); break;
            case 1512: Native.@sceMp4RecCsc(default, default); break;
            case 1513: Native.@sceMp4RecDeleteRecorder(default); break;
            case 1514: Native.@sceMp4RecInit(default, default); break;
            case 1515: Native.@sceMp4RecQueryPhysicalMemSize(default, default, default, default); break;
            case 1516: Native.@sceMp4RecTerm(default, default); break;
            case 1517: Native.@sceMsgDialogAbort(); break;
            case 1518: Native.@sceMsgDialogClose(); break;
            case 1519: Native.@sceMsgDialogGetResult(default); break;
            case 1520: Native.@sceMsgDialogGetStatus(); break;
            case 1521: Native.@sceMsgDialogInit(default); break;
            case 1522: Native.@sceMsgDialogParamInit(default); break;
            case 1523: Native.@sceMsgDialogProgressBarInc(default, default); break;
            case 1524: Native.@sceMsgDialogProgressBarSetMsg(default, default); break;
            case 1525: Native.@sceMsgDialogProgressBarSetValue(default, default); break;
            case 1526: Native.@sceMsgDialogTerm(); break;
            case 1527: Native.@sceMtpIfStartDriver(default); break;
            case 1528: Native.@sceMtpIfStopDriver(default); break;
            case 1529: Native.@sceMusicExportFromFile(default, default, default, default, default, default, default, default); break;
            case 1530: Native.@sceNetAccept(default, default, default); break;
            case 1531: Native.@sceNetAdhocGetPdpStat(default, default); break;
            case 1532: Native.@sceNetAdhocGetPtpStat(default, default); break;
            case 1533: Native.@sceNetAdhocGetSocketAlert(default, default); break;
            case 1534: Native.@sceNetAdhocInit(); break;
            case 1535: Native.@sceNetAdhocMatchingAbortSendData(default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch24(int i)
    {
        switch (i)
        {
            case 1536: Native.@sceNetAdhocMatchingCancelTarget(default, default); break;
            case 1537: Native.@sceNetAdhocMatchingCancelTargetWithOpt(default, default, default, default); break;
            case 1538: Native.@sceNetAdhocMatchingCreate(default, default, default, default, default, default, default, default, default); break;
            case 1539: Native.@sceNetAdhocMatchingDelete(default); break;
            case 1540: Native.@sceNetAdhocMatchingGetHelloOpt(default, default, default); break;
            case 1541: Native.@sceNetAdhocMatchingGetMembers(default, default, default); break;
            case 1542: Native.@sceNetAdhocMatchingInit(default, default); break;
            case 1543: Native.@sceNetAdhocMatchingSelectTarget(default, default, default, default); break;
            case 1544: Native.@sceNetAdhocMatchingSendData(default, default, default, default); break;
            case 1545: Native.@sceNetAdhocMatchingSetHelloOpt(default, default, default); break;
            case 1546: Native.@sceNetAdhocMatchingStart(default, default, default, default, default, default); break;
            case 1547: Native.@sceNetAdhocMatchingStop(default); break;
            case 1548: Native.@sceNetAdhocMatchingTerm(); break;
            case 1549: Native.@sceNetAdhocPdpCreate(default, default, default, default); break;
            case 1550: Native.@sceNetAdhocPdpDelete(default, default); break;
            case 1551: Native.@sceNetAdhocPdpRecv(default, default, default, default, default, default, default); break;
            case 1552: Native.@sceNetAdhocPdpSend(default, default, default, default, default, default, default); break;
            case 1553: Native.@sceNetAdhocPollSocket(default, default, default, default); break;
            case 1554: Native.@sceNetAdhocPtpAccept(default, default, default, default, default); break;
            case 1555: Native.@sceNetAdhocPtpClose(default, default); break;
            case 1556: Native.@sceNetAdhocPtpConnect(default, default, default); break;
            case 1557: Native.@sceNetAdhocPtpFlush(default, default, default); break;
            case 1558: Native.@sceNetAdhocPtpListen(default, default, default, default, default, default, default); break;
            case 1559: Native.@sceNetAdhocPtpOpen(default, default, default, default, default, default, default, default); break;
            case 1560: Native.@sceNetAdhocPtpRecv(default, default, default, default, default); break;
            case 1561: Native.@sceNetAdhocPtpSend(default, default, default, default, default); break;
            case 1562: Native.@sceNetAdhocSetSocketAlert(default, default); break;
            case 1563: Native.@sceNetAdhocTerm(); break;
            case 1564: Native.@sceNetAdhocctlGetAddrByName(default, default, default); break;
            case 1565: Native.@sceNetAdhocctlGetAdhocId(default); break;
            case 1566: Native.@sceNetAdhocctlGetEtherAddr(default); break;
            case 1567: Native.@sceNetAdhocctlGetNameByAddr(default, default); break;
            case 1568: Native.@sceNetAdhocctlGetParameter(default); break;
            case 1569: Native.@sceNetAdhocctlGetPeerInfo(default, default, default); break;
            case 1570: Native.@sceNetAdhocctlGetPeerList(default, default); break;
            case 1571: Native.@sceNetAdhocctlInit(default); break;
            case 1572: Native.@sceNetAdhocctlTerm(); break;
            case 1573: Native.@sceNetBind(default, default, default); break;
            case 1574: Native.@sceNetCheckDialogAbort(); break;
            case 1575: Native.@sceNetCheckDialogGetPS3ConnectInfo(default); break;
            case 1576: Native.@sceNetCheckDialogGetResult(default); break;
            case 1577: Native.@sceNetCheckDialogGetStatus(); break;
            case 1578: Native.@sceNetCheckDialogInit(default); break;
            case 1579: Native.@sceNetCheckDialogParamInit(default); break;
            case 1580: Native.@sceNetCheckDialogTerm(); break;
            case 1581: Native.@sceNetClearDnsCache(default); break;
            case 1582: Native.@sceNetConnect(default, default, default); break;
            case 1583: Native.@sceNetCtlAdhocDisconnect(); break;
            case 1584: Native.@sceNetCtlAdhocGetInAddr(default); break;
            case 1585: Native.@sceNetCtlAdhocGetPeerList(default, default); break;
            case 1586: Native.@sceNetCtlAdhocGetResult(default, default); break;
            case 1587: Native.@sceNetCtlAdhocGetState(default); break;
            case 1588: Native.@sceNetCtlAdhocRegisterCallback(default, default, default); break;
            case 1589: Native.@sceNetCtlAdhocUnregisterCallback(default); break;
            case 1590: Native.@sceNetCtlCheckCallback(); break;
            case 1591: Native.@sceNetCtlGetNatInfo(default); break;
            case 1592: Native.@sceNetCtlInetGetInfo(default, default); break;
            case 1593: Native.@sceNetCtlInetGetResult(default, default); break;
            case 1594: Native.@sceNetCtlInetGetState(default); break;
            case 1595: Native.@sceNetCtlInetRegisterCallback(default, default, default); break;
            case 1596: Native.@sceNetCtlInetUnregisterCallback(default); break;
            case 1597: Native.@sceNetCtlInit(); break;
            case 1598: Native.@sceNetCtlTerm(); break;
            case 1599: Native.@sceNetDumpAbort(default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch25(int i)
    {
        switch (i)
        {
            case 1600: Native.@sceNetDumpCreate(default, default, default); break;
            case 1601: Native.@sceNetDumpDestroy(default); break;
            case 1602: Native.@sceNetDumpRead(default, default, default, default); break;
            case 1603: Native.@sceNetEmulationGet(default, default); break;
            case 1604: Native.@sceNetEmulationSet(default, default); break;
            case 1605: Native.@sceNetEpollAbort(default, default); break;
            case 1606: Native.@sceNetEpollControl(default, default, default, default); break;
            case 1607: Native.@sceNetEpollCreate(default, default); break;
            case 1608: Native.@sceNetEpollDestroy(default); break;
            case 1609: Native.@sceNetEpollWait(default, default, default, default); break;
            case 1610: Native.@sceNetEpollWaitCB(default, default, default, default); break;
            case 1611: Native.@sceNetErrnoLoc(); break;
            case 1612: Native.@sceNetEtherNtostr(default, default, default); break;
            case 1613: Native.@sceNetEtherStrton(default, default); break;
            case 1614: Native.@sceNetGetMacAddress(default, default); break;
            case 1615: Native.@sceNetGetSockIdInfo(default, default, default); break;
            case 1616: Native.@sceNetGetSockInfo(default, default, default, default); break;
            case 1617: Native.@sceNetGetStatisticsInfo(default, default); break;
            case 1618: Native.@sceNetGetpeername(default, default, default); break;
            case 1619: Native.@sceNetGetsockname(default, default, default); break;
            case 1620: Native.@sceNetGetsockopt(default, default, default, default, default); break;
            case 1621: Native.@sceNetHtonl(default); break;
            case 1622: Native.@sceNetHtonll(default); break;
            case 1623: Native.@sceNetHtons(default); break;
            case 1624: Native.@sceNetInetNtop(default, default, default, default); break;
            case 1625: Native.@sceNetInetPton(default, default, default); break;
            case 1626: Native.@sceNetInit(default); break;
            case 1627: Native.@sceNetListen(default, default); break;
            case 1628: Native.@sceNetNtohl(default); break;
            case 1629: Native.@sceNetNtohll(default); break;
            case 1630: Native.@sceNetNtohs(default); break;
            case 1631: Native.@sceNetRecv(default, default, default, default); break;
            case 1632: Native.@sceNetRecvfrom(default, default, default, default, default, default); break;
            case 1633: Native.@sceNetRecvmsg(default, default, default); break;
            case 1634: Native.@sceNetResolverAbort(default, default); break;
            case 1635: Native.@sceNetResolverCreate(default, default, default); break;
            case 1636: Native.@sceNetResolverDestroy(default); break;
            case 1637: Native.@sceNetResolverGetError(default, default); break;
            case 1638: Native.@sceNetResolverStartAton(default, default, default, default, default, default, default); break;
            case 1639: Native.@sceNetResolverStartNtoa(default, default, default, default, default, default); break;
            case 1640: Native.@sceNetSend(default, default, default, default); break;
            case 1641: Native.@sceNetSendmsg(default, default, default); break;
            case 1642: Native.@sceNetSendto(default, default, default, default, default, default); break;
            case 1643: Native.@sceNetSetDnsInfo(default, default); break;
            case 1644: Native.@sceNetSetsockopt(default, default, default, default, default); break;
            case 1645: Native.@sceNetShowIfconfig(default, default); break;
            case 1646: Native.@sceNetShowNetstat(); break;
            case 1647: Native.@sceNetShowRoute(); break;
            case 1648: Native.@sceNetShutdown(default, default); break;
            case 1649: Native.@sceNetSocket(default, default, default, default); break;
            case 1650: Native.@sceNetSocketAbort(default, default); break;
            case 1651: Native.@sceNetSocketClose(default); break;
            case 1652: Native.@sceNetSyscallAccept(default, default, default); break;
            case 1653: Native.@sceNetSyscallBind(default, default, default); break;
            case 1654: Native.@sceNetSyscallClose(default); break;
            case 1655: Native.@sceNetSyscallConnect(default, default, default); break;
            case 1656: Native.@sceNetSyscallControl(default, default, default, default); break;
            case 1657: Native.@sceNetSyscallDescriptorClose(default); break;
            case 1658: Native.@sceNetSyscallDescriptorCreate(default, default); break;
            case 1659: Native.@sceNetSyscallDescriptorCtl(default, default, default, default); break;
            case 1660: Native.@sceNetSyscallDumpAbort(default, default); break;
            case 1661: Native.@sceNetSyscallDumpClose(default); break;
            case 1662: Native.@sceNetSyscallDumpCreate(default, default, default); break;
            case 1663: Native.@sceNetSyscallDumpRead(default, default, default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch26(int i)
    {
        switch (i)
        {
            case 1664: Native.@sceNetSyscallEpollAbort(default, default); break;
            case 1665: Native.@sceNetSyscallEpollClose(default); break;
            case 1666: Native.@sceNetSyscallEpollCreate(default, default); break;
            case 1667: Native.@sceNetSyscallEpollCtl(default, default, default, default); break;
            case 1668: Native.@sceNetSyscallEpollWait(default); break;
            case 1669: Native.@sceNetSyscallGetIfList(default, default); break;
            case 1670: Native.@sceNetSyscallGetSockinfo(default, default, default, default); break;
            case 1671: Native.@sceNetSyscallGetpeername(default, default, default); break;
            case 1672: Native.@sceNetSyscallGetsockname(default, default, default); break;
            case 1673: Native.@sceNetSyscallGetsockopt(default); break;
            case 1674: Native.@sceNetSyscallIcmConnect(default, default); break;
            case 1675: Native.@sceNetSyscallIoctl(default, default, default); break;
            case 1676: Native.@sceNetSyscallListen(default, default); break;
            case 1677: Native.@sceNetSyscallRecvfrom(default); break;
            case 1678: Native.@sceNetSyscallRecvmsg(default, default, default); break;
            case 1679: Native.@sceNetSyscallSendmsg(default, default, default); break;
            case 1680: Native.@sceNetSyscallSendto(default); break;
            case 1681: Native.@sceNetSyscallSetsockopt(default); break;
            case 1682: Native.@sceNetSyscallShutdown(default, default); break;
            case 1683: Native.@sceNetSyscallSocket(default, default, default, default); break;
            case 1684: Native.@sceNetSyscallSocketAbort(default, default); break;
            case 1685: Native.@sceNetSyscallSysctl(default); break;
            case 1686: Native.@sceNetTerm(); break;
            case 1687: Native.@sceNgsAT9GetSectionDetails(default, default, default, default); break;
            case 1688: Native.@sceNgsModuleCheckParamsInRangeInternal(default, default, default, default); break;
            case 1689: Native.@sceNgsModuleGetNumPresets(default, default, default); break;
            case 1690: Native.@sceNgsModuleGetNumPresetsInternal(default, default, default); break;
            case 1691: Native.@sceNgsModuleGetPreset(default, default, default, default); break;
            case 1692: Native.@sceNgsModuleGetPresetInternal(default, default, default, default); break;
            case 1693: Native.@sceNgsPatchCreateRouting(default, default); break;
            case 1694: Native.@sceNgsPatchCreateRoutingInternal(default, default); break;
            case 1695: Native.@sceNgsPatchGetInfo(default, default, default); break;
            case 1696: Native.@sceNgsPatchRemoveRouting(default); break;
            case 1697: Native.@sceNgsPatchRemoveRoutingInternal(default); break;
            case 1698: Native.@sceNgsRackGetRequiredMemorySize(default, default, default); break;
            case 1699: Native.@sceNgsRackGetRequiredMemorySizeInternal(default, default, default); break;
            case 1700: Native.@sceNgsRackGetVoiceHandle(default, default, default); break;
            case 1701: Native.@sceNgsRackGetVoiceHandleInternal(default, default, default); break;
            case 1702: Native.@sceNgsRackInit(default, default, default, default); break;
            case 1703: Native.@sceNgsRackInitInternal(default, default, default, default); break;
            case 1704: Native.@sceNgsRackRelease(default, default); break;
            case 1705: Native.@sceNgsRackReleaseInternal(default, default); break;
            case 1706: Native.@sceNgsRackSetParamErrorCallback(default, default); break;
            case 1707: Native.@sceNgsRackSetParamErrorCallbackInternal(default, default); break;
            case 1708: Native.@sceNgsSulphaGetInfoInternal(default, default); break;
            case 1709: Native.@sceNgsSulphaGetModuleListInternal(default, default, default); break;
            case 1710: Native.@sceNgsSulphaGetSynthUpdateCallbackInternal(default, default, default); break;
            case 1711: Native.@sceNgsSulphaQueryModuleInternal(default, default); break;
            case 1712: Native.@sceNgsSulphaSetSynthUpdateCallbackInternal(default, default, default); break;
            case 1713: Native.@sceNgsSystemGetCallbackListInternal(default, default, default); break;
            case 1714: Native.@sceNgsSystemGetRequiredMemorySize(default, default); break;
            case 1715: Native.@sceNgsSystemGetRequiredMemorySizeInternal(default, default); break;
            case 1716: Native.@sceNgsSystemInit(default, default, default, default); break;
            case 1717: Native.@sceNgsSystemInitInternal(default, default, default, default); break;
            case 1718: Native.@sceNgsSystemLock(default); break;
            case 1719: Native.@sceNgsSystemLockInternal(default); break;
            case 1720: Native.@sceNgsSystemPullDataInternal(default, default, default); break;
            case 1721: Native.@sceNgsSystemPushDataInternal(default); break;
            case 1722: Native.@sceNgsSystemRelease(default); break;
            case 1723: Native.@sceNgsSystemReleaseInternal(default); break;
            case 1724: Native.@sceNgsSystemSetFlags(default, default); break;
            case 1725: Native.@sceNgsSystemSetFlagsInternal(default, default); break;
            case 1726: Native.@sceNgsSystemSetParamErrorCallback(default, default); break;
            case 1727: Native.@sceNgsSystemSetParamErrorCallbackInternal(default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch27(int i)
    {
        switch (i)
        {
            case 1728: Native.@sceNgsSystemUnlock(default); break;
            case 1729: Native.@sceNgsSystemUnlockInternal(default); break;
            case 1730: Native.@sceNgsSystemUpdate(default); break;
            case 1731: Native.@sceNgsSystemUpdateInternal(default); break;
            case 1732: Native.@sceNgsVoiceBypassModule(default, default, default); break;
            case 1733: Native.@sceNgsVoiceBypassModuleInternal(default, default, default); break;
            case 1734: Native.@sceNgsVoiceClearDirtyFlagInternal(default, default); break;
            case 1735: Native.@sceNgsVoiceDefGetAtrac9Voice(); break;
            case 1736: Native.@sceNgsVoiceDefGetAtrac9VoiceInternal(); break;
            case 1737: Native.@sceNgsVoiceDefGetCompressorBuss(); break;
            case 1738: Native.@sceNgsVoiceDefGetCompressorBussInternal(); break;
            case 1739: Native.@sceNgsVoiceDefGetCompressorSideChainBuss(); break;
            case 1740: Native.@sceNgsVoiceDefGetCompressorSideChainBussInternal(); break;
            case 1741: Native.@sceNgsVoiceDefGetDelayBuss(); break;
            case 1742: Native.@sceNgsVoiceDefGetDelayBussInternal(); break;
            case 1743: Native.@sceNgsVoiceDefGetDistortionBuss(); break;
            case 1744: Native.@sceNgsVoiceDefGetDistortionBussInternal(); break;
            case 1745: Native.@sceNgsVoiceDefGetEnvelopeBuss(); break;
            case 1746: Native.@sceNgsVoiceDefGetEnvelopeBussInternal(); break;
            case 1747: Native.@sceNgsVoiceDefGetEqBuss(); break;
            case 1748: Native.@sceNgsVoiceDefGetEqBussInternal(); break;
            case 1749: Native.@sceNgsVoiceDefGetMasterBuss(); break;
            case 1750: Native.@sceNgsVoiceDefGetMasterBussInternal(); break;
            case 1751: Native.@sceNgsVoiceDefGetMixerBuss(); break;
            case 1752: Native.@sceNgsVoiceDefGetMixerBussInternal(); break;
            case 1753: Native.@sceNgsVoiceDefGetPauserBuss(); break;
            case 1754: Native.@sceNgsVoiceDefGetPauserBussInternal(); break;
            case 1755: Native.@sceNgsVoiceDefGetPitchShiftBuss(); break;
            case 1756: Native.@sceNgsVoiceDefGetPitchshiftBussInternal(); break;
            case 1757: Native.@sceNgsVoiceDefGetReverbBuss(); break;
            case 1758: Native.@sceNgsVoiceDefGetReverbBussInternal(); break;
            case 1759: Native.@sceNgsVoiceDefGetSasEmuVoice(); break;
            case 1760: Native.@sceNgsVoiceDefGetSasEmuVoiceInternal(); break;
            case 1761: Native.@sceNgsVoiceDefGetScreamAtrac9Voice(); break;
            case 1762: Native.@sceNgsVoiceDefGetScreamVoice(); break;
            case 1763: Native.@sceNgsVoiceDefGetScreamVoiceAT9Internal(); break;
            case 1764: Native.@sceNgsVoiceDefGetScreamVoiceInternal(); break;
            case 1765: Native.@sceNgsVoiceDefGetSimpleAtrac9Voice(); break;
            case 1766: Native.@sceNgsVoiceDefGetSimpleAtrac9VoiceInternal(); break;
            case 1767: Native.@sceNgsVoiceDefGetSimpleVoice(); break;
            case 1768: Native.@sceNgsVoiceDefGetSimpleVoiceInternal(); break;
            case 1769: Native.@sceNgsVoiceDefGetTemplate1(); break;
            case 1770: Native.@sceNgsVoiceDefGetTemplate1Internal(); break;
            case 1771: Native.@sceNgsVoiceDefinitionGetPresetInternal(default, default, default); break;
            case 1772: Native.@sceNgsVoiceGetInfo(default, default); break;
            case 1773: Native.@sceNgsVoiceGetModuleBypass(default, default, default); break;
            case 1774: Native.@sceNgsVoiceGetModuleBypassInternal(default, default, default); break;
            case 1775: Native.@sceNgsVoiceGetModuleType(default, default, default); break;
            case 1776: Native.@sceNgsVoiceGetOutputPatch(default, default, default, default); break;
            case 1777: Native.@sceNgsVoiceGetOutputPatchInternal(default, default, default, default); break;
            case 1778: Native.@sceNgsVoiceGetParamsOutOfRange(default, default, default); break;
            case 1779: Native.@sceNgsVoiceGetParamsOutOfRangeBufferedInternal(default, default, default); break;
            case 1780: Native.@sceNgsVoiceGetStateData(default, default, default, default); break;
            case 1781: Native.@sceNgsVoiceInit(default, default, default); break;
            case 1782: Native.@sceNgsVoiceInitInternal(default, default, default); break;
            case 1783: Native.@sceNgsVoiceKeyOff(default); break;
            case 1784: Native.@sceNgsVoiceKeyOffInternal(default); break;
            case 1785: Native.@sceNgsVoiceKill(default); break;
            case 1786: Native.@sceNgsVoiceKillInternal(default); break;
            case 1787: Native.@sceNgsVoiceLockParams(default, default, default, default); break;
            case 1788: Native.@sceNgsVoicePatchSetVolume(default, default, default, default); break;
            case 1789: Native.@sceNgsVoicePatchSetVolumes(default, default, default, default); break;
            case 1790: Native.@sceNgsVoicePatchSetVolumesMatrix(default, default); break;
            case 1791: Native.@sceNgsVoicePause(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch28(int i)
    {
        switch (i)
        {
            case 1792: Native.@sceNgsVoicePauseInternal(default); break;
            case 1793: Native.@sceNgsVoicePlay(default); break;
            case 1794: Native.@sceNgsVoicePlayInternal(default); break;
            case 1795: Native.@sceNgsVoiceResume(default); break;
            case 1796: Native.@sceNgsVoiceResumeInternal(default); break;
            case 1797: Native.@sceNgsVoiceSetAllBypassesInternal(default, default); break;
            case 1798: Native.@sceNgsVoiceSetFinishedCallback(default, default, default); break;
            case 1799: Native.@sceNgsVoiceSetFinishedCallbackInternal(default, default, default); break;
            case 1800: Native.@sceNgsVoiceSetModuleCallback(default, default, default, default); break;
            case 1801: Native.@sceNgsVoiceSetModuleCallbackInternal(default, default, default, default); break;
            case 1802: Native.@sceNgsVoiceSetParamsBlock(default, default, default, default); break;
            case 1803: Native.@sceNgsVoiceSetPreset(default, default); break;
            case 1804: Native.@sceNgsVoiceSetPresetInternal(default, default); break;
            case 1805: Native.@sceNgsVoiceUnlockParams(default, default); break;
            case 1806: Native.@sceNotificationUtilBgAppInitialize(); break;
            case 1807: Native.@sceNotificationUtilCleanHistory(); break;
            case 1808: Native.@sceNotificationUtilProgressBegin(default); break;
            case 1809: Native.@sceNotificationUtilProgressFinish(default); break;
            case 1810: Native.@sceNotificationUtilProgressUpdate(default); break;
            case 1811: Native.@sceNotificationUtilSendNotification(default); break;
            case 1812: Native.@sceNpDrmPackageInstallOngoing(default, default); break;
            case 1813: Native.@sceNpDrmPackageIsGameExist(); break;
            case 1814: Native.@sceNpDrmPackageUninstallOngoing(default, default); break;
            case 1815: Native.@sceNpDrmSaveDataFormatOngoing(default, default); break;
            case 1816: Native.@sceNpDrmSaveDataInstallOngoing(default, default); break;
            case 1817: Native.@sceNpInit(default, default); break;
            case 1818: Native.@sceNpManagerGetAccountRegion(default, default); break;
            case 1819: Native.@sceNpManagerGetNpId(default); break;
            case 1820: Native.@sceNpTerm(); break;
            case 1821: Native.@scePafCreateHeap(default, default, default, default, default); break;
            case 1822: Native.@scePafDeleteHeap(default); break;
            case 1823: Native.@scePafFreeWithContext(default, default); break;
            case 1824: Native.@scePafGetCurrentClockLocalTime(default); break;
            case 1825: Native.@scePafGraphicsUpdateCurrentWave(default, default); break;
            case 1826: Native.@scePafMallocAlignWithContext(default, default, default); break;
            case 1827: Native.@scePafMallocWithContext(default, default); break;
            case 1828: Native.@scePafReallocWithContext(default, default, default); break;
            case 1829: Native.@scePafSha1Init(default); break;
            case 1830: Native.@scePafSha1Result(default, default); break;
            case 1831: Native.@scePafSha1Update(default, default, default); break;
            case 1832: Native.@scePerfArmPmonGetCounterValue(default, default, default); break;
            case 1833: Native.@scePerfArmPmonReset(default); break;
            case 1834: Native.@scePerfArmPmonSelectEvent(default, default, default); break;
            case 1835: Native.@scePerfArmPmonSetCounterValue(default, default, default); break;
            case 1836: Native.@scePerfArmPmonSoftwareIncrement(default); break;
            case 1837: Native.@scePerfArmPmonStart(default); break;
            case 1838: Native.@scePerfArmPmonStop(default); break;
            case 1839: Native.@scePerfGetTimebaseFrequency(); break;
            case 1840: Native.@scePerfGetTimebaseValue(); break;
            case 1841: Native.@scePhotoExportFromData(default, default, default, default, default, default, default, default); break;
            case 1842: Native.@scePhotoExportFromFile(default, default, default, default, default, default, default); break;
            case 1843: Native.@scePhotoImportDialogAbort(); break;
            case 1844: Native.@scePhotoImportDialogGetResult(default); break;
            case 1845: Native.@scePhotoImportDialogGetStatus(); break;
            case 1846: Native.@scePhotoImportDialogInit(default); break;
            case 1847: Native.@scePhotoImportDialogParamInit(default); break;
            case 1848: Native.@scePhotoImportDialogTerm(); break;
            case 1849: Native.@scePhotoReviewDialogAbort(); break;
            case 1850: Native.@scePhotoReviewDialogGetResult(default); break;
            case 1851: Native.@scePhotoReviewDialogGetStatus(); break;
            case 1852: Native.@scePhotoReviewDialogInit(default); break;
            case 1853: Native.@scePhotoReviewDialogParamInit(default); break;
            case 1854: Native.@scePhotoReviewDialogTerm(); break;
            case 1855: Native.@scePowerGetArmClockFrequency(); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch29(int i)
    {
        switch (i)
        {
            case 1856: Native.@scePowerGetBatteryCycleCount(); break;
            case 1857: Native.@scePowerGetBatteryFullCapacity(); break;
            case 1858: Native.@scePowerGetBatteryLifePercent(); break;
            case 1859: Native.@scePowerGetBatteryLifeTime(); break;
            case 1860: Native.@scePowerGetBatteryRemainCapacity(); break;
            case 1861: Native.@scePowerGetBatterySOH(); break;
            case 1862: Native.@scePowerGetBatteryTemp(); break;
            case 1863: Native.@scePowerGetBatteryVolt(); break;
            case 1864: Native.@scePowerGetBusClockFrequency(); break;
            case 1865: Native.@scePowerGetGpuClockFrequency(); break;
            case 1866: Native.@scePowerGetGpuXbarClockFrequency(); break;
            case 1867: Native.@scePowerGetUsingWireless(); break;
            case 1868: Native.@scePowerIsBatteryCharging(); break;
            case 1869: Native.@scePowerIsLowBattery(); break;
            case 1870: Native.@scePowerIsPowerOnline(); break;
            case 1871: Native.@scePowerIsSuspendRequired(); break;
            case 1872: Native.@scePowerRegisterCallback(default); break;
            case 1873: Native.@scePowerRequestColdReset(); break;
            case 1874: Native.@scePowerRequestDisplayOff(); break;
            case 1875: Native.@scePowerRequestDisplayOn(); break;
            case 1876: Native.@scePowerRequestStandby(); break;
            case 1877: Native.@scePowerRequestSuspend(); break;
            case 1878: Native.@scePowerSetArmClockFrequency(default); break;
            case 1879: Native.@scePowerSetBusClockFrequency(default); break;
            case 1880: Native.@scePowerSetConfigurationMode(default); break;
            case 1881: Native.@scePowerSetGpuClockFrequency(default); break;
            case 1882: Native.@scePowerSetGpuXbarClockFrequency(default); break;
            case 1883: Native.@scePowerSetUsingWireless(default); break;
            case 1884: Native.@scePowerUnregisterCallback(default); break;
            case 1885: Native.@scePromoterUtilityCheckExist(default, default); break;
            case 1886: Native.@scePromoterUtilityDeletePkg(default); break;
            case 1887: Native.@scePromoterUtilityExit(); break;
            case 1888: Native.@scePromoterUtilityGetResult(default); break;
            case 1889: Native.@scePromoterUtilityGetState(default); break;
            case 1890: Native.@scePromoterUtilityInit(); break;
            case 1891: Native.@scePromoterUtilityPromoteImport(default); break;
            case 1892: Native.@scePromoterUtilityPromotePkg(default, default); break;
            case 1893: Native.@scePromoterUtilityPromotePkgWithRif(default, default); break;
            case 1894: Native.@scePromoterUtilityUpdateLiveArea(default); break;
            case 1895: Native.@scePsmDrmGetActInfo(default, default, default, default); break;
            case 1896: Native.@scePsmDrmGetRifInfo(default, default, default, default); break;
            case 1897: Native.@scePsmDrmGetRifKey(default, default, default, default); break;
            case 1898: Native.@scePsmDrmGetRifName(default); break;
            case 1899: Native.@scePsmDrmGetRifNameForInstall(default, default); break;
            case 1900: Native.@scePsmDrmRemoveActData(default); break;
            case 1901: Native.@scePvfClose(default); break;
            case 1902: Native.@scePvfDoneLib(default); break;
            case 1903: Native.@scePvfFindFont(default, default, default); break;
            case 1904: Native.@scePvfFindOptimumFont(default, default, default); break;
            case 1905: Native.@scePvfFlush(default); break;
            case 1906: Native.@scePvfGetCharGlyphImage(default, default, default); break;
            case 1907: Native.@scePvfGetCharGlyphImage_Clip(default, default, default, default, default, default, default); break;
            case 1908: Native.@scePvfGetCharImageRect(default, default, default); break;
            case 1909: Native.@scePvfGetCharInfo(default, default, default); break;
            case 1910: Native.@scePvfGetFontInfo(default, default); break;
            case 1911: Native.@scePvfGetFontInfoByIndexNumber(default, default, default); break;
            case 1912: Native.@scePvfGetFontList(default, default, default); break;
            case 1913: Native.@scePvfGetKerningInfo(default, default, default, default); break;
            case 1914: Native.@scePvfGetNumFontList(default, default); break;
            case 1915: Native.@scePvfIsElement(default, default); break;
            case 1916: Native.@scePvfNewLib(default, default); break;
            case 1917: Native.@scePvfOpen(default, default, default, default); break;
            case 1918: Native.@scePvfOpenDefaultJapaneseFontOnSharedMemory(default, default); break;
            case 1919: Native.@scePvfOpenDefaultLatinFontOnSharedMemory(default, default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch30(int i)
    {
        switch (i)
        {
            case 1920: Native.@scePvfOpenUserFile(default, default, default, default); break;
            case 1921: Native.@scePvfOpenUserFileWithSubfontIndex(default, default, default, default, default); break;
            case 1922: Native.@scePvfOpenUserMemory(default, default, default, default); break;
            case 1923: Native.@scePvfOpenUserMemoryWithSubfontIndex(default, default, default, default, default); break;
            case 1924: Native.@scePvfPixelToPointH(default, default, default); break;
            case 1925: Native.@scePvfPixelToPointV(default, default, default); break;
            case 1926: Native.@scePvfPointToPixelH(default, default, default); break;
            case 1927: Native.@scePvfPointToPixelV(default, default, default); break;
            case 1928: Native.@scePvfSetAltCharacterCode(default, default); break;
            case 1929: Native.@scePvfSetCharSize(default, default, default); break;
            case 1930: Native.@scePvfSetEM(default, default); break;
            case 1931: Native.@scePvfSetEmboldenRate(default, default); break;
            case 1932: Native.@scePvfSetResolution(default, default, default); break;
            case 1933: Native.@scePvfSetSkewValue(default, default, default); break;
            case 1934: Native.@sceRazorGpuCaptureEnableSalvage(default); break;
            case 1935: Native.@sceRazorGpuCaptureSetTriggerNextFrame(default); break;
            case 1936: Native.@sceRazorGpuLiveSetBuffer(default, default, default); break;
            case 1937: Native.@sceRazorGpuLiveSetMetricsGroup(default); break;
            case 1938: Native.@sceRazorGpuLiveStart(); break;
            case 1939: Native.@sceRazorGpuLiveStop(); break;
            case 1940: Native.@sceRegMgrGetInitVals(default, default, default); break;
            case 1941: Native.@sceRegMgrGetKeyBin(default, default, default, default); break;
            case 1942: Native.@sceRegMgrGetKeyInt(default, default, default); break;
            case 1943: Native.@sceRegMgrGetKeyStr(default, default, default, default); break;
            case 1944: Native.@sceRegMgrGetKeys(default, default, default); break;
            case 1945: Native.@sceRegMgrGetRegVersion(default, default); break;
            case 1946: Native.@sceRegMgrSetKeyBin(default, default, default, default); break;
            case 1947: Native.@sceRegMgrSetKeyInt(default, default, default); break;
            case 1948: Native.@sceRegMgrSetKeyStr(default, default, default, default); break;
            case 1949: Native.@sceRegMgrSetKeys(default, default, default); break;
            case 1950: Native.@sceRegMgrSystemParamGetBin(default, default, default); break;
            case 1951: Native.@sceRegMgrSystemParamGetInt(default, default); break;
            case 1952: Native.@sceRegMgrSystemParamGetStr(default, default, default); break;
            case 1953: Native.@sceRegMgrSystemParamSetBin(default, default, default); break;
            case 1954: Native.@sceRegMgrSystemParamSetInt(default, default); break;
            case 1955: Native.@sceRegMgrSystemParamSetStr(default, default, default); break;
            case 1956: Native.@sceRtcCheckValid(default); break;
            case 1957: Native.@sceRtcCompareTick(default, default); break;
            case 1958: Native.@sceRtcConvertLocalTimeToUtc(default, default); break;
            case 1959: Native.@sceRtcConvertUtcToLocalTime(default, default); break;
            case 1960: Native.@sceRtcFormatRFC2822(default, default, default); break;
            case 1961: Native.@sceRtcFormatRFC2822LocalTime(default, default); break;
            case 1962: Native.@sceRtcFormatRFC3339(default, default, default); break;
            case 1963: Native.@sceRtcFormatRFC3339LocalTime(default, default); break;
            case 1964: Native.@sceRtcGetAccumulativeTime(); break;
            case 1965: Native.@sceRtcGetCurrentAdNetworkTick(default); break;
            case 1966: Native.@sceRtcGetCurrentClock(default, default); break;
            case 1967: Native.@sceRtcGetCurrentClockLocalTime(default); break;
            case 1968: Native.@sceRtcGetCurrentDebugNetworkTick(default); break;
            case 1969: Native.@sceRtcGetCurrentGpsTick(default); break;
            case 1970: Native.@sceRtcGetCurrentNetworkTick(default); break;
            case 1971: Native.@sceRtcGetCurrentRetainedNetworkTick(default); break;
            case 1972: Native.@sceRtcGetCurrentTick(default); break;
            case 1973: Native.@sceRtcGetDay(default); break;
            case 1974: Native.@sceRtcGetDayOfWeek(default, default, default); break;
            case 1975: Native.@sceRtcGetDaysInMonth(default, default); break;
            case 1976: Native.@sceRtcGetDosTime(default, default); break;
            case 1977: Native.@sceRtcGetHour(default); break;
            case 1978: Native.@sceRtcGetLastAdjustedTick(default); break;
            case 1979: Native.@sceRtcGetLastReincarnatedTick(default); break;
            case 1980: Native.@sceRtcGetMicrosecond(default); break;
            case 1981: Native.@sceRtcGetMinute(default); break;
            case 1982: Native.@sceRtcGetMonth(default); break;
            case 1983: Native.@sceRtcGetSecond(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch31(int i)
    {
        switch (i)
        {
            case 1984: Native.@sceRtcGetTick(default, default); break;
            case 1985: Native.@sceRtcGetTickResolution(); break;
            case 1986: Native.@sceRtcGetTime64_t(default, default); break;
            case 1987: Native.@sceRtcGetTime_t(default, default); break;
            case 1988: Native.@sceRtcGetWin32FileTime(default, default); break;
            case 1989: Native.@sceRtcGetYear(default); break;
            case 1990: Native.@sceRtcIsLeapYear(default); break;
            case 1991: Native.@sceRtcParseDateTime(default, default); break;
            case 1992: Native.@sceRtcParseRFC3339(default, default); break;
            case 1993: Native.@sceRtcSetDay(default, default); break;
            case 1994: Native.@sceRtcSetDosTime(default, default); break;
            case 1995: Native.@sceRtcSetHour(default, default); break;
            case 1996: Native.@sceRtcSetMicrosecond(default, default); break;
            case 1997: Native.@sceRtcSetMinute(default, default); break;
            case 1998: Native.@sceRtcSetMonth(default, default); break;
            case 1999: Native.@sceRtcSetSecond(default, default); break;
            case 2000: Native.@sceRtcSetTick(default, default); break;
            case 2001: Native.@sceRtcSetTime64_t(default, default); break;
            case 2002: Native.@sceRtcSetTime_t(default, default); break;
            case 2003: Native.@sceRtcSetWin32FileTime(default, default); break;
            case 2004: Native.@sceRtcSetYear(default, default); break;
            case 2005: Native.@sceRtcTickAddDays(default, default, default); break;
            case 2006: Native.@sceRtcTickAddHours(default, default, default); break;
            case 2007: Native.@sceRtcTickAddMicroseconds(default, default, default); break;
            case 2008: Native.@sceRtcTickAddMinutes(default, default, default); break;
            case 2009: Native.@sceRtcTickAddMonths(default, default, default); break;
            case 2010: Native.@sceRtcTickAddSeconds(default, default, default); break;
            case 2011: Native.@sceRtcTickAddTicks(default, default, default); break;
            case 2012: Native.@sceRtcTickAddWeeks(default, default, default); break;
            case 2013: Native.@sceRtcTickAddYears(default, default, default); break;
            case 2014: Native.@sceSblACMgrIsGameProgram(default); break;
            case 2015: Native.@sceSblDmac5AesCbcDec(default, default, default, default, default, default); break;
            case 2016: Native.@sceSblDmac5AesCbcEnc(default, default, default, default, default, default); break;
            case 2017: Native.@sceSblDmac5AesCtrDec(default, default, default, default, default, default); break;
            case 2018: Native.@sceSblDmac5AesCtrEnc(default, default, default, default, default, default); break;
            case 2019: Native.@sceSblDmac5EncDec(default, default); break;
            case 2020: Native.@sceSblDmac5EncDecKeyGen(default, default, default); break;
            case 2021: Native.@sceSblDmac5HashTransform(default, default, default); break;
            case 2022: Native.@sceSblDmac5HmacKeyGen(default, default, default, default); break;
            case 2023: Native.@sceSblDmac5Sha256Digest(default, default, default); break;
            case 2024: Native.@sceSblGcAuthMgrGetMediaIdType01(default); break;
            case 2025: Native.@sceSblGcAuthMgrPcactActivation(default, default); break;
            case 2026: Native.@sceSblGcAuthMgrPcactGetChallenge(default, default, default); break;
            case 2027: Native.@sceSblGcAuthMgrPkgVry(default, default); break;
            case 2028: Native.@sceSblLicMgrActivateDevkit(default); break;
            case 2029: Native.@sceSblLicMgrActivateFromFs(); break;
            case 2030: Native.@sceSblLicMgrClearActivationData(); break;
            case 2031: Native.@sceSblLicMgrGetActivationKey(default); break;
            case 2032: Native.@sceSblLicMgrGetExpireDate(default, default); break;
            case 2033: Native.@sceSblLicMgrGetIssueNo(default, default); break;
            case 2034: Native.@sceSblLicMgrGetLicenseStatus(); break;
            case 2035: Native.@sceSblLicMgrGetUsageTimeLimit(default); break;
            case 2036: Native.@sceSblPmMgrAuthEtoI(); break;
            case 2037: Native.@sceSblPmMgrGetCurrentMode(default); break;
            case 2038: Native.@sceSblPmMgrGetProductModeForUser(default); break;
            case 2039: Native.@sceSblPmMgrGetProductModeFromNVS(default); break;
            case 2040: Native.@sceSblPmMgrSetProductModeOffForUser(); break;
            case 2041: Native.@sceSblQafManagerDeleteQafTokenForUser(); break;
            case 2042: Native.@sceSblQafManagerGetQafNameForUser(default, default); break;
            case 2043: Native.@sceSblQafManagerIsAllowKernelDebugForUser(); break;
            case 2044: Native.@sceSblQafMgrDeleteQafToken2(); break;
            case 2045: Native.@sceSblQafMgrGetQafName(default, default); break;
            case 2046: Native.@sceSblQafMgrGetQafToken2(default); break;
            case 2047: Native.@sceSblQafMgrIsAllowAllDebugMenuDisplay(); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch32(int i)
    {
        switch (i)
        {
            case 2048: Native.@sceSblQafMgrIsAllowForceUpdate(); break;
            case 2049: Native.@sceSblQafMgrIsAllowLimitedDebugMenuDisplay(); break;
            case 2050: Native.@sceSblQafMgrIsAllowMinimumDebugMenuDisplay(); break;
            case 2051: Native.@sceSblQafMgrIsAllowNonQAPup(); break;
            case 2052: Native.@sceSblQafMgrIsAllowNpFullTest(); break;
            case 2053: Native.@sceSblQafMgrIsAllowNpTest(); break;
            case 2054: Native.@sceSblQafMgrIsAllowRemoteSysmoduleLoad(); break;
            case 2055: Native.@sceSblQafMgrIsAllowScreenShotAlways(); break;
            case 2056: Native.@sceSblQafMgrSetQafToken2(default); break;
            case 2057: Native.@sceSblRtcMgrGetCpRtcLogical(default); break;
            case 2058: Native.@sceSblRtcMgrGetCpRtcPhysicalForUser(default); break;
            case 2059: Native.@sceSblRtcMgrGetCpSerialId(default); break;
            case 2060: Native.@sceSblRtcMgrSetCpActivationKey(); break;
            case 2061: Native.@sceSblRtcMgrSetCpRtcLogical(default); break;
            case 2062: Native.@sceSblRtcMgrSetCpRtcPhysicalAndKey(default); break;
            case 2063: Native.@sceSblRtcMgrSetCpRtcPhysicalForUser(default); break;
            case 2064: Native.@sceSblUsAllocateBuffer(default, default); break;
            case 2065: Native.@sceSblUsCheckSystemIntegrity(); break;
            case 2066: Native.@sceSblUsExtractSpackage(default, default, default); break;
            case 2067: Native.@sceSblUsGetApplicableVersion(default, default); break;
            case 2068: Native.@sceSblUsGetExtractSpackage(default, default, default); break;
            case 2069: Native.@sceSblUsGetSpkgInfo(default, default); break;
            case 2070: Native.@sceSblUsGetStatus(default, default, default); break;
            case 2071: Native.@sceSblUsGetUpdateMode(default); break;
            case 2072: Native.@sceSblUsInformUpdateFinished(default, default, default); break;
            case 2073: Native.@sceSblUsInformUpdateOngoing(default, default); break;
            case 2074: Native.@sceSblUsInformUpdateStarted(default, default, default, default); break;
            case 2075: Native.@sceSblUsInspectSpackage(default, default, default); break;
            case 2076: Native.@sceSblUsPowerControl(default, default); break;
            case 2077: Native.@sceSblUsReleaseBuffer(default); break;
            case 2078: Native.@sceSblUsSetSwInfoBin(default, default, default, default); break;
            case 2079: Native.@sceSblUsSetSwInfoInt(default, default, default); break;
            case 2080: Native.@sceSblUsSetSwInfoStr(default, default, default, default); break;
            case 2081: Native.@sceSblUsSetUpdateMode(default); break;
            case 2082: Native.@sceSblUsUpdateSpackage(default, default, default); break;
            case 2083: Native.@sceSblUsVerifyPup(default); break;
            case 2084: Native.@sceSblUsVerifyPupAdditionalSign(default); break;
            case 2085: Native.@sceSblUsVerifyPupHeader(default); break;
            case 2086: Native.@sceSblUsVerifyPupSegment(default, default); break;
            case 2087: Native.@sceSblUsVerifyPupSegmentById(default, default); break;
            case 2088: Native.@sceSblUsVerifyPupWatermark(default); break;
            case 2089: Native.@sceSblUtMgrGetRemainingValidityTime(default); break;
            case 2090: Native.@sceSblUtMgrGetUtName(default, default); break;
            case 2091: Native.@sceSblUtMgrReadUtoken(default, default); break;
            case 2092: Native.@sceSblUtMgrResetUtokenFile(); break;
            case 2093: Native.@sceSblUtMgrUpdateUtoken(default, default); break;
            case 2094: Native.@sceScreenShotDisable(); break;
            case 2095: Native.@sceScreenShotEnable(); break;
            case 2096: Native.@sceScreenShotSetOverlayImage(default, default, default); break;
            case 2097: Native.@sceScreenShotSetParam(default); break;
            case 2098: Native.@sceShaccCgCompileProgram(default, default, default); break;
            case 2099: Native.@sceShaccCgDestroyCompileOutput(default); break;
            case 2100: Native.@sceShaccCgGetVersionString(); break;
            case 2101: Native.@sceShaccCgInitializeCallbackList(default, default); break;
            case 2102: Native.@sceShaccCgInitializeCompileOptions(default); break;
            case 2103: Native.@sceShaccCgReleaseCompiler(); break;
            case 2104: Native.@sceShaccCgSetDefaultAllocator(default, default); break;
            case 2105: Native.@sceSharedFbBegin(default, default); break;
            case 2106: Native.@sceSharedFbClose(default); break;
            case 2107: Native.@sceSharedFbCreate(default, default); break;
            case 2108: Native.@sceSharedFbEnd(default); break;
            case 2109: Native.@sceSharedFbGetInfo(default, default); break;
            case 2110: Native.@sceSharedFbGetShellRenderPort(); break;
            case 2111: Native.@sceSharedFbOpen(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch33(int i)
    {
        switch (i)
        {
            case 2112: Native.@sceSharedFbUpdateProcess(); break;
            case 2113: Native.@sceSharedFbUpdateProcessBegin(default, default, default); break;
            case 2114: Native.@sceSharedFbUpdateProcessEnd(); break;
            case 2115: Native.@sceShellUtilInitEvents(default); break;
            case 2116: Native.@sceShellUtilLaunchAppRequestLaunchApp(default); break;
            case 2117: Native.@sceShellUtilLock(default); break;
            case 2118: Native.@sceShellUtilRegisterEventHandler(default, default); break;
            case 2119: Native.@sceShellUtilRequestLaunchApp(default); break;
            case 2120: Native.@sceShellUtilUnlock(default); break;
            case 2121: Native.@sceShutterSoundPlay(default); break;
            case 2122: Native.@sceSqliteConfigMallocMethods(default); break;
            case 2123: Native.@sceSslFreeSslCertName(default); break;
            case 2124: Native.@sceSslGetIssuerName(default); break;
            case 2125: Native.@sceSslGetMemoryPoolStats(default); break;
            case 2126: Native.@sceSslGetNameEntryCount(default); break;
            case 2127: Native.@sceSslGetNameEntryInfo(default, default, default, default, default, default, default); break;
            case 2128: Native.@sceSslGetNotAfter(default, default); break;
            case 2129: Native.@sceSslGetNotBefore(default, default); break;
            case 2130: Native.@sceSslGetSerialNumber(default, default, default); break;
            case 2131: Native.@sceSslGetSubjectName(default); break;
            case 2132: Native.@sceSslInit(default); break;
            case 2133: Native.@sceSslInternalGetCertificateAuthority(default, default, default, default, default, default); break;
            case 2134: Native.@sceSslTerm(); break;
            case 2135: Native.@sceSulphaNgsGetDefaultConfig(default); break;
            case 2136: Native.@sceSulphaNgsGetNeededMemory(default, default); break;
            case 2137: Native.@sceSulphaNgsInit(default, default, default); break;
            case 2138: Native.@sceSulphaNgsSetRackName(default, default); break;
            case 2139: Native.@sceSulphaNgsSetSampleName(default, default, default); break;
            case 2140: Native.@sceSulphaNgsSetSynthName(default, default); break;
            case 2141: Native.@sceSulphaNgsSetVoiceName(default, default); break;
            case 2142: Native.@sceSulphaNgsShutdown(); break;
            case 2143: Native.@sceSulphaNgsTrace(default); break;
            case 2144: Native.@sceSysmoduleIsLoaded(default); break;
            case 2145: Native.@sceSysmoduleIsLoadedInternal(default); break;
            case 2146: Native.@sceSysmoduleLoadModule(default); break;
            case 2147: Native.@sceSysmoduleLoadModuleInternal(default); break;
            case 2148: Native.@sceSysmoduleLoadModuleInternalWithArg(default, default, default, default); break;
            case 2149: Native.@sceSysmoduleUnloadModule(default); break;
            case 2150: Native.@sceSysmoduleUnloadModuleInternal(default); break;
            case 2151: Native.@sceSysmoduleUnloadModuleInternalWithArg(default, default, default, default); break;
            case 2152: Native.@sceTouchDisableTouchForce(default); break;
            case 2153: Native.@sceTouchEnableTouchForce(default); break;
            case 2154: Native.@sceTouchGetDeviceInfo(default, default); break;
            case 2155: Native.@sceTouchGetPanelInfo(default, default); break;
            case 2156: Native.@sceTouchGetSamplingState(default, default); break;
            case 2157: Native.@sceTouchPeek(default, default, default); break;
            case 2158: Native.@sceTouchRead(default, default, default); break;
            case 2159: Native.@sceTouchSetSamplingState(default, default); break;
            case 2160: Native.@sceTriggerUtilGetAutoStartStatus(default, default, default); break;
            case 2161: Native.@sceTriggerUtilGetDailyEventInfo(default, default, default, default); break;
            case 2162: Native.@sceTriggerUtilGetOneTimeEventInfo(default, default, default, default); break;
            case 2163: Native.@sceTriggerUtilGetRegisteredSystemTitleIdList(default, default); break;
            case 2164: Native.@sceTriggerUtilGetRegisteredUserTitleIdList(default, default); break;
            case 2165: Native.@sceTriggerUtilGetSystemAppInfo(default, default, default, default); break;
            case 2166: Native.@sceTriggerUtilGetUserAppInfo(default, default, default, default); break;
            case 2167: Native.@sceTriggerUtilRegisterDailyEvent(default, default, default, default, default); break;
            case 2168: Native.@sceTriggerUtilRegisterOneTimeEvent(default, default, default, default, default); break;
            case 2169: Native.@sceTriggerUtilUnregisterDailyEvent(default, default, default); break;
            case 2170: Native.@sceTriggerUtilUnregisterOneTimeEvent(default, default, default); break;
            case 2171: Native.@sceUdcdGetDeviceInfo(default); break;
            case 2172: Native.@sceUdcdGetDeviceState(default); break;
            case 2173: Native.@sceUdcdGetDrvState(default); break;
            case 2174: Native.@sceUdcdRegisterCallback(default, default); break;
            case 2175: Native.@sceUdcdUnregisterCallback(default); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch34(int i)
    {
        switch (i)
        {
            case 2176: Native.@sceUdcdWaitState(default, default); break;
            case 2177: Native.@sceUsbAudioInCloseDevice(default); break;
            case 2178: Native.@sceUsbAudioInGetDeviceIdList(default, default, default); break;
            case 2179: Native.@sceUsbAudioInGetDeviceInformation(default, default); break;
            case 2180: Native.@sceUsbAudioInGetMaxValueOfVolume(default, default); break;
            case 2181: Native.@sceUsbAudioInGetMinValueOfVolume(default, default); break;
            case 2182: Native.@sceUsbAudioInInput(default, default); break;
            case 2183: Native.@sceUsbAudioInOpenDevice(default, default, default); break;
            case 2184: Native.@sceUsbAudioInSetCurrentValueOfVolume(default, default); break;
            case 2185: Native.@sceUsbSerialClose(); break;
            case 2186: Native.@sceUsbSerialGetRecvBufferSize(); break;
            case 2187: Native.@sceUsbSerialRecv(default, default, default, default); break;
            case 2188: Native.@sceUsbSerialSend(default, default, default, default); break;
            case 2189: Native.@sceUsbSerialSetup(default); break;
            case 2190: Native.@sceUsbSerialStart(); break;
            case 2191: Native.@sceUsbSerialStatus(); break;
            case 2192: Native.@sceUsbServAccessoryActivate(); break;
            case 2193: Native.@sceUsbServAccessoryDeactivate(); break;
            case 2194: Native.@sceUsbdAttach(default, default, default, default); break;
            case 2195: Native.@sceUsbdAttachCompositeLdd(default, default); break;
            case 2196: Native.@sceUsbdClosePipe(default, default); break;
            case 2197: Native.@sceUsbdEnd(default); break;
            case 2198: Native.@sceUsbdGetDescriptor(default, default, default, default); break;
            case 2199: Native.@sceUsbdGetDescriptorSize(default, default); break;
            case 2200: Native.@sceUsbdGetDeviceAddress(default, default, default); break;
            case 2201: Native.@sceUsbdGetDeviceList(default, default, default); break;
            case 2202: Native.@sceUsbdGetDeviceSpeed(default, default, default); break;
            case 2203: Native.@sceUsbdGetIsochTransferStatus(default, default); break;
            case 2204: Native.@sceUsbdGetTransferStatus(default, default); break;
            case 2205: Native.@sceUsbdInit(default); break;
            case 2206: Native.@sceUsbdIsochTransferData(default, default, default); break;
            case 2207: Native.@sceUsbdOpenDefaultPipe(default, default); break;
            case 2208: Native.@sceUsbdOpenPipe(default, default); break;
            case 2209: Native.@sceUsbdReceiveEvent(default, default); break;
            case 2210: Native.@sceUsbdRegisterCallback(default, default); break;
            case 2211: Native.@sceUsbdRegisterCompositeLdd(default, default); break;
            case 2212: Native.@sceUsbdRegisterLdd(default, default); break;
            case 2213: Native.@sceUsbdResetDevice(default, default); break;
            case 2214: Native.@sceUsbdTransferData(default, default); break;
            case 2215: Native.@sceUsbdUnregisterCallback(default); break;
            case 2216: Native.@sceUsbdUnregisterLdd(default, default); break;
            case 2217: Native.@sceUsbstorVStorSetDeviceInfo(default, default); break;
            case 2218: Native.@sceUsbstorVStorSetImgFilePath(default); break;
            case 2219: Native.@sceUsbstorVStorStart(default); break;
            case 2220: Native.@sceUsbstorVStorStop(); break;
            case 2221: Native.@sceVideoExportFromFile(default, default, default, default, default, default, default, default); break;
            case 2222: Native.@sceVideodecInitLibrary(default, default); break;
            case 2223: Native.@sceVideodecInitLibraryInternal(default, default); break;
            case 2224: Native.@sceVideodecTermLibrary(default); break;
            case 2225: Native.@sceVoiceCheckTopology(); break;
            case 2226: Native.@sceVoiceConnectIPortToOPort(default, default); break;
            case 2227: Native.@sceVoiceCreatePort(default, default); break;
            case 2228: Native.@sceVoiceDeletePort(default); break;
            case 2229: Native.@sceVoiceDisconnectIPortFromOPort(default, default); break;
            case 2230: Native.@sceVoiceEnd(); break;
            case 2231: Native.@sceVoiceGetBitRate(default, default); break;
            case 2232: Native.@sceVoiceGetMuteFlag(default, default); break;
            case 2233: Native.@sceVoiceGetPortAttr(default, default, default); break;
            case 2234: Native.@sceVoiceGetPortInfo(default, default); break;
            case 2235: Native.@sceVoiceGetResourceInfo(default); break;
            case 2236: Native.@sceVoiceGetVolume(default, default); break;
            case 2237: Native.@sceVoiceInit(default, default); break;
            case 2238: Native.@sceVoicePausePort(default); break;
            case 2239: Native.@sceVoicePausePortAll(); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch35(int i)
    {
        switch (i)
        {
            case 2240: Native.@sceVoiceReadFromOPort(default, default, default); break;
            case 2241: Native.@sceVoiceResetPort(default); break;
            case 2242: Native.@sceVoiceResumePort(default); break;
            case 2243: Native.@sceVoiceResumePortAll(); break;
            case 2244: Native.@sceVoiceSetBitRate(default, default); break;
            case 2245: Native.@sceVoiceSetMuteFlag(default, default); break;
            case 2246: Native.@sceVoiceSetMuteFlagAll(default); break;
            case 2247: Native.@sceVoiceSetPortAttr(default, default, default); break;
            case 2248: Native.@sceVoiceSetVolume(default, default); break;
            case 2249: Native.@sceVoiceStart(default); break;
            case 2250: Native.@sceVoiceStop(); break;
            case 2251: Native.@sceVoiceUpdatePort(default, default); break;
            case 2252: Native.@sceVoiceWriteToIPort(default, default, default, default); break;
            case 2253: Native.@sce_paf_bcmp(default, default, default); break;
            case 2254: Native.@sce_paf_bcopy(default, default, default); break;
            case 2255: Native.@sce_paf_bzero(default, default); break;
            case 2256: Native.@sce_paf_free(default); break;
            case 2257: Native.@sce_paf_malloc(default); break;
            case 2258: Native.@sce_paf_memalign(default, default); break;
            case 2259: Native.@sce_paf_memchr(default, default, default); break;
            case 2260: Native.@sce_paf_memcmp(default, default, default); break;
            case 2261: Native.@sce_paf_memcpy(default, default, default); break;
            case 2262: Native.@sce_paf_memmove(default, default, default); break;
            case 2263: Native.@sce_paf_memset(default, default, default); break;
            case 2264: Native.@sce_paf_snprintf(default, default, default); break;
            case 2265: Native.@sce_paf_strcasecmp(default, default); break;
            case 2266: Native.@sce_paf_strchr(default, default); break;
            case 2267: Native.@sce_paf_strcmp(default, default); break;
            case 2268: Native.@sce_paf_strlen(default); break;
            case 2269: Native.@sce_paf_strncasecmp(default, default, default); break;
            case 2270: Native.@sce_paf_strncmp(default, default, default); break;
            case 2271: Native.@sce_paf_strncpy(default, default, default); break;
            case 2272: Native.@sce_paf_strrchr(default, default); break;
            case 2273: Native.@sce_paf_strtod(default, default); break;
            case 2274: Native.@sce_paf_vsnprintf(default, default, default, default); break;
            case 2275: Native.@strncat(default, default, default); break;
            case 2276: Native.@strncpy_s(default, default, default, default); break;
            case 2277: Native.@vshIdStorageIsDirty(); break;
            case 2278: Native.@vshIdStorageIsFormatted(); break;
            case 2279: Native.@vshIdStorageIsReadOnly(); break;
            case 2280: Native.@vshIdStorageReadLeaf(default, default); break;
            case 2281: Native.@vshIdStorageWriteLeaf(default, default); break;
            case 2282: Native.@vshIoCreateMountEvent(default, default); break;
            case 2283: Native.@vshIoUmount(default, default, default, default); break;
            case 2284: Native.@vshKernelSendSysEvent(default); break;
            case 2285: Native.@vshMemoryCardGetCardInsertState(); break;
            case 2286: Native.@vshMsifGetMsInfo(default); break;
            case 2287: Native.@vshRemovableMemoryGetCardInsertState(); break;
            case 2288: Native.@vshSblAimgrIsCEX(); break;
            case 2289: Native.@vshSblAimgrIsDEX(); break;
            case 2290: Native.@vshSblAimgrIsDolce(); break;
            case 2291: Native.@vshSblAimgrIsGenuineDolce(); break;
            case 2292: Native.@vshSblAimgrIsGenuineVITA(); break;
            case 2293: Native.@vshSblAimgrIsTest(); break;
            case 2294: Native.@vshSblAimgrIsTool(); break;
            case 2295: Native.@vshSblAimgrIsVITA(); break;
            case 2296: Native.@vshSblSsIsDevelopmentMode(); break;
            case 2297: Native.@vshSblUtMgrHasComTestFlag(); break;
            case 2298: Native.@vshSblUtMgrHasNpTestFlag(); break;
            case 2299: Native.@vshSblUtMgrHasStoreFlag(); break;
            case 2300: Native.@vshSysconHasWWAN(); break;
            case 2301: Native.@vshSysconIduModeClear(); break;
            case 2302: Native.@vshSysconIduModeSet(); break;
            case 2303: Native.@vshSysconIsDownLoaderMode(); break;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Batch36(int i)
    {
        switch (i)
        {
            case 2304: Native.@vshSysconIsIduMode(); break;
            case 2305: Native.@vshSysconIsMCEmuCapable(); break;
            case 2306: Native.@vshSysconIsShowMode(); break;
            case 2307: Native.@vshSysconShowModeClear(); break;
            case 2308: Native.@vshSysconShowModeSet(); break;
            case 2309: _ = Native.@scePafGraphicsCurrentWave; break;
        }
    }
}
