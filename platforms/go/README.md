# Aether UI · Go 基础包

Aether UI 的第三个语言/平台包：Go 1.27 + 仅标准库，**零外部依赖**，模块
`github.com/AskaEth/AetherUI/platforms/go`，包名 `aetherui`。对应设计语言
**Aether Mist v0.1.0**，本包版本 `0.1.0`。

- 共享语义来自 `foundations/tokens.json` 与 `docs/design-language.md`；本包独立实现，不导入 Web/JVM 运行时。
- 所有数值在 Go 常量中标注 token 来源路径；`tokens_test.go` 直接读取 `../../foundations/tokens.json` 逐项校验对齐（260 个色卡色值、双主题、阴影、表面、透明档、圆角、密度、排版、动效等）。
- 视觉铁律：柔彩磨砂、无实线边框、无内阴影、单向柔影（右下偏移）、左上受光；表面四档 `solid/mica/frosted/ultra`，透明档 `mica/frosted/ultra` 及无障碍实色回退，圆角三档 `default/subtle/none`，密度三档，五套色卡双主题，状态过渡缓动。
- 容器表面开关 `ContainerMode` 对齐 Web `data-ae-container`：默认 `ContainerOff`，只控制容器外壳（背景/洗色/模糊/阴影）是否绘制，不影响表面/透明/圆角取值与回退；浮层与控件保持自身表面。容器范围包括 `GlassCard`、`AetherTabs` 标签栏、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherTable`（表头与行填充同步透明）以及 `AetherCodeCard` / `AetherChart`（标题、徽标、复制、代码/图表内容保留）、`AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader` / `AetherContentPanel` / `AetherDrawer` 与 `AetherPathListEditor`（控件、标题、行与空/错误状态保留，内部行不叠加模糊）。

## 文件结构

```text
platforms/go/
├── go.mod                 零依赖单模块（go 1.27）
├── .gitignore             忽略 build/、*.png 等构建产物
├── README.md
├── tokens.go              共享设计值常量与枚举（主题/色卡/色角色/表面/透明/圆角/容器开关/密度/排版/动效/阴影）
├── palette_data.go        五套色卡 × 双主题 × 26 色角色色值表（由 tokens.json 生成）
├── palette.go             色卡语义解析 PaletteColor / Palette
├── theme.go               Theme 不可变配置与独立外观轴（含 ContainerMode）、局部覆盖与回退
├── color.go               ParseHex / WithAlpha / Mix / CompositeOver / 相对亮度 / 对比度
├── surface.go             SurfaceStyle + ResolveSurface（表面模式 × 透明档 × 无障碍回退）
├── easing.go              三次贝塞尔求值（motion.ease / press.releaseEase）
├── painter.go             基于 image/draw 的玻璃绘制核心：圆角蒙版、单向柔影、115° 洗色、左上高光、左下角 L 形焦点高光、环境背景
├── font.go                内置 5×7 位图字体（ASCII；非 ASCII 回退占位方框）与按像素宽度折行
├── components.go          Component 基类（局部 surface/transparency/radius/container 覆盖）与控件
│                          GlassCard / AetherButton / AetherBadge / AetherSwitch / AetherLabel
├── layout.go              布局外壳：AetherLayoutShell 共享底座与 LayoutChild，
│                          AetherTopbar / AetherBottombar / AetherSidebar
├── menu.go                浮层菜单：AetherMenu / MenuItem（最小宽/行高/最大高、悬停/焦点/选中/禁用，自身表面）
├── table.go               数据表格：AetherTable / TableColumn / TableRow（表头/斑马/悬停/选中/空状态/圆角）
├── codecard.go            代码卡片：AetherCodeCard（标题/语言/元信息/行号/分隔线/条纹/换行与横向滚动/复制状态）
├── chart.go               图表：AetherChart / ChartType / ChartSeries（line/area/bar/sparkline、最多 4 序列、缺测断线、网格/轴/图例/摘要）
├── content.go             内容组件：AetherEmptyState（图标/标题/描述/操作按钮）、AetherStat（标签/数值/趋势/元信息/底部）、
│                          AetherSummary（标题/说明/键值行/元信息/语义状态）与 StatusTone / EmptyStateIcon
├── patheditor.go          路径列表编辑器：AetherPathListEditor（新增/行内编辑/移除、错误/空状态/禁用、主机驱动过渡进度）
├── detail.go              详情页头：AetherDetailHeader（折面棱镜/可选 image.Image 封面、Eyebrow/Title/Description、Meta 行、操作按钮形状、宽/窄叠排）
├── contentpanel.go        内容面板：AetherContentPanel / ContentAlign（标题/正文/操作区、左中右对齐、自动折行与对齐操作行）
├── drawer.go              侧边抽屉：AetherDrawer / DrawerSide（左右侧、标题/折行正文/页脚操作、OpenProgress 位移与透明度、局部覆盖与关闭按钮）
├── skeleton.go            加载骨架：AetherSkeleton / SkeletonKind（text/block/circle、宿主驱动 ShimmerProgress、减少动效静态回退）
├── spinner.go             加载指示器：AetherSpinner / SpinnerVariant（orbit/prism/fold/echo、Angle/Progress 状态、减少动效静态轮廓）
├── controls.go            交互控件绘制与状态：AetherCheckbox / AetherCheck、AetherRadio
│                          (+AetherRadioGroup)、AetherSlider、AetherProgress、AetherAlert、AetherTabs
├── orientation.go         排列方向：Orientation（horizontal 默认 / vertical）、AetherTabs 方向
│                          键盘辅助、AetherFieldGroup（复选/单选/开关横向换行或竖向堆叠）
├── inputs.go              输入控件绘制与状态：AetherTextField、AetherTextArea、AetherSelect
│                          (+SelectOption，闭合框与 DrawMenu 浮层列表、键盘高亮辅助)
├── overlays.go            浮层控件绘制与状态：AetherDialog（遮罩/面板/操作区）、
│                          AetherToast（四档语义、过渡与定时进度状态）
├── tokens_test.go         tokens.json 对齐校验 + SurfaceResolver / 缓动 / 控件尺寸 token 校验（含内容组件、代码卡片、图表、详情头、内容面板、抽屉、骨架与加载指示器指标）
├── render_test.go         颜色工具、渲染像素断言、控件状态、局部覆盖、布局外壳/Menu/Table/CodeCard/Chart/内容组件/路径编辑器/详情头/内容面板/抽屉/骨架/加载指示器与半透明回退测试
└── cmd/showcase/main.go   示例展示图导出（PNG 写到参数路径或 stdout，含交互控件、布局外壳、菜单、表格、代码卡片、图表、内容/路径编辑器、详情头/内容面板、抽屉、骨架与加载指示器展示）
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
    WithBackdropBlurAvailable(true). // 可选：宿主提供静态背景透出近似
    WithContainerMode(aetherui.ContainerOn) // 容器表面默认 ContainerOff

card := aetherui.NewGlassCard(theme)
card.Rect = aetherui.Rect{X: 0, Y: 0, W: 420, H: 280}
card.Draw(img)

on := aetherui.ContainerOn
offCard := aetherui.NewGlassCard(theme)
offCard.SetContainerModeOverride(&on) // 局部 on/off 覆盖优先于主题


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

top := aetherui.NewTopbar(theme) // 同样提供 NewBottombar / NewSidebar
top.AddChild("AETHER", 0, 0)     // 0 宽高表示按标签/密度计算默认尺寸
top.AddChild("SETTINGS", 0, 0)
tw, th = top.PreferredSize()
top.Rect = aetherui.Rect{X: 0, Y: 0, W: tw, H: th}
top.Draw(img)                    // 默认 ContainerOff 只画子项，局部 on 才绘制外壳
```

高级控件示例（浮层与控件保持自身表面，不受 `ContainerMode` 影响）：

```go
field := aetherui.NewTextField(theme, "Email")
field.Rect = aetherui.Rect{X: 0, Y: 0, W: 240, H: 56}
field.Draw(img)

area := aetherui.NewTextArea(theme, "Notes")
area.Text = "Line one\nLine two"
area.Rect = aetherui.Rect{X: 260, Y: 0, W: 300, H: 116}
area.Draw(img)

sel := aetherui.NewSelect(theme, "Choose")
sel.AddOption("Alpha")
sel.AddOption("Beta")
sel.SelectIndex(1)
sel.Rect = aetherui.Rect{X: 0, Y: 72, W: 240, H: 56}
sel.Draw(img)            // 闭合框 + 箭头
sel.SetOpen(true)
mw, mh := sel.MenuPreferredSize()
sel.MenuRect = aetherui.Rect{X: 0, Y: 128, W: mw, H: mh}
sel.DrawMenu(img)        // 由宿主定位的浮层列表

dialog := aetherui.NewDialog(theme, "Confirm", "Apply changes?")
dialog.AddAction("Cancel")
dialog.AddAction("Apply")
dialog.Rect = aetherui.Rect{X: 0, Y: 0, W: 640, H: 480}
dialog.Draw(img)

toast := aetherui.NewToast(theme, "Saved", aetherui.ToastSuccess)
w, h = toast.PreferredSize()
toast.Rect = aetherui.Rect{X: 0, Y: 0, W: w, H: h}
toast.Draw(img)

menu := aetherui.NewMenu(theme)
menu.AddItem("Copy link")
menu.AddDisabledItem("Archive")
menu.AddItem("Export")
menu.Select(2)
mw, mh := menu.PreferredSize()
menu.Rect = aetherui.Rect{X: 0, Y: 0, W: mw, H: mh}
menu.Draw(img)                   // 浮层保持自身表面，不受 ContainerMode 影响

