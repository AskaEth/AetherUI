/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.render.AetherPainter;
import aether.ui.token.AetherTheme;

import java.awt.Component;
import java.awt.Dimension;

/**
 * Vertical sidebar layout shell aligned with Web {@code .ae-sidebar}: stacked, stretched
 * children with 16px padding, 12px gap, 264px default width and PANEL radius.
 * Container surface follows ContainerMode (OFF by default).
 */
public class AetherSidebar extends AetherLayoutShell {
    private static final long serialVersionUID = 1L;
    private int sidebarWidth = SIDEBAR_DEFAULT_WIDTH;

    public AetherSidebar(AetherTheme theme) {
        super(theme, SIDEBAR_PADDING, SIDEBAR_PADDING, DEFAULT_GAP);
        getAccessibleContext().setAccessibleName("Sidebar");
        getAccessibleContext().setAccessibleDescription("Aether sidebar layout shell");
    }

    public int sidebarWidth() {
        return sidebarWidth;
    }

    public void setSidebarWidth(int width) {
        if (width < 0) {
            throw new IllegalArgumentException("sidebarWidth must be >= 0, got " + width);
        }
        this.sidebarWidth = width;
        revalidate();
        repaint();
    }

    @Override
    public void doLayout() {
        layoutColumnStretch();
    }

    @Override
    public Dimension getPreferredSize() {
        int maxChildWidth = 0;
        int contentHeight = 0;
        int count = 0;
        for (Component child : visibleChildren()) {
            Dimension pref = child.getPreferredSize();
            maxChildWidth = Math.max(maxChildWidth, pref.width);
            if (count > 0) {
                contentHeight += gap();
            }
            contentHeight += pref.height;
            count++;
        }
        int surfaceWidth = Math.max(sidebarWidth, maxChildWidth + paddingInline() * 2);
        int surfaceHeight = contentHeight + paddingBlock() * 2;
        int chrome = AetherPainter.CARD_CHROME;
        return new Dimension(surfaceWidth + chrome * 2, surfaceHeight + chrome * 2);
    }
}
