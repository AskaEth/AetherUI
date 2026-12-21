// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"image/color"
	"image/draw"
	"strconv"
	"strings"
)

// Code card metrics mirror the Web .ae-code-card rules and tokens.spacing values.
const (
	// Web .ae-code-card pre font-size .875rem = 14px.
	codeFontSize = 14
	// Web .ae-code-card pre line-height 1.45 -> 20px (aligns with RoleControl line height).
	codeLineHeight = 20
	// tokens.spacing[1] = 8: code content inline padding.
	codeHorizontalPadding = 8 // tokens.spacing[1]
	// tokens.spacing[1] = 8: gap between line number and gutter divider.
	codeGutterNumberPadding = 8 // tokens.spacing[1]
	// Web code card header row height: tokens.spacing[4] + tokens.spacing[1] = 32.
	codeHeaderHeight = 32 // tokens.spacing[4] + tokens.spacing[1]
	// Web .ae-code-card pre margin-top 1rem -> tokens.spacing[3] = 16.
	codeTopGap = 16 // tokens.spacing[3]
	// tokens.spacing[1] = 8: gap between header items.
	codeHeaderGap = 8 // tokens.spacing[1]
	// Web .ae-badge min-height 24px.
	codeBadgeHeight = 24
	// Web .ae-badge horizontal padding 9px (see AetherBadge).
	codeBadgePaddingH = 9
	// Copy button height aligned with the language badge.
	codeCopyHeight = codeBadgeHeight
	// tokens.spacing[2] = 12: copy button horizontal padding.
	codeCopyPaddingH = 12 // tokens.spacing[2]
	// tokens.spacing[6] * 8 = 384: minimum content width / max code viewport height.
	codeMinContentWidth = 384 // tokens.spacing[6] * 8
	// Web .ae-data-scroll max-height 24rem = 384px.
	codeMaxCodeHeight = 384 // tokens.spacing[6] * 8
	// tokens.spacing[6] * 10 = 480: preferred wrapped code width.
	codePreferredWidth = 480 // tokens.spacing[6] * 10
	// Web tab-size: 4.
	codeTabSize = 4
	// Web :root --ae-code-row-stripe light rgb(74 88 124 / 3%).
	codeStripeLightAlpha = 0.03
	// Web dark --ae-code-row-stripe rgb(230 234 255 / 4%).
	codeStripeDarkAlpha = 0.04
	// Web --ae-code-gutter-line uses 18% alpha in both themes.
	codeGutterLineAlpha = 0.18
)

var (
	codeStripeLightRGB  = ParseHex("#4a587c")
	codeStripeDarkRGB   = ParseHex("#e6eaff")
	codeGutterLineLight = ParseHex("#535a78")
	codeGutterLineDark  = ParseHex("#e0e6ff")
	codeCopyLabel       = "COPY CODE"
	codeCopiedLabel     = "COPIED"
	codeDefaultTitle    = "CODE"
	codeDefaultLanguage = "text"
)

// AetherCodeCard renders a code card: title, language badge, optional meta, line-number
// gutter with a quiet vertical divider, odd/even row stripes, wrap toggle and a copy
// state/callback helper. The card surface follows ContainerMode (ContainerOff by default:
// no card background/wash/shadow while the header, badge, copy pill and code area stay
// rendered) plus local surface/transparency/radius overrides. When Wrap is false long
// lines are clipped and can be shifted with ScrollX; when Wrap is true lines wrap inside
// the code column while keeping the gutter. No solid border and no inner shadow are drawn.
type AetherCodeCard struct {
	Component
	Title       string
	Language    string
	Meta        string
	Code        string
	LineNumbers bool
	Wrap        bool
	Copied      bool
	Disabled    bool
	CopyHovered bool
	CopyFocus   bool
	ScrollX     int
	CopyAction  func()
	Rect        Rect
}

func NewCodeCard(theme *Theme) *AetherCodeCard {
	return &AetherCodeCard{
		Component:   NewComponent(theme),
		Title:       codeDefaultTitle,
		Language:    codeDefaultLanguage,
		LineNumbers: true,
	}
}

func NewCodeCardWithCode(theme *Theme, title, language, code string) *AetherCodeCard {
	card := NewCodeCard(theme)
	card.Title = title
	card.SetLanguage(language)
	card.Code = code
	return card
}

// SetLanguage trims the language label; blank labels normalise to "text".
func (c *AetherCodeCard) SetLanguage(language string) {
	trimmed := strings.TrimSpace(language)
	if trimmed == "" {
		trimmed = codeDefaultLanguage
	}
	c.Language = trimmed
}

