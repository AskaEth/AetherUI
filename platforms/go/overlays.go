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

// Dialog metrics mirror the Web dialog overlay and tokens.spacing.
const (
	// Web .ae-dialog width min(100% - 32px, 520px).
	dialogMaxWidth = 520
	// tokens.spacing[3] = 16: outer viewport margin on each side.
	dialogEdgeMargin = 16 // tokens.spacing[3]
	// tokens.spacing[4] = 24: visible close button hit target.
	dialogCloseSize = 24 // tokens.spacing[4]
	// tokens.spacing[2] = 12: gap between header row and body.
	dialogHeaderBodyGap = 12 // tokens.spacing[2]
	// tokens.spacing[3] = 16: gap before the action row.
	dialogActionsGap = 16 // tokens.spacing[3]
	// tokens.spacing[0] = 4: gap between action buttons.
	dialogActionGap = 4 // tokens.spacing[0]
	// tokens.spacing[1] = 8: dialog-in translateY offset.
	dialogOffsetY = 8 // tokens.spacing[1]
	// Web dialog-in scale start 0.98.
	dialogScaleStart = 0.98
	// Close glyph bounding size (Web close icon reference 10 px).
	dialogCloseIconSize = 10.0
	// Close glyph stroke width.
	dialogCloseStroke = 1.8
	// Web --ae-modal-backdrop-ink light rgb(17 21 45).
	dialogBackdropInkLight = 0x11152d
	// Web --ae-modal-backdrop-ink dark rgb(0 0 0).
	dialogBackdropInkDark = 0x000000
)

// DialogBackdrop selects the modal scrim strength; DialogBackdropNone disables it.
type DialogBackdrop int

const (
	DialogBackdropDefault DialogBackdrop = iota
	DialogBackdropSubtle
	DialogBackdropStrong
	DialogBackdropNone
)

func (b DialogBackdrop) Key() string {
	switch b {
	case DialogBackdropSubtle:
		return "subtle"
	case DialogBackdropStrong:
		return "strong"
	case DialogBackdropNone:
		return "none"
	}
	return "default"
}

// Opacity resolves the preset: Default follows the transparency level, others are fixed.
func (b DialogBackdrop) Opacity(level TransparencyLevel) float64 {
	switch b {
	case DialogBackdropSubtle:
		return 0.24
	case DialogBackdropStrong:
		return 0.62
	case DialogBackdropNone:
		return 0.0
	default:
		return level.DialogBackdropOpacity()
	}
}

type dialogLayout struct {
	card     Rect
	close    Rect
	title    Rect
	messageY int
	messageW int
	messageX int
	lineH    int
	actions  []Rect
	actionH  int
	innerW   int
}

// AetherDialog paints a modal overlay: a configurable backdrop scrim (0 disables it) and a
// centered panel-radius frosted card with title, close button, message and right-aligned
// action area. Floating layers keep their own surface regardless of ContainerMode.
type AetherDialog struct {
	Component
	Title            string
	Message          string
	Actions          []string
	Open             bool
	Progress         float64
	Backdrop         DialogBackdrop
	BackdropOverride *float64
	Hovered          bool
	Pressed          bool
	Disabled         bool
	ShowFocusRing    bool
	Rect             Rect
}

func NewDialog(theme *Theme, title, message string) *AetherDialog {
	return &AetherDialog{
		Component: NewComponent(theme),
		Title:     title,
		Message:   message,
		Open:      true,
		Progress:  1.0,
		Backdrop:  DialogBackdropDefault,
	}
}

func (d *AetherDialog) AddAction(label string) int {
	d.Actions = append(d.Actions, label)
	return len(d.Actions) - 1
}

func (d *AetherDialog) Show() {
	d.Open = true
	d.Progress = 1.0
}

func (d *AetherDialog) Hide() {
	d.Open = false
	d.Progress = 0.0
}

func (d *AetherDialog) SetOpen(open bool) {
	if open {
		d.Show()
	} else {
		d.Hide()
	}
}

func (d *AetherDialog) SetProgress(progress float64) {
	d.Progress = clamp01(progress)
}

func (d *AetherDialog) SetBackdrop(preset DialogBackdrop) {
	d.Backdrop = preset
	d.BackdropOverride = nil
}

