// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"image/color"
	"math"
	"strconv"
	"strings"
)

// Chart metrics mirror the Web .ae-chart rules and tokens.spacing values.
const (
	// tokens.spacing[6] * 10 = 480: preferred chart content width.
	chartPreferredWidth = 480 // tokens.spacing[6] * 10
	// Web .ae-chart-plot min-height 12rem = 192px.
	chartPlotHeight = 192
	// Web sparkline .ae-chart-plot min-height 4rem = 64px.
	chartSparklinePlotHeight = 64
	// Web chart supports at most four series.
	chartMaxSeries = 4
	// tokens.spacing[3] = 16: gap between legend/title and plot frame.
	chartFrameGap = 16 // tokens.spacing[3]
	// Web sparkline frame margin-top .5rem = 8px.
	chartSparklineFrameGap = 8 // tokens.spacing[1]
	// tokens.spacing[2] = 12: legend top margin and summary top margin.
	chartLegendTopGap = 12 // tokens.spacing[2]
	chartSummaryGap   = 12 // tokens.spacing[2]
	// tokens.spacing[3] = 16: gap between legend items and axis/plot gap uses spacing[1].
	chartLegendItemGap = 16 // tokens.spacing[3]
	// tokens.spacing[0] = 4: legend row gap and times label gap.
	chartLegendRowGap = 4 // tokens.spacing[0]
	chartTimesGap     = 4 // tokens.spacing[0]
	// tokens.spacing[1] = 8: gap between axis labels and plot.
	chartAxisGap = 8 // tokens.spacing[1]
	// Legend swatch metrics.
	chartSwatchWidth   = 24
	chartSwatchTextGap = 6
	// Web .ae-chart .ae-area fill-opacity .12.
	chartAreaFillAlpha = 0.12
	// Web .ae-chart .ae-grid opacity .2.
	chartGridAlpha = 0.20
	// Web .ae-chart .ae-base baseline strength.
	chartBaselineAlpha = 0.35
	// Web .ae-chart .ae-trace stroke-width 2.5.
	chartSeriesStroke = 2.5
	// Horizontal inset for line/area coordinates inside the plot.
	chartLinePadX = 12
	// Web .ae-chart .ae-bar max group width.
	chartBarMaxGroup = 90
	// Web .ae-chart .ae-grid dash pattern 3 4.
	chartGridDashOn  = 3
	chartGridDashOff = 4
	// Hidden legend text/swatch alpha.
	chartHiddenAlpha = 0.4
)

// ChartMissing is the sentinel value for a missing sample. Any NaN or infinite sample is
// treated as missing as well, mirroring Web null/NaN/non-finite handling.
var ChartMissing = math.NaN()

// ChartValueMissing reports whether a sample should be treated as missing.
func ChartValueMissing(v float64) bool {
	return math.IsNaN(v) || math.IsInf(v, 0)
}

// ChartType selects the chart plot family.
type ChartType int

const (
	ChartLine ChartType = iota
	ChartArea
	ChartBar
	ChartSparkline
)

func (t ChartType) Key() string {
	switch t {
	case ChartArea:
		return "area"
	case ChartBar:
		return "bar"
	case ChartSparkline:
		return "sparkline"
	default:
		return "line"
	}
}

func ChartTypeFromKey(key string) ChartType {
	switch strings.ToLower(strings.TrimSpace(key)) {
	case "area":
		return ChartArea
	case "bar":
		return ChartBar
	case "sparkline":
		return ChartSparkline
	default:
		return ChartLine
	}
}

// ChartSeries holds one named data series. Values align with Labels by index; NaN and
// infinite values are missing samples and break line/area traces.
type ChartSeries struct {
	Name   string
	Values []float64
}

// AetherChart renders a line, area, bar or sparkline chart with labels, up to four
// series, grid, axis labels, legend and a data summary. Series colours use the palette
// data roles. The root surface follows ContainerMode (ContainerOff by default) plus local
// surface/transparency/radius overrides; geometry is drawn with stdlib image/draw only.
// No solid border and no inner shadow are drawn.
type AetherChart struct {
	Component
	Type          ChartType
	Title         string
	Unit          string
	Labels        []string
	Series        []ChartSeries
	Hidden        []bool
	SelectedIndex int
	Rect          Rect
}

