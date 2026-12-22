# Aether 跨平台设计基础

**状态：跨平台设计语言基线 v0.1.0。** 本文记录 Aether 在编写平台组件库之前确立的共享设计理念、架构边界和一致性契约，是各平台实现与后续演进的共同依据。它定义“各端必须表达什么”，不要求各端使用相同的控件实现、渲染技术或像素值。

相关文档：[Web 架构与交付](architecture.md) · [视觉语言](design-language.md) · [组件行为](components.md) · [平台无关 tokens](../foundations/tokens.json) · [Web 0.1.5 发布说明](release-web-v0.1.5.md) · [Unity 0.1.0 发布说明](release-unity-v0.1.0.md)

## 1. 目标与设计立场

Aether 是跨平台设计语言，不等于 Web CSS 主题，也不绑定某一种编程语言。共享部分采用稳定、可审查、可映射的语义契约；各平台分别提供符合当地 UI 习惯的原生组件库。

设计的优先次序为：

1. **内容与任务清楚**：文字、数据和主要操作先于装饰被理解。
2. **几何建立空间**：网格、折角、受光面、负空间和层次关系共同描述结构。
3. **材质承托内容**：柔彩玻璃让环境透入，但不削弱文字、图标或控件状态的可读性。
4. **交互明确连贯**：状态及时可辨，过渡从当前视觉状态平滑接续；减少动态效果时仍给出清楚终态。
5. **平台原生可用**：语义、辅助功能、系统导航、安全区和输入方式优先服从宿主平台。

Aether 不以把同一套 Web 视觉逐像素复制到所有屏幕为目标。跨平台一致性来自语义、状态和结果一致；平台映射负责用各自原生能力实现这些约束。

## 2. 共享规范与平台实现的边界

### 2.1 共享设计语言层

共享层维护：

- 设计角色及其关系：颜色、排版、间距、密度、圆角、材质、光照、层级和动效。
- 组件意图、组成、状态、触发条件、禁用规则、键盘/触控行为及可访问名称。
- 主题、色卡、表面材质、透明度和减少透明度回退的独立语义。
- 跨端一致性测试规则、版本兼容策略和变更记录。

共享层不得要求运行时依赖 Web API、浏览器 DOM、某个 UI 框架，或某一端独有的单位与导航模型。

### 2.2 平台适配层

每个平台以自己的语言、工具链和系统原语实现共享语义。适配可以改变布局细节、点击热区、转场形式或控件外观，但必须保持任务意图、状态反馈、可访问性和结果一致。平台不能直接导入另一个平台的运行时。

| 平台 / 语言方向 | 共享角色的原生映射示例 | 平台特有检查 |
| --- | --- | --- |
| Web / HTML、CSS、JavaScript | 语义 token → CSS custom properties；`Button`、`input`、`dialog` 等原生元素 | 离线 `file://`、键盘、读屏、浏览器降级、触屏与缩放 |
| JVM / Java、Swing | 语义 token → `aether.ui.token` 常量与不可变主题；长度 → 逻辑像素；控件 → Swing 自绘组件与透明 `JTextField` / `JTextArea` 包装 | headless `BufferedImage` 渲染验证、token 对齐、键盘焦点与降级检查；无真实背景模糊、系统字号缩放与自动无障碍探测 |
| Go / Go 1.27 标准库 | 语义 token → `aetherui` 常量与 `Theme`；长度 → 逻辑像素；控件 → 自绘到 `image.Image` 的即时绘制组件 | `go vet` / `go test`、`tokens.json` 逐项校验、渲染断言与 PNG 导出；无事件循环、位图字体仅 ASCII、无真实背景模糊 |
| Python / Python 3 标准库 | 语义 token → `aether_ui` 常量与不可变 `Theme`；长度 → 逻辑像素；控件 → 自绘到 RGBA `Canvas` 的即时绘制组件 | `unittest` 137 项（读取 `foundations/tokens.json` 逐项校验、渲染像素/各组件状态与局部覆盖/`ContainerMode`/浮层表面、排列方向/竖向 Tabs/分组、零第三方依赖检查）；无事件循环与动画计时器、交互状态与过渡/定时进度由宿主驱动、位图字体仅 ASCII、无真实背景模糊与背景采样、`AetherContentPanel` 为即时绘制（不内嵌子组件树或点击事件）、布局外壳与抽屉为轻量即时绘制、骨架与加载指示器为静态即时绘制、`Canvas` 不提供撤销/图层/文本选择/滚动/命中测试 |
| Apple / Swift、SwiftUI | 颜色 → `Color`；长度 → point；按钮/切换/弹层 → `Button`、`Toggle`、`sheet` | VoiceOver、动态字体、Reduce Motion/Transparency、安全区与键盘焦点 |
| Android / Kotlin、Compose | 颜色 → `Color`；长度 → dp、文字 → sp；控件/弹层 → Compose 原生组件 | TalkBack、系统返回、触控热区、字体缩放、低端设备降级 |
| Windows / C#、WinUI | 角色 → 主题资源；长度 → 有效像素；弹层 → `ContentDialog` 等平台组件 | Narrator、高 DPI/缩放、高对比与透明效果设置、键盘导航 |
| Flutter / Dart | 共享角色 → `ThemeExtension`；逻辑像素与 `Semantics`；平台路由/弹层 | 文本缩放、语义树、系统返回、像素密度和快照差异 |
| Unity / C#、UGUI / UI Toolkit | UPM 包 `com.askaeth.aether-ui` 0.1.0（`platforms/unity/`，Unity 2022.3，命名空间 `Aether.UI`，零外部依赖）：`Runtime/Core/` 将共享 token 映射为 `AetherTokens` / `AetherTheme` 常量与不可变配置（五套配对色卡、表面解析、圆角、动效）；`Runtime/Components/` 以 UI Toolkit `VisualElement` 与自绘网格实现完整组件集（首批控件 `AetherCard`、`AetherButton`、`AetherBadge`、`AetherAlert`、`AetherSwitch`、`AetherCheckbox`、`AetherRadio` / `AetherRadioGroup`、`AetherFieldGroup`、`AetherOrientation`、`AetherSlider`、`AetherProgress`、`AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherTabs`、`AetherList` / `AetherListItem`；浮层 `AetherDialog`、`AetherDrawer`、`AetherToast` / `AetherToastRegion`、`AetherMenu`；布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`；加载 `AetherSkeleton`、`AetherSpinner`；数据展示 `AetherTable`、`AetherCodeCard`、`AetherChart`；内容表面 `AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`；路径 `AetherPathListEditor`、媒体 `AetherVideoPlayer`（含直播 UI 模式）、动态动效辅助 `AetherMotion`、页面/视图切换编排与 keep-alive `AetherViewTransition` / `AetherElement.KeepAlive`） | Tuanjie 2022.3 批处理验证 11 个套件 PASSED 4422 + 1061 + 714 + 184 + 187 + 569 + 580 + 352 + 830 + 269 + 697 = 9865 checks；无真实 backdrop blur/背景采样（半透明填充 + 显式回退标记）、无 CSS 阴影与内阴影、无 UXML/USS 资源与 SVG 渲染器、无内置等宽字体与代码语法高亮、`AetherSelect` 浮层为树内绝对定位菜单、Chart 无指针 tooltip/缩放平移、读屏节点与系统偏好由宿主接入、`AetherViewTransition` 无 Web View Transitions 快照层（帧由 UI Toolkit 调度器约 16ms 或 `Advance` 驱动）、keep-alive 不写入固定宽高或冻结布局尺寸、`AetherVideoPlayer` 反射后端依赖宿主启用内置 `com.unity.modules.video`（不捆绑播放库）、直播无 DVR/直播边缘/无字幕轨道解析、Spatial 2D 与其余通用媒体组件（媒体列表等）尚未实现 |
| Unreal Engine 4/5 / C++、Blueprint、UMG / Slate | 颜色 → 主题资产（`UDataAsset` / `FLinearColor`）与 Slate `FSlateColor`；长度 → DPI 缩放逻辑单位；控件/弹层 → UMG `UUserWidget` / `UButton` 与 Slate `SButton` / `SOverlay`；材质 → 材质 HLSL | UIAccessibility / 屏幕阅读器、键盘与手柄焦点导航、DPI 与文本缩放、高对比与减少动效回退 |

