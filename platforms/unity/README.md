# Aether UI · Unity 源码与 UPM 包

> **Unity 源码预览**　`AetherViewTransition`、跨页保留、`AetherOrientation` 和 `AetherFieldGroup` 在 `unity/v0.1.0` 之后加入。试用时请在 Package Manager 中从本地磁盘选择当前仓库的 `platforms/unity/package.json`。

Aether UI 的 Unity 包：UPM 包 `com.askaeth.aether-ui`（版本 `0.1.0`，Unity `2022.3`，对应设计语言 `language/v0.1.0`），零外部依赖，命名空间 `Aether.UI`。当前源码包含两个运行时程序集：

- `AetherUI.Core`（`Runtime/Core/`）：token、五套配对色卡、主题与局部覆盖、表面解析、圆角与动效。
- `AetherUI.Components`（`Runtime/Components/`）：UI Toolkit 视觉基础与完整组件集（基础控件、浮层、布局外壳、加载、数据展示、内容表面、路径列表编辑器、媒体 `AetherVideoPlayer`、动态动效辅助 `AetherMotion` 与页面/视图切换编排 `AetherViewTransition`），仅依赖 `AetherUI.Core` 与 Unity 内置 `UnityEngine.UIElements`（播放通过 `UnityEngine.Video` 反射后端按需绑定，不捆绑播放库），不依赖 UXML/USS 资源或额外包。

所有源文件保留 SPDX 版权头（`Aether UI · Unity 0.1.0` / `Copyright 2026 AskaEth` / `SPDX-License-Identifier: Apache-2.0`）。共享语义来自 `foundations/tokens.json` 与 `docs/cross-platform-design-foundation.md`；本包独立实现，不导入 Web / JVM / Go / Python 运行时，核心层既有 API 语义保持不变。

## 安装

对应标签 `unity/v0.1.0`，UPM 包 `com.askaeth.aether-ui@0.1.0`（UPM tarball 为 `com.askaeth.aether-ui-0.1.0.tgz`）。在 Unity 2022.3 工程的 Package Manager 中选择 Add package from git URL：

```text
https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.0
```

或从 GitHub Release `unity/v0.1.0` 下载 `com.askaeth.aether-ui-0.1.0.tgz` 使用 Add package from tarball 安装，也可通过 Add package from disk 指向本目录的 `package.json`。发布包由 `package.json` 的 `files` 白名单限定为 `Runtime/`、`README.md`、`CHANGELOG.md`、`LICENSE.md` 与 `NOTICE.md`（不含 `Tests/` 与 `tools/`）。发布说明见 [Unity 0.1.0 发布说明](../../docs/release-unity-v0.1.0.md)，更新日志见 [CHANGELOG.md](CHANGELOG.md)。

## 目录结构

```text
platforms/unity/
├── package.json                              UPM 清单（com.askaeth.aether-ui 0.1.0 / language/v0.1.0 / 空 dependencies / files 白名单）
├── README.md                                 本说明
├── CHANGELOG.md                              Unity 更新日志（0.1.0）
├── LICENSE.md                                Apache License 2.0 全文
├── NOTICE.md                                 版权与许可声明
├── Runtime/Core/
│   ├── AetherUI.Core.asmdef                  程序集 AetherUI.Core，命名空间 Aether.UI
│   ├── AetherTokens.cs                       token 常量与查表
│   ├── AetherColor.cs                        颜色转换、混色、对比度、26 个语义色角色
│   ├── AetherPaletteData.cs                  5×2×26 = 260 色值表
│   ├── AetherPalette.cs                      五套色卡与绑定实例
│   ├── AetherTheme.cs                        AetherTheme / AetherOverrides
│   ├── AetherSurfaceResolver.cs              表面 × 透明档 × 无障碍回退、ContainerMode
│   ├── AetherRadiusMode.cs                   圆角三档 × panel/control/micro
│   └── AetherEasing.cs                       三次贝塞尔、时长、按压缩放
├── Runtime/Components/
│   ├── AetherUI.Components.asmdef            程序集 AetherUI.Components，引用 AetherUI.Core
│   ├── AetherStyle.cs                        表面应用与模糊回退标记、圆角/排版/过渡/颜色工具
│   ├── AetherElement.cs                      组件基类（主题/覆盖/表面/容器/禁用/无障碍）
│   ├── AetherFocusHighlight.cs               焦点色解析、L 形高光/高对比轮廓构建与焦点环图层
│   ├── AetherMeshBuilder.cs                  网格构建：L 形高光、轮廓、圆角渐变洗色、折线
│   ├── AetherSurfaceWashElement.cs           115° 洗色 + 左上高光网格图层
│   ├── AetherAnimation.cs                    UI Toolkit 调度器过渡辅助
│   ├── AetherCard.cs / AetherButton.cs / AetherBadge.cs / AetherAlert.cs
│   ├── AetherOrientation.cs                 共享排列方向枚举（Horizontal / Vertical）与键值辅助
│   ├── AetherSwitch.cs / AetherCheckbox.cs / AetherRadio.cs（含 AetherRadioGroup）
│   ├── AetherFieldGroup.cs                  复选/单选/开关字段分组（横向换行/竖向堆叠）
│   ├── AetherSlider.cs / AetherProgress.cs
│   ├── AetherTextField.cs（含 AetherTextInputBase）/ AetherTextArea.cs / AetherSelect.cs
│   ├── AetherTabs.cs（含 AetherTabItem，横向/竖向排列）/ AetherList.cs / AetherListItem.cs
│   ├── Overlays/
│   │   ├── AetherDialog.cs                   模态对话框（AetherDialogAction / AetherDialogBackdrop）
│   │   ├── AetherDrawer.cs                   侧边抽屉（AetherDrawerAction / AetherDrawerSide）
│   │   ├── AetherToast.cs                    轻提示与 AetherToastRegion（AetherToastTone）
│   │   └── AetherMenu.cs                     浮层菜单与 AetherMenuItem
│   ├── Layout/
│   │   ├── AetherLayoutShell.cs              布局外壳基类与 AetherLayoutItem
│   │   ├── AetherTopbar.cs / AetherBottombar.cs / AetherSidebar.cs
│   ├── Loading/
│   │   ├── AetherSkeleton.cs                 TEXT / BLOCK / CIRCLE 骨架（AetherSkeletonKind）
│   │   └── AetherSpinner.cs                  ORBIT / PRISM / FOLD / ECHO 指示器（AetherSpinnerVariant）
│   ├── Data/
│   │   ├── AetherTable.cs                    数据表（AetherTableColumn / AetherTableRow / AetherTableAlign）
│   │   ├── AetherCodeCard.cs                 代码卡片
│   │   ├── AetherChart.cs                    图表（AetherChartSeries / AetherChartLegendItem / AetherChartType）
│   │   └── AetherMeshAccumulator.cs          数据/内容组件共享网格累加器（internal）
│   ├── Content/
│   │   ├── AetherContentTypes.cs             AetherStatusTone / AetherEmptyStateIcon / AetherContentAlign / AetherSummaryMode / AetherContentLimitations
│   │   ├── AetherEmptyState.cs / AetherStat.cs / AetherSummary.cs（含 AetherSummaryItem）
│   │   └── AetherDetailHeader.cs / AetherContentPanel.cs
│   ├── Path/
│   │   └── AetherPathListEditor.cs           路径/集合列表编辑器
│   ├── Media/
│   │   ├── AetherVideoTypes.cs               AetherVideoLiveMode / AetherVideoFormat / AetherVideoLiveDetector / AetherVideoMessages / AetherVideoLimitations
│   │   ├── AetherVideoBackend.cs             IAetherVideoBackend / AetherSimulatedVideoBackend / AetherUnityVideoBackend（UnityEngine.Video 反射）
│   │   ├── AetherVideoCenterButton.cs        舞台中央播放/重播按钮（生成几何图标、外置 L 高光）
│   │   └── AetherVideoPlayer.cs              视频播放器（玻璃控制栏、直播 UI、RenderTexture 生命周期）
│   └── Motion/
│       ├── AetherMotion.cs                   纯 opt-in 动态进出场辅助（fade/rise/scale/collapse、Enter/Exit/Remove）
│       ├── AetherViewTransition.cs           页面/视图切换编排（Mount/Go、latest wins、焦点/滚动、keep-alive）
│       └── AetherMotionAssemblyInfo.cs       InternalsVisibleTo("AetherUI.Tests.Editor")
├── Tests/Editor/
│   ├── AetherUI.Tests.Editor.asmdef          仅 Editor，引用 AetherUI.Core 与 AetherUI.Components
│   ├── MiniJson.cs                           测试用最小 JSON 读取器
│   ├── AetherCoreTestRunner.cs               Core 测试入口（tokens/theme/surface/…）
│   ├── AetherComponentsTestRunner.cs         首批控件、焦点高光与排列方向测试入口
│   ├── Overlays/AetherOverlaysTestRunner.cs  浮层组件测试（Dialog/Drawer/Toast/ToastRegion/Menu）
│   ├── Overlays/AetherOverlaysAllTestRunner.cs 浮层/布局/加载组合入口
│   ├── Overlays/AetherTestHarness.cs         浮层/布局/加载共享断言与样式读取工具
│   ├── Layout/AetherLayoutTestRunner.cs      布局外壳测试（Topbar/Bottombar/Sidebar）
│   ├── Loading/AetherLoadingTestRunner.cs    加载组件测试（Skeleton/Spinner）
│   ├── Data/AetherDataTestRunner.cs          数据展示测试（Table/CodeCard/Chart）
│   ├── Data/AetherTestSuite.cs               数据/内容/路径共享断言
│   ├── Data/AetherDataAllTestRunner.cs       数据/内容/路径组合入口
│   ├── Content/AetherContentTestRunner.cs    内容表面测试（EmptyState/Stat/Summary/DetailHeader/ContentPanel）
│   ├── Path/AetherPathTestRunner.cs          路径列表编辑器测试
│   ├── Media/AetherMediaTestRunner.cs        媒体组件测试（视频播放器、后端接缝、直播 UI 与限制说明）
│   ├── Media/AetherMediaAllTestRunner.cs     Core / Components / Media 组合入口
│   ├── Motion/AetherMotionTestRunner.cs      动态动效辅助测试（进出场、取消/反转、减少动效、子元素隔离）
│   ├── Motion/AetherViewTransitionTestRunner.cs 视图切换编排与 keep-alive 测试（生命周期、latest wins、错误、焦点/布局）
│   ├── Motion/AetherMotionAllTestRunner.cs   Core / Components / Motion / ViewTransition 组合入口
│   └── AetherAllTestRunner.cs                完整组合入口：依次运行全部 11 个套件
└── tools/
    ├── verify-unity.sh                       本地 bash：同步、远端批处理、回收日志、清理临时目录
    ├── run-verify.ps1                        远端 PowerShell：Tuanjie -batchmode -nographics
    └── README.md                             核心/组件与验证链路说明
```

## 视觉基础与约定

### AetherStyle / AetherElement

