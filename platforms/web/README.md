# Aether UI Web · 源码与发行包使用说明

`@askaeth/aether-ui` 是 Aether UI Web 平台的发行包，版本 `0.2.0` 对应 `web/v0.2.0` 与设计语言 `v0.1.0`。发行包只包含组件运行时、使用说明、更新日志与许可证：Web 运行时文件与通用媒体组件、本说明（`README.md`）、组件目录（`COMPONENTS.md`）、更新日志（[`CHANGELOG.md`](CHANGELOG.md)）、`LICENSE` 与 `NOTICE`。每次发版都会更新 `CHANGELOG.md` 并随 npm 包与静态发行包一同分发。本版 npm 包共 20 项，静态发行包共 19 个文件，两者共用 14 个 CSS/JS 运行时文件。所有 CSS/JS 文件顶部均带有统一的保留式 SPDX 版权头（`Aether UI · Web 0.2.0` / `Copyright 2026 AskaEth` / `SPDX-License-Identifier: Apache-2.0`），`NOTICE` 随 npm 包与静态发行包一同分发。可直接用于静态站点，不需要 Node.js 运行时、服务器、框架或构建步骤，无第三方依赖。

npm 与静态 H5 发行包是同一 Web 平台的两种分发通道，共用同一份 `platforms/web/dist/` 运行时文件，版本同步，不单独引入新的平台版本。静态发行包采用扁平布局，归档根目录直接是 `aether.css`、`aether-navigation.css`、`aether-tokens.css`、`aether-palettes.css`、`aether.js`、`media/`、`README.md`、`COMPONENTS.md`、`CHANGELOG.md`、`LICENSE` 与 `NOTICE`；npm 包中同样的运行时文件位于 `dist/` 下，说明、更新日志与许可文件位于包根目录。展示页、组件画廊、产品示例与快速上手页只保留在源码仓库的 `showcase/` 中，不随 npm 包或静态发行包分发。

## 当前源码预览

