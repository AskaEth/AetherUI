// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"strings"
)

// Orientation selects horizontal (default) or vertical layout for tabs and grouped
// selection controls, aligned with Web data-ae-orientation="horizontal" | "vertical".
type Orientation int

const (
	OrientationHorizontal Orientation = iota
	OrientationVertical
)

// Key returns the Web-compatible orientation key.
func (o Orientation) Key() string {
	if o == OrientationVertical {
		return "vertical"
	}
	return "horizontal"
}

// OrientationFromKey parses an orientation key; unknown or empty keys fall back to horizontal.
func OrientationFromKey(key string) Orientation {
	if strings.EqualFold(strings.TrimSpace(key), "vertical") {
		return OrientationVertical
	}
	return OrientationHorizontal
}

// FieldControl is a selection control that can be placed by AetherFieldGroup and drawn
// relative to its own Rect (AetherCheckbox, AetherRadio and AetherSwitch implement it).
type FieldControl interface {
	PreferredSize() (int, int)
	SetRect(rect Rect)
	Draw(dst *image.NRGBA)
}

// SetOrientation selects the tab direction and reflows metrics.
func (t *AetherTabs) SetOrientation(o Orientation) {
	if o != OrientationVertical {
		o = OrientationHorizontal
	}
	t.Orientation = o
}

// SetOrientationKey parses "vertical"/"horizontal" (defaults to horizontal).
func (t *AetherTabs) SetOrientationKey(key string) {
	t.SetOrientation(OrientationFromKey(key))
}

// MovePrevious selects the previous tab with wrapping.
func (t *AetherTabs) MovePrevious() { t.MoveSelection(-1) }

// MoveNext selects the next tab with wrapping.
func (t *AetherTabs) MoveNext() { t.MoveSelection(1) }

// HandleKey applies orientation-aware keyboard navigation: Up/Down for vertical tabs,
// Left/Right for horizontal tabs, plus Home/End. It returns whether the key was handled.
func (t *AetherTabs) HandleKey(key string) bool {
	if t.Disabled || len(t.Labels) == 0 {
		return false
	}
	normalized := strings.ToLower(strings.TrimSpace(key))
	vertical := t.Orientation == OrientationVertical
	switch normalized {
	case "home":
		t.SelectFirst()
		return true
	case "end":
		t.SelectLast()
		return true
	case "arrowup", "up":
		if vertical {
			t.MoveSelection(-1)
			return true
		}
	case "arrowdown", "down":
		if vertical {
			t.MoveSelection(1)
			return true
		}
	case "arrowleft", "left":
		if !vertical {
			t.MoveSelection(-1)
			return true
		}
	case "arrowright", "right":
		if !vertical {
			t.MoveSelection(1)
			return true
		}
	}
	return false
}

// AetherFieldGroup lays out checkbox, radio and switch controls horizontally (wrapping)
// or vertically (left-aligned column), mirroring Web .ae-field-group with
// data-ae-orientation. It paints no surface, border or shadow.
type AetherFieldGroup struct {
	Component
	Orientation Orientation
	Gap         int
	Fields      []FieldControl
	Rect        Rect
}

// NewFieldGroup creates a horizontal field group with tokens.spacing[1] gap.
func NewFieldGroup(theme *Theme) *AetherFieldGroup {
	return &AetherFieldGroup{
		Component:   NewComponent(theme),
		Gap:         8, // tokens.spacing[1]
		Orientation: OrientationHorizontal,
	}
}

// SetOrientation switches between horizontal and vertical stacking.
func (g *AetherFieldGroup) SetOrientation(o Orientation) {
	if o != OrientationVertical {
		o = OrientationHorizontal
	}
	g.Orientation = o
}

// SetOrientationKey parses "vertical"/"horizontal" (defaults to horizontal).
func (g *AetherFieldGroup) SetOrientationKey(key string) {
	g.SetOrientation(OrientationFromKey(key))
}

// SetGap updates the spacing between fields.
func (g *AetherFieldGroup) SetGap(gap int) {
	if gap < 0 {
		gap = 0
	}
	g.Gap = gap
}

// Add appends a field control and returns its index.
func (g *AetherFieldGroup) Add(field FieldControl) int {
	if field == nil {
		return -1
	}
	g.Fields = append(g.Fields, field)
	return len(g.Fields) - 1
}

// PreferredSize returns the stacked size for vertical groups or the single-row size for
// horizontal groups.
func (g *AetherFieldGroup) PreferredSize() (int, int) {
	if len(g.Fields) == 0 {
		return 0, 0
	}
	if g.Orientation == OrientationVertical {
		w, h := 0, 0
		for i, field := range g.Fields {
			pw, ph := field.PreferredSize()
			if pw > w {
				w = pw
			}
			if i > 0 {
				h += g.Gap
			}
			h += ph
		}
		return w, h
	}
	w, h := 0, 0
	for i, field := range g.Fields {
		pw, ph := field.PreferredSize()
		if i > 0 {
			w += g.Gap
		}
		w += pw
		if ph > h {
			h = ph
		}
	}
	return w, h
}

// Layout positions fields inside g.Rect. Vertical stacks left-align and clamp widths to
// the available width so narrow containers do not overflow; horizontal wraps rows.
func (g *AetherFieldGroup) Layout() {
	if len(g.Fields) == 0 {
		return
	}
	width, _ := g.PreferredSize()
	availW := g.Rect.W
	if availW <= 0 {
		availW = width
	}
	x0, y0 := g.Rect.X, g.Rect.Y
	if g.Orientation == OrientationVertical {
		y := y0
		for _, field := range g.Fields {
			pw, ph := field.PreferredSize()
			w := minInt(pw, availW)
			field.SetRect(Rect{x0, y, maxInt(0, w), ph})
			y += ph + g.Gap
		}
		return
	}
	x, y, rowH := x0, y0, 0
	for _, field := range g.Fields {
		pw, ph := field.PreferredSize()
		if x > x0 && availW > 0 && x-x0+pw > availW {
			x = x0
			y += rowH + g.Gap
			rowH = 0
		}
		w := minInt(pw, availW)
		field.SetRect(Rect{x, y, maxInt(0, w), ph})
		x += pw + g.Gap
		if ph > rowH {
			rowH = ph
		}
	}
}

// Draw composites all fields at their laid-out rectangles.
func (g *AetherFieldGroup) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	for _, field := range g.Fields {
		if field != nil {
			field.Draw(dst)
		}
	}
}
