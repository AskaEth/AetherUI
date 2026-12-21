# Aether UI · Unity 0.1.0（Core + UI Toolkit 组件）

Aether UI 的 Unity 包：UPM 包 `com.askaeth.aether-ui`（版本 `0.1.0`，Unity `2022.3`，对应设计语言 `language/v0.1.0`），零外部依赖，命名空间 `Aether.UI`。包含两个运行时程序集：

- `AetherUI.Core`（`Runtime/Core/`）：token、五套配对色卡、主题与局部覆盖、表面解析、圆角与动效。
- `AetherUI.Components`（`Runtime/Components/`）：UI Toolkit 视觉基础与首批组件，仅依赖 `AetherUI.Core` 与 Unity 内置 `UnityEngine.UIElements`，不依赖 UXML/USS 资源或额外包。

所有源文件保留 SPDX 版权头（`Aether UI · Unity 0.1.0` / `Copyright 2026 AskaEth` / `SPDX-License-Identifier: Apache-2.0`）。共享语义来自 `foundations/tokens.json` 与 `docs/cross-platform-design-foundation.md`；本包独立实现，不导入 Web / JVM / Go / Python 运行时，核心层既有 API 语义保持不变。

## 目录结构

```text
platforms/unity/
├── package.json                              UPM 清单（com.askaeth.aether-ui 0.1.0 / language/v0.1.0 / 空 dependencies）
├── README.md                                 本说明
├── Runtime/Core/
│   ├── AetherUI.Core.asmdef                  程序集 AetherUI.Core，命名空间 Aether.UI
│   ├── AetherTokens.cs                       token 常量与查表
│   ├── AetherColor.cs                        颜色转换、混色、对比度、26 个语义色角色
│   ├── AetherPaletteData.cs                  5×2×26 = 260 色值表
│   ├── AetherPalette.cs                      五套色卡与绑定实例
│   ├── AetherTheme.cs                        AetherTheme / AetherOverrides
│   ├── AetherSurfaceResolver.cs              表面 × 透明档 × 无障碍回退、ContainerMode
│   ├── AetherRadiusMode.cs                   圆角三档 × panel/control/micro
│   └── AetherEasing.cs                       三次贝塞尔、时长、按压缩放
├── Runtime/Components/
│   ├── AetherUI.Components.asmdef            程序集 AetherUI.Components，引用 AetherUI.Core
│   ├── AetherStyle.cs                        表面应用与模糊回退标记、圆角/排版/过渡/颜色工具
│   ├── AetherElement.cs                      组件基类（主题/覆盖/表面/容器/禁用/无障碍）
│   ├── AetherFocusHighlight.cs               焦点色解析、L 形高光/高对比轮廓构建与焦点环图层
│   ├── AetherMeshBuilder.cs                  网格构建：L 形高光、轮廓、圆角渐变洗色、折线
│   ├── AetherSurfaceWashElement.cs           115° 洗色 + 左上高光网格图层
│   ├── AetherAnimation.cs                    UI Toolkit 调度器过渡辅助
│   ├── AetherCard.cs                         卡片/面板（ContainerMode）
│   ├── AetherButton.cs                       按钮六变体
│   ├── AetherBadge.cs                        徽标四档
│   ├── AetherAlert.cs                        提示条四档
│   ├── AetherSwitch.cs                       开关
│   ├── AetherCheckbox.cs                     复选框（含半选）
│   ├── AetherRadio.cs                        单选按钮与 AetherRadioGroup
│   ├── AetherSlider.cs                       滑块
│   ├── AetherProgress.cs                     进度条
│   ├── AetherTextField.cs                    单行输入框（含 AetherTextInputBase）
│   ├── AetherTextArea.cs                     多行文本域
│   ├── AetherSelect.cs                       下拉选择器（树内浮层菜单）
│   ├── AetherTabs.cs                         标签页与 AetherTabItem（ContainerMode 标签栏）
│   ├── AetherList.cs                         列表（ContainerMode）
│   └── AetherListItem.cs                     列表项
├── Tests/Editor/
│   ├── AetherUI.Tests.Editor.asmdef          仅 Editor，引用 AetherUI.Core 与 AetherUI.Components
│   ├── MiniJson.cs                           测试用最小 JSON 读取器
│   ├── AetherCoreTestRunner.cs               Core 测试入口（tokens/theme/surface/…）
│   ├── AetherComponentsTestRunner.cs         UI Toolkit 组件与焦点高光测试入口
│   └── AetherAllTestRunner.cs                组合入口：先 Core 后 Components
└── tools/
    ├── verify-unity.sh                       本地 bash：同步、远端批处理、回收日志、清理临时目录
    ├── run-verify.ps1                        远端 PowerShell：Tuanjie -batchmode -nographics
    └── README.md                             核心/组件与验证链路说明
```

