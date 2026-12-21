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
import aether.ui.token.ContainerMode;
import aether.ui.token.Motion;
import aether.ui.token.Palette;
import aether.ui.token.RadiusMode;
import aether.ui.token.RadiusShape;
import aether.ui.token.SurfaceMode;
import aether.ui.token.Tokens;
import aether.ui.token.TransparencyLevel;
import aether.ui.token.Typography;

import javax.swing.AbstractAction;
import javax.swing.ActionMap;
import javax.swing.BorderFactory;
import javax.swing.InputMap;
import javax.swing.JButton;
import javax.swing.JComponent;
import javax.swing.JPanel;
import javax.swing.JScrollBar;
import javax.swing.JScrollPane;
import javax.swing.KeyStroke;
import javax.swing.Timer;
import javax.swing.plaf.basic.BasicScrollBarUI;
import java.awt.AlphaComposite;
import java.awt.BorderLayout;
import java.awt.Color;
import java.awt.Component;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.Rectangle;
import java.awt.event.ActionEvent;
import java.awt.event.KeyEvent;
import java.awt.geom.Line2D;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Objects;

/**
 * Side drawer panel with header (title + accessible close button), scrollable body and
 * right-aligned footer actions. Open/close transitions the panel offset and opacity with
 * the shared slow motion; reduced motion jumps to the final state. The root surface
 * follows ContainerMode (OFF by default: no container background/blur/shadow while header,
 * body and footer stay rendered) plus local surface/transparency/radius/container
 * overrides with PANEL corners. No solid border and no inner shadow.
 */
public class AetherDrawer extends AetherComponent {
    private static final long serialVersionUID = 1L;

    public enum Side {
        LEFT,
        RIGHT
    }

    /** Web --ae-drawer-width 380px (surface width including padding). */
    public static final int DRAWER_WIDTH = 380;
    /** Web --ae-drawer-gap 16px between header, body and footer. */
    private static final int DRAWER_GAP = Tokens.SPACING[3];
    /** Web .ae-drawer-header gap 8px 12px. */
    private static final int HEADER_GAP = Tokens.SPACING[1];
    /** Web .ae-drawer-footer gap 8px. */
    private static final int FOOTER_GAP = Tokens.SPACING[1];
    /** Web .ae-drawer-header title font-size 1.125rem (18px) line-height 1.3. */
    private static final int TITLE_FONT_SIZE = 18;
    private static final int TITLE_LINE_HEIGHT = 24;
    /** tokens.spacing[4] (24): visible close button hit target. */
    private static final int CLOSE_BUTTON_SIZE = Tokens.SPACING[4];
    /** Close glyph bounding size. */
    private static final double CLOSE_ICON_SIZE = 10.0;
    /** Close glyph stroke width. */
    private static final float CLOSE_STROKE = 1.8f;
    /** tokens.spacing[1] (8): minimal scrollbar thickness. */
    private static final int SCROLLBAR_SIZE = Tokens.SPACING[1];
    /** tokens.spacing[0] (4): scrollbar thumb inset. */
    private static final int SCROLLBAR_THUMB_INSET = Tokens.SPACING[0];
    /** Scrollbar thumb alpha over the muted role. */
    private static final double SCROLLBAR_THUMB_ALPHA = 0.45;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;

    private static final class FooterSlot {
        final AetherButton button;
        final int width;
        final int height;
        final int offsetX;

        FooterSlot(AetherButton button, int width, int height, int offsetX) {
            this.button = button;
            this.width = width;
            this.height = height;
            this.offsetX = offsetX;
        }
    }

    private static final class FooterRow {
        final List<FooterSlot> slots = new ArrayList<>();
        int width;
        int height;
        int offsetY;
    }

    private static final class Layout {
        int inset;
        int contentX;
        int contentWidth;
        int headerY;
        int headerHeight;
        int titleHeight;
        int closeX;
        int closeY;
        int bodyY = -1;
        int bodyHeight;
        int footerY = -1;
        int footerHeight;
        int totalHeight;
        final List<String> titleLines = new ArrayList<>();
        final List<FooterRow> footerRows = new ArrayList<>();
    }

