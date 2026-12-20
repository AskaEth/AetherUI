// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"image/color"
	"image/draw"
)

// Table metrics mirror the Web .ae-table rules and tokens.spacing values.
const (
	// tokens.spacing[2] = 12: header/cell vertical padding.
	tableCellPaddingBlock = 12 // tokens.spacing[2]
	// tokens.spacing[3] = 16: header/cell horizontal padding.
	tableCellPaddingInline = 16 // tokens.spacing[3]
	// tokens.spacing[6] = 48: minimum auto column width.
	tableMinColumnWidth = 48 // tokens.spacing[6]
	// Empty-state body height for a table with no rows.
	tableEmptyHeight = 72
	// Stronger primary tint than hover for the selected row.
	tableSelectedRowTintAlpha = 0.18
	// Disabled row text alpha.
	tableDisabledRowAlpha = 0.6
)

// TableAlign selects horizontal alignment inside a table column.
type TableAlign int

const (
	TableAlignLeft TableAlign = iota
	TableAlignCenter
	TableAlignRight
)

// TableColumn describes one table column. Width is a preferred pixel width; zero or
// negative fits the widest header/cell content plus padding. Align controls header and
// body cell text alignment.
type TableColumn struct {
	Title string
	Width int
	Align TableAlign
}

// TableRow holds cell strings. Cells may be shorter than Columns; missing cells render
// empty. Disabled renders the row's text muted as an optional per-row state.
type TableRow struct {
	Cells    []string
	Disabled bool
}

// AetherTable renders a frosted data table: header row, zebra body rows, hover and
// selected row highlight and an empty state. The root surface, header fill and row fills
// follow ContainerMode (ContainerOff keeps text and layout but draws no surface, header
// fill or row fill). Supports local surface/transparency/radius overrides. No solid
// border, no grid lines and no inner shadow are drawn.
type AetherTable struct {
	Component
	Columns     []TableColumn
	Rows        []TableRow
	HoverRow    int
	SelectedRow int
	EmptyText   string
	Rect        Rect
}

func NewTable(theme *Theme) *AetherTable {
	return &AetherTable{
		Component:   NewComponent(theme),
		HoverRow:    -1,
		SelectedRow: -1,
		EmptyText:   "NO DATA",
	}
}

func (t *AetherTable) AddColumn(title string, width int, align TableAlign) int {
	t.Columns = append(t.Columns, TableColumn{Title: title, Width: width, Align: align})
	return len(t.Columns) - 1
}

func (t *AetherTable) AddRow(cells ...string) int {
	t.Rows = append(t.Rows, TableRow{Cells: cells})
	return len(t.Rows) - 1
}

func (t *AetherTable) AddRowWithDisabled(disabled bool, cells ...string) int {
	t.Rows = append(t.Rows, TableRow{Cells: cells, Disabled: disabled})
	return len(t.Rows) - 1
}

func (t *AetherTable) ColumnCount() int { return len(t.Columns) }
func (t *AetherTable) RowCount() int    { return len(t.Rows) }

func (t *AetherTable) SetHoverRow(index int) {
	if index >= 0 && index < len(t.Rows) {
		t.HoverRow = index
		return
	}
	t.HoverRow = -1
}

func (t *AetherTable) SelectRow(index int) bool {
	if index < 0 || index >= len(t.Rows) || t.Rows[index].Disabled {
		return false
	}
	t.SelectedRow = index
	return true
}

func (t *AetherTable) ClearSelectedRow() { t.SelectedRow = -1 }

func (t *AetherTable) headerHeight() int {
	return RoleCaption.LineHeight() + tableCellPaddingBlock*2
}

func (t *AetherTable) rowHeight() int {
	return RoleControl.LineHeight() + tableCellPaddingBlock*2
}

func (t *AetherTable) tableRadius() float64 {
	switch t.EffectiveRadiusMode() {
	case RadiusModeSubtle:
		return RadiusSubtlePanel
	case RadiusModeNone:
		return RadiusNone
	default:
		return RadiusLG
	}
}