## 视觉基础与约定

### AetherStyle / AetherElement

- `AetherStyle`：`ApplySurface(AetherSurfaceResolution)` 返回 `AetherSurfaceApplication`，携带 `Resolution`、`SurfaceColor`、`FillColor`、`FillOpacity`、`RequestedBlurRadius`、`AppliedBlurRadius = 0`、`BackdropBlurSupported = false`、`BackdropBlurFallback`、`TranslucentFillUsed`、`OpaqueFallback`、`FallbackReason`。另提供圆角/无边框写入、排版、过渡（`transitionDuration` / `transitionProperty`）与颜色混合辅助。
- **UI Toolkit 无背景模糊回退**：`AetherStyle.BackdropBlurSupported = false`。解析仍通过 `AetherSurfaceResolver` 计算表面；当主题声明 `WithBackdropBlurAvailable(true)` 且表面处于半透明档时，组件使用解析得到的半透明 `FillColor`（模糊半径实际为 0），并显式标记 `BackdropBlurFallbackActive = true`、`FallbackReason = "ui-toolkit-no-backdrop-blur"`；当宿主未声明背景模糊、减少透明度或高对比时，由解析器回退为不透明填充，标记为 `host-backdrop-unavailable` / `reduced-transparency` / `high-contrast`。组件从不假装已绘制背景模糊。
- `AetherElement`（继承 `VisualElement`）：持有不可变 `AetherTheme` 与 `AetherOverrides`，提供 `SetTheme`、`SetOverrides`、`SetSurfaceModeOverride`、`SetTransparencyOverride`、`SetRadiusModeOverride`、`SetContainerModeOverride`、`SetColorOverride`、`ClearLocalOverrides`；`ResolvedSurface`、`SurfaceApplication`、`ResolveRadius`、`ControlHeight`、`CardPadding`、`TransitionDurationMs`、`PressScale` 读取 token；`SetEnabled(bool)` 应用 0.55 禁用透明度并清理交互状态；`AccessibleName` / `AccessibleDescription` 提供基础无障碍名称与说明。
- 覆盖优先级：显式参数（如 `SetSurfaceModeOverride`）> `AetherOverrides` > 主题全局值；颜色局部覆盖 > 主题 `WithColorOverride` > 色卡。清除/传 `null` 恢复跟随。
- **容器表面开关**：`ContainerMode` 默认 `Off`。当前容器范围为 `AetherCard`、`AetherTabs` 标签栏、`AetherList`；OFF 时不绘制背景、洗色与外壳，保留布局、内边距、圆角、色卡与内部状态；ON 时绘制解析后的填充与洗色。开关不向普通子元素继承，也不改变表面/透明/圆角解析。按钮、徽标、提示条、开关、复选、单选、滑块、进度、输入框、文本域、选择器以及下拉菜单保持自身表面，不受容器开关影响。
- **无实线边框与无内阴影**：组件不写入边框宽度或内阴影；层级通过填充、半透明、圆角与 `AetherSurfaceWashElement` 的 115° 雾蓝/浅粉洗色和左上高光表达。UI Toolkit 不提供 CSS `box-shadow`（见「已知限制」）。

### Aether 焦点 L 形高光

焦点高光由 `AetherFocusRingElement` 通过 `generateVisualContent` 生成网格绘制（`AetherMeshBuilder.BuildFocusHighlight`）：

