# Aether UI · JVM / Java Swing 基础包

Aether UI 的第二个语言/平台包：Java 17 + Swing，**零外部依赖**，包名 `aether.ui`。
对应设计语言 **Aether Mist v0.1.0**（`language/v0.1.0`），本包版本 `0.1.0`。

- 共享语义来自 `foundations/tokens.json` 与 `docs/design-language.md`；本包独立实现，不导入 Web 运行时。
- 所有数值在 Java 常量中标注 token 来源路径；`src/verify` 会解析 `foundations/tokens.json` 逐项校验对齐。
- 无内阴影、无实线边框；柔彩磨砂通过面内雾蓝/浅粉洗色、左上受光和单向柔影表达。

## 文件结构

```text
platforms/jvm/
├── README.md
├── .gitignore
└── src/
    ├── main/java/aether/ui/
    │   ├── Aether.java                     入口：版本、applyTheme
    │   ├── token/
    │   │   ├── Tokens.java                 共享设计值常量（带 token 路径注释）
    │   │   ├── AetherTheme.java            不可变主题配置 + 独立外观控制轴
    │   │   ├── ThemeMode.java              light / dark
    │   │   ├── PaletteName.java            五套色卡（default/ice/blush/twilight/midnight）
    │   │   ├── Palette.java                语义色解析结果
    │   │   ├── PaletteValues.java          由 tokens.json palettes 生成的色值表
    │   │   ├── ColorRole.java              26 个语义色角色
    │   │   ├── SurfaceMode.java            solid / mica / frosted / ultra
    │   │   ├── TransparencyLevel.java      mica / frosted / ultra / reduced
    │   │   ├── RadiusMode.java             default / subtle / none
    │   │   ├── RadiusShape.java            panel / control / micro 圆角桶
    │   │   ├── Density.java                compact / comfortable / spacious
    │   │   ├── Typography.java             展示/页标题/区块标题/正文/控件/注释
    │   │   ├── Motion.java                 时长、缓动、按压缩放
    │   │   └── ShadowSpec.java             阴影层描述
    │   ├── render/
    │   │   ├── AetherColors.java           透明度、混色、对比度工具
    │   │   ├── Easing.java                 三次贝塞尔求值
    │   │   ├── SurfaceStyle.java           合成后的表面参数
    │   │   ├── SurfaceResolver.java        表面模式 × 透明档 × 无障碍回退
    │   │   └── AetherPainter.java          玻璃面、柔影、高光、焦点环、环境背景绘制
    │   ├── component/
    │   │   ├── AetherComponent.java        主题 + 局部 surface/transparency/radius 覆盖
    │   │   ├── GlassCard.java              玻璃卡片/面板（含染色、浮起、嵌套层）
    │   │   ├── AetherButton.java           主/次/危险按钮与状态
    │   │   ├── AetherBadge.java            中性/成功/警告/危险徽标
    │   │   ├── AetherSwitch.java           原生绘制开关与状态过渡
    │   │   ├── AetherLabel.java            排版角色文本辅助组件
    │   │   ├── AetherTextField.java        单行输入框（占位/非法/焦点/禁用，包装原生 JTextField）
    │   │   ├── AetherTextArea.java         多行文本域（占位/非法/焦点/禁用，透明 JTextArea + 自绘滚动条）
    │   │   ├── AetherSelect.java           下拉选择器（占位/键盘/鼠标/禁用选项，自绘下拉列表与浮层）
    │   │   ├── AetherCheckbox.java         复选框（勾选/半选/焦点/禁用与勾选过渡）
    │   │   ├── AetherRadio.java            单选按钮（圆形/圆角切换、选中点过渡）
    │   │   ├── AetherRadioGroup.java       单选互斥组
    │   │   ├── AetherSlider.java           滑块（轨道/已播放主色/拇指、键盘与拖动）
    │   │   ├── AetherProgress.java         进度条（主色填充与 slow 过渡）
    │   │   ├── AetherAlert.java            提示条（信息/成功/警告/危险 + 标题/多行）
    │   │   ├── AetherTabs.java             标签页（柔彩标签栏、强调色下划线、可选内容面板）
    │   │   ├── AetherDialog.java           模态对话框叠层（可配遮罩暗度/标题/正文/内容区/操作区）
    │   │   └── AetherToast.java            轻提示（信息/成功/警告/危险、自动消失与 3 条队列）
    │   └── demo/AetherDemo.java            可运行示例（窗口 + 无头导出）
    └── verify/java/aether/ui/verify/
        └── AetherUiVerification.java       最小验证：token 对齐 + 无头渲染断言
```

