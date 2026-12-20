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

import javax.swing.Timer;
import java.awt.AlphaComposite;
import java.awt.Color;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.Rectangle;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

/**
 * Management stat card: header with label and semantic trend pill, large value, meta copy
 * and optional footer note. The root surface follows ContainerMode (OFF by default: no
 * container background/blur/shadow while label, trend, value and copy stay rendered) plus
 * local surface/transparency/radius/container overrides with PANEL corners. Trend tone
 * blends over the fast transition using success/warning/danger soft fills. No solid border
 * and no inner shadow.
 */
public class AetherStat extends AetherComponent {
    private static final long serialVersionUID = 1L;

    public enum Tone {
        NEUTRAL,
        SUCCESS,
        WARNING,
        DANGER
    }

    /** Web .ae-stat gap 6px. */
    private static final int FIELD_GAP = 6;
    /** Web .ae-stat-label font-size .8125rem (13px) line-height 1.35. */
    private static final int LABEL_FONT_SIZE = 13;
    private static final int LABEL_LINE_HEIGHT = 18;
    /** Web .ae-stat-header horizontal gap 12px. */
    private static final int HEADER_GAP = Tokens.SPACING[2];
    /** Web .ae-stat-value clamp(1.75rem, 4vw, 2.25rem) → 32px line-height 1.12. */
    private static final int VALUE_FONT_SIZE = 32;
    private static final int VALUE_LINE_HEIGHT = 36;
    /** Web .ae-stat-trend font-size .75rem (12px) line-height 1.4, padding 2px 8px. */
    private static final int TREND_FONT_SIZE = 12;
    private static final int TREND_LINE_HEIGHT = 17;
    private static final int TREND_PADDING_H = Tokens.SPACING[1];
    public static final int TREND_HEIGHT = TREND_LINE_HEIGHT + 4;
    /** Web .ae-stat-meta font-size .75rem (12px) line-height 1.45. */
    private static final int META_FONT_SIZE = 12;
    private static final int META_LINE_HEIGHT = 17;
    /** Web .ae-stat-footer margin-top 2px. */
    private static final int FOOTER_EXTRA_TOP = 2;
    /** tokens.spacing[6] × 5 (240px): preferred minimum content width. */
    public static final int MIN_CONTENT_WIDTH = Tokens.SPACING[6] * 5;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;

    private record ToneColors(Color text, Color base, Color tint, Color pair) {}

    private static final class Geometry {
        int inset;
        int contentX;
        int contentWidth;
        int headerY = -1;
        int headerHeight;
        int trendX = -1;
        int trendWidth;
        int valueY = -1;
        int valueHeight;
        int metaY = -1;
        int metaHeight;
        int footerY = -1;
        int footerHeight;
        int totalHeight;
        final List<String> metaLines = new ArrayList<>();
        final List<String> footerLines = new ArrayList<>();
    }

    private String label = "";
    private String trend = "";
    private Tone trendTone = Tone.NEUTRAL;
    private Tone previousTrendTone = Tone.NEUTRAL;
    private double trendProgress = 1.0;
    private long trendStartNanos;
    private Timer trendTimer;
    private String value = "";
    private String meta = "";
    private String footer = "";

    public AetherStat(AetherTheme theme) {
        super(theme);
        setLayout(null);
        updateAccessible();
    }

    public AetherStat(AetherTheme theme, String label, String value) {
        this(theme);
        setLabel(label);
        setValue(value);
    }

    private void updateAccessible() {
        String name = !label.isEmpty() ? label : "统计";
        getAccessibleContext().setAccessibleName(name);
        getAccessibleContext().setAccessibleDescription(
                value.isEmpty() ? "Aether stat" : "Aether stat " + value);
    }

    // ------------------------------------------------------------------ content API

    public String label() {
        return label;
    }

    public void setLabel(String label) {
        this.label = Objects.requireNonNullElse(label, "");
        updateAccessible();
        revalidate();
        repaint();
    }

    public String trend() {
        return trend;
    }

    public void setTrend(String trend) {
        this.trend = Objects.requireNonNullElse(trend, "");
        revalidate();
        repaint();
    }

