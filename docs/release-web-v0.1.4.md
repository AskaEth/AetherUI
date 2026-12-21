# Aether Web 0.1.4 发布说明

**版本对应：设计语言 `language/v0.1.0` ↔ Web 平台 `web/v0.1.4`。** npm 包为 `@askaeth/aether-ui@0.1.4`，与静态发行包 `web/v0.1.4` 使用同一份 `platforms/web/dist/` 运行时且版本同步。设计语言版本仍为 `v0.1.0`，JVM / Java Swing、Go、Python 与 tools 版本保持 `0.1.0`。

本页记录 Web 平台 0.1.4 相对 `web/v0.1.3` 的内容、文档与展示同步、已知限制、验证摘要与发行包内容。0.1.3 的发布说明保留于 [Web 0.1.3 发布说明](release-web-v0.1.3.md)，0.1.2_b 的发布说明保留于 [Web 0.1.2_b 发布说明](release-web-v0.1.2_b.md)，0.1.2 的发布说明保留于 [Web 0.1.2 发布说明](release-web-v0.1.2.md)，0.1.1 的发布说明保留于 [Web 0.1.1 发布说明](release-web-v0.1.1.md)，0.1.0 首版确认门槛的历史验证仍见 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)，五者均保持原貌。

## 相对 web/v0.1.3 的变更

- **全局 Aether 玻璃滚动条（M152）**：`aether.css` 与 `aether-tokens.css` 为页面根滚动条与所有 Aether 滚动容器（`.ae-sidebar`、`.ae-dialog`、`.ae-drawer-body`、`.ae-menu`、`.ae-tabs [role="tablist"]`、`.ae-data-scroll`（含图表与代码卡片横向滚动区）、`.ae-media-list-list`、`.ae-timed-text-view` 与 `.ae-textarea`）提供统一滚动条：透明轨道配圆角胶囊半透明柔色 thumb，无可见描边或内阴影；thumb 常态、悬停与激活颜色由 `--ae-primary` 与当前主题/色卡混色得到，随五套色卡与明暗主题自适应，悬停与激活时加深并略微加宽；`data-ae-radius="subtle"` 收至 3px 圆角、`none` 改为直角。WebKit/Chromium 使用 `::-webkit-scrollbar`、`::-webkit-scrollbar-track`、`::-webkit-scrollbar-thumb` 与 `::-webkit-scrollbar-corner` 伪元素，透明 `border` 与 `background-clip: padding-box` 仅用于槽内留白；Firefox 在 `@supports not selector(::-webkit-scrollbar)` 中回退为标准 `scrollbar-width: thin` 与 `scrollbar-color`。`data-ae-transparency="reduced"` / `prefers-reduced-transparency: reduce` 提高 thumb 不透明度，`prefers-contrast: more` 提升对比，`forced-colors: active` 使用系统 `ButtonText` / `Highlight` / `Canvas` 颜色并始终显示系统滚动条；缺少 `color-mix` 时回退为明暗主题对应的半透明实色。设计值可通过 `--ae-scrollbar-size`、`--ae-scrollbar-radius`、`--ae-scrollbar-track`、`--ae-scrollbar-thumb`、`--ae-scrollbar-thumb-hover`、`--ae-scrollbar-thumb-active`、`--ae-scrollbar-thumb-inset`、`--ae-scrollbar-track-inset`、`--ae-scrollbar-panel-inset`、`--ae-scrollbar-control-inset`、`--ae-scrollbar-fade` 与 `--ae-scrollbar-hold` 在根或局部覆盖。新增可选工具类 `.ae-scroll`（`overflow: auto`、`overscroll-behavior: contain` 与 `scrollbar-gutter: stable`）供自定义滚动区预留滚动槽位。
- **滚动条按需显隐（M154）**：滚动条默认隐藏且始终保留滚动槽位，不产生布局跳动。`aether.js` 在捕获阶段监听页面根（`html`）与所有滚动容器的 `scroll` 事件，切换 `data-ae-scrollbar="visible"` / `"idle"`：触发滚动时 0.3s（`--ae-scrollbar-fade`）渐显，停止后暂留 1s（`--ae-scrollbar-hold`）再用 0.3s 渐隐；拖拽 thumb、键盘滚动与程序滚动均触发同一流程，thumb 悬停 / 激活样式与拖拽能力保持可用。Chromium 不以 `transition` / `@keyframes` 重绘伪元素自身属性，因此由宿主元素过渡已注册的 `@property --ae-scrollbar-visibility`（0→1）并在 thumb 的 `color-mix` 中调制透明度；禁用 `@property` 或 `color-mix` 的旧浏览器退化为即时显隐或静态 thumb。`prefers-reduced-motion: reduce` 将 `--ae-scrollbar-fade` 置为 0ms（即时显隐，仍保留 1s 停留）；`forced-colors` 始终显示系统滚动条、不参与自动隐藏；Firefox 使用标准属性以即时切换回退（无渐显渐隐动画、无悬停色与圆角胶囊）。
- **大圆角容器防裁切（M154）**：`::-webkit-scrollbar-track` 使用 `margin: var(--ae-scrollbar-track-inset)` 让轨道两端安全内缩，避免 thumb 在顶部 / 底部极端位置被大圆角容器裁切。面板容器（`.ae-card`、`.ae-content-panel`、`.ae-dialog`、`.ae-sidebar` 等）继承 `--ae-scrollbar-panel-inset`（大圆角 14px、全局 `subtle` 4px、`none` 0），`.ae-menu`、`.ae-tabs [role="tablist"]` 与 `.ae-textarea` 使用 `--ae-scrollbar-control-inset`（4px）；局部 `data-ae-radius` 同步切换内缩量，全局与局部 3×3 圆角矩阵独立生效；恢复局部 `data-ae-radius="default"` 时 thumb 圆角与轨道内缩回到默认值。自定义圆角滚动容器可覆盖 `--ae-scrollbar-track-inset`。
- **组件总览与首页标签（M153）**：展示中心组件画廊（`showcase/gallery/gallery.js` / `gallery.css`）新增「滚动条 Scrollbar」示例，包含纵向 `.ae-scroll` 与横向 `.ae-data-scroll` 演示及显隐、内缩说明；根首页 `index.html` 布局与导航组件概览新增「滚动条 / 滚动容器」标签。
- **文档同步**：`docs/design-language.md`、`docs/components.md`、`platforms/web/README.md` 与 `platforms/web/COMPONENTS.md` 补充全局滚动条外观、五套色卡与明暗 / 圆角自适应、无障碍与降级回退、按需显隐时序、大圆角轨道内缩、可覆盖变量与 `.ae-scroll` 工具类说明；`platforms/web/dist/aether-tokens.css` 新增滚动条设计变量。
- **版本标识**：当前 Web 版本引用统一更新为 `0.1.4` / `web/v0.1.4` / `@askaeth/aether-ui@0.1.4`，包括 `platforms/web/package.json`（`version` 与 `description`）、`platforms/web/dist/` 下全部 11 个 CSS/JS 文件顶部的 SPDX 版权头（`Aether UI · Web 0.1.4`）、发行包说明与组件目录、架构 / 组件 / 跨平台文档、双语 README、根首页 `index.html`、展示中心、色卡页、示例与 Studio 的当前版本标注与链接。

