// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import "image"

// Layout shell metrics mirror the Web .ae-topbar / .ae-bottombar / .ae-sidebar
// rules and the JVM AetherLayoutShell defaults.
const (
	// tokens.spacing[2] = 12: default gap between shell children.
	shellDefaultGap = 12 // tokens.spacing[2]
	// tokens.spacing[2] = 12: top/bottom bar block padding.
	shellBarPaddingBlock = 12 // tokens.spacing[2]
	// tokens.spacing[3] = 16: top/bottom bar inline padding.
	shellBarPaddingInline = 16 // tokens.spacing[3]
	// tokens.spacing[3] = 16: sidebar block and inline padding.
	shellSidebarPadding = 16 // tokens.spacing[3]
	// Web .ae-topbar / .ae-bottombar min-height 56px (tokens.spacing[6] + tokens.spacing[1]).
	shellBarMinHeight = 56 // tokens.spacing[6] + tokens.spacing[1]
	// Web --ae-sidebar-width 264px (tokens.spacing[6] * 5 + tokens.spacing[4]).
	shellSidebarDefaultWidth = 264 // tokens.spacing[6] * 5 + tokens.spacing[4]
	// tokens.spacing[6] = 48: minimum default child width.
	shellChildMinWidth = 48 // tokens.spacing[6]
	// tokens.spacing[2] = 12: default child horizontal padding.
	shellChildPadding = 12 // tokens.spacing[2]
)

// LayoutChild is one lightweight item held by a layout shell. Width and Height are
// preferred sizes; zero falls back to the measured label width or the density control
// height. Rect is the computed placement relative to the shell's own rectangle. Hosts
// may draw custom components at ChildBounds instead of relying on the label paint.
type LayoutChild struct {
	Label  string
	Width  int
	Height int
	Rect   Rect
}

// AetherLayoutShell is the shared base for AetherTopbar, AetherBottombar and
// AetherSidebar. It owns children, padding, gap, tint pair and the container shell
// surface (PANEL radius, directional shadow, glass fill). ContainerMode defaults to
// ContainerOff; when off the shell paints no background, wash, blur or shadow but keeps
// child layout, child labels and every state field. No solid border and no inner shadow.
type AetherLayoutShell struct {
	Component
	Tint          ColorRole
	Pair          ColorRole
	Children      []LayoutChild
	Gap           int
	PaddingBlock  int
	PaddingInline int
	MinHeight     int
	SidebarWidth  int
	Rect          Rect
	vertical      bool
}

func newLayoutShell(theme *Theme, vertical bool) AetherLayoutShell {
	s := AetherLayoutShell{
		Component: NewComponent(theme),
		Tint:      ColorMist,
		Pair:      TintPair(ColorMist),
		Gap:       shellDefaultGap,
		vertical:  vertical,
	}
	if vertical {
		s.PaddingBlock = shellSidebarPadding
		s.PaddingInline = shellSidebarPadding
		s.SidebarWidth = shellSidebarDefaultWidth
	} else {
		s.PaddingBlock = shellBarPaddingBlock
		s.PaddingInline = shellBarPaddingInline
		s.MinHeight = shellBarMinHeight
	}
	return s
}

// AetherTopbar is a horizontal, wrapping, centered layout shell aligned with .ae-topbar.
type AetherTopbar struct {
	AetherLayoutShell
}

func NewTopbar(theme *Theme) *AetherTopbar {
	return &AetherTopbar{AetherLayoutShell: newLayoutShell(theme, false)}
}

// AetherBottombar is a horizontal, wrapping, centered layout shell aligned with
// .ae-bottombar. Hosts typically place it at the bottom of their layout.
type AetherBottombar struct {
	AetherLayoutShell
}

func NewBottombar(theme *Theme) *AetherBottombar {
	return &AetherBottombar{AetherLayoutShell: newLayoutShell(theme, false)}
}

// AetherSidebar is a vertical stacked layout shell aligned with .ae-sidebar.
type AetherSidebar struct {
	AetherLayoutShell
}

func NewSidebar(theme *Theme) *AetherSidebar {
	return &AetherSidebar{AetherLayoutShell: newLayoutShell(theme, true)}
}

// SetTint updates the tint role and resets the paired tint role.
func (s *AetherLayoutShell) SetTint(tint ColorRole) {
	s.Tint = tint
	s.Pair = TintPair(tint)
}

