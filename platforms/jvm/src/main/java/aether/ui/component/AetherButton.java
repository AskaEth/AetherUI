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
import aether.ui.token.Typography;

import javax.swing.AbstractAction;
import javax.swing.ActionMap;
import javax.swing.JComponent;
import javax.swing.InputMap;
import javax.swing.KeyStroke;
import javax.swing.Timer;
import java.awt.AlphaComposite;
import java.awt.Color;
import java.awt.Composite;
import java.awt.Cursor;
import java.awt.Dimension;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.event.ActionEvent;
import java.awt.event.ActionListener;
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
 * Native-painted Aether button with primary / secondary / danger variants and
 * default, hover, pressed, focused and disabled states. Uses a directional soft shadow,
 * a 0.98 press scale with release easing and a primary bottom-left L focus highlight.
 */
public class AetherButton extends AetherComponent {
    private static final long serialVersionUID = 1L;
    public enum Variant {
        PRIMARY,
        SECONDARY,
        DANGER
    }

    private static final double DISABLED_ALPHA = 0.55;

    private String text;
    private Variant variant;
    private final List<ActionListener> actionListeners = new CopyOnWriteArrayList<>();

    private boolean hovered;
    private boolean pressed;
    private boolean mouseDown;
    private boolean keyboardFocus;
    private boolean showFocusRing;
    private double pressScale = 1.0;
    private Timer releaseTimer;

    public AetherButton(AetherTheme theme, String text, Variant variant) {
        super(theme);
        this.text = Objects.requireNonNullElse(text, "");
        this.variant = Objects.requireNonNull(variant, "variant");
        setFocusable(true);
        setCursor(Cursor.getPredefinedCursor(Cursor.HAND_CURSOR));
        getAccessibleContext().setAccessibleName(this.text);
        getAccessibleContext().setAccessibleDescription("Aether " + variant.name().toLowerCase() + " button");
        installListeners();
    }

