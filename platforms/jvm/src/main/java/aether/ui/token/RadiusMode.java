/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

/** Global and local radius grade: default / subtle / none (tokens.radiusModes). */
public enum RadiusMode {
    DEFAULT("default"),
    SUBTLE("subtle"),
    NONE("none");

    private final String key;

    RadiusMode(String key) {
        this.key = key;
    }

    public String key() {
        return key;
    }

    public static RadiusMode fromKey(String key) {
        if (key != null) {
            for (RadiusMode mode : values()) {
                if (mode.key.equalsIgnoreCase(key)) {
                    return mode;
                }
            }
        }
        return DEFAULT;
    }
}
