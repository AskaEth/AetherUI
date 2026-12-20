// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

// SurfaceStyle holds resolved surface values after composing surface mode, transparency
// level and accessibility fallbacks. Opacities are in 0..1; BlurRadius is a logical reference.
type SurfaceStyle struct {
	SurfaceMode       SurfaceMode
	TransparencyLevel TransparencyLevel
	Translucent       bool
	FillOpacity       float64
	ActionOpacity     float64
	StatusOpacity     float64
	SoftOpacity       float64
	TrackOpacity      float64
	HoverOpacity      float64
	WashStartOpacity  float64
	WashMiddleOpacity float64
	WashEndOpacity    float64
	BlurRadius        int
}

// PressedOverlayOpacity is the overlay strength used when a secondary control is pressed.
func (s SurfaceStyle) PressedOverlayOpacity() float64 {
	return minF(0.2, s.HoverOpacity*2.0)
}

// SurfaceResolver composes the independent surface-mode and transparency axes with
// accessibility fallbacks, matching platforms/jvm's SurfaceResolver rules.
type SurfaceResolver struct{}

// Resolve computes the effective surface style. surfaceOverride and transparencyOverride are
// optional local overrides that win over the theme when non-empty (pass a pointer).
func ResolveSurface(theme *Theme, surfaceOverride *SurfaceMode, transparencyOverride *TransparencyLevel) SurfaceStyle {
	if theme == nil {
		theme = DefaultTheme()
	}
	mode := theme.SurfaceMode
	if surfaceOverride != nil {
		mode = *surfaceOverride
	}
	level := theme.TransparencyLevel
	if transparencyOverride != nil {
		level = *transparencyOverride
	}
	themeMode := theme.ThemeMode

	translucent := theme.BackdropBlurAvailable &&
		!theme.ReducedTransparency &&
		!level.IsReduced() &&
		mode != SurfaceSolid

	fill := ReducedFillOpacity
	if translucent {
		fill = mode.Opacity(themeMode)
	}
	action, status, soft, track := 1.0, 1.0, 1.0, 1.0
	blur := ReducedBlur
	if translucent {
		action = minF(1.0, maxF(mode.ActionControlOpacity(), level.ActionOpacity(themeMode)))
		status = minF(1.0, maxF(mode.StatusControlOpacity(), level.StatusOpacity(themeMode)))
		soft = level.SoftOpacity(themeMode)
		track = level.TrackOpacity(themeMode)
		blur = mode.BlurRadius()
	}
	hover := mode.HoverOverlayOpacity(themeMode)

	washLevel := level
	if washLevel.IsReduced() {
		washLevel = TransparencyMica
	}
	return SurfaceStyle{
		SurfaceMode:       mode,
		TransparencyLevel: level,
		Translucent:       translucent,
		FillOpacity:       fill,
		ActionOpacity:     action,
		StatusOpacity:     status,
		SoftOpacity:       soft,
		TrackOpacity:      track,
		HoverOpacity:      hover,
		WashStartOpacity:  washLevel.WashStartOpacity(),
		WashMiddleOpacity: washLevel.WashMiddleOpacity(),
		WashEndOpacity:    washLevel.WashEndOpacity(),
		BlurRadius:        blur,
	}
}

func minF(a, b float64) float64 {
	if a < b {
		return a
	}
	return b
}

func maxF(a, b float64) float64 {
	if a > b {
		return a
	}
	return b
}