// SetBackdropOpacity sets an exact per-dialog backdrop alpha in 0..1 (0 disables the scrim).
func (d *AetherDialog) SetBackdropOpacity(opacity float64) {
	v := clamp01(opacity)
	d.BackdropOverride = &v
}

func (d *AetherDialog) ClearBackdropOpacity() { d.BackdropOverride = nil }

func (d *AetherDialog) EffectiveBackdropOpacity() float64 {
	if d.BackdropOverride != nil {
		return clamp01(*d.BackdropOverride)
	}
	return d.Backdrop.Opacity(d.EffectiveTransparency())
}

func (d *AetherDialog) messageLines() []string {
	if d.Message == "" {
		return nil
	}
	return strings.Split(d.Message, "\n")
}

func (d *AetherDialog) actionHeight() int {
	if len(d.Actions) == 0 {
		return 0
	}
	return d.theme().Density.ControlHeight()
}

func (d *AetherDialog) desiredCardHeight() int {
	pad := d.theme().Density.CardPadding()
	height := pad*2 + dialogCloseSize
	if msgH := len(d.messageLines()) * RoleBody.LineHeight(); msgH > 0 {
		height += dialogHeaderBodyGap + msgH
	}
	if actionH := d.actionHeight(); actionH > 0 {
		height += dialogActionsGap + actionH
	}
	return height
}

func (d *AetherDialog) PreferredSize() (int, int) {
	return dialogMaxWidth + dialogEdgeMargin*2, d.desiredCardHeight() + dialogEdgeMargin*2
}

func (d *AetherDialog) actionWidths() []int {
	widths := make([]int, len(d.Actions))
	for i, label := range d.Actions {
		w, _ := MeasureText(label, RoleControl.Size())
		if RoleControl.Weight() >= 600 {
			w++
		}
		widths[i] = maxInt(56, w+inputHorizontalPadding*2)
	}
	return widths
}

func (d *AetherDialog) computeLayout(width, height int) dialogLayout {
	var layout dialogLayout
	if width <= 0 || height <= 0 {
		return layout
	}
	cardW := minInt(dialogMaxWidth, maxInt(0, width-dialogEdgeMargin*2))
	cardH := minInt(d.desiredCardHeight(), maxInt(0, height-dialogEdgeMargin*2))
	card := Rect{(width - cardW) / 2, (height - cardH) / 2, cardW, cardH}
	return d.layoutForCard(card)
}

func (d *AetherDialog) layoutForCard(card Rect) dialogLayout {
	pad := d.theme().Density.CardPadding()
	innerW := maxInt(0, card.W-pad*2)
	layout := dialogLayout{
		card:   card,
		close:  Rect{card.X + card.W - pad - dialogCloseSize, card.Y + pad, dialogCloseSize, dialogCloseSize},
		title:  Rect{card.X + pad, card.Y + pad, maxInt(0, innerW-dialogCloseSize-Spacing[1]), dialogCloseSize},
		innerW: innerW,
		lineH:  RoleBody.LineHeight(),
	}
	cursorY := card.Y + pad + dialogCloseSize
	lines := d.messageLines()
	if len(lines) > 0 {
		cursorY += dialogHeaderBodyGap
		layout.messageX = card.X + pad
		layout.messageY = cursorY
		layout.messageW = innerW
		cursorY += len(lines) * layout.lineH
	}
	actionH := d.actionHeight()
	if actionH > 0 {
		widths := d.actionWidths()
		total := 0
		for i, w := range widths {
			total += w
			if i > 0 {
				total += dialogActionGap
			}
		}
		x := card.X + card.W - pad - total
		y := card.Y + card.H - pad - actionH
		layout.actionH = actionH
		layout.actions = make([]Rect, len(widths))
		for i, w := range widths {
			layout.actions[i] = Rect{x, y, w, actionH}
			x += w + dialogActionGap
		}
	}
	return layout
}

// CardBounds returns the centered panel bounds in viewport-local coordinates.
func (d *AetherDialog) CardBounds() Rect {
	rect := d.viewport()
	return d.computeLayout(rect.W, rect.H).card
}

// CloseBounds returns the close button bounds in viewport-local coordinates.
func (d *AetherDialog) CloseBounds() Rect {
	rect := d.viewport()
	return d.computeLayout(rect.W, rect.H).close
}

