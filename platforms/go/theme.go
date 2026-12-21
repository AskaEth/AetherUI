// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import "image/color"

// Theme is the immutable appearance configuration: independent axes for theme mode,
// palette, density, surface mode, transparency profile, radius grade and accessibility flags.
type Theme struct {
	ThemeMode             ThemeMode
	PaletteName           PaletteName
	Density               Density
	SurfaceMode           SurfaceMode
	TransparencyLevel     TransparencyLevel
	RadiusMode            RadiusMode
	ContainerMode         ContainerMode
	ReducedTransparency   bool
	ReducedMotion         bool
	HighContrast          bool
	BackdropBlurAvailable bool
}

// DefaultTheme mirrors tokens.defaults. Backdrop blur is unavailable in the stdlib-only
// renderer unless a host opts in, so surfaces follow the opaque reduced fallback by default.
func DefaultTheme() *Theme {
	return &Theme{
		ThemeMode:         ThemeLight,
		PaletteName:       PaletteDefault,
		Density:           DensityComfortable,
		SurfaceMode:       SurfaceFrosted,
		TransparencyLevel: TransparencyMica,
		RadiusMode:        RadiusModeDefault,
		ContainerMode:     ContainerOff,
	}
}

func LightTheme() *Theme { return DefaultTheme() }

func DarkTheme() *Theme { return DefaultTheme().WithThemeMode(ThemeDark) }

// Clone returns a shallow copy so fluent updates never mutate shared themes.
func (t *Theme) Clone() *Theme {
	if t == nil {
		return DefaultTheme()
	}
	c := *t
	return &c
}

func (t *Theme) WithThemeMode(v ThemeMode) *Theme     { c := t.Clone(); c.ThemeMode = v; return c }
func (t *Theme) WithPaletteName(v PaletteName) *Theme { c := t.Clone(); c.PaletteName = v; return c }
func (t *Theme) WithDensity(v Density) *Theme         { c := t.Clone(); c.Density = v; return c }
func (t *Theme) WithSurfaceMode(v SurfaceMode) *Theme { c := t.Clone(); c.SurfaceMode = v; return c }
func (t *Theme) WithTransparencyLevel(v TransparencyLevel) *Theme {
	c := t.Clone()
	c.TransparencyLevel = v
	return c
}
func (t *Theme) WithRadiusMode(v RadiusMode) *Theme { c := t.Clone(); c.RadiusMode = v; return c }
func (t *Theme) WithContainerMode(v ContainerMode) *Theme {
	c := t.Clone()
	c.ContainerMode = v
	return c
}
func (t *Theme) WithReducedTransparency(v bool) *Theme {
	c := t.Clone()
	c.ReducedTransparency = v
	return c
}
func (t *Theme) WithReducedMotion(v bool) *Theme { c := t.Clone(); c.ReducedMotion = v; return c }
func (t *Theme) WithHighContrast(v bool) *Theme  { c := t.Clone(); c.HighContrast = v; return c }
func (t *Theme) WithBackdropBlurAvailable(v bool) *Theme {
	c := t.Clone()
	c.BackdropBlurAvailable = v
	return c
}

// Color resolves a semantic colour role for the current palette and theme mode.
func (t *Theme) Color(role ColorRole) color.NRGBA {
	if t == nil {
		t = DefaultTheme()
	}
	return PaletteColor(t.PaletteName, t.ThemeMode, role)
}

// Palette returns a resolver bound to the theme's palette and mode.
func (t *Theme) Palette() Palette {
	if t == nil {
		t = DefaultTheme()
	}
	return Palette{Name: t.PaletteName, Mode: t.ThemeMode}
}

// Palette is a bound palette/theme pair for convenient role lookup.
type Palette struct {
	Name PaletteName
	Mode ThemeMode
}

func (p Palette) Color(role ColorRole) color.NRGBA {
	return PaletteColor(p.Name, p.Mode, role)
}

// SurfaceOverride / RadiusOverride / TransparencyOverride helpers return a Theme copy with
// the given axis replaced; nil restores the inherited theme value.
func (t *Theme) WithSurfaceOverride(v *SurfaceMode) *Theme {
	c := t.Clone()
	if v != nil {
		c.SurfaceMode = *v
	}
	return c
}

func (t *Theme) WithTransparencyOverride(v *TransparencyLevel) *Theme {
	c := t.Clone()
	if v != nil {
		c.TransparencyLevel = *v
	}
	return c
}

func (t *Theme) WithRadiusOverride(v *RadiusMode) *Theme {
	c := t.Clone()
	if v != nil {
		c.RadiusMode = *v
	}
	return c
}

// WithContainerOverride returns a Theme copy with the container switch replaced.
func (t *Theme) WithContainerOverride(v *ContainerMode) *Theme {
	c := t.Clone()
	if v != nil {
		c.ContainerMode = *v
	}
	return c
}

// ResolveContainerMode resolves the effective container switch: a local override wins,
// otherwise the theme value applies, and a nil theme falls back to ContainerOff.
func ResolveContainerMode(theme *Theme, override *ContainerMode) ContainerMode {
	if override != nil {
		return *override
	}
	if theme == nil {
		return ContainerOff
	}
	return theme.ContainerMode
}
