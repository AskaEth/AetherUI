/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

/**
 * Surface material axis: solid / mica / frosted / ultra (surfaceModes in tokens.json).
 * Default is frosted. Surface mode never changes semantic business colours.
 */
public enum SurfaceMode {
    SOLID("solid", "纯色", "Solid", 0, 1.0, 1.0, 1.0, 1.0, 0.0),
    MICA("mica", "云母", "Mica", 10, 0.84, 0.88, 0.92, 0.92, 0.06),
    FROSTED("frosted", "磨砂玻璃", "Frosted glass", 20, 0.40, 0.52, 0.86, 0.86, 0.08),
    ULTRA("ultra", "高透玻璃", "Ultra-clear glass", 28, 0.18, 0.30, 0.82, 0.82, 0.06);

    private final String key;
    private final String labelZh;
    private final String labelEn;
    private final int blur;
    private final double lightOpacity;
    private final double darkOpacity;
    private final double actionControlOpacity;
    private final double statusControlOpacity;
    private final double layerOpacityStep;

    SurfaceMode(String key, String labelZh, String labelEn, int blur,
                double lightOpacity, double darkOpacity,
                double actionControlOpacity, double statusControlOpacity,
                double layerOpacityStep) {
        this.key = key;
        this.labelZh = labelZh;
        this.labelEn = labelEn;
        this.blur = blur;
        this.lightOpacity = lightOpacity;
        this.darkOpacity = darkOpacity;
        this.actionControlOpacity = actionControlOpacity;
        this.statusControlOpacity = statusControlOpacity;
        this.layerOpacityStep = layerOpacityStep;
    }

    public String key() {
        return key;
    }

    public String labelZh() {
        return labelZh;
    }

    public String labelEn() {
        return labelEn;
    }

    /** Background blur reference in logical units (not actual Swing blur). */
    public int blurRadius() {
        return blur;
    }

    public double opacity(ThemeMode mode) {
        return mode == ThemeMode.DARK ? darkOpacity : lightOpacity;
    }

    public double controlOpacity() {
        return actionControlOpacity;
    }

    public double actionControlOpacity() {
        return actionControlOpacity;
    }

    public double statusControlOpacity() {
        return statusControlOpacity;
    }

    /** Nested layer opacity lift per depth (surfaceModes.nestedLayers.opacityStep). */
    public double layerOpacityStep() {
        return layerOpacityStep;
    }

    /**
     * Hover overlay alpha companion values from the Web reference CSS
     * (not present in tokens.json; kept here for behavioural parity).
     */
    public double hoverOverlayOpacity(ThemeMode mode) {
        if (mode == ThemeMode.DARK) {
            return switch (this) {
                case SOLID, MICA -> 0.14;
                case FROSTED -> 0.10;
                case ULTRA -> 0.07;
            };
        }
        return switch (this) {
            case SOLID, MICA -> 0.12;
            case FROSTED -> 0.08;
            case ULTRA -> 0.06;
        };
    }

    public static SurfaceMode fromKey(String key) {
        if (key != null) {
            for (SurfaceMode mode : values()) {
                if (mode.key.equalsIgnoreCase(key)) {
                    return mode;
                }
            }
        }
        return FROSTED;
    }
}
