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

// StatusTone selects neutral or semantic success/warning/danger colouring for content
// components (empty-state icons, stat trends and summary values).
type StatusTone int

const (
	StatusNeutral StatusTone = iota
	StatusSuccess
	StatusWarning
	StatusDanger
)

func (t StatusTone) Key() string {
	switch t {
	case StatusSuccess:
		return "success"
	case StatusWarning:
		return "warning"
	case StatusDanger:
		return "danger"
	default:
		return "neutral"
	}
}

func StatusToneFromKey(key string) StatusTone {
	switch strings.ToLower(strings.TrimSpace(key)) {
	case "success":
		return StatusSuccess
	case "warning":
		return StatusWarning
	case "danger":
		return StatusDanger
	default:
		return StatusNeutral
	}
}

type tonePalette struct {
	text, soft, tint, pair color.NRGBA
}

func resolveToneColors(p Palette, tone StatusTone) tonePalette {
	switch tone {
	case StatusSuccess:
		return tonePalette{
			text: p.Color(ColorSuccess),
			soft: p.Color(ColorSuccessSoft),
			tint: p.Color(ColorMint),
			pair: p.Color(ColorMint),
		}
	case StatusWarning:
		return tonePalette{
			text: p.Color(ColorWarning),
			soft: p.Color(ColorWarningSoft),
			tint: p.Color(ColorPeach),
			pair: p.Color(ColorPeach),
		}
	case StatusDanger:
		return tonePalette{
			text: p.Color(ColorDanger),
			soft: p.Color(ColorDangerSoft),
			tint: p.Color(ColorDangerSoft),
			pair: p.Color(ColorDangerSoft),
		}
	default:
		return tonePalette{
			text: p.Color(ColorText),
			soft: p.Color(ColorSoft),
			tint: p.Color(ColorMist),
			pair: p.Color(ColorPeach),
		}
	}
}

// paintGlassButtonShape paints a compact self-contained button shape with a directional
// soft shadow, glass surface and centred label.
func paintGlassButtonShape(dst *image.NRGBA, rect Rect, label string, variant ButtonVariant,
	style SurfaceStyle, palette Palette, theme *Theme, radius float64) {
	if dst == nil || rect.W <= 1 || rect.H <= 1 {
		return
	}
	PaintSoftShadow(dst, rect, radius, ShadowDirectional(theme.ThemeMode))
	var base, textColor, tint, pair color.NRGBA
	var fill float64
	switch variant {
	case ButtonPrimary:
		base = palette.Color(ColorPrimary)
		textColor = palette.Color(ColorOnPrimary)
		tint, pair = base, base
		fill = style.ActionOpacity
	case ButtonDanger:
		base = palette.Color(ColorDanger)
		textColor = palette.Color(ColorOnDanger)
		tint, pair = base, base
		fill = style.ActionOpacity
	default:
		base = palette.Color(ColorSurface)
		textColor = palette.Color(ColorText)
		tint = palette.Color(ColorMist)
		pair = palette.Color(ColorPeach)
		fill = style.FillOpacity
	}
	PaintGlassSurface(dst, rect, radius, theme, style, base, tint, pair, fill, true)
	if label != "" {
		fitted := fitTextWidth(label, RoleControl.Size(), maxInt(0, rect.W-16))
		DrawTextCentered(dst, fitted, RoleControl.Size(), textColor, rect, RoleControl.Weight() >= 600)
	}
}

// drawTextRight draws text right-aligned inside rect, vertically centred.
func drawTextRight(dst *image.NRGBA, text string, size int, c color.NRGBA, rect Rect, bold bool) {
	if dst == nil || text == "" || rect.W <= 0 {
		return
	}
	w, h := MeasureText(text, size)
	if bold && w > 0 {
		w++
	}
	x := rect.X + rect.W - w
	y := rect.Y + (rect.H-h)/2
	DrawText(dst, text, size, c, x, y, bold)
}

// paintRing paints an anti-aliased circular outline.
func paintRing(dst *image.NRGBA, cx, cy, radius, thickness float64, c color.NRGBA, alpha float64) {
	if dst == nil || radius <= 0 || thickness <= 0 || alpha <= 0 {
		return
	}
	half := thickness / 2
	b := dst.Bounds()
	minX := maxInt(b.Min.X, int(math.Floor(cx-radius-half-1)))
	maxX := minInt(b.Max.X, int(math.Ceil(cx+radius+half+1)))
	minY := maxInt(b.Min.Y, int(math.Floor(cy-radius-half-1)))
	maxY := minInt(b.Max.Y, int(math.Ceil(cy+radius+half+1)))
	for y := minY; y < maxY; y++ {
		py := float64(y) + 0.5
		for x := minX; x < maxX; x++ {
			px := float64(x) + 0.5
			d := math.Abs(math.Hypot(px-cx, py-cy) - radius)
			cov := clamp01(half + 0.5 - d)
			if cov > 0 {
				blendPixelOver(dst, x, y, c, cov*alpha)
			}
		}
	}
}