- `AetherStyle`：`ApplySurface(AetherSurfaceResolution)` 返回 `AetherSurfaceApplication`，携带 `Resolution`、`SurfaceColor`、`FillColor`、`FillOpacity`、`RequestedBlurRadius`、`AppliedBlurRadius = 0`、`BackdropBlurSupported = false`、`BackdropBlurFallback`、`TranslucentFillUsed`、`OpaqueFallback`、`FallbackReason`。另提供圆角/无边框写入、排版、过渡（`transitionDuration` / `transitionProperty`）与颜色混合辅助。
- **UI Toolkit 无背景模糊回退**：`AetherStyle.BackdropBlurSupported = false`。解析仍通过 `AetherSurfaceResolver` 计算表面；当主题声明 `WithBackdropBlurAvailable(true)` 且表面处于半透明档时，组件使用解析得到的半透明 `FillColor`（模糊半径实际为 0），并显式标记 `BackdropBlurFallbackActive = true`、`FallbackReason = "ui-toolkit-no-backdrop-blur"`；当宿主未声明背景模糊、减少透明度或高对比时，由解析器回退为不透明填充，标记为 `host-backdrop-unavailable` / `reduced-transparency` / `high-contrast`。组件从不假装已绘制背景模糊。
- `AetherElement`（继承 `VisualElement`）：持有不可变 `AetherTheme` 与 `AetherOverrides`，提供 `SetTheme`、`SetOverrides`、`SetSurfaceModeOverride`、`SetTransparencyOverride`、`SetRadiusModeOverride`、`SetContainerModeOverride`、`SetColorOverride`、`ClearLocalOverrides`；`ResolvedSurface`、`SurfaceApplication`、`ResolveRadius`、`ControlHeight`、`CardPadding`、`TransitionDurationMs`、`PressScale` 读取 token；`SetEnabled(bool)` 应用 0.55 禁用透明度并清理交互状态；`AccessibleName` / `AccessibleDescription` 提供基础无障碍名称与说明。
- 覆盖优先级：显式参数（如 `SetSurfaceModeOverride`）> `AetherOverrides` > 主题全局值；颜色局部覆盖 > 主题 `WithColorOverride` > 色卡。清除/传 `null` 恢复跟随。
- **容器表面开关**：`ContainerMode` 默认 `Off`。容器范围为 `AetherCard`、`AetherTabs` 标签栏、`AetherList`、`AetherDrawer`、`AetherTopbar` / `AetherBottombar` / `AetherSidebar`、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherPathListEditor` 与 `AetherVideoPlayer`（根表面遵循开关，舞台/控制栏内容保留）；OFF 时不绘制背景、洗色与外壳，保留布局、内边距、圆角、色卡与内部状态。`AetherDetailHeader` 的封面始终保留自身柔色填充与洗色，不受根容器开关隐藏。`AetherDialog`、`AetherToast` / `AetherToastRegion` 与 `AetherMenu` 浮层保持自身表面，`AetherSkeleton` 与 `AetherSpinner` 为平面加载元素、不读取容器轴（仍响应局部 surface / transparency / radius 覆盖）；`AetherMotion` 与 `AetherViewTransition` 为纯 opt-in 辅助类、不读取容器轴，也不绘制包装表面。开关不向普通子元素继承，也不改变表面/透明/圆角解析；控件与下拉菜单保持自身表面。
- **无实线边框与无内阴影**：组件不写入边框宽度或内阴影；层级通过填充、半透明、圆角与 `AetherSurfaceWashElement` 的 115° 雾蓝/浅粉洗色和左上高光表达。UI Toolkit 不提供 CSS `box-shadow`（见「已知限制」）。

### Aether 焦点 L 形高光

焦点高光由 `AetherFocusRingElement` 通过 `generateVisualContent` 生成网格绘制（`AetherMeshBuilder.BuildFocusHighlight`）：

- 形状：2px 描边沿左侧边下半 50% 与底边左半 50%，沿组件圆角衔接，向两个边中点渐隐；不绘制整圈焦点环、虚线或四边阴影。
- 颜色：非填充控件使用 `primary`；非法输入使用 `danger`；填充的主/危险按钮与选中/开启的开关、复选框、单选按填充相对亮度自适应——深色填充使用 `onPrimary`/`onDanger` 浅色高光（约 95%），浅色填充使用深色半透明高光（约 55%）。
- 位置：`AetherButton` 等高亮外置（`AetherFocusPlacement.Outside`，绝对定位向外扩展 2px）；输入框/文本域/选择器与复选/单选/开关/标签页焦点高光内置（`Inside`，向内收缩 2px）；滑块焦点高光落在滑块拇指上；`AetherTable`、`AetherChart`、`AetherMenu` 项内置；对话框与抽屉关闭按钮外置。
- 高对比：`AetherTheme.HighContrast` 时改为 3px 实色圆角轮廓（`text` 色）；减少动效：`AetherTheme.ReducedMotion` 时保持静态高光且过渡时长归零。
- 焦点环图层 `pickingMode = Ignore`、绝对定位，不改变布局、不拦截点击，不影响其他子元素。支持 `SetShowFocusRing(bool)` 供宿主/测试显式控制，键盘 `FocusInEvent` 也会显示，鼠标按下聚焦不显示。

### 无障碍基础

- 交互控件设置 `focusable = true`、`tabIndex = 0`，非交互容器/文本设置 `focusable = false`。
- 公开 `AccessibleName` 与 `AccessibleDescription` 字符串，并暴露组件语义角色（`AccessibleRole`：`dialog`、`alert`/`status`、`menu`/`menuitem`、`banner`/`contentinfo`/`complementary`、`status`、`progressbar` 等），随文本/状态更新；标签文本保存在 `Label` / `TextElement` 中。
- 键盘行为：按钮 Space/Enter 激活；开关/复选框/单选 Space 切换/选择；滑块方向键/Home/End；标签页方向键/Home/End；列表项 Space/Enter 激活；选择器 Space/Enter/方向键/Escape 开合与选择；输入框 Enter 触发 `Submitted`；表格 Up/Down/Home/End 选中、Enter/Space 激活；图表 Left/Right/Home/End 选点、Enter/Space 展开/收起数据表；菜单方向键/Home/End/Escape/Enter 导航与激活；对话框 Escape 关闭、焦点初始落在关闭按钮；抽屉 Escape 关闭；路径编辑器 Enter 添加/保存、Escape 取消编辑。

## 组件清单

### 首批控件（`Runtime/Components/`）

| 组件 | 变体/状态 | 表面与圆角 | 容器开关 | 焦点与无障碍 |
| --- | --- | --- | --- | --- |
| `AetherCard` | 可选标题、染色 `Mist/Iris/Peach/Mint` | panel 圆角（24/10/0），密度内边距 16/24/32，容器 OFF 时透明 | ✅ 默认 OFF，局部覆盖 | 非交互容器不绘制焦点；标题 `SectionTitle` |
| `AetherButton` | `Primary/Secondary/Danger/Ghost/Soft/Icon`；hover/pressed/focus/disabled，按压缩放 0.98/松开回弹 | control 圆角，control 高度 36/40/44；主/危险 action 填充，ghost/icon 悬停雾蓝叠层，soft 主色柔染 | 忽略（自身表面） | 外置 L 高光；主/危险填充自适应，其余 primary；`Clicked`、可访问名称/说明 |
| `AetherBadge` | `Neutral/Success/Warning/Danger` | micro 圆角（8/3/0），高 24，状态柔色填充、caption 粗体 | 忽略 | 非交互；可访问名称 |
| `AetherAlert` | `Info/Success/Warning/Danger`；可选标题、多行正文、前置状态点 | control 圆角，最小高 48，内边距 12/16，状态柔色填充 | 忽略 | 非交互；名称由标题+正文组成 |
| `AetherSwitch` | 开启/关闭、hover、focus、disabled，`KnobProgress` 0..1 | 44×24 轨道、18×18 滑块，micro 圆角；开启轨道 primary 填充 | 忽略 | 内置 L 高光（开启填充自适应）；Space 切换；On/Off 描述 |
| `AetherCheckbox` | 未选/已选/半选，`CheckProgress`，可选标签 | 20×20 方块，micro 圆角，勾选主色填充 | 忽略 | 内置 L 高光（选中填充自适应）；Space 切换；Checked/Unchecked/Indeterminate |
| `AetherRadio` / `AetherRadioGroup` | 选中/未选，互斥组，支持 `AetherOrientation`（默认 Horizontal，竖向堆叠/`ApplyLayout`） | 20×20 圆形（none 档为方形），选中主色填充与 8px 圆点 | 忽略 | 内置 L 高光（选中自适应）；Space/点击选择；Selected/Not selected |
| `AetherFieldGroup` | 复选/单选/开关字段分组；`Orientation`（默认 Horizontal）、`Gap`、`AddField`/`RemoveField` | 无自身表面/边框/阴影，仅 flex 布局 | 忽略 | AccessibleName/Description 暴露方向；字段自身可访问性保留 |
| `AetherSlider` | `Min/Max/Step/Value/DisplayedValue`，拖动、方向键/Home/End、按压缩放 1.1 | 6px 轨道、14×18 primary 拇指，micro 圆角；表面透明 | 忽略 | 拇指内置 L 高光（primary 填充自适应）；值描述 |
| `AetherProgress` | 0..1 值，`SetValue(..., animate)`，slow 过渡，`ValueChanged` | 8px 轨道，micro 圆角，轨道 `trackInk` + primary 进度填充 | 忽略 | 非交互；描述为百分比 |
| `AetherTextField` | 占位/值/非法/只读/禁用，事件 `ValueChanged`/`Submitted` | 单行胶囊：default 高度/2（40 → 20），subtle 6，none 0；非法使用 `dangerSoft` 填充 | 忽略 | 内部 L 高光（非法 danger）；包装内置 `TextField`，保留原生输入/选区/IME；焦点在内部字段 |
| `AetherTextArea` | 多行，`Rows`（默认 3），其余同输入框 | 圆角矩形 control 桶（12/6/0），高度按行数计算 | 忽略 | 内部 L 高光；多行原生 `TextField` |
| `AetherSelect` | 选项增删/禁用、占位、选中值、开合、`SelectionChanged`/`OpenedChanged` | 闭合胶囊字段同单行输入框；下拉菜单为自身表面（control 圆角） | 忽略（菜单自身表面） | 内部 L 高光；键盘/指针选择；`MenuElement` 暴露同树浮层 |
| `AetherTabs` / `AetherTabItem` | 标签增删、选中、`SelectionChanged`，可选内容宿主，`AetherOrientation`（默认 Horizontal，竖向为标签纵列+内容右侧），方向键/Home/End | 标签栏 control 圆角（12/6/0），容器 OFF 时透明；选中页签始终有自身表面与主色下划线 | ✅ 仅标签栏默认 OFF，局部覆盖 | 页签 `focusable/tabIndex`，内置 L 高光；Selected 描述；根 `AccessibleDescription` 暴露 horizontal/vertical |
| `AetherList` / `AetherListItem` | 项增删、单项选中、`SelectionChanged`、禁用项、主/副文本 | 列表 panel 圆角（24/10/0），内边距 8；列表项 control 圆角，选中主色 14% 叠层 | ✅ 仅列表外壳默认 OFF，局部覆盖 | 列表项 `focusable/tabIndex`，内置 L 高光；选中/禁用状态说明 |

### 浮层组件（`Runtime/Components/Overlays/`）

| 组件 | 能力与状态 | 表面与动效 | 容器与接入 |
| --- | --- | --- | --- |
| `AetherDialog` | 全视口遮罩 + 居中面板；`Title`/`Message`/`SetContent`/`AddAction`；事件 `OpenedChanged`、`Opened`、`Closed`、`BackdropClicked`、`ActionClicked`、`EscapePressed`；`Show/Open/Hide/Close/SetOpen`、`SetOpenProgress`、`SetBackdrop(...)`（default/subtle/strong/none/transparent）、`SetBackdropOpacity`、`CloseOnBackdropClick`/`CloseOnEscape`、`HandleKeyDown(KeyCode)`、`HandleBackdropClick()` | 遮罩 opacity 随解析的 `DialogBackdropOpacity`；面板 PANEL 圆角、最大宽 520、密度内边距、Mist/Peach wash；进入 8px 位移、0.98 缩放，fast/slow 过渡；减少动效归零 | 浮层保持自身表面，独立于 `ContainerMode`；关闭按钮可聚焦外置 L 高光；可访问角色 `dialog`；默认点击遮罩与 Escape 关闭、初始焦点落在关闭按钮；`FocusInitial()` 在未挂接 Panel 时返回 false |
| `AetherDrawer` | 侧边抽屉，默认宽 380、`Side` Right/Left、标题/折行正文/页脚操作；事件 `OpenedChanged`、`Opened`、`Closed`、`EscapePressed`、`FooterActionClicked`；`Show/Open/Hide/Close/SetOpen`、`StartOpen/StartClose`、`SetOpenProgress`、`SetSide(...)`、`AddFooterAction`、`AddBodyContent`、`HandleKeyDown` | 面板 PANEL 圆角 + Mist/Peach wash；开合 slow 位移；减少动效直达终态且归零 | ✅ 根表面遵循 `ContainerMode`（默认 OFF，保留 header/body/footer 与关闭按钮）；可访问角色 `dialog`；关闭按钮可聚焦外置 L 高光；正文溢出裁剪由宿主承担 |
| `AetherToast` / `AetherToastRegion` | 单条轻提示（`Info/Success/Warning/Danger`、状态点、折行文本、手动关闭、定时进度 `TimerProgress`/`RemainingFraction`/`AdvanceTimer`/`ResetTimer`/`SetTimerProgress`、进出场 `Show`/`BeginDismiss`/`Dismiss`）；`AetherToastRegion` 提供 `Show/Enqueue/Dismiss/DismissAll/Tick/Advance`、最多 3 条可见与排队、`AutoSchedule` 调度器（基于真实经过时间 `AdvanceSchedulerClock` / `ResetSchedulerClock`） | 轻提示 PANEL 圆角 + wash；进出场 slow 过渡、8px 位移、0.98 缩放；减少动效归零；danger 角色 `alert`，其余 `status` | 浮层与 Region 保持自身表面，独立于 `ContainerMode`；Region 默认不绘制外壳；条目可访问名称/说明 |
| `AetherMenu` / `AetherMenuItem` | 浮层菜单：`AddItem`/`AddDisabledItem`、选中/高亮/悬停/禁用、`Select`/`Activate`/`MoveHighlight`/`HighlightFirst/Last`/`SetHighlightedIndex`/`SetHoveredIndex`、`Show/Open/Hide/Close/ToggleOpen/SetOpenProgress`、`HandleKeyDown`/`HandleClickOutside`、`SelectionChanged`/`ItemActivated`/`OpenedChanged`；行高 36、最小宽 192、内边距 6、最大高 320（按 `MaxVisibleRows` 窗口化显示） | 菜单 PANEL/control 圆角（12/6/0）、自身填充与 wash；条目选中 3×24 主色指示条、hover 主色、禁用 0.55 透明；fast 过渡 | 浮层保持自身表面，`ContainerIndependent = true`；菜单与条目 `focusable/tabIndex`，条目内置 L 高光；可访问角色 `menu`/`menuitem`；无子菜单/分组标题/分隔线 |

### 布局外壳（`Runtime/Components/Layout/`）

- `AetherLayoutShell` 为抽象基类，派生 `AetherTopbar`、`AetherBottombar`、`AetherSidebar`；子项为轻量 `AetherLayoutItem`（`Text`/`LabelElement`/`PreferredWidth`/`PreferredHeight`，可访问角色 `label`，非交互），也可通过 `AddContent(VisualElement)` 放入任意组件子树。
- 顶栏/底栏：横向换行居中行，间距 12px，最小高 56px，块/行内内边距 12/16px；可访问角色 `banner` / `contentinfo`。侧栏：纵向堆叠，间距 12px，内边距 16px，默认宽 264px，可访问角色 `complementary`；宿主通过 `SetAvailableWidth(float)`（阈值 720px）或 `SetNarrow(bool)` 切换窄屏，窄屏下全宽堆叠并释放固定宽度。
- 公共 API：`AddItem(label, width, height)`、`ItemAt`、`AddContent`、`RemoveItem`、`ClearItems`、`ClearChildren`、`SetGap`、`SetPadding`、`SetMinHeight`、`SetSidebarWidth`、`SetTint`/`SetTintPair`；`ContainerSurfaceVisible`、`EffectiveRadiusPx`、`EffectiveTransitionMs`。
- 表面：PANEL 圆角（24/10/0）、Mist/Peach wash、方向性柔色填充；✅ 根表面遵循 `ContainerMode`（默认 OFF：不绘制背景/洗色/外壳，子项、内边距、换行与状态保留）；不提供 `sticky/fixed` 定位，位置由宿主决定。

### 加载组件（`Runtime/Components/Loading/`）

| 组件 | 形态与状态 | 表面与动效 | 容器与无障碍 |
| --- | --- | --- | --- |
| `AetherSkeleton` | `AetherSkeletonKind` Text（192×12）/ Block（240×120）/ Circle（40×40，圆角半径 20）；`Width`/`Height`/`SetSize`、`ShimmerProgress` 0..1（100° 裁剪网格扫光）、`IsShimmerActive`/`IsBusy`/`HasMeshGenerator`、`BuildShimmerMesh(Rect)` | 柔色 `soft` 填充，圆角按圆角档位；shimmer 峰值 alpha 0.09；`ReducedMotion` 移除扫光保留静态占位；过渡 fast | 平面加载元素，不读取容器轴（局部 surface / transparency / radius 覆盖仍生效）；`pickingMode = Ignore`、非交互、角色 `status` |
| `AetherSpinner` | `AetherSpinnerVariant` Orbit / Prism / Fold / Echo；尺寸 16/24/32 自动匹配描边 2/3/4；`Angle`（度）与 `Progress`（0..1）宿主驱动；`BuildMesh(Rect)`、`HasMeshGenerator` | 2D 网格折线近似（无 CSS perspective / blur）；`InkColor`/`InkAlpha`、折叠圆角按 radius 档位；`ReducedMotion` 将角度/进度归 0 并保留静态轮廓 | 平面加载元素，不读取容器轴（局部覆盖生效、transparency 缩放墨色透明度）；非交互、角色 `progressbar` |

### 数据展示组件（`Runtime/Components/Data/`）

| 组件 | 关键 API 与状态 | 表面与容器 | 限制 |
| --- | --- | --- | --- |
| `AetherTable` | 列 `AddColumn(title, width, AetherTableAlign)` / `SetColumnWidth`、行 `AddRow`/`AddRowWithDisabled`/`AddRow(AetherTableRow)`/`ClearRows`；`SelectRow`/`SelectNext`/`SelectPrevious`/`SelectFirst`/`SelectLast`/`MoveSelection`/`HandleKey`；事件 `SelectionChanged`、`RowActivated`；`ScrollView` 承载、悬停/选中/斑马纹、空状态 `EmptyText`（默认「暂无数据」），表头 40px、行高 44px、默认列宽 160px | ✅ 根表面与表头/斑马行填充随 `ContainerMode`（默认 OFF，文字/悬停/选中反馈仍显示）；PANEL 圆角（表头顶部/末行底部）；内置 L 高光 | 单行单元格文本；未实现排序、分页、列宽拖拽、固定表头、单元格自定义控件；滚动由内置 `ScrollView` 承担 |
| `AetherCodeCard` | `Title`/`Language`/`Meta`/`Code`、`LineNumbers`、`Wrap`、`Copied`、`CopyAction`/`SetCopyAction`/`PerformCopy`/`ResetCopied`、`CopyLabel`/`CopiedLabel`；事件 `CopiedChanged`；行号/分隔线/奇偶条纹、头部标题、语言 Badge、复制按钮、`ScrollView` 横向或垂直滚动 | ✅ 根表面遵循 `ContainerMode`（默认 OFF 仍保留头部/徽章/复制按钮/代码）；PANEL 圆角；无边框/内阴影 | 纯文本显示（无语法高亮）；代码字号 14px、行高 20px；复制仅调用宿主回调并切换 `Copied` 状态，不直接写系统剪贴板；未打包等宽字体/CJK 字体资源 |
| `AetherChart` | `ChartType` Line / Area / Bar / Sparkline（`AetherChartTypes.Key/FromKey`）；`SetLabels`、`AddSeries`（最多 4 条、名称唯一非空）、`SetSeriesValues`、`SetSeriesHidden`/`ToggleSeries`；缺测（`NaN`/无穷）断线与跳过柱；`SetSelectedIndex`/`MoveSelection`/`HandleKey`；`SetDataExpanded`/`ToggleData`/`SetDataToggleProgress`；`DataTableHeader`/`DataTableRows`/`ReadoutValues`/`SummaryText`/`AccessibleValueText`；图例 `AetherChartLegendItem`（点击或 Space/Enter 显隐）；`BuildSeriesSegments`/`BuildBarSlots`/`BuildGridMesh`/`BuildSeriesMesh`/`BuildPlotMesh`；`AnimateRefresh`/`SetRefreshProgress`；事件 `SeriesVisibilityChanged`、`DataExpandedChanged` | ✅ 根表面遵循 `ContainerMode`（默认 OFF）；PANEL 圆角；图表绘制区 192px（Sparkline 64px）；网格/轴/图例/可展开数据表；内置 L 高光与键盘选点 | 绘图由 `generateVisualContent` 栅格网格绘制，无 SVG、无指针悬停 tooltip/十字参考线、无缩放/平移/触控缩放；轴标为 max/mid/min，不自动计算刻度间隔；最多 4 条系列，系列长度按标签数对齐/截断 |

### 内容表面组件（`Runtime/Components/Content/`）

| 组件 | 关键 API 与状态 | 表面与容器 | 限制 |
| --- | --- | --- | --- |
| `AetherEmptyState` | `Icon`（`AetherEmptyStateIcon` Prism/Inbox/Search/Alert/Check，48px 柔色圆盘 + 生成几何图标）、`Title`/`Description`、`Tone`（`AetherStatusTone`）与 `SetTone`/`SetToneImmediate`/`SetToneProgress`、`AddAction`/`RemoveAction`/`ClearActions`、`ToneChanged`、`BuildIconMesh` | ✅ 根表面遵循 `ContainerMode`（默认 OFF，图标/文案/操作保留）；PANEL 圆角；色调 fast 过渡，减少动效直达终态 | 图标为生成几何网格（无 SVG）；操作按钮为真实 `AetherButton` |
| `AetherStat` | `Label`/`Value`/`Trend`/`TrendTone`/`Meta`/`Footer`、`SetTrendTone`/`SetTrendToneImmediate`/`SetTrendProgress`、`TrendToneChanged` | ✅ 根表面遵循 `ContainerMode`；PANEL 圆角；趋势胶囊用状态柔色填充；无边框/内阴影 | 纯 C# UI Toolkit 元素；趋势色调过渡 fast / 减少动效直达终态 |
| `AetherSummary` | `Title`/`Note`/`Status`/`StatusTone`、`Mode`（`AetherSummaryMode` Grid/Rows）、`AddItem(key, value[, meta], tone)`/`ItemAt`/`ClearItems`、`SetStatus`/`SetStatusImmediate`/`SetStatusProgress`、`StatusToneChanged`/`ItemsChanged`、`AetherSummaryItem` | ✅ 根表面遵循 `ContainerMode`（OFF 时条目平填充保留）；PANEL 圆角，条目 control 圆角；状态胶囊 fast 过渡 | 条目值/元信息为文本标签，不内嵌子控件或图表；定义 `AetherContentLimitations` 记录 UI Toolkit 能力差异（由测试校验） |
| `AetherDetailHeader` | `Eyebrow`/`Title`/`Description`、`SetMeta`/`AddMeta`/`ClearMeta`、`AddAction`/`RemoveAction`/`ClearActions`、`SetCoverImage(Texture2D)`（cover-fit，淡入 `CoverProgress`/`SetCoverProgress`）、`SetLayoutWidth(float)`（< 436px 切换堆叠布局，封面 160→112px）、`BuildCoverPlaceholderMesh`、`CoverLoadedChanged` | ✅ 根表面遵循 `ContainerMode`（默认 OFF），封面始终保留自身 Mist 填充与 wash；PANEL 圆角；封面占位为生成折面几何（无 SVG）；过渡 fast / 减少动效直达终态 | 封面图由宿主提供 `Texture2D`；无 SVG 渲染器；标题/描述折行由 UI Toolkit 文本排版决定 |
| `AetherContentPanel` | `Title`/`Body`/`Align`（`AetherContentAlign` Left/Center/Right）、`AddAction(label, variant)`/`AddAction(AetherButton)`/`RemoveAction`/`ClearActions`、`TitleElement`/`BodyElement`/`ActionsRow` | ✅ 根表面遵循 `ContainerMode`（默认 OFF，标题/正文/操作保留）；PANEL 圆角、密度内边距；无边框/内阴影 | 对齐同步作用于标题/正文/操作行；操作按钮为真实 `AetherButton` |

### 路径列表编辑器（`Runtime/Components/Path/`）

- `AetherPathListEditor`：通用路径/集合列表编辑器，默认文案「路径」「添加」「编辑」「移除」「保存」「取消」「还没有路径」「请输入路径。」，可通过属性覆盖。
- API：`SetItems`、`Add(value)`/`SubmitAdd()`、`StartEdit(index)`/`CommitEdit()`/`CancelEdit()`、`BeginRemove(index)`/`RemoveItem(index)`/`Remove(index)`、`ShowError(message)`/`ClearError()`、`ItemsChanged`/`StatusChanged`、`ItemCount`/`ItemAt`/`CountText`、`Disabled`、`Input`/`EditBuffer`/`EditInvalid`，以及宿主驱动进度 `SetEnterProgress`/`SetEditProgress`/`SetRemoveProgress`/`SetErrorProgress`/`FinishTransitions`。
- 行为：添加输入与行内编辑包装原生 `AetherTextField`（Enter 添加/保存，Escape 取消），每行编辑/移除按钮，空状态与错误提示，内置调度器过渡（进入/编辑/移除/错误进度，减少动效直达终态并归零）；可访问名称/说明与状态播报。
- 表面：✅ 根表面遵循 `ContainerMode`（默认 OFF，头部/输入/行/空状态保留）；PANEL 圆角，行 control 圆角、序号与计数 micro 圆角；行仅使用平面填充，不叠加背景模糊；无实线边框与内阴影。

### 媒体组件（`Runtime/Components/Media/`）

| 组件 / 类型 | 关键 API 与状态 | 表面、容器与生命周期 | 限制 |
| --- | --- | --- | --- |
| `AetherVideoPlayer` | UI Toolkit 视频播放器：`Prepare`/`Play`/`Pause`/`Toggle`/`Stop`/`Retry`、`Seek`/`SeekBy`/`CommitSeekPreview`、`SetVolume`/`SetMuted`/`ToggleMute`、`SetPlaybackRate`/`ToggleRateMenu`/`OpenRateMenu`/`CloseRateMenu`、`SetLoop`/`ToggleLoop`、`SetFullscreen`/`ToggleFullscreen`/`RequestFullscreen`/`ExitFullscreen`、`SetSource`/`SetVideoClip`/`ClearSource`、`SetLive(bool)`/`SetLive(string)`/`SetLiveMode`/`ClearLiveOverride`、`SetTitle`/`SetPoster`/`SetRenderResolution`/`SetBackend`/`SetShowStageFocusRing`、`HandleKeyDown`/`Sync`/`BuildPlaceholderMesh`/`Dispose`；事件 `PlaybackChanged`、`TimeChanged`、`ErrorOccurred`、`LiveStateChanged`、`Prepared`、`LoopPointReached`、`SeekCompleted`、`VolumeChanged`、`MutedChanged`、`RateChanged`、`LoopChanged`、`FullscreenChanged`、`SourceChanged` | 默认后端 `AetherUnityVideoBackend` 通过反射绑定内置 `UnityEngine.Video.VideoPlayer`（启用 `com.unity.modules.video` 时可用；缺失时明确报错而不伪造播放）；可注入任意 `IAetherVideoBackend`（含测试/宿主时钟用的 `AetherSimulatedVideoBackend`）。组件持有 RenderTexture（默认 1280×720，`SetRenderResolution` 可调）经 UI Toolkit `Image` 显示；`Dispose` 停止后端、解除事件、释放并销毁 RenderTexture 与隐藏的 VideoPlayer 宿主对象。根表面遵循 `ContainerMode`（默认 OFF）、PANEL 圆角、密度内边距与主题/色卡/局部覆盖；玻璃控制栏与 LIVE 徽标在无背景模糊时显式标记回退，减少透明度/高对比/无宿主模糊时回退实色 | 不捆绑 HLS/DASH/DRM 或任何播放库；`SetVideoClip(object)` 以 `object` 接收 `UnityEngine.Video.VideoClip` 以保持无 Video 模块时可编译，赋值在模块可用时进行；UnityEngine.Video 无 DVR 可寻址窗口 / 直播边缘 / 落后量测量，直播模式为无 DVR 呈现；未实现字幕/多音轨/多来源回退（见 `AetherVideoLimitations`） |
| 控制栏与直播 UI | 舞台中央 `AetherVideoCenterButton`（64px 圆形，播放三角/重播弧为生成几何，外置 L 焦点高光、Space/Enter 激活）；顶部玻璃标题与 LIVE 徽标（`LiveBadgeElement` / `LiveBadgeLabel` / `LiveStatusLabel`）；三层可点击/拖动进度条（轨道、缓冲层、主色进度、拇指、`ElapsedLabel`/`TotalLabel`）+ 时间标签；静音与音量滑块；倍速菜单（默认 `0.5/0.75/1/1.25/1.5/2×`，`NormalizeRates` 过滤非法/重复并保证含 1×）；循环、全屏（`Screen.fullScreen` 或宿主 `FullscreenHandler` 回调）；等待层（`AetherSpinner` + 文案）与错误层（`AetherAlert` + 重试按钮） | `LiveMode`（`AetherVideoLiveMode`：`Auto`/`True`/`False`，键 `auto`/`true`/`false`，`AetherVideoLiveModes.FromKey` 兼容 on/live/dvr/1 与 off/vod/0）；`Auto` 依据后端 `IsLive` 或 `AetherVideoLiveDetector` 检测 URL 流媒体协议（rtmp/rtmps/rtsp/srt/udp/mms/webrtc 等）与流式扩展名（`.m3u8`/`.flv`/`.ts`/`.mpd`/`.rtmp`/`.rtsp`/`.ism` 等，忽略查询与片段）；直播时显示玻璃 LIVE 徽标、总时长位置显示直播标签（默认 `LIVE`，可改写 `LiveLabel`）与无回看状态（默认「直播中 · 无回看」，可改写 `LiveStatusText`），禁用进度条与倍速菜单/倍速调整（保留播放/暂停、音量、静音、全屏、循环），`HasDvrWindow` 恒为 `false`；VOD 保留完整进度/时长/倍速 | 直播判定为 URL 启发式或后端标志，不解析 HLS/DASH 清单；直播无 DVR 窗口/直播边缘/落后量；UI Toolkit 无法自行进入原生全屏，全屏由 `Screen.fullScreen` 或宿主回调处理；高对比关闭控制栏洗色，减少动效归零过渡与按压缩放；公开修改忽略来自回调的重入并在 `Dispose` 后 no-op |
| `AetherVideoTypes`（辅助） | `AetherVideoFormat`：`FormatTime`（mm:ss / h:mm:ss，非法 `--:--`）、`FormatRate`（`1×`/`0.5×`）、`FormatVolume`（百分比）、`NormalizeRates`；`AetherVideoLiveDetector.IsLiveUrl`/`LiveUrlReason`（`live-url-scheme` / `live-url-extension` / 空）；`AetherVideoMessages` 默认中文文案（来源缺失、模块不可用、播放失败、重试、倍速提示等）；`AetherVideoLimitations` 记录能力与限制说明并由测试校验 | — | — |

### 动态动效辅助（`Runtime/Components/Motion/`）

- `AetherMotion`：纯 opt-in 的 UI Toolkit 动态进出场辅助，对应 Web `.ae-enter-*` / `.ae-exit-*` 与 `Aether.motion.enter/exit/remove`。不改变任何既有组件或浮层的动画；只有宿主显式调用时才运行，且只动画传入的元素本身（opacity/translate/scale 或 height/overflow），从不遍历或改写子元素。
- 变体 `AetherMotionVariant`：`Fade`（透明度）、`Rise`（透明度 + 垂直位移，Enter 默认）、`Scale`（透明度 + 缩放）、`Collapse`（高度 + `overflow: hidden`）；字符串键 `fade`/`rise`/`scale`/`collapse`（`VariantKey` / `VariantFromKey`）。`Enter` 默认 `Rise`，`Exit` / `Remove` 默认 `Fade`。
- API：静态 `Enter(VisualElement, variant, options)`、`Exit(...)`、`Remove(...)` 返回 `AetherMotionHandle`；`AetherMotionHandle` 提供 `Target`、`Kind`、`Variant`、`DurationMs`、`DelayMs`、`IsReducedMotion`、`WasImmediate`、`WasNoOp`、`IsRunning`、`IsCompleted`、`IsCancelled`、`IsDone`、`Progress`、`ElapsedMs`、`Completion`（`Task`）与 `Cancel()`、`CompleteImmediately()`、`Advance(float deltaMs)`、`Then(Action<AetherMotionHandle>)`、`Finished` 事件；静态查询 `IsAnimating`、`ActiveCount`、`DurationMs`、`ResolveEasing`、`Ease`、`Rise`、`Scale`、`StaggerDelay`、`IsReducedMotion`。
- 选项 `AetherMotionOptions`：`DurationMs`、`Easing`、`DelayMs`、`StaggerIndex`、`StaggerStepMs`、`Rise`、`Scale`、`Theme`、`ReducedMotion` 及 `WithDuration/WithEasing/WithDelay/WithStagger/WithRise/WithScale/WithTheme/WithReducedMotion`；`EffectiveDelayMs = DelayMs + StaggerIndex * StaggerStepMs`。默认曲线与时长取自 `tokens.motion.dynamic`（Enter 220ms + `EnterEase`、Exit/Remove 140ms + `ExitEase`、rise 8px、scale 0.96、默认错峰步长 24ms）。
- 行为：`Enter` 完成后恢复宿主既有内联样式以保证后续交互/过渡；`Exit` 保留终态等待宿主移除或再次 `Enter`；`Remove` 恢复样式并将元素从层级移除。重复调用会取消前一个运行中的句柄（标记 cancelled）并从当前插值继续/反转。元素未挂接 Panel、`visible = false`、`display: none` 或减少动效（`AetherTheme.ReducedMotion` / `options.ReducedMotion` / 时长为 0）时立即完成且不创建动画。`Collapse` 从内联像素高度或已挂接的解析高度取值，未知时立即 no-op（Enter）；元素在运行中隐藏或分离会立即收束到对应终态。默认由 UI Toolkit 调度器约每 16ms 驱动，宿主/测试可用 `handle.Advance(deltaMs)` 驱动。
- 与 Web 的差异：UI Toolkit 无 Web Animations API 或合成器 CSS keyframes，无 CSS class 应用与层叠；减少动效由 `AetherTheme.ReducedMotion`（而非 `prefers-reduced-motion`）提供；对已分离元素执行 Exit 仍应用终态内联样式以便宿主确定性清理；状态通知、焦点移动与既有组件动画不等待也不使用 `AetherMotion`。

### 页面/视图切换编排与跨页保留（`Runtime/Components/Motion/AetherViewTransition.cs`）

- **定位**：`AetherViewTransition` 是纯 opt-in 的**编排原语**，与 Web 端页面/视图切换编排语义对齐（`Mount` → controller、`Go`、`Cancel`、`Destroy`、`Current`、`IsTransitioning`、可等待 handle/`Completion`）。**路由表、URL/历史、页面状态、登录/权限与数据加载仍由项目负责**；库只负责“退出旧视图（等待完成）→ 调用 `render` 创建新视图 → 进入新视图”、latest-wins 取消、错误/节点清理、焦点/滚动与 keep-alive 实例保留。它不接管任何既有组件动画，不添加额外容器表面/阴影，也不绘制包装层。
- **容器约定**：`Mount(container, options)` 只管理 `container` 的直接视图子元素（每次只挂载 `render` 返回的视图根节点）。常驻布局外壳（`AetherTopbar` / `AetherBottombar` / `AetherSidebar`）放在 `container` 之外，位置、尺寸、样式与内部状态完全不受过渡影响；`container` 应作为专门的视图宿主，宿主自有常驻子元素不要放进 `container`。每次 `Go` 只对视图根节点自身调用 `AetherMotion.Exit` / `Enter`，从不遍历或改写视图子元素与外壳。
- **生命周期与 latest wins**：`Go(key, render)` 按顺序执行：取消前一个活动过渡（旧 handle 标记 `IsCancelled`、`CancelReason = Replaced`，陈旧 render 的 `CancellationToken` 取消且结果永不挂载）→ 收集旧视图里带 keep-alive 标记的子元素 → 退出旧视图并等待完成 → 移除旧节点并调用 `render(ctx)` → 挂载新视图 → 进入新视图 → 完成。`render` 支持同步 `VisualElement` 返回、`Func<VisualElement>` 或 `async` 返回 `Task<VisualElement>`，抛错/返回 `null`/任务取消时安全清理：容器为空、`Current = null`、handle 为 `IsFaulted`（或 `IsCancelled`）、`TransitionFailed` 事件携带原异常，不留下半透明或错误状态节点。同步 render 中再次 `Go` 或 `Cancel` 也会丢弃本次 render 的陈旧结果。
- **取消语义**：`Cancel()` 在退出阶段恢复旧视图并保留为当前视图；在 render 等待阶段取消 token 并保持容器为空；在进入阶段停止进入动画并把新视图恢复到自然终态后保留为当前视图。`CompleteImmediately()` 跳过可跳过的退出/进入动画（同步 render 时一次即可完成整个过渡；异步 render 等待完成后再跳过进入）。`Destroy()` 取消活动过渡、移除当前视图、清空 keep-alive 缓存、恢复容器被临时修改的 `focusable`/`tabIndex` 并清空全部事件订阅，之后 `Go` 抛 `ObjectDisposedException`，其余方法安全 no-op。
- **动效与降级**：默认 Exit `Fade` 140ms + `ExitEase`、Enter `Rise` 220ms + `EnterEase`，均取自 `tokens.motion.dynamic`（经 `AetherMotion`）；选项可覆盖变体（`Fade`/`Rise`/`Scale`/`Collapse`）、时长、缓动、延迟、Rise 与 Scale。`AetherTheme.ReducedMotion` 或 `options.WithReducedMotion()` 时所有动画立即完成（`WasReducedMotion = true`），视图 DOM 状态、焦点与滚动复位仍然正确同步执行。默认由 UI Toolkit 调度器约每 16ms 驱动；`controller.Advance(deltaMs)` / `handle.Advance(deltaMs)` 可驱动当前退出/进入动画（以及可选的 keep-alive 重播动画）以便宿主时钟或确定性测试；未挂接 Panel 且未启用测试模拟时按 `AetherMotion` 规则立即完成。
- **可访问性与体验**：controller 暴露与既有组件一致的 `AccessibleRole`（默认 `"region"`）、`AccessibleName`、`AccessibleDescription`（过渡中为 `Transitioning to <key>`，完成后为 `View <key>`，失败/取消/空闲按当前视图更新）与 `IsBusy`（等价 `IsTransitioning`），宿主按既有读屏接入方式转发（Unity 2022.3 UI Toolkit 无完整运行时读屏节点 API）。可选焦点转移默认 `FocusMode = FirstFocusable`：按 UI Toolkit 树顺序寻找新视图中第一个可聚焦（`focusable`、`enabledSelf`、可见、`display != None`、`tabIndex >= 0`）元素并调用 `Focus()`；找不到且 `FocusFallbackToContainer = true` 时临时把 `container.focusable = true`、`tabIndex = -1` 作为程序化焦点目标（`Destroy` 恢复原值）；可用 `WithFocus(FocusMode.None)` 关闭，或用 `WithFocusResolver(view => element)` 自定义；不改变其他元素的焦点顺序。默认 `ResetScrollToTop = true` 会把新视图子树中第一个 `ScrollView`（含根节点）的 `scrollOffset` 归零，可用 `WithResetScroll(false)` 关闭。`LastFocusTarget` / `LastScrollViewReset` 记录最近一次选择的目标，`FocusMoved` 事件通知宿主。
- **keep-alive（跨页面/路由保留组件）**：`AetherElement` 提供 `KeepAlive`（默认 `false`）与 `KeepAliveKey`（为空时回退 `element.name`），以及 `WithKeepAlive(...)` / `SetKeepAlive(...)`。`AetherViewTransition` 默认启用识别（`WithKeepAlive(false)` 可关闭）：旧视图退出前按 key 收集带标记的子元素并存入缓存，保留同一 `VisualElement` 实例、内部状态、输入值、事件订阅与子树；旧视图其余元素照常退出销毁。`render` 的上下文暴露 `KeepAliveKeys`、`HasKeepAlive(key)`、`TryGetKeepAlive(key, out VisualElement)`，宿主可跳过创建；新视图出现同 key 的 `AetherElement` 标记或 `AetherKeepAliveSlot(key)` 占位时，用缓存实例在原位置替换插槽（空 `AetherKeepAliveSlot` 仅作为占位解析目标，不进入缓存，也不会替换之后新建的同 key 真实组件）；宿主也可直接把 `TryGetKeepAlive` 返回的实例加入新视图（控制器识别并消费缓存，不重复插入）。新视图不含该 key 时实例保持脱离层级的缓存状态，之后出现同 key 插槽再恢复。恢复前会还原收集时的过渡相关内联样式快照（`opacity`、`translate`、`scale`、`rotate`、`height`、`overflow`、`display`、`visibility`、`visible`），清理退出/缓存期间残留，不写入或冻结 `width`、`position` 或固定尺寸，组件自身固有内联尺寸（如按钮高度）与 Yoga/flex 响应式布局照常生效；切出缓存时若焦点位于该实例内会记录焦点元素并在恢复时（`RestoreKeepAliveFocus` 默认 `true`）恢复，同时先把焦点临时移到容器避免丢失。
- **keep-alive 动画策略**：默认 `ReplayKeepAliveAnimation = false`——保留实例不单独重播进入/退出动画（保持状态与视觉连续，不调用 `AetherMotion` 作用于该实例；外层视图根节点自身的进入/退出动画仍按常规作用于整个视图树）；设为 `true` 时恢复后会对保留实例额外运行一次 `AetherMotion.Enter`（使用当前 Enter 选项），`Advance(deltaMs)` 与 `CompleteImmediately()` 同样驱动/完成这些重播动画。可取消/错误/快速切换时缓存与层级保持一致：退出阶段取消会把已收集实例按原位置放回旧视图；render 等待阶段取消/失败保留缓存；失败/恢复成功后缓存按 key 精确消费；`Destroy()` 与 `ClearKeepAlive()` 释放全部缓存引用，`ReleaseKeepAlive(key)` 显式释放单个 key。未匹配的缓存实例仅在 `ReleaseKeepAlive` / `ClearKeepAlive` / `Destroy` / 后续同 key 恢复时移除。

#### 接入步骤（直接复制）

1. 在页面根布局中创建视图宿主容器，并把常驻外壳放在容器外：

```csharp
using Aether.UI;
using UnityEngine.UIElements;

