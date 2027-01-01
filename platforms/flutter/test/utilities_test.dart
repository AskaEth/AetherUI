// SPDX-License-Identifier: Apache-2.0
import 'dart:async';

import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import 'collections_test.dart' show host, press;
import 'gallery_test.dart' show openGallery, tap;

void main() {
  testWidgets(
    'paths trim input, validate, edit via enter and remove without mutating the caller',
    (tester) async {
      List<String> paths = const [];
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => AetherPathListEditor(
              items: paths,
              onChanged: (v) => update(() => paths = v),
            ),
          ),
        ),
      );
      final field = find.byType(TextField);
      expect(find.text('暂无路径'), findsOneWidget);
      await tap(tester, find.text('添加'));
      expect(find.text('路径不能为空'), findsOneWidget);
      await tester.enterText(field, ' Notes/中文  ');
      await tap(tester, find.text('添加'));
      expect(paths, ['Notes/中文']);
      expect(() => paths.add('x'), throwsUnsupportedError);
      await tester.enterText(field, 'Notes/中文');
      await tap(tester, find.text('添加'));
      expect(find.text('路径已存在'), findsOneWidget);
      await tap(tester, find.byTooltip('编辑 Notes/中文'));
      await tester.enterText(field, 'Bookmarks');
      await tester.testTextInput.receiveAction(TextInputAction.done);
      await tester.pumpAndSettle();
      expect(paths, ['Bookmarks']);
      await tap(tester, find.byTooltip('移除 Bookmarks'));
      expect(paths, isEmpty);
    },
  );
  testWidgets(
    'escape restores draft and a replaced row cannot be overwritten',
    (tester) async {
      final log = <List<String>>[];
      Widget paths(List<String> items) =>
          host(AetherPathListEditor(items: items, onChanged: log.add));
      await tester.pumpWidget(paths(['a']));
      final input = find.byType(TextField);
      await tester.enterText(input, 'draft');
      await tap(tester, find.byTooltip('编辑 a'));
      await tester.enterText(input, 'unsaved');
      await press(tester, LogicalKeyboardKey.escape);
      expect(tester.widget<TextField>(input).controller!.text, 'draft');
      await tap(tester, find.byTooltip('编辑 a'));
      await tester.pumpWidget(paths(['b']));
      await tester.pumpAndSettle();
      expect(find.text('保存'), findsNothing);
      expect(tester.widget<TextField>(input).controller!.text, 'draft');
      expect(log, isEmpty);
    },
  );
  testWidgets(
    'drop rejects whole invalid batches, preserves previous selection and can clear',
    (tester) async {
      List<String> selected = const ['old.md'];
      final rejected = <String>[];
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => Column(
              children: [
                for (final data in [
                  ['a.md', 'b.jpg'],
                  [r'C:\Notes\new.MD'],
                ])
                  Draggable<List<String>>(
                    data: data,
                    feedback: const SizedBox(),
                    child: Text(data.first),
                  ),
                AetherDropZone(
                  files: selected,
                  extensions: const ['.md'],
                  onChanged: (v) => update(() => selected = v),
                  onRejected: rejected.add,
                ),
              ],
            ),
          ),
        ),
      );
      Future<void> drag(String name) async {
        final from = tester.getCenter(find.text(name));
        final to = tester.getCenter(find.byType(AetherDropZone));
        await tester.dragFrom(from, to - from);
        await tester.pumpAndSettle();
      }

      await drag('a.md');
      expect(rejected.single, '文件名或扩展名不符合要求');
      expect(selected, ['old.md']);
      await drag(r'C:\Notes\new.MD');
      expect(find.text('new.MD'), findsOneWidget);
      expect(selected, [r'C:\Notes\new.MD']);
      expect(() => selected.clear(), throwsUnsupportedError);
      await tap(tester, find.text('清除'));
      expect(selected, isEmpty);
    },
  );
  testWidgets(
    'picker handles cancellation, exceptions, single selection and retry',
    (tester) async {
      int calls = 0;
      final accepted = <List<String>>[], errors = <String>[];
      await tester.pumpWidget(
        host(
          AetherDropZone(
            files: const [],
            multiple: false,
            onChanged: accepted.add,
            onRejected: errors.add,
            onPick: () async => switch (++calls) {
              1 => [],
              2 => throw Exception('private'),
              3 => ['a', 'b'],
              _ => ['a'],
            },
          ),
        ),
      );
      for (int i = 0; i < 4; i++) await tap(tester, find.text('选择文件'));
      expect(accepted.single, ['a']);
      expect(errors, ['无法选择文件，请重试', '每次请选择一个文件']);
      expect(find.byType(AetherNotice), findsNothing);
    },
  );
  testWidgets(
    'disabling a pending picker invalidates the request even if reenabled',
    (tester) async {
      final reply = Completer<List<String>>(), log = <List<String>>[];
      Widget zone(bool enabled) => host(
        AetherDropZone(
          files: const [],
          onChanged: enabled ? log.add : null,
          onPick: () => reply.future,
        ),
      );
      await tester.pumpWidget(zone(true));
      await tap(tester, find.text('选择文件'));
      expect(find.text('正在选择'), findsOneWidget);
      await tester.pumpWidget(zone(false));
      await tester.pumpWidget(zone(true));
      reply.complete(['late']);
      await tester.pumpAndSettle();
      expect(log, isEmpty);
      expect(find.text('选择文件'), findsOneWidget);
    },
  );
  testWidgets(
    'gallery file picker validates samples on a scaled narrow surface',
    (tester) async {
      await openGallery(tester, width: 320, scale: 1.6);
      await tap(tester, find.byType(AetherSelect));
      await tap(tester, find.text('路径与导入'));
      await tap(tester, find.text('选择文件'));
      await tap(tester, find.text('封面.png').last);
      expect(find.text('文件名或扩展名不符合要求'), findsOneWidget);
      await tap(tester, find.byTooltip('编辑 Notes/Focus'));
      await tap(tester, find.text('取消'));
      expect(tester.takeException(), isNull);
    },
  );
}
