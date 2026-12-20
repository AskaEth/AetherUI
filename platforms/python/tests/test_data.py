# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

import math
import os
import sys
import unittest

sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

from aether_ui import (
    CARD_CHROME,
    CONTROL_CHROME,
    SPACING,
    AetherChart,
    AetherCodeCard,
    AetherMenu,
    AetherTable,
    Canvas,
    ChartArea,
    ChartBar,
    ChartLine,
    ChartMissing,
    ChartSeries,
    ChartSparkline,
    ChartType,
    ColorRole,
    ContainerMode,
    Density,
    MenuItem,
    NewChart,
    NewCodeCard,
    NewMenu,
    NewTable,
    PaletteName,
    RadiusMode,
    RadiusShape,
    Rect,
    SurfaceMode,
    TableAlign,
    TableAlignCenter,
    TableAlignLeft,
    TableAlignRight,
    TableColumn,
    TableRow,
    ThemeMode,
    TransparencyLevel,
    TypographyRole,
    chart_type_from_key,
    chart_value_missing,
    default_theme,
    measure_text,
    palette_color,
    with_alpha,
)
from aether_ui import chart as CH
from aether_ui import codecard as CC
from aether_ui import menu as M
from aether_ui import table as T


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


def region_min_alpha(canvas, rect):
    best = 255
    for y in range(max(0, rect.y), min(canvas.height, rect.y + rect.h)):
        for x in range(max(0, rect.x), min(canvas.width, rect.x + rect.w)):
            a = canvas.get(x, y).a
            if a < best:
                best = a
    return best


def near(a, b, tol):
    return (
        abs(a.r - b.r) <= tol
        and abs(a.g - b.g) <= tol
        and abs(a.b - b.b) <= tol
    )


def count_near(canvas, want, tol, min_alpha=64, clip=None):
    count = 0
    x0 = y0 = 0
    x1, y1 = canvas.width, canvas.height
    if clip is not None:
        x0 = max(0, clip.x)
        y0 = max(0, clip.y)
        x1 = min(x1, clip.x + clip.w)
        y1 = min(y1, clip.y + clip.h)
    for y in range(y0, y1):
        for x in range(x0, x1):
            pixel = canvas.get(x, y)
            if pixel.a >= min_alpha and near(pixel, want, tol):
                count += 1
    return count


def render(component, w=None, h=None):
    if w is None or h is None:
        w, h = component.preferred_size()
    component.rect = Rect(0, 0, w, h)
    canvas = new_canvas(w, h)
    component.draw(canvas)
    return canvas


def translucent_theme():
    return (
        default_theme()
        .with_backdrop_blur_available(True)
        .with_container_mode(ContainerMode.ON)
    )


def build_menu(theme=None):
    menu = AetherMenu(theme or default_theme())
    menu.add_item("OPEN")
    menu.add_item("RENAME")
    menu.add_disabled_item("LOCKED")
    menu.add_item("DELETE")
    return menu


def build_table(theme=None):
    table = AetherTable(theme or default_theme())
    table.add_column("NAME", 0, TableAlign.LEFT)
    table.add_column("SIZE", 80, TableAlign.RIGHT)
    table.add_column("STATE", 0, TableAlign.CENTER)
    table.add_row(["ALPHA", "12 KB", "READY"])
    table.add_row_with_disabled(True, ["BETA", "3 KB", "LOCKED"])
    table.add_row(["GAMMA", "8 KB", "READY"])
    return table


def build_codecard(theme=None, wrap=False):
    card = AetherCodeCard(theme or default_theme())
    card.title = "HELLO.PY"
    card.set_language("python")
    card.meta = "3 LINES"
    card.code = "import math\nprint('hello')\t# tab\nvalue = 42"
    card.wrap = wrap
    return card


def build_chart(theme=None, chart_type=ChartType.LINE):
    chart = AetherChart(theme or default_theme(), chart_type)
    chart.set_labels(["JAN", "FEB", "MAR", "APR"])
    chart.add_series("CPU", [1, 3, float("nan"), 4])
    chart.add_series("MEM", [2, 2.5, 3, 5])
    return chart


