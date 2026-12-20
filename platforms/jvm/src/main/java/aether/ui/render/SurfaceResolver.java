/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.render;

import aether.ui.token.AetherTheme;
import aether.ui.token.SurfaceMode;
import aether.ui.token.ThemeMode;
import aether.ui.token.Tokens;
import aether.ui.token.TransparencyLevel;

/**
 * Composes the independent surface-mode and transparency axes with accessibility fallbacks.
 *
 * <p>Rules:
 * <ul>
 *   <li>Translucency requires backdrop capability, no reduced-transparency flag, no high-contrast
 *       preference, a non-reduced transparency level and a surface mode other than solid.</li>
 *   <li>When translucency is unavailable the surface paints opaque (fill 1), blur 0, while
 *       keeping in-surface tint (wash) and state feedback, matching reducedTransparency.
 *       High contrast additionally drops the wash gradient.</li>
 *   <li>Semantic action/status fills keep the palette colour and use at least the surface
 *       mode's controlOpacity for legibility (max of controlOpacity and level state opacity).</li>
 * </ul>
 */
public final class SurfaceResolver {
    private SurfaceResolver() {}

    public static SurfaceStyle resolve(AetherTheme theme, SurfaceMode surfaceOverride,
                                       TransparencyLevel transparencyOverride) {
        SurfaceMode mode = surfaceOverride != null ? surfaceOverride : theme.surfaceMode();
        TransparencyLevel level = transparencyOverride != null ? transparencyOverride : theme.transparencyLevel();
        ThemeMode themeMode = theme.themeMode();

        boolean translucent = theme.backdropBlurAvailable()
                && !theme.reducedTransparency()
                && !theme.highContrast()
                && !level.isReduced()
                && mode != SurfaceMode.SOLID;

        double fill = translucent ? mode.opacity(themeMode) : Tokens.REDUCED_FILL_OPACITY;
        double action = translucent
                ? Math.min(1.0, Math.max(mode.actionControlOpacity(), level.actionOpacity(themeMode)))
                : 1.0;
        double status = translucent
                ? Math.min(1.0, Math.max(mode.statusControlOpacity(), level.statusOpacity(themeMode)))
                : 1.0;
        double soft = translucent ? level.softOpacity(themeMode) : 1.0;
        double track = translucent ? level.trackOpacity(themeMode) : 1.0;
        double tableHead = translucent ? level.tableHeadOpacity(themeMode) : 1.0;
        double tableRow = translucent ? level.tableRowOpacity(themeMode) : 1.0;
        double tableHover = translucent ? level.tableHoverOpacity(themeMode) : 1.0;
        double hover = mode.hoverOverlayOpacity(themeMode);
        int blur = translucent ? mode.blurRadius() : Tokens.REDUCED_BLUR;

        TransparencyLevel washLevel = level.isReduced() ? TransparencyLevel.MICA : level;
        boolean wash = !theme.highContrast();
        return new SurfaceStyle(
                mode,
                level,
                translucent,
                fill,
                action,
                status,
                soft,
                track,
                tableHead,
                tableRow,
                tableHover,
                hover,
                wash ? washLevel.washStartOpacity() : 0.0,
                wash ? washLevel.washMiddleOpacity() : 0.0,
                wash ? washLevel.washEndOpacity() : 0.0,
                blur);
    }
}
