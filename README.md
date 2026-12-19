# NativeAOT_vita

[开发指南](ports/vita/README.md) · [C# Hello](ports/vita/samples/Hello/Program.cs) · [独立安装](ports/vita/docs/bundle.md) · [VitaSDK 接口清单](ports/vita/bindings/sdk.tsv) · [验收记录](ports/vita/docs/parity.md)

Windows x64 上的 .NET 11 NativeAOT 移植实验。开发分支 `codex/vita` 从 [dotnet/runtime 81b3306](https://github.com/dotnet/runtime/commit/81b3306e17ccc2f3f29c7ffa492fa03a46fca299) 开始，与 NativeAOT_libnx 采用相同的上游提交。`net11.0-vita` 项目只需 C# 和项目文件，`dotnet publish` 生成 VPK，`dotnet run` 可在独立的 Vita3K 安装中部署和启动。默认使用从源码构建的完整 CoreLib、ARM32 NativeAOT 运行时及阻塞式 GC。已验证模拟器中的 Hello、受限堆、异常、终结器和部分设备接口，真机待测。

## 安装预编译 SDK

使用 Windows x64、PowerShell 7.3+、tar.exe 和 .NET SDK 11.0.101 x64。从 [11.0.1-dev.3 预发行版](https://github.com/YingFengTingYu/NativeAOT_vita/releases/tag/vita-v11.0.1-dev.3) 下载 [install-vita.ps1](https://github.com/YingFengTingYu/NativeAOT_vita/releases/download/vita-v11.0.1-dev.3/install-vita.ps1) 和 [校验文件](https://github.com/YingFengTingYu/NativeAOT_vita/releases/download/vita-v11.0.1-dev.3/install-vita.ps1.sha256) 到同一目录。安装器会自动下载预编译 SDK，不需要登录 GitHub 或安装 GitHub CLI。离线安装时可先把 [Windows x64 SDK ZIP](https://github.com/YingFengTingYu/NativeAOT_vita/releases/download/vita-v11.0.1-dev.3/NativeAOT_vita-11.0.1-dev.3-win-x64.zip) 放在脚本旁。

11.0.1-dev.3 新增可选的原生用户线程回调支持。启动原生工作线程前调用 `Vita.NativeThread.EnableCallbacks()`，并检查返回值。由配套安装器安装的 11.0.1-dev.1 和 11.0.1-dev.2 均可直接升级。升级前关闭正在构建的项目，升级后重新发布应用，已有 VPK 不会自动更新。

在下载目录打开管理员 PowerShell，核对安装脚本并安装。脚本根据内置的 SHA-256 校验本地或下载的 ZIP。

```powershell
if ((Get-FileHash ./install-vita.ps1).Hash -ne ((Get-Content ./install-vita.ps1.sha256 -Raw) -split '\s+')[0]) {
    throw 'Installer SHA-256 mismatch'
}
./install-vita.ps1 -System
```

新开普通 PowerShell 即可创建和发布应用，无需自行编译 runtime、ILC 或 VitaSDK。

```powershell
dotnet new vita -n Hello
dotnet publish Hello -c Release
```

安装结果和移除方法见[工作负载说明](ports/vita/docs/global.md)。没有管理员权限时可用[独立安装](ports/vita/docs/bundle.md)。Vita3K 需要单独安装。

## 从源码构建

```powershell
Set-Location ports/vita
./eng/setup.ps1
. ./activate.ps1
dotnet new vita -o ./artifacts/MyGame
dotnet publish ./artifacts/MyGame -c Release -o ./artifacts/out
```

下方保留上游项目说明。

---

# .NET Runtime

[![Build Status](https://dev.azure.com/dnceng-public/public/_apis/build/status/dotnet/runtime/runtime?branchName=main)](https://dev.azure.com/dnceng-public/public/_build/latest?definitionId=129&branchName=main)
[![Help Wanted](https://img.shields.io/github/issues/dotnet/runtime/help%20wanted?style=flat-square&color=%232EA043&label=help%20wanted)](https://github.com/dotnet/runtime/labels/help%20wanted)
[![Good First Issue](https://img.shields.io/github/issues/dotnet/runtime/good%20first%20issue?style=flat-square&color=%232EA043&label=good%20first%20issue)](https://github.com/dotnet/runtime/labels/good%20first%20issue)
[![Discord](https://img.shields.io/discord/732297728826277939?style=flat-square&label=Discord&logo=discord&logoColor=white&color=7289DA)](https://aka.ms/dotnet-discord)

* [What is .NET?](#what-is-net)
* [How can I contribute?](#how-can-i-contribute)
* [Reporting security issues and security bugs](#reporting-security-issues-and-security-bugs)
* [Filing issues](#filing-issues)
* [Useful Links](#useful-links)
* [.NET Foundation](#net-foundation)
* [License](#license)

This repo contains the code to build the .NET runtime, libraries and shared host (`dotnet`) installers for
all supported platforms, as well as the sources to .NET runtime and libraries.

## What is .NET?

Official Starting Page: <https://dotnet.microsoft.com>

* [How to use .NET](https://learn.microsoft.com/dotnet/core/get-started) (with VS, VS Code, command-line CLI)
  * [Install official releases](https://dotnet.microsoft.com/download)
  * [Documentation](https://learn.microsoft.com/dotnet/core) (Get Started, Tutorials, Porting from .NET Framework, API reference, ...)
    * [Deploying apps](https://learn.microsoft.com/dotnet/core/deploying)
* [Support](https://github.com/dotnet/core/blob/main/support.md) (Releases, OS Versions, ...)
* [Roadmap](https://github.com/dotnet/core/blob/main/roadmap.md)

## How can I contribute?

We welcome contributions! Many people all over the world have helped make this project better.

* [Contributing](CONTRIBUTING.md) explains what kinds of contributions we welcome
* [Workflow Instructions](docs/workflow/README.md) explains how to build and test
* [Dogfooding .NET](docs/project/dogfooding.md) explains how to get nightly builds of the runtime and its libraries to test them in your own projects.

## Reporting security issues and security bugs

Security issues and bugs should be reported privately to the Microsoft Security Response Center (MSRC) via the [MSRC Researcher Portal](https://msrc.microsoft.com/report/vulnerability/new). You should receive a response within 24 hours. Further information can be found in the [Security TechCenter](https://www.microsoft.com/msrc/faqs-report-an-issue). You can also find these instructions in this repo's [Security doc](SECURITY.md).

Also see info about related [Microsoft .NET Bounty Program](https://www.microsoft.com/msrc/bounty-dot-net-core).

## Filing issues

This repo should contain issues that are tied to the runtime, the class libraries and frameworks, the installation of the `dotnet` binary (sometimes known as the `muxer`) and the installation of the .NET runtime and libraries.

For other issues, please file them to their appropriate sibling repos. We have links to many of them on [our new issue page](https://github.com/dotnet/runtime/issues/new/choose).

## Useful Links

* [.NET source index](https://source.dot.net) / [.NET Framework source index](https://referencesource.microsoft.com)
* [API Reference docs](https://learn.microsoft.com/dotnet/api)
* [.NET API Catalog](https://apisof.net) (incl. APIs from daily builds and API usage info)
* [API docs writing guidelines](https://github.com/dotnet/dotnet-api-docs/wiki) - useful when writing /// comments
* [.NET Discord Server](https://aka.ms/dotnet-discord) - a place to discuss the development of .NET and its ecosystem

## .NET Foundation

.NET Runtime is a [.NET Foundation](https://www.dotnetfoundation.org/projects) project.

There are many .NET related projects on GitHub.

* [.NET home repo](https://github.com/Microsoft/dotnet) - links to 100s of .NET projects, from Microsoft and the community.
* [ASP.NET Core home](https://learn.microsoft.com/aspnet/core) - the best place to start learning about ASP.NET Core.

This project has adopted the code of conduct defined by the [Contributor Covenant](https://contributor-covenant.org) to clarify expected behavior in our community. For more information, see the [.NET Foundation Code of Conduct](https://www.dotnetfoundation.org/code-of-conduct).

General .NET OSS discussions: [.NET Foundation Discussions](https://github.com/dotnet-foundation/Home/discussions)

## License

.NET (including the runtime repo) is licensed under the [MIT](LICENSE.TXT) license.
