# Aether UI Web 更新日志

本文件记录 Aether UI Web 平台各发行版本的变更，最新版本在前。

- **版本对应**：以下所有 Web 版本均对应设计语言 `v0.1.0`（`language/v0.1.0`）。
- **标签与包名**：Web `X.Y.Z` 对应仓库标签 `web/vX.Y.Z`、静态发行包 `web/vX.Y.Z` 与 npm 包 `@askaeth/aether-ui@X.Y.Z`（例如 `0.1.2_b` ↔ `web/v0.1.2_b` ↔ `@askaeth/aether-ui@0.1.2_b`）。
- **发行包携带规则**：自本更新日志纳入发行包起，每次发版的 npm 包（17 项，含 `package.json`）与静态发行包（16 个文件）都必须包含本文件，不得遗漏。已发布的 `0.1.2_b` 历史资产不重打。
- 历史发布说明见 [Web 0.1.2_b 发布说明](../../docs/release-web-v0.1.2_b.md)、[Web 0.1.2 发布说明](../../docs/release-web-v0.1.2.md)、[Web 0.1.1 发布说明](../../docs/release-web-v0.1.1.md) 与 [Web 0.1.0 首版确认验证记录](../../docs/verification-web-v0.1.0.md)。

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
