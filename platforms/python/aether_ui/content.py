# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Content components: empty state, stat card, summary panel and detail header.

Every component embeds Component so local surface/transparency/radius/container overrides
win over the theme. Root container shells follow ContainerMode (default OFF: the shell is
not painted while icons, copy, covers and actions stay rendered). States and transition
progress fields are host-driven; no event loop or animation timer is embedded. No solid
border and no inner shadow are drawn; shadows are outward-only and directional.
"""

from __future__ import annotations

import math
from dataclasses import dataclass, field
from enum import IntEnum
from typing import Optional

from .color import Color, clamp01, round_go, with_alpha
from .components import Component
from .font import (
    draw_text,
    draw_text_centered,
    draw_text_left,
    fit_text_width,
    measure_text,
    text_scale,
)
from .render import (
    CARD_CHROME,
    Canvas,
    Rect,
    _blend,
    fill_masked,
    paint_capsule_line,
    paint_circle,
    paint_glass_surface,
    paint_shadows,
    paint_soft_shadow,
    rounded_mask_coverage,
)
from .surface import SurfaceStyle
from .theme import Theme
from .tokens import (
    SPACING,
    ButtonVariant,
    ColorRole,
    ContainerMode,
    RadiusShape,
    ShadowSpec,
    ThemeMode,
    TypographyRole,
    shadow_directional,
    shadows,
)


class StatusTone(IntEnum):
    """Semantic tone for content components (mirrors Go StatusTone)."""

    NEUTRAL = 0
    SUCCESS = 1
    WARNING = 2
    DANGER = 3

    @property
    def key(self) -> str:
        return ("neutral", "success", "warning", "danger")[int(self)]

    @classmethod
    def from_key(cls, key: str) -> "StatusTone":
        return status_tone_from_key(key)


def status_tone_from_key(key: str) -> StatusTone:
    folded = str(key).strip().lower()
    if folded == "success":
        return StatusTone.SUCCESS
    if folded == "warning":
        return StatusTone.WARNING
    if folded == "danger":
        return StatusTone.DANGER
    return StatusTone.NEUTRAL


class EmptyStateIcon(IntEnum):
    """Decorative glyph inside the empty-state icon disc (mirrors Go EmptyStateIcon)."""

    INBOX = 0
    SEARCH = 1
    ALERT = 2
    CHECK = 3

    @property
    def key(self) -> str:
        return ("inbox", "search", "alert", "check")[int(self)]

    @classmethod
    def from_key(cls, key: str) -> "EmptyStateIcon":
        return empty_state_icon_from_key(key)


def empty_state_icon_from_key(key: str) -> EmptyStateIcon:
    folded = str(key).strip().lower()
    if folded == "search":
        return EmptyStateIcon.SEARCH
    if folded in ("alert", "warning", "danger"):
        return EmptyStateIcon.ALERT
    if folded in ("check", "success"):
        return EmptyStateIcon.CHECK
    return EmptyStateIcon.INBOX


@dataclass
class _ToneColors:
    text: Color
    soft: Color
    tint: Color
    pair: Color


def resolve_tone_colors(palette, tone: StatusTone) -> _ToneColors:
    """Map a semantic StatusTone onto text, soft fill and wash colours (mirrors Go)."""
    if tone == StatusTone.SUCCESS:
        return _ToneColors(
            palette.color(ColorRole.SUCCESS),
            palette.color(ColorRole.SUCCESS_SOFT),
            palette.color(ColorRole.MINT),
            palette.color(ColorRole.MINT),
        )
    if tone == StatusTone.WARNING:
        return _ToneColors(
            palette.color(ColorRole.WARNING),
            palette.color(ColorRole.WARNING_SOFT),
            palette.color(ColorRole.PEACH),
            palette.color(ColorRole.PEACH),
        )
    if tone == StatusTone.DANGER:
        return _ToneColors(
            palette.color(ColorRole.DANGER),
            palette.color(ColorRole.DANGER_SOFT),
            palette.color(ColorRole.DANGER_SOFT),
            palette.color(ColorRole.DANGER_SOFT),
        )
    return _ToneColors(
        palette.color(ColorRole.TEXT),
        palette.color(ColorRole.SOFT),
        palette.color(ColorRole.MIST),
        palette.color(ColorRole.PEACH),
    )


def _coerce_variant(variant) -> ButtonVariant:
    if isinstance(variant, ButtonVariant):
        return variant
    try:
        return ButtonVariant(int(variant))
    except (TypeError, ValueError):
        return ButtonVariant.PRIMARY


def draw_text_right(
    dst: Optional[Canvas],
    text: str,
    size: int,
    color: Color,
    rect: Rect,
    bold: bool = False,
) -> None:
    """Draw text right-aligned inside rect, vertically centred (mirrors Go drawTextRight)."""
    if dst is None or text == "" or rect.w <= 0:
        return
    w, h = measure_text(text, size)
    if bold and w > 0:
        w += 1
    x = rect.x + rect.w - w
    y = rect.y + int((rect.h - h) / 2)
    draw_text(dst, text, size, color, x, y, bold)


def wrap_text_width(text: str, size: int, max_width: int, bold: bool = False):
    """Wrap text to max_width with the bitmap font, preserving explicit newlines.

    Breaks on the last space when available and falls back to per-character wrapping for
    long tokens or non-ASCII placeholder glyphs (Go wrapTextWidth parity).
    """
    if not text or max_width <= 0:
        return []
    scale = text_scale(size)
    bold_extra = 1 if bold else 0

    def width_of_run(run: str) -> int:
        if not run:
            return 0
        return (len(run) * 6 - 1) * scale + bold_extra

    lines = []
    for paragraph in text.split("\n"):
        if paragraph == "":
            lines.append("")
            continue
        remaining = paragraph
        while remaining:
            fit = 0
            last_space = -1
            while fit < len(remaining):
                if width_of_run(remaining[: fit + 1]) > max_width and fit > 0:
                    break
                if remaining[fit] == " ":
                    last_space = fit
                fit += 1
            if fit >= len(remaining):
                lines.append(remaining)
                break
            break_at = fit
            if last_space > 0:
                break_at = last_space
            if break_at <= 0:
                break_at = 1
            lines.append(remaining[:break_at])
            next_index = break_at
            while next_index < len(remaining) and remaining[next_index] == " ":
                next_index += 1
            remaining = remaining[next_index:]
    return lines


def paint_glass_button_shape(
    dst: Optional[Canvas],
    rect: Rect,
    label: str,
    variant: ButtonVariant,
    style: SurfaceStyle,
    palette,
    theme: Theme,
    radius: float,
) -> None:
    """Compact self-contained action button shape (mirrors Go paintGlassButtonShape)."""
    if dst is None or rect.w <= 1 or rect.h <= 1:
        return
    paint_soft_shadow(dst, rect, radius, shadow_directional(theme.theme_mode))
    variant = _coerce_variant(variant)
    if variant == ButtonVariant.PRIMARY:
        base = palette.color(ColorRole.PRIMARY)
        text_color = palette.color(ColorRole.ON_PRIMARY)
        tint = base
        pair = base
        fill = style.action_opacity
    elif variant == ButtonVariant.DANGER:
        base = palette.color(ColorRole.DANGER)
        text_color = palette.color(ColorRole.ON_DANGER)
        tint = base
        pair = base
        fill = style.action_opacity
    else:
        base = palette.color(ColorRole.SURFACE)
        text_color = palette.color(ColorRole.TEXT)
        tint = palette.color(ColorRole.MIST)
        pair = palette.color(ColorRole.PEACH)
        fill = style.fill_opacity
    paint_glass_surface(dst, rect, radius, theme, style, base, tint, pair, fill, True)
    if label != "":
        fitted = fit_text_width(label, TypographyRole.CONTROL.size, max(0, rect.w - 16))
        draw_text_centered(
            dst,
            fitted,
            TypographyRole.CONTROL.size,
            text_color,
            rect,
            TypographyRole.CONTROL.weight >= 600,
        )


def paint_ring(
    dst: Optional[Canvas],
    cx: float,
    cy: float,
    radius: float,
    thickness: float,
    color: Color,
    alpha: float = 1.0,
) -> None:
    """Paint an anti-aliased circular outline (mirrors Go paintRing)."""
    if dst is None or radius <= 0 or thickness <= 0 or alpha <= 0 or color.a == 0:
        return
    half = thickness / 2.0
    min_x = max(0, int(math.floor(cx - radius - half - 1.0)))
    max_x = min(dst.width, int(math.ceil(cx + radius + half + 1.0)))
    min_y = max(0, int(math.floor(cy - radius - half - 1.0)))
    max_y = min(dst.height, int(math.ceil(cy + radius + half + 1.0)))
    factor = clamp01(alpha) * (color.a / 255.0)
    data = dst.data
    width = dst.width
    sr, sg, sb = color.r, color.g, color.b
    for y in range(min_y, max_y):
        py = y + 0.5
        for x in range(min_x, max_x):
            px = x + 0.5
            d = abs(math.hypot(px - cx, py - cy) - radius)
            cov = clamp01(half + 0.5 - d)
            if cov > 0.0:
                _blend(data, (y * width + x) * 4, sr, sg, sb, cov * factor)


def _point_in_polygon(px: float, py: float, points) -> bool:
    inside = False
    count = len(points)
    j = count - 1
    for i in range(count):
        xi, yi = points[i]
        xj, yj = points[j]
        if ((yi > py) != (yj > py)) and (
            px < (xj - xi) * (py - yi) / (yj - yi) + xi
        ):
            inside = not inside
        j = i
    return inside


def paint_polygon(
    dst: Optional[Canvas],
    points,
    color: Color,
    alpha: float,
) -> None:
    """Paint an anti-aliased polygon via 4x4 supersampling (mirrors Go paintPolygon)."""
    if dst is None or len(points) < 3 or alpha <= 0 or color.a == 0:
        return
    min_x = min(p[0] for p in points)
    max_x = max(p[0] for p in points)
    min_y = min(p[1] for p in points)
    max_y = max(p[1] for p in points)
    x0 = max(0, int(math.floor(min_x)))
    x1 = min(dst.width, int(math.ceil(max_x)))
    y0 = max(0, int(math.floor(min_y)))
    y1 = min(dst.height, int(math.ceil(max_y)))
    samples = 4
    total = float(samples * samples)
    factor = clamp01(alpha) * (color.a / 255.0)
    data = dst.data
    width = dst.width
    sr, sg, sb = color.r, color.g, color.b
    for y in range(y0, y1):
        for x in range(x0, x1):
            hits = 0
            for sy in range(samples):
                py = y + (sy + 0.5) / samples
                for sx in range(samples):
                    px = x + (sx + 0.5) / samples
                    if _point_in_polygon(px, py, points):
                        hits += 1
            if hits > 0:
                _blend(data, (y * width + x) * 4, sr, sg, sb, hits / total * factor)


def composite_masked_layer(
    dst: Optional[Canvas],
    x: int,
    y: int,
    src: Optional[Canvas],
    mask: bytes,
) -> None:
    """Composite src onto dst at (x, y) using an alpha coverage mask."""
    if dst is None or src is None or src.width <= 0 or src.height <= 0 or not mask:
        return
    ldata = src.data
    lwidth = src.width
    data = dst.data
    width = dst.width
    for yy in range(src.height):
        gy = y + yy
        if gy < 0 or gy >= dst.height:
            continue
        for xx in range(src.width):
            gx = x + xx
            if gx < 0 or gx >= dst.width:
                continue
            mi = yy * lwidth + xx
            cov = mask[mi]
            if not cov:
                continue
            si = mi * 4
            sa_byte = ldata[si + 3]
            if not sa_byte:
                continue
            sa = (sa_byte / 255.0) * (cov / 255.0)
            _blend(data, (gy * width + gx) * 4, ldata[si], ldata[si + 1], ldata[si + 2], sa)


# ---------------------------------------------------------------------------
# AetherEmptyState
# ---------------------------------------------------------------------------

# tokens.spacing[6] * 8 = 384: preferred content width (Web .ae-empty-state).
EMPTY_STATE_PREFERRED_WIDTH = SPACING[6] * 8
# tokens.spacing[6] = 48: Web --ae-state-icon-size default icon disc.
EMPTY_STATE_ICON_SIZE = SPACING[6]
# tokens.spacing[2] = 12: vertical gap between icon, title, description and actions.
EMPTY_STATE_GAP = SPACING[2]
# tokens.spacing[1] = 8: horizontal and wrapped-row gap between action buttons.
EMPTY_STATE_ACTION_GAP = SPACING[1]
# tokens.spacing[6] = 48: minimum action button width.
EMPTY_STATE_MIN_ACTION_WIDTH = SPACING[6]
# tokens.spacing[3] = 16: action button horizontal padding.
EMPTY_STATE_ACTION_PADDING_H = SPACING[3]
# Decorative glyph stroke width in logical pixels.
EMPTY_STATE_GLYPH_STROKE = 2.2


@dataclass
class EmptyStateAction:
    """Optional action button shape rendered in the empty-state action row."""

    label: str
    variant: ButtonVariant = ButtonVariant.PRIMARY


@dataclass
class _EmptyStateLayout:
    shape: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    content: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    icon: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    title: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    desc: list = field(default_factory=list)
    actions: list = field(default_factory=list)


class AetherEmptyState(Component):
    """Centred empty/error state with icon disc, title, multi-line copy and actions.

    The root surface follows ContainerMode (OFF by default: icon, copy and actions stay
    rendered) plus local overrides with PANEL corners. No solid border and no inner shadow
    are drawn.
    """

    def __init__(
        self,
        theme: Optional[Theme] = None,
        title: str = "",
        description: str = "",
    ):
        super().__init__(theme)
        self.title = title
        self.description = description
        self.icon = EmptyStateIcon.INBOX
        self.tone = StatusTone.NEUTRAL
        self.actions = []
        self.rect = Rect(0, 0, 0, 0)

    def add_action(self, label: str, variant: ButtonVariant = ButtonVariant.PRIMARY) -> int:
        self.actions.append(EmptyStateAction(label, _coerce_variant(variant)))
        return len(self.actions) - 1

    def description_lines(self):
        if self.description == "":
            return []
        return self.description.split("\n")

    def action_width(self, action: EmptyStateAction) -> int:
        w, _ = measure_text(action.label, TypographyRole.CONTROL.size)
        if TypographyRole.CONTROL.weight >= 600 and w > 0:
            w += 1
        return max(EMPTY_STATE_MIN_ACTION_WIDTH, w + EMPTY_STATE_ACTION_PADDING_H * 2)

    def action_height(self) -> int:
        if not self.actions:
            return 0
        return self.theme.density.control_height

    def action_rows(self, content_w: int):
        if not self.actions:
            return []
        rows = []
        current = []
        x = 0
        for index, action in enumerate(self.actions):
            w = self.action_width(action)
            if current and x + w > content_w:
                rows.append(current)
                current = []
                x = 0
            current.append(index)
            x += w + EMPTY_STATE_ACTION_GAP
        if current:
            rows.append(current)
        return rows

    def block_height(self, content_w: int) -> int:
        height = EMPTY_STATE_ICON_SIZE
        if self.title != "":
            height += EMPTY_STATE_GAP + TypographyRole.SECTION_TITLE.line_height
        lines = self.description_lines()
        if lines:
            height += EMPTY_STATE_GAP + len(lines) * TypographyRole.CONTROL.line_height
        rows = self.action_rows(content_w)
        if rows:
            height += (
                EMPTY_STATE_GAP
                + len(rows) * self.action_height()
                + (len(rows) - 1) * EMPTY_STATE_ACTION_GAP
            )
        return height

    def preferred_size(self):
        inset = CARD_CHROME + self.theme.density.card_padding
        content_w = EMPTY_STATE_PREFERRED_WIDTH
        if self.title != "":
            w, _ = measure_text(self.title, TypographyRole.SECTION_TITLE.size)
            if w > 0:
                if TypographyRole.SECTION_TITLE.weight >= 600:
                    w += 1
                if w > content_w:
                    content_w = w
        for line in self.description_lines():
            w, _ = measure_text(line, TypographyRole.CONTROL.size)
            if w > content_w:
                content_w = w
        if self.actions:
            row_w = 0
            for index, action in enumerate(self.actions):
                row_w += self.action_width(action)
                if index > 0:
                    row_w += EMPTY_STATE_ACTION_GAP
            if row_w > content_w:
                content_w = row_w
        if content_w < 1:
            content_w = 1
        content_h = self.block_height(content_w)
        return content_w + inset * 2, content_h + inset * 2

    def compute_layout(self, width: int, height: int) -> _EmptyStateLayout:
        layout = _EmptyStateLayout()
        if width <= 0 or height <= 0:
            return layout
        inset = CARD_CHROME + self.theme.density.card_padding
        layout.shape = Rect(0, 0, width, height).inset(CARD_CHROME)
        layout.content = Rect(
            inset, inset, max(0, width - inset * 2), max(0, height - inset * 2)
        )
        if layout.content.w <= 0 or layout.content.h <= 0:
            return layout
        block_h = self.block_height(layout.content.w)
        start_y = layout.content.y + max(0, (layout.content.h - block_h) // 2)
        icon_x = layout.content.x + max(0, (layout.content.w - EMPTY_STATE_ICON_SIZE) // 2)
        layout.icon = Rect(icon_x, start_y, EMPTY_STATE_ICON_SIZE, EMPTY_STATE_ICON_SIZE)
        y = start_y + EMPTY_STATE_ICON_SIZE
        if self.title != "":
            y += EMPTY_STATE_GAP
            layout.title = Rect(
                layout.content.x,
                y,
                layout.content.w,
                TypographyRole.SECTION_TITLE.line_height,
            )
            y += TypographyRole.SECTION_TITLE.line_height
        lines = self.description_lines()
        if lines:
            y += EMPTY_STATE_GAP
            for _ in lines:
                layout.desc.append(
                    Rect(
                        layout.content.x,
                        y,
                        layout.content.w,
                        TypographyRole.CONTROL.line_height,
                    )
                )
                y += TypographyRole.CONTROL.line_height
        rows = self.action_rows(layout.content.w)
        if rows:
            y += EMPTY_STATE_GAP
            action_h = self.action_height()
            for row in rows:
                row_w = 0
                for index, action_index in enumerate(row):
                    if index > 0:
                        row_w += EMPTY_STATE_ACTION_GAP
                    row_w += self.action_width(self.actions[action_index])
                x = layout.content.x + max(0, (layout.content.w - row_w) // 2)
                for action_index in row:
                    w = self.action_width(self.actions[action_index])
                    layout.actions.append(Rect(x, y, w, action_h))
                    x += w + EMPTY_STATE_ACTION_GAP
                y += action_h + EMPTY_STATE_ACTION_GAP
        return layout

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        layout = self.compute_layout(self.rect.w, self.rect.h)
        if layout.shape.w <= 0 or layout.shape.h <= 0 or layout.content.w <= 0:
            return
        if self.effective_container_mode() == ContainerMode.ON:
            radius = float(self.effective_radius(RadiusShape.PANEL))
            paint_shadows(layer, layout.shape, radius, shadows(theme.theme_mode))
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
        if layout.icon.w > 0 and layout.icon.h > 0:
            self._paint_icon(layer, layout.icon, style, palette)
        if self.title != "" and layout.title.w > 0:
            title_text = fit_text_width(
                self.title, TypographyRole.SECTION_TITLE.size, layout.title.w
            )
            draw_text_centered(
                layer,
                title_text,
                TypographyRole.SECTION_TITLE.size,
                palette.color(ColorRole.TEXT),
                layout.title,
                TypographyRole.SECTION_TITLE.weight >= 600,
            )
        lines = self.description_lines()
        for index, rect in enumerate(layout.desc):
            if index >= len(lines) or rect.w <= 0:
                continue
            line_text = fit_text_width(lines[index], TypographyRole.CONTROL.size, rect.w)
            draw_text_centered(
                layer,
                line_text,
                TypographyRole.CONTROL.size,
                palette.color(ColorRole.MUTED),
                rect,
                False,
            )
        radius = float(self.effective_radius(RadiusShape.CONTROL))
        for index, rect in enumerate(layout.actions):
            if index >= len(self.actions):
                break
            action = self.actions[index]
            paint_glass_button_shape(
                layer, rect, action.label, action.variant, style, palette, theme, radius
            )

    def _paint_icon(self, layer: Canvas, rect: Rect, style: SurfaceStyle, palette) -> None:
        theme = self.theme
        colors = resolve_tone_colors(palette, self.tone)
        glyph = colors.text
        base = colors.soft
        tint = colors.tint
        pair = colors.pair
        fill = style.status_opacity
        if self.tone == StatusTone.NEUTRAL:
            glyph = palette.color(ColorRole.ACCENT)
            base = palette.color(ColorRole.SOFT)
            fill = style.soft_opacity
        radius = float(min(rect.w, rect.h)) / 2.0
        paint_soft_shadow(layer, rect, radius, shadows(theme.theme_mode)[0])
        paint_glass_surface(
            layer, rect, radius, theme, style, base, tint, pair, fill, True
        )
        cx = float(rect.x) + float(rect.w) / 2.0
        cy = float(rect.y) + float(rect.h) / 2.0
        self._paint_glyph(layer, cx, cy, self.icon, glyph)

    @staticmethod
    def _paint_glyph(
        dst: Canvas, cx: float, cy: float, icon: EmptyStateIcon, color: Color
    ) -> None:
        stroke = EMPTY_STATE_GLYPH_STROKE
        if icon == EmptyStateIcon.SEARCH:
            paint_ring(dst, cx - 2, cy - 2, 7, stroke, color, 1.0)
            paint_capsule_line(dst, cx + 3, cy + 3, cx + 9, cy + 9, stroke, color, 1.0)
        elif icon == EmptyStateIcon.ALERT:
            paint_capsule_line(dst, cx, cy - 9, cx, cy + 1, stroke, color, 1.0)
            paint_circle(dst, cx, cy + 7, 1.6, color, 1.0)
        elif icon == EmptyStateIcon.CHECK:
            paint_capsule_line(dst, cx - 8, cy, cx - 2, cy + 6, stroke, color, 1.0)
            paint_capsule_line(dst, cx - 2, cy + 6, cx + 9, cy - 7, stroke, color, 1.0)
        else:
            paint_capsule_line(dst, cx - 9, cy - 4, cx - 4, cy + 5, stroke, color, 1.0)
            paint_capsule_line(dst, cx + 9, cy - 4, cx + 4, cy + 5, stroke, color, 1.0)
            paint_capsule_line(dst, cx - 4, cy + 5, cx + 4, cy + 5, stroke, color, 1.0)
            paint_capsule_line(dst, cx - 6, cy - 7, cx + 6, cy - 7, stroke, color, 1.0)


# ---------------------------------------------------------------------------
# AetherStat
# ---------------------------------------------------------------------------

# tokens.spacing[6] * 5 = 240: preferred content width (Web .ae-stat).
STAT_PREFERRED_WIDTH = SPACING[6] * 5
# tokens.spacing[4] = 24: Web trend pill min-height reference.
STAT_TREND_HEIGHT = SPACING[4]
# tokens.spacing[1] = 8: trend pill horizontal padding and header gap.
STAT_TREND_PADDING_H = SPACING[1]
STAT_HEADER_GAP = SPACING[1]
# tokens.spacing[0] = 4: gap between value, meta and footer lines.
STAT_GAP = SPACING[0]


@dataclass
class _StatLayout:
    shape: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    content: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    label: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    trend: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    value: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    meta: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    footer: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))


class AetherStat(Component):
    """Metrics card: label, large value, trend pill, meta line and footer note.

    The root surface follows ContainerMode (OFF by default: label, trend, value and copy
    stay rendered) plus local overrides with PANEL corners. No solid border and no inner
    shadow are drawn.
    """

    def __init__(self, theme: Optional[Theme] = None, label: str = "", value: str = ""):
        super().__init__(theme)
        self.label = label
        self.value = value
        self.trend = ""
        self.trend_tone = StatusTone.NEUTRAL
        self.meta = ""
        self.footer = ""
        self.rect = Rect(0, 0, 0, 0)

    def trend_width(self) -> int:
        if self.trend == "":
            return 0
        w, _ = measure_text(self.trend, TypographyRole.CAPTION.size)
        if w > 0:
            w += 1
        return w + STAT_TREND_PADDING_H * 2

    def header_height(self) -> int:
        if self.label == "" and self.trend == "":
            return 0
        h = TypographyRole.CONTROL.line_height
        if self.trend != "" and STAT_TREND_HEIGHT > h:
            h = STAT_TREND_HEIGHT
        return h

    def content_height(self) -> int:
        h = 0
        header = self.header_height()
        if header > 0:
            h = header
        if self.value != "":
            if h > 0:
                h += STAT_HEADER_GAP
            h += TypographyRole.PAGE_TITLE.line_height
        if self.meta != "":
            if h > 0:
                h += STAT_GAP
            h += TypographyRole.CAPTION.line_height
        if self.footer != "":
            if h > 0:
                h += STAT_GAP
            h += TypographyRole.CAPTION.line_height
        return h

    def preferred_content_width(self) -> int:
        w = STAT_PREFERRED_WIDTH
        header_w = 0
        if self.label != "":
            lw, _ = measure_text(self.label, TypographyRole.CONTROL.size)
            if lw > 0:
                lw += 1
            header_w = lw
        if self.trend != "":
            if header_w > 0:
                header_w += STAT_HEADER_GAP
            header_w += self.trend_width()
        if header_w > w:
            w = header_w
        if self.value != "":
            vw, _ = measure_text(self.value, TypographyRole.PAGE_TITLE.size)
            if vw > 0:
                vw += 1
            if vw > w:
                w = vw
        if self.meta != "":
            mw, _ = measure_text(self.meta, TypographyRole.CAPTION.size)
            if mw > w:
                w = mw
        if self.footer != "":
            fw, _ = measure_text(self.footer, TypographyRole.CAPTION.size)
            if fw > w:
                w = fw
        return w

    def preferred_size(self):
        inset = CARD_CHROME + self.theme.density.card_padding
        content_w = self.preferred_content_width()
        content_h = self.content_height()
        return content_w + inset * 2, content_h + inset * 2

    def compute_layout(self, width: int, height: int) -> _StatLayout:
        layout = _StatLayout()
        if width <= 0 or height <= 0:
            return layout
        inset = CARD_CHROME + self.theme.density.card_padding
        layout.shape = Rect(0, 0, width, height).inset(CARD_CHROME)
        layout.content = Rect(
            inset, inset, max(0, width - inset * 2), max(0, height - inset * 2)
        )
        if layout.content.w <= 0 or layout.content.h <= 0:
            return layout
        y = layout.content.y
        placed = False
        header_h = self.header_height()
        if header_h > 0:
            trend_w = self.trend_width()
            label_w = layout.content.w
            if self.trend != "":
                label_w = max(0, layout.content.w - trend_w - STAT_HEADER_GAP)
                layout.trend = Rect(
                    layout.content.x + layout.content.w - trend_w,
                    y + int((header_h - STAT_TREND_HEIGHT) / 2),
                    trend_w,
                    STAT_TREND_HEIGHT,
                )
            if self.label != "" and label_w > 0:
                layout.label = Rect(layout.content.x, y, label_w, header_h)
            y += header_h
            placed = True
        if self.value != "":
            if placed:
                y += STAT_HEADER_GAP
            layout.value = Rect(
                layout.content.x,
                y,
                layout.content.w,
                TypographyRole.PAGE_TITLE.line_height,
            )
            y += TypographyRole.PAGE_TITLE.line_height
            placed = True
        if self.meta != "":
            if placed:
                y += STAT_GAP
            layout.meta = Rect(
                layout.content.x,
                y,
                layout.content.w,
                TypographyRole.CAPTION.line_height,
            )
            y += TypographyRole.CAPTION.line_height
            placed = True
        if self.footer != "":
            if placed:
                y += STAT_GAP
            layout.footer = Rect(
                layout.content.x,
                y,
                layout.content.w,
                TypographyRole.CAPTION.line_height,
            )
        return layout

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        layout = self.compute_layout(self.rect.w, self.rect.h)
        if layout.shape.w <= 0 or layout.shape.h <= 0 or layout.content.w <= 0:
            return
        if self.effective_container_mode() == ContainerMode.ON:
            radius = float(self.effective_radius(RadiusShape.PANEL))
            paint_shadows(layer, layout.shape, radius, shadows(theme.theme_mode))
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
        if self.label != "" and layout.label.w > 0:
            fitted = fit_text_width(
                self.label, TypographyRole.CONTROL.size, layout.label.w
            )
            draw_text_left(
                layer,
                fitted,
                TypographyRole.CONTROL.size,
                palette.color(ColorRole.MUTED),
                layout.label.x,
                layout.label,
                True,
            )
        if self.trend != "" and layout.trend.w > 0:
            self._paint_trend(layer, layout.trend, style, palette)
        if self.value != "" and layout.value.w > 0:
            fitted = fit_text_width(
                self.value, TypographyRole.PAGE_TITLE.size, layout.value.w
            )
            draw_text_left(
                layer,
                fitted,
                TypographyRole.PAGE_TITLE.size,
                palette.color(ColorRole.TEXT),
                layout.value.x,
                layout.value,
                True,
            )
        if self.meta != "" and layout.meta.w > 0:
            fitted = fit_text_width(self.meta, TypographyRole.CAPTION.size, layout.meta.w)
            draw_text_left(
                layer,
                fitted,
                TypographyRole.CAPTION.size,
                palette.color(ColorRole.MUTED),
                layout.meta.x,
                layout.meta,
                False,
            )
        if self.footer != "" and layout.footer.w > 0:
            fitted = fit_text_width(
                self.footer, TypographyRole.CAPTION.size, layout.footer.w
            )
            draw_text_left(
                layer,
                fitted,
                TypographyRole.CAPTION.size,
                palette.color(ColorRole.MUTED),
                layout.footer.x,
                layout.footer,
                False,
            )

    def _paint_trend(
        self, layer: Canvas, rect: Rect, style: SurfaceStyle, palette
    ) -> None:
        colors = resolve_tone_colors(palette, self.trend_tone)
        fill = style.status_opacity
        if self.trend_tone == StatusTone.NEUTRAL:
            fill = style.soft_opacity
        radius = float(self.effective_radius(RadiusShape.MICRO))
        fill_masked(layer, rect, radius, with_alpha(colors.soft, fill))
        fitted = fit_text_width(
            self.trend, TypographyRole.CAPTION.size, max(0, rect.w - STAT_TREND_PADDING_H * 2)
        )
        draw_text_centered(
            layer,
            fitted,
            TypographyRole.CAPTION.size,
            colors.text,
            rect,
            True,
        )


# ---------------------------------------------------------------------------
# AetherSummary
# ---------------------------------------------------------------------------

# tokens.spacing[6] * 7 = 336: preferred content width (Web .ae-summary).
SUMMARY_PREFERRED_WIDTH = SPACING[6] * 7
# tokens.spacing[2] = 12: gap between header and item rows, and between key/value.
SUMMARY_HEADER_GAP = SPACING[2]
SUMMARY_KEY_GAP = SPACING[2]
# tokens.spacing[1] = 8: gap between items and item vertical padding.
SUMMARY_ITEM_GAP = SPACING[1]
SUMMARY_ITEM_PADDING_V = SPACING[1]
# tokens.spacing[2] = 12: item horizontal padding.
SUMMARY_ITEM_PADDING_H = SPACING[2]
# tokens.spacing[0] = 4: gap between key and meta, and wrapped header note.
SUMMARY_META_GAP = SPACING[0]
SUMMARY_HEADER_WRAP_GAP = SPACING[0]


@dataclass
class SummaryItem:
    """One key/value summary entry with optional meta line(s) and semantic tone."""

    key: str
    value: str
    meta: str = ""
    tone: StatusTone = StatusTone.NEUTRAL


@dataclass
class _SummaryItemLayout:
    rect: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    key: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    value: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    meta: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))


@dataclass
class _SummaryLayout:
    shape: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    content: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    title: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    note: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    items: list = field(default_factory=list)


class AetherSummary(Component):
    """Key/value summary card with title, note, soft item rows and semantic values.

    The root surface follows ContainerMode (OFF by default: title, note and rows stay
    rendered) plus local overrides with PANEL corners. Item rows use flat soft fills and
    control radius without backdrop blur. No solid border and no inner shadow are drawn.
    """

    def __init__(self, theme: Optional[Theme] = None, title: str = ""):
        super().__init__(theme)
        self.title = title
        self.note = ""
        self.items = []
        self.rect = Rect(0, 0, 0, 0)

    def add_item(self, key: str, value: str) -> int:
        self.items.append(SummaryItem(key, value))
        return len(self.items) - 1

    def add_item_with_meta(
        self,
        key: str,
        value: str,
        meta: str,
        tone: StatusTone = StatusTone.NEUTRAL,
    ) -> int:
        self.items.append(SummaryItem(key, value, meta, tone))
        return len(self.items) - 1

    def item_count(self) -> int:
        return len(self.items)

    @staticmethod
    def _meta_lines(meta: str):
        if meta == "":
            return []
        return meta.split("\n")

    @staticmethod
    def _note_lines(note: str):
        if note == "":
            return []
        return note.split("\n")

    def preferred_content_width(self) -> int:
        w = SUMMARY_PREFERRED_WIDTH
        title_w = 0
        if self.title != "":
            tw, _ = measure_text(self.title, TypographyRole.BODY.size)
            if tw > 0:
                title_w = tw
                if TypographyRole.BODY.weight >= 600:
                    title_w += 1
                if title_w > w:
                    w = title_w
        note_w = 0
        for line in self._note_lines(self.note):
            lw, _ = measure_text(line, TypographyRole.CAPTION.size)
            if lw > note_w:
                note_w = lw
        if note_w > w:
            w = note_w
        if title_w > 0 and note_w > 0 and title_w + SUMMARY_HEADER_GAP + note_w > w:
            w = title_w + SUMMARY_HEADER_GAP + note_w
        for item in self.items:
            key_w = 0
            if item.key != "":
                kw, _ = measure_text(item.key, TypographyRole.CAPTION.size)
                if kw > 0:
                    key_w = kw + 1
            meta_w = 0
            for meta_line in self._meta_lines(item.meta):
                mw, _ = measure_text(meta_line, TypographyRole.CAPTION.size)
                if mw > meta_w:
                    meta_w = mw
            left_w = max(key_w, meta_w)
            value_w = 0
            if item.value != "":
                vw, _ = measure_text(item.value, TypographyRole.BODY.size)
                if vw > 0:
                    value_w = vw
                    if TypographyRole.BODY.weight >= 600:
                        value_w += 1
            need = left_w + SUMMARY_KEY_GAP + value_w + SUMMARY_ITEM_PADDING_H * 2
            if need > w:
                w = need
        return w

    def item_height(self, item: SummaryItem) -> int:
        left_h = 0
        if item.key != "":
            left_h = TypographyRole.CAPTION.line_height
        meta_lines = self._meta_lines(item.meta)
        if meta_lines:
            if left_h > 0:
                left_h += SUMMARY_META_GAP
            left_h += len(meta_lines) * TypographyRole.CAPTION.line_height
        value_h = 0
        if item.value != "":
            value_h = TypographyRole.BODY.line_height
        content_h = max(left_h, value_h)
        if content_h == 0:
            content_h = TypographyRole.CAPTION.line_height
        return content_h + SUMMARY_ITEM_PADDING_V * 2

    def header_layout(self, content_x: int, content_w: int, y: int):
        title_w = 0
        if self.title != "":
            tw, _ = measure_text(self.title, TypographyRole.BODY.size)
            if tw > 0:
                title_w = tw
                if TypographyRole.BODY.weight >= 600:
                    title_w += 1
        note_lines = self._note_lines(self.note)
        note_w = 0
        for line in note_lines:
            lw, _ = measure_text(line, TypographyRole.CAPTION.size)
            if lw > note_w:
                note_w = lw
        title_h = TypographyRole.BODY.line_height
        note_h = len(note_lines) * TypographyRole.CAPTION.line_height
        if self.title == "" and not note_lines:
            return Rect(0, 0, 0, 0), Rect(0, 0, 0, 0), 0
        if self.title == "":
            return Rect(0, 0, 0, 0), Rect(content_x, y, content_w, note_h), note_h
        if not note_lines:
            return Rect(content_x, y, content_w, title_h), Rect(0, 0, 0, 0), title_h
        if title_w + SUMMARY_HEADER_GAP + note_w <= content_w:
            header_h = max(title_h, note_h)
            title_rect = Rect(
                content_x,
                y + int((header_h - title_h) / 2),
                max(0, content_w - note_w - SUMMARY_HEADER_GAP),
                title_h,
            )
            note_rect = Rect(
                content_x + content_w - note_w,
                y + int((header_h - note_h) / 2),
                note_w,
                note_h,
            )
            return title_rect, note_rect, header_h
        title_rect = Rect(content_x, y, content_w, title_h)
        note_rect = Rect(
            content_x,
            y + title_h + SUMMARY_HEADER_WRAP_GAP,
            content_w,
            note_h,
        )
        return title_rect, note_rect, title_h + SUMMARY_HEADER_WRAP_GAP + note_h

    def compute_layout(self, width: int, height: int) -> _SummaryLayout:
        layout = _SummaryLayout()
        if width <= 0 or height <= 0:
            return layout
        inset = CARD_CHROME + self.theme.density.card_padding
        layout.shape = Rect(0, 0, width, height).inset(CARD_CHROME)
        layout.content = Rect(
            inset, inset, max(0, width - inset * 2), max(0, height - inset * 2)
        )
        if layout.content.w <= 0 or layout.content.h <= 0:
            return layout
        y = layout.content.y
        title_rect, note_rect, header_h = self.header_layout(
            layout.content.x, layout.content.w, y
        )
        layout.title, layout.note = title_rect, note_rect
        if header_h > 0:
            y += header_h
        if not self.items:
            return layout
        if header_h > 0:
            y += SUMMARY_HEADER_GAP
        for index, item in enumerate(self.items):
            if index > 0:
                y += SUMMARY_ITEM_GAP
            row_h = self.item_height(item)
            row = Rect(layout.content.x, y, layout.content.w, row_h)
            inner_x = row.x + SUMMARY_ITEM_PADDING_H
            inner_w = max(0, row.w - SUMMARY_ITEM_PADDING_H * 2)
            key_w = 0
            if item.key != "":
                kw, _ = measure_text(item.key, TypographyRole.CAPTION.size)
                if kw > 0:
                    key_w = kw + 1
            meta_lines = self._meta_lines(item.meta)
            meta_w = 0
            for meta_line in meta_lines:
                mw, _ = measure_text(meta_line, TypographyRole.CAPTION.size)
                if mw > meta_w:
                    meta_w = mw
            left_w = min(max(key_w, meta_w), inner_w)
            right_w = max(0, inner_w - left_w - SUMMARY_KEY_GAP)
            entry = _SummaryItemLayout(rect=row)
            content_top = row.y + SUMMARY_ITEM_PADDING_V
            if item.key != "":
                entry.key = Rect(
                    inner_x, content_top, left_w, TypographyRole.CAPTION.line_height
                )
            if meta_lines:
                meta_y = content_top
                if item.key != "":
                    meta_y += (
                        TypographyRole.CAPTION.line_height + SUMMARY_META_GAP
                    )
                entry.meta = Rect(
                    inner_x,
                    meta_y,
                    left_w,
                    len(meta_lines) * TypographyRole.CAPTION.line_height,
                )
            if item.value != "":
                content_h = row_h - SUMMARY_ITEM_PADDING_V * 2
                value_h = TypographyRole.BODY.line_height
                value_y = content_top + max(0, int((content_h - value_h) / 2))
                entry.value = Rect(
                    inner_x + inner_w - right_w, value_y, right_w, value_h
                )
            layout.items.append(entry)
            y += row_h
        return layout

    def preferred_size(self):
        inset = CARD_CHROME + self.theme.density.card_padding
        content_w = self.preferred_content_width()
        _, _, header_h = self.header_layout(0, content_w, 0)
        content_h = header_h
        if self.items:
            if header_h > 0:
                content_h += SUMMARY_HEADER_GAP
            for index, item in enumerate(self.items):
                if index > 0:
                    content_h += SUMMARY_ITEM_GAP
                content_h += self.item_height(item)
        return content_w + inset * 2, content_h + inset * 2

    def effective_size(self):
        if self.rect.w <= 0 or self.rect.h <= 0:
            return self.preferred_size()
        return self.rect.w, self.rect.h

    def item_bounds(self, index: int) -> Rect:
        if index < 0 or index >= len(self.items):
            return Rect(0, 0, 0, 0)
        w, h = self.effective_size()
        layout = self.compute_layout(w, h)
        if index >= len(layout.items):
            return Rect(0, 0, 0, 0)
        return layout.items[index].rect

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        layout = self.compute_layout(self.rect.w, self.rect.h)
        if layout.shape.w <= 0 or layout.shape.h <= 0 or layout.content.w <= 0:
            return
        if self.effective_container_mode() == ContainerMode.ON:
            radius = float(self.effective_radius(RadiusShape.PANEL))
            paint_shadows(layer, layout.shape, radius, shadows(theme.theme_mode))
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
        if self.title != "" and layout.title.w > 0:
            fitted = fit_text_width(self.title, TypographyRole.BODY.size, layout.title.w)
            draw_text_left(
                layer,
                fitted,
                TypographyRole.BODY.size,
                palette.color(ColorRole.TEXT),
                layout.title.x,
                layout.title,
                True,
            )
        note_lines = self._note_lines(self.note)
        if note_lines and layout.note.w > 0:
            cursor_y = layout.note.y
            for line in note_lines:
                line_rect = Rect(
                    layout.note.x,
                    cursor_y,
                    layout.note.w,
                    TypographyRole.CAPTION.line_height,
                )
                fitted = fit_text_width(line, TypographyRole.CAPTION.size, layout.note.w)
                draw_text_left(
                    layer,
                    fitted,
                    TypographyRole.CAPTION.size,
                    palette.color(ColorRole.MUTED),
                    layout.note.x,
                    line_rect,
                    False,
                )
                cursor_y += TypographyRole.CAPTION.line_height
        row_radius = float(self.effective_radius(RadiusShape.CONTROL))
        for index, entry in enumerate(layout.items):
            if index >= len(self.items):
                break
            item = self.items[index]
            if entry.rect.w > 0 and entry.rect.h > 0:
                fill_masked(
                    layer,
                    entry.rect,
                    row_radius,
                    with_alpha(palette.color(ColorRole.SOFT), style.soft_opacity),
                )
            if item.key != "" and entry.key.w > 0:
                fitted = fit_text_width(
                    item.key, TypographyRole.CAPTION.size, entry.key.w
                )
                draw_text_left(
                    layer,
                    fitted,
                    TypographyRole.CAPTION.size,
                    palette.color(ColorRole.MUTED),
                    entry.key.x,
                    entry.key,
                    True,
                )
            meta_lines = self._meta_lines(item.meta)
            if meta_lines and entry.meta.w > 0:
                cursor_y = entry.meta.y
                for line in meta_lines:
                    line_rect = Rect(
                        entry.meta.x,
                        cursor_y,
                        entry.meta.w,
                        TypographyRole.CAPTION.line_height,
                    )
                    fitted = fit_text_width(line, TypographyRole.CAPTION.size, entry.meta.w)
                    draw_text_left(
                        layer,
                        fitted,
                        TypographyRole.CAPTION.size,
                        palette.color(ColorRole.MUTED),
                        entry.meta.x,
                        line_rect,
                        False,
                    )
                    cursor_y += TypographyRole.CAPTION.line_height
            if item.value != "" and entry.value.w > 0:
                value_color = resolve_tone_colors(palette, item.tone).text
                fitted = fit_text_width(
                    item.value, TypographyRole.BODY.size, entry.value.w
                )
                draw_text_right(
                    layer,
                    fitted,
                    TypographyRole.BODY.size,
                    value_color,
                    entry.value,
                    True,
                )


# ---------------------------------------------------------------------------
# AetherDetailHeader
# ---------------------------------------------------------------------------

# Web --ae-detail-cover-size 160px / narrow-screen 112px.
DETAIL_COVER_SIZE = 160
DETAIL_COVER_SIZE_SMALL = 112
# Web --ae-detail-gap 20px.
DETAIL_CONTENT_GAP = 20
# Web .ae-detail-content flex-basis 16rem = 256px (tokens.spacing[6]*5 + spacing[3]).
DETAIL_MIN_CONTENT_WIDTH = SPACING[6] * 5 + SPACING[3]
# tokens.spacing[6] * 10 = 480: preferred inner width (cover + gap + content).
DETAIL_PREFERRED_INNER_WIDTH = SPACING[6] * 10
# tokens.typography caption (Web .ae-detail-eyebrow .75rem).
DETAIL_EYEBROW_FONT_SIZE = TypographyRole.CAPTION.size
DETAIL_EYEBROW_LINE_HEIGHT = TypographyRole.CAPTION.line_height
# tokens.typography pageTitle (Web .ae-detail-title clamp upper 2.125rem / 28px).
DETAIL_TITLE_FONT_SIZE = TypographyRole.PAGE_TITLE.size
DETAIL_TITLE_LINE_HEIGHT = TypographyRole.PAGE_TITLE.line_height
# tokens.typography body (Web .ae-detail-description .9375rem).
DETAIL_DESCRIPTION_FONT_SIZE = TypographyRole.BODY.size
DETAIL_DESCRIPTION_LINE_HEIGHT = TypographyRole.BODY.line_height
# Web .ae-detail-description max-width 48rem = 768px (tokens.spacing[6]*16).
DETAIL_DESCRIPTION_MAX_WIDTH = SPACING[6] * 16
# tokens.typography control (Web .ae-detail-meta .875rem / line-height 1.45).
DETAIL_META_FONT_SIZE = TypographyRole.CONTROL.size
DETAIL_META_LINE_HEIGHT = TypographyRole.CONTROL.line_height
# tokens.spacing[2] = 12: meta column gap (Web .ae-detail-meta column-gap 12px).
DETAIL_META_COLUMN_GAP = SPACING[2]
# Web .ae-detail-meta row-gap 6px.
DETAIL_META_ROW_GAP = 6
# tokens.spacing[1] = 8: Web .ae-detail-content gap 8px.
DETAIL_CONTENT_BLOCK_GAP = SPACING[1]
# tokens.spacing[1] = 8: Web .ae-detail-actions gap 8px.
DETAIL_ACTIONS_GAP = SPACING[1]
# tokens.spacing[0] = 4: Web .ae-detail-actions margin-top 4px.
DETAIL_ACTIONS_EXTRA_TOP = SPACING[0]
# tokens.spacing[3] = 16: action button horizontal padding.
DETAIL_ACTION_PADDING_H = SPACING[3]
# tokens.spacing[6] = 48: minimum action button width.
DETAIL_MIN_ACTION_WIDTH = SPACING[6]
# Half-extent ratio of the folded-prism cover placeholder.
DETAIL_PLACEHOLDER_HALF = 0.28


@dataclass
class DetailHeaderAction:
    """One action button shape rendered in the detail header action row."""

    label: str
    variant: ButtonVariant = ButtonVariant.PRIMARY


@dataclass
class CoverImage:
    """Host-supplied RGBA cover image data (standard-library friendly image carrier)."""

    width: int
    height: int
    pixels: bytes | bytearray | list

    def pixel(self, x: int, y: int) -> Color:
        if x < 0 or y < 0 or x >= self.width or y >= self.height:
            return Color(0, 0, 0, 0)
        index = (y * self.width + x) * 4
        if index + 3 >= len(self.pixels):
            return Color(0, 0, 0, 0)
        return Color(
            self.pixels[index],
            self.pixels[index + 1],
            self.pixels[index + 2],
            self.pixels[index + 3],
        )


@dataclass
class _DetailMetaSlot:
    text: str
    width: int
    offset: int


@dataclass
class _DetailMetaRow:
    slots: list = field(default_factory=list)
    width: int = 0
    height: int = 0


@dataclass
class _DetailActionSlot:
    action: DetailHeaderAction
    width: int
    height: int
    offset: int


@dataclass
class _DetailActionRow:
    slots: list = field(default_factory=list)
    y: int = 0
    width: int = 0
    height: int = 0


@dataclass
class _DetailGeometry:
    inset: int = 0
    content_x: int = 0
    content_width: int = 0
    stacked: bool = False
    cover_x: int = 0
    cover_y: int = 0
    cover_size: int = 0
    content_x2: int = 0
    content_y: int = 0
    content_width2: int = 0
    eyebrow_y: int = -1
    eyebrow_height: int = 0
    title_y: int = -1
    title_height: int = 0
    desc_y: int = -1
    desc_height: int = 0
    meta_y: int = -1
    meta_height: int = 0
    actions_y: int = -1
    actions_height: int = 0
    content_height: int = 0
    total_height: int = 0
    title_lines: list = field(default_factory=list)
    desc_lines: list = field(default_factory=list)
    meta_rows: list = field(default_factory=list)
    action_rows: list = field(default_factory=list)
    cover: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    content: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))


class AetherDetailHeader(Component):
    """Detail page header: cover placeholder/image, eyebrow, title, copy, meta and actions.

    The root surface follows ContainerMode (OFF by default: cover, text and actions stay
    rendered) plus local overrides with PANEL corners. The cover keeps its own soft fill
    and outward shadow. Width below the wide threshold stacks the cover above the content.
    No solid border and no inner shadow are drawn.
    """

    def __init__(
        self,
        theme: Optional[Theme] = None,
        title: str = "",
        description: str = "",
    ):
        super().__init__(theme)
        self.eyebrow = ""
        self.title = title
        self.description = description
        self.meta = []
        self.actions = []
        self.cover_image: Optional[CoverImage] = None
        self.cover_progress = 0.0
        self.rect = Rect(0, 0, 0, 0)

    def set_meta(self, *items) -> None:
        self.meta = [item for item in items if item != ""]

    def add_meta(self, item: str) -> None:
        if item == "":
            return
        self.meta.append(item)

    def clear_meta(self) -> None:
        self.meta = []

    def meta_count(self) -> int:
        return len(self.meta)

    def add_action(self, label: str, variant: ButtonVariant = ButtonVariant.PRIMARY) -> int:
        self.actions.append(DetailHeaderAction(label, _coerce_variant(variant)))
        return len(self.actions) - 1

    def clear_actions(self) -> None:
        self.actions = []

    def action_count(self) -> int:
        return len(self.actions)

    def set_cover_image(self, image: Optional[CoverImage]) -> None:
        self.cover_image = image
        if image is None:
            self.cover_progress = 0.0
            return
        if self.theme.reduced_motion:
            self.cover_progress = 1.0
        else:
            self.cover_progress = 0.0

    def set_cover_progress(self, progress: float) -> None:
        self.cover_progress = clamp01(progress)

    def action_width(self, action: DetailHeaderAction) -> int:
        w, _ = measure_text(action.label, TypographyRole.CONTROL.size)
        if TypographyRole.CONTROL.weight >= 600 and w > 0:
            w += 1
        return max(DETAIL_MIN_ACTION_WIDTH, w + DETAIL_ACTION_PADDING_H * 2)

    def action_height(self) -> int:
        return self.theme.density.control_height

    def layout_meta(self, content_width: int):
        rows = []
        for item in self.meta:
            if item == "":
                continue
            w, _ = measure_text(item, DETAIL_META_FONT_SIZE)
            item_w = min(max(1, w), content_width)
            if not rows or (
                rows[-1].width > 0
                and rows[-1].width + DETAIL_META_COLUMN_GAP + item_w > content_width
            ):
                rows.append(_DetailMetaRow(height=DETAIL_META_LINE_HEIGHT))
            row = rows[-1]
            offset = 0
            if row.width > 0:
                offset = row.width + DETAIL_META_COLUMN_GAP
            row.slots.append(_DetailMetaSlot(item, item_w, offset))
            row.width = offset + item_w
        return rows

    def layout_actions(self, content_width: int):
        rows = []
        for action in self.actions:
            pref_w = self.action_width(action)
            bw = max(1, min(pref_w, content_width))
            bh = max(1, self.action_height())
            if not rows or (
                rows[-1].width > 0
                and rows[-1].width + DETAIL_ACTIONS_GAP + bw > content_width
            ):
                rows.append(_DetailActionRow())
            row = rows[-1]
            offset = 0
            if row.width > 0:
                offset = row.width + DETAIL_ACTIONS_GAP
            row.slots.append(_DetailActionSlot(action, bw, bh, offset))
            row.width = offset + bw
            if bh > row.height:
                row.height = bh
        y = 0
        for index, row in enumerate(rows):
            row.y = y
            y += row.height
            if index < len(rows) - 1:
                y += DETAIL_ACTIONS_GAP
        return rows

    def compute_geometry(self, width: int) -> _DetailGeometry:
        geo = _DetailGeometry()
        if width <= 0:
            return geo
        padding = self.theme.density.card_padding
        geo.inset = CARD_CHROME + padding
        geo.content_x = geo.inset
        geo.content_width = max(0, width - geo.inset * 2)
        geo.stacked = (
            geo.content_width
            < DETAIL_COVER_SIZE + DETAIL_CONTENT_GAP + DETAIL_MIN_CONTENT_WIDTH
        )
        geo.cover_size = DETAIL_COVER_SIZE
        if geo.stacked:
            geo.cover_size = DETAIL_COVER_SIZE_SMALL
        geo.content_width2 = geo.content_width
        if not geo.stacked:
            geo.content_width2 = max(
                0, geo.content_width - geo.cover_size - DETAIL_CONTENT_GAP
            )

        y = 0
        has_previous = False
        if self.eyebrow != "":
            geo.eyebrow_y = y
            geo.eyebrow_height = DETAIL_EYEBROW_LINE_HEIGHT
            y += DETAIL_EYEBROW_LINE_HEIGHT
            has_previous = True
        else:
            geo.eyebrow_y = -1
        if self.title != "" and geo.content_width2 > 0:
            geo.title_lines = wrap_text_width(
                self.title, DETAIL_TITLE_FONT_SIZE, geo.content_width2, True
            )
            if geo.title_lines:
                if has_previous:
                    y += DETAIL_CONTENT_BLOCK_GAP
                geo.title_y = y
                geo.title_height = len(geo.title_lines) * DETAIL_TITLE_LINE_HEIGHT
                y += geo.title_height
                has_previous = True
        else:
            geo.title_y = -1
        if self.description != "" and geo.content_width2 > 0:
            wrap_width = min(geo.content_width2, DETAIL_DESCRIPTION_MAX_WIDTH)
            geo.desc_lines = wrap_text_width(
                self.description, DETAIL_DESCRIPTION_FONT_SIZE, wrap_width, False
            )
            if geo.desc_lines:
                if has_previous:
                    y += DETAIL_CONTENT_BLOCK_GAP
                geo.desc_y = y
                geo.desc_height = len(geo.desc_lines) * DETAIL_DESCRIPTION_LINE_HEIGHT
                y += geo.desc_height
                has_previous = True
        else:
            geo.desc_y = -1
        if self.meta and geo.content_width2 > 0:
            geo.meta_rows = self.layout_meta(geo.content_width2)
            if geo.meta_rows:
                if has_previous:
                    y += DETAIL_CONTENT_BLOCK_GAP
                geo.meta_y = y
                geo.meta_height = 0
                for index, row in enumerate(geo.meta_rows):
                    geo.meta_height += row.height
                    if index < len(geo.meta_rows) - 1:
                        geo.meta_height += DETAIL_META_ROW_GAP
                y += geo.meta_height
                has_previous = True
        else:
            geo.meta_y = -1
        if self.actions and geo.content_width2 > 0:
            if has_previous:
                y += DETAIL_CONTENT_BLOCK_GAP + DETAIL_ACTIONS_EXTRA_TOP
            else:
                y += DETAIL_ACTIONS_EXTRA_TOP
            geo.actions_y = y
            geo.action_rows = self.layout_actions(geo.content_width2)
            if geo.action_rows:
                geo.actions_height = 0
                for index, row in enumerate(geo.action_rows):
                    geo.actions_height += row.height
                    if index < len(geo.action_rows) - 1:
                        geo.actions_height += DETAIL_ACTIONS_GAP
                y += geo.actions_height
        else:
            geo.actions_y = -1
        geo.content_height = y

        if geo.stacked:
            top = geo.inset
            geo.cover_x = geo.content_x
            geo.cover_y = top
            geo.content_x2 = geo.content_x
            geo.content_y = top + geo.cover_size
            if geo.content_height > 0:
                geo.content_y += DETAIL_CONTENT_GAP
            inner_height = geo.cover_size
            if geo.content_height > 0:
                inner_height += DETAIL_CONTENT_GAP + geo.content_height
            geo.total_height = geo.inset * 2 + inner_height
        else:
            inner_height = max(geo.cover_size, geo.content_height)
            geo.cover_x = geo.content_x
            geo.cover_y = geo.inset + max(0, inner_height - geo.cover_size)
            geo.content_x2 = geo.content_x + geo.cover_size + DETAIL_CONTENT_GAP
            geo.content_y = geo.inset + max(0, inner_height - geo.content_height)
            geo.total_height = geo.inset * 2 + inner_height
        geo.cover = Rect(geo.cover_x, geo.cover_y, geo.cover_size, geo.cover_size)
        geo.content = Rect(
            geo.content_x2, geo.content_y, geo.content_width2, geo.content_height
        )
        return geo

    def preferred_size(self):
        inset = CARD_CHROME + self.theme.density.card_padding
        width = DETAIL_PREFERRED_INNER_WIDTH + inset * 2
        geo = self.compute_geometry(width)
        return width, geo.total_height

    def layout_width(self) -> int:
        if self.rect.w > 0:
            return self.rect.w
        w, _ = self.preferred_size()
        return w

    def is_stacked_layout(self) -> bool:
        return self.compute_geometry(self.layout_width()).stacked

    def cover_bounds(self) -> Rect:
        return self.compute_geometry(self.layout_width()).cover

    def content_bounds(self) -> Rect:
        return self.compute_geometry(self.layout_width()).content

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint_content(self, layer: Canvas) -> None:
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        geo = self.compute_geometry(self.rect.w)
        if geo.content_width <= 0:
            return
        if self.effective_container_mode() == ContainerMode.ON:
            shape = Rect(0, 0, self.rect.w, self.rect.h).inset(CARD_CHROME)
            if shape.w > 0 and shape.h > 0:
                radius = float(self.effective_radius(RadiusShape.PANEL))
                paint_shadows(layer, shape, radius, shadows(theme.theme_mode))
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
        self._paint_cover(layer, geo, style, palette)
        if geo.content_width2 > 0:
            self._paint_content_column(layer, geo, style, palette)

    def _paint_cover(
        self,
        layer: Canvas,
        geo: _DetailGeometry,
        style: SurfaceStyle,
        palette,
    ) -> None:
        cover = geo.cover
        if cover.w <= 0 or cover.h <= 0:
            return
        theme = self.theme
        radius = float(self.effective_radius(RadiusShape.PANEL))
        paint_soft_shadow(layer, cover, radius, shadows(theme.theme_mode)[0])
        fill = 1.0
        if style.translucent:
            fill = style.soft_opacity
        paint_glass_surface(
            layer,
            cover,
            radius,
            theme,
            style,
            palette.color(ColorRole.SOFT),
            palette.color(ColorRole.MIST),
            palette.color(ColorRole.PEACH),
            fill,
            True,
        )
        content = Canvas(cover.w, cover.h)
        self._paint_cover_placeholder(content, palette)
        if self.cover_image is not None and self.cover_progress > 0:
            _draw_cover_image(content, self.cover_image, clamp01(self.cover_progress))
        mask = rounded_mask_coverage(cover.w, cover.h, radius)
        composite_masked_layer(layer, cover.x, cover.y, content, mask)

    @staticmethod
    def _paint_cover_placeholder(layer: Canvas, palette) -> None:
        if layer is None or layer.width <= 0 or layer.height <= 0:
            return
        size = layer.width
        ink = palette.color(ColorRole.MUTED)
        cx = float(size) / 2.0
        cy = float(size) / 2.0
        half = float(size) * DETAIL_PLACEHOLDER_HALF
        top_left = ((cx, cy - half), (cx - half, cy), (cx, cy))
        top_right = ((cx, cy - half), (cx + half, cy), (cx, cy))
        bottom_right = ((cx + half, cy), (cx, cy + half), (cx, cy))
        bottom_left = ((cx, cy + half), (cx - half, cy), (cx, cy))
        paint_polygon(layer, top_left, ink, 0.30)
        paint_polygon(layer, top_right, ink, 0.16)
        paint_polygon(layer, bottom_right, ink, 0.24)
        paint_polygon(layer, bottom_left, ink, 0.12)
        core_half = half * 0.32
        core = (
            (cx, cy - core_half),
            (cx + core_half, cy),
            (cx, cy + core_half),
            (cx - core_half, cy),
        )
        paint_polygon(layer, core, ink, 0.26)

    def _paint_content_column(
        self,
        layer: Canvas,
        geo: _DetailGeometry,
        style: SurfaceStyle,
        palette,
    ) -> None:
        theme = self.theme
        x = geo.content_x2
        y = geo.content_y
        text_color = palette.color(ColorRole.TEXT)
        muted = palette.color(ColorRole.MUTED)
        if self.eyebrow != "" and geo.eyebrow_y >= 0 and geo.eyebrow_height > 0:
            shown = self.eyebrow.upper()
            fitted = fit_text_width(
                shown, DETAIL_EYEBROW_FONT_SIZE, geo.content_width2
            )
            rect = Rect(
                x, y + geo.eyebrow_y, geo.content_width2, geo.eyebrow_height
            )
            draw_text_left(
                layer, fitted, DETAIL_EYEBROW_FONT_SIZE, muted, x, rect, True
            )
        for index, line in enumerate(geo.title_lines):
            line_top = y + geo.title_y + index * DETAIL_TITLE_LINE_HEIGHT
            rect = Rect(x, line_top, geo.content_width2, DETAIL_TITLE_LINE_HEIGHT)
            fitted = fit_text_width(line, DETAIL_TITLE_FONT_SIZE, geo.content_width2)
            draw_text_left(
                layer, fitted, DETAIL_TITLE_FONT_SIZE, text_color, x, rect, True
            )
        desc_width = min(geo.content_width2, DETAIL_DESCRIPTION_MAX_WIDTH)
        for index, line in enumerate(geo.desc_lines):
            line_top = y + geo.desc_y + index * DETAIL_DESCRIPTION_LINE_HEIGHT
            rect = Rect(x, line_top, desc_width, DETAIL_DESCRIPTION_LINE_HEIGHT)
            fitted = fit_text_width(line, DETAIL_DESCRIPTION_FONT_SIZE, rect.w)
            draw_text_left(
                layer, fitted, DETAIL_DESCRIPTION_FONT_SIZE, muted, x, rect, False
            )
        row_offset = 0
        for row in geo.meta_rows:
            line_top = y + geo.meta_y + row_offset
            for slot in row.slots:
                rect = Rect(x + slot.offset, line_top, slot.width, row.height)
                fitted = fit_text_width(slot.text, DETAIL_META_FONT_SIZE, slot.width)
                draw_text_left(
                    layer,
                    fitted,
                    DETAIL_META_FONT_SIZE,
                    muted,
                    x + slot.offset,
                    rect,
                    False,
                )
            row_offset += row.height + DETAIL_META_ROW_GAP
        action_radius = float(self.effective_radius(RadiusShape.CONTROL))
        for row in geo.action_rows:
            row_y = y + geo.actions_y + row.y
            for slot in row.slots:
                rect = Rect(x + slot.offset, row_y, slot.width, slot.height)
                paint_glass_button_shape(
                    layer,
                    rect,
                    slot.action.label,
                    slot.action.variant,
                    style,
                    palette,
                    theme,
                    action_radius,
                )


def _sample_cover_bilinear(src: CoverImage, u: float, v: float) -> Color:
    x0 = int(math.floor(u))
    y0 = int(math.floor(v))
    fx = u - float(x0)
    fy = v - float(y0)

    def clamp_x(x: int) -> int:
        if x < 0:
            return 0
        if x >= src.width:
            return src.width - 1
        return x

    def clamp_y(y: int) -> int:
        if y < 0:
            return 0
        if y >= src.height:
            return src.height - 1
        return y

    x1 = clamp_x(x0 + 1)
    y1 = clamp_y(y0 + 1)
    x0 = clamp_x(x0)
    y0 = clamp_y(y0)
    c00 = src.pixel(x0, y0)
    c10 = src.pixel(x1, y0)
    c01 = src.pixel(x0, y1)
    c11 = src.pixel(x1, y1)

    def lerp(a: int, b: int, amount: float) -> int:
        return round_go(float(a) + (float(b) - float(a)) * amount)

    top = Color(
        lerp(c00.r, c10.r, fx),
        lerp(c00.g, c10.g, fx),
        lerp(c00.b, c10.b, fx),
        lerp(c00.a, c10.a, fx),
    )
    bottom = Color(
        lerp(c01.r, c11.r, fx),
        lerp(c01.g, c11.g, fx),
        lerp(c01.b, c11.b, fx),
        lerp(c01.a, c11.a, fx),
    )
    return Color(
        lerp(top.r, bottom.r, fy),
        lerp(top.g, bottom.g, fy),
        lerp(top.b, bottom.b, fy),
        lerp(top.a, bottom.a, fy),
    )


def _draw_cover_image(dst: Optional[Canvas], src: Optional[CoverImage], progress: float) -> None:
    if dst is None or src is None or progress <= 0:
        return
    if src.width <= 0 or src.height <= 0:
        return
    dw = dst.width
    dh = dst.height
    scale = max(float(dw) / float(src.width), float(dh) / float(src.height))
    draw_w = float(src.width) * scale
    draw_h = float(src.height) * scale
    off_x = (float(dw) - draw_w) / 2.0
    off_y = (float(dh) - draw_h) / 2.0
    p = clamp01(progress)
    data = dst.data
    width = dst.width
    for y in range(dh):
        v = (float(y) + 0.5 - off_y) / scale
        if v < 0 or v >= float(src.height):
            continue
        for x in range(dw):
            u = (float(x) + 0.5 - off_x) / scale
            if u < 0 or u >= float(src.width):
                continue
            c = _sample_cover_bilinear(src, u, v)
            if c.a <= 0:
                continue
            _blend(
                data,
                (y * width + x) * 4,
                c.r,
                c.g,
                c.b,
                p * (c.a / 255.0),
            )


# Go-style aliases kept for cross-platform documentation parity.
NewEmptyState = AetherEmptyState
NewStat = AetherStat
NewSummary = AetherSummary
NewDetailHeader = AetherDetailHeader

__all__ = [
    "CoverImage",
    "DetailHeaderAction",
    "EmptyStateAction",
    "EmptyStateIcon",
    "StatusTone",
    "SummaryItem",
    "AetherDetailHeader",
    "AetherEmptyState",
    "AetherStat",
    "AetherSummary",
    "NewDetailHeader",
    "NewEmptyState",
    "NewStat",
    "NewSummary",
    "draw_text_right",
    "empty_state_icon_from_key",
    "paint_glass_button_shape",
    "paint_polygon",
    "paint_ring",
    "resolve_tone_colors",
    "status_tone_from_key",
    "wrap_text_width",
]
