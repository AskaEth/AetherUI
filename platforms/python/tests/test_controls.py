# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

import os
import sys
import unittest

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

import aether_ui as A
from aether_ui import (
    CONTROL_CHROME,
    SPACING,
    AetherAlert,
    AetherCheckbox,
    AetherFieldGroup,
    AetherProgress,
    AetherRadio,
    AetherRadioGroup,
    AetherSlider,
    AetherSwitch,
    AetherTabs,
    AlertTone,
    Canvas,
    ColorRole,
    ContainerMode,
    Orientation,
    PaletteName,
    Density,
    RadiusMode,
    RadiusShape,
    Rect,
    SurfaceMode,
    ThemeMode,
    TransparencyLevel,
    TypographyRole,
    composite_over,
    default_theme,
    focus_highlight_color,
    measure_text,
    track_ink,
)
from aether_ui import controls as C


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
    for i in range(0, len(a.data), 4):
        if (
            abs(a.data[i] - b.data[i]) > 2
            or abs(a.data[i + 1] - b.data[i + 1]) > 2
            or abs(a.data[i + 2] - b.data[i + 2]) > 2
            or abs(a.data[i + 3] - b.data[i + 3]) > 2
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


def draw_component(component, w, h, x=0, y=0):
    component.rect = Rect(x, y, w, h)
    canvas = new_canvas(w, h)
    component.draw(canvas)
    return canvas


class TokenDimensionAlignmentTest(unittest.TestCase):
    def test_control_constants_trace_to_spacing_tokens(self):
        self.assertEqual(C.CHECKBOX_LABEL_GAP, SPACING[1])
        self.assertEqual(C.RADIO_LABEL_GAP, SPACING[1])
        self.assertEqual(C.SLIDER_PREFERRED_WIDTH, SPACING[6] * 5)
        self.assertEqual(C.PROGRESS_PREFERRED_WIDTH, SPACING[6] * 5)
        self.assertEqual(C.ALERT_MIN_HEIGHT, SPACING[6])
        self.assertEqual(C.ALERT_PADDING_V, SPACING[2])
        self.assertEqual(C.ALERT_PADDING_H, SPACING[3])
        self.assertEqual(C.ALERT_CONTENT_GAP, SPACING[2])
        self.assertEqual(C.ALERT_DOT_SIZE, SPACING[1])
        self.assertEqual(C.ALERT_TITLE_GAP, SPACING[0])
        self.assertEqual(C.TABS_PADDING, SPACING[0])
        self.assertEqual(C.TABS_GAP, SPACING[0])
        self.assertEqual(C.TABS_HORIZONTAL_PADDING, SPACING[2])
        self.assertEqual(C.TABS_MIN_WIDTH, SPACING[6])

    def test_preferred_sizes_follow_density_and_typography(self):
        for density, control_height in (
            (Density.COMPACT, 36),
            (Density.COMFORTABLE, 40),
            (Density.SPACIOUS, 44),
        ):
            theme = default_theme().with_density(density)
            slider = AetherSlider(theme, 0, 100, 0)
            self.assertEqual(
                slider.preferred_size(),
                (C.SPACING[6] * 5, control_height + CONTROL_CHROME * 2),
            )
            progress = AetherProgress(theme, 0.5)
            self.assertEqual(progress.preferred_size(), (240, 8 + CONTROL_CHROME * 2))
            tabs = AetherTabs(theme)
            tabs.add_tab("Overview")
            self.assertEqual(tabs.preferred_size()[1], control_height + CONTROL_CHROME * 2)

        theme = default_theme()
        checkbox = AetherCheckbox(theme, "Remember", False)
        text_w, _ = measure_text("Remember", TypographyRole.CONTROL.size)
        expected_w = CONTROL_CHROME * 2 + C.CHECKBOX_BOX_SIZE + C.CHECKBOX_LABEL_GAP + text_w + 1
        expected_h = max(C.CHECKBOX_BOX_SIZE, TypographyRole.CONTROL.line_height) + CONTROL_CHROME * 2
        self.assertEqual(checkbox.preferred_size(), (expected_w, expected_h))

        bare = AetherRadio(theme, "", False)
        self.assertEqual(
            bare.preferred_size(),
            (CONTROL_CHROME * 2 + C.RADIO_BOX_SIZE, expected_h),
        )

        tabs = AetherTabs(theme)
        for label in ("Overview", "Records", "Settings"):
            tabs.add_tab(label)
        widths, total = tabs.tab_widths()
        expected_total = C.TABS_PADDING * 2 + C.TABS_GAP * 2 + sum(widths)
        self.assertEqual(total, expected_total)
        for index, label in enumerate(tabs.labels):
            text_w, _ = measure_text(label, TypographyRole.CONTROL.size)
            self.assertEqual(
                widths[index],
                max(C.TABS_MIN_WIDTH, text_w + 1 + C.TABS_HORIZONTAL_PADDING * 2),
            )
        self.assertEqual(
            tabs.preferred_size(),
            (expected_total + CONTROL_CHROME * 2, theme.density.control_height + CONTROL_CHROME * 2),
        )


class CheckboxTest(unittest.TestCase):
    def test_layout_pixels_and_state_transitions(self):
        theme = default_theme()
        cb = AetherCheckbox(theme, "Remember", True)
        w, h = cb.preferred_size()
        self.assertEqual((cb.checked, cb.indeterminate, cb.check_progress), (True, False, 1.0))
        canvas = draw_component(cb, w, h)
        box = Rect(CONTROL_CHROME, (h - C.CHECKBOX_BOX_SIZE) // 2, C.CHECKBOX_BOX_SIZE, C.CHECKBOX_BOX_SIZE)
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.PRIMARY), 60), 20)
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.ON_PRIMARY), 45), 8)
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.TEXT), 55), 3)
        self.assertGreater(canvas.get(box.x + 10, box.y + 3).a, 200)

        cb.uncheck()
        self.assertFalse(cb.checked)
        self.assertEqual(cb.check_progress, 0.0)
        cb.check()
        self.assertTrue(cb.checked)
        self.assertEqual(cb.check_progress, 1.0)
        cb.set_indeterminate(True)
        self.assertFalse(cb.checked)
        self.assertTrue(cb.indeterminate)
        self.assertEqual(cb.check_progress, 1.0)
        indeterminate_img = draw_component(cb, w, h)
        self.assertGreater(diff_pixels(canvas, indeterminate_img), 20)
        cb.toggle()
        self.assertTrue(cb.checked)
        self.assertFalse(cb.indeterminate)
        cb.toggle()
        self.assertFalse(cb.checked)
        cb.set_check_progress(1.5)
        self.assertEqual(cb.check_progress, 1.0)
        cb.set_check_progress(-1)
        self.assertEqual(cb.check_progress, 0.0)

        cb.set_check_progress(0.5)
        half_img = draw_component(cb, w, h)
        cb.set_check_progress(1.0)
        full_img = draw_component(cb, w, h)
        self.assertGreater(diff_pixels(half_img, full_img), 5)

        disabled = AetherCheckbox(theme, "Locked", False)
        disabled.disabled = True
        disabled.toggle()
        self.assertFalse(disabled.checked)
        disabled.press()
        self.assertFalse(disabled.pressed)
        disabled.release()
        disabled_img = draw_component(disabled, w, h)
        self.assertGreater(max_alpha(disabled_img), 50)
        self.assertLessEqual(max_alpha(disabled_img), 150)

        hover = AetherCheckbox(theme, "Remember", True)
        base = draw_component(hover, w, h)
        hover.hovered = True
        self.assertGreater(diff_pixels(base, draw_component(hover, w, h)), 20)
        hover.hovered = False
        hover.press()
        self.assertTrue(hover.pressed)
        self.assertGreater(diff_pixels(base, draw_component(hover, w, h)), 20)
        hover.release()
        self.assertFalse(hover.pressed)

        focus = AetherCheckbox(theme, "Focus", False)
        focus.show_focus_ring = True
        fw, fh = focus.preferred_size()
        focus_img = draw_component(focus, fw, fh)
        self.assertGreater(count_near(focus_img, theme.color(ColorRole.PRIMARY), 45, 64), 5)

    def test_radius_surface_and_transparency_overrides(self):
        theme = default_theme()
        cb = AetherCheckbox(theme, "Remember", True)
        w, h = cb.preferred_size()
        box = Rect(CONTROL_CHROME, (h - C.CHECKBOX_BOX_SIZE) // 2, C.CHECKBOX_BOX_SIZE, C.CHECKBOX_BOX_SIZE)
        default_img = draw_component(cb, w, h)
        default_corner = default_img.get(box.x + 1, box.y + 1).a
        cb.set_radius_mode_override(RadiusMode.NONE)
        none_img = draw_component(cb, w, h)
        none_corner = none_img.get(box.x + 1, box.y + 1).a
        self.assertEqual(cb.effective_radius(RadiusShape.MICRO), 0)
        self.assertGreater(none_corner, default_corner + 100)
        cb.set_radius_mode_override(None)
        self.assertEqual(cb.effective_radius(RadiusShape.MICRO), 8)

        translucent = theme.with_backdrop_blur_available(True)

        def sample_alpha(surface_mode=None, transparency=None):
            box_cb = AetherCheckbox(translucent, "", True)
            if surface_mode is not None:
                box_cb.set_surface_mode_override(surface_mode)
            if transparency is not None:
                box_cb.set_transparency_override(transparency)
            cw, ch = box_cb.preferred_size()
            img = draw_component(box_cb, cw, ch)
            return img.get(CONTROL_CHROME + 10, (ch - C.CHECKBOX_BOX_SIZE) // 2 + 3).a

        solid = sample_alpha(SurfaceMode.SOLID)
        mica = sample_alpha(SurfaceMode.MICA)
        frosted = sample_alpha(SurfaceMode.FROSTED)
        ultra = sample_alpha(SurfaceMode.ULTRA)
        self.assertEqual(solid, 255)
        self.assertGreater(solid, mica)
        self.assertGreater(mica, frosted)
        self.assertGreater(frosted, ultra)
        self.assertGreater(ultra, 0)
        self.assertEqual(sample_alpha(transparency=TransparencyLevel.REDUCED), 255)

        reduced_theme = translucent.with_reduced_transparency(True)
        reduced_cb = AetherCheckbox(reduced_theme, "", True)
        reduced_img = draw_component(reduced_cb, *reduced_cb.preferred_size())
        self.assertEqual(reduced_img.get(CONTROL_CHROME + 10, 8 + 3).a, 255)


class RadioTest(unittest.TestCase):
    def test_move_between_groups(self):
        old, new = AetherRadioGroup(), AetherRadioGroup()
        a = AetherRadio(default_theme(), "A", True)
        b = AetherRadio(default_theme(), "B", False)
        old.add(a)
        old.add(b)
        new.add(a)
        old.select(b)
        old.select(a)
        self.assertEqual(old.radios, [b])
        self.assertIs(old.selected(), b)
        self.assertIs(new.selected(), a)
        new.remove(a)
        self.assertIsNone(new.selected())
        self.assertTrue(a.selected)

    def test_radio_rendering_and_group_exclusion(self):
        theme = default_theme()
        radio = AetherRadio(theme, "5 MIN", True)
        w, h = radio.preferred_size()
        canvas = draw_component(radio, w, h)
        box = Rect(CONTROL_CHROME, (h - C.RADIO_BOX_SIZE) // 2, C.RADIO_BOX_SIZE, C.RADIO_BOX_SIZE)
        center_x = box.x + C.RADIO_BOX_SIZE // 2
        center_y = box.y + C.RADIO_BOX_SIZE // 2
        self.assertTrue(near(canvas.get(center_x, center_y), theme.color(ColorRole.ON_PRIMARY), 45))
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.PRIMARY), 60), 20)
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.TEXT), 55), 3)

        radio.set_selection_progress(0.5)
        half_img = draw_component(radio, w, h)
        self.assertGreater(diff_pixels(canvas, half_img), 10)
        radio.set_selection_progress(1.0)

        group = AetherRadioGroup()
        first = AetherRadio(theme, "5 MIN", True)
        second = AetherRadio(theme, "10 MIN", False)
        group.add(first)
        group.add(second)
        self.assertIs(group.selected(), first)
        group.select(second)
        self.assertTrue(second.selected)
        self.assertFalse(first.selected)
        self.assertEqual(first.selection_progress, 0.0)
        self.assertEqual(second.selection_progress, 1.0)
        self.assertIs(group.selected(), second)
        first.select()
        self.assertTrue(first.selected)
        self.assertFalse(second.selected)
        second.disabled = True
        second.select()
        self.assertFalse(second.selected)

        other = AetherRadio(theme, "15 MIN", True)
        group.add(other)
        self.assertTrue(other.selected)
        self.assertFalse(first.selected)
        self.assertIs(group.selected(), other)

    def test_radio_radius_states_and_overrides(self):
        theme = default_theme()
        radio = AetherRadio(theme, "", True)
        w, h = radio.preferred_size()
        box_x = CONTROL_CHROME
        box_y = (h - C.RADIO_BOX_SIZE) // 2
        default_img = draw_component(radio, w, h)
        default_corner = default_img.get(box_x + 1, box_y + 1).a
        radio.set_radius_mode_override(RadiusMode.NONE)
        none_img = draw_component(radio, w, h)
        none_corner = none_img.get(box_x + 1, box_y + 1).a
        self.assertGreater(none_corner, default_corner + 100)
        radio.set_radius_mode_override(RadiusMode.SUBTLE)
        subtle_corner = draw_component(radio, w, h).get(box_x + 1, box_y + 1).a
        self.assertLess(subtle_corner, none_corner - 100)
        radio.set_radius_mode_override(None)

        disabled = AetherRadio(theme, "Locked", True)
        disabled.disabled = True
        disabled.press()
        self.assertFalse(disabled.pressed)
        disabled_img = draw_component(disabled, *disabled.preferred_size())
        self.assertLessEqual(max_alpha(disabled_img), 150)

        hover = AetherRadio(theme, "Hover", True)
        base = draw_component(hover, *hover.preferred_size())
        hover.hovered = True
        self.assertGreater(diff_pixels(base, draw_component(hover, *hover.preferred_size())), 20)
        hover.hovered = False
        hover.press()
        self.assertTrue(hover.pressed)
        self.assertGreater(diff_pixels(base, draw_component(hover, *hover.preferred_size())), 20)
        hover.release()

        focus = AetherRadio(theme, "Focus", False)
        focus.show_focus_ring = True
        fw, fh = focus.preferred_size()
        self.assertGreater(
            count_near(draw_component(focus, fw, fh), theme.color(ColorRole.PRIMARY), 45, 64), 5
        )

        translucent = theme.with_backdrop_blur_available(True)
        solid = AetherRadio(translucent, "", True)
        solid.set_surface_mode_override(SurfaceMode.SOLID)
        frosted = AetherRadio(translucent, "", True)
        frosted.set_surface_mode_override(SurfaceMode.FROSTED)
        reduced = AetherRadio(translucent, "", True)
        reduced.set_transparency_override(TransparencyLevel.REDUCED)
        sw, sh = solid.preferred_size()
        solid_img = draw_component(solid, sw, sh)
        frosted_img = draw_component(frosted, sw, sh)
        reduced_img = draw_component(reduced, sw, sh)
        sample_x = CONTROL_CHROME + 10
        sample_y = (sh - C.RADIO_BOX_SIZE) // 2 + 3
        self.assertEqual(solid_img.get(sample_x, sample_y).a, 255)
        self.assertLess(frosted_img.get(sample_x, sample_y).a, 255)
        self.assertEqual(reduced_img.get(sample_x, sample_y).a, 255)


