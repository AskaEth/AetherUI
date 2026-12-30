# Aether UI for Qt 组件清单

按[当前 Web 画廊源码](https://github.com/AskaEth/AetherUI/blob/qt/v0.1.0/showcase/gallery/gallery.js)的 12 类、65 个条目逐项核对 [Aether.UI](qml/Aether/UI/CMakeLists.txt) 和 [Aether.Media](qml/Aether/Media/CMakeLists.txt) 的公开接口。Qt 0.1.0 已覆盖表中的主要功能。Web 对照范围包含 0.2.0 的 53 项和后续在源码中新增的 12 项。四种图表按四项统计，单独展示的 Spatial 2D 不计入。Web 行为细节见[组件目录](https://github.com/AskaEth/AetherUI/blob/qt/v0.1.0/platforms/web/COMPONENTS.md)。

| Qt 现状 | 条目数 | 判断依据 |
| --- | ---: | --- |
| 有对应组件 | 65 | 可直接用表中的 QML 类型实现主要功能。与 Web 的差异列在最后一栏。 |
| 部分支持 | 0 | 已有局部功能、画廊内的组合示例或 Qt 原生控件，尚缺统一的 Aether 接口。 |
| 待实现 | 0 | 当前库和画廊均未提供该项的主要功能。 |

音频与视频播放器由可选的 `Aether.Media` 模块提供，使用时需要 Qt Multimedia。三个常规图表共用 `AetherChart`，按 Web 画廊的三个条目统计。清单只统计主要功能，键盘、读屏和平台差异仍需单独验收。

## 基础

| Web 条目 | Qt 组件或进度 | 当前能力与缺口 |
| --- | --- | --- |
| 按钮 · Button | [`AetherButton`](qml/Aether/UI/AetherButton.qml) | 文字、图标、主按钮、危险操作和弱化按钮。 |
| 徽标 · Badge | [`AetherBadge`](qml/Aether/UI/AetherBadge.qml) | 普通、成功、警告和危险四种语义色。 |
| 动态动效 · Motion | [`AetherMotion`](qml/Aether/UI/AetherMotion.qml) | 包装任意内容，支持淡入、上移、缩放、错峰和退场。移除后由宿主清理数据或对象。 |
| 卡片 · Card | [`AetherCard`](qml/Aether/UI/AetherCard.qml) | 支持全局容器开关和单卡片覆盖。 |
| 玻璃面板 · Glass | [`AetherSurface`](qml/Aether/UI/AetherSurface.qml) | 应用内磨砂需指定背景和采样区域。软件渲染时采样面回退为实色。 |

## 表单输入

| Web 条目 | Qt 组件或进度 | 当前能力与缺口 |
| --- | --- | --- |
| 数字输入框 · InputNumber | [`AetherInputNumber`](qml/Aether/UI/AetherInputNumber.qml) | 支持整数、上下限、步进和键盘编辑。尚未封装小数步进。 |
| 输入框 · Input | [`AetherTextField`](qml/Aether/UI/AetherTextField.qml) | 单行输入、占位符和错误态。搜索图标和清空操作需自行组合。 |
| 滑块 · Range | [`AetherSlider`](qml/Aether/UI/AetherSlider.qml) | 支持横向、纵向和步进。 |
| 文本域 · Textarea | [`AetherTextArea`](qml/Aether/UI/AetherTextArea.qml) | 多行纯文本，长内容可搭配 Qt 的 `ScrollView`。 |
| 颜色选择器 · ColorPicker | [`AetherColorPicker`](qml/Aether/UI/AetherColorPicker.qml) | 通过 Qt 颜色对话框或三位、六位十六进制值选择 RGB 颜色。 |
| 文件拖放区 · DropZone | [`AetherDropZone`](qml/Aether/UI/AetherDropZone.qml) | 拖放或选择本地文件，支持多选和扩展名过滤。仅传递文件 URL。 |
| 表单字段 · Form | [`AetherFormField`](qml/Aether/UI/AetherFormField.qml) | 统一设置标签、必填标记、提示与错误消息。可横排或竖排，窄窗口自动改为竖排。 |
| 操作组 · ActionGroup | [`AetherActionGroup`](qml/Aether/UI/AetherActionGroup.qml) | 支持方向、对齐、间距，宽度不足时改为纵向排列。 |
| 路径列表编辑器 · PathListEditor | [`AetherPathListEditor`](qml/Aether/UI/AetherPathListEditor.qml) | 路径添加、行内编辑、取消、移除、空值校验与空状态。仅处理文本。 |

## 选择控件

| Web 条目 | Qt 组件或进度 | 当前能力与缺口 |
| --- | --- | --- |
| 组合框 · ComboBox | [`AetherComboBox`](qml/Aether/UI/AetherComboBox.qml) | 输入过滤名称或关键词，方向键跳过禁用项，回车确认，Esc 恢复原值。 |
| 多选框 · MultiSelect | [`AetherMultiSelect`](qml/Aether/UI/AetherMultiSelect.qml) | 搜索并切换多个选项，点击标签移除，搜索框为空时退格删除最后一个可编辑标签。 |
| 日期选择器 · DatePicker | [`AetherDatePicker`](qml/Aether/UI/AetherDatePicker.qml) | 周一起始的日历，支持日期上下限、月份切换、键盘导航和闰日。 |
| 时间选择器 · TimePicker | [`AetherTimePicker`](qml/Aether/UI/AetherTimePicker.qml) | 按时、分和可选的秒选择，范围与步长共同约束可用值。确认时写回。 |
| 开关 · Switch | [`AetherSwitch`](qml/Aether/UI/AetherSwitch.qml) | 单个开关，可带文字。 |
| 复选框 · Checkbox | [`AetherCheckBox`](qml/Aether/UI/AetherCheckBox.qml) | 支持未选、部分选中和选中三态。 |
| 单选框 · Radio | [`AetherRadioButton`](qml/Aether/UI/AetherRadioButton.qml) | 同一父项内自动互斥。跨容器分组可用 Qt 的 `ButtonGroup`。 |
| 开关组 · SwitchGroup | [`AetherSwitchGroup`](qml/Aether/UI/AetherSwitchGroup.qml) | 支持多个开关横排或竖排，宽度不足时自动换为纵向排列。 |
| 选择器 · Select | [`AetherSelect`](qml/Aether/UI/AetherSelect.qml) | 普通单选下拉框，支持模型、弹出列表和键盘选择。 |

## 导航

| Web 条目 | Qt 组件或进度 | 当前能力与缺口 |
| --- | --- | --- |
| 分页 · Pagination | [`AetherPagination`](qml/Aether/UI/AetherPagination.qml) | 页码从 1 开始，最多显示五个连续页码。窄屏显示当前页和总页数。 |
| 下拉菜单 · Dropdown | [`AetherMenu`](qml/Aether/UI/AetherMenu.qml) | 用 [AetherMenuItem](qml/Aether/UI/AetherMenuItem.qml) 添加命令，支持选择标记、禁用项和键盘操作。 |
| 选项卡 · Tabs | [`AetherTabs`](qml/Aether/UI/AetherTabs.qml) | 横向标签切换，支持 Home 和 End。尚缺竖向排列，内容面板由宿主绑定。 |
| 面包屑导航 · Breadcrumb | [`AetherBreadcrumb`](qml/Aether/UI/AetherBreadcrumb.qml) | 当前项高亮，路径过长时可以横向滚动。点击路径发出索引。 |
| 侧边栏 · Sidebar | [`AetherSidebar`](qml/Aether/UI/AetherSidebar.qml) | 内置导航及可滚动自定义内容区，标题和折叠按钮固定。支持宽度过渡、图标栏、计数和键盘跳过禁用项。暂不支持多组导航。 |

## 布局

| Web 条目 | Qt 组件或进度 | 当前能力与缺口 |
| --- | --- | --- |
| 折叠面板 · Accordion | [`AetherAccordion`](qml/Aether/UI/AetherAccordion.qml) | 标题和正文列表，支持单项展开、全部折叠、正文高度过渡和键盘导航。 |
| 顶栏 · Topbar | [`AetherTopBar`](qml/Aether/UI/AetherTopBar.qml) | 标题、可选的标签导航与操作区。空间不足时导航另起一行。 |
| 底栏 · Bottombar | [`AetherBottomBar`](qml/Aether/UI/AetherBottomBar.qml) | 说明、操作和可选的底部导航。放在页面滚动区之外即可固定。 |
| 滚动条 · Scrollbar | [`AetherScrollBar`](qml/Aether/UI/AetherScrollBar.qml) | 横向和纵向滚动条，默认仅在内容溢出时出现。列表、表格和侧栏共用。 |

## 桌面控件

| Web 条目 | Qt 组件或进度 | 当前能力与缺口 |
| --- | --- | --- |
| 树形视图 · TreeView | [`AetherTreeView`](qml/Aether/UI/AetherTreeView.qml) | 接收 Qt 的层级模型，支持节点展开、收起、选中和键盘激活。 |
| 可拖动分栏 · SplitView | [`AetherSplitView`](qml/Aether/UI/AetherSplitView.qml) | 水平或垂直拖动分栏。两栏布局还可聚焦分隔条并用方向键微调。 |
| 菜单栏 · MenuBar | [`AetherMenuBar`](qml/Aether/UI/AetherMenuBar.qml) | 在窗口内横向排列下拉菜单。 |
| 工具栏 · ToolBar | [`AetherToolBar`](qml/Aether/UI/AetherToolBar.qml) | 支持横排和竖排，方向键在可用按钮间切换。 |
| 右键菜单 · ContextMenu | [`AetherContextMenu`](qml/Aether/UI/AetherContextMenu.qml) | 右键打开，也可在父控件聚焦时按 Shift+F10 打开。 |
| 命令面板 · CommandPalette | [`AetherCommandPalette`](qml/Aether/UI/AetherCommandPalette.qml) | 按名称或关键词搜索可用命令，方向键选择，回车执行，Esc 取消。 |
| 快捷键录入 · KeySequenceEdit | [`AetherKeySequenceEdit`](qml/Aether/UI/AetherKeySequenceEdit.qml) | 录入单组组合键，退格清空，Esc 恢复本次聚焦前的值。 |
| 状态栏 · StatusBar | [`AetherStatusBar`](qml/Aether/UI/AetherStatusBar.qml) | 状态徽标与说明文本。状态语义色由宿主指定。 |

## 浮层

| Web 条目 | Qt 组件或进度 | 当前能力与缺口 |
| --- | --- | --- |
| 文字提示 · Tooltip | [`AetherToolTip`](qml/Aether/UI/AetherToolTip.qml) | 纯文本提示，触发控件需绑定可见性。画廊当前按悬停展示。 |
| 气泡卡片 · Popover | [`AetherPopover`](qml/Aether/UI/AetherPopover.qml) | 可放交互内容，支持 Esc 和外部点击关闭。未封装焦点移出即关闭。 |
| 抽屉 · Drawer | [`AetherDrawer`](qml/Aether/UI/AetherDrawer.qml) | 默认右侧模态抽屉，内容与操作区由宿主提供。 |

## 数据展示

| Web 条目 | Qt 组件或进度 | 当前能力与缺口 |
| --- | --- | --- |
| 进度条 · Progress | [`AetherProgressBar`](qml/Aether/UI/AetherProgressBar.qml) | 支持确定进度和不确定进度。独立加载指示器另计。 |
| 表格 · Table | [`AetherTable`](qml/Aether/UI/AetherTable.qml) | 按列定义展示记录，支持行选择和横向滚动。点击表头发出排序请求，数据排序由宿主完成。 |
| 指标卡 · StatCard | [`AetherStatCard`](qml/Aether/UI/AetherStatCard.qml) | 名称、数值、趋势、补充信息和自定义区域，可嵌入迷你趋势图。 |
| 列表 · List | [`AetherList`](qml/Aether/UI/AetherList.qml) | 列表项按需创建和复用。[AetherListItem](qml/Aether/UI/AetherListItem.qml) 可显示图标、标题、描述和尾部信息。 |
| 详情页头 · DetailHeader | [`AetherDetailHeader`](qml/Aether/UI/AetherDetailHeader.qml) | 封面或图标、眉题、标题、说明、元信息和操作区。窄窗口下改为纵向排列。 |
| 摘要卡 · Summary | [`AetherSummary`](qml/Aether/UI/AetherSummary.qml) | 说明、键值对和语义颜色，随可用宽度调整列数。 |
| 内容面板 · ContentPanel | [`AetherContentPanel`](qml/Aether/UI/AetherContentPanel.qml) | 标题、说明、任意内容和操作区，可设置对齐方式。 |

## 图表与代码

| Web 条目 | Qt 组件或进度 | 当前能力与缺口 |
| --- | --- | --- |
| 折线图 · Line Chart | [`AetherChart`](qml/Aether/UI/AetherChart.qml) | `Line` 折线模式支持多序列、缺测断线和键盘逐点查看。 |
| 面积图 · Area Chart | [`AetherChart`](qml/Aether/UI/AetherChart.qml) | `Area` 面积模式以零轴为填充基线，缺测值断开。 |
| 柱状图 · Bar Chart | [`AetherChart`](qml/Aether/UI/AetherChart.qml) | `Bar` 模式支持多序列分组和正负值。 |
| 迷你趋势图 · Sparkline | [`AetherSparkline`](qml/Aether/UI/AetherSparkline.qml) | 紧凑折线图，省略坐标轴与图例。 |
| 代码卡片 · Code Card | [`AetherCodeCard`](qml/Aether/UI/AetherCodeCard.qml) | 纯文本展示和复制、可选行号及换行。支持 JS、QML、JSON 和 C++ 的基础词法着色。 |

## 反馈

| Web 条目 | Qt 组件或进度 | 当前能力与缺口 |
| --- | --- | --- |
| 右下角消息 · Toast | [`AetherToast`](qml/Aether/UI/AetherToast.qml) | 右下角通知，最多三条，悬停暂停自动关闭。 |
| 居中弹窗 · Dialog | [`AetherDialog`](qml/Aether/UI/AetherDialog.qml) | 居中模态对话框，可自定义内容。 |
| 提示条 · Alert | [`AetherAlert`](qml/Aether/UI/AetherAlert.qml) | 四种语义色，支持可关闭提示。 |
| 确认对话框 · ConfirmDialog | [`AetherConfirmDialog`](qml/Aether/UI/AetherConfirmDialog.qml) | 支持危险操作，默认聚焦取消按钮。 |

## 状态与加载

| Web 条目 | Qt 组件或进度 | 当前能力与缺口 |
| --- | --- | --- |
| 空状态 · EmptyState | [`AetherEmptyState`](qml/Aether/UI/AetherEmptyState.qml) | 图标、标题、说明和可选的操作按钮。 |
| 错误状态 · ErrorState | [`AetherErrorState`](qml/Aether/UI/AetherErrorState.qml) | 错误说明、重试按钮，调用方处理重试。 |
| 骨架屏 · Skeleton | [`AetherSkeleton`](qml/Aether/UI/AetherSkeleton.qml) | 条形、圆形占位，减少动效时关闭呼吸动画。 |
| 加载指示器 · Spinner | [`AetherSpinner`](qml/Aether/UI/AetherSpinner.qml) | 环形加载指示器，支持暂停和减少动效。其余 Web 样式尚未迁移。 |

## 媒体

| Web 条目 | Qt 组件或进度 | 当前能力与缺口 |
| --- | --- | --- |
| 媒体播放器 · MediaPlayer | [`AetherMediaPlayer`](qml/Aether/Media/AetherMediaPlayer.qml) | 支持播放、定位、音量、倍速、紧凑控制条和队列。尚无独立的同步歌词视图。 |
| 视频播放器 · VideoPlayer | [`AetherVideoPlayer`](qml/Aether/Media/AetherVideoPlayer.qml) | 支持封面、播放控制、定时字幕、键盘操作和全屏。纯软件渲染时仅播放音轨。直播模式只调整控制栏，未提供画中画和弹幕。 |

## 画廊条目之外

- **Qt 基础类型**还有 [AetherWindow](qml/Aether/UI/AetherWindow.qml)、[AetherView](qml/Aether/UI/AetherView.qml)、[AetherTheme](qml/Aether/UI/AetherTheme.qml)、[AetherIcon](qml/Aether/UI/AetherIcon.qml) 和 [AetherFocus](qml/Aether/UI/AetherFocus.qml)。加上列表项、菜单项和表中 63 个独立对应类型，共 70 个公开 QML 类型，其中常规控件模块 68 个，媒体模块 2 个。内部的 `ChoiceMark`、`ChoiceLabel` 和 `SearchInput` 不对外导出。
- **C++ 单例**包括负责设计令牌的 [AetherTokens](qml/Aether/UI/tokens.h) 和提供系统配色、快捷键与本地 URL 处理的 [AetherPlatform](qml/Aether/UI/platform.h)。
- **页面生命周期**支持退出、进入、快速切换时只加载最后一次选择和减少动效。[Session](gallery/Session.qml) 可保留输入及计时数据。页面切换后旧控件会被释放，尚无按稳定标识保留组件实例的 Keep-Alive 接口。

[返回 Qt 接入与验证说明](README.md)
