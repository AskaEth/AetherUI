// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'data_rows.dart';
import 'interaction.dart';
import 'theme.dart';
import 'tokens.dart';

Widget _surface(BuildContext context, bool? container, Widget child) {
  final t = AetherTheme.of(context);
  final fill = Color.alphaBlend(
    t.color(AetherRole.surface).withValues(alpha: t.opacity),
    t.color(AetherRole.soft),
  );
  return Material(
    animationDuration: t.fast,
    color: t.showsContainer(container) ? fill : Colors.transparent,
    borderRadius: BorderRadius.circular(t.controlRadius),
    clipBehavior: Clip.antiAlias,
    child: ScrollConfiguration(
      behavior: ScrollConfiguration.of(context).copyWith(scrollbars: false),
      child: child,
    ),
  );
}

/// A single-select list with stable item IDs and a lazily built viewport.
/// Supply unique IDs. Selection is controlled by the parent.
class AetherList extends StatelessWidget {
  const AetherList({
    super.key,
    required this.items,
    this.selected,
    this.onSelected,
    this.container,
    this.maxHeight = 320,
    this.empty,
  }) : assert(maxHeight > 0);

  final List<AetherItem> items;
  final String? selected;
  final ValueChanged<String>? onSelected;
  final bool? container;
  final double maxHeight;
  final Widget? empty;

  @override
  Widget build(BuildContext context) {
    if (items.isEmpty) return empty ?? const SizedBox.shrink();
    final t = AetherTheme.of(context);
    final scale = MediaQuery.textScalerOf(context);
    final hasDetails = items.any((item) => item.description != null);
    final extent = math.max(
      t.controlHeight + 8,
      20 + scale.scale(15) * 1.4 + (hasDetails ? scale.scale(13) * 1.4 + 2 : 0),
    );
    return _surface(
      context,
      container,
      ConstrainedBox(
        constraints: BoxConstraints(maxHeight: maxHeight),
        child: DataRows(
          count: items.length,
          extent: extent.ceilToDouble(),
          selected: selected == null
              ? -1
              : items.indexWhere((i) => i.id == selected),
          enabled: (i) => items[i].enabled,
          onActivate: onSelected == null
              ? null
              : (i) => onSelected!(items[i].id),
          builder: (context, i) {
            final item = items[i];
            final active = item.id == selected;
            final muted = t.color(AetherRole.muted);
            return DefaultTextStyle.merge(
              maxLines: 1,
              overflow: TextOverflow.ellipsis,
              style: TextStyle(color: muted, fontSize: 13, height: 1.4),
              child: Padding(
                padding: const EdgeInsetsDirectional.only(start: 10, end: 14),
                child: Row(
                  spacing: 10,
                  children: [
                    if (item.icon != null)
                      ExcludeSemantics(
                        child: SizedBox(
                          width: 28,
                          child: Text(
                            item.glyph,
                            textAlign: TextAlign.center,
                            style: TextStyle(
                              fontSize: 16,
                              color: t.color(AetherRole.primary),
                            ),
                          ),
                        ),
                      ),
                    Expanded(
                      flex: 3,
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        mainAxisAlignment: MainAxisAlignment.center,
                        spacing: 2,
                        children: [
                          Text(
                            item.title,
                            style: TextStyle(
                              fontSize: 15,
                              fontWeight: FontWeight.w600,
                              color: t.color(
                                active ? AetherRole.primary : AetherRole.text,
                              ),
                            ),
                          ),
                          if (item.description != null) Text(item.description!),
                        ],
                      ),
                    ),
                    if (item.badge != null)
                      Flexible(
                        child: Align(
                          alignment: AlignmentDirectional.centerEnd,
                          child: Text(item.badge!),
                        ),
                      ),
                  ],
                ),
              ),
            );
          },
        ),
      ),
    );
  }
}

/// A text column. Width is a minimum, shared across header and body.
@immutable
class AetherColumn<T> {
  const AetherColumn(
    this.id,
    this.title, {
    required this.text,
    this.width = 112,
    this.numeric = false,
    this.sortable = true,
  }) : assert(width >= 64 && width < double.infinity);

  final String id, title;
  final String Function(T row) text;
  final double width;
  final bool numeric, sortable;
}

/// A controlled table. Sort the full dataset in onSort before slicing a page.
/// Pass a selectedIndex relative to the supplied page, or -1 for no selection.
class AetherTable<T> extends StatefulWidget {
  const AetherTable({
    super.key,
    required this.columns,
    required this.rows,
    this.sortKey,
    this.descending = false,
    this.onSort,
    this.selectedIndex = -1,
    this.onSelected,
    this.maxHeight = 320,
    this.container,
    this.empty,
  }) : assert(maxHeight > 0);

  final List<AetherColumn<T>> columns;
  final List<T> rows;
  final String? sortKey;
  final bool descending;
  final void Function(String id, bool descending)? onSort;
  final int selectedIndex;
  final ValueChanged<T>? onSelected;
  final double maxHeight;
  final bool? container;
  final Widget? empty;

  @override
  State<AetherTable<T>> createState() => _AetherTableState<T>();
}

class _AetherTableState<T> extends State<AetherTable<T>> {
  final _scroll = ScrollController();

