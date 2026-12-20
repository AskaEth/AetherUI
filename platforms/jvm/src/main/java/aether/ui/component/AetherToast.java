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
import aether.ui.token.Tokens;
import aether.ui.token.Typography;

import javax.swing.Timer;
import java.awt.AlphaComposite;
import java.awt.Color;
import java.awt.Composite;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.geom.Ellipse2D;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Deque;
import java.util.IdentityHashMap;
import java.util.List;
import java.util.Objects;
import java.util.Set;
import java.util.concurrent.CopyOnWriteArrayList;

/**
 * Light transient toast with info / success / warning / danger tones. Uses the shared soft
 * status palette, control radius, float shadow, and a slow ease enter/exit transition that
 * fades, slides up 8px and scales from 0.98 (reduced motion jumps). Defaults to a 4 second
 * auto-dismiss timer, and the nested {@link Queue} keeps at most three visible toasts while
 * promoting pending ones as active toasts leave.
 */
public class AetherToast extends AetherComponent {
    private static final long serialVersionUID = 1L;

    public enum Tone {
        INFO,
        SUCCESS,
        WARNING,
        DANGER
    }

    /** Runtime status/text listener fired once when a toast finishes leaving. */
    public interface DismissListener {
        void toastDismissed(AetherToast toast);
    }

    /** Web Aether.toast setTimeout 4000ms. */
    public static final int DEFAULT_DURATION_MS = 4000;
    /** Web toast region keeps at most 3 visible toasts. */
    public static final int MAX_VISIBLE = 3;
    /** tokens.spacing[6] * 8 (48 × 8 = 384): Web toast region width 384px. */
    private static final int PREFERRED_WIDTH = Tokens.SPACING[6] * 8;
    /** tokens.spacing[6] (48): minimum toast surface height. */
    private static final int MIN_HEIGHT = Tokens.SPACING[6];
    /** tokens.spacing[2] (12): vertical padding (Web .ae-toast 14px rounded to token). */
    private static final int PADDING_V = Tokens.SPACING[2];
    /** tokens.spacing[3] (16): horizontal padding (Web .ae-toast 16px). */
    private static final int PADDING_H = Tokens.SPACING[3];
    /** tokens.spacing[2] (12): gap between status dot and message. */
    private static final int CONTENT_GAP = Tokens.SPACING[2];
    /** tokens.spacing[1] (8): status dot diameter. */
    private static final double DOT_SIZE = Tokens.SPACING[1];
    /** Web toast-in translateY 8px (tokens.spacing[1]). */
    private static final double ENTER_OFFSET_Y = Tokens.SPACING[1];
    /** Web toast-leaving scale 0.98. */
    private static final double ENTER_SCALE_START = 0.98;

    private String text;
    private Tone tone;
    private int durationMs = DEFAULT_DURATION_MS;
    private boolean autoDismiss = true;

    private boolean active;
    private boolean leaving;
    private double progress;

    private double transitionStart;
    private double transitionTarget;
    private long transitionStartNanos;
    private int transitionDurationMs;
    private Timer transitionTimer;
    private Timer dismissTimer;

    private final List<DismissListener> dismissListeners = new CopyOnWriteArrayList<>();

    public AetherToast(AetherTheme theme, String text) {
        this(theme, text, Tone.INFO);
    }

    public AetherToast(AetherTheme theme, String text, Tone tone) {
        super(theme);
        this.text = Objects.requireNonNullElse(text, "");
        this.tone = Objects.requireNonNull(tone, "tone");
        updateAccessible();
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleName(text);
        getAccessibleContext().setAccessibleDescription("Aether " + tone.name().toLowerCase() + " toast");
    }

    public String text() {
        return text;
    }

    public void setText(String text) {
        this.text = Objects.requireNonNullElse(text, "");
        updateAccessible();
        revalidate();
        repaint();
    }

    public Tone tone() {
        return tone;
    }

    public void setTone(Tone tone) {
        this.tone = Objects.requireNonNull(tone, "tone");
        updateAccessible();
        repaint();
    }

