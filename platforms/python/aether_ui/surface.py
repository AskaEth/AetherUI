# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Surface resolution composing surface mode, transparency level and reduced fallbacks."""

from __future__ import annotations

from dataclasses import dataclass
from typing import Optional

from .tokens import (
    REDUCED_BLUR,
    REDUCED_FILL_OPACITY,
    SurfaceMode,
    ThemeMode,
    TransparencyLevel,
)
from .theme import Theme, default_theme


@dataclass(frozen=True)
class SurfaceStyle:
    """Resolved surface values; opacities are 0..1 and blur_radius is a logical reference."""

    surface_mode: SurfaceMode
    transparency_level: TransparencyLevel
    translucent: bool
    fill_opacity: float
    action_opacity: float
    status_opacity: float
    soft_opacity: float
    track_opacity: float
    hover_opacity: float
    wash_start_opacity: float
    wash_middle_opacity: float
    wash_end_opacity: float
    blur_radius: int

    @property
    def pressed_overlay_opacity(self) -> float:
        return min(0.2, self.hover_opacity * 2.0)


def resolve_surface(
    theme: Optional[Theme],
    surface_override: Optional[SurfaceMode] = None,
    transparency_override: Optional[TransparencyLevel] = None,
) -> SurfaceStyle:
    """Compute the effective surface style.

    Local overrides win over the theme. Translucency requires host backdrop blur
    availability, no reduced-transparency flag, a non-reduced level and a non-solid
    surface mode; otherwise the opaque accessibility fallback applies.
    """
    if theme is None:
        theme = default_theme()
    mode = theme.surface_mode if surface_override is None else surface_override
    level = theme.transparency_level if transparency_override is None else transparency_override
    theme_mode: ThemeMode = theme.theme_mode

    translucent = (
        theme.backdrop_blur_available
        and not theme.reduced_transparency
        and not level.is_reduced
        and mode != SurfaceMode.SOLID
    )

    fill = REDUCED_FILL_OPACITY
    if translucent:
        fill = mode.opacity(theme_mode)
    action = 1.0
    status = 1.0
    soft = 1.0
    track = 1.0
    blur = REDUCED_BLUR
    if translucent:
        action = min(1.0, max(mode.action_control_opacity, level.action_opacity(theme_mode)))
        status = min(1.0, max(mode.status_control_opacity, level.status_opacity(theme_mode)))
        soft = level.soft_opacity(theme_mode)
        track = level.track_opacity(theme_mode)
        blur = mode.blur_radius
    hover = mode.hover_overlay_opacity(theme_mode)

    wash_level = TransparencyLevel.MICA if level.is_reduced else level
    return SurfaceStyle(
        surface_mode=mode,
        transparency_level=level,
        translucent=translucent,
        fill_opacity=fill,
        action_opacity=action,
        status_opacity=status,
        soft_opacity=soft,
        track_opacity=track,
        hover_opacity=hover,
        wash_start_opacity=wash_level.wash_start_opacity,
        wash_middle_opacity=wash_level.wash_middle_opacity,
        wash_end_opacity=wash_level.wash_end_opacity,
        blur_radius=blur,
    )


ResolveSurface = resolve_surface
