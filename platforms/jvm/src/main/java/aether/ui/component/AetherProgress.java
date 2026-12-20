/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.render.AetherColors;
import aether.ui.render.AetherPainter;
import aether.ui.render.Easing;
import aether.ui.render.SurfaceStyle;
import aether.ui.token.AetherTheme;
import aether.ui.token.ColorRole;
import aether.ui.token.Motion;
import aether.ui.token.Palette;
import aether.ui.token.RadiusShape;
import aether.ui.token.ThemeMode;
import aether.ui.token.Tokens;

import javax.swing.Timer;
import javax.swing.event.ChangeEvent;
import javax.swing.event.ChangeListener;
import java.awt.AlphaComposite;
import java.awt.Composite;
import java.awt.Dimension;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;

/**
 * Native-painted progress bar with a track and a primary played fill.
 * Progress changes animate with the shared slow duration and ease curve unless reduced
 * motion is active. No border and no inner shadow.
 */
public class AetherProgress extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** Web .ae-progress height 8 px. */
    public static final int BAR_HEIGHT = 8;
    /** tokens.spacing[6] * 5 (48 × 5 = 240): default preferred progress width. */
    private static final int PREFERRED_WIDTH = Tokens.SPACING[6] * 5;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;

    private double value;
    private double displayedValue;

    private double animationStart;
    private double animationTarget;
    private long animationStartNanos;
    private int animationDurationMs;
    private Timer animationTimer;

    private final List<ChangeListener> changeListeners = new CopyOnWriteArrayList<>();

    public AetherProgress(AetherTheme theme) {
        this(theme, 0.0);
    }

    public AetherProgress(AetherTheme theme, double value) {
        super(theme);
        this.value = clamp(value);
        this.displayedValue = this.value;
        getAccessibleContext().setAccessibleName("Progress");
        updateAccessible();
    }

    public double value() {
        return value;
    }

    /** Rendered value including a running transition. */
    public double displayedValue() {
        return displayedValue;
    }

    /** Sets progress 0..1 and animates the fill unless reduced motion is active. */
    public void setValue(double newValue) {
        setValue(newValue, true);
    }

    public void setValue(double newValue, boolean animate) {
        double clamped = clamp(newValue);
        if (Math.abs(clamped - value) < 1e-9) {
            if (!animate) {
                setValueImmediate(clamped);
            }
            return;
        }
        value = clamped;
        animateTo(value, animate);
        fireStateChanged();
        updateAccessible();
        repaint();
    }

    /** Sets progress without animation (initial state, reduced motion, deterministic rendering). */
    public void setValueImmediate(double newValue) {
        double clamped = clamp(newValue);
        boolean changed = Math.abs(clamped - value) >= 1e-9;
        value = clamped;
        cancelAnimation();
        animationTarget = value;
        displayedValue = value;
        if (changed) {
            fireStateChanged();
        }
        updateAccessible();
        repaint();
    }

    public boolean isAnimating() {
        return animationTimer != null && animationTimer.isRunning();
    }

    public void addChangeListener(ChangeListener listener) {
        changeListeners.add(Objects.requireNonNull(listener, "listener"));
    }

    public void removeChangeListener(ChangeListener listener) {
        changeListeners.remove(listener);
    }

    private void fireStateChanged() {
        ChangeEvent event = new ChangeEvent(this);
        for (ChangeListener listener : changeListeners) {
            listener.stateChanged(event);
        }
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleDescription(Math.round(value * 100.0) + "%");
    }

    private static double clamp(double v) {
        return Math.max(0.0, Math.min(1.0, v));
    }

    private void cancelAnimation() {
        if (animationTimer != null) {
            animationTimer.stop();
            animationTimer = null;
        }
    }

    private void animateTo(double target, boolean animate) {
        cancelAnimation();
        if (!animate || theme().reducedMotion()) {
            displayedValue = target;
            repaint();
            return;
        }
        animationStart = displayedValue;
        animationTarget = target;
        double distance = Math.abs(target - animationStart);
        if (distance < 1e-4) {
            displayedValue = target;
            repaint();
            return;
        }
        animationDurationMs = Math.max(1, (int) Math.round(Motion.SLOW_MS * distance));
        animationStartNanos = System.nanoTime();
        animationTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - animationStartNanos) / 1_000_000.0;
            double raw = elapsed / animationDurationMs;
            if (raw >= 1.0) {
                displayedValue = animationTarget;
                ((Timer) e.getSource()).stop();
                animationTimer = null;
            } else {
                displayedValue = animationStart
                        + (animationTarget - animationStart) * Easing.ease(raw);
            }
            repaint();
        });
        animationTimer.setCoalesce(true);
        animationTimer.start();
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        if (!enabled) {
            cancelAnimation();
            displayedValue = value;
        }
        repaint();
    }

    @Override
    public Dimension getPreferredSize() {
        int height = BAR_HEIGHT + AetherPainter.CONTROL_CHROME * 2;
        return new Dimension(PREFERRED_WIDTH, height);
    }

    @Override
    protected void paintComponent(Graphics g) {
        super.paintComponent(g);
        int width = getWidth();
        int height = getHeight();
        if (width <= 0 || height <= 0) {
            return;
        }
        Graphics2D g2 = (Graphics2D) g.create();
        AetherPainter.enableQuality(g2);
        if (!isEnabled()) {
            paintDisabledLayer(g2, width, height);
            g2.dispose();
            return;
        }
        paintContent(g2, width, height);
        g2.dispose();
    }

    private void paintDisabledLayer(Graphics2D target, int width, int height) {
        BufferedImage layer = new BufferedImage(width, height, BufferedImage.TYPE_INT_ARGB);
        Graphics2D layerGraphics = layer.createGraphics();
        AetherPainter.enableQuality(layerGraphics);
        paintContent(layerGraphics, width, height);
        layerGraphics.dispose();
        Composite old = target.getComposite();
        target.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, (float) DISABLED_ALPHA));
        target.drawImage(layer, 0, 0, null);
        target.setComposite(old);
    }

    private void paintContent(Graphics2D g2, int width, int height) {
        SurfaceStyle style = resolveSurfaceStyle();
        Palette palette = palette();
        ThemeMode mode = theme().themeMode();
        double barWidth = width - AetherPainter.CONTROL_CHROME * 2.0;
        if (barWidth <= 0) {
            return;
        }
        double barY = (height - BAR_HEIGHT) / 2.0;
        double radius = Math.min(effectiveRadius(RadiusShape.MICRO), BAR_HEIGHT / 2.0);
        RoundRectangle2D.Double bar = AetherPainter.rounded(AetherPainter.CONTROL_CHROME, barY,
                barWidth, BAR_HEIGHT, radius);

        Graphics2D barGraphics = (Graphics2D) g2.create();
        AetherPainter.enableQuality(barGraphics);
        barGraphics.setColor(AetherColors.withAlpha(Tokens.trackInk(mode), style.trackOpacity()));
        barGraphics.fill(bar);
        double fraction = clamp(displayedValue);
        if (fraction > 0.0) {
            java.awt.Shape oldClip = barGraphics.getClip();
            barGraphics.clip(bar);
            barGraphics.setColor(AetherColors.withAlpha(palette.color(ColorRole.PRIMARY),
                    style.actionOpacity()));
            barGraphics.fill(new Rectangle2D.Double(bar.getX(), bar.getY(), barWidth * fraction,
                    BAR_HEIGHT));
            barGraphics.setClip(oldClip);
        }
        AetherPainter.paintHighlight(barGraphics, bar, theme());
        barGraphics.dispose();
    }
}
