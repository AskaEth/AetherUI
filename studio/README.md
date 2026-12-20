# Aether Studio · 只读版

本地离线可打开的只读 Studio，用于浏览 Aether 的跨端设计语义、平台映射与差异边界。Studio 是独立的查看器，不参与任何平台的运行时依赖；当前阶段只读，不提供编辑、导出或 token 转换。

## 打开方式

直接用浏览器打开 `studio/index.html`（支持 `file://`），无需 Node、构建步骤、服务器、模块加载、CDN 或 `fetch`。

```text
studio/
  index.html          页面骨架、预览控制与四个视图页签
  studio.css          Studio 布局与只读展示样式
  studio-tokens.js    来自 foundations/tokens.json 的只读数据快照（经典脚本）
  studio.js           视图渲染、预览状态与色卡切换
  README.md           本说明
```

页面引用公共运行时（相对路径）：

```text
../platforms/web/dist/aether.css
../platforms/web/dist/aether-palettes.css   （必须在 aether.css 之后）
../platforms/web/dist/aether.js             （经典脚本，defer）
```

## 数据快照

`studio-tokens.js` 是 `foundations/tokens.json` 的只读副本，以经典脚本形式嵌入，因此 `file://` 下不依赖 `fetch` 读取本地 JSON。快照包含：

- 名称、版本、单位与默认值；
- `themes.light` / `themes.dark` 语义颜色、扩展高光、`fillOpacity` 与阴影；
- `palettes` 五套色卡（`default`、`ice`、`blush`、`twilight`、`midnight`）及 `paletteApi`；
- `materials`、`lighting`、`ambient`、`controlGlass`、`shadowDirectional`；
- `surfaceModes`、`transparencyLevels`、`reducedTransparency`；
- `radius`、`radiusModes`、`density`、`spacing`；
- `typography`、`motion`、`spatial`。

运行时会对快照执行深度冻结，页面中的预览切换只写入根级 `data-ae-*` 属性，不修改快照对象，也不修改 `foundations/tokens.json`。

更新共享 token 后，重新生成快照：

```bash
node -e '
const fs = require("fs");
const data = JSON.parse(fs.readFileSync("foundations/tokens.json", "utf8"));
const header = "/* Aether Studio read-only snapshot of foundations/tokens.json */\n/* Snapshot version: " + data.version + " (" + data.name + "). Embedded as a classic script so file:// needs no fetch. */\n";
fs.writeFileSync("studio/studio-tokens.js", header + "window.AETHER_STUDIO_TOKENS = " + JSON.stringify(data, null, 2) + ";\n");
'
```

## 视图

1. **概览**：版本对应（`language/v0.1.0` → `web/v0.1.2_b`）、平台状态、默认值与单位、七个独立外观控制轴、阅读方式与只读边界。
2. **令牌**：颜色语义与主题扩展值、五套色卡、材质与光照、表面模式（含局部覆盖实时预览与嵌套层次 / 回退）、透明度档位（含局部覆盖实时预览与 `reduced` 回退）、圆角、密度、字体排版与间距、动效。
3. **平台映射**：Web / HTML、CSS、JavaScript 已实现 `web/v0.1.2_b` 的映射与验证；Apple SwiftUI、Android Compose、Windows WinUI、Flutter Dart 标注为「规划中 · 未开发」，仅列出代表 token / 组件映射示例与原生 API 对应。
4. **差异与边界**：共享语义契约与平台适配层、独立控制轴与优先级、Web `data-ae-*` 属性与 CSS 变量映射、未实现平台边界、无障碍与降级差异、Spatial 与透明折砖折射实验轴、只读阶段范围与后续规划。

## 查看状态控制

顶部的预览控制只改变本页查看状态，均映射到 Aether Web 支持的根级属性：

| 控制 | 根级属性 |
| --- | --- |
| 深色主题 | `data-ae-theme="light|dark"` |
| 色卡 | `data-ae-palette="default|ice|blush|twilight|midnight"` |
| 表面模式 | `data-ae-surface="solid|mica|frosted|ultra"` |
| 透明度档位 | `data-ae-transparency="mica|frosted|ultra|reduced"` |
| 全局圆角 | `data-ae-radius="default|subtle|none"` |
| 密度 | `data-ae-density="compact|comfortable|spacious"` |

「恢复默认」会回到快照中的 `defaults`（浅色、`default` 色卡、`frosted` 表面、`mica` 透明度、`default` 圆角、`comfortable` 密度）。色卡卡片上的「预览此色卡」按钮与顶部色卡选择保持同步。

## 只读边界

- 只读阶段不提供编辑、导出、对比度编辑或 token 转换。
- 平台映射中除 Web 外的条目均为设计方向示例，尚未开发、未发布，也没有可导入的包、版本或测试。
- Spatial 2D 与 H5 透明折砖折射属于可选展示 / 实验方向；Spatial 快照默认关闭，折射轴独立于表面材质，不能宣称已是跨端通用实现。
- Studio 不成为运行时依赖，不替代 Web 或其他平台库的发布与验证；共享语义变更需经规范评审进入共享层。

## 验证要点

- 在真实 Chrome 通过 `file://` 打开 `studio/index.html`，确认无脚本 / 资源错误、无网络请求。
- 逐个切换四个视图页签，确认键盘 `Tab` / 方向键 / `Home` / `End` 可用。
- 切换明暗主题、五套色卡、表面模式、透明度档位（含 `reduced`）、圆角与密度，确认状态栏与页面反馈同步。
- 在手机宽度（如 360px / 320px）确认页面无横向溢出；宽映射表在自身容器内滚动。
