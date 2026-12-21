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
import aether.ui.token.SurfaceMode;
import aether.ui.token.Tokens;
import aether.ui.token.TransparencyLevel;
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
import java.awt.Composite;
import java.awt.Cursor;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.Point;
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
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;

/**
 * Overlay menu / vertical action list with selectable items.
 * Supports item labels, disabled and non-selectable items, hover / keyboard focus /
 * selected rows, keyboard navigation helpers (arrows, Home/End, Enter/Space, Escape)
 * and open/selection/hover transitions using shared motion tokens.
 * As an overlay it keeps its own frosted surface regardless of ContainerMode and honours
 * local surface/transparency/radius overrides. No solid border and no inner shadow.
 */
public class AetherMenu extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** Web .ae-menu > button min-height 36px. */
    public static final int ROW_HEIGHT = 36;
    /** Web .ae-menu padding 6px. */
    public static final int MENU_PADDING = 6;
    /** Web .ae-menu min-width 192px (tokens.spacing[6] × 4). */
    public static final int MENU_MIN_WIDTH = Tokens.SPACING[6] * 4;
    /** Web .ae-menu max-height 320px. */
    public static final int MAX_MENU_HEIGHT = 320;
    /** tokens.spacing[2] (12): right inset for item text. */
    private static final int ITEM_RIGHT_PADDING = Tokens.SPACING[2];
    /** tokens.spacing[2] + tokens.spacing[1] (12 + 8 = 20): item text left inset leaving room for the accent bar. */
    private static final int TEXT_LEFT_INSET = Tokens.SPACING[2] + Tokens.SPACING[1];
    /** tokens.spacing[0] (4): selected accent bar inset from row left. */
    private static final int SELECTED_BAR_INSET = Tokens.SPACING[0];
    /** tokens.spacing[0] (4) - 1: selected accent bar width (Web 3px). */
    private static final int SELECTED_BAR_WIDTH = 3;
    /** tokens.spacing[4] (24): selected accent bar height. */
    private static final int SELECTED_BAR_HEIGHT = Tokens.SPACING[4];
    /** Web .ae-menu closed transform scale start 0.98. */
    private static final double MENU_SCALE_START = 0.98;
    /** Web .ae-menu closed translateY offset -4px. */
    private static final double MENU_OFFSET_Y = 4.0;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;
    /** Disabled item text alpha. */
    private static final double DISABLED_ITEM_ALPHA = 0.6;
    /** Soft primary tint over the selected item row. */
    private static final double SELECTED_ROW_TINT_ALPHA = 0.10;
    /** Hover overlay multiplier so the highlighted row stays legible on frosted glass. */
    private static final double HOVER_OVERLAY_SCALE = 1.5;

    private static final class Item {
        final String label;
        boolean enabled;
        boolean selectable;

        Item(String label, boolean enabled, boolean selectable) {
            this.label = label;
            this.enabled = enabled;
            this.selectable = selectable;
        }
    }

    private final List<Item> items = new ArrayList<>();
    private final List<ChangeListener> changeListeners = new CopyOnWriteArrayList<>();
    private final List<ActionListener> actionListeners = new CopyOnWriteArrayList<>();

    private int selectedIndex = -1;
    private int highlightedIndex = -1;
    private int hoverIndex = -1;
    private int pressedIndex = -1;
    private int scrollOffset;

    private boolean open = true;
    private boolean keyboardFocus;
    private boolean showFocusRing;
    private boolean mouseDown;

    private double openProgress = 1.0;
    private double openStart;
    private double openTarget;
    private long openStartNanos;
    private int openDurationMs;
    private Timer openTimer;

    private double selectionProgress = 1.0;
    private double selectionStart;
    private double selectionTarget;
    private long selectionStartNanos;
    private int selectionDurationMs;
    private Timer selectionTimer;

    private double hoverProgress;
    private double hoverStart;
    private double hoverTarget;
    private long hoverStartNanos;
    private int hoverDurationMs;
    private Timer hoverTimer;

    public AetherMenu(AetherTheme theme) {
        super(theme);
        setFocusable(true);
        setCursor(Cursor.getPredefinedCursor(Cursor.HAND_CURSOR));
        getAccessibleContext().setAccessibleName("Menu");
        getAccessibleContext().setAccessibleDescription("Aether menu");
        installListeners();
    }

    private void installListeners() {
        MouseAdapter mouse = new MouseAdapter() {
            @Override
            public void mouseEntered(MouseEvent e) {
                updateHover(e.getPoint());
            }

            @Override
            public void mouseMoved(MouseEvent e) {
                updateHover(e.getPoint());
            }

            @Override
            public void mouseExited(MouseEvent e) {
                hoverIndex = -1;
                mouseDown = false;
                pressedIndex = -1;
                animateHover(0.0);
                repaint();
            }

            @Override
            public void mousePressed(MouseEvent e) {
                if (!isEnabled() || e.getButton() != MouseEvent.BUTTON1) {
                    return;
                }
                mouseDown = true;
                keyboardFocus = false;
                pressedIndex = rowIndexAt(e.getPoint());
                requestFocusInWindow();
                repaint();
            }

            @Override
            public void mouseReleased(MouseEvent e) {
                if (e.getButton() != MouseEvent.BUTTON1) {
                    return;
                }
                boolean wasDown = mouseDown;
                int pressed = pressedIndex;
                int released = rowIndexAt(e.getPoint());
                mouseDown = false;
                pressedIndex = -1;
                if (wasDown && pressed >= 0 && released == pressed && pressed < items.size()
                        && items.get(pressed).enabled) {
                    highlightedIndex = pressed;
                    activateIndex(pressed);
                }
                repaint();
            }
        };
        addMouseListener(mouse);
        addMouseMotionListener(mouse);
        addMouseWheelListener(e -> {
            if (isEnabled()) {
                scrollBy(e.getWheelRotation() * ROW_HEIGHT);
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
        bindKey(inputMap, actionMap, KeyEvent.VK_UP, "aether-prev", () -> moveHighlight(-1));
        bindKey(inputMap, actionMap, KeyEvent.VK_DOWN, "aether-next", () -> moveHighlight(1));
        bindKey(inputMap, actionMap, KeyEvent.VK_HOME, "aether-first", this::highlightFirstEnabled);
        bindKey(inputMap, actionMap, KeyEvent.VK_END, "aether-last", this::highlightLastEnabled);
        bindKey(inputMap, actionMap, KeyEvent.VK_ENTER, "aether-activate", this::activateHighlighted);
        bindKey(inputMap, actionMap, KeyEvent.VK_SPACE, "aether-activate", this::activateHighlighted);
        bindKey(inputMap, actionMap, KeyEvent.VK_ESCAPE, "aether-close", () -> {
            if (open) {
                setOpen(false);
            }
        });
    }

    private void bindKey(InputMap inputMap, ActionMap actionMap, int keyCode, String name, Runnable action) {
        inputMap.put(KeyStroke.getKeyStroke(keyCode, 0, false), name);
        actionMap.put(name, new AbstractAction() {
            @Override
            public void actionPerformed(ActionEvent e) {
                if (AetherMenu.this.isEnabled()) {
                    action.run();
                }
            }
        });
    }

    // ------------------------------------------------------------------ items & selection

    public int addItem(String label) {
        return addItem(label, true, true);
    }

    public int addItem(String label, boolean enabled) {
        return addItem(label, enabled, true);
    }

    public int addItem(String label, boolean enabled, boolean selectable) {
        items.add(new Item(Objects.requireNonNullElse(label, ""), enabled, selectable));
        revalidate();
        repaint();
        return items.size() - 1;
    }

    public int itemCount() {
        return items.size();
    }

    public String itemLabel(int index) {
        return items.get(index).label;
    }

    public boolean isItemEnabled(int index) {
        return items.get(index).enabled;
    }

    public void setItemEnabled(int index, boolean enabled) {
        items.get(index).enabled = enabled;
        if (!enabled) {
            if (hoverIndex == index) {
                hoverIndex = -1;
                animateHover(0.0);
            }
            if (highlightedIndex == index) {
                highlightedIndex = -1;
            }
        }
        repaint();
    }

    public boolean isItemSelectable(int index) {
        return items.get(index).selectable;
    }

    public void setItemSelectable(int index, boolean selectable) {
        items.get(index).selectable = selectable;
        if (!selectable && selectedIndex == index) {
            selectedIndex = -1;
            cancelSelectionTimer();
            selectionProgress = 1.0;
            updateAccessible();
            fireStateChanged();
        }
        repaint();
    }

    public int selectedIndex() {
        return selectedIndex;
    }

    public String selectedLabel() {
        return selectedIndex >= 0 && selectedIndex < items.size() ? items.get(selectedIndex).label : "";
    }

    public void clearSelection() {
        setSelectedIndex(-1);
    }

    private void validateSelectableIndex(int index) {
        if (index < -1 || index >= items.size()) {
            throw new IllegalArgumentException("Item index out of range: " + index);
        }
        if (index >= 0 && !items.get(index).selectable) {
            throw new IllegalArgumentException("Item is not selectable: " + index);
        }
    }

    public void setSelectedIndex(int index) {
        validateSelectableIndex(index);
        if (index == selectedIndex) {
            return;
        }
        selectedIndex = index;
        updateAccessible();
        if (index < 0 || theme().reducedMotion()) {
            cancelSelectionTimer();
            selectionProgress = 1.0;
        } else {
            startSelectionAnimation();
        }
        fireStateChanged();
        repaint();
    }

    public void setSelectedIndexImmediate(int index) {
        validateSelectableIndex(index);
        boolean changed = index != selectedIndex;
        cancelSelectionTimer();
        selectedIndex = index;
        selectionProgress = 1.0;
        updateAccessible();
        if (changed) {
            fireStateChanged();
        }
        repaint();
    }

    public int highlightedIndex() {
        return highlightedIndex;
    }

    /** Public navigation helper: explicitly positions the keyboard highlight. */
    public void setHighlightedIndex(int index) {
        if (index < -1 || index >= items.size()) {
            throw new IllegalArgumentException("Item index out of range: " + index);
        }
        highlightedIndex = index;
        ensureHighlightVisible();
        repaint();
    }

    /** Moves the keyboard highlight by delta, wrapping and skipping disabled items. */
    public void moveHighlight(int delta) {
        if (items.isEmpty() || delta == 0) {
            return;
        }
        if (highlightedIndex < 0) {
            int start = delta > 0 ? 0 : items.size() - 1;
            for (int i = 0; i < items.size(); i++) {
                int candidate = ((start + delta * i) % items.size() + items.size()) % items.size();
                if (items.get(candidate).enabled) {
                    setHighlightedIndex(candidate);
                    return;
                }
            }
            return;
        }
        for (int step = 1; step <= items.size(); step++) {
            int candidate = ((highlightedIndex + delta * step) % items.size() + items.size())
                    % items.size();
            if (items.get(candidate).enabled) {
                setHighlightedIndex(candidate);
                return;
            }
        }
    }

    public void highlightFirstEnabled() {
        for (int i = 0; i < items.size(); i++) {
            if (items.get(i).enabled) {
                setHighlightedIndex(i);
                return;
            }
        }
    }

    public void highlightLastEnabled() {
        for (int i = items.size() - 1; i >= 0; i--) {
            if (items.get(i).enabled) {
                setHighlightedIndex(i);
                return;
            }
        }
    }

    /** Activates the highlighted item; disabled or missing items are ignored. */
    public boolean activateHighlighted() {
        if (highlightedIndex < 0 || highlightedIndex >= items.size()) {
            return false;
        }
        return activateIndex(highlightedIndex);
    }

    /** Activates one item: updates selection when selectable and notifies listeners. */
    public boolean activateIndex(int index) {
        if (!isEnabled() || !open || index < 0 || index >= items.size()) {
            return false;
        }
        Item item = items.get(index);
        if (!item.enabled) {
            return false;
        }
        boolean changed = false;
        if (item.selectable && index != selectedIndex) {
            selectedIndex = index;
            changed = true;
            updateAccessible();
            if (theme().reducedMotion()) {
                cancelSelectionTimer();
                selectionProgress = 1.0;
            } else {
                startSelectionAnimation();
            }
        }
        highlightedIndex = index;
        ensureHighlightVisible();
        ActionEvent event = new ActionEvent(this, ActionEvent.ACTION_PERFORMED, item.label);
        for (ActionListener listener : actionListeners) {
            listener.actionPerformed(event);
        }
        if (changed) {
            fireStateChanged();
        }
        repaint();
        return true;
    }

    public void addChangeListener(ChangeListener listener) {
        changeListeners.add(Objects.requireNonNull(listener, "listener"));
    }

    public void removeChangeListener(ChangeListener listener) {
        changeListeners.remove(listener);
    }

    public void addActionListener(ActionListener listener) {
        actionListeners.add(Objects.requireNonNull(listener, "listener"));
    }

    public void removeActionListener(ActionListener listener) {
        actionListeners.remove(listener);
    }

    private void fireStateChanged() {
        ChangeEvent event = new ChangeEvent(this);
        for (ChangeListener listener : changeListeners) {
            listener.stateChanged(event);
        }
    }

    private void updateAccessible() {
        String selected = selectedLabel();
        getAccessibleContext().setAccessibleDescription(selected.isEmpty()
                ? "Aether menu" : selected);
    }

    // ------------------------------------------------------------------ hover / open / transitions

    public int hoverIndex() {
        return hoverIndex;
    }

    /** Public helper: positions the hovered row and animates its emphasis. */
    public void setHoverIndex(int index) {
        if (index < -1 || index >= items.size()) {
            throw new IllegalArgumentException("Item index out of range: " + index);
        }
        hoverIndex = index;
        boolean active = index >= 0 && items.get(index).enabled;
        animateHover(active ? 1.0 : 0.0);
        repaint();
    }

    public double hoverProgress() {
        return hoverProgress;
    }

    /** Directly sets hover progress for deterministic rendering/tests. */
    public void setHoverProgress(double progress) {
        cancelHoverTimer();
        hoverProgress = clamp01(progress);
        repaint();
    }

    public double selectionProgress() {
        return selectionProgress;
    }

    /** Directly sets the selection transition progress for deterministic rendering/tests. */
    public void setSelectionProgress(double progress) {
        cancelSelectionTimer();
        selectionProgress = clamp01(progress);
        repaint();
    }

    public boolean isOpen() {
        return open;
    }

    public double openProgress() {
        return openProgress;
    }

    /** Directly sets the open transition progress for deterministic rendering/tests. */
    public void setOpenProgress(double progress) {
        cancelOpenTimer();
        openProgress = clamp01(progress);
        repaint();
    }

    public void setOpen(boolean open) {
        if (this.open == open) {
            return;
        }
        this.open = open;
        if (open) {
            if (items.isEmpty()) {
                cancelOpenTimer();
                openProgress = 1.0;
                repaint();
                return;
            }
            highlightedIndex = initialHighlight();
            scrollOffset = 0;
            ensureHighlightVisible();
            animateOpenProgress(1.0);
        } else {
            pressedIndex = -1;
            mouseDown = false;
            hoverIndex = -1;
            cancelHoverTimer();
            hoverProgress = 0.0;
            animateOpenProgress(0.0);
        }
        repaint();
    }

    public void setOpenImmediate(boolean open) {
        cancelOpenTimer();
        this.open = open;
        if (open) {
            highlightedIndex = initialHighlight();
            scrollOffset = 0;
            ensureHighlightVisible();
            openProgress = 1.0;
        } else {
            pressedIndex = -1;
            mouseDown = false;
            hoverIndex = -1;
            hoverProgress = 0.0;
            openProgress = 0.0;
        }
        repaint();
    }

    public boolean isFocusRingVisible() {
        return showFocusRing || keyboardFocus;
    }

    public void setShowFocusRing(boolean show) {
        this.showFocusRing = show;
        repaint();
    }

    public boolean isAnimating() {
        return (openTimer != null && openTimer.isRunning())
                || (selectionTimer != null && selectionTimer.isRunning())
                || (hoverTimer != null && hoverTimer.isRunning());
    }

    public int scrollOffset() {
        return scrollOffset;
    }

    private int initialHighlight() {
        if (selectedIndex >= 0 && selectedIndex < items.size()
                && items.get(selectedIndex).enabled) {
            return selectedIndex;
        }
        for (int i = 0; i < items.size(); i++) {
            if (items.get(i).enabled) {
                return i;
            }
        }
        return -1;
    }

    private int maxVisibleRows() {
        return Math.max(1, (MAX_MENU_HEIGHT - MENU_PADDING * 2) / ROW_HEIGHT);
    }

    private int visibleRowCount() {
        return Math.min(items.size(), maxVisibleRows());
    }

    private void ensureHighlightVisible() {
        if (highlightedIndex < 0) {
            return;
        }
        int rowsVisible = Math.max(1, visibleRowCount());
        int startRow = scrollOffset / ROW_HEIGHT;
        if (highlightedIndex < startRow) {
            scrollOffset = highlightedIndex * ROW_HEIGHT;
        } else if (highlightedIndex >= startRow + rowsVisible) {
            scrollOffset = (highlightedIndex - rowsVisible + 1) * ROW_HEIGHT;
        }
        clampScroll();
    }

    private void scrollBy(int delta) {
        scrollOffset += delta;
        clampScroll();
        repaint();
    }

    private void clampScroll() {
        int maxScroll = Math.max(0, (items.size() - Math.max(1, visibleRowCount())) * ROW_HEIGHT);
        scrollOffset = Math.max(0, Math.min(maxScroll, scrollOffset));
    }

    private void updateHover(Point point) {
        if (!isEnabled() || !open) {
            return;
        }
        int index = rowIndexAt(point);
        if (index >= 0 && !items.get(index).enabled) {
            index = -1;
        }
        if (index != hoverIndex) {
            hoverIndex = index;
            animateHover(index >= 0 ? 1.0 : 0.0);
            repaint();
        }
    }

    private int rowIndexAt(Point point) {
        if (point == null || items.isEmpty()) {
            return -1;
        }
        int chrome = AetherPainter.CONTROL_CHROME;
        int contentX = chrome + MENU_PADDING;
        int contentY = chrome + MENU_PADDING;
        int visualWidth = getWidth() - chrome * 2 - MENU_PADDING * 2;
        if (visualWidth <= 0 || point.x < contentX || point.x >= contentX + visualWidth) {
            return -1;
        }
        if (point.y < contentY) {
            return -1;
        }
        int row = (point.y - contentY + scrollOffset) / ROW_HEIGHT;
        if (row < 0 || row >= items.size()) {
            return -1;
        }
        int startRow = scrollOffset / ROW_HEIGHT;
        if (row < startRow || row >= startRow + visibleRowsForHeight()) {
            return -1;
        }
        return row;
    }

    private int visibleRowsForHeight() {
        int chrome = AetherPainter.CONTROL_CHROME;
        int visualHeight = Math.max(0, getHeight() - chrome * 2);
        int rows = (visualHeight - MENU_PADDING * 2) / ROW_HEIGHT;
        return Math.max(1, Math.min(items.size(), rows));
    }

    // ------------------------------------------------------------------ animations

    private void cancelOpenTimer() {
        if (openTimer != null) {
            openTimer.stop();
            openTimer = null;
        }
    }

    private void animateOpenProgress(double target) {
        double clamped = clamp01(target);
        if (Math.abs(openProgress - clamped) < 1e-4) {
            openProgress = clamped;
            cancelOpenTimer();
            repaint();
            return;
        }
        cancelOpenTimer();
        if (theme().reducedMotion()) {
            openProgress = clamped;
            repaint();
            return;
        }
        openStart = openProgress;
        openTarget = clamped;
        double distance = Math.abs(openTarget - openStart);
        openDurationMs = Math.max(1, (int) Math.round(Motion.SLOW_MS * distance));
        openStartNanos = System.nanoTime();
        openTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - openStartNanos) / 1_000_000.0;
            double raw = elapsed / openDurationMs;
            if (raw >= 1.0) {
                openProgress = openTarget;
                ((Timer) e.getSource()).stop();
                openTimer = null;
            } else {
                openProgress = openStart + (openTarget - openStart) * Easing.ease(raw);
            }
            repaint();
        });
        openTimer.setCoalesce(true);
        openTimer.start();
    }

    private void cancelSelectionTimer() {
        if (selectionTimer != null) {
            selectionTimer.stop();
            selectionTimer = null;
        }
    }

    private void startSelectionAnimation() {
        cancelSelectionTimer();
        selectionProgress = 0.0;
        selectionDurationMs = Math.max(1, Motion.slowMs(false));
        selectionStartNanos = System.nanoTime();
        selectionTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - selectionStartNanos) / 1_000_000.0;
            double raw = elapsed / selectionDurationMs;
            if (raw >= 1.0) {
                selectionProgress = 1.0;
                ((Timer) e.getSource()).stop();
                selectionTimer = null;
            } else {
                selectionProgress = Easing.ease(raw);
            }
            repaint();
        });
        selectionTimer.setCoalesce(true);
        selectionTimer.start();
    }

    private void cancelHoverTimer() {
        if (hoverTimer != null) {
            hoverTimer.stop();
            hoverTimer = null;
        }
    }

    private void animateHover(double target) {
        double clamped = clamp01(target);
        if (Math.abs(hoverProgress - clamped) < 1e-4) {
            hoverProgress = clamped;
            cancelHoverTimer();
            repaint();
            return;
        }
        cancelHoverTimer();
        if (theme().reducedMotion()) {
            hoverProgress = clamped;
            repaint();
            return;
        }
        hoverStart = hoverProgress;
        hoverTarget = clamped;
        double distance = Math.abs(hoverTarget - hoverStart);
        hoverDurationMs = Math.max(1, (int) Math.round(Motion.FAST_MS * distance));
        hoverStartNanos = System.nanoTime();
        hoverTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - hoverStartNanos) / 1_000_000.0;
            double raw = elapsed / hoverDurationMs;
            if (raw >= 1.0) {
                hoverProgress = hoverTarget;
                ((Timer) e.getSource()).stop();
                hoverTimer = null;
            } else {
                hoverProgress = hoverStart + (hoverTarget - hoverStart) * Easing.ease(raw);
            }
            repaint();
        });
        hoverTimer.setCoalesce(true);
        hoverTimer.start();
    }

    // ------------------------------------------------------------------ theme / state / sizing

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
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
        repaint();
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        if (!enabled) {
            hoverIndex = -1;
            pressedIndex = -1;
            mouseDown = false;
            keyboardFocus = false;
            cancelHoverTimer();
            hoverProgress = 0.0;
            cancelSelectionTimer();
            selectionProgress = 1.0;
            cancelOpenTimer();
            openProgress = open ? 1.0 : 0.0;
        }
        setCursor(Cursor.getPredefinedCursor(enabled ? Cursor.HAND_CURSOR : Cursor.DEFAULT_CURSOR));
        repaint();
    }

    @Override
    public Dimension getPreferredSize() {
        FontMetrics metrics = getFontMetrics(Typography.Role.CONTROL.font());
        int maxText = 0;
        for (Item item : items) {
            maxText = Math.max(maxText, metrics.stringWidth(item.label));
        }
        int visualWidth = Math.max(MENU_MIN_WIDTH,
                maxText + MENU_PADDING * 2 + TEXT_LEFT_INSET + ITEM_RIGHT_PADDING);
        int rows = Math.max(1, visibleRowCount());
        int visualHeight = Math.min(MAX_MENU_HEIGHT, rows * ROW_HEIGHT + MENU_PADDING * 2);
        int chrome = AetherPainter.CONTROL_CHROME;
        return new Dimension(visualWidth + chrome * 2, visualHeight + chrome * 2);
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

    private void paintContent(Graphics2D target, int width, int height) {
        double progress = clamp01(openProgress);
        if (progress <= 0.0) {
            return;
        }
        Graphics2D g2 = (Graphics2D) target.create();
        AetherPainter.enableQuality(g2);
        g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, (float) progress));
        g2.translate(0, -MENU_OFFSET_Y * (1.0 - progress));
        double scale = MENU_SCALE_START + (1.0 - MENU_SCALE_START) * progress;
        if (Math.abs(scale - 1.0) > 1e-4) {
            g2.scale(scale, scale);
        }

        SurfaceStyle style = resolveSurfaceStyle();
        Palette palette = palette();
        int chrome = AetherPainter.CONTROL_CHROME;
        double radius = effectiveRadius(RadiusShape.CONTROL);
        RoundRectangle2D.Double shape = AetherPainter.insetRounded(
                new Rectangle2D.Double(0, 0, width, height), chrome, radius);
        AetherPainter.paintShadows(g2, shape, radius,
                Tokens.shadowsFloat(theme().themeMode()), theme());
        AetherPainter.paintGlassSurface(g2, shape, theme(), style,
                palette.color(ColorRole.SURFACE), palette.color(ColorRole.MIST),
                palette.color(ColorRole.PEACH), style.fillOpacity(), true);

        Graphics2D rowsGraphics = (Graphics2D) g2.create();
        AetherPainter.enableQuality(rowsGraphics);
        rowsGraphics.clip(shape);
        double rowX = shape.getX() + MENU_PADDING;
        double rowWidth = Math.max(0.0, shape.getWidth() - MENU_PADDING * 2);
        double rowRadius = Math.min(effectiveRadius(RadiusShape.MICRO), ROW_HEIGHT / 2.0);
        double hoverAlpha = Math.min(1.0, style.hoverOpacity() * HOVER_OVERLAY_SCALE);
        double selection = clamp01(selectionProgress);
        int startRow = scrollOffset / ROW_HEIGHT;
        int endRow = Math.min(items.size(), startRow + visibleRowsForHeight() + 1);
        Font font = Typography.Role.CONTROL.font();
        boolean focusVisible = isFocusRingVisible();
        for (int i = startRow; i < endRow; i++) {
            Item item = items.get(i);
            double rowY = shape.getY() + MENU_PADDING + i * ROW_HEIGHT - scrollOffset;
            RoundRectangle2D.Double row = AetherPainter.rounded(rowX, rowY, rowWidth,
                    ROW_HEIGHT, rowRadius);
            boolean selected = i == selectedIndex;
            boolean highlighted = i == highlightedIndex && item.enabled;
            boolean hovered = i == hoverIndex && item.enabled;
            if (selected) {
                rowsGraphics.setColor(AetherColors.withAlpha(palette.color(ColorRole.PRIMARY),
                        SELECTED_ROW_TINT_ALPHA * selection));
                rowsGraphics.fill(row);
            }
            double rowHover = Math.max(hovered ? clamp01(hoverProgress) : 0.0,
                    highlighted ? 1.0 : 0.0);
            if (rowHover > 0.0) {
                rowsGraphics.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST),
                        hoverAlpha * rowHover));
                rowsGraphics.fill(row);
            }
            if (selected && selection > 0.0) {
                double barHeight = SELECTED_BAR_HEIGHT * selection;
                double barY = rowY + (ROW_HEIGHT - barHeight) / 2.0;
                RoundRectangle2D.Double bar = AetherPainter.rounded(
                        rowX + SELECTED_BAR_INSET, barY, SELECTED_BAR_WIDTH,
                        barHeight, SELECTED_BAR_WIDTH / 2.0);
                rowsGraphics.setColor(AetherColors.withAlpha(palette.color(ColorRole.PRIMARY),
                        selection));
                rowsGraphics.fill(bar);
            }
            Color textColor;
            if (!item.enabled) {
                textColor = AetherColors.withAlpha(palette.color(ColorRole.MUTED),
                        DISABLED_ITEM_ALPHA);
            } else if (selected || highlighted || hovered) {
                textColor = palette.color(ColorRole.PRIMARY);
            } else {
                textColor = palette.color(ColorRole.TEXT);
            }
            double textX = rowX + TEXT_LEFT_INSET;
            AetherPainter.drawTextLeft(rowsGraphics, item.label, font, textColor, textX,
                    new Rectangle2D.Double(rowX, rowY, rowWidth, ROW_HEIGHT), true);
        }
        rowsGraphics.dispose();

        if (focusVisible) {
            Color accent = palette.color(ColorRole.PRIMARY);
            if (highlightedIndex >= 0 && highlightedIndex < items.size()
                    && highlightedIndex >= startRow && highlightedIndex < endRow) {
                double rowY = shape.getY() + MENU_PADDING
                        + highlightedIndex * ROW_HEIGHT - scrollOffset;
                RoundRectangle2D.Double focusRow = AetherPainter.rounded(rowX, rowY,
                        rowWidth, ROW_HEIGHT, rowRadius);
                AetherPainter.paintFocusRing(g2, focusRow, rowRadius, accent, theme());
            } else {
                AetherPainter.paintFocusRing(g2, shape, radius, accent, theme());
            }
        }
        g2.dispose();
    }

    private static double clamp01(double value) {
        return Math.max(0.0, Math.min(1.0, value));
    }
}
