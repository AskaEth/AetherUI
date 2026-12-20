# Aether UI · Go 基础包

Aether UI 的第三个语言/平台包：Go 1.27 + 仅标准库，**零外部依赖**，模块
`github.com/AskaEth/AetherUI/platforms/go`，包名 `aetherui`。对应设计语言
**Aether Mist v0.1.0**，本包版本 `0.1.0`。

- 共享语义来自 `foundations/tokens.json` 与 `docs/design-language.md`；本包独立实现，不导入 Web/JVM 运行时。
- 所有数值在 Go 常量中标注 token 来源路径；`tokens_test.go` 直接读取 `../../foundations/tokens.json` 逐项校验对齐（260 个色卡色值、双主题、阴影、表面、透明档、圆角、密度、排版、动效等）。
- 视觉铁律：柔彩磨砂、无实线边框、无内阴影、单向柔影（右下偏移）、左上受光；表面四档 `solid/mica/frosted/ultra`，透明档 `mica/frosted/ultra` 及无障碍实色回退，圆角三档 `default/subtle/none`，密度三档，五套色卡双主题，状态过渡缓动。

## 文件结构

```text
platforms/go/
├── go.mod                 零依赖单模块（go 1.27）
├── .gitignore             忽略 build/、*.png 等构建产物
├── README.md
├── tokens.go              共享设计值常量与枚举（主题/色卡/色角色/表面/透明/圆角/密度/排版/动效/阴影）
├── palette_data.go        五套色卡 × 双主题 × 26 色角色色值表（由 tokens.json 生成）
├── palette.go             色卡语义解析 PaletteColor / Palette
├── theme.go               Theme 不可变配置与独立外观轴、局部覆盖
├── color.go               ParseHex / WithAlpha / Mix / CompositeOver / 相对亮度 / 对比度
├── surface.go             SurfaceStyle + ResolveSurface（表面模式 × 透明档 × 无障碍回退）
├── easing.go              三次贝塞尔求值（motion.ease / press.releaseEase）
├── painter.go             基于 image/draw 的玻璃绘制核心：圆角蒙版、单向柔影、115° 洗色、左上高光、焦点环、环境背景
├── font.go                内置 5×7 位图字体（ASCII；非 ASCII 回退占位方框）
├── components.go          Component 基类（局部 surface/transparency/radius 覆盖）与控件
│                          GlassCard / AetherButton / AetherBadge / AetherSwitch / AetherLabel
├── controls.go            交互控件绘制与状态：AetherCheckbox / AetherCheck、AetherRadio
│                          (+AetherRadioGroup)、AetherSlider、AetherProgress、AetherAlert、AetherTabs
├── tokens_test.go         tokens.json 对齐校验 + SurfaceResolver / 缓动 / 控件尺寸 token 校验
├── render_test.go         颜色工具、渲染像素断言、控件状态、局部覆盖与半透明回退测试
└── cmd/showcase/main.go   示例展示图导出（PNG 写到参数路径或 stdout，含交互控件展示）
```

## 快速开始

```go
import aetherui "github.com/AskaEth/AetherUI/platforms/go"

theme := aetherui.DefaultTheme().
    WithThemeMode(aetherui.ThemeDark).
    WithPaletteName(aetherui.PaletteIce).
    WithDensity(aetherui.DensityComfortable).
    WithSurfaceMode(aetherui.SurfaceFrosted).
    WithTransparencyLevel(aetherui.TransparencyMica).
    WithBackdropBlurAvailable(true) // 可选：宿主提供静态背景透出近似

card := aetherui.NewGlassCard(theme)
card.Rect = aetherui.Rect{X: 0, Y: 0, W: 420, H: 280}
card.Draw(img)

btn := aetherui.NewButton(theme, "Start", aetherui.ButtonPrimary)
mode := aetherui.SurfaceMica
btn.SetSurfaceModeOverride(&mode) // 局部 surface / transparency / radius 覆盖优先于主题
w, h := btn.PreferredSize()
btn.Rect = aetherui.Rect{X: 0, Y: 0, W: w, H: h}
btn.Draw(img)

check := aetherui.NewCheckbox(theme, "Remember", true)
cw, ch := check.PreferredSize()
check.Rect = aetherui.Rect{X: 0, Y: 0, W: cw, H: ch}
check.Draw(img)

slider := aetherui.NewSlider(theme, 0, 100, 70)
sw, sh := slider.PreferredSize()
slider.Rect = aetherui.Rect{X: 0, Y: 0, W: sw, H: sh}
slider.Draw(img)

tabs := aetherui.NewTabs(theme)
tabs.AddTab("Overview")
tabs.AddTab("Settings")
tw, th := tabs.PreferredSize()
tabs.Rect = aetherui.Rect{X: 0, Y: 0, W: tw, H: th}
tabs.Draw(img)
```

