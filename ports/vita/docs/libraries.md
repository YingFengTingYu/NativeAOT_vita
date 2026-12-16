# 托管依赖与标准库

在 ports/vita 下先用系统 PowerShell 执行 ./eng/setup.ps1。应用测试从此目录点载 . ./activate.ps1。所有模拟器测试需要独立的便携 Vita3K。

## 项目引用

2026-12-16 在 55249f44d92 用两个 net11.0-vita 项目复现。应用调用独立类库的方法，两个 DLL 均生成，但发布期间 ILC 报 IL1005 Failed to load assembly。手动补充类库后可以生成 ARM 对象。现在 MSBuild 将 ReferenceCopyLocalPaths 中的托管实现写到 obj 下的 vita/runtime-references.txt，publish 和 run 共用，ILC 用响应文件读取，以免超出 Windows 命令行长度。不会扫描旧 bin 产物。

dotnet run --project tests/References/App -c Release -p:VitaVerify=exit 在 Vita3K 报告 NAOT00013 managed-exit 0。独立 Game.dll 中的 Calculate 收到 37 后返回 42。这个阶段尚未覆盖标准库和包传递。

## 标准引用与运行库选择

2026-12-16 完整模式使用已安装的 Microsoft.NETCore.App.Ref 11.0.1 编译应用和 Vita.dll，包含框架源码生成器。eng/libraries.ps1 固定 Microsoft.NETCore.App.Runtime.NativeAOT.linux-arm 11.0.1 的包哈希，逐项读取 PE 头，只选 180 个 IL-only 库，拒绝预编译本机映像及 CoreLib、TypeLoader、Reflection.Execution 和 StackTraceMetadata 替换。原生运行时、这四个私有程序集和交叉 JIT 仍从本仓库构建。ILC 目标仍是 Vita。这个包从未用作 Vita 运行时包，未引入其中任何 Linux 本机库。独立 ZIP 只携带选出的托管 DLL。能编译不代表涉及系统调用的所有成员都能运行。

## 传递依赖

执行 ./tests/references.ps1 -Emulator。脚本在仓库外含空格的空目录、全新 NuGet 缓存，从源码打包两个普通 net11.0 类库，使用专用本地源还原 net11.0-vita 应用。App → Game 为 ProjectReference，Game → Rules → Bonus 为包依赖。核对三个运行时实现、普通 dotnet publish 和带验证的 dotnet run。2026-12-16 23:07 在 Vita3K 通过，NAOT00013 返回 0。复验当前版本请用脚本准备测试包，不要直接发布没有测试源的 App。

## 源生成 JSON、LINQ 与冻结对象堆

运行 ./eng/full-corelib.ps1、./eng/sdk-libs.ps1、./eng/system-native.ps1 和 ./eng/full-runtime.ps1 -ReuseRuntime，激活后执行 dotnet run --project samples/Json -c Release -p:VitaVerify=exit。第一次链接缺少加载器接口。静态 Vita 映像对动态加载显式返回 ENOTSUP 和线程本地错误。首次启动在 FrozenObjectSegment 构造函数遇到内存不足，Vita 不支持 Unix 的 PROT_NONE 预留。Vita CoreLib 现直接申请可读写的内存块，以 256 KiB 为初始段，仍以 64 KiB 递增使用。此处未放宽其他调用者的保护要求。

第二次启动报告 Reflection_InsufficientMetadata_EdbNeeded，缺少 JsonDerivedTypeAttribute[]。启用 ILC --scanreflection 并使用 JSON 源生成上下文。2026-12-16 23:08:47，Vita3K NAOT00014 通过中文字符串与数组的 JSON 序列化、反序列化、LINQ 求和和 JsonDocument 字段检查，managed-exit 0。不启用基于反射的默认 JSON 序列化器。静态发布禁用动态启动挂钩。

## 文件和控制台

