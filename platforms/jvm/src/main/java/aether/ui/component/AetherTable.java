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
import javax.swing.BorderFactory;
import javax.swing.InputMap;
import javax.swing.JButton;
import javax.swing.JComponent;
import javax.swing.JPanel;
import javax.swing.JScrollBar;
import javax.swing.JScrollPane;
import javax.swing.KeyStroke;
import javax.swing.Timer;
import javax.swing.event.ChangeEvent;
import javax.swing.event.ChangeListener;
import javax.swing.plaf.basic.BasicScrollBarUI;
import java.awt.AlphaComposite;
import java.awt.Color;
import java.awt.Cursor;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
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
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;

/**
 * Data table with column definitions and row data.
 * Paints a header row, zebra rows, hover and selected rows plus an empty state inside a
 * transparent scroll pane with zero-decoration scrollbars. The root surface follows
 * ContainerMode (OFF by default: no container background/blur/shadow and transparent
 * header/row fills; states such as hover/selection stay visible) and local
 * surface/transparency/radius overrides. Outer corners follow the PANEL radius bucket.
 * No solid border and no inner shadow.
 */
public class AetherTable extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** Column alignment token mirroring CSS text-align. */
    public enum Align {
        LEFT,
        CENTER,
        RIGHT
    }

    /** tokens.spacing[5] × 5 (160px): default column width. */
    public static final int DEFAULT_COLUMN_WIDTH = Tokens.SPACING[5] * 5;
    /** tokens.spacing[3] (16): horizontal cell padding (Web .ae-table th/td 12px 16px). */
    private static final int CELL_PADDING_H = Tokens.SPACING[3];
    /** tokens.spacing[1] (8): minimal scrollbar thickness. */
    private static final int SCROLLBAR_SIZE = Tokens.SPACING[1];
    /** tokens.spacing[0] (4): scrollbar thumb inset. */
    private static final int SCROLLBAR_THUMB_INSET = Tokens.SPACING[0];
    /** Scrollbar thumb alpha over the muted role. */
    private static final double SCROLLBAR_THUMB_ALPHA = 0.45;
    /** Web .ae-data-scroll max-height 24rem = 384px (tokens.spacing[6] × 8). */
    public static final int MAX_VISIBLE_HEIGHT = Tokens.SPACING[6] * 8;
    /** tokens.spacing[5] × 10 (320px): preferred table width when columns are narrow/absent. */
    private static final int PREFERRED_MIN_WIDTH = Tokens.SPACING[5] * 10;
    /** tokens.spacing[0] (4): body row height above the density control height. */
    private static final int ROW_EXTRA_HEIGHT = Tokens.SPACING[0];
    /** tokens.spacing[0] (4) - 1: selected row accent bar width. */
    private static final int SELECTED_BAR_WIDTH = 3;
    /** tokens.spacing[4] (24): selected row accent bar height. */
    private static final int SELECTED_BAR_HEIGHT = Tokens.SPACING[4];
    /** Selected row primary tint alpha (state feedback kept when container is OFF). */
    private static final double SELECTED_TINT_ALPHA = 0.14;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;
    /** Default empty-state text (Web 暂无数据). */
    public static final String DEFAULT_EMPTY_TEXT = "暂无数据";

    private static final class Column {
        final String label;
        int width;
        final Align align;

        Column(String label, int width, Align align) {
            this.label = label;
            this.width = width;
            this.align = align;
        }
    }

    private final List<Column> columns = new ArrayList<>();
    private final List<String[]> rows = new ArrayList<>();
    private final List<ChangeListener> changeListeners = new CopyOnWriteArrayList<>();
    private final JScrollPane scrollPane;
    private final TableView tableView;

    private String emptyText = DEFAULT_EMPTY_TEXT;
    private int selectedRow = -1;
    private int hoverRow = -1;
    private boolean keyboardFocus;
    private boolean showFocusRing;

    private double hoverProgress;
    private double hoverStart;
    private double hoverTarget;
    private long hoverStartNanos;
    private int hoverDurationMs;
    private Timer hoverTimer;

    public AetherTable(AetherTheme theme) {
        super(theme);
        setLayout(null);
        setFocusable(true);
        this.tableView = new TableView();
        this.scrollPane = new JScrollPane(tableView,
                JScrollPane.VERTICAL_SCROLLBAR_AS_NEEDED,
                JScrollPane.HORIZONTAL_SCROLLBAR_AS_NEEDED);
        scrollPane.setOpaque(false);
        scrollPane.getViewport().setOpaque(false);
        scrollPane.setBorder(BorderFactory.createEmptyBorder());
        scrollPane.setViewportBorder(null);
        configureScrollBar(scrollPane.getVerticalScrollBar(), true);
        configureScrollBar(scrollPane.getHorizontalScrollBar(), false);
        add(scrollPane);
        getAccessibleContext().setAccessibleName("Data table");
        getAccessibleContext().setAccessibleDescription("Aether table");
        installListeners();
        updateScrollUnits();
    }

    private void configureScrollBar(JScrollBar bar, boolean vertical) {
        bar.setOpaque(false);
        bar.setBorder(BorderFactory.createEmptyBorder());
        bar.setPreferredSize(vertical ? new Dimension(SCROLLBAR_SIZE, 0)
                : new Dimension(0, SCROLLBAR_SIZE));
        bar.setUI(new AetherScrollBarUI());
    }

    private void updateScrollUnits() {
        scrollPane.getVerticalScrollBar().setUnitIncrement(rowHeight());
        scrollPane.getHorizontalScrollBar().setUnitIncrement(CELL_PADDING_H);
    }

    private void installListeners() {
        MouseAdapter viewMouse = new MouseAdapter() {
            @Override
            public void mouseMoved(MouseEvent e) {
                updateHoverFromPoint(e.getPoint(), true);
            }

            @Override
            public void mouseEntered(MouseEvent e) {
                updateHoverFromPoint(e.getPoint(), true);
            }

            @Override
            public void mouseExited(MouseEvent e) {
                if (isEnabled()) {
                    updateHoverRow(-1);
                }
            }

            @Override
            public void mousePressed(MouseEvent e) {
                if (isEnabled() && e.getButton() == MouseEvent.BUTTON1) {
                    requestFocusInWindow();
                    clickRow = rowAtViewY(e.getPoint().y);
                }
            }

            @Override
            public void mouseReleased(MouseEvent e) {
                if (!isEnabled() || e.getButton() != MouseEvent.BUTTON1) {
                    clickRow = -1;
                    return;
                }
                int pressed = clickRow;
                clickRow = -1;
                int released = rowAtViewY(e.getPoint().y);
                if (pressed >= 0 && pressed == released) {
                    setSelectedRowInternal(pressed);
                }
            }
        };
        tableView.addMouseListener(viewMouse);
        tableView.addMouseMotionListener(viewMouse);

        MouseAdapter outerMouse = new MouseAdapter() {
            @Override
            public void mouseMoved(MouseEvent e) {
                updateHoverFromPoint(e.getPoint(), false);
            }

            @Override
            public void mouseExited(MouseEvent e) {
                if (isEnabled()) {
                    updateHoverRow(-1);
                }
            }

            @Override
            public void mousePressed(MouseEvent e) {
                if (isEnabled() && e.getButton() == MouseEvent.BUTTON1) {
                    requestFocusInWindow();
                    clickRow = rowAtViewY(toViewPoint(e.getPoint()).y);
                }
            }

            @Override
            public void mouseReleased(MouseEvent e) {
                if (!isEnabled() || e.getButton() != MouseEvent.BUTTON1) {
                    clickRow = -1;
                    return;
                }
                int pressed = clickRow;
                clickRow = -1;
                int released = rowAtViewY(toViewPoint(e.getPoint()).y);
                if (pressed >= 0 && pressed == released) {
                    setSelectedRowInternal(pressed);
                }
            }
        };
        addMouseListener(outerMouse);
        addMouseMotionListener(outerMouse);

        addFocusListener(new FocusAdapter() {
            @Override
            public void focusGained(FocusEvent e) {
                keyboardFocus = true;
                repaint();
            }

            @Override
            public void focusLost(FocusEvent e) {
                keyboardFocus = false;
                repaint();
            }
        });

        InputMap inputMap = getInputMap(JComponent.WHEN_FOCUSED);
        ActionMap actionMap = getActionMap();
        bindKey(inputMap, actionMap, KeyEvent.VK_UP, "aether-prev", () -> moveSelection(-1));
        bindKey(inputMap, actionMap, KeyEvent.VK_DOWN, "aether-next", () -> moveSelection(1));
        bindKey(inputMap, actionMap, KeyEvent.VK_HOME, "aether-first", () -> selectRowIfAvailable(0));
        bindKey(inputMap, actionMap, KeyEvent.VK_END, "aether-last",
                () -> selectRowIfAvailable(rows.size() - 1));
    }

    private int clickRow = -1;

    private void bindKey(InputMap inputMap, ActionMap actionMap, int keyCode, String name,
                         Runnable action) {
        inputMap.put(KeyStroke.getKeyStroke(keyCode, 0, false), name);
        actionMap.put(name, new AbstractAction() {
            @Override
            public void actionPerformed(ActionEvent e) {
                if (AetherTable.this.isEnabled()) {
                    action.run();
                }
            }
        });
    }

    // ------------------------------------------------------------------ columns & rows

    public int addColumn(String label) {
        return addColumn(label, DEFAULT_COLUMN_WIDTH, Align.LEFT);
    }

    public int addColumn(String label, int width) {
        return addColumn(label, width, Align.LEFT);
    }

    public int addColumn(String label, int width, Align align) {
        if (width <= 0) {
            throw new IllegalArgumentException("Column width must be positive: " + width);
        }
        columns.add(new Column(Objects.requireNonNullElse(label, ""), width,
                Objects.requireNonNull(align, "align")));
        revalidate();
        repaintBoth();
        return columns.size() - 1;
    }

    public int columnCount() {
        return columns.size();
    }

    public String columnLabel(int index) {
        return columns.get(index).label;
    }

    public int columnWidth(int index) {
        return columns.get(index).width;
    }

    public void setColumnWidth(int index, int width) {
        if (width <= 0) {
            throw new IllegalArgumentException("Column width must be positive: " + width);
        }
        columns.get(index).width = width;
        revalidate();
        repaintBoth();
    }

    public Align columnAlign(int index) {
        return columns.get(index).align;
    }

    public int addRow(String... cells) {
        Objects.requireNonNull(cells, "cells");
        if (cells.length > columns.size()) {
            throw new IllegalArgumentException("Row has " + cells.length
                    + " cells but only " + columns.size() + " columns are defined");
        }
        String[] copy = new String[columns.size()];
        for (int i = 0; i < copy.length; i++) {
            copy[i] = i < cells.length ? Objects.requireNonNullElse(cells[i], "") : "";
        }
        rows.add(copy);
        updateAccessible();
        revalidate();
        repaintBoth();
        return rows.size() - 1;
    }

    public int rowCount() {
        return rows.size();
    }

    public String cellAt(int row, int column) {
        return rows.get(row)[column];
    }

    public void clearRows() {
        boolean hadSelection = selectedRow >= 0;
        rows.clear();
        selectedRow = -1;
        hoverRow = -1;
        cancelHoverTimer();
        hoverProgress = 0.0;
        updateAccessible();
        revalidate();
        repaintBoth();
        if (hadSelection) {
            fireStateChanged();
        }
    }

    public String emptyText() {
        return emptyText;
    }

    public void setEmptyText(String emptyText) {
        this.emptyText = Objects.requireNonNullElse(emptyText, "");
        repaintBoth();
    }

    // ------------------------------------------------------------------ selection & hover

    public int selectedRow() {
        return selectedRow;
    }

    public void setSelectedRow(int row) {
        if (row < -1 || row >= rows.size()) {
            throw new IllegalArgumentException("Row index out of range: " + row);
        }
        if (row == selectedRow) {
            return;
        }
        selectedRow = row;
        updateAccessible();
        fireStateChanged();
        repaintBoth();
    }

    public void clearSelection() {
        setSelectedRow(-1);
    }

    private void setSelectedRowInternal(int row) {
        if (row >= 0 && row < rows.size() && row != selectedRow) {
            selectedRow = row;
            updateAccessible();
            fireStateChanged();
            repaintBoth();
        }
    }

    private void selectRowIfAvailable(int row) {
        if (row >= 0 && row < rows.size() && row != selectedRow) {
            selectedRow = row;
            updateAccessible();
            fireStateChanged();
            repaintBoth();
        }
    }

    private void moveSelection(int delta) {
        if (rows.isEmpty()) {
            return;
        }
        int current = selectedRow;
        int next;
        if (current < 0) {
            next = delta > 0 ? 0 : rows.size() - 1;
        } else {
            next = Math.max(0, Math.min(rows.size() - 1, current + delta));
        }
        selectRowIfAvailable(next);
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

    public int hoverRow() {
        return hoverRow;
    }

    /** Public helper: positions the hovered row and animates its highlight. */
    public void setHoverRow(int row) {
        if (row < -1 || row >= rows.size()) {
            throw new IllegalArgumentException("Row index out of range: " + row);
        }
        updateHoverRow(row);
    }

    private void updateHoverRow(int row) {
        if (row == hoverRow) {
            return;
        }
        hoverRow = row;
        animateHover(row >= 0 ? 1.0 : 0.0);
        repaintBoth();
    }

    private void updateHoverFromPoint(Point point, boolean fromView) {
        if (!isEnabled()) {
            return;
        }
        Point viewPoint = fromView ? point : toViewPoint(point);
        updateHoverRow(rowAtViewY(viewPoint.y));
    }

    private Point toViewPoint(Point point) {
        int originX = scrollPane.getX() > 0 ? scrollPane.getX() : AetherPainter.CONTROL_CHROME;
        int originY = scrollPane.getY() > 0 ? scrollPane.getY() : AetherPainter.CONTROL_CHROME;
        Point viewPosition = scrollPane.getViewport().getViewPosition();
        return new Point(point.x - originX + viewPosition.x,
                point.y - originY + viewPosition.y);
    }

    private int rowAtViewY(int y) {
        int header = headerHeight();
        if (y < header) {
            return -1;
        }
        int row = (y - header) / rowHeight();
        return row >= 0 && row < rows.size() ? row : -1;
    }

    public double hoverProgress() {
        return hoverProgress;
    }

    /** Directly sets hover progress for deterministic rendering/tests. */
    public void setHoverProgress(double progress) {
        cancelHoverTimer();
        hoverProgress = clamp01(progress);
        repaintBoth();
    }

    public boolean isFocusRingVisible() {
        return showFocusRing || keyboardFocus;
    }

    public void setShowFocusRing(boolean show) {
        this.showFocusRing = show;
        repaint();
    }

    public boolean isAnimating() {
        return hoverTimer != null && hoverTimer.isRunning();
    }

    private void animateHover(double target) {
        double clamped = clamp01(target);
        if (Math.abs(hoverProgress - clamped) < 1e-4) {
            hoverProgress = clamped;
            cancelHoverTimer();
            repaintBoth();
            return;
        }
        cancelHoverTimer();
        if (theme().reducedMotion()) {
            hoverProgress = clamped;
            repaintBoth();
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
            repaintBoth();
        });
        hoverTimer.setCoalesce(true);
        hoverTimer.start();
    }

    private void cancelHoverTimer() {
        if (hoverTimer != null) {
            hoverTimer.stop();
            hoverTimer = null;
        }
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleDescription("Aether table, " + rows.size()
                + " rows, " + columns.size() + " columns");
        if (selectedRow >= 0 && selectedRow < rows.size()) {
            getAccessibleContext().setAccessibleDescription("Aether table, selected row "
                    + (selectedRow + 1) + " of " + rows.size());
        }
    }

    private void repaintBoth() {
        repaint();
        tableView.repaint();
    }

    // ------------------------------------------------------------------ metrics & swing plumbing

    public int headerHeight() {
        return theme().density().controlHeight();
    }

    public int rowHeight() {
        return theme().density().controlHeight() + ROW_EXTRA_HEIGHT;
    }

    public int totalColumnWidth() {
        int total = 0;
        for (Column column : columns) {
            total += column.width;
        }
        return total;
    }

    /** Exposes the transparent scroll pane hosting the table rows. */
    public JScrollPane scrollPane() {
        return scrollPane;
    }

    /** Exposes the painted row view for headless rendering/tests. */
    public JComponent view() {
        return tableView;
    }

    @Override
    public Dimension getPreferredSize() {
        int width = Math.max(PREFERRED_MIN_WIDTH, totalColumnWidth());
        int bodyHeight = rows.isEmpty() ? rowHeight() * 2 : rows.size() * rowHeight();
        int visualHeight = Math.min(MAX_VISIBLE_HEIGHT, headerHeight() + bodyHeight);
        int chrome = AetherPainter.CONTROL_CHROME;
        return new Dimension(width + chrome * 2, visualHeight + chrome * 2);
    }

    @Override
    public void doLayout() {
        int chrome = AetherPainter.CONTROL_CHROME;
        int width = Math.max(0, getWidth() - chrome * 2);
        int height = Math.max(0, getHeight() - chrome * 2);
        scrollPane.setBounds(chrome, chrome, width, height);
    }

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        updateScrollUnits();
        repaintBoth();
    }

    @Override
    public void setSurfaceModeOverride(SurfaceMode mode) {
        super.setSurfaceModeOverride(mode);
        repaintBoth();
    }

    @Override
    public void setTransparencyOverride(TransparencyLevel level) {
        super.setTransparencyOverride(level);
        repaintBoth();
    }

    @Override
    public void setRadiusModeOverride(RadiusMode mode) {
        super.setRadiusModeOverride(mode);
        repaintBoth();
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        scrollPane.setEnabled(enabled);
        tableView.setEnabled(enabled);
        scrollPane.getVerticalScrollBar().setEnabled(enabled);
        scrollPane.getHorizontalScrollBar().setEnabled(enabled);
        if (!enabled) {
            hoverRow = -1;
            clickRow = -1;
            keyboardFocus = false;
            cancelHoverTimer();
            hoverProgress = 0.0;
        }
        setCursor(Cursor.getPredefinedCursor(Cursor.DEFAULT_CURSOR));
        repaintBoth();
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
                new Rectangle2D.Double(0, 0, width, height), AetherPainter.CONTROL_CHROME, radius);
        if (isContainerSurfaceVisible()) {
            AetherPainter.paintShadows(g2, shape, radius,
                    Tokens.shadows(theme().themeMode()), theme());
            AetherPainter.paintGlassSurface(g2, shape, theme(), style,
                    palette.color(ColorRole.SURFACE), palette.color(ColorRole.MIST),
                    palette.color(ColorRole.PEACH), style.fillOpacity(), true);
        }
        if (isFocusRingVisible()) {
            AetherPainter.paintFocusRing(g2, shape, radius,
                    palette.color(ColorRole.PRIMARY), theme());
        }
        g2.dispose();
    }

    @Override
    public void paint(Graphics g) {
        if (isEnabled()) {
            super.paint(g);
            return;
        }
        int width = getWidth();
        int height = getHeight();
        if (width <= 0 || height <= 0) {
            return;
        }
        BufferedImage layer = new BufferedImage(width, height, BufferedImage.TYPE_INT_ARGB);
        Graphics2D layerGraphics = layer.createGraphics();
        super.paint(layerGraphics);
        layerGraphics.dispose();
        Graphics2D g2 = (Graphics2D) g.create();
        g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, (float) DISABLED_ALPHA));
        g2.drawImage(layer, 0, 0, null);
        g2.dispose();
    }

    private static double clamp01(double value) {
        return Math.max(0.0, Math.min(1.0, value));
    }

    /** Painted row/header view hosted by the transparent scroll pane. */
    private final class TableView extends JPanel {
        private static final long serialVersionUID = 1L;

        TableView() {
            setOpaque(false);
            setLayout(null);
        }

        @Override
        public Dimension getPreferredSize() {
            int width = columns.isEmpty() ? PREFERRED_MIN_WIDTH : Math.max(1, totalColumnWidth());
            int bodyHeight = rows.isEmpty() ? rowHeight() * 2 : rows.size() * rowHeight();
            return new Dimension(width, headerHeight() + bodyHeight);
        }

        private int[] effectiveWidths(int viewWidth) {
            int count = columns.size();
            int[] widths = new int[count];
            int total = 0;
            for (int i = 0; i < count; i++) {
                widths[i] = columns.get(i).width;
                total += widths[i];
            }
            if (count > 0 && viewWidth > total) {
                int extra = viewWidth - total;
                int base = extra / count;
                int remainder = extra % count;
                for (int i = 0; i < count; i++) {
                    widths[i] += base + (i < remainder ? 1 : 0);
                }
            }
            return widths;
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
            double radius = effectiveRadius(RadiusShape.PANEL);
            RoundRectangle2D.Double clip = AetherPainter.rounded(0, 0, width, height, radius);
            g2.clip(clip);

            SurfaceStyle style = resolveSurfaceStyle();
            Palette palette = palette();
            boolean container = isContainerSurfaceVisible();
            int header = headerHeight();
            int rowH = rowHeight();
            Color textColor = palette.color(ColorRole.TEXT);
            Color mutedColor = palette.color(ColorRole.MUTED);
            Font headerFont = Typography.bold(Typography.Role.CAPTION);
            Font cellFont = Typography.Role.CONTROL.font();

            if (container) {
                g2.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST),
                        style.tableHeadOpacity()));
                g2.fillRect(0, 0, width, Math.min(header, height));
                for (int r = 0; r < rows.size(); r++) {
                    if (r % 2 == 1) {
                        int y = header + r * rowH;
                        if (y >= height) {
                            break;
                        }
                        g2.setColor(AetherColors.withAlpha(palette.color(ColorRole.SURFACE),
                                style.tableRowOpacity()));
                        g2.fillRect(0, y, width, Math.min(rowH, height - y));
                    }
                }
            }

            if (hoverRow >= 0 && hoverRow < rows.size() && hoverProgress > 0.0) {
                int y = header + hoverRow * rowH;
                Color hoverColor = style.translucent()
                        ? AetherColors.withAlpha(palette.color(ColorRole.PRIMARY),
                        style.tableHoverOpacity() * clamp01(hoverProgress))
                        : AetherColors.withAlpha(palette.color(ColorRole.SOFT),
                        clamp01(hoverProgress));
                g2.setColor(hoverColor);
                g2.fillRect(0, y, width, Math.min(rowH, Math.max(0, height - y)));
            }

            if (selectedRow >= 0 && selectedRow < rows.size()) {
                int y = header + selectedRow * rowH;
                if (y < height) {
                    int h = Math.min(rowH, height - y);
                    g2.setColor(AetherColors.withAlpha(palette.color(ColorRole.PRIMARY),
                            SELECTED_TINT_ALPHA));
                    g2.fillRect(0, y, width, h);
                    double barHeight = Math.min(SELECTED_BAR_HEIGHT, h);
                    double barY = y + (h - barHeight) / 2.0;
                    RoundRectangle2D.Double bar = AetherPainter.rounded(
                            Tokens.SPACING[0], barY, SELECTED_BAR_WIDTH, barHeight,
                            SELECTED_BAR_WIDTH / 2.0);
                    g2.setColor(palette.color(ColorRole.PRIMARY));
                    g2.fill(bar);
                }
            }

            int[] widths = effectiveWidths(width);
            if (!columns.isEmpty()) {
                int x = 0;
                for (int c = 0; c < columns.size(); c++) {
                    Column column = columns.get(c);
                    Rectangle2D headerCell = new Rectangle2D.Double(x, 0, widths[c], header);
                    drawCell(g2, column.label.toUpperCase(java.util.Locale.ROOT), headerFont,
                            mutedColor, headerCell, column.align);
                    x += widths[c];
                }
            }

            for (int r = 0; r < rows.size(); r++) {
                int y = header + r * rowH;
                if (y >= height) {
                    break;
                }
                String[] cells = rows.get(r);
                int x = 0;
                for (int c = 0; c < columns.size(); c++) {
                    String value = c < cells.length ? cells[c] : "";
                    Rectangle2D cell = new Rectangle2D.Double(x, y, widths[c], rowH);
                    drawCell(g2, value, cellFont, textColor, cell, columns.get(c).align);
                    x += widths[c];
                }
            }

            if (rows.isEmpty()) {
                int bodyY = header;
                int bodyHeight = Math.max(rowH * 2, height - bodyY);
                Rectangle2D emptyArea = new Rectangle2D.Double(0, bodyY, width, bodyHeight);
                AetherPainter.drawCenteredText(g2, emptyText, Typography.Role.CONTROL.font(),
                        mutedColor, emptyArea);
            }
            g2.dispose();
        }

        private void drawCell(Graphics2D g2, String text, Font font, Color color,
                              Rectangle2D cell, Align align) {
            if (text == null || text.isEmpty()) {
                return;
            }
            Graphics2D gg = (Graphics2D) g2.create();
            AetherPainter.enableQuality(gg);
            gg.clip(cell);
            gg.setFont(font);
            gg.setColor(color);
            FontMetrics fm = gg.getFontMetrics();
            double available = Math.max(0.0, cell.getWidth() - CELL_PADDING_H * 2);
            String shown = text;
            if (fm.stringWidth(shown) > available && available > 0) {
                shown = ellipsize(fm, text, (int) available);
            }
            float x;
            switch (align) {
                case CENTER -> x = (float) (cell.getX() + (cell.getWidth() - fm.stringWidth(shown)) / 2.0);
                case RIGHT -> x = (float) (cell.getMaxX() - CELL_PADDING_H - fm.stringWidth(shown));
                default -> x = (float) (cell.getX() + CELL_PADDING_H);
            }
            float baseline = (float) (cell.getY() + (cell.getHeight() - fm.getHeight()) / 2.0
                    + fm.getAscent());
            gg.drawString(shown, x, baseline);
            gg.dispose();
        }

        private String ellipsize(FontMetrics fm, String text, int maxWidth) {
            String ellipsis = "…";
            int ellipsisWidth = fm.stringWidth(ellipsis);
            if (ellipsisWidth > maxWidth) {
                return "";
            }
            int low = 0;
            int high = text.length();
            while (low < high) {
                int mid = (low + high + 1) / 2;
                if (fm.stringWidth(text.substring(0, mid)) + ellipsisWidth <= maxWidth) {
                    low = mid;
                } else {
                    high = mid - 1;
                }
            }
            return text.substring(0, low) + ellipsis;
        }
    }

    /** Minimal zero-decoration scrollbar so long tables scroll without platform chrome. */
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
            double x;
            double y;
            if (bounds.width <= bounds.height) {
                x = bounds.x + (bounds.width - width) / 2.0;
                y = bounds.y + inset;
            } else {
                x = bounds.x + inset;
                y = bounds.y + (bounds.height - width) / 2.0;
            }
            double length = Math.max(0.0, Math.max(bounds.width, bounds.height) - inset * 2.0);
            RoundRectangle2D.Double thumb = bounds.width <= bounds.height
                    ? AetherPainter.rounded(x, y, width, Math.max(0.0, bounds.height - inset * 2.0),
                    width / 2.0)
                    : AetherPainter.rounded(x, y, Math.max(0.0, bounds.width - inset * 2.0), width,
                    width / 2.0);
            if (length <= 0) {
                g2.dispose();
                return;
            }
            g2.setColor(AetherColors.withAlpha(theme().color(ColorRole.MUTED), SCROLLBAR_THUMB_ALPHA));
            g2.fill(thumb);
            g2.dispose();
        }
    }
}
