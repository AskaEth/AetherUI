# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

import os
import sys
import unittest

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

from aether_ui import (
    CARD_CHROME,
    SPACING,
    AetherPathListEditor,
    Canvas,
    ColorRole,
    ContainerMode,
    Density,
    NewPathListEditor,
    NewPathListEditorWithItems,
    PaletteName,
    RadiusMode,
    RadiusShape,
    Rect,
    SurfaceMode,
    TransparencyLevel,
    TypographyRole,
    clean_path_items,
    default_theme,
    new_path_list_editor_with_items,
)
from aether_ui import patheditor as P


def new_canvas(w, h):
    return Canvas(w, h)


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


def max_alpha(canvas):
    return max(canvas.data[3::4]) if canvas.data else 0


def region_max_alpha(canvas, rect):
    best = 0
    for y in range(max(0, rect.y), min(canvas.height, rect.y + rect.h)):
        for x in range(max(0, rect.x), min(canvas.width, rect.x + rect.w)):
            a = canvas.get(x, y).a
            if a > best:
                best = a
    return best


def region_alpha_samples(canvas, rect):
    values = []
    for y in range(max(0, rect.y), min(canvas.height, rect.y + rect.h)):
        for x in range(max(0, rect.x), min(canvas.width, rect.x + rect.w)):
            values.append(canvas.get(x, y).a)
    return values


def near(a, b, tol):
    return (
        abs(a.r - b.r) <= tol
        and abs(a.g - b.g) <= tol
        and abs(a.b - b.b) <= tol
    )


def render_component(component):
    w, h = component.preferred_size()
    component.rect = Rect(0, 0, w, h)
    canvas = new_canvas(w, h)
    component.draw(canvas)
    return canvas


class PathEditorTokenDimensionTest(unittest.TestCase):
    def test_constants_trace_to_tokens(self):
        self.assertEqual(P.PATH_EDITOR_DEFAULT_LABEL, "PATHS")
        self.assertEqual(P.PATH_EDITOR_DEFAULT_PLACEHOLDER, "ENTER PATH")
        self.assertEqual(P.PATH_EDITOR_DEFAULT_ADD_LABEL, "ADD")
        self.assertEqual(P.PATH_EDITOR_DEFAULT_EMPTY_TITLE, "NO PATHS YET")
        self.assertEqual(
            P.PATH_EDITOR_DEFAULT_EMPTY_DESCRIPTION, "ENTER A PATH AND CLICK ADD."
        )
        self.assertEqual(P.PATH_EDITOR_DEFAULT_EMPTY_ERROR, "ENTER A PATH.")
        self.assertEqual(P.PATH_EDITOR_DEFAULT_EDIT_LABEL, "EDIT")
        self.assertEqual(P.PATH_EDITOR_DEFAULT_REMOVE_LABEL, "REMOVE")
        self.assertEqual(P.PATH_EDITOR_DEFAULT_SAVE_LABEL, "SAVE")
        self.assertEqual(P.PATH_EDITOR_DEFAULT_CANCEL_LABEL, "CANCEL")
        self.assertEqual(P.PATH_EDITOR_MIN_WIDTH, SPACING[6] * 10)
        self.assertEqual(P.PATH_EDITOR_SECTION_GAP, SPACING[2])
        self.assertEqual(P.PATH_EDITOR_ADDER_GAP, SPACING[1])
        self.assertEqual(P.PATH_EDITOR_ROW_GAP, SPACING[0])
        self.assertEqual(P.PATH_EDITOR_ACTION_GAP, SPACING[0])
        self.assertEqual(P.PATH_EDITOR_ROW_INLINE_GAP, SPACING[2])
        self.assertEqual(P.PATH_EDITOR_ROW_PADDING_LEFT, SPACING[2])
        self.assertEqual(P.PATH_EDITOR_ROW_PADDING_RIGHT, SPACING[1])
        self.assertEqual(P.PATH_EDITOR_HEADER_HEIGHT, SPACING[4])
        self.assertEqual(P.PATH_EDITOR_INDEX_HEIGHT, SPACING[4])
        self.assertEqual(P.PATH_EDITOR_INDEX_MIN_WIDTH, SPACING[4])
        self.assertEqual(P.PATH_EDITOR_INPUT_PADDING_H, SPACING[2])
        self.assertEqual(P.PATH_EDITOR_EMPTY_PADDING_H, SPACING[3])
        self.assertEqual(P.PATH_EDITOR_EMPTY_GAP, SPACING[0])
        self.assertEqual(P.PATH_EDITOR_ROW_BUTTON_MIN_H, SPACING[4])
        self.assertEqual(P.PATH_EDITOR_ROW_BUTTON_PAD_H, SPACING[2])
        self.assertEqual(P.PATH_EDITOR_MIN_BUTTON_WIDTH, SPACING[6])
        self.assertEqual(P.PATH_EDITOR_ROW_TRANSLATE, SPACING[0])
        self.assertEqual(P.PATH_EDITOR_ERROR_TRANSLATE, SPACING[0])
        self.assertEqual(P.PATH_EDITOR_BUTTON_FONT_SIZE, 13)
        self.assertEqual(P.PATH_EDITOR_VALUE_FONT_SIZE, 13)
        self.assertAlmostEqual(P.PATH_EDITOR_DISABLED_OPACITY, 0.55)