func NewChart(theme *Theme, chartType ChartType) *AetherChart {
	return &AetherChart{
		Component:     NewComponent(theme),
		Type:          chartType,
		Title:         "TREND",
		SelectedIndex: -1,
	}
}

func (c *AetherChart) SetLabels(labels ...string) {
	c.Labels = append([]string(nil), labels...)
}

func (c *AetherChart) SeriesCount() int { return len(c.Series) }

func (c *AetherChart) ensureHidden() {
	for len(c.Hidden) < len(c.Series) {
		c.Hidden = append(c.Hidden, false)
	}
	if len(c.Hidden) > len(c.Series) {
		c.Hidden = c.Hidden[:len(c.Series)]
	}
}

// AddSeries appends a series when the name is non-empty, unique, there are fewer than
// four series and the value count unconditionally equals len(Labels) (empty labels accept
// only zero values). It returns the series index, or -1 when rejected.
func (c *AetherChart) AddSeries(name string, values ...float64) int {
	if len(c.Series) >= chartMaxSeries || strings.TrimSpace(name) == "" {
		return -1
	}
	for _, existing := range c.Series {
		if existing.Name == name {
			return -1
		}
	}
	if len(values) != len(c.Labels) {
		return -1
	}
	c.Series = append(c.Series, ChartSeries{Name: name, Values: append([]float64(nil), values...)})
	c.ensureHidden()
	c.Hidden[len(c.Series)-1] = false
	return len(c.Series) - 1
}

// SetSeriesValues replaces a series' values when the length unconditionally matches
// len(Labels) (empty labels accept only zero values).
func (c *AetherChart) SetSeriesValues(index int, values ...float64) bool {
	if index < 0 || index >= len(c.Series) {
		return false
	}
	if len(values) != len(c.Labels) {
		return false
	}
	c.Series[index].Values = append([]float64(nil), values...)
	return true
}

// ValueAt returns a series sample for a label index and whether it is a valid finite value.
func (c *AetherChart) ValueAt(series, label int) (float64, bool) {
	if series < 0 || series >= len(c.Series) || label < 0 || label >= len(c.Labels) {
		return 0, false
	}
	values := c.Series[series].Values
	if label >= len(values) {
		return 0, false
	}
	v := values[label]
	if ChartValueMissing(v) {
		return 0, false
	}
	return v, true
}

func (c *AetherChart) IsSeriesHidden(index int) bool {
	if index < 0 || index >= len(c.Series) {
		return false
	}
	if index >= len(c.Hidden) {
		return false
	}
	return c.Hidden[index]
}

// SetSeriesHidden toggles a series' visibility while keeping at least one series visible.
func (c *AetherChart) SetSeriesHidden(index int, hidden bool) bool {
	if index < 0 || index >= len(c.Series) {
		return false
	}
	c.ensureHidden()
	if hidden {
		anyVisible := false
		for i := range c.Series {
			if i != index && !c.Hidden[i] {
				anyVisible = true
				break
			}
		}
		if !anyVisible {
			return false
		}
	}
	c.Hidden[index] = hidden
	return true
}

func (c *AetherChart) ToggleSeries(index int) bool {
	if index < 0 || index >= len(c.Series) {
		return false
	}
	return c.SetSeriesHidden(index, !c.IsSeriesHidden(index))
}

func (c *AetherChart) visibleSeries() []int {
	visible := make([]int, 0, len(c.Series))
	for i := range c.Series {
		if !c.IsSeriesHidden(i) {
			visible = append(visible, i)
		}
	}
	return visible
}

func (c *AetherChart) seriesColor(index int) color.NRGBA {
	roles := [...]ColorRole{ColorDataBlue, ColorDataRose, ColorDataTeal, ColorDataSlate}
	if index < 0 {
		index = 0
	}
	return c.Color(roles[index%len(roles)])
}

