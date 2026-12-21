# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Pure-stdlib raster core: RGBA canvas, rounded masks, soft shadows, glass wash/highlight,
focus highlights, ambient background and a PNG encoder built on zlib/struct.
"""

from __future__ import annotations

import math
import os
import struct
import zlib
from dataclasses import dataclass
from functools import lru_cache
from typing import Optional

from .color import Color, clamp01, relative_luminance, round_go, with_alpha
from .tokens import (
    HIGHLIGHT_END,
    ColorRole,
    ShadowSpec,
    ThemeMode,
    highlight_color,
    highlight_opacity,
)
from .theme import Theme, default_theme

CONTROL_CHROME = 8
CARD_CHROME = 16


@dataclass
class Rect:
    """Axis-aligned pixel rectangle."""

    x: int
    y: int
    w: int
    h: int

    def inset(self, n: int) -> "Rect":
        return Rect(self.x + n, self.y + n, max(0, self.w - 2 * n), max(0, self.h - 2 * n))


def _blend(data: bytearray, idx: int, sr: int, sg: int, sb: int, sa: float) -> None:
    """Composite a straight-alpha source colour over data[idx:idx+4]."""
    if sa <= 0.0:
        return
    if sa >= 1.0:
        data[idx] = sr
        data[idx + 1] = sg
        data[idx + 2] = sb
        data[idx + 3] = 255
        return
    da = data[idx + 3]
    if da == 0:
        data[idx] = sr
        data[idx + 1] = sg
        data[idx + 2] = sb
        data[idx + 3] = int(sa * 255.0 + 0.5)
        return
    if da == 255:
        inv = 1.0 - sa
        data[idx] = int(sr * sa + data[idx] * inv + 0.5)
        data[idx + 1] = int(sg * sa + data[idx + 1] * inv + 0.5)
        data[idx + 2] = int(sb * sa + data[idx + 2] * inv + 0.5)
        return
    fa = da / 255.0
    inv = 1.0 - sa
    out_a = sa + fa * inv
    if out_a <= 0.0:
        data[idx] = 0
        data[idx + 1] = 0
        data[idx + 2] = 0
        data[idx + 3] = 0
        return
    w1 = sa / out_a
    w2 = fa * inv / out_a
    data[idx] = int(sr * w1 + data[idx] * w2 + 0.5)
    data[idx + 1] = int(sg * w1 + data[idx + 1] * w2 + 0.5)
    data[idx + 2] = int(sb * w1 + data[idx + 2] * w2 + 0.5)
    data[idx + 3] = int(out_a * 255.0 + 0.5)


@lru_cache(maxsize=128)
def rounded_mask_coverage(width: int, height: int, radius: float) -> bytes:
    """Anti-aliased rounded rectangle coverage mask (0..255) for width x height."""
    if width <= 0 or height <= 0:
        return b""
    r = max(0.0, min(float(radius), min(width, height) / 2.0))
    if r <= 0.0:
        return bytes([255]) * (width * height)
    cov = bytearray([255]) * (width * height)
    cx = width / 2.0
    cy = height / 2.0
    hw = width / 2.0
    hh = height / 2.0
    span = min(min(width, height), int(math.ceil(r)))
    y_starts = (0, height - span)
    x_starts = (0, width - span)
    for ys in y_starts:
        for y in range(ys, ys + span):
            py = y + 0.5
            qy = abs(py - cy) - (hh - r)
            if qy <= 0.0:
                continue
            row = y * width
            for xs in x_starts:
                for x in range(xs, xs + span):
                    px = x + 0.5
                    qx = abs(px - cx) - (hw - r)
                    if qx <= 0.0:
                        continue
                    d = math.hypot(qx, qy) - r
                    c = 0.5 - d
                    if c <= 0.0:
                        cov[row + x] = 0
                    elif c < 1.0:
                        cov[row + x] = round_go(c * 255.0)
    return bytes(cov)


class Canvas:
    """Straight-alpha RGBA pixel canvas backed by a bytearray."""

    __slots__ = ("width", "height", "data")

    def __init__(self, width: int, height: int, color: Optional[Color] = None):
        self.width = max(0, int(width))
        self.height = max(0, int(height))
        self.data = bytearray(self.width * self.height * 4)
        if color is not None:
            self.fill(color)

    def fill(self, color: Color) -> None:
        self.data[:] = bytes((color.r, color.g, color.b, color.a)) * (self.width * self.height)

    def _in_bounds(self, x: int, y: int) -> bool:
        return 0 <= x < self.width and 0 <= y < self.height

    def get(self, x: int, y: int) -> Color:
        if not self._in_bounds(x, y):
            return Color(0, 0, 0, 0)
        idx = (y * self.width + x) * 4
        d = self.data
        return Color(d[idx], d[idx + 1], d[idx + 2], d[idx + 3])

    pixel = get

    def set_pixel(self, x: int, y: int, color: Color) -> None:
        if not self._in_bounds(x, y):
            return
        idx = (y * self.width + x) * 4
        d = self.data
        d[idx] = color.r
        d[idx + 1] = color.g
        d[idx + 2] = color.b
        d[idx + 3] = color.a

    def fill_rect(
        self,
        x: int,
        y: int,
        w: int,
        h: int,
        color: Color,
        alpha: float = 1.0,
        clip: Optional[Rect] = None,
    ) -> None:
        if w <= 0 or h <= 0 or self.width <= 0 or self.height <= 0:
            return
        a_factor = clamp01(alpha)
        if a_factor <= 0.0 or color.a == 0:
            return
        x0 = max(0, x)
        y0 = max(0, y)
        x1 = min(self.width, x + w)
        y1 = min(self.height, y + h)
        if clip is not None:
            x0 = max(x0, clip.x)
            y0 = max(y0, clip.y)
            x1 = min(x1, clip.x + clip.w)
            y1 = min(y1, clip.y + clip.h)
        if x1 <= x0 or y1 <= y0:
            return
        sa = (color.a / 255.0) * a_factor
        data = self.data
        width = self.width
        sr, sg, sb = color.r, color.g, color.b
        for row_y in range(y0, y1):
            idx = (row_y * width + x0) * 4
            for _ in range(x1 - x0):
                _blend(data, idx, sr, sg, sb, sa)
                idx += 4

    def composite_layer(self, x: int, y: int, layer: "Canvas", alpha: float = 1.0) -> None:
        """Composite a layer canvas over this canvas with Over, optionally fading by alpha."""
        factor = clamp01(alpha)
        if factor <= 0.0 or layer.width <= 0 or layer.height <= 0:
            return
        x0 = max(0, x)
        y0 = max(0, y)
        x1 = min(self.width, x + layer.width)
        y1 = min(self.height, y + layer.height)
        if x1 <= x0 or y1 <= y0:
            return
        data = self.data
        ldata = layer.data
        width = self.width
        lwidth = layer.width
        same = factor >= 1.0
        for row_y in range(y0, y1):
            si = ((row_y - y) * lwidth + (x0 - x)) * 4
            di = (row_y * width + x0) * 4
            for _ in range(x1 - x0):
                sa_byte = ldata[si + 3]
                if sa_byte:
                    if same and sa_byte == 255:
                        data[di] = ldata[si]
                        data[di + 1] = ldata[si + 1]
                        data[di + 2] = ldata[si + 2]
                        data[di + 3] = 255
                    else:
                        sa = (sa_byte / 255.0) * factor
                        sr = ldata[si]
                        sg = ldata[si + 1]
                        sb = ldata[si + 2]
                        if sa >= 1.0:
                            data[di] = sr
                            data[di + 1] = sg
                            data[di + 2] = sb
                            data[di + 3] = 255
                        else:
                            da = data[di + 3]
                            if da == 0:
                                data[di] = sr
                                data[di + 1] = sg
                                data[di + 2] = sb
                                data[di + 3] = int(sa * 255.0 + 0.5)
                            elif da == 255:
                                inv = 1.0 - sa
                                data[di] = int(sr * sa + data[di] * inv + 0.5)
                                data[di + 1] = int(sg * sa + data[di + 1] * inv + 0.5)
                                data[di + 2] = int(sb * sa + data[di + 2] * inv + 0.5)
                            else:
                                fa = da / 255.0
                                inv = 1.0 - sa
                                out_a = sa + fa * inv
                                w1 = sa / out_a
                                w2 = fa * inv / out_a
                                data[di] = int(sr * w1 + data[di] * w2 + 0.5)
                                data[di + 1] = int(sg * w1 + data[di + 1] * w2 + 0.5)
                                data[di + 2] = int(sb * w1 + data[di + 2] * w2 + 0.5)
                                data[di + 3] = int(out_a * 255.0 + 0.5)
                si += 4
                di += 4

    def to_png_bytes(self) -> bytes:
        return encode_png(self.width, self.height, self.data)

    def save_png(self, path: str) -> None:
        directory = os.path.dirname(os.path.abspath(path))
        if directory:
            os.makedirs(directory, exist_ok=True)
        with open(path, "wb") as handle:
            handle.write(self.to_png_bytes())


def encode_png(width: int, height: int, rgba: bytes | bytearray) -> bytes:
    """Encode straight-alpha RGBA pixels as a PNG file using only zlib and struct."""
    if width < 0 or height < 0:
        raise ValueError("PNG dimensions must be non-negative")
    stride = width * 4
    expected = stride * height
    pixels = bytes(rgba[:expected])
    raw = b"".join(b"\x00" + pixels[y * stride : (y + 1) * stride] for y in range(height))

    def chunk(tag: bytes, payload: bytes) -> bytes:
        crc = zlib.crc32(tag + payload) & 0xFFFFFFFF
        return struct.pack(">I", len(payload)) + tag + payload + struct.pack(">I", crc)

    ihdr = struct.pack(">IIBBBBB", width, height, 8, 6, 0, 0, 0)
    return (
        b"\x89PNG\r\n\x1a\n"
        + chunk(b"IHDR", ihdr)
        + chunk(b"IDAT", zlib.compress(raw, 6))
        + chunk(b"IEND", b"")
    )


def fill_masked(
    dst: Optional[Canvas],
    rect: Rect,
    radius: float,
    color: Color,
    alpha: float = 1.0,
    clip: Optional[Rect] = None,
) -> None:
    """Fill a rounded rectangle with a uniform colour multiplied by mask coverage."""
    if dst is None or rect.w <= 0 or rect.h <= 0:
        return
    factor = clamp01(alpha) * (color.a / 255.0)
    if factor <= 0.0:
        return
    mask = rounded_mask_coverage(rect.w, rect.h, radius)
    x0 = max(0, -rect.x)
    y0 = max(0, -rect.y)
    x1 = min(rect.w, dst.width - rect.x)
    y1 = min(rect.h, dst.height - rect.y)
    if clip is not None:
        x0 = max(x0, clip.x - rect.x)
        y0 = max(y0, clip.y - rect.y)
        x1 = min(x1, clip.x + clip.w - rect.x)
        y1 = min(y1, clip.y + clip.h - rect.y)
    if x1 <= x0 or y1 <= y0:
        return
    data = dst.data
    width = dst.width
    sr, sg, sb = color.r, color.g, color.b
    inv255 = 1.0 / 255.0
    for yy in range(y0, y1):
        mi = yy * rect.w + x0
        di = ((rect.y + yy) * width + rect.x + x0) * 4
        for _ in range(x0, x1):
            cov = mask[mi]
            if cov:
                _blend(data, di, sr, sg, sb, factor * cov * inv255)
            mi += 1
            di += 4


def paint_soft_shadow(
    dst: Optional[Canvas],
    rect: Rect,
    radius: float,
    spec: ShadowSpec,
    clip: Optional[Rect] = None,
) -> None:
    """Paint one soft, outward-only shadow layer with rounded-rect distance falloff."""
    if dst is None or spec.opacity <= 0.0 or rect.w <= 0 or rect.h <= 0:
        return
    w = rect.w
    h = rect.h
    r = max(0.0, min(float(radius), min(w, h) / 2.0))
    x0 = rect.x + spec.x
    y0 = rect.y + spec.y
    spread = spec.spread
    blur = spec.blur
    limit = spread + blur
    bx0 = max(0, int(math.floor(x0 - limit)))
    by0 = max(0, int(math.floor(y0 - limit)))
    bx1 = min(dst.width, int(math.ceil(x0 + w + limit)))
    by1 = min(dst.height, int(math.ceil(y0 + h + limit)))
    if clip is not None:
        bx0 = max(bx0, clip.x)
        by0 = max(by0, clip.y)
        bx1 = min(bx1, clip.x + clip.w)
        by1 = min(by1, clip.y + clip.h)
    if bx1 <= bx0 or by1 <= by0:
        return
    opacity = clamp01(spec.opacity)
    inv_om = 1.0 - opacity
    cx = x0 + w / 2.0
    cy = y0 + h / 2.0
    hw = w / 2.0
    hh = h / 2.0
    data = dst.data
    width = dst.width
    sr, sg, sb = spec.color.r, spec.color.g, spec.color.b
    for y in range(by0, by1):
        py = y + 0.5
        qy = abs(py - cy) - (hh - r)
        qy_pos = qy if qy > 0.0 else 0.0
        di = (y * width + bx0) * 4
        for x in range(bx0, bx1):
            px = x + 0.5
            qx = abs(px - cx) - (hw - r)
            if qx > 0.0:
                if qy > 0.0:
                    s = math.hypot(qx, qy) - r
                else:
                    s = qx - r
            elif qy > 0.0:
                s = qy - r
            else:
                s = (qx if qx > qy else qy) - r
            if s <= spread:
                a = opacity
            elif blur <= 0.0 or s >= spread + blur:
                di += 4
                continue
            else:
                frac = (spread + blur - s) / blur
                a = 1.0 - (inv_om ** frac)
            if a > 0.0:
                da = data[di + 3]
                if da == 255:
                    inv = 1.0 - a
                    data[di] = int(sr * a + data[di] * inv + 0.5)
                    data[di + 1] = int(sg * a + data[di + 1] * inv + 0.5)
                    data[di + 2] = int(sb * a + data[di + 2] * inv + 0.5)
                elif da == 0:
                    data[di] = sr
                    data[di + 1] = sg
                    data[di + 2] = sb
                    data[di + 3] = int(a * 255.0 + 0.5)
                else:
                    fa = da / 255.0
                    inv = 1.0 - a
                    out_a = a + fa * inv
                    w1 = a / out_a
                    w2 = fa * inv / out_a
                    data[di] = int(sr * w1 + data[di] * w2 + 0.5)
                    data[di + 1] = int(sg * w1 + data[di + 1] * w2 + 0.5)
                    data[di + 2] = int(sb * w1 + data[di + 2] * w2 + 0.5)
                    data[di + 3] = int(out_a * 255.0 + 0.5)
            di += 4


def paint_shadows(
    dst: Optional[Canvas],
    rect: Rect,
    radius: float,
    specs,
    clip: Optional[Rect] = None,
) -> None:
    for spec in specs:
        paint_soft_shadow(dst, rect, radius, spec, clip=clip)


def paint_glass_surface(
    dst: Optional[Canvas],
    rect: Rect,
    radius: float,
    theme: Optional[Theme],
    style,
    base: Color,
    tint: Color,
    pair: Color,
    fill_opacity: float,
    highlight: bool,
    clip: Optional[Rect] = None,
) -> None:
    """Paint a glass surface: base fill, 115deg wash and optional top-left highlight.

    No solid border and no inner shadow are drawn.
    """
    if dst is None or rect.w <= 0 or rect.h <= 0:
        return
    if theme is None:
        theme = default_theme()
    w = rect.w
    h = rect.h
    r = max(0.0, min(float(radius), min(w, h) / 2.0))
    mask = rounded_mask_coverage(w, h, r)
    x0 = max(0, -rect.x)
    y0 = max(0, -rect.y)
    x1 = min(w, dst.width - rect.x)
    y1 = min(h, dst.height - rect.y)
    if clip is not None:
        x0 = max(x0, clip.x - rect.x)
        y0 = max(y0, clip.y - rect.y)
        x1 = min(x1, clip.x + clip.w - rect.x)
        y1 = min(y1, clip.y + clip.h - rect.y)
    if x1 <= x0 or y1 <= y0:
        return

    base_r = float(base.r)
    base_g = float(base.g)
    base_b = float(base.b)
    base_a = clamp01(fill_opacity) * (base.a / 255.0)

    wash_start = clamp01(style.wash_start_opacity)
    wash_middle = clamp01(style.wash_middle_opacity)
    wash_end = clamp01(style.wash_end_opacity)
    wash_on = wash_start > 0.0 or wash_middle > 0.0 or wash_end > 0.0
    wx = 0.0
    wy = 0.0
    half_len = 0.0
    cx = w / 2.0
    cy = h / 2.0
    c0r = c0g = c0b = c0a = 0.0
    c1r = c1g = c1b = c1a = 0.0
    c2r = c2g = c2b = c2a = 0.0
    if wash_on:
        angle = 115.0 * math.pi / 180.0
        dxw = math.sin(angle)
        dyw = -math.cos(angle)
        half_len = (abs(w * dxw) + abs(h * dyw)) / 2.0
        if half_len < 0.001:
            wash_on = False
        else:
            wx = dxw / (2.0 * half_len)
            wy = dyw / (2.0 * half_len)
            c0r, c0g, c0b = float(pair.r), float(pair.g), float(pair.b)
            c0a = wash_start * pair.a
            c1r, c1g, c1b = float(tint.r), float(tint.g), float(tint.b)
            c1a = wash_middle * tint.a
            c2r, c2g, c2b = float(tint.r), float(tint.g), float(tint.b)
            c2a = wash_end * tint.a

    mode = theme.theme_mode
    hl_on = highlight and highlight_opacity(mode) > 0.0
    hl_r = hl_g = hl_b = 0.0
    hl_op = 0.0
    hx = 0.0
    hdy = 0.0
    hdenom = 0.0
    if hl_on:
        hlc = highlight_color(mode)
        hl_r, hl_g, hl_b = float(hlc.r), float(hlc.g), float(hlc.b)
        hl_op = highlight_opacity(mode)
        hdx = w * HIGHLIGHT_END
        hdy = h * HIGHLIGHT_END
        hdenom = hdx * hdx + hdy * hdy
        if hdenom <= 0.0:
            hl_on = False
        else:
            hx = hdx / hdenom

    data = dst.data
    width = dst.width
    inv255 = 1.0 / 255.0
    for yy in range(y0, y1):
        py = yy + 0.5
        row_tw = 0.0
        if wash_on:
            row_tw = (0.5 - cx) * wx + (py - cy) * wy + 0.5
        row_th = 0.0
        if hl_on:
            row_th = (0.5 * hdx + py * hdy) / hdenom
        mi = yy * w + x0
        di = ((rect.y + yy) * width + rect.x + x0) * 4
        for xx in range(x0, x1):
            cov = mask[mi]
            if cov:
                lr = base_r
                lg = base_g
                lb = base_b
                la = base_a
                if wash_on:
                    t = row_tw + xx * wx
                    if t < 0.0:
                        t = 0.0
                    elif t > 1.0:
                        t = 1.0
                    if t < 0.5:
                        u = t * 2.0
                        wr = c0r + (c1r - c0r) * u
                        wg = c0g + (c1g - c0g) * u
                        wb = c0b + (c1b - c0b) * u
                        wa = (c0a + (c1a - c0a) * u) * inv255
                    else:
                        u = (t - 0.5) * 2.0
                        wr = c1r + (c2r - c1r) * u
                        wg = c1g + (c2g - c1g) * u
                        wb = c1b + (c2b - c1b) * u
                        wa = (c1a + (c2a - c1a) * u) * inv255
                    if wa > 0.0:
                        if la > 0.0:
                            inv = 1.0 - wa
                            out_a = wa + la * inv
                            if out_a > 0.0:
                                w1 = wa / out_a
                                w2 = la * inv / out_a
                                lr = wr * w1 + lr * w2
                                lg = wg * w1 + lg * w2
                                lb = wb * w1 + lb * w2
                                la = out_a
                        else:
                            lr, lg, lb, la = wr, wg, wb, wa
                if hl_on:
                    th = row_th + xx * hx
                    if th < 0.0:
                        th = 0.0
                    elif th > 1.0:
                        th = 1.0
                    ha = hl_op * (1.0 - th)
                    if ha > 0.0:
                        if la > 0.0:
                            inv = 1.0 - ha
                            out_a = ha + la * inv
                            if out_a > 0.0:
                                w1 = ha / out_a
                                w2 = la * inv / out_a
                                lr = hl_r * w1 + lr * w2
                                lg = hl_g * w1 + lg * w2
                                lb = hl_b * w1 + lb * w2
                                la = out_a
                        else:
                            lr, lg, lb, la = hl_r, hl_g, hl_b, ha
                sa = la * cov * inv255
                if sa > 0.0:
                    if sa >= 1.0:
                        data[di] = int(lr + 0.5)
                        data[di + 1] = int(lg + 0.5)
                        data[di + 2] = int(lb + 0.5)
                        data[di + 3] = 255
                    else:
                        da = data[di + 3]
                        if da == 0:
                            data[di] = int(lr + 0.5)
                            data[di + 1] = int(lg + 0.5)
                            data[di + 2] = int(lb + 0.5)
                            data[di + 3] = int(sa * 255.0 + 0.5)
                        elif da == 255:
                            inv = 1.0 - sa
                            data[di] = int(lr * sa + data[di] * inv + 0.5)
                            data[di + 1] = int(lg * sa + data[di + 1] * inv + 0.5)
                            data[di + 2] = int(lb * sa + data[di + 2] * inv + 0.5)
                        else:
                            fa = da / 255.0
                            inv = 1.0 - sa
                            out_a = sa + fa * inv
                            w1 = sa / out_a
                            w2 = fa * inv / out_a
                            data[di] = int(lr * w1 + data[di] * w2 + 0.5)
                            data[di + 1] = int(lg * w1 + data[di + 1] * w2 + 0.5)
                            data[di + 2] = int(lb * w1 + data[di + 2] * w2 + 0.5)
                            data[di + 3] = int(out_a * 255.0 + 0.5)
            mi += 1
            di += 4


def paint_highlight(
    dst: Optional[Canvas],
    rect: Rect,
    radius: float,
    theme: Optional[Theme],
    clip: Optional[Rect] = None,
) -> None:
    """Paint the top-left light highlight clipped to a rounded rect."""
    if dst is None or rect.w <= 0 or rect.h <= 0:
        return
    if theme is None:
        theme = default_theme()
    mode = theme.theme_mode
    opacity = highlight_opacity(mode)
    if opacity <= 0.0:
        return
    hlc = highlight_color(mode)
    w = rect.w
    h = rect.h
    r = max(0.0, min(float(radius), min(w, h) / 2.0))
    mask = rounded_mask_coverage(w, h, r)
    x0 = max(0, -rect.x)
    y0 = max(0, -rect.y)
    x1 = min(w, dst.width - rect.x)
    y1 = min(h, dst.height - rect.y)
    if clip is not None:
        x0 = max(x0, clip.x - rect.x)
        y0 = max(y0, clip.y - rect.y)
        x1 = min(x1, clip.x + clip.w - rect.x)
        y1 = min(y1, clip.y + clip.h - rect.y)
    if x1 <= x0 or y1 <= y0:
        return
    hdx = w * HIGHLIGHT_END
    hdy = h * HIGHLIGHT_END
    denom = hdx * hdx + hdy * hdy
    if denom <= 0.0:
        return
    hx = hdx / denom
    data = dst.data
    width = dst.width
    inv255 = 1.0 / 255.0
    for yy in range(y0, y1):
        row_th = (0.5 * hdx + (yy + 0.5) * hdy) / denom
        mi = yy * w + x0
        di = ((rect.y + yy) * width + rect.x + x0) * 4
        for xx in range(x0, x1):
            cov = mask[mi]
            if cov:
                t = row_th + xx * hx
                if t < 0.0:
                    t = 0.0
                elif t > 1.0:
                    t = 1.0
                a = opacity * (1.0 - t) * cov * inv255
                if a > 0.0:
                    _blend(data, di, hlc.r, hlc.g, hlc.b, a)
            mi += 1
            di += 4


def paint_circle(
    dst: Optional[Canvas],
    cx: float,
    cy: float,
    radius: float,
    color: Color,
    alpha: float = 1.0,
) -> None:
    """Paint an anti-aliased filled circle with source-over blending."""
    if dst is None or radius <= 0.0 or alpha <= 0.0 or color.a == 0:
        return
    factor = clamp01(alpha) * (color.a / 255.0)
    if factor <= 0.0:
        return
    min_x = max(0, int(math.floor(cx - radius - 1.0)))
    max_x = min(dst.width, int(math.ceil(cx + radius + 1.0)))
    min_y = max(0, int(math.floor(cy - radius - 1.0)))
    max_y = min(dst.height, int(math.ceil(cy + radius + 1.0)))
    data = dst.data
    width = dst.width
    sr, sg, sb = color.r, color.g, color.b
    for y in range(min_y, max_y):
        py = y + 0.5
        di = (y * width + min_x) * 4
        for x in range(min_x, max_x):
            px = x + 0.5
            cov = radius + 0.5 - math.hypot(px - cx, py - cy)
            if cov > 0.0:
                _blend(data, di, sr, sg, sb, factor * clamp01(cov))
            di += 4


def _segment_distance(px: float, py: float, x1: float, y1: float, x2: float, y2: float) -> float:
    dx = x2 - x1
    dy = y2 - y1
    length_sq = dx * dx + dy * dy
    if length_sq <= 1e-12:
        return math.hypot(px - x1, py - y1)
    t = clamp01(((px - x1) * dx + (py - y1) * dy) / length_sq)
    return math.hypot(px - (x1 + dx * t), py - (y1 + dy * t))


def paint_capsule_line(
    dst: Optional[Canvas],
    x1: float,
    y1: float,
    x2: float,
    y2: float,
    width: float,
    color: Color,
    alpha: float = 1.0,
) -> None:
    """Paint a round-capped anti-aliased line segment with source-over blending."""
    if dst is None or width <= 0.0 or alpha <= 0.0 or color.a == 0:
        return
    factor = clamp01(alpha) * (color.a / 255.0)
    if factor <= 0.0:
        return
    r = width / 2.0
    min_x = max(0, int(math.floor(min(x1, x2) - r - 1.0)))
    max_x = min(dst.width, int(math.ceil(max(x1, x2) + r + 1.0)))
    min_y = max(0, int(math.floor(min(y1, y2) - r - 1.0)))
    max_y = min(dst.height, int(math.ceil(max(y1, y2) + r + 1.0)))
    data = dst.data
    canvas_width = dst.width
    sr, sg, sb = color.r, color.g, color.b
    for y in range(min_y, max_y):
        py = y + 0.5
        di = (y * canvas_width + min_x) * 4
        for x in range(min_x, max_x):
            px = x + 0.5
            d = _segment_distance(px, py, x1, y1, x2, y2)
            cov = r + 0.5 - d
            if cov > 0.0:
                _blend(data, di, sr, sg, sb, factor * clamp01(cov))
            di += 4


FOCUS_HIGHLIGHT_WIDTH = 2.0
FOCUS_CONTRAST_ALPHA = 0.55
FOCUS_DARK_FILL_THRESHOLD = 0.5


def focus_highlight_color(fill: Color, on_fill: Color) -> Color:
    """Contrast-adaptive focus highlight for a filled control.

    Dark fills pair with an opaque light highlight; light fills pair with the dark
    on-fill ink at ~55% alpha. on_fill is the palette on-primary/on-danger colour; a
    white/black fallback is used when it does not oppose the fill.
    """
    fill_luminance = relative_luminance(fill)
    on_luminance = relative_luminance(on_fill)
    if fill_luminance < FOCUS_DARK_FILL_THRESHOLD:
        if on_luminance > FOCUS_DARK_FILL_THRESHOLD:
            return Color(on_fill.r, on_fill.g, on_fill.b, 255)
        return Color(255, 255, 255, 255)
    if on_luminance < FOCUS_DARK_FILL_THRESHOLD:
        return with_alpha(on_fill, FOCUS_CONTRAST_ALPHA)
    return Color(0, 0, 0, round_go(FOCUS_CONTRAST_ALPHA * 255.0))


def _focus_fade(t: float) -> float:
    t = clamp01(t)
    return t * t * (3.0 - 2.0 * t)


def _focus_segment_distance_param(
    px: float, py: float, x1: float, y1: float, x2: float, y2: float
):
    dx = x2 - x1
    dy = y2 - y1
    length_sq = dx * dx + dy * dy
    if length_sq <= 1e-12:
        return math.hypot(px - x1, py - y1), 0.0
    t = clamp01(((px - x1) * dx + (py - y1) * dy) / length_sq)
    return math.hypot(px - (x1 + dx * t), py - (y1 + dy * t)), t


def paint_focus_ring(dst: Optional[Canvas], rect: Rect, radius: float, accent: Color) -> None:
    """Draw the Aether focus highlight: a bottom-left half-edge L on the shape boundary.

    Only the lower half of the left edge and the left half of the bottom edge are painted,
    joined across the bottom-left rounded corner. The stroke is about 2 px wide and fades
    toward both edge midpoints. No full ring, outline, four-side shadow or glow is drawn; the
    static highlight stays visible without motion.
    """
    if dst is None or rect.w <= 0 or rect.h <= 0 or accent.a == 0:
        return
    w = float(rect.w)
    h = float(rect.h)
    left = float(rect.x)
    top = float(rect.y)
    bottom = top + h
    cx = left + w / 2.0
    cy = top + h / 2.0
    r = max(0.0, min(float(radius), min(w, h) / 2.0))
    arc_cx = left + r
    arc_cy = bottom - r
    bottom_arm = max(0.0, cx - arc_cx)
    left_arm = max(0.0, arc_cy - cy)
    half_width = FOCUS_HIGHLIGHT_WIDTH / 2.0
    margin = half_width + 1.0
    x0 = max(0, int(math.floor(left - margin)))
    y0 = max(0, int(math.floor(cy - margin)))
    x1 = min(dst.width, int(math.ceil(cx + margin)))
    y1 = min(dst.height, int(math.ceil(bottom + margin)))
    if x1 <= x0 or y1 <= y0:
        return
    arc_start_fade = 1.0 if bottom_arm > 0.0 else 0.0
    arc_end_fade = 1.0 if left_arm > 0.0 else 0.0
    data = dst.data
    width = dst.width
    ar, ag, ab = accent.r, accent.g, accent.b
    alpha_factor = accent.a / 255.0
    half_pi = math.pi / 2.0
    for gy in range(y0, y1):
        py = gy + 0.5
        di = (gy * width + x0) * 4
        for gx in range(x0, x1):
            px = gx + 0.5
            best = 1.0e9
            fade = 0.0
            if bottom_arm > 0.0:
                d, t = _focus_segment_distance_param(px, py, cx, bottom, arc_cx, bottom)
                if d < best:
                    best = d
                    fade = _focus_fade(t)
            if left_arm > 0.0:
                d, t = _focus_segment_distance_param(px, py, left, cy, left, arc_cy)
                if d < best:
                    best = d
                    fade = _focus_fade(t)
            if r > 0.0:
                dx = px - arc_cx
                dy = py - arc_cy
                if dx <= 0.0 and dy >= 0.0:
                    d = abs(math.hypot(dx, dy) - r)
                    if d < best:
                        angle = math.atan2(dy, dx)
                        arc_t = clamp01((angle - half_pi) / half_pi)
                        if arc_start_fade == 0.0 and arc_end_fade == 0.0:
                            arc_fade = math.sin(math.pi * arc_t)
                        else:
                            arc_fade = arc_start_fade + (
                                arc_end_fade - arc_start_fade
                            ) * _focus_fade(arc_t)
                        best = d
                        fade = arc_fade
            if fade <= 0.0:
                di += 4
                continue
            cov = half_width + 0.5 - best
            if cov > 0.0:
                if cov > 1.0:
                    cov = 1.0
                a = alpha_factor * fade * cov
                if a > 0.0:
                    _blend(data, di, ar, ag, ab, a)
            di += 4


def paint_focus_shadow(dst: Optional[Canvas], rect: Rect, radius: float, accent: Color) -> None:
    """Compatibility shim: Aether focus has no shadow layer; use paint_focus_ring."""
    return


def _quantize_alpha(alpha: float) -> float:
    return round_go(clamp01(alpha) * 255.0) / 255.0


def _paint_glow(
    dst: Canvas,
    cx: float,
    cy: float,
    radius: float,
    color: Color,
    base_alpha: float,
) -> None:
    if radius <= 0.0 or base_alpha <= 0.0:
        return
    min_x = max(0, int(math.floor(cx - radius)))
    max_x = min(dst.width, int(math.ceil(cx + radius)))
    min_y = max(0, int(math.floor(cy - radius)))
    max_y = min(dst.height, int(math.ceil(cy + radius)))
    if max_x <= min_x or max_y <= min_y:
        return
    radius2 = radius * radius
    data = dst.data
    width = dst.width
    sr, sg, sb = color.r, color.g, color.b
    for y in range(min_y, max_y):
        dy = y + 0.5 - cy
        dy2 = dy * dy
        di = (y * width + min_x) * 4
        for x in range(min_x, max_x):
            dx = x + 0.5 - cx
            r2 = dx * dx + dy2
            if r2 < radius2:
                t = math.sqrt(r2) / radius
                if t <= 0.55:
                    factor = 1.0 - 0.65 * (t / 0.55)
                else:
                    factor = 0.35 * (1.0 - (t - 0.55) / 0.45)
                a = base_alpha * factor
                if a > 0.0:
                    da = data[di + 3]
                    if da == 255:
                        inv = 1.0 - a
                        data[di] = int(sr * a + data[di] * inv + 0.5)
                        data[di + 1] = int(sg * a + data[di + 1] * inv + 0.5)
                        data[di + 2] = int(sb * a + data[di + 2] * inv + 0.5)
                    elif da == 0:
                        data[di] = sr
                        data[di + 1] = sg
                        data[di + 2] = sb
                        data[di + 3] = int(a * 255.0 + 0.5)
                    else:
                        fa = da / 255.0
                        inv = 1.0 - a
                        out_a = a + fa * inv
                        w1 = a / out_a
                        w2 = fa * inv / out_a
                        data[di] = int(sr * w1 + data[di] * w2 + 0.5)
                        data[di + 1] = int(sg * w1 + data[di + 1] * w2 + 0.5)
                        data[di + 2] = int(sb * w1 + data[di + 2] * w2 + 0.5)
                        data[di + 3] = int(out_a * 255.0 + 0.5)
            di += 4


def paint_ambient_background(
    dst: Optional[Canvas],
    width: int,
    height: int,
    theme: Optional[Theme],
) -> None:
    """Paint the theme background with soft mist/peach ambient glows."""
    if dst is None or width <= 0 or height <= 0:
        return
    if theme is None:
        theme = default_theme()
    bg = theme.color(ColorRole.BG)
    dst.fill_rect(0, 0, width, height, Color(bg.r, bg.g, bg.b, 255))
    alpha = 0.16 if theme.theme_mode == ThemeMode.DARK else 0.20
    mist = theme.color(ColorRole.MIST)
    peach = theme.color(ColorRole.PEACH)
    largest = float(max(width, height))
    _paint_glow(dst, width * 0.16, height * 0.12, largest * 0.58, mist, _quantize_alpha(alpha))
    _paint_glow(dst, width * 0.86, height * 0.84, largest * 0.52, peach, _quantize_alpha(alpha))
    _paint_glow(dst, width * 0.72, height * 0.18, largest * 0.34, mist, _quantize_alpha(alpha * 0.35))


# Go-style aliases kept for cross-platform documentation parity.
PaintSoftShadow = paint_soft_shadow
PaintShadows = paint_shadows
PaintGlassSurface = paint_glass_surface
PaintHighlight = paint_highlight
PaintFocusShadow = paint_focus_shadow
PaintFocusRing = paint_focus_ring
PaintAmbientBackground = paint_ambient_background
PaintCircle = paint_circle
PaintCapsuleLine = paint_capsule_line
RoundedMask = rounded_mask_coverage
