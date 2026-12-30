// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"image/color"
	"image/draw"
	"math"
	"strings"
)

// Control metrics mirror the Web control sizes and tokens.spacing values.
const (
	// Web .ae-check / .ae-radio 20 px control size.
	checkboxBoxSize = 20
	// tokens.spacing[1] = 8: gap between control box and label.
	checkboxLabelGap = 8
	// Web .ae-check check stroke reference.
	checkboxCheckStroke = 2.2
	// Web .ae-check indeterminate dash width.
	checkboxIndeterminateWidth = 10.0
)

// blendPixelOver composites c with coverage over one NRGBA pixel.
func blendPixelOver(dst *image.NRGBA, x, y int, c color.NRGBA, coverage float64) {
	if dst == nil || c.A == 0 || coverage <= 0 {
		return
	}
	if !(image.Point{X: x, Y: y}).In(dst.Bounds()) {
		return
	}
	sa := (float64(c.A) / 255.0) * clamp01(coverage)
	if sa <= 0 {
		return
	}
	off := dst.PixOffset(x, y)
	da := float64(dst.Pix[off+3]) / 255.0
	outA := sa + da*(1-sa)
	if outA <= 0 {
		return
	}
	channel := func(src, dstCh uint8) uint8 {
		v := (float64(src)*sa + float64(dstCh)*da*(1-sa)) / outA
		if v < 0 {
			v = 0
		} else if v > 255 {
			v = 255
		}
		return uint8(math.Round(v))
	}
	dst.Pix[off+0] = channel(c.R, dst.Pix[off+0])
	dst.Pix[off+1] = channel(c.G, dst.Pix[off+1])
	dst.Pix[off+2] = channel(c.B, dst.Pix[off+2])
	dst.Pix[off+3] = uint8(math.Round(outA * 255))
}

// paintCircle paints an anti-aliased filled circle with source-over blending.
func paintCircle(dst *image.NRGBA, cx, cy, radius float64, c color.NRGBA, alpha float64) {
	if dst == nil || radius <= 0 || alpha <= 0 {
		return
	}
	b := dst.Bounds()
	minX := maxInt(b.Min.X, int(math.Floor(cx-radius-1)))
	maxX := minInt(b.Max.X, int(math.Ceil(cx+radius+1)))
	minY := maxInt(b.Min.Y, int(math.Floor(cy-radius-1)))
	maxY := minInt(b.Max.Y, int(math.Ceil(cy+radius+1)))
	for y := minY; y < maxY; y++ {
		py := float64(y) + 0.5
		for x := minX; x < maxX; x++ {
			px := float64(x) + 0.5
			cov := clamp01(radius + 0.5 - math.Hypot(px-cx, py-cy))
			if cov > 0 {
				blendPixelOver(dst, x, y, c, cov*alpha)
			}
		}
	}
}

func segmentDistance(px, py, x1, y1, x2, y2 float64) float64 {
	dx, dy := x2-x1, y2-y1
	lengthSq := dx*dx + dy*dy
	if lengthSq <= 1e-12 {
		return math.Hypot(px-x1, py-y1)
	}
	t := clamp01(((px-x1)*dx + (py-y1)*dy) / lengthSq)
	return math.Hypot(px-(x1+dx*t), py-(y1+dy*t))
}

// paintCapsuleLine paints a round-capped anti-aliased line segment.
func paintCapsuleLine(dst *image.NRGBA, x1, y1, x2, y2, width float64, c color.NRGBA, alpha float64) {
	if dst == nil || width <= 0 || alpha <= 0 {
		return
	}
	r := width / 2
	b := dst.Bounds()
	minX := maxInt(b.Min.X, int(math.Floor(math.Min(x1, x2)-r-1)))
	maxX := minInt(b.Max.X, int(math.Ceil(math.Max(x1, x2)+r+1)))
	minY := maxInt(b.Min.Y, int(math.Floor(math.Min(y1, y2)-r-1)))
	maxY := minInt(b.Max.Y, int(math.Ceil(math.Max(y1, y2)+r+1)))
	for y := minY; y < maxY; y++ {
		py := float64(y) + 0.5
		for x := minX; x < maxX; x++ {
			px := float64(x) + 0.5
			d := segmentDistance(px, py, x1, y1, x2, y2)
			cov := clamp01(r + 0.5 - d)
			if cov > 0 {
				blendPixelOver(dst, x, y, c, cov*alpha)
			}
		}
	}
}

// AetherCheckbox is a native-painted checkbox with an optional label, checked and
// indeterminate states, hover/pressed/focus/disabled feedback and local component
// overrides. No solid border and no inner shadow are drawn.
type AetherCheckbox struct {
	Component
	Label         string
	Checked       bool
	Indeterminate bool
	CheckProgress float64
	Hovered       bool
	Pressed       bool
	Disabled      bool
	ShowFocusRing bool
	Rect          Rect
}

// AetherCheck aliases AetherCheckbox for the Check/Checkbox component name pair.
type AetherCheck = AetherCheckbox

func NewCheckbox(theme *Theme, label string, initiallyChecked bool) *AetherCheckbox {
	c := &AetherCheckbox{
		Component: NewComponent(theme),
		Label:     label,
		Checked:   initiallyChecked,
	}
	if initiallyChecked {
		c.CheckProgress = 1.0
	}
	return c
}

// NewCheck is a shorthand constructor for AetherCheckbox.
func NewCheck(theme *Theme, label string, initiallyChecked bool) *AetherCheckbox {
	return NewCheckbox(theme, label, initiallyChecked)
}

func (c *AetherCheckbox) SetChecked(value bool) {
	c.Checked = value
	c.Indeterminate = false
	if value {
		c.CheckProgress = 1.0
	} else {
		c.CheckProgress = 0.0
	}
}

func (c *AetherCheckbox) Check() { c.SetChecked(true) }

func (c *AetherCheckbox) Uncheck() { c.SetChecked(false) }

func (c *AetherCheckbox) SetIndeterminate(value bool) {
	c.Indeterminate = value
	if value {
		c.Checked = false
		c.CheckProgress = 1.0
	} else if c.Checked {
		c.CheckProgress = 1.0
	} else {
		c.CheckProgress = 0.0
	}
}

func (c *AetherCheckbox) Toggle() {
	if c.Disabled {
		return
	}
	if c.Indeterminate {
		c.SetIndeterminate(false)
		c.SetChecked(true)
		return
	}
	c.SetChecked(!c.Checked)
}

func (c *AetherCheckbox) SetCheckProgress(p float64) { c.CheckProgress = clamp01(p) }

func (c *AetherCheckbox) Press() {
	if c.Disabled {
		return
	}
	c.Pressed = true
}

