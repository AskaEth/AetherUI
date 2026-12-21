// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"math"
	"strings"
)

// Drawer metrics mirror the Web .ae-dialog.ae-drawer rules, the JVM AetherDrawer and
// tokens.spacing / tokens.typography values.
const (
	// Web --ae-drawer-width 380px (surface width including padding).
	drawerWidth = 380
	// Web --ae-drawer-gap 16px between header, body and footer.
	drawerGap = 16 // tokens.spacing[3]
	// Web .ae-drawer-header column gap 12px (row gap 8px).
	drawerHeaderGap = 12 // tokens.spacing[2]
	// Web .ae-drawer-header row gap 8px.
	drawerHeaderRowGap = 8 // tokens.spacing[1]
	// Web .ae-drawer-footer gap 8px.
	drawerFooterGap = 8 // tokens.spacing[1]
	// Web .ae-drawer-header title 1.125rem (18px) line-height 1.3 (24px).
	drawerTitleFontSize   = 18
	drawerTitleLineHeight = 24
	// Body text reuses the shared body typography role.
	drawerBodyFontSize   = 16 // RoleBody.Size
	drawerBodyLineHeight = 26 // RoleBody.LineHeight
	// tokens.spacing[4] (24): visible close button hit target.
	drawerCloseSize = 24 // tokens.spacing[4]
	// Close glyph bounding size and stroke width match the dialog close button.
	drawerCloseIconSize = 10.0
	drawerCloseStroke   = 1.8
	// Footer action button shapes reuse the compact content-action metrics.
	drawerActionPaddingH  = 16 // tokens.spacing[3]
	drawerMinActionWidth  = 48 // tokens.spacing[6]
	drawerDisabledOpacity = disabledAlpha
)

// DrawerSide selects which edge the drawer slides in from.
type DrawerSide int

const (
	// DrawerSideRight slides in from the right edge (Web default).
	DrawerSideRight DrawerSide = iota
	// DrawerSideLeft slides in from the left edge.
	DrawerSideLeft
)

func (s DrawerSide) Key() string {
	if s == DrawerSideLeft {
		return "left"
	}
	return "right"
}

func DrawerSideFromKey(key string) DrawerSide {
	if equalFoldASCII(strings.TrimSpace(key), "left") {
		return DrawerSideLeft
	}
	return DrawerSideRight
}

// DrawerAction is one footer action button shape rendered in the drawer footer.
type DrawerAction struct {
	Label   string
	Variant ButtonVariant
}

type drawerFooterRow struct {
	indices []int
	widths  []int
	width   int
	height  int
	offsetY int
}

type drawerLayout struct {
	shape        Rect
	inset        int
	contentX     int
	contentWidth int
	header       Rect
	title        Rect
	close        Rect
	body         Rect
	footer       Rect
	actions      []Rect
	titleLines   []string
	bodyLines    []string
	footerRows   []drawerFooterRow
	totalHeight  int
}

// AetherDrawer is a side drawer panel with a header (wrapped title plus close button), a
// wrapped text body and right-aligned footer action shapes. Open/OpenProgress drive the
// slide displacement and opacity transition; reduced motion helpers jump straight to the
// terminal state. The root surface follows ContainerMode (ContainerOff by default: the
// header, body, close button and footer actions stay rendered) plus local
// surface/transparency/radius/container overrides with PANEL corners and a float shadow.
// No solid border and no inner shadow are drawn. Body overflow clipping and scrolling are
// left to the host.
type AetherDrawer struct {
	Component

	Title         string
	Body          string
	Side          DrawerSide
	FooterActions []DrawerAction

	Open         bool
	OpenProgress float64

	Hovered       bool
	Pressed       bool
	Disabled      bool
	ShowFocusRing bool

	Rect Rect
}

func NewDrawer(theme *Theme, title, body string) *AetherDrawer {
	return &AetherDrawer{
		Component:    NewComponent(theme),
		Title:        title,
		Body:         body,
		Side:         DrawerSideRight,
		Open:         true,
		OpenProgress: 1.0,
	}
}

func (d *AetherDrawer) AddFooterAction(label string, variant ButtonVariant) int {
	d.FooterActions = append(d.FooterActions, DrawerAction{Label: label, Variant: variant})
	return len(d.FooterActions) - 1
}

func (d *AetherDrawer) ClearFooterActions() { d.FooterActions = nil }

func (d *AetherDrawer) FooterActionCount() int { return len(d.FooterActions) }

func (d *AetherDrawer) SetSide(side DrawerSide) {
	if side != DrawerSideLeft {
		side = DrawerSideRight
	}
	d.Side = side
}

// SetOpen switches the drawer immediately to its open or closed terminal state.
func (d *AetherDrawer) SetOpen(open bool) {
	d.Open = open
	if open {
		d.OpenProgress = 1.0
	} else {
		d.OpenProgress = 0.0
	}
}

