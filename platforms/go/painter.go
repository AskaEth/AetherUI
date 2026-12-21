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

// PaintFocusShadow is retained for API compatibility.
//
// Deprecated: Aether focus indicators use PaintFocusRing and draw no focus shadow.
func PaintFocusShadow(dst *image.NRGBA, rect Rect, radius float64, accent color.NRGBA) {
	r := Rect{rect.X + 2, rect.Y + 3, rect.W, rect.H}
	drawMaskedUniform(dst, r, WithAlpha(accent, 0.55), RoundedMask(r.W, r.H, radius))
}

// Aether focus highlight metrics. The focus indicator is a 2 px L along the lower half of
// the bottom-left edge (half of each edge, meeting at the rounded corner and fading toward
// the edge midpoints), with no four-sided ring, outline or glow. Unfilled controls use
// primary/danger; filled controls use a light highlight on dark fills and a 55% dark
// highlight on light fills. High contrast keeps a clear solid outline (3 px offset 3 px,
// matching the Web high-contrast focus outline).
const (
	focusHighlightWidth     = 2.0
	focusHighlightAlpha     = 0.92
	focusFillDarkAlpha      = 0.55
	focusFillDarkThreshold  = 0.5
	focusHighContrastOffset = 3.0
	focusHighContrastWidth  = 3.0
)

var (
	focusHighlightLight = color.NRGBA{R: 0xff, G: 0xff, B: 0xff, A: 0xff}
	focusHighlightDark  = color.NRGBA{R: 0x00, G: 0x00, B: 0x00, A: 0xff}
)

// focusHighlightForFill picks the contrast-adaptive focus highlight colour and opacity for a
// filled control: dark fills use the fill's light on-colour, light fills use its dark
// on-colour at reduced opacity. The choice depends only on the fill luminance, matching in
// light and dark themes; a white/black fallback applies when the on-colour does not oppose.
func focusHighlightForFill(fill, onFill color.NRGBA) (color.NRGBA, float64) {
	onLuminance := RelativeLuminance(onFill)
	if RelativeLuminance(fill) < focusFillDarkThreshold {
		if onLuminance > focusFillDarkThreshold {
			return color.NRGBA{R: onFill.R, G: onFill.G, B: onFill.B, A: 0xff}, focusHighlightAlpha
		}
		return focusHighlightLight, focusHighlightAlpha
	}
	if onLuminance < focusFillDarkThreshold {
		return color.NRGBA{R: onFill.R, G: onFill.G, B: onFill.B, A: 0xff}, focusFillDarkAlpha
	}
	return focusHighlightDark, focusFillDarkAlpha
}

// focusBandCoverage returns the anti-aliased coverage of a band between distances a and b
// from the shape edge. Positive distances are outside the surface.
func focusBandCoverage(d, a, b float64) float64 {
	if d <= a-0.5 || d >= b+0.5 {
		return 0
	}
	return clamp01(math.Min(d-a+0.5, b-d+0.5))
}

// focusHighlightFade returns the bottom-left L highlight intensity (0..1) for a point in
// local shape coordinates and whether the point belongs to the L region. It is brightest
// at the bottom-left rounded corner and fades to zero at the left-edge and bottom-edge
// midpoints. Points outside the lower-left L return (0, false).
func focusHighlightFade(px, py, w, h, r float64) (float64, bool) {
	arcLen := math.Pi * r / 2.0
	leftLeg := math.Max(0, h/2.0-r)
	bottomLeg := math.Max(0, w/2.0-r)
	var s float64
	switch {
	case px <= r && py >= h-r:
		// Bottom-left rounded corner: parameterise from left tangent to bottom tangent.
		dx := r - px
		dy := py - (h - r)
		if dx < 0 {
			dx = 0
		}
		if dy < 0 {
			dy = 0
		}
		q := math.Atan2(dy, dx) / (math.Pi / 2.0)
		s = (q - 0.5) * arcLen
	case px <= r && py < h-r:
		if py < h/2.0 {
			return 0, false
		}
		sd := (h - r) - py
		s = -(arcLen/2.0 + sd)
	case py >= h-r && px > r:
		if px > w/2.0 {
			return 0, false
		}
		sd := px - r
		s = arcLen/2.0 + sd
	default:
		return 0, false
	}
	var length float64
	if s <= 0 {
		length = arcLen/2.0 + leftLeg
		s = -s
	} else {
		length = arcLen/2.0 + bottomLeg
	}
	if length <= 0 {
		return 0, false
	}
	return clamp01(1 - s/length), true
}

