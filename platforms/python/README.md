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
│   ├── inputs.py          AetherTextField / AetherTextArea / AetherSelect + SelectOption
│   │                      （占位、值、非法、焦点环、折行、下拉浮层与键盘高亮辅助）
│   ├── overlays.py        AetherDialog（DialogBackdrop 遮罩档）/ AetherToast（ToastTone、
│   │                      定时进度状态）与浮层过渡/操作区/关闭按钮
│   ├── content.py         StatusTone / EmptyStateIcon / EmptyStateAction / AetherEmptyState /
│   │                      AetherStat / SummaryItem / AetherSummary / DetailHeaderAction /
│   │                      CoverImage / AetherDetailHeader（图标装饰、趋势状态、封面棱镜/
│   │                      图像、折行与 ContainerMode 局部覆盖）
│   ├── patheditor.py      AetherPathListEditor（新增/行内编辑/移除状态与进度、空状态、
│   │                      错误提示、行与按钮边界、内部行平面填充无模糊）
│   ├── menu.py            MenuItem / AetherMenu（浮层菜单、禁用/选中/悬停/焦点、键盘高亮辅助、
│   │                      自动滚动、浮层保持自身表面与局部覆盖）
│   ├── table.py           TableAlign / TableColumn / TableRow / AetherTable（表头/斑马行/悬停/选中/
│   │                      空状态、列宽拟合、ContainerMode 默认 OFF 与局部覆盖）
│   ├── codecard.py        AetherCodeCard（标题/语言徽章/元信息/代码、行号与竖向分隔线、奇偶条纹、
│   │                      wrap 折行或横向滚动裁剪、Copied 状态/复制回调、ContainerMode 与局部覆盖）
│   ├── chart.py           ChartType / ChartSeries / AetherChart（line/area/bar/sparkline、最多 4 Series、
│   │                      NaN/Inf/None 缺测断线、标准库栅格绘制、网格/轴/图例/摘要、隐藏系列）
│   └── showcase.py        示例展示图导出入口（等效 Go cmd/showcase，含内容与数据展示组件卡片）
└── tests/
    ├── test_tokens.py     tokens.json 对齐、表面解析、缓动、ContainerMode、SPDX 头与零第三方依赖检查
    ├── test_render.py     颜色工具、组件像素/状态/局部覆盖/回退、环境背景、PNG 编码器与 showcase 参数
    ├── test_controls.py   交互控件像素/布局/状态字段/局部覆盖/ContainerMode/reduced 回退/尺寸对齐
    ├── test_inputs.py     文本输入/多行折行/下拉选择像素、布局、键盘辅助、局部覆盖与浮层表面
    ├── test_overlays.py   对话框遮罩档与面板、Toast 四档语义/定时字段、过渡进度、局部覆盖与浮层表面
    ├── test_content.py    内容组件布局/像素/状态/语义色调/局部覆盖/ContainerMode/reduced 回退/token 尺寸
    ├── test_patheditor.py 路径列表编辑器状态机/布局/按钮边界/平面行/过渡进度/禁用/局部覆盖/回退
    └── test_data.py       数据展示组件（Menu/Table/CodeCard/Chart）布局/像素/状态/局部覆盖/
                           ContainerMode/reduced 回退/token 尺寸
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

### 高级输入与浮层（`inputs.py` / `overlays.py`）

以下控件对齐 Go 参考实现（`platforms/go/inputs.go`、`platforms/go/overlays.go`），全部内嵌 `Component`，状态字段由宿主驱动，辅助方法只做确定性状态切换，不包含事件循环或动画计时器。

