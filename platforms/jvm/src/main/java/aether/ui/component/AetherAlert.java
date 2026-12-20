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
import java.awt.geom.Ellipse2D;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.util.List;
import java.util.Objects;

/**
 * Status alert banner with info / success / warning / danger tones.
 * Uses soft status fills, semantic text colours, a leading status dot, control radius and
 * a soft outward shadow; supports optional bold title and newline-separated message lines.
 * No border and no inner shadow.
 */
public class AetherAlert extends AetherComponent {
    private static final long serialVersionUID = 1L;

    public enum Tone {
        INFO,
        SUCCESS,
        WARNING,
        DANGER
    }

    /** tokens.spacing[6] (48): minimum banner height (Web .ae-alert min-height 48 px). */
    private static final int MIN_HEIGHT = Tokens.SPACING[6];
    /** tokens.spacing[2] (12): vertical padding (Web .ae-alert 12 px). */
    private static final int PADDING_V = Tokens.SPACING[2];
    /** tokens.spacing[3] (16): horizontal padding (Web .ae-alert 16 px). */
    private static final int PADDING_H = Tokens.SPACING[3];
    /** tokens.spacing[2] (12): gap between dot and text (Web .ae-alert gap 12 px). */
    private static final int CONTENT_GAP = Tokens.SPACING[2];
    /** tokens.spacing[1] (8): status dot diameter. */
    private static final double DOT_SIZE = Tokens.SPACING[1];
    /** tokens.spacing[0] (4): gap between title and message lines. */
    private static final int TITLE_GAP = Tokens.SPACING[0];

    private String title;
    private String text;
    private Tone tone;

    public AetherAlert(AetherTheme theme, String text) {
        this(theme, text, Tone.INFO);
    }

    public AetherAlert(AetherTheme theme, String text, Tone tone) {
        super(theme);
        this.title = "";
        this.text = Objects.requireNonNullElse(text, "");
        this.tone = Objects.requireNonNull(tone, "tone");
        getAccessibleContext().setAccessibleName(this.text);
        getAccessibleContext().setAccessibleDescription("Aether " + tone.name().toLowerCase() + " alert");
    }

    public String title() {
        return title;
    }

    public void setTitle(String title) {
        this.title = Objects.requireNonNullElse(title, "");
        revalidate();
        repaint();
    }

    public String text() {
        return text;
    }

    public void setText(String text) {
        this.text = Objects.requireNonNullElse(text, "");
        updateAccessible();
        revalidate();
        repaint();
    }

    public Tone tone() {
        return tone;
    }

    public void setTone(Tone tone) {
        this.tone = Objects.requireNonNull(tone, "tone");
        updateAccessible();
        repaint();
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleName(text);
        getAccessibleContext().setAccessibleDescription("Aether " + tone.name().toLowerCase() + " alert");
    }

    private Font messageFont() {
        return Typography.Role.CONTROL.font();
    }

    private Font titleFont() {
        return Typography.bold(Typography.Role.CONTROL);
    }

    private int lineHeight() {
        return Typography.Role.CONTROL.lineHeight();
    }

    private String[] lines() {
        return text.isEmpty() ? new String[0] : text.split("\n", -1);
    }

    private int contentHeight() {
        int height = lines().length * lineHeight();
        if (!title.isEmpty()) {
            height += lineHeight() + TITLE_GAP;
        }
        return height;
    }

