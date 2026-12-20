/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

import java.awt.Color;
import java.util.List;

/**
 * Platform-neutral Aether Mist design values mirrored from foundations/tokens.json.
 * Every constant cites its source section so the mapping stays auditable.
 */
public final class Tokens {
    /** tokens.name */
    public static final String NAME = "Aether Mist";
    /** tokens.version */
    public static final String VERSION = "0.1.0";
    /** Shared source of truth for this mapping. */
    public static final String SOURCE = "foundations/tokens.json";

    /** tokens.defaults */
    public static final ThemeMode DEFAULT_THEME = ThemeMode.LIGHT;
    public static final PaletteName DEFAULT_PALETTE = PaletteName.DEFAULT;
    public static final Density DEFAULT_DENSITY = Density.COMFORTABLE;
    public static final SurfaceMode DEFAULT_SURFACE = SurfaceMode.FROSTED;
    public static final TransparencyLevel DEFAULT_TRANSPARENCY = TransparencyLevel.MICA;
    public static final RadiusMode DEFAULT_RADIUS = RadiusMode.DEFAULT;
    /** Shared Web data-ae-container default (docs/design-language.md: container surfaces default off). */
    public static final ContainerMode DEFAULT_CONTAINER = ContainerMode.OFF;

    /** tokens.radius */
    public static final int RADIUS_SM = 8;
    public static final int RADIUS_MD = 12;
    public static final int RADIUS_LG = 16;
    public static final int RADIUS_XL = 24;

    /** tokens.radiusModes.subtle / none */
    public static final int RADIUS_SUBTLE_PANEL = 10;
    public static final int RADIUS_SUBTLE_CONTROL = 6;
    public static final int RADIUS_SUBTLE_MICRO = 3;
    public static final int RADIUS_NONE = 0;

    /** tokens.spacing */
    public static final int[] SPACING = {4, 8, 12, 16, 24, 32, 48};

    /** tokens.themes.light.highlight / dark.highlight */
    public static final int HIGHLIGHT_RGB_LIGHT = 0xFFFFFF;
    public static final double HIGHLIGHT_OPACITY_LIGHT = 0.18;
    public static final int HIGHLIGHT_RGB_DARK = 0xE6EAFF;
    public static final double HIGHLIGHT_OPACITY_DARK = 0.04;
    /** tokens.lighting.highlightEnd */
    public static final double HIGHLIGHT_END = 0.56;
    /** tokens.lighting.source = topLeft */
    public static final String LIGHTING_SOURCE = "topLeft";

    /** tokens.ambient */
    public static final ColorRole AMBIENT_TINT = ColorRole.MIST;
    public static final ColorRole AMBIENT_PAIR = ColorRole.PEACH;
    public static final int AMBIENT_BLUR_REFERENCE = 48;
    public static final double AMBIENT_WASH_START = 0.12;
    public static final double AMBIENT_WASH_MIDDLE = 0.05;
    public static final double AMBIENT_WASH_END = 0.14;

    /** tokens.controlGlass */
    public static final double CONTROL_GLASS_ACTION_OPACITY = 0.84;
    public static final double CONTROL_GLASS_STATUS_OPACITY = 0.86;
    public static final double CONTROL_GLASS_TRACK_OPACITY = 0.84;
    public static final int CONTROL_GLASS_LIGHT_ACTION_INK = 0x042A53;
    public static final int CONTROL_GLASS_LIGHT_DANGER_INK = 0x891939;
    public static final int CONTROL_GLASS_LIGHT_TRACK_INK = 0x111B33;
    public static final int CONTROL_GLASS_DARK_ACTION_INK = 0xD3EDFF;
    public static final int CONTROL_GLASS_DARK_DANGER_INK = 0xFFA9B7;
    public static final int CONTROL_GLASS_DARK_TRACK_INK = 0xF2F5FF;

    /** tokens.reducedTransparency */
    public static final int REDUCED_BLUR = 0;
    public static final double REDUCED_FILL_OPACITY = 1.0;

    /** tokens.surfaceModes.nestedLayers */
    public static final int NESTED_MAX_DEPTH = 3;
    public static final ColorRole[] NESTED_TINTS = {ColorRole.MIST, ColorRole.IRIS, ColorRole.PEACH};
    public static final double[] NESTED_MIXES = {0.12, 0.18, 0.22};

