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

// Path list editor defaults use ASCII labels so the built-in bitmap font renders them.
const (
	pathEditorDefaultLabel            = "PATHS"
	pathEditorDefaultPlaceholder      = "ENTER PATH"
	pathEditorDefaultAddLabel         = "ADD"
	pathEditorDefaultEmptyTitle       = "NO PATHS YET"
	pathEditorDefaultEmptyDescription = "ENTER A PATH AND CLICK ADD."
	pathEditorDefaultEmptyError       = "ENTER A PATH."
	pathEditorDefaultEditLabel        = "EDIT"
	pathEditorDefaultRemoveLabel      = "REMOVE"
	pathEditorDefaultSaveLabel        = "SAVE"
	pathEditorDefaultCancelLabel      = "CANCEL"
)

// Path list editor metrics mirror the Web .ae-path-editor rules and tokens.spacing values.
const (
	// tokens.spacing[6] * 10 = 480: preferred minimum content width.
	pathEditorMinWidth = 480 // tokens.spacing[6] * 10
	// tokens.spacing[2] = 12: gap between header, adder, error and list sections.
	pathEditorSectionGap = 12 // tokens.spacing[2]
	// tokens.spacing[1] = 8: gap between add input and add button.
	pathEditorAdderGap = 8 // tokens.spacing[1]
	// tokens.spacing[0] = 4: gap between rows and between row action buttons.
	pathEditorRowGap    = 4 // tokens.spacing[0]
	pathEditorActionGap = 4 // tokens.spacing[0]
	// tokens.spacing[2] = 12: horizontal gap between index, value and action buttons.
	pathEditorRowInlineGap = 12 // tokens.spacing[2]
	// tokens.spacing[2] = 12: row left padding; tokens.spacing[1] = 8 right padding.
	pathEditorRowPaddingLeft  = 12 // tokens.spacing[2]
	pathEditorRowPaddingRight = 8  // tokens.spacing[1]
	// tokens.spacing[4] = 24: header height, index badge height and minimum width.
	pathEditorHeaderHeight    = 24 // tokens.spacing[4]
	pathEditorIndexHeight     = 24 // tokens.spacing[4]
	pathEditorIndexMinWidth   = 24 // tokens.spacing[4]
	pathEditorIndexPaddingH   = 5
	pathEditorCountPaddingH   = 9
	pathEditorInputPaddingH   = 12 // tokens.spacing[2]
	pathEditorEmptyPaddingV   = 20
	pathEditorEmptyPaddingH   = 16 // tokens.spacing[3]
	pathEditorEmptyGap        = 4  // tokens.spacing[0]
	pathEditorRowButtonMinH   = 24 // tokens.spacing[4]
	pathEditorRowButtonPadH   = 12 // tokens.spacing[2]
	pathEditorMinButtonWidth  = 48 // tokens.spacing[6]
	pathEditorRowTranslate    = 4  // tokens.spacing[0]: Web row-in/row-leaving translateY(-4px)
	pathEditorErrorTranslate  = 4  // tokens.spacing[0]: Web error translateY(-4px)
	pathEditorButtonFontSize  = 13 // Web .ae-btn-sm .8125rem
	pathEditorValueFontSize   = 13 // Web .ae-path-editor-value .8125rem
	pathEditorDisabledOpacity = disabledAlpha
)

// AetherPathListEditor is an immediate-paint path/collection list editor: add input with
// add-button shape, per-row index/value/actions, inline edit input with save/cancel,
// per-row removal with a leaving-row transition snapshot, empty state and error banner.
// State fields Adding/Editing/Removing and progress fields EnterProgress/EditProgress/
// RemoveProgress/ErrorProgress are host-driven; convenience methods leave transitions at
// their completed value unless noted. The root surface follows ContainerMode
// (ContainerOff by default: all controls and rows stay rendered) plus local
// surface/transparency/radius/container overrides with PANEL corners. Interior rows use
// flat fills only and never stack backdrop blur; no solid border and no inner shadow are
// drawn.
type AetherPathListEditor struct {
	Component

	Label            string
	Placeholder      string
	AddLabel         string
	EmptyTitle       string
	EmptyDescription string
	EmptyError       string
	EditLabel        string
	RemoveLabel      string
	SaveLabel        string
	CancelLabel      string

	Items    []string
	Disabled bool

	Input string

	Adding        bool
	EnterProgress float64

	Editing      bool
	EditingIndex int
	EditBuffer   string
	EditInvalid  bool
	EditProgress float64

	Removing       bool
	RemovingIndex  int
	RemovingValue  string
	RemoveProgress float64

	ErrorVisible  bool
	ErrorMessage  string
	ErrorProgress float64

	HoverIndex int

	Rect Rect
}

