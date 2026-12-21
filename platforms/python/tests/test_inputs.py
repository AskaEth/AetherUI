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
    AetherSelect,
    AetherTextArea,
    AetherTextField,
    Canvas,
    ColorRole,
    ContainerMode,
    Density,
    RadiusMode,
    RadiusShape,
    Rect,
    SelectOption,
    SurfaceMode,
    ThemeMode,
    TransparencyLevel,
    TypographyRole,
    default_theme,
    fit_text_width,
    measure_text,
    wrap_text_lines,
)
from aether_ui import inputs as I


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


def draw_component(component, w, h, x=0, y=0):
    component.rect = Rect(x, y, w, h)
    canvas = new_canvas(w, h)
    component.draw(canvas)
    return canvas


class InputTokenDimensionTest(unittest.TestCase):
    def test_constants_trace_to_spacing_and_tokens(self):
        self.assertEqual(I.FIELD_PREFERRED_WIDTH, SPACING[6] * 5)
        self.assertEqual(I.INPUT_HORIZONTAL_PADDING, SPACING[2])
        self.assertEqual(I.TEXT_AREA_VERTICAL_PADDING, SPACING[2])
        self.assertEqual(I.TEXT_AREA_MIN_HEIGHT_FACTOR, 2.5)
        self.assertEqual(I.TEXT_AREA_DEFAULT_ROWS, 3)
        self.assertEqual(I.SELECT_ROW_HEIGHT, 36)
        self.assertEqual(I.SELECT_MENU_PADDING, 6)
        self.assertEqual(I.SELECT_MENU_MIN_WIDTH, SPACING[6] * 4)
        self.assertEqual(I.SELECT_MAX_MENU_HEIGHT, 320)
        self.assertEqual(I.SELECT_ITEM_RIGHT_PADDING, SPACING[2])
        self.assertEqual(I.SELECT_TEXT_LEFT_INSET, SPACING[2] + SPACING[1])
        self.assertEqual(I.SELECT_SELECTED_BAR_INSET, SPACING[0])
        self.assertEqual(I.SELECT_SELECTED_BAR_WIDTH, 3)
        self.assertEqual(I.SELECT_SELECTED_BAR_HEIGHT, SPACING[4])
        self.assertEqual(I.SELECT_MENU_OFFSET_Y, float(SPACING[0]))
        self.assertEqual(I.SELECT_MENU_SCALE_START, 0.98)

    def test_preferred_sizes_follow_density(self):
        for density, control_height in (
            (Density.COMPACT, 36),
            (Density.COMFORTABLE, 40),
            (Density.SPACIOUS, 44),
        ):
            theme = default_theme().with_density(density)
            field = AetherTextField(theme, "")
            self.assertEqual(
                field.preferred_size(),
                (SPACING[6] * 5, control_height + CONTROL_CHROME * 2),
            )
            select = AetherSelect(theme, "")
            self.assertEqual(
                select.preferred_size(),
                (SPACING[6] * 5, control_height + CONTROL_CHROME * 2),
            )
            area = AetherTextArea(theme, "")
            min_content = int(round(control_height * I.TEXT_AREA_MIN_HEIGHT_FACTOR))
            expected_content = max(
                min_content,
                I.TEXT_AREA_DEFAULT_ROWS * TypographyRole.CONTROL.line_height
                + I.TEXT_AREA_VERTICAL_PADDING * 2,
            )
            self.assertEqual(
                area.preferred_size(),
                (SPACING[6] * 5, expected_content + CONTROL_CHROME * 2),
            )

        long_select = AetherSelect(default_theme(), "PICK ONE")
        long_select.add_option("A VERY LONG OPTION LABEL")
        w, h = long_select.preferred_size()
        text_w, _ = measure_text("A VERY LONG OPTION LABEL", TypographyRole.CONTROL.size)
        expected_w = max(
            SPACING[6] * 5,
            text_w
            + I.INPUT_HORIZONTAL_PADDING * 2
            + int(I.SELECT_CHEVRON_WIDTH)
            + SPACING[2]
            + CONTROL_CHROME * 2,
        )
        self.assertEqual(w, expected_w)
        self.assertGreater(w, 240)

        many = AetherSelect(default_theme(), "")
        for _ in range(20):
            many.add_option("OPTION")
        _, menu_h = many.menu_preferred_size()
        max_rows = (320 - I.SELECT_MENU_PADDING * 2) // I.SELECT_ROW_HEIGHT
        self.assertEqual(
            menu_h,
            max_rows * I.SELECT_ROW_HEIGHT + I.SELECT_MENU_PADDING * 2 + CONTROL_CHROME * 2,
        )
        self.assertLessEqual(menu_h, 320 + CONTROL_CHROME * 2)

        tiny = AetherSelect(default_theme(), "")
        self.assertEqual(
            tiny.menu_preferred_size()[0],
            I.SELECT_MENU_MIN_WIDTH + CONTROL_CHROME * 2,
        )

    def test_text_fit_and_wrap_helpers(self):
        size = TypographyRole.CONTROL.size
        self.assertEqual(fit_text_width("", size, 100), "")
        self.assertEqual(fit_text_width("HELLO", size, 0), "")
        self.assertEqual(fit_text_width("HELLO", size, 200), "HELLO")
        self.assertEqual(fit_text_width("ABCDEFGHIJ", size, 50), "ABCD")
        self.assertEqual(wrap_text_lines("ABCDEFGH\nIJ", size, 50), ["ABCD", "EFGH", "IJ"])
        self.assertEqual(wrap_text_lines("", size, 50), [])
        self.assertEqual(wrap_text_lines("A\n\nB", size, 100), ["A", "", "B"])