func (c *AetherCodeCard) SetCopyAction(action func()) { c.CopyAction = action }

// PerformCopy triggers the copy callback and marks the semantic copied state. It returns
// false when the card is disabled.
func (c *AetherCodeCard) PerformCopy() bool {
	if c.Disabled {
		return false
	}
	c.Copied = true
	if c.CopyAction != nil {
		c.CopyAction()
	}
	return true
}

func (c *AetherCodeCard) ResetCopied() { c.Copied = false }

func (c *AetherCodeCard) copyLabel() string {
	if c.Copied {
		return codeCopiedLabel
	}
	return codeCopyLabel
}

// charAdvance is the monospaced advance of one bitmap glyph in the built-in 5x7 font.
func (c *AetherCodeCard) charAdvance() int {
	return 6 * textScale(codeFontSize)
}

// CharWidth exposes the measured monospaced glyph advance used for gutters and wrapping.
func (c *AetherCodeCard) CharWidth() int { return c.charAdvance() }

func (c *AetherCodeCard) lines() []string {
	if c.Code == "" {
		return []string{""}
	}
	normalized := strings.ReplaceAll(c.Code, "\r\n", "\n")
	normalized = strings.ReplaceAll(normalized, "\r", "\n")
	return strings.Split(normalized, "\n")
}

func (c *AetherCodeCard) expandTabs(line string) string {
	if !strings.Contains(line, "\t") {
		return line
	}
	return strings.ReplaceAll(line, "\t", strings.Repeat(" ", codeTabSize))
}

func (c *AetherCodeCard) LineCount() int { return len(c.lines()) }

// LineHeight returns the fixed editor-like row height used for code lines.
func (c *AetherCodeCard) LineHeight() int { return codeLineHeight }

// GutterWidth is the line-number column width based on the widest line number.
func (c *AetherCodeCard) GutterWidth() int {
	digits := len(strconv.Itoa(maxInt(1, c.LineCount())))
	return c.charAdvance()*digits + codeGutterNumberPadding*2
}

func (c *AetherCodeCard) contentInset() int {
	return CardChrome + c.theme().Density.CardPadding()
}

func (c *AetherCodeCard) effectiveSize() (int, int) {
	if c.Rect.W <= 0 || c.Rect.H <= 0 {
		return c.PreferredSize()
	}
	return c.Rect.W, c.Rect.H
}

func (c *AetherCodeCard) codeTextWidth(areaWidth int) int {
	gutter := 0
	if c.LineNumbers {
		gutter = c.GutterWidth()
	}
	return maxInt(1, areaWidth-gutter-codeHorizontalPadding)
}

func (c *AetherCodeCard) wrapSegments(line string, maxWidth int) []string {
	if line == "" {
		return []string{""}
	}
	limit := maxInt(1, maxWidth)
	advance := c.charAdvance()
	runes := []rune(line)
	segments := make([]string, 0, 1+len(runes)*advance/limit)
	start := 0
	for i := range runes {
		width := (i - start + 1) * advance
		if i > start && width > limit {
			segments = append(segments, string(runes[start:i]))
			start = i
		}
	}
	segments = append(segments, string(runes[start:]))
	return segments
}

// VisualRowCount returns the number of editor rows after wrapping at the current width.
func (c *AetherCodeCard) VisualRowCount() int {
	w, _ := c.effectiveSize()
	areaWidth := w - c.contentInset()*2
	if areaWidth <= 0 {
		areaWidth = codePreferredWidth
	}
	if !c.Wrap {
		return maxInt(1, c.LineCount())
	}
	textWidth := c.codeTextWidth(areaWidth)
	rows := 0
	for _, line := range c.lines() {
		rows += len(c.wrapSegments(c.expandTabs(line), textWidth))
	}
	return maxInt(1, rows)
}

func (c *AetherCodeCard) naturalCodeWidth() int {
	maxText := 0
	for _, line := range c.lines() {
		expanded := c.expandTabs(line)
		tw, _ := MeasureText(expanded, codeFontSize)
		if tw > maxText {
			maxText = tw
		}
	}
	gutter := 0
	if c.LineNumbers {
		gutter = c.GutterWidth()
	}
	return gutter + codeHorizontalPadding*2 + maxText
}

func (c *AetherCodeCard) badgeWidth() int {
	label := c.Language
	if label == "" {
		label = codeDefaultLanguage
	}
	tw, _ := MeasureText(label, RoleCaption.Size())
	if RoleCaption.Weight() >= 600 {
		tw++
	}
	return maxInt(40, tw+codeBadgePaddingH*2)
}