func NewPathListEditor(theme *Theme) *AetherPathListEditor {
	return &AetherPathListEditor{
		Component:        NewComponent(theme),
		Label:            pathEditorDefaultLabel,
		Placeholder:      pathEditorDefaultPlaceholder,
		AddLabel:         pathEditorDefaultAddLabel,
		EmptyTitle:       pathEditorDefaultEmptyTitle,
		EmptyDescription: pathEditorDefaultEmptyDescription,
		EmptyError:       pathEditorDefaultEmptyError,
		EditLabel:        pathEditorDefaultEditLabel,
		RemoveLabel:      pathEditorDefaultRemoveLabel,
		SaveLabel:        pathEditorDefaultSaveLabel,
		CancelLabel:      pathEditorDefaultCancelLabel,
		EditingIndex:     -1,
		RemovingIndex:    -1,
		HoverIndex:       -1,
		EnterProgress:    1,
		EditProgress:     1,
		RemoveProgress:   1,
	}
}

func NewPathListEditorWithItems(theme *Theme, items []string) *AetherPathListEditor {
	editor := NewPathListEditor(theme)
	editor.Items = cleanPathItems(items)
	return editor
}

func cleanPathItems(items []string) []string {
	cleaned := make([]string, 0, len(items))
	for _, item := range items {
		trimmed := strings.TrimSpace(item)
		if trimmed != "" {
			cleaned = append(cleaned, trimmed)
		}
	}
	return cleaned
}

func (p *AetherPathListEditor) SetItems(items []string) {
	p.Items = cleanPathItems(items)
	p.Adding = false
	p.EnterProgress = 1
	p.Editing = false
	p.EditingIndex = -1
	p.EditBuffer = ""
	p.EditInvalid = false
	p.EditProgress = 1
	p.Removing = false
	p.RemovingIndex = -1
	p.RemovingValue = ""
	p.RemoveProgress = 1
	p.HoverIndex = -1
}

func (p *AetherPathListEditor) ItemCount() int { return len(p.Items) }

func (p *AetherPathListEditor) CountText() string {
	if len(p.Items) == 1 {
		return "1 ITEM"
	}
	return strconv.Itoa(len(p.Items)) + " ITEMS"
}

// Add appends a trimmed non-blank item. Blank input shows the empty error and returns
// false. On success the new row is marked Adding with EnterProgress at its settled value
// (reduced motion clears Adding immediately); hosts may animate by lowering the progress.
func (p *AetherPathListEditor) Add(value string) bool {
	if p.Disabled {
		return false
	}
	trimmed := strings.TrimSpace(value)
	if trimmed == "" {
		p.ShowError(p.EmptyError)
		return false
	}
	if p.Editing {
		if !p.CommitEdit() {
			p.CancelEdit()
		}
	}
	p.ClearError()
	p.Items = append(p.Items, trimmed)
	if p.theme().ReducedMotion {
		p.Adding = false
		p.EnterProgress = 1
	} else {
		p.Adding = true
		p.EnterProgress = 1
	}
	p.EditInvalid = false
	return true
}

// SubmitAdd adds the current Input buffer and clears it on success.
func (p *AetherPathListEditor) SubmitAdd() bool {
	if !p.Add(p.Input) {
		return false
	}
	p.Input = ""
	return true
}

// StartEdit opens inline editing for the given item index, filling EditBuffer.
func (p *AetherPathListEditor) StartEdit(index int) bool {
	if p.Disabled || index < 0 || index >= len(p.Items) {
		return false
	}
	if p.Editing && p.EditingIndex == index {
		return true
	}
	if p.Editing && !p.CommitEdit() {
		return false
	}
	p.Editing = true
	p.EditingIndex = index
	p.EditBuffer = p.Items[index]
	p.EditInvalid = false
	p.EditProgress = 1
	return true
}

// CommitEdit saves the inline edit. Blank buffers are rejected and keep editing open.
func (p *AetherPathListEditor) CommitEdit() bool {
	if !p.Editing {
		p.EditingIndex = -1
		return true
	}
	if p.Disabled {
		return false
	}
	index := p.EditingIndex
	if index < 0 || index >= len(p.Items) {
		p.CancelEdit()
		return false
	}
	value := strings.TrimSpace(p.EditBuffer)
	if value == "" {
		p.EditInvalid = true
		p.ShowError(p.EmptyError)
		return false
	}
	p.Items[index] = value
	p.Editing = false
	p.EditingIndex = -1
	p.EditBuffer = ""
	p.EditInvalid = false
	p.EditProgress = 1
	p.ClearError()
	return true
}

// CancelEdit closes inline editing and restores the stored value.
func (p *AetherPathListEditor) CancelEdit() {
	hadEditError := p.EditInvalid
	p.Editing = false
	p.EditingIndex = -1
	p.EditBuffer = ""
	p.EditInvalid = false
	p.EditProgress = 1
	if hadEditError && p.ErrorMessage == p.EmptyError {
		p.ClearError()
	}
}