- 形状：2px 描边沿左侧边下半 50% 与底边左半 50%，沿组件圆角衔接，向两个边中点渐隐；不绘制整圈焦点环、虚线或四边阴影。
- 颜色：非填充控件使用 `primary`；非法输入使用 `danger`；填充的主/危险按钮与选中/开启的开关、复选框、单选按填充相对亮度自适应——深色填充使用 `onPrimary`/`onDanger` 浅色高光（约 95%），浅色填充使用深色半透明高光（约 55%）。
- 位置：`AetherButton` 等高亮外置（`AetherFocusPlacement.Outside`，绝对定位向外扩展 2px）；输入框/文本域/选择器与复选/单选/开关/标签页焦点高光内置（`Inside`，向内收缩 2px）；滑块焦点高光落在滑块拇指上。
- 高对比：`AetherTheme.HighContrast` 时改为 3px 实色圆角轮廓（`text` 色）；减少动效：`AetherTheme.ReducedMotion` 时保持静态高光且过渡时长归零。
- 焦点环图层 `pickingMode = Ignore`、绝对定位，不改变布局、不拦截点击，不影响其他子元素。支持 `SetShowFocusRing(bool)` 供宿主/测试显式控制，键盘 `FocusInEvent` 也会显示，鼠标按下聚焦不显示。

### 无障碍基础

- 交互控件设置 `focusable = true`、`tabIndex = 0`，非交互容器/文本设置 `focusable = false`。
- 公开 `AccessibleName` 与 `AccessibleDescription` 字符串，随文本/状态（On/Off、Checked/Unchecked/Indeterminate、Selected、Invalid input、百分值等）更新；标签文本保存在 `Label` / `TextElement` 中。
- 键盘行为：按钮 Space/Enter 激活；开关/复选框/单选 Space 切换/选择；滑块方向键/Home/End；标签页方向键/Home/End；列表项 Space/Enter 激活；选择器 Space/Enter/方向键/Escape 开合与选择；输入框 Enter 触发 `Submitted`。

## 首批组件清单

| 组件 | 变体/状态 | 表面与圆角 | 容器开关 | 焦点与无障碍 |
| --- | --- | --- | --- | --- |
| `AetherCard` | 可选标题、染色 `Mist/Iris/Peach/Mint` | panel 圆角（24/10/0），密度内边距 16/24/32，容器 OFF 时透明 | ✅ 默认 OFF，局部覆盖 | 非交互容器不绘制焦点；标题 `SectionTitle` |
| `AetherButton` | `Primary/Secondary/Danger/Ghost/Soft/Icon`；hover/pressed/focus/disabled，按压缩放 0.98/松开回弹 | control 圆角，control 高度 36/40/44；主/危险 action 填充，ghost/icon 悬停雾蓝叠层，soft 主色柔染 | 忽略（自身表面） | 外置 L 高光；主/危险填充自适应，其余 primary；`Clicked`、可访问名称/说明 |
| `AetherBadge` | `Neutral/Success/Warning/Danger` | micro 圆角（8/3/0），高 24，状态柔色填充、caption 粗体 | 忽略 | 非交互；可访问名称 |
| `AetherAlert` | `Info/Success/Warning/Danger`；可选标题、多行正文、前置状态点 | control 圆角，最小高 48，内边距 12/16，状态柔色填充 | 忽略 | 非交互；名称由标题+正文组成 |
| `AetherSwitch` | 开启/关闭、hover、focus、disabled，`KnobProgress` 0..1 | 44×24 轨道、18×18 滑块，micro 圆角；开启轨道 primary 填充 | 忽略 | 内置 L 高光（开启填充自适应）；Space 切换；On/Off 描述 |
| `AetherCheckbox` | 未选/已选/半选，`CheckProgress`，可选标签 | 20×20 方块，micro 圆角，勾选主色填充 | 忽略 | 内置 L 高光（选中填充自适应）；Space 切换；Checked/Unchecked/Indeterminate |
| `AetherRadio` / `AetherRadioGroup` | 选中/未选，互斥组 | 20×20 圆形（none 档为方形），选中主色填充与 8px 圆点 | 忽略 | 内置 L 高光（选中自适应）；Space/点击选择；Selected/Not selected |
| `AetherSlider` | `Min/Max/Step/Value/DisplayedValue`，拖动、方向键/Home/End、按压缩放 1.1 | 6px 轨道、14×18 primary 拇指，micro 圆角；表面透明 | 忽略 | 拇指内置 L 高光（primary 填充自适应）；值描述 |
| `AetherProgress` | 0..1 值，`SetValue(..., animate)`，slow 过渡，`ValueChanged` | 8px 轨道，micro 圆角，轨道 `trackInk` + primary 进度填充 | 忽略 | 非交互；描述为百分比 |
| `AetherTextField` | 占位/值/非法/只读/禁用，事件 `ValueChanged`/`Submitted` | 单行胶囊：default 高度/2（40 → 20），subtle 6，none 0；非法使用 `dangerSoft` 填充 | 忽略 | 内部 L 高光（非法 danger）；包装内置 `TextField`，保留原生输入/选区/IME；焦点在内部字段 |
| `AetherTextArea` | 多行，`Rows`（默认 3），其余同输入框 | 圆角矩形 control 桶（12/6/0），高度按行数计算 | 忽略 | 内部 L 高光；多行原生 `TextField` |
| `AetherSelect` | 选项增删/禁用、占位、选中值、开合、`SelectionChanged`/`OpenedChanged` | 闭合胶囊字段同单行输入框；下拉菜单为自身表面（control 圆角） | 忽略（菜单自身表面） | 内部 L 高光；键盘/指针选择；`MenuElement` 暴露同树浮层 |
| `AetherTabs` / `AetherTabItem` | 标签增删、选中、`SelectionChanged`，可选内容宿主，方向键/Home/End | 标签栏 control 圆角（12/6/0），容器 OFF 时透明；选中页签始终有自身表面与主色下划线 | ✅ 仅标签栏默认 OFF，局部覆盖 | 页签 `focusable/tabIndex`，内置 L 高光；Selected 描述 |
| `AetherList` / `AetherListItem` | 项增删、单项选中、`SelectionChanged`、禁用项、主/副文本 | 列表 panel 圆角（24/10/0），内边距 8；列表项 control 圆角，选中主色 14% 叠层 | ✅ 仅列表外壳默认 OFF，局部覆盖 | 列表项 `focusable/tabIndex`，内置 L 高光；选中/禁用状态说明 |

