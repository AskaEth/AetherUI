# Aether UI · Unity 0.1.1 核心包、UI Toolkit 组件、媒体播放器、动态动效与验证说明

Aether UI 的 Unity 包：UPM 包 `com.askaeth.aether-ui`（版本 `0.1.1`，Unity `2022.3`，对应设计语言 `language/v0.1.0`），零外部依赖，命名空间 `Aether.UI`。运行时包含 `AetherUI.Core`（token/色卡/主题/表面解析/圆角/动效）与 `AetherUI.Components`（UI Toolkit 视觉基础、完整组件集、媒体组件 `AetherVideoPlayer`、动态动效辅助 `AetherMotion` 与页面/视图切换编排 `AetherViewTransition`）；测试程序集 `AetherUI.Tests.Editor` 同时覆盖两者。

- 共享语义来自 `foundations/tokens.json` 与 `docs/cross-platform-design-foundation.md`；本包独立实现，不导入 Web / JVM / Go / Python 运行时。
- 所有源文件保留 SPDX 版权头（`Aether UI · Unity 0.1.1` / `Copyright 2026 AskaEth` / `Apache-2.0`）。
- 远端验证通过 `tools/verify-unity.sh` 将包、测试与 `foundations/tokens.json` 同步到 `ml` 的 `D:\tmp\aether-unity-<id>` 临时目录，用 Tuanjie 2022.3 批处理编译并运行 Editor 测试，结束后始终清理远端临时目录。

## 目录结构

```text
platforms/unity/
├── package.json                          UPM 包清单（com.askaeth.aether-ui 0.1.1 / language/v0.1.0 / 空 dependencies）
├── Runtime/Core/
│   ├── AetherUI.Core.asmdef              程序集 AetherUI.Core，命名空间 Aether.UI
│   ├── AetherTokens.cs                   token 常量与查表（颜色/表面/透明/圆角/密度/排版/间距/动效/阴影/光照/环境/controlGlass）
│   ├── AetherColor.cs                    Color 转换、hex 解析/输出、透明度、混色、合成、相对亮度与对比度、26 个语义色角色
│   ├── AetherPaletteData.cs              由 foundations/tokens.json 生成的 5×2×26 = 260 色值表
│   ├── AetherPalette.cs                  AetherPalette / AetherPaletteName（default/ice/blush/twilight/midnight）
│   ├── AetherTheme.cs                    AetherTheme / AetherOverrides / 明暗主题、密度、排版、局部覆盖优先级
│   ├── AetherSurfaceResolver.cs          表面模式 × 透明档 × 无障碍回退、ContainerMode、解析结果
│   ├── AetherRadiusMode.cs               AetherRadiusMode（default/subtle/none）与 panel/control/micro 圆角
│   └── AetherEasing.cs                   三次贝塞尔求值与 fast/slow/press/enter/exit 时长、位移和缩放
├── Runtime/Components/
│   ├── AetherUI.Components.asmdef        程序集 AetherUI.Components，引用 AetherUI.Core
│   ├── AetherStyle.cs                    表面应用与模糊回退标记、圆角/排版/过渡/颜色工具
│   ├── AetherElement.cs                  组件基类：主题/覆盖/表面/容器/禁用/无障碍
│   ├── AetherFocusHighlight.cs           焦点色解析、L 高光/高对比轮廓与焦点环图层
│   ├── AetherMeshBuilder.cs              网格构建：L 形高光、轮廓、圆角渐变洗色、折线
│   ├── AetherSurfaceWashElement.cs       115° 洗色 + 左上高光网格图层
│   ├── AetherAnimation.cs                UI Toolkit 调度器过渡辅助
│   ├── AetherCard.cs / AetherButton.cs / AetherBadge.cs / AetherAlert.cs
│   ├── AetherOrientation.cs（AetherOrientation / AetherOrientations）
│   ├── AetherSwitch.cs / AetherCheckbox.cs / AetherRadio.cs（含 AetherRadioGroup 与排序/方向布局）
│   ├── AetherFieldGroup.cs（复选/单选/开关字段分组，横向换行/竖向堆叠）
│   ├── AetherSlider.cs / AetherProgress.cs
│   ├── AetherTextField.cs（含 AetherTextInputBase）/ AetherTextArea.cs / AetherSelect.cs
│   ├── AetherTabs.cs（含 AetherTabItem，横向/竖向排列）/ AetherList.cs / AetherListItem.cs
│   ├── Overlays/
│   │   ├── AetherDialog.cs（AetherDialogAction / AetherDialogBackdrop）
│   │   ├── AetherDrawer.cs（AetherDrawerAction / AetherDrawerSide）
│   │   ├── AetherToast.cs（AetherToast / AetherToastRegion / AetherToastTone）
│   │   └── AetherMenu.cs（AetherMenu / AetherMenuItem）
│   ├── Layout/
│   │   ├── AetherLayoutShell.cs（含 AetherLayoutItem）
│   │   ├── AetherTopbar.cs / AetherBottombar.cs / AetherSidebar.cs
│   ├── Loading/
│   │   ├── AetherSkeleton.cs（AetherSkeletonKind / AetherSkeletonKinds）
│   │   └── AetherSpinner.cs（AetherSpinnerVariant / AetherSpinnerVariants）
│   ├── Data/
│   │   ├── AetherTable.cs（AetherTableColumn / AetherTableRow / AetherTableAlign）
│   │   ├── AetherCodeCard.cs
│   │   ├── AetherChart.cs（AetherChartSeries / AetherChartLegendItem / AetherChartType）
│   │   └── AetherMeshAccumulator.cs（internal）
│   ├── Content/
│   │   ├── AetherContentTypes.cs（AetherStatusTone / AetherEmptyStateIcon / AetherContentAlign / AetherSummaryMode / AetherContentLimitations）
│   │   ├── AetherEmptyState.cs / AetherStat.cs / AetherSummary.cs（含 AetherSummaryItem）
│   │   └── AetherDetailHeader.cs / AetherContentPanel.cs
│   ├── Path/
│   │   └── AetherPathListEditor.cs
│   ├── Media/
│   │   ├── AetherVideoTypes.cs（AetherVideoLiveMode / AetherVideoFormat / AetherVideoLiveDetector / AetherVideoMessages / AetherVideoLimitations）
│   │   ├── AetherVideoBackend.cs（IAetherVideoBackend / AetherSimulatedVideoBackend / AetherUnityVideoBackend）
│   │   ├── AetherVideoCenterButton.cs
│   │   └── AetherVideoPlayer.cs
│   └── Motion/
│       ├── AetherMotion.cs（AetherMotion / AetherMotionOptions / AetherMotionHandle / 变体与 kind）
│       ├── AetherViewTransition.cs（AetherViewTransition / Options / Controller / Handle / 上下文 / keep-alive）
│       └── AetherMotionAssemblyInfo.cs
├── Tests/Editor/
│   ├── AetherUI.Tests.Editor.asmdef      仅 Editor 程序集，引用 AetherUI.Core + AetherUI.Components，不依赖 Test Framework 包
│   ├── MiniJson.cs                       测试用最小 JSON 读取器
│   ├── AetherCoreTestRunner.cs           Core ExecuteMethod 入口与全部断言
│   ├── AetherComponentsTestRunner.cs     首批控件/焦点高光/降级/覆盖断言
│   ├── Overlays/AetherOverlaysTestRunner.cs      Dialog / Drawer / Toast / ToastRegion / Menu 断言
│   ├── Overlays/AetherOverlaysAllTestRunner.cs   浮层/布局/加载组合入口
│   ├── Overlays/AetherTestHarness.cs             浮层/布局/加载共享断言与样式读取工具
│   ├── Layout/AetherLayoutTestRunner.cs          Topbar / Bottombar / Sidebar 断言
│   ├── Loading/AetherLoadingTestRunner.cs        Skeleton / Spinner 断言
│   ├── Data/AetherDataTestRunner.cs              Table / CodeCard / Chart 断言
│   ├── Data/AetherTestSuite.cs                   数据/内容/路径共享断言
│   ├── Data/AetherDataAllTestRunner.cs           数据/内容/路径组合入口
│   ├── Content/AetherContentTestRunner.cs        内容表面组件与能力说明断言
│   ├── Path/AetherPathTestRunner.cs              PathListEditor 断言
│   ├── Media/AetherMediaTestRunner.cs            视频播放器 / 控制栏 / 直播 UI / 后端接缝与限制说明断言
│   ├── Media/AetherMediaAllTestRunner.cs         Core + Components + Media 组合入口
│   ├── Motion/AetherMotionTestRunner.cs          Motion 辅助断言
│   ├── Motion/AetherViewTransitionTestRunner.cs  视图切换编排与 keep-alive 断言
│   ├── Motion/AetherMotionAllTestRunner.cs       Core + Components + Motion + ViewTransition 组合入口
│   └── AetherAllTestRunner.cs            完整组合入口：依次运行全部 11 个套件
└── tools/
    ├── verify-unity.sh                  本地 bash：安全引号同步、远端批处理、回收日志、清理临时目录
    ├── run-verify.ps1                   远端 PowerShell：调用 Tuanjie -batchmode -nographics
    └── README.md                        本说明
```

