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
import aether.ui.token.RadiusShape;
import aether.ui.token.Tokens;

import javax.swing.Timer;
import java.awt.Color;
import java.awt.Dimension;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.LinearGradientPaint;
import java.awt.geom.Point2D;
import java.awt.geom.RoundRectangle2D;
import java.util.Locale;
import java.util.Objects;

/**
 * Loading skeleton placeholder in text, block or circle shape. Text lines use the MICRO
 * radius bucket, blocks use PANEL and circles stay round regardless of the radius mode.
 * Shimmer sweeps a soft highlight over the soft fill; static mode paints the fill alone and
 * reduced motion stops the animation while keeping the static placeholder. Soft fill
 * follows the transparency profile and local surface overrides. No border and no inner
 * shadow.
 */
public class AetherSkeleton extends AetherComponent {
    private static final long serialVersionUID = 1L;

    public enum Shape {
        TEXT,
        BLOCK,
        CIRCLE
    }

    /** Web .ae-skeleton-text height (.85em at 14px default ≈ 12px). */
    public static final int TEXT_HEIGHT = 12;
    /** Web .ae-skeleton-block height 120px. */
    public static final int BLOCK_HEIGHT = 120;
    /** Web .ae-skeleton-circle size 40px. */
    public static final int CIRCLE_SIZE = 40;
    /** tokens.spacing[6] × 5 (240px): default preferred width for text/block lines. */
    public static final int PREFERRED_WIDTH = Tokens.SPACING[6] * 5;
    /** Web ae-skeleton-shimmer 1.6s. */
    private static final long SHIMMER_PERIOD_MS = 1600;
    /** Web shimmer highlight color-mix(text 9%, transparent). */
    private static final double SHIMMER_HIGHLIGHT_ALPHA = 0.09;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;

    private Shape shape = Shape.TEXT;
    private int skeletonWidth;
    private int skeletonHeight;
    private int circleSize = CIRCLE_SIZE;
    private boolean shimmer = true;
    private double shimmerProgress;
    private long shimmerStartNanos;
    private Timer shimmerTimer;

    public AetherSkeleton(AetherTheme theme) {
        this(theme, Shape.TEXT);
    }

    public AetherSkeleton(AetherTheme theme, Shape shape) {
        super(theme);
        this.shape = Objects.requireNonNull(shape, "shape");
        updateAccessible();
        syncShimmerTimer();
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleName("加载骨架");
        getAccessibleContext().setAccessibleDescription("Aether skeleton · "
                + shape.name().toLowerCase(Locale.ROOT));
    }

    // ------------------------------------------------------------------ content API

    public Shape shape() {
        return shape;
    }

    public void setShape(Shape shape) {
        this.shape = Objects.requireNonNull(shape, "shape");
        updateAccessible();
        revalidate();
        repaint();
    }

    /** Preferred width override for text/block shapes; 0 restores the default. */
    public int skeletonWidth() {
        return skeletonWidth;
    }

    public void setSkeletonWidth(int width) {
        if (width < 0) {
            throw new IllegalArgumentException("skeletonWidth must be >= 0, got " + width);
        }
        this.skeletonWidth = width;
        revalidate();
        repaint();
    }

    /** Preferred height override for text/block shapes; 0 restores the shape default. */
    public int skeletonHeight() {
        return skeletonHeight;
    }

    public void setSkeletonHeight(int height) {
        if (height < 0) {
            throw new IllegalArgumentException("skeletonHeight must be >= 0, got " + height);
        }
        this.skeletonHeight = height;
        revalidate();
        repaint();
    }

    public int circleSize() {
        return circleSize;
    }

    public void setCircleSize(int size) {
        if (size < 0) {
            throw new IllegalArgumentException("circleSize must be >= 0, got " + size);
        }
        this.circleSize = size;
        revalidate();
        repaint();
    }

    public boolean isShimmerEnabled() {
        return shimmer;
    }

    /** Enables or disables the shimmer sweep; reduced motion always paints static. */
    public void setShimmer(boolean shimmer) {
        if (this.shimmer == shimmer) {
            if (!shimmer) {
                cancelShimmerTimer();
                repaint();
            }
            return;
        }
        this.shimmer = shimmer;
        if (!shimmer) {
            cancelShimmerTimer();
        } else {
            shimmerProgress = 0.0;
            syncShimmerTimer();
        }
        repaint();
    }

    public double shimmerProgress() {
        return shimmerProgress;
    }

    /** Directly sets the shimmer phase for deterministic rendering/tests. */
    public void setShimmerProgress(double progress) {
        cancelShimmerTimer();
        shimmerProgress = clamp01(progress);
        repaint();
    }

    /** Whether the shimmer currently animates (enabled, not reduced motion). */
    public boolean isShimmerActive() {
        return shimmer && !theme().reducedMotion();
    }

    public boolean isAnimating() {
        return shimmerTimer != null && shimmerTimer.isRunning();
    }

