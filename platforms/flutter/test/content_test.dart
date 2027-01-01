// SPDX-License-Identifier: Apache-2.0
import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import 'gallery_test.dart' show openGallery, tap;

Widget contentHost(Widget child, {double width = 640, double scale = 1}) =>
    MaterialApp(
      home: AetherProvider(
        theme: const AetherTheme(containers: true, dark: true),
        child: Scaffold(
          body: SingleChildScrollView(
            child: MediaQuery(
              data: MediaQueryData(textScaler: TextScaler.linear(scale)),
              child: SizedBox(width: width, child: child),
            ),
          ),
        ),
      ),
    );

void main() {
  testWidgets(
    'summary reflows with width and text scale, preserves zero and missing values',
    (tester) async {
      const summary = AetherSummary(
        title: '总览',
        items: [
          AetherSummaryItem('起点', '0'),
          AetherSummaryItem('终点', null),
          AetherSummaryItem('状态', '正常', tone: AetherTone.success),
        ],
      );
      await tester.pumpWidget(contentHost(summary));
      double y(String text) => tester.getTopLeft(find.text(text)).dy;
      expect(y('起点'), y('状态'));
      expect(find.text('0'), findsOneWidget);
      expect(find.text('—'), findsOneWidget);
      await tester.pumpWidget(contentHost(summary, width: 460, scale: 1.7));
      expect(y('终点'), greaterThan(y('起点')));
      await tester.pumpWidget(contentHost(const AetherSummary(items: [])));
      expect(find.byType(AetherCard), findsNothing);
    },
  );
  testWidgets(
    'header stacks and stat wraps in a narrow layout with large type',
    (tester) async {
      var taps = 0;
      await tester.pumpWidget(
        contentHost(
          Column(
            children: [
              AetherDetailHeader(
                '深度阅读与整理笔记',
                eyebrow: '专注',
                description: '本周目标',
                cover: const Icon(Icons.book),
                meta: const ['周四', '35 分钟'],
                actions: [AetherButton('继续', onPressed: () => taps++)],
              ),
              const AetherStatCard(
                '专注时长',
                value: '35 分钟',
                trend: '增加 10%',
                meta: '本周累计',
              ),
            ],
          ),
          width: 230,
          scale: 1.8,
        ),
      );
      expect(
        tester.getBottomLeft(find.byIcon(Icons.book)).dy,
        lessThan(tester.getTopLeft(find.text('专注')).dy),
      );
      await tap(tester, find.text('继续'));
      expect(taps, 1);
      expect(tester.takeException(), isNull);
    },
  );
  testWidgets(
    'panel controls and actions can change without recreating the editor',
    (tester) async {
      Widget panel(bool show) => contentHost(
        AetherContentPanel(
          '编辑',
          container: show,
          actions: show ? [const Text('完成')] : const [],
          controls: show ? [const Text('选项')] : const [],
          child: const AetherTextField('草稿'),
        ),
      );
      await tester.pumpWidget(panel(false));
      await tester.enterText(find.byType(TextFormField), '保留内容');
      final state = tester.state(find.byType(EditableText));
      await tester.pumpWidget(panel(true));
      expect(tester.state(find.byType(EditableText)), same(state));
      expect(find.text('保留内容'), findsOneWidget);
    },
  );
  testWidgets(
    'copy uses the unmodified source and reports failure without a success callback',
    (tester) async {
      const source = 'const x = 1;\r\n\t// 原文\n';
      String? copied;
      var success = 0;
      var fail = false;
      final messenger = tester.binding.defaultBinaryMessenger;
      messenger.setMockMethodCallHandler(SystemChannels.platform, (call) async {
        if (call.method == 'Clipboard.setData') {
          if (fail) throw PlatformException(code: 'denied');
          copied = call.arguments['text'];
        }
        return null;
      });
      addTearDown(
        () => messenger.setMockMethodCallHandler(SystemChannels.platform, null),
      );
      await tester.pumpWidget(
        contentHost(
          AetherCodeCard(source, language: 'dart', onCopied: () => success++),
          width: 300,
        ),
      );
      await tap(tester, find.byTooltip('自动换行'));
      await tap(tester, find.text('复制'));
      expect(copied, source);
      expect(success, 1);
      expect(find.text('已复制'), findsOneWidget);
      await tester.pump(const Duration(seconds: 2));
      fail = true;
      await tap(tester, find.text('复制'));
      expect(find.text('复制失败'), findsOneWidget);
      expect(success, 1);
      await tester.pumpWidget(contentHost(const AetherCodeCard('')));
      expect(find.text('复制失败'), findsNothing);
      await tap(tester, find.text('复制'));
      expect(success, 1);
    },
  );
  testWidgets(
    'snippets have bounded scrolling and selectable code without a line gutter',
    (tester) async {
      final long = List.filled(50, 'word ' * 60).join('\n');
      await tester.pumpWidget(
        contentHost(
          AetherCodeCard(long, lineNumbers: false, maxHeight: 120),
          width: 280,
        ),
      );
      expect(find.byType(SelectionArea), findsOneWidget);
      await tap(tester, find.byTooltip('自动换行'));
      final positions = tester
          .stateList<ScrollableState>(find.byType(Scrollable))
          .map((s) => s.position);
      expect(
        positions.any(
          (p) => p.axis == Axis.horizontal && p.maxScrollExtent > 0,
        ),
        isTrue,
      );
      expect(
        positions.any((p) => p.axis == Axis.vertical && p.maxScrollExtent > 0),
        isTrue,
      );
    },
  );
  testWidgets('content samples share selection with the record gallery', (
    tester,
  ) async {
    await openGallery(tester);
    await tap(tester, find.text('06/12 10:30'));
    await tap(tester, find.text('内容展示'));
    expect(find.text('整理笔记'), findsOneWidget);
    expect(find.text('15 分钟'), findsOneWidget);
    await tap(tester, find.text('选择其他记录'));
    expect(find.text('06/12 10:30  ·  15 分钟'), findsOneWidget);
  });
}
