/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.render.AetherColors;
import aether.ui.render.AetherPainter;
import aether.ui.render.SurfaceStyle;
import aether.ui.token.AetherTheme;
import aether.ui.token.ColorRole;
import aether.ui.token.Palette;
import aether.ui.token.RadiusShape;
import aether.ui.token.ShadowSpec;
import aether.ui.token.Tokens;

import javax.swing.BorderFactory;
import java.awt.BorderLayout;
import java.awt.Color;
import java.awt.Dimension;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.Insets;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.util.List;

/**
 * Frosted glass card/panel: ambient wash, top-left highlight, outward soft shadow,
 * no solid border and no inner shadow. Supports tint roles, elevated shadow and
 * automatic nested-layer differentiation up to depth 3. Container surfaces follow
 * ContainerMode (OFF by default): when off the card keeps padding, radius and children
 * but paints no background, gradient, blur or shadow.
 */
public class GlassCard extends AetherComponent {
    private static final long serialVersionUID = 1L;
    private ColorRole tint = ColorRole.MIST;
    private ColorRole pair = Tokens.tintPair(ColorRole.MIST);
    private boolean elevated;
    private int nestingDepth;

    public GlassCard(AetherTheme theme) {
        super(theme);
        setLayout(new BorderLayout(0, 0));
        updatePadding();
    }

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        updatePadding();
    }

    private void updatePadding() {
        int pad = theme().density().cardPadding() + AetherPainter.CARD_CHROME;
        setBorder(BorderFactory.createEmptyBorder(pad, pad, pad, pad));
    }

    public ColorRole tint() {
        return tint;
    }

    public ColorRole pair() {
        return pair;
    }

    /** Selects a local tint role; the pair defaults to tokens.ambient.tintPairs. */
    public void setTint(ColorRole tint) {
        this.tint = java.util.Objects.requireNonNull(tint, "tint");
        this.pair = Tokens.tintPair(tint);
        repaint();
    }

    public void setTintPair(ColorRole tint, ColorRole pair) {
        this.tint = java.util.Objects.requireNonNull(tint, "tint");
        this.pair = java.util.Objects.requireNonNull(pair, "pair");
        repaint();
    }

    public boolean isElevated() {
        return elevated;
    }

    public void setElevated(boolean elevated) {
        this.elevated = elevated;
        repaint();
    }

    public int nestingDepth() {
        return nestingDepth;
    }

    /**
     * Depth 0 is a root surface; 1..3 mixes the depth tint and lifts opacity by the
     * surface mode's layer step. Ignored when an explicit local surface override is set.
     */
    public void setNestingDepth(int nestingDepth) {
        if (nestingDepth < 0 || nestingDepth > Tokens.NESTED_MAX_DEPTH) {
            throw new IllegalArgumentException("nestingDepth must be 0.." + Tokens.NESTED_MAX_DEPTH);
        }
        this.nestingDepth = nestingDepth;
        repaint();
    }

    @Override
    public Dimension getPreferredSize() {
        Dimension d = super.getPreferredSize();
        Insets in = getInsets();
        return new Dimension(Math.max(d.width, 200 + in.left + in.right),
                Math.max(d.height, 96 + in.top + in.bottom));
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
        if (shape.getWidth() <= 0 || shape.getHeight() <= 0 || !isContainerSurfaceVisible()) {
            g2.dispose();
            return;
        }

        List<ShadowSpec> shadows = elevated
                ? Tokens.shadowsFloat(theme().themeMode())
                : Tokens.shadows(theme().themeMode());
        AetherPainter.paintShadows(g2, shape, radius, shadows, theme());

        Color base = palette.color(ColorRole.SURFACE);
        double fill = style.fillOpacity();
        if (nestingDepth > 0 && surfaceModeOverride() == null) {
            base = AetherColors.mix(base, palette.color(Tokens.nestedTint(nestingDepth)),
                    Tokens.nestedMix(nestingDepth));
            fill = Math.min(1.0, fill + style.surfaceMode().layerOpacityStep() * nestingDepth);
        }

        AetherPainter.paintGlassSurface(g2, shape, theme(), style, base,
                palette.color(tint), palette.color(pair), fill, true);
        g2.dispose();
    }
}
