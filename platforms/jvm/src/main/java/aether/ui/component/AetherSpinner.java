/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.render.AetherColors;
import aether.ui.render.AetherPainter;
import aether.ui.render.SurfaceStyle;
import aether.ui.token.AetherTheme;
import aether.ui.token.ColorRole;
import aether.ui.token.Palette;
import aether.ui.token.Tokens;

import javax.swing.Timer;
import java.awt.BasicStroke;
import java.awt.Color;
import java.awt.Dimension;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.LinearGradientPaint;
import java.awt.geom.Ellipse2D;
import java.awt.geom.Path2D;
import java.awt.geom.Point2D;
import java.awt.geom.RoundRectangle2D;
import java.util.Locale;
import java.util.Objects;

/**
 * Geometric loading spinner with four variants: ORBIT (track, center dot and orbiting
 * satellite), PRISM (faceted hexagon), FOLD (two folding glass panels) and ECHO
 * (concentric expanding rings). Angle/progress can be set directly for deterministic
 * rendering; the spin timer rotates the current variant with its shared motion period.
 * Reduced motion stops rotation and keeps the static geometric graphic. Ink follows the
 * primary role and the transparency profile / local surface overrides. No border and no
 * inner shadow.
 */
public class AetherSpinner extends AetherComponent {
    private static final long serialVersionUID = 1L;

    public enum Variant {
        ORBIT(1300),
        PRISM(1700),
        FOLD(1250),
        ECHO(1600);

        private final int periodMs;

        Variant(int periodMs) {
            this.periodMs = periodMs;
        }

        public int periodMs() {
            return periodMs;
        }
    }

    public enum Size {
        SMALL(16, 2),
        MEDIUM(24, 3),
        LARGE(32, 4);

        private final int size;
        private final int strokeWidth;

        Size(int size, int strokeWidth) {
            this.size = size;
            this.strokeWidth = strokeWidth;
        }

        public int size() {
            return size;
        }

        public int strokeWidth() {
            return strokeWidth;
        }
    }

    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;
    /** Web orbit track uses spinner ink at 24%. */
    private static final double ORBIT_TRACK_ALPHA = 0.24;
    /** Web orbit center dot uses spinner ink at 55%. */
    private static final double ORBIT_DOT_ALPHA = 0.55;
    /** Web prism/fold gradient secondary alpha. */
    private static final double PRISM_LIGHT_ALPHA = 0.55;
    private static final double PRISM_DARK_ALPHA = 0.28;
    private static final double FOLD_LIGHT_ALPHA = 0.32;

    private Variant variant = Variant.ORBIT;
    private Size size = Size.MEDIUM;
    private boolean spinning = true;
    private double angle;
    private double progress;

    private long spinStartNanos;
    private double spinStartAngle;
    private Timer spinTimer;

    public AetherSpinner(AetherTheme theme) {
        this(theme, Variant.ORBIT);
    }

    public AetherSpinner(AetherTheme theme, Variant variant) {
        super(theme);
        this.variant = Objects.requireNonNull(variant, "variant");
        updateAccessible();
        startSpinTimer();
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleName("加载中");
        getAccessibleContext().setAccessibleDescription("Aether spinner · "
                + variant.name().toLowerCase(Locale.ROOT));
    }

    // ------------------------------------------------------------------ state API

    public Variant variant() {
        return variant;
    }

    public void setVariant(Variant variant) {
        this.variant = Objects.requireNonNull(variant, "variant");
        updateAccessible();
        if (spinning && !theme().reducedMotion()) {
            startSpinTimer();
        }
        revalidate();
        repaint();
    }

    public Size sizePreset() {
        return size;
    }

    public void setSizePreset(Size size) {
        this.size = Objects.requireNonNull(size, "size");
        revalidate();
        repaint();
    }

    public boolean isSpinning() {
        return spinning;
    }

    /** Starts or stops the spin animation; reduced motion keeps the static graphic. */
    public void setSpinning(boolean spinning) {
        this.spinning = spinning;
        if (!spinning) {
            cancelSpinTimer();
        } else if (!theme().reducedMotion()) {
            startSpinTimer();
        } else {
            cancelSpinTimer();
        }
        repaint();
    }

    public double angle() {
        return angle;
    }

    /** Sets the rotation angle in degrees, normalized to [0, 360). */
    public void setAngle(double degrees) {
        cancelSpinTimer();
        angle = normalize(degrees);
        progress = angle / 360.0;
        repaint();
    }

    public double progress() {
        return progress;
    }

    /** Sets progress 0..1, mapping to the matching rotation angle. */
    public void setProgress(double progress) {
        cancelSpinTimer();
        this.progress = clamp01(progress);
        angle = normalize(this.progress * 360.0);
        repaint();
    }

    public boolean isAnimating() {
        return spinTimer != null && spinTimer.isRunning();
    }

