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

// Detail header metrics mirror the Web .ae-detail-header rules, the JVM
// AetherDetailHeader and tokens.spacing values.
const (
	// Web --ae-detail-cover-size 160px.
	detailCoverSize = 160
	// Web narrow-screen --ae-detail-cover-size-sm 112px.
	detailCoverSizeSmall = 112
	// Web --ae-detail-gap 20px.
	detailContentGap = 20
	// Web .ae-detail-content flex-basis 16rem = 256px (spacing[6] × 5 + spacing[3]).
	detailMinContentWidth = 256 // tokens.spacing[6]*5 + tokens.spacing[3]
	// tokens.spacing[6] × 10 (480px): preferred inner width (cover + gap + content).
	detailPreferredInnerWidth = 480 // tokens.spacing[6] * 10
	// Web .ae-detail-eyebrow .75rem (12px) / line-height 1.4 (17px).
	detailEyebrowFontSize   = 12
	detailEyebrowLineHeight = 17
	// Web .ae-detail-title clamp upper 2.125rem (28px) / line-height 1.18 (34px).
	detailTitleFontSize   = 28
	detailTitleLineHeight = 34
	// Web .ae-detail-description .9375rem (15px) / line-height 1.55 (23px).
	detailDescriptionFontSize   = 15
	detailDescriptionLineHeight = 23
	// Web .ae-detail-description max-width 48rem = 768px (spacing[6] × 16).
	detailDescriptionMaxWidth = 768 // tokens.spacing[6] * 16
	// Web .ae-detail-meta .875rem (14px) / line-height 1.45 (20px), gap 6px 12px.
	detailMetaFontSize   = 14
	detailMetaLineHeight = 20
	detailMetaColumnGap  = 12 // tokens.spacing[2]
	detailMetaRowGap     = 6
	// Web .ae-detail-content gap 8px.
	detailContentBlockGap = 8 // tokens.spacing[1]
	// Web .ae-detail-actions gap 8px, margin-top 4px.
	detailActionsGap      = 8 // tokens.spacing[1]
	detailActionsExtraTop = 4 // tokens.spacing[0]
	// Action button shapes reuse the compact content-action metrics.
	detailActionPaddingH  = 16 // tokens.spacing[3]
	detailMinActionWidth  = 48 // tokens.spacing[6]
	detailPlaceholderHalf = 0.28
)

// DetailHeaderAction is one action button shape rendered in the detail header action row.
type DetailHeaderAction struct {
	Label   string
	Variant ButtonVariant
}

type detailMetaSlot struct {
	text          string
	width, offset int
}

type detailMetaRow struct {
	slots         []detailMetaSlot
	width, height int
}

type detailActionSlot struct {
	action        DetailHeaderAction
	width, height int
	offset        int
}

type detailActionRow struct {
	slots            []detailActionSlot
	y, width, height int
}

type detailGeometry struct {
	inset          int
	contentX       int
	contentWidth   int
	stacked        bool
	coverX, coverY int
	coverSize      int
	contentX2      int
	contentY       int
	contentWidth2  int
	eyebrowY       int
	eyebrowHeight  int
	titleY         int
	titleHeight    int
	descY          int
	descHeight     int
	metaY          int
	metaHeight     int
	actionsY       int
	actionsHeight  int
	contentHeight  int
	totalHeight    int
	titleLines     []string
	descLines      []string
	metaRows       []detailMetaRow
	actionRows     []detailActionRow
	cover          Rect
	content        Rect
}

// AetherDetailHeader renders a detail page header: a square cover placeholder with an
// original folded-prism decoration or an optional image, eyebrow, wrapped title, wrapped
// description, flowing meta row and action button shapes. The root surface follows
// ContainerMode (ContainerOff by default: cover, text and actions stay rendered) plus local
// surface/transparency/radius/container overrides with PANEL corners. The cover keeps its
// own soft fill and outward shadow. No solid border and no inner shadow are drawn.
type AetherDetailHeader struct {
	Component
	Eyebrow       string
	Title         string
	Description   string
	Meta          []string
	Actions       []DetailHeaderAction
	CoverImage    image.Image
	CoverProgress float64
	Rect          Rect
}