    private String title = "";
    private Side side = Side.RIGHT;
    private Component content;
    private final List<AetherButton> footerActions = new ArrayList<>();
    private final JPanel bodyView;
    private final JScrollPane scrollPane;
    private final DrawerCloseButton closeButton;

    private boolean open;
    private boolean closing;
    private double progress;

    private double animationStart;
    private double animationTarget;
    private long animationStartNanos;
    private int animationDurationMs;
    private Timer animationTimer;

    public AetherDrawer(AetherTheme theme) {
        this(theme, "");
    }

    public AetherDrawer(AetherTheme theme, String title) {
        super(theme);
        this.title = Objects.requireNonNullElse(title, "");
        setLayout(null);
        this.bodyView = new JPanel(new BorderLayout());
        bodyView.setOpaque(false);
        this.scrollPane = new JScrollPane(bodyView,
                JScrollPane.VERTICAL_SCROLLBAR_AS_NEEDED,
                JScrollPane.HORIZONTAL_SCROLLBAR_NEVER);
        scrollPane.setOpaque(false);
        scrollPane.getViewport().setOpaque(false);
        scrollPane.setBorder(BorderFactory.createEmptyBorder());
        scrollPane.setViewportBorder(null);
        configureScrollBar(scrollPane.getVerticalScrollBar());
        scrollPane.getVerticalScrollBar().setUnitIncrement(DRAWER_GAP);
        add(scrollPane);
        this.closeButton = new DrawerCloseButton();
        closeButton.addActionListener(e -> {
            if (isEnabled() && isOpen()) {
                close();
            }
        });
        add(closeButton);
        updateCloseAccessible();
        updateAccessible();
        updateChildVisibility();
    }

    private void configureScrollBar(JScrollBar bar) {
        bar.setOpaque(false);
        bar.setBorder(BorderFactory.createEmptyBorder());
        bar.setPreferredSize(new Dimension(SCROLLBAR_SIZE, 0));
        bar.setUI(new AetherScrollBarUI());
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleName(title.isEmpty() ? "抽屉" : title);
        getAccessibleContext().setAccessibleDescription("Aether drawer");
    }

    private void updateCloseAccessible() {
        closeButton.getAccessibleContext().setAccessibleName(
                title.isEmpty() ? "关闭抽屉" : "关闭" + title);
        closeButton.getAccessibleContext().setAccessibleDescription("Aether drawer close button");
    }

    // ------------------------------------------------------------------ content API

    public String title() {
        return title;
    }

    public void setTitle(String title) {
        this.title = Objects.requireNonNullElse(title, "");
        updateAccessible();
        updateCloseAccessible();
        revalidate();
        repaint();
    }

    public Side side() {
        return side;
    }

    public void setSide(Side side) {
        this.side = Objects.requireNonNull(side, "side");
        repaint();
    }

    public Component content() {
        return content;
    }

    /** Sets the scrollable body content; null clears the body. */
    public void setContent(Component content) {
        if (this.content != null) {
            bodyView.remove(this.content);
        }
        this.content = content;
        if (content != null) {
            if (content instanceof AetherComponent aether && aether.theme() != theme()) {
                aether.setTheme(theme());
            }
            bodyView.add(content, BorderLayout.NORTH);
        }
        revalidate();
        repaint();
    }

    public JScrollPane scrollPane() {
        return scrollPane;
    }

    public JButton closeButton() {
        return closeButton;
    }

    public void addFooterAction(AetherButton button) {
        Objects.requireNonNull(button, "button");
        if (footerActions.contains(button)) {
            return;
        }
        if (button.theme() != theme()) {
            button.setTheme(theme());
        }
        footerActions.add(button);
        add(button);
        button.setEnabled(isEnabled());
        button.setVisible(open);
        revalidate();
        repaint();
    }

    public void removeFooterAction(AetherButton button) {
        if (button == null || !footerActions.remove(button)) {
            return;
        }
        remove(button);
        revalidate();
        repaint();
    }

    public void clearFooterActions() {
        for (AetherButton button : footerActions) {
            remove(button);
        }
        footerActions.clear();
        revalidate();
        repaint();
    }

    public List<AetherButton> footerActions() {
        return Collections.unmodifiableList(new ArrayList<>(footerActions));
    }

