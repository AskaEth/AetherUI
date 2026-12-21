# Aether Web 0.1.5 发布说明

**版本对应：设计语言 `language/v0.1.0` ↔ Web 平台 `web/v0.1.5`。** npm 包为 `@askaeth/aether-ui@0.1.5`，与静态发行包 `web/v0.1.5` 使用同一份 `platforms/web/dist/` 运行时且版本同步。设计语言版本仍为 `v0.1.0`，JVM / Java Swing、Go、Python、Unity 与 tools 版本保持 `0.1.0`。

本页记录 Web 平台 0.1.5 相对 `web/v0.1.4` 的内容、文档与展示同步、已知限制、验证摘要与发行包内容。0.1.4 的发布说明保留于 [Web 0.1.4 发布说明](release-web-v0.1.4.md)，0.1.3 的发布说明保留于 [Web 0.1.3 发布说明](release-web-v0.1.3.md)，0.1.2_b 的发布说明保留于 [Web 0.1.2_b 发布说明](release-web-v0.1.2_b.md)，0.1.2 的发布说明保留于 [Web 0.1.2 发布说明](release-web-v0.1.2.md)，0.1.1 的发布说明保留于 [Web 0.1.1 发布说明](release-web-v0.1.1.md)，0.1.0 首版确认门槛的历史验证仍见 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)，六者均保持原貌。

## 相对 web/v0.1.4 的变更

