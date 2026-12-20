# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Data table: AetherTable with columns, rows, hover/selection and empty state.

The root surface, header fill and row fills follow ContainerMode (OFF by default keeps
text and layout but draws no surface, header fill or row fill). Local surface /
transparency / radius / container overrides win over the theme. No solid border, grid
lines or inner shadow are drawn.
"""

from __future__ import annotations

from dataclasses import dataclass, field
from enum import IntEnum
from typing import Optional

from .color import with_alpha
from .components import Component
from .font import draw_text_centered, draw_text_left, fit_text_width, measure_text
from .render import (
    CARD_CHROME,
    Canvas,
    Rect,
    paint_glass_surface,
    paint_shadows,
    rounded_mask_coverage,
)
from .content import composite_masked_layer
from .surface import SurfaceStyle
from .theme import Theme
from .tokens import (
    RADIUS_LG,
    RADIUS_NONE,
    RADIUS_SUBTLE_PANEL,
    SPACING,
    ColorRole,
    ContainerMode,
    RadiusMode,
    ThemeMode,
    TransparencyLevel,
    TypographyRole,
    shadows,
)

# tokens.spacing[2] = 12: header/cell vertical padding.
TABLE_CELL_PADDING_BLOCK = SPACING[2]
# tokens.spacing[3] = 16: header/cell horizontal padding.
TABLE_CELL_PADDING_INLINE = SPACING[3]
# tokens.spacing[6] = 48: minimum auto column width.
TABLE_MIN_COLUMN_WIDTH = SPACING[6]
# Empty-state body height for a table with no rows.
TABLE_EMPTY_HEIGHT = 72
# Stronger primary tint than hover for the selected row.
TABLE_SELECTED_ROW_TINT_ALPHA = 0.18
# Disabled row text alpha.
TABLE_DISABLED_ROW_ALPHA = 0.6


class TableAlign(IntEnum):
    """Horizontal alignment inside a table column."""

    LEFT = 0
    CENTER = 1
    RIGHT = 2

    @property
    def key(self) -> str:
        return ("left", "center", "right")[int(self)]


TableAlignLeft = TableAlign.LEFT
TableAlignCenter = TableAlign.CENTER
TableAlignRight = TableAlign.RIGHT


@dataclass
class TableColumn:
    """One table column; width <= 0 fits the widest header/cell content."""

    title: str = ""
    width: int = 0
    align: TableAlign = TableAlign.LEFT


@dataclass
class TableRow:
    """One body row holding cell strings and an optional disabled state."""

    cells: list = field(default_factory=list)
    disabled: bool = False


@dataclass
class _TableLayout:
    shape: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    cols: list = field(default_factory=list)
    header: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    rows: list = field(default_factory=list)
    empty: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))


def _coerce_align(align) -> TableAlign:
    if isinstance(align, TableAlign):
        return align
    try:
        return TableAlign(int(align))
    except (TypeError, ValueError):
        return TableAlign.LEFT


class AetherTable(Component):
    """Frosted data table with header, zebra rows, hover/selection and empty state."""

    def __init__(self, theme: Optional[Theme] = None):
        super().__init__(theme)
        self.columns = []
        self.rows = []
        self.hover_row = -1
        self.selected_row = -1
        self.empty_text = "NO DATA"
        self.rect = Rect(0, 0, 0, 0)

    def add_column(
        self,
        title: str,
        width: int = 0,
        align: TableAlign = TableAlign.LEFT,
    ) -> int:
        self.columns.append(TableColumn(title, width, _coerce_align(align)))
        return len(self.columns) - 1

    def add_row(self, cells) -> int:
        if isinstance(cells, str):
            values = [cells]
        else:
            values = list(cells)
        self.rows.append(TableRow(values))
        return len(self.rows) - 1

    def add_row_with_disabled(self, disabled: bool, cells) -> int:
        if isinstance(cells, str):
            values = [cells]
        else:
            values = list(cells)
        self.rows.append(TableRow(values, bool(disabled)))
        return len(self.rows) - 1

    def column_count(self) -> int:
        return len(self.columns)

    def row_count(self) -> int:
        return len(self.rows)

    def set_hover_row(self, index: int) -> None:
        if 0 <= index < len(self.rows):
            self.hover_row = index
            return
        self.hover_row = -1

    def select_row(self, index: int) -> bool:
        if index < 0 or index >= len(self.rows) or self.rows[index].disabled:
            return False
        self.selected_row = index
        return True

    def clear_selected_row(self) -> None:
        self.selected_row = -1

    def header_height(self) -> int:
        return TypographyRole.CAPTION.line_height + TABLE_CELL_PADDING_BLOCK * 2

    def row_height(self) -> int:
        return TypographyRole.CONTROL.line_height + TABLE_CELL_PADDING_BLOCK * 2

    def table_radius(self) -> float:
        mode = self.effective_radius_mode()
        if mode == RadiusMode.SUBTLE:
            return float(RADIUS_SUBTLE_PANEL)
        if mode == RadiusMode.NONE:
            return float(RADIUS_NONE)
        return float(RADIUS_LG)

    def preferred_column_widths(self):
        widths = []
        for index, column in enumerate(self.columns):
            width = column.width
            if width <= 0:
                max_text = 0
                if column.title != "":
                    title_w, _ = measure_text(column.title, TypographyRole.CAPTION.size)
                    if TypographyRole.CAPTION.weight >= 600:
                        title_w += 1
                    max_text = title_w
                for row in self.rows:
                    if index < len(row.cells) and row.cells[index] != "":
                        cell_w, _ = measure_text(row.cells[index], TypographyRole.CONTROL.size)
                        if cell_w > max_text:
                            max_text = cell_w
                width = max_text + TABLE_CELL_PADDING_INLINE * 2
                if width < TABLE_MIN_COLUMN_WIDTH:
                    width = TABLE_MIN_COLUMN_WIDTH
            if width < 1:
                width = 1
            widths.append(width)
        return widths

    @staticmethod
    def _fit_column_widths(preferred, total: int):
        n = len(preferred)
        widths = [0] * n
        if n == 0:
            return widths
        total_pref = sum(preferred)
        if total_pref <= 0 or total <= 0:
            return widths
        if total == total_pref:
            return list(preferred)
        if total > total_pref:
            extra = total - total_pref
            base = extra // n
            rem = extra % n
            for i in range(n):
                widths[i] = preferred[i] + base + (1 if i < rem else 0)
            return widths
        if total < n:
            for i in range(total):
                widths[i] = 1
            return widths
        assigned = 0
        for i in range(n):
            w = preferred[i] * total // total_pref
            if w < 1:
                w = 1
            widths[i] = w
            assigned += w
        while assigned != total:
            if assigned > total:
                for i in range(n - 1, -1, -1):
                    if assigned <= total:
                        break
                    if widths[i] > 1:
                        widths[i] -= 1
                        assigned -= 1
            else:
                for i in range(n):
                    if assigned >= total:
                        break
                    widths[i] += 1
                    assigned += 1
        return widths

    def effective_size(self):
        if self.rect.w <= 0 or self.rect.h <= 0:
            return self.preferred_size()
        return self.rect.w, self.rect.h

    def preferred_size(self):
        widths = self.preferred_column_widths()
        surface_w = sum(widths)
        if surface_w <= 0:
            empty = self.empty_text if self.empty_text != "" else "NO DATA"
            text_w, _ = measure_text(empty, TypographyRole.CONTROL.size)
            surface_w = max(
                TABLE_MIN_COLUMN_WIDTH, text_w + TABLE_CELL_PADDING_INLINE * 2
            )
        header_h = self.header_height() if self.columns else 0
        body_h = len(self.rows) * self.row_height() if self.rows else TABLE_EMPTY_HEIGHT
        return (
            surface_w + CARD_CHROME * 2,
            header_h + body_h + CARD_CHROME * 2,
        )

    def compute_layout(self, width: int, height: int) -> _TableLayout:
        layout = _TableLayout()
        if width <= 0 or height <= 0:
            return layout
        shape = Rect(0, 0, width, height).inset(CARD_CHROME)
        if shape.w <= 0 or shape.h <= 0:
            return layout
        layout.shape = shape
        layout.cols = self._fit_column_widths(self.preferred_column_widths(), shape.w)
        header_h = self.header_height() if self.columns else 0
        if self.columns:
            layout.header = Rect(shape.x, shape.y, shape.w, header_h)
        if self.rows:
            row_h = self.row_height()
            layout.rows = [
                Rect(shape.x, shape.y + header_h + i * row_h, shape.w, row_h)
                for i in range(len(self.rows))
            ]
        else:
            layout.empty = Rect(shape.x, shape.y + header_h, shape.w, TABLE_EMPTY_HEIGHT)
        return layout

    def column_widths(self):
        width, height = self.effective_size()
        layout = self.compute_layout(width, height)
        return list(layout.cols)

    def row_bounds(self, index: int) -> Rect:
        width, height = self.effective_size()
        layout = self.compute_layout(width, height)
        if index < 0 or index >= len(layout.rows):
            return Rect(0, 0, 0, 0)
        return layout.rows[index]

    def cell_bounds(self, row: int, col: int) -> Rect:
        width, height = self.effective_size()
        layout = self.compute_layout(width, height)
        if row < 0 or row >= len(layout.rows) or col < 0 or col >= len(layout.cols):
            return Rect(0, 0, 0, 0)
        row_rect = layout.rows[row]
        x = row_rect.x
        for i in range(col):
            x += layout.cols[i]
        return Rect(x, row_rect.y, layout.cols[col], row_rect.h)

    def row_at(self, x: int, y: int) -> int:
        width, height = self.effective_size()
        layout = self.compute_layout(width, height)
        for index, row_rect in enumerate(layout.rows):
            if (
                row_rect.x <= x < row_rect.x + row_rect.w
                and row_rect.y <= y < row_rect.y + row_rect.h
            ):
                return index
        return -1

    def _table_opacities(self, style: SurfaceStyle, mode: ThemeMode):
        if style.translucent:
            level = style.transparency_level
            return (
                level.table_head_opacity(mode),
                level.table_row_opacity(mode),
                level.table_hover_opacity(mode),
            )
        return 1.0, 1.0, TransparencyLevel.MICA.table_hover_opacity(mode)

    @staticmethod
    def _content_rect(shape: Rect, rect: Rect) -> Rect:
        return Rect(rect.x - shape.x, rect.y - shape.y, rect.w, rect.h)

    @staticmethod
    def _fill_rect(dst: Canvas, rect: Rect, color) -> None:
        if dst is None or rect.w <= 0 or rect.h <= 0 or color.a == 0:
            return
        dst.fill_rect(rect.x, rect.y, rect.w, rect.h, color)

    def _draw_cell_text(
        self,
        dst: Canvas,
        text: str,
        size: int,
        color,
        cell: Rect,
        align: TableAlign,
        bold: bool,
    ) -> None:
        if dst is None or text == "" or cell.w <= 0 or cell.h <= 0:
            return
        max_w = max(0, cell.w - TABLE_CELL_PADDING_INLINE * 2)
        if max_w <= 0:
            return
        fitted = fit_text_width(text, size, max_w)
        if fitted == "":
            return
        tw, _ = measure_text(fitted, size)
        if bold:
            tw += 1
        x = cell.x + TABLE_CELL_PADDING_INLINE
        if align == TableAlign.CENTER:
            x = cell.x + (cell.w - tw) // 2
        elif align == TableAlign.RIGHT:
            x = cell.x + cell.w - TABLE_CELL_PADDING_INLINE - tw
        if x < cell.x + TABLE_CELL_PADDING_INLINE:
            x = cell.x + TABLE_CELL_PADDING_INLINE
        draw_text_left(dst, fitted, size, color, x, cell, bold)

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            width, height = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, width, height)
        layer = Canvas(self.rect.w, self.rect.h)
        layout = self.compute_layout(self.rect.w, self.rect.h)
        shape = layout.shape
        if shape.w <= 0 or shape.h <= 0:
            return
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        mode = theme.theme_mode
        radius = self.table_radius()
        container_on = self.effective_container_mode() == ContainerMode.ON

        if container_on:
            paint_shadows(layer, shape, radius, shadows(mode))
            paint_glass_surface(
                layer,
                shape,
                radius,
                theme,
                style,
                palette.color(ColorRole.SURFACE),
                palette.color(ColorRole.MIST),
                palette.color(ColorRole.PEACH),
                style.fill_opacity,
                True,
            )

        content = Canvas(shape.w, shape.h)
        head_opacity, row_opacity, hover_opacity = self._table_opacities(style, mode)
        primary = palette.color(ColorRole.PRIMARY)
        muted = palette.color(ColorRole.MUTED)
        text_color = palette.color(ColorRole.TEXT)

        if container_on:
            if self.columns and layout.header.w > 0:
                self._fill_rect(
                    content,
                    self._content_rect(shape, layout.header),
                    with_alpha(palette.color(ColorRole.MIST), head_opacity),
                )
            for index, row in enumerate(self.rows):
                row_content = self._content_rect(shape, layout.rows[index])
                if index % 2 == 1:
                    self._fill_rect(
                        content,
                        row_content,
                        with_alpha(palette.color(ColorRole.SURFACE), row_opacity),
                    )
                if index == self.selected_row:
                    self._fill_rect(
                        content,
                        row_content,
                        with_alpha(primary, TABLE_SELECTED_ROW_TINT_ALPHA),
                    )
                if index == self.hover_row and not row.disabled:
                    self._fill_rect(
                        content,
                        row_content,
                        with_alpha(primary, hover_opacity),
                    )

        if self.columns:
            header_content = self._content_rect(shape, layout.header)
            for c, column in enumerate(self.columns):
                cell = Rect(
                    header_content.x, header_content.y, layout.cols[c], header_content.h
                )
                for i in range(c):
                    cell.x += layout.cols[i]
                self._draw_cell_text(
                    content,
                    column.title,
                    TypographyRole.CAPTION.size,
                    muted,
                    cell,
                    column.align,
                    True,
                )

        if self.rows:
            for r, row in enumerate(self.rows):
                row_content = self._content_rect(shape, layout.rows[r])
                for c, column in enumerate(self.columns):
                    if c >= len(row.cells) or row.cells[c] == "":
                        continue
                    cell = Rect(
                        row_content.x, row_content.y, layout.cols[c], row_content.h
                    )
                    for i in range(c):
                        cell.x += layout.cols[i]
                    cell_color = text_color
                    if row.disabled:
                        cell_color = with_alpha(muted, TABLE_DISABLED_ROW_ALPHA)
                    self._draw_cell_text(
                        content,
                        row.cells[c],
                        TypographyRole.CONTROL.size,
                        cell_color,
                        cell,
                        column.align,
                        TypographyRole.CONTROL.weight >= 600,
                    )
        else:
            empty = self.empty_text if self.empty_text != "" else "NO DATA"
            empty_content = self._content_rect(shape, layout.empty)
            max_w = max(0, empty_content.w - TABLE_CELL_PADDING_INLINE * 2)
            if max_w > 0 and empty_content.h > 0:
                fitted = fit_text_width(empty, TypographyRole.CONTROL.size, max_w)
                if fitted != "":
                    draw_text_centered(
                        content,
                        fitted,
                        TypographyRole.CONTROL.size,
                        muted,
                        empty_content,
                        TypographyRole.CONTROL.weight >= 600,
                    )

        if container_on:
            mask = rounded_mask_coverage(shape.w, shape.h, radius)
            composite_masked_layer(layer, shape.x, shape.y, content, mask)
        else:
            layer.composite_layer(shape.x, shape.y, content)
        dst.composite_layer(self.rect.x, self.rect.y, layer)


NewTable = AetherTable
