// SPDX-License-Identifier: Apache-2.0
part of 'gallery.dart';

class _Playback {
  static const tracks = [
    (name: '环行轨迹', duration: 24),
    (name: '潮汐起伏', duration: 36),
    (name: '星系旋转', duration: 48),
  ];
  int index = 0;
  double fraction = 0;
  Duration get duration => Duration(seconds: tracks[index].duration);
}

class _MediaSample extends StatefulWidget {
  const _MediaSample(this.playback);
  final _Playback playback;
  @override
  State<_MediaSample> createState() => _MediaSampleState();
}

class _MediaSampleState extends State<_MediaSample>
    with SingleTickerProviderStateMixin {
  _Playback get state => widget.playback;
  late final clock = AnimationController(
    vsync: this,
    value: state.fraction,
    duration: state.duration,
    animationBehavior: AnimationBehavior.preserve,
  )..addListener(_tick);
  int lastSecond = -1;

  void _tick() {
    state.fraction = clock.value;
    final second = (clock.value * state.duration.inSeconds).floor();
    if (second != lastSecond || clock.isCompleted) {
      lastSecond = second;
      setState(() {});
    }
  }

  void _toggle() {
    if (clock.isAnimating) {
      clock.stop();
    } else {
      clock.forward(from: clock.isCompleted ? 0 : null);
    }
    setState(() {});
  }

  void _seek(double fraction) {
    final playing = clock.isAnimating;
    clock.value = fraction;
    if (playing && !clock.isCompleted) clock.forward();
    setState(() {});
  }

  void _choose(int index) {
    state.index = index % _Playback.tracks.length;
    clock.duration = state.duration;
    _seek(0);
  }

  @override
  void dispose() {
    clock.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final reduced = AetherTheme.of(context).reducedMotion;
    final sample = _Playback.tracks[state.index];
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      spacing: 14,
      children: [
        AetherVideoPlayer(
          sample.name,
          video: RepaintBoundary(
            child: AnimatedBuilder(
              animation: clock,
              builder: (context, _) => CustomPaint(
                painter: _Orbits(state.index, reduced ? 0.125 : clock.value),
              ),
            ),
          ),
          playing: clock.isAnimating,
          position: state.duration * clock.value,
          duration: state.duration,
          onPlayPause: _toggle,
          onSeek: (v) =>
              _seek(v.inMilliseconds / state.duration.inMilliseconds),
          onPrevious: () => _choose(state.index - 1),
          onNext: () => _choose(state.index + 1),
        ),
        AetherMediaQueue(
          items: [
            for (final (index, entry) in _Playback.tracks.indexed)
              AetherItem(
                '$index',
                entry.name,
                icon: state.index == index ? '▶' : '○',
                badge: '00:${entry.duration}',
              ),
          ],
          selected: '${state.index}',
          onSelected: (id) => _choose(int.parse(id)),
        ),
        Text(reduced ? '已开启减少动效。画面保持静止，时间轴仍可操作。' : '画面由 Flutter 本地绘制，无音轨。'),
      ],
    );
  }
}

/// A deterministic silent source so playback, scrubbing and switching entries
/// can be exercised offline without adding a decoder dependency.
class _Orbits extends CustomPainter {
  const _Orbits(this.scene, this.fraction);
  final int scene;
  final double fraction;

  @override
  void paint(Canvas canvas, Size size) {
    final rect = Offset.zero & size;
    final center = rect.center;
    final radius = size.shortestSide;
    final time = fraction * math.pi * 2;
    final accent = const [
      Color(0xff9adeff),
      Color(0xff99f1cf),
      Color(0xffffb791),
    ][scene];
    canvas.drawRect(
      rect,
      Paint()
        ..shader = const LinearGradient(
          begin: Alignment.topLeft,
          end: Alignment.bottomRight,
          colors: [Color(0xff193f65), Color(0xff0d1a38), Color(0xff24224c)],
        ).createShader(rect),
    );
    final dot = Paint();
    for (int i = 0; i < 90; i++) {
      final p = Offset(
        (i * 37.13) % 100 / 100 * size.width,
        (i * i * 13.91) % 100 / 100 * size.height,
      );
      canvas.drawCircle(
        p,
        i % 5 == 0 ? 1.15 : .65,
        dot..color = accent.withValues(alpha: .4 + .24 * math.sin(i + time)),
      );
    }
    if (scene == 1) {
      for (int i = 0; i < 16; i++) {
        final path = Path();
        for (int x = 0; x <= 120; x++) {
          final dx = x / 120;
          final dy =
              .5 +
              .11 * math.sin(dx * math.pi * 3 + time * 2 + i * .14) +
              .13 * math.cos(dx * math.pi * 2 - time + i * .1) +
              (i - 8) * .021;
          if (x == 0) {
            path.moveTo(0, dy * size.height);
          } else {
            path.lineTo(size.width * dx, dy * size.height);
          }
        }
        canvas.drawPath(
          path,
          Paint()
            ..style = PaintingStyle.stroke
            ..strokeWidth = 1.5
            ..color = accent.withValues(alpha: .18 + i * .036),
        );
      }
      return;
    }
    canvas.save();
    canvas.translate(center.dx, center.dy);
    canvas.rotate(-.34 + (scene == 2 ? time : 0));
    void sphere(Offset c, double r, Color color) {
      final shape = Rect.fromCircle(center: c, radius: r);
      canvas.drawCircle(
        c,
        r,
        Paint()
          ..shader = RadialGradient(
            center: const Alignment(-.43, -.55),
            radius: .86,
            colors: [
              const Color(0xfff7ffff),
              color,
              Color.lerp(color, const Color(0xff11142d), .84)!,
            ],
            stops: const [0, .4, 1],
          ).createShader(shape),
      );
    }

    canvas.drawCircle(
      Offset.zero,
      radius * .44,
      Paint()
        ..shader =
            RadialGradient(
              colors: [
                accent.withValues(alpha: .33),
                accent.withValues(alpha: 0),
              ],
            ).createShader(
              Rect.fromCircle(center: Offset.zero, radius: radius * .44),
            ),
    );
    sphere(Offset.zero, radius * .13, accent);
    for (int i = 0; i < 4; i++) {
      final rx = radius * (.255 + i * .122);
      final ry = rx * .52;
      final angle = time * (4 - i) + i * 2.36 + .65;
      canvas.drawOval(
        Rect.fromCenter(center: Offset.zero, width: 2 * rx, height: 2 * ry),
        Paint()
          ..color = accent.withValues(alpha: .36)
          ..style = PaintingStyle.stroke
          ..strokeWidth = 1,
      );
      sphere(
        Offset(rx * math.cos(angle), ry * math.sin(angle)),
        radius * (.022 + i * .006),
        i.isEven ? const Color(0xffffcda2) : accent,
      );
    }
    canvas.restore();
  }

  @override
  bool shouldRepaint(_Orbits old) =>
      scene != old.scene || fraction != old.fraction;
}