## 用法示例

```csharp
using Aether.UI;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class SettingsPanel : VisualElement
{
    public SettingsPanel()
    {
        var theme = AetherTheme.Light()
            .WithPalette(AetherPaletteName.Ice)
            .WithDensity(AetherDensity.Comfortable)
            .WithBackdropBlurAvailable(false); // 宿主无背景采样时保持实色回退

        style.flexDirection = FlexDirection.Column;
        style.paddingTop = 24;
        style.paddingBottom = 24;
        style.paddingLeft = 24;
        style.paddingRight = 24;

        var card = new AetherCard("今日专注", theme);
        card.SetContainerModeOverride(AetherContainerMode.On);

        card.Add(new AetherBadge("已完成", AetherBadgeTone.Success, theme));

        var start = new AetherButton("开始专注", AetherButtonVariant.Primary, theme);
        start.Clicked += button => Debug.Log("Start clicked");
        card.Add(start);

        var goal = new AetherTextField("请输入 5 到 90 的整数", theme);
        goal.ValueChanged += value =>
        {
            int minutes;
            goal.Invalid = !int.TryParse(value, out minutes) || minutes < 5 || minutes > 90;
        };
        card.Add(goal);

        var notifications = new AetherSwitch(theme);
        notifications.CheckedChanged += on => Debug.Log("Notifications: " + on);
        card.Add(notifications);

        var tabs = new AetherTabs(theme);
        tabs.AddTab("今日", new Label("今日内容"));
        tabs.AddTab("本周");
        card.Add(tabs);

        var list = new AetherList(theme);
        list.AddItem("第一项", "补充说明");
        list.AddItem("禁用项", null, true);
        list.SelectionChanged += (index, item) => Debug.Log("Selected " + index + ": " + item.Text);
        card.Add(list);

        Add(card);

        // 局部覆盖与恢复跟随：
        // start.SetSurfaceModeOverride(AetherSurfaceMode.Mica);
        // start.SetColorOverride(AetherColorRole.Primary, "#20577f");
        // start.ClearLocalOverrides();
        // card.SetTheme(theme.WithMode(AetherThemeMode.Dark));
    }
}
```

