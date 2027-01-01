// SPDX-License-Identifier: Apache-2.0
import 'dart:ui' show PointerDeviceKind;

import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import 'collections_test.dart' show host, press, tap;
import 'gallery_test.dart' show openGallery;

Finder get plot => find.descendant(
  of: find.byType(AetherChart),
  matching: find.byWidgetPredicate(
    (w) => w is MouseRegion && w.cursor == SystemMouseCursors.precise,
  ),
);

void main() {
  const input = [
    AetherSeries('工作', [12, 15, null, -9]),
    AetherSeries('休息', [2, double.nan, 2]),
  ];
  testWidgets(
    'chart cursor, gaps, activation and data table agree across input methods',
    (tester) async {
      final changed = <int>[], activated = <int>[];
      await tester.pumpWidget(
        host(
          AetherChart(
            '分钟',
            series: input,
            labels: const ['甲', '乙', '丙', '丁'],
            onChanged: changed.add,
            onActivated: activated.add,
          ),
        ),
      );
      await tester.pumpAndSettle();
      expect(find.text('休息  —'), findsOneWidget);
      final box = tester.getRect(plot);
      await tester.tapAt(box.centerLeft + const Offset(67, 0));
      await tester.pumpAndSettle();
      expect(activated, [0]);
      expect(find.text('工作  12'), findsOneWidget);
      await press(tester, LogicalKeyboardKey.arrowRight);
      await press(tester, LogicalKeyboardKey.enter);
      expect(activated, [0, 1]);
      await press(tester, LogicalKeyboardKey.end);
      expect(changed.last, 3);
      await press(tester, LogicalKeyboardKey.home);
      expect(changed.last, 0);
      final mouse = await tester.createGesture(kind: PointerDeviceKind.mouse);
      await mouse.addPointer();
      await mouse.moveTo(box.centerRight - const Offset(18, 0));
      await tester.pump();
      expect(changed.last, 3);
      await mouse.removePointer();
      await tap(tester, find.text('查看数据'));
      await tap(tester, find.text('丙'));
      expect(changed.last, 2);
      expect(find.text('工作  —'), findsOneWidget);
      await tap(tester, find.text('隐藏数据'));
      expect(find.byType(AetherTable<int>), findsNothing);
    },
  );
  testWidgets(
    'all chart styles handle missing, single, negative and extreme finite samples',
    (tester) async {
      for (final kind in AetherChartKind.values) {
        for (final data in <List<num?>>[
          [null, double.nan, double.infinity],
          [3],
          [0, 0],
          [-9, -9, -9],
          [-1, null, 5],
          [-double.maxFinite, double.maxFinite],
          [double.maxFinite],
          [-double.maxFinite],
          [double.minPositive, 0],
        ]) {
          await tester.pumpWidget(
            host(
              Column(
                children: [
                  AetherChart(
                    '测试',
                    kind: kind,
                    series: [AetherSeries('值', data)],
                    height: 134,
                  ),
                  AetherSparkline(data, kind: kind),
                ],
              ),
              width: 240,
              scale: 1.6,
              dark: true,
            ),
          );
          await tester.pumpAndSettle();
          expect(tester.takeException(), isNull);
          expect(
            find.byType(AetherEmptyState),
            data.first == null ? findsOneWidget : findsNothing,
          );
        }
      }
    },
  );
  testWidgets(
    'controlled chart reports a proposed index, handles horizontal drag and clamps after filtering',
    (tester) async {
      final log = <int>[];
      await tester.pumpWidget(
        host(
          AetherChart(
            '图',
            series: input,
            selectedIndex: 99,
            onChanged: log.add,
          ),
        ),
      );
      await tester.pumpAndSettle();
      expect(find.text('工作  -9'), findsOneWidget);
      await tester.dragFrom(tester.getCenter(plot), const Offset(-150, 0));
      await tester.pumpAndSettle();
      expect(log.last, 0);
      expect(find.text('工作  -9'), findsOneWidget);
      await tester.pumpWidget(
        host(
          const AetherChart(
            '图',
            series: [
              AetherSeries('工作', [4]),
            ],
            selectedIndex: 99,
          ),
        ),
      );
      await tester.pumpAndSettle();
      expect(find.text('工作  4'), findsOneWidget);
    },
  );
  testWidgets(
    'reduced motion paints a chart directly and sparkline announces its range',
    (tester) async {
      await tester.pumpWidget(
        const MaterialApp(
          home: AetherProvider(
            theme: AetherTheme(reducedMotion: true),
            child: Scaffold(
              body: Column(
                children: [
                  AetherChart('图', series: input, showTable: false),
                  AetherSparkline([2, 7, 3], label: '变化'),
                ],
              ),
            ),
          ),
        ),
      );
      await tester.pump();
      expect(tester.binding.hasScheduledFrame, isFalse);
      expect(find.text('查看数据'), findsNothing);
      expect(
        tester
            .getSemantics(find.byType(AetherSparkline))
            .getSemanticsData()
            .value,
        contains('最高 7'),
      );
    },
  );
  testWidgets('gallery changes chart style without losing the selected day', (
    tester,
  ) async {
    await openGallery(tester, width: 320, scale: 1.5);
    await tap(tester, find.byType(AetherSelect));
    await tap(tester, find.text('图表趋势'));
    await tester.tapAt(tester.getRect(plot).centerRight - const Offset(5, 0));
    await tester.pumpAndSettle();
    await tester.ensureVisible(find.text('柱状'));
    await tap(tester, find.text('柱状'));
    expect(
      tester.widget<AetherChart>(find.byType(AetherChart)).kind,
      AetherChartKind.bar,
    );
    expect(find.text('周日专注时长'), findsOneWidget);
    await tester.pumpWidget(const SizedBox.shrink());
  });
}