func (c *AetherCheckbox) Release() { c.Pressed = false }

func (c *AetherCheckbox) labelWidth() int {
	if c.Label == "" {
		return 0
	}
	w, _ := MeasureText(c.Label, RoleControl.Size())
	if w > 0 {
		w++
	}
	return checkboxLabelGap + w
}

func (c *AetherCheckbox) SetRect(rect Rect) { c.Rect = rect }

func (c *AetherCheckbox) PreferredSize() (int, int) {
	width := ControlChrome*2 + checkboxBoxSize + c.labelWidth()
	height := maxInt(checkboxBoxSize, RoleControl.LineHeight()) + ControlChrome*2
	return maxInt(width, checkboxBoxSize+ControlChrome*2), height
}

func (c *AetherCheckbox) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if c.Rect.W <= 0 || c.Rect.H <= 0 {
		w, h := c.PreferredSize()
		c.Rect.W, c.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, c.Rect.W, c.Rect.H))
	c.paintContent(layer)
	if c.Disabled {
		compositeLayerAlpha(dst, c.Rect, layer, disabledAlpha)
	} else {
		compositeLayer(dst, c.Rect, layer)
	}
}

func (c *AetherCheckbox) paintContent(g *image.NRGBA) {
	style := c.ResolveSurfaceStyle()
	palette := c.Palette()
	theme := c.theme()
	mode := theme.ThemeMode
	radius := float64(c.EffectiveRadius(ShapeMicro))
	progress := clamp01(c.CheckProgress)
	boxX := float64(ControlChrome)
	boxY := float64(c.Rect.H-checkboxBoxSize) / 2.0
	box := Rect{int(math.Round(boxX)), int(math.Round(boxY)), checkboxBoxSize, checkboxBoxSize}
	if box.W <= 0 || box.H <= 0 {
		return
	}
	focusVisible := c.ShowFocusRing
	primary := palette.Color(ColorPrimary)

	shadow := Shadows(mode)[0]
	if c.Pressed && !c.Disabled {
		shadow = ShadowSpec{shadow.X, shadow.Y * 0.55, shadow.Blur * 0.75, shadow.Spread, shadow.Opacity * 0.8, shadow.Color}
	} else if c.Hovered && !c.Disabled {
		shadow = ShadowSpec{shadow.X, shadow.Y + 1, shadow.Blur + 2, shadow.Spread, math.Min(1.0, shadow.Opacity*1.4), shadow.Color}
	}
	PaintSoftShadow(g, box, radius, shadow)

	offColor := TrackInk(mode)
	onColor := palette.Color(ColorPrimary)
	if style.Translucent {
		onColor = ActionInk(mode)
	}
	fillColor := Mix(offColor, onColor, progress)
	offAlpha := ReducedFillOpacity
	onAlpha := ReducedFillOpacity
	if style.Translucent {
		offAlpha = style.TrackOpacity
		onAlpha = style.ActionOpacity
	}
	fillAlpha := offAlpha + (onAlpha-offAlpha)*progress
	mask := RoundedMask(box.W, box.H, radius)
	drawMaskedUniform(g, box, WithAlpha(fillColor, fillAlpha), mask)
	paintHighlightMasked(g, box, mask, theme)
	if !c.Disabled && (c.Hovered || c.Pressed) {
		overlay := style.HoverOpacity
		if c.Pressed {
			overlay = style.PressedOverlayOpacity()
		}
		drawMaskedUniform(g, box, WithAlpha(palette.Color(ColorMist), overlay), mask)
	}

	markColor := palette.Color(ColorOnPrimary)
	centerX := boxX + float64(checkboxBoxSize)/2.0
	centerY := boxY + float64(checkboxBoxSize)/2.0
	if c.Indeterminate {
		halfDash := checkboxIndeterminateWidth / 2.0
		paintCapsuleLine(g, centerX-halfDash, centerY, centerX+halfDash, centerY,
			checkboxCheckStroke, markColor, 1.0)
	} else if progress > 0.001 {
		half := float64(checkboxBoxSize) / 2.0
		x1 := centerX + (-0.30*half)*progress
		y1 := centerY + (0.02*half)*progress
		x2 := centerX + (-0.07*half)*progress
		y2 := centerY + (0.25*half)*progress
		x3 := centerX + (0.33*half)*progress
		y3 := centerY + (-0.24*half)*progress
		paintCapsuleLine(g, x1, y1, x2, y2, checkboxCheckStroke, markColor, progress)
		paintCapsuleLine(g, x2, y2, x3, y3, checkboxCheckStroke, markColor, progress)
	}

	if c.Label != "" {
		DrawTextLeft(g, c.Label, RoleControl.Size(), palette.Color(ColorText),
			box.X+checkboxBoxSize+checkboxLabelGap, Rect{0, 0, c.Rect.W, c.Rect.H}, true)
	}
	if focusVisible {
		if c.Checked || c.Indeterminate || progress >= 0.5 {
			paintFocusRingOnFill(g, box, radius, fillColor, markColor, theme)
		} else {
			PaintFocusRing(g, box, radius, primary, theme)
		}
	}
}

// Radio metrics mirror the Web .ae-radio control.
const (
	// Web .ae-radio 20 px control.
	radioBoxSize = 20
	// Web .ae-radio inner dot 8 px.
	radioDotSize = 8.0
	// tokens.spacing[1] = 8: gap between control and label.
	radioLabelGap = 8
)

// AetherRadio is a native-painted radio button. Default and subtle radius modes render a
// circle; radius none renders square corners. The inner dot scales with SelectionProgress.
type AetherRadio struct {
	Component
	Label             string
	Selected          bool
	SelectionProgress float64
	Hovered           bool
	Pressed           bool
	Disabled          bool
	ShowFocusRing     bool
	Rect              Rect

	group *AetherRadioGroup
}

func NewRadio(theme *Theme, label string, initiallySelected bool) *AetherRadio {
	r := &AetherRadio{
		Component: NewComponent(theme),
		Label:     label,
		Selected:  initiallySelected,
	}
	if initiallySelected {
		r.SelectionProgress = 1.0
	}
	return r
}

func (r *AetherRadio) SetSelected(value bool) {
	if value && r.group != nil {
		r.group.ensureSingle(r)
	}
	r.Selected = value
	if value {
		r.SelectionProgress = 1.0
	} else {
		r.SelectionProgress = 0.0
	}
}

func (r *AetherRadio) Select() {
	if r.Disabled {
		return
	}
	r.SetSelected(true)
}

func (r *AetherRadio) SetSelectionProgress(p float64) { r.SelectionProgress = clamp01(p) }

func (r *AetherRadio) Press() {
	if r.Disabled {
		return
	}
	r.Pressed = true
}

