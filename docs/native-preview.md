# 四端开发预览

SwiftUI、Jetpack Compose、WinUI 3 和 Flutter 已进入开发，各有 10 个基础组件与一个「专注计划」示例。代码位于仓库主分支，未打发行标签，也没有向包管理器发布。已有 6 套正式交付的组件库不受影响。

| 接入与示例 | 本次验证（ARM64 Linux） | 仍需验证 |
| --- | --- | --- |
| [SwiftUI](../platforms/apple/README.md) · [StudioView](../platforms/apple/Examples/StudioView.swift) | Swift 6.1.2，Swift Package 主题测试 3 组通过，SwiftUI 源码及示例通过语法解析 | 使用 Apple SDK 编译视图，iOS 和 macOS 实机、动态字体、VoiceOver |
| [Android Compose](../platforms/android/README.md) · [AetherStudio](../platforms/android/src/debug/kotlin/dev/askaeth/aetherui/Studio.kt) | Gradle 9.9.3，Debug 和 Release AAR 编译通过，3 组 JVM 测试通过 | Android 设备上的输入法、TalkBack、触摸及字体缩放 |
| [WinUI 3](../platforms/windows/README.md) · [StudioView](../platforms/windows/Examples/StudioView.cs) | .NET SDK 8.0.428，控件与示例通过 C# 编译，317 项主题断言通过。跳过 Windows 专用的 PRI 生成 | Windows 完整构建和窗口运行，讲述人、高对比度、跨屏缩放 |
| [Flutter](../platforms/flutter/README.md) · [main.dart](../platforms/flutter/example/lib/main.dart) | Flutter 3.50.4，静态分析和 6 项测试通过，覆盖 320 逻辑像素窄屏输入、局部深色主题和滤镜切换时的选区保持 | 真机软键盘、读屏、GPU 背景滤镜和平台宿主集成 |

## 组件对照

| 用途 | SwiftUI、Compose、Flutter | WinUI 的 `AetherControls` 实例方法 |
| --- | --- | --- |
| 容器卡片 | `AetherCard` | `Card` |
| 操作按钮 | `AetherButton` | `Button` |
| 状态徽标 | `AetherBadge` | `Badge` |
| 行内提示 | `AetherNotice` | `Notice` |
| 单行输入 | `AetherTextField` | `TextField` |
| 开关 | `AetherSwitch` | `Switch` |
| 滑块 | `AetherSlider` | `Slider` |
| 确定进度 | `AetherProgress` | `Progress` |
| 分隔线 | `AetherDivider` | `Divider` |
| 分段选择 | `AetherTabs` | `Tabs` |

在示例中编辑任务，切换圆角与容器表面，再拖动滑块。输入内容应保持不变，进度与滑块同步，清空任务后保存按钮不可用。保存仅演示本地交互，不写文件。分段选择只提供选择与回调，页面状态由宿主管理。

## 主题与边界

四端都提供 `AetherTheme`，包含五套色卡、浅色和深色、三档圆角、三档密度和四档表面。默认色卡 `default` 在原生 API 中命名为 `standard` 或 `Standard`。容器外壳默认关闭，卡片可单独覆盖。圆角只作用于库绘制的外壳，系统开关和选择器等保留各端原生交互。滑块与进度使用 0 到 1 的数值。

SwiftUI 使用系统材质。Flutter 可为卡片显式开启背景滤镜。Compose 与 WinUI 先使用不透明混色，未实现实时背景采样。四端均未覆盖 Web 画廊的完整清单，侧栏、路由过渡、数据表格、图表和播放器仍待实现。

## 同步令牌

[令牌生成器](../tools/token-check/native_tokens.py) 从 [tokens.json](../foundations/tokens.json) 提取共享值。生成的源码随各组件库提交。应用无需 Python 或仓库根目录。修改共享值后在仓库根目录运行下列命令，再按上表链接运行各平台测试。

```sh
python3 tools/token-check/native_tokens.py --write
python3 tools/token-check/check.py
```
