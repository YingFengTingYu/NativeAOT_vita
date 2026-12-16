# Hello 验证记录

## 初始 ARM32 编译（历史复现，仅原型）

2026-12-16，Windows x64，PowerShell 7.7。运行 `./eng/setup.ps1` 和 `./eng/compile.ps1`。后者依照上游 [Test.CoreLib](https://github.com/dotnet/runtime/tree/ee358105ac01d75539f3b08a5afd8230664af4ff/src/coreclr/nativeaot/Test.CoreLib) 的自定义 system module 方式，生成 `artifacts/probe/Hello.o`。项目中没有引用 Linux ARM 的程序集或静态库。宿主 ILC 用 `--targetos linux` 选择 ARM ELF 写入器和 Unix 调用约定，`--targetarch arm` 选择 hard-float，未引入 Linux 系统调用。该阶段 ILC 尚无 Vita OS 枚举。

```powershell
$bin = '.tools/vitasdk/bin'
& "$bin/arm-vita-eabi-objdump.exe" -dr artifacts/probe/Hello.o
& "$bin/arm-vita-eabi-readelf.exe" -A artifacts/probe/Hello.o
```

- 确认导出 Thumb 函数 `__managed__Main`，可见 `Program.Main`、UTF-16 字面量和四个正反向 P/Invoke 辅助函数引用。对象头首字是 MethodTable，长度在 +4，字符数据在 +8。字符串来自 ILC 静态数据。
- 保留 `-O` 的 RyuJIT 优化，显式 `--noscan`。删掉后 ILC 在 ILScanner.Scan 中无条件索取 System.Buffer.BulkMoveWithWriteBarrier、类型转换等完整版助手并报错。当前 CoreLib 仅支撑无分配代码，不支持托管堆、异常处理、反射、线程或完整 BCL。未解析的方法或链接符号必须报错。
- [configurecompiler.cmake](https://github.com/dotnet/runtime/blob/ee358105ac01d75539f3b08a5afd8230664af4ff/eng/native/configurecompiler.cmake#L899-L917) 的 Unix ARM 默认 Thumb、ARMv7-A、VFPv3，softfp 需显式选择。VitaSDK 使用 Cortex-A9、Thumb-2、NEON、hard-float。ILC 的 ARM32 没有可配置的 `--instruction-set` 列表。[targetarm.h](https://github.com/dotnet/runtime/blob/ee358105ac01d75539f3b08a5afd8230664af4ff/src/coreclr/jit/targetarm.h#L14) 定义 USE_HELPERS_FOR_INT_DIV。
- 原始对象的 readelf -A 会报 LEB 错误。[ElfObjectWriter](https://github.com/dotnet/runtime/blob/ee358105ac01d75539f3b08a5afd8230664af4ff/src/coreclr/tools/Common/Compiler/ObjectWriter/ElfObjectWriter.cs#L616-L638) 写死 arm7tdmi/v4T，文件属性子段长度少了一个字节。不可凭这个标签判定实际指令。

## 软件除法

`./tests/divide.ps1` 通过。两个不透明输入使有符号和无符号 32 位除数无法常量折叠。ILC 首次要求 System.Math.DivInt32/DivUInt32，经 VitaSDK C 助手链接到 libgcc 的 __aeabi_idiv/__aeabi_uidiv，在原始托管对象、C 对象和部分链接结果中均未找到 SDIV/UDIV。测试里的 input 只用于保留变量，本步骤仅检查生成和链接，未执行。零除与有符号溢出触发 abort，无托管异常展开。ld 对 libgcc pr-support.o 缺少 .note.GNU-stack 有警告。

eng/arm.ps1 仅接受固定 ILC 的原始 hard-float 属性序列，修正 Tag_File 长度、CPU 名称、v7-A、Thumb-2、VFPv3、NEONv1，并对比 readelf 输出。该步骤只改 ELF 元数据和 thunk 对齐，不改指令。使用不同 ILC 时应重新核对。

## 链接最小复现

在与 libnx 相同的上游基线 81b3306e17ccc2f3f29c7ffa492fa03a46fca299 上，从 ports/vita 运行以下步骤。原型编译器阶段的记录保留用于对照。

```powershell
./eng/compile.ps1
./eng/link.ps1
.tools/vitasdk/bin/arm-vita-eabi-readelf.exe -rW artifacts/probe/Hello.elf
```

Hello 的 C# 代码负责绘制、提交帧缓冲、等待垂直同步和检测 START。VitaSDK 入口负责分配 2 MiB CDRAM、调用 __managed__Main 和核对单线程正反转换。C# 入口链接成功。按 vita.toolchain.cmake 保留 -Wl,-q 后，原版 11.0.1 ILC 在 vita-elf-create 报 Invalid relocation type 49，指向 R_ARM_THM_MOVW_PREL_NC/MOVT_PREL。省略 -q 会丢掉装载时所需的重定位，不能算通过。

## 源码 ILC 解决类型 49

使用上游 81b3306 的源码和 11.0.1 的宿主 ARM JIT。git diff v11.0.1 81b3306 -- src/coreclr/inc/jiteeversionguid.h src/coreclr/inc/corinfo.h src/coreclr/tools/Common/JitInterface/CorInfoTypes.cs 为空。

`./eng/setup.ps1` 从源码构建 ILC，`./eng/compile.ps1` 改用 `--targetos vita --targetarch arm`。仅对 Vita 禁用 CORJIT_FLAG_RELATIVE_CODE_RELOCS，交给 JIT 生成绝对 MOVW/MOVT，保留 -Wl,-q。ELF 写入器直接生成 v7-A、Thumb-2、VFPv3、NEONv1 和 VFP registers，修正 Tag_File 长度。已移除原型的 objcopy 属性替换。armel 负例在 ILC 目标解析阶段被拒绝。

`./eng/link.ps1` 通过。readelf -rW 可见 R_ARM_THM_MOVW_ABS_NC / MOVT_ABS，vita-elf-create 生成类型 0xfe04 且包含 .sce.rel 的 VELF，vita-make-fself -s 生成 eboot.bin。软件除法检查再次通过。此时尚未验证系统装载。

## 首个 VPK

在上述链接之后运行 `./eng/pack.ps1`，用 `tar.exe -tf artifacts/publish/Hello.vpk` 核对 6 个条目。包含 eboot.bin、sce_sys/param.sfo、128×128 图标、LiveArea 的背景、启动图和 template.xml。Title ID 默认为 NAOT00001。只确认打包，不据此宣称设备可启动。

## Cortex-A9 执行测试

```powershell
python -m pip install --only-binary=:all: --target .tools/python unicorn==2.1.4 pyelftools==0.32
$env:PYTHONPATH = "$pwd/.tools/python"
python tests/hello.py
```

2026-12-16，Python 3.15.2，以上测试通过。检查 VPK CRC、SFO 字段、PNG 尺寸和 SELF 段表，核对 __managedcode 与同次编译 ELF 字节一致。Unicorn 使用 Cortex-A9，在链接地址映射 VPK 中的 SELF 段，从 VitaSDK 的 C main 执行到 __managed__Main 和 Program.Main，C# 写出的 960×544 图像保存在 artifacts/probe/frame.png。测试双帧输入（无键、START）和内存分配失败、显示失败、手柄读取失败。只替代系统导入，未运行固件、模块启动、系统重定位或 Vita3K。不能用此结果推断已在设备上安装成功。

## 从模板发布

`./eng/corelib.ps1`、`./eng/private-cli.ps1`、`./eng/workload.ps1` 已接入 setup。激活后用 `dotnet new vita -o Hello` 在仓库外带空格的临时目录创建项目，仅生成 Hello.csproj 和 Program.cs。无参数 `dotnet publish` 生成 bin/Release/net11.0-vita/publish/Hello.vpk。带空格的 `-o` 自定义输出目录也通过。用同次 obj/Release/net11.0-vita/vita 下的 ELF 和发布的 VPK 重新执行 tests/hello.py，全部通过。只在 .tools/dotnet 下安装开发 workload，依赖源码树中的编译器、脚本和工具。

重复安装曾在私有 CLI 的 hostfxr.dll 被构建服务器占用时失败。改用 robocopy 增量复制固定版本组件，保留匹配文件。再次执行 private-cli.ps1 和 workload.ps1 成功。

## 首批 VitaSDK 绑定

运行 `./eng/bindings.ps1 -Check`，预处理 VitaSDK 头文件并在相应 stub 库中核对函数名，使用 Vita GCC 静态断言核对枚举宽度、结构大小和关键偏移。首轮检查发现 sceIoOpen 由 SceLibKernel 导出，读、写、关闭由 SceIofilemgr 导出，已按实测修正。运行 `./eng/bindings.ps1` 重新生成代码，`./eng/corelib.ps1` 更新开发用程序集。

`./tests/bindings.ps1` 通过。测试自动生成独立托管导出，强制 ILC 编译全部 21 个直接调用，检查未解析导入及链接后符号，再转成 SELF。设置上述 PYTHONPATH 后运行 `python tests/layout.py`，Cortex-A9 上 5 个托管结构的大小与关键偏移通过。Hello 改用生成的显示与手柄接口后，tests/hello.py 再次通过。尚未在设备上验证触控、音频、文件或 GXM 功能。

## SCE 重定位验证

最终使用 workload 发布的 Hello，tests/hello.py 先在原始地址运行，再按 VitaSDK sce-elf.h 的完整 RELA 记录把两个段分别装到 0x82000000 和 0x84000000，验证跨段 Thumb MOVW/MOVT 修正。两次从包内 SELF 执行到 START 退出得到逐字节相同的帧缓冲。三个故障分支也在重定位后通过。此测试仅覆盖本构建出现的重定位类型和未压缩 SELF，未执行系统加载器。

## 2026-12-16 发布回归

在 ports/vita 目录以新的 PowerShell 7.7 会话依次执行以下命令。安装脚本复跑成功，ILC 源码构建通过。全套回归还覆盖非法 Title ID 拒绝并确认新输出目录里没有 VPK。

```powershell
./eng/setup.ps1
. ./activate.ps1
dotnet publish ./samples/Hello -c Release -o ./artifacts/publish
# 首次执行测试先按 README 安装 Python 依赖
./tests/smoke.ps1
$env:PYTHONPATH = "$pwd/.tools/python"
python tests/hello.py samples/Hello/obj/Release/net11.0-vita/vita artifacts/publish/Hello.vpk
Get-FileHash ./artifacts/publish/Hello.vpk
```

本次 Hello.vpk 为 66,349 字节，SHA-256 为 `D5D07E019B4AFD9745D361CE4AE938908884E8B0083CF0BC67A72C77E080378E`。包内 eboot.bin 的 SHA-256 为 `9D41DCD70FA737A27ADC3B7EDFE1D60D938F388BEE6F3C2EF8F38E2AA0395C9D`。这些值用于识别本次本地产物。ZIP 条目包含时间戳，重新打包的散列可能不同。未提交 VPK、工具归档或测试二进制。

当前缺少配置好的 Vita3K 或真机实测结果。尚需验证安装、模块加载、设备显示和按键。完整 NativeAOT 的内存、线程、GC 和异常支持仍需独立移植，当前无分配引导路径不能用来验证这些能力。

## 发布指令检查

2026-12-16 的 ./tests/smoke.ps1 在含空格的临时目录通过，覆盖默认完整 CoreLib 的 Hello、Bootstrap 自定义输出、非法 ID、21 个导入、五个结构和除法。objdump 在完整托管符号表上的名称查找耗时较长，现用 objcopy 仅为反汇编构造临时副本，保留 ARM ELF 的 $a、$t、$d 映射。./tests/divide.ps1 额外用汇编器分别生成 ARM 和 Thumb 的 SDIV 与 UDIV，四个负例均拒绝。原对象仍用于读取架构属性、检查重定位和链接。

## 自定义资源

2026-12-16 执行 dotnet run --project samples/Devices -c Release -p:VitaVerify=exit -p:VitaIcon=$pwd/assets/icon0.png，样例已改为读回随包部署的 app0:data/hello.txt，首四字节 VITA 正确，返回 0。随后的 ./tests/assets.ps1 逐字节核对指定图标和含空格文件名的资源，验证 8 个非法或重复包路径会失败。自动化验证的 eboot 在 obj 下，普通发布不包含诊断包装。
