# Aether UI Web · 组件目录与 API

本目录基于设计语言 `v0.1.0`，列出 Web `0.2.0` 中 `aether.css`、`aether-navigation.css`、`aether.js` 与 `media/` 提供的全部通用组件、CSS 类和 JavaScript API，并给出最小用法与组合说明。组件行为、键盘操作和无障碍细节见源码仓库的 [组件说明](../../docs/components.md)；设计值见 [设计语言](../../docs/design-language.md)。

## 包内文件与加载顺序

静态发行包采用扁平布局，运行时文件直接位于归档根目录；npm 包中同样的运行时文件位于 `dist/`，例如 `aether.css` 对应 npm 子路径 `@askaeth/aether-ui/aether.css`，`media/player.js` 对应 `@askaeth/aether-ui/media/player.js`。说明与许可文件位于两种发行包的根目录。

| 静态发行包根目录 | npm 包内 | 用途 |
| --- | --- | --- |
| `aether.css` | `dist/aether.css` | 全部组件样式，已内置设计变量 |
| `aether-navigation.css` | `dist/aether-navigation.css` | 可选，同源页面间淡出旧页快照 |
| `aether.js` | `dist/aether.js` | 交互增强经典脚本，暴露 `window.Aether` 与 `Aether.ready`，用 `defer` 加载 |
| `aether-tokens.css` | `dist/aether-tokens.css` | 仅设计变量；只使用变量表时单独引用 |
| `aether-palettes.css` | `dist/aether-palettes.css` | 五套柔彩色卡；在 `aether.css` 之后加载 |
| `media/player.js` | `dist/media/player.js` | 媒体播放核心，注册 `Aether.media.createPlayer` |
| `media/transport.css`、`media/transport.js` | `dist/media/transport.css`、`dist/media/transport.js` | 播放控制条与迷你播放条，注册 `Aether.media.mountTransport` |
| `media/list.css`、`media/list.js` | `dist/media/list.css`、`dist/media/list.js` | 通用媒体列表与播放队列，注册 `Aether.media.mountList` |
| `media/timed-text.css`、`media/timed-text.js` | `dist/media/timed-text.css`、`dist/media/timed-text.js` | 时间同步文本面板，注册 `Aether.media.mountTimedText` |
| `media/video.css`、`media/video.js` | `dist/media/video.css`、`dist/media/video.js` | 通用视频播放器（自包含玻璃控制栏、三层进度/音量轨道、倍速菜单、字幕、直播 UI、全屏与画中画），注册 `Aether.media.mountVideoPlayer` |
| `README.md` | `README.md` | 发行包使用说明 |
| `COMPONENTS.md` | `COMPONENTS.md` | 本组件目录与 API |
| `LICENSE`、`NOTICE` | `LICENSE`、`NOTICE` | Apache License 2.0 与版权许可声明 |

```html
<!-- 核心运行时 -->
<link rel="stylesheet" href="./aether.css">
<link rel="stylesheet" href="./aether-palettes.css"> <!-- 可选：五套色卡 -->
<script src="./aether.js" defer></script>

<!-- 可选：通用媒体组件；player.js 先加载，其余按需加载 -->
<link rel="stylesheet" href="./media/transport.css">
<script src="./media/player.js" defer></script>
<script src="./media/transport.js" defer></script>
<link rel="stylesheet" href="./media/video.css">
<script src="./media/video.js" defer></script>
```

加载顺序固定为：`aether.css`（可选 `aether-tokens.css` / `aether-palettes.css` / `aether-navigation.css`）→ `aether.js` → `media/player.js` → 各媒体组件的 `.css` 与 `defer` 脚本（`transport` / `list` / `timed-text` / `video`）。`media/video.css` 与 `media/video.js` 自包含，只依赖 `aether.css` 与 `aether.js`，不需要 `media/player.js`，可单独引入或与其余媒体组件并存。`aether.js` 和媒体脚本在文档就绪时或注册后工作，无需 npm、构建步骤、框架或网络；`file://` 下使用相对页面目录的路径即可。

### 脚本启动顺序与 `Aether.ready`

经典 `defer` 脚本按文档顺序执行并在 `DOMContentLoaded` 前完成；原生 module 入口与经典 `defer` 脚本的调度不保证先后，因此 module 入口不要假设 `window.Aether` 已经存在。`Aether.ready` 在核心脚本与所有经典 `defer` 媒体脚本执行完毕（`DOMContentLoaded`）后 resolve；若文档加载时已就绪，则以微任务立即 resolve。`Aether` 命名空间仍要等 `aether.js` 执行后才存在，module 入口需先等待文档就绪（或轮询 `window.Aether`），再 `await Aether.ready`：

```html
<script src="./aether.js" defer></script>
<script src="./media/player.js" defer></script>
<script type="module">
  if (document.readyState === 'loading') {
    await new Promise(resolve => document.addEventListener('DOMContentLoaded', resolve, { once: true }));
  }
  await window.Aether.ready;
  const player = Aether.media.createPlayer(document.querySelector('audio'));
  Aether.media.mountTransport(document.getElementById('player'), player);
</script>
```

经典脚本组合也可在 `DOMContentLoaded` 回调中先 `await Aether.ready` 再挂载 `Aether.media` 视图。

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
| `data-ae-container` | `off`（默认）、`on`；仅作用于容器型组件自身，局部设置优先且不从普通祖先继承；脚本生成的 Transport 与 VideoPlayer 卡片可用 `surface: 'none'` 或局部 `off` 关闭自身表面 |

- 圆角：卡片、列表、表单、路径编辑器、统计卡、详情头图、摘要、抽屉、对话框、菜单、表格与媒体组件沿用根级档位或局部 `data-ae-radius`；自绘表面可加 `.ae-radius-panel`、`.ae-radius-control`、`.ae-radius-micro`。
- 表面与透明度：`.ae-stat`、`.ae-list`、`.ae-path-editor`、`.ae-empty-state`、`.ae-detail-header`、`.ae-summary` 等新增表面与 `.ae-card` 共用同一磨砂材质、嵌套分层、`data-ae-transparency="reduced"`、高对比与强制颜色回退。
- 容器表面：`data-ae-container` 默认 `off`，关闭 `.ae-card`、`.ae-content-panel`、`.ae-topbar`、`.ae-bottombar`、`.ae-sidebar`、`.ae-stat`、`.ae-list`、`.ae-path-editor`、`.ae-empty-state`、`.ae-detail-header`、`.ae-summary`、`.ae-table` 与 `.ae-tabs [role="tablist"]` 的背景、渐变、背景模糊与阴影（表格表头与行填充同时透明，空间版 `.ae-spatial-panel.ae-card` 的背景伪元素同步透明）。在 `<html>` 上设置 `data-ae-container="on"` 可全局启用；单元素上的 `on`/`off` 局部覆盖根级设置，且只作用于该元素自身，不向普通子元素继承。按钮、输入、选择、开关、滑块、徽标、提示条等控件与菜单、对话框、Toast 浮层保持自身表面。容器开关只决定是否绘制容器外壳，不改变 `data-ae-surface`、`data-ae-transparency`、`data-ae-radius` 与色卡的取值和回退。由脚本生成的 `.ae-card`（图表、代码卡片与媒体卡片）按根级开关决定；其中 Transport 卡片可通过 `mountTransport(..., { surface: 'none' })`、VideoPlayer 卡片可通过 `mountVideoPlayer(..., { surface: 'none' })` 局部关闭自身容器表面。
- 标记示例：`<article class="ae-card" data-ae-container="on">…</article>` 局部开启可见卡片；`<html data-ae-container="on">` 全局开启，`<section class="ae-card" data-ae-container="off">…</section>` 局部关闭；默认省略或 `off` 时卡片不绘制容器表面。根级 `data-ae-container="on"` 只作用于容器型组件自身，普通子元素不继承；脚本生成的 Transport 根节点可通过 `surface: 'none'` 在本地设置 `data-ae-container="off"`，VideoPlayer 根节点同样支持 `surface: 'none'` 并在根级开启时单独关闭自身容器表面，均不影响外层 `.ae-bottombar` 等宿主容器。
- 染色：`.ae-tint-mist`、`.ae-tint-iris`、`.ae-tint-peach`、`.ae-tint-mint`。
- 无障碍：键盘焦点在交互控件上统一使用左下角 L 形半边长高光（左边缘下半 50% + 底边缘左半 50%，约 2px，在左下圆角衔接并向两条边的中点渐隐；无虚线、无整圈焦点环、无四边阴影）。非填充控件保持 `primary` 主色高光，非法输入改用 `danger` 色；填充 `primary`/`danger` 的主色按钮与选中/开启的开关、复选框、单选等填充控件通过 `--ae-focus-on-primary` / `--ae-focus-on-danger` 按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光（约 55%），深浅主题与五套色卡一致。非交互容器不绘制焦点框，链接卡片保留该 L 形高光；范围滑块（`.ae-range`，含 Transport 进度与音量滑块）仅在键盘 `:focus-visible` 时于拇指上绘制同样的 L 形高光（拇指为 `primary` 填充，按填充明暗自适应），高对比与强制颜色模式改用可见的系统实线轮廓与系统色；`prefers-reduced-motion: reduce` 下骨架、旋转指示与抽屉动画停止；装饰性图标加 `aria-hidden="true"`，仅图标按钮提供 `aria-label`。
- 滚动条与滚动容器：页面根滚动条、`.ae-sidebar`、`.ae-dialog`、`.ae-drawer-body`、`.ae-menu`、`.ae-tabs [role="tablist"]`、`.ae-data-scroll`（含图表与代码卡片）、`.ae-media-list-list`、`.ae-timed-text-view` 与 `.ae-textarea` 统一使用透明轨道 + 圆角胶囊半透明柔色 thumb，无可见描边与内阴影；thumb 悬停/激活加深并略微加宽，随 `data-ae-theme`、`data-ae-palette` 与 `data-ae-radius` 自动更新。滚动条默认隐藏并保留滚动槽位，`aether.js` 捕获 `scroll` 后切换根或滚动元素的 `data-ae-scrollbar` 状态：滚动时 0.3s 渐显，停止 1s 后 0.3s 渐隐（`--ae-scrollbar-fade` / `--ae-scrollbar-hold`）；Chromium 通过宿主元素过渡已注册的 `--ae-scrollbar-visibility` 变量驱动伪元素重绘，拖拽 thumb 或键盘滚动同样触发。大圆角容器内通过 `::-webkit-scrollbar-track` 的 `margin: var(--ae-scrollbar-track-inset)` 内缩轨道两端，避免 thumb 被容器圆角裁切：面板容器跟随 `--ae-scrollbar-panel-inset`（大圆角 14px、`subtle` 4px、`none` 0），`.ae-menu` / `.ae-tabs [role="tablist"]` / `.ae-textarea` 使用 `--ae-scrollbar-control-inset`（4px），局部 `data-ae-radius` 同步生效。可覆盖的变量：`--ae-scrollbar-size`、`--ae-scrollbar-radius`、`--ae-scrollbar-track`、`--ae-scrollbar-thumb`、`--ae-scrollbar-thumb-hover`、`--ae-scrollbar-thumb-active`、`--ae-scrollbar-thumb-inset`、`--ae-scrollbar-track-inset`、`--ae-scrollbar-panel-inset`、`--ae-scrollbar-control-inset`、`--ae-scrollbar-fade`、`--ae-scrollbar-hold`；`--ae-scrollbar-thumb-opacity` / `--ae-scrollbar-thumb-hover-opacity` / `--ae-scrollbar-thumb-active-opacity` 为根级主题/降级变量（用于 `:root` 的混色计算，后代局部覆盖无效），局部覆盖颜色请直接设置 `--ae-scrollbar-thumb` / `--ae-scrollbar-thumb-hover` / `--ae-scrollbar-thumb-active`。WebKit/Chromium 使用 `::-webkit-scrollbar` 伪元素；Firefox 通过 `@supports not selector(::-webkit-scrollbar)` 使用 `scrollbar-width: thin` 与 `scrollbar-color`，默认透明、滚动时切换为 thumb/轨道色，1s 后隐藏（标准滚动条无渐显渐隐动画、无悬停色与圆角胶囊）。`data-ae-transparency="reduced"` 与 `prefers-reduced-transparency: reduce` 提高 thumb 不透明度，`prefers-contrast: more` 提高对比；`forced-colors` 改用系统 `ButtonText` / `Highlight` / `Canvas` 颜色并始终显示系统滚动条；`prefers-reduced-motion: reduce` 将渐显/渐隐时长置为 0ms（即时显隐，仍保留 1s 停留）。可选工具类 `.ae-scroll` 提供 `overflow: auto`、`overscroll-behavior: contain` 与 `scrollbar-gutter: stable`，用于需要稳定滚动槽位的自定义滚动区；滚动区仍应提供可聚焦名称（如 `tabindex="0"`、`role="region"` 与 `aria-label`）。

## 排列方向 Orientation

Web 组件统一使用 `data-ae-orientation` 控制排列方向，取值 `vertical` 或 `horizontal`（默认，省略时保持既有横向布局）。属性可写在组件根或分组容器上，纯样式/属性驱动，不需要改写项目 JS；`aether.js` 只为 Tabs 同步 ARIA 方向与键盘导航。竖向只改变布局与对齐，不引入实线边框、内阴影或额外容器表面，并沿用四档 `data-ae-surface`、透明度档位、三档 `data-ae-radius`、五套色卡、`data-ae-container`、高对比、强制颜色与 `prefers-reduced-motion` 降级。

### 支持的组件与分组

