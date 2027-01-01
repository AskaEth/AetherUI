// SPDX-License-Identifier: Apache-2.0
import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import 'collections_test.dart' show host, press, tap;
import 'gallery_test.dart' show openGallery;

void main() {
  testWidgets(
    'breadcrumb keeps current visible and only activates enabled ancestors',
    (tester) async {
      final calls = <String>[];
      await tester.pumpWidget(
        host(
          AetherBreadcrumb(
            items: const [
              AetherItem('root', '根目录'),
              AetherItem('old', '归档资料', enabled: false),
              AetherItem('now', '当前记录'),
            ],
            onSelected: calls.add,
          ),
          width: 205,
          scale: 1.5,
        ),
      );
      expect(find.text('当前记录').hitTestable(), findsOneWidget);
      await tap(tester, find.text('当前记录'));
      for (final text in ['归档资料', '根目录']) {
        await tester.ensureVisible(find.text(text));
        await tester.pumpAndSettle();
        await tap(tester, find.text(text));
      }
      expect(calls, ['root']);
    },
  );
  testWidgets('toolbar wraps actions and supports vertical layout', (
    tester,
  ) async {
    for (final direction in Axis.values) {
      await tester.pumpWidget(
        host(
          AetherToolBar(
            direction: direction,
            children: const [
              SizedBox(width: 120, height: 50, child: Text('打开')),
              SizedBox(width: 120, height: 50, child: Text('保存')),
            ],
          ),
          width: 206,
        ),
      );
      expect(
        tester.getTopLeft(find.text('保存')).dy,
        greaterThan(tester.getTopLeft(find.text('打开')).dy),
      );
    }
  });
  testWidgets(
    'accordion keyboard skips disabled headings and preserves the draft',
    (tester) async {
      String? active;
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => AetherAccordion(
              sections: const [
                AetherSection('one', '编辑', child: AetherTextField('任务')),
                AetherSection('off', '不可用', enabled: false, child: Text('禁用')),
                AetherSection('two', '详情', child: Text('说明')),
              ],
              expanded: active,
              onChanged: (id) => update(() => active = id),
            ),
          ),
        ),
      );
      await press(tester, LogicalKeyboardKey.tab);
      await press(tester, LogicalKeyboardKey.arrowDown);
      await press(tester, LogicalKeyboardKey.enter);
      expect(active, 'two');
      await press(tester, LogicalKeyboardKey.home);
      await press(tester, LogicalKeyboardKey.space);
      expect(active, 'one');
      await tester.enterText(find.byType(TextFormField), '出发');
      await tap(tester, find.text('详情'));
      expect(find.text('出发').hitTestable(), findsNothing);
      await tap(tester, find.text('编辑'));
      expect(find.text('出发').hitTestable(), findsOneWidget);
    },
  );
  testWidgets(
    'tree handles nested expansion, disabled siblings and retained descendants',
    (tester) async {
      Set<String> expanded = {};
      String? selected;
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => AetherTreeView(
              nodes: const [
                AetherTreeNode(
                  'root',
                  '根',
                  children: [
                    AetherTreeNode('off', '禁用', enabled: false),
                    AetherTreeNode(
                      'branch',
                      '分组',
                      children: [AetherTreeNode('leaf', '项目')],
                    ),
                  ],
                ),
              ],
              expanded: expanded,
              onExpandedChanged: (v) => update(() => expanded = v),
              selected: selected,
              onSelected: (v) => update(() => selected = v),
            ),
          ),
        ),
      );
      await press(tester, LogicalKeyboardKey.tab);
      for (var i = 0; i < 3; i++) {
        await press(tester, LogicalKeyboardKey.arrowRight);
      }
      expect(expanded, {'root', 'branch'});
      await press(tester, LogicalKeyboardKey.arrowRight);
      await press(tester, LogicalKeyboardKey.enter);
      expect(selected, 'leaf');
      await tap(tester, find.text('根'));
      expect(find.text('项目'), findsNothing);
      expect(expanded, {'branch'});
      await tap(tester, find.text('根'));
      expect(find.text('项目'), findsOneWidget);
      await tap(tester, find.text('禁用'));
      expect(selected, 'root');
    },
  );
  testWidgets(
    'tree cursor stays on collapsed group even when the selected leaf disappears',
    (tester) async {
      Set<String> expanded = {'a', 'b'};
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => AetherTreeView(
              nodes: const [
                AetherTreeNode(
                  'a',
                  '根',
                  children: [
                    AetherTreeNode(
                      'b',
                      '分组',
                      children: [AetherTreeNode('c', '记录')],
                    ),
                  ],
                ),
              ],
              selected: 'c',
              expanded: expanded,
              onExpandedChanged: (v) => update(() => expanded = v),
            ),
          ),
        ),
      );
      await press(tester, LogicalKeyboardKey.tab);
      await press(tester, LogicalKeyboardKey.arrowLeft);
      await press(tester, LogicalKeyboardKey.arrowLeft);
      expect(expanded, {'a'});
      await press(tester, LogicalKeyboardKey.arrowRight);
      expect(expanded, {'a', 'b'});
    },
  );
  testWidgets(
    'palette filters multiple terms, skips disabled commands and restores focus',
    (tester) async {
      String? choice;
      final node = FocusNode();
      addTearDown(node.dispose);
      await tester.pumpWidget(
        host(
          Builder(
            builder: (context) => TextButton(
              autofocus: true,
              focusNode: node,
              onPressed: () async {
                choice = await showAetherCommandPalette(
                  context,
                  commands: const [
                    AetherItem('show', '显示记录', description: 'Table'),
                    AetherItem('edit', '编辑记录', description: 'Table'),
                    AetherItem('disabled', '删除记录', enabled: false),
                  ],
                );
              },
              child: const Text('查找'),
            ),
          ),
          width: 260,
        ),
      );
      await tester.pumpAndSettle();
      await press(tester, LogicalKeyboardKey.enter);
      expect(find.text('删除记录'), findsNothing);
      await tester.enterText(find.byType(TextField), 'xxx');
      await tester.pumpAndSettle();
      expect(find.text('没有匹配的命令'), findsOneWidget);
      await tester.enterText(find.byType(TextField), '记录 taBLE');
      await tester.pumpAndSettle();
      await press(tester, LogicalKeyboardKey.arrowUp);
      await press(tester, LogicalKeyboardKey.enter);
      expect(choice, 'edit');
      expect(node.hasFocus, isTrue);
      await press(tester, LogicalKeyboardKey.enter);
      await press(tester, LogicalKeyboardKey.escape);
      expect(choice, isNull);
    },
  );
  testWidgets(
    'gallery commands navigate and clear their modal on a narrow window',
    (tester) async {
      await openGallery(tester, width: 320, scale: 1.6);
      await tap(tester, find.byType(AetherSelect));
      await tap(tester, find.text('结构导航'));
      await tap(tester, find.text('搜索命令'));
      await tester.enterText(find.byType(TextField), '数据展示');
      await tester.pumpAndSettle();
      await press(tester, LogicalKeyboardKey.enter);
      expect(find.text('专注记录'), findsOneWidget);
      expect(tester.takeException(), isNull);
    },
  );
}
