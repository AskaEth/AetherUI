/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

/** Layout density (tokens.density): control height and card padding in logical units. */
public enum Density {
    COMPACT("compact", 36, 16),
    COMFORTABLE("comfortable", 40, 24),
    SPACIOUS("spacious", 44, 32);

    private final String key;
    private final int controlHeight;
    private final int cardPadding;

    Density(String key, int controlHeight, int cardPadding) {
        this.key = key;
        this.controlHeight = controlHeight;
        this.cardPadding = cardPadding;
    }

    public String key() {
        return key;
    }

    public int controlHeight() {
        return controlHeight;
    }

    public int cardPadding() {
        return cardPadding;
    }

    public static Density fromKey(String key) {
        if (key != null) {
            for (Density density : values()) {
                if (density.key.equalsIgnoreCase(key)) {
                    return density;
                }
            }
        }
        return COMFORTABLE;
    }
}