func (c *AetherCodeCard) copyWidth() int {
	w1, _ := MeasureText(codeCopyLabel, RoleCaption.Size())
	w2, _ := MeasureText(codeCopiedLabel, RoleCaption.Size())
	w := maxInt(w1, w2)
	if RoleCaption.Weight() >= 600 {
		w++
	}
	return w + codeCopyPaddingH*2
}

func (c *AetherCodeCard) headerRequiredWidth() int {
	titleW, _ := MeasureText(c.Title, RoleBody.Size())
	if c.Title != "" {
		titleW++
	}
	width := c.badgeWidth() + codeHeaderGap + titleW
	if c.Meta != "" {
		metaW, _ := MeasureText(c.Meta, RoleCaption.Size())
		width += codeHeaderGap + metaW
	}
	width += codeHeaderGap + c.copyWidth()
	return width
}

func (c *AetherCodeCard) PreferredSize() (int, int) {
	inset := c.contentInset()
	contentWidth := maxInt(codeMinContentWidth, c.headerRequiredWidth())
	if !c.Wrap {
		contentWidth = maxInt(contentWidth, c.naturalCodeWidth())
	} else {
		contentWidth = maxInt(contentWidth, codePreferredWidth)
	}
	rows := c.LineCount()
	if c.Wrap {
		rows = 0
		textWidth := c.codeTextWidth(contentWidth)
		for _, line := range c.lines() {
			rows += len(c.wrapSegments(c.expandTabs(line), textWidth))
		}
		rows = maxInt(1, rows)
	}
	codeHeight := minInt(codeMaxCodeHeight, maxInt(codeLineHeight, rows*codeLineHeight))
	height := inset*2 + codeHeaderHeight + codeTopGap + codeHeight
	return contentWidth + inset*2, height
}

// CopyBounds returns the copy pill rectangle for the current effective size.
func (c *AetherCodeCard) CopyBounds() Rect {
	w, _ := c.effectiveSize()
	inset := c.contentInset()
	contentX := inset
	contentY := inset
	contentW := maxInt(0, w-inset*2)
	copyW := c.copyWidth()
	return Rect{
		X: contentX + contentW - copyW,
		Y: contentY + (codeHeaderHeight-codeCopyHeight)/2,
		W: copyW,
		H: codeCopyHeight,
	}
}

// CodeBounds returns the code viewport rectangle for the current effective size.
func (c *AetherCodeCard) CodeBounds() Rect {
	w, h := c.effectiveSize()
	inset := c.contentInset()
	contentX := inset
	contentY := inset
	contentW := maxInt(0, w-inset*2)
	contentH := maxInt(0, h-inset*2)
	codeY := contentY + codeHeaderHeight + codeTopGap
	codeH := maxInt(0, contentY+contentH-codeY)
	return Rect{contentX, codeY, contentW, codeH}
}

func (c *AetherCodeCard) maxLineWidth() int {
	maxText := 0
	for _, line := range c.lines() {
		expanded := c.expandTabs(line)
		tw, _ := MeasureText(expanded, codeFontSize)
		if tw > maxText {
			maxText = tw
		}
	}
	return maxText
}

// MaxScrollX returns the largest horizontal scroll offset for the unwrapped code column.
func (c *AetherCodeCard) MaxScrollX() int {
	if c.Wrap {
		return 0
	}
	bounds := c.CodeBounds()
	textWidth := c.codeTextWidth(bounds.W)
	if textWidth <= 0 {
		return 0
	}
	return maxInt(0, c.maxLineWidth()-textWidth)
}

// SetScrollX sets the horizontal clipping offset (clamped to 0..MaxScrollX). Wrap mode
// pins the offset to zero.
func (c *AetherCodeCard) SetScrollX(x int) {
	if c.Wrap {
		c.ScrollX = 0
		return
	}
	c.ScrollX = clampInt(x, 0, c.MaxScrollX())
}

func (c *AetherCodeCard) ScrollBy(dx int) {
	c.SetScrollX(c.ScrollX + dx)
}

func (c *AetherCodeCard) effectiveScrollX() int {
	if c.Wrap {
		return 0
	}
	return clampInt(c.ScrollX, 0, c.MaxScrollX())
}

func (c *AetherCodeCard) stripeColor(mode ThemeMode) color.NRGBA {
	if mode == ThemeDark {
		return WithAlpha(codeStripeDarkRGB, codeStripeDarkAlpha)
	}
	return WithAlpha(codeStripeLightRGB, codeStripeLightAlpha)
}

