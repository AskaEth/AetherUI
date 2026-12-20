// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image/color"
	"math"
	"strconv"
	"strings"
)

// ParseHex parses "#rrggbb" (or "rrggbb", "#rgb") into an opaque NRGBA colour.
func ParseHex(hex string) color.NRGBA {
	s := strings.TrimPrefix(strings.TrimSpace(hex), "#")
	if len(s) == 3 {
		s = string([]byte{s[0], s[0], s[1], s[1], s[2], s[2]})
	}
	if len(s) != 6 {
		return color.NRGBA{A: 0xff}
	}
	v, err := strconv.ParseUint(s, 16, 32)
	if err != nil {
		return color.NRGBA{A: 0xff}
	}
	return color.NRGBA{R: uint8(v >> 16), G: uint8(v >> 8), B: uint8(v), A: 0xff}
}

// WithAlpha scales the colour alpha by alpha (clamped to 0..1).
func WithAlpha(c color.NRGBA, alpha float64) color.NRGBA {
	a := clamp01(alpha)
	c.A = uint8(math.Round(a * float64(c.A)))
	return c
}

// Mix linearly interpolates two colours (including alpha) by amount 0..1.
func Mix(a, b color.NRGBA, amount float64) color.NRGBA {
	t := clamp01(amount)
	mix := func(x, y uint8) uint8 {
		return uint8(math.Round(float64(x) + (float64(y)-float64(x))*t))
	}
	return color.NRGBA{
		R: mix(a.R, b.R),
		G: mix(a.G, b.G),
		B: mix(a.B, b.B),
		A: mix(a.A, b.A),
	}
}

// CompositeOver composites top over bottom using source-over (unpremultiplied NRGBA inputs).
func CompositeOver(top, bottom color.NRGBA) color.NRGBA {
	ta := float64(top.A) / 255.0
	ba := float64(bottom.A) / 255.0
	outA := ta + ba*(1-ta)
	if outA <= 0 {
		return color.NRGBA{}
	}
	channel := func(t, b uint8) uint8 {
		v := (float64(t)*ta + float64(b)*ba*(1-ta)) / outA
		return uint8(math.Round(math.Min(255, math.Max(0, v))))
	}
	return color.NRGBA{
		R: channel(top.R, bottom.R),
		G: channel(top.G, bottom.G),
		B: channel(top.B, bottom.B),
		A: uint8(math.Round(outA * 255)),
	}
}

// RelativeLuminance computes WCAG relative luminance from the RGB channels.
func RelativeLuminance(c color.NRGBA) float64 {
	r := linearize(float64(c.R) / 255.0)
	g := linearize(float64(c.G) / 255.0)
	b := linearize(float64(c.B) / 255.0)
	return 0.2126*r + 0.7152*g + 0.0722*b
}

// ContrastRatio computes the WCAG contrast ratio between two colours.
func ContrastRatio(a, b color.NRGBA) float64 {
	la := RelativeLuminance(a)
	lb := RelativeLuminance(b)
	lighter := math.Max(la, lb)
	darker := math.Min(la, lb)
	return (lighter + 0.05) / (darker + 0.05)
}

func linearize(channel float64) float64 {
	if channel <= 0.04045 {
		return channel / 12.92
	}
	return math.Pow((channel+0.055)/1.055, 2.4)
}

func clamp01(v float64) float64 {
	if v < 0 {
		return 0
	}
	if v > 1 {
		return 1
	}
	return v
}

func clampInt(v, lo, hi int) int {
	if v < lo {
		return lo
	}
	if v > hi {
		return hi
	}
	return v
}