## 核心 API

### AetherTokens / AetherColor / AetherPalette

- `AetherTokens` 暴露 `foundations/tokens.json` 的对应值：`DesignLanguageName = "Aether Mist"`、`DesignLanguageVersion = "0.1.0"`、`LibraryVersion = "0.1.1"`、`DesignLanguageTag = "language/v0.1.0"`；默认值 light / default / comfortable / frosted / mica / default / container off；圆角 8/12/16/24 与 subtle 10/6/3、none 0；间距 4/8/12/16/24/32/48；密度 compact 36/16、comfortable 40/24、spacious 44/32；排版 6 角色（display 40/52/700、pageTitle 28/38/650、sectionTitle 20/28/650、body 16/26/400、control 14/20/500、caption 12/18/400）；动效 fast 140ms / slow 220ms / reduced 0 / ease `[0.2, 0.8, 0.2, 1]` / press scale 0.98、duration 80ms、releaseEase `[0.22, 1.4, 0.42, 1]` / dynamic enter 220ms、exit 140ms、enterEase `[0.2, 0.8, 0.2, 1]`、exitEase `[0.4, 0, 1, 1]`、rise 8、scale 0.96；明暗语义色、高光、阴影、光照、环境洗色、controlGlass、嵌套层、材质与减少透明度的回退值。
- `AetherColor`：`FromHex` / `ToHex` / `ToColor32` / `FromColor32` / `WithAlpha` / `Mix` / `Over` / `RelativeLuminance` / `ContrastRatio`，颜色以 `UnityEngine.Color` 直通 `Graphic.color` 与 UI Toolkit 自定义属性。
- `AetherPalette`：5 套柔彩色卡（default 蓝白粉、ice 冰雾蓝、blush 粉紫雾、twilight 红蓝暮光、midnight 深夜蓝粉）× 明暗 × 26 色角色共 260 色值；`AetherPalette.Resolve(name, mode, role)`、`ResolveHex`、绑定实例 `AetherPalette.For(...).GetColor(role)`；未知色卡键回退 `default`，未知主题键回退 `light`。

### AetherTheme / AetherOverrides

- `AetherTheme` 为不可变外观配置：`Mode`（Light/Dark）、`PaletteName`、`Density`、`RadiusMode`、`SurfaceMode`、`TransparencyLevel`、`ContainerMode`、`ReducedTransparency`、`HighContrast`、`ReducedMotion`、`BackdropBlurAvailable`；通过 `WithMode/WithPalette/WithDensity/WithRadiusMode/WithSurfaceMode/WithTransparencyLevel/WithContainerMode/WithReducedTransparency/WithHighContrast/WithReducedMotion/WithBackdropBlurAvailable/WithColorOverride` 返回新实例。明暗与色卡相互独立。
- 局部覆盖优先级：组件局部 `AetherOverrides` 的色值 > 主题本地 `WithColorOverride` > 色卡；`AetherOverrides` 还可覆盖 surface / transparency / radius / container，显式参数优先于 `AetherOverrides`，`AetherOverrides` 优先于主题全局值，未设置时跟随主题。

