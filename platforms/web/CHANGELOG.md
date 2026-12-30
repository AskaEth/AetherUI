# Aether UI Web 更新日志

本文件记录 Aether UI Web 平台各发行版本的变更，最新版本在前。

- **版本对应**：以下所有 Web 版本均对应设计语言 `v0.1.0`（`language/v0.1.0`）。
- **标签与包名**：Web `X.Y.Z` 对应仓库标签 `web/vX.Y.Z`、静态发行包 `web/vX.Y.Z` 与 npm 包 `@askaeth/aether-ui@X.Y.Z`（例如 `0.2.0` ↔ `web/v0.2.0` ↔ `@askaeth/aether-ui@0.2.0`）。
- **发行包携带规则**：自本更新日志纳入发行包起，每次发版的 npm 包与静态发行包都必须包含本文件，不得遗漏。已发布的 `0.1.2_b` 历史资产不重打。
- 历史发布说明见 [Web 0.1.6 发布说明](https://github.com/AskaEth/AetherUI/releases/tag/web/v0.1.6)、[Web 0.1.5 发布说明](../../docs/release-web-v0.1.5.md)、[Web 0.1.4 发布说明](../../docs/release-web-v0.1.4.md)、[Web 0.1.3 发布说明](../../docs/release-web-v0.1.3.md)、[Web 0.1.2_b 发布说明](../../docs/release-web-v0.1.2_b.md)、[Web 0.1.2 发布说明](../../docs/release-web-v0.1.2.md)、[Web 0.1.1 发布说明](../../docs/release-web-v0.1.1.md) 与 [Web 0.1.0 首版确认验证记录](../../docs/verification-web-v0.1.0.md)。

## 未发布

- 新增 12 项[桌面操作与表单扩展](COMPONENTS.md#desktop-controls)，沿用 `aether.css`、`aether.js` 和 `Aether.enhance(scope)`。
- 画廊新增桌面控件分类。面包屑、折叠面板、颜色选择器和文件拖放区分别归入导航、布局和表单输入，合计 12 类、65 项。

## 0.2.0 — web/v0.2.0

2026-12-30 · 设计语言 `language/v0.1.0` · [发布说明与下载](https://github.com/AskaEth/AetherUI/releases/tag/web/v0.2.0)

- Web 新增 `.ae-enter-stagger` 分组入场和可选的 `aether-navigation.css`。同源多页站点可使用浏览器原生跨文档过渡。开启减少动态效果后跳过动画。
- 组件画廊切换分类时先淡出旧内容，再分批显示新卡片。固定滚动条占位和导航项宽度，窄屏分类菜单悬浮展开。Tabs 在同一动画周期内依次退出与进入。
- 新增 Tooltip、Popover、ComboBox、MultiSelect、InputNumber、DatePicker、TimePicker 与 Pagination。通过 `Aether.enhance(scope)` 初始化动态插入的控件。
- Sidebar 增加分组标题、导航项、选中状态、计数、键盘导航、可选的桌面折叠按钮与窄屏折叠。组件画廊按分类挂载，搜索结果分页，视频脚本按需加载。
- 组件页的侧栏与其他页面控件跟随全局圆角。切换分类及刷新时，保留当前标签页的圆角与容器表面设置。
- 升级时请一并替换 `aether.css` 和 `aether.js`。需要跨文档过渡的页面再引入 `aether-navigation.css`。静态包包含 19 个文件，npm 压缩包包含 20 个文件，两者共用 14 个运行时文件。

## 0.1.6 — web/v0.1.6

2026-12-30 · 设计语言 `language/v0.1.0` · [发布说明与下载](https://github.com/AskaEth/AetherUI/releases/tag/web/v0.1.6)

- 用 `Aether.transition.mount` 编排页面退出、渲染和进入。连续导航时保留最后一次请求。用 `data-ae-keep-alive` 标记播放器等需要保留的节点。取消切换会恢复节点及其原有样式，销毁时会释放缓存。
- 标签页和选择组支持 `data-ae-orientation="vertical"`。纵向标签页可用上、下方向键导航。
- 视频播放器在桌面端空闲时默认等待 1 秒再隐藏控件。触屏轻点画面可以切换控件显隐。窄容器会把次要操作折叠到“更多”菜单，键盘移动焦点时菜单会滚动到当前选项。
- 可选的 `danmakuInput` 接收弹幕文本。宿主通过 `onDanmaku` 或 `aether:video:danmaku` 事件处理发送和展示。

## 0.1.5 — web/v0.1.5

对应设计语言 `v0.1.0`；JVM / Java Swing、Go、Python、Unity 与 tools 版本保持 `0.1.0`。本次汇总 `web/v0.1.4` 以来的通用视频播放器与 Live UI 支持、统一动态动效层、Unity 0.1.0 平台交付与登记及文档同步（M156–M167），发行包运行时文件由 11 个增至 13 个。

### 新增

- 通用视频播放器组件（M164–M165）：新增自包含的 `media/video.css` 与 `media/video.js`，注册 `Aether.media.mountVideoPlayer(host, options)`。组件生成 `.ae-card.ae-video-player` 根节点与原生 `<video>`，内建磨砂玻璃控制栏（播放 / 暂停、中央大播放按钮、可选标题、等待加载与错误层）、三层进度轨道（已播放主色 `--played`、分段缓冲 `--buffered`、低对比连续底轨）、时间显示、音量 / 静音滑块、倍速玻璃菜单（0.5 / 0.75 / 1 / 1.25 / 1.5 / 2，`Esc` 或点击外部关闭）、有 `tracks` 时的单轨字幕开关与自绘玻璃字幕层、全屏、支持时的画中画、`autoHide` 自动隐藏（默认约 2600ms）、键盘快捷键（`Space`/`K`、`←`/`→`、`↑`/`↓`、`M`、`F`、`Home`/`End`、`Esc`）、等待指示、错误提示与重试按钮；控制器提供 `root`、`video`、`play`、`pause`、`toggle`、`seek`、`seekBy`、`setVolume`、`setMuted`、`toggleMute`、`setPlaybackRate`、`requestFullscreen`、`exitFullscreen`、`toggleFullscreen`、`requestPictureInPicture`、`setSource`、`retry`、`getSnapshot`、`subscribe`、`destroy`。仅需 `aether.css` + `aether.js` + `video.css` + `video.js`，不依赖 `player.js`，遵循主题、色卡、圆角、表面 / 透明度与 `data-ae-container`、减少动效 / 透明度、高对比与强制颜色降级；`surface: 'none'` 可局部关闭自身卡片表面。离线演示提供 WebM（VP9 + Opus）与 MP4（H.264 Constrained Baseline + AAC-LC、`yuv420p`、`+faststart`）双源回退，浏览器按 `type` 与顺序自动选择，仅在全部来源失败或最终 media error 时显示错误层；错误层与「重试」按钮使用顺时针刷新箭头图标。组件总览新增视频播放器卡片，源码仓库新增 `showcase/examples/video-player.html` 示例页。
- 视频播放器 Live UI 支持（M167）：仅基于原生 `<video>` 补齐直播界面，不捆绑 HLS / DASH / DRM 或任何播放库。不传 `live` 时（`'auto'`）按 `duration` 非有限值 / `Infinity` 或 `srcObject` 判定直播，`live: true | false` 与 `controller.setLiveMode(mode)` 可强制开关；新增 `srcObject` 选项、`setSourceObject(stream)` 与 `setSource()` 切换普通来源时清理 `srcObject`。舞台左上角新增玻璃 LIVE 徽标按钮（`data-ae-slot="live"`，`liveLabel` 默认 `LIVE`，落后时显示「回到直播 · Ns」），点击或 `jumpToLive()` 回到直播边缘并恢复播放；总时长位置显示直播标签；有 `seekable` DVR 窗口时进度条启用 `min=seekableStart` / `max=seekableEnd`，缓冲区间按直播窗口映射并可拖动回看，无 DVR 时禁用进度条并降级为直播指示；直播中倍速按钮禁用并说明。新增 `liveLabel`、`liveEdgeTolerance`（默认约 1 秒）选项、`onLiveStateChange` 回调与快照字段 `isLive`、`liveEdge`、`seekableStart`、`seekableEnd`、`behindLive`、`atLiveEdge`（保留既有字段），控制器新增只读 `liveMode` / `isLive` 与 `setSourceObject`、`setLiveMode`、`jumpToLive`；`durationchange`、`loadedmetadata`、`emptied`、`progress`、`timeupdate`、`seeking`、`seeked`、`play`、`pause`、`waiting` 等事件刷新直播状态并在 `destroy()` 清理。LIVE 徽标沿用 Aether 玻璃、圆角、L 形焦点高光与高对比 / 强制颜色 / 减少透明度降级，`prefers-reduced-motion`、高对比与强制颜色下圆点无脉冲。组件总览视频卡片新增「Live UI」开关（`ae-switch`，`role="switch"` 与 `aria-checked`），离线 `file://` 可切换该卡片的 Live UI 与点播 UI（保持静音、不自动播放、不刷新页面、不影响其他卡片、320px 无横向溢出）；`showcase/examples/video-player.html` 新增「直播 UI」预览下拉与状态行。点播模式下的时间、进度、倍速与键盘行为保持原样。
- 统一动态动效层（M156）：`foundations/tokens.json` 新增 `motion.dynamic` 设计值，`aether-tokens.css` 提供 `--ae-motion-enter-duration`、`--ae-motion-exit-duration`、`--ae-motion-enter-ease`、`--ae-motion-exit-ease`、`--ae-motion-rise` 与 `--ae-motion-scale`；`aether.css` 新增 opt-in 工具类 `.ae-enter-fade` / `.ae-enter-rise` / `.ae-enter-scale` 与 `.ae-exit-fade` / `.ae-exit-rise` / `.ae-exit-scale`；`aether.js` 新增 `Aether.motion.enter` / `exit` / `remove`（返回 `Promise<void>`，基于 WAAPI，支持 `fade` / `rise` / `scale` / `collapse` 变体与 `duration` / `easing` / `delay` / `distance` / `scale` 选项）。进入约 220ms 先快后慢、退出约 140ms 先慢后快，位移约 8px、缩放约 0.96；只作用于被加类或被传入的元素自身，不选择后代，不自动接入或改写 Dialog、Toast、Drawer、Tabs、PathListEditor、Chart、Skeleton / Spinner 等既有动画与关键帧；`prefers-reduced-motion: reduce` 下时长归零、立即完成并保留最终可见性，重复调用会取消并接续当前状态。
- Unity 0.1.0 平台交付与登记（M157–M163）：新增 `platforms/unity/` UPM 包 `com.askaeth.aether-ui`（Unity 2022.3，零外部依赖，命名空间 `Aether.UI`，对应 `language/v0.1.0`）：`Runtime/Core/` 提供 token、五套配对色卡（260 色值）、主题与局部覆盖、表面解析、圆角与动效；`Runtime/Components/` 提供 UI Toolkit 视觉基础与完整组件集（首批控件、浮层、布局外壳、加载、数据展示、内容表面与路径 `AetherPathListEditor`，含 L 形焦点高光、`ContainerMode` 与无障碍字段）；经 `tools/verify-unity.sh` 在 Tuanjie 2022.3 批处理验证 8 个套件共 7966 checks 通过（Core 4422 + Components 958 + Overlays 714 + Layout 184 + Loading 187 + Data 569 + Content 580 + Path 352）。同步登记 Unity 与 Unreal Engine 4/5 后，当前平台状态为 5 / 10 已实现（Web / JVM / Go / Python / Unity），Apple / Android / Windows / Flutter / Unreal Engine 4/5 为五个规划平台、未开发；`tools/token-check` 仍校验 Web 474 + JVM 323 + Go 471 + Python 546 = 1814 项全部通过，Unity 目录暂无校验器、动态跳过并报告。

### 变更

- 全局 Aether 玻璃滚动条（0.1.4 起随发行包提供，0.1.5 继续保持）：页面根滚动条与全部 Aether 滚动容器统一为透明轨道配圆角胶囊半透明柔色 thumb，WebKit/Chromium 使用 `::-webkit-scrollbar` 伪元素、Firefox 使用 `scrollbar-width` / `scrollbar-color` 回退；thumb 随主题、五套色卡与圆角档位自适应，并在 `data-ae-transparency="reduced"` / 减少透明度、高对比与强制颜色下回退；新增可选工具类 `.ae-scroll`（`overflow: auto`、`overscroll-behavior: contain` 与 `scrollbar-gutter: stable`）。
- 滚动条按需显隐与大圆角轨道内缩（0.1.4 起随发行包提供，0.1.5 继续保持）：滚动条默认隐藏并保留滚动槽位，触发滚动时 0.3s 渐显（`--ae-scrollbar-fade`）、停止后暂留 1s（`--ae-scrollbar-hold`）再 0.3s 渐隐；大圆角容器内轨道两端按 `--ae-scrollbar-track-inset` 安全内缩，避免 thumb 在顶部 / 底部被容器圆角裁切；组件总览的「滚动条 Scrollbar」示例（纵向 `.ae-scroll` 与横向 `.ae-data-scroll`）保留在展示中心。
- 文档 / Studio / 首页同步（M156–M167）：`docs/design-language.md`、`docs/components.md`、`docs/cross-platform-design-foundation.md`、`docs/architecture.md`、`platforms/web/README.md`、`platforms/web/COMPONENTS.md`、双语 README、根首页 `index.html`、展示中心与 `studio/` 同步动态动效层、视频播放器与 Live UI、Unity 0.1.0 平台状态（5 / 10 已实现、Unity 7966 checks）以及仓库标签说明（加入 `web/v0.1.4`，注明 `web/v0.1.5` 将在发布时创建）。
- 发行包文件由 11 个运行时增加到 13 个：新增 `media/video.css` 与 `media/video.js`；当前 npm 白名单 19 项（含 `package.json`），静态发行包 18 个文件（0.1.4 归档为 17 项 / 16 个文件）。
- 当前 Web 版本引用统一更新为 `0.1.5` / `web/v0.1.5` / `@askaeth/aether-ui@0.1.5`，包括 `platforms/web/package.json`（`version` 与 `description`）、`platforms/web/dist/` 下全部 13 个 CSS/JS 文件的 SPDX 版权头（`Aether UI · Web 0.1.5`）、发行包说明与组件目录、架构 / 组件 / 跨平台文档、双语 README、根首页 `index.html`、展示中心、色卡页、示例与 Studio 的当前版本标注与链接；设计语言 `0.1.0`、JVM / Go / Python / Unity / tools `0.1.0` 与 `foundations/tokens.json` 版本未改。

### 修复

- 视频播放器字幕开关类名与视频焦点高光（M164）：修正字幕按钮切换的类名；原生 `<video>` 经键盘聚焦时在舞台左下角绘制 Aether L 形焦点高光（鼠标点击不显示），高对比 / 强制颜色下改用可见系统轮廓。
- 演示媒体编解码兼容与重试图标（M165）：离线演示新增 WebM（VP9 + Opus）与 MP4（H.264 Constrained Baseline、`yuv420p`、`+faststart`）双源，单源失败时不提前弹出错误层；错误层与重试按钮图标改为顺时针重试箭头。
- 动态动效重复调用时保留退出终态（M156）。

### 说明

- 从 0.1.4 升级：运行时 API、文件结构与加载方式向后兼容，无共享设计语言版本变更；`media/video.css` 与 `media/video.js` 为可选新增运行时（含基于原生 `<video>` 的 Live UI，不捆绑 HLS/DASH 或播放库），仅在页面显式加载时生效；`motion.dynamic` token、`.ae-enter-*` / `.ae-exit-*` 工具类与 `Aether.motion` 为纯 opt-in，不自动改动既有动画。如同时复制静态文件，请整套切换到 `0.1.5`，避免混用不同版本的 CSS 与脚本。
- 已知限制：Web 首版明确用户确认仍未见记录；Aether Studio 仍为只读阶段，编辑、导出、对比度编辑与平台预览属于后续规划；Apple、Android、Windows、Flutter、Unreal Engine 4/5 平台仍为规划中、未开发（Unity 0.1.0 已交付，Spatial 2D 与通用媒体组件尚未实现）；视频格式取决于浏览器原生 `<video>` 支持，不内置 HLS/DASH 或 DRM，也不捆绑任何播放库；Live UI 仅基于原生 `<video>` 的 `duration` / `seekable` 与 `srcObject`（原生 HLS、MediaStream/WebRTC/captureStream 等），`live: true` 在普通点播文件上仅模拟直播界面并将 `seekable` 窗口视为 DVR，无 `seekable` 的直播源没有 DVR 回看；字幕仅单轨开关与自绘字幕层，不内置多语言切换 UI；全屏与画中画取决于浏览器能力与权限（失败返回 `false`）；`file://` 下浏览器会拦截本地 `<track src>` 加载并输出控制台安全提示，离线字幕请使用 `data:` 或 Blob URL；错误态重试依赖来源恢复可用；媒体组件不内置音频资源、流媒体服务或歌词抓取，`mountTransport` 不负责固定定位与安全区；Firefox 中滚动条显隐为即时切换；展示页、canonical examples、异步歌词示例与 Studio 仅保留在源码仓库，不随发行包分发。
- 发行包携带：npm 包 19 项（含 `package.json`）、静态发行包 18 个文件，均包含本 `CHANGELOG.md`；`dist/` 下全部 13 个 CSS/JS 文件带 `Aether UI · Web 0.1.5` 版权头。已发布的 `0.1.2_b` 历史资产不重打。

## 0.1.4 — web/v0.1.4

对应设计语言 `v0.1.0`；JVM / Java Swing、Go、Python 与 tools 版本保持 `0.1.0`。本次汇总 `web/v0.1.3` 以来的全局 Aether 玻璃滚动条、滚动条按需显隐动画与大圆角容器防裁切（M152–M154）。

### 新增

- 全局 Aether 玻璃滚动条（M152）：页面根滚动条与所有 Aether 滚动容器（`.ae-sidebar`、`.ae-dialog`、`.ae-drawer-body`、`.ae-menu`、`.ae-tabs [role="tablist"]`、`.ae-data-scroll`（含图表与代码卡片横向滚动区）、`.ae-media-list-list`、`.ae-timed-text-view` 与 `.ae-textarea`）统一为透明轨道配圆角胶囊半透明柔色 thumb，无可见描边与内阴影。thumb 常态、悬停与激活颜色由 `--ae-primary` 与当前主题/色卡混色得到，随五套色卡与明暗主题自适应，悬停与激活时加深并略微加宽；`data-ae-radius="subtle"` 收至 3px 圆角，`none` 改为直角。WebKit/Chromium 使用 `::-webkit-scrollbar`、`::-webkit-scrollbar-track`、`::-webkit-scrollbar-thumb` 与 `::-webkit-scrollbar-corner` 伪元素；Firefox 在 `@supports not selector(::-webkit-scrollbar)` 中回退为标准 `scrollbar-width: thin` 与 `scrollbar-color`。`data-ae-transparency="reduced"` / `prefers-reduced-transparency: reduce` 提高 thumb 不透明度，`prefers-contrast: more` 提升对比，`forced-colors: active` 使用系统 `ButtonText` / `Highlight` / `Canvas` 颜色并始终显示系统滚动条；缺少 `color-mix` 时回退为明暗主题对应的半透明实色。设计值可通过 `--ae-scrollbar-size`、`--ae-scrollbar-radius`、`--ae-scrollbar-track`、`--ae-scrollbar-thumb`、`--ae-scrollbar-thumb-hover`、`--ae-scrollbar-thumb-active` 等根级变量修改。新增可选工具类 `.ae-scroll`（`overflow: auto`、`overscroll-behavior: contain` 与 `scrollbar-gutter: stable`）供自定义滚动区预留滚动槽位。
- 滚动条按需显隐（M154）：滚动条默认隐藏且始终保留滚动槽位（不产生布局跳动）。`aether.js` 在捕获阶段监听页面根（`html`）与所有滚动容器的 `scroll` 事件，切换 `data-ae-scrollbar="visible"` / `"idle"`：触发滚动时 0.3s（`--ae-scrollbar-fade`）渐显，停止后暂留 1s（`--ae-scrollbar-hold`）再用 0.3s 渐隐；拖拽 thumb、键盘滚动与程序滚动均触发同一流程。WebKit/Chromium 通过宿主元素过渡已注册的 `@property --ae-scrollbar-visibility` 并在 thumb 的 `color-mix` 中调制透明度来重绘伪元素；`prefers-reduced-motion: reduce` 将显隐时长置为 0ms（即时显隐，仍保留 1s 停留），`forced-colors` 始终显示系统滚动条不参与自动隐藏，Firefox 使用标准属性以即时切换回退（无渐显渐隐动画）。
- 大圆角防裁切（M154）：`::-webkit-scrollbar-track` 使用 `margin: var(--ae-scrollbar-track-inset)` 让轨道两端安全内缩，避免 thumb 在顶部 / 底部极端位置被大圆角容器裁切。面板容器继承 `--ae-scrollbar-panel-inset`（大圆角 14px、全局 `subtle` 4px、`none` 0），`.ae-menu`、`.ae-tabs [role="tablist"]` 与 `.ae-textarea` 使用 `--ae-scrollbar-control-inset`（4px）；局部 `data-ae-radius` 切换内缩量，全局与局部 3×3 圆角矩阵独立生效。恢复局部 `data-ae-radius="default"` 时 thumb 圆角与轨道内缩回到默认值。
- 组件总览与首页标签（M153）：展示中心组件画廊（`showcase/gallery/gallery.js` / `gallery.css`）新增「滚动条 Scrollbar」示例，包含纵向 `.ae-scroll` 与横向 `.ae-data-scroll` 演示及显隐、内缩说明；根首页 `index.html` 布局与导航组件概览新增「滚动条 / 滚动容器」标签。

### 变更

- 文档同步（M152–M154）：`docs/design-language.md`、`docs/components.md`、`platforms/web/README.md` 与 `platforms/web/COMPONENTS.md` 补充全局滚动条外观、五套色卡与明暗 / 圆角自适应、无障碍与降级回退、按需显隐时序、大圆角轨道内缩、可覆盖变量与 `.ae-scroll` 工具类说明；`platforms/web/dist/aether-tokens.css` 新增滚动条设计变量。
- 当前 Web 版本引用统一更新为 `0.1.4` / `web/v0.1.4` / `@askaeth/aether-ui@0.1.4`，包括 `platforms/web/package.json`（`version` 与 `description`）、`platforms/web/dist/` 下全部 11 个 CSS/JS 文件的 SPDX 版权头（`Aether UI · Web 0.1.4`）、发行包说明与组件目录、架构 / 组件 / 跨平台文档、双语 README、根首页 `index.html`、展示中心、色卡页、示例与 Studio 的当前版本标注与链接；设计语言 `0.1.0`、JVM / Go / Python / tools `0.1.0` 与 `foundations/tokens.json` 版本未改。

### 修复

- 局部 `data-ae-radius="default"` 时滚动条 thumb 圆角与轨道内缩未恢复默认值，现按全局与局部 3×3 圆角矩阵独立解析（M154）。

### 说明

- 从 0.1.3 升级：运行时 API、文件结构与加载方式向后兼容，无共享设计语言变更；视觉与交互变化集中在全局 Aether 玻璃滚动条外观与滚动时按需显隐。如同时复制静态文件，请整套切换到 `0.1.4`，避免混用不同版本的 CSS 与脚本。
- 已知限制：Web 首版明确用户确认仍未见记录；Aether Studio 仍为只读阶段，编辑、导出、对比度编辑与平台预览属于后续规划；Apple、Android、Windows、Flutter 等平台仍为规划中、未开发；媒体组件不内置音频资源、流媒体服务或歌词抓取，`mountTransport` 不负责固定定位与安全区；Firefox 中滚动条显隐为即时切换；展示页、canonical examples、异步歌词示例与 Studio 仅保留在源码仓库，不随发行包分发。
- 发行包携带：npm 包 17 项（含 `package.json`）、静态发行包 16 个文件，均包含本 `CHANGELOG.md`；`dist/` 下全部 11 个 CSS/JS 文件带 `Aether UI · Web 0.1.4` 版权头。已发布的 `0.1.2_b` 历史资产不重打。

## 0.1.3 — web/v0.1.3

对应设计语言 `v0.1.0`；JVM / Java Swing、Go、Python 与 tools 版本保持 `0.1.0`。本次汇总 `web/v0.1.2_b` 以来的 Web 运行时修复、交互过渡审计与文档/Studio 同步，并记录仓库同期的跨平台进展。

### 新增

- Transport 嵌入式表面选项 `surface: 'card' | 'none'`：`'none'` 在生成的 `.ae-card.ae-transport` 根节点本地设置 `data-ae-container="off"` 并附加 `ae-transport-surface-none`，即使根级开启 `data-ae-container="on"` 也关闭自身容器背景、背景模糊与阴影，保留内部控制填充、进度轨道、焦点高光与无障碍状态；`full`、`mini`、`dock` 均支持。新增 `showcase/examples/dock-bar.html` / `dock-bar.css` / `dock-bar.js` 停靠底栏示例。
- `dock` 变体 `sound` 槽稳定列结构与子槽位：静音按钮 `mute`、音量滑块 `volume`、百分比 `volume-value` 与队列按钮 `queue`（提供 `onOpenQueue` 时位于 `sound` 第 4 列）；静音 `auto`、音量滑块 `minmax(0, 1fr)`、百分比与队列 `auto`，所有子项 `min-width: 0` 且滑块 `width: 100%`，任意宽度保持同一水平基线、不换行不溢出。
- Transport 进度与音量滑块三层轨道：已播放主色 `--ae-primary` → 已缓冲分段 `--buffered` / `--ae-buffer-ink` → 低对比连续底轨 `--ae-transport-base`（支持 `color-mix` 时 `--ae-line` 24% 透明混合，否则回退 `--ae-border`，深浅色自动适配）；零缓冲、分段缓冲与 100% 缓冲时未缓冲区始终保留连续底轨，三层可区分；`prefers-contrast: more` 将底轨加深至 48%，`forced-colors` 下已播放 / 已缓冲 / 底轨依次使用系统色 `Highlight` / `ButtonText` / `GrayText`。
- 范围滑块（含 Transport 进度与音量滑块）键盘焦点改为拇指左下角 L 形高光，按填充明暗自适应；鼠标点击聚焦不显示。

### 变更

- 四端（Web / JVM / Go / Python）焦点高光重做：键盘焦点统一为左下角 L 形半边长高光（左边缘下半 50% + 底边缘左半 50%，向中点渐隐），取消虚线、整圈焦点环与四边阴影；非填充控件用 primary 主色，非法输入改用 danger，填充 primary/danger 的主色按钮与选中/开启的开关、复选框、单选等按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光（约 55%）；非交互容器不绘制焦点框，高对比与强制颜色改用清晰系统实线轮廓。
- Web 焦点与状态过渡细节（M127–M128、M132、M139–M140、M148–M149）：焦点高光以 `background-size` 等平滑渐显并去除点击底边闪现；按钮焦点 L 高光移至按钮外侧；非法输入焦点高光改用 danger；填充控件焦点高光按填充对比自适应；`a.ae-card` 在高对比下保留清晰焦点轮廓；核心控件、媒体列表、timed-text 与 Transport 的状态变化改用 `background-color` 等可动画属性并统一缓动；展示中心与色卡页焦点样式对齐 L 高光。
- Spatial 2D（M144）：面板姿态改用 2D 仿射矩阵（侧栏水平压缩加轻微斜切、摘要卡向横纵轴倾斜、dock 纵向压缩）替代 `perspective` 与 `preserve-3d`，由浏览器按设备像素抗锯齿，消除斜边与圆角台阶；近层与远层改用 `data-ae-depth` 的 2D 位移（`near` 16、`far` 4 个逻辑单位沿姿态方向平移）保留视差；按面板姿态限定覆盖变量，展开菜单仍抬高堆叠层级；缺少 `translate` 属性或 `:has()` 时回退平面。
- 核心 / 媒体 / showcase 过渡审计（M148–M150）：`showcase/examples/canonical.css`、`flow.css`、`monitoring.css`、`music-streaming/demo.css`、`gallery/gallery.css`、`home.css`、`palettes/palettes.html` 与中英文快速上手页统一 hover / click / focus 过渡，并避免无关偏好变更时重放主题图标动画。
- 首页跨平台文案（M147）：`index.html` 刷新跨平台状态与入口说明，版本徽标、Release / 标签链接与本地发布说明链接同步为 0.1.3。
- 文档与 Studio 同步（M136–M139、M145–M146）：`docs/design-language.md`、`docs/components.md`、`docs/cross-platform-design-foundation.md`、`platforms/web/README.md`、`platforms/web/COMPONENTS.md`、双语 README、`index.html` 与 Studio 同步焦点高光规则、容器开关、Transport 变体与平台验证计数（JVM 2317 checks、Python 133 tests、token-check 1814 项）。
- 当前 Web 版本引用统一更新为 `0.1.3` / `web/v0.1.3` / `@askaeth/aether-ui@0.1.3`，包括 `platforms/web/package.json`（`version` 与 `description`）、`platforms/web/dist/` 下全部 11 个 CSS/JS 文件的 SPDX 版权头（`Aether UI · Web 0.1.3`）、发行包说明与组件目录、架构/组件/跨平台文档、双语 README、根首页 `index.html`、展示中心、色卡页与 Studio 的当前版本标注与链接；历史发布说明与旧更新日志章节保持原样，设计语言 `0.1.0`、JVM / Go / Python / tools `0.1.0` 与 `foundations/tokens.json` 版本未改。
- 仓库同期跨平台进展（不进入 Web 发行包）：JVM / Java Swing 0.1.0 headless 验证 2317 项、Go 1.27 标准库零依赖包 0.1.0（`go vet` / `go test` 通过）与 Python 3 标准库零依赖包 0.1.0（`unittest` 133 tests 通过）补齐内容组件、内容面板、抽屉、骨架 / 加载指示器、布局外壳、数据展示与路径列表编辑器；四端同步焦点高光与容器表面开关语义；`tools/token-check/check.py` 覆盖 Web 474 + JVM 323 + Go 471 + Python 546 = 1814 项全部通过。

### 修复

- FB-16：`dock` 变体 Transport `sound` 槽在窄容器与提供队列按钮时出现换行、挤压或溢出；改为稳定列结构 grid，子槽位 `mute` / `volume` / `volume-value` / `queue` 保持单行同一基线；≤759px 时 sound 列保留 190–230px，≤559px 时 sound 整行显示，不挤压进度与控制区。
- FB-17：Transport 进度与音量轨道在零缓冲、分段缓冲或 100% 缓冲时缺少连续底轨，出现断线或漂浮条；新增 `--ae-transport-base` 三层轨道底轨。
- 范围滑块原先以整条轨道虚线表示焦点，现改为拇指左下角 L 形高光（M127）。
- Spatial 2D 3D 透视合成层导致斜边与圆角按 1× CSS 像素光栅化后放大产生锯齿，现改用 2D 仿射姿态恢复抗锯齿（M144）；姿态覆盖变量限定到对应面板，避免跨姿态泄漏。
- 焦点高光状态切换生硬及点击时底边闪现（M148）；按钮焦点 L 高光位于按钮内部、状态过渡不统一（M149）；展示中心主题图标在无关偏好变更时重放动画（M150）。

### 说明

- 从 0.1.2_b 升级：运行时 API、文件结构与加载方式向后兼容，无共享设计语言变更；键盘焦点高光外观按新共享规则变化（左下角 L 形高光），原有虚线 / 整圈焦点环移除；如同时复制静态文件，请整套切换到 `0.1.3`，避免混用不同版本的 CSS 与脚本。
- 已知限制：Web 首版明确用户确认仍未见记录；Aether Studio 仍为只读阶段，编辑、导出、对比度编辑与平台预览属于后续规划；Apple、Android、Windows、Flutter 等平台仍为规划中、未开发；媒体组件不内置音频资源、流媒体服务或歌词抓取，`mountTransport` 不负责固定定位与安全区；展示页、canonical examples、异步歌词示例与 Studio 仅保留在源码仓库，不随发行包分发。
- 发行包携带：npm 包 17 项（含 `package.json`）、静态发行包 16 个文件，均包含本 `CHANGELOG.md`；`dist/` 下全部 11 个 CSS/JS 文件带 `Aether UI · Web 0.1.3` 版权头。已发布的 `0.1.2_b` 历史资产不重打。

## 0.1.2_b — web/v0.1.2_b

预发布修订版本，对应设计语言 `v0.1.0`；JVM / Java Swing 基础包、Go 核心包与 tools 版本保持 `0.1.0`。

### 新增

- 容器表面开关 `data-ae-container`（默认 `off`）：`<html data-ae-container="on">` 可全局启用；单个容器元素可用 `"on"` / `"off"` 局部覆盖，且只作用于命中容器类或角色的元素自身，不从普通祖先继承。
- 受影响容器包括 `.ae-card`、`.ae-content-panel`、`.ae-topbar`、`.ae-bottombar`、`.ae-sidebar`、`.ae-stat`、`.ae-list`、`.ae-path-editor`、`.ae-empty-state`、`.ae-detail-header`、`.ae-summary`、`.ae-table` 与 `.ae-tabs [role="tablist"]`；`.ae-table` 的表头与行填充同步透明，空间版 `.ae-spatial-panel.ae-card` 的背景伪元素也同步透明。
- 展示中心 `showcase/index.html` 与色卡页 `showcase/palettes/palettes.html` 增加「容器表面」开关；展示中心支持 `?container=on` 预置，复制的示例代码与生成的 HTML 片段同步写入 `data-ae-container` 状态。
- 文档补充 `data-ae-container` 的默认值、受影响容器、浮层/控件例外、局部覆盖与不继承语义以及最小标记示例，涉及 `README.md`、`README.en.md`、`docs/components.md`、`docs/design-language.md`、`platforms/web/README.md` 与 `platforms/web/COMPONENTS.md`。

### 变更

- 容器型组件默认不再绘制背景、渐变、背景模糊与阴影；需要可见容器外壳的页面应在根级或单个容器上设置 `data-ae-container="on"`。
- 展示中心示例页与 `showcase/index.html` 为原有卡片、顶栏、侧栏与示例入口补充 `data-ae-container="on"`，保持既有外观；`showcase/quickstart.html` 与 `showcase/quickstart.en.html` 补充容器表面说明与示例。
- 当前 Web 版本引用统一更新为 `0.1.2_b` / `web/v0.1.2_b` / `@askaeth/aether-ui@0.1.2_b`，包括 `platforms/web/package.json`（`version` 与 `description`）与 `platforms/web/dist/` 下全部 11 个 CSS/JS 文件的 SPDX 版权头（`Aether UI · Web 0.1.2_b`）。
- 仓库同期包含 JVM 高级控件、Go 交互控件扩展与 `tools/token-check/check.py` 的 Go 平台校验器（Web 474、JVM 323、Go 450，共 1247 项通过）；这些属于各自平台的交付，不进入 Web 发行包，Web 运行时变更仅涉及 `platforms/web/dist/aether.css` 的容器表面开关。

### 修复

- 无独立修复项；本次运行时变更集中在容器表面开关及对应示例/文档适配。

### 说明

- 按钮、输入框、选择框、开关、复选框、单选、滑块、徽标、提示条等控件，以及 `.ae-menu`、`.ae-dialog`、`.ae-toast` 浮层保持自身表面，不受容器开关影响。
- 容器开关只决定是否绘制容器外壳，不改变 `data-ae-surface`、`data-ae-transparency`、`data-ae-radius` 与色卡的取值、优先级和回退；减少透明度、高对比与强制颜色回退保持不变，关闭表面的容器仍保留 `:focus-visible` 焦点阴影。
- 已知限制：Web 首版明确用户确认仍未见记录；Aether Studio 仍为只读阶段；Apple、Android、Windows、Flutter 等平台仍为规划中；媒体组件不内置音频资源或歌词抓取；展示页、canonical examples、异步歌词示例与 Studio 仅保留在源码仓库，不随发行包分发。
- 0.1.2_b 原始已发布资产按当时白名单不含本更新日志（npm 包 16 项、静态发行包 15 个文件）；自本更新日志纳入白名单起，当前源码的后续打包均携带 `CHANGELOG.md`。

## 0.1.2 — web/v0.1.2

补丁版本发布，对应设计语言 `v0.1.0`；JVM / Java Swing 基础包、Go 核心包与 tools 版本保持 `0.1.0`。

### 新增

- 路径列表编辑器 `PathListEditor` / `CollectionEditor`：新增 `.ae-path-editor` 与工厂 `Aether.pathListEditor(host, options)`（`Aether.collectionEditor` 为别名），支持添加、行内编辑（Enter 保存、Escape 取消）、逐行移除、禁用、空状态、读屏状态播报与 `onChange` 回调；实例提供 `update`、`add`、`remove`、`getItems`、`setItems`、`setDisabled` 与 `destroy`。
- 媒体播放器新 API：`createPlayer` 增加 `initialVolume`、`initialMuted` 与 `onVolumeChange`，实例提供只读 `volume` / `muted` 与 `setVolume` / `setMuted`；新增 `getSnapshot()` 与 `subscribe(fn)`，并在实例与快照上暴露只读 `playing` / `waiting`。
- 非破坏性曲目更新：新增 `player.appendTracks(list)`、`player.updateTracks(list, { preserveCurrent = true })` 与 `player.updateTrack(id, patch)`，支持追加、整体替换并保留当前曲目，以及单个条目元数据热更新。
- 播放控制条 Transport 变体与导航钩子：`mountTransport` 新增 `variant: 'full' | 'mini' | 'dock'`、`onOpenTrack`、`trackHref`、`onOpenQueue` 与 `queueLabel`，生成节点带稳定的 `data-ae-slot` 槽位；`dock` 为长横条停靠布局，在窄容器自动折行重排。
- 异步 timed-text：`mountTimedText` 在缺少同步文本时显示空状态或空闲文案，纯文本进入无时间戳模式并显示「纯文本」标签，含 LRC 时间戳时渲染逐行同步歌词；宿主可通过 `player.updateTrack(trackId, { timedText })` 热更新并自动重新解析渲染。
- `Aether.ready`：`aether.js` 提供在核心与所有经典 `defer` 媒体脚本执行完毕后 resolve 的 Promise，文档已就绪时以微任务立即 resolve。
- Canonical examples 与异步歌词示例：新增 `showcase/examples/index.html`、`canonical.css` / `canonical.js`、`table.html` / `table.js`、`app-shell.html` 与 `timed-text.html` / `timed-text-demo.css` / `timed-text-demo.js`，同步更新展示中心示例入口、中英文快速上手页与示例索引。
- 首页与展示：根入口 `index.html` 改为 Aether UI 产品首页（配套 `showcase/home.css`），展示品牌主视觉、核心能力概览与各入口；文案同步更新（原「山岚」命名改为「归雨」，路径列表编辑器说明与示例版本标注同步更新）。

### 变更

- 文档与版本：`platforms/web/README.md`、`platforms/web/COMPONENTS.md`、`docs/components.md`、`docs/architecture.md`、`docs/cross-platform-design-foundation.md` 与双语 README 补充上述组件、媒体 API、`Aether.ready`、transport 变体与示例索引说明。
- 当前 Web 版本号、发行标签与 npm 包版本统一为 `0.1.2` / `web/v0.1.2` / `@askaeth/aether-ui@0.1.2`，`platforms/web/dist/` 下 11 个 CSS/JS 文件带 `Aether UI · Web 0.1.2` 版权头。

### 修复

- 完善路径列表编辑器行添加、行内编辑、移除过渡与状态恢复，移除旧错误提示显现的竞态。
- 修复首页底栏未水平居中的问题。
- 修正文档中 canonical examples 的 GitHub Pages 链接指向与示例索引同步问题。

### 说明

- 从 0.1.1 升级：运行时 API 与文件加载方式向后兼容，新增能力均为增量，无共享设计语言变更；如同时复制静态文件，请整套切换到 `0.1.2`。
- 已知限制：Web 首版明确用户确认仍未见记录；Aether Studio 仍为只读阶段；Apple、Android、Windows、Flutter 等平台仍为规划中；媒体组件不内置音频资源、流媒体服务或歌词抓取；展示页、canonical examples、异步歌词示例与 Studio 仅保留在源码仓库。
- 发行包白名单与前一版本一致：npm 包 16 项（含 `package.json`）、静态发行包 15 个文件，不含展示页、示例、文档目录或 Studio。

## 0.1.1 — web/v0.1.1

平台修订发布，对应设计语言 `v0.1.0`；JVM / Java Swing 基础包版本同为 `0.1.0`。

### 新增

- 布局外壳：新增 `.ae-topbar`、`.ae-bottombar` 与 `.ae-sidebar`，继承磨砂表面、表面模式、透明度档位、圆角、染色、嵌套分层与无障碍回退，支持吸顶/吸底、固定栏、安全区和窄屏堆叠。
- 通用组件：新增或完善 `Drawer`（`.ae-drawer`）、`EmptyState`（`.ae-empty-state`）、`Skeleton`（`.ae-skeleton`）、`Spinner`（`.ae-spinner`，含小/大尺寸与 orbit、prism、fold、echo 纯 CSS 几何变体）、`StatCard`（`.ae-stat`）、`List`（`.ae-list` / `.ae-list-item`）、`Form` / `Field`（`.ae-form`、`.ae-field`）、`DetailHeader`（`.ae-detail-header`）、`Summary`（`.ae-summary`）、`ContentPanel`（`.ae-content-panel`）与确认对话框辅助函数 `Aether.confirm(options)`。
- 通用媒体模块：在 `platforms/web/dist/media/` 提供不绑定具体内容类型的媒体组件，通过 `Aether.media` 注册 `createPlayer`、`mountTransport`、`mountList` 与 `mountTimedText`，支持播放控制条、迷你播放条、媒体列表与播放队列、时间同步文本，以及 `@askaeth/aether-ui/media/*` npm 子路径。
- Aether Studio 只读版：新增独立静态查看器 `studio/`，可经 `file://` 离线浏览概览、令牌、平台映射、差异与边界四个视图；只读，不进入平台发行包。
- 版权头与 `NOTICE`：`platforms/web/dist/` 下全部 CSS/JS 文件（含 `media/`）顶部统一添加保留式 SPDX 版权头；新增根 `NOTICE` 与内容一致的 `platforms/web/NOTICE`，随 npm 包与静态发行包分发。
- 发行包白名单：Web 发行包严格执行文件白名单，仅包含运行时（`dist/` 四份核心文件与 `dist/media/` 通用媒体组件）、使用说明（`README.md`）、组件目录（`COMPONENTS.md`）、`LICENSE` 与 `NOTICE`；展示页、组件画廊、产品示例、快速上手页与 Studio 仅保留在源码仓库，快速上手页移至 `showcase/quickstart.html` 与 `showcase/quickstart.en.html`。
- 文档与展示：新增 `platforms/web/COMPONENTS.md` 与 `platforms/web/README.md`，展示中心与示例迁移到 `showcase/` 并补充新增组件示例。
- 仓库同期新增 `platforms/jvm/`（Java 17 + Swing 零外部依赖基础包，JVM 版本 `0.1.0`，headless 验证 1081 项）；该包属于 JVM 交付，不进入 Web 发行包。

### 变更

- 当前 Web 版本号、发行标签与 npm 包版本统一为 `0.1.1` / `web/v0.1.1` / `@askaeth/aether-ui@0.1.1`，统一版本徽标、页脚与文档中的 Web 版本标注。
- 运行时文件加载方式与组件约定保持兼容；`platforms/web/dist/` 下 11 个 CSS/JS 文件带 `Aether UI · Web 0.1.1` 版权头。

### 修复

- 保留语义色：主操作、危险操作与成功/警告/危险状态提示使用当前色卡的专用配色，不因局部染色丢失语义。
- 进度条与 Range 控件容器保持透明，不绘制材质、阴影或 `backdrop-filter`；滑块轨道仍保留已走过与未走过的语义区分。
- 完善 Spinner 几何变体，共用尺寸与颜色变量，在减少动效和高对比/强制颜色下保留可辨静态轮廓。
- `DetailHeader` 使用原创折面玻璃占位图标，配合 `currentColor` 与透明度适配主题和色卡。
- `ContentPanel` 支持 `data-ae-align="left|center|right"` 并对齐标题、正文与操作行；同一组对齐按钮仅保留一个激活状态。
- 媒体播放进度支持点击与拖动定位；时间同步文本支持 `align`（`left` / `center` / `right`，默认 `left`）并输出 `data-ae-align`。
- 其他一致性修复：Range 轨道透明、ContentPanel 对齐按钮单项激活与示例页面适配。

### 说明

- 从 0.1.0 升级：运行时 API 与文件加载方式向后兼容，无共享设计语言变更；如同时复制静态文件，请整套切换到 `0.1.1`。
- 已知限制：`PathListEditor` / `CollectionEditor` 尚未提供独立组件与 JS 工厂；Web 首版明确用户确认仍未见记录；Aether Studio 仍为只读阶段；Apple、Android、Windows、Flutter 等平台仍为规划中。
- 发行包白名单：npm 包 16 项（含 `package.json`）、静态发行包 15 个文件，不含展示页、示例、文档目录或 Studio。

## 0.1.0 — web/v0.1.0

Web 平台首版，对应设计语言 `v0.1.0`（`language/v0.1.0`）。

### 新增

- 首个可直接复制的原生 HTML / CSS / JavaScript 组件运行时：`aether.css`、`aether-tokens.css`、`aether-palettes.css` 与交互增强经典脚本 `aether.js`，支持 `file://` 离线直接打开。
- 外观轴与设计基础：明暗主题（`data-ae-theme`）、五套柔彩色卡（`data-ae-palette`：`default`、`ice`、`blush`、`twilight`、`midnight`）、`data-ae-radius` 全局与逐元素圆角、三档密度（`data-ae-density`）、四档表面模式（`data-ae-surface`）、全局透明度档位与局部覆盖（`data-ae-transparency`）、可选 Spatial 2D 与染色类，以及减少动效、高对比、减少透明度与强制颜色回退。
- 组件与脚本：组件样式、输入与选择控件、状态与数据展示、标签页、对话框、下拉操作、`Aether.toast`、图表 `Aether.chart`、代码卡片 `Aether.codeCard` 与玻璃控件焦点层/统一状态过渡。
- 展示与示例：组件展示页、全局柔彩色卡页、Aether Pulse 服务监控示例、Aether Flow 示例（品牌落地页、专注仪表盘、偏好设置）与 Aether Music 本地音乐流媒体示例；中英文快速上手页随运行时位于 `platforms/web/dist/`。
- 首版验证记录：`docs/verification-web-v0.1.0.md` 记录对照 Web 首版确认门槛的逐项验证，包括 63 项交互检查、5 套色卡 × 2 主题 × 4 表面 = 40 组组合的合成对比度全部 ≥ 4.5:1、键盘/读屏/缩放/回退与离线检查。

### 变更

- 首次建立设计语言 `v0.1.0` 与 Web 平台 `web/v0.1.0` 的版本对应与标签 `web/v0.1.0`。

### 修复

- 无（首版发布）。

### 说明

- 首版以源码仓库静态文件交付，尚未建立 npm 发行包与静态发行归档白名单（`package.json`、`NOTICE` 与严格文件白名单由 0.1.1 引入）。
- 已知限制：Web 首版明确用户确认待完成；开关尺寸为 44×24px，满足 WCAG 2.5.8 AA 的 24px 最低目标尺寸，未达 AAA 44px；Apple、Android、Windows、Flutter 等平台仍为规划中；Aether Studio 与 JVM / Go 包此时尚未包含。
- 历史验证记录保留于 [Web 0.1.0 首版确认验证记录](../../docs/verification-web-v0.1.0.md)，不代替用户签字。
