# NativeAOT_vita

Windows x64 上的 .NET 11 NativeAOT → PS Vita homebrew 移植实验。当前里程碑为纯 C# Hello VPK。开发分支为 `codex/vita`。

从 ports/vita 目录用 PowerShell 7.3+ 运行 `./eng/setup.ps1`。需要 .NET SDK 11.0.101、curl.exe 和 tar.exe。工具解压到忽略的 `.tools`，不修改全局 SDK。

## 版本和参考

- 固定 [dotnet/runtime release/11.0 @ 81b3306](https://github.com/dotnet/runtime/tree/81b3306e17ccc2f3f29c7ffa492fa03a46fca299)，与 libnx 的首个移植提交共用父提交。从本仓库构建 ILC，宿主 JIT 和 jitinterface 来自 NuGet 的 runtime.win-x64.Microsoft.DotNet.ILCompiler 11.0.1（dotnet/dotnet d203efbcc95e6e682202de9bfe890a1bfd20a3f9）。只提取 tools。
- [VitaSDK snapshot 20261207.996.1](https://github.com/vitasdk/autobuilds/releases/tag/sdk-snapshot-20261207.996.1)，arm-vita-eabi-gcc 15.2.0，hard-float。两个归档的 SHA-256 见安装脚本。
- [libnx](https://github.com/YingFengTingYu/NativeAOT_libnx/tree/d34f1d9b41a/ports/libnx) 用于参考 workload 自动导入和发布流程。Vita 独立处理 ARM32 ABI 和启动。
- [vita-mono-port](https://github.com/Duro02/vita-mono-port/blob/25f5731db06e636045c764243868ba168874049c/vita-shim/vita-shim.c) 的内存块和线程栈处理用于后续 PAL 设计。无 Mono 依赖。
