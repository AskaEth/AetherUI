# Aether UI

简体中文 · [English](README.en.md)

**设计语言 v0.1.0 · Web 组件库 v0.2.0 · Qt 0.1.0 · JVM 0.1.0 · Go 0.1.0 · Python 0.1.0 · Unity 0.1.1**

**Aether Mist** 以柔彩磨砂玻璃为多数组件的默认表面。近白画布两侧的雾蓝与浅粉透入玻璃，左上漫射光和外投影勾勒层次。各状态都保持平整，无内阴影和实线边框。Web 首版提供可直接复制的原生 HTML、CSS 和 JavaScript 组件；仓库还提供 Qt Quick 源码包、JVM / Java Swing、Go 与 Python 的零依赖包，以及 Unity C# UPM 包（0.1.1，完整 UI Toolkit 组件集），详见下方仓库结构。

## Qt Quick 0.1.0

在 [Qt 组件画廊](https://askaeth.github.io/AetherUI/showcase/qt/) 里切换 16 组原生截图的浅色与深色主题。也可以双击 [本地预览](showcase/qt/index.html) 离线浏览。

[下载 Qt 源码包](https://github.com/AskaEth/AetherUI/releases/tag/qt/v0.1.0) · [接入说明](platforms/qt/README.md) · [组件清单](platforms/qt/COMPONENTS.md)

同一套 QML 和 C++ 源码可面向 **Linux、Windows 和 macOS** 分别构建。0.1.0 已在 ARM64 Linux 上验证，Windows 和 macOS 尚待实测。开发预览中的 WinUI 和 SwiftUI 组件库独立于 Qt Quick。

需要 Qt 6.5 及以上版本、CMake 3.21 及以上版本和 C++20 编译器。Linux 下可在仓库或发行包根目录运行 `./platforms/qt/run.sh`。Windows 和 macOS 可在 Qt Creator 中打开 `platforms/qt/CMakeLists.txt`，选择桌面套件并运行 `aether-gallery`。各系统的命令和图形后端见[平台与构建](platforms/qt/README.md#平台与构建)。可选的 `Aether.Media` 模块提供音视频播放。

## 离线预览

下载并解压整个项目，双击根目录的 [index.html](index.html)（Aether UI 产品首页），或在现代 Chrome 中直接打开 [showcase/index.html](showcase/index.html)。页面通过 `file://` 工作，无需服务器、网络、Node.js、包管理器、框架或构建步骤。根首页展示品牌主视觉与核心能力概览，并汇总展示中心、Aether Studio、快速上手、柔彩色卡、示例场景与 GitHub 入口。

- [组件展示](showcase/index.html#components)：搜索组件、试用交互、查看示例代码；[全局柔彩色卡](showcase/palettes/palettes.html)：离线切换五套色卡、主题、透明度和圆角。
- [Web 桌面控件预览](showcase/index.html#components/desktop) 可试用树形视图、分栏、菜单和命令面板等控件。当前源码新增 12 项，完整列表见[组件接口与示例](platforms/web/COMPONENTS.md#desktop-controls)。
- [设计基础](showcase/index.html#foundations)：对照明暗主题、材质与密度。
- [Aether Pulse 服务监控](showcase/examples/monitoring.html)：用本地模拟数据对比三个接口的 P95 响应时间。选好时间范围后，从[接入示例](showcase/examples/monitoring.html#example)复制 `pulse.html`，与 `aether.css`、`aether.js` 放在同一目录，双击即可查看折线图。
- [Aether Flow 示例](showcase/index.html#examples)：从[品牌落地页](showcase/examples/landing.html)进入[专注仪表盘](showcase/examples/dashboard.html)，再看[偏好设置](showcase/examples/settings.html)。
- [Aether Music 本地音乐流媒体](showcase/examples/music-streaming/index.html)：在音乐示例中用浏览器原生音频播放本地曲库，也可接入流媒体 URL。
- [Aether Studio 只读版](studio/index.html)：离线浏览跨端设计语义、令牌、平台映射与差异边界；当前只读，不提供编辑、导出或 token 转换，详见 [Studio 说明](studio/README.md)。

色卡通过根级 `data-ae-palette="default|ice|blush|twilight|midnight"` 设置，与 `data-ae-theme="light|dark"` 独立。使用时在 `aether.css` 后加载 `aether-palettes.css`；图表的蓝、粉、青、石墨系列也随色卡和主题更新。

## 在自己的页面使用

双击[中文组件入门](showcase/quickstart.html)可直接试用（页面直接引用 `platforms/web/dist/` 运行时）、复制完整示例；监控图表和代码卡片也有[中文速用页](showcase/quickstart.html#charts)与[English quickstart](showcase/quickstart.en.html)。更多用法见[组件说明](docs/components.md)与[组件目录](platforms/web/COMPONENTS.md)。

从 [platforms/web/dist](platforms/web/dist/) 复制 `aether.css` 和 `aether.js` 到新目录，将下面的代码保存为同目录下的 `demo.html`，双击后选择「查看说明」。

从 [Web 0.2.0 Release](https://github.com/AskaEth/AetherUI/releases/tag/web/v0.2.0) 下载 `askaeth-aether-ui-0.2.0.tgz`，将压缩包放入项目根目录后执行 `npm install ./askaeth-aether-ui-0.2.0.tgz`。打包器项目可直接导入样式与脚本。

```js
import '@askaeth/aether-ui/aether.css';
import '@askaeth/aether-ui/aether-palettes.css';
import '@askaeth/aether-ui/aether.js';
```

也可以从 `node_modules/@askaeth/aether-ui/dist/` 复制静态文件到页面目录，再用相对路径引用。npm 包与静态发行包是同一 Web 平台的两种分发通道，共用 `platforms/web/dist/` 运行时文件、版本同步（`web/v0.2.0`）；发行包只分发组件运行时、使用说明（`README.md`、`COMPONENTS.md`）、更新日志（[`CHANGELOG.md`](platforms/web/CHANGELOG.md)）、`LICENSE` 与 `NOTICE`，`dist/` 下所有 CSS/JS 文件顶部带 SPDX 版权头（`Aether UI · Web 0.2.0` / `Copyright 2026 AskaEth` / `Apache-2.0`），不含展示页、示例或快速上手页。每次发版归档（静态包与 npm 包）都必须包含 `CHANGELOG.md`。复制出的静态文件仍可在 `file://` 下直接打开。完整说明见 [Web 发行包说明](platforms/web/README.md)、[组件目录](platforms/web/COMPONENTS.md)与 [Web 更新日志](platforms/web/CHANGELOG.md)。

Unity 0.1.1（标签 `unity/v0.1.1`）以 UPM 包 `com.askaeth.aether-ui@0.1.1` 交付，对应设计语言 `v0.1.0`：在 Unity 2022.3 工程的 Package Manager 中使用 Add package from git URL 输入 `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1`，或从 [GitHub Release `unity/v0.1.1`](https://github.com/AskaEth/AetherUI/releases/tag/unity/v0.1.1) 下载 UPM tarball `com.askaeth.aether-ui-0.1.1.tgz` 使用 Add package from tarball 安装。发行包白名单包含 `Runtime/`、`README.md`、`CHANGELOG.md`、`LICENSE.md` 与 `NOTICE.md`（不含 `Tests/` 与 `tools/`），`dependencies` 为空；完整说明见 [Unity 包说明](platforms/unity/README.md)、[Unity 更新日志](platforms/unity/CHANGELOG.md)与 [Unity 0.1.1 发布说明](docs/release-unity-v0.1.1.md)。

```html
<!doctype html>
<html lang="zh-CN" data-ae-theme="light" data-ae-density="comfortable" data-ae-transparency="mica">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>今日专注</title>
  <link rel="stylesheet" href="./aether.css">
  <script src="./aether.js" defer></script>
  <style>
    body { margin: 24px; color: var(--ae-text); background: var(--ae-bg); font-family: var(--ae-font); }
    main { max-width: 32rem; margin: 10vh auto; }
  </style>
</head>
<body>
  <main class="ae-card" data-ae-container="on">
    <h1>今日专注</h1>
    <p>已完成 3 轮，共 75 分钟。</p>
    <button type="button" class="ae-btn ae-btn-primary" data-ae-open="info">查看说明</button>
  </main>
  <dialog class="ae-dialog" id="info" aria-labelledby="info-title">
    <h2 id="info-title">统计规则</h2>
    <p>只统计已完成的轮次。</p>
    <button type="button" class="ae-btn" data-ae-close autofocus>知道了</button>
  </dialog>
</body>
</html>
```

`aether.css` 已内置变量，纯样式组件只需这一个文件。需要五套柔彩色卡时，在它之后再引入 `aether-palettes.css`；只需要设计变量时可单独引用 `aether-tokens.css`。标签页、对话框、下拉增强和 `window.Aether.toast('已保存')` 使用 `defer` 经典脚本。页面负责业务逻辑和外观切换，在 `<html>` 上设置：

| 属性 | 取值 |
| --- | --- |
| `data-ae-theme` | `light`（默认）、`dark` |
| `data-ae-palette` | `default`（蓝白粉）、`ice`、`blush`、`twilight`、`midnight`；与主题独立 |
| `data-ae-radius` | `default`（默认）、`subtle`、`none`；单个控件的显式设置优先 |
| `data-ae-density` | `compact`、`comfortable`（默认）、`spacious` |
| `data-ae-transparency` | `mica`（默认云母）、`frosted`（半透明磨砂）、`ultra`（超高透明磨砂）；组件可局部覆盖。`reduced` 为独立无障碍实色回退，优先于视觉档位和局部覆盖 |
| `data-ae-surface` | `solid`、`mica`、`frosted`（默认）、`ultra`；组件可局部覆盖，嵌套表面自动柔色区分 |
| `data-ae-container` | `off`（默认）、`on`；仅作用于容器型组件自身，局部设置优先且不从普通祖先继承 |

`.ae-card` 在容器表面开启后默认磨砂（容器表面开关默认关闭，见下段）。`data-ae-surface` 选择纯色、云母、磨砂或高透玻璃，并通过同名组件属性覆盖；默认磨砂在浅/深主题下的材质 opacity 为 0.40 / 0.52。嵌套表面最多三层，依次混入 Mist、Iris、Peach 邻近色并逐层提高背景不透明度；文字、图标和控件保持自身不透明。`data-ae-transparency` 是独立的透明档位，与 surface 材质叠加；`reduced`、系统减少透明度/高对比偏好、强制颜色或浏览器不支持背景模糊时优先使用实色无模糊回退。Surface 只控制填充和背景模糊，屏幕空间折射属于独立设计轴。

容器表面由 `data-ae-container` 控制，默认 `off`：关闭 `.ae-card`、`.ae-content-panel`、`.ae-topbar`、`.ae-bottombar`、`.ae-sidebar`、`.ae-stat`、`.ae-list`、`.ae-path-editor`、`.ae-empty-state`、`.ae-detail-header`、`.ae-summary`、`.ae-table` 与 `.ae-tabs [role="tablist"]` 的背景、渐变、背景模糊与阴影（表格表头/行填充及空间版 `.ae-spatial-panel.ae-card` 的背景伪元素同步透明）。在 `<html>` 上设置 `data-ae-container="on"` 可全局启用；单元素可设 `data-ae-container="on"` 或 `"off"` 局部覆盖，且只作用于该元素自身、不向普通子元素继承。按钮、输入、选择、开关、滑块、徽标、提示条等控件及菜单、对话框、Toast 浮层保持表面。容器开关只决定是否绘制外壳，不改变 `data-ae-surface`、`data-ae-transparency`、`data-ae-radius` 与色卡规则；由脚本生成的图表、代码卡片与媒体卡片按根级开关决定。

```html
<article class="ae-card">默认 off：无容器表面</article>
<article class="ae-card" data-ae-container="on">局部开启的可见卡片
  <ul class="ae-list">内部列表保持默认 off</ul>
</article>
<!-- 或 <html data-ae-container="on"> 全局开启，再用 <section class="ae-card" data-ae-container="off"> 个别关闭 -->
```

带底色的按钮、开关、滑块、进度条与状态提示会透出环境色；给卡片加 `.ae-tint-peach` 可将主染色换成淡桃，其他可选色是 `.ae-tint-iris`、`.ae-tint-mist`、`.ae-tint-mint`。

## 可选的空间版与逐元素圆角

[对照常规与 Spatial 2D](showcase/index.html#spatial)。引入 `aether.css` 后，给单个组件加场景与姿态即可：

```html
<div class="ae-spatial-scene" data-ae-spatial="on" style="max-width:20rem;margin:2rem auto">
  <article class="ae-card ae-spatial-panel ae-tint-mist" data-ae-container="on" data-ae-pose="card" data-ae-radius="subtle">
    <h2 data-ae-depth="far">今日专注</h2>
    <label data-ae-depth="near" style="display:block">目标（分钟）
      <input class="ae-input" type="number" value="45" data-ae-radius="none">
    </label>
  </article>
</div>
```

`sidebar` 侧转、`card` 倾斜、`dock` 仰起。外层去掉 `data-ae-spatial` 或设为 `off` 恢复平面。呼吸浮动默认关闭，给外层加 `data-ae-breathe="on"` 开启；系统减少动效时静止。在 `<html data-ae-radius="subtle">` 设置全局小圆角（面板 / 控件 / 微型元素为 10 / 6 / 3 px）。在任意控件上单独设置 `data-ae-radius="default"` 保留原有轮廓，`subtle` 使用小圆角，`none` 使用直角。移除局部属性即可跟随全局；独立子控件和新增的菜单、通知、弹层也自动跟随。详见[局部开关示例](docs/components.md#局部圆角与-spatial-2d)。

## 监控图表与代码卡片

`Aether.chart(host, options)` 用内联 SVG 提供折线、面积、并排柱和 sparkline；序列可单独显隐，键盘或指针可查时点，完整数据表可展开。`Aether.codeCard(host, options)` 安全展示原始代码、行号和基础着色，提供剪贴板受限时的手动复制回退；`wrap: true/false` 可切换自动换行与横向滚动，保留行号和可滚动代码区。`Aether.confirm(options)` 提供危险操作确认对话框并返回 `Promise<boolean>`。`Aether.toast(message)` 用于短暂状态反馈。画廊代码弹层提供同一示例的实时换行切换。更新会先校验全部字段，类型错误时保留原渲染。数据用 `null` 表示缺测，且不需要联网或额外库。

双击[中文离线速用页](showcase/quickstart.html#charts)或[English offline quickstart](showcase/quickstart.en.html)。页面调用遵循 `defer` 脚本时机，外观使用蓝、玫、青、石墨主题色并支持全局/局部圆角。详见[图表参数与键盘操作](docs/components.md#图表-charts)和[代码卡片](docs/components.md#代码卡片-codecard)。

## 页面切换编排、跨页保留与排列方向

- **页面/路由切换编排**：Web `Aether.transition`（`mount` / `go` / `cancel` / `destroy` / `whenIdle`）与 Unity `AetherViewTransition`（`Mount` / `Go` / `Cancel` / `Destroy` / `Advance`）提供路由无关的编排原语：旧视图退出并等待 → 项目 `render` 挂载新视图 → 新视图进入；负责 latest-wins 取消、陈旧 render 丢弃、错误清理、焦点/滚动与减少动效。路由表、历史、URL 与数据加载仍由项目负责，库不接管既有组件动画、不新增可见容器表面或内阴影。JVM / Go / Python 暂无编排原语。
- **跨页保留 keep-alive**：Web 组件根节点加 `data-ae-keep-alive="稳定 key"`，Unity 用 `AetherElement.KeepAlive` / `KeepAliveKey`（可配 `AetherKeepAliveSlot` 占位）；切换时保留同一 DOM / VisualElement 实例、输入值、计时器与事件状态，恢复后清理过渡残留样式且不冻结宽高/定位，布局继续响应式。
- **排列方向 Orientation**：Web、JVM、Go、Python 和 Unity 统一支持默认横向、可切换竖向的排列方向——Web `data-ae-orientation="horizontal|vertical"`（Tabs 同步 `aria-orientation` 与上/下方向键，字段分组/操作组支持竖向堆叠），JVM / Go / Python / Unity 分别为 `Orientation` / `Orientation` / `Orientation` / `AetherOrientation`，配合 `AetherFieldGroup` 与 `AetherTabs`、`AetherRadioGroup` 覆盖 Tabs、选择控件组与字段分组；窄宽度下裁剪/折行不溢出。

使用说明与接入示例见[组件说明](docs/components.md)（含「页面/路由切换编排」「组件跨页保留 Keep-Alive」「排列方向 Orientation」章节）、[Web 包说明](platforms/web/README.md)、[Unity 包说明](platforms/unity/README.md)、[JVM 说明](platforms/jvm/README.md)、[Go 说明](platforms/go/README.md)与[Python 说明](platforms/python/README.md)；可运行示例为[页面切换](showcase/examples/page-transition.html)、[跨页保留](showcase/examples/keep-alive.html)与[排列方向](showcase/examples/orientation.html)。

## 仓库与文档

| 路径 | 内容 |
| --- | --- |
| [docs/cross-platform-design-foundation.md](docs/cross-platform-design-foundation.md) | 代码实现前确立的跨平台设计理念、共享语义、各端原生映射边界与一致性验收 |
| [foundations/tokens.json](foundations/tokens.json) | 平台无关设计值，包含颜色、尺寸、排版、阴影、材质和动效 |
| [docs/design-language.md](docs/design-language.md) | 视觉品牌与构图、Pure / Mist / Prism、材质选择与降级 |
| [docs/components.md](docs/components.md) | 组件用法、交互状态、键盘和无障碍规范 |
| [docs/architecture.md](docs/architecture.md) | 原生映射、验证、独立发版、首版确认与 Studio 只读版说明 |
| [docs/release-web-v0.2.0.md](docs/release-web-v0.2.0.md) | Web v0.2.0 发布说明：版本对应、新增内容、修复、已知限制、验证摘要与发行包内容 |
| [docs/release-unity-v0.1.1.md](docs/release-unity-v0.1.1.md) | Unity v0.1.1 发布说明：版本对应（`unity/v0.1.1` / `com.askaeth.aether-ui@0.1.1`）、UPM 安装、功能与组件清单、Unity Editor 11 个套件共 9869 项检查、要求与已知限制、发行包内容与许可证 |
| [docs/verification-web-v0.1.0.md](docs/verification-web-v0.1.0.md) | Web v0.1.0 首版确认门槛的逐项验证结论、环境与待确认事项（历史首版记录） |
| [platforms/web/dist/](platforms/web/dist/) | 首个参考实现的静态运行时：`aether.css`、`aether.js`、`aether-tokens.css`、`aether-palettes.css`、可选的 `aether-navigation.css` 与 `media/` 通用媒体组件（顶部均带 SPDX 版权头）；发行包仅取运行时、[组件目录](platforms/web/COMPONENTS.md)、使用说明、[更新日志](platforms/web/CHANGELOG.md)、许可证与 [NOTICE](NOTICE) |
| [platforms/web/README.md](platforms/web/README.md) | Web 发行包 `@askaeth/aether-ui@0.2.0` 的安装、加载顺序与静态复制用法；与静态发行包共用运行时且版本同步 |
| [platforms/web/COMPONENTS.md](platforms/web/COMPONENTS.md) | 随发行包分发的组件目录：中文通用名称、需求别名、CSS 类、`Aether.*` / `Aether.media` API 与最小用法 |
| [platforms/web/CHANGELOG.md](platforms/web/CHANGELOG.md) | Web 平台更新日志：按版本记录 0.1.0 至 0.2.0 的新增、变更、修复与说明；每次发版随静态发行包与 npm 包携带 |
| [platforms/jvm/README.md](platforms/jvm/README.md) | JVM / Java Swing 包说明（0.1.0）：`aether.ui` 源码包、token 映射、`ContainerMode` 容器表面开关（含 `AetherChart`、`AetherPathListEditor`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`；`AetherSkeleton` / `AetherSpinner` 不绘制容器外壳）与 `AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、基础、交互与内容组件（输入框、文本域、选择器、复选框、单选、滑块、进度条、提示条、标签页、菜单、数据表、代码卡片、图表、路径列表编辑器、空状态、统计卡、摘要、详情页头、内容面板、抽屉面板、加载骨架、加载指示器、对话框、轻提示）与共享排列方向 `Orientation`（`AetherTabs` / `AetherRadioGroup` / `AetherFieldGroup`，默认横向；暂无页面/路由切换编排与 keep-alive 原语）、无头验证（2361 项，覆盖内容表面组件、内容面板/抽屉/骨架/加载指示器、路径列表编辑器与排列方向）与已知差异（内容表面组件与内容面板为 Java2D 自绘文本与装饰，未实现 Web 的 SVG 占位与响应式字号，详情头封面图由宿主提供；抽屉为内联 Swing 面板而非原生 `JDialog`，不接管窗口层级/焦点陷阱；加载骨架/指示器为 Java2D 近似且不读取 `ContainerMode`） |
| [platforms/go/README.md](platforms/go/README.md) | Go 标准库零依赖包说明（0.1.0）：模块 `github.com/AskaEth/AetherUI/platforms/go`、包 `aetherui`，token/色卡/主题、表面解析、`ContainerMode` 容器表面开关（卡片、标签栏、顶栏/底栏/侧栏布局外壳、数据表、代码卡片、图表、空状态、统计卡、摘要、详情页头、内容面板、抽屉 `AetherDrawer`（容器表面组件）与路径列表编辑器；加载骨架/指示器不绘制容器外壳）、基于 `image/draw` 的绘制核心与控件集合（卡片、按钮、徽标、开关、标签、复选框、单选、滑块、进度条、提示条、标签页、输入框、文本域、选择器、菜单、数据表、代码卡片、图表、内容组件（空状态、统计卡、摘要、详情页头）、内容面板、抽屉面板、加载骨架、加载指示器、路径列表编辑器、顶栏/底栏/侧栏布局外壳、对话框、轻提示），`go vet` / `go test` 验证（tokens/表面/容器开关对齐与渲染断言，覆盖代码卡片、图表、内容组件、详情页头/内容面板/抽屉、加载骨架/指示器与路径编辑器）与共享排列方向 `Orientation`（`AetherTabs` / `AetherRadioGroup` / `AetherFieldGroup`，默认横向；暂无页面/路由切换编排与 keep-alive 原语）、已知限制（无事件循环与动画计时器、输入控件为绘制层、布局外壳子项为轻量项、菜单/表格/代码卡片/图表/内容组件/详情页头/内容面板/加载骨架/加载指示器/路径编辑器为即时绘制、抽屉为即时绘制面板（`OpenProgress` 由宿主推进，`Body` 为折行文本、不含内部滚动或子组件树）、位图字体仅 ASCII、无真实背景模糊） |
| [platforms/python/README.md](platforms/python/README.md) | Python 3 标准库零依赖包说明（0.1.0）：包 `aether_ui`，token/色卡/主题、表面解析、`ContainerMode` 容器表面开关（`GlassCard`、`AetherTabs` 标签栏、布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`、`AetherDrawer`、内容组件 `AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader`、`AetherContentPanel`、`AetherPathListEditor`、`AetherTable`、`AetherCodeCard` 与 `AetherChart` 的根/容器外壳；默认 `OFF`，局部覆盖优先；`AetherSkeleton` / `AetherSpinner` 为平面加载元素、不绘制容器外壳；`AetherMenu`、`AetherSelect` 下拉、`AetherDialog` 与 `AetherToast` 浮层及按钮/输入/开关/滑块/徽标/提示条等控件保持自身表面）、纯标准库 RGBA Canvas 绘制核心与内置 5×7 位图字体、基础组件（`GlassCard`、`AetherButton`、`AetherBadge`、`AetherSwitch`、`AetherLabel`）、交互控件（`AetherCheckbox`、`AetherRadio` / `AetherRadioGroup`、`AetherFieldGroup`、`AetherSlider`、`AetherProgress`、`AetherAlert`、`AetherTabs`）、高级输入与浮层（`AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherDialog`、`AetherToast`）、内容与路径（`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`（含 `ContentAlign`）、`AetherPathListEditor`）、数据展示（`AetherMenu`、`AetherTable`、`AetherCodeCard`、`AetherChart`）与布局/加载（`AetherTopbar`、`AetherBottombar`、`AetherSidebar`、`AetherDrawer`、`AetherSkeleton`、`AetherSpinner`），`unittest` 验证 140 项（tokens.json 对齐、渲染像素、各组件状态与局部覆盖、`ContainerMode`、浮层表面、排列方向/竖向 Tabs/分组与零第三方依赖检查）、支持共享排列方向 `Orientation`（`AetherTabs` / `AetherRadioGroup` / `AetherFieldGroup`，默认横向；暂无页面/路由切换编排与 keep-alive 原语）、`showcase` PNG 导出示例（含内容、数据展示、布局、抽屉与加载卡片）与已知限制（无事件循环与动画计时器、交互状态与过渡/定时进度由宿主驱动、位图字体仅 ASCII、无真实背景模糊与背景采样、`AetherContentPanel` 为即时绘制（不内嵌子组件树或点击事件，宿主通过 `action_bounds()` 命中操作按钮）、布局外壳与抽屉为轻量即时绘制（子项为轻量标签、抽屉正文为折行文本）、骨架与加载指示器为静态即时绘制、`Canvas` 不提供撤销/图层/文本选择/滚动/命中测试） |
| [platforms/qt/](platforms/qt/README.md) | Qt Quick 源码、原生画廊和测试，见 [Qt 0.1.0 发布说明](docs/release-qt-v0.1.0.md) |
| [platforms/unity/README.md](platforms/unity/README.md) | Unity 源码与 UPM 包说明（发行版 0.1.1，标签 `unity/v0.1.1`，UPM Git URL `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1` 或 Release 提供的 `com.askaeth.aether-ui-0.1.1.tgz`；发行包含 `Runtime/`、`README.md`、`CHANGELOG.md`、`LICENSE.md`、`NOTICE.md`）：UPM 包 `com.askaeth.aether-ui`（Unity 2022.3，命名空间 `Aether.UI`，对应 `language/v0.1.0`），零外部依赖；`Runtime/Core/` 提供 token、五套配对色卡、主题与局部覆盖、表面解析、圆角与动效，`Runtime/Components/` 提供 UI Toolkit 视觉基础与完整组件集（首批控件 `AetherCard`、`AetherButton`、`AetherBadge`、`AetherAlert`、`AetherSwitch`、`AetherCheckbox`、`AetherRadio` / `AetherRadioGroup`、`AetherFieldGroup`、`AetherOrientation`、`AetherSlider`、`AetherProgress`、`AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherTabs`、`AetherList` / `AetherListItem`；浮层 `AetherDialog`、`AetherDrawer`、`AetherToast` / `AetherToastRegion`、`AetherMenu`；布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`；加载 `AetherSkeleton`、`AetherSpinner`；数据展示 `AetherTable`、`AetherCodeCard`、`AetherChart`；内容表面 `AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`；路径 `AetherPathListEditor`、媒体 `AetherVideoPlayer`（含直播 UI 模式）、动态动效辅助 `AetherMotion`、页面/视图切换编排与 keep-alive `AetherViewTransition`（含 `AetherKeepAliveSlot` 与 `AetherElement.KeepAlive` / `KeepAliveKey`），含焦点 L 形高光、`ContainerMode` 与无障碍字段）；`Tests/Editor/` 在 Unity Editor 6000.7.1f1 上通过 11 个套件共 9869 项检查。已知限制（UI Toolkit 无真实 backdrop blur/背景采样、无 CSS 阴影与内阴影、无 UXML/USS 资源与 SVG 渲染器、无内置等宽字体与代码语法高亮、Chart 无指针 tooltip、无障碍读屏节点与系统偏好需宿主接入、`AetherVideoPlayer` 的 Unity 反射后端依赖宿主启用内置 `com.unity.modules.video`（不捆绑播放库）、直播无 DVR/直播边缘/无字幕轨道解析、Spatial 2D 与其余通用媒体组件（媒体列表等）尚未实现） |
| [tools/token-check/README.md](tools/token-check/README.md) | 跨平台令牌对齐校验工具（0.1.0）：Python 3 标准库只读脚本，读取 `foundations/tokens.json` 校验 Web / JVM / Go / Python 及五个开发预览的令牌文件，当前 1819 项全部通过（Web 474、JVM 323、Go 471、Python 546、预览端 5）；动态发现 `platforms/` 目录，Unity 和 Qt 目录暂无校验器，跳过并报告 |
| [studio/README.md](studio/README.md) | [Aether Studio 只读版](studio/index.html)说明：打开方式、四个视图、查看控制与只读边界 |
| [showcase/](showcase/) | 离线展示中心、组件总览、色卡预览、产品示例与[中英文快速上手页](showcase/quickstart.html)；用于 GitHub Pages 展示和组合验证，不进入发行包 |

单一仓库共享设计规范，各端独立实现、测试、发版，并声明对应的设计语言版本。当前交付 Web v0.2.0（标签 `web/v0.2.0`）、JVM / Java Swing 包 v0.1.0、Go 标准库零依赖包 v0.1.0、Python 3 标准库零依赖包 v0.1.0、Unity / C# UPM 包 v0.1.1（标签 `unity/v0.1.1`，`com.askaeth.aether-ui`，UI Toolkit 组件集、媒体播放器与动态动效辅助）、Qt Quick 源码包 v0.1.0（标签 `qt/v0.1.0`）、Aether Studio 只读版与 token-check 工具（9 个平台共 1819 项校验通过）。

Web 首版明确用户确认待完成。Aether Studio 已支持浏览画廊截图，编辑与导出仍在规划中。

### 平台规划

按独立组件库统计，共 16 套，已交付 6 套，5 套进入开发预览，5 套待开发。JavaFX 和已交付的 Java Swing 分开统计。Qt Quick 的三个桌面目标共用一套组件库。

| 状态 | 数量 | 组件库 |
| --- | ---: | --- |
| 已交付 | 6 | Web、Qt Quick、Java Swing、Go、Python、Unity |
| 开发预览 | 5 | [SwiftUI](platforms/apple/README.md)、[Jetpack Compose](platforms/android/README.md)、[WinUI 3](platforms/windows/README.md)、[Flutter](platforms/flutter/README.md)、[Rust / Iced](platforms/rust/README.md) |
| 规划中 | 1 | Unreal Engine 4/5 |
| 后续规划 | 4 | GTK 4、Godot、Avalonia、JavaFX |

[五端开发预览](docs/native-preview.md)中，SwiftUI、Compose、WinUI 3 各提供 16 个组件。Flutter 提供 66 个组件，可从「专注计划」的「更多」菜单打开[分类画廊](platforms/flutter/example/lib/gallery.dart)。查看[图表、布局、高级输入等十二组宽窄屏截图](https://askaeth.github.io/AetherUI/studio/#flutter)。Rust / Iced 也提供 66 个组件，已在 ARM64 Linux 的 Wayland 会话中验证 Vulkan 与软件渲染。查看 [Rust 画廊](https://askaeth.github.io/AetherUI/studio/#rust)与[接入说明](platforms/rust/README.md)。预览尚未发版，验证范围因平台而异。详见[各平台的设计映射与验证方向](docs/cross-platform-design-foundation.md#22-平台适配层)。

## 许可

[Apache License 2.0](LICENSE)（`Apache-2.0`）。版权与许可声明见 [NOTICE](NOTICE)。