public sealed class Shell : VisualElement
{
    public readonly VisualElement ViewHost = new VisualElement();
    public readonly AetherViewTransitionController Transitions;
    private readonly AetherTheme _theme;

    public Shell(AetherTheme theme)
    {
        _theme = theme;
        style.flexDirection = FlexDirection.Column;

        var topbar = new AetherTopbar(theme);
        topbar.AddItem("Aether");
        var bottombar = new AetherBottombar(theme);
        bottombar.AddItem("常驻底栏");
        var sidebar = new AetherSidebar(theme);
        sidebar.AddItem("导航"); // 仅示意：常驻外壳在视图容器外，不受过渡影响

        ViewHost.name = "view-host";
        ViewHost.style.flexGrow = 1f;

        Add(topbar);
        Add(ViewHost);
        Add(sidebar);
        Add(bottombar);

        var options = new AetherViewTransitionOptions()
            .WithEnterVariant(AetherMotionVariant.Rise)
            .WithExitVariant(AetherMotionVariant.Fade)
            .WithTheme(theme)                           // 包含 ReducedMotion；也可 WithReducedMotion(true)
            .WithFocus(AetherViewTransitionFocusMode.FirstFocusable, fallbackToContainer: true)
            .WithResetScroll(true)
            .WithKeepAlive(true);                       // 默认识别 KeepAlive 标记

        Transitions = AetherViewTransition.Mount(ViewHost, options);
    }

