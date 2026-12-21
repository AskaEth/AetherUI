# Aether Web 0.1.3 发布说明

**版本对应：设计语言 `language/v0.1.0` ↔ Web 平台 `web/v0.1.3`。** npm 包为 `@askaeth/aether-ui@0.1.3`，与静态发行包 `web/v0.1.3` 使用同一份 `platforms/web/dist/` 运行时且版本同步。设计语言版本仍为 `v0.1.0`，JVM / Java Swing、Go、Python 与 tools 版本保持 `0.1.0`。

本页记录 Web 平台 0.1.3 相对 `web/v0.1.2_b` 的内容、文档与展示同步、已知限制、验证摘要与发行包内容。0.1.2_b 的发布说明保留于 [Web 0.1.2_b 发布说明](release-web-v0.1.2_b.md)，0.1.2 的发布说明保留于 [Web 0.1.2 发布说明](release-web-v0.1.2.md)，0.1.1 的发布说明保留于 [Web 0.1.1 发布说明](release-web-v0.1.1.md)，0.1.0 首版确认门槛的历史验证仍见 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)，四者均保持原貌。

## 相对 web/v0.1.2_b 的变更

- **FB-16 · `dock` Transport `sound` 槽四列布局修复**：`showcase` 及实际页面中 `dock` 变体的音量区在窄容器或提供队列按钮时出现换行、挤压或溢出。`transport.css` 将 `sound` 槽改为稳定列结构 grid：静音按钮 `auto`、可收缩音量滑块 `minmax(0, 1fr)`、百分比 `auto`，提供 `onOpenQueue` 时队列按钮占第 4 列 `auto`；所有子项 `min-width: 0` 且滑块 `width: 100%`，任意宽度保持同一水平基线、不换行、不溢出。`transport.js` 为 `sound` 子项输出稳定槽位 `data-ae-slot="mute" | "volume" | "volume-value" | "queue"`。容器宽度 ≤759px 时 dock 折行保留 `cover info sound` 行（sound 列 190–230px），≤559px 时 sound 整行显示，不挤压进度与控制区。
- **FB-17 · Transport 进度与音量三层轨道与连续底轨**：进度与音量滑块（`.ae-transport .ae-range`）此前在零缓冲、分段缓冲或 100% 缓冲时缺少连续底轨，出现断线或漂浮条。现在共用三层轨道：已播放主色 `--ae-primary`（按 `--played`）→ 已缓冲分段 `--buffered` / `--ae-buffer-ink`（分段缓冲计算不变）→ 低对比连续底轨 `--ae-transport-base`（支持 `color-mix` 时以 `--ae-line` 24% 透明混合，否则回退 `--ae-border`，深浅色自动适配）。三种缓冲状态下底轨连续不中断、三层可区分；`prefers-contrast: more` 将底轨加深至 48%，`forced-colors` 下已播放 / 已缓冲 / 底轨依次使用系统色 `Highlight` / `ButtonText` / `GrayText`。
- **焦点高光重做（Web / JVM / Go / Python 四端一致）**：键盘焦点由虚线 / 整圈焦点环改为左下角 L 形半边长高光（左边缘下半 50% + 底边缘左半 50%，向中点渐隐），不使用虚线、整圈焦点环或四边阴影。非填充控件保持 primary 主色高光，非法输入改用 danger；主色 / 危险填充按钮与选中 / 开启的开关、复选框、单选等填充控件按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光（约 55%）；非交互容器不绘制焦点框；高对比与强制颜色改用清晰系统实线轮廓。Web 侧同步细节：
  - 范围滑块（含 Transport 进度与音量滑块）键盘焦点改为拇指左下角的 L 形高光（拇指为 primary 填充、按填充明暗自适应），鼠标点击聚焦不显示。
  - 焦点高光以 `background-size` 等属性平滑渐显，去除点击时的底边闪现；按钮焦点 L 高光移到按钮外侧；核心控件、媒体列表、timed-text 与 Transport 的状态过渡改用 `background-color` 等可动画属性并统一缓动。
  - `a.ae-card` 在高对比下保留清晰焦点轮廓；展示中心与色卡页的焦点样式对齐 L 高光语义。
