# Aether Web 0.1.2_b 发布说明

**版本对应：设计语言 `language/v0.1.0` ↔ Web 平台 `web/v0.1.2_b`。** npm 包为 `@askaeth/aether-ui@0.1.2_b`，与静态发行包 `web/v0.1.2_b` 使用同一份 `platforms/web/dist/` 运行时且版本同步。本次为 Web 平台的预发布修订版本，设计语言版本仍为 `v0.1.0`，JVM / Java Swing 基础包、Go 核心包与 tools 版本保持 `0.1.0`。

本页记录 Web 平台 0.1.2_b 相对 `web/v0.1.2` 的内容、文档与展示同步、已知限制、验证摘要与发行包内容。0.1.2 的发布说明保留于 [Web 0.1.2 发布说明](release-web-v0.1.2.md)，0.1.1 的发布说明保留于 [Web 0.1.1 发布说明](release-web-v0.1.1.md)，0.1.0 首版确认门槛的历史验证仍见 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)，三者均保持原貌。

## 相对 web/v0.1.2 的变更

- **容器表面开关 `data-ae-container`（默认 `off`）**：`aether.css` 新增容器表面开关，容器型组件默认不再绘制背景、渐变、背景模糊与阴影。受影响的容器包括 `.ae-card`、`.ae-content-panel`、`.ae-topbar`、`.ae-bottombar`、`.ae-sidebar`、`.ae-stat`、`.ae-list`、`.ae-path-editor`、`.ae-empty-state`、`.ae-detail-header`、`.ae-summary`、`.ae-table` 与 `.ae-tabs [role="tablist"]`；其中 `.ae-table` 的表头与行填充同步透明，空间版 `.ae-spatial-panel.ae-card` 的背景伪元素也同步透明。
  - **浮层与控件例外**：按钮、输入框、选择框、开关、复选框、单选、滑块、徽标、提示条等控件，以及 `.ae-menu`、`.ae-dialog`、`.ae-toast` 浮层保持自身表面，不受容器开关影响。
  - **启用与覆盖规则**：在 `<html>` 上设置 `data-ae-container="on"` 可全局启用；单元素上的 `data-ae-container="on"` / `"off"` 局部覆盖根级设置，且只作用于命中容器类或角色的元素自身，不从普通祖先继承——结构卡片可局部开启，其内部列表、表格、标签栏仍保持默认 `off`。由脚本生成的 `.ae-card`（图表卡片、代码卡片、媒体组件卡片）按根级开关决定。
  - **与其他外观轴的关系**：容器开关只决定是否绘制容器外壳，不改变 `data-ae-surface`、`data-ae-transparency`、`data-ae-radius` 与色卡的取值、优先级与回退；减少透明度、高对比与强制颜色回退保持不变。常规模式下关闭表面的容器仍保留 `:focus-visible` 焦点阴影。
- **展示中心与色卡页切换**：
  - 展示中心 `showcase/index.html` 增加「容器表面」开关（默认关闭，可通过 `?container=on` 预置），`showcase/gallery/gallery.js` 同步根级 `data-ae-container` 状态并写入复制的示例代码；组件卡片、示例入口等需要保持可见表面的展示结构显式设置 `data-ae-container="on"`。
  - 色卡页 `showcase/palettes/palettes.html` 增加「容器表面」开关，`palettes.js` 写入根级 `data-ae-container` 并把 `data-ae-container="on"` 写入生成的 HTML 片段；面板显式开启表面。
  - 展示中心示例页（`app-shell`、`dashboard`、`landing`、`monitoring`、`settings`、`table`、`timed-text` 等）与 `showcase/index.html` 为原有卡片、顶栏、侧栏与示例入口补充 `data-ae-container="on"`，保持既有外观；`showcase/quickstart.html` 与 `showcase/quickstart.en.html` 补充容器表面说明与示例。
