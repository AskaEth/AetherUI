// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"image/color"
	"math"
)

// Menu metrics mirror the Web .ae-menu overlay and the shared select menu values.
const (
	// tokens.spacing[6] * 4 (48 * 4 = 192): menu min-width.
	menuDefaultMinWidth = 192 // tokens.spacing[6] * 4
	// Web .ae-menu > button min-height 36 px.
	menuDefaultRowHeight = 36
	// Web .ae-menu padding 6 px.
	menuDefaultPadding = 6
	// Web .ae-menu max-height 320 px.
	menuDefaultMaxHeight = 320
	// tokens.spacing[2] = 12: right inset for item text.
	menuItemRightPadding = 12 // tokens.spacing[2]
	// tokens.spacing[2] + tokens.spacing[1] (12 + 8 = 20): item text left inset.
	menuItemLeftInset = 20 // tokens.spacing[2] + tokens.spacing[1]
	// tokens.spacing[0] = 4: selected accent bar inset from row left.
	menuSelectedBarInset = 4 // tokens.spacing[0]
	// Web selected accent bar width 3 px.
	menuSelectedBarWidth = 3
	// tokens.spacing[4] = 24: selected accent bar height.
	menuSelectedBarHeight = 24 // tokens.spacing[4]
	// Disabled item text alpha.
	menuDisabledItemAlpha = 0.6
	// Soft primary tint over the selected option row.
	menuSelectedRowTintAlpha = 0.10
	// Hover overlay multiplier so highlighted rows stay legible on frosted glass.
	menuHoverOverlayScale = 1.5
	// Web .ae-menu closed transform scale start 0.98.
	menuScaleStart = 0.98
	// Web .ae-menu closed translateY offset -4 px.
	menuOffsetY = 4.0
)

// MenuItem is one entry in an AetherMenu.
type MenuItem struct {
	Label    string
	Disabled bool
}

// AetherMenu is a vertical floating menu list with its own surface (float shadow +
// frosted glass) that is never controlled by ContainerMode. It supports disabled items,
// hover, keyboard focus and selected indices, minimum width, row height, padding and a
// maximum height with automatic visible-row scrolling around the active item.
type AetherMenu struct {
	Component
	Items         []MenuItem
	MinWidth      int
	RowHeight     int
	Padding       int
	MaxHeight     int
	SelectedIndex int
	HoverIndex    int
	FocusIndex    int
	ShowFocusRing bool
	Disabled      bool
	Open          bool
	OpenProgress  float64
	Rect          Rect
}

func NewMenu(theme *Theme) *AetherMenu {
	return &AetherMenu{
		Component:     NewComponent(theme),
		MinWidth:      menuDefaultMinWidth,
		RowHeight:     menuDefaultRowHeight,
		Padding:       menuDefaultPadding,
		MaxHeight:     menuDefaultMaxHeight,
		SelectedIndex: -1,
		HoverIndex:    -1,
		FocusIndex:    -1,
		Open:          true,
		OpenProgress:  1.0,
	}
}

func (m *AetherMenu) AddItem(label string) int {
	m.Items = append(m.Items, MenuItem{Label: label})
	return len(m.Items) - 1
}

func (m *AetherMenu) AddDisabledItem(label string) int {
	m.Items = append(m.Items, MenuItem{Label: label, Disabled: true})
	return len(m.Items) - 1
}

func (m *AetherMenu) ItemCount() int { return len(m.Items) }

func (m *AetherMenu) ItemLabel(index int) string {
	if index < 0 || index >= len(m.Items) {
		return ""
	}
	return m.Items[index].Label
}

func (m *AetherMenu) ItemDisabled(index int) bool {
	if index < 0 || index >= len(m.Items) {
		return false
	}
	return m.Items[index].Disabled
}

func (m *AetherMenu) itemEnabled(index int) bool {
	return index >= 0 && index < len(m.Items) && !m.Items[index].Disabled
}

func (m *AetherMenu) Select(index int) bool {
	if m.Disabled || !m.itemEnabled(index) {
		return false
	}
	m.SelectedIndex = index
	return true
}

