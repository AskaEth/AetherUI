# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Side drawer: AetherDrawer with wrapped title/body and right-aligned footer actions.

Open/OpenProgress drive the slide displacement and opacity transition; reduced motion
helpers jump straight to the terminal state. The root surface follows ContainerMode (OFF
by default: header, body, close button and footer actions stay rendered) plus local
surface / transparency / radius / container overrides with PANEL corners and a float
shadow. No solid border and no inner shadow are drawn.
"""

from __future__ import annotations

from dataclasses import dataclass, field
from enum import IntEnum
from typing import Optional

from .color import clamp01, round_go, with_alpha
from .components import DISABLED_ALPHA, Component
from .content import paint_glass_button_shape, wrap_text_width
from .font import draw_text_left, fit_text_width, measure_text
from .render import (
    CARD_CHROME,
    Canvas,
    Rect,
    fill_masked,
    paint_capsule_line,
    paint_focus_ring,
    paint_glass_surface,
    paint_shadows,
)
from .surface import SurfaceStyle
from .theme import Theme
from .tokens import (
    SPACING,
    ButtonVariant,
    ColorRole,
    ContainerMode,
    RadiusShape,
    TypographyRole,
    shadows_float,
)

# Web --ae-drawer-width 380px (surface width including padding).
DRAWER_WIDTH = 380
# Web --ae-drawer-gap 16px between header, body and footer.
DRAWER_GAP = SPACING[3]
# Web .ae-drawer-header column gap 12px.
DRAWER_HEADER_GAP = SPACING[2]
# Web .ae-drawer-header row gap 8px.
DRAWER_HEADER_ROW_GAP = SPACING[1]
# Web .ae-drawer-footer gap 8px.
DRAWER_FOOTER_GAP = SPACING[1]
# Web .ae-drawer-header title 1.125rem (18px) line-height 1.3 (24px).
DRAWER_TITLE_FONT_SIZE = 18
DRAWER_TITLE_LINE_HEIGHT = 24
# Body text reuses the shared body typography role.
DRAWER_BODY_FONT_SIZE = TypographyRole.BODY.size
DRAWER_BODY_LINE_HEIGHT = TypographyRole.BODY.line_height
# tokens.spacing[4] (24): visible close button hit target.
DRAWER_CLOSE_SIZE = SPACING[4]
# Close glyph bounding size and stroke width match the dialog close button.
DRAWER_CLOSE_ICON_SIZE = 10.0
DRAWER_CLOSE_STROKE = 1.8
# Footer action button shapes reuse the compact content-action metrics.
DRAWER_ACTION_PADDING_H = SPACING[3]
DRAWER_MIN_ACTION_WIDTH = SPACING[6]
DRAWER_DISABLED_OPACITY = DISABLED_ALPHA


class DrawerSide(IntEnum):
    """Which edge the drawer slides in from (Web defaults to the right edge)."""

    RIGHT = 0
    LEFT = 1

    @property
    def key(self) -> str:
        return "left" if self == DrawerSide.LEFT else "right"


def drawer_side_from_key(key: str) -> DrawerSide:
    if str(key).strip().lower() == "left":
        return DrawerSide.LEFT
    return DrawerSide.RIGHT


@dataclass
class DrawerAction:
    """One footer action button shape rendered in the drawer footer."""

    label: str = ""
    variant: ButtonVariant = ButtonVariant.PRIMARY


@dataclass
class _DrawerFooterRow:
    indices: list = field(default_factory=list)
    widths: list = field(default_factory=list)
    width: int = 0
    height: int = 0
    offset_y: int = 0


@dataclass
class _DrawerLayout:
    shape: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    inset: int = 0
    content_x: int = 0
    content_width: int = 0
    header: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    title: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    close: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    body: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    footer: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    actions: list = field(default_factory=list)
    title_lines: list = field(default_factory=list)
    body_lines: list = field(default_factory=list)
    footer_rows: list = field(default_factory=list)
    total_height: int = 0


class AetherDrawer(Component):
    """Side drawer panel with wrapped title/body, close button and footer actions."""

    def __init__(
        self,
        theme: Optional[Theme] = None,
        title: str = "",
        body: str = "",
    ):
        super().__init__(theme)
        self.title = title
        self.body = body
        self.side = DrawerSide.RIGHT
        self.footer_actions = []
        self.open = True
        self.open_progress = 1.0
        self.hovered = False
        self.pressed = False
        self.disabled = False
        self.show_focus_ring = False
        self.rect = Rect(0, 0, 0, 0)

    def add_footer_action(self, label: str, variant: ButtonVariant = ButtonVariant.PRIMARY) -> int:
        self.footer_actions.append(DrawerAction(label=label, variant=variant))
        return len(self.footer_actions) - 1

    def clear_footer_actions(self) -> None:
        self.footer_actions = []

    def footer_action_count(self) -> int:
        return len(self.footer_actions)

    def set_side(self, side) -> None:
        if isinstance(side, str):
            resolved = drawer_side_from_key(side)
        elif isinstance(side, DrawerSide):
            resolved = side
        else:
            try:
                resolved = DrawerSide(int(side))
            except (TypeError, ValueError):
                resolved = DrawerSide.RIGHT
        if resolved != DrawerSide.LEFT:
            resolved = DrawerSide.RIGHT
        self.side = resolved

    def set_open(self, open_value: bool) -> None:
        self.open = bool(open_value)
        self.open_progress = 1.0 if self.open else 0.0

    def show(self) -> None:
        self.set_open(True)

    def hide(self) -> None:
        self.set_open(False)

    def start_open(self) -> None:
        self.open = True
        if self.theme.reduced_motion:
            self.open_progress = 1.0

    def start_close(self) -> None:
        self.open = False
        if self.theme.reduced_motion:
            self.open_progress = 0.0

    def set_open_progress(self, progress: float) -> None:
        self.open_progress = clamp01(progress)

    def accessible_name(self) -> str:
        trimmed = str(self.title).strip()
        return trimmed if trimmed != "" else "Drawer"

    def accessible_description(self) -> str:
        return "Aether drawer"

    def close_accessible_name(self) -> str:
        trimmed = str(self.title).strip()
        if trimmed != "":
            return "Close " + trimmed
        return "Close drawer"

    def close_accessible_description(self) -> str:
        return "Aether drawer close button"

    def action_width(self, action: DrawerAction) -> int:
        w, _ = measure_text(action.label, TypographyRole.CONTROL.size)
        if TypographyRole.CONTROL.weight >= 600 and w > 0:
            w += 1
        return max(DRAWER_MIN_ACTION_WIDTH, w + DRAWER_ACTION_PADDING_H * 2)

    def action_height(self) -> int:
        return self.theme.density.control_height

    def footer_rows(self, content_width: int):
        if not self.footer_actions or content_width <= 0:
            return [], 0
        gap = DRAWER_FOOTER_GAP
        action_h = self.action_height()
        rows = []
        for index, action in enumerate(self.footer_actions):
            w = min(max(1, self.action_width(action)), content_width)
            if not rows or (
                rows[-1].width > 0 and rows[-1].width + gap + w > content_width
            ):
                rows.append(_DrawerFooterRow(height=action_h))
            row = rows[-1]
            row.indices.append(index)
            row.widths.append(w)
            if len(row.indices) > 1:
                row.width += gap
            row.width += w
            if action_h > row.height:
                row.height = action_h
        total = 0
        for index, row in enumerate(rows):
            if index > 0:
                total += gap
            row.offset_y = total
            total += row.height
        return rows, total

    def layout_for(self, width: int, height: int, flexible: bool) -> _DrawerLayout:
        layout = _DrawerLayout()
        if width <= 0:
            return layout
        padding = self.theme.density.card_padding
        inset = CARD_CHROME + padding
        content_width = max(0, width - inset * 2)
        layout.inset = inset
        layout.content_x = inset
        layout.content_width = content_width
        if height > 0:
            layout.shape = Rect(0, 0, width, height).inset(CARD_CHROME)

        header_y = inset
        title_width = max(0, content_width - DRAWER_CLOSE_SIZE - DRAWER_HEADER_GAP)
        title_height = 0
        if content_width > 0 and self.title != "" and title_width > 0:
            layout.title_lines = wrap_text_width(
                self.title, DRAWER_TITLE_FONT_SIZE, title_width, True
            )
            title_height = len(layout.title_lines) * DRAWER_TITLE_LINE_HEIGHT
        header_height = max(title_height, DRAWER_CLOSE_SIZE)
        layout.header = Rect(inset, header_y, content_width, header_height)
        if title_height > 0:
            layout.title = Rect(inset, header_y, title_width, title_height)
        layout.close = Rect(
            inset + content_width - DRAWER_CLOSE_SIZE,
            header_y + (header_height - DRAWER_CLOSE_SIZE) // 2,
            DRAWER_CLOSE_SIZE,
            DRAWER_CLOSE_SIZE,
        )

        rows, footer_height = self.footer_rows(content_width)
        layout.footer_rows = rows

        def place_footer(footer_y: int) -> None:
            if footer_height <= 0:
                return
            layout.footer = Rect(inset, footer_y, content_width, footer_height)
            layout.actions = [Rect(0, 0, 0, 0) for _ in self.footer_actions]
            action_h = self.action_height()
            gap = DRAWER_FOOTER_GAP
            for row in rows:
                row_x = inset + max(0, content_width - row.width)
                y = footer_y + row.offset_y
                cursor = row_x
                for slot, action_index in enumerate(row.indices):
                    w = row.widths[slot]
                    h = action_h
                    if row.height > 0 and h > row.height:
                        h = row.height
                    layout.actions[action_index] = Rect(cursor, y, w, h)
                    cursor += w + gap

        def body_wrapped():
            if self.body == "" or content_width <= 0:
                return []
            return wrap_text_width(
                self.body, DRAWER_BODY_FONT_SIZE, content_width, False
            )

        if flexible and height > 0:
            inner_bottom = max(header_y + header_height, height - inset)
            footer_y = -1
            if footer_height > 0:
                footer_y = inner_bottom - footer_height
                place_footer(footer_y)
            if self.body != "":
                top = header_y + header_height + DRAWER_GAP
                bottom = inner_bottom
                if footer_y >= 0:
                    bottom = footer_y - DRAWER_GAP
                body_height = max(0, bottom - top)
                if body_height > 0:
                    layout.body = Rect(inset, top, content_width, body_height)
                    layout.body_lines = body_wrapped()
            layout.total_height = height
            return layout

        y = header_y + header_height
        if self.body != "":
            lines = body_wrapped()
            if lines:
                y += DRAWER_GAP
                body_height = len(lines) * DRAWER_BODY_LINE_HEIGHT
                layout.body = Rect(inset, y, content_width, body_height)
                layout.body_lines = lines
                y += body_height
        if footer_height > 0:
            y += DRAWER_GAP
            place_footer(y)
            y += footer_height
        layout.total_height = y + inset
        return layout

    def content_preferred_width(self) -> int:
        width = 0
        for action in self.footer_actions:
            w = self.action_width(action)
            if w > width:
                width = w
        return width

    def preferred_size(self):
        padding = self.theme.density.card_padding
        surface_width = max(DRAWER_WIDTH, self.content_preferred_width() + padding * 2)
        width = surface_width + CARD_CHROME * 2
        layout = self.layout_for(width, 0, False)
        return width, layout.total_height

    def effective_size(self):
        if self.rect.w <= 0 or self.rect.h <= 0:
            return self.preferred_size()
        return self.rect.w, self.rect.h

    def final_layout(self) -> _DrawerLayout:
        w, h = self.effective_size()
        return self.layout_for(w, h, True)

    def drawer_bounds(self) -> Rect:
        return self.final_layout().shape

    def header_bounds(self) -> Rect:
        return self.final_layout().header

    def title_bounds(self) -> Rect:
        return self.final_layout().title

    def body_bounds(self) -> Rect:
        return self.final_layout().body

    def footer_bounds(self) -> Rect:
        return self.final_layout().footer

    def footer_action_bounds(self, index: int) -> Rect:
        layout = self.final_layout()
        if index < 0 or index >= len(layout.actions):
            return Rect(0, 0, 0, 0)
        return layout.actions[index]

    def close_bounds(self) -> Rect:
        return self.final_layout().close

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        progress = clamp01(self.open_progress)
        if progress <= 0:
            return
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint(layer)
        offset = 0
        if progress < 1:
            shift = round_go(float(self.rect.w) * (1.0 - progress))
            if self.side == DrawerSide.LEFT:
                offset = -shift
            else:
                offset = shift
        alpha = progress
        if self.disabled:
            alpha *= DRAWER_DISABLED_OPACITY
        dest_x = self.rect.x + offset
        if alpha >= 0.999:
            dst.composite_layer(dest_x, self.rect.y, layer)
        else:
            dst.composite_layer(dest_x, self.rect.y, layer, alpha)

    def _paint(self, layer: Canvas) -> None:
        layout = self.layout_for(self.rect.w, self.rect.h, True)
        if layout.shape.w <= 0 or layout.shape.h <= 0:
            return
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        if self.effective_container_mode() == ContainerMode.ON:
            radius = float(self.effective_radius(RadiusShape.PANEL))
            paint_shadows(layer, layout.shape, radius, shadows_float(theme.theme_mode))
            paint_glass_surface(
                layer,
                layout.shape,
                radius,
                theme,
                style,
                palette.color(ColorRole.SURFACE),
                palette.color(ColorRole.MIST),
                palette.color(ColorRole.PEACH),
                style.fill_opacity,
                True,
            )
        self._paint_title(layer, layout, palette)
        self._paint_body(layer, layout, palette)
        self._paint_close(layer, layout, style, palette)
        self._paint_footer(layer, layout, style, palette, theme)

    def _paint_title(self, layer: Canvas, layout: _DrawerLayout, palette) -> None:
        if not layout.title_lines or layout.title.w <= 0:
            return
        text_color = palette.color(ColorRole.TEXT)
        for index, line in enumerate(layout.title_lines):
            line_rect = Rect(
                layout.title.x,
                layout.title.y + index * DRAWER_TITLE_LINE_HEIGHT,
                layout.title.w,
                DRAWER_TITLE_LINE_HEIGHT,
            )
            fitted = fit_text_width(line, DRAWER_TITLE_FONT_SIZE, layout.title.w)
            if fitted == "":
                continue
            draw_text_left(
                layer,
                fitted,
                DRAWER_TITLE_FONT_SIZE,
                text_color,
                layout.title.x,
                line_rect,
                True,
            )

    def _paint_body(self, layer: Canvas, layout: _DrawerLayout, palette) -> None:
        if not layout.body_lines or layout.body.w <= 0 or layout.body.h <= 0:
            return
        text_color = palette.color(ColorRole.TEXT)
        bottom = layout.body.y + layout.body.h
        for index, line in enumerate(layout.body_lines):
            line_y = layout.body.y + index * DRAWER_BODY_LINE_HEIGHT
            if line_y + DRAWER_BODY_LINE_HEIGHT > bottom:
                break
            line_rect = Rect(
                layout.body.x, line_y, layout.body.w, DRAWER_BODY_LINE_HEIGHT
            )
            fitted = fit_text_width(line, DRAWER_BODY_FONT_SIZE, layout.body.w)
            if fitted == "":
                continue
            draw_text_left(
                layer,
                fitted,
                DRAWER_BODY_FONT_SIZE,
                text_color,
                layout.body.x,
                line_rect,
                False,
            )

    def _paint_close(
        self,
        layer: Canvas,
        layout: _DrawerLayout,
        style: SurfaceStyle,
        palette,
    ) -> None:
        rect = layout.close
        if rect.w <= 0 or rect.h <= 0:
            return
        radius = float(self.effective_radius(RadiusShape.MICRO))
        hovered = not self.disabled and (self.hovered or self.pressed)
        if hovered:
            alpha = style.pressed_overlay_opacity if self.pressed else style.hover_opacity
            fill_masked(
                layer,
                rect,
                radius,
                with_alpha(palette.color(ColorRole.MIST), alpha),
            )
        cx = float(rect.x) + float(rect.w) / 2.0
        cy = float(rect.y) + float(rect.h) / 2.0
        half = DRAWER_CLOSE_ICON_SIZE / 2.0
        glyph = palette.color(ColorRole.MUTED)
        if hovered:
            glyph = palette.color(ColorRole.PRIMARY)
        paint_capsule_line(
            layer,
            cx - half,
            cy - half,
            cx + half,
            cy + half,
            DRAWER_CLOSE_STROKE,
            glyph,
            1.0,
        )
        paint_capsule_line(
            layer,
            cx + half,
            cy - half,
            cx - half,
            cy + half,
            DRAWER_CLOSE_STROKE,
            glyph,
            1.0,
        )
        if self.show_focus_ring:
            paint_focus_ring(layer, rect, radius, palette.color(ColorRole.PRIMARY))

    def _paint_footer(
        self,
        layer: Canvas,
        layout: _DrawerLayout,
        style: SurfaceStyle,
        palette,
        theme: Theme,
    ) -> None:
        radius = float(self.effective_radius(RadiusShape.CONTROL))
        for index, rect in enumerate(layout.actions):
            if index >= len(self.footer_actions) or rect.w <= 0 or rect.h <= 0:
                continue
            action = self.footer_actions[index]
            paint_glass_button_shape(
                layer,
                rect,
                action.label,
                action.variant,
                style,
                palette,
                theme,
                radius,
            )


# Go-style alias kept for cross-platform documentation parity.
NewDrawer = AetherDrawer