func (r *AetherRadio) Release() { r.Pressed = false }

func (r *AetherRadio) labelWidth() int {
	if r.Label == "" {
		return 0
	}
	w, _ := MeasureText(r.Label, RoleControl.Size())
	if w > 0 {
		w++
	}
	return radioLabelGap + w
}

func (r *AetherRadio) SetRect(rect Rect) { r.Rect = rect }

func (r *AetherRadio) PreferredSize() (int, int) {
	width := ControlChrome*2 + radioBoxSize + r.labelWidth()
	height := maxInt(radioBoxSize, RoleControl.LineHeight()) + ControlChrome*2
	return maxInt(width, radioBoxSize+ControlChrome*2), height
}

func (r *AetherRadio) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if r.Rect.W <= 0 || r.Rect.H <= 0 {
		w, h := r.PreferredSize()
		r.Rect.W, r.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, r.Rect.W, r.Rect.H))
	r.paintContent(layer)
	if r.Disabled {
		compositeLayerAlpha(dst, r.Rect, layer, disabledAlpha)
	} else {
		compositeLayer(dst, r.Rect, layer)
	}
}

func (r *AetherRadio) paintContent(g *image.NRGBA) {
	style := r.ResolveSurfaceStyle()
	palette := r.Palette()
	theme := r.theme()
	mode := theme.ThemeMode
	progress := clamp01(r.SelectionProgress)
	boxX := float64(ControlChrome)
	boxY := float64(r.Rect.H-radioBoxSize) / 2.0
	radius := float64(radioBoxSize) / 2.0
	if r.EffectiveRadiusMode() == RadiusModeNone {
		radius = 0
	}
	box := Rect{int(math.Round(boxX)), int(math.Round(boxY)), radioBoxSize, radioBoxSize}
	if box.W <= 0 || box.H <= 0 {
		return
	}
	focusVisible := r.ShowFocusRing
	primary := palette.Color(ColorPrimary)

	shadow := Shadows(mode)[0]
	if r.Pressed && !r.Disabled {
		shadow = ShadowSpec{shadow.X, shadow.Y * 0.55, shadow.Blur * 0.75, shadow.Spread, shadow.Opacity * 0.8, shadow.Color}
	} else if r.Hovered && !r.Disabled {
		shadow = ShadowSpec{shadow.X, shadow.Y + 1, shadow.Blur + 2, shadow.Spread, math.Min(1.0, shadow.Opacity*1.4), shadow.Color}
	}
	PaintSoftShadow(g, box, radius, shadow)

	offColor := TrackInk(mode)
	onColor := palette.Color(ColorPrimary)
	if style.Translucent {
		onColor = ActionInk(mode)
	}
	fillColor := Mix(offColor, onColor, progress)
	offAlpha := ReducedFillOpacity
	onAlpha := ReducedFillOpacity
	if style.Translucent {
		offAlpha = style.TrackOpacity
		onAlpha = style.ActionOpacity
	}
	fillAlpha := offAlpha + (onAlpha-offAlpha)*progress
	mask := RoundedMask(box.W, box.H, radius)
	drawMaskedUniform(g, box, WithAlpha(fillColor, fillAlpha), mask)
	paintHighlightMasked(g, box, mask, theme)
	if !r.Disabled && (r.Hovered || r.Pressed) {
		overlay := style.HoverOpacity
		if r.Pressed {
			overlay = style.PressedOverlayOpacity()
		}
		drawMaskedUniform(g, box, WithAlpha(palette.Color(ColorMist), overlay), mask)
	}

	if progress > 0.001 {
		cx := boxX + float64(radioBoxSize)/2.0
		cy := boxY + float64(radioBoxSize)/2.0
		paintCircle(g, cx, cy, radioDotSize*progress/2.0, palette.Color(ColorOnPrimary), 1.0)
	}

	if r.Label != "" {
		DrawTextLeft(g, r.Label, RoleControl.Size(), palette.Color(ColorText),
			box.X+radioBoxSize+radioLabelGap, Rect{0, 0, r.Rect.W, r.Rect.H}, true)
	}
	if focusVisible {
		if r.Selected || progress >= 0.5 {
			paintFocusRingOnFill(g, box, radius, fillColor, palette.Color(ColorOnPrimary), theme)
		} else {
			PaintFocusRing(g, box, radius, primary, theme)
		}
	}
}

// AetherRadioGroup enforces mutual exclusion between AetherRadio controls and offers a
// shared orientation for laying radios out in a row (default) or a left-aligned column.
type AetherRadioGroup struct {
	Radios      []*AetherRadio
	Orientation Orientation
	Gap         int
}

func NewRadioGroup() *AetherRadioGroup {
	return &AetherRadioGroup{Orientation: OrientationHorizontal, Gap: 8} // tokens.spacing[1]
}

// SetOrientation switches the group layout direction; horizontal is the default.
func (g *AetherRadioGroup) SetOrientation(o Orientation) {
	if o != OrientationVertical {
		o = OrientationHorizontal
	}
	g.Orientation = o
}

// SetOrientationKey parses "vertical"/"horizontal" (defaults to horizontal).
func (g *AetherRadioGroup) SetOrientationKey(key string) {
	g.SetOrientation(OrientationFromKey(key))
}

// SetGap updates the spacing between radios.
func (g *AetherRadioGroup) SetGap(gap int) {
	if gap < 0 {
		gap = 0
	}
	g.Gap = gap
}

// PreferredSize returns the stacked size for vertical groups or the single-row size for
// horizontal groups.
func (g *AetherRadioGroup) PreferredSize() (int, int) {
	if g == nil || len(g.Radios) == 0 {
		return 0, 0
	}
	if g.Orientation == OrientationVertical {
		w, h := 0, 0
		for i, radio := range g.Radios {
			if radio == nil {
				continue
			}
			pw, ph := radio.PreferredSize()
			if pw > w {
				w = pw
			}
			if i > 0 {
				h += g.Gap
			}
			h += ph
		}
		return w, h
	}
	w, h := 0, 0
	for i, radio := range g.Radios {
		if radio == nil {
			continue
		}
		pw, ph := radio.PreferredSize()
		if i > 0 {
			w += g.Gap
		}
		w += pw
		if ph > h {
			h = ph
		}
	}
	return w, h
}

