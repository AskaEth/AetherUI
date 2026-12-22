# Aether Unity 0.1.0 发布说明

**版本对应：设计语言 `language/v0.1.0` ↔ Unity 平台 `unity/v0.1.0`。** UPM 包为 `com.askaeth.aether-ui` 版本 `0.1.0`，与仓库标签 `unity/v0.1.0` 及 GitHub Release 提供的 UPM tarball `com.askaeth.aether-ui-0.1.0.tgz` 同步。设计语言版本仍为 `v0.1.0`，Web 保持 `web/v0.1.5`（`@askaeth/aether-ui@0.1.5`），JVM / Java Swing、Go、Python 与 tools 版本保持 `0.1.0`。

本页记录 Unity 平台首个发行版本（`unity/v0.1.0`）的功能与组件清单、安装方式、验证摘要、要求、已知限制与发行包内容。Web 各版本的历史发布说明（[Web 0.1.5 发布说明](release-web-v0.1.5.md)、[Web 0.1.4 发布说明](release-web-v0.1.4.md)、[Web 0.1.3 发布说明](release-web-v0.1.3.md)、[Web 0.1.2_b 发布说明](release-web-v0.1.2_b.md)、[Web 0.1.2 发布说明](release-web-v0.1.2.md)、[Web 0.1.1 发布说明](release-web-v0.1.1.md) 与 [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)）均保持原貌。

## 功能与组件清单

Unity 包（`platforms/unity/`，命名空间 `Aether.UI`）零外部依赖，包含两个运行时程序集：`AetherUI.Core` 与 `AetherUI.Components`（仅依赖核心与 Unity 内置 `UnityEngine.UIElements`；视频播放通过反射按需绑定内置 `UnityEngine.Video`，不捆绑播放库）。所有源文件保留 SPDX 版权头（`Aether UI · Unity 0.1.0` / `Copyright 2026 AskaEth` / `Apache-2.0`）。

### Core（`Runtime/Core/`）

- `AetherTokens`：token 常量与查表。
- `AetherColor`：颜色转换、混色、对比度与 26 个语义色角色。
- `AetherPaletteData` / `AetherPalette`：五套配对色卡（`default` / `ice` / `blush` / `twilight` / `midnight`，5×2×26 = 260 色值）与绑定实例。
- `AetherTheme` / `AetherOverrides`：主题（Mode、PaletteName、Density、RadiusMode、SurfaceMode、TransparencyLevel、ContainerMode、ReducedTransparency、HighContrast、ReducedMotion、BackdropBlurAvailable）与局部覆盖。
- `AetherSurfaceResolver`：表面四档 × 透明档 × 无障碍实色回退、`ContainerMode`。
- `AetherRadiusMode`：圆角三档 × panel / control / micro（24/12/8、10/6/3、0/0/0）。
- `AetherEasing`：三次贝塞尔、时长（fast 140ms / slow 220ms）、按压缩放。

### UI Toolkit 组件（`Runtime/Components/`）

