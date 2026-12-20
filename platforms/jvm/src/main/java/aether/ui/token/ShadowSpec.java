/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

import java.awt.Color;

/** One shadow layer from themes.*.shadow, shadowFloat or shadowDirectional. */
public record ShadowSpec(double x, double y, double blur, double spread, int rgb, double opacity) {
    public ShadowSpec {
        if (opacity < 0 || opacity > 1) {
            throw new IllegalArgumentException("Shadow opacity must be within 0..1");
        }
    }

    public Color color() {
        return new Color((rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF, (int) Math.round(opacity * 255));
    }

    public Color colorWithOpacity(double alpha) {
        return new Color((rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF,
                (int) Math.round(Math.max(0, Math.min(1, alpha)) * 255));
    }
}
