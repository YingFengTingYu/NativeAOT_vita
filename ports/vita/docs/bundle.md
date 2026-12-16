# Windows x64 本地工作负载

使用 PowerShell 7.3+、tar.exe 和 x64 .NET SDK 11.0.101。SDK ZIP 内含 Vita 的 ILC、CoreLib、ARM32 静态库、生成绑定、VitaSDK 工具归档、工作负载包和样例。模拟器独立安装。没有向 NuGet、GitHub Release 或 main 发布。

## 从压缩包安装

将本地 ZIP 与同名 .sha256 放在一起，在未激活其他 Vita SDK 的 PowerShell 中执行。使用新目录，并保留整个解压目录。

```powershell
$zip = './NativeAOT_vita-11.0.1-dev.1-win-x64.zip'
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
