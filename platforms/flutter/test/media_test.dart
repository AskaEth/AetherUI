// SPDX-License-Identifier: Apache-2.0
import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/services.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:material_ui/material_ui.dart';

import 'collections_test.dart' show host, press, tap;
import 'gallery_test.dart' show openGallery;

void main() {
  const video = ColoredBox(color: Colors.black);
  testWidgets(
    'video surface accepts keyboard controls, clamps seeks and restores volume',
    (tester) async {
      bool playing = false, full = false, cc = false;
      double volume = .4;
      var time = const Duration(seconds: 2);
      await tester.pumpWidget(
        host(
          StatefulBuilder(
            builder: (_, update) => AetherVideoPlayer(
              '练习',
              video: video,
              playing: playing,
              duration: const Duration(seconds: 8),
              position: time,
              buffered: const Duration(seconds: 30),
              volume: volume,
              onPlayPause: () => update(() => playing = !playing),
              onSeek: (v) => update(() => time = v),
              onCaptionsChanged: (v) => update(() => cc = v),
              captions: cc,
              fullscreen: full,
              onFullscreenChanged: (v) => update(() => full = v),
              onVolumeChanged: (v) => update(() => volume = v),
            ),
          ),
          width: 310,
        ),
      );
      await press(tester, LogicalKeyboardKey.tab);
      await press(tester, LogicalKeyboardKey.space);
      expect(playing, isTrue);
      await press(tester, LogicalKeyboardKey.arrowLeft);
      expect(time, Duration.zero);
      await press(tester, LogicalKeyboardKey.arrowRight);
      await press(tester, LogicalKeyboardKey.arrowRight);
      expect(time, const Duration(seconds: 8));
      await press(tester, LogicalKeyboardKey.keyK);
      expect(find.byTooltip('重播'), findsOneWidget);
      await press(tester, LogicalKeyboardKey.keyF);
      expect(full, isTrue);
      await press(tester, LogicalKeyboardKey.keyM);
      expect(volume, 0);
      await tap(tester, find.byTooltip('取消静音'));
      expect(volume, .4);
      await tap(tester, find.byTooltip('开启字幕'));
      expect(cc, isTrue);
    },
  );

  testWidgets(
    'dragging previews the position and commits a single seek on release',
    (tester) async {
      final seeks = <Duration>[];
      await tester.pumpWidget(
        host(
          AetherVideoPlayer(
            '时长',
            video: video,
            playing: true,
            position: Duration.zero,
            duration: const Duration(hours: 2),
            onSeek: seeks.add,
            onPlayPause: () {},
          ),
        ),
      );
      final slider = find.byType(Slider);
      final bounds = tester.getRect(slider);
      final gesture = await tester.startGesture(
        bounds.centerLeft + const Offset(25, 0),
      );
      await gesture.moveTo(bounds.center);
      await tester.pumpAndSettle();
      expect(seeks, isEmpty);
      expect(find.text('01:00:00 / 02:00:00'), findsOneWidget);
      await gesture.up();
      await tester.pumpAndSettle();
      expect(seeks, [const Duration(hours: 1)]);
    },
  );

  testWidgets(
    'live streams only expose seeking and return-to-live when available',
    (tester) async {
      var go = 0;
      Widget player(Duration duration, Duration position) => host(
        AetherVideoPlayer(
          '直播',
          video: video,
          playing: true,
          position: position,
          duration: duration,
          live: true,
          onPlayPause: () {},
          onSeek: (_) {},
          onGoLive: () => go++,
        ),
        width: 210,
        scale: 1.6,
      );
      await tester.pumpWidget(player(Duration.zero, Duration.zero));
      expect(find.byType(Slider), findsNothing);
      expect(find.text('直播中'), findsOneWidget);
      await tester.pumpWidget(
        player(const Duration(minutes: 2), const Duration(seconds: 10)),
      );
      await tester.pumpAndSettle();
      expect(find.text('-01:50'), findsOneWidget);
      await tap(tester, find.text('回到直播'));
      expect(go, 1);
      await tester.pumpWidget(
        player(const Duration(minutes: 2), const Duration(seconds: 121)),
      );
      expect(find.text('直播中'), findsOneWidget);
      expect(find.text('回到直播'), findsNothing);
    },
  );

  testWidgets(
    'errors replace buffering and playback actions, retry is optional',
    (tester) async {
      int calls = 0;
      Widget player(String? error) => host(
        AetherVideoPlayer(
          '短片',
          video: video,
          playing: false,
          position: Duration.zero,
          duration: Duration.zero,
          buffering: true,
          error: error,
          onPlayPause: () => calls++,
          onRetry: () => calls += 2,
        ),
      );
      await tester.pumpWidget(player(null));
      expect(find.byType(AetherSpinner), findsOneWidget);
      await tester.pumpWidget(player('加载出错'));
      await tester.pumpAndSettle();
      expect(find.byType(AetherSpinner), findsNothing);
      expect(find.byTooltip('播放'), findsNothing);
      await tap(tester, find.text('重试'));
      expect(calls, 2);
    },
  );

  testWidgets(
    'queue filtering preserves selection, disabled state and source IDs',
    (tester) async {
      final log = <String>[];
      await tester.pumpWidget(
        host(
          AetherMediaQueue(
            items: const [
              AetherItem('a', '第一项', description: 'Ocean'),
              AetherItem('b', '第二项', enabled: false),
              AetherItem('c', '第三项', description: 'Lake'),
            ],
            selected: 'a',
            onSelected: log.add,
          ),
          width: 288,
        ),
      );
      await tap(tester, find.text('第二项'));
      expect(log, isEmpty);
      await tester.enterText(find.byType(TextField), ' lake ');
      await tester.pumpAndSettle();
      expect(find.text('第一项'), findsNothing);
      await tap(tester, find.text('第三项'));
      expect(log, ['c']);
      await tester.enterText(find.byType(TextField), 'xyz');
      await tester.pumpAndSettle();
      await tap(tester, find.text('清空搜索'));
      expect(find.text('第一项'), findsOneWidget);
      expect(tester.widget<AetherList>(find.byType(AetherList)).selected, 'a');
    },
  );

  testWidgets(
    'gallery pauses on navigation and keeps the current clip and timestamp',
    (tester) async {
      await openGallery(tester, width: 320);
      await tap(tester, find.byType(AetherSelect));
      await tap(tester, find.text('媒体播放'));
      await tap(tester, find.byTooltip('下一项'));
      await tester.tap(find.byTooltip('播放'));
      await tester.pump();
      await tester.pump(const Duration(seconds: 4));
      expect(find.text('00:04 / 00:36'), findsOneWidget);
      await tester.tap(find.byType(AetherSelect));
      await tester.pump();
      await tester.pump(const Duration(milliseconds: 350));
      await tester.tap(find.text('数据展示'));
      await tester.pumpAndSettle();
      expect(find.byType(AetherVideoPlayer), findsNothing);
      await tap(tester, find.byType(AetherSelect));
      await tap(tester, find.text('媒体播放'));
      expect(find.byTooltip('播放'), findsOneWidget);
      expect(find.text('00:04 / 00:36'), findsOneWidget);
    },
  );
}
