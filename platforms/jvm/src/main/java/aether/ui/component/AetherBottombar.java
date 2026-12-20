/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.token.AetherTheme;

import java.awt.Dimension;

/**
 * Bottom bar layout shell aligned with Web {@code .ae-bottombar}: horizontal, wrapping row of
 * children with centered rows, 12px block / 16px inline padding, 12px gap, 56px minimum
 * surface height and PANEL radius. Hosts typically place it at the bottom of their layout.
 * Container surface follows ContainerMode (OFF by default).
 */
public class AetherBottombar extends AetherLayoutShell {
    private static final long serialVersionUID = 1L;

    public AetherBottombar(AetherTheme theme) {
        super(theme, BAR_PADDING_BLOCK, BAR_PADDING_INLINE, DEFAULT_GAP);
        getAccessibleContext().setAccessibleName("Bottom bar");
        getAccessibleContext().setAccessibleDescription("Aether bottom bar layout shell");
    }

    @Override
    public void doLayout() {
        layoutRowWrap();
    }

    @Override
    public Dimension getPreferredSize() {
        return preferredRow(BAR_MIN_HEIGHT);
    }
}
