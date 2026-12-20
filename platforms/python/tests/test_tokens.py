# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

import ast
import json
import math
import os
import sys
import unittest

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

import aether_ui as A
from aether_ui import (
    AMBIENT_BLUR_REFERENCE,
    AMBIENT_WASH_END,
    AMBIENT_WASH_MIDDLE,
    AMBIENT_WASH_START,
    CONTROL_GLASS_ACTION_OPACITY,
    CONTROL_GLASS_STATUS_OPACITY,
    CONTROL_GLASS_TRACK_OPACITY,
    DESIGN_LANGUAGE_NAME,
    DESIGN_LANGUAGE_VERSION,
    FONT_CANDIDATES,
    HIGHLIGHT_END,
    LIBRARY_VERSION,
    LIGHTING_SOURCE,
    MOTION_EASE,
    MOTION_FAST_MS,
    MOTION_PRESS_DURATION,
    MOTION_PRESS_SCALE,
    MOTION_REDUCED_MS,
    MOTION_RELEASE_EASE,
    MOTION_SLOW_MS,
    NESTED_MAX_DEPTH,
    RADIUS_LG,
    RADIUS_MD,
    RADIUS_NONE,
    RADIUS_SM,
    RADIUS_SUBTLE_CONTROL,
    RADIUS_SUBTLE_MICRO,
    RADIUS_SUBTLE_PANEL,
    RADIUS_XL,
    REDUCED_BLUR,
    REDUCED_FILL_OPACITY,
    SPACING,
    BadgeTone,
    ButtonVariant,
    ColorRole,
    ContainerMode,
    Density,
    PaletteName,
    RadiusMode,
    RadiusShape,
    SurfaceMode,
    ThemeMode,
    TransparencyLevel,
    TypographyRole,
    action_ink,
    color_role_from_json_key,
    container_mode_from_key,
    danger_ink,
    density_from_key,
    highlight_color,
    highlight_opacity,
    motion_fast_ms_for,
    motion_press_duration_for,
    motion_press_scale_for,
    motion_slow_ms_for,
    nested_mix,
    nested_tint,
    palette_color,
    palette_name_from_key,
    parse_hex,
    radius_mode_from_key,
    resolve_container_mode,
    resolve_surface,
    shadow_directional,
    shadows,
    shadows_float,
    surface_mode_from_key,
    theme_mode_from_key,
    tint_pair,
    track_ink,
    transparency_level_from_key,
)

TOKENS_PATH = os.path.join(
    os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "foundations", "tokens.json"
)

PALETTE_ORDER = [
    PaletteName.DEFAULT,
    PaletteName.ICE,
    PaletteName.BLUSH,
    PaletteName.TWILIGHT,
    PaletteName.MIDNIGHT,
]


def _get(node, *keys):
    for key in keys:
        node = node[key]
    return node


