// SPDX-License-Identifier: Apache-2.0
import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'interaction.dart';
import 'theme.dart';
import 'tokens.dart';

/// The last item is always the current location. Long paths start at the end.
class AetherBreadcrumb extends StatelessWidget {
  const AetherBreadcrumb({
    super.key,
    required this.items,
    required this.onSelected,
  });
  final List<AetherItem> items;
  final ValueChanged<String>? onSelected;
  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return SingleChildScrollView(
      scrollDirection: Axis.horizontal,
      reverse: true,
      child: Row(
        children: [
          for (final (i, entry) in items.indexed) ...[
            if (i > 0)
              Icon(
                Icons.chevron_right,
                size: 18,
                color: t.color(AetherRole.muted),
              ),
            if (i == items.length - 1)
              Semantics(
                selected: true,
                child: Padding(
                  padding: const EdgeInsets.symmetric(horizontal: 8),
                  child: Text(
                    entry.title,
                    style: const TextStyle(fontWeight: FontWeight.w600),
                  ),
                ),
              )
            else
              TextButton(
                onPressed: entry.enabled && onSelected != null
                    ? () => onSelected!(entry.id)
                    : null,
                style: TextButton.styleFrom(
                  shape: RoundedRectangleBorder(
                    borderRadius: BorderRadius.circular(t.controlRadius),
                  ),
                  animationDuration: t.fast,
                ),
                child: Text(entry.title),
              ),
          ],
        ],
      ),
    );
  }
}

/// Toolbar actions wrap on narrow screens. Vertical mode stacks actions at
/// their natural widths and uses the ambient reading direction.
class AetherToolBar extends StatelessWidget {
  const AetherToolBar({
    super.key,
    required this.children,
    this.direction = Axis.horizontal,
    this.label = '工具栏',
    this.container,
  });
  final List<Widget> children;
  final Axis direction;
  final String label;
  final bool? container;
  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return Semantics(
      container: true,
      explicitChildNodes: true,
      label: label,
      child: Material(
        animationDuration: t.fast,
        color: t.showsContainer(container)
            ? t.color(AetherRole.surface)
            : Colors.transparent,
        borderRadius: BorderRadius.circular(t.controlRadius),
        child: Padding(
          padding: const EdgeInsets.all(6),
          child: FocusTraversalGroup(
            child: direction == Axis.horizontal
                ? Wrap(
                    spacing: 6,
                    runSpacing: 6,
                    crossAxisAlignment: WrapCrossAlignment.center,
                    children: children,
                  )
                : Column(
                    mainAxisSize: MainAxisSize.min,
                    spacing: 6,
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: children,
                  ),
          ),
        ),
      ),
    );
  }
}

@immutable
class AetherSection {
  const AetherSection(
    this.id,
    this.title, {
    required this.child,
    this.enabled = true,
  });
  final String id, title;
  final Widget child;
  final bool enabled;
}

/// Controlled single-open accordion. Sections keep their form state while
/// closed. Use a unique, stable ID for each section.
class AetherAccordion extends StatefulWidget {
  const AetherAccordion({
    super.key,
    required this.sections,
    required this.expanded,
    required this.onChanged,
    this.container,
  });
  final List<AetherSection> sections;
  final String? expanded;
  final ValueChanged<String?> onChanged;
  final bool? container;
  @override
  State<AetherAccordion> createState() => _AccordionState();
}

class _AccordionState extends State<AetherAccordion> {
  final _heads = <String, FocusNode>{};
  @override
  void didUpdateWidget(AetherAccordion oldWidget) {
    super.didUpdateWidget(oldWidget);
    final current = widget.sections.map((s) => s.id).toSet();
    for (final removed in _heads.keys.toSet().difference(current)) {
      _heads.remove(removed)?.dispose();
    }
  }

  @override
  void dispose() {
    for (final node in _heads.values) {
      node.dispose();
    }
    super.dispose();
  }

  KeyEventResult _key(FocusNode node, KeyEvent e) {
    if (e is KeyUpEvent) return KeyEventResult.ignored;
    final keys = [
      for (final s in widget.sections)
        if (s.enabled) _heads[s.id]!,
    ];
    final i = keys.indexOf(node);
    if (i < 0) return KeyEventResult.ignored;
    final target = switch (e.logicalKey) {
      LogicalKeyboardKey.arrowDown => (i + 1) % keys.length,
      LogicalKeyboardKey.arrowUp => (i + keys.length - 1) % keys.length,
      LogicalKeyboardKey.home => 0,
      LogicalKeyboardKey.end => keys.length - 1,
      _ => null,
    };
    if (target == null) return KeyEventResult.ignored;
    final next = keys[target];
    next.requestFocus();
    if (next.context != null)
      Scrollable.ensureVisible(
        next.context!,
        alignmentPolicy: target < i
            ? ScrollPositionAlignmentPolicy.keepVisibleAtStart
            : ScrollPositionAlignmentPolicy.keepVisibleAtEnd,
      );
    return KeyEventResult.handled;
  }

  Widget _section(AetherSection item, AetherTheme t) {
    final open = widget.expanded == item.id;
    final node = _heads.putIfAbsent(item.id, () => FocusNode(onKeyEvent: _key));
    final shape = RoundedRectangleBorder(
      borderRadius: BorderRadius.circular(t.controlRadius),
    );
    return Column(
      key: ValueKey(item.id),
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        Semantics(
          header: true,
          expanded: open,
          child: TextButton(
            focusNode: node,
            onPressed: item.enabled
                ? () => widget.onChanged(open ? null : item.id)
                : null,
            style: TextButton.styleFrom(
              shape: shape,
              minimumSize: Size(48, t.controlHeight),
              backgroundColor: open
                  ? t.color(AetherRole.soft)
                  : Colors.transparent,
              animationDuration: t.fast,
            ),
            child: Row(
              children: [
                Expanded(child: Text(item.title)),
                AnimatedRotation(
                  turns: open ? 0.5 : 0,
                  duration: t.fast,
                  child: const Icon(Icons.expand_more),
                ),
              ],
            ),
          ),
        ),
        ClipRect(
          child: TweenAnimationBuilder<double>(
            tween: Tween(end: open ? 1 : 0),
            duration: t.slow,
            curve: Curves.easeOutCubic,
            builder: (context, value, child) => Align(
              alignment: Alignment.topCenter,
              heightFactor: value,
              child: child,
            ),
            child: ExcludeFocus(
              excluding: !open,
              child: IgnorePointer(
                ignoring: !open,
                child: ExcludeSemantics(
                  excluding: !open,
                  child: TickerMode(
                    enabled: open,
                    child: Padding(
                      padding: const EdgeInsets.all(12),
                      child: item.child,
                    ),
                  ),
                ),
              ),
            ),
          ),
        ),
      ],
    );
  }

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return Material(
      animationDuration: t.fast,
      color: t.showsContainer(widget.container)
          ? t.color(AetherRole.surface)
          : Colors.transparent,
      borderRadius: BorderRadius.circular(t.controlRadius),
      child: Column(
        mainAxisSize: MainAxisSize.min,
        spacing: 4,
        children: [for (final section in widget.sections) _section(section, t)],
      ),
    );
  }
}
