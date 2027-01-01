// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:material_ui/material_ui.dart';

import 'theme.dart';
import 'tokens.dart';

/// Show a modal side panel. Return a typed result via Navigator.pop in the builder.
Future<T?> showAetherDrawer<T>(
  BuildContext context,
  String title, {
  required WidgetBuilder builder,
  WidgetBuilder? footerBuilder,
  double width = 384,
  bool fromStart = false,
}) {
  assert(width > 0);
  final navigator = Navigator.of(context);
  final themes = InheritedTheme.capture(from: context, to: navigator.context);
  final theme = AetherTheme.of(context);
  final left = fromStart == (Directionality.of(context) == TextDirection.ltr);
  return navigator.push<T>(
    _DrawerRoute<T>(
      reduce: theme.reducedMotion,
      barrierLabel: MaterialLocalizations.of(context).modalBarrierDismissLabel,
      pageBuilder: (context, animation, _) => themes.wrap(
        LayoutBuilder(
          builder: (context, constraints) {
            final t = AetherTheme.of(context);
            final radius = Radius.circular(t.panelRadius);
            return Align(
              alignment: left ? Alignment.centerLeft : Alignment.centerRight,
              child: SlideTransition(
                position: animation.drive(
                  Tween(
                    begin: Offset(left ? -1 : 1, 0),
                    end: Offset.zero,
                  ).chain(CurveTween(curve: Curves.easeOutCubic)),
                ),
                child: SizedBox(
                  width: math.min(width, constraints.maxWidth * .9),
                  height: double.infinity,
                  child: Material(
                    color: t.color(AetherRole.surface),
                    borderRadius: left
                        ? BorderRadius.horizontal(right: radius)
                        : BorderRadius.horizontal(left: radius),
                    clipBehavior: Clip.antiAlias,
                    child: SafeArea(
                      child: Padding(
                        padding: EdgeInsets.fromLTRB(
                          t.padding,
                          12,
                          t.padding,
                          MediaQuery.viewInsetsOf(context).bottom + 12,
                        ),
                        child: _Contents(title, builder, footerBuilder),
                      ),
                    ),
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

class _Contents extends StatelessWidget {
  const _Contents(this.title, this.builder, this.footer);
  final String title;
  final WidgetBuilder builder;
  final WidgetBuilder? footer;

  @override
  Widget build(BuildContext context) {
    final header = Row(
      children: [
        Expanded(
          child: Semantics(
            header: true,
            namesRoute: true,
            child: Text(
              title,
              maxLines: 2,
              overflow: TextOverflow.ellipsis,
              style: Theme.of(context).textTheme.titleLarge,
            ),
          ),
        ),
        IconButton(
          tooltip: MaterialLocalizations.of(context).closeButtonTooltip,
          icon: const Icon(Icons.close),
          onPressed: () => Navigator.of(context).pop(),
        ),
      ],
    );
    // Keep the header and footer fixed normally. On a very short viewport
    // allow the whole panel to scroll without unmounting an active field.
    return LayoutBuilder(
      builder: (context, size) {
        final compact =
            size.maxHeight < 120 + MediaQuery.textScalerOf(context).scale(64);
        return SingleChildScrollView(
          primary: false,
          child: SizedBox(
            height: compact ? null : size.maxHeight,
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                header,
                Expanded(
                  flex: compact ? 0 : 1,
                  child: SingleChildScrollView(
                    primary: false,
                    padding: const EdgeInsets.symmetric(vertical: 12),
                    child: SizedBox(
                      width: double.infinity,
                      child: Builder(builder: builder),
                    ),
                  ),
                ),
                if (footer != null) Builder(builder: footer!),
              ],
            ),
          ),
        );
      },
    );
  }
}

class _DrawerRoute<T> extends RawDialogRoute<T> {
  _DrawerRoute({
    required this.reduce,
    required super.pageBuilder,
    required super.barrierLabel,
  }) : super(
         requestFocus: true,
         traversalEdgeBehavior: TraversalEdgeBehavior.closedLoop,
         transitionBuilder: (_, _, _, child) => child,
         transitionDuration: Duration(
           milliseconds: reduce ? 0 : AetherTokens.enter,
         ),
       );

  final bool reduce;
  @override
  Duration get reverseTransitionDuration =>
      Duration(milliseconds: reduce ? 0 : AetherTokens.exit);
}
