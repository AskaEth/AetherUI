# Aether UI Web · 组件目录与 API

本文件随 npm 包与静态发行包分发，列出 `dist/aether.css`、`dist/aether.js` 与 `dist/media/` 提供的全部通用组件、CSS 类和 JavaScript API，并给出最小用法与组合说明。组件行为、键盘操作和无障碍细节见源码仓库的 [组件说明](../../docs/components.md)；设计值见 [设计语言](../../docs/design-language.md)。

## 包内文件与加载顺序

| 文件 | 用途 |
| --- | --- |
| `dist/aether.css` | 全部组件样式，已内置设计变量 |
| `dist/aether.js` | 交互增强经典脚本，暴露 `window.Aether`，用 `defer` 加载 |
| `dist/aether-tokens.css` | 仅设计变量；只使用变量表时单独引用 |
| `dist/aether-palettes.css` | 五套柔彩色卡；在 `aether.css` 之后加载 |
| `dist/media/player.js` | 媒体播放核心，注册 `Aether.media.createPlayer` |
| `dist/media/transport.css`、`transport.js` | 播放控制条与迷你播放条，注册 `Aether.media.mountTransport` |
| `dist/media/list.css`、`list.js` | 通用媒体列表与播放队列，注册 `Aether.media.mountList` |
| `dist/media/timed-text.css`、`timed-text.js` | 时间同步文本面板，注册 `Aether.media.mountTimedText` |

```html
<!-- 核心运行时 -->
<link rel="stylesheet" href="./aether.css">
<link rel="stylesheet" href="./aether-palettes.css"> <!-- 可选：五套色卡 -->
<script src="./aether.js" defer></script>

<!-- 可选：通用媒体组件；player.js 先加载，其余按需加载 -->
<link rel="stylesheet" href="./media/transport.css">
<script src="./media/player.js" defer></script>
<script src="./media/transport.js" defer></script>
```

加载顺序固定为：`aether.css`（可选 `aether-tokens.css` / `aether-palettes.css`）→ `aether.js` → `media/player.js` → 各媒体组件的 `.css` 与 `defer` 脚本。`aether.js` 和媒体脚本在文档就绪时或注册后工作，无需 npm、构建步骤、框架或网络；`file://` 下使用相对路径即可。

## 全局属性与通用兼容

在 `<html>` 上设置，单个组件可用同名属性局部覆盖：

| 属性 | 取值 |
| --- | --- |
| `data-ae-theme` | `light`（默认）、`dark` |
| `data-ae-palette` | `default`、`ice`、`blush`、`twilight`、`midnight`；需加载 `aether-palettes.css` |
| `data-ae-radius` | `default`（默认）、`subtle`、`none`；组件局部设置优先 |
| `data-ae-density` | `compact`、`comfortable`（默认）、`spacious` |
| `data-ae-transparency` | `mica`（默认）、`frosted`、`ultra`；`reduced` 为独立无障碍实色回退 |
| `data-ae-surface` | `solid`、`mica`、`frosted`（默认）、`ultra` |

- 圆角：卡片、列表、表单、路径编辑器、统计卡、详情头图、摘要、抽屉、对话框、菜单、表格与媒体组件沿用根级档位或局部 `data-ae-radius`；自绘表面可加 `.ae-radius-panel`、`.ae-radius-control`、`.ae-radius-micro`。
- 表面与透明度：`.ae-stat`、`.ae-list`、`.ae-path-editor`、`.ae-empty-state`、`.ae-detail-header`、`.ae-summary` 等新增表面与 `.ae-card` 共用同一磨砂材质、嵌套分层、`data-ae-transparency="reduced"`、高对比与强制颜色回退。
- 染色：`.ae-tint-mist`、`.ae-tint-iris`、`.ae-tint-peach`、`.ae-tint-mint`。
- 无障碍：焦点统一使用强调色虚线轮廓与短方向投影；`prefers-reduced-motion: reduce` 下骨架、旋转指示与抽屉动画停止；装饰性图标加 `aria-hidden="true"`，仅图标按钮提供 `aria-label`。

## 基础控件