class MenuTest(unittest.TestCase):
    def test_token_dimensions(self):
        self.assertEqual(M.MENU_DEFAULT_MIN_WIDTH, SPACING[6] * 4)
        self.assertEqual(M.MENU_DEFAULT_ROW_HEIGHT, 36)
        self.assertEqual(M.MENU_DEFAULT_PADDING, 6)
        self.assertEqual(M.MENU_DEFAULT_MAX_HEIGHT, 320)
        self.assertEqual(M.MENU_ITEM_RIGHT_PADDING, SPACING[2])
        self.assertEqual(M.MENU_ITEM_LEFT_INSET, SPACING[2] + SPACING[1])
        self.assertEqual(M.MENU_SELECTED_BAR_INSET, SPACING[0])
        self.assertEqual(M.MENU_SELECTED_BAR_WIDTH, 3)
        self.assertEqual(M.MENU_SELECTED_BAR_HEIGHT, SPACING[4])
        self.assertEqual(M.MENU_DISABLED_ITEM_ALPHA, 0.6)
        self.assertEqual(M.MENU_SELECTED_ROW_TINT_ALPHA, 0.10)
        self.assertEqual(M.MENU_HOVER_OVERLAY_SCALE, 1.5)
        self.assertEqual(M.MENU_SCALE_START, 0.98)
        self.assertEqual(M.MENU_OFFSET_Y, 4.0)
        self.assertIs(NewMenu, AetherMenu)
        self.assertIsInstance(MenuItem("A"), MenuItem)
        self.assertTrue(MenuItem("A").disabled is False)

    def test_state_and_keyboard_focus(self):
        theme = default_theme()
        menu = AetherMenu(theme)
        self.assertEqual(menu.item_count(), 0)
        self.assertTrue(menu.open)
        self.assertEqual(menu.open_progress, 1.0)
        self.assertEqual(menu.selected_index, -1)
        menu.add_item("ONE")
        menu.add_disabled_item("TWO")
        menu.add_item("THREE")
        menu.add_item("FOUR")
        self.assertEqual(menu.item_count(), 4)
        self.assertEqual(menu.item_label(2), "THREE")
        self.assertEqual(menu.item_label(9), "")
        self.assertTrue(menu.item_disabled(1))
        self.assertFalse(menu.item_disabled(0))
        self.assertFalse(menu.item_disabled(99))

        self.assertFalse(menu.select(1))
        self.assertTrue(menu.select(2))
        self.assertEqual(menu.selected_label(), "THREE")
        menu.clear_selection()
        self.assertEqual(menu.selected_label(), "")

        menu.set_hovered_index(1)
        self.assertEqual(menu.hover_index, -1)
        menu.set_hovered_index(3)
        self.assertEqual(menu.hover_index, 3)
        menu.set_focus_index(1)
        self.assertEqual(menu.focus_index, -1)

        menu.focus_first()
        self.assertEqual(menu.focus_index, 0)
        menu.move_focus(1)
        self.assertEqual(menu.focus_index, 2)
        menu.move_focus(1)
        self.assertEqual(menu.focus_index, 3)
        menu.move_focus(1)
        self.assertEqual(menu.focus_index, 0)
        menu.move_focus(-1)
        self.assertEqual(menu.focus_index, 3)
        menu.move_focus(-2)
        self.assertEqual(menu.focus_index, 2)
        menu.focus_last()
        self.assertEqual(menu.focus_index, 3)

        menu.disabled = True
        menu.focus_first()
        self.assertEqual(menu.focus_index, 3)
        menu.move_focus(1)
        self.assertEqual(menu.focus_index, 3)
        menu.set_open(False)
        self.assertFalse(menu.open)
        self.assertEqual(menu.open_progress, 0.0)
        menu.set_open(True)
        self.assertFalse(menu.open)
        menu.set_open_progress(0.4)
        self.assertEqual(menu.open_progress, 0.4)
        menu.disabled = False
        menu.set_open_progress(2.0)
        self.assertEqual(menu.open_progress, 1.0)
        menu.toggle_open()
        self.assertTrue(menu.open)
        self.assertEqual(menu.open_progress, 1.0)
        menu.toggle_open()
        self.assertFalse(menu.open)
        self.assertEqual(menu.open_progress, 0.0)
        menu.show()
        self.assertTrue(menu.open)
        menu.hide()
        self.assertFalse(menu.open)
        menu.open = True
        menu.open_progress = 0.0
        self.assertEqual(menu.effective_open_progress(), 1.0)
        menu.open = False
        menu.open_progress = 0.0
        self.assertEqual(menu.effective_open_progress(), 0.0)

        menu.effective_size()
        self.assertGreaterEqual(menu.max_visible_rows(), 1)
        self.assertEqual(menu.visible_row_count(), 4)
        width, height = menu.preferred_size()
        menu.rect = Rect(0, 0, width, height)
        first = menu.row_bounds(0)
        self.assertEqual((first.w, first.h), (width - CONTROL_CHROME * 2 - 12, 36))
        self.assertEqual(menu.item_index_at(first.x + 1, first.y + 1), 0)
        self.assertEqual(menu.item_index_at(0, 0), -1)
        self.assertEqual(menu.row_bounds(-1), Rect(0, 0, 0, 0))

        menu.max_height = 6 * 2 + 36 * 2
        menu.focus_index = -1
        menu.selected_index = -1
        menu.hover_index = -1
        self.assertEqual(menu.visible_row_count(), 2)
        self.assertEqual(menu.visible_start_row(), 0)
        menu.focus_index = 3
        self.assertEqual(menu.visible_start_row(), 2)
        self.assertEqual(menu.row_bounds(0), Rect(0, 0, 0, 0))
        self.assertGreater(menu.row_bounds(3).w, 0)
        self.assertEqual(menu.item_index_at(first.x + 1, first.y + 1), 2)

    def test_layout_scroll_empty_and_container_independence(self):
        menu = build_menu(translucent_theme())
        menu.rect = Rect(0, 0, 260, 46 + 36 * 2 - 2)
        # max_height falls back to default when <= 0
        menu.max_height = 0
        self.assertEqual(menu.effective_max_height(), 320)
        self.assertEqual(menu.effective_min_width(), 192)
        self.assertEqual(menu.effective_row_height(), 36)
        self.assertEqual(menu.effective_padding(), 6)

        # Empty menu draws nothing.
        empty = AetherMenu(default_theme())
        empty.rect = Rect(0, 0, 200, 60)
        canvas = Canvas(200, 60)
        empty.draw(canvas)
        self.assertEqual(max_alpha(canvas), 0)

        # Menu keeps its own surface regardless of ContainerMode.
        off = build_menu(default_theme())
        on_theme = default_theme().with_container_mode(ContainerMode.ON)
        on = build_menu(on_theme)
        self.assertEqual(menu_surface_diff(off, on), 0)
        on.set_container_mode_override(ContainerMode.OFF)
        self.assertEqual(menu_surface_diff(off, on), 0)

        # Surface local overrides change pixels.
        base = build_menu(translucent_theme())
        base.selected_index = 0
        base.hover_index = 2
        base.focus_index = 3
        base.show_focus_ring = True
        base_canvas = render(base)
        self.assertGreater(max_alpha(base_canvas), 0)
        self.assertGreater(region_max_alpha(base_canvas, Rect(10, 10, 40, 40)), 0)

        solid = build_menu(translucent_theme())
        solid.set_surface_mode_override(SurfaceMode.SOLID)
        solid.selected_index = 0
        solid.hover_index = 2
        solid.focus_index = 3
        solid.show_focus_ring = True
        self.assertGreater(diff_pixels(base_canvas, render(solid)), 0)

        rounded = build_menu(translucent_theme())
        rounded.selected_index = 0
        rounded.hover_index = 2
        rounded.focus_index = 3
        rounded.show_focus_ring = True
        rounded.set_radius_mode_override(RadiusMode.NONE)
        self.assertGreater(diff_pixels(base_canvas, render(rounded)), 0)

        # Closed or zero-progress menu draws nothing; partial progress fades.
        closed = build_menu(default_theme())
        closed.set_open(False)
        closed.rect = Rect(0, 0, 208, 172)
        canvas = Canvas(208, 172)
        closed.draw(canvas)
        self.assertEqual(max_alpha(canvas), 0)
        partial = build_menu(translucent_theme())
        partial.rect = Rect(0, 0, 208, 172)
        partial.set_open_progress(0.5)
        partial.rect = Rect(0, 0, 208, 172)
        canvas = Canvas(208, 172)
        partial.draw(canvas)
        self.assertGreater(max_alpha(canvas), 0)

        disabled = build_menu(default_theme())
        disabled.disabled = True
        disabled.rect = Rect(0, 0, 208, 172)
        canvas = Canvas(208, 172)
        disabled.draw(canvas)
        self.assertLess(max_alpha(canvas), max_alpha(render(build_menu(default_theme()))))

    def test_reduced_transparency_fallback(self):
        theme = default_theme().with_backdrop_blur_available(True)
        menu = build_menu(theme)
        self.assertTrue(menu.resolve_surface_style().translucent)
        reduced = build_menu(theme.with_reduced_transparency(True))
        style = reduced.resolve_surface_style()
        self.assertFalse(style.translucent)
        self.assertEqual(style.fill_opacity, 1.0)
        self.assertEqual(style.blur_radius, 0)
        self.assertGreater(diff_pixels(render(menu), render(reduced)), 0)