挂到 `UIDocument` 的方式：`uiDocument.rootVisualElement.Add(new SettingsPanel());`。所有组件均可在 C# 中直接构造与组合，不要求 UXML/USS 资产。

使用 UI Toolkit 组件的 Unity 工程需启用内置 UIElements 模块（`com.unity.modules.uielements`，Unity 2022.3 工程通常默认启用）；本包 `package.json` 仍保持 `dependencies: {}`，验证脚本的临时工程在 `Packages/manifest.json` 中显式启用该内置模块。

## 主题、色卡与局部覆盖

- `AetherTheme` 各轴独立：`Mode`（light/dark）、`PaletteName`（default/ice/blush/twilight/midnight）、`Density`（compact/comfortable/spacious）、`RadiusMode`（default/subtle/none）、`SurfaceMode`（solid/mica/frosted/ultra）、`TransparencyLevel`（mica/frosted/ultra/reduced）、`ContainerMode`（off/on，默认 off）、`ReducedTransparency`、`HighContrast`、`ReducedMotion`、`BackdropBlurAvailable`。
- 组件通过 `SetTheme` 刷新自身与内部子组件（列表项/标签/输入包装）；可直接在构造时传入 `theme`。
- 局部覆盖：`element.SetSurfaceModeOverride(...)`、`SetTransparencyOverride(...)`、`SetRadiusModeOverride(...)`、`SetContainerModeOverride(...)`、`SetColorOverride(role, hex/Color)`、`SetOverrides(AetherOverrides)`；传 `null` 或 `ClearLocalOverrides()` 恢复跟随主题/覆盖。
- 表面解析：`element.ResolvedSurface`（核心 `AetherSurfaceResolution`）与 `element.SurfaceApplication`（含回退标记）；容器开关只影响 `AetherCard`、`AetherTabs` 标签栏、`AetherList`，不改变表面模式、透明档、圆角或色卡。

## 验证链路

`tools/verify-unity.sh` 将包、测试与 `foundations/tokens.json` 暂存到本地临时目录并同步到 `ml` 的 `D:\tmp\aether-unity-<id>`（不写入 `C:\Users` 家目录），用 Tuanjie 2022.3 批处理编译并执行 Editor 测试，结束后始终清理远端临时目录。

默认入口为组合测试 `Aether.UI.Tests.AetherAllTestRunner.Run`，顺序运行：

1. `Aether.UI.Tests.AetherCoreTestRunner.Run`（Core：`PASSED (4422 checks)`）
2. `Aether.UI.Tests.AetherComponentsTestRunner.Run`（UI Toolkit 基础、14 个组件、焦点网格、降级与覆盖）

也可用 `AETHER_UNITY_METHOD` 单独指定入口，例如只跑 Core 或只跑 Components：

```bash
# 默认：Core + Components
platforms/unity/tools/verify-unity.sh

# 只跑组件
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherComponentsTestRunner.Run platforms/unity/tools/verify-unity.sh

# 只跑 Core
AETHER_UNITY_METHOD=Aether.UI.Tests.AetherCoreTestRunner.Run platforms/unity/tools/verify-unity.sh

# 保留本地日志排查
AETHER_UNITY_KEEP_LOG=.tmp/unity-verify.log platforms/unity/tools/verify-unity.sh
```

本次实测：`ml` 主机 Tuanjie `2022.3.62t20_cb1d03ff0a43`（`D:\TuanjieEditor\Tuanjie.exe`）批处理编译并运行组合测试，日志输出 Core `PASSED (4422 checks)` 与 Components `PASSED (958 checks)`（共 5380 checks）；运行结束后远端 `D:\tmp\aether-unity-<id>` 已清理。

测试覆盖要点（`AetherComponentsTestRunner`）：

- tokens/theme 传入、表面解析与 UI Toolkit 模糊回退标记（默认宿主的 opaque fallback、宿主声明模糊时的半透明填充回退、solid、减少透明度、高对比）。
- 组件创建与默认态、变体/色调、颜色/圆角/密度/排版/禁用透明度、`ContainerMode` 默认 OFF 与局部覆盖/覆盖优先级、主题传播。
- 按钮 hover/pressed/focus/disabled/按压 0.98、开关/复选/单选组/滑块/进度/输入/文本域/选择器/标签页/列表的交互状态、事件与无障碍名称/描述。
- 焦点 L 形网格几何（仅左下半与底左半、2px 描边、端点渐隐至 0、峰值约 0.95）、填充亮度自适应（0.95/0.55）、非法输入 danger、高对比 3px 轮廓、焦点环外置/内置与 `pickingMode Ignore`。
- reduced-motion（时长为 0、按压 1.0）、高对比（无洗色/实色/轮廓）、减少透明度（局部覆盖不能绕过）、表面洗色网格与圆角边界。