| 通用名称 / 需求别名 | CSS 类 / JS API | 最小用法与组合 |
| --- | --- | --- |
| 按钮 Button | `.ae-btn`、`.ae-btn-primary`、`.ae-btn-soft`、`.ae-btn-ghost`、`.ae-btn-danger`、`.ae-btn-sm`、`.ae-btn-lg`、`.ae-btn-icon` | `<button class="ae-btn ae-btn-primary" type="button">保存</button>`。不可逆操作配 `.ae-btn-danger` 并先确认。 |
| 输入框 Input | `.ae-input`、`.ae-textarea`、`.ae-select` | `<label>名称<input class="ae-input" required></label>`。错误时设 `aria-invalid="true"` 并关联说明。 |
| 搜索框 SearchField | `.ae-input[type="search"]` + 图标组合（无独立 `.ae-search` 类） | 用 `.ae-field-control` 包裹图标与输入框：`<div class="ae-field-control"><svg aria-hidden="true">…</svg><input class="ae-input" type="search" aria-label="搜索"></div>`。页面监听 `input` 事件筛选列表。 |
| 开关 / 复选 / 单选 / 滑块 | `.ae-switch`、`.ae-check`、`.ae-radio`、`.ae-range` | `<label><input class="ae-switch" type="checkbox" role="switch"> 启用</label>`；`aether.js` 为缺少 `role` 的 `.ae-switch` 补充 `role="switch"`，并为 `.ae-range` 在初始与 `input` / `change` 时同步 `--played` 进度变量，用主色绘制已走过部分。滑块容器自身透明、无背景模糊与阴影。 |
| 表单 Form / SettingsForm | `.ae-form`、`.ae-field`、`.ae-field-label`、`.ae-field-control`、`.ae-field-hint`、`.ae-field-error`、`.ae-field-row`、`.ae-field-group`、`.ae-fieldset`、`.ae-form-actions` | `<form class="ae-form">…</form>`；设置页使用 `.ae-field-row`（标签在左、控件在右，窄屏折行）组合开关、选择框与滑块。无内置提交逻辑。 |
| 徽标 Badge | `.ae-badge` | `<span class="ae-badge">草稿</span>`。 |
| 状态徽标 StatusBadge | `.ae-badge` + `.ae-success` / `.ae-warning` / `.ae-danger` | `<span class="ae-badge ae-success">已连接</span>`；角色标签、需要重启标签等都用此组合，不加新类。 |
| 提示条 Alert | `.ae-alert` + `.ae-success` / `.ae-warning` / `.ae-danger` | `<div class="ae-alert ae-warning" role="status">…</div>`。 |
| 进度指示 ProgressIndicator | `.ae-progress`、`.ae-spinner`、`.ae-spinner-sm`、`.ae-spinner-lg`、`.ae-spinner-orbit`、`.ae-spinner-prism`、`.ae-spinner-fold`、`.ae-spinner-echo`、`.ae-sr-only` | `<progress class="ae-progress" max="100" value="68">68%</progress>`；未知进度用 `<span class="ae-spinner" role="status" aria-label="扫描中"></span>` 或省略 `value` 的进度条。`.ae-spinner-orbit`（轨道）、`.ae-spinner-prism`（棱镜折面）、`.ae-spinner-fold`（玻璃折板）与 `.ae-spinner-echo`（同心回声）为纯 CSS 几何变体，共享尺寸与颜色变量，尊重减少动效与强制颜色。 |
| 加载骨架 Skeleton | `.ae-skeleton`、`.ae-skeleton-text`、`.ae-skeleton-block`、`.ae-skeleton-circle` | `<div class="ae-skeleton ae-skeleton-block" aria-hidden="true"></div>`；容器设 `aria-busy="true"`，结束后替换为真实内容。 |

## 布局、导航与容器

