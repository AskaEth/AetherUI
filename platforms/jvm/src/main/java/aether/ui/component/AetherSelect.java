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
import aether.ui.token.SurfaceMode;
import aether.ui.token.Tokens;
import aether.ui.token.TransparencyLevel;
import aether.ui.token.Typography;

import javax.swing.AbstractAction;
import javax.swing.ActionMap;
import javax.swing.BorderFactory;
import javax.swing.InputMap;
import javax.swing.JComponent;
import javax.swing.JPanel;
import javax.swing.JPopupMenu;
import javax.swing.KeyStroke;
import javax.swing.Timer;
import javax.swing.event.ChangeEvent;
import javax.swing.event.ChangeListener;
import javax.swing.event.PopupMenuEvent;
import javax.swing.event.PopupMenuListener;
import java.awt.AlphaComposite;
import java.awt.BasicStroke;
import java.awt.Color;
import java.awt.Composite;
import java.awt.Cursor;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.GraphicsEnvironment;
import java.awt.Point;
import java.awt.Rectangle;
import java.awt.event.ActionEvent;
import java.awt.event.FocusAdapter;
import java.awt.event.FocusEvent;
import java.awt.event.InputEvent;
import java.awt.event.KeyEvent;
import java.awt.event.MouseAdapter;
import java.awt.event.MouseEvent;
import java.awt.geom.Path2D;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;

/**
 * Option selector with a native-painted closed field and a frosted dropdown list.
 * Supports placeholder, mouse and keyboard selection (arrows, Home/End, Enter/Space,
 * Escape), disabled control and disabled options, plus local surface/transparency/radius
 * overrides. The dropdown is a lightweight Swing popup when hosted in a window and can
 * also be rendered headlessly through {@link #dropdownComponent()} for host overlays and
 * verification. Hover, focus and open emphasis animate with shared motion tokens.
 */