    public AetherViewTransitionHandle Show(string route, AetherViewRender render)
    {
        return Transitions.Go(route, render);
    }

    public void Dispose()
    {
        Transitions.Destroy();
    }
}
```

2. 项目自己的路由/菜单调用 `Go`（路由与状态仍由项目维护，库不内置路由表）：

```csharp
// menu 或 router：route 名称由项目决定，render 返回该路由对应的视图根节点
private void Navigate(string route)
{
    if (route == _currentRoute) return;
    _currentRoute = route;
    _shell.Show(route, ctx =>
    {
        VisualElement panel = new VisualElement();
        panel.style.flexGrow = 1f;

        // 点击“搜索”等视图：命中 keep-alive 时用插槽占位，控制器恢复同一实例
        if (ctx.HasKeepAlive("search-editor"))
        {
            panel.Add(new AetherKeepAliveSlot("search-editor"));
        }
        else
        {
            var editor = new AetherTextField("搜索", _theme)
            {
                KeepAlive = true,
                KeepAliveKey = "search-editor",
            };
            panel.Add(editor);
        }

        switch (route)
        {
            case "home":
                panel.Add(new AetherCard("首页", _theme));
                break;
            case "settings":
                var button = new AetherButton("保存", AetherButtonVariant.Primary, _theme);
                button.Clicked += _ => SaveSettings();
                panel.Add(button);
                break;
            default:
                panel.Add(new AetherEmptyState(_theme, "页面不存在", "请从导航重新选择页面"));
                break;
        }
        return panel;
    });
}
```

3. 异步 render / loading（返回 `Task<VisualElement>`；陈旧结果不会挂载）：

```csharp
private async Task<VisualElement> RenderProfileAsync(AetherViewRenderContext ctx)
{
    var page = new VisualElement();
    var loading = new AetherSpinner(_theme);
    page.Add(loading);

    ProfileData data = await profileService.LoadAsync(ctx.CancellationToken);
    ctx.CancellationToken.ThrowIfCancellationRequested(); // 被新 Go/Cancel 取代时提前退出

    page.Remove(loading);
    page.Add(new AetherDetailHeader(_theme)
    {
        Title = data.Name,
    });
    return page;
}

