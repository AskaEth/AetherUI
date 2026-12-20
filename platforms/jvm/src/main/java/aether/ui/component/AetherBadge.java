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
import aether.ui.token.Palette;
import aether.ui.token.RadiusShape;
import aether.ui.token.ShadowSpec;
import aether.ui.token.Tokens;
import aether.ui.token.Typography;

import java.awt.Color;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.util.List;
import java.util.Objects;

/**
 * Compact status badge with neutral / success / warning / danger tones.
 * Uses soft status fills, semantic text colours, micro radius and a soft shadow; no border.
 */
public class AetherBadge extends AetherComponent {
    private static final long serialVersionUID = 1L;
    public enum Tone {
        NEUTRAL,
        SUCCESS,
        WARNING,
        DANGER
    }

    public static final int BADGE_HEIGHT = 24;
    private static final int HORIZONTAL_PADDING = 9;

    private String text;
    private Tone tone;

    public AetherBadge(AetherTheme theme, String text, Tone tone) {
        super(theme);
        this.text = Objects.requireNonNullElse(text, "");
        this.tone = Objects.requireNonNull(tone, "tone");
        getAccessibleContext().setAccessibleName(this.text);
    }

    public String text() {
        return text;
    }

    public void setText(String text) {
        this.text = Objects.requireNonNullElse(text, "");
        getAccessibleContext().setAccessibleName(this.text);
        revalidate();
        repaint();
    }

    public Tone tone() {
        return tone;
    }

    public void setTone(Tone tone) {
        this.tone = Objects.requireNonNull(tone, "tone");
        repaint();
    }

    private Font badgeFont() {
        return Typography.bold(Typography.Role.CAPTION);
    }

    @Override
    public Dimension getPreferredSize() {
        FontMetrics fm = getFontMetrics(badgeFont());
        int width = fm.stringWidth(text) + HORIZONTAL_PADDING * 2 + AetherPainter.CONTROL_CHROME * 2;
        int height = BADGE_HEIGHT + AetherPainter.CONTROL_CHROME * 2;
        return new Dimension(Math.max(width, 48), height);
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
        double radius = effectiveRadius(RadiusShape.MICRO);
        RoundRectangle2D.Double shape = AetherPainter.insetRounded(
                new Rectangle2D.Double(0, 0, width, height), AetherPainter.CONTROL_CHROME, radius);

        List<ShadowSpec> shadows = Tokens.shadows(theme().themeMode());
        AetherPainter.paintSoftShadow(g2, shape, radius, shadows.get(0), theme());

        Color base;
        Color textColor;
        Color tint;
        Color pair;
        double fill;
        switch (tone) {
            case SUCCESS -> {
                base = palette.color(ColorRole.SUCCESS_SOFT);
                textColor = palette.color(ColorRole.SUCCESS);
                tint = palette.color(ColorRole.MINT);
                pair = palette.color(ColorRole.MINT);
                fill = style.statusOpacity();
            }
            case WARNING -> {
                base = palette.color(ColorRole.WARNING_SOFT);
                textColor = palette.color(ColorRole.WARNING);
                tint = palette.color(ColorRole.PEACH);
                pair = palette.color(ColorRole.PEACH);
                fill = style.statusOpacity();
            }
            case DANGER -> {
                base = palette.color(ColorRole.DANGER_SOFT);
                textColor = palette.color(ColorRole.DANGER);
                tint = palette.color(ColorRole.DANGER_SOFT);
                pair = palette.color(ColorRole.DANGER_SOFT);
                fill = style.statusOpacity();
            }
            default -> {
                base = palette.color(ColorRole.SURFACE);
                textColor = palette.color(ColorRole.TEXT);
                tint = palette.color(ColorRole.MIST);
                pair = palette.color(ColorRole.PEACH);
                fill = style.fillOpacity();
            }
        }

        AetherPainter.paintGlassSurface(g2, shape, theme(), style, base, tint, pair, fill, true);
        AetherPainter.drawTextLeft(g2, text, badgeFont(), textColor,
                shape.getX() + HORIZONTAL_PADDING, shape.getBounds2D(), true);
        g2.dispose();
    }
}
