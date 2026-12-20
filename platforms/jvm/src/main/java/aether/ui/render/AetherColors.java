/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.render;

import java.awt.Color;

/** Colour helpers used by the painter and verification code. */
public final class AetherColors {
    private AetherColors() {}

    public static Color withAlpha(Color colour, double alpha) {
        double clamped = Math.max(0.0, Math.min(1.0, alpha));
        int a = (int) Math.round(clamped * colour.getAlpha());
        return new Color(colour.getRed(), colour.getGreen(), colour.getBlue(), a);
    }

    public static Color mix(Color a, Color b, double amount) {
        double t = Math.max(0.0, Math.min(1.0, amount));
        int r = (int) Math.round(a.getRed() + (b.getRed() - a.getRed()) * t);
        int g = (int) Math.round(a.getGreen() + (b.getGreen() - a.getGreen()) * t);
        int bl = (int) Math.round(a.getBlue() + (b.getBlue() - a.getBlue()) * t);
        int al = (int) Math.round(a.getAlpha() + (b.getAlpha() - a.getAlpha()) * t);
        return new Color(r, g, bl, al);
    }

    /** Composites {@code top} over an opaque {@code bottom} using source-over. */
    public static Color compositeOver(Color top, Color bottom) {
        double ta = top.getAlpha() / 255.0;
        double ba = bottom.getAlpha() / 255.0;
        double outA = ta + ba * (1 - ta);
        if (outA <= 0.0) {
            return new Color(0, 0, 0, 0);
        }
        double tr = top.getRed() * ta;
        double tg = top.getGreen() * ta;
        double tb = top.getBlue() * ta;
        double br = bottom.getRed() * ba * (1 - ta);
        double bg = bottom.getGreen() * ba * (1 - ta);
        double bb = bottom.getBlue() * ba * (1 - ta);
        int r = (int) Math.round((tr + br) / outA);
        int g = (int) Math.round((tg + bg) / outA);
        int b = (int) Math.round((tb + bb) / outA);
        int a = (int) Math.round(outA * 255);
        return new Color(Math.min(255, r), Math.min(255, g), Math.min(255, b), a);
    }

    public static double relativeLuminance(Color colour) {
        double r = linear(colour.getRed() / 255.0);
        double g = linear(colour.getGreen() / 255.0);
        double b = linear(colour.getBlue() / 255.0);
        return 0.2126 * r + 0.7152 * g + 0.0722 * b;
    }

    public static double contrastRatio(Color a, Color b) {
        double la = relativeLuminance(a);
        double lb = relativeLuminance(b);
        double lighter = Math.max(la, lb);
        double darker = Math.min(la, lb);
        return (lighter + 0.05) / (darker + 0.05);
    }

    private static double linear(double channel) {
        return channel <= 0.04045 ? channel / 12.92 : Math.pow((channel + 0.055) / 1.055, 2.4);
    }
}
