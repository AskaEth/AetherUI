# Aether 仓库与交付架构

**跨平台设计原则、共享语义契约与各端映射边界以[《Aether 跨平台设计基础》](cross-platform-design-foundation.md)为权威基线；**本页补充仓库目录、工程交付、版本和首版流程，不以 Web 的 CSS/DOM API 定义跨平台规范。

**版本对应关系：Aether 设计语言 v0.1.0 → Aether Web v0.1.4、JVM 0.1.0、Go 0.1.0、Python 0.1.0、tools 0.1.0。** 一个仓库维护共享决策；各平台选择原生工具链、验证方式、版本号和发布时间。Web 是第一个可运行的参考实现。

## 文件与依赖方向

| 位置 | 负责什么 | 谁使用 |
| --- | --- | --- |
| [foundations/tokens.json](../foundations/tokens.json) | 可转换的语义设计值及语言版本 | 各平台适配者、设计评审 |
| [设计语言](design-language.md) / [组件行为](components.md) | 用量、组合、状态、可访问性和退化策略 | 设计与开发共同维护 |
| [platforms/web/dist/](../platforms/web/dist/) | 手写静态分发文件：`aether.css`、`aether.js`、`aether-tokens.css`、`aether-palettes.css` 与 `media/` 通用媒体组件；所有 CSS/JS 文件顶部带保留式 SPDX 版权头（`Aether UI · Web 0.1.4` / `Copyright 2026 AskaEth` / `Apache-2.0`） | Web 页面直接引用、发行包与 npm 包 |
| [platforms/web/package.json](../platforms/web/package.json)、[platforms/web/README.md](../platforms/web/README.md)、[platforms/web/COMPONENTS.md](../platforms/web/COMPONENTS.md) 与 [platforms/web/CHANGELOG.md](../platforms/web/CHANGELOG.md) | 发行包封装、使用说明、组件目录与更新日志（`@askaeth/aether-ui@0.1.4`）；复用 `platforms/web/dist/` 运行时文件，不另设实现；[NOTICE](../platforms/web/NOTICE) 与根 [NOTICE](../NOTICE) 内容一致；每次发版必须更新并携带更新日志 | npm 接入者、发布维护者 |
| [platforms/jvm/](../platforms/jvm/) | Java Swing 包源码：`aether.ui` 包（token、表面合成与绘制、`ContainerMode` 容器表面开关（`GlassCard`、`AetherTabs` 标签栏、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherPathListEditor`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`；`AetherSkeleton` / `AetherSpinner` 不绘制容器外壳）、卡片/按钮/徽标/开关/标签、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、单行输入框、多行文本域、下拉选择器、复选框、单选/互斥组、滑块、进度条、提示条、标签页、菜单、数据表、代码卡片、图表、路径列表编辑器、空状态、统计卡、摘要、详情页头、内容面板、抽屉面板、加载骨架、加载指示器、模态对话框叠层与轻提示队列）、示例与无头验证程序，零外部依赖；Java 源文件顶部带统一 SPDX 版权头（`Aether UI · JVM 0.1.0` / `Copyright 2026 AskaEth` / `Apache-2.0`）；headless 验证 2317 项；详见 [说明](../platforms/jvm/README.md) | JVM 应用接入者、平台验证 |
| [platforms/go/](../platforms/go/) | Go 1.27 标准库零外部依赖包：模块 `github.com/AskaEth/AetherUI/platforms/go`，包 `aetherui`，提供 token/色卡/主题、表面解析、`ContainerMode` 容器表面开关（卡片、标签栏、顶栏/底栏/侧栏布局外壳、数据表、代码卡片、图表、空状态、统计卡、摘要、详情页头、内容面板、抽屉 `AetherDrawer`（容器表面组件）与路径列表编辑器；加载骨架/指示器不绘制容器外壳）、基于 `image/draw` 的绘制核心与控件（卡片、按钮、徽标、开关、标签、复选框、单选/互斥组、滑块、进度条、提示条、标签页、单行输入框、多行文本域、选择器、菜单、数据表、代码卡片、图表、内容组件（空状态、统计卡、摘要、详情页头）、内容面板、抽屉面板、加载骨架、加载指示器、路径列表编辑器、顶栏/底栏/侧栏布局外壳、对话框、轻提示）、`cmd/showcase` PNG 导出示例及 `tokens_test.go` / `render_test.go`；`go vet ./...` 与 `go test ./...` 通过（tokens/表面/容器开关对齐与渲染断言，覆盖布局外壳、菜单、表格、代码卡片、图表、内容组件、详情页头/内容面板/抽屉、加载骨架/指示器、路径编辑器与输入/浮层控件），详见 [说明](../platforms/go/README.md) | Go 应用接入者、平台验证 |
| [platforms/python/](../platforms/python/) | Python 3 标准库零外部依赖包（0.1.0）：包 `aether_ui`，源码位于 `platforms/python/aether_ui/`，提供 token/色卡/主题、表面解析、`ContainerMode` 容器表面开关（`GlassCard`、`AetherTabs` 标签栏、布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`、`AetherDrawer`、`AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader`、`AetherContentPanel`、`AetherPathListEditor`、`AetherTable`、`AetherCodeCard` 与 `AetherChart` 的根/容器外壳；默认 `OFF`，局部覆盖优先；`AetherSkeleton` / `AetherSpinner` 为平面加载元素、不绘制容器外壳；`AetherMenu`、`AetherSelect` 下拉、`AetherDialog` 与 `AetherToast` 浮层及按钮/输入/开关/滑块/徽标/提示条等控件保持自身表面）、纯标准库 RGBA Canvas 绘制核心（圆角 SDF 抗锯齿、单向柔影、洗色、高光、左下角 L 形焦点高光、环境背景与 PNG 编码器）、内置 5×7 位图字体、基础组件（`GlassCard`、`AetherButton`、`AetherBadge`、`AetherSwitch`、`AetherLabel`）、交互控件（`AetherCheckbox`、`AetherRadio` / `AetherRadioGroup`、`AetherSlider`、`AetherProgress`、`AetherAlert`、`AetherTabs`）、高级输入与浮层（`AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherDialog`、`AetherToast`）、内容与路径（`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`（含 `ContentAlign`）、`AetherPathListEditor`）、数据展示（`AetherMenu`、`AetherTable`、`AetherCodeCard`、`AetherChart`）与布局/加载（`AetherTopbar`、`AetherBottombar`、`AetherSidebar`、`AetherDrawer`、`AetherSkeleton`、`AetherSpinner`）、`showcase` PNG 导出示例（`python3 -m aether_ui.showcase` 或 `python3 -m aether_ui`，含内容、数据展示、布局、抽屉与加载卡片）；`tests/` 使用 `unittest` 验证 133 项（tokens.json 对齐、渲染像素、各组件状态/局部覆盖/`ContainerMode`/浮层表面与零第三方依赖检查），详见 [说明](../platforms/python/README.md) | Python 应用接入者、平台验证 |
| [tools/token-check/](../tools/token-check/) | Python 3 标准库零外部依赖只读令牌对齐校验脚本 `check.py`：读取 `foundations/tokens.json` 校验 Web / JVM / Go / Python，当前共 1814 项通过（Web 474、JVM 323、Go 471、Python 546）；动态发现 `platforms/` 目录，未实现校验器的平台跳过并报告；详见 [说明](../tools/token-check/README.md) | 发布前校验、CI 接入 |
| [studio/](../studio/) | Aether Studio 只读版静态应用（`index.html`、`studio.css`、`studio.js`、`studio-tokens.js`）与 [说明](../studio/README.md)：四个视图浏览跨端语义、平台映射与边界 | 设计评审、开发与接入者；不进入平台发行包 |
| [showcase/index.html](../showcase/index.html) 和 [showcase/gallery/](../showcase/gallery/) | 离线展示、组件用法、基础对照 | 设计评审与接入者 |
| [showcase/quickstart.html](../showcase/quickstart.html) 与 [showcase/quickstart.en.html](../showcase/quickstart.en.html) | 中英文离线快速上手页，引用 `platforms/web/dist/` 运行时；保留在源码仓库展示页中，不进入发行包 | 首次接入者、设计评审 |
| [showcase/palettes/](../showcase/palettes/) | 色卡、主题、透明度与圆角预览页 | 设计评审与接入者 |
| [showcase/examples/](../showcase/examples/)（包括 [music-streaming](../showcase/examples/music-streaming/index.html)） | 使用公共库的独立产品场景；所有 Web 页面继续共用 `platforms/web/dist/` | 组合验证与应用参考 |
| [根入口](../index.html)（样式 [showcase/home.css](../showcase/home.css)）和 [README](../README.md) | 产品首页：品牌与柔彩磨砂主视觉、核心能力概览（表面、色卡、圆角、跨平台状态、组件概览）；链接展示中心、Aether Studio、快速上手、柔彩色卡、示例场景与 GitHub 入口；README 提供离线接入说明 | 首次使用者 |
| [Web 0.1.0 验证记录](verification-web-v0.1.0.md) | 记录 Web v0.1.0 首版门槛逐项验证的日期、环境、结论与待确认事项（历史首版记录） | 评审、发布与接入者 |
| [Web 0.1.4 发布说明](release-web-v0.1.4.md) | Web v0.1.4 版本对应、变更、修复、已知限制、验证摘要与发行包内容 | 评审、发布与接入者 |
| [Web 更新日志](../platforms/web/CHANGELOG.md) | 按版本记录 Web 平台的新增、变更、修复与说明（最新版本在前），随每次发版发行包分发 | 评审、发布与接入者 |

## 源码仓库与发行包边界

源码仓库保留 `showcase/` 用于 GitHub Pages 展示、设计评审与组合验证：组件总览、色卡预览、产品示例与中英文快速上手页都引用 `platforms/web/dist/` 的运行时文件，但不随发行包分发。发行包仅取 `platforms/web/dist/` 中的运行时文件（`aether.css`、`aether-tokens.css`、`aether-palettes.css`、`aether.js` 与 `media/` 通用媒体组件 CSS/JS）、使用说明（`platforms/web/README.md`）、[组件目录](../platforms/web/COMPONENTS.md)、[更新日志](../platforms/web/CHANGELOG.md)、[许可证](../LICENSE)与 [NOTICE](../NOTICE)；`dist/` 下所有 CSS/JS 文件顶部带保留式 SPDX 版权头，`platforms/web/package.json` 的 `files` 白名单严格限定这些文件（npm 包 17 项，含 `package.json`；静态发行包 16 个文件），不含快速上手页、示例、展示页、文档目录或 Studio。每次发版归档（静态归档与 npm 包）必须包含 `platforms/web/CHANGELOG.md`。根目录 `index.html` 是产品首页，引用 `platforms/web/dist/` 运行时与 `showcase/gallery/` 现成资源，使用 `showcase/home.css` 呈现品牌主视觉与核心能力概览，并链接展示中心、Aether Studio、快速上手、柔彩色卡与示例场景；仍为纯静态页面，相对路径同时适用于 `file://` 与 GitHub Pages 根路径。