### 运行测试与静态检查

```bash
cd platforms/go
go vet ./...
go test ./...
```

测试要求工作树内存在 `../../foundations/tokens.json`（即仓库根目录的 `foundations/tokens.json`）。

### 导出展示 PNG

```bash
cd platforms/go
go run ./cmd/showcase --out build/showcase.png          # 导出到参数路径
go run ./cmd/showcase --out - > showcase.png            # 写到 stdout
go run ./cmd/showcase --dark --palette ice --fallback build/showcase-dark.png
```

- 默认开启静态半透明近似（`WithBackdropBlurAvailable(true)`），`--fallback` 使用库默认的实色回退。
- 产物路径已在 `.gitignore` 中忽略，不提交入库。

## tokens.json → Go 映射

| tokens.json / 共享语义 | Go 映射 | 说明 |
| --- | --- | --- |
| `defaults` | `DefaultTheme()`、`Theme` 字段 | 默认 light / default / comfortable / frosted / mica / default |
| `themes.*.color`、`palettes.*` | `ThemeMode`、`PaletteName`、`ColorRole`、`PaletteColor` | 5 色卡 × 2 主题 × 26 色角色，含 `actionTint` 与 4 个数据色；未知色卡回退 `default` |
| `surfaceModes.modes` | `SurfaceMode` | `solid/mica/frosted/ultra` 的浅/深填充不透明度（1/1、.84/.88、.40/.52、.18/.30）、模糊参考（0/10/20/28）、`controlOpacity`（action/status：1/1、.92、.86、.82） |
| `surfaceModes.nestedLayers` | `NestedMaxDepth`、`NestedTint`、`NestedMix`、`GlassCard.NestingDepth` | 最多 3 层：Mist/Iris/Peach 混合 12%/18%/22%，每层按模式步长提升不透明度；显式局部 surface 覆盖时跳过自动分层 |
| `transparencyLevels` | `TransparencyLevel` | `mica/frosted/ultra` 的 soft/frosted/glass 填充、action/status/track 状态面、wash 洗色与遮罩不透明度 |
| `reducedTransparency` | `TransparencyReduced`、`Theme.WithReducedTransparency(true)` | 强制实色、模糊 0，保留面内染色与状态反馈，优先于局部覆盖 |
| `radius`、`radiusModes` | `RadiusSM/MD/LG/XL`、`RadiusMode`、`RadiusShape` | panel/control/micro：default 24/12/8，subtle 10/6/3，none 0 |
| `density` | `Density` | compact 36/16，comfortable 40/24，spacious 44/32（控件高/卡片内边距）；滑块/标签页高度随控件高变化 |
| `spacing` | `Spacing` | 4/8/12/16/24/32/48；复选框/单选标签间距 8、提示条 48/12/16、标签页 4/12/48、滑块/进度条默认宽 240（`spacing[6] × 5`），对齐校验见 `tokens_test.go` |
| `typography` | `TypographyRole`、`FontCandidates` | display/pageTitle/sectionTitle/body/control/caption 的字号、行高、字重 |
| `motion` | `Motion*`、`Ease`、`ReleaseEase` | fast 140ms、slow 220ms、reduced 0、ease `[.2,.8,.2,1]`、按压 scale .98 / 80ms / releaseEase `[.22,1.4,.42,1]` |
| `themes.*.highlight`、`lighting` | `HighlightColor`、`HighlightOpacity`、`HighlightEnd`、`PaintHighlight` | 左上受光线性渐隐至 56%，浅色 18% 白 / 深色 4% `#e6eaff` |
| `ambient` | `Ambient*`、`TintPair`、`PaintAmbientBackground` | 雾蓝+浅粉洗色，`tintPairs` mist→peach、iris→iris、peach→peach、mint→mint |
| `themes.*.shadow`、`shadowFloat`、`shadowDirectional` | `ShadowSpec`、`Shadows`、`ShadowsFloat`、`ShadowDirectional` | 卡片双层次投影、浮起投影、按钮/控件单向柔影（`x/y` 右下偏移） |
| `controlGlass` | `ControlGlass*`、`ActionInk`、`DangerInk`、`TrackInk` | 开关轨道/操作墨色与不透明度；复选框、单选、滑块、进度条复用 `trackInk` / `actionInk` 与透明度档 `track` / `action` 不透明度 |
| `paletteApi` | `PaletteNameFromKey` | 未知值回退 `default`，主题与色卡独立 |

