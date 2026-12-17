# Vita NativeAOT 警告排查

## 2026-12-17 关闭不适用于 Vita 的 COM 类型描述器

Flipside 的完整 ILC 日志和 tests/References 的 XML 场景会触及 TypeDescriptor.NodeFor 的 COM 分支。固定版本源码的 TypeDescriptor.IsComObjectDescriptorSupported 默认开启。Vita 无 COM，full-ilc.ps1 使用该方法声明的 FeatureSwitchDefinition 将分支裁掉，其他类型描述和裁剪诊断保持原样。

在已激活此工作树的环境，Flipside 根目录执行 `dotnet publish platforms/Flipside.Vita -c Release`。可单独复现编译步骤，执行 `& "$env:VitaPortRoot/eng/full-ilc.ps1" platforms/Flipside.Vita/bin/Release/net11.0-vita/Flipside.Vita.dll "$pwd/artifacts/vita/NoCom.o" -ReferenceList platforms/Flipside.Vita/obj/Release/net11.0-vita/vita/runtime-references.txt`。相同回放程序集和引用清单原先有 TypeDescriptor.ComObjectType.get IL2026，新输出 51369694 字节且无此警告。完整链接与运行另测。

## 枚举宽度与托管布局

Flipside 原有链接日志共 69 条枚举警告，分别来自 vita-full (19)、libz (23)、libcompression (1) 和 libdotnetcrypto (26)。统一使用工具链的 -fshort-enums，包含可选的 ICU 和引导运行时。显式固定 PAL 中传给托管端的 32 位枚举，尤其是 ECCurveType* 输出参数。最初只改编译选项时，samples/Exceptions 返回 1，finally 没有运行。EHClauseKind 的窄写入会让托管端读取 32 位时看到旧的填充字节，现将该共享字段固定为 int32_t。测试不再只看链接是否成功。

在 ports/vita 激活私有 SDK 后依次运行 `./eng/crypto.ps1`、`./eng/full-runtime.ps1`、`./eng/compression.ps1`、`./eng/icu.ps1`、`./eng/gc-runtime.ps1 -ReuseRuntime` 和 `./tests/enum-abi.ps1`。10 个归档的 ARM 枚举属性和 VitaSDK 原生布局通过。

模拟器命令为 `dotnet run --project samples/Exceptions -c Release -p:VitaVerify=exit`。Exceptions、FullHeap、Finalizers 退出 0。按同样方法运行 Crypto（含显式椭圆曲线导出和导入）、Compression、Sockets、Https，另测 `./tests/sdk-abi.ps1`、`./tests/threading.ps1`、`./tests/references.ps1 -Emulator`。上述检查通过，包括受信与不受信 HTTPS 测试、本地 NuGet、多项目与 XML。测试包既有 NU5131 仍在。最终 Flipside 回放和交互包均无枚举宽度警告及 TypeDescriptor IL2026。

另有独立问题。samples/Cultures 运行 4 个并发任务时即使托管端退出 0，也曾在 Vita3K 记录访问地址 0x8、UNKNOWN_EVF_ID。保留同一个 Cultures.o 并改回修改前的运行时及 ICU 归档重新链接，仍能复现。此项不能仅凭退出码判断通过。
