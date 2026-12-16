
# 在 Windows 安装 Vita workload

从仓库的 ports/vita 运行 `./eng/bundle.ps1`，在 artifacts/dist 下交付四个文件。标签约定为 `vita-v11.0.1-dev.1`。请在上传之前检查分发权、工具链许可证及第三方声明。脚本将版本和 ZIP 的 SHA-256 固定在同一文件，支持本地离线安装。没有同名 ZIP 时才访问该标签。摘要文件可用于查错，请从可信来源获取安装器。

```powershell
# 在含 ZIP 和脚本的文件夹，使用管理员 PowerShell 7.3+，.NET SDK 11.0.101 x64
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
