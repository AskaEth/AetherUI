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

// Field metrics mirror the JVM input controls and tokens.spacing.
const (
	// tokens.spacing[6] * 5 (48 * 5 = 240): default preferred field width.
	fieldPreferredWidth = 240 // tokens.spacing[6] * 5
	// tokens.spacing[2] = 12: horizontal text padding.
	inputHorizontalPadding = 12 // tokens.spacing[2]
	// tokens.spacing[2] = 12: vertical text padding in multi-line areas.
	textAreaVerticalPadding = 12 // tokens.spacing[2]
	// Web .ae-textarea min-height: control height × 2.5.
	textAreaMinHeightFactor = 2.5
	// Default visible rows before scrolling.
	textAreaDefaultRows = 3
)

// Select metrics mirror the Web menu and JVM option selector.
const (
	// Web .ae-menu > button min-height 36 px.
	selectRowHeight = 36
	// Web .ae-menu padding 6 px.
	selectMenuPadding = 6
	// tokens.spacing[6] * 4 (48 * 4 = 192): menu min-width.
	selectMenuMinWidth = 192 // tokens.spacing[6] * 4
	// Web .ae-menu max-height 320 px.
	selectMaxMenuHeight = 320
	// tokens.spacing[2] = 12: right inset for option text.
	selectItemRightPadding = 12 // tokens.spacing[2]
	// tokens.spacing[2] + tokens.spacing[1] (12 + 8 = 20): option text left inset.
	selectTextLeftInset = 20 // tokens.spacing[2] + tokens.spacing[1]
	// tokens.spacing[0] = 4: selected accent bar inset from row left.
	selectSelectedBarInset = 4 // tokens.spacing[0]
	// Web selected accent bar width 3 px.
	selectSelectedBarWidth = 3
	// tokens.spacing[4] = 24: selected accent bar height.
	selectSelectedBarHeight = 24 // tokens.spacing[4]
	// Chevron bounding width in logical units.
	selectChevronWidth = 10.0
	// Chevron bounding height in logical units.
	selectChevronHeight = 6.0
	// Chevron stroke width.
	selectChevronStroke = 1.8
	// Web menu closed transform scale start 0.98.
	selectMenuScaleStart = 0.98
	// Web menu closed translateY offset -4 px.
	selectMenuOffsetY = 4.0
	// Disabled option text alpha.
	selectDisabledOptionAlpha = 0.6
	// Soft primary tint over the selected option row.
	selectSelectedRowTintAlpha = 0.10
	// Hover overlay multiplier so the highlighted row stays legible on frosted glass.
	selectHoverOverlayScale = 1.5
)

// fitTextWidth truncates text to the rune count that fits maxWidth using the bitmap font.
func fitTextWidth(text string, size, maxWidth int) string {
	if text == "" || maxWidth <= 0 {
		return ""
	}
	scale := textScale(size)
	maxCount := (maxWidth/scale + 1) / 6
	if maxCount <= 0 {
		return ""
	}
	runes := []rune(text)
	if len(runes) > maxCount {
		return string(runes[:maxCount])
	}
	return text
}