以上除已实现平台外是映射方向示例，不代表相应平台库已经实现或已选定交付顺序。当前已交付并实测的是 Web 参考实现、JVM / Java Swing 包、Go 标准库包、Python 3 标准库零依赖包、Unity C# UPM 包（`com.askaeth.aether-ui` 0.1.0），以及只读校验工具 `tools/token-check`（5 / 10 平台已实现）；Apple、Android、Windows、Flutter 与 Unreal Engine 4/5 五个方向为规划中的设计示例。跨端令牌一致性由 `tools/token-check` 对照 `foundations/tokens.json` 校验；Unity 目前由自身 `AetherAllTestRunner`（11 个套件，其中 `AetherCoreTestRunner` 逐项校验 token）校验，token-check 动态发现目录后对其跳过并报告。

## 3. 仓库与交付结构

仓库采用**单一 monorepo、共享设计基础、平台独立实现与发版**：

```text
foundations/                 跨平台 tokens 与共享语义值
  tokens.json
docs/                        共享设计原则、组件契约、架构与变更说明
platforms/
  web/
    dist/                    可独立复制/分发的 Web 运行时与快速上手
    package.json, README.md  npm 分发封装与说明（复用 dist/）
  jvm/                       Java Swing 零依赖包源码、示例、无头验证与说明（0.1.0）
  go/                        Go 标准库零依赖包源码、PNG 示例、测试与说明（0.1.0）
  python/                    Python 3 标准库零依赖包 aether_ui 源码、showcase PNG 导出、unittest 测试与说明（0.1.0）
  unity/                     Unity C# UPM 包 com.askaeth.aether-ui 源码（Runtime/Core + Runtime/Components UI Toolkit 完整组件集，含 Media 视频播放器与 Motion 动态动效）、Tests/Editor 与验证工具（0.1.0）
  apple/                     未来的 Swift/SwiftUI 库、测试与发布描述
  android/                   未来的 Kotlin/Compose 库、测试与发布描述
  windows/                   未来的 Windows/C# 库、测试与发布描述
  flutter/                   未来的 Dart/Flutter 库、测试与发布描述
  unreal/                    未来的 Unreal Engine 4/5（C++ / Blueprint、UMG / Slate、材质 HLSL）库、测试与发布描述
showcase/                    展示中心、组件总览、色卡预览与完整应用示例（引用 dist/）
  gallery/                   Web 组件演示和检视资源
  palettes/                  色卡与外观预览
  examples/                  完整应用场景（音乐客户端也是示例）
studio/                      Aether Studio 只读版静态查看器（四个视图，含已实现与规划平台映射及容器表面开关说明，不随发行包分发）
tools/
  token-check/               Python 3 零依赖只读跨端令牌对齐校验（Web / JVM / Go / Python）
```

每个平台拥有独立的源码、原生映射、测试、包元数据、发布说明和版本号。共享的设计语言版本与平台库版本分别声明，例如 `language/v0.1.0` 对应 `web/v0.1.5`、JVM / Go / Python / Unity `0.1.0` 与 tools `0.1.0`；各端可按需采纳，不要求同时发布。

Web 首版坚持无需 Node、构建步骤、CDN 或服务器的静态分发；npm 包 `@askaeth/aether-ui` 只分发同一份静态文件，运行时不依赖 Node。`platforms/web/dist/` 组件库独立于 `showcase/` 展示和示例；展示页用于验证组件组合并支撑 GitHub Pages，不作为第二套 Web 库，也不进入发行包。

JVM 包（`platforms/jvm/`，Java 17 + Swing，包名 `aether.ui`）与 Go 包（`platforms/go/`，Go 1.27 仅标准库，模块 `github.com/AskaEth/AetherUI/platforms/go`、包名 `aetherui`）都独立实现共享语义，不导入 Web 运行时；JVM 与 Go 当前版本均为 `0.1.0`，对应 `language/v0.1.0`。JVM 覆盖 token、表面合成与容器表面开关 `ContainerMode`（`GlassCard`、`AetherTabs` 标签栏、顶栏/底栏/侧栏布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherPathListEditor`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`；`AetherSkeleton` / `AetherSpinner` 不读取容器轴）、顶栏/底栏/侧栏布局外壳（`AetherTopbar` / `AetherBottombar` / `AetherSidebar`）、卡片/按钮/徽标/开关/标签、输入框/文本域/选择器、复选框/单选/滑块/进度条/提示条/标签页、菜单/数据表/代码卡片/图表/路径列表编辑器、空状态/统计卡/摘要/详情页头/内容面板/抽屉面板/加载骨架/加载指示器、模态对话框叠层与轻提示队列，headless 验证 2358 项；支持共享排列方向 `Orientation`（`AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup`，默认横向），暂无页面/路由切换编排与 keep-alive 原语。Go 提供 token/色卡/主题、表面解析、`ContainerMode` 容器表面开关（覆盖 `GlassCard`、`AetherTabs` 标签栏、顶栏/底栏/侧栏布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`（抽屉，容器表面组件）与 `AetherPathListEditor`；`AetherSkeleton` / `AetherSpinner` 不绘制容器外壳）、基于 `image/draw` 的绘制核心与基础/交互控件、布局外壳（`AetherTopbar` / `AetherBottombar` / `AetherSidebar`）、`AetherMenu`、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`、`AetherSkeleton`、`AetherSpinner` 与 `AetherPathListEditor`，经 `go vet ./...` 与 `go test ./...` 验证，并可通过 `cmd/showcase` 导出 PNG；已知限制见各自 README。Python 包（`platforms/python/`，Python 3 仅标准库，零第三方依赖，包名 `aether_ui`）同样独立实现共享语义，不导入 Web / JVM / Go 运行时；当前版本 `0.1.0`，对应 `language/v0.1.0`。它提供 token/色卡/主题、`resolve_surface` 表面解析（表面四档 × 透明档 × 无障碍实色回退、局部覆盖）、`ContainerMode` 容器表面开关（默认 `OFF`，`resolve_container_mode` 解析局部覆盖 > 主题 > 默认；`GlassCard`、`AetherTabs` 标签栏、布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`、`AetherDrawer`、`AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader`、`AetherContentPanel`、`AetherPathListEditor`、`AetherTable`、`AetherCodeCard` 与 `AetherChart` 的根/容器外壳遵循开关（`AetherSkeleton` / `AetherSpinner` 为平面加载元素、不绘制容器外壳）；`AetherMenu`、`AetherSelect` 下拉、`AetherDialog` 与 `AetherToast` 浮层及按钮/输入/开关/滑块/徽标/提示条等控件保持自身表面）、纯标准库 RGBA `Canvas` 绘制核心（圆角 SDF 抗锯齿、单向柔影、115° 洗色、左上高光、左下角 L 形焦点高光、环境背景与 PNG 编码器）、内置 5×7 位图字体，以及基础组件 `GlassCard`、`AetherButton`、`AetherBadge`、`AetherSwitch`、`AetherLabel`、交互控件 `AetherCheckbox`、`AetherRadio` / `AetherRadioGroup`、`AetherFieldGroup`、`AetherSlider`、`AetherProgress`、`AetherAlert`、`AetherTabs`、高级输入与浮层 `AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherDialog`、`AetherToast`、内容与路径 `AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`（含 `ContentAlign`）、`AetherPathListEditor`、数据展示 `AetherMenu`、`AetherTable`、`AetherCodeCard`、`AetherChart` 与布局/加载 `AetherTopbar`、`AetherBottombar`、`AetherSidebar`、`AetherDrawer`、`AetherSkeleton`、`AetherSpinner`；`tests/` 以 `unittest` 验证 137 项（`foundations/tokens.json` 逐项校验、渲染像素、各组件状态与局部覆盖、`ContainerMode` 与浮层表面、SPDX 头与零第三方依赖检查），并可通过 `showcase` 导出 PNG（含内容、数据展示、布局、抽屉与加载卡片）；已知限制（无事件循环与动画计时器、交互状态与过渡/定时进度由宿主驱动、位图字体仅 ASCII、无真实背景模糊与背景采样、`AetherContentPanel` 为即时绘制（不内嵌子组件树或点击事件，宿主通过 `action_bounds()` 命中操作按钮）、布局外壳与抽屉为轻量即时绘制（子项为轻量标签、抽屉正文为折行文本）、骨架与加载指示器为静态即时绘制、`Canvas` 不提供撤销/图层/文本选择/滚动/命中测试）见 [platforms/python/README.md](../platforms/python/README.md)。Unity 包（`platforms/unity/`，Unity 2022.3，UPM 包 `com.askaeth.aether-ui` 0.1.0，零外部依赖，命名空间 `Aether.UI`）同样独立实现共享语义，不导入 Web / JVM / Go / Python 运行时；当前版本 `0.1.0`，对应 `language/v0.1.0`。`Runtime/Core/` 提供 `AetherTokens`、`AetherTheme` / `AetherOverrides`、五套配对色卡（5×2×26 = 260 色值）、`AetherSurfaceResolver`（表面四档 × 透明档 × 无障碍回退、`ContainerMode`）、圆角与动效；`Runtime/Components/` 提供 UI Toolkit 视觉基础（`AetherStyle`、`AetherElement`、`AetherFocusHighlight`、`AetherMeshBuilder`、`AetherSurfaceWashElement`、`AetherAnimation`）与完整组件集（首批控件 `AetherCard`、`AetherButton`、`AetherBadge`、`AetherAlert`、`AetherSwitch`、`AetherCheckbox`、`AetherRadio` / `AetherRadioGroup`、`AetherFieldGroup`、`AetherOrientation`、`AetherSlider`、`AetherProgress`、`AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherTabs` / `AetherTabItem`、`AetherList` / `AetherListItem`；浮层 `AetherDialog`、`AetherDrawer`、`AetherToast` / `AetherToastRegion`、`AetherMenu`；布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`；加载 `AetherSkeleton`、`AetherSpinner`；数据展示 `AetherTable`、`AetherCodeCard`、`AetherChart`；内容表面 `AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`；路径 `AetherPathListEditor`、媒体 `AetherVideoPlayer` 与动态动效辅助 `AetherMotion`），含左下角 L 形焦点高光、`ContainerMode` 默认 `Off` 与 `AccessibleName` / `AccessibleDescription` / `AccessibleRole`；`Tests/Editor/` 经 `tools/verify-unity.sh` 同步至 `ml` 临时目录后以 Tuanjie 2022.3 批处理运行 Editor 测试，11 个套件 Core `PASSED (4422 checks)` + Components `PASSED (1061 checks)` + Overlays `PASSED (714 checks)` + Layout `PASSED (184 checks)` + Loading `PASSED (187 checks)` + Data `PASSED (569 checks)` + Content `PASSED (580 checks)` + Path `PASSED (352 checks)` + Media `PASSED (830 checks)` + Motion `PASSED (269 checks)` + ViewTransition `PASSED (697 checks)` 共 9865 项通过；已知限制（无真实 backdrop blur/背景采样并显式标记回退、无 CSS 阴影与内阴影、无 UXML/USS 资源与 SVG 渲染器、无内置等宽字体与代码语法高亮、输入控件包装内置 `TextField`、`AetherSelect` 菜单为同树绝对定位且无内置滚动、Chart 无指针 tooltip/缩放平移、表格单元格单行且无排序/分页/列宽拖拽/行内编辑、代码卡片复制走宿主回调、无障碍读屏节点与系统偏好由宿主接入、`AetherVideoPlayer` 的 Unity 反射后端依赖宿主启用内置 `com.unity.modules.video`（不捆绑播放库）、直播无 DVR/直播边缘/无字幕轨道解析、Spatial 2D 与其余通用媒体组件（媒体列表等）尚未实现）见 [platforms/unity/README.md](../platforms/unity/README.md)；Unity 0.1.0 发布标签为 `unity/v0.1.0`，UPM 安装使用 Git URL `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.0` 或 Release 提供的 UPM tarball `com.askaeth.aether-ui-0.1.0.tgz`，发行包白名单为 `Runtime/`、`README.md`、`CHANGELOG.md`、`LICENSE.md` 与 `NOTICE.md`，详见 [Unity 0.1.0 发布说明](release-unity-v0.1.0.md)。五端均已实现排列方向与字段分组（Web `data-ae-orientation`，JVM / Go / Python `Orientation` 与 `AetherFieldGroup`，Unity `AetherOrientation` 与 `AetherFieldGroup`）；页面/路由切换编排与 keep-alive 仅 Web（`Aether.transition` + `data-ae-keep-alive`）与 Unity（`AetherViewTransition` + `AetherElement.KeepAlive`）提供，JVM / Go / Python 暂无编排原语；本轮无新平台或版本变更。`tools/token-check/` 以 Python 3 标准库只读核对 Web / JVM / Go / Python 关键令牌与色值，当前 Web 474 项、JVM 323 项、Go 471 项、Python 546 项，共 1814 项全部通过；Unity 目录暂无校验器，动态跳过并报告。

