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

// Component is the base for Aether components. It holds the theme plus optional local
// overrides for surface mode, transparency level and radius grade. Local overrides always
// win over the theme; a nil override restores following the theme.
type Component struct {
	Theme                *Theme
	SurfaceOverride      *SurfaceMode
	TransparencyOverride *TransparencyLevel
	RadiusOverride       *RadiusMode
	ContainerOverride    *ContainerMode
}

func NewComponent(theme *Theme) Component {
	if theme == nil {
		theme = DefaultTheme()
	}
	return Component{Theme: theme}
}

func (c *Component) theme() *Theme {
	if c.Theme == nil {
		c.Theme = DefaultTheme()
	}
	return c.Theme
}

func (c *Component) SetTheme(t *Theme) {
	if t == nil {
		t = DefaultTheme()
	}
	c.Theme = t
}

func (c *Component) SetSurfaceModeOverride(mode *SurfaceMode) { c.SurfaceOverride = mode }
func (c *Component) SetTransparencyOverride(level *TransparencyLevel) {
	c.TransparencyOverride = level
}
func (c *Component) SetRadiusModeOverride(mode *RadiusMode) { c.RadiusOverride = mode }
func (c *Component) SetContainerModeOverride(mode *ContainerMode) {
	c.ContainerOverride = mode
}

func (c *Component) EffectiveSurfaceMode() SurfaceMode {
	if c.SurfaceOverride != nil {
		return *c.SurfaceOverride
	}
	return c.theme().SurfaceMode
}

func (c *Component) EffectiveTransparency() TransparencyLevel {
	if c.TransparencyOverride != nil {
		return *c.TransparencyOverride
	}
	return c.theme().TransparencyLevel
}

func (c *Component) EffectiveRadiusMode() RadiusMode {
	if c.RadiusOverride != nil {
		return *c.RadiusOverride
	}
	return c.theme().RadiusMode
}

func (c *Component) EffectiveContainerMode() ContainerMode {
	return ResolveContainerMode(c.theme(), c.ContainerOverride)
}

// ResolveSurfaceStyle resolves the surface style with local overrides applied.
func (c *Component) ResolveSurfaceStyle() SurfaceStyle {
	return ResolveSurface(c.theme(), c.SurfaceOverride, c.TransparencyOverride)
}

// EffectiveRadius resolves the radius bucket with local override priority.
func (c *Component) EffectiveRadius(shape RadiusShape) int {
	return shape.Radius(c.EffectiveRadiusMode())
}

func (c *Component) Palette() Palette {
	return c.theme().Palette()
}

func (c *Component) Color(role ColorRole) color.NRGBA {
	return c.theme().Color(role)
}

func compositeLayer(dst *image.NRGBA, rect Rect, layer *image.NRGBA) {
	if dst == nil || layer == nil || rect.W <= 0 || rect.H <= 0 {
		return
	}
	draw.Draw(dst, rect.Bounds(), layer, image.Point{}, draw.Over)
}

func compositeLayerAlpha(dst *image.NRGBA, rect Rect, layer *image.NRGBA, alpha float64) {
	if dst == nil || layer == nil || rect.W <= 0 || rect.H <= 0 {
		return
	}
	mask := image.NewUniform(color.Alpha{A: uint8(math.Round(clamp01(alpha) * 255))})
	draw.DrawMask(dst, rect.Bounds(), layer, image.Point{}, mask, image.Point{}, draw.Over)
}

func scaleRectAroundCenter(r Rect, scale float64) Rect {
	if scale == 1 {
		return r
	}
	w := int(math.Round(float64(r.W) * scale))
	h := int(math.Round(float64(r.H) * scale))
	return Rect{
		X: r.X + (r.W-w)/2,
		Y: r.Y + (r.H-h)/2,
		W: w,
		H: h,
	}
}

// GlassCard is a frosted glass card/panel: ambient wash, top-left highlight, outward soft
// shadow, no solid border and no inner shadow. Supports tint roles, elevated shadow and
// automatic nested-layer differentiation up to depth 3.
type GlassCard struct {
	Component
	Tint         ColorRole
	Pair         ColorRole
	Elevated     bool
	NestingDepth int
	Rect         Rect
}

func NewGlassCard(theme *Theme) *GlassCard {
	return &GlassCard{
		Component: NewComponent(theme),
		Tint:      ColorMist,
		Pair:      TintPair(ColorMist),
	}
}

func (g *GlassCard) SetTint(tint ColorRole) {
	g.Tint = tint
	g.Pair = TintPair(tint)
}

