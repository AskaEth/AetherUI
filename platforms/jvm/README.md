# Aether UI · JVM / Java Swing 基础包

Aether UI 的第二个语言/平台包：Java 17 + Swing，**零外部依赖**，包名 `aether.ui`。
对应设计语言 **Aether Mist v0.1.0**（`language/v0.1.0`），本包版本 `0.1.0`。

- 共享语义来自 `foundations/tokens.json` 与 `docs/design-language.md`；本包独立实现，不导入 Web 运行时。
- 所有数值在 Java 常量中标注 token 来源路径；`src/verify` 会解析 `foundations/tokens.json` 逐项校验对齐。
- 无内阴影、无实线边框；柔彩磨砂通过面内雾蓝/浅粉洗色、左上受光和单向柔影表达。
- 键盘焦点统一为左下角 L 形渐隐高光（左侧边与底边各半边长，沿组件圆角衔接，2px，无整圈环/四边描边/柔光阴影）：非填充控件保持 primary/danger 焦点色，主/危险填充按钮与选中/开启时 primary 填充的控件按填充亮度自适应高光（深色填充用浅色 `onPrimary`/`onDanger` 高光，浅色填充用深色约 55% 半透明高光）；高对比模式回退为清晰实线轮廓。
- 容器表面开关 `ContainerMode` 对齐 Web `data-ae-container`：**默认 OFF**，只有容器型组件（`GlassCard`、`AetherTabs` 标签栏、`AetherTopbar` / `AetherBottombar` / `AetherSidebar`、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherPathListEditor`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`）在 ON 时绘制容器背景/渐变/模糊/阴影（表格 OFF 时表头与行填充同为透明）；控件与菜单/对话框/Toast 浮层保持自身表面。配套 `AetherTopbar`、`AetherBottombar`、`AetherSidebar` 布局外壳。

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
    │   │   ├── ContainerMode.java          容器表面开关（off 默认 / on，对齐 data-ae-container）
    │   │   ├── Density.java                compact / comfortable / spacious
    │   │   ├── Typography.java             展示/页标题/区块标题/正文/控件/注释
    │   │   ├── Motion.java                 时长、缓动、按压缩放
    │   │   └── ShadowSpec.java             阴影层描述
    │   ├── render/
    │   │   ├── AetherColors.java           透明度、混色、对比度工具
    │   │   ├── Easing.java                 三次贝塞尔求值
    │   │   ├── SurfaceStyle.java           合成后的表面参数
    │   │   ├── SurfaceResolver.java        表面模式 × 透明档 × 无障碍回退
    │   │   └── AetherPainter.java          玻璃面、柔影、高光、焦点高光、环境背景绘制
    │   ├── component/
    │   │   ├── AetherComponent.java        主题 + 局部 surface/transparency/radius/container 覆盖
    │   │   ├── AetherContentSupport.java   内容组件文本换行与裁剪绘制辅助（包内）
    │   │   ├── GlassCard.java              玻璃卡片/面板（含染色、浮起、嵌套层；ContainerMode）
    │   │   ├── AetherLayoutShell.java      布局外壳共享基类（容器表面、内边距/间距、子项布局）
    │   │   ├── AetherTopbar.java           顶栏布局外壳（横向换行、12/16 内边距、12 间距）
    │   │   ├── AetherBottombar.java        底栏布局外壳（横向换行、12/16 内边距、12 间距）
    │   │   ├── AetherSidebar.java          纵向侧栏外壳（拉伸堆叠、16 内边距、12 间距、264 宽）
    │   │   ├── AetherButton.java           主/次/危险按钮与状态
    │   │   ├── AetherBadge.java            中性/成功/警告/危险徽标
    │   │   ├── AetherSwitch.java           原生绘制开关与状态过渡
    │   │   ├── AetherLabel.java            排版角色文本辅助组件
    │   │   ├── AetherTextField.java        单行输入框（占位/非法/焦点/禁用，包装原生 JTextField）
    │   │   ├── AetherTextArea.java         多行文本域（占位/非法/焦点/禁用，透明 JTextArea + 自绘滚动条）
    │   │   ├── AetherSelect.java           下拉选择器（占位/键盘/鼠标/禁用选项，自绘下拉列表与浮层）
    │   │   ├── AetherCheckbox.java         复选框（勾选/半选/焦点/禁用与勾选过渡）
    │   │   ├── AetherRadio.java            单选按钮（圆形/圆角切换、选中点过渡）
    │   │   ├── AetherRadioGroup.java       单选互斥组（支持横向/竖向布局）
    │   │   ├── Orientation.java            共享排列方向枚举（horizontal / vertical）
    │   │   ├── AetherFieldGroup.java       复选/单选/开关控件字段分组（横向换行/竖向堆叠）
    │   │   ├── AetherSlider.java           滑块（轨道/已播放主色/拇指、键盘与拖动）
    │   │   ├── AetherProgress.java         进度条（主色填充与 slow 过渡）
    │   │   ├── AetherAlert.java            提示条（信息/成功/警告/危险 + 标题/多行）
    │   │   ├── AetherTabs.java             标签页（ContainerMode 标签栏、强调色下划线、可选内容面板、横向/竖向排列）
    │   │   ├── AetherDialog.java           模态对话框叠层（可配遮罩暗度/标题/正文/内容区/操作区）
    │   │   ├── AetherToast.java            轻提示（信息/成功/警告/危险、自动消失与 3 条队列）
    │   │   ├── AetherMenu.java             浮层菜单/操作列表（禁用/可选/选中、键盘导航与开合过渡）
    │   │   ├── AetherTable.java            数据表（列定义/对齐、表头/斑马行/悬停/选中/空状态、滚动容器）
    │   │   ├── AetherCodeCard.java         代码卡片（标题/语言/元信息、行号/分隔线/条纹、换行与复制按钮）
    │   │   ├── AetherChart.java            图表（line/area/bar/sparkline、系列校验、缺测断线、图例/数据表）
    │   │   ├── AetherPathListEditor.java   路径列表编辑器（增删改、行内编辑、空/禁用/错误状态）
    │   │   ├── AetherEmptyState.java       空状态/错误状态（图标/装饰、标题、描述、操作区）
    │   │   ├── AetherStat.java             统计卡（标签、趋势语义状态、数值、元信息、底部说明）
    │   │   ├── AetherSummary.java          摘要面板（标题、说明、状态、键值条目/多行、语义色调）
    │   │   ├── AetherDetailHeader.java     详情页头（封面占位/图像、眉标、标题、描述、元信息、操作区）
    │   │   ├── AetherContentPanel.java     内容面板（标题/正文/操作区、左中右对齐、ContainerMode）
    │   │   ├── AetherDrawer.java          抽屉面板（header/body/footer、开合位移淡入淡出、内部滚动）
    │   │   ├── AetherSkeleton.java        加载骨架（text/block/circle、shimmer/静态、减少动效回退）
    │   │   └── AetherSpinner.java         加载指示器（orbit/prism/fold/echo 变体、角度/进度状态）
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
| `transparencyLevels` | `TransparencyLevel` | `mica/frosted/ultra` 的 soft/frosted/glass 填充、action/status/track/tableHead/tableRow/tableHover 状态面、wash 洗色与遮罩不透明度 |
| 代码卡片条纹与行号分隔线（Web 分发 CSS `--ae-code-row-stripe` / `--ae-code-gutter-line`，不在 tokens.json） | `AetherCodeCard.STRIPE_*` / `GUTTER_LINE_*` | 浅色行条纹 3%、深色 4%；行号右侧分隔线 18%，均按主题切换；仅在卡片内容区绘制，不是实线边框 |
| `reducedTransparency` | `TransparencyLevel.REDUCED`、`AetherTheme.withReducedTransparency(true)` | 强制实色、模糊 0，保留面内染色与状态反馈，优先于局部覆盖 |
| 容器表面（`docs/design-language.md`、Web `data-ae-container`） | `ContainerMode`、`Tokens.DEFAULT_CONTAINER`、`AetherTheme.withContainerMode`、`AetherComponent.setContainerModeOverride` | 默认 OFF 对齐 Web；只控制容器型组件外壳，不改变 surface/transparency/radius 轴与色卡；局部覆盖优先且不向普通子组件继承；控件与对话框/Toast 浮层保持自身表面 |
| 高对比宿主偏好（Web `prefers-contrast: more` / forced colors） | `AetherTheme.withHighContrast(true)` | 宿主显式设置：强制实色、模糊 0、洗色 0、关闭高光与柔影，焦点回退为 3px `text` 色实线轮廓（无 L 高光/柔光），保留语义色/文字与布局 |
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
        .withTransparencyLevel(TransparencyLevel.MICA)
        .withContainerMode(ContainerMode.OFF); // 默认 OFF；ON 全局启用容器表面

GlassCard card = new GlassCard(theme);
card.setTint(ColorRole.MIST);            // 局部染色；pair 自动跟随 tintPairs
card.setNestingDepth(1);                 // 0..3 嵌套层
card.setElevated(false);                 // true 使用 shadowFloat
card.setContainerModeOverride(ContainerMode.ON); // 局部开启（null 恢复跟随全局）