// EmptyStateIcon selects the decorative glyph inside the empty-state icon disc.
type EmptyStateIcon int

const (
	EmptyStateIconInbox EmptyStateIcon = iota
	EmptyStateIconSearch
	EmptyStateIconAlert
	EmptyStateIconCheck
)

func (i EmptyStateIcon) Key() string {
	switch i {
	case EmptyStateIconSearch:
		return "search"
	case EmptyStateIconAlert:
		return "alert"
	case EmptyStateIconCheck:
		return "check"
	default:
		return "inbox"
	}
}

func EmptyStateIconFromKey(key string) EmptyStateIcon {
	switch strings.ToLower(strings.TrimSpace(key)) {
	case "search":
		return EmptyStateIconSearch
	case "alert", "warning", "danger":
		return EmptyStateIconAlert
	case "check", "success":
		return EmptyStateIconCheck
	default:
		return EmptyStateIconInbox
	}
}

// EmptyStateAction is an optional action button shape rendered in the empty-state action
// row. Variants reuse AetherButton semantics (primary/secondary/danger).
type EmptyStateAction struct {
	Label   string
	Variant ButtonVariant
}

// Empty state metrics mirror the Web .ae-empty-state rules and tokens.spacing values.
const (
	// tokens.spacing[6] * 8 = 384: preferred content width.
	emptyStatePreferredWidth = 384 // tokens.spacing[6] * 8
	// tokens.spacing[6] = 48: Web --ae-state-icon-size default icon disc.
	emptyStateIconSize = 48 // tokens.spacing[6]
	// tokens.spacing[2] = 12: vertical gap between icon, title, description and actions.
	emptyStateGap = 12 // tokens.spacing[2]
	// tokens.spacing[1] = 8: horizontal and wrapped-row gap between action buttons.
	emptyStateActionGap = 8 // tokens.spacing[1]
	// tokens.spacing[6] = 48: minimum action button width (also matches tabs min width).
	emptyStateMinActionWidth = 48 // tokens.spacing[6]
	// tokens.spacing[3] = 16: action button horizontal padding.
	emptyStateActionPaddingH = 16 // tokens.spacing[3]
	// Decorative glyph stroke width in logical pixels.
	emptyStateGlyphStroke = 2.2
)

// AetherEmptyState renders a centred empty/error state: a soft 48px icon disc (accent or
// semantic tone), bold title, optional multi-line muted description and optional action
// button shapes laid out in wrapping rows. The root surface follows ContainerMode
// (ContainerOff by default: icon, text and actions stay rendered) plus local
// surface/transparency/radius/container overrides with PANEL corners. No solid border and
// no inner shadow are drawn.
type AetherEmptyState struct {
	Component
	Title       string
	Description string
	Icon        EmptyStateIcon
	Tone        StatusTone
	Actions     []EmptyStateAction
	Rect        Rect
}

func NewEmptyState(theme *Theme, title, description string) *AetherEmptyState {
	return &AetherEmptyState{
		Component:   NewComponent(theme),
		Title:       title,
		Description: description,
		Icon:        EmptyStateIconInbox,
		Tone:        StatusNeutral,
	}
}

func (e *AetherEmptyState) AddAction(label string, variant ButtonVariant) int {
	e.Actions = append(e.Actions, EmptyStateAction{Label: label, Variant: variant})
	return len(e.Actions) - 1
}

func (e *AetherEmptyState) descriptionLines() []string {
	if e.Description == "" {
		return nil
	}
	return strings.Split(e.Description, "\n")
}

func (e *AetherEmptyState) actionWidth(action EmptyStateAction) int {
	w, _ := MeasureText(action.Label, RoleControl.Size())
	if RoleControl.Weight() >= 600 && w > 0 {
		w++
	}
	return maxInt(emptyStateMinActionWidth, w+emptyStateActionPaddingH*2)
}

func (e *AetherEmptyState) actionHeight() int {
	if len(e.Actions) == 0 {
		return 0
	}
	return e.theme().Density.ControlHeight()
}

func (e *AetherEmptyState) actionRows(contentW int) [][]int {
	if len(e.Actions) == 0 {
		return nil
	}
	var rows [][]int
	var current []int
	x := 0
	for i, action := range e.Actions {
		w := e.actionWidth(action)
		if len(current) > 0 && x+w > contentW {
			rows = append(rows, current)
			current = nil
			x = 0
		}
		current = append(current, i)
		x += w + emptyStateActionGap
	}
	if len(current) > 0 {
		rows = append(rows, current)
	}
	return rows
}

func (e *AetherEmptyState) blockHeight(contentW int) int {
	height := emptyStateIconSize
	if e.Title != "" {
		height += emptyStateGap + RoleSectionTitle.LineHeight()
	}
	if lines := e.descriptionLines(); len(lines) > 0 {
		height += emptyStateGap + len(lines)*RoleControl.LineHeight()
	}
	if rows := e.actionRows(contentW); len(rows) > 0 {
		height += emptyStateGap + len(rows)*e.actionHeight() + (len(rows)-1)*emptyStateActionGap
	}
	return height
}