- `AetherTextField`：字段 `placeholder` / `text` / `hovered` / `pressed` / `disabled` / `show_focus_ring` / `invalid`；空 `text` 时显示 muted 占位，否则显示 text 文本（超宽按位图字宽截断 `fit_text_width`）；悬停/按下叠加表面遮罩与方向柔影变化，焦点环走 accent、非法态改用 `dangerSoft` 填充并把焦点环切为 `danger`，禁用整体 55% 透明。默认尺寸 `240 × (density.control_height + 2 × CONTROL_CHROME)`（`FIELD_PREFERRED_WIDTH = SPACING[6] * 5`、`INPUT_HORIZONTAL_PADDING = SPACING[2]`）。
- `AetherTextArea`：字段 `placeholder` / `text` / `rows`（默认 3，≤0 回退 3）/ `hovered` / `pressed` / `disabled` / `show_focus_ring` / `invalid`；`text` 按 `\n` 分行，超宽行按位图字宽硬折行（`wrap_text_lines`），超出内容区按行裁切；最小内容高为 `round(control_height × 2.5)`（对齐 Web `.ae-textarea` min-height），实际内容高取 `max(最小高, rows × CONTROL.line_height + 2 × TEXT_AREA_VERTICAL_PADDING)`，宽度 240。
- `AetherSelect`：字段 `placeholder` / `options`（`SelectOption(label, disabled)`）/ `selected_index` / `highlighted_index` / `open` / `open_progress` / `hovered` / `pressed` / `disabled` / `show_focus_ring` / `menu_rect`；方法 `add_option` / `add_disabled_option` / `add_option_with_enabled` / `option_count` / `option_label` / `option_enabled` / `select_index`（禁用项返回 `False`）/ `clear_selection` / `selected_label` / `set_highlighted_index` / `set_open` / `toggle_open` / `open_list` / `close_list` / `set_open_progress` / `highlight_first` / `highlight_last` / `move_highlight`（跳过禁用项并循环）/ `commit_highlighted` / `preferred_size` / `menu_preferred_size` / `visible_row_count` / `max_visible_rows` / `effective_open_progress` / `menu_bounds` / `draw` / `draw_menu`。闭合框含占位/选中标签与箭头，箭头随 `open_progress` 从 0° 旋转到 180°（焦点或展开时转为主色）；下拉列表由 `draw_menu` 独立绘制在 `menu_bounds()`（默认紧贴闭合框下方，也可设置 `menu_rect`），浮层使用 float 阴影并保持自身表面，宽度下限 192、行高 36、内边距 6、最大高 320（最多 8 行可见，随高亮/选中索引自动滚动）。选中项以 10% 主色淡染 + 3×24 主色竖条 + 主色文字表示，禁用项文字为 60% muted，高亮行叠加 1.5× 悬停遮罩；打开进度驱动淡入、4px 上移与 0.98→1 缩放。
- `AetherDialog`：字段 `title` / `message`（支持 `\n` 多行）/ `actions` / `open` / `progress` / `backdrop` / `backdrop_override` / `hovered` / `pressed` / `disabled` / `show_focus_ring`；方法 `add_action` / `show` / `hide` / `set_open` / `set_progress` / `set_backdrop` / `set_backdrop_opacity` / `clear_backdrop_opacity` / `effective_backdrop_opacity` / `preferred_size` / `card_bounds` / `close_bounds` / `draw`。遮罩档 `DialogBackdrop`：`DEFAULT` 跟随当前透明档的 `dialogBackdropOpacity`（mica/reduced 0.42、frosted 0.34、ultra 0.26）、`SUBTLE` 0.24、`STRONG` 0.62、`NONE` 0（不绘制遮罩）；`set_backdrop_opacity` 提供 0..1 精确覆盖并自动钳制，`clear_backdrop_opacity` 恢复预设；浅色遮罩墨色 `#11152d`、深色 `#000000`。面板最大宽 520、四周安全边距 16、面板圆角（`RadiusShape.PANEL`），标题（sectionTitle 单行）、多行消息（body 行高 26）、24×24 关闭按钮（悬停/按下叠色并变为主色叉号，`show_focus_ring` 在关闭按钮外绘制焦点环）、右对齐操作区（最后一个动作自动为主按钮，其余为表面次按钮）；`progress` 驱动遮罩淡入、面板 0.98→1 缩放与 8px 上移；禁用整体 55% 透明。
- `AetherToast`：字段 `text`（支持 `\n` 多行）/ `tone`（`ToastTone.INFO` / `SUCCESS` / `WARNING` / `DANGER`）/ `active` / `leaving` / `progress` / `duration_ms`（默认 4000ms）/ `timer_progress`；方法 `show` / `begin_dismiss` / `dismiss` / `set_progress` / `set_duration`（负数钳制为 0）/ `set_timer_progress` / `remaining_fraction`（= `1 - timer_progress`）/ `preferred_size` / `draw`。四档语义配色与 Alert 一致（info 为表面 + accent 圆点，success/warning/danger 使用对应 soft 底、语义文字与 8px 圆点）；宽度下限 384（`SPACING[6] * 8`）、最小高 48（`SPACING[6]`）、float 阴影；`progress` 驱动淡出、8px 上移与 0.98→1 缩放，`begin_dismiss` 标记离场但仍按进度绘制，`dismiss` 清空 active；`duration_ms` / `timer_progress` / `remaining_fraction()` 为宿主定时器驱动的状态字段。
- `font.py` 新增 `fit_text_width(text, size, max_width)`（按位图字宽截断）与 `wrap_text_lines(text, size, max_width)`（按 `\n` 分行并按字宽硬折行），供输入控件复用。
- 新增 token 派生常量：`FIELD_PREFERRED_WIDTH = SPACING[6] * 5`、`INPUT_HORIZONTAL_PADDING` / `TEXT_AREA_VERTICAL_PADDING` / `SELECT_ITEM_RIGHT_PADDING` / `DIALOG_ACTION_PADDING` = `SPACING[2]`、`TEXT_AREA_MIN_HEIGHT_FACTOR = 2.5`、`TEXT_AREA_DEFAULT_ROWS = 3`、`SELECT_MENU_MIN_WIDTH = SPACING[6] * 4`、`SELECT_TEXT_LEFT_INSET = SPACING[2] + SPACING[1]`、`SELECT_SELECTED_BAR_INSET = SPACING[0]`、`SELECT_SELECTED_BAR_HEIGHT = SPACING[4]`、`SELECT_MENU_OFFSET_Y = SPACING[0]`、`DIALOG_EDGE_MARGIN = SPACING[3]`、`DIALOG_CLOSE_SIZE = SPACING[4]`、`DIALOG_HEADER_BODY_GAP = SPACING[2]`、`DIALOG_ACTIONS_GAP = SPACING[3]`、`DIALOG_ACTION_GAP = SPACING[0]`、`DIALOG_OFFSET_Y = SPACING[1]`、`TOAST_PREFERRED_WIDTH = SPACING[6] * 8`、`TOAST_MIN_HEIGHT = SPACING[6]`、`TOAST_PADDING_V` / `TOAST_CONTENT_GAP` / `TOAST_DOT_SIZE` / `TOAST_ENTER_OFFSET_Y` 取 `SPACING[1/2]`、`TOAST_PADDING_H = SPACING[3]`；`DIALOG_SCALE_START` / `TOAST_ENTER_SCALE_START` / `SELECT_MENU_SCALE_START` 取 `MOTION_PRESS_SCALE = 0.98`；`SELECT_ROW_HEIGHT = 36`、`SELECT_MENU_PADDING = 6`、`SELECT_MAX_MENU_HEIGHT = 320`、`SELECT_CHEVRON_*`、`DIALOG_MAX_WIDTH = 520` 对齐 Web 控件尺寸。
- 浮层表面语义：`AetherSelect.draw_menu` 的下拉列表、`AetherDialog` 遮罩/面板与 `AetherToast` 均保持自身表面并忽略 `ContainerMode`（无论 OFF/ON 输出一致）；`AetherDialog` 的遮罩仍随 `progress` 与透明度档/预设变化。

