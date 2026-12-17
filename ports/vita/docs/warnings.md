# Vita NativeAOT 警告排查

## 2026-12-17 关闭不适用于 Vita 的 COM 类型描述器

Flipside 的完整 ILC 日志和 tests/References 的 XML 场景会触及 TypeDescriptor.NodeFor 的 COM 分支。固定版本源码的 TypeDescriptor.IsComObjectDescriptorSupported 默认开启。Vita 无 COM，full-ilc.ps1 使用该方法声明的 FeatureSwitchDefinition 将分支裁掉，其他类型描述和裁剪诊断保持原样。

在已激活此工作树的环境，Flipside 根目录执行 `dotnet publish platforms/Flipside.Vita -c Release`。可单独复现编译步骤，执行 `& "$env:VitaPortRoot/eng/full-ilc.ps1" platforms/Flipside.Vita/bin/Release/net11.0-vita/Flipside.Vita.dll "$pwd/artifacts/vita/NoCom.o" -ReferenceList platforms/Flipside.Vita/obj/Release/net11.0-vita/vita/runtime-references.txt`。相同回放程序集和引用清单原先有 TypeDescriptor.ComObjectType.get IL2026，新输出 51369694 字节且无此警告。完整链接与运行另测。