    private void startSpinTimer() {
        cancelSpinTimer();
        if (!spinning || theme().reducedMotion()) {
            return;
        }
        spinStartNanos = System.nanoTime();
        spinStartAngle = angle;
        spinTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - spinStartNanos) / 1_000_000.0;
            double fraction = (elapsed % variant.periodMs()) / variant.periodMs();
            angle = normalize(spinStartAngle + fraction * 360.0);
            progress = angle / 360.0;
            repaint();
        });
        spinTimer.setCoalesce(true);
        spinTimer.start();
    }

    private void cancelSpinTimer() {
        if (spinTimer != null) {
            spinTimer.stop();
            spinTimer = null;
        }
    }

    private static double normalize(double degrees) {
        double value = degrees % 360.0;
        if (value < 0.0) {
            value += 360.0;
        }
        return value >= 360.0 ? 0.0 : value;
    }

    private static double clamp01(double value) {
        return Math.max(0.0, Math.min(1.0, value));
    }

    // ------------------------------------------------------------------ sizing & lifecycle

    @Override
    public Dimension getPreferredSize() {
        int side = size.size() + AetherPainter.CONTROL_CHROME * 2;
        return new Dimension(side, side);
    }

    @Override
    public void addNotify() {
        super.addNotify();
        if (spinning && !theme().reducedMotion() && spinTimer == null) {
            startSpinTimer();
        }
    }

    @Override
    public void removeNotify() {
        cancelSpinTimer();
        super.removeNotify();
    }

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        if (theme.reducedMotion()) {
            cancelSpinTimer();
            angle = 0.0;
            progress = 0.0;
        } else if (spinning) {
            startSpinTimer();
        }
        repaint();
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        if (!enabled) {
            cancelSpinTimer();
        } else if (spinning && !theme().reducedMotion() && spinTimer == null) {
            startSpinTimer();
        }
        repaint();
    }

    // ------------------------------------------------------------------ painting

    @Override
    protected void paintComponent(Graphics g) {
        super.paintComponent(g);
        int width = getWidth();
        int height = getHeight();
        if (width <= 0 || height <= 0) {
            return;
        }
        int chrome = AetherPainter.CONTROL_CHROME;
        double side = Math.min(size.size(),
                Math.min(width - chrome * 2, height - chrome * 2));
        if (side <= 1.0) {
            return;
        }
        Graphics2D g2 = (Graphics2D) g.create();
        AetherPainter.enableQuality(g2);
        SurfaceStyle style = resolveSurfaceStyle();
        Palette palette = palette();
        double inkOpacity = (style.translucent() ? style.actionOpacity() : 1.0)
                * (isEnabled() ? 1.0 : DISABLED_ALPHA);
        double cx = width / 2.0;
        double cy = height / 2.0;
        switch (variant) {
            case PRISM -> paintPrism(g2, palette, cx, cy, side, inkOpacity);
            case FOLD -> paintFold(g2, palette, cx, cy, side, inkOpacity);
            case ECHO -> paintEcho(g2, palette, cx, cy, side, inkOpacity);
            default -> paintOrbit(g2, palette, cx, cy, side, inkOpacity);
        }
        g2.dispose();
    }

    private Color ink(Palette palette, double opacity) {
        return AetherColors.withAlpha(palette.color(ColorRole.PRIMARY), clamp01(opacity));
    }

    private void paintOrbit(Graphics2D g2, Palette palette, double cx, double cy,
                            double side, double opacity) {
        double stroke = Math.max(1.5, size.strokeWidth());
        Color ink = ink(palette, opacity);
        Color track = AetherColors.withAlpha(ink, ORBIT_TRACK_ALPHA);
        double ringDiameter = side - stroke;
        Ellipse2D.Double ring = new Ellipse2D.Double(cx - ringDiameter / 2.0,
                cy - ringDiameter / 2.0, ringDiameter, ringDiameter);
        g2.setColor(track);
        g2.setStroke(new BasicStroke((float) stroke, BasicStroke.CAP_ROUND, BasicStroke.JOIN_ROUND));
        g2.draw(ring);

        double dotRadius = side * 0.14;
        g2.setColor(AetherColors.withAlpha(ink, ORBIT_DOT_ALPHA));
        g2.fill(new Ellipse2D.Double(cx - dotRadius, cy - dotRadius, dotRadius * 2, dotRadius * 2));

        double orbitRadius = ringDiameter / 2.0;
        double theta = Math.toRadians(angle - 90.0);
        double sx = cx + Math.cos(theta) * orbitRadius;
        double sy = cy + Math.sin(theta) * orbitRadius;
        double satellite = Math.max(1.5, stroke * 0.7);
        g2.setColor(ink);
        g2.fill(new Ellipse2D.Double(sx - satellite, sy - satellite,
                satellite * 2, satellite * 2));
    }

    private void paintPrism(Graphics2D g2, Palette palette, double cx, double cy,
                            double side, double opacity) {
        double rx = side * 0.43;
        double ry = side * 0.5;
        double[] xs = {cx, cx + rx, cx + rx, cx, cx - rx, cx - rx};
        double[] ys = {cy - ry, cy - ry / 2.0, cy + ry / 2.0, cy + ry, cy + ry / 2.0, cy - ry / 2.0};
        double t = clamp01(progress);
        double scale = 1.0 - 0.16 * (1.0 - Math.abs(2.0 * t - 1.0));
        double[] factors = {1.0, PRISM_LIGHT_ALPHA, PRISM_DARK_ALPHA,
                1.0, PRISM_LIGHT_ALPHA, PRISM_DARK_ALPHA};
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        gg.translate(cx, cy);
        gg.rotate(Math.toRadians(angle + 30.0));
        gg.scale(scale, scale);
        gg.translate(-cx, -cy);
        Color baseInk = ink(palette, opacity);
        for (int i = 0; i < 6; i++) {
            int next = (i + 1) % 6;
            Path2D.Double wedge = new Path2D.Double();
            wedge.moveTo(cx, cy);
            wedge.lineTo(xs[i], ys[i]);
            wedge.lineTo(xs[next], ys[next]);
            wedge.closePath();
            gg.setColor(AetherColors.withAlpha(baseInk, factors[i]));
            gg.fill(wedge);
        }
        gg.dispose();
    }

    private void paintFold(Graphics2D g2, Palette palette, double cx, double cy,
                           double side, double opacity) {
        double t = clamp01(progress);
        double fold = 1.0 - Math.abs(2.0 * t - 1.0);
        double theta = Math.toRadians(150.0 * fold);
        double scaleX = Math.max(0.12, Math.abs(Math.cos(theta)));
        double foldOpacity = 1.0 - 0.5 * fold;
        double halfHeight = side / 2.0;
        double halfWidth = (side / 2.0) * scaleX;
        double y = cy - halfHeight;
        double corner = side * 0.10;
        Color start = ink(palette, opacity * foldOpacity);
        Color end = AetherColors.withAlpha(start, FOLD_LIGHT_ALPHA);
        if (halfWidth <= 0.1) {
            return;
        }
        RoundRectangle2D.Double left = AetherPainter.rounded(cx - halfWidth, y,
                halfWidth, side, corner);
        LinearGradientPaint leftPaint = new LinearGradientPaint(
                new Point2D.Float((float) (cx - halfWidth), (float) y),
                new Point2D.Float((float) cx, (float) (y + side)),
                new float[] {0f, 1f}, new Color[] {start, end});
        g2.setPaint(leftPaint);
        g2.fill(left);
        RoundRectangle2D.Double right = AetherPainter.rounded(cx, y,
                halfWidth, side, corner);
        LinearGradientPaint rightPaint = new LinearGradientPaint(
                new Point2D.Float((float) cx, (float) y),
                new Point2D.Float((float) (cx + halfWidth), (float) (y + side)),
                new float[] {0f, 1f}, new Color[] {start, end});
        g2.setPaint(rightPaint);
        g2.fill(right);
    }

    private void paintEcho(Graphics2D g2, Palette palette, double cx, double cy,
                           double side, double opacity) {
        double stroke = Math.max(1.5, size.strokeWidth());
        Color baseInk = ink(palette, opacity);
        double t = clamp01(progress);
        double wave = Math.cos(2.0 * Math.PI * t);
        double coreScale = 0.93 - 0.07 * wave;
        double coreOpacity = 0.70 - 0.20 * wave;
        double coreDiameter = side * coreScale;
        g2.setColor(AetherColors.withAlpha(baseInk, coreOpacity));
        g2.setStroke(new BasicStroke((float) stroke, BasicStroke.CAP_ROUND, BasicStroke.JOIN_ROUND));
        g2.draw(new Ellipse2D.Double(cx - coreDiameter / 2.0, cy - coreDiameter / 2.0,
                coreDiameter, coreDiameter));
        paintEchoRing(g2, baseInk, cx, cy, side, stroke, t);
        paintEchoRing(g2, baseInk, cx, cy, side, stroke, (t + 0.5) % 1.0);
    }

    private void paintEchoRing(Graphics2D g2, Color baseInk, double cx, double cy,
                               double side, double stroke, double phase) {
        if (phase >= 0.7) {
            return;
        }
        double u = phase / 0.7;
        double scale = 0.32 + 0.68 * u;
        double ringOpacity = 0.9 * (1.0 - u);
        double diameter = side * scale;
        if (diameter <= stroke) {
            return;
        }
        g2.setColor(AetherColors.withAlpha(baseInk, ringOpacity));
        g2.setStroke(new BasicStroke((float) Math.max(1.0, stroke * 0.75),
                BasicStroke.CAP_ROUND, BasicStroke.JOIN_ROUND));
        g2.draw(new Ellipse2D.Double(cx - diameter / 2.0, cy - diameter / 2.0,
                diameter, diameter));
    }
}