    public int duration() {
        return durationMs;
    }

    /** Display time before auto dismiss, in milliseconds; 0 disables the timer. */
    public void setDuration(int durationMs) {
        this.durationMs = Math.max(0, durationMs);
    }

    public boolean isAutoDismiss() {
        return autoDismiss;
    }

    public void setAutoDismiss(boolean autoDismiss) {
        this.autoDismiss = autoDismiss;
        if (!autoDismiss) {
            cancelDismissTimer();
        }
    }

    public boolean isActive() {
        return active;
    }

    public boolean isLeaving() {
        return leaving;
    }

    public double transitionProgress() {
        return progress;
    }

    /** Directly sets the transition frame for deterministic rendering/tests. */
    public void setTransitionProgress(double progress) {
        cancelTransitionTimer();
        this.progress = clamp01(progress);
        repaint();
    }

    public boolean isAnimating() {
        return transitionTimer != null && transitionTimer.isRunning();
    }

    /** Shows the toast with the shared slow ease transition and arms auto-dismiss. */
    public void showToast() {
        cancelTransitionTimer();
        cancelDismissTimer();
        active = true;
        leaving = false;
        if (theme().reducedMotion()) {
            progress = 1.0;
        } else {
            animateProgress(1.0);
        }
        scheduleAutoDismiss();
        repaint();
    }

    /** Deterministic show without animation or auto-dismiss timer (rendering/tests). */
    public void showImmediate() {
        cancelTransitionTimer();
        cancelDismissTimer();
        active = true;
        leaving = false;
        progress = 1.0;
        repaint();
    }

    /** Leaves with the shared slow ease transition, then fires dismiss listeners. */
    public void dismiss() {
        if (!active || leaving) {
            return;
        }
        cancelDismissTimer();
        leaving = true;
        if (theme().reducedMotion() || progress <= 0.0) {
            finishDismiss();
            return;
        }
        animateProgress(0.0);
    }

    /** Deterministic dismiss without animation. */
    public void dismissImmediate() {
        finishDismiss();
    }

    public void addDismissListener(DismissListener listener) {
        dismissListeners.add(Objects.requireNonNull(listener, "listener"));
    }

    public void removeDismissListener(DismissListener listener) {
        dismissListeners.remove(listener);
    }

    private void finishDismiss() {
        cancelTransitionTimer();
        cancelDismissTimer();
        boolean wasActive = active;
        active = false;
        leaving = false;
        progress = 0.0;
        if (wasActive) {
            for (DismissListener listener : dismissListeners) {
                listener.toastDismissed(this);
            }
        }
        repaint();
    }

    private void scheduleAutoDismiss() {
        cancelDismissTimer();
        if (!autoDismiss || durationMs <= 0) {
            return;
        }
        dismissTimer = new Timer(durationMs, e -> {
            ((Timer) e.getSource()).stop();
            dismissTimer = null;
            dismiss();
        });
        dismissTimer.setRepeats(false);
        dismissTimer.start();
    }

    private void cancelDismissTimer() {
        if (dismissTimer != null) {
            dismissTimer.stop();
            dismissTimer = null;
        }
    }

    private void cancelTransitionTimer() {
        if (transitionTimer != null) {
            transitionTimer.stop();
            transitionTimer = null;
        }
    }

