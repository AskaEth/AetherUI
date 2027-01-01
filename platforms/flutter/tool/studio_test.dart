// SPDX-License-Identifier: Apache-2.0
// Run explicitly with flutter test tool/studio_test.dart.
// Studio uses real widget states at two logical sizes, both rendered at 1.5x.
import 'dart:io';
import 'dart:ui' as ui;

import 'package:flutter_test/flutter_test.dart';
import 'package:flutter/rendering.dart';
import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';
import 'package:aether_ui/aether_ui.dart';

import '../example/lib/gallery.dart';
import '../example/lib/main.dart' show Studio;

void main() {
  testWidgets('render Studio comparison screenshots', (t) async {
    final previous = debugDisableShadows;
    debugDisableShadows = false;
    addTearDown(() {
      debugDisableShadows = previous;
    });
    addTearDown(() => t.binding.setSurfaceSize(null));
    final env = Platform.environment;
    final destination = env['AETHER_PREVIEW_DIR'];
    if (destination == null || destination.isEmpty)
      throw StateError('Set AETHER_PREVIEW_DIR to the output directory.');
    final output = Directory(destination)..createSync(recursive: true);
    final sdk = env['FLUTTER_ROOT'];
    if (sdk == null)
      throw StateError('Set FLUTTER_ROOT to the Flutter SDK directory.');
    await t.runAsync(() async {
      for (final path in {
        'monospace':
            env['AETHER_MONO_FONT'] ??
            '/usr/share/fonts/truetype/dejavu/DejaVuSansMono.ttf',
        'Noto':
            env['AETHER_CJK_FONT'] ??
            '/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc',
        'MaterialIcons':
            '$sdk/bin/cache/artifacts/material_fonts/MaterialIcons-Regular.otf',
        'Symbol':
            env['AETHER_SYMBOL_FONT'] ??
            '/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf',
      }.entries) {
        final loader = FontLoader(path.key);
        loader.addFont(
          Future.value(
            ByteData.sublistView(File(path.value).readAsBytesSync()),
          ),
        );
        await loader.load();
      }
    });
    final key = GlobalKey();
    Future<void> shot(String id, {bool settle = true}) async {
      if (settle) await t.pumpAndSettle();
      await t.runAsync(() async {
        final obj =
            key.currentContext!.findRenderObject()! as RenderRepaintBoundary;
        final img = await obj.toImage(pixelRatio: 1.5);
        try {
          expect(img.width, id.endsWith('-light') ? 1284 : 480);
          expect(img.height, 1230);
          final bytes = (await img.toByteData(format: ui.ImageByteFormat.png))!;
          File('${output.path}/flutter-$id.png')
              .writeAsBytesSync(bytes.buffer.asUint8List());
        } finally {
          img.dispose();
        }
      });
    }

    Future<void> display(bool dark, {bool planner = false}) async {
      await t.pumpWidget(const SizedBox());
      final width = dark ? 320.0 : 856.0;
      await t.binding.setSurfaceSize(Size(width, 820));
      await t.pumpWidget(
        RepaintBoundary(
          key: key,
          child: MaterialApp(
            debugShowCheckedModeBanner: false,
            theme: ThemeData(
              brightness: dark ? Brightness.dark : Brightness.light,
              fontFamily: 'Noto',
              fontFamilyFallback: const ['Symbol'],
            ),
            home: planner
                ? const Studio()
                : const ComponentGallery(theme: AetherTheme(containers: true)),
          ),
        ),
      );
      await t.pumpAndSettle();
    }

    Future<void> tap(Finder finder) async {
      await t.ensureVisible(finder);
      await t.pumpAndSettle();
      await t.tap(finder);
      await t.pumpAndSettle();
    }

    for (final dark in [false, true]) {
      await display(dark);
      final mode = dark ? 'dark' : 'light';
      for (final entry in <String, String>{
        'data': '数据展示',
        'content': '内容展示',
        'structure': '结构导航',
        'charts': '图表趋势',
        'media': '媒体播放',
        'pickers': '高级输入',
        'layout': '桌面布局',
        'utilities': '路径与导入',
        'controls': '基础控件',
      }.entries) {
        if (entry.key != 'data') {
          if (dark) await tap(find.byType(AetherSelect));
          await tap(find.text(entry.value));
        } else if (dark) {
          await tap(find.text('列表'));
        }
        if (dark && entry.key == 'charts') await tap(find.text('柱状'));
        if (dark && entry.key == 'structure') await tap(find.text('搜索命令'));
        if (dark && entry.key == 'pickers') await tap(find.text('任务标记'));
        if (dark && entry.key == 'layout') await tap(find.text('视图'));
        await shot('${entry.key}-$mode');
        if (dark && ['structure', 'pickers', 'layout'].contains(entry.key)) {
          await t.sendKeyEvent(LogicalKeyboardKey.escape);
          await t.pumpAndSettle();
        }
      }
      Future<void> plannerPage(String title) async {
        await display(dark, planner: true);
        if (dark) await tap(find.text('计划'));
        await tap(find.text(title));
      }

      await plannerPage('安排');
      if (dark)
        await tap(
          find.descendant(
            of: find.byType(AetherMultiSelect),
            matching: find.byType(TextField),
          ),
        );
      await shot('schedule-$mode');

      await plannerPage('概览');
      await tap(dark ? find.byTooltip('进度说明') : find.text('查看明细'));
      await shot('overlays-$mode');

      if (dark) {
        // A running spinner never settles. Capture the loading state before
        // the simulated refresh completes, then dispose its timer.
        await plannerPage('概览');
        await t.tap(find.byTooltip('刷新概览'));
        await t.pump();
        await t.pump(const Duration(milliseconds: 320));
        expect(find.byType(AetherSkeleton), findsNWidgets(3));
        await shot('feedback-$mode', settle: false);
      } else {
        await display(dark, planner: true);
        await tap(find.text('保存计划'));
        expect(find.text('计划已保存'), findsOneWidget);
        await shot('feedback-$mode');
      }
    }
    await t.pumpWidget(const SizedBox());
  });
}