// Remove deletes the item at index and snapshots it as RemovingValue for the leaving
// transition. Under reduced motion the Removing transition is skipped.
func (p *AetherPathListEditor) Remove(index int) bool {
	if p.Disabled || index < 0 || index >= len(p.Items) {
		return false
	}
	value := p.Items[index]
	if p.Editing {
		switch {
		case p.EditingIndex == index:
			p.CancelEdit()
		case p.EditingIndex > index:
			p.EditingIndex--
		}
	}
	p.Items = append(p.Items[:index], p.Items[index+1:]...)
	if p.HoverIndex == index {
		p.HoverIndex = -1
	} else if p.HoverIndex > index {
		p.HoverIndex--
	}
	if p.theme().ReducedMotion {
		p.Removing = false
		p.RemovingIndex = -1
		p.RemovingValue = ""
		p.RemoveProgress = 1
	} else {
		p.Removing = true
		p.RemovingIndex = index
		p.RemovingValue = value
		p.RemoveProgress = 1
	}
	return true
}

func (p *AetherPathListEditor) ShowError(message string) {
	trimmed := strings.TrimSpace(message)
	if trimmed == "" {
		trimmed = p.EmptyError
	}
	p.ErrorVisible = true
	p.ErrorMessage = trimmed
	p.ErrorProgress = 1
}

func (p *AetherPathListEditor) ClearError() {
	p.ErrorVisible = false
	p.ErrorMessage = ""
	p.ErrorProgress = 0
}

func (p *AetherPathListEditor) SetErrorProgress(progress float64) {
	p.ErrorProgress = clamp01(progress)
	if p.ErrorProgress <= 0 {
		p.ErrorVisible = false
		p.ErrorMessage = ""
	} else if p.ErrorMessage != "" {
		p.ErrorVisible = true
	}
}

func (p *AetherPathListEditor) SetEnterProgress(progress float64) {
	p.EnterProgress = clamp01(progress)
	if p.EnterProgress >= 1 {
		p.Adding = false
	}
}

func (p *AetherPathListEditor) SetEditProgress(progress float64) {
	p.EditProgress = clamp01(progress)
}

func (p *AetherPathListEditor) SetRemoveProgress(progress float64) {
	p.RemoveProgress = clamp01(progress)
	if p.RemoveProgress >= 1 {
		p.Removing = false
		p.RemovingIndex = -1
		p.RemovingValue = ""
	} else if p.RemovingValue != "" {
		p.Removing = true
	}
}

// FinishTransitions settles every host-driven transition to its completed state.
func (p *AetherPathListEditor) FinishTransitions() {
	p.Adding = false
	p.EnterProgress = 1
	p.EditProgress = 1
	p.Removing = false
	p.RemovingIndex = -1
	p.RemovingValue = ""
	p.RemoveProgress = 1
	if p.ErrorVisible {
		p.ErrorProgress = 1
	}
}

func (p *AetherPathListEditor) IsEditing() bool { return p.Editing }

func (p *AetherPathListEditor) leavingVisible() bool {
	return p.Removing && p.RemoveProgress < 0.999 && p.RemovingValue != ""
}

func (p *AetherPathListEditor) EmptyVisible() bool {
	return len(p.Items) == 0 && !p.leavingVisible()
}

func (p *AetherPathListEditor) contentInset() int {
	return CardChrome + p.theme().Density.CardPadding()
}

func (p *AetherPathListEditor) rowHeight() int {
	return p.theme().Density.ControlHeight()
}

func (p *AetherPathListEditor) rowButtonHeight() int {
	h := p.rowHeight() - Spacing[2]
	if h < pathEditorRowButtonMinH {
		h = pathEditorRowButtonMinH
	}
	return h
}

func (p *AetherPathListEditor) buttonWidth(label string) int {
	w, _ := MeasureText(label, pathEditorButtonFontSize)
	if w > 0 {
		w++
	}
	width := w + pathEditorRowButtonPadH*2
	if width < pathEditorMinButtonWidth {
		width = pathEditorMinButtonWidth
	}
	return width
}

func (p *AetherPathListEditor) indexWidth(ordinal int) int {
	w, _ := MeasureText(strconv.Itoa(ordinal), RoleCaption.Size())
	if w > 0 {
		w++
	}
	width := w + pathEditorIndexPaddingH*2
	if width < pathEditorIndexMinWidth {
		width = pathEditorIndexMinWidth
	}
	return width
}

func (p *AetherPathListEditor) countPillWidth() int {
	w, _ := MeasureText(p.CountText(), RoleCaption.Size())
	if w > 0 {
		w++
	}
	width := w + pathEditorCountPaddingH*2
	if width < pathEditorHeaderHeight {
		width = pathEditorHeaderHeight
	}
	return width
}