## 4. 平台无关语义契约

### 4.1 Token 类型与转换

`foundations/tokens.json` 是跨平台值和命名语义的源头。当前 Web、JVM、Go、Python 与 Unity 均采用人工映射，并由各平台测试（Unity 为 `AetherAllTestRunner`）与 `tools/token-check`（Unity 目录暂无校验器，动态跳过并报告）对照 `foundations/tokens.json` 校验；以后可建设生成工具，但生成结果必须能追溯到语义角色和版本。

- **颜色**使用 sRGB 语义角色，不把某一端生成的变量名当共享规范。至少区分背景、表面、正文、次级正文、边界/轨道、主操作/主文字、强调色、成功/警告/危险和数据系列。
- **尺寸**使用平台无关逻辑长度；适配器映射到 CSS px、point、dp 或有效像素，并尊重系统字体缩放和安全区。
- **排版**表达字号角色、行高、字重和字体候选；平台采用可读的本地字体回退。
- **动效**表达时长、曲线、位移/缩放意图和减少动效回退；平台映射到原生动画系统。
- **间距、密度、圆角、层级、材质**分别定义，不把某一具体控件的表现误当成所有平台必须共用的像素结果。

每个适配层应能回答：一个 token 来自什么语义角色、按什么平台规则映射、什么系统条件会覆盖，以及如何验证最终合成效果。

### 4.2 彼此独立的外观控制轴

以下控制轴相互独立，不得将一种轴压缩成另一种轴的别名：

1. **主题 `light/dark`**：选择明暗语义色角色。
2. **色卡 palette**：替换一组配对语义色；主题与色卡独立。
3. **表面材质 `solid/mica/frosted/ultra`**：纯色、云母、磨砂玻璃、高透玻璃。根级选择应用于所有组件，局部表面选择可覆盖；默认 `frosted`。
4. **透明度配置**：控制表面填充强度；Web 参考实现为 `mica/frosted/ultra`。它与表面材质是叠加配置，命名相似但语义不同。
5. **减少透明度 `reduced`**：系统/应用级无障碍回退，优先于普通表面与透明度选择，使用实色底并关闭背景模糊。
6. **折射强度**：可选的屏幕空间/三维效果，不属于 surface 或 transparency。H5 玻璃方砖原语及其 `none/subtle/medium/strong` 仍属探索方向，不能宣称已是跨端通用实现。
7. **密度、圆角、空间姿态**：控制布局紧凑度、形状和可选空间表现，各自遵循全局继承与局部覆盖规则。
8. **容器表面开关**：控制容器型组件是否绘制外壳（背景、渐变、背景模糊与阴影）。默认关闭；全局设置可被单组件局部覆盖，局部覆盖优先；不向普通子元素继承；控件与菜单、对话框、Toast 浮层保持自身表面。它不改变表面材质、透明度、圆角或色卡取值与回退。
9. **排列方向**：控制标签页、选择控件组与字段分组的纵向/横向排布，默认横向；只改变布局、对齐与键盘方向，不改变表面材质、透明度、圆角、色卡或无障碍回退。

显式局部设置优先于对应全局视觉设置；无障碍系统回退优先于两者。一个轴的值变化不应意外改变其他轴，例如折射强度不能改变文字色或透明度档位。

### 4.3 容器表面开关共享语义与各端映射

容器表面开关在各端表达同一条规则：