class TextFieldTest(unittest.TestCase):
    def test_rendering_states_and_local_overrides(self):
        theme = default_theme()
        field = AetherTextField(theme, "EMAIL")
        w, h = field.preferred_size()
        self.assertEqual((w, h), (I.FIELD_PREFERRED_WIDTH, theme.density.control_height + CONTROL_CHROME * 2))
        shape = Rect(0, 0, w, h).inset(CONTROL_CHROME)

        placeholder_img = draw_component(field, w, h)
        self.assertGreater(count_near_opaque(placeholder_img, theme.color(ColorRole.MUTED), 40), 3)
        self.assertGreater(max_alpha(placeholder_img), 200)

        field.text = "HELLO"
        value_img = draw_component(field, w, h)
        self.assertGreater(count_near_opaque(value_img, theme.color(ColorRole.TEXT), 45), 4)
        self.assertGreater(diff_pixels(placeholder_img, value_img), 30)

        field.hovered = True
        hover_img = draw_component(field, w, h)
        self.assertGreater(diff_pixels(value_img, hover_img), 10)
        field.hovered = False
        field.pressed = True
        pressed_img = draw_component(field, w, h)
        self.assertGreater(diff_pixels(value_img, pressed_img), 10)
        field.pressed = False

        field.show_focus_ring = True
        focus_img = draw_component(field, w, h)
        self.assertGreater(count_near(focus_img, theme.color(ColorRole.PRIMARY), 45, 64), 5)
        field.show_focus_ring = False

        field.invalid = True
        invalid_img = draw_component(field, w, h)
        self.assertGreater(count_near_opaque(invalid_img, theme.color(ColorRole.DANGER_SOFT), 35), 100)
        field.show_focus_ring = True
        invalid_focus = draw_component(field, w, h)
        self.assertGreater(count_near(invalid_focus, theme.color(ColorRole.DANGER), 45, 64), 5)
        field.invalid = False
        field.show_focus_ring = False

        disabled = AetherTextField(theme, "DISABLED")
        disabled.disabled = True
        disabled_img = draw_component(disabled, w, h)
        self.assertGreater(max_alpha(disabled_img), 50)
        self.assertLessEqual(max_alpha(disabled_img), 150)

        offset = AetherTextField(theme, "OFFSET")
        offset.rect = Rect(40, 30, w, h)
        canvas = new_canvas(340, 120)
        offset.draw(canvas)
        self.assertGreater(canvas.get(40 + CONTROL_CHROME + w // 2, 30 + CONTROL_CHROME + h // 2).a, 0)
        self.assertEqual(canvas.get(2, 2).a, 0)
        self.assertEqual(canvas.get(40 + w - 2, 30 + h - 2).a, 0)

        border = theme.color(ColorRole.BORDER)
        for px, py in (
            (shape.x + shape.w // 2, shape.y + 2),
            (shape.x + shape.w // 2, shape.y + shape.h - 3),
        ):
            pixel = placeholder_img.get(px, py)
            self.assertFalse(pixel.a >= 200 and near(pixel, border, 12), pixel)

        translucent = theme.with_backdrop_blur_available(True).with_surface_mode(SurfaceMode.ULTRA)
        sample_x, sample_y = shape.x + shape.w // 2, shape.y + 4
        tf = AetherTextField(translucent, "")
        ultra_img = draw_component(tf, w, h)
        ultra_alpha = ultra_img.get(sample_x, sample_y).a
        self.assertGreater(ultra_alpha, 0)
        self.assertLess(ultra_alpha, 255)
        tf.set_surface_mode_override(SurfaceMode.SOLID)
        solid_img = draw_component(tf, w, h)
        self.assertEqual(solid_img.get(sample_x, sample_y).a, 255)
        tf.set_surface_mode_override(None)
        tf.set_transparency_override(TransparencyLevel.REDUCED)
        self.assertEqual(draw_component(tf, w, h).get(sample_x, sample_y).a, 255)
        tf.set_transparency_override(None)
        reduced_theme = translucent.with_reduced_transparency(True)
        reduced = AetherTextField(reduced_theme, "")
        self.assertEqual(draw_component(reduced, w, h).get(sample_x, sample_y).a, 255)

        rounded = AetherTextField(theme, "")
        rounded_img = draw_component(rounded, w, h)
        rounded_corner = rounded_img.get(shape.x + 2, shape.y + 2).a
        rounded.set_radius_mode_override(RadiusMode.NONE)
        none_img = draw_component(rounded, w, h)
        none_corner = none_img.get(shape.x + 2, shape.y + 2).a
        self.assertGreater(none_corner, rounded_corner + 100)
        self.assertEqual(rounded.effective_radius(RadiusShape.CONTROL), 0)
        rounded.set_radius_mode_override(RadiusMode.SUBTLE)
        self.assertEqual(rounded.effective_radius(RadiusShape.CONTROL), 6)
        rounded.set_radius_mode_override(None)
        self.assertEqual(rounded.effective_radius(RadiusShape.CONTROL), 12)

        off_theme = theme.with_container_mode(ContainerMode.OFF)
        on_theme = theme.with_container_mode(ContainerMode.ON)
        self.assertEqual(
            diff_pixels(
                draw_component(AetherTextField(off_theme, "A"), w, h),
                draw_component(AetherTextField(on_theme, "A"), w, h),
            ),
            0,
        )


class TextAreaTest(unittest.TestCase):
    def test_multiline_wrap_states_and_overrides(self):
        theme = default_theme()
        area = AetherTextArea(theme, "NOTES")
        w, h = area.preferred_size()
        min_content = int(round(theme.density.control_height * I.TEXT_AREA_MIN_HEIGHT_FACTOR))
        expected_content = max(
            min_content,
            I.TEXT_AREA_DEFAULT_ROWS * TypographyRole.CONTROL.line_height
            + I.TEXT_AREA_VERTICAL_PADDING * 2,
        )
        self.assertEqual((w, h), (I.FIELD_PREFERRED_WIDTH, expected_content + CONTROL_CHROME * 2))
        shape = Rect(0, 0, w, h).inset(CONTROL_CHROME)

        placeholder_img = draw_component(area, w, h)
        self.assertGreater(count_near_opaque(placeholder_img, theme.color(ColorRole.MUTED), 40), 3)

        area.text = "FIRST LINE\nSECOND LINE"
        two_line_img = draw_component(area, w, h)
        two_line_text = count_near_opaque(two_line_img, theme.color(ColorRole.TEXT), 45)
        self.assertGreater(two_line_text, 6)
        self.assertGreater(diff_pixels(placeholder_img, two_line_img), 50)

        area.text = "FIRST LINE"
        one_line_img = draw_component(area, w, h)
        self.assertLess(count_near_opaque(one_line_img, theme.color(ColorRole.TEXT), 45), two_line_text)

        area.text = "A" * 12
        short_img = draw_component(area, w, h)
        short_pixels = count_near_opaque(short_img, theme.color(ColorRole.TEXT), 45)
        area.text = "A" * 60
        wrapped_img = draw_component(area, w, h)
        wrapped_pixels = count_near_opaque(wrapped_img, theme.color(ColorRole.TEXT), 45)
        self.assertGreater(wrapped_pixels, short_pixels + 20)
        self.assertGreater(diff_pixels(short_img, wrapped_img), 30)
        area.text = ""

        area.rows = 6
        w6, h6 = area.preferred_size()
        self.assertEqual(w6, w)
        self.assertGreater(h6, h)
        area.rows = 0
        self.assertEqual(area.effective_rows(), I.TEXT_AREA_DEFAULT_ROWS)
        area.rows = 3

        area.hovered = True
        hover_img = draw_component(area, w, h)
        self.assertGreater(diff_pixels(placeholder_img, hover_img), 10)
        area.hovered = False

        area.show_focus_ring = True
        focus_img = draw_component(area, w, h)
        self.assertGreater(count_near(focus_img, theme.color(ColorRole.PRIMARY), 45, 64), 5)

        area.invalid = True
        area.text = "BAD"
        invalid_img = draw_component(area, w, h)
        self.assertGreater(count_near_opaque(invalid_img, theme.color(ColorRole.DANGER_SOFT), 35), 100)
        area.invalid = False
        area.show_focus_ring = False
        area.text = ""

        disabled = AetherTextArea(theme, "DISABLED")
        disabled.disabled = True
        disabled_img = draw_component(disabled, w, h)
        self.assertGreater(max_alpha(disabled_img), 50)
        self.assertLessEqual(max_alpha(disabled_img), 150)

        offset = AetherTextArea(theme, "OFFSET")
        offset.rect = Rect(40, 30, w, h)
        canvas = new_canvas(340, 200)
        offset.draw(canvas)
        self.assertGreater(canvas.get(40 + CONTROL_CHROME + w // 2, 30 + CONTROL_CHROME + h // 2).a, 0)
        self.assertEqual(canvas.get(2, 2).a, 0)

        border = theme.color(ColorRole.BORDER)
        for px, py in (
            (shape.x + shape.w // 2, shape.y + 2),
            (shape.x + shape.w // 2, shape.y + shape.h - 3),
        ):
            pixel = placeholder_img.get(px, py)
            self.assertFalse(pixel.a >= 200 and near(pixel, border, 12), pixel)

        translucent = theme.with_backdrop_blur_available(True).with_surface_mode(SurfaceMode.ULTRA)
        sample_x, sample_y = shape.x + shape.w // 2, shape.y + 4
        ta = AetherTextArea(translucent, "")
        ultra_img = draw_component(ta, w, h)
        ultra_alpha = ultra_img.get(sample_x, sample_y).a
        self.assertGreater(ultra_alpha, 0)
        self.assertLess(ultra_alpha, 255)
        ta.set_surface_mode_override(SurfaceMode.SOLID)
        self.assertEqual(draw_component(ta, w, h).get(sample_x, sample_y).a, 255)
        ta.set_surface_mode_override(None)
        ta.set_transparency_override(TransparencyLevel.REDUCED)
        self.assertEqual(draw_component(ta, w, h).get(sample_x, sample_y).a, 255)

        rounded = AetherTextArea(theme, "")
        rounded_corner = draw_component(rounded, w, h).get(shape.x + 2, shape.y + 2).a
        rounded.set_radius_mode_override(RadiusMode.NONE)
        none_corner = draw_component(rounded, w, h).get(shape.x + 2, shape.y + 2).a
        self.assertGreater(none_corner, rounded_corner + 100)
        rounded.set_radius_mode_override(None)

        self.assertEqual(
            diff_pixels(
                draw_component(AetherTextArea(theme.with_container_mode(ContainerMode.OFF), "A"), w, h),
                draw_component(AetherTextArea(theme.with_container_mode(ContainerMode.ON), "A"), w, h),
            ),
            0,
        )


class SelectTest(unittest.TestCase):
    def build_select(self, theme):
        select = AetherSelect(theme, "CHOOSE")
        select.add_option("ALPHA")
        select.add_disabled_option("BETA")
        select.add_option("GAMMA")
        return select

    def test_option_helpers_and_keyboard_highlight(self):
        theme = default_theme()
        select = AetherSelect(theme, "CHOOSE")
        self.assertEqual((select.selected_index, select.highlighted_index), (-1, -1))
        self.assertFalse(select.open)
        self.assertEqual(select.open_progress, 0.0)
        self.assertEqual(select.option_label(0), "")
        self.assertEqual(select.option_label(9), "")
        self.assertEqual(select.selected_label(), "")

        self.assertEqual(select.add_option("ALPHA"), 0)
        self.assertEqual(select.add_disabled_option("BETA"), 1)
        self.assertEqual(select.add_option_with_enabled("GAMMA", True), 2)
        self.assertEqual(select.add_option_with_enabled("DELTA", False), 3)
        self.assertIsInstance(select.options[0], SelectOption)
        self.assertEqual(select.option_count(), 4)
        self.assertEqual(select.option_label(2), "GAMMA")
        self.assertFalse(select.option_enabled(1))
        self.assertFalse(select.option_enabled(-1))
        self.assertFalse(select.option_enabled(99))
        self.assertTrue(select.option_enabled(0))

        self.assertFalse(select.select_index(1))
        self.assertEqual(select.selected_index, -1)
        self.assertTrue(select.select_index(2))
        self.assertEqual(select.selected_label(), "GAMMA")
        select.clear_selection()
        self.assertEqual(select.selected_index, -1)

        kb = self.build_select(theme)
        kb.move_highlight(1)
        self.assertEqual(kb.highlighted_index, 0)
        kb.move_highlight(1)
        self.assertEqual(kb.highlighted_index, 2)
        kb.move_highlight(1)
        self.assertEqual(kb.highlighted_index, 0)
        kb.move_highlight(-1)
        self.assertEqual(kb.highlighted_index, 2)
        kb.move_highlight(0)
        self.assertEqual(kb.highlighted_index, 2)
        kb.highlight_first()
        self.assertEqual(kb.highlighted_index, 0)
        kb.highlight_last()
        self.assertEqual(kb.highlighted_index, 2)
        kb.set_highlighted_index(1)
        self.assertEqual(kb.highlighted_index, -1)
        kb.set_highlighted_index(0)
        self.assertEqual(kb.highlighted_index, 0)

        kb.open_list()
        self.assertTrue(kb.open)
        self.assertEqual(kb.open_progress, 1.0)
        self.assertTrue(kb.commit_highlighted())
        self.assertEqual(kb.selected_index, 0)
        self.assertEqual(kb.selected_label(), "ALPHA")
        self.assertFalse(kb.open)
        self.assertEqual(kb.open_progress, 0.0)
        kb.set_highlighted_index(1)
        self.assertEqual(kb.highlighted_index, -1)
        self.assertFalse(kb.commit_highlighted())

        kb.select_index(2)
        kb.open_list()
        kb.toggle_open()
        self.assertFalse(kb.open)
        self.assertEqual(kb.open_progress, 0.0)
        kb.set_open_progress(1.7)
        self.assertEqual(kb.open_progress, 1.0)
        kb.set_open_progress(-1)
        self.assertEqual(kb.open_progress, 0.0)
        self.assertEqual(kb.effective_open_progress(), 0.0)
        kb.open = True
        self.assertEqual(kb.effective_open_progress(), 1.0)
        kb.set_open(False)
        self.assertEqual(kb.open_progress, 0.0)

        disabled = self.build_select(theme)
        disabled.select_index(0)
        disabled.disabled = True
        disabled.toggle_open()
        self.assertFalse(disabled.open)
        disabled.open_list()
        self.assertFalse(disabled.open)
        disabled.set_highlighted_index(0)
        self.assertEqual(disabled.highlighted_index, 0)
        self.assertFalse(disabled.commit_highlighted())
        disabled.move_highlight(1)
        self.assertEqual(disabled.highlighted_index, 0)
        disabled.highlight_first()
        disabled.highlight_last()
        self.assertEqual(disabled.highlighted_index, 0)

        empty = AetherSelect(theme, "")
        empty.move_highlight(1)
        empty.highlight_first()
        empty.highlight_last()
        self.assertEqual(empty.highlighted_index, -1)
        empty.draw(new_canvas(100, 60))
        empty.draw_menu(new_canvas(100, 60))

    def test_closed_rendering_states_and_overrides(self):
        theme = default_theme()
        select = self.build_select(theme)
        w, h = select.preferred_size()
        shape = Rect(0, 0, w, h).inset(CONTROL_CHROME)

        placeholder_img = draw_component(select, w, h)
        self.assertGreater(count_near_opaque(placeholder_img, theme.color(ColorRole.MUTED), 40), 3)

        self.assertFalse(select.select_index(1))
        self.assertTrue(select.select_index(2))
        value_img = draw_component(select, w, h)
        self.assertGreater(count_near_opaque(value_img, theme.color(ColorRole.TEXT), 45), 3)
        self.assertGreater(diff_pixels(placeholder_img, value_img), 30)

        select.hovered = True
        hover_img = draw_component(select, w, h)
        self.assertGreater(diff_pixels(value_img, hover_img), 10)
        select.hovered = False

        select.show_focus_ring = True
        focus_img = draw_component(select, w, h)
        self.assertGreater(count_near(focus_img, theme.color(ColorRole.PRIMARY), 45, 64), 5)
        select.show_focus_ring = False

        select.open_progress = 1.0
        open_img = draw_component(select, w, h)
        self.assertGreater(diff_pixels(value_img, open_img), 5)
        select.open_progress = 0.0

        disabled = self.build_select(theme)
        disabled.select_index(0)
        disabled.disabled = True
        disabled_img = draw_component(disabled, w, h)
        self.assertGreater(max_alpha(disabled_img), 50)
        self.assertLessEqual(max_alpha(disabled_img), 150)

        offset = self.build_select(theme)
        offset.select_index(0)
        offset.rect = Rect(40, 30, w, h)
        canvas = new_canvas(340, 120)
        offset.draw(canvas)
        self.assertGreater(canvas.get(40 + CONTROL_CHROME + w // 2, 30 + CONTROL_CHROME + h // 2).a, 0)
        self.assertEqual(canvas.get(2, 2).a, 0)

        border = theme.color(ColorRole.BORDER)
        for px, py in (
            (shape.x + shape.w // 2, shape.y + 2),
            (shape.x + shape.w // 2, shape.y + shape.h - 3),
        ):
            pixel = placeholder_img.get(px, py)
            self.assertFalse(pixel.a >= 200 and near(pixel, border, 12), pixel)

        rounded = self.build_select(theme)
        rounded_img = draw_component(rounded, w, h)
        rounded_corner = rounded_img.get(shape.x + 2, shape.y + 2).a
        rounded.set_radius_mode_override(RadiusMode.NONE)
        none_img = draw_component(rounded, w, h)
        none_corner = none_img.get(shape.x + 2, shape.y + 2).a
        self.assertGreater(none_corner, rounded_corner + 100)
        rounded.set_radius_mode_override(None)

        translucent = theme.with_backdrop_blur_available(True).with_surface_mode(SurfaceMode.ULTRA)
        ts = self.build_select(translucent)
        sample_x, sample_y = shape.x + shape.w // 2, shape.y + 4
        ultra_alpha = draw_component(ts, w, h).get(sample_x, sample_y).a
        self.assertGreater(ultra_alpha, 0)
        self.assertLess(ultra_alpha, 255)
        ts.set_surface_mode_override(SurfaceMode.SOLID)
        self.assertEqual(draw_component(ts, w, h).get(sample_x, sample_y).a, 255)
        ts.set_surface_mode_override(None)
        ts.set_transparency_override(TransparencyLevel.REDUCED)
        self.assertEqual(draw_component(ts, w, h).get(sample_x, sample_y).a, 255)

        self.assertEqual(
            diff_pixels(
                draw_component(self.build_select(theme.with_container_mode(ContainerMode.OFF)), w, h),
                draw_component(self.build_select(theme.with_container_mode(ContainerMode.ON)), w, h),
            ),
            0,
        )

    def test_menu_rendering_scroll_overrides_and_transitions(self):
        theme = default_theme()
        select = self.build_select(theme)
        select.select_index(2)
        w, h = select.preferred_size()
        select.rect = Rect(0, 0, w, h)
        mw, mh = select.menu_preferred_size()
        self.assertEqual(mh, select.visible_row_count() * I.SELECT_ROW_HEIGHT + I.SELECT_MENU_PADDING * 2 + CONTROL_CHROME * 2)
        self.assertEqual(mw, max(I.SELECT_MENU_MIN_WIDTH, w - CONTROL_CHROME * 2) + CONTROL_CHROME * 2)

        closed = new_canvas(mw, mh)
        select.draw_menu(closed)
        self.assertEqual(max_alpha(closed), 0)

        bounds = select.menu_bounds()
        self.assertEqual((bounds.x, bounds.y, bounds.w, bounds.h), (0, h, max(mw, w), mh))
        select.menu_rect = Rect(0, 0, mw, mh)
        self.assertEqual(select.menu_bounds(), Rect(0, 0, mw, mh))

        select.set_open(True)
        self.assertEqual((select.open, select.open_progress), (True, 1.0))
        menu_img = new_canvas(mw, mh)
        select.draw_menu(menu_img)
        menu_shape = Rect(0, 0, mw, mh).inset(CONTROL_CHROME)
        self.assertGreater(count_near_opaque(menu_img, theme.color(ColorRole.SURFACE), 30), 100)

        row_y = menu_shape.y + I.SELECT_MENU_PADDING + 2 * I.SELECT_ROW_HEIGHT
        bar_y = row_y + (I.SELECT_ROW_HEIGHT - I.SELECT_SELECTED_BAR_HEIGHT) // 2
        bar_sample = menu_img.get(
            menu_shape.x + I.SELECT_MENU_PADDING + I.SELECT_SELECTED_BAR_INSET + 1,
            bar_y + I.SELECT_SELECTED_BAR_HEIGHT // 2,
        )
        self.assertGreaterEqual(bar_sample.a, 200)
        self.assertTrue(near(bar_sample, theme.color(ColorRole.PRIMARY), 50), bar_sample)
        self.assertGreater(count_near_opaque(menu_img, theme.color(ColorRole.PRIMARY), 55), 5)

        disabled_text = AetherTextPaletteMix(theme)
        self.assertGreater(count_near_opaque(menu_img, disabled_text, 40), 0)

        before = new_canvas(mw, mh)
        select.draw_menu(before)
        select.set_highlighted_index(0)
        highlight_img = new_canvas(mw, mh)
        select.draw_menu(highlight_img)
        self.assertGreater(diff_pixels(before, highlight_img), 20)

        select.set_open_progress(0.5)
        half_img = new_canvas(mw, mh)
        select.draw_menu(half_img)
        self.assertGreater(diff_pixels(menu_img, half_img), 20)
        self.assertLess(max_alpha(half_img), max_alpha(menu_img))

        select.set_open_progress(1.0)
        select.set_open(False)
        closed = new_canvas(mw, mh)
        select.draw_menu(closed)
        self.assertEqual(max_alpha(closed), 0)

        # Scrolling keeps a high selected row visible inside the capped menu.
        many = AetherSelect(theme, "")
        for index in range(20):
            many.add_option("OPTION")
        many.add_option_with_enabled("A", True)
        many.select_index(15)
        many.set_highlighted_index(15)
        many.rect = Rect(0, 0, w, h)
        mmw, mmh = many.menu_preferred_size()
        self.assertLessEqual(mmh, I.SELECT_MAX_MENU_HEIGHT + CONTROL_CHROME * 2)
        many.menu_rect = Rect(0, 0, mmw, mmh)
        many.set_open(True)
        scroll_img = new_canvas(mmw, mmh)
        many.draw_menu(scroll_img)
        scroll_shape = Rect(0, 0, mmw, mmh).inset(CONTROL_CHROME)
        rows_visible = many.visible_row_count()
        start_row = 15 - rows_visible + 1
        row = 15 - start_row
        scroll_row_y = scroll_shape.y + I.SELECT_MENU_PADDING + row * I.SELECT_ROW_HEIGHT
        scroll_bar_y = scroll_row_y + (I.SELECT_ROW_HEIGHT - I.SELECT_SELECTED_BAR_HEIGHT) // 2
        scroll_bar = scroll_img.get(
            scroll_shape.x + I.SELECT_MENU_PADDING + I.SELECT_SELECTED_BAR_INSET + 1,
            scroll_bar_y + I.SELECT_SELECTED_BAR_HEIGHT // 2,
        )
        self.assertTrue(near(scroll_bar, theme.color(ColorRole.PRIMARY), 60), scroll_bar)
        self.assertGreater(scroll_bar.a, 150)

        translucent = theme.with_backdrop_blur_available(True).with_surface_mode(SurfaceMode.ULTRA)
        ms = AetherSelect(translucent, "")
        ms.add_option("A")
        ms.add_option("B")
        ms.rect = Rect(0, 0, w, h)
        ms.set_open(True)
        tmw, tmh = ms.menu_preferred_size()
        ms.menu_rect = Rect(0, 0, tmw, tmh)
        mshape = Rect(0, 0, tmw, tmh).inset(CONTROL_CHROME)
        sample_x, sample_y = mshape.x + mshape.w - 12, mshape.y + mshape.h - 4
        ultra_menu = new_canvas(tmw, tmh)
        ms.draw_menu(ultra_menu)
        ultra_alpha = ultra_menu.get(sample_x, sample_y).a
        self.assertGreater(ultra_alpha, 0)
        self.assertLess(ultra_alpha, 255)
        ms.set_surface_mode_override(SurfaceMode.SOLID)
        solid_menu = new_canvas(tmw, tmh)
        ms.draw_menu(solid_menu)
        self.assertEqual(solid_menu.get(sample_x, sample_y).a, 255)
        ms.set_surface_mode_override(None)
        ms.set_transparency_override(TransparencyLevel.REDUCED)
        reduced_menu = new_canvas(tmw, tmh)
        ms.draw_menu(reduced_menu)
        self.assertEqual(reduced_menu.get(sample_x, sample_y).a, 255)
        ms.set_transparency_override(None)

        rounded = AetherSelect(theme, "")
        rounded.add_option("A")
        rounded.add_option("B")
        rounded.rect = Rect(0, 0, w, h)
        rounded.set_open(True)
        rounded.menu_rect = Rect(0, 0, tmw, tmh)
        rounded_menu = new_canvas(tmw, tmh)
        rounded.draw_menu(rounded_menu)
        rounded_corner = rounded_menu.get(mshape.x + 2, mshape.y + 2).a
        rounded.set_radius_mode_override(RadiusMode.NONE)
        none_menu = new_canvas(tmw, tmh)
        rounded.draw_menu(none_menu)
        none_corner = none_menu.get(mshape.x + 2, mshape.y + 2).a
        self.assertGreater(none_corner, rounded_corner + 100)
        rounded.set_radius_mode_override(None)

        self.assertEqual(
            diff_pixels(
                self._render_menu(theme.with_container_mode(ContainerMode.OFF)),
                self._render_menu(theme.with_container_mode(ContainerMode.ON)),
            ),
            0,
        )
        local = self.build_select(theme)
        local.select_index(2)
        w, h = local.preferred_size()
        local.rect = Rect(0, 0, w, h)
        lmw, lmh = local.menu_preferred_size()
        local.menu_rect = Rect(0, 0, lmw, lmh)
        local.set_open(True)
        base_menu = new_canvas(lmw, lmh)
        local.draw_menu(base_menu)
        local.set_container_mode_override(ContainerMode.ON)
        override_menu = new_canvas(lmw, lmh)
        local.draw_menu(override_menu)
        self.assertEqual(diff_pixels(base_menu, override_menu), 0)
        self.assertEqual(local.effective_container_mode(), ContainerMode.ON)

    def _render_menu(self, theme):
        select = self.build_select(theme)
        select.select_index(2)
        w, h = select.preferred_size()
        select.rect = Rect(0, 0, w, h)
        mw, mh = select.menu_preferred_size()
        select.menu_rect = Rect(0, 0, mw, mh)
        select.set_open(True)
        canvas = new_canvas(mw, mh)
        select.draw_menu(canvas)
        return canvas

    def test_empty_menu_and_open_progress_geometry(self):
        theme = default_theme()
        select = AetherSelect(theme, "")
        select.rect = Rect(0, 0, 240, 56)
        select.open = True
        select.set_open_progress(0.5)
        self.assertAlmostEqual(select.effective_open_progress(), 0.5)
        canvas = new_canvas(260, 140)
        select.draw_menu(canvas)
        self.assertEqual(max_alpha(canvas), 0)
        self.assertEqual(select.visible_row_count(), 1)
        self.assertEqual(select.max_visible_rows(), 8)


def AetherTextPaletteMix(theme):
    from aether_ui import mix

    return mix(
        theme.color(ColorRole.SURFACE),
        theme.color(ColorRole.MUTED),
        I.SELECT_DISABLED_OPTION_ALPHA,
    )


if __name__ == "__main__":
    unittest.main()