func (c *AetherChart) seriesDash(index int) []int {
	switch index {
	case 1:
		return []int{9, 5}
	case 2:
		return []int{2, 5}
	case 3:
		return []int{10, 4, 2, 4}
	default:
		return nil
	}
}

func (c *AetherChart) EffectiveSelectedIndex() int {
	n := len(c.Labels)
	if n == 0 {
		return -1
	}
	if c.SelectedIndex < 0 || c.SelectedIndex >= n {
		return n - 1
	}
	return c.SelectedIndex
}

func (c *AetherChart) SetSelectedIndex(index int) {
	if len(c.Labels) == 0 {
		c.SelectedIndex = -1
		return
	}
	if index < 0 {
		c.SelectedIndex = -1
		return
	}
	c.SelectedIndex = clampInt(index, 0, len(c.Labels)-1)
}

func (c *AetherChart) SelectedLabel() string {
	idx := c.EffectiveSelectedIndex()
	if idx < 0 {
		return ""
	}
	return c.Labels[idx]
}

func formatChartNumber(v float64) string {
	if v == 0 {
		return "0"
	}
	if math.Abs(v) < 1e15 && v == math.Trunc(v) {
		return strconv.FormatFloat(v, 'f', 0, 64)
	}
	return strconv.FormatFloat(v, 'g', 4, 64)
}

func (c *AetherChart) hasVisibleData() bool {
	n := len(c.Labels)
	if n == 0 {
		return false
	}
	for _, si := range c.visibleSeries() {
		for i := 0; i < n; i++ {
			if _, ok := c.ValueAt(si, i); ok {
				return true
			}
		}
	}
	return false
}

// SummaryText renders the selected label and visible series values for the readout.
func (c *AetherChart) SummaryText() string {
	idx := c.EffectiveSelectedIndex()
	if idx < 0 || !c.hasVisibleData() {
		return "NO DATA"
	}
	parts := []string{c.Labels[idx]}
	for _, si := range c.visibleSeries() {
		series := c.Series[si]
		name := series.Name
		if name == "" {
			name = "SERIES " + strconv.Itoa(si+1)
		}
		if v, ok := c.ValueAt(si, idx); ok {
			parts = append(parts, name+": "+formatChartNumber(v)+c.Unit)
		} else {
			parts = append(parts, name+": MISSING")
		}
	}
	return strings.Join(parts, " / ")
}

func (c *AetherChart) contentInset() int {
	return CardChrome + c.theme().Density.CardPadding()
}

func (c *AetherChart) chartTitle() string {
	if c.Title == "" {
		return ""
	}
	if c.Unit != "" {
		return c.Title + " / " + c.Unit
	}
	return c.Title
}

type chartLegendItem struct {
	index   int
	x, y    int
	name    string
	hidden  bool
	swatchW int
	textX   int
}

func (c *AetherChart) legendItems(width int) ([]chartLegendItem, int) {
	if len(c.Series) < 2 || width <= 0 {
		return nil, 0
	}
	rowH := RoleCaption.LineHeight()
	x, y := 0, 0
	items := make([]chartLegendItem, 0, len(c.Series))
	for i, series := range c.Series {
		name := series.Name
		if name == "" {
			name = "SERIES " + strconv.Itoa(i+1)
		}
		tw, _ := MeasureText(name, RoleCaption.Size())
		itemW := chartSwatchWidth + chartSwatchTextGap + tw
		if x > 0 && x+itemW > width {
			x = 0
			y += rowH + chartLegendRowGap
		}
		items = append(items, chartLegendItem{
			index:   i,
			x:       x,
			y:       y,
			name:    name,
			hidden:  c.IsSeriesHidden(i),
			swatchW: chartSwatchWidth,
			textX:   x + chartSwatchWidth + chartSwatchTextGap,
		})
		x += itemW + chartLegendItemGap
	}
	return items, y + rowH
}