- **通用视频播放器组件（M164–M165）**：新增自包含的 `media/video.css` 与 `media/video.js`，注册 `Aether.media.mountVideoPlayer(host, options)`，只依赖 `aether.css` 与 `aether.js`，不需要 `media/player.js`，零外部依赖并支持 `file://` 离线播放。组件生成 `.ae-card.ae-video-player` 根节点（`role="group"`，`aria-label` 含标题）与原生 `<video>`（`playsInline`、`preload="metadata"`、`controls=false`、`tracks` 隐藏轨道解析），自绘磨砂玻璃控制栏：中央大播放按钮、播放 / 暂停、可选标题胶囊、等待加载层与错误层、三层进度轨道（已播放主色 `--played`、分段缓冲 `--buffered`、低对比连续底轨）、时间显示、音量 / 静音滑块、倍速玻璃菜单（0.5 / 0.75 / 1 / 1.25 / 1.5 / 2，`Esc` 或点击外部关闭）、有 `tracks` 时的单轨字幕开关与控制栏上方自绘玻璃字幕层、全屏与支持时的画中画、约 2600ms 自动隐藏（`autoHide` 可调或关闭）、键盘操作（`Space`/`K` 播放暂停、`←`/`→` 5 秒、`↑`/`↓` 音量、`M` 静音、`F` 全屏、`Home`/`End` 首尾、`Esc` 关闭菜单）以及错误提示与重试。控制器提供 `root`、`video`、`play`、`pause`、`toggle`、`seek`、`seekBy`、`setVolume`、`setMuted`、`toggleMute`、`setPlaybackRate`、`requestFullscreen`、`exitFullscreen`、`toggleFullscreen`、`requestPictureInPicture`、`setSource`、`retry`、`getSnapshot`、`subscribe` 与 `destroy`。选项含 `src` / `sources` / `poster` / `title` / `tracks` / `autoplay` / `muted` / `loop` / `initialVolume` / `initialMuted` / `playbackRates` / `autoHide` / `surface` / `startTime` 与事件回调；`surface: 'none'` 在根级 `data-ae-container="on"` 时单独关闭自身卡片表面。组件遵循主题、色卡、圆角、表面 / 透明度、`data-ae-container`、减少动效 / 透明度、高对比与强制颜色降级，并在窄容器隐藏音量滑块等避免溢出。离线演示提供 WebM（VP9 + Opus）与 MP4（H.264 Constrained Baseline + AAC-LC、`yuv420p`、`+faststart`）双源回退，浏览器按 `type` 与顺序自动选择，仅在全部来源失败或最终 media error 时显示错误层；组件总览新增视频播放器卡片，源码仓库新增 `showcase/examples/video-player.html` 示例页。
- **视频播放器 Live UI 支持（M167）**：在现有 `media/video.css` 与 `media/video.js` 上补齐原生直播界面，不捆绑 HLS / DASH / DRM 或任何播放库。直播识别默认（`live: 'auto'`）依据 `duration` 非有限值 / `Infinity` 或 `srcObject` MediaStream 判定，`live: true | false` 与控制器 `setLiveMode(mode)` 可运行期强制开关；新增 `srcObject` 选项、`setSourceObject(stream)` 与 `setSource()` 切换普通来源时清理 `srcObject`。舞台左上角新增玻璃 LIVE 徽标按钮（`data-ae-slot="live"`，`liveLabel` 默认 `LIVE`，落后时显示「回到直播 · Ns」与明确落后状态），点击或 `jumpToLive()` 回到直播边缘并恢复播放；总时长位置显示直播标签，已播放时间照常；存在 `seekable` DVR 窗口时进度条启用 `min=seekableStart` / `max=seekableEnd`、缓冲区间按直播窗口映射并可拖动回看，无 DVR 窗口时禁用进度条并降级为直播指示；直播中倍速按钮禁用并说明；`Home` 到 DVR 窗口起点、`End` 回直播边缘、`←`/`→` 在 DVR 窗口内移动。新增 `liveLabel`、`liveEdgeTolerance`（默认约 1 秒）选项、`onLiveStateChange` 回调与快照字段 `isLive`、`liveEdge`、`seekableStart`、`seekableEnd`、`behindLive`、`atLiveEdge`（保留全部既有字段），控制器新增只读 `liveMode` / `isLive` 与 `setSourceObject` / `setLiveMode` / `jumpToLive`；`durationchange`、`loadedmetadata`、`emptied`、`progress`、`timeupdate`、`seeking`、`seeked`、`play`、`pause`、`waiting` 等事件刷新直播状态并在 `destroy()` 清理。LIVE 徽标沿用 Aether 玻璃材质、圆角、L 形焦点高光与高对比 / 强制颜色 / 减少透明度降级，`prefers-reduced-motion`、高对比与强制颜色下圆点无脉冲。组件总览视频卡片新增可见的「Live UI」开关（`ae-switch`，`role="switch"` 与 `aria-checked`），离线 `file://` 可把该卡片的视频播放器在 Live UI 与点播 UI 间切换（保持静音、不自动播放、不刷新页面、不影响其他卡片、320px 无横向溢出）；`showcase/examples/video-player.html` 新增「直播 UI」下拉与状态行用于强制预览。点播模式下的时间、进度、倍速与键盘行为保持原样。
- **统一动态动效层（M156）**：`foundations/tokens.json` 新增 `motion.dynamic` 设计值，`platforms/web/dist/aether-tokens.css` 提供 `--ae-motion-enter-duration`、`--ae-motion-exit-duration`、`--ae-motion-enter-ease`、`--ae-motion-exit-ease`、`--ae-motion-rise` 与 `--ae-motion-scale`；`aether.css` 新增 opt-in 工具类 `.ae-enter-fade` / `.ae-enter-rise` / `.ae-enter-scale` 与 `.ae-exit-fade` / `.ae-exit-rise` / `.ae-exit-scale`；`aether.js` 新增 `Aether.motion.enter` / `exit` / `remove`（返回 `Promise<void>`），支持 `fade` / `rise` / `scale` / `collapse` 变体与 `duration` / `easing` / `delay` / `distance` / `scale` 选项。进入约 220ms 先快后慢、退出约 140ms 先慢后快，位移约 8px、缩放约 0.96；只动画被加类或被传入元素自身的 `opacity` / `translate` / `scale`（或 `collapse` 的 `height`），不选择后代，不自动接入或改写 Dialog、Toast、Drawer、Tabs、PathListEditor、Chart、Skeleton / Spinner 等既有动画与关键帧；`prefers-reduced-motion: reduce` 下时长归零、立即完成并保留最终可见性，重复调用会取消旧动画并从当前状态接续。
- **Unity 0.1.0 平台交付与登记（M157–M163）**：仓库新增 `platforms/unity/` UPM 包 `com.askaeth.aether-ui`（Unity 2022.3，零外部依赖，命名空间 `Aether.UI`，对应 `language/v0.1.0`）：`Runtime/Core/` 提供 token、五套配对色卡（260 色值）、主题与局部覆盖、表面解析、圆角与动效；`Runtime/Components/` 提供 UI Toolkit 视觉基础与完整组件集（首批控件、浮层、布局外壳、加载、数据展示、内容表面与路径 `AetherPathListEditor`，含 L 形焦点高光、`ContainerMode` 与无障碍字段）；经 `tools/verify-unity.sh` 在 Tuanjie 2022.3 批处理验证 8 个套件共 7966 checks 通过（Core 4422 + Components 958 + Overlays 714 + Layout 184 + Loading 187 + Data 569 + Content 580 + Path 352）。同步登记 Unity 与 Unreal Engine 4/5 后，当前平台状态为 5 / 10 已实现（Web / JVM / Go / Python / Unity），Apple / Android / Windows / Flutter / Unreal Engine 4/5 五个平台规划中、未开发；`tools/token-check` 仍校验 Web 474 + JVM 323 + Go 471 + Python 546 = 1814 项全部通过，Unity 目录暂无校验器、动态跳过并报告。
- **发行包运行时增至 13 个 CSS/JS 文件**：`platforms/web/dist/` 由 11 个运行时文件增至 13 个（4 个 core + 9 个 media，新增 `media/video.css` 与 `media/video.js`）；npm 白名单 19 项（含 `package.json`）、静态发行包 18 个文件，相较 0.1.4 归档的 17 / 16 各增加 2 项。
- **视频播放器细节修复（M164–M165）**：修正字幕按钮切换类名与原生 `<video>` 键盘聚焦时的 L 形焦点高光（鼠标点击不显示，高对比 / 强制颜色使用可见系统轮廓）；演示媒体新增 WebM 与 MP4 双源及 `faststart`，错误层与重试按钮图标改为顺时针重试箭头。
- **文档 / Studio / 首页同步**：`docs/design-language.md`、`docs/components.md`、`docs/cross-platform-design-foundation.md`、`docs/architecture.md`、`platforms/web/README.md`、`platforms/web/COMPONENTS.md`、双语 README、根首页 `index.html`、展示中心与 `studio/` 同步动态动效层、视频播放器与 Live UI（M167）、Unity 0.1.0 平台状态（5 / 10 已实现、Unity 7966 checks）以及仓库标签说明（加入 `web/v0.1.4`，注明 `web/v0.1.5` 将在发布时创建）；0.1.4 的全局 Aether 玻璃滚动条、滚动条按需显隐（0.3s / 1s / 0.3s）、大圆角轨道内缩与组件总览滚动条示例继续随 0.1.5 发行包提供。
- **版本标识**：当前 Web 版本引用统一更新为 `0.1.5` / `web/v0.1.5` / `@askaeth/aether-ui@0.1.5`，包括 `platforms/web/package.json`（`version` 与 `description`）、`platforms/web/dist/` 下全部 13 个 CSS/JS 文件顶部的 SPDX 版权头（`Aether UI · Web 0.1.5`）、发行包说明与组件目录、架构 / 组件 / 跨平台文档、双语 README、根首页 `index.html`、展示中心、色卡页、示例与 Studio 的当前版本标注与链接。