class PathEditorStateTest(unittest.TestCase):
    def test_defaults_cleaning_and_set_items(self):
        theme = default_theme()
        editor = AetherPathListEditor(theme)
        self.assertEqual(editor.items, [])
        self.assertFalse(editor.disabled)
        self.assertEqual(editor.input, "")
        self.assertFalse(editor.adding)
        self.assertEqual(editor.enter_progress, 1.0)
        self.assertFalse(editor.editing)
        self.assertEqual(editor.editing_index, -1)
        self.assertEqual(editor.edit_buffer, "")
        self.assertFalse(editor.edit_invalid)
        self.assertEqual(editor.edit_progress, 1.0)
        self.assertFalse(editor.removing)
        self.assertEqual(editor.removing_index, -1)
        self.assertEqual(editor.removing_value, "")
        self.assertEqual(editor.remove_progress, 1.0)
        self.assertFalse(editor.error_visible)
        self.assertEqual(editor.error_message, "")
        self.assertEqual(editor.error_progress, 0.0)
        self.assertEqual(editor.hover_index, -1)
        self.assertTrue(editor.empty_visible())
        self.assertFalse(editor.is_editing())

        self.assertEqual(
            clean_path_items(["  A  ", "", "   ", " B/C "]), ["A", "B/C"]
        )
        self.assertEqual(clean_path_items(None), [])
        editor = AetherPathListEditor(theme, ["  ALPHA ", "", "BETA"])
        self.assertEqual(editor.items, ["ALPHA", "BETA"])
        self.assertEqual(editor.item_count(), 2)
        self.assertEqual(editor.count_text(), "2 ITEMS")
        self.assertIs(NewPathListEditor, AetherPathListEditor)
        self.assertIsInstance(new_path_list_editor_with_items(theme, ["X"]), AetherPathListEditor)
        self.assertEqual(NewPathListEditorWithItems(theme, ["X"]).items, ["X"])

        editor.adding = True
        editor.enter_progress = 0.4
        editor.start_edit(0)
        editor.edit_progress = 0.4
        editor.removing = True
        editor.removing_value = "GONE"
        editor.remove_progress = 0.4
        editor.hover_index = 1
        editor.show_error("KEEP")
        editor.set_items(["  ONE ", "TWO"])
        self.assertEqual(editor.items, ["ONE", "TWO"])
        self.assertFalse(editor.adding)
        self.assertEqual(editor.enter_progress, 1.0)
        self.assertFalse(editor.editing)
        self.assertEqual(editor.editing_index, -1)
        self.assertEqual(editor.edit_progress, 1.0)
        self.assertFalse(editor.removing)
        self.assertEqual(editor.removing_index, -1)
        self.assertEqual(editor.removing_value, "")
        self.assertEqual(editor.remove_progress, 1.0)
        self.assertEqual(editor.hover_index, -1)
        self.assertTrue(editor.error_visible)
        self.assertEqual(editor.error_message, "KEEP")

        self.assertEqual(AetherPathListEditor(theme, ["ONE"]).count_text(), "1 ITEM")
        self.assertEqual(AetherPathListEditor(theme).count_text(), "0 ITEMS")

    def test_add_submit_and_disabled(self):
        theme = default_theme()
        editor = AetherPathListEditor(theme)
        self.assertFalse(editor.add("   "))
        self.assertTrue(editor.error_visible)
        self.assertEqual(editor.error_message, editor.empty_error)
        self.assertEqual(editor.error_progress, 1.0)
        self.assertFalse(editor.adding)

        self.assertTrue(editor.add("  /ASSETS/ICONS  "))
        self.assertEqual(editor.items, ["/ASSETS/ICONS"])
        self.assertFalse(editor.error_visible)
        self.assertTrue(editor.adding)
        self.assertEqual(editor.enter_progress, 1.0)
        self.assertEqual(len(editor.items), 1)

        editor.input = "  /EMPTY  "
        self.assertTrue(editor.submit_add())
        self.assertEqual(editor.items, ["/ASSETS/ICONS", "/EMPTY"])
        self.assertEqual(editor.input, "")
        editor.input = "   "
        self.assertFalse(editor.submit_add())
        self.assertEqual(editor.input, "   ")
        self.assertTrue(editor.error_visible)

        reduced = AetherPathListEditor(theme.with_reduced_motion(True))
        self.assertTrue(reduced.add("REDUCED"))
        self.assertFalse(reduced.adding)
        self.assertEqual(reduced.enter_progress, 1.0)

        editor.disabled = True
        self.assertFalse(editor.add("BLOCKED"))
        self.assertEqual(len(editor.items), 2)

    def test_start_edit_commit_and_cancel(self):
        theme = default_theme()
        editor = AetherPathListEditor(theme, ["ONE", "TWO"])
        self.assertFalse(editor.start_edit(-1))
        self.assertFalse(editor.start_edit(2))
        self.assertTrue(editor.start_edit(0))
        self.assertTrue(editor.is_editing())
        self.assertEqual(editor.editing_index, 0)
        self.assertEqual(editor.edit_buffer, "ONE")
        self.assertEqual(editor.edit_progress, 1.0)
        self.assertTrue(editor.start_edit(0))

        editor.edit_buffer = "  EDITED  "
        self.assertTrue(editor.start_edit(1))
        self.assertEqual(editor.items, ["EDITED", "TWO"])
        self.assertEqual(editor.editing_index, 1)
        self.assertEqual(editor.edit_buffer, "TWO")

        editor.edit_buffer = "   "
        self.assertFalse(editor.commit_edit())
        self.assertTrue(editor.editing)
        self.assertTrue(editor.edit_invalid)
        self.assertTrue(editor.error_visible)
        self.assertEqual(editor.error_message, editor.empty_error)

        editor.cancel_edit()
        self.assertFalse(editor.editing)
        self.assertEqual(editor.editing_index, -1)
        self.assertEqual(editor.edit_buffer, "")
        self.assertFalse(editor.edit_invalid)
        self.assertFalse(editor.error_visible)
        self.assertEqual(editor.edit_progress, 1.0)

        # An unrelated error message is preserved by cancel_edit.
        editor.start_edit(1)
        editor.show_error("OTHER ERROR")
        editor.cancel_edit()
        self.assertTrue(editor.error_visible)
        self.assertEqual(editor.error_message, "OTHER ERROR")
        editor.clear_error()

        editor.start_edit(1)
        editor.edit_buffer = "NEW VALUE"
        self.assertTrue(editor.commit_edit())
        self.assertEqual(editor.items, ["EDITED", "NEW VALUE"])
        self.assertFalse(editor.editing)
        self.assertEqual(editor.editing_index, -1)
        self.assertEqual(editor.edit_buffer, "")
        self.assertFalse(editor.error_visible)

        self.assertTrue(editor.commit_edit())
        self.assertEqual(editor.editing_index, -1)

        editor.start_edit(0)
        editor.disabled = True
        self.assertFalse(editor.commit_edit())
        editor.disabled = False
        editor.editing_index = 9
        self.assertFalse(editor.commit_edit())
        self.assertFalse(editor.editing)

        editor.start_edit(0)
        editor.edit_buffer = "   "
        self.assertFalse(editor.commit_edit())
        self.assertTrue(editor.add("FRESH"))
        self.assertFalse(editor.editing)
        self.assertEqual(editor.items[-1], "FRESH")
        self.assertFalse(editor.error_visible)

    def test_remove_hover_and_transitions(self):
        theme = default_theme()
        editor = AetherPathListEditor(theme, ["A", "B", "C"])
        self.assertFalse(editor.remove(-1))
        self.assertFalse(editor.remove(3))

        editor.hover_index = 2
        editor.start_edit(2)
        self.assertTrue(editor.remove(0))
        self.assertEqual(editor.items, ["B", "C"])
        self.assertEqual(editor.hover_index, 1)
        self.assertEqual(editor.editing_index, 1)
        self.assertEqual(editor.edit_buffer, "C")
        self.assertTrue(editor.removing)
        self.assertEqual(editor.removing_index, 0)
        self.assertEqual(editor.removing_value, "A")
        self.assertEqual(editor.remove_progress, 1.0)
        self.assertFalse(editor.leaving_visible())

        editor.set_remove_progress(0.5)
        self.assertTrue(editor.leaving_visible())
        self.assertFalse(editor.empty_visible())
        self.assertTrue(editor.removing)
        editor.set_remove_progress(1.0)
        self.assertFalse(editor.removing)
        self.assertEqual(editor.removing_index, -1)
        self.assertEqual(editor.removing_value, "")
        self.assertFalse(editor.leaving_visible())

        editor.hover_index = 0
        self.assertTrue(editor.remove(0))
        self.assertEqual(editor.items, ["C"])
        self.assertEqual(editor.hover_index, -1)
        self.assertEqual(editor.editing_index, 0)
        editor.remove(0)
        self.assertEqual(editor.items, [])
        self.assertFalse(editor.editing)
        self.assertEqual(editor.editing_index, -1)

        reduced = AetherPathListEditor(theme.with_reduced_motion(True), ["X", "Y"])
        self.assertTrue(reduced.remove(0))
        self.assertFalse(reduced.removing)
        self.assertEqual(reduced.removing_index, -1)
        self.assertEqual(reduced.removing_value, "")

        disabled = AetherPathListEditor(theme, ["X"])
        disabled.disabled = True
        self.assertFalse(disabled.remove(0))

        hover_shift = AetherPathListEditor(theme, ["A", "B", "C"])
        hover_shift.hover_index = 1
        hover_shift.start_edit(0)
        hover_shift.remove(0)
        self.assertEqual(hover_shift.editing_index, -1)
        self.assertFalse(hover_shift.editing)
        self.assertEqual(hover_shift.hover_index, 0)

    def test_error_progress_helpers(self):
        theme = default_theme()
        editor = AetherPathListEditor(theme)
        editor.show_error("   ")
        self.assertEqual(editor.error_message, editor.empty_error)
        self.assertTrue(editor.error_visible)
        self.assertEqual(editor.error_progress, 1.0)
        editor.set_error_progress(0.5)
        self.assertEqual(editor.error_progress, 0.5)
        self.assertTrue(editor.error_visible)
        editor.set_error_progress(2.0)
        self.assertEqual(editor.error_progress, 1.0)
        editor.set_error_progress(0.0)
        self.assertFalse(editor.error_visible)
        self.assertEqual(editor.error_message, "")
        editor.show_error("CUSTOM")
        editor.set_error_progress(-1.0)
        self.assertFalse(editor.error_visible)
        editor.clear_error()
        self.assertFalse(editor.error_visible)
        self.assertEqual(editor.error_message, "")
        self.assertEqual(editor.error_progress, 0.0)

        editor.adding = True
        editor.set_enter_progress(0.4)
        self.assertTrue(editor.adding)
        self.assertEqual(editor.enter_progress, 0.4)
        editor.set_enter_progress(1.0)
        self.assertFalse(editor.adding)
        editor.set_edit_progress(0.25)
        self.assertEqual(editor.edit_progress, 0.25)
        editor.set_edit_progress(3.0)
        self.assertEqual(editor.edit_progress, 1.0)

        editor.removing = True
        editor.removing_value = "VALUE"
        editor.set_remove_progress(0.3)
        self.assertTrue(editor.removing)
        editor.set_remove_progress(1.0)
        self.assertFalse(editor.removing)
        self.assertEqual(editor.removing_value, "")

        editor.adding = True
        editor.enter_progress = 0.3
        editor.edit_progress = 0.3
        editor.removing = True
        editor.removing_index = 1
        editor.removing_value = "LEAVING"
        editor.remove_progress = 0.3
        editor.show_error("WAIT")
        editor.error_progress = 0.3
        editor.finish_transitions()
        self.assertFalse(editor.adding)
        self.assertEqual(editor.enter_progress, 1.0)
        self.assertEqual(editor.edit_progress, 1.0)
        self.assertFalse(editor.removing)
        self.assertEqual(editor.removing_index, -1)
        self.assertEqual(editor.removing_value, "")
        self.assertEqual(editor.remove_progress, 1.0)
        self.assertEqual(editor.error_progress, 1.0)
        editor.error_visible = False
        editor.error_progress = 0.3
        editor.finish_transitions()
        self.assertEqual(editor.error_progress, 0.3)


