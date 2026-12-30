// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"image/color"
	"strings"
)

// Content panel metrics mirror the Web .ae-content-panel rules and tokens.spacing values.
const (
	// tokens.spacing[6] × 8 (384px): preferred content width.
	contentPanelPreferredWidth = 384 // tokens.spacing[6] * 8
	// Web --ae-content-gap 8px.
	contentPanelGap = 8 // tokens.spacing[1]
	// Web .ae-content-panel-actions gap 8px and margin-top 4px.
	contentPanelActionsGap      = 8 // tokens.spacing[1]
	contentPanelActionsExtraTop = 4 // tokens.spacing[0]
	// Web .ae-content-panel-title 1.0625rem (17px), weight 700, line-height 1.4 (24px).
	contentPanelTitleFontSize   = 17
	contentPanelTitleLineHeight = 24
	// Web .ae-content-panel-body 1rem (16px), line-height 1.55 (25px).
	contentPanelBodyFontSize   = 16
	contentPanelBodyLineHeight = 25
	// Action button shapes reuse the compact content-action metrics.
	contentPanelActionPaddingH = 16 // tokens.spacing[3]
	contentPanelMinActionWidth = 48 // tokens.spacing[6]
)

// ContentAlign selects the horizontal alignment of a content panel title, body and actions.
type ContentAlign int

const (
	ContentAlignLeft ContentAlign = iota
	ContentAlignCenter
	ContentAlignRight
)

func (a ContentAlign) Key() string {
	switch a {
	case ContentAlignCenter:
		return "center"
	case ContentAlignRight:
		return "right"
	default:
		return "left"
	}
}

func ContentAlignFromKey(key string) ContentAlign {
	switch strings.ToLower(strings.TrimSpace(key)) {
	case "center":
		return ContentAlignCenter
	case "right":
		return ContentAlignRight
	default:
		return ContentAlignLeft
	}
}

// ContentPanelAction is one action button shape rendered in the content panel action row.
type ContentPanelAction struct {
	Label   string
	Variant ButtonVariant
}

type contentPanelLayout struct {
	shape      Rect
	content    Rect
	title      Rect
	body       Rect
	actions    []Rect
	titleLines []string
	bodyLines  []string
	actionRows [][]int
}

// AetherContentPanel renders a generic content/text panel: title, wrapped body and action
// button shapes aligned left, center or right. The root surface follows ContainerMode
// (ContainerOff by default: title, body and actions stay rendered) plus local
// surface/transparency/radius/container overrides with PANEL corners. No solid border and
// no inner shadow are drawn.
type AetherContentPanel struct {
	Component
	Title   string
	Body    string
	Align   ContentAlign
	Actions []ContentPanelAction
	Rect    Rect
}

func NewContentPanel(theme *Theme, title, body string) *AetherContentPanel {
	return &AetherContentPanel{
		Component: NewComponent(theme),
		Title:     title,
		Body:      body,
		Align:     ContentAlignLeft,
	}
}

func (c *AetherContentPanel) AddAction(label string, variant ButtonVariant) int {
	c.Actions = append(c.Actions, ContentPanelAction{Label: label, Variant: variant})
	return len(c.Actions) - 1
}

func (c *AetherContentPanel) ClearActions() { c.Actions = nil }

func (c *AetherContentPanel) ActionCount() int { return len(c.Actions) }

func (c *AetherContentPanel) actionWidth(action ContentPanelAction) int {
	w, _ := MeasureText(action.Label, RoleControl.Size())
	if RoleControl.Weight() >= 600 && w > 0 {
		w++
	}
	return maxInt(contentPanelMinActionWidth, w+contentPanelActionPaddingH*2)
}

func (c *AetherContentPanel) actionHeight() int {
	return c.theme().Density.ControlHeight()
}

func (c *AetherContentPanel) actionRows(contentW int) [][]int {
	if len(c.Actions) == 0 || contentW <= 0 {
		return nil
	}
	var rows [][]int
	var current []int
	x := 0
	for i, action := range c.Actions {
		w := c.actionWidth(action)
		if len(current) > 0 && x+w > contentW {
			rows = append(rows, current)
			current = nil
			x = 0
		}
		current = append(current, i)
		x += w + contentPanelActionsGap
	}
	if len(current) > 0 {
		rows = append(rows, current)
	}
	return rows
}

func (c *AetherContentPanel) preferredContentWidth() int {
	w := contentPanelPreferredWidth
	for _, paragraph := range strings.Split(c.Title, "\n") {
		if tw, _ := MeasureText(paragraph, contentPanelTitleFontSize); tw > 0 {
			tw++
			if tw > w {
				w = tw
			}
		}
	}
	for _, paragraph := range strings.Split(c.Body, "\n") {
		if bw, _ := MeasureText(paragraph, contentPanelBodyFontSize); bw > w {
			w = bw
		}
	}
	if len(c.Actions) > 0 {
		rowW := 0
		for i, action := range c.Actions {
			rowW += c.actionWidth(action)
			if i > 0 {
				rowW += contentPanelActionsGap
			}
		}
		if rowW > w {
			w = rowW
		}
	}
	if w < 1 {
		w = 1
	}
	return w
}

