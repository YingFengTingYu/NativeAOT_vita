
# 在 Windows 安装 Vita workload

从 [GitHub 预发行版](https://github.com/YingFengTingYu/NativeAOT_vita/releases/tag/vita-v11.0.1-dev.1) 下载 install-vita.ps1 和同名 .sha256。私有仓库访问需要读取权限。若已在当前终端登录 GitHub CLI，脚本可通过 gh release download 获取 ZIP。也可通过已登录的浏览器下载 NativeAOT_vita-11.0.1-dev.1-win-x64.zip 到同一目录，实现离线安装。请从可信来源获取安装器，脚本内置固定版本和 ZIP 的 SHA-256。

维护者可在 ports/vita 运行 `./eng/bundle.ps1` 重新打包。重打后哈希会变化，安装器和 ZIP 必须配套使用。

```powershell
# 在含 ZIP 和脚本的文件夹，使用管理员 PowerShell 7.3+，.NET SDK 11.0.101 x64
if ((Get-FileHash ./install-vita.ps1).Hash -ne ((Get-Content ./install-vita.ps1.sha256 -Raw) -split '\s+')[0]) {
    throw 'Installer SHA-256 mismatch'
}
./install-vita.ps1 -System
# 之后可在普通终端使用
dotnet workload list
dotnet new vita -n Hello
dotnet publish Hello -c Release
# 需要移除时重新使用管理员终端
./install-vita.ps1 -System -Uninstall
```

系统模式仅管理 11.0.100 功能带的 Vita 清单、两个包和独立工作负载登记。MSI 安装写入 HKLM 的 Standalone/x64/11.0.100/vita，文件版写入 InstalledWorkloads/vita。安装程序保留 SDK 的原始安装类型。请用配套脚本更新和移除，保持游戏项目使用 11.0.101。独立的文件版 SDK 也可用 `-DotNetRoot <目录>`。安装时同卷暂存后依次移入，失败则按相反次序回滚，拒绝覆盖其他安装器登记的 Vita。

## 预发行版 11.0.1-dev.1 验收

2026-12-17 从 codex/vita 的 16d4f81497d 发布 [vita-v11.0.1-dev.1](https://github.com/YingFengTingYu/NativeAOT_vita/releases/tag/vita-v11.0.1-dev.1)。GitHub 上四份附件的 SHA-256 与本地一致。仓库为私有时，请使用有读取权限的账号。ZIP 大小为 164496517 字节。

```text
CE9560DDACC7F5D418D5F349341E5E78825E2D1C2D0A2FDC38B1CE780F3E5FBB  install-vita.ps1
F9DBFCC6E50B344E4682037F76A3E6AAF2883F8D7B8EE9C0EF4312F3DF84CE2E  NativeAOT_vita-11.0.1-dev.1-win-x64.zip
```

维护者可在源码树 ports/vita 下用普通 PowerShell 验证。以下命令使用登录后的 GitHub CLI，下载目录初始为空。测试在临时的文件版 .NET SDK 上执行，无需更改系统安装。

```powershell
$dir = Join-Path ([IO.Path]::GetTempPath()) ("vita-installer-" + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $dir | Out-Null
gh release download vita-v11.0.1-dev.1 --repo YingFengTingYu/NativeAOT_vita --pattern 'install-vita.ps1*' --dir $dir
if ($LASTEXITCODE) { throw 'Download failed' }
if ((Get-FileHash "$dir/install-vita.ps1").Hash -ne ((Get-Content "$dir/install-vita.ps1.sha256" -Raw) -split '\s+')[0]) {
    throw 'Installer SHA-256 mismatch'
}
./tests/global.ps1 -Installer "$dir/install-vita.ps1"
```

远程自动下载和同目录 ZIP 两种路径均通过安装、损坏 ZIP 拒绝、workload 发现、模板、Hello.vpk 发布与卸载。另用 `./tests/bundle.ps1 -Archive <ZIP路径>` 验证独立安装、两文件模板、多项目和传递 NuGet。以该安装的 Hello 执行 `dotnet run -c Release -p:VitaVerify=52ce8745 "-p:Vita3KPath=$exe"`，模拟器安装、托管入口和画面校验均通过。尚未测试系统 MSI 管理员登记和实机。

## 维护者历史记录

### 2026-12-17 早期本地包验证

从 6626db49637 执行 `./eng/bundle.ps1`。本次产物 ZIP 的 SHA-256 为 `F4CD4EBDE37E2706D0735D66D31AB6F2F7CFACA4B5E04A95B87B2F41E6777E99`，install-vita.ps1 为 `46F33D08B63B944DAD9AD2321C14E03B4976CC609503EA362EF34E3AAF3AFA61`。重打包会产生新的时间戳、摘要和安装器，应一起替换。

```powershell
./tests/global.ps1
./tests/bundle.ps1 -EmulatorArchive .tools/vita3k/nightly.zip -EmulatorSha256 ed74303d789199909cfaef778e85c0994dbe506415d15bfbd2eb62a666d91399
```

文件版全局安装、损坏文件拒绝、模板、Hello 发布及卸载均通过。01:44:23 完成独立 ZIP 安装回归，23 次 Vita3K 安装与运行断言通过，多项目与传递 NuGet、net11.0 和 netstandard2.1 实现程序集均通过。日志仍有 VitaSDK 静态链接的枚举宽度告警和部分标准库的 IL2026 裁剪告警。未公开上传产物，未修改系统 MSI 注册。
