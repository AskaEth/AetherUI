/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.render;

import aether.ui.token.AetherTheme;
import aether.ui.token.ColorRole;
import aether.ui.token.ShadowSpec;
import aether.ui.token.ThemeMode;
import aether.ui.token.Tokens;

import java.awt.BasicStroke;
import java.awt.Color;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics2D;
import java.awt.LinearGradientPaint;
import java.awt.MultipleGradientPaint;
import java.awt.RadialGradientPaint;
import java.awt.RenderingHints;
import java.awt.Shape;
import java.awt.geom.Point2D;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.util.List;

/**
 * Stateless painting primitives shared by the Aether Swing components.
 * Surfaces use a top-left highlight, ambient mist/peach wash, outward directional soft shadows,
 * and never draw solid borders or inner shadows.
 */
public final class AetherPainter {
    /** Reserved margin around painted controls for shadows and focus outlines. */
    public static final int CONTROL_CHROME = 8;
    /** Reserved margin around painted cards/panels for elevation shadows. */
    public static final int CARD_CHROME = 16;

    private AetherPainter() {}

    public static void enableQuality(Graphics2D g) {
        g.setRenderingHint(RenderingHints.KEY_ANTIALIASING, RenderingHints.VALUE_ANTIALIAS_ON);
        g.setRenderingHint(RenderingHints.KEY_RENDERING, RenderingHints.VALUE_RENDER_QUALITY);
        g.setRenderingHint(RenderingHints.KEY_STROKE_CONTROL, RenderingHints.VALUE_STROKE_PURE);
        g.setRenderingHint(RenderingHints.KEY_TEXT_ANTIALIASING, RenderingHints.VALUE_TEXT_ANTIALIAS_ON);
        g.setRenderingHint(RenderingHints.KEY_FRACTIONALMETRICS, RenderingHints.VALUE_FRACTIONALMETRICS_ON);
        g.setRenderingHint(RenderingHints.KEY_ALPHA_INTERPOLATION, RenderingHints.VALUE_ALPHA_INTERPOLATION_QUALITY);
        g.setRenderingHint(RenderingHints.KEY_COLOR_RENDERING, RenderingHints.VALUE_COLOR_RENDER_QUALITY);
    }

    public static RoundRectangle2D.Double insetRounded(Rectangle2D bounds, double inset, double radius) {
        return new RoundRectangle2D.Double(
                bounds.getX() + inset,
                bounds.getY() + inset,
                Math.max(0, bounds.getWidth() - inset * 2),
                Math.max(0, bounds.getHeight() - inset * 2),
                radius * 2,
                radius * 2);
    }

    public static RoundRectangle2D.Double rounded(double x, double y, double width, double height, double radius) {
        return new RoundRectangle2D.Double(x, y, width, height, radius * 2, radius * 2);
    }