## 已知限制

- Web 首版明确用户确认仍未见记录，本发布说明不代替首版确认；0.1.5 是在 0.1.0、0.1.2、0.1.2_b、0.1.3 与 0.1.4 基础上的 Web 修订，历史验证记录见 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)。
- Aether Studio 仍为只读阶段，编辑、导出、对比度编辑与平台预览属于后续规划。
- Apple、Android、Windows、Flutter 与 Unreal Engine 4/5 平台仍为规划中、未开发；现有映射表仅为设计方向示例。
- JVM / Java Swing 为基础包，无真实背景模糊、未实现系统字体缩放、无障碍 / 系统偏好需宿主设置，详见 [platforms/jvm/README.md](../platforms/jvm/README.md)。
- Go 包为即时绘制库，无事件循环与动画计时器、内置位图字体仅 ASCII、无真实背景模糊，详见 [platforms/go/README.md](../platforms/go/README.md)。
- Python 包为即时绘制库，无事件循环与动画计时器、交互状态与过渡 / 定时进度由宿主驱动、位图字体仅 ASCII、无真实背景模糊与背景采样，详见 [platforms/python/README.md](../platforms/python/README.md)。
- Unity 0.1.0 为 UI Toolkit 包，无真实 backdrop blur / 背景采样、无 CSS 阴影与内阴影、无 UXML/USS 资源与 SVG 渲染器、无内置等宽字体与代码语法高亮、Chart 无指针 tooltip、无障碍读屏节点与系统偏好需宿主接入，Spatial 2D 与通用媒体组件尚未实现，详见 [platforms/unity/README.md](../platforms/unity/README.md)。
- 视频格式取决于浏览器原生 `<video>` 支持，不内置 HLS/DASH 或 DRM，也不捆绑任何播放库；Live UI 仅基于原生 `<video>` 的 `duration` / `seekable` 与 `srcObject`（原生 HLS、MediaStream/WebRTC/captureStream 等），`live: true` 在普通点播文件上仅模拟直播界面并将 `seekable` 窗口视为 DVR，无 `seekable` 的直播源没有 DVR 回看；字幕仅单轨开关与自绘字幕层，不内置多语言切换 UI；全屏与画中画取决于浏览器能力与权限（失败返回 `false`）；`file://` 下浏览器会拦截本地 `<track src>` 加载并输出控制台安全提示，离线字幕请使用 `data:` 或 Blob URL；错误态重试依赖来源恢复可用。
- 媒体组件不内置音频资源、流媒体服务或歌词抓取；音量持久化由宿主通过 `onVolumeChange` 与创建选项处理；`mountTransport` 不负责固定定位与安全区；同步文本来自曲目 `timedText` 或自定义 `textKey`。
- Firefox 中标准滚动条无法做渐显渐隐动画，显隐为即时切换，不提供悬停色与圆角胶囊；禁用 `@property` 或 `color-mix` 的旧浏览器退化为即时显隐或静态 thumb。
- 展示页、canonical examples、异步歌词示例与 Studio 仅保留在源码仓库，不随发行包分发。

