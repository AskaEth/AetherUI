/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.token;

import java.awt.Color;
import java.util.EnumMap;
import java.util.Map;

/**
 * Immutable semantic palette resolved from tokens.palettes[palette][theme].
 */
public final class Palette {
    private static final Map<PaletteName, Map<ThemeMode, Palette>> CACHE = buildCache();

    private final PaletteName name;
    private final ThemeMode mode;
    private final Map<ColorRole, Color> colours;

    private Palette(PaletteName name, ThemeMode mode, Map<ColorRole, Color> colours) {
        this.name = name;
        this.mode = mode;
        this.colours = colours;
    }

    private static Map<PaletteName, Map<ThemeMode, Palette>> buildCache() {
        Map<PaletteName, Map<ThemeMode, Palette>> cache = new EnumMap<>(PaletteName.class);
        for (PaletteName name : PaletteName.values()) {
            Map<ThemeMode, Palette> byMode = new EnumMap<>(ThemeMode.class);
            for (ThemeMode mode : ThemeMode.values()) {
                Map<ColorRole, Color> map = new EnumMap<>(ColorRole.class);
                for (ColorRole role : ColorRole.values()) {
                    map.put(role, new Color(PaletteValues.rgb(name, mode, role), true));
                }
                byMode.put(mode, new Palette(name, mode, map));
            }
            cache.put(name, byMode);
        }
        return cache;
    }

    public static Palette of(PaletteName name, ThemeMode mode) {
        return CACHE.get(name).get(mode);
    }

    public PaletteName name() {
        return name;
    }

    public ThemeMode mode() {
        return mode;
    }

    public Color color(ColorRole role) {
        return colours.get(role);
    }
}
