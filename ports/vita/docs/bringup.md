# Hello 验证记录

## ARM32 编译

2026-12-16，Windows x64，PowerShell 7.7。运行 `./eng/setup.ps1` 和 `./eng/compile.ps1`。后者依照上游 [Test.CoreLib](https://github.com/dotnet/runtime/tree/ee358105ac01d75539f3b08a5afd8230664af4ff/src/coreclr/nativeaot/Test.CoreLib) 的自定义 system module 方式，生成 `artifacts/probe/Hello.o`。项目中没有引用 Linux ARM 的程序集或静态库。宿主 ILC 用 `--targetos linux` 选择 ARM ELF 写入器和 Unix 调用约定，`--targetarch arm` 选择 hard-float，未引入 Linux 系统调用。ILC 尚无 Vita OS 枚举。

```powershell
$bin = '.tools/vitasdk/bin'
& "$bin/arm-vita-eabi-objdump.exe" -dr artifacts/probe/Hello.o
& "$bin/arm-vita-eabi-readelf.exe" -A artifacts/probe/Hello.o
```

- 确认导出 Thumb 函数 `__managed__Main`，可见 `Program.Main`、UTF-16 字面量和四个正反向 P/Invoke 辅助函数引用。对象头首字是 MethodTable，长度在 +4，字符数据在 +8。字符串来自 ILC 静态数据。
- 保留 `-O` 的 RyuJIT 优化，显式 `--noscan`。删掉后 ILC 在 ILScanner.Scan 中无条件索取 System.Buffer.BulkMoveWithWriteBarrier、类型转换等完整版助手并报错。当前 CoreLib 仅支撑无分配代码，不支持托管堆、异常处理、反射、线程或完整 BCL。未解析的方法或链接符号必须报错。
- [configurecompiler.cmake](https://github.com/dotnet/runtime/blob/ee358105ac01d75539f3b08a5afd8230664af4ff/eng/native/configurecompiler.cmake#L899-L917) 的 Unix ARM 默认 Thumb、ARMv7-A、VFPv3，softfp 需显式选择。VitaSDK 使用 Cortex-A9、Thumb-2、NEON、hard-float。ILC 的 ARM32 没有可配置的 `--instruction-set` 列表。[targetarm.h](https://github.com/dotnet/runtime/blob/ee358105ac01d75539f3b08a5afd8230664af4ff/src/coreclr/jit/targetarm.h#L14) 定义 USE_HELPERS_FOR_INT_DIV。
- 原始对象的 readelf -A 会报 LEB 错误。[ElfObjectWriter](https://github.com/dotnet/runtime/blob/ee358105ac01d75539f3b08a5afd8230664af4ff/src/coreclr/tools/Common/Compiler/ObjectWriter/ElfObjectWriter.cs#L616-L638) 写死 arm7tdmi/v4T，文件属性子段长度少了一个字节。不可凭这个标签判定实际指令。
