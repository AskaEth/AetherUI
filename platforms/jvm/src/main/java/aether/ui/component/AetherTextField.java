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
import aether.ui.token.Tokens;
import aether.ui.token.Typography;

import javax.swing.BorderFactory;
import javax.swing.JTextField;
import javax.swing.Timer;
import java.awt.AlphaComposite;
import java.awt.BorderLayout;
import java.awt.Color;
import java.awt.Composite;
import java.awt.Dimension;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.event.ActionEvent;
import java.awt.event.ActionListener;
import java.awt.event.FocusAdapter;
import java.awt.event.FocusEvent;
import java.awt.event.MouseAdapter;
import java.awt.event.MouseEvent;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;

/**
 * Single-line frosted input field wrapping a transparent {@link JTextField} for native
 * text editing and IME support. Supports placeholder, focus ring, invalid and disabled states.
 * Hover and focus emphasis animate with the shared fast duration and ease curve.
 */
public class AetherTextField extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** tokens.spacing[2] (12): horizontal text padding. */
    private static final int HORIZONTAL_PADDING = Tokens.SPACING[2];
    /** tokens.spacing[6] * 5 (48 × 5 = 240): default preferred field width. */
    private static final int PREFERRED_WIDTH = Tokens.SPACING[6] * 5;
    /** Existing control disabled opacity (buttons / switch). */
    private static final double DISABLED_ALPHA = 0.55;
    /** Hover emphasis step; focus reaches full emphasis 1.0. */
    private static final double HOVER_EMPHASIS = 0.5;
    /** Alpha of the text selection highlight over the field surface. */
    private static final double SELECTION_ALPHA = 0.28;

    private final JTextField field;
    private String placeholder;
    private boolean hovered;
    private boolean showFocusRing;
    private boolean invalid;
    private boolean fieldFocused;

    private double emphasis;
    private double emphasisStart;
    private double emphasisTarget;
    private long emphasisStartNanos;
    private int emphasisDurationMs;
    private Timer emphasisTimer;

    private final List<ActionListener> actionListeners = new CopyOnWriteArrayList<>();

    public AetherTextField(AetherTheme theme) {
        this(theme, "");
    }

    public AetherTextField(AetherTheme theme, String placeholder) {
        super(theme);
        this.placeholder = Objects.requireNonNullElse(placeholder, "");
        this.field = new JTextField();
        field.setOpaque(false);
        field.setFont(Typography.Role.CONTROL.font());
        field.setBorder(BorderFactory.createEmptyBorder(0,
                AetherPainter.CONTROL_CHROME + HORIZONTAL_PADDING, 0,
                AetherPainter.CONTROL_CHROME + HORIZONTAL_PADDING));
        setLayout(new BorderLayout());
        setFocusable(false);
        add(field, BorderLayout.CENTER);
        field.addActionListener(e -> fireActionPerformed());
        installListeners();
        applyFieldTheme();
        updateAccessibleName();
    }

    private void installListeners() {
        MouseAdapter hover = new MouseAdapter() {
            @Override
            public void mouseEntered(MouseEvent e) {
                if (!isEnabled()) return;
                hovered = true;
                updateEmphasisTarget();
                repaint();
            }

            @Override
            public void mouseExited(MouseEvent e) {
                hovered = false;
                updateEmphasisTarget();
                repaint();
            }
        };
        addMouseListener(hover);
        field.addMouseListener(hover);
        field.addFocusListener(new FocusAdapter() {
            @Override
            public void focusGained(FocusEvent e) {
                fieldFocused = true;
                updateEmphasisTarget();
                repaint();
            }

            @Override
            public void focusLost(FocusEvent e) {
                fieldFocused = false;
                updateEmphasisTarget();
                repaint();
            }
        });
    }

    private void applyFieldTheme() {
        AetherTheme theme = theme();
        field.setFont(Typography.Role.CONTROL.font());
        field.setForeground(theme.color(ColorRole.TEXT));
        field.setCaretColor(theme.color(ColorRole.PRIMARY));
        field.setSelectionColor(AetherColors.withAlpha(theme.color(ColorRole.PRIMARY), SELECTION_ALPHA));
        field.setSelectedTextColor(theme.color(ColorRole.ON_PRIMARY));
        field.setDisabledTextColor(AetherColors.withAlpha(theme.color(ColorRole.MUTED), DISABLED_ALPHA));
    }

    private void updateAccessibleName() {
        String name = placeholder.isEmpty() ? "Text field" : placeholder;
        getAccessibleContext().setAccessibleName(name);
        field.getAccessibleContext().setAccessibleName(name);
        getAccessibleContext().setAccessibleDescription("Aether text field");
    }

    public String text() {
        return field.getText();
    }

    public void setText(String text) {
        field.setText(Objects.requireNonNullElse(text, ""));
        repaint();
    }

    public String placeholder() {
        return placeholder;
    }

    public void setPlaceholder(String placeholder) {
        this.placeholder = Objects.requireNonNullElse(placeholder, "");
        updateAccessibleName();
        repaint();
    }

    public boolean isInvalid() {
        return invalid;
    }

    public void setInvalid(boolean invalid) {
        this.invalid = invalid;
        repaint();
    }

    public boolean isEditable() {
        return field.isEditable();
    }

    public void setEditable(boolean editable) {
        field.setEditable(editable);
        repaint();
    }

    /** Exposes the inner field for document listeners and host-level binding. */
    public JTextField textField() {
        return field;
    }

    /** Explicit focus ring for rendering/tests; inner field focus also shows the ring. */
    public void setShowFocusRing(boolean show) {
        this.showFocusRing = show;
        updateEmphasisTarget();
        repaint();
    }

    public boolean isFocusRingVisible() {
        return showFocusRing || fieldFocused;
    }

    public double emphasisProgress() {
        return emphasis;
    }

    /** Directly sets hover/focus emphasis for deterministic rendering/tests. */
    public void setEmphasisProgress(double progress) {
        cancelEmphasisTimer();
        this.emphasis = clamp01(progress);
        repaint();
    }

    public boolean isAnimating() {
        return emphasisTimer != null && emphasisTimer.isRunning();
    }

    public void addActionListener(ActionListener listener) {
        actionListeners.add(Objects.requireNonNull(listener, "listener"));
    }

    public void removeActionListener(ActionListener listener) {
        actionListeners.remove(listener);
    }

    public void fireActionPerformed() {
        ActionEvent event = new ActionEvent(this, ActionEvent.ACTION_PERFORMED, field.getText());
        for (ActionListener listener : actionListeners) {
            listener.actionPerformed(event);
        }
    }

    private void updateEmphasisTarget() {
        double target = isFocusRingVisible() ? 1.0 : (hovered ? HOVER_EMPHASIS : 0.0);
        if (!isEnabled()) {
            target = 0.0;
        }
        animateEmphasis(target);
    }

    private void cancelEmphasisTimer() {
        if (emphasisTimer != null) {
            emphasisTimer.stop();
            emphasisTimer = null;
        }
    }

    private void animateEmphasis(double target) {
        double clamped = clamp01(target);
        if (Math.abs(emphasis - clamped) < 1e-4) {
            emphasis = clamped;
            cancelEmphasisTimer();
            repaint();
            return;
        }
        cancelEmphasisTimer();
        if (theme().reducedMotion()) {
            emphasis = clamped;
            repaint();
            return;
        }
        emphasisStart = emphasis;
        emphasisTarget = clamped;
        double distance = Math.abs(emphasisTarget - emphasisStart);
        emphasisDurationMs = Math.max(1, (int) Math.round(Motion.FAST_MS * distance));
        emphasisStartNanos = System.nanoTime();
        emphasisTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - emphasisStartNanos) / 1_000_000.0;
            double raw = elapsed / emphasisDurationMs;
            if (raw >= 1.0) {
                emphasis = emphasisTarget;
                ((Timer) e.getSource()).stop();
                emphasisTimer = null;
            } else {
                emphasis = emphasisStart + (emphasisTarget - emphasisStart) * Easing.ease(raw);
            }
            repaint();
        });
        emphasisTimer.setCoalesce(true);
        emphasisTimer.start();
    }

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        applyFieldTheme();
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        field.setEnabled(enabled);
        if (!enabled) {
            hovered = false;
            fieldFocused = false;
            cancelEmphasisTimer();
            emphasis = 0.0;
        }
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
        double radius = effectiveRadius(RadiusShape.CONTROL);
        RoundRectangle2D.Double shape = AetherPainter.insetRounded(
                new Rectangle2D.Double(0, 0, width, height), AetherPainter.CONTROL_CHROME, radius);

        boolean focusVisible = isFocusRingVisible();
        Color accent = invalid ? palette.color(ColorRole.DANGER) : palette.color(ColorRole.ACCENT);

        ShadowSpec directional = Tokens.shadowDirectional(theme().themeMode());
        if (hovered && emphasis > 0.0) {
            directional = new ShadowSpec(directional.x(), directional.y(),
                    directional.blur() + emphasis, directional.spread(), directional.rgb(),
                    Math.min(1.0, directional.opacity() * (1.0 + 0.25 * emphasis)));
        }
        if (focusVisible) {
            directional = new ShadowSpec(directional.x(), directional.y() + 1,
                    directional.blur() + 2, directional.spread(), directional.rgb(),
                    Math.min(1.0, directional.opacity() * 1.25));
        }
        AetherPainter.paintSoftShadow(g2, shape, radius, directional, theme());
        if (focusVisible) {
            AetherPainter.paintFocusShadow(g2, shape, radius, accent);
        }

        Color base;
        Color tint;
        Color pair;
        if (invalid) {
            base = palette.color(ColorRole.DANGER_SOFT);
            tint = base;
            pair = base;
        } else {
            base = palette.color(ColorRole.SURFACE);
            tint = palette.color(ColorRole.MIST);
            pair = palette.color(ColorRole.PEACH);
        }
        AetherPainter.paintGlassSurface(g2, shape, theme(), style, base, tint, pair, style.fillOpacity(), true);

        if (hovered && emphasis > 0.0) {
            Graphics2D overlay = (Graphics2D) g2.create();
            AetherPainter.enableQuality(overlay);
            overlay.clip(shape);
            overlay.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST),
                    style.hoverOpacity() * emphasis));
            overlay.fill(shape);
            overlay.dispose();
        }

        if (field.getText().isEmpty() && !placeholder.isEmpty()) {
            AetherPainter.drawTextLeft(g2, placeholder, Typography.Role.CONTROL.font(),
                    palette.color(ColorRole.MUTED), shape.getX() + HORIZONTAL_PADDING,
                    shape.getBounds2D(), true);
        }

        if (focusVisible) {
            AetherPainter.paintFocusRing(g2, shape, radius, accent);
        }
    }

    private static double clamp01(double value) {
        return Math.max(0.0, Math.min(1.0, value));
    }
}
