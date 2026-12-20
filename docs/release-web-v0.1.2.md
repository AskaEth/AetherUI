# Aether Web 0.1.2 发布说明

**版本对应：设计语言 `language/v0.1.0` ↔ Web 平台 `web/v0.1.2`。** npm 包为 `@askaeth/aether-ui@0.1.2`，与静态发行包 `web/v0.1.2` 使用同一份 `platforms/web/dist/` 运行时且版本同步。本次为 Web 平台的补丁版本发布，设计语言版本仍为 `v0.1.0`，JVM / Java Swing 基础包、Go 核心包与 tools 版本保持 `0.1.0`。

本页记录 Web 平台 0.1.2 相对 0.1.1 的内容、修复、已知限制、验证摘要与发行包内容。0.1.1 的发布说明保留于 [Web 0.1.1 发布说明](release-web-v0.1.1.md)，0.1.0 首版确认门槛的历史验证仍见 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)，两者均保持原貌。

## 新增与更新

- **路径列表编辑器 PathListEditor / CollectionEditor**：新增通用组件 `.ae-path-editor` 与工厂 `Aether.pathListEditor(host, options)`，`Aether.collectionEditor` 为同一函数的别名。支持通过输入框或 Enter 添加条目、行内编辑（Enter 保存、Escape 取消）、逐行移除、禁用、空状态、读屏状态播报与 `onChange` 回调；`items` 须为字符串数组，无效选项或更新抛出 `TypeError`。实例提供 `update(patch)`、`add(value)`、`remove(index)`、`getItems()`、`setItems(items)`、`setDisabled(disabled)` 与 `destroy()`。完善了添加、编辑、移除的过渡与状态恢复，并移除旧错误提示显现的竞态。展示中心与组件目录已补充该组件。
- **媒体播放器新 API**：`Aether.media.createPlayer(audio, options)` 增加 `initialVolume`、`initialMuted` 与 `onVolumeChange` 选项，实例提供只读 `volume` / `muted` 与 `setVolume(0..1)` / `setMuted(boolean)`；`player.audio` 仍为受支持的底层句柄，音量持久化由宿主负责。
  - `player.getSnapshot()` 返回一次构建的冻结快照 `{ tracks, current, repeat, shuffle, error, volume, muted, playing, waiting, audio }`；`player.subscribe(fn)` 回调收到 `(player, snapshot)` 并返回退订函数，在曲目操作与音频关键事件（`play` / `pause` / `playing` / `waiting` / `canplay` / `loadedmetadata` / `ended` / `error`）时触发，不发送高频 `timeupdate` 通知；只读派生属性 `playing` 与 `waiting` 同时暴露在实例与快照上。
  - 新增非破坏性曲目更新：`player.appendTracks(list)` 追加合法且不重复的曲目并返回实际追加数量；`player.updateTracks(list, { preserveCurrent = true } = {})` 整体替换列表并按 `id` 保留当前曲目（同 `id` 且 `src` 未变时保留播放位置与音频状态）；`player.updateTrack(id, patch)` 合并并冻结替换单个条目，更新当前曲目元数据时不重启播放或重载音频（仅 `patch.src` 改变时重新加载并保留播放意图）。