func (g *GlassCard) SetTintPair(tint, pair ColorRole) {
	g.Tint = tint
	g.Pair = pair
}

func (g *GlassCard) SetNestingDepth(depth int) {
	if depth < 0 {
		depth = 0
	}
	if depth > NestedMaxDepth {
		depth = NestedMaxDepth
	}
	g.NestingDepth = depth
}

// ContentPadding returns the density padding plus the reserved shadow chrome.
func (g *GlassCard) ContentPadding() int {
	return g.theme().Density.CardPadding() + CardChrome
}

func (g *GlassCard) PreferredSize() (int, int) {
	pad := g.theme().Density.CardPadding()
	return 200 + pad*2 + 2*CardChrome, 96 + pad*2 + 2*CardChrome
}

func (g *GlassCard) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if g.Rect.W <= 0 || g.Rect.H <= 0 {
		w, h := g.PreferredSize()
		g.Rect.W, g.Rect.H = w, h
	}
	if g.EffectiveContainerMode() == ContainerOff {
		return
	}
	layer := image.NewNRGBA(image.Rect(0, 0, g.Rect.W, g.Rect.H))
	style := g.ResolveSurfaceStyle()
	palette := g.Palette()
	theme := g.theme()
	radius := float64(g.EffectiveRadius(ShapePanel))
	shape := (Rect{0, 0, g.Rect.W, g.Rect.H}).Inset(CardChrome)
	if shape.W <= 0 || shape.H <= 0 {
		return
	}

	shadows := Shadows(theme.ThemeMode)
	if g.Elevated {
		shadows = ShadowsFloat(theme.ThemeMode)
	}
	PaintShadows(layer, shape, radius, shadows)

	base := palette.Color(ColorSurface)
	fill := style.FillOpacity
	if g.NestingDepth > 0 && g.SurfaceOverride == nil {
		base = Mix(base, palette.Color(NestedTint(g.NestingDepth)), NestedMix(g.NestingDepth))
		fill = math.Min(1, fill+style.SurfaceMode.LayerOpacityStep()*float64(g.NestingDepth))
	}
	tint := ColorMist
	if g.Tint >= 0 && g.Tint < ColorRoleCount {
		tint = g.Tint
	}
	pair := g.Pair
	if pair < 0 || pair >= ColorRoleCount {
		pair = TintPair(tint)
	}
	PaintGlassSurface(layer, shape, radius, theme, style, base,
		palette.Color(tint), palette.Color(pair), fill, true)
	compositeLayer(dst, g.Rect, layer)
}

// ButtonVariant selects the semantic button fill.
type ButtonVariant int

const (
	ButtonPrimary ButtonVariant = iota
	ButtonSecondary
	ButtonDanger
)

const disabledAlpha = 0.55

// AetherButton is a native-painted button with primary/secondary/danger variants and
// hover, pressed, focused and disabled states.
type AetherButton struct {
	Component
	Text          string
	Variant       ButtonVariant
	Hovered       bool
	Pressed       bool
	Disabled      bool
	ShowFocusRing bool
	PressScale    float64
	Rect          Rect
}

func NewButton(theme *Theme, text string, variant ButtonVariant) *AetherButton {
	return &AetherButton{
		Component:  NewComponent(theme),
		Text:       text,
		Variant:    variant,
		PressScale: 1.0,
	}
}

func (b *AetherButton) effectivePressScale() float64 {
	if b.PressScale <= 0 {
		return 1.0
	}
	return b.PressScale
}

func (b *AetherButton) focusRingVisible() bool {
	return b.ShowFocusRing
}

func (b *AetherButton) Press() {
	if b.Disabled {
		return
	}
	b.Pressed = true
	b.PressScale = MotionPressScaleFor(b.theme().ReducedMotion)
}

func (b *AetherButton) Release() {
	b.Pressed = false
	b.PressScale = 1.0
}

func (b *AetherButton) PreferredSize() (int, int) {
	w, h := MeasureText(b.Text, RoleControl.Size())
	width := w + 32 + ControlChrome*2
	if width < 72+ControlChrome*2 {
		width = 72 + ControlChrome*2
	}
	height := b.theme().Density.ControlHeight() + ControlChrome*2
	if h+8 > b.theme().Density.ControlHeight() {
		height = h + 8 + ControlChrome*2
	}
	return width, height
}

