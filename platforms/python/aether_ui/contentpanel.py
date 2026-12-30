# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Generic content panel: wrapped title/body and aligned action button shapes.

Mirrors the Go reference (platforms/go/contentpanel.go) and Web .ae-content-panel rules.
Title, body and action rows align left, center or right (LEFT by default, unknown keys fall
back to left). The root surface follows ContainerMode (OFF by default: title, body and
actions stay rendered) plus local surface/transparency/radius/container overrides with
PANEL corners. No solid border and no inner shadow are drawn; shadows are outward-only and
directional. States are host-driven; no event loop or animation timer is embedded.
"""

from __future__ import annotations

from dataclasses import dataclass, field
from enum import IntEnum
from typing import Optional

from .components import DISABLED_ALPHA, Component
from .content import (
    _coerce_variant,
    draw_text_right,
    paint_glass_button_shape,
    wrap_text_width,
)
from .font import (
    draw_text_centered,
    draw_text_left,
    fit_text_width,
    measure_text,
)
from .render import (
    CARD_CHROME,
    Canvas,
    Rect,
    paint_glass_surface,
    paint_shadows,
)
from .theme import Theme
from .tokens import (
    SPACING,
    ButtonVariant,
    ColorRole,
    ContainerMode,
    RadiusShape,
    TypographyRole,
    shadows,
)

# tokens.spacing[6] * 8 = 384: Web .ae-content-panel preferred content width.
CONTENT_PANEL_PREFERRED_WIDTH = SPACING[6] * 8
# Web .ae-content-panel gap 8px.
CONTENT_PANEL_GAP = SPACING[1]
# Web .ae-content-panel-actions gap 8px and margin-top 4px.
CONTENT_PANEL_ACTIONS_GAP = SPACING[1]
CONTENT_PANEL_ACTIONS_EXTRA_TOP = SPACING[0]
# Web .ae-content-panel-title 1.0625rem (17px), weight 700, line-height 1.4 (24px).
CONTENT_PANEL_TITLE_FONT_SIZE = 17
CONTENT_PANEL_TITLE_LINE_HEIGHT = 24
# Web .ae-content-panel-body 1rem (16px), line-height 1.55 (25px).
CONTENT_PANEL_BODY_FONT_SIZE = 16
CONTENT_PANEL_BODY_LINE_HEIGHT = 25
# Action button shapes reuse the compact content-action metrics.
CONTENT_PANEL_ACTION_PADDING_H = SPACING[3]
CONTENT_PANEL_MIN_ACTION_WIDTH = SPACING[6]
CONTENT_PANEL_DISABLED_OPACITY = DISABLED_ALPHA


class ContentAlign(IntEnum):
    """Horizontal alignment for content panel title, body and action rows."""

    LEFT = 0
    CENTER = 1
    RIGHT = 2

    @property
    def key(self) -> str:
        return ("left", "center", "right")[int(self)]

    @classmethod
    def from_key(cls, key: str) -> "ContentAlign":
        return content_align_from_key(key)


def content_align_from_key(key: str) -> ContentAlign:
    folded = str(key).strip().lower()
    if folded == "center":
        return ContentAlign.CENTER
    if folded == "right":
        return ContentAlign.RIGHT
    return ContentAlign.LEFT


def _coerce_align(align) -> ContentAlign:
    if isinstance(align, ContentAlign):
        return align
    if isinstance(align, str):
        return content_align_from_key(align)
    try:
        return ContentAlign(int(align))
    except (TypeError, ValueError):
        return ContentAlign.LEFT


@dataclass
class ContentPanelAction:
    """One action button shape rendered in the content panel action rows."""

    label: str = ""
    variant: ButtonVariant = ButtonVariant.PRIMARY


@dataclass
class _ContentPanelLayout:
    shape: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    content: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    title: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    body: Rect = field(default_factory=lambda: Rect(0, 0, 0, 0))
    actions: list = field(default_factory=list)
    title_lines: list = field(default_factory=list)
    body_lines: list = field(default_factory=list)
    action_rows: list = field(default_factory=list)


class AetherContentPanel(Component):
    """Title, wrapped body copy and action button shapes aligned left, center or right.

    The root surface follows ContainerMode (OFF by default: title, body and actions stay
    rendered) plus local overrides with PANEL corners. No solid border and no inner shadow
    are drawn.
    """

    def __init__(
        self,
        theme: Optional[Theme] = None,
        title: str = "",
        body: str = "",
    ):
        super().__init__(theme)
        self.title = title
        self.body = body
        self.align = ContentAlign.LEFT
        self.actions = []
        self.disabled = False
        self.rect = Rect(0, 0, 0, 0)

    def add_action(self, label: str, variant: ButtonVariant = ButtonVariant.PRIMARY) -> int:
        self.actions.append(ContentPanelAction(label, _coerce_variant(variant)))
        return len(self.actions) - 1

    def clear_actions(self) -> None:
        self.actions = []

    def action_count(self) -> int:
        return len(self.actions)

    def set_align(self, align) -> None:
        self.align = _coerce_align(align)

    def effective_align(self) -> ContentAlign:
        return _coerce_align(self.align)

    def accessible_name(self) -> str:
        trimmed = str(self.title).strip()
        return trimmed if trimmed != "" else "Content panel"

    def accessible_description(self) -> str:
        return "Aether content panel - " + self.effective_align().key

    def action_width(self, action: ContentPanelAction) -> int:
        w, _ = measure_text(action.label, TypographyRole.CONTROL.size)
        if TypographyRole.CONTROL.weight >= 600 and w > 0:
            w += 1
        return max(
            CONTENT_PANEL_MIN_ACTION_WIDTH, w + CONTENT_PANEL_ACTION_PADDING_H * 2
        )

    def action_height(self) -> int:
        return self.theme.density.control_height

    def action_rows(self, content_width: int):
        if not self.actions or content_width <= 0:
            return []
        rows = []
        current = []
        x = 0
        for index, action in enumerate(self.actions):
            w = self.action_width(action)
            if current and x + w > content_width:
                rows.append(current)
                current = []
                x = 0
            current.append(index)
            x += w + CONTENT_PANEL_ACTIONS_GAP
        if current:
            rows.append(current)
        return rows

    def preferred_content_width(self) -> int:
        w = CONTENT_PANEL_PREFERRED_WIDTH
        for paragraph in str(self.title).split("\n"):
            tw, _ = measure_text(paragraph, CONTENT_PANEL_TITLE_FONT_SIZE)
            if tw > 0:
                tw += 1
                if tw > w:
                    w = tw
        for paragraph in str(self.body).split("\n"):
            bw, _ = measure_text(paragraph, CONTENT_PANEL_BODY_FONT_SIZE)
            if bw > w:
                w = bw
        if self.actions:
            row_w = 0
            for index, action in enumerate(self.actions):
                row_w += self.action_width(action)
                if index > 0:
                    row_w += CONTENT_PANEL_ACTIONS_GAP
            if row_w > w:
                w = row_w
        if w < 1:
            w = 1
        return w

    def block_height(self, content_width: int) -> int:
        if content_width <= 0:
            return 0
        y = 0
        placed = False
        if self.title != "":
            lines = wrap_text_width(
                self.title, CONTENT_PANEL_TITLE_FONT_SIZE, content_width, True
            )
            if lines:
                y += len(lines) * CONTENT_PANEL_TITLE_LINE_HEIGHT
                placed = True
        if self.body != "":
            lines = wrap_text_width(
                self.body, CONTENT_PANEL_BODY_FONT_SIZE, content_width, False
            )
            if lines:
                if placed:
                    y += CONTENT_PANEL_GAP
                y += len(lines) * CONTENT_PANEL_BODY_LINE_HEIGHT
                placed = True
        rows = self.action_rows(content_width)
        if rows:
            if placed:
                y += CONTENT_PANEL_GAP
            y += CONTENT_PANEL_ACTIONS_EXTRA_TOP
            y += len(rows) * self.action_height() + (len(rows) - 1) * CONTENT_PANEL_ACTIONS_GAP
        return y

    def height_for_width(self, width: int) -> int:
        """Return the outer height including all wrapped text and action rows."""
        inset = CARD_CHROME + self.theme.density.card_padding
        return inset * 2 + self.block_height(width - inset * 2)

    def preferred_size(self):
        inset = CARD_CHROME + self.theme.density.card_padding
        content_w = self.preferred_content_width()
        content_h = self.block_height(content_w)
        return content_w + inset * 2, content_h + inset * 2

    def compute_layout(self, width: int, height: int) -> _ContentPanelLayout:
        layout = _ContentPanelLayout()
        if width <= 0 or height <= 0:
            return layout
        inset = CARD_CHROME + self.theme.density.card_padding
        layout.shape = Rect(0, 0, width, height).inset(CARD_CHROME)
        layout.content = Rect(
            inset, inset, max(0, width - inset * 2), max(0, height - inset * 2)
        )
        if layout.content.w <= 0 or layout.content.h <= 0:
            return layout
        x = layout.content.x
        w = layout.content.w
        y = layout.content.y
        # Reserve whole action rows before fitting text into a fixed-height panel.
        text_bottom = y + layout.content.h
        action_h = self.action_height()
        step = action_h + CONTENT_PANEL_ACTIONS_GAP
        capacity = (layout.content.h - CONTENT_PANEL_ACTIONS_EXTRA_TOP + CONTENT_PANEL_ACTIONS_GAP) // step
        layout.action_rows = self.action_rows(w)[:max(0, capacity)]
        if layout.action_rows:
            text_bottom -= CONTENT_PANEL_GAP + CONTENT_PANEL_ACTIONS_EXTRA_TOP
            text_bottom -= len(layout.action_rows) * step - CONTENT_PANEL_ACTIONS_GAP
        placed = False
        if self.title != "":
            layout.title_lines = wrap_text_width(
                self.title, CONTENT_PANEL_TITLE_FONT_SIZE, w, True
            )
            limit = max(0, (text_bottom - y) // CONTENT_PANEL_TITLE_LINE_HEIGHT)
            layout.title_lines = layout.title_lines[:limit]
            if layout.title_lines:
                title_h = len(layout.title_lines) * CONTENT_PANEL_TITLE_LINE_HEIGHT
                layout.title = Rect(x, y, w, title_h)
                y += title_h
                placed = True
        if self.body != "":
            layout.body_lines = wrap_text_width(
                self.body, CONTENT_PANEL_BODY_FONT_SIZE, w, False
            )
            remaining = text_bottom - y - (CONTENT_PANEL_GAP if placed else 0)
            limit = max(0, remaining // CONTENT_PANEL_BODY_LINE_HEIGHT)
            layout.body_lines = layout.body_lines[:limit]
            if layout.body_lines:
                if placed:
                    y += CONTENT_PANEL_GAP
                body_h = len(layout.body_lines) * CONTENT_PANEL_BODY_LINE_HEIGHT
                layout.body = Rect(x, y, w, body_h)
                y += body_h
                placed = True
        if layout.action_rows:
            if placed:
                y += CONTENT_PANEL_GAP
            y += CONTENT_PANEL_ACTIONS_EXTRA_TOP
            align = self.effective_align()
            for row in layout.action_rows:
                row_w = 0
                for index, action_index in enumerate(row):
                    if index > 0:
                        row_w += CONTENT_PANEL_ACTIONS_GAP
                    row_w += self.action_width(self.actions[action_index])
                start_x = x
                if align == ContentAlign.CENTER:
                    start_x = x + max(0, (w - row_w) // 2)
                elif align == ContentAlign.RIGHT:
                    start_x = x + max(0, w - row_w)
                cursor = start_x
                for action_index in row:
                    action_w = min(w, self.action_width(self.actions[action_index]))
                    layout.actions.append(Rect(cursor, y, action_w, action_h))
                    cursor += action_w + CONTENT_PANEL_ACTIONS_GAP
                y += action_h + CONTENT_PANEL_ACTIONS_GAP
        return layout

    def effective_size(self):
        if self.rect.w <= 0:
            return self.preferred_size()
        if self.rect.h <= 0:
            return self.rect.w, self.height_for_width(self.rect.w)
        return self.rect.w, self.rect.h

    def container_bounds(self) -> Rect:
        """Local bounds of the outer container shell shape."""
        w, h = self.effective_size()
        return self.compute_layout(w, h).shape

    def content_bounds(self) -> Rect:
        """Local bounds of the padded content area."""
        w, h = self.effective_size()
        return self.compute_layout(w, h).content

    def title_bounds(self) -> Rect:
        """Local bounds of the wrapped title block."""
        w, h = self.effective_size()
        return self.compute_layout(w, h).title

    def body_bounds(self) -> Rect:
        """Local bounds of the wrapped body block."""
        w, h = self.effective_size()
        return self.compute_layout(w, h).body

    def action_bounds(self, index: int) -> Rect:
        """Local bounds of action index, or an empty Rect when out of range."""
        w, h = self.effective_size()
        layout = self.compute_layout(w, h)
        if index < 0 or index >= len(layout.actions):
            return Rect(0, 0, 0, 0)
        return layout.actions[index]

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.effective_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint_content(layer)
        alpha = CONTENT_PANEL_DISABLED_OPACITY if self.disabled else 1.0
        if alpha < 0.999:
            dst.composite_layer(self.rect.x, self.rect.y, layer, alpha)
        else:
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
        align = self.effective_align()
        if layout.title_lines and layout.title.w > 0:
            for index, line in enumerate(layout.title_lines):
                line_rect = Rect(
                    layout.title.x,
                    layout.title.y + index * CONTENT_PANEL_TITLE_LINE_HEIGHT,
                    layout.title.w,
                    CONTENT_PANEL_TITLE_LINE_HEIGHT,
                )
                fitted = fit_text_width(
                    line, CONTENT_PANEL_TITLE_FONT_SIZE, layout.title.w
                )
                self._draw_aligned_text(
                    layer,
                    fitted,
                    CONTENT_PANEL_TITLE_FONT_SIZE,
                    palette.color(ColorRole.TEXT),
                    line_rect,
                    True,
                    align,
                )
        if layout.body_lines and layout.body.w > 0:
            for index, line in enumerate(layout.body_lines):
                line_rect = Rect(
                    layout.body.x,
                    layout.body.y + index * CONTENT_PANEL_BODY_LINE_HEIGHT,
                    layout.body.w,
                    CONTENT_PANEL_BODY_LINE_HEIGHT,
                )
                fitted = fit_text_width(
                    line, CONTENT_PANEL_BODY_FONT_SIZE, layout.body.w
                )
                self._draw_aligned_text(
                    layer,
                    fitted,
                    CONTENT_PANEL_BODY_FONT_SIZE,
                    palette.color(ColorRole.MUTED),
                    line_rect,
                    False,
                    align,
                )
        action_radius = float(self.effective_radius(RadiusShape.CONTROL))
        for index, rect in enumerate(layout.actions):
            if index >= len(self.actions):
                break
            action = self.actions[index]
            paint_glass_button_shape(
                layer,
                rect,
                action.label,
                action.variant,
                style,
                palette,
                theme,
                action_radius,
            )

    @staticmethod
    def _draw_aligned_text(
        layer: Canvas,
        text: str,
        size: int,
        color,
        rect: Rect,
        bold: bool,
        align: ContentAlign,
    ) -> None:
        if layer is None or text == "" or rect.w <= 0:
            return
        if align == ContentAlign.CENTER:
            draw_text_centered(layer, text, size, color, rect, bold)
        elif align == ContentAlign.RIGHT:
            draw_text_right(layer, text, size, color, rect, bold)
        else:
            draw_text_left(layer, text, size, color, rect.x, rect, bold)


# Go-style alias kept for cross-platform documentation parity.
NewContentPanel = AetherContentPanel

__all__ = [
    "CONTENT_PANEL_ACTIONS_EXTRA_TOP",
    "CONTENT_PANEL_ACTIONS_GAP",
    "CONTENT_PANEL_ACTION_PADDING_H",
    "CONTENT_PANEL_BODY_FONT_SIZE",
    "CONTENT_PANEL_BODY_LINE_HEIGHT",
    "CONTENT_PANEL_DISABLED_OPACITY",
    "CONTENT_PANEL_GAP",
    "CONTENT_PANEL_MIN_ACTION_WIDTH",
    "CONTENT_PANEL_PREFERRED_WIDTH",
    "CONTENT_PANEL_TITLE_FONT_SIZE",
    "CONTENT_PANEL_TITLE_LINE_HEIGHT",
    "AetherContentPanel",
    "ContentAlign",
    "ContentPanelAction",
    "NewContentPanel",
    "content_align_from_key",
]