// Layout positions the radios inside bounds using the group's orientation and gap.
// Vertical stacks left-align and clamp widths to the available width so narrow containers
// do not overflow; horizontal wraps rows.
func (g *AetherRadioGroup) Layout(bounds Rect) {
	if g == nil || len(g.Radios) == 0 {
		return
	}
	width, _ := g.PreferredSize()
	availW := bounds.W
	if availW <= 0 {
		availW = width
	}
	if g.Orientation == OrientationVertical {
		y := bounds.Y
		for _, radio := range g.Radios {
			if radio == nil {
				continue
			}
			pw, ph := radio.PreferredSize()
			w := minInt(pw, availW)
			radio.SetRect(Rect{bounds.X, y, maxInt(0, w), ph})
			y += ph + g.Gap
		}
		return
	}
	x, y, rowH := bounds.X, bounds.Y, 0
	for _, radio := range g.Radios {
		if radio == nil {
			continue
		}
		pw, ph := radio.PreferredSize()
		if x > bounds.X && availW > 0 && x-bounds.X+pw > availW {
			x = bounds.X
			y += rowH + g.Gap
			rowH = 0
		}
		w := minInt(pw, availW)
		radio.SetRect(Rect{x, y, maxInt(0, w), ph})
		x += pw + g.Gap
		if ph > rowH {
			rowH = ph
		}
	}
}

func (g *AetherRadioGroup) Add(radio *AetherRadio) {
	if g == nil || radio == nil || radio.group == g {
		return
	}
	if radio.group != nil {
		radio.group.Remove(radio)
	}
	radio.group = g
	g.Radios = append(g.Radios, radio)
	if radio.Selected {
		g.ensureSingle(radio)
	}
}

// Remove detaches a radio without changing its own selection.
func (g *AetherRadioGroup) Remove(radio *AetherRadio) {
	if g == nil || radio == nil || radio.group != g {
		return
	}
	for i, member := range g.Radios {
		if member == radio {
			copy(g.Radios[i:], g.Radios[i+1:])
			g.Radios[len(g.Radios)-1] = nil
			g.Radios = g.Radios[:len(g.Radios)-1]
			break
		}
	}
	radio.group = nil
}

func (g *AetherRadioGroup) ensureSingle(selected *AetherRadio) {
	if g == nil {
		return
	}
	for _, other := range g.Radios {
		if other != nil && other != selected && other.Selected {
			other.Selected = false
			other.SelectionProgress = 0.0
		}
	}
}

func (g *AetherRadioGroup) Select(radio *AetherRadio) {
	if g == nil || radio == nil || radio.group != g {
		return
	}
	radio.SetSelected(true)
}

func (g *AetherRadioGroup) Selected() *AetherRadio {
	if g == nil {
		return nil
	}
	for _, radio := range g.Radios {
		if radio != nil && radio.Selected {
			return radio
		}
	}
	return nil
}

// Slider metrics mirror the Web .ae-range control.
const (
	// Web .ae-range track height 6 px.
	sliderTrackHeight = 6
	// Web .ae-range thumb width 14 px.
	sliderThumbWidth = 14
	// Web .ae-range thumb height 18 px.
	sliderThumbHeight = 18
	// Web .ae-range active thumb scale 1.1.
	sliderPressThumbScale = 1.1
	// tokens.spacing[6] * 5 (48 * 5 = 240): default preferred width.
	sliderPreferredWidth = 240 // tokens.spacing[6] * 5 (48 * 5)
	// PageUp / PageDown step multiplier over the base step.
	sliderPageStepFactor = 10.0
)

// AetherSlider is a native-painted range slider with an unboxed transparent container,
// a 6 px track and a 14x18 thumb. The played track and thumb use the palette primary;
// Value changes snap to Step, and DisplayedFraction drives the rendered transition.
type AetherSlider struct {
	Component
	Min               float64
	Max               float64
	Step              float64
	Value             float64
	DisplayedFraction float64
	ThumbScale        float64
	Hovered           bool
	Pressed           bool
	Disabled          bool
	ShowFocusRing     bool
	Rect              Rect
}

func NewSlider(theme *Theme, min, max, value float64) *AetherSlider {
	if !(max > min) {
		max = min + 1
	}
	s := &AetherSlider{
		Component:  NewComponent(theme),
		Min:        min,
		Max:        max,
		Step:       1.0,
		ThumbScale: 1.0,
	}
	s.Value = s.clampSnap(value)
	s.DisplayedFraction = s.fractionOf(s.Value)
	return s
}

func (s *AetherSlider) fractionOf(v float64) float64 {
	if s.Max <= s.Min {
		return 0
	}
	return clamp01((v - s.Min) / (s.Max - s.Min))
}

func (s *AetherSlider) clampSnap(raw float64) float64 {
	clamped := math.Max(s.Min, math.Min(s.Max, raw))
	if s.Step > 0 {
		steps := math.Round((clamped - s.Min) / s.Step)
		clamped = s.Min + steps*s.Step
	}
	return math.Max(s.Min, math.Min(s.Max, clamped))
}

func (s *AetherSlider) SetRange(min, max float64) {
	if !(max > min) {
		max = min + 1
	}
	s.Min, s.Max = min, max
	s.Value = s.clampSnap(s.Value)
	s.DisplayedFraction = s.fractionOf(s.Value)
}

func (s *AetherSlider) SetStep(step float64) {
	if step < 0 {
		step = 0
	}
	s.Step = step
	s.Value = s.clampSnap(s.Value)
	s.DisplayedFraction = s.fractionOf(s.Value)
}

func (s *AetherSlider) SetValue(value float64) {
	s.Value = s.clampSnap(value)
	s.DisplayedFraction = s.fractionOf(s.Value)
}

// SetValueImmediate is an alias of SetValue for deterministic rendering.
func (s *AetherSlider) SetValueImmediate(value float64) { s.SetValue(value) }

func (s *AetherSlider) SetDisplayedFraction(fraction float64) {
	s.DisplayedFraction = clamp01(fraction)
}

func (s *AetherSlider) Fraction() float64 { return s.fractionOf(s.Value) }

func (s *AetherSlider) Adjust(delta float64) { s.SetValue(s.Value + delta) }

func (s *AetherSlider) Increment() {
	if s.Disabled {
		return
	}
	s.Adjust(s.Step)
}

func (s *AetherSlider) Decrement() {
	if s.Disabled {
		return
	}
	s.Adjust(-s.Step)
}

func (s *AetherSlider) PageStep() float64 {
	if s.Step > 0 {
		return s.Step * sliderPageStepFactor
	}
	return (s.Max - s.Min) / sliderPageStepFactor
}

func (s *AetherSlider) PageUp() {
	if s.Disabled {
		return
	}
	s.Adjust(s.PageStep())
}

func (s *AetherSlider) PageDown() {
	if s.Disabled {
		return
	}
	s.Adjust(-s.PageStep())
}

func (s *AetherSlider) Home() {
	if s.Disabled {
		return
	}
	s.SetValue(s.Min)
}

func (s *AetherSlider) End() {
	if s.Disabled {
		return
	}
	s.SetValue(s.Max)
}

