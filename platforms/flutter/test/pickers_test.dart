// SPDX-License-Identifier: Apache-2.0
import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import 'collections_test.dart' show tap, press, host;
import 'gallery_test.dart' show openGallery;

void main() {
  testWidgets(
    'calendar clamps stale values, strips the time and leaves cancellation untouched',
    (tester) async {
      final values = <DateTime>[];
      await tester.pumpWidget(
        host(
          AetherDatePicker(
            '开始',
            value: DateTime(2020, 1, 2, 8),
            firstDate: DateTime(2024, 2, 29, 16),
            lastDate: DateTime(2024, 3, 2),
            onChanged: values.add,
          ),
        ),
      );
      await tap(tester, find.text('2020-01-02'));
      await tap(tester, find.text('取消'));
      expect(values, isEmpty);
      await tap(tester, find.text('开始'));
      await tap(tester, find.text('确定'));
      expect(values, [DateTime(2024, 2, 29)]);
    },
  );
  testWidgets(
    'time validation uses seconds and steps relative to the minimum',
    (tester) async {
      final values = <int>[];
      await tester.pumpWidget(
        host(
          AetherTimePicker(
            '起点',
            value: 3,
            minimum: 3,
            maximum: 80,
            step: 15,
            onChanged: values.add,
          ),
        ),
      );
      await tap(tester, find.text('起点'));
      final field = find.byType(TextField);
      for (final bad in [
        '00:00:15',
        '00:00:89',
        '00:01:33',
        '99:20:00',
        'xx',
      ]) {
        await tester.enterText(field, bad);
        await tester.pumpAndSettle();
        expect(
          tester.widget<AetherButton>(find.byType(AetherButton)).onPressed,
          isNull,
        );
      }
      await tester.enterText(field, '00:00:48');
      await press(tester, LogicalKeyboardKey.arrowUp);
      expect(find.text('00:01:03'), findsOneWidget);
      await tap(tester, find.byTooltip('增加时间'));
      await tap(tester, find.text('确定'));
      expect(values, [78]);
    },
  );
  testWidgets(
    'picker accepts opaque and alpha hex, blocks invalid input and discards edits on cancel',
    (tester) async {
      final colors = <int>[];
      await tester.pumpWidget(
        host(
          AetherColorPicker(
            '标记',
            value: const Color(0xff00aacc),
            onChanged: (c) => colors.add(c.toARGB32()),
          ),
        ),
      );
      await tap(tester, find.text('标记'));
      await tester.enterText(find.byType(TextField), '#abcdef');
      await tester.pumpAndSettle();
      await tap(tester, find.text('取消'));
      expect(colors, isEmpty);
      for (final hex in ['#abcdef', '804422ff']) {
        await tap(tester, find.text('标记'));
        await tester.enterText(find.byType(TextField), 'ZZZZZZ');
        await tester.pumpAndSettle();
        expect(
          tester.widget<AetherButton>(find.byType(AetherButton)).onPressed,
          isNull,
        );
        await tester.enterText(find.byType(TextField), hex);
        await tester.pumpAndSettle();
        await tap(tester, find.text('确定'));
      }
      expect(colors, [0xffabcdef, 0x804422ff]);
    },
  );
  testWidgets(
    'recorder skips bare modifiers, captures chords, cancels and clears',
    (tester) async {
      final values = <SingleActivator?>[];
      await tester.pumpWidget(
        host(AetherKeySequenceEdit('录制', value: null, onChanged: values.add)),
      );
      await tap(tester, find.text('录制'));
      await tester.sendKeyDownEvent(LogicalKeyboardKey.controlLeft);
      expect(values, isEmpty);
      await press(tester, LogicalKeyboardKey.keyK);
      await tester.sendKeyUpEvent(LogicalKeyboardKey.controlLeft);
      expect(values.single!.control, isTrue);
      expect(values.single!.trigger, LogicalKeyboardKey.keyK);
      await tap(tester, find.text('录制'));
      await press(tester, LogicalKeyboardKey.escape);
      expect(values.length, 1);
      await tap(tester, find.text('录制'));
      await press(tester, LogicalKeyboardKey.backspace);
      expect(values.last, isNull);
    },
  );
  testWidgets(
    'combo selection is controlled, ignores disabled items and restores on escape',
    (tester) async {
      String id = 'a';
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => AetherComboBox(
              '地点',
              items: const [
                AetherItem('a', '车间'),
                AetherItem('b', '图书馆'),
                AetherItem('c', '图册', enabled: false),
              ],
              selected: id,
              onSelected: (v) => update(() => id = v),
            ),
          ),
        ),
      );
      await tap(tester, find.text('地点 · 车间'));
      await tester.enterText(find.byType(TextField), '图');
      await press(tester, LogicalKeyboardKey.escape);
      expect(id, 'a');
      await tap(tester, find.text('地点 · 车间'));
      await tester.enterText(find.byType(TextField), '图');
      await tester.pumpAndSettle();
      expect(find.text('图册'), findsNothing);
      await press(tester, LogicalKeyboardKey.enter);
      expect(id, 'b');
      expect(find.text('地点 · 图书馆'), findsOneWidget);
    },
  );
  testWidgets('gallery pickers fit narrow dark surfaces with large text', (
    tester,
  ) async {
    await openGallery(tester, width: 320, scale: 1.6);
    await tap(tester, find.byType(AetherSelect));
    await tap(tester, find.text('高级输入'));
    await tap(tester, find.text('外观'));
    await tap(tester, find.text('深色模式'));
    await tap(tester, find.text('开始时间'));
    await tap(tester, find.text('取消'));
    await tap(tester, find.text('任务标记'));
    await tester.binding.handlePopRoute();
    await tester.pumpAndSettle();
    expect(tester.takeException(), isNull);
  });
}