func NewDetailHeader(theme *Theme, title, description string) *AetherDetailHeader {
	return &AetherDetailHeader{
		Component:   NewComponent(theme),
		Title:       title,
		Description: description,
	}
}

func (d *AetherDetailHeader) SetMeta(items ...string) {
	d.Meta = d.Meta[:0]
	for _, item := range items {
		if item != "" {
			d.Meta = append(d.Meta, item)
		}
	}
}

func (d *AetherDetailHeader) AddMeta(item string) {
	if item == "" {
		return
	}
	d.Meta = append(d.Meta, item)
}

func (d *AetherDetailHeader) ClearMeta() { d.Meta = nil }

func (d *AetherDetailHeader) MetaCount() int { return len(d.Meta) }

func (d *AetherDetailHeader) AddAction(label string, variant ButtonVariant) int {
	d.Actions = append(d.Actions, DetailHeaderAction{Label: label, Variant: variant})
	return len(d.Actions) - 1
}

func (d *AetherDetailHeader) ClearActions() { d.Actions = nil }

func (d *AetherDetailHeader) ActionCount() int { return len(d.Actions) }

// SetCoverImage sets the optional cover image. Under reduced motion the cover settles at
// full progress immediately; otherwise the host drives the fade with CoverProgress.
func (d *AetherDetailHeader) SetCoverImage(img image.Image) {
	d.CoverImage = img
	if img == nil {
		d.CoverProgress = 0
		return
	}
	if d.theme().ReducedMotion {
		d.CoverProgress = 1
	} else {
		d.CoverProgress = 0
	}
}

func (d *AetherDetailHeader) SetCoverProgress(progress float64) {
	d.CoverProgress = clamp01(progress)
}

func (d *AetherDetailHeader) actionWidth(action DetailHeaderAction) int {
	w, _ := MeasureText(action.Label, RoleControl.Size())
	if RoleControl.Weight() >= 600 && w > 0 {
		w++
	}
	return maxInt(detailMinActionWidth, w+detailActionPaddingH*2)
}

func (d *AetherDetailHeader) actionHeight() int {
	return d.theme().Density.ControlHeight()
}

func (d *AetherDetailHeader) layoutMeta(contentWidth int) []detailMetaRow {
	var rows []detailMetaRow
	for _, item := range d.Meta {
		if item == "" {
			continue
		}
		w, _ := MeasureText(item, detailMetaFontSize)
		itemW := minInt(maxInt(1, w), contentWidth)
		if len(rows) == 0 || (rows[len(rows)-1].width > 0 &&
			rows[len(rows)-1].width+detailMetaColumnGap+itemW > contentWidth) {
			rows = append(rows, detailMetaRow{height: detailMetaLineHeight})
		}
		row := &rows[len(rows)-1]
		offset := 0
		if row.width > 0 {
			offset = row.width + detailMetaColumnGap
		}
		row.slots = append(row.slots, detailMetaSlot{text: item, width: itemW, offset: offset})
		row.width = offset + itemW
	}
	return rows
}

func (d *AetherDetailHeader) layoutActions(contentWidth int) []detailActionRow {
	var rows []detailActionRow
	for _, action := range d.Actions {
		prefW := d.actionWidth(action)
		bw := maxInt(1, minInt(prefW, contentWidth))
		bh := maxInt(1, d.actionHeight())
		if len(rows) == 0 || (rows[len(rows)-1].width > 0 &&
			rows[len(rows)-1].width+detailActionsGap+bw > contentWidth) {
			rows = append(rows, detailActionRow{})
		}
		row := &rows[len(rows)-1]
		offset := 0
		if row.width > 0 {
			offset = row.width + detailActionsGap
		}
		row.slots = append(row.slots, detailActionSlot{
			action: action, width: bw, height: bh, offset: offset,
		})
		row.width = offset + bw
		if bh > row.height {
			row.height = bh
		}
	}
	y := 0
	for i := range rows {
		rows[i].y = y
		y += rows[i].height
		if i < len(rows)-1 {
			y += detailActionsGap
		}
	}
	return rows
}

