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
import java.awt.geom.Path2D;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Locale;
import java.util.Objects;

/**
 * Detail page header combining a square cover (optional image with fade-in transition and
 * an original folded-prism placeholder), eyebrow, title, wrapped description, meta row and
 * action buttons. The root surface follows ContainerMode (OFF by default: no container
 * background/blur/shadow while cover, text and actions stay rendered) plus local
 * surface/transparency/radius/container overrides with PANEL corners. The cover keeps its
 * own soft fill and shadow and follows the PANEL radius bucket. No solid border and no inner
 * shadow.
 */
public class AetherDetailHeader extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** Web --ae-detail-cover-size 160px. */
    public static final int COVER_SIZE = 160;
    /** Web narrow-screen --ae-detail-cover-size-sm 112px. */
    public static final int COVER_SIZE_SMALL = 112;
    /** Web --ae-detail-gap 20px. */
    private static final int CONTENT_GAP = 20;
    /** Web .ae-detail-content flex-basis 16rem = 256px (5×48 + 16). */
    private static final int MIN_CONTENT_WIDTH = Tokens.SPACING[6] * 5 + Tokens.SPACING[3];
    /** Web .ae-detail-eyebrow font-size .75rem (12px) line-height 1.4. */
    private static final int EYEBROW_FONT_SIZE = 12;
    private static final int EYEBROW_LINE_HEIGHT = 17;
    /** Web .ae-detail-title clamp(1.5rem, 3.6vw, 2.125rem) → 28px line-height 1.18. */
    private static final int TITLE_FONT_SIZE = 28;
    private static final int TITLE_LINE_HEIGHT = 34;
    /** Web .ae-detail-description font-size .9375rem (15px) line-height 1.55. */
    private static final int DESC_FONT_SIZE = 15;
    private static final int DESC_LINE_HEIGHT = 23;
    /** Web .ae-detail-description max-width 48rem = 768px. */
    private static final int DESC_MAX_WIDTH = Tokens.SPACING[6] * 16;
    /** Web .ae-detail-meta font-size .875rem (14px) line-height 1.45, gap 6px 12px. */
    private static final int META_FONT_SIZE = 14;
    private static final int META_LINE_HEIGHT = 20;
    private static final int META_COLUMN_GAP = Tokens.SPACING[2];
    private static final int META_ROW_GAP = 6;
    /** Web .ae-detail-content gap 8px. */
    private static final int CONTENT_BLOCK_GAP = Tokens.SPACING[1];
    /** Web .ae-detail-actions gap 8px, margin-top 4px. */
    private static final int ACTIONS_GAP = Tokens.SPACING[1];
    private static final int ACTIONS_EXTRA_TOP = Tokens.SPACING[0];
    /** tokens.spacing[6] × 10 (480px): preferred inner width (cover + gap + content). */
    public static final int PREFERRED_INNER_WIDTH = Tokens.SPACING[6] * 10;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;

    private static final class MetaSlot {
        final String text;
        final int width;
        final int offsetX;

        MetaSlot(String text, int width, int offsetX) {
            this.text = text;
            this.width = width;
            this.offsetX = offsetX;
        }
    }

    private static final class MetaRow {
        final List<MetaSlot> slots = new ArrayList<>();
        int width;
        int height;
    }

    private static final class ActionSlot {
        final AetherButton button;
        final int width;
        final int height;
        final int offsetX;

        ActionSlot(AetherButton button, int width, int height, int offsetX) {
            this.button = button;
            this.width = width;
            this.height = height;
            this.offsetX = offsetX;
        }
    }

    private static final class ActionRow {
        final List<ActionSlot> slots = new ArrayList<>();
        int y;
        int width;
        int height;
    }

    private static final class Geometry {
        int inset;
        int contentX;
        int contentWidth;
        boolean stacked;
        int coverX;
        int coverY;
        int coverSize;
        int contentX2;
        int contentY;
        int contentWidth2;
        int eyebrowY = -1;
        int eyebrowHeight;
        int titleY = -1;
        int titleHeight;
        int descY = -1;
        int descHeight;
        int metaY = -1;
        int metaHeight;
        int actionsY = -1;
        int actionsHeight;
        int contentHeight;
        int totalHeight;
        final List<String> titleLines = new ArrayList<>();
        final List<String> descLines = new ArrayList<>();
        final List<MetaRow> metaRows = new ArrayList<>();
        final List<ActionRow> actionRows = new ArrayList<>();
    }

    private String eyebrow = "";
    private String title = "";
    private String description = "";
    private final List<String> meta = new ArrayList<>();
    private final List<AetherButton> actions = new ArrayList<>();
    private BufferedImage coverImage;
    private double coverProgress;
    private long coverStartNanos;
    private Timer coverTimer;

    public AetherDetailHeader(AetherTheme theme) {
        super(theme);
        setLayout(null);
        updateAccessible();
    }

    public AetherDetailHeader(AetherTheme theme, String title, String description) {
        this(theme);
        setTitle(title);
        setDescription(description);
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleName(title.isEmpty() ? "详情头" : title);
        getAccessibleContext().setAccessibleDescription(
                eyebrow.isEmpty() ? "Aether detail header" : "Aether detail header · " + eyebrow);
    }

    // ------------------------------------------------------------------ content API

    public String eyebrow() {
        return eyebrow;
    }

    public void setEyebrow(String eyebrow) {
        this.eyebrow = Objects.requireNonNullElse(eyebrow, "");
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

    public String description() {
        return description;
    }

    public void setDescription(String description) {
        this.description = Objects.requireNonNullElse(description, "");
        revalidate();
        repaint();
    }

    public List<String> meta() {
        return Collections.unmodifiableList(new ArrayList<>(meta));
    }

    public void setMeta(List<String> items) {
        meta.clear();
        if (items != null) {
            for (String item : items) {
                if (item != null && !item.isEmpty()) {
                    meta.add(item);
                }
            }
        }
        revalidate();
        repaint();
    }

    public void addMeta(String item) {
        if (item == null || item.isEmpty()) {
            return;
        }
        meta.add(item);
        revalidate();
        repaint();
    }

    public void clearMeta() {
        meta.clear();
        revalidate();
        repaint();
    }

    public void addAction(AetherButton button) {
        Objects.requireNonNull(button, "button");
        if (actions.contains(button)) {
            return;
        }
        if (button.theme() != theme()) {
            button.setTheme(theme());
        }
        actions.add(button);
        add(button);
        button.setEnabled(isEnabled());
        revalidate();
        repaint();
    }

    public void removeAction(AetherButton button) {
        if (button == null || !actions.remove(button)) {
            return;
        }
        remove(button);
        revalidate();
        repaint();
    }

    public void clearActions() {
        for (AetherButton button : actions) {
            remove(button);
        }
        actions.clear();
        revalidate();
        repaint();
    }

    public List<AetherButton> actions() {
        return Collections.unmodifiableList(new ArrayList<>(actions));
    }

    public BufferedImage coverImage() {
        return coverImage;
    }

    /**
     * Sets the optional cover image. A new image fades in over the fast transition; passing
     * null restores the folded-prism placeholder immediately.
     */
    public void setCoverImage(BufferedImage coverImage) {
        this.coverImage = coverImage;
        if (coverImage == null) {
            cancelCoverTimer();
            coverProgress = 0.0;
        } else if (theme().reducedMotion()) {
            cancelCoverTimer();
            coverProgress = 1.0;
        } else {
            coverProgress = 0.0;
            startCoverTimer();
        }
        repaint();
    }

    public double coverProgress() {
        return coverProgress;
    }

    /** Directly sets the cover fade progress for deterministic rendering/tests. */
    public void setCoverProgress(double progress) {
        cancelCoverTimer();
        coverProgress = clamp01(progress);
        repaint();
    }

    public boolean isAnimating() {
        return coverTimer != null && coverTimer.isRunning();
    }

    private void startCoverTimer() {
        cancelCoverTimer();
        coverStartNanos = System.nanoTime();
        coverTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - coverStartNanos) / 1_000_000.0;
            double raw = elapsed / Motion.FAST_MS;
            if (raw >= 1.0) {
                coverProgress = 1.0;
                ((Timer) e.getSource()).stop();
                coverTimer = null;
            } else {
                coverProgress = Easing.ease(raw);
            }
            repaint();
        });
        coverTimer.setCoalesce(true);
        coverTimer.start();
    }

    private void cancelCoverTimer() {
        if (coverTimer != null) {
            coverTimer.stop();
            coverTimer = null;
        }
    }

    // ------------------------------------------------------------------ geometry & sizing

    private int padding() {
        return theme().density().cardPadding();
    }

    private Font eyebrowFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, EYEBROW_FONT_SIZE);
    }

    private Font titleFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, TITLE_FONT_SIZE);
    }

    private Font descFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.PLAIN, DESC_FONT_SIZE);
    }

    private Font metaFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.PLAIN, META_FONT_SIZE);
    }

    private Geometry geometry(int width) {
        Geometry geo = new Geometry();
        geo.inset = AetherPainter.CARD_CHROME + padding();
        geo.contentX = geo.inset;
        geo.contentWidth = Math.max(0, width - geo.inset * 2);
        geo.stacked = geo.contentWidth < COVER_SIZE + CONTENT_GAP + MIN_CONTENT_WIDTH;
        geo.coverSize = geo.stacked ? COVER_SIZE_SMALL : COVER_SIZE;
        geo.contentWidth2 = geo.stacked
                ? geo.contentWidth
                : Math.max(0, geo.contentWidth - geo.coverSize - CONTENT_GAP);

        int y = 0;
        boolean hasPrevious = false;
        if (!eyebrow.isEmpty()) {
            geo.eyebrowY = y;
            geo.eyebrowHeight = EYEBROW_LINE_HEIGHT;
            y += EYEBROW_LINE_HEIGHT;
            hasPrevious = true;
        }
        if (!title.isEmpty() && geo.contentWidth2 > 0) {
            geo.titleLines.addAll(AetherContentSupport.wrapText(title,
                    getFontMetrics(titleFont()), geo.contentWidth2));
            if (!geo.titleLines.isEmpty()) {
                if (hasPrevious) {
                    y += CONTENT_BLOCK_GAP;
                }
                geo.titleY = y;
                geo.titleHeight = geo.titleLines.size() * TITLE_LINE_HEIGHT;
                y += geo.titleHeight;
                hasPrevious = true;
            }
        }
        if (!description.isEmpty() && geo.contentWidth2 > 0) {
            int wrapWidth = Math.min(geo.contentWidth2, DESC_MAX_WIDTH);
            geo.descLines.addAll(AetherContentSupport.wrapText(description,
                    getFontMetrics(descFont()), wrapWidth));
            if (!geo.descLines.isEmpty()) {
                if (hasPrevious) {
                    y += CONTENT_BLOCK_GAP;
                }
                geo.descY = y;
                geo.descHeight = geo.descLines.size() * DESC_LINE_HEIGHT;
                y += geo.descHeight;
                hasPrevious = true;
            }
        }
        if (!meta.isEmpty() && geo.contentWidth2 > 0) {
            layoutMeta(geo, geo.contentWidth2);
            if (!geo.metaRows.isEmpty()) {
                if (hasPrevious) {
                    y += CONTENT_BLOCK_GAP;
                }
                geo.metaY = y;
                for (int i = 0; i < geo.metaRows.size(); i++) {
                    geo.metaHeight += geo.metaRows.get(i).height;
                    if (i < geo.metaRows.size() - 1) {
                        geo.metaHeight += META_ROW_GAP;
                    }
                }
                y += geo.metaHeight;
                hasPrevious = true;
            }
        }
        if (!actions.isEmpty() && geo.contentWidth2 > 0) {
            if (hasPrevious) {
                y += CONTENT_BLOCK_GAP + ACTIONS_EXTRA_TOP;
            } else {
                y += ACTIONS_EXTRA_TOP;
            }
            geo.actionsY = y;
            layoutActions(geo, geo.contentWidth2);
            if (!geo.actionRows.isEmpty()) {
                for (int i = 0; i < geo.actionRows.size(); i++) {
                    geo.actionsHeight += geo.actionRows.get(i).height;
                    if (i < geo.actionRows.size() - 1) {
                        geo.actionsHeight += ACTIONS_GAP;
                    }
                }
                y += geo.actionsHeight;
            }
        }
        geo.contentHeight = y;

        if (geo.stacked) {
            int top = geo.inset;
            geo.coverX = geo.contentX;
            geo.coverY = top;
            geo.contentX2 = geo.contentX;
            geo.contentY = top + geo.coverSize + (geo.contentHeight > 0 ? CONTENT_GAP : 0);
            int innerHeight = geo.coverSize + (geo.contentHeight > 0 ? CONTENT_GAP + geo.contentHeight : 0);
            geo.totalHeight = geo.inset * 2 + innerHeight;
        } else {
            int innerHeight = Math.max(geo.coverSize, geo.contentHeight);
            geo.coverX = geo.contentX;
            geo.coverY = geo.inset + Math.max(0, innerHeight - geo.coverSize);
            geo.contentX2 = geo.contentX + geo.coverSize + CONTENT_GAP;
            geo.contentY = geo.inset + Math.max(0, innerHeight - geo.contentHeight);
            geo.totalHeight = geo.inset * 2 + innerHeight;
        }
        return geo;
    }

    private void layoutMeta(Geometry geo, int maxWidth) {
        FontMetrics fm = getFontMetrics(metaFont());
        MetaRow current = null;
        for (String item : meta) {
            if (item == null || item.isEmpty()) {
                continue;
            }
            int itemWidth = Math.max(1, Math.min(fm.stringWidth(item), maxWidth));
            if (current == null || (current.width > 0
                    && current.width + META_COLUMN_GAP + itemWidth > maxWidth)) {
                current = new MetaRow();
                current.height = META_LINE_HEIGHT;
                geo.metaRows.add(current);
            }
            int offsetX = current.width == 0 ? 0 : current.width + META_COLUMN_GAP;
            current.slots.add(new MetaSlot(item, itemWidth, offsetX));
            current.width = offsetX + itemWidth;
        }
    }

    private void layoutActions(Geometry geo, int maxWidth) {
        ActionRow current = null;
        int y = 0;
        for (AetherButton button : actions) {
            Dimension pref = button.getPreferredSize();
            int bw = Math.max(1, Math.min(pref.width, maxWidth));
            int bh = Math.max(1, pref.height);
            if (current == null
                    || (current.width > 0 && current.width + ACTIONS_GAP + bw > maxWidth)) {
                if (current != null) {
                    y += current.height + ACTIONS_GAP;
                }
                current = new ActionRow();
                current.y = y;
                geo.actionRows.add(current);
            }
            int offsetX = current.width == 0 ? 0 : current.width + ACTIONS_GAP;
            current.slots.add(new ActionSlot(button, bw, bh, offsetX));
            current.width = offsetX + bw;
            current.height = Math.max(current.height, bh);
        }
    }

    @Override
    public Dimension getPreferredSize() {
        int inset = AetherPainter.CARD_CHROME + padding();
        int width = PREFERRED_INNER_WIDTH + inset * 2;
        Geometry geo = geometry(width);
        return new Dimension(width, geo.totalHeight);
    }

    @Override
    public void doLayout() {
        int width = getWidth() > 0 ? getWidth() : getPreferredSize().width;
        Geometry geo = geometry(width);
        for (ActionRow row : geo.actionRows) {
            int rowY = geo.contentY + geo.actionsY + row.y;
            for (ActionSlot slot : row.slots) {
                slot.button.setBounds(geo.contentX2 + slot.offsetX, rowY,
                        slot.width, slot.height);
            }
        }
    }

    /** Whether the header currently wraps the cover above the content (narrow widths). */
    public boolean isStackedLayout() {
        int width = getWidth() > 0 ? getWidth() : getPreferredSize().width;
        return geometry(width).stacked;
    }

    /** Cover bounds at the current width (or preferred width before layout). */
    public Rectangle coverBounds() {
        int width = getWidth() > 0 ? getWidth() : getPreferredSize().width;
        Geometry geo = geometry(width);
        return new Rectangle(geo.coverX, geo.coverY, geo.coverSize, geo.coverSize);
    }

    /** Content column bounds (eyebrow, title, description, meta and actions). */
    public Rectangle contentBounds() {
        int width = getWidth() > 0 ? getWidth() : getPreferredSize().width;
        Geometry geo = geometry(width);
        return new Rectangle(geo.contentX2, geo.contentY, geo.contentWidth2, geo.contentHeight);
    }

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        for (AetherButton button : actions) {
            button.setTheme(theme);
        }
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
        for (AetherButton button : actions) {
            button.setEnabled(enabled);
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
        Geometry geo = geometry(width);
        if (geo.contentWidth > 0) {
            paintCover(g2, geo, style, palette);
            if (geo.contentWidth2 > 0) {
                paintContent(g2, geo, palette);
            }
        }
        g2.dispose();
    }

    private void paintCover(Graphics2D g2, Geometry geo, SurfaceStyle style, Palette palette) {
        double coverRadius = effectiveRadius(RadiusShape.PANEL);
        RoundRectangle2D.Double cover = AetherPainter.rounded(geo.coverX, geo.coverY,
                geo.coverSize, geo.coverSize, coverRadius);
        AetherPainter.paintSoftShadow(g2, cover, coverRadius,
                Tokens.shadows(theme().themeMode()).get(0), theme());
        double softFill = style.translucent() ? style.softOpacity() : 1.0;
        AetherPainter.paintGlassSurface(g2, cover, theme(), style,
                palette.color(ColorRole.SOFT), palette.color(ColorRole.MIST),
                palette.color(ColorRole.PEACH), softFill, true);
        paintCoverPlaceholder(g2, geo, palette);
        if (coverImage != null && coverProgress > 0.0) {
            Graphics2D ig = (Graphics2D) g2.create();
            AetherPainter.enableQuality(ig);
            ig.clip(cover);
            double progress = clamp01(coverProgress);
            if (progress < 1.0) {
                ig.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER,
                        (float) progress));
            }
            double scale = Math.max(cover.getWidth() / (double) coverImage.getWidth(),
                    cover.getHeight() / (double) coverImage.getHeight());
            double drawW = coverImage.getWidth() * scale;
            double drawH = coverImage.getHeight() * scale;
            double drawX = cover.getX() + (cover.getWidth() - drawW) / 2.0;
            double drawY = cover.getY() + (cover.getHeight() - drawH) / 2.0;
            ig.drawImage(coverImage, (int) Math.round(drawX), (int) Math.round(drawY),
                    (int) Math.round(drawW), (int) Math.round(drawH), null);
            ig.dispose();
        }
    }

    private void paintCoverPlaceholder(Graphics2D g2, Geometry geo, Palette palette) {
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        double coverRadius = effectiveRadius(RadiusShape.PANEL);
        gg.clip(AetherPainter.rounded(geo.coverX, geo.coverY, geo.coverSize, geo.coverSize,
                coverRadius));
        Color ink = palette.color(ColorRole.MUTED);
        double cx = geo.coverX + geo.coverSize / 2.0;
        double cy = geo.coverY + geo.coverSize / 2.0;
        double half = geo.coverSize * 0.28;
        Path2D.Double topLeft = new Path2D.Double();
        topLeft.moveTo(cx, cy - half);
        topLeft.lineTo(cx - half, cy);
        topLeft.lineTo(cx, cy);
        topLeft.closePath();
        gg.setColor(AetherColors.withAlpha(ink, 0.30));
        gg.fill(topLeft);
        Path2D.Double topRight = new Path2D.Double();
        topRight.moveTo(cx, cy - half);
        topRight.lineTo(cx + half, cy);
        topRight.lineTo(cx, cy);
        topRight.closePath();
        gg.setColor(AetherColors.withAlpha(ink, 0.16));
        gg.fill(topRight);
        Path2D.Double bottomRight = new Path2D.Double();
        bottomRight.moveTo(cx + half, cy);
        bottomRight.lineTo(cx, cy + half);
        bottomRight.lineTo(cx, cy);
        bottomRight.closePath();
        gg.setColor(AetherColors.withAlpha(ink, 0.24));
        gg.fill(bottomRight);
        Path2D.Double bottomLeft = new Path2D.Double();
        bottomLeft.moveTo(cx, cy + half);
        bottomLeft.lineTo(cx - half, cy);
        bottomLeft.lineTo(cx, cy);
        bottomLeft.closePath();
        gg.setColor(AetherColors.withAlpha(ink, 0.12));
        gg.fill(bottomLeft);
        double coreHalf = half * 0.32;
        Path2D.Double core = new Path2D.Double();
        core.moveTo(cx, cy - coreHalf);
        core.lineTo(cx + coreHalf, cy);
        core.lineTo(cx, cy + coreHalf);
        core.lineTo(cx - coreHalf, cy);
        core.closePath();
        gg.setColor(AetherColors.withAlpha(ink, 0.26));
        gg.fill(core);
        gg.dispose();
    }

    private void paintContent(Graphics2D g2, Geometry geo, Palette palette) {
        int x = geo.contentX2;
        int y = geo.contentY;
        Color textColor = palette.color(ColorRole.TEXT);
        Color muted = palette.color(ColorRole.MUTED);
        if (!eyebrow.isEmpty() && geo.eyebrowY >= 0) {
            Font eyebrowFont = eyebrowFont();
            FontMetrics fm = getFontMetrics(eyebrowFont);
            int top = y + geo.eyebrowY;
            int baseline = top + (EYEBROW_LINE_HEIGHT - fm.getHeight()) / 2 + fm.getAscent();
            String shown = eyebrow.toUpperCase(Locale.ROOT);
            AetherContentSupport.drawLeftClipped(g2, shown, eyebrowFont, muted, x, baseline,
                    geo.contentWidth2, top, EYEBROW_LINE_HEIGHT);
        }
        if (!geo.titleLines.isEmpty() && geo.titleY >= 0) {
            Font titleFont = titleFont();
            FontMetrics fm = getFontMetrics(titleFont);
            int top = y + geo.titleY;
            for (int i = 0; i < geo.titleLines.size(); i++) {
                int lineTop = top + i * TITLE_LINE_HEIGHT;
                int baseline = lineTop + (TITLE_LINE_HEIGHT - fm.getHeight()) / 2 + fm.getAscent();
                AetherContentSupport.drawLine(g2, geo.titleLines.get(i), titleFont, textColor,
                        x, baseline, x, geo.contentWidth2, lineTop, TITLE_LINE_HEIGHT);
            }
        }
        if (!geo.descLines.isEmpty() && geo.descY >= 0) {
            Font descFont = descFont();
            FontMetrics fm = getFontMetrics(descFont);
            int top = y + geo.descY;
            for (int i = 0; i < geo.descLines.size(); i++) {
                int lineTop = top + i * DESC_LINE_HEIGHT;
                int baseline = lineTop + (DESC_LINE_HEIGHT - fm.getHeight()) / 2 + fm.getAscent();
                AetherContentSupport.drawLine(g2, geo.descLines.get(i), descFont, muted,
                        x, baseline, x, geo.contentWidth2, lineTop, DESC_LINE_HEIGHT);
            }
        }
        if (!geo.metaRows.isEmpty() && geo.metaY >= 0) {
            Font metaFont = metaFont();
            FontMetrics fm = getFontMetrics(metaFont);
            int top = y + geo.metaY;
            int rowOffset = 0;
            for (MetaRow row : geo.metaRows) {
                int lineTop = top + rowOffset;
                int baseline = lineTop + (META_LINE_HEIGHT - fm.getHeight()) / 2 + fm.getAscent();
                for (MetaSlot slot : row.slots) {
                    AetherContentSupport.drawLeftClipped(g2, slot.text, metaFont, muted,
                            x + slot.offsetX, baseline, slot.width, lineTop, META_LINE_HEIGHT);
                }
                rowOffset += row.height + META_ROW_GAP;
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
