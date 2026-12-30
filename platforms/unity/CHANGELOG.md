# Aether UI Unity 更新日志

本文件记录 Aether UI Unity 平台（UPM 包 `com.askaeth.aether-ui`）各发行版本的变更，最新版本在前。

- **版本对应**：以下所有 Unity 版本均对应设计语言 `v0.1.0`（`language/v0.1.0`）。
- **标签与包名**：Unity `X.Y.Z` 对应仓库标签 `unity/vX.Y.Z`、UPM 包 `com.askaeth.aether-ui@X.Y.Z` 与 GitHub Release 提供的 UPM tarball `com.askaeth.aether-ui-X.Y.Z.tgz`（例如 `0.1.1` ↔ `unity/v0.1.1` ↔ `com.askaeth.aether-ui@0.1.1`）。
- **发行包携带规则**：每次发版的 UPM 包必须包含本文件、`LICENSE.md`、`NOTICE.md` 与 `README.md`，由 `platforms/unity/package.json` 的 `files` 白名单限定（`Runtime/`、`README.md`、`CHANGELOG.md`、`LICENSE.md`、`NOTICE.md`，不含 `Tests/` 与 `tools/`）。
- 历史发布说明见 [Unity 0.1.0 发布说明](../../docs/release-unity-v0.1.0.md)。

## 0.1.1 — unity/v0.1.1

