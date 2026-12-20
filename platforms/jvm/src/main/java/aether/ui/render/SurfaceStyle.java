/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.render;

import aether.ui.token.SurfaceMode;
import aether.ui.token.TransparencyLevel;

/**
 * Resolved surface values after composing surface mode, transparency level and accessibility fallbacks.
 * Opacities are in 0..1; blurRadius is a logical reference (Swing does not blur the backdrop).
 */
public record SurfaceStyle(
        SurfaceMode surfaceMode,
        TransparencyLevel transparencyLevel,
        boolean translucent,
        double fillOpacity,
        double actionOpacity,
        double statusOpacity,
        double softOpacity,
        double trackOpacity,
        double tableHeadOpacity,
        double tableRowOpacity,
        double tableHoverOpacity,
        double hoverOpacity,
        double washStartOpacity,
        double washMiddleOpacity,
        double washEndOpacity,
        int blurRadius) {

    /** Overlay strength used when a secondary control is pressed. */
    public double pressedOverlayOpacity() {
        return Math.min(0.2, hoverOpacity * 2.0);
    }
}