func (c *AetherContentPanel) blockHeight(contentW int) int {
	if contentW <= 0 {
		return 0
	}
	y := 0
	placed := false
	if len(c.Title) > 0 {
		lines := wrapTextWidth(c.Title, contentPanelTitleFontSize, contentW, true)
		if len(lines) > 0 {
			y += len(lines) * contentPanelTitleLineHeight
			placed = true
		}
	}
	if len(c.Body) > 0 {
		lines := wrapTextWidth(c.Body, contentPanelBodyFontSize, contentW, false)
		if len(lines) > 0 {
			if placed {
				y += contentPanelGap
			}
			y += len(lines) * contentPanelBodyLineHeight
			placed = true
		}
	}
	if rows := c.actionRows(contentW); len(rows) > 0 {
		if placed {
			y += contentPanelGap
		}
		y += contentPanelActionsExtraTop
		y += len(rows)*c.actionHeight() + (len(rows)-1)*contentPanelActionsGap
	}
	return y
}

// HeightForWidth includes all wrapped text and action rows at the given outer width.
func (c *AetherContentPanel) HeightForWidth(width int) int {
	inset := CardChrome + c.theme().Density.CardPadding()
	return inset*2 + c.blockHeight(width-inset*2)
}

func (c *AetherContentPanel) PreferredSize() (int, int) {
	inset := CardChrome + c.theme().Density.CardPadding()
	contentW := c.preferredContentWidth()
	contentH := c.blockHeight(contentW)
	return contentW + inset*2, contentH + inset*2
}

func (c *AetherContentPanel) computeLayout(width, height int) contentPanelLayout {
	var layout contentPanelLayout
	if width <= 0 || height <= 0 {
		return layout
	}
	inset := CardChrome + c.theme().Density.CardPadding()
	layout.shape = (Rect{0, 0, width, height}).Inset(CardChrome)
	layout.content = Rect{inset, inset, maxInt(0, width-inset*2), maxInt(0, height-inset*2)}
	if layout.content.W <= 0 || layout.content.H <= 0 {
		return layout
	}
	x := layout.content.X
	w := layout.content.W
	y := layout.content.Y
	// Reserve whole action rows before fitting text into a fixed-height panel.
	textBottom := y + layout.content.H
	layout.actionRows = c.actionRows(w)
	actionH := c.actionHeight()
	if len(layout.actionRows) > 0 {
		step := actionH + contentPanelActionsGap
		capacity := maxInt(0, (layout.content.H-contentPanelActionsExtraTop+contentPanelActionsGap)/step)
		layout.actionRows = layout.actionRows[:minInt(len(layout.actionRows), capacity)]
		if n := len(layout.actionRows); n > 0 {
			textBottom -= contentPanelGap + contentPanelActionsExtraTop + n*step - contentPanelActionsGap
		}
	}
	placed := false
	if len(c.Title) > 0 {
		layout.titleLines = wrapTextWidth(c.Title, contentPanelTitleFontSize, w, true)
		limit := maxInt(0, (textBottom-y)/contentPanelTitleLineHeight)
		layout.titleLines = layout.titleLines[:minInt(limit, len(layout.titleLines))]
		if len(layout.titleLines) > 0 {
			h := len(layout.titleLines) * contentPanelTitleLineHeight
			layout.title = Rect{x, y, w, h}
			y += h
			placed = true
		}
	}
	if len(c.Body) > 0 {
		layout.bodyLines = wrapTextWidth(c.Body, contentPanelBodyFontSize, w, false)
		remaining := textBottom - y
		if placed {
			remaining -= contentPanelGap
		}
		limit := maxInt(0, remaining/contentPanelBodyLineHeight)
		layout.bodyLines = layout.bodyLines[:minInt(limit, len(layout.bodyLines))]
		if len(layout.bodyLines) > 0 {
			if placed {
				y += contentPanelGap
			}
			h := len(layout.bodyLines) * contentPanelBodyLineHeight
			layout.body = Rect{x, y, w, h}
			y += h
			placed = true
		}
	}
	if len(layout.actionRows) > 0 {
		if placed {
			y += contentPanelGap
		}
		y += contentPanelActionsExtraTop
		for _, row := range layout.actionRows {
			rowW := 0
			for i, index := range row {
				if i > 0 {
					rowW += contentPanelActionsGap
				}
				rowW += c.actionWidth(c.Actions[index])
			}
			startX := x
			switch c.Align {
			case ContentAlignCenter:
				startX = x + maxInt(0, (w-rowW)/2)
			case ContentAlignRight:
				startX = x + maxInt(0, w-rowW)
			}
			cursor := startX
			for _, index := range row {
				actionW := minInt(w, c.actionWidth(c.Actions[index]))
				layout.actions = append(layout.actions, Rect{cursor, y, actionW, actionH})
				cursor += actionW + contentPanelActionsGap
			}
			y += actionH + contentPanelActionsGap
		}
	}
	return layout
}

