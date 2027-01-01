// SPDX-License-Identifier: Apache-2.0
import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

Widget host(
  Widget child, {
  double width = 480,
  double scale = 1,
  bool dark = false,
}) => MaterialApp(
  home: AetherProvider(
    theme: AetherTheme(dark: dark, containers: true),
    child: Scaffold(
      body: Center(
        child: MediaQuery(
          data: MediaQueryData(textScaler: TextScaler.linear(scale)),
          child: SizedBox(width: width, child: child),
        ),
      ),
    ),
  ),
);

Future<void> press(WidgetTester tester, LogicalKeyboardKey key) async {
  await tester.sendKeyEvent(key);
  await tester.pumpAndSettle();
}

Future<void> tap(WidgetTester tester, Finder target) async {
  await tester.tap(target);
  await tester.pumpAndSettle();
}

void main() {
  testWidgets(
    'list skips disabled entries, separates focus from selection and supports Home/End',
    (tester) async {
      final log = <String>[];
      await tester.pumpWidget(
        host(
          AetherList(
            maxHeight: 114,
            items: List.generate(
              30,
              (i) => AetherItem('$i', '选项 $i', enabled: i != 1 && i != 29),
            ),
            selected: '0',
            onSelected: log.add,
          ),
        ),
      );
      await tap(tester, find.text('选项 1'));
      expect(log, isEmpty);
      await press(tester, LogicalKeyboardKey.tab);
      await press(tester, LogicalKeyboardKey.arrowDown);
      expect(log, isEmpty);
      await press(tester, LogicalKeyboardKey.enter);
      await press(tester, LogicalKeyboardKey.end);
      expect(find.text('选项 28').hitTestable(), findsOneWidget);
      await press(tester, LogicalKeyboardKey.space);
      await press(tester, LogicalKeyboardKey.home);
      await press(tester, LogicalKeyboardKey.enter);
      expect(log, ['2', '28', '0']);
    },
  );

  testWidgets(
    'dark narrow list fits scaled text, accepts controlled changes and renders an empty slot',
    (tester) async {
      var selected = '1';
      var entries = const [
        AetherItem('1', '待处理的记录', description: '未整理', badge: '12 份', icon: '◎'),
        AetherItem('2', '另一条记录', description: '已整理', badge: '25 份', icon: '◷'),
      ];
      late StateSetter change;
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (context, update) {
              change = update;
              return AetherList(
                items: entries,
                selected: selected,
                onSelected: (id) => update(() => selected = id),
                empty: const AetherEmptyState('暂无内容'),
              );
            },
          ),
          width: 216,
          scale: 1.8,
          dark: true,
        ),
      );
      await tap(tester, find.text('另一条记录'));
      expect(selected, '2');
      change(() => entries = []);
      await tester.pumpAndSettle();
      expect(find.text('暂无内容'), findsOneWidget);
      expect(tester.takeException(), isNull);
    },
  );

  testWidgets(
    'table builds visible rows only and activates a distant row by keyboard',
    (tester) async {
      var built = 0;
      int? activated;
      await tester.pumpWidget(
        host(
          AetherTable<int>(
            maxHeight: 160,
            columns: [
              AetherColumn(
                'id',
                '编号',
                text: (i) {
                  built++;
                  return '记录 $i';
                },
              ),
            ],
            rows: List.generate(10000, (i) => i),
            onSelected: (i) => activated = i,
          ),
        ),
      );
      expect(built, lessThan(50));
      expect(find.text('记录 9999'), findsNothing);
      await tap(tester, find.text('记录 0'));
      await press(tester, LogicalKeyboardKey.end);
      await press(tester, LogicalKeyboardKey.enter);
      expect(activated, 9999);
      expect(find.text('记录 9999').hitTestable(), findsOneWidget);
      expect(built, lessThan(200));
    },
  );

  testWidgets(
    'sort requests alternate and reset on a new column, static columns stay inert',
    (tester) async {
      final data = ['Ada', 'Bo'];
      String? sort;
      var descending = false;
      final events = <String>[];
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => AetherTable<String>(
              columns: [
                AetherColumn('name', '姓名', text: (s) => s),
                AetherColumn(
                  'size',
                  '长度',
                  text: (s) => s.length.toString(),
                  numeric: true,
                ),
                AetherColumn('other', '备注', text: (s) => '无', sortable: false),
              ],
              rows: data,
              sortKey: sort,
              descending: descending,
              onSort: (id, desc) => update(() {
                events.add('$id/$desc');
                sort = id;
                descending = desc;
              }),
            ),
          ),
        ),
      );
      for (final key in ['姓名', '姓名', '长度', '备注']) {
        await tap(tester, find.text(key));
      }
      expect(events, ['name/false', 'name/true', 'size/false']);
      expect(data, ['Ada', 'Bo']);
      expect(find.byIcon(Icons.arrow_upward), findsOneWidget);
    },
  );

  testWidgets(
    'column headers scroll together with cells and stay visible during vertical navigation',
    (tester) async {
      await tester.pumpWidget(
        host(
          AetherTable<int>(
            columns: [
              AetherColumn('first', '编号', text: (i) => '编号 $i', width: 200),
              AetherColumn('last', '结果', text: (i) => '结果 $i', width: 158),
            ],
            rows: List.generate(20, (i) => i),
            maxHeight: 184,
            onSelected: (_) {},
          ),
          width: 224,
          scale: 1.6,
        ),
      );
      final top = tester.getTopLeft(find.text('结果'));
      await tap(tester, find.text('编号 0'));
      await press(tester, LogicalKeyboardKey.arrowRight);
      expect(tester.getTopLeft(find.text('结果')).dx, lessThan(top.dx));
      await tester.drag(find.byType(AetherTable<int>), const Offset(-480, 0));
      await tester.pumpAndSettle();
      await press(tester, LogicalKeyboardKey.end);
      final header = tester.getTopLeft(find.text('结果'));
      expect(header.dy, top.dy);
      expect(header.dx, closeTo(tester.getTopLeft(find.text('结果 19')).dx, .1));
      expect(find.text('结果 19').hitTestable(), findsOneWidget);
    },
  );

  testWidgets(
    'pagination caps the window and never emits on a stale page, bounds or reselection',
    (tester) async {
      int page = 8, count = 10;
      final log = <int>[];
      late StateSetter change;
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (context, update) {
              change = update;
              return AetherPagination(
                currentPage: page,
                pageCount: count,
                onSelected: (n) => update(() {
                  page = n;
                  log.add(n);
                }),
              );
            },
          ),
        ),
      );
      expect(find.byType(TextButton), findsNWidgets(5));
      expect(find.text('5'), findsNothing);
      await tap(tester, find.text('8'));
      await tap(tester, find.text('10'));
      await tap(tester, find.byTooltip('下一页'));
      change(() => count = 3);
      await tester.pumpAndSettle();
      expect(find.text('10'), findsNothing);
      await tap(tester, find.byTooltip('上一页'));
      change(() => count = 0);
      await tester.pumpAndSettle();
      expect(find.text('0 / 0'), findsOneWidget);
      await tap(tester, find.byTooltip('下一页'));
      expect(log, [10, 2]);
    },
  );

  testWidgets(
    'compact pagination supports keyboard navigation and RTL direction',
    (tester) async {
      var page = 5;
      await tester.pumpWidget(
        host(
          Directionality(
            textDirection: TextDirection.rtl,
            child: StatefulBuilder(
              builder: (_, update) => AetherPagination(
                currentPage: page,
                pageCount: 100,
                onSelected: (n) => update(() => page = n),
              ),
            ),
          ),
          width: 228,
          scale: 1.6,
        ),
      );
      expect(find.text('5 / 100'), findsOneWidget);
      await press(tester, LogicalKeyboardKey.tab);
      await press(tester, LogicalKeyboardKey.arrowLeft);
      expect(page, 6);
      await press(tester, LogicalKeyboardKey.arrowRight);
      expect(page, 5);
      await press(tester, LogicalKeyboardKey.end);
      expect(page, 100);
      await press(tester, LogicalKeyboardKey.home);
      expect(page, 1);
    },
  );

  testWidgets(
    'empty and failure states offer optional actions and allow retry from keyboard',
    (tester) async {
      var state = 0;
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => switch (state) {
              0 => AetherTable<int>(
                columns: [AetherColumn('id', '编号', text: (i) => '$i')],
                rows: const [],
                empty: AetherEmptyState(
                  '无记录',
                  description: '切换筛选条件查看其他数据',
                  action: AetherButton(
                    '加载',
                    onPressed: () => update(() => state = 1),
                  ),
                ),
              ),
              1 => AetherErrorState(
                '无法读取',
                description: '请稍后再试',
                onRetry: () => update(() => state = 2),
              ),
              _ => const AetherErrorState('已停用'),
            },
          ),
          width: 240,
          scale: 1.6,
          dark: true,
        ),
      );
      await tap(tester, find.text('加载'));
      expect(find.text('重试'), findsOneWidget);
      await press(tester, LogicalKeyboardKey.tab);
      await press(tester, LogicalKeyboardKey.enter);
      expect(find.text('已停用'), findsOneWidget);
      expect(find.text('重试'), findsNothing);
    },
  );

  testWidgets(
    'compact pager keeps keyboard control when an arrow becomes disabled',
    (tester) async {
      var page = 1;
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => AetherPagination(
              currentPage: page,
              pageCount: 12,
              onSelected: (n) => update(() => page = n),
            ),
          ),
          width: 200,
        ),
      );
      await press(tester, LogicalKeyboardKey.tab);
      await press(tester, LogicalKeyboardKey.end);
      expect(page, 12);
      await press(tester, LogicalKeyboardKey.home);
      expect(page, 1);
      await press(tester, LogicalKeyboardKey.arrowRight);
      expect(page, 2);
    },
  );

  testWidgets(
    'controlled list brings external selection into view without firing an action',
    (tester) async {
      final items = List.generate(1000, (i) => AetherItem('$i', '任务 $i'));
      var activations = 0;
      Widget list(String selected) => host(
        AetherList(
          items: items,
          selected: selected,
          maxHeight: 180,
          onSelected: (_) => activations++,
        ),
      );
      await tester.pumpWidget(list('989'));
      await tester.pumpAndSettle();
      expect(find.text('任务 989').hitTestable(), findsOneWidget);
      await tester.pumpWidget(list('8'));
      await tester.pumpAndSettle();
      expect(find.text('任务 8').hitTestable(), findsOneWidget);
      expect(activations, 0);
    },
  );
}
