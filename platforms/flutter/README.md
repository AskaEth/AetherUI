# Aether UI · Flutter 开发预览

当前提供 47 个组件。查看「专注计划」和组件画廊的宽窄屏截图，包括[图表](https://askaeth.github.io/AetherUI/studio/#flutter-charts)、[媒体](https://askaeth.github.io/AetherUI/studio/#flutter-media)、[内容](https://askaeth.github.io/AetherUI/studio/#flutter-content)、[导航](https://askaeth.github.io/AetherUI/studio/#flutter-structure)、[数据](https://askaeth.github.io/AetherUI/studio/#flutter-data)、[浮层](https://askaeth.github.io/AetherUI/studio/#flutter-overlays)、[反馈](https://askaeth.github.io/AetherUI/studio/#flutter-feedback)和[表单](https://askaeth.github.io/AetherUI/studio/#flutter-schedule)。

Flutter 3.47+、Dart 3.13+ 和官方 [material_ui](https://pub.dev/packages/material_ui) 组件库。未发布到 pub.dev。应用的 `pubspec.yaml` 中添加本地依赖并执行 `flutter pub get`。

```yaml
dependencies:
  aether_ui:
    path: ../AetherUI/platforms/flutter
flutter:
  uses-material-design: true
```

在 `MaterialApp` 下使用 `AetherProvider`。应用应设置 `darkTheme`，默认跟随宿主明暗模式。显式传 `dark` 可以覆盖当前子树。

```dart
import 'package:aether_ui/aether_ui.dart';

const preview = AetherProvider(
  theme: AetherTheme(palette: AetherPalette.ice, containers: true),
  child: AetherCard(child: AetherBadge('在线', tone: AetherTone.success)),
);
```

`AetherTheme.of(context)` 读取当前主题。`AetherCard(container: true)` 只覆盖该卡片。默认背景为实色预混，`backdrop: true` 开启裁剪区域内的背景采样，需要背后有可见内容。系统高对比度或 `reducedTransparency: true` 时关闭背景滤镜。减少动效时直接显示进度终态。

## 导航与弹窗

`AetherSidebar` 需要有界高度。`fields` 可放入随侧栏内容滚动的表单，折叠时仍保留状态。不传 `onCollapsedChanged` 即可隐藏折叠按钮。`AetherSelect` 适合在窄屏上替代侧栏，二者共用 `AetherItem` 和选中 ID。

```dart
// 在 State 中声明。页面内容按 current 构建，草稿保存在父级。
String page = 'plan';
static const pages = [AetherItem('plan', '计划'), AetherItem('summary', '概览')];

@override
Widget build(BuildContext context) => Column(children: [
  AetherSelect('页面', items: pages, selected: page,
    onSelected: (id) => setState(() => page = id)),
  Expanded(child: AetherView<String>(page: page, builder: (_, current) =>
    Text(current == 'plan' ? '专注计划' : '专注概览'))),
]);
```

在 `AetherMenu` 的回调中按 ID 调用 `showAetherDialog` 或 `showAetherConfirmDialog`。取消、点遮罩或系统返回均得到 `false`，只有确认操作返回 `true`。等待异步结果后应检查 `mounted` 再更新视图。主题或系统开启减少动效时跳过页面过渡。

## 表单

[专注计划](example/lib/main.dart) 的「安排」页组合使用以下六个组件。编辑内容保存在父级，切页后仍能继续编辑。

| 组件 | 用法 |
| --- | --- |
| `AetherCheckBox` | `tristate: true` 时支持 `null` 表示半选。`onChanged: null` 禁用控件。 |
| `AetherRadioButton<T>` | 放进同类型的 Flutter `RadioGroup<T>`，由组管理互斥选择和键盘导航。单项可设 `enabled: false`。 |
| `AetherTextArea` | 使用 `controller` 或 `initialValue`。支持 `minLines`、`maxLines`、`maxLength`、只读和 Flutter 表单的 `validator`。 |
| `AetherInputNumber` | `value` 为范围内的有限数，`step` 必须为正。提交或失焦时限制在 `min` 和 `max` 之间。无效输入恢复原值。加减按钮和上下键按步长调整，Esc 撤销草稿。 |
| `AetherMultiSelect` | 以 `Set<String>` 接收选中 ID。搜索按标题过滤，方向键跳过禁用项，Enter 切换，Esc 收起。点击标签移除选项，搜索框为空时 Backspace 移除最后一个可编辑项。 |
| `AetherFormField` | 包裹任意控件，显示字段名、必填标记和说明。错误优先于说明。`direction: Axis.horizontal` 在宽度不足时改为上下排布。`mandatory` 只标记必填，校验由调用方负责。 |

```dart
// 放在 StatefulWidget 的 State 中。需要导入 aether_ui 和 material_ui。
Set<String> selected = {'mon'};

@override
Widget build(BuildContext context) => AetherFormField(
  '重复日期',
  mandatory: true,
  error: selected.isEmpty ? '请至少选择一天' : null,
  child: AetherMultiSelect(
    '选择星期',
    items: const [AetherItem('mon', '周一'), AetherItem('fri', '周五')],
    selected: selected,
    onChanged: (ids) => setState(() => selected = ids),
  ),
);
```

多选条目需要稳定且唯一的 ID。回调传回新的只读集合，保留原有的禁用选项。未出现在当前列表中的 ID 会保留在集合中，恢复对应条目后可重新显示标签。

## 浮层与反馈

在 `MaterialApp` 和 `AetherProvider` 下用 `AetherToast` 包住页面。调用 `show` 和 `clear` 需要使用其子树中的 `BuildContext`。下面的示例用 `Builder` 取得这个上下文。

```dart
import 'package:aether_ui/aether_ui.dart';
import 'package:material_ui/material_ui.dart';

Widget examplePage() => AetherProvider(
  child: AetherToast(
    child: Scaffold(
      body: Builder(builder: (context) => AetherButton(
        '查看明细',
        onPressed: () async {
          final saved = await showAetherDrawer<bool>(
            context, '计划明细',
            builder: (_) => const Text('晨间阅读 · 25 分钟'),
            footerBuilder: (panel) => AetherButton(
              '保存', onPressed: () => Navigator.pop(panel, true),
            ),
          );
          if (context.mounted && saved == true) {
            AetherToast.show(context, '计划已保存', tone: AetherTone.success);
          }
        },
      )),
    ),
  ),
);
```

- 抽屉默认从阅读方向的末端打开，`fromStart: true` 改为从起始端打开。默认宽 384 逻辑像素，最多占可用宽度的 90%。正文可滚动。软键盘压缩高度时，标题和底部操作也可随正文滚动。点遮罩、按 Esc 或系统返回会得到 `null`。
- 每个 `AetherToast` 最多同时展示三条消息，超过时移除最早的一条。默认 3.6 秒后关闭，悬停或聚焦时暂停，离开后重新计时。`duration: Duration.zero` 取消自动关闭。`AetherToast.clear(context)` 清空最近的宿主。
- `AetherTooltip('刷新概览', child: button)` 适用于短说明，支持鼠标悬停、键盘聚焦和长按。需要交互时用 `AetherPopover`，触发器应能获得焦点。气泡会跟随滚动并根据空间选择展开方向。按 Esc、系统返回或调用 `close` 会把焦点还给触发器。点击外部控件会收起气泡并响应点击。触发器滚出可见区域时，气泡自动关闭。

```dart
final help = AetherPopover(
  trigger: (_, toggle) => AetherButton('进度说明', onPressed: toggle),
  builder: (_, close) => Column(
    mainAxisSize: MainAxisSize.min,
    children: [
      const Text('用计划页的滑块设置进度。'),
      AetherButton('知道了', onPressed: close),
    ],
  ),
);
```

`AetherSkeleton(width: 160, height: 14)` 用于内容占位，`circle: true` 可模拟头像。骨架不会被读屏逐项播报。用 `AetherSpinner(label: '正在刷新概览')` 说明当前操作。两者在 `running: false`、系统或主题开启减少动效时保留静态图形。示例用本地计时器模拟刷新，切页时取消。

## 数据展示与内容状态

`AetherList` 和 `AetherTable<T>` 按可见范围构建行。两者默认将数据区高度限制在 320 逻辑像素，可用 `maxHeight` 调整。按 Tab 聚焦，↑ / ↓ 移动，Home / End 定位到首尾，Enter 或空格激活。省略 `onSelected` 时只展示内容。两者都接受 `empty` 插槽和局部 `container` 设置。

- `AetherList` 复用 `AetherItem`，用稳定且唯一的 `id` 标识选中项。可选 `icon`、`description` 与 `badge`，禁用项会被跳过。
- `AetherTable<T>` 的每一列用 `AetherColumn<T>` 描述。`text` 返回单行文本，`width` 是最小列宽，`numeric: true` 在行末对齐。长文本超出时显示省略号。窄屏可滚动或用 ← / → 查看其余列。选中行由当前页的 `selectedIndex` 指定，回调返回行对象。
- `onSort` 传回列 ID 和降序标志。调用方负责排序并更新 `sortKey`、`descending` 和 `rows`。示例先对全部记录排序，再从第一页开始分页，换列时从升序开始。单列可设 `sortable: false`。
- `AetherPagination` 从第 1 页计数，宽屏最多展示五个页码，窄屏显示当前页和总页数。← / → 翻页，Home / End 跳到首尾。总页数为 0 时禁用翻页。筛选后应同步更新页码和行数据，组件只修正显示范围，不会主动触发回调。
- `AetherEmptyState` 可放入自定义 `action`。`AetherErrorState` 设置 `onRetry` 后显示重试按钮，可通过 `retryLabel` 更改文案。

```dart
// 放在 StatefulWidget 的 State 中。需要导入 aether_ui 和 material_ui。
final tasks = ['晨间阅读', '设计评审', '整理笔记'];
int page = 1;

@override
Widget build(BuildContext context) => Column(
  mainAxisSize: MainAxisSize.min,
  children: [
    AetherTable<String>(
      columns: [AetherColumn('name', '任务', text: (item) => item)],
      rows: tasks.skip((page - 1) * 2).take(2).toList(),
      empty: const AetherEmptyState('暂无任务'),
    ),
    AetherPagination(
      currentPage: page,
      pageCount: (tasks.length / 2).ceil(),
      onSelected: (next) => setState(() => page = next),
    ),
  ],
);
```

## 内容展示

[记录详情示例](example/lib/gallery_content.dart)结合 `AetherDetailHeader` 的封面和操作区、`AetherStatCard` 的趋势与进度、`AetherSummary` 的自适应字段和 `AetherContentPanel` 的正文。四者和 `AetherCodeCard` 都接受 `container` 控制单个外壳。

```dart
const summary = AetherSummary(
  title: '本次专注',
  items: [
    AetherSummaryItem('完成比例', '80%', tone: AetherTone.primary),
    AetherSummaryItem('剩余时长', '9 分钟'),
  ],
);
```

- 摘要用 `minimumColumnWidth` 和 `maximumColumns` 控制排布。缺失值 `null` 显示为长横线，数值零正常保留。
- `AetherCodeCard(code, language: 'dart')` 支持行号、选择、换行和横向滚动。复制按钮写入原始字符串，保留缩进和换行符，只有写入成功才触发 `onCopied`。宿主没有提供剪贴板时会显示失败提示。
- Dart、JavaScript、JSON 与 Python 代码片段使用单行词法着色。跨行字符串和完整语法解析未覆盖，长文件建议由宿主分段加载。

## 结构导航

[目录示例](example/lib/gallery_structure.dart)在 `AetherToolBar` 中放入操作按钮。横向空间不足时自动换行，`direction: Axis.vertical` 纵向排列。`AetherBreadcrumb` 的最后一项表示当前位置，其余可用项触发 `onSelected`。

- `AetherAccordion` 的 `sections` 使用稳定的 `AetherSection.id`。`expanded` 为一个 ID 或 `null`。在标题上用 ↑ / ↓、Home 和 End 导航，按 Enter 或空格切换。折叠时保留内容的状态并移出焦点顺序。
- `AetherTreeView` 使用全树唯一的 `AetherTreeNode.id`。父组件保存选中 ID 和展开集合，`onExpandedChanged` 返回新的只读集合。收起分支时保留下级展开记录。← / → 操作层级，在从右向左的布局中方向相反。
- `showAetherCommandPalette(context, commands: items)` 返回选中的 `AetherItem.id` 或 `null`。标题、ID、说明按空白分词匹配，禁用项不参与。上下键循环选择，Enter 确认，输入法组字期间保留输入法按键。桌面快捷键由宿主绑定，示例在「结构导航」中使用 Ctrl + K 或 ⌘ + K。

## 图表

[图表示例](example/lib/gallery_charts.dart)用 `AetherChartKind.line`、`area` 或 `bar` 显示多个序列，`AetherSparkline` 用于紧凑的单序列趋势。替换数据时传入新的列表，避免原地修改。`null` 和非有限值断开折线，所有点均无效时显示空态。

```dart
const chart = AetherChart(
  '专注时长',
  labels: ['周一', '周二', '周三'],
  unit: ' 分钟',
  series: [
    AetherSeries('本周', [45, 72, 58]),
    AetherSeries('上周', [30, null, 46]),
  ],
);
```

悬停、触摸拖动、← / →、Home 或 End 移动选中点。`selectedIndex` 留空时由组件维护，传值时由宿主响应 `onChanged`。点击、Enter 和空格触发 `onActivated`。默认提供数据表，`showTable: false` 可隐藏入口。

## 媒体播放

`AetherVideoPlayer` 接收宿主提供的 `video` 画面、`playing`、`position`、`duration` 和 `onPlayPause`。播放引擎、真实音轨、字幕渲染、全屏窗口与网络请求都由宿主管理。按需接入 `onSeek`、`onVolumeChanged`、`onCaptionsChanged`、`onFullscreenChanged`、`onPrevious`、`onNext` 和 `onRetry`。

- 时间轴拖动时只更新预览，松手后提交一次 `onSeek`。画面获得焦点后，空格或 K 切换播放，← / → 跳转五秒，M 静音，F 切换全屏。控件只处理宿主已经接入的动作。
- `live: true` 且 `duration: Duration.zero` 表示无回看窗口的直播。支持回看时提供窗口总长和相对窗口起点的播放位置，并接入 `onSeek`。落后超过两秒时可通过 `onGoLive` 返回直播位置。
- `AetherMediaQueue` 接受带有稳定 ID 的 `AetherItem` 列表，筛选标题和说明时保留原始选中项。[离线示例](example/lib/gallery_media.dart)用 Flutter 绘制三段无声动画。切页停止播放并保留时间，开启减少动效时显示静态画面。

## 组件画廊

在「专注计划」打开「更多 → 组件画廊」。[画廊源码](example/lib/gallery.dart) 中的九个分类使用 `AetherView` 按需切换，宽屏用可折叠侧栏，窄屏用顶部分类菜单。

1. 在「数据展示」按时长排序，翻到第二页并选中一条记录。切换表格和列表，核对页码与底部明细。
2. 「内容状态」可切换空态、错误和加载占位。重试使用本地示例数据，不发起网络请求。
3. 在「基础控件」调整进度，在「表单输入」修改草稿。切换分类后返回，输入仍保留。
4. 「导航与浮层」可以试用抽屉、弹窗、轻提示和气泡卡片。右上角「外观」可设置深色模式、圆角、容器表面与减少动效。返回专注计划时保留原来的计划与外观。

## 示例与验证

将 [example/lib](example/lib) 下的所有 Dart 文件一起复制到已配置本地依赖的 Flutter 应用。仓库中只提供 Dart 示例，不包含系统宿主工程。运行 `flutter pub get`、`flutter analyze` 和 `flutter test` 可验证源码与示例。

本轮使用 Flutter 3.50.4、Dart 3.14.4 和 `material_ui` 1.14.0，通过静态分析与 74 项测试。覆盖 320 逻辑像素窄屏、1.6 倍字体、模拟软键盘、键盘选项切换、表单重置、浮层焦点恢复、系统返回、提示计时、减少动效、万行表格按需构建、分页边界、跨分类状态保留、剪贴板失败、树状键盘操作、图表缺值与媒体时间轴。另将示例接入临时 Linux ARM64 宿主，Release 构建通过，在 Wayland 下观察到 1280 × 720 窗口和首帧提交。日志提示 AT-SPI 总线不可用、Mesa 驱动参数异常及光标主题加载问题。移动端输入法、读屏和 GPU 表现需另测。参见[跨端进度](../../docs/native-preview.md)。