2026-12-16 最小的 File.ReadAllBytes("app0:sce_sys/param.sfo") 起初缺少 19 个 System.Native 入口。VitaSDK newlib 提供文件描述符、定位读写与目录接口，使用上游 pal_errno.c 做 errno 映射。System.IO 的逻辑根为 /，app0: 和 ux0: 可显式指定，未指定设备的路径从 app0: 开始。Unix 权限、链接、文件锁、预分配及交互终端能力有限。Console.Out 和 Console.Error 输出到调试日志。Guid.NewGuid 使用 Vita 内核随机数。

运行 ./eng/system-native.ps1 和 ./eng/full-runtime.ps1 -ReuseRuntime，激活后 dotnet run --project samples/Files -c Release -p:VitaVerify=exit。2026-12-16 23:09:41 的 Vita3K NAOT00015 日志包含 Vita standard output、Vita standard error、Vita files OK、managed-exit 0。验证读取 SFO、创建随机存档目录、写入、追加、读取、Seek、枚举、删除、缺失文件异常和清理。模拟器的 0x80010002 包含预期的缺失路径探测。

## 本地第三方包

在含有 WindEngine 0.1.0-dev.95 及其托管依赖的本地 NuGet 源上执行 dotnet run --project tests/WindPackage -c Release -p:VitaVerify=exit "-p:RestoreSources=$HOME/.nuget/packages"。使用其他本地源时替换最后的路径。源码 SDK 自带的 NuGet.Config 默认清空外部源，普通项目遵循项目所在目录的 NuGet.Config。

起初 PNG 解码缺 SystemNative_Realloc，补上 newlib realloc 和 calloc。2026-12-16 23:12:23，Vita3K NAOT00017 返回 0，StbImageSharp 用 System.IO 从 app0: 读取并解码 128×128 PNG，WindEngine.Graphics.Drawing.Color 核对首像素。此测试不包含 WindEngine 渲染后端或完整游戏。未修改引擎仓库。

## System.Net.Sockets

运行 ./eng/system-native.ps1 和 ./eng/full-runtime.ps1 -ReuseRuntime，激活后 dotnet run --project samples/Sockets -c Release -p:VitaVerify=exit。复用上游 Unix 地址、选项、收发及错误转换，VitaSDK newlib 使用 IPv4。未实现的地址族和协议选项报告不支持。Vita 没有 FIONREAD，按需用非消费式 MSG_PEEK 查询数据。初次运行在 SocketAsyncEngine 收到 ENOSYS，接入 poll 和按方向重新激活的事件注册表，关闭描述符前撤销注册。参考 libnx 的就绪通知做法。

2026-12-16 23:18:41 在 Vita3K NAOT00016 核对线程池客户端与主线程服务端的 TCP 37 → 42 往返、UDP 数据报 81、ConnectAsync、AcceptAsync 和 8 轮延迟发送与异步接收。Vita3K 报 managed-exit 0。首次异步连接时模拟器在连接过程中返回 SceNet EWOULDBLOCK，按 Unix 的等待连接约定映射为 EINPROGRESS。日志里的 0x80410123 是非阻塞等待，sceNetCtlInit 仍标为 Stub。测试仅用 127.0.0.1，不覆盖远端网络、IPv6、Unix 域套接字或 TLS。

## HTTP 和文件扩展

./eng/system-native.ps1 和 ./eng/full-runtime.ps1 -ReuseRuntime 后执行 dotnet run --project samples/Http -c Release -p:VitaVerify=exit。等待连接用 TcpListener，HttpClient 使用关闭代理的 SocketsHttpHandler。地址由监听器在 127.0.0.1 自动选择端口，服务端只在路径与方法匹配时返回正确正文。2026-12-16 23:21:07 Vita3K NAOT00018 报 HTTP loopback OK 和 managed-exit 0。此项只验证 HTTP/1.1。网络接口信息使用 SceNetCtl 查询默认 IPv4 连接，无法订阅 Unix 路由通知。文件向量 I/O 逐段调用 newlib，短传输时停止，不承诺跨段原子性。memfd 和 POSIX 共享内存不可用。文件映射支持范围见下文。

## 压缩和 ZIP

