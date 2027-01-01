// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:material_ui/material_ui.dart';

import 'data_rows.dart';
import 'theme.dart';
import 'tokens.dart';

@immutable
class AetherTreeNode {
  const AetherTreeNode(
    this.id,
    this.title, {
    this.children = const [],
    this.enabled = true,
  });
  final String id, title;
  final List<AetherTreeNode> children;
  final bool enabled;
}

typedef _Row = ({AetherTreeNode node, int parent, int depth});

/// IDs must be unique across the tree. Collapsing a parent preserves which
/// of its descendants are expanded. Only visible branches are traversed.
class AetherTreeView extends StatelessWidget {
  const AetherTreeView({
    super.key,
    required this.nodes,
    required this.expanded,
    required this.onExpandedChanged,
    this.selected,
    this.onSelected,
    this.container,
    this.maxHeight = 320,
  }) : assert(maxHeight > 0);
  final List<AetherTreeNode> nodes;
  final Set<String> expanded;
  final ValueChanged<Set<String>> onExpandedChanged;
  final String? selected;
  final ValueChanged<String>? onSelected;
  final bool? container;
  final double maxHeight;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final rtl = Directionality.of(context) == TextDirection.rtl;
    final rows = <_Row>[];
    final pending = <_Row>[
      for (final n in nodes.reversed) (node: n, parent: -1, depth: 0),
    ];
    while (pending.isNotEmpty) {
      final r = pending.removeLast();
      final parent = rows.length;
      rows.add(r);
      if (expanded.contains(r.node.id)) {
        for (final child in r.node.children.reversed) {
          pending.add((node: child, parent: parent, depth: r.depth + 1));
        }
      }
    }

    void toggle(AetherTreeNode node) {
      if (node.children.isEmpty || !node.enabled) return;
      final next = {...expanded};
      if (!next.remove(node.id)) next.add(node.id);
      onExpandedChanged(Set.unmodifiable(next));
    }

    int horizontal(int i, bool forward) {
      final row = rows[i];
      if (forward) {
        if (row.node.children.isNotEmpty && !expanded.contains(row.node.id)) {
          toggle(row.node);
        } else {
          for (
            int j = i + 1;
            j < rows.length && rows[j].depth > row.depth;
            j++
          ) {
            if (rows[j].parent == i && rows[j].node.enabled) return j;
          }
        }
      } else if (row.node.children.isNotEmpty &&
          expanded.contains(row.node.id)) {
        toggle(row.node);
      } else {
        int parent = row.parent;
        while (parent >= 0 && !rows[parent].node.enabled) {
          parent = rows[parent].parent;
        }
        return parent;
      }
      return i;
    }

    return Material(
      color: t.showsContainer(container)
          ? t.color(AetherRole.surface)
          : Colors.transparent,
      animationDuration: t.fast,
      borderRadius: BorderRadius.circular(t.controlRadius),
      clipBehavior: Clip.antiAlias,
      child: ConstrainedBox(
        constraints: BoxConstraints(maxHeight: maxHeight),
        child: ScrollConfiguration(
          behavior: ScrollConfiguration.of(context).copyWith(scrollbars: false),
          child: DataRows(
            count: rows.length,
            rowId: (i) => rows[i].node.id,
            selected: rows.indexWhere((r) => r.node.id == selected),
            enabled: (i) => rows[i].node.enabled,
            extent: math.max(
              t.controlHeight + 4,
              MediaQuery.textScalerOf(context).scale(14) * 1.6 + 16,
            ),
            onHorizontal: horizontal,
            onActivate: (i) {
              final node = rows[i].node;
              toggle(node);
              onSelected?.call(node.id);
            },
            builder: (context, i) {
              final r = rows[i], node = r.node;
              final branch = node.children.isNotEmpty;
              final open = expanded.contains(node.id);
              return Semantics(
                expanded: branch ? open : null,
                child: LayoutBuilder(
                  builder: (context, box) => Padding(
                    padding: EdgeInsetsDirectional.only(
                      start: math.min(box.maxWidth * .46, 4.0 + r.depth * 18),
                      end: 8,
                    ),
                    child: Row(
                      spacing: 4,
                      children: [
                        SizedBox.square(
                          dimension: 24,
                          child: branch
                              ? AnimatedRotation(
                                  turns: open ? (rtl ? -.25 : .25) : 0,
                                  duration: t.fast,
                                  child: Icon(
                                    Icons.chevron_right,
                                    color: t.color(AetherRole.primary),
                                  ),
                                )
                              : Icon(
                                  Icons.article_outlined,
                                  size: 16,
                                  color: t.color(AetherRole.muted),
                                ),
                        ),
                        Expanded(
                          child: Text(
                            node.title,
                            maxLines: 1,
                            overflow: TextOverflow.ellipsis,
                          ),
                        ),
                      ],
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
}