func (d *AetherDetailHeader) computeGeometry(width int) detailGeometry {
	var geo detailGeometry
	if width <= 0 {
		return geo
	}
	padding := d.theme().Density.CardPadding()
	geo.inset = CardChrome + padding
	geo.contentX = geo.inset
	geo.contentWidth = maxInt(0, width-geo.inset*2)
	geo.stacked = geo.contentWidth < detailCoverSize+detailContentGap+detailMinContentWidth
	geo.coverSize = detailCoverSize
	if geo.stacked {
		geo.coverSize = detailCoverSizeSmall
	}
	geo.contentWidth2 = geo.contentWidth
	if !geo.stacked {
		geo.contentWidth2 = maxInt(0, geo.contentWidth-geo.coverSize-detailContentGap)
	}

	y := 0
	hasPrevious := false
	if d.Eyebrow != "" {
		geo.eyebrowY = y
		geo.eyebrowHeight = detailEyebrowLineHeight
		y += detailEyebrowLineHeight
		hasPrevious = true
	} else {
		geo.eyebrowY = -1
	}
	if d.Title != "" && geo.contentWidth2 > 0 {
		geo.titleLines = wrapTextWidth(d.Title, detailTitleFontSize, geo.contentWidth2, true)
		if len(geo.titleLines) > 0 {
			if hasPrevious {
				y += detailContentBlockGap
			}
			geo.titleY = y
			geo.titleHeight = len(geo.titleLines) * detailTitleLineHeight
			y += geo.titleHeight
			hasPrevious = true
		}
	} else {
		geo.titleY = -1
	}
	if d.Description != "" && geo.contentWidth2 > 0 {
		wrapWidth := minInt(geo.contentWidth2, detailDescriptionMaxWidth)
		geo.descLines = wrapTextWidth(d.Description, detailDescriptionFontSize, wrapWidth, false)
		if len(geo.descLines) > 0 {
			if hasPrevious {
				y += detailContentBlockGap
			}
			geo.descY = y
			geo.descHeight = len(geo.descLines) * detailDescriptionLineHeight
			y += geo.descHeight
			hasPrevious = true
		}
	} else {
		geo.descY = -1
	}
	if len(d.Meta) > 0 && geo.contentWidth2 > 0 {
		geo.metaRows = d.layoutMeta(geo.contentWidth2)
		if len(geo.metaRows) > 0 {
			if hasPrevious {
				y += detailContentBlockGap
			}
			geo.metaY = y
			geo.metaHeight = 0
			for i, row := range geo.metaRows {
				geo.metaHeight += row.height
				if i < len(geo.metaRows)-1 {
					geo.metaHeight += detailMetaRowGap
				}
			}
			y += geo.metaHeight
			hasPrevious = true
		}
	} else {
		geo.metaY = -1
	}
	if len(d.Actions) > 0 && geo.contentWidth2 > 0 {
		if hasPrevious {
			y += detailContentBlockGap + detailActionsExtraTop
		} else {
			y += detailActionsExtraTop
		}
		geo.actionsY = y
		geo.actionRows = d.layoutActions(geo.contentWidth2)
		if len(geo.actionRows) > 0 {
			geo.actionsHeight = 0
			for i, row := range geo.actionRows {
				geo.actionsHeight += row.height
				if i < len(geo.actionRows)-1 {
					geo.actionsHeight += detailActionsGap
				}
			}
			y += geo.actionsHeight
		}
	} else {
		geo.actionsY = -1
	}
	geo.contentHeight = y

	if geo.stacked {
		top := geo.inset
		geo.coverX = geo.contentX
		geo.coverY = top
		geo.contentX2 = geo.contentX
		geo.contentY = top + geo.coverSize
		if geo.contentHeight > 0 {
			geo.contentY += detailContentGap
		}
		innerHeight := geo.coverSize
		if geo.contentHeight > 0 {
			innerHeight += detailContentGap + geo.contentHeight
		}
		geo.totalHeight = geo.inset*2 + innerHeight
	} else {
		innerHeight := maxInt(geo.coverSize, geo.contentHeight)
		geo.coverX = geo.contentX
		geo.coverY = geo.inset + maxInt(0, innerHeight-geo.coverSize)
		geo.contentX2 = geo.contentX + geo.coverSize + detailContentGap
		geo.contentY = geo.inset + maxInt(0, innerHeight-geo.contentHeight)
		geo.totalHeight = geo.inset*2 + innerHeight
	}
	geo.cover = Rect{geo.coverX, geo.coverY, geo.coverSize, geo.coverSize}
	geo.content = Rect{geo.contentX2, geo.contentY, geo.contentWidth2, geo.contentHeight}
	return geo
}

