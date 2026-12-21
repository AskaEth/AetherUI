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
import aether.ui.token.TransparencyLevel;
import aether.ui.token.Typography;

import javax.swing.AbstractAction;
import javax.swing.ActionMap;
import javax.swing.InputMap;
import javax.swing.JComponent;
import javax.swing.JPanel;
import javax.swing.KeyStroke;
import javax.swing.Timer;
import java.awt.BasicStroke;
import java.awt.Color;
import java.awt.Component;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.Point;
import java.awt.Rectangle;
import java.awt.event.ActionEvent;
import java.awt.event.FocusAdapter;
import java.awt.event.FocusEvent;
import java.awt.event.KeyEvent;
import java.awt.event.MouseAdapter;
import java.awt.event.MouseEvent;
import java.awt.geom.Line2D;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;

/**
 * Modal dialog overlay container: paints a configurable backdrop scrim (0 disables it)
 * and a centered panel-radius frosted card with float elevation, title, visible close
 * button, scroll-free message/content area and right-aligned action row. The component
 * intercepts pointer events across its bounds and closes via the close button, Escape
 * or backdrop click (each configurable). Open/close transition the backdrop alpha,
 * card offset and scale with shared slow motion; reduced motion jumps to the final state.
 * Hosts mount it over their content (for example in a JLayeredPane); it is not a native
 * JDialog, so it stays fully renderable in headless environments.
 */