// 调用（可随时发起新的 Go，latest wins 会自动取消旧 render）
AetherViewTransitionHandle handle = _shell.Transitions.Go("profile", RenderProfileAsync);
```

4. 快速连续切换、取消与等待：

```csharp
AetherViewTransitionHandle first = _shell.Show("search", BuildSearchView);
AetherViewTransitionHandle second = _shell.Show("search-results", BuildResultsView);
// 第一次 Go 的 handle 已被取消，其异步 render（如有）token 已取消且结果不会挂载
if (first.IsCancelled) { /* 清理本路由自己的非组件资源 */ }

// 可取消 / 立即完成 / 等待
AetherViewTransitionHandle handle = _shell.Show("details", BuildDetailsView);
// handle.Cancel();                 // 见上方取消语义
// handle.CompleteImmediately();    // 跳过动画（同步 render 直接完成）
// await handle.Completion;         // Task<bool>：true 完成，false 取消/被替换/失败/销毁
```

5. 错误处理（render 抛错或返回 `null` 后容器为空且 handle `IsFaulted`）：

```csharp
_shell.Transitions.TransitionFailed += e =>
{
    Debug.LogException(e.Error);
    // 过渡已清理完毕，可安全渲染错误页（注意避免在 handler 内递归触发同样的错误）
    _shell.Transitions.Go("error", _ => new AetherEmptyState(_theme, "加载失败", "请稍后重试"));
};

_shell.Show("details", ctx =>
{
    if (!TryResolveDetailsRoute(out var id)) throw new System.InvalidOperationException("not-found");
    return BuildDetails(id);
});
```

6. 焦点/滚动、减少动效与销毁清理：

```csharp
var options = new AetherViewTransitionOptions()
    .WithTheme(AetherTheme.Light().WithReducedMotion(systemReducedMotion))
    .WithFocus(AetherViewTransitionFocusMode.Custom)       // 或 WithFocus(FocusMode.None) 关闭
    .WithResetScroll(false);                               // 关闭自动回到顶部
options.FocusResolver = view => view.Q<VisualElement>("page-title");

var controller = AetherViewTransition.Mount(viewHost, options);
// 控制器暴露给宿主的无障碍/状态字段：AccessibleRole、AccessibleName、AccessibleDescription、IsBusy
// FocusMoved += element => ...; LastFocusTarget / LastScrollViewReset 可用于诊断或宿主焦点环

// 页面/场景销毁时：
controller.Destroy(); // 取消活动过渡、移除当前视图、清理 keep-alive 缓存并清空事件订阅
```

7. keep-alive 释放与重播动画策略：

```csharp
// 默认不单独重播保留实例的进入动画；需要时显式开启
var options = new AetherViewTransitionOptions()
    .WithKeepAlive(true)
    .WithReplayKeepAliveAnimation(true)   // 恢复后对每个保留实例运行 AetherMotion.Enter
    .WithRestoreKeepAliveFocus(true);     // 默认 true

// 状态保留（同 key 实例引用、输入值、计数与事件订阅均不重建）
// 无匹配插槽时实例留在缓存中，后续同 key 视图出现时恢复：
bool has = controller.HasKeepAlive("search-editor");
if (controller.TryGetKeepAlive("search-editor", out VisualElement cached)) { /* 宿主可直接复用 */ }
controller.ReleaseKeepAlive("search-editor"); // 显式释放单个 key
controller.ClearKeepAlive();                  // 释放全部缓存（不清除当前视图）
```

8. 确定性测试与 `Advance`：

```csharp
// 宿主可用 Advance 驱动当前退出/进入阶段；每阶段完成后才进入下一阶段。
var handle = controller.Go("home", () => view1);
controller.Advance(50f);   // 退出/进入当前阶段的进度
handle.Advance(50f);       // 等价地通过 handle 驱动本过渡
bool done = controller.Advance(1000f);
handle.CompleteImmediately(); // 跳过剩余动画（异步 render 等待完成后可再次调用跳过进入）

