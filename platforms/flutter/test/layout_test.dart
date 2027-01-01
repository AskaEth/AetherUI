// SPDX-License-Identifier: Apache-2.0
import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/gestures.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import 'collections_test.dart' show host, press;
import 'gallery_test.dart' show openGallery, tap;

void main() {
  testWidgets(
    'split handle clamps keyboard and pointer changes to the two minimums',
    (tester) async {
      double ratio = .5;
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => SizedBox(
              height: 150,
              child: AetherSplitView(
                fraction: ratio,
                onChanged: (v) => update(() => ratio = v),
                minimumFirst: 100,
                minimumSecond: 50,
                first: const Text('first'),
                second: const Text('second'),
              ),
            ),
          ),
          width: 428,
        ),
      );
      final handle = find.bySemanticsLabel('调整分栏');
      await press(tester, LogicalKeyboardKey.tab);
      await press(tester, LogicalKeyboardKey.home);
      expect(ratio, .25);
      await press(tester, LogicalKeyboardKey.arrowRight);
      expect(ratio, .30);
      await press(tester, LogicalKeyboardKey.end);
      expect(ratio, .875);
      await tester.drag(handle, const Offset(-390, 0));
      await tester.pumpAndSettle();
      expect(ratio, .25);
      await tester.tap(handle);
      await tester.pump(const Duration(milliseconds: 70));
      await tester.tap(handle);
      await tester.pumpAndSettle();
      expect(ratio, .5);
    },
  );
  testWidgets(
    'split mirrors horizontal controls in RTL and handles unachievable minimums',
    (tester) async {
      final changes = <double>[];
      Widget split(Axis axis, double width) => host(
        Directionality(
          textDirection: TextDirection.rtl,
          child: SizedBox(
            height: 300,
            child: AetherSplitView(
              fraction: .5,
              onChanged: changes.add,
              direction: axis,
              minimumFirst: 120,
              minimumSecond: 60,
              first: const Text('first'),
              second: const Text('second'),
            ),
          ),
        ),
        width: width,
      );
      await tester.pumpWidget(split(Axis.horizontal, 400));
      await press(tester, LogicalKeyboardKey.tab);
      await press(tester, LogicalKeyboardKey.arrowRight);
      expect(changes.single, .45);
      await tester.pumpWidget(split(Axis.vertical, 400));
      await press(tester, LogicalKeyboardKey.arrowDown);
      expect(changes.last, .55);
      await tester.pumpWidget(split(Axis.horizontal, 118));
      expect(tester.getSize(find.text('first')).width, 60);
      expect(tester.getSize(find.text('second')).width, 30);
      expect(changes.length, 2);
    },
  );
  const actions = [
    AetherItem('save', '保存'),
    AetherItem('export', '导出', enabled: false),
  ];
  testWidgets('menu bar exposes only enabled actions', (tester) async {
    final log = <String>[];
    await tester.pumpWidget(
      host(
        AetherMenuBar(
          menus: [AetherMenu('文件', items: actions, onSelected: log.add)],
        ),
      ),
    );
    await tap(tester, find.text('文件'));
    await tap(tester, find.text('导出'));
    expect(log, isEmpty);
    await tap(tester, find.text('保存'));
    expect(log, ['save']);
    expect(find.text('导出'), findsNothing);
  });
  testWidgets(
    'context menu supports keyboard, cancel, secondary click and long press',
    (tester) async {
      final log = <String>[];
      await tester.pumpWidget(
        host(
          AetherContextMenu(
            items: actions,
            onSelected: log.add,
            child: const Text('笔记'),
          ),
        ),
      );
      await press(tester, LogicalKeyboardKey.tab);
      await tester.sendKeyDownEvent(LogicalKeyboardKey.shiftLeft);
      await press(tester, LogicalKeyboardKey.f10);
      await tester.sendKeyUpEvent(LogicalKeyboardKey.shiftLeft);
      expect(find.text('保存'), findsOneWidget);
      await press(tester, LogicalKeyboardKey.escape);
      expect(log, isEmpty);
      await tester.tap(
        find.text('笔记'),
        buttons: kSecondaryMouseButton,
        kind: PointerDeviceKind.mouse,
      );
      await tester.pumpAndSettle();
      await tap(tester, find.text('保存'));
      await tester.longPress(find.text('笔记'));
      await tester.pumpAndSettle();
      await tap(tester, find.text('保存'));
      expect(log, ['save', 'save']);
    },
  );
  testWidgets('actions and switches wrap and accept disabled values', (
    tester,
  ) async {
    await tester.pumpWidget(
      host(
        const Column(
          children: [
            AetherSwitchGroup(
              children: [
                AetherSwitch('第一个选项', value: true, onChanged: null),
                AetherSwitch('第二个选项', value: false, onChanged: null),
              ],
            ),
            AetherActionGroup(
              direction: Axis.vertical,
              children: [Text('确定'), Text('取消')],
            ),
            AetherStatusBar('同步完成', detail: '归档于二〇二七年一月'),
          ],
        ),
        width: 210,
        scale: 1.6,
        dark: true,
      ),
    );
    expect(
      tester.getTopLeft(find.text('第二个选项')).dy,
      greaterThan(tester.getTopLeft(find.text('第一个选项')).dy),
    );
    expect(tester.takeException(), isNull);
  });
  testWidgets(
    'layout gallery retains the split direction across category changes',
    (tester) async {
      await openGallery(tester, width: 320, scale: 1.6);
      await tap(tester, find.byType(AetherSelect));
      await tap(tester, find.text('桌面布局'));
      await tap(tester, find.text('上下分栏'));
      await tap(tester, find.byType(AetherSelect));
      await tap(tester, find.text('数据展示'));
      await tap(tester, find.byType(AetherSelect));
      await tap(tester, find.text('桌面布局'));
      expect(
        tester.widget<AetherSplitView>(find.byType(AetherSplitView)).direction,
        Axis.vertical,
      );
      await tap(tester, find.text('还原布局'));
      expect(
        tester.widget<AetherSplitView>(find.byType(AetherSplitView)).direction,
        Axis.horizontal,
      );
      expect(tester.takeException(), isNull);
    },
  );
}
