// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'theme.dart';
import 'tokens.dart';

/// Controlled one-based pagination. A zero count disables both arrows.
/// A stale page after filtering is clamped without firing a callback.
class AetherPagination extends StatefulWidget {
  const AetherPagination({
    super.key,
    required this.currentPage,
    required this.pageCount,
    required this.onSelected,
  }) : assert(pageCount >= 0);

  final int currentPage, pageCount;
  final ValueChanged<int>? onSelected;

  @override
  State<AetherPagination> createState() => _PaginationState();
}

class _PaginationState extends State<AetherPagination> {
  final _previous = FocusNode();
  final _next = FocusNode();

  @override
  void didUpdateWidget(AetherPagination oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (widget.pageCount <= 1 || widget.onSelected == null) return;
    // At either boundary the focused arrow may become disabled. The other
    // button can accept focus once both have applied their enabled state.
    final disablingPrevious = _previous.hasFocus && widget.currentPage <= 1;
    final disablingNext =
        _next.hasFocus && widget.currentPage >= widget.pageCount;
    if (disablingPrevious || disablingNext) {
      WidgetsBinding.instance.addPostFrameCallback((_) {
        if (mounted) (disablingPrevious ? _next : _previous).requestFocus();
      });
    }
  }

  @override
  void dispose() {
    _previous.dispose();
    _next.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final pageCount = widget.pageCount;
    final currentPage = widget.currentPage;
    final onSelected = widget.onSelected;
    final page = pageCount == 0 ? 0 : currentPage.clamp(1, pageCount);
    final count = math.min(5, pageCount);
    final start = math.max(1, math.min(page - 2, pageCount - count + 1));
    final direction = Directionality.of(context) == TextDirection.rtl ? -1 : 1;
    final height = math.max(44.0, t.controlHeight);
    final font = Theme.of(context).textTheme.labelLarge!;
    final layout = TextPainter(
      text: TextSpan(text: '8' * pageCount.toString().length, style: font),
      textDirection: Directionality.of(context),
      textScaler: MediaQuery.textScalerOf(context),
    )..layout();
    final width = math.max(height, layout.width.ceilToDouble() + 16);
    layout.dispose();

    void go(int next) {
      if (next >= 1 && next <= pageCount && next != page) {
        onSelected?.call(next);
      }
    }

    Widget button(int number) {
      final active = number == page;
      return Semantics(
        selected: active,
        label: '第 $number 页',
        child: SizedBox(
          width: width,
          child: TextButton(
            onPressed: onSelected == null ? null : () => go(number),
            style: TextButton.styleFrom(
              minimumSize: Size(width, height),
              padding: EdgeInsets.zero,
              shape: RoundedRectangleBorder(
                borderRadius: BorderRadius.circular(t.controlRadius),
              ),
              backgroundColor: active
                  ? t.color(AetherRole.primary)
                  : Colors.transparent,
              foregroundColor: t.color(
                active ? AetherRole.onPrimary : AetherRole.text,
              ),
              animationDuration: t.fast,
            ),
            child: ExcludeSemantics(child: Text('$number')),
          ),
        ),
      );
    }

    return Focus(
      canRequestFocus: false,
      onKeyEvent: (node, event) {
        if (event is KeyUpEvent || onSelected == null) {
          return KeyEventResult.ignored;
        }
        final key = event.logicalKey;
        if (key == LogicalKeyboardKey.arrowLeft) {
          go(page - direction);
        } else if (key == LogicalKeyboardKey.arrowRight) {
          go(page + direction);
        } else if (key == LogicalKeyboardKey.home) {
          go(1);
        } else if (key == LogicalKeyboardKey.end) {
          go(pageCount);
        } else {
          return KeyEventResult.ignored;
        }
        return KeyEventResult.handled;
      },
      child: LayoutBuilder(
        builder: (context, box) {
          final compact =
              count == 0 || box.maxWidth < 100 + count * (width + 4);
          return Semantics(
            container: true,
            explicitChildNodes: true,
            label: '第 $page 页，共 $pageCount 页',
            liveRegion: true,
            child: Wrap(
              alignment: WrapAlignment.center,
              crossAxisAlignment: WrapCrossAlignment.center,
              spacing: 4,
              children: [
                IconButton(
                  focusNode: _previous,
                  tooltip: '上一页',
                  icon: const Icon(Icons.chevron_left),
                  onPressed: onSelected != null && page > 1
                      ? () => go(page - 1)
                      : null,
                ),
                if (compact)
                  ExcludeSemantics(
                    child: Text('$page / $pageCount', style: font),
                  )
                else
                  for (var n = start; n < start + count; n++) button(n),
                IconButton(
                  focusNode: _next,
                  tooltip: '下一页',
                  icon: const Icon(Icons.chevron_right),
                  onPressed: onSelected != null && page < pageCount
                      ? () => go(page + 1)
                      : null,
                ),
              ],
            ),
          );
        },
      ),
    );
  }
}