    private void syncShimmerTimer() {
        cancelShimmerTimer();
        if (!shimmer || theme().reducedMotion()) {
            if (theme().reducedMotion()) {
                shimmerProgress = 0.0;
            }
            return;
        }
        shimmerStartNanos = System.nanoTime();
        shimmerTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - shimmerStartNanos) / 1_000_000.0;
            shimmerProgress = (elapsed % SHIMMER_PERIOD_MS) / SHIMMER_PERIOD_MS;
            repaint();
        });
        shimmerTimer.setCoalesce(true);
        shimmerTimer.start();
    }

    private void cancelShimmerTimer() {
        if (shimmerTimer != null) {
            shimmerTimer.stop();
            shimmerTimer = null;
        }
    }

    // ------------------------------------------------------------------ sizing & painting

    private int shapeWidth() {
        if (shape == Shape.CIRCLE) {
            return circleSize > 0 ? circleSize : CIRCLE_SIZE;
        }
        return skeletonWidth > 0 ? skeletonWidth : PREFERRED_WIDTH;
    }

    private int shapeHeight() {
        if (shape == Shape.CIRCLE) {
            return circleSize > 0 ? circleSize : CIRCLE_SIZE;
        }
        if (skeletonHeight > 0) {
            return skeletonHeight;
        }
        return shape == Shape.BLOCK ? BLOCK_HEIGHT : TEXT_HEIGHT;
    }

    @Override
    public Dimension getPreferredSize() {
        int chrome = AetherPainter.CONTROL_CHROME;
        return new Dimension(shapeWidth() + chrome * 2, shapeHeight() + chrome * 2);
    }

    @Override
    public void addNotify() {
        super.addNotify();
        if (shimmer && !theme().reducedMotion() && shimmerTimer == null) {
            syncShimmerTimer();
        }
    }

    @Override
    public void removeNotify() {
        cancelShimmerTimer();
        super.removeNotify();
    }

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        syncShimmerTimer();
        repaint();
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        if (!enabled) {
            cancelShimmerTimer();
        } else if (shimmer && !theme().reducedMotion() && shimmerTimer == null) {
            syncShimmerTimer();
        }
        repaint();
    }

    @Override
    protected void paintComponent(Graphics g) {
        super.paintComponent(g);
        int width = getWidth();
        int height = getHeight();
        if (width <= 0 || height <= 0) {
            return;
        }
        int chrome = AetherPainter.CONTROL_CHROME;
        int areaW = width - chrome * 2;
        int areaH = height - chrome * 2;
        if (areaW <= 0 || areaH <= 0) {
            return;
        }
        Graphics2D g2 = (Graphics2D) g.create();
        AetherPainter.enableQuality(g2);
        SurfaceStyle style = resolveSurfaceStyle();
        Palette palette = palette();
        double dim = isEnabled() ? 1.0 : DISABLED_ALPHA;
        double softFactor = (style.translucent() ? style.softOpacity() : 1.0) * dim;

        double x = chrome;
        double y = chrome;
        double w = areaW;
        double h = areaH;
        double radius;
        if (shape == Shape.CIRCLE) {
            double diameter = Math.min(areaW, areaH);
            x = chrome + (areaW - diameter) / 2.0;
            y = chrome + (areaH - diameter) / 2.0;
            w = diameter;
            h = diameter;
            radius = diameter / 2.0;
        } else if (shape == Shape.BLOCK) {
            radius = effectiveRadius(RadiusShape.PANEL);
        } else {
            radius = effectiveRadius(RadiusShape.MICRO);
        }
        radius = Math.min(radius, Math.min(w, h) / 2.0);
        RoundRectangle2D.Double shapeRect = AetherPainter.rounded(x, y, w, h, radius);
        g2.clip(shapeRect);
        Color base = AetherColors.withAlpha(palette.color(ColorRole.SOFT), softFactor);
        g2.setColor(base);
        g2.fill(shapeRect);
        if (isShimmerActive()) {
            double band = Math.max(24.0, w * 0.35);
            double center = -band + clamp01(shimmerProgress) * (w + band * 2.0);
            Point2D.Float start = new Point2D.Float((float) (x + center - band / 2.0), (float) y);
            Point2D.Float end = new Point2D.Float((float) (x + center + band / 2.0),
                    (float) (y + h));
            Color highlight = AetherColors.withAlpha(palette.color(ColorRole.TEXT),
                    SHIMMER_HIGHLIGHT_ALPHA * dim);
            Color clear = AetherColors.withAlpha(highlight, 0.0);
            if (start.distance(end) > 0.01) {
                g2.setPaint(new LinearGradientPaint(start, end, new float[] {0f, 0.5f, 1f},
                        new Color[] {clear, highlight, clear}));
                g2.fill(shapeRect);
            }
        }
        g2.dispose();
    }

    private static double clamp01(double value) {
        return Math.max(0.0, Math.min(1.0, value));
    }
}