- **视觉基础**：`AetherStyle`、`AetherElement`、`AetherFocusHighlight`、`AetherMeshBuilder`、`AetherSurfaceWashElement`、`AetherAnimation`。
- **基础控件**：`AetherCard`、`AetherButton`（Primary / Secondary / Danger / Ghost / Soft / Icon）、`AetherBadge`、`AetherAlert`、`AetherSwitch`、`AetherCheckbox`（含半选）、`AetherRadio` / `AetherRadioGroup`、`AetherSlider`、`AetherProgress`、`AetherTextField`（含 `AetherTextInputBase`）、`AetherTextArea`、`AetherSelect`、`AetherTabs` / `AetherTabItem`、`AetherList` / `AetherListItem`。
- **浮层组件**：`AetherDialog`（含 `AetherDialogAction` / `AetherDialogBackdrop`）、`AetherDrawer`（含 `AetherDrawerAction` / `AetherDrawerSide`）、`AetherToast` / `AetherToastRegion`（含 `AetherToastTone`）、`AetherMenu` / `AetherMenuItem`。
- **布局外壳**：`AetherLayoutShell` / `AetherLayoutItem` 与派生 `AetherTopbar`、`AetherBottombar`、`AetherSidebar`（侧栏支持 720px 宿主驱动窄屏堆叠）。
- **加载组件**：`AetherSkeleton`（Text / Block / Circle，100° 裁剪网格扫光）、`AetherSpinner`（Orbit / Prism / Fold / Echo）。
- **数据展示**：`AetherTable`、`AetherCodeCard`、`AetherChart`（Line / Area / Bar / Sparkline，最多 4 条系列、可展开数据表与键盘选点）、`AetherMeshAccumulator`（internal）。
- **内容表面**：`AetherEmptyState`、`AetherStat`、`AetherSummary`（含 `AetherSummaryItem`）、`AetherDetailHeader`（436px 宽窄叠排、宿主提供 `Texture2D` 封面）、`AetherContentPanel`，以及 `AetherContentTypes` / `AetherContentLimitations`。
- **路径列表编辑器**：`AetherPathListEditor`（添加 / 行内编辑 / 移除 / 错误提示 / 空状态 / 禁用 / 过渡进度，默认中文文案可覆盖）。
- **媒体组件 `AetherVideoPlayer`**（`Runtime/Components/Media/`）：UI Toolkit 视频播放器，玻璃控制栏与中央播放 / 重播按钮、三层进度条与时间标签、音量 / 静音、倍速菜单（默认 `0.5 / 0.75 / 1 / 1.25 / 1.5 / 2×`）、循环、全屏、等待层与错误重试、自有 RenderTexture 生命周期与 `Dispose`；默认 `AetherUnityVideoBackend` 通过反射按需绑定内置 `UnityEngine.Video.VideoPlayer`，可注入 `IAetherVideoBackend`（含 `AetherSimulatedVideoBackend`）；不捆绑 HLS / DASH / DRM 或任何播放库，宿主需启用内置 `com.unity.modules.video`（未启用时组件仍可编译与构造，`Prepare` / `Play` 返回 `false` 并明确报错）。**直播 UI 模式**：`LiveMode`（`Auto` / `True` / `False`）、`SetLive`、`AetherVideoLiveDetector` 基于 URL 协议 / 流式扩展名启发式检测与后端标志、玻璃 LIVE 徽标、直播标签与无回看状态；直播时禁用进度条与倍速（`HasDvrWindow` 恒为 `false`），保留播放 / 暂停、音量、静音、全屏、循环；VOD 保留完整进度 / 时长 / 倍速。
- **动态动效辅助 `AetherMotion`**（`Runtime/Components/Motion/`）：纯 opt-in 动态进出场辅助，对应 Web `.ae-enter-*` / `.ae-exit-*` 与 `Aether.motion.enter/exit/remove`。变体 `Fade` / `Rise` / `Scale` / `Collapse`，静态 `Enter` / `Exit` / `Remove` 返回可取消 / 等待的 `AetherMotionHandle`（`Cancel` / `CompleteImmediately` / `Advance` / `Then` / `Finished` / `Completion`），支持延迟 / 错峰、自定义时长与缓动、减少动效；默认曲线与时长取自 `tokens.motion.dynamic`（Enter 220ms、Exit/Remove 140ms、rise 8px、scale 0.96）。仅动画传入元素自身，不遍历或改写子元素，不自动改动任何既有组件或浮层动画。

### 设计语义与无障碍

