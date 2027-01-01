// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:material_ui/material_ui.dart';

import 'theme.dart';
import 'tokens.dart';

/// Pass the same controller to the child scroll view. Its owner disposes it.
class AetherScrollBar extends StatelessWidget {
  const AetherScrollBar({
    super.key,
    required this.controller,
    required this.child,
    this.alwaysVisible = false,
    this.interactive = true,
  });
  final ScrollController controller;
  final Widget child;
  final bool alwaysVisible, interactive;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return RawScrollbar(
      controller: controller,
      thumbVisibility: alwaysVisible,
      interactive: interactive,
      thumbColor: t
          .color(AetherRole.primary)
          .withValues(alpha: t.reducedTransparency ? 1 : .55),
      thickness: 6,
      crossAxisMargin: 2,
      mainAxisMargin: 2,
      radius: Radius.circular(t.microRadius),
      fadeDuration: t.fast,
      child: ScrollConfiguration(
        behavior: ScrollConfiguration.of(context).copyWith(scrollbars: false),
        child: child,
      ),
    );
  }
}

/// Draws a keyboard focus mark around focusable content without a new tab stop.
class AetherFocus extends StatefulWidget {
  const AetherFocus({super.key, required this.child});
  final Widget child;

  @override
  State<AetherFocus> createState() => _AetherFocusState();
}

class _AetherFocusState extends State<AetherFocus> {
  bool focused = false;
  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return Focus(
      canRequestFocus: false,
      skipTraversal: true,
      includeSemantics: false,
      onFocusChange: (value) => setState(() => focused = value),
      child: CustomPaint(
        foregroundPainter: focused
            ? _FocusCorner(
                t.color(AetherRole.primary),
                t.controlRadius,
                Directionality.of(context),
              )
            : null,
        child: widget.child,
      ),
    );
  }
}

class _FocusCorner extends CustomPainter {
  const _FocusCorner(this.color, this.radius, this.direction);
  final Color color;
  final double radius;
  final TextDirection direction;

  @override
  void paint(Canvas canvas, Size size) {
    if (size.shortestSide <= 2) return;
    final r = math.min(radius, size.shortestSide / 2 - 1);
    final y = size.height - 1;
    canvas.save();
    if (direction == TextDirection.rtl) {
      canvas.translate(size.width, 0);
      canvas.scale(-1, 1);
    }
    final stroke = Paint()
      ..color = color
      ..style = PaintingStyle.stroke
      ..strokeWidth = 2
      ..strokeCap = StrokeCap.round;
    canvas.drawPath(
      Path()
        ..moveTo(1, size.height / 2)
        ..lineTo(1, y - r)
        ..quadraticBezierTo(1, y, 1 + r, y)
        ..lineTo(size.width / 2, y),
      stroke,
    );
    canvas.restore();
  }

  @override
  bool shouldRepaint(_FocusCorner old) =>
      old.color != color || old.radius != radius || old.direction != direction;
}

enum AetherMotionEffect { fade, rise, scale }

/// Keeps the same child mounted across interruptions. An exiting child stops
/// accepting focus, pointer input and accessibility actions immediately.
class AetherMotion extends StatefulWidget {
  const AetherMotion({
    super.key,
    required this.child,
    this.shown = true,
    this.appear = false,
    this.collapse = true,
    this.effect = AetherMotionEffect.rise,
    this.onEntered,
    this.onExited,
  });
  final Widget child;
  final bool shown, appear, collapse;
  final AetherMotionEffect effect;
  final VoidCallback? onEntered, onExited;

  @override
  State<AetherMotion> createState() => _AetherMotionState();
}

class _AetherMotionState extends State<AetherMotion>
    with SingleTickerProviderStateMixin {
  late final controller = AnimationController(
    vsync: this,
    value: widget.shown && !widget.appear ? 1 : 0,
    duration: const Duration(milliseconds: AetherTokens.enter),
    reverseDuration: const Duration(milliseconds: AetherTokens.exit),
  );
  bool? reduced;
  int generation = 0;

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    final next = AetherTheme.of(context).reducedMotion;
    final first = reduced == null;
    reduced = next;
    if (first ? widget.appear && widget.shown : next && controller.isAnimating)
      _animate();
  }

  @override
  void didUpdateWidget(AetherMotion oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (widget.shown != oldWidget.shown) _animate();
  }

  void _animate() {
    final id = ++generation;
    final shown = widget.shown;
    void complete() {
      if (!mounted || generation != id) return;
      (shown ? widget.onEntered : widget.onExited)?.call();
    }

    if (reduced == true) {
      controller.value = shown ? 1 : 0;
      WidgetsBinding.instance.addPostFrameCallback((_) => complete());
    } else {
      final animation = shown ? controller.forward() : controller.reverse();
      animation.then((_) => complete());
    }
  }

  @override
  void dispose() {
    controller.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) => AnimatedBuilder(
    animation: controller,
    child: ExcludeFocus(
      excluding: !widget.shown,
      child: ExcludeSemantics(
        excluding: !widget.shown,
        child: IgnorePointer(ignoring: !widget.shown, child: widget.child),
      ),
    ),
    builder: (context, child) {
      final progress = Curves.easeOutCubic.transform(controller.value);
      final delta = 1 - progress;
      return ClipRect(
        clipBehavior: widget.collapse && progress < 1
            ? Clip.hardEdge
            : Clip.none,
        child: Align(
          heightFactor: widget.collapse ? progress : 1,
          widthFactor: 1,
          alignment: Alignment.topCenter,
          child: TickerMode(
            enabled: progress > 0,
            child: Opacity(
              opacity: progress,
              child: Transform.translate(
                offset: Offset(
                  0,
                  widget.effect == AetherMotionEffect.rise
                      ? delta * AetherTokens.rise
                      : 0,
                ),
                child: Transform.scale(
                  scale: widget.effect == AetherMotionEffect.scale
                      ? 1 - .035 * delta
                      : 1,
                  child: child,
                ),
              ),
            ),
          ),
        ),
      );
    },
  );
}
