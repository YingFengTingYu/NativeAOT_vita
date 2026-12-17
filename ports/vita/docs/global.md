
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

在干净终端运行 `./tests/global.ps1`。已在包含空格的全新文件版 .NET 副本验证安装、拒绝错误 ZIP、识别 workload、生成模板、配置 32 MiB 原生堆发布 Hello.vpk 和卸载，全程无需 activate.ps1。尚未在管理员会话执行 MSI 登记，也未验证远程发布下载。

## 2026-12-17 本地交付验证

从 6626db49637 执行 `./eng/bundle.ps1`。本次产物 ZIP 的 SHA-256 为 `F4CD4EBDE37E2706D0735D66D31AB6F2F7CFACA4B5E04A95B87B2F41E6777E99`，install-vita.ps1 为 `46F33D08B63B944DAD9AD2321C14E03B4976CC609503EA362EF34E3AAF3AFA61`。重打包会产生新的时间戳、摘要和安装器，应一起替换。

```powershell
./tests/global.ps1
./tests/bundle.ps1 -EmulatorArchive .tools/vita3k/nightly.zip -EmulatorSha256 ed74303d789199909cfaef778e85c0994dbe506415d15bfbd2eb62a666d91399
```

文件版全局安装、损坏文件拒绝、模板、Hello 发布及卸载均通过。01:44:23 完成独立 ZIP 安装回归，23 次 Vita3K 安装与运行断言通过，多项目与传递 NuGet、net11.0 和 netstandard2.1 实现程序集均通过。日志仍有 VitaSDK 静态链接的枚举宽度告警和部分标准库的 IL2026 裁剪告警。未公开上传产物，未修改系统 MSI 注册。
