// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:material_ui/material_ui.dart';

import 'theme.dart';
import 'tokens.dart';

/// Recomputed in overlay coordinates after a scroll, resize, or inset change.
Widget anchoredPanel(
  BuildContext context,
  OverlayChildLayoutInfo info, {
  required Widget child,
  VoidCallback? onAnchorHidden,
  double? width,
  double maxHeight = 248,
  double gap = 4,
}) {
  final anchor = MatrixUtils.transformRect(
    info.childPaintTransform,
    Offset.zero & info.childSize,
  );
  // Scaffold may already have consumed the keyboard inset in the anchor subtree.
  final media = MediaQueryData.fromView(View.of(context));
  final safe = media.padding;
  final bottom =
      info.overlaySize.height - media.viewInsets.bottom - safe.bottom;
  final above = anchor.top - safe.top - gap - 4;
  final below = bottom - anchor.bottom - gap - 4;
  final up = below < math.min(200.0, maxHeight) && above > below;
  final available = up ? above : below;
  final start = safe.left + 8;
  final end = info.overlaySize.width - safe.right - 8;
  if (available <= 0 ||
      anchor.bottom <= safe.top ||
      anchor.top >= bottom ||
      anchor.right <= safe.left ||
      anchor.left >= info.overlaySize.width - safe.right ||
      anchor.isEmpty ||
      end <= start) {
    // OverlayChildLayoutBuilder runs during layout. Close interactive panels
    // after this frame so they do not keep an invisible back-stack entry.
    if (onAnchorHidden != null) {
      WidgetsBinding.instance.addPostFrameCallback((_) {
        if (context.mounted) onAnchorHidden();
      });
    }
    return const SizedBox.shrink();
  }
  final panelWidth = math.min(width ?? anchor.width, end - start);
  final left = Directionality.of(context) == TextDirection.ltr
      ? anchor.left
      : anchor.right - panelWidth;
  final t = AetherTheme.of(context);
  return Stack(
    children: [
      Positioned(
        left: left.clamp(start, math.max(start, end - panelWidth)),
        width: panelWidth,
        top: up ? null : anchor.bottom + gap,
        bottom: up ? info.overlaySize.height - anchor.top + gap : null,
        child: ConstrainedBox(
          constraints: BoxConstraints(
            maxHeight: math.min(maxHeight, available),
          ),
          child: Material(
            color: t.color(AetherRole.surface),
            elevation: 4,
            animationDuration: t.fast,
            clipBehavior: Clip.antiAlias,
            shape: RoundedRectangleBorder(
              side: BorderSide(color: t.color(AetherRole.border)),
              borderRadius: BorderRadius.circular(t.controlRadius),
            ),
            child: child,
          ),
        ),
      ),
    ],
  );
}
