// SPDX-License-Identifier: Apache-2.0
import 'package:material_ui/material_ui.dart';

import 'tokens.dart';

enum AetherTone {
  primary(AetherRole.primary, AetherRole.soft),
  success(AetherRole.success, AetherRole.successSoft),
  warning(AetherRole.warning, AetherRole.warningSoft),
  danger(AetherRole.danger, AetherRole.dangerSoft);

  const AetherTone(this.ink, this.fill);
  final AetherRole ink, fill;
}

@immutable
class AetherTheme extends ThemeExtension<AetherTheme> {
  const AetherTheme({
    this.palette = AetherPalette.standard,
    this.dark,
    this.radius = AetherRadius.standard,
    this.density = AetherDensity.comfortable,
    this.surface = AetherSurface.frosted,
    this.containers = false,
    this.reducedMotion = false,
    this.reducedTransparency = false,
  });

  final AetherPalette palette;
  final bool? dark;
  final AetherRadius radius;
  final AetherDensity density;
  final AetherSurface surface;
  final bool containers, reducedMotion, reducedTransparency;

  static AetherTheme of(BuildContext context) {
    final host = Theme.of(context);
    final theme = host.extension<AetherTheme>() ?? const AetherTheme();
    return theme.copyWith(
      dark: theme.dark ?? host.brightness == Brightness.dark,
      reducedMotion:
          theme.reducedMotion || MediaQuery.disableAnimationsOf(context),
      reducedTransparency:
          theme.reducedTransparency || MediaQuery.highContrastOf(context),
    );
  }

  Color color(AetherRole role) => Color(
    0xff000000 |
        AetherTokens.colors[palette.index * 2 +
            (dark == true ? 1 : 0)][role.index],
  );
  double get panelRadius => AetherTokens.radii[radius.index][0].toDouble();
  double get controlRadius => AetherTokens.radii[radius.index][1].toDouble();
  double get microRadius => AetherTokens.radii[radius.index][2].toDouble();
  double get controlHeight => AetherTokens.sizes[density.index][0].toDouble();
  double get padding => AetherTokens.sizes[density.index][1].toDouble();
  double get opacity => reducedTransparency
      ? 1
      : AetherTokens.opacity[surface.index][dark == true ? 1 : 0] / 100;
  double get blur =>
      reducedTransparency ? 0 : AetherTokens.blur[surface.index].toDouble();
  Duration get fast =>
      Duration(milliseconds: reducedMotion ? 0 : AetherTokens.fast);
  Duration get slow =>
      Duration(milliseconds: reducedMotion ? 0 : AetherTokens.slow);
  bool showsContainer([bool? local]) => local ?? containers;

  @override
  AetherTheme copyWith({
    AetherPalette? palette,
    bool? dark,
    bool followSystem = false,
    AetherRadius? radius,
    AetherDensity? density,
    AetherSurface? surface,
    bool? containers,
    bool? reducedMotion,
    bool? reducedTransparency,
  }) => AetherTheme(
    palette: palette ?? this.palette,
    dark: followSystem ? null : dark ?? this.dark,
    radius: radius ?? this.radius,
    density: density ?? this.density,
    surface: surface ?? this.surface,
    containers: containers ?? this.containers,
    reducedMotion: reducedMotion ?? this.reducedMotion,
    reducedTransparency: reducedTransparency ?? this.reducedTransparency,
  );

  @override
  AetherTheme lerp(covariant AetherTheme? other, double t) =>
      other == null || t < .5 ? this : other;
}

class AetherProvider extends StatelessWidget {
  const AetherProvider({
    super.key,
    this.theme = const AetherTheme(),
    required this.child,
  });
  final AetherTheme theme;
  final Widget child;

  @override
  Widget build(BuildContext context) {
    final host = Theme.of(context);
    final t = theme.copyWith(
      dark: theme.dark ?? host.brightness == Brightness.dark,
    );
    final brightness = t.dark! ? Brightness.dark : Brightness.light;
    final base = host.brightness == brightness
        ? host.colorScheme
        : ColorScheme.fromSeed(
            seedColor: t.color(AetherRole.primary),
            brightness: brightness,
          );
    final scheme = base.copyWith(
      brightness: brightness,
      primary: t.color(AetherRole.primary),
      onPrimary: t.color(AetherRole.onPrimary),
      error: t.color(AetherRole.danger),
      onError: t.color(AetherRole.onDanger),
      surface: t.color(AetherRole.surface),
      onSurface: t.color(AetherRole.text),
      onSurfaceVariant: t.color(AetherRole.muted),
    );
    return Theme(
      data: host.copyWith(
        colorScheme: scheme,
        textTheme: host.textTheme.apply(
          bodyColor: t.color(AetherRole.text),
          displayColor: t.color(AetherRole.text),
        ),
        scaffoldBackgroundColor: t.color(AetherRole.bg),
        extensions: [
          ...host.extensions.values.where((e) => e is! AetherTheme),
          t,
        ],
      ),
      child: DefaultTextStyle.merge(
        style: TextStyle(color: t.color(AetherRole.text)),
        child: child,
      ),
    );
  }
}