// 本包 Editor 测试（AetherUI.Tests.Editor 经 InternalsVisibleTo）在未挂接 Panel 的容器上
// 通过 options 内部 ManualClock = true、SimulateAttached = true 获得完全由 Advance 驱动的确定性时序。
```

#### API 与选项表

**入口与 controller（`AetherViewTransition` / `AetherViewTransitionController`）**

| 成员 | 说明 |
| --- | --- |
| `AetherViewTransition.Mount(VisualElement container, AetherViewTransitionOptions options = null)` | 创建 controller；`container` 为 null 抛 `ArgumentNullException`；只管理其直接视图子元素 |
| `AetherViewTransition.CreateKeepAliveSlot(string key)` | 创建 `AetherKeepAliveSlot` 占位节点（无表面/阴影，`pickingMode = Ignore`） |
| `AetherViewTransition.KeepAliveKeyOf(VisualElement element)` | 解析元素的 keep-alive key（`AetherKeepAliveSlot.KeepAliveKey`；`AetherElement.KeepAliveKey`，为空回退 `name`） |
| `controller.Go(string key, AetherViewRender render)` / `Go(string key, AetherAsyncViewRender render)` / `Go(string key, Func<VisualElement> render)` | 发起切换；返回 `AetherViewTransitionHandle`；新 Go 立即取消旧过渡/旧 render（latest wins） |
| `controller.Cancel()` | 取消活动过渡；无活动返回 `false`；按阶段恢复旧视图/保持空/保留新视图终态 |
| `controller.CompleteImmediately()` | 跳过退出/进入动画；同步 render 一次完成；异步 render 待完成后可再调用；返回是否已结束 |
| `controller.Advance(float deltaMs)` | 推进当前退出/进入及 keep-alive 重播动画；返回活动过渡是否已结束（无活动返回 `true`） |
| `controller.Destroy()` | 取消活动过渡、移除当前视图、清空缓存、恢复容器焦点属性、清空事件；之后 `Go` 抛 `ObjectDisposedException` |
| `controller.Current` / `CurrentKey` | 当前稳定视图节点/键；退出中仍是旧视图，render 等待中为 null，挂载后为新视图 |
| `controller.IsTransitioning` / `IsBusy` / `Phase` / `ActiveHandle` / `LastHandle` / `Completion` | 状态与最近任务句柄；`Completion` 为 `Task<bool>` |
| `controller.AccessibleRole`（默认 `"region"`）/ `AccessibleName` / `AccessibleDescription` / `IsBusy` | 既有无障碍字段约定；过渡描述随阶段更新，由宿主转发读屏节点 |
| `controller.LastFocusTarget` / `LastScrollViewReset` | 最近一次焦点目标与滚动复位目标（无则为 null） |
| `controller.KeepAliveCount` / `KeepAliveKeys` / `HasKeepAlive` / `TryGetKeepAlive` / `ReleaseKeepAlive` / `ClearKeepAlive` | keep-alive 缓存查询与显式释放 |

**事件（`AetherViewTransitionEventArgs`：`Controller`、`Handle`、`Key`、`PreviousKey`、`View`、`PreviousView`、`Phase`、`Error`、`CancelReason`）**

| 事件 | 触发时机 |
| --- | --- |
| `TransitionStarted` | 新 `Go` 已被接受、旧过渡/缓存收集完成，开始退出或 render 前 |
| `ViewExited` | 旧视图退出完成并已从容器移除；`PreviousView` 为旧视图，接下来调用 `render` |
| `ViewMounted` | `render` 结果已挂载为当前视图、keep-alive 插槽已恢复、焦点/滚动已应用，进入开始前 |
| `TransitionCompleted` | 新视图进入完成，handle `IsCompleted` |
| `TransitionCancelled` | 取消、被新 Go 替换或 Destroy；`CancelReason` 为 `Cancelled` / `Replaced` / `Destroyed` |
| `TransitionFailed` | render 抛错、返回 null 或异步任务失败；`Error` 为原始异常，容器已清理 |
| `CurrentChanged(VisualElement)` | `Current` 变化：挂载新视图、旧视图移除变为 null、Destroy 清空 |
| `FocusMoved(VisualElement)` | 控制器选择并尝试聚焦新目标（新视图可聚焦元素/自定义/容器/keep-alive 恢复）时 |

**选项（`AetherViewTransitionOptions`，均可链式 `With...`）**

| 选项 | 默认 | 覆盖方法 / 说明 |
| --- | --- | --- |
| `EnterVariant` / `ExitVariant` | `Rise` / `Fade` | `WithEnterVariant/WithExitVariant`（枚举或 `"fade"/"rise"/"scale"/"collapse"`，非法键回退当前值） |
| `EnterDurationMs` / `ExitDurationMs` | null（取 `tokens.motion.dynamic` 220/140ms） | `WithEnterDuration/WithExitDuration`（`EffectiveEnterDurationMs/EffectiveExitDurationMs` 为解析值，减少动效为 0） |
| `EnterEasing` / `ExitEasing` | null（取 `EnterEase`/`ExitEase`） | `WithEnterEasing/WithExitEasing` |
| `EnterDelayMs` / `ExitDelayMs` | 0 | `WithEnterDelay/WithExitDelay` |
| `Rise` / `Scale` | null（取 `motion.dynamic` 8px / 0.96） | `WithRise/WithScale` |
| `Theme` / `ReducedMotion` | null / false | `WithTheme/WithReducedMotion`；任一声明减少动效即同步完成；`IsReducedMotion` 可查 |
| `FocusMode` / `FocusFallbackToContainer` / `FocusResolver` | `FirstFocusable` / true / null | `WithFocus(...)` / `WithFocusResolver(...)`；`None` 关闭自动焦点，`Container` 聚焦容器，`Custom` 用 resolver |
| `ResetScrollToTop` | true | `WithResetScroll(bool)`：新视图首个 `ScrollView`（含根）`scrollOffset = zero` |
| `KeepAliveEnabled` | true | `WithKeepAlive(bool)`：关闭后不收集/不替换标记组件 |
| `ReplayKeepAliveAnimation` | false | `WithReplayKeepAliveAnimation(bool)`：恢复后对保留实例单独重播 `AetherMotion.Enter` |
| `RestoreKeepAliveFocus` | true | `WithRestoreKeepAliveFocus(bool)`：恢复保留实例内先前聚焦元素 |
| `AccessibleRole` | `"region"` | `WithAccessibleRole(string)`（空值回退 `"region"`） |

**Handle（`AetherViewTransitionHandle`）**

`Key`、`PreviousKey`、`View`、`Phase`（`Idle/Exiting/Rendering/Entering/Completed/Cancelled/Failed/Destroyed`）、`CancelReason`、`Error`、`WasReducedMotion`、`IsRunning`、`IsCompleted`、`IsCancelled`、`IsFaulted`、`IsDone`、`Completion`（`Task<bool>`）、`Cancel()`、`CompleteImmediately()`、`Advance(float deltaMs)`、`Then(Action<AetherViewTransitionHandle>)`、`Finished` 事件。

**Render 上下文（`AetherViewRenderContext`）**

`Key`、`PreviousKey`、`Container`、`Controller`、`CancellationToken`、`IsCancelled`、`KeepAliveKeys`、`HasKeepAlive(key)`、`TryGetKeepAlive(key, out VisualElement)`、`ThrowIfCancelled()`。`CancellationToken` 在过渡被新 Go 替换、`Cancel()` 或 `Destroy()` 时取消；陈旧 render 结果永不挂载。

#### 限制说明

- **不包含路由与状态**：库不解析 URL/历史、不保存路由状态、不自动选择页面；项目负责把路由/菜单映射为 `Go` 调用与 `render` 实现。库也不自动接管 `AetherTabs`、`AetherDialog`、`AetherDrawer`、`AetherToast`、`AetherVideoPlayer` 等任何既有组件动画。
- **仅管理视图容器**：只对 `container` 直接视图子元素做退出/移除与挂载；常驻外壳必须放在 `container` 外，`container` 内不要混入宿主常驻节点，否则控制器不会管理/清理它们。只动画视图根节点自身，不遍历子元素，不绘制包装层、额外背景、边框或阴影。
- **UI Toolkit 与 Web 的差异**：无 Web View Transitions API / 快照层 / 合成器驱动；帧由 UI Toolkit 调度器约每 16ms 或 `Advance(deltaMs)` 驱动。未挂接 Panel 的元素按 `AetherMotion` 规则立即完成，因此脱离 Panel 时请用 `Advance` 或测试用的 `ManualClock`/`SimulateAttached`（本包 Editor 测试经 `InternalsVisibleTo` 设置内部选项）。异步 render 的 continuation 会在捕获的 `SynchronizationContext` 上恢复（Unity 主线程）；若宿主在非主线程完成任务请确保返回主线程后操作 UI。减少动效来自 `AetherTheme.ReducedMotion` / `options.ReducedMotion`，不读取系统 `prefers-reduced-motion`。
- **焦点与无障碍**：控制器提供 `AccessibleRole`/`AccessibleName`/`AccessibleDescription`/`IsBusy` 字段，Unity 2022.3 UI Toolkit 不提供完整运行时读屏节点，宿主仍需按现有约定转发。焦点选择基于可聚焦元素/自定义/容器，不接管完整焦点陷阱；容器作为回退焦点目标时会临时设置 `focusable = true`、`tabIndex = -1`，`Destroy()` 恢复原值；控制器不会改动其他元素的 `tabIndex` 或焦点顺序。未挂接 Panel 时 `Focus()` 无法实际生效，可读取 `LastFocusTarget`/`FocusMoved` 验证目标选择。
- **keep-alive 边界**：只收集视图根节点**子元素**中的标记组件（视图根自身不收集）；同一视图内重复 key 时先遇到的生效，新的活动实例会替换同 key 旧缓存。缓存保留实例与其子树，但不序列化数据；恢复时还原收集时的过渡相关内联样式快照且不写入 `width`/`position`，组件自身固有尺寸与布局/响应式规则由 Yoga/style 解析驱动。默认不单独重播保留实例动画（父视图根节点的过渡动画仍会影响其显示）；开启 `ReplayKeepAliveAnimation` 才会对保留实例运行 `AetherMotion.Enter`。无匹配插槽的实例会一直留在缓存直到同 key 复用、`ReleaseKeepAlive`、`ClearKeepAlive` 或 `Destroy`；`Destroy()` 会移除当前视图并清空缓存，宿主需自行保存需要保留的引用。

## 排列方向（Orientation）

统一语义与 Web `data-ae-orientation="horizontal" | "vertical"` 一致：`AetherOrientation.Horizontal` 为默认，保持既有横向行为；`AetherOrientation.Vertical` 启用竖向排列。扩展方法 `orientation.Key()` 返回 `"horizontal"`/`"vertical"`，`AetherOrientations.FromKey("vertical")` 解析字符串（未知值回退横向）。除显式参数外，`AetherTabs` 与 `AetherRadioGroup` 均提供 `SetOrientation(...)` / `SetOrientationKey(...)` 在运行时切换。

```csharp
// 竖向 Tabs：标签栏纵列在左，内容面板在右；方向键上下、Home/End；窄宽折行/裁剪不溢出
var tabs = new AetherTabs(theme, AetherOrientation.Vertical);
tabs.AddTab("今日", new Label("今日内容"));
tabs.AddTab("本周", new Label("本周内容"));
tabs.Orientation = AetherOrientation.Vertical; // 或 tabs.SetOrientationKey("vertical")

// 竖向单选组：ApplyLayout 设置宿主容器 flex 方向与组间距（默认 8px = tokens.spacing[1]）
var group = new AetherRadioGroup();
var host = new VisualElement();
group.Add(new AetherRadio(theme, "5 分钟", true));
group.Add(new AetherRadio(theme, "10 分钟"));
group.Orientation = AetherOrientation.Vertical;
group.ApplyLayout(host);

