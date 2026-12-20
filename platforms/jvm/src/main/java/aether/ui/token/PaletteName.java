/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

/** Five paired palettes from tokens.json paletteApi.values / palettes. */
public enum PaletteName {
    DEFAULT("default", "蓝白粉"),
    ICE("ice", "冰雾蓝"),
    BLUSH("blush", "粉紫雾"),
    TWILIGHT("twilight", "红蓝暮光"),
    MIDNIGHT("midnight", "深夜蓝粉");

    private final String key;
    private final String label;

    PaletteName(String key, String label) {
        this.key = key;
        this.label = label;
    }

    public String key() {
        return key;
    }

    public String label() {
        return label;
    }

    /** Unknown or omitted palette names resolve to the default palette (paletteApi.unknownValue). */
    public static PaletteName fromKey(String key) {
        if (key != null) {
            for (PaletteName palette : values()) {
                if (palette.key.equalsIgnoreCase(key)) {
                    return palette;
                }
            }
        }
        return DEFAULT;
    }
}