func (p *AetherPathListEditor) emptyLines() []string {
	if p.EmptyDescription == "" {
		return nil
	}
	return strings.Split(p.EmptyDescription, "\n")
}

func (p *AetherPathListEditor) emptyHeight() int {
	height := pathEditorEmptyPaddingV * 2
	titleH := 0
	if p.EmptyTitle != "" {
		titleH = RoleControl.LineHeight()
	}
	lines := p.emptyLines()
	descH := len(lines) * RoleCaption.LineHeight()
	if titleH > 0 {
		height += titleH
	}
	if descH > 0 {
		if titleH > 0 {
			height += pathEditorEmptyGap
		}
		height += descH
	}
	if titleH == 0 && descH == 0 {
		height += RoleControl.LineHeight()
	}
	return height
}

func (p *AetherPathListEditor) requiredContentWidth() int {
	w := pathEditorMinWidth
	labelW, _ := MeasureText(p.Label, RoleControl.Size())
	if labelW > 0 {
		labelW++
	}
	if headerW := labelW + pathEditorAdderGap + p.countPillWidth(); headerW > w {
		w = headerW
	}
	placeholderW, _ := MeasureText(p.Placeholder, RoleControl.Size())
	if placeholderW > 0 {
		placeholderW++
	}
	if adderW := placeholderW + pathEditorInputPaddingH*2 + pathEditorAdderGap + p.buttonWidth(p.AddLabel); adderW > w {
		w = adderW
	}
	rowNeeds := func(index int, value string) int {
		valueW, _ := MeasureText(value, pathEditorValueFontSize)
		need := pathEditorRowPaddingLeft + p.indexWidth(index+1) + pathEditorRowInlineGap + valueW +
			pathEditorRowInlineGap + p.buttonWidth(p.EditLabel) + pathEditorActionGap +
			p.buttonWidth(p.RemoveLabel) + pathEditorRowPaddingRight
		if p.Editing && p.EditingIndex == index {
			editW, _ := MeasureText(p.EditBuffer, pathEditorValueFontSize)
			editNeed := pathEditorRowPaddingLeft + p.indexWidth(index+1) + pathEditorRowInlineGap +
				editW + pathEditorInputPaddingH*2 + pathEditorRowInlineGap +
				p.buttonWidth(p.SaveLabel) + pathEditorActionGap + p.buttonWidth(p.CancelLabel) +
				pathEditorRowPaddingRight
			if editNeed > need {
				need = editNeed
			}
		}
		return need
	}
	for i, item := range p.Items {
		if need := rowNeeds(i, item); need > w {
			w = need
		}
	}
	if p.leavingVisible() {
		need := pathEditorRowPaddingLeft + p.indexWidth(p.RemovingIndex+1) + pathEditorRowInlineGap
		valueW, _ := MeasureText(p.RemovingValue, pathEditorValueFontSize)
		need += valueW + pathEditorRowInlineGap + p.buttonWidth(p.EditLabel) + pathEditorActionGap +
			p.buttonWidth(p.RemoveLabel) + pathEditorRowPaddingRight
		if need > w {
			w = need
		}
	}
	if p.EmptyTitle != "" {
		if tw, _ := MeasureText(p.EmptyTitle, RoleControl.Size()); tw > 0 {
			tw++
			if need := tw + pathEditorEmptyPaddingH*2; need > w {
				w = need
			}
		}
	}
	for _, line := range p.emptyLines() {
		if lw, _ := MeasureText(line, RoleCaption.Size()); lw > 0 {
			if need := lw + pathEditorEmptyPaddingH*2; need > w {
				w = need
			}
		}
	}
	return w
}

type pathRowLayout struct {
	index      int
	value      string
	leaving    bool
	editing    bool
	entering   bool
	rect       Rect
	indexRect  Rect
	valueRect  Rect
	inputRect  Rect
	saveRect   Rect
	cancelRect Rect
	editRect   Rect
	removeRect Rect
}

type pathEditorLayout struct {
	shape         Rect
	content       Rect
	header        Rect
	label         Rect
	count         Rect
	adder         Rect
	input         Rect
	addButton     Rect
	error         Rect
	hasError      bool
	rows          []pathRowLayout
	empty         Rect
	hasEmpty      bool
	contentHeight int
}

