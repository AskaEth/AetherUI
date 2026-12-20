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
├── tokens_test.go         tokens.json 对齐校验 + SurfaceResolver / 缓动测试
├── render_test.go         颜色工具、渲染像素断言、控件状态与覆盖行为测试
└── cmd/showcase/main.go   示例展示图导出（PNG 写到参数路径或 stdout）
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
| `density` | `Density` | compact 36/16，comfortable 40/24，spacious 44/32（控件高/卡片内边距） |
| `spacing` | `Spacing` | 4/8/12/16/24/32/48 |
| `typography` | `TypographyRole`、`FontCandidates` | display/pageTitle/sectionTitle/body/control/caption 的字号、行高、字重 |
| `motion` | `Motion*`、`Ease`、`ReleaseEase` | fast 140ms、slow 220ms、reduced 0、ease `[.2,.8,.2,1]`、按压 scale .98 / 80ms / releaseEase `[.22,1.4,.42,1]` |
| `themes.*.highlight`、`lighting` | `HighlightColor`、`HighlightOpacity`、`HighlightEnd`、`PaintHighlight` | 左上受光线性渐隐至 56%，浅色 18% 白 / 深色 4% `#e6eaff` |
| `ambient` | `Ambient*`、`TintPair`、`PaintAmbientBackground` | 雾蓝+浅粉洗色，`tintPairs` mist→peach、iris→iris、peach→peach、mint→mint |
| `themes.*.shadow`、`shadowFloat`、`shadowDirectional` | `ShadowSpec`、`Shadows`、`ShadowsFloat`、`ShadowDirectional` | 卡片双层次投影、浮起投影、按钮/控件单向柔影（`x/y` 右下偏移） |
| `controlGlass` | `ControlGlass*`、`ActionInk`、`DangerInk`、`TrackInk` | 开关轨道/操作墨色与不透明度 |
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

## 绘制核心说明

- 全部绘制基于 `image`、`image/draw`、`image/color`、`image/png` 标准库，无第三方字体或图形库。
- 圆角通过抗锯齿 SDF 蒙版 + `draw.DrawMask` 合成；柔影按 `ShadowSpec` 多层扩展圆角矩形叠加，只向右下外扩；玻璃面先铺基础填充，再叠加 115° 三停靠 wash 渐变与左上角高光；不绘制实线边框与内阴影。
- Go 标准库不含字体光栅器，文本使用内置 5×7 位图字体（ASCII，小写映射为大写）；非 ASCII 字符渲染为占位方框，仅保证布局稳定。展示示例因此采用英文文本，中文说明见本 README。
- 标准库无法对背景做真实高斯模糊，`BlurRadius` 作为逻辑参考值保留；宿主可选择开启 `WithBackdropBlurAvailable(true)` 将半透明填充静态叠加到自绘环境背景上，库默认采用实色无障碍回退。