### AetherSurfaceResolver / AetherRadiusMode / AetherEasing

- `AetherSurfaceResolver.Resolve(theme, surfaceOverride, transparencyOverride, containerOverride, overrides)` 返回 `AetherSurfaceResolution`：`SurfaceMode`、`TransparencyLevel`、`ThemeMode`、`ContainerMode`、`ContainerShellEnabled`、`Translucent`、`IsSolidSurface`、`IsFallback`、`ReducedTransparencyFallback`、`HighContrastFallback`、`BlurUnavailableFallback`、`FillOpacity`、`BlurRadius`、`NeedsBlur`、状态面不透明度（action/status/soft/track/tableHead/tableRow/tableHover/tabHover）、wash 不透明度、dialogBackdrop、`SurfaceColor`、`FillColor`。
  - 半透明合成：surface `solid/mica/frosted/ultra` × transparency `mica/frosted/ultra`；填充不透明度取 surface 模式（light/dark），模糊取 surface 模式（0/10/20/28），action/status 取 max(surface controlOpacity, level stateOpacity)，soft/track/表格状态/wash/dialog 取 transparency 档位。
  - 无障碍实色回退：`ReducedTransparency`、`TransparencyLevel.Reduced`、`HighContrast` 或宿主无背景采样（`BackdropBlurAvailable = false`）时 `FillOpacity = 1`、`BlurRadius = 0`、`NeedsBlur = false`、`Translucent = false`，并返回对应回退标志；高对比进一步关闭 wash 与 dialog 遮罩，局部 surface/transparency 覆盖无法绕过。
  - `ContainerMode`：默认 `Off`；`ResolveContainerMode(theme, localOverride, overrides)` 按局部覆盖 > `AetherOverrides` > 主题 > 默认 `Off` 解析；容器开关不改变填充不透明度、模糊、透明档或色卡。
- `AetherRadiusMode`：`Default`/`Subtle`/`None`；`AetherRadius.Resolve(mode, shape)` 与扩展 `mode.Radius(AetherRadiusShape.Panel)` 映射 panel/control/micro = 24/12/8、10/6/3、0/0/0；主题/局部覆盖通过 `AetherRadius.Resolve(theme, shape, localOverride)` 与 `ResolveWithOverrides`。
- `AetherEasing`：`CubicBezier`、`Ease`（motion.ease）、`EnterEase`（dynamic.enterEase）、`ExitEase`（dynamic.exitEase）、`ReleaseEase`/`PressReleaseEase`（press.releaseEase）；`FastDuration` / `SlowDuration` / `PressDuration` / `EnterDuration` / `ExitDuration` 在减少动效时返回 0，`PressScale` 返回 1，`EnterRise` 返回 0，`DynamicScale` 返回 1。

## UI Toolkit 组件层（`AetherUI.Components`）

程序集引用 `AetherUI.Core`，命名空间 `Aether.UI`，仅使用 Unity 内置 `UnityEngine.UIElements`，不依赖 UXML/USS 或额外包。

### 基础与回退标记

- `AetherStyle`：`ApplySurface` 返回 `AetherSurfaceApplication`（解析结果、应用填充色、应用/请求模糊半径、`BackdropBlurSupported = false`、`BackdropBlurFallback`、`TranslucentFillUsed`、`OpaqueFallback`、`FallbackReason`）；提供圆角/无边框、排版、过渡与颜色混合辅助。
- **UI Toolkit 无 backdrop blur**：主题声明 `WithBackdropBlurAvailable(true)` 且表面半透明时，组件应用解析出的半透明填充、实际模糊半径为 0，并标记 `BackdropBlurFallbackActive = true`（原因 `ui-toolkit-no-backdrop-blur`）；宿主未声明背景模糊/减少透明度/高对比时由 `AetherSurfaceResolver` 回退为不透明填充并标记对应原因（`host-backdrop-unavailable` / `reduced-transparency` / `high-contrast`）。
- `AetherElement` 基类：`SetTheme` / `SetOverrides`、局部 `SetSurfaceModeOverride` / `SetTransparencyOverride` / `SetRadiusModeOverride` / `SetContainerModeOverride` / `SetColorOverride` / `ClearLocalOverrides`；`ResolvedSurface`、`SurfaceApplication`、`ResolveRadius`、密度/排版/动效属性；禁用透明度 0.55；`AccessibleName` / `AccessibleDescription`；`RefreshTree` 传播主题到内部子元素。
- 焦高光由 `AetherFocusRingElement` 的 `generateVisualContent` 网格绘制：2px 左下角 L（左下半 + 底左半，向中点渐隐），非填充控件 `primary`，非法输入 `danger`，填充控件按填充亮度自适应（深色填充浅色 95%，浅色填充深色半透明 55%）；按钮外置（Outside），输入类内置（Inside）；高对比回退 3px `text` 实线轮廓；减少动效保持静态且过渡归零；覆盖层 `pickingMode = Ignore`，绝对定位不影响布局或其他子元素。
- 无实线边框、无内阴影；层级通过半透明填充、圆角和 `AetherSurfaceWashElement`（115° 雾蓝/浅粉洗色 + 左上高光网格）近似。UI Toolkit 无 CSS `box-shadow`，柔影层未绘制。

### 组件覆盖

