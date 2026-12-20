/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

/**
 * Container surface switch aligned with the shared Web {@code data-ae-container} semantics
 * (docs/design-language.md): OFF by default, ON paints the container shell. Only container
 * components consult this axis; controls and overlay surfaces keep their own appearance.
 */
public enum ContainerMode {
    OFF("off"),
    ON("on");

    private final String key;

    ContainerMode(String key) {
        this.key = key;
    }

    public String key() {
        return key;
    }

    public boolean isOn() {
        return this == ON;
    }

    public static ContainerMode fromKey(String key) {
        if (key != null) {
            for (ContainerMode mode : values()) {
                if (mode.key.equalsIgnoreCase(key)) {
                    return mode;
                }
            }
        }
        return OFF;
    }
}
