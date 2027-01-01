// SPDX-License-Identifier: Apache-2.0
import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import '../example/lib/gallery.dart';
import '../example/lib/main.dart' show Studio;

Future<void> tap(WidgetTester tester, Finder target) async {
  await tester.ensureVisible(target);
  await tester.tap(target);
  await tester.pumpAndSettle();
}

Future<void> openGallery(
  WidgetTester tester, {
  double width = 856,
  double scale = 1,
}) async {
  await tester.binding.setSurfaceSize(Size(width, 820));
  addTearDown(() => tester.binding.setSurfaceSize(null));
  await tester.pumpWidget(
    MaterialApp(
      builder: (context, child) => MediaQuery(
        data: MediaQuery.of(context)
            .copyWith(textScaler: TextScaler.linear(scale)),
        child: child!,
      ),
      home: const ComponentGallery(theme: AetherTheme(containers: true)),
    ),
  );
  await tester.pumpAndSettle();
}

void main() {
  testWidgets(
    'planner opens a gallery and keeps its draft and appearance on return',
    (tester) async {
      await tester.pumpWidget(const MaterialApp(home: Studio()));
      await tester.enterText(find.byType(TextFormField), '写一份计划');
      await tap(tester, find.text('更多'));
      await tap(tester, find.text('组件画廊'));
      expect(find.text('专注记录'), findsOneWidget);
      await tap(tester, find.text('外观'));
      await tap(tester, find.text('深色模式'));
      expect(AetherTheme.of(tester.element(find.text('专注记录'))).dark, isTrue);
      await tap(tester, find.byTooltip('返回专注计划'));
      expect(find.text('写一份计划'), findsOneWidget);
      expect(AetherTheme.of(tester.element(find.text('专注计划'))).dark, isFalse);
    },
  );

  testWidgets(
    'records sort before paging and preserve the chosen row across presentations',
    (tester) async {
      await openGallery(tester);
      expect(find.text('06/12 16:00  ·  45 分钟'), findsOneWidget);
      await tap(tester, find.byTooltip('下一页'));
      expect(find.text('06/11 08:00  ·  25 分钟'), findsOneWidget);
      await tap(tester, find.text('时长'));
      expect(find.text('15 分'), findsNWidgets(5));
      expect(find.text('06/12 10:30  ·  15 分钟'), findsOneWidget);
      await tap(tester, find.text('时长'));
      expect(find.text('45 分'), findsNWidgets(5));
      await tap(tester, find.byTooltip('下一页'));
      await tap(tester, find.text('06/12 08:00'));
      await tap(tester, find.text('列表'));
      expect(find.text('06/12 08:00  ·  25 分钟'), findsOneWidget);
      expect(
        tester.widget<AetherList>(find.byType(AetherList)).selected,
        '06/12 08:00',
      );
      await tap(tester, find.text('基础控件'));
      expect(find.byType(AetherList), findsNothing);
      await tap(tester, find.text('数据展示'));
      expect(
        tester
            .widget<AetherPagination>(find.byType(AetherPagination))
            .currentPage,
        2,
      );
      expect(
        tester.widget<AetherList>(find.byType(AetherList)).selected,
        '06/12 08:00',
      );
    },
  );

  testWidgets(
    'category changes preserve draft, radius and container settings across breakpoints',
    (tester) async {
      await openGallery(tester);
      await tap(tester, find.text('表单输入'));
      await tester.enterText(find.byType(TextFormField).first, '自定义草稿');
      for (final option in ['直角', '容器表面']) {
        await tap(tester, find.text('外观'));
        await tap(tester, find.text(option));
      }
      await tap(tester, find.text('导航与浮层'));
      await tap(tester, find.text('打开抽屉'));
      expect(find.text('当前记录'), findsOneWidget);
      await tester.binding.handlePopRoute();
      await tester.pumpAndSettle();
      await tester.binding.setSurfaceSize(const Size(320, 640));
      await tester.pumpAndSettle();
      await tap(tester, find.byType(AetherSelect));
      await tap(tester, find.text('表单输入'));
      expect(find.text('自定义草稿'), findsOneWidget);
      final theme = AetherTheme.of(tester.element(find.text('编辑任务')));
      expect(theme.radius, AetherRadius.none);
      expect(theme.containers, isFalse);
      expect(tester.takeException(), isNull);
    },
  );

  testWidgets(
    'narrow gallery handles enlarged text, empty, loading and retry states',
    (tester) async {
      await openGallery(tester, width: 320, scale: 1.6);
      await tap(tester, find.text('列表'));
      await tap(tester, find.byTooltip('下一页'));
      expect(find.text('2 / 4'), findsOneWidget);
      await tap(tester, find.byType(AetherSelect));
      await tap(tester, find.text('内容状态'));
      expect(find.byType(AetherEmptyState), findsOneWidget);
      await tap(tester, find.text('外观'));
      await tap(tester, find.text('减少动效'));
      await tap(tester, find.text('加载'));
      expect(find.byType(AetherSpinner), findsOneWidget);
      await tap(tester, find.text('错误'));
      await tap(tester, find.text('重试'));
      expect(find.text('已恢复专注记录'), findsOneWidget);
      expect(find.text('2 / 4'), findsOneWidget);
      expect(tester.takeException(), isNull);
      await tester.pumpWidget(const SizedBox.shrink());
    },
  );

  testWidgets(
    'sorting a scrolled table keeps focus and the chosen column in view',
    (tester) async {
      await openGallery(tester, width: 320);
      final header = find.text('完成度');
      await tester.ensureVisible(header);
      await tester.pumpAndSettle();
      final node = Focus.of(tester.element(header));
      node.requestFocus();
      await tester.pumpAndSettle();
      final x = tester.getCenter(header).dx;
      expect(header.hitTestable(), findsOneWidget);
      await tester.sendKeyEvent(LogicalKeyboardKey.enter);
      await tester.pumpAndSettle();
      expect(tester.getCenter(header).dx, closeTo(x, 1));
      expect(Focus.of(tester.element(header)).hasFocus, isTrue);
      expect(find.text('完成 40%'), findsOneWidget);
    },
  );
}