### 内容组件与路径列表（`content.py` / `patheditor.py`）

以下组件对齐 Go 参考实现（`platforms/go/content.go`、`platforms/go/detail.go`、`platforms/go/patheditor.go`），全部内嵌 `Component`，状态与过渡进度由宿主驱动，不包含事件循环或动画计时器。根容器外壳遵循 `ContainerMode`（默认 `OFF`：不绘制背景/洗色/模糊/阴影，但图标、文本、封面、行与按钮仍绘制；`ON` 时恢复完整玻璃容器外壳），局部 surface / transparency / radius / container 覆盖优先于主题，置 `None` 恢复跟随。无实线边框、无内阴影、单向柔影（右下偏移）；内部条目/行仅用平面填充，不叠加背景模糊。

- `StatusTone`：`NEUTRAL` / `SUCCESS` / `WARNING` / `DANGER`（`key` 与 `from_key`；`status_tone_from_key` 忽略大小写与空白，未知回退 `NEUTRAL`）。语义色映射复用 Palette：`SUCCESS -> success + successSoft + mint`、`WARNING -> warning + warningSoft + peach`、`DANGER -> danger + dangerSoft + dangerSoft`、`NEUTRAL -> text + soft + mist/peach`。
- `AetherEmptyState`：字段 `title` / `description`（支持 `\n` 多行）/ `icon`（`EmptyStateIcon.INBOX` / `SEARCH` / `ALERT` / `CHECK`，`from_key` 支持 `alert|warning|danger`、`check|success` 别名）/ `tone` / `actions`（`EmptyStateAction(label, variant)`）。方法 `add_action` / `description_lines` / `action_width` / `action_height` / `action_rows` / `block_height` / `preferred_size` / `compute_layout` / `draw`。48px 语义图标圆盘（默认 accent 墨色 + `soft` 底， tonal 时走语义色）、粗体标题、居中多行 muted 描述与自动换行的操作按钮行；首选内容宽 384（`SPACING[6] * 8`），块内容在可用高度内垂直居中，图标/标题/描述/按钮均按位图字宽截断或折行。
- `AetherStat`：字段 `label` / `value` / `trend` / `trend_tone` / `meta` / `footer`。方法 `trend_width` / `header_height` / `content_height` / `preferred_content_width` / `preferred_size` / `compute_layout` / `draw`。头部左侧 muted 粗体标签 + 右侧圆角趋势胶囊（高 24 = `SPACING[4]`、水平内边距 8 = `SPACING[1]`、`trend_tone` 决定 soft 底与语义文字色，`NEUTRAL` 用 `softOpacity`）、大号 pageTitle 数值、可选元信息与底部说明（caption muted）；首选内容宽 240（`SPACING[6] * 5`）。
- `AetherSummary`：字段 `title` / `note`（支持 `\n` 多行）/ `items`（`SummaryItem(key, value, meta, tone)`，`meta` 支持 `\n` 多行）。方法 `add_item` / `add_item_with_meta` / `item_count` / `header_layout` / `item_height` / `preferred_content_width` / `preferred_size` / `effective_size` / `item_bounds` / `compute_layout` / `draw`。标题与说明在同一行放得下时右对齐，放不下时说明折到标题下方（间距 4 = `SPACING[0]`）；键值条目为平面 `soft` 软底行（control 圆角，无模糊/无阴影），左侧 caption 粗体键与可选 meta（键与 meta 上下排、间距 4），右侧右对齐 body 粗体值并跟随条目 `tone` 语义色；条目间距 8、内边距 8×12、键值间距 12，首选内容宽 336（`SPACING[6] * 7`）。
- `AetherDetailHeader`：字段 `eyebrow` / `title` / `description` / `meta` / `actions`（`DetailHeaderAction(label, variant)`）/ `cover_image`（`CoverImage(width, height, pixels)`，RGBA 直通字节，宿主提供）/ `cover_progress`。方法 `set_meta` / `add_meta` / `clear_meta` / `meta_count` / `add_action` / `clear_actions` / `action_count` / `set_cover_image` / `set_cover_progress` / `compute_geometry` / `preferred_size` / `layout_width` / `is_stacked_layout` / `cover_bounds` / `content_bounds` / `draw`。封面为 160px 方形（窄宽叠排 112px，`RadiusShape.PANEL`、独立 soft 玻璃底 + 单向柔影，始终绘制而不受根容器开关影响），默认绘制原创建模折叠棱镜占位（四象限三角 + 中心菱形半透明 muted 多边形）；设置 `CoverImage` 后按 cover 裁切 + 双线性采样与 `cover_progress`（0..1）淡入，`ReducedMotion` 下 `set_cover_image` 直接结算为 1。眉标大写（caption muted 粗体）、标题按位图字宽粗体折行（pageTitle 28）、描述折行（body 16，最大宽 768 = `SPACING[6] * 16`）、meta 流式换行排布（control 14、列间距 12、行间距 6）、操作按钮行自动换行（间距 8、额外上边距 4、最小宽 48、水平内边距 16）。宽排阈值：内容宽小于封面 160 + 间距 20 + 最小内容宽 256（`SPACING[6] * 5 + SPACING[3]`）时封面在上、内容在下叠排。首选总宽 480（`SPACING[6] * 10`）+ 内边距。
- `AetherPathListEditor`：字段 `label` / `placeholder` / `add_label` / `empty_title` / `empty_description` / `empty_error` / `edit_label` / `remove_label` / `save_label` / `cancel_label`（默认 ASCII 文本，可由宿主改为本地化文本）、`items` / `disabled` / `input`、`adding` / `enter_progress`、`editing` / `editing_index` / `edit_buffer` / `edit_invalid` / `edit_progress`、`removing` / `removing_index` / `removing_value` / `remove_progress`、`error_visible` / `error_message` / `error_progress`、`hover_index`。方法 `set_items` / `item_count` / `count_text`（`1 ITEM` / `N ITEMS`）/ `add` / `submit_add` / `start_edit` / `commit_edit` / `cancel_edit` / `remove` / `show_error` / `clear_error` / `set_error_progress` / `set_enter_progress` / `set_edit_progress` / `set_remove_progress` / `finish_transitions` / `is_editing` / `leaving_visible` / `empty_visible` / `content_inset` / `row_height` / `row_button_height` / `button_width` / `index_width` / `count_pill_width` / `empty_lines` / `empty_height` / `required_content_width` / `compute_layout` / `effective_size` / `preferred_size` / 边界查询 `row_bounds` / `add_button_bounds` / `edit_button_bounds` / `remove_button_bounds` / `edit_input_bounds` / `save_button_bounds` / `cancel_button_bounds` / `empty_bounds` / `draw`。布局：24px 头部（粗体标题 + 右侧计数胶囊）、8px 间距的输入框 + 主色添加按钮、可选 danger 错误行、条目行（12px 左内边距 / 8px 右内边距、24px 序号徽章、平面 `soft` 软底、control 圆角、右侧 `EDIT` / `REMOVE` 平面按钮；编辑态替换为输入框 + `SAVE` / `CANCEL`，非法态输入框改 `dangerSoft` 底 + `danger` 文本）、空状态平面 `soft` 软底卡片（标题 + 多行描述居中）。`add` 空白输入触发 `empty_error` 并保持原状；成功后 `adding=True` 且 `enter_progress=1`（`ReducedMotion` 下直接结束进入过渡）；`remove` 删除条目并快照 `removing_value`（`ReducedMotion` 下跳过离场过渡）；`set_enter_progress(1)` 清除 `adding`、`set_remove_progress(1)` 清除 `removing` 快照，`finish_transitions` 将所有进度结算到完成值。`disabled` 时忽略 `add` / `start_edit` / `commit_edit` / `remove` 并整体按 55% 透明绘制。首选最小内容宽 480（`SPACING[6] * 10`），会随长条目/编辑缓冲/空状态文本/离场快照自动加宽；行高取 `density.control_height`，行按钮高取 `max(row_height - SPACING[2], 24)`。
- 复用辅助：`wrap_text_width`（保留 `\n`、优先在空格折行、长 token 按字符硬折行，供详情头/装饰文本使用）、`draw_text_right`、`paint_glass_button_shape`（空态/详情头/添加按钮共用的紧凑玻璃按钮形状，单向柔影 + 玻璃底 + 居中截断文本）、`paint_ring` / `paint_polygon`（空态搜索圆环与详情封面棱镜抗锯齿装饰）；`CoverImage` 为标准库友好的 RGBA 像素载体（`width` / `height` / `pixels`，`pixel(x, y)` 越界返回透明）。
- 新增 token 派生常量：`EMPTY_STATE_PREFERRED_WIDTH = SPACING[6] * 8`、`EMPTY_STATE_ICON_SIZE = SPACING[6]`、`EMPTY_STATE_GAP = SPACING[2]`、`EMPTY_STATE_ACTION_GAP = SPACING[1]`、`EMPTY_STATE_MIN_ACTION_WIDTH = SPACING[6]`、`EMPTY_STATE_ACTION_PADDING_H = SPACING[3]`、`STAT_PREFERRED_WIDTH = SPACING[6] * 5`、`STAT_TREND_HEIGHT = SPACING[4]`、`STAT_TREND_PADDING_H` / `STAT_HEADER_GAP = SPACING[1]`、`STAT_GAP = SPACING[0]`、`SUMMARY_PREFERRED_WIDTH = SPACING[6] * 7`、`SUMMARY_HEADER_GAP` / `SUMMARY_KEY_GAP` / `SUMMARY_ITEM_PADDING_H = SPACING[2]`、`SUMMARY_ITEM_GAP` / `SUMMARY_ITEM_PADDING_V = SPACING[1]`、`SUMMARY_META_GAP` / `SUMMARY_HEADER_WRAP_GAP = SPACING[0]`、`DETAIL_MIN_CONTENT_WIDTH = SPACING[6] * 5 + SPACING[3]`、`DETAIL_PREFERRED_INNER_WIDTH = SPACING[6] * 10`、`DETAIL_DESCRIPTION_MAX_WIDTH = SPACING[6] * 16`、`DETAIL_META_COLUMN_GAP = SPACING[2]`、`DETAIL_CONTENT_BLOCK_GAP` / `DETAIL_ACTIONS_GAP = SPACING[1]`、`DETAIL_ACTIONS_EXTRA_TOP = SPACING[0]`、`DETAIL_ACTION_PADDING_H = SPACING[3]`、`DETAIL_MIN_ACTION_WIDTH = SPACING[6]`，字体尺寸/行高取 `TypographyRole`（`DETAIL_EYEBROW_*` caption、`DETAIL_TITLE_*` pageTitle、`DETAIL_DESCRIPTION_*` body、`DETAIL_META_*` control，`DETAIL_COVER_SIZE = 160`、`DETAIL_COVER_SIZE_SMALL = 112`、`DETAIL_CONTENT_GAP = 20`、`DETAIL_META_ROW_GAP = 6`、`DETAIL_PLACEHOLDER_HALF = 0.28` 对齐 Web/JVM/Go）；`PATH_EDITOR_MIN_WIDTH = SPACING[6] * 10`、`PATH_EDITOR_SECTION_GAP`、`PATH_EDITOR_ROW_INLINE_GAP`、`PATH_EDITOR_INPUT_PADDING_H`、`PATH_EDITOR_ROW_BUTTON_PAD_H` 取 `SPACING[2]`，`PATH_EDITOR_ADDER_GAP`、`PATH_EDITOR_ROW_PADDING_RIGHT` 取 `SPACING[1]`，`PATH_EDITOR_ROW_GAP` / `PATH_EDITOR_ACTION_GAP` / `PATH_EDITOR_EMPTY_GAP` / `PATH_EDITOR_ROW_TRANSLATE` / `PATH_EDITOR_ERROR_TRANSLATE` 取 `SPACING[0]`，`PATH_EDITOR_HEADER_HEIGHT` / `PATH_EDITOR_INDEX_HEIGHT` / `PATH_EDITOR_INDEX_MIN_WIDTH` / `PATH_EDITOR_ROW_BUTTON_MIN_H` 取 `SPACING[4]`，`PATH_EDITOR_EMPTY_PADDING_H` 取 `SPACING[3]`，`PATH_EDITOR_MIN_BUTTON_WIDTH = SPACING[6]`，`PATH_EDITOR_BUTTON_FONT_SIZE` / `PATH_EDITOR_VALUE_FONT_SIZE = 13`，`PATH_EDITOR_DISABLED_OPACITY = DISABLED_ALPHA`（0.55）。

