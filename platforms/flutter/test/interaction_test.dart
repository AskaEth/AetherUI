// SPDX-License-Identifier: Apache-2.0
import 'package:aether_ui/aether_ui.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import '../example/lib/main.dart' show Studio;

void main() {
  testWidgets('keep one page mounted and skip superseded destinations', (
    tester,
  ) async {
    final built = <String>{};
    Widget host(String page, {bool reduced = false}) => MaterialApp(
      home: AetherProvider(
        theme: AetherTheme(reducedMotion: reduced),
        child: AetherView<String>(
          page: page,
          builder: (_, id) {
            built.add(id);
            return Text(id);
          },
        ),
      ),
    );
    await tester.pumpWidget(host('a'));
    await tester.pumpWidget(host('b'));
    await tester.pump(const Duration(milliseconds: 80));
    expect(find.text('a'), findsOneWidget);
    expect(built, {'a'});
    await tester.pumpWidget(host('c'));
    await tester.pump(const Duration(milliseconds: 70));
    await tester.pump();
    expect(find.text('c'), findsOneWidget);
    expect(find.text('a'), findsNothing);
    expect(built, {'a', 'c'});
    await tester.pumpAndSettle();
    await tester.pumpWidget(host('b'));
    await tester.pump(const Duration(milliseconds: 60));
    await tester.pumpWidget(host('c'));
    await tester.pumpAndSettle();
    expect(built, {'a', 'c'});
    await tester.pumpWidget(host('d'));
    await tester.pumpWidget(host('e', reduced: true));
    expect(find.text('e'), findsOneWidget);
    await tester.pumpWidget(host('f', reduced: true));
    expect(find.text('f'), findsOneWidget);
    await tester.pumpAndSettle();
    expect(built, {'a', 'c', 'e', 'f'});
  });

  testWidgets(
    'sidebar animates, retains custom fields and can hide the toggle',
    (tester) async {
      bool collapsed = false;
      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: StatefulBuilder(
              builder: (context, setState) => AetherSidebar(
                '工具',
                items: const [AetherItem('a', '👩🏽‍💻 编程')],
                selected: 'a',
                onSelected: (_) {},
                collapsed: collapsed,
                onCollapsedChanged: (v) => setState(() => collapsed = v),
                fields: const TextField(),
              ),
            ),
          ),
        ),
      );
      double width() => tester.getSize(find.byType(AetherSidebar)).width;
      expect(width(), 212);
      await tester.enterText(find.byType(TextField), '保持内容');
      await tester.tap(find.byTooltip('折叠侧栏'));
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 110));
      expect(width(), inExclusiveRange(64, 212));
      await tester.pumpAndSettle();
      expect(width(), 64);
      expect(find.text('保持内容'), findsNothing);
      expect(find.text('👩🏽‍💻'), findsOneWidget);
      await tester.tap(find.byTooltip('展开侧栏'));
      await tester.pumpAndSettle();
      expect(find.text('保持内容'), findsOneWidget);
      await tester.pumpWidget(
        MaterialApp(
          home: Scaffold(
            body: AetherSidebar(
              '工具',
              items: const [],
              selected: '',
              onSelected: (_) {},
              fields: const Text('自定义内容'),
            ),
          ),
        ),
      );
      expect(find.byTooltip('折叠侧栏'), findsNothing);
      expect(find.text('自定义内容'), findsOneWidget);
    },
  );

  testWidgets(
    'switch pages on narrow screens without losing draft or appearance',
    (tester) async {
      await tester.binding.setSurfaceSize(const Size(320, 720));
      addTearDown(() => tester.binding.setSurfaceSize(null));
      await tester.pumpWidget(const MaterialApp(home: Studio()));
      await tester.enterText(find.byType(TextFormField), '验证切换');
      await tester.tap(find.text('柔和'));
      await tester.tap(find.text('容器表面'));
      await tester.pumpAndSettle();
      await tester.tap(find.text('25 分钟'));
      await tester.pumpAndSettle();
      expect(find.byIcon(Icons.check), findsOneWidget);
      await tester.tap(find.text('45 分钟'));
      await tester.pumpAndSettle();
      for (final label in ['计划', '概览', '概览', '计划']) {
        await tester.tap(find.text(label));
        await tester.pumpAndSettle();
      }
      expect(find.text('专注计划'), findsOneWidget);
      expect(find.text('45 分钟'), findsOneWidget);
      expect(find.text('验证切换'), findsOneWidget);
      final theme = AetherTheme.of(tester.element(find.byType(AetherCard)));
      expect(theme.controlRadius, 6);
      expect(theme.containers, isFalse);
    },
  );

  testWidgets('disabled command stays inert, close a custom dialog', (
    tester,
  ) async {
    await tester.pumpWidget(const MaterialApp(home: Studio()));
    await tester.tap(find.text('更多'));
    await tester.pumpAndSettle();
    await tester.tap(find.text('导出'), warnIfMissed: false);
    await tester.pumpAndSettle();
    expect(find.text('使用说明'), findsOneWidget);
    await tester.tap(find.text('使用说明'));
    await tester.pumpAndSettle();
    expect(find.byType(AlertDialog), findsOneWidget);
    await tester.tap(find.text('关闭'));
    await tester.pumpAndSettle();
    expect(find.byType(AlertDialog), findsNothing);
  });

  testWidgets(
    'only explicit confirmation resets the plan, including from the summary',
    (tester) async {
      await tester.pumpWidget(const MaterialApp(home: Studio()));
      await tester.tap(find.text('直角'));
      await tester.tap(find.text('概览'));
      await tester.pumpAndSettle();
      for (final action in ['取消', '返回', '重置']) {
        expect(find.text('晨间阅读'), findsOneWidget);
        await tester.tap(find.text('更多'));
        await tester.pumpAndSettle();
        await tester.tap(find.text('重置计划'));
        await tester.pumpAndSettle();
        if (action == '返回') {
          await tester.binding.handlePopRoute();
        } else {
          await tester.tap(find.text(action));
        }
        await tester.pumpAndSettle();
      }
      expect(find.text('请输入任务'), findsOneWidget);
      expect(find.text('已完成 0%'), findsOneWidget);
      expect(
        AetherTheme.of(tester.element(find.byType(AetherCard))).radius,
        AetherRadius.none,
      );
    },
  );
}