## 表面解析规则（`ResolveSurface`）

- 半透明需要同时满足：`BackdropBlurAvailable`、未开启 `ReducedTransparency`、透明档不是 `reduced`、表面模式不是 `solid`。
- 不满足时回退为实色（fill 1、blur 0、action/status/soft/track 均为 1），保留面内 wash 染色与状态反馈；`reduced` 档使用 `mica` 洗色参数，与 JVM 实现一致。
- 语义操作/状态面使用 `max(mode.controlOpacity, level.stateOpacity)` 保证可读性，上限 1。
- 局部 `SurfaceOverride` / `TransparencyOverride` / `RadiusOverride` 优先于主题，置 `nil` 恢复跟随主题。

## 控件与状态

- `GlassCard`：玻璃卡片/面板，支持 `Tint`/`Pair` 染色、`Elevated` 浮起阴影、`NestingDepth` 嵌套分层（0..3）。
- `AetherButton`：`ButtonPrimary` / `ButtonSecondary` / `ButtonDanger`，支持 `Hovered`、`Pressed`、`Disabled`、`ShowFocusRing`、`PressScale`（0.98）与 `Press()`/`Release()`。
- `AetherBadge`：`BadgeNeutral` / `BadgeSuccess` / `BadgeWarning` / `BadgeDanger`，微圆角与柔和状态底色。
- `AetherSwitch`：`Checked`、`KnobProgress`（0..1）、`Hovered`、`Disabled`、`ShowFocusRing`，轨道与滑块颜色随进度混合。
- `AetherLabel`：按 `TypographyRole` 与语义色角色绘制文本，`Bold` 可加粗。
- `AetherCheckbox` / `AetherCheck`：20px 复选框 + 可选标签；`Checked` / `Indeterminate` / `CheckProgress` 控制 `trackInk` 到主色（半透明档 `controlGlass.actionInk`）填充与 `onPrimary` 勾线/半选横线；支持 `Hovered`、`Pressed`、`Disabled`、`ShowFocusRing`，`Toggle()`/`Check()`/`Uncheck()`/`Press()`/`Release()`；圆角走 MICRO 桶（8/3/0），`Disabled` 整体 55% 并忽略 `Toggle`/`Press`。
- `AetherRadio` / `AetherRadioGroup`：20px 单选控件 + 可选标签；默认/Subtle 为圆形、`none` 直角；`Selected` / `SelectionProgress` 驱动 `onPrimary` 8px 内点缩放；支持 `Hovered`、`Pressed`、`Disabled`、`ShowFocusRing`；`AetherRadioGroup.Add` / `Select` / `Selected` 保证互斥选中。
- `AetherSlider`：透明容器（不放填充/阴影）+ 6px 轨道 + 14×18 拇指；`Min`/`Max`/`Step`/`Value` 支持裁剪与步进取整，`DisplayedFraction` 驱动渲染进度；轨道未播放段用 `trackInk`，已播放段与拇指用主色及 `trackOpacity`/`actionOpacity`；`Press()` 将拇指放大 1.1（减少动效保持 1），`Release()` 复位；提供 `SetValue`/`SetRange`/`SetStep`/`Adjust`/`Increment`/`Decrement`/`PageUp`/`PageDown`/`Home`/`End`，支持 `Hovered`、`Disabled`、`ShowFocusRing`。
- `AetherProgress`：8px 进度条，轨道 `trackInk`、已播放主色；`Value`/`DisplayedValue` 裁剪到 0..1，圆角取 MICRO 桶并封顶半高，支持 `Disabled` 与局部覆盖。
- `AetherAlert`：`AlertInfo` / `AlertSuccess` / `AlertWarning` / `AlertDanger` 四档提示条，使用 `surface` 或 `successSoft`/`warningSoft`/`dangerSoft` 柔色底、对应语义文字色与前置状态圆点；支持可选 `Title`、`Text` 内 `\n` 多行、最小 48px 高、12/16px 内边距、控制圆角与单向柔影；无边框、无内阴影。
- `AetherTabs`：柔彩磨砂标签栏（`density.controlHeight` 高、CONTROL 圆角、4px 内边距与间距、12px 标签内边距、最小 48px 宽）；选中标签抬高柔影面并绘制主色 18×3 短下划线，`SelectionProgress` 驱动缩放 0.94→1 与下划线 0.35→1；支持 `HoverIndex`、`PressedIndex`、`Disabled`、`ShowFocusRing`、`MoveSelection`（循环）、`SelectFirst`/`SelectLast`、`TabIndexAt`；标签内容面板由宿主根据 `SelectedIndex` 自行绘制。
- 以上新控件均内嵌 `Component`，`SetSurfaceModeOverride` / `SetTransparencyOverride` / `SetRadiusModeOverride` 局部覆盖优先于主题，置 `nil` 恢复跟随；重复使用现有 painter/font/Palette/Density/Motion 值，不绘制实线边框与内阴影。