## 编译与运行

需要 JDK 17（`java` / `javac`），无需 Gradle/Maven。

```bash
cd platforms/jvm
mkdir -p build/classes build/verify-classes

# 编译全部源码（含示例）
javac -encoding UTF-8 -d build/classes $(find src/main/java -name '*.java')

# 桌面环境：打开示例窗口
java -cp build/classes aether.ui.demo.AetherDemo

# 无头环境：导出展示图（默认开启静态半透明近似）
java -Djava.awt.headless=true -cp build/classes aether.ui.demo.AetherDemo --export build/showcase.png

# 无头环境：实色回退模式（库默认的回退行为）
java -Djava.awt.headless=true -cp build/classes aether.ui.demo.AetherDemo --export build/showcase-fallback.png --fallback

# 编译并运行最小验证
javac -encoding UTF-8 -cp build/classes -d build/verify-classes $(find src/verify/java -name '*.java')
java -Djava.awt.headless=true -cp build/classes:build/verify-classes aether.ui.verify.AetherUiVerification

# 可选：同时输出验证样张
java -Djava.awt.headless=true -cp build/classes:build/verify-classes \
  aether.ui.verify.AetherUiVerification --out build/verify-out
```

Windows 下 classpath 分隔符用 `;`；示例参数：`--dark` 以深色启动，`--fallback` 关闭背景透出近似。

## tokens.json → Java 映射

| tokens.json / 共享语义 | Java 映射 | 说明 |
| --- | --- | --- |
| `defaults` | `Tokens.DEFAULT_*`、`AetherTheme.defaults()` | 默认 light / default / comfortable / frosted / mica / default |
| `themes.*.color`、`palettes.*` | `ThemeMode`、`PaletteName`、`Palette`、`ColorRole` | 5 色卡 × 2 主题 × 26 色角色，含 `actionTint` 与 4 个数据色；未知色卡回退 `default` |
| `surfaceModes.modes` | `SurfaceMode` | `solid/mica/frosted/ultra` 的浅/深填充不透明度（1/1、.84/.88、.40/.52、.18/.30）、模糊参考（0/10/20/28）、`controlOpacity`（action/status：1/1、.92、.86、.82） |
| `surfaceModes.nestedLayers` | `Tokens.NESTED_*`、`GlassCard.setNestingDepth` | 最多 3 层：Mist/Iris/Peach 混合 12%/18%/22%，每层按模式步长提升不透明度；显式局部 surface 覆盖时跳过自动分层 |
| `transparencyLevels` | `TransparencyLevel` | `mica/frosted/ultra` 的 soft/frosted/glass 填充、action/status/track 状态面、wash 洗色与遮罩不透明度 |
| `reducedTransparency` | `TransparencyLevel.REDUCED`、`AetherTheme.withReducedTransparency(true)` | 强制实色、模糊 0，保留面内染色与状态反馈，优先于局部覆盖 |
| `radius`、`radiusModes` | `Tokens.RADIUS_*`、`RadiusMode`、`RadiusShape` | panel/control/micro：default 24/12/8，subtle 10/6/3，none 0 |
| `density` | `Density` | compact 36/16，comfortable 40/24，spacious 44/32（控件高/卡片内边距） |
| `spacing` | `Tokens.SPACING` | 4/8/12/16/24/32/48 |
| `typography` | `Typography.Role`、`Typography.FONT_CANDIDATES` | display/pageTitle/sectionTitle/body/control/caption 的字号、行高、字重；Java 使用 `SansSerif` 逻辑字体，字重 ≥600 映射 BOLD，其余 PLAIN |
| `motion` | `Motion`、`Easing` | fast 140ms、slow 220ms、reduced 0、ease `[.2,.8,.2,1]`、按压 scale .98 / 80ms / releaseEase `[.22,1.4,.42,1]` |
| `themes.*.highlight`、`lighting` | `Tokens.highlightColor/Opacity`、`HIGHLIGHT_END`、`AetherPainter.paintHighlight` | 左上受光线性渐隐至 56%，浅色 18% 白 / 深色 4% `#e6eaff` |
| `ambient` | `Tokens.AMBIENT_*`、`Tokens.tintPair` | 雾蓝+浅粉洗色，`tintPairs` mist→peach、iris→iris、peach→peach、mint→mint |
| `themes.*.shadow`、`shadowFloat`、`shadowDirectional` | `ShadowSpec`、`Tokens.shadows/shadowsFloat/shadowDirectional` | 卡片双层次投影、按钮/控件单向柔影（`x/y` 右下偏移） |
| `controlGlass` | `Tokens.actionInk/dangerInk/trackInk`、`*_OPACITY` | 开关轨道/操作墨色与不透明度 |
| `paletteApi` | `PaletteName.fromKey` | 未知值回退 `default`，主题与色卡独立 |

