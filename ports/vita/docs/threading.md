# Vita 托管多线程

从 707c368d1fd 开始。参考同一起点的 libnx d34f1d9b41a 的线程入口、退出回收、线程池负载统计及循环检查点。所有构建命令从 ports/vita 的系统 PowerShell 运行，应用命令先点载 . ./activate.ps1。

## 最小复现和带超时的等待

2026-12-16 移除 eng/full-ilc.ps1 的 System.Threading.Thread.IsThreadStartSupported=false，使用 samples/Threads 分别创建 Thread、调用 ThreadPool.QueueUserWorkItem 和 Task.Run。dotnet publish samples/Threads -c Release 的第一轮链接失败，缺失 SystemNative_CreateThread、SystemNative_GetCpuUtilization 和 SystemNative_LowLevelFutex_WaitOnAddressTimeout。仅解除裁剪无法获得线程支持。

第一步 ./eng/system-native.ps1 编译通过。等待者使用独立内核信号量，超时与唤醒在同一锁下争用移除权，避免超时后队列保留栈指针。长超时拆成能容纳在 32 位微秒参数里的片段。尚需在模拟器上验证。