| 组件 / 分组 | 选择器（加 `[data-ae-orientation="vertical"]`） | 竖向行为 |
| --- | --- | --- |
| 标签页 Tabs | `.ae-tabs` | 标签栏纵向排列在左、面板在右；窄容器自动折行，把面板放到标签栏下方 |
| 选择控件组 | `.ae-field-group` | 复选、单选、开关等 label 项逐项堆叠、左对齐、间距均匀，label 与控件对齐 |
| 字段分组 | `.ae-fieldset`（含原生 `<fieldset>` / `.ae-field-row` 变体） | 字段集内标签与 `.ae-field-group` 纵向堆叠；`.ae-fieldset.ae-field-row` 改为上下排列 |
| 设置行 | `.ae-field-row` | 标签在上、控件在下，保持左对齐 |
| 字段内控件组 | `.ae-field-control` | 控件纵向堆叠并拉伸对齐 |
| 表单操作 | `.ae-form-actions` 或 `.ae-form` 根 | 按钮纵向堆叠为整行 |
| 确认 / 抽屉操作 | `.ae-confirm-actions`、`.ae-drawer-footer` 或 `.ae-dialog` 根 | 按钮纵向堆叠为整行 |
| 详情操作 | `.ae-detail-actions` 或 `.ae-detail-header` 根 | 逐项左对齐堆叠 |
| 内容面板操作 | `.ae-content-panel-actions` 或 `.ae-content-panel` 根 | 逐项堆叠，并沿用 `data-ae-align` 的左 / 中 / 右对齐 |
| 空状态操作 | `.ae-empty-state-actions` 或 `.ae-empty-state` 根 | 逐项居中堆叠 |
| 直接包含多个 `<label>` 的选择分组容器 | 任意 `div` / `fieldset` / `section` / `ul` 根 | 相邻 label 逐项堆叠、左对齐（推荐同时搭配 `.ae-field-group`） |

在竖向根组件（`.ae-form`、`.ae-fieldset`、`.ae-dialog`、`.ae-content-panel`、`.ae-empty-state`、`.ae-detail-header`）上设置同名属性时，其对应操作组与字段分组会跟随竖向；子分组显式设置 `data-ae-orientation="horizontal"` 可恢复横向（如 `.ae-field-group[data-ae-orientation="horizontal"]`）。未内置样式的自定义横向结构可自行设置 `flex-direction: column`。

### 标签页 Tabs 竖向结构与 ARIA / 键盘要求

```html
<div class="ae-tabs" data-ae-orientation="vertical">
  <div role="tablist" aria-label="统计周期">
    <button class="ae-tab" id="day" role="tab" aria-selected="true" aria-controls="today">今日</button>
    <button class="ae-tab" id="week" role="tab" aria-selected="false" aria-controls="weekly" tabindex="-1">本周</button>
    <button class="ae-tab" id="month" role="tab" aria-selected="false" aria-controls="monthly" tabindex="-1">本月</button>
  </div>
  <div id="today" role="tabpanel" aria-labelledby="day">今日内容</div>
  <div id="weekly" role="tabpanel" aria-labelledby="week" hidden>本周内容</div>
  <div id="monthly" role="tabpanel" aria-labelledby="month" hidden>本月内容</div>
</div>
```

- 在 `.ae-tabs` 根设置 `data-ae-orientation="vertical"` 即可；也可在 `[role="tablist"]` 上直接写 `aria-orientation="vertical"`（或 `data-ae-orientation="vertical"`），仅靠 CSS 也能得到竖向布局。
- `aether.js` 在初始化与 `data-ae-orientation` 变更时同步 `[role="tablist"]` 的 `aria-orientation`（`vertical` 或 `horizontal`）；无需改写项目脚本。移除 `data-ae-orientation` 后回落为默认 `horizontal`（脚本写入的 ARIA 值不会被误当作作者设置，作者显式写出的 `aria-orientation="vertical"` 仍可直接作为竖向来源）。
- 键盘：竖向使用 `ArrowUp` / `ArrowDown` 切换标签，`Home` / `End` 跳到首尾；横向使用 `ArrowLeft` / `ArrowRight` 与 `Home` / `End`。点击或键盘选择后更新 `aria-selected`、`tabindex` 与面板 `hidden` / `aria-hidden`，并沿用面板淡入淡出与容器高度过渡；`prefers-reduced-motion: reduce` 下立即切换。
- 选中态底线下划线、左下角 L 形焦点高光、标签栏圆角与表面、容器表面开关及滚动条内缩沿用既有样式；竖向标签栏仍为可滚动区，`thumb` 按 `--ae-scrollbar-control-inset` 内缩。

### 选择控件组推荐 HTML

```html
<fieldset class="ae-fieldset" data-ae-orientation="vertical">
  <legend>通知渠道</legend>
  <div class="ae-field-group">
    <label><input class="ae-check" type="checkbox" checked> 邮件</label>
    <label><input class="ae-check" type="checkbox"> 短信</label>
    <label><input class="ae-check" type="checkbox"> 站内信</label>
  </div>
</fieldset>

<div class="ae-field-group" data-ae-orientation="vertical" role="group" aria-label="休息时长">
  <label><input class="ae-radio" type="radio" name="rest" value="5" checked> 5 分钟</label>
  <label><input class="ae-radio" type="radio" name="rest" value="10"> 10 分钟</label>
  <label><input class="ae-radio" type="radio" name="rest" value="15"> 15 分钟</label>
</div>
```

保留原生 `<input>` 语义：复选使用 `type="checkbox"` + `.ae-check`，单选使用 `type="radio"` + `.ae-radio` 并共用 `name`，开关使用 `type="checkbox" role="switch"` + `.ae-switch`；不要用 `div` 替换输入控件。分组使用 `<fieldset>` + `<legend>`，或 `role="group"` 配合 `aria-label` / `aria-labelledby` 命名。

### 响应式与窄容器

竖向 Tabs 采用可折行 flex 布局：标签栏 `flex: 0 0 auto` 纵向排列，面板 `flex: 1 1 12rem` 且 `min-width: 0`；剩余宽度不足 12rem 时面板自动折到下一行并占满宽度，面板文本使用 `overflow-wrap: anywhere`，避免横向溢出。标签栏自身保持 `overflow: auto` 与滚动条内缩。选择控件组与操作组在窄宽度下保持纵向排布，不依赖视口断点。

### 最小可复制示例

```html
<link rel="stylesheet" href="./aether.css">
<script src="./aether.js" defer></script>

<div class="ae-tabs" data-ae-orientation="vertical">
  <div role="tablist" aria-label="统计周期">
    <button class="ae-tab" id="day" role="tab" aria-selected="true" aria-controls="today">今日</button>
    <button class="ae-tab" id="week" role="tab" aria-selected="false" aria-controls="weekly" tabindex="-1">本周</button>
  </div>
  <div id="today" role="tabpanel" aria-labelledby="day">今日内容</div>
  <div id="weekly" role="tabpanel" aria-labelledby="week" hidden>本周内容</div>
</div>

<div class="ae-field-group" data-ae-orientation="vertical">
  <label><input class="ae-check" type="checkbox" checked> 阅读</label>
  <label><input class="ae-check" type="checkbox"> 写作</label>
</div>
```

完整示例见 `showcase/examples/orientation.html`；组件总览 `showcase/index.html` 的 Tabs、复选框、单选框、开关组与操作组卡片支持横向 / 竖向切换。

## 动态创建 / 删除动效 Motion

动态显隐为纯 opt-in 能力，只为宿主显式新增或移除的元素服务；状态更新、焦点移动、读屏通知与既有组件的内置动画不等待、也不使用这些动效。进入约 220ms 先快后慢，退出约 140ms 先慢后快；位移约 8px，缩放约 0.96。时序变量为 `--ae-motion-enter-duration`、`--ae-motion-exit-duration`、`--ae-motion-enter-ease`、`--ae-motion-exit-ease`、`--ae-motion-rise`、`--ae-motion-scale`，`prefers-reduced-motion: reduce` 下进入/退出时长归零。

- **CSS 工具类**：`<li class="ae-enter-rise">…</li>` 显式启用进入；退出时加 `.ae-exit-fade` / `.ae-exit-rise` / `.ae-exit-scale` 由宿主移除类或节点。进入使用 `backwards` 填充，结束即回到宿主自身样式，不长期覆盖 hover / active / scale；退出使用 `forwards` 保留终态。上述单元素工具类只作用于被加类的元素自身，不使用后代选择器，也不改写任何现有组件动画与关键帧。
- **JS API**：`await Aether.motion.enter(el, 'rise')`、`await Aether.motion.exit(el, 'fade')`、`await Aether.motion.remove(el, 'collapse')`。`variant` 支持 `fade`（透明度）、`rise`（透明度 + 位移）、`scale`（透明度 + 缩放）、`collapse`（高度折叠）；`options` 支持 `duration`（ms）、`easing`、`delay`（ms）、`distance`（px，覆盖 `rise` 位移）、`scale`（覆盖缩放）。基于 WAAPI，只动画传入元素自身的 `opacity` / `translate` / `scale` 或 `collapse` 的 `height`，不触碰子元素；返回 `Promise<void>`。重复调用会取消旧动画并从当前状态接续；已断开、`hidden` 或 `display: none` 的元素立即完成；`animation.finished` 不可用时以超时兜底。`exit` 保留终态供宿主移除，`remove` 在退出后移除元素；`enter` 完成后清理临时内联状态，宿主原有 hover / focus / 过渡继续生效。`prefers-reduced-motion: reduce` 或时长为 0 时立即完成且不产生动画。
- **边界与降级**：现有 Dialog、Toast、Drawer、Tabs、PathListEditor 行、Chart 刷新、Skeleton / Spinner 的入场退场动画与子元素状态完全保持原样，不会自动套用动效；需要在显式增删节点时由宿主自行调用或加类。减少动效时保留最终可见性与可读状态；高对比与强制颜色继续使用既有轮廓与系统色。

## 分组入场与跨文档过渡

`<main class="ae-enter-stagger">…</main>` 为前 10 个直接子元素启用淡入和小幅上移。前三个元素分别延迟 0、20、40 ms，其余参与动画的元素延迟 60 ms。直接插入的新元素也会入场。可用 `--ae-motion-enter-duration` 和 `--ae-motion-rise` 调整时长与位移。若子元素本身有动画，请将分组入场应用在外层布局上。

要连接不同 URL，在两个同源页面的 `aether.css` 后加载 `aether-navigation.css`。支持的浏览器会在新页面就绪时将旧页快照淡出，时长 130 ms。新文档独立初始化。省略这份样式仍可使用分组入场。系统开启减少动态效果时，两种动画都跳过。接入示例见 [Web 使用说明](README.md)。

## 页面/视图切换编排 Transition 与 Keep-Alive

`Aether.transition` 是路由无关的页面/视图切换编排 API，纯 opt-in，不接管路由与历史记录，也不自动套用到现有组件或 Tabs/Dialog 动画。它只管理传入内容容器内的视图：`go(render)` 先播放旧视图退出过渡并等待完成，再调用 `render(context)` 挂载新视图（返回 Node/Element/DocumentFragment、`null` 或 Promise），最后播放新视图进入过渡；顶栏、侧栏、底栏等常驻外壳放在容器外不受影响。路由（History API / hash / 框架路由）、数据加载与 URL 状态仍由项目负责。完整教程、路由接入示例与 keep-alive 说明见 [README.md](README.md)；可运行示例为 `showcase/examples/page-transition.html` 与 `showcase/examples/keep-alive.html`。

### 最小接入与生命周期

```html
<link rel="stylesheet" href="./aether.css">
<script src="./aether.js" defer></script>
<header class="ae-topbar" data-ae-container="on">…常驻外壳…</header>
<main id="view"></main>
<script>
  document.addEventListener('DOMContentLoaded', () => {
    const view = document.getElementById('view');
    const controller = Aether.transition.mount(view, {
      enter: 'rise', exit: 'fade', focus: true, scroll: 'top', keepAlive: true
    });
    async function show(route, signal) {
      const response = await fetch('/api/' + route, { signal });
      return buildView(await response.json()); // 返回 Element
    }
    function route() {
      controller.go(async context => show(location.hash.slice(1) || 'home', context.signal), {
        onBeforeLeave: ({ previous }) => { … },
        onAfterLeave: () => { … },
        onBeforeEnter: ({ view }) => { … },
        onAfterEnter: ({ view }) => { … },
        onError: (error, context) => { … }
      }).then(outcome => {
        if (outcome.status === 'cancelled') return; // 被更新的 go 或 cancel 取代
      }).catch(() => { /* 错误已交给 onError，且 go() 拒绝 */ });
    }
    window.addEventListener('hashchange', route);
    route();
  });
</script>
```

- 生命周期顺序：`onBeforeLeave` → 旧视图退出过渡（等待完成）→ 移除旧视图 → `onAfterLeave` → 调用 `render(context)` 并等待 → 挂载新视图 → `onBeforeEnter` → 新视图进入过渡 → 滚动/焦点处理 → `onAfterEnter`。容器内既有内容会在 `left` 阶段清理；容器内只应放视图节点。
- 快速切换（latest wins）：新的 `go()` 会取消进行中的过渡与旧 `render`（`context.signal` 为 AbortSignal，快速切换/`cancel()`/`destroy()` 时 abort）；陈旧 `render` 之后 resolve/reject 不会挂载，也不会产生未处理拒绝；旧 `go()` 的 Promise settle 为 `{ status: 'cancelled', cancelled: true, reason: 'superseded', view }`，不会悬挂。`cancel(reason)` 显式取消：退出阶段会恢复旧视图样式并保留旧视图，`render` 阶段取消会清空容器且不挂载陈旧结果。`destroy()` 取消切换、恢复 `aria-busy` 与内联动画样式、释放 keep-alive 缓存；之后 `go()` 拒绝。当前视图 DOM 在 `destroy()` 后保留（归宿主所有）。
- 错误：`render` 抛错/拒绝或生命周期回调抛错会调用 `onError(error, context)`，清理旧视图/半透明残留与 `aria-busy` 后以同一错误 reject `go()`；容器保持干净（render 抛错时为空），下次 `go()` 可正常恢复。
- 动效与降级：`enter` / `exit` 复用 `Aether.motion` 的变体（`fade` / `rise` / `scale` / `collapse`）与 `{ variant, duration, easing, delay, distance, scale }`、motion tokens（`--ae-motion-*`）和非线性缓动；默认进入 `rise`、退出 `fade`；`enter: false` / `exit: false` 关闭阶段动画。`prefers-reduced-motion: reduce` 或 `motion: false`（可单次 `go` 覆盖）时跳过动画并立即完成，DOM、焦点、`aria-busy` 与回调仍正确。不引入内阴影、实线边框或额外可见容器表面。
- 可访问性与体验：过渡期间容器设置 `aria-busy="true"`，结束恢复原值/移除；`focus` 默认 `true`，进入完成后聚焦新视图内 `[data-ae-autofocus]` → 标题（`h1`–`h6` / `[role="heading"]`）→ 视图容器（不可聚焦时补 `tabindex="-1"`），支持 `false`、selector 字符串、`{ selector, enabled }`；`scroll` 默认 `'top'`（容器、可滚动祖先与窗口回到顶部），支持 `'keep'`（恢复切换前容器/窗口滚动位置）、`'none'`/`false`（不处理）。