// 字段分组：checkbox / radio / switch 横向换行或竖向左对齐堆叠
var fields = new AetherFieldGroup();
fields.AddField(new AetherCheckbox(theme, "记住选择", true));
fields.AddField(new AetherRadio(theme, "仅一次"));
fields.AddField(new AetherSwitch(theme));
fields.Orientation = AetherOrientation.Vertical; // 或 fields.SetOrientation(...)
fields.Gap = 8;                                    // 默认 tokens.spacing[1]
```

- 支持范围：`AetherTabs` / `AetherTabItem`（竖向标签纵列、内容右侧布局、选中态/主色下划线/焦点 L 高光/过渡、方向键上下与 Home/End、窄容器 `flexWrap = Wrap` + 内容 `minWidth = 0`/`flexShrink = 1` + 页签裁剪）、`AetherRadioGroup`（`Orientation`/`Gap`/`ApplyLayout(container)`，竖向 `Column`/`NoWrap`/`FlexStart` 与项目底部间距，横向 `Row`/`Wrap`）、`AetherFieldGroup`（checkbox/radio/switch 字段分组，竖向 `Column`/`NoWrap`/`FlexStart`，横向 `Row`/`Wrap`，项目间距与 `Align.FlexStart`，`AccessibleName`/`AccessibleDescription` 暴露方向）。Unity 端原本没有 checkbox/switch 分组控件，因此新增 `AetherFieldGroup` 承载字段堆叠；单选互斥仍由 `AetherRadioGroup` 负责。
- 键盘与可访问性：竖向 `AetherTabs` 仅处理上/下方向键（横向仅左/右），Home/End 通用，`Space`/`Return`/`KeypadEnter` 保持选择；`AetherTabs.AccessibleDescription` 为 `horizontal`/`vertical`，页签仍标记 `Selected`/空；`AetherFieldGroup` 提供同名可访问字段。
- 窄宽度：竖向 Tabs 根容器 `flexWrap = Wrap`，页签 `overflow = Hidden`、标签 `maxWidth = 100%` 且可收缩；内容容器 `flexGrow = 1`、`flexShrink = 1`、`minWidth = 0`，避免横向溢出；字段组/单选组由父容器按可用宽度约束。
- 无边框、无内阴影、不引入额外容器表面：沿用 `ContainerMode`（标签栏默认 OFF、选中页签自身表面保留）、surface/transparency/radius/color、焦点 L 高光与 `ReducedMotion`（减少动效时过渡时长 0、布局/键盘/可访问语义不变）。

## 用法示例

```csharp
using Aether.UI;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class SettingsPanel : VisualElement
{
    public SettingsPanel()
    {
        var theme = AetherTheme.Light()
            .WithPalette(AetherPaletteName.Ice)
            .WithDensity(AetherDensity.Comfortable)
            .WithBackdropBlurAvailable(false); // 宿主无背景采样时保持实色回退

        style.flexDirection = FlexDirection.Column;
        style.paddingTop = 24;
        style.paddingBottom = 24;
        style.paddingLeft = 24;
        style.paddingRight = 24;

        var topbar = new AetherTopbar(theme);
        topbar.AddItem("Aether");
        topbar.AddItem("设置");
        Add(topbar);

        var card = new AetherCard("今日专注", theme);
        card.SetContainerModeOverride(AetherContainerMode.On);

        card.Add(new AetherBadge("已完成", AetherBadgeTone.Success, theme));

        var start = new AetherButton("开始专注", AetherButtonVariant.Primary, theme);
        start.Clicked += button => Debug.Log("Start clicked");
        card.Add(start);

        var goal = new AetherTextField("请输入 5 到 90 的整数", theme);
        goal.ValueChanged += value =>
        {
            int minutes;
            goal.Invalid = !int.TryParse(value, out minutes) || minutes < 5 || minutes > 90;
        };
        card.Add(goal);

        var notifications = new AetherSwitch(theme);
        notifications.CheckedChanged += on => Debug.Log("Notifications: " + on);
        card.Add(notifications);

        var tabs = new AetherTabs(theme);
        tabs.AddTab("今日", new Label("今日内容"));
        tabs.AddTab("本周");
        card.Add(tabs);

        // 竖向标签栏：标签列在左、内容在右；键盘上下切换，Home/End 首尾。
        var verticalTabs = new AetherTabs(theme, AetherOrientation.Vertical);
        verticalTabs.AddTab("概览", new Label("概览内容"));
        verticalTabs.AddTab("记录", new Label("记录内容"));
        verticalTabs.SelectionChanged += index => Debug.Log("Vertical tab " + index);
        card.Add(verticalTabs);

        // 选择控件竖向排列：单选组与字段分组（checkbox/radio/switch）。
        var radioGroup = new AetherRadioGroup { Orientation = AetherOrientation.Vertical };
        var radioHost = new VisualElement();
        radioGroup.ApplyLayout(radioHost);
        radioGroup.Add(new AetherRadio(theme, "五分钟", true));
        radioGroup.Add(new AetherRadio(theme, "十分钟"));
        card.Add(radioHost);

        var fieldGroup = new AetherFieldGroup(AetherOrientation.Vertical);
        fieldGroup.AddField(new AetherCheckbox(theme, "记住选择", true));
        fieldGroup.AddField(new AetherSwitch(theme));
        card.Add(fieldGroup);

        var list = new AetherList(theme);
        list.AddItem("第一项", "补充说明");
        list.AddItem("禁用项", null, true);
        list.SelectionChanged += (index, item) => Debug.Log("Selected " + index + ": " + item.Text);
        card.Add(list);

        Add(card);

        var table = new AetherTable(theme);
        table.AddColumn("任务", 200, AetherTableAlign.Left);
        table.AddColumn("时长", 120, AetherTableAlign.Right);
        table.AddRow("晨间冥想", "20 分钟");
        Add(table);

        var dialog = new AetherDialog("确认操作", "确定要开始吗？", theme);
        dialog.AddAction("取消", AetherButtonVariant.Ghost);
        dialog.AddAction("确认", AetherButtonVariant.Primary);
        dialog.OpenedChanged += open => Debug.Log("Dialog open: " + open);
        Add(dialog);

        // 局部覆盖与恢复跟随：
        // start.SetSurfaceModeOverride(AetherSurfaceMode.Mica);
        // start.SetColorOverride(AetherColorRole.Primary, "#20577f");
        // start.ClearLocalOverrides();
        // card.SetTheme(theme.WithMode(AetherThemeMode.Dark));

        // 媒体组件：默认反射绑定 UnityEngine.Video（宿主需启用 com.unity.modules.video）
        var player = new AetherVideoPlayer(theme);
        player.SetTitle("产品演示");
        player.SetSource("https://example.com/demo.mp4"); // 流媒体 URL 自动进入直播 UI
        player.SetLiveMode(AetherVideoLiveMode.Auto);
        player.ErrorOccurred += message => Debug.Log("Video error: " + message);
        Add(player);

        // 动态动效辅助（纯 opt-in，只动画目标元素本身）
        var bannerCard = new AetherCard("新内容", theme);
        Add(bannerCard);
        AetherMotion.Enter(bannerCard, AetherMotionVariant.Rise);
        // AetherMotion.Exit(bannerCard, AetherMotionVariant.Fade).Then(_ => bannerCard.RemoveFromHierarchy());
    }
}
```

挂到 `UIDocument` 的方式：`uiDocument.rootVisualElement.Add(new SettingsPanel());`。所有组件均可在 C# 中直接构造与组合，不要求 UXML/USS 资产。

使用 UI Toolkit 组件的 Unity 工程需启用内置 UIElements 模块（`com.unity.modules.uielements`，Unity 2022.3 工程通常默认启用）；`AetherVideoPlayer` 的实际播放需要宿主启用内置 Video 模块（`com.unity.modules.video`），未启用时组件仍可编译与构造，但 `Prepare`/`Play` 返回 `false` 并通过 `ErrorOccurred` 报告「未启用 UnityEngine.Video 模块，无法播放视频。」，宿主也可通过 `SetBackend(IAetherVideoBackend)` 注入自定义后端。本包不捆绑任何播放库，也不解析 HLS/DASH/DRM，`package.json` 仍保持 `dependencies: {}`；验证脚本的临时工程在 `Packages/manifest.json` 中显式启用内置 UIElements 模块（未启用 Video 模块，用于同时验证缺失模块时的明确错误与降级路径）。

## 主题、色卡与局部覆盖

- `AetherTheme` 各轴独立：`Mode`（light/dark）、`PaletteName`（default/ice/blush/twilight/midnight）、`Density`（compact/comfortable/spacious）、`RadiusMode`（default/subtle/none）、`SurfaceMode`（solid/mica/frosted/ultra）、`TransparencyLevel`（mica/frosted/ultra/reduced）、`ContainerMode`（off/on，默认 off）、`ReducedTransparency`、`HighContrast`、`ReducedMotion`、`BackdropBlurAvailable`。
- 组件通过 `SetTheme` 刷新自身与内部子组件（列表项/标签/输入包装、浮层条目、布局子项、内容组件操作按钮、路径行控件）；可直接在构造时传入 `theme`。
- 局部覆盖：`element.SetSurfaceModeOverride(...)`、`SetTransparencyOverride(...)`、`SetRadiusModeOverride(...)`、`SetContainerModeOverride(...)`、`SetColorOverride(role, hex/Color)`、`SetOverrides(AetherOverrides)`；传 `null` 或 `ClearLocalOverrides()` 恢复跟随主题/覆盖。
- 表面解析：`element.ResolvedSurface`（核心 `AetherSurfaceResolution`）与 `element.SurfaceApplication`（含回退标记）；容器开关范围见「视觉基础与约定」。

## 验证链路

### 本地 Unity Editor

Unity Editor 6000.7.1f1 本地批处理通过 11 个套件共 9869 项检查。本地环境为 Linux ARM64，通过 Box64 运行 x86-64 编辑器、`ApiUpdater.MovedFromExtractor` 和 `Unity.ILPP.Runner`，通过 FEX 运行 `bee_backend`（单线程）和 `Unity.ILPP.Trigger`，并用 ARM64 .NET 10.0.11 运行编辑器自带的 Roslyn 编译器。新增的 4 项检查覆盖单选项换组、取消切换时恢复多个保留节点的顺序，以及销毁回调重入。

在独立测试项目中，将包的 `package.json`、`Runtime/`、`Tests/` 放在 `Packages/com.askaeth.aether-ui/` 下，将仓库中的 `foundations/tokens.json` 复制到 `Assets/AetherUITestData/tokens.json`。项目清单需包含 `com.unity.modules.uielements`。使用 `-batchmode -nographics -projectPath <项目目录> -executeMethod Aether.UI.Tests.AetherAllTestRunner.Run -quit -logFile <日志路径>` 运行，并核对编辑器退出码与各套件的检查数。本次批处理还使用了 `-disableManagedDebugger -job-worker-count 2 -noaudio --burst-disable-compilation`，未验证图形显示、音频输出或 Burst 编译。

Unity 6.7 及以上版本在关闭域重载时，会在播放模式切换时重置动效状态和视频类型缓存，设计令牌表保持共享。视频后端查找可选模块时只枚举 Unity 当前加载的程序集。旧版 Unity 保留原有的程序集查找方式。

### 测试套件与远端验证

`tools/verify-unity.sh` 将包、测试与 `foundations/tokens.json` 暂存到本地临时目录并同步到 `ml` 的 `D:\tmp\aether-unity-<id>`（不写入 `C:\Users` 家目录），用 Tuanjie 2022.3 批处理编译并执行 Editor 测试，结束后始终清理远端临时目录。脚本默认 `AETHER_UNITY_METHOD` 为 `Aether.UI.Tests.AetherAllTestRunner.Run`，无需修改脚本即可一次跑完全部套件。

默认入口 `Aether.UI.Tests.AetherAllTestRunner.Run` 依次运行 11 个套件，每个套件输出一行 `PASSED (N checks)`：

| 顺序 | 套件入口 | 覆盖内容 | 本地 Unity 6000.7.1f1 |
| --- | --- | --- | --- |
| 1 | `Aether.UI.Tests.AetherCoreTestRunner.Run` | tokens / 主题 / 色卡 / 表面 / 圆角 / 动效 | `PASSED (4422 checks)` |
| 2 | `Aether.UI.Tests.AetherComponentsTestRunner.Run` | UI Toolkit 基础、首批 14 个组件、焦点网格、降级与覆盖、排列方向（竖向 Tabs / 单选组 / 字段组） | `PASSED (1063 checks)` |
| 3 | `Aether.UI.Tests.AetherOverlaysTestRunner.Run` | Dialog / Drawer / Toast / ToastRegion / Menu | `PASSED (714 checks)` |
| 4 | `Aether.UI.Tests.AetherLayoutTestRunner.Run` | Topbar / Bottombar / Sidebar / 布局子项与响应式 | `PASSED (184 checks)` |
| 5 | `Aether.UI.Tests.AetherLoadingTestRunner.Run` | Skeleton / Spinner | `PASSED (187 checks)` |
| 6 | `Aether.UI.Tests.AetherDataTestRunner.Run` | Table / CodeCard / Chart | `PASSED (569 checks)` |
| 7 | `Aether.UI.Tests.AetherContentTestRunner.Run` | EmptyState / Stat / Summary / DetailHeader / ContentPanel / 能力说明 | `PASSED (580 checks)` |
| 8 | `Aether.UI.Tests.AetherPathTestRunner.Run` | PathListEditor | `PASSED (352 checks)` |
| 9 | `Aether.UI.Tests.AetherMediaTestRunner.Run` | VideoPlayer / 控制栏 / 直播 UI / 后端接缝与限制说明 | `PASSED (830 checks)` |
| 10 | `Aether.UI.Tests.AetherMotionTestRunner.Run` | Motion 辅助（Enter/Exit/Remove、取消/反转、减少动效、子元素隔离） | `PASSED (269 checks)` |
| 11 | `Aether.UI.Tests.AetherViewTransitionTestRunner.Run` | ViewTransition 编排（退出→render→进入、latest wins、取消/错误/减少动效、焦点/滚动、仅动画视图自身、keep-alive 保留与清理） | `PASSED (699 checks)` |

远端脚本可用 `AETHER_UNITY_METHOD` 单独指定入口。

```bash
# 默认：全部 11 个套件
platforms/unity/tools/verify-unity.sh

# 只跑某一套件或组合入口
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherOverlaysTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherOverlaysAllTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherDataAllTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherMediaTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherMediaAllTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherMotionTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherViewTransitionTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherMotionAllTestRunner.Run platforms/unity/tools/verify-unity.sh

# 只跑首批组件或核心
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherComponentsTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherCoreTestRunner.Run platforms/unity/tools/verify-unity.sh