## 验证摘要

- 版本引用检查：当前 Web 版本字符串在活跃文件（中英文 README、docs、根首页、`platforms/web/`、`showcase/` 与 `studio/`）统一为 `0.1.5` / `web/v0.1.5` / `@askaeth/aether-ui@0.1.5`；除历史文件 `docs/release-web-v0.1.1.md`、`docs/release-web-v0.1.2.md`、`docs/release-web-v0.1.2_b.md`、`docs/release-web-v0.1.3.md`、`docs/release-web-v0.1.4.md`、`docs/verification-web-v0.1.0.md`、`platforms/web/CHANGELOG.md` 的 0.1.4 及更早历史章节 / 历史资产说明，以及本说明对上一版本的引用与架构中的历史归档对比外，活跃文件中无残留 `0.1.4`，也没有 `0.1.5_b` 等重复后缀。设计语言 `0.1.0`、JVM / Go / Python / Unity / tools `0.1.0` 与 `foundations/tokens.json` 版本未改。
- 版权头检查：`platforms/web/dist/` 下全部 13 个 CSS/JS 文件（4 个 core + 9 个 media，含 `media/video.css` 与 `media/video.js`）顶部均为保留式 SPDX 版权头 `Aether UI · Web 0.1.5`。
- 对齐检查：`python3 tools/token-check/check.py` 通过，检查 1814 项、通过 1814、失败 0（Web 474、JVM 323、Go 471、Python 546，跳过平台 1 个：Unity 目录暂无校验器，动态跳过并报告）。
- 语法与格式检查：`node --check` 通过 `dist/aether.js`、`dist/media/` 下全部脚本（`list.js`、`player.js`、`timed-text.js`、`transport.js`、`video.js`）、`studio/studio.js`、`showcase/examples/table.js`、`showcase/gallery/gallery.js` 与 `showcase/palettes/palettes.js`；`platforms/web/package.json` 与 `showcase/palettes/palettes.json` 可解析；`git diff --check` 无空白错误。
- 视频播放器 Live UI 验证（M167）：Chrome 无头 `file://` 验证点播回归（时长/进度/倍速/字幕/键盘）、`live: 'auto' | true | false` 与 `setLiveMode()` 切换、`LIVE` 徽标与落后回到直播文案、DVR 窗口 `min`/`max` 与缓冲区间映射、无 DVR 降级指示、`jumpToLive()` 与 `Home`/`End`/方向键、快照 `isLive`/`liveEdge`/`seekableStart`/`seekableEnd`/`behindLive`/`atLiveEdge`、`onLiveStateChange`、`canvas.captureStream()` 经 `srcObject`/`setSourceObject()` 挂载与 `setSource()`/`destroy()` 清理、深色/320px 无横向溢出、`prefers-reduced-motion` / `prefers-contrast: more` / `prefers-reduced-transparency` / `data-ae-transparency="reduced"` / `forced-colors` 样式回退；组件总览「Live UI」开关与 `showcase/examples/video-player.html` 预览切换无脚本错误且卡片无横向溢出；`python3 tools/token-check/check.py` 仍为 1814/1814 通过。
- 未改动检查：历史文件 `docs/release-web-v0.1.1.md`、`docs/release-web-v0.1.2.md`、`docs/release-web-v0.1.2_b.md`、`docs/release-web-v0.1.3.md`、`docs/release-web-v0.1.4.md`、`docs/verification-web-v0.1.0.md` 与 `foundations/tokens.json` 未修改；`platforms/web/CHANGELOG.md` 中 0.1.4 及更早历史章节保持原样。
- 本发布未创建或推送远程 tag、未 push、未发布 npm registry、未执行打包；发行包内容按 `platforms/web/package.json` 白名单核对（见下节）。

