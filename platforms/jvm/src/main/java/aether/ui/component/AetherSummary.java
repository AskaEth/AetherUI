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
import java.util.Collections;
import java.util.List;
import java.util.Objects;

/**
 * Key/value summary panel with title, note, optional status pill, grid or row items and
 * per-item meta/semantic tone. The root surface follows ContainerMode (OFF by default: no
 * container background/blur/shadow while header and items stay rendered) plus local
 * surface/transparency/radius/container overrides with PANEL corners; item cards use flat
 * soft fills and the control radius. No solid border and no inner shadow.
 */
public class AetherSummary extends AetherComponent {
    private static final long serialVersionUID = 1L;

    public enum Tone {
        NEUTRAL,
        SUCCESS,
        WARNING,
        DANGER
    }

    public enum Mode {
        GRID,
        ROWS
    }

    /** Immutable summary entry: key, value, optional meta copy and semantic tone. */
    public static final class Item {
        private final String key;
        private final String value;
        private final String meta;
        private final Tone tone;

        public Item(String key, String value) {
            this(key, value, "", Tone.NEUTRAL);
        }

        public Item(String key, String value, Tone tone) {
            this(key, value, "", tone);
        }

        public Item(String key, String value, String meta, Tone tone) {
            this.key = Objects.requireNonNullElse(key, "");
            this.value = Objects.requireNonNullElse(value, "");
            this.meta = Objects.requireNonNullElse(meta, "");
            this.tone = Objects.requireNonNull(tone, "tone");
        }

        public String key() {
            return key;
        }

        public String value() {
            return value;
        }

        public String meta() {
            return meta;
        }

        public Tone tone() {
            return tone;
        }
    }

    private record ToneColors(Color text, Color base, Color tint, Color pair) {}

    private static final class Geometry {
        int inset;
        int contentX;
        int contentWidth;
        int headerY = -1;
        int headerHeight;
        int statusX = -1;
        int statusWidth;
        int noteY = -1;
        int noteHeight;
        int itemsY = -1;
        int itemsHeight;
        int totalHeight;
        final List<String> noteLines = new ArrayList<>();
        final List<Rectangle> itemRects = new ArrayList<>();
    }

    /** Web .ae-summary gap 12px. */
    private static final int SECTION_GAP = Tokens.SPACING[2];
    /** Web .ae-summary-title font-size 1rem (16px) line-height 1.35. */
    private static final int TITLE_FONT_SIZE = 16;
    private static final int TITLE_LINE_HEIGHT = 22;
    /** Web .ae-summary-note font-size .75rem (12px) line-height 1.45. */
    private static final int NOTE_FONT_SIZE = 12;
    private static final int NOTE_LINE_HEIGHT = 17;
    /** Web note sits under the header row with a 4px gap. */
    private static final int NOTE_TOP_GAP = Tokens.SPACING[0];
    /** Web .ae-summary-header gap 8px 12px. */
    private static final int HEADER_GAP = Tokens.SPACING[2];
    /** Status pill styling mirrors the stat trend pill (12px bold, 2px 8px padding). */
    private static final int STATUS_FONT_SIZE = 12;
    private static final int STATUS_LINE_HEIGHT = 17;
    private static final int STATUS_PADDING_H = Tokens.SPACING[1];
    public static final int STATUS_HEIGHT = STATUS_LINE_HEIGHT + 4;
    /** Web .ae-summary-list / grid gap 10px. */
    private static final int ITEM_GAP = 10;
    /** Web .ae-summary-grid minmax min(100%, 8.5rem) = 136px. */
    private static final int GRID_MIN_ITEM_WIDTH = 136;
    /** Web .ae-summary-item padding 10px 12px, gap 4px. */
    private static final int ITEM_PADDING_V = 10;
    private static final int ITEM_PADDING_H = Tokens.SPACING[2];
    private static final int ITEM_INNER_GAP = Tokens.SPACING[0];
    /** Web .ae-summary-key / meta font-size .75rem (12px) line-height 1.4. */
    private static final int KEY_FONT_SIZE = 12;
    private static final int KEY_LINE_HEIGHT = 17;
    private static final int ITEM_META_LINE_HEIGHT = 17;
    /** Web .ae-summary-value font-size 1.0625rem (17px) line-height 1.3. */
    private static final int VALUE_FONT_SIZE = 17;
    private static final int VALUE_LINE_HEIGHT = 22;
    /** Web .ae-summary-rows gap 2px; row padding 8px 12px; inline gap 12px. */
    private static final int ROW_GAP = 2;
    private static final int ROW_PADDING_V = Tokens.SPACING[1];
    private static final int ROW_PADDING_H = Tokens.SPACING[2];
    private static final int ROW_INLINE_GAP = Tokens.SPACING[2];
    /** tokens.spacing[6] × 10 (480px): preferred content width. */
    public static final int MIN_CONTENT_WIDTH = Tokens.SPACING[6] * 10;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;

