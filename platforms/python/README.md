# Aether UI · Python 基础包

Aether UI 的第四个语言/平台包：Python 3 + 仅标准库，**零第三方依赖**，包名
`aether_ui`，位于 `platforms/python/aether_ui/`。对应设计语言 **Aether Mist v0.1.0**，
本包版本 `0.1.0`。

- 共享语义来自 `foundations/tokens.json` 与 `docs/design-language.md`；本包独立实现，不导入 Web / JVM / Go 运行时。
- 所有数值在 `tokens.py` / `palette.py` 中标注 token 来源；`tests/` 用 `unittest` 直接读取 `../../foundations/tokens.json` 逐项校验（5 色卡 × 2 主题 × 26 色角色 = 260 色值、主题色、表面、透明档、圆角、密度、排版、动效、阴影、光照、环境、controlGlass、ContainerMode）。
- 视觉铁律：柔彩磨砂、无实线边框、无内阴影、单向柔影（右下偏移）、左上受光；表面四档 `solid/mica/frosted/ultra`，透明档 `mica/frosted/ultra` 及无障碍实色回退，圆角三档 `default/subtle/none`，密度三档，五套色卡双主题，状态过渡缓动。
- 容器表面开关 `ContainerMode` 对齐 Web `data-ae-container`：默认 `OFF`，只控制容器外壳（背景/洗色/模糊/阴影）是否绘制，不影响表面/透明/圆角取值与回退。

## 文件结构

```text
platforms/python/
├── .gitignore             忽略 build/、__pycache__/、*.pyc 与 *.png 产物
├── README.md
├── aether_ui/
│   ├── __init__.py        公共 API 导出与版本号
│   ├── __main__.py        python3 -m aether_ui 等价入口（转发 showcase）
│   ├── tokens.py          语言名/版本、26 色角色、五套色卡 5×2×26 色值、四档表面、透明档与 reduced、
│   │                      三档圆角/密度/排版/动效/阴影/光照/环境/controlGlass、嵌套分层、容器开关
│   ├── color.py           Color、parse_hex、with_alpha、mix、composite_over、相对亮度、WCAG 对比度
│   ├── palette.py         PaletteColor / Palette 语义色解析（5×2×26 查表）
│   ├── theme.py           Theme 不可变配置、独立外观轴、局部覆盖与回退、ResolveContainerMode
│   ├── surface.py         SurfaceStyle + ResolveSurface（表面模式 × 透明档 × reduced 回退）
│   ├── easing.py          三次贝塞尔求值（motion.ease / press.releaseEase）
│   ├── render.py          纯标准库 RGBA Canvas、圆角 SDF 抗锯齿蒙版、单向柔影、115° 渐变洗色、
│   │                      左上高光、焦点环与阴影、环境背景、zlib/struct PNG 编码器
│   ├── font.py            内置 5×7 位图字体（ASCII；非 ASCII 回退占位方框）与文本测量/绘制
│   ├── components.py      Component 基类 + GlassCard / AetherButton / AetherBadge /
│   │                      AetherSwitch / AetherLabel
│   ├── controls.py        AetherCheckbox / AetherRadio + AetherRadioGroup / AetherSlider /
│   │                      AetherProgress / AetherAlert / AetherTabs（含 AlertTone 与 token 派生尺寸）
│   └── showcase.py        示例展示图导出入口（等效 Go cmd/showcase）
└── tests/
    ├── test_tokens.py     tokens.json 对齐、表面解析、缓动、ContainerMode、SPDX 头与零第三方依赖检查
    ├── test_render.py     颜色工具、组件像素/状态/局部覆盖/回退、环境背景、PNG 编码器与 showcase 参数
    └── test_controls.py   交互控件像素/布局/状态字段/局部覆盖/ContainerMode/reduced 回退/尺寸对齐
```

## 快速开始

在 `platforms/python/` 目录下直接运行（标准库即可，无需安装）：

