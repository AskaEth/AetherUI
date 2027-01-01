// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'collections.dart';
import 'content_state.dart';
import 'theme.dart';
import 'tokens.dart';
import 'widgets.dart';

enum AetherChartKind { line, area, bar }

@immutable
class AetherSeries {
  const AetherSeries(this.name, this.values, {this.color});
  final String name;
  final List<num?> values;
  final Color? color;
  num? at(int index) {
    if (index < 0 || index >= values.length) return null;
    final value = values[index];
    return value != null && value.isFinite ? value : null;
  }
}

/// A series may have gaps. Each null or non-finite value breaks the path.
/// Pass a new series list after updating data.
class AetherChart extends StatefulWidget {
  const AetherChart(
    this.title, {
    super.key,
    required this.series,
    this.labels = const [],
    this.unit = '',
    this.kind = AetherChartKind.line,
    this.height = 222,
    this.selectedIndex,
    this.onChanged,
    this.onActivated,
    this.showTable = true,
    this.container,
    this.animate = true,
  }) : assert(height >= 100 && height < double.infinity);

  final String title, unit;
  final List<AetherSeries> series;
  final List<String> labels;
  final AetherChartKind kind;
  final double height;
  final int? selectedIndex;
  final ValueChanged<int>? onChanged, onActivated;
  final bool? container;
  final bool showTable, animate;

  @override
  State<AetherChart> createState() => _ChartState();
}

class _ChartState extends State<AetherChart> {
  final focus = FocusNode();
  int? cursor;
  bool table = false;
  late _Domain? domain;

  @override
  void initState() {
    super.initState();
    domain = _Domain.read(widget.series, widget.kind);
  }

