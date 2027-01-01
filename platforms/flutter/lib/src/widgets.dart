// SPDX-License-Identifier: Apache-2.0
import 'dart:ui' show ImageFilter;

import 'package:material_ui/material_ui.dart';

import 'input_style.dart';
import 'theme.dart';
import 'tokens.dart';

class AetherCard extends StatelessWidget {
  const AetherCard({
    super.key,
    this.container,
    this.backdrop = false,
    required this.child,
  });
  final bool? container;
  final bool backdrop;
  final Widget child;

  @override
  Widget build(BuildContext context) => AetherSurfaceBox(
    container: container,
    backdrop: backdrop,
    shadow: true,
    child: Padding(
      padding: EdgeInsets.all(AetherTheme.of(context).padding),
      child: child,
    ),
  );
}

/// Unpadded glass or opaque shell. Backdrop sampling is opt-in and clipped.
class AetherSurfaceBox extends StatelessWidget {
  const AetherSurfaceBox({
    super.key,
    this.container,
    this.backdrop = false,
    this.shadow = false,
    required this.child,
  });
  final bool? container;
  final bool backdrop, shadow;
  final Widget child;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final radius = BorderRadius.circular(t.panelRadius);
    final visible = t.showsContainer(container);
    final sample = visible && backdrop && t.blur > 0;
    final layer = t.color(AetherRole.surface).withValues(alpha: t.opacity);
    final fill = sample
        ? layer
        : Color.alphaBlend(layer, t.color(AetherRole.soft));
    // Keep the child mounted when the shell is disabled or the theme changes.
    return DecoratedBox(
      decoration: BoxDecoration(
        borderRadius: radius,
        boxShadow: visible && shadow
            ? [
                BoxShadow(
                  color: t.color(AetherRole.text).withValues(alpha: .08),
                  blurRadius: 18,
                  offset: const Offset(2, 6),
                ),
              ]
            : null,
      ),
      child: ClipRRect(
        borderRadius: radius,
        clipBehavior: visible ? Clip.antiAlias : Clip.none,
        child: BackdropFilter(
          enabled: sample,
          filter: ImageFilter.blur(sigmaX: t.blur, sigmaY: t.blur),
          child: Material(
            color: visible ? fill : Colors.transparent,
            animationDuration: t.fast,
            child: child,
          ),
        ),
      ),
    );
  }
}

class AetherButton extends StatelessWidget {
  const AetherButton(
    this.title, {
    super.key,
    required this.onPressed,
    this.danger = false,
  });
  final String title;
  final VoidCallback? onPressed;
  final bool danger;
  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return FilledButton(
      onPressed: onPressed,
      style: FilledButton.styleFrom(
        backgroundColor: t.color(
          danger ? AetherRole.danger : AetherRole.primary,
        ),
        foregroundColor: t.color(
          danger ? AetherRole.onDanger : AetherRole.onPrimary,
        ),
        animationDuration: t.fast,
        minimumSize: Size(48, t.controlHeight),
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(t.controlRadius),
        ),
      ),
      child: Text(title),
    );
  }
}

class AetherBadge extends StatelessWidget {
  const AetherBadge(this.text, {super.key, this.tone = AetherTone.primary});
  final String text;
  final AetherTone tone;
  @override
  Widget build(BuildContext context) => _Label(text, tone, compact: true);
}

class AetherNotice extends StatelessWidget {
  const AetherNotice(this.text, {super.key, this.tone = AetherTone.primary});
  final String text;
  final AetherTone tone;
  @override
  Widget build(BuildContext context) => _Label(text, tone, compact: false);
}

class _Label extends StatelessWidget {
  const _Label(this.text, this.tone, {required this.compact});
  final String text;
  final AetherTone tone;
  final bool compact;
  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return Semantics(
      liveRegion: !compact,
      child: Container(
        width: compact ? null : double.infinity,
        padding: compact
            ? const EdgeInsets.symmetric(horizontal: 10, vertical: 5)
            : const EdgeInsets.all(12),
        decoration: BoxDecoration(
          color: t.color(tone.fill),
          borderRadius: BorderRadius.circular(
            compact ? t.microRadius : t.controlRadius,
          ),
        ),
        child: Text(
          text,
          style: TextStyle(
            color: t.color(tone.ink),
            fontWeight: compact ? FontWeight.w600 : null,
          ),
        ),
      ),
    );
  }
}