func (d *AetherDialog) viewport() Rect {
	if d.Rect.W <= 0 || d.Rect.H <= 0 {
		w, h := d.PreferredSize()
		return Rect{d.Rect.X, d.Rect.Y, w, h}
	}
	return d.Rect
}

func (d *AetherDialog) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if d.Rect.W <= 0 || d.Rect.H <= 0 {
		w, h := d.PreferredSize()
		d.Rect.W, d.Rect.H = w, h
	}
	if !d.Open {
		return
	}
	progress := clamp01(d.Progress)
	if progress <= 0 {
		return
	}
	theme := d.theme()
	mode := theme.ThemeMode
	scrim := d.EffectiveBackdropOpacity() * progress
	if scrim > 0 {
		ink := color.NRGBA{R: 0x11, G: 0x15, B: 0x2d, A: 0xff}
		if mode == ThemeDark {
			ink = color.NRGBA{R: 0, G: 0, B: 0, A: 0xff}
		}
		draw.Draw(dst, d.Rect.Bounds(), image.NewUniform(WithAlpha(ink, scrim)), image.Point{}, draw.Over)
	}

	base := d.computeLayout(d.Rect.W, d.Rect.H)
	scale := dialogScaleStart + (1.0-dialogScaleStart)*progress
	card := scaleRectAroundCenter(base.card, scale)
	card.Y += int(math.Round(dialogOffsetY * (1.0 - progress)))
	layout := d.layoutForCard(card)

	layer := image.NewNRGBA(image.Rect(0, 0, d.Rect.W, d.Rect.H))
	style := d.ResolveSurfaceStyle()
	palette := d.Palette()
	radius := float64(d.EffectiveRadius(ShapePanel))
	shape := layout.card
	if shape.W > 0 && shape.H > 0 {
		PaintShadows(layer, shape, radius, ShadowsFloat(mode))
		PaintGlassSurface(layer, shape, radius, theme, style,
			palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
			style.FillOpacity, true)

		if d.Title != "" && layout.title.W > 0 {
			DrawTextLeft(layer, fitTextWidth(TrimText(d.Title), RoleSectionTitle.Size(), layout.title.W),
				RoleSectionTitle.Size(), palette.Color(ColorText),
				layout.title.X, layout.title, true)
		}
		lines := d.messageLines()
		if len(lines) > 0 && layout.messageW > 0 {
			y := layout.messageY
			for _, line := range lines {
				lineRect := Rect{layout.messageX, y, layout.messageW, layout.lineH}
				if line != "" {
					DrawTextLeft(layer, fitTextWidth(line, RoleBody.Size(), layout.messageW),
						RoleBody.Size(), palette.Color(ColorText), layout.messageX, lineRect, false)
				}
				y += layout.lineH
			}
		}

		d.paintCloseButton(layer, layout, style, palette)
		d.paintActions(layer, layout, style, palette, theme)
	}

	if d.Disabled {
		compositeLayerAlpha(dst, d.Rect, layer, disabledAlpha)
	} else {
		compositeLayer(dst, d.Rect, layer)
	}

	if d.ShowFocusRing && shape.W > 0 && shape.H > 0 {
		focusLayer := image.NewNRGBA(image.Rect(0, 0, d.Rect.W, d.Rect.H))
		closeRadius := float64(d.EffectiveRadius(ShapeMicro))
		PaintFocusRing(focusLayer, layout.close, closeRadius, palette.Color(ColorPrimary), theme)
		if d.Disabled {
			compositeLayerAlpha(dst, d.Rect, focusLayer, disabledAlpha)
		} else {
			compositeLayer(dst, d.Rect, focusLayer)
		}
	}
}

func (d *AetherDialog) paintCloseButton(layer *image.NRGBA, layout dialogLayout, style SurfaceStyle, palette Palette) {
	closeRect := layout.close
	if closeRect.W <= 0 || closeRect.H <= 0 {
		return
	}
	radius := float64(d.EffectiveRadius(ShapeMicro))
	if d.Hovered || d.Pressed {
		alpha := style.HoverOpacity
		if d.Pressed {
			alpha = style.PressedOverlayOpacity()
		}
		drawMaskedUniform(layer, closeRect, WithAlpha(palette.Color(ColorMist), alpha),
			RoundedMask(closeRect.W, closeRect.H, radius))
	}
	cx := float64(closeRect.X) + float64(closeRect.W)/2.0
	cy := float64(closeRect.Y) + float64(closeRect.H)/2.0
	half := dialogCloseIconSize / 2.0
	glyph := palette.Color(ColorMuted)
	if d.Hovered || d.Pressed {
		glyph = palette.Color(ColorPrimary)
	}
	paintCapsuleLine(layer, cx-half, cy-half, cx+half, cy+half, dialogCloseStroke, glyph, 1.0)
	paintCapsuleLine(layer, cx+half, cy-half, cx-half, cy+half, dialogCloseStroke, glyph, 1.0)
}

