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
import aether.ui.token.RadiusMode;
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
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;
import javax.swing.event.ChangeEvent;
import javax.swing.event.ChangeListener;

/**
 * Native-painted switch with an animated track/knob transition using the shared
 * fast duration and cubic-bezier ease. Space toggles when focused; reduced motion jumps
 * straight to the final state. Uses the micro radius bucket and track/action ink tokens.
 */
public class AetherSwitch extends AetherComponent {
    private static final long serialVersionUID = 1L;
    public static final int TRACK_WIDTH = 44;
    public static final int TRACK_HEIGHT = 24;
    public static final int KNOB_SIZE = 18;
    public static final int KNOB_PADDING = 3;

    private static final double DISABLED_ALPHA = 0.55;

    private boolean checked;
    private double knobProgress;
    private double animationStart;
    private double animationTarget;
    private long animationStartNanos;
    private int animationDurationMs;
    private Timer animationTimer;

    private final List<ChangeListener> changeListeners = new CopyOnWriteArrayList<>();
    private boolean hovered;
    private boolean mouseDown;
    private boolean keyboardFocus;
    private boolean showFocusRing;

    public AetherSwitch(AetherTheme theme) {
        this(theme, false);
    }

    public AetherSwitch(AetherTheme theme, boolean initiallyChecked) {
        super(theme);
        this.checked = initiallyChecked;
        this.knobProgress = initiallyChecked ? 1.0 : 0.0;
        setFocusable(true);
        setCursor(Cursor.getPredefinedCursor(Cursor.HAND_CURSOR));
        getAccessibleContext().setAccessibleName("Switch");
        installListeners();
    }