  KeyEventResult _key(FocusNode node, KeyEvent event) {
    final key = event.logicalKey;
    if (event is KeyUpEvent ||
        !_scroll.hasClients ||
        (key != LogicalKeyboardKey.arrowLeft &&
            key != LogicalKeyboardKey.arrowRight)) {
      return KeyEventResult.ignored;
    }
    final forward =
        (key == LogicalKeyboardKey.arrowRight) ==
        (Directionality.of(context) == TextDirection.ltr);
    final end = _scroll.position.maxScrollExtent;
    if (end <= 0) return KeyEventResult.ignored;
    _scroll.jumpTo((_scroll.offset + (forward ? 112 : -112)).clamp(0.0, end));
    return KeyEventResult.handled;
  }

  Widget _heading(AetherColumn<T> col, AetherTheme t) {
    final sorted = widget.sortKey == col.id;
    final sortable = col.sortable && widget.onSort != null;
    final ink = t.color(sorted ? AetherRole.primary : AetherRole.text);
    return Semantics(
      header: true,
      value: sorted ? (widget.descending ? '降序' : '升序') : null,
      child: InkWell(
        onTap: !sortable
            ? null
            : () => widget.onSort!(col.id, sorted && !widget.descending),
        child: Padding(
          padding: const EdgeInsets.symmetric(horizontal: 10),
          child: Row(
            spacing: 3,
            mainAxisAlignment: col.numeric
                ? MainAxisAlignment.end
                : MainAxisAlignment.start,
            children: [
              Flexible(
                child: Text(
                  col.title,
                  maxLines: 1,
                  overflow: TextOverflow.ellipsis,
                  style: TextStyle(
                    color: ink,
                    fontSize: 14,
                    fontWeight: FontWeight.w600,
                  ),
                ),
              ),
              if (sorted || sortable)
                Icon(
                  !sorted
                      ? Icons.unfold_more
                      : widget.descending
                      ? Icons.arrow_downward
                      : Icons.arrow_upward,
                  size: 16,
                  color: ink,
                ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _cell(AetherColumn<T> col, T row) {
    final value = col.text(row);
    return Semantics(
      label: '${col.title} $value',
      excludeSemantics: true,
      child: Padding(
        padding: const EdgeInsets.symmetric(horizontal: 10),
        child: Text(
          value,
          maxLines: 1,
          overflow: TextOverflow.ellipsis,
          textAlign: col.numeric ? TextAlign.end : TextAlign.start,
          style: const TextStyle(fontSize: 14),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    if (widget.rows.isEmpty && widget.empty != null) return widget.empty!;
    final cols = widget.columns;
    if (cols.isEmpty) return const SizedBox.shrink();
    final t = AetherTheme.of(context);
    final visible = t.showsContainer(widget.container);
    final scale = MediaQuery.textScalerOf(context).scale(14) / 14;
    final extent = math.max(t.controlHeight + 4, 22 * scale + 16);
    final widths = [for (final c in cols) c.width * math.max(1.0, scale)];
    final minimum = widths.reduce((a, b) => a + b) + 4;
    return _surface(
      context,
      widget.container,
      LayoutBuilder(
        builder: (context, box) {
          final width = box.hasBoundedWidth
              ? math.max(minimum, box.maxWidth)
              : minimum;
          final extra = (width - minimum) / cols.length;
          final scrollable = width > box.maxWidth;
          Widget cells(Widget Function(AetherColumn<T>) buildCell) => Row(
            children: [
              for (var i = 0; i < cols.length; i++)
                SizedBox(width: widths[i] + extra, child: buildCell(cols[i])),
            ],
          );
          return Focus(
            canRequestFocus: false,
            onKeyEvent: _key,
            child: Scrollbar(
              controller: _scroll,
              thumbVisibility: scrollable,
              notificationPredicate: (n) => n.metrics.axis == Axis.horizontal,
              child: SingleChildScrollView(
                controller: _scroll,
                scrollDirection: Axis.horizontal,
                padding: EdgeInsets.only(bottom: scrollable ? 10 : 0),
                child: SizedBox(
                  width: width,
                  child: Column(
                    mainAxisSize: MainAxisSize.min,
                    children: [
                      Material(
                        animationDuration: t.fast,
                        color: visible
                            ? t.color(AetherRole.soft)
                            : Colors.transparent,
                        child: Container(
                          height: extent,
                          padding: const EdgeInsetsDirectional.only(start: 4),
                          decoration: BoxDecoration(
                            border: Border(
                              bottom: BorderSide(
                                color: t.color(AetherRole.border),
                              ),
                            ),
                          ),
                          child: cells(
                            (col) => SizedBox(
                              height: extent,
                              child: _heading(col, t),
                            ),
                          ),
                        ),
                      ),
                      Flexible(
                        child: ConstrainedBox(
                          constraints: BoxConstraints(
                            maxHeight: widget.maxHeight,
                          ),
                          child: DataRows(
                            count: widget.rows.length,
                            extent: extent,
                            selected: widget.selectedIndex,
                            striped: visible,
                            onActivate: widget.onSelected == null
                                ? null
                                : (i) => widget.onSelected!(widget.rows[i]),
                            builder: (context, i) =>
                                cells((col) => _cell(col, widget.rows[i])),
                          ),
                        ),
                      ),
                    ],
                  ),
                ),
              ),
            ),
          );
        },
      ),
    );
  }

  @override
  void dispose() {
    _scroll.dispose();
    super.dispose();
  }
}
