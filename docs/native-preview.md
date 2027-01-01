# 五端开发预览

SwiftUI、Jetpack Compose、WinUI 3 各有 16 个组件。Flutter 和 Rust / Iced 各有 66 个组件。前四端提供「专注计划」示例，Rust 提供独立桌面画廊。代码位于仓库主分支，未打发行标签，也没有向包管理器发布。已有 6 套正式交付的组件库不受影响。

| 接入与示例 | 本次验证（ARM64 Linux） | 仍需验证 |
| --- | --- | --- |
| [SwiftUI](../platforms/apple/README.md) · [StudioView](../platforms/apple/Examples/StudioView.swift) | Swift 6.1.2，Swift Package 主题与导航测试 6 组通过，SwiftUI 源码及示例通过语法解析 | 使用 Apple SDK 编译视图，iOS 和 macOS 实机、动态字体、VoiceOver |
| [Android Compose](../platforms/android/README.md) · [AetherStudio](../platforms/android/src/debug/kotlin/dev/askaeth/aetherui/Studio.kt) | Gradle 9.9.3，Debug 和 Release AAR 编译通过，6 组 JVM 测试通过 | Android 设备上的输入法、TalkBack、触摸及字体缩放 |
| [WinUI 3](../platforms/windows/README.md) · [StudioView](../platforms/windows/Examples/StudioView.cs) | .NET SDK 8.0.428，控件与示例通过 C# 编译，324 项主题与导航断言通过。跳过 Windows 专用的 PRI 生成 | Windows 完整构建和窗口运行，讲述人、高对比度、跨屏缩放 |
| [Flutter](../platforms/flutter/README.md) · [main.dart](../platforms/flutter/example/lib/main.dart) | Flutter 3.50.4，静态分析和 98 项测试通过，覆盖 320 逻辑像素窄屏、放大字体、模拟软键盘、切页、表单、浮层、加载反馈、万行表格、目录键盘操作、图表缺值、媒体控制、分栏、文件选择、进退场动效和分类画廊。Linux ARM64 Release 示例已在 Wayland 显示首帧 | 移动端宿主、真机输入法、读屏及 GPU 效果。Linux 出现 AT-SPI、Mesa 与光标主题日志，详见接入文档 |
| [Rust / Iced](../platforms/rust/README.md) · [gallery](../platforms/rust/examples/gallery/main.rs) | Rust 1.101.0、Iced 0.14。默认与纯软件构建各通过 32 项测试。Release 画廊在 Wayland 下分别通过 Vulkan 和 tiny-skia 显示首帧 | X11、Windows、macOS、系统输入法和文件拖放、读屏、跨屏缩放 |

## Rust / Iced 桌面画廊

