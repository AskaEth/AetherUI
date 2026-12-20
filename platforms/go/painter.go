// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"image/color"
	"image/draw"
	"math"
)

// Reserved margins around painted controls/cards for soft shadows and focus outlines.
const (
	ControlChrome = 8
	CardChrome    = 16
)

// Rect is an axis-aligned pixel rectangle.
type Rect struct {
	X, Y, W, H int
}

func (r Rect) Inset(n int) Rect {
	return Rect{r.X + n, r.Y + n, maxInt(0, r.W-2*n), maxInt(0, r.H-2*n)}
}

func (r Rect) Bounds() image.Rectangle {
	return image.Rect(r.X, r.Y, r.X+r.W, r.Y+r.H)
}

func maxInt(a, b int) int {
	if a > b {
		return a
	}
	return b
}

// RoundedMask builds an anti-aliased rounded rectangle coverage mask.
func RoundedMask(w, h int, radius float64) *image.Alpha {
	if w <= 0 || h <= 0 {
		return image.NewAlpha(image.Rect(0, 0, 0, 0))
	}
	if radius < 0 {
		radius = 0
	}
	maxR := float64(minInt(w, h)) / 2.0
	if radius > maxR {
		radius = maxR
	}
	mask := image.NewAlpha(image.Rect(0, 0, w, h))
	cx := float64(w) / 2.0
	cy := float64(h) / 2.0
	hw := float64(w) / 2.0
	hh := float64(h) / 2.0
	for y := 0; y < h; y++ {
		py := float64(y) + 0.5
		for x := 0; x < w; x++ {
			px := float64(x) + 0.5
			qx := math.Abs(px-cx) - (hw - radius)
			qy := math.Abs(py-cy) - (hh - radius)
			outside := math.Hypot(math.Max(qx, 0), math.Max(qy, 0))
			inside := math.Min(math.Max(qx, qy), 0)
			d := outside + inside - radius
			cov := clamp01(0.5 - d)
			if cov > 0 {
				off := mask.PixOffset(x, y)
				mask.Pix[off] = uint8(math.Round(cov * 255))
			}
		}
	}
	return mask
}

func drawMaskedUniform(dst *image.NRGBA, rect Rect, c color.NRGBA, mask *image.Alpha) {
	if dst == nil || rect.W <= 0 || rect.H <= 0 || c.A == 0 {
		return
	}
	draw.DrawMask(dst, rect.Bounds(), image.NewUniform(c), image.Point{}, mask, image.Point{}, draw.Over)
}

// PaintSoftShadow draws one soft, outward-only shadow layer by stacking expanded rounded masks.
func PaintSoftShadow(dst *image.NRGBA, rect Rect, radius float64, spec ShadowSpec) {
	if dst == nil || spec.Opacity <= 0 || rect.W <= 0 || rect.H <= 0 {
		return
	}
	steps := clampInt(int(math.Ceil(math.Max(1, spec.Blur)/3.0)), 2, 16)
	perLayer := 1.0 - math.Pow(1.0-math.Min(0.995, spec.Opacity), 1.0/float64(steps))
	alpha := uint8(math.Round(perLayer * 255))
	if alpha == 0 {
		return
	}
	c := spec.Color
	c.A = alpha
	for i := steps; i >= 0; i-- {
		expansion := spec.Spread + spec.Blur*float64(i)/float64(steps)
		r := Rect{
			X: rect.X + int(math.Round(spec.X-expansion)),
			Y: rect.Y + int(math.Round(spec.Y-expansion)),
			W: rect.W + int(math.Round(expansion*2)),
			H: rect.H + int(math.Round(expansion*2)),
		}
		if r.W <= 0 || r.H <= 0 {
			continue
		}
		rad := math.Max(0, radius+expansion)
		drawMaskedUniform(dst, r, c, RoundedMask(r.W, r.H, rad))
	}
}

