# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Loading skeleton: AetherSkeleton in text, block or circle form.

Flat soft fill with a host-driven shimmer sweep (ShimmerProgress 0..1). Under
ReducedMotion the shimmer is omitted and a static flat placeholder remains. Local
surface / transparency / radius overrides are inherited from Component; the element is
flat and paints no container shell or solid border.
"""

from __future__ import annotations

from enum import IntEnum
from typing import Optional

from .color import clamp01
from .components import Component
from .render import (
    _blend,
    Canvas,
    Rect,
    fill_masked,
    rounded_mask_coverage,
)
from .theme import Theme
from .tokens import (
    RADIUS_LG,
    RADIUS_SM,
    RADIUS_SUBTLE_CONTROL,
    RADIUS_SUBTLE_PANEL,
    SPACING,
    ColorRole,
    RadiusMode,
)

# tokens.spacing[6] * 4 (192px): default preferred text skeleton width.
SKELETON_TEXT_WIDTH = SPACING[6] * 4
# Web .ae-skeleton-text var(--ae-skeleton-height, .85em) with the 12px base fallback.
SKELETON_TEXT_HEIGHT = 12
# tokens.spacing[6] * 5 (240px): default preferred block skeleton width.
SKELETON_BLOCK_WIDTH = SPACING[6] * 5
# Web .ae-skeleton-block 120px height.
SKELETON_BLOCK_HEIGHT = 120
# Web .ae-skeleton-circle 40px size.
SKELETON_CIRCLE_SIZE = 40
# Web ae-skeleton-shimmer 1.6s cycle reference.
SKELETON_SHIMMER_DURATION_MS = 1600
# Web shimmer highlight: color-mix(in srgb, text 9%, transparent).
SKELETON_SHIMMER_PEAK_ALPHA = 0.09


class SkeletonKind(IntEnum):
    """Skeleton placeholder shape."""

    TEXT = 0
    BLOCK = 1
    CIRCLE = 2

    @property
    def key(self) -> str:
        return ("text", "block", "circle")[int(self)]


def skeleton_kind_from_key(key: str) -> SkeletonKind:
    folded = str(key).strip().lower()
    if folded == "block":
        return SkeletonKind.BLOCK
    if folded == "circle":
        return SkeletonKind.CIRCLE
    return SkeletonKind.TEXT


def _effective_kind(kind) -> SkeletonKind:
    if isinstance(kind, SkeletonKind):
        return kind
    try:
        value = int(kind)
    except (TypeError, ValueError):
        return SkeletonKind.TEXT
    if 0 <= value <= int(SkeletonKind.CIRCLE):
        return SkeletonKind(value)
    return SkeletonKind.TEXT


def skeleton_radius(kind: SkeletonKind, mode: RadiusMode, width: int, height: int) -> float:
    if kind == SkeletonKind.CIRCLE:
        return float(min(width, height)) / 2.0
    if kind == SkeletonKind.BLOCK:
        if mode == RadiusMode.SUBTLE:
            return float(RADIUS_SUBTLE_PANEL)
        if mode == RadiusMode.NONE:
            return 0.0
        return float(RADIUS_LG)
    if mode == RadiusMode.SUBTLE:
        return float(RADIUS_SUBTLE_CONTROL)
    if mode == RadiusMode.NONE:
        return 0.0
    return float(RADIUS_SM)


class AetherSkeleton(Component):
    """Loading placeholder in text, block or circle form with host-driven shimmer."""

    def __init__(self, theme: Optional[Theme] = None, kind=SkeletonKind.TEXT):
        super().__init__(theme)
        self.kind = kind
        self.width = 0
        self.height = 0
        self.shimmer_progress = 0.0
        self.rect = Rect(0, 0, 0, 0)

    def set_shimmer_progress(self, progress: float) -> None:
        self.shimmer_progress = clamp01(progress)

    def effective_kind(self) -> SkeletonKind:
        return _effective_kind(self.kind)

    def preferred_size(self):
        kind = self.effective_kind()
        if kind == SkeletonKind.BLOCK:
            w, h = SKELETON_BLOCK_WIDTH, SKELETON_BLOCK_HEIGHT
        elif kind == SkeletonKind.CIRCLE:
            if self.width > 0 and self.height <= 0:
                return self.width, self.width
            if self.height > 0 and self.width <= 0:
                return self.height, self.height
            w, h = SKELETON_CIRCLE_SIZE, SKELETON_CIRCLE_SIZE
        else:
            w, h = SKELETON_TEXT_WIDTH, SKELETON_TEXT_HEIGHT
        if self.width > 0:
            w = self.width
        if self.height > 0:
            h = self.height
        if w < 1:
            w = 1
        if h < 1:
            h = 1
        return w, h

    def draw(self, dst: Optional[Canvas]) -> None:
        if dst is None:
            return
        if self.rect.w <= 0 or self.rect.h <= 0:
            w, h = self.preferred_size()
            self.rect = Rect(self.rect.x, self.rect.y, w, h)
        layer = Canvas(self.rect.w, self.rect.h)
        self._paint(layer)
        dst.composite_layer(self.rect.x, self.rect.y, layer)

    def _paint(self, layer: Canvas) -> None:
        width, height = self.rect.w, self.rect.h
        if width <= 0 or height <= 0:
            return
        style = self.resolve_surface_style()
        palette = self.palette()
        kind = self.effective_kind()
        radius = skeleton_radius(
            kind, self.effective_radius_mode(), width, height
        )
        mask = rounded_mask_coverage(width, height, radius)
        base = palette.color(ColorRole.SOFT)
        fill_masked(
            layer,
            Rect(0, 0, width, height),
            radius,
            base,
            style.soft_opacity,
        )
        if self.theme.reduced_motion:
            return
        progress = clamp01(self.shimmer_progress)
        band_half = float(width) * 0.3
        if band_half <= 0.0:
            return
        slant_margin = 0.09 * float(height)
        travel = float(width) + band_half * 2.0 + slant_margin * 2.0
        center = progress * travel - band_half - slant_margin
        ink = palette.color(ColorRole.TEXT)
        data = layer.data
        half_height = float(height) / 2.0
        for y in range(height):
            row = y * width
            py_term = 0.18 * (float(y) + 0.5 - half_height)
            for x in range(width):
                mask_alpha = mask[row + x]
                if mask_alpha == 0:
                    continue
                slant = (float(x) + 0.5) + py_term - center
                dist = abs(slant)
                if dist >= band_half:
                    continue
                coverage = 1.0 - dist / band_half
                blend_alpha = (
                    SKELETON_SHIMMER_PEAK_ALPHA
                    * coverage
                    * (mask_alpha / 255.0)
                )
                _blend(
                    data,
                    (row + x) * 4,
                    ink.r,
                    ink.g,
                    ink.b,
                    blend_alpha,
                )


# Go-style alias kept for cross-platform documentation parity.
NewSkeleton = AetherSkeleton
