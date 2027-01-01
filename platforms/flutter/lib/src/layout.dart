// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'interaction.dart';
import 'theme.dart';
import 'tokens.dart';
import 'widgets.dart';

class AetherActionGroup extends StatelessWidget {
  const AetherActionGroup({
    super.key,
    required this.children,
    this.direction = Axis.horizontal,
    this.spacing = 10,
    this.alignment = WrapAlignment.end,
  }) : assert(spacing >= 0);
  final List<Widget> children;
  final Axis direction;
  final double spacing;
  final WrapAlignment alignment;

  @override
  Widget build(BuildContext context) => direction == Axis.vertical
      ? Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.stretch,
          spacing: spacing,
          children: children,
        )
      : Wrap(
          alignment: alignment,
          spacing: spacing,
          runSpacing: spacing,
          crossAxisAlignment: WrapCrossAlignment.center,
          children: children,
        );
}

/// SwitchListTile needs a finite width even when wrapped.
class AetherSwitchGroup extends StatelessWidget {
  const AetherSwitchGroup({
    super.key,
    required this.children,
    this.minimumWidth = 180,
    this.spacing = 18,
  }) : assert(minimumWidth > 0),
       assert(spacing >= 0);
  final List<AetherSwitch> children;
  final double minimumWidth, spacing;

  @override
  Widget build(BuildContext context) => LayoutBuilder(
    builder: (context, size) {
      if (children.isEmpty) return const SizedBox.shrink();
      final available = size.hasBoundedWidth ? size.maxWidth : minimumWidth;
      final count = ((available + spacing) / (minimumWidth + spacing))
          .floor()
          .clamp(1, children.length);
      final width = (available - (count - 1) * spacing) / count;
      return Wrap(
        spacing: spacing,
        children: [
          for (final child in children) SizedBox(width: width, child: child),
        ],
      );
    },
  );
}

class AetherTopBar extends StatelessWidget {
  const AetherTopBar(
    this.title, {
    super.key,
    this.options = const [],
    this.selected = 0,
    this.onSelected,
    this.actions = const [],
    this.footer = false,
  });
  final String title;
  final List<String> options;
  final int selected;
  final ValueChanged<int>? onSelected;
  final List<Widget> actions;
  final bool footer;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    assert(options.isEmpty || onSelected != null);
    final edge = BorderSide(color: t.color(AetherRole.border));
    return DecoratedBox(
      decoration: BoxDecoration(
        border: footer ? Border(top: edge) : Border(bottom: edge),
      ),
      child: Padding(
        padding: const EdgeInsets.symmetric(vertical: 10),
        child: Wrap(
          alignment: WrapAlignment.spaceBetween,
          spacing: 12,
          runSpacing: 8,
          crossAxisAlignment: WrapCrossAlignment.center,
          children: [
            if (title.isNotEmpty)
              Text(
                title,
                style: Theme.of(context).textTheme.titleMedium
                    ?.copyWith(fontWeight: FontWeight.w700),
              ),
            if (options.isNotEmpty)
              AetherTabs(options, selected: selected, onSelected: onSelected!),
            if (actions.isNotEmpty) AetherActionGroup(children: actions),
          ],
        ),
      ),
    );
  }
}

class AetherBottomBar extends AetherTopBar {
  const AetherBottomBar(
    super.title, {
    super.key,
    super.options,
    super.selected,
    super.onSelected,
    super.actions,
  }) : super(footer: true);
}

class AetherStatusBar extends StatelessWidget {
  const AetherStatusBar(
    this.text, {
    super.key,
    this.detail,
    this.tone = AetherTone.primary,
  });
  final String text;
  final String? detail;
  final AetherTone tone;
  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return Semantics(
      liveRegion: true,
      child: Wrap(
        alignment: WrapAlignment.spaceBetween,
        spacing: 12,
        runSpacing: 6,
        crossAxisAlignment: WrapCrossAlignment.center,
        children: [
          AetherBadge(text, tone: tone),
          if (detail != null)
            Text(detail!, style: TextStyle(color: t.color(AetherRole.muted))),
        ],
      ),
    );
  }
}

