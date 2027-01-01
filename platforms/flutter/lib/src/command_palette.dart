// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'collections.dart';
import 'input_style.dart';
import 'interaction.dart';
import 'popover.dart';
import 'theme.dart';
import 'tokens.dart';

/// Returns the chosen command ID or null on dismissal. The caller owns the
/// shortcut and executes the command only after the dialog returns.
Future<String?> showAetherCommandPalette(
  BuildContext context, {
  required List<AetherItem> commands,
  String title = '搜索命令',
  String emptyText = '没有匹配的命令',
}) {
  final t = AetherTheme.of(context);
  return showDialog<String>(
    context: context,
    animationStyle: t.reducedMotion ? AnimationStyle.noAnimation : null,
    builder: (_) => _Palette(commands, title, emptyText),
  );
}

/// Searchable, single-choice popover. Uncommitted text never changes the value.
class AetherComboBox extends StatelessWidget {
  const AetherComboBox(
    this.title, {
    super.key,
    required this.items,
    required this.selected,
    required this.onSelected,
    this.emptyText = '没有匹配项',
  });
  final String title, emptyText;
  final String? selected;
  final List<AetherItem> items;
  final ValueChanged<String>? onSelected;

  @override
  Widget build(BuildContext context) {
    final value = items.where((i) => i.id == selected).firstOrNull;
    final t = AetherTheme.of(context);
    final enabled = onSelected != null && items.any((i) => i.enabled);
    return AetherPopover(
      key: ValueKey(enabled),
      trigger: (_, toggle) => TextButton(
        onPressed: enabled ? toggle : null,
        style: TextButton.styleFrom(
          shape: RoundedRectangleBorder(
            borderRadius: BorderRadius.circular(t.controlRadius),
          ),
          backgroundColor: t.color(AetherRole.soft),
          minimumSize: Size(48, t.controlHeight),
          animationDuration: t.fast,
        ),
        child: Row(
          mainAxisSize: MainAxisSize.min,
          spacing: 8,
          children: [
            const Icon(Icons.search),
            Flexible(
              child: Text(
                value == null ? title : '$title · ${value.title}',
                overflow: TextOverflow.ellipsis,
                maxLines: 1,
              ),
            ),
            const Icon(Icons.expand_more),
          ],
        ),
      ),
      builder: (_, close) => _Palette(
        items,
        title,
        emptyText,
        selected: selected,
        onSelected: (id) {
          close();
          if (id != selected) onSelected?.call(id);
        },
      ),
    );
  }
}

class _Palette extends StatefulWidget {
  const _Palette(
    this.commands,
    this.title,
    this.emptyText, {
    this.onSelected,
    this.selected,
  });
  final String? selected;
  final ValueChanged<String>? onSelected;
  final List<AetherItem> commands;
  final String title, emptyText;
  @override
  State<_Palette> createState() => _PaletteState();
}

class _PaletteState extends State<_Palette> {
  final search = TextEditingController();
  late final focus = FocusNode(onKeyEvent: _key);
  late List<AetherItem> results = _filter('');
  late int cursor = math.max(
    0,
    results.indexWhere((e) => e.id == widget.selected),
  );

  @override
  void didUpdateWidget(_Palette oldWidget) {
    super.didUpdateWidget(oldWidget);
    final old = results.elementAtOrNull(cursor)?.id;
    results = _filter(search.text);
    cursor = math.max(0, results.indexWhere((e) => e.id == old));
  }

  bool closing = false;

  List<AetherItem> _filter(String query) {
    final terms = query.trim().toLowerCase().split(RegExp(r'\s+'));
    return widget.commands.where((cmd) {
      if (!cmd.enabled) return false;
      final words = [
        cmd.title,
        cmd.id,
        cmd.description ?? '',
      ].join(' ').toLowerCase();
      return terms.every(words.contains);
    }).toList();
  }

  void _choose(String id) {
    if (closing) return;
    if (widget.onSelected != null) {
      widget.onSelected!(id);
      return;
    }
    closing = true;
    Navigator.pop(context, id);
  }

  KeyEventResult _key(FocusNode node, KeyEvent e) {
    if (e is KeyUpEvent ||
        !search.value.composing.isCollapsed ||
        results.isEmpty)
      return KeyEventResult.ignored;
    final key = e.logicalKey;
    if (key == LogicalKeyboardKey.arrowUp ||
        key == LogicalKeyboardKey.arrowDown) {
      final delta = key == LogicalKeyboardKey.arrowUp ? -1 : 1;
      setState(() => cursor = (cursor + delta) % results.length);
      return KeyEventResult.handled;
    }
    if (key == LogicalKeyboardKey.enter ||
        key == LogicalKeyboardKey.numpadEnter) {
      if (e is KeyDownEvent) _choose(results[cursor].id);
      return KeyEventResult.handled;
    }
    return KeyEventResult.ignored;
  }

  @override
  void dispose() {
    focus.dispose();
    search.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    if (widget.onSelected != null) return _body(t);
    return Dialog(
      insetPadding: const EdgeInsets.symmetric(horizontal: 16, vertical: 16),
      backgroundColor: t.color(AetherRole.surface),
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(t.panelRadius),
      ),
      child: ConstrainedBox(
        constraints: const BoxConstraints(maxWidth: 520),
        child: Padding(padding: const EdgeInsets.all(16), child: _body(t)),
      ),
    );
  }

  Widget _body(AetherTheme t) => LayoutBuilder(
    builder: (context, box) {
      final height = math.min(280.0, math.max(72.0, box.maxHeight - 96));
      return SingleChildScrollView(
        primary: false,
        child: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.stretch,
          spacing: 12,
          children: [
            TextField(
              controller: search,
              focusNode: focus,
              autofocus: true,
              textInputAction: TextInputAction.search,
              decoration: inputDecoration(t, widget.title),
              onChanged: (value) => setState(() {
                results = _filter(value);
                cursor = 0;
              }),
              onSubmitted: (_) {
                if (results.isNotEmpty && search.value.composing.isCollapsed)
                  _choose(results[cursor].id);
              },
            ),
            SizedBox(
              height: height,
              child: results.isEmpty
                  ? Center(
                      child: Semantics(
                        liveRegion: true,
                        child: Text(widget.emptyText),
                      ),
                    )
                  : AetherList(
                      items: results,
                      selected: results[cursor].id,
                      container: false,
                      onSelected: _choose,
                      maxHeight: height,
                    ),
            ),
          ],
        ),
      );
    },
  );
}