    // ------------------------------------------------------------------ open / close

    public boolean isOpen() {
        return open;
    }

    public boolean isClosing() {
        return closing;
    }

    public double transitionProgress() {
        return progress;
    }

    /** Directly sets the transition frame for deterministic rendering/tests. */
    public void setTransitionProgress(double progress) {
        cancelAnimation();
        this.progress = clamp01(progress);
        repaint();
    }

    public boolean isAnimating() {
        return animationTimer != null && animationTimer.isRunning();
    }

    public void open() {
        if (open && !closing) {
            return;
        }
        open = true;
        closing = false;
        updateChildVisibility();
        revalidate();
        if (theme().reducedMotion()) {
            cancelAnimation();
            progress = 1.0;
            repaint();
        } else {
            animateProgress(1.0, true);
        }
    }

    public void close() {
        if (!open || closing) {
            return;
        }
        closing = true;
        if (theme().reducedMotion()) {
            finishClose();
            return;
        }
        animateProgress(0.0, false);
        repaint();
    }

    public void setOpenImmediate(boolean value) {
        cancelAnimation();
        open = value;
        closing = false;
        progress = value ? 1.0 : 0.0;
        updateChildVisibility();
        revalidate();
        repaint();
    }

    private void finishClose() {
        cancelAnimation();
        open = false;
        closing = false;
        progress = 0.0;
        updateChildVisibility();
        revalidate();
        repaint();
    }

    private void updateChildVisibility() {
        closeButton.setVisible(open);
        scrollPane.setVisible(open);
        for (AetherButton button : footerActions) {
            button.setVisible(open);
        }
    }

    private void cancelAnimation() {
        if (animationTimer != null) {
            animationTimer.stop();
            animationTimer = null;
        }
    }

