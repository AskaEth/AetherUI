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
import aether.ui.token.ShadowSpec;
import aether.ui.token.ThemeMode;
import aether.ui.token.Tokens;

import javax.swing.AbstractAction;
import javax.swing.ActionMap;
import javax.swing.InputMap;
import javax.swing.JComponent;
import javax.swing.KeyStroke;
import javax.swing.Timer;
import javax.swing.event.ChangeEvent;
import javax.swing.event.ChangeListener;
import java.awt.AlphaComposite;
import java.awt.Color;
import java.awt.Composite;
import java.awt.Cursor;
import java.awt.Dimension;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.event.ActionEvent;
import java.awt.event.FocusAdapter;
import java.awt.event.FocusEvent;
import java.awt.event.KeyEvent;
import java.awt.event.MouseAdapter;
import java.awt.event.MouseEvent;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;

/**
 * Native-painted range slider: an unboxed transparent container with a 6px track and a
 * 14×18 thumb, matching the Web range semantics. Value changes animate with the shared
 * fast duration/ease (reduced motion jumps), the played track uses palette primary, and
 * keyboard arrows / Home / End adjust the value. No border, no inner shadow.
 */
public class AetherSlider extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** Web .ae-range track height 6 px. */
    public static final int TRACK_HEIGHT = 6;
    /** Web .ae-range thumb width 14 px. */
    public static final int THUMB_WIDTH = 14;
    /** Web .ae-range thumb height 18 px. */
    public static final int THUMB_HEIGHT = 18;
    /** Web .ae-range active thumb scale 1.1. */
    public static final double PRESS_THUMB_SCALE = 1.1;
    /** Web input[type=range] default minimum. */
    private static final double DEFAULT_MIN = 0.0;
    /** Web input[type=range] default maximum. */
    private static final double DEFAULT_MAX = 100.0;
    /** Web input[type=range] default step. */
    private static final double DEFAULT_STEP = 1.0;
    /** tokens.spacing[6] * 5 (48 × 5 = 240): default preferred slider width. */
    private static final int PREFERRED_WIDTH = Tokens.SPACING[6] * 5;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;
    /** PageUp / PageDown step multiplier over the base step. */
    private static final double PAGE_STEP_FACTOR = 10.0;

    private double min = DEFAULT_MIN;
    private double max = DEFAULT_MAX;
    private double step = DEFAULT_STEP;
    private double value = DEFAULT_MIN;

    private double displayedFraction;
    private double animationStart;
    private double animationTarget;
    private long animationStartNanos;
    private int animationDurationMs;
    private Timer animationTimer;

    private double thumbScale = 1.0;
    private double scaleStart;
    private long scaleStartNanos;
    private int scaleDurationMs;
    private Timer scaleTimer;

    private boolean hovered;
    private boolean pressing;
    private boolean keyboardFocus;
    private boolean showFocusRing;

    private final List<ChangeListener> changeListeners = new CopyOnWriteArrayList<>();

    public AetherSlider(AetherTheme theme) {
        this(theme, DEFAULT_MIN, DEFAULT_MAX, DEFAULT_MIN);
    }

    public AetherSlider(AetherTheme theme, double min, double max, double value) {
        super(theme);
        requireRange(min, max);
        this.min = min;
        this.max = max;
        this.value = clampSnap(value);
        this.displayedFraction = fractionOf(this.value);
        setFocusable(true);
        setCursor(Cursor.getPredefinedCursor(Cursor.HAND_CURSOR));
        getAccessibleContext().setAccessibleName("Slider");
        updateAccessible();
        installListeners();
    }

    private static void requireRange(double min, double max) {
        if (!(max > min)) {
            throw new IllegalArgumentException("max must be greater than min");
        }
    }

    private void installListeners() {
        MouseAdapter mouse = new MouseAdapter() {
            @Override
            public void mouseEntered(MouseEvent e) {
                hovered = true;
                repaint();
            }

            @Override
            public void mouseExited(MouseEvent e) {
                hovered = false;
                repaint();
            }

            @Override
            public void mousePressed(MouseEvent e) {
                if (!isEnabled() || e.getButton() != MouseEvent.BUTTON1) {
                    return;
                }
                pressing = true;
                keyboardFocus = false;
                requestFocusInWindow();
                pressThumb();
                updateFromMouse(e.getX());
                repaint();
            }

            @Override
            public void mouseDragged(MouseEvent e) {
                if (isEnabled() && pressing) {
                    updateFromMouse(e.getX());
                }
            }

            @Override
            public void mouseReleased(MouseEvent e) {
                if (e.getButton() != MouseEvent.BUTTON1) {
                    return;
                }
                boolean wasPressing = pressing;
                pressing = false;
                if (wasPressing) {
                    releaseThumb();
                }
                repaint();
            }
        };
        addMouseListener(mouse);
        addMouseMotionListener(mouse);

        addFocusListener(new FocusAdapter() {
            @Override
            public void focusGained(FocusEvent e) {
                if (!pressing) {
                    keyboardFocus = true;
                    repaint();
                }
            }

            @Override
            public void focusLost(FocusEvent e) {
                keyboardFocus = false;
                repaint();
            }
        });

        InputMap inputMap = getInputMap(JComponent.WHEN_FOCUSED);
        ActionMap actionMap = getActionMap();
        bindKey(inputMap, actionMap, KeyEvent.VK_LEFT, "aether-dec", () -> adjustBy(-step));
        bindKey(inputMap, actionMap, KeyEvent.VK_DOWN, "aether-dec", () -> adjustBy(-step));
        bindKey(inputMap, actionMap, KeyEvent.VK_RIGHT, "aether-inc", () -> adjustBy(step));
        bindKey(inputMap, actionMap, KeyEvent.VK_UP, "aether-inc", () -> adjustBy(step));
        bindKey(inputMap, actionMap, KeyEvent.VK_PAGE_DOWN, "aether-page-dec",
                () -> adjustBy(-pageStep()));
        bindKey(inputMap, actionMap, KeyEvent.VK_PAGE_UP, "aether-page-inc",
                () -> adjustBy(pageStep()));
        bindKey(inputMap, actionMap, KeyEvent.VK_HOME, "aether-min", () -> setValue(min));
        bindKey(inputMap, actionMap, KeyEvent.VK_END, "aether-max", () -> setValue(max));
    }

    private void bindKey(InputMap inputMap, ActionMap actionMap, int keyCode, String name, Runnable action) {
        inputMap.put(KeyStroke.getKeyStroke(keyCode, 0, false), name);
        actionMap.put(name, new AbstractAction() {
            @Override
            public void actionPerformed(ActionEvent e) {
                if (AetherSlider.this.isEnabled()) {
                    action.run();
                }
            }
        });
    }

    private double pageStep() {
        return step > 0 ? step * PAGE_STEP_FACTOR : (max - min) / PAGE_STEP_FACTOR;
    }

    public double min() {
        return min;
    }

    public double max() {
        return max;
    }

    public double step() {
        return step;
    }

    public void setRange(double min, double max) {
        requireRange(min, max);
        this.min = min;
        this.max = max;
        double clamped = clampSnap(value);
        if (clamped != value) {
            value = clamped;
            fireStateChanged();
        }
        animationTarget = fractionOf(value);
        cancelAnimation();
        displayedFraction = animationTarget;
        updateAccessible();
        repaint();
    }

    public void setStep(double step) {
        if (step < 0) {
            throw new IllegalArgumentException("step must be >= 0");
        }
        this.step = step;
        double clamped = clampSnap(value);
        if (clamped != value) {
            value = clamped;
            animationTarget = fractionOf(value);
            cancelAnimation();
            displayedFraction = animationTarget;
            fireStateChanged();
        }
        repaint();
    }

    public double value() {
        return value;
    }

    /** Semantic fraction 0..1 derived from the value. */
    public double fraction() {
        return fractionOf(value);
    }

    /** Rendered fraction including the running value transition. */
    public double displayedFraction() {
        return displayedFraction;
    }

    /** Changes the value immediately and animates the rendered progress unless reduced motion. */
    public void setValue(double newValue) {
        setValue(newValue, true);
    }

    public void setValue(double newValue, boolean animate) {
        double clamped = clampSnap(newValue);
        if (Math.abs(clamped - value) < 1e-9) {
            if (!animate) {
                setValueImmediate(clamped);
            }
            return;
        }
        value = clamped;
        animateTo(fractionOf(value), animate);
        fireStateChanged();
        updateAccessible();
        repaint();
    }

    /** Sets value and rendered position without animation (initial state, drag, tests). */
    public void setValueImmediate(double newValue) {
        double clamped = clampSnap(newValue);
        boolean changed = Math.abs(clamped - value) >= 1e-9;
        value = clamped;
        cancelAnimation();
        animationTarget = fractionOf(value);
        displayedFraction = animationTarget;
        if (changed) {
            fireStateChanged();
        }
        updateAccessible();
        repaint();
    }

    public double thumbScale() {
        return thumbScale;
    }

    public boolean isAnimating() {
        return (animationTimer != null && animationTimer.isRunning())
                || (scaleTimer != null && scaleTimer.isRunning());
    }

    /** Explicit focus highlight for rendering/tests; keyboard focus also shows the highlight. */
    public void setShowFocusRing(boolean show) {
        this.showFocusRing = show;
        repaint();
    }

    public boolean isFocusRingVisible() {
        return showFocusRing || keyboardFocus;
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
        getAccessibleContext().setAccessibleDescription(String.valueOf(Math.round(value)));
    }

    private double fractionOf(double v) {
        return Math.max(0.0, Math.min(1.0, (v - min) / (max - min)));
    }

    private double clampSnap(double raw) {
        double clamped = Math.max(min, Math.min(max, raw));
        if (step > 0) {
            double steps = Math.round((clamped - min) / step);
            clamped = min + steps * step;
        }
        return Math.max(min, Math.min(max, clamped));
    }

    private void adjustBy(double delta) {
        setValue(value + delta);
    }

    private void updateFromMouse(int x) {
        int width = getWidth();
        if (width <= 0) {
            return;
        }
        double inset = AetherPainter.CONTROL_CHROME + THUMB_WIDTH / 2.0;
        double trackX = inset;
        double trackWidth = Math.max(1.0, width - inset * 2);
        double rawFraction = Math.max(0.0, Math.min(1.0, (x - trackX) / trackWidth));
        double newValue = clampSnap(min + rawFraction * (max - min));
        setValueImmediate(newValue);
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
            displayedFraction = target;
            repaint();
            return;
        }
        animationStart = displayedFraction;
        animationTarget = target;
        double distance = Math.abs(target - animationStart);
        if (distance < 1e-4) {
            displayedFraction = target;
            repaint();
            return;
        }
        animationDurationMs = Math.max(1, (int) Math.round(Motion.FAST_MS * distance));
        animationStartNanos = System.nanoTime();
        animationTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - animationStartNanos) / 1_000_000.0;
            double raw = elapsed / animationDurationMs;
            if (raw >= 1.0) {
                displayedFraction = animationTarget;
                ((Timer) e.getSource()).stop();
                animationTimer = null;
            } else {
                displayedFraction = animationStart
                        + (animationTarget - animationStart) * Easing.ease(raw);
            }
            repaint();
        });
        animationTimer.setCoalesce(true);
        animationTimer.start();
    }

    private void cancelScaleTimer() {
        if (scaleTimer != null) {
            scaleTimer.stop();
            scaleTimer = null;
        }
    }

    private void pressThumb() {
        cancelScaleTimer();
        thumbScale = theme().reducedMotion() ? 1.0 : PRESS_THUMB_SCALE;
        repaint();
    }

    private void releaseThumb() {
        cancelScaleTimer();
        if (theme().reducedMotion()) {
            thumbScale = 1.0;
            repaint();
            return;
        }
        if (Math.abs(thumbScale - 1.0) < 1e-6) {
            return;
        }
        scaleStart = thumbScale;
        scaleDurationMs = Math.max(1, Motion.slowMs(false));
        scaleStartNanos = System.nanoTime();
        scaleTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - scaleStartNanos) / 1_000_000.0;
            double raw = elapsed / scaleDurationMs;
            if (raw >= 1.0) {
                thumbScale = 1.0;
                ((Timer) e.getSource()).stop();
                scaleTimer = null;
            } else {
                thumbScale = scaleStart + (1.0 - scaleStart) * Easing.releaseEase(raw);
            }
            repaint();
        });
        scaleTimer.setCoalesce(true);
        scaleTimer.start();
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        if (!enabled) {
            hovered = false;
            pressing = false;
            cancelAnimation();
            cancelScaleTimer();
            displayedFraction = fractionOf(value);
            thumbScale = 1.0;
        }
        setCursor(Cursor.getPredefinedCursor(enabled ? Cursor.HAND_CURSOR : Cursor.DEFAULT_CURSOR));
        repaint();
    }

    @Override
    public Dimension getPreferredSize() {
        int height = theme().density().controlHeight() + AetherPainter.CONTROL_CHROME * 2;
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
        double fraction = Math.max(0.0, Math.min(1.0, displayedFraction));

        double centerY = height / 2.0;
        double inset = AetherPainter.CONTROL_CHROME + THUMB_WIDTH / 2.0;
        double trackX = inset;
        double trackWidth = Math.max(1.0, width - inset * 2);
        double trackY = centerY - TRACK_HEIGHT / 2.0;
        double trackRadius = Math.min(effectiveRadius(RadiusShape.MICRO), TRACK_HEIGHT / 2.0);
        RoundRectangle2D.Double track = AetherPainter.rounded(trackX, trackY, trackWidth,
                TRACK_HEIGHT, trackRadius);

        Graphics2D trackGraphics = (Graphics2D) g2.create();
        AetherPainter.enableQuality(trackGraphics);
        trackGraphics.setColor(AetherColors.withAlpha(Tokens.trackInk(mode), style.trackOpacity()));
        trackGraphics.fill(track);
        if (fraction > 0.0) {
            java.awt.Shape oldClip = trackGraphics.getClip();
            trackGraphics.clip(track);
            trackGraphics.setColor(AetherColors.withAlpha(palette.color(ColorRole.PRIMARY),
                    style.actionOpacity()));
            trackGraphics.fill(new Rectangle2D.Double(trackX, trackY, trackWidth * fraction,
                    TRACK_HEIGHT));
            trackGraphics.setClip(oldClip);
        }
        AetherPainter.paintHighlight(trackGraphics, track, theme());
        if (hovered) {
            trackGraphics.clip(track);
            trackGraphics.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST),
                    style.hoverOpacity()));
            trackGraphics.fill(track);
        }
        trackGraphics.dispose();

        double thumbCenterX = trackX + trackWidth * fraction;
        double thumbW = THUMB_WIDTH * thumbScale;
        double thumbH = THUMB_HEIGHT * thumbScale;
        double thumbRadius = Math.min(effectiveRadius(RadiusShape.MICRO), THUMB_WIDTH / 2.0);
        RoundRectangle2D.Double thumb = AetherPainter.rounded(
                thumbCenterX - thumbW / 2.0, centerY - thumbH / 2.0, thumbW, thumbH, thumbRadius);

        ShadowSpec directional = Tokens.shadowDirectional(mode);
        if (hovered || pressing) {
            directional = new ShadowSpec(directional.x(), directional.y(),
                    directional.blur() + 2, directional.spread(), directional.rgb(),
                    Math.min(1.0, directional.opacity() * 1.15));
        }
        AetherPainter.paintSoftShadow(g2, thumb, thumbRadius, directional, theme());

        Graphics2D thumbGraphics = (Graphics2D) g2.create();
        AetherPainter.enableQuality(thumbGraphics);
        thumbGraphics.setColor(AetherColors.withAlpha(palette.color(ColorRole.PRIMARY),
                style.actionOpacity()));
        thumbGraphics.fill(thumb);
        AetherPainter.paintHighlight(thumbGraphics, thumb, theme());
        thumbGraphics.dispose();

        if (isFocusRingVisible()) {
            double focusRadius = effectiveRadius(RadiusShape.CONTROL);
            RoundRectangle2D.Double focusShape = AetherPainter.insetRounded(
                    new Rectangle2D.Double(0, 0, width, height), AetherPainter.CONTROL_CHROME,
                    focusRadius);
            AetherPainter.paintFocusRing(g2, focusShape, focusRadius,
                    palette.color(ColorRole.PRIMARY), theme());
        }
    }
}