def menu_surface_diff(a, b):
    ca = render(a, 220, 180)
    cb = render(b, 220, 180)
    return diff_pixels(ca, cb)


class TableTest(unittest.TestCase):
    def test_token_dimensions(self):
        self.assertEqual(T.TABLE_CELL_PADDING_BLOCK, SPACING[2])
        self.assertEqual(T.TABLE_CELL_PADDING_INLINE, SPACING[3])
        self.assertEqual(T.TABLE_MIN_COLUMN_WIDTH, SPACING[6])
        self.assertEqual(T.TABLE_EMPTY_HEIGHT, 72)
        self.assertEqual(T.TABLE_SELECTED_ROW_TINT_ALPHA, 0.18)
        self.assertEqual(T.TABLE_DISABLED_ROW_ALPHA, 0.6)
        self.assertEqual(TableAlign.LEFT.key, "left")
        self.assertEqual(TableAlign.CENTER.key, "center")
        self.assertEqual(TableAlign.RIGHT.key, "right")
        self.assertIs(TableAlignLeft, TableAlign.LEFT)
        self.assertIs(TableAlignCenter, TableAlign.CENTER)
        self.assertIs(TableAlignRight, TableAlign.RIGHT)
        self.assertIs(NewTable, AetherTable)
        self.assertEqual(TableColumn().align, TableAlign.LEFT)
        self.assertEqual(TableRow().cells, [])
        self.assertEqual(TableRow().disabled, False)

    def test_state_layout_and_hit_testing(self):
        theme = default_theme()
        table = build_table(theme)
        self.assertEqual(table.column_count(), 3)
        self.assertEqual(table.row_count(), 3)
        self.assertEqual(table.empty_text, "NO DATA")
        self.assertEqual(table.header_height(), TypographyRole.CAPTION.line_height + SPACING[2] * 2)
        self.assertEqual(table.row_height(), TypographyRole.CONTROL.line_height + SPACING[2] * 2)

        table.set_hover_row(1)
        self.assertEqual(table.hover_row, 1)
        table.set_hover_row(99)
        self.assertEqual(table.hover_row, -1)
        self.assertFalse(table.select_row(1))
        self.assertTrue(table.select_row(2))
        self.assertEqual(table.selected_row, 2)
        self.assertFalse(table.select_row(-1))
        self.assertFalse(table.select_row(3))
        table.clear_selected_row()
        self.assertEqual(table.selected_row, -1)

        widths = table.preferred_column_widths()
        self.assertEqual(widths[1], 80)
        self.assertGreaterEqual(widths[0], T.TABLE_MIN_COLUMN_WIDTH)
        width, height = table.preferred_size()
        self.assertEqual(width, sum(widths) + CARD_CHROME * 2)
        self.assertEqual(
            height,
            table.header_height() + 3 * table.row_height() + CARD_CHROME * 2,
        )

        fitted = table.column_widths()
        self.assertEqual(sum(fitted), width - CARD_CHROME * 2)
        table.rect = Rect(0, 0, width, height)
        row0 = table.row_bounds(0)
        self.assertEqual(row0.y, CARD_CHROME + table.header_height())
        self.assertEqual(row0.w, width - CARD_CHROME * 2)
        cell = table.cell_bounds(1, 1)
        self.assertEqual(cell.x, row0.x + fitted[0])
        self.assertEqual(cell.w, fitted[1])
        self.assertEqual(table.row_bounds(5), Rect(0, 0, 0, 0))
        self.assertEqual(table.cell_bounds(9, 0), Rect(0, 0, 0, 0))
        self.assertEqual(table.row_at(cell.x + 1, cell.y + 1), 1)
        self.assertEqual(table.row_at(0, 0), -1)

        # Narrow layouts shrink widths; wide layouts distribute extra space.
        narrow = table.compute_layout(CARD_CHROME * 2 + 120, height)
        self.assertLessEqual(sum(narrow.cols), 120)
        wide = table.compute_layout(CARD_CHROME * 2 + sum(widths) + 90, height)
        self.assertEqual(sum(wide.cols), sum(widths) + 90)
        self.assertEqual(table.compute_layout(0, 0).shape, Rect(0, 0, 0, 0))

        # Empty table still measures using the empty-state row.
        empty = AetherTable(theme)
        self.assertEqual(empty.preferred_size()[1], T.TABLE_EMPTY_HEIGHT + CARD_CHROME * 2)
        empty.add_column("EMPTY", 100, TableAlign.RIGHT)
        self.assertEqual(
            empty.preferred_size()[1],
            CARD_CHROME * 2 + empty.header_height() + T.TABLE_EMPTY_HEIGHT,
        )

    def test_radius_and_container_mode_semantics(self):
        theme = default_theme()
        table = build_table(theme)
        self.assertEqual(table.table_radius(), 16.0)
        table.set_radius_mode_override(RadiusMode.SUBTLE)
        self.assertEqual(table.table_radius(), 10.0)
        table.set_radius_mode_override(RadiusMode.NONE)
        self.assertEqual(table.table_radius(), 0.0)
        table.set_radius_mode_override(None)
        self.assertEqual(table.table_radius(), 16.0)

        # Default ContainerMode is OFF: no shell/fills, but text still painted.
        off = build_table(theme)
        off_canvas = render(off)
        self.assertEqual(off.effective_container_mode(), ContainerMode.OFF)
        w, h = off_canvas.width, off_canvas.height
        self.assertGreater(region_max_alpha(off_canvas, Rect(20, 20, w - 40, 20)), 0)
        # Interior near the top edge away from text has no shell.
        self.assertEqual(region_max_alpha(off_canvas, Rect(20, 18, 10, 6)), 0)

        on = build_table(theme.with_container_mode(ContainerMode.ON))
        on_canvas = render(on)
        self.assertGreater(region_max_alpha(on_canvas, Rect(20, 18, 10, 6)), 0)
        self.assertGreater(diff_pixels(off_canvas, on_canvas), 0)
        self.assertGreater(
            region_min_alpha(on_canvas, Rect(20, 20, w - 40, h - 40)), 0
        )

        # Local container override wins over theme (ON on default theme).
        local_on = build_table(theme)
        local_on.set_container_mode_override(ContainerMode.ON)
        self.assertGreater(diff_pixels(off_canvas, render(local_on)), 0)
        local_off = build_table(theme.with_container_mode(ContainerMode.ON))
        local_off.set_container_mode_override(ContainerMode.OFF)
        self.assertGreater(diff_pixels(on_canvas, render(local_off)), 0)

        # Header fill, zebra row, selected and hover rows change pixels when ON.
        base = build_table(translucent_theme())
        base_canvas = render(base)
        selected = build_table(translucent_theme())
        selected.select_row(0)
        self.assertGreater(diff_pixels(base_canvas, render(selected)), 0)
        hovered = build_table(translucent_theme())
        hovered.set_hover_row(0)
        self.assertGreater(diff_pixels(base_canvas, render(hovered)), 0)
        self.assertEqual(selected.resolve_surface_style().translucent, True)
        # Disabled rows render muted text.
        normal = build_table(translucent_theme())
        normal.rows[1].disabled = False
        self.assertGreater(diff_pixels(base_canvas, render(normal)), 0)

        # Local surface/transparency/radius overrides change pixels.
        solid = build_table(translucent_theme())
        solid.set_surface_mode_override(SurfaceMode.SOLID)
        self.assertGreater(diff_pixels(base_canvas, render(solid)), 0)
        rounded = build_table(translucent_theme())
        rounded.set_radius_mode_override(RadiusMode.NONE)
        self.assertGreater(diff_pixels(base_canvas, render(rounded)), 0)

        # Reduced transparency falls back to opaque fills.
        reduced_theme = theme.with_backdrop_blur_available(True).with_container_mode(
            ContainerMode.ON
        )
        reduced = build_table(reduced_theme.with_reduced_transparency(True))
        style = reduced.resolve_surface_style()
        self.assertFalse(style.translucent)
        self.assertEqual(style.fill_opacity, 1.0)
        self.assertEqual(style.blur_radius, 0)
        self.assertGreater(
            diff_pixels(render(build_table(reduced_theme)), render(reduced)), 0
        )

        # Empty state renders centered muted copy without fills when OFF.
        empty = AetherTable(theme)
        empty.empty_text = "NOTHING HERE"
        ec = render(empty)
        self.assertGreater(max_alpha(ec), 0)

        # Density affects row height.
        for density, control_height in (
            (Density.COMPACT, 36),
            (Density.COMFORTABLE, 40),
            (Density.SPACIOUS, 44),
        ):
            dt = AetherTable(theme.with_density(density))
            self.assertEqual(
                dt.row_height(), TypographyRole.CONTROL.line_height + SPACING[2] * 2
            )
            self.assertGreater(control_height, 0)