    private String title = "";
    private String note = "";
    private String status = "";
    private Tone statusTone = Tone.NEUTRAL;
    private Tone previousStatusTone = Tone.NEUTRAL;
    private boolean statusFromEmpty;
    private double statusProgress = 1.0;
    private long statusStartNanos;
    private Timer statusTimer;
    private Mode mode = Mode.GRID;
    private final List<Item> items = new ArrayList<>();

    public AetherSummary(AetherTheme theme) {
        super(theme);
        setLayout(null);
        updateAccessible();
    }

    public AetherSummary(AetherTheme theme, String title, String note) {
        this(theme);
        setTitle(title);
        setNote(note);
    }

    private void updateAccessible() {
        String name = !title.isEmpty() ? title : "摘要";
        getAccessibleContext().setAccessibleName(name);
        getAccessibleContext().setAccessibleDescription(status.isEmpty()
                ? "Aether summary" : "Aether summary · " + status);
    }

    // ------------------------------------------------------------------ content API

    public String title() {
        return title;
    }

    public void setTitle(String title) {
        this.title = Objects.requireNonNullElse(title, "");
        updateAccessible();
        revalidate();
        repaint();
    }

    public String note() {
        return note;
    }

    public void setNote(String note) {
        this.note = Objects.requireNonNullElse(note, "");
        revalidate();
        repaint();
    }

    public String status() {
        return status;
    }

    public Tone statusTone() {
        return statusTone;
    }

    /** Updates the status text keeping the current tone; tone/appearance blends over fast. */
    public void setStatus(String status) {
        setStatus(status, statusTone);
    }

    /** Updates the status pill; appearance and tone blends over the fast transition. */
    public void setStatus(String status, Tone tone) {
        Objects.requireNonNull(tone, "tone");
        String next = Objects.requireNonNullElse(status, "");
        if (this.status.equals(next) && this.statusTone == tone) {
            return;
        }
        boolean wasEmpty = this.status.isEmpty();
        Tone fromTone = wasEmpty ? tone : this.statusTone;
        this.status = next;
        this.previousStatusTone = fromTone;
        this.statusFromEmpty = wasEmpty && !next.isEmpty();
        this.statusTone = tone;
        updateAccessible();
        if (next.isEmpty()) {
            cancelStatusTimer();
            statusProgress = 1.0;
            previousStatusTone = tone;
            statusFromEmpty = false;
        } else if (theme().reducedMotion()) {
            cancelStatusTimer();
            statusProgress = 1.0;
            previousStatusTone = tone;
            statusFromEmpty = false;
        } else {
            statusProgress = 0.0;
            startStatusTimer();
        }
        revalidate();
        repaint();
    }

    public void setStatusTone(Tone tone) {
        setStatus(status, tone);
    }

    /** Sets the status text and tone without playing the transition. */
    public void setStatusImmediate(String status, Tone tone) {
        this.status = Objects.requireNonNullElse(status, "");
        this.statusTone = Objects.requireNonNull(tone, "tone");
        this.previousStatusTone = this.statusTone;
        this.statusFromEmpty = false;
        cancelStatusTimer();
        statusProgress = 1.0;
        updateAccessible();
        revalidate();
        repaint();
    }

    public double statusProgress() {
        return statusProgress;
    }

