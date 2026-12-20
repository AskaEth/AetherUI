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
import javax.swing.JButton;
import javax.swing.JComponent;
import javax.swing.JScrollBar;
import javax.swing.JScrollPane;
import javax.swing.JTextArea;
import javax.swing.Timer;
import javax.swing.plaf.basic.BasicScrollBarUI;
import java.awt.AlphaComposite;
import java.awt.BorderLayout;
import java.awt.Color;
import java.awt.Composite;
import java.awt.Dimension;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.Rectangle;
import java.awt.event.FocusAdapter;
import java.awt.event.FocusEvent;
import java.awt.event.MouseAdapter;
import java.awt.event.MouseEvent;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.Objects;

/**
 * Multi-line frosted text area wrapping a transparent {@link JTextArea} inside a
 * transparent scroll pane, preserving native editing, IME and scrolling. Supports
 * placeholder, focus ring, invalid and disabled states; hover and focus emphasis
 * animate with the shared fast duration and ease curve. Follows the token radius
 * control bucket (rounded rectangle, not pill) and local surface/radius overrides.
 */
public class AetherTextArea extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** tokens.spacing[2] (12): horizontal text padding (Web .ae-input padding 13px rounded to token). */
    private static final int HORIZONTAL_PADDING = Tokens.SPACING[2];
    /** tokens.spacing[2] (12): vertical text padding (Web .ae-textarea padding-block 10px). */
    private static final int VERTICAL_PADDING = Tokens.SPACING[2];
    /** tokens.spacing[6] * 5 (48 × 5 = 240): default preferred width. */
    private static final int PREFERRED_WIDTH = Tokens.SPACING[6] * 5;
    /** Web .ae-textarea min-height: control height × 2.5. */
    private static final double MIN_HEIGHT_FACTOR = 2.5;
    /** tokens.spacing[1] (8): minimal scrollbar thickness. */
    private static final int SCROLLBAR_WIDTH = Tokens.SPACING[1];
    /** tokens.spacing[0] (4): scrollbar thumb inset. */
    private static final int SCROLLBAR_THUMB_INSET = Tokens.SPACING[0];
    /** Scrollbar thumb alpha over the muted role. */
    private static final double SCROLLBAR_THUMB_ALPHA = 0.45;
    /** Default visible rows before scrolling. */
    private static final int DEFAULT_ROWS = 3;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;
    /** Hover emphasis step; focus reaches full emphasis 1.0. */
    private static final double HOVER_EMPHASIS = 0.5;
    /** Alpha of the text selection highlight over the field surface. */
    private static final double SELECTION_ALPHA = 0.28;

    private final JTextArea area;
    private final JScrollPane scrollPane;
    private String placeholder;
    private boolean hovered;
    private boolean showFocusRing;
    private boolean invalid;
    private boolean areaFocused;
    private int rows = DEFAULT_ROWS;

    private double emphasis;
    private double emphasisStart;
    private double emphasisTarget;
    private long emphasisStartNanos;
    private int emphasisDurationMs;
    private Timer emphasisTimer;

    public AetherTextArea(AetherTheme theme) {
        this(theme, "");
    }

    public AetherTextArea(AetherTheme theme, String placeholder) {
        super(theme);
        this.placeholder = Objects.requireNonNullElse(placeholder, "");
        this.area = new JTextArea();
        area.setOpaque(false);
        area.setLineWrap(true);
        area.setWrapStyleWord(true);
        area.setFont(Typography.Role.CONTROL.font());
        area.setBorder(BorderFactory.createEmptyBorder(
                AetherPainter.CONTROL_CHROME + VERTICAL_PADDING,
                AetherPainter.CONTROL_CHROME + HORIZONTAL_PADDING,
                AetherPainter.CONTROL_CHROME + VERTICAL_PADDING,
                AetherPainter.CONTROL_CHROME + HORIZONTAL_PADDING));
        this.scrollPane = new JScrollPane(area,
                JScrollPane.VERTICAL_SCROLLBAR_AS_NEEDED,
                JScrollPane.HORIZONTAL_SCROLLBAR_NEVER);
        scrollPane.setOpaque(false);
        scrollPane.getViewport().setOpaque(false);
        scrollPane.setBorder(BorderFactory.createEmptyBorder());
        scrollPane.setViewportBorder(null);
        JScrollBar vertical = scrollPane.getVerticalScrollBar();
        vertical.setOpaque(false);
        vertical.setBorder(BorderFactory.createEmptyBorder());
        vertical.setUnitIncrement(Typography.Role.CONTROL.lineHeight());
        vertical.setPreferredSize(new Dimension(SCROLLBAR_WIDTH, 0));
        vertical.setUI(new AetherScrollBarUI());
        setLayout(new BorderLayout());
        setFocusable(false);
        add(scrollPane, BorderLayout.CENTER);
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
        area.addMouseListener(hover);
        scrollPane.addMouseListener(hover);
        scrollPane.getViewport().addMouseListener(hover);
        area.addFocusListener(new FocusAdapter() {
            @Override
            public void focusGained(FocusEvent e) {
                areaFocused = true;
                updateEmphasisTarget();
                repaint();
            }

            @Override
            public void focusLost(FocusEvent e) {
                areaFocused = false;
                updateEmphasisTarget();
                repaint();
            }
        });
    }

    private void applyFieldTheme() {
        AetherTheme theme = theme();
        area.setFont(Typography.Role.CONTROL.font());
        area.setForeground(theme.color(ColorRole.TEXT));
        area.setCaretColor(theme.color(ColorRole.PRIMARY));
        area.setSelectionColor(AetherColors.withAlpha(theme.color(ColorRole.PRIMARY), SELECTION_ALPHA));
        area.setSelectedTextColor(theme.color(ColorRole.ON_PRIMARY));
        area.setDisabledTextColor(AetherColors.withAlpha(theme.color(ColorRole.MUTED), DISABLED_ALPHA));
        scrollPane.getVerticalScrollBar().repaint();
    }

    private void updateAccessibleName() {
        String name = placeholder.isEmpty() ? "Text area" : placeholder;
        getAccessibleContext().setAccessibleName(name);
        area.getAccessibleContext().setAccessibleName(name);
        getAccessibleContext().setAccessibleDescription("Aether text area");
    }

    public String text() {
        return area.getText();
    }

    public void setText(String text) {
        area.setText(Objects.requireNonNullElse(text, ""));
        area.setCaretPosition(area.getText().length());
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
        return area.isEditable();
    }

    public void setEditable(boolean editable) {
        area.setEditable(editable);
        repaint();
    }

    public int rows() {
        return rows;
    }

    /** Preferred visible rows; the control still scrolls once content overflows. */
    public void setRows(int rows) {
        this.rows = Math.max(1, rows);
        revalidate();
        repaint();
    }

    /** Exposes the inner text area for document listeners and host-level binding. */
    public JTextArea textArea() {
        return area;
    }

    /** Exposes the transparent scroll pane hosting the text area. */
    public JScrollPane scrollPane() {
        return scrollPane;
    }

    /** Explicit focus ring for rendering/tests; inner text area focus also shows the ring. */
    public void setShowFocusRing(boolean show) {
        this.showFocusRing = show;
        updateEmphasisTarget();
        repaint();
    }

    public boolean isFocusRingVisible() {
        return showFocusRing || areaFocused;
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
        area.setEnabled(enabled);
        scrollPane.setEnabled(enabled);
        scrollPane.getVerticalScrollBar().setEnabled(enabled);
        if (!enabled) {
            hovered = false;
            areaFocused = false;
            cancelEmphasisTimer();
            emphasis = 0.0;
        }
        repaint();
    }

    @Override
    public Dimension getPreferredSize() {
        int minContent = (int) Math.round(theme().density().controlHeight() * MIN_HEIGHT_FACTOR);
        int content = Math.max(minContent,
                rows * Typography.Role.CONTROL.lineHeight() + VERTICAL_PADDING * 2);
        return new Dimension(PREFERRED_WIDTH,
                content + AetherPainter.CONTROL_CHROME * 2);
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
        AetherPainter.paintGlassSurface(g2, shape, theme(), style, base, tint, pair,
                style.fillOpacity(), true);

        if (hovered && emphasis > 0.0) {
            Graphics2D overlay = (Graphics2D) g2.create();
            AetherPainter.enableQuality(overlay);
            overlay.clip(shape);
            overlay.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST),
                    style.hoverOpacity() * emphasis));
            overlay.fill(shape);
            overlay.dispose();
        }

        if (area.getText().isEmpty() && !placeholder.isEmpty()) {
            double textX = shape.getX() + HORIZONTAL_PADDING;
            double textY = shape.getY() + VERTICAL_PADDING;
            AetherPainter.drawTextLeft(g2, placeholder, Typography.Role.CONTROL.font(),
                    palette.color(ColorRole.MUTED), textX,
                    new Rectangle2D.Double(textX, textY,
                            Math.max(0.0, shape.getWidth() - HORIZONTAL_PADDING * 2),
                            Typography.Role.CONTROL.lineHeight()), true);
        }

        if (focusVisible) {
            AetherPainter.paintFocusRing(g2, shape, radius, accent);
        }
    }

    private static double clamp01(double value) {
        return Math.max(0.0, Math.min(1.0, value));
    }

    /** Minimal zero-decoration scrollbar so long text scrolls without platform chrome. */
    private final class AetherScrollBarUI extends BasicScrollBarUI {
        @Override
        protected JButton createDecreaseButton(int orientation) {
            return zeroButton();
        }

        @Override
        protected JButton createIncreaseButton(int orientation) {
            return zeroButton();
        }

        private JButton zeroButton() {
            JButton button = new JButton();
            Dimension zero = new Dimension(0, 0);
            button.setPreferredSize(zero);
            button.setMinimumSize(zero);
            button.setMaximumSize(zero);
            return button;
        }

        @Override
        protected void paintTrack(Graphics g, JComponent c, Rectangle trackBounds) {
            // Track stays transparent; only the thumb is painted.
        }

        @Override
        protected void paintThumb(Graphics g, JComponent c, Rectangle bounds) {
            if (bounds.isEmpty() || !c.isEnabled()) {
                return;
            }
            Graphics2D g2 = (Graphics2D) g.create();
            AetherPainter.enableQuality(g2);
            double inset = SCROLLBAR_THUMB_INSET;
            double width = Math.max(2.0, bounds.width - inset * 2.0);
            double x = bounds.x + (bounds.width - width) / 2.0;
            RoundRectangle2D.Double thumb = AetherPainter.rounded(
                    x, bounds.y + inset, width, Math.max(0.0, bounds.height - inset * 2.0), width / 2.0);
            g2.setColor(AetherColors.withAlpha(theme().color(ColorRole.MUTED), SCROLLBAR_THUMB_ALPHA));
            g2.fill(thumb);
            g2.dispose();
        }
    }
}