```python
from aether_ui import (
    AetherAlert, AetherBadge, AetherButton, AetherCheckbox, AetherLabel,
    AetherProgress, AetherRadio, AetherRadioGroup, AetherSlider, AetherSwitch,
    AetherTabs, AlertTone, BadgeTone, ButtonVariant, Canvas, ColorRole,
    ContainerMode, GlassCard, Rect, SurfaceMode, TypographyRole, default_theme,
    paint_ambient_background,
)

theme = (
    default_theme()
    .with_theme_mode(theme.theme_mode)          # 或 ThemeMode.DARK
    .with_palette_name(theme.palette_name)      # 五套色卡
    .with_container_mode(ContainerMode.ON)      # 容器表面可全局开启；默认 OFF
)
canvas = Canvas(480, 320)
paint_ambient_background(canvas, 480, 320, theme)

card = GlassCard(theme)
card.rect = Rect(24, 24, 432, 272)
card.draw(canvas)

badge = AetherBadge(theme, "DONE", BadgeTone.SUCCESS)
bw, bh = badge.preferred_size()
badge.rect = Rect(60, 70, bw, bh)
badge.draw(canvas)

button = AetherButton(theme, "Start", ButtonVariant.PRIMARY)
w, h = button.preferred_size()
button.rect = Rect(60, 130, w, h)
button.draw(canvas)
button.press()          # PressScale 0.98（ReducedMotion 下保持 1）
button.release()

switch = AetherSwitch(theme, True)
switch.rect = Rect(60, 210, 60, 40)
switch.draw(canvas)

label = AetherLabel(theme, "AETHER", TypographyRole.SECTION_TITLE, ColorRole.TEXT)
label.bold = True
lw, lh = label.preferred_size()
label.rect = Rect(140, 220, lw, lh)
label.draw(canvas)

canvas.save_png("build/demo.png")
```

局部覆盖优先于主题，传入 `None` 恢复跟随主题：

```python
card = GlassCard(default_theme())                 # 主题默认 ContainerMode.OFF
card.set_container_mode_override(ContainerMode.ON)
card.set_surface_mode_override(SurfaceMode.MICA)  # 局部 surface 覆盖
card.set_transparency_override(None)              # 清除覆盖，跟随主题
card.set_radius_mode_override(None)
card.rect = Rect(0, 0, 320, 220)
card.draw(Canvas(320, 220))
```

### 运行测试

```bash
cd platforms/python
PYTHONDONTWRITEBYTECODE=1 python3 -m unittest discover -s tests -v
```

测试要求工作树内存在 `../../foundations/tokens.json`（即仓库根目录的 `foundations/tokens.json`），并包含零第三方依赖 / SPDX 头检查。

### 导出展示 PNG

```bash
cd platforms/python
python3 -m aether_ui.showcase --out build/showcase.png
python3 -m aether_ui.showcase --out - > showcase.png
python3 -m aether_ui.showcase --dark --palette ice --fallback build/showcase-dark.png
```

- 等价入口：`python3 -m aether_ui --out build/showcase.png`。
- 支持 `--out/-o <path|->`、`--dark`、`--fallback`、`--palette <default|ice|blush|twilight|midnight>`（未知色卡回退 `default`）。
- 默认开启静态半透明近似（`with_backdrop_blur_available(True)`），`--fallback` 使用库默认的实色无障碍回退。
- 产物已在 `.gitignore` 中忽略，不提交入库。

## tokens.json → Python 映射