AetherTopbar topbar = new AetherTopbar(theme);
topbar.add(new AetherLabel(theme, "Aether"));
topbar.add(new AetherButton(theme, "设置", AetherButton.Variant.SECONDARY));
topbar.setContainerModeOverride(ContainerMode.ON); // 默认 OFF；需要可见外壳时局部开启
topbar.setPadding(12, 16);               // 块/行内内边距，默认 spacing[2] / spacing[3]
topbar.setGap(12);                       // 子项间距，默认 spacing[2]

AetherBottombar bottombar = new AetherBottombar(theme);
bottombar.add(new AetherButton(theme, "首页", AetherButton.Variant.SECONDARY));

AetherSidebar sidebar = new AetherSidebar(theme);
sidebar.add(new AetherLabel(theme, "导航"));
sidebar.add(new AetherButton(theme, "专注", AetherButton.Variant.PRIMARY));
sidebar.setSidebarWidth(264);            // 默认 264px
sidebar.setPadding(16);                  // 默认 spacing[3]
sidebar.setContainerModeOverride(ContainerMode.ON);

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

AetherMenu menu = new AetherMenu(theme);
menu.addItem("复制链接");
menu.addItem("导出记录");
menu.addItem("删除", false);               // 禁用项：键盘导航跳过、不可激活
menu.addItem("分组标题", true, false);     // 可选择项为 true；false 仅触发动作不改变选中
menu.setSelectedIndex(0);                  // 或 setSelectedIndexImmediate(0)
menu.addChangeListener(e -> { /* 选中变化 */ });
menu.addActionListener(e -> { /* 激活动作，actionCommand 为菜单项标签 */ });
menu.setOpen(true);                        // slow 220ms 开合过渡；setOpenProgress 供确定性渲染
menu.moveHighlight(1);                     // 键盘导航辅助：跳过禁用项并循环
menu.highlightFirstEnabled();
boolean activated = menu.activateHighlighted();

AetherTable table = new AetherTable(theme);
table.addColumn("名称");                                    // 默认宽 160、左对齐
table.addColumn("角色", 120, AetherTable.Align.CENTER);
table.addColumn("状态", 100, AetherTable.Align.RIGHT);
table.addRow("林澄", "管理员", "启用");
table.addRow("周遥", "编辑");                              // 缺省单元格补空
table.setEmptyText("暂无记录");
table.setSelectedRow(0);                   // 悬停/选中行；鼠标与上下键/Home/End 可导航
table.addChangeListener(e -> { /* 选中行变化 */ });
table.setHoverRow(1);                      // 悬停过渡 helper；真实交互由鼠标移动触发
JScrollPane scroll = table.scrollPane();   // 透明滚动容器 + 自绘无箭头滚动条

AetherCodeCard code = new AetherCodeCard(theme, "pulse.js", "  js  ", "const value = 42;\nconsole.log(value);");
code.setMeta("离线示例");
code.setLineNumbers(true);                 // 默认 true；等宽字体 14px、行高 20px
code.setWrap(false);                       // 默认 false 横向滚动；true 自动换行并保留行号列
code.setCopyAction(() -> { /* 宿主写入系统剪贴板 */ });
code.addActionListener(e -> { /* copy 动作 */ });
code.performCopy();                        // 或点击 / 键盘触发可访问复制按钮
code.copyButton();                         // 可访问角色 PUSH_BUTTON，名称「复制代码」

AetherChart chart = new AetherChart(theme);
chart.setTitle("接口 P95");
chart.setUnit(" ms");                      // 标题显示去除首尾空白；数值追加原 unit
chart.setData(List.of("09:00", "09:05", "09:10"), List.of(
        new AetherChart.Series("搜索", 120.0, 132.0, null),
        new AetherChart.Series("认证", 88.0, Double.NaN, 95.0)));
chart.setType(AetherChart.Type.BAR);       // line / area / bar / sparkline
chart.selectIndex(0);                      // 键盘左右/上下/Home/End 查值；鼠标点击/移动也更新
chart.toggleSeries(1);                     // 图例切换显示；至少保留一条可见（按名称保持状态）
chart.setDataExpanded(true);               // 展开数据表投影；dataTableHeader()/dataTableRows()
chart.setAnimate(true);                    // 默认关闭；显式开启短淡入（减少动效立即终态）

AetherPathListEditor paths = new AetherPathListEditor(theme);
paths.setLabel("扫描路径");
paths.setItems(List.of("/data/library", "/mnt/archive"));
paths.setOnChange(items -> { /* 列表变化 */ });
paths.inputField().setText("/data/incoming");
paths.inputField().fireActionPerformed();  // Enter 添加；或 paths.addButton().doClick()
paths.startEdit(0);
paths.editInput().setText("/data/media");
paths.commitEdit();                        // Enter 保存；Escape 取消
paths.removeItem(1);                       // 或点击行内移除按钮
paths.rowStates();                         // 行进入/编辑/移除过渡状态字段
paths.setDisabled(true);                   // 禁用并取消未保存的行内编辑

AetherEmptyState empty = new AetherEmptyState(theme, "媒体库为空", "添加音轨或扫描目录以开始。");
empty.setIcon("✦");                        // 空字符串切换为折面几何装饰
empty.setTone(AetherEmptyState.Tone.NEUTRAL); // NEUTRAL / SUCCESS / WARNING / DANGER，fast 140ms 过渡
empty.addAction(new AetherButton(theme, "重试", AetherButton.Variant.PRIMARY));
empty.setContainerModeOverride(ContainerMode.ON);

AetherStat stat = new AetherStat(theme, "曲目总数", "1,280");
stat.setTrend("+12");                      // 趋势胶囊；语义柔色底 + fast 140ms tone 过渡
stat.setTrendTone(AetherStat.Tone.SUCCESS); // NEUTRAL / SUCCESS / WARNING / DANGER
stat.setMeta("本次扫描新增 12 首");
stat.setFooter("上次更新 2 分钟前");

AetherSummary summary = new AetherSummary(theme, "扫描结果摘要", "刚刚完成");
summary.setStatus("已完成", AetherSummary.Tone.SUCCESS); // 状态胶囊淡入/色调过渡
summary.addItem("已导入", "128 首");
summary.addItem("跳过", "3 个", AetherSummary.Tone.WARNING);
summary.addItem("失败", "0 个", "无错误", AetherSummary.Tone.DANGER);
summary.setMode(AetherSummary.Mode.GRID);  // GRID 键值网格 / ROWS 逐行列表（奇数行柔色底）

AetherDetailHeader detail = new AetherDetailHeader(theme, "向海的一面", "四首原创器乐与同步短诗。");
detail.setEyebrow("专辑");
detail.setMeta(List.of("2026", "4 首曲目"));
detail.addAction(new AetherButton(theme, "播放全部", AetherButton.Variant.PRIMARY));
// 可选：detail.setCoverImage(coverArt) 传入宿主 BufferedImage（新图 fast 140ms 淡入，null 恢复折面占位）
detail.setContainerModeOverride(ContainerMode.ON);

AetherContentPanel contentPanel = new AetherContentPanel(theme, "山路变得柔软",
        "雨落在松针上，沿溪寻一盏灯。", AetherContentPanel.Align.CENTER);
contentPanel.addAction(new AetherButton(theme, "收藏", AetherButton.Variant.PRIMARY));
contentPanel.setAlign(AetherContentPanel.Align.LEFT); // 省略时默认 LEFT
contentPanel.setContainerModeOverride(ContainerMode.ON);

AetherDrawer drawer = new AetherDrawer(theme, "播放队列");
drawer.setContent(new AetherLabel(theme, "曲目一"));  // 内容放入内部滚动区
drawer.addFooterAction(new AetherButton(theme, "完成"));
drawer.setSide(AetherDrawer.Side.RIGHT);             // 或 LEFT，控制滑入方向
drawer.open();                                       // slow 220ms 位移+淡入；减少动效直达
// drawer.closeButton().doClick();                    // 可访问 PUSH_BUTTON 关闭按钮
// drawer.setOpenImmediate(true); / drawer.setTransitionProgress(0.5) 供确定性渲染

AetherSkeleton skeleton = new AetherSkeleton(theme, AetherSkeleton.Shape.TEXT); // TEXT/BLOCK/CIRCLE
skeleton.setShimmer(true);                           // false 切换静态；减少动效自动静态
skeleton.setShimmerProgress(0.4);                    // 确定性渲染相位

AetherSpinner spinner = new AetherSpinner(theme, AetherSpinner.Variant.ORBIT); // ORBIT/PRISM/FOLD/ECHO
spinner.setSizePreset(AetherSpinner.Size.MEDIUM);    // SMALL 16 / MEDIUM 24 / LARGE 32
spinner.setProgress(0.25);                           // 或 setAngle(90)；减少动效保留静态图形

// 局部覆盖：null 恢复跟随全局
primary.setSurfaceModeOverride(SurfaceMode.MICA);
primary.setTransparencyOverride(TransparencyLevel.FROSTED);
primary.setRadiusModeOverride(RadiusMode.SUBTLE);
card.setContainerModeOverride(ContainerMode.OFF); // 容器开关局部覆盖（控件/浮层不读取该轴）