func (b *AetherButton) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if b.Rect.W <= 0 || b.Rect.H <= 0 {
		w, h := b.PreferredSize()
		b.Rect.W, b.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, b.Rect.W, b.Rect.H))
	b.paintContent(layer)
	if b.Disabled {
		compositeLayerAlpha(dst, b.Rect, layer, disabledAlpha)
	} else {
		compositeLayer(dst, b.Rect, layer)
	}
}

func (b *AetherButton) paintContent(g *image.NRGBA) {
	style := b.ResolveSurfaceStyle()
	palette := b.Palette()
	theme := b.theme()
	mode := theme.ThemeMode
	radius := float64(b.EffectiveRadius(ShapeControl))
	baseRect := (Rect{0, 0, b.Rect.W, b.Rect.H}).Inset(ControlChrome)
	shape := scaleRectAroundCenter(baseRect, b.effectivePressScale())
	if shape.W <= 0 || shape.H <= 0 {
		return
	}
	focusVisible := b.focusRingVisible()
	primary := palette.Color(ColorPrimary)

	directional := ShadowDirectional(mode)
	if b.Pressed {
		directional = ShadowSpec{directional.X, directional.Y * 0.55, directional.Blur * 0.75,
			directional.Spread, directional.Opacity * 0.8, directional.Color}
	} else if b.Hovered && !b.Disabled {
		directional = ShadowSpec{directional.X + 1, directional.Y + 1, directional.Blur + 2,
			directional.Spread, math.Min(1.0, directional.Opacity*1.15), directional.Color}
	}
	PaintSoftShadow(g, shape, radius, directional)

	var base, textColor, tint, pair color.NRGBA
	var fillOpacity float64
	hoverMix := 0.08
	if mode == ThemeDark {
		hoverMix = 0.06
	}
	switch b.Variant {
	case ButtonPrimary, ButtonDanger:
		if b.Variant == ButtonPrimary {
			base = palette.Color(ColorPrimary)
			textColor = palette.Color(ColorOnPrimary)
		} else {
			base = palette.Color(ColorDanger)
			textColor = palette.Color(ColorOnDanger)
		}
		if b.Pressed {
			base = Mix(base, color.NRGBA{A: 0xff}, 0.06)
		} else if b.Hovered && !b.Disabled {
			base = Mix(base, color.NRGBA{R: 0xff, G: 0xff, B: 0xff, A: 0xff}, hoverMix)
		}
		tint, pair = base, base
		fillOpacity = style.ActionOpacity
	default:
		base = palette.Color(ColorSurface)
		textColor = palette.Color(ColorText)
		tint = palette.Color(ColorMist)
		pair = palette.Color(ColorPeach)
		fillOpacity = style.FillOpacity
	}
	PaintGlassSurface(g, shape, radius, theme, style, base, tint, pair, fillOpacity, true)

	if b.Variant == ButtonSecondary && !b.Disabled && (b.Hovered || b.Pressed) {
		alpha := style.HoverOpacity
		if b.Pressed {
			alpha = style.PressedOverlayOpacity()
		}
		drawMaskedUniform(g, shape, WithAlpha(palette.Color(ColorMist), alpha), RoundedMask(shape.W, shape.H, radius))
	}
	DrawTextCentered(g, b.Text, RoleControl.Size(), textColor, shape, RoleControl.Weight() >= 600)
	if focusVisible {
		if b.Variant == ButtonPrimary || b.Variant == ButtonDanger {
			paintFocusRingOnFill(g, shape, radius, base, textColor, theme)
		} else {
			PaintFocusRing(g, shape, radius, primary, theme)
		}
	}
}

// BadgeTone selects the badge semantic tone.
type BadgeTone int

const (
	BadgeNeutral BadgeTone = iota
	BadgeSuccess
	BadgeWarning
	BadgeDanger
)

const (
	badgeHeight            = 24
	badgeHorizontalPadding = 9
)

// AetherBadge is a compact status badge using soft fills, semantic text and micro radius.
type AetherBadge struct {
	Component
	Text string
	Tone BadgeTone
	Rect Rect
}

func NewBadge(theme *Theme, text string, tone BadgeTone) *AetherBadge {
	return &AetherBadge{Component: NewComponent(theme), Text: text, Tone: tone}
}

func (b *AetherBadge) PreferredSize() (int, int) {
	w, _ := MeasureText(b.Text, RoleCaption.Size())
	if RoleCaption.Weight() >= 600 {
		w++
	}
	width := w + badgeHorizontalPadding*2 + ControlChrome*2
	if width < 48+ControlChrome*2 {
		width = 48 + ControlChrome*2
	}
	return width, badgeHeight + ControlChrome*2
}