func (s *AetherSlider) Press() {
	if s.Disabled {
		return
	}
	s.Pressed = true
	if s.theme().ReducedMotion {
		s.ThumbScale = 1.0
	} else {
		s.ThumbScale = sliderPressThumbScale
	}
}

func (s *AetherSlider) Release() {
	s.Pressed = false
	s.ThumbScale = 1.0
}

func (s *AetherSlider) PreferredSize() (int, int) {
	return sliderPreferredWidth, s.theme().Density.ControlHeight() + ControlChrome*2
}

func (s *AetherSlider) Draw(dst *image.NRGBA) {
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

func (s *AetherSlider) paintContent(g *image.NRGBA) {
	style := s.ResolveSurfaceStyle()
	palette := s.Palette()
	theme := s.theme()
	mode := theme.ThemeMode
	fraction := clamp01(s.DisplayedFraction)

	centerY := float64(s.Rect.H) / 2.0
	inset := float64(ControlChrome) + float64(sliderThumbWidth)/2.0
	trackX := inset
	trackWidth := math.Max(1.0, float64(s.Rect.W)-inset*2.0)
	trackY := centerY - float64(sliderTrackHeight)/2.0
	trackRadius := math.Min(float64(s.EffectiveRadius(ShapeMicro)), float64(sliderTrackHeight)/2.0)
	track := Rect{
		int(math.Round(trackX)),
		int(math.Round(trackY)),
		int(math.Round(trackWidth)),
		sliderTrackHeight,
	}
	if track.W <= 0 {
		return
	}
	mask := RoundedMask(track.W, track.H, trackRadius)
	drawMaskedUniform(g, track, WithAlpha(TrackInk(mode), style.TrackOpacity), mask)
	if fraction > 0 {
		playedW := int(math.Round(float64(track.W) * fraction))
		if playedW > 0 {
			if playedW > track.W {
				playedW = track.W
			}
			played := Rect{track.X, track.Y, playedW, track.H}
			draw.DrawMask(g, played.Bounds(),
				image.NewUniform(WithAlpha(palette.Color(ColorPrimary), style.ActionOpacity)),
				image.Point{}, mask, image.Point{}, draw.Over)
		}
	}
	paintHighlightMasked(g, track, mask, theme)
	if s.Hovered && !s.Disabled {
		drawMaskedUniform(g, track, WithAlpha(palette.Color(ColorMist), style.HoverOpacity), mask)
	}

	thumbCenterX := trackX + trackWidth*fraction
	scale := s.ThumbScale
	if scale <= 0 {
		scale = 1.0
	}
	thumbW := float64(sliderThumbWidth) * scale
	thumbH := float64(sliderThumbHeight) * scale
	thumbRadius := math.Min(float64(s.EffectiveRadius(ShapeMicro)), float64(sliderThumbWidth)/2.0)
	thumb := Rect{
		int(math.Round(thumbCenterX - thumbW/2.0)),
		int(math.Round(centerY - thumbH/2.0)),
		int(math.Round(thumbW)),
		int(math.Round(thumbH)),
	}
	if thumb.W <= 0 || thumb.H <= 0 {
		return
	}
	directional := ShadowDirectional(mode)
	if (s.Hovered || s.Pressed) && !s.Disabled {
		directional = ShadowSpec{directional.X, directional.Y, directional.Blur + 2,
			directional.Spread, math.Min(1.0, directional.Opacity*1.15), directional.Color}
	}
	PaintSoftShadow(g, thumb, thumbRadius, directional)
	thumbMask := RoundedMask(thumb.W, thumb.H, thumbRadius)
	drawMaskedUniform(g, thumb, WithAlpha(palette.Color(ColorPrimary), style.ActionOpacity), thumbMask)
	paintHighlightMasked(g, thumb, thumbMask, theme)

	if s.ShowFocusRing {
		focusRadius := float64(s.EffectiveRadius(ShapeControl))
		focusShape := (Rect{0, 0, s.Rect.W, s.Rect.H}).Inset(ControlChrome)
		if focusShape.W > 0 && focusShape.H > 0 {
			PaintFocusRing(g, focusShape, focusRadius, palette.Color(ColorPrimary), theme)
		}
	}
}

// Progress metrics mirror the Web .ae-progress bar.
const (
	// Web .ae-progress height 8 px.
	progressBarHeight = 8
	// tokens.spacing[6] * 5 (48 * 5 = 240): default preferred width.
	progressPreferredWidth = 240 // tokens.spacing[6] * 5 (48 * 5)
)

// AetherProgress is a native-painted progress bar with a track and primary played fill.
// Value is clamped to 0..1; DisplayedValue drives the rendered transition.
type AetherProgress struct {
	Component
	Value          float64
	DisplayedValue float64
	Disabled       bool
	Rect           Rect
}

func NewProgress(theme *Theme, value float64) *AetherProgress {
	v := clamp01(value)
	return &AetherProgress{
		Component:      NewComponent(theme),
		Value:          v,
		DisplayedValue: v,
	}
}

func (p *AetherProgress) SetValue(value float64) {
	p.Value = clamp01(value)
	p.DisplayedValue = p.Value
}

// SetValueImmediate is an alias of SetValue for deterministic rendering.
func (p *AetherProgress) SetValueImmediate(value float64) { p.SetValue(value) }

func (p *AetherProgress) SetDisplayedValue(value float64) {
	p.DisplayedValue = clamp01(value)
}

func (p *AetherProgress) Fraction() float64 { return clamp01(p.Value) }

func (p *AetherProgress) PreferredSize() (int, int) {
	return progressPreferredWidth, progressBarHeight + ControlChrome*2
}

func (p *AetherProgress) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if p.Rect.W <= 0 || p.Rect.H <= 0 {
		w, h := p.PreferredSize()
		p.Rect.W, p.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, p.Rect.W, p.Rect.H))
	p.paintContent(layer)
	if p.Disabled {
		compositeLayerAlpha(dst, p.Rect, layer, disabledAlpha)
	} else {
		compositeLayer(dst, p.Rect, layer)
	}
}

