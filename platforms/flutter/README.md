# Aether UI · Flutter 开发预览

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

[示例](example/lib/main.dart) 提供完整入口，可复制到已配置本地依赖的 Flutter 应用。仓库中只提供 Dart 示例，不包含系统宿主工程。运行 `flutter pub get`、`flutter analyze` 和 `flutter test` 可验证源码与示例。设备输入法、读屏和实际 GPU 表现需另测。参见[跨端进度](../../docs/native-preview.md)。