func (s *AetherLayoutShell) SetTintPair(tint, pair ColorRole) {
	s.Tint = tint
	s.Pair = pair
}

func (s *AetherLayoutShell) SetGap(gap int) {
	if gap < 0 {
		gap = 0
	}
	s.Gap = gap
}

func (s *AetherLayoutShell) SetPadding(block, inline int) {
	if block < 0 {
		block = 0
	}
	if inline < 0 {
		inline = 0
	}
	s.PaddingBlock = block
	s.PaddingInline = inline
}

func (s *AetherLayoutShell) SetMinHeight(height int) {
	if height < 0 {
		height = 0
	}
	s.MinHeight = height
}

func (s *AetherLayoutShell) SetSidebarWidth(width int) {
	if width < 0 {
		width = 0
	}
	s.SidebarWidth = width
}

// AddChild appends a layout child and returns its index. Non-positive widths fall back
// to the label-based default width; non-positive heights fall back to the density
// control height.
func (s *AetherLayoutShell) AddChild(label string, width, height int) int {
	s.Children = append(s.Children, LayoutChild{Label: label, Width: width, Height: height})
	return len(s.Children) - 1
}

func (s *AetherLayoutShell) ChildCount() int { return len(s.Children) }

func (s *AetherLayoutShell) effectiveGap() int      { return maxInt(0, s.Gap) }
func (s *AetherLayoutShell) effectivePadBlock() int { return maxInt(0, s.PaddingBlock) }
func (s *AetherLayoutShell) effectivePadInline() int {
	return maxInt(0, s.PaddingInline)
}

func (s *AetherLayoutShell) effectiveChildSize(child LayoutChild) (int, int) {
	w, h := child.Width, child.Height
	if w <= 0 {
		w = shellChildMinWidth
		if child.Label != "" {
			tw, _ := MeasureText(child.Label, RoleControl.Size())
			if RoleControl.Weight() >= 600 {
				tw++
			}
			w = maxInt(shellChildMinWidth, tw+shellChildPadding*2)
		}
	}
	if h <= 0 {
		h = s.theme().Density.ControlHeight()
	}
	return w, h
}

func (s *AetherLayoutShell) effectiveSize() (int, int) {
	if s.Rect.W <= 0 || s.Rect.H <= 0 {
		return s.PreferredSize()
	}
	return s.Rect.W, s.Rect.H
}

// PreferredSize computes the unconstrained shell size from children, padding, gap,
// minimum height and (for sidebars) the configured sidebar width.
func (s *AetherLayoutShell) PreferredSize() (int, int) {
	padB, padI, gap := s.effectivePadBlock(), s.effectivePadInline(), s.effectiveGap()
	if s.vertical {
		maxW, contentH := 0, 0
		for i, child := range s.Children {
			w, h := s.effectiveChildSize(child)
			if w > maxW {
				maxW = w
			}
			if i > 0 {
				contentH += gap
			}
			contentH += h
		}
		surfaceW := maxInt(maxInt(0, s.SidebarWidth), maxW+padI*2)
		surfaceH := maxInt(maxInt(0, s.MinHeight), contentH+padB*2)
		return surfaceW + CardChrome*2, surfaceH + CardChrome*2
	}
	contentW, contentH := 0, 0
	for i, child := range s.Children {
		w, h := s.effectiveChildSize(child)
		if i > 0 {
			contentW += gap
		}
		contentW += w
		if h > contentH {
			contentH = h
		}
	}
	surfaceW := contentW + padI*2
	surfaceH := maxInt(maxInt(0, s.MinHeight), contentH+padB*2)
	return surfaceW + CardChrome*2, surfaceH + CardChrome*2
}