色值表 `PaletteValues.java` 由 `foundations/tokens.json` 的 `palettes` 生成；验证程序会读取该 JSON 逐项核对全部 260 个色值、主题色、阴影、圆角、密度、排版、动效、表面/透明/嵌套参数。

## 组件与用法

```java
import aether.ui.Aether;
import aether.ui.component.*;
import aether.ui.token.*;

AetherTheme theme = AetherTheme.defaults()
        .withThemeMode(ThemeMode.LIGHT)
        .withPaletteName(PaletteName.DEFAULT)
        .withDensity(Density.COMFORTABLE)
        .withRadiusMode(RadiusMode.DEFAULT)
        .withSurfaceMode(SurfaceMode.FROSTED)
        .withTransparencyLevel(TransparencyLevel.MICA);

GlassCard card = new GlassCard(theme);
card.setTint(ColorRole.MIST);            // 局部染色；pair 自动跟随 tintPairs
card.setNestingDepth(1);                 // 0..3 嵌套层
card.setElevated(false);                 // true 使用 shadowFloat

AetherButton primary = new AetherButton(theme, "开始专注", AetherButton.Variant.PRIMARY);
AetherButton secondary = new AetherButton(theme, "修改目标", AetherButton.Variant.SECONDARY);
AetherButton danger = new AetherButton(theme, "删除记录", AetherButton.Variant.DANGER);
AetherBadge badge = new AetherBadge(theme, "已完成", AetherBadge.Tone.SUCCESS);
AetherSwitch sound = new AetherSwitch(theme, true);
AetherLabel label = new AetherLabel(theme, "只统计已完成的轮次。",
        Typography.Role.CAPTION, ColorRole.MUTED);

AetherTextField goal = new AetherTextField(theme, "输入专注目标");
goal.setInvalid(false);

AetherTextArea notes = new AetherTextArea(theme, "写下备注");
notes.setText("第一行\n第二行");
notes.setRows(4);                         // 超出后内部滚动
notes.setInvalid(false);

AetherSelect sound = new AetherSelect(theme, "选择提示音");
sound.addOption("风铃");
sound.addOption("海浪");
sound.addOption("静音", false);           // 禁用选项会被键盘浏览跳过
sound.addChangeListener(e -> { /* sound.selectedValue() */ });

AetherCheckbox remember = new AetherCheckbox(theme, "记住选择", true);
AetherRadioGroup restGroup = new AetherRadioGroup();
AetherRadio rest5 = new AetherRadio(theme, "5 分钟", true);
AetherRadio rest10 = new AetherRadio(theme, "10 分钟");
restGroup.add(rest5);
restGroup.add(rest10);

AetherSlider volume = new AetherSlider(theme, 0, 100, 70);
AetherProgress progress = new AetherProgress(theme, 0.4);
progress.setValue(0.8);                  // slow 220ms 过渡

AetherAlert alert = new AetherAlert(theme, "同步失败，请重试。", AetherAlert.Tone.DANGER);
alert.setTitle("同步提示");              // 可选标题；消息支持 \n 多行

AetherTabs tabs = new AetherTabs(theme);
tabs.addTab("概览");
tabs.addTab("记录", new AetherLabel(theme, "今日完成 3 轮。"));
tabs.addTab("设置");
tabs.setSelectedIndex(1);

AetherDialog dialog = new AetherDialog(theme, "专注时长", "只统计已完成的轮次。");
dialog.addAction(new AetherButton(theme, "取消", AetherButton.Variant.SECONDARY));
dialog.addAction(new AetherButton(theme, "保存", AetherButton.Variant.PRIMARY));
dialog.setBackdrop(AetherDialog.Backdrop.DEFAULT); // 或 setBackdropOpacity(0.35)，0 为不启用遮罩
dialog.open();                            // 宿主将其放在内容上方的叠层容器中

AetherToast toast = new AetherToast(theme, "偏好已保存", AetherToast.Tone.SUCCESS);
toast.setDuration(4000);
toast.showToast();
AetherToast.Queue toastQueue = new AetherToast.Queue(); // 默认最多同时显示 3 条
toastQueue.enqueue(toast);

// 局部覆盖：null 恢复跟随全局
primary.setSurfaceModeOverride(SurfaceMode.MICA);
primary.setTransparencyOverride(TransparencyLevel.FROSTED);
primary.setRadiusModeOverride(RadiusMode.SUBTLE);

// 切换主题/色卡后应用到组件树
Aether.applyTheme(card, theme.withThemeMode(ThemeMode.DARK).withPaletteName(PaletteName.ICE));
```