func (p *AetherPathListEditor) layoutRow(row *pathRowLayout) {
	r := row.rect
	ordinal := row.index + 1
	if ordinal < 1 {
		ordinal = 1
	}
	indexH := pathEditorIndexHeight
	row.indexRect = Rect{
		X: r.X + pathEditorRowPaddingLeft,
		Y: r.Y + (r.H-indexH)/2,
		W: p.indexWidth(ordinal),
		H: indexH,
	}
	x := row.indexRect.X + row.indexRect.W + pathEditorRowInlineGap
	right := r.X + r.W - pathEditorRowPaddingRight
	btnH := p.rowButtonHeight()
	btnY := r.Y + (r.H-btnH)/2
	if row.editing {
		saveW := p.buttonWidth(p.SaveLabel)
		cancelW := p.buttonWidth(p.CancelLabel)
		row.cancelRect = Rect{right - cancelW, btnY, cancelW, btnH}
		row.saveRect = Rect{row.cancelRect.X - pathEditorActionGap - saveW, btnY, saveW, btnH}
		inputRight := row.saveRect.X - pathEditorRowInlineGap
		row.inputRect = Rect{x, btnY, maxInt(0, inputRight-x), btnH}
		return
	}
	editW := p.buttonWidth(p.EditLabel)
	removeW := p.buttonWidth(p.RemoveLabel)
	row.removeRect = Rect{right - removeW, btnY, removeW, btnH}
	row.editRect = Rect{row.removeRect.X - pathEditorActionGap - editW, btnY, editW, btnH}
	valueRight := row.editRect.X - pathEditorRowInlineGap
	row.valueRect = Rect{x, r.Y, maxInt(0, valueRight-x), r.H}
}

func (p *AetherPathListEditor) computeLayout(width, height int) pathEditorLayout {
	var layout pathEditorLayout
	if width <= 0 {
		return layout
	}
	inset := p.contentInset()
	if height > 0 {
		layout.shape = (Rect{0, 0, width, height}).Inset(CardChrome)
		layout.content = Rect{inset, inset, maxInt(0, width-inset*2), maxInt(0, height-inset*2)}
	} else {
		layout.content = Rect{inset, inset, maxInt(0, width-inset*2), 0}
	}
	if layout.content.W <= 0 {
		return layout
	}
	x := layout.content.X
	y := layout.content.Y
	contentW := layout.content.W

	layout.header = Rect{x, y, contentW, pathEditorHeaderHeight}
	countW := p.countPillWidth()
	labelW := maxInt(0, contentW-countW-pathEditorAdderGap)
	layout.label = Rect{x, y, labelW, pathEditorHeaderHeight}
	layout.count = Rect{x + contentW - countW, y, countW, pathEditorHeaderHeight}
	y += pathEditorHeaderHeight + pathEditorSectionGap

	controlH := p.rowHeight()
	addW := p.buttonWidth(p.AddLabel)
	inputW := maxInt(0, contentW-addW-pathEditorAdderGap)
	layout.adder = Rect{x, y, contentW, controlH}
	layout.input = Rect{x, y, inputW, controlH}
	layout.addButton = Rect{x + inputW + pathEditorAdderGap, y, addW, controlH}
	y += controlH + pathEditorSectionGap

	if (p.ErrorVisible || p.ErrorProgress > 0) && p.ErrorMessage != "" {
		layout.hasError = true
		layout.error = Rect{x, y, contentW, RoleCaption.LineHeight()}
		y += RoleCaption.LineHeight() + pathEditorSectionGap
	}

	type rowSpec struct {
		index   int
		value   string
		leaving bool
	}
	var specs []rowSpec
	insertAt := -1
	leaving := p.leavingVisible()
	if leaving {
		insertAt = clampInt(p.RemovingIndex, 0, len(p.Items))
	}
	inserted := false
	for i, item := range p.Items {
		if leaving && !inserted && i == insertAt {
			specs = append(specs, rowSpec{index: p.RemovingIndex, value: p.RemovingValue, leaving: true})
			inserted = true
		}
		specs = append(specs, rowSpec{index: i, value: item})
	}
	if leaving && !inserted {
		specs = append(specs, rowSpec{index: p.RemovingIndex, value: p.RemovingValue, leaving: true})
	}

	rowH := p.rowHeight()
	if len(specs) == 0 {
		layout.hasEmpty = true
		layout.empty = Rect{x, y, contentW, p.emptyHeight()}
		y += layout.empty.H
	} else {
		for i, spec := range specs {
			if i > 0 {
				y += pathEditorRowGap
			}
			row := pathRowLayout{
				index:    spec.index,
				value:    spec.value,
				leaving:  spec.leaving,
				editing:  p.Editing && !spec.leaving && p.EditingIndex == spec.index,
				entering: p.Adding && !spec.leaving && spec.index == len(p.Items)-1,
				rect:     Rect{x, y, contentW, rowH},
			}
			if row.editing {
				row.entering = false
			}
			p.layoutRow(&row)
			layout.rows = append(layout.rows, row)
			y += rowH
		}
	}
	layout.contentHeight = y - layout.content.Y
	return layout
}

func (p *AetherPathListEditor) effectiveSize() (int, int) {
	if p.Rect.W <= 0 || p.Rect.H <= 0 {
		return p.PreferredSize()
	}
	return p.Rect.W, p.Rect.H
}