仓库历史中的 `start.md` 初稿记录设计来源。现行规范以[柔彩磨砂设计语言](design-language.md)为准，首版采用浏览器原生 HTML、CSS、JavaScript 与本地资源。展示和示例依赖 `platforms/web/dist/`，组件库独立于页面；布局、搜索、主题按钮和业务状态归页面。`file://` 下使用相对路径与经典脚本 `defer`，无需 CDN、`fetch`、模块加载、框架、服务器、Node.js 或任何构建步骤。

## 设计值如何转换

`tokens.json` 采用项目自己的 JSON 结构，字段名和语义是跨端契约。首版人工同步至 Web；页面只加载静态分发文件。后续转换器按下列步骤工作：

1. **选模式**。读取 `version` 与 `defaults`。按 `themes.light` 或 `themes.dark` 取完整角色表，`density` 独立决定控件高度与卡片内边距。应用显式主题优先，缺省使用浅色与舒适密度。减少动效和透明度取用户与系统中限制更强的一方。
2. **解析值**。颜色是 sRGB `#RRGGBB`，不透明度为 0–1。长度为逻辑单位，时间为毫秒，`ease` 为三次贝塞尔曲线两控制点的四个坐标。`typography.font` 为有序字体候选，原生端取当地系统界面字体；`roles` 为字号、行高和字重。`spacing` 是推荐间距刻度。
3. **组合材质**。`defaults.material` 为 `frosted`。例如暗色磨砂：`materials.frosted.colorRole` 指向 `themes.dark.color.surface`，填充不透明度取 `themes.dark.fillOpacity.frosted`，模糊半径参考 `materials.frosted.blur`。按 `ambient.tintPairs` 和 `ambient.tintOpacity` 叠加轻柔渐变，默认以雾蓝和浅粉为主。用 `lighting` 指定的左上柔光提亮表面，阴影只向外投射；`ambient.blurReference` 仅供远景色块参考。阴影数组从近到远，每层给出水平和垂直偏移、模糊、扩散、颜色与不透明度；单层实现保留普通与浮层的相对高差。无背景采样能力或降低透明时按 `reducedTransparency` 覆盖为不透明、模糊 0，保留面内染色和状态反馈；强制颜色使用系统角色。
4. **映射并检查**。Web 颜色角色由驼峰转短横线并加 `--ae-`，例如 `onPrimary` → `--ae-on-primary`。`radius.md` → `--ae-radius-md: 12px`，`radius.xl` → `--ae-radius-xl: 24px`，`shadow` → `--ae-shadow`，`typography.font` → `--ae-font`，`motion.fast/slow` → `--ae-fast/slow`（140 / 220 ms），减少动效取 0。`controlGlass` 定义着色控件的底色和填充比例；降低透明度时统一回到不透明语义色。`defaults.radius` 为页面初始档位；每个控件按显式等级、页面等级的顺序选择 `radiusModes`，同一控件的装饰同步。场景排版与间距刻度供页面选用。容器表面开关按共享语义映射为 Web `data-ae-container="on|off"`、JVM `ContainerMode.ON/OFF`、Go `ContainerOn/ContainerOff`、Python `ContainerMode.ON/OFF`：默认关闭、局部覆盖优先、不向普通子元素继承，控件与菜单/对话框/Toast 浮层保持自身表面（详见[跨平台设计基础](cross-platform-design-foundation.md) 4.3 与[设计语言](design-language.md)）。核对独立变量表与组件 CSS 内置变量一致。当前 Web、JVM、Go 与 Python 的 token 均为人工映射；平台自带的逐项校验（JVM `AetherUiVerification`、Go `tokens_test.go`、Python `unittest`）与 `tools/token-check/check.py` 共同核对共享值。