func (e *AetherEmptyState) PreferredSize() (int, int) {
	inset := CardChrome + e.theme().Density.CardPadding()
	contentW := emptyStatePreferredWidth
	if e.Title != "" {
		if w, _ := MeasureText(e.Title, RoleSectionTitle.Size()); w > 0 {
			if RoleSectionTitle.Weight() >= 600 {
				w++
			}
			if w > contentW {
				contentW = w
			}
		}
	}
	for _, line := range e.descriptionLines() {
		if w, _ := MeasureText(line, RoleControl.Size()); w > contentW {
			contentW = w
		}
	}
	if len(e.Actions) > 0 {
		rowW := 0
		for i, action := range e.Actions {
			rowW += e.actionWidth(action)
			if i > 0 {
				rowW += emptyStateActionGap
			}
		}
		if rowW > contentW {
			contentW = rowW
		}
	}
	if contentW < 1 {
		contentW = 1
	}
	contentH := e.blockHeight(contentW)
	return contentW + inset*2, contentH + inset*2
}

type emptyStateLayout struct {
	shape   Rect
	content Rect
	icon    Rect
	title   Rect
	desc    []Rect
	actions []Rect
}

func (e *AetherEmptyState) computeLayout(width, height int) emptyStateLayout {
	var layout emptyStateLayout
	if width <= 0 || height <= 0 {
		return layout
	}
	inset := CardChrome + e.theme().Density.CardPadding()
	layout.shape = (Rect{0, 0, width, height}).Inset(CardChrome)
	layout.content = Rect{inset, inset, maxInt(0, width-inset*2), maxInt(0, height-inset*2)}
	if layout.content.W <= 0 || layout.content.H <= 0 {
		return layout
	}
	blockH := e.blockHeight(layout.content.W)
	startY := layout.content.Y + maxInt(0, (layout.content.H-blockH)/2)
	iconX := layout.content.X + maxInt(0, (layout.content.W-emptyStateIconSize)/2)
	layout.icon = Rect{iconX, startY, emptyStateIconSize, emptyStateIconSize}
	y := startY + emptyStateIconSize
	if e.Title != "" {
		y += emptyStateGap
		layout.title = Rect{layout.content.X, y, layout.content.W, RoleSectionTitle.LineHeight()}
		y += RoleSectionTitle.LineHeight()
	}
	lines := e.descriptionLines()
	if len(lines) > 0 {
		y += emptyStateGap
		for range lines {
			layout.desc = append(layout.desc, Rect{layout.content.X, y, layout.content.W, RoleControl.LineHeight()})
			y += RoleControl.LineHeight()
		}
	}
	rows := e.actionRows(layout.content.W)
	if len(rows) > 0 {
		y += emptyStateGap
		actionH := e.actionHeight()
		for _, row := range rows {
			rowW := 0
			for i, index := range row {
				if i > 0 {
					rowW += emptyStateActionGap
				}
				rowW += e.actionWidth(e.Actions[index])
			}
			x := layout.content.X + maxInt(0, (layout.content.W-rowW)/2)
			for _, index := range row {
				w := e.actionWidth(e.Actions[index])
				layout.actions = append(layout.actions, Rect{x, y, w, actionH})
				x += w + emptyStateActionGap
			}
			y += actionH + emptyStateActionGap
		}
	}
	return layout
}

func (e *AetherEmptyState) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if e.Rect.W <= 0 || e.Rect.H <= 0 {
		w, h := e.PreferredSize()
		e.Rect.W, e.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, e.Rect.W, e.Rect.H))
	e.paint(layer)
	compositeLayer(dst, e.Rect, layer)
}

func (e *AetherEmptyState) paint(layer *image.NRGBA) {
	style := e.ResolveSurfaceStyle()
	palette := e.Palette()
	theme := e.theme()
	layout := e.computeLayout(e.Rect.W, e.Rect.H)
	if layout.shape.W <= 0 || layout.shape.H <= 0 || layout.content.W <= 0 {
		return
	}
	if e.EffectiveContainerMode() == ContainerOn {
		radius := float64(e.EffectiveRadius(ShapePanel))
		PaintShadows(layer, layout.shape, radius, Shadows(theme.ThemeMode))
		PaintGlassSurface(layer, layout.shape, radius, theme, style,
			palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
			style.FillOpacity, true)
	}
	if layout.icon.W > 0 && layout.icon.H > 0 {
		e.paintIcon(layer, layout.icon, style, palette)
	}
	if e.Title != "" && layout.title.W > 0 {
		title := fitTextWidth(e.Title, RoleSectionTitle.Size(), layout.title.W)
		DrawTextCentered(layer, title, RoleSectionTitle.Size(), palette.Color(ColorText),
			layout.title, RoleSectionTitle.Weight() >= 600)
	}
	lines := e.descriptionLines()
	for i, rect := range layout.desc {
		if i >= len(lines) || rect.W <= 0 {
			continue
		}
		line := fitTextWidth(lines[i], RoleControl.Size(), rect.W)
		DrawTextCentered(layer, line, RoleControl.Size(), palette.Color(ColorMuted), rect, false)
	}
	radius := float64(e.EffectiveRadius(ShapeControl))
	for i, rect := range layout.actions {
		if i >= len(e.Actions) {
			break
		}
		action := e.Actions[i]
		paintGlassButtonShape(layer, rect, action.Label, action.Variant, style, palette, theme, radius)
	}
}

