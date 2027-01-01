// SPDX-License-Identifier: Apache-2.0
import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'collections.dart';
import 'content_state.dart';
import 'interaction.dart';
import 'loading.dart';
import 'theme.dart';
import 'tokens.dart';
import 'widgets.dart';

String _clock(Duration time) {
  String two(int n) => n.toString().padLeft(2, '0');
  final h = time.inHours;
  return [
    if (h > 0) two(h),
    two(time.inMinutes % 60),
    two(time.inSeconds % 60),
  ].join(':');
}

/// Controls a host-supplied video surface. The host owns decoding, playback,
/// captions, full screen and the authoritative clock. For a live stream pass
/// a positive duration only when a DVR seek window is available.
class AetherVideoPlayer extends StatefulWidget {
  const AetherVideoPlayer(
    this.title, {
    super.key,
    required this.video,
    required this.playing,
    required this.position,
    required this.duration,
    required this.onPlayPause,
    this.aspectRatio = 16 / 9,
    this.onSeek,
    this.buffered,
    this.live = false,
    this.onGoLive,
    this.buffering = false,
    this.error,
    this.onRetry,
    this.onPrevious,
    this.onNext,
    this.volume = 1,
    this.onVolumeChanged,
    this.captions = false,
    this.onCaptionsChanged,
    this.fullscreen = false,
    this.onFullscreenChanged,
    this.container,
  }) : assert(aspectRatio > 0 && aspectRatio < double.infinity),
       assert(volume >= 0 && volume <= 1);

  final String title;
  final Widget video;
  final double aspectRatio, volume;
  final Duration position, duration;
  final Duration? buffered;
  final bool playing, buffering, live, captions, fullscreen;
  final bool? container;
  final String? error;
  final VoidCallback? onPlayPause, onPrevious, onNext, onGoLive, onRetry;
  final ValueChanged<bool>? onFullscreenChanged, onCaptionsChanged;
  final ValueChanged<Duration>? onSeek;
  final ValueChanged<double>? onVolumeChanged;

  @override
  State<AetherVideoPlayer> createState() => _PlayerState();
}

class _PlayerState extends State<AetherVideoPlayer> {
  double? scrub;
  double restoreVolume = 1;
  int get length =>
      widget.duration.isNegative ? 0 : widget.duration.inMilliseconds;
  int get position => widget.position.inMilliseconds.clamp(0, length);
  bool get canSeek =>
      widget.onSeek != null && length > 0 && widget.error == null;

