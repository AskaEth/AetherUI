# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Semantic palette resolution for the five paired palettes."""

from __future__ import annotations

from .color import Color, parse_hex
from .tokens import (
    COLOR_ROLE_COUNT,
    PALETTE_HEX,
    ColorRole,
    PaletteName,
    ThemeMode,
)

# PALETTE_HEX is indexed [palette][theme][role]; theme index 0 = light, 1 = dark.
_PALETTE_VALUES = tuple(
    tuple(tuple(parse_hex(hex_value) for hex_value in mode_values) for mode_values in palette)
    for palette in PALETTE_HEX
)


def palette_color(palette: PaletteName, mode: ThemeMode, role: ColorRole) -> Color:
    """Resolve a semantic role from tokens.palettes[palette][theme]."""
    pi = int(palette)
    if pi < 0 or pi >= len(_PALETTE_VALUES):
        pi = int(PaletteName.DEFAULT)
    mi = 1 if mode == ThemeMode.DARK else 0
    ri = int(role)
    if ri < 0 or ri >= COLOR_ROLE_COUNT:
        return Color(0, 0, 0, 0)
    return _PALETTE_VALUES[pi][mi][ri]


class Palette:
    """A palette/theme pair bound for convenient role lookup."""

    __slots__ = ("name", "mode")

    def __init__(self, name: PaletteName = PaletteName.DEFAULT, mode: ThemeMode = ThemeMode.LIGHT):
        self.name = name
        self.mode = mode

    def color(self, role: ColorRole) -> Color:
        return palette_color(self.name, self.mode, role)


# Go-style alias kept for cross-platform documentation parity.
PaletteColor = palette_color