func (e *AetherEmptyState) paintIcon(layer *image.NRGBA, rect Rect, style SurfaceStyle, palette Palette) {
	theme := e.theme()
	colors := resolveToneColors(palette, e.Tone)
	glyph := colors.text
	base := colors.soft
	tint := colors.tint
	pair := colors.pair
	fill := style.StatusOpacity
	if e.Tone == StatusNeutral {
		glyph = palette.Color(ColorAccent)
		base = palette.Color(ColorSoft)
		fill = style.SoftOpacity
	}
	radius := float64(minInt(rect.W, rect.H)) / 2.0
	PaintSoftShadow(layer, rect, radius, Shadows(theme.ThemeMode)[0])
	PaintGlassSurface(layer, rect, radius, theme, style, base, tint, pair, fill, true)
	cx := float64(rect.X) + float64(rect.W)/2.0
	cy := float64(rect.Y) + float64(rect.H)/2.0
	paintEmptyStateGlyph(layer, cx, cy, e.Icon, glyph)
}

func paintEmptyStateGlyph(dst *image.NRGBA, cx, cy float64, icon EmptyStateIcon, c color.NRGBA) {
	const stroke = emptyStateGlyphStroke
	switch icon {
	case EmptyStateIconSearch:
		paintRing(dst, cx-2, cy-2, 7, stroke, c, 1.0)
		paintCapsuleLine(dst, cx+3, cy+3, cx+9, cy+9, stroke, c, 1.0)
	case EmptyStateIconAlert:
		paintCapsuleLine(dst, cx, cy-9, cx, cy+1, stroke, c, 1.0)
		paintCircle(dst, cx, cy+7, 1.6, c, 1.0)
	case EmptyStateIconCheck:
		paintCapsuleLine(dst, cx-8, cy, cx-2, cy+6, stroke, c, 1.0)
		paintCapsuleLine(dst, cx-2, cy+6, cx+9, cy-7, stroke, c, 1.0)
	default:
		paintCapsuleLine(dst, cx-9, cy-4, cx-4, cy+5, stroke, c, 1.0)
		paintCapsuleLine(dst, cx+9, cy-4, cx+4, cy+5, stroke, c, 1.0)
		paintCapsuleLine(dst, cx-4, cy+5, cx+4, cy+5, stroke, c, 1.0)
		paintCapsuleLine(dst, cx-6, cy-7, cx+6, cy-7, stroke, c, 1.0)
	}
}

// Stat card metrics mirror the Web .ae-stat rules and tokens.spacing values.
const (
	// tokens.spacing[6] * 5 = 240: preferred content width.
	statPreferredWidth = 240 // tokens.spacing[6] * 5
	// tokens.spacing[4] = 24: Web trend pill min-height reference (24px).
	statTrendHeight = 24 // tokens.spacing[4]
	// tokens.spacing[1] = 8: trend pill horizontal padding and header gap.
	statTrendPaddingH = 8 // tokens.spacing[1]
	statHeaderGap     = 8 // tokens.spacing[1]
	// tokens.spacing[0] = 4: gap between value, meta and footer lines.
	statGap = 4 // tokens.spacing[0]
)

// AetherStat renders a metrics card: muted label, large tabular value, optional trend pill
// with semantic success/warning/danger tone, optional meta line and footer note. The root
// surface follows ContainerMode (ContainerOff by default) plus local
// surface/transparency/radius/container overrides with PANEL corners. No solid border and
// no inner shadow are drawn.
type AetherStat struct {
	Component
	Label     string
	Value     string
	Trend     string
	TrendTone StatusTone
	Meta      string
	Footer    string
	Rect      Rect
}

func NewStat(theme *Theme, label, value string) *AetherStat {
	return &AetherStat{
		Component: NewComponent(theme),
		Label:     label,
		Value:     value,
		TrendTone: StatusNeutral,
	}
}

func (s *AetherStat) trendWidth() int {
	if s.Trend == "" {
		return 0
	}
	w, _ := MeasureText(s.Trend, RoleCaption.Size())
	if w > 0 {
		w++
	}
	return w + statTrendPaddingH*2
}

func (s *AetherStat) headerHeight() int {
	if s.Label == "" && s.Trend == "" {
		return 0
	}
	h := RoleControl.LineHeight()
	if s.Trend != "" && statTrendHeight > h {
		h = statTrendHeight
	}
	return h
}