| tokens.json / 共享语义 | Python 映射 | 说明 |
| --- | --- | --- |
| `defaults` | `default_theme()`、`Theme` 字段 | 默认 light / default / comfortable / frosted / mica / default；`container_mode` 默认 OFF |
| `themes.*.color`、`palettes.*` | `ThemeMode`、`PaletteName`、`ColorRole`、`palette_color` | 5 色卡 × 2 主题 × 26 色角色（260 色值，含 `actionTint` 与 4 数据色）；未知色卡回退 `default` |
| `themes.*.highlight`、`lighting` | `HIGHLIGHT_*`、`highlight_color/opacity`、`paint_highlight` | 左上受光线性渐隐至 56%，浅色 18% 白 / 深色 4% `#e6eaff` |
| `themes.*.shadow`、`shadowFloat`、`shadowDirectional` | `ShadowSpec`、`shadows()`、`shadows_float()`、`shadow_directional()` | 卡片双层次投影、浮起投影、按钮/控件单向柔影（右下偏移） |
| `surfaceModes.modes` | `SurfaceMode` | solid/mica/frosted/ultra 浅/深填充不透明度（1/1、.84/.88、.40/.52、.18/.30）、模糊参考（0/10/20/28）、action/status `controlOpacity`（1/1、.92、.86、.82） |
| `surfaceModes.nestedLayers` | `NESTED_MAX_DEPTH`、`nested_tint`、`nested_mix`、`GlassCard.nesting_depth` | 最多 3 层：mist/iris/peach 混合 12%/18%/22%，每层按模式步长提升不透明度；局部 surface 覆盖时跳过自动分层 |
| `transparencyLevels` | `TransparencyLevel` | mica/frosted/ultra 的 soft/frosted/glass、action/status/track/tableHead/tableRow/tableHover、wash 洗色与遮罩不透明度 |
| `reducedTransparency` | `TransparencyLevel.REDUCED`、`Theme.with_reduced_transparency(True)` | 强制实色、模糊 0，保留面内染色与状态反馈；`reduced` 档 wash 沿用 mica 参数 |
| `radius`、`radiusModes` | `RADIUS_*`、`RadiusMode`、`RadiusShape` | panel/control/micro：default 24/12/8，subtle 10/6/3，none 0 |
| `spacing`、`density` | `SPACING`、`Density` | compact 36/16，comfortable 40/24，spacious 44/32（控件高/卡片内边距）；间距 4/8/12/16/24/32/48 |
| `typography` | `TypographyRole`、`FONT_CANDIDATES` | display/pageTitle/sectionTitle/body/control/caption 的字号、行高、字重 |
| `motion` | `MOTION_*`、`ease`、`release_ease` | fast 140ms、slow 220ms、reduced 0、ease `[.2,.8,.2,1]`、按压 scale .98 / 80ms / releaseEase `[.22,1.4,.42,1]` |
| `ambient` | `AMBIENT_*`、`tint_pair`、`paint_ambient_background` | 雾蓝+浅粉洗色，`tintPairs` mist→peach、iris→iris、peach→peach、mint→mint |
| `controlGlass` | `CONTROL_GLASS_*`、`action_ink`、`danger_ink`、`track_ink` | 开关轨道/操作墨色与不透明度；开关轨道/滑块复用 `trackInk` / `actionInk` |
| `paletteApi` | `palette_name_from_key`、`PALETTE_KEYS` | 未知值回退 `default`，大小写不敏感，主题与色卡独立 |
| Web `data-ae-container`（共享容器语义） | `ContainerMode`、`Theme.container_mode`、`Component.set_container_mode_override`、`resolve_container_mode` | `OFF`（默认）/`ON`；局部覆盖优先于主题，`None` 恢复跟随；不参与 `ResolveSurface` |

## 表面解析规则（`ResolveSurface` / `resolve_surface`）

- 半透明需要同时满足：`backdrop_blur_available`、未开启 `reduced_transparency`、透明档不是 `reduced`、表面模式不是 `solid`。
- 不满足时回退为实色（fill 1、blur 0、action/status/soft/track 均为 1），保留面内 wash 染色与状态反馈；`reduced` 档使用 `mica` 洗色参数。
- 语义操作/状态面使用 `max(mode.controlOpacity, level.stateOpacity)` 保证可读性，上限 1。
- 局部 `surface_override` / `transparency_override` / `radius_override` 优先于主题，置 `None` 恢复跟随主题。
- `ContainerMode` 只控制容器外壳是否绘制，不参与 `ResolveSurface`；开启或关闭容器不会改变半透明/实色回退、表面模式、透明档或圆角分辨率。

## 容器表面语义（`ContainerMode`）

- 全局默认 `ContainerMode.OFF`（对齐 Web `data-ae-container="off"`）；`Theme.with_container_mode(ContainerMode.ON)` 全局开启，`Theme.with_container_override(...)` 返回覆盖副本，`resolve_container_mode(theme, override)` 解析“局部 override > 主题 > 默认 OFF”。
- `GlassCard` 遵循容器开关：`OFF` 时不绘制外壳（阴影/填充/洗色/高光），但仍按 `preferred_size()` 分配 `Rect` 并保留节点状态；`ON` 时恢复完整玻璃容器外壳。
- 局部 `set_container_mode_override(ContainerMode.ON/OFF)` 优先于主题，置 `None` 恢复跟随。
- `AetherButton` / `AetherBadge` / `AetherSwitch` / `AetherLabel` 等控件保持自身表面，不受容器开关影响；无实线边框、无内阴影。

## 控件与状态