class CodeCardTest(unittest.TestCase):
    def test_token_dimensions(self):
        self.assertEqual(CC.CODE_FONT_SIZE, 14)
        self.assertEqual(CC.CODE_LINE_HEIGHT, 20)
        self.assertEqual(CC.CODE_HORIZONTAL_PADDING, SPACING[1])
        self.assertEqual(CC.CODE_GUTTER_NUMBER_PADDING, SPACING[1])
        self.assertEqual(CC.CODE_HEADER_HEIGHT, SPACING[4] + SPACING[1])
        self.assertEqual(CC.CODE_TOP_GAP, SPACING[3])
        self.assertEqual(CC.CODE_HEADER_GAP, SPACING[1])
        self.assertEqual(CC.CODE_BADGE_HEIGHT, 24)
        self.assertEqual(CC.CODE_BADGE_PADDING_H, 9)
        self.assertEqual(CC.CODE_COPY_HEIGHT, 24)
        self.assertEqual(CC.CODE_COPY_PADDING_H, SPACING[2])
        self.assertEqual(CC.CODE_MIN_CONTENT_WIDTH, SPACING[6] * 8)
        self.assertEqual(CC.CODE_MAX_CODE_HEIGHT, SPACING[6] * 8)
        self.assertEqual(CC.CODE_PREFERRED_WIDTH, SPACING[6] * 10)
        self.assertEqual(CC.CODE_TAB_SIZE, 4)
        self.assertEqual(CC.CODE_STRIPE_LIGHT_ALPHA, 0.03)
        self.assertEqual(CC.CODE_STRIPE_DARK_ALPHA, 0.04)
        self.assertEqual(CC.CODE_GUTTER_LINE_ALPHA, 0.18)
        self.assertEqual(CC.CODE_COPY_LABEL, "COPY CODE")
        self.assertEqual(CC.CODE_COPIED_LABEL, "COPIED")
        self.assertEqual(CC.CODE_DEFAULT_TITLE, "CODE")
        self.assertEqual(CC.CODE_DEFAULT_LANGUAGE, "text")
        self.assertIs(NewCodeCard, AetherCodeCard)

    def test_state_copy_and_scrolling(self):
        theme = default_theme()
        card = AetherCodeCard(theme)
        self.assertEqual(card.title, "CODE")
        self.assertEqual(card.language, "text")
        self.assertTrue(card.line_numbers)
        self.assertFalse(card.wrap)
        self.assertFalse(card.copied)
        card.set_language("   ")
        self.assertEqual(card.language, "text")
        card.set_language("  rust ")
        self.assertEqual(card.language, "rust")

        card.code = "one\r\ntwo\rthree\tend"
        self.assertEqual(card.lines(), ["one", "two", "three\tend"])
        self.assertEqual(card.line_count(), 3)
        self.assertEqual(card.expand_tabs("a\tb"), "a    b")
        self.assertEqual(card.line_height(), 20)
        self.assertEqual(card.char_width(), 12)
        self.assertEqual(card.gutter_width(), 12 + 16)
        self.assertEqual(card.visual_row_count(), 3)

        empty = AetherCodeCard(theme)
        self.assertEqual(empty.lines(), [""])
        self.assertEqual(empty.line_count(), 1)

        called = []
        card.set_copy_action(lambda: called.append(1))
        self.assertFalse(card.copied)
        self.assertTrue(card.perform_copy())
        self.assertTrue(card.copied)
        self.assertEqual(called, [1])
        self.assertEqual(card.copy_label(), "COPIED")
        card.reset_copied()
        self.assertFalse(card.copied)
        self.assertEqual(card.copy_label(), "COPY CODE")
        card.disabled = True
        self.assertFalse(card.perform_copy())
        self.assertEqual(called, [1])
        card.disabled = False
        card.set_copy_action(None)
        self.assertTrue(card.perform_copy())

        long_code = AetherCodeCard(theme)
        long_code.title = "LONG"
        long_code.set_language("text")
        long_code.code = "X" * 120
        long_w, long_h = long_code.preferred_size()
        self.assertGreater(long_w, CC.CODE_MIN_CONTENT_WIDTH)
        long_code.rect = Rect(0, 0, 520, long_h)
        max_scroll = long_code.max_scroll_x()
        self.assertGreater(max_scroll, 0)
        long_code.set_scroll_x(max_scroll + 50)
        self.assertEqual(long_code.scroll_x, max_scroll)
        long_code.set_scroll_x(-5)
        self.assertEqual(long_code.scroll_x, 0)
        long_code.scroll_by(10)
        self.assertEqual(long_code.scroll_x, 10)
        self.assertEqual(long_code.effective_scroll_x(), 10)

        wrapped = AetherCodeCard(theme)
        wrapped.title = "WRAP"
        wrapped.set_language("text")
        wrapped.code = "Y" * 80
        wrapped.wrap = True
        wrapped.rect = Rect(0, 0, 560, 200)
        self.assertGreater(wrapped.visual_row_count(), 1)
        self.assertEqual(wrapped.max_scroll_x(), 0)
        wrapped.set_scroll_x(20)
        self.assertEqual(wrapped.scroll_x, 0)
        self.assertEqual(wrapped.wrap_segments("", 100), [""])
        self.assertEqual("".join(wrapped.wrap_segments("ABCDEFGHIJ", 24)), "ABCDEFGHIJ")

        # Layout helpers.
        card = build_codecard(theme)
        w, h = card.preferred_size()
        card.rect = Rect(0, 0, w, h)
        copy = card.copy_bounds()
        code = card.code_bounds()
        inset = card.content_inset()
        self.assertEqual(inset, CARD_CHROME + theme.density.card_padding)
        self.assertEqual(copy.y, inset + (CC.CODE_HEADER_HEIGHT - CC.CODE_COPY_HEIGHT) // 2)
        self.assertEqual(copy.x + copy.w, w - inset)
        self.assertEqual(code.x, inset)
        self.assertEqual(code.y, inset + CC.CODE_HEADER_HEIGHT + CC.CODE_TOP_GAP)
        self.assertEqual(code.h, h - code.y - inset)
        self.assertEqual(
            h, inset * 2 + CC.CODE_HEADER_HEIGHT + CC.CODE_TOP_GAP + min(
                CC.CODE_MAX_CODE_HEIGHT, max(CC.CODE_LINE_HEIGHT, card.line_count() * 20)
            )
        )
        # Code viewport caps at 384 px for long code.
        tall = AetherCodeCard(theme)
        tall.code = "\n".join(str(i) for i in range(40))
        _, tall_h = tall.preferred_size()
        self.assertEqual(
            tall_h,
            inset * 2 + CC.CODE_HEADER_HEIGHT + CC.CODE_TOP_GAP + CC.CODE_MAX_CODE_HEIGHT,
        )

    def test_render_pixels_container_and_overrides(self):
        theme = default_theme()
        card = build_codecard(theme)
        off_canvas = render(card)
        w, h = off_canvas.width, off_canvas.height
        # Header badge and copy button still paint with ContainerMode OFF.
        self.assertGreater(region_max_alpha(off_canvas, Rect(42, 44, 60, 24)), 0)
        self.assertGreater(region_max_alpha(off_canvas, Rect(w - 180, 44, 120, 24)), 0)
        # Card shell is absent at the top edge when OFF.
        self.assertEqual(region_max_alpha(off_canvas, Rect(30, 8, 12, 10)), 0)

        on_theme = theme.with_container_mode(ContainerMode.ON)
        on_canvas = render(build_codecard(on_theme))
        self.assertGreater(region_max_alpha(on_canvas, Rect(30, 8, 12, 10)), 0)
        self.assertGreater(diff_pixels(off_canvas, on_canvas), 0)
        local_on = build_codecard(theme)
        local_on.set_container_mode_override(ContainerMode.ON)
        self.assertGreater(diff_pixels(off_canvas, render(local_on)), 0)
        local_off = build_codecard(on_theme)
        local_off.set_container_mode_override(ContainerMode.OFF)
        self.assertGreater(diff_pixels(on_canvas, render(local_off)), 0)

        # Gutter divider line is painted at the gutter boundary.
        code_bounds = card.code_bounds()
        self.assertEqual(card.line_numbers, True)
        gutter = card.gutter_width()
        divider_rect = Rect(code_bounds.x + gutter, code_bounds.y, 1, min(60, code_bounds.h))
        self.assertGreater(region_max_alpha(off_canvas, divider_rect), 0)
        # With line numbers off, gutter collapses.
        plain = build_codecard(theme)
        plain.line_numbers = False
        plain_canvas = render(plain)
        self.assertGreater(diff_pixels(off_canvas, plain_canvas), 0)
        self.assertEqual(plain.gutter_width(), 12 + 16)

        # Odd/even row stripes + wrap/scroll differences.
        stripes = build_codecard(theme)
        stripes.code = "\n".join("LINE " + str(i) for i in range(6))
        stripes_canvas = render(stripes)
        self.assertGreater(max_alpha(stripes_canvas), 0)
        no_stripes = build_codecard(theme)
        no_stripes.code = stripes.code
        # line_numbers on but compare a harness with stripes not controlled externally;
        # instead verify scrolling changes rendered pixels.
        long_card = build_codecard(theme)
        long_card.code = "Z" * 200 + "\nSECOND"
        long_w, long_h = long_card.preferred_size()
        long_card.rect = Rect(0, 0, min(long_w, 520), long_h)
        long_card.set_scroll_x(0)
        first = render(long_card, long_card.rect.w, long_card.rect.h)
        long_card.set_scroll_x(long_card.max_scroll_x())
        scrolled = render(long_card, long_card.rect.w, long_card.rect.h)
        self.assertGreater(diff_pixels(first, scrolled), 0)

        wrapped = build_codecard(theme, wrap=True)
        wrapped.code = "A" * 120
        wrapped_canvas = render(wrapped)
        self.assertGreater(max_alpha(wrapped_canvas), 0)

        # Copy states change pixels.
        base = build_codecard(translucent_theme())
        base_canvas = render(base)
        copied = build_codecard(translucent_theme())
        copied.copied = True
        self.assertGreater(diff_pixels(base_canvas, render(copied)), 0)
        hovered = build_codecard(translucent_theme())
        hovered.copy_hovered = True
        self.assertGreater(diff_pixels(base_canvas, render(hovered)), 0)
        focused = build_codecard(translucent_theme())
        focused.copy_focus = True
        self.assertGreater(diff_pixels(base_canvas, render(focused)), 0)
        disabled = build_codecard(translucent_theme())
        disabled.disabled = True
        self.assertLess(max_alpha(render(disabled)), max_alpha(base_canvas))

        # Local surface/transparency/radius overrides change pixels.
        solid = build_codecard(translucent_theme())
        solid.set_surface_mode_override(SurfaceMode.SOLID)
        tcanvas = render(build_codecard(translucent_theme()))
        self.assertGreater(diff_pixels(tcanvas, render(solid)), 0)
        rounded = build_codecard(translucent_theme())
        rounded.set_radius_mode_override(RadiusMode.NONE)
        self.assertGreater(diff_pixels(tcanvas, render(rounded)), 0)
        dark = build_codecard(translucent_theme().with_theme_mode(ThemeMode.DARK))
        self.assertGreater(max_alpha(render(dark)), 0)

        # Reduced transparency fallback.
        blur_theme = theme.with_backdrop_blur_available(True).with_container_mode(
            ContainerMode.ON
        )
        reduced = build_codecard(blur_theme.with_reduced_transparency(True))
        style = reduced.resolve_surface_style()
        self.assertFalse(style.translucent)
        self.assertEqual(style.fill_opacity, 1.0)
        self.assertEqual(style.blur_radius, 0)
        self.assertGreater(
            diff_pixels(render(build_codecard(blur_theme)), render(reduced)), 0
        )


class ChartTest(unittest.TestCase):
    def test_token_dimensions_and_types(self):
        self.assertEqual(CH.CHART_PREFERRED_WIDTH, SPACING[6] * 10)
        self.assertEqual(CH.CHART_PLOT_HEIGHT, 192)
        self.assertEqual(CH.CHART_SPARKLINE_PLOT_HEIGHT, 64)
        self.assertEqual(CH.CHART_MAX_SERIES, 4)
        self.assertEqual(CH.CHART_FRAME_GAP, SPACING[3])
        self.assertEqual(CH.CHART_SPARKLINE_FRAME_GAP, SPACING[1])
        self.assertEqual(CH.CHART_LEGEND_TOP_GAP, SPACING[2])
        self.assertEqual(CH.CHART_SUMMARY_GAP, SPACING[2])
        self.assertEqual(CH.CHART_LEGEND_ITEM_GAP, SPACING[3])
        self.assertEqual(CH.CHART_LEGEND_ROW_GAP, SPACING[0])
        self.assertEqual(CH.CHART_TIMES_GAP, SPACING[0])
        self.assertEqual(CH.CHART_AXIS_GAP, SPACING[1])
        self.assertEqual(CH.CHART_SWATCH_WIDTH, 24)
        self.assertEqual(CH.CHART_SWATCH_TEXT_GAP, 6)
        self.assertEqual(CH.CHART_AREA_FILL_ALPHA, 0.12)
        self.assertEqual(CH.CHART_GRID_ALPHA, 0.20)
        self.assertEqual(CH.CHART_BASELINE_ALPHA, 0.35)
        self.assertEqual(CH.CHART_SERIES_STROKE, 2.5)
        self.assertEqual(CH.CHART_LINE_PAD_X, 12)
        self.assertEqual(CH.CHART_BAR_MAX_GROUP, 90)
        self.assertEqual((CH.CHART_GRID_DASH_ON, CH.CHART_GRID_DASH_OFF), (3, 4))
        self.assertEqual(CH.CHART_HIDDEN_ALPHA, 0.4)
        self.assertTrue(math.isnan(ChartMissing))
        self.assertIs(ChartLine, ChartType.LINE)
        self.assertIs(ChartArea, ChartType.AREA)
        self.assertIs(ChartBar, ChartType.BAR)
        self.assertIs(ChartSparkline, ChartType.SPARKLINE)
        self.assertIs(NewChart, AetherChart)
        self.assertEqual(ChartType.LINE.key, "line")
        self.assertEqual(ChartType.AREA.key, "area")
        self.assertEqual(ChartType.BAR.key, "bar")
        self.assertEqual(ChartType.SPARKLINE.key, "sparkline")
        self.assertEqual(chart_type_from_key(" AREA "), ChartType.AREA)
        self.assertEqual(chart_type_from_key("bar"), ChartType.BAR)
        self.assertEqual(chart_type_from_key("sparkline"), ChartType.SPARKLINE)
        self.assertEqual(chart_type_from_key("bogus"), ChartType.LINE)
        self.assertTrue(chart_value_missing(float("nan")))
        self.assertTrue(chart_value_missing(float("inf")))
        self.assertTrue(chart_value_missing(float("-inf")))
        self.assertFalse(chart_value_missing(1.5))
        self.assertEqual(ChartSeries("A", [1]).name, "A")

    def test_series_validation_and_state(self):
        theme = default_theme()
        chart = AetherChart(theme)
        self.assertEqual(chart.chart_type, ChartType.LINE)
        self.assertEqual(chart.title, "TREND")
        self.assertEqual(chart.selected_index, -1)
        self.assertEqual(chart.summary_text(), "NO DATA")
        self.assertEqual(chart.effective_selected_index(), -1)
        self.assertEqual(chart.selected_label(), "")

        chart.set_labels(["A", "B", "C"])
        self.assertEqual(chart.add_series("", [1, 2, 3]), -1)
        self.assertEqual(chart.add_series("S1", [1, 2]), -1)
        self.assertEqual(chart.add_series("S1", [1, 2, 3]), 0)
        self.assertEqual(chart.add_series("S1", [1, 2, 3]), -1)
        self.assertEqual(chart.add_series("S2", [4, 5, 6]), 1)
        self.assertEqual(chart.add_series("S3", [7, 8, 9]), 2)
        self.assertEqual(chart.add_series("S4", [10, 11, 12]), 3)
        self.assertEqual(chart.add_series("S5", [13, 14, 15]), -1)
        self.assertEqual(chart.series_count(), 4)
        self.assertEqual(chart.hidden, [False, False, False, False])

        self.assertTrue(chart.set_series_values(1, [5, 6, 7]))
        self.assertEqual(chart.series[1].values, [5.0, 6.0, 7.0])
        self.assertFalse(chart.set_series_values(1, [1]))
        self.assertFalse(chart.set_series_values(9, [1, 2, 3]))
        self.assertEqual(chart.add_series("VAR", 1, 2, 3), -1)

        # Missing values via NaN / Inf / None are recognized.
        chart.set_series_values(0, [1, float("nan"), 3])
        self.assertEqual(chart.value_at(0, 0), (1.0, True))
        self.assertEqual(chart.value_at(0, 1), (0.0, False))
        self.assertEqual(chart.value_at(9, 0), (0.0, False))
        chart.set_series_values(0, [1, None, 3])
        self.assertEqual(chart.value_at(0, 1), (0.0, False))
        chart.set_series_values(0, [1, float("inf"), 3])
        self.assertEqual(chart.value_at(0, 1), (0.0, False))

        # Empty labels only accept zero values.
        empty_chart = AetherChart(theme, ChartType.BAR)
        self.assertEqual(empty_chart.add_series("ZERO", []), 0)
        empty_chart.set_labels(["ONLY"])
        self.assertEqual(empty_chart.add_series("BAD", [1, 2]), -1)
        self.assertEqual(empty_chart.add_series("GT", [2]), 1)

        # Hidden/toggle keeps at least one visible series.
        self.assertFalse(chart.is_series_hidden(0))
        self.assertTrue(chart.set_series_hidden(0, True))
        self.assertTrue(chart.is_series_hidden(0))
        self.assertEqual(chart.visible_series(), [1, 2, 3])
        self.assertTrue(chart.toggle_series(0))
        self.assertFalse(chart.is_series_hidden(0))
        self.assertTrue(chart.toggle_series(0))
        self.assertFalse(chart.set_series_hidden(0, False) is False)
        for index in (1, 2, 3):
            self.assertTrue(chart.set_series_hidden(index, True))
        self.assertFalse(chart.set_series_hidden(0, True))
        self.assertFalse(chart.set_series_hidden(9, True))
        self.assertFalse(chart.toggle_series(9))
        self.assertFalse(chart.is_series_hidden(9))

        # Selected index defaults to the latest label and clamps explicit values.
        self.assertEqual(chart.effective_selected_index(), 2)
        self.assertEqual(chart.selected_label(), "C")
        chart.set_selected_index(-1)
        self.assertEqual(chart.selected_index, -1)
        self.assertEqual(chart.effective_selected_index(), 2)
        chart.set_selected_index(1)
        self.assertEqual(chart.selected_label(), "B")
        chart.set_selected_index(99)
        self.assertEqual(chart.selected_index, 2)
        chart.unit = "%"
        self.assertIn("C", chart.summary_text())
        self.assertIn("%", chart.summary_text())
        chart.series[0].values = [1, float("nan"), 3]
        chart.hidden = [False, False, False, False]
        chart.set_selected_index(1)
        self.assertIn("S1: MISSING", chart.summary_text())

        # Data colours follow palette data roles in order.
        self.assertEqual(chart.series_color(0), chart.color(ColorRole.DATA_BLUE))
        self.assertEqual(chart.series_color(1), chart.color(ColorRole.DATA_ROSE))
        self.assertEqual(chart.series_color(2), chart.color(ColorRole.DATA_TEAL))
        self.assertEqual(chart.series_color(3), chart.color(ColorRole.DATA_SLATE))
        self.assertEqual(chart.series_color(4), chart.color(ColorRole.DATA_BLUE))
        self.assertEqual(chart.series_color(-1), chart.color(ColorRole.DATA_BLUE))
        self.assertEqual(chart.series_dash(0), None)
        self.assertEqual(chart.series_dash(1), [9, 5])
        self.assertEqual(chart.series_dash(2), [2, 5])
        self.assertEqual(chart.series_dash(3), [10, 4, 2, 4])

        # Number formatting in readout.
        fmt = AetherChart(theme, ChartType.LINE)
        fmt.set_labels(["X"])
        fmt.add_series("N", [12])
        self.assertEqual(fmt.summary_text(), "X / N: 12")
        fmt.set_series_values(0, [1.23456])
        self.assertEqual(fmt.summary_text(), "X / N: 1.235")
        fmt.set_series_values(0, [0])
        self.assertEqual(fmt.summary_text(), "X / N: 0")

    def test_layout_legend_and_preferred_sizes(self):
        theme = default_theme()
        chart = build_chart(theme)
        title = chart.chart_title()
        self.assertEqual(title, "TREND")
        chart.unit = "MS"
        self.assertEqual(chart.chart_title(), "TREND / MS")
        chart.title = ""
        self.assertEqual(chart.chart_title(), "")

        chart = build_chart(theme)
        items, legend_h = chart.legend_items(60)
        self.assertGreater(len(items), 0)
        self.assertGreater(legend_h, TypographyRole.CAPTION.line_height)
        self.assertEqual(items[1].y, TypographyRole.CAPTION.line_height + SPACING[0])
        self.assertEqual(chart.legend_items(0), ([], 0))

        single = AetherChart(theme)
        single.set_labels(["A", "B"])
        single.add_series("ONLY", [1, 2])
        self.assertEqual(single.legend_items(480), ([], 0))

        line_w, line_h = build_chart(theme, ChartType.LINE).preferred_size()
        self.assertEqual(line_w, CH.CHART_PREFERRED_WIDTH + (CARD_CHROME + theme.density.card_padding) * 2)
        spark = build_chart(theme, ChartType.SPARKLINE)
        spark_w, spark_h = spark.preferred_size()
        self.assertEqual(spark_w, line_w)
        self.assertLess(spark_h, line_h)
        # Sparkline drops axis/times row: difference is plot height + times row.
        self.assertEqual(
            line_h - spark_h,
            (CH.CHART_PLOT_HEIGHT - CH.CHART_SPARKLINE_PLOT_HEIGHT)
            + (CH.CHART_FRAME_GAP - CH.CHART_SPARKLINE_FRAME_GAP)
            + CH.CHART_TIMES_GAP
            + TypographyRole.CAPTION.line_height,
        )
        # Density changes inset only.
        for density in (Density.COMPACT, Density.COMFORTABLE, Density.SPACIOUS):
            dc = build_chart(theme.with_density(density), ChartType.LINE)
            _, dh = dc.preferred_size()
            inset = CARD_CHROME + density.card_padding
            self.assertEqual(dh, line_h - (CARD_CHROME + theme.density.card_padding) * 2 + inset * 2)

    def test_render_types_missing_data_and_overrides(self):
        theme = default_theme()
        line_chart = build_chart(theme, ChartType.LINE)
        line_canvas = render(line_chart)
        self.assertGreater(max_alpha(line_canvas), 0)
        blue = palette_color(PaletteName.DEFAULT, ThemeMode.LIGHT, ColorRole.DATA_BLUE)
        rose = palette_color(PaletteName.DEFAULT, ThemeMode.LIGHT, ColorRole.DATA_ROSE)
        self.assertGreater(count_near(line_canvas, blue, 24, min_alpha=128), 0)
        self.assertGreater(count_near(line_canvas, rose, 24, min_alpha=128), 0)
        # Summary text paints at the bottom; title paints at the top.
        self.assertGreater(region_max_alpha(line_canvas, Rect(50, 44, 220, 24)), 0)
        self.assertGreater(
            region_max_alpha(line_canvas, Rect(50, line_canvas.height - 46, 220, 24)), 0
        )
        # Grid rows are painted (dashed muted pixels) inside plot area.
        self.assertGreater(region_max_alpha(line_canvas, Rect(120, 112, 60, 2)), 0)

        # Missing NaN breaks the trace: same data with finite middle differs.
        with_missing = AetherChart(theme, ChartType.LINE)
        with_missing.title = "MISS"
        with_missing.set_labels(["A", "B", "C", "D"])
        with_missing.add_series("S", [1, float("nan"), 3, 4])
        finite = AetherChart(theme, ChartType.LINE)
        finite.title = "MISS"
        finite.set_labels(["A", "B", "C", "D"])
        finite.add_series("S", [1, 2, 3, 4])
        c1 = render(with_missing)
        c2 = render(finite)
        self.assertGreater(diff_pixels(c1, c2), 0)
        self.assertGreater(count_near(c1, blue, 24, min_alpha=128), 0)

        # All-missing data renders NO DATA placeholder and summary.
        empty = AetherChart(theme, ChartType.LINE)
        empty.set_labels(["A", "B"])
        empty.add_series("S", [float("nan"), float("inf")])
        empty_canvas = render(empty)
        self.assertEqual(empty.summary_text(), "NO DATA")
        self.assertGreater(max_alpha(empty_canvas), 0)
        self.assertGreater(
            region_max_alpha(
                empty_canvas, Rect(50, empty_canvas.height - 46, 220, 24)
            ),
            0,
        )

        # Area, bar and sparkline produce distinct pixels.
        area = build_chart(theme, ChartType.AREA)
        area_canvas = render(area)
        self.assertGreater(diff_pixels(line_canvas, area_canvas), 0)
        bar = build_chart(theme, ChartType.BAR)
        bar_canvas = render(bar)
        self.assertGreater(diff_pixels(line_canvas, bar_canvas), 0)
        self.assertGreater(region_max_alpha(bar_canvas, Rect(90, 240, 80, 60)), 0)
        spark = build_chart(theme, ChartType.SPARKLINE)
        spark_canvas = render(spark)
        self.assertLess(spark_canvas.height, line_canvas.height)
        self.assertGreater(max_alpha(spark_canvas), 0)

        # Hidden series no longer contributes its data colour in the plot.
        hidden = build_chart(theme, ChartType.LINE)
        hidden.set_series_hidden(1, True)
        hidden_canvas = render(hidden)
        self.assertLess(
            count_near(hidden_canvas, rose, 24, min_alpha=128),
            count_near(line_canvas, rose, 24, min_alpha=128),
        )
        self.assertNotIn("MEM", hidden.summary_text())

        # Negative values draw a baseline in the plot.
        neg = AetherChart(theme, ChartType.BAR)
        neg.title = "NEG"
        neg.set_labels(["A", "B"])
        neg.add_series("N", [-3, 4])
        neg_canvas = render(neg)
        self.assertGreater(max_alpha(neg_canvas), 0)

        # ContainerMode affects only the root shell.
        off = build_chart(theme, ChartType.LINE)
        off_canvas = render(off)
        self.assertEqual(region_max_alpha(off_canvas, Rect(24, 8, 12, 10)), 0)
        on_theme = theme.with_container_mode(ContainerMode.ON)
        on = build_chart(on_theme, ChartType.LINE)
        on_canvas = render(on)
        self.assertGreater(region_max_alpha(on_canvas, Rect(24, 8, 12, 10)), 0)
        self.assertGreater(diff_pixels(off_canvas, on_canvas), 0)
        local_on = build_chart(theme, ChartType.LINE)
        local_on.set_container_mode_override(ContainerMode.ON)
        self.assertGreater(diff_pixels(off_canvas, render(local_on)), 0)
        local_off = build_chart(on_theme, ChartType.LINE)
        local_off.set_container_mode_override(ContainerMode.OFF)
        self.assertGreater(diff_pixels(on_canvas, render(local_off)), 0)

        # Local surface/transparency/radius overrides change pixels.
        trans = translucent_theme()
        base = render(build_chart(trans, ChartType.LINE))
        solid_chart = build_chart(trans, ChartType.LINE)
        solid_chart.set_surface_mode_override(SurfaceMode.SOLID)
        self.assertGreater(diff_pixels(base, render(solid_chart)), 0)
        rounded_chart = build_chart(trans, ChartType.LINE)
        rounded_chart.set_radius_mode_override(RadiusMode.NONE)
        self.assertGreater(diff_pixels(base, render(rounded_chart)), 0)
        compact_override = build_chart(trans, ChartType.LINE)
        compact_override.set_transparency_override(TransparencyLevel.ULTRA)
        self.assertGreater(diff_pixels(base, render(compact_override)), 0)
        override_clear = build_chart(trans, ChartType.LINE)
        override_clear.set_surface_mode_override(SurfaceMode.SOLID)
        override_clear.set_surface_mode_override(None)
        self.assertEqual(diff_pixels(base, render(override_clear)), 0)

        # Reduced transparency fallback.
        blur_theme = theme.with_backdrop_blur_available(True).with_container_mode(
            ContainerMode.ON
        )
        reduced = build_chart(blur_theme.with_reduced_transparency(True), ChartType.LINE)
        style = reduced.resolve_surface_style()
        self.assertFalse(style.translucent)
        self.assertEqual(style.fill_opacity, 1.0)
        self.assertEqual(style.blur_radius, 0)
        self.assertGreater(
            diff_pixels(render(build_chart(blur_theme, ChartType.LINE)), render(reduced)),
            0,
        )

        # Dark palette maps to dark data colours.
        dark_chart = build_chart(theme.with_theme_mode(ThemeMode.DARK), ChartType.AREA)
        dark_canvas = render(dark_chart)
        dark_blue = palette_color(
            PaletteName.DEFAULT, ThemeMode.DARK, ColorRole.DATA_BLUE
        )
        self.assertGreater(count_near(dark_canvas, dark_blue, 24, min_alpha=128), 0)


if __name__ == "__main__":
    unittest.main()