func (c *AetherCodeCard) gutterLineColor(mode ThemeMode) color.NRGBA {
	if mode == ThemeDark {
		return WithAlpha(codeGutterLineDark, codeGutterLineAlpha)
	}
	return WithAlpha(codeGutterLineLight, codeGutterLineAlpha)
}

func (c *AetherCodeCard) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if c.Rect.W <= 0 || c.Rect.H <= 0 {
		w, h := c.PreferredSize()
		c.Rect.W, c.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, c.Rect.W, c.Rect.H))
	c.paint(layer)
	if c.Disabled {
		compositeLayerAlpha(dst, c.Rect, layer, disabledAlpha)
	} else {
		compositeLayer(dst, c.Rect, layer)
	}
}

func (c *AetherCodeCard) paint(layer *image.NRGBA) {
	style := c.ResolveSurfaceStyle()
	palette := c.Palette()
	theme := c.theme()
	mode := theme.ThemeMode
	radius := float64(c.EffectiveRadius(ShapePanel))
	shape := (Rect{0, 0, c.Rect.W, c.Rect.H}).Inset(CardChrome)

	if c.EffectiveContainerMode() == ContainerOn && shape.W > 0 && shape.H > 0 {
		PaintShadows(layer, shape, radius, Shadows(mode))
		PaintGlassSurface(layer, shape, radius, theme, style,
			palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
			style.FillOpacity, true)
	}

	inset := c.contentInset()
	contentX := inset
	contentY := inset
	contentW := maxInt(0, c.Rect.W-inset*2)
	contentH := maxInt(0, c.Rect.H-inset*2)
	if contentW <= 0 || contentH <= 0 {
		return
	}

	// Header: language badge, title, meta, copy pill.
	badgeW := c.badgeWidth()
	badgeRect := Rect{contentX, contentY + (codeHeaderHeight-codeBadgeHeight)/2, badgeW, codeBadgeHeight}
	badgeRadius := float64(c.EffectiveRadius(ShapeMicro))
	PaintGlassSurface(layer, badgeRect, badgeRadius, theme, style,
		palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
		style.FillOpacity, true)
	badgeLabel := c.Language
	if badgeLabel == "" {
		badgeLabel = codeDefaultLanguage
	}
	badgeFitted := fitTextWidth(badgeLabel, RoleCaption.Size(), maxInt(0, badgeRect.W-codeBadgePaddingH*2))
	DrawTextCentered(layer, badgeFitted, RoleCaption.Size(), palette.Color(ColorText), badgeRect,
		RoleCaption.Weight() >= 600)

	copyRect := c.CopyBounds()
	c.paintCopyButton(layer, copyRect, style, palette, theme)

	rightLimit := copyRect.X - codeHeaderGap
	cursorX := badgeRect.X + badgeRect.W + codeHeaderGap
	metaW := 0
	if c.Meta != "" {
		metaW, _ = MeasureText(c.Meta, RoleCaption.Size())
	}
	titleAvailable := maxInt(0, rightLimit-cursorX)
	if c.Meta != "" {
		titleAvailable = maxInt(0, titleAvailable-metaW-codeHeaderGap)
	}
	if c.Title != "" && titleAvailable > 0 {
		title := fitTextWidth(c.Title, RoleBody.Size(), titleAvailable)
		if title != "" {
			DrawTextLeft(layer, title, RoleBody.Size(), palette.Color(ColorText), cursorX,
				Rect{contentX, contentY, rightLimit - contentX, codeHeaderHeight}, true)
			tw, _ := MeasureText(title, RoleBody.Size())
			tw++
			if tw > titleAvailable {
				tw = titleAvailable
			}
			cursorX += tw
			if c.Meta != "" {
				cursorX += codeHeaderGap
			}
		}
	}
	if c.Meta != "" && cursorX < rightLimit {
		meta := fitTextWidth(c.Meta, RoleCaption.Size(), rightLimit-cursorX)
		if meta != "" {
			DrawTextLeft(layer, meta, RoleCaption.Size(), palette.Color(ColorMuted), cursorX,
				Rect{contentX, contentY, rightLimit - contentX, codeHeaderHeight}, false)
		}
	}

	// Code viewport.
	codeY := contentY + codeHeaderHeight + codeTopGap
	codeH := maxInt(0, contentY+contentH-codeY)
	if codeH <= 0 {
		return
	}
	c.paintCode(layer, Rect{contentX, codeY, contentW, codeH}, palette, theme)
}