### API 与选项

| 成员 / 调用 | 说明 |
| --- | --- |
| `Aether.transition.mount(container, options?)` | 创建控制器；`container` 为内容容器 Element；`options` 见下表。 |
| `controller.go(render, options?)` | 执行切换，返回 Promise；`render(context)` 返回 Node/Element/DocumentFragment、`null` 或 Promise 其值；`context` 含 `{ container, controller, signal, previous, keepAlive, keepAliveKeys }`；`options` 覆盖 mount 的 `enter`/`exit`/`motion`/`focus`/`scroll`/`ariaBusy`/`keepAlive` 与回调。成功 outcome：`{ status: 'completed', cancelled: false, view, node, restored }`；取消：`{ status: 'cancelled', cancelled: true, reason, view }`；错误：Promise reject 同一错误。 |
| `controller.cancel(reason?)` | 取消当前切换，返回布尔；进行中的 `go` 以 cancelled settle。 |
| `controller.destroy()` | 销毁控制器并清理缓存/容器状态，当前视图 DOM 保留。 |
| `controller.whenIdle()` | 空闲时立即 resolve，否则空闲后 resolve。 |
| `controller.isTransitioning` / `controller.current` / `controller.container` | 是否存在进行中的切换 / 当前视图元素 / 容器元素。 |
| `controller.releaseKeepAlive(key?)` | 释放指定 key 或全部 keep-alive 缓存（返回布尔/释放数量）。 |
| `controller.getKeepAliveKeys()` | 返回当前缓存中的 keep-alive key 数组。 |

| 选项 | 取值 | 默认 | 说明 |
| --- | --- | --- | --- |
| `enter` | 变体字符串、对象或 `false` | `'rise'` | 进入动画，对象透传 `Aether.motion.enter` 选项。 |
| `exit` | 变体字符串、对象或 `false` | `'fade'` | 退出动画，透传 `Aether.motion.exit` 选项。 |
| `motion` | 布尔 | `true` | `false` 或系统减少动效时跳过动画。 |
| `focus` | 布尔、selector 字符串或 `{ selector, enabled }` | `true` | 新视图焦点管理。 |
| `scroll` | `'top'` / `'keep'` / `'none'` / `false` | `'top'` | 挂载后的滚动处理。 |
| `ariaBusy` | 布尔 | `true` | 过渡期间设置容器 `aria-busy="true"`，结束恢复。 |
| `keepAlive` | 布尔或 `{ enabled, selector, keyAttribute, animate }` | `true` | keep-alive 配置，见下文。 |
| `onBeforeLeave` / `onAfterLeave` / `onBeforeEnter` / `onAfterEnter` | `(context) => void` | `null` | 生命周期回调；`context` 含 `{ container, controller, signal, previous, view, node, keepAlive, keepAliveKeys, restored }`。 |
| `onError` | `(error, context) => void` | `null` | 错误回调；错误继续从 `go()` reject。 |

### Keep-Alive（`data-ae-keep-alive`）

为组件根节点加 `data-ae-keep-alive="稳定 key"`（无值回退 `id` 为 `#<id>`，再无则按匹配顺序 `auto:<index>`；推荐显式唯一 key）。`Aether.transition` 在旧视图退出前把命中节点按 key 原样取出（保留同一 DOM 实例、事件监听、输入值、播放/JS 状态与计时器），旧视图其余节点照常退出销毁；新视图出现同 key 插槽时用保留实例原位替换插槽，若项目仍新建同 key 节点也会被保留实例替换并丢弃新节点；新视图不含该 key 时保留实例留在缓存（脱离文档）不销毁，后续同 key 出现时恢复。自定义选择器/key 属性：`keepAlive: { selector, keyAttribute, animate }`；`keepAlive: false` 或 `{ enabled: false }` 关闭。

```js
const controller = Aether.transition.mount(document.getElementById('view'), {
  keepAlive: { selector: '[data-ae-keep-alive]', keyAttribute: 'data-ae-keep-alive', animate: false }
});

controller.go(context => {
  const view = document.createElement('article');
  view.innerHTML = '<h1>工作台</h1><div class="player-slot" data-ae-keep-alive="player"></div>';
  if (!context.keepAlive.has('player')) {
    view.querySelector('[data-ae-keep-alive="player"]').replaceWith(createPlayer());
  }
  return view; // 有缓存时保留同 key 插槽，编排器挂载后替换为保留实例
});
```

- 上下文：`context.keepAlive` 为 `Map<key, Element>`（缓存实例快照），`context.keepAliveKeys` 为 key 数组，用于避免重复创建；`go()` 成功 outcome 的 `restored` 为本次恢复的保留节点数组。
- 过渡结束或取消时只还原动效接管的属性，保留宿主原有的内联样式、类名和输入值。
- 单次 `go` 传入 `keepAlive: false` 时，渲染上下文的 `keepAlive` 和各阶段的 `keepAliveKeys` 均为空。已有缓存仍可供后续启用保留的切换使用。
- 音视频节点脱离文档后浏览器可能暂停播放。需要跨页连续播放时，请将播放器放在切换容器之外。
- 不写入固定宽高、绝对定位或 transform，恢复后由当前容器 CSS/媒体查询/Grid/容器查询正常决定尺寸与布局；缓存期间移出焦点，输入值与内部状态不变，恢复后的焦点由新视图 `focus` 选项决定。
- 动画策略：默认 `animate: false`，保留实例自身不重新播放进入/退出动效（不经过 `Aether.motion`），旧视图退出前即取出、新视图挂载时原位恢复；视图容器仍按 `enter`/`exit` 播放视图级过渡。需要视图级也无位移时，把组件放到过渡容器外的常驻外壳，或设置 `enter: false, exit: false` / `motion: false`；`animate: true` 时保留实例自身在缓存前播放退出、恢复后播放进入。
- 释放与销毁：`releaseKeepAlive(key?)` 释放指定/全部缓存并返回布尔/数量；`destroy()` 释放全部缓存。释放缓存或销毁时会在被释放节点上派发 `aether:keep-alive:release`（`bubbles: false`）事件，供组件清理内部计时器/监听器/播放器资源；销毁时当前视图中的 keep-alive 节点也会收到该事件（DOM 保留）。快速切换/取消在退出阶段会将已取出实例放回旧视图原占位；`render` 报错时已捕获实例保留缓存不泄漏。
- 限制：仅同一文档/控制器内容容器内生效，不跨刷新持久化；缓存持有节点引用，不再需要时请 `releaseKeepAlive`/`destroy`；脱离文档的媒体保留 JS/实例状态，但不同浏览器对视频画面渲染/解码行为可能不同，需要持续可见播放的媒体请放常驻外壳；同视图重复 key 只捕获第一个，动态列表推荐显式稳定 key。

## 基础控件

| 通用名称 / 需求别名 | CSS 类 / JS API | 最小用法与组合 |
| --- | --- | --- |
| 按钮 Button | `.ae-btn`、`.ae-btn-primary`、`.ae-btn-soft`、`.ae-btn-ghost`、`.ae-btn-danger`、`.ae-btn-sm`、`.ae-btn-lg`、`.ae-btn-icon` | `<button class="ae-btn ae-btn-primary" type="button">保存</button>`。不可逆操作配 `.ae-btn-danger` 并先确认。 |
| 输入框 Input | `.ae-input`、`.ae-textarea`、`.ae-select` | `<label>名称<input class="ae-input" required></label>`。错误时设 `aria-invalid="true"` 并关联说明。 |
| 搜索框 SearchField | `.ae-input[type="search"]` + 图标组合（无独立 `.ae-search` 类） | 用 `.ae-field-control` 包裹图标与输入框：`<div class="ae-field-control"><svg aria-hidden="true">…</svg><input class="ae-input" type="search" aria-label="搜索"></div>`。页面监听 `input` 事件筛选列表。 |
| 开关 / 复选 / 单选 / 滑块 | `.ae-switch`、`.ae-check`、`.ae-radio`、`.ae-range` | `<label><input class="ae-switch" type="checkbox" role="switch"> 启用</label>`；`aether.js` 为缺少 `role` 的 `.ae-switch` 补充 `role="switch"`，并为 `.ae-range` 在初始与 `input` / `change` 时同步 `--played` 进度变量，用主色绘制已走过部分。滑块容器自身透明、无背景模糊与阴影；键盘聚焦时在拇指上显示左下角 L 形半边长高光（左边缘下半 50% + 底边缘左半 50%，向中点渐隐；拇指为 `primary` 填充，按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光，约 55%），不绘制整圈虚线矩形框或四边阴影。 |
| 表单 Form / SettingsForm | `.ae-form`、`.ae-field`、`.ae-field-label`、`.ae-field-control`、`.ae-field-hint`、`.ae-field-error`、`.ae-field-row`、`.ae-field-group`、`.ae-fieldset`、`.ae-form-actions` | `<form class="ae-form">…</form>`；设置页使用 `.ae-field-row`（标签在左、控件在右，窄屏折行）组合开关、选择框与滑块。`.ae-field-group`、`.ae-field-row`、`.ae-fieldset`、`.ae-form-actions` 等支持 `data-ae-orientation="vertical"` 竖向排列，见「排列方向 Orientation」。无内置提交逻辑。 |
| 徽标 Badge | `.ae-badge` | `<span class="ae-badge">草稿</span>`。 |
| 状态徽标 StatusBadge | `.ae-badge` + `.ae-success` / `.ae-warning` / `.ae-danger` | `<span class="ae-badge ae-success">已连接</span>`；角色标签、需要重启标签等都用此组合，不加新类。 |
| 提示条 Alert | `.ae-alert` + `.ae-success` / `.ae-warning` / `.ae-danger` | `<div class="ae-alert ae-warning" role="status">…</div>`。 |
| 进度指示 ProgressIndicator | `.ae-progress`、`.ae-spinner`、`.ae-spinner-sm`、`.ae-spinner-lg`、`.ae-spinner-orbit`、`.ae-spinner-prism`、`.ae-spinner-fold`、`.ae-spinner-echo`、`.ae-sr-only` | `<progress class="ae-progress" max="100" value="68">68%</progress>`；未知进度用 `<span class="ae-spinner" role="status" aria-label="扫描中"></span>` 或省略 `value` 的进度条。`.ae-spinner-orbit`（轨道）、`.ae-spinner-prism`（棱镜折面）、`.ae-spinner-fold`（玻璃折板）与 `.ae-spinner-echo`（同心回声）为纯 CSS 几何变体，共享尺寸与颜色变量，尊重减少动效与强制颜色。 |
| 加载骨架 Skeleton | `.ae-skeleton`、`.ae-skeleton-text`、`.ae-skeleton-block`、`.ae-skeleton-circle` | `<div class="ae-skeleton ae-skeleton-block" aria-hidden="true"></div>`；容器设 `aria-busy="true"`，结束后替换为真实内容。 |

<a id="desktop-controls"></a>

## 桌面操作与表单扩展（源码预览）

本节的 12 项组件随当前仓库源码提供，尚未收入 `web/v0.2.0` 的发行包。使用同一份源码中的 `aether.css` 和 `aether.js`。脚本自动初始化静态页面，动态插入节点后调用 `Aether.enhance(container)`，可以重复调用。每组菜单和对话框请使用独立的 ID。

### 树形视图 TreeView 与可拖动分栏 SplitView

```html
<div class="ae-split" data-ae-position="38" data-ae-min="20" data-ae-max="80" style="height:240px">
  <ul class="ae-tree" aria-label="工作区">
    <li aria-expanded="true" data-value="assets"><span>设计资源</span>
      <ul>
        <li data-value="palette" aria-selected="true"><span>色卡</span></li>
        <li data-value="icons"><span>图标</span></li>
      </ul>
    </li>
    <li data-value="draft"><span>草稿</span></li>
  </ul>
  <div class="ae-splitter" aria-label="工作区宽度"></div>
  <section>预览区</section>
</div>
```

- 树节点采用 `li > span` 作为标签，分支增加同级的 `ul`。分支默认收起。点击、Enter 或空格选中节点并切换分支。上下键移动焦点，右键展开或进入子级，左键收起或返回父级。Home、End 和输入名称前缀可定位节点。禁用分支使用 `aria-disabled="true"`。监听树根的 `change` 读取 `event.detail.item` 和 `event.detail.value`。
- 分栏依次放两个面板和中间的分隔条。`data-ae-position` 为首个面板占可用空间的百分比，默认 50，`data-ae-min` 和 `data-ae-max` 默认为 15 和 85。设 `data-ae-orientation="vertical"` 时上下排列，需给出可用高度。
- 拖动时分栏派发 `input`，结束后派发 `change`，读取 `view.dataset.aePosition`。方向键每次调节 1 个百分点，按住 Shift 调节 10 个百分点。Home 和 End 到达两端限制，双击还原初值。监听时用 `event.target === view` 区分子控件的冒泡事件。

### 菜单栏 MenuBar、右键菜单 ContextMenu 与工具栏 ToolBar

