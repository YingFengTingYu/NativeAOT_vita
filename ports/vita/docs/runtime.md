# 完整运行时进度

实验在 `ports/vita` 下运行，使用已执行 setup 的仓库和系统 .NET 11.0.101。默认发布使用完整库。以下各阶段按时间记录，早期失败的后续处置在文末。构建中间产物在 artifacts/runtime 下。

## 上游 CoreLib 与堆测试

```powershell
./eng/full-corelib.ps1
```

固定源码中的 System.Private.CoreLib 使用 ARM32 Unix 源文件构建。MSBuild 的 TargetOS=linux 仅用于选择托管源码，不能据此把其中的 Unix 系统调用视为已支持。没有链接 Linux ARM runtime pack。VitaSDK 的预处理器从上游 AsmOffsets.h 生成同一组 C# 和汇编常量。初次缺失 AsmOffsets.cs 会报 CS2001。

2026-12-16 构建成功。测试使用真实的 List<byte[]>，分配 128 个 8 KiB 数组，保留 16 个并调用 GC.Collect，预期保留数据之和为 960。首次 ILC 生成 Heap.o 后发现 274 对 MOVW/MOVT PREL 和 171 个未解析导入。当时还没有可运行的完整 CoreLib 测试。

ARMEmitter 生成的辅助代码也需要 Vita 的绝对地址 MOVW/MOVT。重建 ILC 后运行 ./eng/full-corelib.ps1 -SkipBuild，Heap.o 通过 Assert-VitaObject，PREL MOVW/MOVT 为 0，仍有 171 个导入。该检查包括 CPU 属性及硬件整数除法指令。

## 使用 VitaSDK 比较上游 GC

```powershell
./eng/native-runtime.ps1 -Background -CompareServer
```

2026-12-16 在 VitaSDK GCC 15.2.0 下验证了 AsmOffsetsVerify.cpp 的真实静态断言，编出 9 个 ARM32 汇编对象。NativeAOT 使用 DispatchResolve.S 实现 RhpInterfaceDispatch，未启用 CoreCLR 专用的 FEATURE_CACHED_INTERFACE_DISPATCH。VitaSDK 缺少 ucontext_t，thread.h 只前置声明异步中断上下文，线程挂起和栈扫描仍待适配。

按上游 Runtime/CMakeLists.txt 的 21 个 GC 源文件顺序编译为单一翻译单元。开启上游默认后台 GC 支持时，arm-vita-eabi-size 的结果如下，单位为字节。

|对象|text|data|bss|
|---|---:|---:|---:|
|Workstation|137472|482|10656|
|Server 额外单元|167031|547|4997|

Runtime/Full/CMakeLists.txt 的 ServerGC 库同时包含两个单元。以上为链接裁剪前的目标文件，无法据此推算峰值内存或暂停时间。ARM32 未启用 USE_REGIONS。先验证单堆、阻塞式 GC，减少多堆的常驻资源和后台线程同步。仍需实现系统内存、线程、托管根扫描等接口，见 artifacts/runtime/wks-imports.txt。

默认 ./eng/native-runtime.ps1 使用 VITA_BLOCKING_GC，在编译期关闭 BACKGROUND_GC 和软件写监视。实测 text 101932、data 461、bss 4236 字节，未引用 GCToEEInterface::CreateThread。可用 ./eng/native-runtime.ps1 -Background -CompareServer 重现上表。关闭后台 GC 不等于支持线程挂起，也无法避免整堆回收时的停顿。非移动保守回收器会有误保留和碎片问题，当前优先复用上游对对象布局、分代、压缩及句柄的支持。

## 公共运行时与未解析符号

```powershell
./eng/full-corelib.ps1
./eng/native-runtime.ps1
./eng/common-runtime.ps1
./eng/runtime-link.ps1
```

2026-12-16 编译了 45 个公共 C++ 文件和 xoshiro128pp.c。版本来自 eng/Versions.props，当前为 11.0.2。Vita 的 NATIVE_CONTEXT 为 ARM32 整数寄存器提供可写槽位，用于栈遍历器。尚未捕获内核上下文，尚未实现异步挂起和崩溃转储。startup.cpp 有上游 __security_cookie extern 初始化警告。common.o 经 Assert-VitaObject 检查，text 55561 字节。

首次 ld -r 合并 Heap.o、common.o、阻塞式 wks.o 和 9 个汇编对象后保留 200 个未解析符号，其中 63 个是 SystemNative_*。该数字包含运行时自身引入的依赖和标准库，不能和单独 Heap.o 的 171 个导入相减。查看 artifacts/runtime/linked-imports.txt。ld -r 仅用于诊断，不能运行。

