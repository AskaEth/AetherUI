# Aether UI · Unity 0.1.0 核心包、UI Toolkit 组件与验证说明

Aether UI 的 Unity 包：UPM 包 `com.askaeth.aether-ui`（版本 `0.1.0`，Unity `2022.3`，对应设计语言 `language/v0.1.0`），零外部依赖，命名空间 `Aether.UI`。运行时包含 `AetherUI.Core`（token/色卡/主题/表面解析/圆角/动效）与 `AetherUI.Components`（UI Toolkit 视觉基础与首批组件）；测试程序集 `AetherUI.Tests.Editor` 同时覆盖两者。

- 共享语义来自 `foundations/tokens.json` 与 `docs/cross-platform-design-foundation.md`；本包独立实现，不导入 Web / JVM / Go / Python 运行时。
- 所有源文件保留 SPDX 版权头（`Aether UI · Unity 0.1.0` / `Copyright 2026 AskaEth` / `Apache-2.0`）。
- 本机无 Unity；验证通过 `tools/verify-unity.sh` 将包、测试与 `foundations/tokens.json` 同步到 `ml` 的 `D:\tmp\aether-unity-<id>` 临时目录，用 Tuanjie 2022.3 批处理编译并运行 Editor 测试，结束后始终清理远端临时目录。

## 目录结构

```text
platforms/unity/
├── package.json                          UPM 包清单（com.askaeth.aether-ui 0.1.0 / language/v0.1.0 / 空 dependencies）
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
│   ├── AetherSwitch.cs / AetherCheckbox.cs / AetherRadio.cs（含 AetherRadioGroup）
│   ├── AetherSlider.cs / AetherProgress.cs
│   ├── AetherTextField.cs（含 AetherTextInputBase）/ AetherTextArea.cs / AetherSelect.cs
│   └── AetherTabs.cs（含 AetherTabItem）/ AetherList.cs / AetherListItem.cs
├── Tests/Editor/
│   ├── AetherUI.Tests.Editor.asmdef      仅 Editor 程序集，引用 AetherUI.Core + AetherUI.Components，不依赖 Test Framework 包
│   ├── MiniJson.cs                       测试用最小 JSON 读取器
│   ├── AetherCoreTestRunner.cs           Core ExecuteMethod 入口与全部断言
│   ├── AetherComponentsTestRunner.cs     UI Toolkit 组件/焦点高光/降级/覆盖断言
│   └── AetherAllTestRunner.cs            组合入口：依次运行 Core 与 Components
└── tools/
    ├── verify-unity.sh                  本地 bash：安全引号同步、远端批处理、回收日志、清理临时目录
    ├── run-verify.ps1                   远端 PowerShell：调用 Tuanjie -batchmode -nographics
    └── README.md                        本说明
```

## 核心 API

### AetherTokens / AetherColor / AetherPalette

- `AetherTokens` 暴露 `foundations/tokens.json` 的对应值：`DesignLanguageName = "Aether Mist"`、`DesignLanguageVersion = "0.1.0"`、`LibraryVersion = "0.1.0"`、`DesignLanguageTag = "language/v0.1.0"`；默认值 light / default / comfortable / frosted / mica / default / container off；圆角 8/12/16/24 与 subtle 10/6/3、none 0；间距 4/8/12/16/24/32/48；密度 compact 36/16、comfortable 40/24、spacious 44/32；排版 6 角色（display 40/52/700、pageTitle 28/38/650、sectionTitle 20/28/650、body 16/26/400、control 14/20/500、caption 12/18/400）；动效 fast 140ms / slow 220ms / reduced 0 / ease `[0.2, 0.8, 0.2, 1]` / press scale 0.98、duration 80ms、releaseEase `[0.22, 1.4, 0.42, 1]` / dynamic enter 220ms、exit 140ms、enterEase `[0.2, 0.8, 0.2, 1]`、exitEase `[0.4, 0, 1, 1]`、rise 8、scale 0.96；明暗语义色、高光、阴影、光照、环境洗色、controlGlass、嵌套层、材质与减少透明度的回退值。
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

### 首批组件

`AetherCard`（ContainerMode，panel 圆角，可选标题与染色）、`AetherButton`（Primary/Secondary/Danger/Ghost/Soft/Icon，hover/pressed/focus/disabled，按压缩放 0.98 与回弹）、`AetherBadge`（Neutral/Success/Warning/Danger）、`AetherAlert`（Info/Success/Warning/Danger，标题/多行/状态点）、`AetherSwitch`、`AetherCheckbox`（含半选）、`AetherRadio` / `AetherRadioGroup`（互斥组）、`AetherSlider`（Min/Max/Step/Value、拖动与键盘、拇指 1.1 按压）、`AetherProgress`（0..1，slow 过渡）、`AetherTextField`（单行胶囊 default/subtle/none、非法/只读/禁用/占位）、`AetherTextArea`（多行 control 圆角）、`AetherSelect`（占位/禁用选项/开合/同树绝对定位下拉菜单）、`AetherTabs` / `AetherTabItem`（ContainerMode 标签栏 + 可选内容宿主）、`AetherList` / `AetherListItem`（ContainerMode 列表 + 选中/悬停/禁用项）。容器开关仅作用于 `AetherCard`、`AetherTabs` 标签栏、`AetherList`（默认 OFF、局部覆盖优先、不继承、不改变表面/透明/圆角/色卡）；其余控件与下拉菜单保持自身表面。