func (d *AetherDrawer) Show() { d.SetOpen(true) }
func (d *AetherDrawer) Hide() { d.SetOpen(false) }

// StartOpen marks the drawer open for a host-driven transition. Under ReducedMotion the
// transition is skipped and OpenProgress jumps to its final value; otherwise the host
// advances OpenProgress toward 1 and calls Draw. StartClose mirrors this for closing.
func (d *AetherDrawer) StartOpen() {
	d.Open = true
	if d.theme().ReducedMotion {
		d.OpenProgress = 1.0
	}
}

func (d *AetherDrawer) StartClose() {
	d.Open = false
	if d.theme().ReducedMotion {
		d.OpenProgress = 0.0
	}
}

func (d *AetherDrawer) SetOpenProgress(progress float64) {
	d.OpenProgress = clamp01(progress)
}

// AccessibleName returns the drawer accessible name, falling back to "Drawer".
func (d *AetherDrawer) AccessibleName() string {
	if trimmed := strings.TrimSpace(d.Title); trimmed != "" {
		return trimmed
	}
	return "Drawer"
}

func (d *AetherDrawer) AccessibleDescription() string { return "Aether drawer" }

// CloseAccessibleName returns the close button accessible name derived from the title.
func (d *AetherDrawer) CloseAccessibleName() string {
	if trimmed := strings.TrimSpace(d.Title); trimmed != "" {
		return "Close " + trimmed
	}
	return "Close drawer"
}

func (d *AetherDrawer) CloseAccessibleDescription() string {
	return "Aether drawer close button"
}

func (d *AetherDrawer) actionWidth(action DrawerAction) int {
	w, _ := MeasureText(action.Label, RoleControl.Size())
	if RoleControl.Weight() >= 600 && w > 0 {
		w++
	}
	return maxInt(drawerMinActionWidth, w+drawerActionPaddingH*2)
}

func (d *AetherDrawer) actionHeight() int {
	return d.theme().Density.ControlHeight()
}

func (d *AetherDrawer) footerRows(contentWidth int) ([]drawerFooterRow, int) {
	if len(d.FooterActions) == 0 || contentWidth <= 0 {
		return nil, 0
	}
	gap := drawerFooterGap
	actionH := d.actionHeight()
	rows := make([]drawerFooterRow, 0, 1)
	for i, action := range d.FooterActions {
		w := minInt(maxInt(1, d.actionWidth(action)), contentWidth)
		if len(rows) == 0 ||
			(rows[len(rows)-1].width > 0 && rows[len(rows)-1].width+gap+w > contentWidth) {
			rows = append(rows, drawerFooterRow{height: actionH})
		}
		row := &rows[len(rows)-1]
		row.indices = append(row.indices, i)
		row.widths = append(row.widths, w)
		if len(row.indices) > 1 {
			row.width += gap
		}
		row.width += w
		if actionH > row.height {
			row.height = actionH
		}
	}
	total := 0
	for i := range rows {
		if i > 0 {
			total += gap
		}
		rows[i].offsetY = total
		total += rows[i].height
	}
	return rows, total
}