## 发行包内容

npm 白名单共 19 项（含 `package.json`）；静态发行包不含 `package.json`，共 18 个文件（含 `CHANGELOG.md`）：

| 路径 | 内容 |
| --- | --- |
| `package.json` | 包元数据，版本 `0.1.5`，无运行时依赖 |
| `README.md` | 发行包使用说明与加载顺序 |
| `COMPONENTS.md` | 组件目录、需求别名、CSS 类与 API（含当前版本 `0.1.5` / `web/v0.1.5`） |
| `CHANGELOG.md` | 更新日志，含 0.1.5 章节与 0.1.4 及更早历史章节 |
| `LICENSE` | Apache License 2.0 |
| `NOTICE` | 版权与许可声明（Aether UI · Copyright 2026 AskaEth） |
| `dist/aether.css` | 完整组件样式，内置设计变量、全局 Aether 玻璃滚动条与按需显隐、大圆角轨道内缩、容器表面开关、L 形焦点高光、2D 仿射 Spatial 姿态与动态显隐工具类 |
| `dist/aether-tokens.css` | 仅设计变量表（含滚动条变量与 `motion.dynamic` 变量） |
| `dist/aether-palettes.css` | 五套柔彩色卡 |
| `dist/aether.js` | 交互增强经典脚本，暴露 `window.Aether` 与 `Aether.ready`，含滚动条按需显隐监听与 `Aether.motion` API |
| `dist/media/player.js` | 媒体播放核心 |
| `dist/media/transport.css`、`dist/media/transport.js` | 播放控制条与迷你播放条，含 `dock` sound 四列布局、三层轨道与嵌入式表面选项 |
| `dist/media/list.css`、`dist/media/list.js` | 通用媒体列表与播放队列 |
| `dist/media/timed-text.css`、`dist/media/timed-text.js` | 时间同步文本面板 |
| `dist/media/video.css`、`dist/media/video.js` | 通用视频播放器（自包含玻璃控制栏、三层进度 / 音量轨道、倍速菜单、字幕、直播 UI、全屏与画中画），新增于 0.1.5 |