### 组件状态

- **GlassCard**：`solid/mica/frosted/ultra` 表面、mica/peach 染色、左上高光、外向柔影；圆角走 PANEL 桶（24/10/0）；无边框、无内阴影。
- **AetherButton**：主/次/危险；默认、悬停、按压（scale .98，松开按 releaseEase 回弹）、键盘焦点（2px 虚线强调色轮廓 + 短方向投影）、禁用（整层 55% 不透明度，不响应事件）；主/危险保留语义色。鼠标/键盘 Space、Enter 激活，支持 `ActionListener`。
- **AetherBadge**：中性/成功/警告/危险；状态色文字配 `successSoft/warningSoft/dangerSoft` 柔色底，微型圆角（8/3/0），无边框。
- **AetherSwitch**：原生绘制 44×24 轨道 + 18px 滑块，状态变化时轨道颜色与位置按 fast 140ms + `Motion.EASE` 平滑过渡，快速反向从当前位置继续；`setCheckedImmediate` / `setKnobProgress` 供确定性渲染；减少动效直接到终态；鼠标点击、Space 切换，支持 `ChangeListener`。
- **AetherLabel**：按排版角色与语义色绘制文本（辅助组件）。
- **AetherTextField**：单行输入框，内部包装透明 `JTextField` 以保留原生编辑与中文输入法；支持占位、`setInvalid`（`dangerSoft` 底 + 危险色焦点轮廓）、可编辑切换、禁用（55% 不透明度）；悬停/聚焦强调按 fast 140ms + `Motion.EASE` 过渡，焦点显示强调色虚线轮廓与短方向投影；暴露 `textField()` 供宿主绑定文档监听。
- **AetherTextArea**：多行文本域，内部包装透明 `JTextArea` 与透明滚动面板（垂直滚动条按需出现且自绘无箭头），保留原生编辑、换行与中文输入法；最小高度为控制高度 × 2.5（与 Web `.ae-textarea` 一致），`setRows` 可增加可见行数；支持占位、`setInvalid`（`dangerSoft` 底 + 危险色焦点轮廓）、`setEditable` 与禁用（55% 不透明度）；悬停/聚焦强调按 fast 140ms + `Motion.EASE` 过渡，焦点显示强调色虚线轮廓与短方向投影；默认圆角走 CONTROL 桶（圆角矩形而非胶囊），支持局部 surface/transparency/radius 覆盖，暴露 `textArea()`/`scrollPane()`。
- **AetherSelect**：选项选择器，闭合态自绘磨砂表面、占位或当前值文本与旋转箭头（打开过渡按 slow 220ms + `Motion.EASE`，减少动效直接到位）；下拉列表沿用同一组表面/透明/圆角解析，使用浮起柔影、最小宽 192px、最大高 320px、行高 36px 与 3px 主色选中条，超出可滚轮滚动；支持鼠标点击开关与选项、方向键/Home/End 循环浏览（跳过禁用项）、Enter/Space 提交、Escape 关闭、`ChangeListener` 与禁用态（55% 不透明度）；`dropdownComponent()` 可在 headless 或宿主叠层中直接渲染，在真实窗口中通过无边框 `JPopupMenu` 轻量弹层展开。
- **AetherDialog**：模态对话框叠层容器（宿主可放入 `JLayeredPane` 等覆盖层），绘制居中 PANEL 圆角（24/10/0）浮起卡片与可配置背景遮罩：`Backdrop.SUBTLE` / `DEFAULT` / `STRONG` / `NONE` 分别对应 24% / 当前透明档（云母 42%、磨砂 34%、超高 26%）/ 62% / 0%，也可用 `setBackdropOpacity(0..1)` 逐实例覆盖（0 为不启用遮罩）；包含标题、始终可见的关闭按钮、多行正文/自定义内容区（`setContent`）与右对齐操作区（`addAction`）；点击关闭按钮、Escape 或遮罩关闭（`setDismissOnEscape` / `setDismissOnBackdrop` 可分别关闭），打开/关闭按 slow 220ms 过渡遮罩透明度、8px 位移与 0.98→1 缩放，减少动效直接到达终态；无实线边框/内阴影，遵守四档表面与局部覆盖。
- **AetherToast**：轻提示，支持 `INFO/SUCCESS/WARNING/DANGER` 四档语义（柔色状态底 + 状态圆点 + 对应状态文字，配色沿用提示条）；CONTROL 圆角与浮起柔影；显示/退场按 slow 220ms 对透明度、8px 位移与 0.98 缩放过渡（减少动效直接终态）；默认 4 秒自动消失（`setDuration` / `setAutoDismiss`），提供 `showToast()` / `dismiss()` / `showImmediate()` 与 `transitionProgress()` / `setTransitionProgress()` 供 headless 验证；`AetherToast.Queue` 默认最多同时显示 3 条，溢出按 FIFO 排队，并在活动提示退场后自动补位。
- **AetherCheckbox**：20px 复选框 + 可选标签；未选中 `trackInk`、选中主色（半透明档使用 `controlGlass.actionInk`），`onPrimary` 勾线按 fast 过渡缩放；支持半选横线、焦点环、禁用与键盘 Space、点击切换；圆角走 MICRO 桶（default 8 / subtle 3 / none 0）。
- **AetherRadio / AetherRadioGroup**：20px 单选控件 + 可选标签，默认/Subtle 为圆形、`none` 为直角；`onPrimary` 内点 8px 按 fast 过渡缩放；`AetherRadioGroup` 保证互斥选中，支持点击、Space、焦点环与禁用。
- **AetherSlider**：透明容器 + 6px 轨道 + 14×18 拇指；已播放轨道与拇指使用主色与 `controlGlass` / 透明度档不透明度，轨道未播放段使用 `trackInk`；值变化按 fast 过渡，按压拇指缩放 1.1、松开按 `releaseEase` 回弹（减少动效直接终态）；支持点击/拖动、方向键、PageUp/PageDown、Home/End 与步进取整。
- **AetherProgress**：8px 进度条，轨道 `trackInk`、已播放主色；`setValue` 按 slow 220ms + `Motion.EASE` 过渡，减少动效直接到达；支持 0..1 裁剪与可访问百分比描述。
- **AetherAlert**：信息/成功/警告/危险四档提示条，使用 `surface` 或 `successSoft/warningSoft/dangerSoft` 柔色底与对应状态文字色，带前置状态圆点、控制圆角、单向柔影与可选标题/多行文本；无边框、无内阴影。
- **AetherTabs**：柔彩磨砂标签栏（`density.controlHeight` 高、CONTROL 圆角、内部 4px 间距），选中标签抬高柔影面并绘制主色短下划线，选中过渡按 slow 220ms + `Motion.EASE`（缩放 0.94→1、下划线 0.35→1）；支持左右方向键/Home/End（循环）、鼠标点击、焦点环、禁用；可选内容面板随选中项切换并与 `Aether.applyTheme` 递归联动。

