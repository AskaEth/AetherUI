# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

import json
import math
import os
import shutil
import struct
import sys
import unittest
import zlib

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

import aether_ui as A
from aether_ui import (
    CARD_CHROME,
    CONTROL_CHROME,
    AetherBadge,
    AetherButton,
    AetherLabel,
    AetherSwitch,
    BadgeTone,
    ButtonVariant,
    Canvas,
    Color,
    ColorRole,
    ContainerMode,
    GlassCard,
    PaletteName,
    RadiusMode,
    Rect,
    SurfaceMode,
    ThemeMode,
    TransparencyLevel,
    TypographyRole,
    composite_over,
    contrast_ratio,
    focus_highlight_color,
    default_theme,
    draw_text,
    measure_text,
    mix,
    new_label,
    new_label_with_role,
    paint_ambient_background,
    parse_hex,
    relative_luminance,
    with_alpha,
)


def new_canvas(w, h):
    return Canvas(w, h)


def near(a, b, tol):
    return (
        abs(a.r - b.r) <= tol
        and abs(a.g - b.g) <= tol
        and abs(a.b - b.b) <= tol
    )


def count_near_opaque(canvas, want, tol):
    count = 0
    for y in range(canvas.height):
        for x in range(canvas.width):
            c = canvas.get(x, y)
            if c.a >= 200 and near(c, want, tol):
                count += 1
    return count


def count_near(canvas, want, tol, min_alpha):
    count = 0
    for y in range(canvas.height):
        for x in range(canvas.width):
            c = canvas.get(x, y)
            if c.a >= min_alpha and near(c, want, tol):
                count += 1
    return count


def max_alpha(canvas):
    return max(canvas.data[3::4]) if canvas.data else 0


def diff_pixels(a, b):
    if a.width != b.width or a.height != b.height:
        return -1
    diff = 0
    da, db = a.data, b.data
    for i in range(0, len(da), 4):
        if (
            abs(da[i] - db[i]) > 2
            or abs(da[i + 1] - db[i + 1]) > 2
            or abs(da[i + 2] - db[i + 2]) > 2
            or abs(da[i + 3] - db[i + 3]) > 2
        ):
            diff += 1
    return diff


def count_highlight_matches(focused, base, highlight, tol=12):
    count = 0
    for y in range(focused.height):
        for x in range(focused.width):
            pixel = focused.get(x, y)
            before = base.get(x, y)
            if pixel == before or pixel.a < 64:
                continue
            if near(pixel, composite_over(highlight, before), tol):
                count += 1
    return count


def non_empty(canvas):
    return max_alpha(canvas) > 0