## GC 内存接口

```powershell
./tests/memory.ps1
./eng/runtime-link.ps1
```

2026-12-16 通过 7 组 Cortex-A9 Unicorn 测试。测试执行 memory.elf 中的 GCToOSInterface 代码，注入 4 个内核接口，验证零初始化、非整页请求、64 KiB 对齐、重复提交、范围保护、释放失败重试、释放后拒绝访问、错误回滚以及内存压力计算。加入 gc-memory.o 后，首次部分链接保留 190 个符号。链接器提示运行时使用 32 位枚举而 VitaSDK 启动对象使用短枚举，测试仅跨越整数和指针 ABI，仍需审查后续跨模块接口。

使用普通用户内存，不使用 CDRAM。依据启动时 sceKernelGetFreeMemorySize 的 size_user 估算初始可用预算。每次预留都会占用整块物理内存，部分 decommit 和 reset 会清零，只有整块 release 才归还给内核。最多跟踪 256 块。当前不支持大页、NUMA 或系统写监视。内核对对齐选项的支持和实际分配上限尚未在 Vita3K 或真机验证。

## Vita GC 基础设施

./eng/pal.ps1 交叉编译计时、递归互斥锁、事件标志、普通内存和上游静态 GC 选择器。./eng/runtime-link.ps1 在 2026-12-16 记录到 169 个未解析符号。PalHijack 会终止进程，仅限单个托管线程。当前内存屏障只适用于这一约束，不支持多线程 GC 或异步中断。内核事件使用单个标志位，手动复位通过带清除的轮询实现。真实调度与竞争尚未测试。

## 实际执行上游收集器

```powershell
./tests/collector.ps1
# 仅在已有相同版本的默认阻塞式对象时复用
./tests/collector.ps1 -ReuseRuntime
```

2026-12-16 使用 gc.elf 运行上游 Workstation GC。原生测试宿主执行静态构造器，初始化 RuntimeInstance、真正的空闲对象类型、堆和句柄表，注册主线程。分配一个 32 字节的无引用对象，用强、弱句柄共同引用它。强制第 2 代阻塞压缩回收，检查内容和句柄一致性。销毁强句柄后再次回收，检查弱句柄已清空并核实回收次数。通过。128 MiB 模拟普通内存预算下，默认初始分配为 50331648、102400 和 65536 字节。

测试执行 ARM 指令，建模内核调用、启动后的 newlib TLS、sbrk、空环境和系统复制函数。跳过 .init_array 曾导致 GC 自旋锁未初始化，现逐个执行 ELF 构造器。GC 进程只允许单个托管线程。测试入口隔离了终结器线程，所有托管异常入口均中止测试。未覆盖终结器、托管栈根、C# 分配、Vita 装载器和真实调度。完整运行时的 InitializeGC 路径仍会要求初始化终结器。

## C# 堆示例

在系统 PowerShell 7 执行 setup 后可选运行 ./eng/gc-runtime.ps1 预编译阻塞式运行时。首次带 VitaEnableGC 的 publish 找不到静态库时也会自动构建。改过运行时源码后需手动重建。-Background 对照组的目标文件单独存放，不能替代默认静态库。

```powershell
./eng/corelib.ps1
./eng/gc-runtime.ps1
. ./activate.ps1
dotnet publish ./samples/Heap -c Release -o ./artifacts/publish
```

2026-12-16 生成 Heap.vpk，标题 ID 为 NAOT00002。原型使用 Vita.CoreLib、上游 NativeAOT 的 ARM32 分配器、真实 P/Invoke 转换、保守栈根枚举和阻塞式分代 GC。用 ILC --runtimeopt GCSegmentSize=400000 以十六进制配置 4 MiB 分段。启动时必须调用 GCConfig::Initialize 读取设置，否则会按默认大小预留。分离汇编归档成员，避免 ld -r 合并 .text 后拉入未使用的接口分派代码。

VitaEnableGC 当前是实验选项。仅测试单线程、局部变量持有的对象图和数组，禁止依赖托管静态根、终结器或异常恢复。分配失败、数组越界和托管异常会终止进程。此路径不含上游完整 System.Private.CoreLib。

## 已打包堆测试

```powershell
./tests/heap.ps1
./tests/smoke.ps1
```

