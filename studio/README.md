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
  images/             Flutter 和 Rust / Iced 的预览图，各十二组，每组包含浅色宽屏和深色窄屏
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

1. **概览**：版本对应（`language/v0.1.0` → `web/v0.2.0` 与 JVM / Go / Python / Qt `0.1.0`、Unity `0.1.1`；标签 `web/v0.2.0`、`unity/v0.1.1` 与 `qt/v0.1.0`，Unity 0.1.1 的 UPM 安装使用 Git URL `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1` 或 Release 提供的 `com.askaeth.aether-ui-0.1.1.tgz`，见 [Unity 0.1.1 发布说明](../docs/release-unity-v0.1.1.md)）、平台状态（Web、JVM、Go、Python、Unity 和 Qt 已交付，按组件库计为 6 / 16。SwiftUI、Compose、WinUI、Flutter、Rust / Iced 进入开发预览，Unreal Engine 4/5 在规划中，GTK 4、Godot、Avalonia 和 JavaFX 列入后续规划。校验工具不计入平台总数）、默认值与单位、独立外观控制轴与容器表面开关、阅读方式与只读边界。
2. **令牌**：颜色语义与主题扩展值、五套色卡、材质与光照、表面模式（含局部覆盖实时预览与嵌套层次 / 回退）、透明度档位（含局部覆盖实时预览与 `reduced` 回退）、圆角、密度、字体排版与间距、动效。
3. **平台映射**：平台状态总览与各实现详情。Qt Quick [原生画廊截图](../showcase/qt/index.html) 与 [源码接入说明](../platforms/qt/README.md) 对应 `qt/v0.1.0`，三端共用 QML 和 C++ 源码，可在 Linux、Windows 和 macOS 上分别构建。目前仅在 ARM64 Linux 上实测。Web / HTML、CSS、JavaScript `web/v0.2.0`；JVM / Java 17 Swing `v0.1.0`（零外部依赖，`ContainerMode`、顶栏 / 底栏 / 侧栏布局外壳与 `AetherMenu` / `AetherTable` / `AetherCodeCard` / `AetherChart` / `AetherPathListEditor` / `AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader` / `AetherContentPanel` / `AetherDrawer`，以及平面加载元素 `AetherSkeleton` / `AetherSpinner`，headless 验证 2361 项通过）；Go 1.27 标准库 `v0.1.0`（零外部依赖，`ContainerMode`、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherMenu`、`AetherTable`、`AetherCodeCard` / `AetherChart`、`AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader` / `AetherContentPanel` / `AetherDrawer` / `AetherPathListEditor`，以及 `AetherSkeleton` / `AetherSpinner` 与基础 / 高级绘制控件，`go vet` / `go test` 通过）；Python 3 标准库 `v0.1.0`（零第三方依赖 `aether_ui`，`tokens` / `theme` / `palette` / `surface` / `render` / `font` / `inputs` / `overlays` / `content` / `contentpanel` / `patheditor` / `menu` / `table` / `codecard` / `chart` / `layout` / `drawer` / `skeleton` / `spinner` 模块、`ContainerMode` 默认 OFF（`GlassCard`、`AetherTabs` 标签栏、布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`、`AetherDrawer`、`AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader` / `AetherContentPanel` / `AetherPathListEditor` 与 `AetherTable` / `AetherCodeCard` / `AetherChart` 根容器遵循容器开关，支持局部覆盖；`AetherSkeleton` / `AetherSpinner` 为平面加载元素不绘制容器外壳，仅响应局部 surface / transparency / radius 覆盖；控件与 `AetherSelect` 下拉列表 / `AetherDialog` / `AetherToast` / `AetherMenu` 浮层保持自身表面）、`GlassCard` / `AetherButton` / `AetherBadge` / `AetherSwitch` / `AetherLabel` / `AetherCheckbox` / `AetherRadio` / `AetherRadioGroup` / `AetherSlider` / `AetherProgress` / `AetherAlert` / `AetherTabs` / `AetherTextField` / `AetherTextArea` / `AetherSelect` / `AetherDialog` / `AetherToast` / `AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader` / `AetherContentPanel`（`ContentAlign` 左 / 中 / 右、`ContentPanelAction`、`Disabled`） / `AetherPathListEditor` / `AetherMenu` / `AetherTable` / `AetherCodeCard` / `AetherChart` / `AetherTopbar` / `AetherBottombar` / `AetherSidebar` / `AetherDrawer` / `AetherSkeleton` / `AetherSpinner`、`python3 -m aether_ui.showcase` PNG 导出，140 tests 通过）；Unity / C#、UI Toolkit `v0.1.1`（标签 `unity/v0.1.1`，UPM 包 `com.askaeth.aether-ui`，Unity 2022.3，零外部依赖，命名空间 `Aether.UI`，UPM 安装使用 Git URL `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1` 或 Release 提供的 `com.askaeth.aether-ui-0.1.1.tgz`，发布说明见 [Unity 0.1.1 发布说明](../docs/release-unity-v0.1.1.md)、发行包白名单为 `Runtime/`、`README.md`、`CHANGELOG.md`、`LICENSE.md` 与 `NOTICE.md`，`Runtime/Core` 的 token / 五套色卡 / 主题与覆盖 / 表面解析 / 圆角 / 动效与 `Runtime/Components` 完整组件集：首批控件 `AetherCard` / `AetherButton` / `AetherBadge` / `AetherAlert` / `AetherSwitch` / `AetherCheckbox` / `AetherRadio` / `AetherRadioGroup` / `AetherSlider` / `AetherProgress` / `AetherTextField` / `AetherTextArea` / `AetherSelect` / `AetherTabs` / `AetherList`，浮层 `AetherDialog` / `AetherDrawer` / `AetherToast` / `AetherMenu`，布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`，加载 `AetherSkeleton` / `AetherSpinner`，数据 `AetherTable` / `AetherCodeCard` / `AetherChart`，内容 `AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader` / `AetherContentPanel`，路径 `AetherPathListEditor`、媒体 `AetherVideoPlayer`（含直播 UI 模式）与动态动效辅助 `AetherMotion`，Unity Editor 6000.7.1f1 本地批处理通过 11 个套件共 9869 项检查，无真实 backdrop blur / 阴影 / UXML·USS 资源，无代码语法高亮与图表指针 tooltip；`AetherVideoPlayer` 反射后端需宿主启用 `com.unity.modules.video`（不捆绑播放库）、直播无 DVR/直播边缘/无字幕轨道解析）；tools/token-check `v0.1.0`（Web 474 + JVM 323 + Go 471 + Python 546 + 预览端 5 = 1819 项对齐校验，全部通过；Unity 与 Qt 目录暂无校验器，动态跳过并报告）。六张实现卡片展示工具链、组件覆盖、验证方式与限制。Qt 卡片另列构建目标。token-check 卡片列出各平台检查文件、项目数与检查范围。[SwiftUI、Compose、WinUI、Flutter 和 Rust / Iced](../docs/native-preview.md) 各有一张开发预览卡片，列出接入方式与测试限制。前三端各有 16 个组件，后两端各有 66 个组件。Flutter 预览分为[图表](index.html#flutter-charts)、[媒体](index.html#flutter-media)、[内容](index.html#flutter-content)、[导航](index.html#flutter-structure)、[数据](index.html#flutter-data)、[布局](index.html#flutter-layout)、[高级输入](index.html#flutter-pickers)、[导入](index.html#flutter-utilities)、[基础控件](index.html#flutter-controls)、[浮层](index.html#flutter-overlays)、[反馈](index.html#flutter-feedback)和[表单](index.html#flutter-schedule)。截图由组件测试渲染，点击可查看原图。参见[重新生成截图](../platforms/flutter/README.md#重新生成-studio-截图)。Unreal Engine 4/5 标注为「规划中 · 未开发」，仅列出代表 token / 组件映射示例与原生 API 对应。GTK 4、Godot、Avalonia 和 JavaFX 标为「后续规划 · 未开发」。JavaFX 与已交付的 Swing 包分别展示。[Rust / Iced 画廊](index.html#rust)同样可直达单个分类，例如[表单](index.html#rust-forms)、[路径](index.html#rust-files)和[外观](index.html#rust-appearance)。[截图由 Iced 的 tiny-skia 后端生成](../platforms/rust/README.md#重新生成-studio-截图)。
4. **差异与边界**：共享语义契约与平台适配层、独立控制轴与优先级、容器表面开关跨端语义（Web `data-ae-container`、JVM `ContainerMode`、Go `ContainerOff` / `ContainerOn`、Python `ContainerMode` `OFF` / `ON`、Unity `AetherContainerMode` `Off` / `On`、Qt `AetherTheme.containers`，SwiftUI、Compose、WinUI、Flutter 使用主题值及单卡 `container` 参数，Rust / Iced 使用 `Aether.containers` 和 `surface` 的可选参数）、Web `data-ae-*` 属性与 CSS 变量映射、未实现平台边界、无障碍与降级差异、Spatial 与透明折砖折射实验轴、只读阶段范围与后续规划。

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