func (p *AetherProgress) paintContent(g *image.NRGBA) {
	style := p.ResolveSurfaceStyle()
	palette := p.Palette()
	theme := p.theme()
	mode := theme.ThemeMode
	barWidth := p.Rect.W - ControlChrome*2
	if barWidth <= 0 {
		return
	}
	barY := int(math.Round(float64(p.Rect.H-progressBarHeight) / 2.0))
	radius := math.Min(float64(p.EffectiveRadius(ShapeMicro)), float64(progressBarHeight)/2.0)
	bar := Rect{ControlChrome, barY, barWidth, progressBarHeight}
	mask := RoundedMask(bar.W, bar.H, radius)
	drawMaskedUniform(g, bar, WithAlpha(TrackInk(mode), style.TrackOpacity), mask)
	fraction := clamp01(p.DisplayedValue)
	if fraction > 0 {
		filledW := int(math.Round(float64(bar.W) * fraction))
		if filledW > 0 {
			if filledW > bar.W {
				filledW = bar.W
			}
			filled := Rect{bar.X, bar.Y, filledW, bar.H}
			draw.DrawMask(g, filled.Bounds(),
				image.NewUniform(WithAlpha(palette.Color(ColorPrimary), style.ActionOpacity)),
				image.Point{}, mask, image.Point{}, draw.Over)
		}
	}
	paintHighlightMasked(g, bar, mask, theme)
}

// Alert metrics mirror the Web .ae-alert banner and tokens.spacing.
const (
	// tokens.spacing[6] = 48: minimum banner height.
	alertMinHeight = 48 // tokens.spacing[6]
	// tokens.spacing[2] = 12: vertical padding.
	alertPaddingV = 12 // tokens.spacing[2]
	// tokens.spacing[3] = 16: horizontal padding.
	alertPaddingH = 16 // tokens.spacing[3]
	// tokens.spacing[2] = 12: gap between status dot and text.
	alertContentGap = 12 // tokens.spacing[2]
	// tokens.spacing[1] = 8: status dot diameter.
	alertDotSize = 8 // tokens.spacing[1]
	// tokens.spacing[0] = 4: gap between title and message lines.
	alertTitleGap = 4 // tokens.spacing[0]
)

// AlertTone selects the semantic alert tone.
type AlertTone int

const (
	AlertInfo AlertTone = iota
	AlertSuccess
	AlertWarning
	AlertDanger
)

// AetherAlert is a status alert banner with info/success/warning/danger tones, an optional
// bold title, newline-separated message lines, a leading status dot, control radius and a
// soft outward shadow. No solid border and no inner shadow are drawn.
type AetherAlert struct {
	Component
	Title string
	Text  string
	Tone  AlertTone
	Rect  Rect
}

func NewAlert(theme *Theme, text string, tone AlertTone) *AetherAlert {
	return &AetherAlert{
		Component: NewComponent(theme),
		Text:      text,
		Tone:      tone,
	}
}

func (a *AetherAlert) lines() []string {
	if a.Text == "" {
		return nil
	}
	return strings.Split(a.Text, "\n")
}

func (a *AetherAlert) contentHeight() int {
	height := len(a.lines()) * RoleControl.LineHeight()
	if a.Title != "" {
		height += RoleControl.LineHeight() + alertTitleGap
	}
	return height
}

func (a *AetherAlert) PreferredSize() (int, int) {
	textWidth := 0
	if a.Title != "" {
		if w, _ := MeasureText(TrimText(a.Title), RoleControl.Size()); w > 0 {
			textWidth = maxInt(textWidth, w+1)
		}
	}
	for _, line := range a.lines() {
		if w, _ := MeasureText(line, RoleControl.Size()); w > textWidth {
			textWidth = w
		}
	}
	contentWidth := alertDotSize + alertContentGap + textWidth
	shapeWidth := maxInt(contentWidth+alertPaddingH*2, alertMinHeight*2)
	shapeHeight := maxInt(alertMinHeight, a.contentHeight()+alertPaddingV*2)
	return shapeWidth + ControlChrome*2, shapeHeight + ControlChrome*2
}

func (a *AetherAlert) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if a.Rect.W <= 0 || a.Rect.H <= 0 {
		w, h := a.PreferredSize()
		a.Rect.W, a.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, a.Rect.W, a.Rect.H))
	a.paintContent(layer)
	compositeLayer(dst, a.Rect, layer)
}

func (a *AetherAlert) paintContent(g *image.NRGBA) {
	style := a.ResolveSurfaceStyle()
	palette := a.Palette()
	theme := a.theme()
	radius := float64(a.EffectiveRadius(ShapeControl))
	shape := (Rect{0, 0, a.Rect.W, a.Rect.H}).Inset(ControlChrome)
	if shape.W <= 0 || shape.H <= 0 {
		return
	}
	PaintSoftShadow(g, shape, radius, Shadows(theme.ThemeMode)[0])

	var base, textColor, tint, pair, dotColor color.NRGBA
	var fill float64
	switch a.Tone {
	case AlertSuccess:
		base = palette.Color(ColorSuccessSoft)
		textColor = palette.Color(ColorSuccess)
		tint = palette.Color(ColorMint)
		pair = palette.Color(ColorMint)
		dotColor = palette.Color(ColorSuccess)
		fill = style.StatusOpacity
	case AlertWarning:
		base = palette.Color(ColorWarningSoft)
		textColor = palette.Color(ColorWarning)
		tint = palette.Color(ColorPeach)
		pair = palette.Color(ColorPeach)
		dotColor = palette.Color(ColorWarning)
		fill = style.StatusOpacity
	case AlertDanger:
		base = palette.Color(ColorDangerSoft)
		textColor = palette.Color(ColorDanger)
		tint = palette.Color(ColorDangerSoft)
		pair = palette.Color(ColorDangerSoft)
		dotColor = palette.Color(ColorDanger)
		fill = style.StatusOpacity
	default:
		base = palette.Color(ColorSurface)
		textColor = palette.Color(ColorText)
		tint = palette.Color(ColorMist)
		pair = palette.Color(ColorPeach)
		dotColor = palette.Color(ColorAccent)
		fill = style.FillOpacity
	}
	PaintGlassSurface(g, shape, radius, theme, style, base, tint, pair, fill, true)

	lineHeight := RoleControl.LineHeight()
	contentTop := shape.Y + alertPaddingV
	contentHeight := maxInt(0, shape.H-alertPaddingV*2)
	dotCenterX := float64(shape.X+alertPaddingH) + float64(alertDotSize)/2.0
	dotCenterY := float64(contentTop) + float64(contentHeight)/2.0
	if a.Title != "" {
		dotCenterY = float64(contentTop) + float64(lineHeight)/2.0
	}
	paintCircle(g, dotCenterX, dotCenterY, float64(alertDotSize)/2.0, dotColor, 1.0)

	textX := shape.X + alertPaddingH + alertDotSize + alertContentGap
	textWidth := maxInt(0, shape.X+shape.W-alertPaddingH-textX)
	cursorY := contentTop
	if a.Title != "" {
		titleRect := Rect{textX, cursorY, textWidth, lineHeight}
		DrawTextLeft(g, TrimText(a.Title), RoleControl.Size(), textColor, textX, titleRect, true)
		cursorY += lineHeight + alertTitleGap
	}
	for _, line := range a.lines() {
		lineRect := Rect{textX, cursorY, textWidth, lineHeight}
		DrawTextLeft(g, line, RoleControl.Size(), textColor, textX, lineRect, false)
		cursorY += lineHeight
	}
}