MenuStyle _menuStyle(BuildContext context) {
  final t = AetherTheme.of(context);
  return MenuStyle(
    backgroundColor: WidgetStatePropertyAll(t.color(AetherRole.surface)),
    shape: WidgetStatePropertyAll(
      RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(t.controlRadius),
      ),
    ),
  );
}

List<Widget> _entries(List<AetherItem> items, ValueChanged<String>? select) => [
  for (final item in items)
    MenuItemButton(
      onPressed: item.enabled && select != null ? () => select(item.id) : null,
      leadingIcon: item.checked
          ? const Icon(Icons.check, size: 18)
          : item.icon == null
          ? null
          : Text(item.icon!),
      child: Text(item.title),
    ),
];

/// A row of native Flutter menus with arrow key navigation.
class AetherMenuBar extends StatelessWidget {
  const AetherMenuBar({super.key, required this.menus});
  final List<AetherMenu> menus;
  @override
  Widget build(BuildContext context) {
    if (menus.isEmpty) return const SizedBox.shrink();
    final style = _menuStyle(context);
    return SingleChildScrollView(
      scrollDirection: Axis.horizontal,
      child: MenuBar(
        style: style.copyWith(elevation: const WidgetStatePropertyAll(0)),
        children: [
          for (final menu in menus)
            SubmenuButton(
              menuStyle: style,
              menuChildren: menu.onSelected == null
                  ? const []
                  : _entries(menu.items, menu.onSelected),
              child: Text(menu.title),
            ),
        ],
      ),
    );
  }
}

class AetherContextMenu extends StatelessWidget {
  const AetherContextMenu({
    super.key,
    required this.child,
    required this.items,
    required this.onSelected,
  });
  final Widget child;
  final List<AetherItem> items;
  final ValueChanged<String>? onSelected;

  @override
  Widget build(BuildContext context) {
    if (onSelected == null || !items.any((item) => item.enabled)) return child;
    return MenuAnchor(
      style: _menuStyle(context),
      menuChildren: _entries(items, onSelected),
      builder: (context, controller, child) => CallbackShortcuts(
        bindings: {
          const SingleActivator(LogicalKeyboardKey.contextMenu):
              controller.open,
          const SingleActivator(LogicalKeyboardKey.f10, shift: true):
              controller.open,
        },
        child: Focus(
          child: GestureDetector(
            behavior: HitTestBehavior.opaque,
            onSecondaryTapUp: (event) =>
                controller.open(position: event.localPosition),
            onLongPressStart: (event) =>
                controller.open(position: event.localPosition),
            child: child,
          ),
        ),
      ),
      child: child,
    );
  }
}

/// The fraction is the first pane's share of available space, excluding the handle.
/// Both panes must be bounded. If minimums conflict, shrink them proportionally.
class AetherSplitView extends StatefulWidget {
  const AetherSplitView({
    super.key,
    required this.first,
    required this.second,
    required this.fraction,
    required this.onChanged,
    this.direction = Axis.horizontal,
    this.minimumFirst = 80,
    this.minimumSecond = 80,
    this.label = '调整分栏',
  }) : assert(fraction >= 0 && fraction <= 1),
       assert(minimumFirst >= 0 && minimumSecond >= 0);
  final Widget first, second;
  final Axis direction;
  final double fraction, minimumFirst, minimumSecond;
  final String label;
  final ValueChanged<double>? onChanged;

  @override
  State<AetherSplitView> createState() => _SplitState();
}

