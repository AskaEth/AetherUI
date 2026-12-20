// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"image/color"
	"math"
	"strings"
)

// Spinner metrics mirror the Web .ae-spinner rules and animation cycle references.
const (
	spinnerDefaultSize   = 24
	spinnerSmallSize     = 16
	spinnerLargeSize     = 32
	spinnerDefaultStroke = 3
	spinnerSmallStroke   = 2
	spinnerLargeStroke   = 4
	// Web animation cycle references (ms): ae-spin 900ms ring base, orbit 1.3s, prism 1.7s,
	// fold 1.25s and echo 1.6s.
	spinnerSpinCycleMs  = 900
	spinnerOrbitCycleMs = 1300
	spinnerPrismCycleMs = 1700
	spinnerFoldCycleMs  = 1250
	spinnerEchoCycleMs  = 1600
)

// SpinnerVariant selects the geometric loading indicator style.
type SpinnerVariant int

const (
	SpinnerOrbit SpinnerVariant = iota
	SpinnerPrism
	SpinnerFold
	SpinnerEcho
)

func (v SpinnerVariant) Key() string {
	switch v {
	case SpinnerPrism:
		return "prism"
	case SpinnerFold:
		return "fold"
	case SpinnerEcho:
		return "echo"
	default:
		return "orbit"
	}
}

func SpinnerVariantFromKey(key string) SpinnerVariant {
	switch strings.ToLower(strings.TrimSpace(key)) {
	case "prism":
		return SpinnerPrism
	case "fold":
		return SpinnerFold
	case "echo":
		return SpinnerEcho
	default:
		return SpinnerOrbit
	}
}

func spinnerStrokeForSize(size int) int {
	switch size {
	case spinnerSmallSize:
		return spinnerSmallStroke
	case spinnerLargeSize:
		return spinnerLargeStroke
	case spinnerDefaultSize:
		return spinnerDefaultStroke
	}
	stroke := int(math.Round(float64(size) / 8.0))
	if stroke < 1 {
		stroke = 1
	}
	if max := size / 2; max > 0 && stroke > max {
		stroke = max
	}
	return stroke
}

// AetherSpinner renders a geometric loading indicator in orbit, prism, fold or echo style.
// Angle (degrees, clockwise) and Progress (0..1 variant phase) are host-driven state fields.
// Under ReducedMotion the spinner keeps a static, recognisable silhouette independent of
// Angle and Progress. Local surface, transparency and radius overrides are inherited from
// Component (radius rounds the fold panels; transparency scales ink opacity).
type AetherSpinner struct {
	Component
	Variant     SpinnerVariant
	Size        int
	StrokeWidth int
	Angle       float64
	Progress    float64
	Rect        Rect
}

func NewSpinner(theme *Theme, variant SpinnerVariant) *AetherSpinner {
	return &AetherSpinner{
		Component:   NewComponent(theme),
		Variant:     variant,
		Size:        spinnerDefaultSize,
		StrokeWidth: spinnerDefaultStroke,
	}
}

func (s *AetherSpinner) SetSize(size int) {
	if size <= 0 {
		size = spinnerDefaultSize
	}
	s.Size = size
	s.StrokeWidth = spinnerStrokeForSize(size)
}

func (s *AetherSpinner) effectiveVariant() SpinnerVariant {
	if s.Variant < SpinnerOrbit || s.Variant > SpinnerEcho {
		return SpinnerOrbit
	}
	return s.Variant
}

func (s *AetherSpinner) effectiveSize() int {
	if s.Size <= 0 {
		return spinnerDefaultSize
	}
	return s.Size
}

func (s *AetherSpinner) effectiveStroke() float64 {
	size := s.effectiveSize()
	stroke := s.StrokeWidth
	if stroke <= 0 {
		stroke = spinnerStrokeForSize(size)
	}
	if stroke > size/2 && size/2 > 0 {
		stroke = size / 2
	}
	if stroke < 1 {
		stroke = 1
	}
	return float64(stroke)
}

func (s *AetherSpinner) PreferredSize() (int, int) {
	size := s.effectiveSize()
	return size, size
}

