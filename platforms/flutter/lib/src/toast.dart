// SPDX-License-Identifier: Apache-2.0
import 'dart:async';

import 'package:material_ui/material_ui.dart';

import 'theme.dart';

/// One toast stack per host. Put this under MaterialApp, around the page shell.
class AetherToast extends StatefulWidget {
  const AetherToast({super.key, required this.child});
  final Widget child;

  /// A zero duration keeps the message visible until closed or evicted.
  static void show(
    BuildContext context,
    String message, {
    AetherTone tone = AetherTone.primary,
    Duration duration = const Duration(milliseconds: 3600),
  }) {
    assert(!duration.isNegative);
    if (message.trim().isEmpty) return;
    _of(context).add(_Message(message, tone, duration));
  }

  static void clear(BuildContext context) => _of(context).clear();

  static _AetherToastState _of(BuildContext context) =>
      context.findAncestorStateOfType<_AetherToastState>() ??
      (throw FlutterError(
        'Wrap the page in AetherToast before showing a message.',
      ));

  @override
  State<AetherToast> createState() => _AetherToastState();
}

class _Message {
  const _Message(this.text, this.tone, this.duration);
  final String text;
  final AetherTone tone;
  final Duration duration;
}

class _AetherToastState extends State<AetherToast> {
  final _controller = OverlayPortalController();
  final _messages = <_Message>[];

  void add(_Message item) {
    setState(() {
      if (_messages.length == 3) _messages.removeAt(0);
      _messages.add(item);
    });
    _controller.show();
  }

  void clear() {
    setState(_messages.clear);
    _controller.hide();
  }

  void _remove(_Message item) {
    if (!mounted || !_messages.contains(item)) return;
    setState(() => _messages.remove(item));
    if (_messages.isEmpty) _controller.hide();
  }

  @override
  Widget build(BuildContext context) => OverlayPortal(
    controller: _controller,
    overlayChildBuilder: (context) => SafeArea(
      child: Padding(
        padding: EdgeInsets.fromLTRB(
          16,
          16,
          16,
          16 + MediaQuery.viewInsetsOf(context).bottom,
        ),
        child: Align(
          alignment: AlignmentDirectional.bottomEnd,
          child: ConstrainedBox(
            constraints: const BoxConstraints(maxWidth: 340),
            child: SingleChildScrollView(
              reverse: true,
              primary: false,
              child: Column(
                mainAxisSize: MainAxisSize.min,
                spacing: 8,
                children: [
                  for (final item in _messages)
                    _ToastTile(
                      key: ObjectKey(item),
                      item: item,
                      remove: () => _remove(item),
                    ),
                ],
              ),
            ),
          ),
        ),
      ),
    ),
    child: widget.child,
  );
}

class _ToastTile extends StatefulWidget {
  const _ToastTile({super.key, required this.item, required this.remove});
  final _Message item;
  final VoidCallback remove;

  @override
  State<_ToastTile> createState() => _ToastTileState();
}

class _ToastTileState extends State<_ToastTile>
    with SingleTickerProviderStateMixin {
  late final _opacity = AnimationController(vsync: this);
  Timer? _timer;
  bool _hovered = false, _focused = false, _leaving = false;

  @override
  void initState() {
    super.initState();
    _schedule();
  }

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    _opacity.duration = AetherTheme.of(context).fast;
    if (!_leaving) _opacity.forward();
  }

  void _schedule() {
    _timer?.cancel();
    if (_hovered ||
        _focused ||
        _leaving ||
        widget.item.duration == Duration.zero)
      return;
    _timer = Timer(widget.item.duration, _dismiss);
  }

  void _dismiss() {
    if (_leaving) return;
    _leaving = true;
    _timer?.cancel();
    _opacity.reverse().then((_) {
      if (mounted) widget.remove();
    });
  }

  @override
  void dispose() {
    _timer?.cancel();
    _opacity.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final tone = widget.item.tone;
    final ink = t.color(tone.ink);
    final icon = switch (tone) {
      AetherTone.primary => Icons.info_outline,
      AetherTone.success => Icons.check_circle_outline,
      AetherTone.warning => Icons.warning_amber_rounded,
      AetherTone.danger => Icons.error_outline,
    };
    return FadeTransition(
      opacity: _opacity,
      child: MouseRegion(
        onEnter: (_) {
          _hovered = true;
          _schedule();
        },
        onExit: (_) {
          _hovered = false;
          _schedule();
        },
        child: Focus(
          canRequestFocus: false,
          onFocusChange: (focused) {
            _focused = focused;
            _schedule();
          },
          child: Semantics(
            liveRegion: true,
            container: true,
            child: Material(
              elevation: 2,
              color: t.color(tone.fill),
              animationDuration: t.fast,
              borderRadius: BorderRadius.circular(t.controlRadius),
              child: Padding(
                padding: const EdgeInsetsDirectional.only(start: 14, end: 4),
                child: Row(
                  spacing: 10,
                  children: [
                    Icon(icon, size: 20, color: ink),
                    Expanded(
                      child: Padding(
                        padding: const EdgeInsets.symmetric(vertical: 12),
                        child: Text(
                          widget.item.text,
                          style: TextStyle(color: ink),
                        ),
                      ),
                    ),
                    IconButton(
                      onPressed: _dismiss,
                      tooltip: '关闭通知',
                      color: ink,
                      icon: const Icon(Icons.close, size: 18),
                    ),
                  ],
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }
}