func (t *AetherTable) preferredColumnWidths() []int {
	widths := make([]int, len(t.Columns))
	for i, col := range t.Columns {
		w := col.Width
		if w <= 0 {
			maxText := 0
			if col.Title != "" {
				tw, _ := MeasureText(col.Title, RoleCaption.Size())
				if RoleCaption.Weight() >= 600 {
					tw++
				}
				maxText = tw
			}
			for _, row := range t.Rows {
				if i < len(row.Cells) && row.Cells[i] != "" {
					tw, _ := MeasureText(row.Cells[i], RoleControl.Size())
					if tw > maxText {
						maxText = tw
					}
				}
			}
			w = maxText + tableCellPaddingInline*2
			if w < tableMinColumnWidth {
				w = tableMinColumnWidth
			}
		}
		if w < 1 {
			w = 1
		}
		widths[i] = w
	}
	return widths
}

func fitColumnWidths(preferred []int, total int) []int {
	n := len(preferred)
	widths := make([]int, n)
	if n == 0 {
		return widths
	}
	sum := 0
	for _, w := range preferred {
		sum += w
	}
	if sum <= 0 || total <= 0 {
		return widths
	}
	if total == sum {
		copy(widths, preferred)
		return widths
	}
	if total > sum {
		extra := total - sum
		base := extra / n
		rem := extra % n
		for i := range preferred {
			widths[i] = preferred[i] + base
			if i < rem {
				widths[i]++
			}
		}
		return widths
	}
	if total < n {
		for i := 0; i < total; i++ {
			widths[i] = 1
		}
		return widths
	}
	assigned := 0
	for i := range preferred {
		w := preferred[i] * total / sum
		if w < 1 {
			w = 1
		}
		widths[i] = w
		assigned += w
	}
	for assigned != total {
		if assigned > total {
			for i := n - 1; i >= 0 && assigned > total; i-- {
				if widths[i] > 1 {
					widths[i]--
					assigned--
				}
			}
		} else {
			for i := 0; i < n && assigned < total; i++ {
				widths[i]++
				assigned++
			}
		}
	}
	return widths
}

func (t *AetherTable) effectiveSize() (int, int) {
	if t.Rect.W <= 0 || t.Rect.H <= 0 {
		return t.PreferredSize()
	}
	return t.Rect.W, t.Rect.H
}

func (t *AetherTable) PreferredSize() (int, int) {
	widths := t.preferredColumnWidths()
	surfaceW := 0
	for _, w := range widths {
		surfaceW += w
	}
	if surfaceW <= 0 {
		empty := t.EmptyText
		if empty == "" {
			empty = "NO DATA"
		}
		w, _ := MeasureText(empty, RoleControl.Size())
		surfaceW = maxInt(tableMinColumnWidth, w+tableCellPaddingInline*2)
	}
	headerH := 0
	if len(t.Columns) > 0 {
		headerH = t.headerHeight()
	}
	bodyH := len(t.Rows) * t.rowHeight()
	if len(t.Rows) == 0 {
		bodyH = tableEmptyHeight
	}
	return surfaceW + CardChrome*2, headerH + bodyH + CardChrome*2
}

type tableLayout struct {
	shape  Rect
	cols   []int
	header Rect
	rows   []Rect
	empty  Rect
}