def assert_no_border(test, canvas, shape, border):
    points = [
        (shape.x + shape.w // 2, shape.y + 2),
        (shape.x + shape.w // 2, shape.y + shape.h - 3),
        (shape.x + 2, shape.y + shape.h // 2),
        (shape.x + shape.w - 3, shape.y + shape.h // 2),
    ]
    for px, py in points:
        if px < 0 or py < 0 or px >= canvas.width or py >= canvas.height:
            continue
        c = canvas.get(px, py)
        if c.a >= 200 and near(c, border, 12):
            test.fail(f"unexpected solid border colour at ({px},{py}): {c}")


class ColorHelpersTest(unittest.TestCase):
    def test_color_helpers(self):
        white = parse_hex("#ffffff")
        black = parse_hex("#000000")
        red = parse_hex("#ff0000")
        blue = parse_hex("#0000ff")
        self.assertEqual(with_alpha(white, 0.5), Color(255, 255, 255, 128))
        self.assertEqual(with_alpha(white, 2).a, 255)
        self.assertEqual(with_alpha(white, -1).a, 0)
        mid = mix(black, white, 0.5)
        self.assertTrue(near(mid, Color(128, 128, 128, 255), 1))
        self.assertEqual(mix(red, blue, 0.0), red)
        self.assertEqual(mix(red, blue, 1.0), blue)
        self.assertEqual(composite_over(red, blue), red)
        half_white = with_alpha(white, 0.5)
        over = composite_over(half_white, black)
        self.assertTrue(near(over, Color(128, 128, 128, 255), 2))
        self.assertEqual(composite_over(Color(0, 0, 0, 0), red), red)
        self.assertAlmostEqual(relative_luminance(white), 1.0, places=9)
        self.assertAlmostEqual(relative_luminance(black), 0.0, places=9)
        self.assertAlmostEqual(contrast_ratio(white, black), 21.0, places=6)
        self.assertAlmostEqual(contrast_ratio(red, red), 1.0, places=9)

        theme = default_theme()
        self.assertGreaterEqual(contrast_ratio(theme.color(ColorRole.TEXT), theme.color(ColorRole.BG)), 7.0)
        dark = A.dark_theme()
        self.assertGreaterEqual(contrast_ratio(dark.color(ColorRole.TEXT), dark.color(ColorRole.BG)), 7.0)
        self.assertGreaterEqual(
            contrast_ratio(theme.color(ColorRole.ON_PRIMARY), theme.color(ColorRole.PRIMARY)), 4.5
        )
        self.assertGreaterEqual(
            contrast_ratio(dark.color(ColorRole.ON_PRIMARY), dark.color(ColorRole.PRIMARY)), 4.5
        )
        self.assertEqual(parse_hex("#abc"), parse_hex("#aabbcc"))
        self.assertEqual(parse_hex("not-a-color"), Color(0, 0, 0, 255))
        self.assertEqual(Color(1, 2, 3, 4).with_alpha(0.5).a, 2)
        self.assertTrue(near(red.mix(blue, 1.0), blue, 0))
        self.assertEqual(red.over(blue), red)
        self.assertAlmostEqual(white.luminance, 1.0, places=9)
        self.assertAlmostEqual(white.contrast(black), 21.0, places=6)
        self.assertEqual(parse_hex("#abcdef").hex(), "#abcdef")


class GlassCardRenderingTest(unittest.TestCase):
    def render_card_with_mode(self, theme, mode):
        card = GlassCard(theme.with_surface_mode(mode))
        card.rect = Rect(0, 0, 320, 220)
        canvas = new_canvas(320, 220)
        card.draw(canvas)
        return canvas

    def test_glass_card_rendering(self):
        theme = default_theme().with_container_mode(ContainerMode.ON)
        card = GlassCard(theme)
        card.rect = Rect(0, 0, 320, 220)
        img = new_canvas(320, 220)
        card.draw(img)
        shape = Rect(0, 0, 320, 220).inset(CARD_CHROME)

        center = img.get(160, 110)
        self.assertEqual(center.a, 255)
        self.assertTrue(near(center, theme.color(ColorRole.SURFACE), 25), center)
        self.assertEqual(img.get(0, 0).a, 0)

        shadow_bottom_right = img.get(shape.x + shape.w - 4, shape.y + shape.h + 5).a
        shadow_top_left = img.get(shape.x - 6, shape.y - 6).a
        self.assertGreater(shadow_bottom_right, 0)
        self.assertGreater(shadow_bottom_right, shadow_top_left)

        self.assertEqual(card.effective_radius(A.RadiusShape.PANEL), 24)
        default_corner = img.get(shape.x + 2, shape.y + 2).a
        card.set_radius_mode_override(RadiusMode.NONE)
        square = new_canvas(320, 220)
        card.draw(square)
        none_corner = square.get(shape.x + 2, shape.y + 2).a
        self.assertGreater(none_corner, 200)
        self.assertLess(default_corner, none_corner)
        self.assertEqual(card.effective_radius(A.RadiusShape.PANEL), 0)
        card.set_radius_mode_override(RadiusMode.SUBTLE)
        self.assertEqual(card.effective_radius(A.RadiusShape.PANEL), 10)
        card.set_radius_mode_override(None)
        self.assertEqual(card.effective_radius(A.RadiusShape.PANEL), 24)

        none_theme = default_theme().with_radius_mode(RadiusMode.NONE).with_container_mode(ContainerMode.ON)
        local = GlassCard(none_theme)
        self.assertEqual(local.effective_radius(A.RadiusShape.PANEL), 0)
        local.set_radius_mode_override(RadiusMode.SUBTLE)
        self.assertEqual(local.effective_radius(A.RadiusShape.PANEL), 10)

        translucent = theme.with_backdrop_blur_available(True)
        center_x, center_y = 160, 110
        solid_alpha = self.render_card_with_mode(translucent, SurfaceMode.SOLID).get(center_x, center_y).a
        mica_alpha = self.render_card_with_mode(translucent, SurfaceMode.MICA).get(center_x, center_y).a
        frosted_alpha = self.render_card_with_mode(translucent, SurfaceMode.FROSTED).get(center_x, center_y).a
        ultra_alpha = self.render_card_with_mode(translucent, SurfaceMode.ULTRA).get(center_x, center_y).a
        self.assertEqual(solid_alpha, 255)
        self.assertGreater(mica_alpha, frosted_alpha)
        self.assertGreater(frosted_alpha, ultra_alpha)
        self.assertGreater(ultra_alpha, 0)
        self.assertLess(ultra_alpha, 255)

        reduced = GlassCard(translucent.with_reduced_transparency(True))
        reduced.rect = Rect(0, 0, 320, 220)
        ri = new_canvas(320, 220)
        reduced.draw(ri)
        self.assertEqual(ri.get(center_x, center_y).a, 255)
        rl = GlassCard(translucent)
        rl.set_transparency_override(TransparencyLevel.REDUCED)
        rl.rect = Rect(0, 0, 320, 220)
        rli = new_canvas(320, 220)
        rl.draw(rli)
        self.assertEqual(rli.get(center_x, center_y).a, 255)

        local_card = GlassCard(translucent)
        local_card.set_surface_mode_override(SurfaceMode.SOLID)
        style = local_card.resolve_surface_style()
        self.assertEqual(style.surface_mode, SurfaceMode.SOLID)
        self.assertFalse(style.translucent)

        nested = GlassCard(translucent)
        nested.rect = Rect(0, 0, 320, 220)
        d0 = new_canvas(320, 220)
        nested.draw(d0)
        nested.set_nesting_depth(1)
        d1 = new_canvas(320, 220)
        nested.draw(d1)
        nested.set_nesting_depth(3)
        d3 = new_canvas(320, 220)
        nested.draw(d3)
        self.assertGreater(d1.get(center_x, center_y).a, d0.get(center_x, center_y).a)
        self.assertGreater(d3.get(center_x, center_y).a, d1.get(center_x, center_y).a)
        nested.set_nesting_depth(99)
        self.assertEqual(nested.nesting_depth, 3)

        mist = GlassCard(theme)
        mist.rect = Rect(0, 0, 320, 220)
        iris = GlassCard(theme)
        iris.rect = Rect(0, 0, 320, 220)
        iris.set_tint(ColorRole.IRIS)
        mi = new_canvas(320, 220)
        ii = new_canvas(320, 220)
        mist.draw(mi)
        iris.draw(ii)
        self.assertGreater(diff_pixels(mi, ii), 100)

        dark_theme = A.dark_theme().with_container_mode(ContainerMode.ON)
        dark = GlassCard(dark_theme)
        dark.rect = Rect(0, 0, 320, 220)
        di = new_canvas(320, 220)
        dark.draw(di)
        dark_pixel = di.get(center_x, center_y)
        self.assertEqual(dark_pixel.a, 255)
        self.assertTrue(near(dark_pixel, dark_theme.color(ColorRole.SURFACE), 25), dark_pixel)
        self.assertLess(
            relative_luminance(dark.color(ColorRole.SURFACE)),
            relative_luminance(theme.color(ColorRole.SURFACE)),
        )
        top_left = di.get(shape.x + 20, shape.y + 20)
        bottom_right = di.get(shape.x + shape.w - 20, shape.y + shape.h - 20)
        self.assertGreater(relative_luminance(top_left), relative_luminance(bottom_right))

        elevated = GlassCard(theme)
        elevated.elevated = True
        elevated.rect = Rect(0, 0, 320, 220)
        ei = new_canvas(320, 220)
        elevated.draw(ei)
        std_shadow = img.get(shape.x + shape.w - 4, shape.y + shape.h + 8).a
        elev_shadow = ei.get(shape.x + shape.w - 4, shape.y + shape.h + 8).a
        self.assertGreater(elev_shadow, std_shadow)

        for mode in (RadiusMode.DEFAULT, RadiusMode.SUBTLE, RadiusMode.NONE):
            current = GlassCard(
                default_theme().with_container_mode(ContainerMode.ON).with_radius_mode(mode)
            )
            current.rect = Rect(0, 0, 240, 160)
            im = new_canvas(240, 160)
            current.draw(im)
            self.assertTrue(non_empty(im), mode.key)

        assert_no_border(self, img, shape, theme.color(ColorRole.BORDER))

    def test_glass_card_container_mode_off_and_local_override(self):
        base = default_theme()
        card = GlassCard(base)
        card.rect = Rect(0, 0, 240, 160)
        off = new_canvas(240, 160)
        card.draw(off)
        self.assertEqual(max_alpha(off), 0)
        self.assertEqual(card.rect.w, 240)

        card.set_container_mode_override(ContainerMode.ON)
        on = new_canvas(240, 160)
        card.draw(on)
        self.assertTrue(non_empty(on))
        card.set_container_mode_override(None)
        cleared = new_canvas(240, 160)
        card.draw(cleared)
        self.assertEqual(max_alpha(cleared), 0)

        on_card = GlassCard(base.with_container_mode(ContainerMode.ON))
        on_card.rect = Rect(0, 0, 240, 160)
        inherited = new_canvas(240, 160)
        on_card.draw(inherited)
        self.assertTrue(non_empty(inherited))
        on_card.set_container_mode_override(ContainerMode.OFF)
        local_off = new_canvas(240, 160)
        on_card.draw(local_off)
        self.assertEqual(max_alpha(local_off), 0)
        on_card.set_container_mode_override(None)
        restored = new_canvas(240, 160)
        on_card.draw(restored)
        self.assertTrue(non_empty(restored))

        # Layout allocation when Rect is empty even when container is OFF.
        empty_card = GlassCard(base)
        empty_card.draw(new_canvas(300, 240))
        w, h = empty_card.preferred_size()
        self.assertEqual((empty_card.rect.w, empty_card.rect.h), (w, h))

    def test_glass_wash_and_highlight(self):
        from aether_ui.surface import SurfaceStyle

        theme = default_theme()
        style = A.resolve_surface(theme, None, None)
        base = theme.color(ColorRole.SURFACE)
        tint = theme.color(ColorRole.MIST)
        pair = theme.color(ColorRole.PEACH)
        rect = Rect(0, 0, 160, 100)

        with_wash = new_canvas(160, 100)
        A.paint_glass_surface(with_wash, rect, 12, theme, style, base, tint, pair, 1.0, True)
        flat_style = SurfaceStyle(
            surface_mode=style.surface_mode,
            transparency_level=style.transparency_level,
            translucent=style.translucent,
            fill_opacity=1.0,
            action_opacity=1.0,
            status_opacity=1.0,
            soft_opacity=1.0,
            track_opacity=1.0,
            hover_opacity=style.hover_opacity,
            wash_start_opacity=0.0,
            wash_middle_opacity=0.0,
            wash_end_opacity=0.0,
            blur_radius=0,
        )
        flat = new_canvas(160, 100)
        A.paint_glass_surface(flat, rect, 12, theme, flat_style, base, tint, pair, 1.0, False)
        self.assertGreater(diff_pixels(with_wash, flat), 100)
        self.assertTrue(near(with_wash.get(80, 50), base, 3), with_wash.get(80, 50))


class ButtonRenderingTest(unittest.TestCase):
    def test_button_rendering(self):
        theme = default_theme()
        primary = AetherButton(theme, "Start", ButtonVariant.PRIMARY)
        w, h = primary.preferred_size()
        self.assertEqual(h, theme.density.control_height + CONTROL_CHROME * 2)
        self.assertEqual(w, 58 + 32 + CONTROL_CHROME * 2)
        primary.rect = Rect(0, 0, w, h)
        pi = new_canvas(w, h)
        primary.draw(pi)
        self.assertNotEqual(pi.get(CONTROL_CHROME + w // 5, CONTROL_CHROME + 8).a, 0)
        self.assertGreater(count_near_opaque(pi, theme.color(ColorRole.PRIMARY), 60), 20)
        self.assertGreater(count_near_opaque(pi, theme.color(ColorRole.ON_PRIMARY), 35), 3)
        primary_shape = Rect(0, 0, w, h).inset(CONTROL_CHROME)
        assert_no_border(self, pi, primary_shape, theme.color(ColorRole.BORDER))

        secondary = AetherButton(theme, "Edit", ButtonVariant.SECONDARY)
        sw, sh = secondary.preferred_size()
        secondary.rect = Rect(0, 0, sw, sh)
        si = new_canvas(sw, sh)
        secondary.draw(si)
        self.assertGreater(count_near_opaque(si, theme.color(ColorRole.SURFACE), 25), 20)
        self.assertGreater(count_near_opaque(si, theme.color(ColorRole.TEXT), 55), 3)
        assert_no_border(self, si, Rect(0, 0, sw, sh).inset(CONTROL_CHROME), theme.color(ColorRole.BORDER))

        danger = AetherButton(theme, "Delete", ButtonVariant.DANGER)
        dw, dh = danger.preferred_size()
        danger.rect = Rect(0, 0, dw, dh)
        di = new_canvas(dw, dh)
        danger.draw(di)
        self.assertGreater(count_near_opaque(di, theme.color(ColorRole.DANGER), 60), 20)
        self.assertGreater(count_near_opaque(di, theme.color(ColorRole.ON_DANGER), 35), 3)

        corner_default = pi.get(primary_shape.x + 2, primary_shape.y + 2).a
        primary.set_radius_mode_override(RadiusMode.NONE)
        sq = new_canvas(w, h)
        primary.draw(sq)
        corner_none = sq.get(primary_shape.x + 2, primary_shape.y + 2).a
        self.assertGreater(corner_none, 200)
        self.assertLess(corner_default, corner_none)
        primary.set_radius_mode_override(None)
        self.assertEqual(primary.effective_radius(A.RadiusShape.CONTROL), 12)

        base_img = new_canvas(sw, sh)
        secondary.draw(base_img)
        secondary.hovered = True
        hover_img = new_canvas(sw, sh)
        secondary.draw(hover_img)
        self.assertGreater(diff_pixels(base_img, hover_img), 100)
        secondary.hovered = False

        base_primary = new_canvas(w, h)
        primary.draw(base_primary)
        primary.press()
        self.assertTrue(primary.pressed)
        self.assertAlmostEqual(primary.press_scale, A.MOTION_PRESS_SCALE)
        pressed_img = new_canvas(w, h)
        primary.draw(pressed_img)
        self.assertGreater(diff_pixels(base_primary, pressed_img), 100)
        primary.release()
        self.assertFalse(primary.pressed)
        self.assertEqual(primary.press_scale, 1.0)

        focus_btn = AetherButton(theme, "Focus", ButtonVariant.SECONDARY)
        fw, fh = focus_btn.preferred_size()
        focus_btn.rect = Rect(0, 0, fw, fh)
        focus_btn.show_focus_ring = True
        fi = new_canvas(fw, fh)
        focus_btn.draw(fi)
        self.assertGreater(count_near(fi, theme.color(ColorRole.PRIMARY), 45, 64), 10)

        disabled = AetherButton(theme, "Disabled", ButtonVariant.SECONDARY)
        disabled.disabled = True
        dis_w, dis_h = disabled.preferred_size()
        disabled.rect = Rect(0, 0, dis_w, dis_h)
        disabled_img = new_canvas(dis_w, dis_h)
        disabled.draw(disabled_img)
        self.assertGreater(max_alpha(disabled_img), 50)
        self.assertLessEqual(max_alpha(disabled_img), 150)
        disabled.press()
        self.assertFalse(disabled.pressed)

        reduced_btn = AetherButton(theme.with_reduced_motion(True), "Keyboard", ButtonVariant.PRIMARY)
        reduced_btn.press()
        self.assertEqual(reduced_btn.press_scale, 1.0)

    def test_semantic_opacity_and_local_overrides(self):
        theme = default_theme()
        translucent = theme.with_backdrop_blur_available(True)

        def sample_alpha(surface_mode=None, transparency=None):
            button = AetherButton(translucent, "Start", ButtonVariant.PRIMARY)
            if surface_mode is not None:
                button.set_surface_mode_override(surface_mode)
            if transparency is not None:
                button.set_transparency_override(transparency)
            w, h = button.preferred_size()
            button.rect = Rect(0, 0, w, h)
            canvas = new_canvas(w, h)
            button.draw(canvas)
            shape = Rect(0, 0, w, h).inset(CONTROL_CHROME)
            return canvas.get(shape.x + 12, shape.y + shape.h // 2).a

        solid_px = sample_alpha(SurfaceMode.SOLID)
        mica_px = sample_alpha(SurfaceMode.MICA)
        frosted_px = sample_alpha(SurfaceMode.FROSTED)
        ultra_px = sample_alpha(SurfaceMode.ULTRA)
        self.assertEqual(solid_px, 255)
        self.assertGreater(solid_px, mica_px)
        self.assertGreater(mica_px, frosted_px)
        self.assertGreater(frosted_px, ultra_px)
        self.assertGreater(ultra_px, 0)
        self.assertLess(ultra_px, 255)
        self.assertEqual(sample_alpha(transparency=TransparencyLevel.REDUCED), 255)
        self.assertEqual(sample_alpha(transparency=TransparencyLevel.MICA), frosted_px)


class BadgeRenderingTest(unittest.TestCase):
    def test_badge_rendering(self):
        theme = default_theme()
        cases = [
            (BadgeTone.NEUTRAL, "DRAFT", theme.color(ColorRole.TEXT)),
            (BadgeTone.SUCCESS, "DONE", theme.color(ColorRole.SUCCESS)),
            (BadgeTone.WARNING, "DUE SOON", theme.color(ColorRole.WARNING)),
            (BadgeTone.DANGER, "ACTION", theme.color(ColorRole.DANGER)),
        ]
        for tone, text, want_text in cases:
            badge = AetherBadge(theme, text, tone)
            w, h = badge.preferred_size()
            self.assertEqual(h, A.components.BADGE_HEIGHT + CONTROL_CHROME * 2)
            badge.rect = Rect(0, 0, w, h)
            canvas = new_canvas(w, h)
            badge.draw(canvas)
            self.assertGreater(count_near_opaque(canvas, want_text, 45), 1, tone)
            self.assertTrue(non_empty(canvas))
            assert_no_border(
                self, canvas, Rect(0, 0, w, h).inset(CONTROL_CHROME), theme.color(ColorRole.BORDER)
            )
        success = AetherBadge(theme, "DONE", BadgeTone.SUCCESS)
        w, h = success.preferred_size()
        success.rect = Rect(0, 0, w, h)
        si = new_canvas(w, h)
        success.draw(si)
        self.assertGreater(count_near_opaque(si, theme.color(ColorRole.SUCCESS_SOFT), 30), 20)


class SwitchRenderingTest(unittest.TestCase):
    def test_switch_rendering(self):
        theme = default_theme()
        sw = AetherSwitch(theme, False)
        w, h = sw.preferred_size()
        self.assertEqual((w, h), (60, 40))
        sw.rect = Rect(0, 0, w, h)
        off = new_canvas(w, h)
        sw.draw(off)
        track_x = (w - 44) // 2
        track_y = (h - 24) // 2
        off_sample = off.get(track_x + 44 - 6, track_y + 12)
        self.assertNotEqual(off_sample.a, 0)
        self.assertTrue(near(off_sample, A.track_ink(ThemeMode.LIGHT), 60), off_sample)

        sw.set_knob_progress(0.5)
        mid = new_canvas(w, h)
        sw.draw(mid)
        self.assertGreater(diff_pixels(off, mid), 20)

        on_switch = AetherSwitch(theme, True)
        on_switch.rect = Rect(0, 0, w, h)
        on = new_canvas(w, h)
        on_switch.draw(on)
        on_sample = on.get(track_x + 6, track_y + 12)
        self.assertTrue(near(on_sample, theme.color(ColorRole.PRIMARY), 65), on_sample)
        self.assertGreater(count_near_opaque(on, theme.color(ColorRole.PRIMARY), 70), 20)
        on_switch.set_checked(False)
        self.assertEqual(on_switch.knob_progress, 0.0)
        on_switch.toggle()
        self.assertTrue(on_switch.checked)
        self.assertEqual(on_switch.knob_progress, 1.0)

        hover_switch = AetherSwitch(theme, False)
        hover_switch.rect = Rect(0, 0, w, h)
        hover_switch.hovered = True
        hi = new_canvas(w, h)
        hover_switch.draw(hi)
        self.assertGreater(diff_pixels(off, hi), 20)

        focus_switch = AetherSwitch(theme, True)
        focus_switch.rect = Rect(0, 0, w, h)
        base_on = new_canvas(w, h)
        focus_switch.draw(base_on)
        focus_switch.show_focus_ring = True
        fi = new_canvas(w, h)
        focus_switch.draw(fi)
        switch_highlight = focus_highlight_color(
            theme.color(ColorRole.PRIMARY), theme.color(ColorRole.ON_PRIMARY)
        )
        self.assertGreater(count_highlight_matches(fi, base_on, switch_highlight), 5)

        off_focus = AetherSwitch(theme, False)
        off_focus.rect = Rect(0, 0, w, h)
        off_base = new_canvas(w, h)
        off_focus.draw(off_base)
        off_focus.show_focus_ring = True
        off_focus_img = new_canvas(w, h)
        off_focus.draw(off_focus_img)
        self.assertGreater(
            count_highlight_matches(
                off_focus_img, off_base, theme.color(ColorRole.PRIMARY)
            ),
            5,
        )

        disabled = AetherSwitch(theme, True)
        disabled.disabled = True
        disabled.rect = Rect(0, 0, w, h)
        di = new_canvas(w, h)
        disabled.draw(di)
        self.assertGreater(max_alpha(di), 50)
        self.assertLessEqual(max_alpha(di), 150)

        sw.set_radius_mode_override(RadiusMode.SUBTLE)
        self.assertEqual(sw.knob_radius(sw.effective_radius_mode()), 3.0)
        sw.set_radius_mode_override(RadiusMode.NONE)
        self.assertEqual(sw.knob_radius(sw.effective_radius_mode()), 0.0)
        self.assertEqual(sw.effective_radius(A.RadiusShape.MICRO), 0)
        sw.set_radius_mode_override(None)
        self.assertEqual(sw.knob_radius(sw.effective_radius_mode()), 5.0)

        # Translucent switch uses actionInk and translucent track opacity.
        translucent = default_theme().with_backdrop_blur_available(True)
        thin = AetherSwitch(translucent, True)
        thin.rect = Rect(0, 0, w, h)
        thin_canvas = new_canvas(w, h)
        thin.draw(thin_canvas)
        thin_sample = thin_canvas.get(track_x + 6, track_y + 12)
        self.assertTrue(near(thin_sample, A.action_ink(ThemeMode.LIGHT), 45), thin_sample)
        self.assertLess(thin_sample.a, 255)
        self.assertGreater(thin_sample.a, 0)

        solid = RadiusMode.NONE
        sw.set_radius_mode_override(solid)
        sq = new_canvas(w, h)
        sw.draw(sq)
        self.assertEqual(sw.effective_radius(A.RadiusShape.MICRO), 0)


class LabelAndTextRenderingTest(unittest.TestCase):
    def test_label_and_text_rendering(self):
        theme = default_theme()
        label = new_label_with_role(theme, "AETHER", TypographyRole.SECTION_TITLE, ColorRole.TEXT)
        w, h = label.preferred_size()
        self.assertGreater(w, 0)
        self.assertGreaterEqual(h, TypographyRole.SECTION_TITLE.line_height)
        label.rect = Rect(0, 0, w, h)
        img = Canvas(w, h)
        label.draw(img)
        self.assertGreater(count_near_opaque(img, theme.color(ColorRole.TEXT), 30), 20)

        empty = new_label_with_role(theme, "", TypographyRole.BODY, ColorRole.TEXT)
        empty.rect = Rect(0, 0, 100, 30)
        ei = new_canvas(100, 30)
        empty.draw(ei)
        self.assertFalse(non_empty(ei))

        bold = new_label_with_role(theme, "AETHER", TypographyRole.SECTION_TITLE, ColorRole.TEXT)
        bold.bold = True
        bold.rect = Rect(0, 0, w + 4, h)
        bi = new_canvas(w + 4, h)
        bold.draw(bi)
        self.assertGreater(max_alpha(bi), 0)
        self.assertTrue(bold.is_bold())

        accent = new_label_with_role(theme, "MIST", TypographyRole.CONTROL, ColorRole.ACCENT)
        aw, ah = accent.preferred_size()
        accent.rect = Rect(0, 0, aw, ah)
        ai = Canvas(aw, ah)
        accent.draw(ai)
        self.assertGreater(count_near_opaque(ai, theme.color(ColorRole.ACCENT), 35), 5)

        default_label = new_label(theme, "Body")
        self.assertEqual(default_label.role, TypographyRole.BODY)
        self.assertEqual(default_label.color_role, ColorRole.TEXT)

        mw, mh = measure_text("AB", TypographyRole.CONTROL.size)
        self.assertEqual((mw, mh), (22, 14))
        non_ascii_w, _ = measure_text("中文", TypographyRole.CONTROL.size)
        self.assertGreater(non_ascii_w, 0)
        im = new_canvas(80, 30)
        draw_text(im, "中文", TypographyRole.BODY.size, theme.color(ColorRole.TEXT), 2, 2, False)
        self.assertTrue(non_empty(im))

        # Hidden uppercase mapping and placeholder rendering.
        self.assertEqual(measure_text("abc", TypographyRole.BODY.size), measure_text("ABC", TypographyRole.BODY.size))


class AmbientBackgroundTest(unittest.TestCase):
    def test_ambient_background(self):
        light = new_canvas(320, 180)
        paint_ambient_background(light, 320, 180, default_theme())
        self.assertEqual(light.get(0, 0).a, 255)
        self.assertEqual(light.get(319, 179).a, 255)
        dark = new_canvas(320, 180)
        paint_ambient_background(dark, 320, 180, A.dark_theme())
        self.assertGreater(diff_pixels(light, dark), 1000)
        self.assertGreater(
            relative_luminance(light.get(160, 90)),
            relative_luminance(dark.get(160, 90)),
        )


class PNGEncoderTest(unittest.TestCase):
    def test_png_roundtrip_and_save(self):
        canvas = Canvas(3, 2)
        pixels = [
            (255, 0, 0, 255),
            (0, 255, 0, 255),
            (0, 0, 255, 128),
            (10, 20, 30, 40),
            (250, 240, 230, 220),
            (0, 0, 0, 0),
        ]
        for index, (r, g, b, a) in enumerate(pixels):
            canvas.set_pixel(index % 3, index // 3, Color(r, g, b, a))
        png = canvas.to_png_bytes()
        self.assertEqual(png[:8], b"\x89PNG\r\n\x1a\n")

        pos = 8
        chunks = []
        while pos < len(png):
            length = struct.unpack(">I", png[pos : pos + 4])[0]
            tag = png[pos + 4 : pos + 8]
            payload = png[pos + 8 : pos + 8 + length]
            crc = struct.unpack(">I", png[pos + 8 + length : pos + 12 + length])[0]
            self.assertEqual(crc, zlib.crc32(tag + payload) & 0xFFFFFFFF)
            chunks.append((tag, payload))
            pos += 12 + length
        self.assertEqual(pos, len(png))
        self.assertEqual(chunks[0][0], b"IHDR")
        width, height, depth, color_type, compression, filter_method, interlace = struct.unpack(
            ">IIBBBBB", chunks[0][1]
        )
        self.assertEqual((width, height, depth, color_type), (3, 2, 8, 6))
        self.assertEqual((compression, filter_method, interlace), (0, 0, 0))
        self.assertEqual(chunks[-1][0], b"IEND")
        idat = b"".join(payload for tag, payload in chunks if tag == b"IDAT")
        raw = zlib.decompress(idat)
        self.assertEqual(len(raw), (3 * 4 + 1) * 2)
        decoded = bytearray()
        for y in range(2):
            row = raw[y * 13 : (y + 1) * 13]
            self.assertEqual(row[0], 0)
            decoded.extend(row[1:])
        self.assertEqual(bytes(decoded), bytes(canvas.data))

        build_dir = os.path.join(
            os.path.dirname(os.path.abspath(__file__)), "..", "build", "_test-png"
        )
        try:
            out_path = os.path.join(build_dir, "roundtrip.png")
            canvas.save_png(out_path)
            with open(out_path, "rb") as handle:
                self.assertEqual(handle.read(), png)
        finally:
            shutil.rmtree(os.path.join(build_dir), ignore_errors=True)
            parent = os.path.dirname(build_dir)
            if os.path.isdir(parent) and not os.listdir(parent):
                os.rmdir(parent)


class FocusHighlightTest(unittest.TestCase):
    FOCUS_COLOR = parse_hex("#77324e")

    def _painted(self, radius):
        canvas = new_canvas(140, 90)
        rect = Rect(24, 20, 92, 50)
        A.paint_focus_ring(canvas, rect, radius, self.FOCUS_COLOR)
        return canvas, rect

    def _region_max_alpha(self, canvas, x0, y0, x1, y1):
        best = 0
        for y in range(max(0, y0), min(canvas.height, y1)):
            for x in range(max(0, x0), min(canvas.width, x1)):
                alpha = canvas.get(x, y).a
                if alpha > best:
                    best = alpha
        return best

    def test_focus_highlight_is_bottom_left_l_without_ring_or_dashes(self):
        canvas, rect = self._painted(14.0)
        cx = rect.x + rect.w // 2
        cy = rect.y + rect.h // 2
        bottom = rect.y + rect.h
        painted = [
            (x, y)
            for y in range(canvas.height)
            for x in range(canvas.width)
            if canvas.get(x, y).a > 0
        ]
        self.assertGreater(len(painted), 20)
        for x, y in painted:
            self.assertLessEqual(x, cx + 1)
            self.assertGreaterEqual(y, cy - 1)
        self.assertEqual(self._region_max_alpha(canvas, cx, 0, canvas.width, cy), 0)
        self.assertEqual(self._region_max_alpha(canvas, 0, 0, canvas.width, cy - 1), 0)
        self.assertEqual(
            self._region_max_alpha(canvas, cx + 1, 0, canvas.width, canvas.height), 0
        )

        corner = self._region_max_alpha(
            canvas, rect.x, bottom - 16, rect.x + 18, bottom + 2
        )
        bottom_mid = self._region_max_alpha(canvas, cx - 6, bottom - 3, cx, bottom + 3)
        left_mid = self._region_max_alpha(canvas, rect.x - 3, cy, rect.x + 3, cy + 3)
        self.assertGreaterEqual(corner, 240)
        self.assertGreater(corner, bottom_mid + 120)
        self.assertGreater(corner, left_mid + 120)
        self.assertGreater(bottom_mid, 0)
        self.assertGreater(left_mid, 0)

        # Continuous along both straight arms: no per-dash transparent gaps.
        for x in range(rect.x + 14 + 2, cx - 4):
            self.assertGreater(
                self._region_max_alpha(canvas, x, bottom - 3, x + 1, bottom + 4), 0, x
            )
        for y in range(cy + 2, bottom - 14 - 1):
            self.assertGreater(
                self._region_max_alpha(canvas, rect.x - 3, y, rect.x + 4, y + 1), 0, y
            )

    def test_focus_highlight_follows_radius_and_has_no_shadow_layer(self):
        sharp, rect = self._painted(0.0)
        rounded, _ = self._painted(14.0)
        sharp_corner = sharp.get(rect.x, rect.y + rect.h - 1)
        rounded_corner = rounded.get(rect.x, rect.y + rect.h - 1)
        self.assertGreaterEqual(sharp_corner.a, 240)
        self.assertTrue(near(sharp_corner, self.FOCUS_COLOR, 2), sharp_corner)
        self.assertEqual(rounded_corner.a, 0)

        blank = new_canvas(140, 90)
        A.paint_focus_shadow(blank, Rect(24, 20, 92, 50), 14.0, self.FOCUS_COLOR)
        self.assertEqual(max_alpha(blank), 0)

    def test_focus_highlight_themes_palettes_and_reduced_motion(self):
        palettes = (
            PaletteName.DEFAULT,
            PaletteName.ICE,
            PaletteName.BLUSH,
            PaletteName.TWILIGHT,
            PaletteName.MIDNIGHT,
        )
        for mode in (ThemeMode.LIGHT, ThemeMode.DARK):
            for palette in palettes:
                theme = default_theme().with_theme_mode(mode).with_palette_name(palette)
                primary = theme.color(ColorRole.PRIMARY)
                button = AetherButton(theme, "Focus", ButtonVariant.SECONDARY)
                w, h = button.preferred_size()
                button.rect = Rect(0, 0, w, h)
                button.show_focus_ring = True
                img = new_canvas(w, h)
                button.draw(img)
                self.assertGreater(count_near(img, primary, 45, 64), 5)
                self.assertGreater(count_near(img, primary, 12, 240), 5)
                for y in range(h // 2):
                    for x in range(w // 2, w):
                        pixel = img.get(x, y)
                        if pixel.a >= 240:
                            self.assertFalse(
                                near(pixel, primary, 12), (mode, palette, x, y, pixel)
                            )

                reduced = AetherButton(
                    theme.with_reduced_motion(True), "Focus", ButtonVariant.SECONDARY
                )
                reduced.rect = Rect(0, 0, w, h)
                reduced.show_focus_ring = True
                reduced_img = new_canvas(w, h)
                reduced.draw(reduced_img)
                self.assertEqual(diff_pixels(img, reduced_img), 0)
                self.assertGreater(count_near(reduced_img, primary, 45, 64), 5)


class FilledFocusHighlightTest(unittest.TestCase):
    PALETTES = (
        PaletteName.DEFAULT,
        PaletteName.ICE,
        PaletteName.BLUSH,
        PaletteName.TWILIGHT,
        PaletteName.MIDNIGHT,
    )

    def test_focus_highlight_color_contrast_rule(self):
        black = Color(0, 0, 0, 255)
        white = Color(255, 255, 255, 255)
        light_highlight = focus_highlight_color(black, white)
        self.assertEqual(light_highlight, white)
        self.assertEqual(light_highlight.a, 255)
        dark_highlight = focus_highlight_color(white, black)
        self.assertEqual((dark_highlight.r, dark_highlight.g, dark_highlight.b), (0, 0, 0))
        self.assertAlmostEqual(dark_highlight.a / 255.0, A.FOCUS_CONTRAST_ALPHA, places=2)
        self.assertEqual(focus_highlight_color(black, black).a, 255)
        fallback_dark = focus_highlight_color(white, white)
        self.assertAlmostEqual(fallback_dark.a / 255.0, A.FOCUS_CONTRAST_ALPHA, places=2)

    def test_primary_and_danger_buttons_follow_fill_contrast(self):
        for mode in (ThemeMode.LIGHT, ThemeMode.DARK):
            for palette in self.PALETTES:
                theme = default_theme().with_theme_mode(mode).with_palette_name(palette)
                for variant, role, on_role in (
                    (ButtonVariant.PRIMARY, ColorRole.PRIMARY, ColorRole.ON_PRIMARY),
                    (ButtonVariant.DANGER, ColorRole.DANGER, ColorRole.ON_DANGER),
                ):
                    button = AetherButton(theme, "Go", variant)
                    w, h = button.preferred_size()
                    button.rect = Rect(0, 0, w, h)
                    base_img = new_canvas(w, h)
                    button.draw(base_img)
                    button.show_focus_ring = True
                    focused = new_canvas(w, h)
                    button.draw(focused)
                    highlight = focus_highlight_color(
                        theme.color(role), theme.color(on_role)
                    )
                    if mode == ThemeMode.LIGHT:
                        self.assertEqual(highlight.a, 255)
                        self.assertGreater(highlight.luminance, 0.5)
                    else:
                        self.assertAlmostEqual(
                            highlight.a / 255.0, A.FOCUS_CONTRAST_ALPHA, places=2
                        )
                        self.assertLess(highlight.luminance, 0.5)
                    self.assertGreater(
                        count_highlight_matches(focused, base_img, highlight),
                        5,
                        (mode, palette, variant),
                    )
                    center_x = w / 2.0
                    center_y = h / 2.0
                    for y in range(h):
                        for x in range(w):
                            if focused.get(x, y) == base_img.get(x, y):
                                continue
                            self.assertLessEqual(x, center_x + 2, (mode, palette, variant))
                            self.assertGreaterEqual(y, center_y - 2, (mode, palette, variant))

    def test_secondary_button_keeps_primary_focus(self):
        for mode in (ThemeMode.LIGHT, ThemeMode.DARK):
            for palette in self.PALETTES:
                theme = default_theme().with_theme_mode(mode).with_palette_name(palette)
                button = AetherButton(theme, "More", ButtonVariant.SECONDARY)
                w, h = button.preferred_size()
                button.rect = Rect(0, 0, w, h)
                base_img = new_canvas(w, h)
                button.draw(base_img)
                button.show_focus_ring = True
                focused = new_canvas(w, h)
                button.draw(focused)
                highlight = theme.color(ColorRole.PRIMARY)
                self.assertEqual(highlight.a, 255)
                self.assertGreater(
                    count_highlight_matches(focused, base_img, highlight, tol=20),
                    5,
                    (mode, palette),
                )


class ShowcaseArgsTest(unittest.TestCase):
    def test_parse_args_and_theme_flags(self):
        from aether_ui import showcase

        defaults = showcase.parse_args([])
        self.assertEqual(defaults["out"], "")
        self.assertFalse(defaults["dark"])
        self.assertFalse(defaults["fallback"])
        self.assertEqual(defaults["palette"], PaletteName.DEFAULT)
        self.assertFalse(defaults["help"])

        parsed = showcase.parse_args(
            ["--out", "build/showcase.png", "--dark", "--fallback", "--palette", "ice"]
        )
        self.assertEqual(parsed["out"], "build/showcase.png")
        self.assertTrue(parsed["dark"])
        self.assertTrue(parsed["fallback"])
        self.assertEqual(parsed["palette"], PaletteName.ICE)

        stdout = showcase.parse_args(["--out", "-", "--palette", "bogus"])
        self.assertEqual(stdout["out"], "-")
        self.assertEqual(stdout["palette"], PaletteName.DEFAULT)
        positional = showcase.parse_args(["out.png", "-o", "other.png"])
        self.assertEqual(positional["out"], "other.png")
        with self.assertRaises(ValueError):
            showcase.parse_args(["--bogus"])
        with self.assertRaises(ValueError):
            showcase.parse_args(["--out"])

        theme = showcase.build_theme(dark=True, fallback=True, palette="blush")
        self.assertEqual(theme.theme_mode, ThemeMode.DARK)
        self.assertEqual(theme.palette_name, PaletteName.BLUSH)
        self.assertFalse(theme.backdrop_blur_available)
        self.assertEqual(theme.container_mode, ContainerMode.ON)
        theme2 = showcase.build_theme(dark=False, fallback=False, palette=PaletteName.MIDNIGHT)
        self.assertTrue(theme2.backdrop_blur_available)
        self.assertEqual(theme2.theme_mode, ThemeMode.LIGHT)
        self.assertEqual(theme2.palette_name, PaletteName.MIDNIGHT)


if __name__ == "__main__":
    unittest.main()
