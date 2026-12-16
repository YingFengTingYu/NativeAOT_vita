using Vita;
using static Vita.Native;

static unsafe class Program
{
    static int Main()
    {
        if (SCE_AUDIODEC_ROUND_UP(257) != 512 || !SCE_S_ISDIR((uint)SceIoAccessMode.SCE_S_IFDIR)) return 10;
        fixed (byte* path = "app0:sce_sys/param.sfo\0"u8)
        {
            int fd = sceIoOpen(path, (int)SceIoMode.SCE_O_RDONLY, 0);
            if (fd < 0) return 11;
            uint word;
            int n = sceIoRead(fd, &word, sizeof(uint));
            if (sceIoClose(fd) < 0 || n != 4 || word != 0x46535000) return 12;
        }

        SceCtrlData pad;
        if (sceCtrlPeekBufferPositive(0, &pad, 1) < 0) return 20;
        const uint front = (uint)SceTouchPortType.SCE_TOUCH_PORT_FRONT;
        SceTouchPanelInfo panel;
        if (sceTouchGetPanelInfo(front, &panel) < 0 || panel.maxAaX <= panel.minAaX) return 21;
        if (sceTouchSetSamplingState(front, SceTouchSamplingState.SCE_TOUCH_SAMPLING_STATE_START) < 0) return 22;
        SceTouchData input;
        int samples = sceTouchPeek(front, &input, 1);
        if (sceTouchSetSamplingState(front, SceTouchSamplingState.SCE_TOUCH_SAMPLING_STATE_STOP) < 0 || samples < 0) return 23;

        const int frames = 1024;
        int port = sceAudioOutOpenPort(SceAudioOutPortType.SCE_AUDIO_OUT_PORT_TYPE_MAIN, frames, 48000,
            SceAudioOutMode.SCE_AUDIO_OUT_MODE_STEREO);
        if (port < 0) return 30;
        short[] silence = new short[2 * frames];
        fixed (short* data = silence)
        {
            int result = sceAudioOutOutput(port, data);
            if (result < 0 || sceAudioOutOutput(port, null) < 0) return 31;
        }
        if (sceAudioOutReleasePort(port) < 0) return 32;

        SceGxmInitializeParams init = default;
        init.parameterBufferSize = SCE_GXM_DEFAULT_PARAMETER_BUFFER_SIZE;
        if (sceGxmInitialize(&init) < 0) return 40;
        SceGxmSyncObject* sync;
        if (sceGxmSyncObjectCreate(&sync) < 0 || sync == null) return 41;
        if (sceGxmSyncObjectDestroy(sync) < 0) return 42;
        if (sceGxmTerminate() < 0) return 43;
        return 0;
    }
}