./eng/compression.ps1 使用同一固定提交中的 zlib-ng、Brotli、Zstandard 和 .NET pal_zlib.c，经 VitaSDK ARMv7-A 工具链编译静态归档。ILC 直接绑定压缩导入，链接时按需提取成员，不依赖动态加载。运行 dotnet run --project samples/Compression -c Release -p:VitaVerify=exit。2026-12-16 23:23:27，Vita3K NAOT00019 用含中文的 70,009 字节数据验证 Deflate、GZip、Brotli、Zstandard 的压缩和解压结果逐字节相同。压缩后长度分别为 693、711、49、28。ZipArchive 创建、按路径读取和核对成员内容通过，进程返回 0。

## 加密和证书

./eng/crypto.ps1 从 VitaSDK 的 packages-snapshot-20261216.93.1 取 openssl-1.1.1-1.1.1.r24282.g0a851f7-2，按官方包数据库的 SHA-256 校验后，用 VitaSDK 编译同一 runtime 提交中的 OpenSSL PAL，静态链接。许可证随包提供，见 [OpenSSL 和 SSLeay 声明](OpenSSL-LICENSE.txt)。This product includes software developed by the OpenSSL Project for use in the OpenSSL Toolkit (http://www.openssl.org/). This product includes cryptographic software written by Eric Young (eay@cryptsoft.com). This product includes software written by Tim Hudson (tjh@cryptsoft.com).

执行 dotnet run --project samples/Crypto -c Release -p:VitaVerify=exit。2026-12-16 23:29:12 Vita3K NAOT00020 验证 abc 的 SHA-256 已知答案、P-256 ECDSA 签名验签、带 IP 地址扩展的 X.509 自签名证书，返回 0。VitaSDK 当前这份 OpenSSL 1.1.1 仅用于兼容性实验和本地测试。未提供系统根证书集合，不应将此组合用于生产或不受信任的网络。

## NuGet 引用与实现分离

2026-12-16 23:34:53 再次运行 ./tests/references.ps1 -Emulator。现在 Rules 包同时提供 ref/net11.0 和 lib/net11.0，脚本检查 ILC 得到 lib 实现。私有 CLI 复制系统已安装的 NETStandard.Library.Ref 2.1.0，实测 Bonus 使用 lib/netstandard2.1。若宿主没有这个可选引用包，离线夹具仍用 net11.0 构建 Bonus 并在日志中明确显示实际框架。Vita3K 执行完整依赖链并返回 0。

## 每个应用的主目录

首次创建 TLS 服务端上下文时遇到 PersistedFiles_NoHomeDirectory。SDK 自动将经验证的 VitaTitleId 编入应用。Vita 没有 Unix 账户数据库，本地用户的主目录映射为 /ux0:/data/<VitaTitleId>，供用户数据和证书存储使用。相同 ID 共享路径，这个约定没有提供权限隔离。GetFolderPath 的目录存在性检查经新接入的 newlib access 处理。应用可以用 Environment.GetFolderPath(Environment.SpecialFolder.UserProfile, Environment.SpecialFolderOption.Create) 获取并创建目录。

./eng/system-native.ps1 和 ./eng/full-runtime.ps1 -ReuseRuntime 后重新运行 Files。2026-12-16 23:36:32 Vita3K NAOT00015 核对目录为 /ux0:/data/NAOT00015，并在其中完成文件往返与清理，返回 0。

## Unix 指令地址查询

2026-12-16 起初 HTTPS 的受信请求成功，但不受信连接抛出 ArgumentNullException(bytes)。从异常保存的 ARM 指令地址做 addr2line 还原，定位到 ExceptionDispatchInfo.SetCurrentStackTrace → StackFrame → RuntimeAugments.TryGetFullPathToApplicationModule。Unix 端的 RhGetModuleFileName 传入指令指针，旧 Vita 实现只接受模块基址。现按内核返回的已加载段范围匹配。23:38:53 同一程序在未信任 CA 时获得预期 AuthenticationException，托管入口返回 0。最小独立回归在 samples/Exceptions，以 SetCurrentStackTrace 记录异常后重新抛出并核对实例。仍未开启带符号的完整堆栈跟踪。

## HTTPS 回环和拒绝未受信的证书

运行 dotnet run --project samples/Https -c Release -p:VitaVerify=exit。测试在 Vita3K 内生成私有 CA，签发含 127.0.0.1 的临时服务端证书。SslStream 和 HttpClient 通过 IPv4 回环协商 TLS 1.2。仅信任测试根证书，禁用吊销和在线证书下载，验证回调只接受 SslPolicyErrors.None。首次请求必须收到正文 42。第二次清空受信列表，要求客户端抛出认证异常，证书链明确报告 PartialChain 或 UntrustedRoot，并且服务端没有收到有效 HTTP 请求。

2026-12-16 23:40:45 加强错误断言后的 VPK 在单独便携实例运行，核对安装的 eboot.bin 和本轮日志，NAOT00021 输出 HTTPS loopback OK、Untrusted CA rejected PartialChain、managed-exit 0。未测试互联网、公共 CA 或真实设备。

## 普通项目引用和离线还原

额外把普通 net11.0 类库 Levels 作为 Game 的项目引用后，空缓存还原出现 NU1101。触发它的是普通 SDK 的传递框架探测，即使类库完全不使用 WindowsDesktop 或 AspNetCore 也会请求两个引用包。私有 CLI 现在从宿主 SDK 复制已安装的对应 11.0.1 引用包，仍然只让应用实际引用的运行库实现进入 ILC。未引入桌面或 ASP.NET 运行时。

2026-12-16 23:46:29 多项目扩展复现通过。调用链为 App → Game → Levels 和 Game → Rules → Bonus，其中 Levels 使用 LINQ to XML、源生成正则、BinaryPrimitives 和 Vector2 读取关卡编号。空包缓存、专用本地包源和带空格路径下 dotnet publish 成功，随后 Vita3K NAOT00013 返回 0。保留 TypeDescriptor 的 IL2026 裁剪警告，不覆盖 COM。复验可执行 ./tests/references.ps1 -Emulator。

## 最终复验

2026-12-16 运行 ./eng/setup.ps1、./eng/bundle.ps1，再按[独立安装验证](bundle.md)运行附带模拟器参数的 ./tests/bundle.ps1。全新的 CLI 和缓存通过 14 个 Vita3K 测试。tests/references.ps1 同时核对 project.assets.json 的 ref 和 lib 条目及 ILC 清单。样例参数 37 和 293 分别得到 42 和 298，覆盖多字节转换。使用本机 WindEngine 包的附加测试另在源码 SDK 通过。原有 9 个 Vita3K 应用、资源、2,310 个导入和 4,542 项 ABI 断言通过。当前 FullHeap 在两个装载地址各运行 132 次数组分配辅助调用。

保留三种警告供定位。测试夹具 Rules 同时打包编译引用和实现，NuGet 对自动生成的 nuspec 缺少显式 references 组发出 NU5131。实际使用的两个文件和两种资产选择都有断言。XML 依赖经 TypeDescriptor 触及 COM 类型描述器，ILC 发出 IL2026，当前只覆盖样例中的 XML 路径。链接仍有 CLR 内部和 VitaSDK 枚举宽度不同的警告。尚未穷举标准库或 NuGet 包，未提供通用动态代码、桌面原生依赖、IPv6、互联网 TLS 信任配置或完整引擎后端。

## 存档替换和文件身份

2026-12-17。旧版在 File.Move(temp, slot, true) 处缺少 SystemNative_CopyFile 和 SystemNative_Link。复制循环支持短写和 EINTR，遇到提前 EOF 会报告错误。Vita 文件系统没有硬链接，Link 返回 EOPNOTSUPP 使 Unix CoreLib 使用受支持的独占创建加复制。第一次复验发现不同文件的 stat 设备号和 inode 会相同，File.Move 在未允许覆盖时也覆盖了目标，测试返回 3。Vita 专用分支改用规范化的设备路径并按大小写不敏感的文件名判断。新逻辑同时识别 ux0:folder 和 ux0:/folder，限制 .. 跳过设备根。没有给 Vita 赋予硬链接语义。

在 ports/vita 运行 ./eng/full-corelib.ps1、./eng/sdk-libs.ps1、./eng/system-native.ps1、./eng/full-runtime.ps1 -ReuseRuntime，点载 . ./activate.ps1 后执行 dotnet run --project samples/Saves -c Release -p:VitaVerify=exit。00:06:15 Vita3K NAOT00022 校验 32,779 字节异步写入与复制结果、独占创建、移动冲突、覆盖移动和 File.Replace 旧数据备份，通过并返回 0。只验证正常运行时的结果，未验证断电原子性。

## 进程、环境和可写目录

同上一节编译并运行 dotnet run --project samples/Storage -c Release -p:VitaVerify=exit。启用上游 pal_environment.c 的 newlib 环境读取和枚举。Environment.ProcessId 查询 sceKernelGetProcessId，额外提供内核线程 ID 和 NativeMemory.AlignedRealloc。未设置 TMPDIR 时，Path.GetTempPath 在当前标题主目录下按需创建 tmp。临时文件使用 mkstemps，newlib mkdtemp 曾报 ENOSYS，改用 Vita 内核随机数和独占 mkdir。托管当前目录按进程保存，独立于 native 的设备目录。新建及切换目录后，包含设备名的路径仍指向指定设备。

存储时间使用 utimes 和 futimens。DriveInfo("/ux0:/") 直接调用 sceAppMgrGetDevInfo，旧 statvfs 探测失败。2026-12-17 00:09:24 Vita3K NAOT00023 对环境增删与枚举、对齐内存保留数据、临时文件、临时子目录、相对读写、路径及句柄时间戳、清理和非零剩余容量验证通过。Vita3K 将 sceKernelGetProcessId 标为 Stub 并返回 1。未验证真机 PID、亚秒时间精度或其它挂载设备。

## 托管异常堆栈

只开启 StackTrace.IsSupported 后诊断样例返回 1，仅有 eboot 基址偏移。改为从固定 runtime 提交直接构建 System.Private.StackTraceMetadata 并完成库初始化，ILC 生成 frames 数据。执行 ./eng/full-corelib.ps1 和 ./eng/sdk-libs.ps1 后，激活 SDK，执行 dotnet run --project samples/Diagnostics -c Release -p:VitaVerify=exit。2026-12-17 00:12:34 Vita3K NAOT00024 显示 RaiseSaveError 方法，StackTrace(e, false) 有两帧，返回 0。没有包含源码行号和调试器，裁剪、内联和方法折叠仍可能影响可见帧。

## 匿名管道

执行 ./eng/system-native.ps1 和 ./eng/full-runtime.ps1 -ReuseRuntime 后，激活并执行 dotnet run --project samples/Pipes -c Release -p:VitaVerify=exit。第一轮 AnonymousPipeServerStream 创建成功，客户端在 PipeStream.ValidateHandleIsPipe 收到 UnauthorizedAccessException。newlib 的 fstat 无法识别消息管道，改为跟踪 pipe 和 dup 产生的端点并在 close 之前删除记录。普通文件仍交给 fstat 处理。2026-12-17 00:14:29 Vita3K NAOT00025 通过真实 newlib 管道从 Task.Run 写入，在客户端 ReadExactly 并逐字节核对。没有提供命名管道和跨进程继承，不能设置内核管道容量。

## 设备时间和 IANA 时区

运行 ./eng/zones.ps1、./eng/full-corelib.ps1、./eng/sdk-libs.ps1、./eng/system-native.ps1 和 ./eng/full-runtime.ps1 -ReuseRuntime。激活后执行 dotnet run --project samples/Zones -c Release -p:VitaVerify=exit。未设置 TZ 时由 Vita RTC 的同一时刻 UTC 和本地刻度取得当前分钟偏移。未能读取时使用 UTC。设备偏移本身没有历史或夏令时规则，当前偏移改变后需要 TimeZoneInfo.ClearCachedData()。

可在应用属性组开启 <VitaTimeZones>true</VitaTimeZones>。构建从按 SHA-256 固定的 PyPI tzdata 2026.2 读取 TZif 数据、zone.tab 和许可文件。独立 SDK 已包含它们，按需随应用安装到 app0:/usr/share/zoneinfo。支持 TimeZoneInfo.FindSystemTimeZoneById 和 TZ 环境变量。2026-12-17 00:16:51 Vita3K NAOT00026 核对实际设备偏移 UTC+08:00、上海 +8、纽约冬季 -5 和夏季 -4，以及 TZ=Asia/Shanghai 后的本地时间转换，返回 0。这项支持没有启用 ICU。

## 同一进程的区域锁

在上面的原生重建步骤后执行 dotnet run --project samples/Locks -c Release -p:VitaVerify=exit。Vita 在同一进程的 System.Native 层跟踪打开路径和字节范围，读锁可共享，写锁与重叠的其他句柄锁冲突。支持部分解锁、长度 0 到文件末尾、重命名后的路径跟随和关闭句柄释放。适用于通过 PAL 打开的常规文件，不能对外部进程、直接调用 VitaSDK 的 I/O 或不主动加锁的读写提供约束。文件名按 ASCII 大小写匹配，无法识别所有挂载别名。没有声称支持内核 flock 或完整 FileShare 语义。2026-12-17 00:19:31 Vita3K NAOT00027 双句柄验证相邻不冲突、区间冲突、切分后两边继续受保护、句柄关闭后重新加锁成功，返回 0。

## 文件监听

执行 ./eng/system-native.ps1 和 ./eng/full-runtime.ps1 -ReuseRuntime 后，激活并运行 dotnet run --project samples/Watch -c Release -p:VitaVerify=exit。2026-12-17 00:21:49，Vita3K NAOT00028 的 FileSystemWatcher 收到 a.txt 创建、追加、a.txt 改名为 b.txt 和 b.txt 删除四类通知，校验名称后返回 0。按 .NET Unix 实现要求，将应用文件适配层的成功操作编码为 inotify 事件记录，使用 newlib 管道唤醒读取线程。队列上限 16 KiB，容量不足会发送溢出通知。只覆盖本进程经 System.Native 产生的事件，不能检测其他进程、存储卡外部变更或直接调用原生文件接口的操作。

## 只读与私有文件视图

在 ports/vita 执行 ./eng/system-native.ps1、./eng/full-runtime.ps1 -ReuseRuntime、. ./activate.ps1 和 dotnet run --project samples/Views -c Release -p:VitaVerify=exit。2026-12-17 00:36:25，Vita3K NAOT00031 从 4109 字节处读取 7919 字节并逐字节比较，在偏移 8195 的私有视图上写入、Flush、重新读回，再比较整个原文件，均符合预期，返回 0。

Vita 没有按需分页的文件 mmap。MemoryMappedFile 对常规文件的 Read 和 CopyOnWrite 视图在创建时复制这段内容，销毁后释放内存块。按视图长度计入原生内存预算。读取大资源请使用小视图或流。其他句柄事后修改文件不会更新已有视图，没有内核只读保护、共享写入、具名映射或执行权限。

## 联网 DNS 探针

在可联网的测试环境单独执行 dotnet run --project samples/DnsProbe -c Release -p:VitaVerify=exit。此示例主动查询 example.com，不在离线套件里运行。2026-12-17 00:26:52，Vita3K NAOT00030 的 Dns.GetHostAddressesAsync 在超时前返回 IPv4 地址 198.18.0.94，验证地址族和非空结果后退出 0。该地址可能来自本地代理。这里只验证了当前网络环境的名字解析，不能由此推断公共服务器直连、IPv6 或公开 HTTPS 的证书信任。

## 可选的区域设置与 Unicode

在应用 csproj 的 PropertyGroup 写入 `<InvariantGlobalization>false</InvariantGlobalization>`。默认不链接 ICU。可与 VitaTimeZones 独立选择。源码构建在 ports/vita 执行 ./eng/icu.ps1，或使用包含此步骤的 ./eng/setup.ps1。激活后执行 dotnet run --project samples/Cultures -c Release -p:VitaVerify=exit。

VitaSDK 包 icu4c-73.2-1-vita 的库缺少 ubrk 和 usearch 接口。脚本固定包和上游 73.2 源码的 SHA-256，以 Cortex-A9 参数构建 common 和 i18n，静态编译本仓库的 System.Globalization.Native。将 SDK 的小端资源合成 CmnD 数据，与应用一起链接。ICU 数据约 32 MB，示例验证包的 eboot.bin 为 36,670,376 字节。包内包含 licenses/icu.txt。应用应预留原生内存。

首次启动在 std::call_once 抛出 system_error，abort 调用栈指向 ICU 的 umtx_init，nm 显示 pthread_once 等弱引用未解析。现在链接 ICU 时引入 VitaSDK 的 pthread 实现并由链接器回收未用节。2026-12-17 00:39:18，Vita3K NAOT00029 上 4 个 Task.Run 首次使用土耳其语大写成功。中文日期为 2026年12月17日星期四，德语小数格式与反解析、Unicode NFC、去重音比较和 IDN 转 ASCII 均通过，退出 0。这些检查没有验证设备语言自动选择、字体或屏幕排版。

## libnx 对照

2026-12-17 只读核对 [libnx d34f1d9b41a](https://github.com/YingFengTingYu/NativeAOT_libnx/tree/d34f1d9b41a/ports/libnx) 源码与本机 preview3 SDK。未重跑 Switch。两库并列放置时从 Vita 仓库根执行下列命令。

```powershell
./ports/vita/tests/bcl-exports.ps1 -LibnxList ../NativeAOT_libnx/artifacts/libnx/preview3/sdk/runtime/directpinvoke.txt
```

按 entrypoints.c 的 277 个不同 SystemNative_* 名称取交集，Vita 的 vita-full.a 命中 200，libnx 命中 177。这 177 个名称都能在 Vita 找到。libnx 的 directpinvoke.txt 包含 180 个 SystemNative_* 名称，与本地 libSystem.Native.a 的 ar 符号索引一致。另三个名称是 GetFileSystemType、LibnxGetCurrentIpv4Config 和 LibnxQuiesceSocketEvents。仅统计同名入口，包含会返回不支持的实现。未计纯托管功能、加密、ICU 或压缩，也没有将其他操作系统专用入口视为 Vita 的功能要求。

| 功能 | Vita 证据 | libnx 源码和本地 SDK |
|---|---|---|
| 文件与存档 | 已验复制、改名、覆盖、替换和备份 | pal_libnx_io.c 有读取、写入、复制和改名，硬链接不支持。未复验覆盖和备份语义 |
| 临时路径与时间 | 临时文件和目录、时间戳及空间查询已验 | 未找到 MksTemps、MkdTemp、UTimensat、FUTimens、GetSpaceInfoForMountPoint |
| 匿名管道、进程内文件锁与监听 | 已验样例，见各节限制 | 未找到 Pipe、LockFileRegion 和 INotify 系列入口 |
| 文件视图 | 只读和私有快照 | pal_libnx.c 的 MMap 仅接受匿名私有映射 |
| 区域和时区 | 可选 ICU 73.2 与 TZif 规则，默认均关闭 | SDK 声明固定区域设置，未找到同类时区数据打包步骤 |
| 压缩 | 四种编解码及 ZIP 已验 | 包含 Compression.Native、zlib、Brotli 与 Zstandard 库 |
| 网络与加密 | IPv4 回环、摘要、签名和本地 TLS 证书正反例已验，DNS 单独测 | 有 socket、IPv4 配置和事件适配，Libnx 加密库提供摘要和随机数，未见完整 TLS 后端 |

在 ports/vita 执行 ./tests/libraries.ps1 可复测离线用例。每轮先匹配新生成的运行标记、已安装 eboot.bin 哈希和托管返回值，再核对各功能输出。

## 时间戳变更通知回归

在原 Watch 示例中先创建 timestamp.txt 并开启监听，只调用 File.SetLastWriteTimeUtc。2026-12-17 00:41:58 Vita3K 复现等待 3 秒超时并退出 6。旧版合并 IN_ATTRIB 和 IN_MODIFY，使 .NET FileSystemWatcher 的单事件分派无法匹配。文件名和文件句柄的时间戳设置成功后现仅发送 IN_ATTRIB。执行 ./eng/system-native.ps1、./eng/full-runtime.ps1 -ReuseRuntime 并激活后用 dotnet run --project samples/Watch -c Release -p:VitaVerify=exit 复测。00:42:32 时间戳、创建、内容修改、改名、删除五项均已收到，退出 0。

## 共享可写视图反例

2026-12-17 00:42:51，dotnet run --project samples/Views -c Release -p:VitaVerify=exit 在 Vita3K NAOT00031 额外确认 ReadWrite 文件可以打开，但请求共享可写视图会抛出 IOException。若意外返回有效视图，样例会退出 5。离线套件同时要求此处的失败证据和 Watch 的时间戳事件。

## 长回放的入口和超时

在 app 项目里设置 VitaVerifyTimeoutSeconds，默认为 60，可选范围 1 到 3600 秒。长回放可以使用 dotnet run -c Release -p:VitaVerify=exit -p:VitaVerifyTimeoutSeconds=900。退出模式只包装托管入口和退出，避免给每次翻页增加 960×544 个像素的校验开销。独立帧哈希模式继续检查实际提交的显示内容。入口记录即使移出日志尾 400 行也会按当次随机标记保留，仍需通过安装后二进制哈希和预期退出或画面校验。

2026-12-17 01:12 激活后执行 dotnet run --project samples/Hello -c Release -p:VitaVerify=52ce8745 和 dotnet run --project samples/Devices -c Release -p:VitaVerify=exit -p:VitaVerifyTimeoutSeconds=180，Vita3K 分别通过帧校验和退出码 0。

## ARM32 委托回调

Flipside 的 ZstdSharp 反向委托入口在链接期引用 RhGetCurrentThunkContext。01:15 确认 ARM32 RhCommonStub 向 RhpGetThunkData 返回的地址写入上下文，补入与运行时一致的线程局部存储。最小复现 tests/Delegate 直接把两个捕获不同常数的委托经 Marshal.GetFunctionPointerForDelegate 转为函数指针，又暴露 7 个缺少的跳板池符号。Vita 用 SELF 重定位的 Thumb-2 只读跳板和独立可写数据页，避免运行时生成可执行代码。每个块 256 项，最多 8 块，耗尽报告 E_OUTOFMEMORY。托管池回收单个槽位，块在进程内保留。

在 ports/vita 执行 ./eng/full-runtime.ps1 -ReuseRuntime、. ./activate.ps1 和 dotnet run --project tests/Delegate -c Release -p:VitaVerify=exit。01:17:37，Vita3K NAOT00033 主线程和 Task.Run 工作线程各调用 128 次，求和分别为 8512 和 10304，返回 0。未覆盖无托管线程上下文的外部系统线程。

### 控制 newlib 的独立堆

Full 项目可传 `dotnet publish -p:VitaNativeHeapMiB=64`，范围 1 到 256 MiB。省略时使用 VitaSDK 默认值。用 `arm-vita-eabi-nm <app>.elf` 检查 `_newlib_heap_size_user`。此设置影响 malloc 和 NativeMemory，不替代托管 GC 分段与上限。用 Flipside 的 16 MiB 验证构建时，Vita3K 的 NativeResidentBuffer 在读常驻字体时抛出了 OutOfMemoryException。默认堆下游戏能播放开场，但大图集分配遇到 0x80024302。需要同时预算常驻字体、GC 和图形内存。

### GXM 显示队列

`./eng/sdk-libs.ps1`。调用 `GxmDisplayQueue.Configure(ref init)` 后初始化 GXM，双缓冲时用 `GxmDisplayQueue.Present(previous, next, frame)`，检查返回值。仅支持单提交线程，逐帧等待队列完成。SceGxm 启动的系统线程没有托管 TLS，因此由工具链内置原生回调执行显示和等待。WindEngine 的 tests/VitaGxm 在 Vita3K 下验证五个像素和 managed-exit 0。直接调用 sceDisplaySetFrameBuf 的旧版本长跑时宿主私有内存超过 2.7 GB 后异常退出。
