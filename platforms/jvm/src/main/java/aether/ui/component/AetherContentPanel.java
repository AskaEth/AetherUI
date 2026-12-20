/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.render.AetherPainter;
import aether.ui.render.SurfaceStyle;
import aether.ui.token.AetherTheme;
import aether.ui.token.ColorRole;
import aether.ui.token.ContainerMode;
import aether.ui.token.Palette;
import aether.ui.token.RadiusMode;
import aether.ui.token.RadiusShape;
import aether.ui.token.SurfaceMode;
import aether.ui.token.Tokens;
import aether.ui.token.TransparencyLevel;
import aether.ui.token.Typography;

import java.awt.AlphaComposite;
import java.awt.Color;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Objects;

/**
 * Generic content/text panel with an optional title, wrapped body copy and an action row.
 * The alignment property (LEFT by default, CENTER or RIGHT) aligns the title, body lines
 * and the wrapping action row. The root surface follows ContainerMode (OFF by default: no
 * container background/blur/shadow while title, body and actions stay rendered) plus local
 * surface/transparency/radius/container overrides with PANEL corners. No solid border and
 * no inner shadow.
 */
public class AetherContentPanel extends AetherComponent {
    private static final long serialVersionUID = 1L;

    public enum Align {
        LEFT,
        CENTER,
        RIGHT
    }

