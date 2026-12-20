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
 * Centered empty/error state: decorative icon or glyph, title, wrapped description and an
 * action button row. The root surface follows ContainerMode (OFF by default: no container
 * background/blur/shadow while icon, copy and actions stay rendered) plus local
 * surface/transparency/radius/container overrides with PANEL corners. Icon tint and soft
 * fill follow the tone and blend over the fast transition. No solid border and no inner shadow.
 */
public class AetherEmptyState extends AetherComponent {
    private static final long serialVersionUID = 1L;

    public enum Tone {
        NEUTRAL,
        SUCCESS,
        WARNING,
        DANGER
    }

    /** Default decorative glyph; set to an empty string to paint the geometric prism decoration. */
    public static final String DEFAULT_ICON = "✦";
    /** tokens.spacing[6] (48): icon circle diameter (Web .ae-empty-state-icon 48px). */
    public static final int ICON_SIZE = Tokens.SPACING[6];
    /** Web .ae-empty-state gap 10px. */
    private static final int ICON_GAP = 10;
    /** Web .ae-empty-state-title font-size 1.125rem (18px) line-height 1.35. */
    private static final int TITLE_FONT_SIZE = 18;
    private static final int TITLE_LINE_HEIGHT = 24;
    /** Web .ae-empty-state-description font-size .875rem (14px) line-height 1.55. */
    private static final int DESC_FONT_SIZE = 14;
    private static final int DESC_LINE_HEIGHT = 22;
    /** Web .ae-empty-state-description max-width 36rem = 576px. */
    private static final int DESC_MAX_WIDTH = Tokens.SPACING[6] * 12;
    /** tokens.spacing[1] (8): action row gap (Web .ae-empty-state-actions gap 8px). */
    private static final int ACTIONS_GAP = Tokens.SPACING[1];
    /** Web .ae-empty-state-actions margin-top 6px. */
    private static final int ACTIONS_EXTRA_TOP = 6;
    /** tokens.spacing[6] × 10 (480px): preferred content width. */
    public static final int MIN_CONTENT_WIDTH = Tokens.SPACING[6] * 10;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;