func PaintShadows(dst *image.NRGBA, rect Rect, radius float64, specs []ShadowSpec) {
	for _, spec := range specs {
		PaintSoftShadow(dst, rect, radius, spec)
	}
}

// PaintGlassSurface paints a glass surface: base fill, 115deg mist/peach wash and an optional
// top-left highlight. No solid border and no inner shadow are drawn.
func PaintGlassSurface(dst *image.NRGBA, rect Rect, radius float64, theme *Theme, style SurfaceStyle,
	base, tint, pair color.NRGBA, fillOpacity float64, highlight bool) {
	if dst == nil || rect.W <= 0 || rect.H <= 0 {
		return
	}
	if theme == nil {
		theme = DefaultTheme()
	}
	mask := RoundedMask(rect.W, rect.H, radius)
	drawMaskedUniform(dst, rect, WithAlpha(base, fillOpacity), mask)

	if style.WashStartOpacity > 0 || style.WashMiddleOpacity > 0 || style.WashEndOpacity > 0 {
		layer := washLayer(rect.W, rect.H, tint, pair,
			style.WashStartOpacity, style.WashMiddleOpacity, style.WashEndOpacity)
		draw.DrawMask(dst, rect.Bounds(), layer, image.Point{}, mask, image.Point{}, draw.Over)
	}
	if highlight {
		paintHighlightMasked(dst, rect, mask, theme)
	}
}

func washLayer(w, h int, tint, pair color.NRGBA, start, middle, end float64) *image.NRGBA {
	layer := image.NewNRGBA(image.Rect(0, 0, w, h))
	angle := 115.0 * math.Pi / 180.0
	dx := math.Sin(angle)
	dy := -math.Cos(angle)
	halfLen := (math.Abs(float64(w)*dx) + math.Abs(float64(h)*dy)) / 2.0
	if halfLen < 0.001 {
		return layer
	}
	cx := float64(w) / 2.0
	cy := float64(h) / 2.0
	c0 := WithAlpha(pair, start)
	c1 := WithAlpha(tint, middle)
	c2 := WithAlpha(tint, end)
	for y := 0; y < h; y++ {
		for x := 0; x < w; x++ {
			t := ((float64(x)+0.5-cx)*dx+(float64(y)+0.5-cy)*dy)/(2*halfLen) + 0.5
			t = clamp01(t)
			var c color.NRGBA
			if t < 0.5 {
				c = Mix(c0, c1, t/0.5)
			} else {
				c = Mix(c1, c2, (t-0.5)/0.5)
			}
			off := layer.PixOffset(x, y)
			layer.Pix[off+0] = c.R
			layer.Pix[off+1] = c.G
			layer.Pix[off+2] = c.B
			layer.Pix[off+3] = c.A
		}
	}
	return layer
}

// PaintHighlight paints the top-left light highlight clipped to a rounded rect.
func PaintHighlight(dst *image.NRGBA, rect Rect, radius float64, theme *Theme) {
	if theme == nil {
		theme = DefaultTheme()
	}
	paintHighlightMasked(dst, rect, RoundedMask(rect.W, rect.H, radius), theme)
}

func paintHighlightMasked(dst *image.NRGBA, rect Rect, mask *image.Alpha, theme *Theme) {
	if rect.W <= 0 || rect.H <= 0 {
		return
	}
	mode := theme.ThemeMode
	hl := HighlightColor(mode)
	opacity := HighlightOpacity(mode)
	if opacity <= 0 {
		return
	}
	layer := image.NewNRGBA(image.Rect(0, 0, rect.W, rect.H))
	dx := float64(rect.W) * HighlightEnd
	dy := float64(rect.H) * HighlightEnd
	denom := dx*dx + dy*dy
	if denom <= 0 {
		return
	}
	for y := 0; y < rect.H; y++ {
		for x := 0; x < rect.W; x++ {
			t := ((float64(x)+0.5)*dx + (float64(y)+0.5)*dy) / denom
			t = clamp01(t)
			a := uint8(math.Round(opacity * (1 - t) * 255))
			off := layer.PixOffset(x, y)
			layer.Pix[off+0] = hl.R
			layer.Pix[off+1] = hl.G
			layer.Pix[off+2] = hl.B
			layer.Pix[off+3] = a
		}
	}
	draw.DrawMask(dst, rect.Bounds(), layer, image.Point{}, mask, image.Point{}, draw.Over)
}

