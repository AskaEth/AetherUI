# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Loading spinner: AetherSpinner in orbit, prism, fold or echo style.

Angle (degrees, clockwise, 0 up) and Progress (0..1 variant phase) are host-driven state
fields. Under ReducedMotion the spinner keeps a static, recognisable silhouette
independent of Angle and Progress. Local surface / transparency / radius overrides are
inherited from Component (radius rounds fold panels; transparency scales ink opacity).
The element is flat and paints no container shell or solid border.
"""

from __future__ import annotations

import math
from enum import IntEnum
from typing import Optional

from .color import clamp01, round_go
from .components import Component
from .content import paint_ring
from .render import _blend, Canvas, Rect, paint_circle
from .theme import Theme
from .tokens import (
    RADIUS_SM,
    RADIUS_SUBTLE_MICRO,
    ColorRole,
    RadiusMode,
)

SPINNER_DEFAULT_SIZE = 24
SPINNER_SMALL_SIZE = 16
SPINNER_LARGE_SIZE = 32
SPINNER_DEFAULT_STROKE = 3
SPINNER_SMALL_STROKE = 2
SPINNER_LARGE_STROKE = 4
# Web animation cycle references (ms): ae-spin 900ms ring base, orbit 1.3s, prism 1.7s,
# fold 1.25s and echo 1.6s.
SPINNER_SPIN_CYCLE_MS = 900
SPINNER_ORBIT_CYCLE_MS = 1300
SPINNER_PRISM_CYCLE_MS = 1700
SPINNER_FOLD_CYCLE_MS = 1250
SPINNER_ECHO_CYCLE_MS = 1600


class SpinnerVariant(IntEnum):
    """Geometric loading indicator style."""

    ORBIT = 0
    PRISM = 1
    FOLD = 2
    ECHO = 3

    @property
    def key(self) -> str:
        return ("orbit", "prism", "fold", "echo")[int(self)]


def spinner_variant_from_key(key: str) -> SpinnerVariant:
    folded = str(key).strip().lower()
    for index, candidate in enumerate(("orbit", "prism", "fold", "echo")):
        if candidate == folded:
            return SpinnerVariant(index)
    return SpinnerVariant.ORBIT


def spinner_stroke_for_size(size: int) -> int:
    if size == SPINNER_SMALL_SIZE:
        return SPINNER_SMALL_STROKE
    if size == SPINNER_LARGE_SIZE:
        return SPINNER_LARGE_STROKE
    if size == SPINNER_DEFAULT_SIZE:
        return SPINNER_DEFAULT_STROKE
    stroke = round_go(float(size) / 8.0)
    if stroke < 1:
        stroke = 1
    maximum = int(size) // 2
    if maximum > 0 and stroke > maximum:
        stroke = maximum
    return stroke


def _effective_variant(variant) -> SpinnerVariant:
    if isinstance(variant, SpinnerVariant):
        return variant
    try:
        value = int(variant)
    except (TypeError, ValueError):
        return SpinnerVariant.ORBIT
    if 0 <= value <= int(SpinnerVariant.ECHO):
        return SpinnerVariant(value)
    return SpinnerVariant.ORBIT


def _normalize_degrees(angle: float) -> float:
    value = math.fmod(angle, 360.0)
    if value < 0:
        value += 360.0
    return value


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


def _blend_over(dst: Canvas, x: int, y: int, color, alpha: float) -> None:
    if alpha <= 0.0 or color.a == 0:
        return
    factor = clamp01(alpha) * (color.a / 255.0)
    _blend(dst.data, (y * dst.width + x) * 4, color.r, color.g, color.b, factor)


def _paint_ring_arc(
    dst: Canvas,
    cx: float,
    cy: float,
    radius: float,
    thickness: float,
    start_deg: float,
    span_deg: float,
    color,
    alpha: float,
) -> None:
    """Anti-aliased circular arc from start_deg spanning span_deg clockwise (0 up)."""
    if radius <= 0.0 or thickness <= 0.0 or span_deg <= 0.0 or alpha <= 0.0:
        return
    if span_deg >= 360.0:
        paint_ring(dst, cx, cy, radius, thickness, color, alpha)
        return
    start = _normalize_degrees(start_deg)
    span = min(span_deg, 360.0)
    half = thickness / 2.0
    min_x = max(0, int(math.floor(cx - radius - half - 1.0)))
    max_x = min(dst.width, int(math.ceil(cx + radius + half + 1.0)))
    min_y = max(0, int(math.floor(cy - radius - half - 1.0)))
    max_y = min(dst.height, int(math.ceil(cy + radius + half + 1.0)))
    for y in range(min_y, max_y):
        py = float(y) + 0.5
        for x in range(min_x, max_x):
            px = float(x) + 0.5
            dx = px - cx
            dy = py - cy
            radial = abs(math.hypot(dx, dy) - radius)
            cov_r = clamp01(half + 0.5 - radial)
            if cov_r <= 0.0:
                continue
            ang = _normalize_degrees(math.degrees(math.atan2(dx, -dy)))
            rel = _normalize_degrees(ang - start)
            cov_a = 1.0
            if rel > span:
                d_ang = min(rel - span, 360.0 - rel)
                arc_len = d_ang * math.pi / 180.0 * max(radius, 0.001)
                if arc_len >= 1.0:
                    continue
                cov_a = clamp01(1.0 - arc_len)
            _blend_over(dst, x, y, color, cov_r * cov_a * alpha)


def _paint_spinner_orbit(
    dst: Canvas,
    cx: float,
    cy: float,
    size: float,
    stroke: float,
    angle: float,
    progress: float,
    ink,
    ink_alpha: float,
) -> None:
    radius = size / 2.0 - stroke / 2.0
    if radius <= 0.0:
        return
    paint_ring(dst, cx, cy, radius, stroke, ink, 0.24 * ink_alpha)
    span = 40.0 + 100.0 * progress
    _paint_ring_arc(dst, cx, cy, radius, stroke, angle - span, span, ink, ink_alpha)
    theta = math.radians(angle)
    dot_x = cx + radius * math.sin(theta)
    dot_y = cy - radius * math.cos(theta)
    paint_circle(dst, dot_x, dot_y, max(1.0, stroke * 0.9), ink, ink_alpha)
    paint_circle(dst, cx, cy, size * 0.14, ink, 0.55 * ink_alpha)


def _paint_spinner_prism(
    dst: Canvas,
    cx: float,
    cy: float,
    size: float,
    angle: float,
    progress: float,
    ink,
    ink_alpha: float,
) -> None:
    scale = 1.0 - 0.16 * math.sin(math.pi * progress)
    if scale < 0.1:
        scale = 0.1
    verts = (
        (0.0, -0.5 * size),
        (0.43 * size, -0.25 * size),
        (0.43 * size, 0.25 * size),
        (0.0, 0.5 * size),
        (-0.43 * size, 0.25 * size),
        (-0.43 * size, -0.25 * size),
    )
    theta = math.radians(angle)
    cos_t, sin_t = math.cos(theta), math.sin(theta)
    factors = (1.0, 0.55, 0.28)
    samples = 4
    total = float(samples * samples)
    half = 0.5 * size * scale + 1.0
    min_x = max(0, int(math.floor(cx - half)))
    max_x = min(dst.width, int(math.ceil(cx + half)))
    min_y = max(0, int(math.floor(cy - half)))
    max_y = min(dst.height, int(math.ceil(cy + half)))
    for y in range(min_y, max_y):
        for x in range(min_x, max_x):
            counts = [0, 0, 0]
            for sy in range(samples):
                py = float(y) + (sy + 0.5) / samples - cy
                for sx in range(samples):
                    px = float(x) + (sx + 0.5) / samples - cx
                    lx = (px * cos_t + py * sin_t) / scale
                    ly = (-px * sin_t + py * cos_t) / scale
                    if not _point_in_polygon(lx, ly, verts):
                        continue
                    deg = math.degrees(math.atan2(lx, -ly))
                    if deg < 0.0:
                        deg += 360.0
                    shifted = math.fmod(deg - 30.0 + 360.0, 360.0)
                    sector = int(shifted / 60.0) % 6
                    counts[sector % 3] += 1
            for category, count in enumerate(counts):
                if count > 0:
                    _blend_over(
                        dst,
                        x,
                        y,
                        ink,
                        float(count) / total * factors[category] * ink_alpha,
                    )


def _rounded_rect_points(
    x0: float,
    y0: float,
    x1: float,
    y1: float,
    r_tl: float,
    r_tr: float,
    r_br: float,
    r_bl: float,
    steps: int = 6,
):
    if steps < 1:
        steps = 1
    pts = []

    def add_corner(cx: float, cy: float, r: float, start_deg: float) -> None:
        if r <= 0.0:
            pts.append((cx, cy))
            return
        for index in range(steps + 1):
            t = float(index) / float(steps)
            deg = math.radians(start_deg + 90.0 * t)
            pts.append((cx + r * math.cos(deg), cy + r * math.sin(deg)))

    add_corner(x0 + r_tl, y0 + r_tl, r_tl, 180.0)
    add_corner(x1 - r_tr, y0 + r_tr, r_tr, 270.0)
    add_corner(x1 - r_br, y1 - r_br, r_br, 0.0)
    add_corner(x0 + r_bl, y1 - r_bl, r_bl, 90.0)
    return pts


def _paint_spinner_fold(
    dst: Canvas,
    cx: float,
    cy: float,
    size: float,
    angle: float,
    progress: float,
    ink,
    ink_alpha: float,
    radius_mode: RadiusMode,
) -> None:
    fold = math.sin(math.pi * progress)
    panel_opacity = 1.0 - 0.5 * fold
    proj = abs(math.cos(math.radians(150.0) * fold))
    if proj < 0.08:
        proj = 0.08
    half_w = size * 0.5 * proj
    r = size * 0.12
    if radius_mode == RadiusMode.SUBTLE:
        r *= float(RADIUS_SUBTLE_MICRO) / float(RADIUS_SM)
    elif radius_mode == RadiusMode.NONE:
        r = 0.0
    r = min(r, min(half_w, size) * 0.5)
    top = cy - size / 2.0
    bottom = cy + size / 2.0
    left = _rounded_rect_points(cx - half_w, top, cx, bottom, r, 0.0, 0.0, r, 6)
    right = _rounded_rect_points(cx, top, cx + half_w, bottom, 0.0, r, r, 0.0, 6)
    theta = math.radians(angle)
    cos_t, sin_t = math.cos(theta), math.sin(theta)

    def rotate_polygon(pts):
        out = []
        for px, py in pts:
            dx = px - cx
            dy = py - cy
            out.append(
                (cx + dx * cos_t - dy * sin_t, cy + dx * sin_t + dy * cos_t)
            )
        return out

    def paint_panel(rotated, x0: float, x1: float) -> None:
        min_x = max_x = rotated[0][0]
        min_y = max_y = rotated[0][1]
        for px, py in rotated[1:]:
            if px < min_x:
                min_x = px
            if px > max_x:
                max_x = px
            if py < min_y:
                min_y = py
            if py > max_y:
                max_y = py
        ix0 = max(0, int(math.floor(min_x)))
        ix1 = min(dst.width, int(math.ceil(max_x)))
        iy0 = max(0, int(math.floor(min_y)))
        iy1 = min(dst.height, int(math.ceil(max_y)))
        panel_w = x1 - x0
        panel_h = bottom - top
        denom = panel_w + panel_h
        if denom <= 0.0:
            return
        samples = 4
        total = float(samples * samples)
        for y in range(iy0, iy1):
            for x in range(ix0, ix1):
                sum_alpha = 0.0
                for sy in range(samples):
                    py = float(y) + (sy + 0.5) / samples
                    for sx in range(samples):
                        px = float(x) + (sx + 0.5) / samples
                        if not _point_in_polygon(px, py, rotated):
                            continue
                        dx = px - cx
                        dy = py - cy
                        lx = cx + dx * cos_t + dy * sin_t
                        ly = cy - dx * sin_t + dy * cos_t
                        t = ((lx - x0) + (ly - top)) / denom
                        if t < 0.0:
                            t = 0.0
                        elif t > 1.0:
                            t = 1.0
                        alpha = 1.0 + (0.32 - 1.0) * t
                        sum_alpha += alpha * ink_alpha * panel_opacity
                if sum_alpha > 0.0:
                    _blend_over(dst, x, y, ink, sum_alpha / total)

    paint_panel(rotate_polygon(left), cx - half_w, cx)
    paint_panel(rotate_polygon(right), cx, cx + half_w)


def _paint_spinner_echo(
    dst: Canvas,
    cx: float,
    cy: float,
    size: float,
    stroke: float,
    angle: float,
    progress: float,
    ink,
    ink_alpha: float,
) -> None:
    outer = size / 2.0 - stroke / 2.0
    if outer <= 0.0:
        return
    pulse = math.sin(math.pi * progress)
    core_scale = 0.86 + 0.14 * pulse
    core_opacity = 0.9 - 0.4 * pulse
    _paint_ring_arc(
        dst,
        cx,
        cy,
        outer * core_scale,
        stroke * core_scale,
        angle,
        300.0,
        ink,
        core_opacity * ink_alpha,
    )
    for index in range(2):
        phase = math.fmod(progress + 0.5 * index, 1.0)
        if phase < 0.0:
            phase += 1.0
        if phase >= 0.7:
            continue
        t = phase / 0.7
        scale = 0.32 + 0.68 * t
        opacity = 0.9 * (1.0 - t)
        paint_ring(dst, cx, cy, outer * scale, stroke * scale, ink, opacity * ink_alpha)


class AetherSpinner(Component):
    """Geometric loading indicator with host-driven angle and progress."""

    def __init__(self, theme: Optional[Theme] = None, variant=SpinnerVariant.ORBIT):
        super().__init__(theme)
        self.variant = variant
        self.size = SPINNER_DEFAULT_SIZE
        self.stroke_width = SPINNER_DEFAULT_STROKE
        self.angle = 0.0
        self.progress = 0.0
        self.rect = Rect(0, 0, 0, 0)

    def set_size(self, size: int) -> None:
        if size <= 0:
            size = SPINNER_DEFAULT_SIZE
        self.size = size
        self.stroke_width = spinner_stroke_for_size(size)

    def effective_variant(self) -> SpinnerVariant:
        return _effective_variant(self.variant)

    def effective_size(self) -> int:
        if self.size <= 0:
            return SPINNER_DEFAULT_SIZE
        return self.size

    def effective_stroke(self) -> float:
        size = self.effective_size()
        stroke = self.stroke_width
        if stroke <= 0:
            stroke = spinner_stroke_for_size(size)
        if stroke > size // 2 and size // 2 > 0:
            stroke = size // 2
        if stroke < 1:
            stroke = 1
        return float(stroke)

    def preferred_size(self):
        size = self.effective_size()
        return size, size

    def effective_angle(self) -> float:
        if self.theme.reduced_motion:
            return 0.0
        return _normalize_degrees(self.angle)

    def effective_progress(self) -> float:
        if self.theme.reduced_motion:
            return 0.0
        return clamp01(self.progress)

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            size = self.effective_size()
            self.rect = Rect(self.rect.x, self.rect.y, size, size)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint(layer)
        dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint(self, layer: Canvas) -> None:
        size = float(min(self.rect.w, self.rect.h))
        if size <= 0.0:
            return
        style = self.resolve_surface_style()
        palette = self.palette()
        ink = palette.color(ColorRole.PRIMARY)
        ink_alpha = style.action_opacity
        cx = float(self.rect.w) / 2.0
        cy = float(self.rect.h) / 2.0
        stroke = self.effective_stroke()
        if stroke > size / 2.0:
            stroke = size / 2.0
        if stroke <= 0.0:
            return
        angle = self.effective_angle()
        progress = self.effective_progress()
        variant = self.effective_variant()
        if variant == SpinnerVariant.PRISM:
            _paint_spinner_prism(layer, cx, cy, size, angle, progress, ink, ink_alpha)
        elif variant == SpinnerVariant.FOLD:
            _paint_spinner_fold(
                layer,
                cx,
                cy,
                size,
                angle,
                progress,
                ink,
                ink_alpha,
                self.effective_radius_mode(),
            )
        elif variant == SpinnerVariant.ECHO:
            _paint_spinner_echo(
                layer, cx, cy, size, stroke, angle, progress, ink, ink_alpha
            )
        else:
            _paint_spinner_orbit(
                layer, cx, cy, size, stroke, angle, progress, ink, ink_alpha
            )


# Go-style alias kept for cross-platform documentation parity.
NewSpinner = AetherSpinner