public class AetherSelect extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** Web .ae-menu > button min-height 36px. */
    public static final int ROW_HEIGHT = 36;
    /** Web .ae-menu padding 6px. */
    public static final int MENU_PADDING = 6;
    /** Web .ae-menu min-width 192px (tokens.spacing[6] × 4). */
    public static final int MENU_MIN_WIDTH = Tokens.SPACING[6] * 4;
    /** Web .ae-menu max-height 320px. */
    public static final int MAX_MENU_HEIGHT = 320;
    /** tokens.spacing[6] * 5 (48 × 5 = 240): default preferred control width. */
    private static final int PREFERRED_WIDTH = Tokens.SPACING[6] * 5;
    /** tokens.spacing[2] (12): horizontal text padding. */
    private static final int HORIZONTAL_PADDING = Tokens.SPACING[2];
    /** tokens.spacing[2] (12): right inset for menu option text. */
    private static final int ITEM_RIGHT_PADDING = Tokens.SPACING[2];
    /** tokens.spacing[2] + tokens.spacing[1] (12 + 8 = 20): option text left inset leaving room for the accent bar. */
    private static final int TEXT_LEFT_INSET = Tokens.SPACING[2] + Tokens.SPACING[1];
    /** tokens.spacing[0] (4): selected accent bar inset from row left. */
    private static final int SELECTED_BAR_INSET = Tokens.SPACING[0];
    /** tokens.spacing[0] (4) - 1: selected accent bar width (Web 3px). */
    private static final int SELECTED_BAR_WIDTH = 3;
    /** tokens.spacing[4] (24): selected accent bar height. */
    private static final int SELECTED_BAR_HEIGHT = Tokens.SPACING[4];
    /** Chevron bounding width in logical units. */
    private static final double CHEVRON_WIDTH = 10.0;
    /** Chevron bounding height in logical units. */
    private static final double CHEVRON_HEIGHT = 6.0;
    /** Chevron stroke width. */
    private static final float CHEVRON_STROKE = 1.8f;
    /** Web .ae-menu closed transform scale start 0.98. */
    private static final double MENU_SCALE_START = 0.98;
    /** Web .ae-menu closed translateY offset -4px. */
    private static final double MENU_OFFSET_Y = 4.0;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;
    /** Hover emphasis step; focus reaches full emphasis 1.0. */
    private static final double HOVER_EMPHASIS = 0.5;
    /** Alpha of the text selection highlight for the closed field. */
    private static final double SELECTION_ALPHA = 0.28;
    /** Disabled option text alpha. */
    private static final double DISABLED_OPTION_ALPHA = 0.6;
    /** Soft primary tint over the selected option row. */
    private static final double SELECTED_ROW_TINT_ALPHA = 0.10;
    /** Hover overlay multiplier so the highlighted row stays legible on frosted glass. */
    private static final double HOVER_OVERLAY_SCALE = 1.5;

    private static final class Option {
        final String label;
        boolean enabled;

        Option(String label, boolean enabled) {
            this.label = label;
            this.enabled = enabled;
        }
    }

    private final List<Option> options = new ArrayList<>();
    private final List<ChangeListener> changeListeners = new CopyOnWriteArrayList<>();
    private final MenuPanel menuPanel;

    private String placeholder;
    private int selectedIndex = -1;
    private int highlightedIndex = -1;
    private int menuPressedIndex = -1;
    private int scrollOffset;

    private boolean open;
    private boolean hovered;
    private boolean mouseDown;
    private boolean keyboardFocus;
    private boolean showFocusRing;

    private double emphasis;
    private double emphasisStart;
    private double emphasisTarget;
    private long emphasisStartNanos;
    private int emphasisDurationMs;
    private Timer emphasisTimer;

    private double openProgress;
    private double openStart;
    private double openTarget;
    private long openStartNanos;
    private int openDurationMs;
    private Timer openTimer;

    private JPopupMenu popup;
    private boolean suppressPopupEvent;

    public AetherSelect(AetherTheme theme) {
        this(theme, "");
    }

    public AetherSelect(AetherTheme theme, String placeholder) {
        super(theme);
        this.placeholder = Objects.requireNonNullElse(placeholder, "");
        this.menuPanel = new MenuPanel();
        setFocusable(true);
        setCursor(Cursor.getPredefinedCursor(Cursor.HAND_CURSOR));
        installListeners();
        updateAccessible();
    }

    private void installListeners() {
        MouseAdapter mouse = new MouseAdapter() {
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
                    toggleOpen();
                }
                repaint();
            }
        };
        addMouseListener(mouse);

        addFocusListener(new FocusAdapter() {
            @Override
            public void focusGained(FocusEvent e) {
                if (!mouseDown) {
                    keyboardFocus = true;
                    updateEmphasisTarget();
                    repaint();
                }
            }

            @Override
            public void focusLost(FocusEvent e) {
                keyboardFocus = false;
                updateEmphasisTarget();
                repaint();
            }
        });

        InputMap inputMap = getInputMap(JComponent.WHEN_FOCUSED);
        ActionMap actionMap = getActionMap();
        bindKey(inputMap, actionMap, KeyEvent.VK_SPACE, 0, "aether-toggle", this::toggleOpen);
        bindKey(inputMap, actionMap, KeyEvent.VK_ENTER, 0, "aether-toggle", this::toggleOpen);
        bindKey(inputMap, actionMap, KeyEvent.VK_DOWN, 0, "aether-next", this::openOrNext);
        bindKey(inputMap, actionMap, KeyEvent.VK_UP, 0, "aether-prev", this::openOrPrev);
        bindKey(inputMap, actionMap, KeyEvent.VK_DOWN, InputEvent.ALT_DOWN_MASK,
                "aether-open", this::openIfClosed);
        bindKey(inputMap, actionMap, KeyEvent.VK_UP, InputEvent.ALT_DOWN_MASK,
                "aether-open", this::openIfClosed);
        bindKey(inputMap, actionMap, KeyEvent.VK_HOME, 0, "aether-first",
                () -> { if (open) jumpToFirstEnabled(); });
        bindKey(inputMap, actionMap, KeyEvent.VK_END, 0, "aether-last",
                () -> { if (open) jumpToLastEnabled(); });
        bindKey(inputMap, actionMap, KeyEvent.VK_ESCAPE, 0, "aether-close",
                () -> { if (open) setOpen(false); });
        bindKey(inputMap, actionMap, 0, 0, "aether-commit", this::commitHighlighted);
    }

    private void bindKey(InputMap inputMap, ActionMap actionMap, int keyCode, int modifiers,
                         String name, Runnable action) {
        if (keyCode != 0) {
            inputMap.put(KeyStroke.getKeyStroke(keyCode, modifiers, false), name);
        }
        actionMap.put(name, new AbstractAction() {
            @Override
            public void actionPerformed(ActionEvent e) {
                if (AetherSelect.this.isEnabled()) {
                    action.run();
                }
            }
        });
    }

    private void toggleOpen() {
        if (open) {
            commitHighlighted();
        } else {
            setOpen(true);
        }
    }

    private void openIfClosed() {
        if (!open) {
            setOpen(true);
        }
    }

    private void openOrNext() {
        if (!open) {
            setOpen(true);
        } else {
            moveHighlight(1);
        }
    }

    private void openOrPrev() {
        if (!open) {
            setOpen(true);
        } else {
            moveHighlight(-1);
        }
    }

    private void updateAccessible() {
        String name = placeholder.isEmpty() ? "Select" : placeholder;
        getAccessibleContext().setAccessibleName(name);
        String value = selectedValue();
        getAccessibleContext().setAccessibleDescription(value.isEmpty() ? "Aether select" : value);
    }

    // ------------------------------------------------------------------ options & value

    public int addOption(String label) {
        return addOption(label, true);
    }

    public int addOption(String label, boolean enabled) {
        options.add(new Option(Objects.requireNonNullElse(label, ""), enabled));
        revalidate();
        repaint();
        menuPanel.repaint();
        return options.size() - 1;
    }

    public int optionCount() {
        return options.size();
    }

    public String optionAt(int index) {
        return options.get(index).label;
    }

    public boolean isOptionEnabled(int index) {
        return options.get(index).enabled;
    }

    public void setOptionEnabled(int index, boolean enabled) {
        options.get(index).enabled = enabled;
        if (!enabled && highlightedIndex == index) {
            highlightedIndex = initialHighlight();
        }
        menuPanel.repaint();
    }

    public String placeholder() {
        return placeholder;
    }

    public void setPlaceholder(String placeholder) {
        this.placeholder = Objects.requireNonNullElse(placeholder, "");
        updateAccessible();
        repaint();
    }

    public int selectedIndex() {
        return selectedIndex;
    }

    public String selectedValue() {
        return selectedIndex >= 0 && selectedIndex < options.size()
                ? options.get(selectedIndex).label : "";
    }

    public void setSelectedIndex(int index) {
        if (index < -1 || index >= options.size()) {
            throw new IllegalArgumentException("Option index out of range: " + index);
        }
        if (index == selectedIndex) {
            return;
        }
        selectedIndex = index;
        updateAccessible();
        fireStateChanged();
        repaint();
        menuPanel.repaint();
    }

    public void clearSelection() {
        setSelectedIndex(-1);
    }

    public int highlightedIndex() {
        return highlightedIndex;
    }

    public boolean isOpen() {
        return open;
    }

    public double openProgress() {
        return openProgress;
    }

    /** Directly positions the open transition for deterministic rendering/tests. */
    public void setOpenProgress(double progress) {
        cancelOpenTimer();
        openProgress = clamp01(progress);
        repaintBoth();
    }

    public boolean isFocusRingVisible() {
        return showFocusRing || keyboardFocus || open;
    }

    public void setShowFocusRing(boolean show) {
        this.showFocusRing = show;
        updateEmphasisTarget();
        repaint();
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
        return (emphasisTimer != null && emphasisTimer.isRunning())
                || (openTimer != null && openTimer.isRunning());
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

    /** Exposes the painted dropdown list for headless rendering, tests and host overlays. */
    public JComponent dropdownComponent() {
        return menuPanel;
    }

    // ------------------------------------------------------------------ open / close / keyboard

    public void setOpen(boolean open) {
        if (open) {
            if (this.open || !isEnabled() || options.isEmpty()) {
                return;
            }
            this.open = true;
            keyboardFocus = false;
            highlightedIndex = initialHighlight();
            scrollOffset = 0;
            ensureHighlightVisible();
            updateEmphasisTarget();
            animateOpenProgress(1.0);
            showPopup();
            repaintBoth();
        } else {
            if (!this.open) {
                return;
            }
            this.open = false;
            menuPressedIndex = -1;
            hidePopup();
            updateEmphasisTarget();
            animateOpenProgress(0.0);
            repaintBoth();
        }
    }

    public void setOpenImmediate(boolean open) {
        cancelOpenTimer();
        if (open) {
            if (!isEnabled() || options.isEmpty()) {
                return;
            }
            this.open = true;
            keyboardFocus = false;
            highlightedIndex = initialHighlight();
            scrollOffset = 0;
            ensureHighlightVisible();
            openProgress = 1.0;
            showPopup();
        } else {
            this.open = false;
            menuPressedIndex = -1;
            openProgress = 0.0;
            hidePopup();
        }
        updateEmphasisTarget();
        repaintBoth();
    }

    private void commitHighlighted() {
        if (!open) {
            return;
        }
        int index = highlightedIndex;
        if (index >= 0 && index < options.size() && options.get(index).enabled) {
            applySelection(index);
        }
        setOpen(false);
    }

    private void applySelection(int index) {
        if (index < 0 || index >= options.size() || !options.get(index).enabled) {
            return;
        }
        boolean changed = index != selectedIndex;
        selectedIndex = index;
        updateAccessible();
        if (changed) {
            fireStateChanged();
        }
        repaint();
        menuPanel.repaint();
    }

    private int initialHighlight() {
        if (selectedIndex >= 0 && selectedIndex < options.size()
                && options.get(selectedIndex).enabled) {
            return selectedIndex;
        }
        for (int i = 0; i < options.size(); i++) {
            if (options.get(i).enabled) {
                return i;
            }
        }
        return -1;
    }

    private void moveHighlight(int delta) {
        if (options.isEmpty()) {
            return;
        }
        if (highlightedIndex < 0) {
            int first = delta > 0 ? 0 : options.size() - 1;
            for (int i = 0; i < options.size(); i++) {
                int candidate = ((first + delta * i) % options.size() + options.size()) % options.size();
                if (options.get(candidate).enabled) {
                    setHighlighted(candidate);
                    return;
                }
            }
            return;
        }
        for (int step = 1; step <= options.size(); step++) {
            int candidate = ((highlightedIndex + delta * step) % options.size() + options.size())
                    % options.size();
            if (options.get(candidate).enabled) {
                setHighlighted(candidate);
                return;
            }
        }
    }

    private void jumpToFirstEnabled() {
        for (int i = 0; i < options.size(); i++) {
            if (options.get(i).enabled) {
                setHighlighted(i);
                return;
            }
        }
    }

    private void jumpToLastEnabled() {
        for (int i = options.size() - 1; i >= 0; i--) {
            if (options.get(i).enabled) {
                setHighlighted(i);
                return;
            }
        }
    }

    private void setHighlighted(int index) {
        if (highlightedIndex == index) {
            return;
        }
        highlightedIndex = index;
        ensureHighlightVisible();
        menuPanel.repaint();
    }

    private int maxVisibleRows() {
        return Math.max(1, (MAX_MENU_HEIGHT - MENU_PADDING * 2) / ROW_HEIGHT);
    }

    private int visibleRowCount() {
        return Math.min(options.size(), maxVisibleRows());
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
        menuPanel.repaint();
    }

    private void clampScroll() {
        int maxScroll = Math.max(0, (options.size() - visibleRowCount()) * ROW_HEIGHT);
        scrollOffset = Math.max(0, Math.min(maxScroll, scrollOffset));
    }

    // ------------------------------------------------------------------ popup

    private void showPopup() {
        if (!isShowing() || GraphicsEnvironment.isHeadless()) {
            return;
        }
        if (popup == null) {
            popup = new JPopupMenu();
            popup.setBorder(BorderFactory.createEmptyBorder());
            popup.setOpaque(false);
            popup.setFocusable(false);
            popup.add(menuPanel);
            popup.addPopupMenuListener(new PopupMenuListener() {
                @Override
                public void popupMenuWillBecomeVisible(PopupMenuEvent e) {
                    // No-op.
                }

                @Override
                public void popupMenuWillBecomeInvisible(PopupMenuEvent e) {
                    if (suppressPopupEvent) {
                        return;
                    }
                    if (AetherSelect.this.open) {
                        AetherSelect.this.open = false;
                        cancelOpenTimer();
                        openProgress = 0.0;
                        updateEmphasisTarget();
                        repaintBoth();
                        AetherSelect.this.requestFocusInWindow();
                    }
                }

                @Override
                public void popupMenuCanceled(PopupMenuEvent e) {
                    // Visibility callback handles the state sync.
                }
            });
        }
        Dimension preferred = menuPanel.getPreferredSize();
        popup.setPopupSize(preferred);
        popup.show(this, 0, getHeight());
        menuPanel.requestFocusInWindow();
    }

    private void hidePopup() {
        if (popup != null && popup.isVisible()) {
            suppressPopupEvent = true;
            popup.setVisible(false);
            suppressPopupEvent = false;
        }
    }

    // ------------------------------------------------------------------ animation

    private void repaintBoth() {
        repaint();
        menuPanel.repaint();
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
            repaintBoth();
            return;
        }
        cancelOpenTimer();
        if (theme().reducedMotion()) {
            openProgress = clamped;
            repaintBoth();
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
            repaintBoth();
        });
        openTimer.setCoalesce(true);
        openTimer.start();
    }

    // ------------------------------------------------------------------ theme / state

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        repaintBoth();
    }

    @Override
    public void setSurfaceModeOverride(SurfaceMode mode) {
        super.setSurfaceModeOverride(mode);
        menuPanel.repaint();
    }

    @Override
    public void setTransparencyOverride(TransparencyLevel level) {
        super.setTransparencyOverride(level);
        menuPanel.repaint();
    }

    @Override
    public void setRadiusModeOverride(RadiusMode mode) {
        super.setRadiusModeOverride(mode);
        menuPanel.repaint();
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        if (!enabled) {
            open = false;
            menuPressedIndex = -1;
            hovered = false;
            mouseDown = false;
            keyboardFocus = false;
            cancelOpenTimer();
            openProgress = 0.0;
            hidePopup();
            cancelEmphasisTimer();
            emphasis = 0.0;
        }
        setCursor(Cursor.getPredefinedCursor(enabled ? Cursor.HAND_CURSOR : Cursor.DEFAULT_CURSOR));
        repaintBoth();
    }

    @Override
    public Dimension getPreferredSize() {
        FontMetrics metrics = getFontMetrics(Typography.Role.CONTROL.font());
        int textWidth = 0;
        for (Option option : options) {
            textWidth = Math.max(textWidth, metrics.stringWidth(option.label));
        }
        if (!placeholder.isEmpty()) {
            textWidth = Math.max(textWidth, metrics.stringWidth(placeholder));
        }
        int contentWidth = Math.max(PREFERRED_WIDTH,
                textWidth + HORIZONTAL_PADDING * 2 + (int) Math.ceil(CHEVRON_WIDTH)
                        + Tokens.SPACING[2] + AetherPainter.CONTROL_CHROME * 2);
        int height = theme().density().controlHeight() + AetherPainter.CONTROL_CHROME * 2;
        return new Dimension(contentWidth, height);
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
        Color accent = palette.color(ColorRole.ACCENT);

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

        AetherPainter.paintGlassSurface(g2, shape, theme(), style,
                palette.color(ColorRole.SURFACE), palette.color(ColorRole.MIST),
                palette.color(ColorRole.PEACH), style.fillOpacity(), true);

        if (hovered && emphasis > 0.0) {
            Graphics2D overlay = (Graphics2D) g2.create();
            AetherPainter.enableQuality(overlay);
            overlay.clip(shape);
            overlay.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST),
                    style.hoverOpacity() * emphasis));
            overlay.fill(shape);
            overlay.dispose();
        }

        boolean hasValue = selectedIndex >= 0 && selectedIndex < options.size();
        String display = hasValue ? options.get(selectedIndex).label : placeholder;
        if (!display.isEmpty()) {
            Color textColor = hasValue ? palette.color(ColorRole.TEXT) : palette.color(ColorRole.MUTED);
            double textX = shape.getX() + HORIZONTAL_PADDING;
            double textWidth = Math.max(0.0,
                    shape.getWidth() - HORIZONTAL_PADDING * 2 - CHEVRON_WIDTH - Tokens.SPACING[2]);
            Graphics2D textGraphics = (Graphics2D) g2.create();
            AetherPainter.enableQuality(textGraphics);
            textGraphics.clip(shape);
            AetherPainter.drawTextLeft(textGraphics, display, Typography.Role.CONTROL.font(),
                    textColor, textX, new Rectangle2D.Double(textX, shape.getY(), textWidth,
                            shape.getHeight()), true);
            textGraphics.dispose();
        }

        paintChevron(g2, shape, palette, focusVisible);

        if (focusVisible) {
            AetherPainter.paintFocusRing(g2, shape, radius, accent);
        }
    }

    private void paintChevron(Graphics2D g2, RoundRectangle2D.Double shape, Palette palette,
                              boolean focusVisible) {
        double cx = shape.getMaxX() - HORIZONTAL_PADDING - CHEVRON_WIDTH / 2.0;
        double cy = shape.getCenterY();
        Path2D.Double chevron = new Path2D.Double();
        chevron.moveTo(cx - CHEVRON_WIDTH / 2.0, cy - CHEVRON_HEIGHT / 2.0);
        chevron.lineTo(cx, cy + CHEVRON_HEIGHT / 2.0);
        chevron.lineTo(cx + CHEVRON_WIDTH / 2.0, cy - CHEVRON_HEIGHT / 2.0);
        Color color = (focusVisible || openProgress > 0.0)
                ? palette.color(ColorRole.PRIMARY) : palette.color(ColorRole.MUTED);
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        gg.rotate(Math.PI * clamp01(openProgress), cx, cy);
        gg.setColor(color);
        gg.setStroke(new BasicStroke(CHEVRON_STROKE, BasicStroke.CAP_ROUND, BasicStroke.JOIN_ROUND));
        gg.draw(chevron);
        gg.dispose();
    }

    private static double clamp01(double value) {
        return Math.max(0.0, Math.min(1.0, value));
    }

    /** Dropdown list painted with the select's resolved surface, radius and transparency. */
    private final class MenuPanel extends JPanel {
        private static final long serialVersionUID = 1L;

        MenuPanel() {
            setOpaque(false);
            setFocusable(true);
            setLayout(null);
            getAccessibleContext().setAccessibleName("Select options");
            installListeners();
            installKeyBindings();
        }

        private void installListeners() {
            MouseAdapter mouse = new MouseAdapter() {
                @Override
                public void mouseMoved(MouseEvent e) {
                    if (!isEnabled()) return;
                    int index = optionIndexAt(e.getPoint());
                    if (index >= 0 && options.get(index).enabled) {
                        setHighlighted(index);
                    }
                }

                @Override
                public void mouseExited(MouseEvent e) {
                    // Keep the keyboard highlight stable when the pointer leaves.
                }

                @Override
                public void mousePressed(MouseEvent e) {
                    if (!isEnabled() || e.getButton() != MouseEvent.BUTTON1) {
                        return;
                    }
                    menuPressedIndex = optionIndexAt(e.getPoint());
                }

                @Override
                public void mouseReleased(MouseEvent e) {
                    if (e.getButton() != MouseEvent.BUTTON1) {
                        return;
                    }
                    int was = menuPressedIndex;
                    menuPressedIndex = -1;
                    int released = optionIndexAt(e.getPoint());
                    if (was >= 0 && was == released && released < options.size()
                            && options.get(released).enabled) {
                        highlightedIndex = released;
                        applySelection(released);
                        setOpen(false);
                    }
                    menuPanel.repaint();
                }
            };
            addMouseListener(mouse);
            addMouseMotionListener(mouse);
            addMouseWheelListener(e -> {
                if (isEnabled()) {
                    scrollBy(e.getWheelRotation() * ROW_HEIGHT);
                }
            });
        }

        private void installKeyBindings() {
            InputMap inputMap = getInputMap(JComponent.WHEN_FOCUSED);
            ActionMap actionMap = getActionMap();
            bindMenuKey(inputMap, actionMap, KeyEvent.VK_UP, "aether-prev", () -> moveHighlight(-1));
            bindMenuKey(inputMap, actionMap, KeyEvent.VK_DOWN, "aether-next", () -> moveHighlight(1));
            bindMenuKey(inputMap, actionMap, KeyEvent.VK_HOME, "aether-first", () -> jumpToFirstEnabled());
            bindMenuKey(inputMap, actionMap, KeyEvent.VK_END, "aether-last", () -> jumpToLastEnabled());
            bindMenuKey(inputMap, actionMap, KeyEvent.VK_ENTER, "aether-commit", () -> commitHighlighted());
            bindMenuKey(inputMap, actionMap, KeyEvent.VK_SPACE, "aether-commit", () -> commitHighlighted());
            bindMenuKey(inputMap, actionMap, KeyEvent.VK_ESCAPE, "aether-close", () -> setOpen(false));
        }

        private void bindMenuKey(InputMap inputMap, ActionMap actionMap, int keyCode, String name,
                                 Runnable action) {
            inputMap.put(KeyStroke.getKeyStroke(keyCode, 0, false), name);
            actionMap.put(name, new AbstractAction() {
                @Override
                public void actionPerformed(ActionEvent e) {
                    if (AetherSelect.this.isEnabled()) {
                        action.run();
                    }
                }
            });
        }

        private int optionIndexAt(Point point) {
            if (point == null || options.isEmpty()) {
                return -1;
            }
            int chrome = AetherPainter.CONTROL_CHROME;
            int contentX = chrome + MENU_PADDING;
            int contentY = chrome + MENU_PADDING;
            int contentWidth = getWidth() - contentX * 2;
            if (contentWidth <= 0 || point.x < contentX || point.x >= contentX + contentWidth) {
                return -1;
            }
            if (point.y < contentY) {
                return -1;
            }
            int row = (point.y - contentY + scrollOffset) / ROW_HEIGHT;
            if (row < 0 || row >= options.size()) {
                return -1;
            }
            int startRow = scrollOffset / ROW_HEIGHT;
            if (row < startRow || row >= startRow + visibleRowsForHeight()) {
                return -1;
            }
            return row;
        }

        private int visibleRowsForHeight() {
            int visualHeight = Math.max(0, getHeight() - AetherPainter.CONTROL_CHROME * 2);
            int rows = (visualHeight - MENU_PADDING * 2) / ROW_HEIGHT;
            return Math.max(1, Math.min(options.size(), rows));
        }

        @Override
        public Dimension getPreferredSize() {
            FontMetrics metrics = getFontMetrics(Typography.Role.CONTROL.font());
            int maxText = 0;
            for (Option option : options) {
                maxText = Math.max(maxText, metrics.stringWidth(option.label));
            }
            int selectVisualWidth = Math.max(0, getWidth() - AetherPainter.CONTROL_CHROME * 2);
            int visualWidth = Math.max(MENU_MIN_WIDTH, selectVisualWidth);
            visualWidth = Math.max(visualWidth,
                    maxText + MENU_PADDING * 2 + TEXT_LEFT_INSET + ITEM_RIGHT_PADDING);
            int rows = Math.max(1, visibleRowCount());
            int visualHeight = Math.min(MAX_MENU_HEIGHT,
                    rows * ROW_HEIGHT + MENU_PADDING * 2);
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
            double progress = clamp01(openProgress);
            if (progress <= 0.0) {
                g2.dispose();
                return;
            }
            Composite oldComposite = g2.getComposite();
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
            int startRow = scrollOffset / ROW_HEIGHT;
            int endRow = Math.min(options.size(), startRow + visibleRowsForHeight() + 1);
            Font font = Typography.Role.CONTROL.font();
            for (int i = startRow; i < endRow; i++) {
                Option option = options.get(i);
                double rowY = shape.getY() + MENU_PADDING + i * ROW_HEIGHT - scrollOffset;
                RoundRectangle2D.Double row = AetherPainter.rounded(rowX, rowY, rowWidth,
                        ROW_HEIGHT, rowRadius);
                boolean selected = i == selectedIndex;
                boolean highlighted = i == highlightedIndex && option.enabled;
                if (selected) {
                    rowsGraphics.setColor(AetherColors.withAlpha(palette.color(ColorRole.PRIMARY),
                            SELECTED_ROW_TINT_ALPHA));
                    rowsGraphics.fill(row);
                }
                if (highlighted) {
                    rowsGraphics.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST),
                            hoverAlpha));
                    rowsGraphics.fill(row);
                }
                if (selected) {
                    double barY = rowY + (ROW_HEIGHT - SELECTED_BAR_HEIGHT) / 2.0;
                    RoundRectangle2D.Double bar = AetherPainter.rounded(
                            rowX + SELECTED_BAR_INSET, barY, SELECTED_BAR_WIDTH,
                            SELECTED_BAR_HEIGHT, SELECTED_BAR_WIDTH / 2.0);
                    rowsGraphics.setColor(palette.color(ColorRole.PRIMARY));
                    rowsGraphics.fill(bar);
                }
                Color textColor;
                if (!option.enabled) {
                    textColor = AetherColors.withAlpha(palette.color(ColorRole.MUTED),
                            DISABLED_OPTION_ALPHA);
                } else if (selected) {
                    textColor = palette.color(ColorRole.PRIMARY);
                } else {
                    textColor = palette.color(ColorRole.TEXT);
                }
                double textX = rowX + TEXT_LEFT_INSET;
                AetherPainter.drawTextLeft(rowsGraphics, option.label, font, textColor, textX,
                        new Rectangle2D.Double(rowX, rowY, rowWidth, ROW_HEIGHT), true);
            }
            rowsGraphics.dispose();
            g2.setComposite(oldComposite);
            g2.dispose();
        }
    }
}