// paintFieldSurface paints the shared single-line control chrome: directional shadow,
// focus shadow and glass surface with invalid and hover feedback. No border or inner shadow.
func paintFieldSurface(g *image.NRGBA, rect Rect, c *Component, hovered, pressed, focusVisible, invalid bool) (Rect, SurfaceStyle, Palette, *Theme, color.NRGBA) {
	style := c.ResolveSurfaceStyle()
	palette := c.Palette()
	theme := c.theme()
	mode := theme.ThemeMode
	radius := float64(c.EffectiveRadius(ShapeControl))
	shape := rect.Inset(ControlChrome)
	if shape.W <= 0 || shape.H <= 0 {
		return shape, style, palette, theme, palette.Color(ColorAccent)
	}
	accent := palette.Color(ColorAccent)
	if invalid {
		accent = palette.Color(ColorDanger)
	}

	directional := ShadowDirectional(mode)
	if pressed {
		directional = ShadowSpec{directional.X, directional.Y * 0.55, directional.Blur * 0.75,
			directional.Spread, directional.Opacity * 0.8, directional.Color}
	} else if hovered {
		directional = ShadowSpec{directional.X, directional.Y, directional.Blur + 1,
			directional.Spread, math.Min(1.0, directional.Opacity*1.25), directional.Color}
	}
	if focusVisible {
		directional = ShadowSpec{directional.X, directional.Y + 1, directional.Blur + 2,
			directional.Spread, math.Min(1.0, directional.Opacity*1.25), directional.Color}
	}
	PaintSoftShadow(g, shape, radius, directional)
	if focusVisible {
		PaintFocusShadow(g, shape, radius, accent)
	}

	var base, tint, pair color.NRGBA
	if invalid {
		base = palette.Color(ColorDangerSoft)
		tint = base
		pair = base
	} else {
		base = palette.Color(ColorSurface)
		tint = palette.Color(ColorMist)
		pair = palette.Color(ColorPeach)
	}
	PaintGlassSurface(g, shape, radius, theme, style, base, tint, pair, style.FillOpacity, true)
	if hovered || pressed {
		overlay := style.HoverOpacity
		if pressed {
			overlay = style.PressedOverlayOpacity()
		}
		mask := RoundedMask(shape.W, shape.H, radius)
		drawMaskedUniform(g, shape, WithAlpha(palette.Color(ColorMist), overlay), mask)
	}
	return shape, style, palette, theme, accent
}

// AetherTextField is a single-line input surface with placeholder, value, hover, focus,
// invalid and disabled states. Hosts edit the Text field and draw the caret themselves.
type AetherTextField struct {
	Component
	Placeholder   string
	Text          string
	Hovered       bool
	Pressed       bool
	Disabled      bool
	ShowFocusRing bool
	Invalid       bool
	Rect          Rect
}

func NewTextField(theme *Theme, placeholder string) *AetherTextField {
	return &AetherTextField{Component: NewComponent(theme), Placeholder: placeholder}
}

func (f *AetherTextField) PreferredSize() (int, int) {
	return fieldPreferredWidth, f.theme().Density.ControlHeight() + ControlChrome*2
}

func (f *AetherTextField) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if f.Rect.W <= 0 || f.Rect.H <= 0 {
		w, h := f.PreferredSize()
		f.Rect.W, f.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, f.Rect.W, f.Rect.H))
	f.paintContent(layer)
	if f.Disabled {
		compositeLayerAlpha(dst, f.Rect, layer, disabledAlpha)
	} else {
		compositeLayer(dst, f.Rect, layer)
	}
}

func (f *AetherTextField) paintContent(g *image.NRGBA) {
	local := Rect{0, 0, f.Rect.W, f.Rect.H}
	shape, _, palette, _, accent := paintFieldSurface(g, local, &f.Component,
		f.Hovered, f.Pressed, f.ShowFocusRing, f.Invalid)
	if shape.W <= 0 || shape.H <= 0 {
		return
	}
	display := f.Text
	textColor := palette.Color(ColorText)
	if display == "" {
		display = f.Placeholder
		textColor = palette.Color(ColorMuted)
	}
	textRect := Rect{shape.X + inputHorizontalPadding, shape.Y,
		maxInt(0, shape.W-inputHorizontalPadding*2), shape.H}
	if display != "" && textRect.W > 0 {
		DrawTextLeft(g, fitTextWidth(display, RoleControl.Size(), textRect.W),
			RoleControl.Size(), textColor, textRect.X, textRect, true)
	}
	if f.ShowFocusRing {
		PaintFocusRing(g, shape, float64(f.EffectiveRadius(ShapeControl)), accent)
	}
}

// AetherTextArea is a multi-line input surface with placeholder, newline-separated text,
// hover, focus, invalid and disabled states. Hosts own scrolling and text editing.
type AetherTextArea struct {
	Component
	Placeholder   string
	Text          string
	Rows          int
	Hovered       bool
	Pressed       bool
	Disabled      bool
	ShowFocusRing bool
	Invalid       bool
	Rect          Rect
}

func NewTextArea(theme *Theme, placeholder string) *AetherTextArea {
	return &AetherTextArea{
		Component:   NewComponent(theme),
		Placeholder: placeholder,
		Rows:        textAreaDefaultRows,
	}
}

func (a *AetherTextArea) effectiveRows() int {
	if a.Rows <= 0 {
		return textAreaDefaultRows
	}
	return a.Rows
}