- **Spatial 2D 抗锯齿（2D 仿射姿态）**：面板姿态改用 2D 仿射矩阵（侧栏水平压缩加轻微斜切、摘要卡向横纵轴倾斜、dock 纵向压缩）替代 `perspective` 与 `preserve-3d`，避免 Chrome 3D 透视合成层按约 1× CSS 像素光栅化后再按设备 DPR 放大导致的斜边与圆角台阶；2D 仿射由浏览器按设备像素正常抗锯齿。近层与远层改用 `data-ae-depth` 的 2D 位移（`near` 16、`far` 4 个逻辑单位沿姿态方向平移）保留视差；姿态覆盖变量按面板姿态限定作用域，展开菜单仍抬高堆叠层级；缺少 `translate` 属性或 `:has()` 时回退平面。
- **核心 / 媒体 / showcase 过渡审计**：展示中心各页面（`canonical.css`、`flow.css`、`monitoring.css`、`music-streaming/demo.css`、`gallery/gallery.css`、`home.css`、`palettes/palettes.html` 与中英文快速上手页）统一 hover / click / focus 过渡，并避免无关偏好变更时重放主题图标动画；核心样式与 `media/list.css`、`media/timed-text.css`、`media/transport.css` 同步状态过渡。
- **首页跨平台文案**：根入口 `index.html` 刷新跨平台状态与入口说明，版本徽标、Release / 标签链接与本地发布说明链接同步为 `0.1.3` / `web/v0.1.3` 与 [Web 0.1.3 发布说明](release-web-v0.1.3.md)。
- **文档与 Studio 同步**：`docs/design-language.md`、`docs/components.md`、`docs/cross-platform-design-foundation.md`、`platforms/web/README.md`、`platforms/web/COMPONENTS.md`、双语 README、`index.html` 与 Studio 同步焦点高光规则、容器表面开关、Transport 变体 / 槽位 / 三层轨道与各平台验证计数（JVM 2317 checks、Python 133 tests、token-check 1814 项）。
- **仓库同期跨平台进展（不进入 Web 发行包）**：同一仓库在 `web/v0.1.2_b` 之后补齐 JVM / Java Swing 0.1.0（headless 验证 2317 项）、Go 1.27 标准库零依赖包 0.1.0（`go vet` / `go test` 通过）与 Python 3 标准库零依赖包 0.1.0（`unittest` 133 tests 通过）的内容组件、内容面板、抽屉、骨架 / 加载指示器、布局外壳、数据展示与路径列表编辑器，四端同步焦点高光与容器表面开关语义；`tools/token-check/check.py` 覆盖 Web 474 + JVM 323 + Go 471 + Python 546 = 1814 项全部通过。上述变更属于各平台与工具各自的交付与验证，版本仍为 `0.1.0`，不进入 Web 发行包。
- **版本标识**：当前 Web 版本引用统一更新为 `0.1.3` / `web/v0.1.3` / `@askaeth/aether-ui@0.1.3`，包括 `platforms/web/package.json`（`version` 与 `description`）、`platforms/web/dist/` 下全部 11 个 CSS/JS 文件顶部的 SPDX 版权头（`Aether UI · Web 0.1.3`）、发行包说明与组件目录、架构 / 组件 / 跨平台文档、双语 README、根首页 `index.html`、展示中心、色卡页与 Studio 的当前版本标注与链接。
- **Transport 嵌入式表面选项**：`mountTransport` 新增 `surface: 'card' | 'none'`（默认 `'card'`），`'none'` 在生成的 `.ae-card.ae-transport` 根节点本地设置 `data-ae-container="off"` 并附加 `ae-transport-surface-none`，即使根级开启 `data-ae-container="on"` 也关闭自身容器表面；新增 `showcase/examples/dock-bar.html` / `dock-bar.css` / `dock-bar.js` 停靠底栏示例。

## 已知限制

- Web 首版明确用户确认仍未见记录，本发布说明不代替首版确认；0.1.3 是在 0.1.0、0.1.2 与 0.1.2_b 基础上的 Web 修订，历史验证记录见 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)。
- Aether Studio 仍为只读阶段，编辑、导出、对比度编辑与平台预览属于后续规划。
- Apple、Android、Windows、Flutter 等平台仍为规划中、未开发；现有映射表仅为设计方向示例。
- JVM / Java Swing 为基础包，无真实背景模糊、未实现系统字体缩放、无障碍 / 系统偏好需宿主设置，详见 [platforms/jvm/README.md](../platforms/jvm/README.md)。
- Go 包为即时绘制库，无事件循环与动画计时器、内置位图字体仅 ASCII、无真实背景模糊，详见 [platforms/go/README.md](../platforms/go/README.md)。
- Python 包为即时绘制库，无事件循环与动画计时器、交互状态与过渡 / 定时进度由宿主驱动、位图字体仅 ASCII、无真实背景模糊与背景采样，详见 [platforms/python/README.md](../platforms/python/README.md)。
- 媒体组件不内置音频资源、流媒体服务或歌词抓取；音量持久化由宿主通过 `onVolumeChange` 与创建选项处理；`mountTransport` 不负责固定定位与安全区；同步文本来自曲目 `timedText` 或自定义 `textKey`。
- 展示页、canonical examples、异步歌词示例与 Studio 仅保留在源码仓库，不随发行包分发。

## 验证摘要

