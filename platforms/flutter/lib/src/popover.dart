// SPDX-License-Identifier: Apache-2.0
import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'anchored_panel.dart';
import 'theme.dart';
import 'tokens.dart';

/// For short descriptions only. Use AetherPopover for interactive content.
class AetherTooltip extends StatelessWidget {
  const AetherTooltip(
    this.message, {
    super.key,
    required this.child,
    this.delay = const Duration(milliseconds: 550),
    this.preferBelow = false,
  });
  final String message;
  final Duration delay;
  final bool preferBelow;
  final Widget child;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return Tooltip(
      message: message,
      waitDuration: delay,
      showOnFocus: true,
      preferBelow: preferBelow,
      constraints: const BoxConstraints(maxWidth: 300),
      margin: const EdgeInsets.symmetric(horizontal: 10),
      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
      decoration: BoxDecoration(
        color: t.color(AetherRole.text),
        borderRadius: BorderRadius.circular(t.controlRadius),
      ),
      textStyle: TextStyle(color: t.color(AetherRole.bg), fontSize: 13),
      child: child,
    );
  }
}

/// A non-modal panel anchored to a focusable trigger. The trigger receives a
/// toggle callback; the panel receives a close callback that restores focus.
class AetherPopover extends StatefulWidget {
  const AetherPopover({
    super.key,
    required this.trigger,
    required this.builder,
    this.width = 304,
  }) : assert(width > 0);
  final Widget Function(BuildContext context, VoidCallback toggle) trigger;
  final Widget Function(BuildContext context, VoidCallback close) builder;
  final double width;

  @override
  State<AetherPopover> createState() => _AetherPopoverState();
}

class _AetherPopoverState extends State<AetherPopover>
    with SingleTickerProviderStateMixin {
  final _portal = OverlayPortalController();
  final _trigger = FocusNode(canRequestFocus: false);
  final _panel = FocusScopeNode(
    traversalEdgeBehavior: TraversalEdgeBehavior.parentScope,
  );
  late final _opacity = AnimationController(vsync: this);
  LocalHistoryEntry? _entry;
  bool _open = false;

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    final t = AetherTheme.of(context);
    _opacity.duration = t.fast;
    _opacity.reverseDuration = Duration(
      milliseconds: t.reducedMotion ? 0 : AetherTokens.exit,
    );
  }

  void _toggle() {
    if (_open) {
      _close();
      return;
    }
    final route = ModalRoute.of(context);
    if (route != null) {
      _entry = LocalHistoryEntry(
        impliesAppBarDismissal: false,
        onRemove: () {
          if (_entry != null) {
            _entry = null;
            _close();
          }
        },
      );
      route.addLocalHistoryEntry(_entry!);
    }
    setState(() => _open = true);
    _portal.show();
    _opacity.forward();
    WidgetsBinding.instance.addPostFrameCallback((_) {
      if (!mounted || !_open) return;
      (_panel.traversalDescendants.firstOrNull ?? _panel).requestFocus();
    });
  }

  void _close({bool restoreFocus = true}) {
    if (!_open || !mounted) return;
    setState(() => _open = false);
    final entry = _entry;
    _entry = null;
    entry?.remove();
    if (restoreFocus) _trigger.traversalDescendants.firstOrNull?.requestFocus();
    _opacity.reverse().then((_) {
      if (mounted && !_open) _portal.hide();
    });
  }

  Widget _buildPanel(BuildContext context, OverlayChildLayoutInfo info) =>
      IgnorePointer(
        ignoring: !_open,
        child: FadeTransition(
          opacity: _opacity,
          child: anchoredPanel(
            context,
            info,
            width: widget.width,
            onAnchorHidden: _open ? () => _close(restoreFocus: false) : null,
            maxHeight: double.infinity,
            gap: 6,
            child: TapRegion(
              groupId: _trigger,
              child: FocusScope(
                node: _panel,
                onFocusChange: (focused) {
                  if (!focused) _close(restoreFocus: false);
                },
                onKeyEvent: (_, event) {
                  if (event is KeyDownEvent &&
                      event.logicalKey == LogicalKeyboardKey.escape) {
                    _close();
                    return KeyEventResult.handled;
                  }
                  return KeyEventResult.ignored;
                },
                child: SingleChildScrollView(
                  primary: false,
                  padding: const EdgeInsets.all(16),
                  child: Builder(
                    builder: (context) => widget.builder(context, _close),
                  ),
                ),
              ),
            ),
          ),
        ),
      );

  @override
  Widget build(BuildContext context) => OverlayPortal.overlayChildLayoutBuilder(
    controller: _portal,
    overlayChildBuilder: _buildPanel,
    child: TapRegion(
      groupId: _trigger,
      onTapOutside: _open ? (_) => _close(restoreFocus: false) : null,
      child: Focus(
        focusNode: _trigger,
        canRequestFocus: false,
        child: Semantics(
          expanded: _open,
          child: widget.trigger(context, _toggle),
        ),
      ),
    ),
  );

  @override
  void dispose() {
    final entry = _entry;
    _entry = null;
    entry?.remove();
    _opacity.dispose();
    _trigger.dispose();
    _panel.dispose();
    super.dispose();
  }
}
