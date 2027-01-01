// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'input_style.dart';
import 'interaction.dart';
import 'theme.dart';
import 'tokens.dart';

/// Search affects the visible options only. Values are stable item IDs in
/// selection order, including any disabled selections supplied by the host.
class AetherMultiSelect extends StatefulWidget {
  const AetherMultiSelect(
    this.title, {
    super.key,
    required this.items,
    required this.selected,
    required this.onChanged,
    this.hint = '搜索选项',
    this.error,
    this.emptyText = '没有匹配项',
  });

  final String title, hint, emptyText;
  final String? error;
  final List<AetherItem> items;
  final Set<String> selected;
  final ValueChanged<Set<String>>? onChanged;

  @override
  State<AetherMultiSelect> createState() => _AetherMultiSelectState();
}

class _AetherMultiSelectState extends State<AetherMultiSelect> {
  final _overlay = OverlayPortalController();
  final _search = TextEditingController();
  final _scroll = ScrollController();
  late final _focus = FocusNode(onKeyEvent: _key)..addListener(_focusChanged);
  String? _highlight;
  bool get _enabled => widget.onChanged != null;

  List<AetherItem> get _matches {
    final query = _search.text.trim().toLowerCase();
    if (query.isEmpty) return widget.items;
    return widget.items
        .where((x) => x.title.toLowerCase().contains(query))
        .toList();
  }

  double _height(BuildContext context) =>
      math.max(48, MediaQuery.textScalerOf(context).scale(16) * 1.5 + 12);

  void _focusChanged() {
    if (_focus.hasFocus && _enabled) {
      _open();
    } else {
      _close();
    }
  }

  void _open() {
    if (!_enabled) return;
    if (!_overlay.isShowing) _overlay.show();
    setState(() => _highlight = null);
    if (_scroll.hasClients) _scroll.jumpTo(0);
  }

  void _close() {
    if (_overlay.isShowing) _overlay.hide();
    _search.clear();
    setState(() => _highlight = null);
  }

  void _toggle(AetherItem item) {
    if (!_enabled || !item.enabled) return;
    final next = {...widget.selected};
    if (!next.remove(item.id)) next.add(item.id);
    widget.onChanged!(Set.unmodifiable(next));
  }

  void _choose() {
    final options = _matches.where((x) => x.enabled);
    final item =
        options.where((x) => x.id == _highlight).firstOrNull ??
        options.firstOrNull;
    if (item != null) _toggle(item);
  }

  void _move(bool down) {
    if (!_overlay.isShowing) _open();
    final options = _matches;
    if (options.isEmpty) return;
    var index = options.indexWhere((x) => x.id == _highlight);
    if (index < 0 && !down) index = 0;
    for (var i = 0; i < options.length; i++) {
      index = (index + (down ? 1 : -1)) % options.length;
      if (options[index].enabled) {
        setState(() => _highlight = options[index].id);
        final top = index * _height(context);
        WidgetsBinding.instance.addPostFrameCallback((_) {
          if (!mounted || !_scroll.hasClients) return;
          final position = _scroll.position;
          final bottom = top + _height(context) - position.viewportDimension;
          if (top < position.pixels) {
            _scroll.jumpTo(top);
          } else if (bottom > position.pixels) {
            _scroll.jumpTo(math.min(bottom, position.maxScrollExtent));
          }
        });
        return;
      }
    }
  }

  KeyEventResult _key(FocusNode _, KeyEvent event) {
    if (!_enabled ||
        event is KeyUpEvent ||
        !_search.value.composing.isCollapsed) {
      return KeyEventResult.ignored;
    }
    final key = event.logicalKey;
    if (key == LogicalKeyboardKey.arrowDown ||
        key == LogicalKeyboardKey.arrowUp) {
      _move(key == LogicalKeyboardKey.arrowDown);
    } else if (key == LogicalKeyboardKey.enter ||
        key == LogicalKeyboardKey.numpadEnter) {
      if (event is KeyDownEvent) {
        _overlay.isShowing ? _choose() : _open();
      }
    } else if (key == LogicalKeyboardKey.escape && _overlay.isShowing) {
      _close();
    } else if (key == LogicalKeyboardKey.backspace && _search.text.isEmpty) {
      final editable = {
        for (final item in widget.items)
          if (item.enabled) item.id: item,
      };
      final last = widget.selected.where(editable.containsKey).lastOrNull;
      if (last != null && event is KeyDownEvent) _toggle(editable[last]!);
    } else {
      return KeyEventResult.ignored;
    }
    return KeyEventResult.handled;
  }