class SliderTest(unittest.TestCase):
    def test_layout_value_helpers_and_rendering(self):
        theme = default_theme()
        slider = AetherSlider(theme, 0, 100, 70)
        self.assertEqual((slider.min, slider.max, slider.step, slider.value), (0.0, 100.0, 1.0, 70.0))
        self.assertAlmostEqual(slider.displayed_fraction, 0.7)
        w, h = slider.preferred_size()
        self.assertEqual((w, h), (240, 56))
        canvas = draw_component(slider, w, h)
        center_y = h // 2
        track_x = CONTROL_CHROME + C.SLIDER_THUMB_WIDTH / 2.0
        track_width = w - 2 * track_x
        thumb_center_x = track_x + track_width * 0.7
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.PRIMARY), 65), 40)
        played = canvas.get(int(track_x + 20), center_y)
        self.assertTrue(near(played, theme.color(ColorRole.PRIMARY), 80), played)
        unplayed_x = min(w - 2, int(track_x + track_width * 0.95))
        unplayed = canvas.get(unplayed_x, center_y)
        self.assertTrue(near(unplayed, track_ink(ThemeMode.LIGHT), 80), unplayed)
        thumb_sample = canvas.get(int(thumb_center_x), center_y)
        self.assertTrue(near(thumb_sample, theme.color(ColorRole.PRIMARY), 65), thumb_sample)

        slider.set_step(5)
        slider.set_value(73)
        self.assertEqual(slider.value, 75.0)
        slider.decrement()
        self.assertEqual(slider.value, 70.0)
        slider.increment()
        self.assertEqual(slider.value, 75.0)
        slider.page_up()
        self.assertEqual(slider.value, 100.0)
        slider.page_down()
        self.assertEqual(slider.value, 50.0)
        slider.home()
        self.assertEqual(slider.value, 0.0)
        slider.end()
        self.assertEqual(slider.value, 100.0)
        slider.set_range(0, 50)
        self.assertEqual(slider.value, 50.0)
        slider.set_range(10, 10)
        self.assertEqual((slider.min, slider.max), (10.0, 11.0))
        slider.set_range(0, 100)
        slider.set_value_immediate(42)
        self.assertEqual(slider.value, 40.0)
        slider.set_displayed_fraction(0.25)
        self.assertAlmostEqual(slider.displayed_fraction, 0.25)
        self.assertAlmostEqual(slider.fraction(), 0.4)
        slider.adjust(-15)
        self.assertEqual(slider.value, 25.0)
        slider.set_step(0)
        self.assertEqual(slider.page_step(), 10.0)
        self.assertEqual(slider.value, 25.0)

        slider.set_step(10)
        slider.set_value(100)
        slider.press()
        self.assertTrue(slider.pressed)
        self.assertAlmostEqual(slider.thumb_scale, C.SLIDER_PRESS_THUMB_SCALE)
        pressed_img = draw_component(slider, w, h)
        slider.release()
        self.assertFalse(slider.pressed)
        self.assertEqual(slider.thumb_scale, 1.0)
        self.assertGreater(diff_pixels(canvas, pressed_img), 0)

        reduced = AetherSlider(theme.with_reduced_motion(True), 0, 100, 50)
        reduced.press()
        self.assertEqual(reduced.thumb_scale, 1.0)

        disabled = AetherSlider(theme, 0, 100, 50)
        disabled.disabled = True
        disabled.increment()
        disabled.home()
        disabled.end()
        self.assertEqual(disabled.value, 50.0)
        disabled.press()
        self.assertFalse(disabled.pressed)
        disabled_img = draw_component(disabled, w, h)
        self.assertLessEqual(max_alpha(disabled_img), 150)

        hover = AetherSlider(theme, 0, 100, 50)
        hover_img = draw_component(hover, w, h)
        hover.hovered = True
        hovered_img = draw_component(hover, w, h)
        self.assertGreater(diff_pixels(hover_img, hovered_img), 20)

        base_slider = AetherSlider(theme, 0, 100, 50)
        base_img = draw_component(base_slider, w, h)
        focus = AetherSlider(theme, 0, 100, 50)
        focus.show_focus_ring = True
        focus_img = draw_component(focus, w, h)
        focus_color = focus_highlight_color(
            theme.color(ColorRole.PRIMARY), theme.color(ColorRole.ON_PRIMARY)
        )
        self.assertGreater(count_highlight_matches(focus_img, base_img, focus_color), 2)
        track_inset = CONTROL_CHROME + C.SLIDER_THUMB_WIDTH / 2
        center_x = track_inset + (w - track_inset * 2) * 0.5
        thumb_x = round(center_x - C.SLIDER_THUMB_WIDTH / 2)
        thumb_y = round(h / 2 - C.SLIDER_THUMB_HEIGHT / 2)
        highlight_points = [
            (x, y)
            for y in range(h)
            for x in range(w)
            if focus_img.get(x, y).a >= 64
            and focus_img.get(x, y) != base_img.get(x, y)
            and near(
                focus_img.get(x, y),
                composite_over(focus_color, base_img.get(x, y)),
                12,
            )
        ]
        self.assertTrue(highlight_points)
        for x, y in highlight_points:
            self.assertGreaterEqual(x, thumb_x - 3)
            self.assertLessEqual(x, thumb_x + C.SLIDER_THUMB_WIDTH + 3)
            self.assertGreaterEqual(y, thumb_y - 3)
            self.assertLessEqual(y, thumb_y + C.SLIDER_THUMB_HEIGHT + 3)

    def test_slider_radius_surface_and_transparency_overrides(self):
        theme = default_theme()
        slider = AetherSlider(theme, 0, 100, 100)
        slider.set_step(0)
        slider.set_value(100)
        w, h = slider.preferred_size()
        track_y = h // 2 - C.SLIDER_TRACK_HEIGHT // 2
        track_left = CONTROL_CHROME + C.SLIDER_THUMB_WIDTH // 2
        default_img = draw_component(slider, w, h)
        default_corner = default_img.get(track_left, track_y).a
        slider.set_radius_mode_override(RadiusMode.NONE)
        none_img = draw_component(slider, w, h)
        none_corner = none_img.get(track_left, track_y).a
        self.assertGreater(none_corner, default_corner)
        self.assertEqual(slider.effective_radius(RadiusShape.MICRO), 0)
        slider.set_radius_mode_override(None)

        translucent = theme.with_backdrop_blur_available(True)
        sample_x = track_left + 20
        sample_y = h // 2

        def sample_alpha(surface_mode=None, transparency=None):
            s = AetherSlider(translucent, 0, 100, 200)
            s.set_step(0)
            s.set_value(100)
            if surface_mode is not None:
                s.set_surface_mode_override(surface_mode)
            if transparency is not None:
                s.set_transparency_override(transparency)
            img = draw_component(s, w, h)
            return img.get(sample_x, sample_y).a

        solid = sample_alpha(SurfaceMode.SOLID)
        mica = sample_alpha(SurfaceMode.MICA)
        frosted = sample_alpha(SurfaceMode.FROSTED)
        ultra = sample_alpha(SurfaceMode.ULTRA)
        self.assertEqual(solid, 255)
        self.assertGreater(solid, mica)
        self.assertGreater(mica, frosted)
        self.assertGreater(frosted, ultra)
        self.assertGreater(ultra, 0)
        self.assertEqual(sample_alpha(transparency=TransparencyLevel.REDUCED), 255)