    private void animateProgress(double target, boolean opening) {
        cancelAnimation();
        double clamped = clamp01(target);
        if (Math.abs(progress - clamped) < 1e-4) {
            progress = clamped;
            if (!opening && clamped == 0.0) {
                finishClose();
            } else {
                repaint();
            }
            return;
        }
        animationStart = progress;
        animationTarget = clamped;
        double distance = Math.abs(animationTarget - animationStart);
        animationDurationMs = Math.max(1, (int) Math.round(Motion.slowMs(false) * distance));
        animationStartNanos = System.nanoTime();
        animationTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - animationStartNanos) / 1_000_000.0;
            double raw = elapsed / animationDurationMs;
            if (raw >= 1.0) {
                progress = animationTarget;
                ((Timer) e.getSource()).stop();
                animationTimer = null;
                if (animationTarget == 0.0 && closing) {
                    finishClose();
                    return;
                }
            } else {
                double eased = opening ? Easing.releaseEase(raw) : Easing.ease(raw);
                progress = clamp01(animationStart + (animationTarget - animationStart) * eased);
            }
            repaint();
        });
        animationTimer.setCoalesce(true);
        animationTimer.start();
    }

    // ------------------------------------------------------------------ geometry & sizing

    private int padding() {
        return theme().density().cardPadding();
    }

    private Font titleFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, TITLE_FONT_SIZE);
    }

    private int contentPreferredHeight() {
        if (content == null) {
            return 0;
        }
        Dimension pref = content.getPreferredSize();
        return Math.max(0, pref.height);
    }

    private int contentPreferredWidth() {
        if (content == null) {
            return 0;
        }
        Dimension pref = content.getPreferredSize();
        return Math.max(0, pref.width);
    }

    private Layout layout(int width, int height, boolean flexibleHeight) {
        Layout layout = new Layout();
        layout.inset = AetherPainter.CARD_CHROME + padding();
        layout.contentX = layout.inset;
        layout.contentWidth = Math.max(0, width - layout.inset * 2);
        if (layout.contentWidth > 0) {
            FontMetrics fm = getFontMetrics(titleFont());
            int titleWidth = Math.max(0,
                    layout.contentWidth - CLOSE_BUTTON_SIZE - HEADER_GAP);
            if (!title.isEmpty() && titleWidth > 0) {
                layout.titleLines.addAll(AetherContentSupport.wrapText(title, fm, titleWidth));
            }
            layout.titleHeight = layout.titleLines.size() * TITLE_LINE_HEIGHT;
        }
        layout.headerHeight = Math.max(layout.titleHeight, CLOSE_BUTTON_SIZE);
        layout.headerY = layout.inset;
        layout.closeX = layout.contentX + layout.contentWidth - CLOSE_BUTTON_SIZE;
        layout.closeY = layout.headerY + Math.max(0, (layout.headerHeight - CLOSE_BUTTON_SIZE) / 2);

        layoutFooter(layout);
        if (flexibleHeight) {
            int innerBottom = Math.max(layout.headerY + layout.headerHeight,
                    height - layout.inset);
            if (!layout.footerRows.isEmpty()) {
                layout.footerY = innerBottom - layout.footerHeight;
            }
            if (content != null) {
                int top = layout.headerY + layout.headerHeight + DRAWER_GAP;
                int bottom = layout.footerRows.isEmpty()
                        ? innerBottom : layout.footerY - DRAWER_GAP;
                int bodyHeight = Math.max(0, bottom - top);
                if (bodyHeight > 0) {
                    layout.bodyY = top;
                    layout.bodyHeight = bodyHeight;
                }
            }
            layout.totalHeight = height;
        } else {
            int y = layout.headerY + layout.headerHeight;
            if (content != null) {
                int bodyPref = contentPreferredHeight();
                y += DRAWER_GAP;
                layout.bodyY = y;
                layout.bodyHeight = bodyPref;
                y += bodyPref;
            }
            if (!layout.footerRows.isEmpty()) {
                y += DRAWER_GAP;
                layout.footerY = y;
                y += layout.footerHeight;
            }
            layout.totalHeight = y + layout.inset;
        }
        return layout;
    }

    private void layoutFooter(Layout layout) {
        if (footerActions.isEmpty() || layout.contentWidth <= 0) {
            return;
        }
        FooterRow current = null;
        int rowY = 0;
        for (AetherButton button : footerActions) {
            Dimension pref = button.getPreferredSize();
            int bw = Math.max(1, Math.min(pref.width, layout.contentWidth));
            int bh = Math.max(1, pref.height);
            if (current == null
                    || (current.width > 0 && current.width + FOOTER_GAP + bw > layout.contentWidth)) {
                if (current != null) {
                    rowY += current.height + FOOTER_GAP;
                }
                current = new FooterRow();
                current.offsetY = rowY;
                layout.footerRows.add(current);
            }
            int offsetX = current.width == 0 ? 0 : current.width + FOOTER_GAP;
            current.slots.add(new FooterSlot(button, bw, bh, offsetX));
            current.width = offsetX + bw;
            current.height = Math.max(current.height, bh);
        }
        if (!layout.footerRows.isEmpty()) {
            int height = 0;
            for (int i = 0; i < layout.footerRows.size(); i++) {
                FooterRow row = layout.footerRows.get(i);
                height += row.height;
                if (i < layout.footerRows.size() - 1) {
                    height += FOOTER_GAP;
                }
            }
            layout.footerHeight = height;
        }
    }

    @Override
    public Dimension getPreferredSize() {
        int inset = AetherPainter.CARD_CHROME + padding();
        int maxFooterWidth = 0;
        for (AetherButton button : footerActions) {
            maxFooterWidth = Math.max(maxFooterWidth, button.getPreferredSize().width);
        }
        int surfaceWidth = Math.max(DRAWER_WIDTH,
                Math.max(contentPreferredWidth(), maxFooterWidth) + padding() * 2);
        int width = surfaceWidth + AetherPainter.CARD_CHROME * 2;
        Layout layout = layout(width, 0, false);
        return new Dimension(width, layout.totalHeight);
    }

    @Override
    public void doLayout() {
        int width = getWidth();
        int height = getHeight();
        if (width <= 0 || height <= 0) {
            return;
        }
        Layout layout = layout(width, height, true);
        closeButton.setBounds(layout.closeX, layout.closeY, CLOSE_BUTTON_SIZE, CLOSE_BUTTON_SIZE);
        if (content != null && layout.bodyY >= 0 && layout.bodyHeight > 0) {
            scrollPane.setBounds(layout.contentX, layout.bodyY, layout.contentWidth,
                    layout.bodyHeight);
        } else {
            scrollPane.setBounds(0, 0, 0, 0);
        }
        if (!layout.footerRows.isEmpty() && layout.footerY >= 0) {
            for (FooterRow row : layout.footerRows) {
                int rowX = layout.contentX + Math.max(0, layout.contentWidth - row.width);
                int rowY = layout.footerY + row.offsetY;
                for (FooterSlot slot : row.slots) {
                    slot.button.setBounds(rowX + slot.offsetX, rowY, slot.width, slot.height);
                }
            }
        }
        if (scrollPane.getWidth() > 0 && scrollPane.getHeight() > 0) {
            scrollPane.doLayout();
        }
    }

    /** Footer bounds at the current width/height, or null when no footer actions exist. */
    public Rectangle footerBounds() {
        int width = getWidth() > 0 ? getWidth() : getPreferredSize().width;
        int height = getHeight() > 0 ? getHeight() : getPreferredSize().height;
        Layout layout = layout(width, height, getHeight() > 0);
        if (layout.footerRows.isEmpty() || layout.footerY < 0) {
            return null;
        }
        return new Rectangle(layout.contentX, layout.footerY, layout.contentWidth,
                layout.footerHeight);
    }

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        for (AetherButton button : footerActions) {
            button.setTheme(theme);
        }
        if (content instanceof AetherComponent aether) {
            aether.setTheme(theme);
        }
        updateAccessible();
        updateCloseAccessible();
        revalidate();
        repaint();
    }

    @Override
    public void setSurfaceModeOverride(SurfaceMode mode) {
        super.setSurfaceModeOverride(mode);
        repaint();
    }

    @Override
    public void setTransparencyOverride(TransparencyLevel level) {
        super.setTransparencyOverride(level);
        repaint();
    }

    @Override
    public void setRadiusModeOverride(RadiusMode mode) {
        super.setRadiusModeOverride(mode);
        revalidate();
        repaint();
    }

    @Override
    public void setContainerModeOverride(ContainerMode mode) {
        super.setContainerModeOverride(mode);
        repaint();
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        closeButton.setEnabled(enabled);
        scrollPane.setEnabled(enabled);
        scrollPane.getVerticalScrollBar().setEnabled(enabled);
        for (AetherButton button : footerActions) {
            button.setEnabled(enabled);
        }
        repaint();
    }

    // ------------------------------------------------------------------ painting

    @Override
    public void paint(Graphics g) {
        if (!open || progress <= 0.0) {
            return;
        }
        double p = clamp01(progress);
        double alpha = p * (isEnabled() ? 1.0 : DISABLED_ALPHA);
        double offset = (side == Side.RIGHT ? 1.0 : -1.0) * getWidth() * (1.0 - p);
        Graphics2D g2 = (Graphics2D) g.create();
        AetherPainter.enableQuality(g2);
        if (Math.abs(offset) > 0.01) {
            g2.translate(offset, 0);
        }
        if (alpha < 0.999) {
            g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, (float) alpha));
        }
        super.paint(g2);
        g2.dispose();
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
        SurfaceStyle style = resolveSurfaceStyle();
        Palette palette = palette();
        double radius = effectiveRadius(RadiusShape.PANEL);
        RoundRectangle2D.Double shape = AetherPainter.insetRounded(
                new Rectangle2D.Double(0, 0, width, height), AetherPainter.CARD_CHROME, radius);
        if (isContainerSurfaceVisible()) {
            AetherPainter.paintShadows(g2, shape, radius,
                    Tokens.shadowsFloat(theme().themeMode()), theme());
            AetherPainter.paintGlassSurface(g2, shape, theme(), style,
                    palette.color(ColorRole.SURFACE), palette.color(ColorRole.MIST),
                    palette.color(ColorRole.PEACH), style.fillOpacity(), true);
        }
        Layout layout = layout(width, height, true);
        if (layout.contentWidth > 0 && !layout.titleLines.isEmpty()) {
            Font font = titleFont();
            FontMetrics fm = getFontMetrics(font);
            Color text = palette.color(ColorRole.TEXT);
            for (int i = 0; i < layout.titleLines.size(); i++) {
                int lineTop = layout.headerY + i * TITLE_LINE_HEIGHT;
                int baseline = lineTop + (TITLE_LINE_HEIGHT - fm.getHeight()) / 2 + fm.getAscent();
                AetherContentSupport.drawLeftClipped(g2, layout.titleLines.get(i), font, text,
                        layout.contentX, baseline,
                        Math.max(0, layout.contentWidth - CLOSE_BUTTON_SIZE - HEADER_GAP),
                        lineTop, TITLE_LINE_HEIGHT);
            }
        }
        g2.dispose();
    }

    private static double clamp01(double value) {
        return Math.max(0.0, Math.min(1.0, value));
    }

    // ------------------------------------------------------------------ close button

    private final class DrawerCloseButton extends JButton {
        private static final long serialVersionUID = 1L;

        DrawerCloseButton() {
            setOpaque(false);
            setContentAreaFilled(false);
            setBorderPainted(false);
            setFocusPainted(false);
            setRolloverEnabled(true);
            setFocusable(true);
            setBorder(BorderFactory.createEmptyBorder());
            getAccessibleContext().setAccessibleDescription("Aether drawer close button");
            InputMap inputMap = getInputMap(JComponent.WHEN_FOCUSED);
            ActionMap actionMap = getActionMap();
            inputMap.put(KeyStroke.getKeyStroke(KeyEvent.VK_SPACE, 0, false), "aether-drawer-close");
            inputMap.put(KeyStroke.getKeyStroke(KeyEvent.VK_ENTER, 0, false), "aether-drawer-close");
            actionMap.put("aether-drawer-close", new AbstractAction() {
                @Override
                public void actionPerformed(ActionEvent e) {
                    if (DrawerCloseButton.this.isEnabled() && isOpen()) {
                        close();
                    }
                }
            });
        }

        @Override
        public void paintComponent(Graphics g) {
            int width = getWidth();
            int height = getHeight();
            if (width <= 0 || height <= 0) {
                return;
            }
            Graphics2D g2 = (Graphics2D) g.create();
            AetherPainter.enableQuality(g2);
            SurfaceStyle style = resolveSurfaceStyle();
            Palette palette = palette();
            double radius = effectiveRadius(RadiusShape.MICRO);
            RoundRectangle2D.Double shape = AetherPainter.rounded(0, 0, width, height, radius);
            boolean hovered = isEnabled() && (getModel().isRollover() || getModel().isPressed());
            if (hovered) {
                g2.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST),
                        getModel().isPressed() ? style.pressedOverlayOpacity() : style.hoverOpacity()));
                g2.fill(shape);
            }
            double cx = width / 2.0;
            double cy = height / 2.0;
            double half = CLOSE_ICON_SIZE / 2.0;
            Color glyph = hovered ? palette.color(ColorRole.PRIMARY)
                    : palette.color(ColorRole.MUTED);
            g2.setColor(glyph);
            g2.setStroke(new java.awt.BasicStroke(CLOSE_STROKE, java.awt.BasicStroke.CAP_ROUND,
                    java.awt.BasicStroke.JOIN_ROUND));
            g2.draw(new Line2D.Double(cx - half, cy - half, cx + half, cy + half));
            g2.draw(new Line2D.Double(cx + half, cy - half, cx - half, cy + half));
            if (isFocusOwner()) {
                AetherPainter.paintInsetFocusRing(g2, shape, radius,
                        palette.color(ColorRole.PRIMARY), theme());
            }
            g2.dispose();
        }
    }

    /** Minimal zero-decoration scrollbar so long drawer bodies scroll without platform chrome. */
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
            double width = Math.max(2.0, Math.min(bounds.width, bounds.height) - inset * 2.0);
            double height = Math.max(0.0, bounds.height - inset * 2.0);
            double x = bounds.x + (bounds.width - width) / 2.0;
            RoundRectangle2D.Double thumb = AetherPainter.rounded(x, bounds.y + inset, width,
                    height, width / 2.0);
            g2.setColor(AetherColors.withAlpha(theme().color(ColorRole.MUTED),
                    SCROLLBAR_THUMB_ALPHA));
            g2.fill(thumb);
            g2.dispose();
        }
    }
}