- 版本引用检查：当前 Web 版本字符串在活跃文件（中英文 README、docs、根首页、`platforms/web/`、`showcase/` 与 `studio/`）统一为 `0.1.3` / `web/v0.1.3` / `@askaeth/aether-ui@0.1.3`；除历史文件 `docs/release-web-v0.1.1.md`、`docs/release-web-v0.1.2.md`、`docs/release-web-v0.1.2_b.md`、`docs/verification-web-v0.1.0.md`、`platforms/web/CHANGELOG.md` 的 0.1.2_b 及更早历史章节/历史资产说明，以及本说明对上一版本的引用外，活跃文件中无残留 `0.1.2_b`，也没有 `0.1.3_b` 等重复后缀。设计语言 `0.1.0`、JVM / Go / Python / tools `0.1.0` 与 `foundations/tokens.json` 版本未改。
- 版权头检查：`platforms/web/dist/` 下全部 11 个 CSS/JS 文件（含 `media/`）顶部均为保留式 SPDX 版权头 `Aether UI · Web 0.1.3`。
- 对齐检查：`python3 tools/token-check/check.py` 通过，检查 1814 项、通过 1814、失败 0（Web 474、JVM 323、Go 471、Python 546，跳过平台 0 个）。
- 语法与格式检查：`node --check` 通过 `dist/aether.js`、`dist/media/` 下全部脚本（`list.js`、`player.js`、`timed-text.js`、`transport.js`）、`studio/studio.js`、`showcase/examples/table.js` 与 `showcase/palettes/palettes.js`；`platforms/web/package.json` 与 `showcase/palettes/palettes.json` 可解析；`git diff --check` 无空白错误。
- 未改动检查：历史文件 `docs/release-web-v0.1.1.md`、`docs/release-web-v0.1.2.md`、`docs/release-web-v0.1.2_b.md`、`docs/verification-web-v0.1.0.md` 与 `foundations/tokens.json` 未修改；`platforms/web/CHANGELOG.md` 中 0.1.2_b 及更早历史章节保持原样。
- 本发布未创建或推送远程 tag、未 push、未发布 npm registry、未执行打包；发行包内容按 `platforms/web/package.json` 白名单核对（见下节）。

## 发行包内容

npm 白名单共 17 项（含 `package.json`）；静态发行包不含 `package.json`，共 16 个文件（含 `CHANGELOG.md`）：

| 路径 | 内容 |
| --- | --- |
| `package.json` | 包元数据，版本 `0.1.3`，无运行时依赖 |
| `README.md` | 发行包使用说明与加载顺序 |
| `COMPONENTS.md` | 组件目录、需求别名、CSS 类与 API（含当前版本 `0.1.3` / `web/v0.1.3`） |
| `CHANGELOG.md` | 更新日志，含 0.1.3 章节与 0.1.2_b 及更早历史章节 |
| `LICENSE` | Apache License 2.0 |
| `NOTICE` | 版权与许可声明（Aether UI · Copyright 2026 AskaEth） |
| `dist/aether.css` | 完整组件样式，内置设计变量、容器表面开关、L 形焦点高光与 2D 仿射 Spatial 姿态 |
| `dist/aether-tokens.css` | 仅设计变量表 |
| `dist/aether-palettes.css` | 五套柔彩色卡 |
| `dist/aether.js` | 交互增强经典脚本，暴露 `window.Aether` 与 `Aether.ready` |
| `dist/media/player.js` | 媒体播放核心 |
| `dist/media/transport.css`、`dist/media/transport.js` | 播放控制条与迷你播放条，含 `dock` sound 四列布局、三层轨道与嵌入式表面选项 |
| `dist/media/list.css`、`dist/media/list.js` | 通用媒体列表与播放队列 |
| `dist/media/timed-text.css`、`dist/media/timed-text.js` | 时间同步文本面板 |

`dist/` 下全部 11 个 CSS/JS 文件（含 `media/`）顶部均保留 SPDX 版权头 `Aether UI · Web 0.1.3`；`NOTICE` 与 `CHANGELOG.md` 随发行包分发。展示页、组件画廊、示例、快速上手页、Studio、文档目录与测试 / 验证程序均不随发行包分发。

## 接入与升级

- npm：`npm install @askaeth/aether-ui@0.1.3`；或在打包器中继续从 `@askaeth/aether-ui/aether.css`、`aether-palettes.css`、`aether.js` 与 `media/*` 子路径导入。
- 静态站点：从 `dist/`（含 `dist/media/`）整套复制所需文件，按 `aether.css` → 可选 `aether-tokens.css` / `aether-palettes.css` → `aether.js` → `media/player.js` → 各媒体组件 `.css` 与 `defer` 脚本的顺序加载；继续支持 `file://` 离线打开。
- 从 `0.1.2_b` 升级：运行时 API、文件结构与加载方式向后兼容，无共享设计语言版本变更。视觉与交互变化集中在键盘焦点高光（改为左下角 L 形半边长高光，移除虚线 / 整圈焦点环，非法输入用 danger、填充控件按对比自适应）、范围滑块拇指焦点、`dock` Transport `sound` 槽布局与进度 / 音量三层轨道、Spatial 2D 2D 仿射姿态以及核心 / 媒体 / showcase 的状态过渡。如同时复制静态文件，请整套切换到 `0.1.3`，避免混用不同版本的 CSS 与脚本。

## 关联文档

- [仓库与交付架构](architecture.md)
- [组件行为](components.md)
- [跨平台设计基础](cross-platform-design-foundation.md)
- [设计语言](design-language.md)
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
