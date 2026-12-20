/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

import java.util.Collections;
import java.util.EnumMap;
import java.util.HashMap;
import java.util.Map;

/**
 * Palette colour tables generated from foundations/tokens.json (version 0.1.0).
 * Sources: tokens.palettes[palette][theme] for the five paired palettes and light/dark themes.
 */
final class PaletteValues {
    private static final String[] ROLES = {
        "bg", "surface", "text", "muted", "border", "line", "primary", "onPrimary",
        "soft", "accent", "success", "successSoft", "warning", "warningSoft", "danger", "dangerSoft",
        "onDanger", "mist", "iris", "peach", "mint", "actionTint", "dataBlue", "dataRose",
        "dataTeal", "dataSlate"
    };

    /** Flat key/value pairs in ROLES order: default/light, default/dark, ice/light, ... */
    private static final String[][] RAW = {
        // default / light
        {
            "bg", "#f8fbfd", "surface", "#ffffff", "text", "#202b3b", "muted", "#334256",
            "border", "#dce6ef", "line", "#43556a", "primary", "#20577f", "onPrimary", "#ffffff",
            "soft", "#edf5fa", "accent", "#77324e", "success", "#07553d", "successSoft", "#eaf6f0",
            "warning", "#693900", "warningSoft", "#fff4df", "danger", "#891939", "dangerSoft", "#fff0f2",
            "onDanger", "#ffffff", "mist", "#cbe7f5", "iris", "#e5dff0", "peach", "#f3d5de",
            "mint", "#d6eaf2", "actionTint", "#042a53", "dataBlue", "#245f91", "dataRose", "#98425e",
            "dataTeal", "#1e6a62", "dataSlate", "#53506f"
        },
        // default / dark
        {
            "bg", "#0d1219", "surface", "#151d27", "text", "#edf3f8", "muted", "#dce7f1",
            "border", "#354452", "line", "#c1d5e7", "primary", "#b3daff", "onPrimary", "#091b2a",
            "soft", "#1d2b37", "accent", "#ffcfdd", "success", "#83d8b6", "successSoft", "#18372e",
            "warning", "#f2c77f", "warningSoft", "#3c3020", "danger", "#ffa9b7", "dangerSoft", "#40232b",
            "onDanger", "#34151c", "mist", "#28536c", "iris", "#393746", "peach", "#563341",
            "mint", "#273f51", "actionTint", "#d3edff", "dataBlue", "#a7d2fa", "dataRose", "#f0afc7",
            "dataTeal", "#96d9ca", "dataSlate", "#c5c2e5"
        },
        // ice / light
        {
            "bg", "#f7fbfd", "surface", "#ffffff", "text", "#202b3b", "muted", "#334256",
            "border", "#dce6ef", "line", "#43556a", "primary", "#145970", "onPrimary", "#ffffff",
            "soft", "#eaf4f9", "accent", "#114b62", "success", "#07553d", "successSoft", "#eaf6f0",
            "warning", "#693900", "warningSoft", "#fff4df", "danger", "#891939", "dangerSoft", "#fff0f2",
            "onDanger", "#ffffff", "mist", "#c5e7f5", "iris", "#dce7f0", "peach", "#ecdde2",
            "mint", "#d6eaf2", "actionTint", "#002f43", "dataBlue", "#195c78", "dataRose", "#98536a",
            "dataTeal", "#276b71", "dataSlate", "#4c5e70"
        },
        // ice / dark
        {
            "bg", "#0c131a", "surface", "#151d27", "text", "#edf3f8", "muted", "#dce7f1",
            "border", "#354452", "line", "#c1d5e7", "primary", "#a4e0f6", "onPrimary", "#091b2a",
            "soft", "#1a2c37", "accent", "#b8edff", "success", "#83d8b6", "successSoft", "#18372e",
            "warning", "#f2c77f", "warningSoft", "#3c3020", "danger", "#ffa9b7", "dangerSoft", "#40232b",
            "onDanger", "#34151c", "mist", "#24566f", "iris", "#303d48", "peach", "#46343a",
            "mint", "#273f51", "actionTint", "#cff7ff", "dataBlue", "#a6e3f4", "dataRose", "#f1b9cd",
            "dataTeal", "#98ddd5", "dataSlate", "#bfd0df"
        },
        // blush / light
        {
            "bg", "#fcf9fb", "surface", "#ffffff", "text", "#202b3b", "muted", "#334256",
            "border", "#dce6ef", "line", "#43556a", "primary", "#843859", "onPrimary", "#ffffff",
            "soft", "#f7eef3", "accent", "#603a73", "success", "#07553d", "successSoft", "#eaf6f0",
            "warning", "#693900", "warningSoft", "#fff4df", "danger", "#891939", "dangerSoft", "#fff0f2",
            "onDanger", "#ffffff", "mist", "#d6e7f2", "iris", "#e8d8e5", "peach", "#f2d5e0",
            "mint", "#d6eaf2", "actionTint", "#4b0d2c", "dataBlue", "#3c6280", "dataRose", "#793c60",
            "dataTeal", "#8a574d", "dataSlate", "#594b71"
        },
        // blush / dark
        {
            "bg", "#151116", "surface", "#1d1720", "text", "#f6edf3", "muted", "#e6dbe3",
            "border", "#493847", "line", "#d4c0d0", "primary", "#fac3db", "onPrimary", "#32121f",
            "soft", "#30232d", "accent", "#e8ceff", "success", "#83d8b6", "successSoft", "#18372e",
            "warning", "#f2c77f", "warningSoft", "#3c3020", "danger", "#ffa9b7", "dangerSoft", "#40232b",
            "onDanger", "#34151c", "mist", "#314958", "iris", "#493747", "peach", "#593448",
            "mint", "#273f51", "actionTint", "#ffe1f0", "dataBlue", "#b5d9f4", "dataRose", "#efb5d1",
            "dataTeal", "#f0c3a1", "dataSlate", "#d2c0e6"
        },
        // twilight / light
        {
            "bg", "#fafafc", "surface", "#ffffff", "text", "#202b3b", "muted", "#334256",
            "border", "#dce6ef", "line", "#43556a", "primary", "#2b5080", "onPrimary", "#ffffff",
            "soft", "#eef1f7", "accent", "#832a35", "success", "#07553d", "successSoft", "#eaf6f0",
            "warning", "#693900", "warningSoft", "#fff4df", "danger", "#891939", "dangerSoft", "#fff0f2",
            "onDanger", "#ffffff", "mist", "#cedced", "iris", "#e4e0eb", "peach", "#f0d9dd",
            "mint", "#d6eaf2", "actionTint", "#14285b", "dataBlue", "#285789", "dataRose", "#994149",
            "dataTeal", "#3e6d66", "dataSlate", "#564d76"
        },
        // twilight / dark
        {
            "bg", "#101219", "surface", "#171923", "text", "#f0f2f8", "muted", "#dce0ed",
            "border", "#3b4051", "line", "#bdc7df", "primary", "#b2ceff", "onPrimary", "#102036",
            "soft", "#242b39", "accent", "#ffcbc7", "success", "#83d8b6", "successSoft", "#18372e",
            "warning", "#f2c77f", "warningSoft", "#3c3020", "danger", "#ffa9b7", "dangerSoft", "#40232b",
            "onDanger", "#34151c", "mist", "#354b67", "iris", "#383744", "peach", "#56313c",
            "mint", "#273f51", "actionTint", "#d9e8ff", "dataBlue", "#adcbf3", "dataRose", "#ffc2bc",
            "dataTeal", "#9fe0d3", "dataSlate", "#d0c8ee"
        },
        // midnight / light
        {
            "bg", "#f7f9fc", "surface", "#ffffff", "text", "#202b3b", "muted", "#334256",
            "border", "#dce6ef", "line", "#43556a", "primary", "#214569", "onPrimary", "#ffffff",
            "soft", "#ecf1f6", "accent", "#743049", "success", "#07553d", "successSoft", "#eaf6f0",
            "warning", "#693900", "warningSoft", "#fff4df", "danger", "#891939", "dangerSoft", "#fff0f2",
            "onDanger", "#ffffff", "mist", "#cfdfed", "iris", "#dfdde8", "peach", "#f0d6df",
            "mint", "#d6eaf2", "actionTint", "#0c2240", "dataBlue", "#294e78", "dataRose", "#934259",
            "dataTeal", "#286b66", "dataSlate", "#56516c"
        },
        // midnight / dark
        {
            "bg", "#090d13", "surface", "#121820", "text", "#f0f3f8", "muted", "#dce4ed",
            "border", "#333e4a", "line", "#bdcad8", "primary", "#ffbcd5", "onPrimary", "#2a1320",
            "soft", "#182530", "accent", "#bbdfff", "success", "#83d8b6", "successSoft", "#18372e",
            "warning", "#f2c77f", "warningSoft", "#3c3020", "danger", "#ffa9b7", "dangerSoft", "#40232b",
            "onDanger", "#34151c", "mist", "#23465f", "iris", "#302f3b", "peach", "#4d2c39",
            "mint", "#273f51", "actionTint", "#ffe0ec", "dataBlue", "#b5d9f4", "dataRose", "#f4bad2",
            "dataTeal", "#9fdfcf", "dataSlate", "#d0c4e8"
        },
    };