func (s *AetherStat) contentHeight() int {
	h := 0
	if header := s.headerHeight(); header > 0 {
		h = header
	}
	if s.Value != "" {
		if h > 0 {
			h += statHeaderGap
		}
		h += RolePageTitle.LineHeight()
	}
	if s.Meta != "" {
		if h > 0 {
			h += statGap
		}
		h += RoleCaption.LineHeight()
	}
	if s.Footer != "" {
		if h > 0 {
			h += statGap
		}
		h += RoleCaption.LineHeight()
	}
	return h
}

func (s *AetherStat) preferredContentWidth() int {
	w := statPreferredWidth
	headerW := 0
	if s.Label != "" {
		lw, _ := MeasureText(s.Label, RoleControl.Size())
		if lw > 0 {
			lw++
		}
		headerW = lw
	}
	if s.Trend != "" {
		if headerW > 0 {
			headerW += statHeaderGap
		}
		headerW += s.trendWidth()
	}
	if headerW > w {
		w = headerW
	}
	if s.Value != "" {
		vw, _ := MeasureText(s.Value, RolePageTitle.Size())
		if vw > 0 {
			vw++
		}
		if vw > w {
			w = vw
		}
	}
	if s.Meta != "" {
		if mw, _ := MeasureText(s.Meta, RoleCaption.Size()); mw > w {
			w = mw
		}
	}
	if s.Footer != "" {
		if fw, _ := MeasureText(s.Footer, RoleCaption.Size()); fw > w {
			w = fw
		}
	}
	return w
}

func (s *AetherStat) PreferredSize() (int, int) {
	inset := CardChrome + s.theme().Density.CardPadding()
	contentW := s.preferredContentWidth()
	contentH := s.contentHeight()
	return contentW + inset*2, contentH + inset*2
}

type statLayout struct {
	shape   Rect
	content Rect
	label   Rect
	trend   Rect
	value   Rect
	meta    Rect
	footer  Rect
}

func (s *AetherStat) computeLayout(width, height int) statLayout {
	var layout statLayout
	if width <= 0 || height <= 0 {
		return layout
	}
	inset := CardChrome + s.theme().Density.CardPadding()
	layout.shape = (Rect{0, 0, width, height}).Inset(CardChrome)
	layout.content = Rect{inset, inset, maxInt(0, width-inset*2), maxInt(0, height-inset*2)}
	if layout.content.W <= 0 || layout.content.H <= 0 {
		return layout
	}
	y := layout.content.Y
	placed := false
	if headerH := s.headerHeight(); headerH > 0 {
		trendW := s.trendWidth()
		labelW := layout.content.W
		if s.Trend != "" {
			labelW = maxInt(0, layout.content.W-trendW-statHeaderGap)
			layout.trend = Rect{
				X: layout.content.X + layout.content.W - trendW,
				Y: y + (headerH-statTrendHeight)/2,
				W: trendW,
				H: statTrendHeight,
			}
		}
		if s.Label != "" && labelW > 0 {
			layout.label = Rect{layout.content.X, y, labelW, headerH}
		}
		y += headerH
		placed = true
	}
	if s.Value != "" {
		if placed {
			y += statHeaderGap
		}
		layout.value = Rect{layout.content.X, y, layout.content.W, RolePageTitle.LineHeight()}
		y += RolePageTitle.LineHeight()
		placed = true
	}
	if s.Meta != "" {
		if placed {
			y += statGap
		}
		layout.meta = Rect{layout.content.X, y, layout.content.W, RoleCaption.LineHeight()}
		y += RoleCaption.LineHeight()
		placed = true
	}
	if s.Footer != "" {
		if placed {
			y += statGap
		}
		layout.footer = Rect{layout.content.X, y, layout.content.W, RoleCaption.LineHeight()}
	}
	return layout
}

func (s *AetherStat) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if s.Rect.W <= 0 || s.Rect.H <= 0 {
		w, h := s.PreferredSize()
		s.Rect.W, s.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, s.Rect.W, s.Rect.H))
	s.paint(layer)
	compositeLayer(dst, s.Rect, layer)
}