class PathEditorLayoutTest(unittest.TestCase):
    def test_preferred_size_follows_density_and_content(self):
        default = default_theme()
        editor = AetherPathListEditor(default)
        inset = CARD_CHROME + default.density.card_padding
        expected_empty_h = (
            P.PATH_EDITOR_EMPTY_PADDING_V * 2
            + TypographyRole.CONTROL.line_height
            + P.PATH_EDITOR_EMPTY_GAP
            + TypographyRole.CAPTION.line_height
        )
        expected_content_h = (
            P.PATH_EDITOR_HEADER_HEIGHT
            + P.PATH_EDITOR_SECTION_GAP
            + default.density.control_height
            + P.PATH_EDITOR_SECTION_GAP
            + expected_empty_h
        )
        self.assertEqual(
            editor.preferred_size(),
            (P.PATH_EDITOR_MIN_WIDTH + inset * 2, expected_content_h + inset * 2),
        )
        self.assertEqual(editor.empty_height(), expected_empty_h)
        self.assertEqual(editor.empty_lines(), ["ENTER A PATH AND CLICK ADD."])
        editor.empty_description = "FIRST\nSECOND"
        self.assertEqual(editor.empty_height(), P.PATH_EDITOR_EMPTY_PADDING_V * 2 + TypographyRole.CONTROL.line_height + P.PATH_EDITOR_EMPTY_GAP + 2 * TypographyRole.CAPTION.line_height)
        editor.empty_title = ""
        editor.empty_description = ""
        self.assertEqual(
            editor.empty_height(),
            P.PATH_EDITOR_EMPTY_PADDING_V * 2 + TypographyRole.CONTROL.line_height,
        )

        for density, control_height, card_padding in (
            (Density.COMPACT, 36, 16),
            (Density.COMFORTABLE, 40, 24),
            (Density.SPACIOUS, 44, 32),
        ):
            theme = default_theme().with_density(density)
            current = AetherPathListEditor(theme)
            current_inset = CARD_CHROME + card_padding
            self.assertEqual(current.row_height(), control_height)
            self.assertEqual(
                current.row_button_height(),
                max(control_height - SPACING[2], P.PATH_EDITOR_ROW_BUTTON_MIN_H),
            )
            self.assertEqual(current.content_inset(), current_inset)
            self.assertEqual(
                current.preferred_size(),
                (
                    P.PATH_EDITOR_MIN_WIDTH + current_inset * 2,
                    P.PATH_EDITOR_HEADER_HEIGHT
                    + P.PATH_EDITOR_SECTION_GAP
                    + control_height
                    + P.PATH_EDITOR_SECTION_GAP
                    + expected_empty_h
                    + current_inset * 2,
                ),
            )

        long_editor = AetherPathListEditor(
            default, ["A/VERY/LONG/PATH/VALUE/THAT/EXCEEDS/THE/MINIMUM/WIDTH"]
        )
        self.assertGreater(long_editor.required_content_width(), P.PATH_EDITOR_MIN_WIDTH)
        self.assertGreater(long_editor.preferred_size()[0], P.PATH_EDITOR_MIN_WIDTH + inset * 2)
        long_editor.start_edit(0)
        long_editor.edit_buffer = "X" * 80
        edit_width = long_editor.required_content_width()
        long_editor.cancel_edit()
        self.assertGreaterEqual(edit_width, long_editor.required_content_width())

        leaving = AetherPathListEditor(default, ["A"])
        leaving.removing = True
        leaving.removing_index = 0
        leaving.removing_value = "A" * 90
        leaving.remove_progress = 0.5
        self.assertTrue(leaving.leaving_visible())
        self.assertGreater(leaving.required_content_width(), P.PATH_EDITOR_MIN_WIDTH)

    def test_layout_bounds_rows_buttons_and_empty(self):
        theme = default_theme()
        editor = AetherPathListEditor(theme, ["ALPHA/BETA", "GAMMA"])
        w, h = editor.preferred_size()
        editor.rect = Rect(0, 0, w, h)
        layout = editor.compute_layout(w, h)
        inset = CARD_CHROME + theme.density.card_padding
        self.assertEqual(layout.shape, Rect(0, 0, w, h).inset(CARD_CHROME))
        self.assertEqual(layout.content, Rect(inset, inset, w - inset * 2, h - inset * 2))
        self.assertEqual(layout.header.y, inset)
        self.assertEqual(layout.header.h, P.PATH_EDITOR_HEADER_HEIGHT)
        self.assertEqual(
            layout.adder.y,
            layout.header.y + P.PATH_EDITOR_HEADER_HEIGHT + P.PATH_EDITOR_SECTION_GAP,
        )
        self.assertEqual(layout.input.x, layout.content.x)
        self.assertEqual(
            layout.add_button.x,
            layout.input.x + layout.input.w + P.PATH_EDITOR_ADDER_GAP,
        )
        self.assertEqual(layout.add_button.w, editor.button_width(editor.add_label))
        self.assertEqual(
            layout.add_button.x + layout.add_button.w,
            layout.content.x + layout.content.w,
        )
        self.assertEqual(
            layout.count.x + layout.count.w, layout.content.x + layout.content.w
        )
        self.assertEqual(len(layout.rows), 2)
        row0, row1 = layout.rows
        self.assertEqual(row0.rect.x, layout.content.x)
        self.assertEqual(row0.rect.w, layout.content.w)
        self.assertEqual(
            row1.rect.y, row0.rect.y + row0.rect.h + P.PATH_EDITOR_ROW_GAP
        )
        self.assertEqual(
            row0.rect.y,
            layout.adder.y + layout.adder.h + P.PATH_EDITOR_SECTION_GAP,
        )
        self.assertEqual(row0.index_rect.x, row0.rect.x + P.PATH_EDITOR_ROW_PADDING_LEFT)
        self.assertEqual(row0.index_rect.w, editor.index_width(1))
        self.assertEqual(
            row0.index_rect.x + row0.index_rect.w + P.PATH_EDITOR_ROW_INLINE_GAP,
            row0.value_rect.x,
        )
        self.assertEqual(
            row0.edit_rect.x,
            row0.remove_rect.x - P.PATH_EDITOR_ACTION_GAP - row0.edit_rect.w,
        )
        self.assertEqual(
            row0.value_rect.x + row0.value_rect.w + P.PATH_EDITOR_ROW_INLINE_GAP,
            row0.edit_rect.x,
        )
        self.assertEqual(
            row0.remove_rect.x + row0.remove_rect.w,
            row0.rect.x + row0.rect.w - P.PATH_EDITOR_ROW_PADDING_RIGHT,
        )
        self.assertGreater(row0.value_rect.w, 0)
        for row in layout.rows:
            self.assertGreaterEqual(row.index_rect.x, row.rect.x)
            self.assertLessEqual(row.index_rect.x + row.index_rect.w, row.rect.x + row.rect.w)
            self.assertLessEqual(row.edit_rect.x + row.edit_rect.w, row.rect.x + row.rect.w)
            self.assertLessEqual(row.remove_rect.x + row.remove_rect.w, row.rect.x + row.rect.w)
            self.assertGreaterEqual(row.remove_rect.y, row.rect.y)
            self.assertLessEqual(row.remove_rect.y + row.remove_rect.h, row.rect.y + row.rect.h)
        self.assertEqual(editor.row_bounds(0), row0.rect)
        self.assertEqual(editor.row_bounds(1), row1.rect)
        self.assertEqual(editor.row_bounds(5), Rect(0, 0, 0, 0))
        self.assertEqual(editor.add_button_bounds(), layout.add_button)
        self.assertEqual(editor.edit_button_bounds(0), row0.edit_rect)
        self.assertEqual(editor.remove_button_bounds(0), row0.remove_rect)
        self.assertEqual(editor.edit_button_bounds(9), Rect(0, 0, 0, 0))
        self.assertEqual(editor.empty_bounds(), Rect(0, 0, 0, 0))

        editor.start_edit(0)
        w, h = editor.preferred_size()
        editor.rect = Rect(0, 0, w, h)
        edit_layout = editor.compute_layout(w, h)
        edit_row = edit_layout.rows[0]
        self.assertTrue(edit_row.editing)
        self.assertFalse(edit_row.entering)
        self.assertEqual(edit_row.edit_rect, Rect(0, 0, 0, 0))
        self.assertEqual(edit_row.remove_rect, Rect(0, 0, 0, 0))
        self.assertEqual(
            edit_row.input_rect.x,
            edit_row.index_rect.x + edit_row.index_rect.w + P.PATH_EDITOR_ROW_INLINE_GAP,
        )
        self.assertEqual(
            edit_row.input_rect.x + edit_row.input_rect.w + P.PATH_EDITOR_ROW_INLINE_GAP,
            edit_row.save_rect.x,
        )
        self.assertEqual(
            edit_row.save_rect.x + edit_row.save_rect.w + P.PATH_EDITOR_ACTION_GAP,
            edit_row.cancel_rect.x,
        )
        self.assertEqual(
            edit_row.cancel_rect.x + edit_row.cancel_rect.w,
            edit_row.rect.x + edit_row.rect.w - P.PATH_EDITOR_ROW_PADDING_RIGHT,
        )
        self.assertGreater(edit_row.input_rect.w, 0)
        self.assertEqual(editor.edit_input_bounds(), edit_row.input_rect)
        self.assertEqual(editor.save_button_bounds(), edit_row.save_rect)
        self.assertEqual(editor.cancel_button_bounds(), edit_row.cancel_rect)
        self.assertEqual(editor.edit_button_bounds(0), Rect(0, 0, 0, 0))
        self.assertEqual(editor.remove_button_bounds(0), Rect(0, 0, 0, 0))

        # Empty state bounds and error row spacing.
        empty_editor = AetherPathListEditor(theme)
        ew, eh = empty_editor.preferred_size()
        empty_editor.rect = Rect(0, 0, ew, eh)
        empty_layout = empty_editor.compute_layout(ew, eh)
        self.assertTrue(empty_layout.has_empty)
        self.assertEqual(empty_editor.empty_bounds(), empty_layout.empty)
        self.assertEqual(empty_layout.empty.y, empty_layout.adder.y + empty_layout.adder.h + P.PATH_EDITOR_SECTION_GAP)

        editor.cancel_edit()
        editor.show_error("BAD PATH")
        w, h = editor.preferred_size()
        editor.rect = Rect(0, 0, w, h)
        error_layout = editor.compute_layout(w, h)
        self.assertTrue(error_layout.has_error)
        self.assertEqual(error_layout.error.h, TypographyRole.CAPTION.line_height)
        self.assertEqual(
            error_layout.rows[0].rect.y,
            error_layout.error.y + error_layout.error.h + P.PATH_EDITOR_SECTION_GAP,
        )
        self.assertEqual(
            editor.preferred_size()[1], h
        )

        # Leaving row is inserted at the removal index and excluded from row_bounds.
        leaving_editor = AetherPathListEditor(theme, ["A", "B"])
        leaving_editor.removing = True
        leaving_editor.removing_index = 1
        leaving_editor.removing_value = "B"
        leaving_editor.remove_progress = 0.5
        lw, lh = leaving_editor.preferred_size()
        leaving_editor.rect = Rect(0, 0, lw, lh)
        leaving_layout = leaving_editor.compute_layout(lw, lh)
        self.assertEqual(len(leaving_layout.rows), 3)
        self.assertFalse(leaving_layout.rows[0].leaving)
        self.assertTrue(leaving_layout.rows[1].leaving)
        self.assertFalse(leaving_layout.rows[2].leaving)
        self.assertEqual(leaving_editor.row_bounds(1), leaving_layout.rows[2].rect)

        auto = AetherPathListEditor(theme, ["X"])
        auto.rect = Rect(30, 40, 0, 0)
        self.assertEqual(auto.effective_size(), auto.preferred_size())