- **文档同步**：`README.md`、`README.en.md`、`docs/components.md`、`docs/design-language.md`、`platforms/web/README.md` 与 `platforms/web/COMPONENTS.md` 补充 `data-ae-container` 全局属性、默认 `off`、受影响容器、浮层/控件例外、局部覆盖与不继承语义，以及最小标记示例；`docs/components.md` 为各容器组件的用法示例补充 `data-ae-container="on"`。
- **仓库同期 JVM / Go / token-check 进展（不改变 Web 发行内容）**：同一仓库在 `web/v0.1.2` 之后还包含 JVM 高级控件（文本域 `AetherTextArea`、选择器 `AetherSelect`、模态对话框 `AetherDialog`、轻提示队列 `AetherToast`，headless 验证 1471 项）、Go 交互控件扩展（`platforms/go/controls.go` 与渲染测试）、`tools/token-check/check.py` 的 Go 平台校验器（Web 474、JVM 323、Go 450，共 1247 项通过）以及跨平台文档对齐更新。这些变更属于 JVM / Go / tools 各自的交付与验证，版本仍为 `0.1.0`，不进入 Web 发行包，也不改变 Web 运行时文件；Web 侧本次运行时变更仅为 `platforms/web/dist/aether.css` 的容器表面开关。
- **版本标识**：当前 Web 版本引用统一更新为 `0.1.2_b` / `web/v0.1.2_b` / `@askaeth/aether-ui@0.1.2_b`，包括 `platforms/web/package.json`（`version` 与 `description`）、`platforms/web/dist/` 下全部 11 个 CSS/JS 文件顶部的 SPDX 版权头（`Aether UI · Web 0.1.2_b`）、发行包说明与组件目录、架构/组件/跨平台文档、双语 README、根首页 `index.html`、展示中心、色卡页与 Studio 的当前版本标注。

## 已知限制

- Web 首版明确用户确认仍未见记录，本发布说明不代替首版确认；0.1.2_b 是在 0.1.0 与 0.1.2 基础上的 Web 预发布修订，历史验证记录见 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)。
- 容器表面默认 `off` 是相对 0.1.2 的默认行为变化：升级后原有 `.ae-card` 等容器默认不绘制表面，需要可见容器外壳的页面应在根级或单个容器上设置 `data-ae-container="on"`。控件与浮层不受影响。
- Aether Studio 仍为只读阶段，编辑、导出、对比度编辑与平台预览属于后续规划。
- Apple、Android、Windows、Flutter 等平台仍为规划中、未开发；现有映射表仅为设计方向示例。
- JVM / Java Swing 为基础包，无真实背景模糊、未实现系统字体缩放、无障碍/系统偏好需宿主设置，详见 [platforms/jvm/README.md](../platforms/jvm/README.md)。
- Go 包为即时绘制库，无事件循环与动画计时器、内置位图字体仅 ASCII、无真实背景模糊，且尚未实现文本输入、选择器、对话框、轻提示、菜单、表格、图表、代码卡片与 Spatial 2D，详见 [platforms/go/README.md](../platforms/go/README.md)。
- 媒体组件不内置音频资源、流媒体服务或歌词抓取；音量持久化由宿主通过 `onVolumeChange` 与创建选项处理；`mountTransport` 不负责固定定位与安全区；同步文本来自曲目 `timedText` 或自定义 `textKey`。
- 展示页、canonical examples、异步歌词示例与 Studio 仅保留在源码仓库，不随发行包分发。

## 验证摘要

- 版本引用检查：当前 Web 版本字符串在活跃文件（中英文 README、docs、根首页、`platforms/web/`、`showcase/` 与 `studio/`）统一为 `0.1.2_b` / `web/v0.1.2_b` / `@askaeth/aether-ui@0.1.2_b`；除历史文件 `docs/release-web-v0.1.1.md`、`docs/release-web-v0.1.2.md`、`docs/verification-web-v0.1.0.md` 及本说明对上一版本的引用外，无残留当前 Web `0.1.2`（不带 `_b`），也没有 `0.1.2_b_b` 等重复后缀。设计语言 `0.1.0`、JVM / Go / tools `0.1.0` 与 `foundations/tokens.json` 版本未改。
- 版权头检查：`platforms/web/dist/` 下全部 11 个 CSS/JS 文件（含 `media/`）顶部均为保留式 SPDX 版权头 `Aether UI · Web 0.1.2_b`。
- 容器开关检查：M79 计算样式检查 306 项通过（默认 `off` 下受影响容器透明、控件与浮层保持表面、根级启用与元素级覆盖/不继承、`data-ae-surface` / `data-ae-transparency` / `data-ae-radius` 与色卡规则及回退保持不变、焦点阴影保留）；M80 展示中心与色卡页切换及示例页面检查 23 项通过。
- 对齐检查：`python3 tools/token-check/check.py` 通过，检查 1247 项、通过 1247、失败 0（Web 474、JVM 323、Go 450，跳过平台 0 个）。
- 语法与格式检查：`node --check` 通过 `dist/aether.js`、`dist/media/` 下全部脚本、`studio/studio.js`、`showcase/examples/table.js` 与 `showcase/palettes/palettes.js`；`platforms/web/package.json` 与 `showcase/palettes/palettes.json` 可解析。
- 发行包检查：在 `platforms/web` 执行 `npm pack` 生成 `askaeth-aether-ui-0.1.2_b.tgz`，包内共 16 项（含 `NOTICE`，无 showcase/examples/docs/studio，见下节）；静态发行包 `aether-ui-web-v0.1.2_b-dist.tar.gz` 顶层目录为 `aether-ui-web-v0.1.2_b/`，共 15 个文件（不含 `package.json`），解压目录与归档清单一致。
- 本发布未创建或推送远程 tag、未 push、未发布 npm registry；发布资产仅本地打包于 `.tmp/release-v0.1.2_b/`。

