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
import javax.swing.InputMap;
import javax.swing.JComponent;
import javax.swing.KeyStroke;
import javax.swing.Timer;
import javax.swing.event.ChangeEvent;
import javax.swing.event.ChangeListener;
import java.awt.AlphaComposite;
import java.awt.BasicStroke;
import java.awt.Color;
import java.awt.Composite;
import java.awt.Cursor;
import java.awt.Dimension;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.event.ActionEvent;
import java.awt.event.FocusAdapter;
import java.awt.event.FocusEvent;
import java.awt.event.KeyEvent;
import java.awt.event.MouseAdapter;
import java.awt.event.MouseEvent;
import java.awt.geom.Path2D;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;

/**
 * Native-painted checkbox with optional label, indeterminate state and fast ease transition
 * for the check mark. Follows the same surface/radius overrides and disabled/focus feedback
 * as the other Aether controls; no border and no inner shadow.
 */
public class AetherCheckbox extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** Web .ae-check 20 × 20 px box. */
    public static final int BOX_SIZE = 20;
    /** tokens.spacing[1] (8): gap between box and label. */
    private static final int LABEL_GAP = Tokens.SPACING[1];
    /** Web .ae-check check stroke reference. */
    private static final float CHECK_STROKE = 2.2f;
    /** Web .ae-check indeterminate dash width 10 px. */
    private static final double INDETERMINATE_WIDTH = 10.0;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;

    private final String label;
    private boolean checked;
    private boolean indeterminate;
    private double checkProgress;

    private boolean hovered;
    private boolean mouseDown;
    private boolean keyboardFocus;
    private boolean showFocusRing;

    private double animationStart;
    private double animationTarget;
    private long animationStartNanos;
    private int animationDurationMs;
    private Timer animationTimer;

    private final List<ChangeListener> changeListeners = new CopyOnWriteArrayList<>();

    public AetherCheckbox(AetherTheme theme) {
        this(theme, "", false);
    }

    public AetherCheckbox(AetherTheme theme, String label) {
        this(theme, label, false);
    }

    public AetherCheckbox(AetherTheme theme, String label, boolean initiallyChecked) {
        super(theme);
        this.label = Objects.requireNonNullElse(label, "");
        this.checked = initiallyChecked;
        this.checkProgress = initiallyChecked ? 1.0 : 0.0;
        setFocusable(true);
        setCursor(Cursor.getPredefinedCursor(Cursor.HAND_CURSOR));
        updateAccessible();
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
                if (AetherCheckbox.this.isEnabled()) {
                    toggle();
                }
            }
        });
    }

    public boolean isChecked() {
        return checked;
    }

    public boolean isIndeterminate() {
        return indeterminate;
    }

    public void toggle() {
        if (indeterminate) {
            setIndeterminate(false);
            setChecked(true);
        } else {
            setChecked(!checked);
        }
    }

    /** Changes state immediately and fires listeners; animates unless reduced motion is active. */
    public void setChecked(boolean value) {
        setChecked(value, true);
    }

    public void setChecked(boolean value, boolean animate) {
        if (this.checked == value && !indeterminate) {
            if (!animate) {
                setCheckedImmediate(value);
            }
            return;
        }
        this.indeterminate = false;
        this.checked = value;
        animateProgress(value ? 1.0 : 0.0, animate);
        fireStateChanged();
    }

    /** Sets state without animation (initial state, reduced motion, deterministic rendering). */
    public void setCheckedImmediate(boolean value) {
        boolean changed = this.checked != value || indeterminate;
        cancelAnimation();
        this.checked = value;
        this.indeterminate = false;
        this.checkProgress = value ? 1.0 : 0.0;
        if (changed) {
            fireStateChanged();
        }
        repaint();
    }

    public void setIndeterminate(boolean value) {
        if (this.indeterminate == value) {
            return;
        }
        cancelAnimation();
        this.indeterminate = value;
        if (value) {
            this.checked = false;
            this.checkProgress = 1.0;
        } else {
            this.checkProgress = checked ? 1.0 : 0.0;
        }
        fireStateChanged();
        repaint();
    }

    public double checkProgress() {
        return checkProgress;
    }

    /** Directly positions the check mark for deterministic rendering/tests. */
    public void setCheckProgress(double progress) {
        cancelAnimation();
        this.checkProgress = Math.max(0.0, Math.min(1.0, progress));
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
        updateAccessible();
    }

    private void updateAccessible() {
        String name = label.isEmpty() ? "Checkbox" : label;
        getAccessibleContext().setAccessibleName(name);
        getAccessibleContext().setAccessibleDescription(indeterminate ? "Indeterminate"
                : (checked ? "Checked" : "Unchecked"));
    }

    private void cancelAnimation() {
        if (animationTimer != null) {
            animationTimer.stop();
            animationTimer = null;
        }
    }

    private void animateProgress(double target, boolean animate) {
        cancelAnimation();
        if (!animate || theme().reducedMotion()) {
            checkProgress = target;
            repaint();
            return;
        }
        animationStart = checkProgress;
        animationTarget = target;
        double distance = Math.abs(target - animationStart);
        if (distance < 1e-4) {
            checkProgress = target;
            repaint();
            return;
        }
        animationDurationMs = Math.max(1, (int) Math.round(Motion.FAST_MS * distance));
        animationStartNanos = System.nanoTime();
        animationTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - animationStartNanos) / 1_000_000.0;
            double raw = elapsed / animationDurationMs;
            if (raw >= 1.0) {
                checkProgress = animationTarget;
                ((Timer) e.getSource()).stop();
                animationTimer = null;
            } else {
                checkProgress = animationStart + (animationTarget - animationStart) * Easing.ease(raw);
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
            hovered = false;
            mouseDown = false;
            cancelAnimation();
            checkProgress = indeterminate || checked ? 1.0 : 0.0;
        }
        setCursor(Cursor.getPredefinedCursor(enabled ? Cursor.HAND_CURSOR : Cursor.DEFAULT_CURSOR));
        repaint();
    }

    @Override
    public Dimension getPreferredSize() {
        FontMetrics fm = getFontMetrics(Typography.Role.CONTROL.font());
        int labelWidth = label.isEmpty() ? 0 : LABEL_GAP + fm.stringWidth(label);
        int width = AetherPainter.CONTROL_CHROME * 2 + BOX_SIZE + labelWidth;
        int height = Math.max(BOX_SIZE, Typography.Role.CONTROL.lineHeight())
                + AetherPainter.CONTROL_CHROME * 2;
        return new Dimension(Math.max(width, BOX_SIZE + AetherPainter.CONTROL_CHROME * 2), height);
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
        double radius = effectiveRadius(RadiusShape.MICRO);
        double progress = Math.max(0.0, Math.min(1.0, checkProgress));
        double boxX = AetherPainter.CONTROL_CHROME;
        double boxY = (height - BOX_SIZE) / 2.0;
        RoundRectangle2D.Double box = AetherPainter.rounded(boxX, boxY, BOX_SIZE, BOX_SIZE, radius);

        boolean focusVisible = isFocusRingVisible();
        Color accent = palette.color(ColorRole.PRIMARY);

        ShadowSpec shadow = Tokens.shadows(mode).get(0);
        if (hovered) {
            shadow = new ShadowSpec(shadow.x(), shadow.y() + 1, shadow.blur() + 2, shadow.spread(),
                    shadow.rgb(), Math.min(1.0, shadow.opacity() * 1.4));
        }
        AetherPainter.paintSoftShadow(g2, box, radius, shadow, theme());

        Color offColor = Tokens.trackInk(mode);
        Color onColor = style.translucent() ? Tokens.actionInk(mode) : palette.color(ColorRole.PRIMARY);
        Color fillColor = AetherColors.mix(offColor, onColor, progress);
        double offAlpha = style.translucent() ? style.trackOpacity() : Tokens.REDUCED_FILL_OPACITY;
        double onAlpha = style.translucent() ? style.actionOpacity() : Tokens.REDUCED_FILL_OPACITY;
        double fillAlpha = offAlpha + (onAlpha - offAlpha) * progress;

        Graphics2D boxGraphics = (Graphics2D) g2.create();
        AetherPainter.enableQuality(boxGraphics);
        boxGraphics.setColor(AetherColors.withAlpha(fillColor, fillAlpha));
        boxGraphics.fill(box);
        AetherPainter.paintHighlight(boxGraphics, box, theme());
        if (hovered) {
            boxGraphics.clip(box);
            boxGraphics.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST), style.hoverOpacity()));
            boxGraphics.fill(box);
        }
        boxGraphics.dispose();

        Color markColor = palette.color(ColorRole.ON_PRIMARY);
        double centerX = box.getCenterX();
        double centerY = box.getCenterY();
        if (indeterminate) {
            Graphics2D mark = (Graphics2D) g2.create();
            AetherPainter.enableQuality(mark);
            mark.setColor(markColor);
            mark.setStroke(new BasicStroke(CHECK_STROKE, BasicStroke.CAP_ROUND, BasicStroke.JOIN_ROUND));
            mark.draw(new java.awt.geom.Line2D.Double(
                    centerX - INDETERMINATE_WIDTH / 2.0, centerY,
                    centerX + INDETERMINATE_WIDTH / 2.0, centerY));
            mark.dispose();
        } else if (progress > 0.001) {
            Graphics2D mark = (Graphics2D) g2.create();
            AetherPainter.enableQuality(mark);
            Composite old = mark.getComposite();
            mark.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER,
                    (float) Math.max(0.0, Math.min(1.0, progress))));
            double half = BOX_SIZE / 2.0;
            Path2D.Double path = new Path2D.Double();
            path.moveTo(centerX + (-0.30 * half) * progress, centerY + (0.02 * half) * progress);
            path.lineTo(centerX + (-0.07 * half) * progress, centerY + (0.25 * half) * progress);
            path.lineTo(centerX + (0.33 * half) * progress, centerY + (-0.24 * half) * progress);
            mark.setColor(markColor);
            mark.setStroke(new BasicStroke(CHECK_STROKE, BasicStroke.CAP_ROUND, BasicStroke.JOIN_ROUND));
            mark.draw(path);
            mark.setComposite(old);
            mark.dispose();
        }

        if (!label.isEmpty()) {
            AetherPainter.drawTextLeft(g2, label, Typography.Role.CONTROL.font(),
                    palette.color(ColorRole.TEXT), boxX + BOX_SIZE + LABEL_GAP,
                    new Rectangle2D.Double(0, 0, width, height), true);
        }

        if (focusVisible) {
            Color focusAccent = progress > 0.0
                    ? AetherPainter.focusHighlightColor(fillColor, palette.color(ColorRole.ON_PRIMARY))
                    : accent;
            AetherPainter.paintFocusRing(g2, box, radius, focusAccent, theme());
        }
    }
}