func (d *AetherDialog) paintActions(layer *image.NRGBA, layout dialogLayout, style SurfaceStyle,
	palette Palette, theme *Theme) {
	mode := theme.ThemeMode
	radius := float64(d.EffectiveRadius(ShapeControl))
	for i, rect := range layout.actions {
		if rect.W <= 0 || rect.H <= 0 {
			continue
		}
		label := ""
		if i < len(d.Actions) {
			label = d.Actions[i]
		}
		primary := i == len(d.Actions)-1
		var base, textColor, tint, pair color.NRGBA
		var fill float64
		if primary {
			base = palette.Color(ColorPrimary)
			textColor = palette.Color(ColorOnPrimary)
			tint, pair = base, base
			fill = style.ActionOpacity
		} else {
			base = palette.Color(ColorSurface)
			textColor = palette.Color(ColorText)
			tint = palette.Color(ColorMist)
			pair = palette.Color(ColorPeach)
			fill = style.FillOpacity
		}
		PaintSoftShadow(layer, rect, radius, ShadowDirectional(mode))
		PaintGlassSurface(layer, rect, radius, theme, style, base, tint, pair, fill, true)
		if label != "" {
			DrawTextCentered(layer, fitTextWidth(label, RoleControl.Size(), maxInt(0, rect.W-inputHorizontalPadding*2)),
				RoleControl.Size(), textColor, rect, true)
		}
	}
}

// Toast metrics mirror the Web toast region and tokens.spacing.
const (
	// Web Aether.toast 4000ms default auto-dismiss duration.
	toastDefaultDurationMs = 4000
	// tokens.spacing[6] * 8 (48 * 8 = 384): Web toast region width.
	toastPreferredWidth = 384 // tokens.spacing[6] * 8
	// tokens.spacing[6] = 48: minimum toast surface height.
	toastMinHeight = 48 // tokens.spacing[6]
	// tokens.spacing[2] = 12: vertical padding.
	toastPaddingV = 12 // tokens.spacing[2]
	// tokens.spacing[3] = 16: horizontal padding.
	toastPaddingH = 16 // tokens.spacing[3]
	// tokens.spacing[2] = 12: gap between status dot and message.
	toastContentGap = 12 // tokens.spacing[2]
	// tokens.spacing[1] = 8: status dot diameter.
	toastDotSize = 8 // tokens.spacing[1]
	// tokens.spacing[1] = 8: Web toast-in translateY offset.
	toastEnterOffsetY = 8 // tokens.spacing[1]
	// Web toast-leaving scale start 0.98.
	toastEnterScaleStart = 0.98
)

// ToastTone selects the semantic toast tone.
type ToastTone int

const (
	ToastInfo ToastTone = iota
	ToastSuccess
	ToastWarning
	ToastDanger
)

// AetherToast is a floating status toast with info/success/warning/danger tones, float
// shadow, slow enter/exit transition progress (fade, 8 px slide and 0.98 scale) and a
// host-driven auto-dismiss timer progress field. Floating layers keep their own surface.
type AetherToast struct {
	Component
	Text          string
	Tone          ToastTone
	Active        bool
	Leaving       bool
	Progress      float64
	DurationMs    int
	TimerProgress float64
	Rect          Rect
}

func NewToast(theme *Theme, text string, tone ToastTone) *AetherToast {
	return &AetherToast{
		Component:  NewComponent(theme),
		Text:       text,
		Tone:       tone,
		Active:     true,
		Progress:   1.0,
		DurationMs: toastDefaultDurationMs,
	}
}

func (t *AetherToast) Show() {
	t.Active = true
	t.Leaving = false
	t.Progress = 1.0
}

func (t *AetherToast) BeginDismiss() { t.Leaving = true }

func (t *AetherToast) Dismiss() {
	t.Active = false
	t.Leaving = false
	t.Progress = 0.0
}