例如浅色模式用 `text` 配 `surface` 约 16.0:1，`onPrimary` 配 `primary` 约 7.6:1。保留 `border` 作为低对比轨道底色，`line` 用于开关底色等强提示；常规层级用渐变柔光和漫射阴影区分。渐变、高光、遮罩和玻璃会改变最终颜色，组件层按[实际背景验收](components.md)。

## 平台实施与测试

未来新增平台时按需创建 `platforms/<平台>/`，在其中管理源码、映射、原生示例、测试及包描述。各端从同一版规范实现，不跨目录导入另一端运行时。下表除 Web、JVM、Go 与 Python 四个已实现平台外，是 Apple、Android、Windows、Flutter、Unity 与 Unreal Engine 4/5 六个规划平台的选型示例（已实现 4、规划中 6，共 4 / 10），具体平台和顺序待确认。

| 平台 / 语言 | 原生映射与交付示例 | 平台专项验证 |
| --- | --- | --- |
| Web / HTML、CSS、JS | CSS px 与可缩放字号、原生 `button` / `dialog` / `details`，分发静态文件与 npm 包 `@askaeth/aether-ui@0.1.4` | Chrome 断网双击、键盘与读屏、缩放、强制颜色、无背景模糊 |
| JVM / Java | JDK 17、Swing 零外部依赖；`platforms/jvm/` 源码包提供 `aether.ui` 的 token、表面合成、`ContainerMode` 容器表面开关（含路径列表编辑器、空状态/统计卡/摘要/详情页头、内容面板与抽屉面板；加载骨架/指示器不读取容器轴）与 `AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、卡片/按钮/徽标/开关/标签、输入框/文本域/选择器、复选框/单选/滑块/进度条/提示条/标签页、菜单/数据表/代码卡片/图表/路径列表编辑器、空状态/统计卡/摘要/详情页头/内容面板/抽屉面板/加载骨架/加载指示器、模态对话框叠层与轻提示 | headless `BufferedImage` 渲染验证（2317 项）与 token 对齐；无真实背景模糊、字体缩放、布局外壳定位/响应式、菜单子菜单/表格排序分页/代码卡片词法着色/图表自绘数据表与路径列表编辑器行控件重建、内容组件与内容面板纯文本自绘（无 SVG 占位与响应式字号、摘要条目单行省略、详情头封面由宿主提供 `BufferedImage`）、抽屉为内联 Swing 面板而非原生 `JDialog`、加载骨架/指示器为 Java2D 近似等未覆盖范围、完整无障碍探测及对话框/Toast 宿主承载等已知差异见 [platforms/jvm/README.md](../platforms/jvm/README.md) |
| Go / Go 1.27 标准库 | 零外部依赖模块 `github.com/AskaEth/AetherUI/platforms/go`（包 `aetherui`）：token/色卡/主题、`ResolveSurface` 表面解析、`ContainerMode` 容器表面开关（卡片/标签栏/顶栏/底栏/侧栏布局外壳/数据表/代码卡片/图表/空状态/统计卡/摘要/详情页头/内容面板/抽屉 `AetherDrawer`（容器表面组件）/路径列表编辑器；加载骨架/指示器不绘制容器外壳）、`image/draw` 玻璃绘制核心与控件（卡片/按钮/徽标/开关/标签/复选框/单选/滑块/进度条/提示条/标签页/输入框/文本域/选择器/菜单/数据表/代码卡片/图表/内容组件（空状态/统计卡/摘要/详情页头）/内容面板/抽屉面板/加载骨架/加载指示器/路径列表编辑器/顶栏/底栏/侧栏布局外壳/对话框/轻提示），另有 `cmd/showcase` PNG 导出示例 | `go vet ./...` 与 `go test ./...`（`tokens.json` 逐项校验、表面/容器开关解析与渲染断言，覆盖布局外壳、菜单、表格、代码卡片、图表、内容组件、详情页头/内容面板/抽屉、加载骨架/指示器、路径编辑器、输入控件与浮层）；无事件循环与动画计时器、输入控件为绘制层、布局外壳子项为轻量项、菜单/表格/代码卡片/图表/内容组件/详情页头/内容面板/加载骨架/加载指示器/路径编辑器为即时绘制（内容组件内置几何图标/封面几何占位、不内嵌子控件，详情头封面 `image.Image` 由宿主提供，路径编辑器不含原生输入/滚动/键盘事件并由宿主推进过渡进度，骨架/指示器进度由宿主写入，抽屉面板不含计时器/动画循环与子组件树、`OpenProgress` 由宿主推进、`Body` 折行文本超出高度只绘制完整可见行、内部滚动与子控件由宿主在 `BodyBounds()` 内承担、关闭与页脚仅形状与可访问辅助，不含点击/焦点陷阱/键盘分发）、位图字体仅 ASCII、无真实背景模糊等已知限制见 [platforms/go/README.md](../platforms/go/README.md) |
| Python / Python 3 标准库 | 零第三方依赖包 `aether_ui`（`platforms/python/`）：token/色卡/主题、`resolve_surface` 表面解析、`ContainerMode` 容器表面开关（`GlassCard`、`AetherTabs` 标签栏、布局外壳 `AetherTopbar`/`AetherBottombar`/`AetherSidebar`、`AetherDrawer`、`AetherEmptyState`/`AetherStat`/`AetherSummary`/`AetherDetailHeader`/`AetherContentPanel`、`AetherPathListEditor`、`AetherTable`、`AetherCodeCard` 与 `AetherChart` 的根/容器外壳；默认 `OFF`，局部覆盖优先）、纯标准库 RGBA Canvas 绘制核心与内置 5×7 位图字体、基础组件（`GlassCard`/`AetherButton`/`AetherBadge`/`AetherSwitch`/`AetherLabel`）、交互控件（`AetherCheckbox`/`AetherRadio` + `AetherRadioGroup`/`AetherSlider`/`AetherProgress`/`AetherAlert`/`AetherTabs`）、高级输入与浮层（`AetherTextField`/`AetherTextArea`/`AetherSelect`/`AetherDialog`/`AetherToast`）、内容与路径（`AetherEmptyState`/`AetherStat`/`AetherSummary`/`AetherDetailHeader`/`AetherContentPanel`（含 `ContentAlign`）/`AetherPathListEditor`）、数据展示（`AetherMenu`/`AetherTable`/`AetherCodeCard`/`AetherChart`）与布局/加载（`AetherTopbar`/`AetherBottombar`/`AetherSidebar`/`AetherDrawer`/`AetherSkeleton`/`AetherSpinner`），另有 `showcase` PNG 导出示例（含内容、数据展示、布局、抽屉与加载卡片） | `unittest` 133 项（读取 `foundations/tokens.json` 逐项校验、渲染像素/各组件状态/局部覆盖/`ContainerMode`/浮层表面、SPDX 头与零第三方依赖检查）；无事件循环与动画计时器、交互状态与过渡/定时进度由宿主驱动、位图字体仅 ASCII（非 ASCII 为占位方框）、`AetherContentPanel` 为即时绘制（不内嵌子组件树或点击事件，宿主通过 `action_bounds()` 命中操作按钮）、布局外壳与抽屉为轻量即时绘制（子项为轻量标签、抽屉正文为折行文本）、骨架与加载指示器为静态即时绘制、无真实背景模糊与背景采样、`Canvas` 不提供撤销/图层/文本选择/滚动/命中测试、`ContainerMode` 作用于 `GlassCard`/`AetherTabs`/布局外壳/`AetherDrawer`/内容组件（含 `AetherContentPanel`）/`AetherPathListEditor`/`AetherTable`/`AetherCodeCard`/`AetherChart`（`AetherSkeleton`/`AetherSpinner` 平面元素忽略；菜单、下拉、对话框、Toast 浮层与控件保持自身表面）等已知限制见 [platforms/python/README.md](../platforms/python/README.md) |
| Apple / Swift | SwiftUI `Color`、点、动态字体、`Button` / `Toggle` / `sheet`，Swift Package | VoiceOver、动态字体、减少透明度、键盘焦点、安全区 |
| Android / Kotlin | Compose 颜色、dp / sp、`Switch` / `AlertDialog`，AAR | TalkBack、系统返回、48 dp 触控热区、系统字号、低性能设备实色回退 |
| 桌面 / C# | WinUI 主题资源、有效像素、`Button` / `ContentDialog`，NuGet 包 | 键盘导航、讲述人、DPI 变化、系统高对比与透明效果开关 |
| 跨端客户端 / Dart | Flutter `ThemeExtension`、逻辑像素、`Semantics`、`showDialog`，Dart 包 | 平台文本缩放、语义树、路由返回、不同像素密度的视觉快照 |
| Unity / C# | UGUI 与 UI Toolkit 颜色 / 样式主题资产、Canvas Scaler / PanelSettings 逻辑像素、`Button` / `Toggle` / `VisualElement` 与自绘浮层、Shader Graph 柔彩材质，UPM 包（`platforms/unity/`，未来目录） | UGUI / UI Toolkit 可访问性节点与键盘焦点、屏幕阅读器、文本缩放、减少动效、Shader Graph 无背景采样时的实色回退 |
| Unreal Engine 4/5 / C++、Blueprint、UMG / Slate | UMG 与 Slate 主题资产（`UDataAsset` / `FLinearColor` / `FSlateColor`）、DPI 缩放逻辑单位、`UButton` / `UUserWidget` / `SButton` / `SOverlay` 与材质 HLSL 柔彩 / 模糊近似，Unreal 插件 / 模块（`platforms/unreal/`，未来目录） | UIAccessibility / 屏幕阅读器、键盘与手柄焦点导航、DPI 与文本缩放、高对比与减少动效回退 |

跨端令牌对齐由 [tools/token-check/check.py](../tools/token-check/check.py) 统一检查：在仓库根运行 `python3 tools/token-check/check.py`（仅 Python 3 标准库、只读、无网络、不生成临时文件），读取 `foundations/tokens.json` 比对 Web CSS 变量与色卡色值、JVM `Tokens.java` / `PaletteValues.java`、Go `tokens.go` / `palette_data.go`、Python `tokens.py` / `theme.py`；当前 Web 474 项、JVM 323 项、Go 471 项、Python 546 项，共 1814 项全部通过（退出码 0）。新增尚未实现校验器的平台目录会在报告中跳过，不阻断退出码。详见 [token-check 说明](../tools/token-check/README.md)。

每端都应验证三类等价性：**值**（两主题键集合、材质引用、单位与默认值）、**行为**（触发、状态、关闭、焦点返回或平台等效行为）、**结果**（可读性、操作目标、语义与性能）。设备安全区、系统字号、触控和辅助功能优先，差异记录到该平台发行说明。例如改一个开关时，对照测试同一操作前后的名称、开关值、即时反馈和读屏结果，形状与手势允许服从本地惯例。

## 独立版本与发布

- 共享语言与各平台分别使用 `主.次.修订` 版本号。当前版本：设计语言 `0.1.0`、Web `0.1.4`、JVM `0.1.0`、Go `0.1.0`、Python `0.1.0`、tools `0.1.0`；仓库现有标签 `language/v0.1.0`、`web/v0.1.2_b`、`web/v0.1.3`，`web/v0.1.4` 将在发布时创建，标签按交付单元区分。每次平台发布明确记录平台版本、对应设计语言版本、变更、支持环境、已知差异与迁移步骤。
- 语义不变的修复升修订号；新增兼容角色或组件升次版本。删除、重命名、改变含义或默认行为需给出旧新对照与迁移期，稳定版升主版本；在 `0.x` 阶段至少升次版本并标明破坏性变更。
- 共享变更先审查规范和 token，再列出受影响平台，各端按自己的计划采纳。未升级的平台继续声明原有语言版本。比如只修复 Web 菜单定位可发布 `web/v0.1.4`，仍对应 `language/v0.1.0`，其他端无需跟发。
- 发包前从对应版本检查独立接入、回归结果与[许可证](../LICENSE)。每次发版必须先在 [platforms/web/CHANGELOG.md](../platforms/web/CHANGELOG.md) 按版本记录新增、变更、修复与说明（最新版本在前，注明对应设计语言版本与发布标签），并在打包时确认归档包含 `CHANGELOG.md`：npm 包 17 项（含 `package.json`）、静态发行包 16 个文件。Web 发行包仅原样交付 `platforms/web/dist/` 运行时文件（含 `media/`，文件顶部保留 SPDX 版权头）、使用说明（`README.md`、`COMPONENTS.md`）、更新日志（`CHANGELOG.md`）、`LICENSE` 与 `NOTICE`，不包含 `showcase/` 展示、快速上手页与示例；若另行分发完整源码仓库预览，则保留展示和示例的目录关系。回退时整套恢复上一已验证版本，避免混用不同版本的 CSS 与脚本。JVM、Go 与 Python 目前以仓库源码包交付与验证：JVM 使用 JDK 17 `javac` 直接编译，未提供 JAR/Maven/Gradle 构建产物；Go 使用模块 `github.com/AskaEth/AetherUI/platforms/go`（`go 1.27`，仅标准库）；Python 使用 `platforms/python/aether_ui/` 包（Python 3，仅标准库，无需安装）。

## Web 首版确认门槛

下列清单用于评审。逐项记录环境、结论和待修问题，修正后复查。

- [x] 断网从根入口、展示中心和各独立示例（包括音乐流媒体）分别进入，资源与导航有效，无网络依赖或脚本报错。将双文件复制到新目录运行 README 示例，单独检查纯 CSS 和变量表。
- [x] 逐个试用公共组件、搜索、复制或手工取码、主题和示例任务；键盘完成标签切换、对话框进入与返回、下拉选择，读屏获得值与反馈。
- [x] 展示中心对照两主题、三档密度、降低透明度、减少动效、高对比及无模糊回退。各示例检查明暗主题、桌面与手机组合、200% 缩放、长文案、滚动和边缘浮层；音乐示例另查播放、队列和歌词。
- [x] 对照 Pure / Mist / Prism 场景确认品牌构图、主色、高光、材质边界、留白、字级与状态反馈，复测实际合成色对比度。
- [ ] 核对语言版本、Web 版本、共享值、组件文档和双语接入示例；把实物与待定差异交给用户，**取得首版明确确认**。文档与共享值核对通过；首版明确用户确认待完成。

验证环境与逐项结论见[Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)（历史首版记录）；Web v0.1.4 的发布说明见[Web 0.1.4 发布说明](release-web-v0.1.4.md)。

## Aether Studio · 只读版

已交付[只读版 Aether Studio](../studio/index.html)（[使用说明](../studio/README.md)）：纯静态文件，可直接用浏览器通过 `file://` 打开，无需服务器、Node.js、构建步骤或网络，也没有 CDN、模块加载或 `fetch` 依赖。Studio 是独立的查看器，不进入任何平台运行时依赖，也不随 Web、JVM、Go 或 Python 发行包分发。

