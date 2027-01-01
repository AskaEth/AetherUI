// SPDX-License-Identifier: Apache-2.0
import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import 'collections_test.dart' show host, press;
import 'gallery_test.dart' show openGallery, tap;

void main() {
  testWidgets(
    'surface is unpadded and preserves child while changing sampling and shell',
    (tester) async {
      Widget surface(bool visible, bool reduced) => MaterialApp(
        home: AetherProvider(
          theme: AetherTheme(containers: visible, reducedTransparency: reduced),
          child: const Center(
            child: AetherSurfaceBox(
              backdrop: true,
              child: SizedBox(width: 230, child: TextField()),
            ),
          ),
        ),
      );
      await tester.pumpWidget(surface(true, false));
      expect(tester.getSize(find.byType(AetherSurfaceBox)).width, 230);
      final state = tester.state(find.byType(EditableText));
      expect(
        tester.widget<BackdropFilter>(find.byType(BackdropFilter)).enabled,
        isTrue,
      );
      await tester.enterText(find.byType(TextField), '保留选择');
      await tester.pumpWidget(surface(true, true));
      expect(
        tester.widget<BackdropFilter>(find.byType(BackdropFilter)).enabled,
        isFalse,
      );
      await tester.pumpWidget(surface(false, false));
      expect(
        tester.widget<BackdropFilter>(find.byType(BackdropFilter)).enabled,
        isFalse,
      );
      expect(tester.state(find.byType(EditableText)), same(state));
      expect(find.text('保留选择'), findsOneWidget);
    },
  );
  testWidgets(
    'motion reverses mid-exit, suppresses a stale callback and preserves the draft',
    (tester) async {
      final log = <String>[];
      Widget wrap(bool shown) => host(
        AetherMotion(
          shown: shown,
          effect: AetherMotionEffect.scale,
          onExited: () => log.add('gone'),
          onEntered: () => log.add('back'),
          child: const TextField(),
        ),
      );
      await tester.pumpWidget(wrap(true));
      await tester.enterText(find.byType(TextField), '草稿');
      await tester.pumpWidget(wrap(false));
      await tester.pump(const Duration(milliseconds: 55));
      expect(
        tester
            .widget<EditableText>(find.byType(EditableText))
            .focusNode
            .hasFocus,
        isFalse,
      );
      await tester.pumpWidget(wrap(true));
      await tester.pumpAndSettle();
      expect(log, ['back']);
      await tester.pumpWidget(wrap(false));
      await tester.pumpAndSettle();
      expect(log, ['back', 'gone']);
      expect(tester.getSize(find.byType(AetherMotion)).height, 0);
      await tester.pumpWidget(wrap(true));
      await tester.pumpAndSettle();
      expect(find.text('草稿'), findsOneWidget);
    },
  );
  testWidgets(
    'reduced motion completes an active transition once without changing reserved space',
    (tester) async {
      final log = <bool>[];
      Widget wrap(bool shown, bool reduced) => host(
        AetherProvider(
          theme: AetherTheme(reducedMotion: reduced),
          child: AetherMotion(
            shown: shown,
            appear: true,
            collapse: false,
            effect: AetherMotionEffect.fade,
            onEntered: () => log.add(true),
            onExited: () => log.add(false),
            child: const SizedBox(height: 80, child: Text('记录')),
          ),
        ),
      );
      await tester.pumpWidget(wrap(true, false));
      await tester.pump(const Duration(milliseconds: 60));
      await tester.pumpWidget(wrap(true, true));
      expect(log, [true]);
      expect(find.semantics.byLabel('记录'), findsOne);
      await tester.pumpWidget(wrap(false, true));
      expect(tester.getSize(find.byType(AetherMotion)).height, 80);
      await tester.pumpAndSettle();
      expect(log, [true, false]);
      expect(find.semantics.byLabel('记录'), findsNothing);
    },
  );
  testWidgets(
    'focus marker adds no tab stop and follows the first descendant',
    (tester) async {
      final first = FocusNode(), second = FocusNode();
      addTearDown(first.dispose);
      addTearDown(second.dispose);
      await tester.pumpWidget(
        host(
          Column(
            children: [
              AetherFocus(
                child: Focus(focusNode: first, child: const Text('一')),
              ),
              Focus(focusNode: second, child: const Text('二')),
            ],
          ),
        ),
      );
      Finder mark() => find.descendant(
        of: find.byType(AetherFocus),
        matching: find.byWidgetPredicate(
          (w) => w is CustomPaint && w.foregroundPainter != null,
        ),
      );
      expect(mark(), findsNothing);
      await press(tester, LogicalKeyboardKey.tab);
      expect(first.hasFocus, isTrue);
      expect(mark(), findsOneWidget);
      await press(tester, LogicalKeyboardKey.tab);
      expect(second.hasFocus, isTrue);
      expect(mark(), findsNothing);
    },
  );
  testWidgets('exiting pages cannot trigger actions from the keyboard', (
    tester,
  ) async {
    int taps = 0;
    Widget page(int id) => host(
      AetherView(
        page: id,
        builder: (_, active) =>
            AetherButton('提交 $active', onPressed: () => taps++),
      ),
    );
    await tester.pumpWidget(page(1));
    await press(tester, LogicalKeyboardKey.tab);
    await tester.pumpWidget(page(2));
    await tester.pump(const Duration(milliseconds: 25));
    await press(tester, LogicalKeyboardKey.enter);
    expect(taps, 0);
    expect(find.text('提交 2'), findsOneWidget);
  });
  testWidgets(
    'scaled history scrolls independently with a single scrollbar and collapses on pause',
    (tester) async {
      await openGallery(tester, width: 320, scale: 1.6);
      await tap(tester, find.byType(AetherSelect));
      await tap(tester, find.text('基础控件'));
      final bar = find.byType(AetherScrollBar);
      await tester.ensureVisible(bar);
      final controller = tester.widget<AetherScrollBar>(bar).controller;
      expect(controller.positions.length, 1);
      expect(
        find.descendant(of: bar, matching: find.byType(RawScrollbar)),
        findsOneWidget,
      );
      await tester.drag(bar, const Offset(0, -190));
      await tester.pumpAndSettle();
      expect(controller.offset, greaterThan(0));
      await tap(tester, find.text('周目标'));
      expect(controller.offset, 0);
      await tap(tester, find.text('启用目标'));
      expect(tester.getSize(find.byType(AetherMotion)).height, 0);
      expect(tester.takeException(), isNull);
    },
  );
}