func (d *AetherDetailHeader) PreferredSize() (int, int) {
	inset := CardChrome + d.theme().Density.CardPadding()
	width := detailPreferredInnerWidth + inset*2
	geo := d.computeGeometry(width)
	return width, geo.totalHeight
}

func (d *AetherDetailHeader) layoutWidth() int {
	if d.Rect.W > 0 {
		return d.Rect.W
	}
	w, _ := d.PreferredSize()
	return w
}

// IsStackedLayout reports whether the current width wraps the cover above the content.
func (d *AetherDetailHeader) IsStackedLayout() bool {
	return d.computeGeometry(d.layoutWidth()).stacked
}

// CoverBounds returns the local bounds of the cover square.
func (d *AetherDetailHeader) CoverBounds() Rect {
	return d.computeGeometry(d.layoutWidth()).cover
}

// ContentBounds returns the local bounds of the content column.
func (d *AetherDetailHeader) ContentBounds() Rect {
	return d.computeGeometry(d.layoutWidth()).content
}

func (d *AetherDetailHeader) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if d.Rect.W <= 0 || d.Rect.H <= 0 {
		w, h := d.PreferredSize()
		d.Rect.W, d.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, d.Rect.W, d.Rect.H))
	d.paint(layer)
	compositeLayer(dst, d.Rect, layer)
}

func (d *AetherDetailHeader) paint(layer *image.NRGBA) {
	style := d.ResolveSurfaceStyle()
	palette := d.Palette()
	theme := d.theme()
	geo := d.computeGeometry(d.Rect.W)
	if geo.contentWidth <= 0 {
		return
	}
	if d.EffectiveContainerMode() == ContainerOn {
		shape := (Rect{0, 0, d.Rect.W, d.Rect.H}).Inset(CardChrome)
		if shape.W > 0 && shape.H > 0 {
			radius := float64(d.EffectiveRadius(ShapePanel))
			PaintShadows(layer, shape, radius, Shadows(theme.ThemeMode))
			PaintGlassSurface(layer, shape, radius, theme, style,
				palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
				style.FillOpacity, true)
		}
	}
	d.paintCover(layer, geo, style, palette)
	if geo.contentWidth2 > 0 {
		d.paintContent(layer, geo, style, palette)
	}
}