func (c *AetherChart) PreferredSize() (int, int) {
	inset := c.contentInset()
	contentWidth := chartPreferredWidth
	if title := c.chartTitle(); title != "" {
		tw, _ := MeasureText(title, RoleBody.Size())
		if tw+1 > contentWidth {
			contentWidth = tw + 1
		}
	}
	totalHeight := 0
	if c.chartTitle() != "" {
		totalHeight += RoleBody.LineHeight()
	}
	if _, legendH := c.legendItems(contentWidth); legendH > 0 {
		totalHeight += chartLegendTopGap + legendH
	}
	frameGap := chartFrameGap
	plotH := chartPlotHeight
	if c.Type == ChartSparkline {
		frameGap = chartSparklineFrameGap
		plotH = chartSparklinePlotHeight
	}
	totalHeight += frameGap + plotH
	if c.Type != ChartSparkline {
		totalHeight += chartTimesGap + RoleCaption.LineHeight()
	}
	totalHeight += chartSummaryGap + RoleControl.LineHeight()
	return contentWidth + inset*2, totalHeight + inset*2
}

func (c *AetherChart) effectiveSize() (int, int) {
	if c.Rect.W <= 0 || c.Rect.H <= 0 {
		return c.PreferredSize()
	}
	return c.Rect.W, c.Rect.H
}

func (c *AetherChart) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if c.Rect.W <= 0 || c.Rect.H <= 0 {
		w, h := c.PreferredSize()
		c.Rect.W, c.Rect.H = w, h
	}
	c.ensureHidden()
	layer := image.NewNRGBA(image.Rect(0, 0, c.Rect.W, c.Rect.H))
	c.paint(layer)
	compositeLayer(dst, c.Rect, layer)
}

func (c *AetherChart) paint(layer *image.NRGBA) {
	style := c.ResolveSurfaceStyle()
	palette := c.Palette()
	theme := c.theme()
	radius := float64(c.EffectiveRadius(ShapePanel))
	shape := (Rect{0, 0, c.Rect.W, c.Rect.H}).Inset(CardChrome)

	if c.EffectiveContainerMode() == ContainerOn && shape.W > 0 && shape.H > 0 {
		PaintShadows(layer, shape, radius, Shadows(theme.ThemeMode))
		PaintGlassSurface(layer, shape, radius, theme, style,
			palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
			style.FillOpacity, true)
	}

	inset := c.contentInset()
	content := Rect{inset, inset, maxInt(0, c.Rect.W-inset*2), maxInt(0, c.Rect.H-inset*2)}
	if content.W <= 0 || content.H <= 0 {
		return
	}
	clip := Rect{0, 0, layer.Bounds().Dx(), layer.Bounds().Dy()}

	y := content.Y
	title := c.chartTitle()
	if title != "" {
		fitted := fitTextWidth(title, RoleBody.Size(), content.W)
		if fitted != "" {
			DrawTextLeft(layer, fitted, RoleBody.Size(), palette.Color(ColorText), content.X,
				Rect{content.X, y, content.W, RoleBody.LineHeight()}, true)
		}
		y += RoleBody.LineHeight()
	}

	items, legendH := c.legendItems(content.W)
	if legendH > 0 {
		y += chartLegendTopGap
		for _, item := range items {
			c.drawLegendItem(layer, content, item, y, palette)
		}
		y += legendH
	}

	spark := c.Type == ChartSparkline
	visible := c.visibleSeries()
	n := len(c.Labels)
	minV, maxV, hasData := c.computeScale(visible, n)
	if hasData && (!spark || minV == maxV) {
		minV = minF(0, minV)
		maxV = maxF(0, maxV)
		if minV == maxV {
			maxV = minV + 1
		}
	}
	minLabel, midLabel, maxLabel := "", "", ""
	if hasData {
		minLabel = formatChartNumber(minV)
		midLabel = formatChartNumber((minV + maxV) / 2)
		maxLabel = formatChartNumber(maxV)
	}

	axisWidth := 0
	if !spark && hasData {
		for _, label := range []string{maxLabel, midLabel, minLabel} {
			tw, _ := MeasureText(label, RoleCaption.Size())
			if tw > axisWidth {
				axisWidth = tw
			}
		}
		if axisWidth > 0 {
			axisWidth += chartAxisGap
		}
	}

	frameGap := chartFrameGap
	desiredPlotH := chartPlotHeight
	if spark {
		frameGap = chartSparklineFrameGap
		desiredPlotH = chartSparklinePlotHeight
	}
	y += frameGap

	timesH := 0
	if !spark {
		timesH = chartTimesGap + RoleCaption.LineHeight()
	}
	summaryH := RoleControl.LineHeight()
	reservedBelow := timesH + chartSummaryGap + summaryH
	available := content.Y + content.H - y - reservedBelow
	plotH := desiredPlotH
	if available < plotH {
		plotH = maxInt(0, available)
	}
	plot := Rect{content.X + axisWidth, y, maxInt(0, content.W-axisWidth), plotH}

	if !spark && hasData && plot.W > 0 && plot.H > 0 {
		c.drawAxis(layer, content, plot, maxLabel, midLabel, minLabel, palette)
	}
	if hasData && plot.W > 0 && plot.H > 0 {
		c.drawPlot(layer, clip, plot, visible, n, minV, maxV, palette)
	} else if plot.W > 0 && plot.H > 0 && plot.H >= RoleControl.LineHeight() {
		DrawTextCentered(layer, "NO DATA", RoleControl.Size(), palette.Color(ColorMuted),
			Rect{plot.X, plot.Y, plot.W, plot.H}, false)
	}
	if !spark && hasData && n > 0 && plot.W > 0 && plot.H > 0 {
		c.drawTimes(layer, content, plot, n, palette)
	}

	summaryY := y + plotH + timesH + chartSummaryGap
	summary := c.SummaryText()
	summaryColor := palette.Color(ColorText)
	if summary == "NO DATA" {
		summaryColor = palette.Color(ColorMuted)
	}
	fitted := fitTextWidth(summary, RoleControl.Size(), content.W)
	if fitted != "" && summaryY+summaryH <= content.Y+content.H {
		DrawTextLeft(layer, fitted, RoleControl.Size(), summaryColor, content.X,
			Rect{content.X, summaryY, content.W, summaryH}, false)
	}
}