- **首批控件**：`AetherCard`（ContainerMode，panel 圆角，可选标题与染色）、`AetherButton`（Primary/Secondary/Danger/Ghost/Soft/Icon，hover/pressed/focus/disabled，按压缩放 0.98 与回弹）、`AetherBadge`（Neutral/Success/Warning/Danger）、`AetherAlert`（Info/Success/Warning/Danger，标题/多行/状态点）、`AetherSwitch`、`AetherCheckbox`（含半选）、`AetherRadio` / `AetherRadioGroup`（互斥组，支持 `AetherOrientation` 与 `ApplyLayout`）、`AetherFieldGroup`（checkbox/radio/switch 横向换行或竖向堆叠字段分组）、`AetherSlider`（Min/Max/Step/Value、拖动与键盘、拇指 1.1 按压）、`AetherProgress`（0..1，slow 过渡）、`AetherTextField`（单行胶囊 default/subtle/none、非法/只读/禁用/占位）、`AetherTextArea`（多行 control 圆角）、`AetherSelect`（占位/禁用选项/开合/同树绝对定位下拉菜单）、`AetherTabs` / `AetherTabItem`（ContainerMode 标签栏 + 可选内容宿主，支持 `AetherOrientation` 竖向排列）、`AetherList` / `AetherListItem`（ContainerMode 列表 + 选中/悬停/禁用项）。
- **浮层**：`AetherDialog`（遮罩档位 default/subtle/strong/none/transparent、面板最大宽 520、标题/正文/自定义内容/操作/关闭按钮、开合进度与位移缩放、Escape/遮罩关闭、`OpenedChanged` 等事件，浮层保持自身表面）、`AetherDrawer`（宽 380、Right/Left、header/body/footer/操作、开合 slow 位移、`ContainerMode` 遵循）、`AetherToast` / `AetherToastRegion`（四档色调、状态点、定时进度、手动关闭、3 条可见队列、`AutoSchedule` 真实时间调度与 `Tick`/`Advance`、浮层保持自身表面）、`AetherMenu` / `AetherMenuItem`（选中/高亮/悬停/禁用、键盘导航、窗口化滚动、外部点击/Escape、`ContainerIndependent`）。
- **布局外壳**：`AetherLayoutShell` 基类与 `AetherTopbar`（banner）、`AetherBottombar`（contentinfo）、`AetherSidebar`（complementary，默认宽 264、720px 宿主驱动窄屏堆叠）；子项 `AetherLayoutItem` 为轻量标签，可 `AddContent` 加入任意组件；根表面遵循 `ContainerMode`（默认 OFF）。
- **加载**：`AetherSkeleton`（Text 192×12 / Block 240×120 / Circle 40×40、100° 网格扫光 `ShimmerProgress`、`ReducedMotion` 静态占位）与 `AetherSpinner`（Orbit/Prism/Fold/Echo、尺寸 16/24/32 自动匹配描边 2/3/4、`Angle`/`Progress` 宿主驱动、2D 网格折线近似）；均为平面元素，不读取容器轴（局部覆盖仍生效）。
- **数据展示**：`AetherTable`（列/行增删、对齐、悬停/选中/斑马纹、禁用行、`ScrollView`、空状态、键盘选中与 `RowActivated`；根表面与表头/行填充遵循 `ContainerMode`）、`AetherCodeCard`（标题/语言徽章/元信息/行号/分隔线/奇偶条纹/换行与横向滚动/复制状态与宿主回调；纯文本无语法高亮；根表面遵循 `ContainerMode`）、`AetherChart`（Line/Area/Bar/Sparkline、最多 4 条系列、缺测断线/跳柱、网格/轴/图例/摘要/可展开数据表、键盘选点、刷新进度、显隐系列；生成网格绘制，无指针 tooltip；根表面遵循 `ContainerMode`）。
- **内容表面**：`AetherEmptyState`（Prism/Inbox/Search/Alert/Check 生成几何图标 + 标题/描述/色调/操作）、`AetherStat`（标签/趋势胶囊/值/元信息/页脚）、`AetherSummary`（Grid/Rows 键值条目 + 状态胶囊）、`AetherDetailHeader`（眉题/标题/描述/元信息/操作/封面 `Texture2D` cover-fit + 淡入、436px 宽窄叠排）、`AetherContentPanel`（标题/正文/Left·Center·Right 对齐/操作行）；均遵循 `ContainerMode`（默认 OFF），`AetherContentLimitations` 记录能力差异。
- **路径列表编辑器**：`AetherPathListEditor`（增改删、行内编辑、空状态、错误提示、禁用、宿主驱动或内置过渡进度、可访问状态播报；根表面遵循 `ContainerMode`，行使用平面填充）。
- **媒体组件**：`AetherVideoPlayer`（自包含 UI Toolkit 视频播放器：`UnityEngine.Video` 反射后端 `AetherUnityVideoBackend` / 可注入 `IAetherVideoBackend` 与 `AetherSimulatedVideoBackend`；持有并释放 RenderTexture 与隐藏 VideoPlayer 宿主；玻璃控制栏含中央播放/重播按钮 `AetherVideoCenterButton`、三层进度条、时间标签、静音与音量滑块、倍速菜单、循环、全屏（`Screen.fullScreen` 或 `FullscreenHandler`）、等待层与错误重试；`LiveMode` auto/true/false、`SetLive(bool|string)`、`SetLiveMode`、LIVE 徽标/标签、禁用 seek 与倍速、无 DVR 限制；不捆绑播放库，宿主需启用 `com.unity.modules.video`）；辅助 `AetherVideoTypes`（`AetherVideoFormat` 时间/倍速/音量格式化与倍速归一化、`AetherVideoLiveDetector` URL 协议/扩展名直播检测、`AetherVideoMessages` 默认文案、`AetherVideoLimitations` 能力说明）。
- **动态动效辅助**：`AetherMotion`（纯 opt-in，变体 fade/rise/scale/collapse，`Enter`/`Exit`/`Remove` 返回可取消/可等待的 `AetherMotionHandle`，`AetherMotionOptions` 支持时长/缓动/延迟/错峰/位移/缩放/主题/减少动效；仅动画目标元素本身、不触碰子元素；Enter 恢复既有内联样式、Exit 保留终态、Remove 恢复并移除；重复调用取消并反转；未挂接/隐藏/减少动效立即完成；调度器约 16ms 或 `handle.Advance` 驱动；对应 Web `.ae-enter-*`/`.ae-exit-*` 与 `Aether.motion`）。
- **页面/视图切换编排与 keep-alive**：`AetherViewTransition`（纯 opt-in；`Mount(container, options)` 返回 controller，`Go` 按“退出旧视图→render→进入新视图”执行，latest wins 取消旧过渡与陈旧 render；`Cancel`/`CompleteImmediately`/`Advance`/`Destroy`、`Current`/`IsTransitioning`/`Completion` 与事件；默认复用 `AetherMotion` 的 Fade/Rise/Scale/Collapse 与 220/140ms token；reduced-motion 同步完成；焦点/ScrollView 可选复位与 `AccessibleRole`/`AccessibleDescription`/`IsBusy`；`AetherElement.KeepAlive`/`KeepAliveKey` 与 `AetherKeepAliveSlot` 跨视图保留实例/状态，`Destroy`/`ReleaseKeepAlive`/`ClearKeepAlive` 清理；详见 `platforms/unity/README.md`）。
- 容器开关仅作用于上述容器型组件与外壳（默认 OFF、局部覆盖优先、不继承、不改变表面/透明/圆角/色卡）；`AetherVideoPlayer` 根表面遵循 `ContainerMode`（舞台/控制栏内容保留），控件、下拉菜单、`AetherDialog`、`AetherToast`、`AetherMenu` 保持自身表面；`AetherSkeleton` / `AetherSpinner` 为平面加载元素、`AetherMotion` / `AetherViewTransition` 为纯辅助类，均不读取容器轴且不绘制包装表面。