func (s *AetherStat) paint(layer *image.NRGBA) {
	style := s.ResolveSurfaceStyle()
	palette := s.Palette()
	theme := s.theme()
	layout := s.computeLayout(s.Rect.W, s.Rect.H)
	if layout.shape.W <= 0 || layout.shape.H <= 0 || layout.content.W <= 0 {
		return
	}
	if s.EffectiveContainerMode() == ContainerOn {
		radius := float64(s.EffectiveRadius(ShapePanel))
		PaintShadows(layer, layout.shape, radius, Shadows(theme.ThemeMode))
		PaintGlassSurface(layer, layout.shape, radius, theme, style,
			palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
			style.FillOpacity, true)
	}
	if s.Label != "" && layout.label.W > 0 {
		fitted := fitTextWidth(s.Label, RoleControl.Size(), layout.label.W)
		DrawTextLeft(layer, fitted, RoleControl.Size(), palette.Color(ColorMuted),
			layout.label.X, layout.label, true)
	}
	if s.Trend != "" && layout.trend.W > 0 {
		s.paintTrend(layer, layout.trend, style, palette)
	}
	if s.Value != "" && layout.value.W > 0 {
		fitted := fitTextWidth(s.Value, RolePageTitle.Size(), layout.value.W)
		DrawTextLeft(layer, fitted, RolePageTitle.Size(), palette.Color(ColorText),
			layout.value.X, layout.value, true)
	}
	if s.Meta != "" && layout.meta.W > 0 {
		fitted := fitTextWidth(s.Meta, RoleCaption.Size(), layout.meta.W)
		DrawTextLeft(layer, fitted, RoleCaption.Size(), palette.Color(ColorMuted),
			layout.meta.X, layout.meta, false)
	}
	if s.Footer != "" && layout.footer.W > 0 {
		fitted := fitTextWidth(s.Footer, RoleCaption.Size(), layout.footer.W)
		DrawTextLeft(layer, fitted, RoleCaption.Size(), palette.Color(ColorMuted),
			layout.footer.X, layout.footer, false)
	}
}

func (s *AetherStat) paintTrend(layer *image.NRGBA, rect Rect, style SurfaceStyle, palette Palette) {
	colors := resolveToneColors(palette, s.TrendTone)
	fill := style.StatusOpacity
	if s.TrendTone == StatusNeutral {
		fill = style.SoftOpacity
	}
	radius := float64(s.EffectiveRadius(ShapeMicro))
	drawMaskedUniform(layer, rect, WithAlpha(colors.soft, fill), RoundedMask(rect.W, rect.H, radius))
	fitted := fitTextWidth(s.Trend, RoleCaption.Size(), maxInt(0, rect.W-statTrendPaddingH*2))
	DrawTextCentered(layer, fitted, RoleCaption.Size(), colors.text, rect, true)
}

// Summary metrics mirror the Web .ae-summary rules and tokens.spacing values.
const (
	// tokens.spacing[6] * 7 = 336: preferred content width.
	summaryPreferredWidth = 336 // tokens.spacing[6] * 7
	// tokens.spacing[2] = 12: gap between header and item rows, and between key/value.
	summaryHeaderGap = 12 // tokens.spacing[2]
	summaryKeyGap    = 12 // tokens.spacing[2]
	// tokens.spacing[1] = 8: gap between items and item vertical padding.
	summaryItemGap      = 8 // tokens.spacing[1]
	summaryItemPaddingV = 8 // tokens.spacing[1]
	// tokens.spacing[2] = 12: item horizontal padding.
	summaryItemPaddingH = 12 // tokens.spacing[2]
	// tokens.spacing[0] = 4: gap between key and meta, and wrapped header note.
	summaryMetaGap       = 4 // tokens.spacing[0]
	summaryHeaderWrapGap = 4 // tokens.spacing[0]
)

// SummaryItem is one key/value summary entry with optional meta line and semantic tone.
type SummaryItem struct {
	Key   string
	Value string
	Meta  string
	Tone  StatusTone
}

// AetherSummary renders a key/value summary card: title, optional note, and flat soft
// item rows with key/optional meta on the left, right-aligned value with optional semantic
// tone (success/warning/danger). The root surface follows ContainerMode (ContainerOff by
// default: title, note and item rows stay rendered) plus local
// surface/transparency/radius/container overrides with PANEL corners. No solid border and
// no inner shadow are drawn.
type AetherSummary struct {
	Component
	Title string
	Note  string
	Items []SummaryItem
	Rect  Rect
}

func NewSummary(theme *Theme, title string) *AetherSummary {
	return &AetherSummary{
		Component: NewComponent(theme),
		Title:     title,
	}
}

func (s *AetherSummary) AddItem(key, value string) int {
	s.Items = append(s.Items, SummaryItem{Key: key, Value: value})
	return len(s.Items) - 1
}

func (s *AetherSummary) AddItemWithMeta(key, value, meta string, tone StatusTone) int {
	s.Items = append(s.Items, SummaryItem{Key: key, Value: value, Meta: meta, Tone: tone})
	return len(s.Items) - 1
}

func (s *AetherSummary) ItemCount() int { return len(s.Items) }