    private void installListeners() {
        addMouseListener(new MouseAdapter() {
            @Override
            public void mouseEntered(MouseEvent e) {
                hovered = true;
                repaint();
            }

            @Override
            public void mouseExited(MouseEvent e) {
                hovered = false;
                if (!mouseDown) {
                    repaint();
                }
            }

            @Override
            public void mousePressed(MouseEvent e) {
                if (!isEnabled() || e.getButton() != MouseEvent.BUTTON1) {
                    return;
                }
                mouseDown = true;
                keyboardFocus = false;
                requestFocusInWindow();
                repaint();
            }

            @Override
            public void mouseReleased(MouseEvent e) {
                if (e.getButton() != MouseEvent.BUTTON1) {
                    return;
                }
                boolean wasDown = mouseDown;
                mouseDown = false;
                if (wasDown && contains(e.getPoint()) && isEnabled()) {
                    toggle();
                }
                repaint();
            }
        });

        addFocusListener(new FocusAdapter() {
            @Override
            public void focusGained(FocusEvent e) {
                if (!mouseDown) {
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
        inputMap.put(KeyStroke.getKeyStroke(KeyEvent.VK_SPACE, 0, false), "aether-toggle");
        actionMap.put("aether-toggle", new AbstractAction() {
            @Override
            public void actionPerformed(ActionEvent e) {
                if (isEnabled()) {
                    toggle();
                }
            }
        });
    }

    public boolean isChecked() {
        return checked;
    }

    public void toggle() {
        setChecked(!checked);
    }

    /** Changes state immediately and fires listeners; animates unless reduced motion is active. */
    public void setChecked(boolean value) {
        setChecked(value, true);
    }

    public void setChecked(boolean value, boolean animate) {
        if (this.checked == value) {
            if (!animate) {
                setCheckedImmediate(value);
            }
            return;
        }
        this.checked = value;
        fireStateChanged();
        double target = value ? 1.0 : 0.0;
        if (!animate || theme().reducedMotion()) {
            cancelAnimation();
            knobProgress = target;
            repaint();
        } else {
            startAnimation(target);
        }
    }

    /** Sets state without animation (initial state, reduced motion, deterministic rendering). */
    public void setCheckedImmediate(boolean value) {
        boolean changed = this.checked != value;
        cancelAnimation();
        this.checked = value;
        this.knobProgress = value ? 1.0 : 0.0;
        if (changed) {
            fireStateChanged();
        }
        repaint();
    }

    public double knobProgress() {
        return knobProgress;
    }

    /** Directly positions the knob for deterministic rendering/tests; stops any animation. */
    public void setKnobProgress(double progress) {
        cancelAnimation();
        this.knobProgress = Math.max(0.0, Math.min(1.0, progress));
        repaint();
    }

    public boolean isAnimating() {
        return animationTimer != null && animationTimer.isRunning();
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
        getAccessibleContext().setAccessibleDescription(checked ? "On" : "Off");
    }

    private void cancelAnimation() {
        if (animationTimer != null) {
            animationTimer.stop();
            animationTimer = null;
        }
    }

    private void startAnimation(double target) {
        cancelAnimation();
        animationStart = knobProgress;
        animationTarget = target;
        double distance = Math.abs(target - animationStart);
        if (distance < 1e-4) {
            knobProgress = target;
            return;
        }
        animationDurationMs = Math.max(1, (int) Math.round(Motion.FAST_MS * distance));
        animationStartNanos = System.nanoTime();
        animationTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - animationStartNanos) / 1_000_000.0;
            double raw = elapsed / animationDurationMs;
            if (raw >= 1.0) {
                knobProgress = animationTarget;
                ((Timer) e.getSource()).stop();
                animationTimer = null;
            } else {
                knobProgress = animationStart + (animationTarget - animationStart) * Easing.ease(raw);
            }
            repaint();
        });
        animationTimer.setCoalesce(true);
        animationTimer.start();
    }

    @Override
    public Dimension getPreferredSize() {
        return new Dimension(TRACK_WIDTH + AetherPainter.CONTROL_CHROME * 2,
                TRACK_HEIGHT + AetherPainter.CONTROL_CHROME * 2);
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        if (!enabled) {
            hovered = false;
            mouseDown = false;
            cancelAnimation();
            knobProgress = checked ? 1.0 : 0.0;
        }
        setCursor(Cursor.getPredefinedCursor(enabled ? Cursor.HAND_CURSOR : Cursor.DEFAULT_CURSOR));
        repaint();
    }

    private double knobRadius(RadiusMode mode) {
        return switch (mode) {
            case DEFAULT -> 5.0;
            case SUBTLE -> Tokens.RADIUS_SUBTLE_MICRO;
            case NONE -> 0.0;
        };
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
        paintContent(g2, width, height, true);
        g2.dispose();
    }

    private void paintDisabledLayer(Graphics2D target, int width, int height) {
        BufferedImage layer = new BufferedImage(width, height, BufferedImage.TYPE_INT_ARGB);
        Graphics2D layerGraphics = layer.createGraphics();
        AetherPainter.enableQuality(layerGraphics);
        paintContent(layerGraphics, width, height, false);
        layerGraphics.dispose();
        Composite old = target.getComposite();
        target.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, (float) DISABLED_ALPHA));
        target.drawImage(layer, 0, 0, null);
        target.setComposite(old);
    }

    private void paintContent(Graphics2D g2, int width, int height, boolean enabled) {
        SurfaceStyle style = resolveSurfaceStyle();
        Palette palette = palette();
        ThemeMode mode = theme().themeMode();
        double progress = Math.max(0.0, Math.min(1.0, knobProgress));
        double radius = effectiveRadius(RadiusShape.MICRO);

        double trackX = (width - TRACK_WIDTH) / 2.0;
        double trackY = (height - TRACK_HEIGHT) / 2.0;
        RoundRectangle2D.Double track = AetherPainter.rounded(trackX, trackY, TRACK_WIDTH, TRACK_HEIGHT, radius);

        List<ShadowSpec> shadows = Tokens.shadows(mode);
        ShadowSpec shadow = shadows.get(0);
        if (hovered && enabled) {
            shadow = new ShadowSpec(shadow.x(), shadow.y() + 1, shadow.blur() + 2, shadow.spread(),
                    shadow.rgb(), Math.min(1.0, shadow.opacity() * 1.4));
        }
        AetherPainter.paintSoftShadow(g2, track, radius, shadow, theme());

        Color offColor = Tokens.trackInk(mode);
        Color onColor = style.translucent() ? Tokens.actionInk(mode) : palette.color(ColorRole.PRIMARY);
        Color trackColor = AetherColors.mix(offColor, onColor, progress);
        double offAlpha = style.translucent() ? style.trackOpacity() : Tokens.REDUCED_FILL_OPACITY;
        double onAlpha = style.translucent() ? style.actionOpacity() : Tokens.REDUCED_FILL_OPACITY;
        double trackAlpha = offAlpha + (onAlpha - offAlpha) * progress;

        Graphics2D fill = (Graphics2D) g2.create();
        AetherPainter.enableQuality(fill);
        fill.setColor(AetherColors.withAlpha(trackColor, trackAlpha));
        fill.fill(track);
        AetherPainter.paintHighlight(fill, track, theme());
        if (hovered && enabled) {
            fill.setClip(track);
            fill.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST), style.hoverOpacity()));
            fill.fill(track);
        }
        fill.dispose();

        double knobX = trackX + KNOB_PADDING + (TRACK_WIDTH - KNOB_PADDING * 2 - KNOB_SIZE) * progress;
        double knobY = trackY + KNOB_PADDING;
        RoundRectangle2D.Double knob = AetherPainter.rounded(knobX, knobY, KNOB_SIZE, KNOB_SIZE,
                knobRadius(effectiveRadiusMode()));
        ShadowSpec knobShadow = shadows.get(0);
        AetherPainter.paintSoftShadow(g2, knob, knobRadius(effectiveRadiusMode()),
                new ShadowSpec(knobShadow.x(), knobShadow.y(), knobShadow.blur(), knobShadow.spread(),
                        knobShadow.rgb(), Math.min(1.0, knobShadow.opacity() * 2.2)), theme());

        Color offKnob = palette.color(ColorRole.SURFACE);
        Color onKnob = palette.color(ColorRole.ON_PRIMARY);
        Color knobColor = AetherColors.mix(offKnob, onKnob, progress);
        Graphics2D knobFill = (Graphics2D) g2.create();
        AetherPainter.enableQuality(knobFill);
        knobFill.setColor(knobColor);
        knobFill.fill(knob);
        AetherPainter.paintHighlight(knobFill, knob, theme());
        knobFill.dispose();

        if (isFocusRingVisible()) {
            Color focusAccent = progress > 0.0
                    ? AetherPainter.focusHighlightColor(trackColor, palette.color(ColorRole.ON_PRIMARY))
                    : palette.color(ColorRole.PRIMARY);
            AetherPainter.paintFocusRing(g2, track, radius, focusAccent, theme());
        }
    }
}
