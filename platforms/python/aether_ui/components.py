# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Component base and the five core Aether components.

Local overrides for surface mode, transparency level, radius grade and container switch
always win over the theme; clearing an override (None) restores following the theme.
"""

from __future__ import annotations

from typing import Optional

from .color import Color, clamp01, mix, round_go, with_alpha
from .font import draw_text_centered, draw_text_left, measure_text
from .palette import Palette
from .render import (
    CARD_CHROME,
    CONTROL_CHROME,
    Canvas,
    Rect,
    fill_masked,
    focus_highlight_color,
    paint_focus_ring,
    paint_glass_surface,
    paint_highlight,
    paint_shadows,
    paint_soft_shadow,
)
from .surface import SurfaceStyle, resolve_surface
from .theme import Theme, default_theme, resolve_container_mode
from .tokens import (
    COLOR_ROLE_COUNT,
    REDUCED_FILL_OPACITY,
    BadgeTone,
    ButtonVariant,
    ColorRole,
    ContainerMode,
    Density,
    RadiusMode,
    RadiusShape,
    ShadowSpec,
    SurfaceMode,
    ThemeMode,
    TransparencyLevel,
    TypographyRole,
    action_ink,
    motion_press_scale_for,
    nested_mix,
    nested_tint,
    shadow_directional,
    shadows,
    shadows_float,
    tint_pair,
    track_ink,
)

DISABLED_ALPHA = 0.55
BADGE_HEIGHT = 24
BADGE_HORIZONTAL_PADDING = 9
SWITCH_TRACK_WIDTH = 44
SWITCH_TRACK_HEIGHT = 24
SWITCH_KNOB_SIZE = 18
SWITCH_KNOB_PADDING = 3


def _scale_rect_around_center(rect: Rect, scale: float) -> Rect:
    if scale == 1.0:
        return rect
    w = round_go(rect.w * scale)
    h = round_go(rect.h * scale)
    return Rect(
        rect.x + int((rect.w - w) / 2),
        rect.y + int((rect.h - h) / 2),
        w,
        h,
    )


class Component:
    """Base for Aether components holding theme and optional local overrides."""

    def __init__(self, theme: Optional[Theme] = None):
        self.theme = theme if theme is not None else default_theme()
        self.surface_override: Optional[SurfaceMode] = None
        self.transparency_override: Optional[TransparencyLevel] = None
        self.radius_override: Optional[RadiusMode] = None
        self.container_override: Optional[ContainerMode] = None

    def set_theme(self, theme: Optional[Theme]) -> None:
        self.theme = theme if theme is not None else default_theme()

    def set_surface_mode_override(self, mode: Optional[SurfaceMode]) -> None:
        self.surface_override = mode

    def set_transparency_override(self, level: Optional[TransparencyLevel]) -> None:
        self.transparency_override = level

    def set_radius_mode_override(self, mode: Optional[RadiusMode]) -> None:
        self.radius_override = mode

    def set_container_mode_override(self, mode: Optional[ContainerMode]) -> None:
        self.container_override = mode

    def effective_surface_mode(self) -> SurfaceMode:
        if self.surface_override is not None:
            return self.surface_override
        return self.theme.surface_mode

    def effective_transparency(self) -> TransparencyLevel:
        if self.transparency_override is not None:
            return self.transparency_override
        return self.theme.transparency_level

    def effective_radius_mode(self) -> RadiusMode:
        if self.radius_override is not None:
            return self.radius_override
        return self.theme.radius_mode

    def effective_container_mode(self) -> ContainerMode:
        return resolve_container_mode(self.theme, self.container_override)

    def resolve_surface_style(self) -> SurfaceStyle:
        return resolve_surface(self.theme, self.surface_override, self.transparency_override)

    def effective_radius(self, shape: RadiusShape) -> int:
        return shape.radius(self.effective_radius_mode())

    def palette(self) -> Palette:
        return self.theme.palette()

    def color(self, role: ColorRole) -> Color:
        return self.theme.color(role)


class GlassCard(Component):
    """Frosted glass card/panel with tint, elevation and nested-layer differentiation.

    Container shells render only when ContainerMode resolves to ON (default OFF); OFF keeps
    layout and state but draws no shell (no shadow, fill, wash or highlight).
    """

    def __init__(self, theme: Optional[Theme] = None):
        super().__init__(theme)
        self.tint: ColorRole = ColorRole.MIST
        self.pair: ColorRole = tint_pair(ColorRole.MIST)
        self.elevated = False
        self.nesting_depth = 0
        self.rect = Rect(0, 0, 0, 0)

    def set_tint(self, tint: ColorRole) -> None:
        self.tint = tint
        self.pair = tint_pair(tint)

    def set_tint_pair(self, tint: ColorRole, pair: ColorRole) -> None:
        self.tint = tint
        self.pair = pair

    def set_nesting_depth(self, depth: int) -> None:
        self.nesting_depth = max(0, min(int(depth), 3))

    def content_padding(self) -> int:
        return self.theme.density.card_padding + CARD_CHROME

    def preferred_size(self):
        pad = self.theme.density.card_padding
        return 200 + pad * 2 + 2 * CARD_CHROME, 96 + pad * 2 + 2 * CARD_CHROME

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        if self.effective_container_mode() == ContainerMode.OFF:
            return
        w, h = self.rect.w, self.rect.h
        layer = Canvas(w, h)
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        radius = float(self.effective_radius(RadiusShape.PANEL))
        shape = Rect(0, 0, w, h).inset(CARD_CHROME)
        if shape.w <= 0 or shape.h <= 0:
            return

        specs = shadows_float(theme.theme_mode) if self.elevated else shadows(theme.theme_mode)
        paint_shadows(layer, shape, radius, specs)

        base = palette.color(ColorRole.SURFACE)
        fill = style.fill_opacity
        if self.nesting_depth > 0 and self.surface_override is None:
            depth = self.nesting_depth
            base = mix(base, palette.color(nested_tint(depth)), nested_mix(depth))
            fill = min(1.0, fill + style.surface_mode.layer_opacity_step * depth)
        tint_role = self.tint
        if not (0 <= int(tint_role) < COLOR_ROLE_COUNT):
            tint_role = ColorRole.MIST
        pair_role = self.pair
        if not (0 <= int(pair_role) < COLOR_ROLE_COUNT):
            pair_role = tint_pair(tint_role)
        paint_glass_surface(
            layer,
            shape,
            radius,
            theme,
            style,
            base,
            palette.color(tint_role),
            palette.color(pair_role),
            fill,
            True,
        )
        dst.composite_layer(self.rect.x, self.rect.y, layer)


class AetherButton(Component):
    """Painted button with primary/secondary/danger variants and interaction states."""

    def __init__(
        self,
        theme: Optional[Theme] = None,
        text: str = "",
        variant: ButtonVariant = ButtonVariant.PRIMARY,
    ):
        super().__init__(theme)
        self.text = text
        self.variant = variant if isinstance(variant, ButtonVariant) else ButtonVariant(int(variant))
        self.hovered = False
        self.pressed = False
        self.disabled = False
        self.show_focus_ring = False
        self.press_scale = 1.0
        self.rect = Rect(0, 0, 0, 0)

    def effective_press_scale(self) -> float:
        return 1.0 if self.press_scale <= 0 else self.press_scale

    def press(self) -> None:
        if self.disabled:
            return
        self.pressed = True
        self.press_scale = motion_press_scale_for(self.theme.reduced_motion)

    def release(self) -> None:
        self.pressed = False
        self.press_scale = 1.0

    def preferred_size(self):
        w, h = measure_text(self.text, TypographyRole.CONTROL.size)
        width = w + 32 + CONTROL_CHROME * 2
        if width < 72 + CONTROL_CHROME * 2:
            width = 72 + CONTROL_CHROME * 2
        control_height = self.theme.density.control_height
        height = control_height + CONTROL_CHROME * 2
        if h + 8 > control_height:
            height = h + 8 + CONTROL_CHROME * 2
        return width, height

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
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        mode = theme.theme_mode
        radius = float(self.effective_radius(RadiusShape.CONTROL))
        base_rect = Rect(0, 0, self.rect.w, self.rect.h).inset(CONTROL_CHROME)
        shape = _scale_rect_around_center(base_rect, self.effective_press_scale())
        if shape.w <= 0 or shape.h <= 0:
            return
        focus_visible = self.show_focus_ring
        focus_color = palette.color(ColorRole.PRIMARY)

        directional = shadow_directional(mode)
        if self.pressed:
            directional = ShadowSpec(
                directional.x,
                directional.y * 0.55,
                directional.blur * 0.75,
                directional.spread,
                directional.opacity * 0.8,
                directional.color,
            )
        elif self.hovered and not self.disabled:
            directional = ShadowSpec(
                directional.x + 1,
                directional.y + 1,
                directional.blur + 2,
                directional.spread,
                min(1.0, directional.opacity * 1.15),
                directional.color,
            )
        paint_soft_shadow(layer, shape, radius, directional)

        white = Color(255, 255, 255, 255)
        if self.variant in (ButtonVariant.PRIMARY, ButtonVariant.DANGER):
            if self.variant == ButtonVariant.PRIMARY:
                base = palette.color(ColorRole.PRIMARY)
                text_color = palette.color(ColorRole.ON_PRIMARY)
                on_fill = text_color
            else:
                base = palette.color(ColorRole.DANGER)
                text_color = palette.color(ColorRole.ON_DANGER)
                on_fill = text_color
            if self.pressed:
                base = mix(base, white, 0.06)
            elif self.hovered and not self.disabled:
                hover_mix = 0.06 if mode == ThemeMode.DARK else 0.08
                base = mix(base, white, hover_mix)
            focus_color = focus_highlight_color(base, on_fill)
            tint = base
            pair = base
            fill_opacity = style.action_opacity
        else:
            base = palette.color(ColorRole.SURFACE)
            text_color = palette.color(ColorRole.TEXT)
            tint = palette.color(ColorRole.MIST)
            pair = palette.color(ColorRole.PEACH)
            fill_opacity = style.fill_opacity
        paint_glass_surface(
            layer, shape, radius, theme, style, base, tint, pair, fill_opacity, True
        )

        if self.variant == ButtonVariant.SECONDARY and not self.disabled and (self.hovered or self.pressed):
            alpha = style.hover_opacity
            if self.pressed:
                alpha = style.pressed_overlay_opacity
            fill_masked(layer, shape, radius, palette.color(ColorRole.MIST), alpha)
        draw_text_centered(
            layer,
            self.text,
            TypographyRole.CONTROL.size,
            text_color,
            shape,
            TypographyRole.CONTROL.weight >= 600,
        )
        if focus_visible:
            paint_focus_ring(layer, shape, radius, focus_color)


class AetherBadge(Component):
    """Compact status badge with soft fills, semantic text and micro radius."""

    def __init__(
        self,
        theme: Optional[Theme] = None,
        text: str = "",
        tone: BadgeTone = BadgeTone.NEUTRAL,
    ):
        super().__init__(theme)
        self.text = text
        self.tone = tone if isinstance(tone, BadgeTone) else BadgeTone(int(tone))
        self.rect = Rect(0, 0, 0, 0)

    def preferred_size(self):
        w, _ = measure_text(self.text, TypographyRole.CAPTION.size)
        if TypographyRole.CAPTION.weight >= 600:
            w += 1
        width = w + BADGE_HORIZONTAL_PADDING * 2 + CONTROL_CHROME * 2
        if width < 48 + CONTROL_CHROME * 2:
            width = 48 + CONTROL_CHROME * 2
        return width, BADGE_HEIGHT + CONTROL_CHROME * 2

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        radius = float(self.effective_radius(RadiusShape.MICRO))
        shape = Rect(0, 0, self.rect.w, self.rect.h).inset(CONTROL_CHROME)
        if shape.w <= 0 or shape.h <= 0:
            return
        paint_soft_shadow(layer, shape, radius, shadows(theme.theme_mode)[0])

        if self.tone == BadgeTone.SUCCESS:
            base = palette.color(ColorRole.SUCCESS_SOFT)
            text_color = palette.color(ColorRole.SUCCESS)
            tint = palette.color(ColorRole.MINT)
            pair = palette.color(ColorRole.MINT)
            fill = style.status_opacity
        elif self.tone == BadgeTone.WARNING:
            base = palette.color(ColorRole.WARNING_SOFT)
            text_color = palette.color(ColorRole.WARNING)
            tint = palette.color(ColorRole.PEACH)
            pair = palette.color(ColorRole.PEACH)
            fill = style.status_opacity
        elif self.tone == BadgeTone.DANGER:
            base = palette.color(ColorRole.DANGER_SOFT)
            text_color = palette.color(ColorRole.DANGER)
            tint = palette.color(ColorRole.DANGER_SOFT)
            pair = palette.color(ColorRole.DANGER_SOFT)
            fill = style.status_opacity
        else:
            base = palette.color(ColorRole.SURFACE)
            text_color = palette.color(ColorRole.TEXT)
            tint = palette.color(ColorRole.MIST)
            pair = palette.color(ColorRole.PEACH)
            fill = style.fill_opacity
        paint_glass_surface(layer, shape, radius, theme, style, base, tint, pair, fill, True)
        draw_text_left(
            layer,
            self.text,
            TypographyRole.CAPTION.size,
            text_color,
            shape.x + BADGE_HORIZONTAL_PADDING,
            shape,
            TypographyRole.CAPTION.weight >= 600,
        )
        dst.composite_layer(self.rect.x, self.rect.y, layer)


class AetherSwitch(Component):
    """Painted toggle with track/knob transition and shared motion tokens."""

    def __init__(self, theme: Optional[Theme] = None, initially_checked: bool = False):
        super().__init__(theme)
        self.checked = bool(initially_checked)
        self.knob_progress = 1.0 if initially_checked else 0.0
        self.hovered = False
        self.disabled = False
        self.show_focus_ring = False
        self.rect = Rect(0, 0, 0, 0)

    def set_checked(self, value: bool) -> None:
        if self.checked == value:
            return
        self.checked = value
        self.knob_progress = 1.0 if value else 0.0

    def toggle(self) -> None:
        self.set_checked(not self.checked)

    def set_knob_progress(self, value: float) -> None:
        self.knob_progress = clamp01(value)

    def preferred_size(self):
        return SWITCH_TRACK_WIDTH + CONTROL_CHROME * 2, SWITCH_TRACK_HEIGHT + CONTROL_CHROME * 2

    def knob_radius(self, mode: RadiusMode) -> float:
        if mode == RadiusMode.SUBTLE:
            return 3.0
        if mode == RadiusMode.NONE:
            return 0.0
        return 5.0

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
        style = self.resolve_surface_style()
        palette = self.palette()
        theme = self.theme
        mode = theme.theme_mode
        progress = clamp01(self.knob_progress)
        radius = float(self.effective_radius(RadiusShape.MICRO))

        track_x = round_go((self.rect.w - SWITCH_TRACK_WIDTH) / 2.0)
        track_y = round_go((self.rect.h - SWITCH_TRACK_HEIGHT) / 2.0)
        track = Rect(track_x, track_y, SWITCH_TRACK_WIDTH, SWITCH_TRACK_HEIGHT)

        base_shadow = shadows(mode)[0]
        shadow = base_shadow
        if self.hovered and not self.disabled:
            shadow = ShadowSpec(
                shadow.x,
                shadow.y + 1,
                shadow.blur + 2,
                shadow.spread,
                min(1.0, shadow.opacity * 1.4),
                shadow.color,
            )
        paint_soft_shadow(layer, track, radius, shadow)

        off_color = track_ink(mode)
        on_color = action_ink(mode) if style.translucent else palette.color(ColorRole.PRIMARY)
        track_color = mix(off_color, on_color, progress)
        off_alpha = REDUCED_FILL_OPACITY
        on_alpha = REDUCED_FILL_OPACITY
        if style.translucent:
            off_alpha = style.track_opacity
            on_alpha = style.action_opacity
        track_alpha = off_alpha + (on_alpha - off_alpha) * progress
        fill_masked(layer, track, radius, track_color, track_alpha)
        paint_highlight(layer, track, radius, theme)
        if self.hovered and not self.disabled:
            fill_masked(layer, track, radius, palette.color(ColorRole.MIST), style.hover_opacity)

        knob_range = float(SWITCH_TRACK_WIDTH - SWITCH_KNOB_PADDING * 2 - SWITCH_KNOB_SIZE)
        knob_x = track_x + SWITCH_KNOB_PADDING + knob_range * progress
        knob_y = track_y + SWITCH_KNOB_PADDING
        knob = Rect(round_go(knob_x), round_go(knob_y), SWITCH_KNOB_SIZE, SWITCH_KNOB_SIZE)
        k_rad = self.knob_radius(self.effective_radius_mode())
        knob_shadow = ShadowSpec(
            shadow.x,
            shadow.y,
            shadow.blur,
            shadow.spread,
            min(1.0, base_shadow.opacity * 2.2),
            base_shadow.color,
        )
        paint_soft_shadow(layer, knob, k_rad, knob_shadow)
        knob_color = mix(
            palette.color(ColorRole.SURFACE),
            palette.color(ColorRole.ON_PRIMARY),
            progress,
        )
        fill_masked(layer, knob, k_rad, knob_color, 1.0)
        paint_highlight(layer, knob, k_rad, theme)

        if self.show_focus_ring:
            focus_color = palette.color(ColorRole.PRIMARY)
            if self.checked or progress >= 0.5:
                focus_color = focus_highlight_color(
                    on_color, palette.color(ColorRole.ON_PRIMARY)
                )
            paint_focus_ring(layer, track, radius, focus_color)


class AetherLabel(Component):
    """Text label using typography roles and semantic text colours."""

    def __init__(
        self,
        theme: Optional[Theme] = None,
        text: str = "",
        role: TypographyRole = TypographyRole.BODY,
        color_role: ColorRole = ColorRole.TEXT,
    ):
        super().__init__(theme)
        self.text = text
        self.role = role if isinstance(role, TypographyRole) else TypographyRole(int(role))
        self.color_role = color_role if isinstance(color_role, ColorRole) else ColorRole(int(color_role))
        self.bold = False
        self.rect = Rect(0, 0, 0, 0)

    def is_bold(self) -> bool:
        return self.bold or self.role.weight >= 600

    def preferred_size(self):
        w, h = measure_text(self.text, self.role.size)
        if self.is_bold():
            w += 1
        height = max(self.role.line_height, h)
        return w + 4, height

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None or not self.text:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        draw_text_left(
            layer,
            self.text,
            self.role.size,
            self.color(self.color_role),
            2,
            Rect(0, 0, self.rect.w, self.rect.h),
            self.is_bold(),
        )
        dst.composite_layer(self.rect.x, self.rect.y, layer)


def new_label(theme: Optional[Theme], text: str) -> AetherLabel:
    return AetherLabel(theme, text, TypographyRole.BODY, ColorRole.TEXT)


def new_label_with_role(
    theme: Optional[Theme],
    text: str,
    role: TypographyRole,
    color_role: ColorRole,
) -> AetherLabel:
    return AetherLabel(theme, text, role, color_role)


# Go-style name used in documentation tables.
NewGlassCard = GlassCard
NewButton = AetherButton
NewBadge = AetherBadge
NewSwitch = AetherSwitch
NewLabel = new_label
NewLabelWithRole = new_label_with_role
