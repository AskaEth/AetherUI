/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui;

import aether.ui.component.AetherComponent;
import aether.ui.token.AetherTheme;
import aether.ui.token.Tokens;

import java.awt.Component;
import java.awt.Container;

/** Library entry point: version metadata and theme application helpers. */
public final class Aether {
    public static final String LIBRARY_VERSION = "0.1.0";
    public static final String DESIGN_LANGUAGE_VERSION = Tokens.VERSION;

    private Aether() {}

    public static AetherTheme defaultTheme() {
        return AetherTheme.defaults();
    }

    /** Applies the theme to every Aether component in the tree and repaints the root. */
    public static void applyTheme(Component root, AetherTheme theme) {
        apply(root, theme);
        root.revalidate();
        root.repaint();
    }

    private static void apply(Component component, AetherTheme theme) {
        if (component instanceof AetherComponent aether) {
            aether.setTheme(theme);
        }
        if (component instanceof Container container) {
            for (Component child : container.getComponents()) {
                apply(child, theme);
            }
        }
    }
}
