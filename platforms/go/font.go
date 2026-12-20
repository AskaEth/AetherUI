// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"image/color"
	"image/draw"
	"strings"
)

// The Go standard library ships no font rasterizer, so this package renders text with a
// compact built-in 5x7 bitmap font for ASCII. Lowercase letters map to uppercase glyphs;
// non-ASCII runes render as a placeholder box so layout remains stable.

var glyph5x7 = map[rune][7]string{
	' ':  {"00000", "00000", "00000", "00000", "00000", "00000", "00000"},
	'A':  {"01110", "10001", "10001", "11111", "10001", "10001", "10001"},
	'B':  {"11110", "10001", "10001", "11110", "10001", "10001", "11110"},
	'C':  {"01110", "10001", "10000", "10000", "10000", "10001", "01110"},
	'D':  {"11110", "10001", "10001", "10001", "10001", "10001", "11110"},
	'E':  {"11111", "10000", "10000", "11110", "10000", "10000", "11111"},
	'F':  {"11111", "10000", "10000", "11110", "10000", "10000", "10000"},
	'G':  {"01110", "10001", "10000", "10111", "10001", "10001", "01110"},
	'H':  {"10001", "10001", "10001", "11111", "10001", "10001", "10001"},
	'I':  {"01110", "00100", "00100", "00100", "00100", "00100", "01110"},
	'J':  {"00111", "00010", "00010", "00010", "00010", "10010", "01100"},
	'K':  {"10001", "10010", "10100", "11000", "10100", "10010", "10001"},
	'L':  {"10000", "10000", "10000", "10000", "10000", "10000", "11111"},
	'M':  {"10001", "11011", "10101", "10101", "10001", "10001", "10001"},
	'N':  {"10001", "11001", "10101", "10011", "10001", "10001", "10001"},
	'O':  {"01110", "10001", "10001", "10001", "10001", "10001", "01110"},
	'P':  {"11110", "10001", "10001", "11110", "10000", "10000", "10000"},
	'Q':  {"01110", "10001", "10001", "10001", "10101", "10010", "01101"},
	'R':  {"11110", "10001", "10001", "11110", "10100", "10010", "10001"},
	'S':  {"01111", "10000", "10000", "01110", "00001", "00001", "11110"},
	'T':  {"11111", "00100", "00100", "00100", "00100", "00100", "00100"},
	'U':  {"10001", "10001", "10001", "10001", "10001", "10001", "01110"},
	'V':  {"10001", "10001", "10001", "10001", "10001", "01010", "00100"},
	'W':  {"10001", "10001", "10001", "10101", "10101", "11011", "10001"},
	'X':  {"10001", "10001", "01010", "00100", "01010", "10001", "10001"},
	'Y':  {"10001", "10001", "01010", "00100", "00100", "00100", "00100"},
	'Z':  {"11111", "00001", "00010", "00100", "01000", "10000", "11111"},
	'0':  {"01110", "10001", "10011", "10101", "11001", "10001", "01110"},
	'1':  {"00100", "01100", "00100", "00100", "00100", "00100", "01110"},
	'2':  {"01110", "10001", "00001", "00010", "00100", "01000", "11111"},
	'3':  {"11110", "00001", "00001", "01110", "00001", "00001", "11110"},
	'4':  {"00010", "00110", "01010", "10010", "11111", "00010", "00010"},
	'5':  {"11111", "10000", "10000", "11110", "00001", "00001", "11110"},
	'6':  {"01110", "10000", "10000", "11110", "10001", "10001", "01110"},
	'7':  {"11111", "00001", "00010", "00100", "01000", "01000", "01000"},
	'8':  {"01110", "10001", "10001", "01110", "10001", "10001", "01110"},
	'9':  {"01110", "10001", "10001", "01111", "00001", "00001", "01110"},
	'.':  {"00000", "00000", "00000", "00000", "00000", "01100", "01100"},
	',':  {"00000", "00000", "00000", "00000", "01100", "00100", "01000"},
	':':  {"00000", "01100", "01100", "00000", "01100", "01100", "00000"},
	';':  {"00000", "01100", "01100", "00000", "01100", "00100", "01000"},
	'!':  {"00100", "00100", "00100", "00100", "00100", "00000", "00100"},
	'?':  {"01110", "10001", "00001", "00010", "00100", "00000", "00100"},
	'-':  {"00000", "00000", "00000", "11111", "00000", "00000", "00000"},
	'_':  {"00000", "00000", "00000", "00000", "00000", "00000", "11111"},
	'+':  {"00000", "00100", "00100", "11111", "00100", "00100", "00000"},
	'/':  {"00001", "00001", "00010", "00100", "01000", "10000", "10000"},
	'(':  {"00010", "00100", "01000", "01000", "01000", "00100", "00010"},
	')':  {"01000", "00100", "00010", "00010", "00010", "00100", "01000"},
	'[':  {"01110", "01000", "01000", "01000", "01000", "01000", "01110"},
	']':  {"01110", "00010", "00010", "00010", "00010", "00010", "01110"},
	'%':  {"11001", "11010", "00010", "00100", "01000", "01011", "10011"},
	'#':  {"01010", "01010", "11111", "01010", "11111", "01010", "01010"},
	'*':  {"00000", "10101", "01110", "11111", "01110", "10101", "00000"},
	'=':  {"00000", "00000", "11111", "00000", "11111", "00000", "00000"},
	'<':  {"00010", "00100", "01000", "10000", "01000", "00100", "00010"},
	'>':  {"01000", "00100", "00010", "00001", "00010", "00100", "01000"},
	'&':  {"01100", "10010", "10100", "01000", "10101", "10010", "01101"},
	'\'': {"00100", "00100", "00000", "00000", "00000", "00000", "00000"},
	'"':  {"01010", "01010", "00000", "00000", "00000", "00000", "00000"},
}

