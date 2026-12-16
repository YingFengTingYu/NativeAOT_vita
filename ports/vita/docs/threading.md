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

## 运行中的线程与 GC

2026-12-16 执行 ./eng/full-runtime.ps1 后点载环境，运行 dotnet run --project samples/ConcurrentGC -c Release -p:VitaVerify=exit。NAOT00011 工作线程在不分配、不主动让出、不调用其他函数的循环内递增计数，只有该线程持有一个有标记的数组。主线程发起 12 次 GC.Collect，每次检查循环是否继续推进，最后核对回收次数、数组内容及 Join。Vita3K 4661-1cc3d4b1a 显示 ConcurrentGC 12 collections completed，managed-exit 0，进程退出 0。

Vita 用户态没有任意暂停线程并改写寄存器的公共接口。保留 ARM 运行时布局，挂起时等托管回边和模式切换检查点。挂起方读取转换帧使用 acquire，ARM 模式切换在公布寄存器、清除帧后检查挂起标志和恢复执行时建立内存顺序。此处测试的是多线程下的阻塞式回收，后台 GC 仍关闭。

## 线程池和异步操作

2026-12-16 把测试扩至异步续体后首次链接缺 SystemNative_GetSystemTimeAsTicks。按 pal_datetime.c 的 Unix 纪元 100 纳秒语义接入 gettimeofday，minipal 的 FILETIME 单独加纪元偏移。运行 ./eng/system-native.ps1 和 ./eng/full-runtime.ps1 -ReuseRuntime，点载环境后再次执行 dotnet run --project samples/Threads -c Release -p:VitaVerify=exit。

22:43:42 的 Vita3K 日志记录 main=1073741829、worker=1073741879、queue=1073741885、task=1073741897。ThreadPool.QueueUserWorkItem 和 Task.Run 都先到达各自的门闩，主线程检查两个不同的内核线程 ID 和 IsThreadPoolThread 后做 GC，再同时放行，因此不能靠主线程等待时内联执行通过。还验证 ThreadStatic、AsyncLocal、Task.Delay、await、返回值和异常还原，managed-exit 0，进程退出 0。该版本模拟器提示 sceKernelGetCpuId 未实现，测试按线程 ID 判断，不推断核分布。

## 重建开发环境

在未激活 Vita 私有 CLI 的 PowerShell 7.3+ 中执行 ./eng/setup.ps1。交叉 JIT 通过子 PowerShell 调用 Visual Studio 开发环境，避免把 MSVC 的环境变量带到 VitaSDK 编译。2026-12-16 22:45 至 22:48 已完整执行，ILC、ARM32 交叉 JIT、CoreLib、Vita 本机运行时、引导归档、私有 CLI 和工作负载构建成功。./tests/sdk-link.ps1 经 96 个库链接 2,310 个入口，python bindings/generate.py --check 通过。