```html
<div class="ae-menubar" aria-label="文档菜单">
  <button type="button" class="ae-btn ae-btn-ghost" aria-controls="file-actions">文件</button>
  <div id="file-actions" class="ae-menu" hidden>
    <button type="button">新建文档</button>
    <button type="button" disabled>打印</button>
  </div>
  <button type="button" class="ae-btn ae-btn-ghost" aria-controls="edit-actions">编辑</button>
  <div id="edit-actions" class="ae-menu" hidden>
    <button type="button">撤销</button>
    <button type="button">重做</button>
  </div>
</div>
<button type="button" class="ae-btn" data-ae-context-menu="asset-actions" data-ae-context-click>素材操作</button>
<div class="ae-menu" id="asset-actions" hidden>
  <button type="button">创建副本</button>
  <button type="button">重命名</button>
</div>
<div class="ae-toolbar" aria-label="文字格式">
  <button type="button" class="ae-btn ae-btn-ghost" aria-pressed="false">加粗</button>
  <button type="button" class="ae-btn ae-btn-ghost" aria-pressed="false">斜体</button>
  <span role="separator"></span>
  <button type="button" class="ae-btn">保存</button>
</div>
```

- 菜单栏的直接子按钮通过 `aria-controls` 控制对应的 `.ae-menu`。左右键切换菜单，上下键打开或移动到可用命令。用原生 `disabled` 禁用按钮。按 Esc 返回触发器，点外部关闭。应用负责监听命令按钮的 `click`。
- 右键菜单支持指针定位、菜单键和 Shift+F10。`data-ae-context-click` 让按钮也响应普通点击与触屏点按，省略它可保留原来的主操作。
- 工具栏支持左右键、Home、End，设置 `data-ae-orientation="vertical"` 后改用上下键。声明 `aria-pressed` 的按钮会自动切换状态，工具栏派发的 `change` 可通过 `event.detail.button` 取得该按钮。

### 命令面板 CommandPalette 与快捷键录入 KeySequenceEdit

```html
<button type="button" class="ae-btn" data-ae-open="actions"
  aria-keyshortcuts="Control+Shift+P Meta+Shift+P">搜索命令</button>
<dialog class="ae-dialog ae-command-palette" id="actions" aria-label="命令面板" data-ae-command-shortcut>
  <input type="search" class="ae-input" aria-label="搜索命令" autofocus>
  <div class="ae-command-list" aria-label="可用命令">
    <button type="button" data-ae-keywords="save draft">保存草稿</button>
    <button type="button" data-ae-keywords="export pdf">导出 PDF</button>
  </div>
  <button type="button" class="ae-btn" data-ae-close>取消</button>
</dialog>
<label>快速打开
  <input type="text" class="ae-input ae-key-sequence" name="shortcut" value="Ctrl+K" readonly>
</label>
```

- 命令面板按文本和 `data-ae-keywords` 过滤，支持空格分隔的多个关键词。上下键切换候选，Enter 激活命令按钮，Esc 关闭。打开时清空上一次搜索。页面最多为一个面板设置 `data-ae-command-shortcut`，启用 Ctrl / ⌘ + Shift + P。省略该属性时由宿主决定打开方式。系统或浏览器保留的按键可能无法传给页面。
- 快捷键字段只在聚焦时记录一次组合，更新原生文本值并派发 `input` 和 `change`。Backspace 或 Delete 清空，Esc 恢复聚焦时的值，Tab 离开。应用负责冲突检查、持久化和快捷键注册。

### 颜色选择器 ColorPicker 与文件拖放区 DropZone

```html
<form>
  <input type="color" class="ae-color-picker" aria-label="强调色" name="accent" value="#417ca3">
  <div class="ae-dropzone">
    <label>拖入图片，或点击选择
      <input type="file" accept="image/*" name="images" multiple>
    </label>
  </div>
  <button type="reset" class="ae-btn">重置</button>
</form>
```

- 颜色字段保留原生取色器。旁边的文本框接受带或不带 `#` 的三位或六位十六进制值，回车或失焦时应用。无效值保留上次颜色并标记错误，按 Esc 还原。监听原始 `input[type=color]` 读取颜色值。
- 拖放区沿用文件字段的 `accept`、`multiple` 和 `disabled`。支持选择、拖入和清除，在原始字段的 `change` 事件中读取 `input.files`。拒绝的拖放批次保留原选择，监听 `ae-file-reject` 读取 `event.detail.message`。组件只更新本地表单，不发起上传。

### 面包屑 Breadcrumb、折叠面板 Accordion 与状态栏 StatusBar

```html
<nav class="ae-breadcrumb" aria-label="当前位置">
  <a href="./">工作区</a><span aria-current="page">项目设置</span>
</nav>
<div class="ae-accordion" data-ae-single>
  <details open><summary>基本信息</summary><p>项目名称和说明</p></details>
  <details><summary>版本记录</summary><p>查看最近修改</p></details>
</div>
<div class="ae-statusbar">
  <span role="status">已保存</span><span>行 12，列 3</span><span>UTF-8</span>
</div>
```

面包屑与状态栏只需 CSS。实际链接由应用提供，变化的状态文字可用 `role="status"` 播报。折叠面板沿用原生 `details` 的 `open` 和 `toggle`，上下键、Home、End 移动标题焦点，`data-ae-single` 限制同层最多展开一项。


<a id="web-controls"></a>

## 侧栏、浮层、输入与分页

以下接口从 `0.2.0` 起提供。使用同一版本的 `aether.css` 和 `aether.js`。静态页面会自动初始化。将新片段插入文档后，可以调用 `Aether.enhance(container)`。重复调用会跳过已经初始化的节点。

### 侧栏导航 Sidebar

```html
<aside class="ae-sidebar ae-radius-panel" data-ae-container="on">
  <div class="ae-sidebar-header">
    <span class="ae-sidebar-heading">我的项目</span>
    <button class="ae-sidebar-collapse" type="button" aria-label="折叠侧边栏"></button>
  </div>
  <button class="ae-sidebar-toggle" type="button">展开或收起工作区</button>
  <nav class="ae-sidebar-nav" aria-label="工作区">
    <a class="ae-sidebar-item" href="#overview" aria-current="page">概览</a>
    <a class="ae-sidebar-item" href="#tasks">任务 <span class="ae-sidebar-meta">8</span></a>
    <button class="ae-sidebar-item" type="button" disabled>归档</button>
  </nav>
</aside>
```

宿主在路由变化时更新 `aria-current="page"`。按钮可用 `aria-pressed="true"` 表示选中。上下方向键和 Home、End 移动焦点，跳过禁用项。

- 宽屏下，`.ae-sidebar-header` 中的 `.ae-sidebar-collapse` 可折叠整个侧栏。省略按钮即可保持展开。默认折叠宽度为 64px，可用 `--ae-sidebar-collapsed-width` 修改。使用网格布局时，为侧栏所在列设置 `auto`，内容列使用 `minmax(0, 1fr)`。
- 折叠时仍需切换分类，可在 `.ae-sidebar-nav` 上添加 `data-ae-rail`。为每个导航项提供图标、`aria-label` 和 `title`，用 `.ae-sidebar-label` 包裹文字。折叠后仅显示图标，标题、标签和计数自动隐藏。
- 视口宽度不超过 720px 时，使用导航之前的同级按钮 `.ae-sidebar-toggle` 控制列表。点击导航项或按 Esc 收起列表。省略此按钮即可在窄屏保持展开。桌面与窄屏的展开状态互相独立。

### 文字提示 Tooltip 与气泡卡片 Popover

```html
<button type="button" class="ae-btn" data-ae-tooltip="保存到本地草稿">保存</button>
<button type="button" class="ae-btn" data-ae-popover="share-panel">共享设置</button>
<div id="share-panel" class="ae-popover" aria-label="共享设置" hidden>
  <label>允许评论 <input type="checkbox" class="ae-switch"></label>
  <button type="button" class="ae-btn" data-ae-dismiss>完成</button>
</div>
```

提示只展示纯文本，悬停或聚焦触发，脚本保留已有的 `aria-describedby` 引用。可交互内容使用 Popover。每个触发器关联独立的面板 ID。打开后焦点进入面板，按 Esc 或通过 `data-ae-dismiss` 关闭时焦点回到触发器。点击外部或将焦点移出也会关闭。浮层根据视口空间上下翻转，并随滚动和窗口尺寸变化重新定位。

### 表单控件

```html
<form id="project">
  <label for="city">城市</label>
  <select id="city" name="city" class="ae-select ae-combobox">
    <option value="hz">杭州</option><option value="sh">上海</option>
  </select>
  <label for="tags">标签</label>
  <select id="tags" name="tags" class="ae-select ae-multiselect" multiple data-ae-placeholder="添加标签…">
    <option selected>设计</option><option>开发</option><option disabled>归档</option>
  </select>
  <input class="ae-input ae-input-number" aria-label="数量" name="count" type="number" min="0" max="10" step="0.5" value="1">
  <input class="ae-input ae-date-picker" aria-label="日期" name="date" type="date">
  <input class="ae-input ae-time-picker" aria-label="时间" name="time" type="time" min="08:00" max="21:00">
  <button type="reset" class="ae-btn">重置</button>
</form>
```

| 组件 | 操作 |
| --- | --- |
| ComboBox | 输入按选项文本过滤，上下键导航，Enter 选择，Esc 取消过滤。禁用选项不可选。 |
| MultiSelect | 原生 `multiple` 决定多选模式。Enter 切换选择，点击标签移除，搜索框为空时 Backspace 移除最后一个可编辑标签。 |
| InputNumber | 加减按钮按 `step` 步进，支持小数和上下限。仍可直接编辑数值。 |
| DatePicker | 日历从周一开始。方向键移动一天或一周，Home、End 移至周首或周末，PageUp、PageDown 切换月份，Enter 选中。 |
| TimePicker | 在面板中选择时、分，含秒值或秒级步长时可选秒。点击确定后写回原生字段。 |

原生字段持有最终值，保留表单提交、校验和重置行为。读取多选值用 `new FormData(form).getAll('tags')`。控件提交新值时派发冒泡的 `input` 与 `change` 事件，搜索过程不改写原值。脚本直接更新 `value` 或 `selected` 后，请向原字段派发 `change` 同步显示。日期和时间的范围、步长交由浏览器校验。

### 分页 Pagination

```html
<nav id="pages" class="ae-pagination" aria-label="任务分页" data-ae-pages="20" data-ae-page="4"></nav>
<script>
  const pages = document.getElementById('pages');
  pages.addEventListener('change', () => {
    const page = Number(pages.dataset.aePage);
    console.log(page);
  });
</script>
```

页码从 1 开始。`data-ae-pages` 指总页数，`data-ae-page` 指当前页。点击按钮会更新当前页并派发 `change`，宿主负责获取或切分数据。直接修改属性会更新按钮并校正越界页码，不触发业务事件。

## 布局、导航与容器

