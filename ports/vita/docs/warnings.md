# Vita NativeAOT 警告排查

## 2026-12-17 关闭不适用于 Vita 的 COM 类型描述器

Flipside 的完整 ILC 日志和 tests/References 的 XML 场景会触及 TypeDescriptor.NodeFor 的 COM 分支。固定版本源码的 TypeDescriptor.IsComObjectDescriptorSupported 默认开启。Vita 无 COM，full-ilc.ps1 使用该方法声明的 FeatureSwitchDefinition 将分支裁掉，其他类型描述和裁剪诊断保持原样。

在已激活此工作树的环境，Flipside 根目录执行 `dotnet publish platforms/Flipside.Vita -c Release`。可单独复现编译步骤，执行 `& "$env:VitaPortRoot/eng/full-ilc.ps1" platforms/Flipside.Vita/bin/Release/net11.0-vita/Flipside.Vita.dll "$pwd/artifacts/vita/NoCom.o" -ReferenceList platforms/Flipside.Vita/obj/Release/net11.0-vita/vita/runtime-references.txt`。相同回放程序集和引用清单原先有 TypeDescriptor.ComObjectType.get IL2026，新输出 51369694 字节且无此警告。完整链接与运行另测。

## 枚举宽度与托管布局

Flipside 原有链接日志共 69 条枚举警告，分别来自 vita-full (19)、libz (23)、libcompression (1) 和 libdotnetcrypto (26)。统一使用工具链的 -fshort-enums，包含可选的 ICU 和引导运行时。显式固定 PAL 中传给托管端的 32 位枚举，尤其是 ECCurveType* 输出参数。最初只改编译选项时，samples/Exceptions 返回 1，finally 没有运行。EHClauseKind 的窄写入会让托管端读取 32 位时看到旧的填充字节，现将该共享字段固定为 int32_t。测试不再只看链接是否成功。

在 ports/vita 激活私有 SDK 后依次运行 `./eng/crypto.ps1`、`./eng/full-runtime.ps1`、`./eng/compression.ps1`、`./eng/icu.ps1`、`./eng/gc-runtime.ps1 -ReuseRuntime` 和 `./tests/enum-abi.ps1`。10 个归档的 ARM 枚举属性和 VitaSDK 原生布局通过。

模拟器命令为 `dotnet run --project samples/Exceptions -c Release -p:VitaVerify=exit`。Exceptions、FullHeap、Finalizers 退出 0。按同样方法运行 Crypto（含显式椭圆曲线导出和导入）、Compression、Sockets、Https，另测 `./tests/sdk-abi.ps1`、`./tests/threading.ps1`、`./tests/references.ps1 -Emulator`。上述检查通过，包括受信与不受信 HTTPS 测试、本地 NuGet、多项目与 XML。测试包既有 NU5131 仍在。最终 Flipside 回放和交互包均无枚举宽度警告及 TypeDescriptor IL2026。

另有独立问题。samples/Cultures 运行 4 个并发任务时即使托管端退出 0，也曾在 Vita3K 记录访问地址 0x8、UNKNOWN_EVF_ID。保留同一个 Cultures.o 并改回修改前的运行时及 ICU 归档重新链接，仍能复现。此项不能仅凭退出码判断通过。

## 并发 ICU 的等待与 VitaSDK 取消事件

在 ports/vita 执行 `./tests/icu-wait.ps1 -Unguarded` 和 `./tests/icu-wait.ps1`。单独启动模拟器测试环境 `& $exe --frontend sdl -z -l 1 artifacts/icu-wait/0/Cond.vpk`，再用 1/Cond.vpk 复测。0 包仅供模拟器复现。两个程序都只含一个 sceKernelCreateThread 工作者和一个 std::condition_variable，无 .NET 和 ICU。0 包输出 native-exit guarded=0 result=0 status=0，之前出现 handle_access_violation Address=0x8 和 0x800280E1。1 包输出 guarded=1 result=0 status=0，无上述错误。

检查所用工具链 libpthread.a 的 pte_cancellable_wait 和 vita_osal.o 的 pte_osSemaphoreCancellablePend。可取消等待从线程数据取指针，再读偏移 8 的取消事件，传给 sceKernelPollEventFlag。直接由内核创建的线程不具备由 pthread 创建时配置的取消事件。仅在 ICU 73.2 初始化和统一缓存的两个 wait 调用期间，用 pthread_setcancelstate 禁止 POSIX 取消，保留条件变量的解锁、等待和重新加锁，离开作用域恢复原设置。没有替换其他线程库函数。Flipside 使用 invariant 模式，未链接 ICU。

重新执行 `./eng/icu.ps1`、`./tests/enum-abi.ps1`，然后分别运行 `dotnet run --project samples/Cultures -c Release -p:VitaVerify=exit` 和 `dotnet run --project tests/Globalization -c Release -p:VitaVerify=exit`，两者通过。再启动同一 Cultures 验证包五次，四任务并发、日期和文本测试、退出 0 均通过，未见地址或事件错误。tests/libraries.ps1 会拒绝托管入口后的上述错误，旧日志被拒绝、新日志通过。

## 本地 SDK 包验证

2026-12-17 从 a9fb522cc10 在 ports/vita 执行 `./eng/bundle.ps1 -Output "$pwd/artifacts/dist-abi"`。本地 NativeAOT_vita-11.0.1-dev.1-win-x64.zip 164495436 字节，SHA-256 为 `ECFF5AA0332E1FC53A7EA21D0DF716DF4A4CA9B9F8D012DE1076BC84EE8C3B23`。同目录安装脚本内嵌摘要一致。对比 ZIP 内的 vita-full、icuuc、compression、z、dotnetcrypto 和 full-ilc 与本次测试输入，SHA-256 一致。未覆盖系统工作负载，未发版。

`./tests/bundle.ps1 -Archive "$pwd/artifacts/dist-abi/NativeAOT_vita-11.0.1-dev.1-win-x64.zip"` 在临时目录完成安装和校验。dotnet new vita 只生成 Hello.csproj 与 Program.cs，dotnet publish 生成包含 eboot.bin 和 LiveArea 的 VPK。多项目、传递 NuGet、net11.0 和 netstandard2.1 实现选择通过，Rules 测试包仍有 NU5131。激活临时安装目录的 SDK，在 Hello 目录执行 `dotnet run -c Release -p:VitaVerify=52ce8745 "-p:Vita3KPath=$exe"`，NAOT00001 安装文件、托管入口及画面哈希均通过。
