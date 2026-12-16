# 区域和时区组合验证

从源码目录 ports/vita 使用便携 Vita3K，先安装或构建 SDK，再执行下列命令。

```powershell
. ./activate.ps1
dotnet run --project tests/Globalization -c Release -p:VitaVerify=exit
```

同时启用 InvariantGlobalization=false 和 VitaTimeZones=true。以固定 UTC 时刻检查跨日换算，不依赖机器当前时区。再用法语的 CompareInfo 做忽略大小写和重音的首尾搜索，触及 ICU 的 usearch。

2026-12-17 00:47:17，Vita3K NAOT00032 完成 Asia/Shanghai 与 China Standard Time 互转，报 Windows/IANA round trip OK 2026年12月17日 02:15 和 ICU search OK。两个搜索位置分别为 3 与 12，安装内容校验与托管退出码 0 均通过。