2026-12-16 第一版单数组根测试模拟 Cortex-A9，分别以原始地址和独立重定位后的代码段、数据段运行 Heap.vpk 内的 eboot.bin。ELF 仅提供符号地址。执行 C++ 静态初始化、上游 NativeAOT 转换帧和分配器，从主函数进入 C#，检测到 2049 次 RhpNewArrayFast、9 次 RhCollect、205 次保守栈扫描。数组累计有效载荷 16785408 字节，保留校验字节 123。普通内存申请 12582912、28672、65536 字节，屏幕另用 2 MiB CDRAM。模拟的显示调用检查实际缓冲区中的 GC OK 字形和 START 退出。原有 Hello、模板、21 个导入、5 个结构布局、软件除法与无效 Title ID 检查通过。

保守扫描可能暂时保留看起来像地址的整数，不能用扫描次数推断 GC 次数。后台 GC 与 Server 尚未运行基准。暂选单堆阻塞式收集，下一步需要对照真实系统时延、内存压力与帧预算。没有 Vita3K 或真机测试结论。

### 当前样例的回归预期

后续将 Heap 扩为 16 个节点的环，循环替换每个节点的数组。仍用 ./tests/heap.ps1 发布和执行。ARM 模型检查 RhpNewFast 和 RhpNewArrayFast 的调用总数大于 RhpGcAlloc 的慢路径调用数，确保覆盖快速分配。对 RhCollect 的实际寄存器参数计数，C# 侧还用 GC.CollectionCount 核实分代统计。校验数组的两个相隔较远的元素与长度，每 128 次分配后检查整个环。

2026-12-16 已观察到 16 次对象分配、2048 次数组分配、2079 次 RhpAssignRef、2049 次分配慢路径、8 次显式第 0 代回收和 9 次显式第 2 代回收，共 34 次保守栈扫描。普通内存共申请 12677120 字节，数组累计载荷 16777216 字节。保持强弱句柄的独立原生回收测试，以便区分对象存活与真正回收。

## 完整库早期阻塞

2026-12-16 在 4a0771294b6 上重新执行 ./eng/full-corelib.ps1 -SkipBuild 和 ./eng/runtime-link.ps1。完整 System.Private.CoreLib 的 Heap.o 为 4445569 字节，指令和对象检查通过。加入 SignalSafeThreadMap 和线程注册后，ld -r 保留 164 个未解析符号，其中 63 个为 SystemNative_*。这是链接标准库和裁剪前的原始数量。完整库路径仍需接入 Runtime.Base 的 RhNewArray、RhNewObject、RhThrowEx 等导出、终结器启动及平台异常处理，逐项替换实际依赖的 Unix 系统调用。不得将精简宿主的异常终止入口当作完整库的实现。tests/full/Heap.cs 的 List<byte[]> 运行结果仍未验证。

## 恢复 CoreLib 导出和初始化

2026-12-16 对照上游 Microsoft.NETCore.Native.targets，补入 --generateunmanagedentrypoints:System.Private.CoreLib,HIDDEN、--initassembly:System.Private.CoreLib 和 --noinlinetls。禁用当前平台没有提供的 EventSource 和调试功能，按体积优化。运行 ./eng/full-corelib.ps1 -SkipBuild 和 ./eng/runtime-link.ps1，检查 InitializeModules、RhNewArray、RhThrowEx、ProcessFinalizers、RhpResolveInterfaceMethod 均由 Heap.o 定义。部分链接剩 99 个符号。另用上游 Bootstrap/main.cpp 作真正的 ELF 入口并开启 --gc-sections 后还需 39 个入口，其中 26 个 SystemNative_*。仍未运行完整类库。

### ARM EHABI

./eng/unwind.ps1 使用固定源码内的 LLVM libunwind bare-metal ARM EHABI 模式、上游 UnixNativeCodeManager 和 UnwindHelpers。VitaSDK 的 libgcc 和 LLVM 同时提供 _Unwind_Resume 等符号。先对自带 LLVM 和使用它的代码管理模块做部分链接，再按上游 Full/CMakeLists.txt 的做法，仅将 LLVM 对象提供的符号改为局部可见。重复定义已消除，RhRegisterOSModule 已解析。展开行为还需实际 throw/catch 验证。

### 首批 System.Native 依赖