func (s *AetherSummary) preferredContentWidth() int {
	w := summaryPreferredWidth
	titleW := 0
	if s.Title != "" {
		if tw, _ := MeasureText(s.Title, RoleBody.Size()); tw > 0 {
			titleW = tw
			if RoleBody.Weight() >= 600 {
				titleW++
			}
			if titleW > w {
				w = titleW
			}
		}
	}
	noteW := 0
	if s.Note != "" {
		noteW, _ = MeasureText(s.Note, RoleCaption.Size())
		if noteW > w {
			w = noteW
		}
	}
	if titleW > 0 && noteW > 0 && titleW+summaryHeaderGap+noteW > w {
		w = titleW + summaryHeaderGap + noteW
	}
	for _, item := range s.Items {
		keyW := 0
		if item.Key != "" {
			if kw, _ := MeasureText(item.Key, RoleCaption.Size()); kw > 0 {
				keyW = kw + 1
			}
		}
		metaW := 0
		if item.Meta != "" {
			metaW, _ = MeasureText(item.Meta, RoleCaption.Size())
		}
		leftW := maxInt(keyW, metaW)
		valueW := 0
		if item.Value != "" {
			if vw, _ := MeasureText(item.Value, RoleBody.Size()); vw > 0 {
				valueW = vw
				if RoleBody.Weight() >= 600 {
					valueW++
				}
			}
		}
		need := leftW + summaryKeyGap + valueW + summaryItemPaddingH*2
		if need > w {
			w = need
		}
	}
	return w
}

func (s *AetherSummary) itemHeight(item SummaryItem) int {
	leftH := 0
	if item.Key != "" {
		leftH = RoleCaption.LineHeight()
	}
	if item.Meta != "" {
		if leftH > 0 {
			leftH += summaryMetaGap
		}
		leftH += RoleCaption.LineHeight()
	}
	valueH := 0
	if item.Value != "" {
		valueH = RoleBody.LineHeight()
	}
	contentH := maxInt(leftH, valueH)
	if contentH == 0 {
		contentH = RoleCaption.LineHeight()
	}
	return contentH + summaryItemPaddingV*2
}

func (s *AetherSummary) headerLayout(contentX, contentW, y int) (titleRect, noteRect Rect, height int) {
	titleW := 0
	if s.Title != "" {
		if tw, _ := MeasureText(s.Title, RoleBody.Size()); tw > 0 {
			titleW = tw
			if RoleBody.Weight() >= 600 {
				titleW++
			}
		}
	}
	noteW := 0
	if s.Note != "" {
		noteW, _ = MeasureText(s.Note, RoleCaption.Size())
	}
	titleH := RoleBody.LineHeight()
	noteH := RoleCaption.LineHeight()
	if s.Title == "" && s.Note == "" {
		return Rect{}, Rect{}, 0
	}
	if s.Title == "" {
		return Rect{}, Rect{contentX, y, contentW, noteH}, noteH
	}
	if s.Note == "" {
		return Rect{contentX, y, contentW, titleH}, Rect{}, titleH
	}
	if titleW+summaryHeaderGap+noteW <= contentW {
		titleRect = Rect{contentX, y, maxInt(0, contentW-noteW-summaryHeaderGap), titleH}
		noteRect = Rect{contentX + contentW - noteW, y + (titleH-noteH)/2, noteW, noteH}
		return titleRect, noteRect, titleH
	}
	titleRect = Rect{contentX, y, contentW, titleH}
	noteRect = Rect{contentX, y + titleH + summaryHeaderWrapGap, contentW, noteH}
	return titleRect, noteRect, titleH + summaryHeaderWrapGap + noteH
}

type summaryItemLayout struct {
	rect  Rect
	key   Rect
	value Rect
	meta  Rect
}

type summaryLayout struct {
	shape   Rect
	content Rect
	title   Rect
	note    Rect
	items   []summaryItemLayout
}

func (s *AetherSummary) computeLayout(width, height int) summaryLayout {
	var layout summaryLayout
	if width <= 0 || height <= 0 {
		return layout
	}
	inset := CardChrome + s.theme().Density.CardPadding()
	layout.shape = (Rect{0, 0, width, height}).Inset(CardChrome)
	layout.content = Rect{inset, inset, maxInt(0, width-inset*2), maxInt(0, height-inset*2)}
	if layout.content.W <= 0 || layout.content.H <= 0 {
		return layout
	}
	y := layout.content.Y
	titleRect, noteRect, headerH := s.headerLayout(layout.content.X, layout.content.W, y)
	layout.title, layout.note = titleRect, noteRect
	if headerH > 0 {
		y += headerH
	}
	if len(s.Items) == 0 {
		return layout
	}
	if headerH > 0 {
		y += summaryHeaderGap
	}
	for i, item := range s.Items {
		if i > 0 {
			y += summaryItemGap
		}
		rowH := s.itemHeight(item)
		row := Rect{layout.content.X, y, layout.content.W, rowH}
		innerX := row.X + summaryItemPaddingH
		innerW := maxInt(0, row.W-summaryItemPaddingH*2)
		keyW := 0
		if item.Key != "" {
			if kw, _ := MeasureText(item.Key, RoleCaption.Size()); kw > 0 {
				keyW = kw + 1
			}
		}
		metaW := 0
		if item.Meta != "" {
			metaW, _ = MeasureText(item.Meta, RoleCaption.Size())
		}
		leftW := minInt(maxInt(keyW, metaW), innerW)
		rightW := maxInt(0, innerW-leftW-summaryKeyGap)
		entry := summaryItemLayout{rect: row}
		contentTop := row.Y + summaryItemPaddingV
		if item.Key != "" {
			entry.key = Rect{innerX, contentTop, leftW, RoleCaption.LineHeight()}
		}
		if item.Meta != "" {
			metaY := contentTop
			if item.Key != "" {
				metaY += RoleCaption.LineHeight() + summaryMetaGap
			}
			entry.meta = Rect{innerX, metaY, leftW, RoleCaption.LineHeight()}
		}
		if item.Value != "" {
			contentH := rowH - summaryItemPaddingV*2
			valueH := RoleBody.LineHeight()
			valueY := contentTop + maxInt(0, (contentH-valueH)/2)
			entry.value = Rect{innerX + innerW - rightW, valueY, rightW, valueH}
		}
		layout.items = append(layout.items, entry)
		y += rowH
	}
	return layout
}