## 绘制核心说明

- 全部绘制基于 `image`、`image/draw`、`image/color`、`image/png` 标准库，无第三方字体或图形库。
- 圆角通过抗锯齿 SDF 蒙版 + `draw.DrawMask` 合成；柔影按 `ShadowSpec` 多层扩展圆角矩形叠加，只向右下外扩；玻璃面先铺基础填充，再叠加 115° 三停靠 wash 渐变与左上角高光；不绘制实线边框与内阴影。
- Go 标准库不含字体光栅器，文本使用内置 5×7 位图字体（ASCII，小写映射为大写）；非 ASCII 字符渲染为占位方框，仅保证布局稳定。展示示例因此采用英文文本，中文说明见本 README。
- 标准库无法对背景做真实高斯模糊，`BlurRadius` 作为逻辑参考值保留；宿主可选择开启 `WithBackdropBlurAvailable(true)` 将半透明填充静态叠加到自绘环境背景上，库默认采用实色无障碍回退。

## 已知限制

- **无事件循环与动画计时器**：Go 包是即时绘制库，不包含鼠标/键盘事件分发、焦点遍历或计时器。`AetherButton` 的 0.98 按压缩放，以及新控件的 `CheckProgress`、`SelectionProgress`、`DisplayedFraction`、`DisplayedValue`、`ThumbScale` 均为可写状态；宿主可结合 `Ease` / `ReleaseEase` / `Motion*Ms` 与 `ReducedMotion` 自行驱动过渡。`Toggle` / `Select` / `Press` / `Release` / `MoveSelection` 等辅助方法只做确定性的状态切换。
- **标签页不内嵌内容面板**：`AetherTabs` 绘制标签栏，不持有子组件树；宿主读取 `SelectedIndex` / `SelectedLabel()` 后自行绘制对应内容面板与布局。
- **提示条为静态状态横幅**：`AetherAlert` 不定义 `Disabled` / 焦点交互状态，仅提供四档语义色调、标题与多行文本。
- **位图字体**：内置 5×7 字体仅覆盖 ASCII（小写映射为大写），非 ASCII 渲染为占位方框；文本宽度以 `MeasureText` 为准，未实现自动换行（`AetherAlert` 需显式使用 `\n`）。
- **无真实模糊与背景采样**：半透明档仅在宿主开启 `WithBackdropBlurAvailable(true)` 时近似静态透出；不是真实高斯模糊，也不保证与 Web/JVM 逐像素一致。