运行 ./eng/system-native.ps1。2026-12-16 从 System.Private.CoreLib 的 List<byte[]> 样例提取到的 26 个 SystemNative_* 符号已全部由 Vita 实现提供，最终链接尚缺 10 个运行时入口。时钟按 Unix Stopwatch 的纳秒约定转换。只接受匿名私有可读写映射，文件映射与不可提供的保护模式返回 ENOTSUP。低级监视器使用内核互斥量和条件变量，地址等待使用逐等待者信号量。符号覆盖不代表所有等待路径均已在竞争条件下验证。

### ELF 与 SELF 修正

VitaSDK 转换完整库时拒绝 R_ARM_THM_JUMP19，最小复现是 GcProbe.S 对同段 RhpGcPollRare 的条件跳转。只在 Vita 下使用本地标签，保留真实轮询路径。随后发现 2 个从代码段跳到数据段的 R_ARM_THM_JUMP24。ILC 默认给所有未定义 ARM 符号生成动态链接跳板，将 RhpTrapThreads 与 __security_cookie 误当成函数。Vita 全静态链接现在使用真实外部符号。重建 ILC 后跨段跳转归零，FullHeap 重定位验证已通过。

### 完整类库首次执行

2026-12-16 用 ./tests/full.ps1 构建完整 System.Private.CoreLib、运行时归档和 FullHeap.vpk。已有同版本产物时可用 ./tests/full.ps1 -ReuseRuntime。上游 Bootstrap/main.cpp 负责 RhInitialize、代码注册和 InitializeModules。Vita 的内核线程启动终结器，独立的 emutls 槽位隔离主线程与终结器。这个阶段只允许这两个常驻线程。后续的[多线程适配](threading.md)已支持用户线程和线程池。尚未支持异步硬件异常转发或进程转储。

重新用归档链接后，Unicorn 分别按原始及分离的代码段与数据段地址执行包内 SELF。两次都观察到 RhInitialize、InitializeModules、Heap.Main、132 次数组辅助调用和显式 GC.Collect，128 个数组中保留的 16 个元素之和为 960，程序正常返回。模型在内核调用处切换线程，尚未验证真实并发调度和终结器回调。并非 Vita3K 运行结论。

### 默认发布完整库

2026-12-16 在工具链已构建的源码树中运行 ./eng/sdk-libs.ps1 和 . ./activate.ps1，再执行 dotnet publish ./samples/Hello -c Release -o ./artifacts/publish。完整库走共享的 eng/full-ilc.ps1，Vita.dll 直接引用源码 System.Private.CoreLib。设置 $env:PYTHONPATH="$pwd/.tools/python" 后运行 python tests/collector.py samples/Hello/obj/Release/net11.0-vita/vita/Hello.elf artifacts/publish/Hello.vpk --full --hello --rebase，检查重定位、托管入口、首字母 H 的像素、VBlank 与 START 后返回 0，均已通过。Bootstrap 回归用 -p:VitaRuntime=Bootstrap。链接器仍会提示运行时内部的 32 位枚举与 VitaSDK 的短枚举混用，跨边界结构和参数需独立验证。

### 超限分配和异常初始化

2026-12-16 重新执行 eng/setup.ps1 时发现 eng/full-ilc.ps1 在目录只有一个引用时把字符串逐字符传给了 ILC，报 No files matching -。现强制引用集合为数组，复测 ./eng/full-corelib.ps1 -SkipBuild 以及 ./tests/full.ps1 -ReuseRuntime 均已通过。

在原本 16 MiB 上限的 HeapLimit 样例增加 new byte[17 * 1024 * 1024]，原版本会进入 RhExceptionHandling_FailedAllocation、GetClasslibException 和 RhpFallbackFailFast。Vita3K 记录的 _kill_r 中 udf 是终止结果。对照 System/RuntimeExceptionHelpers.cs 的 SafeToPerformRichExceptionSupport 和 Microsoft.NETCore.Native.targets，发现只初始化 CoreLib 会使反射执行环境为空，GetRuntimeException 因此返回 null。显式 throw 测试无法发现这条差异。

现在构建上游 System.Private.Reflection.Execution 项目及其传递引用 System.Private.TypeLoader、System.Private.CoreLib。ILC 使用默认的裁剪元数据策略，按 CoreLib、TypeLoader、Reflection.Execution 的顺序执行自动初始化。未启用堆栈跟踪。用 dotnet run --project samples/HeapLimit -c Release -p:VitaVerify=exit 复测，Vita3K 报告 managed-exit 0。样例必须捕获实际的 OutOfMemoryException，再显式回收、分配 4 KiB 数组并读回原有对象的标记，才会返回成功。此测试不覆盖系统内存完全耗尽。
