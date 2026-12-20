# Aether UI Web · 发行包使用说明

`@askaeth/aether-ui` 是 Aether UI Web 平台的发行包，版本 `0.1.1` 对应 `web/v0.1.1` 与设计语言 `v0.1.0`。发行包只包含组件运行时、使用说明与许可证：`platforms/web/dist/` 的四份核心运行时文件、`dist/media/` 的通用媒体组件、本说明（`README.md`）、组件目录（`COMPONENTS.md`）、`LICENSE` 与 `NOTICE`。`dist/` 下所有 CSS/JS 文件顶部均带有统一的保留式 SPDX 版权头（`Aether UI · Web 0.1.1` / `Copyright 2026 AskaEth` / `SPDX-License-Identifier: Apache-2.0`），`NOTICE` 随 npm 包与静态发行包一同分发。可直接用于静态站点，不需要 Node.js 运行时、服务器、框架或构建步骤，无第三方依赖。

npm 与静态 H5 发行包是同一 Web 平台的两种分发通道，共用同一份 `platforms/web/dist/` 运行时文件，版本同步，不单独引入新的平台版本。展示页、组件画廊、产品示例与快速上手页只保留在源码仓库的 `showcase/` 中，不随 npm 包或静态发行包分发。

## 包内文件

| 路径 | 内容 |
| --- | --- |
| `dist/aether.css` | 完整组件样式，已内置设计变量 |
| `dist/aether-tokens.css` | 仅设计变量表，需要单独引用变量时使用 |
| `dist/aether-palettes.css` | 五套柔彩色卡；在 `aether.css` 之后加载 |
| `dist/aether.js` | 交互增强经典脚本，使用 `defer` 加载，暴露 `window.Aether` |
| `dist/media/player.js` | 通用媒体播放核心，注册 `Aether.media.createPlayer` |
| `dist/media/transport.css`、`dist/media/transport.js` | 播放控制条与迷你播放条，注册 `Aether.media.mountTransport` |
| `dist/media/list.css`、`dist/media/list.js` | 通用媒体列表与播放队列，注册 `Aether.media.mountList` |
| `dist/media/timed-text.css`、`dist/media/timed-text.js` | 时间同步文本面板，注册 `Aether.media.mountTimedText` |
| `README.md` | 本使用说明 |
| `COMPONENTS.md` | 组件目录、需求别名、CSS 类与 `Aether.*` / `Aether.media` API |
| `LICENSE` | Apache License 2.0 |
| `NOTICE` | 版权与许可声明：Aether UI · Copyright 2026 AskaEth · Apache-2.0 |

## 安装与用法一：npm 包

```sh
npm install @askaeth/aether-ui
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
- 通用媒体组件通过 `@askaeth/aether-ui/media/player.js`、`@askaeth/aether-ui/media/transport.css` 等子路径导入；`exports` 提供 `./media/*`。先加载 `aether.css`、`aether.js`，再加载 `player.js`，随后按需加载 `transport` / `list` / `timed-text` 各自的 `.css` 与脚本。
- 完整组件清单与 API 见 [COMPONENTS.md](COMPONENTS.md)。

## 用法二：复制到静态站点

从 `node_modules/@askaeth/aether-ui/dist/`（或静态发行包）复制所需文件到页面同一目录，然后按加载顺序引用：

```html
<link rel="stylesheet" href="./aether.css">
<script src="./aether.js" defer></script>
```

需要色卡时在 `aether.css` 之后再加一行 `<link rel="stylesheet" href="./aether-palettes.css">`。使用通用媒体组件时，把 `dist/media/` 一并复制到页面目录的 `media/`，再按以下顺序加载：

```html
<link rel="stylesheet" href="./media/transport.css">
<script src="./media/player.js" defer></script>
<script src="./media/transport.js" defer></script>
```

完整顺序为：`aether.css`（可选 `aether-tokens.css` / `aether-palettes.css`）→ `aether.js` → `media/player.js` → 各媒体组件同名 `.css` 与 `defer` 脚本（`transport`、`list`、`timed-text`），最后挂载 `Aether.media` 视图。页面继续支持 `file://` 离线直接打开，不需要 CDN、`fetch`、模块加载或本地服务器；音乐流媒体只是媒体组件的一个组合示例，通用组件不绑定具体内容类型。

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

- **表面**：`data-ae-surface` 决定控件和卡片的填充材质与背景模糊，嵌套最多三层并逐层提高背景不透明度。
- **透明度**：`data-ae-transparency` 独立于表面档位；`reduced`、系统减少透明度或高对比偏好、强制颜色以及浏览器不支持背景模糊时，使用实色无模糊回退。
- **色卡**：通过 `data-ae-palette` 切换五套柔彩色卡，与明暗主题独立；图表配色也随色卡和主题更新。
- **圆角**：全局设置 `data-ae-radius`，单个控件、菜单、通知、列表、抽屉、表单与弹层可局部显式指定并自动跟随。
- **染色**：`.ae-tint-mist`、`.ae-tint-iris`、`.ae-tint-peach`、`.ae-tint-mint`。

`aether.js` 使用 `defer` 经典脚本即可在离线 `file://` 页面工作；标签页、对话框与抽屉、下拉增强、图表 `Aether.chart`、代码卡片 `Aether.codeCard`、确认框 `Aether.confirm` 与轻提示 `Aether.toast` 均在页面加载时初始化。`Aether.media` 由 `dist/media/` 下的经典脚本按加载顺序注册：`player.js` 提供 `createPlayer`，`transport.js`、`list.js`、`timed-text.js` 分别追加 `mountTransport`、`mountList`、`mountTimedText`。色彩、表面、圆角、抽屉与媒体组件都兼容减少动效、高对比与强制颜色回退。

## 组件目录

组件中文名称、需求别名（如 MediaPlayer、Drawer、StatCard、SearchField、ConfirmDialog、StatusBadge 等）、CSS 类、`Aether.*` 与 `Aether.media` API、最小用法与组合说明见 [COMPONENTS.md](COMPONENTS.md)。仓库内另提供组件行为与无障碍规范（`docs/components.md`）以及通用媒体组件与音乐流媒体组合示例（`docs/music.md`），这两份文档不随发行包分发。

源码仓库中的快速上手页位于 `showcase/quickstart.html`（中文）与 `showcase/quickstart.en.html`（English），直接引用 `platforms/web/dist/` 的运行时文件，不属于发行包内容。

## 版本与来源

- 源码仓库：<https://github.com/AskaEth/AetherUI>
- GitHub Pages 展示：<https://askaeth.github.io/AetherUI/>
- npm 包 `@askaeth/aether-ui@0.1.1` 与静态发行包 `web/v0.1.1` 同步，文件内容取自同一 `platforms/web/dist/`；回退时请整套切换到上一已验证版本，避免混用不同版本的 CSS 与脚本。
- 展示中心、组件画廊、快速上手页与产品示例仅保留在源码仓库的 `showcase/` 中，不随 npm 包或静态发行包分发。

## 许可

[Apache License 2.0](LICENSE)（`Apache-2.0`）。版权与许可声明见 [NOTICE](NOTICE)；`dist/` 下所有 CSS/JS 文件顶部均保留 SPDX 版权头。
