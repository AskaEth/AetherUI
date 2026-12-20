# Aether Web 0.1.1 发布说明

**版本对应：设计语言 `language/v0.1.0` ↔ Web 平台 `web/v0.1.1`。** npm 包为 `@askaeth/aether-ui@0.1.1`，与静态发行包 `web/v0.1.1` 使用同一份 `platforms/web/dist/` 运行时且版本同步。设计语言版本仍为 `v0.1.0`，JVM / Java Swing 基础包版本保持 `0.1.0`。

本页记录 Web 平台 0.1.1 相对 0.1.0 的内容、修复、已知限制、验证摘要与发行包内容。0.1.0 首版确认门槛的历史验证仍见 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)，其内容保留为 v0.1.0 首版记录。

## 新增与更新

- **布局外壳**：新增 `.ae-topbar`、`.ae-bottombar` 与 `.ae-sidebar`，分别用于顶栏、底栏和纵向侧栏；继承磨砂表面、表面模式、透明度档位、圆角、染色、嵌套分层与无障碍回退，支持吸顶/吸底、固定栏、安全区和窄屏堆叠。
- **通用组件**：新增或完善以下组件与样式契约：
  - 抽屉 `Drawer`（`.ae-drawer`，支持左右侧滑出）；
  - 空状态与错误状态 `EmptyState`（`.ae-empty-state`）；
  - 加载骨架 `Skeleton`（`.ae-skeleton`）与加载指示 `Spinner`（`.ae-spinner`，含小/大尺寸和 orbit、prism、fold、echo 四种纯 CSS 几何变体）；
  - 统计卡 `StatCard`（`.ae-stat`）；
  - 通用列表 `List`（`.ae-list` / `.ae-list-item`）；
  - 表单 `Form` / 字段 `Field`（`.ae-form`、`.ae-field` 及其标签、提示、错误、设置行与操作区）；
  - 详情头图 `DetailHeader`（`.ae-detail-header`）与键值摘要 `Summary`（`.ae-summary`）；
  - 内容面板 `ContentPanel`（`.ae-content-panel`，支持左/中/右对齐）；
  - 确认对话框辅助函数 `Aether.confirm(options)`，返回 `Promise<boolean>`。
- **通用媒体模块**：在 `platforms/web/dist/media/` 提供不绑定具体内容类型的媒体组件，并通过 `Aether.media` 注册 `createPlayer`、`mountTransport`、`mountList` 与 `mountTimedText`；支持播放控制条、迷你播放条、媒体列表与播放队列、时间同步文本，以及 `@askaeth/aether-ui/media/*` npm 子路径。
- **Aether Studio 只读版**：新增独立静态查看器 `studio/`，可经 `file://` 离线浏览概览、令牌、平台映射、差异与边界四个视图；当前只读，不提供编辑、导出或 token 转换，也不进入平台发行包。
- **JVM / Java Swing 基础包**：新增 `platforms/jvm/`，Java 17 + Swing、零外部依赖，对应 `language/v0.1.0` 与本包版本 `0.1.0`，包含 token 映射、表面合成与基础组件及无头渲染验证；已知差异见 [platforms/jvm/README.md](../platforms/jvm/README.md)。
- **版权头与 NOTICE**：`platforms/web/dist/` 下全部 CSS/JS 文件（含 `media/`）顶部统一添加保留式 SPDX 版权头（`/*! Aether UI · Web 0.1.1 / Copyright 2026 AskaEth / SPDX-License-Identifier: Apache-2.0 */`）；`platforms/jvm/src/` 下全部 Java 源文件顶部（`package` 声明之前）统一添加 `Aether UI · JVM 0.1.0 / Copyright 2026 AskaEth / SPDX-License-Identifier: Apache-2.0` 版权头。新增根 `NOTICE` 与内容一致的 `platforms/web/NOTICE`（`Copyright 2026 AskaEth`，Apache License 2.0），随 npm 包与静态发行包分发，组件功能与运行行为不变。
- **发行包白名单**：Web 发行包严格执行文件白名单，仅包含组件运行时（`dist/` 四份核心文件与 `dist/media/` 通用媒体组件）、使用说明（`README.md`）、组件目录（`COMPONENTS.md`）、`LICENSE` 与 `NOTICE`；展示页、组件画廊、产品示例、快速上手页与 Studio 均只保留在源码仓库中。快速上手页已移至 `showcase/quickstart.html` 与 `showcase/quickstart.en.html`。
- **文档与展示**：新增 [组件目录](../platforms/web/COMPONENTS.md) 与 [发行包使用说明](../platforms/web/README.md)，展示中心与示例迁移到 `showcase/` 并补充新增组件示例；统一版本徽标、页脚与文档中的 Web 版本号为 `0.1.1`。

## 视觉与交互修复

- 保留语义色（主操作、危险操作与成功/警告/危险状态提示使用当前色卡的专用配色，不因局部染色丢失语义）。
- 进度条与 Range 控件容器保持透明，不绘制材质、阴影或 `backdrop-filter`，避免在有色卡片上出现多余材质带；滑块轨道仍保留已走过与未走过的语义区分。
- 完善 Spinner 几何变体，并保证变体共用尺寸与颜色变量，在减少动效和高对比/强制颜色下保留可辨静态轮廓。
- `DetailHeader` 使用原创折面玻璃占位图标，配合 `currentColor` 与透明度适配主题和色卡。
- `ContentPanel` 支持 `data-ae-align="left|center|right"`，并对齐标题、正文与操作行；同一组对齐按钮仅保留一个激活状态。
- 媒体播放进度支持点击与拖动定位，时间同步文本支持 `align`（`left` / `center` / `right`，默认 `left`）并输出 `data-ae-align`。
- 其他一致性修复：修正 Range 轨道透明、ContentPanel 对齐按钮保持单项激活与示例页面适配。