func (c *AetherCodeCard) paintCopyButton(layer *image.NRGBA, rect Rect, style SurfaceStyle,
	palette Palette, theme *Theme) {
	if rect.W <= 0 || rect.H <= 0 {
		return
	}
	radius := float64(c.EffectiveRadius(ShapeMicro))
	base := palette.Color(ColorSoft)
	tint := palette.Color(ColorMist)
	pair := palette.Color(ColorPeach)
	textColor := palette.Color(ColorText)
	if c.Copied {
		base = palette.Color(ColorSuccessSoft)
		tint = palette.Color(ColorMint)
		pair = palette.Color(ColorMint)
		textColor = palette.Color(ColorSuccess)
	}
	fill := 1.0
	if style.Translucent {
		fill = style.SoftOpacity
	}
	PaintGlassSurface(layer, rect, radius, theme, style, base, tint, pair, fill, true)
	if c.CopyHovered && !c.Disabled {
		drawMaskedUniform(layer, rect, WithAlpha(palette.Color(ColorMist), style.HoverOpacity),
			RoundedMask(rect.W, rect.H, radius))
	}
	label := fitTextWidth(c.copyLabel(), RoleCaption.Size(), maxInt(0, rect.W-codeCopyPaddingH*2))
	DrawTextCentered(layer, label, RoleCaption.Size(), textColor, rect, RoleCaption.Weight() >= 600)
	if c.CopyFocus || c.Copied {
		PaintFocusRing(layer, rect, radius, palette.Color(ColorPrimary), theme)
	}
}

func (c *AetherCodeCard) paintCode(layer *image.NRGBA, viewport Rect,
	palette Palette, theme *Theme) {
	if viewport.W <= 0 || viewport.H <= 0 {
		return
	}
	mode := theme.ThemeMode
	codeLayer := image.NewNRGBA(image.Rect(0, 0, viewport.W, viewport.H))

	gutter := 0
	if c.LineNumbers {
		gutter = c.GutterWidth()
	}
	codeStartX := gutter + codeHorizontalPadding
	textWidth := c.codeTextWidth(viewport.W)
	scrollX := c.effectiveScrollX()
	stripe := c.stripeColor(mode)
	gutterLine := c.gutterLineColor(mode)
	codeColor := palette.Color(ColorText)
	mutedColor := palette.Color(ColorMuted)

	glyphH := 7 * textScale(codeFontSize)
	textOffsetY := maxInt(0, (codeLineHeight-glyphH)/2)

	textW := maxInt(0, viewport.W-codeStartX)
	textLayer := image.NewNRGBA(image.Rect(0, 0, maxInt(1, textW), viewport.H))

	sourceLines := c.lines()
	rowIndex := 0
	for i, source := range sourceLines {
		lineTop := rowIndex * codeLineHeight
		if lineTop >= viewport.H {
			break
		}
		expanded := c.expandTabs(source)
		var segments []string
		if c.Wrap {
			segments = c.wrapSegments(expanded, textWidth)
		} else {
			segments = []string{expanded}
		}
		if i%2 == 0 {
			stripeH := minInt(viewport.H-lineTop, len(segments)*codeLineHeight)
			fillRect(codeLayer, Rect{0, lineTop, viewport.W, stripeH}, stripe)
		}
		if c.LineNumbers {
			number := strconv.Itoa(i + 1)
			numberW, _ := MeasureText(number, codeFontSize)
			numberX := maxInt(0, gutter-codeGutterNumberPadding-numberW)
			DrawText(codeLayer, number, codeFontSize, mutedColor, numberX, lineTop+textOffsetY, false)
		}
		for s, segment := range segments {
			rowTop := (rowIndex + s) * codeLineHeight
			if rowTop >= viewport.H {
				break
			}
			if segment == "" {
				continue
			}
			DrawText(textLayer, segment, codeFontSize, codeColor,
				-scrollX, rowTop+textOffsetY, false)
		}
		rowIndex += len(segments)
	}
	if c.LineNumbers && gutter > 0 {
		contentHeight := minInt(viewport.H, maxInt(codeLineHeight, rowIndex*codeLineHeight))
		fillRect(codeLayer, Rect{gutter, 0, 1, contentHeight}, gutterLine)
	}
	if textW > 0 {
		draw.Draw(codeLayer, image.Rect(codeStartX, 0, codeStartX+textW, viewport.H),
			textLayer, image.Point{}, draw.Over)
	}
	draw.Draw(layer, viewport.Bounds(), codeLayer, image.Point{}, draw.Over)
}
