# Aether 组件行为 · v0.1.0

[设计语言](design-language.md) · [Web 接入](../README.md) · [JVM 说明](../platforms/jvm/README.md) · [Go 说明](../platforms/go/README.md) · [Python 说明](../platforms/python/README.md) · [Unity 说明](../platforms/unity/README.md) · [交互展示](../showcase/index.html#components)

跨平台共享的是组件的用途、状态变化与可感知结果。以下用 Web 当前源码说明如何实现。先写语义完整的静态 HTML，再加载 `aether.css` 与 `defer` 经典脚本 `aether.js`。脚本在文档就绪时识别现有结构；页面处理业务事件、提交、数据和主题选择。复制多组代码时同步替换所有 ID 和关联属性。

## Web 桌面控件预览

当前源码新增 12 个条目，见[组件接口与示例](../platforms/web/COMPONENTS.md#desktop-controls)。[桌面控件分类](../showcase/index.html#components/desktop) 包含树形视图、分栏、菜单栏、工具栏、右键菜单、命令面板、快捷键录入和状态栏。面包屑位于[导航](../showcase/index.html#components/navigation)，折叠面板位于[布局](../showcase/index.html#components/layout)，颜色选择和文件拖放位于[表单输入](../showcase/index.html#components/input)。

## Qt Quick 0.1.0

[Qt 组件清单](../platforms/qt/COMPONENTS.md) 逐项对照 Web 的 65 个示例。可在[原生截图画廊](../showcase/qt/index.html)切换明暗主题。`AetherView` 支持页面进退场，表单与计时状态由宿主保存。接入示例见 [Qt 说明](../platforms/qt/README.md)。

## 跨平台实现范围

[五端开发预览清单](native-preview.md) 列出基础组件、示例与验证结果。SwiftUI、Jetpack Compose、WinUI 3 各有 16 个组件。[Flutter](../platforms/flutter/README.md) 与 [Rust / Iced](../platforms/rust/README.md#组件清单) 各有 66 个组件。下表仅覆盖原有平台。

本页其余章节以 Web 当前源码说明行为与用法，并登记 M173–M176 新增的页面/路由切换编排、跨页保留（keep-alive）与排列方向（Orientation）语义：页面/路由切换编排与 keep-alive 目前由 Web 与 Unity 提供，JVM / Go / Python 暂无编排原语；Qt 的 `AetherView` 提供页面过渡，宿主负责保存跨页状态。Web、JVM、Go、Python 和 Unity 已实现排列方向。下表列出的跨平台实现为 [JVM / Java Swing 包 0.1.0](../platforms/jvm/README.md)、[Go 标准库零依赖包 0.1.0](../platforms/go/README.md)、[Python 3 标准库零依赖包 0.1.0](../platforms/python/README.md) 与 [Unity C# UPM 包 0.1.1](../platforms/unity/README.md)（`com.askaeth.aether-ui`，完整 UI Toolkit 组件集；标签 `unity/v0.1.1`，可通过 UPM Git URL `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1` 或 Release 提供的 `com.askaeth.aether-ui-0.1.1.tgz` 安装，见 [Unity 0.1.1 发布说明](release-unity-v0.1.1.md)），各端 token 对齐由 [token-check](../tools/token-check/README.md) 校验（Web 474、JVM 323、Go 471、Python 546、预览端 5，共 1819 项通过；Unity 和 Qt 暂无校验器，动态跳过并报告）。共享的是用途、状态与结果，像素形状由各端按原生能力实现。

| 组件族 | Web 当前源码 | JVM / Java Swing 0.1.0 | Go 0.1.0 | Python 0.1.0（`aether_ui`） | Unity 当前源码（UI Toolkit） |
| --- | --- | --- | --- | --- | --- |
| 卡片/面板 | `.ae-card` 等 | `GlassCard`（染色、浮起、嵌套层；`ContainerMode`） | `GlassCard`（染色、浮起、嵌套层；`ContainerMode`） | `GlassCard`（染色、浮起、嵌套层；`ContainerMode` 默认 `OFF`） | `AetherCard`（可选标题、染色；`ContainerMode`） |
| 容器表面开关 | `data-ae-container="on\|off"`（默认 `off`）、局部覆盖、不向普通子元素继承 | `ContainerMode.ON` / `OFF`（默认 `OFF`），主题级 `withContainerMode` 与组件级 `setContainerModeOverride` 局部覆盖；容器范围：`GlassCard`、`AetherTabs` 标签栏、布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherPathListEditor`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`，`AetherMenu` 与对话框/Toast 浮层保持自身表面，`AetherSkeleton` / `AetherSpinner` 不读取容器轴 | `ContainerOn` / `ContainerOff`（默认 `ContainerOff`），`Theme.WithContainerMode` 与组件级 `SetContainerModeOverride` 局部覆盖；容器范围：`GlassCard`、`AetherTabs` 标签栏、布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`（抽屉，容器表面组件）、`AetherPathListEditor`，`AetherMenu`、`AetherSelect` 下拉与对话框/Toast 保持自身表面，`AetherSkeleton` / `AetherSpinner` 不绘制容器外壳 | `ContainerMode.ON` / `OFF`（默认 `OFF`），`Theme.with_container_mode` 与组件级 `set_container_mode_override` 局部覆盖，传 `None` 恢复跟随；容器范围：`GlassCard`（`OFF` 时不绘制外壳但保留 `Rect` 与节点状态）、`AetherTabs` 标签栏（标签栏外壳遵循开关，页签自身表面始终绘制）、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳与 `AetherDrawer`（`OFF` 时不绘制外壳/阴影但保留子项布局与标签、抽屉标题/正文/关闭按钮/页脚操作；`ON` 时恢复玻璃外壳，布局外壳用双层次柔影、抽屉用 float 柔影）、`AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader`（根容器外壳遵循开关，图标/文本/行/按钮仍绘制，`AetherDetailHeader` 封面始终绘制）、`AetherContentPanel`（根容器外壳遵循开关，`OFF` 时不绘制外壳/阴影但保留标题、正文与对齐操作按钮，`ON` 时恢复 PANEL 圆角玻璃外壳与双层次柔影）、`AetherPathListEditor`、`AetherTable`（表头/行填充随开关）、`AetherCodeCard` 与 `AetherChart` 根外壳；`AetherSkeleton` / `AetherSpinner` 为平面加载元素，不绘制容器外壳；`AetherMenu`、`AetherSelect` 下拉、`AetherDialog` 与 `AetherToast` 浮层以及按钮、输入、文本域、开关、标签、复选框、单选、滑块、进度条与提示条等控件保持自身表面 | `AetherContainerMode.Off` / `On`（默认 `Off`），`AetherTheme.WithContainerMode` 与 `AetherElement.SetContainerModeOverride` 局部覆盖；容器范围：`AetherCard`、`AetherTabs` 标签栏、`AetherList`、`AetherDrawer`、`AetherTopbar` / `AetherBottombar` / `AetherSidebar`、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`（封面始终保留）、`AetherContentPanel`、`AetherPathListEditor` 与 `AetherVideoPlayer`（根表面遵循开关）；`AetherDialog`、`AetherToast` / `AetherToastRegion` 与 `AetherMenu` 浮层保持自身表面；`AetherSkeleton` / `AetherSpinner` 为平面加载元素、`AetherMotion` 为纯辅助类，均不读取容器轴 |
| 操作 | 按钮、链接按钮、图标按钮 | `AetherButton`（主/次/危险，鼠标/键盘/焦点/禁用） | `AetherButton`（主/次/危险，状态属性与 `Press`/`Release`） | `AetherButton`（主/次/危险，`hovered` / `pressed` / `disabled` / `show_focus_ring` 与 `press` / `release`，按压 0.98） | `AetherButton`（Primary / Secondary / Danger / Ghost / Soft / Icon；hover / pressed / focus / disabled；按压 0.98） |
| 状态与信息 | 徽标、提示条、进度、Toast | `AetherBadge`、`AetherAlert`、`AetherProgress`、`AetherToast`（四档语义、过渡与 3 条队列，浮层保持自身表面） | `AetherBadge`、`AetherAlert`、`AetherProgress`、`AetherToast`（四档语义、过渡与定时进度状态，宿主驱动） | `AetherBadge`（四档语义）、`AetherAlert`（`INFO`/`SUCCESS`/`WARNING`/`DANGER`、可选标题与多行正文、状态圆点）、`AetherProgress`（轨道与主色进度，显示值由宿主驱动）、`AetherToast`（`INFO`/`SUCCESS`/`WARNING`/`DANGER`、定时进度状态与 `duration_ms`，浮层保持自身表面，自动关闭计时由宿主驱动） | `AetherBadge`（四档语义）、`AetherAlert`（四档语义、可选标题/多行正文/状态点）、`AetherProgress`、`AetherToast`（四档语义、状态点、手动关闭、定时进度宿主/调度器驱动，浮层保持自身表面） |
| 文本标签 | 排版与文本类 | `AetherLabel` | `AetherLabel` | `AetherLabel`（按排版角色与语义色角色绘制，`bold` 可加粗） | 使用 UI Toolkit 内置 `Label` 与排版角色辅助（无独立 `AetherLabel`） |
| 输入与选择 | 输入框、文本域、选择器、组合框、多选、数字输入、日期和时间选择器、开关、复选框、单选、滑块；字段分组与选择控件组支持 `data-ae-orientation` | `AetherSwitch`、`AetherTextField`、`AetherTextArea`、`AetherSelect`（下拉列表浮层）、`AetherCheckbox`、`AetherRadio` / `AetherRadioGroup`、`AetherFieldGroup`（横向/竖向字段分组）、`AetherSlider` | `AetherSwitch`、`AetherTextField`、`AetherTextArea`、`AetherSelect`（闭合框 + 宿主定位的 `DrawMenu` 浮层）、`AetherCheckbox` / `AetherCheck`、`AetherRadio` / `AetherRadioGroup`、`AetherFieldGroup`（横向/竖向字段分组）、`AetherSlider` | `AetherSwitch`、`AetherTextField`（占位/值/非法/焦点高光，超宽截断）、`AetherTextArea`（多行折行与裁切）、`AetherSelect`（闭合框 + `draw_menu` 定位浮层，禁用/高亮/自动滚动；浮层保持自身表面）、`AetherCheckbox`（含 `indeterminate`）、`AetherRadio` / `AetherRadioGroup`（互斥组）、`AetherFieldGroup`（横向/竖向字段分组）、`AetherSlider`（`min`/`max`/`step`/`value`）；输入为即时绘制层，不含原生输入、光标、选区、IME 与滚动 | `AetherSwitch`、`AetherTextField`（包装内置 `TextField`）、`AetherTextArea`、`AetherSelect`（树内绝对定位下拉菜单）、`AetherCheckbox`（含半选）、`AetherRadio` / `AetherRadioGroup`、`AetherFieldGroup`（横向/竖向字段分组）、`AetherSlider` |
| 结构 | 标签页（含竖向排列）、对话框/抽屉、列表、表格、菜单、布局外壳、侧栏导航、文字提示、气泡卡片、分页 | `AetherTabs`（`ContainerMode` 标签栏、可选内容面板、支持 `Orientation` 竖向排列）、`AetherDialog`（宿主叠层组件，浮层保持自身表面）、`AetherMenu`（浮层菜单，保持自身表面）、`AetherTable`（`ContainerMode` 数据表）、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳（`ContainerMode`） | `AetherTabs`（`ContainerMode` 标签栏，仅标签栏，不内嵌内容面板，支持竖向排列）、`AetherDialog`（即时绘制浮层）、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳（`ContainerMode`，轻量子项）、`AetherMenu`（即时绘制浮层菜单，保持自身表面）、`AetherTable`（`ContainerMode` 即时绘制数据表） | `AetherTabs`（`ContainerMode` 标签栏，仅标签栏外壳遵循开关、页签自身表面始终绘制、不内嵌内容面板；`tab_index_at` 使用局部坐标命中测试；支持竖向排列）、`AetherDialog`（即时绘制浮层，遮罩档/预设与面板，保持自身表面）、`AetherMenu`（即时绘制浮层菜单，保持自身表面）、`AetherTable`（`ContainerMode` 即时绘制数据表）、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳（`ContainerMode`，轻量 `LayoutChild` 标签子项，顶/底栏换行居中、侧栏纵向堆叠，`child_bounds()` 取布局矩形后宿主自绘子控件） | `AetherTabs` / `AetherTabItem`（`ContainerMode` 标签栏 + 可选内容宿主、支持竖向排列）、`AetherDialog`（绝对定位浮层，保持自身表面）、`AetherDrawer`（`ContainerMode` 侧抽屉）、`AetherMenu` / `AetherMenuItem`（浮层菜单，保持自身表面）、`AetherList` / `AetherListItem`（`ContainerMode` 列表）、`AetherTable`（`ContainerMode` 数据表）、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳（`ContainerMode`） |
| 展示 | 图表、代码卡片、通用媒体组件 | `AetherCodeCard`（`ContainerMode` 代码卡片；纯文本绘制，未实现 Web 的 js/html/css 词法着色与手动复制文本域回退）、`AetherChart`（`ContainerMode` 图表：line/area/bar/sparkline、系列校验、缺测断线、图例与可展开数据表）；通用媒体未实现 | `AetherCodeCard`（`ContainerMode` 代码卡片：标题/语言/行号/分隔线/条纹/换行与横向滚动/复制状态；纯文本绘制，无词法着色）、`AetherChart`（`ContainerMode` 图表：line/area/bar/sparkline、最多 4 序列、缺测断线、网格/轴/图例/摘要）；通用媒体未实现 | `AetherCodeCard`（`ContainerMode` 代码卡片：标题/语言徽章/元信息/行号/分隔线/奇偶条纹/换行与横向滚动/`Copied` 状态与复制回调；纯文本绘制，无词法着色；禁用 55% 透明）、`AetherChart`（`ContainerMode` 图表：line/area/bar/sparkline、最多 4 系列、`NaN`/`Inf`/`None` 缺测断线、栅格网格/轴/图例/摘要、隐藏系列）；通用媒体未实现 | `AetherCodeCard`（`ContainerMode` 代码卡片：标题/语言徽章/元信息/行号/分隔线/条纹/换行与横向滚动/复制状态与宿主回调；纯文本，无语法高亮）、`AetherChart`（`ContainerMode` 图表：line/area/bar/sparkline、最多 4 条系列、缺测断线、网格/轴/图例/摘要/可展开数据表、键盘选点；无指针 tooltip）；`AetherVideoPlayer`（见下） |
| 媒体播放 / 直播 UI | `Aether.media.mountVideoPlayer`（自包含视频播放器、原生 `<video>`、字幕、多来源回退、直播 UI、玻璃控制条） | 未实现 | 未实现 | 未实现 | `AetherVideoPlayer`（UI Toolkit 视频播放器：`UnityEngine.Video` 反射后端 / `IAetherVideoBackend` 可注入、自有 RenderTexture 生命周期、玻璃控制栏与中央播放/重播按钮、进度/时间/音量/静音/倍速菜单/循环/全屏/等待层/错误重试、`LiveMode` auto/true/false 与 `SetLive`、LIVE 徽标/标签、禁用 seek 与倍速、无 DVR 限制；不捆绑播放库，宿主需启用 `com.unity.modules.video`） |
| 动态动效辅助 | `.ae-enter-fade/rise/scale`、`.ae-exit-fade/rise/scale`、`Aether.motion.enter/exit/remove` | 未实现 | 未实现 | 未实现 | `AetherMotion`（纯 opt-in：fade/rise/scale/collapse、`Enter`/`Exit`/`Remove`、可取消/等待的 `AetherMotionHandle`、延迟/错峰、减少动效、`Collapse` 需已知高度；仅动画目标元素自身、不触碰子元素；与 Web 差异：无 WAAPI/CSS keyframes，调度器约 16ms 或 `Advance` 驱动） |
| 页面/路由切换编排 | `Aether.transition.mount(container, options)`（opt-in，路由无关；`go` / `cancel` / `destroy` / `whenIdle`，`enter`/`exit`/`motion`/`focus`/`scroll`/`ariaBusy`，生命周期回调） | 未实现 | 未实现 | 未实现 | `AetherViewTransition.Mount(container, options)` / `AetherViewTransitionController`（opt-in，路由无关；`Go` / `Cancel` / `CompleteImmediately` / `Destroy` / `Advance`、`AetherViewTransitionOptions`、handle/事件与 `AccessibleRole` / `AccessibleName` / `AccessibleDescription` / `IsBusy`；同步/异步 render、latest wins、焦点与滚动复位、减少动效） |
| 跨页面/路由保留 keep-alive | 组件根节点 `data-ae-keep-alive="key"` + `Aether.transition` 的 `keepAlive` 选项（`context.keepAlive` / `keepAliveKeys`、`releaseKeepAlive` / `getKeepAliveKeys`、`aether:keep-alive:release`） | 未实现 | 未实现 | 未实现 | `AetherElement.KeepAlive` / `KeepAliveKey` + `AetherViewTransition`（默认识别 `KeepAliveEnabled`、`AetherKeepAliveSlot` 占位、render 上下文 `HasKeepAlive` / `TryGetKeepAlive`、`ReleaseKeepAlive` / `ClearKeepAlive`、`ReplayKeepAliveAnimation` / `RestoreKeepAliveFocus`） |
| 排列方向 Orientation | `data-ae-orientation="horizontal\|vertical"`（默认 `horizontal`；`.ae-tabs`、`.ae-field-group`、`.ae-fieldset`、`.ae-form-actions`、`.ae-dialog` 等根/分组；Tabs 同步 `aria-orientation` 与方向键） | `Orientation.HORIZONTAL / VERTICAL`（默认横向，`Orientation.fromKey`）；`AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup` | `OrientationHorizontal / OrientationVertical`（默认横向，`Orientation.Key()` / `OrientationFromKey`）；`AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup` | `Orientation.HORIZONTAL / VERTICAL`（默认横向，`Orientation.from_key`）；`AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup` | `AetherOrientation.Horizontal / Vertical`（默认横向，`AetherOrientations.FromKey`）；`AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup` |
| 内容组件 | `.ae-empty-state`、`.ae-stat`、`.ae-summary`、`.ae-detail-header` | `AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`（均遵循 `ContainerMode`；语义色调/封面图 fast 过渡、禁用 55% 变淡；详情头封面图由宿主提供 `BufferedImage`） | `AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`（均遵循 `ContainerMode`；静态即时绘制，图标/封面占位为内置几何装饰，不内嵌子控件，过渡进度由宿主驱动；详情头封面 `image.Image` 由宿主提供） | `AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`（均遵循 `ContainerMode`；静态即时绘制，图标/封面占位为内置几何装饰、不内嵌子控件，过渡进度由宿主驱动；详情头封面 `CoverImage` 由宿主提供原始 RGBA 像素并按 `cover_progress` 淡入，封面始终绘制、不受根容器开关影响） | `AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`（均遵循 `ContainerMode`；图标/封面占位为生成几何网格而非 SVG；详情头封面由宿主提供 `Texture2D` cover-fit 与淡入，436px 宽窄叠排；颜色/封面过渡 fast，减少动效直达终态） |
| 内容面板 | `.ae-content-panel`（`data-ae-align="left\|center\|right"`） | `AetherContentPanel`（`ContainerMode`；标题/正文/操作区、`Align` LEFT/CENTER/RIGHT、Java2D 自绘折行与对齐、禁用 55% 变淡） | `AetherContentPanel`（`ContainerMode`；标题/正文/操作区、`ContentAlign` 左/中/右、即时绘制折行与操作行对齐） | `AetherContentPanel`（`ContainerMode` 默认 `OFF`；标题/正文/操作区、`ContentAlign` 左/中/右、`ContentPanelAction` 操作按钮、自动折行与操作行对齐、`accessible_name` / `accessible_description` 可访问辅助、禁用 55% 透明；即时绘制，不内嵌子组件树或点击事件，宿主通过 `action_bounds()` 命中操作按钮） | `AetherContentPanel`（`ContainerMode`；标题/正文/操作区、`AetherContentAlign` Left/Center/Right、真实 `AetherButton` 操作行、标题/正文/操作对齐） |
| 抽屉 Drawer | `.ae-dialog.ae-drawer`（`data-ae-side="left\|right"`） | `AetherDrawer`（`ContainerMode`；内联 Swing 面板而非原生 `JDialog`，header/body/footer、开合 slow 位移淡入淡出、内部透明 `JScrollPane` 滚动；不接管窗口层级与焦点陷阱） | `AetherDrawer`（`ContainerMode` 容器表面组件；即时绘制面板，header/body/footer、`DrawerSide` 左/右滑入、`OpenProgress` 位移与透明度由宿主驱动、正文折行文本与关闭/页脚操作形状；无计时器、事件分发、焦点陷阱或内部滚动，正文溢出与子控件由宿主在 `BodyBounds()` 内承担） | `AetherDrawer`（`ContainerMode`；即时绘制面板，`DrawerSide` 左/右滑入、标题/正文/页脚操作与关闭按钮、`open_progress` 水平位移与透明度由宿主驱动、`disabled` 55% 透明；`ReducedMotion` 下 `start_open` / `start_close` 直达终态；`body` 为折行文本、超出高度只绘制完整可见行，内部滚动与子控件由宿主在 `body_bounds()` 内承担；关闭与页脚仅形状与可访问辅助字符串，无计时器、事件分发、焦点陷阱或点击处理） | `AetherDrawer`（`ContainerMode`；宽 380、Right/Left 滑入、header/body/footer/页脚操作、slow 过渡、`OpenProgress` 宿主可驱动；正文溢出裁剪由宿主承担） |
| 加载骨架 / 指示器 | `.ae-skeleton`、`.ae-spinner`（orbit/prism/fold/echo） | `AetherSkeleton`（TEXT/BLOCK/CIRCLE、shimmer/静态、减少动效回退）与 `AetherSpinner`（ORBIT/PRISM/FOLD/ECHO、SMALL/MEDIUM/LARGE、角度/进度状态）；均为 Java2D 自绘近似，忽略 `ContainerMode` | `AetherSkeleton`（Text/Block/Circle、宿主驱动 `ShimmerProgress`、`ReducedMotion` 静态回退）与 `AetherSpinner`（Orbit/Prism/Fold/Echo、`Angle`/`Progress` 宿主驱动、`ReducedMotion` 静态轮廓）；均为即时绘制，不绘制容器外壳 | `AetherSkeleton`（`TEXT`/`BLOCK`/`CIRCLE`、宿主驱动 `shimmer_progress` 的 100° 扫光、`ReducedMotion` 静态平面填充、局部 surface/transparency/radius 覆盖）与 `AetherSpinner`（`ORBIT`/`PRISM`/`FOLD`/`ECHO`、`size` 自动匹配描边、`angle`/`progress` 宿主驱动、`ReducedMotion` 静态轮廓、局部覆盖）；均为平面即时绘制，不绘制容器外壳 | `AetherSkeleton`（Text/Block/Circle、100° 网格扫光 `ShimmerProgress`、`ReducedMotion` 静态占位）与 `AetherSpinner`（Orbit/Prism/Fold/Echo、尺寸 16/24/32 自动匹配描边、`Angle`/`Progress` 宿主驱动、2D 网格折线近似）；均为平面加载元素，不读取容器轴 |
| 路径列表编辑器 | `.ae-path-editor`、`Aether.pathListEditor(host, options)`（`CollectionEditor` 别名） | `AetherPathListEditor`（`ContainerMode`；Swing 行组件与紧凑按钮，增删改、行内编辑、空/禁用/错误状态，默认中文文案可覆盖） | `AetherPathListEditor`（`ContainerMode`；即时绘制状态机，宿主驱动 `EnterProgress` / `EditProgress` / `RemoveProgress` / `ErrorProgress`，ASCII 默认文案） | `AetherPathListEditor`（`ContainerMode`；即时绘制状态机，增删改、行内编辑、空/禁用/错误状态、按钮边界查询，宿主驱动 `enter_progress` / `edit_progress` / `remove_progress` / `error_progress`，ASCII 默认文案可覆盖；内部行平面填充无模糊） | `AetherPathListEditor`（`ContainerMode`；包装原生 `AetherTextField` 的添加/行内编辑、移除、空/禁用/错误状态、内置或宿主驱动进度、默认中文文案可覆盖、行仅平面填充） |
| Spatial 2D / 折射 | 可选展示与实验 | 未实现 | 未实现 | 未实现 | 未实现 |

- **JVM / Java Swing 0.1.0**：Java 17 + Swing 零外部依赖；支持鼠标/键盘、左下角 L 形焦点高光（非填充控件保持 primary 主色、非法输入 danger；主/危险填充按钮与选中/开启的复选框、单选、开关等填充控件按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光，约 55%；高对比回退系统实线轮廓）、禁用与过渡，`ContainerMode` 容器表面开关（`GlassCard`、`AetherTabs` 标签栏、顶栏/底栏/侧栏布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherPathListEditor`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`；`AetherSkeleton` / `AetherSpinner` 不读取容器轴）；支持共享排列方向 `Orientation`（`AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup`，默认横向，竖向时标签栏纵列/内容右侧、方向键上下与窄宽裁剪）；暂无页面/路由切换编排与 keep-alive 原语。headless `BufferedImage` 验证 2361 项。已知差异：无真实背景模糊（仅静态近似）、字体映射 `SansSerif` 且未实现系统字号缩放、无障碍/系统偏好需宿主设置、布局外壳不内置 `sticky/fixed` 定位或 720px 断点自动堆叠、表格、代码卡片、图表、路径列表编辑器、内容表面组件、内容面板与抽屉按三档圆角桶归并为 24/10/0（Web 默认表格半径为 16px，摘要条目按 Web `radius-md` 使用 CONTROL 桶 12/6/0）、`AetherDialog` 不是原生 `JDialog`、`AetherSelect` 下拉在真实窗口使用 `JPopupMenu`、`AetherToast` 需宿主定位、未提供 Maven/Gradle 或 JAR 打包；菜单为扁平操作列表（未实现分组标题语义、子菜单与分隔线），表格未实现排序、分页、列固定与行内编辑，代码卡片未实现 Web 的 js/html/css 词法着色与手动复制文本域回退（复制由宿主回调写入剪贴板），图表为 Java2D 自绘（数据表展开纵向增长，未做独立最大高度滚动区，未实现 Web SVG 布局细节与触控缩放），路径列表编辑器使用 Swing 行组件与紧凑按钮（默认中文文案，未提供 `destroy()`，编辑/查看切换会重建行内控件，宿主需重新获取按钮与输入框），空状态/统计卡/摘要/详情页头/内容面板为 Java2D 自绘文本与装饰（未实现 Web 的 SVG 占位与 `letter-spacing`/`clamp()` 视口缩放，详情头封面图由宿主以 `BufferedImage` 提供，摘要条目单行省略而不自动换行，状态/趋势胶囊固定 12px 字号而非响应式缩放，内容面板 `Align` 无过渡动画），抽屉为内联 Swing 面板而非原生 `JDialog`（不接管系统窗口层级/焦点陷阱，默认完整 PANEL 圆角而非 Web 贴边单侧圆角，关闭与页脚按钮为真实 Swing 按钮），加载骨架与加载指示器为 Java2D 自绘近似（骨架扫光为线性渐变条带，指示器不读取 CSS perspective/3D 变换，折叠变体以水平缩放与透明度近似 rotateY，减少动效需宿主设置 `withReducedMotion(true)`）；Spatial 2D 尚未实现。详见 [platforms/jvm/README.md](../platforms/jvm/README.md)。
- **Go 0.1.0**：Go 1.27 仅标准库的即时绘制库，不是完整交互运行时；`CheckProgress`、`SelectionProgress`、`DisplayedFraction`、`DisplayedValue`、`ThumbScale`、`OpenProgress`、`Progress`、`TimerProgress`、`CoverProgress`、`ShimmerProgress`、`Angle` 等过渡状态由宿主驱动，无事件循环与动画计时器；`ContainerMode` 默认 `ContainerOff`，只控制容器外壳绘制（覆盖 `GlassCard`、`AetherTabs` 标签栏、顶栏/底栏/侧栏布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`（抽屉，容器表面组件）与 `AetherPathListEditor`；`AetherSkeleton` / `AetherSpinner` 不绘制容器外壳）；输入框/文本域为绘制层（不含原生输入、光标、选区、IME 与滚动），选择器展开列表需宿主调用 `DrawMenu` 定位，对话框为即时绘制浮层（无模态焦点陷阱），Toast 定时由宿主驱动；布局外壳子项为轻量 `LayoutChild`（不内嵌任意组件树或事件分发，不提供 sticky/fixed、安全区、滚动或 720px 断点自动堆叠）；菜单为即时绘制浮层（无真实滚动条、滚轮事件、子菜单或点击外部收起）；表格为即时绘制数据表（单元格单行文本，不支持换行、自定义单元格、排序、分页、列宽拖拽、表头固定或点击事件，滚动由宿主承载；圆角按 Web `--ae-radius-lg` 取 16/10/0）；代码卡片为即时绘制视图（纯文本绘制，无词法着色、文本选择、光标或独立滚动条交互，`ScrollX` 与 `Copied` 由宿主驱动，剪贴板由 `CopyAction` 回调完成）；图表为即时绘制数据图（不做指针/键盘查值、不渲染可展开数据表、不做淡入动画、不自动计算刻度间隔，未实现缩放/平移，序列最多 4 条，`AddSeries` / `SetSeriesValues` 要求值数量与标签一致）；内容组件为静态即时绘制（`AetherEmptyState` 图标为内置几何装饰，描述按 `\n` 换行、不自动折词，超宽文本按位图字体截断；`AetherStat` / `AetherSummary` 不内嵌子控件、图表或可展开内容，摘要条目为单行键/值与可选元信息，超宽截断由宿主选择合适宽度，操作按钮仅绘制形状由宿主响应；`AetherDetailHeader` 的封面占位为内置折面三角而非 SVG，封面 `image.Image` 由宿主提供并按 cover-fit 采样，`CoverProgress` 淡入由宿主推进、宽/窄叠排（内容宽 < 436px）自动计算，不内嵌子组件树或点击事件）；`AetherContentPanel` 为即时绘制（标题/正文/对齐操作形状按 `ContentAlign` 左/中/右排布与折行，不内嵌子组件树）；`AetherDrawer` 为即时绘制面板（不启动计时器或动画循环，`Open` / `OpenProgress` 由宿主写入，`StartOpen` / `StartClose` 仅标记开合并于减少动效时直达终态；`Body` 为位图字体折行文本而非子组件树，超出可用高度只绘制完整可见行，内部滚动/裁剪与自定义子控件由宿主在 `BodyBounds()` 内承担；关闭按钮与页脚操作仅绘制形状与命名的可访问辅助字符串，不含点击事件、焦点陷阱或键盘分发，宿主通过 `CloseBounds()` / `FooterActionBounds(index)` 命中测试后调用 `Hide()` 等状态方法，非 ASCII 字符仍为占位方框）；`AetherSkeleton` / `AetherSpinner` 为静态即时绘制（`ShimmerProgress` / `Angle` / `Progress` 仅保存宿主写入状态，`ReducedMotion` 回退静态轮廓，prism/fold/echo 用 2D 栅格近似 Web CSS 效果，不绘制外圈文字或无障碍角色）；路径列表编辑器为即时绘制状态机（不含原生输入框、光标、选区、IME、滚动或键盘事件分发，`Input` / `EditBuffer` 由宿主维护，`EnterProgress` / `EditProgress` / `RemoveProgress` / `ErrorProgress` 由宿主结合 `Ease` / `Motion*Ms` / `ReducedMotion` 自行推进，行数超过高度按图像边界裁切，默认 ASCII 文案，允许重复条目）；内置 5×7 位图字体仅覆盖 ASCII（非 ASCII 显示占位方框，普通控件未实现自动换行，代码卡片支持按宽度换行）；无真实背景模糊与背景采样；支持共享排列方向 `Orientation`（`AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup`，默认横向，`OrientationFromKey` 未知值回退横向，竖向键盘上/下与命中/裁剪随方向更新）；暂无页面/路由切换编排与 keep-alive 原语；Spatial 2D 尚未实现。验证为 `go vet ./...` 与 `go test ./...`（`tokens_test.go` 校验 tokens/表面/容器开关与控件尺寸，`render_test.go` 断言渲染、控件状态、容器模式、布局外壳、菜单、表格、代码卡片、图表、内容组件、详情页头/内容面板/抽屉、加载骨架/指示器、路径编辑器与输入/浮层控件），详见 [platforms/go/README.md](../platforms/go/README.md)。
- **Python 0.1.0（`aether_ui`）**：位于 [platforms/python/](../platforms/python/README.md)，Python 3 标准库零第三方依赖的即时绘制包，对应 `language/v0.1.0`。覆盖 token/色卡/主题、`resolve_surface` 表面解析、`ContainerMode` 容器表面开关（默认 `OFF`；`GlassCard`、`AetherTabs` 标签栏、布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`、`AetherDrawer`、`AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader`、`AetherContentPanel`、`AetherPathListEditor`、`AetherTable`、`AetherCodeCard` 与 `AetherChart` 的根/容器外壳遵循开关；`AetherSkeleton` / `AetherSpinner` 为平面加载元素、不绘制容器外壳；`AetherMenu`、`AetherSelect` 下拉、`AetherDialog` 与 `AetherToast` 浮层及按钮、输入、文本域、开关、标签、复选框、单选、滑块、进度条与提示条等控件保持自身表面）、纯标准库 RGBA Canvas 绘制核心与内置 5×7 位图字体，以及基础组件 `GlassCard`、`AetherButton`、`AetherBadge`、`AetherSwitch`、`AetherLabel`；交互控件 `AetherCheckbox`、`AetherRadio` / `AetherRadioGroup`、`AetherFieldGroup`、`AetherSlider`、`AetherProgress`、`AetherAlert`、`AetherTabs`；高级输入与浮层 `AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherDialog`、`AetherToast`；内容与路径 `AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`（含 `ContentAlign`）、`AetherPathListEditor`；数据展示 `AetherMenu`、`AetherTable`、`AetherCodeCard`、`AetherChart`；布局与加载 `AetherTopbar`、`AetherBottombar`、`AetherSidebar`、`AetherDrawer`、`AetherSkeleton`、`AetherSpinner`。支持共享排列方向 `Orientation`（`AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup`，默认横向，`Orientation.from_key` 未知值回退横向，竖向键盘上/下与命中/裁剪随方向更新）；暂无页面/路由切换编排与 keep-alive 原语。验证为 `platforms/python` 下 `python3 -m unittest discover -s tests`（140 项，读取 `foundations/tokens.json` 逐项校验，覆盖渲染像素、各组件状态与局部覆盖、`ContainerMode` 与浮层表面、排列方向/竖向 Tabs/分组、SPDX 头与零第三方依赖检查），并可运行 `showcase` 导出展示 PNG（含内容、数据展示、布局、抽屉与加载组件卡片）。已知限制：无事件循环与动画计时器，交互状态与过渡/定时进度（`check_progress`、`selection_progress`、`displayed_fraction`、`displayed_value`、`thumb_scale`、`knob_progress`、`open_progress`、`progress`、`timer_progress`、`cover_progress`、`enter_progress` / `edit_progress` / `remove_progress` / `error_progress`、`shimmer_progress`、`angle` 等）由宿主按 `ease` / `MOTION_*` / `reduced_motion` 驱动，辅助方法只做确定性状态切换；位图字体仅覆盖 ASCII（非 ASCII 为占位方框，普通控件未实现自动换行，无 CJK 断行与词法着色）；`AetherContentPanel` 为即时绘制（不内嵌子组件树或点击事件，标题/正文/操作按钮仅绘制形状与可访问辅助字符串，点击由宿主通过 `action_bounds(index)` 命中测试）；布局外壳与抽屉为轻量即时绘制（布局外壳只持有 `LayoutChild` 标签与宽高、不内嵌任意组件树，不提供 sticky/fixed、安全区或断点自动堆叠；抽屉正文为折行文本、超出高度只绘制完整可见行，内部滚动与子控件由宿主在 `body_bounds()` 内承担）；骨架与加载指示器为静态即时绘制（`shimmer_progress` / `angle` / `progress` 仅保存宿主写入状态，`ReducedMotion` 静态回退，2D 栅格近似 Web CSS 效果）；无真实背景模糊与背景采样（半透明仅在宿主开启 `with_backdrop_blur_available(True)` 时静态近似）；`Canvas` 不提供撤销、图层树、文本选择、滚动或命中测试；`AetherTabs.tab_index_at` 不含滚动，`AetherSelect` 菜单不处理滚轮，`AetherDetailHeader` 的 `CoverImage` 仅接收原始 RGBA 像素，`AetherPathListEditor.remove` 默认将进度结算为 1。详见 [platforms/python/README.md](../platforms/python/README.md)。
- **Unity / C# 当前源码（`com.askaeth.aether-ui`）**：位于 [platforms/unity/](../platforms/unity/README.md)，Unity 2022.3 + UI Toolkit，零外部依赖，命名空间 `Aether.UI`，对应 `language/v0.1.0`。标签 `unity/v0.1.1`，UPM 安装使用 Git URL `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1` 或 GitHub Release 提供的 UPM tarball `com.askaeth.aether-ui-0.1.1.tgz`，发行包白名单为 `Runtime/`、`README.md`、`CHANGELOG.md`、`LICENSE.md` 与 `NOTICE.md`（含 [Unity 更新日志](../platforms/unity/CHANGELOG.md)，不含 `Tests/` 与 `tools/`），详见 [Unity 0.1.1 发布说明](release-unity-v0.1.1.md)。`Runtime/Core/` 覆盖 token、五套配对色卡（260 色值）、主题与局部覆盖、表面解析（表面四档 × 透明档 × 无障碍回退、`ContainerMode`）、圆角与动效；`Runtime/Components/` 提供 UI Toolkit 视觉基础（`AetherStyle`、`AetherElement`、`AetherFocusHighlight`、`AetherMeshBuilder`、`AetherSurfaceWashElement`、`AetherAnimation`）与完整组件集：首批控件 `AetherCard`、`AetherButton`（Primary / Secondary / Danger / Ghost / Soft / Icon）、`AetherBadge`、`AetherAlert`、`AetherSwitch`、`AetherCheckbox`（含半选）、`AetherRadio` / `AetherRadioGroup`、`AetherFieldGroup`、`AetherOrientation`（共享排列方向）、`AetherSlider`、`AetherProgress`、`AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherTabs` / `AetherTabItem`、`AetherList` / `AetherListItem`；浮层 `AetherDialog`、`AetherDrawer`、`AetherToast` / `AetherToastRegion`、`AetherMenu`；布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`；加载 `AetherSkeleton`、`AetherSpinner`；数据展示 `AetherTable`、`AetherCodeCard`、`AetherChart`；内容表面 `AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`；路径 `AetherPathListEditor`、媒体 `AetherVideoPlayer`（含直播 UI 模式、玻璃控制栏、RenderTexture 生命周期、`IAetherVideoBackend` 可注入与 `UnityEngine.Video` 反射后端）与动态动效辅助 `AetherMotion`（fade/rise/scale/collapse、Enter/Exit/Remove、可取消/等待、减少动效、纯 opt-in 不触碰子元素），以及页面/视图切换编排与跨页保留 `AetherViewTransition`（`Mount`/`Go`、latest wins、焦点/滚动复位、减少动效、`AetherKeepAliveSlot` 占位与 `AetherElement.KeepAlive` / `KeepAliveKey` 缓存恢复，路由/数据仍由项目负责），含左下角 L 形焦点高光（非填充 primary / 非法输入 danger / 填充控件按填充亮度自适应）、`ContainerMode` 默认 `Off`（容器范围见上表；`AetherSkeleton` / `AetherSpinner` 为平面加载元素，`AetherDialog` / `AetherToast` / `AetherMenu` 浮层保持自身表面，`AetherMotion` 为纯辅助类不读取容器轴）与 `AccessibleName` / `AccessibleDescription` / `AccessibleRole` 基础无障碍字段。Unity Editor 6000.7.1f1 批处理通过 11 个套件共 9869 项检查。已知限制：UI Toolkit 无真实背景模糊/背景采样（半透明表面只绘制解析填充并显式标记 `BackdropBlurFallbackActive` / `FallbackReason`）、无 CSS `box-shadow` 柔影与内阴影（从不绘制实线边框与内阴影）、无 UXML/USS 资源与 SVG 渲染器、无内置等宽/CJK 字体与代码语法高亮、`AetherTextField` / `AetherTextArea` / 路径输入包装内置 `TextField`、`AetherSelect` 下拉为同树绝对定位菜单且无内置滚动、`AetherTabs` 仅标签栏与可选内容宿主、布局外壳无 `sticky/fixed` 定位（侧栏支持 720px 宿主驱动堆叠）、表格单元格单行且无排序/分页/列宽拖拽/行内编辑、代码卡片无语法高亮（复制走宿主回调）、图表无指针 tooltip/缩放平移、无障碍读屏节点与系统偏好由宿主接入；`AetherMotion` 为纯 opt-in 动态进出场辅助（无 Web Animations API / 合成器 CSS keyframes / CSS class 层叠，减少动效来自 `AetherTheme.ReducedMotion`，仅动画目标元素本身）；`AetherViewTransition` 为纯 opt-in 编排原语（不含路由表/URL/历史，不接管既有组件动画，仅管理容器直接视图子元素、无额外容器表面/阴影/包装层，无 Web View Transitions 快照层，帧由 UI Toolkit 调度器约 16ms 或 `Advance` 驱动，减少动效来自主题/选项）；keep-alive 保留同一 `VisualElement` 实例、内部状态、输入值、事件订阅与子树，恢复时还原过渡相关内联样式快照但不写入 `width`/`position`、不冻结布局尺寸；`AetherOrientation` 与 `AetherFieldGroup` 支持横向/竖向排列、方向键与窄宽裁剪；`AetherVideoPlayer` 的 Unity 反射后端依赖宿主启用内置 `com.unity.modules.video`（不捆绑播放库），直播判定仅基于 URL 协议/流式扩展名或后端标志且无 DVR 窗口/直播边缘/字幕轨道解析，全屏依赖 `Screen.fullScreen` 或宿主回调；Spatial 2D 与其余通用媒体组件（媒体列表等）尚未实现，嵌套表面自动分层混色与 CSS `letter-spacing` / `clamp()` 未实现，UI Toolkit 逻辑像素未实现系统字体缩放、安全区适配或通用响应式断点自动重排（仅侧栏 720px 与详情头 436px 宽窄叠排）。详见 [platforms/unity/README.md](../platforms/unity/README.md)。
- 各端未实现范围与平台特有差异以对应平台 README 为准；共享语义和降级原则见[跨平台设计基础](cross-platform-design-foundation.md)。

## 依赖与初始化

`aether.css` 内置全部变量，直接提供表面、圆角、空间姿态和原生输入控件样式。`aether-tokens.css` 供只需要设计变量的页面单独使用。双击 [快速上手页](../showcase/quickstart.html) 可试用并复制完整页面；组件与 API 目录见 [COMPONENTS.md](../platforms/web/COMPONENTS.md)。

`aether.js` 用 `defer` 加载一次，在 DOM 就绪时扫描已有标签页、下拉菜单、对话框/抽屉及其打开按钮，并为缺少角色的开关补充 `role="switch"`。之后新增的节点立即应用样式；需要脚本增强的结构应在首次扫描前放入文档，动态插入时由页面自行绑定行为、维护 ARIA 状态和焦点。`Aether.toast(message)` 可在初始化后随时调用，在右下角礼貌播报纯文本；每条持续 4 秒，最多同时显示 3 条。`Aether.confirm(options)` 在危险操作前打开确认对话框（详见 [确认框 ConfirmDialog](#确认框-confirmdialog)）。

经典的 `defer` 脚本按声明顺序执行，但宿主的原生 module 入口与经典 `defer` 脚本的调度不保证先后。`Aether.ready` 是 `aether.js` 提供的 Promise，在核心与所有经典 `defer` 媒体脚本执行完毕（`DOMContentLoaded`）后 resolve；若文档加载时已就绪，则以微任务立即 resolve。命名空间 `Aether` 本身仍要等 `aether.js` 执行后才存在，module 入口应先等待文档就绪（或轮询 `window.Aether`）再 `await Aether.ready`；经典脚本可在 `DOMContentLoaded` 回调中同样等待后再挂载 `Aether.media` 视图：

```html
<script src="./aether.js" defer></script>
<script src="./media/player.js" defer></script>
<script type="module">
  if (document.readyState === 'loading') {
    await new Promise(resolve => document.addEventListener('DOMContentLoaded', resolve, { once: true }));
  }
  await window.Aether.ready;
  const player = Aether.media.createPlayer(document.querySelector('audio'));
</script>
```

## 状态与可访问性

所有组件和装饰层在各状态下都保持平整，禁用内阴影。用左上受光切面、短距离单向外投影和清晰轮廓区分位置与操作结果；聚焦使用左下角 L 形半边长高光（左边缘下半 50% + 底边缘左半 50%，向中点渐隐），不绘制虚线、整圈焦点环或四边阴影：非填充控件保持 primary 主色高光（非法输入改用 danger），填充 primary/danger 的主色按钮与选中/开启的开关、复选框、单选等填充控件按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光（约 55%）；高对比/强制颜色改用清晰系统实线轮廓。`--ae-edge` 为兼容已有阴影组合保留透明占位。

| 状态 | 应有反馈 | 检查方法 |
| --- | --- | --- |
| 默认、悬停、按下 | 柔彩磨砂面以受光切面与短距离单向外投影区分层级；按下轻微收缩并自然回弹，松开和快速反向切换均平滑衔接。组件用自身反馈代替浏览器蓝色触摸高亮，键盘焦点保持清晰 | 触摸、键盘也能完成同一动作；悬停时页面不跳动 |
| 聚焦、选中 | 键盘焦点立即显示左下角 L 形半边长高光（左边缘下半 50% + 底边缘左半 50%，向中点渐隐），无虚线、无整圈焦点环、无四边阴影：非填充控件保持 primary 主色高光（非法输入用 danger），填充 primary/danger 的主色按钮与选中/开启的开关、复选框、单选等填充控件按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光（约 55%）；范围滑块（`.ae-range`）的键盘焦点同样落在拇指左下角的 L 形高光（按填充明暗自适应）；非交互容器不绘制焦点框；高对比与强制颜色改用清晰系统实线轮廓；Web / JVM / Go / Python / Unity 五端一致。选中另有形状、图标或底色与语义状态，并用过渡衔接入场和取消 | Tab / Shift+Tab 按阅读顺序进出，焦点不被圆角、滚动区或浮层遮挡；快速反向切换不中断可见反馈 |
| 禁用、只读 | 优先用原生 `disabled` 禁止操作，解释恢复条件；允许复制的文字用 `readonly` | 禁用项无法误触；仅写 `aria-disabled` 时需页面主动阻止行为 |
| 加载、空、失败 | 忙碌区域用 `aria-busy`，阻止重复提交；空列表交代下一步；失败保留输入与重试入口 | 状态结束恢复操作，读屏能获得结果；超时后仍可找到错误信息 |

以 WCAG 2.2 AA 为验收目标：普通文字与实际背景至少 **4.5:1**，大字（常规 ≥18pt 或粗体 ≥14pt）至少 **3:1**；辨识控件和状态所需的图形、边界与焦点指示对相邻颜色至少 **3:1**。操作目标按至少 24×24 CSS px 或满足间隔例外检查；触控布局优先 44×44 或平台更大要求，可扩大关联标签的热区。验证 200% 字号与 320 CSS px 窄屏。分别打开高对比、减少动态效果和减少透明度，检查文字、轮廓、选择标记与焦点。全局透明度对照使用 `mica`、`frosted`、`ultra`；确认相邻档位逐步降低填充不透明度，并单独验证 `reduced` 回退。用读屏核查名称、角色、值、状态及播报次数。

## 表面与动作

```html
<article class="ae-card ae-tint-mist" data-ae-container="on">
  <h2>今日专注</h2>
  <button type="button" class="ae-btn ae-btn-primary">开始专注</button>
  <button type="button" class="ae-btn">修改目标</button>
</article>
```

- 按钮由浅色斜切面提示方向；开关与滑块用柔角短板，徽标用紧凑矩形。标签页选中时同时显示短光带、强调色和 `aria-selected="true"`，键盘焦点仍由左下角 L 形高光标明（非填充控件保持 primary 主色高光；主色/危险填充按钮与选中/开启的开关、复选框、单选及滑块拇指按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光，约 55%）。
- 全局在 `<html>` 设置 `data-ae-surface="solid|mica|frosted|ultra"`；省略时默认 `frosted`。卡片、按钮、输入控件、状态提示、表格、标签页、菜单、对话框、Toast、图表与代码卡片都读取此模式。单个绘制表面的组件可设置同名属性覆盖根级模式，移除局部属性后恢复跟随。容器型组件另受 `data-ae-container` 容器表面开关控制（默认关闭，见「容器表面开关」）。
- `solid` 为纯色无模糊；`mica` 为云母质感（浅/深色材质 alpha 基准 0.84 / 0.88，模糊 10px）；`frosted` 为默认磨砂（浅/深色材质 alpha 基准 0.40 / 0.52，模糊 20px）；`ultra` 为高透玻璃（浅/深色材质 alpha 基准 0.18 / 0.30，模糊 28px）。Surface fill 与 `data-ae-transparency` 的普通透明档位组合；`data-ae-transparency="reduced"`、系统减少透明度、高对比及强制颜色仍优先回退到不透明样式。
- 嵌套表面最多自动区分 3 层：每层相对父表面混入 Mist / Iris / Peach 邻近色（12% / 18% / 22%），并按材质逐层提高背景不透明度，封顶 100%。文字、图标和控件本身不降低不透明度；带显式 `data-ae-surface` 的子表面跳过自动材质层级。
- 表面模式只控制底色与背景模糊；屏幕空间折射属于独立设计轴。旧 `.ae-soft`、`.ae-glass`、`.ae-solid` 仍可用于表达底色或阴影意图。卡片内用独立按钮执行动作，跳转使用真实链接。
- 给卡片、普通按钮、文本框、选择框、`[role="tablist"]`、菜单或对话框本身追加 `.ae-tint-iris`、`.ae-tint-mist`、`.ae-tint-peach` 或 `.ae-tint-mint`，选择局部主染色。嵌套控件独立取色；主操作、危险操作和语义状态保留当前色卡的专用配色：主按钮以 `primary` 作彩色玻璃底（`solid/mica/frosted/ultra` 填充最低为 100% / 92% / 86% / 82%），危险按钮使用 `danger`，成功/警告/危险提示保留对应状态底色；文字和图标保持不透明并维持可读对比度。
- `.ae-btn` 默认次按钮；`.ae-btn-primary` 强调一组内的主要动作，`.ae-btn-soft` 用于次强调，`.ae-btn-ghost` 用于低权重操作，`.ae-btn-danger` 配明确后果，如「删除记录」。不可逆动作先确认，初始焦点给安全选项。
- `.ae-btn-sm`、`.ae-btn-lg` 调整尺寸；`.ae-btn-icon` 仅图标时提供 `aria-label` 并隐藏装饰 SVG 的读屏语义。普通按钮用 Enter 或空格激活；切换型按钮维持稳定名称，用 `aria-pressed` 表达状态。

## 输入与选择

```html
<label for="goal">专注目标（分钟）</label>
<input class="ae-input" id="goal" type="number" min="5" max="90" required aria-describedby="goal-help">
<p id="goal-help">请输入 5 到 90 之间的整数。</p>
<label>提示音<select class="ae-select"><option>风铃</option><option>海浪</option></select></label>
<label>备注<textarea class="ae-textarea" rows="3"></textarea></label>
<label><input class="ae-switch" type="checkbox" role="switch"> 播放提示音</label>
<label><input class="ae-check" type="checkbox"> 记住选择</label>
<fieldset style="border:0">
  <legend>休息时间</legend>
  <label><input class="ae-radio" type="radio" name="rest" value="5" checked> 5 分钟</label>
  <label><input class="ae-radio" type="radio" name="rest" value="10"> 10 分钟</label>
</fieldset>
<label>音量<input class="ae-range" type="range" min="0" max="100" value="70"></label>
```

可见标签独立于占位符。必填和取值范围写清楚；验证失败时在控件设 `aria-invalid="true"`，将修正建议与帮助文字一起用 `aria-describedby` 关联，提交时定位首个错误，修正后清除错误状态。

单行输入框和选择框的默认大圆角为胶囊，多行文本框默认使用圆角矩形；subtle 为小圆角矩形，none 为直角矩形。控件两端不绘制模糊椭圆装饰，单个控件可用 `data-ae-radius` 覆盖全局档位。默认、悬停、聚焦和报错均使用平滑磨砂底与左上受光切面，状态改变通过底色、边缘色和短距离单向外投影过渡；不绘制两端光斑、四周环绕光或内阴影。报错用危险色配合关联说明，键盘聚焦保留错误状态并使用 danger 左下角 L 形焦点高光（高对比/强制颜色用清晰系统实线轮廓）；在浅色、深色和 320 CSS px 窄屏下检查轮廓、可读性与焦点反馈。

即时开关与多选框以原生 `checked` 为准，空格切换；互斥项共用 `name`，方向键选取。开启/选中的开关、复选框与单选的填充态焦点 L 高光按填充明暗自适应（深色填充用浅色高光，浅色填充用深色半透明高光，约 55%），未选中/未开启时保持 primary 主色高光。范围控件用方向键调整，必要时显示当前值与单位，并在 `input` 事件中同步 `aria-valuetext`。`.ae-range` 自动获得当前进度：`aether.js` 在初始化与 `input` / `change` 时同步 `--played` 百分比，轨道上用当前主色叠加已走过部分，未走过部分保留轨道语义。滑块容器自身完全透明，不设置背景色、阴影或背景模糊/滤镜，放在有色卡片上不产生材质带；键盘 `:focus-visible` 只在拇指左下角绘制 L 形半边长焦点高光（拇指为 primary 填充，按填充明暗自适应：深色填充用浅色高光，浅色填充用深色半透明高光，约 55%），不绘制虚线、整圈焦点环或四边阴影，鼠标点击聚焦不显示焦点高光；强制颜色下轨道与滑块改用系统 Highlight / ButtonText / Canvas 区分，键盘焦点在拇指上保留系统实线轮廓。选择框保留系统弹层，文本框允许中文输入法完成组词再响应快捷键。

## 全局透明度与局部覆盖

用根级 `data-ae-transparency` 一处切换公共组件表面；省略时默认为 `mica`。三档调整组件面填充、柔彩洗色、对话框遮罩与表格/标签/操作状态面的不透明度；材质类别、语义颜色、文本与图标保持各自规则。`mica` 是较实的默认云母，`frosted` 是半透明磨砂，`ultra` 是超高透明磨砂，透明度依次增加。浅色和深色主题分别维护可读性基准。

```html
<html data-ae-transparency="frosted">
  <article class="ae-card" data-ae-container="on">
    <button class="ae-btn">跟随全局：半透明磨砂</button>
    <input class="ae-input" data-ae-transparency="ultra" aria-label="局部超高透明输入">
  </article>
</html>
```

任意组件表面可用相同的 `data-ae-transparency` 属性并选择 `mica`、`frosted` 或 `ultra` 显式覆盖根级值；移除后恢复跟随。新增的 `.ae-stat`、`.ae-list`、`.ae-empty-state`、`.ae-detail-header`、`.ae-summary`、`.ae-drawer`、`.ae-table` 与 `dist/media/` 媒体卡片同样读取这一档位，并共用减少透明度与高对比实色回退。`data-ae-transparency="reduced"` 是独立的无障碍安全回退：它优先于视觉档位和组件局部覆盖。系统 `prefers-reduced-transparency: reduce`、高对比偏好、强制颜色模式，或缺少背景模糊/颜色混合支持时，也使用实色背景；强制颜色由系统配色接管。减少透明度时仍保留状态标记和可见键盘焦点。

## 容器表面开关

容器型组件自带的背景、渐变、背景模糊与阴影由容器表面开关控制，各端共享同一语义：**默认关闭**；全局/主题设置可被单组件局部覆盖，局部覆盖优先，清除后恢复跟随；只作用于命中容器型组件自身，**不向普通子元素继承**；关闭只移除容器外壳，不改变表面模式、透明度、圆角、色卡规则、无障碍实色回退与内部状态/布局；按钮、输入、选择、开关、滑块、徽标、提示条等控件，以及菜单、对话框、Toast 浮层保持自身表面。Qt 的 `AetherTheme.containers` 默认为 `false`，可用 `AetherCard.container` 覆盖单个卡片。其余五端映射为 Web `data-ae-container="on|off"`（默认 `off`）、JVM `ContainerMode.ON / OFF`（默认 `OFF`）、Go `ContainerOn / ContainerOff`（默认 `ContainerOff`）、Python `ContainerMode.ON / OFF`（默认 `OFF`，`Theme.with_container_mode` 与组件级 `set_container_mode_override`）、Unity `AetherContainerMode.Off / On`（默认 `Off`，`AetherTheme.WithContainerMode` 与组件级 `SetContainerModeOverride`）。各端容器范围：Web 见下段；JVM 为 `GlassCard`、`AetherTabs` 标签栏、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherPathListEditor`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel` 与 `AetherDrawer`（`AetherSkeleton` / `AetherSpinner` 不读取容器轴）；Go 为 `GlassCard`、`AetherTabs` 标签栏、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`（抽屉，容器表面组件）与 `AetherPathListEditor`（`AetherSkeleton` / `AetherSpinner` 不绘制容器外壳）；Python 为 `GlassCard`、`AetherTabs` 标签栏、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherDrawer`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherPathListEditor`、`AetherTable`、`AetherCodeCard` 与 `AetherChart`（`AetherSkeleton` / `AetherSpinner` 为平面加载元素，不绘制容器外壳；`AetherMenu`、`AetherSelect` 下拉、`AetherDialog` 与 `AetherToast` 浮层保持自身表面，按钮、输入、文本域、开关、标签、复选框、单选、滑块、进度条与提示条等控件保持自身表面；`AetherTabs` 不内嵌内容面板）；Unity 为 `AetherCard`、`AetherTabs` 标签栏、`AetherList`、`AetherDrawer`、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`（封面始终保留）、`AetherContentPanel`、`AetherPathListEditor` 与 `AetherVideoPlayer`（OFF 时不绘制背景、洗色/高光、模糊与阴影，保留布局、内边距、圆角、色卡与内部状态，`AetherDialog`、`AetherToast` / `AetherToastRegion`、`AetherMenu` 浮层及控件与 `AetherSelect` 下拉菜单保持自身表面，`AetherSkeleton` / `AetherSpinner` 为平面加载元素不读取容器轴，`AetherMotion` 为纯辅助类不读取容器轴，不改变表面 / 透明 / 圆角解析）。

Web 容器型组件自带的背景、渐变、背景模糊与阴影由 `data-ae-container` 控制，默认 `off`。关闭时下列容器不再绘制外壳表面：`.ae-card`、`.ae-content-panel`、`.ae-topbar`、`.ae-bottombar`、`.ae-sidebar`、`.ae-stat`、`.ae-list`、`.ae-path-editor`、`.ae-empty-state`、`.ae-detail-header`、`.ae-summary`、`.ae-table` 与 `.ae-tabs [role="tablist"]`；其中 `.ae-table` 的表头与行填充同时透明，空间版 `.ae-spatial-panel.ae-card` 的背景伪元素也透明。按钮、输入框、选择框、开关、滑块、徽标、提示条等控件，以及 `.ae-menu`、`.ae-dialog`、`.ae-toast` 浮层保持自身表面，不受开关影响。

在 `<html>` 上设置 `data-ae-container="on"` 可全局启用；单元素上的 `data-ae-container="on"` / `off` 局部覆盖根级设置。该属性只作用于命中容器类或角色的元素自身，不从普通祖先继承：结构卡片可局部 `on`，其内部列表、表格、标签栏等仍保持默认 `off`。容器开关只决定是否绘制容器外壳；开启后，局部或全局的 `data-ae-surface`（材质与背景模糊）、`data-ae-transparency`（透明度档与实色回退）、`data-ae-radius`（圆角）与色卡继续生效，减少透明度、高对比与强制颜色回退也不变。由脚本生成的 `.ae-card`（图表卡片、代码卡片、媒体组件卡片）同样按根级开关决定；需要全局显示时启用根级 `on`，静态结构卡片则可在元素上局部开启。脚本生成的 Transport 卡片还支持通过 `mountTransport(..., { surface: 'none' })` 在根级开启时单独关闭自身容器表面（等价于在生成的根节点局部设置 `data-ae-container="off"`），不影响外层 `.ae-bottombar` 等宿主容器或内部控件、进度轨道与焦点样式。

```html
<!-- 默认关闭：容器不绘制背景、模糊与阴影 -->
<article class="ae-card">…</article>

<!-- 局部开启结构卡片；内部列表、表格等容器保持默认 off -->
<article class="ae-card" data-ae-container="on">
  <ul class="ae-list">…</ul>
</article>

<!-- 全局开启；单个容器可用 off 再关闭 -->
<html data-ae-container="on">
  <section class="ae-card" data-ae-container="off">…</section>
</html>
```

## 局部圆角与 Spatial 2D

在 `<html data-ae-radius="subtle">` 选择全局等级。`default` 为大圆角，`subtle` 为小圆角，`none` 为直角；面板 / 普通控件 / 微型元素在 subtle 档分别取 10 / 6 / 3 px，none 档取 0。单行输入框和选择器将 default 档呈现为胶囊、subtle 档呈现为 6 px 圆角矩形、none 档呈现为矩形；多行文本域在 default 档使用圆角矩形（不使用胶囊），subtle 为 6 px 小圆角矩形，none 为直角矩形。表格本体、表头首行与末行的四个外角共同继承当前表格圆角，避免主题色单元格覆盖角部。省略根属性时全局为 `default`。给绘制表面的控件单独标记 `data-ae-radius` 即可优先采用局部等级，包括显式 `default`；移除后立即恢复跟随。动态添加的控件、对话框和轻提示也遵循这一规则。

```html
<!-- 全局为 subtle 时：外卡直角，内嵌按钮 6px，输入框覆盖为胶囊 -->
<article class="ae-card" data-ae-container="on" data-ae-radius="none">
  <label>任务<input class="ae-input" data-ae-radius="default"></label>
  <button class="ae-btn" type="button">保存</button>
</article>
```

自绘表面用 `.ae-radius-panel`、`.ae-radius-control` 或 `.ae-radius-micro` 接入相应档位，默认轮廓由页面提供。卡片、按钮、表单控件、`.ae-menu` 与菜单项、`.ae-dialog`、抽屉、`.ae-table`、`.ae-list`、`.ae-list-item`、`.ae-stat`、`.ae-empty-state`、`.ae-detail-header`、`.ae-summary`、`.ae-skeleton` 与 `[role="tablist"]` 都可逐个选择。圆角只跟随该表面及其装饰，子组件和兄弟组件各自决定。

[空间版对照演示](../showcase/index.html#spatial) 使用 `aether.css` 的局部开关。下面的开关只控制这一个侧栏；两个开关由页面处理，初始都可用，呼吸默认关闭。

```html
<label>透视 <input type="checkbox" class="ae-switch" checked
  onchange="document.getElementById('plan-scene').dataset.aeSpatial = this.checked ? 'on' : 'off'"></label>
<label>呼吸浮动 <input type="checkbox" class="ae-switch"
  onchange="document.getElementById('plan-scene').dataset.aeBreathe = this.checked ? 'on' : 'off'"></label>
<div id="plan-scene" class="ae-spatial-scene" data-ae-spatial="on" style="max-width:20rem;margin:2rem auto">
  <aside class="ae-card ae-tint-mist ae-spatial-panel" data-ae-container="on" data-ae-pose="sidebar" data-ae-radius="subtle">
    <h2 data-ae-depth="far">今日计划</h2>
    <label>目标（分钟）<input class="ae-input" type="number" value="45"></label>
    <nav data-ae-depth="near" aria-label="计划操作" style="margin-top:1rem">
      <a class="ae-btn" href="#records" data-ae-radius="none">查看记录</a>
    </nav>
  </aside>
</div>
<section id="records"><h2>专注记录</h2></section>
```

- 一组 `.ae-spatial-scene` 与直接子元素 `.ae-spatial-panel` 对应一个可独立开关的组件。侧栏用 `data-ae-pose="sidebar"`，摘要卡用 `card`，工具栏用 `dock`。保留 `.ae-card` 和染色类即可沿用同款磨砂；面板的 `::before` 用于独立绘制背景。面板姿态以 2D 仿射矩阵近似原 3D 投影（侧栏为水平压缩加轻微斜切，卡片保留横纵倾斜，工具栏为纵向压缩），不启用 `perspective` 与 `transform-style: preserve-3d`，避免 Chrome 把 3D 合成层按 1× CSS 像素光栅化后再放大产生边缘锯齿；面板始终是平面合成，避免在面板上设置 `filter`、`opacity` 小于 1 或 `overflow: hidden`，以免压平子层。
- 直接子元素用 `data-ae-depth="far"`（4）或 `near`（16），整组图文和控件可放在同一层。普通行内文字用块级或 `inline-block` 容器承载。未标记的内容随面板投影。层深不再使用 `translateZ`，而是沿当前姿态方向做 2D 位移（位移量 = `--ae-depth-near` / `--ae-depth-far` × `--ae-spatial-depth-x` / `--ae-spatial-depth-y`），保留近远层视差。为键盘焦点和变形后的命中区留足空间。展开下拉菜单时，面板保持原有姿态，菜单及其祖先提升 `z-index` 堆叠顺序以保障菜单可见和可点。
- 仅当场景同时设置 `data-ae-spatial="on"` 与 `data-ae-breathe="on"` 时浮动。悬停、按下或焦点进入时暂停，`prefers-reduced-motion: reduce` 时静止。移除呼吸属性或设为 `off` 即停；移除 `data-ae-spatial` 属性或设为 `off`，整组恢复平面。降低透明度沿用实色回退，高对比、强制颜色、缺少 `translate` 属性或 `:has()` 时使用平面版，保证下拉菜单的命中顺序。
- 姿态覆盖：在 `.ae-spatial-scene`（或单个 `.ae-spatial-panel`）上设置 `--ae-spatial-tilt`（2D `matrix()`）、`--ae-spatial-shift`（水平位移，百分比或长度）与 `--ae-spatial-depth-x` / `--ae-spatial-depth-y`（无单位深度投影系数，即每 1 逻辑单位层深的 2D 位移）即可调整姿态与层深视差，未设置的项沿用当前 `data-ae-pose` 的默认值。旧的 `--ae-spatial-perspective`、`--ae-spatial-sidebar`、`--ae-spatial-card`、`--ae-spatial-dock` 仍保留为设计令牌（供 `token-check` 校验与文档引用），但不再驱动 Web 姿态；Web 的空间效果已是 2D 仿射近似，不再有梯形透视汇聚。

## Web 侧栏、浮层、输入与分页

[侧栏、浮层、输入与分页](../platforms/web/COMPONENTS.md#web-controls) 包含标准导航结构、浮层焦点行为、搜索选择器、数字步进、日期时间选择和分页事件。可打开 [组件画廊](../showcase/index.html#components/navigation) 操作示例。向页面动态插入新片段后调用 `Aether.enhance(container)`，已有控件不会重复初始化。

## 布局外壳 Topbar / Bottombar / Sidebar

常规 2D 页面使用 `.ae-topbar`、`.ae-bottombar` 与 `.ae-sidebar` 搭建顶栏、底栏和纵向侧栏。三者在容器表面开启时（根级或元素级 `data-ae-container="on"`；默认 `off` 不绘制表面）直接继承 Aether 磨砂表面：读取当前 `data-ae-surface` 与 `data-ae-transparency`，支持 `.ae-glass`、`.ae-soft`、`.ae-solid` 和 `.ae-tint-*`，并复用全局或局部 `data-ae-radius`、嵌套表面分层、减少透明度、高对比/强制颜色与减少动效回退。它们不绘制实线边框或内阴影，只保留单方向柔和外投影。

```html
<header class="ae-topbar" data-ae-container="on" style="justify-content:space-between">
  <a class="ae-btn ae-btn-ghost" href="#home">Aether</a>
  <nav aria-label="主导航" style="display:flex;flex-wrap:wrap;gap:4px">
    <a class="ae-btn ae-btn-ghost ae-btn-sm" href="#components" aria-current="page">组件</a>
    <a class="ae-btn ae-btn-ghost ae-btn-sm" href="#examples">示例</a>
  </nav>
  <label style="display:flex;align-items:center;gap:8px">免打扰
    <input class="ae-switch" type="checkbox" role="switch" aria-label="免打扰">
  </label>
</header>
<div style="display:flex;flex-wrap:wrap;align-items:flex-start;gap:20px">
  <aside class="ae-sidebar" data-ae-container="on" aria-label="工作区侧栏" style="--ae-sidebar-width:240px">
    <button type="button" class="ae-sidebar-toggle">切换导航</button>
    <nav class="ae-sidebar-nav" aria-label="侧栏导航">
      <span class="ae-sidebar-heading">归雨工作区</span>
      <a class="ae-sidebar-item" href="#components" aria-current="page">概览</a>
      <a class="ae-sidebar-item" href="#examples">示例</a>
    </nav>
    <label style="display:flex;align-items:center;justify-content:space-between">紧凑模式
      <input class="ae-switch" type="checkbox" role="switch" aria-label="紧凑模式">
    </label>
  </aside>
  <main id="home">页面内容</main>
</div>
<footer class="ae-bottombar" data-ae-container="on" style="justify-content:space-between">
  <span>3 项待办</span>
  <button class="ae-btn ae-btn-primary ae-btn-sm" type="button">同步</button>
</footer>
```

- 语义标签：页级顶栏用 `<header class="ae-topbar">`，底栏用 `<footer class="ae-bottombar">`，侧栏用 `<aside class="ae-sidebar">` 并在内部给 `<nav>` 命名（如 `aria-label="主导航"` / `aria-label="侧栏导航"`）。导航项使用真实 `<a href>`，操作使用 `<button>`，开关使用原生 `<input class="ae-switch" type="checkbox" role="switch">` 并保留可见标签或 `aria-label`；当前页链接用 `aria-current="page"`。同一页面避免出现多个未命名的同角色地标，地标内的 `<header>` 不要重复声明 `role="banner"`。
- 顶栏与底栏：`.ae-topbar` / `.ae-bottombar` 为横向 flex，默认 `flex-wrap: wrap`、居中、`gap: 12px`、`width: 100%`、最小高度 56px；直接子项允许收缩并限制在容器宽度内，长文本自动换行，窄屏不会横向溢出。两者默认 `position: sticky`（顶栏 `top: 0`、底栏 `bottom: 0`，层级 20）；加 `data-ae-sticky="off"` 改为静态，添加 `.ae-topbar-fixed` / `.ae-bottombar-fixed` 改为横向铺满视口的固定栏（层级 30，可配合页面内边距使用）。上下左右内边距与 `env(safe-area-inset-*)` 取最大值，适配刘海与圆角屏幕。间距、内边距、最小高度、偏移与层级可用 `--ae-topbar-gap`、`--ae-topbar-padding-block`、`--ae-topbar-padding-inline`、`--ae-topbar-min-height`、`--ae-topbar-top`、`--ae-topbar-z`（底栏对应 `--ae-bottombar-*`）局部覆盖。
- 侧边栏：`.ae-sidebar` 为纵向 flex，默认宽度 `264px`、`max-width: 100%`、`max-height: 100dvh`、`overflow-y: auto` 且 `overscroll-behavior: contain`；内容超高时在自身内部滚动，不把整页拉宽。使用 `--ae-sidebar-width`、`--ae-sidebar-max-width`、`--ae-sidebar-max-height`、`--ae-sidebar-gap` 与 `--ae-sidebar-padding-block` / `--ae-sidebar-padding-inline` 调整宽度、最大尺寸、间距与内边距。720px 以下自动改为全宽、取消最大高度与内部滚动并解除固定宽度，按正常文档流堆叠。
- 表面与无障碍：容器表面开启后三者使用磨砂玻璃表面（默认 `data-ae-container` 关闭时不绘制容器表面），与新增的 `.ae-stat`、`.ae-list`、`.ae-empty-state`、`.ae-detail-header`、`.ae-summary` 及媒体组件一致；可在根级或单个组件上用 `data-ae-surface="solid|mica|frosted|ultra"`、`data-ae-transparency="mica|frosted|ultra"`、`data-ae-radius="default|subtle|none"` 及色卡 `data-ae-palette` 控制；移除局部属性即恢复跟随全局。`data-ae-transparency="reduced"`、系统减少透明度、高对比、强制颜色以及缺少背景模糊支持时回退为实色表面与清晰系统轮廓；`prefers-reduced-motion: reduce` 下不产生额外位移或动画。键盘焦点沿用左下角 L 形半边长高光（向中点渐隐）：非填充控件保持 primary 主色高光，填充 primary/danger 的主色按钮与选中/开启的开关、复选框、单选等填充控件按填充明暗自适应（深色填充用浅色高光，浅色填充用深色半透明高光，约 55%），不绘制虚线、整圈焦点环或四边阴影（非交互容器不绘制焦点框；高对比/强制颜色用清晰系统实线轮廓），按 DOM 顺序在链接、按钮和开关间移动；为固定或粘性栏预留 `scroll-padding`，避免焦点被遮挡。固定高度产生内部滚动时，可为滚动区域补充可聚焦名称，或保证内部控件可键盘滚动且不被裁切。
- 与 Spatial 2D 的关系：空间版演示继续使用 `.ae-spatial-scene[data-ae-spatial="on"] > .ae-spatial-panel[data-ae-pose="sidebar|dock|card"]` 与 `.ae-card`，空间姿态、呼吸和层深行为不受影响（Web 以 2D 仿射近似原透视投影）。常规 `.ae-topbar` / `.ae-bottombar` / `.ae-sidebar` 是平面布局外壳，可与空间版组件同页共存；不要把 `.ae-sidebar` 与 `.ae-spatial-panel` 或 `data-ae-pose` 加在同一元素上，空间姿态面板请继续使用 `.ae-card.ae-spatial-panel`。

## 抽屉 Drawer

抽屉沿用原生 `<dialog>` 与 `data-ae-open` / `data-ae-close` 机制，在右侧滑出；加 `data-ae-side="left"` 改为左侧。用于播放队列、移动端侧栏或临时内容面板。`aether.js` 负责打开、Escape、遮罩点击与退场动画，焦点限制在抽屉内并在关闭后返回触发点。

```html
<button type="button" class="ae-btn" data-ae-open="queue">播放队列</button>
<dialog class="ae-dialog ae-drawer" id="queue" aria-labelledby="queue-title">
  <header class="ae-drawer-header">
    <h2 id="queue-title">播放队列</h2>
    <button type="button" class="ae-btn ae-btn-icon ae-btn-ghost" data-ae-close aria-label="关闭队列">×</button>
  </header>
  <div class="ae-drawer-body">
    <ul class="ae-list" data-ae-container="on"><li><button type="button" class="ae-list-item">曲目一</button></li></ul>
  </div>
  <footer class="ae-drawer-footer"><button type="button" class="ae-btn" data-ae-close>完成</button></footer>
</dialog>
```

`.ae-drawer-body` 在自身内部滚动并保留可读焦点；宽度用 `--ae-drawer-width`、间距用 `--ae-drawer-gap` 调整。抽屉继承全局或局部 `data-ae-radius`、`data-ae-surface`、`data-ae-transparency` 与色卡，减少动效时不做位移动画，高对比与强制颜色下保留可见轮廓和关闭按钮。

## 列表 List 与数据表 DataTable

`.ae-list` / `.ae-list-item` 用于曲目、播放列表、媒体库条目等通用列表；可放在 `ul` 中，也可直接使用 `<button>` 或 `<a>` 作为行。当前项用 `aria-current` 或 `aria-selected="true"`，悬停与选中显示强调条和柔和磨砂底，禁用项降低对比度。行内可组合 `.ae-list-item-leading`、`.ae-list-item-body`（含 `.ae-list-item-title` 与 `.ae-list-item-meta`）和 `.ae-list-item-trailing`。

```html
<ul class="ae-list" data-ae-container="on">
  <li>
    <button type="button" class="ae-list-item" aria-current="true">
      <span class="ae-list-item-leading" aria-hidden="true">♪</span>
      <span class="ae-list-item-body">
        <span class="ae-list-item-title">潮汐之门</span>
        <span class="ae-list-item-meta">Aether Sound · 向海的一面</span>
      </span>
      <span class="ae-list-item-trailing">3:42</span>
    </button>
  </li>
</ul>
```

`.ae-table` 数据表放在可聚焦滚动容器 `.ae-data-scroll` 中，长表或窄屏保持列关系与滚动可达（`max-height: 24rem`，内部可滚动，建议 `tabindex="0"`、`role="region"` 与 `aria-label`）。图表与代码卡片也复用 `.ae-data-scroll` 作为横向或完整数据滚动区。表格圆角随全局或局部 `data-ae-radius` 同步到表头与末行外角，表头、斑马行和悬停背景读取当前表面与透明档位；表头与行填充仅在容器表面开启时绘制（见「容器表面开关」）。

```html
<div class="ae-data-scroll" tabindex="0" role="region" aria-label="用户表格">
  <table class="ae-table" data-ae-container="on">
    <caption>用户与角色</caption>
    <thead><tr><th scope="col">名称</th><th scope="col">角色</th></tr></thead>
    <tbody><tr><th scope="row">林澄</th><td><span class="ae-badge ae-success">管理员</span></td></tr></tbody>
  </table>
</div>
```

## 滚动条与滚动容器

`aether.css` 为页面根滚动条与所有 Aether 滚动容器提供统一滚动条：`.ae-sidebar`、`.ae-dialog`、`.ae-drawer-body`、`.ae-menu`、`.ae-tabs [role="tablist"]`、`.ae-data-scroll`（含图表与代码卡片横向滚动区）、`.ae-media-list-list`、`.ae-timed-text-view` 与 `.ae-textarea`。外观为透明轨道配圆角胶囊半透明柔色 thumb，不使用可见描边或内阴影；thumb 常态、悬停与激活颜色由 `--ae-primary` 与当前主题/色卡混色得到，悬停与激活时加深并略微加宽；`data-ae-radius="subtle"` 时收至 3px 圆角、`none` 时改为直角。设计值可通过 `--ae-scrollbar-size`、`--ae-scrollbar-radius`、`--ae-scrollbar-track`、`--ae-scrollbar-thumb`、`--ae-scrollbar-thumb-hover`、`--ae-scrollbar-thumb-active`、`--ae-scrollbar-thumb-inset`、`--ae-scrollbar-track-inset`、`--ae-scrollbar-panel-inset`、`--ae-scrollbar-control-inset`、`--ae-scrollbar-fade` 与 `--ae-scrollbar-hold` 在根或局部覆盖。`--ae-scrollbar-thumb-opacity` / `--ae-scrollbar-thumb-hover-opacity` / `--ae-scrollbar-thumb-active-opacity` 是在 `:root` 混色计算中使用的根级主题/降级变量，后代局部覆盖这些 opacity 变量不会改变已计算的 thumb 颜色；局部覆盖颜色请直接设置 `--ae-scrollbar-thumb` / `--ae-scrollbar-thumb-hover` / `--ae-scrollbar-thumb-active`。

滚动条默认隐藏，但滚动槽位始终保留，不产生布局跳动。`aether.js` 在捕获阶段监听 `scroll`，对页面根 (`html`) 或触发滚动的容器设置 `data-ae-scrollbar="visible"`：0.3s（`--ae-scrollbar-fade`）过渡渐显 thumb；滚动停止后暂留 1s（`--ae-scrollbar-hold`）再切换到 `idle`，用 0.3s 渐隐。拖拽 thumb、键盘滚动与程序滚动都会触发同一流程；thumb 悬停/激活样式与拖拽能力保持可用。

大圆角容器会把贴在右/下边缘的 thumb 在顶部与底部极端位置裁切。`aether.css` 用 `::-webkit-scrollbar-track { margin: var(--ae-scrollbar-track-inset) }` 将轨道两端安全内缩：`.ae-card`、`.ae-content-panel`、`.ae-sidebar`、`.ae-dialog` 等面板容器继承 `--ae-scrollbar-panel-inset`（大圆角 14px、全局 `subtle` 4px、`none` 0），`.ae-menu`、`.ae-tabs [role="tablist"]`、`.ae-textarea` 使用 `--ae-scrollbar-control-inset`（4px）；局部 `data-ae-radius` 同样切换内缩量，滚动条 thumb 在顶部/底部、左端/右端极端位置不被父容器或自身圆角裁切。自定义圆角滚动容器可覆盖 `--ae-scrollbar-track-inset`。

浏览器差异与降级：

- WebKit/Chromium 使用 `::-webkit-scrollbar`、`::-webkit-scrollbar-track`、`::-webkit-scrollbar-thumb` 与 `::-webkit-scrollbar-corner` 伪元素，支持圆形胶囊与悬停/激活色；透明 `border` 与 `background-clip: padding-box` 只用于让 thumb 在滚动槽内缩留白，不绘制可见边框。实测 Chromium 不会用 `transition` 或 `@keyframes` 重绘伪元素自身属性，因此自动显隐由宿主元素过渡已注册的 `@property --ae-scrollbar-visibility`（0→1）并在 thumb 的 `color-mix` 中按该变量调制透明度；禁用 `@property` 或 `color-mix` 的旧浏览器会退化为即时显隐或静态 thumb。
- Firefox 在 `@supports not selector(::-webkit-scrollbar)` 中使用标准 `scrollbar-width: thin` 与 `scrollbar-color`：默认 `transparent transparent` 隐藏，元素出现 `data-ae-scrollbar="visible"` 时切换为 `var(--ae-scrollbar-thumb)` / `var(--ae-scrollbar-track)`，1s 后恢复隐藏。标准滚动条颜色无法做渐显渐隐动画，Firefox 中显隐为即时切换，悬停色、圆角胶囊与内缩由浏览器原生滚动条决定。这样写可避免 Chromium 121+ 因同时声明标准属性而忽略 WebKit 伪元素。
- `data-ae-transparency="reduced"` 与 `prefers-reduced-transparency: reduce` 提高 thumb 不透明度；`prefers-contrast: more` 提高颜色对比；`forced-colors: active` 使用系统 `ButtonText` / `Highlight` / `Canvas` 颜色并始终显示系统滚动条（不参与自动隐藏，内缩与圆角归零）；`prefers-reduced-motion: reduce` 将 `--ae-scrollbar-fade` 置为 0ms，显隐即时完成但仍保留 1s 停留。缺少 `color-mix` 支持时回退为明暗主题对应的半透明实色。
- 不改变滚动行为、触控滚动、键盘可达性与布局；滚动条始终占用固定槽位，不因悬停改变尺寸而推动内容。若自定义滚动容器需要预留滚动槽位、避免内容增减时跳动，可加可选工具类 `.ae-scroll`：

```html
<div class="ae-scroll" tabindex="0" role="region" aria-label="日志" style="max-height: 16rem">
  …
</div>
```

`.ae-scroll` 提供 `overflow: auto`、`overscroll-behavior: contain` 与 `scrollbar-gutter: stable`，可与 `.ae-tint-*`、`.ae-card` 等组合；固定高度滚动区仍应提供可聚焦名称或保证内部控件可通过键盘滚动。

## 表单 Form / Field 与搜索框

`.ae-form` 提供纵向表单节奏，`.ae-field` 组织标签、控件、提示与错误；`.ae-field-label`、`.ae-field-control`、`.ae-field-hint`、`.ae-field-error` 与 `aria-describedby` / `aria-invalid` 配合使用。`.ae-field-row` 为「标签在左、控件在右」的设置行，窄屏自动折行；`.ae-field-group` 并排放置多个选择控件，`.ae-fieldset` / `<fieldset>` 与 `.ae-form-actions` 承载分组与提交操作。表单本身没有业务逻辑，提交、验证和保存由页面处理。

```html
<form class="ae-form" novalidate>
  <div class="ae-field">
    <label class="ae-field-label" for="library-name">媒体库名称</label>
    <div class="ae-field-control">
      <input class="ae-input" id="library-name" name="library" required aria-describedby="library-hint">
    </div>
    <p class="ae-field-hint" id="library-hint">用于在侧边栏中识别该目录。</p>
  </div>
  <div class="ae-field-row">
    <span class="ae-field-text">扫描完成后自动刷新<small class="ae-field-hint">仅在手动扫描完成后生效。</small></span>
    <div class="ae-field-control"><input class="ae-switch" type="checkbox" role="switch" aria-label="自动刷新"></div>
  </div>
  <div class="ae-form-actions">
    <button type="button" class="ae-btn">取消</button>
    <button type="submit" class="ae-btn ae-btn-primary">保存</button>
  </div>
</form>
```

搜索框由标准输入框与图标组合：在 `.ae-field-control` 中放置 `aria-hidden="true"` 的搜索 SVG 和 `<input class="ae-input" type="search" aria-label="搜索">`，页面监听 `input` 事件筛选 `.ae-list` 或表格内容。没有独立的搜索组件类；焦点与错误样式沿用输入框的表面与左下角 L 形主色/危险色焦点高光。需要清除按钮或快捷键时由页面绑定并同步 `aria-label` 与结果数量播报。

媒体库路径编辑器（PathListEditor / CollectionEditor）已提供独立组件 `.ae-path-editor` 与 `Aether.pathListEditor(host, options)`，行内增删改与无障碍细节见 [路径列表编辑器 PathListEditor / CollectionEditor](#路径列表编辑器-pathlisteditor--collectioneditor)。

## 路径列表编辑器 PathListEditor / CollectionEditor

`.ae-path-editor` 与 `Aether.pathListEditor(host, options)` 提供通用的路径/集合列表编辑：输入框添加（Enter 或「添加」按钮）、逐行行内编辑（保存/取消，Enter 保存、Escape 取消）、逐行移除、禁用、空状态提示与读屏状态播报。`CollectionEditor` 为文档别名，`Aether.collectionEditor` 指向同一工厂。组件不绑定具体内容类型，可用于扫描目录、收藏路径、白名单或任意字符串集合。

```html
<div id="paths" class="ae-tint-mist" data-ae-container="on"></div>
<script>
  document.addEventListener('DOMContentLoaded', () => {
    const editor = Aether.pathListEditor(document.getElementById('paths'), {
      label: '扫描路径',
      items: ['/data/library', '/mnt/archive'],
      onChange: items => console.log(items)
    });
    // editor.add('/data/incoming'); editor.update({ disabled: true }); editor.destroy();
  });
</script>
```

- 结构：`aether.js` 在宿主上添加 `.ae-path-editor` 并生成 `.ae-path-editor-header`（`.ae-path-editor-label`、`.ae-path-editor-count`）、`.ae-path-editor-adder`（`.ae-input.ae-path-editor-input` + `.ae-btn.ae-path-editor-add`）、`.ae-path-editor-error`、`ul.ae-path-editor-list`（每行 `li.ae-path-editor-row` 含 `.ae-path-editor-index`、`.ae-path-editor-value` 与 `.ae-path-editor-edit` / `.ae-path-editor-remove`）、`.ae-path-editor-empty` 以及 `.ae-sr-only` 的 `role="status"` 播报区。静态 HTML 也可直接使用同名类和 `.ae-path-editor-row-editing`、`.ae-path-editor-row-new`、`.ae-path-editor-row-leaving` 状态类；手写静态错误提示时加上 `.ae-path-editor-error-visible` 显示（未加该类时错误提示保持透明并上移隐藏）。
- 选项：`items`（字符串数组，默认空）、`disabled`（布尔值）、`onChange(items)` 回调，以及文本选项 `label`、`placeholder`、`addLabel`、`listLabel`、`editLabel`、`removeLabel`、`saveLabel`、`cancelLabel`、`emptyTitle`、`emptyDescription`、`emptyError`；文本默认值随页面 `lang` 提供中文或英文。`items`、`disabled`、文本字段与 `onChange` 类型不符，或更新参数不是对象时抛出 `TypeError`。
- 实例方法：`update(patch)` 合并更新选项并重绘；`add(value)`、`remove(index)`、`setItems(items)`、`getItems()`（返回副本）；`setDisabled(boolean)`；`destroy()` 移除事件监听、待执行计时器与生成的节点。输入值会去除首尾空白，空值被拒绝并设置 `aria-invalid` 与关联说明；允许重复路径。
- 键盘与 ARIA：宿主为带名称的 `role="group"`（由可见标签经 `aria-labelledby` 命名），列表为带名称的 `ul`，每行的编辑/移除按钮带包含当前路径的 `aria-label`。添加输入框支持 Enter 提交；行内编辑输入框支持 Enter 保存、Escape 取消并把焦点还给该行的编辑按钮；移除后焦点移到相邻行的移除按钮，列表清空时回到添加输入框；每次添加、更新、移除通过礼貌状态区播报。`setDisabled(true)` 使用原生 `disabled` 并同步 `aria-disabled="true"`，同时取消未保存的行内编辑。
- 视觉与状态：根表面与 `.ae-list` 共用四档表面（全局 `data-ae-surface` 或局部覆盖）、`data-ae-transparency`、`data-ae-radius`、五套色卡与嵌套分层；内部行与操作容器不叠加背景模糊材质，无实线边框、无内阴影，仅使用柔和单方向投影区分悬停、编辑与新增。行进入、编辑、移除、禁用与错误提示均有 `--ae-fast` / `--ae-slow` 过渡，`prefers-reduced-motion: reduce` 下停止行位移与动画但仍保留状态与焦点；高对比与强制颜色模式下使用系统轮廓与 Canvas 表面。

## 详情头图 DetailHeader 与摘要 Summary

`.ae-detail-header` 组合封面、眉标、标题、描述、元信息与操作，用于专辑、艺人或媒体详情的头图区域；窄屏自动折排并缩小封面。`.ae-detail-cover` 承载图片或装饰性占位 SVG（如折叠玻璃棱面/方砖折面，装饰层加 `aria-hidden="true"`，用 `currentColor` 与透明度适配主题和色卡），`.ae-detail-content` 包裹 `.ae-detail-eyebrow`、`.ae-detail-title`、`.ae-detail-description`、`.ae-detail-meta`（`ul`）与 `.ae-detail-actions`。头图在容器表面开启后继承磨砂表面、染色、圆角与透明度档位，焦点和交互按钮沿用全局样式。

```html
<header class="ae-detail-header ae-tint-mist" data-ae-container="on">
  <div class="ae-detail-cover"><img src="./art/cover.svg" alt="专辑封面"></div>
  <div class="ae-detail-content">
    <p class="ae-detail-eyebrow">专辑</p>
    <h1 class="ae-detail-title">向海的一面</h1>
    <p class="ae-detail-description">四首原创器乐与同步短诗。</p>
    <ul class="ae-detail-meta"><li>2026</li><li>4 首曲目</li></ul>
    <div class="ae-detail-actions"><button type="button" class="ae-btn ae-btn-primary">播放全部</button></div>
  </div>
</header>
```

`.ae-summary` 用于扫描结果等键值摘要：`.ae-summary-header` 放标题与说明，`.ae-summary-list` / `.ae-summary-grid` 放 `.ae-summary-item`（`.ae-summary-key` + `.ae-summary-value`，可附 `.ae-summary-meta`），或使用 `.ae-summary-rows` / `.ae-summary-row` 展示逐行汇总。数值可加 `.ae-success` / `.ae-warning` / `.ae-danger` 语义色。

```html
<section class="ae-summary" data-ae-container="on" aria-labelledby="scan-summary-title">
  <header class="ae-summary-header">
    <h2 class="ae-summary-title" id="scan-summary-title">扫描结果摘要</h2>
    <p class="ae-summary-note">刚刚完成</p>
  </header>
  <dl class="ae-summary-list">
    <div class="ae-summary-item"><dt class="ae-summary-key">已导入</dt><dd class="ae-summary-value">128 首</dd></div>
    <div class="ae-summary-item"><dt class="ae-summary-key">跳过</dt><dd class="ae-summary-value ae-warning">3 个</dd></div>
  </dl>
</section>
```

## 统计卡、空状态与加载指示

`.ae-stat` 是管理统计卡片（MetricCard / StatCard）：`.ae-stat-header` 放 `.ae-stat-label` 与 `.ae-stat-trend`（可加 `.ae-success` / `.ae-warning` / `.ae-danger`），数值用 `.ae-stat-value`，辅文用 `.ae-stat-meta` 或 `.ae-stat-footer`。它与 `.ae-card` 共用表面、圆角、透明度和嵌套分层规则。

```html
<article class="ae-stat" data-ae-container="on">
  <div class="ae-stat-header">
    <span class="ae-stat-label">曲目总数</span>
    <span class="ae-stat-trend ae-success">+12</span>
  </div>
  <strong class="ae-stat-value">1,280</strong>
  <p class="ae-stat-meta">本次扫描新增 12 首</p>
</article>
```

`.ae-empty-state` 用于空状态与错误状态：`.ae-empty-state-icon`、`.ae-empty-state-title`、`.ae-empty-state-description` 与 `.ae-empty-state-actions` 组成完整反馈；加 `.ae-danger` 并以 `role="alert"` 标记错误状态，加 `.ae-success` / `.ae-warning` 改变图标语义色。错误时保留输入与重试入口，空状态说明下一步。

```html
<section class="ae-empty-state ae-danger" data-ae-container="on" role="alert">
  <span class="ae-empty-state-icon" aria-hidden="true">!</span>
  <h2 class="ae-empty-state-title">媒体库不可用</h2>
  <p class="ae-empty-state-description">请检查目录路径或权限后重试。</p>
  <div class="ae-empty-state-actions"><button type="button" class="ae-btn">重试</button></div>
</section>
```

`.ae-skeleton` 用于加载骨架：`.ae-skeleton-text`、`.ae-skeleton-block`、`.ae-skeleton-circle` 分别表示文字行、块和圆形占位，容器设 `aria-busy="true"` 并在加载完成后替换为真实内容；装饰骨架加 `aria-hidden="true"`。`.ae-spinner` 表示加载进度，支持 `.ae-spinner-sm` / `.ae-spinner-lg` 尺寸，并内置四种纯 CSS 几何变体：`.ae-spinner-orbit`（轨道行星）、`.ae-spinner-prism`（折面棱镜）、`.ae-spinner-fold`（玻璃折板折叠）与 `.ae-spinner-echo`（同心回声相位）。变体共用 `--ae-spinner-size`、`--ae-spinner-width`、`--ae-spinner-ink` 变量，无外部资源；配合 `.ae-sr-only` 或 `role="status"` 提供隐藏或可见文案。两者兼容全局/局部圆角、减少动效（停止闪烁、旋转与所有变体动画并保留静态图形）与高对比/强制颜色回退（变体保留可辨轮廓）。

## 确认框 ConfirmDialog

`Aether.confirm(options)` 返回 `Promise<boolean>`，基于原生 `<dialog class="ae-dialog">` 与 `.ae-confirm-actions`，用于删除等不可逆操作。选项包括 `title`、`message`、`confirmText`、`cancelText` 与 `danger`；`danger: true` 时确认按钮使用 `.ae-btn-danger`。默认聚焦取消按钮，Escape、遮罩或取消返回 `false`；关闭后焦点返回触发元素。文案默认随页面 `lang` 使用中文或英文。也可以直接使用普通 `.ae-dialog` 编写需要额外表单字段的确认框。

```html
<button type="button" class="ae-btn ae-btn-danger" id="remove">删除扫描路径</button>
<script>
  document.getElementById('remove').addEventListener('click', async () => {
    const confirmed = await Aether.confirm({
      title: '删除扫描路径？',
      message: '仅移除本地记录，不会删除磁盘上的音乐文件。',
      confirmText: '删除',
      danger: true
    });
    if (confirmed) {
      // 执行删除
    }
  });
</script>
```

## 图表 Charts

监控图表与代码卡片使用原生 DOM/SVG、`aether.css` 和经典 `aether.js`，无需联网或额外依赖。[中文离线入门](../showcase/quickstart.html) 与 [English quickstart](../showcase/quickstart.en.html) 可直接用 Chrome 的 `file://` 打开。API 调用应在脚本加载后执行；若外部脚本带 `defer`，可在内联脚本中注册 `DOMContentLoaded` 回调并 `await Aether.ready`，module 入口先等待文档就绪或轮询 `window.Aether` 后再 `await Aether.ready`。两个工厂接收 DOM 元素、替换其子节点，并返回可用 `update(patch)` 局部更新的实例。靠近宿主的 `lang="zh"` / `lang="zh-*"` 使用中文内置文案。

`Aether.chart(host, options)` 创建带完整数据表的 `.ae-card.ae-chart`。`title` 默认「趋势」，`unit` 默认空；`type` 为 `line`（默认）、`area`、`bar` 或 `sparkline`。标签按输入顺序等距排列；每项序列 `{name, values}` 必须有唯一非空名称且值数与标签数相同，最多四条。有限数值按原样显示，`null`、`NaN`、无穷大和非数值按缺测处理；折线/面积在缺测处断开。无效类型、重复名称或长度不匹配会抛出 `TypeError`，不会替换上一次有效数据。`animate` 默认关闭，显式设为 `true` 才允许短淡入。

```html
<div id="pulse"></div>
<script>
  document.addEventListener('DOMContentLoaded', () => {
    const chart = Aether.chart(document.getElementById('pulse'), {
      type: 'line', title: '接口 P95', unit: ' ms',
      labels: ['09:00', '09:05', '09:10'],
      series: [
        { name: '搜索', values: [120, 132, null] },
        { name: '认证', values: [88, 91, 95] }
      ]
    });
    chart.update({ type: 'bar' });
  });
</script>
```

多序列图例用 Enter 或空格切换，至少保留一条可见序列；通过 `update({labels, series})` 换数据窗口时，按稳定名称保留仍存在序列的显隐，重排不改变状态。移除序列即清除其显隐状态，之后重新加入时默认显示。聚焦图形后可用左右/上下方向键、Home、End 查值；指针点按或移动也更新读数，`aria-valuetext` 同步当前标签和可见序列。展开「查看全部数据」查看全部序列（包含隐藏列）；该原生 `details/summary` 使用专属抬头和展开箭头，Enter / 空格均可切换。表格滚动区内留有 16px 内缩，完整保留表格方向性阴影；标题 caption 左侧留白以避开圆角裁切。单序列和无样本状态不依赖图例，空图表显示「暂无数据」。

## 代码卡片 CodeCard

`Aether.codeCard(host, options)` 生成带语言、标题、可选元信息、行号及复制按钮的 `.ae-card.ae-code-card`。默认从宿主 `textContent` 读取原文；`title` 默认「代码」，`language` 默认 `text`，`meta` 默认空，`lineNumbers` 默认 `true`，`wrap` 默认 `false`（横向滚动）。支持 `js` / `javascript`、`html`、`css` 的基础词法着色，其他语言显示纯文本。原文一律作为文本节点绘制，不按 HTML 解析。

画廊代码弹层提供「自动换行」与「禁用自动换行」两个按钮，更新同一张代码卡片的 `wrap` 值。换行只改变代码列布局，行号保留；禁用换行时沿用代码区的横向滚动容器，切换时保留滚动位置和原有复制/手动选择能力。

`title`、`language`、`meta`、`code` 必须是字符串；`lineNumbers` 与 `wrap` 必须是布尔值。更新先合并并完整校验，再生成新代码片段，全部成功后才替换当前内容。无效字段会抛出 `TypeError`，且保留前一次的标题、代码、行号、布局与 DOM；不会把 `null` 标题转为空文本，也不会把字符串或数字隐式转换为布尔选项。语言标签会去除首尾空白，空标签规范为 `text`。

```html
<div id="snippet"></div>
<script>
  document.addEventListener('DOMContentLoaded', () => {
    const card = Aether.codeCard(document.getElementById('snippet'), {
      title: 'pulse.js', language: 'js', meta: '离线示例',
      code: 'const value = 42;\nconsole.log(value);',
      lineNumbers: true, wrap: false
    });
    card.update({ wrap: true });
  });
</script>
```

复制优先使用 `navigator.clipboard.writeText`；在静态 `file://` 或权限拒绝时，将原始文本放入只读文本框并选中，用户可按 Ctrl+C、⌘C 或使用系统菜单复制。复制内容保留缩进、空行与末尾换行，不包含行号和高亮标记。动态代码通过 `code` 字符串传入；若在静态 HTML 中提供代码，先将 `<` 和 `&` 转义。

代码区域使用编辑器式行布局：每行有独立固定宽度的行号列，gutter 右侧有低对比细竖线，分隔线与代码文字间留 `1ch`；奇数行采用轻微主题色差，强化行追踪但不形成高对比斑马纹。行高为紧凑的 `1.45`。长行在 `wrap: false` 下保持横向滚动，在 `wrap: true` 下仅在代码列内折行，不会与行号重叠；`lineNumbers: false` 时同时移除 gutter 与竖线，恢复单列。空行通过真实换行文本保留，选中代码可复制原始空行。横向滚动条沿用全局 Aether 滚动条样式（10px 紧凑尺寸）。浅色、深色、320px 窄屏和高对比模式都应检查行号、分隔线与代码边界。

两种卡片都服从根级 `html[data-ae-radius="default|subtle|none"]` 与宿主的显式局部覆盖；内部按钮、图例和数据表独立跟随全局等级。底色维持较稳的磨砂阅读面，正文与图表线条不透明，系列用蓝、玫、青、石墨四种主题色搭配不同线型；高对比/强制颜色下仍可按图例与数据表读取。卡片默认平面，短趋势可按 Spatial 2D 契约倾斜。

## 内容面板 ContentPanel

`.ae-content-panel` 是通用内容/文本面板容器，可单独使用（容器表面开启时自带磨砂表面、圆角、透明度与嵌套分层，规则与 `.ae-card` 一致；`data-ae-container` 默认关闭），也可与 `.ae-card` 组合。通过 `data-ae-align="left|center|right"` 切换内部标题、正文与操作的对齐方式；省略时等同 `left`。可选的 `.ae-content-panel-title`、`.ae-content-panel-body` 与 `.ae-content-panel-actions` 分别约束标题、正文与操作行，操作行会随面板对齐到起始、居中或末尾。

```html
<section class="ae-content-panel ae-card ae-tint-mist" data-ae-container="on" data-ae-align="center">
  <small>歌词</small>
  <h3 class="ae-content-panel-title">山路变得柔软</h3>
  <p class="ae-content-panel-body">雨落在松针上，沿溪寻一盏灯。</p>
  <div class="ae-content-panel-actions">
    <button class="ae-btn ae-btn-primary" type="button">收藏</button>
    <button class="ae-btn" type="button">分享</button>
  </div>
</section>
```

内容面板与时间同步文本共用对齐契约：`Aether.media.mountTimedText(root, player, { align: 'left' | 'center' | 'right' })` 默认 `left`，并在渲染结果上输出对应的 `data-ae-align` 属性。不传 `align` 时保持左对齐；需要居中歌词或右对齐旁白时直接传入对齐值即可，无需额外 CSS。

## 通用媒体组件 `media/`

通用媒体组件源码位于 `platforms/web/dist/media/`（npm 子路径 `@askaeth/aether-ui/media/*`）。静态发行包采用扁平布局，运行时文件直接位于归档根目录：`aether.css`、`aether-tokens.css`、`aether-palettes.css`、`aether.js` 与 `media/`；npm 包中同样的运行时文件位于 `dist/` 下（如 `dist/media/player.js`），说明与许可文件位于包根目录。页面示例统一使用相对页面目录的 `./aether.css` 与 `./media/...`，不混用 `dist/` 前缀。组件不绑定音乐或具体内容类型。加载顺序固定为：`aether.css`、`aether.js` → `media/player.js` → 按需加载 `transport` / `list` / `timed-text` 各自的 `.css` 与经典 `defer` 脚本，最后把同一个播放器实例传入各挂载函数。视频播放器 `media/video.css` 与 `media/video.js` 自包含，只依赖 `aether.css` 与 `aether.js`，不需要 `media/player.js`，可单独引入或与其余媒体组件并存；视频播放器的 Live UI 仅基于原生 `<video>` 的 `duration` / `seekable` 与 `srcObject`，不捆绑 HLS/DASH/DRM 或任何播放库。每个挂载函数接收空容器、返回清理函数；宿主离页时依次调用清理函数与 `player.destroy()`。

### MediaTrack schema 与 `setTracks`

传给 `setTracks(list)` 的条目按以下 schema 处理：

| 字段 | 必填 | 类型 | 说明 |
| --- | --- | --- | --- |
| `id` | 是 | 非空字符串 | 队列内唯一标识；重复、缺失或非字符串条目被过滤。 |
| `src` | 是 | 非空字符串 | 音频 URL 或 Blob URL；空白字符串被过滤。 |
| `title` | 否 | 字符串 | 显示标题；缺失时显示「未命名条目」。 |
| `artist` | 否 | 字符串 | 艺人/作者。 |
| `album` | 否 | 字符串 | 专辑/合集。 |
| `cover` | 否 | 字符串 | 封面图片 URL；宿主可将 `coverArt` 等字段映射到这里。 |
| `timedText` | 否 | 字符串 | LRC 同步文本；`mountTimedText` 默认读取此字段，可用 `textKey` 覆盖。 |
| `duration` | 否 | 数值/字符串 | 时长元数据；播放器保留，进度仍以音频元素实际 `duration` 为准。 |
| 其他自定义字段 | 否 | 任意 | 如 `coverArt`、`lyrics`，浅拷贝冻结后保留在 `player.tracks` 与 `player.current`。 |

`setTracks(list)` 会过滤缺少合法 `id` / `src` 或 `id` 重复的条目；每条 track 做浅拷贝并 `Object.freeze`，按顺序存入只读的 `player.tracks`。替换列表后选中新列表首条、重置随机顺序并回收不再使用的本地 ObjectURL；当前曲目 `player.current` 可读到全部宿主自定义字段。宿主元数据（同步歌词等）必须存在于传给 `setTracks` 的对象中，之后可用 `updateTrack` 增量更新；追加与新列表替换分别使用 `appendTracks` 与 `updateTracks`。

- `player.appendTracks(list)`：沿用 `setTracks` 的校验与去重规则，把合法新曲目（跳过已存在 `id` 与列表内重复项）冻结后追加到末尾，返回实际追加数量（无有效条目或已销毁返回 `0`）。不改变当前曲目与播放位置；无当前曲目时选中新增首条；`shuffle` 开启时混入当前曲目之后；有新增时通知订阅者。
- `player.updateTracks(list, { preserveCurrent = true } = {})`：整体替换列表并返回 `true`（已销毁返回 `false`）。默认按 `id` 保留当前曲目：同 `id` 且 `src` 未变时只更新元数据对象，保留播放位置与音频状态；`src` 改变时重新加载并保留播放意图；当前曲目不在新列表时回退首条。`preserveCurrent: false` 等同 `setTracks(list)`（选中首条）。替换后重置随机顺序、回收不再使用的本地 ObjectURL 并通知订阅者。
- `player.getSnapshot()`：返回一次性构建的冻结快照 `{ tracks, current, repeat, shuffle, error, volume, muted, playing, waiting, audio }`，适合渲染期间一致读取。
- `player.subscribe(fn)`：回调接收 `(player, snapshot)`，`snapshot` 为本次通知的冻结快照（只读 `player` 的旧监听保持兼容），返回取消订阅函数。曲目操作、播放控制、错误变化与音频 `play` / `pause` / `playing` / `waiting` / `canplay` / `loadedmetadata` / `ended` / `error` 事件触发通知；不发送高频 `timeupdate` 通知，音量变化通过 `onVolumeChange` 通知。
- 只读派生属性 `playing`（存在当前曲目、未暂停、未结束、无错误）与 `waiting`（`playing` 且 `readyState < HAVE_FUTURE_DATA`）同时出现在实例与快照中。

### 音量 API 与 `updateTrack`

- `Aether.media.createPlayer(audio, options?)`：接收原生 `<audio>` 与可选 `{ initialVolume, initialMuted, onVolumeChange }`。`initialVolume` 限制在 0–1，`initialMuted` 为布尔值；音频 `volumechange` 时调用 `onVolumeChange({ volume, muted })`。实例提供只读 `volume` / `muted`、`setVolume(value)`、`setMuted(boolean)`，以及 `setTracks`、`appendTracks`、`updateTracks`、`updateTrack`、`addFiles`、`play`、`pause`、`toggle`、`seek`、`next`、`previous`、`setRepeat`、`setShuffle`、`remove`、`subscribe`、`getSnapshot`、`destroy` 和只读状态 `audio`、`tracks`、`current`、`repeat`、`shuffle`、`error`、`volume`、`muted`、`playing`、`waiting`。`player.audio` 仍是受支持的底层 handle，跨会话持久化由宿主在 `onVolumeChange` 中写入存储，并在下次创建时传回 `initialVolume` / `initialMuted`；Transport 音量滑块与静音按钮共用同一状态与事件。
- `player.updateTrack(id, patch)`：按 `id` 查找并合并 `patch`（普通对象），保留原 `id` 并校验 `patch.src`（修改时必须为非空字符串，否则返回 `false`）；合并结果冻结后替换 `player.tracks` 与 `order` 中的同一位置，无效 `id` / `patch` 返回 `false`，成功返回 `true` 并通知订阅者。当前曲目仅更新元数据（如标题、封面、歌词）时不会暂停或重载音频；只有 `patch.src` 改变时重新加载当前音频并保留原本的播放意图。
- `Aether.media.mountTimedText(root, player, options)`：时间同步文本（LRC 时间标记）跟随、定位、纯文本与空状态，默认读取 `track.timedText`，可用 `textKey`、`heading`、`ariaLabel`、`emptyText`、`idleText`、`followOn`、`followOff` 与 `align`（`left` / `center` / `right`，默认 `left`，输出 `data-ae-align`）等覆盖。它订阅播放器变化；`player.updateTrack(id, { timedText: '...' })`（或自定义 `textKey` 对应字段）会触发自动重新解析与渲染，无需重启播放。
- `Aether.media.mountVideoPlayer(host, options)`：通用视频播放器，接收空容器与 `{ src, sources, srcObject, poster, title, tracks, autoplay, muted, loop, initialVolume, initialMuted, playbackRates, autoHide, overflowMenu, danmakuInput, placeholder, surface, startTime, live, liveLabel, liveEdgeTolerance, onDanmaku, onReady, onPlay, onPause, onEnded, onTimeUpdate, onVolumeChange, onFullscreenChange, onLiveStateChange, onError }`，返回带 `root`、`video`、`play`、`pause`、`toggle`、`seek`、`seekBy`、`setVolume`、`setMuted`、`toggleMute`、`setPlaybackRate`、`toggleCaptions`、`setDanmakuInputEnabled`、`isDanmakuInputEnabled`、`requestFullscreen`、`exitFullscreen`、`toggleFullscreen`、`requestPictureInPicture`、`setSource`、`setSourceObject`、`setLiveMode`、`jumpToLive`、`retry`、`getSnapshot`、`subscribe`、`destroy` 的控制器（只读 `liveMode` / `isLive`）。行为、状态、键盘、无障碍、降级与限制见下节「视频播放器 VideoPlayer」。

#### 异步 timed-text 行为

- **未到达/空字符串**：当前曲目存在但 `track[textKey]` 缺失、非字符串或为空字符串时显示空状态 `emptyText`（默认 `'暂无同步文本'`）；尚无当前曲目时显示 `idleText`（默认 `'选择一个条目查看同步文本'`）。宿主可用 `emptyText: '歌词加载中…'` 表达异步等待。
- **纯文本模式**：文本非空但不包含合法 LRC 时间戳时，进入纯文本模式：视窗加 `is-plain`，显示整段 `.ae-timed-text-plain` 与「纯文本」模式标签，并隐藏跟随按钮。
- **同步歌词模式**：存在合法时间戳（支持 `mm:ss.xx`、带小数的 `hh:mm:ss.xxx`、`[offset:±ms]` 与元数据标签忽略）时渲染逐行歌词，支持 `aria-current` 当前行、跟随滚动、点击行定位、上下键/Home/End 浏览与手动浏览暂停跟随。
- **异步到达热更新**：曲目选中后异步取得歌词，调用 `player.updateTrack(trackId, { timedText: lrc })`（自定义 `textKey` 时替换对应字段）即可热更新；`updateTrack` 更新当前曲目元数据不会暂停、重载或重置播放位置，`mountTimedText` 因订阅通知重新解析并渲染新歌词。以空字符串调用 `updateTrack(id, { timedText: '' })` 可回到空状态。完整示例见 `showcase/examples/timed-text.html`。

### Transport 变体、槽位与队列动作

- `Aether.media.mountTransport(root, player, { variant?, compact?, surface?, onOpenTrack?, trackHref?, onOpenQueue?, queueLabel? })`：封面、进度、音量、上下一条、循环与随机；未提供导航选项时保持原非交互 DOM。
- **布局变体**：`variant` 支持 `'full'`（默认）、`'mini'`、`'dock'`，非法值回退 `'full'`；`compact: true` 保留为 `'mini'` 的兼容别名，同时提供时显式 `variant` 优先。`full` 为默认卡片，容器宽度 ≥520px 时封面居左、状态/信息/进度/控制/音量居右；`mini` 为单行迷你条（`cover info controls`，下方进度与状态，≥580px 时进度并入首行，≤245px 折行），不渲染随机、循环与音量，非错误/等待时隐藏状态；`dock` 为桌面停靠长条（左侧封面/标题/状态、中间控制与进度、右侧音量与队列），通过 CSS grid 区域与容器查询在 ≤759px、≤559px 自动折行重排；其 `sound` 槽采用稳定列结构 grid（静音 `auto` / 体积滑块 `minmax(0, 1fr)` / 百分比 `auto` / 提供 `onOpenQueue` 时队列按钮第 4 列 `auto`），子项 `min-width: 0` 且滑块 `width: 100%`，不换行、不溢出；≤759px 时保留 `cover info sound` 行（sound 列 190–230px），≤559px 时 sound 整行显示，不挤压进度与控制区。
- **进度与音量轨道三层**：进度与音量滑块（`.ae-transport .ae-range`）共用三层轨道，顺序为已播放主色 `--ae-primary` → 已缓冲分段 `--buffered` / `--ae-buffer-ink` → 低对比连续底轨 `--ae-transport-base`（支持 `color-mix` 时用 `--ae-line` 24% 透明混合，否则回退 `--ae-border`，深浅色自动适配）。分段缓冲仍由 `transport.js` 按 `audio.buffered` 计算，零缓冲、分段缓冲与 100% 缓冲时未缓冲区始终保留连续底轨，不出现断线或漂浮条，三层可区分；`prefers-contrast: more` 将底轨加深至 48%，`forced-colors` 下已播放 / 已缓冲 / 底轨依次使用系统色 `Highlight` / `ButtonText` / `GrayText`。
- **嵌入式表面**：`surface` 支持 `'card'`（默认）与 `'none'`，非法值回退 `'card'`；`full`、`mini`、`dock` 均支持。`'card'` 保持原有卡片容器表面；`'none'` 在生成的根节点 `.ae-card.ae-transport` 本地设置 `data-ae-container="off"` 并附加 `ae-transport-surface-none` 标记，即使根元素启用 `data-ae-container="on"` 也关闭自身容器的背景、背景模糊与阴影，保留内部控制填充、进度轨道、焦点高光与无障碍状态。根级 `data-ae-container` 只作用于容器型组件自身且不向普通子元素继承；脚本生成的 Transport 卡片可在挂载时用该选项局部关闭，无需查询或覆盖内部节点。
  ```html
  <footer class="ae-bottombar" data-ae-container="on">
    <div id="dock"></div>
  </footer>
  <script>
    Aether.media.mountTransport(document.getElementById('dock'), player, { variant: 'dock', surface: 'none' });
  </script>
  ```
  此时只有外层 `.ae-bottombar` 绘制背景、模糊与阴影，内嵌 Transport 根节点透明、无模糊、无阴影；完整示例见 `showcase/examples/dock-bar.html`。
- **稳定槽位**：生成节点带 `data-ae-slot`：`cover`、`info`、`status`（`role="status"`）、`progress`、`controls`、`sound`（非 mini），以及 `sound` 内子槽位 `mute`（静音按钮）、`volume`（音量滑块）、`volume-value`（百分比）与 `queue`（仅在提供 `onOpenQueue` 且为 `mini`/`dock` 时渲染；mini 位于 `controls` 内，dock 位于 `sound` 内第 4 列）。宿主优先使用这些槽位与公开选项，不要依赖其他内部 class。
- **队列动作**：提供 `onOpenQueue(player)` 时在 `mini`（含 `compact`）与 `dock` 渲染语义 `<button type="button">` 队列按钮（键盘可达、焦点样式、`aria-label`/`title` 取 `queueLabel`，默认 `'播放队列'`），点击调用 `onOpenQueue(player)`；未提供时不渲染。`full` 不渲染队列按钮，相邻槽位组合仍可作为替代方案。
- **导航钩子**：提供 `trackHref(track)` 时，封面与曲目信息渲染为语义 `<a href>`（优先于 `onOpenTrack`）；仅提供 `onOpenTrack(track)` 时渲染为 `<button type="button">`。两种模式均支持键盘激活与读屏，`aria-label` 含当前曲目名；无当前条目时按钮禁用、链接移除 `href` 并设 `aria-disabled="true"`。宿主无需在挂载后查询内部 class。
- **相邻槽位组合**：播放队列或详情入口仍可由宿主在自己的容器/相邻插槽中放置语义按钮或链接并自行绑定，再把同一个播放器 `player` 传给 `mountTransport`。
- **安全区与定位**：组件自身不设置固定定位；宿主定位时处理安全区，例如底部导航上方使用 `padding-block-end: env(safe-area-inset-bottom)` 或 `bottom: calc(env(safe-area-inset-bottom) + <导航高度>)`，页面 `viewport` 启用 `viewport-fit=cover`。

#### 视频播放器 VideoPlayer

`Aether.media.mountVideoPlayer(host, options)` 生成 `.ae-card.ae-video-player` 根节点（`role="group"`，`aria-label` 含 `title`）与原生 `<video>`（`playsInline`、`preload="metadata"`、`controls=false`、`tabIndex=0`），并自绘磨砂玻璃控制栏。仅需 `aether.css` + `aether.js` + `media/video.css` + `media/video.js`，零外部依赖，离线 `file://` 可播放本地视频。示例与推荐用法通过 `sources` 同时提供两种编码：WebM（`video/webm`，VP9/VP8 + Opus/Vorbis，开源编解码回退）与 MP4（`video/mp4`，H.264 Constrained Baseline + AAC-LC、`yuv420p`、`+faststart`，覆盖 Safari/iOS 等环境），浏览器根据 `type` 与顺序自动选择；示例媒体位于 `showcase/examples/media/`（`aether-demo.webm` 与 `aether-demo.mp4`，8 秒 640×360，配 `aether-demo-poster.svg` 与 `aether-demo.vtt`）。Live UI 仅服务原生 `<video>` 可播放的直播源，不捆绑 HLS/DASH/DRM 或任何播放库。

- **结构与稳定槽位**：内部节点带 `data-ae-slot`：`stage`（视频舞台，宽高比 16:9）、`video`、`top`（可选玻璃标题与 LIVE 徽标）、`live`（玻璃 LIVE / 回到直播按钮）、`center-play`（中央大播放按钮）、`waiting`（等待加载）、`error`（错误层）、`controls`（玻璃控制栏）、`progress`（时间与进度）、`elapsed` / `total`、`seek`（进度滑块）、`toggle`、`mute`、`volume-group`、`volume`、`volume-value`、`captions`、`rate`、`rate-toggle`、`rate-menu`、`pip`、`fullscreen`、`retry` 与 `captions-view`（控制栏上方的自绘玻璃字幕层）。错误层与重试按钮使用顺时针旋转的重试箭头图标。
- **选项与事件**：`src` 或 `sources`（`{ src, type? }`，多来源生成带 `type` 的 `<source>` 并按顺序回退）、`srcObject`（直接挂载 MediaStream 等实时流，与 `sources` 同给时优先且清空常规来源）、`poster`、`title`、`tracks`（`{ src, kind?, srclang?/lang?, label?, default? }`）、`autoplay`、`muted`、`loop`、`initialVolume`（0–1，默认 1）、`initialMuted`、`playbackRates`（默认 `[0.5, 0.75, 1, 1.25, 1.5, 2]`）、`autoHide`（默认 1000ms，`false`/`0` 关闭）、`overflowMenu`（`true` 默认自动折叠 / `'always'` 强制 / `false` 关闭）、`danmakuInput`（默认 `false` 可选弹幕发送输入框）、`placeholder`（弹幕输入占位文案，默认 `'发一条弹幕…'`）、`surface`（`'card'` 默认 / `'none'`）、`startTime`、`live`（`'auto'` 默认 / `true` / `false`，强制开关 Live UI）、`liveLabel`（默认 `'LIVE'`）、`liveEdgeTolerance`（默认约 1 秒）；回调 `onReady`、`onPlay`、`onPause`、`onEnded`、`onTimeUpdate`、`onVolumeChange`、`onFullscreenChange`、`onLiveStateChange`、`onError` 均接收冻结快照（`onLiveStateChange` 在直播状态、DVR、直播边缘或落后秒数变化时触发）；`onDanmaku(text, api)` 在弹幕输入框发送时调用并同步派发冒泡的 `aether:video:danmaku` 事件（`detail: { text, player, video, root }`）。`getSnapshot()` 返回 `{ title, src, sources, poster, tracks, playing, paused, ended, waiting, ready, currentTime, duration, buffered, volume, muted, playbackRate, playbackRates, captions, fullscreen, pictureInPicture, error, errorCode, isLive, liveEdge, seekableStart, seekableEnd, behindLive, atLiveEdge, video, root }`；`subscribe(fn)` 回调 `(controller, snapshot)`，在状态变化时通知，不逐帧发送 `timeupdate`。`setSourceObject(stream | null)` 挂载/清理 `srcObject` 并清空常规来源；`setSource()` 切换普通来源时清理 `srcObject`；`setLiveMode(mode)` 运行期切换并返回归一化模式；`jumpToLive()` 返回 `Promise<boolean>`；控制器另有只读 `liveMode` / `isLive`。
- **播放与进度状态**：PC 鼠标端点击视频画面切换播放、双击画面切换全屏；触屏/粗指针设备（`pointerType === 'touch'` 或 `(hover: none), (pointer: coarse)`）单次点按视频非操作栏区域切换控制栏显隐（隐藏时点按显示、显示时点按隐藏，不改变播放/暂停状态），播放/暂停由中央大播放键与控制栏按钮负责，触屏双击全屏不生效且不干扰点按，操作栏内控件点按不会误触发显隐切换；中央大播放按钮在暂停/结束时显示，在播放/等待/错误时淡出；进度条（`.ae-range`）支持点击任意位置预览定位、拖动捕获指针、松手提交，更新 `--played` 主色已播放段、`--buffered` 分段缓冲与连续底轨三层背景（与 Transport 相同），`aria-valuetext` 为「已播放 / 总时长」；时间显示 `mm:ss`（含小时位），未知时长为 `--:--`；音量滑块更新 `--played` 与百分比 `aria-valuetext`；静音、字幕、全屏、画中画按钮用 `aria-pressed` 保持稳定名称。
- **直播 UI**：`live: 'auto'` 依据 `duration` 非有限值 / `Infinity` 或 `srcObject` 判定直播，`true` / `false` 与 `setLiveMode(mode)` 可强制开关；直播时舞台左上角显示玻璃 LIVE 徽标按钮（`data-ae-slot="live"`，文本默认 `liveLabel`，落后超过 `liveEdgeTolerance` 时显示「回到直播 · Ns」并设 `data-ae-live-state="behind"` 与 `root.is-live-behind`）。点击徽标或 `jumpToLive()` 回到直播边缘并恢复播放；总时长位置显示直播标签，已播放时间照常；`seekable` 存在 DVR 窗口时进度条启用 `min=seekableStart` / `max=seekableEnd`，缓冲区间按直播窗口映射并可拖动回看（`seek()` / 方向键自动夹取到窗口内）；无 DVR 窗口时进度条禁用并降级为不可拖动的直播指示（`.is-live-no-dvr`）；直播中倍速按钮禁用并以 `title` / `aria-label` 说明。`durationchange`、`loadedmetadata`、`emptied`、`progress`、`timeupdate`、`seeking`、`seeked`、`play`、`pause`、`waiting` 等事件刷新直播状态，`destroy()` 清理监听与 `srcObject`。点播模式下的时间、进度、倍速与键盘行为保持原样。
- **倍速菜单**：玻璃菜单 `role="menu"` 配合 `role="menuitemradio"` 与 `aria-checked`；按钮 `aria-haspopup="menu"` / `aria-expanded` / `aria-controls`；打开时聚焦当前档位，支持 `ArrowUp` / `ArrowDown` / `Home` / `End` 移动、`Enter` / `Space` 选择、`Esc` 关闭并返回触发按钮、`Tab` 与点击外部关闭；打开期间控制栏保持可见。
- **自动隐藏与等待**：PC 鼠标端播放中约 `autoHide`（默认 1000ms）后控制栏与标题淡出（`.is-idle`）：鼠标在视频画面（操作栏外）静止约 1 秒渐隐、鼠标移出组件（`pointerleave`）后约 1 秒渐隐、悬停/停留在操作栏上保持可见且离开操作栏回到画面后重新按 1 秒计时；任意指针移动/点击/按键/焦点进入、或菜单打开时立即显示并重新计时；暂停、结束、等待加载、错误或键盘 `:focus-visible` 位于控制项时保持可见。触屏/粗指针设备不自动隐藏控制栏，由点按画面切换显隐；PC 自动隐藏与触屏点按共用同一 `.is-idle` 状态与 Aether motion tokens 非线性过渡动画（opacity/translate/visibility，`prefers-reduced-motion` 下 0ms）。缓冲等待（`playing && readyState < HAVE_FUTURE_DATA`）时显示 `.ae-spinner` 等待指示并设 `aria-busy="true"`。
- **响应式折叠（更多菜单）**：`overflowMenu` 默认 `true`（`'always'` 强制、`false` 关闭），通过 `ResizeObserver` 监测控制栏与控件尺寸（容器 resize、页面缩放、字体缩放）。空间不足时优先保留播放/暂停、进度、音量与全屏，把倍速、字幕、画中画、LIVE 徽标与弹幕输入入口按优先级折叠进玻璃「更多」按钮菜单；`aria-haspopup="menu"` / `aria-expanded` / `aria-controls`，菜单沿用 `.ae-menu` 玻璃浮层与非线性开合过渡，支持方向键 / `Home` / `End`、`Esc` 与点击外部关闭并返回焦点，菜单项与展开控件功能及状态同步（倍速 `menuitemradio`/`aria-checked`、字幕开关、画中画、LIVE 跳转、弹幕输入）；折叠/还原使用 `max-width`/`opacity`/`translate`/`visibility` 非线性过渡（`prefers-reduced-motion` 下 0ms），空间恢复自动还原；菜单打开时控制栏保持可见，不破坏触屏点按、PC 自动隐藏与输入框聚焦保持可见。
- **弹幕发送输入框**：`danmakuInput` 默认 `false`，启用后在控制栏渲染 `.ae-video-player-danmaku`（`data-ae-slot="danmaku"`）玻璃输入框（复用 `.ae-input` 样式、圆角跟随 `--ae-video-inner-radius`、L 形焦点高光与对比规则）与发送按钮（`.ae-btn.ae-btn-primary.ae-btn-sm`）。支持 Enter 提交、空串忽略、发送后清空（桌面失焦、触屏不强制失焦），调用 `onDanmaku(text, controller)` 并派发冒泡的 `aether:video:danmaku` 事件；输入框聚焦时不自动隐藏控制栏，触屏点按输入框不触发控制栏显隐切换，控制栏 `.is-idle` 时随控制栏一起淡出；折叠时输入框入口移入「更多」菜单，关闭时从控制栏移除节点；直播/点播均可用，运行期用 `setDanmakuInputEnabled(bool)` / `isDanmakuInputEnabled()` 开关。
- **错误与重试**：多来源模式下浏览器逐个尝试 `<source>`，单个来源不支持或加载失败只被跳过，不会提前弹出错误层；只有全部来源失败或最终 media error 时才显示 `role="alert"` 错误层（网络中断、解码失败、格式不支持等文案，`data-ae-error-code`，code 4 对应「无法播放该视频，请检查地址或格式。」）与「重试」按钮，触发 `onError` 并设 `data-ae-state="error"`；`retry()` / 点击重试会清错并重新尝试全部来源后播放；自动播放被浏览器阻止时不显示错误层，保持暂停等待用户操作。错误层与重试按钮图标使用顺时针刷新箭头。
- **字幕**：`tracks` 非空时渲染 `captions` 按钮与 `<track>` 元素，默认显示 `default` 或首条轨道，点击或 `toggleCaptions()` 在显示/隐藏间切换，`aria-pressed`、`root.is-captions-on` 与 `has-captions` 同步；无轨道时隐藏按钮。原生 `textTracks` 保持 `hidden` 模式由浏览器解析 WebVTT，组件将当前轨道 `activeCues` 以纯文本渲染到控制栏上方的深色半透明玻璃字幕层（`data-ae-slot="captions-view"`），避免浏览器原生字幕与玻璃控制栏重叠；控制栏自动隐藏时字幕层下移贴近画面底部，暂停且有字幕时中央播放按钮上移，≤520px 窄容器有字幕时隐藏中央按钮以保证字幕可读。字幕层无实线边框、无内阴影，遵循减少透明度、高对比与强制颜色回退。字幕切轨不内置（单轨道开关；多语言可由宿主调用 `setSource` 替换 `tracks` 或自行管理 `textTracks`）。
- **键盘快捷键**：焦点位于播放器内且不在输入/选择控件上时，`Space` / `K` 播放/暂停，`ArrowLeft` / `ArrowRight` 前后 5 秒，`ArrowUp` / `ArrowDown` 音量 ±5%，`M` 静音，`F` 全屏，`Home` / `End` 跳到开头/结尾，`Esc` 关闭倍速菜单；按钮自身保留原生 Enter/Space 激活，音量滑块保留原生方向键。Live UI 下 `ArrowLeft` / `ArrowRight` 在 DVR 窗口内移动并夹取到 `[seekableStart, seekableEnd]`，`Home` 到 DVR 窗口起点，`End` 回直播边缘并恢复播放；无 DVR 时左右与 `Home` 不移动，`End` 仅恢复播放。
- **无障碍**：根节点分组与含标题的 `aria-label`；视频元素带可读标签；所有图标按钮与 LIVE 徽标提供 `aria-label` 与 `title`（落后时说明「已落后直播 N 秒，点击回到直播」），装饰 SVG 与 LIVE 圆点 `aria-hidden="true"`；等待区域 `role="status"`、错误层 `role="alert"`、状态变化经 `.ae-sr-only` `role="status"` 礼貌播报；进度条 `aria-valuetext` 在直播下播报已播放时间、直播标签与落后状态；重试与菜单项键盘可达；控制栏隐藏时 `visibility: hidden` 使其不可聚焦。
- **视觉、降级与响应式**：玻璃控制层、标题胶囊与 LIVE 徽标使用 `--ae-fill-glass` / `--ae-filter-glass` 与柔彩染色，无实线边框、无内阴影；LIVE 徽标为圆角跟随 `--ae-video-inner-radius` 的玻璃胶囊，带圆点脉冲与落后状态色；字幕层采用深色半透明玻璃且无边框；根节点 `.ae-card` 遵循 `data-ae-theme`、`data-ae-palette`、`data-ae-radius`、`data-ae-surface`、`data-ae-transparency`、`data-ae-container`，`surface: 'none'` 本地设置 `data-ae-container="off"` 并附加 `ae-video-player-surface-none`；内部使用 `--ae-video-radius` / `--ae-video-inner-radius` 跟随全局或局部圆角。按钮与滑块沿用 Aether 左下角 L 形焦点高光、按压回弹与拇指按压缩放；原生 `<video>`（`tabIndex=0`）经键盘聚焦时在舞台左下角绘制 Aether L 形焦点高光（`::after` 遮罩，鼠标点击不显示），高对比/强制颜色改为舞台可见系统实线轮廓，减少动效下即时显示；`prefers-reduced-motion: reduce` 归零过渡并停止旋转/脉冲；LIVE 圆点在 `prefers-reduced-motion`、`prefers-contrast: more` 与 `forced-colors` 下无脉冲、为静态指示；`data-ae-transparency="reduced"`、`prefers-reduced-transparency: reduce`、`prefers-contrast: more` 回退实色无模糊（含 LIVE 徽标）；`forced-colors: active` 使用系统 `Canvas` / `CanvasText` / `ButtonText` / `Highlight` / `GrayText`（含 LIVE 圆点、无 DVR 指示与进度轨道）；容器查询在 ≤520px 隐藏音量滑块与百分比、缩小 LIVE 徽标与按钮、≤360px 进一步缩小 LIVE 徽标；空间不足时通过 `ResizeObserver` 与宽度阈值把倍速、字幕、画中画、LIVE 与弹幕输入入口折叠进玻璃「更多」菜单，空间恢复后自动还原，避免横向溢出。
- **路径与编解码兼容**：视频地址按页面 URL 解析——`showcase/examples/video-player.html` 使用 `media/...`，组件总览 `showcase/index.html`（`gallery/gallery.js`）使用 `examples/media/...`，两者在 `file://`、本地 HTTP 与子路径部署下都指向同一 `showcase/examples/media/` 目录；示例页在 `file://` 下自动使用内嵌 WebVTT 数据地址（`data:text/vtt`），HTTP(S) 下读取 `media/aether-demo.vtt`，其余媒体路径均保持相对页面目录，不依赖绝对根路径。部分 Chromium/Linux 构建缺少 H.264/AAC 解码或无法播放 H.264 Main 等较高级别配置，因此演示提供 WebM（VP9 + Opus）与 MP4（H.264 Constrained Baseline、`yuv420p`、`+faststart`、AAC-LC）双源；单源 MP4 建议 Baseline、`yuv420p` 与 `+faststart`（moov 前置），单源 WebM 建议 VP8/VP9 + Opus/Vorbis。
- **已知限制**：视频格式取决于浏览器原生 `<video>` 支持，不内置 HLS/DASH 或 DRM，也不捆绑任何播放库；Live UI 仅基于原生 `<video>` 的 `duration` / `seekable` 与 `srcObject`（原生 HLS、MediaStream/WebRTC/captureStream 等），`live: true` 在普通点播文件上仅模拟直播界面并把 `seekable` 窗口当作 DVR，无 `seekable` 的直播源没有 DVR 回看；字幕仅单轨开关与自绘字幕层，不内置多语言切换 UI；全屏与画中画取决于浏览器能力与权限，失败时 Promise 解析为 `false`；画中画按钮仅在支持时显示；`file://` 下 Chrome 等浏览器将本地文件视为独立源，会拦截 `<track src="本地文件">` 并输出控制台安全提示，离线字幕请使用 `data:text/vtt` 或 Blob URL；错误态重试依赖来源恢复可用。

- `Aether.media.mountList(root, player, options)`：通用媒体列表（搜索、分组、文件选择、当前项）；`variant: 'queue'` 为播放队列，标题、计数单位与文案可用选项覆盖。列表样式与通用 `.ae-list` 分开，组件自带磨砂卡片；卡片遵循 `data-ae-container` 容器表面开关，默认 `off` 时无容器表面，可在根级启用。

播放器、控制条、列表、时间同步文本与视频播放器都沿用当前主题、色卡、圆角、表面和透明档位（容器卡片同样遵循 `data-ae-container`，默认关闭；视频播放器可用 `surface: 'none'` 局部关闭自身容器表面），并遵循减少动效、减少透明度、高对比与强制颜色回退。媒体组件的完整组合示例与音乐流媒体示例见 [通用媒体组件与音乐流媒体示例](music.md)；发行包内的组件目录与最小用法见 [COMPONENTS.md](../platforms/web/COMPONENTS.md)。

### Canonical examples 索引

| 场景 | GitHub Pages | 源码 |
| --- | --- | --- |
| 标准示例索引：全部场景组合入口 | <https://askaeth.github.io/AetherUI/showcase/examples/index.html> | [index.html](../showcase/examples/index.html) |
| 数据表：发布记录、状态徽标与本地筛选 | <https://askaeth.github.io/AetherUI/showcase/examples/table.html> | [table.html](../showcase/examples/table.html) |
| 服务监控：指标网格、图表与数据表 | <https://askaeth.github.io/AetherUI/showcase/examples/monitoring.html> | [monitoring.html](../showcase/examples/monitoring.html) |
| 响应式应用外壳：顶栏、侧栏与内容区自适应 | <https://askaeth.github.io/AetherUI/showcase/examples/app-shell.html> | [app-shell.html](../showcase/examples/app-shell.html) |
| 应用外壳：响应式工作台与表格 | <https://askaeth.github.io/AetherUI/showcase/examples/dashboard.html> | [dashboard.html](../showcase/examples/dashboard.html) |
| 设置表单：字段、开关、选择与保存操作 | <https://askaeth.github.io/AetherUI/showcase/examples/settings.html> | [settings.html](../showcase/examples/settings.html) |
| 媒体播放器组合：听音室、队列与时间同步文本 | <https://askaeth.github.io/AetherUI/showcase/examples/music-streaming/index.html> | [music-streaming/index.html](../showcase/examples/music-streaming/index.html) |
| 异步歌词：空状态、纯文本与 `updateTrack` 热更新 | <https://askaeth.github.io/AetherUI/showcase/examples/timed-text.html> | [timed-text.html](../showcase/examples/timed-text.html) |
| 内嵌底栏 dock：`surface: 'none'` 与 `.ae-bottombar` 单层表面 | <https://askaeth.github.io/AetherUI/showcase/examples/dock-bar.html> | [dock-bar.html](../showcase/examples/dock-bar.html) |
| 视频播放器：自包含控件、字幕、直播 UI、事件状态与主题/色卡/圆角/容器切换 | <https://askaeth.github.io/AetherUI/showcase/examples/video-player.html> | [video-player.html](../showcase/examples/video-player.html) |
| 落地页：导航、内容面板与操作 | <https://askaeth.github.io/AetherUI/showcase/examples/landing.html> | [landing.html](../showcase/examples/landing.html) |

示例仅保留在源码仓库 `showcase/examples/`，不随发行包分发；页面均为响应式，可在桌面与窄屏视口查看。

## 状态与数据

```html
<span class="ae-badge ae-success">已完成</span>
<span class="ae-badge ae-warning">即将到期</span>
<span class="ae-badge ae-danger">需要处理</span>
<div class="ae-alert" role="status">偏好已保存。</div>
<label>每周进度 <progress class="ae-progress" max="100" value="68">68%</progress> 68%</label>
<table class="ae-table" data-ae-container="on">
  <caption>本周专注记录</caption>
  <thead><tr><th scope="col">日期</th><th scope="col">时长</th></tr></thead>
  <tbody><tr><th scope="row">周一</th><td>45 分钟</td></tr></tbody>
</table>
```

`.ae-badge` 默认中性，状态色配文字。普通结果更新用 `role="status"`，需要立即注意的动态错误用 `role="alert"`，同一变化只播报一次。短暂反馈可在页面事件中调用 `window.Aether.toast('偏好已保存')`，参数作为纯文本礼貌播报，焦点留在任务处。需采取行动的消息保留在页面内。进度未知时省略 `value` 并将数值文案改为「处理中」。窄屏数据表用有名称、可聚焦的局部滚动区保留列关系。

## 标签页 Tabs

```html
<section class="ae-tabs">
  <div role="tablist" aria-label="设置分组" data-ae-container="on">
    <button type="button" class="ae-tab" role="tab" aria-selected="true" aria-controls="appearance" id="appearance-tab">外观</button>
    <button type="button" class="ae-tab" role="tab" aria-selected="false" aria-controls="focus" id="focus-tab" tabindex="-1">专注</button>
  </div>
  <div id="appearance" role="tabpanel" aria-labelledby="appearance-tab" tabindex="0">主题偏好</div>
  <div id="focus" role="tabpanel" aria-labelledby="focus-tab" tabindex="0" hidden>专注目标</div>
</section>
```

每组只有一个可用标签在 Tab 顺序内。左右方向键循环移动并立即选中，Home / End 跳到首尾，跳过禁用项。面板随选择同步 `hidden`，Tab 可进入当前面板。采用此模式时内容应已在本地准备好。

## 排列方向 Orientation

五端统一使用同一语义控制标签页、选择控件组与字段分组的排列方向：默认横向（省略时不改变既有布局），显式设为竖向时只改变布局、对齐与键盘方向；竖向排列不引入额外容器表面、实线边框或内阴影，沿用各端既有的 surface、透明度、圆角、色卡、容器表面开关、高对比、强制颜色、减少动效与左下角 L 形焦点高光。竖向布局不是另一套组件，只是同一组件在纵向轴上的排布与响应式裁剪。

### 参数与 API 映射

| 端 | 参数 / API | 支持组件与分组 | 竖向行为、键盘与无障碍 |
| --- | --- | --- | --- |
| Web 当前源码 | `data-ae-orientation="horizontal\|vertical"`（默认 `horizontal`，可写在组件根或分组容器） | `.ae-tabs`、`.ae-field-group`、`.ae-fieldset`（含原生 `fieldset` / `.ae-field-row`）、`.ae-field-row`、`.ae-field-control`、`.ae-form-actions` / `.ae-form`、`.ae-confirm-actions` / `.ae-drawer-footer` / `.ae-dialog`、`.ae-detail-actions` / `.ae-detail-header`、`.ae-content-panel-actions` / `.ae-content-panel`、`.ae-empty-state-actions` / `.ae-empty-state`、直接含多个 `<label>` 的选择分组容器 | 竖向 Tabs：标签栏纵列在左、面板在右，剩余宽度不足 12rem 时面板自动折到下一行并占满宽度；`aether.js` 在初始化与属性变更时同步 `[role="tablist"]` 的 `aria-orientation`，竖向用 `ArrowUp` / `ArrowDown`，横向用 `ArrowLeft` / `ArrowRight`，`Home` / `End` 通用；选择控件组逐项左对齐堆叠，保留原生 `<input>` 语义与 Space / 方向键行为 |
| JVM 0.1.0 | `Orientation.HORIZONTAL / VERTICAL`（默认 `HORIZONTAL`；`key()`、`fromKey(...)`、`setOrientation(...)`） | `AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup` | 竖向标签栏纵列在左、内容面板在右；竖向仅绑定上/下与 `Home` / `End`，横向仅绑定左/右；窄宽度下标签列、文字与下划线裁剪不溢出；`AetherFieldGroup` / `AetherRadioGroup` 横向按宽度折行、竖向左对齐堆叠（默认间距 8px） |
| Go 0.1.0 | `OrientationHorizontal / OrientationVertical`（默认 `OrientationHorizontal`；`Key()`、`OrientationFromKey(...)`、`SetOrientation` / `SetOrientationKey`） | `AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup` | 竖向标签纵列、统一列宽，`TabIndexAt` 按方向命中；宿主把按键交给 `HandleKey` 时竖向上/下、横向左/右、`Home` / `End` 通用；`Layout` / `PreferredSize` 与窄宽裁剪随方向更新 |
| Python 0.1.0 | `Orientation.HORIZONTAL / VERTICAL`（默认 `HORIZONTAL`；`key`、`from_key(...)`、`set_orientation(...)`） | `AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup` | 竖向标签纵列、统一标签宽，`tab_index_at` 按方向命中；`handle_key` 竖向上/下、横向左/右、`Home` / `End` 通用；`layout(bounds)` / `preferred_size()` 与窄宽裁剪随方向更新 |
| Unity 当前源码 | `AetherOrientation.Horizontal / Vertical`（默认 `Horizontal`；`AetherOrientations.Key()` / `FromKey(...)`、`SetOrientation` / `SetOrientationKey`、`Orientation` 属性） | `AetherTabs` / `AetherTabItem`、`AetherRadioGroup`、`AetherFieldGroup` | 竖向标签纵列在左、内容面板在右，竖向仅处理上/下键与 `Home` / `End`（横向仅左/右）；`AetherRadioGroup.ApplyLayout(container)` 与 `AetherFieldGroup` 使用 flex 方向与 `Gap`（默认 8px）排布；`AccessibleDescription` 暴露 `horizontal` / `vertical`；窄宽度 `flexWrap`、`minWidth = 0` 与页签裁剪避免横向溢出 |

### Web 用法、键盘与 ARIA

```html
<div class="ae-tabs" data-ae-orientation="vertical">
  <div role="tablist" aria-label="统计周期">
    <button class="ae-tab" id="day" role="tab" aria-selected="true" aria-controls="today">今日</button>
    <button class="ae-tab" id="week" role="tab" aria-selected="false" aria-controls="weekly" tabindex="-1">本周</button>
  </div>
  <div id="today" role="tabpanel" aria-labelledby="day">今日内容</div>
  <div id="weekly" role="tabpanel" aria-labelledby="week" hidden>本周内容</div>
</div>

<div class="ae-field-group" data-ae-orientation="vertical" role="group" aria-label="通知渠道">
  <label><input class="ae-check" type="checkbox" checked> 邮件</label>
  <label><input class="ae-check" type="checkbox"> 短信</label>
  <label><input class="ae-check" type="checkbox"> 站内信</label>
</div>
```

- 在 `.ae-tabs` 根设置 `data-ae-orientation="vertical"` 即可；也可在 `[role="tablist"]` 上直接写 `aria-orientation="vertical"`（或 `data-ae-orientation="vertical"`），仅靠 CSS 也能得到竖向布局。移除 `data-ae-orientation` 后回落为默认 `horizontal`，脚本写入的 ARIA 值不会被误当作作者设置。
- 在竖向根组件（`.ae-form`、`.ae-fieldset`、`.ae-dialog`、`.ae-content-panel`、`.ae-empty-state`、`.ae-detail-header`）上设置同名属性时，其对应操作组与字段分组会跟随竖向；子分组显式设置 `data-ae-orientation="horizontal"` 可恢复横向（如 `.ae-field-group[data-ae-orientation="horizontal"]`）。未内置样式的自定义横向结构可自行设置 `flex-direction: column`。
- 竖向 Tabs 采用可折行 flex 布局：标签栏 `flex: 0 0 auto` 纵向排列，面板 `flex: 1 1 12rem` 且 `min-width: 0`，剩余宽度不足 12rem 时面板折到下一行并占满宽度，面板文本使用 `overflow-wrap: anywhere`；标签栏仍保持纵向滚动与 `--ae-scrollbar-control-inset` 内缩。选择控件组与操作组在窄宽度下保持纵向排布，不依赖视口断点。
- 保留原生控件语义：复选使用 `type="checkbox"` + `.ae-check`，单选使用 `type="radio"` + `.ae-radio` 并共用 `name`，开关使用 `type="checkbox" role="switch"` + `.ae-switch`；分组使用 `<fieldset>` + `<legend>`，或 `role="group"` 配合 `aria-label` / `aria-labelledby` 命名。竖向选中态下划线、左下角 L 形焦点高光、标签栏圆角与表面、`data-ae-container` 与 `prefers-reduced-motion` 降级沿用既有样式，键盘与读屏结果在触发时立即可用。

### 各端最小调用

```java
// JVM：默认 HORIZONTAL；未知键回退横向
AetherTabs tabs = new AetherTabs(theme, Orientation.VERTICAL);
tabs.setOrientation("vertical");
AetherFieldGroup fields = new AetherFieldGroup(theme, Orientation.VERTICAL);
```

```go
// Go：默认 OrientationHorizontal；未知键回退横向
tabs.SetOrientationKey("vertical")
fields.SetOrientation(aetherui.OrientationVertical)
```

```python
# Python：默认 Orientation.HORIZONTAL；未知键回退横向
tabs = AetherTabs(theme, Orientation.VERTICAL)
fields = AetherFieldGroup(theme, Orientation.VERTICAL)
```

```csharp
// Unity：默认 AetherOrientation.Horizontal；FromKey 未知值回退横向
var tabs = new AetherTabs(theme, AetherOrientation.Vertical);
var fields = new AetherFieldGroup(AetherOrientation.Vertical);
fields.Orientation = AetherOrientation.Vertical;
```

完整示例见 [orientation.html](../showcase/examples/orientation.html)；组件总览 `showcase/index.html` 的 Tabs、复选框、单选框、开关组与操作组卡片支持横向 / 竖向切换。各端 API 与窄宽细节见 [Web 说明](../platforms/web/README.md)、[JVM 说明](../platforms/jvm/README.md)、[Go 说明](../platforms/go/README.md)、[Python 说明](../platforms/python/README.md)、[Unity 说明](../platforms/unity/README.md)。

## 对话框 Dialog

```html
<button type="button" class="ae-btn" data-ae-open="about">查看说明</button>
<dialog class="ae-dialog" id="about" aria-labelledby="about-title">
  <h2 id="about-title">专注时长</h2>
  <p>只统计已完成的轮次。</p>
  <button type="button" class="ae-btn" data-ae-close autofocus>知道了</button>
</dialog>
```

ID 引用不带 `#`。基于原生 `showModal()`，进入后焦点应在框内，背景暂不可操作；关闭按钮、Escape 或点击外侧遮罩关闭并恢复触发点。始终保留可见关闭按钮。涉及表单时，仅在验证和保存成功后关闭；取消和遮罩关闭不得自动提交。

遮罩只属于 `dialog::backdrop`，不会通过降低 Dialog 或祖先的 `opacity` / `filter` 压暗弹层自身。未指定时遵循全局透明档位（云母为 42%）；每个对话框可独立设置 `data-ae-backdrop="subtle|default|strong|none"`，分别对应 24%、全局当前档位、62% 和 0% 的页面遮罩。例如：

```html
<dialog class="ae-dialog" data-ae-backdrop="subtle" aria-labelledby="about-title">…</dialog>
<dialog class="ae-dialog" data-ae-backdrop="none" aria-labelledby="preview-title">…</dialog>
```

需要精确的实例值时，在该 Dialog 上覆盖 `--ae-modal-backdrop-alpha: 35%`；这不会影响其他弹层。`none` 也可写作 `transparent`。打开和关闭只过渡 Dialog 的位置/形变与 `::backdrop` 的透明度，表面保持完整材质；`prefers-reduced-motion: reduce` 下这些动画立即静止。

## 下拉操作 Dropdown

```html
<details class="ae-dropdown">
  <summary class="ae-btn">更多操作</summary>
  <div class="ae-menu">
    <button type="button">复制链接</button>
    <button type="button">导出记录</button>
  </div>
</details>
```

沿用原生展开控件与按钮语义。Enter / 空格切换展开，Tab 可进入操作；上下键导航，Home / End 移至首尾。Escape 收起并回到摘要，点击外部或选择操作后收起。页面负责绑定操作；定位时检查视口边缘和祖先容器的裁剪。


## 全局色卡与数据系列

Web 页面可在 `<html>` 上独立切换色卡和明暗主题：

```html
<html data-ae-theme="light" data-ae-palette="default">
<link rel="stylesheet" href="./aether.css">
<link rel="stylesheet" href="./aether-palettes.css">
```

可选 `default`、`ice`、`blush`、`twilight`、`midnight`。`data-ae-palette` 省略或填入未知值时按 `default` 处理；它不改变 `data-ae-theme`、`data-ae-radius`、透明度或密度。入口页面的显示设置会同步修改根属性，弹层、通知、动态图表和代码卡片随根属性即时更新。

`Aether.chart` 的四组数据色变量是 `--ae-data-blue`、`--ae-data-rose`、`--ae-data-teal`、`--ae-data-slate`。每条序列还应使用不同线型、图例和可展开数据表。切换色卡后不要缓存旧的 computed color；按当前主题重绘图表和代码高亮。

透明按钮的文字和面填充是独立层。真实产品应在最终背景上核对半透明主操作；不透明底或 `data-ae-transparency="reduced"` 可作为可靠回退。调试对比度时，明确注明测量的是实际合成面还是无背景图的不透明诊断面。

## 点击高亮过渡

活动导航、筛选按钮、圆角选择和色卡选择在默认状态下保留 `background-color`、`color` 与 `box-shadow` 的平滑过渡。按下反馈立即开始，松开或反向切换自然接续；`focus-visible` 仍即时显示左下角 L 形焦点高光（非填充控件保持 primary 主色，填充控件按填充明暗自适应：深色填充用浅色高光，浅色填充用深色半透明高光，约 55%）。高对比模式用系统轮廓，`prefers-reduced-motion: reduce` 时移除位移和非必要过渡，但保留可感知的终态。

### 玻璃控件焦点高光

搜索框、选择器和文本域在聚焦时保留正面可读性，以局部折面色差与近距单方向柔影平滑进入，同时使用左下角 L 形半边长高光（左边缘下半 50% + 底边缘左半 50%，向中点渐隐）作为焦点指示；不绘制虚线、整圈焦点环或四边阴影，非填充控件保持 primary 主色高光、非法输入焦点高光切为 danger，填充 primary/danger 的主色按钮与选中/开启的开关、复选框、单选等填充控件按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光（约 55%），非交互容器不绘制焦点框。焦点必须在第一帧可辨，点击松开、选中交接和快速反向切换都应从当前状态连续过渡。Web / JVM / Go / Python / Unity 五端共享同一焦点语义；`forced-colors` / 高对比模式改用清晰系统实线轮廓，减少动效模式取消位移但保留静态焦点与选中状态。

## 统一状态过渡

公共控件的状态交接使用同一组时序变量：`--ae-fast` 处理颜色、边缘和阴影，`--ae-slow` 处理透明度与位置，`--ae-state-ease` 和 `--ae-release-ease` 保持入场、按住、松开、取消和反向切换连续。按钮、链接卡、菜单项、开关、复选框、单选框、输入框、选择框、文本域、Tab、Dialog、Dropdown、Toast 和数据表行均覆盖实际存在的 hover / press / focus / checked / selected / open / disabled / validation 状态；状态值和 ARIA 属性仍在事件发生时立即更新。

Tab 的选中面与底部渐变指示条由常驻伪元素绘制，再通过透明度和缩放平滑交接；面板由 `aether.js` 保持旧面板退场与新面板入场的中间帧，快速连续选择会清理旧定时器。Dropdown 菜单关闭时先执行退场再收起可见性，Dialog 关闭按钮、Escape 与遮罩点击同样经过退场，Toast 到期或超出并发上限时淡出后移除。

范围滑块的拇指常态没有白/黑阴影；鼠标或触屏按住时只在原位以 `scale(1.1)` 轻微放大，松开沿弹性曲线恢复，不影响进度位置；键盘 `:focus-visible` 时拇指显示左下角 L 形半边长焦点高光（拇指为 primary 填充，按填充明暗自适应：深色填充用浅色高光，浅色填充用深色半透明高光，约 55%），不绘制虚线、整圈焦点环或四边阴影，点击聚焦不显示。`prefers-reduced-motion: reduce` 将时序变量设为 `0ms`、按压缩放设为 1，并停用面板、菜单、弹层、Toast 和指示条动画；键盘焦点、语义状态和强制色轮廓继续立即可见。

## 动态创建与删除 Motion

动态显隐是纯 opt-in 能力，用于宿主显式新增或移除的节点（如动态列表项、可移除卡片）。状态即时更新、焦点移动和读屏通知不使用、也不等待这些动效；既有 Dialog、Toast、Drawer、Tabs、PathListEditor 行、Chart 刷新、Skeleton / Spinner 的入场退场动画、关键帧以及它们子元素的 hover / focus / 过渡保持原样，不会自动接入。统一时序为进入约 220ms 先快后慢、退出约 140ms 先慢后快，位移约 8px、缩放约 0.96；token 位于 `foundations/tokens.json` 的 `motion.dynamic`，Web 变量为 `--ae-motion-enter-duration`、`--ae-motion-exit-duration`、`--ae-motion-enter-ease`、`--ae-motion-exit-ease`、`--ae-motion-rise`、`--ae-motion-scale`，不改动既有 `--ae-fast` / `--ae-slow` / `--ae-ease` / `--ae-state-ease` / `--ae-release-ease` 与按压、焦点、状态过渡。

- **CSS 工具类**：进入使用 `.ae-enter-fade`（透明度）、`.ae-enter-rise`（透明度 + 位移）、`.ae-enter-scale`（透明度 + 缩放），以 `backwards` 填充播放，结束后不长期覆盖宿主 hover / active / scale；退出使用 `.ae-exit-fade` / `.ae-exit-rise` / `.ae-exit-scale`，以 `forwards` 填充保留终态，供 JS 移除类或节点后清理。只作用于被加类的元素自身，不使用后代选择器，也不会覆盖现有组件规则。
- **JS API**：`Aether.motion.enter(el, variant = 'rise', options)`、`Aether.motion.exit(el, variant = 'fade', options)`、`Aether.motion.remove(el, variant = 'fade', options)`，返回 `Promise<void>`。`variant` 支持 `fade` / `rise` / `scale` / `collapse`；`options` 支持 `duration`（ms）、`easing`、`delay`（ms）、`distance`（px，覆盖 `rise` 位移）、`scale`（覆盖缩放）。实现使用 WAAPI（不支持时按超时兜底），只动画传入元素自身的 `opacity` / `translate` / `scale` 或 `collapse` 的 `height`，不触碰子元素；重复调用会取消旧动画并从当前状态接续或反转；已断开、`hidden` 或 `display: none` 的元素立即完成；`exit` 保留终态供宿主移除，`remove` 在退出后移除元素；`enter` 完成后清理临时内联状态，使宿主原有的 hover / focus / 过渡继续生效。
- **降级与边界**：`prefers-reduced-motion: reduce` 下时长归零、立即完成且不产生动画，但仍保留最终可见性；高对比与强制颜色沿用既有轮廓与系统色。现有浮层的开关、Toast 的自动消失、Drawer 滑入滑出、Tabs 面板交接、PathListEditor 行增删、Chart 刷新与加载指示器继续使用各自内置动画，需要额外显隐动效时由宿主显式调用 `Aether.motion` 或添加工具类。

## Web 跨 URL 跳转与分组入场

同源的两个页面都在 `aether.css` 之后加载 `aether-navigation.css`，即可让支持跨文档视图过渡的浏览器在普通链接跳转时淡出旧页快照。新页面可在正文容器上加 `.ae-enter-stagger`，让前 10 个直接子元素分批淡入并上移。它也适用于单独打开的页面和动态插入的内容。系统开启减少动态效果时跳过动画。用法与边界见 [Web 使用说明](../platforms/web/README.md)。

站内示例可从[组件画廊](../showcase/index.html#examples)进入[标准示例索引](../showcase/examples/index.html)。在同一文档里切换分类时，画廊保留导航和设置，只替换预览内容。通用 Tabs 以 `--ae-slow` 为一次切换的总时长，旧面板占前 40%，新面板占后 60%。选中状态与键盘焦点立即更新。

## 页面/路由切换编排 PageTransition

**定位**：Web `Aether.transition` 与 Unity `AetherViewTransition` 是路由无关、纯 opt-in 的**编排原语**：对项目传入的内容容器执行「旧视图退出过渡并等待完成 → 调用 `render(context)` 挂载新视图 → 新视图进入过渡」，并负责 latest-wins 取消、陈旧 render 丢弃、错误清理、焦点与滚动处理以及 keep-alive 协调。**路由、历史记录、URL 解析、页面状态、登录/权限与数据加载仍由项目负责**；库不读取或修改 `location` / `history`，不接管任何既有组件、Tabs、Dialog、Drawer、Toast 或 `AetherMotion` 的内置动画，不自动扫描或包裹页面内容，也不新增可见容器表面、内阴影或实线边框。状态、ARIA 与读屏结果在触发时更新，不等待动画结束。

**何时使用 / 何时不用**

- 适合：常驻顶栏/侧栏/底栏的应用外壳中切换正文视图；需要“旧视图先退出、新视图再进入”的页面级过渡；在 `render` 中异步加载数据并取消陈旧请求；快速连续导航只保留最后一次切换（latest wins）。
- 不必使用：普通 `.ae-tabs` 面板切换（Tabs 已有内置行为）；单个元素的显隐/删除（使用 `Aether.motion` / `AetherMotion`）；必须跨路由完全不重绘且位于常驻位置的组件，优先放在过渡容器之外的常驻外壳；容器内需要跨路由保留状态时使用下节 keep-alive。

**生命周期与取消/错误**

- 顺序：取消/替换前一个活动过渡 → 收集旧视图中的 keep-alive 组件（先取出）→ 旧视图退出过渡（等待完成）→ 移除旧视图 → 调用 `render` 创建新视图（同步或异步；Web 用 `context.signal`，Unity 用 `ctx.CancellationToken`）→ 挂载新视图并恢复同 key 插槽 → 新视图进入过渡 → 焦点/滚动处理 → 完成。Web 生命周期回调固定为 `onBeforeLeave` → `onAfterLeave` → `onBeforeEnter` → `onAfterEnter`；Unity 事件顺序为 `TransitionStarted` → `ViewExited` → `ViewMounted` → `TransitionCompleted`。
- latest wins：新的切换请求立即取消进行中的退出/进入动画并中止旧 render 的 `signal` / `CancellationToken`；陈旧 render 之后 resolve/reject 不挂载，也不产生未处理拒绝。Web 旧 `go()` Promise settle 为 `{ status: 'cancelled', cancelled: true, reason: 'superseded', view }`；Unity 旧 handle 标记 `IsCancelled`、`CancelReason = Replaced`。显式取消：Web `controller.cancel(reason)` / Unity `Cancel()` 在退出阶段恢复旧视图并保留为当前视图，在等待 render 阶段保持容器为空，在进入阶段停止动画并保留新视图自然终态；Unity `CompleteImmediately()` 跳过可跳过的退出/进入动画。
- 错误清理：Web `render` 抛错/拒绝或生命周期回调抛错时调用 `onError(error, context)`，清理旧视图、半透明/位移/缩放残留与 `aria-busy` 后以同一错误 reject `go()`；Unity `render` 抛错、返回 `null` 或异步任务失败时清理容器（为空）、`Current = null`、handle 为 `IsFaulted` 并触发 `TransitionFailed`（携带原异常）。下一次切换可正常恢复。
- 焦点与滚动：Web `focus` 默认 `true`，进入完成后依次聚焦新视图内 `[data-ae-autofocus]` → 标题（`h1`–`h6` 或 `[role="heading"]`）→ 视图容器（必要时补 `tabindex="-1"`，不改变 DOM 语义），支持 `false`、selector 或 `{ selector, enabled }`；`scroll` 默认 `'top'`（容器、可滚动祖先与窗口回到顶部），支持 `'keep'` 恢复切换前容器/窗口滚动位置、`'none'`/`false` 不处理。Unity `FocusMode` 默认 `FirstFocusable`（可设 `None` / `Container` / `Custom` + `FocusResolver`；找不到且 `FocusFallbackToContainer` 时临时把容器设为 `focusable`、`tabIndex = -1`，`Destroy` 恢复），`ResetScrollToTop` 默认把新视图子树中首个 `ScrollView`（含根）的 `scrollOffset` 归零，可关闭；控制器暴露 `AccessibleRole`（默认 `"region"`）、`AccessibleName`、`AccessibleDescription` 与 `IsBusy` 供宿主转发读屏。
- 动效与减少动效：Web 默认进入 `rise`（220ms 先快后慢）、退出 `fade`（140ms 先慢后快），支持 `fade` / `rise` / `scale` / `collapse` 或自定义时长、缓动、延迟、位移与缩放，复用 `--ae-motion-*` tokens；Unity 默认 `EnterVariant = Rise`、`ExitVariant = Fade`，取自 `tokens.motion.dynamic`（经 `AetherMotion`）。`prefers-reduced-motion: reduce`（Web）或 `AetherTheme.ReducedMotion` / `options.WithReducedMotion()`（Unity）时跳过动画并立即完成，DOM 挂载/移除、焦点、滚动、`aria-busy`/busy 状态、事件与回调仍按序执行。Unity 帧由 UI Toolkit 调度器约每 16ms 驱动，宿主/测试可用 `Advance(deltaMs)`；此处的同文档编排不依赖跨文档视图过渡。
- 销毁：Web `controller.destroy()` 取消切换并 settle Promise、恢复容器 `aria-busy` 与内联动画样式、释放 keep-alive 缓存并派发释放事件；之后 `go()` 返回 rejected Promise，当前视图 DOM 保留归宿主所有。Unity `Destroy()` 取消活动过渡、移除当前视图、清空 keep-alive 缓存、恢复容器被临时修改的 `focusable` / `tabIndex` 并清空全部事件订阅；之后 `Go` 抛 `ObjectDisposedException`。

**接入步骤（Web）**

1. 按常规加载 `aether.css` 与 `aether.js`（`defer`），无需构建步骤。
2. 写出常驻外壳，只在需要切换的内容区域放一个容器元素；容器内只放视图节点，不要放需要常驻的顶栏/侧栏/底栏/播放器（除非明确使用 keep-alive）。
3. 由项目选择并维护路由（原生 History API、hash、框架路由均可），在路由变化时调用 `controller.go(render, options?)`；`render(context)` 返回 Node / Element / DocumentFragment、`null` 或 Promise。容器在 render 等待期间带 `aria-busy="true"`，加载指示放在常驻外壳或由 `controller.isTransitioning` / `whenIdle()` 驱动。
4. 快速连续切换由 latest wins 自动取消旧过渡；显式取消用 `controller.cancel(reason)`；页面卸载或框架组件销毁时调用 `controller.destroy()`。

```html
<link rel="stylesheet" href="./aether.css">
<script src="./aether.js" defer></script>
<header class="ae-topbar" data-ae-container="on">…常驻顶栏…</header>
<main id="view"></main>
<script>
  document.addEventListener('DOMContentLoaded', () => {
    const view = document.getElementById('view');
    const controller = Aether.transition.mount(view, {
      enter: 'rise', exit: 'fade', focus: true, scroll: 'top', keepAlive: true
    });
    async function route() {
      const path = location.pathname;
      try {
        const outcome = await controller.go(async context => {
          const response = await fetch(`/api${path}`, { signal: context.signal });
          if (!response.ok) throw new Error(`加载失败：${response.status}`);
          return buildView(await response.json()); // 返回 Element
        }, {
          onError: (error) => console.error(error)
        });
        if (outcome.status === 'cancelled') return; // 被更新的 go / cancel 取代
      } catch (error) {
        // 已由 onError 处理，容器与内联状态已清理
      }
    }
    window.addEventListener('popstate', route);
    route();
  });
</script>
```

**接入步骤（Unity）**

1. 在页面根布局中创建视图宿主容器，把 `AetherTopbar` / `AetherBottombar` / `AetherSidebar` 等常驻外壳放在容器外；控制器只管理 `container` 的直接视图子元素。
2. 用 `AetherViewTransition.Mount(container, options)` 创建控制器，按需设置 `EnterVariant` / `ExitVariant`、`Theme`（含 `ReducedMotion`）、`FocusMode` / `FocusResolver`、`ResetScroll`、`KeepAlive` 等。
3. 项目自己的路由/菜单调用 `Go(key, render)`（`render` 可返回 `VisualElement`、使用 `Func<VisualElement>` 或 `async Task<VisualElement>`）；`render` 中检查 `ctx.CancellationToken` / `ctx.IsCancelled` 以避免陈旧工作。
4. 场景或组件销毁时调用 `controller.Destroy()`；需要确定性测试或自定义时钟时用 `controller.Advance(deltaMs)` / `handle.Advance(deltaMs)`。

```csharp
using Aether.UI;
using UnityEngine.UIElements;

var viewHost = new VisualElement { name = "view-host" };
var options = new AetherViewTransitionOptions()
    .WithEnterVariant(AetherMotionVariant.Rise)
    .WithExitVariant(AetherMotionVariant.Fade)
    .WithTheme(theme)                                      // 包含 ReducedMotion
    .WithFocus(AetherViewTransitionFocusMode.FirstFocusable)
    .WithResetScroll(true)
    .WithKeepAlive(true);                                  // 默认识别 KeepAlive 标记

var transitions = AetherViewTransition.Mount(viewHost, options);

AetherViewTransitionHandle handle = transitions.Go("settings", ctx => {
    var page = new VisualElement();
    page.Add(new AetherCard("设置", theme));
    return page;
});

// 快速连续切换：旧 handle 被取消，陈旧 render 的 CancellationToken 已取消且结果不会挂载
// await handle.Completion; // Task<bool>：true 完成，false 取消/被替换/失败/销毁
```

**各平台现状**

| 平台 | 页面/路由切换编排 | 说明 |
| --- | --- | --- |
| Web 当前源码 | 已提供 `Aether.transition` | 路由无关的 opt-in 编排；支持 `go` / `cancel` / `destroy` / `whenIdle`、生命周期回调、`AbortSignal`、`aria-busy`、焦点与滚动选项；示例见 [page-transition.html](../showcase/examples/page-transition.html)。 |
| Unity 当前源码 | 已提供 `AetherViewTransition` | 与 Web 语义对齐；支持同步/异步 `Go`、`Cancel` / `CompleteImmediately` / `Destroy` / `Advance`、handle 与事件、`AccessibleRole` / `Name` / `Description` / `IsBusy`；详见 [Unity 说明](../platforms/unity/README.md)。 |
| [Qt 0.1.0](../platforms/qt/README.md) | `AetherView.page` 切换 QML 页面 | 旧页退出后释放。需要保留的模型放在视图外，见 [Session.qml](../platforms/qt/gallery/Session.qml) |
| JVM 0.1.0 / Go 0.1.0 / Python 0.1.0 | 暂无编排原语 | 为即时/自绘组件库，页面切换与路由由宿主负责；可自行组合显隐状态与现有过渡属性。 |

## 组件跨页保留 Keep-Alive

**定位**：页面/路由切换时把指定组件实例从旧视图原样保留到新视图，避免重建导致输入值、计时器、媒体/JS 状态与事件监听丢失。它是页面/路由切换编排的可选子能力：Web 用 `data-ae-keep-alive` + `Aether.transition` 的 `keepAlive` 选项（默认启用识别），Unity 用 `AetherElement.KeepAlive` / `KeepAliveKey` + `AetherViewTransition`（默认启用识别）。它不要求专用 class，不自动给既有组件加属性，也不跨页面刷新持久化；JVM / Go / Python 暂无对应编排与保留原语。

### Web：`data-ae-keep-alive`

- 任意组件根节点加 `data-ae-keep-alive="稳定 key"`（如 `<section data-ae-keep-alive="player">…</section>`）；空值回退元素 `id`（key 为 `#<id>`），再没有则按视图内匹配顺序使用 `auto:<index>` 兜底，推荐显式使用稳定且唯一的 key；同一视图内重复 key 只捕获第一个，其余按普通节点退出。自定义选择器/key 属性用 `keepAlive: { selector, keyAttribute, animate }`；`keepAlive: false` 或 `{ enabled: false }` 完全关闭捕获/恢复（`context.keepAlive` 为空）。
- 插槽与上下文：旧视图退出前把命中节点按 key 原样取出（保留同一个 DOM 实例、事件监听、输入值、媒体/JS 状态与计时器），旧视图其余节点照常退出销毁；新视图出现同 key 插槽时用保留实例原位替换，若项目仍新建同 key 节点也会被保留实例替换并丢弃新节点；新视图没有同 key 时保留实例留在缓存（脱离文档）不销毁，后续任意视图再次出现同 key 时恢复。`render(context)` 与生命周期回调暴露 `context.keepAlive`（`Map<key, Element>` 缓存快照）与 `context.keepAliveKeys`，`go()` 成功 outcome 的 `restored` 为本次恢复节点数组。
- 过渡结束或取消时只还原动效接管的属性，保留宿主原有的内联样式、类名和输入值。
- 单次 `go` 传入 `keepAlive: false` 时，渲染上下文的 `keepAlive` 和各阶段的 `keepAliveKeys` 均为空。已有缓存仍可供后续启用保留的切换使用。
- 音视频节点脱离文档后浏览器可能暂停播放。需要跨页连续播放时，请将播放器放在切换容器之外。
- 控制器不会给保留实例写入固定 `width`/`height`、`position: absolute` 或 `transform`；实例插回插槽后由当前容器的 CSS 布局决定尺寸与定位，媒体查询、Grid/Flex 与容器查询（插槽祖先需自行设置 `container-type`）照常生效，布局保持响应式而不冻结。切回缓存期间移出焦点，输入内容与内部状态保持不变，恢复后的焦点由新视图 `focus` 选项决定。
- 动画策略：默认 `keepAlive.animate: false`，保留实例自身不重新播放进入/退出动效（不经过 `Aether.motion`），旧视图退出前已先取出，新视图挂载时在原位恢复；包含它的视图容器仍按 `enter`/`exit` 播放视图级过渡。若希望完全无位移的视觉连续，请把组件放到过渡容器外的常驻外壳，或对该切换设置 `enter: false, exit: false` / `motion: false`；设为 `animate: true` 时保留实例自身会在缓存前播放退出、恢复后播放进入。
- 缓存、释放与清理：`controller.releaseKeepAlive(key?)` 释放指定/全部缓存实例并返回数量/布尔；`controller.getKeepAliveKeys()` 查看缓存 key；`controller.destroy()` 连同缓存一起释放。释放/销毁时在被释放节点上派发 `aether:keep-alive:release`（`bubbles: false`）事件，供组件清理内部计时器、监听器或播放器资源；销毁时当前视图中的 keep-alive 节点也会收到该事件，但当前视图 DOM 仍保留（归宿主所有）。快速连续切换、取消、`render` 报错时缓存与节点保持一致：退出阶段取消会把已取出实例放回旧视图原占位，`render` 报错时已捕获实例保留缓存不泄漏。
- 限制：仅同一文档、同一控制器创建的内容容器内生效，不跨页面重载持久化（跨刷新状态请写入 `localStorage`/服务端）；缓存在恢复、显式释放或销毁前持有节点引用；保留实例默认是脱离文档的 DOM 节点，JS 状态、计时器、输入值与事件监听保留，媒体元素保留实例与播放/JS 状态，但不同浏览器对脱离文档的视频画面渲染/继续解码行为可能不同，需要持续可见播放的媒体请放常驻外壳；仅匹配容器视图内（含视图根节点自身）符合选择器的元素，动态列表推荐显式稳定 key。`prefers-reduced-motion: reduce` 只跳过动画，不影响缓存/恢复与焦点、`aria-busy` 清理。

```js
const controller = Aether.transition.mount(document.getElementById('view'), {
  keepAlive: { selector: '[data-ae-keep-alive]', keyAttribute: 'data-ae-keep-alive', animate: false }
});

controller.go(context => {
  const view = document.createElement('article');
  view.innerHTML = '<h1>工作台</h1><div data-ae-keep-alive="player"></div>';
  if (!context.keepAlive.has('player')) {
    view.querySelector('[data-ae-keep-alive="player"]').replaceWith(createPlayer());
  }
  return view; // 有缓存时保留同 key 插槽，编排器挂载后替换为保留实例
});
```

完整示例见 [keep-alive.html](../showcase/examples/keep-alive.html)（跨路由保留计时器/输入状态、DOM 引用不变、容器宽度响应式与释放/销毁清理）。

### Unity：`KeepAlive` / `KeepAliveKey`

- `AetherElement` 提供 `KeepAlive`（默认 `false`）与 `KeepAliveKey`（为空时回退 `element.name`），以及 `WithKeepAlive(...)` / `SetKeepAlive(...)`；`AetherKeepAliveSlot(key)`（或 `AetherViewTransition.CreateKeepAliveSlot(key)`）是无表面/阴影、`pickingMode = Ignore` 的占位节点，仅作占位解析目标，不进入缓存，也不会替换之后新建的同 key 真实组件。
- 收集与恢复：控制器默认启用识别（`WithKeepAlive(false)` 可关闭），只收集视图根节点**子元素**中的 `AetherElement` 标记组件（视图根自身与空 `AetherKeepAliveSlot` 不收集）；同一视图内重复 key 时先遇到的生效，新的活动实例会替换同 key 旧缓存。旧视图退出前按 key 存入缓存，保留同一个 `VisualElement` 实例、内部状态、输入值、事件订阅与子树，旧视图其余元素照常退出销毁；新视图出现同 key 的 `AetherElement` 标记或 `AetherKeepAliveSlot` 占位时用缓存实例原位替换，宿主也可直接把 `render` 上下文 `TryGetKeepAlive(key, out VisualElement)` 返回的实例加入新视图（控制器识别并消费缓存，不重复插入）。`render` 上下文暴露 `KeepAliveKeys`、`HasKeepAlive(key)`、`TryGetKeepAlive(key, out VisualElement)`。新视图不含该 key 时实例保持脱离层级的缓存状态，之后出现同 key 插槽再恢复。
- 恢复与响应式布局：恢复前还原收集时的过渡相关内联样式快照（`opacity`、`translate`、`scale`、`rotate`、`height`、`overflow`、`display`、`visibility`、`visible`），清理退出/缓存期间残留；不写入或冻结 `width`、`position` 或固定尺寸，组件自身固有内联尺寸（如按钮高度）与 Yoga/flex 响应式布局照常生效。切出缓存时若焦点位于该实例内会记录焦点元素并在恢复时（`RestoreKeepAliveFocus` 默认 `true`）恢复，同时先把焦点临时移到容器避免丢失。
- 动画与释放：默认 `ReplayKeepAliveAnimation = false`，保留实例不单独重播进入/退出动画（不调用 `AetherMotion` 作用于该实例；外层视图根节点自身的进入/退出动画仍按常规作用于整个视图树）；设为 `true` 时恢复后会对保留实例额外运行一次 `AetherMotion.Enter`（使用当前 Enter 选项），`Advance(deltaMs)` 与 `CompleteImmediately()` 同样驱动/完成重播动画。`Destroy()` 与 `ClearKeepAlive()` 释放全部缓存引用，`ReleaseKeepAlive(key)` 显式释放单个 key；无匹配实例会一直留在缓存直到同 key 复用或上述释放。取消/错误/快速切换时缓存与层级保持一致：退出阶段取消会把已收集实例按原位置放回旧视图；render 等待阶段取消/失败保留缓存；失败/恢复成功后缓存按 key 精确消费。
- 限制：只保留实例与子树，不序列化数据；不跨场景/刷新持久化；未匹配缓存会一直保留引用，需显式释放。

```csharp
// 跨页面保留搜索输入实例：同一 VisualElement、输入值与事件订阅不重建
var editor = new AetherTextField("搜索", theme)
{
    KeepAlive = true,
    KeepAliveKey = "search-editor",
};

// 新视图 render 中：命中缓存时用占位节点，让控制器原位恢复同一实例
AetherViewTransitionHandle handle = transitions.Go("search-results", ctx => {
    var panel = new VisualElement();
    if (ctx.HasKeepAlive("search-editor"))
        panel.Add(new AetherKeepAliveSlot("search-editor"));
    else
        panel.Add(editor);
    return panel;
});

// controller.ReleaseKeepAlive("search-editor") / controller.ClearKeepAlive() / controller.Destroy()
```
