# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

import os
import sys
import unittest

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

from aether_ui import (
    CONTROL_CHROME,
    SPACING,
    AetherDialog,
    AetherToast,
    Canvas,
    ColorRole,
    ContainerMode,
    Density,
    DialogBackdrop,
    RadiusMode,
    RadiusShape,
    Rect,
    SurfaceMode,
    ThemeMode,
    ToastTone,
    TransparencyLevel,
    TypographyRole,
    default_theme,
    measure_text,
    mix,
    parse_hex,
    with_alpha,
)
from aether_ui import overlays as O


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
            pixel = canvas.get(x, y)
            if pixel.a >= 200 and near(pixel, want, tol):
                count += 1
    return count


def count_near(canvas, want, tol, min_alpha=64):
    count = 0
    for y in range(canvas.height):
        for x in range(canvas.width):
            pixel = canvas.get(x, y)
            if pixel.a >= min_alpha and near(pixel, want, tol):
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


def assert_no_border(test, canvas, shape, border):
    points = (
        (shape.x + shape.w // 2, shape.y + 2),
        (shape.x + shape.w // 2, shape.y + shape.h - 3),
    )
    for px, py in points:
        if px < 0 or py < 0 or px >= canvas.width or py >= canvas.height:
            continue
        pixel = canvas.get(px, py)
        if pixel.a >= 200 and near(pixel, border, 12):
            test.fail(f"unexpected solid border colour at ({px},{py}): {pixel}")


class OverlayTokenDimensionTest(unittest.TestCase):
    def test_constants_trace_to_tokens(self):
        self.assertEqual(O.DIALOG_MAX_WIDTH, 520)
        self.assertEqual(O.DIALOG_EDGE_MARGIN, SPACING[3])
        self.assertEqual(O.DIALOG_ACTION_PADDING, SPACING[2])
        self.assertEqual(O.DIALOG_CLOSE_SIZE, SPACING[4])
        self.assertEqual(O.DIALOG_HEADER_BODY_GAP, SPACING[2])
        self.assertEqual(O.DIALOG_ACTIONS_GAP, SPACING[3])
        self.assertEqual(O.DIALOG_ACTION_GAP, SPACING[0])
        self.assertEqual(O.DIALOG_OFFSET_Y, SPACING[1])
        self.assertEqual(O.DIALOG_SCALE_START, O.MOTION_PRESS_SCALE)
        self.assertEqual(O.TOAST_DEFAULT_DURATION_MS, 4000)
        self.assertEqual(O.TOAST_PREFERRED_WIDTH, SPACING[6] * 8)
        self.assertEqual(O.TOAST_MIN_HEIGHT, SPACING[6])
        self.assertEqual(O.TOAST_PADDING_V, SPACING[2])
        self.assertEqual(O.TOAST_PADDING_H, SPACING[3])
        self.assertEqual(O.TOAST_CONTENT_GAP, SPACING[2])
        self.assertEqual(O.TOAST_DOT_SIZE, SPACING[1])
        self.assertEqual(O.TOAST_ENTER_OFFSET_Y, SPACING[1])
        self.assertEqual(O.TOAST_ENTER_SCALE_START, O.MOTION_PRESS_SCALE)

    def test_preferred_sizes_follow_density(self):
        for density, control_height, card_padding in (
            (Density.COMPACT, 36, 16),
            (Density.COMFORTABLE, 40, 24),
            (Density.SPACIOUS, 44, 32),
        ):
            theme = default_theme().with_density(density)
            dialog = AetherDialog(theme, "T", "M")
            dialog.add_action("OK")
            self.assertEqual(
                dialog.preferred_size(),
                (
                    520 + O.DIALOG_EDGE_MARGIN * 2,
                    card_padding * 2
                    + O.DIALOG_CLOSE_SIZE
                    + O.DIALOG_HEADER_BODY_GAP
                    + TypographyRole.BODY.line_height
                    + O.DIALOG_ACTIONS_GAP
                    + control_height
                    + O.DIALOG_EDGE_MARGIN * 2,
                ),
            )
            toast = AetherToast(theme, "OK", ToastTone.INFO)
            tw, th = toast.preferred_size()
            self.assertEqual(tw, SPACING[6] * 8 + CONTROL_CHROME * 2)
            self.assertEqual(
                th,
                max(SPACING[6], TypographyRole.CONTROL.line_height + SPACING[2] * 2)
                + CONTROL_CHROME * 2,
            )

    def test_dialog_backdrop_and_toast_tone_presets(self):
        self.assertEqual(DialogBackdrop.from_key("subtle"), DialogBackdrop.SUBTLE)
        self.assertEqual(DialogBackdrop.from_key("STRONG"), DialogBackdrop.STRONG)
        self.assertEqual(DialogBackdrop.from_key("none"), DialogBackdrop.NONE)
        self.assertEqual(DialogBackdrop.from_key("bogus"), DialogBackdrop.DEFAULT)
        self.assertEqual(DialogBackdrop.SUBTLE.key, "subtle")
        self.assertEqual(DialogBackdrop.DEFAULT.opacity(TransparencyLevel.MICA), 0.42)
        self.assertEqual(DialogBackdrop.DEFAULT.opacity(TransparencyLevel.FROSTED), 0.34)
        self.assertEqual(DialogBackdrop.DEFAULT.opacity(TransparencyLevel.ULTRA), 0.26)
        self.assertEqual(DialogBackdrop.DEFAULT.opacity(TransparencyLevel.REDUCED), 0.42)
        self.assertEqual(DialogBackdrop.SUBTLE.opacity(TransparencyLevel.MICA), 0.24)
        self.assertEqual(DialogBackdrop.STRONG.opacity(TransparencyLevel.MICA), 0.62)
        self.assertEqual(DialogBackdrop.NONE.opacity(TransparencyLevel.MICA), 0.0)
        self.assertEqual(ToastTone.INFO.key, "info")
        self.assertEqual(ToastTone.SUCCESS.key, "success")
        self.assertEqual(ToastTone.WARNING.key, "warning")
        self.assertEqual(ToastTone.DANGER.key, "danger")


class DialogTest(unittest.TestCase):
    def test_layout_helpers_and_state(self):
        theme = default_theme()
        dialog = AetherDialog(theme, "CONFIRM", "DELETE THE ITEM?")
        dialog.add_action("CANCEL")
        dialog.add_action("DELETE")
        self.assertTrue(dialog.open)
        self.assertEqual(dialog.progress, 1.0)
        self.assertEqual(dialog.backdrop, DialogBackdrop.DEFAULT)
        self.assertEqual(dialog.message_lines(), ["DELETE THE ITEM?"])
        self.assertEqual(dialog.action_height(), theme.density.control_height)
        w, h = dialog.preferred_size()
        self.assertEqual(w, 520 + O.DIALOG_EDGE_MARGIN * 2)
        self.assertGreater(h, O.DIALOG_EDGE_MARGIN * 2)

        dialog.rect = Rect(0, 0, 640, 480)
        card = dialog.card_bounds()
        pad = theme.density.card_padding
        self.assertEqual(card.w, 520)
        self.assertEqual(card.h, dialog.desired_card_height())
        self.assertEqual(card.x, (640 - card.w) // 2)
        self.assertEqual(card.y, (480 - card.h) // 2)
        close = dialog.close_bounds()
        self.assertEqual((close.w, close.h), (24, 24))
        self.assertEqual(
            (close.x, close.y),
            (card.x + card.w - pad - 24, card.y + pad),
        )

        layout = dialog.layout_for_card(card)
        self.assertEqual(len(layout.actions), 2)
        self.assertEqual(layout.title.w, card.w - pad * 2 - 24 - SPACING[1])
        self.assertGreater(layout.message_y, card.y + pad + 24)
        last = layout.actions[-1]
        self.assertEqual(last.x + last.w, card.x + card.w - pad)
        self.assertEqual(last.y, card.y + card.h - pad - theme.density.control_height)
        gap = layout.actions[1].x - (layout.actions[0].x + layout.actions[0].w)
        self.assertEqual(gap, O.DIALOG_ACTION_GAP)
        for index, label in enumerate(dialog.actions):
            text_w, _ = measure_text(label, TypographyRole.CONTROL.size)
            if TypographyRole.CONTROL.weight >= 600:
                text_w += 1
            self.assertEqual(layout.actions[index].w, max(56, text_w + O.DIALOG_ACTION_PADDING * 2))

        narrow = dialog.compute_layout(300, 500)
        self.assertEqual(narrow.card.w, 300 - O.DIALOG_EDGE_MARGIN * 2)
        self.assertEqual(narrow.card.x, O.DIALOG_EDGE_MARGIN)
        short = dialog.compute_layout(640, 100)
        self.assertEqual(short.card.h, 100 - O.DIALOG_EDGE_MARGIN * 2)
        self.assertEqual(dialog.compute_layout(0, 0).card.w, 0)

        empty = AetherDialog(theme, "", "")
        self.assertEqual(empty.message_lines(), [])
        self.assertEqual(empty.action_height(), 0)
        self.assertLess(empty.preferred_size()[1], h)
        self.assertEqual(empty.desired_card_height(), pad * 2 + O.DIALOG_CLOSE_SIZE)

        base_message = AetherDialog(theme, "", "LINE")
        multiline = AetherDialog(theme, "T", "LINE ONE\nLINE TWO")
        self.assertEqual(multiline.message_lines(), ["LINE ONE", "LINE TWO"])
        self.assertEqual(
            multiline.desired_card_height(),
            base_message.desired_card_height() + TypographyRole.BODY.line_height,
        )

        dialog.set_progress(2)
        self.assertEqual(dialog.progress, 1.0)
        dialog.set_progress(-1)
        self.assertEqual(dialog.progress, 0.0)
        dialog.hide()
        self.assertEqual((dialog.open, dialog.progress), (False, 0.0))
        dialog.set_open(True)
        self.assertEqual((dialog.open, dialog.progress), (True, 1.0))
        dialog.set_open(False)
        self.assertFalse(dialog.open)
        dialog.show()
        self.assertTrue(dialog.open)

        for preset, expected in (
            (DialogBackdrop.DEFAULT, 0.42),
            (DialogBackdrop.SUBTLE, 0.24),
            (DialogBackdrop.STRONG, 0.62),
            (DialogBackdrop.NONE, 0.0),
        ):
            dialog.set_backdrop(preset)
            self.assertEqual(dialog.backdrop, preset)
            self.assertAlmostEqual(dialog.effective_backdrop_opacity(), expected)

        dialog.set_backdrop(DialogBackdrop.STRONG)
        dialog.set_backdrop_opacity(0.5)
        self.assertEqual(dialog.effective_backdrop_opacity(), 0.5)
        dialog.set_backdrop_opacity(2)
        self.assertEqual(dialog.effective_backdrop_opacity(), 1.0)
        dialog.set_backdrop_opacity(-1)
        self.assertEqual(dialog.effective_backdrop_opacity(), 0.0)
        dialog.clear_backdrop_opacity()
        self.assertEqual(dialog.effective_backdrop_opacity(), 0.62)

        frosted = AetherDialog(theme.with_transparency_level(TransparencyLevel.FROSTED), "T", "M")
        self.assertAlmostEqual(frosted.effective_backdrop_opacity(), 0.34)

    def test_rendering_backdrop_panel_states_and_overrides(self):
        theme = default_theme()
        w, h = 560, 230
        dialog = AetherDialog(theme, "CONFIRM", "DELETE THE ITEM?")
        dialog.add_action("CANCEL")
        dialog.add_action("DELETE")
        dialog.rect = Rect(0, 0, w, h)
        canvas = new_canvas(w, h)
        dialog.draw(canvas)

        want_scrim = TransparencyLevel.MICA.dialog_backdrop_opacity
        corner = canvas.get(2, 2)
        self.assertLessEqual(abs(corner.a - round(want_scrim * 255)), 2)
        self.assertTrue(near(corner, with_alpha(parse_hex("#11152d"), want_scrim), 6), corner)

        card = dialog.card_bounds()
        pad = theme.density.card_padding
        panel = canvas.get(card.x + pad // 2, card.y + card.h // 2)
        self.assertEqual(panel.a, 255)
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.SURFACE), 30), 100)
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.TEXT), 55), 5)
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.PRIMARY), 60), 20)
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.ON_PRIMARY), 40), 2)
        close = dialog.close_bounds()
        self.assertEqual((close.w, close.h), (24, 24))

        for preset, expected in (
            (DialogBackdrop.SUBTLE, 0.24),
            (DialogBackdrop.STRONG, 0.62),
        ):
            dialog.set_backdrop(preset)
            probe = new_canvas(w, h)
            dialog.draw(probe)
            self.assertLessEqual(abs(probe.get(2, 2).a - round(expected * 255)), 2)

        dialog.set_backdrop(DialogBackdrop.NONE)
        none_img = new_canvas(w, h)
        dialog.draw(none_img)
        self.assertEqual(none_img.get(2, 2).a, 0)
        self.assertGreater(count_near_opaque(none_img, theme.color(ColorRole.SURFACE), 30), 100)

        dark = AetherDialog(default_theme().with_theme_mode(ThemeMode.DARK), "T", "M")
        dark.set_backdrop(DialogBackdrop.STRONG)
        dark.rect = Rect(0, 0, w, h)
        dark_img = new_canvas(w, h)
        dark.draw(dark_img)
        dark_corner = dark_img.get(2, 2)
        self.assertLessEqual(abs(dark_corner.a - round(0.62 * 255)), 2)
        self.assertLessEqual(dark_corner.r, 3)
        self.assertLessEqual(dark_corner.g, 3)
        self.assertLessEqual(dark_corner.b, 3)

        dialog.set_backdrop(DialogBackdrop.DEFAULT)
        base_img = new_canvas(w, h)
        dialog.draw(base_img)
        dialog.show_focus_ring = True
        focus_img = new_canvas(w, h)
        dialog.draw(focus_img)
        self.assertGreater(count_near(focus_img, theme.color(ColorRole.PRIMARY), 45, 64), 5)
        dialog.show_focus_ring = False

        dialog.hovered = True
        hover_img = new_canvas(w, h)
        dialog.draw(hover_img)
        self.assertGreater(diff_pixels(base_img, hover_img), 5)
        dialog.pressed = True
        pressed_img = new_canvas(w, h)
        dialog.draw(pressed_img)
        self.assertGreater(diff_pixels(hover_img, pressed_img), 2)
        dialog.hovered = False
        dialog.pressed = False

        dialog.set_progress(0.5)
        half_img = new_canvas(w, h)
        dialog.draw(half_img)
        self.assertGreater(diff_pixels(base_img, half_img), 100)
        self.assertLess(half_img.get(2, 2).a, base_img.get(2, 2).a)
        dialog.set_progress(0)
        zero_img = new_canvas(w, h)
        dialog.draw(zero_img)
        self.assertEqual(max_alpha(zero_img), 0)
        dialog.show()
        dialog.open = False
        closed_img = new_canvas(w, h)
        dialog.draw(closed_img)
        self.assertEqual(max_alpha(closed_img), 0)
        dialog.show()

        dialog.disabled = True
        disabled_img = new_canvas(w, h)
        dialog.draw(disabled_img)
        disabled_panel = disabled_img.get(card.x + pad // 2, card.y + card.h // 2).a
        self.assertLess(disabled_panel, 255)
        self.assertGreater(disabled_panel, 100)
        dialog.disabled = False

        ultra_theme = (
            default_theme()
            .with_backdrop_blur_available(True)
            .with_surface_mode(SurfaceMode.ULTRA)
        )
        ud = AetherDialog(ultra_theme, "T", "M")
        ud.rect = Rect(0, 0, w, h)
        ud.set_backdrop(DialogBackdrop.NONE)
        ucard = ud.card_bounds()
        ux, uy = ucard.x + pad // 2, ucard.y + ucard.h // 2
        ultra_img = new_canvas(w, h)
        ud.draw(ultra_img)
        ultra_alpha = ultra_img.get(ux, uy).a
        self.assertGreater(ultra_alpha, 0)
        self.assertLess(ultra_alpha, 255)
        ud.set_surface_mode_override(SurfaceMode.SOLID)
        solid_img = new_canvas(w, h)
        ud.draw(solid_img)
        self.assertEqual(solid_img.get(ux, uy).a, 255)
        ud.set_surface_mode_override(None)
        ud.set_transparency_override(TransparencyLevel.REDUCED)
        reduced_img = new_canvas(w, h)
        ud.draw(reduced_img)
        self.assertEqual(reduced_img.get(ux, uy).a, 255)

        rd = AetherDialog(theme, "T", "M")
        rd.rect = Rect(0, 0, w, h)
        rd.set_backdrop(DialogBackdrop.NONE)
        rcard = rd.card_bounds()
        round_img = new_canvas(w, h)
        rd.draw(round_img)
        round_corner = round_img.get(rcard.x + 2, rcard.y + 2).a
        rd.set_radius_mode_override(RadiusMode.NONE)
        square_img = new_canvas(w, h)
        rd.draw(square_img)
        square_corner = square_img.get(rcard.x + 2, rcard.y + 2).a
        self.assertGreater(square_corner, round_corner + 100)
        self.assertGreater(square_corner, 200)
        self.assertEqual(rd.effective_radius(RadiusShape.PANEL), 0)
        rd.set_radius_mode_override(None)

        def render_dialog(theme_value):
            current = AetherDialog(theme_value, "T", "M")
            current.add_action("OK")
            current.rect = Rect(0, 0, w, h)
            image = new_canvas(w, h)
            current.draw(image)
            return image

        self.assertEqual(
            diff_pixels(
                render_dialog(theme.with_container_mode(ContainerMode.OFF)),
                render_dialog(theme.with_container_mode(ContainerMode.ON)),
            ),
            0,
        )
        local = AetherDialog(theme, "T", "M")
        local.add_action("OK")
        local.rect = Rect(0, 0, w, h)
        base_local = new_canvas(w, h)
        local.draw(base_local)
        local.set_container_mode_override(ContainerMode.ON)
        override_local = new_canvas(w, h)
        local.draw(override_local)
        self.assertEqual(diff_pixels(base_local, override_local), 0)
        self.assertEqual(local.effective_container_mode(), ContainerMode.ON)

        clean = new_canvas(w, h)
        clean_dialog = AetherDialog(theme, "T", "M")
        clean_dialog.rect = Rect(0, 0, w, h)
        clean_dialog.set_backdrop(DialogBackdrop.NONE)
        clean_card = clean_dialog.card_bounds()
        clean_dialog.draw(clean)
        assert_no_border(self, clean, clean_card, theme.color(ColorRole.BORDER))


class ToastTest(unittest.TestCase):
    def test_helpers_timer_fields_and_preferred_size(self):
        theme = default_theme()
        toast = AetherToast(theme, "SAVED", ToastTone.SUCCESS)
        self.assertTrue(toast.active)
        self.assertFalse(toast.leaving)
        self.assertEqual(toast.progress, 1.0)
        self.assertEqual(toast.duration_ms, O.TOAST_DEFAULT_DURATION_MS)
        self.assertEqual(toast.timer_progress, 0.0)
        self.assertEqual(toast.remaining_fraction(), 1.0)
        self.assertEqual(toast.lines(), ["SAVED"])
        w, h = toast.preferred_size()
        shape_h = max(O.TOAST_MIN_HEIGHT, TypographyRole.CONTROL.line_height + O.TOAST_PADDING_V * 2)
        self.assertEqual((w, h), (O.TOAST_PREFERRED_WIDTH + CONTROL_CHROME * 2, shape_h + CONTROL_CHROME * 2))

        long_text = "THIS IS A MUCH LONGER TOAST MESSAGE THAT EXCEEDS THE PREFERRED WIDTH"
        long_toast = AetherToast(theme, long_text, ToastTone.INFO)
        lw, _ = long_toast.preferred_size()
        text_w, _ = measure_text(long_text, TypographyRole.CONTROL.size)
        self.assertEqual(
            lw,
            O.TOAST_DOT_SIZE
            + O.TOAST_CONTENT_GAP
            + text_w
            + O.TOAST_PADDING_H * 2
            + CONTROL_CHROME * 2,
        )
        self.assertGreater(lw, O.TOAST_PREFERRED_WIDTH + CONTROL_CHROME * 2)

        two_line = AetherToast(theme, "LINE ONE\nLINE TWO", ToastTone.INFO)
        self.assertEqual(two_line.lines(), ["LINE ONE", "LINE TWO"])
        self.assertEqual(
            two_line.preferred_size()[1],
            max(
                O.TOAST_MIN_HEIGHT,
                2 * TypographyRole.CONTROL.line_height + O.TOAST_PADDING_V * 2,
            )
            + CONTROL_CHROME * 2,
        )

        toast.set_duration(-5)
        self.assertEqual(toast.duration_ms, 0)
        toast.set_duration(3000)
        self.assertEqual(toast.duration_ms, 3000)
        toast.set_timer_progress(0.25)
        self.assertEqual(toast.timer_progress, 0.25)
        self.assertAlmostEqual(toast.remaining_fraction(), 0.75)
        toast.set_timer_progress(2)
        self.assertEqual((toast.timer_progress, toast.remaining_fraction()), (1.0, 0.0))
        toast.set_timer_progress(-1)
        self.assertEqual((toast.timer_progress, toast.remaining_fraction()), (0.0, 1.0))

        toast.set_progress(2)
        self.assertEqual(toast.progress, 1.0)
        toast.set_progress(-1)
        self.assertEqual(toast.progress, 0.0)
        toast.show()
        self.assertEqual((toast.active, toast.leaving, toast.progress), (True, False, 1.0))
        toast.begin_dismiss()
        self.assertEqual((toast.active, toast.leaving), (True, True))
        toast.dismiss()
        self.assertEqual((toast.active, toast.leaving, toast.progress), (False, False, 0.0))

    def test_tones_rendering_progress_and_overrides(self):
        theme = default_theme()
        cases = (
            (ToastTone.INFO, "INFO", ColorRole.SURFACE, ColorRole.TEXT, ColorRole.ACCENT),
            (ToastTone.SUCCESS, "SAVED", ColorRole.SUCCESS_SOFT, ColorRole.SUCCESS, ColorRole.SUCCESS),
            (ToastTone.WARNING, "CHECK", ColorRole.WARNING_SOFT, ColorRole.WARNING, ColorRole.WARNING),
            (ToastTone.DANGER, "FAILED", ColorRole.DANGER_SOFT, ColorRole.DANGER, ColorRole.DANGER),
        )
        for tone, text, fill_role, text_role, dot_role in cases:
            toast = AetherToast(theme, text, tone)
            tw, th = toast.preferred_size()
            toast.rect = Rect(0, 0, tw, th)
            img = new_canvas(tw, th)
            toast.draw(img)
            self.assertGreater(count_near_opaque(img, theme.color(fill_role), 30), 100, tone)
            self.assertGreater(count_near_opaque(img, theme.color(text_role), 45), 2, tone)
            self.assertGreater(count_near_opaque(img, theme.color(dot_role), 45), 2, tone)
            assert_no_border(
                self,
                img,
                Rect(0, 0, tw, th).inset(CONTROL_CHROME),
                theme.color(ColorRole.BORDER),
            )

        toast = AetherToast(theme, "SAVED", ToastTone.SUCCESS)
        tw, th = toast.preferred_size()
        toast.rect = Rect(0, 0, tw, th)
        full_img = new_canvas(tw, th)
        toast.draw(full_img)
        toast.set_progress(0.5)
        half_img = new_canvas(tw, th)
        toast.draw(half_img)
        self.assertGreater(diff_pixels(full_img, half_img), 100)
        self.assertLess(max_alpha(half_img), max_alpha(full_img))
        toast.set_progress(0)
        zero_img = new_canvas(tw, th)
        toast.draw(zero_img)
        self.assertEqual(max_alpha(zero_img), 0)
        toast.show()
        toast.begin_dismiss()
        leaving_img = new_canvas(tw, th)
        toast.draw(leaving_img)
        self.assertGreater(max_alpha(leaving_img), 0)
        toast.dismiss()
        dismissed_img = new_canvas(tw, th)
        toast.draw(dismissed_img)
        self.assertEqual(max_alpha(dismissed_img), 0)

        offset_toast = AetherToast(theme, "SAVED", ToastTone.SUCCESS)
        offset_toast.rect = Rect(40, 30, tw, th)
        offset_canvas = new_canvas(460, 140)
        offset_toast.draw(offset_canvas)
        self.assertGreater(
            offset_canvas.get(40 + CONTROL_CHROME + tw // 2, 30 + CONTROL_CHROME + th // 2).a,
            0,
        )
        self.assertEqual(offset_canvas.get(2, 2).a, 0)

        ultra_theme = (
            default_theme()
            .with_backdrop_blur_available(True)
            .with_surface_mode(SurfaceMode.ULTRA)
        )
        ut = AetherToast(ultra_theme, "SAVED", ToastTone.SUCCESS)
        uw, uh = ut.preferred_size()
        ut.rect = Rect(0, 0, uw, uh)
        ushape = Rect(0, 0, uw, uh).inset(CONTROL_CHROME)
        sx, sy = ushape.x + ushape.w // 2, ushape.y + 5
        ultra_img = new_canvas(uw, uh)
        ut.draw(ultra_img)
        ultra_alpha = ultra_img.get(sx, sy).a
        self.assertGreater(ultra_alpha, 0)
        self.assertLess(ultra_alpha, 255)
        ut.set_surface_mode_override(SurfaceMode.SOLID)
        solid_img = new_canvas(uw, uh)
        ut.draw(solid_img)
        self.assertEqual(solid_img.get(sx, sy).a, 255)
        ut.set_surface_mode_override(None)
        ut.set_transparency_override(TransparencyLevel.REDUCED)
        reduced_img = new_canvas(uw, uh)
        ut.draw(reduced_img)
        self.assertEqual(reduced_img.get(sx, sy).a, 255)

        rounded = AetherToast(theme, "SAVED", ToastTone.SUCCESS)
        rounded.rect = Rect(0, 0, tw, th)
        rounded_shape = Rect(0, 0, tw, th).inset(CONTROL_CHROME)
        round_img = new_canvas(tw, th)
        rounded.draw(round_img)
        round_corner = round_img.get(rounded_shape.x + 2, rounded_shape.y + 2).a
        rounded.set_radius_mode_override(RadiusMode.NONE)
        none_img = new_canvas(tw, th)
        rounded.draw(none_img)
        none_corner = none_img.get(rounded_shape.x + 2, rounded_shape.y + 2).a
        self.assertGreater(none_corner, round_corner + 100)
        rounded.set_radius_mode_override(None)

        def render_toast(theme_value):
            current = AetherToast(theme_value, "SAVED", ToastTone.SUCCESS)
            cw, ch = current.preferred_size()
            current.rect = Rect(0, 0, cw, ch)
            image = new_canvas(cw, ch)
            current.draw(image)
            return image

        self.assertEqual(
            diff_pixels(
                render_toast(theme.with_container_mode(ContainerMode.OFF)),
                render_toast(theme.with_container_mode(ContainerMode.ON)),
            ),
            0,
        )
        local = AetherToast(theme, "SAVED", ToastTone.SUCCESS)
        cw, ch = local.preferred_size()
        local.rect = Rect(0, 0, cw, ch)
        base_local = new_canvas(cw, ch)
        local.draw(base_local)
        local.set_container_mode_override(ContainerMode.ON)
        override_local = new_canvas(cw, ch)
        local.draw(override_local)
        self.assertEqual(diff_pixels(base_local, override_local), 0)
        self.assertEqual(local.effective_container_mode(), ContainerMode.ON)

        timer_a = AetherToast(theme, "SAVED", ToastTone.SUCCESS)
        timer_b = AetherToast(theme, "SAVED", ToastTone.SUCCESS)
        timer_b.set_timer_progress(0.5)
        self.assertEqual(timer_a.remaining_fraction(), 1.0)
        self.assertEqual(timer_b.remaining_fraction(), 0.5)


if __name__ == "__main__":
    unittest.main()