### 数据展示组件（`menu.py` / `table.py` / `codecard.py` / `chart.py`）

以下组件对齐 Go 参考实现（`platforms/go/menu.go`、`platforms/go/table.go`、`platforms/go/codecard.go`、`platforms/go/chart.go`），全部内嵌 `Component`，状态与过渡进度由宿主驱动，不包含事件循环或动画计时器。无实线边框、无内阴影；阴影为单向柔影（右下偏移）。

- `AetherMenu`：`MenuItem(label, disabled)`；字段 `items` / `min_width` / `row_height` / `padding` / `max_height` / `selected_index` / `hover_index` / `focus_index` / `show_focus_ring` / `disabled` / `open` / `open_progress` / `rect`；方法 `add_item` / `add_disabled_item` / `item_count` / `item_label` / `item_disabled` / `item_enabled` / `select`（禁用项返回 `False`）/ `clear_selection` / `selected_label` / `set_hovered_index` / `set_focus_index` / `focus_first` / `focus_last` / `move_focus`（循环并跳过禁用项）/ `set_open` / `toggle_open` / `show` / `hide` / `set_open_progress` / `effective_open_progress` / `max_visible_rows` / `visible_row_count` / `visible_start_row` / `preferred_size` / `effective_size` / `row_bounds` / `item_index_at` / `draw`。浮层菜单始终绘制自身浮动表面（float 阴影 + 玻璃底），**不受 `ContainerMode` 控制**（OFF/ON 输出一致），支持局部 surface / transparency / radius 覆盖；选中行以 10% 主色淡染 + 3×24 主色竖条 + 主色文字表示，悬停/焦点行叠加放大 1.5 倍遮罩并切为 accent 文字，禁用项 muted 60%；`open_progress` 驱动淡入、4px 上移与 0.98→1 缩放；超过 `max_visible_rows`（默认最大高 320、行高 36、内边距 6、最小宽 192）时围绕焦点/选中/悬停项自动滚动可见窗口。
- `AetherTable`：`TableAlign`（`LEFT` / `CENTER` / `RIGHT`，别名 `TableAlignLeft` 等）/ `TableColumn(title, width, align)` / `TableRow(cells, disabled)`；字段 `columns` / `rows` / `hover_row` / `selected_row` / `empty_text`（默认 `NO DATA`）/ `rect`；方法 `add_column`（`width <= 0` 按最宽表头/单元格 + 16×2 内边距自动拟合，下限 48）/ `add_row` / `add_row_with_disabled` / `column_count` / `row_count` / `set_hover_row` / `select_row`（禁用行返回 `False`）/ `clear_selected_row` / `header_height` / `row_height` / `table_radius` / `preferred_column_widths` / `preferred_size` / `compute_layout` / `column_widths` / `row_bounds` / `cell_bounds` / `row_at` / `draw`。表头行高 `caption 18 + 12×2 = 42`、数据行高 `control 20 + 12×2 = 44`、空状态高 72；根表面、表头 `mist` 填充、奇数行斑马 `surface` 填充、选中行 18% 主色与悬停行主色遮罩**遵循 `ContainerMode`（默认 OFF：不绘制外壳/表头填充/行填充，但文字与布局保留；ON 时恢复完整玻璃外壳并按透明档取 `tableHead/tableRow/tableHover` 不透明度）**；局部 `surface/transparency/radius/container` 覆盖优先于主题，`reduced` 回退为实色；禁用行文字为 muted 60%；圆角按 `radius` 轴走 panel（default 16 / subtle 10 / none 0）。
- `AetherCodeCard`：字段 `title`（默认 `CODE`）/ `language`（默认 `text`，`set_language` 去空白且空值归一回 `text`）/ `meta` / `code` / `line_numbers` / `wrap` / `copied` / `disabled` / `copy_hovered` / `copy_focus` / `scroll_x` / `copy_action` / `rect`；方法 `set_copy_action` / `perform_copy`（禁用返回 `False`，成功置 `copied=True` 并触发回调）/ `reset_copied` / `copy_label` / `char_advance` / `char_width` / `lines`（统一 `\r\n` / `\r` 为 `\n`）/ `expand_tabs`（tab 宽 4）/ `line_count` / `line_height`（20）/ `gutter_width` / `content_inset` / `code_text_width` / `wrap_segments` / `visual_row_count` / `natural_code_width` / `badge_width` / `copy_width` / `header_required_width` / `preferred_size` / `effective_size` / `copy_bounds` / `code_bounds` / `max_line_width` / `max_scroll_x` / `set_scroll_x` / `scroll_by` / `effective_scroll_x` / `stripe_color` / `gutter_line_color` / `draw`。头部从左到右为语言徽章（微圆角玻璃徽章）、粗体标题、可选 muted 元信息与右侧复制胶囊（`COPY CODE` / `COPIED`，复制态切 `successSoft` + `success` 文本并绘焦点环）；代码区固定 14px 等宽步进（位图字宽 12）、行高 20，左侧行号列右对齐并在其右侧绘制 1px 竖向分隔线（主题墨色 18%），奇偶行以浅色条纹区分（浅色 `#4a587c` 3% / 深色 `#e6eaff` 4%，按源码行号 1、3、5… 着色）；`wrap=True` 时在代码列内硬折行并保持行号列，`wrap=False` 时 `scroll_x` 在 `0..max_scroll_x` 钳制并横向裁剪文本；代码视口最高 384、内容宽下限 384、折行首选宽 480；根卡片外壳**遵循 `ContainerMode`（默认 OFF：不绘卡片背景/洗色/阴影，但头部、徽章、复制胶囊与代码区仍绘制）**；局部 `surface/transparency/radius/container` 覆盖优先于主题，`reduced` 回退实色；禁用整体 55% 透明。
- `AetherChart`：`ChartType`（`LINE` / `AREA` / `BAR` / `SPARKLINE`，`key` / `from_key`，别名 `ChartLine` 等）/ `ChartSeries(name, values)` / `ChartMissing`（`float("nan")`）/ `chart_value_missing`（NaN / ±Inf / None 缺测）；字段 `chart_type` / `title`（默认 `TREND`）/ `unit` / `labels` / `series` / `hidden` / `selected_index` / `rect`；方法 `set_labels` / `series_count` / `add_series(name, values, *extra)`（名称非空唯一、最多 4 条、长度必须等于 `labels` 长度，空标签仅接受空序列，被拒返回 -1）/ `set_series_values` / `value_at`（缺测返回 `(0.0, False)`）/ `is_series_hidden` / `set_series_hidden` / `toggle_series`（至少保留一条可见系列）/ `visible_series` / `series_color`（依次取色卡 `dataBlue/dataRose/dataTeal/dataSlate` 并循环）/ `series_dash` / `effective_selected_index`（未选时默认最后一个标签）/ `set_selected_index` / `selected_label` / `has_visible_data` / `summary_text`（选中标签 + 可见系列值/`MISSING`，缺省 `NO DATA`）/ `content_inset` / `chart_title` / `legend_items` / `preferred_size` / `effective_size` / `draw`。标准库栅格绘制：线图/面积图/柱状图/迷你图，`NaN`/`Inf`/`None` 断线；绘图区网格为 20% muted 虚线（3/4 虚线节奏），正负跨度时绘制 35% 零基线；折线/面积描边 2.5px（面积填充 12%）、柱组最大宽 90、迷你图无坐标轴/时间标签且绘图区最小高 64（其余 192）；轴标签 max/mid/min 在绘图区左侧右对齐，时间标签显示首尾标签，少于 2 条系列时隐藏图例，否则绘制 24px 色条 + 名称并给隐藏系列加删除线/40% 淡化；底部显示摘要行；根外壳**遵循 `ContainerMode`（默认 OFF：仅绘制图表内容，不绘外壳）**，局部 `surface/transparency/radius/container` 覆盖优先于主题，`reduced` 回退实色。
- 新增 token 派生常量：`MENU_DEFAULT_MIN_WIDTH = SPACING[6] * 4`、`MENU_DEFAULT_ROW_HEIGHT = 36`、`MENU_DEFAULT_PADDING = 6`、`MENU_DEFAULT_MAX_HEIGHT = 320`、`MENU_ITEM_RIGHT_PADDING = SPACING[2]`、`MENU_ITEM_LEFT_INSET = SPACING[2] + SPACING[1]`、`MENU_SELECTED_BAR_INSET = SPACING[0]`、`MENU_SELECTED_BAR_WIDTH = 3`、`MENU_SELECTED_BAR_HEIGHT = SPACING[4]`、`MENU_DISABLED_ITEM_ALPHA = 0.6`、`MENU_SELECTED_ROW_TINT_ALPHA = 0.10`、`MENU_HOVER_OVERLAY_SCALE = 1.5`、`MENU_SCALE_START = 0.98`、`MENU_OFFSET_Y = SPACING[0]`；`TABLE_CELL_PADDING_BLOCK = SPACING[2]`、`TABLE_CELL_PADDING_INLINE = SPACING[3]`、`TABLE_MIN_COLUMN_WIDTH = SPACING[6]`、`TABLE_EMPTY_HEIGHT = 72`、`TABLE_SELECTED_ROW_TINT_ALPHA = 0.18`、`TABLE_DISABLED_ROW_ALPHA = 0.6`；`CODE_FONT_SIZE = 14`、`CODE_LINE_HEIGHT = 20`、`CODE_HORIZONTAL_PADDING` / `CODE_GUTTER_NUMBER_PADDING` / `CODE_HEADER_GAP` = `SPACING[1]`、`CODE_HEADER_HEIGHT = SPACING[4] + SPACING[1]`、`CODE_TOP_GAP = SPACING[3]`、`CODE_BADGE_HEIGHT` / `CODE_COPY_HEIGHT = 24`、`CODE_BADGE_PADDING_H = 9`、`CODE_COPY_PADDING_H = SPACING[2]`、`CODE_MIN_CONTENT_WIDTH` / `CODE_MAX_CODE_HEIGHT = SPACING[6] * 8`、`CODE_PREFERRED_WIDTH = SPACING[6] * 10`、`CODE_TAB_SIZE = 4`、`CODE_STRIPE_LIGHT_ALPHA = 0.03`、`CODE_STRIPE_DARK_ALPHA = 0.04`、`CODE_GUTTER_LINE_ALPHA = 0.18`；`CHART_PREFERRED_WIDTH = SPACING[6] * 10`、`CHART_PLOT_HEIGHT = 192`、`CHART_SPARKLINE_PLOT_HEIGHT = 64`、`CHART_MAX_SERIES = 4`、`CHART_FRAME_GAP = SPACING[3]`、`CHART_SPARKLINE_FRAME_GAP` / `CHART_AXIS_GAP` = `SPACING[1]`、`CHART_LEGEND_TOP_GAP` / `CHART_SUMMARY_GAP` = `SPACING[2]`、`CHART_LEGEND_ITEM_GAP = SPACING[3]`、`CHART_LEGEND_ROW_GAP` / `CHART_TIMES_GAP = SPACING[0]`、`CHART_SWATCH_WIDTH = 24`、`CHART_SWATCH_TEXT_GAP = 6`、`CHART_AREA_FILL_ALPHA = 0.12`、`CHART_GRID_ALPHA = 0.20`、`CHART_BASELINE_ALPHA = 0.35`、`CHART_SERIES_STROKE = 2.5`、`CHART_LINE_PAD_X = 12`、`CHART_BAR_MAX_GROUP = 90`、`CHART_GRID_DASH_ON/OFF = 3/4`、`CHART_HIDDEN_ALPHA = 0.4`。

