// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;
import 'dart:ui' show SemanticsRole;

import 'package:material_ui/material_ui.dart';

import 'theme.dart';
import 'tokens.dart';

/// A decorative placeholder. Announce progress once on the surrounding group.
class AetherSkeleton extends StatelessWidget {
  const AetherSkeleton({
    super.key,
    this.width,
    this.height,
    this.circle = false,
    this.running = true,
  }) : assert(width == null || width > 0),
       assert(height == null || height > 0);

  final double? width, height;
  final bool circle, running;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final diameter = width ?? height ?? 40;
    return ExcludeSemantics(
      child: _Loop(
        running: running && !t.reducedMotion,
        duration: const Duration(milliseconds: 1560),
        child: Container(
          width: circle ? diameter : width ?? 160,
          height: circle ? diameter : height ?? 14,
          decoration: BoxDecoration(
            shape: circle ? BoxShape.circle : BoxShape.rectangle,
            borderRadius: circle ? null : BorderRadius.circular(t.microRadius),
            color: t.color(AetherRole.primary).withValues(alpha: .14),
          ),
        ),
        builder: (context, animation, child) =>
            FadeTransition(opacity: animation.drive(_pulse), child: child),
      ),
    );
  }

  static final _pulse = TweenSequence<double>([
    for (final ends in [(1.0, .45), (.45, 1.0)])
      TweenSequenceItem(
        tween: Tween(
          begin: ends.$1,
          end: ends.$2,
        ).chain(CurveTween(curve: Curves.easeInOutSine)),
        weight: 1,
      ),
  ]);
}

/// Indeterminate progress. A static ring remains visible when motion is off.
class AetherSpinner extends StatelessWidget {
  const AetherSpinner({
    super.key,
    this.size = 30,
    this.running = true,
    this.label = '加载中',
  }) : assert(size > 0);

  final double size;
  final bool running;
  final String label;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return Semantics(
      role: SemanticsRole.loadingSpinner,
      label: label,
      liveRegion: running,
      child: _Loop(
        running: running && !t.reducedMotion,
        duration: const Duration(seconds: 1),
        builder: (context, animation, child) =>
            RotationTransition(turns: animation, child: child),
        child: CustomPaint(
          size: Size.square(size),
          painter: _Ring(t.color(AetherRole.primary)),
        ),
      ),
    );
  }
}

class _Ring extends CustomPainter {
  const _Ring(this.color);
  final Color color;

  @override
  void paint(Canvas canvas, Size size) {
    final d = size.shortestSide;
    final brush = Paint()
      ..strokeCap = StrokeCap.round
      ..strokeWidth = d * .105;
    canvas.save();
    canvas.translate(size.width / 2, size.height / 2);
    for (var i = 0; i < 10; i++) {
      brush.color = color.withValues(alpha: .18 + i * .09);
      canvas.drawLine(Offset(0, -d * .31), Offset(0, -d * .44), brush);
      canvas.rotate(math.pi / 5);
    }
    canvas.restore();
  }

  @override
  bool shouldRepaint(_Ring oldDelegate) => color != oldDelegate.color;
}

class _Loop extends StatefulWidget {
  const _Loop({
    required this.running,
    required this.duration,
    required this.builder,
    required this.child,
  });
  final bool running;
  final Duration duration;
  final Widget Function(BuildContext, Animation<double>, Widget) builder;
  final Widget child;

  @override
  State<_Loop> createState() => _LoopState();
}

class _LoopState extends State<_Loop> with SingleTickerProviderStateMixin {
  late final _animation = AnimationController(
    vsync: this,
    duration: widget.duration,
  );

  @override
  void initState() {
    super.initState();
    _sync();
  }

  @override
  void didUpdateWidget(_Loop oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.running != widget.running) _sync();
  }

  void _sync() {
    if (widget.running) {
      if (!_animation.isAnimating) _animation.repeat();
    } else if (_animation.isAnimating) {
      _animation.reset();
    }
  }

  @override
  Widget build(BuildContext context) =>
      widget.builder(context, _animation, widget.child);

  @override
  void dispose() {
    _animation.dispose();
    super.dispose();
  }
}