- `GlassCard`：玻璃卡片/面板，支持 `tint`/`pair` 染色（`set_tint` / `set_tint_pair`）、`elevated` 浮起阴影、`nesting_depth` 嵌套分层（0..3）；容器外壳遵循 `ContainerMode`（默认 OFF）。
- `AetherButton`：`ButtonVariant.PRIMARY` / `SECONDARY` / `DANGER`，支持 `hovered`、`pressed`、`disabled`、`show_focus_ring`、`press_scale`（0.98）与 `press()` / `release()`；禁用整体 55% 透明并忽略 `press()`；`ReducedMotion` 下按压缩放保持 1。
- `AetherBadge`：`BadgeTone.NEUTRAL` / `SUCCESS` / `WARNING` / `DANGER`，微圆角、柔和状态底色（`successSoft` / `warningSoft` / `dangerSoft`）与对应语义文字色。
- `AetherSwitch`：`checked`、`knob_progress`（0..1）、`hovered`、`disabled`、`show_focus_ring`，轨道与滑块颜色随进度混合；`set_checked` / `toggle` / `set_knob_progress`；轨道 44×24、滑块 18×18；`knob_radius` 走 default 5 / subtle 3 / none 0。
- `AetherLabel`：按 `TypographyRole` 与语义色角色绘制文本，`bold` 可加粗；`new_label(theme, text)` / `new_label_with_role(theme, text, role, color_role)` 提供便捷构造。

### 交互控件（`controls.py`）

以下控件对齐 Go 参考实现（`platforms/go/controls.go`），全部内嵌 `Component`，状态字段由宿主驱动，辅助方法只做确定性状态切换，不包含事件循环或动画计时器。

- `AetherCheckbox`：可选标签、20px 方框、8px 标签间距；字段 `label` / `checked` / `indeterminate` / `check_progress`（0..1）/ `hovered` / `pressed` / `disabled` / `show_focus_ring`；方法 `set_checked` / `check` / `uncheck` / `set_indeterminate` / `toggle` / `set_check_progress` / `press` / `release`；`AetherCheck` / `NewCheckbox` / `NewCheck` 别名。勾选勾线与不确定横杠用抗锯齿胶囊线绘制，轨道→主色混合并随进度过渡。
- `AetherRadio` + `AetherRadioGroup`：20px 圆形控件（default/subtle 为圆，`RadiusMode.NONE` 退化为方角）与 8px 内点；字段 `label` / `selected` / `selection_progress` / `hovered` / `pressed` / `disabled` / `show_focus_ring`；方法 `set_selected` / `select` / `set_selection_progress` / `press` / `release`。`AetherRadioGroup` 通过 `add` / `select` / `selected` 强制互斥，选中一个时同组其余控件 `selected=False` 且 `selection_progress=0`。
- `AetherSlider`：6px 轨道 + 14×18 滑块（按下 1.1 倍缩放，`reduced_motion` 下保持 1）；字段 `min` / `max` / `step` / `value` / `displayed_fraction` / `thumb_scale` / `hovered` / `pressed` / `disabled` / `show_focus_ring`；方法 `set_range` / `set_step` / `set_value` / `set_value_immediate` / `set_displayed_fraction` / `fraction` / `fraction_of` / `clamp_snap` / `adjust` / `increment` / `decrement` / `page_step` / `page_up` / `page_down` / `home` / `end` / `press` / `release`。默认宽度 240（`SPACING[6] * 5`），高度为 `density.control_height + 2 * CONTROL_CHROME`。
- `AetherProgress`：8px 轨道与主色进度填充；字段 `value` / `displayed_value`（均钳制 0..1）/ `disabled`；方法 `set_value` / `set_value_immediate` / `set_displayed_value` / `fraction`；默认尺寸 240 × 24。
- `AetherAlert`：`AlertTone.INFO` / `SUCCESS` / `WARNING` / `DANGER`，可选粗体 `title`、`text` 支持 `\n` 多行、状态圆点（8px）、最小高度 48；仅显示首行标题（`trim_text`），消息逐行绘制；无边框/内阴影。
- `AetherTabs`：字段 `labels` / `selected_index` / `selection_progress` / `hover_index`（`hover` 属性别名）/ `pressed_index`（`pressed` 属性别名）/ `disabled` / `show_focus_ring`；方法 `add_tab`（返回索引，首个标签自动选中）/ `tab_count` / `tab_label` / `selected_label` / `set_selected_index` / `set_selected_index_immediate` / `set_selection_progress` / `move_selection`（循环切换）/ `select_first` / `select_last` / `tab_width` / `tab_widths` / `tab_rect` / `tab_index_at(x, y)`（局部坐标命中测试）。选中页签以 0.94→1 缩放、18×3 主色下划线（scaleX 0.35→1）和 muted→text 文本色过渡。**标签栏外壳（阴影/填充/洗色/高光）遵循 `ContainerMode`，默认 OFF 不绘制；页签自身表面始终绘制**；局部 `set_container_mode_override` 优先于主题。
- 共享尺寸均从 token 派生并在常量处注明来源：`CHECKBOX_*`、`RADIO_*`、`SLIDER_*`、`PROGRESS_*`、`ALERT_*`、`TABS_*`（间距取 `SPACING[0/1/2/3/6]`，控高取 `density.control_height`）。