func textScale(size int) int {
	if size <= 0 {
		return 1
	}
	s := (size + 4) / 8
	if s < 1 {
		s = 1
	}
	return s
}

// MeasureText returns the pixel width and height of text rendered at the given pixel size.
func MeasureText(text string, size int) (int, int) {
	if text == "" {
		return 0, 0
	}
	scale := textScale(size)
	count := 0
	for _, r := range text {
		if r == '\n' {
			continue
		}
		count++
	}
	if count == 0 {
		return 0, 0
	}
	width := (count*6 - 1) * scale
	return width, 7 * scale
}

// DrawText renders text with the built-in bitmap font, top-left anchored at (x, y).
func DrawText(dst *image.NRGBA, text string, size int, c color.NRGBA, x, y int, bold bool) {
	if text == "" || dst == nil {
		return
	}
	scale := textScale(size)
	runes := []rune(text)
	glyphH := 7 * scale
	advance := 6 * scale
	width := (len(runes)*6 - 1) * scale
	if bold {
		width += 1
	}
	if width <= 0 || glyphH <= 0 {
		return
	}
	mask := image.NewAlpha(image.Rect(0, 0, width+scale, glyphH))
	for idx, r := range runes {
		if r == '\n' {
			continue
		}
		rows, ok := glyph5x7[r]
		if !ok {
			if r >= 'a' && r <= 'z' {
				rows, ok = glyph5x7[r-('a'-'A')]
			}
		}
		if !ok {
			rows = [7]string{"11111", "10001", "10001", "10001", "10001", "10001", "11111"}
		}
		baseX := idx * advance
		for row := 0; row < 7; row++ {
			for col := 0; col < 5; col++ {
				if rows[row][col] != '1' {
					continue
				}
				for sy := 0; sy < scale; sy++ {
					for sx := 0; sx < scale; sx++ {
						px := baseX + col*scale + sx
						py := row*scale + sy
						mask.SetAlpha(px, py, color.Alpha{A: 255})
						if bold {
							mask.SetAlpha(px+1, py, color.Alpha{A: 255})
						}
					}
				}
			}
		}
	}
	r := image.Rect(x, y, x+width+scale, y+glyphH)
	draw.DrawMask(dst, r, image.NewUniform(c), image.Point{}, mask, image.Point{}, draw.Over)
}

// DrawTextCentered centers text within rect.
func DrawTextCentered(dst *image.NRGBA, text string, size int, c color.NRGBA, rect Rect, bold bool) {
	w, h := MeasureText(text, size)
	if bold {
		w++
	}
	x := rect.X + (rect.W-w)/2
	y := rect.Y + (rect.H-h)/2
	DrawText(dst, text, size, c, x, y, bold)
}

// DrawTextLeft draws text vertically centered inside rect, starting at x.
func DrawTextLeft(dst *image.NRGBA, text string, size int, c color.NRGBA, x int, rect Rect, bold bool) {
	_, h := MeasureText(text, size)
	y := rect.Y + (rect.H-h)/2
	DrawText(dst, text, size, c, x, y, bold)
}

// TrimText keeps only the first line for bitmap rendering.
func TrimText(text string) string {
	if i := strings.IndexByte(text, '\n'); i >= 0 {
		return text[:i]
	}
	return text
}

// wrapTextWidth wraps text to maxWidth using the bitmap font, preserving explicit newlines.
// It breaks on the last space when available and falls back to per-character wrapping for
// long tokens or non-ASCII placeholder glyphs.
func wrapTextWidth(text string, size, maxWidth int, bold bool) []string {
	if text == "" || maxWidth <= 0 {
		return nil
	}
	scale := textScale(size)
	boldExtra := 0
	if bold {
		boldExtra = 1
	}
	widthOf := func(runes []rune) int {
		if len(runes) == 0 {
			return 0
		}
		return (len(runes)*6-1)*scale + boldExtra
	}
	paragraphs := strings.Split(text, "\n")
	lines := make([]string, 0, len(paragraphs))
	for _, paragraph := range paragraphs {
		if paragraph == "" {
			lines = append(lines, "")
			continue
		}
		remaining := []rune(paragraph)
		for len(remaining) > 0 {
			fit := 0
			lastSpace := -1
			for fit < len(remaining) {
				if widthOf(remaining[:fit+1]) > maxWidth && fit > 0 {
					break
				}
				if remaining[fit] == ' ' {
					lastSpace = fit
				}
				fit++
			}
			if fit >= len(remaining) {
				lines = append(lines, string(remaining))
				break
			}
			breakAt := fit
			if lastSpace > 0 {
				breakAt = lastSpace
			}
			if breakAt <= 0 {
				breakAt = 1
			}
			lines = append(lines, string(remaining[:breakAt]))
			next := breakAt
			for next < len(remaining) && remaining[next] == ' ' {
				next++
			}
			remaining = remaining[next:]
		}
	}
	return lines
}
