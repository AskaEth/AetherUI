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
import javax.swing.InputMap;
import javax.swing.JComponent;
import javax.swing.KeyStroke;
import javax.swing.Timer;
import java.awt.AlphaComposite;
import java.awt.BasicStroke;
import java.awt.Color;
import java.awt.Composite;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.Rectangle;
import java.awt.Shape;
import java.awt.event.ActionEvent;
import java.awt.event.FocusAdapter;
import java.awt.event.FocusEvent;
import java.awt.event.KeyEvent;
import java.awt.event.MouseAdapter;
import java.awt.event.MouseEvent;
import java.awt.geom.AffineTransform;
import java.awt.geom.Ellipse2D;
import java.awt.geom.Path2D;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.math.BigDecimal;
import java.math.MathContext;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashSet;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Objects;
import java.util.Set;

/**
 * Data chart with line, area, bar and sparkline types. Labels are evenly spaced and up to
 * four named series are drawn with the palette data colours and distinct line dashes.
 * Non-finite or {@code null} values are treated as missing and break line/area traces.
 * The chart provides a legend that toggles series visibility (keeping at least one visible
 * and reconciling hidden state by stable series name), keyboard/pointer sample inspection
 * and an expandable data-table projection with an accessible summary. The root surface
 * follows ContainerMode (OFF by default) plus local surface/transparency/radius overrides;
 * PANEL corners, outward soft shadow, no solid border and no inner shadow.
 */