用法示例见 `platforms/unity/README.md`。组件均为纯 C# 构建 `VisualElement`，输入框/文本域/路径输入包装 Unity 内置 `TextField` 保留原生输入/选区/IME；`AetherSelect` 与菜单/对话框/Toast 为同树元素/绝对定位子元素。无障碍提供 `focusable`/`tabIndex`/文本、`AccessibleName`/`AccessibleDescription`/`AccessibleRole` 与键盘方法；Unity 2022.3 UI Toolkit 的读屏节点接入由宿主完成，高对比/减少动效/减少透明度由宿主通过 `AetherTheme.With...` 显式传入。

## 验证链路

本地验证使用 `Aether.UI.Tests.AetherAllTestRunner.Run`。Unity Editor 6000.7.1f1 本地批处理通过 11 个套件共 9869 项检查。环境和运行参数见[本地 Unity Editor 验证说明](../README.md#本地-unity-editor)。下方脚本适用于远端验证。

脚本把下列内容暂存到本地临时目录并整体 `scp` 到远端 `D:\tmp\aether-unity-<id>`（不写入 `C:\Users\...` 家目录）：

- `project/Packages/com.askaeth.aether-ui/`：`package.json`、`Runtime/`、`Tests/`（embedded package）
- `project/Assets/AetherUITestData/tokens.json`：从 `foundations/tokens.json` 复制，供 Editor 测试逐项对照
- `project/ProjectSettings/ProjectVersion.txt` 与仅启用内置 `com.unity.modules.uielements` 的 `project/Packages/manifest.json`（包 `dependencies` 仍为空）
- `run-verify.ps1`：远端 PowerShell 入口（接收 `-Method`）

远端执行（默认 `AETHER_UNITY_METHOD=Aether.UI.Tests.AetherAllTestRunner.Run`，依次运行全部 11 个套件；可用环境变量覆盖为任一单套件或组合入口）：

```powershell
D:\TuanjieEditor\Tuanjie.exe -batchmode -nographics -projectPath D:\tmp\aether-unity-<id>\project `
  -executeMethod Aether.UI.Tests.AetherAllTestRunner.Run -quit -logFile D:\tmp\aether-unity-<id>\unity.log
```

通过 ssh 调用 PowerShell 时仅传递不含空格/特殊字符的路径并用单引号包裹参数，避免二次解析；运行结束后脚本在 `trap` 中清理远端临时目录（无论成功或失败），可选 `AETHER_UNITY_KEEP_LOG=<path>` 保留本地日志。

### 运行

```bash
# 默认：host=ml、D:\TuanjieEditor\Tuanjie.exe、远端根 D:\tmp、全部 11 个套件
platforms/unity/tools/verify-unity.sh

# 只运行某个套件或中间组合入口
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherCoreTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherComponentsTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherOverlaysTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherLayoutTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherLoadingTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherDataTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherContentTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherPathTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherMediaTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherMotionTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherOverlaysAllTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherDataAllTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherMediaAllTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherViewTransitionTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherMotionAllTestRunner.Run platforms/unity/tools/verify-unity.sh

# 需要保留日志供排查时
AETHER_UNITY_KEEP_LOG=.tmp/unity-verify.log platforms/unity/tools/verify-unity.sh

# 自定义主机/编辑器路径/版本
AETHER_UNITY_HOST=ml \
AETHER_TUANJIE_WIN='D:\TuanjieEditor\Tuanjie.exe' \
AETHER_UNITY_REMOTE_BASE='D:\tmp' \
platforms/unity/tools/verify-unity.sh
```

成功时日志逐个输出各套件的 `PASSED (N checks)`（共 11 行），失败时输出 `FAILED (...)` 与逐项 `FAIL:` 明细并以非零退出码结束。脚本要求 `ssh` / `scp` 可免密访问目标主机，且远端主机存在 Tuanjie/Unity 2022.3 与有效许可证。

此前的源码验证记录来自 `ml` 主机 Tuanjie `2022.3.62t20_cb1d03ff0a43`（`D:\TuanjieEditor\Tuanjie.exe`）批处理导入并运行 `Aether.UI.Tests.AetherAllTestRunner.Run`，日志依次输出 11 行 `PASSED (N checks)`：Core 4422、Components 1061、Overlays 714、Layout 184、Loading 187、Data 569、Content 580、Path 352、Media 830、Motion 269、ViewTransition 697，共 9865 checks；运行结束后远端 `D:\tmp\aether-unity-<id>` 已清理。

## 测试覆盖

### `AetherCoreTestRunner`

- `foundations/tokens.json` 元信息、默认值、明暗主题 25×2 语义色、高光、阴影、填充不透明度、光照、环境、controlGlass、材质、嵌套层与减少透明度回退值。
- 5 色卡 × 2 明暗 × 26 色角色 = 260 色值逐一与 JSON 比对（hex、`UnityEngine.Color` 通道、绑定实例），并覆盖代表性色值、色卡键回退与主题/色卡独立性。
- 主题行为：明暗语义色、色卡切换保持明暗、色卡独立、局部颜色覆盖优先级（`AetherOverrides` > 主题本地覆盖 > 色卡）、各轴互不改写、不可变拷贝。
- 圆角三档 × panel/control/micro 九组合与局部覆盖；密度、间距、排版字体与六个角色。
- surface `solid/mica/frosted/ultra` × transparency `mica/frosted/ultra` × light/dark 完整矩阵（24 组合逐字段校验），以及 reducedTransparency 标记、`TransparencyLevel.Reduced`、高对比、无背景采样实色回退与模糊/回退标志。
- `ContainerMode` ON/OFF、默认 OFF、局部覆盖优先级，以及容器开关不改变表面解析结果。
- 动效 token 与 `motion.dynamic`（enter 220 / exit 140 / enterEase / exitEase / rise 8 / scale .96）、减少动效时长与曲线、三次贝塞尔端点/单调性/回弹。
- `AetherColor` 解析/转换/混色/合成/对比度基础工具。

### `AetherComponentsTestRunner`

- tokens/theme 传入、表面应用与 UI Toolkit 模糊回退标记（默认 opaque fallback、宿主声明背景模糊的半透明填充回退、solid、减少透明度、高对比）。
- 14 个组件创建、默认态、变体/色调/状态/事件、颜色/圆角/密度/排版/禁用透明度、无障碍名称/描述。
- `ContainerMode` 默认 OFF、局部/主题/覆盖优先级、不改变表面解析、不向控件继承；`AetherCard`、`AetherTabs` 标签栏、`AetherList` 的 ON/OFF 与填充/洗色；控件自身表面不受影响。
- 焦点 L 形网格几何（左下半+底左半、2px、端点渐隐、峰值 0.95、负 alpha 0.55）、填充亮度自适应、非法 danger、高对比 3px 轮廓、焦点环 Placement 与非拦截。
- reduced-motion/高对比/减少透明度降级矩阵与局部覆盖不能绕过；主题传播到内部子组件；颜色/表面/透明/圆角/容器覆盖恢复。
- 排列方向：`AetherOrientation`/`AetherOrientations` 键值与解析回退；竖向 `AetherTabs` 根 Row+Wrap、标签栏 Column、页签间距/裁剪/内容右侧/选中态/下划线/焦点 L 高光/方向键上下与 Home-End/横向键忽略/减少动效/容器开关；`AetherRadioGroup` 方向与 `ApplyLayout` 容器方向/项目间距/互斥/移除；`AetherFieldGroup` 添加/去重/移除、横向换行与竖向堆叠、间距、无边框与可访问描述。

### `AetherOverlaysTestRunner`

- `AetherDialog`：遮罩档位（default/subtle/strong/none/transparent）与精确不透明度覆盖、面板最大宽 520/PANEL 圆角/密度内边距、标题与正文、关闭按钮 L 高光与可访问名称、操作按钮与事件、自定义内容、开合进度/位移/缩放与事件、Escape/遮罩关闭与禁用抑制、`ContainerMode` 独立性、模糊回退/减少透明度/高对比/减少动效、主题与局部覆盖。
- `AetherDrawer`：默认宽 380、Right/Left 切换与位移、标题/折行正文/页脚操作与事件、关闭按钮与 Escape、`ContainerMode` 默认 OFF/局部覆盖/主题传播/回退矩阵、圆角/密度、禁用与减少动效。
- `AetherToast` / `AetherToastRegion`：四档色调、状态点与可访问角色/描述、手动关闭、计时进度与 `AdvanceTimer`、3 条可见与排队、`Dismiss`/`DismissAll`、`AutoSchedule` 调度器与真实时间边界（回退时间戳/等值时间戳/多次小步 tick）、容器独立、主题传播、禁用与减少动效。
- `AetherMenu` / `AetherMenuItem`：条目增删/禁用、选中/高亮/悬停/选中指示条、键盘导航与循环、禁用项跳过、`MaxHeight` 窗口化滚动、开合进度/位移/缩放、外部点击与 Escape、`ContainerIndependent`、局部覆盖、主题传播、无障碍角色与键盘方法。

### `AetherLayoutTestRunner`

- `AetherTopbar` / `AetherBottombar`：横向换行居中、间距 12、最小高 56、内边距 12/16、子项默认尺寸/对齐/可访问角色、自定义内容、`RemoveItem`/`ClearItems`/`ClearChildren`、可访问角色 banner/contentinfo。
- `AetherSidebar`：纵向堆叠、间距 12、内边距 16、默认宽 264、`SetSidebarWidth`、720px 窄屏阈值与 `SetAvailableWidth`/`SetNarrow` 全宽堆叠、角色 complementary。
- `ContainerMode`：默认 OFF、局部/主题/`AetherOverrides` 优先级、ON 时填充与 wash、局部色调对、模糊回退/减少透明度/高对比、圆角档位、主题传播与响应式、禁用透明度与减少动效、覆盖组合与清除。

### `AetherLoadingTestRunner`

- `AetherSkeleton`：三种形态尺寸/圆角/填充、尺寸覆盖与重置、shimmer 进度/网格/显示、`ReducedMotion` 静态占位、高对比/减少透明度/模糊回退、容器轴独立与局部覆盖、无障碍角色/名称/说明、`pickingMode` 忽略、主题传播与禁用。
- `AetherSpinner`：四种变体与尺寸/描边映射、角度/进度与网格生成、`ReducedMotion` 归零与静态轮廓、局部覆盖、容器轴独立、无障碍角色、主题传播、禁用与减少透明度。

### `AetherDataTestRunner`

- `AetherTable`：默认态/空状态、列与行增删/对齐/宽度/标题、表头/斑马纹/悬停/选中/禁用行颜色、`ScrollView` 与圆角、键盘导航/激活与事件、`ContainerMode` 默认 OFF/ON/OFF、模糊回退/高对比/减少透明度、主题/圆角/局部覆盖/禁用。
- `AetherCodeCard`：默认态、标题/语言/元信息/代码/行号/条纹/分隔线、`Wrap` 切换与滚动模式、`Copied` 状态与 `CopyAction` 回调、`PerformCopy`/`ResetCopied`、行数/可视行、`ContainerMode` 与回退、主题传播/圆角/禁用/减少动效、局部覆盖。
- `AetherChart`：默认态/空状态、标签/系列校验（最多 4 条/唯一/非空）、缺测处理、选中索引与键盘移动、摘要/读数/数据表行、`BuildSeriesSegments`/`BuildBarSlots`/`BuildGridMesh`/`BuildSeriesMesh`/`BuildPlotMesh`、Line/Area/Bar/Sparkline 几何、系列显隐与事件、数据表展开/进度、刷新进度、`ContainerMode` 与回退、主题/圆角/禁用/减少动效、局部覆盖与类型键值转换。

### `AetherContentTestRunner`

- `AetherContentLimitations` 能力说明常量（backdrop blur/SVG/font/box-shadow/文本排版/ScrollView/减少动效/路径编辑器）。
- `AetherEmptyState`：默认态/图标/色调/操作增删与网格、色调进度与事件、`ContainerMode` 与回退、主题/圆角/禁用/减少动效、无障碍与局部覆盖。
- `AetherStat`：标签/值/趋势/元信息/页脚、趋势色调与进度/事件、`ContainerMode`、模糊/高对比/减少透明度回退、主题/圆角/禁用/减少动效、无障碍。
- `AetherSummary`：标题/备注/状态胶囊、Grid/Rows 模式、条目增删/色调/元信息、状态进度/事件、`ContainerMode`、回退矩阵、主题/圆角/禁用/减少动效、无障碍。
- `AetherDetailHeader`：眉题/标题/描述/元信息/操作、封面占位网格与 bounds、`Texture2D` 封面 cover-fit/淡入/事件、`SetLayoutWidth` 436px 宽窄叠排（封面 160→112）、`ContainerMode`（封面始终保留）、回退矩阵、主题/圆角/禁用/减少动效、无障碍。
- `AetherContentPanel`：标题/正文/三档对齐、操作增删与事件、内边距/容器开关/回退矩阵、主题/圆角/禁用/减少动效、无障碍与局部覆盖。

### `AetherMotionTestRunner`

- 默认 token：Enter 220ms / Exit/Remove 140ms、EnterEase/ExitEase、rise 8px、scale 0.96、默认变体与错峰步长；选项覆盖、缓动与错峰计算、减少动效主题/选项标志与时长/位移/缩放归零。
- 未挂接/隐藏/`display:none`/`visible = false` 元素立即完成与 `WasImmediate`；Fade/Rise/Scale/Collapse 的 Enter/Exit/Remove 进度、数值推进与终态（Enter 恢复宿主内联样式、Exit 保留终态、Remove 恢复并移除层级）。
- 延迟/错峰/自定义时长与缓动、重复调用取消并从当前值反转、`Cancel`/`CompleteImmediately`/`Advance`/`Then`/`Finished`/`Completion`、元素运行中隐藏或分离的收束。
- 减少动效立即完成且不创建动画；仅目标元素被写入 opacity/translate/scale/height/overflow，子元素保持原样；与既有组件共存不清空或接管其内置动画。

### `AetherViewTransitionTestRunner`

- 默认选项/token 时长与覆盖、`Mount`/`Go` 生命周期与事件顺序（退出→render→进入）、latest wins（退出/异步 render/进入与三段链式切换）及陈旧 render 丢弃、`Cancel`/`CompleteImmediately`/`Destroy` 各阶段语义、同步/异步/null render 错误清理、减少动效（选项/主题/脱离 Panel）。
- 仅动画视图根节点且常驻外壳（Topbar/Bottombar/Sidebar）与子元素不受影响、容器不绘制额外表面/阴影、与既有组件/动画共存；焦点（FirstFocusable/None/Container/Custom/回退与恢复）、ScrollView 回顶与禁用、无障碍/状态字段。
- keep-alive：`AetherElement.KeepAlive`/`KeepAliveKey`（含名称回退）、`AetherKeepAliveSlot`、render 上下文查询与直接复用、同 key 实例引用与输入/状态/事件保留、不同 key 隔离、无匹配缓存后恢复、插槽替换顺序与位置、取消/快速连续切换/错误/Destroy 时缓存与层级一致、`ReleaseKeepAlive`/`ClearKeepAlive`、残留内联样式清理与不冻结宽高位置/响应式 flex 样式、焦点、重播动画策略（默认关闭/显式开启）、减少动效、禁用开关。

### `AetherMediaTestRunner`

- 类型 / 格式化 / 限制常量：`AetherVideoLiveModes` 键与别名回退、`FormatTime`/`FormatRate`/`FormatVolume`、`NormalizeRates` 排序/去重/保证 1×、`AetherVideoLiveDetector` 协议与扩展名（忽略查询与片段）、`AetherVideoLimitations` 能力说明文案。
- 播放器默认态、默认中文文案、标题/海报/占位网格与可见性、主题/色卡/圆角/密度/容器开关/焦点高光/模糊/减少透明度/高对比/减少动效、无障碍名称/描述与角色、键盘处理。
- 播放流程与事件：`Prepare`/`Play`/`Pause`/`Toggle`/`Stop`、等待/错误/重试层、`PlaybackState`、`PlaybackChanged`/`Prepared`/`LoopPointReached`/`TimeChanged`/`SeekCompleted`/`ErrorOccurred`；进度条点击/拖动/预览/提交与键盘 seek；音量/静音/倍速/循环与事件；倍速菜单开合、选中与禁用；全屏 `Screen.fullScreen` 与 `FullscreenHandler` 回调；来源 URL/`VideoClip` 切换与 `ClearSource`；`SetRenderResolution` 与 RenderTexture 生命周期；重入与 `Dispose` 解绑/释放/销毁。
- 直播 UI：auto 检测（协议/扩展名/后端 `IsLive`）、true/false 强制与 `SetLive(bool|string)`/`SetLiveMode`/`ClearLiveOverride`、LIVE 徽标/标签/状态文案与自定义、`LiveStateChanged`、禁用进度与倍速菜单/倍速调整、`HasDvrWindow = false`、VOD 恢复、直播可播放与循环。
- 后端接缝：`IAetherVideoBackend` 契约、`AetherSimulatedVideoBackend` 半自动/自动准备、时间推进/循环/错误/清理/Dispose、`AetherUnityVideoBackend` 可用性查询与无 Video 模块时的明确失败路径。

## 已知限制（UI Toolkit）

- 无真实背景模糊/背景采样：半透明表面只绘制解析后的半透明填充（模糊半径 0）并显式标记 `BackdropBlurFallbackActive` / `FallbackReason`；宿主关闭背景模糊、减少透明度或高对比时回退实色。
- 无 CSS `box-shadow`/滤镜与内阴影，不绘制实线边框；层级以填充、半透明与 `AetherSurfaceWashElement` 洗色/高光近似。
- 无 UXML/USS 或 `Runtime/Resources` 资源；无内置 SVG 渲染器（空状态图标与详情头封面占位为生成几何网格）；不打包等宽/代码/CJK 字体，代码卡片使用项目字体 14px；`line-height`/`letter-spacing`/`clamp()` 与省略号由字体/内边距/换行近似。
- `AetherTextField` / `AetherTextArea` / 路径编辑器输入包装内置 `TextField` 以保留原生输入/光标/选区/IME；占位符为叠加 `Label`，极旧 Unity 内部输入子元素 USS 类变化时可能需宿主补充透明样式。
- `AetherSelect` 菜单、`AetherDialog`、`AetherMenu`、`AetherToast` 为同树元素/绝对定位子元素，无原生弹层窗口；宿主需保证父级 `overflow` 可见与层级。`AetherSelect` 菜单无内置滚动/虚拟化；`AetherDialog` 不提供系统级焦点陷阱；`AetherToastRegion` 调度器依赖挂接 Panel（未挂接时由宿主 `Tick`/`Advance` 驱动）。
- `AetherTabs` 仅标签栏与可选内容宿主，无固定页脚/懒加载/滚动容器与选中进度动画；布局外壳不提供 `sticky/fixed` 定位，侧栏窄屏堆叠需宿主调用 `SetAvailableWidth`/`SetNarrow`，子项默认轻量标签，交互内容经 `AddContent` 加入。
- `AetherTable` 单元格单行文本，未实现换行、自定义单元格、排序、分页、列宽拖拽、固定表头与行内编辑；`AetherCodeCard` 无语法高亮，复制仅调用宿主 `CopyAction` 回调，无文本选择/光标；`AetherChart` 为网格绘制，无指针 tooltip/十字参考线、无缩放/平移、不自动计算刻度间隔、最多 4 条系列。
- 内容组件为真实 UI Toolkit 元素树但无 SVG 占位，详情头封面由宿主提供 `Texture2D`，图标/封面占位为生成几何；加载骨架 shimmer 为裁剪网格带、指示器为 2D 网格折线近似，均无内置计时器（进度由宿主写入）；路径编辑器行仅平面填充、允许重复条目、默认中文文案可覆盖，无持久化/拖拽排序。
- 无障碍：Unity 2022.3 UI Toolkit 未提供完整运行时读屏节点 API，仅提供 `focusable`/`tabIndex`/文本与 `AccessibleName`/`AccessibleDescription`/`AccessibleRole` 字段及键盘处理，读屏节点由宿主接入；高对比/减少动效/减少透明度由宿主读取系统偏好后通过 `AetherTheme.With...` 传入。
- 动效：依赖 `IStyle.transitionDuration/transitionProperty` 与 UI Toolkit 调度器；减少动效时过渡时长 0、按压缩放 1、进入位移 0；未挂接 Panel 时直接到达终态。通用动态进出场为纯 opt-in 的 `AetherMotion`（fade/rise/scale/collapse、Enter/Exit/Remove、可取消/等待）；与 Web 的差异：无 Web Animations API / 合成器 CSS keyframes / CSS class 层叠，帧由调度器约每 16ms 或 `handle.Advance` 驱动；减少动效来自 `AetherTheme.ReducedMotion` / 选项而非 `prefers-reduced-motion`；Collapse 需要内联像素高度或已挂接解析高度，未知时 Enter 立即 no-op；对已分离元素执行 Exit 仍应用终态内联样式；仅动画目标元素自身、不触碰子元素，既有组件动画不受影响。
- 媒体播放：`AetherVideoPlayer` 默认后端通过反射绑定内置 `UnityEngine.Video.VideoPlayer`，宿主需启用 `com.unity.modules.video`；未启用时组件可构造但 `Prepare`/`Play` 返回 `false` 并明确报错，不模拟播放。不捆绑 HLS/DASH/DRM 或播放库；直播检测仅按 URL 协议/流式扩展名或后端标志；`UnityEngine.Video` 无 DVR 窗口、直播边缘或落后量测量，直播 UI 为无 DVR 呈现；不支持字幕/多音轨/多来源回退；全屏依赖 `Screen.fullScreen` 或宿主 `FullscreenHandler`；`SetVideoClip(object)` 以 `object` 接收以便无 Video 模块时编译；`Dispose` 后公开修改 no-op，回调重入被忽略并清理事件与 RenderTexture；UI Toolkit 无真实背景模糊，舞台/控制栏/LIVE 徽标半透明填充显式标记回退。
- Spatial 2D、Web 其余通用媒体组件（媒体列表/播放队列/时间同步文本等）、嵌套表面自动分层混色、CSS `letter-spacing`/`clamp()` 尚未实现；长度使用 UI Toolkit 逻辑像素，未实现系统字体缩放或安全区适配；仅侧栏提供 720px 窄屏切换与详情头 436px 宽窄叠排。
