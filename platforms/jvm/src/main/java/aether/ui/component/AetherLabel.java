/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.render.AetherPainter;
import aether.ui.token.AetherTheme;
import aether.ui.token.ColorRole;
import aether.ui.token.Typography;

import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.geom.Rectangle2D;
import java.util.Objects;

/** Convenience text component using Aether typography roles and semantic text colours. */
public class AetherLabel extends AetherComponent {
    private static final long serialVersionUID = 1L;
    private String text;
    private Typography.Role role;
    private ColorRole colorRole;
    private boolean bold;

    public AetherLabel(AetherTheme theme, String text) {
        this(theme, text, Typography.Role.BODY, ColorRole.TEXT);
    }

    public AetherLabel(AetherTheme theme, String text, Typography.Role role, ColorRole colorRole) {
        super(theme);
        this.text = Objects.requireNonNullElse(text, "");
        this.role = Objects.requireNonNull(role, "role");
        this.colorRole = Objects.requireNonNull(colorRole, "colorRole");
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

    public Typography.Role role() {
        return role;
    }

    public void setRole(Typography.Role role) {
        this.role = Objects.requireNonNull(role, "role");
        revalidate();
        repaint();
    }

    public ColorRole colorRole() {
        return colorRole;
    }

    public void setColorRole(ColorRole colorRole) {
        this.colorRole = Objects.requireNonNull(colorRole, "colorRole");
        repaint();
    }

    public boolean isBold() {
        return bold;
    }

    public void setBold(boolean bold) {
        this.bold = bold;
        repaint();
    }

    private Font font() {
        return bold ? Typography.bold(role) : role.font();
    }

    @Override
    public Dimension getPreferredSize() {
        FontMetrics fm = getFontMetrics(font());
        return new Dimension(fm.stringWidth(text) + 4, Math.max(role.lineHeight(), fm.getHeight()));
    }

    @Override
    protected void paintComponent(Graphics g) {
        super.paintComponent(g);
        if (getWidth() <= 0 || getHeight() <= 0) {
            return;
        }
        Graphics2D g2 = (Graphics2D) g.create();
        AetherPainter.enableQuality(g2);
        AetherPainter.drawTextLeft(g2, text, font(), color(colorRole), 2,
                new Rectangle2D.Double(0, 0, getWidth(), getHeight()), true);
        g2.dispose();
    }
}
