# Windows x64 本地工作负载

使用 PowerShell 7.3+、tar.exe 和 x64 .NET SDK 11.0.101。SDK ZIP 内含 Vita 的 ILC、CoreLib、180 个纯 IL 框架程序集、包含压缩及 OpenSSL 适配的 ARM32 静态库、生成绑定、VitaSDK 工具归档、工作负载包和样例。模拟器独立安装。安装文件见 [GitHub 预发行版](https://github.com/YingFengTingYu/NativeAOT_vita/releases/tag/vita-v11.0.1-dev.2)，下载名称以 win-x64.zip 结尾的资产和对应的 .sha256 文件。

## 从压缩包安装

将本地 ZIP 与同名 .sha256 放在一起，在未激活其他 Vita SDK 的 PowerShell 中执行。使用新目录，并保留整个解压目录。

```powershell
$zip = './NativeAOT_vita-11.0.1-dev.2-win-x64.zip'
if ((Get-FileHash $zip).Hash -ne (Get-Content "$zip.sha256").Split(' ')[0]) { throw 'Checksum mismatch' }
Expand-Archive $zip ./VitaSDK-dotnet
Set-Location ./VitaSDK-dotnet
./install.ps1
. ./activate.ps1
dotnet workload list
dotnet new vita -o ../Hello
dotnet publish ../Hello
```

激活只影响当前进程及其子进程。新终端重新点载 activate.ps1。安装器从系统 SDK 复制宿主、编译工具、参考包和标准清单到私有 CLI，校验解压后的文件并从本地源安装工作负载。应用开发不需要源码树、Python、CMake 或编译 .NET 运行时。可用 ./eng/vita3k.ps1 安装[独立便携模拟器](vita3k.md)，再执行 dotnet run --project ../Hello。

包源配置、支持范围及本地 HTTPS 的实验限制见[标准库记录](libraries.md)。全新安装测试使用独立 NuGet 缓存，并在带空格的目录创建本地包源，检验多项目和包的传递依赖。传入模拟器参数时还会安装运行各个标准库样例，校验本轮退出码和日志证据。

## 维护者复验

从源码树的 ports/vita 执行以下命令。在构建脚本所在终端使用系统 SDK。

```powershell
./eng/setup.ps1
./eng/bundle.ps1
./tests/bundle.ps1
```

将可选的 -EmulatorArchive 和 -EmulatorSha256 传给 tests/bundle.ps1 可使用已下载的模拟器存档做客体验证。首次测试用 .tools/vita3k/nightly.zip，SHA-256 为 ed74303d789199909cfaef778e85c0994dbe506415d15bfbd2eb62a666d91399。ZIP 输出到 artifacts/dist，测试目录留在系统临时路径以便诊断。

2026-12-16 在含空格的仓库外新路径、空 NuGet 源及独立包缓存复验成功。安装后运行 dotnet new vita 只生成 Hello.csproj 和 Program.cs，直接 dotnet publish 成功，VPK 中的可执行文件、SFO、图标和 LiveArea 均存在。独立安装的 Vita3K 核对安装后可执行文件，Hello 记录 52ce8745，Devices 返回 0。

## 多线程移植前的本地复验记录

2026-12-16 从 40c716649e0 的构建脚本打包。系统 SDK 11.0.101，目标 ARMv7-A。重复上述外部安装测试并验证超限分配。独立 CLI 的 Hello 客体帧为 52ce8745，Devices 及 HeapLimit 客体均返回 0。源码树重新运行 ./tests/vita3k.ps1 和 ./tests/sdk-abi.ps1 全部通过。普通发布的 Hello.vpk 经两个地址布局运行，Vita3K 按入口 SHA-256 核对实际安装并启动。模拟器上未自动注入 START。仅在 CPU 模型中验证按键退出。

本地构建的 SHA-256 如下。ZIP 含生成时间，重新构建时请使用新生成的 .sha256 文件。二进制只存放在本地，不随分支上传。

- NativeAOT_vita-11.0.1-dev.1-win-x64.zip（128893432 字节） 5EAAA97C321364AB727D21D4E323E342C789980A09686802CDB753992881C372
- artifacts/publish/Hello.vpk 90347B257B67C279D192041F97A8F559E0D63829EA0D213020F4FDDE21C85CAB

## 多线程 SDK 的本地复验记录

2026-12-16 使用 63ec7e9d582 构建。以下命令从源码树的 ports/vita 在未激活的 PowerShell 执行。模拟器归档和 SHA-256 与上面的测试相同。

```powershell
./eng/setup.ps1
./eng/bundle.ps1
./tests/bundle.ps1 -EmulatorArchive .tools/vita3k/nightly.zip -EmulatorSha256 ed74303d789199909cfaef778e85c0994dbe506415d15bfbd2eb62a666d91399
./tests/vita3k.ps1
./tests/assets.ps1
./tests/sdk-abi.ps1
. ./activate.ps1
foreach ($name in 'Threads','ConcurrentGC','ThreadStress') {
    dotnet publish "./samples/$name" -c Release -o ./artifacts/publish
    dotnet run --project "./samples/$name" -c Release
}
```

普通发布路径还用私有 Vita3K 的 SDL 前端分别加载 artifacts/publish 中的三个 VPK。逐个比对 ZIP 中 eboot.bin 和 portable/fs/ux0/app 下对应文件的 SHA-256，检查日志没有 VITA_VERIFY 包装标记，三个程序均自行退出并报告 The app exited with code 0。22:53:08 的 Threads 记录 queue=1073741885、task=1073741897。22:53:10 的 ConcurrentGC 完成 12 轮回收，22:53:13 的 ThreadStress 验证 3,072 个数组、64 次内核线程退出及 256 个任务求和。详见[线程复验记录](threading.md)。

源码的 9 个应用、资源打包检查、GCC 布局检查和 Vita3K 的 4,542 项 ABI 断言均通过。独立 ZIP 核对自带的 ARM32 交叉 JIT、完整运行时归档、ILC 脚本和三个示例均与本次构建一致。外部含空格目录、空包缓存下执行安装和两文件模板发布，独立模拟器返回 Hello 帧 52ce8745，Devices、HeapLimit、Threads、ConcurrentGC 和 ThreadStress 全部返回 0。普通 Hello.vpk 也已比对安装文件并启动，START 仍只在 CPU 模型验证。

本次 ZIP 和普通发布包的 SHA-256 记录如下。ZIP 为 128,917,433 字节，独立校验文件与压缩包放在一起。

- NativeAOT_vita-11.0.1-dev.1-win-x64.zip 1A9BCB65EBCAC8DD144F45696CCD0245A33643AB0B1A13E1D7A3F004DBAFDFF3
- Threads.vpk 54795A3430FCA4817552C45AA60E8834DEE068F82E9F2B1EAA15B8F7CB3996C3
- ConcurrentGC.vpk 727F30521C5547AC5230013E12FD17ACEE74C3567DFAEE893182414F6BCA865B
- ThreadStress.vpk 6B4F12CA00BC6CE250BB5FBBB218C6A1194D4A848B6D8A3D731648AF119F8542
- Hello.vpk D45E3D82783E5F14BD5B019B3D3E734656FAD3906F03DB3F43A203BD6BC33404

## 2026-12-16 多项目与标准库构建

使用本节末尾的校验值区分同名开发包。完成源码构建后执行上面的维护者复验命令。模拟器参数沿用上面的存档和哈希。源码工作区另外运行 ./tests/vita3k.ps1、./tests/assets.ps1、./tests/sdk-abi.ps1、./tests/sdk-link.ps1 和 ./tests/full.ps1 -ReuseRuntime。测试用到的工作负载安装在私有 CLI 中，未向外部分发。

普通发布使用以下命令。每次发布检查 ARM 指令，另用 arm-vita-eabi-nm 检查对应 ELF 不含 __wrap___managed__Main 或 __wrap_sceDisplaySetFrameBuf。逐项核对 VPK 中的 eboot.bin 哈希与链接后生成的文件一致，SFO、图标和 LiveArea 模板非空。这些普通 VPK 与 VitaVerify 在 obj 下生成的诊断包有不同的哈希。

```powershell
. ./activate.ps1
foreach ($name in 'Hello','Files','Json','Http','Sockets','Compression','Crypto','Https') {
    dotnet publish "./samples/$name" -c Release -o ./artifacts/publish
    Get-FileHash "./artifacts/publish/$name.vpk"
}
Get-FileHash ./artifacts/dist/*.zip
```

| 文件 | 字节 | SHA-256 |
| --- | ---: | --- |
| NativeAOT_vita-11.0.1-dev.1-win-x64.zip | 142547827 | D65FBC5C0D6F900ADA32BB305E455D4CE16E13824855B0071608CF87B973B71A |
| Hello.vpk | 514830 | C69E145CB545DEBEEAF8F8E55EED493E5E1F1DC11BAA673D6462EF05C0B76046 |
| Files.vpk | 934701 | 4E551C72A18E61578A44790B5928956963344AD9BD83EA4F8FD2B41FB0EC1A9D |
| Json.vpk | 2551874 | 7D47753D81786E2D15A8270238C62B1C0BA1CCD62E6F3BBFA63A2A29C2E35771 |
| Http.vpk | 5021152 | 33D8579E03F68EFCE405DD1800C735D876FFEF167C0E8130A8B428FAEB3EA0F4 |
| Sockets.vpk | 1161056 | 910ACE10BEF3B63E87D825205EAACE91EFF554B0701DE20FFC5F663635284474 |
| Compression.vpk | 3463962 | 68C767E3C0973114916CEF3BBB0013DD5E2C0595C577060C64B92D3299EBEDC5 |
| Crypto.vpk | 2828837 | 5734B6EE56CC740EBA13FFA6E3327D2AE0C0E77FA2ADDF641D3FFCE038BCD4EA |
| Https.vpk | 5105423 | A6F20609191BC02CD313F5011A3F65A2F45E0BD1081360E31492517B611B9A71 |

本次 ZIP 的 287 个清单文件通过安装校验。另将两份打包生成的 NuGet 包之外的 285 个文件与源码目录或编译产物逐项核对 SHA-256。独立 CLI 在仓库外含空格的路径使用全新缓存创建两文件项目，正常发布成功。便携 Vita3K 共验证 14 个不同 ID。Hello 显示帧为 52ce8745，Devices、HeapLimit、Threads、ConcurrentGC、ThreadStress、Json、Files、Sockets、Http、Crypto、Https、Compression 和跨项目 App 均返回 0。HTTPS 负例单独确认 PartialChain。普通 VPK 不带验证代码，客体退出码来自相同源码的独立验证构建。尚未在真机上运行。
