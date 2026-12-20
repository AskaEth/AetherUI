# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Colour primitives: hex parsing, alpha scaling, mixing, compositing and WCAG contrast."""

from __future__ import annotations

import math
from typing import NamedTuple


def round_go(value: float) -> int:
    """Round half away from zero, matching Go's math.Round for non-negative values."""
    if value >= 0:
        return int(math.floor(value + 0.5))
    return -int(math.floor(-value + 0.5))


def clamp01(value: float) -> float:
    if value < 0:
        return 0.0
    if value > 1:
        return 1.0
    return value


def clamp_int(value: int, low: int, high: int) -> int:
    if value < low:
        return low
    if value > high:
        return high
    return value


class Color(NamedTuple):
    """Straight-alpha sRGB colour with channels in 0..255."""

    r: int
    g: int
    b: int
    a: int = 255

    def with_alpha(self, alpha: float) -> "Color":
        return with_alpha(self, alpha)

    def mix(self, other: "Color", amount: float) -> "Color":
        return mix(self, other, amount)

    def over(self, bottom: "Color") -> "Color":
        return composite_over(self, bottom)

    @property
    def luminance(self) -> float:
        return relative_luminance(self)

    def contrast(self, other: "Color") -> float:
        return contrast_ratio(self, other)

    def hex(self) -> str:
        return f"#{self.r:02x}{self.g:02x}{self.b:02x}"


def parse_hex(hex_value: str) -> Color:
    """Parse "#rrggbb" (or "rrggbb", "#rgb") into an opaque colour; invalid yields black opaque."""
    s = str(hex_value).strip()
    if s.startswith("#"):
        s = s[1:]
    if len(s) == 3:
        s = "".join(ch * 2 for ch in s)
    if len(s) != 6:
        return Color(0, 0, 0, 255)
    try:
        value = int(s, 16)
    except ValueError:
        return Color(0, 0, 0, 255)
    return Color((value >> 16) & 0xFF, (value >> 8) & 0xFF, value & 0xFF, 255)


def with_alpha(color: Color, alpha: float) -> Color:
    """Scale the colour alpha by alpha (clamped to 0..1)."""
    a = clamp01(alpha)
    return Color(color.r, color.g, color.b, round_go(a * color.a))


def mix(a: Color, b: Color, amount: float) -> Color:
    """Linearly interpolate two colours (including alpha) by amount 0..1."""
    t = clamp01(amount)

    def channel(x: int, y: int) -> int:
        return round_go(x + (y - x) * t)

    return Color(channel(a.r, b.r), channel(a.g, b.g), channel(a.b, b.b), channel(a.a, b.a))


def composite_over(top: Color, bottom: Color) -> Color:
    """Composite top over bottom using source-over (straight-alpha inputs)."""
    ta = top.a / 255.0
    ba = bottom.a / 255.0
    out_a = ta + ba * (1.0 - ta)
    if out_a <= 0.0:
        return Color(0, 0, 0, 0)

    def channel(t: int, b: int) -> int:
        v = (float(t) * ta + float(b) * ba * (1.0 - ta)) / out_a
        return clamp_int(round_go(v), 0, 255)

    return Color(
        channel(top.r, bottom.r),
        channel(top.g, bottom.g),
        channel(top.b, bottom.b),
        round_go(out_a * 255.0),
    )


def _linearize(channel: float) -> float:
    if channel <= 0.04045:
        return channel / 12.92
    return ((channel + 0.055) / 1.055) ** 2.4


def relative_luminance(color: Color) -> float:
    """WCAG relative luminance from the RGB channels."""
    r = _linearize(color.r / 255.0)
    g = _linearize(color.g / 255.0)
    b = _linearize(color.b / 255.0)
    return 0.2126 * r + 0.7152 * g + 0.0722 * b


def contrast_ratio(a: Color, b: Color) -> float:
    """WCAG contrast ratio between two colours."""
    la = relative_luminance(a)
    lb = relative_luminance(b)
    lighter = max(la, lb)
    darker = min(la, lb)
    return (lighter + 0.05) / (darker + 0.05)


# Go-style aliases kept for cross-platform documentation parity.
ParseHex = parse_hex
WithAlpha = with_alpha
Mix = mix
CompositeOver = composite_over
RelativeLuminance = relative_luminance
ContrastRatio = contrast_ratio