// layoutChildren places children in shell-local coordinates. Horizontal shells wrap
// rows and center each row; vertical shells stack stretched children.
func (s *AetherLayoutShell) layoutChildren(width, height int) []Rect {
	rects := make([]Rect, len(s.Children))
	if width <= 0 || height <= 0 || len(s.Children) == 0 {
		return rects
	}
	shape := (Rect{0, 0, width, height}).Inset(CardChrome)
	if shape.W <= 0 || shape.H <= 0 {
		return rects
	}
	padB, padI, gap := s.effectivePadBlock(), s.effectivePadInline(), s.effectiveGap()
	availW := maxInt(0, shape.W-padI*2)
	availH := maxInt(0, shape.H-padB*2)
	sizes := make([][2]int, len(s.Children))
	for i, child := range s.Children {
		w, h := s.effectiveChildSize(child)
		sizes[i] = [2]int{w, h}
	}
	if s.vertical {
		y := shape.Y + padB
		for i := range s.Children {
			h := sizes[i][1]
			rects[i] = Rect{shape.X + padI, y, availW, h}
			y += h + gap
		}
		return rects
	}

	type shellRow struct {
		start, count, width, height int
	}
	var rows []shellRow
	for i := range sizes {
		w, h := sizes[i][0], sizes[i][1]
		if len(rows) == 0 {
			rows = append(rows, shellRow{start: i, count: 1, width: w, height: h})
			continue
		}
		cur := &rows[len(rows)-1]
		if cur.width+gap+w > availW {
			rows = append(rows, shellRow{start: i, count: 1, width: w, height: h})
			continue
		}
		cur.width += gap + w
		cur.count++
		if h > cur.height {
			cur.height = h
		}
	}
	totalH := 0
	for i, row := range rows {
		if i > 0 {
			totalH += gap
		}
		totalH += row.height
	}
	y := shape.Y + padB + maxInt(0, (availH-totalH)/2)
	for i, row := range rows {
		if i > 0 {
			y += gap
		}
		startX := shape.X + padI
		if row.width <= availW {
			startX = shape.X + padI + (availW-row.width)/2
		}
		x := startX
		for j := 0; j < row.count; j++ {
			idx := row.start + j
			w, h := sizes[idx][0], sizes[idx][1]
			rects[idx] = Rect{x, y + maxInt(0, (row.height-h)/2), w, h}
			x += w + gap
		}
		y += row.height
	}
	for i := range rects {
		s.Children[i].Rect = rects[i]
	}
	return rects
}

// ChildBounds returns the child placements in shell-local coordinates, updating each
// LayoutChild.Rect as well.
func (s *AetherLayoutShell) ChildBounds() []Rect {
	w, h := s.effectiveSize()
	rects := s.layoutChildren(w, h)
	out := make([]Rect, len(rects))
	copy(out, rects)
	return out
}

func (s *AetherLayoutShell) ChildBoundsAt(index int) Rect {
	bounds := s.ChildBounds()
	if index < 0 || index >= len(bounds) {
		return Rect{}
	}
	return bounds[index]
}

func (s *AetherLayoutShell) Draw(dst *image.NRGBA) {
	if dst == nil {
		return
	}
	if s.Rect.W <= 0 || s.Rect.H <= 0 {
		w, h := s.PreferredSize()
		s.Rect.W, s.Rect.H = w, h
	}
	layer := image.NewNRGBA(image.Rect(0, 0, s.Rect.W, s.Rect.H))
	shape := (Rect{0, 0, s.Rect.W, s.Rect.H}).Inset(CardChrome)
	if shape.W <= 0 || shape.H <= 0 {
		return
	}
	style := s.ResolveSurfaceStyle()
	palette := s.Palette()
	theme := s.theme()
	radius := float64(s.EffectiveRadius(ShapePanel))

	if s.EffectiveContainerMode() == ContainerOn {
		PaintShadows(layer, shape, radius, Shadows(theme.ThemeMode))
		tint, pair := s.Tint, s.Pair
		if tint < 0 || tint >= ColorRoleCount {
			tint = ColorMist
		}
		if pair < 0 || pair >= ColorRoleCount {
			pair = TintPair(tint)
		}
		PaintGlassSurface(layer, shape, radius, theme, style,
			palette.Color(ColorSurface), palette.Color(tint), palette.Color(pair),
			style.FillOpacity, true)
	}

	rects := s.layoutChildren(s.Rect.W, s.Rect.H)
	textColor := palette.Color(ColorText)
	for i, child := range s.Children {
		if child.Label == "" || i >= len(rects) {
			continue
		}
		rect := rects[i]
		textW := maxInt(0, rect.W-Spacing[0])
		if textW <= 0 || rect.H <= 0 {
			continue
		}
		fitted := fitTextWidth(child.Label, RoleControl.Size(), textW)
		if fitted == "" {
			continue
		}
		DrawTextCentered(layer, fitted, RoleControl.Size(), textColor, rect, RoleControl.Weight() >= 600)
	}
	compositeLayer(dst, s.Rect, layer)
}
