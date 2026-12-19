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

## 线程生命周期和竞争

执行 dotnet run --project samples/ThreadStress -c Release -p:VitaVerify=exit。2026-12-16 22:45:06 第一版在 Vita3K 通过。完整重建后 22:49:14 的 NAOT00012 也返回 0，且现在要求线程退出时内核精确返回 SCE_KERNEL_ERROR_UNKNOWN_THREAD_ID。这个主动查询已删除线程的测试会在模拟器日志产生预期的 0x80028021。

- 主线程先验证 Monitor.Wait 超时，启动 3 个工作线程并在锁内等待它们到齐。确认 Join 会超时，PulseAll 后每个工作线程分配 8 轮数组并请求回收。合计检查 3,072 个对象的字节、锁内计数、线程本地值和 24 次 GC 请求。竞争的 GC 请求可合并。
- 顺序创建并 Join 64 个短命线程。每个线程在存活时必须成功查询自己的 UID，退出后由主线程确认内核已释放它。每一轮 ThreadStatic 都从零开始。每 8 轮显式回收一次。
- 8 批各 32 个任务，通过 Task.WhenAll 等待，Interlocked 求和得到 4,224。初测日志显示 pool=3、processors=3，线程池大小可变。

## 定时取消和等待对象

2026-12-16 22:49:40 在重新构建的源码 SDK 执行 dotnet run --project samples/Threads -c Release -p:VitaVerify=exit。CancelAfter 取消无限期 Task.Delay，并核对异常令牌。检查 WaitAny 超时、Thread.Sleep 后的自动重置、注册到线程池的一次性等待和 WaitAll。客体输出 Cancellation, WaitAny, WaitAll and registered wait OK，随后 managed-exit 0，进程退出 0。

## 自动复验和范围

在源码的 ports/vita 目录执行 ./tests/threading.ps1 -Repeat 2，或指定 -Vita3KPath 指向独立的便携 Vita3K.exe。2026-12-16 22:49 至 22:51 两轮三个样例均通过。每个应用都重新发布到 verify 目录，验证器核对本轮随机标记、安装的 eboot.bin 哈希、托管返回码以及各自的客体输出。之前的初版 VPK 也分别重复冷启动 4 次，12 次均观察到进程退出 0。用 arm-vita-eabi-nm 和 arm-vita-eabi-objdump -d 核对 ConcurrentGC.elf 中 ConcurrentGC_Program__BusyLoop 的回边读取 RhpTrapThreads，非零时跳转调用 RhpGcPoll。

./tests/vita3k.ps1 和带模拟器的 ./tests/bundle.ps1 均包含上述三个样例。源码回归还通过了 ./tests/full.ps1 -ReuseRuntime、./tests/memory.ps1、./tests/collector.ps1 -ReuseRuntime、./tests/smoke.ps1、./tests/heap.ps1 和 ./tests/sdk-imports.ps1。

上述测试覆盖默认完整 CoreLib、单堆阻塞式回收以及主线程和运行时创建的线程。默认工作线程栈 512 KiB，最小 64 KiB，按 4 KiB 对齐，终结器栈 256 KiB。内核线程名在创建时确定，运行中重命名不受支持。未实现硬件异常转发和任意位置抢占挂起。模拟器无法给出可靠的物理核利用率或真实硬件时序。尚未实机验证。

## 从原生用户线程回调托管代码

从 11.0.1-dev.3 起，Full 运行时提供 `Vita.NativeThread.EnableCallbacks()`。在创建原生工作线程前由主线程调用。返回 0 表示启用成功，可重复调用。负值为 VitaSDK 登记错误，此时不要从原生线程进入托管代码。默认不开启。登记在整个进程中保留，退出回调不会被提前移除。