func (s *AetherSpinner) effectiveAngle() float64 {
	if s.theme().ReducedMotion {
		return 0
	}
	angle := math.Mod(s.Angle, 360)
	if angle < 0 {
		angle += 360
	}
	return angle
}

func (s *AetherSpinner) effectiveProgress() float64 {
	if s.theme().ReducedMotion {
		return 0
	}
	return clamp01(s.Progress)
}

func (s *AetherSpinner) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if s.Rect.W <= 0 || s.Rect.H <= 0 {
		size := s.effectiveSize()
		s.Rect.W, s.Rect.H = size, size
	}
	layer := image.NewNRGBA(image.Rect(0, 0, s.Rect.W, s.Rect.H))
	s.paint(layer)
	compositeLayer(dst, s.Rect, layer)
}

func (s *AetherSpinner) paint(layer *image.NRGBA) {
	size := float64(minInt(s.Rect.W, s.Rect.H))
	if size <= 0 {
		return
	}
	style := s.ResolveSurfaceStyle()
	palette := s.Palette()
	ink := palette.Color(ColorPrimary)
	inkAlpha := style.ActionOpacity
	cx := float64(s.Rect.W) / 2.0
	cy := float64(s.Rect.H) / 2.0
	stroke := s.effectiveStroke()
	if stroke > size/2 {
		stroke = size / 2
	}
	if stroke <= 0 {
		return
	}
	angle := s.effectiveAngle()
	progress := s.effectiveProgress()
	switch s.effectiveVariant() {
	case SpinnerPrism:
		paintSpinnerPrism(layer, cx, cy, size, angle, progress, ink, inkAlpha)
	case SpinnerFold:
		paintSpinnerFold(layer, cx, cy, size, angle, progress, ink, inkAlpha, s.EffectiveRadiusMode())
	case SpinnerEcho:
		paintSpinnerEcho(layer, cx, cy, size, stroke, angle, progress, ink, inkAlpha)
	default:
		paintSpinnerOrbit(layer, cx, cy, size, stroke, angle, progress, ink, inkAlpha)
	}
}

// paintRingArc draws an anti-aliased circular arc from startDeg spanning spanDeg clockwise
// (0 degrees points up).
func paintRingArc(dst *image.NRGBA, cx, cy, radius, thickness, startDeg, spanDeg float64, c color.NRGBA, alpha float64) {
	if dst == nil || radius <= 0 || thickness <= 0 || spanDeg <= 0 || alpha <= 0 {
		return
	}
	if spanDeg >= 360 {
		paintRing(dst, cx, cy, radius, thickness, c, alpha)
		return
	}
	norm := func(a float64) float64 {
		m := math.Mod(a, 360)
		if m < 0 {
			m += 360
		}
		return m
	}
	start := norm(startDeg)
	span := math.Min(spanDeg, 360)
	half := thickness / 2
	b := dst.Bounds()
	minX := maxInt(b.Min.X, int(math.Floor(cx-radius-half-1)))
	maxX := minInt(b.Max.X, int(math.Ceil(cx+radius+half+1)))
	minY := maxInt(b.Min.Y, int(math.Floor(cy-radius-half-1)))
	maxY := minInt(b.Max.Y, int(math.Ceil(cy+radius+half+1)))
	for y := minY; y < maxY; y++ {
		py := float64(y) + 0.5
		for x := minX; x < maxX; x++ {
			px := float64(x) + 0.5
			dx := px - cx
			dy := py - cy
			radial := math.Abs(math.Hypot(dx, dy) - radius)
			covR := clamp01(half + 0.5 - radial)
			if covR <= 0 {
				continue
			}
			ang := norm(math.Atan2(dx, -dy) * 180 / math.Pi)
			rel := norm(ang - start)
			covA := 1.0
			if rel > span {
				dAng := math.Min(rel-span, 360-rel)
				arcLen := dAng * math.Pi / 180 * math.Max(radius, 0.001)
				if arcLen >= 1 {
					continue
				}
				covA = clamp01(1 - arcLen)
			}
			blendPixelOver(dst, x, y, c, covR*covA*alpha)
		}
	}
}