func (b *AetherBadge) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if b.Rect.W <= 0 || b.Rect.H <= 0 {
		w, h := b.PreferredSize()
		b.Rect.W, b.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, b.Rect.W, b.Rect.H))
	style := b.ResolveSurfaceStyle()
	palette := b.Palette()
	theme := b.theme()
	radius := float64(b.EffectiveRadius(ShapeMicro))
	shape := (Rect{0, 0, b.Rect.W, b.Rect.H}).Inset(ControlChrome)
	if shape.W <= 0 || shape.H <= 0 {
		return
	}
	shadows := Shadows(theme.ThemeMode)
	PaintSoftShadow(layer, shape, radius, shadows[0])

	var base, textColor, tint, pair color.NRGBA
	var fill float64
	switch b.Tone {
	case BadgeSuccess:
		base = palette.Color(ColorSuccessSoft)
		textColor = palette.Color(ColorSuccess)
		tint = palette.Color(ColorMint)
		pair = palette.Color(ColorMint)
		fill = style.StatusOpacity
	case BadgeWarning:
		base = palette.Color(ColorWarningSoft)
		textColor = palette.Color(ColorWarning)
		tint = palette.Color(ColorPeach)
		pair = palette.Color(ColorPeach)
		fill = style.StatusOpacity
	case BadgeDanger:
		base = palette.Color(ColorDangerSoft)
		textColor = palette.Color(ColorDanger)
		tint = palette.Color(ColorDangerSoft)
		pair = palette.Color(ColorDangerSoft)
		fill = style.StatusOpacity
	default:
		base = palette.Color(ColorSurface)
		textColor = palette.Color(ColorText)
		tint = palette.Color(ColorMist)
		pair = palette.Color(ColorPeach)
		fill = style.FillOpacity
	}
	PaintGlassSurface(layer, shape, radius, theme, style, base, tint, pair, fill, true)
	DrawTextLeft(layer, b.Text, RoleCaption.Size(), textColor, shape.X+badgeHorizontalPadding, shape,
		RoleCaption.Weight() >= 600)
	compositeLayer(dst, b.Rect, layer)
}

const (
	switchTrackWidth  = 44
	switchTrackHeight = 24
	switchKnobSize    = 18
	switchKnobPadding = 3
)

// AetherSwitch is a native-painted toggle with track/knob transition and shared motion tokens.
type AetherSwitch struct {
	Component
	Checked       bool
	KnobProgress  float64
	Hovered       bool
	Disabled      bool
	ShowFocusRing bool
	Rect          Rect
}

func NewSwitch(theme *Theme, initiallyChecked bool) *AetherSwitch {
	s := &AetherSwitch{Component: NewComponent(theme), Checked: initiallyChecked}
	if initiallyChecked {
		s.KnobProgress = 1.0
	}
	return s
}

func (s *AetherSwitch) SetChecked(value bool) {
	if s.Checked == value {
		return
	}
	s.Checked = value
	if value {
		s.KnobProgress = 1.0
	} else {
		s.KnobProgress = 0.0
	}
}

func (s *AetherSwitch) Toggle() { s.SetChecked(!s.Checked) }

func (s *AetherSwitch) SetKnobProgress(p float64) { s.KnobProgress = clamp01(p) }

func (s *AetherSwitch) SetRect(rect Rect) { s.Rect = rect }

func (s *AetherSwitch) PreferredSize() (int, int) {
	return switchTrackWidth + ControlChrome*2, switchTrackHeight + ControlChrome*2
}

func (s *AetherSwitch) knobRadius(mode RadiusMode) float64 {
	switch mode {
	case RadiusModeSubtle:
		return RadiusSubtleMicro
	case RadiusModeNone:
		return 0
	default:
		return 5.0
	}
}

func (s *AetherSwitch) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if s.Rect.W <= 0 || s.Rect.H <= 0 {
		w, h := s.PreferredSize()
		s.Rect.W, s.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, s.Rect.W, s.Rect.H))
	s.paintContent(layer)
	if s.Disabled {
		compositeLayerAlpha(dst, s.Rect, layer, disabledAlpha)
	} else {
		compositeLayer(dst, s.Rect, layer)
	}
}