class PathEditorRenderingTest(unittest.TestCase):
    def test_rendering_container_mode_overrides_and_reduced_fallback(self):
        theme = default_theme()
        editor = AetherPathListEditor(theme)
        off = render_component(editor)
        layout = editor.compute_layout(editor.rect.w, editor.rect.h)
        self.assertEqual(off.get(2, 2).a, 0)
        self.assertEqual(off.get(layout.shape.x + 2, layout.shape.y + 2).a, 0)
        self.assertGreater(region_max_alpha(off, layout.label), 20)
        self.assertGreater(region_max_alpha(off, layout.count), 100)
        self.assertGreater(region_max_alpha(off, layout.input), 100)
        self.assertGreater(region_max_alpha(off, layout.add_button), 100)
        self.assertGreater(region_max_alpha(off, layout.empty), 100)
        empty_pixel = off.get(layout.empty.x + 8, layout.empty.y + 8)
        self.assertEqual(empty_pixel.a, 255)
        self.assertTrue(near(empty_pixel, theme.color(ColorRole.SOFT), 3))

        on_theme = theme.with_container_mode(ContainerMode.ON)
        on_editor = AetherPathListEditor(on_theme)
        on = render_component(on_editor)
        self.assertGreater(diff_pixels(off, on), 800)
        self.assertGreater(
            region_max_alpha(on, Rect(CARD_CHROME + 4, CARD_CHROME + 28, 16, 16)), 0
        )

        on_editor.set_container_mode_override(ContainerMode.OFF)
        forced_off = new_canvas(on.width, on.height)
        on_editor.draw(forced_off)
        self.assertEqual(diff_pixels(forced_off, off), 0)
        editor.set_container_mode_override(ContainerMode.ON)
        forced_on = new_canvas(off.width, off.height)
        editor.draw(forced_on)
        self.assertEqual(diff_pixels(forced_on, on), 0)
        on_editor.set_container_mode_override(None)
        editor.set_container_mode_override(None)

        blur_theme = theme.with_backdrop_blur_available(True)
        blur_editor = AetherPathListEditor(blur_theme)
        blur_editor.set_container_mode_override(ContainerMode.ON)
        blur_editor.set_surface_mode_override(SurfaceMode.ULTRA)
        ultra_img = render_component(blur_editor)
        probe = Rect(CARD_CHROME + 4, CARD_CHROME + 28, 16, 16)
        ultra_values = [a for a in region_alpha_samples(ultra_img, probe) if a > 0]
        self.assertTrue(ultra_values)
        self.assertLess(max(ultra_values), 255)
        blur_editor.set_surface_mode_override(SurfaceMode.SOLID)
        solid_img = new_canvas(ultra_img.width, ultra_img.height)
        blur_editor.rect = Rect(0, 0, ultra_img.width, ultra_img.height)
        blur_editor.draw(solid_img)
        solid_values = [a for a in region_alpha_samples(solid_img, probe) if a > 0]
        self.assertTrue(solid_values)
        self.assertTrue(all(a == 255 for a in solid_values))
        blur_editor.set_surface_mode_override(None)
        blur_editor.set_transparency_override(TransparencyLevel.REDUCED)
        reduced_img = new_canvas(ultra_img.width, ultra_img.height)
        blur_editor.draw(reduced_img)
        reduced_values = [a for a in region_alpha_samples(reduced_img, probe) if a > 0]
        self.assertTrue(reduced_values)
        self.assertTrue(all(a == 255 for a in reduced_values))
        blur_editor.set_transparency_override(None)

        reduced_theme_editor = AetherPathListEditor(
            blur_theme.with_reduced_transparency(True)
        )
        reduced_theme_editor.set_container_mode_override(ContainerMode.ON)
        reduced_theme_editor.set_surface_mode_override(SurfaceMode.ULTRA)
        reduced_theme_img = render_component(reduced_theme_editor)
        reduced_theme_values = [
            a for a in region_alpha_samples(reduced_theme_img, probe) if a > 0
        ]
        self.assertTrue(reduced_theme_values)
        self.assertTrue(all(a == 255 for a in reduced_theme_values))

        radius_editor = AetherPathListEditor(on_theme)
        radius_img = render_component(radius_editor)
        corner = Rect(CARD_CHROME + 1, CARD_CHROME + 1, 5, 5)
        round_alpha = region_max_alpha(radius_img, corner)
        radius_editor.set_radius_mode_override(RadiusMode.NONE)
        none_img = new_canvas(radius_img.width, radius_img.height)
        radius_editor.rect = Rect(0, 0, radius_img.width, radius_img.height)
        radius_editor.draw(none_img)
        self.assertGreater(region_max_alpha(none_img, corner), round_alpha)
        self.assertEqual(radius_editor.effective_radius(RadiusShape.PANEL), 0)
        radius_editor.set_radius_mode_override(None)

        palette_theme = theme.with_palette_name(PaletteName.ICE)
        palette_editor = AetherPathListEditor(palette_theme)
        self.assertGreater(
            diff_pixels(render_component(editor), render_component(palette_editor)), 0
        )

    def test_flat_rows_hover_disabled_and_states(self):
        theme = default_theme()
        editor = AetherPathListEditor(theme, ["A", "B"])
        rendered = render_component(editor)
        layout = editor.compute_layout(editor.rect.w, editor.rect.h)
        row0 = layout.rows[0].rect
        mid_y = row0.y + row0.h // 2
        sample_x = row0.x + row0.w // 2
        top_pixel = rendered.get(sample_x, row0.y + 6)
        bottom_pixel = rendered.get(sample_x, row0.y + row0.h - 6)
        self.assertEqual(top_pixel, bottom_pixel)
        self.assertEqual(top_pixel.a, 255)
        self.assertTrue(near(top_pixel, theme.color(ColorRole.SOFT), 3))

        baseline = new_canvas(rendered.width, rendered.height)
        editor.rect = Rect(0, 0, rendered.width, rendered.height)
        editor.draw(baseline)
        editor.hover_index = 0
        hover = new_canvas(rendered.width, rendered.height)
        editor.draw(hover)
        self.assertGreater(diff_pixels(baseline, hover), 0)
        hover_pixel = hover.get(sample_x, row0.y + 6)
        self.assertEqual(hover_pixel.a, 255)
        self.assertTrue(near(hover_pixel, theme.color(ColorRole.SURFACE), 3))

        editor.disabled = True
        disabled_no_hover = new_canvas(rendered.width, rendered.height)
        editor.draw(disabled_no_hover)
        self.assertTrue(1 <= max_alpha(disabled_no_hover) <= 141)
        editor.hover_index = -1
        disabled_hover_off = new_canvas(rendered.width, rendered.height)
        editor.draw(disabled_hover_off)
        self.assertEqual(diff_pixels(disabled_no_hover, disabled_hover_off), 0)
        editor.disabled = False
        editor.hover_index = -1

        # Editing row shows input/save/cancel and invalid state changes the input fill.
        edit_editor = AetherPathListEditor(theme, ["A", "B"])
        edit_editor.start_edit(0)
        edit_img = render_component(edit_editor)
        edit_layout = edit_editor.compute_layout(edit_editor.rect.w, edit_editor.rect.h)
        edit_row = edit_layout.rows[0]
        edit_pixels = region_max_alpha(edit_img, edit_row.edit_rect)
        value_pixels = region_max_alpha(edit_img, edit_row.value_rect)
        save_pixels = region_max_alpha(edit_img, edit_row.save_rect)
        self.assertGreater(region_max_alpha(edit_img, edit_row.input_rect), 100)
        self.assertGreater(save_pixels, 100)
        self.assertGreater(region_max_alpha(edit_img, edit_row.cancel_rect), 50)

        edit_editor.edit_buffer = "   "
        self.assertFalse(edit_editor.commit_edit())
        self.assertTrue(edit_editor.edit_invalid)
        invalid_img = new_canvas(edit_img.width, edit_img.height)
        edit_editor.rect = Rect(0, 0, edit_img.width, edit_img.height)
        edit_editor.draw(invalid_img)
        self.assertGreater(diff_pixels(edit_img, invalid_img), 0)
        input_pixel = invalid_img.get(edit_row.input_rect.x + 2, edit_row.input_rect.y + 2)
        self.assertGreater(input_pixel.a, 100)
        self.assertEqual(value_pixels, 0)
        self.assertEqual(edit_pixels, 0)

        # Entering and leaving row transitions change pixels; reduced motion settles.
        transition = AetherPathListEditor(theme, ["ONE"])
        self.assertTrue(transition.add("TWO"))
        self.assertTrue(transition.adding)
        settled = render_component(transition)
        transition.set_enter_progress(0.5)
        self.assertTrue(transition.adding)
        entering = new_canvas(settled.width, settled.height)
        transition.rect = Rect(0, 0, settled.width, settled.height)
        transition.draw(entering)
        self.assertGreater(diff_pixels(settled, entering), 0)
        transition.finish_transitions()
        self.assertFalse(transition.adding)
        settled_again = new_canvas(settled.width, settled.height)
        transition.draw(settled_again)
        self.assertEqual(diff_pixels(settled, settled_again), 0)

        leaving = AetherPathListEditor(theme, ["ONE", "TWO"])
        before = render_component(leaving)
        self.assertTrue(leaving.remove(0))
        self.assertTrue(leaving.removing)
        leaving.set_remove_progress(0.5)
        self.assertTrue(leaving.leaving_visible())
        leaving_img = new_canvas(before.width, before.height)
        leaving.rect = Rect(0, 0, before.width, before.height)
        leaving.draw(leaving_img)
        self.assertGreater(diff_pixels(before, leaving_img), 0)
        self.assertFalse(leaving.empty_visible())
        leaving.set_remove_progress(1.0)
        self.assertFalse(leaving.removing)
        leaving.finish_transitions()

        reduced = AetherPathListEditor(theme.with_reduced_motion(True), ["ONE"])
        reduced_before = render_component(reduced)
        self.assertTrue(reduced.remove(0))
        self.assertFalse(reduced.removing)
        self.assertTrue(reduced.empty_visible())
        reduced_img = new_canvas(reduced_before.width, reduced_before.height)
        reduced.rect = Rect(0, 0, reduced_before.width, reduced_before.height)
        reduced.draw(reduced_img)
        self.assertGreater(
            region_max_alpha(reduced_img, reduced.compute_layout(reduced_before.width, reduced_before.height).empty),
            100,
        )

        # Error banner shifts rows and changes the add-input fill.
        error_editor = AetherPathListEditor(theme, ["ONE"])
        no_error = render_component(error_editor)
        error_w, error_h = no_error.width, no_error.height
        error_editor.show_error("BAD PATH")
        error_editor.rect = Rect(0, 0, error_w, error_h)
        error_img = new_canvas(error_w, error_h)
        error_editor.draw(error_img)
        self.assertGreater(diff_pixels(no_error, error_img), 0)
        error_layout = error_editor.compute_layout(error_editor.rect.w, error_editor.rect.h)
        self.assertTrue(error_layout.has_error)
        self.assertGreater(region_max_alpha(error_img, error_layout.error), 30)
        error_editor.set_error_progress(0.5)
        half_error = new_canvas(error_img.width, error_img.height)
        error_editor.rect = Rect(0, 0, error_img.width, error_img.height)
        error_editor.draw(half_error)
        self.assertGreater(diff_pixels(error_img, half_error), 0)
        error_editor.set_error_progress(0.0)
        self.assertFalse(error_editor.error_visible)
        self.assertEqual(error_editor.error_message, "")

        # Adding blank shows the error and input adopts the danger soft fill.
        blank = AetherPathListEditor(theme)
        blank_clean = render_component(blank)
        blank_w, blank_h = blank_clean.width, blank_clean.height
        self.assertFalse(blank.add("  "))
        self.assertTrue(blank.error_visible)
        blank.rect = Rect(0, 0, blank_w, blank_h)
        blank_img = new_canvas(blank_w, blank_h)
        blank.draw(blank_img)
        self.assertGreater(diff_pixels(blank_clean, blank_img), 0)


if __name__ == "__main__":
    unittest.main()
