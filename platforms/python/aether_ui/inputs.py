# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Advanced input controls: text field, text area and option select.

Every control embeds Component so local surface/transparency/radius/container overrides win
over the theme. Hosts own text editing, focus traversal and timers; fields here are plain
host-driven state and the select dropdown list paints on its own floating surface.
"""

from __future__ import annotations

import math
from dataclasses import dataclass
from typing import Optional

from .color import clamp01, round_go, with_alpha
from .components import DISABLED_ALPHA, Component
from .font import draw_text_left, fit_text_width, measure_text, wrap_text_lines
from .render import (
    CONTROL_CHROME,
    Canvas,
    Rect,
    fill_masked,
    paint_capsule_line,
    paint_focus_ring,
    paint_focus_shadow,
    paint_glass_surface,
    paint_shadows,
    paint_soft_shadow,
)
from .theme import Theme
from .tokens import (
    SPACING,
    ColorRole,
    RadiusShape,
    ShadowSpec,
    ThemeMode,
    TypographyRole,
    shadow_directional,
    shadows_float,
)

# tokens.spacing[6] * 5 (48 * 5 = 240): default preferred field width.
FIELD_PREFERRED_WIDTH = SPACING[6] * 5
# tokens.spacing[2] = 12: horizontal text padding.
INPUT_HORIZONTAL_PADDING = SPACING[2]
# tokens.spacing[2] = 12: vertical text padding in multi-line areas.
TEXT_AREA_VERTICAL_PADDING = SPACING[2]
# Web .ae-textarea min-height: control height x 2.5.
TEXT_AREA_MIN_HEIGHT_FACTOR = 2.5
# Default visible rows before scrolling.
TEXT_AREA_DEFAULT_ROWS = 3

# Web .ae-menu > button min-height 36 px.
SELECT_ROW_HEIGHT = 36
# Web .ae-menu padding 6 px.
SELECT_MENU_PADDING = 6
# tokens.spacing[6] * 4 (48 * 4 = 192): menu min-width.
SELECT_MENU_MIN_WIDTH = SPACING[6] * 4
# Web .ae-menu max-height 320 px.
SELECT_MAX_MENU_HEIGHT = 320
# tokens.spacing[2] = 12: right inset for option text.
SELECT_ITEM_RIGHT_PADDING = SPACING[2]
# tokens.spacing[2] + tokens.spacing[1] (12 + 8 = 20): option text left inset.
SELECT_TEXT_LEFT_INSET = SPACING[2] + SPACING[1]
# tokens.spacing[0] = 4: selected accent bar inset from row left.
SELECT_SELECTED_BAR_INSET = SPACING[0]
# Web selected accent bar width 3 px.
SELECT_SELECTED_BAR_WIDTH = 3
# tokens.spacing[4] = 24: selected accent bar height.
SELECT_SELECTED_BAR_HEIGHT = SPACING[4]
# Chevron bounding width / height and stroke width.
SELECT_CHEVRON_WIDTH = 10.0
SELECT_CHEVRON_HEIGHT = 6.0
SELECT_CHEVRON_STROKE = 1.8
# Web menu closed transform scale start 0.98.
SELECT_MENU_SCALE_START = 0.98
# tokens.spacing[0] = 4: Web menu closed translateY offset.
SELECT_MENU_OFFSET_Y = float(SPACING[0])
# Disabled option text alpha.
SELECT_DISABLED_OPTION_ALPHA = 0.6
# Soft primary tint over the selected option row.
SELECT_SELECTED_ROW_TINT_ALPHA = 0.10
# Hover overlay multiplier so the highlighted row stays legible on frosted glass.
SELECT_HOVER_OVERLAY_SCALE = 1.5


def _paint_field_surface(
    layer: Canvas,
    width: int,
    height: int,
    component: Component,
    hovered: bool,
    pressed: bool,
    focus_visible: bool,
    invalid: bool,
):
    """Shared single-line field chrome: directional shadow, focus shadow and glass surface.

    No solid border and no inner shadow are drawn. Invalid fields fill with dangerSoft and
    switch the focus ring to danger.
    """
    style = component.resolve_surface_style()
    palette = component.palette()
    theme = component.theme
    mode = theme.theme_mode
    radius = float(component.effective_radius(RadiusShape.CONTROL))
    shape = Rect(0, 0, width, height).inset(CONTROL_CHROME)
    accent = palette.color(ColorRole.DANGER if invalid else ColorRole.ACCENT)
    if shape.w <= 0 or shape.h <= 0:
        return shape, style, palette, theme, accent

    directional = shadow_directional(mode)
    if pressed:
        directional = ShadowSpec(
            directional.x,
            directional.y * 0.55,
            directional.blur * 0.75,
            directional.spread,
            directional.opacity * 0.8,
            directional.color,
        )
    elif hovered:
        directional = ShadowSpec(
            directional.x,
            directional.y,
            directional.blur + 1,
            directional.spread,
            min(1.0, directional.opacity * 1.25),
            directional.color,
        )
    if focus_visible:
        directional = ShadowSpec(
            directional.x,
            directional.y + 1,
            directional.blur + 2,
            directional.spread,
            min(1.0, directional.opacity * 1.25),
            directional.color,
        )
    paint_soft_shadow(layer, shape, radius, directional)
    if focus_visible:
        paint_focus_shadow(layer, shape, radius, accent)

    if invalid:
        base = palette.color(ColorRole.DANGER_SOFT)
        tint = base
        pair = base
    else:
        base = palette.color(ColorRole.SURFACE)
        tint = palette.color(ColorRole.MIST)
        pair = palette.color(ColorRole.PEACH)
    paint_glass_surface(
        layer, shape, radius, theme, style, base, tint, pair, style.fill_opacity, True
    )
    if hovered or pressed:
        overlay = style.pressed_overlay_opacity if pressed else style.hover_opacity
        fill_masked(
            layer, shape, radius, with_alpha(palette.color(ColorRole.MIST), overlay)
        )
    return shape, style, palette, theme, accent


class AetherTextField(Component):
    """Single-line input surface with placeholder, value, hover, focus, invalid and disabled."""

    def __init__(self, theme: Optional[Theme] = None, placeholder: str = ""):
        super().__init__(theme)
        self.placeholder = placeholder
        self.text = ""
        self.hovered = False
        self.pressed = False
        self.disabled = False
        self.show_focus_ring = False
        self.invalid = False
        self.rect = Rect(0, 0, 0, 0)

    def preferred_size(self):
        return FIELD_PREFERRED_WIDTH, self.theme.density.control_height + CONTROL_CHROME * 2

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        if self.disabled:
            dst.composite_layer(self.rect.x, self.rect.y, layer, DISABLED_ALPHA)
        else:
            dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        shape, _style, palette, _theme, accent = _paint_field_surface(
            layer,
            self.rect.w,
            self.rect.h,
            self,
            self.hovered,
            self.pressed,
            self.show_focus_ring,
            self.invalid,
        )
        if shape.w <= 0 or shape.h <= 0:
            return
        display = self.text
        text_color = palette.color(ColorRole.TEXT)
        if display == "":
            display = self.placeholder
            text_color = palette.color(ColorRole.MUTED)
        text_rect = Rect(
            shape.x + INPUT_HORIZONTAL_PADDING,
            shape.y,
            max(0, shape.w - INPUT_HORIZONTAL_PADDING * 2),
            shape.h,
        )
        if display != "" and text_rect.w > 0:
            draw_text_left(
                layer,
                fit_text_width(display, TypographyRole.CONTROL.size, text_rect.w),
                TypographyRole.CONTROL.size,
                text_color,
                text_rect.x,
                text_rect,
                True,
            )
        if self.show_focus_ring:
            paint_focus_ring(
                layer, shape, float(self.effective_radius(RadiusShape.CONTROL)), accent
            )


class AetherTextArea(Component):
    """Multi-line input surface with wrapped lines, placeholder and host-driven states."""

    def __init__(self, theme: Optional[Theme] = None, placeholder: str = ""):
        super().__init__(theme)
        self.placeholder = placeholder
        self.text = ""
        self.rows = TEXT_AREA_DEFAULT_ROWS
        self.hovered = False
        self.pressed = False
        self.disabled = False
        self.show_focus_ring = False
        self.invalid = False
        self.rect = Rect(0, 0, 0, 0)

    def effective_rows(self) -> int:
        if self.rows <= 0:
            return TEXT_AREA_DEFAULT_ROWS
        return self.rows

    def preferred_size(self):
        min_content = int(round(self.theme.density.control_height * TEXT_AREA_MIN_HEIGHT_FACTOR))
        content = max(
            min_content,
            self.effective_rows() * TypographyRole.CONTROL.line_height
            + TEXT_AREA_VERTICAL_PADDING * 2,
        )
        return FIELD_PREFERRED_WIDTH, content + CONTROL_CHROME * 2

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        if self.disabled:
            dst.composite_layer(self.rect.x, self.rect.y, layer, DISABLED_ALPHA)
        else:
            dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        shape, _style, palette, _theme, accent = _paint_field_surface(
            layer,
            self.rect.w,
            self.rect.h,
            self,
            self.hovered,
            self.pressed,
            self.show_focus_ring,
            self.invalid,
        )
        if shape.w <= 0 or shape.h <= 0:
            return
        line_height = TypographyRole.CONTROL.line_height
        text_x = shape.x + INPUT_HORIZONTAL_PADDING
        text_w = max(0, shape.w - INPUT_HORIZONTAL_PADDING * 2)
        content_bottom = shape.y + shape.h - TEXT_AREA_VERTICAL_PADDING
        cursor_y = shape.y + TEXT_AREA_VERTICAL_PADDING

        if self.text == "":
            if self.placeholder != "" and text_w > 0:
                line_rect = Rect(text_x, cursor_y, text_w, line_height)
                draw_text_left(
                    layer,
                    fit_text_width(self.placeholder, TypographyRole.CONTROL.size, text_w),
                    TypographyRole.CONTROL.size,
                    palette.color(ColorRole.MUTED),
                    text_x,
                    line_rect,
                    True,
                )
        else:
            for line in wrap_text_lines(self.text, TypographyRole.CONTROL.size, text_w):
                if cursor_y + line_height > content_bottom + line_height // 2:
                    break
                line_rect = Rect(text_x, cursor_y, text_w, line_height)
                if line != "" and text_w > 0:
                    draw_text_left(
                        layer,
                        line,
                        TypographyRole.CONTROL.size,
                        palette.color(ColorRole.TEXT),
                        text_x,
                        line_rect,
                        True,
                    )
                cursor_y += line_height
        if self.show_focus_ring:
            paint_focus_ring(
                layer, shape, float(self.effective_radius(RadiusShape.CONTROL)), accent
            )


@dataclass
class SelectOption:
    """One entry in an AetherSelect dropdown."""

    label: str
    disabled: bool = False


class AetherSelect(Component):
    """Closed field with rotating chevron plus a separately painted floating option list."""

    def __init__(self, theme: Optional[Theme] = None, placeholder: str = ""):
        super().__init__(theme)
        self.placeholder = placeholder
        self.options = []
        self.selected_index = -1
        self.highlighted_index = -1
        self.open = False
        self.open_progress = 0.0
        self.hovered = False
        self.pressed = False
        self.disabled = False
        self.show_focus_ring = False
        self.rect = Rect(0, 0, 0, 0)
        self.menu_rect = Rect(0, 0, 0, 0)

    def add_option(self, label: str) -> int:
        self.options.append(SelectOption(label, False))
        return len(self.options) - 1

    def add_option_with_enabled(self, label: str, enabled: bool) -> int:
        self.options.append(SelectOption(label, not enabled))
        return len(self.options) - 1

    def add_disabled_option(self, label: str) -> int:
        self.options.append(SelectOption(label, True))
        return len(self.options) - 1

    def option_count(self) -> int:
        return len(self.options)

    def option_label(self, index: int) -> str:
        if index < 0 or index >= len(self.options):
            return ""
        return self.options[index].label

    def option_enabled(self, index: int) -> bool:
        if index < 0 or index >= len(self.options):
            return False
        return not self.options[index].disabled

    def select_index(self, index: int) -> bool:
        if not self.option_enabled(index):
            return False
        self.selected_index = index
        return True

    def clear_selection(self) -> None:
        self.selected_index = -1

    def selected_label(self) -> str:
        return self.option_label(self.selected_index)

    def set_highlighted_index(self, index: int) -> None:
        if 0 <= index < len(self.options) and not self.options[index].disabled:
            self.highlighted_index = index
            return
        self.highlighted_index = -1

    def set_open(self, value: bool) -> None:
        if value and self.disabled:
            return
        self.open = bool(value)
        self.open_progress = 1.0 if self.open else 0.0

    def toggle_open(self) -> None:
        if self.disabled:
            return
        self.set_open(not self.open)

    def open_list(self) -> None:
        self.set_open(True)

    def close_list(self) -> None:
        self.set_open(False)

    def set_open_progress(self, progress: float) -> None:
        self.open_progress = clamp01(progress)

    def highlight_first(self) -> None:
        if self.disabled:
            return
        for index, option in enumerate(self.options):
            if not option.disabled:
                self.highlighted_index = index
                return

    def highlight_last(self) -> None:
        if self.disabled:
            return
        for index in range(len(self.options) - 1, -1, -1):
            if not self.options[index].disabled:
                self.highlighted_index = index
                return

    def move_highlight(self, delta: int) -> None:
        if self.disabled or len(self.options) == 0 or delta == 0:
            return
        step = 1
        count = int(delta)
        if count < 0:
            step = -1
            count = -count
        total = len(self.options)
        index = self.highlighted_index
        if index < 0 or index >= total:
            if 0 <= self.selected_index < total:
                index = self.selected_index
            elif step > 0:
                index = -1
            else:
                index = total
        for _ in range(count):
            for _ in range(total):
                index = (index + step + total) % total
                if not self.options[index].disabled:
                    self.highlighted_index = index
                    return

    def commit_highlighted(self) -> bool:
        if self.disabled or not self.option_enabled(self.highlighted_index):
            return False
        self.selected_index = self.highlighted_index
        self.open = False
        self.open_progress = 0.0
        return True

    def preferred_size(self):
        text_width = 0
        for option in self.options:
            w, _ = measure_text(option.label, TypographyRole.CONTROL.size)
            if w > text_width:
                text_width = w
        if self.placeholder != "":
            w, _ = measure_text(self.placeholder, TypographyRole.CONTROL.size)
            if w > text_width:
                text_width = w
        content_width = max(
            FIELD_PREFERRED_WIDTH,
            text_width
            + INPUT_HORIZONTAL_PADDING * 2
            + int(math.ceil(SELECT_CHEVRON_WIDTH))
            + SPACING[2]
            + CONTROL_CHROME * 2,
        )
        return content_width, self.theme.density.control_height + CONTROL_CHROME * 2

    def max_visible_rows(self) -> int:
        rows = (SELECT_MAX_MENU_HEIGHT - SELECT_MENU_PADDING * 2) // SELECT_ROW_HEIGHT
        if rows < 1:
            rows = 1
        return rows

    def visible_row_count(self) -> int:
        rows = self.max_visible_rows()
        if len(self.options) < rows:
            rows = len(self.options)
        if rows < 1:
            rows = 1
        return rows

    def menu_preferred_size(self):
        max_text = 0
        for option in self.options:
            w, _ = measure_text(option.label, TypographyRole.CONTROL.size)
            if w > max_text:
                max_text = w
        select_visual_width = 0
        if self.rect.w > CONTROL_CHROME * 2:
            select_visual_width = self.rect.w - CONTROL_CHROME * 2
        visual_width = max(SELECT_MENU_MIN_WIDTH, select_visual_width)
        visual_width = max(
            visual_width,
            max_text
            + SELECT_MENU_PADDING * 2
            + SELECT_TEXT_LEFT_INSET
            + SELECT_ITEM_RIGHT_PADDING,
        )
        rows = self.visible_row_count()
        visual_height = min(
            SELECT_MAX_MENU_HEIGHT,
            rows * SELECT_ROW_HEIGHT + SELECT_MENU_PADDING * 2,
        )
        return visual_width + CONTROL_CHROME * 2, visual_height + CONTROL_CHROME * 2

    def effective_open_progress(self) -> float:
        if not self.open and self.open_progress <= 0:
            return 0.0
        progress = clamp01(self.open_progress)
        if progress <= 0 and self.open:
            progress = 1.0
        return progress

    def menu_bounds(self) -> Rect:
        if self.menu_rect.w > 0 and self.menu_rect.h > 0:
            return self.menu_rect
        w, h = self.menu_preferred_size()
        x = self.rect.x
        y = self.rect.y + self.rect.h
        if self.rect.w > 0:
            w = max(w, self.rect.w)
        return Rect(x, y, w, h)

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        if self.disabled:
            dst.composite_layer(self.rect.x, self.rect.y, layer, DISABLED_ALPHA)
        else:
            dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        shape, _style, palette, _theme, accent = _paint_field_surface(
            layer,
            self.rect.w,
            self.rect.h,
            self,
            self.hovered,
            self.pressed,
            self.show_focus_ring,
            False,
        )
        if shape.w <= 0 or shape.h <= 0:
            return
        has_value = 0 <= self.selected_index < len(self.options)
        display = self.placeholder
        text_color = palette.color(ColorRole.MUTED)
        if has_value:
            display = self.options[self.selected_index].label
            text_color = palette.color(ColorRole.TEXT)
        max_text_width = (
            shape.w
            - INPUT_HORIZONTAL_PADDING * 2
            - int(math.ceil(SELECT_CHEVRON_WIDTH))
            - SPACING[2]
        )
        if display != "" and max_text_width > 0:
            text_rect = Rect(
                shape.x + INPUT_HORIZONTAL_PADDING,
                shape.y,
                max_text_width,
                shape.h,
            )
            draw_text_left(
                layer,
                fit_text_width(display, TypographyRole.CONTROL.size, max_text_width),
                TypographyRole.CONTROL.size,
                text_color,
                text_rect.x,
                text_rect,
                True,
            )

        open_progress = clamp01(self.open_progress)
        cx = float(shape.x + shape.w - INPUT_HORIZONTAL_PADDING) - SELECT_CHEVRON_WIDTH / 2.0
        cy = float(shape.y) + float(shape.h) / 2.0
        angle = math.pi * open_progress
        half_w = SELECT_CHEVRON_WIDTH / 2.0
        half_h = SELECT_CHEVRON_HEIGHT / 2.0
        cos_a = math.cos(angle)
        sin_a = math.sin(angle)

        def rot(x: float, y: float):
            return cx + x * cos_a - y * sin_a, cy + x * sin_a + y * cos_a

        x1, y1 = rot(-half_w, -half_h)
        x2, y2 = rot(0.0, half_h)
        x3, y3 = rot(half_w, -half_h)
        chevron_color = palette.color(ColorRole.MUTED)
        if self.show_focus_ring or open_progress > 0:
            chevron_color = palette.color(ColorRole.PRIMARY)
        paint_capsule_line(layer, x1, y1, x2, y2, SELECT_CHEVRON_STROKE, chevron_color, 1.0)
        paint_capsule_line(layer, x2, y2, x3, y3, SELECT_CHEVRON_STROKE, chevron_color, 1.0)

        if self.show_focus_ring:
            paint_focus_ring(
                layer, shape, float(self.effective_radius(RadiusShape.CONTROL)), accent
            )

    def draw_menu(self, dst: Optional[Canvas]) -> None:
        """Paint the dropdown list onto its own floating surface at MenuBounds."""
        if dst is None or not self.options:
            return
        progress = self.effective_open_progress()
        if progress <= 0:
            return
        menu = self.menu_bounds()
        if menu.w <= 0 or menu.h <= 0:
            return
        layer = Canvas(menu.w, menu.h)
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        mode = theme.theme_mode
        radius = float(self.effective_radius(RadiusShape.CONTROL))
        shape = Rect(0, 0, menu.w, menu.h).inset(CONTROL_CHROME)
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

        rows_visible = self.visible_row_count()
        start_row = 0
        focus_index = self.highlighted_index
        if focus_index < 0:
            focus_index = self.selected_index
        if focus_index >= rows_visible:
            start_row = focus_index - rows_visible + 1
        if start_row + rows_visible > len(self.options):
            start_row = max(0, len(self.options) - rows_visible)
        row_x = shape.x + SELECT_MENU_PADDING
        row_width = max(0, shape.w - SELECT_MENU_PADDING * 2)
        row_radius = min(
            float(self.effective_radius(RadiusShape.MICRO)),
            float(SELECT_ROW_HEIGHT) / 2.0,
        )
        hover_alpha = min(1.0, style.hover_opacity * SELECT_HOVER_OVERLAY_SCALE)
        for row in range(rows_visible):
            index = start_row + row
            if index >= len(self.options):
                break
            option = self.options[index]
            row_y = shape.y + SELECT_MENU_PADDING + row * SELECT_ROW_HEIGHT
            row_rect = Rect(row_x, row_y, row_width, SELECT_ROW_HEIGHT)
            if row_width <= 0:
                continue
            selected = index == self.selected_index
            highlighted = index == self.highlighted_index and not option.disabled
            if selected:
                fill_masked(
                    layer,
                    row_rect,
                    row_radius,
                    with_alpha(palette.color(ColorRole.PRIMARY), SELECT_SELECTED_ROW_TINT_ALPHA),
                )
            if highlighted:
                fill_masked(
                    layer,
                    row_rect,
                    row_radius,
                    with_alpha(palette.color(ColorRole.MIST), hover_alpha),
                )
            if selected:
                bar_y = row_y + (SELECT_ROW_HEIGHT - SELECT_SELECTED_BAR_HEIGHT) // 2
                bar = Rect(
                    row_x + SELECT_SELECTED_BAR_INSET,
                    bar_y,
                    SELECT_SELECTED_BAR_WIDTH,
                    SELECT_SELECTED_BAR_HEIGHT,
                )
                fill_masked(
                    layer,
                    bar,
                    float(SELECT_SELECTED_BAR_WIDTH) / 2.0,
                    palette.color(ColorRole.PRIMARY),
                )
            if option.disabled:
                text_color = with_alpha(
                    palette.color(ColorRole.MUTED), SELECT_DISABLED_OPTION_ALPHA
                )
            elif selected:
                text_color = palette.color(ColorRole.PRIMARY)
            else:
                text_color = palette.color(ColorRole.TEXT)
            text_x = row_x + SELECT_TEXT_LEFT_INSET
            text_w = max(0, row_width - SELECT_TEXT_LEFT_INSET - SELECT_ITEM_RIGHT_PADDING)
            if text_w > 0 and option.label != "":
                draw_text_left(
                    layer,
                    fit_text_width(option.label, TypographyRole.CONTROL.size, text_w),
                    TypographyRole.CONTROL.size,
                    text_color,
                    text_x,
                    Rect(row_x, row_y, row_width, SELECT_ROW_HEIGHT),
                    True,
                )

        alpha = progress
        if self.disabled:
            alpha *= DISABLED_ALPHA
        offset_y = -round_go(SELECT_MENU_OFFSET_Y * (1.0 - progress))
        dest = Rect(menu.x, menu.y + offset_y, menu.w, menu.h)
        dst.composite_layer(dest.x, dest.y, layer, alpha)


# Go-style aliases kept for cross-platform documentation parity.
NewTextField = AetherTextField
NewTextArea = AetherTextArea
NewSelect = AetherSelect