func (a *AetherTextArea) PreferredSize() (int, int) {
	minContent := int(math.Round(float64(a.theme().Density.ControlHeight()) * textAreaMinHeightFactor))
	content := maxInt(minContent,
		a.effectiveRows()*RoleControl.LineHeight()+textAreaVerticalPadding*2)
	return fieldPreferredWidth, content + ControlChrome*2
}

func (a *AetherTextArea) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if a.Rect.W <= 0 || a.Rect.H <= 0 {
		w, h := a.PreferredSize()
		a.Rect.W, a.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, a.Rect.W, a.Rect.H))
	a.paintContent(layer)
	if a.Disabled {
		compositeLayerAlpha(dst, a.Rect, layer, disabledAlpha)
	} else {
		compositeLayer(dst, a.Rect, layer)
	}
}

func (a *AetherTextArea) paintContent(g *image.NRGBA) {
	local := Rect{0, 0, a.Rect.W, a.Rect.H}
	shape, _, palette, _, accent := paintFieldSurface(g, local, &a.Component,
		a.Hovered, a.Pressed, a.ShowFocusRing, a.Invalid)
	if shape.W <= 0 || shape.H <= 0 {
		return
	}
	lineHeight := RoleControl.LineHeight()
	textX := shape.X + inputHorizontalPadding
	textW := maxInt(0, shape.W-inputHorizontalPadding*2)
	contentBottom := shape.Y + shape.H - textAreaVerticalPadding
	cursorY := shape.Y + textAreaVerticalPadding

	if a.Text == "" {
		if a.Placeholder != "" && textW > 0 {
			lineRect := Rect{textX, cursorY, textW, lineHeight}
			DrawTextLeft(g, fitTextWidth(a.Placeholder, RoleControl.Size(), textW),
				RoleControl.Size(), palette.Color(ColorMuted), textX, lineRect, true)
		}
	} else {
		for _, line := range strings.Split(a.Text, "\n") {
			if cursorY+lineHeight > contentBottom+lineHeight/2 {
				break
			}
			lineRect := Rect{textX, cursorY, textW, lineHeight}
			if line != "" && textW > 0 {
				DrawTextLeft(g, fitTextWidth(line, RoleControl.Size(), textW),
					RoleControl.Size(), palette.Color(ColorText), textX, lineRect, true)
			}
			cursorY += lineHeight
		}
	}
	if a.ShowFocusRing {
		PaintFocusRing(g, shape, float64(a.EffectiveRadius(ShapeControl)), accent)
	}
}

// SelectOption is one entry in an AetherSelect dropdown.
type SelectOption struct {
	Label    string
	Disabled bool
}

// AetherSelect is a native-painted option selector: a frosted closed field with a chevron
// and a separate dropdown list painted by DrawMenu so hosts can position it as an overlay.
// Supports placeholder, selected/highlighted items, open transition progress, keyboard
// highlight helpers and local surface/radius/transparency overrides.
type AetherSelect struct {
	Component
	Placeholder      string
	Options          []SelectOption
	SelectedIndex    int
	HighlightedIndex int
	Open             bool
	OpenProgress     float64
	Hovered          bool
	Pressed          bool
	Disabled         bool
	ShowFocusRing    bool
	Rect             Rect
	MenuRect         Rect
}

func NewSelect(theme *Theme, placeholder string) *AetherSelect {
	return &AetherSelect{
		Component:        NewComponent(theme),
		Placeholder:      placeholder,
		SelectedIndex:    -1,
		HighlightedIndex: -1,
	}
}

func (s *AetherSelect) AddOption(label string) int {
	return s.addOption(SelectOption{Label: label})
}

func (s *AetherSelect) AddOptionWithEnabled(label string, enabled bool) int {
	return s.addOption(SelectOption{Label: label, Disabled: !enabled})
}

func (s *AetherSelect) AddDisabledOption(label string) int {
	return s.addOption(SelectOption{Label: label, Disabled: true})
}

func (s *AetherSelect) addOption(option SelectOption) int {
	s.Options = append(s.Options, option)
	return len(s.Options) - 1
}

func (s *AetherSelect) OptionCount() int { return len(s.Options) }

