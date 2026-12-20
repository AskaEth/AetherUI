// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"math"
	"strings"
)

// Skeleton metrics mirror the Web .ae-skeleton rules and tokens.spacing values.
const (
	// tokens.spacing[6] × 4 (192px): default preferred text skeleton width.
	skeletonTextWidth = 192 // tokens.spacing[6] * 4
	// Web .ae-skeleton-text var(--ae-skeleton-height, .85em) with the 12px base fallback.
	skeletonTextHeight = 12
	// tokens.spacing[6] × 5 (240px): default preferred block skeleton width.
	skeletonBlockWidth = 240 // tokens.spacing[6] * 5
	// Web .ae-skeleton-block 120px height.
	skeletonBlockHeight = 120
	// Web .ae-skeleton-circle 40px size.
	skeletonCircleSize = 40
	// Web ae-skeleton-shimmer 1.6s cycle reference.
	skeletonShimmerDurationMs = 1600
	// Web shimmer highlight: color-mix(in srgb, text 9%, transparent).
	skeletonShimmerPeakAlpha = 0.09
)

// SkeletonKind selects the skeleton placeholder shape.
type SkeletonKind int

const (
	SkeletonText SkeletonKind = iota
	SkeletonBlock
	SkeletonCircle
)

func (k SkeletonKind) Key() string {
	switch k {
	case SkeletonBlock:
		return "block"
	case SkeletonCircle:
		return "circle"
	default:
		return "text"
	}
}

func SkeletonKindFromKey(key string) SkeletonKind {
	switch strings.ToLower(strings.TrimSpace(key)) {
	case "block":
		return SkeletonBlock
	case "circle":
		return SkeletonCircle
	default:
		return SkeletonText
	}
}

// AetherSkeleton renders a loading placeholder in text, block or circle form with a flat
// soft fill and a host-driven shimmer sweep (ShimmerProgress 0..1). Under ReducedMotion the
// shimmer is omitted and a static flat placeholder remains. Local surface, transparency and
// radius overrides are inherited from Component; no solid border is drawn.
type AetherSkeleton struct {
	Component
	Kind            SkeletonKind
	Width           int
	Height          int
	ShimmerProgress float64
	Rect            Rect
}

func NewSkeleton(theme *Theme, kind SkeletonKind) *AetherSkeleton {
	return &AetherSkeleton{Component: NewComponent(theme), Kind: kind}
}

func (s *AetherSkeleton) SetShimmerProgress(progress float64) {
	s.ShimmerProgress = clamp01(progress)
}

func (s *AetherSkeleton) effectiveKind() SkeletonKind {
	if s.Kind < SkeletonText || s.Kind > SkeletonCircle {
		return SkeletonText
	}
	return s.Kind
}

func (s *AetherSkeleton) PreferredSize() (int, int) {
	kind := s.effectiveKind()
	var w, h int
	switch kind {
	case SkeletonBlock:
		w, h = skeletonBlockWidth, skeletonBlockHeight
	case SkeletonCircle:
		if s.Width > 0 && s.Height <= 0 {
			return s.Width, s.Width
		}
		if s.Height > 0 && s.Width <= 0 {
			return s.Height, s.Height
		}
		w, h = skeletonCircleSize, skeletonCircleSize
	default:
		w, h = skeletonTextWidth, skeletonTextHeight
	}
	if s.Width > 0 {
		w = s.Width
	}
	if s.Height > 0 {
		h = s.Height
	}
	if w < 1 {
		w = 1
	}
	if h < 1 {
		h = 1
	}
	return w, h
}

func skeletonRadius(kind SkeletonKind, mode RadiusMode, width, height int) float64 {
	if kind == SkeletonCircle {
		return float64(minInt(width, height)) / 2.0
	}
	if kind == SkeletonBlock {
		switch mode {
		case RadiusModeSubtle:
			return float64(RadiusSubtlePanel)
		case RadiusModeNone:
			return 0
		default:
			return float64(RadiusLG)
		}
	}
	switch mode {
	case RadiusModeSubtle:
		return float64(RadiusSubtleControl)
	case RadiusModeNone:
		return 0
	default:
		return float64(RadiusSM)
	}
}

func (s *AetherSkeleton) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if s.Rect.W <= 0 || s.Rect.H <= 0 {
		w, h := s.PreferredSize()
		s.Rect.W, s.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, s.Rect.W, s.Rect.H))
	s.paint(layer)
	compositeLayer(dst, s.Rect, layer)
}

func (s *AetherSkeleton) paint(layer *image.NRGBA) {
	width, height := s.Rect.W, s.Rect.H
	if width <= 0 || height <= 0 {
		return
	}
	style := s.ResolveSurfaceStyle()
	palette := s.Palette()
	kind := s.effectiveKind()
	radius := skeletonRadius(kind, s.EffectiveRadiusMode(), width, height)
	mask := RoundedMask(width, height, radius)
	base := palette.Color(ColorSoft)
	drawMaskedUniform(layer, Rect{0, 0, width, height}, WithAlpha(base, style.SoftOpacity), mask)
	if s.theme().ReducedMotion {
		return
	}
	progress := clamp01(s.ShimmerProgress)
	bandHalf := float64(width) * 0.3
	if bandHalf <= 0 {
		return
	}
	slantMargin := 0.09 * float64(height)
	travel := float64(width) + bandHalf*2 + slantMargin*2
	center := progress*travel - bandHalf - slantMargin
	ink := palette.Color(ColorText)
	for y := 0; y < height; y++ {
		for x := 0; x < width; x++ {
			maskAlpha := int(mask.AlphaAt(x, y).A)
			if maskAlpha == 0 {
				continue
			}
			slant := (float64(x) + 0.5) + 0.18*(float64(y)+0.5-float64(height)/2.0) - center
			dist := math.Abs(slant)
			if dist >= bandHalf {
				continue
			}
			coverage := 1.0 - dist/bandHalf
			blendPixelOver(layer, x, y, ink,
				skeletonShimmerPeakAlpha*coverage*float64(maskAlpha)/255.0)
		}
	}
}
