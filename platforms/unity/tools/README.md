# Aether UI · Unity 0.1.0 核心包与验证说明

Aether UI 的 Unity 核心层：UPM 包 `com.askaeth.aether-ui`（版本 `0.1.0`，Unity `2022.3`，对应设计语言 `language/v0.1.0`），零外部依赖，命名空间 `Aether.UI`，程序集 `AetherUI.Core`。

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
├── Tests/Editor/
│   ├── AetherUI.Tests.Editor.asmdef      仅 Editor 程序集，引用 AetherUI.Core，不依赖 Test Framework 包
│   ├── MiniJson.cs                       测试用最小 JSON 读取器
│   └── AetherCoreTestRunner.cs           ExecuteMethod 入口与全部断言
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

## 验证链路

脚本把下列内容暂存到本地临时目录并整体 `scp` 到远端 `D:\tmp\aether-unity-<id>`（不写入 `C:\Users\...` 家目录）：

- `project/Packages/com.askaeth.aether-ui/`：`package.json`、`Runtime/`、`Tests/`（embedded package）
- `project/Assets/AetherUITestData/tokens.json`：从 `foundations/tokens.json` 复制，供 Editor 测试逐项对照
- `project/ProjectSettings/ProjectVersion.txt` 与空依赖 `project/Packages/manifest.json`
- `run-verify.ps1`：远端 PowerShell 入口

远端执行：

```powershell
D:\TuanjieEditor\Tuanjie.exe -batchmode -nographics -projectPath D:\tmp\aether-unity-<id>\project `
  -executeMethod Aether.UI.Tests.AetherCoreTestRunner.Run -quit -logFile D:\tmp\aether-unity-<id>\unity.log
```

通过 ssh 调用 PowerShell 时仅传递不含空格/特殊字符的路径并用单引号包裹参数，避免二次解析；运行结束后脚本在 `trap` 中清理远端临时目录（无论成功或失败），可选 `AETHER_UNITY_KEEP_LOG=<path>` 保留本地日志。

### 运行

```bash
# 默认使用 host=ml、D:\TuanjieEditor\Tuanjie.exe、远端根 D:\tmp
platforms/unity/tools/verify-unity.sh

# 需要保留日志供排查时
AETHER_UNITY_KEEP_LOG=.tmp/unity-verify.log platforms/unity/tools/verify-unity.sh

# 自定义主机/编辑器路径/版本
AETHER_UNITY_HOST=ml \
AETHER_TUANJIE_WIN='D:\TuanjieEditor\Tuanjie.exe' \
AETHER_UNITY_REMOTE_BASE='D:\tmp' \
platforms/unity/tools/verify-unity.sh
```

成功时日志输出 `PASSED (N checks)`，失败时输出 `FAILED (...)` 与逐项 `FAIL:` 明细并以非零退出码结束。脚本要求 `ssh` / `scp` 可免密访问目标主机，且远端主机存在 Tuanjie/Unity 2022.3 与有效许可证。

本次实测：`ml` 主机 Tuanjie `2022.3.62t20_cb1d03ff0a43`（`D:\TuanjieEditor\Tuanjie.exe`）批处理导入并运行 `Aether.UI.Tests.AetherCoreTestRunner.Run`，日志输出 `PASSED (4422 checks)`；运行结束后远端 `D:\tmp\aether-unity-<id>` 已清理。

## 测试覆盖（`AetherCoreTestRunner`）

- `foundations/tokens.json` 元信息、默认值、明暗主题 25×2 语义色、高光、阴影、填充不透明度、光照、环境、controlGlass、材质、嵌套层与减少透明度回退值。
- 5 色卡 × 2 明暗 × 26 色角色 = 260 色值逐一与 JSON 比对（hex、`UnityEngine.Color` 通道、绑定实例），并覆盖代表性色值、色卡键回退与主题/色卡独立性。
- 主题行为：明暗语义色、色卡切换保持明暗、色卡独立、局部颜色覆盖优先级（`AetherOverrides` > 主题本地覆盖 > 色卡）、各轴互不改写、不可变拷贝。
- 圆角三档 × panel/control/micro 九组合与局部覆盖；密度、间距、排版字体与六个角色。
- surface `solid/mica/frosted/ultra` × transparency `mica/frosted/ultra` × light/dark 完整矩阵（24 组合逐字段校验），以及 reducedTransparency 标记、`TransparencyLevel.Reduced`、高对比、无背景采样实色回退与模糊/回退标志。
- `ContainerMode` ON/OFF、默认 OFF、局部覆盖优先级，以及容器开关不改变表面解析结果。
- 动效 token 与 `motion.dynamic`（enter 220 / exit 140 / enterEase / exitEase / rise 8 / scale .96）、减少动效时长与曲线、三次贝塞尔端点/单调性/回弹。
- `AetherColor` 解析/转换/混色/合成/对比度基础工具。