func (t *AetherTable) computeLayout(width, height int) tableLayout {
	var layout tableLayout
	if width <= 0 || height <= 0 {
		return layout
	}
	shape := (Rect{0, 0, width, height}).Inset(CardChrome)
	if shape.W <= 0 || shape.H <= 0 {
		return layout
	}
	layout.shape = shape
	layout.cols = fitColumnWidths(t.preferredColumnWidths(), shape.W)
	headerH := 0
	if len(t.Columns) > 0 {
		headerH = t.headerHeight()
		layout.header = Rect{shape.X, shape.Y, shape.W, headerH}
	}
	if len(t.Rows) > 0 {
		rowH := t.rowHeight()
		layout.rows = make([]Rect, len(t.Rows))
		for i := range t.Rows {
			layout.rows[i] = Rect{shape.X, shape.Y + headerH + i*rowH, shape.W, rowH}
		}
	} else {
		layout.empty = Rect{shape.X, shape.Y + headerH, shape.W, tableEmptyHeight}
	}
	return layout
}

// ColumnWidths returns the fitted column widths for the current effective table width.
func (t *AetherTable) ColumnWidths() []int {
	w, h := t.effectiveSize()
	layout := t.computeLayout(w, h)
	out := make([]int, len(layout.cols))
	copy(out, layout.cols)
	return out
}

func (t *AetherTable) RowBounds(index int) Rect {
	w, h := t.effectiveSize()
	layout := t.computeLayout(w, h)
	if index < 0 || index >= len(layout.rows) {
		return Rect{}
	}
	return layout.rows[index]
}

func (t *AetherTable) CellBounds(row, col int) Rect {
	w, h := t.effectiveSize()
	layout := t.computeLayout(w, h)
	if row < 0 || row >= len(layout.rows) || col < 0 || col >= len(layout.cols) {
		return Rect{}
	}
	rowRect := layout.rows[row]
	x := rowRect.X
	for i := 0; i < col; i++ {
		x += layout.cols[i]
	}
	return Rect{x, rowRect.Y, layout.cols[col], rowRect.H}
}

// RowAt hit-tests table-local coordinates and returns the row index or -1.
func (t *AetherTable) RowAt(x, y int) int {
	w, h := t.effectiveSize()
	layout := t.computeLayout(w, h)
	for i, row := range layout.rows {
		if x >= row.X && x < row.X+row.W && y >= row.Y && y < row.Y+row.H {
			return i
		}
	}
	return -1
}

func (t *AetherTable) tableOpacities(style SurfaceStyle, mode ThemeMode) (head, row, hover float64) {
	if style.Translucent {
		level := style.TransparencyLevel
		return level.TableHeadOpacity(mode), level.TableRowOpacity(mode), level.TableHoverOpacity(mode)
	}
	return 1.0, 1.0, TransparencyMica.TableHoverOpacity(mode)
}

func contentRect(shape, r Rect) Rect {
	return Rect{r.X - shape.X, r.Y - shape.Y, r.W, r.H}
}

func fillRect(dst *image.NRGBA, rect Rect, c color.NRGBA) {
	if dst == nil || rect.W <= 0 || rect.H <= 0 || c.A == 0 {
		return
	}
	draw.Draw(dst, rect.Bounds(), image.NewUniform(c), image.Point{}, draw.Over)
}

func drawCellText(dst *image.NRGBA, text string, size int, c color.NRGBA,
	cell Rect, align TableAlign, bold bool) {
	if dst == nil || text == "" || cell.W <= 0 || cell.H <= 0 {
		return
	}
	maxW := maxInt(0, cell.W-tableCellPaddingInline*2)
	if maxW <= 0 {
		return
	}
	fitted := fitTextWidth(text, size, maxW)
	if fitted == "" {
		return
	}
	tw, _ := MeasureText(fitted, size)
	if bold {
		tw++
	}
	x := cell.X + tableCellPaddingInline
	switch align {
	case TableAlignCenter:
		x = cell.X + (cell.W-tw)/2
	case TableAlignRight:
		x = cell.X + cell.W - tableCellPaddingInline - tw
	}
	if x < cell.X+tableCellPaddingInline {
		x = cell.X + tableCellPaddingInline
	}
	DrawTextLeft(dst, fitted, size, c, x, cell, bold)
}