| 通用名称 / 需求别名 | CSS 类 / JS API | 最小用法与组合 |
| --- | --- | --- |
| 卡片 Card（专辑卡片 / 艺人卡片） | `.ae-card` + `.ae-tint-*` | `<article class="ae-card" data-ae-container="on">…</article>`；默认关闭时卡片不绘制容器表面，需要可见卡片时局部加 `data-ae-container="on"` 或在根级启用；专辑/艺人卡片内组合 `.ae-detail-cover`、封面图、标题与 `.ae-detail-actions`。 |
| 顶栏 Topbar | `.ae-topbar`、`.ae-topbar-fixed`、`data-ae-sticky="off"` | `<header class="ae-topbar" data-ae-container="on">…</header>`；粘性定位，直接子项自动换行。 |
| 底部导航 BottomNavigation | `.ae-bottombar`、`.ae-bottombar-fixed`、`data-ae-sticky="off"` | `<footer class="ae-bottombar" data-ae-container="on">…</footer>`；放入真实 `<a href>` 或按钮，当前项用 `aria-current="page"`。无内置标签页 JS。 |
| 侧边栏 Sidebar / NavigationRail | `.ae-sidebar` | `<aside class="ae-sidebar" data-ae-container="on" aria-label="侧栏">…</aside>`；720px 以下自动全宽堆叠。 |
| 抽屉 Drawer / SidePanel / 移动抽屉 | `.ae-dialog.ae-drawer`、`data-ae-side="left"`、`.ae-drawer-header`、`.ae-drawer-body`、`.ae-drawer-footer` | `<dialog class="ae-dialog ae-drawer" id="queue" aria-labelledby="queue-title">…</dialog>`，用 `<button data-ae-open="queue">` 打开、`[data-ae-close]` 或 Escape/遮罩关闭；`aether.js` 负责开关与退场动画。播放队列抽屉可直接把 `Aether.media.mountList(..., { variant: 'queue' })` 挂到 `.ae-drawer-body`。 |
| 对话框 Dialog | `.ae-dialog`、`data-ae-open`、`data-ae-close`、`data-ae-backdrop="subtle\|default\|strong\|none"` | 同抽屉，去掉 `.ae-drawer` 即为居中对话框。 |
| 确认框 ConfirmDialog | `Aether.confirm(options)` 或 `<dialog class="ae-dialog">`；`.ae-confirm-actions` | `if (await Aether.confirm({ title: '删除扫描路径？', message: '仅移除本地记录。', confirmText: '删除', danger: true })) { … }`；返回 `Promise<boolean>`，`danger: true` 时确认按钮为 `.ae-btn-danger`，默认聚焦取消。也可用普通 `.ae-dialog` 自定义表单。 |
| 下拉操作 Dropdown | `details.ae-dropdown`、`.ae-menu` | `<details class="ae-dropdown"><summary class="ae-btn">更多</summary><div class="ae-menu"><button type="button">复制</button></div></details>`；`aether.js` 增强键盘与关闭行为。 |
| 标签页 Tabs | `.ae-tabs`、`[role="tablist"]`、`.ae-tab`、`[role="tabpanel"]` | 按 WAI-ARIA 写出 `tab` / `tabpanel` 与 `aria-selected`、`aria-controls`、`hidden`；`aether.js` 在首次就绪时绑定方向键与面板切换，并在 `.ae-tabs[data-ae-orientation="vertical"]` 时同步 `aria-orientation="vertical"` 与上下键导航；标签栏容器 `.ae-tabs [role="tablist"]` 受 `data-ae-container` 控制，默认不绘制表面。详见「排列方向 Orientation」。 |
| 列表 List / DataList（播放列表列表视图） | `.ae-list`、`.ae-list-item`、`.ae-list-item-leading`、`.ae-list-item-body`、`.ae-list-item-title`、`.ae-list-item-meta`、`.ae-list-item-trailing` | `<ul class="ae-list" data-ae-container="on"><li><button type="button" class="ae-list-item" aria-current="true"><span class="ae-list-item-body"><span class="ae-list-item-title">曲目</span><span class="ae-list-item-meta">艺人</span></span></button></li></ul>`；当前项用 `aria-current` 或 `aria-selected="true"`。通用媒体列表另有 `mountList`，见下节。 |
| 表格 DataTable | `.ae-table`、`.ae-data-scroll` | 宽表或长表套可聚焦滚动容器：`<div class="ae-data-scroll" tabindex="0" role="region" aria-label="用户表格"> <table class="ae-table" data-ae-container="on">…</table></div>`；`caption` 说明数据，表头用 `scope`。 |
| 详情头图 DetailHeader / Hero | `.ae-detail-header`、`.ae-detail-cover`、`.ae-detail-content`、`.ae-detail-eyebrow`、`.ae-detail-title`、`.ae-detail-description`、`.ae-detail-meta`、`.ae-detail-actions` | 专辑详情头图：`<header class="ae-detail-header" data-ae-container="on"><div class="ae-detail-cover"><img …></div><div class="ae-detail-content"><p class="ae-detail-eyebrow">专辑</p><h1 class="ae-detail-title">…</h1><ul class="ae-detail-meta">…</ul><div class="ae-detail-actions">…</div></div></header>`。`.ae-detail-cover` 可放封面图或 `aria-hidden="true"` 的装饰几何 SVG。 |
| 内容面板 ContentPanel | `.ae-content-panel`、`data-ae-align="left\|center\|right"`、`.ae-content-panel-title`、`.ae-content-panel-body`、`.ae-content-panel-actions` | `<section class="ae-content-panel ae-card" data-ae-container="on" data-ae-align="center"><h3 class="ae-content-panel-title">…</h3><p class="ae-content-panel-body">…</p><div class="ae-content-panel-actions"><button class="ae-btn">…</button></div></section>`；可独立使用或与 `.ae-card` 组合，标题、正文与操作随对齐变化。`mountTimedText` 的 `align` 选项输出同名 `data-ae-align`。 |
| 摘要 Summary（扫描结果摘要） | `.ae-summary`、`.ae-summary-header`、`.ae-summary-title`、`.ae-summary-note`、`.ae-summary-list` / `.ae-summary-grid`、`.ae-summary-item`、`.ae-summary-key`、`.ae-summary-value`、`.ae-summary-meta`、`.ae-summary-rows`、`.ae-summary-row` | 用 `<section class="ae-summary" data-ae-container="on">…</section>` 或 `<dl class="ae-summary-list">` 与 `.ae-summary-item` 展示键值；`.ae-summary-value` 可加 `.ae-success` / `.ae-warning` / `.ae-danger`。 |
| 统计卡 StatCard / MetricCard（管理统计卡片） | `.ae-stat`、`.ae-stat-header`、`.ae-stat-label`、`.ae-stat-value`、`.ae-stat-trend`、`.ae-stat-meta`、`.ae-stat-footer` | `<article class="ae-stat" data-ae-container="on"><div class="ae-stat-header"><span class="ae-stat-label">曲目</span><span class="ae-stat-trend ae-success">+12</span></div><strong class="ae-stat-value">1,280</strong><p class="ae-stat-meta">本次扫描</p></article>`。 |
| 空状态 EmptyState | `.ae-empty-state`、`.ae-empty-state-icon`、`.ae-empty-state-title`、`.ae-empty-state-description`、`.ae-empty-state-actions` | 内含标题、说明与下一步按钮；可加 `.ae-success` / `.ae-warning` / `.ae-danger` 改变图标颜色。 |
| 错误状态 ErrorState | `.ae-empty-state.ae-danger` 或 `.ae-alert.ae-danger` | 失败时保留输入与重试入口：`<section class="ae-empty-state ae-danger" data-ae-container="on" role="alert"><span class="ae-empty-state-icon" aria-hidden="true">…</span><h2 class="ae-empty-state-title">加载失败</h2><p class="ae-empty-state-description">…</p><div class="ae-empty-state-actions"><button class="ae-btn">重试</button></div></section>`。 |
| 轻提示 Toast | `Aether.toast(message)`、`.ae-toast-region`、`.ae-toast` | `Aether.toast('已保存')`；纯文本礼貌播报，4 秒后消失，最多同时 3 条。 |
| 动态动效 Motion（动态创建 / 删除） | `.ae-enter-fade` / `.ae-enter-rise` / `.ae-enter-scale`、`.ae-exit-fade` / `.ae-exit-rise` / `.ae-exit-scale`、`Aether.motion.enter(el, variant?, options?)` / `exit(el, variant?, options?)` / `remove(el, variant?, options?)` | 纯 opt-in，仅动画被加类或被传入元素自身，不选择后代、不自动接入现有组件。`variant` 支持 `fade` / `rise` / `scale` / `collapse`（进入默认 `rise`，退出与移除默认 `fade`）；`options` 支持 `duration`、`easing`、`delay`、`distance`、`scale`。进入约 220ms 先快后慢，退出约 140ms 先慢后快；CSS 进入使用 `backwards` 不长期覆盖宿主悬停/激活状态，退出使用 `forwards` 保留终态；`remove` 在退出后移除元素。`prefers-reduced-motion: reduce` 下立即完成且不产生动画；返回 `Promise<void>`，重复调用会取消并接续当前状态，已断开/隐藏元素立即完成。既有 Dialog、Toast、Drawer、Tabs、PathListEditor、Chart、Skeleton、Spinner 的内置动画与子元素表现保持不变。 |
| 空间版 Spatial 2D | `.ae-spatial-scene`、`data-ae-spatial`、`data-ae-breathe`、`.ae-spatial-panel`、`data-ae-pose="sidebar\|card\|dock"`、`data-ae-depth="far\|near"` | 给单个卡片或侧栏加场景与姿态（卡片同时受 `data-ae-container` 控制，默认关闭时不绘制表面），详见 [组件说明](../../docs/components.md#局部圆角与-spatial-2d)。 |

## 数据可视化与代码

| 通用名称 | API / CSS 类 | 最小用法与组合 |
| --- | --- | --- |
| 图表 Charts | `Aether.chart(host, options)`；`.ae-card.ae-chart`、`.ae-chart-data-toggle`、`.ae-data-scroll` | `const chart = Aether.chart(host, { type: 'line', title: '延时', unit: ' ms', labels: ['09:00'], series: [{ name: '搜索', values: [42] }] })`；`chart.update({ type: 'bar' })` 局部更新。`null` 表示缺测。 |
| 代码卡片 CodeCard | `Aether.codeCard(host, options)`；`.ae-card.ae-code-card` | `const card = Aether.codeCard(host, { title: 'pulse.js', language: 'js', code: 'const x = 1;' })`；支持 `wrap`、`lineNumbers`、`update(patch)`。 |

## `window.Aether` API 总表

| API | 参数 | 返回 / 说明 |
| --- | --- | --- |
| `Aether.ready` | 无 | `Promise<void>`；在核心与所有经典 `defer` 媒体脚本执行完毕（`DOMContentLoaded`）后 resolve，文档已就绪时微任务立即 resolve。 |
| `Aether.enhance(scope?)` | 已插入文档的元素或 `document`（默认） | 增强当前节点和后代的声明式控件，重复调用不会叠加监听器。 |
| `Aether.toast(message)` | 纯文本字符串 | 无返回值；右下角轻提示，自动尊重减少动效。 |
| `Aether.motion.enter(el, variant?, options?)` | 元素、`'fade' \| 'rise' \| 'scale' \| 'collapse'`（默认 `'rise'`）、`{ duration?, easing?, delay?, distance?, scale? }` | `Promise<void>`；仅动画传入元素自身的 `opacity` / `translate` / `scale`（或 `collapse` 的 `height`），完成后清理临时状态使宿主原有 hover / focus / 过渡继续生效。 |
| `Aether.motion.exit(el, variant?, options?)` | 元素、`'fade' \| 'rise' \| 'scale' \| 'collapse'`（默认 `'fade'`）、同上 | `Promise<void>`；退出并保留终态供宿主移除或后续 `enter` 恢复，不触碰子元素。 |
| `Aether.motion.remove(el, variant?, options?)` | 元素、`'fade' \| 'rise' \| 'scale' \| 'collapse'`（默认 `'fade'`）、同上 | `Promise<void>`；退出完成后从文档移除该元素。重复调用会取消旧动画并接续当前状态；`prefers-reduced-motion: reduce` 下立即完成且不产生动画。 |
| `Aether.confirm(options)` | `{ title?, message?, confirmText?, cancelText?, danger? }` | `Promise<boolean>`；文案随页面 `lang` 提供中英文默认值，关闭或取消返回 `false`。 |
| `Aether.chart(host, options)` | `{ type?, title?, unit?, labels, series, animate? }` | 图表实例 `{ update(patch) }`；无效字段抛 `TypeError` 且保留旧渲染。 |
| `Aether.codeCard(host, options)` | `{ title?, language?, meta?, code?, lineNumbers?, wrap? }` | 代码卡片实例 `{ update(patch) }`；失效字段抛 `TypeError`。 |
| `Aether.pathListEditor(host, options)` | 空容器、`{ label?, placeholder?, addLabel?, listLabel?, editLabel?, removeLabel?, saveLabel?, cancelLabel?, emptyTitle?, emptyDescription?, emptyError?, items?, disabled?, onChange? }` | 路径列表编辑器实例 `{ update(patch), add(value), remove(index), getItems(), setItems(items), setDisabled(disabled), destroy() }`；`items` 必须为字符串数组，无效选项或更新抛 `TypeError`；`Aether.collectionEditor` 为同一函数的别名。 |
| `Aether.media.createPlayer(audio, options?)` | 原生 `<audio>`、`{ initialVolume?: number, initialMuted?: boolean, onVolumeChange?: (state) => void }` | 播放器实例，见下节。`initialVolume` 限制在 0–1；`onVolumeChange({ volume, muted })` 在音频 `volumechange` 时触发。 |
| `Aether.media.mountTransport(root, player, options?)` | 空容器、播放器、`{ variant?: 'full' \| 'mini' \| 'dock', compact?: boolean, surface?: 'card' \| 'none', onOpenTrack?: (track) => void, trackHref?: (track) => string, onOpenQueue?: (player) => void, queueLabel?: string }` | 返回清理函数。`variant` 默认 `full`，非法值回退 `full`；`surface` 默认 `card`，非法值回退 `card`；`none` 时在生成的 Transport 根节点本地设置 `data-ae-container="off"` 并加 `ae-transport-surface-none`，即使根元素 `data-ae-container="on"` 也关闭自身容器背景/模糊/阴影，保留内部控件、进度、焦点与无障碍状态；`full`/`mini`/`dock` 均支持。`compact: true` 为 `mini` 的兼容别名，同时提供时显式 `variant` 优先。`trackHref` 优先渲染为 `<a href>`，否则 `onOpenTrack` 渲染为 `<button type="button">`；无当前条目时禁用。提供 `onOpenQueue` 时在 `mini`（含 `compact`）与 `dock` 渲染语义队列按钮，`queueLabel` 默认 `'播放队列'`。 |
| `Aether.media.mountList(root, player, options?)` | 空容器、播放器、`{ variant?: 'queue', heading?, addLabel?, searchPlaceholder?, … }` | 返回清理函数；`variant: 'queue'` 为播放队列。 |
| `Aether.media.mountTimedText(root, player, options?)` | 空容器、播放器、`{ textKey?, heading?, ariaLabel?, align?: 'left' \| 'center' \| 'right', emptyText?, idleText?, followOn?, followOff? }` | 返回清理函数；默认读取 `track.timedText`。缺少或空字符串显示空状态（`emptyText` 默认 `'暂无同步文本'`，无当前曲目时 `idleText` 默认 `'选择一个条目查看同步文本'`）；纯文本无时间戳进入纯文本模式；LRC 渲染逐行同步歌词。订阅播放器变化，`player.updateTrack()` 更新当前曲目后自动重新解析渲染。`align` 默认 `left`，输出 `data-ae-align`，与 `.ae-content-panel[data-ae-align]` 契约一致。 |
| `Aether.media.mountVideoPlayer(host, options?)` | 空容器、`{ src?, sources?, srcObject?, poster?, title?, tracks?, autoplay?, muted?, loop?, initialVolume?, initialMuted?, playbackRates?, autoHide?, surface?, startTime?, live?, liveLabel?, liveEdgeTolerance?, onReady?, onPlay?, onPause?, onEnded?, onTimeUpdate?, onVolumeChange?, onFullscreenChange?, onLiveStateChange?, onError? }` | 返回控制器实例（含 `root`、`video`、`play`、`pause`、`toggle`、`seek`、`seekBy`、`setVolume`、`setMuted`、`toggleMute`、`setPlaybackRate`、`requestFullscreen`、`exitFullscreen`、`toggleFullscreen`、`requestPictureInPicture`、`setSource`、`setSourceObject`、`setLiveMode`、`jumpToLive`、`getSnapshot`、`subscribe`、`destroy`）；仅需 `aether.css` + `aether.js` + `video.css` + `video.js`。详见下节「视频播放器 VideoPlayer」。 |

## 通用媒体组件 `media/`

### MediaTrack schema

传给 `player.setTracks(list)` 的每个条目按以下 schema 接收，播放器不解析或改写宿主扩展字段：

| 字段 | 必填 | 类型 | 说明 |
| --- | --- | --- | --- |
| `id` | 是 | 非空字符串 | 队列内唯一标识；重复或缺失的条目会被 `setTracks` 过滤。 |
| `src` | 是 | 非空字符串 | 音频 URL 或 Blob URL；空白字符串会被过滤。 |
| `title` | 否 | 字符串 | 显示标题；缺失时界面使用「未命名条目」。 |
| `artist` | 否 | 字符串 | 艺人/作者。 |
| `album` | 否 | 字符串 | 专辑/合集。 |
| `cover` | 否 | 字符串 | 封面图片 URL；宿主可将自己的字段（如 `coverArt`）映射到此字段。 |
| `timedText` | 否 | 字符串 | 同步文本（LRC 时间标记）；`mountTimedText` 默认读取此字段，可用 `textKey` 切换。 |
| `duration` | 否 | 数值/字符串 | 时长元数据，播放器保留但以音频元素实际 `duration` 计算进度。 |
| 其他自定义字段 | 否 | 任意 | 例如 `coverArt`、`lyrics`，随浅拷贝冻结保留，可在 `player.tracks` 与 `player.current` 读取。 |

### 曲目列表、状态快照与 `updateTrack`

- `player.setTracks(list)`：过滤缺少合法 `id` / `src` 或 `id` 重复的条目；对每条 track 做浅拷贝并 `Object.freeze`，按顺序存入只读的 `player.tracks`，未冻结前不修改宿主传入对象。替换列表后选中新列表首条、重置随机顺序并回收不再使用的本地 ObjectURL。当前曲目 `player.current` 可读到全部宿主自定义字段。
- `player.appendTracks(list)`：沿用 `setTracks` 的校验与去重规则（非空字符串 `id`、非空 `src`，跳过已有 `id` 与列表内重复项），把合法的冻结浅拷贝追加到 `player.tracks` 末尾，返回本次实际追加的数量（无有效条目或已销毁返回 `0`）。不改变当前曲目与播放位置；无当前曲目时选中新增首条并重置顺序；`shuffle` 开启时把新增条目混入当前曲目之后的顺序；有新增时通知订阅者。
- `player.updateTracks(list, { preserveCurrent = true } = {})`：整体替换列表，默认按 `id` 保留当前曲目并返回 `true`（已销毁返回 `false`）。同 `id` 且 `src` 未变时只替换为新的冻结元数据对象，保留播放位置与音频状态；同 `id` 但 `src` 改变时重新加载并在原本播放时保留播放意图；当前曲目不在新列表时回退选中首条（空列表为无当前曲目）。`preserveCurrent: false` 等同 `setTracks(list)`（选中首条）。列表替换后重置随机顺序、回收不再使用的本地 ObjectURL 并通知订阅者。
- `player.updateTrack(id, patch)`：按 `id` 查找条目，校验 `id`、`patch`（普通对象）与 `patch.src`（修改时必须为非空字符串），合并 `patch` 并保留原 `id`，冻结替换 `player.tracks` 中的位置与 `order` 中的同一位置；无效输入返回 `false`，成功返回 `true`。更新当前曲目的元数据不会暂停或重载音频，也不会改变播放位置；只有 `patch.src` 真正改变时才重新加载当前音频，并在原本播放时保留播放意图。更新完成后通知订阅者，`mountTimedText` 会重新解析并渲染当前曲目同步文本。
- `player.getSnapshot()`：返回一次性构建的冻结对象 `{ tracks, current, repeat, shuffle, error, volume, muted, playing, waiting, audio }`；`tracks` 与 `current` 本身也是冻结对象，`audio` 为只读引用的原生音频元素。适合在一次渲染中一致读取状态。
- `player.subscribe(fn)`：回调接收 `(player, snapshot)`，`snapshot` 即本次通知的冻结快照（只读 `player` 的单参数监听保持兼容），返回取消订阅函数。`setTracks`、`appendTracks`、`updateTracks`、`updateTrack`、`addFiles`、`remove`、`play`、`setRepeat`、`setShuffle`、错误变化与音频 `play` / `pause` / `playing` / `waiting` / `canplay` / `loadedmetadata` / `ended` / `error` 事件触发通知；不发送高频 `timeupdate` 通知，音量变化仍通过 `onVolumeChange` 回调。
- 只读派生属性：`player.playing` 为存在当前曲目、未暂停、未结束且无错误；`player.waiting` 为 `playing` 且 `audio.readyState < HAVE_FUTURE_DATA`（缓冲等待中）。两者同时包含在 `getSnapshot()` 与订阅快照中。
- **音量 API**：`createPlayer(audio, { initialVolume, initialMuted, onVolumeChange })` 在创建时应用 `initialVolume`（会限制到 0–1）与 `initialMuted`。实例提供只读 `volume`、`muted` 与 `setVolume(value)`、`setMuted(boolean)`；`player.audio` 仍是受支持的底层 handle。音频 `volumechange`（含 Transport 音量滑块与静音按钮）触发 `onVolumeChange({ volume, muted })`。跨会话持久化由宿主在回调中写入存储，并在下次创建时传回 `initialVolume` / `initialMuted`。
- **异步 timed-text 行为**：`mountTimedText` 读取 `track[textKey]`（默认 `timedText`）。当前曲目存在但字段缺失或为空字符串时显示 `emptyText`（默认 `'暂无同步文本'`）；当前无曲目时显示 `idleText`（默认 `'选择一个条目查看同步文本'`）；有文本但无合法时间戳时进入纯文本模式（显示 `.ae-timed-text-plain` 与「纯文本」标签，隐藏跟随按钮）；含 LRC 时间戳时渲染逐行同步歌词并支持跟随、点击定位与上下键浏览。宿主在曲目选中后异步取得歌词，调用 `player.updateTrack(trackId, { timedText: lrc })` 即可热更新，不暂停、不重载、不重置播放位置，面板随订阅通知自动重新解析渲染。

### Transport 变体、槽位与队列动作

`mountTransport(root, player, { variant?, compact?, surface?, onOpenTrack?, trackHref?, onOpenQueue?, queueLabel? })` 默认渲染非交互封面与曲目信息 DOM（除非提供导航选项）。

| 项目 | 契约 |
| --- | --- |
| `variant: 'full'` | 默认卡片；窄容器纵向堆叠，容器宽度 ≥520px 时封面居左、状态/信息/进度/控制/音量居右。 |
| `variant: 'mini'` | 迷你播放条：`cover info controls` 一行、进度与状态在下；容器宽度 ≥580px 时进度并入首行，极窄容器（≤245px）折行为 `cover info` / `time` / `controls` / `status`。不渲染随机、循环与音量控件；非错误/等待状态时隐藏状态文案。`compact: true` 为等价兼容别名，同时提供时显式 `variant` 优先。 |
| `variant: 'dock'` | 桌面停靠长条：左侧封面与标题/状态，中间播放控制与进度，右侧音量与队列。`sound` 槽为稳定列结构 grid：静音 `auto` / 体积滑块 `minmax(0, 1fr)` / 百分比 `auto` / 可选队列 `auto`（`:has(.ae-transport-queue)`），子项 `min-width: 0`、滑块 `width: 100%`，同一基线不换行溢出。容器 ≤759px 时折行为 `cover info sound` + 时间/控制/状态整行（sound 列 190–230px）；≤559px 时 sound 整行显示，不挤压进度与控制区。 |
| 非法 `variant` | 回退为 `'full'`。 |
| `surface` | `'card'`（默认）保持原有卡片容器表面；`'none'` 在根节点 `.ae-card.ae-transport` 本地设置 `data-ae-container="off"` 并加 `ae-transport-surface-none` 标记，即使根元素 `data-ae-container="on"` 也关闭自身背景、背景模糊与阴影，保留内部控制填充、进度轨道、焦点轮廓与无障碍状态；`full`、`mini`、`dock` 均支持；非法值回退 `'card'`。 |
| 内嵌底栏示例 | `<footer class="ae-bottombar" data-ae-container="on"><div id="dock"></div></footer>`，调用 `mountTransport(document.getElementById('dock'), player, { variant: 'dock', surface: 'none' })`；只有外层 `.ae-bottombar` 绘制背景，Transport 根节点透明、无模糊、无阴影。完整示例见 `showcase/examples/dock-bar.html`。 |
| 稳定槽位 | 生成节点带 `data-ae-slot`：`cover`（封面）、`info`（标题/艺人）、`status`（`role="status"` 状态标签）、`progress`（时间与进度条）、`controls`（播放控制）、`sound`（音量组，非 mini），以及 `sound` 内子槽位 `mute`（静音按钮）、`volume`（音量滑块）、`volume-value`（百分比）与 `queue`（队列按钮，仅在提供 `onOpenQueue` 且为 `mini`/`dock` 时渲染；mini 位于 `controls` 内，dock 位于 `sound` 内第 4 列）。 |
| 队列动作 | 提供 `onOpenQueue(player)` 时在 `mini`（含 `compact`）与 `dock` 渲染语义 `<button type="button">` 队列按钮（键盘可达、焦点样式、`aria-label`/`title` 取 `queueLabel`，默认 `'播放队列'`），点击调用 `onOpenQueue(player)`；未提供时不渲染。`full` 不渲染该按钮，相邻槽位组合仍可作为替代方案。 |
| 导航钩子 | 提供 `trackHref(track)` 时，封面与曲目信息使用语义 `<a href>` 包装（优先于 `onOpenTrack`）；仅提供 `onOpenTrack(track)` 时使用 `<button type="button">` 包装。两种模式均原生支持键盘激活与读屏，`aria-label` 包含当前曲目名；无当前条目时按钮禁用、链接移除 `href` 并设 `aria-disabled="true"`。宿主不需要查询生成的内部 class 或手动绑定点击事件。 |
| 轨道三层 | 进度与音量滑块（`.ae-transport .ae-range`）共用三层背景：已播放主色 `--ae-primary`（按 `--played`）→ 已缓冲分段 `--buffered` / `--ae-buffer-ink`（分段缓冲计算不变）→ 低对比连续底轨 `--ae-transport-base`（支持 `color-mix` 时为 `--ae-line` 24% 透明混合，否则回退 `--ae-border`，深浅色自动适配）。零缓冲、分段缓冲与 100% 缓冲下底轨连续不中断，三层保持可区分；`prefers-contrast: more` 将底轨加深至 48%，`forced-colors` 下已播放 / 已缓冲 / 底轨依次使用 `Highlight` / `ButtonText` / `GrayText`。 |
| 安全区与定位 | 组件自身不设置固定定位；宿主定位时处理安全区，例如底部导航上方使用 `padding-block-end: env(safe-area-inset-bottom)` 或 `bottom: calc(env(safe-area-inset-bottom) + <导航高度>)`，页面 `viewport` 启用 `viewport-fit=cover`。相邻槽位组合可由宿主在自身容器/相邻插槽放置语义按钮或链接并自行绑定。 |


### 视频播放器 VideoPlayer

`Aether.media.mountVideoPlayer(host, options?)` 在空容器中创建 `.ae-card.ae-video-player` 根节点（`role="group"`），内置原生 `<video>` 与自包含的磨砂玻璃控制栏 UI；只依赖 `aether.css`、`aether.js`、`media/video.css` 与 `media/video.js`，不依赖 `player.js`，零外部依赖且支持 `file://` 离线使用。

**选项**

| 选项 | 类型 / 默认 | 说明 |
| --- | --- | --- |
| `src` | 字符串 / 空 | 单个视频地址；与 `sources` 同时给出时优先 `sources`（非空时）。 |
| `sources` | 字符串 \| `{ src, type? }` 数组 | 多来源列表，按顺序生成 `<source>` 元素并写入 `type`，浏览器自动跳过不支持或加载失败的条目；过滤空白/无效条目。推荐同时提供开放编解码 WebM（`video/webm`，VP9/VP8 + Opus/Vorbis）与最高兼容性 MP4（`video/mp4`，H.264 Baseline/Constrained Baseline + AAC-LC、`yuv420p`、`faststart`），例如 `sources: [{ src: 'media/demo.webm', type: 'video/webm' }, { src: 'media/demo.mp4', type: 'video/mp4' }]`。所有源都失败时才进入错误态。 |
| `srcObject` | `MediaStream` 等媒体对象 / 空 | 直接赋给原生 `<video>.srcObject` 的实时流（如 `canvas.captureStream()`、WebRTC）；与 `sources` 同时给出时以 `srcObject` 为准并清空常规来源。`live: 'auto'` 下自动判定为直播，不调用 `video.load()`。 |
| `poster` | 字符串 / 空 | 视频海报（`<video poster>`），SVG/PNG/JPG 等。 |
| `title` | 字符串 / 空 | 顶部玻璃标题与根节点/视频无障碍名称；为空时隐藏标题胶囊。 |
| `tracks` | `{ src, kind?, srclang? \| lang?, label?, default? }[]` | 字幕/说明轨；`kind` 默认 `subtitles`，支持 `subtitles`、`captions`、`descriptions`、`chapters`、`metadata`；存在轨道时渲染字幕开关，默认显示 `default` 或首条轨道；原生轨道以 `mode="hidden"` 由浏览器解析 WebVTT，组件把 `activeCues` 渲染到控制栏上方的玻璃字幕层，避免与控件重叠。 |
| `autoplay` / `muted` / `loop` | 布尔 / `false` | 自动播放（失败时静默保持暂停，不弹错误遮罩）、初始静音与循环。`muted` 是 `initialMuted` 的别名。 |
| `initialVolume` / `initialMuted` | `0..1`（默认 `1`） / 布尔 | 初始音量与静音状态；音量自动限制到 0–1。 |
| `playbackRates` | 数字数组 / `[0.5, 0.75, 1, 1.25, 1.5, 2]` | 倍速菜单档位；过滤非正数、去重、升序并保证包含 `1`。 |
| `autoHide` | 毫秒数 / `1000`；`false` 或 `0` 关闭 | 播放时控件的自动隐藏延时。PC 鼠标端：鼠标移出组件后约 1 秒渐隐、在视频画面（操作栏外）静止约 1 秒渐隐、悬停/停留在控制栏上保持可见并在离开操作栏后重新计时；暂停、等待、菜单打开、错误或键盘焦点位于控制项时保持可见。触屏/粗指针设备不自动隐藏（由点按画面切换控制栏显隐）。 |
| `overflowMenu` | `true`（默认，自动）\| `'always'` \| `false` | 控制栏响应式折叠。默认通过 `ResizeObserver` 监测控制栏尺寸，空间不足时保留播放/暂停、进度、音量与全屏，把倍速、字幕、画中画、LIVE 与弹幕输入入口折叠进「更多」菜单按钮；`'always'` 强制折叠，`false` 关闭折叠；空间恢复自动还原。 |
| `danmakuInput` / `placeholder` / `onDanmaku` | 布尔 / `false`；字符串 / `'发一条弹幕…'`；函数 / 无 | 可选弹幕发送输入框（默认关闭）。启用后在控制栏渲染玻璃输入框 + 发送按钮，Enter 或点击发送按钮提交，空串忽略，发送后清空（桌面失焦、触屏不强制失焦），调用 `onDanmaku(text, api)` 并在根节点派发冒泡的 `aether:video:danmaku` 自定义事件（`detail: { text, player, video, root }`）；输入框聚焦时控制栏保持可见，折叠时入口移入「更多」菜单；不捆绑网络或弹幕协议。 |
| `surface` | `'card'`（默认）\| `'none'` | `'none'` 在根节点本地设置 `data-ae-container="off"` 并附加 `ae-video-player-surface-none`，关闭卡片背景/模糊/阴影；非法值回退 `'card'`。 |
| `startTime` | 秒数 / 无 | 首次 `loadedmetadata` 后定位到该时间（自动限制到时长范围）。 |
| `live` | `'auto'`（默认）\| `true` \| `false` | 直播 UI 模式。`'auto'` 依据 `duration` 非有限值 / `Infinity` 或 `srcObject` 判定；`true` 强制显示 Live UI（对普通点播文件按 `seekable` 模拟 DVR）；`false` 强制关闭 Live UI。运行期可用 `setLiveMode(mode)` 切换，`'on'`/`'off'`/`'live'` 等字符串别名也会归一化。 |
| `liveLabel` | 字符串 / `'LIVE'` | 直播徽标与总时长位置的直播标签；空白回退 `'LIVE'`。 |
| `liveEdgeTolerance` | 秒数 / `1` | 判定 `atLiveEdge` 的容差（`behindLive <= liveEdgeTolerance`）；非有限或负数回退 1 秒。 |
| `onReady` / `onPlay` / `onPause` / `onEnded` / `onTimeUpdate` / `onVolumeChange` / `onFullscreenChange` / `onLiveStateChange` / `onError` | 函数 / 无 | 事件回调；均接收当前冻结快照（`onTimeUpdate` 随原生 `timeupdate` 触发，`onVolumeChange` 含滑动与静音变化；`onLiveStateChange` 在直播开关、DVR 窗口、`atLiveEdge` 或落后秒数变化时触发）。 |

**控制器、快照与订阅**

- 引用：`controller.root`（根节点）、`controller.video`（原生 `<video>`，`tabIndex=0` 且带 `aria-label`）；只读属性 `title`、`sources`、`tracks`、`poster`、`playing`、`waiting`、`error`、`volume`、`muted`、`playbackRate`、`fullscreen`、`pictureInPicture`、`captions`、`liveMode`、`isLive`。
- 方法：`play()`（返回 `Promise<boolean>`，自动处理加载、错误重试与浏览器阻止自动播放）、`pause()`、`toggle()`、`seek(seconds)`、`seekBy(delta)`（Live UI 下自动限制在 DVR 窗口 `[seekableStart, seekableEnd]` 内，无 DVR 时返回 `null`）、`setVolume(value)`、`setMuted(boolean)`、`toggleMute()`、`setPlaybackRate(rate)`、`toggleCaptions()`（有轨道时切换字幕显示）、`setDanmakuInputEnabled(boolean)` / `isDanmakuInputEnabled()`（运行期开关弹幕输入框并返回当前状态）、`requestFullscreen()` / `exitFullscreen()` / `toggleFullscreen()`（对视频舞台进入全屏，返回 `Promise<boolean>`）、`requestPictureInPicture()`（浏览器不支持时返回 `Promise<false>`）、`setSource(string | { src?, sources?, srcObject?, poster?, title?, tracks?, startTime? })`（切换普通来源会清理 `srcObject`）、`setSourceObject(stream | null)`（挂载/清理 MediaStream 并清空常规来源）、`setLiveMode(mode)`（`'auto' | true | false` 运行期切换并返回归一化模式）、`jumpToLive()`（回到直播边缘并恢复播放，返回 `Promise<boolean>`；非直播返回 `false`）、`retry()`、`destroy()`（卸载时清理 `srcObject` 与监听）。
- `getSnapshot()` 返回一次性冻结对象：`{ title, src, sources, poster, tracks, playing, paused, ended, waiting, ready, currentTime, duration, buffered, volume, muted, playbackRate, playbackRates, captions, fullscreen, pictureInPicture, error, errorCode, isLive, liveEdge, seekableStart, seekableEnd, behindLive, atLiveEdge, video, root }`；`buffered` 为冻结的 `{ start, end }[]` 分段列表；`liveEdge` 为当前直播边缘（DVR 窗口取 `seekable` 末端，无窗口时为 0），`seekableStart` / `seekableEnd` 为原生 `seekable` 范围聚合（无则为 0），`behindLive` 为距直播边缘秒数，`atLiveEdge` 表示处于容差内或无法获知边缘。
- `subscribe(fn)` 回调接收 `(controller, snapshot)`，返回取消订阅函数；在播放/暂停/结束/等待/错误/音量/全屏/画中画/字幕/来源/倍速 API 变化时通知，不逐帧发送高频 `timeupdate` 通知（时间进度可由 `onTimeUpdate` 或 `getSnapshot()` 获取）。

**交互、状态与无障碍**

- 鼠标/触控：PC 鼠标端点击视频画面切换播放，双击视频画面切换全屏；触屏/粗指针设备（`pointerType === 'touch'` 或 `(hover: none), (pointer: coarse)`）单次点按视频非操作栏区域不切换播放/暂停，而是切换控制栏显隐（隐藏时点按显示、显示时点按隐藏），播放/暂停由中央大播放键与控制栏按钮负责；触屏双击全屏不生效且不干扰点按，操作栏内按钮/滑块/菜单点按不会触发显隐切换。中央大播放按钮在非播放状态显示，播放/等待/错误状态淡出；时间显示为 `mm:ss`（超过 1 小时含小时位），进度条支持点击任意位置即预览定位、拖动捕获指针、松手提交；音量滑块同步 `--played` 与 `aria-valuetext`，静音按钮以 `aria-pressed` 表达状态。
- 三层进度轨道：与 Transport 一致，已播放主色 `--ae-primary`（`--played`）→ 分段缓冲 `--buffered` / `--ae-buffer-ink` → 低对比连续底轨 `--ae-video-base`（支持 `color-mix` 时用 `--ae-line` 24% 透明混合，否则回退 `--ae-border`）；音量滑块共用同一套轨道变量。
- 倍速玻璃菜单：按钮显示当前倍速（如 `1.5×`），`aria-haspopup="menu"`、`aria-expanded`，菜单 `role="menu"` 与 `role="menuitemradio"`/`aria-checked`；打开时聚焦当前档位，支持 `ArrowUp` / `ArrowDown` / `Home` / `End` 移动、`Enter`/`Space` 选择、`Esc` 关闭并返回焦点、`Tab` 与点击外部关闭；菜单打开期间控件不会自动隐藏。
- 键盘快捷键（焦点在播放器内且非输入/选择控件时）：`Space` / `K` 播放或暂停，`ArrowLeft` / `ArrowRight` 前后 5 秒，`ArrowUp` / `ArrowDown` 调整音量 5%，`M` 静音切换，`F` 切换全屏，`Home` / `End` 跳到开头/结尾，`Esc` 关闭倍速菜单。Live UI 下 `ArrowLeft` / `ArrowRight` 在 DVR 窗口内移动并自动夹取到 `[seekableStart, seekableEnd]`，`Home` 跳到 DVR 窗口起点，`End` 回到直播边缘并恢复播放；无 DVR 窗口时左右与 `Home` 不移动，`End` 仅恢复播放。
- 直播 UI：默认由 `duration` 非有限值 / `Infinity` 或 `srcObject` MediaStream 判定直播，`live: true | false` 强制开关；直播时舞台左上角显示玻璃 LIVE 徽标按钮（`data-ae-slot="live"`，可覆盖 `liveLabel`，默认 `LIVE`；落后超过 `liveEdgeTolerance` 时显示「回到直播 · Ns」并设 `data-ae-live-state="behind"`，自动隐藏时随顶部层一起淡出）。点击徽标或 `jumpToLive()` 回到直播边缘并恢复播放。总时长位置显示直播标签，已播放时间正常；存在 `seekable` DVR 窗口时进度条启用 `min=seekableStart` / `max=seekableEnd`，可按直播窗口映射缓冲段并拖动回看；无 DVR 窗口时禁用进度条并降级为不可拖动的直播指示（`.is-live-no-dvr`）。直播中倍速按钮禁用，`title` / `aria-label` 说明「直播中不可调整播放速度」。`durationchange`、`loadedmetadata`、`emptied`、`progress`、`timeupdate`、`seeking`、`seeked`、`play`、`pause`、`waiting` 等事件会刷新直播状态，`destroy()` 清理监听与 `srcObject`。点播模式下所有既有时间、进度、倍速与键盘行为保持原样；不引入 HLS/DASH/DRM 或任何播放库。
- 自动隐藏：PC 鼠标端播放中约 `autoHide`（默认 1000ms）后在视频画面静止、鼠标移出组件（`pointerleave`）约 1 秒或操作栏外无操作时淡出控制栏与标题（`.is-idle`）；鼠标移动/点击/按键/焦点进入或菜单打开会立即唤出并重新计时；鼠标悬停或停留在操作栏上保持可见，离开操作栏回到画面后重新按 1 秒计时；暂停、结束、加载等待、错误或键盘焦点位于控制项时保持可见。触屏/粗指针设备不自动隐藏，由点按画面切换显隐；PC 自动隐藏与触屏点按共用同一 `.is-idle` 状态与 Aether motion tokens 非线性过渡动画（opacity/translate/visibility，`prefers-reduced-motion` 下 0ms）。
- 响应式折叠（「更多」菜单）：默认 `overflowMenu: true` 使用 `ResizeObserver` 观测控制栏与控件尺寸（覆盖容器 resize、页面缩放与字体缩放），当可用宽度不足时保留播放/暂停、进度条（窄容器自动隐藏音量滑块/百分比）、音量与全屏，把倍速、字幕、画中画、顶部 LIVE 徽标与弹幕输入入口按优先级折叠进「更多」菜单按钮；框内元素以 `max-width`/`opacity`/`translate`/`visibility` 非线性过渡收起，空间恢复后自动还原并保持状态同步。更多按钮为玻璃样式，`aria-haspopup="menu"` / `aria-expanded` / `aria-controls`，菜单使用 `.ae-menu` 玻璃浮层与非线性开合过渡，支持键盘方向键 / `Home` / `End`、`Esc` 与点击外部关闭并返回焦点；菜单内倍速选项（`menuitemradio` + `aria-checked`）、字幕开关、画中画、LIVE 跳转与弹幕输入与展开控件功能及状态同步；打开时控制栏保持可见，触屏点按画面切换控制栏、PC 自动隐藏与输入框聚焦保持可见等交互不受影响；`prefers-reduced-motion` 下折叠与菜单过渡为 0ms。
- 弹幕输入框：`danmakuInput` 默认 `false`，启用后在控制栏渲染 `.ae-video-player-danmaku`（`data-ae-slot="danmaku"`）玻璃输入框（`.ae-input` 复用 Aether 输入框样式、圆角跟随 `--ae-video-inner-radius`、L 形焦点高光）与发送按钮（`ae-btn ae-btn-primary ae-btn-sm`）；支持 Enter 与发送按钮提交、空白忽略、成功后清空输入框（非触屏失焦、触屏保持合理焦点），调用 `onDanmaku(text, controller)` 并在根节点派发冒泡的 `aether:video:danmaku` 事件；输入框聚焦时禁止自动隐藏，触屏点按输入框不触发控制栏显隐切换，控制栏 `is-idle` 时随控制栏一起淡出；窄容器折叠时输入框入口移入「更多」菜单，关闭开关后从控制栏移除节点；直播/点播均可用，不破坏现有播放控制；可通过 `setDanmakuInputEnabled(bool)` / `isDanmakuInputEnabled()` 运行期开关。
- 等待与错误：缓冲等待（`playing && readyState < HAVE_FUTURE_DATA`）显示 `.ae-spinner` 等待指示并设 `aria-busy="true"`；多来源模式下浏览器逐个尝试 `<source>`，单个来源不支持或加载失败只被静默跳过，不提前触发错误层，只有全部来源失败或最终 media error 才显示 `role="alert"` 错误层、原因文案（`data-ae-error-code`，如 4 为无法播放/格式不支持）与「重试」按钮（`retry()`/`play()`），同时触发 `onError` 并通过 `data-ae-state="error"` 标记；`retry()` 会重新尝试全部来源。
- 读屏与语义：根节点 `role="group"` 与含标题的 `aria-label`；播放/暂停、静音、字幕、全屏、画中画、倍速、音量、进度与 LIVE 徽标均提供 `aria-label`、`aria-pressed`、`aria-valuetext` 或菜单语义（LIVE 徽标落后时 `aria-label` 播报落后秒数与返回直播动作，进度条 `aria-valuetext` 播报已播放时间与落后状态）；隐藏状态文案置于 `role="status"` 礼貌播报；装饰图标与 LIVE 圆点 `aria-hidden="true"`；等待指示 `role="status"`，错误层 `role="alert"`，重试按钮可键盘聚焦。
- 视觉与降级：玻璃控制层无实线边框、无内阴影，字幕层使用深色半透明玻璃并位于控制栏上方，控制层使用 `--ae-fill-glass` / `--ae-filter-glass` 与柔彩染色，遵循根级与局部 `data-ae-theme`、`data-ae-palette`、`data-ae-radius`、`data-ae-surface`、`data-ae-transparency` 与 `data-ae-container`；LIVE 徽标为玻璃胶囊（圆角跟随 `--ae-video-inner-radius`，带圆点脉冲与落后状态色，`prefers-reduced-motion`、`prefers-contrast: more` 与 `forced-colors` 下圆点无脉冲、为静态指示）；按钮与范围滑块复用 Aether 左下角 L 形焦点高光、按压回弹与拇指按压缩放；原生视频画面通过键盘 Tab 聚焦时在舞台左下角绘制同样的 L 形焦点高光（视频元素自身不绘制整圈轮廓）；`prefers-reduced-motion` 下过渡时长归零；`data-ae-transparency="reduced"` / `prefers-reduced-transparency` / `prefers-contrast` 使用实色无模糊回退（含 LIVE 徽标）；`forced-colors` 使用系统 `Canvas` / `CanvasText` / `ButtonText` / `Highlight` / `GrayText` 与轮廓（LIVE 圆点、无 DVR 指示与进度轨道同步回退）；窄容器通过容器查询隐藏音量滑块与百分比、缩小控制按钮与 LIVE 徽标，空间不足时倍速、字幕、画中画、LIVE 与弹幕输入入口自动折叠进「更多」菜单（`ResizeObserver` + 宽度阈值，恢复后还原），避免横向溢出。
- 编解码与路径：原生视频格式支持取决于浏览器的编译选项与硬件解码能力，部分 Chromium/Linux 构建不含 H.264/AAC 或无法播放 H.264 Main 等较高级别配置。示例媒体同时提供 `media/aether-demo.webm`（VP9 + Opus）与 `media/aether-demo.mp4`（H.264 Constrained Baseline + AAC-LC，`yuv420p`、`+faststart`），通过 `sources` 的 `type` 让浏览器自动选择；单源 MP4 建议使用 Baseline profile、`yuv420p` 与 `+faststart`，单源 WebM 建议 VP8/VP9 + Opus/Vorbis。视频地址按页面 URL 解析：`showcase/examples/video-player.html` 使用 `media/...`，组件总览 `showcase/index.html`（`gallery.js`）使用 `examples/media/...`；`file://`、本地 HTTP 与子路径部署下这些相对路径一致，如需自定义绝对路径请确保协议一致（HTTP 页面避免混用 `file://`）。示例页在 `file:` 下自动使用内嵌 WebVTT 数据地址，HTTP(S) 下读取 `media/aether-demo.vtt`。
- 已知限制：原生视频格式支持取决于浏览器；字幕仅单轨开关与自绘字幕层，不内置多语言切换 UI；画中画按钮仅在 `document.pictureInPictureEnabled` 与 `requestPictureInPicture` 可用时显示；全屏 / 画中画请求可能因权限或宿主环境被拒绝（解析为 `false`，不抛错）；`file://` 下浏览器把本地文件视为独立源，`<track src="本地文件">` 会被拦截并产生控制台安全提示，离线字幕请改用 `data:` 或 Blob URL；不内置 HLS/DASH 或 DRM，也不捆绑任何播放库，Live UI 仅基于原生 `<video>` 的 `duration` / `seekable` 与 `srcObject`（原生 HLS、MediaStream/WebRTC/captureStream 等），`live: true` 在普通点播文件上仅模拟直播界面并把 `seekable` 窗口当作 DVR；无 `seekable` 的直播源没有 DVR 回看；错误态下重试仍依赖来源恢复可用。

### 组件表

| 通用名称 / 需求别名 | 文件 / API | 最小用法与组合 |
| --- | --- | --- |
| 播放器 MediaPlayer | `media/player.js` → `Aether.media.createPlayer(audio, options?)`；控制条 `transport.css` + `mountTransport` | `const p = Aether.media.createPlayer(document.querySelector('audio'), { initialVolume: 0.7, onVolumeChange: savePrefs }); const stop = Aether.media.mountTransport(root, p);`。实例提供 `setTracks`、`appendTracks`、`updateTracks`、`updateTrack`、`addFiles`、`play`、`pause`、`toggle`、`seek`、`next`、`previous`、`setRepeat`、`setShuffle`、`setVolume`、`setMuted`、`remove`、`subscribe`、`getSnapshot`、`destroy`，只读属性 `audio`、`tracks`、`current`、`error`、`repeat`、`shuffle`、`volume`、`muted`、`playing`、`waiting`。`mountTransport(root, p, { variant: 'mini' })`（或 `{ compact: true }`）挂载迷你播放条，`variant: 'dock'` 挂载停靠长条，`{ variant: 'dock', surface: 'none' }` 嵌入宿主 `.ae-bottombar` 并只保留外层容器表面；定位与安全区由宿主负责。 |
| 视频播放器 VideoPlayer | `media/video.css`、`media/video.js` → `Aether.media.mountVideoPlayer(host, options?)` | `const v = Aether.media.mountVideoPlayer(document.getElementById('player'), { sources: [{ src: 'media/demo.webm', type: 'video/webm' }, { src: 'media/demo.mp4', type: 'video/mp4' }], poster: 'media/poster.svg', title: '演示视频', tracks: [{ src: 'media/demo.vtt', srclang: 'zh', label: '中文', default: true }], live: 'auto', autoHide: 1000, overflowMenu: true, danmakuInput: true, placeholder: '发一条弹幕…', onDanmaku: (text, api) => console.log(text), onPlay: s => console.log(s.playing) });`。控制器提供 `play/pause/toggle/seek/seekBy/setVolume/setMuted/toggleMute/setPlaybackRate/setDanmakuInputEnabled/isDanmakuInputEnabled/requestFullscreen/exitFullscreen/toggleFullscreen/requestPictureInPicture/setSource/setSourceObject/setLiveMode/jumpToLive/getSnapshot/subscribe/destroy` 与 `root`/`video`；根节点 `.ae-card.ae-video-player`，`surface: 'none'` 可局部关闭卡片表面。多来源按顺序尝试，全部失败才显示错误；Live UI 支持 `srcObject` MediaStream 与 DVR 窗口且不捆绑播放库；`file://` 离线字幕请使用 `data:`/Blob URL，完整示例见 `showcase/examples/video-player.html`。 |
| 正在播放页 DetailView / NowPlayingView | 组合：`.ae-detail-header`（可选）+ `mountTransport` + `mountTimedText` / `mountList` | 无独立组件类；把同一播放器 `p` 传给控制条、列表与时间同步文本，组合为正在播放视图，切换显示时保留挂载。 |
| 时间同步文本 ContentPanel / 歌词面板 | `.ae-content-panel` + `data-ae-align="left\|center\|right"`；`media/timed-text.css`、`timed-text.js` → `Aether.media.mountTimedText(root, p, options)` | 宿主放 `<div id="words"></div>`，调用 `mountTimedText(document.getElementById('words'), p, { heading: '歌词', textKey: 'lyrics', align: 'center', emptyText: '歌词加载中…' })`；`align` 支持 `left` / `center` / `right`，默认 `left`，输出 `data-ae-align`。缺少或空字符串显示空状态，纯文本无时间戳进入纯文本模式。同步文本应放在传给 `setTracks` 的 track 对象中，之后用 `p.updateTrack(id, { timedText: '...' })`（或自定义 `textKey` 字段）热更新，不重启播放，面板会自动重新渲染；示例见 `showcase/examples/timed-text.html`。外层可套 `.ae-content-panel`、`.ae-card` 或 `.ae-drawer-body`；通用组件不绑定音乐内容。 |
| 媒体列表 / 播放列表 List | `media/list.css`、`list.js` → `Aether.media.mountList(root, p, options)` | 默认列表视图提供搜索、分组、文件选择与当前项；`mountList(root, p, { variant: 'queue', heading: '播放队列' })` 为播放队列模式，支持移除与稳定顺序。静态列表也可直接用 `.ae-list`。 |
| 路径列表编辑器 PathListEditor / CollectionEditor | `.ae-path-editor`（`.ae-path-editor-header`、`.ae-path-editor-label`、`.ae-path-editor-count`、`.ae-path-editor-adder`、`.ae-path-editor-input`、`.ae-path-editor-add`、`.ae-path-editor-error`、`.ae-path-editor-list`、`.ae-path-editor-row`、`.ae-path-editor-index`、`.ae-path-editor-value`、`.ae-path-editor-actions`、`.ae-path-editor-edit`、`.ae-path-editor-remove`、`.ae-path-editor-edit-input`、`.ae-path-editor-save`、`.ae-path-editor-cancel`、`.ae-path-editor-empty`、`.ae-path-editor-error-visible`、`.ae-path-editor-row-editing`、`.ae-path-editor-row-new`、`.ae-path-editor-row-leaving`）与 `Aether.pathListEditor(host, options)`（`Aether.collectionEditor` 为同一函数的别名） | 宿主放空容器：`<div id="paths" class="ae-tint-mist"></div>`；`const editor = Aether.pathListEditor(document.getElementById('paths'), { label: '扫描路径', items: ['/data/library', '/mnt/archive'], onChange: items => console.log(items) })`。支持输入添加（Enter 或添加按钮）、行内编辑（Enter 保存、Escape 取消）、逐行移除、禁用、空状态与读屏状态播报；实例提供 `update`、`add`、`remove`、`getItems`、`setItems`、`setDisabled`、`destroy`。`CollectionEditor` 为文档别名。 |

## 需求别名对照表

| 需求中的描述 | 对应实现 |
| --- | --- |
| 播放器 | `Aether.media.createPlayer` + `mountTransport`（`media/player.js`、`media/transport.*`） |
| 视频播放器 / VideoPlayer（视频、播放、字幕、直播 live、全屏、音量、进度条） | `Aether.media.mountVideoPlayer`（`media/video.css`、`media/video.js`） |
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
| 自定义滚动容器 / 滚动区 | `.ae-scroll`（可选工具类）或 `.ae-data-scroll`；滚动条随主题、色卡与圆角自适应 |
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
| 动态创建 / 删除动效 | `.ae-enter-*` / `.ae-exit-*` 工具类或 `Aether.motion.enter / exit / remove` |
| 页面切换编排 / 页面过渡 / PageTransition | `Aether.transition.mount(container, options)`（`aether.js`，路由无关的 opt-in 编排：`go` / `cancel` / `destroy` / `whenIdle`） |
| 跨页面/路由保留组件 / KeepAlive | 组件根节点 `data-ae-keep-alive="key"` + `Aether.transition` 的 `keepAlive` 选项（`ctx.keepAlive` / `releaseKeepAlive`） |
| 需要重启标签 | `.ae-badge.ae-warning` / `.ae-badge.ae-danger`（StatusBadge 状态组合） |

## Canonical examples 索引

以下示例展示数据驱动的标准组合，帮助宿主直接复用组件类与设计系统，减少自定义样式覆盖。示例只保留在源码仓库 `showcase/examples/`，不随发行包分发；页面均为响应式，可在桌面与窄屏视口查看。

| 场景 | GitHub Pages | 源码 |
| --- | --- | --- |
| 标准示例索引：全部场景组合入口 | <https://askaeth.github.io/AetherUI/showcase/examples/index.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/index.html> |
| 数据表：发布记录、状态徽标与本地筛选 | <https://askaeth.github.io/AetherUI/showcase/examples/table.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/table.html> |
| 服务监控：指标网格、图表与数据表 | <https://askaeth.github.io/AetherUI/showcase/examples/monitoring.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/monitoring.html> |
| 响应式应用外壳：顶栏、侧栏与内容区自适应 | <https://askaeth.github.io/AetherUI/showcase/examples/app-shell.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/app-shell.html> |
| 应用外壳：响应式工作台与表格 | <https://askaeth.github.io/AetherUI/showcase/examples/dashboard.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/dashboard.html> |
| 设置表单：字段、开关、选择与保存操作 | <https://askaeth.github.io/AetherUI/showcase/examples/settings.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/settings.html> |
| 媒体播放器组合：听音室、队列与时间同步文本 | <https://askaeth.github.io/AetherUI/showcase/examples/music-streaming/index.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/music-streaming/index.html> |
| 异步歌词：空状态、纯文本与 `updateTrack` 热更新 | <https://askaeth.github.io/AetherUI/showcase/examples/timed-text.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/timed-text.html> |
| 内嵌底栏 dock：`surface: 'none'` 与 `.ae-bottombar` 单层表面 | <https://askaeth.github.io/AetherUI/showcase/examples/dock-bar.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/dock-bar.html> |
| 视频播放器：自包含控件、字幕、直播 UI、事件状态与主题/色卡/圆角/容器切换 | <https://askaeth.github.io/AetherUI/showcase/examples/video-player.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/video-player.html> |
| 排列方向：竖向 Tabs、选择控件组与操作组横向 / 竖向切换 | <https://askaeth.github.io/AetherUI/showcase/examples/orientation.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/orientation.html> |
| 落地页：导航、内容面板与操作 | <https://askaeth.github.io/AetherUI/showcase/examples/landing.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/landing.html> |
| 页面切换编排：常驻外壳、旧退出→render→新进入、快速连点取消、错误清理、后退/前进与重载 | <https://askaeth.github.io/AetherUI/showcase/examples/page-transition.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/page-transition.html> |
| 跨页面保留组件：`data-ae-keep-alive` 保留 DOM 实例与计时/输入状态，恢复后跟随容器宽度响应式布局 | <https://askaeth.github.io/AetherUI/showcase/examples/keep-alive.html> | <https://github.com/AskaEth/AetherUI/blob/master/showcase/examples/keep-alive.html> |
