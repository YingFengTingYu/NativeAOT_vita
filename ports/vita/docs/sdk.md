# VitaSDK 用户态接口

基线为 setup.ps1 固定的 20261207.996.1。以当前 ARM 配置在 C 模式可见的 psp2/**/*.h 及其引入的 psp2common/**/*.h 为范围，排除 psp2kern、第三方库和仅在 stub 中出现的未声明符号。维护者在 ports/vita 下执行以下命令。

```powershell
python -m pip install --only-binary=:all: --target .tools/python libclang==18.1.1
$env:PYTHONPATH = "$pwd/.tools/python"
. ./eng/arm.ps1
python bindings/generate.py --check
./tests/sdk-link.ps1
```

更新生成文件去掉 --check。生成器检查头文件覆盖和实际导出。清单 [sdk.tsv](../bindings/sdk.tsv) 同时记录头文件、导入库和真实入口。96 个库中有些要求加载额外系统模块，或受权限和固件版本限制。检查链接不会加载它们。

2026-12-16 共解析 144 个用户态头、28 个共享头、2,309 个不同函数和一个全局变量。2,273 个直接入口、30 个头文件内定义的 C 桥、6 个可变参数函数的固定字符串桥、1 个 ScePaf 的变量地址桥。字符串桥以 %s 格式传递消息，需自行在 C# 格式化，不提供 C 省略号调用。双重导出的 __stack_chk_fail、strncat 和 strncpy_s 取用户态库。六个首批头文件分别有 display 24、ctrl 24、touch 8、audioout 16、io/fcntl 32、gxm 225 个函数。

### 导入表空间复现

tests/sdk-link.ps1 将真实符号地址写入同一张表，防止链接器丢弃。去掉链接选项 --defsym=__sce_headroom=0x10000 时，全量 ELF 可链接但 Windows vita-elf-create 返回 0xc0000374。按清单顺序把表截到 2,306 个函数成功，2,307 个失败，两个半包和单独变量都成功。arm-vita-eabi-ld --verbose 显示当前 VitaSDK 的脚本在数据段对齐前支持 __sce_headroom。为 SCE 元数据增加 64 KiB 空间后，全量 ELF 的第二个 LOAD 从 0x81010000 移到 0x81020000，2,310 个 C 引用在同一 ELF 内完成 vita-elf-create 和 vita-make-fself。该程序只供链接检查。

## 托管调用

默认完整库的 Vita.Native 使用真实头文件名称、枚举、指针、非托管函数指针和内联数组。带指针的代码需要 unsafe。C 的 char * 以 byte* 传入，调用者须保持缓冲区有效并处理 NUL 终止。opaque 类型仅供指针引用。Display 和 Controller 两个托管助手共享的字段保留原有名称。Bootstrap 仍只支持 bindings/api.tsv 的 21 个入口。

从系统 SDK 执行 ./eng/sdk-libs.ps1，再执行 ./tests/sdk-imports.ps1。SceLibc 归档原本会抢先解析 GCC 的异常展开符号，导致 __aeabi_unwind_cpp_pr0 与 _Unwind_Resume 重复定义。如今只取头文件实际使用的 strncat 和 strncpy_s 两个成员。2026-12-16 测试用 C# 编译全部签名，发布 VPK 后逐项核对，ILC 对象中 2,310 个未定义入口与 ELF 的 2,310 个已定义入口全部命中。最初用常量选择器产生的 VPK 一个导入也未保留，已改为按运行参数分支，并强制检查两阶段符号。全量调用探针只用来检查链接，请勿部署。实际运行的 Hello 在换用新绑定后仍得到 52ce8745。

## ARM32 布局验收

运行 ./tests/sdk-abi.ps1。只做 GCC 侧检查可加 -NativeOnly。2026-12-16 编译通过 577 个有定义的记录的大小和对齐，字段偏移（除 GCC 不公开的 va_list 内部成员），具名枚举宽度及 3,556 个枚举值的断言。GCC 初始化 48 个位域得到的 .vita_bits 原始字节也与 libclang 一致。

同一脚本将 tests/Abi 作为完整库应用发布并用 Vita3K 执行。托管侧共 4,542 项生成检查，包含 577 个大小、577 个嵌套对齐、2,670 个偏移、382 个枚举宽度、位域读写和逐字节核对。编译器可折叠常量检查。程序返回第一个失败序号，查 tests/Abi/checks.tsv。首次加入对齐时返回 1272，对应 SceFiber。它包含显式 8 字节对齐的字节数组，单独 Pack 只能降低上限。生成器按需叠放无托管引用的对齐字段后复测返回 0。未定义类型仅用作指针目标，零长尾数组仅提供偏移常量。

## 宏和外设

[宏清单](../bindings/macros.tsv) 列出 509 个定义。生成 297 个常量、19 个 RTC 等函数别名和 8 个对齐及文件类型助手。172 个头保护、3 个编译器属性和 10 个 C 诊断宏保留在清单中，不投射成 C#。2026-12-16 运行 python bindings/generate.py --check 和 ./eng/corelib.ps1 均成功。

在激活的 CLI 执行 dotnet run --project samples/Devices -c Release -p:VitaVerify=exit，Vita3K 返回 0。核对音频解码对齐宏、文件类型宏、app0:sce_sys/param.sfo 的前四字节、按键轮询、前触控板范围及采样、48 kHz 双声道静音缓冲区输出、GXM 初始化、同步对象创建销毁和关闭。验证范围仅限这些实际调用，未检查可听音频、真实触摸和按键事件、GPU 绘图或真机。模拟器继续报告 _sceKernelGetThreadInfo 为 STUB。

### 防止标准库符号被覆盖

2026-12-16 复测普通 Hello.vpk 时，Vita3K 曾报告 Unimplemented getenv。用 arm-vita-eabi-objdump -t 检查 Hello.elf，发现全量库列表中的 SceLibMonoBridge 导出了同名函数。构建改为仅提取该库头文件所需的 7 个 pss 接口及 SceLibc 的 2 个成员。./tests/sdk-imports.ps1 同时核对全部 2,310 个引用并拒绝导入 getenv。复测 Hello 的 getenv 位于本地 .text，ELF 无 SceLibMonoBridge 导入段，普通 VPK 安装后 eboot.bin 哈希一致，SDL 启动日志已无 getenv 告警。模拟器仍提示 _sceKernelGetThreadInfo 为 STUB。
