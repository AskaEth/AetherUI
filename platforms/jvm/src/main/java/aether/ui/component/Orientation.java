/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

/**
 * Shared layout orientation for tabs and grouped selection controls, aligned with Web
 * {@code data-ae-orientation="horizontal" | "vertical"}. Horizontal is the default so
 * existing layouts keep their row direction.
 */
public enum Orientation {
    HORIZONTAL("horizontal"),
    VERTICAL("vertical");

    private final String key;

    Orientation(String key) {
        this.key = key;
    }

    public String key() {
        return key;
    }

    public boolean vertical() {
        return this == VERTICAL;
    }

    public static Orientation fromKey(String key) {
        return key != null && key.trim().toLowerCase().equals("vertical") ? VERTICAL : HORIZONTAL;
    }
}