- **默认关闭**：未显式开启时，容器型组件不绘制背景、渐变、背景模糊与阴影，但保留布局、尺寸、内边距、圆角变量、内部状态与子组件。
- **覆盖优先级**：单组件局部设置（`on` / `off` 或对应枚举）优先于全局/主题设置；清除局部设置后恢复跟随全局。容器开关不参与表面解析，也不改变表面模式、透明档、圆角与色卡规则或无障碍实色回退。
- **不继承**：开关只作用于命中容器型组件或角色的元素自身，不向普通子元素继承；在全局开启时，内部容器仍保持默认关闭，除非自身显式开启。
- **作用范围**：仅容器型组件读取该轴。各端已实现的容器范围以对应平台 README 为准：Web 包括卡片、内容面板、顶栏、底栏、侧栏、统计卡、列表、路径编辑器、空状态、详情头图、摘要、表格与标签栏；JVM 包括 `GlassCard`、`AetherTabs` 标签栏、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherPathListEditor`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel` 与 `AetherDrawer`（`AetherSkeleton` / `AetherSpinner` 为平面加载元素，不读取该轴）；Go 包括 `GlassCard`、`AetherTabs` 标签栏、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`（抽屉，容器表面组件）与 `AetherPathListEditor`（`AetherSkeleton` / `AetherSpinner` 不绘制容器外壳）；Python 包括 `GlassCard`、`AetherTabs` 标签栏、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherDrawer`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherPathListEditor`、`AetherTable`、`AetherCodeCard` 与 `AetherChart`（`AetherSkeleton` / `AetherSpinner` 为平面加载元素，不绘制容器外壳；`AetherMenu`、`AetherSelect` 下拉、`AetherDialog` 与 `AetherToast` 浮层保持自身表面，按钮、输入、文本域、开关、标签、复选框、单选、滑块、进度条与提示条等控件保持自身表面；`AetherTabs` 不内嵌内容面板）；Unity 包括 `AetherCard`、`AetherTabs` 标签栏、`AetherList`、`AetherDrawer`、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`（封面始终保留）、`AetherContentPanel`、`AetherPathListEditor` 与 `AetherVideoPlayer`（默认 `Off`；OFF 时不绘制背景、洗色/高光、模糊与阴影，保留布局、内边距、圆角、色卡与内部状态；`AetherDialog`、`AetherToast` / `AetherToastRegion` 与 `AetherMenu` 浮层及按钮、徽标、提示条、开关、复选框、单选、滑块、进度条、输入框、文本域、选择器及下拉菜单等控件保持自身表面；`AetherSkeleton` / `AetherSpinner` 为平面加载元素，不读取容器轴；`AetherMotion` 为纯 opt-in 辅助类，不读取容器轴；不改变表面 / 透明 / 圆角解析）。
- **例外**：按钮、输入框、文本域、选择器、开关、复选框、单选、滑块、进度条、徽标、提示条等控件，以及菜单/下拉列表、对话框、Toast 浮层保持自身表面，不受容器开关全局设置或局部覆盖影响。

| 端 | 原生映射 | 默认 | 全局 / 局部覆盖 |
| --- | --- | --- | --- |
| Web | `data-ae-container="on"` / `"off"` | `off` | `<html data-ae-container="on">` 全局；单元素 `data-ae-container="on\|off"` 局部覆盖，只作用于自身 |
| JVM / Java Swing | `ContainerMode.ON` / `ContainerMode.OFF`（键 `on` / `off`） | `OFF` | `AetherTheme.withContainerMode(...)` 全局；组件 `setContainerModeOverride(...)` 局部覆盖，传 `null` 恢复跟随 |
| Go | `ContainerOn` / `ContainerOff`（键 `on` / `off`） | `ContainerOff` | `Theme.WithContainerMode(...)` 全局；组件 `SetContainerModeOverride(&mode)` 局部覆盖，传 `nil` 恢复跟随 |
| Python / Python 3 标准库 | `ContainerMode.ON` / `ContainerMode.OFF`（键 `on` / `off`） | `OFF` | `Theme.with_container_mode(...)` 全局；组件 `set_container_mode_override(...)` 局部覆盖，传 `None` 恢复跟随 |
| Unity / C# UPM | `AetherContainerMode.Off` / `On`（键 `off` / `on`） | `Off` | `AetherTheme.WithContainerMode(...)` 全局；`AetherElement.SetContainerModeOverride(...)` 局部覆盖，传 `null` 恢复跟随；不向普通子元素继承 |

### 4.4 页面/视图切换编排与跨页保留共享语义

页面/路由切换编排与跨页保留（keep-alive）是共享的**编排原语语义**，不是组件库托管的第二套路由系统：

- **职责边界**：库提供路由无关的切换编排原语（退出旧视图并等待 → 调用项目提供的 `render` 挂载新视图 → 进入新视图）与可选的 keep-alive 缓存协调。路由表、URL/History/hash、页面状态、登录/权限、数据加载与内容生命周期仍由项目负责；库不读取或修改 `location` / `history`，不接管既有 Tabs、Dialog、Drawer、Toast、Motion 动画，不自动扫描或包裹页面内容。
- **生命周期与取消**：默认进入 `rise`（约 220ms，先快后慢）、退出 `fade`（约 140ms，先慢后快），复用 `tokens.motion.dynamic`；新切换立即取消旧过渡与陈旧 render（latest wins），陈旧结果不挂载；显式取消在退出阶段保留/恢复旧视图，在等待 render 阶段保持容器为空，在进入阶段保留新视图自然终态；`render` 错误或返回空结果时清理残留节点、内联样式与忙碌状态。
- **焦点、滚动、可访问性与减少动效**：切换完成后按项目策略聚焦新视图（Web 默认 `[data-ae-autofocus]` → 标题 → 视图容器；Unity 默认首个可聚焦元素并可自定义/回退容器）并复位或保留滚动；忙碌期间设置 `aria-busy`（Web）或暴露 `IsBusy` / `AccessibleRole` / `AccessibleName` / `AccessibleDescription`（Unity）。减少动效时跳过动画立即完成，挂载/移除、焦点、滚动、忙碌状态与回调仍按序执行。
- **视觉与表面**：不新增可见容器表面、内阴影或实线边框，不绘制包装层；只对视图元素自身播放过渡，常驻布局外壳放在内容容器之外不受影响。
- **keep-alive**：按稳定 key 在旧视图退出前取出组件实例，新视图出现同 key 插槽时原位恢复；保留同一实例、输入值、内部状态、事件监听与计时器；无匹配插槽时留在缓存不销毁；恢复前清理过渡残留样式，不写入固定宽高、绝对定位或 transform，布局继续由当前容器的响应式规则决定（不冻结宽高/位置）；缓存需通过显式释放或销毁清理引用，不跨页面刷新持久化。
- **平台现状**：Web 与 Unity 已提供页面/路由切换编排与 keep-alive；JVM / Go / Python 暂无编排原语，路由与视图切换由宿主负责。

| 端 | 页面/视图切换编排 | 跨页保留 keep-alive |
| --- | --- | --- |
| Web v0.1.5 | `Aether.transition.mount(container, options)`：`go` / `cancel` / `destroy` / `whenIdle`，`enter` / `exit` / `motion` / `focus` / `scroll` / `ariaBusy` / `keepAlive`，生命周期回调与 `onError`，`AbortSignal` | `data-ae-keep-alive="稳定 key"`（空值回退 `id` / `auto:<index>`）；`render` 上下文 `keepAlive` / `keepAliveKeys`，`releaseKeepAlive` / `getKeepAliveKeys`，释放事件 `aether:keep-alive:release`；恢复不改写宽高/定位 |
| Unity 0.1.0 | `AetherViewTransition.Mount(container, options)` / controller：`Go` / `Cancel` / `CompleteImmediately` / `Destroy` / `Advance`、handle 与事件、同步/异步 render、`AetherViewTransitionOptions`、`AccessibleRole` / `Name` / `Description` / `IsBusy` | `AetherElement.KeepAlive` / `KeepAliveKey`（为空回退 `name`）与 `AetherKeepAliveSlot`；`KeepAliveEnabled` 默认识别，`render` 上下文 `KeepAliveKeys` / `HasKeepAlive` / `TryGetKeepAlive`，`ReleaseKeepAlive` / `ClearKeepAlive`，`ReplayKeepAliveAnimation` / `RestoreKeepAliveFocus` |
| JVM 0.1.0 | 暂无编排原语 | 未实现（无对应切换编排；宿主可自行管理视图生命周期） |
| Go 0.1.0 | 暂无编排原语 | 未实现（即时绘制库，由宿主管理视图生命周期） |
| Python 0.1.0 | 暂无编排原语 | 未实现（即时绘制包，由宿主管理视图生命周期） |

### 4.5 排列方向共享语义与各端映射

标签页、选择控件组与字段分组统一使用同一排列方向参数：默认横向，显式设为竖向时只改变布局、对齐与键盘方向，不增加容器表面、实线边框或内阴影；竖向沿用各端既有 surface、透明度、圆角、色卡、容器表面开关、高对比、强制颜色、减少动效与 L 形焦点高光。

- **键盘与可访问性**：竖向 Tabs 使用上/下方向键与 Home/End（横向使用左/右方向键），Web 同步 `[role="tablist"]` 的 `aria-orientation` 与 `aria-selected` / `tabindex` / 面板 `hidden`；Unity 在 `AccessibleDescription` 暴露 `horizontal` / `vertical`；JVM / Go / Python 由宿主把按键交给方向感知方法并转发方向语义。选择控件保留原生 `input`（Web）或既有 Space / 方向键行为，复选与开关由字段分组承载。
- **窄宽度与响应式**：竖向标签列、标签文字与下划线裁剪到可用宽度，面板或字段组按可用宽度折行/堆叠，不依赖固定视口断点，不横向溢出。
- **支持范围**：五端均已有排列方向与 `AetherTabs`、`AetherRadioGroup`、字段分组（Web `.ae-field-group` / `.ae-fieldset` 等；JVM / Go / Python / Unity 的 `AetherFieldGroup`）支持。JVM / Go / Python / Unity 原本没有 checkbox/switch 字段分组控件，因此新增 `AetherFieldGroup` 承载字段堆叠，单选互斥仍由 `AetherRadioGroup` 负责。