// 切换主题/色卡后应用到组件树
Aether.applyTheme(card, theme.withThemeMode(ThemeMode.DARK).withPaletteName(PaletteName.ICE));
```

### 组件状态

- **GlassCard**：容器型组件，遵循 `ContainerMode`（默认 OFF）：OFF 时不绘制背景/渐变/模糊/阴影，但保留内边距、布局、PANEL 圆角变量、染色状态与子组件；ON 时绘制 `solid/mica/frosted/ultra` 表面、mica/peach 染色、左上高光、外向柔影；圆角走 PANEL 桶（24/10/0）；无边框、无内阴影。
- **AetherTopbar / AetherBottombar**：横向换行布局外壳（行内居中、默认内边距 12/16、间距 12、最小表面高 56px、PANEL 圆角、可调 `setPadding` / `setGap`）；支持 `ContainerMode` 与局部 surface/transparency/radius 覆盖，默认 OFF 不绘制表面但保留布局与子项；ON 时绘制磨砂容器与单向柔影；无实线边框、无内阴影。宿主负责放置位置（如 `BorderLayout.NORTH/SOUTH`），不内置粘性/固定定位。
- **AetherSidebar**：纵向侧栏布局外壳（子项纵向堆叠并横向拉伸、默认内边距 16、间距 12、默认宽 264px、PANEL 圆角、可调 `setPadding` / `setGap` / `setSidebarWidth`）；支持 `ContainerMode` 与局部 surface/transparency/radius 覆盖，默认 OFF 不绘制表面；ON 时绘制磨砂容器与单向柔影；无实线边框、无内阴影。窄屏堆叠由宿主布局决定。
- **AetherButton**：主/次/危险；默认、悬停、按压（scale .98，松开按 releaseEase 回弹）、键盘焦点（左下角半边长 L 形渐隐高光，2px，无整圈环/阴影；主/危险填充按填充明暗自适应：深色填充用浅色 `onPrimary`/`onDanger` 高光，浅色填充用深色约 55% 半透明高光；次按钮保持 primary 高光）、禁用（整层 55% 不透明度，不响应事件）；主/危险保留语义色。鼠标/键盘 Space、Enter 激活，支持 `ActionListener`。
- **AetherBadge**：中性/成功/警告/危险；状态色文字配 `successSoft/warningSoft/dangerSoft` 柔色底，微型圆角（8/3/0），无边框。
- **AetherSwitch**：原生绘制 44×24 轨道 + 18px 滑块，状态变化时轨道颜色与位置按 fast 140ms + `Motion.EASE` 平滑过渡，快速反向从当前位置继续；`setCheckedImmediate` / `setKnobProgress` 供确定性渲染；减少动效直接到终态；鼠标点击、Space 切换，支持 `ChangeListener`；键盘焦点为左下角 L 形渐隐高光，开启时随 primary 填充明暗自适应（深色填充浅色高光，浅色填充深色约 55% 半透明高光），关闭时保持 primary 高光。
- **AetherLabel**：按排版角色与语义色绘制文本（辅助组件）。
- **AetherTextField**：单行输入框，内部包装透明 `JTextField` 以保留原生编辑与中文输入法；支持占位、`setInvalid`（`dangerSoft` 底 + 危险色焦点高光）、可编辑切换、禁用（55% 不透明度）；悬停/聚焦强调按 fast 140ms + `Motion.EASE` 过渡，焦点显示左下角 L 形主色渐隐高光（2px，无整圈环/阴影）；暴露 `textField()` 供宿主绑定文档监听。
- **AetherTextArea**：多行文本域，内部包装透明 `JTextArea` 与透明滚动面板（垂直滚动条按需出现且自绘无箭头），保留原生编辑、换行与中文输入法；最小高度为控制高度 × 2.5（与 Web `.ae-textarea` 一致），`setRows` 可增加可见行数；支持占位、`setInvalid`（`dangerSoft` 底 + 危险色焦点高光）、`setEditable` 与禁用（55% 不透明度）；悬停/聚焦强调按 fast 140ms + `Motion.EASE` 过渡，焦点显示左下角 L 形主色渐隐高光（2px，无整圈环/阴影）；默认圆角走 CONTROL 桶（圆角矩形而非胶囊），支持局部 surface/transparency/radius 覆盖，暴露 `textArea()`/`scrollPane()`。
- **AetherSelect**：选项选择器，闭合态自绘磨砂表面、占位或当前值文本与旋转箭头（打开过渡按 slow 220ms + `Motion.EASE`，减少动效直接到位）；下拉列表沿用同一组表面/透明/圆角解析，使用浮起柔影、最小宽 192px、最大高 320px、行高 36px 与 3px 主色选中条，超出可滚轮滚动；支持鼠标点击开关与选项、方向键/Home/End 循环浏览（跳过禁用项）、Enter/Space 提交、Escape 关闭、`ChangeListener` 与禁用态（55% 不透明度）；`dropdownComponent()` 可在 headless 或宿主叠层中直接渲染，在真实窗口中通过无边框 `JPopupMenu` 轻量弹层展开。
- **AetherDialog**：浮层组件，保持自身表面，不受 `ContainerMode` 全局开关或局部覆盖影响；模态对话框叠层容器（宿主可放入 `JLayeredPane` 等覆盖层），绘制居中 PANEL 圆角（24/10/0）浮起卡片与可配置背景遮罩：`Backdrop.SUBTLE` / `DEFAULT` / `STRONG` / `NONE` 分别对应 24% / 当前透明档（云母 42%、磨砂 34%、超高 26%）/ 62% / 0%，也可用 `setBackdropOpacity(0..1)` 逐实例覆盖（0 为不启用遮罩）；包含标题、始终可见的关闭按钮、多行正文/自定义内容区（`setContent`）与右对齐操作区（`addAction`）；点击关闭按钮、Escape 或遮罩关闭（`setDismissOnEscape` / `setDismissOnBackdrop` 可分别关闭），打开/关闭按 slow 220ms 过渡遮罩透明度、8px 位移与 0.98→1 缩放，减少动效直接到达终态；无实线边框/内阴影，遵守四档表面与局部覆盖。
- **AetherToast**：浮层组件，保持自身表面，不受 `ContainerMode` 全局开关或局部覆盖影响；轻提示，支持 `INFO/SUCCESS/WARNING/DANGER` 四档语义（柔色状态底 + 状态圆点 + 对应状态文字，配色沿用提示条）；CONTROL 圆角与浮起柔影；显示/退场按 slow 220ms 对透明度、8px 位移与 0.98 缩放过渡（减少动效直接终态）；默认 4 秒自动消失（`setDuration` / `setAutoDismiss`），提供 `showToast()` / `dismiss()` / `showImmediate()` 与 `transitionProgress()` / `setTransitionProgress()` 供 headless 验证；`AetherToast.Queue` 默认最多同时显示 3 条，溢出按 FIFO 排队，并在活动提示退场后自动补位。
- **AetherCheckbox**：20px 复选框 + 可选标签；未选中 `trackInk`、选中主色（半透明档使用 `controlGlass.actionInk`），`onPrimary` 勾线按 fast 过渡缩放；支持半选横线、左下角 L 形焦点高光（选中/半选填充 primary 时随填充明暗自适应：深色填充浅色高光，浅色填充深色约 55% 半透明高光；未选中保持 primary 高光）、禁用与键盘 Space、点击切换；圆角走 MICRO 桶（default 8 / subtle 3 / none 0）。
- **AetherRadio / AetherRadioGroup**：20px 单选控件 + 可选标签，默认/Subtle 为圆形、`none` 为直角；`onPrimary` 内点 8px 按 fast 过渡缩放；`AetherRadioGroup` 保证互斥选中，支持点击、Space、焦点高光（选中时随 primary 填充明暗自适应，未选中保持 primary 高光）与禁用。组支持 `Orientation.HORIZONTAL`（默认）/`VERTICAL`：`setOrientation(...)`、`preferredSize()` 与 `layout(container)` 可按组间距（默认 `tokens.spacing[1]` 8px）左对齐横向排布（窄容器折行）或竖向堆叠（宽度裁剪到容器，不溢出）。
- **AetherSlider**：透明容器 + 6px 轨道 + 14×18 拇指；已播放轨道与拇指使用主色与 `controlGlass` / 透明度档不透明度，轨道未播放段使用 `trackInk`；值变化按 fast 过渡，按压拇指缩放 1.1、松开按 `releaseEase` 回弹（减少动效直接终态）；支持点击/拖动、方向键、PageUp/PageDown、Home/End 与步进取整。
- **AetherProgress**：8px 进度条，轨道 `trackInk`、已播放主色；`setValue` 按 slow 220ms + `Motion.EASE` 过渡，减少动效直接到达；支持 0..1 裁剪与可访问百分比描述。
- **AetherAlert**：信息/成功/警告/危险四档提示条，使用 `surface` 或 `successSoft/warningSoft/dangerSoft` 柔色底与对应状态文字色，带前置状态圆点、控制圆角、单向柔影与可选标题/多行文本；无边框、无内阴影。
- **AetherTabs**：容器标签栏遵循 `ContainerMode`（默认 OFF）：OFF 时标签栏不绘制容器背景/渐变/模糊/阴影，但保留高度、CONTROL 圆角、内部 4px 间距、选中标签柔影面/主色下划线、悬停/焦点/禁用状态与内容面板布局；ON 时恢复柔彩磨砂标签栏（`density.controlHeight` 高、CONTROL 圆角、内部 4px 间距）。选中过渡按 slow 220ms + `Motion.EASE`（缩放 0.94→1、下划线 0.35→1）；支持方向键/Home/End（循环）、鼠标点击、左下角 L 形主色焦点高光、禁用；可选内容面板随选中项切换并与 `Aether.applyTheme` 递归联动。`Orientation.HORIZONTAL` 为默认横向；`Orientation.VERTICAL`（构造参数或 `setOrientation`）将标签栏纵列在左、内容面板排到右侧，上下方向键/Home/End 导航，窄宽度下标签列与下划线裁剪不溢出。
- **AetherMenu**：浮层菜单/操作列表，保持自身磨砂表面，不受 `ContainerMode` 开关影响；CONTROL 圆角、浮起柔影、无实线边框/内阴影，支持局部 surface/transparency/radius 覆盖与禁用（55% 不透明度）。最小宽 192px、最大高 320px、内边距 6px、行高 36px；支持菜单项标签、禁用项、不可选择项、悬停行、键盘焦点行（左下角 L 形主色渐隐高光）与选中行（主色浅底 + 3px 主色条，选中过渡 slow 220ms + `Motion.EASE`，减少动效直接到位）；悬停按 fast 140ms 过渡；开合使用 Web translateY(-4px) + scale(0.98) + 透明度 slow 220ms 过渡，减少动效直接终态，`setOpenProgress` / `setSelectionProgress` / `setHoverProgress` 供确定性渲染。键盘支持上下方向键循环跳过禁用项、Home/End、Enter/Space 激活、Escape 收起，并提供 `moveHighlight` / `highlightFirstEnabled` / `highlightLastEnabled` / `activateHighlighted` 辅助方法；超出高度可用滚轮与高亮滚动，激活触发 `ActionListener`（命令为标签）与选择变化的 `ChangeListener`。
- **AetherTable**：数据表，容器型组件遵循 `ContainerMode`（默认 OFF）：OFF 时不绘制根表面/渐变/模糊/阴影，表头底色与斑马行填充同为透明，但保留列文本、悬停/选中状态、空状态与滚动容器；ON 时绘制玻璃面板、外向柔影与表头/斑马行填充（表头底色取 `mist` + `tableHead` 透明档，斑马行取 `surface` + `tableRow`，悬停取 `primary` + `tableHover`，减少透明回退为实色）。PANEL 圆角（24/10/0）同步裁切表头与末行外角；支持列定义（标签、默认 160 / 自定义宽度、LEFT/CENTER/RIGHT 对齐，多列不足宽度时按剩余均分拉伸）、行数据（缺省补空、越界拒绝）、空状态文案（默认「暂无数据」）、悬停行（fast 140ms 过渡）、选中行（主色浅底 + 3px 主色条，点击/上下方向键/Home/End，`ChangeListener`）与左下角 L 形主色焦点高光；内嵌透明 `JScrollPane` 承载 `view()`，垂直/水平按需出现自绘无箭头滚动条（单位增量对齐行高/单元格内边距，最大可视高 24rem/384px），长表与宽表均可滚动；支持局部 surface/transparency/radius/container 覆盖与禁用（55% 不透明度），无实线边框/内阴影，未提供排序、分页与列固定。
- **AetherCodeCard**：代码卡片，容器型组件遵循 `ContainerMode`（默认 OFF）：OFF 时不绘制卡片背景/渐变/模糊/阴影，但标题栏、语言徽标、代码区、行号、分隔线、条纹与复制按钮继续渲染；ON 时使用 PANEL 圆角（24/10/0）玻璃表面与外向柔影，支持局部 surface/transparency/radius 覆盖与禁用（55% 不透明度）。默认 `title="代码"`、`language="text"`（去空白，空值归一为 `text`）、`meta=""`、`lineNumbers=true`、`wrap=false`；等宽逻辑字体 `Monospaced` 14px、行高 20px（对齐编辑器比例），行号列按位数动态测量（`digits × 字符宽 + 8×2`）并在右侧绘制 1px 18% 低对比竖向分隔线；奇数行叠加轻微条纹（浅色 3% / 深色 4%）；`wrap=false` 时行宽不足使用横向滚动（自绘无箭头滚动条），`wrap=true` 时按字形宽度自动换行并保留行号列与竖向分隔线，切换保留原有内容与滚动；提供可访问复制按钮（角色 `PUSH_BUTTON`、名称「复制代码」，鼠标/空格/Enter 触发）与 `performCopy()` / `setCopyAction` / `ActionListener` / `isCopied` / `resetCopied`，复制到系统剪贴板由宿主在回调中完成；未实现 Web 的 js/html/css 词法着色与手动复制文本域回退。
- **AetherChart**：图表，容器型组件遵循 `ContainerMode`（默认 OFF）：OFF 时不绘制根表面/渐变/模糊/阴影，但标题、图例、坐标轴/网格、轨迹、读数、数据切换按钮与数据表投影继续渲染；ON 时使用 PANEL 圆角（24/10/0）玻璃表面与外向柔影，支持局部 surface/transparency/radius/container 覆盖、禁用（55% 不透明度）、无实线边框/内阴影。`Type` 支持 `LINE`（默认）/`AREA`/`BAR`/`SPARKLINE`（sparkline 隐藏轴与时间标签，绘图区 4rem/64px，其余 12rem/192px，`Type.fromKey` 解析 Web 键）。`label` 按输入顺序等距排布（柱状按样本居中分组）；最多 4 条 `Series`，名称必须唯一非空、值数与 labels 一致，否则抛 `IllegalArgumentException` 且保留上次有效数据；`null`/`NaN`/无穷大按缺测处理，折线/面积在缺测处断开（单点段绘制圆点）。标题默认「趋势」、unit 默认空；`labels()`/`seriesName`/`seriesValues`/`valueAt`/`setType`/`setTitle`/`setUnit` 提供数据访问与更新。系列颜色依次取 `dataBlue`/`dataRose`/`dataTeal`/`dataSlate` 与 Web 虚线样式，面积填充 12%，左侧 max/mid/min 4 位有效数字轴标签（muted 13px），三条虚线网格与零基线，时间行首尾标签；≥2 条系列显示高 44px 图例，点击切换显隐，至少保留一条可见，`setData` 重排或更新时按稳定系列名称保留隐藏状态，移除后再加入默认可见。可访问投影提供 `dataTableHeader()`/`dataTableRows()`/`dataSummary()`/`accessibleValueText()`（表格包含隐藏列与「缺测」）；「查看全部数据」切换按钮展开/收起数据表并随 fast 140ms 旋转箭头；`selectIndex`/`moveSelection` 与方向键/Home/End、鼠标点击/移动查值，读数与可访问值同步；焦点高光位于绘图区左下角（L 形主色渐隐）；`setAnimate(true)` 时数据更新触发 fast 淡入（默认关闭，减少动效立即全显）；空图表或可见数据全缺测时显示「暂无数据」；`legendBounds`/`dataToggleBounds`/`plotBounds` 供宿主与测试定位；`setDataToggleProgress`/`setRefreshProgress` 供确定性渲染；禁用时忽略键鼠操作。
- **AetherPathListEditor**：路径/集合列表编辑器，容器型组件遵循 `ContainerMode`（默认 OFF）：OFF 时不绘制根表面/渐变/模糊/阴影，但头部、添加输入、错误提示、列表行与空状态继续渲染；ON 时使用 PANEL 圆角（24/10/0）玻璃表面与外向柔影，支持局部 surface/transparency/radius/container 覆盖、无实线边框/内阴影；内部各行仅使用柔软平面填充，不叠加背景模糊，仅编辑行附加单向柔影。默认文案对齐 Web：`路径`、`输入目录或文件路径`、`添加`、`路径列表`、`编辑`、`移除`、`保存`、`取消`、`还没有路径`、`输入目录或文件路径后点击「添加」。`、`请输入路径。`，均可通过 setter 覆盖并同步无障碍名称。`setItems`/`items()`/`add`/`removeItem` 管理条目：去首尾空白、过滤空项、允许重复，非字符串项抛 `IllegalArgumentException` 并保留原列表，`items()` 返回防御性副本；`setOnChange(Consumer<List<String>>)` 在有效增删改后收到副本。添加输入 Enter 或 `addButton().doClick()` 提交；空值被拒绝并设置输入 invalid、显示危险色错误提示与状态播报「请输入路径。」，输入变化或成功添加后清除错误。每行提供紧凑 `JButton` 派生操作按钮（`PUSH_BUTTON` 角色，编辑/移除/保存无障碍名称包含当前路径值），支持点击与 Space/Enter 激活；编辑进入行内输入（Enter 保存、Escape 取消，空白保存被拒绝并标红，未修改值不触发通知），保存/取消按钮与 `startEdit(index)` / `commitEdit()` / `cancelEdit()` 辅助方法；移除后条目立即从列表移除，行进入 leaving 过渡慢速淡出上移后卸载，空状态在 leaving 行结束后显示；每行进入 slow 220ms 上移淡入、编辑 fast 140ms 切换平面与单向柔影、悬停 fast 过渡、错误提示 fast 上移淡入/淡出，`rowStates()` 暴露 `value/editing/leaving/entering/enterProgress/editProgress/leaveProgress/hoverProgress` 过渡状态字段，`isAnimating()`/`errorProgress()`/`setErrorProgress`/`rowBounds` 供宿主与确定性渲染；`setDisabled(true)` 取消未保存编辑、禁用输入与按钮并降低行/空状态不透明度，拒绝用户添加与编辑请求；减少动效下所有行进入/编辑/移除与错误过渡立即到达终态；文案 setter 重建行按钮并保留数据，`setTheme` 向子控件传播。
- **AetherEmptyState**：空状态/错误状态，容器型组件遵循 `ContainerMode`（默认 OFF）：OFF 时不绘制根表面/渐变/模糊/阴影，但图标、标题、描述与操作按钮继续渲染；ON 时使用 PANEL 圆角（24/10/0）玻璃表面与外向柔影，支持局部 surface/transparency/radius/container 覆盖、禁用（55% 不透明度）与无实线边框/内阴影。居中堆叠布局：48px（`tokens.spacing[6]`）圆形图标底（柔软填充 + 单向柔影，`icon` 默认 `✦`，置空绘制原创折面棱镜几何装饰）、18px 加粗标题、14px/22px 行高居中换行描述（最大宽 36rem/576px，muted）、居中操作按钮行（`addAction(AetherButton)`，gap 8、换行居中、额外上距 6px）。`Tone` 支持 `NEUTRAL`（accent）/`SUCCESS`/`WARNING`/`DANGER`，图标色与柔色底按 fast 140ms 过渡并在减少动效下直接终态；`toneProgress()`/`setToneProgress`/`setToneImmediate`/`isAnimating()` 与 `iconBounds()` 供宿主与确定性渲染；`setTheme` 向操作按钮传播，`setEnabled(false)` 禁用按钮并整层 55% 变淡；根无障碍名称取标题/描述（缺省「空状态」），描述标注 tone。
- **AetherStat**：管理统计卡，容器型组件遵循 `ContainerMode`（默认 OFF）：OFF 时不绘制根表面/渐变/模糊/阴影，但标签、趋势、数值与说明继续渲染；ON 时使用 PANEL 圆角（24/10/0）玻璃表面与外向柔影，支持局部 surface/transparency/radius/container 覆盖、禁用（55% 不透明度）、无实线边框/内阴影。字段：`label`（13px 半粗 muted）、`trend` + `trendTone`（12px 加粗胶囊，padding 2×8、MICRO 圆角、`NEUTRAL` 柔底 / `SUCCESS`·`WARNING`·`DANGER` 语义柔色底与状态文字色）、`value`（32px 加粗主文字，对应 Web clamp 28–36px）、`meta`（12px/17px muted 换行）、`footer`（底部说明，12px/17px muted，额外上距 2px）；块间 6px 间距，卡片内边距走 `density.cardPadding`。趋势色调切换按 fast 140ms 混合，减少动效直接终态；`trendProgress()`/`setTrendProgress`/`setTrendToneImmediate`/`isAnimating()`/`trendBounds()` 供宿主与确定性渲染；`setTheme` 重绘，`setEnabled(false)` 整层 55% 变淡。
- **AetherSummary**：键值摘要面板，容器型组件遵循 `ContainerMode`（默认 OFF）：OFF 时不绘制根表面/渐变/模糊/阴影，但标题、说明、状态与条目继续渲染；ON 时使用 PANEL 圆角（24/10/0）玻璃表面与外向柔影，支持局部 surface/transparency/radius/container 覆盖、禁用（55% 不透明度）、无实线边框/内阴影。头部含 `title`（16px 加粗）、`note`（12px muted 换行）、可选 `status` 胶囊（`setStatus(text, tone)` / `setStatusTone` / `setStatusImmediate`，12px 加粗、MICRO 圆角、语义柔色底，出现淡入与 tone 按 fast 140ms 过渡，减少动效直接终态）；条目通过 `addItem(key, value[, tone][, meta])` / `addItem(Item)` 追加，`items()` 返回不可变副本，`Item` 携带 `key/value/meta/tone`（`NEUTRAL`/`SUCCESS`/`WARNING`/`DANGER`，用于数值语义色）。`Mode.GRID`（默认，`minmax(8.5rem/136px, 1fr)` 自适应列网格、gap 10px、条目 10×12 内边距、CONTROL 圆角柔软平面填充、键 12px muted / 值 17px 加粗 / 可选 meta 12px）、`Mode.ROWS`（逐行键值左右对齐、间距 2px、行内边距 8×12、奇数行柔色底、meta 位于键下方）；条目区域与头部间距 12px。无背景模糊叠加；`statusProgress()`/`setStatusProgress`/`isAnimating()`/`itemBounds(index)`/`statusBounds()` 供宿主与确定性渲染；`setTheme` 重绘，`setEnabled(false)` 整层 55% 变淡。
- **AetherDetailHeader**：详情页头，容器型组件遵循 `ContainerMode`（默认 OFF）：OFF 时不绘制根表面/渐变/模糊/阴影，但封面、眉标、标题、描述、元信息与操作按钮继续渲染；ON 时使用 PANEL 圆角（24/10/0）玻璃表面与外向柔影，支持局部 surface/transparency/radius/container 覆盖、禁用（55% 不透明度）、无实线边框/内阴影。封面默认 160px 正方形（PANEL 圆角、柔软填充 + 浅色洗色/高光 + 单向柔影），无图时绘制原创折面棱镜占位装饰（muted 低透明度多面填充）；`setCoverImage(BufferedImage)` 设置可选图像并按 cover-fit 裁切绘制，新图按 fast 140ms 淡入覆盖占位，`setCoverImage(null)` 立即恢复占位；`coverProgress()`/`setCoverProgress`/`isAnimating()`/`coverImage()` 供宿主与确定性渲染。内容列含 `eyebrow`（12px 加粗 muted、绘制时转大写）、`title`（28px 加粗，按内容列宽换行）、`description`（15px/23px 行高 muted 换行，最大宽 48rem/768px）、`meta`（`setMeta`/`addMeta`/`clearMeta`，14px/20px muted 行内流式换行，列距 12px、行距 6px）与 `addAction(AetherButton)` 操作区（gap 8、额外上距 4px、换行）；块间 8px 间距。宽布局封面与内容列底部对齐（间距 20px），内容列宽度小于 436px 时自动叠排（封面缩至 112px 位于内容上方，间距 20px，对齐 Web 窄屏折排）；`isStackedLayout()`/`coverBounds()`/`contentBounds()` 供宿主与测试定位。`setTheme` 向操作按钮传播，`setEnabled(false)` 禁用按钮并整层 55% 变淡；根无障碍名称取标题（缺省「详情头」）。

- **AetherContentPanel**：通用内容/文本面板，容器型组件遵循 `ContainerMode`（默认 OFF）：OFF 时不绘制根表面/渐变/模糊/阴影，但标题、正文与操作按钮继续渲染；ON 时使用 PANEL 圆角（24/10/0）玻璃表面与外向柔影，支持局部 surface/transparency/radius/container 覆盖、禁用（55% 不透明度）、无实线边框/内阴影。`Align` 支持 `LEFT`（默认）/`CENTER`/`RIGHT`，标题（17px 加粗、行高 24）、正文（14px/22px 行高 muted 自动换行）与操作行（gap 8、额外上距 4、自动换行并按对齐方式起点/居中/末尾排布）同步跟随；块间 8px 间距，内边距走 `density.cardPadding`；`addAction`/`removeAction`/`clearActions`/`actions` 管理操作按钮并随 `setTheme` 传播；根无障碍名称取标题（缺省「内容面板」），描述标注当前对齐。
- **AetherDrawer**：侧边抽屉面板，容器型组件遵循 `ContainerMode`（默认 OFF）：OFF 时不绘制根表面/渐变/模糊/阴影，但标题、关闭按钮、内部滚动正文与页脚操作继续渲染；ON 时使用 PANEL 圆角（24/10/0）玻璃表面与浮起柔影，支持局部 surface/transparency/radius/container 覆盖、禁用（55% 不透明度）、无实线边框/内阴影。默认宽 380px（`DRAWER_WIDTH`，含内边距）、头/身/脚间距 16px、标题 18px 加粗（按可用宽度换行）、右上角 24px 关闭按钮（`closeButton()`，角色 `PUSH_BUTTON`，无障碍名称「关闭」+标题或「关闭抽屉」，点击/Space/Enter 触发关闭）；`setContent(Component)` 放入内部透明 `JScrollPane`（`scrollPane()`），正文超出可用高度时垂直滚动（自绘无箭头滚动条，单位增量 16）；`addFooterAction`/`removeFooterAction`/`clearFooterActions`/`footerActions` 管理右对齐换行页脚按钮（gap 8）。`Side` 支持 `RIGHT`（默认，从右滑入）/`LEFT`（从左滑入）；`open()`/`close()` 按 slow 220ms（`Motion.EASE`/`releaseEase`）过渡整体位移与透明度，`isOpen()`/`isClosing()`/`transitionProgress()`/`setTransitionProgress`/`isAnimating()`/`setOpenImmediate` 供宿主与确定性渲染，减少动效直接到达终态；关闭时隐藏子控件；根无障碍名称取标题（缺省「抽屉」）。
- **AetherSkeleton**：加载骨架占位，`Shape` 支持 `TEXT`（默认，高 12px、MICRO 圆角桶 8/3/0）、`BLOCK`（高 120px、PANEL 圆角桶 24/10/0）与 `CIRCLE`（40px，任何圆角档均保持圆形）；`setSkeletonWidth`/`setSkeletonHeight`/`setCircleSize` 覆盖尺寸（0 恢复默认）。底色取 `soft` 并按透明档/局部 surface、transparency 覆盖应用 `softOpacity`，高光为 text 9% 斜向扫过条带；`setShimmer(boolean)`（默认开启）切换扫光/静态，`shimmerProgress()`/`setShimmerProgress` 供确定性渲染，`isShimmerActive()`/`isAnimating()` 暴露状态；减少动效（`reducedMotion`）停止动画并回退为静态占位，减少透明回退保持占位不透明；不使用容器表面（忽略 `ContainerMode`），无边框/内阴影，无障碍名称「加载骨架」并标注形态。
- **AetherSpinner**：几何加载指示器，`Variant` 支持 `ORBIT`（默认，轨道+中心点+环绕卫星）、`PRISM`（六边形折面棱镜）、`FOLD`（双折板折叠）与 `ECHO`（同心回声环），`Size` 支持 `SMALL`（16px/2px 线宽）、`MEDIUM`（默认 24px/3px）与 `LARGE`（32px/4px）。墨色取 `primary` 并按透明档/局部 surface、transparency 覆盖应用 `actionOpacity`；`isSpinning()`/`setSpinning(boolean)` 控制自转（各变体周期对齐 Web：ORBIT 1.3s、PRISM 1.7s、FOLD 1.25s、ECHO 1.6s），`angle()`/`setAngle`（度，归一到 [0,360)）与 `progress()`/`setProgress`（0..1）提供角度/进度状态与确定性渲染，`isAnimating()` 暴露动画状态；减少动效停止旋转并重置为静态角度，仍保留可辨几何图形；不使用容器表面（忽略 `ContainerMode`），无实线边框/内阴影，无障碍名称「加载中」并标注变体。

## 排列方向 Orientation

统一参数与 Web `data-ae-orientation="horizontal" | "vertical"` 语义一致，默认 `HORIZONTAL` 保持既有横向行为。共享枚举 `aether.ui.component.Orientation` 提供 `key()`（`"horizontal"`/`"vertical"`）、`vertical()` 与 `fromKey(String)`（未知值回退横向）。

```java
AetherTabs tabs = new AetherTabs(theme, Orientation.VERTICAL);
tabs.addTab("概览");
tabs.addTab("记录", new AetherLabel(theme, "今日完成 3 轮。"));
tabs.addTab("设置");
// 或运行时切换：tabs.setOrientation("vertical");
// 键盘：上下方向键切换、Home/End 首尾；横向时为左右方向键