class TokenAlignmentTest(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        with open(TOKENS_PATH, encoding="utf-8") as handle:
            cls.tokens = json.load(handle)

    def check_str(self, label, got, want):
        self.assertEqual(got, want, f"{label}: got {got!r}, want {want!r}")

    def check_int(self, label, got, want):
        self.assertEqual(got, want, f"{label}: got {got}, want {want}")

    def check_close(self, label, got, want):
        self.assertAlmostEqual(got, want, places=9, msg=f"{label}: got {got}, want {want}")

    def check_color(self, label, got, want_hex):
        self.assertEqual(got, parse_hex(want_hex), f"{label}: got {got}, want {want_hex}")

    def check_shadows(self, label, raw, specs):
        self.assertEqual(len(raw), len(specs), label)
        for index, item in enumerate(raw):
            spec = specs[index]
            self.check_close(label + ".x", spec.x, item["x"])
            self.check_close(label + ".y", spec.y, item["y"])
            self.check_close(label + ".blur", spec.blur, item["blur"])
            self.check_close(label + ".spread", spec.spread, item["spread"])
            self.check_close(label + ".opacity", spec.opacity, item["opacity"])
            self.check_color(label + ".color", spec.color, item["color"])

    def check_curve(self, label, got, raw):
        self.assertEqual(len(got), len(raw), label)
        for index, value in enumerate(raw):
            self.check_close(label, got[index], value)

    def test_name_version_defaults(self):
        tokens = self.tokens
        self.check_str("tokens.name", DESIGN_LANGUAGE_NAME, tokens["name"])
        self.check_str("tokens.version", DESIGN_LANGUAGE_VERSION, tokens["version"])
        self.assertEqual(LIBRARY_VERSION, "0.1.0")
        self.assertEqual(A.__version__, LIBRARY_VERSION)

        defaults = tokens["defaults"]
        self.assertEqual(theme_mode_from_key(defaults["theme"]), ThemeMode.LIGHT)
        self.assertEqual(palette_name_from_key(defaults["palette"]), PaletteName.DEFAULT)
        self.assertEqual(density_from_key(defaults["density"]), Density.COMFORTABLE)
        self.assertEqual(surface_mode_from_key(defaults["surface"]), SurfaceMode.FROSTED)
        self.assertEqual(
            transparency_level_from_key(defaults["transparency"]), TransparencyLevel.MICA
        )
        self.assertEqual(radius_mode_from_key(defaults["radius"]), RadiusMode.DEFAULT)
        theme = A.default_theme()
        self.assertEqual(theme.theme_mode, ThemeMode.LIGHT)
        self.assertEqual(theme.palette_name, PaletteName.DEFAULT)
        self.assertEqual(theme.density, Density.COMFORTABLE)
        self.assertEqual(theme.surface_mode, SurfaceMode.FROSTED)
        self.assertEqual(theme.transparency_level, TransparencyLevel.MICA)
        self.assertEqual(theme.radius_mode, RadiusMode.DEFAULT)
        self.assertEqual(theme.container_mode, ContainerMode.OFF)
        self.assertFalse(theme.backdrop_blur_available)
        self.assertEqual(defaults["material"], surface_mode_from_key(defaults["material"]).key)

    def test_themes_palettes_260_colors(self):
        tokens = self.tokens
        for mode in (ThemeMode.LIGHT, ThemeMode.DARK):
            key = mode.key
            colors = _get(tokens, "themes", key, "color")
            for role_key, value in colors.items():
                role, ok = color_role_from_json_key(role_key)
                self.assertTrue(ok, f"unknown colour role {role_key}")
                self.check_color(
                    f"themes.{key}.color.{role_key}",
                    palette_color(PaletteName.DEFAULT, mode, role),
                    value,
                )
            highlight = _get(tokens, "themes", key, "highlight")
            self.check_color(f"themes.{key}.highlight.color", highlight_color(mode), highlight["color"])
            self.check_close(f"themes.{key}.highlight.opacity", highlight_opacity(mode), highlight["opacity"])
            self.check_shadows(
                f"themes.{key}.shadow", _get(tokens, "themes", key, "shadow"), shadows(mode)
            )
            self.check_shadows(
                f"themes.{key}.shadowFloat",
                _get(tokens, "themes", key, "shadowFloat"),
                shadows_float(mode),
            )

        palettes = tokens["palettes"]
        self.assertEqual(len(A.PALETTE_HEX), 5)
        self.assertEqual(len(A.PALETTE_HEX[0]), 2)
        self.assertEqual(len(A.PALETTE_HEX[0][0]), 26)
        self.assertEqual(len(PALETTE_ORDER), 5)
        total = 0
        for name in PALETTE_ORDER:
            expected_label = _get(tokens, "palettes", name.key, "label")
            self.check_str(f"palettes.{name.key}.label", name.label, expected_label)
            for mode in (ThemeMode.LIGHT, ThemeMode.DARK):
                values = _get(palettes, name.key, mode.key)
                self.assertEqual(len(values), A.COLOR_ROLE_COUNT)
                for role in ColorRole:
                    role_key = A.color_role_json_key(role)
                    self.assertIn(role_key, values)
                    self.check_color(
                        f"palettes.{name.key}.{mode.key}.{role_key}",
                        palette_color(name, mode, role),
                        values[role_key],
                    )
                    total += 1
        self.assertEqual(total, 260)

        # paletteApi
        api = tokens["paletteApi"]
        self.assertEqual(list(api["values"]), [name.key for name in PALETTE_ORDER])
        self.assertEqual(api["default"], "default")
        self.assertEqual(api["unknownValue"], "default")
        self.assertEqual(list(api["themes"]), ["light", "dark"])
        self.assertTrue(api["themePaletteIndependent"])
        self.assertEqual(palette_name_from_key("unknown-palette"), PaletteName.DEFAULT)
        self.assertEqual(palette_name_from_key("ICE"), PaletteName.ICE)
        self.assertEqual(palette_name_from_key(""), PaletteName.DEFAULT)
        self.assertEqual(theme_mode_from_key("DARK"), ThemeMode.DARK)
        self.assertEqual(theme_mode_from_key("bogus"), ThemeMode.LIGHT)

    def test_radius_density_spacing(self):
        tokens = self.tokens
        radius = tokens["radius"]
        self.check_int("radius.sm", RADIUS_SM, radius["sm"])
        self.check_int("radius.md", RADIUS_MD, radius["md"])
        self.check_int("radius.lg", RADIUS_LG, radius["lg"])
        self.check_int("radius.xl", RADIUS_XL, radius["xl"])
        subtle = tokens["radiusModes"]["subtle"]
        self.check_int("radiusModes.subtle.panel", RADIUS_SUBTLE_PANEL, subtle["panel"])
        self.check_int("radiusModes.subtle.control", RADIUS_SUBTLE_CONTROL, subtle["control"])
        self.check_int("radiusModes.subtle.micro", RADIUS_SUBTLE_MICRO, subtle["micro"])
        self.check_int("radiusModes.none", RADIUS_NONE, tokens["radiusModes"]["none"])
        self.assertEqual(tokens["radiusModes"]["default"], "component")

        cases = [
            (RadiusShape.PANEL, RadiusMode.DEFAULT, 24),
            (RadiusShape.CONTROL, RadiusMode.DEFAULT, 12),
            (RadiusShape.MICRO, RadiusMode.DEFAULT, 8),
            (RadiusShape.PANEL, RadiusMode.SUBTLE, 10),
            (RadiusShape.CONTROL, RadiusMode.SUBTLE, 6),
            (RadiusShape.MICRO, RadiusMode.SUBTLE, 3),
            (RadiusShape.PANEL, RadiusMode.NONE, 0),
            (RadiusShape.CONTROL, RadiusMode.NONE, 0),
            (RadiusShape.MICRO, RadiusMode.NONE, 0),
        ]
        for shape, mode, expected in cases:
            self.check_int(f"RadiusShape.{mode.key}", shape.radius(mode), expected)
        self.assertEqual(radius_mode_from_key("subtle"), RadiusMode.SUBTLE)
        self.assertEqual(radius_mode_from_key("none"), RadiusMode.NONE)
        self.assertEqual(radius_mode_from_key("default"), RadiusMode.DEFAULT)
        self.assertEqual(radius_mode_from_key("bogus"), RadiusMode.DEFAULT)

        spacing = tokens["spacing"]
        self.assertEqual(tuple(spacing), SPACING)
        for entry in (Density.COMPACT, Density.COMFORTABLE, Density.SPACIOUS):
            item = tokens["density"][entry.key]
            self.check_int(f"density.{entry.key}.controlHeight", entry.control_height, item["controlHeight"])
            self.check_int(f"density.{entry.key}.cardPadding", entry.card_padding, item["cardPadding"])
        self.assertEqual(density_from_key("compact").control_height, 36)
        self.assertEqual(density_from_key("spacious").card_padding, 32)
        self.assertEqual(density_from_key("unknown"), Density.COMFORTABLE)

    def test_surface_modes_and_nested_layers(self):
        surface_modes = self.tokens["surfaceModes"]
        self.assertEqual(surface_modes["default"], SurfaceMode.FROSTED.key)
        self.assertEqual(surface_modes["attribute"], "data-ae-surface")
        self.assertEqual(surface_modes["element"], "html")
        self.assertEqual(surface_modes["values"], [m.key for m in SurfaceMode])
        for key in ("solid", "mica", "frosted", "ultra"):
            mode = surface_mode_from_key(key)
            self.assertEqual(mode.key, key)
            info = surface_modes["modes"][key]
            self.check_close(f"{key}.opacity.light", mode.opacity(ThemeMode.LIGHT), info["opacity"]["light"])
            self.check_close(f"{key}.opacity.dark", mode.opacity(ThemeMode.DARK), info["opacity"]["dark"])
            self.check_int(f"{key}.blur", mode.blur_radius, info["blur"])
            self.check_close(
                f"{key}.controlOpacity.action", mode.action_control_opacity, info["controlOpacity"]["action"]
            )
            self.check_close(
                f"{key}.controlOpacity.status", mode.status_control_opacity, info["controlOpacity"]["status"]
            )
            self.check_str(f"{key}.label.zh", mode.label_zh, info["label"]["zh"])
            self.check_str(f"{key}.label.en", mode.label_en, info["label"]["en"])
        self.assertEqual(surface_mode_from_key("unknown"), SurfaceMode.FROSTED)

        nested = surface_modes["nestedLayers"]
        self.check_int("nestedLayers.maxDepth", NESTED_MAX_DEPTH, nested["maxDepth"])
        for mode in (SurfaceMode.SOLID, SurfaceMode.MICA, SurfaceMode.FROSTED, SurfaceMode.ULTRA):
            self.check_close(
                f"nestedLayers.opacityStep.{mode.key}",
                mode.layer_opacity_step,
                nested["opacityStep"][mode.key],
            )
        self.assertEqual(len(nested["levels"]), 3)
        for index, item in enumerate(nested["levels"]):
            depth = item["depth"]
            self.check_int("nestedLayers.levels.depth", index + 1, depth)
            self.assertEqual(nested_tint(depth).value == ColorRole.MIST.value + index, True)
            self.check_str("nestedLayers.levels.tint", A.color_role_json_key(nested_tint(depth)), item["tint"])
            self.check_close("nestedLayers.levels.mix", nested_mix(depth), item["mix"])
        self.assertTrue(
            SurfaceMode.FROSTED.layer_opacity_step > SurfaceMode.MICA.layer_opacity_step
            and SurfaceMode.MICA.layer_opacity_step > SurfaceMode.SOLID.layer_opacity_step
        )
        self.assertEqual(surface_modes["reducedFallback"]["result"], "solid")
        self.assertEqual(surface_modes["reducedFallback"]["value"], "reduced")

    def test_transparency_levels_and_reduced(self):
        levels = self.tokens["transparencyLevels"]
        self.assertEqual(levels["attribute"], "data-ae-transparency")
        self.assertEqual(levels["default"], "mica")
        self.assertEqual(levels["overrideValues"], ["mica", "frosted", "ultra"])
        for key in ("mica", "frosted", "ultra"):
            level = transparency_level_from_key(key)
            entry = levels["levels"][key]
            self.check_str(f"{key}.label.zh", level.label_zh, entry["label"]["zh"])
            self.check_str(f"{key}.label.en", level.label_en, entry["label"]["en"])
            for mode in (ThemeMode.LIGHT, ThemeMode.DARK):
                mk = mode.key
                fill = entry["fillOpacity"][mk]
                self.check_close(f"{key}.fill.soft.{mk}", level.soft_opacity(mode), fill["soft"])
                self.check_close(f"{key}.fill.frosted.{mk}", level.frosted_opacity(mode), fill["frosted"])
                self.check_close(f"{key}.fill.glass.{mk}", level.glass_opacity(mode), fill["glass"])
                state = entry["stateOpacity"][mk]
                self.check_close(f"{key}.state.action.{mk}", level.action_opacity(mode), state["action"])
                self.check_close(f"{key}.state.status.{mk}", level.status_opacity(mode), state["status"])
                self.check_close(f"{key}.state.track.{mk}", level.track_opacity(mode), state["track"])
                self.check_close(f"{key}.state.tableHead.{mk}", level.table_head_opacity(mode), state["tableHead"])
                self.check_close(f"{key}.state.tableRow.{mk}", level.table_row_opacity(mode), state["tableRow"])
                self.check_close(f"{key}.state.tableHover.{mk}", level.table_hover_opacity(mode), state["tableHover"])
            wash = entry["washOpacity"]
            self.check_close(f"{key}.wash.start", level.wash_start_opacity, wash["start"])
            self.check_close(f"{key}.wash.middle", level.wash_middle_opacity, wash["middle"])
            self.check_close(f"{key}.wash.end", level.wash_end_opacity, wash["end"])
            self.check_close(f"{key}.dialogBackdrop", level.dialog_backdrop_opacity, entry["dialogBackdropOpacity"])

        reduced = self.tokens["reducedTransparency"]
        self.check_int("reduced.blur", REDUCED_BLUR, reduced["blur"])
        self.check_close("reduced.fillOpacity", REDUCED_FILL_OPACITY, reduced["fillOpacity"])
        reduced_level = transparency_level_from_key(reduced["attributeValue"])
        self.assertTrue(reduced_level.is_reduced)
        self.assertTrue(TransparencyLevel.REDUCED.is_reduced)
        self.assertFalse(TransparencyLevel.MICA.is_reduced)
        self.assertEqual(transparency_level_from_key("unknown"), TransparencyLevel.MICA)

        control_glass = self.tokens["controlGlass"]
        self.check_close("controlGlass.actionOpacity", CONTROL_GLASS_ACTION_OPACITY, control_glass["actionOpacity"])
        for mode in (ThemeMode.LIGHT, ThemeMode.DARK):
            mk = mode.key
            self.check_close(
                f"controlGlass.statusOpacity.{mk}",
                CONTROL_GLASS_STATUS_OPACITY,
                control_glass["statusOpacity"][mk],
            )
            self.check_close(
                f"controlGlass.trackOpacity.{mk}",
                CONTROL_GLASS_TRACK_OPACITY,
                control_glass["trackOpacity"][mk],
            )
            ink = control_glass[mk]
            self.check_color(f"controlGlass.{mk}.actionInk", action_ink(mode), ink["actionInk"])
            self.check_color(f"controlGlass.{mk}.dangerInk", danger_ink(mode), ink["dangerInk"])
            self.check_color(f"controlGlass.{mk}.trackInk", track_ink(mode), ink["trackInk"])

    def test_typography_motion_lighting_ambient_shadows(self):
        tokens = self.tokens
        font_stack = tokens["typography"]["font"]
        self.assertEqual(list(FONT_CANDIDATES), font_stack)
        for role in TypographyRole:
            metrics = tokens["typography"]["roles"][role.key]
            self.check_int(f"typography.{role.key}.size", role.size, metrics["size"])
            self.check_int(f"typography.{role.key}.lineHeight", role.line_height, metrics["lineHeight"])
            self.check_int(f"typography.{role.key}.weight", role.weight, metrics["weight"])

        motion = tokens["motion"]
        self.check_int("motion.fast", MOTION_FAST_MS, motion["fast"])
        self.check_int("motion.slow", MOTION_SLOW_MS, motion["slow"])
        self.check_int("motion.reduced", MOTION_REDUCED_MS, motion["reduced"])
        self.check_curve("motion.ease", MOTION_EASE, motion["ease"])
        press = motion["press"]
        self.check_close("motion.press.scale", MOTION_PRESS_SCALE, press["scale"])
        self.check_int("motion.press.duration", MOTION_PRESS_DURATION, press["duration"])
        self.check_curve("motion.press.releaseEase", MOTION_RELEASE_EASE, press["releaseEase"])
        self.assertEqual(motion_fast_ms_for(True), 0)
        self.assertEqual(motion_slow_ms_for(False), 220)
        self.assertEqual(motion_press_duration_for(True), 0)
        self.assertEqual(motion_press_scale_for(True), 1.0)
        self.assertEqual(motion_press_scale_for(False), 0.98)

        self.check_str("lighting.source", LIGHTING_SOURCE, tokens["lighting"]["source"])
        self.check_close("lighting.highlightEnd", HIGHLIGHT_END, tokens["lighting"]["highlightEnd"])
        self.assertEqual(tokens["lighting"]["edgeBlur"], 0)
        self.assertEqual(tokens["lighting"]["direction"], "bottomRight")

        ambient = tokens["ambient"]
        self.assertEqual(ambient["colorRoles"], ["mist", "peach"])
        self.check_int("ambient.blurReference", AMBIENT_BLUR_REFERENCE, ambient["blurReference"])
        self.check_close("ambient.tintOpacity.start", AMBIENT_WASH_START, ambient["tintOpacity"]["start"])
        self.check_close("ambient.tintOpacity.middle", AMBIENT_WASH_MIDDLE, ambient["tintOpacity"]["middle"])
        self.check_close("ambient.tintOpacity.end", AMBIENT_WASH_END, ambient["tintOpacity"]["end"])
        for key in ("mist", "iris", "peach", "mint"):
            role, ok = color_role_from_json_key(key)
            self.assertTrue(ok)
            self.check_str(
                "ambient.tintPairs." + key,
                A.color_role_json_key(tint_pair(role)),
                ambient["tintPairs"][key],
            )

        directional = tokens["shadowDirectional"]
        for mode in (ThemeMode.LIGHT, ThemeMode.DARK):
            raw = directional[mode.key]
            spec = shadow_directional(mode)
            self.check_close(f"shadowDirectional.{mode.key}.x", spec.x, raw["x"])
            self.check_close(f"shadowDirectional.{mode.key}.y", spec.y, raw["y"])
            self.check_close(f"shadowDirectional.{mode.key}.blur", spec.blur, raw["blur"])
            self.check_close(f"shadowDirectional.{mode.key}.spread", spec.spread, raw["spread"])
            self.check_close(f"shadowDirectional.{mode.key}.opacity", spec.opacity, raw["opacity"])
            self.check_color(f"shadowDirectional.{mode.key}.color", spec.color, raw["color"])


class SurfaceResolverTest(unittest.TestCase):
    def test_default_fallback(self):
        base = A.default_theme()
        self.assertFalse(base.backdrop_blur_available)
        style = resolve_surface(base, None, None)
        self.assertFalse(style.translucent)
        self.assertEqual(style.fill_opacity, 1.0)
        self.assertEqual(style.blur_radius, 0)
        self.assertEqual(style.action_opacity, 1.0)
        self.assertEqual(style.status_opacity, 1.0)
        self.assertEqual(style.soft_opacity, 1.0)
        self.assertEqual(style.track_opacity, 1.0)
        self.assertEqual(style.wash_start_opacity, 0.12)
        self.assertEqual(style.wash_middle_opacity, 0.05)
        self.assertEqual(style.wash_end_opacity, 0.14)

    def test_translucent_modes_and_overrides(self):
        base = A.default_theme()
        translucent = base.with_backdrop_blur_available(True)
        frosted = resolve_surface(translucent.with_surface_mode(SurfaceMode.FROSTED), None, None)
        self.assertTrue(frosted.translucent)
        self.assertAlmostEqual(frosted.fill_opacity, 0.40)
        self.assertEqual(frosted.blur_radius, 20)
        self.assertAlmostEqual(frosted.action_opacity, 0.86)
        self.assertAlmostEqual(frosted.status_opacity, 0.86)
        self.assertAlmostEqual(frosted.soft_opacity, 0.94)
        self.assertAlmostEqual(frosted.track_opacity, 0.84)

        mica = resolve_surface(translucent.with_surface_mode(SurfaceMode.MICA), None, None)
        ultra = resolve_surface(translucent.with_surface_mode(SurfaceMode.ULTRA), None, None)
        solid = resolve_surface(translucent.with_surface_mode(SurfaceMode.SOLID), None, None)
        self.assertFalse(solid.translucent)
        self.assertEqual(solid.fill_opacity, 1.0)
        self.assertEqual(solid.blur_radius, 0)
        self.assertGreater(mica.fill_opacity, frosted.fill_opacity)
        self.assertGreater(frosted.fill_opacity, ultra.fill_opacity)
        self.assertAlmostEqual(mica.action_opacity, 0.92)
        self.assertAlmostEqual(ultra.action_opacity, 0.84)
        self.assertAlmostEqual(mica.fill_opacity, 0.84)
        self.assertAlmostEqual(ultra.fill_opacity, 0.18)

        level = TransparencyLevel.FROSTED
        custom = resolve_surface(translucent.with_surface_mode(SurfaceMode.FROSTED), None, level)
        self.assertAlmostEqual(custom.fill_opacity, 0.40)
        self.assertAlmostEqual(custom.soft_opacity, 0.90)
        self.assertAlmostEqual(custom.track_opacity, 0.62)
        self.assertAlmostEqual(custom.action_opacity, 0.86)
        self.assertAlmostEqual(custom.status_opacity, 0.86)
        self.assertAlmostEqual(custom.wash_start_opacity, 0.10)

        ultra_level = TransparencyLevel.ULTRA
        custom_ultra = resolve_surface(translucent.with_surface_mode(SurfaceMode.ULTRA), None, ultra_level)
        self.assertAlmostEqual(custom_ultra.wash_start_opacity, 0.08)
        self.assertAlmostEqual(custom_ultra.track_opacity, 0.36)
        self.assertAlmostEqual(custom_ultra.action_opacity, 0.82)
        self.assertAlmostEqual(custom_ultra.soft_opacity, 0.82)

        reduced_flag = resolve_surface(translucent.with_reduced_transparency(True), None, None)
        self.assertFalse(reduced_flag.translucent)
        self.assertEqual(reduced_flag.fill_opacity, 1.0)
        self.assertEqual(reduced_flag.blur_radius, 0)
        reduced_level = resolve_surface(translucent, None, TransparencyLevel.REDUCED)
        self.assertFalse(reduced_level.translucent)
        self.assertEqual(reduced_level.fill_opacity, 1.0)
        self.assertEqual(reduced_level.wash_start_opacity, 0.12)
        self.assertAlmostEqual(reduced_level.fill_opacity, 1.0)

        over = resolve_surface(translucent, SurfaceMode.SOLID, None)
        self.assertFalse(over.translucent)
        self.assertEqual(over.surface_mode, SurfaceMode.SOLID)

        dark_frosted = resolve_surface(
            translucent.with_theme_mode(ThemeMode.DARK).with_surface_mode(SurfaceMode.FROSTED),
            None,
            None,
        )
        self.assertAlmostEqual(dark_frosted.fill_opacity, 0.52)
        self.assertEqual(dark_frosted.blur_radius, 20)
        dark_mica = resolve_surface(
            translucent.with_theme_mode(ThemeMode.DARK).with_surface_mode(SurfaceMode.MICA),
            None,
            None,
        )
        self.assertAlmostEqual(dark_mica.fill_opacity, 0.88)

        # Hover overlay and pressed overlay.
        self.assertAlmostEqual(mica.hover_opacity, 0.12)
        self.assertAlmostEqual(ultra.hover_opacity, 0.06)
        self.assertAlmostEqual(mica.pressed_overlay_opacity, 0.2)
        self.assertAlmostEqual(frosted.pressed_overlay_opacity, 0.16)

    def test_container_mode_does_not_change_surface(self):
        base = A.default_theme().with_backdrop_blur_available(True)
        off = resolve_surface(base, None, None)
        on = resolve_surface(base.with_container_mode(ContainerMode.ON), None, None)
        self.assertEqual(off, on)


class EasingTest(unittest.TestCase):
    def test_endpoints_monotonic_and_curves(self):
        ease = A.ease
        release_ease = A.release_ease
        self.assertEqual(ease(0.0), 0.0)
        self.assertEqual(ease(1.0), 1.0)
        self.assertEqual(ease(-0.5), 0.0)
        self.assertEqual(ease(1.5), 1.0)
        self.assertEqual(release_ease(0.0), 0.0)
        self.assertEqual(release_ease(1.0), 1.0)
        prev = 0.0
        for step in range(1, 11):
            value = ease(step / 10.0)
            self.assertGreaterEqual(value, prev - 1e-6)
            prev = value
        self.assertGreater(ease(0.5), 0.5)
        self.assertAlmostEqual(A.cubic_bezier(0.2, 0.8, 0.2, 1.0, 0.25), ease(0.25), places=9)
        overshoot = any(release_ease(i / 100.0) > 1.001 for i in range(101))
        self.assertTrue(overshoot, "release ease should overshoot")


class ContainerModeTokensTest(unittest.TestCase):
    def test_container_mode_resolution_and_component_overrides(self):
        self.assertEqual(A.default_theme().container_mode, ContainerMode.OFF)
        self.assertEqual(ContainerMode.OFF.key, "off")
        self.assertEqual(ContainerMode.ON.key, "on")
        self.assertEqual(container_mode_from_key("on"), ContainerMode.ON)
        self.assertEqual(container_mode_from_key("ON"), ContainerMode.ON)
        self.assertEqual(container_mode_from_key("off"), ContainerMode.OFF)
        self.assertEqual(container_mode_from_key("bogus"), ContainerMode.OFF)

        base = A.default_theme()
        self.assertEqual(resolve_container_mode(None, None), ContainerMode.OFF)
        self.assertEqual(resolve_container_mode(base, None), ContainerMode.OFF)
        self.assertEqual(resolve_container_mode(base, ContainerMode.ON), ContainerMode.ON)
        on_theme = base.with_container_mode(ContainerMode.ON)
        self.assertEqual(on_theme.container_mode, ContainerMode.ON)
        self.assertEqual(base.container_mode, ContainerMode.OFF)
        self.assertEqual(resolve_container_mode(on_theme, ContainerMode.OFF), ContainerMode.OFF)
        self.assertEqual(resolve_container_mode(on_theme, None), ContainerMode.ON)
        self.assertEqual(on_theme.with_container_override(ContainerMode.OFF).container_mode, ContainerMode.OFF)
        self.assertEqual(on_theme.with_container_override(None).container_mode, ContainerMode.ON)

        card = A.GlassCard(base)
        self.assertEqual(card.effective_container_mode(), ContainerMode.OFF)
        card.set_container_mode_override(ContainerMode.ON)
        self.assertEqual(card.effective_container_mode(), ContainerMode.ON)
        card.set_container_mode_override(None)
        self.assertEqual(card.effective_container_mode(), base.container_mode)

        button = A.AetherButton(on_theme, "OK", ButtonVariant.PRIMARY)
        self.assertEqual(button.effective_container_mode(), ContainerMode.ON)
        button.set_container_mode_override(ContainerMode.OFF)
        self.assertEqual(button.effective_container_mode(), ContainerMode.OFF)
        button.set_container_mode_override(None)
        self.assertEqual(button.effective_container_mode(), ContainerMode.ON)

        component = A.Component(on_theme)
        component.set_surface_mode_override(SurfaceMode.SOLID)
        component.set_radius_mode_override(RadiusMode.SUBTLE)
        style = component.resolve_surface_style()
        self.assertEqual(style.surface_mode, SurfaceMode.SOLID)
        self.assertEqual(component.effective_radius(RadiusShape.CONTROL), RADIUS_SUBTLE_CONTROL)

    def test_component_override_priority_and_fallbacks(self):
        base = A.default_theme()
        component = A.Component(base)
        component.set_surface_mode_override(SurfaceMode.MICA)
        component.set_transparency_override(TransparencyLevel.FROSTED)
        component.set_radius_mode_override(RadiusMode.SUBTLE)
        self.assertEqual(component.effective_surface_mode(), SurfaceMode.MICA)
        self.assertEqual(component.effective_transparency(), TransparencyLevel.FROSTED)
        self.assertEqual(component.effective_radius_mode(), RadiusMode.SUBTLE)
        self.assertEqual(component.effective_radius(RadiusShape.CONTROL), 6)
        self.assertEqual(component.effective_radius(RadiusShape.PANEL), 10)
        self.assertEqual(component.effective_radius(RadiusShape.MICRO), 3)
        component.set_surface_mode_override(None)
        self.assertEqual(component.effective_surface_mode(), base.surface_mode)
        component.set_transparency_override(None)
        component.set_radius_mode_override(None)
        self.assertEqual(component.effective_transparency(), base.transparency_level)
        self.assertEqual(component.effective_radius_mode(), base.radius_mode)

        clone = base.with_theme_mode(ThemeMode.DARK).with_palette_name(PaletteName.ICE)
        self.assertEqual(base.theme_mode, ThemeMode.LIGHT)
        self.assertEqual(base.palette_name, PaletteName.DEFAULT)
        self.assertEqual(
            clone.color(ColorRole.PRIMARY),
            palette_color(PaletteName.ICE, ThemeMode.DARK, ColorRole.PRIMARY),
        )
        self.assertEqual(clone.palette().color(ColorRole.TEXT), clone.color(ColorRole.TEXT))


class PackageMetaTest(unittest.TestCase):
    def test_spdx_headers_cover_all_python_files(self):
        python_root = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
        expected = [
            "# Aether UI · Python 0.1.0",
            "# Copyright 2026 AskaEth",
            "# SPDX-License-Identifier: Apache-2.0",
        ]
        files = []
        for directory, _, names in os.walk(python_root):
            for name in names:
                if name.endswith(".py"):
                    files.append(os.path.join(directory, name))
        self.assertGreater(len(files), 5)
        for path in files:
            with open(path, encoding="utf-8") as handle:
                head = [handle.readline().rstrip("\n") for _ in range(3)]
            self.assertEqual(head, expected, f"missing SPDX header: {path}")

    def test_zero_third_party_dependencies(self):
        package_dir = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "aether_ui")
        allowed_roots = set(sys.stdlib_module_names) | {"aether_ui", "__future__"}
        checked = 0
        for name in sorted(os.listdir(package_dir)):
            if not name.endswith(".py"):
                continue
            path = os.path.join(package_dir, name)
            with open(path, encoding="utf-8") as handle:
                tree = ast.parse(handle.read(), filename=path)
            for node in ast.walk(tree):
                if isinstance(node, ast.Import):
                    for alias in node.names:
                        root = alias.name.split(".")[0]
                        self.assertIn(root, allowed_roots, f"{name} imports third-party {alias.name}")
                        checked += 1
                elif isinstance(node, ast.ImportFrom):
                    if node.level > 0:
                        continue
                    root = (node.module or "").split(".")[0]
                    self.assertIn(root, allowed_roots, f"{name} imports third-party {node.module}")
                    checked += 1
        self.assertGreater(checked, 10)


if __name__ == "__main__":
    unittest.main()