  Widget _list(BuildContext context, OverlayChildLayoutInfo info) {
    if (!_enabled) return const SizedBox.shrink();
    final t = AetherTheme.of(context);
    final matches = _matches;
    final field = MatrixUtils.transformRect(
      info.childPaintTransform,
      Offset.zero & info.childSize,
    );
    final media = MediaQueryData.fromView(View.of(context));
    final above = field.top - media.padding.top - 8;
    final below =
        info.overlaySize.height -
        field.bottom -
        media.viewInsets.bottom -
        media.padding.bottom -
        8;
    final up = below < 200 && above > below;
    final available = up ? above : below;
    if (available <= 0 ||
        field.bottom <= 0 ||
        field.top >= info.overlaySize.height) {
      return const SizedBox.shrink();
    }
    return Stack(
      children: [
        Positioned(
          left: field.left,
          width: field.width,
          top: up ? null : field.bottom + 4,
          bottom: up ? info.overlaySize.height - field.top + 4 : null,
          child: TextFieldTapRegion(
            groupId: _focus,
            child: ExcludeFocus(
              child: Material(
                color: t.color(AetherRole.surface),
                elevation: 4,
                clipBehavior: Clip.antiAlias,
                shape: RoundedRectangleBorder(
                  side: BorderSide(color: t.color(AetherRole.border)),
                  borderRadius: BorderRadius.circular(t.controlRadius),
                ),
                child: ConstrainedBox(
                  constraints: BoxConstraints(
                    maxHeight: math.min(248, available),
                  ),
                  child: matches.isEmpty
                      ? Padding(
                          padding: const EdgeInsets.all(14),
                          child: Text(
                            widget.emptyText,
                            style: TextStyle(color: t.color(AetherRole.muted)),
                          ),
                        )
                      : ListView.builder(
                          padding: EdgeInsets.zero,
                          controller: _scroll,
                          shrinkWrap: true,
                          itemCount: matches.length,
                          itemExtent: _height(context),
                          itemBuilder: (_, i) => _option(t, matches[i]),
                        ),
                ),
              ),
            ),
          ),
        ),
      ],
    );
  }

  Widget _option(AetherTheme t, AetherItem item) {
    final checked = widget.selected.contains(item.id);
    final highlighted = item.id == _highlight && item.enabled;
    return Semantics(
      checked: checked,
      enabled: item.enabled,
      liveRegion: highlighted,
      child: Ink(
        color: highlighted ? t.color(AetherRole.soft) : null,
        child: InkWell(
          onTap: item.enabled ? () => _toggle(item) : null,
          child: Padding(
            padding: const EdgeInsets.symmetric(horizontal: 14),
            child: Row(
              spacing: 8,
              children: [
                Expanded(
                  child: Text(
                    item.title,
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                    style: TextStyle(
                      color: t
                          .color(AetherRole.text)
                          .withValues(alpha: item.enabled ? 1 : .45),
                    ),
                  ),
                ),
                if (checked)
                  Icon(
                    Icons.check,
                    size: 20,
                    color: t.color(AetherRole.primary),
                  ),
              ],
            ),
          ),
        ),
      ),
    );
  }

  Widget _chip(AetherTheme t, AetherItem item) {
    final removable = _enabled && item.enabled;
    return InputChip(
      key: ValueKey(item.id),
      label: Text(item.title, overflow: TextOverflow.ellipsis),
      backgroundColor: t.color(AetherRole.soft),
      labelStyle: TextStyle(
        color: t.color(removable ? AetherRole.primary : AetherRole.muted),
      ),
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(t.controlRadius),
      ),
      side: BorderSide.none,
      isEnabled: removable,
      deleteButtonTooltipMessage: '移除${item.title}',
      onDeleted: removable ? () => _toggle(item) : null,
      onPressed: removable ? () => _toggle(item) : null,
    );
  }

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final byId = {for (final item in widget.items) item.id: item};
    final chips = widget.selected.map((id) => byId[id]).whereType<AetherItem>();
    final expanded = _overlay.isShowing && _enabled;
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      spacing: 6,
      children: [
        OverlayPortal.overlayChildLayoutBuilder(
          controller: _overlay,
          overlayChildBuilder: _list,
          child: Semantics(
            expanded: expanded,
            child: TextField(
              groupId: _focus,
              controller: _search,
              focusNode: _focus,
              enabled: _enabled,
              onTap: _open,
              onChanged: (_) => _open(),
              onTapOutside: (_) => _focus.unfocus(),
              textInputAction: TextInputAction.search,
              onEditingComplete: _choose,
              decoration:
                  inputDecoration(
                    t,
                    widget.title,
                    hint: widget.hint,
                    error: widget.error,
                  ).copyWith(
                    suffixIcon: IconButton(
                      tooltip: expanded ? '收起选项' : '展开选项',
                      icon: Icon(
                        expanded ? Icons.expand_less : Icons.expand_more,
                      ),
                      onPressed: !_enabled
                          ? null
                          : () {
                              if (expanded) {
                                _close();
                              } else {
                                _focus.requestFocus();
                                _open();
                              }
                            },
                    ),
                  ),
            ),
          ),
        ),
        if (chips.isNotEmpty)
          TextFieldTapRegion(
            groupId: _focus,
            child: Wrap(
              spacing: 6,
              children: [for (final item in chips) _chip(t, item)],
            ),
          ),
      ],
    );
  }

  @override
  void dispose() {
    _focus.dispose();
    _search.dispose();
    _scroll.dispose();
    super.dispose();
  }
}