    private void animateProgress(double target) {
        cancelTransitionTimer();
        double clamped = clamp01(target);
        if (Math.abs(progress - clamped) < 1e-4) {
            progress = clamped;
            if (leaving && clamped == 0.0) {
                finishDismiss();
                return;
            }
            repaint();
            return;
        }
        transitionStart = progress;
        transitionTarget = clamped;
        double distance = Math.abs(transitionTarget - transitionStart);
        transitionDurationMs = Math.max(1, (int) Math.round(Motion.slowMs(false) * distance));
        transitionStartNanos = System.nanoTime();
        transitionTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - transitionStartNanos) / 1_000_000.0;
            double raw = elapsed / transitionDurationMs;
            if (raw >= 1.0) {
                progress = transitionTarget;
                ((Timer) e.getSource()).stop();
                transitionTimer = null;
                if (transitionTarget == 0.0 && leaving) {
                    finishDismiss();
                    return;
                }
            } else {
                progress = clamp01(transitionStart
                        + (transitionTarget - transitionStart) * Easing.ease(raw));
            }
            repaint();
        });
        transitionTimer.setCoalesce(true);
        transitionTimer.start();
    }

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        revalidate();
        repaint();
    }

    private String[] lines() {
        return text.isEmpty() ? new String[0] : text.split("\n", -1);
    }

    private int lineHeight() {
        return Typography.Role.CONTROL.lineHeight();
    }

    @Override
    public Dimension getPreferredSize() {
        FontMetrics metrics = getFontMetrics(Typography.Role.CONTROL.font());
        int maxLineWidth = 0;
        for (String line : lines()) {
            maxLineWidth = Math.max(maxLineWidth, metrics.stringWidth(line));
        }
        int contentWidth = (int) Math.ceil(DOT_SIZE) + CONTENT_GAP + maxLineWidth + PADDING_H * 2;
        int shapeWidth = Math.max(PREFERRED_WIDTH, contentWidth);
        int contentHeight = lines().length * lineHeight();
        int shapeHeight = Math.max(MIN_HEIGHT, contentHeight + PADDING_V * 2);
        return new Dimension(shapeWidth + AetherPainter.CONTROL_CHROME * 2,
                shapeHeight + AetherPainter.CONTROL_CHROME * 2);
    }

    @Override
    protected void paintComponent(Graphics g) {
        super.paintComponent(g);
        int width = getWidth();
        int height = getHeight();
        if (width <= 0 || height <= 0 || !active || progress <= 0.0) {
            return;
        }
        Graphics2D g2 = (Graphics2D) g.create();
        AetherPainter.enableQuality(g2);

        double p = clamp01(progress);
        Composite oldComposite = g2.getComposite();
        g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, (float) p));
        g2.translate(0, ENTER_OFFSET_Y * (1.0 - p));
        double scale = ENTER_SCALE_START + (1.0 - ENTER_SCALE_START) * p;
        if (Math.abs(scale - 1.0) > 1e-4) {
            double cx = width / 2.0;
            double cy = height / 2.0;
            g2.translate(cx, cy);
            g2.scale(scale, scale);
            g2.translate(-cx, -cy);
        }

        SurfaceStyle style = resolveSurfaceStyle();
        Palette palette = palette();
        double radius = effectiveRadius(RadiusShape.CONTROL);
        RoundRectangle2D.Double shape = AetherPainter.insetRounded(
                new Rectangle2D.Double(0, 0, width, height), AetherPainter.CONTROL_CHROME, radius);

        AetherPainter.paintShadows(g2, shape, radius,
                Tokens.shadowsFloat(theme().themeMode()), theme());

        Color base;
        Color textColor;
        Color tint;
        Color pair;
        Color dotColor;
        double fill;
        switch (tone) {
            case SUCCESS -> {
                base = palette.color(ColorRole.SUCCESS_SOFT);
                textColor = palette.color(ColorRole.SUCCESS);
                tint = palette.color(ColorRole.MINT);
                pair = palette.color(ColorRole.MINT);
                dotColor = palette.color(ColorRole.SUCCESS);
                fill = style.statusOpacity();
            }
            case WARNING -> {
                base = palette.color(ColorRole.WARNING_SOFT);
                textColor = palette.color(ColorRole.WARNING);
                tint = palette.color(ColorRole.PEACH);
                pair = palette.color(ColorRole.PEACH);
                dotColor = palette.color(ColorRole.WARNING);
                fill = style.statusOpacity();
            }
            case DANGER -> {
                base = palette.color(ColorRole.DANGER_SOFT);
                textColor = palette.color(ColorRole.DANGER);
                tint = palette.color(ColorRole.DANGER_SOFT);
                pair = palette.color(ColorRole.DANGER_SOFT);
                dotColor = palette.color(ColorRole.DANGER);
                fill = style.statusOpacity();
            }
            default -> {
                base = palette.color(ColorRole.SURFACE);
                textColor = palette.color(ColorRole.TEXT);
                tint = palette.color(ColorRole.MIST);
                pair = palette.color(ColorRole.PEACH);
                dotColor = palette.color(ColorRole.ACCENT);
                fill = style.fillOpacity();
            }
        }
        AetherPainter.paintGlassSurface(g2, shape, theme(), style, base, tint, pair, fill, true);

        double dotCenterX = shape.getX() + PADDING_H + DOT_SIZE / 2.0;
        double dotCenterY = shape.getY() + PADDING_V + lineHeight() / 2.0;
        Graphics2D dot = (Graphics2D) g2.create();
        AetherPainter.enableQuality(dot);
        dot.setColor(dotColor);
        dot.fill(new Ellipse2D.Double(dotCenterX - DOT_SIZE / 2.0, dotCenterY - DOT_SIZE / 2.0,
                DOT_SIZE, DOT_SIZE));
        dot.dispose();

        double textX = shape.getX() + PADDING_H + DOT_SIZE + CONTENT_GAP;
        double textWidth = Math.max(0.0, shape.getMaxX() - PADDING_H - textX);
        double cursorY = shape.getY() + PADDING_V;
        Font font = Typography.Role.CONTROL.font();
        for (String line : lines()) {
            AetherPainter.drawTextLeft(g2, line, font, textColor, textX,
                    new Rectangle2D.Double(textX, cursorY, textWidth, lineHeight()), true);
            cursorY += lineHeight();
        }
        g2.setComposite(oldComposite);
        g2.dispose();
    }

    private static double clamp01(double value) {
        return Math.max(0.0, Math.min(1.0, value));
    }

    /**
     * FIFO toast queue with a visible cap (default 3, matching the Web toast region).
     * Active toasts show immediately; overflow waits in order and is promoted after an
     * active toast finishes leaving.
     */
    public static final class Queue {
        private final int maxVisible;
        private final List<AetherToast> active = new ArrayList<>();
        private final Deque<AetherToast> pending = new ArrayDeque<>();
        private final Set<AetherToast> tracked =
                Collections.newSetFromMap(new IdentityHashMap<>());

        public Queue() {
            this(MAX_VISIBLE);
        }

        public Queue(int maxVisible) {
            if (maxVisible < 1) {
                throw new IllegalArgumentException("maxVisible must be >= 1, got " + maxVisible);
            }
            this.maxVisible = maxVisible;
        }

        public int maxVisible() {
            return maxVisible;
        }

        public synchronized void enqueue(AetherToast toast) {
            Objects.requireNonNull(toast, "toast");
            if (active.contains(toast) || pending.contains(toast)) {
                return;
            }
            if (tracked.add(toast)) {
                toast.addDismissListener(this::handleDismissed);
            }
            if (active.size() < maxVisible) {
                active.add(toast);
                toast.showToast();
            } else {
                pending.addLast(toast);
            }
        }

        private void handleDismissed(AetherToast toast) {
            AetherToast next = null;
            synchronized (this) {
                active.remove(toast);
                if (!pending.isEmpty() && active.size() < maxVisible) {
                    next = pending.pollFirst();
                    active.add(next);
                }
            }
            if (next != null) {
                next.showToast();
            }
        }

        public synchronized int activeCount() {
            return active.size();
        }

        public synchronized int pendingCount() {
            return pending.size();
        }

        public synchronized List<AetherToast> activeToasts() {
            return List.copyOf(active);
        }

        public synchronized boolean dismissOldest() {
            if (active.isEmpty()) {
                return false;
            }
            active.get(0).dismiss();
            return true;
        }

        /** Dismisses all active toasts and drops anything still pending. */
        public void clear() {
            List<AetherToast> toDismiss;
            synchronized (this) {
                toDismiss = new ArrayList<>(active);
                active.clear();
                pending.clear();
            }
            for (AetherToast toast : toDismiss) {
                toast.dismiss();
            }
        }
    }
}