func paintSpinnerOrbit(dst *image.NRGBA, cx, cy, size, stroke, angle, progress float64, ink color.NRGBA, inkAlpha float64) {
	radius := size/2 - stroke/2
	if radius <= 0 {
		return
	}
	paintRing(dst, cx, cy, radius, stroke, ink, 0.24*inkAlpha)
	span := 40 + 100*progress
	paintRingArc(dst, cx, cy, radius, stroke, angle-span, span, ink, inkAlpha)
	theta := angle * math.Pi / 180
	dotX := cx + radius*math.Sin(theta)
	dotY := cy - radius*math.Cos(theta)
	paintCircle(dst, dotX, dotY, math.Max(1, stroke*0.9), ink, inkAlpha)
	paintCircle(dst, cx, cy, size*0.14, ink, 0.55*inkAlpha)
}

func paintSpinnerPrism(dst *image.NRGBA, cx, cy, size, angle, progress float64, ink color.NRGBA, inkAlpha float64) {
	scale := 1 - 0.16*math.Sin(math.Pi*progress)
	if scale < 0.1 {
		scale = 0.1
	}
	verts := []polygonPoint{
		{0, -0.5 * size},
		{0.43 * size, -0.25 * size},
		{0.43 * size, 0.25 * size},
		{0, 0.5 * size},
		{-0.43 * size, 0.25 * size},
		{-0.43 * size, -0.25 * size},
	}
	theta := angle * math.Pi / 180
	cosT, sinT := math.Cos(theta), math.Sin(theta)
	factors := [3]float64{1, 0.55, 0.28}
	const samples = 4
	const total = float64(samples * samples)
	half := 0.5*size*scale + 1
	b := dst.Bounds()
	minX := maxInt(b.Min.X, int(math.Floor(cx-half)))
	maxX := minInt(b.Max.X, int(math.Ceil(cx+half)))
	minY := maxInt(b.Min.Y, int(math.Floor(cy-half)))
	maxY := minInt(b.Max.Y, int(math.Ceil(cy+half)))
	for y := minY; y < maxY; y++ {
		for x := minX; x < maxX; x++ {
			counts := [3]int{}
			for sy := 0; sy < samples; sy++ {
				py := float64(y) + (float64(sy)+0.5)/samples - cy
				for sx := 0; sx < samples; sx++ {
					px := float64(x) + (float64(sx)+0.5)/samples - cx
					lx := (px*cosT + py*sinT) / scale
					ly := (-px*sinT + py*cosT) / scale
					if !pointInPolygon(lx, ly, verts) {
						continue
					}
					deg := math.Atan2(lx, -ly) * 180 / math.Pi
					if deg < 0 {
						deg += 360
					}
					shifted := math.Mod(deg-30+360, 360)
					sector := int(shifted/60) % 6
					counts[sector%3]++
				}
			}
			for cat, count := range counts {
				if count > 0 {
					blendPixelOver(dst, x, y, ink, float64(count)/total*factors[cat]*inkAlpha)
				}
			}
		}
	}
}

func roundedRectPoints(x0, y0, x1, y1, rTL, rTR, rBR, rBL float64, steps int) []polygonPoint {
	if steps < 1 {
		steps = 1
	}
	pts := make([]polygonPoint, 0, 4*(steps+1))
	addCorner := func(cx, cy, r, startDeg float64) {
		if r <= 0 {
			pts = append(pts, polygonPoint{cx, cy})
			return
		}
		for i := 0; i <= steps; i++ {
			t := float64(i) / float64(steps)
			deg := (startDeg + 90*t) * math.Pi / 180
			pts = append(pts, polygonPoint{cx + r*math.Cos(deg), cy + r*math.Sin(deg)})
		}
	}
	addCorner(x0+rTL, y0+rTL, rTL, 180)
	addCorner(x1-rTR, y0+rTR, rTR, 270)
	addCorner(x1-rBR, y1-rBR, rBR, 0)
	addCorner(x0+rBL, y1-rBL, rBL, 90)
	return pts
}