## 已知限制

- `PathListEditor` / `CollectionEditor` 尚未提供独立组件与 JS 工厂，可用 `.ae-form`、`.ae-field`、`.ae-input`、`.ae-list` 组合可增删的目录行；如需正式组件，列为后续发行项。
- Web 首版明确用户确认仍未见记录，本发布说明不代替首版确认；0.1.1 是在 0.1.0 基础上的平台修订发布，历史验证记录见 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)。
- Aether Studio 仍为只读阶段，编辑、导出、对比度编辑与平台预览属于后续规划。
- Apple、Android、Windows、Flutter 等平台仍为规划中、未开发；现有映射表仅为设计方向示例。
- JVM / Java Swing 为基础包，组件范围有限，无真实背景模糊、未实现系统字体缩放、无障碍/系统偏好需宿主设置，详见 [platforms/jvm/README.md](../platforms/jvm/README.md)。

## 验证摘要

- 版本引用检查：当前 Web 版本字符串统一为 `0.1.1` / `web/v0.1.1` / `@askaeth/aether-ui@0.1.1`；设计语言 `v0.1.0`、JVM `0.1.0`、历史 `docs/verification-web-v0.1.0.md` 保持原值。
- 发行包检查：`npm pack --dry-run` 显示 `platforms/web/package.json` 版本为 `0.1.1`，包内文件为严格白名单 16 项（含 `NOTICE`，无 showcase/examples/docs/studio，见下节）；静态发行包为 15 个文件（不含 `package.json`）。
- 版权头检查：`platforms/web/dist/` 下 11 个 CSS/JS 文件（含 `media/`）顶部均为保留式 SPDX 版权头，`platforms/jvm/src/` 下 29 个 Java 源文件均在 `package` 声明前带统一版权头；`git diff` 仅包含注释头与文档/白名单更新，无功能逻辑改动。
- JVM 验证：`javac -Xlint:all` 编译通过，无头运行 `AetherUiVerification` 全部 1081 项通过。
- 链接检查：README、docs、platforms/web 与 studio 文档中的相对链接有效；历史验证文档顶部已添加指向本发布说明的链接说明。
- 浏览器检查：在 Chrome 158.0.8127.107（headless）中通过 `file://` 打开 `showcase/index.html`、`showcase/examples/music-streaming/index.html`、`studio/index.html` 与 `showcase/palettes/palettes.html`，确认无脚本或资源报错、无网络请求，并显示 Web 版本 `0.1.1`；CSS/JS 顶部版权注释不破坏解析。
- 历史首版验证：Web v0.1.0 门槛逐项验证结果保留在 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)；本次发布不改变共享 token 与设计语言基线。

## 发行包内容

`npm pack --dry-run` 白名单共 16 项（静态发行包不含 `package.json`，共 15 个文件）：

| 路径 | 内容 |
| --- | --- |
| `package.json` | 包元数据，版本 `0.1.1`，无运行时依赖 |
| `README.md` | 发行包使用说明与加载顺序 |
| `COMPONENTS.md` | 组件目录、需求别名、CSS 类与 API |
| `LICENSE` | Apache License 2.0 |
| `NOTICE` | 版权与许可声明（Aether UI · Copyright 2026 AskaEth） |
| `dist/aether.css` | 完整组件样式，内置设计变量 |
| `dist/aether-tokens.css` | 仅设计变量表 |
| `dist/aether-palettes.css` | 五套柔彩色卡 |
| `dist/aether.js` | 交互增强经典脚本，暴露 `window.Aether` |
| `dist/media/player.js` | 媒体播放核心 |
| `dist/media/transport.css`、`dist/media/transport.js` | 播放控制条与迷你播放条 |
| `dist/media/list.css`、`dist/media/list.js` | 通用媒体列表与播放队列 |
| `dist/media/timed-text.css`、`dist/media/timed-text.js` | 时间同步文本面板 |

`dist/` 下全部 11 个 CSS/JS 文件（含 `media/`）顶部均保留 SPDX 版权头；`NOTICE` 随发行包分发。展示页、组件画廊、示例、快速上手页、Studio、文档目录与测试/验证程序均不随发行包分发。

## 接入与升级

- npm：`npm install @askaeth/aether-ui@0.1.1`；或在打包器中继续从 `@askaeth/aether-ui/aether.css`、`aether-palettes.css`、`aether.js` 与 `media/*` 子路径导入。
- 静态站点：从 `dist/`（含 `dist/media/`）整套复制所需文件，按 `aether.css` → 可选 `aether-tokens.css` / `aether-palettes.css` → `aether.js` → `media/player.js` → 各媒体组件 `.css` 与 `defer` 脚本的顺序加载；继续支持 `file://` 离线打开。
- 从 0.1.0 升级：运行时 API 与文件加载方式向后兼容，无共享设计语言变更；如同时复制静态文件，请整套切换到 0.1.1，避免混用不同版本的 CSS 与脚本。

## 关联文档

- [仓库与交付架构](architecture.md)
- [组件行为](components.md)
- [跨平台设计基础](cross-platform-design-foundation.md)
- [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)
- [Web 发行包使用说明](../platforms/web/README.md)
- [Web 组件目录与 API](../platforms/web/COMPONENTS.md)
- [Aether Studio 只读版说明](../studio/README.md)
- [JVM / Java Swing 基础包](../platforms/jvm/README.md)