class _SplitState extends State<AetherSplitView> {
  bool focus = false, hover = false;
  double start = 0, position = 0;
  @override
  Widget build(BuildContext context) {
    final horizontal = widget.direction == Axis.horizontal;
    final reverse =
        horizontal && Directionality.of(context) == TextDirection.rtl;
    final t = AetherTheme.of(context);
    return LayoutBuilder(
      builder: (context, size) {
        assert(
          size.hasBoundedHeight && size.hasBoundedWidth,
          'AetherSplitView requires bounded width and height.',
        );
        final length = horizontal ? size.maxWidth : size.maxHeight;
        final handle = math.min(28.0, length);
        final space = length - handle;
        final minimum = widget.minimumFirst + widget.minimumSecond;
        final locked = space <= minimum;
        final low = locked
            ? (minimum == 0 ? 0.5 : widget.minimumFirst / minimum)
            : widget.minimumFirst / space;
        final high = locked ? low : 1 - widget.minimumSecond / space;
        final value = widget.fraction.clamp(low, high);
        final enabled = widget.onChanged != null && !locked;
        void change(double next) {
          final clamped = next.clamp(low, high);
          if (enabled && value != clamped) widget.onChanged!(clamped);
        }

        double axis(Offset point) => horizontal ? point.dx : point.dy;
        void begin(DragStartDetails event) {
          start = axis(event.globalPosition);
          position = value;
        }

        void move(DragUpdateDetails event) {
          change(
            position +
                (axis(event.globalPosition) - start) *
                    (reverse ? -1 : 1) /
                    space,
          );
        }

        final step = reverse ? -.05 : .05;
        String percent(double v) => '${(v.clamp(low, high) * 100).round()}%';
        final divider = Semantics(
          container: true,
          increasedValue: enabled && value < high ? percent(value + .05) : null,
          decreasedValue: enabled && value > low ? percent(value - .05) : null,
          label: widget.label,
          slider: true,
          enabled: enabled,
          value: percent(value),
          onIncrease: enabled && value < high
              ? () => change(value + .05)
              : null,
          onDecrease: enabled && value > low ? () => change(value - .05) : null,
          child: CallbackShortcuts(
            bindings: enabled
                ? {
                    SingleActivator(
                      horizontal
                          ? LogicalKeyboardKey.arrowLeft
                          : LogicalKeyboardKey.arrowUp,
                    ): () =>
                        change(value - step),
                    SingleActivator(
                      horizontal
                          ? LogicalKeyboardKey.arrowRight
                          : LogicalKeyboardKey.arrowDown,
                    ): () =>
                        change(value + step),
                    const SingleActivator(LogicalKeyboardKey.home): () =>
                        change(low),
                    const SingleActivator(LogicalKeyboardKey.end): () =>
                        change(high),
                  }
                : {},
            child: FocusableActionDetector(
              enabled: enabled,
              mouseCursor: !enabled
                  ? SystemMouseCursors.basic
                  : horizontal
                  ? SystemMouseCursors.resizeColumn
                  : SystemMouseCursors.resizeRow,
              onShowFocusHighlight: (v) => setState(() => focus = v),
              onShowHoverHighlight: (v) => setState(() => hover = v),
              child: GestureDetector(
                behavior: HitTestBehavior.opaque,
                onDoubleTap: enabled ? () => change(.5) : null,
                onHorizontalDragStart: enabled && horizontal ? begin : null,
                onHorizontalDragUpdate: enabled && horizontal ? move : null,
                onVerticalDragStart: enabled && !horizontal ? begin : null,
                onVerticalDragUpdate: enabled && !horizontal ? move : null,
                child: Center(
                  child: AnimatedContainer(
                    duration: t.fast,
                    height: horizontal ? 48 : 4,
                    width: horizontal ? 4 : 48,
                    decoration: BoxDecoration(
                      borderRadius: BorderRadius.circular(t.microRadius),
                      color: t.color(
                        focus || hover ? AetherRole.primary : AetherRole.muted,
                      ),
                    ),
                  ),
                ),
              ),
            ),
          ),
        );
        Widget segment(double extent, Widget child) => SizedBox(
          width: horizontal ? extent : null,
          height: horizontal ? null : extent,
          child: child,
        );
        return Flex(
          direction: widget.direction,
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            segment(value * space, widget.first),
            segment(handle, divider),
            Expanded(child: widget.second),
          ],
        );
      },
    );
  }
}