- **播放控制条 Transport 变体与导航钩子**：`Aether.media.mountTransport(root, player, options)` 新增 `variant: 'full' | 'mini' | 'dock'`（非法值回退 `'full'`，`compact: true` 保留为 `'mini'` 的兼容别名，显式 `variant` 优先）、`onOpenTrack` / `trackHref` 曲目信息导航钩子（优先语义 `<a href>`，其次语义 `<button>`）、`onOpenQueue` 与 `queueLabel` 队列按钮（`mini` 与 `dock` 变体）。生成节点带稳定的 `data-ae-slot` 槽位（`cover`、`info`、`status`、`progress`、`controls`、`sound`、`queue`）；`dock` 为长横条停靠布局，在窄容器自动折行重排。
- **异步 timed-text**：`mountTimedText` 在曲目缺少 `timedText` 或为空时显示空状态文案（`emptyText` 默认 `'暂无同步文本'`，无当前曲目时显示 `idleText` 默认 `'选择一个条目查看同步文本'`），纯文本进入无时间戳模式并显示「纯文本」标签，含 LRC 时间戳时渲染逐行同步歌词。宿主可在歌词异步到达后调用 `player.updateTrack(trackId, { timedText: lrc })` 热更新，面板随订阅通知自动重新解析渲染，不暂停、不重载、不重置播放位置。
- **`Aether.ready`**：`aether.js` 提供 `Aether.ready` Promise，在核心与所有经典 `defer` 媒体脚本执行完毕（`DOMContentLoaded`）后 resolve；文档已就绪时以微任务立即 resolve。文档补充了经典 `defer` 组合与原生 module 入口的推荐等待方式。
- **Canonical examples 与异步歌词示例**：新增 `showcase/examples/index.html` 标准示例索引、`canonical.css` / `canonical.js`、数据表示例 `table.html` / `table.js`、响应式应用外壳 `app-shell.html` 与异步歌词示例 `timed-text.html` / `timed-text-demo.css` / `timed-text-demo.js`；同步更新展示中心示例入口、中英文快速上手页与示例索引。修正了文档中 canonical examples 的 GitHub Pages 链接指向。
- **首页与展示**：根入口 `index.html` 改为 Aether UI 产品首页（配套 `showcase/home.css`），展示品牌主视觉、核心能力概览与各入口；修复首页底栏未水平居中的问题，并更新首页与展示中心文案（原「山岚」命名改为「归雨」，路径列表编辑器说明与示例版本标注同步更新）。
- **文档与版本**：`platforms/web/README.md`、`platforms/web/COMPONENTS.md`、`docs/components.md`、`docs/architecture.md`、`docs/cross-platform-design-foundation.md` 与双语 README 补充上述组件、媒体 API、`Aether.ready`、transport 变体与示例索引说明；当前 Web 版本号、发行标签与 npm 包版本统一为 `0.1.2` / `web/v0.1.2` / `@askaeth/aether-ui@0.1.2`。

## 视觉与交互修复

- 路径列表编辑器完善行添加、行内编辑、移除过渡与状态恢复，移除错误提示显现的竞态。
- 首页底栏水平居中；首页与展示中心部分命名与路径列表编辑器说明同步更新。
- canonical examples 文档链接与示例索引同步修正。

## 已知限制

- Web 首版明确用户确认仍未见记录，本发布说明不代替首版确认；0.1.2 是在 0.1.0 基础上的 Web 补丁版本发布，历史验证记录见 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)。
- Aether Studio 仍为只读阶段，编辑、导出、对比度编辑与平台预览属于后续规划。
- Apple、Android、Windows、Flutter 等平台仍为规划中、未开发；现有映射表仅为设计方向示例。
- JVM / Java Swing 为基础包，组件范围有限，无真实背景模糊、未实现系统字体缩放、无障碍/系统偏好需宿主设置，详见 [platforms/jvm/README.md](../platforms/jvm/README.md)。
- 媒体组件不内置音频资源、流媒体服务或歌词抓取；音量持久化由宿主通过 `onVolumeChange` 与创建选项处理；`mountTransport` 不负责固定定位与安全区，宿主定位 `dock` 或 `mini` 时需自行处理（例如 `env(safe-area-inset-bottom)`）；同步文本来自曲目 `timedText` 或自定义 `textKey`。
- 展示页、canonical examples、异步歌词示例与 Studio 仅保留在源码仓库，不随发行包分发。

## 验证摘要

