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
import aether.ui.token.Tokens;

import javax.swing.BorderFactory;
import java.awt.Component;
import java.awt.Dimension;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.Insets;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

/**
 * Shared base for layout shell containers (top bar, bottom bar, sidebar).
 * Container surfaces follow ContainerMode (OFF by default): when off the shell keeps
 * padding, gap, radius and child layout but paints no background, gradient, blur or shadow.
 * When on it paints the shared glass container with tint, PANEL radius, local
 * surface/transparency/radius overrides, soft directional shadow and accessibility fallbacks.
 * No solid border and no inner shadow.
 */
public abstract class AetherLayoutShell extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** tokens.spacing[2] (12): default gap between shell children (Web shell gap 12px). */
    protected static final int DEFAULT_GAP = Tokens.SPACING[2];
    /** tokens.spacing[2] (12): default block padding for top/bottom bars (Web 12px). */
    protected static final int BAR_PADDING_BLOCK = Tokens.SPACING[2];
    /** tokens.spacing[3] (16): default inline padding for top/bottom bars (Web 16px). */
    protected static final int BAR_PADDING_INLINE = Tokens.SPACING[3];
    /** tokens.spacing[3] (16): default block/inline padding for sidebars (Web 16px). */
    protected static final int SIDEBAR_PADDING = Tokens.SPACING[3];
    /** Web .ae-topbar / .ae-bottombar min-height 56px (tokens.spacing[6] + tokens.spacing[1]). */
    protected static final int BAR_MIN_HEIGHT = Tokens.SPACING[6] + Tokens.SPACING[1];
    /** Web --ae-sidebar-width 264px (tokens.spacing[6] * 5 + tokens.spacing[4]). */
    protected static final int SIDEBAR_DEFAULT_WIDTH = Tokens.SPACING[6] * 5 + Tokens.SPACING[4];

    private ColorRole tint = ColorRole.MIST;
    private ColorRole pair = Tokens.tintPair(ColorRole.MIST);
    private int gap;
    private int paddingBlock;
    private int paddingInline;

    protected AetherLayoutShell(AetherTheme theme, int paddingBlock, int paddingInline, int gap) {
        super(theme);
        this.paddingBlock = requireNonNegative(paddingBlock, "paddingBlock");
        this.paddingInline = requireNonNegative(paddingInline, "paddingInline");
        this.gap = requireNonNegative(gap, "gap");
        setLayout(null);
        updatePadding();
    }

    private static int requireNonNegative(int value, String name) {
        if (value < 0) {
            throw new IllegalArgumentException(name + " must be >= 0, got " + value);
        }
        return value;
    }

    public ColorRole tint() {
        return tint;
    }

    public ColorRole pair() {
        return pair;
    }

    public void setTint(ColorRole tint) {
        this.tint = Objects.requireNonNull(tint, "tint");
        this.pair = Tokens.tintPair(tint);
        repaint();
    }

    public void setTintPair(ColorRole tint, ColorRole pair) {
        this.tint = Objects.requireNonNull(tint, "tint");
        this.pair = Objects.requireNonNull(pair, "pair");
        repaint();
    }

    public int gap() {
        return gap;
    }

    public void setGap(int gap) {
        this.gap = requireNonNegative(gap, "gap");
        revalidate();
        repaint();
    }

    public int paddingBlock() {
        return paddingBlock;
    }

    public int paddingInline() {
        return paddingInline;
    }

    public void setPadding(int padding) {
        setPadding(padding, padding);
    }

    public void setPadding(int paddingBlock, int paddingInline) {
        this.paddingBlock = requireNonNegative(paddingBlock, "paddingBlock");
        this.paddingInline = requireNonNegative(paddingInline, "paddingInline");
        updatePadding();
        revalidate();
        repaint();
    }

    private void updatePadding() {
        int chrome = AetherPainter.CARD_CHROME;
        setBorder(BorderFactory.createEmptyBorder(
                paddingBlock + chrome, paddingInline + chrome,
                paddingBlock + chrome, paddingInline + chrome));
    }

    protected List<Component> visibleChildren() {
        List<Component> visible = new ArrayList<>();
        for (Component child : getComponents()) {
            if (child.isVisible()) {
                visible.add(child);
            }
        }
        return visible;
    }

    /** Horizontal wrap layout matching Web flex-wrap with centered row alignment. */
    protected void layoutRowWrap() {
        Insets in = getInsets();
        int left = in.left;
        int top = in.top;
        int available = Math.max(0, getWidth() - in.left - in.right);
        List<List<Component>> rows = new ArrayList<>();
        List<Integer> rowHeights = new ArrayList<>();
        List<Component> row = new ArrayList<>();
        int rowWidth = 0;
        int rowHeight = 0;
        for (Component child : visibleChildren()) {
            Dimension pref = child.getPreferredSize();
            int needed = row.isEmpty() ? pref.width : gap + pref.width;
            if (!row.isEmpty() && rowWidth + needed > available) {
                rows.add(row);
                rowHeights.add(rowHeight);
                row = new ArrayList<>();
                rowWidth = 0;
                rowHeight = 0;
                needed = pref.width;
            }
            row.add(child);
            rowWidth += needed;
            rowHeight = Math.max(rowHeight, pref.height);
        }
        if (!row.isEmpty()) {
            rows.add(row);
            rowHeights.add(rowHeight);
        }
        int y = top;
        for (int r = 0; r < rows.size(); r++) {
            int x = left;
            int height = rowHeights.get(r);
            for (Component child : rows.get(r)) {
                Dimension pref = child.getPreferredSize();
                child.setBounds(x, y + Math.max(0, (height - pref.height) / 2),
                        pref.width, pref.height);
                x += pref.width + gap;
            }
            y += height + gap;
        }
    }

    /** Vertical stretch layout matching Web sidebar flex-column stretch. */
    protected void layoutColumnStretch() {
        Insets in = getInsets();
        int contentWidth = Math.max(0, getWidth() - in.left - in.right);
        int y = in.top;
        for (Component child : visibleChildren()) {
            Dimension pref = child.getPreferredSize();
            child.setBounds(in.left, y, contentWidth, pref.height);
            y += pref.height + gap;
        }
    }

    protected Dimension preferredRow(int minSurfaceHeight) {
        int contentWidth = 0;
        int contentHeight = 0;
        int count = 0;
        for (Component child : visibleChildren()) {
            Dimension pref = child.getPreferredSize();
            if (count > 0) {
                contentWidth += gap;
            }
            contentWidth += pref.width;
            contentHeight = Math.max(contentHeight, pref.height);
            count++;
        }
        int surfaceWidth = contentWidth + paddingInline * 2;
        int surfaceHeight = Math.max(minSurfaceHeight, contentHeight + paddingBlock * 2);
        int chrome = AetherPainter.CARD_CHROME;
        return new Dimension(surfaceWidth + chrome * 2, surfaceHeight + chrome * 2);
    }

    protected void paintShellSurface(Graphics2D g2, int width, int height) {
        if (width <= 0 || height <= 0 || !isContainerSurfaceVisible()) {
            return;
        }
        SurfaceStyle style = resolveSurfaceStyle();
        Palette palette = palette();
        double radius = effectiveRadius(RadiusShape.PANEL);
        RoundRectangle2D.Double shape = AetherPainter.insetRounded(
                new Rectangle2D.Double(0, 0, width, height), AetherPainter.CARD_CHROME, radius);
        if (shape.getWidth() <= 0 || shape.getHeight() <= 0) {
            return;
        }
        AetherPainter.paintShadows(g2, shape, radius,
                Tokens.shadows(theme().themeMode()), theme());
        AetherPainter.paintGlassSurface(g2, shape, theme(), style,
                palette.color(ColorRole.SURFACE), palette.color(tint), palette.color(pair),
                style.fillOpacity(), true);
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
        paintShellSurface(g2, width, height);
        g2.dispose();
    }
}