func (p *AetherPathListEditor) PreferredSize() (int, int) {
	inset := p.contentInset()
	contentW := p.requiredContentWidth()
	layout := p.computeLayout(contentW+inset*2, 0)
	return contentW + inset*2, layout.contentHeight + inset*2
}

func (p *AetherPathListEditor) RowBounds(index int) Rect {
	w, h := p.effectiveSize()
	layout := p.computeLayout(w, h)
	for _, row := range layout.rows {
		if !row.leaving && row.index == index {
			return row.rect
		}
	}
	return Rect{}
}

func (p *AetherPathListEditor) AddButtonBounds() Rect {
	w, h := p.effectiveSize()
	return p.computeLayout(w, h).addButton
}

func (p *AetherPathListEditor) EditButtonBounds(index int) Rect {
	w, h := p.effectiveSize()
	layout := p.computeLayout(w, h)
	for _, row := range layout.rows {
		if !row.leaving && !row.editing && row.index == index {
			return row.editRect
		}
	}
	return Rect{}
}

func (p *AetherPathListEditor) RemoveButtonBounds(index int) Rect {
	w, h := p.effectiveSize()
	layout := p.computeLayout(w, h)
	for _, row := range layout.rows {
		if !row.leaving && !row.editing && row.index == index {
			return row.removeRect
		}
	}
	return Rect{}
}

func (p *AetherPathListEditor) EditInputBounds() Rect {
	w, h := p.effectiveSize()
	layout := p.computeLayout(w, h)
	for _, row := range layout.rows {
		if row.editing {
			return row.inputRect
		}
	}
	return Rect{}
}

func (p *AetherPathListEditor) SaveButtonBounds() Rect {
	w, h := p.effectiveSize()
	layout := p.computeLayout(w, h)
	for _, row := range layout.rows {
		if row.editing {
			return row.saveRect
		}
	}
	return Rect{}
}

func (p *AetherPathListEditor) CancelButtonBounds() Rect {
	w, h := p.effectiveSize()
	layout := p.computeLayout(w, h)
	for _, row := range layout.rows {
		if row.editing {
			return row.cancelRect
		}
	}
	return Rect{}
}

func (p *AetherPathListEditor) EmptyBounds() Rect {
	w, h := p.effectiveSize()
	layout := p.computeLayout(w, h)
	if !layout.hasEmpty {
		return Rect{}
	}
	return layout.empty
}

func (p *AetherPathListEditor) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if p.Rect.W <= 0 || p.Rect.H <= 0 {
		w, h := p.PreferredSize()
		p.Rect.W, p.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, p.Rect.W, p.Rect.H))
	p.paint(layer)
	if p.Disabled {
		compositeLayerAlpha(dst, p.Rect, layer, pathEditorDisabledOpacity)
	} else {
		compositeLayer(dst, p.Rect, layer)
	}
}

func (p *AetherPathListEditor) paint(layer *image.NRGBA) {
	style := p.ResolveSurfaceStyle()
	palette := p.Palette()
	theme := p.theme()
	layout := p.computeLayout(p.Rect.W, p.Rect.H)
	if layout.content.W <= 0 {
		return
	}
	if layout.shape.W > 0 && layout.shape.H > 0 && p.EffectiveContainerMode() == ContainerOn {
		radius := float64(p.EffectiveRadius(ShapePanel))
		PaintShadows(layer, layout.shape, radius, Shadows(theme.ThemeMode))
		PaintGlassSurface(layer, layout.shape, radius, theme, style,
			palette.Color(ColorSurface), palette.Color(ColorMist), palette.Color(ColorPeach),
			style.FillOpacity, true)
	}
	p.paintHeader(layer, layout, style, palette)
	p.paintAdder(layer, layout, style, palette, theme)
	if layout.hasError {
		p.paintError(layer, layout, palette)
	}
	if layout.hasEmpty {
		p.paintEmpty(layer, layout, style, palette)
	}
	for _, row := range layout.rows {
		p.paintRow(layer, row, style, palette, theme)
	}
}

func (p *AetherPathListEditor) paintHeader(layer *image.NRGBA, layout pathEditorLayout, style SurfaceStyle, palette Palette) {
	if p.Label != "" && layout.label.W > 0 {
		fitted := fitTextWidth(p.Label, RoleControl.Size(), layout.label.W)
		DrawTextLeft(layer, fitted, RoleControl.Size(), palette.Color(ColorText),
			layout.label.X, layout.label, true)
	}
	if layout.count.W > 0 && layout.count.H > 0 {
		radius := float64(p.EffectiveRadius(ShapeMicro))
		drawMaskedUniform(layer, layout.count, WithAlpha(palette.Color(ColorSoft), style.SoftOpacity),
			RoundedMask(layout.count.W, layout.count.H, radius))
		fitted := fitTextWidth(p.CountText(), RoleCaption.Size(), maxInt(0, layout.count.W-pathEditorCountPaddingH*2))
		DrawTextCentered(layer, fitted, RoleCaption.Size(), palette.Color(ColorMuted), layout.count, true)
	}
}

