import 'package:aether_ui/aether_ui.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import '../example/lib/main.dart' show Studio;

void main() {
  test('tokens and local overrides', () {
    const theme = AetherTheme();
    expect(theme.color(AetherRole.primary), const Color(0xff20577f));
    expect(
      theme.copyWith(dark: true).color(AetherRole.primary),
      const Color(0xffb3daff),
    );
    for (final palette in AetherPalette.values) {
      for (final dark in [true, false]) {
        final t = theme.copyWith(palette: palette, dark: dark);
        for (final role in AetherRole.values) {
          expect(t.color(role).a, 1);
        }
        expect(t.color(AetherRole.text), isNot(t.color(AetherRole.bg)));
      }
    }
    expect(
      AetherRadius.values.map((r) => theme.copyWith(radius: r).controlRadius),
      [12, 6, 0],
    );
    expect(
      AetherDensity.values.map((d) => theme.copyWith(density: d).padding),
      [16, 24, 32],
    );
    expect(theme.showsContainer(), isFalse);
    expect(theme.showsContainer(true), isTrue);
    expect(theme.copyWith(containers: true).showsContainer(false), isFalse);
    expect(
      theme.copyWith(dark: true).copyWith(followSystem: true).dark,
      isNull,
    );
  });

  testWidgets('theme and OS preferences reach the subtree', (tester) async {
    late AetherTheme resolved;
    await tester.pumpWidget(
      MaterialApp(
        theme: ThemeData.dark(),
        home: MediaQuery(
          data: const MediaQueryData(
            disableAnimations: true,
            highContrast: true,
          ),
          child: AetherProvider(
            child: Builder(
              builder: (context) {
                resolved = AetherTheme.of(context);
                return const AetherCard(
                  container: true,
                  backdrop: true,
                  child: AetherProgress('进度', value: 2),
                );
              },
            ),
          ),
        ),
      ),
    );
    expect(resolved.dark, isTrue);
    expect(resolved.blur, 0);
    expect(resolved.opacity, 1);
    expect(resolved.slow, Duration.zero);
    expect(
      tester
          .widget<LinearProgressIndicator>(find.byType(LinearProgressIndicator))
          .value,
      1,
    );
  });

  testWidgets(
    'edit, change radius and surface, then save on a narrow display',
    (tester) async {
      await tester.binding.setSurfaceSize(const Size(320, 860));
      addTearDown(() => tester.binding.setSurfaceSize(null));
      await tester.pumpWidget(
        MaterialApp(theme: ThemeData.light(), home: const Studio()),
      );
      await tester.pumpAndSettle();
      expect(tester.takeException(), isNull);
      await tester.enterText(find.byType(TextFormField), '');
      await tester.pumpAndSettle();
      expect(find.text('请输入任务'), findsOneWidget);
      expect(
        tester.widget<AetherButton>(find.byType(AetherButton)).onPressed,
        isNull,
      );
      await tester.enterText(find.byType(TextFormField), '保留草稿');
      await tester.tap(find.text('直角'));
      await tester.pumpAndSettle();
      await tester.tap(find.text('容器表面'));
      await tester.pumpAndSettle();
      expect(find.text('保留草稿'), findsOneWidget);
      final theme = AetherTheme.of(tester.element(find.byType(AetherCard)));
      expect(theme.radius, AetherRadius.none);
      expect(theme.containers, isFalse);
      await tester.ensureVisible(find.byType(AetherButton));
      await tester.tap(find.text('保存计划'));
      await tester.pumpAndSettle();
      expect(find.text('已保存'), findsOneWidget);
      expect(tester.takeException(), isNull);
    },
  );

  testWidgets('slider and progress stay in sync', (tester) async {
    await tester.pumpWidget(const MaterialApp(home: Studio()));
    await tester.pumpAndSettle();
    final slider = find.byType(Slider);
    await tester.ensureVisible(slider);
    await tester.tapAt(tester.getCenter(slider) + const Offset(70, 0));
    await tester.pumpAndSettle();
    final value = tester.widget<AetherSlider>(find.byType(AetherSlider)).value;
    expect(value, greaterThan(.5));
    expect(
      tester
          .widget<LinearProgressIndicator>(find.byType(LinearProgressIndicator))
          .value,
      closeTo(value, .001),
    );
    expect(find.text('已完成 ${(value * 100).round()}%'), findsOneWidget);
  });
  testWidgets('dark override reaches default card text on a light host', (
    tester,
  ) async {
    const dark = AetherTheme(dark: true, palette: AetherPalette.twilight);
    await tester.pumpWidget(
      MaterialApp(
        theme: ThemeData.light(),
        home: const AetherProvider(
          theme: dark,
          child: AetherCard(container: true, child: Text('标题')),
        ),
      ),
    );
    final context = tester.element(find.text('标题'));
    expect(AetherTheme.of(context).dark, isTrue);
    expect(
      DefaultTextStyle.of(context).style.color,
      dark.color(AetherRole.text),
    );
  });

  testWidgets(
    'backdrop is opt-in and the text selection survives switching it off',
    (tester) async {
      final controller = TextEditingController(text: '晨间阅读');
      addTearDown(controller.dispose);
      Widget host(bool backdrop) => MaterialApp(
        home: AetherProvider(
          theme: const AetherTheme(containers: true),
          child: AetherCard(
            backdrop: backdrop,
            child: AetherTextField('计划', controller: controller),
          ),
        ),
      );
      await tester.pumpWidget(host(true));
      final field = tester.state<EditableTextState>(find.byType(EditableText));
      await tester.tap(find.byType(EditableText));
      controller.selection = const TextSelection(
        baseOffset: 1,
        extentOffset: 3,
      );
      await tester.pump();
      expect(
        tester.widget<BackdropFilter>(find.byType(BackdropFilter)).enabled,
        isTrue,
      );
      await tester.pumpWidget(host(false));
      expect(
        tester.widget<BackdropFilter>(find.byType(BackdropFilter)).enabled,
        isFalse,
      );
      expect(
        tester.state<EditableTextState>(find.byType(EditableText)),
        same(field),
      );
      expect(
        controller.selection,
        const TextSelection(baseOffset: 1, extentOffset: 3),
      );
    },
  );
}