class AetherTextField extends StatelessWidget {
  const AetherTextField(
    this.title, {
    super.key,
    this.controller,
    this.onChanged,
    this.error,
    this.enabled = true,
    this.initialValue,
  }) : assert(controller == null || initialValue == null);
  final String title;
  final TextEditingController? controller;
  final ValueChanged<String>? onChanged;
  final String? error, initialValue;
  final bool enabled;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return TextFormField(
      controller: controller,
      initialValue: initialValue,
      onChanged: onChanged,
      enabled: enabled,
      style: TextStyle(color: t.color(AetherRole.text)),
      decoration: inputDecoration(t, title, error: error),
    );
  }
}

class AetherSwitch extends StatelessWidget {
  const AetherSwitch(
    this.title, {
    super.key,
    required this.value,
    required this.onChanged,
  });
  final String title;
  final bool value;
  final ValueChanged<bool>? onChanged;
  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return SwitchListTile(
      value: value,
      onChanged: onChanged,
      contentPadding: EdgeInsets.zero,
      title: Text(title, style: TextStyle(color: t.color(AetherRole.text))),
      activeTrackColor: t.color(AetherRole.primary),
      activeThumbColor: t.color(AetherRole.onPrimary),
    );
  }
}

class AetherSlider extends StatelessWidget {
  const AetherSlider(
    this.title, {
    super.key,
    required this.value,
    required this.onChanged,
  });
  final String title;
  final double value;
  final ValueChanged<double>? onChanged;
  @override
  Widget build(BuildContext context) => Semantics(
    label: title,
    child: Slider(
      value: value.clamp(0.0, 1.0).toDouble(),
      onChanged: onChanged,
      activeColor: AetherTheme.of(context).color(AetherRole.primary),
    ),
  );
}

class AetherProgress extends StatelessWidget {
  const AetherProgress(this.title, {super.key, required this.value});
  final String title;
  final double value;
  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return TweenAnimationBuilder<double>(
      tween: Tween(end: value.clamp(0.0, 1.0).toDouble()),
      duration: t.slow,
      curve: Curves.easeOut,
      builder: (context, v, _) => LinearProgressIndicator(
        semanticsLabel: title,
        value: v,
        color: t.color(AetherRole.primary),
        backgroundColor: t.color(AetherRole.soft),
      ),
    );
  }
}

class AetherDivider extends StatelessWidget {
  const AetherDivider({super.key});
  @override
  Widget build(BuildContext context) =>
      Divider(color: AetherTheme.of(context).color(AetherRole.border));
}

class AetherTabs extends StatelessWidget {
  const AetherTabs(
    this.options, {
    super.key,
    required this.selected,
    required this.onSelected,
  });
  final List<String> options;
  final int selected;
  final ValueChanged<int> onSelected;
  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return SingleChildScrollView(
      scrollDirection: Axis.horizontal,
      child: Row(
        spacing: 4,
        children: List.generate(options.length, (i) {
          final active = i == selected;
          return Semantics(
            selected: active,
            inMutuallyExclusiveGroup: true,
            child: TextButton(
              onPressed: () => onSelected(i),
              style: TextButton.styleFrom(
                backgroundColor: t.color(
                  active ? AetherRole.primary : AetherRole.soft,
                ),
                foregroundColor: t.color(
                  active ? AetherRole.onPrimary : AetherRole.text,
                ),
                shape: RoundedRectangleBorder(
                  borderRadius: BorderRadius.circular(t.controlRadius),
                ),
                minimumSize: const Size(48, 48),
                animationDuration: t.fast,
              ),
              child: Text(options[i]),
            ),
          );
        }),
      ),
    );
  }
}