func (t *AetherToast) SetProgress(progress float64) {
	t.Progress = clamp01(progress)
}

func (t *AetherToast) SetDuration(ms int) {
	if ms < 0 {
		ms = 0
	}
	t.DurationMs = ms
}

func (t *AetherToast) SetTimerProgress(progress float64) {
	t.TimerProgress = clamp01(progress)
}

func (t *AetherToast) RemainingFraction() float64 {
	return 1.0 - clamp01(t.TimerProgress)
}

func (t *AetherToast) lines() []string {
	if t.Text == "" {
		return nil
	}
	return strings.Split(t.Text, "\n")
}

func (t *AetherToast) PreferredSize() (int, int) {
	maxLineWidth := 0
	lines := t.lines()
	for _, line := range lines {
		if w, _ := MeasureText(line, RoleControl.Size()); w > maxLineWidth {
			maxLineWidth = w
		}
	}
	contentWidth := toastDotSize + toastContentGap + maxLineWidth + toastPaddingH*2
	shapeWidth := maxInt(toastPreferredWidth, contentWidth)
	contentHeight := len(lines) * RoleControl.LineHeight()
	shapeHeight := maxInt(toastMinHeight, contentHeight+toastPaddingV*2)
	return shapeWidth + ControlChrome*2, shapeHeight + ControlChrome*2
}

func (t *AetherToast) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if t.Rect.W <= 0 || t.Rect.H <= 0 {
		w, h := t.PreferredSize()
		t.Rect.W, t.Rect.H = w, h
	}
	if !t.Active || t.Progress <= 0 {
		return
	}
	progress := clamp01(t.Progress)
	layer := image.NewNRGBA(image.Rect(0, 0, t.Rect.W, t.Rect.H))
	shape := (Rect{0, 0, t.Rect.W, t.Rect.H}).Inset(ControlChrome)
	if shape.W <= 0 || shape.H <= 0 {
		return
	}
	scale := toastEnterScaleStart + (1.0-toastEnterScaleStart)*progress
	shape = scaleRectAroundCenter(shape, scale)
	shape.Y += int(math.Round(toastEnterOffsetY * (1.0 - progress)))
	if shape.W <= 0 || shape.H <= 0 {
		return
	}

	style := t.ResolveSurfaceStyle()
	palette := t.Palette()
	theme := t.theme()
	mode := theme.ThemeMode
	radius := float64(t.EffectiveRadius(ShapeControl))
	PaintShadows(layer, shape, radius, ShadowsFloat(mode))

	var base, textColor, tint, pair, dotColor color.NRGBA
	var fill float64
	switch t.Tone {
	case ToastSuccess:
		base = palette.Color(ColorSuccessSoft)
		textColor = palette.Color(ColorSuccess)
		tint = palette.Color(ColorMint)
		pair = palette.Color(ColorMint)
		dotColor = palette.Color(ColorSuccess)
		fill = style.StatusOpacity
	case ToastWarning:
		base = palette.Color(ColorWarningSoft)
		textColor = palette.Color(ColorWarning)
		tint = palette.Color(ColorPeach)
		pair = palette.Color(ColorPeach)
		dotColor = palette.Color(ColorWarning)
		fill = style.StatusOpacity
	case ToastDanger:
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
	PaintGlassSurface(layer, shape, radius, theme, style, base, tint, pair, fill, true)

	lineHeight := RoleControl.LineHeight()
	dotCenterX := float64(shape.X+toastPaddingH) + float64(toastDotSize)/2.0
	dotCenterY := float64(shape.Y+toastPaddingV) + float64(lineHeight)/2.0
	paintCircle(layer, dotCenterX, dotCenterY, float64(toastDotSize)/2.0, dotColor, 1.0)
	textX := shape.X + toastPaddingH + toastDotSize + toastContentGap
	textW := maxInt(0, shape.X+shape.W-toastPaddingH-textX)
	cursorY := shape.Y + toastPaddingV
	for _, line := range t.lines() {
		lineRect := Rect{textX, cursorY, textW, lineHeight}
		if line != "" && textW > 0 {
			DrawTextLeft(layer, fitTextWidth(line, RoleControl.Size(), textW),
				RoleControl.Size(), textColor, textX, lineRect, true)
		}
		cursorY += lineHeight
	}
	compositeLayerAlpha(dst, t.Rect, layer, progress)
}