页面根级另设置 `data-ae-container="on"`，用于保持 Studio 自身的结构卡片、表格与表面模式实时预览可见（与 `showcase/` 展示页一致）；Web 共享的容器表面开关默认仍为 `off`，语义与跨端映射见概览与差异视图。该属性只影响本页呈现，不写入快照或共享 token。

## 只读边界

- 只读阶段不提供编辑、导出、对比度编辑或 token 转换。
- 平台映射中 Web、JVM、Go、Python、Unity 与 Qt 为已交付实现，版本、组件覆盖、验证方式与已知限制以各平台 README 为准；Unity 0.1.1 对应标签 `unity/v0.1.1` 与 UPM 包 `com.askaeth.aether-ui@0.1.1`，UPM 安装使用 Git URL `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1` 或 Release 提供的 `com.askaeth.aether-ui-0.1.1.tgz`（见 [Unity 0.1.1 发布说明](../docs/release-unity-v0.1.1.md)）；SwiftUI、Compose、WinUI、Flutter 和 Rust / Iced 已进入开发预览。Unreal Engine 4/5、GTK 4、Godot、Avalonia 和 JavaFX 尚未开发。
- `tools/token-check` 是只读令牌对齐校验工具（Web 474 + JVM 323 + Go 471 + Python 546 + 预览端 5 = 1819 项，全部通过）；Unity 与 Qt 目录暂无校验器，工具动态跳过并报告，Unity 自身由 `AetherAllTestRunner` 的 11 个套件单独校验。Studio 只展示其检查范围与结果，不执行脚本、不写文件。
- Spatial 2D 与 H5 透明折砖折射属于可选展示 / 实验方向；Spatial 快照默认关闭，折射轴独立于表面材质，不能宣称已是跨端通用实现。
- Studio 不成为运行时依赖，不替代 Web / JVM / Go / Python / Unity / Qt 平台库或 token-check 的发布与验证；共享语义变更需经规范评审进入共享层。