func (c *AetherChart) computeScale(visible []int, n int) (minV, maxV float64, ok bool) {
	if n == 0 {
		return 0, 0, false
	}
	minV = math.Inf(1)
	maxV = math.Inf(-1)
	for _, si := range visible {
		for i := 0; i < n; i++ {
			v, valid := c.ValueAt(si, i)
			if !valid {
				continue
			}
			if v < minV {
				minV = v
			}
			if v > maxV {
				maxV = v
			}
			ok = true
		}
	}
	if !ok {
		return 0, 0, false
	}
	return minV, maxV, true
}

func (c *AetherChart) drawLegendItem(layer *image.NRGBA, content Rect, item chartLegendItem,
	legendY int, palette Palette) {
	rowH := RoleCaption.LineHeight()
	itemTop := legendY + item.y
	clip := Rect{content.X, content.Y, content.W, content.H}
	alpha := 1.0
	if item.hidden {
		alpha = chartHiddenAlpha
	}
	seriesColor := WithAlpha(c.seriesColor(item.index), alpha)
	cy := float64(itemTop) + float64(rowH)/2.0
	sx := float64(content.X + item.x)
	ex := sx + float64(item.swatchW)
	chartStrokePolyline(layer, clip,
		[]chartPoint{{sx, cy}, {ex, cy}}, seriesColor, 2.0, c.seriesDash(item.index))

	textColor := palette.Color(ColorText)
	if item.hidden {
		textColor = WithAlpha(palette.Color(ColorMuted), 0.6)
	}
	tw, _ := MeasureText(item.name, RoleCaption.Size())
	textX := content.X + item.textX
	maxTextW := maxInt(0, content.X+content.W-textX)
	name := fitTextWidth(item.name, RoleCaption.Size(), maxTextW)
	if name != "" {
		DrawTextLeft(layer, name, RoleCaption.Size(), textColor, textX,
			Rect{textX, itemTop, maxTextW, rowH}, false)
	}
	if item.hidden && name != "" {
		strikeY := float64(itemTop) + float64(rowH)/2.0
		chartStrokePolyline(layer, clip,
			[]chartPoint{{float64(textX), strikeY}, {float64(textX + minInt(tw, maxTextW)), strikeY}},
			WithAlpha(palette.Color(ColorMuted), 0.65), 1.0, nil)
	}
}

