// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:material_ui/material_ui.dart';

import 'theme.dart';
import 'tokens.dart';
import 'widgets.dart';

Widget _title(BuildContext context, String title) => Semantics(
  header: true,
  child: Text(
    title,
    style: Theme.of(context).textTheme.titleLarge
        ?.copyWith(fontWeight: FontWeight.w600),
  ),
);

Widget _muted(BuildContext context, String text) => Text(
  text,
  style: TextStyle(color: AetherTheme.of(context).color(AetherRole.muted)),
);

Widget _actions(List<Widget> children) => Wrap(
  spacing: 8,
  runSpacing: 8,
  crossAxisAlignment: WrapCrossAlignment.center,
  children: children,
);

/// A heading and optional controls above a content slot. The child retains
/// its identity when actions appear, disappear or wrap.
class AetherContentPanel extends StatelessWidget {
  const AetherContentPanel(
    this.title, {
    super.key,
    this.caption,
    this.description,
    this.actions = const [],
    this.controls = const [],
    required this.child,
    this.container,
  });
  final String title;
  final String? caption, description;
  final List<Widget> actions, controls;
  final Widget child;
  final bool? container;
  @override
  Widget build(BuildContext context) => AetherCard(
    container: container,
    child: Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      mainAxisSize: MainAxisSize.min,
      spacing: 12,
      children: [
        Wrap(
          alignment: WrapAlignment.spaceBetween,
          crossAxisAlignment: WrapCrossAlignment.center,
          spacing: 12,
          runSpacing: 8,
          children: [
            Column(
              mainAxisSize: MainAxisSize.min,
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                if (caption != null) _muted(context, caption!),
                _title(context, title),
              ],
            ),
            if (actions.isNotEmpty) _actions(actions),
          ],
        ),
        if (description != null) _muted(context, description!),
        if (controls.isNotEmpty) _actions(controls),
        KeyedSubtree(key: const ValueKey('body'), child: child),
      ],
    ),
  );
}

/// A cover or icon, title, description, metadata and actions.
class AetherDetailHeader extends StatelessWidget {
  const AetherDetailHeader(
    this.title, {
    super.key,
    this.eyebrow,
    this.description,
    this.meta = const [],
    this.cover,
    this.actions = const [],
    this.container,
  });
  final String title;
  final String? eyebrow, description;
  final List<String> meta;
  final Widget? cover;
  final List<Widget> actions;
  final bool? container;
  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return AetherCard(
      container: container,
      child: LayoutBuilder(
        builder: (context, box) {
          final compact =
              !box.hasBoundedWidth ||
              box.maxWidth < 320 + MediaQuery.textScalerOf(context).scale(40);
          return Flex(
            direction: compact ? Axis.vertical : Axis.horizontal,
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            spacing: 16,
            children: [
              if (cover != null)
                ClipRRect(
                  borderRadius: BorderRadius.circular(t.controlRadius),
                  child: SizedBox.square(
                    dimension: math.min(compact ? 72.0 : 108.0, box.maxWidth),
                    child: cover,
                  ),
                ),
              Flexible(
                flex: compact ? 0 : 1,
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  mainAxisSize: MainAxisSize.min,
                  spacing: 7,
                  children: [
                    if (eyebrow != null)
                      Text(
                        eyebrow!,
                        style: TextStyle(
                          color: t.color(AetherRole.primary),
                          fontWeight: FontWeight.w600,
                        ),
                      ),
                    _title(context, title),
                    if (description != null) _muted(context, description!),
                    if (meta.isNotEmpty) _muted(context, meta.join('  ·  ')),
                    if (actions.isNotEmpty) _actions(actions),
                  ],
                ),
              ),
            ],
          );
        },
      ),
    );
  }
}

class AetherStatCard extends StatelessWidget {
  const AetherStatCard(
    this.label, {
    super.key,
    required this.value,
    this.trend,
    this.meta,
    this.tone = AetherTone.primary,
    this.child,
    this.container,
  });
  final String label, value;
  final String? trend, meta;
  final AetherTone tone;
  final Widget? child;
  final bool? container;
  @override
  Widget build(BuildContext context) => AetherCard(
    container: container,
    child: Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      mainAxisSize: MainAxisSize.min,
      spacing: 8,
      children: [
        Wrap(
          spacing: 8,
          runSpacing: 6,
          alignment: WrapAlignment.spaceBetween,
          crossAxisAlignment: WrapCrossAlignment.center,
          children: [
            _muted(context, label),
            if (trend != null) AetherBadge(trend!, tone: tone),
          ],
        ),
        Text(
          value,
          style: Theme.of(context).textTheme.headlineSmall
              ?.copyWith(fontWeight: FontWeight.bold),
        ),
        if (meta != null) _muted(context, meta!),
        if (child != null) child!,
      ],
    ),
  );
}

@immutable
class AetherSummaryItem {
  const AetherSummaryItem(this.label, this.value, {this.tone});
  final String label;
  final String? value;
  final AetherTone? tone;
}

/// Equal-width fields reflow with available width and the user's text scale.
class AetherSummary extends StatelessWidget {
  const AetherSummary({
    super.key,
    required this.items,
    this.title,
    this.minimumColumnWidth = 158,
    this.maximumColumns = 4,
    this.container,
  }) : assert(minimumColumnWidth > 0),
       assert(maximumColumns > 0);
  final List<AetherSummaryItem> items;
  final String? title;
  final double minimumColumnWidth;
  final int maximumColumns;
  final bool? container;
  @override
  Widget build(BuildContext context) {
    if (items.isEmpty) return const SizedBox.shrink();
    final t = AetherTheme.of(context);
    return AetherCard(
      container: container,
      child: Column(
        mainAxisSize: MainAxisSize.min,
        crossAxisAlignment: CrossAxisAlignment.stretch,
        spacing: 14,
        children: [
          if (title != null) _title(context, title!),
          LayoutBuilder(
            builder: (context, box) {
              final min =
                  minimumColumnWidth *
                  math.max(
                    1.0,
                    MediaQuery.textScalerOf(context).scale(16) / 16,
                  );
              final count = box.hasBoundedWidth
                  ? ((box.maxWidth + 12) / (min + 12)).floor().clamp(
                      1,
                      math.min(maximumColumns, items.length),
                    )
                  : 1;
              final width = box.hasBoundedWidth
                  ? (box.maxWidth + 12) / count - 12
                  : min;
              return Wrap(
                spacing: 12,
                runSpacing: 14,
                children: [
                  for (final item in items)
                    SizedBox(
                      width: width,
                      child: MergeSemantics(
                        child: Column(
                          mainAxisSize: MainAxisSize.min,
                          crossAxisAlignment: CrossAxisAlignment.start,
                          spacing: 4,
                          children: [
                            _muted(context, item.label),
                            Text(
                              item.value ?? '—',
                              style: TextStyle(
                                fontSize: 16,
                                fontWeight: FontWeight.w600,
                                color: t.color(
                                  item.tone?.ink ?? AetherRole.text,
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
        ],
      ),
    );
  }
}