  @override
  void didUpdateWidget(AetherChart oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.series != widget.series || oldWidget.kind != widget.kind) {
      domain = _Domain.read(widget.series, widget.kind);
      if ((cursor ?? -1) >= (domain?.count ?? 0)) cursor = null;
    }
  }

  @override
  void dispose() {
    focus.dispose();
    super.dispose();
  }

  String label(int i) =>
      i < widget.labels.length ? widget.labels[i] : '${i + 1}';
  String value(AetherSeries s, int i) {
    final n = s.at(i);
    return n == null ? '—' : '$n${widget.unit}';
  }

  int get index {
    final last = (domain?.count ?? 1) - 1;
    return (widget.selectedIndex ?? cursor ?? last).clamp(0, last);
  }

  void select(int i) {
    if (domain == null || index == i) return;
    if (widget.selectedIndex == null) setState(() => cursor = i);
    widget.onChanged?.call(i);
  }

  KeyEventResult key(FocusNode _, KeyEvent e) {
    if (e is KeyUpEvent || domain == null) return KeyEventResult.ignored;
    final last = domain!.count - 1;
    final target = switch (e.logicalKey) {
      LogicalKeyboardKey.arrowLeft => math.max(0, index - 1),
      LogicalKeyboardKey.arrowRight => math.min(last, index + 1),
      LogicalKeyboardKey.home => 0,
      LogicalKeyboardKey.end => last,
      _ => null,
    };
    if (target != null) {
      select(target);
      return KeyEventResult.handled;
    }
    if (widget.onActivated != null &&
        (e.logicalKey == LogicalKeyboardKey.enter ||
            e.logicalKey == LogicalKeyboardKey.space)) {
      if (e is KeyDownEvent) widget.onActivated!(index);
      return KeyEventResult.handled;
    }
    return KeyEventResult.ignored;
  }

  Widget plot(AetherTheme t, _Domain d, List<Color> colors) {
    final at = index;
    final scaler = MediaQuery.textScalerOf(context);
    String describe(int i) => [
      label(i),
      for (final s in widget.series) '${s.name} ${value(s, i)}',
    ].join('，');
    return Semantics(
      label: widget.title,
      value: describe(at),
      increasedValue: at + 1 < d.count ? describe(at + 1) : null,
      decreasedValue: at > 0 ? describe(at - 1) : null,
      onIncrease: at + 1 < d.count ? () => select(at + 1) : null,
      onDecrease: at > 0 ? () => select(at - 1) : null,
      onTap: widget.onActivated == null ? null : () => widget.onActivated!(at),
      child: Focus(
        focusNode: focus,
        onKeyEvent: key,
        onFocusChange: (_) => setState(() {}),
        child: AnimatedContainer(
          duration: t.fast,
          decoration: BoxDecoration(
            border: Border.all(
              color: focus.hasFocus
                  ? t.color(AetherRole.primary)
                  : Colors.transparent,
              width: 2,
            ),
            borderRadius: BorderRadius.circular(t.controlRadius),
          ),
          child: LayoutBuilder(
            builder: (context, box) {
              final size = Size(box.maxWidth, widget.height);
              final painter = _Plot(
                domain: d,
                series: widget.series,
                kind: widget.kind,
                colors: colors,
                theme: t,
                scaler: scaler,
                labelStyle: Theme.of(context).textTheme.bodySmall,
                labels: widget.labels,
                selected: at,
              );
              int nearest(Offset local) => painter.nearest(size, local.dx);
              return MouseRegion(
                cursor: SystemMouseCursors.precise,
                onHover: (event) => select(nearest(event.localPosition)),
                child: GestureDetector(
                  behavior: HitTestBehavior.opaque,
                  excludeFromSemantics: true,
                  onTapUp: (e) {
                    focus.requestFocus();
                    final i = nearest(e.localPosition);
                    select(i);
                    widget.onActivated?.call(i);
                  },
                  onHorizontalDragUpdate: (e) =>
                      select(nearest(e.localPosition)),
                  child: TweenAnimationBuilder<double>(
                    key: ValueKey(widget.kind),
                    tween: Tween(
                      begin: widget.animate && !t.reducedMotion ? 0.35 : 1,
                      end: 1,
                    ),
                    duration: widget.animate ? t.slow : Duration.zero,
                    builder: (context, opacity, child) =>
                        Opacity(opacity: opacity, child: child),
                    child: RepaintBoundary(
                      child: CustomPaint(size: size, painter: painter),
                    ),
                  ),
                ),
              );
            },
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final d = domain;
    if (d == null)
      return AetherEmptyState(
        '暂无数据',
        description: widget.title,
        container: widget.container,
      );
    const roles = [
      AetherRole.primary,
      AetherRole.success,
      AetherRole.warning,
      AetherRole.danger,
    ];
    final colors = [
      for (final (i, s) in widget.series.indexed)
        s.color ?? t.color(roles[i % roles.length]),
    ];
    return AetherCard(
      container: widget.container,
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        mainAxisSize: MainAxisSize.min,
        spacing: 10,
        children: [
          Wrap(
            alignment: WrapAlignment.spaceBetween,
            crossAxisAlignment: WrapCrossAlignment.center,
            spacing: 8,
            children: [
              Text(
                widget.title,
                style: Theme.of(context).textTheme.titleMedium,
              ),
              if (widget.showTable)
                TextButton(
                  onPressed: () => setState(() => table = !table),
                  child: Text(table ? '隐藏数据' : '查看数据'),
                ),
            ],
          ),
          plot(t, d, colors),
          Wrap(
            spacing: 16,
            runSpacing: 6,
            crossAxisAlignment: WrapCrossAlignment.center,
            children: [
              Text(
                label(index),
                style: const TextStyle(fontWeight: FontWeight.w600),
              ),
              for (final (i, s) in widget.series.indexed)
                Row(
                  mainAxisSize: MainAxisSize.min,
                  spacing: 6,
                  children: [
                    Icon(Icons.circle, size: 10, color: colors[i]),
                    Flexible(child: Text('${s.name}  ${value(s, index)}')),
                  ],
                ),
            ],
          ),
          if (widget.showTable && table)
            AetherTable<int>(
              columns: [
                AetherColumn('axis', '项目', text: label),
                for (final (i, s) in widget.series.indexed)
                  AetherColumn(
                    '$i',
                    s.name,
                    numeric: true,
                    text: (x) => value(s, x),
                  ),
              ],
              maxHeight: 200,
              rows: List.generate(d.count, (i) => i),
              selectedIndex: index,
              onSelected: select,
            ),
        ],
      ),
    );
  }
}

/// Compact non-interactive trend for a statistic or list item.
class AetherSparkline extends StatelessWidget {
  const AetherSparkline(
    this.values, {
    super.key,
    this.label = '趋势',
    this.height = 48,
    this.color,
    this.kind = AetherChartKind.line,
  }) : assert(height > 0 && height < double.infinity);
  final List<num?> values;
  final String label;
  final double height;
  final Color? color;
  final AetherChartKind kind;
  @override
  Widget build(BuildContext context) {
    final series = [AetherSeries(label, values)];
    final d = _Domain.read(series, kind);
    final t = AetherTheme.of(context);
    return Semantics(
      label: label,
      image: true,
      value: d == null
          ? '暂无数据'
          : '最低 ${d.min}，最高 ${d.max}，末值 ${series.first.at(values.length - 1) ?? '—'}',
      child: SizedBox(
        height: height,
        child: CustomPaint(
          size: Size(140, height),
          painter: d == null
              ? null
              : _Plot(
                  domain: d,
                  series: series,
                  kind: kind,
                  colors: [color ?? t.color(AetherRole.primary)],
                  theme: t,
                  scaler: TextScaler.noScaling,
                  labels: const [],
                ),
        ),
      ),
    );
  }
}

// Normalize before subtraction so even opposite finite double extremes fit.
class _Domain {
  const _Domain(
    this.count,
    this.min,
    this.max,
    this.scale,
    this.low,
    this.high,
    this.intervals,
  );
  final int count;
  final num min, max;
  final double scale, low, high;
  final int intervals;
  static _Domain? read(List<AetherSeries> series, AetherChartKind kind) {
    int count = 0;
    num min = double.infinity, max = double.negativeInfinity;
    for (final line in series) {
      count = math.max(count, line.values.length);
      for (final n in line.values) {
        if (n == null || !n.isFinite) continue;
        min = math.min(min, n);
        max = math.max(max, n);
      }
    }
    if (!min.isFinite) return null;
    final magnitude = math.max(min.toDouble().abs(), max.toDouble().abs());
    final scale = magnitude > 0 ? magnitude : 1.0;
    double low = min / scale, high = max / scale;
    if (kind != AetherChartKind.line) {
      low = math.min(0, low);
      high = math.max(0, high);
    }
    if (high == low) {
      low -= .1;
      high += .1;
      if (!(low * scale).isFinite) low = -1;
      if (!(high * scale).isFinite) high = 1;
    }
    final rawStep = (high - low) * .25 * scale;
    if (rawStep.isFinite && rawStep > 0) {
      final power = math
          .pow(10.0, (math.log(rawStep) / math.ln10).floor())
          .toDouble();
      for (final factor in [1, 2, 2.5, 3, 5, 10]) {
        final step = power * factor;
        if (!step.isFinite || step < rawStep) continue;
        final first = (low * scale / step).floor();
        final last = (high * scale / step).ceil();
        final bottom = first * step, top = last * step;
        if (bottom.isFinite &&
            top.isFinite &&
            bottom < top &&
            last - first <= 8) {
          return _Domain(
            count,
            min,
            max,
            scale,
            bottom / scale,
            top / scale,
            last - first,
          );
        }
      }
    }
    return _Domain(count, min, max, scale, low, high, 4);
  }
}

class _Plot extends CustomPainter {
  const _Plot({
    required this.domain,
    required this.series,
    required this.kind,
    required this.colors,
    required this.theme,
    required this.scaler,
    this.labelStyle,
    required this.labels,
    this.selected,
  });
  final _Domain domain;
  final List<AetherSeries> series;
  final AetherChartKind kind;
  final List<Color> colors;
  final AetherTheme theme;
  final TextScaler scaler;
  final TextStyle? labelStyle;
  final List<String> labels;
  final int? selected;
  bool get compact => selected == null;
  Rect area(Size size) {
    if (compact)
      return Rect.fromLTWH(
        3,
        3,
        math.max(0, size.width - 6),
        math.max(0, size.height - 6),
      );
    final left = math.min(size.width * .31, scaler.scale(12) * 4.6);
    final margin = math.min(scaler.scale(12) * 1.7, size.height * .24);
    return Rect.fromLTRB(
      left,
      margin * .6,
      math.max(left, size.width - 6),
      size.height - margin - 4,
    );
  }

  double unit(Rect plot) => plot.width / domain.count;
  double x(Rect plot, int i) => plot.left + unit(plot) * (i + .5);
  int nearest(Size size, double dx) {
    final plot = area(size);
    if (plot.width <= 0) return 0;
    return ((dx - plot.left) / unit(plot)).floor().clamp(0, domain.count - 1);
  }

  double y(Rect plot, num n) =>
      plot.bottom -
      plot.height *
          ((n / domain.scale - domain.low) / (domain.high - domain.low)).clamp(
            0,
            1,
          );
  String number(double n) {
    if (n.abs() < 1e-12) return '0';
    final raw = n * domain.scale;
    if (raw.abs() >= 10000 || raw.abs() < .01)
      return raw.toStringAsExponential(1);
    return raw.toStringAsFixed(2).replaceFirst(RegExp(r'\.?0+$'), '');
  }

  void text(
    Canvas canvas,
    String label,
    Offset center,
    double width, {
    bool right = false,
  }) {
    if (width <= 0) return;
    final tp = TextPainter(
      text: TextSpan(
        text: label,
        style: (labelStyle ?? const TextStyle()).copyWith(
          fontSize: 11,
          color: theme.color(AetherRole.muted),
        ),
      ),
      textScaler: scaler,
      maxLines: 1,
      ellipsis: '…',
      textDirection: TextDirection.ltr,
    )..layout(maxWidth: width);
    tp.paint(
      canvas,
      Offset(center.dx - tp.width / (right ? 1 : 2), center.dy - tp.height / 2),
    );
    tp.dispose();
  }

  @override
  void paint(Canvas canvas, Size size) {
    final plot = area(size);
    if (plot.isEmpty) return;
    canvas.save();
    canvas.clipRect(Offset.zero & size);
    final grid = Paint()
      ..strokeWidth = 1
      ..color = theme.color(AetherRole.border);
    if (!compact) {
      final divisions = (plot.height / (scaler.scale(12) * 2.2)).floor().clamp(
        1,
        domain.intervals,
      );
      for (int i = 0; i <= divisions; i++) {
        final fraction = i / divisions;
        final dy = plot.bottom - fraction * plot.height;
        canvas.drawLine(Offset(plot.left, dy), Offset(plot.right, dy), grid);
        text(
          canvas,
          number(domain.low + (domain.high - domain.low) * fraction),
          Offset(plot.left - 7, dy),
          plot.left - 8,
          right: true,
        );
      }
      final stride = (scaler.scale(12) * 3.7 / unit(plot)).ceil().clamp(
        1,
        domain.count,
      );
      for (int i = 0; i < domain.count; i += stride) {
        final dx = x(plot, i);
        final half = math.min(
          stride * unit(plot) * .46,
          math.min(dx, size.width - dx),
        );
        text(
          canvas,
          i < labels.length ? labels[i] : '${i + 1}',
          Offset(dx, (plot.bottom + size.height) / 2),
          2 * half,
        );
      }
      final marker = x(plot, selected!);
      canvas.drawLine(
        Offset(marker, plot.top),
        Offset(marker, plot.bottom),
        Paint()..color = theme.color(AetherRole.muted).withValues(alpha: .48),
      );
    }
    final base = y(plot, 0);
    if (domain.low < 0 && domain.high > 0 && !compact) {
      canvas.drawLine(
        Offset(plot.left, base),
        Offset(plot.right, base),
        Paint()..color = theme.color(AetherRole.line),
      );
    }
    for (final (j, s) in series.indexed) {
      final color = colors[j];
      final pen = Paint()
        ..color = color
        ..style = PaintingStyle.stroke
        ..strokeWidth = compact ? 1.7 : 2.4
        ..strokeJoin = StrokeJoin.round
        ..strokeCap = StrokeCap.round;
      final fill = Paint()..color = color;
      final group = unit(plot) * .72;
      final bar = group / series.length;
      Path? path;
      double first = 0, firstY = 0, last = 0;
      void finish() {
        final p = path;
        if (p == null) return;
        if (kind == AetherChartKind.area) {
          final area = Path.from(p)
            ..lineTo(last, base)
            ..lineTo(first, base)
            ..close();
          canvas.drawPath(area, Paint()..color = color.withValues(alpha: .14));
        }
        canvas.drawPath(p, pen);
        if (first == last) canvas.drawCircle(Offset(first, firstY), 2.5, fill);
        path = null;
      }

      for (int i = 0; i < s.values.length; i++) {
        final v = s.at(i);
        if (v == null) {
          finish();
          continue;
        }
        final dx = x(plot, i), dy = y(plot, v);
        if (kind == AetherChartKind.bar) {
          final start = dx - group / 2 + j * bar;
          final rect = Rect.fromLTRB(
            start,
            math.min(dy, base),
            start + bar * .88,
            math.max(dy, base),
          );
          canvas.drawRRect(
            RRect.fromRectAndRadius(
              rect,
              Radius.circular(math.min(4, theme.microRadius)),
            ),
            fill
              ..color = color.withValues(
                alpha: compact || i == selected ? 1 : .66,
              ),
          );
        } else {
          if (path == null) {
            first = dx;
            firstY = dy;
            path = Path()..moveTo(dx, dy);
          } else {
            path!.lineTo(dx, dy);
          }
          last = dx;
          if (!compact && domain.count <= 24)
            canvas.drawCircle(Offset(dx, dy), 3, fill);
        }
      }
      finish();
      if (!compact && kind != AetherChartKind.bar && s.at(selected!) != null) {
        final point = Offset(x(plot, selected!), y(plot, s.at(selected!)!));
        canvas.drawCircle(point, 5, fill);
        canvas.drawCircle(
          point,
          2.5,
          Paint()..color = theme.color(AetherRole.surface),
        );
      }
    }
    canvas.restore();
  }

  @override
  bool shouldRepaint(_Plot old) =>
      old.domain != domain ||
      old.selected != selected ||
      old.kind != kind ||
      old.theme != theme ||
      old.scaler != scaler ||
      old.labelStyle != labelStyle ||
      old.series != series ||
      old.labels != labels;
}