## 表面合成、圆角与回退

- **独立轴**：主题、色卡、表面模式、透明度档、圆角、密度互不覆盖；局部 `setSurfaceModeOverride` / `setTransparencyOverride` / `setRadiusModeOverride` 优先于全局，传 `null` 恢复跟随。
- **表面与透明合成**：
  - 可半透明条件：`backdropBlurAvailable && !reducedTransparency && transparencyLevel != REDUCED && surfaceMode != SOLID`。
  - 面填充使用 `surfaceModes.modes[mode].opacity[theme]`；语义操作/状态面使用 `max(surfaceMode.controlOpacity, transparencyLevel.stateOpacity[action/status])`（“可读性最低填充”原则），并保持当前色卡语义色；开关轨道使用透明度档的 track/action 不透明度与 `controlGlass` 墨色。
  - 透明档同时决定洗色 `washOpacity` 与 soft/track 等面填充。
- **Swing 回退**：Swing 没有背景采样/模糊能力，`AetherTheme.defaults()` 中 `backdropBlurAvailable=false`，表面按 `reducedTransparency` 规则回退为**实色填充、模糊 0**，仍保留面内雾蓝/浅粉洗色、左上高光、语义色和状态反馈。`withBackdropBlurAvailable(true)` 仅作为宿主提供可控环境背景时的静态透出近似（alpha 填充叠在宿主背景上，无真实模糊）。`reducedTransparency(true)`、`TransparencyLevel.REDUCED` 与 `SurfaceMode.SOLID` 始终强制实色回退，局部覆盖不能绕过。
- **无边框/无内阴影**：`border` 只作为低对比轨道色角色保留；所有组件不画实线描边或内阴影。