func (c *AetherChart) drawTimes(layer *image.NRGBA, content, plot Rect, n int, palette Palette) {
	if n <= 0 || plot.W <= 0 {
		return
	}
	size := RoleCaption.Size()
	color := palette.Color(ColorMuted)
	lineH := RoleCaption.LineHeight()
	y := plot.Y + plot.H + chartTimesGap
	if y+lineH > content.Y+content.H {
		return
	}
	maxW := plot.W
	if n > 1 {
		maxW = maxInt(1, plot.W/2)
	}
	first := fitTextWidth(c.Labels[0], size, maxW)
	if first != "" {
		DrawTextLeft(layer, first, size, color, plot.X, Rect{plot.X, y, maxW, lineH}, false)
	}
	if n < 2 {
		return
	}
	last := fitTextWidth(c.Labels[n-1], size, maxW)
	if last == "" {
		return
	}
	lw, _ := MeasureText(last, size)
	x := plot.X + plot.W - lw
	if x < plot.X {
		x = plot.X
	}
	if x+lw > content.X+content.W {
		x = maxInt(content.X, content.X+content.W-lw)
	}
	DrawTextLeft(layer, last, size, color, x, Rect{x, y, lw, lineH}, false)
}

func (c *AetherChart) drawAxis(layer *image.NRGBA, content, plot Rect,
	maxLabel, midLabel, minLabel string, palette Palette) {
	size := RoleCaption.Size()
	color := palette.Color(ColorMuted)
	glyphH := 7 * textScale(size)
	right := plot.X - chartAxisGap
	drawRight := func(text string, y int) {
		tw, _ := MeasureText(text, size)
		x := right - tw
		if x < content.X {
			x = content.X
		}
		DrawText(layer, text, size, color, x, y, false)
	}
	drawRight(maxLabel, plot.Y)
	drawRight(midLabel, plot.Y+(plot.H-glyphH)/2)
	drawRight(minLabel, plot.Y+plot.H-glyphH)
}

func (c *AetherChart) drawPlot(layer *image.NRGBA, clip, plot Rect, visible []int, n int,
	minV, maxV float64, palette Palette) {
	if n <= 0 || plot.W <= 0 || plot.H <= 0 || maxV <= minV {
		return
	}
	span := maxV - minV
	yFor := func(v float64) float64 {
		t := (v - minV) / span
		return float64(plot.Y) + float64(plot.H) - t*float64(plot.H)
	}
	xFor := func(i int) float64 {
		if c.Type == ChartBar {
			return float64(plot.X) + (float64(i)+0.5)*float64(plot.W)/float64(n)
		}
		if n == 1 {
			return float64(plot.X) + float64(plot.W)/2
		}
		pad := 0.0
		if plot.W > chartLinePadX*4 {
			pad = chartLinePadX
		}
		usable := float64(plot.W) - 2*pad
		return float64(plot.X) + pad + usable*float64(i)/float64(n-1)
	}

	if c.Type != ChartSparkline {
		gridColor := WithAlpha(palette.Color(ColorMuted), chartGridAlpha)
		gridYs := []int{plot.Y, plot.Y + plot.H/2, plot.Y + plot.H - 1}
		for _, gy := range gridYs {
			c.drawDashedRow(layer, plot, gy, gridColor)
		}
		if minV < 0 && maxV > 0 {
			baseColor := WithAlpha(palette.Color(ColorMuted), chartBaselineAlpha)
			by := clampInt(int(math.Round(yFor(0))), plot.Y, plot.Y+plot.H-1)
			for x := plot.X; x < plot.X+plot.W; x++ {
				chartBlendPixel(layer, plot, x, by, baseColor)
			}
		}
	}

	if c.Type == ChartBar {
		c.drawBars(layer, plot, visible, n, yFor, xFor)
		return
	}

	zeroY := yFor(0)
	for _, si := range visible {
		color := c.seriesColor(si)
		dash := c.seriesDash(si)
		segments := make([]chartPoint, 0, n)
		flush := func() {
			if len(segments) == 0 {
				return
			}
			if len(segments) == 1 {
				chartBlendDisc(layer, plot, segments[0].x, segments[0].y, 2.5, color)
			} else {
				if c.Type == ChartArea {
					areaColor := WithAlpha(color, chartAreaFillAlpha)
					for i := 0; i+1 < len(segments); i++ {
						chartFillTrapezoid(layer, plot,
							segments[i].x, segments[i].y,
							segments[i+1].x, segments[i+1].y,
							zeroY, areaColor)
					}
				}
				chartStrokePolyline(layer, plot, segments, color, chartSeriesStroke, dash)
			}
			segments = segments[:0]
		}
		for i := 0; i < n; i++ {
			v, ok := c.ValueAt(si, i)
			if !ok {
				flush()
				continue
			}
			segments = append(segments, chartPoint{xFor(i), yFor(v)})
		}
		flush()
	}
}