func (s *AetherSwitch) paintContent(g *image.NRGBA) {
	style := s.ResolveSurfaceStyle()
	palette := s.Palette()
	theme := s.theme()
	mode := theme.ThemeMode
	progress := clamp01(s.KnobProgress)
	radius := float64(s.EffectiveRadius(ShapeMicro))

	trackX := float64(s.Rect.W-switchTrackWidth) / 2.0
	trackY := float64(s.Rect.H-switchTrackHeight) / 2.0
	track := Rect{int(math.Round(trackX)), int(math.Round(trackY)), switchTrackWidth, switchTrackHeight}

	shadows := Shadows(mode)
	shadow := shadows[0]
	if s.Hovered && !s.Disabled {
		shadow = ShadowSpec{shadow.X, shadow.Y + 1, shadow.Blur + 2, shadow.Spread,
			math.Min(1.0, shadow.Opacity*1.4), shadow.Color}
	}
	PaintSoftShadow(g, track, radius, shadow)

	offColor := TrackInk(mode)
	onColor := palette.Color(ColorPrimary)
	if style.Translucent {
		onColor = ActionInk(mode)
	}
	trackColor := Mix(offColor, onColor, progress)
	offAlpha := ReducedFillOpacity
	onAlpha := ReducedFillOpacity
	if style.Translucent {
		offAlpha = style.TrackOpacity
		onAlpha = style.ActionOpacity
	}
	trackAlpha := offAlpha + (onAlpha-offAlpha)*progress
	mask := RoundedMask(track.W, track.H, radius)
	drawMaskedUniform(g, track, WithAlpha(trackColor, trackAlpha), mask)
	paintHighlightMasked(g, track, mask, theme)
	if s.Hovered && !s.Disabled {
		drawMaskedUniform(g, track, WithAlpha(palette.Color(ColorMist), style.HoverOpacity), mask)
	}

	knobRange := float64(switchTrackWidth - switchKnobPadding*2 - switchKnobSize)
	knobX := trackX + switchKnobPadding + knobRange*progress
	knobY := trackY + switchKnobPadding
	knob := Rect{int(math.Round(knobX)), int(math.Round(knobY)), switchKnobSize, switchKnobSize}
	kRad := s.knobRadius(s.EffectiveRadiusMode())
	knobShadow := ShadowSpec{shadow.X, shadow.Y, shadow.Blur, shadow.Spread,
		math.Min(1.0, shadows[0].Opacity*2.2), shadows[0].Color}
	PaintSoftShadow(g, knob, kRad, knobShadow)
	knobColor := Mix(palette.Color(ColorSurface), palette.Color(ColorOnPrimary), progress)
	knobMask := RoundedMask(knob.W, knob.H, kRad)
	drawMaskedUniform(g, knob, knobColor, knobMask)
	paintHighlightMasked(g, knob, knobMask, theme)

	if s.ShowFocusRing {
		if s.Checked || progress >= 0.5 {
			paintFocusRingOnFill(g, track, radius, trackColor, palette.Color(ColorOnPrimary), theme)
		} else {
			PaintFocusRing(g, track, radius, palette.Color(ColorPrimary), theme)
		}
	}
}

// AetherLabel draws text using typography roles and semantic text colours.
type AetherLabel struct {
	Component
	Text      string
	Role      TypographyRole
	ColorRole ColorRole
	Bold      bool
	Rect      Rect
}

func NewLabel(theme *Theme, text string) *AetherLabel {
	return NewLabelWithRole(theme, text, RoleBody, ColorText)
}

func NewLabelWithRole(theme *Theme, text string, role TypographyRole, colorRole ColorRole) *AetherLabel {
	return &AetherLabel{
		Component: NewComponent(theme),
		Text:      text,
		Role:      role,
		ColorRole: colorRole,
	}
}

func (l *AetherLabel) isBold() bool {
	return l.Bold || l.Role.Weight() >= 600
}

func (l *AetherLabel) PreferredSize() (int, int) {
	w, h := MeasureText(l.Text, l.Role.Size())
	if l.isBold() {
		w++
	}
	height := l.Role.LineHeight()
	if h > height {
		height = h
	}
	return w + 4, height
}

func (l *AetherLabel) Draw(dst *image.NRGBA) {
	if dst == nil || l.Text == "" {
		return
	}
	if l.Rect.W <= 0 || l.Rect.H <= 0 {
		w, h := l.PreferredSize()
		l.Rect.W, l.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, l.Rect.W, l.Rect.H))
	DrawTextLeft(layer, l.Text, l.Role.Size(), l.Color(l.ColorRole), 2, Rect{0, 0, l.Rect.W, l.Rect.H}, l.isBold())
	compositeLayer(dst, l.Rect, layer)
}