## 验证要点

- 在真实 Chrome 通过 `file://` 打开 `studio/index.html`，确认无脚本 / 资源错误、无网络请求。
- 逐个切换四个视图页签，确认键盘 `Tab` / 方向键 / `Home` / `End` 可用。
- 确认平台映射显示 6 / 16 平台已交付（已交付 6、开发预览 5、规划中 5：Web v0.2.0、JVM v0.1.0、Go v0.1.0、Python v0.1.0、Unity v0.1.1、Qt v0.1.0，JVM headless 验证 2361 项、Python 140 tests 通过、Unity Editor 6000.7.1f1 本地批处理通过 11 个套件共 9869 项检查）与 tools/token-check（Web 474 + JVM 323 + Go 471 + Python 546 + 预览端 5 = 1819 项全部通过；Unity 与 Qt 目录暂无校验器，动态跳过并报告），以及 JVM / Go / Python / Unity / Qt 映射卡片（含 Qt 构建目标和实测范围、JVM `AetherChart` / `AetherPathListEditor` / `AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader` / `AetherContentPanel` / `AetherDrawer` / `AetherSkeleton` / `AetherSpinner`、Go `AetherCodeCard` / `AetherChart` / `AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader` / `AetherContentPanel` / `AetherDrawer` / `AetherSkeleton` / `AetherSpinner` / `AetherPathListEditor`、Python `GlassCard` / `AetherButton` / `AetherBadge` / `AetherSwitch` / `AetherLabel` / `AetherCheckbox` / `AetherRadio` / `AetherRadioGroup` / `AetherSlider` / `AetherProgress` / `AetherAlert` / `AetherTabs` / `AetherTextField` / `AetherTextArea` / `AetherSelect` / `AetherDialog` / `AetherToast` / `AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader` / `AetherContentPanel`（`ContentAlign` 左 / 中 / 右、`ContentPanelAction`、`Disabled`） / `AetherPathListEditor` / `AetherMenu` / `AetherTable` / `AetherCodeCard` / `AetherChart` / `AetherTopbar` / `AetherBottombar` / `AetherSidebar` / `AetherDrawer` / `AetherSkeleton` / `AetherSpinner` 及 showcase 覆盖与限制，`test_contentpanel.py` 12 项，以及 Unity `AetherCard` / `AetherButton` / `AetherBadge` / `AetherAlert` / `AetherSwitch` / `AetherCheckbox` / `AetherRadio` / `AetherRadioGroup` / `AetherSlider` / `AetherProgress` / `AetherTextField` / `AetherTextArea` / `AetherSelect` / `AetherTabs` / `AetherList` 首批控件，`AetherDialog` / `AetherDrawer` / `AetherToast` / `AetherMenu` 浮层、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherSkeleton` / `AetherSpinner` 加载、`AetherTable` / `AetherCodeCard` / `AetherChart` 数据展示、`AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader` / `AetherContentPanel` 内容表面、`AetherPathListEditor` 路径组件、`AetherVideoPlayer` 媒体播放器（玻璃控制栏、直播 UI 与后端接缝）与 `AetherMotion` 动态动效辅助（Enter/Exit/Remove、减少动效、仅动画目标元素自身）、`Runtime/Core` token / 色卡 / 主题 / 表面解析 / 圆角 / 动效与无真实 backdrop blur / 阴影 / UXML·USS 资源、`AetherVideoPlayer` 反射后端依赖宿主启用 `com.unity.modules.video` / 直播无 DVR 与字幕解析等限制）、容器表面开关轴与跨端对照表（JVM 容器含 `AetherContentPanel` / `AetherDrawer`，Go 容器含 `AetherDetailHeader` / `AetherContentPanel` / `AetherDrawer`，Python 容器含 `GlassCard`、`AetherTabs` 标签栏、布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`、`AetherContentPanel`、`AetherDrawer`、内容与路径组件及 `AetherTable` / `AetherCodeCard` / `AetherChart` 根容器，Unity 容器含 `AetherCard`、`AetherTabs` 标签栏、`AetherList`、`AetherDrawer`、布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader` / `AetherContentPanel`、`AetherPathListEditor` 与 `AetherVideoPlayer`，控件与 `AetherSelect` 下拉菜单 / `AetherDialog` / `AetherToast` / `AetherMenu` 浮层保持自身表面，JVM / Go / Python / Unity 骨架与加载指示器为平面元素不绘制容器外壳，`AetherMotion` 为纯辅助类不读取容器轴）；确认概览、平台映射和未实现平台清单均包含 5 个待开发方向，其中 GTK 4、Godot、Avalonia、JavaFX 标为后续规划，均无版本号。确认平台映射包含 Unreal Engine 4/5（C++、Blueprint、UMG / Slate、材质 HLSL）完整映射卡片，状态为「规划中 · 未开发」，无源码 / 包 / 版本 / 测试；Unity 卡片状态为「已实现 · v0.1.1」。
- 确认平台映射卡片与差异边界显示五端焦点高光规则：非填充控件保持 `primary`（非法输入 `danger`），主 / 危险填充按钮与选中 / 开启等填充控件按填充明暗自适应（深色填充配浅色 `onPrimary` / `onDanger` 高光，浅色填充配深色约 55% 半透明高光）。
- 切换明暗主题、五套色卡、表面模式、透明度档位（含 `reduced`）、圆角与密度，确认状态栏与页面反馈同步。
- 在手机宽度（如 360px / 320px）确认页面无横向溢出；宽映射表在自身容器内滚动。