// PaintFocusShadow paints the short directional accent underlay used with the focus ring.
func PaintFocusShadow(dst *image.NRGBA, rect Rect, radius float64, accent color.NRGBA) {
	r := Rect{rect.X + 2, rect.Y + 3, rect.W, rect.H}
	drawMaskedUniform(dst, r, WithAlpha(accent, 0.55), RoundedMask(r.W, r.H, radius))
}

// PaintFocusRing draws a dashed accent focus outline offset outside the surface.
func PaintFocusRing(dst *image.NRGBA, rect Rect, radius float64, accent color.NRGBA) {
	if dst == nil {
		return
	}
	offset := 3
	outer := Rect{rect.X - offset, rect.Y - offset, rect.W + offset*2, rect.H + offset*2}
	if outer.W <= 0 || outer.H <= 0 {
		return
	}
	mask := image.NewAlpha(image.Rect(0, 0, outer.W, outer.H))
	rad := radius + float64(offset)
	hw := float64(outer.W) / 2.0
	hh := float64(outer.H) / 2.0
	if rad > math.Min(hw, hh) {
		rad = math.Min(hw, hh)
	}
	for y := 0; y < outer.H; y++ {
		for x := 0; x < outer.W; x++ {
			qx := math.Abs(float64(x)+0.5-hw) - (hw - rad)
			qy := math.Abs(float64(y)+0.5-hh) - (hh - rad)
			d := math.Hypot(math.Max(qx, 0), math.Max(qy, 0)) + math.Min(math.Max(qx, qy), 0) - rad
			if math.Abs(d) > 1.1 {
				continue
			}
			if ((x+y)/4)%2 != 0 {
				continue
			}
			cov := clamp01(1.1 - math.Abs(d))
			mask.SetAlpha(x, y, color.Alpha{A: uint8(math.Round(cov * 255))})
		}
	}
	drawMaskedUniform(dst, outer, WithAlpha(accent, 0.95), mask)
}

// PaintAmbientBackground paints the theme background with soft mist/peach ambient glows.
func PaintAmbientBackground(dst *image.NRGBA, width, height int, theme *Theme) {
	if dst == nil || width <= 0 || height <= 0 {
		return
	}
	if theme == nil {
		theme = DefaultTheme()
	}
	draw.Draw(dst, image.Rect(0, 0, width, height), image.NewUniform(theme.Color(ColorBG)), image.Point{}, draw.Src)
	alpha := 0.20
	if theme.ThemeMode == ThemeDark {
		alpha = 0.16
	}
	mist := theme.Color(ColorMist)
	peach := theme.Color(ColorPeach)
	largest := float64(maxInt(width, height))
	paintGlow(dst, float64(width)*0.16, float64(height)*0.12, largest*0.58, WithAlpha(mist, alpha), width, height)
	paintGlow(dst, float64(width)*0.86, float64(height)*0.84, largest*0.52, WithAlpha(peach, alpha), width, height)
	paintGlow(dst, float64(width)*0.72, float64(height)*0.18, largest*0.34, WithAlpha(mist, alpha*0.35), width, height)
}