class ProgressTest(unittest.TestCase):
    def test_progress_value_helpers_and_rendering(self):
        theme = default_theme()
        progress = AetherProgress(theme, 1.5)
        self.assertEqual(progress.value, 1.0)
        self.assertEqual(progress.displayed_value, 1.0)
        self.assertEqual(progress.fraction(), 1.0)
        negative = AetherProgress(theme, -0.5)
        self.assertEqual(negative.value, 0.0)

        progress.set_value(0.6)
        self.assertEqual((progress.value, progress.displayed_value), (0.6, 0.6))
        progress.set_displayed_value(0.3)
        self.assertEqual((progress.value, progress.displayed_value), (0.6, 0.3))
        self.assertEqual(progress.fraction(), 0.6)
        progress.set_value_immediate(0.5)
        self.assertEqual(progress.displayed_value, 0.5)

        w, h = progress.preferred_size()
        self.assertEqual((w, h), (240, 8 + CONTROL_CHROME * 2))
        canvas = draw_component(progress, w, h)
        bar_x = CONTROL_CHROME
        bar_w = w - CONTROL_CHROME * 2
        center_y = h // 2
        filled = canvas.get(bar_x + 20, center_y)
        self.assertTrue(near(filled, theme.color(ColorRole.PRIMARY), 70), filled)
        unplayed = canvas.get(bar_x + bar_w - 20, center_y)
        self.assertTrue(near(unplayed, track_ink(ThemeMode.LIGHT), 80), unplayed)
        self.assertEqual(canvas.get(bar_x - 2, center_y).a, 0)

        disabled = AetherProgress(theme, 0.5)
        disabled.disabled = True
        disabled_img = draw_component(disabled, w, h)
        self.assertLessEqual(max_alpha(disabled_img), 150)

    def test_progress_radius_surface_and_transparency_overrides(self):
        theme = default_theme()
        progress = AetherProgress(theme, 1.0)
        w, h = progress.preferred_size()
        bar_y = (h - C.PROGRESS_BAR_HEIGHT) // 2
        default_img = draw_component(progress, w, h)
        default_corner = default_img.get(CONTROL_CHROME, bar_y).a
        progress.set_radius_mode_override(RadiusMode.NONE)
        none_img = draw_component(progress, w, h)
        none_corner = none_img.get(CONTROL_CHROME, bar_y).a
        self.assertGreater(none_corner, default_corner + 50)
        progress.set_radius_mode_override(None)

        translucent = theme.with_backdrop_blur_available(True)

        def sample_alpha(surface_mode=None, transparency=None):
            p = AetherProgress(translucent, 1.0)
            if surface_mode is not None:
                p.set_surface_mode_override(surface_mode)
            if transparency is not None:
                p.set_transparency_override(transparency)
            img = draw_component(p, w, h)
            return img.get(CONTROL_CHROME + 20, h // 2).a

        solid = sample_alpha(SurfaceMode.SOLID)
        mica = sample_alpha(SurfaceMode.MICA)
        frosted = sample_alpha(SurfaceMode.FROSTED)
        ultra = sample_alpha(SurfaceMode.ULTRA)
        self.assertEqual(solid, 255)
        self.assertGreater(solid, mica)
        self.assertGreater(mica, frosted)
        self.assertGreater(frosted, ultra)
        self.assertGreater(ultra, 0)
        self.assertEqual(sample_alpha(transparency=TransparencyLevel.REDUCED), 255)


class AlertTest(unittest.TestCase):
    def test_layout_multiline_and_tones(self):
        theme = default_theme()
        alert = AetherAlert(theme, "Line one\nLine two", AlertTone.DANGER)
        alert.title = "Heads up"
        self.assertEqual(alert.lines(), ["Line one", "Line two"])
        self.assertEqual(alert.content_height(), 3 * TypographyRole.CONTROL.line_height + C.ALERT_TITLE_GAP)
        w, h = alert.preferred_size()
        title_w, _ = measure_text("Heads up", TypographyRole.CONTROL.size)
        line_one_w, _ = measure_text("Line one", TypographyRole.CONTROL.size)
        line_two_w, _ = measure_text("Line two", TypographyRole.CONTROL.size)
        text_w = max(title_w + 1, line_one_w, line_two_w)
        shape_w = max(C.ALERT_DOT_SIZE + C.ALERT_CONTENT_GAP + text_w + C.ALERT_PADDING_H * 2, C.ALERT_MIN_HEIGHT * 2)
        shape_h = max(C.ALERT_MIN_HEIGHT, alert.content_height() + C.ALERT_PADDING_V * 2)
        self.assertEqual((w, h), (shape_w + CONTROL_CHROME * 2, shape_h + CONTROL_CHROME * 2))

        for tone, dot_role, text_role in (
            (AlertTone.INFO, ColorRole.ACCENT, ColorRole.TEXT),
            (AlertTone.SUCCESS, ColorRole.SUCCESS, ColorRole.SUCCESS),
            (AlertTone.WARNING, ColorRole.WARNING, ColorRole.WARNING),
            (AlertTone.DANGER, ColorRole.DANGER, ColorRole.DANGER),
        ):
            current = AetherAlert(theme, "Sync failed.", tone)
            current.title = "Notice"
            cw, ch = current.preferred_size()
            canvas = draw_component(current, cw, ch)
            shape = Rect(0, 0, cw, ch).inset(CONTROL_CHROME)
            dot_x = int(shape.x + C.ALERT_PADDING_H + C.ALERT_DOT_SIZE // 2)
            dot_y = int(shape.y + C.ALERT_PADDING_V + TypographyRole.CONTROL.line_height // 2)
            dot = canvas.get(dot_x, dot_y)
            self.assertTrue(near(dot, theme.color(dot_role), 45), (tone, dot))
            self.assertGreater(count_near_opaque(canvas, theme.color(text_role), 45), 5)
            self.assertGreater(max_alpha(canvas), 200)

        single = AetherAlert(theme, "Only one line", AlertTone.INFO)
        double = AetherAlert(theme, "First line\nSecond line", AlertTone.INFO)
        self.assertEqual(double.lines(), ["First line", "Second line"])
        self.assertGreater(double.preferred_size()[1], single.preferred_size()[1])
        canvas = draw_component(double, *double.preferred_size())
        line_height = TypographyRole.CONTROL.line_height
        shape_x = CONTROL_CHROME
        text_x = shape_x + C.ALERT_PADDING_H + C.ALERT_DOT_SIZE + C.ALERT_CONTENT_GAP
        content_top = CONTROL_CHROME + C.ALERT_PADDING_V
        first_band = Rect(text_x, content_top, 120, line_height)
        second_band = Rect(text_x, content_top + line_height, 120, line_height)
        self.assertGreater(count_near(canvas, theme.color(ColorRole.TEXT), 55, 200), 5)
        second_text_pixels = 0
        for y in range(second_band.y, min(canvas.height, second_band.y + second_band.h)):
            for x in range(second_band.x, min(canvas.width, text_x + 100)):
                pixel = canvas.get(x, y)
                if pixel.a >= 200 and near(pixel, theme.color(ColorRole.TEXT), 55):
                    second_text_pixels += 1
        self.assertGreater(second_text_pixels, 3)
        self.assertGreater(first_band.w, 0)

    def test_alert_overrides_and_no_border(self):
        theme = default_theme()
        alert = AetherAlert(theme, "Heads up", AlertTone.INFO)
        alert.title = "Alert"
        w, h = alert.preferred_size()
        shape = Rect(0, 0, w, h).inset(CONTROL_CHROME)
        default_img = draw_component(alert, w, h)
        default_corner = default_img.get(shape.x + 1, shape.y + 1).a
        alert.set_radius_mode_override(RadiusMode.NONE)
        none_img = draw_component(alert, w, h)
        none_corner = none_img.get(shape.x + 1, shape.y + 1).a
        self.assertGreater(none_corner, default_corner + 80)
        alert.set_radius_mode_override(None)

        translucent = theme.with_backdrop_blur_available(True)

        def sample_alpha(surface_mode=None, transparency=None):
            a = AetherAlert(translucent, "Body", AlertTone.INFO)
            a.title = "Alert"
            if surface_mode is not None:
                a.set_surface_mode_override(surface_mode)
            if transparency is not None:
                a.set_transparency_override(transparency)
            aw, ah = a.preferred_size()
            img = draw_component(a, aw, ah)
            return img.get(aw - CONTROL_CHROME - 8, ah // 2).a

        solid = sample_alpha(SurfaceMode.SOLID)
        mica = sample_alpha(SurfaceMode.MICA)
        frosted = sample_alpha(SurfaceMode.FROSTED)
        ultra = sample_alpha(SurfaceMode.ULTRA)
        self.assertEqual(solid, 255)
        self.assertGreater(solid, mica)
        self.assertGreater(mica, frosted)
        self.assertGreater(frosted, ultra)
        self.assertGreater(ultra, 0)
        self.assertEqual(sample_alpha(transparency=TransparencyLevel.REDUCED), 255)

        danger = AetherAlert(translucent, "Body", AlertTone.DANGER)
        danger.set_surface_mode_override(SurfaceMode.ULTRA)
        danger_img = draw_component(danger, *danger.preferred_size())
        self.assertGreater(max_alpha(danger_img), 0)

        border = theme.color(ColorRole.BORDER)
        for px, py in (
            (shape.x + shape.w // 2, shape.y + 2),
            (shape.x + shape.w // 2, shape.y + shape.h - 3),
        ):
            pixel = default_img.get(px, py)
            self.assertFalse(pixel.a >= 200 and near(pixel, border, 12), pixel)


class FilledControlFocusTest(unittest.TestCase):
    PALETTES = (
        PaletteName.DEFAULT,
        PaletteName.ICE,
        PaletteName.BLUSH,
        PaletteName.TWILIGHT,
        PaletteName.MIDNIGHT,
    )

    def _focused_pair(self, component, w, h):
        base = draw_component(component, w, h)
        component.show_focus_ring = True
        focused = draw_component(component, w, h)
        return base, focused

    def test_checked_checkbox_and_selected_radio_adaptive_focus(self):
        for mode in (ThemeMode.LIGHT, ThemeMode.DARK):
            for palette in self.PALETTES:
                theme = default_theme().with_theme_mode(mode).with_palette_name(palette)
                expected = focus_highlight_color(
                    theme.color(ColorRole.PRIMARY), theme.color(ColorRole.ON_PRIMARY)
                )
                checkbox = AetherCheckbox(theme, "", True)
                w, h = checkbox.preferred_size()
                base, focused = self._focused_pair(checkbox, w, h)
                self.assertGreater(
                    count_highlight_matches(focused, base, expected), 5, (mode, palette)
                )

                radio = AetherRadio(theme, "", True)
                rw, rh = radio.preferred_size()
                base, focused = self._focused_pair(radio, rw, rh)
                self.assertGreater(
                    count_highlight_matches(focused, base, expected), 5, (mode, palette)
                )

                indeterminate = AetherCheckbox(theme, "", False)
                indeterminate.set_indeterminate(True)
                base, focused = self._focused_pair(indeterminate, w, h)
                self.assertGreater(
                    count_highlight_matches(focused, base, expected), 5, (mode, palette)
                )

    def test_unselected_checkbox_and_radio_keep_primary_focus(self):
        for mode in (ThemeMode.LIGHT, ThemeMode.DARK):
            for palette in self.PALETTES:
                theme = default_theme().with_theme_mode(mode).with_palette_name(palette)
                primary = theme.color(ColorRole.PRIMARY)
                checkbox = AetherCheckbox(theme, "", False)
                w, h = checkbox.preferred_size()
                base, focused = self._focused_pair(checkbox, w, h)
                self.assertGreater(
                    count_highlight_matches(focused, base, primary, tol=20),
                    5,
                    (mode, palette),
                )

                radio = AetherRadio(theme, "", False)
                rw, rh = radio.preferred_size()
                base, focused = self._focused_pair(radio, rw, rh)
                self.assertGreater(
                    count_highlight_matches(focused, base, primary, tol=20),
                    5,
                    (mode, palette),
                )

    def test_slider_thumb_adaptive_focus_all_palettes(self):
        for mode in (ThemeMode.LIGHT, ThemeMode.DARK):
            for palette in self.PALETTES:
                theme = default_theme().with_theme_mode(mode).with_palette_name(palette)
                expected = focus_highlight_color(
                    theme.color(ColorRole.PRIMARY), theme.color(ColorRole.ON_PRIMARY)
                )
                slider = AetherSlider(theme, 0, 100, 50)
                w, h = slider.preferred_size()
                base, focused = self._focused_pair(slider, w, h)
                self.assertGreater(
                    count_highlight_matches(focused, base, expected),
                    2,
                    (mode, palette),
                )


class TabsTest(unittest.TestCase):
    def make_tabs(self, theme, labels=("Overview", "Records", "Settings")):
        tabs = AetherTabs(theme)
        for label in labels:
            tabs.add_tab(label)
        return tabs

    def test_narrow_horizontal_selection_remains_visible(self):
        tabs = self.make_tabs(default_theme())
        for width in (200, 80):
            for key in ("End", "Home"):
                self.assertTrue(tabs.handle_key(key))
                draw_component(tabs, width, 56)
                hits = {tabs.tab_index_at(x, 25) for x in range(width)}
                self.assertIn(tabs.selected_index, hits)
                if width == 200:
                    self.assertTrue({0, 1, 2}.issubset(hits))

    def test_tabs_helpers_selection_and_hit_testing(self):
        theme = default_theme()
        tabs = self.make_tabs(theme)
        self.assertEqual(tabs.tab_count(), 3)
        self.assertEqual(tabs.selected_index, 0)
        self.assertEqual(tabs.selection_progress, 1.0)
        self.assertEqual(tabs.selected_label(), "Overview")
        self.assertEqual(tabs.tab_label(1), "Records")
        self.assertEqual(tabs.tab_label(99), "")
        self.assertEqual(tabs.tab_label(-1), "")

        tabs.set_selected_index(1)
        self.assertEqual(tabs.selected_label(), "Records")
        self.assertEqual(tabs.selection_progress, 1.0)
        tabs.set_selection_progress(0.4)
        self.assertAlmostEqual(tabs.selection_progress, 0.4)
        tabs.set_selected_index_immediate(2)
        self.assertEqual(tabs.selected_index, 2)
        tabs.set_selected_index(-1)
        tabs.set_selected_index(99)
        self.assertEqual(tabs.selected_index, 2)

        tabs.set_selected_index(0)
        tabs.move_selection(1)
        self.assertEqual(tabs.selected_index, 1)
        tabs.move_selection(1)
        self.assertEqual(tabs.selected_index, 2)
        tabs.move_selection(1)
        self.assertEqual(tabs.selected_index, 0)
        tabs.move_selection(-1)
        self.assertEqual(tabs.selected_index, 2)
        tabs.select_first()
        self.assertEqual(tabs.selected_index, 0)
        tabs.select_last()
        self.assertEqual(tabs.selected_index, 2)

        tabs.hover = 1
        self.assertEqual(tabs.hover_index, 1)
        tabs.pressed = 2
        self.assertEqual(tabs.pressed_index, 2)
        tabs.hover_index = -1
        tabs.pressed_index = -1

        disabled = self.make_tabs(theme)
        disabled.disabled = True
        disabled.move_selection(1)
        self.assertEqual(disabled.selected_index, 0)
        disabled.select_last()
        self.assertEqual(disabled.selected_index, 0)
        disabled.select_first()
        self.assertEqual(disabled.selected_index, 0)

        empty = AetherTabs(theme)
        empty.move_selection(1)
        empty.select_first()
        empty.select_last()
        self.assertEqual(empty.tab_count(), 0)
        empty.draw(new_canvas(100, 50))

        w, h = tabs.preferred_size()
        tabs.rect = Rect(0, 0, w, h)
        widths, _ = tabs.tab_widths()
        self.assertEqual(tabs.tab_index_at(99, 0), -1)
        for index in range(3):
            rect = tabs.tab_rect(index, widths)
            self.assertEqual(tabs.tab_index_at(rect.x + 2, rect.y + 2), index)
        self.assertEqual(tabs.tab_index_at(CONTROL_CHROME - 1, CONTROL_CHROME + 2), -1)
        self.assertEqual(tabs.tab_index_at(tabs.rect.w + 500, CONTROL_CHROME + 2), -1)
        tabs.rect = Rect(0, 0, 0, 0)
        self.assertEqual(tabs.tab_index_at(20, 20), -1)

    def test_tabs_rendering_states_and_disabled(self):
        theme = default_theme()
        tabs = self.make_tabs(theme)
        tabs.set_selected_index(1)
        w, h = tabs.preferred_size()
        widths, _ = tabs.tab_widths()
        canvas = draw_component(tabs, w, h)
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.PRIMARY), 65), 3)
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.TEXT), 55), 3)
        self.assertGreater(count_near(canvas, theme.color(ColorRole.MUTED), 55, 150), 5)
        selected_rect = tabs.tab_rect(1, widths)
        underline_y = selected_rect.y + selected_rect.h - C.TABS_UNDERLINE_HEIGHT - C.TABS_UNDERLINE_BOTTOM
        underline = canvas.get(selected_rect.x + selected_rect.w // 2, underline_y + 1)
        self.assertTrue(near(underline, theme.color(ColorRole.PRIMARY), 70), underline)

        tabs.set_selection_progress(0.3)
        partial = draw_component(tabs, w, h)
        self.assertGreater(diff_pixels(canvas, partial), 100)
        tabs.set_selection_progress(1.0)

        tabs.hover_index = 0
        hovered = draw_component(tabs, w, h)
        self.assertGreater(diff_pixels(canvas, hovered), 10)
        tabs.hover_index = -1
        tabs.pressed_index = 0
        pressed = draw_component(tabs, w, h)
        self.assertGreater(diff_pixels(canvas, pressed), 10)
        tabs.pressed_index = -1

        tabs.show_focus_ring = True
        focused = draw_component(tabs, w, h)
        self.assertGreater(count_near(focused, theme.color(ColorRole.PRIMARY), 45, 64), 5)
        tabs.show_focus_ring = False

        disabled = self.make_tabs(theme)
        disabled.disabled = True
        disabled_img = draw_component(disabled, *disabled.preferred_size())
        self.assertGreater(max_alpha(disabled_img), 30)
        self.assertLessEqual(max_alpha(disabled_img), 150)

        empty = AetherTabs(theme)
        canvas_empty = new_canvas(100, 50)
        empty.rect = Rect(0, 0, 100, 50)
        empty.draw(canvas_empty)
        self.assertEqual(max_alpha(canvas_empty), 0)

    def test_tabs_container_mode_and_overrides(self):
        theme = default_theme()
        tabs = self.make_tabs(theme)
        w, h = tabs.preferred_size()
        list_height = theme.density.control_height
        probe_x = CONTROL_CHROME + 2
        probe_y = CONTROL_CHROME + list_height // 2

        off_img = draw_component(tabs, w, h)
        off_alpha = off_img.get(probe_x, probe_y).a
        self.assertLess(off_alpha, 100)

        tabs.set_container_mode_override(ContainerMode.ON)
        on_img = draw_component(tabs, w, h)
        on_alpha = on_img.get(probe_x, probe_y).a
        self.assertGreaterEqual(on_alpha, 200)
        self.assertGreater(diff_pixels(off_img, on_img), 100)
        tabs.set_container_mode_override(None)
        self.assertEqual(draw_component(tabs, w, h).get(probe_x, probe_y).a, off_alpha)

        on_theme = theme.with_container_mode(ContainerMode.ON)
        inherited = self.make_tabs(on_theme)
        inherited_img = draw_component(inherited, w, h)
        self.assertGreaterEqual(inherited_img.get(probe_x, probe_y).a, 200)
        inherited.set_container_mode_override(ContainerMode.OFF)
        self.assertLess(draw_component(inherited, w, h).get(probe_x, probe_y).a, 100)
        inherited.set_container_mode_override(None)
        self.assertGreaterEqual(draw_component(inherited, w, h).get(probe_x, probe_y).a, 200)

        translucent = theme.with_backdrop_blur_available(True).with_container_mode(ContainerMode.ON)

        def sample_alpha(surface_mode=None, transparency=None):
            current = self.make_tabs(translucent)
            if surface_mode is not None:
                current.set_surface_mode_override(surface_mode)
            if transparency is not None:
                current.set_transparency_override(transparency)
            img = draw_component(current, w, h)
            return img.get(probe_x, probe_y).a

        solid = sample_alpha(SurfaceMode.SOLID)
        mica = sample_alpha(SurfaceMode.MICA)
        frosted = sample_alpha(SurfaceMode.FROSTED)
        ultra = sample_alpha(SurfaceMode.ULTRA)
        self.assertEqual(solid, 255)
        self.assertGreater(solid, mica)
        self.assertGreater(mica, frosted)
        self.assertGreater(frosted, ultra)
        self.assertGreater(ultra, 0)
        self.assertLess(ultra, 255)
        self.assertEqual(sample_alpha(transparency=TransparencyLevel.REDUCED), 255)

        reduced_theme = translucent.with_reduced_transparency(True)
        reduced = self.make_tabs(reduced_theme)
        reduced_img = draw_component(reduced, w, h)
        self.assertEqual(reduced_img.get(probe_x, probe_y).a, 255)

    def test_tabs_radius_override(self):
        theme = default_theme()
        tabs = self.make_tabs(theme)
        w, h = tabs.preferred_size()
        base = draw_component(tabs, w, h)
        tab_rect = tabs.tab_rect(0, tabs.tab_widths()[0])
        corner_default = base.get(tab_rect.x + 1, tab_rect.y + 1).a
        tabs.set_radius_mode_override(RadiusMode.NONE)
        none_img = draw_component(tabs, w, h)
        corner_none = none_img.get(tab_rect.x + 1, tab_rect.y + 1).a
        self.assertGreater(corner_none, corner_default + 80)
        self.assertEqual(tabs.effective_radius(RadiusShape.MICRO), 0)
        tabs.set_radius_mode_override(RadiusMode.SUBTLE)
        self.assertEqual(tabs.effective_radius(RadiusShape.MICRO), 3)
        tabs.set_radius_mode_override(None)
        self.assertEqual(tabs.effective_radius(RadiusShape.MICRO), 8)


class OrientationTest(unittest.TestCase):
    def make_tabs(self, theme, orientation=Orientation.HORIZONTAL):
        tabs = AetherTabs(theme, orientation)
        for label in ("Overview", "Records", "Settings"):
            tabs.add_tab(label)
        return tabs

    def test_orientation_keys_and_defaults(self):
        self.assertEqual(Orientation.HORIZONTAL.key, "horizontal")
        self.assertEqual(Orientation.VERTICAL.key, "vertical")
        self.assertEqual(Orientation.from_key("vertical"), Orientation.VERTICAL)
        self.assertEqual(Orientation.from_key(" HORIZONTAL "), Orientation.HORIZONTAL)
        self.assertEqual(Orientation.from_key("unknown"), Orientation.HORIZONTAL)
        theme = default_theme()
        self.assertEqual(AetherTabs(theme).orientation, Orientation.HORIZONTAL)
        self.assertEqual(AetherTabs(theme).set_orientation("vertical") or AetherTabs(theme).orientation,
                         Orientation.HORIZONTAL)
        tabs = AetherTabs(theme)
        tabs.set_orientation("vertical")
        self.assertEqual(tabs.orientation, Orientation.VERTICAL)
        tabs.set_orientation(Orientation.HORIZONTAL)
        self.assertEqual(tabs.orientation, Orientation.HORIZONTAL)

    def test_vertical_tabs_layout_hit_testing_and_keyboard(self):
        theme = default_theme()
        horizontal = self.make_tabs(theme)
        _, horizontal_h = horizontal.preferred_size()
        tabs = self.make_tabs(theme, Orientation.VERTICAL)
        w, h = tabs.preferred_size()
        self.assertGreater(h, horizontal_h)
        widths, list_width = tabs.tab_widths()
        self.assertEqual(len(set(widths)), 1)
        self.assertEqual(list_width, C.TABS_PADDING * 2 + widths[0])
        self.assertEqual(h, tabs.tab_list_height() + CONTROL_CHROME * 2)
        self.assertGreater(tabs.tab_list_height(), horizontal_h - CONTROL_CHROME * 2)

        tabs.rect = Rect(0, 0, w, h)
        for index in range(3):
            rect = tabs.tab_rect(index, widths)
            self.assertEqual(rect.x, CONTROL_CHROME + C.TABS_PADDING)
            if index > 0:
                prev = tabs.tab_rect(index - 1, widths)
                self.assertEqual(rect.y, prev.y + prev.h + C.TABS_GAP)
            self.assertEqual(tabs.tab_index_at(rect.x + 2, rect.y + 2), index)
        self.assertEqual(tabs.tab_index_at(-1, 5), -1)
        self.assertEqual(tabs.tab_index_at(CONTROL_CHROME + 1, CONTROL_CHROME + 1), -1)

        canvas = draw_component(tabs, w, h)
        self.assertGreater(max_alpha(canvas), 0)
        self.assertGreater(count_near_opaque(canvas, theme.color(ColorRole.PRIMARY), 65), 3)

        self.assertTrue(tabs.handle_key("ArrowDown"))
        self.assertEqual(tabs.selected_index, 1)
        self.assertTrue(tabs.handle_key("ArrowUp"))
        self.assertEqual(tabs.selected_index, 0)
        self.assertTrue(tabs.handle_key("ArrowUp"))
        self.assertEqual(tabs.selected_index, 2)
        self.assertTrue(tabs.handle_key("Home"))
        self.assertEqual(tabs.selected_index, 0)
        self.assertTrue(tabs.handle_key("End"))
        self.assertEqual(tabs.selected_index, 2)
        self.assertFalse(tabs.handle_key("ArrowRight"))
        self.assertFalse(tabs.handle_key("ArrowLeft"))
        self.assertFalse(horizontal.handle_key("ArrowDown"))

        tabs.disabled = True
        tabs.set_selected_index(0)
        self.assertFalse(tabs.handle_key("ArrowDown"))
        self.assertEqual(tabs.selected_index, 0)
        tabs.disabled = False

        tabs.show_focus_ring = True
        focused = draw_component(tabs, w, h)
        self.assertGreater(count_near(focused, theme.color(ColorRole.PRIMARY), 45, 64), 5)

    def test_vertical_tabs_narrow_width_clamps_and_clips(self):
        theme = default_theme()
        tabs = AetherTabs(theme, Orientation.VERTICAL)
        tabs.add_tab("A VERY LONG TAB LABEL")
        tabs.add_tab("ANOTHER LONG LABEL")
        tabs.rect = Rect(0, 0, 64, 140)
        widths, list_width, list_height = tabs.layout_geometry(64)
        self.assertLessEqual(list_width, 64 - CONTROL_CHROME * 2)
        self.assertGreater(list_width, 0)
        self.assertLessEqual(widths[0], list_width - C.TABS_PADDING * 2)
        rect = tabs.tab_rect(0, widths)
        self.assertLessEqual(rect.w, list_width - C.TABS_PADDING * 2)
        canvas = new_canvas(64, 140)
        tabs.draw(canvas)
        self.assertGreater(max_alpha(canvas), 0)
        self.assertEqual(tabs.tab_index_at(63, 139), 0 if 139 < list_height else -1)
        self.assertEqual(tabs.tab_index_at(-1, 10), -1)

    def test_vertical_radio_group_and_field_group(self):
        theme = default_theme()
        group = AetherRadioGroup()
        self.assertEqual(group.orientation, Orientation.HORIZONTAL)
        self.assertEqual(group.gap, SPACING[1])
        radios = [AetherRadio(theme, "Five", True), AetherRadio(theme, "Ten", False), AetherRadio(theme, "Fifteen", False)]
        for radio in radios:
            group.add(radio)
        group.set_orientation("vertical")
        self.assertEqual(group.orientation, Orientation.VERTICAL)
        gw, gh = group.preferred_size()
        group.layout(Rect(0, 0, gw, gh))
        for radio in radios:
            self.assertEqual(radio.rect.x, 0)
        self.assertEqual(radios[1].rect.y, radios[0].rect.y + radios[0].rect.h + group.gap)
        self.assertEqual(radios[2].rect.y, radios[1].rect.y + radios[1].rect.h + group.gap)
        group.layout(Rect(0, 0, 50, gh))
        for radio in radios:
            self.assertLessEqual(radio.rect.w, 50)
        group.layout(Rect(0, 0, gw, gh))
        canvas = new_canvas(gw, gh)
        for radio in radios:
            radio.draw(canvas)
        self.assertGreater(max_alpha(canvas), 0)
        group.select(radios[1])
        self.assertTrue(radios[1].selected)
        self.assertFalse(radios[0].selected)

        fields = AetherFieldGroup(theme)
        self.assertEqual(fields.orientation, Orientation.HORIZONTAL)
        self.assertEqual(fields.gap, SPACING[1])
        checkbox = AetherCheckbox(theme, "Remember", True)
        radio = AetherRadio(theme, "Once", False)
        switch = AetherSwitch(theme, True)
        self.assertEqual(fields.add_field(checkbox), 0)
        self.assertEqual(fields.add_field(radio), 1)
        self.assertEqual(fields.add_field(switch), 2)
        self.assertEqual(fields.add_field(radio), 1)
        fh_w, fh_h = fields.preferred_size()
        fields.set_orientation(Orientation.VERTICAL)
        fv_w, fv_h = fields.preferred_size()
        self.assertGreater(fv_h, fh_h)
        self.assertLessEqual(fv_w, fh_w)
        fields.rect = Rect(0, 0, fv_w, fv_h)
        fields.layout()
        for field in (checkbox, radio, switch):
            self.assertEqual(field.rect.x, 0)
        self.assertEqual(radio.rect.y, checkbox.rect.y + checkbox.rect.h + fields.gap)
        self.assertEqual(switch.rect.y, radio.rect.y + radio.rect.h + fields.gap)
        fields.rect = Rect(0, 0, 48, fv_h)
        fields.layout()
        for field in (checkbox, radio, switch):
            self.assertLessEqual(field.rect.w, 48)
        fields.rect = Rect(0, 0, fv_w, fv_h)
        fields.layout()
        field_canvas = new_canvas(fv_w, fv_h)
        fields.draw(field_canvas)
        self.assertGreater(max_alpha(field_canvas), 0)
        fields.remove_field(radio)
        self.assertEqual(len(fields.fields), 2)


if __name__ == "__main__":
    unittest.main()