AetherRadioGroup radios = new AetherRadioGroup();
radios.setOrientation(Orientation.VERTICAL);
radios.add(new AetherRadio(theme, "五分钟", true));
radios.add(new AetherRadio(theme, "十分钟"));
radios.setGap(Tokens.SPACING[1]); // 默认 8px
radios.layout(hostPanel);         // 左对齐竖向堆叠，窄宽度裁剪到容器；横向时按宽度折行

AetherFieldGroup fields = new AetherFieldGroup(theme, Orientation.VERTICAL);
fields.addField(new AetherCheckbox(theme, "记住选择", true));
fields.addField(new AetherSwitch(theme, true));
```

- 支持组件：`AetherTabs`（标签栏纵列、内容面板右侧布局、下划线/选中态/焦点/滚动与窄宽裁剪）、`AetherRadioGroup`（互斥组横向/竖向堆叠与 `layout`）、`AetherFieldGroup`（checkbox/radio/switch 字段分组，横向换行或竖向左对齐堆叠；无专用组的复选框/开关由该分组承载布局，单选互斥仍由 `AetherRadioGroup` 负责）。
- 垂直标签宽度统一为最宽标签并受可用宽度裁剪（标签文字与下划线同步裁剪）；键盘在竖向仅绑定上/下与 Home/End，横向仅绑定左/右与 Home/End；`setOrientation` 重新绑定按键并刷新首选尺寸。
- 无边框、无内阴影、不引入额外表面；沿用各组件既有 surface/transparency/radius/color/ContainerMode/减少动效与 L 形焦点高光；`AetherFieldGroup` 与 `AetherRadioGroup` 不绘制自身表面。
- 窄宽度：标签列与字段/单选宽度裁剪到可用宽度，横向字段/单选组按宽度折行，避免横向溢出。
- 无障碍：`AetherTabs` 可访问名称保持「Tabs」、描述跟随当前选中标签；`AetherFieldGroup` 提供可访问名称「Field group」并在描述中暴露 `horizontal`/`vertical`；单选/复选/开关保留各自的可访问名称、焦点高光与键盘操作（Space 切换、Tab 顺序由宿主布局决定）。

## 表面合成、圆角与回退

- **独立轴**：主题、色卡、表面模式、透明度档、圆角、密度、容器表面开关互不覆盖；局部 `setSurfaceModeOverride` / `setTransparencyOverride` / `setRadiusModeOverride` / `setContainerModeOverride` 优先于全局，传 `null` 恢复跟随。
- **容器表面开关**：`AetherTheme.withContainerMode(ContainerMode.ON)` 全局开启，`AetherComponent.setContainerModeOverride(OFF/ON)` 局部覆盖；默认 `OFF` 与 Web `data-ae-container` 默认关闭一致。该开关只决定容器型组件（`GlassCard`、`AetherTabs` 标签栏、三个布局外壳、`AetherTable`、`AetherCodeCard`、`AetherChart`、`AetherPathListEditor`、`AetherEmptyState`、`AetherStat`、`AetherSummary`、`AetherDetailHeader`、`AetherContentPanel`、`AetherDrawer`）是否绘制容器外壳（`AetherTable` 关闭时表头与斑马行填充同步透明，悬停/选中反馈保留），不改变 surface/transparency/radius 轴与色卡的取值和回退，也不向普通子组件继承；按钮、输入、选择、开关、滑块、徽标、提示条等控件与 `AetherMenu` / 对话框 / Toast 浮层保持自身表面。
- **表面与透明合成**：
  - 可半透明条件：`backdropBlurAvailable && !reducedTransparency && transparencyLevel != REDUCED && surfaceMode != SOLID`。
  - 面填充使用 `surfaceModes.modes[mode].opacity[theme]`；语义操作/状态面使用 `max(surfaceMode.controlOpacity, transparencyLevel.stateOpacity[action/status])`（“可读性最低填充”原则），并保持当前色卡语义色；开关轨道使用透明度档的 track/action 不透明度与 `controlGlass` 墨色。
  - 透明档同时决定洗色 `washOpacity` 与 soft/track 等面填充。
- **Swing 回退**：Swing 没有背景采样/模糊能力，`AetherTheme.defaults()` 中 `backdropBlurAvailable=false`，表面按 `reducedTransparency` 规则回退为**实色填充、模糊 0**，仍保留面内雾蓝/浅粉洗色、左上高光、语义色和状态反馈。`withBackdropBlurAvailable(true)` 仅作为宿主提供可控环境背景时的静态透出近似（alpha 填充叠在宿主背景上，无真实模糊）。`reducedTransparency(true)`、`TransparencyLevel.REDUCED` 与 `SurfaceMode.SOLID` 始终强制实色回退，局部覆盖不能绕过。
- **高对比回退**：`AetherTheme.withHighContrast(true)` 由宿主设置（对应 Web `prefers-contrast: more` / 强制颜色）：表面/容器强制实色填充（fill 1）、模糊 0、洗色 0，并关闭左上高光与所有柔影；焦点回退为 3px `text` 色完整实线轮廓（不绘制主色 L 高光或柔光）；语义色、文字、布局、内边距与圆角保持不变。`reducedTransparency` 同样强制实色与模糊 0（保留洗色）；两者都不能绕过容器 `OFF` 的透明语义。
- **焦点高光**：所有组件的键盘焦点统一使用 `AetherPainter.paintFocusRing` 绘制**左下角 L 形半边长渐隐高光**：沿左侧边自下而上约 50% 与沿底边自左向右约 50% 的两段 2px 柔光线在左下圆角处衔接，随组件圆角/形状绘制，向两条边的中点渐隐；不绘制整圈环/四边描边/虚线/柔光阴影。正常与非法输入分别取当前色卡 `primary` 与 `danger` 作焦点色；深色/浅色与五套色卡的非填充控件均使用对应 `primary`。主/危险填充按钮与选中/开启时 primary 填充的控件通过 `AetherPainter.focusHighlightColor` 按填充亮度自适应焦点色：填充为深色时使用浅色 `onPrimary`/`onDanger` 高光（95%），填充为浅色时使用深色 `onPrimary`/`onDanger` 半透明高光（约 55%），深浅模式一致；覆盖 `AetherButton` 主/危险、选中/半选的 `AetherCheckbox`、选中的 `AetherRadio`、开启的 `AetherSwitch` 与路径列表编辑器主色保存按钮。紧凑控件（代码卡片复制按钮、抽屉关闭按钮、路径列表编辑器行按钮）以相同 L 高光内嵌 1px 绘制避免被组件边界裁切；对话框在卡片获得焦点或显式 `setShowFocusRing(true)` 时绘制卡片左下角高光。高对比模式回退为完整 `text` 色实线轮廓。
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
# 结果：Aether UI JVM verification PASSED (2358 checks)
```