public class AetherDialog extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** Web .ae-dialog width min(100% - 32px, 520px). */
    private static final int MAX_WIDTH = 520;
    /** tokens.spacing[3] (16): outer viewport margin on each side (Web 32px total). */
    private static final int EDGE_MARGIN = Tokens.SPACING[3];
    /** tokens.spacing[4] (24): visible close button hit target. */
    private static final int CLOSE_BUTTON_SIZE = Tokens.SPACING[4];
    /** tokens.spacing[2] (12): gap between header row and body. */
    private static final int HEADER_BODY_GAP = Tokens.SPACING[2];
    /** tokens.spacing[2] (12): gap between message and custom content. */
    private static final int BODY_SECTION_GAP = Tokens.SPACING[2];
    /** tokens.spacing[3] (16): gap before the action row. */
    private static final int ACTIONS_SECTION_GAP = Tokens.SPACING[3];
    /** tokens.spacing[0] (4): component gap between action children (plus their 8px chrome). */
    private static final int ACTION_GAP = Tokens.SPACING[0];
    /** Web dialog-in translateY 8px (tokens.spacing[1]). */
    private static final double DIALOG_OFFSET_Y = Tokens.SPACING[1];
    /** Web dialog-in scale start 0.98. */
    private static final double DIALOG_SCALE_START = 0.98;
    /** Close glyph bounding size (Web close icon reference 10px). */
    private static final double CLOSE_ICON_SIZE = 10.0;
    /** Close glyph stroke width. */
    private static final float CLOSE_STROKE = 1.8f;
    /** Tall measurement height for computing preferred card height. */
    private static final int PREFERRED_LAYOUT_HEIGHT = 10000;
    /** Web --ae-modal-backdrop-ink light rgb(17 21 45). */
    private static final int BACKDROP_INK_LIGHT = 0x11152D;
    /** Web --ae-modal-backdrop-ink dark rgb(0 0 0). */
    private static final int BACKDROP_INK_DARK = 0x000000;

    /** Backdrop presets from docs/components.md: 24% / level default / 62% / none. */
    public enum Backdrop {
        SUBTLE(0.24),
        DEFAULT(Double.NaN),
        STRONG(0.62),
        NONE(0.0);

        private final double opacity;

        Backdrop(double opacity) {
            this.opacity = opacity;
        }

        /** Resolves DEFAULT from the active transparency level; others are fixed. */
        public double opacity(TransparencyLevel level) {
            return Double.isNaN(opacity) ? level.dialogBackdropOpacity() : opacity;
        }
    }

    /** Lifecycle notifications for hosts managing focus and modality. */
    public interface DialogListener {
        default void dialogOpened(AetherDialog dialog) {}

        default void dialogClosed(AetherDialog dialog) {}
    }

    private static final class DialogLayout {
        Rectangle card = new Rectangle();
        Rectangle close = new Rectangle();
        Rectangle title = new Rectangle();
        Rectangle message;
        Rectangle content;
        final List<Rectangle> actions = new ArrayList<>();
    }

    private String title;
    private String message;
    private Component content;
    private final List<Component> actions = new ArrayList<>();
    private final List<DialogListener> listeners = new CopyOnWriteArrayList<>();

    private boolean open;
    private boolean closing;
    private boolean showFocusRing;
    private double progress;

    private double animationStart;
    private double animationTarget;
    private long animationStartNanos;
    private int animationDurationMs;
    private Timer animationTimer;

    private Backdrop backdrop = Backdrop.DEFAULT;
    private Double backdropOpacityOverride;
    private boolean dismissOnBackdrop = true;
    private boolean dismissOnEscape = true;
    private boolean closeHovered;
    private boolean closePressed;
    private boolean backdropPressed;

    public AetherDialog(AetherTheme theme) {
        this(theme, "", "");
    }

    public AetherDialog(AetherTheme theme, String title) {
        this(theme, title, "");
    }

    public AetherDialog(AetherTheme theme, String title, String message) {
        super(theme);
        this.title = Objects.requireNonNullElse(title, "");
        this.message = Objects.requireNonNullElse(message, "");
        setLayout(null);
        setFocusable(true);
        updateAccessible();
        installListeners();
    }

    private void installListeners() {
        MouseAdapter mouse = new MouseAdapter() {
            @Override
            public void mouseMoved(MouseEvent e) {
                if (!isOpen()) return;
                boolean hover = computeLayout(getWidth(), getHeight()).close.contains(e.getPoint());
                if (hover != closeHovered) {
                    closeHovered = hover;
                    repaint();
                }
                setCursor(java.awt.Cursor.getPredefinedCursor(
                        hover ? java.awt.Cursor.HAND_CURSOR : java.awt.Cursor.DEFAULT_CURSOR));
            }

            @Override
            public void mouseExited(MouseEvent e) {
                closeHovered = false;
                closePressed = false;
                backdropPressed = false;
                repaint();
            }

            @Override
            public void mousePressed(MouseEvent e) {
                if (!isOpen() || e.getButton() != MouseEvent.BUTTON1) {
                    return;
                }
                DialogLayout layout = computeLayout(getWidth(), getHeight());
                closePressed = layout.close.contains(e.getPoint());
                backdropPressed = !layout.card.contains(e.getPoint());
                if (closePressed) {
                    repaint();
                }
            }

            @Override
            public void mouseReleased(MouseEvent e) {
                if (!isOpen() || e.getButton() != MouseEvent.BUTTON1) {
                    return;
                }
                DialogLayout layout = computeLayout(getWidth(), getHeight());
                boolean wasClose = closePressed;
                boolean wasBackdrop = backdropPressed;
                closePressed = false;
                backdropPressed = false;
                Point point = e.getPoint();
                if (wasClose && layout.close.contains(point)) {
                    close();
                } else if (wasBackdrop && dismissOnBackdrop && !layout.card.contains(point)) {
                    close();
                }
                repaint();
            }
        };
        addMouseListener(mouse);
        addMouseMotionListener(mouse);

        addFocusListener(new FocusAdapter() {
            @Override
            public void focusGained(FocusEvent e) {
                if (isOpen()) {
                    repaint();
                }
            }
        });

        InputMap focusMap = getInputMap(JComponent.WHEN_FOCUSED);
        InputMap ancestorMap = getInputMap(JComponent.WHEN_ANCESTOR_OF_FOCUSED_COMPONENT);
        KeyStroke escape = KeyStroke.getKeyStroke(KeyEvent.VK_ESCAPE, 0, false);
        focusMap.put(escape, "aether-close");
        ancestorMap.put(escape, "aether-close");
        ActionMap actionMap = getActionMap();
        actionMap.put("aether-close", new AbstractAction() {
            @Override
            public void actionPerformed(ActionEvent e) {
                if (isEnabled() && isOpen() && dismissOnEscape) {
                    close();
                }
            }
        });
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleName(title.isEmpty() ? "Dialog" : title);
        getAccessibleContext().setAccessibleDescription("Aether dialog");
    }

    // ------------------------------------------------------------------ content

    public String title() {
        return title;
    }

    public void setTitle(String title) {
        this.title = Objects.requireNonNullElse(title, "");
        updateAccessible();
        revalidate();
        repaint();
    }

    public String message() {
        return message;
    }

    public void setMessage(String message) {
        this.message = Objects.requireNonNullElse(message, "");
        revalidate();
        repaint();
    }

    public Component content() {
        return content;
    }

    public void setContent(Component content) {
        if (this.content != null) {
            remove(this.content);
        }
        this.content = content;
        if (content != null) {
            add(content);
            content.setVisible(open);
        }
        revalidate();
        repaint();
    }

    public void addAction(Component action) {
        Component component = Objects.requireNonNull(action, "action");
        actions.add(component);
        add(component);
        component.setVisible(open);
        revalidate();
        repaint();
    }

    public int actionCount() {
        return actions.size();
    }

    public void clearActions() {
        for (Component action : actions) {
            remove(action);
        }
        actions.clear();
        revalidate();
        repaint();
    }

    // ------------------------------------------------------------------ backdrop

    public Backdrop backdrop() {
        return backdrop;
    }

    public void setBackdrop(Backdrop backdrop) {
        this.backdrop = Objects.requireNonNull(backdrop, "backdrop");
        this.backdropOpacityOverride = null;
        repaint();
    }

    /** Effective backdrop alpha: 0 disables the scrim; 1 is fully opaque. */
    public double backdropOpacity() {
        if (backdropOpacityOverride != null) {
            return backdropOpacityOverride;
        }
        return backdrop.opacity(effectiveTransparency());
    }

    /** Exact per-instance backdrop alpha in 0..1; 0 disables the scrim. */
    public void setBackdropOpacity(double opacity) {
        this.backdropOpacityOverride = clamp01(opacity);
        repaint();
    }

    public boolean isDismissOnBackdrop() {
        return dismissOnBackdrop;
    }

    public void setDismissOnBackdrop(boolean dismissOnBackdrop) {
        this.dismissOnBackdrop = dismissOnBackdrop;
    }

    public boolean isDismissOnEscape() {
        return dismissOnEscape;
    }

    public void setDismissOnEscape(boolean dismissOnEscape) {
        this.dismissOnEscape = dismissOnEscape;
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
        boolean wasOpen = open && !closing;
        open = true;
        closing = false;
        updateChildVisibility();
        revalidate();
        if (!wasOpen) {
            fireOpened();
        }
        if (isDisplayable()) {
            requestFocusInWindow();
        }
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
        boolean changed = open != value;
        open = value;
        closing = false;
        progress = value ? 1.0 : 0.0;
        updateChildVisibility();
        revalidate();
        if (changed) {
            if (value) {
                fireOpened();
            } else {
                fireClosed();
            }
        }
        if (value && isDisplayable()) {
            requestFocusInWindow();
        }
        repaint();
    }

    public void setShowFocusRing(boolean show) {
        this.showFocusRing = show;
        repaint();
    }

    public boolean isFocusRingVisible() {
        return showFocusRing || (isOpen() && isFocusOwner());
    }

    public void addDialogListener(DialogListener listener) {
        listeners.add(Objects.requireNonNull(listener, "listener"));
    }

    public void removeDialogListener(DialogListener listener) {
        listeners.remove(listener);
    }

    private void fireOpened() {
        for (DialogListener listener : listeners) {
            listener.dialogOpened(this);
        }
    }

    private void fireClosed() {
        for (DialogListener listener : listeners) {
            listener.dialogClosed(this);
        }
    }

    private void finishClose() {
        cancelAnimation();
        open = false;
        closing = false;
        progress = 0.0;
        closePressed = false;
        backdropPressed = false;
        closeHovered = false;
        updateChildVisibility();
        fireClosed();
        revalidate();
        repaint();
    }

    private void updateChildVisibility() {
        if (content != null) {
            content.setVisible(open);
        }
        for (Component action : actions) {
            action.setVisible(open);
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

    // ------------------------------------------------------------------ layout & painting

    private Font titleFont() {
        return Typography.bold(Typography.Role.SECTION_TITLE);
    }

    private Font bodyFont() {
        return Typography.Role.BODY.font();
    }

    private int messageLineCount() {
        return message.isEmpty() ? 0 : message.split("\n", -1).length;
    }

    private DialogLayout computeLayout(int width, int height) {
        DialogLayout layout = new DialogLayout();
        if (width <= 0 || height <= 0) {
            return layout;
        }
        int pad = theme().density().cardPadding();
        int cardWidth = Math.min(MAX_WIDTH, Math.max(0, width - EDGE_MARGIN * 2));
        int innerWidth = Math.max(0, cardWidth - pad * 2);
        int headerHeight = CLOSE_BUTTON_SIZE;
        int messageHeight = messageLineCount() * Typography.Role.BODY.lineHeight();
        int contentPreferredHeight = content != null ? content.getPreferredSize().height : 0;
        int actionsPreferredHeight = 0;
        for (Component action : actions) {
            actionsPreferredHeight = Math.max(actionsPreferredHeight, action.getPreferredSize().height);
        }
        int bodyHeight = messageHeight;
        if (content != null) {
            bodyHeight += (messageHeight > 0 ? BODY_SECTION_GAP : 0) + contentPreferredHeight;
        }
        int desiredHeight = pad * 2 + headerHeight
                + (bodyHeight > 0 ? HEADER_BODY_GAP + bodyHeight : 0)
                + (actionsPreferredHeight > 0 ? ACTIONS_SECTION_GAP + actionsPreferredHeight : 0);
        int maxHeight = Math.max(0, height - EDGE_MARGIN * 2);
        int cardHeight = Math.min(desiredHeight, maxHeight);
        int cardX = (width - cardWidth) / 2;
        int cardY = (height - cardHeight) / 2;
        layout.card = new Rectangle(cardX, cardY, cardWidth, cardHeight);
        layout.close = new Rectangle(cardX + cardWidth - pad - CLOSE_BUTTON_SIZE,
                cardY + pad, CLOSE_BUTTON_SIZE, CLOSE_BUTTON_SIZE);
        int titleWidth = Math.max(0, innerWidth - CLOSE_BUTTON_SIZE - Tokens.SPACING[1]);
        layout.title = new Rectangle(cardX + pad, cardY + pad, titleWidth, headerHeight);

        int cursorY = cardY + pad + headerHeight;
        if (bodyHeight > 0) {
            cursorY += HEADER_BODY_GAP;
        }
        if (messageHeight > 0) {
            layout.message = new Rectangle(cardX + pad, cursorY, innerWidth, messageHeight);
            cursorY += messageHeight;
            if (content != null) {
                cursorY += BODY_SECTION_GAP;
            }
        }
        if (content != null) {
            int reservedActions = actionsPreferredHeight > 0
                    ? ACTIONS_SECTION_GAP + actionsPreferredHeight : 0;
            int available = Math.max(0, cardY + cardHeight - pad - cursorY - reservedActions);
            layout.content = new Rectangle(cardX + pad, cursorY, innerWidth,
                    Math.min(contentPreferredHeight, available));
        }
        if (actionsPreferredHeight > 0) {
            int actionsY = cardY + cardHeight - pad - actionsPreferredHeight;
            int totalWidth = 0;
            for (int i = 0; i < actions.size(); i++) {
                totalWidth += actions.get(i).getPreferredSize().width;
                if (i > 0) {
                    totalWidth += ACTION_GAP;
                }
            }
            int x = cardX + cardWidth - pad - totalWidth;
            for (int i = 0; i < actions.size(); i++) {
                Dimension pref = actions.get(i).getPreferredSize();
                layout.actions.add(new Rectangle(x, actionsY, pref.width, actionsPreferredHeight));
                x += pref.width + ACTION_GAP;
            }
        }
        return layout;
    }

    /** Current centered card bounds, useful to hosts and headless tests. */
    public Rectangle cardBounds() {
        return computeLayout(getWidth(), getHeight()).card;
    }

    @Override
    public void doLayout() {
        DialogLayout layout = computeLayout(getWidth(), getHeight());
        if (!open) {
            return;
        }
        if (content != null && layout.content != null) {
            content.setBounds(layout.content);
        }
        for (int i = 0; i < actions.size() && i < layout.actions.size(); i++) {
            actions.get(i).setBounds(layout.actions.get(i));
        }
    }

    @Override
    public Dimension getPreferredSize() {
        int width = MAX_WIDTH + EDGE_MARGIN * 2;
        DialogLayout layout = computeLayout(width, PREFERRED_LAYOUT_HEIGHT);
        int height = layout.card.height + EDGE_MARGIN * 2;
        return new Dimension(width, height);
    }

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        revalidate();
        repaint();
    }

    @Override
    protected void paintComponent(Graphics g) {
        super.paintComponent(g);
        int width = getWidth();
        int height = getHeight();
        if (width <= 0 || height <= 0 || !open) {
            return;
        }
        Graphics2D g2 = (Graphics2D) g.create();
        AetherPainter.enableQuality(g2);

        double p = clamp01(progress);
        double scrim = backdropOpacity() * p;
        if (scrim > 0.0) {
            Color ink = new Color(theme().themeMode() == ThemeMode.DARK
                    ? BACKDROP_INK_DARK : BACKDROP_INK_LIGHT);
            g2.setColor(AetherColors.withAlpha(ink, scrim));
            g2.fillRect(0, 0, width, height);
        }

        DialogLayout layout = computeLayout(width, height);
        Rectangle card = layout.card;
        if (card.width <= 0 || card.height <= 0) {
            g2.dispose();
            return;
        }
        double offsetY = DIALOG_OFFSET_Y * (1.0 - p);
        double scale = DIALOG_SCALE_START + (1.0 - DIALOG_SCALE_START) * p;
        g2.translate(0, offsetY);
        if (Math.abs(scale - 1.0) > 1e-4) {
            double cx = card.getCenterX();
            double cy = card.getCenterY();
            g2.translate(cx, cy);
            g2.scale(scale, scale);
            g2.translate(-cx, -cy);
        }

        SurfaceStyle style = resolveSurfaceStyle();
        Palette palette = palette();
        double radius = effectiveRadius(RadiusShape.PANEL);
        RoundRectangle2D.Double shape = AetherPainter.rounded(
                card.x, card.y, card.width, card.height, radius);
        AetherPainter.paintShadows(g2, shape, radius,
                Tokens.shadowsFloat(theme().themeMode()), theme());
        AetherPainter.paintGlassSurface(g2, shape, theme(), style,
                palette.color(ColorRole.SURFACE), palette.color(ColorRole.MIST),
                palette.color(ColorRole.PEACH), style.fillOpacity(), true);

        paintTitle(g2, layout, palette);
        paintMessage(g2, layout, palette);
        paintCloseButton(g2, layout, palette, style);
        if (isFocusRingVisible()) {
            AetherPainter.paintFocusRing(g2, shape, radius, palette.color(ColorRole.PRIMARY), theme());
        }
        g2.dispose();
    }

    private void paintTitle(Graphics2D g2, DialogLayout layout, Palette palette) {
        if (title.isEmpty() || layout.title.width <= 0) {
            return;
        }
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        AetherPainter.drawTextLeft(gg, title, titleFont(), palette.color(ColorRole.TEXT),
                layout.title.x, new Rectangle2D.Double(layout.title.x, layout.title.y,
                        layout.title.width, layout.title.height), true);
        gg.dispose();
    }

    private void paintMessage(Graphics2D g2, DialogLayout layout, Palette palette) {
        if (message.isEmpty() || layout.message == null) {
            return;
        }
        String[] lines = message.split("\n", -1);
        int lineHeight = Typography.Role.BODY.lineHeight();
        double y = layout.message.y;
        Font font = bodyFont();
        for (String line : lines) {
            AetherPainter.drawTextLeft(g2, line, font, palette.color(ColorRole.TEXT),
                    layout.message.x, new Rectangle2D.Double(layout.message.x, y,
                            layout.message.width, lineHeight), true);
            y += lineHeight;
        }
    }

    private void paintCloseButton(Graphics2D g2, DialogLayout layout, Palette palette,
                                  SurfaceStyle style) {
        if (layout.close.width <= 0 || layout.close.height <= 0) {
            return;
        }
        double radius = effectiveRadius(RadiusShape.MICRO);
        RoundRectangle2D.Double closeShape = AetherPainter.rounded(
                layout.close.x, layout.close.y, layout.close.width, layout.close.height, radius);
        if (closeHovered || closePressed) {
            Graphics2D hover = (Graphics2D) g2.create();
            AetherPainter.enableQuality(hover);
            hover.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST),
                    closePressed ? style.pressedOverlayOpacity() : style.hoverOpacity()));
            hover.fill(closeShape);
            hover.dispose();
        }
        double cx = layout.close.getCenterX();
        double cy = layout.close.getCenterY();
        double half = CLOSE_ICON_SIZE / 2.0;
        Color glyph = closeHovered || closePressed
                ? palette.color(ColorRole.PRIMARY) : palette.color(ColorRole.MUTED);
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        gg.setColor(glyph);
        gg.setStroke(new BasicStroke(CLOSE_STROKE, BasicStroke.CAP_ROUND, BasicStroke.JOIN_ROUND));
        gg.draw(new Line2D.Double(cx - half, cy - half, cx + half, cy + half));
        gg.draw(new Line2D.Double(cx + half, cy - half, cx - half, cy + half));
        gg.dispose();
    }

    private static double clamp01(double value) {
        return Math.max(0.0, Math.min(1.0, value));
    }
}
