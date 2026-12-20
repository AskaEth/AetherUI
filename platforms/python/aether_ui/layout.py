# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Layout shells: shared AetherLayoutShell plus topbar, bottombar and sidebar.

Metrics mirror the Web .ae-topbar / .ae-bottombar / .ae-sidebar rules and the Go/JVM
layout shells. Children are lightweight LayoutChild items with label/width/height and a
computed local Rect. The shell surface follows ContainerMode (OFF by default: no
background, wash or shadow while child layout and child labels stay rendered) plus local
surface / transparency / radius / container overrides. No solid border and no inner
shadow are drawn; the shadow is one-way directional (bottom-right).
"""

from __future__ import annotations

from dataclasses import dataclass, field
from typing import Optional

from .components import Component
from .font import draw_text_centered, fit_text_width, measure_text
from .render import CARD_CHROME, Canvas, Rect, paint_glass_surface, paint_shadows
from .theme import Theme
from .tokens import (
    COLOR_ROLE_COUNT,
    SPACING,
    ColorRole,
    ContainerMode,
    RadiusShape,
    TypographyRole,
    shadows,
    tint_pair,
)

# tokens.spacing[2] = 12: default gap between shell children.
SHELL_DEFAULT_GAP = SPACING[2]
# tokens.spacing[2] = 12: top/bottom bar block padding.
SHELL_BAR_PADDING_BLOCK = SPACING[2]
# tokens.spacing[3] = 16: top/bottom bar inline padding.
SHELL_BAR_PADDING_INLINE = SPACING[3]
# tokens.spacing[3] = 16: sidebar block and inline padding.
SHELL_SIDEBAR_PADDING = SPACING[3]
# Web .ae-topbar / .ae-bottombar min-height 56px (tokens.spacing[6] + tokens.spacing[1]).
SHELL_BAR_MIN_HEIGHT = SPACING[6] + SPACING[1]
# Web --ae-sidebar-width 264px (tokens.spacing[6] * 5 + tokens.spacing[4]).
SHELL_SIDEBAR_DEFAULT_WIDTH = SPACING[6] * 5 + SPACING[4]
# tokens.spacing[6] = 48: minimum default child width.
SHELL_CHILD_MIN_WIDTH = SPACING[6]
# tokens.spacing[2] = 12: default child horizontal padding.
SHELL_CHILD_PADDING = SPACING[2]


@dataclass
class LayoutChild:
    """One lightweight item held by a layout shell.

    Width/height are preferred sizes; zero falls back to the measured label width or the
    density control height. Rect is the computed placement relative to the shell rect.
    """

    label: str = ""
    width: int = 0
    height: int = 0
    rect: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))


def _coerce_color_role(value, fallback: ColorRole) -> ColorRole:
    try:
        role = value if isinstance(value, ColorRole) else ColorRole(int(value))
    except (TypeError, ValueError):
        return fallback
    if 0 <= int(role) < COLOR_ROLE_COUNT:
        return role
    return fallback


class AetherLayoutShell(Component):
    """Shared base for AetherTopbar, AetherBottombar and AetherSidebar.

    The shell owns children, padding, gap, tint pair and the optional container surface
    (PANEL radius, directional shadow, glass fill). ContainerMode defaults to OFF; when
    off the shell paints no background, wash, blur or shadow but keeps child layout,
    child labels and every state field.
    """

    def __init__(self, theme: Optional[Theme] = None, vertical: bool = False):
        super().__init__(theme)
        self.tint: ColorRole = ColorRole.MIST
        self.pair: ColorRole = tint_pair(ColorRole.MIST)
        self.children = []
        self.gap = SHELL_DEFAULT_GAP
        self.padding_block = 0
        self.padding_inline = 0
        self.min_height = 0
        self.sidebar_width = 0
        self.rect = Rect(0, 0, 0, 0)
        self._vertical = bool(vertical)
        if self._vertical:
            self.padding_block = SHELL_SIDEBAR_PADDING
            self.padding_inline = SHELL_SIDEBAR_PADDING
            self.sidebar_width = SHELL_SIDEBAR_DEFAULT_WIDTH
        else:
            self.padding_block = SHELL_BAR_PADDING_BLOCK
            self.padding_inline = SHELL_BAR_PADDING_INLINE
            self.min_height = SHELL_BAR_MIN_HEIGHT

    def set_tint(self, tint: ColorRole) -> None:
        self.tint = tint
        self.pair = tint_pair(tint)

    def set_tint_pair(self, tint: ColorRole, pair: ColorRole) -> None:
        self.tint = tint
        self.pair = pair

    def set_gap(self, gap: int) -> None:
        self.gap = max(0, int(gap))

    def set_padding(self, block: int, inline: int) -> None:
        self.padding_block = max(0, int(block))
        self.padding_inline = max(0, int(inline))

    def set_min_height(self, height: int) -> None:
        self.min_height = max(0, int(height))

    def set_sidebar_width(self, width: int) -> None:
        self.sidebar_width = max(0, int(width))

    def add_child(self, label: str, width: int = 0, height: int = 0) -> int:
        self.children.append(LayoutChild(label=label, width=width, height=height))
        return len(self.children) - 1

    def child_count(self) -> int:
        return len(self.children)

    def effective_gap(self) -> int:
        return max(0, int(self.gap))

    def effective_pad_block(self) -> int:
        return max(0, int(self.padding_block))

    def effective_pad_inline(self) -> int:
        return max(0, int(self.padding_inline))

    def effective_child_size(self, child: LayoutChild):
        w, h = int(child.width), int(child.height)
        if w <= 0:
            w = SHELL_CHILD_MIN_WIDTH
            if child.label != "":
                tw, _ = measure_text(child.label, TypographyRole.CONTROL.size)
                if TypographyRole.CONTROL.weight >= 600:
                    tw += 1
                w = max(SHELL_CHILD_MIN_WIDTH, tw + SHELL_CHILD_PADDING * 2)
        if h <= 0:
            h = self.theme.density.control_height
        return w, h

    def effective_size(self):
        if self.rect.w <= 0 or self.rect.h <= 0:
            return self.preferred_size()
        return self.rect.w, self.rect.h

    def preferred_size(self):
        pad_b = self.effective_pad_block()
        pad_i = self.effective_pad_inline()
        gap = self.effective_gap()
        if self._vertical:
            max_w = 0
            content_h = 0
            for index, child in enumerate(self.children):
                w, h = self.effective_child_size(child)
                if w > max_w:
                    max_w = w
                if index > 0:
                    content_h += gap
                content_h += h
            surface_w = max(max(0, int(self.sidebar_width)), max_w + pad_i * 2)
            surface_h = max(max(0, int(self.min_height)), content_h + pad_b * 2)
            return surface_w + CARD_CHROME * 2, surface_h + CARD_CHROME * 2
        content_w = 0
        content_h = 0
        for index, child in enumerate(self.children):
            w, h = self.effective_child_size(child)
            if index > 0:
                content_w += gap
            content_w += w
            if h > content_h:
                content_h = h
        surface_w = content_w + pad_i * 2
        surface_h = max(max(0, int(self.min_height)), content_h + pad_b * 2)
        return surface_w + CARD_CHROME * 2, surface_h + CARD_CHROME * 2

    def layout_children(self, width: int, height: int):
        rects = [Rect(0, 0, 0, 0) for _ in self.children]
        if width <= 0 or height <= 0 or not self.children:
            return rects
        shape = Rect(0, 0, width, height).inset(CARD_CHROME)
        if shape.w <= 0 or shape.h <= 0:
            return rects
        pad_b = self.effective_pad_block()
        pad_i = self.effective_pad_inline()
        gap = self.effective_gap()
        avail_w = max(0, shape.w - pad_i * 2)
        avail_h = max(0, shape.h - pad_b * 2)
        sizes = [self.effective_child_size(child) for child in self.children]
        if self._vertical:
            y = shape.y + pad_b
            for index, (_, h) in enumerate(sizes):
                rects[index] = Rect(shape.x + pad_i, y, avail_w, h)
                y += h + gap
            for index, rect in enumerate(rects):
                self.children[index].rect = rect
            return rects

        rows = []
        for index, (w, h) in enumerate(sizes):
            if not rows:
                rows.append([index, 1, w, h])
                continue
            current = rows[-1]
            if current[2] + gap + w > avail_w:
                rows.append([index, 1, w, h])
                continue
            current[2] += gap + w
            current[1] += 1
            if h > current[3]:
                current[3] = h
        total_h = 0
        for index, row in enumerate(rows):
            if index > 0:
                total_h += gap
            total_h += row[3]
        y = shape.y + pad_b + max(0, (avail_h - total_h) // 2)
        for index, row in enumerate(rows):
            if index > 0:
                y += gap
            start_x = shape.x + pad_i
            if row[2] <= avail_w:
                start_x = shape.x + pad_i + (avail_w - row[2]) // 2
            x = start_x
            for slot in range(row[1]):
                child_index = row[0] + slot
                w, h = sizes[child_index]
                rects[child_index] = Rect(x, y + max(0, (row[3] - h) // 2), w, h)
                x += w + gap
            y += row[3]
        for index, rect in enumerate(rects):
            self.children[index].rect = rect
        return rects

    def child_bounds(self):
        w, h = self.effective_size()
        return list(self.layout_children(w, h))

    def child_bounds_at(self, index: int) -> Rect:
        bounds = self.child_bounds()
        if index < 0 or index >= len(bounds):
            return Rect(0, 0, 0, 0)
        return bounds[index]

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        shape = Rect(0, 0, self.rect.w, self.rect.h).inset(CARD_CHROME)
        if shape.w <= 0 or shape.h <= 0:
            return
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        radius = float(self.effective_radius(RadiusShape.PANEL))
        if self.effective_container_mode() == ContainerMode.ON:
            paint_shadows(layer, shape, radius, shadows(theme.theme_mode))
            tint = _coerce_color_role(self.tint, ColorRole.MIST)
            pair = _coerce_color_role(self.pair, tint_pair(tint))
            paint_glass_surface(
                layer,
                shape,
                radius,
                theme,
                style,
                palette.color(ColorRole.SURFACE),
                palette.color(tint),
                palette.color(pair),
                style.fill_opacity,
                True,
            )
        rects = self.layout_children(self.rect.w, self.rect.h)
        text_color = palette.color(ColorRole.TEXT)
        for index, child in enumerate(self.children):
            if child.label == "" or index >= len(rects):
                continue
            rect = rects[index]
            text_w = max(0, rect.w - SPACING[0])
            if text_w <= 0 or rect.h <= 0:
                continue
            fitted = fit_text_width(child.label, TypographyRole.CONTROL.size, text_w)
            if fitted == "":
                continue
            draw_text_centered(
                layer,
                fitted,
                TypographyRole.CONTROL.size,
                text_color,
                rect,
                TypographyRole.CONTROL.weight >= 600,
            )
        dst.composite_layer(self.rect.x, self.rect.y, layer)


class AetherTopbar(AetherLayoutShell):
    """Horizontal, wrapping, centered layout shell aligned with Web .ae-topbar."""

    def __init__(self, theme: Optional[Theme] = None):
        super().__init__(theme, vertical=False)


class AetherBottombar(AetherLayoutShell):
    """Horizontal, wrapping, centered layout shell aligned with Web .ae-bottombar."""

    def __init__(self, theme: Optional[Theme] = None):
        super().__init__(theme, vertical=False)


class AetherSidebar(AetherLayoutShell):
    """Vertical stacked layout shell aligned with Web .ae-sidebar."""

    def __init__(self, theme: Optional[Theme] = None):
        super().__init__(theme, vertical=True)


# Go-style aliases kept for cross-platform documentation parity.
NewTopbar = AetherTopbar
NewBottombar = AetherBottombar
NewSidebar = AetherSidebar