  @override
  void didUpdateWidget(AetherVideoPlayer oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.duration != widget.duration ||
        !canSeek ||
        oldWidget.live != widget.live ||
        oldWidget.title != widget.title)
      scrub = null;
  }

  void seek(double value) {
    if (!canSeek) return;
    setState(() => scrub = null);
    widget.onSeek!(Duration(milliseconds: value.round().clamp(0, length)));
  }

  void mute() {
    if (widget.volume > 0) restoreVolume = widget.volume;
    widget.onVolumeChanged?.call(widget.volume == 0 ? restoreVolume : 0);
  }

  Widget _time() {
    final current = Duration(
      milliseconds: (scrub ?? position.toDouble()).round().clamp(0, length),
    );
    if (widget.live) {
      final delay = widget.duration - current;
      final behind = length > 0 && delay.inSeconds > 2;
      return Wrap(
        crossAxisAlignment: WrapCrossAlignment.center,
        spacing: 6,
        children: [
          AetherBadge(
            behind ? '直播回看' : '直播中',
            tone: behind ? AetherTone.warning : AetherTone.danger,
          ),
          if (behind) Text('-${_clock(delay)}'),
          if (behind && widget.onGoLive != null)
            TextButton(onPressed: widget.onGoLive, child: const Text('回到直播')),
        ],
      );
    }
    return Text(
      length > 0 ? '${_clock(current)} / ${_clock(widget.duration)}' : '--:--',
    );
  }

  Widget _display(AetherTheme theme) {
    final video = ClipRRect(
      borderRadius: BorderRadius.circular(theme.controlRadius),
      child: AspectRatio(
        aspectRatio: widget.aspectRatio,
        child: Stack(
          fit: StackFit.expand,
          children: [
            widget.video,
            if (widget.buffering && widget.error == null)
              ColoredBox(
                color: theme.color(AetherRole.surface).withValues(alpha: .65),
                child: const Center(child: AetherSpinner(label: '正在缓冲')),
              ),
          ],
        ),
      ),
    );
    return Focus(
      canRequestFocus:
          widget.error == null && (widget.onPlayPause != null || canSeek),
      onKeyEvent: (_, e) {
        if (e is KeyUpEvent) return KeyEventResult.ignored;
        final key = e.logicalKey;
        if (canSeek &&
            (key == LogicalKeyboardKey.arrowLeft ||
                key == LogicalKeyboardKey.arrowRight)) {
          seek(
            position + (key == LogicalKeyboardKey.arrowLeft ? -5000.0 : 5000.0),
          );
          return KeyEventResult.handled;
        }
        if (e is! KeyDownEvent) return KeyEventResult.ignored;
        if (widget.onPlayPause != null &&
            (key == LogicalKeyboardKey.space ||
                key == LogicalKeyboardKey.keyK)) {
          widget.onPlayPause!();
        } else if (widget.onVolumeChanged != null &&
            key == LogicalKeyboardKey.keyM) {
          mute();
        } else if (widget.onFullscreenChanged != null &&
            key == LogicalKeyboardKey.keyF) {
          widget.onFullscreenChanged!(!widget.fullscreen);
        } else {
          return KeyEventResult.ignored;
        }
        return KeyEventResult.handled;
      },
      child: Builder(
        builder: (context) => Semantics(
          label: widget.title,
          button: widget.onPlayPause != null,
          child: GestureDetector(
            behavior: HitTestBehavior.opaque,
            onTap: widget.error == null ? widget.onPlayPause : null,
            child: DecoratedBox(
              position: DecorationPosition.foreground,
              decoration: BoxDecoration(
                borderRadius: BorderRadius.circular(theme.controlRadius),
                border: Border.all(
                  width: 2,
                  color: Focus.of(context).hasFocus
                      ? theme.color(AetherRole.primary)
                      : Colors.transparent,
                ),
              ),
              child: video,
            ),
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final replay =
        !widget.live && !widget.playing && length > 0 && position >= length;
    final current = scrub ?? position.toDouble();
    final buffered = widget.buffered?.inMilliseconds
        .clamp(0, length)
        .toDouble();
    return AetherCard(
      container: widget.container,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        mainAxisSize: MainAxisSize.min,
        spacing: 8,
        children: [
          Text(widget.title, style: Theme.of(context).textTheme.titleMedium),
          _display(t),
          if (widget.error != null)
            AetherErrorState(
              '播放失败',
              description: widget.error,
              onRetry: widget.onRetry,
              container: false,
            )
          else ...[
            if (length > 0 && (!widget.live || canSeek))
              Semantics(
                label: '播放进度',
                child: Slider(
                  value: current,
                  max: length.toDouble(),
                  secondaryTrackValue: buffered != null && buffered > current
                      ? buffered
                      : null,
                  semanticFormatterCallback: (v) =>
                      _clock(Duration(milliseconds: v.round())),
                  onChanged: canSeek ? (v) => setState(() => scrub = v) : null,
                  onChangeEnd: canSeek ? seek : null,
                ),
              ),
            Wrap(
              spacing: 4,
              runSpacing: 4,
              alignment: WrapAlignment.spaceBetween,
              crossAxisAlignment: WrapCrossAlignment.center,
              children: [
                Wrap(
                  crossAxisAlignment: WrapCrossAlignment.center,
                  children: [
                    if (widget.onPrevious != null)
                      IconButton(
                        tooltip: '上一项',
                        icon: const Icon(Icons.skip_previous),
                        onPressed: widget.onPrevious,
                      ),
                    IconButton.filled(
                      tooltip: widget.playing
                          ? '暂停'
                          : replay
                          ? '重播'
                          : '播放',
                      icon: Icon(
                        widget.playing
                            ? Icons.pause
                            : replay
                            ? Icons.replay
                            : Icons.play_arrow,
                      ),
                      onPressed: widget.onPlayPause,
                    ),
                    if (widget.onNext != null)
                      IconButton(
                        tooltip: '下一项',
                        icon: const Icon(Icons.skip_next),
                        onPressed: widget.onNext,
                      ),
                  ],
                ),
                _time(),
                if (widget.onCaptionsChanged != null ||
                    widget.onFullscreenChanged != null)
                  Wrap(
                    children: [
                      if (widget.onCaptionsChanged != null)
                        IconButton(
                          tooltip: widget.captions ? '关闭字幕' : '开启字幕',
                          isSelected: widget.captions,
                          icon: const Icon(Icons.closed_caption_outlined),
                          onPressed: () =>
                              widget.onCaptionsChanged!(!widget.captions),
                        ),
                      if (widget.onFullscreenChanged != null)
                        IconButton(
                          tooltip: widget.fullscreen ? '退出全屏' : '全屏',
                          icon: Icon(
                            widget.fullscreen
                                ? Icons.fullscreen_exit
                                : Icons.fullscreen,
                          ),
                          onPressed: () =>
                              widget.onFullscreenChanged!(!widget.fullscreen),
                        ),
                    ],
                  ),
              ],
            ),
            if (widget.onVolumeChanged != null)
              Row(
                children: [
                  IconButton(
                    tooltip: widget.volume == 0 ? '取消静音' : '静音',
                    onPressed: mute,
                    icon: Icon(
                      widget.volume == 0 ? Icons.volume_off : Icons.volume_up,
                    ),
                  ),
                  Expanded(
                    child: Semantics(
                      label: '音量',
                      child: Slider(
                        value: widget.volume,
                        onChanged: widget.onVolumeChanged,
                      ),
                    ),
                  ),
                ],
              ),
          ],
        ],
      ),
    );
  }
}

/// Searchable queue. Filtering never changes the selected ID or mutates items.
class AetherMediaQueue extends StatefulWidget {
  const AetherMediaQueue({
    super.key,
    required this.items,
    required this.selected,
    required this.onSelected,
    this.title = '播放队列',
    this.maxHeight = 260,
    this.container,
    this.searchable = true,
  });
  final List<AetherItem> items;
  final String? selected;
  final ValueChanged<String>? onSelected;
  final double maxHeight;
  final bool? container;
  final bool searchable;
  final String title;
  @override
  State<AetherMediaQueue> createState() => _QueueState();
}

class _QueueState extends State<AetherMediaQueue> {
  final query = TextEditingController();
  @override
  void dispose() {
    query.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final q = widget.searchable ? query.text.trim().toLowerCase() : '';
    final items = q.isEmpty
        ? widget.items
        : widget.items
              .where(
                (i) => '${i.title} ${i.description ?? ''}'
                    .toLowerCase()
                    .contains(q),
              )
              .toList();
    return AetherCard(
      container: widget.container,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        mainAxisSize: MainAxisSize.min,
        spacing: 12,
        children: [
          Wrap(
            alignment: WrapAlignment.spaceBetween,
            runSpacing: 6,
            spacing: 8,
            children: [
              Text(
                widget.title,
                style: Theme.of(context).textTheme.titleMedium,
              ),
              AetherBadge('${items.length} 项'),
            ],
          ),
          if (widget.searchable && widget.items.isNotEmpty)
            AetherTextField(
              '搜索队列',
              controller: query,
              onChanged: (_) => setState(() {}),
            ),
          AetherList(
            items: items,
            selected: widget.selected,
            onSelected: widget.onSelected,
            maxHeight: widget.maxHeight,
            container: false,
            empty: AetherEmptyState(
              widget.items.isEmpty ? '播放队列为空' : '没有匹配的内容',
              container: false,
              action: widget.items.isEmpty
                  ? null
                  : TextButton(
                      onPressed: () => setState(query.clear),
                      child: const Text('清空搜索'),
                    ),
            ),
          ),
        ],
      ),
    );
  }
}
