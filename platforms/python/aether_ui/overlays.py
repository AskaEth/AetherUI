# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Floating overlays: modal dialog and status toast.

Floating layers keep their own surface regardless of ContainerMode. Both embed Component so
local surface/transparency/radius/container overrides win over the theme. Dialog backdrop
strength is configurable through presets or an exact 0..1 override; toast timing is a
host-driven state field with no internal event loop.
"""

from __future__ import annotations

from dataclasses import dataclass, field
from enum import IntEnum
from typing import Optional

from .color import Color, clamp01, round_go, with_alpha
from .components import DISABLED_ALPHA, Component, _scale_rect_around_center
from .font import draw_text_centered, draw_text_left, fit_text_width, measure_text, trim_text
from .render import (
    CONTROL_CHROME,
    Canvas,
    Rect,
    fill_masked,
    paint_capsule_line,
    paint_circle,
    paint_focus_ring,
    paint_glass_surface,
    paint_shadows,
    paint_soft_shadow,
)
from .surface import SurfaceStyle
from .theme import Theme
from .tokens import (
    MOTION_PRESS_SCALE,
    SPACING,
    ColorRole,
    RadiusShape,
    ThemeMode,
    TransparencyLevel,
    TypographyRole,
    shadow_directional,
    shadows_float,
)

# Web .ae-dialog width min(100% - 32px, 520px).
DIALOG_MAX_WIDTH = 520
# tokens.spacing[3] = 16: outer viewport margin on each side.
DIALOG_EDGE_MARGIN = SPACING[3]
# tokens.spacing[2] = 12: horizontal padding for action button labels.
DIALOG_ACTION_PADDING = SPACING[2]
# tokens.spacing[4] = 24: visible close button hit target.
DIALOG_CLOSE_SIZE = SPACING[4]
# tokens.spacing[2] = 12: gap between header row and body.
DIALOG_HEADER_BODY_GAP = SPACING[2]
# tokens.spacing[3] = 16: gap before the action row.
DIALOG_ACTIONS_GAP = SPACING[3]
# tokens.spacing[0] = 4: gap between action buttons.
DIALOG_ACTION_GAP = SPACING[0]
# tokens.spacing[1] = 8: dialog-in translateY offset.
DIALOG_OFFSET_Y = SPACING[1]
# Web dialog-in scale start 0.98 (mirrors motion.press.scale).
DIALOG_SCALE_START = MOTION_PRESS_SCALE
# Close glyph bounding size (Web close icon reference 10 px).
DIALOG_CLOSE_ICON_SIZE = 10.0
# Close glyph stroke width.
DIALOG_CLOSE_STROKE = 1.8
# Web --ae-modal-backdrop-ink light rgb(17 21 45).
DIALOG_BACKDROP_INK_LIGHT = Color(0x11, 0x15, 0x2D, 255)
# Web --ae-modal-backdrop-ink dark rgb(0 0 0).
DIALOG_BACKDROP_INK_DARK = Color(0, 0, 0, 255)

# Web Aether.toast 4000ms default auto-dismiss duration.
TOAST_DEFAULT_DURATION_MS = 4000
# tokens.spacing[6] * 8 (48 * 8 = 384): Web toast region width.
TOAST_PREFERRED_WIDTH = SPACING[6] * 8
# tokens.spacing[6] = 48: minimum toast surface height.
TOAST_MIN_HEIGHT = SPACING[6]
# tokens.spacing[2] = 12: vertical padding.
TOAST_PADDING_V = SPACING[2]
# tokens.spacing[3] = 16: horizontal padding.
TOAST_PADDING_H = SPACING[3]
# tokens.spacing[2] = 12: gap between status dot and message.
TOAST_CONTENT_GAP = SPACING[2]
# tokens.spacing[1] = 8: status dot diameter.
TOAST_DOT_SIZE = SPACING[1]
# tokens.spacing[1] = 8: Web toast-in translateY offset.
TOAST_ENTER_OFFSET_Y = SPACING[1]
# Web toast-leaving scale start 0.98 (mirrors motion.press.scale).
TOAST_ENTER_SCALE_START = MOTION_PRESS_SCALE


@dataclass
class _DialogLayout:
    card: Rect
    close: Rect
    title: Rect
    message_x: int = 0
    message_y: int = 0
    message_w: int = 0
    line_h: int = 0
    actions: list = field(default_factory=list)
    action_h: int = 0
    inner_w: int = 0


class DialogBackdrop(IntEnum):
    """Modal scrim strength presets; DEFAULT follows the transparency level."""

    DEFAULT = 0
    SUBTLE = 1
    STRONG = 2
    NONE = 3

    @property
    def key(self) -> str:
        return ("default", "subtle", "strong", "none")[int(self)]

    @classmethod
    def from_key(cls, key: str) -> "DialogBackdrop":
        folded = str(key).lower()
        for index, candidate in enumerate(("default", "subtle", "strong", "none")):
            if candidate == folded:
                return cls(index)
        return cls.DEFAULT

    def opacity(self, level: TransparencyLevel) -> float:
        if self == DialogBackdrop.SUBTLE:
            return 0.24
        if self == DialogBackdrop.STRONG:
            return 0.62
        if self == DialogBackdrop.NONE:
            return 0.0
        return level.dialog_backdrop_opacity


class ToastTone(IntEnum):
    """Semantic toast tone (mirrors Go ToastTone)."""

    INFO = 0
    SUCCESS = 1
    WARNING = 2
    DANGER = 3

    @property
    def key(self) -> str:
        return ("info", "success", "warning", "danger")[int(self)]


class AetherDialog(Component):
    """Modal overlay: configurable backdrop scrim plus centered panel with actions."""

    def __init__(
        self,
        theme: Optional[Theme] = None,
        title: str = "",
        message: str = "",
    ):
        super().__init__(theme)
        self.title = title
        self.message = message
        self.actions = []
        self.open = True
        self.progress = 1.0
        self.backdrop = DialogBackdrop.DEFAULT
        self.backdrop_override: Optional[float] = None
        self.hovered = False
        self.pressed = False
        self.disabled = False
        self.show_focus_ring = False
        self.rect = Rect(0, 0, 0, 0)

    def add_action(self, label: str) -> int:
        self.actions.append(label)
        return len(self.actions) - 1

    def show(self) -> None:
        self.open = True
        self.progress = 1.0

    def hide(self) -> None:
        self.open = False
        self.progress = 0.0

    def set_open(self, value: bool) -> None:
        if value:
            self.show()
        else:
            self.hide()

    def set_progress(self, progress: float) -> None:
        self.progress = clamp01(progress)

    def set_backdrop(self, preset) -> None:
        self.backdrop = (
            preset if isinstance(preset, DialogBackdrop) else DialogBackdrop(int(preset))
        )
        self.backdrop_override = None

    def set_backdrop_opacity(self, opacity: float) -> None:
        self.backdrop_override = clamp01(opacity)

    def clear_backdrop_opacity(self) -> None:
        self.backdrop_override = None

    def effective_backdrop_opacity(self) -> float:
        if self.backdrop_override is not None:
            return clamp01(self.backdrop_override)
        backdrop = (
            self.backdrop
            if isinstance(self.backdrop, DialogBackdrop)
            else DialogBackdrop(int(self.backdrop))
        )
        return backdrop.opacity(self.effective_transparency())

    def message_lines(self):
        if self.message == "":
            return []
        return self.message.split("\n")

    def action_height(self) -> int:
        if not self.actions:
            return 0
        return self.theme.density.control_height

    def desired_card_height(self) -> int:
        pad = self.theme.density.card_padding
        height = pad * 2 + DIALOG_CLOSE_SIZE
        message_height = len(self.message_lines()) * TypographyRole.BODY.line_height
        if message_height > 0:
            height += DIALOG_HEADER_BODY_GAP + message_height
        action_height = self.action_height()
        if action_height > 0:
            height += DIALOG_ACTIONS_GAP + action_height
        return height

    def preferred_size(self):
        return (
            DIALOG_MAX_WIDTH + DIALOG_EDGE_MARGIN * 2,
            self.desired_card_height() + DIALOG_EDGE_MARGIN * 2,
        )

    def action_widths(self):
        widths = []
        for label in self.actions:
            w, _ = measure_text(label, TypographyRole.CONTROL.size)
            if TypographyRole.CONTROL.weight >= 600:
                w += 1
            widths.append(max(56, w + DIALOG_ACTION_PADDING * 2))
        return widths

    def compute_layout(self, width: int, height: int) -> _DialogLayout:
        if width <= 0 or height <= 0:
            return _DialogLayout(Rect(0, 0, 0, 0), Rect(0, 0, 0, 0), Rect(0, 0, 0, 0))
        card_w = min(DIALOG_MAX_WIDTH, max(0, width - DIALOG_EDGE_MARGIN * 2))
        card_h = min(
            self.desired_card_height(),
            max(0, height - DIALOG_EDGE_MARGIN * 2),
        )
        card = Rect(
            (width - card_w) // 2,
            (height - card_h) // 2,
            card_w,
            card_h,
        )
        return self.layout_for_card(card)

    def layout_for_card(self, card: Rect) -> _DialogLayout:
        pad = self.theme.density.card_padding
        inner_w = max(0, card.w - pad * 2)
        layout = _DialogLayout(
            card=card,
            close=Rect(
                card.x + card.w - pad - DIALOG_CLOSE_SIZE,
                card.y + pad,
                DIALOG_CLOSE_SIZE,
                DIALOG_CLOSE_SIZE,
            ),
            title=Rect(
                card.x + pad,
                card.y + pad,
                max(0, inner_w - DIALOG_CLOSE_SIZE - SPACING[1]),
                DIALOG_CLOSE_SIZE,
            ),
            inner_w=inner_w,
            line_h=TypographyRole.BODY.line_height,
        )
        cursor_y = card.y + pad + DIALOG_CLOSE_SIZE
        lines = self.message_lines()
        if lines:
            cursor_y += DIALOG_HEADER_BODY_GAP
            layout.message_x = card.x + pad
            layout.message_y = cursor_y
            layout.message_w = inner_w
            cursor_y += len(lines) * layout.line_h
        action_height = self.action_height()
        if action_height > 0:
            widths = self.action_widths()
            total = sum(widths) + DIALOG_ACTION_GAP * max(0, len(widths) - 1)
            x = card.x + card.w - pad - total
            y = card.y + card.h - pad - action_height
            layout.action_h = action_height
            layout.actions = []
            for w in widths:
                layout.actions.append(Rect(x, y, w, action_height))
                x += w + DIALOG_ACTION_GAP
        return layout

    def _viewport(self) -> Rect:
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            return Rect(self.rect.x, self.rect.y, w, h)
        return self.rect

    def card_bounds(self) -> Rect:
        viewport = self._viewport()
        return self.compute_layout(viewport.w, viewport.h).card

    def close_bounds(self) -> Rect:
        viewport = self._viewport()
        return self.compute_layout(viewport.w, viewport.h).close

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        if not self.open:
            return
        progress = clamp01(self.progress)
        if progress <= 0:
            return
        theme = self.theme
        mode = theme.theme_mode
        scrim = self.effective_backdrop_opacity() * progress
        if scrim > 0:
            ink = DIALOG_BACKDROP_INK_DARK if mode == ThemeMode.DARK else DIALOG_BACKDROP_INK_LIGHT
            dst.fill_rect(
                self.rect.x,
                self.rect.y,
                self.rect.w,
                self.rect.h,
                with_alpha(ink, scrim),
            )

        base = self.compute_layout(self.rect.w, self.rect.h)
        scale = DIALOG_SCALE_START + (1.0 - DIALOG_SCALE_START) * progress
        card = _scale_rect_around_center(base.card, scale)
        card.y += round_go(DIALOG_OFFSET_Y * (1.0 - progress))
        layout = self.layout_for_card(card)

        layer = Canvas(self.rect.w, self.rect.h)
        style = self.resolve_surface_style()
        palette = self.palette()
        radius = float(self.effective_radius(RadiusShape.PANEL))
        shape = layout.card
        if shape.w > 0 and shape.h > 0:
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

            if self.title != "" and layout.title.w > 0:
                draw_text_left(
                    layer,
                    fit_text_width(
                        trim_text(self.title),
                        TypographyRole.SECTION_TITLE.size,
                        layout.title.w,
                    ),
                    TypographyRole.SECTION_TITLE.size,
                    palette.color(ColorRole.TEXT),
                    layout.title.x,
                    layout.title,
                    True,
                )
            lines = self.message_lines()
            if lines and layout.message_w > 0:
                y = layout.message_y
                for line in lines:
                    line_rect = Rect(layout.message_x, y, layout.message_w, layout.line_h)
                    if line != "":
                        draw_text_left(
                            layer,
                            fit_text_width(
                                line, TypographyRole.BODY.size, layout.message_w
                            ),
                            TypographyRole.BODY.size,
                            palette.color(ColorRole.TEXT),
                            layout.message_x,
                            line_rect,
                            False,
                        )
                    y += layout.line_h

            self._paint_close_button(layer, layout, style, palette)
            self._paint_actions(layer, layout, style, palette, theme)

        if self.disabled:
            dst.composite_layer(self.rect.x, self.rect.y, layer, DISABLED_ALPHA)
        else:
            dst.composite_layer(self.rect.x, self.rect.y, layer)

        if self.show_focus_ring and shape.w > 0 and shape.h > 0:
            focus_layer = Canvas(self.rect.w, self.rect.h)
            close_radius = float(self.effective_radius(RadiusShape.MICRO))
            paint_focus_ring(
                focus_layer, layout.close, close_radius, palette.color(ColorRole.PRIMARY)
            )
            alpha = DISABLED_ALPHA if self.disabled else 1.0
            dst.composite_layer(self.rect.x, self.rect.y, focus_layer, alpha)

    def _paint_close_button(
        self,
        layer: Canvas,
        layout: _DialogLayout,
        style: SurfaceStyle,
        palette,
    ) -> None:
        close_rect = layout.close
        if close_rect.w <= 0 or close_rect.h <= 0:
            return
        radius = float(self.effective_radius(RadiusShape.MICRO))
        if self.hovered or self.pressed:
            alpha = style.pressed_overlay_opacity if self.pressed else style.hover_opacity
            fill_masked(
                layer,
                close_rect,
                radius,
                with_alpha(palette.color(ColorRole.MIST), alpha),
            )
        cx = float(close_rect.x) + float(close_rect.w) / 2.0
        cy = float(close_rect.y) + float(close_rect.h) / 2.0
        half = DIALOG_CLOSE_ICON_SIZE / 2.0
        glyph = palette.color(ColorRole.MUTED)
        if self.hovered or self.pressed:
            glyph = palette.color(ColorRole.PRIMARY)
        paint_capsule_line(
            layer, cx - half, cy - half, cx + half, cy + half, DIALOG_CLOSE_STROKE, glyph, 1.0
        )
        paint_capsule_line(
            layer, cx + half, cy - half, cx - half, cy + half, DIALOG_CLOSE_STROKE, glyph, 1.0
        )

    def _paint_actions(
        self,
        layer: Canvas,
        layout: _DialogLayout,
        style: SurfaceStyle,
        palette,
        theme: Theme,
    ) -> None:
        mode = theme.theme_mode
        radius = float(self.effective_radius(RadiusShape.CONTROL))
        for index, rect in enumerate(layout.actions):
            if rect.w <= 0 or rect.h <= 0:
                continue
            label = self.actions[index] if index < len(self.actions) else ""
            primary = index == len(self.actions) - 1
            if primary:
                base = palette.color(ColorRole.PRIMARY)
                text_color = palette.color(ColorRole.ON_PRIMARY)
                tint = base
                pair = base
                fill = style.action_opacity
            else:
                base = palette.color(ColorRole.SURFACE)
                text_color = palette.color(ColorRole.TEXT)
                tint = palette.color(ColorRole.MIST)
                pair = palette.color(ColorRole.PEACH)
                fill = style.fill_opacity
            paint_soft_shadow(layer, rect, radius, shadow_directional(mode))
            paint_glass_surface(layer, rect, radius, theme, style, base, tint, pair, fill, True)
            if label != "":
                draw_text_centered(
                    layer,
                    fit_text_width(
                        label,
                        TypographyRole.CONTROL.size,
                        max(0, rect.w - DIALOG_ACTION_PADDING * 2),
                    ),
                    TypographyRole.CONTROL.size,
                    text_color,
                    rect,
                    True,
                )


class AetherToast(Component):
    """Floating status toast with four semantic tones and host-driven timer progress."""

    def __init__(
        self,
        theme: Optional[Theme] = None,
        text: str = "",
        tone=ToastTone.INFO,
    ):
        super().__init__(theme)
        self.text = text
        self.tone = tone if isinstance(tone, ToastTone) else ToastTone(int(tone))
        self.active = True
        self.leaving = False
        self.progress = 1.0
        self.duration_ms = TOAST_DEFAULT_DURATION_MS
        self.timer_progress = 0.0
        self.rect = Rect(0, 0, 0, 0)

    def show(self) -> None:
        self.active = True
        self.leaving = False
        self.progress = 1.0

    def begin_dismiss(self) -> None:
        self.leaving = True

    def dismiss(self) -> None:
        self.active = False
        self.leaving = False
        self.progress = 0.0

    def set_progress(self, progress: float) -> None:
        self.progress = clamp01(progress)

    def set_duration(self, ms: int) -> None:
        if ms < 0:
            ms = 0
        self.duration_ms = int(ms)

    def set_timer_progress(self, progress: float) -> None:
        self.timer_progress = clamp01(progress)

    def remaining_fraction(self) -> float:
        return 1.0 - clamp01(self.timer_progress)

    def lines(self):
        if self.text == "":
            return []
        return self.text.split("\n")

    def preferred_size(self):
        max_line_width = 0
        lines = self.lines()
        for line in lines:
            w, _ = measure_text(line, TypographyRole.CONTROL.size)
            if w > max_line_width:
                max_line_width = w
        content_width = TOAST_DOT_SIZE + TOAST_CONTENT_GAP + max_line_width + TOAST_PADDING_H * 2
        shape_width = max(TOAST_PREFERRED_WIDTH, content_width)
        content_height = len(lines) * TypographyRole.CONTROL.line_height
        shape_height = max(TOAST_MIN_HEIGHT, content_height + TOAST_PADDING_V * 2)
        return shape_width + CONTROL_CHROME * 2, shape_height + CONTROL_CHROME * 2

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        if not self.active or self.progress <= 0:
            return
        progress = clamp01(self.progress)
        layer = Canvas(self.rect.w, self.rect.h)
        shape = Rect(0, 0, self.rect.w, self.rect.h).inset(CONTROL_CHROME)
        if shape.w <= 0 or shape.h <= 0:
            return
        scale = TOAST_ENTER_SCALE_START + (1.0 - TOAST_ENTER_SCALE_START) * progress
        shape = _scale_rect_around_center(shape, scale)
        shape.y += round_go(TOAST_ENTER_OFFSET_Y * (1.0 - progress))
        if shape.w <= 0 or shape.h <= 0:
            return

        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        mode = theme.theme_mode
        radius = float(self.effective_radius(RadiusShape.CONTROL))
        paint_shadows(layer, shape, radius, shadows_float(mode))

        if self.tone == ToastTone.SUCCESS:
            base = palette.color(ColorRole.SUCCESS_SOFT)
            text_color = palette.color(ColorRole.SUCCESS)
            tint = palette.color(ColorRole.MINT)
            pair = palette.color(ColorRole.MINT)
            dot_color = palette.color(ColorRole.SUCCESS)
            fill = style.status_opacity
        elif self.tone == ToastTone.WARNING:
            base = palette.color(ColorRole.WARNING_SOFT)
            text_color = palette.color(ColorRole.WARNING)
            tint = palette.color(ColorRole.PEACH)
            pair = palette.color(ColorRole.PEACH)
            dot_color = palette.color(ColorRole.WARNING)
            fill = style.status_opacity
        elif self.tone == ToastTone.DANGER:
            base = palette.color(ColorRole.DANGER_SOFT)
            text_color = palette.color(ColorRole.DANGER)
            tint = palette.color(ColorRole.DANGER_SOFT)
            pair = palette.color(ColorRole.DANGER_SOFT)
            dot_color = palette.color(ColorRole.DANGER)
            fill = style.status_opacity
        else:
            base = palette.color(ColorRole.SURFACE)
            text_color = palette.color(ColorRole.TEXT)
            tint = palette.color(ColorRole.MIST)
            pair = palette.color(ColorRole.PEACH)
            dot_color = palette.color(ColorRole.ACCENT)
            fill = style.fill_opacity
        paint_glass_surface(layer, shape, radius, theme, style, base, tint, pair, fill, True)

        line_height = TypographyRole.CONTROL.line_height
        dot_center_x = float(shape.x + TOAST_PADDING_H) + float(TOAST_DOT_SIZE) / 2.0
        dot_center_y = float(shape.y + TOAST_PADDING_V) + float(line_height) / 2.0
        paint_circle(
            layer, dot_center_x, dot_center_y, float(TOAST_DOT_SIZE) / 2.0, dot_color, 1.0
        )
        text_x = shape.x + TOAST_PADDING_H + TOAST_DOT_SIZE + TOAST_CONTENT_GAP
        text_w = max(0, shape.x + shape.w - TOAST_PADDING_H - text_x)
        cursor_y = shape.y + TOAST_PADDING_V
        for line in self.lines():
            line_rect = Rect(text_x, cursor_y, text_w, line_height)
            if line != "" and text_w > 0:
                draw_text_left(
                    layer,
                    fit_text_width(line, TypographyRole.CONTROL.size, text_w),
                    TypographyRole.CONTROL.size,
                    text_color,
                    text_x,
                    line_rect,
                    True,
                )
            cursor_y += line_height
        dst.composite_layer(self.rect.x, self.rect.y, layer, progress)


# Go-style aliases kept for cross-platform documentation parity.
NewDialog = AetherDialog
NewToast = AetherToast