func (m *AetherMenu) ClearSelection() { m.SelectedIndex = -1 }

func (m *AetherMenu) SelectedLabel() string {
	if m.SelectedIndex < 0 || m.SelectedIndex >= len(m.Items) {
		return ""
	}
	return m.Items[m.SelectedIndex].Label
}

func (m *AetherMenu) SetHoveredIndex(index int) {
	if m.itemEnabled(index) {
		m.HoverIndex = index
		return
	}
	m.HoverIndex = -1
}

func (m *AetherMenu) SetFocusIndex(index int) {
	if m.itemEnabled(index) {
		m.FocusIndex = index
		return
	}
	m.FocusIndex = -1
}

func (m *AetherMenu) FocusFirst() {
	if m.Disabled {
		return
	}
	for i := range m.Items {
		if !m.Items[i].Disabled {
			m.FocusIndex = i
			return
		}
	}
}

func (m *AetherMenu) FocusLast() {
	if m.Disabled {
		return
	}
	for i := len(m.Items) - 1; i >= 0; i-- {
		if !m.Items[i].Disabled {
			m.FocusIndex = i
			return
		}
	}
}

// MoveFocus moves keyboard focus by delta, wrapping and skipping disabled items.
func (m *AetherMenu) MoveFocus(delta int) {
	if m.Disabled || len(m.Items) == 0 || delta == 0 {
		return
	}
	step := 1
	count := delta
	if count < 0 {
		step = -1
		count = -count
	}
	idx := m.FocusIndex
	if idx < 0 || idx >= len(m.Items) {
		if m.SelectedIndex >= 0 && m.SelectedIndex < len(m.Items) {
			idx = m.SelectedIndex
		} else if step > 0 {
			idx = -1
		} else {
			idx = len(m.Items)
		}
	}
	n := len(m.Items)
	for move := 0; move < count; move++ {
		for tries := 0; tries < n; tries++ {
			idx = (idx + step + n) % n
			if !m.Items[idx].Disabled {
				m.FocusIndex = idx
				return
			}
		}
	}
}

func (m *AetherMenu) SetOpen(open bool) {
	if open && m.Disabled {
		return
	}
	m.Open = open
	if open {
		m.OpenProgress = 1.0
	} else {
		m.OpenProgress = 0.0
	}
}

func (m *AetherMenu) ToggleOpen() {
	if m.Disabled {
		return
	}
	m.SetOpen(!m.Open)
}

func (m *AetherMenu) Show() { m.SetOpen(true) }
func (m *AetherMenu) Hide() { m.SetOpen(false) }

func (m *AetherMenu) SetOpenProgress(progress float64) {
	m.OpenProgress = clamp01(progress)
}

func (m *AetherMenu) effectiveOpenProgress() float64 {
	if !m.Open && m.OpenProgress <= 0 {
		return 0
	}
	progress := clamp01(m.OpenProgress)
	if progress <= 0 && m.Open {
		progress = 1.0
	}
	return progress
}

func (m *AetherMenu) effectiveMinWidth() int {
	if m.MinWidth <= 0 {
		return menuDefaultMinWidth
	}
	return m.MinWidth
}

func (m *AetherMenu) effectiveRowHeight() int {
	if m.RowHeight <= 0 {
		return menuDefaultRowHeight
	}
	return m.RowHeight
}

func (m *AetherMenu) effectivePadding() int {
	if m.Padding <= 0 {
		return menuDefaultPadding
	}
	return m.Padding
}

func (m *AetherMenu) effectiveMaxHeight() int {
	if m.MaxHeight <= 0 {
		return menuDefaultMaxHeight
	}
	return m.MaxHeight
}

func (m *AetherMenu) maxVisibleRows() int {
	rows := (m.effectiveMaxHeight() - m.effectivePadding()*2) / m.effectiveRowHeight()
	if rows < 1 {
		rows = 1
	}
	return rows
}

func (m *AetherMenu) visibleRowCount() int {
	rows := m.maxVisibleRows()
	if len(m.Items) < rows {
		rows = len(m.Items)
	}
	if rows < 1 {
		rows = 0
	}
	return rows
}