所有组件均内嵌 `Component`，`set_surface_mode_override` / `set_transparency_override` / `set_radius_mode_override` / `set_container_mode_override` 局部覆盖优先于主题，置 `None` 恢复跟随；复用同一 painter / font / Palette / Density / Motion 值，不绘制实线边框与内阴影。

## 绘制核心说明

- 全部绘制基于标准库：`zlib` / `struct` 手写 PNG 编码器（RGBA 8-bit、filter 0、chunk CRC32），`math` 负责 SDF 与渐变；不导入第三方图形库或其它平台运行时。
- `Canvas` 为直通 alpha 的 RGBA `bytearray`；`encode_png` / `Canvas.to_png_bytes()` / `Canvas.save_png()` 输出标准 PNG。
- 圆角通过抗锯齿 SDF 蒙版合成（仅圆角区域需 `hypot` 求值，其余内部像素全覆 盖）；柔影按 `ShadowSpec` 的偏移、模糊、扩散与不透明度做圆角距离衰减，只向右下外扩；玻璃面先铺基础填充，再叠加 115° 三停靠 wash 渐变与左上角高光；焦点环为外偏 3px 的虚线 accent 描边与短方向柔影；不绘制实线边框与内阴影。
- 位图字体：内置 5×7 位图字体（ASCII，小写映射为大写）；非 ASCII 字符渲染为占位方框，仅保证布局稳定。展示示例因此采用英文文本，中文说明见本 README。
- 标准库无法对背景做真实高斯模糊，`blur_radius` 作为逻辑参考值保留；宿主可选择开启 `with_backdrop_blur_available(True)` 将半透明填充静态叠加到自绘环境背景上，库默认采用实色无障碍回退。

