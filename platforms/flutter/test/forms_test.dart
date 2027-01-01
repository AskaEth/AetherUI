// SPDX-License-Identifier: Apache-2.0
import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import '../example/lib/main.dart' show Studio;

Widget host(Widget child, {double width = 360}) => MaterialApp(
  home: Scaffold(
    body: Align(
      alignment: Alignment.topCenter,
      child: SizedBox(width: width, child: child),
    ),
  ),
);

Future<void> press(WidgetTester tester, LogicalKeyboardKey key) async {
  await tester.sendKeyEvent(key);
  await tester.pumpAndSettle();
}

Future<void> click(WidgetTester tester, String text) async {
  await tester.tap(find.text(text));
  await tester.pumpAndSettle();
}

void main() {
  testWidgets(
    'mixed checkbox cycle, disabled controls and exclusive radio choices',
    (tester) async {
      bool? checked = false;
      int? choice = 1;
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => Column(
              children: [
                AetherCheckBox(
                  '全选',
                  value: checked,
                  tristate: true,
                  onChanged: (v) => update(() => checked = v),
                ),
                const AetherCheckBox('锁定', value: true, onChanged: null),
                RadioGroup<int>(
                  groupValue: choice,
                  onChanged: (v) => update(() => choice = v),
                  child: const Column(
                    children: [
                      AetherRadioButton('甲', value: 1),
                      AetherRadioButton('乙', value: 2),
                      AetherRadioButton('丙', value: 3, enabled: false),
                    ],
                  ),
                ),
              ],
            ),
          ),
        ),
      );
      for (final value in [true, null, false]) {
        await click(tester, '全选');
        expect(checked, value);
      }
      expect(
        tester.widgetList<Checkbox>(find.byType(Checkbox)).last.onChanged,
        isNull,
      );
      await click(tester, '乙');
      expect(choice, 2);
      await click(tester, '丙');
      expect(choice, 2);
      await click(tester, '甲');
      expect(choice, 1);
    },
  );

  testWidgets(
    'wrapping a horizontal form keeps focus, validation and the draft',
    (tester) async {
      final form = GlobalKey<FormState>();
      Widget field(double width, {String? error}) => host(
        Form(
          key: form,
          child: AetherFormField(
            '详情',
            direction: Axis.horizontal,
            mandatory: true,
            hint: '帮助',
            error: error,
            child: AetherTextArea(
              '正文',
              maxLength: 5,
              validator: (v) => v!.isEmpty ? '未填写' : null,
            ),
          ),
        ),
        width: width,
      );
      await tester.pumpWidget(field(480));
      expect(
        tester.getTopLeft(find.byType(AetherTextArea)).dx,
        greaterThan(tester.getTopLeft(find.text('详情 *')).dx),
      );
      expect(form.currentState!.validate(), isFalse);
      await tester.pumpAndSettle();
      expect(find.text('未填写'), findsOneWidget);
      await tester.enterText(find.byType(EditableText), 'a\n🌙bcd');
      await tester.pumpAndSettle();
      expect(form.currentState!.validate(), isTrue);
      final editor = tester.state<EditableTextState>(find.byType(EditableText));
      expect(editor.widget.controller.text, 'a\n🌙bc');
      await tester.pumpWidget(field(260, error: '再次检查'));
      await tester.pumpAndSettle();
      expect(find.text('帮助'), findsNothing);
      expect(find.text('再次检查'), findsOneWidget);
      expect(
        tester.getTopLeft(find.byType(AetherTextArea)).dy,
        greaterThan(tester.getBottomLeft(find.text('详情 *')).dy),
      );
      expect(
        tester.state<EditableTextState>(find.byType(EditableText)),
        same(editor),
      );
      expect(editor.widget.focusNode.hasFocus, isTrue);
      expect(editor.widget.controller.text, 'a\n🌙bc');
    },
  );

  testWidgets(
    'numeric stepping, draft cancellation, commit on blur and clamping',
    (tester) async {
      double value = .1;
      final updates = <double>[];
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => AetherInputNumber(
              '间隔',
              value: value,
              min: -.5,
              max: .5,
              step: .1,
              onChanged: (v) => update(() {
                updates.add(v);
                value = v;
              }),
            ),
          ),
        ),
      );
      final input = find.byType(TextField);
      String text() => tester.widget<TextField>(input).controller!.text;
      await tester.tap(find.byTooltip('增加间隔'));
      await tester.pumpAndSettle();
      await tester.tap(input);
      await press(tester, LogicalKeyboardKey.arrowUp);
      expect(text(), '0.3');
      expect(updates, [.2, .3]);
      await press(tester, LogicalKeyboardKey.arrowDown);
      expect(text(), '0.2');
      await tester.enterText(input, '-');
      await press(tester, LogicalKeyboardKey.escape);
      expect(text(), '0.2');
      await tester.enterText(input, '-0,4');
      await tester.testTextInput.receiveAction(TextInputAction.done);
      await tester.pumpAndSettle();
      expect(updates, [.2, .3, .2, -.4]);
      await tester.enterText(input, '-8');
      await tester.pumpAndSettle();
      await tester.tapAt(const Offset(10, 400));
      await tester.pumpAndSettle();
      expect(value, -.5);
      expect(
        tester
            .widget<IconButton>(find.widgetWithIcon(IconButton, Icons.remove))
            .onPressed,
        isNull,
      );
      for (final invalid in ['', 'NaN', 'Infinity', 'abc']) {
        await tester.enterText(input, invalid);
        await tester.testTextInput.receiveAction(TextInputAction.done);
        await tester.pumpAndSettle();
        expect(text(), '-0.5');
      }
      await tester.enterText(input, '6');
      await tester.testTextInput.receiveAction(TextInputAction.done);
      await tester.pumpAndSettle();
      expect(value, .5);
      expect(updates.length, 6);
      expect(
        tester
            .widget<IconButton>(find.widgetWithIcon(IconButton, Icons.add))
            .onPressed,
        isNull,
      );
    },
  );

  testWidgets(
    'external number updates replace drafts and disabled fields cannot step',
    (tester) async {
      Widget field(double v, {bool disabled = false}) => host(
        AetherInputNumber(
          '次数',
          value: v,
          onChanged: disabled ? null : (_) => fail('unexpected callback'),
        ),
      );
      await tester.pumpWidget(field(2));
      await tester.enterText(find.byType(TextField), '33');
      await tester.pumpWidget(field(4));
      expect(find.text('4'), findsOneWidget);
      await tester.pumpWidget(field(5, disabled: true));
      await tester.pumpAndSettle();
      expect(tester.widget<TextField>(find.byType(TextField)).enabled, isFalse);
      expect(
        tester
            .widgetList<IconButton>(find.byType(IconButton))
            .every((b) => b.onPressed == null),
        isTrue,
      );
    },
  );

  testWidgets(
    'filter, skip disabled results, toggle with Enter, preserve locked IDs on Backspace',
    (tester) async {
      const original = {'a', 'lock'};
      Set<String> selected = original;
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => AetherMultiSelect(
              '标签',
              items: const [
                AetherItem('a', 'Alpha'),
                AetherItem('lock', 'Archived', enabled: false),
                AetherItem('b', 'Beta'),
              ],
              selected: selected,
              onChanged: (ids) => update(() => selected = ids),
            ),
          ),
        ),
      );
      final input = find.byType(TextField);
      await tester.tap(input);
      await tester.pumpAndSettle();
      expect(find.text('Archived'), findsNWidgets(2));
      await tester.tap(
        find.descendant(
          of: find.byType(ListView),
          matching: find.text('Archived'),
        ),
      );
      await tester.pumpAndSettle();
      expect(selected, original);
      await press(tester, LogicalKeyboardKey.arrowDown);
      await press(tester, LogicalKeyboardKey.arrowDown);
      await press(tester, LogicalKeyboardKey.enter);
      expect(selected, {'a', 'lock', 'b'});
      await press(tester, LogicalKeyboardKey.enter);
      expect(selected, original);
      await tester.enterText(input, 'beT');
      await tester.pumpAndSettle();
      expect(find.text('Beta'), findsOneWidget);
      expect(find.text('Alpha'), findsOneWidget);
      await press(tester, LogicalKeyboardKey.enter);
      expect(selected, {'a', 'lock', 'b'});
      await tester.enterText(input, 'missing');
      await tester.pumpAndSettle();
      expect(find.text('没有匹配项'), findsOneWidget);
      await press(tester, LogicalKeyboardKey.escape);
      expect(find.text('没有匹配项'), findsNothing);
      await press(tester, LogicalKeyboardKey.backspace);
      expect(selected, original);
      await press(tester, LogicalKeyboardKey.backspace);
      await press(tester, LogicalKeyboardKey.backspace);
      expect(selected, {'lock'});
      expect(original, {'a', 'lock'});
      expect(find.text('Archived'), findsOneWidget);
    },
  );

  testWidgets(
    'results scroll into view above the keyboard without moving the form',
    (tester) async {
      tester.view.viewInsets = FakeViewPadding(
        bottom: 190 * tester.view.devicePixelRatio,
      );
      addTearDown(tester.view.resetViewInsets);
      Set<String> selected = {};
      await tester.pumpWidget(
        host(
          Column(
            children: [
              const SizedBox(height: 275),
              StatefulBuilder(
                builder: (_, update) => AetherMultiSelect(
                  '城市',
                  selected: selected,
                  items: List.generate(25, (i) => AetherItem('$i', '城市 $i')),
                  onChanged: (v) => update(() => selected = v),
                ),
              ),
              const Text('后续内容'),
            ],
          ),
        ),
      );
      final pos = tester.getTopLeft(find.text('后续内容'));
      await tester.tap(find.byType(TextField));
      await tester.pumpAndSettle();
      expect(tester.getTopLeft(find.text('后续内容')), pos);
      await press(tester, LogicalKeyboardKey.arrowUp);
      expect(tester.getBottomLeft(find.text('城市 24')).dy, lessThan(275));
      await click(tester, '城市 24');
      expect(selected, {'24'});
      await tester.tapAt(const Offset(10, 150));
      await tester.pumpAndSettle();
      expect(find.text('城市 24'), findsOneWidget);
      await click(tester, '城市 24');
      expect(selected, isEmpty);
    },
  );

  testWidgets(
    'schedule validation, mixed workdays, notes and reset across pages',
    (tester) async {
      await tester.binding.setSurfaceSize(const Size(900, 1000));
      addTearDown(() => tester.binding.setSurfaceSize(null));
      await tester.pumpWidget(const MaterialApp(home: Studio()));
      await click(tester, '安排');
      expect(
        tester.widget<AetherCheckBox>(find.byType(AetherCheckBox)).value,
        isNull,
      );
      await click(tester, '全选工作日');
      expect(find.text('周二'), findsOneWidget);
      await click(tester, '全选工作日');
      expect(find.text('请至少选择一天'), findsOneWidget);
      expect(
        tester.widget<AetherButton>(find.byType(AetherButton)).onPressed,
        isNull,
      );
      await click(tester, '单次');
      expect(find.byType(AetherMultiSelect), findsNothing);
      await click(tester, '每周');
      await tester.tap(
        find.descendant(
          of: find.byType(AetherMultiSelect),
          matching: find.byType(TextField),
        ),
      );
      await tester.pumpAndSettle();
      await tester.ensureVisible(find.text('周六'));
      await tester.pumpAndSettle();
      await click(tester, '周六');
      await press(tester, LogicalKeyboardKey.escape);
      await click(tester, '全选工作日');
      await click(tester, '全选工作日');
      expect(find.text('周六'), findsOneWidget);
      await tester.tap(find.byTooltip('增加休息时长（分钟）'));
      await tester.enterText(find.byType(TextFormField), '读完\n第三章');
      await tester.pumpAndSettle();
      await click(tester, '保存安排');
      await click(tester, '概览');
      expect(find.text('周六'), findsOneWidget);
      expect(find.text('读完\n第三章'), findsOneWidget);
      expect(find.textContaining('5.5 分钟'), findsOneWidget);
      await click(tester, '更多');
      await click(tester, '重置计划');
      await click(tester, '重置');
      await click(tester, '安排');
      expect(find.text('周六'), findsNothing);
      expect(find.text('周一'), findsOneWidget);
      expect(find.text('读完\n第三章'), findsNothing);
      expect(find.text('5'), findsOneWidget);
    },
  );

  testWidgets(
    'a disabled multiselect closes its menu and retains locked chips',
    (tester) async {
      Widget field(bool enabled) => host(
        AetherMultiSelect(
          '项目',
          items: const [
            AetherItem('lock', '只读', enabled: false),
            AetherItem('todo', '待办'),
          ],
          selected: const {'lock'},
          onChanged: enabled ? (_) => fail('unexpected edit') : null,
        ),
      );
      await tester.pumpWidget(field(true));
      await tester.tap(find.byTooltip('展开选项'));
      await tester.pumpAndSettle();
      expect(find.text('待办'), findsOneWidget);
      await tester.pumpWidget(field(false));
      await tester.pumpAndSettle();
      expect(find.text('待办'), findsNothing);
      expect(
        tester.widget<InputChip>(find.byType(InputChip)).onDeleted,
        isNull,
      );
      expect(tester.widget<TextField>(find.byType(TextField)).enabled, isFalse);
      await tester.pumpWidget(field(true));
      await tester.pumpAndSettle();
      expect(find.text('待办'), findsNothing);
    },
  );

  testWidgets('dark narrow schedule supports large text and a soft keyboard', (
    tester,
  ) async {
    await tester.binding.setSurfaceSize(const Size(320, 714));
    addTearDown(() => tester.binding.setSurfaceSize(null));
    await tester.pumpWidget(
      MaterialApp(
        theme: ThemeData.dark(),
        builder: (context, child) => MediaQuery(
          data: MediaQuery.of(context)
              .copyWith(textScaler: const TextScaler.linear(1.6)),
          child: child!,
        ),
        home: const Studio(),
      ),
    );
    await click(tester, '计划');
    await click(tester, '安排');
    final field = find.descendant(
      of: find.byType(AetherMultiSelect),
      matching: find.byType(TextField),
    );
    await tester.ensureVisible(field);
    await tester.tap(field);
    await tester.pumpAndSettle();
    tester.view.viewInsets = FakeViewPadding(
      bottom: 280 * tester.view.devicePixelRatio,
    );
    addTearDown(tester.view.resetViewInsets);
    await tester.enterText(field, '二');
    await tester.pumpAndSettle();
    expect(
      tester.getBottomLeft(find.text('周二')).dy,
      lessThanOrEqualTo(714 - 280),
    );
    await click(tester, '周二');
    await press(tester, LogicalKeyboardKey.escape);
    expect(find.text('周二'), findsOneWidget);
    await tester.ensureVisible(find.byType(AetherTextArea));
    await tester.enterText(find.byType(TextFormField), '夜间阅读');
    await tester.pumpAndSettle();
    expect(find.text('夜间阅读'), findsOneWidget);
    expect(tester.takeException(), isNull);
  });

  testWidgets('stepping preserves large integers and non-aligned bounds', (
    tester,
  ) async {
    double value = 1234567890123456;
    Widget hostNumber(double max, double step) => host(
      StatefulBuilder(
        builder: (_, update) => AetherInputNumber(
          '值',
          value: value,
          max: max,
          step: step,
          onChanged: (v) => update(() => value = v),
        ),
      ),
    );
    await tester.pumpWidget(hostNumber(double.infinity, 1));
    await tester.tap(find.byTooltip('增加值'));
    await tester.pumpAndSettle();
    expect(value, 1234567890123457);
    value = .2;
    await tester.pumpWidget(hostNumber(.25, .1));
    await tester.tap(find.byTooltip('增加值'));
    await tester.pumpAndSettle();
    expect(value, .25);
    await tester.tap(find.byTooltip('减少值'));
    await tester.pumpAndSettle();
    expect(value, .15);
  });
}