    public AetherButton(AetherTheme theme, String text) {
        this(theme, text, Variant.SECONDARY);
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
                    pressed = false;
                }
                repaint();
            }

            @Override
            public void mousePressed(MouseEvent e) {
                if (!isEnabled() || e.getButton() != MouseEvent.BUTTON1) {
                    return;
                }
                mouseDown = true;
                keyboardFocus = false;
                pressed = true;
                pressScale = Motion.pressScale(theme().reducedMotion());
                cancelReleaseTimer();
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
                boolean inside = contains(e.getPoint());
                if (pressed || wasDown) {
                    pressed = false;
                    startReleaseAnimation();
                }
                if (wasDown && inside && isEnabled()) {
                    fireActionPerformed();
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
        inputMap.put(KeyStroke.getKeyStroke(KeyEvent.VK_SPACE, 0, false), "aether-press");
        inputMap.put(KeyStroke.getKeyStroke(KeyEvent.VK_SPACE, 0, true), "aether-release");
        inputMap.put(KeyStroke.getKeyStroke(KeyEvent.VK_ENTER, 0, false), "aether-press");
        inputMap.put(KeyStroke.getKeyStroke(KeyEvent.VK_ENTER, 0, true), "aether-release");

        actionMap.put("aether-press", new AbstractAction() {
            @Override
            public void actionPerformed(ActionEvent e) {
                if (!isEnabled()) return;
                pressed = true;
                pressScale = Motion.pressScale(theme().reducedMotion());
                repaint();
            }
        });
        actionMap.put("aether-release", new AbstractAction() {
            @Override
            public void actionPerformed(ActionEvent e) {
                if (!isEnabled()) return;
                boolean fire = pressed;
                pressed = false;
                startReleaseAnimation();
                if (fire) {
                    fireActionPerformed();
                }
                repaint();
            }
        });
    }

    public String text() {
        return text;
    }

    public void setText(String text) {
        this.text = Objects.requireNonNullElse(text, "");
        getAccessibleContext().setAccessibleName(this.text);
        revalidate();
        repaint();
    }

    public Variant variant() {
        return variant;
    }

    public void setVariant(Variant variant) {
        this.variant = Objects.requireNonNull(variant, "variant");
        getAccessibleContext().setAccessibleDescription("Aether " + variant.name().toLowerCase() + " button");
        repaint();
    }

    /** Explicit focus highlight for rendering/tests; keyboard focus also shows the highlight. */
    public void setShowFocusRing(boolean show) {
        this.showFocusRing = show;
        repaint();
    }

    public boolean isFocusRingVisible() {
        return showFocusRing || keyboardFocus;
    }

    public boolean isHovered() {
        return hovered;
    }

    public boolean isPressed() {
        return pressed;
    }

    public double pressScale() {
        return pressScale;
    }

    public void addActionListener(ActionListener listener) {
        actionListeners.add(Objects.requireNonNull(listener, "listener"));
    }

    public void removeActionListener(ActionListener listener) {
        actionListeners.remove(listener);
    }

    public void fireActionPerformed() {
        ActionEvent event = new ActionEvent(this, ActionEvent.ACTION_PERFORMED, text);
        for (ActionListener listener : actionListeners) {
            listener.actionPerformed(event);
        }
    }

    /** Programmatic activation with the same press feedback as a click. */
    public void doClick() {
        if (!isEnabled()) {
            return;
        }
        pressed = true;
        pressScale = Motion.pressScale(theme().reducedMotion());
        repaint();
        fireActionPerformed();
        int hold = Motion.pressDurationMs(theme().reducedMotion());
        if (hold <= 0) {
            pressed = false;
            pressScale = 1.0;
            repaint();
        } else {
            Timer timer = new Timer(hold, e -> {
                pressed = false;
                startReleaseAnimation();
                repaint();
            });
            timer.setRepeats(false);
            timer.start();
        }
    }

    private void cancelReleaseTimer() {
        if (releaseTimer != null) {
            releaseTimer.stop();
            releaseTimer = null;
        }
    }

    private void startReleaseAnimation() {
        cancelReleaseTimer();
        if (theme().reducedMotion()) {
            pressScale = 1.0;
            repaint();
            return;
        }
        if (pressScale == 1.0) {
            return;
        }
        double from = pressScale;
        long start = System.nanoTime();
        int duration = Motion.slowMs(false);
        releaseTimer = new Timer(16, e -> {
            double t = (System.nanoTime() - start) / 1_000_000.0 / duration;
            if (t >= 1.0) {
                pressScale = 1.0;
                ((Timer) e.getSource()).stop();
                releaseTimer = null;
            } else {
                pressScale = from + (1.0 - from) * Easing.releaseEase(t);
            }
            repaint();
        });
        releaseTimer.setCoalesce(true);
        releaseTimer.start();
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        if (!enabled) {
            hovered = false;
            pressed = false;
            mouseDown = false;
            cancelReleaseTimer();
            pressScale = 1.0;
        }
        setCursor(Cursor.getPredefinedCursor(enabled ? Cursor.HAND_CURSOR : Cursor.DEFAULT_CURSOR));
        repaint();
    }

    @Override
    public Dimension getPreferredSize() {
        FontMetrics fm = getFontMetrics(Typography.Role.CONTROL.font());
        int textWidth = fm.stringWidth(text);
        int width = Math.max(72, textWidth + 32 + AetherPainter.CONTROL_CHROME * 2);
        int height = theme().density().controlHeight() + AetherPainter.CONTROL_CHROME * 2;
        return new Dimension(width, height);
    }

    private static RoundRectangle2D.Double scaleAroundCenter(RoundRectangle2D.Double rect, double scale) {
        if (scale == 1.0) {
            return rect;
        }
        double cx = rect.getCenterX();
        double cy = rect.getCenterY();
        double w = rect.getWidth() * scale;
        double h = rect.getHeight() * scale;
        return new RoundRectangle2D.Double(cx - w / 2.0, cy - h / 2.0, w, h,
                rect.getArcWidth() * scale, rect.getArcHeight() * scale);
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
        double radius = effectiveRadius(RadiusShape.CONTROL);
        RoundRectangle2D.Double baseRect = AetherPainter.insetRounded(
                new Rectangle2D.Double(0, 0, width, height), AetherPainter.CONTROL_CHROME, radius);
        RoundRectangle2D.Double shape = scaleAroundCenter(baseRect, pressScale);

        boolean focusVisible = isFocusRingVisible();
        Color accent = palette.color(ColorRole.PRIMARY);
        Color focusAccent = accent;

        ShadowSpec directional = Tokens.shadowDirectional(mode);
        if (pressed) {
            directional = new ShadowSpec(directional.x(), directional.y() * 0.55, directional.blur() * 0.75,
                    directional.spread(), directional.rgb(), directional.opacity() * 0.8);
        } else if (hovered && enabled) {
            directional = new ShadowSpec(directional.x() + 1, directional.y() + 1, directional.blur() + 2,
                    directional.spread(), directional.rgb(), Math.min(1.0, directional.opacity() * 1.15));
        }
        AetherPainter.paintSoftShadow(g2, shape, radius, directional, theme());

        Color base;
        Color textColor;
        Color tint;
        Color pair;
        double fillOpacity;
        switch (variant) {
            case PRIMARY -> {
                base = palette.color(ColorRole.PRIMARY);
                textColor = palette.color(ColorRole.ON_PRIMARY);
                float hoverMix = mode == ThemeMode.DARK ? 0.06f : 0.08f;
                if (pressed) {
                    base = AetherColors.mix(base, Color.BLACK, 0.06);
                } else if (hovered && enabled) {
                    base = AetherColors.mix(base, Color.WHITE, hoverMix);
                }
                tint = base;
                pair = base;
                fillOpacity = style.actionOpacity();
                focusAccent = AetherPainter.focusHighlightColor(base, textColor);
            }
            case DANGER -> {
                base = palette.color(ColorRole.DANGER);
                textColor = palette.color(ColorRole.ON_DANGER);
                float hoverMix = mode == ThemeMode.DARK ? 0.06f : 0.08f;
                if (pressed) {
                    base = AetherColors.mix(base, Color.BLACK, 0.06);
                } else if (hovered && enabled) {
                    base = AetherColors.mix(base, Color.WHITE, hoverMix);
                }
                tint = base;
                pair = base;
                fillOpacity = style.actionOpacity();
                focusAccent = AetherPainter.focusHighlightColor(base, textColor);
            }
            default -> {
                base = palette.color(ColorRole.SURFACE);
                textColor = palette.color(ColorRole.TEXT);
                tint = palette.color(ColorRole.MIST);
                pair = palette.color(ColorRole.PEACH);
                fillOpacity = style.fillOpacity();
            }
        }

        AetherPainter.paintGlassSurface(g2, shape, theme(), style, base, tint, pair, fillOpacity, true);

        if (variant == Variant.SECONDARY && enabled && (hovered || pressed)) {
            Graphics2D overlay = (Graphics2D) g2.create();
            AetherPainter.enableQuality(overlay);
            overlay.clip(shape);
            double alpha = pressed ? style.pressedOverlayOpacity() : style.hoverOpacity();
            overlay.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST), alpha));
            overlay.fill(shape);
            overlay.dispose();
        }

        AetherPainter.drawCenteredText(g2, text, Typography.Role.CONTROL.font(), textColor, shape);

        if (focusVisible) {
            AetherPainter.paintFocusRing(g2, shape, radius, focusAccent, theme());
        }
    }
}
