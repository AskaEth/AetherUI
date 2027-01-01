# Aether UI · Flutter 开发预览

当前提供 22 个组件。[查看专注安排的宽屏与窄屏截图](https://askaeth.github.io/AetherUI/studio/#flutter)。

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

## 示例与验证

[示例](example/lib/main.dart) 提供完整入口，可复制到已配置本地依赖的 Flutter 应用。仓库中只提供 Dart 示例，不包含系统宿主工程。运行 `flutter pub get`、`flutter analyze` 和 `flutter test` 可验证源码与示例。

本轮使用 Flutter 3.50.4、Dart 3.14.4 和 `material_ui` 1.14.0，通过静态分析与 21 项测试。覆盖 320 逻辑像素窄屏、1.6 倍字体、模拟软键盘、键盘选项切换及表单重置。另将示例接入临时 Linux ARM64 宿主，Release 构建通过，在 Wayland 下观察到 1280 × 720 窗口和首帧提交。日志提示 AT-SPI 总线不可用、Mesa 驱动参数异常及光标主题加载问题。移动端输入法、读屏和 GPU 表现需另测。参见[跨端进度](../../docs/native-preview.md)。
