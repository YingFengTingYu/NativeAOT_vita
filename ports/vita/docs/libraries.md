# 托管依赖与标准库

在 ports/vita 下先用系统 PowerShell 执行 ./eng/setup.ps1。应用测试从此目录点载 . ./activate.ps1。所有模拟器测试需要独立的便携 Vita3K。

## 项目引用

2026-12-16 在 55249f44d92 用两个 net11.0-vita 项目复现。应用调用独立类库的方法，两个 DLL 均生成，但发布期间 ILC 报 IL1005 Failed to load assembly。手动补充类库后可以生成 ARM 对象。现在 MSBuild 将 ReferenceCopyLocalPaths 中的托管实现写到 obj 下的 vita/runtime-references.txt，publish 和 run 共用，ILC 用响应文件读取，以免超出 Windows 命令行长度。不会扫描旧 bin 产物。

dotnet run --project tests/References/App -c Release -p:VitaVerify=exit 在 Vita3K 报告 NAOT00013 managed-exit 0。独立 Game.dll 中的 Calculate 收到 37 后返回 42。这个阶段尚未覆盖标准库和包传递。
