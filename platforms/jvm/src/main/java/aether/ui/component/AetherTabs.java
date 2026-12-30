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
import java.awt.Color;
import java.awt.Component;
import java.awt.Composite;
import java.awt.Container;
import java.awt.Cursor;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.Point;
import java.awt.event.ActionEvent;
import java.awt.event.FocusAdapter;
import java.awt.event.FocusEvent;
import java.awt.event.KeyEvent;
import java.awt.event.MouseAdapter;
import java.awt.event.MouseEvent;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;

/**
 * Native-painted tab strip with optional content panels. The tab list is a frosted container
 * surface that follows ContainerMode (OFF by default: no background, gradient, blur or
 * shadow while keeping layout, radius and tab states); the selected tab raises a
 * soft-shadowed surface with an accent underline while its selection animates with the
 * shared slow duration/ease curve (reduced motion jumps). Keyboard arrows, Home and End
 * move selection. No border and no inner shadow.
 */
public class AetherTabs extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** tokens.spacing[0] (4): tab list inner padding (Web .ae-tabs tablist padding 4 px). */
    private static final int TAB_PADDING = Tokens.SPACING[0];
    /** tokens.spacing[0] (4): gap between tabs (Web tablist gap 3 px). */
    private static final int TAB_GAP = Tokens.SPACING[0];
    /** tokens.spacing[2] (12): horizontal tab padding (Web .ae-tab 14 px). */
    private static final int TAB_HORIZONTAL_PADDING = Tokens.SPACING[2];
    /** tokens.spacing[6] (48): minimum tab width. */
    private static final int TAB_MIN_WIDTH = Tokens.SPACING[6];
    /** tokens.spacing[3] (16): gap between tab list and content (Web tabpanel padding-top 16 px). */
    private static final int CONTENT_GAP = Tokens.SPACING[3];
    /** Web .ae-tab::after underline width 18 px. */
    private static final int UNDERLINE_WIDTH = 18;
    /** Web .ae-tab::after underline height 3 px. */
    private static final int UNDERLINE_HEIGHT = 3;
    /** Web .ae-tab::after bottom offset 2 px. */
    private static final int UNDERLINE_BOTTOM = 2;
    /** Web .ae-tab selected scale start 0.94. */
    private static final double SELECTED_SCALE_START = 0.94;
    /** Web .ae-tab::after scaleX start 0.35. */
    private static final double UNDERLINE_SCALE_START = 0.35;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;

    private static final class Tab {
        final String label;
        final Component content;

        Tab(String label, Component content) {
            this.label = label;
            this.content = content;
        }
    }

    private final List<Tab> tabs = new ArrayList<>();
    private final InputMap navigationKeys = new InputMap();
    private Orientation orientation = Orientation.HORIZONTAL;
    private int selectedIndex = -1;
    private int hoverIndex = -1;
    private int pressedIndex = -1;

    private boolean mouseDown;
    private boolean keyboardFocus;
    private boolean showFocusRing;

    private double selectionProgress = 1.0;
    private long animationStartNanos;
    private int animationDurationMs;
    private Timer animationTimer;

    private final List<ChangeListener> changeListeners = new CopyOnWriteArrayList<>();

    public AetherTabs(AetherTheme theme) {
        this(theme, Orientation.HORIZONTAL);
    }

    public AetherTabs(AetherTheme theme, Orientation orientation) {
        super(theme);
        this.orientation = Objects.requireNonNull(orientation, "orientation");
        setLayout(null);
        setFocusable(true);
        getAccessibleContext().setAccessibleName("Tabs");
        installListeners();
    }

    public Orientation orientation() {
        return orientation;
    }

    public void setOrientation(Orientation orientation) {
        Orientation next = Objects.requireNonNull(orientation, "orientation");
        if (this.orientation == next) {
            return;
        }
        this.orientation = next;
        installKeyBindings();
        revalidate();
        repaint();
    }

    public void setOrientation(String orientationKey) {
        setOrientation(Orientation.fromKey(orientationKey));
    }

    public boolean isVertical() {
        return orientation == Orientation.VERTICAL;
    }

    private void installListeners() {
        MouseAdapter mouse = new MouseAdapter() {
            @Override
            public void mouseEntered(MouseEvent e) {
                updateHover(e.getPoint());
            }

            @Override
            public void mouseExited(MouseEvent e) {
                hoverIndex = -1;
                mouseDown = false;
                pressedIndex = -1;
                repaint();
            }

            @Override
            public void mouseMoved(MouseEvent e) {
                updateHover(e.getPoint());
            }

            @Override
            public void mousePressed(MouseEvent e) {
                if (!isEnabled() || e.getButton() != MouseEvent.BUTTON1) {
                    return;
                }
                mouseDown = true;
                keyboardFocus = false;
                pressedIndex = tabIndexAt(e.getPoint());
                requestFocusInWindow();
                repaint();
            }

            @Override
            public void mouseReleased(MouseEvent e) {
                if (e.getButton() != MouseEvent.BUTTON1) {
                    return;
                }
                boolean wasDown = mouseDown;
                int released = tabIndexAt(e.getPoint());
                mouseDown = false;
                pressedIndex = -1;
                if (wasDown && released >= 0 && released != selectedIndex && isEnabled()) {
                    setSelectedIndex(released);
                }
                repaint();
            }
        };
        addMouseListener(mouse);
        addMouseMotionListener(mouse);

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

        // Keep application shortcuts in the component's local map, ahead of ours.
        InputMap focused = getInputMap(JComponent.WHEN_FOCUSED);
        navigationKeys.setParent(focused.getParent());
        focused.setParent(navigationKeys);
        installKeyBindings();
    }

    private void installKeyBindings() {
        InputMap inputMap = navigationKeys;
        ActionMap actionMap = getActionMap();
        inputMap.clear();
        int prevKey = isVertical() ? KeyEvent.VK_UP : KeyEvent.VK_LEFT;
        int nextKey = isVertical() ? KeyEvent.VK_DOWN : KeyEvent.VK_RIGHT;
        bindKey(inputMap, actionMap, prevKey, "aether-prev", () -> moveSelection(-1));
        bindKey(inputMap, actionMap, nextKey, "aether-next", () -> moveSelection(1));
        bindKey(inputMap, actionMap, KeyEvent.VK_HOME, "aether-first", () -> selectIfAvailable(0));
        bindKey(inputMap, actionMap, KeyEvent.VK_END, "aether-last",
                () -> selectIfAvailable(tabs.size() - 1));
    }

    private void bindKey(InputMap inputMap, ActionMap actionMap, int keyCode, String name,
            Runnable action) {
        inputMap.put(KeyStroke.getKeyStroke(keyCode, 0, false), name);
        actionMap.put(name, new AbstractAction() {
            @Override
            public void actionPerformed(ActionEvent e) {
                if (AetherTabs.this.isEnabled()) {
                    action.run();
                }
            }
        });
    }

    private void selectIfAvailable(int index) {
        if (index >= 0 && index < tabs.size() && index != selectedIndex) {
            setSelectedIndex(index);
        }
    }

    private void moveSelection(int delta) {
        if (tabs.isEmpty()) {
            return;
        }
        int current = selectedIndex < 0 ? 0 : selectedIndex;
        int next = (current + delta + tabs.size()) % tabs.size();
        selectIfAvailable(next);
    }

    private void updateHover(Point point) {
        if (!isEnabled()) {
            return;
        }
        int index = tabIndexAt(point);
        if (index != hoverIndex) {
            hoverIndex = index;
            repaint();
        }
    }

    public int addTab(String label) {
        return addTab(label, null);
    }

    public int addTab(String label, Component content) {
        Tab tab = new Tab(Objects.requireNonNullElse(label, ""), content);
        tabs.add(tab);
        if (content != null) {
            add(content);
            content.setVisible(false);
        }
        int index = tabs.size() - 1;
        if (selectedIndex < 0) {
            selectedIndex = index;
            updateContentVisibility();
        }
        revalidate();
        repaint();
        return index;
    }

    public int tabCount() {
        return tabs.size();
    }

    public String tabLabel(int index) {
        return tabs.get(index).label;
    }

    public int selectedIndex() {
        return selectedIndex;
    }

    public String selectedLabel() {
        return selectedIndex >= 0 && selectedIndex < tabs.size() ? tabs.get(selectedIndex).label : "";
    }

    public void setSelectedIndex(int index) {
        setSelectedIndex(index, true);
    }

    public void setSelectedIndex(int index, boolean animate) {
        if (index < 0 || index >= tabs.size()) {
            throw new IllegalArgumentException("Tab index out of range: " + index);
        }
        if (index == selectedIndex) {
            if (!animate) {
                setSelectedIndexImmediate(index);
            }
            return;
        }
        selectedIndex = index;
        updateContentVisibility();
        fireStateChanged();
        if (!animate || theme().reducedMotion()) {
            cancelAnimation();
            selectionProgress = 1.0;
            repaint();
        } else {
            startSelectionAnimation();
        }
    }

    public void setSelectedIndexImmediate(int index) {
        if (index < 0 || index >= tabs.size()) {
            throw new IllegalArgumentException("Tab index out of range: " + index);
        }
        boolean changed = index != selectedIndex;
        cancelAnimation();
        selectedIndex = index;
        selectionProgress = 1.0;
        updateContentVisibility();
        if (changed) {
            fireStateChanged();
        }
        repaint();
    }

    public double selectionProgress() {
        return selectionProgress;
    }

    /** Directly positions the selection transition for deterministic rendering/tests. */
    public void setSelectionProgress(double progress) {
        cancelAnimation();
        this.selectionProgress = Math.max(0.0, Math.min(1.0, progress));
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
        getAccessibleContext().setAccessibleDescription(selectedLabel());
    }

    private void cancelAnimation() {
        if (animationTimer != null) {
            animationTimer.stop();
            animationTimer = null;
        }
    }

    private void startSelectionAnimation() {
        cancelAnimation();
        selectionProgress = 0.0;
        animationDurationMs = Math.max(1, Motion.slowMs(false));
        animationStartNanos = System.nanoTime();
        animationTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - animationStartNanos) / 1_000_000.0;
            double raw = elapsed / animationDurationMs;
            if (raw >= 1.0) {
                selectionProgress = 1.0;
                ((Timer) e.getSource()).stop();
                animationTimer = null;
            } else {
                selectionProgress = Easing.ease(raw);
            }
            repaint();
        });
        animationTimer.setCoalesce(true);
        animationTimer.start();
    }

    private void updateContentVisibility() {
        for (int i = 0; i < tabs.size(); i++) {
            Component content = tabs.get(i).content;
            if (content != null) {
                content.setVisible(i == selectedIndex);
            }
        }
        revalidate();
        repaint();
    }

    private Font tabFont() {
        return Typography.bold(Typography.Role.CONTROL);
    }

    private int tabListHeight() {
        return theme().density().controlHeight();
    }

    private int tabHeight() {
        return tabListHeight() - TAB_PADDING * 2;
    }

    private int tabWidth(int index) {
        FontMetrics metrics = getFontMetrics(tabFont());
        return Math.max(TAB_MIN_WIDTH,
                metrics.stringWidth(tabs.get(index).label) + TAB_HORIZONTAL_PADDING * 2);
    }

    private int tabListWidth() {
        if (tabs.isEmpty()) {
            return TAB_PADDING * 2;
        }
        if (isVertical()) {
            return TAB_PADDING * 2 + uniformTabWidth();
        }
        int width = TAB_PADDING * 2 + TAB_GAP * (tabs.size() - 1);
        for (int i = 0; i < tabs.size(); i++) {
            width += tabWidth(i);
        }
        return width;
    }

    private int uniformTabWidth() {
        int width = 0;
        for (int i = 0; i < tabs.size(); i++) {
            width = Math.max(width, tabWidth(i));
        }
        return width;
    }

    private int verticalTabListHeight() {
        if (tabs.isEmpty()) {
            return TAB_PADDING * 2;
        }
        return TAB_PADDING * 2 + tabs.size() * tabHeight() + (tabs.size() - 1) * TAB_GAP;
    }

    private boolean hasContent() {
        for (int i = 0; i < tabs.size(); i++) {
            if (tabs.get(i).content != null) {
                return true;
            }
        }
        return false;
    }

    private int listWidthFor(int width) {
        int maxList = Math.max(0, width - AetherPainter.CONTROL_CHROME * 2);
        if (!isVertical()) {
            return Math.min(tabListWidth(), maxList);
        }
        if (hasContent()) {
            // Leave at least half the usable width for content on narrow panels.
            int available = Math.max(0, maxList - CONTENT_GAP);
            maxList = Math.max(available / 2, available - 2 * TAB_MIN_WIDTH);
        }
        return Math.min(tabListWidth(), maxList);
    }

    private int verticalTabWidthFor(int listWidth) {
        return Math.max(0, Math.min(uniformTabWidth(), listWidth - TAB_PADDING * 2));
    }

    private RoundRectangle2D.Double tabRect(int index, double radius) {
        if (isVertical()) {
            int listWidth = listWidthFor(getWidth());
            int width = verticalTabWidthFor(listWidth);
            double y = AetherPainter.CONTROL_CHROME + TAB_PADDING;
            for (int i = 0; i < index; i++) {
                y += tabHeight() + TAB_GAP;
            }
            return AetherPainter.rounded(AetherPainter.CONTROL_CHROME + TAB_PADDING, y,
                    width, tabHeight(), radius);
        }
        double x = AetherPainter.CONTROL_CHROME + TAB_PADDING;
        for (int i = 0; i < index; i++) {
            x += tabWidth(i) + TAB_GAP;
        }
        return AetherPainter.rounded(x, AetherPainter.CONTROL_CHROME + TAB_PADDING,
                tabWidth(index), tabHeight(), radius);
    }

    private int tabIndexAt(Point point) {
        if (point == null || tabs.isEmpty()) {
            return -1;
        }
        int listWidth = listWidthFor(getWidth());
        int listHeight = isVertical() ? verticalTabListHeight() : tabListHeight();
        if (point.x < AetherPainter.CONTROL_CHROME
                || point.x > AetherPainter.CONTROL_CHROME + listWidth) {
            return -1;
        }
        if (point.y < AetherPainter.CONTROL_CHROME
                || point.y > AetherPainter.CONTROL_CHROME + listHeight) {
            return -1;
        }
        for (int i = 0; i < tabs.size(); i++) {
            if (tabRect(i, 0.0).contains(point)) {
                return i;
            }
        }
        return -1;
    }

    @Override
    public void doLayout() {
        int contentX;
        int contentY;
        int contentWidth;
        int contentHeight;
        if (isVertical()) {
            int listWidth = listWidthFor(getWidth());
            contentX = AetherPainter.CONTROL_CHROME + listWidth + CONTENT_GAP;
            contentY = AetherPainter.CONTROL_CHROME;
            contentWidth = Math.max(0, getWidth() - contentX - AetherPainter.CONTROL_CHROME);
            contentHeight = Math.max(0, getHeight() - AetherPainter.CONTROL_CHROME * 2);
        } else {
            contentY = AetherPainter.CONTROL_CHROME + tabListHeight() + CONTENT_GAP;
            contentX = AetherPainter.CONTROL_CHROME;
            contentWidth = Math.max(0, getWidth() - contentX * 2);
            contentHeight = Math.max(0, getHeight() - contentY - AetherPainter.CONTROL_CHROME);
        }
        for (int i = 0; i < tabs.size(); i++) {
            Component content = tabs.get(i).content;
            if (content == null) {
                continue;
            }
            boolean visible = i == selectedIndex;
            content.setVisible(visible);
            if (visible) {
                content.setBounds(contentX, contentY, contentWidth, contentHeight);
                if (content instanceof Container container) {
                    container.doLayout();
                }
            }
        }
    }

    @Override
    public Dimension getPreferredSize() {
        int contentWidth = 0;
        int contentHeight = 0;
        boolean anyContent = false;
        for (int i = 0; i < tabs.size(); i++) {
            Component content = tabs.get(i).content;
            if (content != null) {
                anyContent = true;
                Dimension preferred = content.getPreferredSize();
                contentWidth = Math.max(contentWidth, preferred.width);
                contentHeight = Math.max(contentHeight, preferred.height);
            }
        }
        if (isVertical()) {
            int listWidth = tabListWidth();
            int listHeight = verticalTabListHeight();
            int width = AetherPainter.CONTROL_CHROME * 2 + listWidth
                    + (anyContent ? CONTENT_GAP + contentWidth : 0);
            int height = AetherPainter.CONTROL_CHROME * 2 + Math.max(listHeight, contentHeight);
            return new Dimension(width, height);
        }
        int width = AetherPainter.CONTROL_CHROME * 2 + Math.max(tabListWidth(), contentWidth);
        int height = AetherPainter.CONTROL_CHROME * 2 + tabListHeight()
                + (contentHeight > 0 ? CONTENT_GAP + contentHeight : 0);
        return new Dimension(width, height);
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        if (!enabled) {
            hoverIndex = -1;
            pressedIndex = -1;
            mouseDown = false;
            cancelAnimation();
            selectionProgress = 1.0;
        }
        setCursor(Cursor.getPredefinedCursor(enabled ? Cursor.HAND_CURSOR : Cursor.DEFAULT_CURSOR));
        repaint();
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

    private void paintContent(Graphics2D g2, int width, int height) {
        if (tabs.isEmpty()) {
            return;
        }
        SurfaceStyle style = resolveSurfaceStyle();
        Palette palette = palette();
        ThemeMode mode = theme().themeMode();
        double radius = effectiveRadius(RadiusShape.CONTROL);
        int listHeight = isVertical() ? verticalTabListHeight() : tabListHeight();
        int listWidth = listWidthFor(width);
        if (listWidth <= 0) {
            return;
        }
        RoundRectangle2D.Double listShape = AetherPainter.insetRounded(
                new Rectangle2D.Double(0, 0, listWidth + AetherPainter.CONTROL_CHROME * 2,
                        listHeight + AetherPainter.CONTROL_CHROME * 2),
                AetherPainter.CONTROL_CHROME, radius);

        if (isContainerSurfaceVisible()) {
            AetherPainter.paintSoftShadow(g2, listShape, radius,
                    Tokens.shadowDirectional(mode), theme());
            AetherPainter.paintGlassSurface(g2, listShape, theme(), style,
                    palette.color(ColorRole.SURFACE), palette.color(ColorRole.MIST),
                    palette.color(ColorRole.PEACH), style.fillOpacity(), true);
        }

        double tabRadius = Math.min(effectiveRadius(RadiusShape.MICRO), tabHeight() / 2.0);
        boolean focusVisible = isFocusRingVisible();
        Color accent = palette.color(ColorRole.PRIMARY);
        int focusIndex = selectedIndex >= 0 ? selectedIndex : (hoverIndex >= 0 ? hoverIndex : -1);

        double progress = Math.max(0.0, Math.min(1.0, selectionProgress));
        Font font = tabFont();
        Color accentColor = palette.color(ColorRole.PRIMARY);
        Color textColor = palette.color(ColorRole.TEXT);
        Color mutedColor = palette.color(ColorRole.MUTED);

        for (int i = 0; i < tabs.size(); i++) {
            RoundRectangle2D.Double tabRect = tabRect(i, tabRadius);
            if (isVertical()) {
                if (tabRect.getY() > AetherPainter.CONTROL_CHROME + listHeight) {
                    break;
                }
            } else if (tabRect.getX() > AetherPainter.CONTROL_CHROME + listWidth) {
                break;
            }
            Tab tab = tabs.get(i);
            boolean selected = i == selectedIndex;
            boolean hovered = i == hoverIndex && !selected;
            boolean pressed = i == pressedIndex;

            if (hovered || pressed) {
                Graphics2D hover = (Graphics2D) g2.create();
                AetherPainter.enableQuality(hover);
                hover.clip(listShape);
                hover.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST),
                        pressed ? style.pressedOverlayOpacity() : style.hoverOpacity()));
                hover.fill(tabRect);
                hover.dispose();
            }

            if (selected) {
                double scale = SELECTED_SCALE_START + (1.0 - SELECTED_SCALE_START) * progress;
                RoundRectangle2D.Double selectedRect = scaleAroundCenter(tabRect, scale);
                Composite old = g2.getComposite();
                g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER,
                        (float) Math.max(0.0, Math.min(1.0, progress))));
                ShadowSpec selectedShadow = Tokens.shadows(mode).get(0);
                AetherPainter.paintSoftShadow(g2, selectedRect, tabRadius, selectedShadow, theme());
                AetherPainter.paintGlassSurface(g2, selectedRect, theme(), style,
                        palette.color(ColorRole.SURFACE), palette.color(ColorRole.MIST),
                        palette.color(ColorRole.PEACH), style.fillOpacity(), true);
                g2.setComposite(old);

                double lineWidth = UNDERLINE_WIDTH
                        * (UNDERLINE_SCALE_START + (1.0 - UNDERLINE_SCALE_START) * progress);
                lineWidth = Math.min(lineWidth, Math.max(2.0, tabRect.getWidth() - 4.0));
                RoundRectangle2D.Double underline = AetherPainter.rounded(
                        tabRect.getCenterX() - lineWidth / 2.0,
                        tabRect.getMaxY() - UNDERLINE_HEIGHT - UNDERLINE_BOTTOM,
                        lineWidth, UNDERLINE_HEIGHT, UNDERLINE_HEIGHT / 2.0);
                Graphics2D underlineGraphics = (Graphics2D) g2.create();
                AetherPainter.enableQuality(underlineGraphics);
                underlineGraphics.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER,
                        (float) Math.max(0.0, Math.min(1.0, progress))));
                underlineGraphics.setColor(accentColor);
                underlineGraphics.fill(underline);
                underlineGraphics.dispose();

                Color selectedText = AetherColors.mix(mutedColor, textColor, progress);
                drawTabLabel(g2, tab.label, font, selectedText, tabRect);
            } else {
                drawTabLabel(g2, tab.label, font, hovered ? textColor : mutedColor, tabRect);
            }
        }

        if (focusVisible && focusIndex >= 0) {
            AetherPainter.paintFocusRing(g2, tabRect(focusIndex, tabRadius), tabRadius, accent, theme());
        }
    }

    private void drawTabLabel(Graphics2D g2, String text, Font font, Color color,
            java.awt.Shape bounds) {
        Graphics2D clipped = (Graphics2D) g2.create();
        AetherPainter.enableQuality(clipped);
        clipped.clip(bounds);
        int labelWidth = Math.max(0, bounds.getBounds().width - 2 * TAB_PADDING);
        String label = AetherContentSupport.ellipsize(getFontMetrics(font), text, labelWidth);
        AetherPainter.drawCenteredText(clipped, label, font, color, bounds);
        clipped.dispose();
    }
}