## 发行包内容

`npm pack` 白名单共 16 项（静态发行包不含 `package.json`，共 15 个文件）：

| 路径 | 内容 |
| --- | --- |
| `package.json` | 包元数据，版本 `0.1.2_b`，无运行时依赖 |
| `README.md` | 发行包使用说明与加载顺序 |
| `COMPONENTS.md` | 组件目录、需求别名、CSS 类与 API（含当前版本 `0.1.2_b` / `web/v0.1.2_b`） |
| `LICENSE` | Apache License 2.0 |
| `NOTICE` | 版权与许可声明（Aether UI · Copyright 2026 AskaEth） |
| `dist/aether.css` | 完整组件样式，内置设计变量与容器表面开关 |
| `dist/aether-tokens.css` | 仅设计变量表 |
| `dist/aether-palettes.css` | 五套柔彩色卡 |
| `dist/aether.js` | 交互增强经典脚本，暴露 `window.Aether` 与 `Aether.ready` |
| `dist/media/player.js` | 媒体播放核心 |
| `dist/media/transport.css`、`dist/media/transport.js` | 播放控制条与迷你播放条 |
| `dist/media/list.css`、`dist/media/list.js` | 通用媒体列表与播放队列 |
| `dist/media/timed-text.css`、`dist/media/timed-text.js` | 时间同步文本面板 |

`dist/` 下全部 11 个 CSS/JS 文件（含 `media/`）顶部均保留 SPDX 版权头；`NOTICE` 随发行包分发。展示页、组件画廊、示例、快速上手页、Studio、文档目录与测试/验证程序均不随发行包分发。

## 接入与升级

- npm：`npm install @askaeth/aether-ui@0.1.2_b`；或在打包器中继续从 `@askaeth/aether-ui/aether.css`、`aether-palettes.css`、`aether.js` 与 `media/*` 子路径导入。
- 静态站点：从 `dist/`（含 `dist/media/`）整套复制所需文件，按 `aether.css` → 可选 `aether-tokens.css` / `aether-palettes.css` → `aether.js` → `media/player.js` → 各媒体组件 `.css` 与 `defer` 脚本的顺序加载；继续支持 `file://` 离线打开。
- 从 0.1.2 升级：运行时 API、文件结构与加载方式向后兼容。默认行为变化是容器型组件在未设置 `data-ae-container="on"` 时不再绘制容器外壳；如需恢复 0.1.2 的卡片、顶栏、表格等容器表面，在 `<html>` 上设置 `data-ae-container="on"` 全局启用，或在单个容器元素上设置 `data-ae-container="on"` 局部启用（内部容器需各自显式启用）。按钮、输入、徽标等控件及菜单、对话框、Toast 浮层表面不变。如同时复制静态文件，请整套切换到 `0.1.2_b`，避免混用不同版本的 CSS 与脚本。

## 关联文档

- [仓库与交付架构](architecture.md)
- [组件行为](components.md)
- [跨平台设计基础](cross-platform-design-foundation.md)
- [Web 0.1.2 发布说明](release-web-v0.1.2.md)
- [Web 0.1.1 发布说明](release-web-v0.1.1.md)
- [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)
- [Web 发行包使用说明](../platforms/web/README.md)
- [Web 组件目录与 API](../platforms/web/COMPONENTS.md)
- [Aether Studio 只读版说明](../studio/README.md)
- [JVM / Java Swing 基础包](../platforms/jvm/README.md)
- [Go 标准库零依赖包](../platforms/go/README.md)