func paintSpinnerFold(dst *image.NRGBA, cx, cy, size, angle, progress float64, ink color.NRGBA, inkAlpha float64, radiusMode RadiusMode) {
	fold := math.Sin(math.Pi * progress)
	panelOpacity := 1 - 0.5*fold
	proj := math.Abs(math.Cos(150 * math.Pi / 180 * fold))
	if proj < 0.08 {
		proj = 0.08
	}
	halfW := size * 0.5 * proj
	r := size * 0.12
	switch radiusMode {
	case RadiusModeSubtle:
		r *= float64(RadiusSubtleMicro) / float64(RadiusSM)
	case RadiusModeNone:
		r = 0
	}
	r = math.Min(r, math.Min(halfW, size)*0.5)
	top := cy - size/2
	bottom := cy + size/2
	left := roundedRectPoints(cx-halfW, top, cx, bottom, r, 0, 0, r, 6)
	right := roundedRectPoints(cx, top, cx+halfW, bottom, 0, r, r, 0, 6)
	theta := angle * math.Pi / 180
	cosT, sinT := math.Cos(theta), math.Sin(theta)
	rotatePolygon := func(pts []polygonPoint) []polygonPoint {
		out := make([]polygonPoint, len(pts))
		for i, p := range pts {
			dx := p.X - cx
			dy := p.Y - cy
			out[i] = polygonPoint{cx + dx*cosT - dy*sinT, cy + dx*sinT + dy*cosT}
		}
		return out
	}
	paintPanel := func(rotated []polygonPoint, x0, x1 float64) {
		minX, maxX := rotated[0].X, rotated[0].X
		minY, maxY := rotated[0].Y, rotated[0].Y
		for _, p := range rotated[1:] {
			minX = math.Min(minX, p.X)
			maxX = math.Max(maxX, p.X)
			minY = math.Min(minY, p.Y)
			maxY = math.Max(maxY, p.Y)
		}
		b := dst.Bounds()
		ix0 := maxInt(b.Min.X, int(math.Floor(minX)))
		ix1 := minInt(b.Max.X, int(math.Ceil(maxX)))
		iy0 := maxInt(b.Min.Y, int(math.Floor(minY)))
		iy1 := minInt(b.Max.Y, int(math.Ceil(maxY)))
		panelW := x1 - x0
		panelH := bottom - top
		denom := panelW + panelH
		if denom <= 0 {
			return
		}
		const samples = 4
		const total = float64(samples * samples)
		for y := iy0; y < iy1; y++ {
			for x := ix0; x < ix1; x++ {
				sumAlpha := 0.0
				for sy := 0; sy < samples; sy++ {
					py := float64(y) + (float64(sy)+0.5)/samples
					for sx := 0; sx < samples; sx++ {
						px := float64(x) + (float64(sx)+0.5)/samples
						if !pointInPolygon(px, py, rotated) {
							continue
						}
						dx := px - cx
						dy := py - cy
						lx := cx + dx*cosT + dy*sinT
						ly := cy - dx*sinT + dy*cosT
						t := ((lx - x0) + (ly - top)) / denom
						if t < 0 {
							t = 0
						} else if t > 1 {
							t = 1
						}
						alpha := 1.0 + (0.32-1.0)*t
						sumAlpha += alpha * inkAlpha * panelOpacity
					}
				}
				if sumAlpha > 0 {
					blendPixelOver(dst, x, y, ink, sumAlpha/total)
				}
			}
		}
	}
	paintPanel(rotatePolygon(left), cx-halfW, cx)
	paintPanel(rotatePolygon(right), cx, cx+halfW)
}

func paintSpinnerEcho(dst *image.NRGBA, cx, cy, size, stroke, angle, progress float64, ink color.NRGBA, inkAlpha float64) {
	outer := size/2 - stroke/2
	if outer <= 0 {
		return
	}
	pulse := math.Sin(math.Pi * progress)
	coreScale := 0.86 + 0.14*pulse
	coreOpacity := 0.9 - 0.4*pulse
	paintRingArc(dst, cx, cy, outer*coreScale, stroke*coreScale, angle, 300, ink, coreOpacity*inkAlpha)
	for i := 0; i < 2; i++ {
		phase := math.Mod(progress+0.5*float64(i), 1)
		if phase < 0 {
			phase += 1
		}
		if phase >= 0.7 {
			continue
		}
		t := phase / 0.7
		scale := 0.32 + 0.68*t
		opacity := 0.9 * (1 - t)
		paintRing(dst, cx, cy, outer*scale, stroke*scale, ink, opacity*inkAlpha)
	}
}
