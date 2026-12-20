/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

import java.util.HashMap;
import java.util.Map;

/**
 * Semantic colour roles shared across platforms.
 * JSON keys mirror foundations/tokens.json palettes.*.{light,dark} field names.
 */
public enum ColorRole {
    BG("bg"),
    SURFACE("surface"),
    TEXT("text"),
    MUTED("muted"),
    BORDER("border"),
    LINE("line"),
    PRIMARY("primary"),
    ON_PRIMARY("onPrimary"),
    SOFT("soft"),
    ACCENT("accent"),
    SUCCESS("success"),
    SUCCESS_SOFT("successSoft"),
    WARNING("warning"),
    WARNING_SOFT("warningSoft"),
    DANGER("danger"),
    DANGER_SOFT("dangerSoft"),
    ON_DANGER("onDanger"),
    MIST("mist"),
    IRIS("iris"),
    PEACH("peach"),
    MINT("mint"),
    ACTION_TINT("actionTint"),
    DATA_BLUE("dataBlue"),
    DATA_ROSE("dataRose"),
    DATA_TEAL("dataTeal"),
    DATA_SLATE("dataSlate");

    private static final Map<String, ColorRole> BY_KEY = new HashMap<>();

    static {
        for (ColorRole role : values()) {
            BY_KEY.put(role.jsonKey, role);
        }
    }

    private final String jsonKey;

    ColorRole(String jsonKey) {
        this.jsonKey = jsonKey;
    }

    public String jsonKey() {
        return jsonKey;
    }

    public static ColorRole fromJsonKey(String key) {
        ColorRole role = BY_KEY.get(key);
        if (role == null) {
            throw new IllegalArgumentException("Unknown colour role: " + key);
        }
        return role;
    }
}
