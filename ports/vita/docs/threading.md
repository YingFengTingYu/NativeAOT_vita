# Vita 托管多线程

从 707c368d1fd 开始。参考同一起点的 libnx d34f1d9b41a 的线程入口、退出回收、线程池负载统计及循环检查点。所有构建命令从 ports/vita 的系统 PowerShell 运行，应用命令先点载 . ./activate.ps1。

## 最小复现和带超时的等待

2026-12-16 移除 eng/full-ilc.ps1 的 System.Threading.Thread.IsThreadStartSupported=false，使用 samples/Threads 分别创建 Thread、调用 ThreadPool.QueueUserWorkItem 和 Task.Run。dotnet publish samples/Threads -c Release 的第一轮链接失败，缺失 SystemNative_CreateThread、SystemNative_GetCpuUtilization 和 SystemNative_LowLevelFutex_WaitOnAddressTimeout。仅解除裁剪无法获得线程支持。

第一步 ./eng/system-native.ps1 编译通过。等待者使用独立内核信号量，超时与唤醒在同一锁下争用移除权，避免超时后队列保留栈指针。长超时拆成能容纳在 32 位微秒参数里的片段。尚需在模拟器上验证。

## ARM32 跨平台 JIT

2026-12-16 ./eng/build-jit.ps1 使用 Visual Studio 2026 x64 C++、CMake、Ninja 和系统 .NET SDK 编译 clrjit_universal_arm_x64.dll。先用 runtime-prereqs.proj 的 GenerateRuntimeVersionFile 目标生成 _version.h。不要与另一个同目录的 Ninja 构建重叠，已有并发构建会使预编译头被占用。

完整库的 ILC 显式加载上面构建的 DLL 并传入 --codegenopt:VitaLoopGcPolls=1。仅在 ARM32 NativeAOT 的这个选项下，深度优先遍历寻找回边并标记检查点，包含不可约循环。若基本块有普通非托管调用，沿用 JIT 既有的转换检查。与 libnx 的做法相同，但构建 ARM32 目标。arm-vita-eabi-nm -u samples/Threads/obj/Release/net11.0-vita/vita/Threads.o 确认引用 RhpGcPoll 和 RhpTrapThreads。这个阶段仍缺原生线程相关导入，动态验证见后续记录。

## 线程入口及第一次实际执行

2026-12-16 由 ./eng/pal.ps1、./eng/system-native.ps1、./eng/full-runtime.ps1 -ReuseRuntime 重建。SystemNative_CreateThread 通过 sceKernelCreateThread 和 sceKernelStartThread 进入上游 RhThreadEntryPoint。所有受支持线程各自持有 GCC emutls 数据。退出先调用 RuntimeThreadShutdown，移出 ThreadStore 后释放 emutls 数据并 sceKernelExitDeleteThread。线程池利用率按已登记线程 runClocks 的增量估算，累计退出线程计数。模拟器把 _sceKernelGetThreadInfo 标为 STUB，只验证其返回的可用栈信息，CPU 采样精度仍需真机确认。

执行 dotnet run --project samples/Threads -c Release -p:VitaVerify=exit。Vita3K 4661-1cc3d4b1a 上 NAOT00010 报告 managed-entry、managed-exit 0 和 The app exited with code 0。第一轮使用独立 Thread 及 Join、ThreadStatic、一个 ThreadPool.QueueUserWorkItem 和一个 Task.Run，依次得到 27、28、29。尚需覆盖并发 GC 和回调重叠。