func (c *AetherChart) drawBars(layer *image.NRGBA, plot Rect, visible []int, n int,
	yFor func(float64) float64, xFor func(int) float64) {
	if len(visible) == 0 || n == 0 {
		return
	}
	zeroY := yFor(0)
	groupWidth := math.Min(chartBarMaxGroup, float64(plot.W)/float64(n))
	barWidth := groupWidth / float64(maxInt(1, len(visible)))
	for lane, si := range visible {
		color := c.seriesColor(si)
		for i := 0; i < n; i++ {
			v, ok := c.ValueAt(si, i)
			if !ok {
				continue
			}
			px := xFor(i)
			py := yFor(v)
			left := px - groupWidth/2 + barWidth*float64(lane) + barWidth*0.08
			w := barWidth * 0.84
			if w < 1 {
				w = 1
			}
			top := math.Min(zeroY, py)
			bottom := math.Max(zeroY, py)
			if bottom-top < 1 {
				bottom = top + 1
			}
			chartFillRectF(layer, plot, left, top, left+w, bottom, color)
		}
	}
}

func (c *AetherChart) drawDashedRow(layer *image.NRGBA, clip Rect, y int, col color.NRGBA) {
	if y < clip.Y || y >= clip.Y+clip.H {
		return
	}
	period := chartGridDashOn + chartGridDashOff
	for x := clip.X; x < clip.X+clip.W; x++ {
		if (x-clip.X)%period < chartGridDashOn {
			chartBlendPixel(layer, clip, x, y, col)
		}
	}
}

type chartPoint struct {
	x, y float64
}

func chartBlendPixel(dst *image.NRGBA, clip Rect, x, y int, c color.NRGBA) {
	if dst == nil || c.A == 0 {
		return
	}
	if x < clip.X || x >= clip.X+clip.W || y < clip.Y || y >= clip.Y+clip.H {
		return
	}
	b := dst.Bounds()
	if x < b.Min.X || x >= b.Max.X || y < b.Min.Y || y >= b.Max.Y {
		return
	}
	off := dst.PixOffset(x, y)
	bottom := color.NRGBA{R: dst.Pix[off], G: dst.Pix[off+1], B: dst.Pix[off+2], A: dst.Pix[off+3]}
	out := CompositeOver(c, bottom)
	dst.Pix[off] = out.R
	dst.Pix[off+1] = out.G
	dst.Pix[off+2] = out.B
	dst.Pix[off+3] = out.A
}