table := aetherui.NewTable(theme)
table.AddColumn("Task", 160, aetherui.TableAlignLeft)
table.AddColumn("Time", 100, aetherui.TableAlignRight)
table.AddRow("Write docs", "45 min")
table.AddRow("Review PR", "20 min")
table.SelectRow(1)
tw, th = table.PreferredSize()
table.Rect = aetherui.Rect{X: 0, Y: 0, W: tw, H: th}
table.Draw(img)                  // 根表面/表头/行填充遵循 ContainerMode（默认 OFF）

codeCard := aetherui.NewCodeCard(theme)
codeCard.Title = "pulse.go"
codeCard.SetLanguage("go")
codeCard.Meta = "offline"
codeCard.Code = "func main() {\n\tprintln(42)\n}"
cw, ch := codeCard.PreferredSize()
codeCard.Rect = aetherui.Rect{X: 0, Y: 0, W: cw, H: ch}
codeCard.Draw(img)               // 卡片外壳遵循 ContainerMode（默认 OFF）；标题/代码/行号继续绘制
codeCard.SetCopyAction(func() { /* 宿主写入剪贴板 */ })
codeCard.PerformCopy()           // 置 Copied=true 并触发回调
codeCard.Wrap = true             // 自动换行保留行号列；false 时可用 SetScrollX/ScrollBy 横向裁剪滚动

chart := aetherui.NewChart(theme, aetherui.ChartLine)
chart.Title = "Latency"
chart.Unit = " ms"
chart.SetLabels("09:00", "09:05", "09:10", "09:15")
chart.AddSeries("Search", 120, 132, aetherui.ChartMissing, 144) // 最多 4 条；NaN/Inf 视为缺测
chart.AddSeries("Auth", 88, 91, 95, 89)
chart.SetSelectedIndex(2)        // 摘要读数选择第 3 个标签
cw, ch = chart.PreferredSize()
chart.Rect = aetherui.Rect{X: 0, Y: 0, W: cw, H: ch}
chart.Draw(img)                  // 根表面遵循 ContainerMode；网格/轴/图例/摘要继续绘制
chart.ToggleSeries(1)            // 图例显隐状态，至少保留一条可见序列

empty := aetherui.NewEmptyState(theme, "No files", "Add a path to start.")
empty.Tone = aetherui.StatusNeutral      // 图标语义：Neutral / Success / Warning / Danger
empty.Icon = aetherui.EmptyStateIconInbox // 装饰图形：Inbox / Search / Alert / Check
empty.AddAction("Browse", aetherui.ButtonPrimary)
ew, eh := empty.PreferredSize()
empty.Rect = aetherui.Rect{X: 0, Y: 0, W: ew, H: eh}
empty.Draw(img)

stat := aetherui.NewStat(theme, "Tracks", "1,280")
stat.Trend = "+12"
stat.TrendTone = aetherui.StatusSuccess
stat.Meta = "This scan"
stat.Footer = "Updated 2 min ago"
sw, sh = stat.PreferredSize()
stat.Rect = aetherui.Rect{X: 0, Y: 0, W: sw, H: sh}
stat.Draw(img)

summary := aetherui.NewSummary(theme, "Scan summary")
summary.Note = "Just now"
summary.AddItem("Imported", "128")
summary.AddItemWithMeta("Skipped", "3", "Unreadable", aetherui.StatusWarning)
sw, sh = summary.PreferredSize()
summary.Rect = aetherui.Rect{X: 0, Y: 0, W: sw, H: sh}
summary.Draw(img)

editor := aetherui.NewPathListEditorWithItems(theme, []string{"/data/library", "/mnt/archive"})
editor.Input = "/media/incoming"
editor.SubmitAdd()                       // 去首尾空白、空值显示 EmptyError
editor.StartEdit(1)                      // Editing/EditingIndex/EditBuffer
editor.EditBuffer = "/mnt/archive-2026"
editor.CommitEdit()                      // 空值保留编辑并标记 EditInvalid
editor.Remove(0)                         // Removing/RemovingValue 快照宿主驱动移除过渡
editor.Rect = aetherui.Rect{X: 0, Y: 0, W: 720, H: 260}
editor.Draw(img)

detail := aetherui.NewDetailHeader(theme, "COASTAL LIGHT", "FOUR ORIGINAL PIECES AND SYNCED POEMS.")
detail.Eyebrow = "ALBUM"
detail.SetMeta("2026", "4 TRACKS")       // 空字符串忽略；AddMeta / ClearMeta
detail.AddAction("PLAY ALL", aetherui.ButtonPrimary)
dw, dh := detail.PreferredSize()
detail.Rect = aetherui.Rect{X: 0, Y: 0, W: dw, H: dh}
detail.Draw(img)                         // 默认折面棱镜封面占位；宽/窄自动叠排
detail.SetCoverImage(coverImg)           // 可选任意 image.Image，按 cover-fit 裁剪
detail.SetCoverProgress(0.5)             // 宿主驱动 fast 140ms 淡入（ReducedMotion 直接 1）

panel := aetherui.NewContentPanel(theme, "SLEEVES", "LINER NOTES AND CREDITS.")
panel.Align = aetherui.ContentAlignCenter // Left / Center / Right
panel.AddAction("SAVE", aetherui.ButtonPrimary)
panel.Rect = aetherui.Rect{X: 0, Y: 0, W: 300, H: 200}
panel.Draw(img)

drawer := aetherui.NewDrawer(theme, "QUEUE", "TRACK ONE\nTRACK TWO")
drawer.Side = aetherui.DrawerSideRight     // Left / Right 控制滑入方向
drawer.AddFooterAction("CLOSE", aetherui.ButtonSecondary)
drawer.AddFooterAction("PLAY", aetherui.ButtonPrimary)
dw, dh := drawer.PreferredSize()
drawer.Rect = aetherui.Rect{X: 0, Y: 0, W: dw, H: dh}
drawer.Draw(img)                           // 默认 ContainerOff：标题/正文/关闭按钮/页脚操作保留
drawer.SetOpenProgress(0.5)                // 宿主驱动开合位移与透明度；减少动效用 StartOpen/StartClose 直达终态
drawer.SetOpenProgress(1)

skeleton := aetherui.NewSkeleton(theme, aetherui.SkeletonBlock) // SkeletonText / Block / Circle
skeleton.Rect = aetherui.Rect{X: 0, Y: 0, W: 240, H: 120}
skeleton.SetShimmerProgress(0.5)         // 宿主驱动 0..1 扫光；ReducedMotion 静态平面回退
skeleton.Draw(img)