## 已知限制

- **无事件循环与动画计时器**：Python 包是即时绘制库，不包含鼠标/键盘事件分发、焦点遍历或计时器。`AetherButton.press_scale`、`AetherSwitch.knob_progress`、`AetherSelect.open_progress`、`AetherDialog.progress`、`AetherToast.progress` / `timer_progress` / `duration_ms` 等均为可写状态；宿主可结合 `ease` / `release_ease` / `MOTION_*` 与 `reduced_motion` 自行驱动过渡和自动关闭计时。`press()` / `release()` / `set_checked()` / `toggle()` / `set_knob_progress()` / `move_highlight()` / `commit_highlighted()` / `show()` / `hide()` / `begin_dismiss()` / `dismiss()` 只做确定性的状态切换。`AetherPathListEditor` 的 `adding` / `editing` / `removing` 与 `enter_progress` / `edit_progress` / `remove_progress` / `error_progress`，以及 `AetherDetailHeader.cover_progress`，同样由宿主驱动时间曲线；Enter/Escape 等键盘事件由宿主映射为 `submit_add()` / `commit_edit()` / `cancel_edit()` / `start_edit()` / `remove()` 调用，组件不内嵌事件循环或焦点遍历。`AetherMenu` 的 `open_progress`、`AetherChart` 的 `hidden` / `selected_index` 与 `AetherCodeCard` 的 `copied` / `scroll_x` 均为宿主可写状态，辅助方法仅做确定性切换（如 `move_focus()` / `toggle_series()` / `perform_copy()` / `set_scroll_x()`）。`AetherPathListEditor.remove` 默认把进度设为 1（立即结算），宿主需在调用后先把 `remove_progress` 调低再按 `ease` 驱动到 1 才能看到离场行。`AetherDetailHeader` 的 `CoverImage` 只接收原始 RGBA 像素数据（`width` / `height` / `pixels`），标准库不含图片文件解码器，宿主需自行解码后传入。
- **位图字体**：内置 5×7 字体仅覆盖 ASCII（小写映射为大写），非 ASCII 渲染为占位方框；文本宽度以 `measure_text` 为准。`AetherTextArea` 对超宽行按位图字宽硬折行，`AetherDetailHeader` / `wrap_text_width` 优先在空格折行并对长 token 逐字符折行（无 CJK 断行规则），其余控件超宽文本按 `fit_text_width` 截断；位图字体没有真正的等宽下伸部/词法着色。`AetherDetailHeader`、`AetherSummary`、`AetherAlert` 等按位图字宽截断或折行（`fit_text_width` / `wrap_text_width`），不包含 CJK 断行规则。
- **组件子集**：本包实现 tokens/主题/色卡/表面解析/ContainerMode/缓动/绘制核心、五个基础组件（`GlassCard` / `AetherButton` / `AetherBadge` / `AetherSwitch` / `AetherLabel`）、六个交互控件（`AetherCheckbox` / `AetherRadio` + `AetherRadioGroup` / `AetherSlider` / `AetherProgress` / `AetherAlert` / `AetherTabs`）、五个高级输入/浮层控件（`AetherTextField` / `AetherTextArea` / `AetherSelect` / `AetherDialog` / `AetherToast`）、五个内容/路径组件（`AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader` / `AetherPathListEditor`）与四个数据展示组件（`AetherMenu` / `AetherTable` / `AetherCodeCard` / `AetherChart`）；Go 包中的抽屉、内容面板（content panel）、骨架、加载指示器与布局外壳（topbar/bottombar/sidebar 等）不在本包范围内。
- **交互状态由宿主驱动**：控件提供确定性状态辅助（`toggle` / `move_selection` / `increment` / `set_value` / `move_highlight` / `commit_highlighted` 等），但不含鼠标/键盘事件分发、焦点遍历、拖拽或计时器；`check_progress` / `selection_progress` / `displayed_fraction` / `displayed_value` / `thumb_scale` / `open_progress` / `progress` / `timer_progress` 需宿主按 `ease` / `MOTION_*` / `reduced_motion` 驱动。`AetherTabs.tab_index_at` 使用控件局部坐标，命中测试不包含滚动；`AetherSelect` 的菜单默认绘制在 `menu_bounds()`，超过 8 行时仅通过高亮/选中索引自动滚动，不处理滚轮事件。
- **无真实模糊与背景采样**：半透明档仅在宿主开启 `with_backdrop_blur_available(True)` 时近似静态透出；不是真实高斯模糊，也不保证与 Web / JVM / Go 逐像素一致。
- **只读即时绘制**：`Canvas` 不提供撤销、图层树、文本选择、滚动或命中测试；文本编辑（光标/选区/输入法）、下拉列表定位与滚动、对话框焦点陷阱、Toast 自动关闭计时均由宿主维护并调用组件绘制。
