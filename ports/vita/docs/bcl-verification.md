# 2026-12-17 标准库回归

从仓库的 ports/vita 目录运行下列命令。首次安装依赖见 [开发指南](../README.md)。SDK 功能范围、各次最小复现和 [libnx 对照](libraries.md#libnx-对照)见标准库记录。验证使用本地 Vita3K 便携版和模拟 CPU，尚无真机结果。

## 普通发布

```powershell
./tests/packages.ps1
./tests/packages.ps1 -All
./tests/packages.ps1 -All -ReuseOutput
```

默认覆盖 Hello、Watch、Views、Zones 和 Cultures。-All 扩至 17 个样例。脚本执行 dotnet publish，将普通 VPK 放在 artifacts/publish。-ReuseOutput 用于复核已有普通产物，不能代替改动后的重新发布。检查应用内 eboot.bin 与本次生成文件的 SHA-256 相同，ELF 中没有验收入口，VPK 具备 SFO、图标和 LiveArea，且未混入宿主或中间二进制。

本轮逐个发布了 17 个样例，00:51:45 另跑默认 5 个，00:51:58 以 -All -ReuseOutput 复核全部 17 个成功。只在 Cultures 找到 icudt73_dat 和 ICU 许可，只有 Zones 包含 601 份时区数据与许可。普通 Hello 约 576 KB，Cultures 约 14.6 MB。压缩后的包大小不等于应用驻留内存。重复构建时 VPK 文件散列会变化。检查项针对同一轮产物。

## CPU、运行时和设备

在 [回归命令](parity.md#复验顺序)的基础上补跑 ./tests/divide.ps1。双地址布局的 FullHeap、收集器、内存、模板、Bootstrap 对象图、2,310 个原生及托管入口测试通过，硬件 SDIV 和 UDIV 样本被拒绝。00:46:29 完成 ./tests/vita3k.ps1、./tests/assets.ps1 和 ./tests/sdk-abi.ps1。Hello 帧 52ce8745、超限后恢复、异常与终结器、设备、资源、线程和 ABI 通过。线程用例包括 12 次并发场景下的回收、64 个新线程和 256 个任务。ICU 与时区同时开启的复测见 [Globalization](../tests/Globalization/README.md)。

## 独立 SDK 的 NuGet 包

在 PowerShell 中先激活新解压安装的 SDK。使用已有本地包源，新设空缓存，再从源码 ports/vita 下运行这个测试。把下面的路径换成所用便携 Vita3K。

```powershell
$env:NUGET_PACKAGES = Join-Path $pwd ("artifacts/test-cache/wind-" + [guid]::NewGuid().ToString('N'))
dotnet run --project tests/WindPackage -c Release -p:VitaVerify=exit "-p:Vita3KPath=$pwd/.tools/vita3k/Vita3K.exe" "-p:RestoreSources=$HOME/.nuget/packages"
```

00:47:47，NAOT00017 输出 WindEngine Color and StbImageSharp PNG OK，退出 0。测试使用 WindEngine 0.1.0-dev.95，读取 128×128 PNG 并核对首像素透明度。没有改动 WindEngine，也没有运行完整游戏。

## ZIP 空目录安装

在 ports/vita 使用另一个未激活源码 SDK 的 PowerShell 进程。下列命令要求已按 [Vita3K 验证记录](vita3k.md) 准备对应的模拟器归档。

```powershell
./eng/bundle.ps1
./tests/bundle.ps1 -EmulatorArchive .tools/vita3k/nightly.zip -EmulatorSha256 ed74303d789199909cfaef778e85c0994dbe506415d15bfbd2eb62a666d91399
```

SDK 在 1cf2d294a3d 生成。之后提交的是额外测试和验证记录。文件 NativeAOT_vita-11.0.1-dev.1-win-x64.zip 为 164,448,836 字节，本次归档的 SHA-256 为 `F72E5EBCF0E43D11F96E7BA960441C0F8D7AAB30C86570E71BD8668C24799BB4`。安装前验证 ZIP 及内部 SHA256SUMS，另将 912 项编译器、SDK 和源码文件与构建输入逐一比对。

空目录、空 NuGet 缓存和独立便携模拟器复验。模板只生成 Hello.csproj 和 Program.cs，普通 dotnet publish 产生可安装 VPK。00:56:19 完成 23 次 Vita3K 安装与启动验证，包含模板整帧比对、设备、堆限制、3 个线程用例、16 个离线标准库样例及跨项目 NuGet 依赖。每次都要求安装文件与测试包一致、同一轮的托管入口和期望结果。HTTP 和 HTTPS 仅使用 IPv4 回环。局部信任的证书链成功，移除信任后得到 PartialChain。无公共根证书集合，使用的 OpenSSL 1.1.1 仅用于实验。

NuGet 夹具使用 net11.0 与 netstandard2.1 的实现，分离 ref 与 lib，两处均有路径断言，并在客体执行传递依赖。保留 NU5131 夹具 references 组提示、XML 路径上 TypeDescriptor 的 IL2026 裁剪警告及 CLR 与 SDK 的枚举宽度警告。完整桌面 API、外部进程事件、共享可写文件映射、IPv6 与公网 TLS 均不在本次通过范围。