spinner := aetherui.NewSpinner(theme, aetherui.SpinnerEcho) // Orbit / Prism / Fold / Echo
spinner.Angle = 40                       // 角度（度）；Progress 为变体相位 0..1
spinner.Progress = 0.25
spinner.SetSize(32)                      // 16/24/32 自动匹配描边 2/3/4
sw, sh = spinner.PreferredSize()
spinner.Rect = aetherui.Rect{X: 0, Y: 0, W: sw, H: sh}
spinner.Draw(img)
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
| `transparencyLevels` | `TransparencyLevel` | `mica/frosted/ultra` 的 soft/frosted/glass 填充、action/status/track 状态面、wash 洗色与遮罩不透明度；新增校验 `stateOpacity.tableHead/tableRow/tableHover` → `TableHeadOpacity` / `TableRowOpacity` / `TableHoverOpacity`，用于 `AetherTable` 表头、斑马行与悬停行填充 |
| `reducedTransparency` | `TransparencyReduced`、`Theme.WithReducedTransparency(true)` | 强制实色、模糊 0，保留面内染色与状态反馈，优先于局部覆盖 |
| 无障碍高对比（宿主设置） | `Theme.HighContrast`、`Theme.WithHighContrast(true)` | 默认关闭；`ShowFocusRing` 改为 3px 偏移 3px 的清晰文字色实线轮廓，无柔光/渐变，对应 Web 高对比焦点轮廓 |
| `radius`、`radiusModes` | `RadiusSM/MD/LG/XL`、`RadiusMode`、`RadiusShape` | panel/control/micro：default 24/12/8，subtle 10/6/3，none 0；`AetherTable` 按 Web `--ae-radius-lg` 取 default `RadiusLG`(16) / subtle `RadiusSubtlePanel`(10) / none 0 |
| `density` | `Density` | compact 36/16，comfortable 40/24，spacious 44/32（控件高/卡片内边距）；滑块/标签页高度随控件高变化 |
| `spacing` | `Spacing` | 4/8/12/16/24/32/48；复选框/单选标签间距 8、提示条 48/12/16、标签页 4/12/48、滑块/进度条默认宽 240（`spacing[6] × 5`）；布局外壳 12/16 内边距与间距、最小高 56、侧栏宽 264；菜单最小宽 192/行高 36/内边距 6/最大高 320；表格单元格 12×16、自动列最小宽 48，对齐校验见 `tokens_test.go` |
| `typography` | `TypographyRole`、`FontCandidates` | display/pageTitle/sectionTitle/body/control/caption 的字号、行高、字重 |
| `motion` | `Motion*`、`Ease`、`ReleaseEase` | fast 140ms、slow 220ms、reduced 0、ease `[.2,.8,.2,1]`、按压 scale .98 / 80ms / releaseEase `[.22,1.4,.42,1]` |
| `themes.*.highlight`、`lighting` | `HighlightColor`、`HighlightOpacity`、`HighlightEnd`、`PaintHighlight` | 左上受光线性渐隐至 56%，浅色 18% 白 / 深色 4% `#e6eaff` |
| `ambient` | `Ambient*`、`TintPair`、`PaintAmbientBackground` | 雾蓝+浅粉洗色，`tintPairs` mist→peach、iris→iris、peach→peach、mint→mint |
| `themes.*.shadow`、`shadowFloat`、`shadowDirectional` | `ShadowSpec`、`Shadows`、`ShadowsFloat`、`ShadowDirectional` | 卡片双层次投影、浮起投影、按钮/控件单向柔影（`x/y` 右下偏移） |
| `controlGlass` | `ControlGlass*`、`ActionInk`、`DangerInk`、`TrackInk` | 开关轨道/操作墨色与不透明度；复选框、单选、滑块、进度条复用 `trackInk` / `actionInk` 与透明度档 `track` / `action` 不透明度 |
| `paletteApi` | `PaletteNameFromKey` | 未知值回退 `default`，主题与色卡独立 |
| Web `.ae-code-card` 指标（spacing/字号/条纹/分隔线） | `codeFontSize`、`codeLineHeight`、`codeHeaderHeight`、`codeMinContentWidth`、`codeMaxCodeHeight`、`codePreferredWidth`、`codeStripe*`、`codeGutterLine*` | 14px 字号、20px 行高、32px 头部、8/16px 间距、384/480/384 尺寸；条纹浅色 `#4a587c` 3% / 深色 `#e6eaff` 4%，行号分隔线浅色 `#535a78` / 深色 `#e0e6ff` 18%，均对齐 Web CSS 变量且非实线边框 |
| Web `.ae-chart` 指标（4 数据色/尺寸/样式） | `ChartType`、`ChartSeries`、`chartPreferredWidth`、`chartPlotHeight`、`chartSparklinePlotHeight`、`chartMaxSeries`、`chartAreaFillAlpha`、`chartGridAlpha`、`chartSeriesStroke` | 序列色取色卡 `ColorDataBlue/Rose/Teal/Slate`；线宽 2.5、面积填充 .12、网格 .20 虚线 3-4、柱形组宽上限 90、折线水平内缩 12；最多 4 序列，192px 图表 / 64px sparkline |
| Web `.ae-empty-state` / `.ae-stat` / `.ae-summary` 指标 | `emptyStatePreferredWidth`、`emptyStateIconSize`、`emptyStateGap`、`statPreferredWidth`、`statTrendHeight`、`summaryPreferredWidth`、`summaryItemPadding*` 等 | 空状态 384 宽 / 48px 圆图标 / 12px 段间距 / 8px 操作间距；统计卡 240 宽、24px 趋势胶囊与 8/4px 间距；摘要 336 宽、12/8px 行间距与 8×12 内边距；均对齐 `tokens.spacing`，`tokens_test.go` 逐项校验 |
| Web `.ae-path-editor` 指标（尺寸/状态/禁用） | `pathEditorMinWidth`、`pathEditorSectionGap`、`pathEditorRowInlineGap`、`pathEditorHeaderHeight`、`pathEditorEmpty*`、`pathEditorRowTranslate` 等 | 480 最小内容宽、12px 段/行间距、4px 行/操作间距、24px 头部/索引、20×16 空状态内边距、4px 行/错误位移、13px 值/操作字号、禁用 0.55；`tokens_test.go` 对齐密度与 spacing |
| Web `.ae-detail-header` 指标（封面/排版/折排） | `detailCoverSize`、`detailCoverSizeSmall`、`detailContentGap`、`detailMinContentWidth`、`detailPreferredInnerWidth`、`detailTitle*`、`detailDescription*`、`detailMeta*`、`detailActions*` | 封面 160 / 窄屏 112、间距 20、内容列最小 256（`spacing[6]*5+spacing[3]`）、首选内宽 480（`spacing[6]*10`）；eyebrow 12/17、title 28/34、description 15/23 最大宽 768、meta 14/20 列距 12 行距 6、块距 8、操作距 8+上距 4；内容宽 < 436 触发叠排 |
| Web `.ae-content-panel` 指标（对齐/排版） | `contentPanelPreferredWidth`、`contentPanelGap`、`contentPanelActionsGap`、`contentPanelActionsExtraTop`、`contentPanelTitle*`、`contentPanelBody*` | 首选宽 384（`spacing[6]*8`）、块距与操作距 8（`spacing[1]`）、操作上距 4（`spacing[0]`）、标题 17/24 加粗、正文 16/25 muted、操作按钮最小宽 48 |
| Web `.ae-drawer` 指标（尺寸/布局/过渡） | `drawerWidth`、`drawerGap`、`drawerHeaderGap`、`drawerHeaderRowGap`、`drawerFooterGap`、`drawerTitleFontSize`、`drawerTitleLineHeight`、`drawerBodyFontSize`、`drawerBodyLineHeight`、`drawerCloseSize`、`drawerActionPaddingH`、`drawerMinActionWidth` | 宽度 380（含内边距）、头/身/脚间距 16、头部列距 12 行距 8、页脚间距 8、标题 18/24 加粗折行、正文沿用 RoleBody 16/26 折行、关闭按钮 24px（MICRO 圆角、10px × 1.8 描边）、页脚操作按钮最小宽 48/横向内边距 16；`drawerDisabledOpacity` 0.55，`tokens_test.go` 对齐 spacing 与 RoleBody |
| Web `.ae-skeleton` 指标（形态/扫光） | `skeletonTextWidth/Height`、`skeletonBlockWidth/Height`、`skeletonCircleSize`、`skeletonShimmerDurationMs`、`skeletonShimmerPeakAlpha` | 文本 192×12、块 240×120、圆 40×40；默认文本 MICRO 圆角 8（subtle 6 / none 0），块按 Web `radius-lg` 16（subtle 10 / none 0），圆始终 50%；扫光 1.6s 周期、峰值 `text 9%` |
| Web `.ae-spinner` 指标（尺寸/变体周期） | `spinnerDefaultSize`、`spinnerSmallSize`、`spinnerLargeSize`、`spinnerDefaultStroke`、`spinnerSmallStroke`、`spinnerLargeStroke`、`spinnerSpinCycleMs`、`spinnerOrbit/Prism/Fold/EchoCycleMs` | 24/16/32 尺寸配 3/2/4 描边；基础旋转 900ms、orbit 1.3s、prism 1.7s、fold 1.25s、echo 1.6s；折板外角按 MICRO 半径桶缩放，减少动效保留可辨静态轮廓 |
| Web `data-ae-container`（共享容器语义） | `ContainerMode`、`Theme.ContainerMode`、`Component.SetContainerModeOverride`、`ResolveContainerMode` | `ContainerOff`（默认）/ `ContainerOn`（`off`/`on`）；局部覆盖优先于主题，`nil` 恢复跟随；容器开关不改变表面/透明/圆角解析与回退 |

## 表面解析规则（`ResolveSurface`）

- 半透明需要同时满足：`BackdropBlurAvailable`、未开启 `ReducedTransparency`、透明档不是 `reduced`、表面模式不是 `solid`。
- 不满足时回退为实色（fill 1、blur 0、action/status/soft/track 均为 1），保留面内 wash 染色与状态反馈；`reduced` 档使用 `mica` 洗色参数，与 JVM 实现一致。
- 语义操作/状态面使用 `max(mode.controlOpacity, level.stateOpacity)` 保证可读性，上限 1。
- 局部 `SurfaceOverride` / `TransparencyOverride` / `RadiusOverride` 优先于主题，置 `nil` 恢复跟随主题。
- `ContainerMode` 只控制容器外壳是否绘制，不参与 `ResolveSurface`；开启或关闭容器不会改变半透明/实色回退、表面模式、透明档或圆角分辨率。

## 容器表面语义（`ContainerMode`）

- 全局默认 `ContainerOff`（对齐 Web `data-ae-container="off"`）；`Theme.WithContainerMode(ContainerOn)` 全局开启，`Theme.WithContainerOverride(&mode)` 可返回覆盖副本，`ResolveContainerMode(theme, override)` 解析“局部 override > 主题 > 默认 OFF”。
- 容器控件 `GlassCard`、`AetherTabs` 标签栏、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer` 与 `AetherPathListEditor` 遵循容器开关；组件局部 `SetContainerModeOverride(&mode)` 优先于主题，置 `nil` 恢复跟随。`AetherSkeleton` 与 `AetherSpinner` 是平面加载指示元素，不绘制容器外壳，仅响应局部 surface/transparency/radius 覆盖。
- `ContainerOff`：不绘制容器背景、115° 洗色/高光、模糊与阴影，保留 `Rect`/`PreferredSize` 布局与全部内部状态；`AetherTabs` 仍绘制选中标签自身表面、主色下划线、标签文字、hover/pressed/focus 反馈；布局外壳仍绘制子项标签并保留 `ChildBounds()` 布局；`AetherTable` 仍绘制表头与单元格文字，但根表面、表头底色、斑马行、悬停/选中行填充同时透明（对齐 Web `.ae-table`）；`AetherCodeCard` 仍绘制标题、语言徽标自身表面、复制按钮自身表面、代码、行号、分隔线、条纹与换行/滚动裁剪；`AetherChart` 仍绘制标题、图例、网格/轴、折线/面积/柱形/sparkline 与数据摘要；`AetherEmptyState` 仍绘制图标圆盘、标题、描述与操作按钮形状；`AetherStat` 仍绘制标签、数值、趋势胶囊、元信息与底部说明；`AetherSummary` 仍绘制标题、说明与键值条目行；`AetherDetailHeader` 仍绘制折面棱镜/图像封面、眉标、标题、描述、元信息与操作按钮形状；`AetherContentPanel` 仍绘制标题、正文与操作按钮形状；`AetherDrawer` 仍绘制标题、折行正文、关闭按钮形状（含悬停/焦点高光）与页脚操作按钮形状；`AetherPathListEditor` 仍绘制标题/计数、新增输入与按钮、行内编辑/移除按钮、空状态、错误提示与行列表；`GlassCard` 不绘制外壳，内容由宿主独立绘制。
- `ContainerOn`：恢复完整玻璃容器外壳（阴影 + 玻璃面 + 洗色 + 高光）；布局外壳、表格、代码卡片、图表、内容组件（含 `AetherDetailHeader`、`AetherContentPanel` 与 `AetherDrawer`）与路径编辑器按表面/透明/圆角解析绘制（代码卡片、图表、内容组件、抽屉与路径编辑器使用 PANEL 圆角 24/10/0；抽屉与浮层使用 float 柔影），表格表头/斑马/悬停/选中填充按透明档位 `tableHead`/`tableRow`/`tableHover` 不透明度合成，实色回退时表头与斑马行为不透明，`ReducedTransparency` 或 `TransparencyReduced` 强制实色。路径编辑器内部行仅使用平面柔色填充与编辑行单向柔影，不叠加背景模糊；开关只决定外壳/填充是否绘制，不改变内部状态字段与尺寸。
- `AetherAlert`、`AetherButton`、`AetherCheckbox`、`AetherRadio`、`AetherSlider`、`AetherProgress`、`AetherBadge`、`AetherSwitch` 等控件，以及 `AetherSelect` 浮层菜单、`AetherMenu` 浮层菜单、`AetherDialog`、`AetherToast` 浮层保持自身表面，不受容器开关影响；代码卡片的徽标与复制胶囊、图表的图例/网格/数据线、内容组件的图标/按钮/条目填充、详情头的折面/图像封面与操作按钮、内容面板的标题/正文/操作形状、抽屉的标题/正文/关闭按钮/页脚操作形状、骨架与加载指示器的平面图形以及路径编辑器的输入/按钮/行均属内容层，在容器关闭时继续绘制。

## 排列方向（Orientation）

统一语义与 Web `data-ae-orientation="horizontal" | "vertical"` 对齐，默认 `OrientationHorizontal` 保持现有横向行为；未知字符串回退横向。

```go
tabs := aetherui.NewTabs(theme)
tabs.AddTab("OVERVIEW")
tabs.AddTab("RECORDS")
tabs.SetOrientationKey("vertical") // 或 SetOrientation(aetherui.OrientationVertical)
w, h := tabs.PreferredSize()
tabs.Rect = aetherui.Rect{0, 0, w, h}
// 键盘：宿主把按键交给 HandleKey：竖向上/下切换，横向左/右切换，Home/End 首尾
handled := tabs.HandleKey("ArrowDown")