# 保留本地日志排查
AETHER_UNITY_KEEP_LOG=.tmp/unity-verify.log platforms/unity/tools/verify-unity.sh
```

此前的源码验证记录来自 `ml` 主机 Tuanjie `2022.3.62t20_cb1d03ff0a43`（`D:\TuanjieEditor\Tuanjie.exe`）批处理编译并运行 `Aether.UI.Tests.AetherAllTestRunner.Run`，日志依次输出 11 行 `PASSED (N checks)`：Core 4422、Components 1061、Overlays 714、Layout 184、Loading 187、Data 569、Content 580、Path 352、Media 830、Motion 269、ViewTransition 697，共 9865 checks；运行结束后远端 `D:\tmp\aether-unity-<id>` 已清理。

### 测试覆盖要点

- `AetherCoreTestRunner` 与 `AetherComponentsTestRunner`：沿用核心与首批组件覆盖（token 逐项对照、表面矩阵与无障碍回退、焦点 L 形网格几何与填充对比自适应、`ContainerMode` 与局部覆盖优先级、首批 14 个组件交互与无障碍）；新增排列方向覆盖（`AetherOrientation` 键值/解析、竖向 Tabs 布局样式/内容右侧/上下方向键与 Home-End/横向键忽略/焦点高光/减少动效/无容器表面、`AetherRadioGroup` 方向与 `ApplyLayout` 及项目间距、`AetherFieldGroup` 复选/单选/开关堆叠/移除/无边框/可访问描述）。
- `AetherOverlaysTestRunner`：Dialog（遮罩档位/不透明度覆盖、面板/圆角/密度、标题/正文/内容/操作/事件、开合过渡与减少动效、焦点初始/关闭按钮 L 高光、Escape/遮罩关闭与禁用、高对比/减少透明度/无背景模糊回退、`ContainerMode` 独立）、Drawer（默认宽 380、左右侧切换与位移、header/body/footer/操作/事件、`ContainerMode` 默认 OFF/局部覆盖/主题传播、高对比/减少透明度/模糊回退、禁用与 Escape）、Toast 与 ToastRegion（四档色调、计时进度、手动关闭、3 条可见与排队、`AutoSchedule` 真实时间调度与边界、主题传播、容器独立、无障碍角色与禁用）、Menu（条目/禁用项、选中/高亮/悬停、键盘导航与循环、窗口化滚动、开合过渡、外部点击/Escape、`ContainerIndependent`、局部覆盖与主题传播、无障碍）。
- `AetherLayoutTestRunner`：Topbar/Bottombar/Sidebar 尺寸/间距/换行/可访问角色、子项与自定义内容、侧栏 264px 与 720px 断点堆叠、`ContainerMode` 默认 OFF/开关/局部覆盖/主题传播/色调对、模糊回退/高对比/减少透明度/减少动效、圆角档位、禁用与主题传播。
- `AetherLoadingTestRunner`：Skeleton（三种形态默认尺寸与圆角、覆盖尺寸、shimmer 进度/网格、减少动效/高对比/减少透明度/模糊回退、容器轴独立、无障碍/忽略拾取、主题与局部覆盖）、Spinner（四种变体、尺寸与描边匹配、角度/进度/网格、减少动效静态轮廓、局部覆盖、容器轴独立、无障碍角色、主题传播）。
- `AetherDataTestRunner`：Table（列/行增删、对齐、表头/行高/圆角、悬停/选中/禁用、`ScrollView`、空状态、键盘导航与激活、事件、`ContainerMode` 与回退/禁用/主题）、CodeCard（标题/语言/元信息/行号/分隔线/条纹/换行与横向滚动、复制状态与回调、行高/字号、`ContainerMode`/主题/禁用/减少动效）、Chart（四种类型、标签与 4 条系列校验、缺测断线/跳柱、网格/轴/图例/摘要/数据表展开、键盘选点与显隐系列、刷新进度、空状态、`ContainerMode`/主题/圆角/禁用/减少动效/无障碍）。
- `AetherContentTestRunner`：能力说明常量、EmptyState（图标/色调/操作/网格/过渡/回退/容器/主题/禁用）、Stat（趋势色调/文案/回退/主题/禁用）、Summary（Grid/Rows 条目/状态/颜色/回退/主题/禁用）、DetailHeader（封面占位/图片/淡入/元信息/操作/436px 堆叠布局/高对比/减少透明度/模糊回退/容器/主题/禁用）、ContentPanel（标题/正文/三档对齐/操作/内边距/容器/主题/禁用）。
- `AetherPathTestRunner`：默认文案与初始状态、添加/校验/错误提示、行内编辑与保存/取消、移除与离场行、内置/宿主驱动过渡进度、空状态、禁用、`ContainerMode`/局部覆盖/主题传播/模糊与无障碍回退、可访问名称与说明、主题/减少动效/禁用。
- `AetherMediaTestRunner`：类型与格式（`AetherVideoLiveModes` 键与回退、时间/倍速/音量格式化、倍速列表归一化、直播 URL 协议/扩展名检测）、`AetherVideoLimitations` 常量、播放器默认态与默认文案、标题/海报/占位几何与可见性、主题/色卡/圆角/密度/容器开关/焦点高光/模糊/减少透明度/高对比/减少动效、播放流程（Prepare/Play/Pause/Stop/Toggle、等待与错误层、播放状态与事件）、进度条点击/拖动/预览/提交与键盘 seek、音量/静音/倍速/循环、倍速菜单与全屏（`Screen.fullScreen` / `FullscreenHandler`）、来源与 `VideoClip` 切换、RenderTexture 尺寸与生命周期、错误与重试、重入与 `Dispose`（事件解绑、释放 RenderTexture、销毁隐藏宿主）、直播 UI（auto/true/false、`SetLive`、LIVE 徽标/标签/状态、禁用 seek/倍速/倍速菜单、无 DVR、VOD 恢复）、`IAetherVideoBackend`/模拟/Unity 反射后端可用性与无 Video 模块降级。
- `AetherMotionTestRunner`：默认时长/曲线/位移/缩放/错峰常量与覆盖、未挂接/隐藏元素立即完成、Fade/Rise/Scale/Collapse 的 Enter/Exit/Remove 数值推进与终态、延迟/错峰/自定义时长/缓动、重复调用取消与从当前值反转、取消/立即完成/回调/`Finished`/`Completion`、减少动效（主题或选项）立即完成、仅动画目标元素且不触碰子元素、与既有组件共存（组件内置动画不被改变）。
- `AetherViewTransitionTestRunner`：默认选项/token 时长与覆盖、Mount/Go 生命周期与事件顺序（退出→render→进入）、快速连续切换 latest wins（退出/异步 render/进入阶段与三段链式切换）及陈旧 render 丢弃、取消/`CompleteImmediately`/`Destroy` 各阶段语义、同步/异步/null render 错误清理、减少动效（选项/主题/脱离 Panel）、仅动画视图根节点且常驻外壳与子元素不受影响/不绘制容器表面、焦点（FirstFocusable/None/Container/Custom/回退与恢复）、ScrollView 回顶与禁用、与既有组件/动画共存、keep-alive（`KeepAlive`/`KeepAliveKey`/名称回退/`AetherKeepAliveSlot`（空槽不入缓存且不替换真实组件）/上下文查询/实例引用与输入状态保留/不同 key 隔离/无匹配缓存恢复/直接复用/取消与快速切换/错误/释放与 Destroy 清理/残留样式清理与不冻结宽高位置/焦点/重播动画策略/减少动效/禁用开关）。

## 已知限制（UI Toolkit）

- **无背景模糊**：UI Toolkit 2022.3 不支持 `backdrop-filter`/背景采样；半透明表面只绘制解析后的半透明填充（模糊半径 0），并显式标记 `BackdropBlurFallbackActive` 与 `FallbackReason`；宿主关闭背景模糊、减少透明度或高对比时回退为实色。
- **无 CSS 阴影/滤镜**：不绘制 CSS `box-shadow` 柔影层与内阴影（从不绘制内阴影与实线边框）；层级以填充、半透明和 `AetherSurfaceWashElement` 的渐变洗色/左上高光近似。
- **无 UXML/USS 资源**：全部样式以内联 `style` 在 C# 中设置；未提供预制 UXML/USS 或 `Runtime/Resources` 资源。
- **无内置 SVG / 字体资源**：空状态图标与详情头封面占位为生成几何网格（非 SVG）；不打包等宽、代码或 CJK 字体，代码卡片使用项目/主题字体 14px；CSS `line-height`、`letter-spacing`、`clamp()` 与省略号由字号/内边距/换行近似。
- **输入控件**：`AetherTextField` / `AetherTextArea` 包装 Unity 内置 `TextField` 以保留原生输入、光标、选区和输入法；占位符为叠加 `Label`（`pickingMode Ignore`），内部字段样式透明化；极旧版本 Unity 的内部输入子元素 USS 类若变化，内层透明样式可能需宿主补充。`AetherPathListEditor` 的添加/编辑输入同样包装 `AetherTextField`。
- **选择器与浮层**：`AetherSelect` 的下拉菜单、`AetherDialog`、`AetherMenu` 与 `AetherToast` 都是同一 `VisualElement` 树中的元素/绝对定位子元素（UI Toolkit 运行时无原生弹层窗口）；宿主需保证父级 `overflow` 可见与合适层级。`AetherSelect` 菜单不内置滚动/虚拟化；`AetherDialog` 不接管系统级焦点陷阱，焦点初始与 Escape 由组件方法/宿主事件接入；`AetherToastRegion` 默认通过 UI Toolkit 调度器按真实经过时间驱动超时，也可由宿主以 `Tick`/`Advance` 驱动。
- **标签页**：仅提供标签栏与可选内容宿主，不内嵌固定页脚/懒加载/滚动容器；选择状态即时切换（无选中进度动画），选中下划线为静态 18×3 主色短条。
- **布局外壳**：`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 不提供 `sticky/fixed` 定位；侧栏窄屏堆叠由宿主调用 `SetAvailableWidth`/`SetNarrow` 驱动（阈值 720px），不实现安全区适配。`AetherLayoutItem` 为轻量非交互标签，交互内容需通过 `AddContent` 加入。
- **表格**：单元格为单行文本，不支持换行、自定义单元格控件、排序、分页、列宽拖拽或固定表头；内部使用 `ScrollView` 承担滚动；键盘选中与 `RowActivated` 已提供，不提供行内编辑。
- **代码卡片**：纯文本显示，无语法高亮（未实现 Web 的 js/html/css 词法着色）；复制按钮通过 `CopyAction` 回调交给宿主写入剪贴板，卡片只切换 `Copied` 状态；不提供文本选择/光标或独立滚动条交互（使用 `ScrollView`）。
- **图表**：由 `generateVisualContent` 栅格网格绘制（无 SVG）；无指针悬停/键盘查值 tooltip 或十字参考线，无缩放/平移/触控缩放，不自动计算刻度间隔；最多 4 条系列，轴标为 max/mid/min 与三条网格；数据表为 UI Toolkit 文本标签展开。
- **内容组件**：`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel` 为真实 UI Toolkit 元素树（不是即时绘制），但图标/封面占位为生成几何、不内嵌 SVG；封面图由宿主提供 `Texture2D` 并按 cover-fit 显示；颜色/封面淡入等状态过渡遵循减少动效；`AetherDetailHeader` 在可用宽 < 436px 时切换堆叠布局、封面 160→112px。`AetherContentLimitations` 以代码常量记录上述能力差异并由测试校验。
- **加载组件**：`AetherSkeleton` 的 shimmer 为裁剪网格带（非 CSS 渐变/模糊），`AetherSpinner` 为 2D 网格折线近似（无 CSS perspective/3D 变换与模糊）；两者均不内置计时器，`ShimmerProgress`/`Angle`/`Progress` 由宿主写入（`ReducedMotion` 回退静态轮廓）。
- **路径列表编辑器**：支持增改删、行内编辑、错误提示、禁用、宿主驱动进度与内置调度器过渡，默认中文文案可通过属性覆盖；行仅使用平面填充，不叠加背景模糊；允许重复条目，未提供持久化或拖拽排序。
- **焦点与高对比**：焦点 L 高光由网格绘制，覆盖层不参与命中与布局；高对比切换为 3px `text` 色实线轮廓（仍不绘制整圈普通状态焦点环）。滑块焦点高光绘制在拇指内。
- **无障碍**：Unity 2022.3 UI Toolkit 未提供完整的运行时读屏节点 API，本包提供 `focusable`/`tabIndex`/文本、`AccessibleName`/`AccessibleDescription`/`AccessibleRole` 字段与键盘处理，宿主需按平台接入读屏/可访问性节点；高对比、减少动效、减少透明度由宿主读取系统偏好后通过 `AetherTheme.With...` 传入（批处理测试中显式设置）。
- **动效**：过渡使用 `IStyle.transitionDuration/transitionProperty` 与 UI Toolkit 调度器；减少动效时过渡时长为 0、按压缩放为 1、进入位移为 0；元素未挂接到 Panel 时动画直接到达终态（测试确定性）。`AetherTabs` 无选中进度/下划线缩放动画，`AetherAlert` 无动画；通用动态进出场由纯 opt-in 的 `AetherMotion` 提供（各浮层/加载/内容/路径组件仍使用各自内置过渡与宿主驱动进度，不依赖 `AetherMotion`）。`AetherMotion` 与 Web 的差异：UI Toolkit 无 Web Animations API 或合成器 CSS keyframes，也无 CSS class 应用与样式层叠，帧由 UI Toolkit 调度器约每 16ms 驱动（或 `handle.Advance(deltaMs)` 由宿主驱动）；减少动效来自 `AetherTheme.ReducedMotion` / `options.ReducedMotion`（不读取 `prefers-reduced-motion`）；`Collapse` 需要内联像素高度或已挂接的解析高度，未知时立即 no-op；对已分离元素执行 Exit 仍应用终态内联样式以便宿主清理；仅动画传入元素自身，不遍历或改写子元素。
- **页面/视图切换与 keep-alive**：`AetherViewTransition` 只提供编排原语，不含路由表/URL/历史/页面状态；只管理 `container` 直接视图子元素，常驻外壳须放在容器外；不绘制包装层/额外表面/阴影。只动画视图根节点自身（外层视图动画仍会影响其子树显示），不自动接管既有组件动画。无 Web View Transitions API/快照层；帧由 UI Toolkit 调度器约每 16ms 或 `Advance(deltaMs)` 驱动；异步 render continuation 在捕获的 `SynchronizationContext` 上恢复，脱离 Panel 时需通过测试用内部 `ManualClock`/`SimulateAttached` 才能确定性驱动动画；减少动效来自主题/选项而非系统 `prefers-reduced-motion`。焦点转移基于可聚焦元素/自定义/容器回退，不接管焦点陷阱，容器回退会临时改 `focusable`/`tabIndex = -1` 并在 `Destroy` 恢复；Unity 2022.3 无完整运行时读屏节点，`AccessibleRole`/`AccessibleName`/`AccessibleDescription`/`IsBusy` 由宿主转发。`KeepAlive` 仅收集视图根节点的子元素与 `AetherElement` 组件（不收集视图根自身，也不收集 `AetherKeepAliveSlot` 空占位）；同 key 重复时后者替换旧缓存；缓存实例保留引用/状态/事件与子树，恢复时还原收集时的过渡相关内联样式快照但不写入 `width`/`position`、不冻结布局尺寸；默认不单独重播保留实例动画（父视图根过渡仍生效），`ReplayKeepAliveAnimation` 才单独运行 `AetherMotion.Enter`；未匹配实例留在缓存直到同 key 复用或 `ReleaseKeepAlive`/`ClearKeepAlive`/`Destroy`。
- **媒体播放**：`AetherVideoPlayer` 的默认 `AetherUnityVideoBackend` 通过反射绑定内置 `UnityEngine.Video.VideoPlayer`（宿主需启用 `com.unity.modules.video`）；未启用模块时组件可构造但无法播放，`Prepare`/`Play` 返回 `false` 并给出明确错误，不模拟播放。不捆绑 HLS/DASH/DRM 或任何播放库，直播判定仅基于 URL 协议/流式扩展名或后端标志；`UnityEngine.Video` 不暴露 DVR 可寻址窗口、直播边缘或落后量测量，因此直播 UI 为无 DVR 呈现（禁用进度与倍速，保留播放/暂停/音量/静音/全屏/循环）；不支持字幕/多音轨/多来源回退；全屏依赖 `Screen.fullScreen` 或宿主 `FullscreenHandler` 回调（UI Toolkit 无法自行进入原生全屏）；`SetVideoClip(object)` 以 `object` 接收以保持无模块时可编译；`Dispose` 后公开修改 no-op，来自回调的重入调用被忽略并清理事件与 RenderTexture。UI Toolkit 无背景模糊，舞台/控制栏/LIVE 徽标的半透明填充显式标记模糊回退，减少透明度/高对比/宿主无采样时回退实色。
- **Spatial 2D 与其余通用媒体**：Spatial 2D 与 Web 的其余通用媒体组件（媒体列表/播放队列/时间同步文本等）尚未实现；Unreal / Apple 等规划平台不在本包范围；嵌套表面自动分层混色与 CSS `letter-spacing`/`clamp()` 未实现；色卡、密度、圆角、表面与透明档已通过核心层支持。
- **界面尺寸单位**：长度使用 UI Toolkit 逻辑像素；未实现系统字体缩放、安全区适配或通用响应式断点自动重排；仅 `AetherSidebar` 提供 720px 宿主驱动窄屏切换、`AetherDetailHeader` 提供 436px 宽窄叠排；表格/代码卡片/图表/选择器/标签页/列表的溢出滚动由内置 `ScrollView` 或宿主容器承担。