    private record ToneColors(Color icon, Color base, Color tint, Color pair) {}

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
        int iconY;
        int titleY = -1;
        int descY = -1;
        int descHeight;
        int actionsY = -1;
        int totalHeight;
        final List<String> descLines = new ArrayList<>();
        final List<ActionRow> actionRows = new ArrayList<>();
    }

    private String icon = DEFAULT_ICON;
    private String title = "";
    private String description = "";
    private Tone tone = Tone.NEUTRAL;
    private Tone previousTone = Tone.NEUTRAL;
    private double toneProgress = 1.0;
    private long toneStartNanos;
    private Timer toneTimer;
    private final List<AetherButton> actions = new ArrayList<>();

    public AetherEmptyState(AetherTheme theme) {
        super(theme);
        setLayout(null);
        updateAccessible();
    }

    public AetherEmptyState(AetherTheme theme, String title, String description) {
        this(theme, title, description, Tone.NEUTRAL);
    }

    public AetherEmptyState(AetherTheme theme, String title, String description, Tone tone) {
        this(theme);
        setTitle(title);
        setDescription(description);
        setToneImmediate(Objects.requireNonNull(tone, "tone"));
    }

    private void updateAccessible() {
        String name = !title.isEmpty() ? title
                : (!description.isEmpty() ? description : "空状态");
        getAccessibleContext().setAccessibleName(name);
        getAccessibleContext().setAccessibleDescription(
                "Aether " + tone.name().toLowerCase(Locale.ROOT) + " empty state");
    }

    // ------------------------------------------------------------------ content API

    public String icon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = Objects.requireNonNullElse(icon, "");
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
        updateAccessible();
        revalidate();
        repaint();
    }

    public Tone tone() {
        return tone;
    }

    /** Changes the tone; the icon tint and soft fill blend over the fast transition. */
    public void setTone(Tone tone) {
        Objects.requireNonNull(tone, "tone");
        if (this.tone == tone) {
            return;
        }
        this.previousTone = this.tone;
        this.tone = tone;
        updateAccessible();
        if (theme().reducedMotion()) {
            cancelToneTimer();
            toneProgress = 1.0;
            previousTone = tone;
        } else {
            toneProgress = 0.0;
            startToneTimer();
        }
        repaint();
    }

    /** Sets the tone without playing the transition. */
    public void setToneImmediate(Tone tone) {
        this.tone = Objects.requireNonNull(tone, "tone");
        this.previousTone = this.tone;
        cancelToneTimer();
        toneProgress = 1.0;
        updateAccessible();
        repaint();
    }

    public double toneProgress() {
        return toneProgress;
    }

    /** Directly sets tone transition progress for deterministic rendering/tests. */
    public void setToneProgress(double progress) {
        cancelToneTimer();
        toneProgress = clamp01(progress);
        repaint();
    }

    public boolean isAnimating() {
        return toneTimer != null && toneTimer.isRunning();
    }

    private void startToneTimer() {
        cancelToneTimer();
        toneStartNanos = System.nanoTime();
        toneTimer = new Timer(16, e -> {
            double elapsed = (System.nanoTime() - toneStartNanos) / 1_000_000.0;
            double raw = elapsed / Motion.FAST_MS;
            if (raw >= 1.0) {
                toneProgress = 1.0;
                previousTone = tone;
                ((Timer) e.getSource()).stop();
                toneTimer = null;
            } else {
                toneProgress = Easing.ease(raw);
            }
            repaint();
        });
        toneTimer.setCoalesce(true);
        toneTimer.start();
    }

    private void cancelToneTimer() {
        if (toneTimer != null) {
            toneTimer.stop();
            toneTimer = null;
        }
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

    // ------------------------------------------------------------------ geometry & sizing

    private int padding() {
        return theme().density().cardPadding();
    }

    private Font titleFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, TITLE_FONT_SIZE);
    }

    private Font descriptionFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.PLAIN, DESC_FONT_SIZE);
    }

    private Geometry geometry(int width) {
        Geometry geo = new Geometry();
        geo.inset = AetherPainter.CARD_CHROME + padding();
        geo.contentX = geo.inset;
        geo.contentWidth = Math.max(0, width - geo.inset * 2);
        int y = geo.inset;
        geo.iconY = y;
        y += ICON_SIZE;
        if (!title.isEmpty()) {
            y += ICON_GAP;
            geo.titleY = y;
            y += TITLE_LINE_HEIGHT;
        }
        if (!description.isEmpty() && geo.contentWidth > 0) {
            int wrapWidth = Math.min(geo.contentWidth, DESC_MAX_WIDTH);
            geo.descLines.addAll(AetherContentSupport.wrapText(description,
                    getFontMetrics(descriptionFont()), wrapWidth));
            if (!geo.descLines.isEmpty()) {
                y += ICON_GAP;
                geo.descY = y;
                geo.descHeight = geo.descLines.size() * DESC_LINE_HEIGHT;
                y += geo.descHeight;
            }
        }
        if (!actions.isEmpty() && geo.contentWidth > 0) {
            y += ICON_GAP + ACTIONS_EXTRA_TOP;
            geo.actionsY = y;
            int maxWidth = geo.contentWidth;
            ActionRow current = null;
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
            y += current.height;
        }
        geo.totalHeight = y + geo.inset;
        return geo;
    }

    @Override
    public Dimension getPreferredSize() {
        int inset = AetherPainter.CARD_CHROME + padding();
        int width = MIN_CONTENT_WIDTH + inset * 2;
        Geometry geo = geometry(width);
        return new Dimension(width, Math.max(geo.totalHeight, inset * 2 + ICON_SIZE));
    }

    @Override
    public void doLayout() {
        int width = getWidth() > 0 ? getWidth() : getPreferredSize().width;
        Geometry geo = geometry(width);
        for (ActionRow row : geo.actionRows) {
            int rowX = geo.contentX + Math.max(0, (geo.contentWidth - row.width) / 2);
            for (ActionSlot slot : row.slots) {
                slot.button.setBounds(rowX + slot.offsetX, row.y, slot.width, slot.height);
            }
        }
    }

    /** Icon circle bounds at the current width (or preferred width before layout). */
    public Rectangle iconBounds() {
        int width = getWidth() > 0 ? getWidth() : getPreferredSize().width;
        Geometry geo = geometry(width);
        int x = geo.contentX + Math.max(0, (geo.contentWidth - ICON_SIZE) / 2);
        return new Rectangle(x, geo.iconY, ICON_SIZE, ICON_SIZE);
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
            default -> new ToneColors(palette.color(ColorRole.ACCENT),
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
            paintIcon(g2, geo, style, palette);
            paintText(g2, geo, palette);
        }
        g2.dispose();
    }

    private void paintIcon(Graphics2D g2, Geometry geo, SurfaceStyle style, Palette palette) {
        double progress = clamp01(toneProgress);
        ToneColors from = toneColors(previousTone, palette);
        ToneColors to = toneColors(tone, palette);
        Color iconColor = AetherColors.mix(from.icon, to.icon, progress);
        Color base = AetherColors.mix(from.base, to.base, progress);
        Color tint = AetherColors.mix(from.tint, to.tint, progress);
        Color pair = AetherColors.mix(from.pair, to.pair, progress);

        int x = geo.contentX + Math.max(0, (geo.contentWidth - ICON_SIZE) / 2);
        RoundRectangle2D.Double circle = AetherPainter.rounded(
                x, geo.iconY, ICON_SIZE, ICON_SIZE, ICON_SIZE / 2.0);
        AetherPainter.paintSoftShadow(g2, circle, ICON_SIZE / 2.0,
                Tokens.shadows(theme().themeMode()).get(0), theme());
        double softFill = style.translucent() ? style.softOpacity() : 1.0;
        AetherPainter.paintGlassSurface(g2, circle, theme(), style, base, tint, pair,
                softFill, true);
        if (icon.isEmpty()) {
            paintPrismDecoration(g2, x + ICON_SIZE / 2.0, geo.iconY + ICON_SIZE / 2.0, iconColor);
        } else {
            Font iconFont = new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD,
                    Math.round(ICON_SIZE * 0.5f));
            AetherPainter.drawCenteredText(g2, icon, iconFont, iconColor, circle);
        }
    }

    private void paintPrismDecoration(Graphics2D g2, double cx, double cy, Color color) {
        double half = ICON_SIZE * 0.23;
        Path2D.Double left = new Path2D.Double();
        left.moveTo(cx, cy - half);
        left.lineTo(cx, cy + half);
        left.lineTo(cx - half, cy);
        left.closePath();
        g2.setColor(AetherColors.withAlpha(color, 0.72));
        g2.fill(left);
        Path2D.Double right = new Path2D.Double();
        right.moveTo(cx, cy - half);
        right.lineTo(cx + half, cy);
        right.lineTo(cx, cy + half);
        right.closePath();
        g2.setColor(AetherColors.withAlpha(color, 0.42));
        g2.fill(right);
        double coreHalf = half * 0.38;
        Path2D.Double core = new Path2D.Double();
        core.moveTo(cx, cy - coreHalf);
        core.lineTo(cx + coreHalf, cy);
        core.lineTo(cx, cy + coreHalf);
        core.lineTo(cx - coreHalf, cy);
        core.closePath();
        g2.setColor(AetherColors.withAlpha(color, 0.9));
        g2.fill(core);
    }

    private void paintText(Graphics2D g2, Geometry geo, Palette palette) {
        if (!title.isEmpty() && geo.titleY >= 0) {
            Font titleFont = titleFont();
            FontMetrics titleFm = getFontMetrics(titleFont);
            int baseline = geo.titleY + (TITLE_LINE_HEIGHT - titleFm.getHeight()) / 2
                    + titleFm.getAscent();
            AetherContentSupport.drawCenteredClipped(g2, title, titleFont,
                    palette.color(ColorRole.TEXT), geo.contentX, geo.contentWidth, baseline,
                    geo.contentWidth, geo.titleY, TITLE_LINE_HEIGHT);
        }
        if (!geo.descLines.isEmpty() && geo.descY >= 0) {
            Font descFont = descriptionFont();
            FontMetrics descFm = getFontMetrics(descFont);
            int wrapWidth = Math.min(geo.contentWidth, DESC_MAX_WIDTH);
            int areaX = geo.contentX + Math.max(0, (geo.contentWidth - wrapWidth) / 2);
            Color muted = palette.color(ColorRole.MUTED);
            for (int i = 0; i < geo.descLines.size(); i++) {
                int lineTop = geo.descY + i * DESC_LINE_HEIGHT;
                int baseline = lineTop + (DESC_LINE_HEIGHT - descFm.getHeight()) / 2
                        + descFm.getAscent();
                AetherContentSupport.drawCenteredClipped(g2, geo.descLines.get(i), descFont,
                        muted, areaX, wrapWidth, baseline, wrapWidth, lineTop, DESC_LINE_HEIGHT);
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
