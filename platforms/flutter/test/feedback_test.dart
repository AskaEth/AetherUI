// SPDX-License-Identifier: Apache-2.0
import 'dart:ui' show PointerDeviceKind;

import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import '../example/lib/main.dart' show Studio;

Widget host(Widget child, {AetherTheme theme = const AetherTheme()}) =>
    MaterialApp(
      home: AetherProvider(
        theme: theme,
        child: AetherToast(child: Scaffold(body: child)),
      ),
    );

Future<void> click(WidgetTester tester, String text) async {
  await tester.tap(find.text(text));
  await tester.pumpAndSettle();
}

void main() {
  testWidgets(
    'drawer captures the local theme, returns a value and restores keyboard focus',
    (tester) async {
      final focus = FocusNode();
      addTearDown(focus.dispose);
      String? result;
      await tester.pumpWidget(
        host(
          Builder(
            builder: (context) => TextButton(
              focusNode: focus,
              autofocus: true,
              onPressed: () async {
                result = await showAetherDrawer<String>(
                  context,
                  '编辑',
                  builder: (_) => const Text('内容'),
                  footerBuilder: (panel) => TextButton(
                    onPressed: () => Navigator.pop(panel, 'ok'),
                    child: const Text('保存'),
                  ),
                );
              },
              child: const Text('打开'),
            ),
          ),
          theme: const AetherTheme(dark: true, radius: AetherRadius.none),
        ),
      );
      await tester.pumpAndSettle();
      expect(focus.hasFocus, isTrue);
      await tester.sendKeyEvent(LogicalKeyboardKey.enter);
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 100));
      final entering = tester.getTopLeft(find.text('内容')).dx;
      await tester.pumpAndSettle();
      expect(entering, greaterThan(tester.getTopLeft(find.text('内容')).dx));
      expect(AetherTheme.of(tester.element(find.text('内容'))).dark, isTrue);
      expect(focus.hasFocus, isFalse);
      await click(tester, '保存');
      expect(result, 'ok');
      expect(focus.hasFocus, isTrue);
      expect(find.text('编辑'), findsNothing);
    },
  );

  testWidgets(
    'start drawer fits a phone, scrolls, and closes by mask, Esc or Back',
    (tester) async {
      await tester.binding.setSurfaceSize(const Size(320, 500));
      addTearDown(() => tester.binding.setSurfaceSize(null));
      await tester.pumpWidget(
        host(
          Builder(
            builder: (context) => TextButton(
              onPressed: () => showAetherDrawer<void>(
                context,
                '抽屉',
                fromStart: true,
                builder: (_) => Column(
                  children: [
                    for (var i = 0; i < 30; i++)
                      SizedBox(height: 50, child: Text('记录 $i')),
                  ],
                ),
                footerBuilder: (_) => const Text('固定操作'),
              ),
              child: const Text('明细'),
            ),
          ),
          theme: const AetherTheme(reducedMotion: true),
        ),
      );
      for (final action in ['mask', 'escape', 'back']) {
        await click(tester, '明细');
        expect(tester.getTopLeft(find.text('抽屉')).dx, lessThan(30));
        await tester.ensureVisible(find.text('记录 29'));
        await tester.pumpAndSettle();
        expect(
          tester.getBottomLeft(find.text('记录 29')).dy,
          lessThan(tester.getTopLeft(find.text('固定操作')).dy),
        );
        if (action == 'mask') {
          await tester.tapAt(const Offset(307, 160));
        } else if (action == 'escape') {
          await tester.sendKeyEvent(LogicalKeyboardKey.escape);
        } else {
          await tester.binding.handlePopRoute();
        }
        await tester.pumpAndSettle();
        expect(find.text('抽屉'), findsNothing, reason: action);
      }
    },
  );

  testWidgets(
    'toasts evict the oldest, allow dismissal and are scoped to the host',
    (tester) async {
      await tester.pumpWidget(host(const Text('宿主')));
      final context = tester.element(find.text('宿主'));
      for (var i = 1; i <= 4; i++) {
        AetherToast.show(
          context,
          '消息 $i',
          tone: AetherTone.values[i - 1],
          duration: Duration.zero,
        );
      }
      await tester.pumpAndSettle();
      expect(find.text('消息 1'), findsNothing);
      expect(find.byTooltip('关闭通知'), findsNWidgets(3));
      await tester.tap(find.byTooltip('关闭通知').first);
      await tester.pumpAndSettle();
      expect(find.text('消息 2'), findsNothing);
      expect(find.text('消息 4'), findsOneWidget);
      AetherToast.clear(context);
      await tester.pumpAndSettle();
      expect(find.byTooltip('关闭通知'), findsNothing);
      AetherToast.show(context, '待清理');
      await tester.pump();
      await tester.pumpWidget(const SizedBox());
      await tester.pump(const Duration(seconds: 5));
      expect(tester.takeException(), isNull);
    },
  );

  testWidgets('hovering or focusing a toast suspends its timer', (
    tester,
  ) async {
    await tester.pumpWidget(host(const Text('宿主')));
    final context = tester.element(find.text('宿主'));
    AetherToast.show(context, '临时消息', duration: const Duration(seconds: 1));
    await tester.pumpAndSettle();
    final mouse = await tester.createGesture(kind: PointerDeviceKind.mouse);
    await mouse.addPointer(location: tester.getCenter(find.text('临时消息')));
    await tester.pump(const Duration(seconds: 2));
    expect(find.text('临时消息'), findsOneWidget);
    await tester.sendKeyEvent(LogicalKeyboardKey.tab);
    await tester.pumpAndSettle();
    await mouse.removePointer();
    await tester.pump(const Duration(seconds: 2));
    expect(find.text('临时消息'), findsOneWidget);
    FocusManager.instance.primaryFocus?.unfocus();
    await tester.pumpAndSettle();
    await tester.pump(const Duration(seconds: 2));
    await tester.pumpAndSettle();
    expect(find.text('临时消息'), findsNothing);
  });

  testWidgets(
    'tooltip waits for hover, hides on exit, and appears for keyboard focus',
    (tester) async {
      await tester.pumpWidget(
        host(
          AetherTooltip(
            '附加说明',
            child: TextButton(onPressed: () {}, child: const Text('帮助')),
          ),
        ),
      );
      final mouse = await tester.createGesture(kind: PointerDeviceKind.mouse);
      await mouse.addPointer(location: tester.getCenter(find.text('帮助')));
      await tester.pump(const Duration(milliseconds: 400));
      expect(find.text('附加说明'), findsNothing);
      await tester.pump(const Duration(milliseconds: 200));
      await tester.pumpAndSettle();
      expect(find.text('附加说明'), findsOneWidget);
      await mouse.moveTo(const Offset(10, 400));
      await tester.pump(const Duration(seconds: 1));
      await tester.pumpAndSettle();
      expect(find.text('附加说明'), findsNothing);
      await tester.sendKeyEvent(LogicalKeyboardKey.tab);
      await tester.pumpAndSettle();
      expect(find.text('附加说明'), findsOneWidget);
      await mouse.removePointer();
    },
  );

  testWidgets(
    'popover flips above a corner trigger, restores focus and handles system back',
    (tester) async {
      final trigger = FocusNode(), inner = FocusNode();
      addTearDown(trigger.dispose);
      addTearDown(inner.dispose);
      await tester.pumpWidget(
        host(
          Align(
            alignment: Alignment.bottomRight,
            child: AetherPopover(
              trigger: (_, toggle) => TextButton(
                focusNode: trigger,
                onPressed: toggle,
                child: const Text('选项'),
              ),
              builder: (_, close) => TextButton(
                focusNode: inner,
                onPressed: close,
                child: const Text('完成'),
              ),
            ),
          ),
        ),
      );
      for (final action in ['close', 'escape', 'back']) {
        await click(tester, '选项');
        expect(inner.hasFocus, isTrue);
        expect(
          tester.getBottomRight(find.text('完成')).dy,
          lessThan(tester.getTopLeft(find.text('选项')).dy),
        );
        expect(tester.getBottomRight(find.text('完成')).dx, lessThan(800));
        if (action == 'close') {
          await click(tester, '完成');
        } else if (action == 'escape') {
          await tester.sendKeyEvent(LogicalKeyboardKey.escape);
        } else {
          await tester.binding.handlePopRoute();
        }
        await tester.pumpAndSettle();
        expect(find.text('完成'), findsNothing);
        expect(trigger.hasFocus, isTrue);
      }
    },
  );

  testWidgets(
    'popover follows its anchor, dismisses on toggle or outside without blocking the click',
    (tester) async {
      var clicks = 0;
      final scroll = ScrollController();
      addTearDown(scroll.dispose);
      await tester.pumpWidget(
        host(
          SingleChildScrollView(
            controller: scroll,
            child: Column(
              children: [
                const SizedBox(height: 160),
                AetherPopover(
                  trigger: (_, toggle) =>
                      TextButton(onPressed: toggle, child: const Text('打开气泡')),
                  builder: (_, close) => const Text('气泡内容'),
                ),
                const SizedBox(height: 180),
                TextButton(
                  onPressed: () => clicks++,
                  child: const Text('外部操作'),
                ),
                const SizedBox(height: 500),
              ],
            ),
          ),
        ),
      );
      await click(tester, '打开气泡');
      final top = tester.getTopLeft(find.text('气泡内容')).dy;
      scroll.jumpTo(70);
      await tester.pumpAndSettle();
      expect(tester.getTopLeft(find.text('气泡内容')).dy, closeTo(top - 70, .1));
      await click(tester, '打开气泡');
      expect(find.text('气泡内容'), findsNothing);
      await click(tester, '打开气泡');
      await click(tester, '外部操作');
      expect(clicks, 1);
      expect(find.text('气泡内容'), findsNothing);
      await click(tester, '打开气泡');
      scroll.jumpTo(260);
      await tester.pumpAndSettle();
      expect(find.text('气泡内容'), findsNothing);
      expect(Navigator.canPop(tester.element(find.text('外部操作'))), isFalse);
      scroll.jumpTo(0);
      await tester.pumpAndSettle();
      expect(find.text('气泡内容'), findsNothing);
    },
  );

  testWidgets(
    'spinner and skeleton animate and stop under theme or system reduced motion',
    (tester) async {
      Widget indicators({
        bool reduced = false,
        bool system = false,
        bool running = true,
      }) => host(
        MediaQuery(
          data: MediaQueryData(disableAnimations: system),
          child: Row(
            children: [
              AetherSkeleton(circle: true, running: running),
              AetherSpinner(running: running, label: '同步中'),
            ],
          ),
        ),
        theme: AetherTheme(reducedMotion: reduced),
      );
      await tester.pumpWidget(indicators());
      expect(
        tester.getSize(find.byType(AetherSkeleton)),
        const Size.square(40),
      );
      expect(tester.getSize(find.byType(AetherSpinner)), const Size.square(30));
      expect(find.bySemanticsLabel('同步中'), findsOneWidget);
      double opacity() => tester
          .widget<FadeTransition>(
            find.descendant(
              of: find.byType(AetherSkeleton),
              matching: find.byType(FadeTransition),
            ),
          )
          .opacity
          .value;
      double turns() => tester
          .widget<RotationTransition>(
            find.descendant(
              of: find.byType(AetherSpinner),
              matching: find.byType(RotationTransition),
            ),
          )
          .turns
          .value;
      await tester.pump(const Duration(milliseconds: 500));
      expect(opacity(), lessThan(1));
      expect(turns(), closeTo(.5, .01));
      for (final staticView in [
        indicators(reduced: true),
        indicators(system: true),
        indicators(running: false),
      ]) {
        await tester.pumpWidget(staticView);
        await tester.pumpAndSettle(
          const Duration(milliseconds: 100),
          EnginePhase.sendSemanticsUpdate,
          const Duration(seconds: 1),
        );
        expect(turns(), 0);
        expect(opacity(), 1);
      }
      await tester.pumpWidget(indicators());
      await tester.pump(const Duration(milliseconds: 200));
      expect(turns(), greaterThan(0));
    },
  );

  testWidgets(
    'summary refresh finishes once, cancels on navigation and opens details',
    (tester) async {
      await tester.pumpWidget(const MaterialApp(home: Studio()));
      await click(tester, '概览');
      await tester.tap(find.byTooltip('刷新概览'));
      await tester.pump();
      expect(find.byType(AetherSkeleton), findsNWidgets(3));
      expect(find.byType(AetherSpinner), findsOneWidget);
      await tester.pump(const Duration(milliseconds: 1500));
      await tester.pumpAndSettle();
      expect(find.text('概览已更新'), findsOneWidget);
      await tester.tap(find.byTooltip('关闭通知'));
      await tester.pumpAndSettle();
      await tester.tap(find.byTooltip('刷新概览'));
      await tester.pump();
      await click(tester, '计划');
      await tester.pump(const Duration(seconds: 2));
      expect(find.text('概览已更新'), findsNothing);
      await click(tester, '概览');
      await click(tester, '查看明细');
      await click(tester, '编辑安排');
      expect(find.text('专注安排'), findsOneWidget);
    },
  );

  testWidgets('leaving the page from inside a popover cleans up the overlay', (
    tester,
  ) async {
    await tester.pumpWidget(const MaterialApp(home: Studio()));
    await click(tester, '概览');
    await tester.tap(find.byTooltip('进度说明'));
    await tester.pumpAndSettle();
    await click(tester, '调整进度');
    expect(find.text('专注计划'), findsOneWidget);
    expect(find.text('进度如何计算？'), findsNothing);
    expect(tester.takeException(), isNull);
  });

  testWidgets(
    'short drawer keeps the editable child when the keyboard appears',
    (tester) async {
      await tester.binding.setSurfaceSize(const Size(320, 420));
      addTearDown(() => tester.binding.setSurfaceSize(null));
      await tester.pumpWidget(
        host(
          Builder(
            builder: (context) => TextButton(
              onPressed: () => showAetherDrawer<void>(
                context,
                '设置',
                builder: (_) => const AetherTextField('任务'),
                footerBuilder: (panel) => TextButton(
                  onPressed: () => Navigator.pop(panel),
                  child: const Text('应用'),
                ),
              ),
              child: const Text('打开'),
            ),
          ),
        ),
      );
      await click(tester, '打开');
      await tester.enterText(find.byType(TextFormField), '草稿');
      final editor = tester.state<EditableTextState>(find.byType(EditableText));
      tester.view.viewInsets = FakeViewPadding(
        bottom: 300 * tester.view.devicePixelRatio,
      );
      addTearDown(tester.view.resetViewInsets);
      await tester.pumpAndSettle();
      expect(
        tester.state<EditableTextState>(find.byType(EditableText)),
        same(editor),
      );
      expect(editor.widget.focusNode.hasFocus, isTrue);
      expect(find.text('草稿'), findsOneWidget);
      await tester.ensureVisible(find.text('应用'));
      await tester.pumpAndSettle();
      await click(tester, '应用');
      expect(find.text('设置'), findsNothing);
    },
  );

  testWidgets(
    'a popover dismisses on focus transfer and releases its back entry on removal',
    (tester) async {
      final outside = FocusNode();
      addTearDown(outside.dispose);
      var shown = true;
      late StateSetter change;
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) {
              change = update;
              return Column(
                children: [
                  if (shown)
                    AetherPopover(
                      trigger: (_, toggle) => TextButton(
                        onPressed: toggle,
                        child: const Text('操作'),
                      ),
                      builder: (_, close) =>
                          TextButton(onPressed: close, child: const Text('内容')),
                    ),
                  TextButton(
                    focusNode: outside,
                    onPressed: () {},
                    child: const Text('外部'),
                  ),
                ],
              );
            },
          ),
        ),
      );
      await click(tester, '操作');
      outside.requestFocus();
      await tester.pumpAndSettle();
      expect(find.text('内容'), findsNothing);
      expect(outside.hasFocus, isTrue);
      await click(tester, '操作');
      expect(Navigator.canPop(tester.element(find.text('外部'))), isTrue);
      change(() => shown = false);
      await tester.pumpAndSettle();
      expect(find.text('内容'), findsNothing);
      expect(Navigator.canPop(tester.element(find.text('外部'))), isFalse);
    },
  );

  testWidgets('non-resizing page flips the open popover above the keyboard', (
    tester,
  ) async {
    await tester.pumpWidget(
      MaterialApp(
        home: Scaffold(
          resizeToAvoidBottomInset: false,
          body: Center(
            child: AetherPopover(
              trigger: (_, toggle) => AetherButton('说明', onPressed: toggle),
              builder: (_, close) => AetherButton('知道了', onPressed: close),
            ),
          ),
        ),
      ),
    );
    await click(tester, '说明');
    final panel = find.text('知道了');
    final trigger = find.text('说明');
    expect(
      tester.getCenter(panel).dy,
      greaterThan(tester.getCenter(trigger).dy),
    );
    await tester.binding.setSurfaceSize(const Size(280, 400));
    addTearDown(() => tester.binding.setSurfaceSize(null));
    await tester.pumpAndSettle();
    expect(tester.getCenter(panel).dx, closeTo(140, .5));
    tester.view.viewInsets = FakeViewPadding(
      bottom: 140 * tester.view.devicePixelRatio,
    );
    addTearDown(tester.view.resetViewInsets);
    await tester.pumpAndSettle();
    expect(tester.getCenter(panel).dy, lessThan(tester.getCenter(trigger).dy));
    await click(tester, '知道了');
    expect(panel, findsNothing);
  });

  testWidgets('start drawer opens on the right in RTL', (tester) async {
    await tester.pumpWidget(
      host(
        Directionality(
          textDirection: TextDirection.rtl,
          child: Builder(
            builder: (context) => AetherButton(
              '明细',
              onPressed: () => showAetherDrawer<void>(
                context,
                '标题',
                fromStart: true,
                builder: (_) => const Text('内容'),
              ),
            ),
          ),
        ),
      ),
    );
    await click(tester, '明细');
    expect(tester.getTopLeft(find.text('内容')).dx, greaterThan(400));
    await tester.tapAt(const Offset(44, 44));
    await tester.pumpAndSettle();
    expect(find.text('内容'), findsNothing);
  });
}
