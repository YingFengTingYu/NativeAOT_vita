# Vita3K 启动与验证

## 使用系统工作负载

系统安装的 SDK 不包含 Vita3K。将便携版模拟器放在当前用户可写的目录，在安装的 Vita3K.exe 旁创建 portable 目录。将 $exe 指向这份模拟器的绝对路径。在新建的 Hello 项目目录运行以下命令，无需加载 activate.ps1。

```powershell
dotnet run -c Release "-p:Vita3KPath=$exe" -p:VitaVerify=52ce8745
```

2026-12-17 在 MSI 版 .NET SDK 11.0.101 上验证。模板 Hello 的实际画面哈希为 52ce8745。使用同一系统 SDK，在 WindEngine fb0cbf5d 目录测试宿主及 GXM。

```powershell
dotnet run --project tests/VitaHost -c Release "-p:Vita3KPath=$exe" -p:VitaVerify=exit
dotnet run --project tests/VitaGxm -c Release "-p:Vita3KPath=$exe" -p:VitaVerify=exit -p:GxmMemoryStress=true
```

宿主及后台缓存检查通过。需要从 CPU 读回 GPU 渲染结果时，测试使用 Vulkan、1 倍分辨率、double-buffer，并启用表面同步。在此版 Vita3K 的 portable/config.yml 中对应 `disable-surface-sync: false`。退出模拟器后修改测试配置。

同一份 WIND00001 验证包在关闭表面同步时，首个像素为 00000000 并报告 Wrong GPU pixel。仅开启表面同步，首个像素即为预期的 ff0d0702，图集压力、场景复用、WindFX 和像素检查均通过，退出 0。恢复原配置后错误可复现。这项设置仅针对模拟器的 GPU 像素读回测试。

## 使用源码树或独立安装

在已完成 setup 的 Windows x64 环境从 ports/vita 运行。安装脚本只在需要模拟器时执行一次。使用 [Vita3K 官方 continuous Windows 归档](https://github.com/Vita3K/Vita3K/releases/tag/continuous)，下载时从同一发布页获取并核对 SHA-256。该版本随时间变化，可传入本地存档和固定哈希复现。不要把个人存档放在测试目录，重复运行会重新安装同一 Title ID。

```powershell
./eng/vita3k.ps1
. ./activate.ps1
dotnet run --project samples/Hello -c Release -p:VitaVerify=52ce8745
dotnet run --project samples/Hello -c Release
```

第二条 run 用 SDL 交互执行，等待应用退出。也可在项目目录直接运行 dotnet run。默认使用 .tools/vita3k/Vita3K.exe 和其旁边的 portable 目录，可用 -p:Vita3KPath=... 指定另一套专用便携安装。已有同目录模拟器在运行时会报错。CLI 以 VPK 路径为位置参数完成安装与启动。

## 自动验收

VitaVerify 接受 8 位十六进制帧校验值，或 exit 要求托管程序返回 0。验证专用 VPK 放在 obj 下，包含链接器包装的托管入口及显示导入，普通 publish 不加入这些包装。每次生成随机标识，在本轮日志查找客体侧入口和结果，同时比较安装目录 eboot.bin 与打包输入的 SHA-256。超时 60 秒后失败，只结束本次启动的进程。模拟器日志保存在 portable/vita3k.log。

2026-12-16 用 Vita3K v0.2.1 4661-1cc3d4b1a 通过 Hello。Windows ZIP 的 SHA-256 为 ed74303d789199909cfaef778e85c0994dbe506415d15bfbd2eb62a666d91399。可用 ./eng/vita3k.ps1 -Archive <路径> -Sha256 <哈希> 在新目录安装。测试使用空白便携目录，无额外系统固件。模拟器记录 _sceKernelGetThreadInfo 为 STUB，但随后到达托管入口，sceDisplaySetFrameBuf 成功，按行对 960 × 544 个 32 位像素做 FNV-1a 式异或和乘法得到 52ce8745，与 tests/collector.py 从 ARM 模型读取的帧一致。这个检查覆盖客体提交的缓冲区，尚未验证窗口合成、真实按键和真机显示。

## 阻塞式 GC

可运行 ./tests/vita3k.ps1 或分别用 dotnet run --project samples/FullHeap -c Release -p:VitaVerify=exit 和 dotnet run --project samples/HeapLimit -c Release -p:VitaVerify=exit。2026-12-16 在同一模拟器构建上两者均报告 managed-exit 0。FullHeap 构造静态 List<byte[]>，每轮分配 128 个 8 KiB 数组，保留 16 个，显式回收并检查首尾字节和总和，重复 32 轮。HeapLimit 在项目里指定 16 MiB，读回 GC.GetGCMemoryInfo 的 TotalAvailableMemoryBytes，累计分配 64 MiB 短命大数组后检查存活对象和提交量。后续增加了超限分配和异常后的恢复，详见 [运行时记录](runtime.md)。

## 负例与运行时行为

2026-12-16 用 dotnet run --project samples/HeapLimit -c Release -p:VitaVerify=exit -p:VitaGcHeapHardLimitMiB=20 覆盖项目值后，按预期得到 managed-exit 11，dotnet run 退出码 1。复现正例时去掉最后一个属性。

dotnet run --project samples/Exceptions -c Release -p:VitaVerify=exit 与 dotnet run --project samples/Finalizers -c Release -p:VitaVerify=exit 均报告 managed-exit 0。前者在不可内联方法内抛出 InvalidOperationException，验证筛选条件、finally 和外层捕获。后者等待真实的终结器线程，验证线程 ID 不同及 32 个对象至少 31 个已执行回调。由于保守扫描可能保留最后一个寄存器引用，未要求全部回收。用户自建托管线程、线程池和异步任务由后续的[多线程测试](threading.md)覆盖。未覆盖硬件访问异常与抢占式挂起。

### Cortex-A9 整数运算

2026-12-16 为 Exceptions 添加独立的禁止内联除法与余数方法。dotnet run --project samples/Exceptions -c Release -p:VitaVerify=exit 在完整 CoreLib 上返回 0。检查 -23 / 5、-23 % 5、uint.MaxValue / 3、除零的 DivideByZeroException 及 int.MinValue / -1 的 OverflowException。发布同时扫描 ARM 对象和 ELF 禁用的整数除法指令。