public class AetherChart extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** Chart geometry variant matching Web {@code data-ae-chart}. */
    public enum Type {
        LINE("line"),
        AREA("area"),
        BAR("bar"),
        SPARKLINE("sparkline");

        private final String key;

        Type(String key) {
            this.key = key;
        }

        public String key() {
            return key;
        }

        public static Type fromKey(String key) {
            if (key != null) {
                for (Type type : values()) {
                    if (type.key.equals(key)) {
                        return type;
                    }
                }
            }
            throw new IllegalArgumentException("Unsupported chart type: " + key);
        }
    }

    /** One named series; {@code null} entries are treated as missing when applied. */
    public static final class Series {
        private final String name;
        private final List<Double> values;

        public Series(String name, Double... values) {
            if (values == null) {
                throw new IllegalArgumentException("Series values must not be null");
            }
            this.name = name;
            this.values = Collections.unmodifiableList(new ArrayList<>(Arrays.asList(values)));
        }

        public Series(String name, List<Double> values) {
            if (values == null) {
                throw new IllegalArgumentException("Series values must not be null");
            }
            this.name = name;
            this.values = Collections.unmodifiableList(new ArrayList<>(values));
        }

        public String name() {
            return name;
        }

        public int valueCount() {
            return values.size();
        }

        public Double valueAt(int index) {
            return values.get(index);
        }

        public List<Double> values() {
            return values;
        }
    }

    private static final class DataSeries {
        final String name;
        final double[] values;

        DataSeries(String name, double[] values) {
            this.name = name;
            this.values = values;
        }
    }

    /** Web .ae-data-title 1rem (16px) bold. */
    private static final int TITLE_FONT_SIZE = 16;
    /** Web .ae-chart-legend .ae-btn font-size .875rem (14px). */
    private static final int LEGEND_FONT_SIZE = 14;
    /** Web .ae-chart-axis / .ae-chart-times font-size .8125rem (13px). */
    private static final int LABEL_FONT_SIZE = 13;
    /** Web .ae-chart-value base .875rem (14px). */
    private static final int READOUT_FONT_SIZE = 14;
    /** Web .ae-chart-data-toggle font-size .8125rem (13px). */
    private static final int TOGGLE_FONT_SIZE = 13;
    /** Web .ae-chart caption / table header .75rem (12px). */
    private static final int TABLE_HEADER_FONT_SIZE = 12;
    /** Web .ae-chart table cell .875rem (14px). */
    private static final int TABLE_CELL_FONT_SIZE = 14;

    /** Web .ae-chart-plot min-height 12rem = 192px. */
    public static final int MIN_PLOT_HEIGHT = Tokens.SPACING[6] * 4;
    /** Web sparkline .ae-chart-plot min-height 4rem = 64px. */
    public static final int SPARKLINE_PLOT_HEIGHT = Tokens.SPACING[6] + Tokens.SPACING[3];
    /** tokens.spacing[6] × 10 (480px): preferred minimum content width. */
    public static final int MIN_CONTENT_WIDTH = Tokens.SPACING[6] * 10;
    /** Web .ae-chart-legend .ae-btn min-height 44px. */
    public static final int LEGEND_ITEM_HEIGHT = 44;
    /** Web .ae-chart-legend gap .75rem (12px) inline. */
    private static final int LEGEND_GAP = Tokens.SPACING[2];
    /** Web .ae-chart-legend gap .5rem (8px) between rows. */
    private static final int LEGEND_ROW_GAP = Tokens.SPACING[1];
    /** Web legend button padding-inline .75rem (12px). */
    private static final int LEGEND_PADDING_H = Tokens.SPACING[2];
    /** Web legend key svg width 32px. */
    private static final int SWATCH_WIDTH = 32;
    /** Web .ae-chart-data-toggle gap 10px. */
    private static final int SWATCH_GAP = 10;
    /** Web .ae-chart-data-toggle padding-inline 14px. */
    private static final int TOGGLE_PADDING_H = 14;
    /** Web .ae-chart-data-toggle arrow 7px. */
    private static final int TOGGLE_ARROW_SIZE = 7;
    /** tokens.spacing[2] (12): section gaps matching Web 0.75rem margins. */
    private static final int SECTION_GAP = Tokens.SPACING[2];
    /** tokens.spacing[3] (16): plot frame top margin (Web 1rem). */
    private static final int FRAME_GAP = Tokens.SPACING[3];
    /** tokens.spacing[4] (24): title row height (Web 1.5 line-height × 1rem). */
    private static final int TITLE_HEIGHT = Tokens.SPACING[4];
    /** Web readout line height 1.5 × .875rem ≈ 20px. */
    private static final int READOUT_HEIGHT = 20;
    /** Web .ae-chart grid vertical inset 10 / 180 viewBox. */
    private static final int PLOT_VERTICAL_INSET = 10;
    /** Web .ae-chart trace x inset 12 / 600 viewBox. */
    private static final int PLOT_HORIZONTAL_INSET = 12;
    /** Web .ae-chart grid gap .625rem (10px) between axis column and plot. */
    private static final int AXIS_GAP = 10;
    /** Web grid axis column fit-content(28%). */
    private static final double AXIS_MAX_FRACTION = 0.28;
    /** Web .ae-chart grid row gap .5rem (8px). */
    private static final int TIMES_GAP = Tokens.SPACING[1];
    /** Web .ae-chart-times line-height .8125rem ≈ 18px. */
    private static final int TIMES_HEIGHT = 18;
    /** Web .ae-chart .ae-data-scroll padding 16px. */
    private static final int TABLE_PADDING = Tokens.SPACING[3];
    /** tokens.spacing[4] (24): data table row height. */
    private static final int TABLE_ROW_HEIGHT = Tokens.SPACING[4];
    /** Web .ae-chart trace stroke-width 2.5. */
    private static final float TRACE_WIDTH = 2.5f;
    /** Web .ae-area fill-opacity .12. */
    private static final double AREA_FILL_ALPHA = 0.12;
    /** Web .ae-chart .ae-trace dash patterns per series index. */
    private static final float[][] SERIES_DASHES = {
            null,
            {9f, 5f},
            {2f, 5f},
            {10f, 4f, 2f, 4f}
    };
    /** Web .ae-chart-refresh animation start opacity .75. */
    private static final double REFRESH_MIN_OPACITY = 0.75;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;

    /** Web maximum series count. */
    public static final int MAX_SERIES = 4;
    public static final String DEFAULT_TITLE = "趋势";
    public static final String DEFAULT_DATA_TOGGLE_LABEL = "查看全部数据";
    public static final String MISSING_TEXT = "缺测";
    public static final String EMPTY_TEXT = "暂无数据";
    public static final String TIME_LABEL = "时间";
    private static final ColorRole[] SERIES_ROLES = {
            ColorRole.DATA_BLUE,
            ColorRole.DATA_ROSE,
            ColorRole.DATA_TEAL,
            ColorRole.DATA_SLATE
    };

    private Type type = Type.LINE;
    private String title = DEFAULT_TITLE;
    private String unit = "";
    private List<String> labels = List.of();
    private List<DataSeries> series = List.of();
    private boolean animate;
    private final Set<String> hiddenSeries = new LinkedHashSet<>();

    private int selectedIndex = -1;
    private boolean dataExpanded;
    private boolean keyboardFocus;
    private boolean showFocusRing;
    private boolean toggleHover;

    private double dataToggleProgress;
    private double toggleStart;
    private double toggleTarget;
    private long toggleStartNanos;
    private int toggleDurationMs;
    private Timer toggleTimer;

    private double refreshProgress = 1.0;
    private double refreshStart;
    private double refreshTarget;
    private long refreshStartNanos;
    private int refreshDurationMs;
    private Timer refreshTimer;

    public AetherChart(AetherTheme theme) {
        super(theme);
        setLayout(null);
        setFocusable(true);
        getAccessibleContext().setAccessibleDescription("Aether chart");
        installListeners();
        updateAccessible();
    }

    private void installListeners() {
        MouseAdapter mouse = new MouseAdapter() {
            @Override
            public void mousePressed(MouseEvent e) {
                if (isEnabled() && e.getButton() == MouseEvent.BUTTON1) {
                    requestFocusInWindow();
                }
            }

            @Override
            public void mouseReleased(MouseEvent e) {
                if (!isEnabled() || e.getButton() != MouseEvent.BUTTON1) {
                    return;
                }
                Layout layout = layout(getWidth() > 0 ? getWidth() : getPreferredSize().width);
                int legendIndex = legendIndexAt(layout, e.getPoint());
                if (legendIndex >= 0) {
                    toggleSeries(legendIndex);
                    return;
                }
                if (layout.toggleRect != null && layout.toggleRect.contains(e.getPoint())) {
                    toggleData();
                    return;
                }
                if (layout.plotRect != null && layout.plotRect.contains(e.getPoint())) {
                    int index = indexAtX(layout.plotRect, e.getPoint().x);
                    if (index >= 0) {
                        selectIndex(index);
                    }
                }
            }

            @Override
            public void mouseMoved(MouseEvent e) {
                if (!isEnabled()) {
                    return;
                }
                Layout layout = layout(getWidth() > 0 ? getWidth() : getPreferredSize().width);
                boolean hover = layout.toggleRect != null && layout.toggleRect.contains(e.getPoint());
                if (hover != toggleHover) {
                    toggleHover = hover;
                    repaint();
                }
                if (layout.plotRect != null && layout.plotRect.contains(e.getPoint())) {
                    int index = indexAtX(layout.plotRect, e.getPoint().x);
                    if (index >= 0 && index != selectedIndex) {
                        selectIndex(index);
                    }
                }
            }

            @Override
            public void mouseExited(MouseEvent e) {
                if (toggleHover) {
                    toggleHover = false;
                    repaint();
                }
            }
        };
        addMouseListener(mouse);
        addMouseMotionListener(mouse);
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
        bindKey(inputMap, actionMap, KeyEvent.VK_LEFT, "aether-chart-prev", () -> moveSelection(-1));
        bindKey(inputMap, actionMap, KeyEvent.VK_DOWN, "aether-chart-prev", () -> moveSelection(-1));
        bindKey(inputMap, actionMap, KeyEvent.VK_RIGHT, "aether-chart-next", () -> moveSelection(1));
        bindKey(inputMap, actionMap, KeyEvent.VK_UP, "aether-chart-next", () -> moveSelection(1));
        bindKey(inputMap, actionMap, KeyEvent.VK_HOME, "aether-chart-first", () -> selectIndex(0));
        bindKey(inputMap, actionMap, KeyEvent.VK_END, "aether-chart-last",
                () -> selectIndex(labels.size() - 1));
        bindKey(inputMap, actionMap, KeyEvent.VK_ENTER, "aether-chart-toggle-data", () -> {
            if (isDataToggleVisible()) {
                toggleData();
            }
        });
        bindKey(inputMap, actionMap, KeyEvent.VK_SPACE, "aether-chart-toggle-data", () -> {
            if (isDataToggleVisible()) {
                toggleData();
            }
        });
    }

    private void bindKey(InputMap inputMap, ActionMap actionMap, int keyCode, String name,
                         Runnable action) {
        KeyStroke stroke = KeyStroke.getKeyStroke(keyCode, 0, false);
        if (inputMap.get(stroke) != null) {
            return;
        }
        inputMap.put(stroke, name);
        actionMap.put(name, new AbstractAction() {
            @Override
            public void actionPerformed(ActionEvent e) {
                if (AetherChart.this.isEnabled()) {
                    action.run();
                }
            }
        });
    }

    // ------------------------------------------------------------------ data API

    public Type type() {
        return type;
    }

    /**
     * Switches the chart type while keeping the current data. {@code null} is rejected and
     * the previous type stays in effect.
     */
    public void setType(Type type) {
        this.type = requireType(type);
        triggerRefresh();
        updateAccessible();
        revalidate();
        repaint();
    }

    public String title() {
        return title;
    }

    public void setTitle(String title) {
        this.title = Objects.requireNonNullElse(title, "");
        updateAccessible();
        revalidate();
        repaint();
    }

    public String unit() {
        return unit;
    }

    public void setUnit(String unit) {
        this.unit = Objects.requireNonNullElse(unit, "");
        updateAccessible();
        revalidate();
        repaint();
    }

    /** Title with trimmed unit suffix as shown in the heading and accessible name. */
    public String displayTitle() {
        String trimmedUnit = unit.trim();
        return trimmedUnit.isEmpty() ? title : title + " · " + trimmedUnit;
    }

    public boolean isAnimate() {
        return animate;
    }

    /** Explicit opt-in for a short refresh fade (Web {@code animate} defaults off). */
    public void setAnimate(boolean animate) {
        this.animate = animate;
        repaint();
    }

    public List<String> labels() {
        return labels;
    }

    public int seriesCount() {
        return series.size();
    }

    public String seriesName(int index) {
        return series.get(index).name;
    }

    /** Normalised series values; missing samples are {@code null}. */
    public List<Double> seriesValues(int index) {
        double[] values = series.get(index).values;
        List<Double> out = new ArrayList<>(values.length);
        for (double value : values) {
            out.add(Double.isNaN(value) ? null : value);
        }
        return Collections.unmodifiableList(out);
    }

    /** Value of a sample; {@code null} means missing. */
    public Double valueAt(int seriesIndex, int sampleIndex) {
        double value = series.get(seriesIndex).values[sampleIndex];
        return Double.isNaN(value) ? null : value;
    }

    public void setData(List<String> labels, List<Series> series) {
        applyData(type, labels, series);
    }

    public void setData(Type type, List<String> labels, List<Series> series) {
        applyData(requireType(type), labels, series);
    }

    private static Type requireType(Type type) {
        if (type == null) {
            throw new IllegalArgumentException("Expected chart type, labels and up to four series");
        }
        return type;
    }

    private void applyData(Type nextType, List<String> rawLabels, List<Series> rawSeries) {
        if (rawLabels == null || rawSeries == null || rawSeries.size() > MAX_SERIES) {
            throw new IllegalArgumentException("Expected chart type, labels and up to four series");
        }
        List<String> nextLabels = new ArrayList<>(rawLabels.size());
        for (String label : rawLabels) {
            nextLabels.add(label == null ? "" : label);
        }
        List<DataSeries> nextSeries = new ArrayList<>(rawSeries.size());
        Set<String> names = new HashSet<>();
        for (Series item : rawSeries) {
            if (item == null || item.name == null || item.name.trim().isEmpty()
                    || names.contains(item.name) || item.values.size() != nextLabels.size()) {
                throw new IllegalArgumentException(
                        "Each series needs a unique name and one value per label");
            }
            names.add(item.name);
            double[] values = new double[item.values.size()];
            for (int i = 0; i < values.length; i++) {
                Double value = item.values.get(i);
                values[i] = value != null && Double.isFinite(value) ? value : Double.NaN;
            }
            nextSeries.add(new DataSeries(item.name, values));
        }

        String previousSelectedLabel = selectedIndex >= 0 && selectedIndex < labels.size()
                ? labels.get(selectedIndex) : null;
        Set<String> nextHidden = new LinkedHashSet<>();
        for (String name : hiddenSeries) {
            if (names.contains(name)) {
                nextHidden.add(name);
            }
        }
        if (!nextSeries.isEmpty() && nextHidden.size() >= nextSeries.size()) {
            nextHidden.clear();
        }
        hiddenSeries.clear();
        hiddenSeries.addAll(nextHidden);

        type = nextType;
        labels = Collections.unmodifiableList(nextLabels);
        series = Collections.unmodifiableList(nextSeries);
        if (keyboardFocus && previousSelectedLabel != null) {
            int preserved = labels.indexOf(previousSelectedLabel);
            selectedIndex = preserved >= 0 ? preserved : labels.size() - 1;
        } else {
            selectedIndex = labels.isEmpty() ? -1 : labels.size() - 1;
        }
        triggerRefresh();
        updateAccessible();
        revalidate();
        repaint();
    }

    public int visibleSeriesCount() {
        int count = 0;
        for (DataSeries item : series) {
            if (!hiddenSeries.contains(item.name)) {
                count++;
            }
        }
        return count;
    }

    public boolean isSeriesVisible(int index) {
        checkSeriesIndex(index);
        return !hiddenSeries.contains(series.get(index).name);
    }

    /**
     * Shows or hides a legend series; the last visible series cannot be hidden.
     * Returns whether the series is visible after the call.
     */
    public boolean setSeriesVisible(int index, boolean visible) {
        checkSeriesIndex(index);
        String name = series.get(index).name;
        if (visible) {
            hiddenSeries.remove(name);
        } else if (visibleSeriesCount() > 1) {
            hiddenSeries.add(name);
        }
        updateAccessible();
        repaint();
        return !hiddenSeries.contains(name);
    }

    /** Toggles a legend series; returns whether it is visible after the call. */
    public boolean toggleSeries(int index) {
        checkSeriesIndex(index);
        return setSeriesVisible(index, !isSeriesVisible(index));
    }

    /** Hidden series names in their current order. */
    public List<String> hiddenSeriesNames() {
        return List.copyOf(hiddenSeries);
    }

    private void checkSeriesIndex(int index) {
        if (index < 0 || index >= series.size()) {
            throw new IllegalArgumentException("Series index out of range: " + index);
        }
    }

    /** Palette colour role used by the series lane (blue, rose, teal, slate). */
    public static ColorRole seriesColorRole(int index) {
        if (index < 0 || index >= MAX_SERIES) {
            throw new IllegalArgumentException("Series index out of range: " + index);
        }
        return SERIES_ROLES[index];
    }

    public Color seriesColor(int index) {
        return palette().color(seriesColorRole(index));
    }

    // ------------------------------------------------------------------ inspection & toggles

    public int selectedIndex() {
        return selectedIndex;
    }

    /** Clamps and selects a sample for the readout, guide and accessible value text. */
    public void selectIndex(int index) {
        if (labels.isEmpty()) {
            if (selectedIndex != -1) {
                selectedIndex = -1;
                updateAccessible();
                repaint();
            }
            return;
        }
        int clamped = Math.max(0, Math.min(labels.size() - 1, index));
        if (clamped == selectedIndex) {
            return;
        }
        selectedIndex = clamped;
        updateAccessible();
        repaint();
    }

    public void moveSelection(int delta) {
        if (labels.isEmpty()) {
            return;
        }
        int base = selectedIndex < 0 ? 0 : selectedIndex;
        selectIndex(base + delta);
    }

    public boolean isDataExpanded() {
        return dataExpanded;
    }

    public boolean isDataToggleVisible() {
        return !labels.isEmpty() && !series.isEmpty();
    }

    public void setDataExpanded(boolean expanded) {
        if (dataExpanded == expanded) {
            return;
        }
        dataExpanded = expanded;
        animateToggle(expanded ? 1.0 : 0.0);
        revalidate();
        repaint();
    }

    public void toggleData() {
        setDataExpanded(!dataExpanded);
    }

    public double dataToggleProgress() {
        return dataToggleProgress;
    }

    /** Directly sets the data toggle arrow progress for deterministic rendering/tests. */
    public void setDataToggleProgress(double progress) {
        cancelToggleTimer();
        dataToggleProgress = clamp01(progress);
        repaint();
    }

    public double refreshProgress() {
        return refreshProgress;
    }

    /** Directly sets the refresh fade progress for deterministic rendering/tests. */
    public void setRefreshProgress(double progress) {
        cancelRefreshTimer();
        refreshProgress = clamp01(progress);
        repaint();
    }

    public boolean isAnimating() {
        return (toggleTimer != null && toggleTimer.isRunning())
                || (refreshTimer != null && refreshTimer.isRunning());
    }

    public boolean isFocusRingVisible() {
        return showFocusRing || keyboardFocus;
    }

    public void setShowFocusRing(boolean show) {
        this.showFocusRing = show;
        repaint();
    }

    // ------------------------------------------------------------------ accessible projection

    public List<String> dataTableHeader() {
        List<String> header = new ArrayList<>(series.size() + 1);
        header.add(TIME_LABEL);
        for (DataSeries item : series) {
            header.add(item.name);
        }
        return Collections.unmodifiableList(header);
    }

    /** Full data-table projection including hidden series columns; missing cells use 缺测. */
    public List<String[]> dataTableRows() {
        List<String[]> rows = new ArrayList<>(labels.size());
        for (int i = 0; i < labels.size(); i++) {
            String[] row = new String[series.size() + 1];
            row[0] = labels.get(i);
            for (int s = 0; s < series.size(); s++) {
                row[s + 1] = formatCell(series.get(s).values[i]);
            }
            rows.add(row);
        }
        return rows;
    }

    /** Plain-text accessible data summary with title, labels, series and missing markers. */
    public String dataSummary() {
        StringBuilder sb = new StringBuilder();
        sb.append(displayTitle());
        if (labels.isEmpty() || series.isEmpty()) {
            sb.append('\n').append(EMPTY_TEXT);
            return sb.toString();
        }
        for (int i = 0; i < labels.size(); i++) {
            sb.append('\n').append(labels.get(i));
            for (int s = 0; s < series.size(); s++) {
                DataSeries item = series.get(s);
                sb.append(" | ").append(item.name).append(": ")
                        .append(formatCell(item.values[i]));
            }
        }
        return sb.toString();
    }

    /** Visible readout parts for the selected sample (label then visible series values). */
    public List<String> readoutValues() {
        if (!hasRenderableData() || selectedIndex < 0 || selectedIndex >= labels.size()) {
            return List.of(EMPTY_TEXT);
        }
        List<String> values = new ArrayList<>(visibleSeriesCount() + 1);
        values.add(labels.get(selectedIndex));
        for (int s = 0; s < series.size(); s++) {
            if (!isSeriesVisible(s)) {
                continue;
            }
            DataSeries item = series.get(s);
            values.add(item.name + ": " + formatCell(item.values[selectedIndex]));
        }
        return values;
    }

    /** Accessible value text mirroring Web {@code aria-valuetext}. */
    public String accessibleValueText() {
        return String.join(", ", readoutValues());
    }

    private String formatCell(double raw) {
        return Double.isNaN(raw) ? MISSING_TEXT : formatValue(raw) + unit;
    }

    private static String formatValue(double value) {
        if (value == Math.rint(value) && Math.abs(value) < 1e15) {
            return String.valueOf((long) value);
        }
        return BigDecimal.valueOf(value).stripTrailingZeros().toPlainString();
    }

    private static String formatAxisValue(double value) {
        if (value == 0.0) {
            return "0";
        }
        return new BigDecimal(value).round(new MathContext(4)).stripTrailingZeros().toPlainString();
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleName(displayTitle());
        getAccessibleContext().setAccessibleDescription("Aether chart (" + type.key() + "), "
                + labels.size() + " labels, " + series.size() + " series");
    }

    // ------------------------------------------------------------------ geometry

    private Font titleFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, TITLE_FONT_SIZE);
    }

    private Font legendFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, LEGEND_FONT_SIZE);
    }

    private Font axisFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.PLAIN, LABEL_FONT_SIZE);
    }

    private Font readoutFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, READOUT_FONT_SIZE);
    }

    private Font toggleFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, TOGGLE_FONT_SIZE);
    }

    private Font tableHeaderFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, TABLE_HEADER_FONT_SIZE);
    }

    private Font tableCellFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.PLAIN, TABLE_CELL_FONT_SIZE);
    }

    private int padding() {
        return theme().density().cardPadding();
    }

    private boolean hasRenderableData() {
        return !labels.isEmpty() && !series.isEmpty() && computeRange() != null;
    }

    /** Visible finite range adjusted like Web: zero baseline except sparkline with spread. */
    private double[] computeRange() {
        double min = Double.POSITIVE_INFINITY;
        double max = Double.NEGATIVE_INFINITY;
        for (int s = 0; s < series.size(); s++) {
            if (hiddenSeries.contains(series.get(s).name)) {
                continue;
            }
            for (double value : series.get(s).values) {
                if (Double.isNaN(value)) {
                    continue;
                }
                min = Math.min(min, value);
                max = Math.max(max, value);
            }
        }
        if (max == Double.NEGATIVE_INFINITY || min == Double.POSITIVE_INFINITY) {
            return null;
        }
        if (type != Type.SPARKLINE || min == max) {
            min = Math.min(0.0, min);
            max = Math.max(0.0, max);
            if (min == max) {
                max = 1.0;
            }
        }
        return new double[] {min, max};
    }

    private static final class Layout {
        int inset;
        int contentX;
        int contentWidth;
        int titleY;
        int titleHeight;
        int legendY = -1;
        int legendHeight;
        final List<Rectangle> legendItems = new ArrayList<>();
        final List<Integer> legendSeries = new ArrayList<>();
        int frameY = -1;
        int frameHeight;
        Rectangle axisRect;
        Rectangle plotRect;
        Rectangle timesRect;
        int readoutY;
        int readoutHeight;
        int toggleY = -1;
        int toggleHeight;
        Rectangle toggleRect;
        int tableY = -1;
        int tableHeight;
        Rectangle tableRect;
        int totalHeight;
    }

    private Layout layout(int width) {
        Layout layout = new Layout();
        int inset = AetherPainter.CARD_CHROME + padding();
        layout.inset = inset;
        layout.contentX = inset;
        layout.contentWidth = Math.max(0, width - inset * 2);
        int cursorY = inset;

        layout.titleY = cursorY;
        layout.titleHeight = TITLE_HEIGHT;
        cursorY += layout.titleHeight;

        if (series.size() >= 2) {
            cursorY += SECTION_GAP;
            layout.legendY = cursorY;
            FontMetrics legendFm = getFontMetrics(legendFont());
            int x = layout.contentX;
            int rowY = cursorY;
            int rowHeight = LEGEND_ITEM_HEIGHT;
            for (int i = 0; i < series.size(); i++) {
                int itemWidth = Math.max(44, LEGEND_PADDING_H * 2 + SWATCH_WIDTH + SWATCH_GAP
                        + legendFm.stringWidth(series.get(i).name));
                itemWidth = Math.min(itemWidth, Math.max(44, layout.contentWidth));
                if (x > layout.contentX && x + itemWidth > layout.contentX + layout.contentWidth) {
                    x = layout.contentX;
                    rowY += rowHeight + LEGEND_ROW_GAP;
                }
                layout.legendItems.add(new Rectangle(x, rowY, itemWidth, rowHeight));
                layout.legendSeries.add(i);
                x += itemWidth + LEGEND_GAP;
            }
            layout.legendHeight = rowY + rowHeight - layout.legendY;
            cursorY = layout.legendY + layout.legendHeight;
        }

        if (hasRenderableData()) {
            cursorY += FRAME_GAP;
            layout.frameY = cursorY;
            int plotHeight = type == Type.SPARKLINE ? SPARKLINE_PLOT_HEIGHT : MIN_PLOT_HEIGHT;
            if (type == Type.SPARKLINE) {
                layout.plotRect = new Rectangle(layout.contentX, cursorY,
                        Math.max(1, layout.contentWidth), plotHeight);
                layout.frameHeight = plotHeight;
            } else {
                FontMetrics axisFm = getFontMetrics(axisFont());
                double[] range = computeRange();
                String[] axisText = {
                        formatAxisValue(range[1]),
                        formatAxisValue(range[0] / 2.0 + range[1] / 2.0),
                        formatAxisValue(range[0])
                };
                int maxAxis = 0;
                for (String text : axisText) {
                    maxAxis = Math.max(maxAxis, axisFm.stringWidth(text));
                }
                int axisWidth = Math.min(maxAxis,
                        (int) Math.floor(layout.contentWidth * AXIS_MAX_FRACTION));
                int plotX = layout.contentX + axisWidth + AXIS_GAP;
                int plotWidth = Math.max(1, layout.contentX + layout.contentWidth - plotX);
                layout.axisRect = new Rectangle(layout.contentX, cursorY, axisWidth, plotHeight);
                layout.plotRect = new Rectangle(plotX, cursorY, plotWidth, plotHeight);
                layout.timesRect = new Rectangle(plotX, cursorY + plotHeight + TIMES_GAP,
                        plotWidth, TIMES_HEIGHT);
                layout.frameHeight = plotHeight + TIMES_GAP + TIMES_HEIGHT;
            }
            cursorY += layout.frameHeight;
        }

        cursorY += SECTION_GAP;
        layout.readoutY = cursorY;
        layout.readoutHeight = READOUT_HEIGHT;
        cursorY += layout.readoutHeight;

        if (isDataToggleVisible()) {
            cursorY += SECTION_GAP;
            layout.toggleY = cursorY;
            layout.toggleHeight = theme().density().controlHeight();
            FontMetrics toggleFm = getFontMetrics(toggleFont());
            int toggleWidth = Math.min(layout.contentWidth, TOGGLE_PADDING_H * 2
                    + toggleFm.stringWidth(DEFAULT_DATA_TOGGLE_LABEL) + SWATCH_GAP
                    + TOGGLE_ARROW_SIZE);
            layout.toggleRect = new Rectangle(layout.contentX, cursorY,
                    Math.max(44, toggleWidth), layout.toggleHeight);
            cursorY += layout.toggleHeight;
            if (dataExpanded) {
                cursorY += SECTION_GAP;
                layout.tableY = cursorY;
                layout.tableHeight = TABLE_PADDING * 2
                        + (labels.size() + 1) * TABLE_ROW_HEIGHT;
                layout.tableRect = new Rectangle(layout.contentX, cursorY,
                        Math.max(1, layout.contentWidth), layout.tableHeight);
                cursorY += layout.tableHeight;
            }
        }

        layout.totalHeight = cursorY + inset;
        return layout;
    }

    private Layout currentLayout() {
        int width = getWidth() > 0 ? getWidth() : getPreferredSize().width;
        return layout(width);
    }

    /** Bounds of a legend toggle in component coordinates, or {@code null} when absent. */
    public Rectangle legendBounds(int seriesIndex) {
        Layout layout = currentLayout();
        int position = layout.legendSeries.indexOf(seriesIndex);
        if (position < 0) {
            return null;
        }
        return new Rectangle(layout.legendItems.get(position));
    }

    /** Bounds of the data toggle pill in component coordinates, or {@code null}. */
    public Rectangle dataToggleBounds() {
        Layout layout = currentLayout();
        return layout.toggleRect == null ? null : new Rectangle(layout.toggleRect);
    }

    /** Bounds of the plot area in component coordinates, or {@code null} when empty. */
    public Rectangle plotBounds() {
        Layout layout = currentLayout();
        return layout.plotRect == null ? null : new Rectangle(layout.plotRect);
    }

    private int legendIndexAt(Layout layout, java.awt.Point point) {
        for (int i = 0; i < layout.legendItems.size(); i++) {
            if (layout.legendItems.get(i).contains(point)) {
                return layout.legendSeries.get(i);
            }
        }
        return -1;
    }

    private double xForIndex(Rectangle plot, int index) {
        int count = labels.size();
        if (count <= 0) {
            return plot.getCenterX();
        }
        if (type == Type.BAR) {
            return plot.getX() + (index + 0.5) * plot.getWidth() / count;
        }
        if (count == 1) {
            return plot.getCenterX();
        }
        double inset = Math.min(PLOT_HORIZONTAL_INSET, plot.getWidth() / 4.0);
        double left = plot.getX() + inset;
        double right = plot.getMaxX() - inset;
        return left + (right - left) * index / (count - 1);
    }

    private int indexAtX(Rectangle plot, int x) {
        int count = labels.size();
        if (count <= 0 || plot.width <= 0) {
            return -1;
        }
        if (type == Type.BAR) {
            double ratio = (x - plot.getX()) / plot.getWidth();
            int index = (int) Math.floor(ratio * count);
            return Math.max(0, Math.min(count - 1, index));
        }
        if (count == 1) {
            return 0;
        }
        double inset = Math.min(PLOT_HORIZONTAL_INSET, plot.getWidth() / 4.0);
        double left = plot.getX() + inset;
        double right = plot.getMaxX() - inset;
        double ratio = (x - left) / Math.max(1.0, right - left);
        int index = (int) Math.round(ratio * (count - 1));
        return Math.max(0, Math.min(count - 1, index));
    }

    private double yForValue(Rectangle plot, double value, double[] range) {
        double inset = type == Type.SPARKLINE ? 4.0 : PLOT_VERTICAL_INSET;
        double top = plot.getY() + inset;
        double bottom = plot.getMaxY() - inset;
        double span = range[1] - range[0];
        double ratio = span == 0 ? 0.5 : (value - range[0]) / span;
        return bottom - ratio * (bottom - top);
    }

    // ------------------------------------------------------------------ animations

    private void triggerRefresh() {
        if (animate && hasRenderableData()) {
            refreshProgress = 0.0;
            animateRefresh(1.0);
        } else {
            cancelRefreshTimer();
            refreshProgress = 1.0;
        }
    }

    private void animateRefresh(double target) {
        double clamped = clamp01(target);
        if (Math.abs(refreshProgress - clamped) < 1e-4) {
            refreshProgress = clamped;
            cancelRefreshTimer();
            repaint();
            return;
        }
        cancelRefreshTimer();
        if (theme().reducedMotion()) {
            refreshProgress = clamped;
            repaint();
            return;
        }
        refreshStart = refreshProgress;
        refreshTarget = clamped;
        refreshDurationMs = Math.max(1,
                (int) Math.round(Motion.FAST_MS * Math.abs(refreshTarget - refreshStart)));
        refreshStartNanos = System.nanoTime();
        refreshTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - refreshStartNanos) / 1_000_000.0;
            double raw = elapsed / refreshDurationMs;
            if (raw >= 1.0) {
                refreshProgress = refreshTarget;
                ((Timer) e.getSource()).stop();
                refreshTimer = null;
            } else {
                refreshProgress = refreshStart
                        + (refreshTarget - refreshStart) * Easing.ease(raw);
            }
            repaint();
        });
        refreshTimer.setCoalesce(true);
        refreshTimer.start();
    }

    private void cancelRefreshTimer() {
        if (refreshTimer != null) {
            refreshTimer.stop();
            refreshTimer = null;
        }
    }

    private void animateToggle(double target) {
        double clamped = clamp01(target);
        if (Math.abs(dataToggleProgress - clamped) < 1e-4) {
            dataToggleProgress = clamped;
            cancelToggleTimer();
            repaint();
            return;
        }
        cancelToggleTimer();
        if (theme().reducedMotion()) {
            dataToggleProgress = clamped;
            repaint();
            return;
        }
        toggleStart = dataToggleProgress;
        toggleTarget = clamped;
        toggleDurationMs = Math.max(1,
                (int) Math.round(Motion.FAST_MS * Math.abs(toggleTarget - toggleStart)));
        toggleStartNanos = System.nanoTime();
        toggleTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - toggleStartNanos) / 1_000_000.0;
            double raw = elapsed / toggleDurationMs;
            if (raw >= 1.0) {
                dataToggleProgress = toggleTarget;
                ((Timer) e.getSource()).stop();
                toggleTimer = null;
            } else {
                dataToggleProgress = toggleStart
                        + (toggleTarget - toggleStart) * Easing.ease(raw);
            }
            repaint();
        });
        toggleTimer.setCoalesce(true);
        toggleTimer.start();
    }

    private void cancelToggleTimer() {
        if (toggleTimer != null) {
            toggleTimer.stop();
            toggleTimer = null;
        }
    }

    private static double clamp01(double value) {
        return Math.max(0.0, Math.min(1.0, value));
    }

    // ------------------------------------------------------------------ sizing & overrides

    @Override
    public Dimension getPreferredSize() {
        int inset = AetherPainter.CARD_CHROME + padding();
        int titleWidth = getFontMetrics(titleFont()).stringWidth(displayTitle());
        int contentWidth = Math.max(MIN_CONTENT_WIDTH, titleWidth);
        Layout layout = layout(contentWidth + inset * 2);
        return new Dimension(contentWidth + inset * 2, layout.totalHeight);
    }

    @Override
    public void doLayout() {
        // Painted component; layout geometry is derived on demand.
    }

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        updateAccessible();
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
        if (!enabled) {
            toggleHover = false;
            keyboardFocus = false;
            cancelToggleTimer();
            cancelRefreshTimer();
        }
        repaint();
    }

    // ------------------------------------------------------------------ painting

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
                    Tokens.shadows(theme().themeMode()), theme());
            AetherPainter.paintGlassSurface(g2, shape, theme(), style,
                    palette.color(ColorRole.SURFACE), palette.color(ColorRole.MIST),
                    palette.color(ColorRole.PEACH), style.fillOpacity(), true);
        }
        Layout layout = layout(width);
        paintTitle(g2, layout, palette);
        if (layout.legendY >= 0) {
            paintLegend(g2, layout, style, palette);
        }
        if (layout.plotRect != null) {
            paintFrame(g2, layout, palette);
            paintPlot(g2, layout, palette);
            if (isFocusRingVisible()) {
                RoundRectangle2D.Double plotShape = AetherPainter.rounded(
                        layout.plotRect.x, layout.plotRect.y,
                        layout.plotRect.width, layout.plotRect.height,
                        Math.min(8, effectiveRadius(RadiusShape.MICRO)));
                AetherPainter.paintFocusRing(g2, plotShape,
                        Math.min(8, effectiveRadius(RadiusShape.MICRO)),
                        palette.color(ColorRole.PRIMARY), theme());
            }
        }
        paintReadout(g2, layout, palette);
        if (layout.toggleRect != null) {
            paintDataToggle(g2, layout, style, palette);
        }
        if (layout.tableRect != null) {
            paintDataTable(g2, layout, palette);
        }
        g2.dispose();
    }

    private void paintTitle(Graphics2D g2, Layout layout, Palette palette) {
        if (layout.contentWidth <= 0) {
            return;
        }
        Font font = titleFont();
        FontMetrics fm = getFontMetrics(font);
        int baseline = layout.titleY + (layout.titleHeight - fm.getHeight()) / 2 + fm.getAscent();
        drawClipped(g2, displayTitle(), font, palette.color(ColorRole.TEXT),
                layout.contentX, baseline, layout.contentWidth);
    }

    private void paintLegend(Graphics2D g2, Layout layout, SurfaceStyle style, Palette palette) {
        if (layout.contentWidth <= 0) {
            return;
        }
        double micro = effectiveRadius(RadiusShape.MICRO);
        Font font = legendFont();
        FontMetrics fm = getFontMetrics(font);
        for (int i = 0; i < layout.legendItems.size(); i++) {
            Rectangle rect = layout.legendItems.get(i);
            int seriesIndex = layout.legendSeries.get(i);
            boolean visible = isSeriesVisible(seriesIndex);
            RoundRectangle2D.Double pill = AetherPainter.rounded(
                    rect.x, rect.y, rect.width, rect.height,
                    Math.min(micro, rect.height / 2.0));
            AetherPainter.paintGlassSurface(g2, pill, theme(), style,
                    palette.color(ColorRole.SOFT), palette.color(ColorRole.MIST),
                    palette.color(ColorRole.PEACH),
                    style.translucent() ? style.softOpacity() : 1.0, true);
            double cy = rect.getCenterY();
            double swatchX = rect.x + LEGEND_PADDING_H;
            Color seriesColor = palette.color(SERIES_ROLES[seriesIndex]);
            drawLine(g2, swatchX, cy, swatchX + SWATCH_WIDTH, cy, seriesColor,
                    TRACE_WIDTH, SERIES_DASHES[seriesIndex]);
            String name = series.get(seriesIndex).name;
            int textX = (int) Math.round(swatchX + SWATCH_WIDTH + SWATCH_GAP);
            int available = rect.x + rect.width - LEGEND_PADDING_H - textX;
            Color textColor = visible ? palette.color(ColorRole.TEXT) : palette.color(ColorRole.MUTED);
            int baseline = (int) Math.round(cy - fm.getHeight() / 2.0 + fm.getAscent());
            drawClipped(g2, name, font, textColor, textX, baseline, available);
            if (!visible && available > 0) {
                double strikeY = cy;
                double strikeEnd = textX + Math.min(fm.stringWidth(name), available);
                drawLine(g2, textX, strikeY, strikeEnd, strikeY, textColor, 1.2f, null);
            }
        }
    }

    private void paintFrame(Graphics2D g2, Layout layout, Palette palette) {
        if (layout.plotRect == null || type == Type.SPARKLINE) {
            return;
        }
        double[] range = computeRange();
        if (range == null) {
            return;
        }
        Color muted = palette.color(ColorRole.MUTED);
        Font font = axisFont();
        FontMetrics fm = getFontMetrics(font);
        if (layout.axisRect != null) {
            String[] axisText = {
                    formatAxisValue(range[1]),
                    formatAxisValue(range[0] / 2.0 + range[1] / 2.0),
                    formatAxisValue(range[0])
            };
            int top = layout.plotRect.y + PLOT_VERTICAL_INSET;
            int mid = layout.plotRect.y + layout.plotRect.height / 2;
            int bottom = layout.plotRect.y + layout.plotRect.height - PLOT_VERTICAL_INSET;
            int[] ys = {top, mid, bottom};
            for (int i = 0; i < axisText.length; i++) {
                int textWidth = fm.stringWidth(axisText[i]);
                int x = layout.axisRect.x + layout.axisRect.width - textWidth;
                int baseline = ys[i] - fm.getHeight() / 2 + fm.getAscent();
                drawClipped(g2, axisText[i], font, muted, x, baseline,
                        layout.axisRect.width);
            }
        }
        if (layout.timesRect != null && !labels.isEmpty()) {
            int baseline = layout.timesRect.y + (layout.timesRect.height - fm.getHeight()) / 2
                    + fm.getAscent();
            String first = labels.get(0);
            drawClipped(g2, first, font, muted, layout.timesRect.x, baseline,
                    layout.timesRect.width);
            if (labels.size() > 1) {
                String last = labels.get(labels.size() - 1);
                int width = fm.stringWidth(last);
                int x = layout.timesRect.x + layout.timesRect.width - width;
                drawClipped(g2, last, font, muted, x, baseline, width);
            }
        }
    }

    private void paintPlot(Graphics2D g2, Layout layout, Palette palette) {
        Rectangle plot = layout.plotRect;
        double[] range = computeRange();
        if (plot == null || plot.width <= 0 || plot.height <= 0 || range == null) {
            return;
        }
        Graphics2D pg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(pg);
        pg.clip(plot);

        Color gridColor = AetherColors.withAlpha(palette.color(ColorRole.TEXT), 0.2);
        if (type != Type.SPARKLINE) {
            double top = plot.getY() + PLOT_VERTICAL_INSET;
            double mid = (top + plot.getMaxY() - PLOT_VERTICAL_INSET) / 2.0;
            double bottom = plot.getMaxY() - PLOT_VERTICAL_INSET;
            drawLine(pg, plot.getX(), top, plot.getMaxX(), top, gridColor, 1f, new float[] {3f, 4f});
            drawLine(pg, plot.getX(), mid, plot.getMaxX(), mid, gridColor, 1f, new float[] {3f, 4f});
            drawLine(pg, plot.getX(), bottom, plot.getMaxX(), bottom, gridColor, 1f,
                    new float[] {3f, 4f});
            if (range[0] < 0 && range[1] > 0) {
                double zeroY = yForValue(plot, 0, range);
                drawLine(pg, plot.getX(), zeroY, plot.getMaxX(), zeroY,
                        AetherColors.withAlpha(palette.color(ColorRole.MUTED), 0.5), 1f, null);
            }
        }

        Graphics2D layer = (Graphics2D) pg.create();
        double opacity = REFRESH_MIN_OPACITY
                + (1.0 - REFRESH_MIN_OPACITY) * clamp01(refreshProgress);
        layer.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, (float) opacity));
        paintSeries(layer, plot, range, palette);
        layer.dispose();

        if (selectedIndex >= 0 && selectedIndex < labels.size()) {
            double px = xForIndex(plot, selectedIndex);
            drawLine(pg, px, plot.getY(), px, plot.getMaxY(),
                    AetherColors.withAlpha(palette.color(ColorRole.TEXT), 0.45),
                    1.5f, new float[] {2f, 3f});
            if (type != Type.BAR) {
                for (int s = 0; s < series.size(); s++) {
                    if (hiddenSeries.contains(series.get(s).name)) {
                        continue;
                    }
                    double value = series.get(s).values[selectedIndex];
                    if (Double.isNaN(value)) {
                        continue;
                    }
                    double py = yForValue(plot, value, range);
                    double r = 4.0;
                    pg.setColor(palette.color(SERIES_ROLES[s]));
                    pg.fill(new Ellipse2D.Double(px - r, py - r, r * 2, r * 2));
                }
            }
        }
        pg.dispose();
    }

    private void paintSeries(Graphics2D g2, Rectangle plot, double[] range, Palette palette) {
        int count = labels.size();
        int visibleCount = Math.max(1, visibleSeriesCount());
        int lane = 0;
        double zeroY = yForValue(plot, 0.0, range);
        double unit = plot.getWidth() / 600.0;
        double groupWidth = Math.min(90.0, 440.0 / Math.max(1, count)) * unit;
        double laneWidth = groupWidth / visibleCount;
        for (int s = 0; s < series.size(); s++) {
            DataSeries item = series.get(s);
            if (hiddenSeries.contains(item.name)) {
                continue;
            }
            Color color = palette.color(SERIES_ROLES[s]);
            if (type == Type.BAR) {
                double barWidth = Math.max(1.0, laneWidth * 0.84);
                for (int i = 0; i < count; i++) {
                    double value = item.values[i];
                    if (Double.isNaN(value)) {
                        continue;
                    }
                    double px = xForIndex(plot, i);
                    double py = yForValue(plot, value, range);
                    double left = px - groupWidth / 2.0 + laneWidth * lane + laneWidth * 0.08;
                    double top = Math.min(zeroY, py);
                    double height = Math.abs(py - zeroY);
                    if (height <= 0) {
                        continue;
                    }
                    g2.setColor(color);
                    g2.fill(new Rectangle2D.Double(left, top, barWidth, height));
                }
                lane++;
                continue;
            }
            int start = -1;
            for (int i = 0; i <= count; i++) {
                boolean missing = i == count || Double.isNaN(item.values[i]);
                if (missing) {
                    if (start >= 0) {
                        paintSegment(g2, plot, range, item.values, start, i - 1, s, color, zeroY);
                        start = -1;
                    }
                } else if (start < 0) {
                    start = i;
                }
            }
        }
    }

    private void paintSegment(Graphics2D g2, Rectangle plot, double[] range, double[] values,
                              int start, int end, int seriesIndex, Color color, double zeroY) {
        if (start == end) {
            double px = xForIndex(plot, start);
            double py = yForValue(plot, values[start], range);
            double r = 4.0;
            g2.setColor(color);
            g2.fill(new Ellipse2D.Double(px - r, py - r, r * 2, r * 2));
            return;
        }
        Path2D.Double trace = new Path2D.Double();
        for (int i = start; i <= end; i++) {
            double px = xForIndex(plot, i);
            double py = yForValue(plot, values[i], range);
            if (i == start) {
                trace.moveTo(px, py);
            } else {
                trace.lineTo(px, py);
            }
        }
        if (type == Type.AREA) {
            Path2D.Double area = new Path2D.Double(trace);
            area.lineTo(xForIndex(plot, end), zeroY);
            area.lineTo(xForIndex(plot, start), zeroY);
            area.closePath();
            g2.setColor(AetherColors.withAlpha(color, AREA_FILL_ALPHA));
            g2.fill(area);
        }
        g2.setColor(color);
        float[] dash = SERIES_DASHES[seriesIndex];
        if (dash == null) {
            g2.setStroke(new BasicStroke(TRACE_WIDTH, BasicStroke.CAP_ROUND,
                    BasicStroke.JOIN_ROUND));
        } else {
            g2.setStroke(new BasicStroke(TRACE_WIDTH, BasicStroke.CAP_ROUND,
                    BasicStroke.JOIN_ROUND, 10f, dash, 0f));
        }
        g2.draw(trace);
    }

    private void paintReadout(Graphics2D g2, Layout layout, Palette palette) {
        if (layout.contentWidth <= 0) {
            return;
        }
        FontMetrics fm = getFontMetrics(readoutFont());
        int baseline = layout.readoutY + (layout.readoutHeight - fm.getHeight()) / 2
                + fm.getAscent();
        List<String> parts = readoutValues();
        if (parts.size() == 1) {
            drawClipped(g2, parts.get(0), readoutFont(), palette.color(ColorRole.MUTED),
                    layout.contentX, baseline, layout.contentWidth);
            return;
        }
        Graphics2D clipped = (Graphics2D) g2.create();
        AetherPainter.enableQuality(clipped);
        clipped.clipRect(layout.contentX, layout.readoutY - 2,
                layout.contentWidth, layout.readoutHeight + 4);
        int x = layout.contentX;
        for (int i = 0; i < parts.size(); i++) {
            Font font = i == 0
                    ? new Font(Typography.JAVA_FONT_FAMILY, Font.PLAIN, READOUT_FONT_SIZE)
                    : readoutFont();
            Color color = i == 0 ? palette.color(ColorRole.MUTED) : palette.color(ColorRole.TEXT);
            clipped.setFont(font);
            clipped.setColor(color);
            FontMetrics partFm = clipped.getFontMetrics();
            clipped.drawString(parts.get(i), x, baseline);
            x += partFm.stringWidth(parts.get(i)) + SECTION_GAP;
        }
        clipped.dispose();
    }

    private void paintDataToggle(Graphics2D g2, Layout layout, SurfaceStyle style, Palette palette) {
        Rectangle rect = layout.toggleRect;
        double radius = effectiveRadius(RadiusShape.CONTROL);
        RoundRectangle2D.Double pill = AetherPainter.rounded(
                rect.x, rect.y, rect.width, rect.height, radius);
        boolean active = dataExpanded || toggleHover;
        Color base = active ? palette.color(ColorRole.SURFACE) : palette.color(ColorRole.SOFT);
        double fill = active
                ? style.fillOpacity()
                : (style.translucent() ? style.softOpacity() : 1.0);
        AetherPainter.paintGlassSurface(g2, pill, theme(), style, base,
                palette.color(ColorRole.MIST), palette.color(ColorRole.PEACH), fill, true);
        Color ink = active ? palette.color(ColorRole.TEXT) : palette.color(ColorRole.ACCENT);
        Font font = toggleFont();
        FontMetrics fm = getFontMetrics(font);
        int baseline = rect.y + (rect.height - fm.getHeight()) / 2 + fm.getAscent();
        int textX = rect.x + TOGGLE_PADDING_H;
        int textWidth = fm.stringWidth(DEFAULT_DATA_TOGGLE_LABEL);
        g2.setFont(font);
        g2.setColor(ink);
        g2.drawString(DEFAULT_DATA_TOGGLE_LABEL, textX, baseline);
        double cx = textX + textWidth + SWATCH_GAP + TOGGLE_ARROW_SIZE / 2.0;
        double cy = rect.getCenterY();
        double half = TOGGLE_ARROW_SIZE / 2.0;
        Path2D.Double chevron = new Path2D.Double();
        chevron.moveTo(cx - half, cy - 1.5);
        chevron.lineTo(cx, cy + 2.0);
        chevron.lineTo(cx + half, cy - 1.5);
        AffineTransform transform = AffineTransform.getRotateInstance(
                Math.PI * clamp01(dataToggleProgress), cx, cy);
        Shape arrow = transform.createTransformedShape(chevron);
        g2.setColor(ink);
        g2.setStroke(new BasicStroke(1.5f, BasicStroke.CAP_ROUND, BasicStroke.JOIN_ROUND));
        g2.draw(arrow);
    }

    private void paintDataTable(Graphics2D g2, Layout layout, Palette palette) {
        Rectangle rect = layout.tableRect;
        if (rect == null || rect.width <= 0 || labels.isEmpty()) {
            return;
        }
        int columns = 1 + series.size();
        double colWidth = rect.width / (double) columns;
        int headerY = rect.y + TABLE_PADDING;
        Font headerFont = tableHeaderFont();
        Font cellFont = tableCellFont();
        FontMetrics headerFm = getFontMetrics(headerFont);
        FontMetrics cellFm = getFontMetrics(cellFont);
        Color textColor = palette.color(ColorRole.TEXT);
        Color mutedColor = palette.color(ColorRole.MUTED);
        List<String> header = dataTableHeader();
        for (int c = 0; c < columns; c++) {
            int x = (int) Math.round(rect.x + c * colWidth);
            int width = (int) Math.round(rect.x + (c + 1) * colWidth) - x;
            int baseline = headerY + (TABLE_ROW_HEIGHT - headerFm.getHeight()) / 2
                    + headerFm.getAscent();
            drawClipped(g2, header.get(c), headerFont, mutedColor, x, baseline, width);
        }
        List<String[]> rows = dataTableRows();
        for (int r = 0; r < rows.size(); r++) {
            int rowY = headerY + (r + 1) * TABLE_ROW_HEIGHT;
            String[] row = rows.get(r);
            for (int c = 0; c < columns && c < row.length; c++) {
                int x = (int) Math.round(rect.x + c * colWidth);
                int width = (int) Math.round(rect.x + (c + 1) * colWidth) - x;
                int baseline = rowY + (TABLE_ROW_HEIGHT - cellFm.getHeight()) / 2
                        + cellFm.getAscent();
                boolean missing = c > 0 && MISSING_TEXT.equals(valueTextForCell(c - 1, r));
                drawClipped(g2, row[c], cellFont, missing ? mutedColor : textColor,
                        x, baseline, width);
            }
        }
    }

    private String valueTextForCell(int seriesIndex, int sampleIndex) {
        double value = series.get(seriesIndex).values[sampleIndex];
        return formatCell(value);
    }

    private static void drawLine(Graphics2D g2, double x1, double y1, double x2, double y2,
                                 Color color, float width, float[] dash) {
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        gg.setColor(color);
        if (dash == null) {
            gg.setStroke(new BasicStroke(width, BasicStroke.CAP_ROUND, BasicStroke.JOIN_ROUND));
        } else {
            gg.setStroke(new BasicStroke(width, BasicStroke.CAP_ROUND, BasicStroke.JOIN_ROUND,
                    10f, dash, 0f));
        }
        gg.draw(new java.awt.geom.Line2D.Double(x1, y1, x2, y2));
        gg.dispose();
    }

    private void drawClipped(Graphics2D g2, String text, Font font, Color color,
                             int x, int baseline, int maxWidth) {
        if (text == null || text.isEmpty() || maxWidth <= 0) {
            return;
        }
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        gg.clipRect(x, baseline - font.getSize() - 4, maxWidth, font.getSize() * 2 + 8);
        gg.setFont(font);
        gg.setColor(color);
        FontMetrics fm = gg.getFontMetrics();
        String shown = text;
        if (fm.stringWidth(shown) > maxWidth) {
            String ellipsis = "…";
            int ellipsisWidth = fm.stringWidth(ellipsis);
            if (ellipsisWidth > maxWidth) {
                shown = "";
            } else {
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
                shown = text.substring(0, low) + ellipsis;
            }
        }
        if (!shown.isEmpty()) {
            gg.drawString(shown, x, baseline);
        }
        gg.dispose();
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
        Composite old = g2.getComposite();
        g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, (float) DISABLED_ALPHA));
        g2.drawImage(layer, 0, 0, null);
        g2.setComposite(old);
        g2.dispose();
    }
}