func (s *AetherSummary) PreferredSize() (int, int) {
	inset := CardChrome + s.theme().Density.CardPadding()
	contentW := s.preferredContentWidth()
	_, _, headerH := s.headerLayout(0, contentW, 0)
	contentH := headerH
	if len(s.Items) > 0 {
		if headerH > 0 {
			contentH += summaryHeaderGap
		}
		for i, item := range s.Items {
			if i > 0 {
				contentH += summaryItemGap
			}
			contentH += s.itemHeight(item)
		}
	}
	return contentW + inset*2, contentH + inset*2
}

func (s *AetherSummary) effectiveSize() (int, int) {
	if s.Rect.W <= 0 || s.Rect.H <= 0 {
		return s.PreferredSize()
	}
	return s.Rect.W, s.Rect.H
}

// ItemBounds returns the local bounds of summary item index, or an empty Rect.
func (s *AetherSummary) ItemBounds(index int) Rect {
	if index < 0 || index >= len(s.Items) {
		return Rect{}
	}
	w, h := s.effectiveSize()
	layout := s.computeLayout(w, h)
	if index >= len(layout.items) {
		return Rect{}
	}
	return layout.items[index].rect
}

func (s *AetherSummary) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if s.Rect.W <= 0 || s.Rect.H <= 0 {
		w, h := s.PreferredSize()
		s.Rect.W, s.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, s.Rect.W, s.Rect.H))
	s.paint(layer)
	compositeLayer(dst, s.Rect, layer)
}

func (s *AetherSummary) paint(layer *image.NRGBA) {
	style := s.ResolveSurfaceStyle()
	palette := s.Palette()
	theme := s.theme()
	layout := s.computeLayout(s.Rect.W, s.Rect.H)
	if layout.shape.W <= 0 || layout.shape.H <= 0 || layout.content.W <= 0 {
		return
	}
	if s.EffectiveContainerMode() == ContainerOn {
		radius := float64(s.EffectiveRadius(ShapePanel))
		PaintShadows(layer, layout.shape, radius, Shadows(theme.ThemeMode))
		PaintGlassSurface(layer, layout.shape, radius, theme, style,
			palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
			style.FillOpacity, true)
	}
	if s.Title != "" && layout.title.W > 0 {
		fitted := fitTextWidth(s.Title, RoleBody.Size(), layout.title.W)
		DrawTextLeft(layer, fitted, RoleBody.Size(), palette.Color(ColorText),
			layout.title.X, layout.title, true)
	}
	if s.Note != "" && layout.note.W > 0 {
		fitted := fitTextWidth(s.Note, RoleCaption.Size(), layout.note.W)
		DrawTextLeft(layer, fitted, RoleCaption.Size(), palette.Color(ColorMuted),
			layout.note.X, layout.note, false)
	}
	rowRadius := float64(s.EffectiveRadius(ShapeControl))
	for i, entry := range layout.items {
		if i >= len(s.Items) {
			break
		}
		item := s.Items[i]
		if entry.rect.W > 0 && entry.rect.H > 0 {
			drawMaskedUniform(layer, entry.rect, WithAlpha(palette.Color(ColorSoft), style.SoftOpacity),
				RoundedMask(entry.rect.W, entry.rect.H, rowRadius))
		}
		if item.Key != "" && entry.key.W > 0 {
			fitted := fitTextWidth(item.Key, RoleCaption.Size(), entry.key.W)
			DrawTextLeft(layer, fitted, RoleCaption.Size(), palette.Color(ColorMuted),
				entry.key.X, entry.key, true)
		}
		if item.Meta != "" && entry.meta.W > 0 {
			fitted := fitTextWidth(item.Meta, RoleCaption.Size(), entry.meta.W)
			DrawTextLeft(layer, fitted, RoleCaption.Size(), palette.Color(ColorMuted),
				entry.meta.X, entry.meta, false)
		}
		if item.Value != "" && entry.value.W > 0 {
			valueColor := resolveToneColors(palette, item.Tone).text
			fitted := fitTextWidth(item.Value, RoleBody.Size(), entry.value.W)
			drawTextRight(layer, fitted, RoleBody.Size(), valueColor, entry.value, true)
		}
	}
}