## 已知限制（UI Toolkit）

- **无背景模糊**：UI Toolkit 2022.3 不支持 `backdrop-filter`/背景采样；半透明表面只绘制解析后的半透明填充（模糊半径 0），并显式标记 `BackdropBlurFallbackActive` 与 `FallbackReason`；宿主关闭背景模糊、减少透明度或高对比时回退为实色。
- **无 CSS 阴影/滤镜**：不绘制 CSS `box-shadow` 柔影层与内阴影（从不绘制内阴影与实线边框）；层级以填充、半透明和 `AetherSurfaceWashElement` 的渐变洗色/左上高光近似。
- **无 UXML/USS 依赖**：全部样式以内联 `style` 在 C# 中设置；未提供预制 UXML/USS 或 `Runtime/Resources` 资源。
- **输入控件**：`AetherTextField` / `AetherTextArea` 包装 Unity 内置 `TextField` 以保留原生输入、光标、选区和输入法；占位符为叠加 `Label`（`pickingMode Ignore`），内部字段样式透明化；极旧版本 Unity 的内部输入子元素 USS 类若变化，内层透明样式可能需宿主补充。
- **选择器浮层**：`AetherSelect` 的下拉菜单是同一 `VisualElement` 树中的绝对定位子元素（UI Toolkit 运行时无原生弹层窗口）；宿主需保证父级 `overflow` 可见与合适层级；菜单不内置滚动/虚拟化，长列表需宿主自行包装滚动。
- **标签页**：仅提供标签栏与可选内容宿主，不内嵌固定页脚/懒加载/滚动容器；选择状态即时切换（无选中进度动画），选中下划线为静态 18×3 主色短条。
- **焦点与高对比**：焦点 L 高光由网格绘制，覆盖层不参与命中与布局；高对比切换为 3px `text` 色实线轮廓（仍不绘制整圈普通状态焦点环）。滑块焦点高光绘制在拇指内。
- **无障碍**：Unity 2022.3 UI Toolkit 未提供完整的运行时读屏节点 API，本包提供 `focusable`/`tabIndex`/文本与 `AccessibleName`/`AccessibleDescription` 字段，宿主需按平台接入读屏/可访问性节点；高对比、减少动效、减少透明度由宿主读取系统偏好后通过 `AetherTheme.With...` 传入（批处理测试中显式设置）。
- **动效**：过渡使用 `IStyle.transitionDuration/transitionProperty` 与 UI Toolkit 调度器；减少动效时过渡时长为 0、按压缩放为 1；元素未挂接到 Panel 时动画直接到达终态（测试确定性）。`AetherTabs` 无选中进度/下划线缩放动画，`AetherAlert` 无动画；未实现动态进出场（enter/exit）工具类。
- **首批组件范围**：当前实现 `AetherCard`、`AetherButton`、`AetherBadge`、`AetherAlert`、`AetherSwitch`、`AetherCheckbox`、`AetherRadio`/`AetherRadioGroup`、`AetherSlider`、`AetherProgress`、`AetherTextField`、`AetherTextArea`、`AetherSelect`、`AetherTabs`、`AetherList`/`AetherListItem`；Dialog、Toast、Menu、Table、CodeCard、Chart、Skeleton、Spinner、布局外壳（Topbar/Bottombar/Sidebar）、Drawer、内容表面组件与 Spatial 2D 尚未实现。嵌套表面自动分层混色与 CSS `letter-spacing`/`clamp()` 未实现；色卡、密度、圆角、表面与透明档已通过核心层支持。
- **界面尺寸单位**：长度使用 UI Toolkit 逻辑像素；未实现系统字体缩放、安全区适配或响应式断点自动重排；`AetherSelect`/`AetherTabs`/`AetherList` 的溢出滚动由宿主容器承担。