| 通用名称 / 需求别名 | CSS 类 / JS API | 最小用法与组合 |
| --- | --- | --- |
| 卡片 Card（专辑卡片 / 艺人卡片） | `.ae-card` + `.ae-tint-*` | `<article class="ae-card">…</article>`；专辑/艺人卡片内组合 `.ae-detail-cover`、封面图、标题与 `.ae-detail-actions`。 |
| 顶栏 Topbar | `.ae-topbar`、`.ae-topbar-fixed`、`data-ae-sticky="off"` | `<header class="ae-topbar">…</header>`；粘性定位，直接子项自动换行。 |
| 底部导航 BottomNavigation | `.ae-bottombar`、`.ae-bottombar-fixed`、`data-ae-sticky="off"` | `<footer class="ae-bottombar">…</footer>`；放入真实 `<a href>` 或按钮，当前项用 `aria-current="page"`。无内置标签页 JS。 |
| 侧边栏 Sidebar / NavigationRail | `.ae-sidebar` | `<aside class="ae-sidebar" aria-label="侧栏">…</aside>`；720px 以下自动全宽堆叠。 |
| 抽屉 Drawer / SidePanel / 移动抽屉 | `.ae-dialog.ae-drawer`、`data-ae-side="left"`、`.ae-drawer-header`、`.ae-drawer-body`、`.ae-drawer-footer` | `<dialog class="ae-dialog ae-drawer" id="queue" aria-labelledby="queue-title">…</dialog>`，用 `<button data-ae-open="queue">` 打开、`[data-ae-close]` 或 Escape/遮罩关闭；`aether.js` 负责开关与退场动画。播放队列抽屉可直接把 `Aether.media.mountList(..., { variant: 'queue' })` 挂到 `.ae-drawer-body`。 |
| 对话框 Dialog | `.ae-dialog`、`data-ae-open`、`data-ae-close`、`data-ae-backdrop="subtle\|default\|strong\|none"` | 同抽屉，去掉 `.ae-drawer` 即为居中对话框。 |
| 确认框 ConfirmDialog | `Aether.confirm(options)` 或 `<dialog class="ae-dialog">`；`.ae-confirm-actions` | `if (await Aether.confirm({ title: '删除扫描路径？', message: '仅移除本地记录。', confirmText: '删除', danger: true })) { … }`；返回 `Promise<boolean>`，`danger: true` 时确认按钮为 `.ae-btn-danger`，默认聚焦取消。也可用普通 `.ae-dialog` 自定义表单。 |
| 下拉操作 Dropdown | `details.ae-dropdown`、`.ae-menu` | `<details class="ae-dropdown"><summary class="ae-btn">更多</summary><div class="ae-menu"><button type="button">复制</button></div></details>`；`aether.js` 增强键盘与关闭行为。 |
| 标签页 Tabs | `.ae-tabs`、`[role="tablist"]`、`.ae-tab`、`[role="tabpanel"]` | 按 WAI-ARIA 写出 `tab` / `tabpanel` 与 `aria-selected`、`aria-controls`、`hidden`；`aether.js` 在首次就绪时绑定方向键与面板切换。 |
| 列表 List / DataList（播放列表列表视图） | `.ae-list`、`.ae-list-item`、`.ae-list-item-leading`、`.ae-list-item-body`、`.ae-list-item-title`、`.ae-list-item-meta`、`.ae-list-item-trailing` | `<ul class="ae-list"><li><button type="button" class="ae-list-item" aria-current="true"><span class="ae-list-item-body"><span class="ae-list-item-title">曲目</span><span class="ae-list-item-meta">艺人</span></span></button></li></ul>`；当前项用 `aria-current` 或 `aria-selected="true"`。通用媒体列表另有 `mountList`，见下节。 |
| 表格 DataTable | `.ae-table`、`.ae-data-scroll` | 宽表或长表套可聚焦滚动容器：`<div class="ae-data-scroll" tabindex="0" role="region" aria-label="用户表格"> <table class="ae-table">…</table></div>`；`caption` 说明数据，表头用 `scope`。 |
| 详情头图 DetailHeader / Hero | `.ae-detail-header`、`.ae-detail-cover`、`.ae-detail-content`、`.ae-detail-eyebrow`、`.ae-detail-title`、`.ae-detail-description`、`.ae-detail-meta`、`.ae-detail-actions` | 专辑详情头图：`<header class="ae-detail-header"><div class="ae-detail-cover"><img …></div><div class="ae-detail-content"><p class="ae-detail-eyebrow">专辑</p><h1 class="ae-detail-title">…</h1><ul class="ae-detail-meta">…</ul><div class="ae-detail-actions">…</div></div></header>`。`.ae-detail-cover` 可放封面图或 `aria-hidden="true"` 的装饰几何 SVG。 |
| 内容面板 ContentPanel | `.ae-content-panel`、`data-ae-align="left\|center\|right"`、`.ae-content-panel-title`、`.ae-content-panel-body`、`.ae-content-panel-actions` | `<section class="ae-content-panel ae-card" data-ae-align="center"><h3 class="ae-content-panel-title">…</h3><p class="ae-content-panel-body">…</p><div class="ae-content-panel-actions"><button class="ae-btn">…</button></div></section>`；可独立使用或与 `.ae-card` 组合，标题、正文与操作随对齐变化。`mountTimedText` 的 `align` 选项输出同名 `data-ae-align`。 |
| 摘要 Summary（扫描结果摘要） | `.ae-summary`、`.ae-summary-header`、`.ae-summary-title`、`.ae-summary-note`、`.ae-summary-list` / `.ae-summary-grid`、`.ae-summary-item`、`.ae-summary-key`、`.ae-summary-value`、`.ae-summary-meta`、`.ae-summary-rows`、`.ae-summary-row` | 用 `<dl class="ae-summary-list">` 与 `.ae-summary-item` 展示键值；`.ae-summary-value` 可加 `.ae-success` / `.ae-warning` / `.ae-danger`。 |
| 统计卡 StatCard / MetricCard（管理统计卡片） | `.ae-stat`、`.ae-stat-header`、`.ae-stat-label`、`.ae-stat-value`、`.ae-stat-trend`、`.ae-stat-meta`、`.ae-stat-footer` | `<article class="ae-stat"><div class="ae-stat-header"><span class="ae-stat-label">曲目</span><span class="ae-stat-trend ae-success">+12</span></div><strong class="ae-stat-value">1,280</strong><p class="ae-stat-meta">本次扫描</p></article>`。 |
| 空状态 EmptyState | `.ae-empty-state`、`.ae-empty-state-icon`、`.ae-empty-state-title`、`.ae-empty-state-description`、`.ae-empty-state-actions` | 内含标题、说明与下一步按钮；可加 `.ae-success` / `.ae-warning` / `.ae-danger` 改变图标颜色。 |
| 错误状态 ErrorState | `.ae-empty-state.ae-danger` 或 `.ae-alert.ae-danger` | 失败时保留输入与重试入口：`<section class="ae-empty-state ae-danger" role="alert"><span class="ae-empty-state-icon" aria-hidden="true">…</span><h2 class="ae-empty-state-title">加载失败</h2><p class="ae-empty-state-description">…</p><div class="ae-empty-state-actions"><button class="ae-btn">重试</button></div></section>`。 |
| 轻提示 Toast | `Aether.toast(message)`、`.ae-toast-region`、`.ae-toast` | `Aether.toast('已保存')`；纯文本礼貌播报，4 秒后消失，最多同时 3 条。 |
| 空间版 Spatial 2D | `.ae-spatial-scene`、`data-ae-spatial`、`data-ae-breathe`、`.ae-spatial-panel`、`data-ae-pose="sidebar\|card\|dock"`、`data-ae-depth="far\|near"` | 给单个卡片或侧栏加场景与姿态，详见 [组件说明](../../docs/components.md#局部圆角与-spatial-2d)。 |

## 数据可视化与代码

| 通用名称 | API / CSS 类 | 最小用法与组合 |
| --- | --- | --- |
| 图表 Charts | `Aether.chart(host, options)`；`.ae-card.ae-chart`、`.ae-chart-data-toggle`、`.ae-data-scroll` | `const chart = Aether.chart(host, { type: 'line', title: '延时', unit: ' ms', labels: ['09:00'], series: [{ name: '搜索', values: [42] }] })`；`chart.update({ type: 'bar' })` 局部更新。`null` 表示缺测。 |
| 代码卡片 CodeCard | `Aether.codeCard(host, options)`；`.ae-card.ae-code-card` | `const card = Aether.codeCard(host, { title: 'pulse.js', language: 'js', code: 'const x = 1;' })`；支持 `wrap`、`lineNumbers`、`update(patch)`。 |

## `window.Aether` API 总表

| API | 参数 | 返回 / 说明 |
| --- | --- | --- |
| `Aether.toast(message)` | 纯文本字符串 | 无返回值；右下角轻提示，自动尊重减少动效。 |
| `Aether.confirm(options)` | `{ title?, message?, confirmText?, cancelText?, danger? }` | `Promise<boolean>`；文案随页面 `lang` 提供中英文默认值，关闭或取消返回 `false`。 |
| `Aether.chart(host, options)` | `{ type?, title?, unit?, labels, series, animate? }` | 图表实例 `{ update(patch) }`；无效字段抛 `TypeError` 且保留旧渲染。 |
| `Aether.codeCard(host, options)` | `{ title?, language?, meta?, code?, lineNumbers?, wrap? }` | 代码卡片实例 `{ update(patch) }`；失效字段抛 `TypeError`。 |
| `Aether.pathListEditor(host, options)` | 空容器、`{ label?, placeholder?, addLabel?, listLabel?, editLabel?, removeLabel?, saveLabel?, cancelLabel?, emptyTitle?, emptyDescription?, emptyError?, items?, disabled?, onChange? }` | 路径列表编辑器实例 `{ update(patch), add(value), remove(index), getItems(), setItems(items), setDisabled(disabled), destroy() }`；`items` 必须为字符串数组，无效选项或更新抛 `TypeError`；`Aether.collectionEditor` 为同一函数的别名。 |
| `Aether.media.createPlayer(audio)` | 原生 `<audio>` | 播放器实例，见下节。 |
| `Aether.media.mountTransport(root, player, options?)` | 空容器、播放器、`{ compact?: boolean }` | 返回清理函数。 |
| `Aether.media.mountList(root, player, options?)` | 空容器、播放器、`{ variant?: 'queue', heading?, addLabel?, searchPlaceholder?, … }` | 返回清理函数；`variant: 'queue'` 为播放队列。 |
| `Aether.media.mountTimedText(root, player, options?)` | 空容器、播放器、`{ textKey?, heading?, align?: 'left' \| 'center' \| 'right', … }` | 返回清理函数；默认读取 `track.timedText`。`align` 默认 `left`，输出 `data-ae-align`，与 `.ae-content-panel[data-ae-align]` 契约一致。 |

## 通用媒体组件 `dist/media/`

| 通用名称 / 需求别名 | 文件 / API | 最小用法与组合 |
| --- | --- | --- |
| 播放器 MediaPlayer | `dist/media/player.js` → `Aether.media.createPlayer(audio)`；控制条 `transport.css` + `mountTransport` | `const p = Aether.media.createPlayer(document.querySelector('audio')); const stop = Aether.media.mountTransport(root, p);`。实例提供 `setTracks`、`addFiles`、`play`、`pause`、`toggle`、`seek`、`next`、`previous`、`setRepeat`、`setShuffle`、`remove`、`subscribe`、`destroy`，只读属性 `audio`、`tracks`、`current`、`error`、`repeat`、`shuffle`。`mountTransport(root, p, { compact: true })` 挂载迷你播放条，定位与安全区由宿主负责。 |
| 正在播放页 DetailView / NowPlayingView | 组合：`.ae-detail-header`（可选）+ `mountTransport` + `mountTimedText` / `mountList` | 无独立组件类；把同一播放器 `p` 传给控制条、列表与时间同步文本，组合为正在播放视图，切换显示时保留挂载。 |
| 时间同步文本 ContentPanel / 歌词面板 | `.ae-content-panel` + `data-ae-align="left\|center\|right"`；`dist/media/timed-text.css`、`timed-text.js` → `Aether.media.mountTimedText(root, p, options)` | 宿主放 `<div id="words"></div>`，调用 `mountTimedText(document.getElementById('words'), p, { heading: '歌词', textKey: 'lyrics', align: 'center' })`；`align` 支持 `left` / `center` / `right`，默认 `left`，输出 `data-ae-align`。外层可套 `.ae-content-panel`、`.ae-card` 或 `.ae-drawer-body`；通用组件不绑定音乐内容。 |
| 媒体列表 / 播放列表 List | `dist/media/list.css`、`list.js` → `Aether.media.mountList(root, p, options)` | 默认列表视图提供搜索、分组、文件选择与当前项；`mountList(root, p, { variant: 'queue', heading: '播放队列' })` 为播放队列模式，支持移除与稳定顺序。静态列表也可直接用 `.ae-list`。 |
| 路径列表编辑器 PathListEditor / CollectionEditor | `.ae-path-editor`（`.ae-path-editor-header`、`.ae-path-editor-label`、`.ae-path-editor-count`、`.ae-path-editor-adder`、`.ae-path-editor-input`、`.ae-path-editor-add`、`.ae-path-editor-error`、`.ae-path-editor-list`、`.ae-path-editor-row`、`.ae-path-editor-index`、`.ae-path-editor-value`、`.ae-path-editor-actions`、`.ae-path-editor-edit`、`.ae-path-editor-remove`、`.ae-path-editor-edit-input`、`.ae-path-editor-save`、`.ae-path-editor-cancel`、`.ae-path-editor-empty`、`.ae-path-editor-error-visible`、`.ae-path-editor-row-editing`、`.ae-path-editor-row-new`、`.ae-path-editor-row-leaving`）与 `Aether.pathListEditor(host, options)`（`Aether.collectionEditor` 为同一函数的别名） | 宿主放空容器：`<div id="paths" class="ae-tint-mist"></div>`；`const editor = Aether.pathListEditor(document.getElementById('paths'), { label: '扫描路径', items: ['/data/library', '/mnt/archive'], onChange: items => console.log(items) })`。支持输入添加（Enter 或添加按钮）、行内编辑（Enter 保存、Escape 取消）、逐行移除、禁用、空状态与读屏状态播报；实例提供 `update`、`add`、`remove`、`getItems`、`setItems`、`setDisabled`、`destroy`。`CollectionEditor` 为文档别名。 |

## 需求别名对照表

| 需求中的描述 | 对应实现 |
| --- | --- |
| 播放器 | `Aether.media.createPlayer` + `mountTransport`（`dist/media/player.js`、`transport.*`） |
| 正在播放页 | 组合：`.ae-detail-header` + `mountTransport` + `mountTimedText` / `mountList` |
| 播放队列抽屉 | `.ae-dialog.ae-drawer` + `mountList(..., { variant: 'queue' })` |
| 歌词面板 | `mountTimedText`（`timed-text.*`）或 `.ae-content-panel` + `data-ae-align`，外层 `.ae-card` 或 `.ae-drawer-body`（ContentPanel 组合） |
| 内容面板对齐 | `.ae-content-panel[data-ae-align="left\|center\|right"]` 或 `mountTimedText(..., { align })` |
| 专辑卡片 / 艺人卡片 | `.ae-card` + `.ae-detail-cover` / `.ae-detail-actions` |
| 曲目列表 | `.ae-list` / `.ae-list-item` 或 `mountList`（DataList 使用同一列表） |
| 媒体库路径编辑器 | `.ae-path-editor` + `Aether.pathListEditor(...)`（`CollectionEditor` / `Aether.collectionEditor` 别名） |
| 扫描进度 | `.ae-progress`、`.ae-spinner`、`.ae-spinner-orbit` / `-prism` / `-fold` / `-echo` |
| 管理统计卡片 | `.ae-stat`（MetricCard / StatCard 别名） |
| 用户表格 | `.ae-table` + `.ae-data-scroll` 可滚动容器 |
| 管理配置表单 | `.ae-form` + `.ae-field` / `.ae-field-row` / `.ae-fieldset` / `.ae-form-actions` |
| 移动底部导航 | `.ae-bottombar` |
| 桌面侧边栏 | `.ae-sidebar`（NavigationRail 别名） |
| 移动抽屉 | `.ae-dialog.ae-drawer`（`data-ae-side="left"` 可选） |
| 空状态 | `.ae-empty-state` |
| 错误状态 | `.ae-empty-state.ae-danger` 或 `.ae-alert.ae-danger` |
| 加载骨架 | `.ae-skeleton`、`.ae-skeleton-text`、`.ae-skeleton-block`、`.ae-skeleton-circle` |
| 播放列表 | `.ae-list` + `mountList`（无独立 `CollectionList` 类） |
| 专辑详情头图 | `.ae-detail-header`（Hero 别名） |
| 搜索框 | `.ae-input[type="search"]` + `.ae-field-control` 图标组合 |
| 用户角色标签 | `.ae-badge` |
| 扫描结果摘要 | `.ae-summary` |
| 确认删除框 | `Aether.confirm({ danger: true, … })` 或 `<dialog class="ae-dialog">` |
| 保存成功提示 | `Aether.toast('已保存')` |
| 需要重启标签 | `.ae-badge.ae-warning` / `.ae-badge.ae-danger`（StatusBadge 状态组合） |
