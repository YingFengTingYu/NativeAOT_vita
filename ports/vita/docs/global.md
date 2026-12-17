
# 在 Windows 安装 Vita workload

从 [GitHub 预发行版](https://github.com/YingFengTingYu/NativeAOT_vita/releases/tag/vita-v11.0.1-dev.2) 下载 install-vita.ps1 和同名 .sha256。无需登录 GitHub，脚本会自动下载 SDK。离线安装时可先下载 NativeAOT_vita-11.0.1-dev.2-win-x64.zip 到同一目录。请从可信来源获取安装器，脚本内置固定版本和 ZIP 的 SHA-256。

11.0.1-dev.2 修复了后台线程在应用退出时访问已释放内存的问题，并加强了 Vita3K 退出检查。由上一版安装器安装的 11.0.1-dev.1 可以直接运行新版安装器升级。升级前关闭正在构建的项目，升级后重新发布应用，已有 VPK 不会自动更新。

升级沿用原有的 `-System` 或 `-DotNetRoot` 和安装目录。安装器会先校验和解包，再暂存旧版、更换文件和登记，移动失败时尝试回滚。不能用新版安装器卸载旧版。如需回退，请先使用新版安装器卸载新版，然后使用旧版安装器安装旧版。源码激活环境和直接解压的本地 ZIP 请分别按各自文档操作。

维护者可在 ports/vita 运行 `./eng/bundle.ps1` 重新打包。重打后哈希会变化，安装器和 ZIP 必须配套使用。

```powershell
# 在下载目录使用管理员 PowerShell 7.3+，需 .NET SDK 11.0.101 x64
if ((Get-FileHash ./install-vita.ps1).Hash -ne ((Get-Content ./install-vita.ps1.sha256 -Raw) -split '\s+')[0]) {
    throw 'Installer SHA-256 mismatch'
}
./install-vita.ps1 -System
```

安装完成后，新开普通 PowerShell 验证。

```powershell
dotnet workload list
dotnet new vita -n Hello
dotnet publish Hello -c Release
```

需要卸载时，在管理员 PowerShell 中单独执行 `./install-vita.ps1 -System -Uninstall`。

系统模式仅管理 11.0.100 功能带的 Vita 清单、两个包和独立工作负载登记。MSI 安装写入 HKLM 的 Standalone/x64/11.0.100/vita，文件版写入 InstalledWorkloads/vita。安装程序保留 SDK 的原始安装类型。请用配套脚本更新和移除，保持游戏项目使用 11.0.101。独立的文件版 SDK 也可用 `-DotNetRoot <目录>`。安装时同卷暂存后依次移入，失败则按相反次序回滚，拒绝覆盖其他安装器登记的 Vita。

## 预发行版 11.0.1-dev.1 验收

2026-12-17 从 codex/vita 的 16d4f81497d 发布 [vita-v11.0.1-dev.1](https://github.com/YingFengTingYu/NativeAOT_vita/releases/tag/vita-v11.0.1-dev.1)。GitHub 上四份附件的 SHA-256 与本地一致。公开下载不需要 GitHub 凭据。ZIP 大小为 164496517 字节。

```text
CE9560DDACC7F5D418D5F349341E5E78825E2D1C2D0A2FDC38B1CE780F3E5FBB  install-vita.ps1
F9DBFCC6E50B344E4682037F76A3E6AAF2883F8D7B8EE9C0EF4312F3DF84CE2E  NativeAOT_vita-11.0.1-dev.1-win-x64.zip
```

维护者可在源码树 ports/vita 下用普通 PowerShell 验证。以下命令在空目录中只下载脚本和校验文件，验证自动获取 ZIP 的路径。测试在临时的文件版 .NET SDK 上执行，无需更改系统安装。

```powershell
$dir = Join-Path ([IO.Path]::GetTempPath()) ("vita-installer-" + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $dir | Out-Null
$base = 'https://github.com/YingFengTingYu/NativeAOT_vita/releases/download/vita-v11.0.1-dev.1'
foreach ($name in 'install-vita.ps1', 'install-vita.ps1.sha256') {
    Invoke-WebRequest "$base/$name" -OutFile "$dir/$name" -ErrorAction Stop
}
if ((Get-FileHash "$dir/install-vita.ps1").Hash -ne ((Get-Content "$dir/install-vita.ps1.sha256" -Raw) -split '\s+')[0]) {
    throw 'Installer SHA-256 mismatch'
}
./tests/global.ps1 -Installer "$dir/install-vita.ps1"
```

远程自动下载和同目录 ZIP 两种路径均通过安装、损坏 ZIP 拒绝、workload 发现、模板、Hello.vpk 发布与卸载。另用 `./tests/bundle.ps1 -Archive <ZIP路径>` 验证独立安装、两文件模板、多项目和传递 NuGet。以该安装的 Hello 执行 `dotnet run -c Release -p:VitaVerify=52ce8745 "-p:Vita3KPath=$exe"`，模拟器安装、托管入口和画面校验均通过。实机仍待验证。

### 系统 SDK 与 libnx 共存

2026-12-17 在 Windows x64 的 MSI 版 .NET SDK 11.0.101 上，从公开地址下载并验证脚本和 ZIP，以管理员身份执行 `./install-vita.ps1 -System`。安装退出码为 0，HKLM 登记的包版本为 11.0.1-dev.1。对比安装前后的 `dotnet workload list`，原有 9 项的版本和安装来源保持不变，新增 vita。普通终端下 `dotnet new list vita` 和 `dotnet new list libnx` 都能找到模板。

在仓库以外的目录创建 Hello，未加载 activate.ps1。执行 `dotnet msbuild Hello/Hello.csproj -getProperty:VitaPortRoot -nologo`，实际路径为 `C:\Program Files\dotnet\packs\NativeAOT.Vita.Sdk\11.0.1-dev.1\Vita`。普通发布得到包含入口、图标和 LiveArea 的 576020 字节 VPK。另执行 `dotnet run --project Hello -c Release -p:VitaVerify=52ce8745 "-p:Vita3KPath=$exe"`，Vita3K 安装文件、托管入口和画面哈希均通过。WindEngine fb0cbf5d 的统一解决方案中，6 个 Vita 相关项目和 Switch 平台包同时进行 Release 构建，通过且无警告。未执行系统卸载。

## 维护者历史记录

### 2026-12-17 早期本地包验证

从 6626db49637 执行 `./eng/bundle.ps1`。本次产物 ZIP 的 SHA-256 为 `F4CD4EBDE37E2706D0735D66D31AB6F2F7CFACA4B5E04A95B87B2F41E6777E99`，install-vita.ps1 为 `46F33D08B63B944DAD9AD2321C14E03B4976CC609503EA362EF34E3AAF3AFA61`。重打包会产生新的时间戳、摘要和安装器，应一起替换。

```powershell
./tests/global.ps1
./tests/bundle.ps1 -EmulatorArchive .tools/vita3k/nightly.zip -EmulatorSha256 ed74303d789199909cfaef778e85c0994dbe506415d15bfbd2eb62a666d91399
```

文件版全局安装、损坏文件拒绝、模板、Hello 发布及卸载均通过。01:44:23 完成独立 ZIP 安装回归，23 次 Vita3K 安装与运行断言通过，多项目与传递 NuGet、net11.0 和 netstandard2.1 实现程序集均通过。日志仍有 VitaSDK 静态链接的枚举宽度告警和部分标准库的 IL2026 裁剪告警。未公开上传产物，未修改系统 MSI 注册。
