# Aether UI · Python 0.1.0
# Copyright 2026 AskaEth
# SPDX-License-Identifier: Apache-2.0

"""Built-in 5x7 bitmap font for ASCII.

Python's standard library ships no font rasterizer, so text is rendered with a compact
bitmap font; lowercase maps to uppercase glyphs and non-ASCII characters render as a
placeholder box so layout stays stable.
"""

from __future__ import annotations

from typing import Optional

from .color import Color
from .render import Canvas, Rect

GLYPHS = {
    " ": ("00000", "00000", "00000", "00000", "00000", "00000", "00000"),
    "A": ("01110", "10001", "10001", "11111", "10001", "10001", "10001"),
    "B": ("11110", "10001", "10001", "11110", "10001", "10001", "11110"),
    "C": ("01110", "10001", "10000", "10000", "10000", "10001", "01110"),
    "D": ("11110", "10001", "10001", "10001", "10001", "10001", "11110"),
    "E": ("11111", "10000", "10000", "11110", "10000", "10000", "11111"),
    "F": ("11111", "10000", "10000", "11110", "10000", "10000", "10000"),
    "G": ("01110", "10001", "10000", "10111", "10001", "10001", "01110"),
    "H": ("10001", "10001", "10001", "11111", "10001", "10001", "10001"),
    "I": ("01110", "00100", "00100", "00100", "00100", "00100", "01110"),
    "J": ("00111", "00010", "00010", "00010", "00010", "10010", "01100"),
    "K": ("10001", "10010", "10100", "11000", "10100", "10010", "10001"),
    "L": ("10000", "10000", "10000", "10000", "10000", "10000", "11111"),
    "M": ("10001", "11011", "10101", "10101", "10001", "10001", "10001"),
    "N": ("10001", "11001", "10101", "10011", "10001", "10001", "10001"),
    "O": ("01110", "10001", "10001", "10001", "10001", "10001", "01110"),
    "P": ("11110", "10001", "10001", "11110", "10000", "10000", "10000"),
    "Q": ("01110", "10001", "10001", "10001", "10101", "10010", "01101"),
    "R": ("11110", "10001", "10001", "11110", "10100", "10010", "10001"),
    "S": ("01111", "10000", "10000", "01110", "00001", "00001", "11110"),
    "T": ("11111", "00100", "00100", "00100", "00100", "00100", "00100"),
    "U": ("10001", "10001", "10001", "10001", "10001", "10001", "01110"),
    "V": ("10001", "10001", "10001", "10001", "10001", "01010", "00100"),
    "W": ("10001", "10001", "10001", "10101", "10101", "11011", "10001"),
    "X": ("10001", "10001", "01010", "00100", "01010", "10001", "10001"),
    "Y": ("10001", "10001", "01010", "00100", "00100", "00100", "00100"),
    "Z": ("11111", "00001", "00010", "00100", "01000", "10000", "11111"),
    "0": ("01110", "10001", "10011", "10101", "11001", "10001", "01110"),
    "1": ("00100", "01100", "00100", "00100", "00100", "00100", "01110"),
    "2": ("01110", "10001", "00001", "00010", "00100", "01000", "11111"),
    "3": ("11110", "00001", "00001", "01110", "00001", "00001", "11110"),
    "4": ("00010", "00110", "01010", "10010", "11111", "00010", "00010"),
    "5": ("11111", "10000", "10000", "11110", "00001", "00001", "11110"),
    "6": ("01110", "10000", "10000", "11110", "10001", "10001", "01110"),
    "7": ("11111", "00001", "00010", "00100", "01000", "01000", "01000"),
    "8": ("01110", "10001", "10001", "01110", "10001", "10001", "01110"),
    "9": ("01110", "10001", "10001", "01111", "00001", "00001", "01110"),
    ".": ("00000", "00000", "00000", "00000", "00000", "01100", "01100"),
    ",": ("00000", "00000", "00000", "00000", "01100", "00100", "01000"),
    ":": ("00000", "01100", "01100", "00000", "01100", "01100", "00000"),
    ";": ("00000", "01100", "01100", "00000", "01100", "00100", "01000"),
    "!": ("00100", "00100", "00100", "00100", "00100", "00000", "00100"),
    "?": ("01110", "10001", "00001", "00010", "00100", "00000", "00100"),
    "-": ("00000", "00000", "00000", "11111", "00000", "00000", "00000"),
    "_": ("00000", "00000", "00000", "00000", "00000", "00000", "11111"),
    "+": ("00000", "00100", "00100", "11111", "00100", "00100", "00000"),
    "/": ("00001", "00001", "00010", "00100", "01000", "10000", "10000"),
    "(": ("00010", "00100", "01000", "01000", "01000", "00100", "00010"),
    ")": ("01000", "00100", "00010", "00010", "00010", "00100", "01000"),
    "[": ("01110", "01000", "01000", "01000", "01000", "01000", "01110"),
    "]": ("01110", "00010", "00010", "00010", "00010", "00010", "01110"),
    "%": ("11001", "11010", "00010", "00100", "01000", "01011", "10011"),
    "#": ("01010", "01010", "11111", "01010", "11111", "01010", "01010"),
    "*": ("00000", "10101", "01110", "11111", "01110", "10101", "00000"),
    "=": ("00000", "00000", "11111", "00000", "11111", "00000", "00000"),
    "<": ("00010", "00100", "01000", "10000", "01000", "00100", "00010"),
    ">": ("01000", "00100", "00010", "00001", "00010", "00100", "01000"),
    "&": ("01100", "10010", "10100", "01000", "10101", "10010", "01101"),
    "'": ("00100", "00100", "00000", "00000", "00000", "00000", "00000"),
    '"': ("01010", "01010", "00000", "00000", "00000", "00000", "00000"),
}