`dist/` 下全部 13 个 CSS/JS 文件（4 个 core + 9 个 media，含 `media/`）顶部均保留 SPDX 版权头 `Aether UI · Web 0.1.5`；`NOTICE` 与 `CHANGELOG.md` 随发行包分发。展示页、组件画廊、示例、快速上手页、Studio、文档目录与测试 / 验证程序均不随发行包分发。

## 接入与升级

- npm：`npm install @askaeth/aether-ui@0.1.5`；或在打包器中继续从 `@askaeth/aether-ui/aether.css`、`aether-palettes.css`、`aether.js` 与 `media/*` 子路径导入。
- 静态站点：从 `dist/`（含 `dist/media/`）整套复制所需文件，按 `aether.css` → 可选 `aether-tokens.css` / `aether-palettes.css` → `aether.js` → `media/player.js` → 各媒体组件 `.css` 与 `defer` 脚本的顺序加载；`media/video.css` 与 `media/video.js` 自包含，只依赖 `aether.css` 与 `aether.js`，可单独引入或与其余媒体组件并存；继续支持 `file://` 离线打开。
- 从 `0.1.4` 升级：运行时 API、文件结构与加载方式向后兼容，无共享设计语言版本变更。新增内容为可选加载的通用视频播放器（`media/video.css`、`media/video.js`，注册 `Aether.media.mountVideoPlayer`，含基于原生 `<video>` 的 Live UI，不捆绑 HLS/DASH 或播放库）与纯 opt-in 的动态显隐动效层（`motion.dynamic` token、`.ae-enter-*` / `.ae-exit-*` 工具类与 `Aether.motion.enter` / `exit` / `remove`），不自动改动既有组件动画；0.1.4 的全局 Aether 玻璃滚动条、按需显隐与大圆角轨道内缩继续可用。如同时复制静态文件，请整套切换到 `0.1.5`，避免混用不同版本的 CSS 与脚本。

## 关联文档

- [仓库与交付架构](architecture.md)
- [组件行为](components.md)
- [跨平台设计基础](cross-platform-design-foundation.md)
- [设计语言](design-language.md)
- [Web 0.1.4 发布说明](release-web-v0.1.4.md)
- [Web 0.1.3 发布说明](release-web-v0.1.3.md)
- [Web 0.1.2_b 发布说明](release-web-v0.1.2_b.md)
- [Web 0.1.2 发布说明](release-web-v0.1.2.md)
- [Web 0.1.1 发布说明](release-web-v0.1.1.md)
- [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)
- [Web 更新日志](../platforms/web/CHANGELOG.md)
- [Web 发行包使用说明](../platforms/web/README.md)
- [Web 组件目录与 API](../platforms/web/COMPONENTS.md)
- [Aether Studio 只读版说明](../studio/README.md)
- [JVM / Java Swing 基础包](../platforms/jvm/README.md)
- [Go 标准库零依赖包](../platforms/go/README.md)
- [Python 3 标准库零依赖包](../platforms/python/README.md)
- [Unity / C# UPM 包](../platforms/unity/README.md)