- 版本引用检查：当前 Web 版本字符串在活跃文件（README、docs、根首页、`platforms/web/`、`showcase/` 与 `studio/`）统一为 `0.1.2` / `web/v0.1.2` / `@askaeth/aether-ui@0.1.2`；除本发布说明对上一版本 `web/v0.1.1` 的引用及历史文件 `docs/release-web-v0.1.1.md`、`docs/verification-web-v0.1.0.md` 外，无残留 Web `0.1.1`。设计语言 `0.1.0`、JVM / Go / tools `0.1.0` 与 `foundations/tokens.json` 版本未改。
- 版权头检查：`platforms/web/dist/` 下 11 个 CSS/JS 文件（含 `media/`）顶部均为保留式 SPDX 版权头 `Aether UI · Web 0.1.2`。
- 发行包检查：在 `platforms/web` 执行 `npm pack` 生成 `askaeth-aether-ui-0.1.2.tgz`，包内共 16 项（含 `NOTICE`，无 showcase/examples/docs/studio，见下节）；静态发行包 `aether-ui-web-v0.1.2-dist.tar.gz` 顶层目录为 `aether-ui-web-v0.1.2/`，共 15 个文件（不含 `package.json`）。
- 对齐检查：`python3 tools/token-check/check.py` 通过，检查 797 项、失败 0（跳过平台 1 个）。
- 语法检查：`node --check` 通过 `dist/aether.js`、`dist/media/` 下全部脚本、`studio/studio.js` 与 `showcase/examples/table.js`。
- 本发布未创建或推送远程 tag、未 push、未发布 npm registry；发布资产仅本地打包于 `.tmp/release-v0.1.2/`。

## 发行包内容

`npm pack` 白名单共 16 项（静态发行包不含 `package.json`，共 15 个文件）：

| 路径 | 内容 |
| --- | --- |
| `package.json` | 包元数据，版本 `0.1.2`，无运行时依赖 |
| `README.md` | 发行包使用说明与加载顺序 |
| `COMPONENTS.md` | 组件目录、需求别名、CSS 类与 API（含当前版本 `0.1.2` / `web/v0.1.2`） |
| `LICENSE` | Apache License 2.0 |
| `NOTICE` | 版权与许可声明（Aether UI · Copyright 2026 AskaEth） |
| `dist/aether.css` | 完整组件样式，内置设计变量 |
| `dist/aether-tokens.css` | 仅设计变量表 |
| `dist/aether-palettes.css` | 五套柔彩色卡 |
| `dist/aether.js` | 交互增强经典脚本，暴露 `window.Aether` 与 `Aether.ready` |
| `dist/media/player.js` | 媒体播放核心 |
| `dist/media/transport.css`、`dist/media/transport.js` | 播放控制条与迷你播放条 |
| `dist/media/list.css`、`dist/media/list.js` | 通用媒体列表与播放队列 |
| `dist/media/timed-text.css`、`dist/media/timed-text.js` | 时间同步文本面板 |

`dist/` 下全部 11 个 CSS/JS 文件（含 `media/`）顶部均保留 SPDX 版权头；`NOTICE` 随发行包分发。展示页、组件画廊、示例、快速上手页、Studio、文档目录与测试/验证程序均不随发行包分发。

## 接入与升级

- npm：`npm install @askaeth/aether-ui@0.1.2`；或在打包器中继续从 `@askaeth/aether-ui/aether.css`、`aether-palettes.css`、`aether.js` 与 `media/*` 子路径导入。
- 静态站点：从 `dist/`（含 `dist/media/`）整套复制所需文件，按 `aether.css` → 可选 `aether-tokens.css` / `aether-palettes.css` → `aether.js` → `media/player.js` → 各媒体组件 `.css` 与 `defer` 脚本的顺序加载；继续支持 `file://` 离线打开。
- 从 0.1.1 升级：运行时 API 与文件加载方式向后兼容，新增 `Aether.ready`、路径列表编辑器、媒体播放器/transport 新 API 与异步 timed-text 为增量能力，无共享设计语言变更；如同时复制静态文件，请整套切换到 0.1.2，避免混用不同版本的 CSS 与脚本。

## 关联文档

- [仓库与交付架构](architecture.md)
- [组件行为](components.md)
- [跨平台设计基础](cross-platform-design-foundation.md)
- [Web 0.1.1 发布说明](release-web-v0.1.1.md)
- [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)
- [Web 发行包使用说明](../platforms/web/README.md)
- [Web 组件目录与 API](../platforms/web/COMPONENTS.md)
- [Aether Studio 只读版说明](../studio/README.md)
- [JVM / Java Swing 基础包](../platforms/jvm/README.md)