| 端 | 参数 / API | 默认 | 支持组件 / 分组 |
| --- | --- | --- | --- |
| Web | `data-ae-orientation="horizontal"` / `"vertical"`（可写在组件根或分组容器，子分组可显式 `horizontal` 覆盖） | `horizontal`（省略） | `.ae-tabs`、`.ae-field-group`、`.ae-fieldset`（含原生 `fieldset` / `.ae-field-row`）、`.ae-field-row`、`.ae-field-control`、`.ae-form-actions` / `.ae-form`、`.ae-confirm-actions` / `.ae-drawer-footer` / `.ae-dialog`、`.ae-detail-actions` / `.ae-detail-header`、`.ae-content-panel-actions` / `.ae-content-panel`、`.ae-empty-state-actions` / `.ae-empty-state` 及直接含多个 `<label>` 的选择分组容器 |
| JVM / Java Swing | `Orientation.HORIZONTAL` / `Orientation.VERTICAL`（`key()`、`fromKey(...)`、`setOrientation(...)`） | `HORIZONTAL` | `AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup` |
| Go | `OrientationHorizontal` / `OrientationVertical`（`Key()`、`OrientationFromKey(...)`、`SetOrientation` / `SetOrientationKey`） | `OrientationHorizontal` | `AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup` |
| Python | `Orientation.HORIZONTAL` / `Orientation.VERTICAL`（`key`、`from_key(...)`、`set_orientation(...)`） | `HORIZONTAL` | `AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup` |
| Unity / C# UPM | `AetherOrientation.Horizontal` / `AetherOrientation.Vertical`（`AetherOrientations.Key()` / `FromKey(...)`、`SetOrientation` / `SetOrientationKey`、`Orientation` 属性） | `Horizontal` | `AetherTabs` / `AetherTabItem`、`AetherRadioGroup`、`AetherFieldGroup` |

## 5. 组件模型与行为一致性

共享组件契约以“用途、结构、状态、行为、可访问性、降级”为核心，而不是统一的类名或 DOM 结构。平台按语义将组件映射为原生控件。

| 组件族 | 共享职责示例 | 可因平台改变的部分 |
| --- | --- | --- |
| 操作 | 主/次/危险按钮、图标按钮、分段选择 | 形状、原生强调样式、系统触控反馈 |
| 输入 | 单行输入、选择器、多行文本域、开关/勾选/单选/范围滑块 | 键盘布局、输入法、触控尺寸、系统控件承载 |
| 信息 | Alert、Badge、Progress、Tooltip/Toast | 系统通知表面、位置和动效 API |
| 结构 | Card、Tabs、Table、Dialog、Menu | 路由/弹层习惯、滚动实现与窗口管理 |
| 展示 | Chart、CodeCard、同步歌词等 | 绘图技术、数据交互和宿主应用组合方式 |
| 可选空间原语 | Spatial 2D 面板、侧栏、图层 | 平台是否具备可靠 3D 合成；能力不足时回到平面布局 |

组件的状态模型至少说明 default、hover/pointing（若平台存在）、pressed、selected、focused、disabled、invalid/loading（若适用）和退出/关闭。纯键盘用户必须在状态变化首帧看到焦点；点击反馈可过渡，但语义状态不能等待动画完成。快速反向切换从当前视觉位置平滑接续。减少动态效果时取消非必要位移/弹跳/循环，不隐藏终态。五端共享焦点语义：无虚线、无整圈焦点环、无四边阴影；焦点使用左下角 L 形半边长高光（左边缘下半 50% + 底边缘左半 50%，向中点渐隐）：非填充控件保持 primary 主色 L 高光（非法输入改用 danger），填充 primary/danger 的主色按钮与选中/开启的开关、复选框、单选等填充控件按填充明暗自适应——深色填充用浅色高光，浅色填充用深色半透明高光（约 55%）；非交互容器不绘制焦点框，高对比/强制颜色改用清晰系统实线轮廓；Web、JVM、Go、Python 与 Unity 五端一致。

圆角语义为全局 `default/subtle/none` 与单组件覆盖。具体轮廓按控件形态映射：Web 单行输入和选择器的 default 为胶囊，多行文本域 default 为圆角矩形；subtle 使用较小圆角，none 使用克制直角。各平台可选自己的原生轮廓，但必须保持档位层级清楚、局部覆盖优先且可预测。

## 6. 材质、几何、光照与色彩

### 6.1 Aether Mist 基线

- 以安静的中性画布承托蓝白粉柔彩；色卡提供配对方案，避免多种高饱和主色同时争夺注意力。
- 空间由布局网格、方砖错落、层间间隙、负空间、斜切折面和不同受光面建立。
- 玻璃面透出环境但不让文字/图标随面填充 alpha 一起变淡；父子表面按确定、轻微的邻近色变化和有限透明度层次区分。
- 光照有统一左上方向。折角和正面色差表达面向；阴影只辅助定位，保持短、柔、向一个方向。避免用全环绕白光、模糊光圈、实线边框或内阴影替代几何结构。
- 高透 surface 仍保留与当前 palette 协调的染色；主按钮继续以当前色卡主色为彩色玻璃底色，并确保其文字/图标在实际背景合成后可读。

### 6.2 材质控制与安全回退

Surface 只控制填充/背景滤镜等表面处理，不控制业务状态、字体透明度或焦点语义。折射若作为专门方砖实验实现，应独立采样，标注兼容范围；不可用时回退为静态折面/高光，而不是伪称真实位移。

用户/系统开启减少透明、高对比或强制颜色时，关闭不可靠的动态采样与折射，使用系统认可的实色及轮廓；局部玻璃选择不可覆盖安全回退。无滤镜/颜色混合能力的低端浏览器仍保留结构、文本和操作反馈。

嵌套表面可以引用父表面角色，并按深度使用确定性的 Mist/Iris/Peach 邻近色差；自动差异必须有上限，避免随机、高饱和或牺牲可读性。局部显式材质/色值覆盖自动层次。阅读层之间需同时检查正文和非文本边界对比度。

### 6.3 透明折面方砖属于可选探索

移动 H5 玻璃方砖不是普通 `.ae-card.ae-glass` 的同义词。若单独实现，应使用独立原语；透明度轴决定表面填充，折射轴决定背后像素位移。CSS `backdrop-filter` 本身只做模糊/滤镜，不能提供完整物理折射；SVG displacement 可能局限于同源片段且需在目标 Safari/WKWebView/X5 等真机上实测。强折射可供品牌演示，不应默认附加到文本或所有卡片上。详见 [M39 H5 技术调研结论](architecture.md) 对相应方向的记录；原型表现不代表已通过所有移动设备验收。

## 7. 无障碍和平台质量底线

每个组件适配至少满足：

- 使用平台可识别的原生语义和可访问名称；读屏顺序与视觉任务顺序一致。
- 键盘焦点清楚且不会被遮挡；触控热区依平台最低要求，重要操作不依颜色单独表达。
- 正文文字对比至少 4.5:1；大字与重要非文本界面边界/焦点至少 3:1，按最终合成背景测量。
- 支持系统字号、减少动态效果、减少透明度、高对比/强制颜色、方向/安全区、输入法和返回导航。
- 当玻璃、位移、动画或模糊不受支持时，功能仍完整；视觉回退不得删掉内容或交互。
- 材质/色彩切换不重置业务数据、输入值、焦点或导航状态。

不得以一次桌面浏览器截图代表跨平台验收。报告须标明实际设备、操作系统、浏览器/运行时版本、显示缩放/像素密度与未测场景。

## 8. 跨平台一致性验收

每个原生库按其支持矩阵验证三类等价性：

1. **值等价**：主题角色与 token 集合完整；默认材质、层级、单位和系统覆盖可追溯；局部覆盖优先级一致。
2. **行为等价**：同一操作产生同一语义结果；selected/disabled/invalid 等含义一致；焦点移动、Dialog/菜单关闭、系统返回和减少动效行为符合契约或记录平台差异。
3. **结果等价**：内容层次、目标操作、对比度和性能达到各平台质量底线；像素形状不要求一致，但感知层级应一致。

建议测试矩阵包括 light/dark × 默认色卡/代表性色卡 × surface 主要档位 × 默认/小/无圆角 × 正常/系统回退 × 窄/宽视口；大矩阵用代表性组合覆盖，并对核心主操作、输入和嵌套层单独进行最终合成对比度检查。