func (t *AetherTable) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if t.Rect.W <= 0 || t.Rect.H <= 0 {
		w, h := t.PreferredSize()
		t.Rect.W, t.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, t.Rect.W, t.Rect.H))
	layout := t.computeLayout(t.Rect.W, t.Rect.H)
	shape := layout.shape
	if shape.W <= 0 || shape.H <= 0 {
		return
	}
	style := t.ResolveSurfaceStyle()
	palette := t.Palette()
	theme := t.theme()
	mode := theme.ThemeMode
	radius := t.tableRadius()
	containerOn := t.EffectiveContainerMode() == ContainerOn

	if containerOn {
		PaintShadows(layer, shape, radius, Shadows(mode))
		PaintGlassSurface(layer, shape, radius, theme, style,
			palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
			style.FillOpacity, true)
	}

	content := image.NewNRGBA(image.Rect(0, 0, shape.W, shape.H))
	headOpacity, rowOpacity, hoverOpacity := t.tableOpacities(style, mode)
	primary := palette.Color(ColorPrimary)
	muted := palette.Color(ColorMuted)
	textColor := palette.Color(ColorText)

	if containerOn {
		if len(t.Columns) > 0 && layout.header.W > 0 {
			fillRect(content, contentRect(shape, layout.header),
				WithAlpha(palette.Color(ColorMist), headOpacity))
		}
		for i, row := range t.Rows {
			rowContent := contentRect(shape, layout.rows[i])
			if i%2 == 1 {
				fillRect(content, rowContent,
					WithAlpha(palette.Color(ColorSurface), rowOpacity))
			}
			if i == t.SelectedRow {
				fillRect(content, rowContent,
					WithAlpha(primary, tableSelectedRowTintAlpha))
			}
			if i == t.HoverRow && !row.Disabled {
				fillRect(content, rowContent, WithAlpha(primary, hoverOpacity))
			}
		}
	}

	if len(t.Columns) > 0 {
		headerContent := contentRect(shape, layout.header)
		for c, col := range t.Columns {
			cell := Rect{headerContent.X, headerContent.Y, layout.cols[c], headerContent.H}
			for i := 0; i < c; i++ {
				cell.X += layout.cols[i]
			}
			drawCellText(content, col.Title, RoleCaption.Size(), muted, cell, col.Align, true)
		}
	}

	if len(t.Rows) > 0 {
		for r, row := range t.Rows {
			rowContent := contentRect(shape, layout.rows[r])
			for c, col := range t.Columns {
				if c >= len(row.Cells) || row.Cells[c] == "" {
					continue
				}
				cell := Rect{rowContent.X, rowContent.Y, layout.cols[c], rowContent.H}
				for i := 0; i < c; i++ {
					cell.X += layout.cols[i]
				}
				cellColor := textColor
				if row.Disabled {
					cellColor = WithAlpha(muted, tableDisabledRowAlpha)
				}
				drawCellText(content, row.Cells[c], RoleControl.Size(), cellColor, cell,
					col.Align, RoleControl.Weight() >= 600)
			}
		}
	} else {
		empty := t.EmptyText
		if empty == "" {
			empty = "NO DATA"
		}
		emptyContent := contentRect(shape, layout.empty)
		maxW := maxInt(0, emptyContent.W-tableCellPaddingInline*2)
		if maxW > 0 && emptyContent.H > 0 {
			fitted := fitTextWidth(empty, RoleControl.Size(), maxW)
			if fitted != "" {
				DrawTextCentered(content, fitted, RoleControl.Size(), muted, emptyContent,
					RoleControl.Weight() >= 600)
			}
		}
	}

	if containerOn {
		mask := RoundedMask(shape.W, shape.H, radius)
		draw.DrawMask(layer, shape.Bounds(), content, image.Point{}, mask, image.Point{}, draw.Over)
	} else {
		draw.Draw(layer, shape.Bounds(), content, image.Point{}, draw.Over)
	}
	compositeLayer(dst, t.Rect, layer)
}