[桌面操作与表单扩展](COMPONENTS.md#desktop-controls) 增加树形视图、分栏、菜单栏、工具栏、右键菜单、命令面板、快捷键录入、状态栏、面包屑、折叠面板、颜色选择和文件拖放。离线打开 `showcase/index.html#components/desktop` 可查看桌面控件，其他条目可按名称搜索。这些新增内容尚未发布到 0.2.0 包中。

## Web 0.2.0 新增内容

本版新增 Tooltip、Popover、ComboBox、MultiSelect、InputNumber、DatePicker、TimePicker、Pagination，并为 Sidebar 提供标准导航项和窄屏折叠。接口与可复制示例见 [组件目录](COMPONENTS.md#web-controls)。动态插入组件后调用 `Aether.enhance(container)`。

在源码仓库中打开 `showcase/index.html` 即可离线浏览。侧栏按分类切换，每次只创建当前分类的演示。按 `/` 跨分类搜索，结果每页最多 6 项。分类、关键词和页码可通过地址栏分享。离开分类后会释放对应的演示，当前标签页保留全局圆角、容器表面和折叠按钮的显示偏好。点击分类标题旁的按钮可收起侧栏，保留可点击的分类图标。在「显示设置」中关闭「显示侧栏折叠按钮」即可固定展开。

切换分类时，旧卡片淡出后再挂载新卡片。顶部导航、侧栏与工具条保持原位。搜索输入即时更新。需要跨文档过渡时，在参与跳转的页面引入 `aether-navigation.css`。

## 包内文件

| 静态发行包根目录 | npm 包内 | 内容 |
| --- | --- | --- |
| `aether.css` | `dist/aether.css` | 完整组件样式，已内置设计变量 |
| `aether-tokens.css` | `dist/aether-tokens.css` | 仅设计变量表，需要单独引用变量时使用 |
| `aether-palettes.css` | `dist/aether-palettes.css` | 五套柔彩色卡；在 `aether.css` 之后加载 |
| `aether-navigation.css` | `dist/aether-navigation.css` | 可选的同源跨文档过渡，在 `aether.css` 之后加载 |
| `aether.js` | `dist/aether.js` | 交互增强经典脚本，使用 `defer` 加载，暴露 `window.Aether` 与 `Aether.ready` |
| `media/player.js` | `dist/media/player.js` | 通用媒体播放核心，注册 `Aether.media.createPlayer` |
| `media/transport.css`、`media/transport.js` | `dist/media/transport.css`、`dist/media/transport.js` | 播放控制条与迷你播放条，注册 `Aether.media.mountTransport` |
| `media/list.css`、`media/list.js` | `dist/media/list.css`、`dist/media/list.js` | 通用媒体列表与播放队列，注册 `Aether.media.mountList` |
| `media/timed-text.css`、`media/timed-text.js` | `dist/media/timed-text.css`、`dist/media/timed-text.js` | 时间同步文本面板，注册 `Aether.media.mountTimedText` |
| `media/video.css`、`media/video.js` | `dist/media/video.css`、`dist/media/video.js` | 通用视频播放器（自包含玻璃控制栏、进度/音量三层轨道、倍速菜单、字幕、直播 UI、全屏与画中画），注册 `Aether.media.mountVideoPlayer` |
| `README.md`（npm 包根目录） | `README.md`（npm 包根目录） | 本使用说明 |
| `COMPONENTS.md`（npm 包根目录） | `COMPONENTS.md`（npm 包根目录） | 组件目录、需求别名、CSS 类与 `Aether.*` / `Aether.media` API |
| `CHANGELOG.md`（npm 包根目录） | `CHANGELOG.md`（npm 包根目录） | 更新日志：按版本记录 Web 平台新增、变更、修复与说明，最新版本在前 |
| `LICENSE`（npm 包根目录） | `LICENSE`（npm 包根目录） | Apache License 2.0 |
| `NOTICE`（npm 包根目录） | `NOTICE`（npm 包根目录） | 版权与许可声明：Aether UI · Copyright 2026 AskaEth · Apache-2.0 |

## 安装与用法一：npm 包

从 [Web 0.2.0 Release](https://github.com/AskaEth/AetherUI/releases/tag/web/v0.2.0) 下载 npm 压缩包至项目根目录，然后在该目录执行以下命令。

```sh
npm install ./askaeth-aether-ui-0.2.0.tgz
```

包内没有 `dependencies`、构建脚本或运行时依赖。打包器项目可直接导入：

```js
import '@askaeth/aether-ui/aether.css';
import '@askaeth/aether-ui/aether-palettes.css'; // 可选：五套色卡
import '@askaeth/aether-ui/aether.js';
```

- 还需要五套色卡时，在 `aether.css` 之后再导入 `aether-palettes.css`。
- 只需要设计变量时，可以改用 `@askaeth/aether-ui/aether-tokens.css`。
- `aether.js` 是经典脚本，导入后注册 `window.Aether`（例如 `Aether.toast(...)`）；`package.json` 已把组件 CSS 与脚本标记为 `sideEffects`，避免打包器错误摇树。
- 通用媒体组件通过 `@askaeth/aether-ui/media/player.js`、`@askaeth/aether-ui/media/transport.css`、`@askaeth/aether-ui/media/video.js` 等子路径导入；`exports` 提供 `./media/*`。先加载 `aether.css`、`aether.js`，再加载 `player.js`，随后按需加载 `transport` / `list` / `timed-text` 各自的 `.css` 与脚本；`video.css` 与 `video.js` 自包含，不需要 `player.js`，只依赖 `aether.css` 与 `aether.js`。
- 完整组件清单与 API 见 [COMPONENTS.md](COMPONENTS.md)。

## 用法二：复制到静态站点

从 npm 包 `node_modules/@askaeth/aether-ui/dist/` 或静态发行包根目录复制所需文件到页面同一目录，然后按加载顺序引用。静态发行包本身已是扁平布局，直接复制归档根目录的 `aether.css`、`aether.js` 与 `media/` 即可；不要为静态站点补加 `dist/` 前缀：

```text
页面目录/
  index.html
  aether.css  aether-tokens.css  aether-palettes.css  aether.js
  media/
    player.js  transport.css  transport.js  list.css  list.js  timed-text.css  timed-text.js  video.css  video.js
```

```html
<link rel="stylesheet" href="./aether.css">
<script src="./aether.js" defer></script>
```

需要色卡时在 `aether.css` 之后再加一行 `<link rel="stylesheet" href="./aether-palettes.css">`。使用通用媒体组件时，把运行时包中的 `media/` 目录（静态发行包根目录的 `media/` 或 npm 包 `dist/media/`）一并复制到页面目录的 `media/`，再按以下顺序加载：

```html
<link rel="stylesheet" href="./media/transport.css">
<script src="./media/player.js" defer></script>
<script src="./media/transport.js" defer></script>
<!-- 视频播放器可独立引入，不需要 player.js -->
<link rel="stylesheet" href="./media/video.css">
<script src="./media/video.js" defer></script>
```

完整顺序为：`aether.css`（可选 `aether-tokens.css` / `aether-palettes.css`）→ `aether.js` → `media/player.js` → 各媒体组件同名 `.css` 与 `defer` 脚本（`transport`、`list`、`timed-text`、`video`），最后挂载 `Aether.media` 视图；其中 `video.css` / `video.js` 只依赖 `aether.css` 与 `aether.js`，可与其余媒体组件并存。页面继续支持 `file://` 离线直接打开，不需要 CDN、`fetch`、模块加载或本地服务器；音乐流媒体只是媒体组件的一个组合示例，通用组件不绑定具体内容类型。

## 脚本启动顺序与 `Aether.ready`

经典脚本按顺序声明并使用 `defer`：`aether.js` 在最前，`media/player.js` 随后，再按需加载 `transport` / `list` / `timed-text` / `video`。经典 `defer` 脚本按文档顺序执行并在 `DOMContentLoaded` 前完成，但宿主的原生 `<script type="module">` 入口与 `defer` 脚本的调度不保证彼此先后，因此 module 入口不应假设 `window.Aether` 已存在。`aether.js` 提供 `Aether.ready` Promise：它在核心脚本与所有经典 `defer` 媒体脚本执行完毕（`DOMContentLoaded`）后 resolve；若加载时文档已就绪，则以微任务立即 resolve。`Aether` 命名空间本身仍要等 `aether.js` 执行后才存在。

经典脚本组合可直接在 `DOMContentLoaded` 回调中挂载：

```html
<script src="./aether.js" defer></script>
<script src="./media/player.js" defer></script>
<script src="./media/transport.js" defer></script>
<script>
  document.addEventListener('DOMContentLoaded', async () => {
    await Aether.ready;
    const player = Aether.media.createPlayer(document.querySelector('audio'));
    Aether.media.mountTransport(document.getElementById('player'), player);
  });
</script>
```

原生 module 入口先等待文档就绪（或轮询 `window.Aether` 直到出现），再 `await Aether.ready` 后调用 `Aether.media.*`：

```html
<script type="module">
  if (document.readyState === 'loading') {
    await new Promise(resolve => document.addEventListener('DOMContentLoaded', resolve, { once: true }));
  }
  await window.Aether.ready;
  const player = Aether.media.createPlayer(document.querySelector('audio'));
  Aether.media.mountTransport(document.getElementById('player'), player);
</script>
```

## 全局属性

在 `<html>` 上设置以下 `data-ae-*` 属性；单个组件也可以用同名属性局部覆盖（如 `data-ae-radius="none"`、`data-ae-surface="solid"`）。

| 属性 | 取值 |
| --- | --- |
| `data-ae-theme` | `light`（默认）、`dark` |
| `data-ae-palette` | `default`、`ice`、`blush`、`twilight`、`midnight`；与主题独立，需加载 `aether-palettes.css` |
| `data-ae-radius` | `default`（默认）、`subtle`、`none`；局部设置优先，移除局部属性后跟随全局 |
| `data-ae-density` | `compact`、`comfortable`（默认）、`spacious` |
| `data-ae-transparency` | `mica`（默认云母）、`frosted`（半透明磨砂）、`ultra`（超高透明磨砂）；`reduced` 为独立无障碍实色回退，优先于视觉档位与局部覆盖 |
| `data-ae-surface` | `solid`、`mica`、`frosted`（默认磨砂玻璃）、`ultra`（高透玻璃）；局部可覆盖，嵌套表面自动柔色区分 |
| `data-ae-container` | `off`（默认）、`on`；仅作用于容器型组件自身，局部设置优先且不从普通祖先继承；脚本生成的 Transport 卡片可用 `surface: 'none'` 或局部 `off` 关闭自身表面 |

- **表面**：`data-ae-surface` 决定控件和卡片的填充材质与背景模糊，嵌套最多三层并逐层提高背景不透明度。
- **容器表面**：`data-ae-container` 默认 `off`，关闭 `.ae-card`、`.ae-content-panel`、`.ae-topbar`、`.ae-bottombar`、`.ae-sidebar`、`.ae-stat`、`.ae-list`、`.ae-path-editor`、`.ae-empty-state`、`.ae-detail-header`、`.ae-summary`、`.ae-table` 与 `.ae-tabs [role="tablist"]` 的背景、渐变、背景模糊与阴影（表格表头与行填充变透明，空间版 `.ae-spatial-panel.ae-card` 的背景伪元素同步透明）。`<html data-ae-container="on">` 全局启用；单元素可设 `on`/`off` 局部覆盖，且只作用于该元素自身、不向普通子元素继承。按钮、输入、选择、开关、滑块、徽标、提示条等控件与菜单、对话框、Toast 浮层保持表面。容器开关只决定是否绘制容器外壳，不改变 `data-ae-surface`、`data-ae-transparency`、`data-ae-radius` 与色卡的取值和回退；由脚本生成的图表、代码卡片与媒体卡片按根级开关决定，其中 Transport 卡片可通过 `mountTransport(..., { surface: 'none' })` 或局部 `data-ae-container="off"` 在根级开启时单独关闭自身容器表面。
  ```html
  <!-- 默认关闭：容器不绘制表面 -->
  <article class="ae-card">…</article>
  <!-- 局部开启结构卡片；内部列表等容器保持默认 off -->
  <article class="ae-card" data-ae-container="on"><ul class="ae-list">…</ul></article>
  <!-- 全局开启；单个容器可用 off 再关闭 -->
  <html data-ae-container="on"><section class="ae-card" data-ae-container="off">…</section></html>
  ```
- **透明度**：`data-ae-transparency` 独立于表面档位；`reduced`、系统减少透明度或高对比偏好、强制颜色以及浏览器不支持背景模糊时，使用实色无模糊回退。
- **色卡**：通过 `data-ae-palette` 切换五套柔彩色卡，与明暗主题独立；图表配色也随色卡和主题更新。
- **圆角**：全局设置 `data-ae-radius`，单个控件、菜单、通知、列表、抽屉、表单与弹层可局部显式指定并自动跟随。
- **染色**：`.ae-tint-mist`、`.ae-tint-iris`、`.ae-tint-peach`、`.ae-tint-mint`。
- **焦点指示**：键盘焦点在交互控件上统一使用左下角 L 形半边长高光——沿左边缘下半 50% 与底边缘左半 50% 的约 2px 线段在左下圆角处衔接，并向两条边的中点渐隐；无虚线、无整圈焦点环、无四边阴影。非填充控件保持 `primary` 主色高光，非法输入改用 `danger` 色；填充 `primary`/`danger` 的主色按钮与选中/开启的开关、复选框、单选等填充控件通过 `--ae-focus-on-primary` / `--ae-focus-on-danger` 按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光（约 55%），深浅主题与五套色卡一致。非交互容器不绘制焦点框，链接卡片保留该 L 形高光；范围滑块（`.ae-range`，含 Transport 进度条与音量滑块）仅在键盘 `:focus-visible` 时于滑块拇指上绘制同样的 L 形高光（拇指为 `primary` 填充，按填充明暗自适应），不绘制围绕整条轨道的虚线框；高对比与强制颜色模式改用可见的系统实线轮廓与系统色。
- **动态创建 / 删除动效（opt-in）**：`.ae-enter-fade` / `.ae-enter-rise` / `.ae-enter-scale` 与 `.ae-exit-fade` / `.ae-exit-rise` / `.ae-exit-scale` 工具类，以及 `Aether.motion.enter(el, variant?, options?)` / `exit(el, variant?, options?)` / `remove(el, variant?, options?)`，用于宿主显式增删节点（如动态列表项）。进入约 220ms 先快后慢，退出约 140ms 先慢后快；`variant` 支持 `fade` / `rise` / `scale` / `collapse`，`options` 支持 `duration`、`easing`、`delay`、`distance`、`scale`。仅动画被加类或被传入元素自身，不使用后代选择器、不自动接入任何现有组件，也不改写 Dialog、Toast、Drawer、Tabs、PathListEditor、Chart、Skeleton、Spinner 的内置动画与子元素表现。CSS 进入使用 `backwards` 不长期覆盖宿主 hover / active，退出使用 `forwards` 保留终态；`exit` 保留终态供宿主移除，`remove` 退出后移除节点，重复调用会取消并接续当前状态，已断开/隐藏元素立即完成，`prefers-reduced-motion: reduce` 下立即完成且不产生动画。时序变量见 `--ae-motion-enter-duration`、`--ae-motion-exit-duration`、`--ae-motion-enter-ease`、`--ae-motion-exit-ease`、`--ae-motion-rise`、`--ae-motion-scale`。
- **滚动条与滚动容器**：页面根滚动条、`.ae-sidebar`、`.ae-dialog`、`.ae-drawer-body`、`.ae-menu`、`.ae-tabs [role="tablist"]`、`.ae-data-scroll`（含图表与代码卡片的横向滚动区）、`.ae-media-list-list`、`.ae-timed-text-view` 与 `.ae-textarea` 统一使用 Aether 滚动条：透明轨道配圆角胶囊半透明柔色 thumb（基于 `--ae-primary` 与当前明暗主题/色卡混色），无实线描边与内阴影；thumb 悬停与激活时加深并略微加宽。滚动条默认隐藏且始终保留滚动槽位（不产生布局跳动）：`aether.js` 在捕获阶段监听页面根与任意滚动容器的 `scroll`，切换 `data-ae-scrollbar`（`visible` / `idle`）；触发滚动时用 0.3s 过渡渐显 thumb，滚动停止后暂留 1s 再用 0.3s 渐隐（时长由 `--ae-scrollbar-fade`、`--ae-scrollbar-hold` 控制）。WebKit/Chromium 伪元素自身的 `transition` / `@keyframes` 不会驱动滚动条重绘，因此由宿主元素过渡已注册的 `@property --ae-scrollbar-visibility` 变量，并在 thumb 的 `color-mix` 中按该变量调制透明度。颜色由 `--ae-scrollbar-thumb` / `--ae-scrollbar-thumb-hover` / `--ae-scrollbar-thumb-active` 与对应 `--ae-scrollbar-thumb-*` 透明度变量控制，尺寸、圆角、轨道与 thumb 内缩由 `--ae-scrollbar-size`、`--ae-scrollbar-radius`、`--ae-scrollbar-track`、`--ae-scrollbar-thumb-inset` 控制。大圆角容器会把贴在边缘的滚动条 thumb 顶部/底部裁切，因此 `::-webkit-scrollbar-track` 使用 `margin: var(--ae-scrollbar-track-inset)` 让轨道两端安全内缩：`.ae-card` / `.ae-content-panel` / `.ae-dialog` / `.ae-sidebar` 等面板容器使用 `--ae-scrollbar-panel-inset`（大圆角 14px、`subtle` 4px、`none` 0），`.ae-menu` / `.ae-tabs [role="tablist"]` / `.ae-textarea` 使用 `--ae-scrollbar-control-inset`（4px），局部 `data-ae-radius` 同样生效，确保 thumb 在顶部/底部极端位置完整显示。`data-ae-radius` 切换时 thumb 圆角跟随（`subtle` 收至 3px，`none` 为 0），色卡与明暗主题切换后自动更新。WebKit/Chromium 使用 `::-webkit-scrollbar`、`::-webkit-scrollbar-track`、`::-webkit-scrollbar-thumb` 与 `::-webkit-scrollbar-corner` 伪元素；Firefox 在 `@supports not selector(::-webkit-scrollbar)` 中改用 `scrollbar-width: thin` 与 `scrollbar-color`，默认 `transparent transparent`，滚动时切换为 `var(--ae-scrollbar-thumb)` / `var(--ae-scrollbar-track)`，1s 后恢复隐藏；标准滚动条不支持渐显渐隐动画，Firefox 中显隐为即时切换（无悬停色与圆角胶囊）。`data-ae-transparency="reduced"` 与 `prefers-reduced-transparency: reduce` 提高 thumb 不透明度，`prefers-contrast: more` 进一步提升对比；`forced-colors` 使用系统 `ButtonText` / `Highlight` / `Canvas` 颜色与系统滚动条并始终可见，不参与自动隐藏；`prefers-reduced-motion: reduce` 将 `--ae-scrollbar-fade` 置为 0ms，显隐即时完成。自定义滚动容器可加 `.ae-scroll`（可选工具类）获得 `overflow: auto`、`overscroll-behavior: contain` 与 `scrollbar-gutter: stable`，在内容增减时预留滚动条槽位、避免布局跳动，并可在自定义圆角容器上覆盖 `--ae-scrollbar-track-inset`；滚动区仍应按需提供 `tabindex="0"`、`role="region"` 与可读 `aria-label`，保持键盘可达。

`aether.js` 使用 `defer` 经典脚本即可在离线 `file://` 页面工作；标签页、对话框与抽屉、下拉增强、图表 `Aether.chart`、代码卡片 `Aether.codeCard`、确认框 `Aether.confirm` 与轻提示 `Aether.toast` 均在页面加载时初始化；动态显隐 `Aether.motion` 与页面/视图切换编排 `Aether.transition` 在脚本加载后即可显式调用，不会自动接入现有组件。`Aether.media` 由媒体组件经典脚本按加载顺序注册：`media/player.js` 提供 `createPlayer`，`transport.js`、`list.js`、`timed-text.js` 分别追加 `mountTransport`、`mountList`、`mountTimedText`，`video.js` 追加自包含的 `mountVideoPlayer`（不依赖 `player.js`）。色彩、表面、圆角、抽屉与媒体组件都兼容减少动效、高对比与强制颜色回退。

## 跨 URL 跳转和分组入场

在起点页和目标页的 `<head>` 中按顺序加载两份样式。保留普通链接。在希望分批显示内容的容器上加 `ae-enter-stagger`，把常驻导航放在容器外。

```html
<link rel="stylesheet" href="./aether.css">
<link rel="stylesheet" href="./aether-navigation.css">
```

```html
<nav><a href="./reports.html">查看报表</a></nav>
<main class="ae-enter-stagger">
  <section class="ae-card">本周概览</section>
  <section class="ae-card">最近活动</section>
</main>
```

使用 npm 包时，在基础样式之后导入 `@askaeth/aether-ui/aether-navigation.css`。只需要新组件入场时，加载 `aether.css` 即可。

- 支持[跨文档视图过渡](https://developer.chrome.com/docs/web-platform/view-transitions/cross-document)的浏览器在两个同源页面均启用时，可在站内跳转和前进、后退时淡出旧页快照。浏览器负责导航与历史记录，AUI 不会拦截链接或跨文档传递组件状态。
- 直接打开、跨源跳转、离线文件或浏览器跳过过渡时，新加载的内容仍可独立入场。系统开启减少动态效果后，两种动画都会跳过。
- 同一文档内替换视图时，使用下面的 `Aether.transition`。普通标签面板由 `.ae-tabs` 自动处理。

## 页面/视图切换编排 `Aether.transition`（opt-in）

**定位**：`Aether.transition` 是路由无关的页面/视图切换编排原语：它对传入的内容容器执行「旧视图播放退出过渡并等待完成 → 调用 `render(context)` 挂载新视图 → 对新视图播放进入过渡」，并负责快速切换的 latest-wins 取消、`AbortSignal`、错误清理、焦点与滚动处理。**路由、历史记录、URL 解析与数据加载仍由项目自己负责**；库不读取也不修改 `location`、`history`，不接管任何现有组件、Tabs、Dialog、Drawer、Toast 的内置动画，也不会自动扫描或包裹页面内容。选择使用它时，需要在项目中显式 `mount` 并调用 `go`。

**何时使用 / 何时不用**

- 适合：常驻顶栏/侧栏/底栏的应用外壳中切换正文视图；需要“旧视图先退出、新视图再进入”的页面级过渡；需要在 render 中异步加载数据并取消陈旧请求；需要最新切换生效（快速点击侧栏/Tab 只保留最后一次）。
- 不必使用：普通的 `.ae-tabs` 面板切换（已有内置行为）；单个元素的显隐/删除（直接用 `Aether.motion`）；必须跨路由完全不重绘、且位于常驻位置的组件，优先放在过渡容器之外的常驻外壳中（容器内的跨路由保留见下文 keep-alive）。

**接入步骤（项目怎么用）**

1. 按常规方式加载 `aether.css` 与 `aether.js`（`defer`），无需构建步骤。
2. 写出常驻外壳，并只在需要切换的内容区域放置一个容器元素；容器内只放视图节点，不要放需要常驻的顶栏/侧栏/底栏/播放器（除非明确使用 keep-alive）：

```html
<header class="ae-topbar" data-ae-container="on">…常驻顶栏…</header>
<div class="layout">
  <aside class="ae-sidebar" data-ae-container="on">…常驻侧栏…</aside>
  <main id="view" class="content"></main>
</div>
```

3. 由项目选择并维护路由（原生 History API、hash、框架路由均可；容器外常驻外壳不受切换影响）。
4. 挂载控制器（全局默认项可被每次 `go` 的第二个参数覆盖）：

```js
const controller = Aether.transition.mount(document.getElementById('view'), {
  enter: 'rise',      // 进入变体或 Aether.motion 选项对象；false 关闭进入动画
  exit: 'fade',       // 退出变体或 Aether.motion 选项对象；false 关闭退出动画
  motion: true,       // false 时跳过动画（prefers-reduced-motion 也会自动跳过）
  focus: true,        // 默认聚焦新视图 [data-ae-autofocus] → 标题 → 视图容器
  scroll: 'top',      // 'top' 回到顶部 / 'keep' 保持 / 'none' 或 false 不处理
  keepAlive: true     // 识别 data-ae-keep-alive，见下文
});
```

5. 在路由变化或视图切换时调用 `controller.go(render, options?)`。`render(context)` 返回 Node/Element/DocumentFragment（或 `null` 表示清空），也可以返回 Promise；`context` 提供 `{ container, controller, signal, previous, keepAlive, keepAliveKeys }`：

```js
function renderRoute(route, context) {
  return fetch(`/api/${route}`, { signal: context.signal })
    .then(response => response.json())
    .then(data => buildView(data)); // 返回 Element
}

controller.go(context => renderRoute(route, context), {
  onBeforeLeave: ({ previous }) => { … },
  onAfterLeave: () => { … },
  onBeforeEnter: ({ view }) => { … },
  onAfterEnter: ({ view }) => { … },
  onError: (error, context) => { … }
}).then(outcome => {
  if (outcome.status === 'cancelled') return; // 被新的 go / cancel 取代
  // outcome.view 为本次挂载的视图元素
}).catch(error => {
  // render 抛错/拒绝时已清理 DOM、aria-busy 与内联样式
});
```

**路由示例一：原生 History API**

```js
const view = document.getElementById('view');
const controller = Aether.transition.mount(view, { enter: 'rise', exit: 'fade', focus: true, scroll: 'top' });

async function renderPath(path, context) {
  const response = await fetch(`/api${path}`, { signal: context.signal });
  if (!response.ok) throw new Error(`加载失败：${response.status}`);
  const data = await response.json();
  const article = document.createElement('article');
  article.innerHTML = `<h1 tabindex="-1">${data.title}</h1>…`; // 实际项目请安全构建 DOM
  return article;
}

function route() {
  const path = location.pathname;
  controller.go(context => renderPath(path, context), {
    scroll: 'top',
    onAfterEnter: () => { document.getElementById('route-status').textContent = ''; },
    onError: error => { document.getElementById('route-status').textContent = error.message; }
  }).then(outcome => {
    if (outcome.cancelled) return; // 快速点击时旧 go 返回 cancelled，不会挂载陈旧结果
  }).catch(() => { /* 已由 onError 处理 */ });
}

window.addEventListener('popstate', route);
document.addEventListener('click', event => {
  const link = event.target.closest('a[data-route]');
  if (!link || link.origin !== location.origin || link.target || event.metaKey || event.ctrlKey || event.shiftKey) return;
  event.preventDefault();
  history.pushState(null, '', link.href);
  route();
});
route();
```

**路由示例二：hash 路由（示例页使用）**

```js
function parseHash() {
  const route = location.hash.replace(/^#\/?/, '');
  return ['overview', 'deployments', 'activity'].includes(route) ? route : 'overview';
}

function show(route) {
  controller.go(async context => {
    const html = await loadRouteData(route, context.signal); // 加载失败时 throw
    return buildRouteView(route, html);
  }).catch(() => { /* onError 已提示 */ });
}

window.addEventListener('hashchange', () => show(parseHash()));
show(parseHash());
```

**示例三：自定义侧栏/Tab 按钮切换视图**（不依赖路由/历史记录）

```html
<button type="button" data-view="overview" aria-current="true">概览</button>
<button type="button" data-view="deployments">部署</button>
<main id="view"></main>
```

```js
let active = 'overview';
document.querySelectorAll('[data-view]').forEach(button => {
  button.addEventListener('click', () => {
    const next = button.dataset.view;
    if (next === active) return;
    active = next;
    document.querySelectorAll('[data-view]').forEach(item =>
      item.toggleAttribute('aria-current', item === button));
    controller.go(context => buildView(next, context));
  });
});
controller.go(context => buildView(active, context));
```

**render 中加载数据与 loading**：旧视图退出后、新视图挂载前，容器处于清空/加载阶段并带 `aria-busy="true"`；请把加载指示放在常驻外壳（容器外）或由 `controller.isTransitioning` / `whenIdle()` 驱动，不要往容器内塞宿主节点（容器内节点由编排器管理）。`render` 收到 `context.signal`（AbortSignal），快速切换、`cancel()`、`destroy()` 时会 abort；陈旧 Promise 即使之后 resolve/reject，其结果也不会挂载，也不会产生未处理拒绝：

```js
const loading = document.getElementById('loading'); // 常驻外壳中的状态节点
controller.go(async context => {
  loading.hidden = false;
  try {
    const response = await fetch('/api/page', { signal: context.signal });
    return buildView(await response.json());
  } finally {
    if (!context.signal.aborted) loading.hidden = true;
  }
});
```

**快速连续切换（latest wins）**：连续调用 `go` 时，新的调用会取消进行中的退出/进入动画与旧 `render`，旧 `render` 的结果不再挂载，旧节点及其内联样式、`aria-busy` 全部清理；一次切换最多只有一个进行中的 Promise。旧的 `go` 会以 `{ status: 'cancelled', cancelled: true, reason: 'superseded' }` settle，不会悬挂。显式 `controller.cancel(reason)` 可在用户返回/离开时取消，`controller.whenIdle()` 在空闲时立即 resolve，`controller.isTransitioning` 可驱动加载指示；`controller.current` 为当前视图元素。`cancel()` 在退出阶段会恢复旧视图的内联样式并保留旧视图；在 `render` 阶段取消时旧视图已退出、新视图尚未挂载，容器保持为空且不会挂载陈旧结果。

**错误处理**：`render` 抛错或返回 rejected Promise 时，`onError(error, context)` 被调用且 `go()` 返回的 Promise 以同一错误 reject；`onBeforeLeave` / `onAfterEnter` 等回调抛错同样交给 `onError` 并完成清理。清理会移除旧视图、清除半透明/位移/缩放等残留内联样式与 `aria-busy`，不留下半透明或残留节点；下一次 `go` 可正常恢复。建议同时提供 `onError` 与 `.catch`。

**焦点与滚动**：`focus` 默认 `true`，进入完成后依次尝试聚焦新视图内 `[data-ae-autofocus]`、标题（`h1`–`h6` 或 `[role="heading"]`）或视图容器自身（不可聚焦时补 `tabindex="-1"`，不改变 DOM 语义）；`focus: false` 关闭；`focus: '[data-my-heading]'` 或 `{ selector: '[data-my-heading]' }` 自定义 selector；`{ enabled: false }` 关闭。`scroll` 默认 `'top'`（容器、可滚动祖先与页面窗口回到顶部，配合 `preventScroll` 聚焦），`'keep'` 在挂载后恢复切换前的容器/窗口滚动位置，`'none'` 或 `false` 不处理。

**destroy 清理**：页面卸载或框架组件销毁时调用 `controller.destroy()`：取消进行中的切换并 settle 其 Promise、恢复容器 `aria-busy` 与内联动画样式、释放 keep-alive 缓存并派发释放事件；销毁后 `go()` 返回 rejected Promise。`destroy()` 不会删除当前已挂载视图的 DOM（当前内容归宿主所有），宿主可自行移除；仅需中止当前切换而不销毁控制器时使用 `controller.cancel()`。

**减少动效与选项**：`prefers-reduced-motion: reduce` 或 `motion: false`（也可在单次 `go` 中覆盖）会跳过 `Aether.motion` 动画并立即完成，不等待动画时长，但 DOM 挂载/移除、`aria-busy`、焦点、滚动与全部生命周期回调仍按顺序执行。`enter` / `exit` 支持 `fade` / `rise` / `scale` / `collapse` 或对象 `{ variant, duration, easing, delay, distance, scale }`，完全复用 `Aether.motion` 与 motion tokens（`--ae-motion-enter-duration`、`--ae-motion-exit-duration`、`--ae-motion-enter-ease`、`--ae-motion-exit-ease`、`--ae-motion-rise`、`--ae-motion-scale`），进入与退出均使用非线性缓动；`enter: false` / `exit: false` 可只关闭对应阶段动画。编排器不新增可见容器表面、内阴影或实线边框，过渡只作用于视图元素自身。

**可选 API 与返回值**

| 方法/属性 | 说明 |
| --- | --- |
| `Aether.transition.mount(container, options?)` | 在内容容器上创建控制器；`container` 必须是 Element，`options` 见下表；容器内既有内容会在首次切换的 `left` 阶段清理。 |
| `controller.go(render, options?)` | 执行一次切换，返回 `Promise<outcome>`；`options` 可覆盖 mount 的 `enter`/`exit`/`motion`/`focus`/`scroll`/`ariaBusy`/`keepAlive` 及生命周期回调。`outcome` 成功为 `{ status: 'completed', cancelled: false, view, node, restored }`，取消为 `{ status: 'cancelled', cancelled: true, reason, view }`；错误时 Promise reject。 |
| `controller.cancel(reason?)` | 取消进行中的切换，返回是否取消；进行中的 `go` 以 `status: 'cancelled'` settle。 |
| `controller.destroy()` | 销毁控制器：取消切换、恢复容器状态、释放 keep-alive 缓存；当前视图 DOM 保留。 |
| `controller.whenIdle()` | 无进行中切换时立即 resolve，否则在空闲后 resolve。 |
| `controller.isTransitioning` / `controller.current` / `controller.container` | 是否有进行中的切换 / 当前视图元素 / 容器元素。 |
| `controller.releaseKeepAlive(key?)` / `controller.getKeepAliveKeys()` | 释放指定或全部缓存实例（返回释放数量/布尔）；查询当前缓存 key 列表。 |

| mount / go 选项 | 取值 | 默认 | 说明 |
| --- | --- | --- | --- |
| `enter` | 变体字符串、对象或 `false` | `'rise'` | 新视图进入动画，对象透传 `Aether.motion.enter` 的 `duration`/`easing`/`delay`/`distance`/`scale`。 |
| `exit` | 变体字符串、对象或 `false` | `'fade'` | 旧视图退出动画，透传 `Aether.motion.exit`。 |
| `motion` | 布尔 | `true` | `false` 或系统减少动效时跳过动画并立即完成。 |
| `focus` | 布尔、selector 字符串或 `{ selector, enabled }` | `true` | 进入完成后的焦点管理，见上文。 |
| `scroll` | `'top'`、`'keep'`、`'none'`、`false` | `'top'` | 挂载后的滚动处理。 |
| `ariaBusy` | 布尔 | `true` | 过渡期间在容器设置 `aria-busy="true"`，结束后恢复原值/移除。 |
| `keepAlive` | 布尔或 `{ enabled, selector, keyAttribute, animate }` | `true` | 是否识别并缓存 `data-ae-keep-alive` 组件，见下文。 |
| `onBeforeLeave` / `onAfterLeave` / `onBeforeEnter` / `onAfterEnter` | `(context) => void` | `null` | 生命周期回调；顺序固定为 beforeLeave → afterLeave → beforeEnter → afterEnter；`context` 含 `{ container, controller, signal, previous, view, node, keepAlive, keepAliveKeys, restored }`。 |
| `onError` | `(error, context) => void` | `null` | render 或生命周期回调抛错时调用，错误随后继续从 `go()` reject。 |

## 跨页面/路由保留组件 `data-ae-keep-alive`（opt-in）

`Aether.transition` 默认识别带有 `data-ae-keep-alive` 属性的组件根节点：旧视图退出前把命中节点按 key **原样取出**（保留同一个 DOM 实例、事件监听、输入值、媒体/JS 状态与计时器），新视图出现同 key 插槽时再插回；新视图没有该 key 时节点留在缓存中不销毁，下次视图出现同 key 时恢复。它是 `Aether.transition` 的可选项（`keepAlive: false` 可关闭），不要求任何组件专用 class，也不自动给既有组件加属性。

**属性与 key 规则**

- 任何组件根节点都可加 `data-ae-keep-alive="稳定 key"`（如 `<section data-ae-keep-alive="player">…</section>`）；推荐显式使用页面内稳定且唯一的 key。
- 若属性值为空，回退使用元素的 `id`（key 为 `#<id>`）；再没有则按视图内匹配顺序使用 `auto:<index>` 兜底。key 只需要在当前控制器/页面内稳定，同一视图内重复 key 只捕获第一个，其余按普通节点随旧视图退出。
- 自定义选择器与 key 属性：`keepAlive: { selector: '[data-my-keep]', keyAttribute: 'data-my-key', animate: false }`；`keepAlive: false` 或 `{ enabled: false }` 完全关闭捕获/恢复（`ctx.keepAlive` 为空）。

**插槽与 render 上下文**

`render(context)` 与生命周期回调会收到 `context.keepAlive`（`Map<key, Element>`，当前缓存中的保留实例快照）与 `context.keepAliveKeys`（缓存 key 数组）。推荐用同 key 的占位元素作为插槽，先检查 `ctx.keepAlive.has(key)` 避免重复创建：

```js
const controller = Aether.transition.mount(document.getElementById('view'), {
  keepAlive: { selector: '[data-ae-keep-alive]', keyAttribute: 'data-ae-keep-alive', animate: false }
});

controller.go(context => {
  const view = document.createElement('article');
  view.innerHTML = '<h1>工作台</h1><div class="player-slot" data-ae-keep-alive="player"></div>';
  if (!context.keepAlive.has('player')) {
    // 缓存中没有实例时才新建组件，并保留同样 key（下次离开会进入缓存）
    view.querySelector('[data-ae-keep-alive="player"]').replaceWith(createPlayer());
  }
  // 已有缓存时保留占位插槽，编排器会在挂载视图后把保留实例替换进来
  return view;
});
```

- 新视图里同 key 的占位节点会被保留实例原位替换（位置、顺序由插槽决定）；若项目仍新建了同 key 节点，同样用保留实例替换并丢弃新节点。
- 新视图没有同 key 插槽时，保留实例留在缓存（脱离文档、不渲染布局）并继续运行 JS 计时/事件监听；之后任意视图再次出现同 key 时恢复。
- `keepAlive` 上下文在 `render` 执行时构建；缓存实例由控制器独占管理，`render` 不应克隆或替换成新节点。

**恢复后的样式、布局与响应式**

- 过渡结束或取消时只还原动效接管的属性，保留宿主原有的内联样式、类名和输入值。
- 单次 `go` 传入 `keepAlive: false` 时，渲染上下文的 `keepAlive` 和各阶段的 `keepAliveKeys` 均为空。已有缓存仍可供后续启用保留的切换使用。
- 音视频节点脱离文档后浏览器可能暂停播放。需要跨页连续播放时，请将播放器放在切换容器之外。
- 控制器不会给保留实例写入固定 `width`/`height`、`position: absolute` 或 `transform`；实例插回插槽后由当前页面容器的 CSS 布局决定尺寸与定位，媒体查询、Grid/Flex 与容器查询（插槽祖先需自行设置 `container-type`）照常生效。切回缓存期间移出焦点，恢复后的焦点由新视图的 `focus` 选项决定，输入内容与组件内部状态保持不变。
- 保留实例在页面切换中的动画策略：默认 `keepAlive.animate: false`，保留实例自身**不重新播放**进入/退出动效（不经过 `Aether.motion`），旧视图退出时已先取出，新视图挂载时在原位恢复；包含它的视图容器仍按 `enter`/`exit` 播放视图级过渡。若希望视图容器也不播放过渡以实现完全无位移的视觉连续，请把该组件放到过渡容器之外的常驻外壳，或为对应切换设置 `enter: false, exit: false` / `motion: false`；设为 `keepAlive: { animate: true }` 时保留实例自身会在缓存前播放退出、恢复后播放进入动画。

**清理与释放**

- `controller.releaseKeepAlive(key?)` 释放指定或全部缓存实例并返回数量/布尔；`controller.getKeepAliveKeys()` 查看缓存 key；`controller.destroy()` 会连同缓存一起释放。释放/销毁时会在被释放节点上派发 `aether:keep-alive:release`（`bubbles: false`）事件，宿主组件可监听它以清理内部计时器、监听器或播放器资源；随后节点从缓存移除。销毁时当前视图中的 keep-alive 节点也会收到该事件，但当前视图 DOM 仍保留（归宿主所有，可自行 `remove()`）。
- 快速连续切换、取消、`render` 报错时缓存与节点保持一致：退出阶段取消会把已取出的保留实例放回旧视图原占位位置；`render` 报错时已捕获的实例保留在缓存中不丢失、不泄漏；`destroy()` 清理所有缓存引用。

**限制与注意事项**

- keep-alive 仅在当前文档、同一控制器创建的内容容器内生效，不跨页面重载持久化（跨刷新状态请自行写入 `localStorage`/服务端）；缓存会持有节点引用直到恢复、`releaseKeepAlive` 或 `destroy`，请在不再需要时显式释放。
- 保留实例默认是脱离文档的 DOM 节点：JS 状态、计时器、输入值与事件监听保留；媒体元素继续保留实例与播放/JS 状态，但不同浏览器对脱离文档的视频画面渲染/继续解码行为可能不同，需要持续可见播放的媒体请放在常驻外壳。
- 仅匹配容器视图内（含视图根节点自身）符合选择器的元素；key 必须稳定，使用回退 key 时请保持匹配顺序一致；队列/列表等动态结构推荐显式 key。
- 取消与减少动效场景同样适用：`prefers-reduced-motion: reduce` 只跳过动画，不影响缓存/恢复与焦点、`aria-busy` 清理。

完整可运行示例见 `showcase/examples/page-transition.html`（常驻外壳 + 路由切换时序、快速连点、取消、错误、后退/前进、重载与 reduced-motion）与 `showcase/examples/keep-alive.html`（跨路由保留计时器/输入状态、DOM 引用不变、容器宽度响应式与释放/销毁清理）。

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

## 通用媒体组件要点

- **MediaTrack schema**：必填非空且队列内唯一的字符串 `id` 与资源地址 `src`；可选 `title`、`artist`、`album`、`cover`（封面 URL）、`timedText`（LRC 同步文本）、`duration`（时长元数据），其余宿主自定义字段（如 `coverArt`、`lyrics`）原样保留。`setTracks(list)` 过滤缺少合法 `id` / `src` 或 `id` 重复的条目，对每条 track 做浅拷贝并冻结后存入 `player.tracks`；替换列表后选中首条、重置随机顺序并回收不再使用的本地 ObjectURL。
- **非破坏性曲目更新**：`player.appendTracks(list)` 沿用 `setTracks` 的校验与去重规则，把合法新曲目追加到末尾并跳过已存在的 `id`，返回本次实际追加的数量；不改变当前曲目与播放位置，无当前曲目时选中新增首条，shuffle 开启时把新增条目混入当前曲目之后。`player.updateTracks(list, { preserveCurrent = true } = {})` 整体替换列表并按 `id` 保留当前曲目：同 `id` 且 `src` 未变时仅替换元数据对象、保留播放位置与音频状态；`src` 改变时重新加载并保留播放意图；当前曲目不在新列表时回退首条；`preserveCurrent: false` 等同 `setTracks`。两者均按需通知订阅者。
- **状态快照与订阅**：`player.getSnapshot()` 返回一次性构建的冻结对象 `{ tracks, current, repeat, shuffle, error, volume, muted, playing, waiting, audio }`，适合在一次渲染中一致读取。`player.subscribe(fn)` 回调收到 `(player, snapshot)`，第二个参数即同一次通知的冻结快照（只读 `player` 的旧监听保持兼容），返回取消订阅函数；音频 `play` / `pause` / `playing` / `waiting` / `canplay` / `loadedmetadata` / `ended` / `error` 事件与曲目操作会触发通知，不发送高频 `timeupdate` 通知，音量变化仍走 `onVolumeChange`。只读派生属性 `playing`（存在当前曲目、未暂停、未结束且无错误）与 `waiting`（`playing` 且 `readyState < HAVE_FUTURE_DATA`，即缓冲中）同时暴露在实例与快照上。
- **音量 API**：`createPlayer(audio, { initialVolume, initialMuted, onVolumeChange })`；`initialVolume` 限制在 0–1，`onVolumeChange({ volume, muted })` 在音频 `volumechange` 时触发。实例提供只读 `volume` / `muted` 与 `setVolume(0..1)` / `setMuted(boolean)`；`player.audio` 仍是受支持的底层 handle，跨会话持久化由宿主通过 `onVolumeChange` 写入并在下次创建时传回。
- **热更新元数据**：`player.updateTrack(id, patch)` 合并并冻结替换条目（保留 `id`，校验 `src` 非空），保持列表与顺序位置；更新当前曲目元数据不会重启播放或重载音频，仅 `patch.src` 改变时重新加载并保留播放意图。所有订阅者会收到通知，`mountTimedText` 因此自动重新解析并渲染 `timedText`。
- **异步 timed-text**：当前曲目缺少 `timedText`（或为空字符串）时 `mountTimedText` 显示空状态文案（`emptyText` 默认 `'暂无同步文本'`，无当前曲目时显示 `idleText` 默认 `'选择一个条目查看同步文本'`）；纯文本（无时间戳）进入纯文本模式并显示「纯文本」标签；带 LRC 时间戳时渲染逐行同步歌词。歌词异步到达后调用 `player.updateTrack(trackId, { timedText: lrc })`（自定义 `textKey` 时更新对应字段）即可热更新，不暂停、不重载、不重置播放位置，面板随订阅通知自动重新解析渲染；示例见 `showcase/examples/timed-text.html`。
- **Transport 变体、槽位与队列**：`mountTransport(root, player, { variant, compact, surface, onOpenTrack, trackHref, onOpenQueue, queueLabel })`。`variant` 支持 `'full'`（默认）、`'mini'`、`'dock'`，非法值回退 `'full'`；`compact: true` 保留为 `'mini'` 的兼容别名，同时提供时显式 `variant` 优先。`surface` 支持 `'card'`（默认）与 `'none'`，非法值回退 `'card'`：`'card'` 保持原有卡片容器表面；`'none'` 在生成的 Transport 根节点（`.ae-card.ae-transport`）本地设置 `data-ae-container="off"` 并附加 `ae-transport-surface-none` 标记，即使 `<html data-ae-container="on">` 也会关闭自身容器的背景、背景模糊与阴影，保留内部控制、进度轨道、焦点轮廓与无障碍状态；`full`、`mini`、`dock` 均支持。`full` 为默认卡片；`mini` 为单行迷你条（隐藏随机、循环与音量）；`dock` 为长横条停靠布局（左侧封面/标题/状态、中间控制与进度、右侧音量与队列），内部用 CSS grid 区域与容器查询在窄容器自动折行重排。`dock` 的 `sound` 槽为稳定列结构 grid：静音按钮 `auto`、可收缩音量滑块 `minmax(0, 1fr)`、百分比 `auto`，提供 `onOpenQueue` 时队列按钮占第 4 列 `auto`；所有子项 `min-width: 0` 且滑块 `width: 100%`，任意宽度下保持同一水平基线，不换行、不溢出。容器宽度 ≤759px 时 dock 折行为 `cover info sound` + 独立时间/控制/状态行（sound 列保留 190–230px），≤559px 时 sound 整行显示（`sound sound`），不挤压进度与控制区。进度与音量滑块（`.ae-transport .ae-range`）共用三层轨道：已播放段用主色 `--ae-primary`，已缓冲分段由 `--buffered` 与 `--ae-buffer-ink` 绘制，未缓冲与零/满缓冲区始终显示低对比连续底轨 `--ae-transport-base`（支持 `color-mix` 时以 `--ae-line` 24% 透明混合，否则回退 `--ae-border`，深浅色自动适配），三段始终可区分；`prefers-contrast: more` 加深底轨，`forced-colors` 下依次使用系统色 `Highlight` / `ButtonText` / `GrayText`。生成的稳定槽位带 `data-ae-slot`：`cover`、`info`、`status`、`progress`、`controls`、`sound`（非 mini）、`mute`、`volume`、`volume-value`（sound 内的静音按钮、音量滑块、百分比，非 mini）与 `queue`（仅提供 `onOpenQueue` 且为 `mini`/`dock` 时；dock 位于 `sound` 内第 4 列）。提供 `onOpenQueue(player)` 时在 `mini`（含 `compact`）与 `dock` 中渲染语义队列按钮，`queueLabel` 设置其 `aria-label` / `title`（默认 `'播放队列'`）；未提供时不渲染，相邻槽位组合仍可作为替代方案。组件自身不负责固定定位，宿主定位时请处理安全区，例如放置在底部导航上方时使用 `padding-block-end: env(safe-area-inset-bottom)` 或 `bottom: calc(env(safe-area-inset-bottom) + <导航高度>)`，并在 `viewport` 中启用 `viewport-fit=cover`。
- **内嵌宿主底栏的 dock 示例**：根元素启用 `data-ae-container="on"` 时，若外层 `.ae-bottombar` 已经绘制容器表面，给 Transport 传入 `surface: 'none'`，即可只让外层底栏绘制背景：
  ```html
  <footer class="ae-bottombar" data-ae-container="on">
    <div id="dock"></div>
  </footer>
  <script>
    Aether.media.mountTransport(document.getElementById('dock'), player, { variant: 'dock', surface: 'none' });
  </script>
  ```
  此时只有 `.ae-bottombar` 有背景、模糊与阴影；内嵌 Transport 根节点透明、无模糊、无阴影，内部控制、进度与焦点样式保持不变。完整示例见 `showcase/examples/dock-bar.html`。
- **Transport 导航钩子**：`mountTransport(root, player, { onOpenTrack, trackHref })`。提供 `trackHref(track)` 时优先把封面与曲目信息渲染为语义 `<a href>`，否则提供 `onOpenTrack(track)` 时渲染为 `<button type="button">`，支持键盘激活与读屏（`aria-label` 含曲目名，无当前条目时禁用）；两者都未提供时保持原非交互 DOM。播放队列等相邻入口也可由宿主在自己的相邻插槽中放置语义按钮或链接，无需查询生成的内部 class。

- **视频播放器 VideoPlayer**：`Aether.media.mountVideoPlayer(host, { src, sources, srcObject, poster, title, tracks, autoplay, muted, loop, initialVolume, initialMuted, playbackRates, autoHide, overflowMenu, danmakuInput, placeholder, surface, startTime, live, liveLabel, liveEdgeTolerance, onDanmaku, onReady, onPlay, onPause, onEnded, onTimeUpdate, onVolumeChange, onFullscreenChange, onLiveStateChange, onError })`。创建 `.ae-card.ae-video-player` 根节点与原生 `<video>`，内置中央大播放按钮、玻璃控制栏、可点击拖动的三层进度轨道（`--played` 主色、`--buffered` 分段缓冲、连续底轨）、时间显示、音量/静音滑块、倍速玻璃菜单（0.5/0.75/1/1.25/1.5/2，`Esc`/点击外部关闭）、有 `tracks` 时的字幕开关（原生 `hidden` 轨道解析 + 控制栏上方自绘玻璃字幕层，避免与控件重叠）、全屏与可用时的画中画、缓冲等待指示、错误提示与重试。PC 鼠标端点击视频画面切换播放、双击画面切换全屏，播放中控制栏默认约 1000ms 自动渐隐（`autoHide` 可调或 `false`/`0` 关闭）：鼠标移出播放器组件（`pointerleave`）后约 1 秒渐隐、鼠标在视频画面（操作栏外）静止约 1 秒渐隐、悬停/停留在控制栏上保持可见并在离开操作栏后重新按 1 秒计时，鼠标移动/点击组件立即显示并重置计时；暂停、等待、菜单打开、错误或键盘焦点位于控制项时保持可见。触屏/粗指针设备（`pointerType === 'touch'` 或 `(hover: none), (pointer: coarse)`）单次点按视频非操作栏区域切换控制栏显隐（复用同一 `.is-idle` 非线性过渡动画，不切换播放/暂停），播放/暂停由中央大播放键与控制栏按钮负责，触屏不自动隐藏控制栏，双击全屏仅鼠标端生效且不干扰触屏点按；响应式折叠默认开启（`overflowMenu: true` 自动、`'always'` 强制、`false` 关闭），通过 `ResizeObserver` 监听控制栏尺寸，容器变窄或页面缩放导致空间不足时优先保留播放/暂停、进度、音量与全屏，把倍速、字幕、画中画、LIVE 与弹幕输入入口按优先级折叠进玻璃「更多」菜单按钮（`aria-haspopup="menu"` / `aria-expanded`，打开/关闭非线性过渡，支持键盘方向键、`Esc`/点击外部关闭，折叠项与状态同步），空间恢复后自动还原；可选 `danmakuInput` 默认 `false`，启用后在控制栏渲染玻璃输入框 + 发送按钮（复用 Aether 输入框/按钮与四档表面/圆角/主题 token，`placeholder` 可定制），支持 Enter 发送、空串忽略、发送后清空（桌面自动失焦、触屏不强制失焦），触发 `onDanmaku(text, api)` 并派发冒泡的 `aether:video:danmaku` 自定义事件，聚焦时保持控制栏可见，折叠时输入框入口移入「更多」菜单，可用 `setDanmakuInputEnabled(bool)` / `isDanmakuInputEnabled()` 运行期开关；键盘 `Space`/`K` 播放暂停、`←`/`→` 5 秒、`↑`/`↓` 音量、`M` 静音、`F` 全屏、`Home`/`End` 首尾（Live UI 下 `Home` 到 DVR 窗口起点、`End` 回直播边缘，`←`/`→` 在 DVR 窗口内移动）、`Esc` 关闭菜单。控制器提供 `root`、`video`、`play`、`pause`、`toggle`、`seek`、`seekBy`、`setVolume`、`setMuted`、`toggleMute`、`setPlaybackRate`、`setDanmakuInputEnabled`、`isDanmakuInputEnabled`、`requestFullscreen`、`exitFullscreen`、`toggleFullscreen`、`requestPictureInPicture`、`setSource`、`setSourceObject`、`setLiveMode`、`jumpToLive`、`getSnapshot`、`subscribe`、`destroy`；`surface: 'none'` 在根级 `data-ae-container="on"` 时单独关闭自身卡片表面。
- **视频播放器 Live UI（不捆绑播放库）**：仅基于原生 `<video>` 提供直播界面，不引入 HLS/DASH/DRM 或任何播放库。默认（`live: 'auto'`）依据 `duration` 非有限值 / `Infinity` 或 `srcObject` MediaStream 识别直播，`live: true | false` 可强制开关，`controller.setLiveMode(mode)` 运行期切换；`options.srcObject` 与 `setSourceObject(stream)` 挂载/清理 MediaStream，`setSource()` 切换普通来源时清理 `srcObject`。直播时舞台左上角显示玻璃 LIVE 徽标按钮（`data-ae-slot="live"`，`liveLabel` 默认 `LIVE`；落后时显示「回到直播 · Ns」并标记 `data-ae-live-state="behind"`），点击或 `jumpToLive()` 回到直播边缘并恢复播放；时间显示的总时长改为直播标签，已播放时间照常；`seekable` 存在 DVR 窗口时进度条启用 `min=seekableStart` / `max=seekableEnd`，缓冲区间按直播窗口映射并可拖动回看；无 DVR 窗口时进度条禁用并降级为直播指示；直播中倍速按钮禁用并通过 `title` / `aria-label` 说明。`liveEdgeTolerance` 默认约 1 秒，落后超过容差即视为未在直播边缘；`onLiveStateChange` 在直播状态、DVR、边缘状态或落后秒数变化时回调。`getSnapshot()` 在原有字段外新增 `isLive`、`liveEdge`、`seekableStart`、`seekableEnd`、`behindLive`、`atLiveEdge`；控制器新增只读 `liveMode` / `isLive`。LIVE 徽标为 Aether 玻璃胶囊、圆角随 `--ae-video-inner-radius`、沿用 L 形焦点高光，`prefers-reduced-motion`、高对比与强制颜色下圆点无脉冲（静态指示），并遵循减少透明度/表面/圆角降级；组件总览视频卡片的「Live UI」开关可离线切换点播与 Live UI 预览（保持静音、不自动播放、不刷新页面、不影响其他卡片），`showcase/examples/video-player.html` 也提供「直播 UI」下拉预览。推荐用 `sources` 同时提供开放编解码 WebM（`video/webm`，VP9/VP8 + Opus/Vorbis）与兼容性最好的 MP4（`video/mp4`，H.264 Baseline + AAC-LC、`yuv420p`、`+faststart`），例如 `sources: [{ src: 'media/demo.webm', type: 'video/webm' }, { src: 'media/demo.mp4', type: 'video/mp4' }]`；浏览器按 `type` 与顺序自动回退，仅在全部来源失败或最终 media error 时显示错误层，单源失败不会提前弹错。路径按页面 URL 解析：示例页 `showcase/examples/video-player.html` 使用 `media/...`，组件总览 `showcase/index.html`（`gallery.js`）使用 `examples/media/...`，`file://`、本地 HTTP 与子路径部署均一致。仅需 `aether.css` + `aether.js` + `video.css` + `video.js`，遵循主题、色卡、圆角、表面/透明度、容器开关、高对比与强制颜色、减少动效/透明度降级；窄容器自动隐藏音量滑块等避免横向溢出。已知限制：画中画与全屏取决于浏览器能力/权限（失败返回 `false`）；不内置 HLS/DASH/DRM 或任何播放库，Live UI 只服务原生 `<video>` 可播放的直播源（如原生 HLS、MediaStream/WebRTC/captureStream）；`live: true` 在普通点播文件上仅模拟直播界面，按 seekable 视为 DVR 窗口；字幕仅单轨开关且不内置多语言切换 UI；`file://` 下浏览器会拦截 `<track>` 加载本地字幕文件并输出安全提示，离线字幕请使用 `data:` 或 Blob URL（示例页在 `file:` 下自动使用内嵌 WebVTT 数据地址）。
完整字段表、选项与组合约定见 [COMPONENTS.md](COMPONENTS.md)。

## 组件目录

组件中文名称、需求别名（如 MediaPlayer、Drawer、StatCard、SearchField、ConfirmDialog、StatusBadge 等）、CSS 类、`Aether.*` 与 `Aether.media` API、最小用法与组合说明见 [COMPONENTS.md](COMPONENTS.md)。仓库内另提供组件行为与无障碍规范（`docs/components.md`）以及通用媒体组件与音乐流媒体组合示例（`docs/music.md`），这两份文档不随发行包分发。

源码仓库中的快速上手页位于 `showcase/quickstart.html`（中文）与 `showcase/quickstart.en.html`（English），直接引用 `platforms/web/dist/` 的运行时文件，不属于发行包内容。

## Canonical examples 索引

以下数据驱动示例展示如何直接组合发行包中的通用组件与设计系统类，减少宿主自定义样式覆盖。示例仅保留在源码仓库 `showcase/examples/`，不随发行包分发；页面均为响应式，可在桌面与窄屏视口查看。

| 场景 | GitHub Pages | 源码 |
| --- | --- | --- |
| 标准示例索引：全部场景组合入口 | <https://askaeth.github.io/AetherUI/showcase/examples/index.html> | `showcase/examples/index.html` |
| 数据表：发布记录、状态徽标与本地筛选 | <https://askaeth.github.io/AetherUI/showcase/examples/table.html> | `showcase/examples/table.html` |
| 服务监控：指标网格、图表与数据表 | <https://askaeth.github.io/AetherUI/showcase/examples/monitoring.html> | `showcase/examples/monitoring.html` |
| 响应式应用外壳：顶栏、侧栏与内容区自适应 | <https://askaeth.github.io/AetherUI/showcase/examples/app-shell.html> | `showcase/examples/app-shell.html` |
| 应用外壳：响应式工作台与表格 | <https://askaeth.github.io/AetherUI/showcase/examples/dashboard.html> | `showcase/examples/dashboard.html` |
| 设置表单：字段、开关、选择与保存操作 | <https://askaeth.github.io/AetherUI/showcase/examples/settings.html> | `showcase/examples/settings.html` |
| 媒体播放器组合：听音室、队列与时间同步文本 | <https://askaeth.github.io/AetherUI/showcase/examples/music-streaming/index.html> | `showcase/examples/music-streaming/index.html` |
| 异步歌词：空状态、纯文本与 `updateTrack` 热更新 | <https://askaeth.github.io/AetherUI/showcase/examples/timed-text.html> | `showcase/examples/timed-text.html` |
| 内嵌底栏 dock：`surface: 'none'` 与 `.ae-bottombar` 单层表面 | <https://askaeth.github.io/AetherUI/showcase/examples/dock-bar.html> | `showcase/examples/dock-bar.html` |
| 视频播放器：自包含控件、字幕、直播 UI、事件状态与主题/色卡/圆角/容器切换 | <https://askaeth.github.io/AetherUI/showcase/examples/video-player.html> | `showcase/examples/video-player.html` |
| 页面切换编排：常驻外壳、旧退出→render→新进入、快速连点取消、错误清理、后退/前进与重载 | <https://askaeth.github.io/AetherUI/showcase/examples/page-transition.html> | `showcase/examples/page-transition.html` |
| 跨页面保留组件：`data-ae-keep-alive` 保留 DOM 实例与计时/输入状态，恢复后跟随容器宽度响应式布局 | <https://askaeth.github.io/AetherUI/showcase/examples/keep-alive.html> | `showcase/examples/keep-alive.html` |
| 排列方向：竖向 Tabs、选择控件组与操作组横向 / 竖向切换 | <https://askaeth.github.io/AetherUI/showcase/examples/orientation.html> | `showcase/examples/orientation.html` |
| 落地页：导航、内容面板与操作 | <https://askaeth.github.io/AetherUI/showcase/examples/landing.html> | `showcase/examples/landing.html` |

## 版本与来源

- 源码仓库：<https://github.com/AskaEth/AetherUI>
- GitHub Pages：产品首页 <https://askaeth.github.io/AetherUI/>，展示中心 <https://askaeth.github.io/AetherUI/showcase/>
- npm 包 `@askaeth/aether-ui@0.2.0` 与静态发行包 `web/v0.2.0` 同步，文件内容取自该标签下的 `platforms/web/dist/`；回退时请整套切换到上一已验证版本，避免混用不同版本的 CSS 与脚本。
- 各版本变更记录见 [CHANGELOG.md](CHANGELOG.md)；每次发版必须更新并随发行包携带该文件，历史发布说明保留于仓库 `docs/`。
- 展示中心、组件画廊、快速上手页与产品示例仅保留在源码仓库的 `showcase/` 中，不随 npm 包或静态发行包分发。

## 许可

[Apache License 2.0](LICENSE)（`Apache-2.0`）。版权与许可声明见 [NOTICE](NOTICE)；所有运行时 CSS/JS 文件顶部均保留 SPDX 版权头。
