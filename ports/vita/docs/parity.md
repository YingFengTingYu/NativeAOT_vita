# Vita 移植验收清单

基准为 [NativeAOT_libnx d34f1d9b41a](https://github.com/YingFengTingYu/NativeAOT_libnx/tree/d34f1d9b41a49b7f1bd3a0450d3fe9b614ab11de/ports/libnx)。两边共用 dotnet/runtime 的 81b3306e17ccc2f3f29c7ffa492fa03a46fca299 起点。Vita 的产物、工具链、ABI 和设备验证独立。开发分支为 codex/vita，预编译 SDK 的安装和验证见[工作负载说明](global.md)。

| 范围 | 可复验的完成条件 | 当前证据与缺口 |
|---|---|---|
| 编译器 | ARMv7-A Thumb-2、VFPv3、NEON、硬浮点，无硬件整数除法或不兼容重定位 | ILC、ARM 对象和 Hello 的软件除法测试已通过 |
| 运行时 | 源码 CoreLib、静态初始化、泛型、对象图、回收、受限堆、线程与异常行为有测试 | 完整库已在 ARM 模型执行 tests/full/Heap.cs 和 Hello。Vita3K 已执行静态根、16 MiB 堆、异常过滤与 finally、终结器线程回调。[多线程](threading.md)覆盖 Thread、ThreadPool、Task.Run、定时续体、循环与 GC，以及显式启用的原生用户线程回调和 TLS 退出清理。硬件异常尚不支持 |
| 应用 | 仓库外 dotnet new vita 后只有项目文件与 Program.cs，dotnet publish 自动提供入口和 VPK，支持资源与图标 | 默认以源码 CoreLib 发布 Hello。Devices 已从 app0 读回 VitaAsset，图标和非法路径测试已通过 |
| 绑定 | 锁定 VitaSDK 版本，枚举用户态公开头，逐项区分可链接函数、内联桥、变量、类型、宏及缺失入口，核对 ARM32 ABI | [SDK 清单](sdk.md) 覆盖 2,309 个函数和一个变量，2,310 个入口均通过托管对象及 ELF 校验。GCC 和 Vita3K 通过 ABI 测试，Devices 覆盖首批设备调用。可变参数仅有字符串桥 |
| 标准库 | 通过应用层例子复验常用 BCL 行为 | 新增存档、目录、时间、异常栈、进程内锁和通知、匿名管道、文件视图及可选 ICU。边界与 [libnx 对照](libraries.md#libnx-对照)见验证记录 |
| 项目和依赖 | 多项目和 NuGet 传递引用可发布到同一 VPK | 已测单独 ref/lib 资产、混合目标框架及本地 WindEngine 包的 PNG 解码。详见[标准库验证](libraries.md) |
| 分发 | 提供不依赖源码工作区的本地 workload 归档、校验和、独立安装与干净目录复验 | [独立 ZIP 安装](bundle.md) 已在仓库外空缓存重测，Hello 和 Devices 在便携 Vita3K 运行通过 |
| 部署 | dotnet run 在隔离 Vita3K 配置中安装并启动，以客体可观察结果验证 Hello、堆测试和受限堆 | [Vita3K](vita3k.md) 已核对 Hello 安装内容、托管入口、整帧校验及运行时、设备和线程样例，实机未测 |

每个小步提交复现命令、结果与剩余阻塞。软件模拟 CPU、可链接、安装成功、客体运行和真机验证分别记账。参考 [运行时记录](runtime.md) 和 [基础验证](bringup.md)。

## 复验顺序

在源码的 ports/vita 目录使用系统 PowerShell 7.3+。按[开发指南](../README.md)先装测试用 Python 包。模拟器测试需要独立便携安装，详见 [Vita3K 记录](vita3k.md)。为避免脚本留下的当前进程环境影响源码构建，先运行构建步骤。

```powershell
./eng/setup.ps1
./eng/bundle.ps1
./tests/bundle.ps1
./tests/full.ps1 -ReuseRuntime
./tests/memory.ps1
./tests/collector.ps1 -ReuseRuntime
./tests/sdk-link.ps1
$env:PYTHONPATH = "$pwd/.tools/python"
python bindings/generate.py --check
./tests/smoke.ps1
./tests/heap.ps1
./tests/sdk-imports.ps1
./tests/vita3k.ps1
./tests/assets.ps1
./tests/sdk-abi.ps1
./tests/references.ps1 -Emulator
./tests/libraries.ps1
```

2026-12-16 复测完整类库和反射初始化后，上述 CPU 与设备测试已通过。FullHeap 在两个地址布局分别执行 134 次分配辅助调用。Bootstrap 的环形对象图验证 2,048 个数组、2,079 次写屏障和 17 次回收。模拟器验证了 Hello 帧、静态根、超限异常与恢复、catch 过滤与 finally、终结器、Devices、资源路径及 4,542 项布局检查。独立 ZIP 的模拟器参数见 [安装复验](bundle.md)。保留链接器关于枚举宽度的警告，模拟器和 CPU 结果均不能代替真机验证。