func (m *AetherMenu) focusIndexForScroll() int {
	if m.FocusIndex >= 0 && m.FocusIndex < len(m.Items) {
		return m.FocusIndex
	}
	if m.SelectedIndex >= 0 && m.SelectedIndex < len(m.Items) {
		return m.SelectedIndex
	}
	if m.HoverIndex >= 0 && m.HoverIndex < len(m.Items) {
		return m.HoverIndex
	}
	return 0
}

func (m *AetherMenu) visibleStartRow() int {
	rowsVisible := m.visibleRowCount()
	if rowsVisible <= 0 || len(m.Items) == 0 {
		return 0
	}
	start := 0
	focus := m.focusIndexForScroll()
	if focus >= rowsVisible {
		start = focus - rowsVisible + 1
	}
	if start+rowsVisible > len(m.Items) {
		start = maxInt(0, len(m.Items)-rowsVisible)
	}
	return start
}

func (m *AetherMenu) PreferredSize() (int, int) {
	maxText := 0
	for _, item := range m.Items {
		w, _ := MeasureText(item.Label, RoleControl.Size())
		if RoleControl.Weight() >= 600 {
			w++
		}
		if w > maxText {
			maxText = w
		}
	}
	pad := m.effectivePadding()
	visualWidth := maxInt(m.effectiveMinWidth(),
		maxText+pad*2+menuItemLeftInset+menuItemRightPadding)
	rows := m.visibleRowCount()
	visualHeight := rows*m.effectiveRowHeight() + pad*2
	if len(m.Items) == 0 {
		visualHeight = pad * 2
	}
	return visualWidth + ControlChrome*2, visualHeight + ControlChrome*2
}

func (m *AetherMenu) effectiveSize() (int, int) {
	if m.Rect.W <= 0 || m.Rect.H <= 0 {
		return m.PreferredSize()
	}
	return m.Rect.W, m.Rect.H
}

// RowBounds returns the item rectangle in menu-local coordinates, or Rect{} when the
// index is invalid or outside the visible window.
func (m *AetherMenu) RowBounds(index int) Rect {
	if index < 0 || index >= len(m.Items) {
		return Rect{}
	}
	w, h := m.effectiveSize()
	shape := (Rect{0, 0, w, h}).Inset(ControlChrome)
	if shape.W <= 0 || shape.H <= 0 {
		return Rect{}
	}
	start := m.visibleStartRow()
	rowsVisible := m.visibleRowCount()
	if index < start || index >= start+rowsVisible {
		return Rect{}
	}
	pad := m.effectivePadding()
	rowX := shape.X + pad
	rowW := maxInt(0, shape.W-pad*2)
	rowY := shape.Y + pad + (index-start)*m.effectiveRowHeight()
	return Rect{rowX, rowY, rowW, m.effectiveRowHeight()}
}

// ItemIndexAt hit-tests menu-local coordinates and returns the item index or -1.
func (m *AetherMenu) ItemIndexAt(x, y int) int {
	start := m.visibleStartRow()
	rowsVisible := m.visibleRowCount()
	for row := 0; row < rowsVisible; row++ {
		i := start + row
		if i >= len(m.Items) {
			break
		}
		r := m.RowBounds(i)
		if r.W > 0 && r.H > 0 && x >= r.X && x < r.X+r.W && y >= r.Y && y < r.Y+r.H {
			return i
		}
	}
	return -1
}