func (d *AetherDetailHeader) paintCover(layer *image.NRGBA, geo detailGeometry, style SurfaceStyle, palette Palette) {
	cover := geo.cover
	if cover.W <= 0 || cover.H <= 0 {
		return
	}
	theme := d.theme()
	radius := float64(d.EffectiveRadius(ShapePanel))
	PaintSoftShadow(layer, cover, radius, Shadows(theme.ThemeMode)[0])
	fill := 1.0
	if style.Translucent {
		fill = style.SoftOpacity
	}
	PaintGlassSurface(layer, cover, radius, theme, style,
		palette.Color(ColorSoft), palette.Color(ColorMist), palette.Color(ColorPeach), fill, true)
	content := image.NewNRGBA(image.Rect(0, 0, cover.W, cover.H))
	d.paintCoverPlaceholder(content, palette)
	if d.CoverImage != nil && d.CoverProgress > 0 {
		drawCoverImage(content, d.CoverImage, clamp01(d.CoverProgress))
	}
	mask := RoundedMask(cover.W, cover.H, radius)
	draw.DrawMask(layer, cover.Bounds(), content, image.Point{}, mask, image.Point{}, draw.Over)
}

func (d *AetherDetailHeader) paintCoverPlaceholder(layer *image.NRGBA, palette Palette) {
	if layer == nil || layer.Bounds().Dx() <= 0 || layer.Bounds().Dy() <= 0 {
		return
	}
	size := layer.Bounds().Dx()
	ink := palette.Color(ColorMuted)
	cx := float64(size) / 2.0
	cy := float64(size) / 2.0
	half := float64(size) * detailPlaceholderHalf
	topLeft := []polygonPoint{{cx, cy - half}, {cx - half, cy}, {cx, cy}}
	topRight := []polygonPoint{{cx, cy - half}, {cx + half, cy}, {cx, cy}}
	bottomRight := []polygonPoint{{cx + half, cy}, {cx, cy + half}, {cx, cy}}
	bottomLeft := []polygonPoint{{cx, cy + half}, {cx - half, cy}, {cx, cy}}
	paintPolygon(layer, topLeft, ink, 0.30)
	paintPolygon(layer, topRight, ink, 0.16)
	paintPolygon(layer, bottomRight, ink, 0.24)
	paintPolygon(layer, bottomLeft, ink, 0.12)
	coreHalf := half * 0.32
	core := []polygonPoint{
		{cx, cy - coreHalf}, {cx + coreHalf, cy}, {cx, cy + coreHalf}, {cx - coreHalf, cy},
	}
	paintPolygon(layer, core, ink, 0.26)
}

func drawCoverImage(dst *image.NRGBA, src image.Image, progress float64) {
	if dst == nil || src == nil || progress <= 0 {
		return
	}
	b := src.Bounds()
	if b.Dx() <= 0 || b.Dy() <= 0 {
		return
	}
	dw := dst.Bounds().Dx()
	dh := dst.Bounds().Dy()
	scale := math.Max(float64(dw)/float64(b.Dx()), float64(dh)/float64(b.Dy()))
	drawW := float64(b.Dx()) * scale
	drawH := float64(b.Dy()) * scale
	offX := (float64(dw) - drawW) / 2.0
	offY := (float64(dh) - drawH) / 2.0
	p := clamp01(progress)
	for y := 0; y < dh; y++ {
		v := (float64(y) + 0.5 - offY) / scale
		if v < 0 || v >= float64(b.Dy()) {
			continue
		}
		for x := 0; x < dw; x++ {
			u := (float64(x) + 0.5 - offX) / scale
			if u < 0 || u >= float64(b.Dx()) {
				continue
			}
			c := sampleImageBilinear(src, b, u, v)
			blendPixelOver(dst, dst.Bounds().Min.X+x, dst.Bounds().Min.Y+y, c, p)
		}
	}
}