func (d *AetherDrawer) layoutFor(width, height int, flexible bool) drawerLayout {
	var layout drawerLayout
	if width <= 0 {
		return layout
	}
	padding := d.theme().Density.CardPadding()
	inset := CardChrome + padding
	contentWidth := maxInt(0, width-inset*2)
	layout.inset = inset
	layout.contentX = inset
	layout.contentWidth = contentWidth
	if height > 0 {
		layout.shape = (Rect{0, 0, width, height}).Inset(CardChrome)
	}

	headerY := inset
	titleWidth := maxInt(0, contentWidth-drawerCloseSize-drawerHeaderGap)
	titleHeight := 0
	if contentWidth > 0 && d.Title != "" && titleWidth > 0 {
		layout.titleLines = wrapTextWidth(d.Title, drawerTitleFontSize, titleWidth, true)
		titleHeight = len(layout.titleLines) * drawerTitleLineHeight
	}
	headerHeight := maxInt(titleHeight, drawerCloseSize)
	layout.header = Rect{inset, headerY, contentWidth, headerHeight}
	if titleHeight > 0 {
		layout.title = Rect{inset, headerY, titleWidth, titleHeight}
	}
	layout.close = Rect{
		inset + contentWidth - drawerCloseSize,
		headerY + (headerHeight-drawerCloseSize)/2,
		drawerCloseSize,
		drawerCloseSize,
	}

	rows, footerHeight := d.footerRows(contentWidth)
	layout.footerRows = rows

	placeFooter := func(footerY int) {
		if footerHeight <= 0 {
			return
		}
		layout.footer = Rect{inset, footerY, contentWidth, footerHeight}
		layout.actions = make([]Rect, len(d.FooterActions))
		actionH := d.actionHeight()
		gap := drawerFooterGap
		for _, row := range rows {
			rowX := inset + maxInt(0, contentWidth-row.width)
			y := footerY + row.offsetY
			cursor := rowX
			for slot, index := range row.indices {
				w := row.widths[slot]
				h := actionH
				if row.height > 0 && h > row.height {
					h = row.height
				}
				layout.actions[index] = Rect{cursor, y, w, h}
				cursor += w + gap
			}
		}
	}

	bodyWrapped := func() []string {
		if d.Body == "" || contentWidth <= 0 {
			return nil
		}
		return wrapTextWidth(d.Body, drawerBodyFontSize, contentWidth, false)
	}

	if flexible && height > 0 {
		innerBottom := maxInt(headerY+headerHeight, height-inset)
		footerY := -1
		if footerHeight > 0 {
			footerY = innerBottom - footerHeight
			placeFooter(footerY)
		}
		if d.Body != "" {
			top := headerY + headerHeight + drawerGap
			bottom := innerBottom
			if footerY >= 0 {
				bottom = footerY - drawerGap
			}
			bodyHeight := maxInt(0, bottom-top)
			if bodyHeight > 0 {
				layout.body = Rect{inset, top, contentWidth, bodyHeight}
				layout.bodyLines = bodyWrapped()
			}
		}
		layout.totalHeight = height
		return layout
	}

	y := headerY + headerHeight
	if d.Body != "" {
		lines := bodyWrapped()
		if len(lines) > 0 {
			y += drawerGap
			bodyHeight := len(lines) * drawerBodyLineHeight
			layout.body = Rect{inset, y, contentWidth, bodyHeight}
			layout.bodyLines = lines
			y += bodyHeight
		}
	}
	if footerHeight > 0 {
		y += drawerGap
		placeFooter(y)
		y += footerHeight
	}
	layout.totalHeight = y + inset
	return layout
}

func (d *AetherDrawer) contentPreferredWidth() int {
	width := 0
	for _, action := range d.FooterActions {
		if w := d.actionWidth(action); w > width {
			width = w
		}
	}
	return width
}

func (d *AetherDrawer) PreferredSize() (int, int) {
	padding := d.theme().Density.CardPadding()
	surfaceWidth := maxInt(drawerWidth, d.contentPreferredWidth()+padding*2)
	width := surfaceWidth + CardChrome*2
	layout := d.layoutFor(width, 0, false)
	return width, layout.totalHeight
}

func (d *AetherDrawer) effectiveSize() (int, int) {
	if d.Rect.W <= 0 || d.Rect.H <= 0 {
		return d.PreferredSize()
	}
	return d.Rect.W, d.Rect.H
}

func (d *AetherDrawer) finalLayout() drawerLayout {
	w, h := d.effectiveSize()
	return d.layoutFor(w, h, true)
}

// DrawerBounds returns the panel surface bounds in component-local coordinates.
func (d *AetherDrawer) DrawerBounds() Rect { return d.finalLayout().shape }

// HeaderBounds returns the header row bounds in component-local coordinates.
func (d *AetherDrawer) HeaderBounds() Rect { return d.finalLayout().header }

// TitleBounds returns the wrapped title block bounds in component-local coordinates.
func (d *AetherDrawer) TitleBounds() Rect { return d.finalLayout().title }

// BodyBounds returns the body region bounds in component-local coordinates.
func (d *AetherDrawer) BodyBounds() Rect { return d.finalLayout().body }

// FooterBounds returns the footer region bounds in component-local coordinates.
func (d *AetherDrawer) FooterBounds() Rect { return d.finalLayout().footer }

// FooterActionBounds returns the footer action bounds for index, or an empty Rect.
func (d *AetherDrawer) FooterActionBounds(index int) Rect {
	layout := d.finalLayout()
	if index < 0 || index >= len(layout.actions) {
		return Rect{}
	}
	return layout.actions[index]
}

// CloseBounds returns the close button bounds in component-local coordinates.
func (d *AetherDrawer) CloseBounds() Rect { return d.finalLayout().close }

func (d *AetherDrawer) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if d.Rect.W <= 0 || d.Rect.H <= 0 {
		w, h := d.PreferredSize()
		d.Rect.W, d.Rect.H = w, h
	}
	progress := clamp01(d.OpenProgress)
	if progress <= 0 {
		return
	}
	layer := image.NewNRGBA(image.Rect(0, 0, d.Rect.W, d.Rect.H))
	d.paint(layer)
	offset := 0
	if progress < 1 {
		shift := int(math.Round(float64(d.Rect.W) * (1.0 - progress)))
		if d.Side == DrawerSideLeft {
			offset = -shift
		} else {
			offset = shift
		}
	}
	alpha := progress
	if d.Disabled {
		alpha *= drawerDisabledOpacity
	}
	dest := Rect{d.Rect.X + offset, d.Rect.Y, d.Rect.W, d.Rect.H}
	if alpha >= 0.999 {
		compositeLayer(dst, dest, layer)
	} else {
		compositeLayerAlpha(dst, dest, layer, alpha)
	}
}