[完整 C# 示例](../samples/NativeThreads/Program.cs)通过 `Native.sceKernelCreateThread` 传入 `[UnmanagedCallersOnly]` 函数指针或 `Marshal.GetFunctionPointerForDelegate` 的返回值。启动参数由内核复制，指向的内存仍须由调用方管理。委托要用 `GC.KeepAlive` 保活至最后一次使用。回调自行处理异常并正常返回，调用方负责等待和删除内核线程。

仅限能阻塞、栈足够且由内核在原线程派发 EXIT 事件的普通用户线程。样例使用 512 KiB。不要对有托管栈帧的线程调用直接退出或强制终止接口，不要从线程事件处理器、无退出通知的系统线程、实时音频或 GXM 显示队列回调进入托管代码。未经启用就直接进入可能终止进程。真机上的事件分发、栈余量和调度仍需验证。

VitaSDK 的 `psp2/kernel/threadmgr/thread.h` 规定进程级事件的目标为 `0x10027`。仅在登记 EXIT 成功后，外部线程首次访问 GCC emutls 才创建独立状态。ARM 委托跳板可能比反向 P/Invoke 更早访问 TLS。首次进入托管时由 NativeAOT 将线程加入 ThreadStore。退出通知先调用 `RuntimeThreadShutdown`，在 TLS 有效时完成托管退出通知、释放分配上下文并移出 ThreadStore，再移除内核 UID 记录并释放 TLS。未进入托管的 emutls 用户只需释放槽。主线程和 CLR 自建线程仍沿用原生命周期。

### 开发者复验

在源码树的 `ports/vita` 使用独立便携版 Vita3K。原生探针只需 VitaSDK，不链接 CLR。

```powershell
./tests/native-thread.ps1
./.tools/vita3k/Vita3K.exe --frontend sdl -z -l 1 ./artifacts/native-thread/Thread.vpk
. ./activate.ps1
dotnet run --project samples/NativeThreads -c Release -p:VitaVerify=exit
./tests/threading.ps1 -Repeat 2
```

2026-12-19 在 Vita3K 4696-e2d52ccf8 上，原生探针记录 `start=1 exit=1 ran=1 wait=0 status=73 delete=0`。事件处理器在目标线程执行并可短暂等待。模拟器把 `_sceKernelGetThreadInfo` 标为 STUB，探针只验证所用栈地址位于返回区间内。

NAOT00039 的静态入口与捕获变量的委托同时在两个内核线程执行，主线程发起 4 次回收。共验证 34 次正常退出，其中 16 次重启同一 UID，逐次检查新建的托管线程、ThreadStatic 初值、内核返回值、Join 和 IsAlive。另经 `sceKernelNotifyCallback` 和 `sceKernelCheckCallback` 完成 102 次嵌套回调，托管工作线程同时请求回收。末尾通过弱引用检查所有线程本地数组可回收。托管返回码和进程退出码均为 0。

## 后台分配与进程退出

从 ports/vita 执行 `dotnet run --project tests/BackgroundExit -c Release "-p:VitaPortRoot=$pwd" -p:VitaVerify=exit "-p:Vita3KPath=$exe"`。程序创建一个持续分配的后台线程，确认已经分配 1024 次后从 Main 返回，不接入游戏、GXM 或音频。

系统包 11.0.1-dev.1 在 Flipside 双人赛正常返回 5 ms 后报 invalid_access，ELF 地址 0x8100d06a 对应 GcAllocInternal 取得仿真 TLS 后的写操作。最小程序在 managed-exit 0 后 2 ms 复现，PC 0x81004984 对应 ThreadStore::SuspendAllThreads。两次 Vita3K 最后均打印退出码 0。原验证器只检查托管退出标记，会误判。现按本次随机标记限定日志范围，检查严重错误，退出测试等到模拟器报告进程退出。下一步修复 newlib 释放顺序。

### 让内核回收仍被后台线程使用的 newlib 堆

Full 的 TLS 实现在 Runtime/vita/Threads.cpp，用 malloc 和 memalign 保存每个线程的槽。VitaSDK 的 exit 调用 __call_exitprocs、清理标准 I/O，随后 _exit 先调用 _free_vita_newlib 再调用 sceKernelExitProcess。释放到进程真正停止之间仍可调度 GC、线程池和后台线程。只在 Full 的最终链接使用 `--wrap=_exit`。保留 exit、退出回调、stdio 清理与传入的退出码，最后直接请求内核终止进程，内存随进程释放。无需修改应用或重编 ILC、vita-full.a。其他运行时配置保持原样。

2026-12-17 用上节最小程序分别保存两次生成的 VPK，使用独立的 Vita3K 便携版以 `Vita3K.exe --frontend sdl -z -l 1 <VPK>` 各重装启动 10 次。逐次检查 eboot 哈希、分配标记、managed-exit、进程退出与严重日志。旧包 10/10 出现 invalid_access，修复后 0/10。用 `arm-vita-eabi-objdump -d --disassemble=exit BackgroundExit.elf` 核对最后一次调用变为 __wrap__exit。执行 `./tests/threading.ps1` 两轮均通过，包括 BackgroundExit、ThreadPool 与 Task.Run、12 轮 GC、64 个短线程、256 个任务（和 4224）。未在实机测过。GitHub 已发布的 11.0.1-dev.1 尚不包含此修复，源码构建时用 `VitaPortRoot` 选择当前 ports/vita。