验证内容：

1. **token 对齐**：解析 `foundations/tokens.json`，核对版本、默认值、两主题颜色/高光/阴影、五套色卡全部 260 个语义色、圆角/圆角模式、间距、密度、排版、三次贝塞尔动效、四档 surface、嵌套层、三档 transparency 与 reduced 回退、`controlGlass`、环境洗色与单向投影。
2. **无头渲染**（`BufferedImage`）：
   - 卡片：实色回退 alpha 255、半透明 `mica > frosted > ultra` alpha 顺序、reduced 回退不透明、单向柔影存在、默认圆角 vs `none` 圆角、局部/全局圆角优先级、嵌套层提升、tint 变化、深浅主题、无实线边框色。
   - 焦点高光：左下角两条半边长 L 形渐隐高光存在、顶部/右侧保持无整圈环、底边连续无虚线、向左/底边中点渐隐、五套色卡×深浅主题非填充控件主色高光、主/危险填充按钮与选中/开启的复选框、单选、开关按填充亮度自适应（深色填充浅色高光、浅色填充约 55% 深色半透明高光）、高对比回退为完整 `text` 实线轮廓且无主色高光/柔光。
   - 按钮：主/次/危险语义色与文字色、悬停/按压/焦点（主/危险填充对比自适应 L 高光，次按钮 primary 高光）/禁用状态绘制差异与事件、按压缩放 0.98 与回弹、键盘激活、禁用不触发、语义控制面在四档表面下的 alpha 顺序。
   - 徽标：四档状态软底与语义文字色、深浅主题、圆角与无边框。
   - 开关：off/on/中间态轨道混合与滑块位置、off 主色焦点 L 高光与 on 对比自适应 L 高光、禁用 alpha、动画过渡完成、减少动效立即到达、鼠标切换。
   - 输入框：密度高度、占位色、焦点/非法状态高光（正常主色、非法危险色）、`dangerSoft` 底、文本色与占位替换、动作事件转发、悬停强调过渡与回落、可编辑切换、禁用 alpha、圆角覆盖、local/global 表面与半透明 alpha。
   - 复选框/单选：未选中 `trackInk` 与选中主色/`onPrimary` 勾线或内点、半选横线、过渡完成与减少动效、鼠标与键盘切换、选中/半选填充对比自适应焦点 L 高光与未选中 primary 焦点 L 高光、禁用忽略点击/alpha、MICRO 圆角与单选 none 直角、单选组互斥与 `setSelectedImmediate`、半透明 box alpha。
   - 滑块/进度条：播放/未播放轨道颜色与无边框、值过渡与减少动效、步进取整与上下限裁剪、键盘方向键/Home/End、鼠标点击与拖动、拇指 1.1 缩放与回弹、主色焦点 L 高光、禁用、半透明 alpha、密度高度；进度条 slow 过渡、可访问百分比描述与禁用 alpha。
   - 提示条：四档底色/文字色/状态圆点、无边框、标题与多行增高、切换 tone 重绘、深色主题状态色、最小 48px 高度。
   - 标签页：密度高度与控制圆角、选中主色下划线、切换过渡/中间态/减少动效、方向键循环与 Home/End、鼠标点击、主色焦点 L 高光、禁用忽略键盘/alpha、内容面板可见性与布局切换、圆角 none、半透明表面、`Aether.applyTheme` 递归联动。
   - 排列方向：`Orientation` 键值与横向默认；竖向标签栏的列布局、内容面板右侧布局、上下方向键/Home/End/横向键解绑、鼠标命中、焦点/禁用/下划线/无边框渲染与窄宽裁剪；`AetherRadioGroup` 竖向堆叠/间隙/左对齐/窄宽裁剪与 `preferredSize`；`AetherFieldGroup` checkbox/switch/radio 添加移除、横向与竖向堆叠、间隙、可访问描述与窄宽裁剪。
   - 文本域：控制高度 × 2.5 最小高度与密度高度、换行/透明编辑区与滚动单位、占位色、多行文本替换与着色、焦点/非法高光、`dangerSoft` 底、悬停强调过渡与回落、可编辑切换、禁用禁用编辑区与 alpha、圆角 none、局部半透明表面、无边框。
   - 选择器：选项增删与禁用元数据、占位与当前值、主色焦点 L 高光、悬停强调过渡、打开/关闭过渡与减少动效、方向键跳过禁用项与循环、Home/End、Enter/Space 提交、Escape 关闭、`ChangeListener` 去重、鼠标点击开关与选项/禁用项、禁用控件忽略键鼠、下拉列表最小宽/渲染与选中/禁用视觉、圆角 none、局部表面/透明覆盖、`Aether.applyTheme`。
   - 对话框：遮罩 `SUBTLE/DEFAULT/STRONG/NONE` 与透明档/局部覆盖/实例 0..1 覆盖及裁剪、居中 520px 卡片与 PANEL 圆角、卡片焦点 L 高光、默认/自定义内容区与操作区布局、始终可见关闭按钮点击、Escape/遮罩点击与禁用项、关闭后隐藏子组件、打开/关闭与中间帧过渡、减少动效、无遮罩时卡片仍投柔影、圆角 none、半透明表面。
   - 轻提示：最小宽/高与默认 4 秒时长、四档语义底色/文字/圆点与差异、无边框、显示/退场过渡与中间帧、减少动效立即到达、监听只触发一次、自动消失计时、`autoDismiss` 关闭、多行增高、圆角 none、半透明表面、队列上限 3/自定义上限/溢出排队/退场补位/重复入队忽略/`dismissOldest`/`clear`。
   - 容器模式与布局外壳：`ContainerMode` 默认 OFF/键值回退/不可变主题轴、GlassCard 与标签栏默认 OFF 无背景/渐变/模糊/阴影且保留布局/内边距/圆角/子项/选中下划线、全局 ON 恢复表面与柔影（含半透明 alpha 与模糊参考）、局部 ON/OFF 覆盖与清除回退、不向嵌套容器继承、布局外壳（顶栏/底栏/侧栏）默认 OFF 透明、ON 表面与单向柔影、圆角/染色/局部 surface/transparency/radius 覆盖、内边距与间距、横向换行与纵向拉伸子项布局位置、对话框/Toast/菜单浮层与按钮/输入控件例外、表格/代码卡片 OFF/ON 容器与透明回退、减少透明与高对比回退（实色、模糊 0、洗色 0、无柔影）。
   - 菜单：项目增删与禁用/可选元数据、最小宽/行高/内边距与最大高度行数上限、选中/高亮辅助方法、上下方向键循环跳过禁用项、Home/End、Enter/Space 激活、Escape 收起、鼠标悬停/点击/滚轮滚动、禁用项与禁用控件忽略输入、选中/悬停/开合过渡与减少动效、主色焦点 L 高光、禁用 alpha、浮层忽略 `ContainerMode`、局部 surface/transparency/radius 覆盖与半径 none 直角、半透明 alpha、无边框。
   - 表格：列标签/宽度/对齐与非法宽度拒绝、行数据缺省补空与越界拒绝、头高/行高/密度与首选尺寸、空状态文案与占位高度、容器 OFF 透明（表头与行填充均透明）与 ON 表面/柔影/表头与斑马行填充、局部容器/表面/透明/圆角覆盖与清除回退、半透明 alpha 与减少透明实色回退、悬停过渡与鼠标 hover/leave、选中行/主色条/鼠标点击/键盘导航/`ChangeListener`、主色焦点 L 高光、禁用 alpha 与忽略输入、长表垂直滚动与宽表水平滚动、自绘滚动条厚度与单位增量、半径 none 外角差异、无边框。
   - 代码卡片：默认值与语言去空白/空值归一、等宽字体与字符宽度测量、行高/行数/首选尺寸/动态行号列宽、容器 OFF 透明与 ON 表面/柔影、局部容器/表面/透明/圆角覆盖与清除回退、半透明 alpha 与减少透明实色回退、行号开关、奇数行条纹与行号右侧分隔线、`wrap` 开关与横向滚动/自动换行/行数统计、复制按钮可访问角色/名称/回调/ActionListener/键盘与鼠标触发/已复制渲染与内嵌主色焦点 L 高光、复制悬停过渡与减少动效、半径 none 外角、禁用 alpha 与忽略复制、无边框。
   - 图表：默认类型/标题/unit/空图表交互与无障碍名称、类型键解析与非法类型拒收、数据色角色与四系列着色、Series 构造与 labels/series 校验（最多 4 条、重复/空名称、长度不匹配拒绝并保留旧数据）、null/NaN/无穷大缺测归一与表格「缺测」、读数与 accessibleValueText、键盘与鼠标选值/首尾/边界、线/面积/柱/迷你图切换与渲染差异、缺测断线/单点段、sparkline 64px 绘图区、图例 44px/点击切换/至少保留一条可见/按名称保持隐藏与重加默认可见、数据切换按钮点击与键盘/展开高度/箭头进度/完整表投影（含隐藏列）、刷新淡入与减少动效、容器 OFF 透明与 ON 表面/柔影、局部容器/表面/透明/圆角覆盖与清除回退、半透明 alpha 与减少透明实色回退、半径 none 外角、主色焦点 L 高光、禁用 alpha 与忽略键鼠、无边框。
   - 路径列表编辑器：默认文案与空状态、根/输入/添加按钮可访问名称、输入 Enter 与按钮添加/去空白/空值错误与危险色/输入修改清除错误与非法态、错误与行进入/编辑/移除过渡状态字段及完成时机、行按钮 PUSH_BUTTON 与含路径无障碍名称/键盘激活/内嵌主色焦点 L 高光、行内编辑保存（Enter）/取消（Escape）/空白拒绝/未改值不通知、行移除 leaving 保留与空状态等待、removeItem/add/setItems/onChange/防御性副本/非字符串拒绝、行边界与行间距无行柔影或模糊、容器 OFF 透明与 ON 表面/柔影/局部覆盖与清除回退、局部 surface/transparency/radius 覆盖、半透明 alpha 与减少透明实色回退、半径 none 外角、禁用取消编辑/禁用控件/忽略请求与恢复、减少动效立即终态、文案 setter 与主题传播、无边框。
   - 内容表面组件（空状态/统计卡/摘要/详情头）：四组件默认值与无障碍名称、布局（空状态居中图标与操作按钮行/几何棱镜装饰、统计卡头部趋势胶囊+数值+元信息+底部说明堆叠高度、摘要标题/说明/状态胶囊+GRID 3 列条目与 ROWS 全宽行及 meta 高度、详情头封面 160px 与内容列底部对齐/操作按钮行/窄宽 112px 叠排）、状态过渡（tone/trend tone/status 胶囊/封面图像 fast 140ms 过渡与中间态/确定性 progress 设置/减少动效立即终态、摘要状态淡入）、局部 surface/transparency/radius 覆盖与清除回退、容器 OFF 根表面透明但内容保留、全局 ON 表面/单向柔影且布局与子按钮边界不变、局部 ON/OFF 覆盖与清除恢复、半透明 alpha、减少透明回退（实色、模糊 0、fill 1）、半径 none 外角差异、禁用 55% 变淡与按钮禁用/恢复、`setTheme` 传播与重绘、无实线边框。
   - 内容面板/抽屉/骨架/加载指示器：内容面板默认 LEFT 对齐与无障碍名称、标题/正文换行增高、LEFT/CENTER/RIGHT 操作行对齐与渲染差异、局部 surface/transparency/radius 覆盖、容器 OFF 透明与 ON 表面/柔影/子按钮边界不变、局部容器 ON/OFF/清除、半透明 alpha 与减少透明回退、PANEL 圆角档、禁用变淡与按钮禁用/恢复、`setTheme` 传播与动作增删去重；抽屉默认关闭/RIGHT/无障碍名称、header 关闭按钮（`PUSH_BUTTON` 名称与点击）、body 滚动区与 footer 右对齐布局、内部滚动与单位增量、打开/关闭 slow 过渡与中间帧位移/淡入、确定性进度与 0..1 裁剪、减少动效直达、LEFT/RIGHT 滑入方向、容器 OFF/ON 与局部覆盖、局部 surface/transparency/radius、减少透明与 PANEL 圆角档、禁用与主题传播、页脚动作增删；骨架 TEXT/BLOCK/CIRCLE 首选尺寸、MICRO/PANEL 圆角桶与圆形恒定、静态填充、shimmer 相位差异与动画推进、静态/减少动效回退、局部 surface/transparency 及减少透明回退、尺寸覆盖、忽略容器模式；加载指示器四变体几何互异与无障碍描述、SMALL/MEDIUM/LARGE 尺寸、动画推进与停止、角度/进度归一与裁剪、各变体角度渲染差异、减少动效静态保留且与静态图形一致、局部 surface/transparency 与减少透明回退、忽略容器模式、变体切换与主题重绘。
   - 主题/色卡：5×2 组合主按钮渲染、色卡不改变表面参数、全部语义文字/底色对比 ≥ 4.5:1、`Aether.applyTheme` 递归生效。