用法示例见 `platforms/unity/README.md`。组件均为纯 C# 构建 `VisualElement`，输入框/文本域包装 Unity 内置 `TextField` 保留原生输入/选区/IME；`AetherSelect` 菜单为同树绝对定位子元素。无障碍提供 `focusable`/`tabIndex`/文本与 `AccessibleName`/`AccessibleDescription`；Unity 2022.3 UI Toolkit 的读屏节点接入由宿主完成，高对比/减少动效/减少透明度由宿主通过 `AetherTheme.With...` 显式传入。首批未实现 Dialog/Toast/Menu/Table/CodeCard/Chart/Skeleton/Spinner/布局外壳/Drawer/内容表面组件/Spatial 2D。

## 验证链路

脚本把下列内容暂存到本地临时目录并整体 `scp` 到远端 `D:\tmp\aether-unity-<id>`（不写入 `C:\Users\...` 家目录）：

- `project/Packages/com.askaeth.aether-ui/`：`package.json`、`Runtime/`、`Tests/`（embedded package）
- `project/Assets/AetherUITestData/tokens.json`：从 `foundations/tokens.json` 复制，供 Editor 测试逐项对照
- `project/ProjectSettings/ProjectVersion.txt` 与仅启用内置 `com.unity.modules.uielements` 的 `project/Packages/manifest.json`（包 `dependencies` 仍为空）
- `run-verify.ps1`：远端 PowerShell 入口（接收 `-Method`）

远端执行（默认 `AETHER_UNITY_METHOD=Aether.UI.Tests.AetherAllTestRunner.Run`，顺序运行 Core 与 Components；可用环境变量覆盖为 `Aether.UI.Tests.AetherCoreTestRunner.Run` 或 `Aether.UI.Tests.AetherComponentsTestRunner.Run`）：

```powershell
D:\TuanjieEditor\Tuanjie.exe -batchmode -nographics -projectPath D:\tmp\aether-unity-<id>\project `
  -executeMethod Aether.UI.Tests.AetherAllTestRunner.Run -quit -logFile D:\tmp\aether-unity-<id>\unity.log
```

通过 ssh 调用 PowerShell 时仅传递不含空格/特殊字符的路径并用单引号包裹参数，避免二次解析；运行结束后脚本在 `trap` 中清理远端临时目录（无论成功或失败），可选 `AETHER_UNITY_KEEP_LOG=<path>` 保留本地日志。

### 运行

```bash
# 默认：host=ml、D:\TuanjieEditor\Tuanjie.exe、远端根 D:\tmp、Core + Components 组合入口
platforms/unity/tools/verify-unity.sh

# 只运行组件测试或核心测试
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherComponentsTestRunner.Run platforms/unity/tools/verify-unity.sh
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherCoreTestRunner.Run platforms/unity/tools/verify-unity.sh

# 需要保留日志供排查时
AETHER_UNITY_KEEP_LOG=.tmp/unity-verify.log platforms/unity/tools/verify-unity.sh

# 自定义主机/编辑器路径/版本
AETHER_UNITY_HOST=ml \
AETHER_TUANJIE_WIN='D:\TuanjieEditor\Tuanjie.exe' \
AETHER_UNITY_REMOTE_BASE='D:\tmp' \
platforms/unity/tools/verify-unity.sh
```

成功时日志逐个输出各套件的 `PASSED (N checks)`（Core 与 Components 各一行），失败时输出 `FAILED (...)` 与逐项 `FAIL:` 明细并以非零退出码结束。脚本要求 `ssh` / `scp` 可免密访问目标主机，且远端主机存在 Tuanjie/Unity 2022.3 与有效许可证。

本次实测：`ml` 主机 Tuanjie `2022.3.62t20_cb1d03ff0a43`（`D:\TuanjieEditor\Tuanjie.exe`）批处理导入并运行 `Aether.UI.Tests.AetherAllTestRunner.Run`，日志输出 Core `PASSED (4422 checks)` 与 Components `PASSED (958 checks)`（共 5380 checks）；运行结束后远端 `D:\tmp\aether-unity-<id>` 已清理。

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