    public Tone trendTone() {
        return trendTone;
    }

    /** Changes the trend tone; the pill colours blend over the fast transition. */
    public void setTrendTone(Tone tone) {
        Objects.requireNonNull(tone, "tone");
        if (this.trendTone == tone) {
            return;
        }
        this.previousTrendTone = this.trendTone;
        this.trendTone = tone;
        if (theme().reducedMotion()) {
            cancelTrendTimer();
            trendProgress = 1.0;
            previousTrendTone = tone;
        } else {
            trendProgress = 0.0;
            startTrendTimer();
        }
        repaint();
    }

    /** Sets the trend tone without playing the transition. */
    public void setTrendToneImmediate(Tone tone) {
        this.trendTone = Objects.requireNonNull(tone, "tone");
        this.previousTrendTone = this.trendTone;
        cancelTrendTimer();
        trendProgress = 1.0;
        repaint();
    }

    public double trendProgress() {
        return trendProgress;
    }

    /** Directly sets trend transition progress for deterministic rendering/tests. */
    public void setTrendProgress(double progress) {
        cancelTrendTimer();
        trendProgress = clamp01(progress);
        repaint();
    }

    public boolean isAnimating() {
        return trendTimer != null && trendTimer.isRunning();
    }

    private void startTrendTimer() {
        cancelTrendTimer();
        trendStartNanos = System.nanoTime();
        trendTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - trendStartNanos) / 1_000_000.0;
            double raw = elapsed / Motion.FAST_MS;
            if (raw >= 1.0) {
                trendProgress = 1.0;
                previousTrendTone = trendTone;
                ((Timer) e.getSource()).stop();
                trendTimer = null;
            } else {
                trendProgress = Easing.ease(raw);
            }
            repaint();
        });
        trendTimer.setCoalesce(true);
        trendTimer.start();
    }

    private void cancelTrendTimer() {
        if (trendTimer != null) {
            trendTimer.stop();
            trendTimer = null;
        }
    }

    public String value() {
        return value;
    }

    public void setValue(String value) {
        this.value = Objects.requireNonNullElse(value, "");
        updateAccessible();
        revalidate();
        repaint();
    }

    public String meta() {
        return meta;
    }

    public void setMeta(String meta) {
        this.meta = Objects.requireNonNullElse(meta, "");
        revalidate();
        repaint();
    }

    public String footer() {
        return footer;
    }

    public void setFooter(String footer) {
        this.footer = Objects.requireNonNullElse(footer, "");
        revalidate();
        repaint();
    }

    // ------------------------------------------------------------------ geometry & sizing

    private int padding() {
        return theme().density().cardPadding();
    }

    private Font labelFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, LABEL_FONT_SIZE);
    }

    private Font valueFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, VALUE_FONT_SIZE);
    }

    private Font trendFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, TREND_FONT_SIZE);
    }

    private Font metaFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.PLAIN, META_FONT_SIZE);
    }

    private int trendPillWidth() {
        if (trend.isEmpty()) {
            return 0;
        }
        return getFontMetrics(trendFont()).stringWidth(trend) + TREND_PADDING_H * 2;
    }

    private Geometry geometry(int width) {
        Geometry geo = new Geometry();
        geo.inset = AetherPainter.CARD_CHROME + padding();
        geo.contentX = geo.inset;
        geo.contentWidth = Math.max(0, width - geo.inset * 2);
        int y = geo.inset;
        boolean hasLabel = !label.isEmpty();
        boolean hasTrend = !trend.isEmpty();
        if (hasLabel || hasTrend) {
            geo.headerY = y;
            geo.headerHeight = Math.max(hasLabel ? LABEL_LINE_HEIGHT : 0,
                    hasTrend ? TREND_HEIGHT : 0);
            if (hasTrend) {
                geo.trendWidth = Math.min(geo.contentWidth, trendPillWidth());
                geo.trendX = geo.contentX + Math.max(0, geo.contentWidth - geo.trendWidth);
            }
            y += geo.headerHeight;
        }
        if (!value.isEmpty()) {
            if (y > geo.inset) {
                y += FIELD_GAP;
            }
            geo.valueY = y;
            geo.valueHeight = VALUE_LINE_HEIGHT;
            y += VALUE_LINE_HEIGHT;
        }
        if (!meta.isEmpty() && geo.contentWidth > 0) {
            geo.metaLines.addAll(AetherContentSupport.wrapText(meta, getFontMetrics(metaFont()),
                    geo.contentWidth));
            if (!geo.metaLines.isEmpty()) {
                if (y > geo.inset) {
                    y += FIELD_GAP;
                }
                geo.metaY = y;
                geo.metaHeight = geo.metaLines.size() * META_LINE_HEIGHT;
                y += geo.metaHeight;
            }
        }
        if (!footer.isEmpty() && geo.contentWidth > 0) {
            geo.footerLines.addAll(AetherContentSupport.wrapText(footer,
                    getFontMetrics(metaFont()), geo.contentWidth));
            if (!geo.footerLines.isEmpty()) {
                if (y > geo.inset) {
                    y += FIELD_GAP + FOOTER_EXTRA_TOP;
                }
                geo.footerY = y;
                geo.footerHeight = geo.footerLines.size() * META_LINE_HEIGHT;
                y += geo.footerHeight;
            }
        }
        geo.totalHeight = y + geo.inset;
        return geo;
    }

    @Override
    public Dimension getPreferredSize() {
        int inset = AetherPainter.CARD_CHROME + padding();
        int headerNeeded = 0;
        if (!label.isEmpty()) {
            headerNeeded += getFontMetrics(labelFont()).stringWidth(label);
        }
        if (!trend.isEmpty()) {
            if (!label.isEmpty()) {
                headerNeeded += HEADER_GAP;
            }
            headerNeeded += trendPillWidth();
        }
        int valueNeeded = value.isEmpty() ? 0
                : getFontMetrics(valueFont()).stringWidth(value);
        int contentWidth = Math.max(MIN_CONTENT_WIDTH, Math.max(headerNeeded, valueNeeded));
        int width = contentWidth + inset * 2;
        Geometry geo = geometry(width);
        return new Dimension(width, geo.totalHeight);
    }

    @Override
    public void doLayout() {
        // Stat is fully painted; no child components.
    }

    /** Trend pill bounds at the current width (or preferred width before layout), or null. */
    public Rectangle trendBounds() {
        if (trend.isEmpty()) {
            return null;
        }
        int width = getWidth() > 0 ? getWidth() : getPreferredSize().width;
        Geometry geo = geometry(width);
        if (geo.headerY < 0) {
            return null;
        }
        int y = geo.headerY + Math.max(0, (geo.headerHeight - TREND_HEIGHT) / 2);
        return new Rectangle(geo.trendX, y, geo.trendWidth, TREND_HEIGHT);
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

    // ------------------------------------------------------------------ painting

    private ToneColors toneColors(Tone target, Palette palette) {
        return switch (target) {
            case SUCCESS -> new ToneColors(palette.color(ColorRole.SUCCESS),
                    palette.color(ColorRole.SUCCESS_SOFT), palette.color(ColorRole.MINT),
                    palette.color(ColorRole.MINT));
            case WARNING -> new ToneColors(palette.color(ColorRole.WARNING),
                    palette.color(ColorRole.WARNING_SOFT), palette.color(ColorRole.PEACH),
                    palette.color(ColorRole.PEACH));
            case DANGER -> new ToneColors(palette.color(ColorRole.DANGER),
                    palette.color(ColorRole.DANGER_SOFT), palette.color(ColorRole.DANGER_SOFT),
                    palette.color(ColorRole.DANGER_SOFT));
            default -> new ToneColors(palette.color(ColorRole.TEXT),
                    palette.color(ColorRole.SOFT), palette.color(ColorRole.MIST),
                    palette.color(ColorRole.PEACH));
        };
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
                    Tokens.shadows(theme().themeMode()), theme());
            AetherPainter.paintGlassSurface(g2, shape, theme(), style,
                    palette.color(ColorRole.SURFACE), palette.color(ColorRole.MIST),
                    palette.color(ColorRole.PEACH), style.fillOpacity(), true);
        }
        Geometry geo = geometry(width);
        if (geo.contentWidth > 0) {
            paintHeader(g2, geo, style, palette);
            paintValueAndCopy(g2, geo, palette);
        }
        g2.dispose();
    }

    private void paintHeader(Graphics2D g2, Geometry geo, SurfaceStyle style, Palette palette) {
        if (geo.headerY < 0) {
            return;
        }
        if (!label.isEmpty()) {
            Font labelFont = labelFont();
            FontMetrics fm = getFontMetrics(labelFont);
            int baseline = geo.headerY + (geo.headerHeight - fm.getHeight()) / 2 + fm.getAscent();
            int available = geo.contentWidth
                    - (geo.trendWidth > 0 ? geo.trendWidth + HEADER_GAP : 0);
            AetherContentSupport.drawLeftClipped(g2, label, labelFont,
                    palette.color(ColorRole.MUTED), geo.contentX, baseline,
                    Math.max(0, available), geo.headerY, geo.headerHeight);
        }
        if (!trend.isEmpty() && geo.trendWidth > 0) {
            double progress = clamp01(trendProgress);
            ToneColors from = toneColors(previousTrendTone, palette);
            ToneColors to = toneColors(trendTone, palette);
            Color textColor = AetherColors.mix(from.text, to.text, progress);
            Color base = AetherColors.mix(from.base, to.base, progress);
            Color tint = AetherColors.mix(from.tint, to.tint, progress);
            Color pair = AetherColors.mix(from.pair, to.pair, progress);
            int pillY = geo.headerY + Math.max(0, (geo.headerHeight - TREND_HEIGHT) / 2);
            double pillRadius = effectiveRadius(RadiusShape.MICRO);
            RoundRectangle2D.Double pill = AetherPainter.rounded(geo.trendX, pillY,
                    geo.trendWidth, TREND_HEIGHT, pillRadius);
            double softFill = style.translucent() ? style.softOpacity() : 1.0;
            AetherPainter.paintGlassSurface(g2, pill, theme(), style, base, tint, pair,
                    softFill, true);
            AetherPainter.drawCenteredText(g2, trend, trendFont(), textColor, pill);
        }
    }

    private void paintValueAndCopy(Graphics2D g2, Geometry geo, Palette palette) {
        if (!value.isEmpty() && geo.valueY >= 0) {
            Font valueFont = valueFont();
            FontMetrics fm = getFontMetrics(valueFont);
            int baseline = geo.valueY + (VALUE_LINE_HEIGHT - fm.getHeight()) / 2 + fm.getAscent();
            AetherContentSupport.drawLeftClipped(g2, value, valueFont,
                    palette.color(ColorRole.TEXT), geo.contentX, baseline, geo.contentWidth,
                    geo.valueY, VALUE_LINE_HEIGHT);
        }
        Font metaFont = metaFont();
        FontMetrics fm = getFontMetrics(metaFont);
        Color muted = palette.color(ColorRole.MUTED);
        if (!geo.metaLines.isEmpty() && geo.metaY >= 0) {
            for (int i = 0; i < geo.metaLines.size(); i++) {
                int lineTop = geo.metaY + i * META_LINE_HEIGHT;
                int baseline = lineTop + (META_LINE_HEIGHT - fm.getHeight()) / 2 + fm.getAscent();
                AetherContentSupport.drawLeftClipped(g2, geo.metaLines.get(i), metaFont, muted,
                        geo.contentX, baseline, geo.contentWidth, lineTop, META_LINE_HEIGHT);
            }
        }
        if (!geo.footerLines.isEmpty() && geo.footerY >= 0) {
            for (int i = 0; i < geo.footerLines.size(); i++) {
                int lineTop = geo.footerY + i * META_LINE_HEIGHT;
                int baseline = lineTop + (META_LINE_HEIGHT - fm.getHeight()) / 2 + fm.getAscent();
                AetherContentSupport.drawLeftClipped(g2, geo.footerLines.get(i), metaFont, muted,
                        geo.contentX, baseline, geo.contentWidth, lineTop, META_LINE_HEIGHT);
            }
        }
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
}