    private static final Map<String, Map<ColorRole, Integer>> TABLE = buildTable();

    private PaletteValues() {}

    private static Map<String, Map<ColorRole, Integer>> buildTable() {
        if (RAW.length != PaletteName.values().length * ThemeMode.values().length) {
            throw new IllegalStateException("Palette table size mismatch");
        }
        Map<String, Map<ColorRole, Integer>> table = new HashMap<>();
        int idx = 0;
        for (PaletteName palette : PaletteName.values()) {
            for (ThemeMode theme : ThemeMode.values()) {
                String[] flat = RAW[idx++];
                if (flat.length != ROLES.length * 2) {
                    throw new IllegalStateException("Palette entry size mismatch for " + palette.key() + "/" + theme.key());
                }
                Map<ColorRole, Integer> colours = new EnumMap<>(ColorRole.class);
                for (int i = 0; i < ROLES.length; i++) {
                    if (!ROLES[i].equals(flat[i * 2])) {
                        throw new IllegalStateException("Palette role order mismatch for " + palette.key() + "/" + theme.key());
                    }
                    String hex = flat[i * 2 + 1];
                    if (hex.length() != 7 || hex.charAt(0) != '#') {
                        throw new IllegalStateException("Invalid palette colour " + hex);
                    }
                    ColorRole role = ColorRole.fromJsonKey(ROLES[i]);
                    colours.put(role, 0xFF000000 | Integer.parseInt(hex.substring(1), 16));
                }
                table.put(palette.key() + "/" + theme.key(), Collections.unmodifiableMap(colours));
            }
        }
        return Collections.unmodifiableMap(table);
    }

    static int rgb(PaletteName palette, ThemeMode theme, ColorRole role) {
        return TABLE.get(palette.key() + "/" + theme.key()).get(role);
    }
}