// Tabs metrics mirror the Web .ae-tabs tab strip and tokens.spacing.
const (
	// tokens.spacing[0] = 4: tab list inner padding.
	tabsPadding = 4 // tokens.spacing[0]
	// tokens.spacing[0] = 4: gap between tabs.
	tabsGap = 4 // tokens.spacing[0]
	// tokens.spacing[2] = 12: horizontal tab padding.
	tabsHorizontalPadding = 12 // tokens.spacing[2]
	// tokens.spacing[6] = 48: minimum tab width.
	tabsMinWidth = 48 // tokens.spacing[6]
	// Web .ae-tab::after underline width 18 px.
	tabsUnderlineWidth = 18
	// Web .ae-tab::after underline height 3 px.
	tabsUnderlineHeight = 3
	// Web .ae-tab::after bottom offset 2 px.
	tabsUnderlineBottom = 2
	// Web .ae-tab selected scale start 0.94.
	tabsSelectedScaleStart = 0.94
	// Web .ae-tab::after scaleX start 0.35.
	tabsUnderlineScaleStart = 0.35
)

// AetherTabs is a native-painted tab strip. The tab list is a frosted control surface;
// the selected tab raises a soft-shadowed surface with a primary underline. Selection
// progress drives the selected scale and underline transition. Hosts draw any tab
// content panels based on SelectedIndex. No border and no inner shadow are drawn.
type AetherTabs struct {
	Component
	Orientation       Orientation
	Labels            []string
	SelectedIndex     int
	SelectionProgress float64
	HoverIndex        int
	PressedIndex      int
	Disabled          bool
	ShowFocusRing     bool
	Rect              Rect
}

func NewTabs(theme *Theme) *AetherTabs {
	return &AetherTabs{
		Component:         NewComponent(theme),
		SelectedIndex:     -1,
		SelectionProgress: 1.0,
		HoverIndex:        -1,
		PressedIndex:      -1,
	}
}

func (t *AetherTabs) AddTab(label string) int {
	t.Labels = append(t.Labels, label)
	index := len(t.Labels) - 1
	if t.SelectedIndex < 0 {
		t.SelectedIndex = index
		t.SelectionProgress = 1.0
	}
	return index
}

func (t *AetherTabs) TabCount() int { return len(t.Labels) }

func (t *AetherTabs) TabLabel(index int) string {
	if index < 0 || index >= len(t.Labels) {
		return ""
	}
	return t.Labels[index]
}

func (t *AetherTabs) SelectedLabel() string {
	if t.SelectedIndex < 0 || t.SelectedIndex >= len(t.Labels) {
		return ""
	}
	return t.Labels[t.SelectedIndex]
}

func (t *AetherTabs) SetSelectedIndex(index int) {
	if index < 0 || index >= len(t.Labels) {
		return
	}
	t.SelectedIndex = index
	t.SelectionProgress = 1.0
}

func (t *AetherTabs) SetSelectedIndexImmediate(index int) { t.SetSelectedIndex(index) }

func (t *AetherTabs) SetSelectionProgress(progress float64) {
	t.SelectionProgress = clamp01(progress)
}

func (t *AetherTabs) MoveSelection(delta int) {
	if t.Disabled || len(t.Labels) == 0 {
		return
	}
	current := t.SelectedIndex
	if current < 0 {
		current = 0
	}
	next := (current + delta + len(t.Labels)) % len(t.Labels)
	if next != t.SelectedIndex {
		t.SetSelectedIndex(next)
	}
}

func (t *AetherTabs) SelectFirst() {
	if t.Disabled || len(t.Labels) == 0 {
		return
	}
	t.SetSelectedIndex(0)
}

func (t *AetherTabs) SelectLast() {
	if t.Disabled || len(t.Labels) == 0 {
		return
	}
	t.SetSelectedIndex(len(t.Labels) - 1)
}

func (t *AetherTabs) tabWidth(index int) int {
	if index < 0 || index >= len(t.Labels) {
		return 0
	}
	w, _ := MeasureText(t.Labels[index], RoleControl.Size())
	if w > 0 {
		w++
	}
	return maxInt(tabsMinWidth, w+tabsHorizontalPadding*2)
}

func (t *AetherTabs) tabWidths() ([]int, int) {
	if t.Orientation == OrientationVertical {
		widths := make([]int, len(t.Labels))
		uniform := 0
		for i := range t.Labels {
			uniform = maxInt(uniform, t.tabWidth(i))
		}
		for i := range widths {
			widths[i] = uniform
		}
		return widths, tabsPadding*2 + uniform
	}
	widths := make([]int, len(t.Labels))
	total := tabsPadding * 2
	if len(t.Labels) > 1 {
		total += tabsGap * (len(t.Labels) - 1)
	}
	for i := range t.Labels {
		widths[i] = t.tabWidth(i)
		total += widths[i]
	}
	return widths, total
}

func (t *AetherTabs) tabListHeight() int {
	if t.Orientation == OrientationVertical {
		if len(t.Labels) == 0 {
			return tabsPadding * 2
		}
		tabHeight := t.theme().Density.ControlHeight() - tabsPadding*2
		return tabsPadding*2 + len(t.Labels)*tabHeight + (len(t.Labels)-1)*tabsGap
	}
	return t.theme().Density.ControlHeight()
}

func (t *AetherTabs) layoutGeometry(availWidth int) ([]int, int, int) {
	widths, listWidthFull := t.tabWidths()
	avail := maxInt(0, availWidth-ControlChrome*2)
	if t.Orientation == OrientationVertical {
		listWidth := minInt(listWidthFull, avail)
		inner := maxInt(0, listWidth-tabsPadding*2)
		for i := range widths {
			if widths[i] > inner {
				widths[i] = inner
			}
		}
		return widths, listWidth, t.tabListHeight()
	}
	listWidth := minInt(listWidthFull, avail)
	if listWidth < listWidthFull && len(widths) > 0 {
		// Share narrow strips. If even compact tabs cannot fit, keep the selection in view.
		inner := maxInt(0, listWidth-2*tabsPadding)
		count := minInt(len(widths), maxInt(1, (inner+tabsGap)/(tabsMinWidth/2+tabsGap)))
		first := maxInt(0, minInt(t.SelectedIndex-count/2, len(widths)-count))
		space := inner - (count-1)*tabsGap
		for i := range widths {
			widths[i] = 0
			if i >= first && i < first+count {
				widths[i] = space / count
				if i-first < space%count {
					widths[i]++
				}
			}
		}
	}
	return widths, listWidth, t.tabListHeight()
}

