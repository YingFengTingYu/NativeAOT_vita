# 托管依赖与标准库

在 ports/vita 下先用系统 PowerShell 执行 ./eng/setup.ps1。应用测试从此目录点载 . ./activate.ps1。所有模拟器测试需要独立的便携 Vita3K。

## 项目引用

2026-12-16 在 55249f44d92 用两个 net11.0-vita 项目复现。应用调用独立类库的方法，两个 DLL 均生成，但发布期间 ILC 报 IL1005 Failed to load assembly。手动补充类库后可以生成 ARM 对象。现在 MSBuild 将 ReferenceCopyLocalPaths 中的托管实现写到 obj 下的 vita/runtime-references.txt，publish 和 run 共用，ILC 用响应文件读取，以免超出 Windows 命令行长度。不会扫描旧 bin 产物。

dotnet run --project tests/References/App -c Release -p:VitaVerify=exit 在 Vita3K 报告 NAOT00013 managed-exit 0。独立 Game.dll 中的 Calculate 收到 37 后返回 42。这个阶段尚未覆盖标准库和包传递。

## 标准引用与运行库选择

2026-12-16 完整模式使用已安装的 Microsoft.NETCore.App.Ref 11.0.1 编译应用和 Vita.dll，包含框架源码生成器。eng/libraries.ps1 固定 Microsoft.NETCore.App.Runtime.NativeAOT.linux-arm 11.0.1 的包哈希，逐项读取 PE 头，只选 180 个 IL-only 库，拒绝预编译本机映像及 CoreLib、TypeLoader 和 Reflection.Execution 替换。原生运行时、这三个私有程序集和交叉 JIT 仍从本仓库构建。ILC 目标仍是 Vita。这个包从未用作 Vita 运行时包，未引入其中任何 Linux 本机库。独立 ZIP 只携带选出的托管 DLL。能编译不代表涉及系统调用的所有成员都能运行。

## 传递依赖

执行 ./tests/references.ps1 -Emulator。脚本在仓库外含空格的空目录、全新 NuGet 缓存，从源码打包两个普通 net11.0 类库，使用专用本地源还原 net11.0-vita 应用。App → Game 为 ProjectReference，Game → Rules → Bonus 为包依赖。核对三个运行时实现、普通 dotnet publish 和带验证的 dotnet run。2026-12-16 23:07 在 Vita3K 通过，NAOT00013 返回 0。复验当前版本请用脚本准备测试包，不要直接发布没有测试源的 App。

## 源生成 JSON、LINQ 与冻结对象堆

运行 ./eng/full-corelib.ps1、./eng/sdk-libs.ps1、./eng/system-native.ps1 和 ./eng/full-runtime.ps1 -ReuseRuntime，激活后执行 dotnet run --project samples/Json -c Release -p:VitaVerify=exit。第一次链接缺少加载器接口。静态 Vita 映像对动态加载显式返回 ENOTSUP 和线程本地错误。首次启动在 FrozenObjectSegment 构造函数遇到内存不足，Vita 不支持 Unix 的 PROT_NONE 预留。Vita CoreLib 现直接申请可读写的内存块，以 256 KiB 为初始段，仍以 64 KiB 递增使用。此处未放宽其他调用者的保护要求。

第二次启动报告 Reflection_InsufficientMetadata_EdbNeeded，缺少 JsonDerivedTypeAttribute[]。启用 ILC --scanreflection 并使用 JSON 源生成上下文。2026-12-16 23:08:47，Vita3K NAOT00014 通过中文字符串与数组的 JSON 序列化、反序列化、LINQ 求和和 JsonDocument 字段检查，managed-exit 0。不启用基于反射的默认 JSON 序列化器。静态发布禁用动态启动挂钩。
