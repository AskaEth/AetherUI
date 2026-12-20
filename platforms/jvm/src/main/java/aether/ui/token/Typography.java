/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

import java.awt.Font;
import java.util.List;

/**
 * Typography roles from tokens.typography.
 * The CSS candidate stack maps to the JDK logical "SansSerif" font, which resolves
 * to the host UI sans-serif and falls back for CJK glyphs through the JVM font config.
 * Java logical fonts expose plain/bold faces, so weights >= 600 map to BOLD and lighter weights to PLAIN.
 */
public final class Typography {
    public static final List<String> FONT_CANDIDATES = List.of(
            "system-ui", "-apple-system", "Segoe UI", "PingFang SC", "Microsoft YaHei", "sans-serif");
    public static final String JAVA_FONT_FAMILY = Font.SANS_SERIF;

    public enum Role {
        DISPLAY(40, 52, 700),
        PAGE_TITLE(28, 38, 650),
        SECTION_TITLE(20, 28, 650),
        BODY(16, 26, 400),
        CONTROL(14, 20, 500),
        CAPTION(12, 18, 400);

        private final int size;
        private final int lineHeight;
        private final int weight;

        Role(int size, int lineHeight, int weight) {
            this.size = size;
            this.lineHeight = lineHeight;
            this.weight = weight;
        }

        public int size() {
            return size;
        }

        public int lineHeight() {
            return lineHeight;
        }

        public int weight() {
            return weight;
        }

        public Font font() {
            int style = weight >= 600 ? Font.BOLD : Font.PLAIN;
            return new Font(JAVA_FONT_FAMILY, style, size);
        }

        public Font font(int style) {
            return new Font(JAVA_FONT_FAMILY, style, size);
        }
    }

    private Typography() {}

    public static Font font(Role role) {
        return role.font();
    }

    public static Font bold(Role role) {
        return role.font(Font.BOLD);
    }
}