首个 Web 验证使用真实 `file://`；原生端使用对应的模拟器和至少一类目标真机。复杂滤镜应提供滚动/切换帧时间与低端设备记录。发现问题先区分共享语义错误还是单平台映射错误，修复责任落在对应层。

## 9. 版本、演进与 Aether Studio

- 设计语言和每个平台库独立采用语义版本，并在发行说明中声明对应关系，例如 `language/v0.1.0` 与 `web/v0.1.5`（标签 `web/v0.1.5`）、JVM / Go / Python / Unity `0.1.0`（Unity 标签 `unity/v0.1.0`）、tools `0.1.0`。
- 语义不变的修复升级补丁；新增兼容角色/组件升级次版本；含义、默认值、优先级或行为的破坏性变化必须给出迁移说明，并按当前主版本阶段适当升级。
- 修改共享契约前列出受影响平台；适配层可独立采纳，但不得悄悄重定义共享语义。未更新平台继续声明其所实现的语言版本。
- Aether Studio 已交付只读版，先只读展示跨端语义、平台映射和差异（含容器表面开关轴与五端映射）；编辑、对比、导出 token 与平台预览仍属后续规划，需按共享规范评审推进。Studio 本身不成为运行时依赖，也不替代各原生库的发布和验证。

## 10. 当前实现状态

