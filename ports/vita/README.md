# NativeAOT_vita

Windows x64 上的 .NET 11 NativeAOT → PS Vita homebrew 移植实验。当前里程碑为纯 C# Hello VPK。开发分支为 `codex/vita`。

从 ports/vita 目录用 PowerShell 7.3+ 运行 `./eng/setup.ps1`。需要 .NET SDK 11.0.101、curl.exe 和 tar.exe。工具解压到忽略的 `.tools`，不修改全局 SDK。

## 首次使用

在 Windows x64 的新 PowerShell 窗口中执行。从 GitHub 克隆需要此私有仓库的访问权限。已有源码时跳过第一行并进入本目录。

```powershell
git -c core.longpaths=true clone --branch codex/vita --single-branch https://github.com/YingFengTingYu/NativeAOT_vita.git
Set-Location NativeAOT_vita/ports/vita
./eng/setup.ps1
. ./activate.ps1
dotnet workload list
dotnet new vita -o ./artifacts/MyGame
dotnet publish ./artifacts/MyGame -c Release -o ./artifacts/out
```

首次安装需要访问 GitHub 和 NuGet 源来下载带 SHA-256 校验的工具归档并还原 ILC 构建依赖。安装脚本从本仓库构建 ILC，复制固定版本的 .NET CLI 到 `.tools/dotnet`，从本地包源安装开发用工作负载。新终端先在本目录执行 `. ./activate.ps1`。这只修改当前进程的环境变量。工作负载会从本地源码目录加载脚本和工具，请保留该目录。应用可放在仓库外。

以上命令生成 `artifacts/out/MyGame.vpk`。进入应用目录直接运行 `dotnet publish` 时，默认路径为 `bin/Release/net11.0-vita/publish/<项目名>.vpk`。也可发布仓库里的 Hello。

```powershell
dotnet publish ./samples/Hello -c Release -o ./artifacts/publish
```

## 写应用

模板只生成 [项目文件](samples/Hello/Hello.csproj) 和 [Program.cs](samples/Hello/Program.cs)。使用 `Microsoft.NET.Sdk`、`net11.0-vita` 和无参数的静态 Main。修改项目的 `VitaTitle`、`VitaVersion` 和 `VitaTitleId`。版本格式为 01.00，本示例的 ID 为 NAOT00001。安装多个项目时给每个项目分配唯一的四个大写字母加五位数字的 ID，避免覆盖已有应用。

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

`Display.Show` 在一个 960×544 的 CDRAM 缓冲区绘制可打印 ASCII，支持换行。`Controller.WaitForPress` 每帧检查指定的按键掩码。应用不需要原生入口或 P/Invoke 声明。VitaSDK 的启动代码调用 [本机入口](src/native/startup.c)，后者经 ILC 导出的 `__managed__Main` 进入 C#。绘制循环和控制器轮询均为托管源码编译出的 Thumb-2 指令。

## 能力边界

- 编译器使用 `--targetos vita --targetarch arm`。开发用 [Vita.CoreLib](src/CoreLib) 只支持当前无分配、单线程的引导场景。可使用基本数值、栈上的值类型、字符串字面量和静态调用。尚无完整 NativeAOT PAL、GC、托管异常展开、线程、反射、完整基类库或任意 NuGet 库兼容性。当前没有使用 Linux ARM runtime pack。
- [Vita.Native](src/CoreLib/Native.g.cs) 按 [21 个白名单接口](bindings/api.tsv) 生成，覆盖显示、按键、触控、音频输出、文件 I/O、GXM 初始化与同步。原始接口保留指针和返回码，调用者负责缓冲区寿命和错误处理。文件路径传入以零结尾的字节串。GXM 回调仅能指向原生代码。扩展列表后运行 `./eng/bindings.ps1` 和 `./eng/corelib.ps1`。
- 现有验证涵盖生成 VPK、ARM 指令执行和模拟系统导入。Vita3K、真机安装与显示、其他设备接口和 `dotnet run` 部署均待验证。下一步先检查系统加载器、启动日志和帧缓冲，再扩展运行时和 API。

## 验证

Python 仅用于测试。在本目录执行以下命令。详细结果和曾遇到的阻塞见[验证记录](docs/bringup.md)。

```powershell
python -m pip install --only-binary=:all: --target .tools/python unicorn==2.1.4 pyelftools==0.32
./tests/smoke.ps1
```

测试会在系统临时目录创建独立项目，保留日志中标出的目录供检查。检查原始 SELF、重定位后的画面、START 退出和三种错误返回，并核对所有绑定的链接结果和五个结构的布局。生成的 `frame.png` 位于测试项目的 `obj/Release/net11.0-vita/vita` 下。它来自 CPU 模型中的帧缓冲。

## 版本和参考

- 固定 [dotnet/runtime release/11.0 @ 81b3306](https://github.com/dotnet/runtime/tree/81b3306e17ccc2f3f29c7ffa492fa03a46fca299)，与 libnx 的首个移植提交共用父提交。从本仓库构建 ILC，宿主 JIT 和 jitinterface 来自 NuGet 的 runtime.win-x64.Microsoft.DotNet.ILCompiler 11.0.1（dotnet/dotnet d203efbcc95e6e682202de9bfe890a1bfd20a3f9）。只提取 tools。
- [VitaSDK snapshot 20261207.996.1](https://github.com/vitasdk/autobuilds/releases/tag/sdk-snapshot-20261207.996.1)，arm-vita-eabi-gcc 15.2.0，hard-float。两个归档的 SHA-256 见安装脚本。
- [libnx](https://github.com/YingFengTingYu/NativeAOT_libnx/tree/d34f1d9b41a/ports/libnx) 用于参考 workload 自动导入和发布流程。Vita 独立处理 ARM32 ABI 和启动。
- [vita-mono-port](https://github.com/Duro02/vita-mono-port/blob/25f5731db06e636045c764243868ba168874049c/vita-shim/vita-shim.c) 的内存块和线程栈处理用于后续 PAL 设计。无 Mono 依赖。