    /** Web .ae-content-panel gap 8px. */
    private static final int SECTION_GAP = Tokens.SPACING[1];
    /** Web .ae-content-panel-title font-size 1.0625rem (17px) line-height 1.4. */
    private static final int TITLE_FONT_SIZE = 17;
    private static final int TITLE_LINE_HEIGHT = 24;
    /** Web .ae-content-panel-body line-height 1.55 at 0.875rem (14px). */
    private static final int BODY_FONT_SIZE = 14;
    private static final int BODY_LINE_HEIGHT = 22;
    /** Web .ae-content-panel-actions gap 8px, margin-top 4px. */
    private static final int ACTIONS_GAP = Tokens.SPACING[1];
    private static final int ACTIONS_EXTRA_TOP = Tokens.SPACING[0];
    /** tokens.spacing[6] × 10 (480px): preferred content width. */
    public static final int MIN_CONTENT_WIDTH = Tokens.SPACING[6] * 10;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;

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
        int offsetY;
        int width;
        int height;
    }

    private static final class Geometry {
        int inset;
        int contentX;
        int contentWidth;
        int titleY = -1;
        int titleHeight;
        int bodyY = -1;
        int bodyHeight;
        int actionsY = -1;
        int actionsHeight;
        int totalHeight;
        final List<String> titleLines = new ArrayList<>();
        final List<String> bodyLines = new ArrayList<>();
        final List<ActionRow> actionRows = new ArrayList<>();
    }

    private String title = "";
    private String body = "";
    private Align align = Align.LEFT;
    private final List<AetherButton> actions = new ArrayList<>();

    public AetherContentPanel(AetherTheme theme) {
        super(theme);
        setLayout(null);
        updateAccessible();
    }

    public AetherContentPanel(AetherTheme theme, String title, String body) {
        this(theme);
        setTitle(title);
        setBody(body);
    }

    public AetherContentPanel(AetherTheme theme, String title, String body, Align align) {
        this(theme, title, body);
        setAlign(align);
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleName(title.isEmpty() ? "内容面板" : title);
        getAccessibleContext().setAccessibleDescription("Aether content panel · "
                + align.name().toLowerCase(java.util.Locale.ROOT));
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

    public String body() {
        return body;
    }

    public void setBody(String body) {
        this.body = Objects.requireNonNullElse(body, "");
        revalidate();
        repaint();
    }

    public Align align() {
        return align;
    }

    public void setAlign(Align align) {
        this.align = Objects.requireNonNull(align, "align");
        updateAccessible();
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

    // ------------------------------------------------------------------ geometry & sizing

    private int padding() {
        return theme().density().cardPadding();
    }

    private Font titleFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.BOLD, TITLE_FONT_SIZE);
    }

    private Font bodyFont() {
        return new Font(Typography.JAVA_FONT_FAMILY, Font.PLAIN, BODY_FONT_SIZE);
    }

    private Geometry geometry(int width) {
        Geometry geo = new Geometry();
        geo.inset = AetherPainter.CARD_CHROME + padding();
        geo.contentX = geo.inset;
        geo.contentWidth = Math.max(0, width - geo.inset * 2);
        int y = geo.inset;
        if (!title.isEmpty() && geo.contentWidth > 0) {
            geo.titleLines.addAll(AetherContentSupport.wrapText(title,
                    getFontMetrics(titleFont()), geo.contentWidth));
            if (!geo.titleLines.isEmpty()) {
                geo.titleY = y;
                geo.titleHeight = geo.titleLines.size() * TITLE_LINE_HEIGHT;
                y += geo.titleHeight;
            }
        }
        if (!body.isEmpty() && geo.contentWidth > 0) {
            geo.bodyLines.addAll(AetherContentSupport.wrapText(body,
                    getFontMetrics(bodyFont()), geo.contentWidth));
            if (!geo.bodyLines.isEmpty()) {
                if (y > geo.inset) {
                    y += SECTION_GAP;
                }
                geo.bodyY = y;
                geo.bodyHeight = geo.bodyLines.size() * BODY_LINE_HEIGHT;
                y += geo.bodyHeight;
            }
        }
        if (!actions.isEmpty() && geo.contentWidth > 0) {
            if (y > geo.inset) {
                y += SECTION_GAP + ACTIONS_EXTRA_TOP;
            } else {
                y += ACTIONS_EXTRA_TOP;
            }
            geo.actionsY = y;
            layoutActions(geo);
            if (!geo.actionRows.isEmpty()) {
                int height = 0;
                for (int i = 0; i < geo.actionRows.size(); i++) {
                    ActionRow row = geo.actionRows.get(i);
                    row.offsetY = height;
                    height += row.height;
                    if (i < geo.actionRows.size() - 1) {
                        height += ACTIONS_GAP;
                    }
                }
                geo.actionsHeight = height;
                y += height;
            }
        }
        geo.totalHeight = y + geo.inset;
        return geo;
    }

    private void layoutActions(Geometry geo) {
        ActionRow current = null;
        int rowY = 0;
        for (AetherButton button : actions) {
            Dimension pref = button.getPreferredSize();
            int bw = Math.max(1, Math.min(pref.width, geo.contentWidth));
            int bh = Math.max(1, pref.height);
            if (current == null
                    || (current.width > 0 && current.width + ACTIONS_GAP + bw > geo.contentWidth)) {
                if (current != null) {
                    rowY += current.height + ACTIONS_GAP;
                }
                current = new ActionRow();
                current.offsetY = rowY;
                geo.actionRows.add(current);
            }
            int offsetX = current.width == 0 ? 0 : current.width + ACTIONS_GAP;
            current.slots.add(new ActionSlot(button, bw, bh, offsetX));
            current.width = offsetX + bw;
            current.height = Math.max(current.height, bh);
        }
    }

    private int rowStartX(Geometry geo, int rowWidth) {
        return switch (align) {
            case CENTER -> geo.contentX + Math.max(0, (geo.contentWidth - rowWidth) / 2);
            case RIGHT -> geo.contentX + Math.max(0, geo.contentWidth - rowWidth);
            default -> geo.contentX;
        };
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
        int width = getWidth() > 0 ? getWidth() : getPreferredSize().width;
        Geometry geo = geometry(width);
        int actionsTop = geo.actionsY >= 0 ? geo.actionsY : geo.inset;
        for (ActionRow row : geo.actionRows) {
            int rowX = rowStartX(geo, row.width);
            for (ActionSlot slot : row.slots) {
                slot.button.setBounds(rowX + slot.offsetX, actionsTop + row.offsetY,
                        slot.width, slot.height);
            }
        }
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
            paintText(g2, geo, palette);
        }
        g2.dispose();
    }

    private void paintText(Graphics2D g2, Geometry geo, Palette palette) {
        if (!geo.titleLines.isEmpty() && geo.titleY >= 0) {
            Font titleFont = titleFont();
            FontMetrics fm = getFontMetrics(titleFont);
            Color text = palette.color(ColorRole.TEXT);
            for (int i = 0; i < geo.titleLines.size(); i++) {
                int lineTop = geo.titleY + i * TITLE_LINE_HEIGHT;
                int baseline = lineTop + (TITLE_LINE_HEIGHT - fm.getHeight()) / 2 + fm.getAscent();
                drawAlignedLine(g2, geo.titleLines.get(i), titleFont, text, geo,
                        baseline, lineTop, TITLE_LINE_HEIGHT);
            }
        }
        if (!geo.bodyLines.isEmpty() && geo.bodyY >= 0) {
            Font bodyFont = bodyFont();
            FontMetrics fm = getFontMetrics(bodyFont);
            Color muted = palette.color(ColorRole.MUTED);
            for (int i = 0; i < geo.bodyLines.size(); i++) {
                int lineTop = geo.bodyY + i * BODY_LINE_HEIGHT;
                int baseline = lineTop + (BODY_LINE_HEIGHT - fm.getHeight()) / 2 + fm.getAscent();
                drawAlignedLine(g2, geo.bodyLines.get(i), bodyFont, muted, geo,
                        baseline, lineTop, BODY_LINE_HEIGHT);
            }
        }
    }

    private void drawAlignedLine(Graphics2D g2, String line, Font font, Color color,
                                 Geometry geo, int baseline, int lineTop, int lineHeight) {
        switch (align) {
            case CENTER -> AetherContentSupport.drawCenteredClipped(g2, line, font, color,
                    geo.contentX, geo.contentWidth, baseline, geo.contentWidth,
                    lineTop, lineHeight);
            case RIGHT -> AetherContentSupport.drawRightClipped(g2, line, font, color,
                    geo.contentX + geo.contentWidth, baseline, geo.contentWidth,
                    lineTop, lineHeight);
            default -> AetherContentSupport.drawLeftClipped(g2, line, font, color,
                    geo.contentX, baseline, geo.contentWidth, lineTop, lineHeight);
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
}