    /** tokens.themes.*.shadow arrays (near to far). */
    private static final List<ShadowSpec> SHADOW_LIGHT = List.of(
            new ShadowSpec(1, 3, 8, 0, 0x272C5F, 0.04),
            new ShadowSpec(4, 12, 32, -8, 0x272C5F, 0.09));
    private static final List<ShadowSpec> SHADOW_DARK = List.of(
            new ShadowSpec(1, 3, 8, 0, 0x040618, 0.12),
            new ShadowSpec(4, 12, 32, -8, 0x040618, 0.22));

    /** tokens.themes.*.shadowFloat arrays. */
    private static final List<ShadowSpec> SHADOW_FLOAT_LIGHT = List.of(
            new ShadowSpec(2, 5, 14, 0, 0x272C5F, 0.06),
            new ShadowSpec(6, 20, 56, -10, 0x272C5F, 0.15));
    private static final List<ShadowSpec> SHADOW_FLOAT_DARK = List.of(
            new ShadowSpec(2, 5, 14, 0, 0x040618, 0.18),
            new ShadowSpec(6, 20, 56, -10, 0x040618, 0.38));

    /** tokens.shadowDirectional */
    private static final ShadowSpec SHADOW_DIRECTIONAL_LIGHT =
            new ShadowSpec(2, 6, 16, -8, 0x2A4870, 0.22);
    private static final ShadowSpec SHADOW_DIRECTIONAL_DARK =
            new ShadowSpec(2, 6, 16, -8, 0x030C19, 0.42);

    private Tokens() {}

    public static List<ShadowSpec> shadows(ThemeMode mode) {
        return mode == ThemeMode.DARK ? SHADOW_DARK : SHADOW_LIGHT;
    }

    public static List<ShadowSpec> shadowsFloat(ThemeMode mode) {
        return mode == ThemeMode.DARK ? SHADOW_FLOAT_DARK : SHADOW_FLOAT_LIGHT;
    }

    public static ShadowSpec shadowDirectional(ThemeMode mode) {
        return mode == ThemeMode.DARK ? SHADOW_DIRECTIONAL_DARK : SHADOW_DIRECTIONAL_LIGHT;
    }

    public static Color highlightColor(ThemeMode mode) {
        return new Color(mode == ThemeMode.DARK ? HIGHLIGHT_RGB_DARK : HIGHLIGHT_RGB_LIGHT);
    }

    public static double highlightOpacity(ThemeMode mode) {
        return mode == ThemeMode.DARK ? HIGHLIGHT_OPACITY_DARK : HIGHLIGHT_OPACITY_LIGHT;
    }

    public static Color actionInk(ThemeMode mode) {
        return new Color(mode == ThemeMode.DARK ? CONTROL_GLASS_DARK_ACTION_INK : CONTROL_GLASS_LIGHT_ACTION_INK);
    }

    public static Color dangerInk(ThemeMode mode) {
        return new Color(mode == ThemeMode.DARK ? CONTROL_GLASS_DARK_DANGER_INK : CONTROL_GLASS_LIGHT_DANGER_INK);
    }

    public static Color trackInk(ThemeMode mode) {
        return new Color(mode == ThemeMode.DARK ? CONTROL_GLASS_DARK_TRACK_INK : CONTROL_GLASS_LIGHT_TRACK_INK);
    }

    /** tokens.ambient.tintPairs: mist->peach, iris->iris, peach->peach, mint->mint. */
    public static ColorRole tintPair(ColorRole tint) {
        return switch (tint) {
            case MIST -> ColorRole.PEACH;
            case IRIS -> ColorRole.IRIS;
            case PEACH -> ColorRole.PEACH;
            case MINT -> ColorRole.MINT;
            default -> ColorRole.PEACH;
        };
    }

    public static ColorRole nestedTint(int depth) {
        if (depth < 1 || depth > NESTED_MAX_DEPTH) {
            throw new IllegalArgumentException("Nested depth must be 1.." + NESTED_MAX_DEPTH + ", got " + depth);
        }
        return NESTED_TINTS[depth - 1];
    }

    public static double nestedMix(int depth) {
        if (depth < 1 || depth > NESTED_MAX_DEPTH) {
            throw new IllegalArgumentException("Nested depth must be 1.." + NESTED_MAX_DEPTH + ", got " + depth);
        }
        return NESTED_MIXES[depth - 1];
    }

    public static Palette palette(PaletteName name, ThemeMode mode) {
        return Palette.of(name, mode);
    }
}