// PaintFocusRing draws the Aether focus indicator: a crisp 2 px L highlight along the lower
// half of the bottom-left edges, meeting at the rounded corner and fading toward the edge
// midpoints. It follows the component radius, has no dashes, no full ring and no glow.
// ReducedTransparency renders the L solid at full opacity; HighContrast renders a clear
// 3 px solid outline; ReducedMotion keeps the same static highlight.
func PaintFocusRing(dst *image.NRGBA, rect Rect, radius float64, focusColor color.NRGBA, theme *Theme) {
	paintFocusRing(dst, rect, radius, focusColor, focusHighlightAlpha, theme)
}

// paintFocusRingOnFill draws the contrast-adaptive focus L highlight for a filled control.
func paintFocusRingOnFill(dst *image.NRGBA, rect Rect, radius float64, fill, onFill color.NRGBA, theme *Theme) {
	focusColor, focusAlpha := focusHighlightForFill(fill, onFill)
	paintFocusRing(dst, rect, radius, focusColor, focusAlpha, theme)
}

func paintFocusRing(dst *image.NRGBA, rect Rect, radius float64, focusColor color.NRGBA, baseAlpha float64, theme *Theme) {
	if dst == nil || rect.W <= 0 || rect.H <= 0 {
		return
	}
	if theme == nil {
		theme = DefaultTheme()
	}
	highContrast := theme.HighContrast
	reducedTransparency := theme.ReducedTransparency
	ringColor := focusColor
	ringAlpha := baseAlpha
	extent := focusHighlightWidth
	if highContrast {
		ringColor = theme.Color(ColorText)
		ringAlpha = 1.0
		extent = focusHighContrastOffset + focusHighContrastWidth
	} else if reducedTransparency {
		ringAlpha = 1.0
	}
	pad := int(math.Ceil(extent))
	if pad < 1 {
		pad = 1
	}
	outer := Rect{rect.X - pad, rect.Y - pad, rect.W + pad*2, rect.H + pad*2}
	if outer.W <= 0 || outer.H <= 0 {
		return
	}
	mask := image.NewAlpha(image.Rect(0, 0, outer.W, outer.H))
	w := float64(rect.W)
	h := float64(rect.H)
	r := math.Max(0, radius)
	if r > math.Min(w, h)/2.0 {
		r = math.Min(w, h) / 2.0
	}
	hw := w / 2.0
	hh := h / 2.0
	for y := 0; y < outer.H; y++ {
		py := float64(y) + 0.5 - float64(pad)
		for x := 0; x < outer.W; x++ {
			px := float64(x) + 0.5 - float64(pad)
			qx := math.Abs(px-hw) - (hw - r)
			qy := math.Abs(py-hh) - (hh - r)
			d := math.Hypot(math.Max(qx, 0), math.Max(qy, 0)) + math.Min(math.Max(qx, qy), 0) - r
			var cov float64
			if highContrast {
				cov = focusBandCoverage(d, focusHighContrastOffset, focusHighContrastOffset+focusHighContrastWidth)
			} else {
				cov = focusBandCoverage(d, 0, focusHighlightWidth)
				if cov > 0 {
					fade, inL := focusHighlightFade(px, py, w, h, r)
					if !inL {
						cov = 0
					} else if !reducedTransparency {
						cov *= fade
					}
				}
			}
			if cov <= 0 {
				continue
			}
			mask.SetAlpha(x, y, color.Alpha{A: uint8(math.Round(clamp01(cov) * 255))})
		}
	}
	drawMaskedUniform(dst, outer, WithAlpha(ringColor, ringAlpha), mask)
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