radios := aetherui.NewRadioGroup()
radios.SetOrientationKey("vertical")
radios.Add(aetherui.NewRadio(theme, "5 MIN", true))
radios.Add(aetherui.NewRadio(theme, "10 MIN", false))
w, h = radios.PreferredSize()
radios.Layout(aetherui.Rect{0, 0, w, h}) // 左对齐竖向堆叠，窄宽度裁剪到容器

fields := aetherui.NewFieldGroup(theme) // 默认横向换行，Gap 8 = tokens.spacing[1]
fields.SetOrientation(aetherui.OrientationVertical)
fields.Add(aetherui.NewCheckbox(theme, "REMEMBER", true))
fields.Add(aetherui.NewSwitch(theme, true))
w, h = fields.PreferredSize()
fields.Rect = aetherui.Rect{0, 0, w, h}
fields.Layout()
```

- 支持组件：`AetherTabs`（竖向标签纵列、统一列宽、命中测试 `TabIndexAt`、`HandleKey` 上下键、`MovePrevious`/`MoveNext`、下划线/选中态/聚焦/禁用与窄宽度文字裁剪）、`AetherRadioGroup`（互斥组方向、`Layout(bounds)`、`PreferredSize`、竖向左对齐堆叠）、`AetherFieldGroup`（`FieldControl` 接口：`AetherCheckbox` / `AetherRadio` / `AetherSwitch`，横向折行或竖向堆叠、统一间距、窄宽度裁剪；控件通过 `SetRect(Rect)` 参与布局，`Draw(dst)` 合成绘制）。Go 端原本没有 checkbox/switch 分组 API，因此新增最小清晰的 `AetherFieldGroup` 承载分组排列，单选互斥仍由 `AetherRadioGroup` 完成。
- 键盘：Go 绘图端无事件分发，宿主调用 `tabs.HandleKey("ArrowUp"/"ArrowDown"/"ArrowLeft"/"ArrowRight"/"Home"/"End")`（也接受 `Up`/`Down`/`Left`/`Right`）；竖向只接受上下、横向只接受左右，返回是否处理；`Disabled` 时忽略。
- 窄宽度与裁剪：竖向标签列宽、标签宽、文字与下划线均裁剪到可用宽度，`TabIndexAt` 不命中组件/列表区域外；`Draw` 使用组件尺寸的本地图层天然裁剪，不横向溢出；单选组/字段组竖向堆叠时每项宽度裁剪到 `bounds.W`，横向按宽度换行。
- 不引入边框、内阴影或额外表面；沿用 `ContainerMode`（OFF 时标签栏透明但保留选中标签自身表面/下划线）、surface/transparency/radius/color、`ShowFocusRing` L 形高光与 `ReducedMotion` 静态回退。
- 无障碍：Go 绘图端不持有系统可访问性树，`AetherTabs.SelectedLabel()`/`SelectedIndex`、控件 `Label` 与 `ShowFocusRing` 焦点高光作为宿主可访问投影；宿主应在竖向切换时同步平台侧标签角色与方向（Web 对应 `aria-orientation="vertical"`），单选/复选/开关保留标签文本与 Space 切换语义。

## 控件与状态

- `GlassCard`：玻璃卡片/面板，支持 `Tint`/`Pair` 染色、`Elevated` 浮起阴影、`NestingDepth` 嵌套分层（0..3）；容器外壳遵循 `ContainerMode`，OFF 时不绘制背景/渐变/阴影但保留布局与状态。
- `AetherButton`：`ButtonPrimary` / `ButtonSecondary` / `ButtonDanger`，支持 `Hovered`、`Pressed`、`Disabled`、`ShowFocusRing`、`PressScale`（0.98）与 `Press()`/`Release()`；`ButtonPrimary` / `ButtonDanger` 填充按钮的 `ShowFocusRing` 按实际填充对比度自适应（深色填充配浅色 `onPrimary`/`onDanger` 高光、浅色填充配深色半透明 `onPrimary`/`onDanger` 高光），`ButtonSecondary` 保持 primary 主色高光。
- `AetherBadge`：`BadgeNeutral` / `BadgeSuccess` / `BadgeWarning` / `BadgeDanger`，微圆角与柔和状态底色。
- `AetherSwitch`：`Checked`、`KnobProgress`（0..1）、`Hovered`、`Disabled`、`ShowFocusRing`，轨道与滑块颜色随进度混合；`Checked` 开启态的焦点 L 高光按轨道填充对比度自适应，未开启保持 primary 主色高光。
- `AetherLabel`：按 `TypographyRole` 与语义色角色绘制文本，`Bold` 可加粗。
- `AetherCheckbox` / `AetherCheck`：20px 复选框 + 可选标签；`Checked` / `Indeterminate` / `CheckProgress` 控制 `trackInk` 到主色（半透明档 `controlGlass.actionInk`）填充与 `onPrimary` 勾线/半选横线；支持 `Hovered`、`Pressed`、`Disabled`、`ShowFocusRing`（`Checked` 或 `Indeterminate` 的 primary 填充态焦点 L 高光按填充对比度自适应，未选中保持 primary 主色高光），`Toggle()`/`Check()`/`Uncheck()`/`Press()`/`Release()`；圆角走 MICRO 桶（8/3/0），`Disabled` 整体 55% 并忽略 `Toggle`/`Press`。
- `AetherRadio` / `AetherRadioGroup`：20px 单选控件 + 可选标签；默认/Subtle 为圆形、`none` 直角；`Selected` / `SelectionProgress` 驱动 `onPrimary` 8px 内点缩放；支持 `Hovered`、`Pressed`、`Disabled`、`ShowFocusRing`（`Selected` 选中态的 primary 填充焦点 L 高光按填充对比度自适应，未选中保持 primary 主色高光）；`AetherRadioGroup.Add` / `Select` / `Selected` 保证互斥选中。组支持 `Orientation`（默认 `OrientationHorizontal`，`SetOrientation`/`SetOrientationKey("vertical")`）、`Gap`（默认 8px = `tokens.spacing[1]`）、`PreferredSize()` 与 `Layout(bounds)` 横向折行或左对齐竖向堆叠（窄容器宽度裁剪到可用宽度）。
- `AetherSlider`：透明容器（不放填充/阴影）+ 6px 轨道 + 14×18 拇指；`Min`/`Max`/`Step`/`Value` 支持裁剪与步进取整，`DisplayedFraction` 驱动渲染进度；轨道未播放段用 `trackInk`，已播放段与拇指用主色及 `trackOpacity`/`actionOpacity`；`Press()` 将拇指放大 1.1（减少动效保持 1），`Release()` 复位；提供 `SetValue`/`SetRange`/`SetStep`/`Adjust`/`Increment`/`Decrement`/`PageUp`/`PageDown`/`Home`/`End`，支持 `Hovered`、`Disabled`、`ShowFocusRing`。
- `AetherProgress`：8px 进度条，轨道 `trackInk`、已播放主色；`Value`/`DisplayedValue` 裁剪到 0..1，圆角取 MICRO 桶并封顶半高，支持 `Disabled` 与局部覆盖。
- `AetherAlert`：`AlertInfo` / `AlertSuccess` / `AlertWarning` / `AlertDanger` 四档提示条，使用 `surface` 或 `successSoft`/`warningSoft`/`dangerSoft` 柔色底、对应语义文字色与前置状态圆点；支持可选 `Title`、`Text` 内 `\n` 多行、最小 48px 高、12/16px 内边距、控制圆角与单向柔影；无边框、无内阴影。
- `AetherTabs`：柔彩磨砂标签栏（`density.controlHeight` 高、CONTROL 圆角、4px 内边距与间距、12px 标签内边距、最小 48px 宽）；标签栏外壳遵循 `ContainerMode`（OFF 时只去掉 tab list 背景/渐变/模糊/阴影），选中标签自身抬高柔影面并绘制主色 18×3 短下划线，`SelectionProgress` 驱动缩放 0.94→1 与下划线 0.35→1；支持 `HoverIndex`、`PressedIndex`、`Disabled`、`ShowFocusRing`、`MoveSelection`（循环）、`SelectFirst`/`SelectLast`、`TabIndexAt`；`Orientation` 默认 `OrientationHorizontal`，`SetOrientation(OrientationVertical)`/`SetOrientationKey("vertical")` 切换竖向纵列并重新计算尺寸/命中/裁剪；`HandleKey` 按方向处理键盘（竖向上/下，横向左/右，Home/End 通用）；标签内容面板由宿主根据 `SelectedIndex` 自行绘制。横向空间不足时压缩标签，极窄时只显示选中项附近能容纳的标签。
- `AetherTextField`：单行输入视觉控件（默认宽 240 = `spacing[6] × 5`、高 `density.controlHeight`、CONTROL 圆角、12px 内边距、左右留 8px chrome）；`Placeholder` / `Text` / `Hovered` / `Pressed` / `ShowFocusRing` / `Invalid` / `Disabled`；空值绘制 muted 占位，焦点绘制左下角主色（primary）半边长 L 形高光，`Invalid` 使用 `dangerSoft` 底与 `danger` 焦点高光，禁用整体 55% 透明；支持局部 surface/transparency/radius 覆盖；无边框、无内阴影。
- `AetherTextArea`：多行文本域视觉控件（默认宽 240，最小内容高 `controlHeight × 2.5` 与 `Rows × lines` + 12px 上下内边距取最大，`Rows` 默认 3）；`Placeholder` / `Text`（`\n` 分行绘制、超宽裁切）/ `Rows` / `Hovered` / `Pressed` / `ShowFocusRing` / `Invalid` / `Disabled`；与 `AetherTextField` 共享输入表面、非法色、左下角 L 形焦点高光与禁用规则；支持局部覆盖。
- `AetherSelect`：选项选择器；`Options []SelectOption`（含 `Disabled`）/ `AddOption` / `AddDisabledOption` / `OptionCount` / `OptionLabel`；`SelectedIndex`、`HighlightedIndex`、`Open`、`OpenProgress`、`Hovered`、`Pressed`、`Disabled`、`ShowFocusRing`；`Draw` 绘制闭合框、选中值/占位、随 `OpenProgress` 旋转的箭头与左下角 L 形焦点高光；`DrawMenu` 在 `MenuRect`（默认闭合框下方、`MenuPreferredSize`）绘制独立浮层列表：float 阴影 + 玻璃面、36px 行高、6px 菜单内边距、最小宽 192（`spacing[6] × 4`）、最大高 320、选中行主色 10% 底色 + 3×24 主色竖条 + 主色文字、键盘高亮行 mist 悬停叠层、禁用项 60% muted 文本；提供 `SelectIndex`/`ClearSelection`/`SetOpen`/`ToggleOpen`/`OpenList`/`CloseList`/`SetOpenProgress`/`MoveHighlight`（跳过禁用并循环）/`HighlightFirst`/`HighlightLast`/`SetHighlightedIndex`/`CommitHighlighted`；支持局部 surface/transparency/radius 覆盖。
- `AetherDialog`：浮层对话框（`Rect` 为视口区域，默认打开 `Open=true`、`Progress=1`）；遮罩 `Backdrop` 预设 `DialogBackdropDefault`（按透明档取 `dialogBackdropOpacity`，mica .42 / frosted .34 / ultra .26）、`Subtle` .24、`Strong` .62、`None` 0，`SetBackdropOpacity(0..1)` 可精确覆盖并裁剪，`ClearBackdropOpacity` 恢复预设，`EffectiveBackdropOpacity` 返回生效值；面板宽 `min(视口-32, 520)`、可视口居中、PANEL 圆角、float 阴影与玻璃面，含 `Title`（sectionTitle 加粗）、`Message`（`\n` 多行）、右上 24px 关闭按钮（`Hovered`/`Pressed` 悬停按压反馈与左下角 L 形焦点高光）、右下操作区（`Actions []string`，最后一项为 primary 主操作，其余为 secondary 表面）；`Open` / `Progress` 驱动遮罩透明度、8px 上移与 0.98 缩放过渡，`Disabled` 使面板层 55% 透明；支持局部 surface/transparency/radius 覆盖，浮层保持自身表面；提供 `Show`/`Hide`/`SetOpen`/`SetProgress`/`CardBounds`/`CloseBounds`。
- `AetherTopbar` / `AetherBottombar` / `AetherSidebar`：布局外壳，共用 `AetherLayoutShell` 底座与轻量 `LayoutChild` 子项（`Label`、`Width`、`Height`、计算后的 `Rect`）；默认值对齐 Web/JVM：12px 间距、顶/底栏 12px 纵向/16px 横向内边距与 56px 最小高、侧栏 16px 内边距与 264px 默认宽（`SidebarWidth` 可设），PANEL 圆角；`AddChild` / `ChildCount` / `ChildBounds` / `ChildBoundsAt`；`PreferredSize` 按子项默认尺寸（标签宽+24、最小 48，密度控件高）、自定义间距/内边距/最小高/侧栏宽动态计算；顶栏/底栏横向自动换行并逐行水平居中、行内纵向居中，侧栏纵向堆叠并将子项拉伸到内容宽；`Tint`/`Pair` 染色与 `SetTint`/`SetTintPair`/`SetGap`/`SetPadding`/`SetMinHeight`/`SetSidebarWidth`；外壳遵循 `ContainerMode`（默认 OFF，保留子项文字与布局），支持局部 surface/transparency/radius/container 覆盖；无边框、无内阴影、单向柔影。
- `AetherMenu`：垂直浮层菜单（`MenuItem`：`Label`、`Disabled`；`AddItem`/`AddDisabledItem`/`ItemCount`/`ItemLabel`/`ItemDisabled`）；`MinWidth`（默认 192 = `spacing[6] × 4`）、`RowHeight`（默认 36）、`Padding`（6）、`MaxHeight`（320），超过最大高度时按焦点/选中项自动滚动可见窗口（`RowBounds`/`ItemIndexAt`）；状态 `SelectedIndex`、`HoverIndex`、`FocusIndex`、`ShowFocusRing`、`Disabled`、`Open`/`OpenProgress`；`Select`/`ClearSelection`/`SelectedLabel`/`SetHoveredIndex`/`SetFocusIndex`/`MoveFocus`（跳过禁用并循环）/`FocusFirst`/`FocusLast`/`SetOpen`/`ToggleOpen`/`Show`/`Hide`/`SetOpenProgress`；绘制 float 阴影 + CONTROL 圆角玻璃面（自身表面，不受 `ContainerMode` 影响）、选中行主色 10% 底 + 3×24 主色竖条 + 主色文字、悬停/焦点行 mist 叠层与 accent 文字、禁用项 60% muted 文字、左下角 L 形焦点高光、0.98→1 缩放与 -4px 位移过渡；支持局部 surface/transparency/radius 覆盖。
- `AetherTable`：数据表格（`TableColumn`：`Title`、`Width`、`Align` 左/中/右；`TableRow`：`Cells []string`、可选 `Disabled` 行状态；`AddColumn`/`AddRow`/`AddRowWithDisabled`/`ColumnCount`/`RowCount`/`SetHoverRow`/`SelectRow`/`ClearSelectedRow`）；表头 CAPTION 加粗 muted、单元格 12×16 内边距与 CONTROL 字号、`ColumnWidths()` 在显式列宽与自动内容宽之间填充/收缩适配表宽、`RowBounds`/`CellBounds`/`RowAt` 命中布局；`ContainerMode`（默认 OFF：不绘制根表面、表头与行填充，保留文字与布局）ON 时绘制柔影 + 玻璃面（表头 mist + 斑马行 surface + 悬停/选中行主色叠层，透明档按 `tableHead`/`tableRow`/`tableHover` 取值，实色/减少透明回退为不透明）；空行时绘制 `EmptyText`（默认 `NO DATA`）居中空状态；圆角 default `RadiusLG`(16) / subtle `RadiusSubtlePanel`(10) / none 0 裁切表头与末行外角；支持局部 surface/transparency/radius/container 覆盖；无实线边框、无网格线、无内阴影。
- `AetherCodeCard`：代码卡片（`NewCodeCard` / `NewCodeCardWithCode`），默认 `Title="CODE"`、`Language="text"`（`SetLanguage` 去首尾空白，空值归一 `text`）、`Meta=""`、`LineNumbers=true`、`Wrap=false`、`Copied=false`；使用内置 5×7 位图字体按 `codeFontSize`(14) 测量（等宽推进 `CharWidth()`=12px），固定 `LineHeight()`=20px 编辑器行高；行号列 `GutterWidth()` 按最大行号位数动态计算（`digits × 字符推进 + 8×2`）并右对齐，行号右侧绘制 1px 18% 低对比竖向分隔线；奇数行（0 基偶数行）叠加轻微条纹（浅色 3% / 深色 4%）；`Wrap=true` 按 `MeasureText` 在代码列内自动换行并保留行号与分隔线，`Wrap=false` 超宽行按视口裁剪，提供 `ScrollX` / `SetScrollX` / `ScrollBy` / `MaxScrollX` 横向滚动裁剪状态（换行时固定为 0）；`LineCount` / `VisualRowCount` / `PreferredSize` / `CodeBounds` / `CopyBounds` 辅助布局；复制胶囊在 `Copied` 时切换 `successSoft` 底色与 `success` 文字「COPIED」，提供 `PerformCopy()`（设置 `Copied=true` 并调用 `CopyAction`，禁用时返回 false，剪贴板由宿主回调完成）、`ResetCopied()`、`SetCopyAction`、`CopyHovered` / `CopyFocus` 悬停与左下角 L 形焦点高光状态、`Disabled`（55% 整体透明）；容器外壳遵循 `ContainerMode`（默认 OFF 不绘制卡片背景/洗色/阴影），支持局部 surface/transparency/radius/container 覆盖；无实线边框、无内阴影。
- `AetherChart`：图表（`NewChart(theme, ChartType)`），`ChartLine` / `ChartArea` / `ChartBar` / `ChartSparkline`（`Key()` / `ChartTypeFromKey`，未知值回退 `line`），默认 `Title="TREND"`、`Unit=""`；`SetLabels` 配置标签，`AddSeries(name, values...)` 校验最多 4 条、名称非空唯一且**无条件**要求值数量与 `Labels` 长度一致（`Labels` 为空时只接受 0 个值，否则返回 -1），`SetSeriesValues` 同样无条件校验长度后更新数据；`ChartMissing` / `ChartValueMissing` 将 NaN、±Inf 视为缺测，折线/面积在缺测处断线，缺测点跳过柱形，摘要显示 `MISSING`；颜色取色卡语义色 `dataBlue`/`dataRose`/`dataTeal`/`dataSlate`，序列 1..3 使用不同虚线样式（`9-5`、`2-5`、`10-4-2-4`）；仅用 `image/draw` 等标准库栅格绘制抗锯齿圆盘描边折线、12% 面积填充、分组柱形、3 条 20% 虚线网格与零基线、左侧轴标签（max/mid/min，`formatChartNumber`）与底部首尾时间标签（`Labels[0]` 左对齐、`Labels[n-1]` 右对齐，裁剪在内容宽度内）、图例（≥2 序列，可换行，`Hidden`/`ToggleSeries`/`SetSeriesHidden` 至少保留一条可见序列，隐藏项弱化并加删除线）和 `SummaryText()` 数据摘要（`SelectedIndex` 选择标签，`-1` 表示最后一项；无有效数据时显示 `NO DATA`）；`Sparkline` 隐藏轴/网格/时间标签并使用 64px 图高与原始 min/max 缩放；容器外壳遵循 `ContainerMode`（默认 OFF），支持局部 surface/transparency/radius/container 覆盖；无实线边框、无内阴影。
- `AetherEmptyState`：居中空状态/错误状态，48px 柔色图标圆盘（`EmptyStateIconInbox` / `Search` / `Alert` / `Check`，`Tone` 取 `StatusNeutral` / `Success` / `Warning` / `Danger`，中性用 accent 图形 + `soft` 底，语义档用对应语义色与 `*Soft` 底）、`RoleSectionTitle` 加粗标题、可多行（`\n`）的 `RoleControl` 居中 muted 描述、`Actions []EmptyStateAction`（`AddAction(label, variant)`，主/次/危险按钮形状，宽度不足自动换行并逐行居中）；`PreferredSize` 按内容与操作行宽扩展，根表面遵循 `ContainerMode`（默认 OFF 保留内容），支持局部 surface/transparency/radius/container 覆盖；无边框、无内阴影。
- `AetherStat`：统计卡，`Label`（`RoleControl` 加粗 muted）、`Value`（`RolePageTitle` 加粗 text）、可选 `Trend` 语义胶囊（`TrendTone`：`StatusNeutral` / `Success` / `Warning` / `Danger`，中性用 `soft` 底 + text，语义档用 `*Soft` 底 + 语义文字色，24px 高、8px 横向内边距、MICRO 圆角）、可选 `Meta` 与 `Footer`（`RoleCaption` muted）；按密度与内容计算 `PreferredSize`，根表面遵循 `ContainerMode`（默认 OFF），支持局部覆盖与 reduced 实色回退；无边框、无内阴影。
- `AetherSummary`：键值摘要卡，`Title`（`RoleBody` 加粗）、可选 `Note`（`RoleCaption` muted，与标题同排右对齐、宽度不足折行）、`Items []SummaryItem`（`Key`、`Value`、可选 `Meta`、`Tone`，`AddItem` / `AddItemWithMeta`）；每个条目为 `CONTROL` 圆角平面 `soft` 填充行（`RoleCaption` 键/元信息左对齐、`RoleBody` 加粗值右对齐并应用语义色）；`ItemBounds(index)` 暴露条目布局，根表面遵循 `ContainerMode`（默认 OFF，条目填充保留），支持局部覆盖与 reduced 实色回退；无边框、无内阴影。
- `AetherPathListEditor`：通用路径/集合列表编辑器（默认 ASCII 文案适配位图字体：`PATHS` / `ENTER PATH` / `ADD` / `EDIT` / `REMOVE` / `SAVE` / `CANCEL` / `NO PATHS YET` / `ENTER A PATH AND CLICK ADD.` / `ENTER A PATH.`）；字段 `Items`、`Disabled`、`Input`（新增输入缓冲）、`Adding` / `EnterProgress`、`Editing` / `EditingIndex` / `EditBuffer` / `EditInvalid` / `EditProgress`、`Removing` / `RemovingIndex` / `RemovingValue` / `RemoveProgress`、`ErrorVisible` / `ErrorMessage` / `ErrorProgress`、`HoverIndex`；方法 `SetItems` / `ItemCount` / `CountText` / `Add` / `SubmitAdd`（去首尾空白，空值触发错误）/ `StartEdit` / `CommitEdit`（空值标记 `EditInvalid` 并保留编辑）/ `CancelEdit` / `Remove`（移出 `Items` 并保留 `RemovingValue` 快照）/ `ShowError` / `ClearError` / `SetErrorProgress` / `SetEnterProgress` / `SetEditProgress` / `SetRemoveProgress` / `FinishTransitions` / `EmptyVisible` / `IsEditing` / `PreferredSize`；布局辅助 `RowBounds` / `AddButtonBounds` / `EditButtonBounds` / `RemoveButtonBounds` / `EditInputBounds` / `SaveButtonBounds` / `CancelButtonBounds` / `EmptyBounds`；行含索引徽标（`24px`）、值文本、编辑/移除按钮形状，编辑行显示输入框与保存/取消按钮，空状态显示居中标题/描述，错误提示使用 danger 色并随 `ErrorProgress` 位移淡入；`Adding` / `EditProgress` / `RemoveProgress` 控制行进入淡入位移、编辑行底色/柔影过渡与离开行淡出位移（`ReducedMotion` 下方法直接落到完成态）；根表面遵循 `ContainerMode`（默认 OFF，内部行与控件保留），支持局部 surface/transparency/radius/container 覆盖；内部行仅平面填充不叠加模糊，禁用整体 55% 透明并忽略写操作；无边框、无内阴影。
- `AetherDetailHeader`：详情页头，容器型组件遵循 `ContainerMode`（默认 OFF 时仍绘制封面、眉标、标题、描述、元信息与操作按钮形状）；ON 时使用 PANEL 圆角（24/10/0）玻璃表面与外向柔影，支持局部 surface/transparency/radius/container 覆盖、无实线边框/内阴影。字段 `Eyebrow`、`Title`、`Description`、`Meta []string`、`Actions []DetailHeaderAction`、`CoverImage image.Image`、`CoverProgress`；方法 `SetMeta(...string)`（忽略空字符串）/ `AddMeta` / `ClearMeta` / `MetaCount`、`AddAction(label, variant)` / `ClearActions` / `ActionCount`、`SetCoverImage(image.Image)` / `SetCoverProgress(0..1)`。封面默认 160px 正方形（PANEL 圆角、soft 柔色底 + 浅色洗色/高光 + 单向柔影），无图时绘制原创折面棱镜占位（muted 多面三角 + 中心菱形）；`CoverImage` 按 cover-fit 居中裁切并支持双线性采样，`CoverProgress` 驱动图像覆盖占位的淡入（`SetCoverImage` 在正常动效从 0 开始、`ReducedMotion` 直接落到 1，`nil` 立即恢复占位）；内容列含 eyebrow（12px 加粗 muted、绘制时转大写）、title（28px 加粗折行）、description（15px/23px 行高 muted 折行，最大宽 768px）、meta（14px/20px muted 流式换行，列距 12px、行距 6px）与操作按钮形状（gap 8、额外上距 4、换行）；块间 8px。宽布局封面与内容列底部对齐（间距 20px），内容宽小于 436px 自动叠排（封面缩至 112px 位于内容上方，间距 20px）；`IsStackedLayout()` / `CoverBounds()` / `ContentBounds()` 暴露布局。
- `AetherContentPanel`：通用内容/文本面板，容器型组件遵循 `ContainerMode`（默认 OFF 时仍绘制标题、正文与操作按钮形状）；ON 时使用 PANEL 圆角（24/10/0）玻璃表面与外向柔影，支持局部 surface/transparency/radius/container 覆盖、无实线边框/内阴影。字段 `Title`、`Body`、`Align`（`ContentAlignLeft` / `Center` / `Right`，`Key()` / `ContentAlignFromKey` 未知回退 `left`）、`Actions []ContentPanelAction`；方法 `AddAction(label, variant)` / `ClearActions` / `ActionCount`、`ContentBounds()` / `TitleBounds()` / `BodyBounds()` / `ActionBounds(index)`。默认首选内容宽 384（`spacing[6] × 8`），标题 17px 加粗（行高 24）、正文 16px muted（行高 25），均按内容宽自动折行（保留显式 `\n`）；块距与操作间距 8px、操作上距 4px，操作行沿用最小 48px 宽与 16px 横向内边距的按钮形状并按对齐左/中/右排列与换行。
- `AetherDrawer`：侧边抽屉面板，容器型组件遵循 `ContainerMode`（默认 OFF 时仍绘制标题、折行正文、关闭按钮形状与页脚操作按钮形状）；ON 时使用 PANEL 圆角（24/10/0）玻璃表面与 float 柔影，支持局部 surface/transparency/radius/container 覆盖、无实线边框/内阴影。字段 `Title`、`Body`、`Side`（`DrawerSideRight` 默认 / `DrawerSideLeft`，`Key()` / `DrawerSideFromKey` 未知回退 `right`）、`FooterActions []DrawerAction`、`Open`（默认 `true`）、`OpenProgress`（默认 `1`）、`Hovered`、`Pressed`、`Disabled`、`ShowFocusRing`；方法 `AddFooterAction(label, variant)` / `ClearFooterActions()` / `FooterActionCount()`、`SetSide`、`SetOpen` / `Show` / `Hide`（直达终态）、`StartOpen` / `StartClose`（减少动效直达终态，否则保留 `OpenProgress` 供宿主推进）、`SetOpenProgress(0..1)`、`PreferredSize()`，布局辅助 `DrawerBounds()`（面板表面）、`HeaderBounds()`、`TitleBounds()`、`BodyBounds()`、`FooterBounds()`、`FooterActionBounds(index)`、`CloseBounds()`，以及 `AccessibleName()` / `AccessibleDescription()` / `CloseAccessibleName()` / `CloseAccessibleDescription()`。默认宽 380（`drawerWidth`，含内边距）+ 左右 `CardChrome`，头/身/脚间距 16（`spacing[3]`），头部标题 18px 加粗行高 24 按可用宽（扣减关闭按钮与 12px 列距）自动折行，关闭按钮位于标题行右侧（24px、MICRO 圆角、10px × 1.8 斜线，悬停/按压 8px 级柔色叠层与主色图形、左下角主色 L 形焦点高光，禁用时忽略悬停）；正文沿用 `RoleBody` 16/26 按内容宽折行，超出行高只绘制完整可见行；页脚操作按钮形状右对齐并自动换行（间距 8、最小宽 48、横向内边距 16、沿用主/次/危险按钮玻璃表面与单向柔影）。`OpenProgress` 驱动整体水平位移（右侧从 +宽 滑入、左侧从 -宽 滑入）与透明度淡入淡出，`Disabled` 整体叠加 55% 透明度并抑制关闭按钮悬停反馈；`StartOpen`/`StartClose` 在 `ReducedMotion` 下直接跳到 1/0 终态。
- `AetherSkeleton`：加载骨架，`SkeletonKind` 支持 `SkeletonText`（默认 192×12，文本/默认 8px 圆角，subtle 6 / none 0）、`SkeletonBlock`（默认 240×120，块按 Web `radius-lg` 16px，subtle 10 / none 0）与 `SkeletonCircle`（40×40，始终圆形）；`Key()` / `SkeletonKindFromKey` 支持 `text`/`block`/`circle` 并回退 `text`。`Width` / `Height` 可覆盖首选尺寸（圆形单边覆盖时保持正方形）；`ShimmerProgress`（0..1，可用 `SetShimmerProgress` 写入）驱动 100° 斜向柔光扫过（峰值取 text 9%，1.6s 周期参考），`ReducedMotion` 省略扫光并保留平面 soft 填充；填充强度取透明度档 `soft` 不透明度，支持局部 surface/transparency/radius 覆盖；平面元素不绘制容器外壳，无实线边框。
- `AetherSpinner`：加载指示器，`SpinnerVariant` 支持 `SpinnerOrbit`（默认）/ `Prism` / `Fold` / `Echo`（`Key()` / `SpinnerVariantFromKey` 未知回退 `orbit`），共用主色墨色与尺寸/描边字段（默认 24px、3px；`SetSize` 传 16/24/32 自动匹配描边 2/3/4，其他尺寸按约 1/8 推导）。`Angle`（度，顺时针，0 朝上）与 `Progress`（0..1）由宿主驱动：Orbit 旋转高亮弧与轨道点、弧长随 Progress 从 40° 扩至 140°；Prism 旋转六面折面棱镜、Progress 在 0.5 处缩到 0.84；Fold 旋转折板、Progress 在 0.5 处折叠投影收窄且面板透明度降至 0.5，外角圆角按 MICRO 半径桶缩放（default 8→尺寸×0.12、subtle 3、none 0）；Echo 旋转核心弧缺口并按 Progress 驱动同心回声相位（0.32→1 缩放、0.9→0 淡出）。`ReducedMotion` 忽略 Angle/Progress 并保留可辨静态轮廓；墨色透明度取 `ActionOpacity`，支持局部 surface/transparency/radius 覆盖；平面元素不绘制容器外壳，无实线边框。
- `AetherToast`：浮层轻提示，`ToastInfo` / `ToastSuccess` / `ToastWarning` / `ToastDanger` 四档语义（info 用 surface/mist/peach + accent 圆点，其余用 `successSoft`/`warningSoft`/`dangerSoft` + 对应语义文字色与 8px 状态圆点）；默认宽 384（`spacing[6] × 8`，长文本按内容扩展）、最小高 48（`spacing[6]`）、12/16px 内边距、CONTROL 圆角、float 阴影、多行文本 `\n`；`Active`、`Leaving`、`Progress` 驱动慢速过渡（淡入淡出、8px 上移、0.98→1 缩放），`DurationMs` 默认 4000、`TimerProgress`（0..1）与 `RemainingFraction()` 暴露宿主驱动的定时进度状态；`Show`/`BeginDismiss`/`Dismiss`/`SetProgress`/`SetDuration`/`SetTimerProgress`；支持局部 surface/transparency/radius 覆盖，浮层保持自身表面。
- 所有控件均内嵌 `Component`，`SetSurfaceModeOverride` / `SetTransparencyOverride` / `SetRadiusModeOverride` / `SetContainerModeOverride` 局部覆盖优先于主题，置 `nil` 恢复跟随；重复使用现有 painter/font/Palette/Density/Motion 值，不绘制实线边框与内阴影。

## 绘制核心说明

- 全部绘制基于 `image`、`image/draw`、`image/color`、`image/png` 标准库，无第三方字体或图形库。
- 圆角通过抗锯齿 SDF 蒙版 + `draw.DrawMask` 合成；柔影按 `ShadowSpec` 多层扩展圆角矩形叠加，只向右下外扩；玻璃面先铺基础填充，再叠加 115° 三停靠 wash 渐变与左上角高光；不绘制实线边框与内阴影。
- 焦点高光：`PaintFocusRing(dst, rect, radius, focusColor, theme)` 绘制 Aether 左下角 L 形柔光高光——沿左侧边从下往上 50% 与沿底边从左往右 50% 的两段 2px 线在左下角圆角处相接，向各自边缘中点渐隐，随组件形状与圆角（radio 圆形、checkbox MICRO 圆角等）绘制；无虚线、无整圈 ring/outline、无四边投影/光晕。非填充控件与未选中/未开启状态的颜色取当前色卡与浅/深主题的主色（`ColorPrimary`，输入非法状态用 `ColorDanger`）。`ButtonPrimary` / `ButtonDanger` 填充按钮，以及 `AetherSwitch.Checked`（或 `KnobProgress ≥ 0.5`）、`AetherCheckbox.Checked`/`Indeterminate`（或 `CheckProgress ≥ 0.5`）、`AetherRadio.Selected`（或 `SelectionProgress ≥ 0.5`）等选中/开启 primary 填充控件的焦点高光按实际填充色自适应：填充相对亮度 `< 0.5` 的深色填充配不透明浅色 `onPrimary`/`onDanger` 高光，亮度 `≥ 0.5` 的浅色填充配 55% 不透明度的深色 `onPrimary`/`onDanger` 半透明高光（on-colour 对比方向不符时回退白/黑），深浅主题规则一致；跨五套色卡与两套主题保持高对比。`ReducedTransparency` 回退为不透明实线 L；`ReducedMotion` 保持静态高光；`HighContrast`（`Theme.WithHighContrast(true)`）改用 3px 偏移 3px 的清晰文字色实线轮廓，不随填充色变化。所有 `ShowFocusRing` 控件（按钮、开关、复选框、单选、滑块、标签页、菜单、对话框/抽屉关闭按钮、代码卡片复制胶囊、输入/文本域/选择框）统一使用该 L 形高光，控件不因此增加实线边框、内阴影或焦点专用方向阴影。
- Go 标准库不含字体光栅器，文本使用内置 5×7 位图字体（ASCII，小写映射为大写）；非 ASCII 字符渲染为占位方框，仅保证布局稳定。展示示例因此采用英文文本，中文说明见本 README。
- 标准库无法对背景做真实高斯模糊，`BlurRadius` 作为逻辑参考值保留；宿主可选择开启 `WithBackdropBlurAvailable(true)` 将半透明填充静态叠加到自绘环境背景上，库默认采用实色无障碍回退。

## 已知限制

- **无事件循环与动画计时器**：Go 包是即时绘制库，不包含鼠标/键盘事件分发、焦点遍历或计时器。`AetherButton` 的 0.98 按压缩放，以及各控件的 `CheckProgress`、`SelectionProgress`、`DisplayedFraction`、`DisplayedValue`、`ThumbScale`、`OpenProgress`、`Progress`、`TimerProgress`、详情头的 `CoverProgress`、抽屉的 `OpenProgress`、骨架的 `ShimmerProgress`、加载指示器的 `Angle`/`Progress` 等均为可写状态；宿主可结合 `Ease` / `ReleaseEase` / `Motion*Ms` 与 `ReducedMotion` 自行驱动过渡。`Toggle` / `Select` / `Press` / `Release` / `MoveSelection` / `MoveHighlight` / `CommitHighlighted` / `Show` / `BeginDismiss` / `Dismiss` 等辅助方法只做确定性的状态切换；代码卡片的 `ScrollX`/`Copied`/`CopyHovered`/`CopyFocus` 与图表的 `Hidden`/`SelectedIndex` 同样由宿主推进或响应。
- **输入控件为绘制层**：`AetherTextField` 与 `AetherTextArea` 负责表面、占位/值文本、焦点、非法与禁用视觉；不含原生输入框、光标闪烁、选区、IME 或滚动逻辑，宿主自行维护 `Text` 与光标/滚动，文本超宽/超行时被裁切。
- **下拉列表独立绘制**：`AetherSelect` 的 `Draw` 只绘制闭合框，展开列表必须由宿主在合适的浮层层级调用 `DrawMenu` 并使用 `MenuRect` 定位；列表最多显示 8 行（320px 上限），自动保证当前高亮/选中行可见，但不提供自由滚动偏移或滚轮事件。
- **对话框为即时绘制浮层**：`AetherDialog` 在自身 `Rect` 视口内绘制遮罩与居中面板，不提供模态焦点陷阱、原生窗口或事件拦截；操作区使用 `Actions []string` 绘制标签按钮，自定义内容需宿主在面板区域外自行布局/绘制。
- **Toast 定时由宿主驱动**：`AetherToast` 不启动真实定时器，`DurationMs`、`TimerProgress` 与 `RemainingFraction()` 仅保存与计算定时进度状态；自动消失与离开过渡由宿主推进 `Progress` / `BeginDismiss` / `Dismiss`。
- **标签页不内嵌内容面板**：`AetherTabs` 绘制标签栏，不持有子组件树；宿主读取 `SelectedIndex` / `SelectedLabel()` 后自行绘制对应内容面板与布局。容器关闭时标签栏外壳不绘制，宿主内容布局由宿主自行负责。
- **提示条为静态状态横幅**：`AetherAlert` 不定义 `Disabled` / 焦点交互状态，仅提供四档语义色调、标题与多行文本。
- **位图字体**：内置 5×7 字体仅覆盖 ASCII（小写映射为大写），非 ASCII 渲染为占位方框；文本宽度以 `MeasureText` 为准，普通控件未实现自动换行（`AetherAlert` 需显式使用 `\n`），`AetherCodeCard` 提供按 `MeasureText` 的代码列换行；位图字体没有真正的等宽下伸部/词法着色，代码行宽按 12px 字符推进计算。
- **布局外壳子项为轻量项**：`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 持有 `LayoutChild`（标签与可设宽高），不内嵌任意 Go 组件树或事件分发；宿主可用 `ChildBounds` / `ChildBoundsAt` 取得布局矩形后自行绘制子控件（可覆盖在子项标签上）。不提供 Web 的 sticky/fixed 定位、安全区 `env()`、滚动或 720px 断点自动堆叠；顶栏/底栏宽度不足时换行，单个子项超宽时不收缩，由宿主选择自定义宽度或截断。
- **菜单为即时绘制浮层**：`AetherMenu` 由宿主定位 `Rect` 与维护展开状态/索引，不包含真实滚动条、滚轮事件、子菜单或点击外部收起；条目超过 `MaxHeight` 时仅按焦点/选中/悬停项自动平移可见窗口，不做平滑滚动。开合过渡的缩放/位移与透明度由宿主驱动 `OpenProgress`。
- **代码卡片为即时绘制视图**：`AetherCodeCard` 不提供文本选择、光标、独立滚动条交互或 Web 的 js/html/css 基础词法着色，所有内容按纯文本绘制；`Wrap=false` 时横向滚动只维护 `ScrollX` 裁剪偏移，宿主负责滚动条/滚轮/触控事件；`PerformCopy` 只切换 `Copied` 状态并调用 `CopyAction`，系统剪贴板与失败回退由宿主实现；`Code` 的 TAB 固定扩展为 4 空格，行号不随滚动改变。
- **图表为即时绘制数据图**：`AetherChart` 不做指针悬停/键盘查值、不渲染可展开的完整数据表、不做动画淡入、不自动计算刻度间隔（固定 max/mid/min 三档轴标与三条网格），也不提供缩放/平移；序列最多 4 条并使用固定语义数据色，缺测只用 NaN/±Inf 表示（Go 切片无 null），通过 `AddSeries` / `SetSeriesValues` 写入时无条件要求值数量等于 `Labels` 长度（`Labels` 为空时只接受空值）；若直接修改 `Series` 字段导致长度不一致，超出标签的值忽略、不足处按缺测处理；`Bar` 与 `Line/Area` 均为静态栅格绘制，不保证与 Web SVG 逐像素一致；`SelectedIndex` 只影响摘要读数，不绘制十字参考线。
- **表格为即时绘制数据表**：`AetherTable` 单元格为单行文本（超出列宽按位图字体截断），不支持多行换行、自定义单元格控件、排序、分页、列宽拖拽、表头固定或点击事件；`RowAt`/`CellBounds` 仅提供命中矩形辅助；行数超过 `Rect` 高度时内容按表格表面裁切，滚动由宿主承载。`Disabled` 仅改变该行文字色，选中/悬停行为由 `SelectedRow` / `HoverRow` 状态字段决定。
- **内容组件为静态即时绘制**：`AetherEmptyState` 的图标为内置几何装饰（Inbox/Search/Alert/Check），不使用 SVG 或外部图标；描述按 `\n` 换行、未做自动折词，超宽文本按位图字体截断。`AetherStat` / `AetherSummary` 不内嵌子控件、图表或可展开内容；摘要条目为单行键/值与可选元信息，超宽截断由宿主选择合适宽度。三者均只绘制视觉层，不提供点击事件；操作按钮由宿主根据需求自行响应。
- **路径列表编辑器为即时绘制状态机**：`AetherPathListEditor` 不含原生输入框、光标、选区、IME、滚动或键盘事件分发；宿主维护 `Input` / `EditBuffer` 并调用 `Add` / `SubmitAdd` / `StartEdit` / `CommitEdit` / `CancelEdit` / `Remove` 等方法。过渡进度字段 `EnterProgress` / `EditProgress` / `RemoveProgress` / `ErrorProgress` 由宿主结合 `Ease` / `Motion*Ms` / `ReducedMotion` 自行推进（方法默认落在完成态，`ReducedMotion` 直接跳过过渡）；行数超过 `Rect` 高度时由图像边界裁切，滚动由宿主负责。默认文案为 ASCII 以适配位图字体；允许重复条目，`SetItems` 会过滤空白并保留原顺序。
- **详情头与内容面板为即时绘制**：`AetherDetailHeader` 的封面占位使用内置折面三角几何而非 SVG，`CoverImage` 接受任意 `image.Image` 并以库内最近/双线性采样完成 cover-fit 裁切（不包含图片解码、缩放缓存或裁剪交互）；标题/描述/meta 按位图字体测量折行，非 ASCII 仍为占位方框；操作区只绘制按钮形状，不含点击事件或子控件树。`CoverImage` 的淡入由宿主推进 `CoverProgress`（或调用 `SetCoverProgress`），`ReducedMotion` 下 `SetCoverImage` 直接落到 1。`AetherContentPanel` 同样只绘制标题/正文/对齐操作形状，不内嵌子组件树；可用 `HeightForWidth(width)` 测量全部内容所需的高度。指定 `Rect.W` 并将 `Rect.H` 设为 0 可自动测高。固定高度时优先保留完整操作行，再按整行显示标题和正文。隐藏操作的 `ActionBounds` 返回空矩形。
- **抽屉为即时绘制面板**：`AetherDrawer` 不启动计时器或动画循环，`Open` / `OpenProgress` 由宿主写入（`StartOpen` / `StartClose` 仅标记开合并于减少动效时直达终态，正常动效需宿主按 `Ease` / `ReleaseEase` 与 `MotionSlowMs` 推进 `OpenProgress`）；`Body` 是位图字体折行文本而非子组件树，正文超出可用高度时只绘制完整可见行，内部滚动/内容裁剪与自定义子控件由宿主在 `BodyBounds()` 内自行承担；关闭按钮与页脚操作只绘制形状与命名的可访问辅助字符串，不包含点击事件、焦点陷阱或键盘分发，宿主通过 `CloseBounds()` / `FooterActionBounds(index)` 命中测试后调用 `Hide()` 等状态方法；标题/正文的非 ASCII 字符仍为占位方框。`Disabled` 仅使整体 55% 透明并抑制关闭按钮悬停/按压反馈，不阻止宿主调用状态方法。
- **骨架与加载指示器为静态即时绘制**：`AetherSkeleton` 与 `AetherSpinner` 不启动动画或计时器，`ShimmerProgress` / `Angle` / `Progress` 仅保存宿主写入的状态并在每次 `Draw` 按当前值渲染快照；`ReducedMotion` 忽略进度/角度并保留静态轮廓（骨架为平面 soft 填充，指示器为可辨几何形状）。Spinner 的 prism 色带、fold 折板投影与 echo 同心环用 2D 栅格近似 Web CSS conic-gradient/3D rotateY/perspective 效果，不保证与 Web 或 JVM 逐像素一致；不绘制外圈文字、无障碍角色或高对比专用描边，宿主可自行配合标签与背景。
- **无真实模糊与背景采样**：半透明档仅在宿主开启 `WithBackdropBlurAvailable(true)` 时近似静态透出；不是真实高斯模糊，也不保证与 Web/JVM 逐像素一致。
- **高对比/系统偏好由宿主设置**：Go 即时绘制库不读取系统 `forced-colors` 或高对比偏好；宿主通过 `WithHighContrast(true)` 启用高对比焦点轮廓，并可配合 `WithReducedMotion(true)` / `WithReducedTransparency(true)` 注入其他无障碍偏好。