func (s *AetherSelect) OptionLabel(index int) string {
	if index < 0 || index >= len(s.Options) {
		return ""
	}
	return s.Options[index].Label
}

func (s *AetherSelect) optionEnabled(index int) bool {
	if index < 0 || index >= len(s.Options) {
		return false
	}
	return !s.Options[index].Disabled
}

func (s *AetherSelect) SelectIndex(index int) bool {
	if !s.optionEnabled(index) {
		return false
	}
	s.SelectedIndex = index
	return true
}

func (s *AetherSelect) ClearSelection() { s.SelectedIndex = -1 }

func (s *AetherSelect) SelectedLabel() string { return s.OptionLabel(s.SelectedIndex) }

func (s *AetherSelect) SetHighlightedIndex(index int) {
	if index >= 0 && index < len(s.Options) && !s.Options[index].Disabled {
		s.HighlightedIndex = index
		return
	}
	s.HighlightedIndex = -1
}

func (s *AetherSelect) SetOpen(open bool) {
	if open && s.Disabled {
		return
	}
	s.Open = open
	if open {
		s.OpenProgress = 1.0
	} else {
		s.OpenProgress = 0.0
	}
}

func (s *AetherSelect) ToggleOpen() {
	if s.Disabled {
		return
	}
	s.SetOpen(!s.Open)
}

func (s *AetherSelect) OpenList()  { s.SetOpen(true) }
func (s *AetherSelect) CloseList() { s.SetOpen(false) }

func (s *AetherSelect) SetOpenProgress(progress float64) {
	s.OpenProgress = clamp01(progress)
}

func (s *AetherSelect) HighlightFirst() {
	if s.Disabled {
		return
	}
	for i := range s.Options {
		if !s.Options[i].Disabled {
			s.HighlightedIndex = i
			return
		}
	}
}

func (s *AetherSelect) HighlightLast() {
	if s.Disabled {
		return
	}
	for i := len(s.Options) - 1; i >= 0; i-- {
		if !s.Options[i].Disabled {
			s.HighlightedIndex = i
			return
		}
	}
}

func (s *AetherSelect) MoveHighlight(delta int) {
	if s.Disabled || len(s.Options) == 0 || delta == 0 {
		return
	}
	step := 1
	count := delta
	if count < 0 {
		step = -1
		count = -count
	}
	idx := s.HighlightedIndex
	if idx < 0 || idx >= len(s.Options) {
		if s.SelectedIndex >= 0 && s.SelectedIndex < len(s.Options) {
			idx = s.SelectedIndex
		} else if step > 0 {
			idx = -1
		} else {
			idx = len(s.Options)
		}
	}
	n := len(s.Options)
	for move := 0; move < count; move++ {
		for tries := 0; tries < n; tries++ {
			idx = (idx + step + n) % n
			if !s.Options[idx].Disabled {
				s.HighlightedIndex = idx
				return
			}
		}
	}
}

func (s *AetherSelect) CommitHighlighted() bool {
	if s.Disabled || !s.optionEnabled(s.HighlightedIndex) {
		return false
	}
	s.SelectedIndex = s.HighlightedIndex
	s.Open = false
	s.OpenProgress = 0.0
	return true
}

func (s *AetherSelect) PreferredSize() (int, int) {
	textWidth := 0
	for _, option := range s.Options {
		if w, _ := MeasureText(option.Label, RoleControl.Size()); w > textWidth {
			textWidth = w
		}
	}
	if s.Placeholder != "" {
		if w, _ := MeasureText(s.Placeholder, RoleControl.Size()); w > textWidth {
			textWidth = w
		}
	}
	contentWidth := maxInt(fieldPreferredWidth,
		textWidth+inputHorizontalPadding*2+int(math.Ceil(selectChevronWidth))+
			Spacing[2]+ControlChrome*2)
	return contentWidth, s.theme().Density.ControlHeight() + ControlChrome*2
}

func (s *AetherSelect) maxVisibleRows() int {
	rows := (selectMaxMenuHeight - selectMenuPadding*2) / selectRowHeight
	if rows < 1 {
		rows = 1
	}
	return rows
}