func (c *AetherContentPanel) effectiveSize() (int, int) {
	if c.Rect.W <= 0 {
		return c.PreferredSize()
	}
	if c.Rect.H <= 0 {
		return c.Rect.W, c.HeightForWidth(c.Rect.W)
	}
	return c.Rect.W, c.Rect.H
}

// ContentBounds returns the local bounds of the padded content area.
func (c *AetherContentPanel) ContentBounds() Rect {
	w, h := c.effectiveSize()
	return c.computeLayout(w, h).content
}

// TitleBounds returns the local bounds of the wrapped title block.
func (c *AetherContentPanel) TitleBounds() Rect {
	w, h := c.effectiveSize()
	return c.computeLayout(w, h).title
}

// BodyBounds returns the local bounds of the wrapped body block.
func (c *AetherContentPanel) BodyBounds() Rect {
	w, h := c.effectiveSize()
	return c.computeLayout(w, h).body
}

// ActionBounds returns the local bounds of action index, or an empty Rect.
func (c *AetherContentPanel) ActionBounds(index int) Rect {
	w, h := c.effectiveSize()
	layout := c.computeLayout(w, h)
	if index < 0 || index >= len(layout.actions) {
		return Rect{}
	}
	return layout.actions[index]
}

func (c *AetherContentPanel) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if c.Rect.W <= 0 || c.Rect.H <= 0 {
		c.Rect.W, c.Rect.H = c.effectiveSize()
	}
	layer := image.NewNRGBA(image.Rect(0, 0, c.Rect.W, c.Rect.H))
	c.paint(layer)
	compositeLayer(dst, c.Rect, layer)
}

func (c *AetherContentPanel) paint(layer *image.NRGBA) {
	style := c.ResolveSurfaceStyle()
	palette := c.Palette()
	theme := c.theme()
	layout := c.computeLayout(c.Rect.W, c.Rect.H)
	if layout.shape.W <= 0 || layout.shape.H <= 0 || layout.content.W <= 0 {
		return
	}
	if c.EffectiveContainerMode() == ContainerOn {
		radius := float64(c.EffectiveRadius(ShapePanel))
		PaintShadows(layer, layout.shape, radius, Shadows(theme.ThemeMode))
		PaintGlassSurface(layer, layout.shape, radius, theme, style,
			palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
			style.FillOpacity, true)
	}
	if len(layout.titleLines) > 0 && layout.title.W > 0 {
		for i, line := range layout.titleLines {
			lineRect := Rect{layout.title.X, layout.title.Y + i*contentPanelTitleLineHeight,
				layout.title.W, contentPanelTitleLineHeight}
			fitted := fitTextWidth(line, contentPanelTitleFontSize, layout.title.W)
			c.drawAlignedText(layer, fitted, contentPanelTitleFontSize, palette.Color(ColorText), lineRect, true)
		}
	}
	if len(layout.bodyLines) > 0 && layout.body.W > 0 {
		for i, line := range layout.bodyLines {
			lineRect := Rect{layout.body.X, layout.body.Y + i*contentPanelBodyLineHeight,
				layout.body.W, contentPanelBodyLineHeight}
			fitted := fitTextWidth(line, contentPanelBodyFontSize, layout.body.W)
			c.drawAlignedText(layer, fitted, contentPanelBodyFontSize, palette.Color(ColorMuted), lineRect, false)
		}
	}
	actionRadius := float64(c.EffectiveRadius(ShapeControl))
	for i, rect := range layout.actions {
		if i >= len(c.Actions) {
			break
		}
		paintGlassButtonShape(layer, rect, c.Actions[i].Label, c.Actions[i].Variant,
			style, palette, theme, actionRadius)
	}
}

func (c *AetherContentPanel) drawAlignedText(layer *image.NRGBA, text string, size int, col color.NRGBA, rect Rect, bold bool) {
	if layer == nil || text == "" || rect.W <= 0 {
		return
	}
	switch c.Align {
	case ContentAlignCenter:
		DrawTextCentered(layer, text, size, col, rect, bold)
	case ContentAlignRight:
		drawTextRight(layer, text, size, col, rect, bold)
	default:
		DrawTextLeft(layer, text, size, col, rect.X, rect, bold)
	}
}
