# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Immutable theme configuration and independent appearance axes."""

from __future__ import annotations

from dataclasses import dataclass, replace
from typing import Optional

from .color import Color
from .palette import Palette, palette_color
from .tokens import (
    ColorRole,
    ContainerMode,
    Density,
    PaletteName,
    RadiusMode,
    SurfaceMode,
    ThemeMode,
    TransparencyLevel,
)


@dataclass(frozen=True)
class Theme:
    """Immutable appearance configuration.

    Axes are independent: theme mode, palette, density, surface mode, transparency
    profile, radius grade, container shell switch and accessibility flags.
    """

    theme_mode: ThemeMode = ThemeMode.LIGHT
    palette_name: PaletteName = PaletteName.DEFAULT
    density: Density = Density.COMFORTABLE
    surface_mode: SurfaceMode = SurfaceMode.FROSTED
    transparency_level: TransparencyLevel = TransparencyLevel.MICA
    radius_mode: RadiusMode = RadiusMode.DEFAULT
    container_mode: ContainerMode = ContainerMode.OFF
    reduced_transparency: bool = False
    reduced_motion: bool = False
    backdrop_blur_available: bool = False

    def _copy(self, **changes) -> "Theme":
        return replace(self, **changes)

    def with_theme_mode(self, value: ThemeMode) -> "Theme":
        return self._copy(theme_mode=value)

    def with_palette_name(self, value: PaletteName) -> "Theme":
        return self._copy(palette_name=value)

    def with_density(self, value: Density) -> "Theme":
        return self._copy(density=value)

    def with_surface_mode(self, value: SurfaceMode) -> "Theme":
        return self._copy(surface_mode=value)

    def with_transparency_level(self, value: TransparencyLevel) -> "Theme":
        return self._copy(transparency_level=value)

    def with_radius_mode(self, value: RadiusMode) -> "Theme":
        return self._copy(radius_mode=value)

    def with_container_mode(self, value: ContainerMode) -> "Theme":
        return self._copy(container_mode=value)

    def with_reduced_transparency(self, value: bool) -> "Theme":
        return self._copy(reduced_transparency=bool(value))

    def with_reduced_motion(self, value: bool) -> "Theme":
        return self._copy(reduced_motion=bool(value))

    def with_backdrop_blur_available(self, value: bool) -> "Theme":
        return self._copy(backdrop_blur_available=bool(value))

    def with_surface_override(self, value: Optional[SurfaceMode]) -> "Theme":
        if value is None:
            return self._copy()
        return self._copy(surface_mode=value)

    def with_transparency_override(self, value: Optional[TransparencyLevel]) -> "Theme":
        if value is None:
            return self._copy()
        return self._copy(transparency_level=value)

    def with_radius_override(self, value: Optional[RadiusMode]) -> "Theme":
        if value is None:
            return self._copy()
        return self._copy(radius_mode=value)

    def with_container_override(self, value: Optional[ContainerMode]) -> "Theme":
        if value is None:
            return self._copy()
        return self._copy(container_mode=value)

    def color(self, role: ColorRole) -> Color:
        return palette_color(self.palette_name, self.theme_mode, role)

    def palette(self) -> Palette:
        return Palette(self.palette_name, self.theme_mode)


def default_theme() -> Theme:
    """Mirror tokens.defaults; backdrop blur is unavailable unless a host opts in."""
    return Theme()


def light_theme() -> Theme:
    return default_theme()


def dark_theme() -> Theme:
    return default_theme().with_theme_mode(ThemeMode.DARK)


def resolve_container_mode(theme: Optional[Theme], override: Optional[ContainerMode]) -> ContainerMode:
    """Resolve effective container switch: local override > theme > default OFF."""
    if override is not None:
        return override
    if theme is None:
        return ContainerMode.OFF
    return theme.container_mode


DefaultTheme = default_theme
LightTheme = light_theme
DarkTheme = dark_theme
ResolveContainerMode = resolve_container_mode