func (s *AetherSelect) visibleRowCount() int {
	rows := s.maxVisibleRows()
	if len(s.Options) < rows {
		rows = len(s.Options)
	}
	if rows < 1 {
		rows = 1
	}
	return rows
}

func (s *AetherSelect) MenuPreferredSize() (int, int) {
	maxText := 0
	for _, option := range s.Options {
		if w, _ := MeasureText(option.Label, RoleControl.Size()); w > maxText {
			maxText = w
		}
	}
	selectVisualWidth := 0
	if s.Rect.W > ControlChrome*2 {
		selectVisualWidth = s.Rect.W - ControlChrome*2
	}
	visualWidth := maxInt(selectMenuMinWidth, selectVisualWidth)
	visualWidth = maxInt(visualWidth,
		maxText+selectMenuPadding*2+selectTextLeftInset+selectItemRightPadding)
	rows := s.visibleRowCount()
	visualHeight := minInt(selectMaxMenuHeight, rows*selectRowHeight+selectMenuPadding*2)
	return visualWidth + ControlChrome*2, visualHeight + ControlChrome*2
}

func (s *AetherSelect) effectiveOpenProgress() float64 {
	if !s.Open && s.OpenProgress <= 0 {
		return 0
	}
	progress := clamp01(s.OpenProgress)
	if progress <= 0 && s.Open {
		progress = 1.0
	}
	return progress
}