## 最小验证记录

环境：OpenJDK `17.0.21.1`（`java` / `javac` 17.0.21.1，headless）。

```bash
cd platforms/jvm
rm -rf build
mkdir -p build/classes build/verify-classes
javac -encoding UTF-8 -Xlint:all -d build/classes $(find src/main/java -name '*.java')
javac -encoding UTF-8 -Xlint:all -cp build/classes -d build/verify-classes $(find src/verify/java -name '*.java')
java -Djava.awt.headless=true -cp build/classes:build/verify-classes aether.ui.verify.AetherUiVerification
# 结果：Aether UI JVM verification PASSED (1471 checks)
```

验证内容：

1. **token 对齐**：解析 `foundations/tokens.json`，核对版本、默认值、两主题颜色/高光/阴影、五套色卡全部 260 个语义色、圆角/圆角模式、间距、密度、排版、三次贝塞尔动效、四档 surface、嵌套层、三档 transparency 与 reduced 回退、`controlGlass`、环境洗色与单向投影。
2. **无头渲染**（`BufferedImage`）：
   - 卡片：实色回退 alpha 255、半透明 `mica > frosted > ultra` alpha 顺序、reduced 回退不透明、单向柔影存在、默认圆角 vs `none` 圆角、局部/全局圆角优先级、嵌套层提升、tint 变化、深浅主题、无实线边框色。
   - 按钮：主/次/危险语义色与文字色、悬停/按压/焦点/禁用状态绘制差异与事件、按压缩放 0.98 与回弹、键盘激活、禁用不触发、语义控制面在四档表面下的 alpha 顺序。
   - 徽标：四档状态软底与语义文字色、深浅主题、圆角与无边框。
   - 开关：off/on/中间态轨道混合与滑块位置、焦点环、禁用 alpha、动画过渡完成、减少动效立即到达、鼠标切换。
   - 输入框：密度高度、占位色、焦点/非法状态轮廓（正常强调色、非法危险色）、`dangerSoft` 底、文本色与占位替换、动作事件转发、悬停强调过渡与回落、可编辑切换、禁用 alpha、圆角覆盖、local/global 表面与半透明 alpha。
   - 复选框/单选：未选中 `trackInk` 与选中主色/`onPrimary` 勾线或内点、半选横线、过渡完成与减少动效、鼠标与键盘切换、焦点环、禁用忽略点击/alpha、MICRO 圆角与单选 none 直角、单选组互斥与 `setSelectedImmediate`、半透明 box alpha。
   - 滑块/进度条：播放/未播放轨道颜色与无边框、值过渡与减少动效、步进取整与上下限裁剪、键盘方向键/Home/End、鼠标点击与拖动、拇指 1.1 缩放与回弹、焦点环、禁用、半透明 alpha、密度高度；进度条 slow 过渡、可访问百分比描述与禁用 alpha。
   - 提示条：四档底色/文字色/状态圆点、无边框、标题与多行增高、切换 tone 重绘、深色主题状态色、最小 48px 高度。
   - 标签页：密度高度与控制圆角、选中主色下划线、切换过渡/中间态/减少动效、方向键循环与 Home/End、鼠标点击、焦点环、禁用忽略键盘/alpha、内容面板可见性与布局切换、圆角 none、半透明表面、`Aether.applyTheme` 递归联动。
   - 文本域：控制高度 × 2.5 最小高度与密度高度、换行/透明编辑区与滚动单位、占位色、多行文本替换与着色、焦点/非法轮廓、`dangerSoft` 底、悬停强调过渡与回落、可编辑切换、禁用禁用编辑区与 alpha、圆角 none、局部半透明表面、无边框。
   - 选择器：选项增删与禁用元数据、占位与当前值、焦点环、悬停强调过渡、打开/关闭过渡与减少动效、方向键跳过禁用项与循环、Home/End、Enter/Space 提交、Escape 关闭、`ChangeListener` 去重、鼠标点击开关与选项/禁用项、禁用控件忽略键鼠、下拉列表最小宽/渲染与选中/禁用视觉、圆角 none、局部表面/透明覆盖、`Aether.applyTheme`。
   - 对话框：遮罩 `SUBTLE/DEFAULT/STRONG/NONE` 与透明档/局部覆盖/实例 0..1 覆盖及裁剪、居中 520px 卡片与 PANEL 圆角、默认/自定义内容区与操作区布局、始终可见关闭按钮点击、Escape/遮罩点击与禁用项、关闭后隐藏子组件、打开/关闭与中间帧过渡、减少动效、无遮罩时卡片仍投柔影、圆角 none、半透明表面。
   - 轻提示：最小宽/高与默认 4 秒时长、四档语义底色/文字/圆点与差异、无边框、显示/退场过渡与中间帧、减少动效立即到达、监听只触发一次、自动消失计时、`autoDismiss` 关闭、多行增高、圆角 none、半透明表面、队列上限 3/自定义上限/溢出排队/退场补位/重复入队忽略/`dismissOldest`/`clear`。
   - 主题/色卡：5×2 组合主按钮渲染、色卡不改变表面参数、全部语义文字/底色对比 ≥ 4.5:1、`Aether.applyTheme` 递归生效。