2026-12-30 · 设计语言 `language/v0.1.0` · [发布说明与下载](https://github.com/AskaEth/AetherUI/releases/tag/unity/v0.1.1)

- `AetherViewTransition` 支持视图退出、渲染、进入、取消和跨页保留。取消时多个保留节点会回到原来的兄弟顺序。销毁期间，取消回调无法重新启动切换。
- `AetherOrientation` 支持纵向标签页和单选组，`AetherFieldGroup` 可组合多个字段。单选项换组后，原组会同步更新成员和选中状态。
- Unity 6.7 及以上版本在关闭域重载时自动重置动效状态和视频类型缓存。视频模块的查找范围限于 Unity 当前加载的程序集。

## 0.1.0 — unity/v0.1.0

对应设计语言 `v0.1.0`；Web 保持 `0.1.5`、JVM / Java Swing、Go、Python 与 tools 版本保持 `0.1.0`。首个 Unity 平台发行版本：UPM 包 `com.askaeth.aether-ui`（Unity `2022.3`，命名空间 `Aether.UI`，零外部依赖），包含 `AetherUI.Core` 与 `AetherUI.Components` 两个运行时程序集。

### 新增

- **Core（`Runtime/Core/`）**：token 常量与查表、颜色转换 / 混色 / 对比度与 26 个语义色角色、五套配对色卡（`default` / `ice` / `blush` / `twilight` / `midnight`，5×2×26 = 260 色值）、`AetherTheme` / `AetherOverrides` 主题与局部覆盖、`AetherSurfaceResolver` 表面解析（表面四档 × 透明档 × 无障碍实色回退、`ContainerMode`）、`AetherRadiusMode` 圆角三档（panel / control / micro）与 `AetherEasing` 三次贝塞尔 / 时长 / 按压缩放。
- **UI Toolkit 视觉基础（`Runtime/Components/`）**：`AetherStyle`（表面应用与模糊回退标记、圆角 / 排版 / 过渡 / 颜色工具）、`AetherElement` 组件基类（主题 / 覆盖 / 表面 / 容器 / 禁用 / 无障碍）、`AetherFocusHighlight` 与 `AetherMeshBuilder`（L 形焦点高光、轮廓、圆角渐变洗色、折线网格）、`AetherSurfaceWashElement`（115° 洗色 + 左上高光）与 `AetherAnimation` 调度器过渡辅助。
- **基础控件**：`AetherCard`、`AetherButton`（Primary / Secondary / Danger / Ghost / Soft / Icon）、`AetherBadge`、`AetherAlert`、`AetherSwitch`、`AetherCheckbox`（含半选）、`AetherRadio` / `AetherRadioGroup`、`AetherSlider`、`AetherProgress`、`AetherTextField`（含 `AetherTextInputBase`）、`AetherTextArea`、`AetherSelect`、`AetherTabs` / `AetherTabItem`、`AetherList` / `AetherListItem`。
- **浮层组件**：`AetherDialog`（含 `AetherDialogAction` / `AetherDialogBackdrop`）、`AetherDrawer`（含 `AetherDrawerAction` / `AetherDrawerSide`）、`AetherToast` / `AetherToastRegion`（含 `AetherToastTone`）与 `AetherMenu` / `AetherMenuItem`。
- **布局外壳**：`AetherLayoutShell` / `AetherLayoutItem` 及派生 `AetherTopbar`、`AetherBottombar`、`AetherSidebar`（侧栏支持 720px 宿主驱动窄屏堆叠）。
- **加载组件**：`AetherSkeleton`（Text / Block / Circle，100° 裁剪网格扫光）与 `AetherSpinner`（Orbit / Prism / Fold / Echo）。
- **数据展示组件**：`AetherTable`、`AetherCodeCard`、`AetherChart`（Line / Area / Bar / Sparkline，最多 4 条系列、可展开数据表与键盘选点）与共享网格累加器 `AetherMeshAccumulator`。
- **内容表面组件**：`AetherEmptyState`、`AetherStat`、`AetherSummary`（含 `AetherSummaryItem`）、`AetherDetailHeader`（436px 宽窄叠排、宿主提供 `Texture2D` 封面）与 `AetherContentPanel`，以及 `AetherContentTypes` / `AetherContentLimitations`。
- **路径列表编辑器**：`AetherPathListEditor`（添加 / 行内编辑 / 移除 / 错误提示 / 空状态 / 禁用 / 宿主驱动与内置调度器过渡，默认中文文案可覆盖）。
- **媒体组件 `AetherVideoPlayer`（`Runtime/Components/Media/`）**：UI Toolkit 视频播放器，玻璃控制栏与中央播放 / 重播按钮、三层进度条与时间标签、音量 / 静音、倍速菜单、循环、全屏、等待层与错误重试、自有 RenderTexture 生命周期；默认 `AetherUnityVideoBackend` 通过反射按需绑定内置 `UnityEngine.Video.VideoPlayer`，可注入 `IAetherVideoBackend`（含 `AetherSimulatedVideoBackend`）；不捆绑 HLS / DASH / DRM 或任何播放库，宿主需启用内置 `com.unity.modules.video`（未启用时组件仍可编译与构造，`Prepare` / `Play` 返回 `false` 并明确报错）。含直播 UI 模式：`LiveMode`（`Auto` / `True` / `False`）、URL 流媒体协议与扩展名启发式检测、玻璃 LIVE 徽标、直播标签与无回看状态，直播时禁用进度条与倍速（`HasDvrWindow` 恒为 `false`）。
- **动态动效辅助 `AetherMotion`（`Runtime/Components/Motion/`）**：纯 opt-in 的动态进出场辅助，对应 Web `.ae-enter-*` / `.ae-exit-*` 与 `Aether.motion.enter/exit/remove`；支持 `Fade` / `Rise` / `Scale` / `Collapse` 变体、`Enter` / `Exit` / `Remove`、可取消 / 等待的 `AetherMotionHandle`、延迟 / 错峰、减少动效；仅动画传入元素自身，不遍历或改写子元素，不自动改动任何既有组件或浮层动画。
- **设计语义**：`ContainerMode` 默认 `Off`（局部覆盖优先、不向普通子元素继承、容器范围见 `platforms/unity/README.md`；浮层与控件保持自身表面）；左下角 L 形焦点高光（非填充控件 `primary`、非法输入 `danger`，填充控件按填充明暗自适应；高对比改为 3px `text` 实色轮廓）；`AccessibleName` / `AccessibleDescription` / `AccessibleRole` 基础无障碍字段与键盘交互。
- **UPM 发布封装**：`platforms/unity/package.json` 增加 `files` 白名单（`Runtime`、`README.md`、`CHANGELOG.md`、`LICENSE.md`、`NOTICE.md`），新增本更新日志、`LICENSE.md`（Apache License 2.0 全文）与 `NOTICE.md`，并新增 [Unity 0.1.0 发布说明](../../docs/release-unity-v0.1.0.md)。

### 变更

- 当前 Unity 版本引用统一为 `0.1.0` / `unity/v0.1.0` / `com.askaeth.aether-ui@0.1.0`；源文件保留 SPDX 版权头（`Aether UI · Unity 0.1.0` / `Copyright 2026 AskaEth` / `Apache-2.0`）。
- `platforms/unity/package.json` 的 `description` 更新为完整组件集（含 `AetherVideoPlayer` 视频播放器 / 直播 UI 与 `AetherMotion` 动态动效辅助），`version` 保持 `0.1.0`、`unity` 保持 `2022.3`、`license` 保持 `Apache-2.0`、`dependencies` 保持空对象，`aether.language` 保持 `language/v0.1.0`。

### 说明

- **验证**：`tools/verify-unity.sh` 将包、测试与 `foundations/tokens.json` 同步到 `ml` 临时目录，以 Tuanjie 2022.3（`2022.3.62t20_cb1d03ff0a43`）批处理编译并运行组合测试 `Aether.UI.Tests.AetherAllTestRunner.Run`，10 个套件全部通过：Core 4422 + Components 958 + Overlays 714 + Layout 184 + Loading 187 + Data 569 + Content 580 + Path 352 + Media 830 + Motion 269 = **9065 checks**。
- **令牌对齐**：`python3 tools/token-check/check.py` 校验 Web 474 + JVM 323 + Go 471 + Python 546 = 1814 项全部通过；Unity 目录暂无校验器，动态跳过并报告（Unity 自身由 `AetherAllTestRunner` 的 10 个套件校验 token 与组件行为）。
- **安装**：Unity Package Manager 使用 Git URL `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.0`，或使用 GitHub Release 提供的 UPM tarball `com.askaeth.aether-ui-0.1.0.tgz`（Add package from tarball）。
- **已知限制**：UI Toolkit 无真实 backdrop blur / 背景采样（半透明表面只绘制解析填充并显式标记回退）；无 CSS 阴影 / 内阴影与实线边框；无 UXML / USS 资源与 SVG 渲染器；无内置等宽 / CJK 字体与代码语法高亮；输入控件包装内置 `TextField`；`AetherSelect` 下拉、`AetherDialog`、`AetherMenu` 与 `AetherToast` 为同树元素 / 绝对定位子元素；表格单元格单行且无排序 / 分页 / 列宽拖拽 / 行内编辑；代码卡片复制走宿主回调；图表无指针 tooltip / 缩放平移；无障碍读屏节点与系统偏好由宿主接入；`AetherVideoPlayer` 的 Unity 反射后端依赖宿主启用内置 `com.unity.modules.video`（不捆绑播放库），直播判定为 URL 启发式或后端标志，无 DVR 窗口 / 直播边缘 / 字幕 / 多音轨 / 多来源回退，全屏依赖 `Screen.fullScreen` 或宿主回调；Spatial 2D 与其余通用媒体组件（媒体列表等）尚未实现；长度使用 UI Toolkit 逻辑像素，未实现系统字体缩放、安全区适配或通用响应式断点自动重排。完整清单见 `platforms/unity/README.md`。
- **发行包携带**：UPM 包包含 `package.json`、`Runtime/`（`AetherUI.Core` 与 `AetherUI.Components` 两个程序集及全部 C# 源码与 asmdef）、`README.md`、`CHANGELOG.md`、`LICENSE.md` 与 `NOTICE.md`；不含 `Tests/` 与 `tools/`。