## 已知限制

- Web 首版明确用户确认仍未见记录，本发布说明不代替首版确认；0.1.4 是在 0.1.0、0.1.2、0.1.2_b 与 0.1.3 基础上的 Web 修订，历史验证记录见 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)。
- Aether Studio 仍为只读阶段，编辑、导出、对比度编辑与平台预览属于后续规划。
- Apple、Android、Windows、Flutter 等平台仍为规划中、未开发；现有映射表仅为设计方向示例。
- JVM / Java Swing 为基础包，无真实背景模糊、未实现系统字体缩放、无障碍 / 系统偏好需宿主设置，详见 [platforms/jvm/README.md](../platforms/jvm/README.md)。
- Go 包为即时绘制库，无事件循环与动画计时器、内置位图字体仅 ASCII、无真实背景模糊，详见 [platforms/go/README.md](../platforms/go/README.md)。
- Python 包为即时绘制库，无事件循环与动画计时器、交互状态与过渡 / 定时进度由宿主驱动、位图字体仅 ASCII、无真实背景模糊与背景采样，详见 [platforms/python/README.md](../platforms/python/README.md)。
- 媒体组件不内置音频资源、流媒体服务或歌词抓取；音量持久化由宿主通过 `onVolumeChange` 与创建选项处理；`mountTransport` 不负责固定定位与安全区；同步文本来自曲目 `timedText` 或自定义 `textKey`。
- Firefox 中标准滚动条无法做渐显渐隐动画，显隐为即时切换，不提供悬停色与圆角胶囊；禁用 `@property` 或 `color-mix` 的旧浏览器退化为即时显隐或静态 thumb。
- 展示页、canonical examples、异步歌词示例与 Studio 仅保留在源码仓库，不随发行包分发。

## 验证摘要

