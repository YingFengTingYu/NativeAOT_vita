# 用 C# 开发 PS Vita homebrew

用 Windows x64、PowerShell 7.3+ 和 .NET SDK 11.0.101 开发 `net11.0-vita` 应用。模板只生成 [项目文件](samples/Hello/Hello.csproj) 和 [Program.cs](samples/Hello/Program.cs)。发布时工作负载会编译 C#、提供原生入口、静态链接 VitaSDK，并打包可安装的 VPK。

## 安装到已有 .NET SDK

从 [11.0.1-dev.3 预发行版](https://github.com/YingFengTingYu/NativeAOT_vita/releases/tag/vita-v11.0.1-dev.3) 下载 `install-vita.ps1` 和对应校验文件。脚本会自动下载并校验 SDK，无需 GitHub 账号或 GitHub CLI。离线安装时将 `NativeAOT_vita-11.0.1-dev.3-win-x64.zip` 放在脚本旁。验证安装脚本后，在管理员 PowerShell 中执行一次 `./install-vita.ps1 -System`，新终端直接使用 `dotnet new vita -n Hello` 和 `dotnet publish Hello -c Release`。卸载用 `./install-vita.ps1 -System -Uninstall`。详见[全局安装和回归步骤](docs/global.md)。

11.0.1-dev.3 新增可选的原生用户线程回调支持。启动原生工作线程前调用 `Vita.NativeThread.EnableCallbacks()`，并检查返回值。由配套安装器安装的 11.0.1-dev.1 和 11.0.1-dev.2 均可直接升级。升级前关闭正在构建的项目，升级后重新发布应用，已有 VPK 不会自动更新。

## 从本地 ZIP 开始

先按[独立安装说明](docs/bundle.md)核对 SHA-256 并解压。下面的命令在解压后的目录执行。仅首次需要安装。新终端点载 activate.ps1 即可使用私有 CLI。

```powershell
./install.ps1
. ./activate.ps1
dotnet workload list
dotnet new vita -o ../MyGame
Set-Location ../MyGame
dotnet publish
```

默认产物是 `bin/Release/net11.0-vita/publish/MyGame.vpk`。可用 `dotnet publish -c Release -o ./out` 指定目录。安装使用本地包源，保留解压目录即可。系统 .NET 工作负载不会被修改。

## 用 Vita3K 运行

在 SDK 目录执行一次 `./eng/vita3k.ps1` 安装独立的便携模拟器。然后在已激活的项目目录运行 `dotnet run`。它会构建 VPK、安装并通过 SDL 启动，等待程序退出。默认模板按 START 退出。可用 `-p:Vita3KPath=...` 指定另一份便携安装。重复部署会覆盖相同 Title ID 的应用，测试目录请勿放个人存档。

原样的 Hello 可用 `dotnet run -c Release -p:VitaVerify=52ce8745` 自动验证。诊断包保存在 obj 下。脚本核对安装后 eboot.bin 的 SHA-256、本轮客体入口和已提交的整帧像素。无界面测试程序可用 `-p:VitaVerify=exit` 要求托管入口返回 0。[模拟器验证记录](docs/vita3k.md)列出已测版本与限制。

## 写应用

```csharp
using Vita;

static class Program
{
    static int Main()
    {
        int status = Display.Show("Hello, PS Vita!\nPress START to exit.");
        return status < 0 ? status : Controller.WaitForPress(Controller.Start);
    }
}
```

`Display.Show` 在 960 × 544 的 CDRAM 缓冲区绘制可打印 ASCII 和换行。`Controller.WaitForPress` 每帧检查按键掩码。[Devices](samples/Devices/Program.cs) 示范读取包内资源、轮询按键、触控采样、输出音频和操作 GXM 同步对象。原生调用使用 `Vita.Native`，不需要应用声明 P/Invoke。原始指针接口需要 unsafe，调用者负责缓冲区生命周期、模块初始化和返回码。

| 项目属性 | 用途 |
|---|---|
| VitaTitle、VitaTitleId、VitaVersion | 标题、四个大写字母加五位数字的独立 ID、形如 01.00 的版本号 |
| VitaIcon | 相对项目的 128 × 128 索引色 PNG |
| InvariantGlobalization | 默认使用固定区域设置，设为 `false` 时 Full 模式静态链接 ICU 73.2 和约 32 MB 的区域数据 |
| VitaTimeZones | 设为 `true` 时随包安装 IANA 时区规则，默认只读取设备当前的 UTC 偏移 |
| VitaGcSegmentMiB | GC 段大小，默认 4，支持 4、8、16、32 或 64 |
| VitaGcHeapHardLimitMiB | 托管堆上限，默认 0 由 GC 决定。数值不保证设备有对应可用内存 |

项目内可添加资源。省略 PackagePath 时保留项目相对路径。下例在运行时使用 `app0:data/hello.txt` 读取。

```xml
<ItemGroup>
  <VitaAsset Include="message.txt" PackagePath="data/hello.txt" />
</ItemGroup>
```

## 多项目和 NuGet

应用仍使用 `net11.0-vita` 和 `OutputType=Exe`。类库可以使用相同目标框架，省略 `OutputType`。可移植的纯托管类库也可以使用 `net11.0` 或兼容的 .NET Standard 目标。直接在项目文件加入引用，例如引用相邻目录的类库和用于图片解码的包。

```xml
<ItemGroup>
  <ProjectReference Include="../Game/Game.csproj" />
  <PackageReference Include="StbImageSharp" Version="2.30.16" />
</ItemGroup>
```

在应用目录执行 `dotnet publish` 或 `dotnet run` 即可。还原遵循项目的 NuGet.Config。SDK 目录的配置默认清空包源，推荐在 SDK 目录外创建应用。也可以先用 `dotnet restore --source <本地源路径>` 再执行 `dotnet publish --no-restore`。离线还原普通 `net11.0` 类库时，私有 CLI 会复用宿主 SDK 已安装的框架引用包。若精简安装缺少 WindowsDesktop 或 AspNetCore 引用包且遇到 NU1101，可在纯托管类库的还原命令中加入 `-p:DisableTransitiveFrameworkReferenceDownloads=true`。发布会从 MSBuild 获取直接和传递依赖的运行时实现。含桌面原生库、运行时生成代码或依赖未移植系统接口的包仍需单独适配。

## 标准库

- [JSON 和 LINQ](samples/Json/Program.cs) 使用 System.Text.Json 源生成上下文。默认关闭反射序列化。
- [文件与控制台](samples/Files/Program.cs) 支持读取 app0 包内容和在 ux0 上写入存档。相对路径默认位于 app0。用户目录为 `/ux0:/data/<VitaTitleId>`。Console 输出经 Vita 调试日志显示。
- [存档](samples/Saves/Program.cs)、[临时目录与空间查询](samples/Storage/Program.cs)、[托管异常栈](samples/Diagnostics/Program.cs)和[匿名管道](samples/Pipes/Program.cs)已在 Vita3K 运行。
- [区域锁](samples/Locks/Program.cs)与[目录监听](samples/Watch/Program.cs)只覆盖应用内经过 System.Native 的操作。[文件视图](samples/Views/Program.cs)仅支持创建时复制的只读和私有视图。
- [区域设置](samples/Cultures/Cultures.csproj)与 [IANA 时区](samples/Zones/Zones.csproj)可独立启用。中文日期格式化需要前者，跨时区换算和夏令时规则需要后者。
- [压缩](samples/Compression/Program.cs) 已测 Deflate、GZip、Brotli、Zstandard 和 ZIP。
- [Socket](samples/Sockets/Program.cs)、[HTTP](samples/Http/Program.cs)、[加密](samples/Crypto/Program.cs) 和 [HTTPS](samples/Https/Program.cs) 的验证范围限于模拟器和 IPv4 回环。随附 VitaSDK 的 OpenSSL 1.1.1 用于实验，未附公共根证书集合。请勿用于生产或不受信任的网络。见 [OpenSSL 声明](docs/OpenSSL-LICENSE.txt)。

各项复现命令、包来源和已知限制见[托管依赖与标准库](docs/libraries.md)。

## 托管多线程

默认运行时可直接使用 `Thread`、`ThreadPool.QueueUserWorkItem`、`Task.Run`、`Task.Delay` 和 `await`。工作线程默认栈为 512 KiB，可通过 Thread 构造函数指定大小。终结器栈为 256 KiB。线程、栈和内核对象均占用 Vita 资源，请优先复用线程池。下面的命令在激活后的 SDK 目录执行。

```powershell
dotnet run --project samples/Threads -c Release -p:VitaVerify=exit
dotnet run --project samples/ConcurrentGC -c Release -p:VitaVerify=exit
dotnet run --project samples/ThreadStress -c Release -p:VitaVerify=exit
dotnet run --project samples/NativeThreads -c Release -p:VitaVerify=exit
```

[线程示例](samples/Threads/Program.cs)检查线程池与任务能否同时工作，并验证异步上下文与异常传播。[循环测试](samples/ConcurrentGC/Program.cs)和[压力测试](samples/ThreadStress/Program.cs)验证回收、同步及退出。GC 会等待托管循环检查点和线程模式转换。不要在抑制 GC 转换的原生调用中长时间阻塞。详见[测试记录与限制](docs/threading.md)。

[原生线程示例](samples/NativeThreads/Program.cs)使用 `Native.sceKernelCreateThread` 直接调用 `[UnmanagedCallersOnly]` 方法和委托。在启动这些线程前，必须确认 `NativeThread.EnableCallbacks()` 返回 0。此选项在进程内持续有效，仅支持栈空间充足、可阻塞、正常退出且在原线程交付内核 EXIT 事件的用户线程。保留委托到线程结束，回调正常返回。GXM 显示队列仍应使用 `GxmDisplayQueue` 的原生回调。

## 运行时和绑定范围

- ILC 目标为 Vita ARM32。Cortex-A9 使用 Thumb-2、VFPv3、NEON 和硬浮点 ABI。发布会检查 SDIV、UDIV 和不兼容的重定位。
- 完整 CoreLib、TypeLoader 和 Reflection.Execution 从固定上游源码构建。VitaSDK 编译本机运行时、线程和内存适配层。采用单堆、阻塞式 Workstation GC，保守扫描栈根。已验证[静态根和泛型](samples/FullHeap/Program.cs)、[16 MiB 受限堆和分配失败恢复](samples/HeapLimit/Program.cs)、[异常](samples/Exceptions/Program.cs)及[终结器](samples/Finalizers/Program.cs)。
- 绑定覆盖固定 VitaSDK 下 144 个用户态头和 28 个共享头。2,309 个函数及一个变量地址通过托管引用和 ELF 符号检查。6 个 C 可变参数函数仅提供固定字符串桥。详见[绑定与 ABI](docs/sdk.md)及[入口清单](bindings/sdk.tsv)。
- 使用静态链接和裁剪后的反射元数据。未支持任意系统线程回调、硬件异常转发、动态代码或完整 Unix PAL。编译使用 .NET 11.0.1 标准引用集和 Vita.dll，涉及系统调用的成员需按实际运行结果判断。链接器会提示 CLR 内部 32 位枚举与 VitaSDK 短枚举的差异，SDK 侧 ABI 有独立测试。
- 已验证 CPU 模型和 Vita3K，尚未验证真机。所有入口可链接不代表每个系统模块都能在模拟器或任意固件使用。精简的 `VitaRuntime=Bootstrap` 仅用于早期移植回归。

## 从源码构建

在未激活私有 CLI 的系统 PowerShell 中执行。需要 Git、curl.exe、tar.exe、Visual Studio 的 x64 C++ 工具链、CMake、Ninja 及 GitHub 和 NuGet 访问权限。独立 ZIP 已包含交叉 JIT，使用 ZIP 开发无需安装这些 C++ 构建工具。已在源码树内时直接进入 ports/vita。

```powershell
git -c core.longpaths=true clone --branch codex/vita --single-branch https://github.com/YingFengTingYu/NativeAOT_vita.git
Set-Location NativeAOT_vita/ports/vita
./eng/setup.ps1
./eng/bundle.ps1
. ./activate.ps1
dotnet publish ./samples/Hello -c Release -o ./artifacts/publish
```

本地 SDK ZIP 和校验和在 artifacts/dist。源码树的私有工具在 .tools。Python 仅用于绑定再生成与测试。安装测试依赖后按[对照清单](docs/parity.md)复验。

```powershell
python -m pip install --only-binary=:all: --target .tools/python unicorn==2.1.4 pyelftools==0.32 libclang==18.1.1
```

更多记录见[最小复现](docs/bringup.md)和[运行时与 GC](docs/runtime.md)。

## 版本和参考

- [dotnet/runtime release/11.0 @ 81b3306](https://github.com/dotnet/runtime/tree/81b3306e17ccc2f3f29c7ffa492fa03a46fca299) 与 [NativeAOT_libnx](https://github.com/YingFengTingYu/NativeAOT_libnx/tree/d34f1d9b41a/ports/libnx) 共用起点。完整运行时的宿主 ARM32 交叉 JIT 从同一源码构建，jitinterface 来自 runtime.win-x64.Microsoft.DotNet.ILCompiler 11.0.1。从固定哈希的 Microsoft.NETCore.App.Runtime.NativeAOT.linux-arm 11.0.1 提取 180 个纯 IL 程序集，不使用其中的本机文件、CoreLib、TypeLoader、Reflection.Execution 或 StackTraceMetadata。
- [VitaSDK snapshot 20261207.996.1](https://github.com/vitasdk/autobuilds/releases/tag/sdk-snapshot-20261207.996.1) 使用 arm-vita-eabi-gcc 15.2.0。下载归档的哈希在源码树的 eng/setup.ps1。
- [vita-mono-port](https://github.com/Duro02/vita-mono-port/blob/25f5731db06e636045c764243868ba168874049c/vita-shim/vita-shim.c) 提供了 Vita 内存块与线程栈处理的参考。此 SDK 运行 .NET 11 NativeAOT。