- **四个视图**：概览（版本对应 `language/v0.1.0` → `web/v0.1.4` 与 JVM / Go / Python `0.1.0`、平台状态 4 / 10 已实现（Web / JVM / Go / Python，另 6 个规划中：Apple、Android、Windows、Flutter、Unity、Unreal Engine 4/5）、默认值与单位、独立外观控制轴与容器表面开关、阅读方式与只读边界）、令牌（颜色语义与主题扩展值、五套色卡、材质与光照、表面模式与嵌套/回退、透明度与 `reduced` 回退、圆角、密度、排版、间距与动效）、平台映射（平台状态总览与各实现详情；Web v0.1.4、JVM v0.1.0、Go v0.1.0、Python v0.1.0 的映射、容器表面开关、组件覆盖、验证方式与已知限制，以及 tools/token-check v0.1.0 的检查文件、项目数与范围（Web 474 + JVM 323 + Go 471 + Python 546 = 1814 项全部通过）；Apple / Android / Windows / Flutter / Unity / Unreal Engine 4/5 标注「规划中 · 未开发」并仅列映射方向示例）、差异与边界（共享语义契约与平台适配层、独立控制轴与优先级、容器表面开关四端语义、Web `data-ae-*` 与 CSS 变量映射、未实现平台边界、无障碍与降级差异、Spatial 与透明折砖折射实验边界、只读阶段范围）。
- **查看状态**：顶部预览控制与色卡预览只改变根级 `data-ae-*` 查看状态，映射到 Aether Web 支持的属性；数据来自 `studio/studio-tokens.js` 的只读快照，不修改 `foundations/tokens.json`。页面根级另设置 `data-ae-container="on"`，仅用于保持 Studio 自身结构卡片、表格与表面预览可见，不改变 Web 容器表面开关默认 `off` 的共享语义，也不写入快照或共享 token。
- **只读边界**：不提供编辑、对比度编辑、导出或 token 转换。编辑、导出与平台预览仍属后续规划，需在 Web 首版明确用户确认后按共享规范评审推进；变更通过评审后进入共享层，各端仍走各自发布流程。Studio 与各平台运行时保持独立。