- **`ContainerMode` 默认 `Off`**：容器范围为 `AetherCard`、`AetherTabs` 标签栏、`AetherList`、`AetherDrawer`、`AetherTopbar` / `AetherBottombar` / `AetherSidebar`、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`（封面始终保留）、`AetherContentPanel`、`AetherPathListEditor` 与 `AetherVideoPlayer`（根表面遵循开关）。OFF 时不绘制背景、洗色 / 高光、模糊与阴影，保留布局、内边距、圆角、色卡与内部状态；局部覆盖优先且不向普通子元素继承；`AetherDialog`、`AetherToast` / `AetherToastRegion`、`AetherMenu` 浮层与控件保持自身表面；`AetherSkeleton` / `AetherSpinner` 为平面加载元素、`AetherMotion` 为纯辅助类，均不读取容器轴。
- **L 形焦点高光**：2px 描边沿左侧边下半 50% 与底边左半 50% 渐隐，由 `AetherFocusHighlight` / `AetherMeshBuilder.BuildFocusHighlight` 网格绘制；非填充控件使用 `primary`、非法输入使用 `danger`，填充控件按填充相对亮度自适应（深色填充配浅色 `onPrimary` / `onDanger`，浅色填充配深色约 55% 半透明高光）；高对比改为 3px `text` 色实线轮廓，减少动效保持静态高光且过渡归零；焦点环图层不参与命中与布局。
- **无障碍字段**：`AccessibleName`、`AccessibleDescription` 与语义角色 `AccessibleRole`，以及 `focusable` / `tabIndex` 与键盘行为（Space/Enter、方向键、Home/End、Escape 等）。
- **UI Toolkit 无背景模糊回退**：`AetherStyle.BackdropBlurSupported = false`；半透明表面只绘制解析填充（模糊半径 0）并显式标记 `BackdropBlurFallbackActive` 与 `FallbackReason`；宿主未声明背景模糊、减少透明度或高对比时回退为实色。

## 安装方式

Unity 2022.3 工程可通过 Unity Package Manager 安装 UPM 包 `com.askaeth.aether-ui`（0.1.0）：

1. **UPM Git URL**（Window → Package Manager → Add package from git URL）：
   `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.0`
2. **UPM tarball**：从 GitHub Release `unity/v0.1.0` 下载 `com.askaeth.aether-ui-0.1.0.tgz`，在 Package Manager 中使用 Add package from tarball 安装。
3. **本地路径**（可选）：将 `platforms/unity/` 目录复制或链接到工程 `Packages/` 或通过 Add package from disk 指向 `platforms/unity/package.json`。

在 `Packages/manifest.json` 中以 Git URL 声明时的写法：

```json
{
  "dependencies": {
    "com.askaeth.aether-ui": "https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.0"
  }
}
```

使用前需确认工程启用内置 `com.unity.modules.uielements` 模块（Unity 2022.3 工程通常默认启用）；`AetherVideoPlayer` 的实际播放需要宿主启用内置 `com.unity.modules.video`，未启用时组件仍可编译与构造，`Prepare` / `Play` 返回 `false` 并通过 `ErrorOccurred` 报告明确错误，宿主也可通过 `SetBackend(IAetherVideoBackend)` 注入自定义后端。`package.json` 的 `dependencies` 为空对象，不引入任何第三方包。

## 验证摘要

- **Tuanjie 2022.3 批处理验证**：`platforms/unity/tools/verify-unity.sh` 将包、测试与 `foundations/tokens.json` 同步到 `ml` 主机临时目录 `D:\tmp\aether-unity-<id>`（不写入家目录），以 Tuanjie `2022.3.62t20_cb1d03ff0a43`（`D:\TuanjieEditor\Tuanjie.exe`）`-batchmode -nographics` 编译并运行 Editor 组合测试 `Aether.UI.Tests.AetherAllTestRunner.Run`，结束后清理远端临时目录。日志依次输出 10 行 `PASSED (N checks)`：

| 顺序 | 套件 | 覆盖内容 | 实测 |
| --- | --- | --- | --- |
| 1 | `AetherCoreTestRunner.Run` | tokens / 主题 / 色卡 / 表面 / 圆角 / 动效 | `PASSED (4422 checks)` |
| 2 | `AetherComponentsTestRunner.Run` | UI Toolkit 基础、首批 14 个组件、焦点网格、降级与覆盖 | `PASSED (958 checks)` |
| 3 | `AetherOverlaysTestRunner.Run` | Dialog / Drawer / Toast / ToastRegion / Menu | `PASSED (714 checks)` |
| 4 | `AetherLayoutTestRunner.Run` | Topbar / Bottombar / Sidebar / 布局子项与响应式 | `PASSED (184 checks)` |
| 5 | `AetherLoadingTestRunner.Run` | Skeleton / Spinner | `PASSED (187 checks)` |
| 6 | `AetherDataTestRunner.Run` | Table / CodeCard / Chart | `PASSED (569 checks)` |
| 7 | `AetherContentTestRunner.Run` | EmptyState / Stat / Summary / DetailHeader / ContentPanel / 能力说明 | `PASSED (580 checks)` |
| 8 | `AetherPathTestRunner.Run` | PathListEditor | `PASSED (352 checks)` |
| 9 | `AetherMediaTestRunner.Run` | VideoPlayer / 控制栏 / 直播 UI / 后端接缝与限制说明 | `PASSED (830 checks)` |
| 10 | `AetherMotionTestRunner.Run` | Motion 辅助（Enter/Exit/Remove、取消/反转、减少动效、子元素隔离） | `PASSED (269 checks)` |

合计 **9065 checks** 全部通过（10 个套件）。验证脚本的临时工程在 `Packages/manifest.json` 中显式启用内置 UIElements 模块（未启用 Video 模块，用于同时验证缺失模块时的明确错误与降级路径）。

- **跨端令牌对齐**：`python3 tools/token-check/check.py` 通过，检查 1814 项、通过 1814、失败 0（Web 474、JVM 323、Go 471、Python 546；跳过平台 1 个：Unity 目录暂无校验器，动态跳过并报告），Unity 自身由 `AetherAllTestRunner` 的 10 个套件校验 token 与组件行为（Unity 0.1.0 的 9065 checks 与 token-check 1814 项（Unity skipped 1）均保持不变）。
- **元数据与语法检查**：`platforms/unity/package.json` 可解析，`npm pack --dry-run` 白名单仅含预期文件（见下节）；`node --check` 通过 `studio/studio.js` 等相关脚本；`git diff --check` 无空白错误。
- **版本与链接一致性**：README、docs、Studio 与根首页的版本标注统一为设计语言 `v0.1.0`、Web `v0.1.5`、JVM / Go / Python / Unity / tools `0.1.0`，平台状态保持 5 / 10 已实现，Unity 验证保持 10 个套件 9065 checks，token-check 保持 1814（Unity skipped 1）。
- **未改动 / 未执行**：历史 Web 发布说明（`docs/release-web-v0.1.1.md` 至 `docs/release-web-v0.1.5.md` 及 `docs/verification-web-v0.1.0.md`）与 `foundations/tokens.json` 未修改。本次只准备发布材料，未创建或推送 tag、未 push、未发布 GitHub Release、未打包最终资产。

## 要求与已知限制

### 要求

- Unity `2022.3`（Tuanjie `2022.3` 验证），C#，UI Toolkit（`UnityEngine.UIElements`）。
- 需启用内置 `com.unity.modules.uielements`（通常默认启用）；`AetherVideoPlayer` 的实际播放需宿主启用内置 `com.unity.modules.video`。
- 零外部依赖（`package.json` 的 `dependencies: {}`），不依赖 UXML / USS 资源或额外包。
- 宿主负责读取系统高对比 / 减少动效 / 减少透明度偏好并通过 `AetherTheme.With...` 传入，以及接入运行时读屏节点。

### 已知限制

- **无背景模糊**：UI Toolkit 2022.3 不支持 `backdrop-filter` / 背景采样；半透明表面只绘制解析后的半透明填充（模糊半径 0），并显式标记 `BackdropBlurFallbackActive` 与 `FallbackReason`；宿主关闭背景模糊、减少透明度或高对比时回退为实色。
- **无 CSS 阴影 / 滤镜**：不绘制 `box-shadow` 柔影层与内阴影，从不绘制实线边框；层级以填充、半透明和 `AetherSurfaceWashElement` 的渐变洗色 / 左上高光近似。
- **无 UXML / USS 资源**：全部样式以内联 `style` 在 C# 中设置；未提供预制 UXML / USS 或 `Runtime/Resources` 资源。
- **无内置 SVG / 字体资源**：空状态图标与详情头封面占位为生成几何网格（非 SVG）；不打包等宽、代码或 CJK 字体，代码卡片使用项目 / 主题字体 14px。
- **输入控件**：`AetherTextField` / `AetherTextArea` / 路径编辑器输入包装 Unity 内置 `TextField` 以保留原生输入、光标、选区与输入法；占位符为叠加 `Label`。
- **选择器与浮层**：`AetherSelect` 下拉菜单、`AetherDialog`、`AetherMenu` 与 `AetherToast` 都是同一 `VisualElement` 树中的元素 / 绝对定位子元素，宿主需保证父级 `overflow` 可见与合适层级；`AetherSelect` 菜单不内置滚动 / 虚拟化；`AetherDialog` 不接管系统级焦点陷阱。
- **组件能力差异**：表格单元格单行且无排序 / 分页 / 列宽拖拽 / 固定表头 / 行内编辑；代码卡片无语法高亮，复制通过 `CopyAction` 回调交给宿主；图表无指针 tooltip / 十字参考线 / 缩放平移，最多 4 条系列；布局外壳不提供 `sticky/fixed` 定位（侧栏 720px 与详情头 436px 由宿主驱动）；`AetherTabs` 仅标签栏与可选内容宿主；路径编辑器无持久化 / 拖拽排序。
- **无障碍与动效**：Unity 2022.3 UI Toolkit 未提供完整的运行时读屏节点 API，本包提供 `focusable` / `tabIndex`、`AccessibleName` / `AccessibleDescription` / `AccessibleRole` 字段与键盘处理，读屏节点与系统偏好由宿主接入；过渡使用 `IStyle.transitionDuration` / `transitionProperty` 与 UI Toolkit 调度器，元素未挂接 Panel 时动画直接到达终态；`AetherMotion` 无 Web Animations API / 合成器 CSS keyframes / CSS class 层叠，减少动效来自 `AetherTheme.ReducedMotion` / `options.ReducedMotion`，`Collapse` 需已知高度（否则立即 no-op），对已分离元素执行 Exit 仍应用终态内联样式。
- **媒体播放**：`AetherVideoPlayer` 的默认 `AetherUnityVideoBackend` 通过反射绑定内置 `UnityEngine.Video.VideoPlayer`（宿主需启用 `com.unity.modules.video`）；不捆绑 HLS / DASH / DRM 或任何播放库；直播判定仅基于 URL 协议 / 流式扩展名或后端标志，`UnityEngine.Video` 不暴露 DVR 可寻址窗口、直播边缘或落后量测量，因此直播 UI 为无 DVR 呈现（禁用进度与倍速，保留播放 / 暂停、音量、静音、全屏、循环）；不支持字幕 / 多音轨 / 多来源回退；全屏依赖 `Screen.fullScreen` 或宿主 `FullscreenHandler` 回调；`SetVideoClip(object)` 以 `object` 接收以保持无 Video 模块时可编译。
- **未实现范围**：Spatial 2D 与 Web 的其余通用媒体组件（媒体列表 / 播放队列 / 时间同步文本等）尚未实现；Unreal / Apple 等规划平台不在本包范围；未实现嵌套表面自动分层混色与 CSS `letter-spacing` / `clamp()`；长度使用 UI Toolkit 逻辑像素，未实现系统字体缩放、安全区适配或通用响应式断点自动重排。

## 发行包内容

UPM 发布包由 `platforms/unity/package.json` 的 `files` 白名单限定，仅包含以下内容（不含 `Tests/` 与 `tools/`）：

| 路径 | 内容 |
| --- | --- |
| `package.json` | UPM 清单：名称 `com.askaeth.aether-ui`、版本 `0.1.0`、`unity` `2022.3`、`license` `Apache-2.0`、`dependencies: {}`、`aether.language` `language/v0.1.0` 与 `files` 白名单 |
| `Runtime/` | `AetherUI.Core`（`Runtime/Core/`）与 `AetherUI.Components`（`Runtime/Components/`，含 Overlays / Layout / Loading / Data / Content / Path / Media / Motion）全部 C# 源码与 asmdef |
| `README.md` | 包说明、目录结构、视觉基础、组件清单、用法示例、验证链路与已知限制 |
| `CHANGELOG.md` | Unity 平台更新日志（0.1.0 章节） |
| `LICENSE.md` | Apache License 2.0 全文（与仓库根 `LICENSE` 一致） |
| `NOTICE.md` | 版权与许可声明（`Aether UI` / `Copyright 2026 AskaEth` / Apache License 2.0，与仓库根 `NOTICE` 一致） |

`Runtime/` 下全部源文件保留 SPDX 版权头 `Aether UI · Unity 0.1.0` / `Copyright 2026 AskaEth` / `SPDX-License-Identifier: Apache-2.0`。仓库中的 `platforms/unity/Tests/`（Editor 测试套件与测试入口）与 `platforms/unity/tools/`（`verify-unity.sh`、`run-verify.ps1` 与说明）保留在源码仓库，不随 UPM 包分发。

## 接入与版本对应

- 标签：仓库标签 `unity/v0.1.0`（随本次 Unity 0.1.0 发布创建）；现有标签还包括 `language/v0.1.0` 与 `web/v0.1.0` 至 `web/v0.1.5`。
- 版本对应：`Unity 0.1.0` ↔ `unity/v0.1.0` ↔ `com.askaeth.aether-ui@0.1.0` ↔ UPM tarball `com.askaeth.aether-ui-0.1.0.tgz`；对应设计语言 `language/v0.1.0`；Web 保持 `web/v0.1.5`，JVM / Go / Python / tools 保持 `0.1.0`。
- 升级与兼容：作为首个 Unity 版本，无旧版本迁移步骤；共享语义与 `foundations/tokens.json` 的 `language/v0.1.0` 一致，设计语言版本未变。后续修复将按 `platforms/unity/CHANGELOG.md` 记录并更新对应版本。

## 关联文档

- [仓库与交付架构](architecture.md)
- [组件行为](components.md)
- [跨平台设计基础](cross-platform-design-foundation.md)
- [设计语言](design-language.md)
- [Unity 包说明](../platforms/unity/README.md)
- [Unity 更新日志](../platforms/unity/CHANGELOG.md)
- [Web 0.1.5 发布说明](release-web-v0.1.5.md)
- [Web 0.1.4 发布说明](release-web-v0.1.4.md)
- [Web 0.1.3 发布说明](release-web-v0.1.3.md)
- [Web 0.1.2_b 发布说明](release-web-v0.1.2_b.md)
- [Web 0.1.2 发布说明](release-web-v0.1.2.md)
- [Web 0.1.1 发布说明](release-web-v0.1.1.md)
- [Web 0.1.0 首版确认验证记录](verification-web-v0.1.0.md)
- [Aether Studio 只读版说明](../studio/README.md)
- [JVM / Java Swing 基础包](../platforms/jvm/README.md)
- [Go 标准库零依赖包](../platforms/go/README.md)
- [Python 3 标准库零依赖包](../platforms/python/README.md)