_PLACEHOLDER = ("11111", "10001", "10001", "10001", "10001", "10001", "11111")


def text_scale(size: int) -> int:
    if size <= 0:
        return 1
    scale = (size + 4) // 8
    return 1 if scale < 1 else scale


def measure_text(text: str, size: int):
    """Return the pixel width and height of text rendered at the given pixel size."""
    if not text:
        return 0, 0
    scale = text_scale(size)
    count = 0
    for ch in text:
        if ch == "\n":
            continue
        count += 1
    if count == 0:
        return 0, 0
    return (count * 6 - 1) * scale, 7 * scale


def draw_text(
    dst: Optional[Canvas],
    text: str,
    size: int,
    color: Color,
    x: int,
    y: int,
    bold: bool = False,
) -> None:
    """Render text with the built-in bitmap font, top-left anchored at (x, y)."""
    if not text or dst is None:
        return
    scale = text_scale(size)
    advance = 6 * scale
    glyph_h = 7 * scale
    if glyph_h <= 0:
        return
    bold_extra = 1 if bold else 0
    for index, ch in enumerate(text):
        if ch == "\n":
            continue
        rows = GLYPHS.get(ch)
        if rows is None and "a" <= ch <= "z":
            rows = GLYPHS.get(ch.upper())
        if rows is None:
            rows = _PLACEHOLDER
        base_x = x + index * advance
        for row in range(7):
            line = rows[row]
            col = 0
            while col < 5:
                if line[col] == "1":
                    start = col
                    while col < 5 and line[col] == "1":
                        col += 1
                    run = col - start
                    px = base_x + start * scale
                    pw = run * scale + bold_extra
                    py = y + row * scale
                    dst.fill_rect(px, py, pw, scale, color)
                else:
                    col += 1


def draw_text_centered(
    dst: Optional[Canvas],
    text: str,
    size: int,
    color: Color,
    rect: Rect,
    bold: bool = False,
) -> None:
    """Center text within rect."""
    if dst is None:
        return
    w, h = measure_text(text, size)
    if bold:
        w += 1
    x = rect.x + int((rect.w - w) / 2)
    y = rect.y + int((rect.h - h) / 2)
    draw_text(dst, text, size, color, x, y, bold)


def draw_text_left(
    dst: Optional[Canvas],
    text: str,
    size: int,
    color: Color,
    x: int,
    rect: Rect,
    bold: bool = False,
) -> None:
    """Draw text vertically centered inside rect, starting at x."""
    if dst is None:
        return
    _, h = measure_text(text, size)
    y = rect.y + int((rect.h - h) / 2)
    draw_text(dst, text, size, color, x, y, bold)


def trim_text(text: str) -> str:
    """Keep only the first line for bitmap rendering."""
    index = text.find("\n")
    return text[:index] if index >= 0 else text


def fit_text_width(text: str, size: int, max_width: int) -> str:
    """Truncate text to the glyph count that fits max_width (Go fitTextWidth parity)."""
    if not text or max_width <= 0:
        return ""
    scale = text_scale(size)
    max_count = (max_width // scale + 1) // 6
    if max_count <= 0:
        return ""
    if len(text) > max_count:
        return text[:max_count]
    return text


def wrap_text_lines(text: str, size: int, max_width: int):
    """Split on newlines and hard-wrap each line to the glyphs that fit max_width."""
    if not text or max_width <= 0:
        return []
    scale = text_scale(size)
    max_count = (max_width // scale + 1) // 6
    if max_count < 1:
        max_count = 1
    lines = []
    for raw in text.split("\n"):
        if raw == "":
            lines.append("")
            continue
        for start in range(0, len(raw), max_count):
            lines.append(raw[start : start + max_count])
    return lines


MeasureText = measure_text
DrawText = draw_text
DrawTextCentered = draw_text_centered
DrawTextLeft = draw_text_left
TrimText = trim_text
FitTextWidth = fit_text_width
WrapTextLines = wrap_text_lines
