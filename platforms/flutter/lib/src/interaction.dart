// SPDX-License-Identifier: Apache-2.0
import 'package:flutter/rendering.dart' show OverflowBoxFit;
import 'package:material_ui/material_ui.dart';

import 'theme.dart';
import 'tokens.dart';
import 'widgets.dart';

@immutable
class AetherItem {
  const AetherItem(
    this.id,
    this.title, {
    this.icon,
    this.description,
    this.enabled = true,
    this.checked = false,
    this.badge,
  });
  final String id, title;
  final String? icon, badge, description;
  final bool enabled, checked;

  String get glyph =>
      icon?.isNotEmpty == true ? icon! : title.characters.take(1).toString();
}

/// Use a bounded height. Omit onCollapsedChanged to hide the toggle.
class AetherSidebar extends StatelessWidget {
  const AetherSidebar(
    this.title, {
    super.key,
    required this.items,
    required this.selected,
    required this.onSelected,
    this.collapsed = false,
    this.onCollapsedChanged,
    this.fields,
    this.container,
  });
  final String title, selected;
  final List<AetherItem> items;
  final ValueChanged<String> onSelected;
  final bool collapsed;
  final ValueChanged<bool>? onCollapsedChanged;
  final Widget? fields;
  final bool? container;

  Widget _row(AetherTheme t, AetherItem item, bool compact) {
    final active = item.id == selected;
    final ink = t.color(active ? AetherRole.onPrimary : AetherRole.text);
    final radius = BorderRadius.circular(t.controlRadius);
    return Semantics(
      key: ValueKey(item.id),
      button: true,
      selected: active,
      enabled: item.enabled,
      label: [item.title, if (item.badge != null) item.badge!].join(', '),
      child: Tooltip(
        message: compact ? item.title : '',
        excludeFromSemantics: true,
        child: Material(
          color: active ? t.color(AetherRole.primary) : Colors.transparent,
          animationDuration: t.fast,
          borderRadius: radius,
          child: InkWell(
            onTap: item.enabled ? () => onSelected(item.id) : null,
            borderRadius: radius,
            child: ExcludeSemantics(
              child: DefaultTextStyle.merge(
                style: TextStyle(
                  color: item.enabled ? ink : ink.withValues(alpha: .45),
                ),
                maxLines: 1,
                overflow: TextOverflow.ellipsis,
                child: Row(
                  children: [
                    SizedBox.square(
                      dimension: 48,
                      child: Center(child: Text(item.glyph)),
                    ),
                    if (!compact) ...[
                      Expanded(child: Text(item.title)),
                      if (item.badge != null)
                        Flexible(
                          child: Padding(
                            padding: const EdgeInsetsDirectional.only(end: 8),
                            child: Text(item.badge!),
                          ),
                        ),
                    ],
                  ],
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return AnimatedContainer(
      width: collapsed ? 64 : 212,
      duration: t.slow,
      curve: Curves.easeInOut,
      child: Material(
        animationDuration: t.fast,
        color: t.showsContainer(container)
            ? t.color(AetherRole.surface)
            : Colors.transparent,
        borderRadius: BorderRadius.circular(t.panelRadius),
        clipBehavior: Clip.antiAlias,
        child: Padding(
          padding: const EdgeInsets.all(8),
          child: LayoutBuilder(
            builder: (context, size) {
              final compact = collapsed || size.maxWidth < 194;
              return Column(
                children: [
                  Row(
                    children: [
                      if (onCollapsedChanged != null)
                        IconButton(
                          tooltip: collapsed ? '展开侧栏' : '折叠侧栏',
                          onPressed: () => onCollapsedChanged!(!collapsed),
                          icon: Icon(
                            collapsed
                                ? Icons.chevron_right
                                : Icons.chevron_left,
                          ),
                        ),
                      if (!compact)
                        Expanded(
                          child: Text(
                            title,
                            maxLines: 1,
                            overflow: TextOverflow.ellipsis,
                            style: Theme.of(context).textTheme.titleMedium,
                          ),
                        ),
                    ],
                  ),
                  Expanded(
                    child: SingleChildScrollView(
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.stretch,
                        spacing: 4,
                        children: [
                          for (final item in items) _row(t, item, compact),
                          if (fields != null)
                            Offstage(
                              offstage: compact,
                              child: ExcludeFocus(
                                excluding: compact,
                                child: OverflowBox(
                                  fit: OverflowBoxFit.deferToChild,
                                  minWidth: 196,
                                  maxWidth: 196,
                                  child: fields,
                                ),
                              ),
                            ),
                        ],
                      ),
                    ),
                  ),
                ],
              );
            },
          ),
        ),
      ),
    );
  }
}

class AetherMenu extends StatelessWidget {
  const AetherMenu(
    this.title, {
    super.key,
    required this.items,
    required this.onSelected,
  });
  final String title;
  final List<AetherItem> items;
  final ValueChanged<String>? onSelected;

  @override
  Widget build(BuildContext context) =>
      _popup(context, title, title, items, null, onSelected);
}

class AetherSelect extends StatelessWidget {
  const AetherSelect(
    this.title, {
    super.key,
    required this.items,
    required this.selected,
    required this.onSelected,
  });
  final String title, selected;
  final List<AetherItem> items;
  final ValueChanged<String>? onSelected;

  @override
  Widget build(BuildContext context) {
    final label =
        items.where((item) => item.id == selected).firstOrNull?.title ?? title;
    return _popup(context, title, label, items, selected, onSelected);
  }
}

Widget _popup(
  BuildContext context,
  String title,
  String label,
  List<AetherItem> items,
  String? selected,
  ValueChanged<String>? onSelected,
) {
  final t = AetherTheme.of(context);
  final enabled = onSelected != null && items.any((item) => item.enabled);
  final radius = BorderRadius.circular(t.controlRadius);
  return PopupMenuButton<String>(
    tooltip: title,
    enabled: enabled,
    onSelected: onSelected,
    initialValue: selected,
    color: t.color(AetherRole.surface),
    position: PopupMenuPosition.under,
    shape: RoundedRectangleBorder(
      borderRadius: radius,
      side: BorderSide(color: t.color(AetherRole.border)),
    ),
    popUpAnimationStyle: t.reducedMotion ? AnimationStyle.noAnimation : null,
    itemBuilder: (_) => [
      for (final item in items)
        PopupMenuItem<String>(
          value: item.id,
          enabled: item.enabled,
          child: Row(
            mainAxisSize: MainAxisSize.min,
            children: [
              if (selected == null ? item.checked : item.id == selected)
                const Padding(
                  padding: EdgeInsetsDirectional.only(end: 8),
                  child: Icon(Icons.check, size: 18),
                ),
              Flexible(child: Text(item.title)),
            ],
          ),
        ),
    ],
    child: Ink(
      height: 48,
      padding: const EdgeInsetsDirectional.only(start: 12, end: 6),
      decoration: BoxDecoration(
        borderRadius: radius,
        color: t.color(AetherRole.soft),
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        children: [
          Flexible(
            child: Text(
              label,
              maxLines: 1,
              overflow: TextOverflow.ellipsis,
              style: TextStyle(
                color: t.color(enabled ? AetherRole.text : AetherRole.muted),
              ),
            ),
          ),
          const Icon(Icons.expand_more, size: 20),
        ],
      ),
    ),
  );
}

Future<void> showAetherDialog(
  BuildContext context,
  String title, {
  required Widget content,
  String close = '关闭',
}) async {
  final t = AetherTheme.of(context);
  await showDialog<void>(
    context: context,
    animationStyle: t.reducedMotion ? AnimationStyle.noAnimation : null,
    builder: (context) => AlertDialog(
      backgroundColor: t.color(AetherRole.surface),
      shape: RoundedRectangleBorder(
        side: BorderSide(color: t.color(AetherRole.border)),
        borderRadius: BorderRadius.circular(t.panelRadius),
      ),
      scrollable: true,
      title: Text(title),
      content: content,
      actions: [AetherButton(close, onPressed: () => Navigator.pop(context))],
    ),
  );
}

Future<bool> showAetherConfirmDialog(
  BuildContext context,
  String title, {
  required String message,
  String confirm = '确定',
  String cancel = '取消',
  bool danger = false,
}) async {
  final t = AetherTheme.of(context);
  return await showDialog<bool>(
        context: context,
        animationStyle: t.reducedMotion ? AnimationStyle.noAnimation : null,
        builder: (context) => AlertDialog(
          backgroundColor: t.color(AetherRole.surface),
          shape: RoundedRectangleBorder(
            side: BorderSide(color: t.color(AetherRole.border)),
            borderRadius: BorderRadius.circular(t.panelRadius),
          ),
          scrollable: true,
          title: Text(title),
          content: Text(message),
          actions: [
            TextButton(
              autofocus: true,
              onPressed: () => Navigator.pop(context, false),
              child: Text(cancel),
            ),
            AetherButton(
              confirm,
              danger: danger,
              onPressed: () => Navigator.pop(context, true),
            ),
          ],
        ),
      ) ??
      false;
}

/// Only the active page is mounted. Keep durable state above this widget.
class AetherView<K extends Object> extends StatefulWidget {
  const AetherView({super.key, required this.page, required this.builder});
  final K page;
  final Widget Function(BuildContext, K) builder;

  @override
  State<AetherView<K>> createState() => _AetherViewState<K>();
}

class _AetherViewState<K extends Object> extends State<AetherView<K>>
    with SingleTickerProviderStateMixin {
  late K active = widget.page;
  late final controller = AnimationController(vsync: this, value: 1);
  bool reduced = false, leaving = false;

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    reduced = AetherTheme.of(context).reducedMotion;
    if (reduced) _showImmediately();
  }

  @override
  void didUpdateWidget(AetherView<K> oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (reduced || (widget.page == active && leaving)) {
      _showImmediately();
    } else if (widget.page != active && !leaving) {
      _switchPage();
    }
  }

  void _showImmediately() {
    leaving = false;
    active = widget.page;
    controller.value = 1;
  }

  Future<void> _switchPage() async {
    leaving = true;
    try {
      await controller
          .animateTo(
            0,
            duration: const Duration(milliseconds: AetherTokens.exit),
            curve: Curves.easeInCubic,
          )
          .orCancel;
      if (!mounted || !leaving) return;
      // While leaving, new requests only update widget.page.
      setState(() {
        active = widget.page;
        leaving = false;
      });
      controller.animateTo(
        1,
        duration: const Duration(milliseconds: AetherTokens.enter),
        curve: Curves.easeOutCubic,
      );
    } on TickerCanceled {
      // Cancelled by a return to the current page, reduced motion or disposal.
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
      excluding: leaving,
      child: ExcludeSemantics(
        excluding: leaving,
        child: KeyedSubtree(
          key: ValueKey(active),
          child: widget.builder(context, active),
        ),
      ),
    ),
    builder: (context, child) => IgnorePointer(
      ignoring: leaving,
      child: Opacity(
        opacity: controller.value,
        child: Transform.translate(
          offset: Offset(
            0,
            leaving ? 0 : (1 - controller.value) * AetherTokens.rise,
          ),
          child: child,
        ),
      ),
    ),
  );
}