3. 另在 `--out` 下导出浅色、深色/ice 展示 PNG 供人工查看（`build/` 已忽略并清理，不提交）。

`AetherDemo` 也在 headless 下通过 `--export` 实际渲染并导出 PNG（含 `--fallback` 实色回退模式）。

## 已知差异与未实现范围

- **无真实背景模糊/采样**：Java Swing 无 backdrop blur API；半透明档仅在显式 `withBackdropBlurAvailable(true)` 时做静态 alpha 透出近似，柔影用多层圆角矩形近似高斯投影，不追求与 Web 逐像素一致。
- **字体**：`typography.font` 候选链映射到 JVM 逻辑字体 `SansSerif`，中文由宿主字体回退；Java 逻辑字体只有常规/粗体，字重 ≥600 取 BOLD、其余取 PLAIN。未实现系统字号缩放与动态字体。
- **无障碍/系统偏好**：`reducedTransparency`、`reducedMotion`、`highContrast` 需由宿主设置；未接入操作系统高对比/强制颜色、减少动态/透明度的自动探测。组件已提供可访问名称、键盘焦点和触发支持，但未做完整读屏遍历验证。
- **布局外壳定位与响应式**：`AetherTopbar` / `AetherBottombar` / `AetherSidebar` 是流式 Swing 容器（顶栏/底栏横向换行、侧栏纵向拉伸），不内置 Web 的 `sticky/fixed` 定位、安全区或 720px 断点自动堆叠，需由宿主布局与窗口尺寸策略处理；内边距默认对齐 Web（顶/底栏 12/16、侧栏 16），半径统一走 PANEL 桶（24/10/0）而非独立外壳圆角变量。表格、代码卡片、图表、路径列表编辑器、空状态、统计卡、摘要、详情头、内容面板与抽屉同样走 PANEL 桶（Web 默认表格/详情头半径 `radius-lg` 16px，本包按三档圆角桶归并为 24/10/0）；摘要条目按 Web `radius-md` 走 CONTROL 桶（12/6/0）。`AetherDetailHeader` 的窄宽叠排按组件可用宽度（内容宽 < 436px）触发，Swing 布局管理器通常给出首选宽度，宿主若在更窄容器中放置应在宽度变化后重新校验首选高度。
- **组件范围**：已实现卡片/面板、顶栏/底栏/侧栏布局外壳、按钮、徽标、开关、单行输入框、多行文本域、下拉选择器、复选框、单选（含互斥组）、滑块、进度条、提示条、标签页、模态对话框叠层、轻提示（含队列）、菜单、数据表、代码卡片、图表、路径列表编辑器、空状态、统计卡、摘要、详情页头、内容面板、抽屉面板、加载骨架、加载指示器与标签；Spatial 2D 尚未实现，`spatial` token 暂未映射。输入框/文本域未实现输入校验规则与表单辅助描述绑定；选择器为单值列表，未实现多选、分组与输入搜索过滤；菜单为扁平操作列表，未实现分组标题语义、子菜单与分隔线；表格未实现排序、分页、列固定与行内编辑；代码卡片为纯文本绘制，未实现 Web 的 js/html/css 词法着色与手动复制文本域回退，复制到系统剪贴板需宿主在 `setCopyAction` 回调中写入；图表为 Java2D 自绘，数据表投影随展开纵向增长（未做独立最大高度滚动区），未实现 Web 的 SVG 布局细节、触控缩放与完整读屏遍历；路径列表编辑器使用 Swing 行组件与紧凑按钮，默认文案固定中文（可用 setter 覆盖），未提供 `destroy()` 生命周期方法（宿主移除组件即释放）与按页面语言自动切换文案，编辑/查看切换会重建行内控件，宿主应通过 `editButton`/`removeButton`/`editInput` 等方法重新获取；空状态/统计卡/摘要/详情头为 Java2D 自绘文本与装饰（字形与 wrap 精度对齐逻辑字体，未实现 Web 的 SVG 占位与 `letter-spacing`/`clamp()` 视口缩放），详情头封面图像由宿主以 `BufferedImage` 提供，摘要条目文本在网格/行内单行省略而不自动换行，状态胶囊与趋势胶囊使用固定 12px 字号而非响应式缩放；内容面板的标题/正文为 Java2D 自绘换行与对齐，`Align` 无过渡动画；抽屉为内联 Swing 面板（可嵌入宿主布局或叠层），不是原生 `JDialog`，不接管系统窗口层级/焦点陷阱，默认完整 PANEL 圆角而非 Web 贴边单侧圆角，正文滚动使用透明 `JScrollPane` + 自绘无箭头滚动条，关闭按钮与页脚按钮为真实 Swing 按钮；加载骨架与加载指示器均为 Java2D 自绘近似（骨架扫光为线性渐变条带，非 CSS background-position；指示器变体不读取 CSS perspective/3D 变换，折叠变体以水平缩放与透明度近似 rotateY），减少动效需由宿主设置 `withReducedMotion(true)`。
- **对话框与 Toast 承载方式**：`AetherDialog` 是覆盖全区域的 Swing 叠层组件（宿主放入 `JLayeredPane` 等），不是原生 `JDialog/JWindow`，不会接管系统窗口层级或跨窗口模态；其模态行为限于组件边界内的指针拦截与 Escape 处理。`AetherSelect` 在真实窗口中使用 Swing 轻量 `JPopupMenu` 展开下拉列表，headless 下只维护状态、不创建弹窗，需要单独渲染 `dropdownComponent()` 或由宿主自行挂载。`AetherToast` 仅提供单条提示与 FIFO 队列状态管理，未内置屏幕角落的定位容器或全局静态入口，宿主需按右下 16px 间距（tokens.spacing[3]）自行摆放。
- **构建/打包**：仅提供 `javac` 直接编译与验证命令，未提供 Maven/Gradle 构建或 JAR 发布元数据；无外部依赖。
- **色值参考**：严格以 `foundations/tokens.json` 为准；若与 Web 分发 CSS 中个别历史值不同，本包保持 token 同步并由验证程序校验。