func chartBlendDisc(dst *image.NRGBA, clip Rect, cx, cy, radius float64, c color.NRGBA) {
	if dst == nil || c.A == 0 || radius <= 0 {
		return
	}
	minX := int(math.Floor(cx - radius - 0.5))
	maxX := int(math.Ceil(cx + radius + 0.5))
	minY := int(math.Floor(cy - radius - 0.5))
	maxY := int(math.Ceil(cy + radius + 0.5))
	for y := minY; y <= maxY; y++ {
		for x := minX; x <= maxX; x++ {
			dx := float64(x) + 0.5 - cx
			dy := float64(y) + 0.5 - cy
			cov := clamp01(radius + 0.5 - math.Hypot(dx, dy))
			if cov <= 0 {
				continue
			}
			cc := c
			cc.A = uint8(math.Round(float64(c.A) * cov))
			chartBlendPixel(dst, clip, x, y, cc)
		}
	}
}

func chartDashOn(distance float64, dash []int) bool {
	if len(dash) == 0 {
		return true
	}
	cycle := 0
	for _, v := range dash {
		cycle += v
	}
	if cycle <= 0 {
		return true
	}
	pos := math.Mod(distance, float64(cycle))
	for i, v := range dash {
		if pos < float64(v) {
			return i%2 == 0
		}
		pos -= float64(v)
	}
	return false
}

func chartStrokePolyline(dst *image.NRGBA, clip Rect, pts []chartPoint,
	c color.NRGBA, thickness float64, dash []int) {
	if len(pts) == 0 || thickness <= 0 || c.A == 0 {
		return
	}
	radius := thickness / 2.0
	if len(pts) == 1 {
		chartBlendDisc(dst, clip, pts[0].x, pts[0].y, radius, c)
		return
	}
	distance := 0.0
	for i := 0; i+1 < len(pts); i++ {
		x0, y0 := pts[i].x, pts[i].y
		x1, y1 := pts[i+1].x, pts[i+1].y
		length := math.Hypot(x1-x0, y1-y0)
		if length <= 0 {
			continue
		}
		steps := maxInt(1, int(math.Ceil(length*1.5)))
		for s := 0; s <= steps; s++ {
			t := float64(s) / float64(steps)
			d := distance + t*length
			if !chartDashOn(d, dash) {
				continue
			}
			chartBlendDisc(dst, clip, x0+(x1-x0)*t, y0+(y1-y0)*t, radius, c)
		}
		distance += length
	}
}

func chartFillRectF(dst *image.NRGBA, clip Rect, x0, y0, x1, y1 float64, c color.NRGBA) {
	if x1 < x0 {
		x0, x1 = x1, x0
	}
	if y1 < y0 {
		y0, y1 = y1, y0
	}
	minX := int(math.Floor(x0))
	maxX := int(math.Ceil(x1)) - 1
	minY := int(math.Floor(y0))
	maxY := int(math.Ceil(y1)) - 1
	for y := minY; y <= maxY; y++ {
		for x := minX; x <= maxX; x++ {
			if float64(x)+0.5 < x0 || float64(x)+0.5 > x1 {
				continue
			}
			if float64(y)+0.5 < y0 || float64(y)+0.5 > y1 {
				continue
			}
			chartBlendPixel(dst, clip, x, y, c)
		}
	}
}

func chartFillTrapezoid(dst *image.NRGBA, clip Rect, x0, y0, x1, y1, baseY float64, c color.NRGBA) {
	if x1 < x0 {
		x0, x1 = x1, x0
		y0, y1 = y1, y0
	}
	if x1 == x0 {
		top := math.Min(y0, baseY)
		bottom := math.Max(y0, baseY)
		chartFillRectF(dst, clip, x0, top, x0+1, bottom, c)
		return
	}
	startX := int(math.Floor(x0))
	endX := int(math.Ceil(x1))
	for x := startX; x <= endX; x++ {
		center := float64(x) + 0.5
		if center < x0 || center > x1 {
			continue
		}
		t := clamp01((center - x0) / (x1 - x0))
		py := y0 + (y1-y0)*t
		top := math.Min(py, baseY)
		bottom := math.Max(py, baseY)
		for y := int(math.Floor(top)); y <= int(math.Ceil(bottom)); y++ {
			yc := float64(y) + 0.5
			if yc < top || yc > bottom {
				continue
			}
			chartBlendPixel(dst, clip, x, y, c)
		}
	}
}