func sampleImageBilinear(src image.Image, b image.Rectangle, u, v float64) color.NRGBA {
	x0 := int(math.Floor(u))
	y0 := int(math.Floor(v))
	fx := u - float64(x0)
	fy := v - float64(y0)
	clampX := func(x int) int {
		if x < 0 {
			return 0
		}
		if x >= b.Dx() {
			return b.Dx() - 1
		}
		return x
	}
	clampY := func(y int) int {
		if y < 0 {
			return 0
		}
		if y >= b.Dy() {
			return b.Dy() - 1
		}
		return y
	}
	x1 := clampX(x0 + 1)
	y1 := clampY(y0 + 1)
	x0 = clampX(x0)
	y0 = clampY(y0)
	sample := func(px, py int) color.NRGBA {
		c := color.NRGBAModel.Convert(src.At(b.Min.X+px, b.Min.Y+py)).(color.NRGBA)
		return c
	}
	c00 := sample(x0, y0)
	c10 := sample(x1, y0)
	c01 := sample(x0, y1)
	c11 := sample(x1, y1)
	lerp := func(a, b uint8) uint8 {
		return uint8(math.Round(float64(a) + (float64(b)-float64(a))*fx))
	}
	top := color.NRGBA{R: lerp(c00.R, c10.R), G: lerp(c00.G, c10.G), B: lerp(c00.B, c10.B), A: lerp(c00.A, c10.A)}
	bottom := color.NRGBA{R: lerp(c01.R, c11.R), G: lerp(c01.G, c11.G), B: lerp(c01.B, c11.B), A: lerp(c01.A, c11.A)}
	lerpY := func(a, b uint8) uint8 {
		return uint8(math.Round(float64(a) + (float64(b)-float64(a))*fy))
	}
	return color.NRGBA{
		R: lerpY(top.R, bottom.R),
		G: lerpY(top.G, bottom.G),
		B: lerpY(top.B, bottom.B),
		A: lerpY(top.A, bottom.A),
	}
}

func (d *AetherDetailHeader) paintContent(layer *image.NRGBA, geo detailGeometry, style SurfaceStyle, palette Palette) {
	theme := d.theme()
	x := geo.contentX2
	y := geo.contentY
	textColor := palette.Color(ColorText)
	muted := palette.Color(ColorMuted)
	if d.Eyebrow != "" && geo.eyebrowY >= 0 && geo.eyebrowHeight > 0 {
		shown := strings.ToUpper(d.Eyebrow)
		fitted := fitTextWidth(shown, detailEyebrowFontSize, geo.contentWidth2)
		rect := Rect{x, y + geo.eyebrowY, geo.contentWidth2, geo.eyebrowHeight}
		DrawTextLeft(layer, fitted, detailEyebrowFontSize, muted, x, rect, true)
	}
	for i, line := range geo.titleLines {
		lineTop := y + geo.titleY + i*detailTitleLineHeight
		rect := Rect{x, lineTop, geo.contentWidth2, detailTitleLineHeight}
		fitted := fitTextWidth(line, detailTitleFontSize, geo.contentWidth2)
		DrawTextLeft(layer, fitted, detailTitleFontSize, textColor, x, rect, true)
	}
	for i, line := range geo.descLines {
		lineTop := y + geo.descY + i*detailDescriptionLineHeight
		rect := Rect{x, lineTop, minInt(geo.contentWidth2, detailDescriptionMaxWidth), detailDescriptionLineHeight}
		fitted := fitTextWidth(line, detailDescriptionFontSize, rect.W)
		DrawTextLeft(layer, fitted, detailDescriptionFontSize, muted, x, rect, false)
	}
	rowOffset := 0
	for _, row := range geo.metaRows {
		lineTop := y + geo.metaY + rowOffset
		for _, slot := range row.slots {
			rect := Rect{x + slot.offset, lineTop, slot.width, row.height}
			fitted := fitTextWidth(slot.text, detailMetaFontSize, slot.width)
			DrawTextLeft(layer, fitted, detailMetaFontSize, muted, x+slot.offset, rect, false)
		}
		rowOffset += row.height + detailMetaRowGap
	}
	actionRadius := float64(d.EffectiveRadius(ShapeControl))
	for _, row := range geo.actionRows {
		rowY := y + geo.actionsY + row.y
		for _, slot := range row.slots {
			rect := Rect{x + slot.offset, rowY, slot.width, slot.height}
			paintGlassButtonShape(layer, rect, slot.action.Label, slot.action.Variant,
				style, palette, theme, actionRadius)
		}
	}
}