    /** Paints a layered, soft, outward-only shadow approximated from a ShadowSpec. */
    public static void paintSoftShadow(Graphics2D g, RoundRectangle2D.Double shape, double radius, ShadowSpec spec) {
        if (spec.opacity() <= 0) {
            return;
        }
        Graphics2D gg = (Graphics2D) g.create();
        enableQuality(gg);
        int steps = Math.max(2, Math.min(32, (int) Math.ceil(Math.max(1.0, spec.blur()) / 2.0)));
        double perLayer = 1.0 - Math.pow(1.0 - Math.min(0.995, spec.opacity()), 1.0 / steps);
        int rgb = spec.rgb();
        int alpha = (int) Math.round(perLayer * 255);
        gg.setColor(new Color((rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF, alpha));
        for (int i = steps; i >= 0; i--) {
            double expansion = spec.spread() + spec.blur() * (i / (double) steps);
            double x = shape.getX() + spec.x() - expansion;
            double y = shape.getY() + spec.y() - expansion;
            double w = shape.getWidth() + expansion * 2;
            double h = shape.getHeight() + expansion * 2;
            if (w <= 0 || h <= 0) {
                continue;
            }
            double r = Math.max(0, radius + expansion);
            gg.fill(new RoundRectangle2D.Double(x, y, w, h, r * 2, r * 2));
        }
        gg.dispose();
    }

    public static void paintShadows(Graphics2D g, RoundRectangle2D.Double shape, double radius, List<ShadowSpec> specs) {
        for (ShadowSpec spec : specs) {
            paintSoftShadow(g, shape, radius, spec);
        }
    }

    /** Theme-aware shadow painter: high-contrast fallback disables soft shadows. */
    public static void paintSoftShadow(Graphics2D g, RoundRectangle2D.Double shape, double radius,
                                       ShadowSpec spec, AetherTheme theme) {
        if (theme != null && theme.highContrast()) {
            return;
        }
        paintSoftShadow(g, shape, radius, spec);
    }

    /** Theme-aware layered shadow painter: high-contrast fallback disables soft shadows. */
    public static void paintShadows(Graphics2D g, RoundRectangle2D.Double shape, double radius,
                                    List<ShadowSpec> specs, AetherTheme theme) {
        if (theme != null && theme.highContrast()) {
            return;
        }
        paintShadows(g, shape, radius, specs);
    }

    /**
     * Paints a glass surface: base fill, 115deg mist/peach wash, optional top-left highlight.
     * No border and no inner shadow are drawn.
     */
    public static void paintGlassSurface(Graphics2D g, RoundRectangle2D.Double shape,
                                         AetherTheme theme, SurfaceStyle style,
                                         Color baseColor, Color tintColor, Color pairColor,
                                         double fillOpacity, boolean highlight) {
        if (shape.getWidth() <= 0 || shape.getHeight() <= 0) {
            return;
        }
        Graphics2D gg = (Graphics2D) g.create();
        enableQuality(gg);
        gg.clip(shape);

        gg.setColor(AetherColors.withAlpha(baseColor, fillOpacity));
        gg.fill(shape);

        if (theme.highContrast()) {
            gg.dispose();
            return;
        }

        Color stop0 = AetherColors.withAlpha(pairColor, style.washStartOpacity());
        Color stop1 = AetherColors.withAlpha(tintColor, style.washMiddleOpacity());
        Color stop2 = AetherColors.withAlpha(tintColor, style.washEndOpacity());
        if (stop0.getAlpha() > 0 || stop1.getAlpha() > 0 || stop2.getAlpha() > 0) {
            double angle = Math.toRadians(115);
            double dx = Math.sin(angle);
            double dy = -Math.cos(angle);
            double halfLen = (Math.abs(shape.getWidth() * dx) + Math.abs(shape.getHeight() * dy)) / 2.0;
            double cx = shape.getCenterX();
            double cy = shape.getCenterY();
            Point2D.Float start = new Point2D.Float((float) (cx - dx * halfLen), (float) (cy - dy * halfLen));
            Point2D.Float end = new Point2D.Float((float) (cx + dx * halfLen), (float) (cy + dy * halfLen));
            if (start.distance(end) > 0.01) {
                gg.setPaint(new LinearGradientPaint(start, end, new float[] {0f, 0.5f, 1f},
                        new Color[] {stop0, stop1, stop2}));
                gg.fill(shape);
            }
        }

        if (highlight) {
            gg.dispose();
            paintHighlight(g, shape, theme);
        } else {
            gg.dispose();
        }
    }

    /** Paints the top-left light highlight clipped to {@code shape} (lighting.source = topLeft). */
    public static void paintHighlight(Graphics2D g, Shape shape, AetherTheme theme) {
        if (theme.highContrast()) {
            return;
        }
        Rectangle2D b = shape.getBounds2D();
        if (b.getWidth() <= 0 || b.getHeight() <= 0) {
            return;
        }
        Graphics2D gg = (Graphics2D) g.create();
        enableQuality(gg);
        gg.clip(shape);
        ThemeMode mode = theme.themeMode();
        Color hl = AetherColors.withAlpha(Tokens.highlightColor(mode), Tokens.highlightOpacity(mode));
        Point2D.Float start = new Point2D.Float((float) b.getX(), (float) b.getY());
        Point2D.Float end = new Point2D.Float(
                (float) (b.getX() + b.getWidth() * Tokens.HIGHLIGHT_END),
                (float) (b.getY() + b.getHeight() * Tokens.HIGHLIGHT_END));
        gg.setPaint(new LinearGradientPaint(start, end, new float[] {0f, 1f},
                new Color[] {hl, AetherColors.withAlpha(hl, 0.0)}));
        gg.fill(b);
        gg.dispose();
    }

    /** Dashed accent focus outline with a short directional offset (no blur halo). */
    public static void paintFocusRing(Graphics2D g, RoundRectangle2D.Double shape, double radius, Color accent) {
        Graphics2D gg = (Graphics2D) g.create();
        enableQuality(gg);
        double offset = 3.0;
        RoundRectangle2D.Double ring = new RoundRectangle2D.Double(
                shape.getX() - offset, shape.getY() - offset,
                shape.getWidth() + offset * 2, shape.getHeight() + offset * 2,
                (radius + offset) * 2, (radius + offset) * 2);
        gg.setColor(accent);
        gg.setStroke(new BasicStroke(2f, BasicStroke.CAP_ROUND, BasicStroke.JOIN_ROUND,
                10f, new float[] {4f, 4f}, 0f));
        gg.draw(ring);
        gg.dispose();
    }

    /** Short directional accent underlay used together with the focus ring. */
    public static void paintFocusShadow(Graphics2D g, RoundRectangle2D.Double shape, double radius, Color accent) {
        Graphics2D gg = (Graphics2D) g.create();
        enableQuality(gg);
        RoundRectangle2D.Double under = new RoundRectangle2D.Double(
                shape.getX() + 2, shape.getY() + 3, shape.getWidth(), shape.getHeight(),
                radius * 2, radius * 2);
        gg.setColor(AetherColors.withAlpha(accent, 0.55));
        gg.fill(under);
        gg.dispose();
    }

    public static void drawCenteredText(Graphics2D g, String text, Font font, Color color, Shape shape) {
        if (text == null || text.isEmpty()) {
            return;
        }
        Rectangle2D area = shape.getBounds2D();
        Graphics2D gg = (Graphics2D) g.create();
        enableQuality(gg);
        gg.setFont(font);
        gg.setColor(color);
        FontMetrics fm = gg.getFontMetrics();
        int textWidth = fm.stringWidth(text);
        float x = (float) (area.getX() + (area.getWidth() - textWidth) / 2.0);
        float y = (float) (area.getY() + (area.getHeight() - fm.getHeight()) / 2.0 + fm.getAscent());
        gg.drawString(text, x, y);
        gg.dispose();
    }

    public static void drawTextLeft(Graphics2D g, String text, Font font, Color color,
                                    double x, Rectangle2D area, boolean centerVertically) {
        if (text == null || text.isEmpty()) {
            return;
        }
        Graphics2D gg = (Graphics2D) g.create();
        enableQuality(gg);
        gg.setFont(font);
        gg.setColor(color);
        FontMetrics fm = gg.getFontMetrics();
        float baseline = centerVertically
                ? (float) (area.getY() + (area.getHeight() - fm.getHeight()) / 2.0 + fm.getAscent())
                : (float) (area.getY() + fm.getAscent());
        gg.drawString(text, (float) x, baseline);
        gg.dispose();
    }

    /**
     * Paints the ambient canvas: theme background plus soft mist top-left and peach bottom-right glows.
     * Used by the demo and preview rendering.
     */
    public static void paintAmbientBackground(Graphics2D g, int width, int height, AetherTheme theme) {
        Graphics2D gg = (Graphics2D) g.create();
        enableQuality(gg);
        gg.setColor(theme.color(ColorRole.BG));
        gg.fillRect(0, 0, width, height);

        double alpha = theme.themeMode() == ThemeMode.DARK ? 0.16 : 0.20;
        Color mist = theme.color(ColorRole.MIST);
        Color peach = theme.color(ColorRole.PEACH);
        double max = Math.max(width, height);

        paintGlow(gg, width * 0.16, height * 0.12, max * 0.58, AetherColors.withAlpha(mist, alpha));
        paintGlow(gg, width * 0.86, height * 0.84, max * 0.52, AetherColors.withAlpha(peach, alpha));
        paintGlow(gg, width * 0.72, height * 0.18, max * 0.34, AetherColors.withAlpha(mist, alpha * 0.35));
        gg.dispose();
    }

    private static void paintGlow(Graphics2D g, double cx, double cy, double radius, Color peak) {
        if (radius <= 0) {
            return;
        }
        Point2D center = new Point2D.Double(cx, cy);
        Color edge = AetherColors.withAlpha(peak, 0.0);
        RadialGradientPaint paint = new RadialGradientPaint(center, (float) radius,
                new float[] {0f, 0.55f, 1f},
                new Color[] {peak, AetherColors.withAlpha(peak, peak.getAlpha() / 255.0 * 0.35), edge},
                MultipleGradientPaint.CycleMethod.NO_CYCLE);
        g.setPaint(paint);
        g.fill(new java.awt.geom.Ellipse2D.Double(cx - radius, cy - radius, radius * 2, radius * 2));
    }
}