func (s *AetherSelect) Draw(dst *image.NRGBA) {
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

func (s *AetherSelect) paintContent(g *image.NRGBA) {
	local := Rect{0, 0, s.Rect.W, s.Rect.H}
	shape, _, palette, _, accent := paintFieldSurface(g, local, &s.Component,
		s.Hovered, s.Pressed, s.ShowFocusRing, false)
	if shape.W <= 0 || shape.H <= 0 {
		return
	}
	hasValue := s.SelectedIndex >= 0 && s.SelectedIndex < len(s.Options)
	display := s.Placeholder
	textColor := palette.Color(ColorMuted)
	if hasValue {
		display = s.Options[s.SelectedIndex].Label
		textColor = palette.Color(ColorText)
	}
	maxTextWidth := shape.W - inputHorizontalPadding*2 - int(math.Ceil(selectChevronWidth)) - Spacing[2]
	if display != "" && maxTextWidth > 0 {
		textRect := Rect{shape.X + inputHorizontalPadding, shape.Y, maxTextWidth, shape.H}
		DrawTextLeft(g, fitTextWidth(display, RoleControl.Size(), maxTextWidth),
			RoleControl.Size(), textColor, textRect.X, textRect, true)
	}

	openProgress := clamp01(s.OpenProgress)
	cx := float64(shape.X+shape.W-inputHorizontalPadding) - selectChevronWidth/2.0
	cy := float64(shape.Y) + float64(shape.H)/2.0
	angle := math.Pi * openProgress
	halfW := selectChevronWidth / 2.0
	halfH := selectChevronHeight / 2.0
	rotate := func(x, y float64) (float64, float64) {
		cosA, sinA := math.Cos(angle), math.Sin(angle)
		return cx + x*cosA - y*sinA, cy + x*sinA + y*cosA
	}
	x1, y1 := rotate(-halfW, -halfH)
	x2, y2 := rotate(0, halfH)
	x3, y3 := rotate(halfW, -halfH)
	chevronColor := palette.Color(ColorMuted)
	if s.ShowFocusRing || openProgress > 0 {
		chevronColor = palette.Color(ColorPrimary)
	}
	paintCapsuleLine(g, x1, y1, x2, y2, selectChevronStroke, chevronColor, 1.0)
	paintCapsuleLine(g, x2, y2, x3, y3, selectChevronStroke, chevronColor, 1.0)

	if s.ShowFocusRing {
		PaintFocusRing(g, shape, float64(s.EffectiveRadius(ShapeControl)), accent)
	}
}

// MenuBounds returns the dropdown menu rectangle, defaulting below the closed field.
func (s *AetherSelect) MenuBounds() Rect {
	if s.MenuRect.W > 0 && s.MenuRect.H > 0 {
		return s.MenuRect
	}
	w, h := s.MenuPreferredSize()
	x := s.Rect.X
	y := s.Rect.Y + s.Rect.H
	if s.Rect.W > 0 {
		w = maxInt(w, s.Rect.W)
	}
	return Rect{x, y, w, h}
}

func (s *AetherSelect) DrawMenu(dst *image.NRGBA) {
	if dst == nil || len(s.Options) == 0 {
		return
	}
	progress := s.effectiveOpenProgress()
	if progress <= 0 {
		return
	}
	menu := s.MenuBounds()
	if menu.W <= 0 || menu.H <= 0 {
		return
	}
	layer := image.NewNRGBA(image.Rect(0, 0, menu.W, menu.H))
	style := s.ResolveSurfaceStyle()
	palette := s.Palette()
	theme := s.theme()
	mode := theme.ThemeMode
	radius := float64(s.EffectiveRadius(ShapeControl))
	shape := (Rect{0, 0, menu.W, menu.H}).Inset(ControlChrome)
	if shape.W <= 0 || shape.H <= 0 {
		return
	}
	PaintShadows(layer, shape, radius, ShadowsFloat(mode))
	PaintGlassSurface(layer, shape, radius, theme, style,
		palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
		style.FillOpacity, true)

	rowsVisible := s.visibleRowCount()
	startRow := 0
	focusIndex := s.HighlightedIndex
	if focusIndex < 0 {
		focusIndex = s.SelectedIndex
	}
	if focusIndex >= rowsVisible {
		startRow = focusIndex - rowsVisible + 1
	}
	if startRow+rowsVisible > len(s.Options) {
		startRow = maxInt(0, len(s.Options)-rowsVisible)
	}
	rowX := shape.X + selectMenuPadding
	rowWidth := maxInt(0, shape.W-selectMenuPadding*2)
	rowRadius := math.Min(float64(s.EffectiveRadius(ShapeMicro)), float64(selectRowHeight)/2.0)
	hoverAlpha := math.Min(1.0, style.HoverOpacity*selectHoverOverlayScale)
	for row := 0; row < rowsVisible; row++ {
		i := startRow + row
		if i >= len(s.Options) {
			break
		}
		option := s.Options[i]
		rowY := shape.Y + selectMenuPadding + row*selectRowHeight
		rowRect := Rect{rowX, rowY, rowWidth, selectRowHeight}
		if rowWidth <= 0 {
			continue
		}
		rowMask := RoundedMask(rowRect.W, rowRect.H, rowRadius)
		selected := i == s.SelectedIndex
		highlighted := i == s.HighlightedIndex && !option.Disabled
		if selected {
			drawMaskedUniform(layer, rowRect,
				WithAlpha(palette.Color(ColorPrimary), selectSelectedRowTintAlpha), rowMask)
		}
		if highlighted {
			drawMaskedUniform(layer, rowRect,
				WithAlpha(palette.Color(ColorMist), hoverAlpha), rowMask)
		}
		if selected {
			barY := rowY + (selectRowHeight-selectSelectedBarHeight)/2
			bar := Rect{rowX + selectSelectedBarInset, barY,
				selectSelectedBarWidth, selectSelectedBarHeight}
			drawMaskedUniform(layer, bar, palette.Color(ColorPrimary),
				RoundedMask(bar.W, bar.H, float64(selectSelectedBarWidth)/2.0))
		}
		var textColor color.NRGBA
		switch {
		case option.Disabled:
			textColor = WithAlpha(palette.Color(ColorMuted), selectDisabledOptionAlpha)
		case selected:
			textColor = palette.Color(ColorPrimary)
		default:
			textColor = palette.Color(ColorText)
		}
		textX := rowX + selectTextLeftInset
		textW := maxInt(0, rowWidth-selectTextLeftInset-selectItemRightPadding)
		if textW > 0 && option.Label != "" {
			DrawTextLeft(layer, fitTextWidth(option.Label, RoleControl.Size(), textW),
				RoleControl.Size(), textColor, textX,
				Rect{rowX, rowY, rowWidth, selectRowHeight}, true)
		}
	}

	alpha := progress
	if s.Disabled {
		alpha *= disabledAlpha
	}
	offsetY := -int(math.Round(selectMenuOffsetY * (1.0 - progress)))
	dest := Rect{menu.X, menu.Y + offsetY, menu.W, menu.H}
	compositeLayerAlpha(dst, dest, layer, alpha)
}
