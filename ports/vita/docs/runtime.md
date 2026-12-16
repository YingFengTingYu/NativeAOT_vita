# 完整运行时进度

实验在 `ports/vita` 下运行，使用已执行 setup 的仓库和系统 .NET 11.0.101。默认发布仍采用独立的 Hello 路径。实验产物在 artifacts/runtime 下。

## 上游 CoreLib 与堆测试

```powershell
./eng/full-corelib.ps1
```

固定源码中的 System.Private.CoreLib 使用 ARM32 Unix 源文件构建。MSBuild 的 TargetOS=linux 仅用于选择托管源码，不能据此把其中的 Unix 系统调用视为已支持。没有链接 Linux ARM runtime pack。VitaSDK 的预处理器从上游 AsmOffsets.h 生成同一组 C# 和汇编常量。初次缺失 AsmOffsets.cs 会报 CS2001。

2026-12-16 构建成功。测试使用真实的 List<byte[]>，分配 128 个 8 KiB 数组，保留 16 个并调用 GC.Collect，预期保留数据之和为 960。首次 ILC 生成 Heap.o 后发现 274 对 MOVW/MOVT PREL 和 171 个未解析导入。尚未执行这个完整 CoreLib 测试。

ARMEmitter 生成的辅助代码也需要 Vita 的绝对地址 MOVW/MOVT。重建 ILC 后运行 ./eng/full-corelib.ps1 -SkipBuild，Heap.o 通过 Assert-VitaObject，PREL MOVW/MOVT 为 0，仍有 171 个导入。该检查包括 CPU 属性及硬件整数除法指令。