func (p *AetherPathListEditor) paintAdder(layer *image.NRGBA, layout pathEditorLayout, style SurfaceStyle, palette Palette, theme *Theme) {
	if layout.input.W > 0 && layout.input.H > 0 {
		base := palette.Color(ColorSurface)
		if layout.hasError {
			base = palette.Color(ColorDangerSoft)
		}
		radius := float64(p.EffectiveRadius(ShapeControl))
		drawMaskedUniform(layer, layout.input, WithAlpha(base, style.FillOpacity),
			RoundedMask(layout.input.W, layout.input.H, radius))
		text := p.Input
		textColor := palette.Color(ColorText)
		if text == "" {
			text = p.Placeholder
			textColor = palette.Color(ColorMuted)
		}
		textRect := Rect{
			X: layout.input.X + pathEditorInputPaddingH,
			Y: layout.input.Y,
			W: maxInt(0, layout.input.W-pathEditorInputPaddingH*2),
			H: layout.input.H,
		}
		if text != "" && textRect.W > 0 {
			fitted := fitTextWidth(text, RoleControl.Size(), textRect.W)
			DrawTextLeft(layer, fitted, RoleControl.Size(), textColor, textRect.X, textRect, true)
		}
	}
	if layout.addButton.W > 0 && layout.addButton.H > 0 {
		radius := float64(p.EffectiveRadius(ShapeControl))
		paintGlassButtonShape(layer, layout.addButton, p.AddLabel, ButtonPrimary, style, palette, theme, radius)
	}
}

func (p *AetherPathListEditor) paintError(layer *image.NRGBA, layout pathEditorLayout, palette Palette) {
	progress := clamp01(p.ErrorProgress)
	if progress <= 0 || p.ErrorMessage == "" || layout.error.W <= 0 {
		return
	}
	offsetY := -int(math.Round(float64(pathEditorErrorTranslate) * (1.0 - progress)))
	rect := Rect{layout.error.X, layout.error.Y + offsetY, layout.error.W, layout.error.H}
	fitted := fitTextWidth(p.ErrorMessage, RoleCaption.Size(), rect.W)
	DrawTextLeft(layer, fitted, RoleCaption.Size(),
		WithAlpha(palette.Color(ColorDanger), progress), rect.X, rect, true)
}

func (p *AetherPathListEditor) paintEmpty(layer *image.NRGBA, layout pathEditorLayout, style SurfaceStyle, palette Palette) {
	if layout.empty.W <= 0 || layout.empty.H <= 0 {
		return
	}
	radius := float64(p.EffectiveRadius(ShapeControl))
	drawMaskedUniform(layer, layout.empty, WithAlpha(palette.Color(ColorSoft), style.SoftOpacity),
		RoundedMask(layout.empty.W, layout.empty.H, radius))
	innerX := layout.empty.X + pathEditorEmptyPaddingH
	innerW := maxInt(0, layout.empty.W-pathEditorEmptyPaddingH*2)
	y := layout.empty.Y + pathEditorEmptyPaddingV
	if p.EmptyTitle != "" {
		titleH := RoleControl.LineHeight()
		rect := Rect{innerX, y, innerW, titleH}
		DrawTextCentered(layer, fitTextWidth(p.EmptyTitle, RoleControl.Size(), innerW),
			RoleControl.Size(), palette.Color(ColorText), rect, true)
		y += titleH
		if len(p.emptyLines()) > 0 {
			y += pathEditorEmptyGap
		}
	}
	for _, line := range p.emptyLines() {
		rect := Rect{innerX, y, innerW, RoleCaption.LineHeight()}
		DrawTextCentered(layer, fitTextWidth(line, RoleCaption.Size(), innerW),
			RoleCaption.Size(), palette.Color(ColorMuted), rect, false)
		y += RoleCaption.LineHeight()
	}
}

func paintFlatPathButton(dst *image.NRGBA, rect Rect, label string, base, textColor color.NRGBA,
	fillOpacity, radius, alpha float64) {
	if dst == nil || rect.W <= 0 || rect.H <= 0 || alpha <= 0 {
		return
	}
	drawMaskedUniform(dst, rect, WithAlpha(base, fillOpacity*alpha), RoundedMask(rect.W, rect.H, radius))
	if label != "" {
		fitted := fitTextWidth(label, pathEditorButtonFontSize, maxInt(0, rect.W-pathEditorRowButtonPadH*2))
		DrawTextCentered(dst, fitted, pathEditorButtonFontSize, WithAlpha(textColor, alpha), rect, true)
	}
}