func paintGlow(dst *image.NRGBA, cx, cy, radius float64, peak color.NRGBA, width, height int) {
	if radius <= 0 || peak.A == 0 {
		return
	}
	minX := clampInt(int(math.Floor(cx-radius)), 0, width)
	maxX := clampInt(int(math.Ceil(cx+radius)), 0, width)
	minY := clampInt(int(math.Floor(cy-radius)), 0, height)
	maxY := clampInt(int(math.Ceil(cy+radius)), 0, height)
	if maxX <= minX || maxY <= minY {
		return
	}
	layer := image.NewNRGBA(image.Rect(0, 0, maxX-minX, maxY-minY))
	peakAlpha := float64(peak.A) / 255.0
	for y := minY; y < maxY; y++ {
		for x := minX; x < maxX; x++ {
			dx := float64(x) + 0.5 - cx
			dy := float64(y) + 0.5 - cy
			t := math.Hypot(dx, dy) / radius
			if t >= 1 {
				continue
			}
			var factor float64
			if t <= 0.55 {
				factor = 1 - (1-0.35)*(t/0.55)
			} else {
				factor = 0.35 * (1 - (t-0.55)/0.45)
			}
			off := layer.PixOffset(x-minX, y-minY)
			layer.Pix[off+0] = peak.R
			layer.Pix[off+1] = peak.G
			layer.Pix[off+2] = peak.B
			layer.Pix[off+3] = uint8(math.Round(peakAlpha * factor * 255))
		}
	}
	draw.Draw(dst, image.Rect(minX, minY, maxX, maxY), layer, image.Point{}, draw.Over)
}

func minInt(a, b int) int {
	if a < b {
		return a
	}
	return b
}

// polygonPoint is a vertex in logical pixel coordinates for polygon filling and spinners.
type polygonPoint struct {
	X, Y float64
}

// pointInPolygon reports whether (px, py) is inside the polygon using the even-odd rule.
func pointInPolygon(px, py float64, pts []polygonPoint) bool {
	if len(pts) < 3 {
		return false
	}
	inside := false
	j := len(pts) - 1
	for i := 0; i < len(pts); i++ {
		xi, yi := pts[i].X, pts[i].Y
		xj, yj := pts[j].X, pts[j].Y
		if (yi > py) != (yj > py) {
			xCross := (xj-xi)*(py-yi)/(yj-yi) + xi
			if px < xCross {
				inside = !inside
			}
		}
		j = i
	}
	return inside
}

// paintPolygon fills a polygon with anti-aliased coverage using 4x4 supersampling and
// source-over blending. Used for decorative prism placeholders and spinner geometry.
func paintPolygon(dst *image.NRGBA, pts []polygonPoint, c color.NRGBA, alpha float64) {
	if dst == nil || len(pts) < 3 || alpha <= 0 || c.A == 0 {
		return
	}
	minX, maxX := pts[0].X, pts[0].X
	minY, maxY := pts[0].Y, pts[0].Y
	for _, p := range pts[1:] {
		minX = math.Min(minX, p.X)
		maxX = math.Max(maxX, p.X)
		minY = math.Min(minY, p.Y)
		maxY = math.Max(maxY, p.Y)
	}
	b := dst.Bounds()
	x0 := maxInt(b.Min.X, int(math.Floor(minX)))
	x1 := minInt(b.Max.X, int(math.Ceil(maxX)))
	y0 := maxInt(b.Min.Y, int(math.Floor(minY)))
	y1 := minInt(b.Max.Y, int(math.Ceil(maxY)))
	const samples = 4
	const total = float64(samples * samples)
	for y := y0; y < y1; y++ {
		for x := x0; x < x1; x++ {
			hits := 0
			for sy := 0; sy < samples; sy++ {
				py := float64(y) + (float64(sy)+0.5)/samples
				for sx := 0; sx < samples; sx++ {
					px := float64(x) + (float64(sx)+0.5)/samples
					if pointInPolygon(px, py, pts) {
						hits++
					}
				}
			}
			if hits > 0 {
				blendPixelOver(dst, x, y, c, float64(hits)/total*alpha)
			}
		}
	}
}
