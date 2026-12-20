# Aether UI Web · npm 分发

`@askaeth/aether-ui` 是 Aether UI Web 平台的 npm 分发包，版本 `0.1.0` 对应 `web/v0.1.0` 与设计语言 `v0.1.0`。包内只有 `platforms/web/dist/` 的运行时文件（含 `dist/media/` 通用媒体组件）、快速上手页、本说明与许可证，可直接用于静态站点，不需要 Node.js 运行时、服务器、框架或构建步骤。

npm 与静态 H5 发行包是同一 Web 平台的两种分发通道，共用同一份 `platforms/web/dist/` 运行时文件，版本同步，不单独引入新的平台版本。发行包不包含 `showcase/` 展示、画廊或产品示例。

## 包内文件

| 路径 | 内容 |
| --- | --- |
| `dist/aether.css` | 完整组件样式，已内置设计变量 |
| `dist/aether-tokens.css` | 仅设计变量表，需要单独引用变量时使用 |
| `dist/aether-palettes.css` | 五套柔彩色卡；在 `aether.css` 之后加载 |
| `dist/aether.js` | 交互增强经典脚本，使用 `defer` 加载，暴露 `window.Aether` |
| `dist/quickstart.html` | 中文离线快速上手页 |
| `dist/quickstart.en.html` | English offline quickstart |
| `dist/media/player.js` | 通用媒体播放核心，注册 `Aether.media.createPlayer` |
| `dist/media/transport.css`、`dist/media/transport.js` | 播放控制条与迷你播放条，注册 `Aether.media.mountTransport` |
| `dist/media/list.css`、`dist/media/list.js` | 通用媒体列表与播放队列，注册 `Aether.media.mountList` |
| `dist/media/timed-text.css`、`dist/media/timed-text.js` | 时间同步文本面板，注册 `Aether.media.mountTimedText` |
| `LICENSE` | Apache License 2.0 |
| `README.md` | 本说明 |

## 安装

```sh
npm install @askaeth/aether-ui
```

也可以用任意方式下载该 npm 包或发行包后，直接取用其中的文件。运行时不依赖包管理器、Node.js 或任何第三方依赖。

## 用法一：打包器直接导入

```js
import '@askaeth/aether-ui/aether.css';
import '@askaeth/aether-ui/aether-palettes.css';
import '@askaeth/aether-ui/aether.js';
```

- 还需要五套色卡时，在 `aether.css` 之后再导入 `aether-palettes.css`。
- 只需要设计变量时，可以改用 `@askaeth/aether-ui/aether-tokens.css`。
- `aether.js` 是经典脚本，导入后注册 `window.Aether`（例如 `Aether.toast(...)`）；`package.json` 已把 CSS 与脚本标记为 `sideEffects`，避免打包器错误摇树。
- 快速上手页可通过 `@askaeth/aether-ui/quickstart.html` 与 `@askaeth/aether-ui/quickstart.en.html` 解析。
- 通用媒体组件可通过 `@askaeth/aether-ui/media/player.js`、`@askaeth/aether-ui/media/transport.css` 等子路径导入；`exports` 已提供 `./media/*`，`sideEffects` 覆盖 `dist/media/*.css` 与 `dist/media/*.js`。

## 用法二：复制到静态站点

从 `node_modules/@askaeth/aether-ui/dist/` 复制所需文件到页面同一目录，然后使用相对路径引用：

```html
<link rel="stylesheet" href="./aether.css">
<script src="./aether.js" defer></script>
```

`aether.css` 已包含设计变量；需要色卡时再加一行 `<link rel="stylesheet" href="./aether-palettes.css">`。使用通用媒体组件时，把 `dist/media/` 一并复制到页面目录的 `media/`，先加载 `aether.css`、`aether.js`，再按 `player.js` → `transport` / `list` / `timed-text`（各自 `.css` 与 `defer` 脚本）的顺序加载，最后挂载 `Aether.media` 视图；音乐流媒体只是其中一个组合示例，详见 [docs/music.md](../../docs/music.md)。也可以直接复制 `quickstart.html` 或 `quickstart.en.html` 到站点中，双击即可试用。页面继续支持 `file://` 离线直接打开，不需要 CDN、`fetch`、模块加载或本地服务器。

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
- **圆角**：全局设置 `data-ae-radius`，单个控件、菜单、通知与弹层可局部显式指定并自动跟随。

`aether.js` 使用 `defer` 经典脚本即可在离线 `file://` 页面工作；标签页、对话框、下拉增强、图表 `Aether.chart`、代码卡片 `Aether.codeCard` 与 `Aether.toast` 均在页面加载时初始化。`Aether.media` 由 `dist/media/` 下的经典脚本按加载顺序注册：`player.js` 提供 `createPlayer`，`transport.js`、`list.js`、`timed-text.js` 分别追加 `mountTransport`、`mountList`、`mountTimedText`。这些是通用媒体组件，不绑定具体内容类型。

## 版本与来源

- 源码仓库：<https://github.com/AskaEth/AetherUI>
- GitHub Pages 展示：<https://askaeth.github.io/AetherUI/>
- npm 包 `@askaeth/aether-ui@0.1.0` 与静态发行包 `web/v0.1.0` 同步，文件内容取自同一 `platforms/web/dist/`；回退时请整套切换到上一已验证版本，避免混用不同版本的 CSS 与脚本。
- 展示中心、组件画廊与产品示例仅保留在源码仓库的 `showcase/` 中，不随 npm 包或静态发行包分发；其中的音乐流媒体示例 `showcase/examples/music-streaming/` 仅保留 `index.html`、`demo.js`、`demo.css` 与 `art/`，页面直接引用 `platforms/web/dist/media/` 的通用组件，并在 `demo.js` 中按音乐场景提供文案与数据。

## 许可

[Apache License 2.0](LICENSE)（`Apache-2.0`）。