func (p *AetherPathListEditor) paintRow(layer *image.NRGBA, row pathRowLayout, style SurfaceStyle, palette Palette, theme *Theme) {
	alpha := 1.0
	offsetY := 0
	if row.leaving {
		progress := clamp01(p.RemoveProgress)
		alpha = 1.0 - progress
		offsetY = -int(math.Round(float64(pathEditorRowTranslate) * progress))
	} else if row.entering {
		progress := clamp01(p.EnterProgress)
		alpha = progress
		offsetY = -int(math.Round(float64(pathEditorRowTranslate) * (1.0 - progress)))
	}
	if alpha <= 0 {
		return
	}
	rect := row.rect
	rect.Y += offsetY
	if rect.W <= 0 || rect.H <= 0 {
		return
	}
	rowRadius := float64(p.EffectiveRadius(ShapeControl))
	bgColor := palette.Color(ColorSoft)
	bgOpacity := style.SoftOpacity
	if row.editing {
		progress := clamp01(p.EditProgress)
		bgColor = Mix(palette.Color(ColorSoft), palette.Color(ColorSurface), progress)
		bgOpacity = style.SoftOpacity + (style.FillOpacity-style.SoftOpacity)*progress
		shadow := Shadows(theme.ThemeMode)[0]
		shadow.Opacity *= progress
		PaintSoftShadow(layer, rect, rowRadius, shadow)
	} else if !row.leaving && p.HoverIndex == row.index && !p.Disabled {
		bgColor = palette.Color(ColorSurface)
		bgOpacity = style.FillOpacity
	}
	drawMaskedUniform(layer, rect, WithAlpha(bgColor, bgOpacity*alpha), RoundedMask(rect.W, rect.H, rowRadius))

	shift := func(r Rect) Rect {
		r.Y += offsetY
		return r
	}
	indexRect := shift(row.indexRect)
	if indexRect.W > 0 && indexRect.H > 0 {
		badgeRadius := float64(p.EffectiveRadius(ShapeMicro))
		drawMaskedUniform(layer, indexRect, WithAlpha(palette.Color(ColorSurface), style.FillOpacity*alpha),
			RoundedMask(indexRect.W, indexRect.H, badgeRadius))
		ordinal := row.index + 1
		if ordinal < 1 {
			ordinal = 1
		}
		fitted := fitTextWidth(strconv.Itoa(ordinal), RoleCaption.Size(), maxInt(0, indexRect.W-pathEditorIndexPaddingH*2))
		DrawTextCentered(layer, fitted, RoleCaption.Size(), WithAlpha(palette.Color(ColorMuted), alpha), indexRect, true)
	}
	if row.editing {
		inputRect := shift(row.inputRect)
		if inputRect.W > 0 && inputRect.H > 0 {
			inputRadius := float64(p.EffectiveRadius(ShapeControl))
			base := palette.Color(ColorSurface)
			textColor := palette.Color(ColorText)
			if p.EditInvalid {
				base = palette.Color(ColorDangerSoft)
				textColor = palette.Color(ColorDanger)
			}
			drawMaskedUniform(layer, inputRect, WithAlpha(base, style.FillOpacity*alpha),
				RoundedMask(inputRect.W, inputRect.H, inputRadius))
			textRect := Rect{
				X: inputRect.X + pathEditorInputPaddingH,
				Y: inputRect.Y,
				W: maxInt(0, inputRect.W-pathEditorInputPaddingH*2),
				H: inputRect.H,
			}
			text := p.EditBuffer
			if text == "" {
				text = p.Placeholder
			}
			if text != "" && textRect.W > 0 {
				fitted := fitTextWidth(text, pathEditorValueFontSize, textRect.W)
				DrawTextLeft(layer, fitted, pathEditorValueFontSize, WithAlpha(textColor, alpha),
					textRect.X, textRect, false)
			}
		}
		paintFlatPathButton(layer, shift(row.saveRect), p.SaveLabel,
			palette.Color(ColorPrimary), palette.Color(ColorOnPrimary), style.ActionOpacity, rowRadius, alpha)
		paintFlatPathButton(layer, shift(row.cancelRect), p.CancelLabel,
			palette.Color(ColorSurface), palette.Color(ColorText), style.FillOpacity, rowRadius, alpha)
		return
	}
	valueRect := shift(row.valueRect)
	if valueRect.W > 0 && row.value != "" {
		fitted := fitTextWidth(row.value, pathEditorValueFontSize, valueRect.W)
		DrawTextLeft(layer, fitted, pathEditorValueFontSize, WithAlpha(palette.Color(ColorText), alpha),
			valueRect.X, valueRect, false)
	}
	paintFlatPathButton(layer, shift(row.editRect), p.EditLabel,
		palette.Color(ColorSurface), palette.Color(ColorText), style.FillOpacity, rowRadius, alpha)
	paintFlatPathButton(layer, shift(row.removeRect), p.RemoveLabel,
		palette.Color(ColorSurface), palette.Color(ColorDanger), style.FillOpacity, rowRadius, alpha)
}