    /** Directly sets status transition progress for deterministic rendering/tests. */
    public void setStatusProgress(double progress) {
        cancelStatusTimer();
        statusProgress = clamp01(progress);
        repaint();
    }

    public boolean isAnimating() {
        return statusTimer != null && statusTimer.isRunning();
    }

    private void startStatusTimer() {
        cancelStatusTimer();
        statusStartNanos = System.nanoTime();
        statusTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - statusStartNanos) / 1_000_000.0;
            double raw = elapsed / Motion.FAST_MS;
            if (raw >= 1.0) {
                statusProgress = 1.0;
                previousStatusTone = statusTone;
                statusFromEmpty = false;
                ((Timer) e.getSource()).stop();
                statusTimer = null;
            } else {
                statusProgress = Easing.ease(raw);
            }
            revalidate();
            repaint();
        });
        statusTimer.setCoalesce(true);
        statusTimer.start();
    }

    private void cancelStatusTimer() {
        if (statusTimer != null) {
            statusTimer.stop();
            statusTimer = null;
        }
    }

    public Mode mode() {
        return mode;
    }

    public void setMode(Mode mode) {
        this.mode = Objects.requireNonNull(mode, "mode");
        revalidate();
        repaint();
    }

    public int addItem(String key, String value) {
        return addItem(key, value, "", Tone.NEUTRAL);
    }

    public int addItem(String key, String value, Tone tone) {
        return addItem(key, value, "", tone);
    }

    public int addItem(String key, String value, String meta, Tone tone) {
        return addItem(new Item(key, value, meta, tone));
    }

    public int addItem(Item item) {
        Objects.requireNonNull(item, "item");
        items.add(item);
        updateAccessible();
        revalidate();
        repaint();
        return items.size() - 1;
    }

    public void clearItems() {
        items.clear();
        updateAccessible();
        revalidate();
        repaint();
    }

    public int itemCount() {
        return items.size();
    }

    public Item item(int index) {
        return items.get(index);
    }

    public List<Item> items() {
        return Collections.unmodifiableList(new ArrayList<>(items));
    }

    // ------------------------------------------------------------------ geometry & sizing

    private int padding() {
        return theme().density().cardPadding();
    }

    private Font titleFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, TITLE_FONT_SIZE);
    }

    private Font noteFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.PLAIN, NOTE_FONT_SIZE);
    }

    private Font statusFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, STATUS_FONT_SIZE);
    }

    private Font keyFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, KEY_FONT_SIZE);
    }

    private Font valueFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, VALUE_FONT_SIZE);
    }

    private Font metaFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.PLAIN, KEY_FONT_SIZE);
    }

    private int statusPillWidth() {
        if (status.isEmpty()) {
            return 0;
        }
        return getFontMetrics(statusFont()).stringWidth(status) + STATUS_PADDING_H * 2;
    }

    private int gridItemHeight(Item item) {
        int height = ITEM_PADDING_V * 2 + KEY_LINE_HEIGHT + ITEM_INNER_GAP + VALUE_LINE_HEIGHT;
        if (!item.meta().isEmpty()) {
            height += ITEM_INNER_GAP + ITEM_META_LINE_HEIGHT;
        }
        return height;
    }

    private int rowItemHeight(Item item) {
        int leftHeight = KEY_LINE_HEIGHT;
        if (!item.meta().isEmpty()) {
            leftHeight += ITEM_INNER_GAP + ITEM_META_LINE_HEIGHT;
        }
        return ROW_PADDING_V * 2 + Math.max(VALUE_LINE_HEIGHT, leftHeight);
    }

    private Geometry geometry(int width) {
        Geometry geo = new Geometry();
        geo.inset = AetherPainter.CARD_CHROME + padding();
        geo.contentX = geo.inset;
        geo.contentWidth = Math.max(0, width - geo.inset * 2);
        int y = geo.inset;
        boolean hasTitle = !title.isEmpty();
        boolean hasStatus = !status.isEmpty();
        if (hasTitle || hasStatus) {
            geo.headerY = y;
            geo.headerHeight = Math.max(hasTitle ? TITLE_LINE_HEIGHT : 0,
                    hasStatus ? STATUS_HEIGHT : 0);
            if (hasStatus) {
                geo.statusWidth = Math.min(geo.contentWidth, statusPillWidth());
                geo.statusX = geo.contentX + Math.max(0, geo.contentWidth - geo.statusWidth);
            }
            y += geo.headerHeight;
        }
        if (!note.isEmpty() && geo.contentWidth > 0) {
            geo.noteLines.addAll(AetherContentSupport.wrapText(note, getFontMetrics(noteFont()),
                    geo.contentWidth));
            if (!geo.noteLines.isEmpty()) {
                if (y > geo.inset) {
                    y += NOTE_TOP_GAP;
                }
                geo.noteY = y;
                geo.noteHeight = geo.noteLines.size() * NOTE_LINE_HEIGHT;
                y += geo.noteHeight;
            }
        }
        if (!items.isEmpty() && geo.contentWidth > 0) {
            if (y > geo.inset) {
                y += SECTION_GAP;
            }
            geo.itemsY = y;
            int startY = y;
            if (mode == Mode.GRID) {
                int columns = Math.max(1, (geo.contentWidth + ITEM_GAP)
                        / (GRID_MIN_ITEM_WIDTH + ITEM_GAP));
                int itemWidth = Math.max(1,
                        (geo.contentWidth - ITEM_GAP * (columns - 1)) / columns);
                int index = 0;
                while (index < items.size()) {
                    int rowCount = Math.min(columns, items.size() - index);
                    int rowHeight = 0;
                    for (int c = 0; c < rowCount; c++) {
                        rowHeight = Math.max(rowHeight, gridItemHeight(items.get(index + c)));
                    }
                    for (int c = 0; c < rowCount; c++) {
                        int x = geo.contentX + c * (itemWidth + ITEM_GAP);
                        geo.itemRects.add(new Rectangle(x, y, itemWidth, rowHeight));
                    }
                    y += rowHeight;
                    index += rowCount;
                    if (index < items.size()) {
                        y += ITEM_GAP;
                    }
                }
            } else {
                for (int i = 0; i < items.size(); i++) {
                    int rowHeight = rowItemHeight(items.get(i));
                    geo.itemRects.add(new Rectangle(geo.contentX, y, geo.contentWidth, rowHeight));
                    y += rowHeight;
                    if (i < items.size() - 1) {
                        y += ROW_GAP;
                    }
                }
            }
            geo.itemsHeight = y - startY;
        }
        geo.totalHeight = y + geo.inset;
        return geo;
    }

    @Override
    public Dimension getPreferredSize() {
        int inset = AetherPainter.CARD_CHROME + padding();
        int width = MIN_CONTENT_WIDTH + inset * 2;
        Geometry geo = geometry(width);
        return new Dimension(width, geo.totalHeight);
    }

    @Override
    public void doLayout() {
        // Summary is fully painted; no child components.
    }

    /** Bounds of the item at {@code index}, or null when out of range. */
    public Rectangle itemBounds(int index) {
        if (index < 0 || index >= items.size()) {
            return null;
        }
        int width = getWidth() > 0 ? getWidth() : getPreferredSize().width;
        Geometry geo = geometry(width);
        return index < geo.itemRects.size() ? new Rectangle(geo.itemRects.get(index)) : null;
    }

    /** Status pill bounds at the current width (or preferred width before layout), or null. */
    public Rectangle statusBounds() {
        if (status.isEmpty()) {
            return null;
        }
        int width = getWidth() > 0 ? getWidth() : getPreferredSize().width;
        Geometry geo = geometry(width);
        if (geo.headerY < 0) {
            return null;
        }
        int y = geo.headerY + Math.max(0, (geo.headerHeight - STATUS_HEIGHT) / 2);
        return new Rectangle(geo.statusX, y, geo.statusWidth, STATUS_HEIGHT);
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

    private Color itemToneColor(Tone target, Palette palette) {
        return switch (target) {
            case SUCCESS -> palette.color(ColorRole.SUCCESS);
            case WARNING -> palette.color(ColorRole.WARNING);
            case DANGER -> palette.color(ColorRole.DANGER);
            default -> palette.color(ColorRole.TEXT);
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
            paintItems(g2, geo, style, palette);
        }
        g2.dispose();
    }

    private void paintHeader(Graphics2D g2, Geometry geo, SurfaceStyle style, Palette palette) {
        if (geo.headerY >= 0) {
            if (!title.isEmpty()) {
                Font titleFont = titleFont();
                FontMetrics fm = getFontMetrics(titleFont);
                int baseline = geo.headerY + (geo.headerHeight - fm.getHeight()) / 2
                        + fm.getAscent();
                int available = geo.contentWidth
                        - (geo.statusWidth > 0 ? geo.statusWidth + HEADER_GAP : 0);
                AetherContentSupport.drawLeftClipped(g2, title, titleFont,
                        palette.color(ColorRole.TEXT), geo.contentX, baseline,
                        Math.max(0, available), geo.headerY, geo.headerHeight);
            }
            if (!status.isEmpty() && geo.statusWidth > 0) {
                paintStatus(g2, geo, style, palette);
            }
        }
        if (!geo.noteLines.isEmpty() && geo.noteY >= 0) {
            Font noteFont = noteFont();
            FontMetrics fm = getFontMetrics(noteFont);
            Color muted = palette.color(ColorRole.MUTED);
            for (int i = 0; i < geo.noteLines.size(); i++) {
                int lineTop = geo.noteY + i * NOTE_LINE_HEIGHT;
                int baseline = lineTop + (NOTE_LINE_HEIGHT - fm.getHeight()) / 2
                        + fm.getAscent();
                AetherContentSupport.drawLeftClipped(g2, geo.noteLines.get(i), noteFont, muted,
                        geo.contentX, baseline, geo.contentWidth, lineTop, NOTE_LINE_HEIGHT);
            }
        }
    }

    private void paintStatus(Graphics2D g2, Geometry geo, SurfaceStyle style, Palette palette) {
        double progress = clamp01(statusProgress);
        double appearance = statusFromEmpty ? progress : 1.0;
        if (appearance <= 0.0) {
            return;
        }
        ToneColors from = toneColors(previousStatusTone, palette);
        ToneColors to = toneColors(statusTone, palette);
        Color textColor = AetherColors.mix(from.text, to.text, progress);
        Color base = AetherColors.mix(from.base, to.base, progress);
        Color tint = AetherColors.mix(from.tint, to.tint, progress);
        Color pair = AetherColors.mix(from.pair, to.pair, progress);
        int pillY = geo.headerY + Math.max(0, (geo.headerHeight - STATUS_HEIGHT) / 2);
        double pillRadius = effectiveRadius(RadiusShape.MICRO);
        RoundRectangle2D.Double pill = AetherPainter.rounded(geo.statusX, pillY,
                geo.statusWidth, STATUS_HEIGHT, pillRadius);
        double softFill = style.translucent() ? style.softOpacity() : 1.0;
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        if (appearance < 1.0) {
            gg.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER,
                    (float) appearance));
        }
        AetherPainter.paintGlassSurface(gg, pill, theme(), style, base, tint, pair,
                softFill, true);
        AetherPainter.drawCenteredText(gg, status, statusFont(), textColor, pill);
        gg.dispose();
    }

    private void paintItems(Graphics2D g2, Geometry geo, SurfaceStyle style, Palette palette) {
        if (geo.itemRects.isEmpty()) {
            return;
        }
        double radius = effectiveRadius(RadiusShape.CONTROL);
        Color softFill = AetherColors.withAlpha(palette.color(ColorRole.SOFT),
                style.translucent() ? style.softOpacity() : 1.0);
        for (int i = 0; i < geo.itemRects.size() && i < items.size(); i++) {
            Rectangle rect = geo.itemRects.get(i);
            boolean fillBackground = mode == Mode.GRID || i % 2 == 0;
            if (fillBackground) {
                RoundRectangle2D.Double box = AetherPainter.rounded(rect.x, rect.y,
                        rect.width, rect.height, radius);
                g2.setColor(softFill);
                g2.fill(box);
            }
            if (mode == Mode.GRID) {
                paintGridItem(g2, rect, items.get(i), palette);
            } else {
                paintRowItem(g2, rect, items.get(i), palette);
            }
        }
    }

    private void paintGridItem(Graphics2D g2, Rectangle rect, Item item, Palette palette) {
        int textX = rect.x + ITEM_PADDING_H;
        int maxWidth = Math.max(0, rect.width - ITEM_PADDING_H * 2);
        int top = rect.y + ITEM_PADDING_V;
        Font keyFont = keyFont();
        FontMetrics keyFm = getFontMetrics(keyFont);
        int keyBaseline = top + (KEY_LINE_HEIGHT - keyFm.getHeight()) / 2 + keyFm.getAscent();
        AetherContentSupport.drawLeftClipped(g2, item.key(), keyFont,
                palette.color(ColorRole.MUTED), textX, keyBaseline, maxWidth, rect.y, rect.height);
        Font valueFont = valueFont();
        FontMetrics valueFm = getFontMetrics(valueFont);
        int valueTop = top + KEY_LINE_HEIGHT + ITEM_INNER_GAP;
        int valueBaseline = valueTop + (VALUE_LINE_HEIGHT - valueFm.getHeight()) / 2
                + valueFm.getAscent();
        AetherContentSupport.drawLeftClipped(g2, item.value(), valueFont,
                itemToneColor(item.tone(), palette), textX, valueBaseline, maxWidth,
                Math.max(rect.y, valueTop), VALUE_LINE_HEIGHT + 4);
        if (!item.meta().isEmpty()) {
            Font metaFont = metaFont();
            FontMetrics metaFm = getFontMetrics(metaFont);
            int metaTop = valueTop + VALUE_LINE_HEIGHT + ITEM_INNER_GAP;
            int metaBaseline = metaTop + (ITEM_META_LINE_HEIGHT - metaFm.getHeight()) / 2
                    + metaFm.getAscent();
            AetherContentSupport.drawLeftClipped(g2, item.meta(), metaFont,
                    palette.color(ColorRole.MUTED), textX, metaBaseline, maxWidth,
                    Math.max(rect.y, metaTop), ITEM_META_LINE_HEIGHT + 4);
        }
    }

    private void paintRowItem(Graphics2D g2, Rectangle rect, Item item, Palette palette) {
        int innerWidth = Math.max(0, rect.width - ROW_PADDING_H * 2);
        int textX = rect.x + ROW_PADDING_H;
        int rightX = rect.x + rect.width - ROW_PADDING_H;
        Font valueFont = valueFont();
        FontMetrics valueFm = getFontMetrics(valueFont);
        int valueNatural = valueFm.stringWidth(item.value());
        int valueMax = Math.max(0, Math.min(innerWidth,
                Math.max(innerWidth / 2, valueNatural)));
        int keyMax = Math.max(0, innerWidth - valueMax - ROW_INLINE_GAP);
        int valueBaseline = rect.y + ROW_PADDING_V + (VALUE_LINE_HEIGHT - valueFm.getHeight()) / 2
                + valueFm.getAscent();
        AetherContentSupport.drawRightClipped(g2, item.value(), valueFont,
                itemToneColor(item.tone(), palette), rightX, valueBaseline, valueMax,
                rect.y, rect.height);
        Font keyFont = keyFont();
        FontMetrics keyFm = getFontMetrics(keyFont);
        AetherContentSupport.drawLeftClipped(g2, item.key(), keyFont,
                palette.color(ColorRole.MUTED), textX, valueBaseline, keyMax,
                rect.y, VALUE_LINE_HEIGHT + 6);
        if (!item.meta().isEmpty()) {
            Font metaFont = metaFont();
            FontMetrics metaFm = getFontMetrics(metaFont);
            int metaTop = rect.y + ROW_PADDING_V + KEY_LINE_HEIGHT + ITEM_INNER_GAP;
            int metaBaseline = metaTop + (ITEM_META_LINE_HEIGHT - metaFm.getHeight()) / 2
                    + metaFm.getAscent();
            AetherContentSupport.drawLeftClipped(g2, item.meta(), metaFont,
                    palette.color(ColorRole.MUTED), textX, metaBaseline, innerWidth,
                    Math.max(rect.y, metaTop), ITEM_META_LINE_HEIGHT + 2);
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