func (m *AetherMenu) Draw(dst *image.NRGBA) {
	if dst == nil || len(m.Items) == 0 {
		return
	}
	if m.Rect.W <= 0 || m.Rect.H <= 0 {
		w, h := m.PreferredSize()
		m.Rect.W, m.Rect.H = w, h
	}
	progress := m.effectiveOpenProgress()
	if progress <= 0 {
		return
	}
	layer := image.NewNRGBA(image.Rect(0, 0, m.Rect.W, m.Rect.H))
	style := m.ResolveSurfaceStyle()
	palette := m.Palette()
	theme := m.theme()
	mode := theme.ThemeMode
	radius := float64(m.EffectiveRadius(ShapeControl))
	shape := (Rect{0, 0, m.Rect.W, m.Rect.H}).Inset(ControlChrome)
	if shape.W <= 0 || shape.H <= 0 {
		return
	}
	scale := menuScaleStart + (1.0-menuScaleStart)*progress
	shape = scaleRectAroundCenter(shape, scale)
	shape.Y += int(math.Round(-menuOffsetY * (1.0 - progress)))
	if shape.W <= 0 || shape.H <= 0 {
		return
	}

	PaintShadows(layer, shape, radius, ShadowsFloat(mode))
	PaintGlassSurface(layer, shape, radius, theme, style,
		palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
		style.FillOpacity, true)

	rowHeight := m.effectiveRowHeight()
	pad := m.effectivePadding()
	rowX := shape.X + pad
	rowWidth := maxInt(0, shape.W-pad*2)
	rowRadius := math.Min(float64(m.EffectiveRadius(ShapeMicro)), float64(rowHeight)/2.0)
	hoverAlpha := math.Min(1.0, style.HoverOpacity*menuHoverOverlayScale)
	primary := palette.Color(ColorPrimary)
	accent := palette.Color(ColorAccent)
	muted := palette.Color(ColorMuted)
	textColor := palette.Color(ColorText)
	rowsVisible := m.visibleRowCount()
	startRow := m.visibleStartRow()

	for row := 0; row < rowsVisible; row++ {
		i := startRow + row
		if i >= len(m.Items) {
			break
		}
		item := m.Items[i]
		if rowWidth <= 0 {
			continue
		}
		rowY := shape.Y + pad + row*rowHeight
		rowRect := Rect{rowX, rowY, rowWidth, rowHeight}
		rowMask := RoundedMask(rowWidth, rowHeight, rowRadius)
		selected := i == m.SelectedIndex
		hovered := i == m.HoverIndex && !item.Disabled
		focused := i == m.FocusIndex && !item.Disabled
		if selected {
			drawMaskedUniform(layer, rowRect,
				WithAlpha(primary, menuSelectedRowTintAlpha), rowMask)
		}
		if hovered || focused {
			drawMaskedUniform(layer, rowRect,
				WithAlpha(palette.Color(ColorMist), hoverAlpha), rowMask)
		}
		if selected {
			barY := rowY + (rowHeight-menuSelectedBarHeight)/2
			bar := Rect{rowX + menuSelectedBarInset, barY,
				menuSelectedBarWidth, menuSelectedBarHeight}
			drawMaskedUniform(layer, bar, primary,
				RoundedMask(bar.W, bar.H, float64(menuSelectedBarWidth)/2.0))
		}
		var rowTextColor color.NRGBA
		switch {
		case item.Disabled:
			rowTextColor = WithAlpha(muted, menuDisabledItemAlpha)
		case selected:
			rowTextColor = primary
		case focused || hovered:
			rowTextColor = accent
		default:
			rowTextColor = textColor
		}
		textX := rowX + menuItemLeftInset
		textW := maxInt(0, rowWidth-menuItemLeftInset-menuItemRightPadding)
		if textW > 0 && item.Label != "" {
			DrawTextLeft(layer, fitTextWidth(item.Label, RoleControl.Size(), textW),
				RoleControl.Size(), rowTextColor, textX, rowRect, true)
		}
	}

	if m.ShowFocusRing {
		focusIndex := -1
		if m.itemEnabled(m.FocusIndex) {
			focusIndex = m.FocusIndex
		} else if m.itemEnabled(m.SelectedIndex) {
			focusIndex = m.SelectedIndex
		}
		if focusIndex >= startRow && focusIndex < startRow+rowsVisible {
			rowY := shape.Y + pad + (focusIndex-startRow)*rowHeight
			focusRect := Rect{rowX, rowY, rowWidth, rowHeight}
			PaintFocusRing(layer, focusRect, rowRadius, primary, theme)
		}
	}

	alpha := progress
	if m.Disabled {
		alpha *= disabledAlpha
	}
	compositeLayerAlpha(dst, m.Rect, layer, alpha)
}