所有组件均内嵌 `Component`，`set_surface_mode_override` / `set_transparency_override` / `set_radius_mode_override` / `set_container_mode_override` 局部覆盖优先于主题，置 `None` 恢复跟随；复用同一 painter / font / Palette / Density / Motion 值，不绘制实线边框与内阴影。

## 绘制核心说明

- 全部绘制基于标准库：`zlib` / `struct` 手写 PNG 编码器（RGBA 8-bit、filter 0、chunk CRC32），`math` 负责 SDF 与渐变；不导入第三方图形库或其它平台运行时。
- `Canvas` 为直通 alpha 的 RGBA `bytearray`；`encode_png` / `Canvas.to_png_bytes()` / `Canvas.save_png()` 输出标准 PNG。
- 圆角通过抗锯齿 SDF 蒙版合成（仅圆角区域需 `hypot` 求值，其余内部像素全覆 盖）；柔影按 `ShadowSpec` 的偏移、模糊、扩散与不透明度做圆角距离衰减，只向右下外扩；玻璃面先铺基础填充，再叠加 115° 三停靠 wash 渐变与左上角高光；焦点环为外偏 3px 的虚线 accent 描边与短方向柔影；不绘制实线边框与内阴影。
- 位图字体：内置 5×7 位图字体（ASCII，小写映射为大写）；非 ASCII 字符渲染为占位方框，仅保证布局稳定。展示示例因此采用英文文本，中文说明见本 README。
- 标准库无法对背景做真实高斯模糊，`blur_radius` 作为逻辑参考值保留；宿主可选择开启 `with_backdrop_blur_available(True)` 将半透明填充静态叠加到自绘环境背景上，库默认采用实色无障碍回退。

## 已知限制

- **无事件循环与动画计时器**：Python 包是即时绘制库，不包含鼠标/键盘事件分发、焦点遍历或计时器。`AetherButton.press_scale`、`AetherSwitch.knob_progress` 等均为可写状态；宿主可结合 `ease` / `release_ease` / `MOTION_*` 与 `reduced_motion` 自行驱动过渡。`press()` / `release()` / `set_checked()` / `toggle()` / `set_knob_progress()` 只做确定性的状态切换。
- **位图字体**：内置 5×7 字体仅覆盖 ASCII（小写映射为大写），非 ASCII 渲染为占位方框；文本宽度以 `measure_text` 为准，普通控件未实现自动换行；位图字体没有真正的等宽下伸部/词法着色。
- **组件子集**：本包实现 tokens/主题/色卡/表面解析/ContainerMode/缓动/绘制核心、五个基础组件（`GlassCard` / `AetherButton` / `AetherBadge` / `AetherSwitch` / `AetherLabel`）与六个交互控件（`AetherCheckbox` / `AetherRadio` + `AetherRadioGroup` / `AetherSlider` / `AetherProgress` / `AetherAlert` / `AetherTabs`）；Go 包中的文本输入、下拉选择、对话框、Toast、表格、代码卡片、图表、抽屉、路径编辑器、骨架与加载指示器等扩展组件不在本包范围内。
- **交互状态由宿主驱动**：新增控件提供确定性状态辅助（`toggle` / `move_selection` / `increment` / `set_value` 等），但不含鼠标/键盘事件分发、焦点遍历、拖拽或计时器；`check_progress` / `selection_progress` / `displayed_fraction` / `displayed_value` / `thumb_scale` 需宿主按 `ease` / `MOTION_*` / `reduced_motion` 驱动。`AetherTabs.tab_index_at` 使用控件局部坐标，命中测试不包含滚动。
- **无真实模糊与背景采样**：半透明档仅在宿主开启 `with_backdrop_blur_available(True)` 时近似静态透出；不是真实高斯模糊，也不保证与 Web / JVM / Go 逐像素一致。
- **只读即时绘制**：`Canvas` 不提供撤销、图层树、文本选择、滚动或命中测试；复杂布局与交互事件由宿主自行维护并调用组件绘制。