func (t *AetherTabs) tabRect(index int, widths []int) Rect {
	tabHeight := t.theme().Density.ControlHeight() - tabsPadding*2
	if t.Orientation == OrientationVertical {
		y := ControlChrome + tabsPadding
		if index > 0 {
			y += index * (tabHeight + tabsGap)
		}
		return Rect{ControlChrome + tabsPadding, y, widths[index], tabHeight}
	}
	x := ControlChrome + tabsPadding
	for i := 0; i < index && i < len(widths); i++ {
		if widths[i] > 0 {
			x += widths[i] + tabsGap
		}
	}
	return Rect{x, ControlChrome + tabsPadding, widths[index], tabHeight}
}

// TabIndexAt returns the tab hit-tested at local coordinates (x, y), or -1.
func (t *AetherTabs) TabIndexAt(x, y int) int {
	if len(t.Labels) == 0 || t.Rect.W <= 0 || t.Rect.H <= 0 {
		return -1
	}
	widths, listWidth, listHeight := t.layoutGeometry(t.Rect.W)
	if x < ControlChrome || x > ControlChrome+listWidth ||
		y < ControlChrome || y > ControlChrome+listHeight ||
		x > t.Rect.W || y > t.Rect.H {
		return -1
	}
	for i := range t.Labels {
		r := t.tabRect(i, widths)
		if x >= r.X && x < r.X+r.W && y >= r.Y && y < r.Y+r.H {
			return i
		}
	}
	return -1
}

func (t *AetherTabs) PreferredSize() (int, int) {
	_, listWidth := t.tabWidths()
	return listWidth + ControlChrome*2, t.tabListHeight() + ControlChrome*2
}

func (t *AetherTabs) Draw(dst *image.NRGBA) {
	if dst == nil || len(t.Labels) == 0 {
		return
	}
	if t.Rect.W <= 0 || t.Rect.H <= 0 {
		w, h := t.PreferredSize()
		t.Rect.W, t.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, t.Rect.W, t.Rect.H))
	t.paintContent(layer)
	if t.Disabled {
		compositeLayerAlpha(dst, t.Rect, layer, disabledAlpha)
	} else {
		compositeLayer(dst, t.Rect, layer)
	}
}

func (t *AetherTabs) paintContent(g *image.NRGBA) {
	if len(t.Labels) == 0 {
		return
	}
	style := t.ResolveSurfaceStyle()
	palette := t.Palette()
	theme := t.theme()
	mode := theme.ThemeMode
	radius := float64(t.EffectiveRadius(ShapeControl))
	listHeight := t.tabListHeight()
	tabHeight := theme.Density.ControlHeight() - tabsPadding*2
	widths, listWidth, _ := t.layoutGeometry(t.Rect.W)
	if listWidth <= 0 {
		return
	}
	listShape := Rect{ControlChrome, ControlChrome, listWidth, listHeight}
	if t.EffectiveContainerMode() == ContainerOn {
		PaintSoftShadow(g, listShape, radius, ShadowDirectional(mode))
		PaintGlassSurface(g, listShape, radius, theme, style,
			palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
			style.FillOpacity, true)
	}

	tabRadius := math.Min(float64(t.EffectiveRadius(ShapeMicro)), float64(tabHeight)/2.0)
	focusIndex := -1
	if t.SelectedIndex >= 0 && t.SelectedIndex < len(t.Labels) {
		focusIndex = t.SelectedIndex
	} else if t.HoverIndex >= 0 && t.HoverIndex < len(t.Labels) {
		focusIndex = t.HoverIndex
	}
	primary := palette.Color(ColorPrimary)
	textColor := palette.Color(ColorText)
	muted := palette.Color(ColorMuted)
	progress := clamp01(t.SelectionProgress)
	for i, label := range t.Labels {
		rect := t.tabRect(i, widths)
		if rect.W <= 0 {
			continue
		}
		padding := tabsHorizontalPadding
		if t.Orientation == OrientationHorizontal && rect.W < t.tabWidth(i) {
			padding = tabsPadding
		}
		displayLabel := fitTextWidth(label, RoleControl.Size(), maxInt(0, rect.W-2*padding))
		selected := i == t.SelectedIndex
		hovered := !t.Disabled && i == t.HoverIndex && !selected
		pressed := !t.Disabled && i == t.PressedIndex
		if hovered || pressed {
			overlay := style.HoverOpacity
			if pressed {
				overlay = style.PressedOverlayOpacity()
			}
			tabMask := RoundedMask(rect.W, rect.H, tabRadius)
			drawMaskedUniform(g, rect, WithAlpha(palette.Color(ColorMist), overlay), tabMask)
		}
		if selected {
			scale := tabsSelectedScaleStart + (1.0-tabsSelectedScaleStart)*progress
			selectedRect := scaleRectAroundCenter(rect, scale)
			temp := image.NewNRGBA(image.Rect(0, 0, t.Rect.W, t.Rect.H))
			PaintSoftShadow(temp, selectedRect, tabRadius, Shadows(mode)[0])
			PaintGlassSurface(temp, selectedRect, tabRadius, theme, style,
				palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
				style.FillOpacity, true)
			compositeLayerAlpha(g, Rect{0, 0, t.Rect.W, t.Rect.H}, temp, progress)

			lineW := int(math.Round(float64(tabsUnderlineWidth) *
				(tabsUnderlineScaleStart + (1.0-tabsUnderlineScaleStart)*progress)))
			if maxLine := maxInt(2, rect.W-4); lineW > maxLine {
				lineW = maxLine
			}
			if lineW < 1 {
				lineW = 1
			}
			lineX := rect.X + (rect.W-lineW)/2
			lineY := rect.Y + rect.H - tabsUnderlineHeight - tabsUnderlineBottom
			lineRect := Rect{lineX, lineY, lineW, tabsUnderlineHeight}
			drawMaskedUniform(g, lineRect, WithAlpha(primary, progress),
				RoundedMask(lineW, tabsUnderlineHeight, float64(tabsUnderlineHeight)/2.0))

			selectedText := Mix(muted, textColor, progress)
			DrawTextCentered(g, displayLabel, RoleControl.Size(), selectedText, rect, true)
		} else {
			color := muted
			if hovered {
				color = textColor
			}
			DrawTextCentered(g, displayLabel, RoleControl.Size(), color, rect, true)
		}
	}
	if t.ShowFocusRing && focusIndex >= 0 {
		focusRect := t.tabRect(focusIndex, widths)
		focusRect.H = tabHeight
		PaintFocusRing(g, focusRect, tabRadius, primary, theme)
	}
}