    @Override
    public Dimension getPreferredSize() {
        FontMetrics messageMetrics = getFontMetrics(messageFont());
        FontMetrics titleMetrics = getFontMetrics(titleFont());
        int textWidth = title.isEmpty() ? 0 : titleMetrics.stringWidth(title);
        for (String line : lines()) {
            textWidth = Math.max(textWidth, messageMetrics.stringWidth(line));
        }
        int contentWidth = (int) DOT_SIZE + CONTENT_GAP + textWidth;
        int shapeWidth = Math.max(contentWidth + PADDING_H * 2, Tokens.SPACING[6] * 2);
        int shapeHeight = Math.max(MIN_HEIGHT, contentHeight() + PADDING_V * 2);
        return new Dimension(shapeWidth + AetherPainter.CONTROL_CHROME * 2,
                shapeHeight + AetherPainter.CONTROL_CHROME * 2);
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
        double radius = effectiveRadius(RadiusShape.CONTROL);
        RoundRectangle2D.Double shape = AetherPainter.insetRounded(
                new Rectangle2D.Double(0, 0, width, height), AetherPainter.CONTROL_CHROME, radius);

        List<ShadowSpec> shadows = Tokens.shadows(theme().themeMode());
        AetherPainter.paintSoftShadow(g2, shape, radius, shadows.get(0), theme());

        Color base;
        Color textColor;
        Color tint;
        Color pair;
        Color dotColor;
        double fill;
        switch (tone) {
            case SUCCESS -> {
                base = palette.color(ColorRole.SUCCESS_SOFT);
                textColor = palette.color(ColorRole.SUCCESS);
                tint = palette.color(ColorRole.MINT);
                pair = palette.color(ColorRole.MINT);
                dotColor = palette.color(ColorRole.SUCCESS);
                fill = style.statusOpacity();
            }
            case WARNING -> {
                base = palette.color(ColorRole.WARNING_SOFT);
                textColor = palette.color(ColorRole.WARNING);
                tint = palette.color(ColorRole.PEACH);
                pair = palette.color(ColorRole.PEACH);
                dotColor = palette.color(ColorRole.WARNING);
                fill = style.statusOpacity();
            }
            case DANGER -> {
                base = palette.color(ColorRole.DANGER_SOFT);
                textColor = palette.color(ColorRole.DANGER);
                tint = palette.color(ColorRole.DANGER_SOFT);
                pair = palette.color(ColorRole.DANGER_SOFT);
                dotColor = palette.color(ColorRole.DANGER);
                fill = style.statusOpacity();
            }
            default -> {
                base = palette.color(ColorRole.SURFACE);
                textColor = palette.color(ColorRole.TEXT);
                tint = palette.color(ColorRole.MIST);
                pair = palette.color(ColorRole.PEACH);
                dotColor = palette.color(ColorRole.ACCENT);
                fill = style.fillOpacity();
            }
        }

        AetherPainter.paintGlassSurface(g2, shape, theme(), style, base, tint, pair, fill, true);

        double contentTop = shape.getY() + PADDING_V;
        double contentHeight = Math.max(0.0, shape.getHeight() - PADDING_V * 2.0);
        double dotCenterX = shape.getX() + PADDING_H + DOT_SIZE / 2.0;
        double dotCenterY = title.isEmpty()
                ? contentTop + contentHeight / 2.0
                : contentTop + lineHeight() / 2.0;
        Graphics2D dot = (Graphics2D) g2.create();
        AetherPainter.enableQuality(dot);
        dot.setColor(dotColor);
        dot.fill(new Ellipse2D.Double(dotCenterX - DOT_SIZE / 2.0, dotCenterY - DOT_SIZE / 2.0,
                DOT_SIZE, DOT_SIZE));
        dot.dispose();

        double textX = shape.getX() + PADDING_H + DOT_SIZE + CONTENT_GAP;
        double textWidth = Math.max(0.0, shape.getMaxX() - PADDING_H - textX);
        double cursorY = contentTop;
        if (!title.isEmpty()) {
            AetherPainter.drawTextLeft(g2, title, titleFont(), textColor, textX,
                    new Rectangle2D.Double(textX, cursorY, textWidth, lineHeight()), true);
            cursorY += lineHeight() + TITLE_GAP;
        }
        for (String line : lines()) {
            AetherPainter.drawTextLeft(g2, line, messageFont(), textColor, textX,
                    new Rectangle2D.Double(textX, cursorY, textWidth, lineHeight()), true);
            cursorY += lineHeight();
        }
        g2.dispose();
    }
}