[组件清单](../platforms/rust/README.md#组件清单)将 66 个方法按下文的用途分组。[12 组宽窄屏截图](https://askaeth.github.io/AetherUI/studio/#rust)由画廊使用 Iced 的软件后端渲染。各端按用途对照，具体交互以各自的接入说明为准。

在 `platforms/rust` 运行 `cargo run --locked --example gallery`。切到「外观与动效」调整圆角、密度与容器表面，再到「表单输入」编辑计划。切换分类会保留草稿。侧栏支持可选折叠按钮和可滚动的自定义内容。Ctrl/Cmd + K 打开分类搜索，Esc 关闭浮层。

## 组件对照

| 用途 | SwiftUI、Compose、Flutter | WinUI 的 `AetherControls` 实例方法 | Rust 的 `Aether` 方法 |
| --- | --- | --- | --- |
| 容器卡片 | `AetherCard` | `Card` | `card` |
| 操作按钮 | `AetherButton` | `Button` | `button` |
| 状态徽标 | `AetherBadge` | `Badge` | `badge` |
| 行内提示 | `AetherNotice` | `Notice` | `notice` |
| 单行输入 | `AetherTextField` | `TextField` | `text_field` |
| 开关 | `AetherSwitch` | `Switch` | `switch` |
| 滑块 | `AetherSlider` | `Slider` | `slider` |
| 确定进度 | `AetherProgress` | `Progress` | `progress` |
| 分隔线 | `AetherDivider` | `Divider` | `divider` |
| 分段选择 | `AetherTabs` | `Tabs` | `tabs` |

## 导航与浮层

| 用途 | SwiftUI | Jetpack Compose | WinUI 3 | Flutter | Rust / Iced |
| --- | --- | --- | --- | --- | --- |
| 可折叠侧栏 | `AetherSidebar` | `AetherSidebar` | `Sidebar` | `AetherSidebar` | `sidebar` |
| 操作菜单 | `AetherMenu` | `AetherMenu` | `Menu` | `AetherMenu` | `menu` |
| 单选下拉框 | `AetherSelect` | `AetherSelect` | `Select` | `AetherSelect` | `select` |
| 内容弹窗 | `AetherDialog` | `AetherDialog` | `DialogAsync` | `showAetherDialog` | `dialog` |
| 确认弹窗 | `.aetherConfirmDialog` | `AetherConfirmDialog` | `ConfirmDialogAsync` | `showAetherConfirmDialog` | `confirm_dialog` |
| 页面过渡 | `AetherView` | `AetherView` | `View` / `Show` | `AetherView` | `view` |

SwiftUI、Compose、WinUI 3 与 Flutter 的侧栏、操作菜单和单选下拉框共用 `AetherItem`。每项使用稳定且唯一的字符串 ID。Rust 用 `Item` 和 `NavItem` 携带消息与选中状态。侧栏可以隐藏折叠按钮，也可以放入开关、滑块等自定义内容。

页面切换时，旧页用 140 毫秒淡出，新页从下方 8 个逻辑单位处上移并用 220 毫秒淡入。退场期间再次选择只更新目标页，选回原页则取消切换。开启减少动效后直接显示目标页。过渡容器只负责当前页面的显示，草稿和主题由宿主持有。

## Flutter 表单

Flutter 提供以下 6 个表单组件。参见[表单 API 与示例](../platforms/flutter/README.md#表单)和[宽窄屏对照](https://askaeth.github.io/AetherUI/studio/#flutter-schedule)。

| 用途 | 组件 | 「安排」页中的交互 |
| --- | --- | --- |
| 三态复选框 | `AetherCheckBox` | 只选部分工作日时显示半选，全选与取消均保留已选周末 |
| 单选按钮 | `AetherRadioButton` | 在单次和每周之间切换 |
| 多行输入 | `AetherTextArea` | 编辑带换行的专注备注，最多 180 个字符 |
| 数字输入 | `AetherInputNumber` | 输入 0 到 30 分钟，按钮每次调整半分钟 |
| 多选下拉框 | `AetherMultiSelect` | 搜索星期，通过键盘或点击选择日期 |
| 表单字段 | `AetherFormField` | 按宽度调整标签位置，未选日期时显示错误 |

## Flutter 浮层与反馈

参见[接入示例](../platforms/flutter/README.md#浮层与反馈)、[浮层截图](https://askaeth.github.io/AetherUI/studio/#flutter-overlays)与[反馈截图](https://askaeth.github.io/AetherUI/studio/#flutter-feedback)。

| 用途 | 组件 | 「专注计划」中的交互 |
| --- | --- | --- |
| 抽屉 | `showAetherDrawer<T>` | 在「概览」点「查看明细」，滚动查看计划，点「编辑安排」跳转 |
| 轻提示 | `AetherToast` | 保存或刷新成功后显示，悬停或聚焦时暂停关闭计时 |
| 悬浮提示 | `AetherTooltip` | 悬停、长按或用键盘聚焦刷新按钮，显示操作名称 |
| 气泡卡片 | `AetherPopover` | 点问号查看进度说明，按 Esc 收起或点「调整进度」返回计划 |
| 骨架屏 | `AetherSkeleton` | 刷新时为任务和进度留出位置 |
| 加载指示器 | `AetherSpinner` | 刷新时显示加载状态，减少动效时保持静止 |

## Flutter 数据展示与内容状态

从「专注计划」的「更多」菜单打开[组件画廊](../platforms/flutter/example/lib/gallery.dart)。宽屏使用可折叠侧栏，窄屏在顶部选择分类。画廊只构建当前分类，切换时保留数据页码、选中记录、表单草稿和外观。查看[表格与列表对照截图](https://askaeth.github.io/AetherUI/studio/#flutter-data)及[数据组件用法](../platforms/flutter/README.md#数据展示与内容状态)。

| 用途 | 组件 | 画廊中的交互 |
| --- | --- | --- |
| 列表 | `AetherList` | 切到列表，选择一行查看专注时长和完成比例 |
| 数据表格 | `AetherTable<T>` | 点表头排序。窄屏可横向滚动，表头和正文列保持对齐 |
| 分页 | `AetherPagination` | 切换页码，每页最多五条记录。空间不足时显示当前页和总页数 |
| 空态 | `AetherEmptyState` | 在「内容状态」点「查看全部」回到记录页 |
| 错误态 | `AetherErrorState` | 切到「错误」，点「重试」恢复示例数据并显示轻提示 |

## Flutter 内容与导航

[内容展示](https://askaeth.github.io/AetherUI/studio/#flutter-content)沿用数据页的选中记录。[结构导航](https://askaeth.github.io/AetherUI/studio/#flutter-structure)演示目录、折叠面板和分类搜索。

| 用途 | 组件 | 交互或布局 |
| --- | --- | --- |
| 统计卡片 | `AetherStatCard` | 数值、趋势徽标、附属说明和可选图形 |
| 摘要 | `AetherSummary` | 按可用宽度和字号调整列数 |
| 详情头 | `AetherDetailHeader` | 窄屏时封面移到标题上方 |
| 内容面板 | `AetherContentPanel` | 标题、说明、操作区、控件区与正文 |
| 代码卡片 | `AetherCodeCard` | 选择、行号、换行、轻量着色和复制反馈 |
| 面包屑 | `AetherBreadcrumb` | 沿目录路径返回可用的上级节点 |
| 折叠面板 | `AetherAccordion` | 单项展开，收起后保留表单草稿 |
| 树状视图 | `AetherTreeView` | 方向键展开、收起、进入子级或返回父级 |
| 命令面板 | `showAetherCommandPalette` | 多词过滤，回车选择，Esc 或返回键取消 |
| 工具栏 | `AetherToolBar` | 横向自动换行，支持纵向排列 |

## Flutter 图表与媒体

[图表趋势](https://askaeth.github.io/AetherUI/studio/#flutter-charts)支持切换折线、面积和分组柱状图。[媒体播放](https://askaeth.github.io/AetherUI/studio/#flutter-media)使用本地绘制的无声动画验证时间轴和队列。详见[宿主接入说明](../platforms/flutter/README.md#媒体播放)。

| 用途 | 组件 | 交互或布局 |
| --- | --- | --- |
| 图表 | `AetherChart` | 多序列、鼠标悬停、触摸拖动、键盘选点、展开数据表 |
| 迷你趋势图 | `AetherSparkline` | 适合放在统计卡中，提供最小值、最大值和末值语义 |
| 播放器控件 | `AetherVideoPlayer` | 播放、拖动、缓冲、错误重试、音量、字幕和直播回看 |
| 播放队列 | `AetherMediaQueue` | 搜索标题与说明，保留当前项，跳过禁用项 |

## Flutter 高级输入与文件

查看[高级输入](https://askaeth.github.io/AetherUI/studio/#flutter-pickers)和[资料导入](https://askaeth.github.io/AetherUI/studio/#flutter-utilities)的宽窄屏截图。文件示例只处理名称和路径。

| 用途 | 组件 | 交互或布局 |
| --- | --- | --- |
| 可搜索单选 | `AetherComboBox` | 按多个词筛选可用项，回车确认，Esc 取消 |
| 日期 | `AetherDatePicker` | 按日限定可选范围，忽略时分秒 |
| 时间 | `AetherTimePicker` | 以秒为单位限制范围和步长，支持键盘调整 |
| 颜色 | `AetherColorPicker` | 十六进制输入与颜色、透明度滑块同步 |
| 快捷键 | `AetherKeySequenceEdit` | 记录组合键，注册和冲突处理由宿主完成 |
| 路径编辑 | `AetherPathListEditor` | 新增、编辑、移除，检查空值和重复路径 |
| 文件导入 | `AetherDropZone` | 应用内拖放与宿主选取回调，按数量和扩展名校验 |

## Flutter 桌面布局与动效

[工作空间](https://askaeth.github.io/AetherUI/studio/#flutter-layout)示例保留分栏和视图设置。在[基础控件](https://askaeth.github.io/AetherUI/studio/#flutter-controls)里关闭或开启目标，可以查看历史记录的退场和入场过程。

| 用途 | 组件 | 交互或布局 |
| --- | --- | --- |
| 操作组 | `AetherActionGroup` | 水平换行或垂直排列 |
| 开关组 | `AetherSwitchGroup` | 按最小列宽计算每行开关数量 |
| 顶栏 | `AetherTopBar` | 标题、可滚动的标签和操作区 |
| 底栏 | `AetherBottomBar` | 底部导航与操作区 |
| 状态栏 | `AetherStatusBar` | 状态徽标、详情和读屏通知 |
| 菜单栏 | `AetherMenuBar` | 支持方向键、禁用项与勾选状态 |
| 上下文菜单 | `AetherContextMenu` | 右键、长按、菜单键或 Shift+F10 |
| 分栏 | `AetherSplitView` | 横向或纵向拖动、双击均分、方向键调整 |
| 独立表面 | `AetherSurfaceBox` | 无内边距，可选阴影与背景采样 |
| 滚动条 | `AetherScrollBar` | 共用滚动控制器，支持拖动与常显 |
| 焦点提示 | `AetherFocus` | 子控件聚焦时描绘边角，保留原有 Tab 顺序 |
| 组件动效 | `AetherMotion` | 淡入淡出、上移、缩放，可中断和减少动效 |

## 试用专注计划

1. 修改任务和时长，切换圆角与容器表面，拖动进度滑块。清空任务时保存按钮禁用，保存只改变示例状态。
2. 切到「概览」核对任务、时长与进度，返回「计划」检查草稿和外观。宽屏可以折叠侧栏，窄屏通过顶部选择器或 WinUI 导航按钮换页。
3. 在 Flutter 的「安排」页选择每周，清空日期检查保存按钮，再选择日期、调整休息时长、填写备注并切到概览核对。
4. 在 Flutter「概览」中打开明细，按 Esc 或系统返回关闭。点击刷新后切到其他页面，模拟刷新应取消。开启减少动效后再次刷新，骨架屏和加载指示器应保持静止。
5. 在「更多」中打开使用说明，再尝试重置计划。取消应保留草稿，确认应清空任务、归零进度、恢复 25 分钟并保留外观。Flutter 还会清空备注并恢复默认安排。「导出」是禁用项示例。

## 主题与边界

SwiftUI、Compose、WinUI 与 Flutter 使用 `AetherTheme`，Rust 使用 `Aether`。五端均包含五套色卡、浅色和深色、三档圆角、三档密度和四档表面。默认色卡 `default` 在原生 API 中命名为 `standard` 或 `Standard`。容器外壳默认关闭，卡片可单独覆盖。圆角只作用于库绘制的外壳，系统开关和选择器等保留各端原生交互。滑块与进度使用 0 到 1 的数值。

SwiftUI 使用系统材质。Flutter 可为卡片显式开启背景滤镜。Compose 与 WinUI 先使用不透明混色，未实现实时背景采样。Rust 可对应用提供的背景做模糊，缺少缓存时回退到预混色。Flutter 与 Rust 提供表格、图表和媒体播放控件，播放后端由宿主负责。其他三端尚未实现表格、图表和播放器。

## 同步令牌

[令牌生成器](../tools/token-check/native_tokens.py) 从 [tokens.json](../foundations/tokens.json) 提取共享值。生成的源码随各组件库提交。应用无需 Python 或仓库根目录。修改共享值后在仓库根目录运行下列命令，再按上表链接运行各平台测试。

```sh
python3 tools/token-check/native_tokens.py --write
python3 tools/token-check/check.py
```
