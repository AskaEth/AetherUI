// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'theme.dart';
import 'tokens.dart';

/// One tab stop and a movable cursor for both lists and table bodies. A fixed
/// row extent lets End reach an unbuilt row without walking the widget tree.
class DataRows extends StatefulWidget {
  const DataRows({
    required this.count,
    required this.extent,
    required this.selected,
    required this.onActivate,
    required this.builder,
    this.enabled,
    this.onHorizontal,
    this.rowId,
    this.striped = false,
  });

  final int count, selected;
  final double extent;
  final ValueChanged<int>? onActivate;
  final IndexedWidgetBuilder builder;
  final bool Function(int)? enabled;
  final bool striped;
  final String Function(int index)? rowId;
  final int Function(int cursor, bool forward)? onHorizontal;

  @override
  State<DataRows> createState() => _DataRowsState();
}

class _DataRowsState extends State<DataRows> {
  // Nested in a table, this viewport must not overwrite the horizontal
  // scroll offset stored by the outer scrollable.
  final _scroll = ScrollController(keepScrollOffset: false);
  final _focus = FocusNode();
  int _cursor = -1;

  bool _valid(int i) =>
      i >= 0 && i < widget.count && (widget.enabled?.call(i) ?? true);

  int _next(int start, int step) {
    for (int i = start; i >= 0 && i < widget.count; i += step) {
      if (_valid(i)) return i;
    }
    return -1;
  }

  int get _initial => _valid(widget.selected) ? widget.selected : _next(0, 1);

  @override
  void initState() {
    super.initState();
    _syncCursor();
  }

  @override
  void didUpdateWidget(DataRows oldWidget) {
    super.didUpdateWidget(oldWidget);
    // A tree can hide a selected descendant without moving keyboard focus.
    // Follow the focused node across insertions and removals in the flat list.
    if (_focus.hasFocus &&
        widget.rowId != null &&
        oldWidget.rowId != null &&
        _cursor >= 0 &&
        _cursor < oldWidget.count &&
        oldWidget.count != widget.count) {
      final id = oldWidget.rowId!(_cursor);
      for (var i = 0; i < widget.count; i++) {
        if (_valid(i) && widget.rowId!(i) == id) {
          _cursor = i;
          WidgetsBinding.instance.addPostFrameCallback((_) {
            if (mounted && _focus.hasFocus) _reveal();
          });
          return;
        }
      }
      _syncCursor();
      return;
    }
    if (oldWidget.selected != widget.selected ||
        !_valid(_cursor) ||
        oldWidget.extent != widget.extent) {
      _syncCursor();
    }
  }

  void _syncCursor() {
    _cursor = _initial;
    if (_focus.hasFocus || _valid(widget.selected)) {
      WidgetsBinding.instance.addPostFrameCallback((_) {
        if (mounted) _reveal();
      });
    }
  }

  void _reveal() {
    if (!_scroll.hasClients || _cursor < 0) return;
    final position = _scroll.position;
    final top = _cursor * widget.extent;
    final offset = top < position.pixels
        ? top
        : math.max(
            position.pixels,
            top + widget.extent - position.viewportDimension,
          );
    if (offset != position.pixels) {
      _scroll.jumpTo(offset.clamp(0.0, position.maxScrollExtent));
    }
  }

  KeyEventResult _key(FocusNode node, KeyEvent event) {
    if (event is KeyUpEvent) return KeyEventResult.ignored;
    final key = event.logicalKey;
    final horizontal = widget.onHorizontal;
    if (horizontal != null &&
        _valid(_cursor) &&
        (key == LogicalKeyboardKey.arrowLeft ||
            key == LogicalKeyboardKey.arrowRight)) {
      final forward =
          (key == LogicalKeyboardKey.arrowRight) ==
          (Directionality.of(context) == TextDirection.ltr);
      final target = horizontal(_cursor, forward);
      if (_valid(target)) setState(() => _cursor = target);
      _reveal();
      return KeyEventResult.handled;
    }
    final index = switch (key) {
      LogicalKeyboardKey.arrowDown => _next(_cursor + 1, 1),
      LogicalKeyboardKey.arrowUp => _next(_cursor - 1, -1),
      LogicalKeyboardKey.home => _next(0, 1),
      LogicalKeyboardKey.end => _next(widget.count - 1, -1),
      _ => null,
    };
    if (index != null) {
      if (index >= 0) setState(() => _cursor = index);
      _reveal();
      return KeyEventResult.handled;
    }
    if (key == LogicalKeyboardKey.enter ||
        key == LogicalKeyboardKey.numpadEnter ||
        key == LogicalKeyboardKey.space) {
      if (event is KeyDownEvent && _valid(_cursor)) {
        widget.onActivate?.call(_cursor);
      }
      return KeyEventResult.handled;
    }
    return KeyEventResult.ignored;
  }

  Widget _row(BuildContext context, int index) {
    final t = AetherTheme.of(context);
    final selected = widget.selected == index;
    final enabled = _valid(index);
    final actionable = enabled && widget.onActivate != null;
    final focused = _focus.hasFocus && _cursor == index;
    final accent = t.color(AetherRole.primary);
    final radius = BorderRadius.circular(t.microRadius);
    final color = selected
        ? accent.withValues(alpha: .14)
        : widget.striped && index.isOdd
        ? t.color(AetherRole.soft)
        : Colors.transparent;
    return Semantics(
      container: true,
      selected: selected,
      enabled: widget.onActivate == null ? null : enabled,
      button: widget.onActivate != null,
      focused: actionable ? focused : null,
      child: Material(
        animationDuration: t.fast,
        shape: RoundedRectangleBorder(
          borderRadius: radius,
          side: focused ? BorderSide(color: accent, width: 2) : BorderSide.none,
        ),
        color: color,
        child: InkWell(
          canRequestFocus: false,
          borderRadius: radius,
          hoverColor: accent.withValues(alpha: .08),
          onTap: !actionable
              ? null
              : () {
                  setState(() => _cursor = index);
                  _focus.requestFocus();
                  widget.onActivate!(index);
                },
          child: Opacity(
            opacity: enabled ? 1 : .5,
            child: Row(
              children: [
                SizedBox(
                  width: 4,
                  child: FractionallySizedBox(
                    heightFactor: .52,
                    child: AnimatedContainer(
                      duration: t.fast,
                      decoration: BoxDecoration(
                        color: selected ? accent : Colors.transparent,
                        borderRadius: radius,
                      ),
                    ),
                  ),
                ),
                Expanded(child: widget.builder(context, index)),
              ],
            ),
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    if (widget.count == 0) return const SizedBox.shrink();
    return Focus(
      focusNode: _focus,
      canRequestFocus: widget.onActivate != null && _initial >= 0,
      onFocusChange: (focused) {
        setState(() {
          if (focused && !_valid(_cursor)) _cursor = _initial;
        });
        if (focused) _reveal();
      },
      onKeyEvent: _key,
      child: SizedBox(
        height: widget.count * widget.extent,
        child: Scrollbar(
          controller: _scroll,
          child: ListView.builder(
            controller: _scroll,
            padding: EdgeInsets.zero,
            primary: false,
            itemExtent: widget.extent,
            itemCount: widget.count,
            itemBuilder: _row,
          ),
        ),
      ),
    );
  }

  @override
  void dispose() {
    _scroll.dispose();
    _focus.dispose();
    super.dispose();
  }
}