- **已交付平台与工具**：
  - **Web v0.1.5**：Web 组件库与离线画廊；多主题/色卡、三档 transparency、四档 surface、radius、状态动效、动态显隐动效、图表、CodeCard、通用媒体组件（含视频播放器）与音乐示例等具体实现以各自文档/代码为准；npm 包 `@askaeth/aether-ui@0.1.5` 与静态发行包是同一 Web 平台的两种分发通道，共用 `platforms/web/dist/` 运行时且版本同步，见 [platforms/web/README.md](../platforms/web/README.md)。
  - **JVM / Java Swing 包 v0.1.0**：位于 [platforms/jvm/](../platforms/jvm/README.md)，Java 17 + Swing，零外部依赖，包名 `aether.ui`，对应 `language/v0.1.0` 与本包版本 `0.1.0`。覆盖 token 映射、表面合成与容器表面开关 `ContainerMode`（`GlassCard`、`AetherTabs` 标签栏、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherPathListEditor`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`；`AetherSkeleton` / `AetherSpinner` 不读取容器轴）、`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 布局外壳、卡片/面板、按钮、徽标、开关、标签、单行输入框、多行文本域、下拉选择器、复选框、单选（含互斥组）、滑块、进度条、提示条、标签页、菜单、数据表、代码卡片、图表、路径列表编辑器、空状态、统计卡、摘要、详情页头、内容面板、抽屉面板、加载骨架、加载指示器、模态对话框叠层与轻提示（含 3 条队列），通过 headless `BufferedImage` 渲染验证（2358 项）；支持共享排列方向 `Orientation`（`AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup`，默认横向），暂无页面/路由切换编排与 keep-alive 原语。已知差异：无真实背景模糊/采样（仅 `withBackdropBlurAvailable(true)` 静态近似）、字体映射到 `SansSerif` 且未实现系统字号缩放、无障碍/系统偏好需宿主设置且未做完整读屏遍历、布局外壳不内置 `sticky/fixed` 定位或 720px 断点自动堆叠、表格、代码卡片、图表、路径列表编辑器与内容表面组件按三档圆角桶归并为 24/10/0（Web 默认表格半径为 16px，摘要条目按 Web `radius-md` 使用 CONTROL 桶 12/6/0）、`AetherDialog` 为组件叠层而非原生 `JDialog`、`AetherToast` 无全局定位容器、未提供 Maven/Gradle 或 JAR 打包，菜单为扁平操作列表（未实现分组标题语义、子菜单与分隔线），表格未实现排序、分页、列固定与行内编辑，代码卡片未实现 Web 的 js/html/css 词法着色与手动复制文本域回退，图表为 Java2D 自绘（数据表展开纵向增长，未做独立最大高度滚动区，未实现 Web SVG 布局细节与触控缩放），路径列表编辑器使用 Swing 行组件与紧凑按钮（默认中文文案，未提供 `destroy()`，编辑/查看切换会重建行内控件），空状态/统计卡/摘要/详情页头/内容面板为 Java2D 自绘文本与装饰（未实现 Web 的 SVG 占位与 `letter-spacing`/`clamp()` 视口缩放，详情头封面图由宿主以 `BufferedImage` 提供，摘要条目文本单行省略而不自动换行，状态/趋势胶囊固定 12px 字号而非响应式缩放，内容面板 `Align` 无过渡动画），抽屉为内联 Swing 面板而非原生 `JDialog`（不接管系统窗口层级/焦点陷阱，默认完整 PANEL 圆角而非 Web 贴边单侧圆角，关闭与页脚按钮为真实 Swing 按钮），加载骨架与加载指示器为 Java2D 自绘近似（骨架扫光为线性渐变条带，指示器不读取 CSS perspective/3D 变换，折叠变体以水平缩放与透明度近似 rotateY，减少动效需宿主设置 `withReducedMotion(true)`），Spatial 2D 尚未实现；详见 [platforms/jvm/README.md](../platforms/jvm/README.md)。
  - **Go 标准库零依赖包 v0.1.0**：位于 [platforms/go/](../platforms/go/README.md)，Go 1.27 + 仅标准库，模块 `github.com/AskaEth/AetherUI/platforms/go`、包名 `aetherui`，对应 `language/v0.1.0` 与本包版本 `0.1.0`。包含共享 token/色卡/主题与 `ResolveSurface` 表面解析（表面四档 × 透明档 × 无障碍回退、局部覆盖）、容器表面开关 `ContainerMode`（`ContainerOn` / `ContainerOff`，默认 `ContainerOff`，`ResolveContainerMode` 解析局部覆盖 > 主题 > 默认；覆盖 `GlassCard`、`AetherTabs` 标签栏、顶栏/底栏/侧栏布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`（抽屉，容器表面组件）与 `AetherPathListEditor`；`AetherSkeleton` / `AetherSpinner` 不绘制容器外壳）、基于 `image/draw` 的玻璃绘制核心（圆角 SDF 蒙版、单向柔影、115° 洗色、左上高光、左下角 L 形焦点高光与环境背景）、内置 5×7 位图字体，以及 `GlassCard`、`AetherButton`、`AetherBadge`、`AetherSwitch`、`AetherLabel`、`AetherCheckbox`/`AetherCheck`、`AetherRadio`/`AetherRadioGroup`、`AetherSlider`、`AetherProgress`、`AetherAlert`、`AetherTabs`、`AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherTopbar`/`AetherBottombar`/`AetherSidebar` 布局外壳、`AetherMenu`、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`、`AetherSkeleton`、`AetherSpinner`、`AetherPathListEditor`、`AetherDialog`、`AetherToast` 控件集合。验证方式为 `go vet ./...` 与 `go test ./...`：`tokens_test.go` 直接读取 `foundations/tokens.json` 校验 260 个色卡色值、双主题、阴影、表面、透明、圆角、密度、排版与动效，以及 `ContainerMode` 键值/优先级、控件尺寸与表格透明档位/布局外壳/菜单/表格/代码卡片/图表/内容组件/详情头/内容面板/抽屉/骨架/加载指示器/路径编辑器尺寸；`render_test.go` 做颜色、渲染像素、控件状态、容器模式与局部覆盖断言，并覆盖布局外壳、菜单、表格、代码卡片、图表、内容组件、详情页头/内容面板/抽屉、加载骨架/指示器、路径编辑器、输入框、文本域、选择器、对话框与轻提示渲染；另可运行 `cmd/showcase` 导出展示 PNG。`tools/token-check` 校验 Go 471 项。已知限制：无事件循环与动画计时器，过渡进度均为宿主可写状态；输入控件为绘制层（不含原生输入、光标、选区、IME 与滚动），选择器展开列表需宿主调用 `DrawMenu` 定位，对话框为即时绘制浮层（无模态焦点陷阱），Toast 定时由宿主驱动；布局外壳子项为轻量 `LayoutChild`（不内嵌任意组件树或事件分发，不提供 sticky/fixed、安全区、滚动或 720px 断点自动堆叠）；`AetherMenu` 为即时绘制浮层（无真实滚动条、滚轮事件、子菜单或点击外部收起）；`AetherTable` 为即时绘制数据表（单元格单行文本，不支持多行换行、自定义单元格控件、排序、分页、列宽拖拽、表头固定或点击事件，滚动由宿主承载；圆角按 Web `--ae-radius-lg` 取 16/10/0）；`AetherCodeCard` 为即时绘制视图（纯文本绘制，无词法着色、文本选择、光标或独立滚动条交互，`ScrollX` 与 `Copied` 由宿主驱动，剪贴板由 `CopyAction` 回调完成）；`AetherChart` 为即时绘制数据图（不做指针/键盘查值、不渲染可展开数据表、不做淡入动画、不自动计算刻度间隔，未实现缩放/平移，序列最多 4 条，`AddSeries` / `SetSeriesValues` 要求值数量与标签一致）；`AetherEmptyState` / `AetherStat` / `AetherSummary` 为静态即时绘制（图标为内置几何装饰，描述按 `\n` 换行不自动折词，不内嵌子控件或可展开内容，摘要条目为单行键值可选元信息，超宽由位图字体截断，操作按钮仅绘制形状）；`AetherDetailHeader` / `AetherContentPanel` 为即时绘制（详情头封面占位为内置折面三角而非 SVG、封面 `image.Image` 由宿主提供并按 cover-fit 采样、`CoverProgress` 淡入由宿主推进、宽/窄自动叠排阈值为内容宽 436px，内容面板按 `ContentAlign` 对齐并自动折行，两者均不内嵌子组件树或点击事件）；`AetherDrawer` 为即时绘制面板（不启动计时器或动画循环，`Open` / `OpenProgress` 由宿主写入，`StartOpen` / `StartClose` 仅标记开合并于减少动效时直达终态；`Body` 为位图字体折行文本而非子组件树，超出可用高度只绘制完整可见行，内部滚动/裁剪与自定义子控件由宿主在 `BodyBounds()` 内承担；关闭按钮与页脚操作仅绘制形状与命名的可访问辅助字符串，不含点击事件、焦点陷阱或键盘分发，宿主通过 `CloseBounds()` / `FooterActionBounds(index)` 命中测试后调用 `Hide()` 等状态方法，非 ASCII 字符仍为占位方框）；`AetherSkeleton` / `AetherSpinner` 为静态即时绘制（`ShimmerProgress` / `Angle` / `Progress` 仅保存宿主写入状态，`ReducedMotion` 回退静态轮廓，prism/fold/echo 用 2D 栅格近似 Web CSS 效果，不绘制外圈文字或无障碍角色）；`AetherPathListEditor` 为即时绘制状态机（不含原生输入框、光标、选区、IME、滚动或键盘事件分发，`EnterProgress` / `EditProgress` / `RemoveProgress` / `ErrorProgress` 由宿主推进，行数超过高度按图像边界裁切，默认 ASCII 文案，允许重复条目）；Spatial 2D 尚未实现；`AetherTabs` 不内嵌内容面板；`AetherAlert` 为静态提示条；位图字体仅覆盖 ASCII（非 ASCII 显示占位方框，普通控件未实现自动换行，代码卡片支持按宽度换行）；无真实背景模糊与背景采样，半透明仅在宿主开启 `WithBackdropBlurAvailable(true)` 时静态近似；详见 [platforms/go/README.md](../platforms/go/README.md)。
  - **Python 3 标准库零依赖包 v0.1.0**：位于 [platforms/python/](../platforms/python/README.md)，Python 3 + 仅标准库，零第三方依赖，包名 `aether_ui`，对应 `language/v0.1.0` 与本包版本 `0.1.0`。包含 token/色卡/主题、`resolve_surface` 表面解析（表面四档 × 透明档 × 无障碍实色回退、局部覆盖）、`ContainerMode` 容器表面开关（默认 `OFF`，`resolve_container_mode` 解析局部覆盖 > 主题 > 默认；`GlassCard`、`AetherTabs` 标签栏、布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`、`AetherDrawer`、`AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader`、`AetherContentPanel`、`AetherPathListEditor`、`AetherTable`、`AetherCodeCard` 与 `AetherChart` 的根/容器外壳遵循开关（`AetherSkeleton` / `AetherSpinner` 为平面加载元素、不绘制容器外壳）；`AetherMenu`、`AetherSelect` 下拉、`AetherDialog` 与 `AetherToast` 浮层及按钮/输入/开关/滑块/徽标/提示条等控件保持自身表面）、纯标准库 RGBA `Canvas` 绘制核心（圆角 SDF 抗锯齿、单向柔影、115° 洗色、左上高光、左下角 L 形焦点高光、环境背景与 zlib/struct PNG 编码器）、内置 5×7 位图字体，以及基础组件 `GlassCard`、`AetherButton`、`AetherBadge`、`AetherSwitch`、`AetherLabel`、交互控件 `AetherCheckbox`、`AetherRadio` / `AetherRadioGroup`、`AetherFieldGroup`、`AetherSlider`、`AetherProgress`、`AetherAlert`、`AetherTabs`、高级输入与浮层 `AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherDialog`、`AetherToast`、内容与路径 `AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`（含 `ContentAlign`）、`AetherPathListEditor`、数据展示 `AetherMenu`、`AetherTable`、`AetherCodeCard`、`AetherChart` 与布局/加载 `AetherTopbar`、`AetherBottombar`、`AetherSidebar`、`AetherDrawer`、`AetherSkeleton`、`AetherSpinner`。验证方式为 `platforms/python` 下 `python3 -m unittest discover -s tests`：`tests/` 直接读取 `foundations/tokens.json` 逐项校验（260 个色卡色值、双主题、表面、透明、圆角、密度、排版与动效等），并覆盖渲染像素、各组件状态与局部覆盖、`ContainerMode` 与浮层表面、SPDX 头与零第三方依赖检查，共 137 项通过；`showcase` 导出展示 PNG（含内容、数据展示、布局、抽屉与加载组件卡片）等价 Go `cmd/showcase`；支持共享排列方向 `Orientation`（`AetherTabs`、`AetherRadioGroup`、`AetherFieldGroup`，默认横向），暂无页面/路由切换编排与 keep-alive 原语。`tools/token-check` 校验 Python 546 项。已知限制：无事件循环与动画计时器，交互状态与过渡/定时进度（`check_progress` / `selection_progress` / `displayed_fraction` / `displayed_value` / `thumb_scale` / `knob_progress` / `open_progress` / `progress` / `timer_progress` / `enter_progress` / `edit_progress` / `remove_progress` / `error_progress` / `cover_progress` / `shimmer_progress` / `angle` 等）由宿主驱动；位图字体仅覆盖 ASCII（非 ASCII 显示占位方框，普通控件未实现自动换行，无 CJK 断行与词法着色）；`AetherContentPanel` 为即时绘制（不内嵌子组件树或点击事件，宿主通过 `action_bounds(index)` 命中操作按钮）；布局外壳与抽屉为轻量即时绘制（布局外壳只持有 `LayoutChild` 标签与宽高，抽屉正文为折行文本、超出高度只绘制完整可见行，内部滚动与子控件由宿主在 `body_bounds()` 内承担）；骨架与加载指示器为静态即时绘制（`shimmer_progress` / `angle` / `progress` 仅保存宿主写入状态，`ReducedMotion` 静态回退）；无真实背景模糊与背景采样，半透明仅在宿主开启 `with_backdrop_blur_available(True)` 时静态近似；`Canvas` 不提供撤销、图层树、文本选择、滚动或命中测试，`CoverImage` 仅接收原始 RGBA 像素；详见 [platforms/python/README.md](../platforms/python/README.md)。
  - **Unity / C# UPM 包 v0.1.0**：位于 [platforms/unity/](../platforms/unity/README.md)，UPM 包 `com.askaeth.aether-ui`（Unity `2022.3`，命名空间 `Aether.UI`），零外部依赖，对应 `language/v0.1.0` 与本包版本 `0.1.0`。`Runtime/Core/`（`AetherUI.Core`）包含 token 常量与查表、26 个语义色角色与颜色工具、5×2×26 = 260 色值表与五套配对色卡、主题与局部覆盖优先级、表面解析（表面四档 × 透明档 × 无障碍回退、`ContainerMode`）、圆角三档与三次贝塞尔动效；`Runtime/Components/`（`AetherUI.Components`）仅依赖 `AetherUI.Core` 与 Unity 内置 `UnityEngine.UIElements`（播放经反射按需绑定内置 `UnityEngine.Video`），包含 `AetherStyle`、`AetherElement`、`AetherFocusHighlight`、`AetherMeshBuilder`、`AetherSurfaceWashElement`、`AetherAnimation` 等视觉基础与完整组件集：首批控件 `AetherCard`、`AetherButton`（Primary / Secondary / Danger / Ghost / Soft / Icon）、`AetherBadge`、`AetherAlert`、`AetherSwitch`、`AetherCheckbox`（含半选）、`AetherRadio` / `AetherRadioGroup`、`AetherFieldGroup`、`AetherOrientation`、`AetherSlider`、`AetherProgress`、`AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherTabs` / `AetherTabItem`、`AetherList` / `AetherListItem`；浮层 `AetherDialog`、`AetherDrawer`、`AetherToast` / `AetherToastRegion`、`AetherMenu`；布局外壳 `AetherTopbar` / `AetherBottombar` / `AetherSidebar`（含 `AetherLayoutShell` / `AetherLayoutItem`）；加载 `AetherSkeleton`、`AetherSpinner`；数据展示 `AetherTable`、`AetherCodeCard`、`AetherChart`；内容表面 `AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`；路径 `AetherPathListEditor`、媒体 `AetherVideoPlayer`（含直播 UI 模式）、动态动效辅助 `AetherMotion` 与页面/视图切换编排 `AetherViewTransition`（含 `AetherKeepAliveSlot` 与 `AetherElement.KeepAlive` / `KeepAliveKey`）。含左下角 L 形焦点高光、默认 `Off` 的 `ContainerMode`（容器范围见 4.3）与 `AccessibleName` / `AccessibleDescription` / `AccessibleRole` 无障碍字段。验证方式为 `platforms/unity/tools/verify-unity.sh` 将包、测试与 `foundations/tokens.json` 同步到 `ml` 的临时目录，以 Tuanjie 2022.3 批处理编译并运行 Editor 组合测试 `Aether.UI.Tests.AetherAllTestRunner.Run`（默认 11 个套件）：Core `PASSED (4422 checks)` + Components `PASSED (1061 checks)` + Overlays `PASSED (714 checks)` + Layout `PASSED (184 checks)` + Loading `PASSED (187 checks)` + Data `PASSED (569 checks)` + Content `PASSED (580 checks)` + Path `PASSED (352 checks)` + Media `PASSED (830 checks)` + Motion `PASSED (269 checks)` + ViewTransition `PASSED (697 checks)`，共 9865 项通过；源文件保留 SPDX 版权头（`Aether UI · Unity 0.1.0`）。`tools/token-check` 暂无 Unity 校验器，动态发现目录后跳过并报告。已知限制：UI Toolkit 无真实背景模糊/背景采样（半透明表面只绘制解析填充并显式标记 `BackdropBlurFallbackActive` / `FallbackReason`）、无 CSS `box-shadow` 柔影与内阴影（从不绘制实线边框与内阴影）、无 UXML/USS 资源与 SVG 渲染器、无内置等宽字体与代码语法高亮、输入控件包装内置 `TextField`、`AetherSelect` 菜单为同树绝对定位且无内置滚动、`AetherTabs` 仅标签栏与可选内容宿主、布局外壳无 `sticky/fixed` 定位（侧栏支持 720px 宿主驱动堆叠）、表格单元格单行且无排序/分页/列宽拖拽/行内编辑、代码卡片无语法高亮（复制走宿主回调）、图表无指针 tooltip/缩放平移、无完整运行时读屏节点 API（由宿主接入）、系统偏好由宿主通过 `With...` 传入；`AetherMotion` 为纯 opt-in 动态进出场辅助（fade/rise/scale/collapse、Enter/Exit/Remove，可取消/等待，仅动画目标元素自身，减少动效来自 `AetherTheme.ReducedMotion`，无 Web Animations API / 合成器 CSS keyframes / CSS class 层叠）；`AetherViewTransition` 为纯 opt-in 编排原语（无路由表/URL/历史，无 Web View Transitions 快照层，帧由 UI Toolkit 调度器约 16ms 或 `Advance` 驱动，减少动效来自主题/选项）；keep-alive 保留实例/状态/事件与子树，恢复时还原过渡相关内联样式快照但不写入 `width`/`position`、不冻结布局尺寸；`AetherOrientation` / `AetherFieldGroup` 支持横向/竖向排列与窄宽裁剪；`AetherVideoPlayer` 的 Unity 反射后端依赖宿主启用内置 `com.unity.modules.video`（不捆绑播放库）、直播无 DVR/直播边缘/无字幕轨道解析；Spatial 2D 与其余通用媒体组件（媒体列表等）尚未实现，嵌套表面自动分层混色与 CSS `letter-spacing` / `clamp()` 未实现，长度使用 UI Toolkit 逻辑像素且未实现系统字体缩放、安全区适配或通用响应式断点自动重排（仅侧栏 720px 与详情头 436px 宽窄叠排）；详见 [platforms/unity/README.md](../platforms/unity/README.md)。Unity 0.1.0 对应仓库标签 `unity/v0.1.0` 与 UPM 包 `com.askaeth.aether-ui@0.1.0`，可通过 UPM Git URL `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.0` 或 GitHub Release 提供的 `com.askaeth.aether-ui-0.1.0.tgz` 安装，发行说明见 [Unity 0.1.0 发布说明](release-unity-v0.1.0.md)。
  - **token-check 工具 v0.1.0**：位于 [tools/token-check/](../tools/token-check/README.md)，仅 Python 3 标准库、只读、无网络、不在仓库生成临时文件。读取 `foundations/tokens.json` 校验 Web（`aether-tokens.css` / `aether-palettes.css`，474 项）、JVM（`Tokens.java` / `PaletteValues.java`，323 项）、Go（`tokens.go` / `palette_data.go`，471 项）与 Python（`tokens.py` / `theme.py`，546 项），共 1814 项全部通过（退出码 0）；动态发现 `platforms/` 子目录，缺少校验器的平台（当前 Unity 目录）跳过并报告。
  - **Aether Studio 只读版**：位于 [studio/](../studio/README.md)，纯静态 `file://` 查看器，提供概览、令牌、平台映射、差异与边界四个视图（数据来自 `studio/studio-tokens.js` 的只读快照，页面根级 `data-ae-container="on"` 仅用于本页呈现）。概览展示 `language/v0.1.0` 与 `web/v0.1.5`、JVM / Go / Python / Unity `0.1.0` 的版本对应、5 / 10 平台已实现状态（Web / JVM / Go / Python / Unity 已实现，Apple / Android / Windows / Flutter / Unreal Engine 4/5 规划中）、独立外观控制轴与容器表面开关；平台映射展示 Web v0.1.5、JVM v0.1.0、Go v0.1.0、Python v0.1.0、Unity v0.1.0 的实现映射、容器表面开关、组件覆盖、验证方式与已知限制（JVM headless 验证、Go `go vet` / `go test` 通过、Python `unittest` 验证通过、Unity Tuanjie 2022.3 批处理 10 个套件 Core 4422 + Components 958 + Overlays 714 + Layout 184 + Loading 187 + Data 569 + Content 580 + Path 352 + Media 830 + Motion 269 = 9065 checks 通过），以及 tools/token-check v0.1.0 的检查范围与对齐校验结果（Web 474 + JVM 323 + Go 471 + Python 546 = 1814 项全部通过；Unity 暂无校验器，动态跳过），Apple/Android/Windows/Flutter/Unreal Engine 4/5 标注「规划中 · 未开发」并仅列映射方向示例；差异与边界包含容器表面开关五端语义（Web `data-ae-container`、JVM `ContainerMode`、Go `ContainerOff` / `ContainerOn`、Python `ContainerMode`、Unity `AetherContainerMode`）、局部覆盖优先级、无障碍与降级差异、Spatial 与透明折砖实验边界。当前只读，不提供编辑、导出、对比度编辑、token 转换或平台预览，也不执行 token-check 脚本或写文件，不成为任何平台运行时依赖，不替代各平台库与 token-check 的发布和验证。
- **规划中的平台库**：Apple/SwiftUI、Android/Compose、Windows/WinUI、Flutter/Dart、Unreal Engine 4/5（C++、Blueprint、UMG / Slate、材质 HLSL）仍规划中，未开发、未发布；文中的映射表是设计方向示例。Unity 已以 `com.askaeth.aether-ui` 0.1.0 交付完整 UI Toolkit 组件集（含媒体播放器 `AetherVideoPlayer` 与动态动效辅助 `AetherMotion`；Spatial 2D 与其余通用媒体组件尚未实现），尚未实现范围见 `platforms/unity/README.md`。
- **待单独验证的 H5 方砖折射**：技术调研与原型仅限实验，仍未进入 Web 通用组件或其他平台现成功能。

本文由前期讨论结果与后来明确的约束整理而成，是可演进的设计基线，不是对聊天原文逐字复刻；若本文与某平台实现细节不同，应将实现差异记录并决定是否更新共享契约。