3. 另在 `--out` 下导出浅色、深色/ice 展示 PNG 供人工查看（`build/` 已忽略并清理，不提交）。

`AetherDemo` 也在 headless 下通过 `--export` 实际渲染并导出 PNG（含 `--fallback` 实色回退模式）。

## 已知差异与未实现范围

- **无真实背景模糊/采样**：Java Swing 无 backdrop blur API；半透明档仅在显式 `withBackdropBlurAvailable(true)` 时做静态 alpha 透出近似，柔影用多层圆角矩形近似高斯投影，不追求与 Web 逐像素一致。
- **字体**：`typography.font` 候选链映射到 JVM 逻辑字体 `SansSerif`，中文由宿主字体回退；Java 逻辑字体只有常规/粗体，字重 ≥600 取 BOLD、其余取 PLAIN。未实现系统字号缩放与动态字体。
- **无障碍/系统偏好**：`reducedTransparency`、`reducedMotion` 需由宿主设置；未接入操作系统高对比/强制颜色、减少动态/透明度的自动探测。组件已提供可访问名称、键盘焦点和触发支持，但未做完整读屏遍历验证。
- **组件范围**：已实现卡片/面板、按钮、徽标、开关、单行输入框、多行文本域、下拉选择器、复选框、单选（含互斥组）、滑块、进度条、提示条、标签页、模态对话框叠层、轻提示（含队列）与标签；独立菜单、表格、图表、代码卡片与 Spatial 2D 尚未实现，`spatial` token 暂未映射。输入框/文本域未实现输入校验规则与表单辅助描述绑定；选择器为单值列表，未实现多选、分组与输入搜索过滤。
- **对话框与 Toast 承载方式**：`AetherDialog` 是覆盖全区域的 Swing 叠层组件（宿主放入 `JLayeredPane` 等），不是原生 `JDialog/JWindow`，不会接管系统窗口层级或跨窗口模态；其模态行为限于组件边界内的指针拦截与 Escape 处理。`AetherSelect` 在真实窗口中使用 Swing 轻量 `JPopupMenu` 展开下拉列表，headless 下只维护状态、不创建弹窗，需要单独渲染 `dropdownComponent()` 或由宿主自行挂载。`AetherToast` 仅提供单条提示与 FIFO 队列状态管理，未内置屏幕角落的定位容器或全局静态入口，宿主需按右下 16px 间距（tokens.spacing[3]）自行摆放。
- **构建/打包**：仅提供 `javac` 直接编译与验证命令，未提供 Maven/Gradle 构建或 JAR 发布元数据；无外部依赖。
- **色值参考**：严格以 `foundations/tokens.json` 为准；若与 Web 分发 CSS 中个别历史值不同，本包保持 token 同步并由验证程序校验。
