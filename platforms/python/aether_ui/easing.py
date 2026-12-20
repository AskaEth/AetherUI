# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Cubic-bezier easing evaluation for motion.ease and motion.press.releaseEase."""

from __future__ import annotations

import math

from .tokens import MOTION_EASE, MOTION_RELEASE_EASE


def _bezier_sample(a1: float, a2: float, t: float) -> float:
    u = 1.0 - t
    return 3.0 * u * u * t * a1 + 3.0 * u * t * t * a2 + t * t * t


def _bezier_derivative(a1: float, a2: float, t: float) -> float:
    u = 1.0 - t
    return 3.0 * u * u * a1 + 6.0 * u * t * (a2 - a1) + 3.0 * t * t * (1.0 - a2)


def cubic_bezier(p1x: float, p1y: float, p2x: float, p2y: float, x: float) -> float:
    """Evaluate a cubic-bezier curve with control points (p1x,p1y,p2x,p2y) at x in 0..1."""
    if x <= 0.0:
        return 0.0
    if x >= 1.0:
        return 1.0
    t = x
    for _ in range(8):
        x_est = _bezier_sample(p1x, p2x, t)
        dx = _bezier_derivative(p1x, p2x, t)
        if abs(x_est - x) < 1e-6:
            break
        if abs(dx) < 1e-6:
            break
        nxt = t - (x_est - x) / dx
        if nxt < 0.0 or nxt > 1.0:
            t = x
            break
        t = nxt
    if abs(_bezier_sample(p1x, p2x, t) - x) > 1e-4:
        lo, hi = 0.0, 1.0
        for _ in range(40):
            mid = (lo + hi) / 2.0
            if _bezier_sample(p1x, p2x, mid) < x:
                lo = mid
            else:
                hi = mid
        t = (lo + hi) / 2.0
    return _bezier_sample(p1y, p2y, t)


def ease(t: float) -> float:
    """Evaluate tokens.motion.ease."""
    return cubic_bezier(MOTION_EASE[0], MOTION_EASE[1], MOTION_EASE[2], MOTION_EASE[3], t)


def release_ease(t: float) -> float:
    """Evaluate tokens.motion.press.releaseEase (spring-like overshoot)."""
    return cubic_bezier(
        MOTION_RELEASE_EASE[0],
        MOTION_RELEASE_EASE[1],
        MOTION_RELEASE_EASE[2],
        MOTION_RELEASE_EASE[3],
        t,
    )


CubicBezier = cubic_bezier
Ease = ease
ReleaseEase = release_ease