- 版本引用检查：当前 Web 版本字符串在活跃文件（中英文 README、docs、根首页、`platforms/web/`、`showcase/` 与 `studio/`）统一为 `0.1.4` / `web/v0.1.4` / `@askaeth/aether-ui@0.1.4`；除历史文件 `docs/release-web-v0.1.1.md`、`docs/release-web-v0.1.2.md`、`docs/release-web-v0.1.2_b.md`、`docs/release-web-v0.1.3.md`、`docs/verification-web-v0.1.0.md`、`platforms/web/CHANGELOG.md` 的 0.1.3 及更早历史章节 / 历史资产说明，以及本说明对上一版本的引用外，活跃文件中无残留 `0.1.3`，也没有 `0.1.4_b` 等重复后缀。设计语言 `0.1.0`、JVM / Go / Python / tools `0.1.0` 与 `foundations/tokens.json` 版本未改。
- 版权头检查：`platforms/web/dist/` 下全部 11 个 CSS/JS 文件（含 `media/`）顶部均为保留式 SPDX 版权头 `Aether UI · Web 0.1.4`。
- 对齐检查：`python3 tools/token-check/check.py` 通过，检查 1814 项、通过 1814、失败 0（Web 474、JVM 323、Go 471、Python 546，跳过平台 0 个）。
- 语法与格式检查：`node --check` 通过 `dist/aether.js`、`dist/media/` 下全部脚本（`list.js`、`player.js`、`timed-text.js`、`transport.js`）、`studio/studio.js`、`showcase/examples/table.js`、`showcase/gallery/gallery.js` 与 `showcase/palettes/palettes.js`；`platforms/web/package.json` 与 `showcase/palettes/palettes.json` 可解析；`git diff --check` 无空白错误。
- 未改动检查：历史文件 `docs/release-web-v0.1.1.md`、`docs/release-web-v0.1.2.md`、`docs/release-web-v0.1.2_b.md`、`docs/release-web-v0.1.3.md`、`docs/verification-web-v0.1.0.md` 与 `foundations/tokens.json` 未修改；`platforms/web/CHANGELOG.md` 中 0.1.3 及更早历史章节保持原样。
- 本发布未创建或推送远程 tag、未 push、未发布 npm registry、未执行打包；发行包内容按 `platforms/web/package.json` 白名单核对（见下节）。

## 发行包内容

npm 白名单共 17 项（含 `package.json`）；静态发行包不含 `package.json`，共 16 个文件（含 `CHANGELOG.md`）：

| 路径 | 内容 |
| --- | --- |
| `package.json` | 包元数据，版本 `0.1.4`，无运行时依赖 |
| `README.md` | 发行包使用说明与加载顺序 |
| `COMPONENTS.md` | 组件目录、需求别名、CSS 类与 API（含当前版本 `0.1.4` / `web/v0.1.4`） |
| `CHANGELOG.md` | 更新日志，含 0.1.4 章节与 0.1.3 及更早历史章节 |
| `LICENSE` | Apache License 2.0 |
| `NOTICE` | 版权与许可声明（Aether UI · Copyright 2026 AskaEth） |
| `dist/aether.css` | 完整组件样式，内置设计变量、全局 Aether 玻璃滚动条、滚动条按需显隐与大圆角轨道内缩、容器表面开关、L 形焦点高光与 2D 仿射 Spatial 姿态 |
| `dist/aether-tokens.css` | 仅设计变量表（含滚动条变量） |
| `dist/aether-palettes.css` | 五套柔彩色卡 |
| `dist/aether.js` | 交互增强经典脚本，暴露 `window.Aether` 与 `Aether.ready`，含滚动条按需显隐监听 |
| `dist/media/player.js` | 媒体播放核心 |
| `dist/media/transport.css`、`dist/media/transport.js` | 播放控制条与迷你播放条，含 `dock` sound 四列布局、三层轨道与嵌入式表面选项 |
| `dist/media/list.css`、`dist/media/list.js` | 通用媒体列表与播放队列 |
| `dist/media/timed-text.css`、`dist/media/timed-text.js` | 时间同步文本面板 |

`dist/` 下全部 11 个 CSS/JS 文件（含 `media/`）顶部均保留 SPDX 版权头 `Aether UI · Web 0.1.4`；`NOTICE` 与 `CHANGELOG.md` 随发行包分发。展示页、组件画廊、示例、快速上手页、Studio、文档目录与测试 / 验证程序均不随发行包分发。

## 接入与升级

- npm：`npm install @askaeth/aether-ui@0.1.4`；或在打包器中继续从 `@askaeth/aether-ui/aether.css`、`aether-palettes.css`、`aether.js` 与 `media/*` 子路径导入。
- 静态站点：从 `dist/`（含 `dist/media/`）整套复制所需文件，按 `aether.css` → 可选 `aether-tokens.css` / `aether-palettes.css` → `aether.js` → `media/player.js` → 各媒体组件 `.css` 与 `defer` 脚本的顺序加载；继续支持 `file://` 离线打开。
- 从 `0.1.3` 升级：运行时 API、文件结构与加载方式向后兼容，无共享设计语言版本变更。视觉与交互变化集中在全局 Aether 玻璃滚动条（透明轨道、圆角胶囊柔色 thumb、五套色卡与明暗 / 圆角自适应）、滚动时 0.3s 渐显 / 停止 1s 后 0.3s 渐隐的按需显隐以及大圆角容器轨道内缩；Firefox 以即时显隐回退。如同时复制静态文件，请整套切换到 `0.1.4`，避免混用不同版本的 CSS 与脚本。

## 关联文档

- [仓库与交付架构](architecture.md)
- [组件行为](components.md)
- [跨平台设计基础](cross-platform-design-foundation.md)
- [设计语言](design-language.md)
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