func (d *AetherDrawer) paint(layer *image.NRGBA) {
	layout := d.layoutFor(d.Rect.W, d.Rect.H, true)
	if layout.shape.W <= 0 || layout.shape.H <= 0 {
		return
	}
	style := d.ResolveSurfaceStyle()
	palette := d.Palette()
	theme := d.theme()
	if d.EffectiveContainerMode() == ContainerOn {
		radius := float64(d.EffectiveRadius(ShapePanel))
		PaintShadows(layer, layout.shape, radius, ShadowsFloat(theme.ThemeMode))
		PaintGlassSurface(layer, layout.shape, radius, theme, style,
			palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
			style.FillOpacity, true)
	}
	d.paintTitle(layer, layout, palette)
	d.paintBody(layer, layout, palette)
	d.paintClose(layer, layout, style, palette)
	d.paintFooter(layer, layout, style, palette, theme)
}

func (d *AetherDrawer) paintTitle(layer *image.NRGBA, layout drawerLayout, palette Palette) {
	if len(layout.titleLines) == 0 || layout.title.W <= 0 {
		return
	}
	textColor := palette.Color(ColorText)
	for i, line := range layout.titleLines {
		lineRect := Rect{layout.title.X, layout.title.Y + i*drawerTitleLineHeight,
			layout.title.W, drawerTitleLineHeight}
		fitted := fitTextWidth(line, drawerTitleFontSize, layout.title.W)
		if fitted == "" {
			continue
		}
		DrawTextLeft(layer, fitted, drawerTitleFontSize, textColor, layout.title.X, lineRect, true)
	}
}

func (d *AetherDrawer) paintBody(layer *image.NRGBA, layout drawerLayout, palette Palette) {
	if len(layout.bodyLines) == 0 || layout.body.W <= 0 || layout.body.H <= 0 {
		return
	}
	textColor := palette.Color(ColorText)
	bottom := layout.body.Y + layout.body.H
	for i, line := range layout.bodyLines {
		lineY := layout.body.Y + i*drawerBodyLineHeight
		if lineY+drawerBodyLineHeight > bottom {
			break
		}
		lineRect := Rect{layout.body.X, lineY, layout.body.W, drawerBodyLineHeight}
		fitted := fitTextWidth(line, drawerBodyFontSize, layout.body.W)
		if fitted == "" {
			continue
		}
		DrawTextLeft(layer, fitted, drawerBodyFontSize, textColor, layout.body.X, lineRect, false)
	}
}

func (d *AetherDrawer) paintClose(layer *image.NRGBA, layout drawerLayout, style SurfaceStyle, palette Palette) {
	rect := layout.close
	if rect.W <= 0 || rect.H <= 0 {
		return
	}
	radius := float64(d.EffectiveRadius(ShapeMicro))
	hovered := !d.Disabled && (d.Hovered || d.Pressed)
	if hovered {
		alpha := style.HoverOpacity
		if d.Pressed {
			alpha = style.PressedOverlayOpacity()
		}
		drawMaskedUniform(layer, rect, WithAlpha(palette.Color(ColorMist), alpha),
			RoundedMask(rect.W, rect.H, radius))
	}
	cx := float64(rect.X) + float64(rect.W)/2.0
	cy := float64(rect.Y) + float64(rect.H)/2.0
	half := drawerCloseIconSize / 2.0
	glyph := palette.Color(ColorMuted)
	if hovered {
		glyph = palette.Color(ColorPrimary)
	}
	paintCapsuleLine(layer, cx-half, cy-half, cx+half, cy+half, drawerCloseStroke, glyph, 1.0)
	paintCapsuleLine(layer, cx+half, cy-half, cx-half, cy+half, drawerCloseStroke, glyph, 1.0)
	if d.ShowFocusRing {
		PaintFocusRing(layer, rect, radius, palette.Color(ColorPrimary), d.theme())
	}
}

func (d *AetherDrawer) paintFooter(layer *image.NRGBA, layout drawerLayout, style SurfaceStyle,
	palette Palette, theme *Theme) {
	radius := float64(d.EffectiveRadius(ShapeControl))
	for i, rect := range layout.actions {
		if i >= len(d.FooterActions) || rect.W <= 0 || rect.H <= 0 {
			continue
		}
		paintGlassButtonShape(layer, rect, d.FooterActions[i].Label, d.FooterActions[i].Variant,
			style, palette, theme, radius)
	}
}
