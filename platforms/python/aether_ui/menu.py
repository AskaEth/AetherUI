# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Floating menu overlay: AetherMenu.

The menu keeps its own floating surface (float shadow + frosted glass) and is never
controlled by ContainerMode. Item states, open progress and focus are host-driven; helper
methods only perform deterministic state transitions. No solid border and no inner shadow
are drawn.
"""

from __future__ import annotations

from dataclasses import dataclass
from typing import Optional

from .color import clamp01, round_go, with_alpha
from .components import Component, _scale_rect_around_center
from .font import draw_text_left, fit_text_width, measure_text
from .render import (
    CONTROL_CHROME,
    Canvas,
    Rect,
    fill_masked,
    paint_focus_ring,
    paint_glass_surface,
    paint_shadows,
)
from .theme import Theme
from .tokens import (
    SPACING,
    ColorRole,
    RadiusShape,
    TypographyRole,
    shadows_float,
)

# tokens.spacing[6] * 4 (48 * 4 = 192): menu min-width.
MENU_DEFAULT_MIN_WIDTH = SPACING[6] * 4
# Web .ae-menu > button min-height 36 px.
MENU_DEFAULT_ROW_HEIGHT = 36
# Web .ae-menu padding 6 px.
MENU_DEFAULT_PADDING = 6
# Web .ae-menu max-height 320 px.
MENU_DEFAULT_MAX_HEIGHT = 320
# tokens.spacing[2] = 12: right inset for item text.
MENU_ITEM_RIGHT_PADDING = SPACING[2]
# tokens.spacing[2] + tokens.spacing[1] (12 + 8 = 20): item text left inset.
MENU_ITEM_LEFT_INSET = SPACING[2] + SPACING[1]
# tokens.spacing[0] = 4: selected accent bar inset from row left.
MENU_SELECTED_BAR_INSET = SPACING[0]
# Web selected accent bar width 3 px.
MENU_SELECTED_BAR_WIDTH = 3
# tokens.spacing[4] = 24: selected accent bar height.
MENU_SELECTED_BAR_HEIGHT = SPACING[4]
# Disabled item text alpha.
MENU_DISABLED_ITEM_ALPHA = 0.6
# Soft primary tint over the selected option row.
MENU_SELECTED_ROW_TINT_ALPHA = 0.10
# Hover overlay multiplier so highlighted rows stay legible on frosted glass.
MENU_HOVER_OVERLAY_SCALE = 1.5
# Web .ae-menu closed transform scale start 0.98.
MENU_SCALE_START = 0.98
# Web .ae-menu closed translateY offset -4 px.
MENU_OFFSET_Y = float(SPACING[0])


@dataclass
class MenuItem:
    """One entry in an AetherMenu."""

    label: str
    disabled: bool = False


class AetherMenu(Component):
    """Vertical floating menu list with its own surface, keyboard focus and scrolling.

    The menu surface ignores ContainerMode (OFF and ON produce identical output) and
    honours local surface/transparency/radius overrides.
    """

    def __init__(self, theme: Optional[Theme] = None):
        super().__init__(theme)
        self.items = []
        self.min_width = MENU_DEFAULT_MIN_WIDTH
        self.row_height = MENU_DEFAULT_ROW_HEIGHT
        self.padding = MENU_DEFAULT_PADDING
        self.max_height = MENU_DEFAULT_MAX_HEIGHT
        self.selected_index = -1
        self.hover_index = -1
        self.focus_index = -1
        self.show_focus_ring = False
        self.disabled = False
        self.open = True
        self.open_progress = 1.0
        self.rect = Rect(0, 0, 0, 0)

    def add_item(self, label: str) -> int:
        self.items.append(MenuItem(label))
        return len(self.items) - 1

    def add_disabled_item(self, label: str) -> int:
        self.items.append(MenuItem(label, True))
        return len(self.items) - 1

    def item_count(self) -> int:
        return len(self.items)

    def item_label(self, index: int) -> str:
        if index < 0 or index >= len(self.items):
            return ""
        return self.items[index].label

    def item_disabled(self, index: int) -> bool:
        if index < 0 or index >= len(self.items):
            return False
        return self.items[index].disabled

    def item_enabled(self, index: int) -> bool:
        return 0 <= index < len(self.items) and not self.items[index].disabled

    def select(self, index: int) -> bool:
        if self.disabled or not self.item_enabled(index):
            return False
        self.selected_index = index
        return True

    def clear_selection(self) -> None:
        self.selected_index = -1

    def selected_label(self) -> str:
        if self.selected_index < 0 or self.selected_index >= len(self.items):
            return ""
        return self.items[self.selected_index].label

    def set_hovered_index(self, index: int) -> None:
        if self.item_enabled(index):
            self.hover_index = index
            return
        self.hover_index = -1

    def set_focus_index(self, index: int) -> None:
        if self.item_enabled(index):
            self.focus_index = index
            return
        self.focus_index = -1

    def focus_first(self) -> None:
        if self.disabled:
            return
        for index, item in enumerate(self.items):
            if not item.disabled:
                self.focus_index = index
                return

    def focus_last(self) -> None:
        if self.disabled:
            return
        for index in range(len(self.items) - 1, -1, -1):
            if not self.items[index].disabled:
                self.focus_index = index
                return

    def move_focus(self, delta: int) -> None:
        """Move keyboard focus by delta, wrapping and skipping disabled items."""
        if self.disabled or len(self.items) == 0 or delta == 0:
            return
        step = 1
        count = delta
        if count < 0:
            step = -1
            count = -count
        index = self.focus_index
        if index < 0 or index >= len(self.items):
            if 0 <= self.selected_index < len(self.items):
                index = self.selected_index
            elif step > 0:
                index = -1
            else:
                index = len(self.items)
        n = len(self.items)
        for _ in range(count):
            for _ in range(n):
                index = (index + step + n) % n
                if not self.items[index].disabled:
                    self.focus_index = index
                    return

    def set_open(self, open_value: bool) -> None:
        if open_value and self.disabled:
            return
        self.open = bool(open_value)
        self.open_progress = 1.0 if open_value else 0.0

    def toggle_open(self) -> None:
        if self.disabled:
            return
        self.set_open(not self.open)

    def show(self) -> None:
        self.set_open(True)

    def hide(self) -> None:
        self.set_open(False)

    def set_open_progress(self, progress: float) -> None:
        self.open_progress = clamp01(progress)

    def effective_open_progress(self) -> float:
        if not self.open and self.open_progress <= 0:
            return 0.0
        progress = clamp01(self.open_progress)
        if progress <= 0 and self.open:
            progress = 1.0
        return progress

    def effective_min_width(self) -> int:
        return self.min_width if self.min_width > 0 else MENU_DEFAULT_MIN_WIDTH

    def effective_row_height(self) -> int:
        return self.row_height if self.row_height > 0 else MENU_DEFAULT_ROW_HEIGHT

    def effective_padding(self) -> int:
        return self.padding if self.padding > 0 else MENU_DEFAULT_PADDING

    def effective_max_height(self) -> int:
        return self.max_height if self.max_height > 0 else MENU_DEFAULT_MAX_HEIGHT

    def max_visible_rows(self) -> int:
        rows = (self.effective_max_height() - self.effective_padding() * 2) // self.effective_row_height()
        return rows if rows >= 1 else 1

    def visible_row_count(self) -> int:
        rows = self.max_visible_rows()
        if len(self.items) < rows:
            rows = len(self.items)
        return rows if rows >= 1 else 0

    def focus_index_for_scroll(self) -> int:
        if 0 <= self.focus_index < len(self.items):
            return self.focus_index
        if 0 <= self.selected_index < len(self.items):
            return self.selected_index
        if 0 <= self.hover_index < len(self.items):
            return self.hover_index
        return 0

    def visible_start_row(self) -> int:
        rows_visible = self.visible_row_count()
        if rows_visible <= 0 or len(self.items) == 0:
            return 0
        start = 0
        focus = self.focus_index_for_scroll()
        if focus >= rows_visible:
            start = focus - rows_visible + 1
        if start + rows_visible > len(self.items):
            start = max(0, len(self.items) - rows_visible)
        return start

    def preferred_size(self):
        max_text = 0
        for item in self.items:
            w, _ = measure_text(item.label, TypographyRole.CONTROL.size)
            if TypographyRole.CONTROL.weight >= 600:
                w += 1
            if w > max_text:
                max_text = w
        pad = self.effective_padding()
        visual_width = max(
            self.effective_min_width(),
            max_text + pad * 2 + MENU_ITEM_LEFT_INSET + MENU_ITEM_RIGHT_PADDING,
        )
        rows = self.visible_row_count()
        visual_height = rows * self.effective_row_height() + pad * 2
        if len(self.items) == 0:
            visual_height = pad * 2
        return (
            visual_width + CONTROL_CHROME * 2,
            visual_height + CONTROL_CHROME * 2,
        )

    def effective_size(self):
        if self.rect.w <= 0 or self.rect.h <= 0:
            return self.preferred_size()
        return self.rect.w, self.rect.h

    def row_bounds(self, index: int) -> Rect:
        if index < 0 or index >= len(self.items):
            return Rect(0, 0, 0, 0)
        width, height = self.effective_size()
        shape = Rect(0, 0, width, height).inset(CONTROL_CHROME)
        if shape.w <= 0 or shape.h <= 0:
            return Rect(0, 0, 0, 0)
        start = self.visible_start_row()
        rows_visible = self.visible_row_count()
        if index < start or index >= start + rows_visible:
            return Rect(0, 0, 0, 0)
        pad = self.effective_padding()
        row_x = shape.x + pad
        row_w = max(0, shape.w - pad * 2)
        row_y = shape.y + pad + (index - start) * self.effective_row_height()
        return Rect(row_x, row_y, row_w, self.effective_row_height())

    def item_index_at(self, x: int, y: int) -> int:
        start = self.visible_start_row()
        rows_visible = self.visible_row_count()
        for row in range(rows_visible):
            index = start + row
            if index >= len(self.items):
                break
            bounds = self.row_bounds(index)
            if (
                bounds.w > 0
                and bounds.h > 0
                and bounds.x <= x < bounds.x + bounds.w
                and bounds.y <= y < bounds.y + bounds.h
            ):
                return index
        return -1

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None or len(self.items) == 0:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            width, height = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, width, height)
        progress = self.effective_open_progress()
        if progress <= 0:
            return
        layer = Canvas(self.rect.w, self.rect.h)
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        mode = theme.theme_mode
        radius = float(self.effective_radius(RadiusShape.CONTROL))
        shape = Rect(0, 0, self.rect.w, self.rect.h).inset(CONTROL_CHROME)
        if shape.w <= 0 or shape.h <= 0:
            return
        scale = MENU_SCALE_START + (1.0 - MENU_SCALE_START) * progress
        shape = _scale_rect_around_center(shape, scale)
        shape.y += round_go(-MENU_OFFSET_Y * (1.0 - progress))
        if shape.w <= 0 or shape.h <= 0:
            return

        paint_shadows(layer, shape, radius, shadows_float(mode))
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

        row_height = self.effective_row_height()
        pad = self.effective_padding()
        row_x = shape.x + pad
        row_width = max(0, shape.w - pad * 2)
        row_radius = min(
            float(self.effective_radius(RadiusShape.MICRO)), float(row_height) / 2.0
        )
        hover_alpha = min(1.0, style.hover_opacity * MENU_HOVER_OVERLAY_SCALE)
        primary = palette.color(ColorRole.PRIMARY)
        accent = palette.color(ColorRole.ACCENT)
        muted = palette.color(ColorRole.MUTED)
        text_color = palette.color(ColorRole.TEXT)
        rows_visible = self.visible_row_count()
        start_row = self.visible_start_row()

        for row in range(rows_visible):
            index = start_row + row
            if index >= len(self.items):
                break
            item = self.items[index]
            if row_width <= 0:
                continue
            row_y = shape.y + pad + row * row_height
            row_rect = Rect(row_x, row_y, row_width, row_height)
            selected = index == self.selected_index
            hovered = index == self.hover_index and not item.disabled
            focused = index == self.focus_index and not item.disabled
            if selected:
                fill_masked(
                    layer,
                    row_rect,
                    row_radius,
                    primary,
                    MENU_SELECTED_ROW_TINT_ALPHA,
                )
            if hovered or focused:
                fill_masked(
                    layer,
                    row_rect,
                    row_radius,
                    palette.color(ColorRole.MIST),
                    hover_alpha,
                )
            if selected:
                bar_y = row_y + (row_height - MENU_SELECTED_BAR_HEIGHT) // 2
                bar = Rect(
                    row_x + MENU_SELECTED_BAR_INSET,
                    bar_y,
                    MENU_SELECTED_BAR_WIDTH,
                    MENU_SELECTED_BAR_HEIGHT,
                )
                fill_masked(layer, bar, float(MENU_SELECTED_BAR_WIDTH) / 2.0, primary)
            if item.disabled:
                row_text_color = with_alpha(muted, MENU_DISABLED_ITEM_ALPHA)
            elif selected:
                row_text_color = primary
            elif focused or hovered:
                row_text_color = accent
            else:
                row_text_color = text_color
            text_x = row_x + MENU_ITEM_LEFT_INSET
            text_w = max(0, row_width - MENU_ITEM_LEFT_INSET - MENU_ITEM_RIGHT_PADDING)
            if text_w > 0 and item.label != "":
                draw_text_left(
                    layer,
                    fit_text_width(item.label, TypographyRole.CONTROL.size, text_w),
                    TypographyRole.CONTROL.size,
                    row_text_color,
                    text_x,
                    row_rect,
                    True,
                )

        if self.show_focus_ring:
            focus_index = -1
            if self.item_enabled(self.focus_index):
                focus_index = self.focus_index
            elif self.item_enabled(self.selected_index):
                focus_index = self.selected_index
            if start_row <= focus_index < start_row + rows_visible:
                row_y = shape.y + pad + (focus_index - start_row) * row_height
                focus_rect = Rect(row_x, row_y, row_width, row_height)
                paint_focus_ring(layer, focus_rect, row_radius, primary)

        alpha = progress
        if self.disabled:
            alpha *= 0.55
        dst.composite_layer(self.rect.x, self.rect.y, layer, alpha)


NewMenu = AetherMenu
