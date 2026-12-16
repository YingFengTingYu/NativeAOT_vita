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
