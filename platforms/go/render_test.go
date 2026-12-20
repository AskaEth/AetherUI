// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"image/color"
	"math"
	"testing"
)

func TestColorHelpers(t *testing.T) {
	white := ParseHex("#ffffff")
	black := ParseHex("#000000")
	red := ParseHex("#ff0000")
	blue := ParseHex("#0000ff")

	if got := WithAlpha(white, 0.5); got != (color.NRGBA{R: 255, G: 255, B: 255, A: 128}) {
		t.Fatalf("WithAlpha wrong: %+v", got)
	}
	if got := WithAlpha(white, 2); got.A != 255 {
		t.Fatalf("WithAlpha must clamp above 1")
	}
	if got := WithAlpha(white, -1); got.A != 0 {
		t.Fatalf("WithAlpha must clamp below 0")
	}
	if got := Mix(black, white, 0.5); !near(got, color.NRGBA{R: 128, G: 128, B: 128, A: 128}, 1) {
		t.Fatalf("Mix 0.5 wrong: %+v", got)
	}
	if got := Mix(red, blue, 0); got != red {
		t.Fatalf("Mix 0 wrong: %+v", got)
	}
	if got := Mix(red, blue, 1); got != blue {
		t.Fatalf("Mix 1 wrong: %+v", got)
	}
	if got := CompositeOver(red, blue); got != red {
		t.Fatalf("opaque top over bottom must be top: %+v", got)
	}
	halfWhite := WithAlpha(white, 0.5)
	if got := CompositeOver(halfWhite, black); !near(got, color.NRGBA{R: 128, G: 128, B: 128, A: 255}, 2) {
		t.Fatalf("CompositeOver half white over black wrong: %+v", got)
	}
	if got := CompositeOver(color.NRGBA{}, red); got != red {
		t.Fatalf("transparent top over bottom wrong: %+v", got)
	}
	if math.Abs(RelativeLuminance(white)-1) > 1e-9 || math.Abs(RelativeLuminance(black)) > 1e-9 {
		t.Fatalf("relative luminance endpoints wrong")
	}
	if ratio := ContrastRatio(white, black); math.Abs(ratio-21) > 1e-6 {
		t.Fatalf("white/black contrast = %v, want 21", ratio)
	}
	if ratio := ContrastRatio(red, red); math.Abs(ratio-1) > 1e-9 {
		t.Fatalf("same colour contrast = %v, want 1", ratio)
	}
	theme := DefaultTheme()
	if ratio := ContrastRatio(theme.Color(ColorText), theme.Color(ColorBG)); ratio < 7 {
		t.Fatalf("light text/bg contrast too low: %v", ratio)
	}
	dark := DarkTheme()
	if ratio := ContrastRatio(dark.Color(ColorText), dark.Color(ColorBG)); ratio < 7 {
		t.Fatalf("dark text/bg contrast too low: %v", ratio)
	}
	if ratio := ContrastRatio(theme.Color(ColorOnPrimary), theme.Color(ColorPrimary)); ratio < 4.5 {
		t.Fatalf("light primary contrast too low: %v", ratio)
	}
	if got := ParseHex("#abc"); got != ParseHex("#aabbcc") {
		t.Fatalf("short hex parse wrong: %+v", got)
	}
}

func TestGlassCardRendering(t *testing.T) {
	theme := DefaultTheme().WithContainerMode(ContainerOn)
	card := NewGlassCard(theme)
	card.Rect = Rect{0, 0, 320, 220}
	img := newImage(320, 220)
	card.Draw(img)
	shape := (Rect{0, 0, 320, 220}).Inset(CardChrome)

	center := img.NRGBAAt(160, 110)
	if center.A != 255 {
		t.Fatalf("fallback card centre must be opaque, alpha=%d", center.A)
	}
	if !near(center, theme.Color(ColorSurface), 25) {
		t.Fatalf("fallback card centre %+v not near surface %+v", center, theme.Color(ColorSurface))
	}
	if a := img.NRGBAAt(0, 0).A; a != 0 {
		t.Fatalf("card outside chrome should be transparent, got alpha %d", a)
	}

	shadowBottomRight := int(img.NRGBAAt(shape.X+shape.W-4, shape.Y+shape.H+5).A)
	shadowTopLeft := int(img.NRGBAAt(shape.X-6, shape.Y-6).A)
	if shadowBottomRight <= 0 {
		t.Fatalf("card must paint outward shadow below surface")
	}
	if shadowBottomRight <= shadowTopLeft {
		t.Fatalf("shadow must be directional, bottom-right=%d top-left=%d", shadowBottomRight, shadowTopLeft)
	}

	if r := card.EffectiveRadius(ShapePanel); r != 24 {
		t.Fatalf("default card radius = %d, want 24", r)
	}
	defaultCorner := int(img.NRGBAAt(shape.X+2, shape.Y+2).A)
	none := RadiusModeNone
	card.SetRadiusModeOverride(&none)
	square := newImage(320, 220)
	card.Draw(square)
	noneCorner := int(square.NRGBAAt(shape.X+2, shape.Y+2).A)
	if noneCorner <= 200 {
		t.Fatalf("radius none corner must be filled, alpha=%d", noneCorner)
	}
	if defaultCorner >= noneCorner {
		t.Fatalf("default rounded corner alpha %d must be below square %d", defaultCorner, noneCorner)
	}
	if r := card.EffectiveRadius(ShapePanel); r != 0 {
		t.Fatalf("local radius override must win, got %d", r)
	}
	subtle := RadiusModeSubtle
	card.SetRadiusModeOverride(&subtle)
	if r := card.EffectiveRadius(ShapePanel); r != 10 {
		t.Fatalf("subtle card radius = %d, want 10", r)
	}
	card.SetRadiusModeOverride(nil)
	if r := card.EffectiveRadius(ShapePanel); r != 24 {
		t.Fatalf("clearing override must follow theme, got %d", r)
	}

	// Global none + local subtle override priority.
	noneTheme := DefaultTheme().WithRadiusMode(RadiusModeNone)
	local := NewGlassCard(noneTheme)
	if r := local.EffectiveRadius(ShapePanel); r != 0 {
		t.Fatalf("global none radius = %d, want 0", r)
	}
	local.SetRadiusModeOverride(&subtle)
	if r := local.EffectiveRadius(ShapePanel); r != 10 {
		t.Fatalf("local subtle must override global none, got %d", r)
	}

	// Surface modes: fallback opaque; translucent ordering mica > frosted > ultra.
	translucent := theme.WithBackdropBlurAvailable(true)
	centerX, centerY := 160, 110
	solidAlpha := alphaOf(renderCardWithMode(translucent, SurfaceSolid), centerX, centerY)
	micaAlpha := alphaOf(renderCardWithMode(translucent, SurfaceMica), centerX, centerY)
	frostedAlpha := alphaOf(renderCardWithMode(translucent, SurfaceFrosted), centerX, centerY)
	ultraAlpha := alphaOf(renderCardWithMode(translucent, SurfaceUltra), centerX, centerY)
	if solidAlpha != 255 {
		t.Fatalf("solid surface must stay opaque, alpha=%d", solidAlpha)
	}
	if !(micaAlpha > frostedAlpha && frostedAlpha > ultraAlpha) {
		t.Fatalf("fill ordering mica>frosted>ultra violated: %d,%d,%d", micaAlpha, frostedAlpha, ultraAlpha)
	}
	if ultraAlpha <= 0 || ultraAlpha >= 255 {
		t.Fatalf("ultra surface must be translucent, alpha=%d", ultraAlpha)
	}

	// Reduced transparency and reduced level fall back to opaque.
	reduced := NewGlassCard(translucent.WithReducedTransparency(true))
	reduced.Rect = Rect{0, 0, 320, 220}
	ri := newImage(320, 220)
	reduced.Draw(ri)
	if a := ri.NRGBAAt(centerX, centerY).A; a != 255 {
		t.Fatalf("reducedTransparency must render opaque, alpha=%d", a)
	}
	reducedLevel := TransparencyReduced
	rl := NewGlassCard(translucent)
	rl.SetTransparencyOverride(&reducedLevel)
	rl.Rect = Rect{0, 0, 320, 220}
	rli := newImage(320, 220)
	rl.Draw(rli)
	if a := rli.NRGBAAt(centerX, centerY).A; a != 255 {
		t.Fatalf("transparency=reduced must render opaque, alpha=%d", a)
	}

	// Local surface override priority and nested layers.
	localCard := NewGlassCard(translucent)
	solid := SurfaceSolid
	localCard.SetSurfaceModeOverride(&solid)
	style := localCard.ResolveSurfaceStyle()
	if style.SurfaceMode != SurfaceSolid || style.Translucent {
		t.Fatalf("local solid override must win: %+v", style)
	}
	nested := NewGlassCard(translucent)
	nested.Rect = Rect{0, 0, 320, 220}
	d0 := newImage(320, 220)
	nested.Draw(d0)
	nested.SetNestingDepth(1)
	d1 := newImage(320, 220)
	nested.Draw(d1)
	nested.SetNestingDepth(3)
	d3 := newImage(320, 220)
	nested.Draw(d3)
	if !(d1.NRGBAAt(centerX, centerY).A > d0.NRGBAAt(centerX, centerY).A &&
		d3.NRGBAAt(centerX, centerY).A > d1.NRGBAAt(centerX, centerY).A) {
		t.Fatalf("nested layers must lift opacity by depth")
	}
	nested.SetNestingDepth(99)
	if nested.NestingDepth != NestedMaxDepth {
		t.Fatalf("nesting depth must clamp to %d", NestedMaxDepth)
	}

	// Tint role alters wash.
	mist := NewGlassCard(theme)
	mistRect := Rect{0, 0, 320, 220}
	mist.Rect = mistRect
	iris := NewGlassCard(theme)
	iris.Rect = mistRect
	iris.SetTint(ColorIris)
	mi := newImage(320, 220)
	ii := newImage(320, 220)
	mist.Draw(mi)
	iris.Draw(ii)
	if diffPixels(mi, ii) <= 100 {
		t.Fatalf("tint role must change card wash, diff=%d", diffPixels(mi, ii))
	}

	// Dark theme card.
	dark := NewGlassCard(DarkTheme().WithContainerMode(ContainerOn))
	dark.Rect = mistRect
	di := newImage(320, 220)
	dark.Draw(di)
	darkPixel := di.NRGBAAt(centerX, centerY)
	if darkPixel.A != 255 || !near(darkPixel, DarkTheme().Color(ColorSurface), 25) {
		t.Fatalf("dark card centre wrong: %+v", darkPixel)
	}
	if RelativeLuminance(dark.Color(ColorSurface)) >= RelativeLuminance(theme.Color(ColorSurface)) {
		t.Fatalf("dark surface must be darker than light surface")
	}

	// Elevated float shadow stronger than standard card shadow.
	elevated := NewGlassCard(theme)
	elevated.Elevated = true
	elevated.Rect = mistRect
	ei := newImage(320, 220)
	elevated.Draw(ei)
	stdShadow := img.NRGBAAt(shape.X+shape.W-4, shape.Y+shape.H+8).A
	elevShadow := ei.NRGBAAt(shape.X+shape.W-4, shape.Y+shape.H+8).A
	if elevShadow <= stdShadow {
		t.Fatalf("elevated shadow should be stronger: %d vs %d", elevShadow, stdShadow)
	}

	// Radius modes render without panic.
	for _, mode := range []RadiusMode{RadiusModeDefault, RadiusModeSubtle, RadiusModeNone} {
		c := NewGlassCard(DefaultTheme().WithContainerMode(ContainerOn).WithRadiusMode(mode))
		c.Rect = Rect{0, 0, 240, 160}
		im := newImage(240, 160)
		c.Draw(im)
		if !nonEmpty(im) {
			t.Fatalf("card rendered empty for radius %s", mode.Key())
		}
	}

	// No solid border along the card edges.
	assertNoBorder(t, img, shape, theme.Color(ColorBorder))
}

func TestButtonRendering(t *testing.T) {
	theme := DefaultTheme()
	primary := NewButton(theme, "Start", ButtonPrimary)
	w, h := primary.PreferredSize()
	if h != theme.Density.ControlHeight()+ControlChrome*2 {
		t.Fatalf("button height = %d, want %d", h, theme.Density.ControlHeight()+ControlChrome*2)
	}
	primary.Rect = Rect{0, 0, w, h}
	pi := newImage(w, h)
	primary.Draw(pi)
	if alphaOf(pi, ControlChrome+w/5, ControlChrome+8) == 0 {
		t.Fatalf("primary button not painted")
	}
	if countNearOpaque(pi, theme.Color(ColorPrimary), 60) <= 20 {
		t.Fatalf("primary button must use palette primary")
	}
	if countNearOpaque(pi, theme.Color(ColorOnPrimary), 35) <= 3 {
		t.Fatalf("primary button text must use onPrimary")
	}
	primaryShape := (Rect{0, 0, w, h}).Inset(ControlChrome)
	assertNoBorder(t, pi, primaryShape, theme.Color(ColorBorder))

	secondary := NewButton(theme, "Edit", ButtonSecondary)
	sw, sh := secondary.PreferredSize()
	secondary.Rect = Rect{0, 0, sw, sh}
	si := newImage(sw, sh)
	secondary.Draw(si)
	if countNearOpaque(si, theme.Color(ColorSurface), 25) <= 20 {
		t.Fatalf("secondary button must use surface fill")
	}
	if countNearOpaque(si, theme.Color(ColorText), 55) <= 3 {
		t.Fatalf("secondary button text must use text colour")
	}
	assertNoBorder(t, si, (Rect{0, 0, sw, sh}).Inset(ControlChrome), theme.Color(ColorBorder))

	danger := NewButton(theme, "Delete", ButtonDanger)
	dw, dh := danger.PreferredSize()
	danger.Rect = Rect{0, 0, dw, dh}
	di := newImage(dw, dh)
	danger.Draw(di)
	if countNearOpaque(di, theme.Color(ColorDanger), 60) <= 20 {
		t.Fatalf("danger button must use palette danger")
	}
	if countNearOpaque(di, theme.Color(ColorOnDanger), 35) <= 3 {
		t.Fatalf("danger button text must use onDanger")
	}

	// Rounded corner vs none.
	cornerDefault := int(pi.NRGBAAt(primaryShape.X+2, primaryShape.Y+2).A)
	none := RadiusModeNone
	primary.SetRadiusModeOverride(&none)
	sq := newImage(w, h)
	primary.Draw(sq)
	cornerNone := int(sq.NRGBAAt(primaryShape.X+2, primaryShape.Y+2).A)
	if cornerNone <= 200 || cornerDefault >= cornerNone {
		t.Fatalf("button radius rounding wrong: default=%d none=%d", cornerDefault, cornerNone)
	}
	primary.SetRadiusModeOverride(nil)
	if r := primary.EffectiveRadius(ShapeControl); r != 12 {
		t.Fatalf("default button radius = %d, want 12", r)
	}

	// Hover and press states.
	baseImg := newImage(sw, sh)
	secondary.Draw(baseImg)
	secondary.Hovered = true
	hoverImg := newImage(sw, sh)
	secondary.Draw(hoverImg)
	if diffPixels(baseImg, hoverImg) <= 100 {
		t.Fatalf("hover render must differ from default")
	}
	secondary.Hovered = false

	primary.Hovered = false
	basePrimary := newImage(w, h)
	primary.Draw(basePrimary)
	primary.Press()
	if !primary.Pressed || math.Abs(primary.PressScale-MotionPressScale) > 1e-9 {
		t.Fatalf("Press must set pressed and 0.98 scale, got %v %v", primary.Pressed, primary.PressScale)
	}
	pressedImg := newImage(w, h)
	primary.Draw(pressedImg)
	if diffPixels(basePrimary, pressedImg) <= 100 {
		t.Fatalf("pressed render must differ from default")
	}
	primary.Release()
	if primary.Pressed || primary.PressScale != 1 {
		t.Fatalf("Release must reset pressed state")
	}

	// Focus ring.
	focusBtn := NewButton(theme, "Focus", ButtonSecondary)
	fw, fh := focusBtn.PreferredSize()
	focusBtn.Rect = Rect{0, 0, fw, fh}
	focusBtn.ShowFocusRing = true
	fi := newImage(fw, fh)
	focusBtn.Draw(fi)
	if countNear(fi, theme.Color(ColorAccent), 45, 64) <= 10 {
		t.Fatalf("focus ring must draw accent outline")
	}

	// Disabled state.
	disabled := NewButton(theme, "Disabled", ButtonSecondary)
	disabled.Disabled = true
	disW, disH := disabled.PreferredSize()
	disabled.Rect = Rect{0, 0, disW, disH}
	disabledImg := newImage(disW, disH)
	disabled.Draw(disabledImg)
	if maxAlpha(disabledImg) <= 50 || maxAlpha(disabledImg) > 150 {
		t.Fatalf("disabled button alpha out of range: %d", maxAlpha(disabledImg))
	}
	disabled.Press()
	if disabled.Pressed {
		t.Fatalf("disabled button must ignore Press")
	}

	// Reduced motion keeps press scale at 1.
	reducedBtn := NewButton(theme.WithReducedMotion(true), "Keyboard", ButtonPrimary)
	reducedBtn.Press()
	if reducedBtn.PressScale != 1 {
		t.Fatalf("reduced motion must keep press scale at 1")
	}

	// Semantic control opacity under translucent surfaces.
	translucent := theme.WithBackdropBlurAvailable(true)
	solidPx := alphaButtonPixel(translucent, SurfaceSolid)
	micaPx := alphaButtonPixel(translucent, SurfaceMica)
	frostedPx := alphaButtonPixel(translucent, SurfaceFrosted)
	ultraPx := alphaButtonPixel(translucent, SurfaceUltra)
	if solidPx != 255 {
		t.Fatalf("solid semantic button must be opaque, alpha=%d", solidPx)
	}
	if !(solidPx > micaPx && micaPx > frostedPx && frostedPx > ultraPx) {
		t.Fatalf("semantic opacity ordering wrong: %d,%d,%d,%d", solidPx, micaPx, frostedPx, ultraPx)
	}
	if ultraPx <= 0 || ultraPx >= 255 {
		t.Fatalf("ultra semantic button must be translucent, alpha=%d", ultraPx)
	}
}

func TestBadgeRendering(t *testing.T) {
	theme := DefaultTheme()
	cases := []struct {
		name     string
		tone     BadgeTone
		text     string
		wantText color.NRGBA
	}{
		{"neutral", BadgeNeutral, "DRAFT", theme.Color(ColorText)},
		{"success", BadgeSuccess, "DONE", theme.Color(ColorSuccess)},
		{"warning", BadgeWarning, "DUE SOON", theme.Color(ColorWarning)},
		{"danger", BadgeDanger, "ACTION", theme.Color(ColorDanger)},
	}
	for _, tc := range cases {
		b := NewBadge(theme, tc.text, tc.tone)
		w, h := b.PreferredSize()
		if h != badgeHeight+ControlChrome*2 {
			t.Fatalf("%s badge height = %d", tc.name, h)
		}
		b.Rect = Rect{0, 0, w, h}
		img := newImage(w, h)
		b.Draw(img)
		if countNearOpaque(img, tc.wantText, 45) <= 1 {
			t.Fatalf("%s badge must render semantic text colour", tc.name)
		}
		if !nonEmpty(img) {
			t.Fatalf("%s badge rendered empty", tc.name)
		}
		assertNoBorder(t, img, (Rect{0, 0, w, h}).Inset(ControlChrome), theme.Color(ColorBorder))
	}
	// Neutral badge uses surface fill; success uses successSoft.
	success := NewBadge(theme, "DONE", BadgeSuccess)
	w, h := success.PreferredSize()
	success.Rect = Rect{0, 0, w, h}
	si := newImage(w, h)
	success.Draw(si)
	if countNearOpaque(si, theme.Color(ColorSuccessSoft), 30) <= 20 {
		t.Fatalf("success badge must use successSoft fill")
	}
}

func TestSwitchRendering(t *testing.T) {
	theme := DefaultTheme()
	sw := NewSwitch(theme, false)
	w, h := sw.PreferredSize()
	if w != switchTrackWidth+ControlChrome*2 || h != switchTrackHeight+ControlChrome*2 {
		t.Fatalf("switch preferred size wrong: %dx%d", w, h)
	}
	sw.Rect = Rect{0, 0, w, h}
	off := newImage(w, h)
	sw.Draw(off)
	trackX := (w - switchTrackWidth) / 2
	trackY := (h - switchTrackHeight) / 2
	offSample := off.NRGBAAt(trackX+switchTrackWidth-6, trackY+switchTrackHeight/2)
	if offSample.A == 0 || !near(offSample, TrackInk(ThemeLight), 60) {
		t.Fatalf("unchecked switch track colour wrong: %+v", offSample)
	}

	sw.SetKnobProgress(0.5)
	mid := newImage(w, h)
	sw.Draw(mid)
	if diffPixels(off, mid) <= 20 {
		t.Fatalf("knob progress must move the knob")
	}

	onSwitch := NewSwitch(theme, true)
	onSwitch.Rect = Rect{0, 0, w, h}
	on := newImage(w, h)
	onSwitch.Draw(on)
	onSample := on.NRGBAAt(trackX+6, trackY+switchTrackHeight/2)
	if !near(onSample, theme.Color(ColorPrimary), 65) {
		t.Fatalf("checked switch track colour wrong: %+v", onSample)
	}
	if countNearOpaque(on, theme.Color(ColorPrimary), 70) <= 20 {
		t.Fatalf("checked switch must use primary fill")
	}

	hoverSwitch := NewSwitch(theme, false)
	hoverSwitch.Rect = Rect{0, 0, w, h}
	hoverSwitch.Hovered = true
	hi := newImage(w, h)
	hoverSwitch.Draw(hi)
	if diffPixels(off, hi) <= 20 {
		t.Fatalf("hover must change switch render")
	}

	focusSwitch := NewSwitch(theme, true)
	focusSwitch.Rect = Rect{0, 0, w, h}
	focusSwitch.ShowFocusRing = true
	fi := newImage(w, h)
	focusSwitch.Draw(fi)
	if countNear(fi, theme.Color(ColorAccent), 45, 64) <= 5 {
		t.Fatalf("switch focus ring must draw accent")
	}

	disabled := NewSwitch(theme, true)
	disabled.Disabled = true
	disabled.Rect = Rect{0, 0, w, h}
	di := newImage(w, h)
	disabled.Draw(di)
	if maxAlpha(di) <= 50 || maxAlpha(di) > 150 {
		t.Fatalf("disabled switch alpha out of range: %d", maxAlpha(di))
	}

	subtle := RadiusModeSubtle
	none := RadiusModeNone
	sw.SetRadiusModeOverride(&subtle)
	if got := sw.knobRadius(sw.EffectiveRadiusMode()); got != RadiusSubtleMicro {
		t.Fatalf("subtle knob radius = %v", got)
	}
	sw.SetRadiusModeOverride(&none)
	if got := sw.knobRadius(sw.EffectiveRadiusMode()); got != 0 {
		t.Fatalf("none knob radius = %v", got)
	}
	if sw.EffectiveRadius(ShapeMicro) != 0 {
		t.Fatalf("none micro radius must be 0")
	}
}

func TestLabelAndTextRendering(t *testing.T) {
	theme := DefaultTheme()
	l := NewLabelWithRole(theme, "AETHER", RoleSectionTitle, ColorText)
	w, h := l.PreferredSize()
	if w <= 0 || h < RoleSectionTitle.LineHeight() {
		t.Fatalf("label preferred size wrong: %dx%d", w, h)
	}
	l.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	l.Draw(img)
	if countNearOpaque(img, theme.Color(ColorText), 30) <= 20 {
		t.Fatalf("label must render text colour")
	}

	empty := NewLabelWithRole(theme, "", RoleBody, ColorText)
	empty.Rect = Rect{0, 0, 100, 30}
	ei := newImage(100, 30)
	empty.Draw(ei)
	if nonEmpty(ei) {
		t.Fatalf("empty label must draw nothing")
	}

	bold := NewLabelWithRole(theme, "AETHER", RoleSectionTitle, ColorText)
	bold.Bold = true
	bold.Rect = Rect{0, 0, w + 4, h}
	bi := newImage(w+4, h)
	bold.Draw(bi)
	if maxAlpha(bi) == 0 {
		t.Fatalf("bold label rendered empty")
	}

	accent := NewLabelWithRole(theme, "MIST", RoleControl, ColorAccent)
	aw, ah := accent.PreferredSize()
	accent.Rect = Rect{0, 0, aw, ah}
	ai := newImage(aw, ah)
	accent.Draw(ai)
	if countNearOpaque(ai, theme.Color(ColorAccent), 35) <= 5 {
		t.Fatalf("label must honour semantic colour role")
	}

	// Default constructor uses body/text.
	def := NewLabel(theme, "Body")
	if def.Role != RoleBody || def.ColorRole != ColorText {
		t.Fatalf("NewLabel defaults wrong: %+v", def)
	}

	mw, mh := MeasureText("AB", RoleControl.Size())
	if mw != 22 || mh != 14 {
		t.Fatalf("MeasureText wrong: %dx%d", mw, mh)
	}
	if tw, _ := MeasureText("中文", RoleControl.Size()); tw <= 0 {
		t.Fatalf("non-ASCII measurement must stay positive")
	}
	// DrawText supports non-ASCII fallback boxes without panicking.
	im := newImage(80, 30)
	DrawText(im, "中文", RoleBody.Size(), theme.Color(ColorText), 2, 2, false)
	if !nonEmpty(im) {
		t.Fatalf("non-ASCII fallback glyphs must render")
	}
}

func TestAmbientBackground(t *testing.T) {
	light := newImage(320, 180)
	PaintAmbientBackground(light, 320, 180, DefaultTheme())
	if alphaOf(light, 0, 0) != 255 || alphaOf(light, 319, 179) != 255 {
		t.Fatalf("ambient background must be opaque")
	}
	dark := newImage(320, 180)
	PaintAmbientBackground(dark, 320, 180, DarkTheme())
	if diffPixels(light, dark) <= 1000 {
		t.Fatalf("dark ambient background must differ from light")
	}
	if RelativeLuminance(light.NRGBAAt(160, 90)) <= RelativeLuminance(dark.NRGBAAt(160, 90)) {
		t.Fatalf("light background should be brighter than dark")
	}
}

func TestThemeOverridesAndComponents(t *testing.T) {
	theme := DefaultTheme()
	c := NewComponent(theme)
	mode := SurfaceMica
	level := TransparencyFrosted
	radius := RadiusModeSubtle
	c.SetSurfaceModeOverride(&mode)
	c.SetTransparencyOverride(&level)
	c.SetRadiusModeOverride(&radius)
	if c.EffectiveSurfaceMode() != SurfaceMica || c.EffectiveTransparency() != TransparencyFrosted ||
		c.EffectiveRadiusMode() != RadiusModeSubtle {
		t.Fatalf("component effective overrides wrong")
	}
	if c.EffectiveRadius(ShapeControl) != 6 || c.EffectiveRadius(ShapePanel) != 10 || c.EffectiveRadius(ShapeMicro) != 3 {
		t.Fatalf("component override radius wrong")
	}
	c.SetSurfaceModeOverride(nil)
	if c.EffectiveSurfaceMode() != theme.SurfaceMode {
		t.Fatalf("clearing override must follow theme")
	}
	clone := theme.WithThemeMode(ThemeDark).WithPaletteName(PaletteIce)
	if theme.ThemeMode != ThemeLight || theme.PaletteName != PaletteDefault {
		t.Fatalf("fluent theme updates must not mutate original")
	}
	if clone.Color(ColorPrimary) != PaletteColor(PaletteIce, ThemeDark, ColorPrimary) {
		t.Fatalf("clone palette lookup wrong")
	}
	if palette := clone.Palette(); palette.Color(ColorText) != clone.Color(ColorText) {
		t.Fatalf("Palette helper mismatch")
	}
	if ThemeDark.Key() != "dark" || ThemeLight.Key() != "light" {
		t.Fatalf("theme keys wrong")
	}
	if ThemeModeFromKey("bogus") != ThemeLight {
		t.Fatalf("unknown theme must fall back to light")
	}
	if DensityFromKey("compact").ControlHeight() != 36 || DensityFromKey("spacious").CardPadding() != 32 {
		t.Fatalf("density lookup wrong")
	}
	if RadiusModeFromKey("subtle") != RadiusModeSubtle || RadiusModeFromKey("none") != RadiusModeNone {
		t.Fatalf("radius mode lookup wrong")
	}
	if SurfaceModeFromKey("unknown") != SurfaceFrosted || TransparencyLevelFromKey("whatever") != TransparencyMica {
		t.Fatalf("unknown surface/transparency fallback wrong")
	}
	if MotionFastMsFor(true) != 0 || MotionSlowMsFor(false) != 220 || MotionPressScaleFor(true) != 1 {
		t.Fatalf("motion helpers wrong")
	}
	if NestedTint(1) != ColorMist || NestedTint(2) != ColorIris || NestedTint(3) != ColorPeach || NestedTint(9) != ColorMist {
		t.Fatalf("nested tint lookup wrong")
	}
	if NestedMix(2) != 0.18 {
		t.Fatalf("nested mix wrong")
	}
}

func TestCheckboxRendering(t *testing.T) {
	theme := DefaultTheme()
	cb := NewCheckbox(theme, "Remember", false)
	w, h := cb.PreferredSize()
	if h != maxInt(checkboxBoxSize, RoleControl.LineHeight())+ControlChrome*2 {
		t.Fatalf("checkbox height = %d", h)
	}
	cb.Rect = Rect{0, 0, w, h}
	off := newImage(w, h)
	cb.Draw(off)
	bx, by := ControlChrome, (h-checkboxBoxSize)/2
	offSample := off.NRGBAAt(bx+5, by+checkboxBoxSize-5)
	if offSample.A == 0 || !near(offSample, TrackInk(ThemeLight), 55) {
		t.Fatalf("unchecked checkbox fill wrong: %+v", offSample)
	}
	if countNearOpaque(off, theme.Color(ColorText), 60) <= 2 {
		t.Fatalf("checkbox label text must render")
	}

	// Check() sets checked state and paints primary fill with onPrimary check mark.
	cb.Check()
	if !cb.Checked || cb.Indeterminate || cb.CheckProgress != 1 {
		t.Fatalf("Check() state wrong: %+v", cb)
	}
	checked := newImage(w, h)
	cb.Draw(checked)
	checkedSample := checked.NRGBAAt(bx+5, by+checkboxBoxSize-5)
	if checkedSample.A != 255 || !near(checkedSample, theme.Color(ColorPrimary), 60) {
		t.Fatalf("checked checkbox fill wrong: %+v", checkedSample)
	}
	if countNearOpaque(checked, theme.Color(ColorOnPrimary), 75) <= 2 {
		t.Fatalf("checked checkbox must draw onPrimary check mark")
	}
	cb.SetCheckProgress(0.5)
	mid := newImage(w, h)
	cb.Draw(mid)
	if diffPixels(checked, mid) <= 5 {
		t.Fatalf("check progress must change the check mark")
	}
	cb.Uncheck()
	if cb.Checked || cb.CheckProgress != 0 {
		t.Fatalf("Uncheck() state wrong")
	}

	// Indeterminate dash.
	ind := NewCheckbox(theme, "", false)
	ind.SetIndeterminate(true)
	iw, ih := ind.PreferredSize()
	ind.Rect = Rect{0, 0, iw, ih}
	indImg := newImage(iw, ih)
	ind.Draw(indImg)
	if countNearOpaque(indImg, theme.Color(ColorOnPrimary), 75) <= 2 {
		t.Fatalf("indeterminate checkbox must draw onPrimary dash")
	}
	if ind.Toggle(); !ind.Checked || ind.Indeterminate {
		t.Fatalf("Toggle from indeterminate must select checked")
	}

	// Hover, pressed, focus ring.
	base := newImage(w, h)
	cb.Draw(base)
	cb.Hovered = true
	hover := newImage(w, h)
	cb.Draw(hover)
	if diffPixels(base, hover) <= 20 {
		t.Fatalf("checkbox hover must differ")
	}
	cb.Hovered = false
	cb.Pressed = true
	pressed := newImage(w, h)
	cb.Draw(pressed)
	if diffPixels(base, pressed) <= 20 {
		t.Fatalf("checkbox pressed must differ")
	}
	cb.Pressed = false
	cb.Press()
	if !cb.Pressed {
		t.Fatalf("Press must set pressed")
	}
	cb.Release()
	if cb.Pressed {
		t.Fatalf("Release must clear pressed")
	}
	cb.ShowFocusRing = true
	focus := newImage(w, h)
	cb.Draw(focus)
	if countNear(focus, theme.Color(ColorAccent), 45, 64) <= 5 {
		t.Fatalf("checkbox focus ring must use accent")
	}
	cb.ShowFocusRing = false

	// Disabled alpha and interaction guards.
	disabled := NewCheckbox(theme, "Disabled", true)
	disabled.Disabled = true
	dw, dh := disabled.PreferredSize()
	disabled.Rect = Rect{0, 0, dw, dh}
	di := newImage(dw, dh)
	disabled.Draw(di)
	if a := maxAlpha(di); a <= 50 || a > 150 {
		t.Fatalf("disabled checkbox alpha out of range: %d", a)
	}
	disabled.Toggle()
	if !disabled.Checked {
		t.Fatalf("disabled checkbox must ignore Toggle")
	}
	disabled.Press()
	if disabled.Pressed {
		t.Fatalf("disabled checkbox must ignore Press")
	}

	// Radius override: MICRO bucket default 8 / subtle 3 / none 0.
	subtle := RadiusModeSubtle
	none := RadiusModeNone
	cb.SetRadiusModeOverride(&subtle)
	if cb.EffectiveRadius(ShapeMicro) != 3 {
		t.Fatalf("subtle checkbox radius = %d, want 3", cb.EffectiveRadius(ShapeMicro))
	}
	cb.SetRadiusModeOverride(&none)
	if cb.EffectiveRadius(ShapeMicro) != 0 {
		t.Fatalf("none checkbox radius = %d, want 0", cb.EffectiveRadius(ShapeMicro))
	}
	cb.SetRadiusModeOverride(nil)
	if cb.EffectiveRadius(ShapeMicro) != 8 {
		t.Fatalf("default checkbox radius = %d, want 8", cb.EffectiveRadius(ShapeMicro))
	}

	rounded := NewCheckbox(theme, "", false)
	rw, rh := rounded.PreferredSize()
	rounded.Rect = Rect{0, 0, rw, rh}
	ri := newImage(rw, rh)
	rounded.Draw(ri)
	rounded.SetRadiusModeOverride(&none)
	si := newImage(rw, rh)
	rounded.Draw(si)
	rbx, rby := ControlChrome, (rh-checkboxBoxSize)/2
	if int(si.NRGBAAt(rbx+1, rby+1).A) <= int(ri.NRGBAAt(rbx+1, rby+1).A) {
		t.Fatalf("radius none checkbox corner must fill more than rounded")
	}

	// AetherCheck alias and NewCheck shorthand share the same component.
	alias := NewCheck(theme, "", false)
	if _, ok := interface{}(alias).(*AetherCheckbox); !ok {
		t.Fatalf("NewCheck must return *AetherCheckbox")
	}
}

func TestRadioRendering(t *testing.T) {
	theme := DefaultTheme()
	radio := NewRadio(theme, "5 MIN", true)
	w, h := radio.PreferredSize()
	if h != maxInt(radioBoxSize, RoleControl.LineHeight())+ControlChrome*2 {
		t.Fatalf("radio height = %d", h)
	}
	radio.Rect = Rect{0, 0, w, h}
	on := newImage(w, h)
	radio.Draw(on)
	bx, by := ControlChrome, (h-radioBoxSize)/2
	if countNearOpaque(on, theme.Color(ColorPrimary), 65) <= 20 {
		t.Fatalf("selected radio must use primary fill")
	}
	if countNearOpaque(on, theme.Color(ColorOnPrimary), 70) <= 2 {
		t.Fatalf("selected radio must draw onPrimary dot")
	}
	dotSample := on.NRGBAAt(bx+radioBoxSize/2, by+radioBoxSize/2)
	if dotSample.A != 255 || !near(dotSample, theme.Color(ColorOnPrimary), 20) {
		t.Fatalf("radio inner dot pixel wrong: %+v", dotSample)
	}

	offRadio := NewRadio(theme, "10 MIN", false)
	ow, oh := offRadio.PreferredSize()
	offRadio.Rect = Rect{0, 0, ow, oh}
	off := newImage(ow, oh)
	offRadio.Draw(off)
	offSample := off.NRGBAAt(ControlChrome+5, (oh-radioBoxSize)/2+radioBoxSize-5)
	if offSample.A == 0 || !near(offSample, TrackInk(ThemeLight), 55) {
		t.Fatalf("unselected radio fill wrong: %+v", offSample)
	}
	if countNearOpaque(off, theme.Color(ColorText), 60) <= 2 {
		t.Fatalf("radio label must render")
	}

	radio.SetSelectionProgress(0.5)
	mid := newImage(w, h)
	radio.Draw(mid)
	if diffPixels(on, mid) <= 5 {
		t.Fatalf("radio selection progress must change inner dot")
	}

	base := newImage(ow, oh)
	offRadio.Draw(base)
	offRadio.Hovered = true
	hover := newImage(ow, oh)
	offRadio.Draw(hover)
	if diffPixels(base, hover) <= 20 {
		t.Fatalf("radio hover must differ")
	}
	offRadio.Hovered = false
	offRadio.Pressed = true
	pressed := newImage(ow, oh)
	offRadio.Draw(pressed)
	if diffPixels(base, pressed) <= 20 {
		t.Fatalf("radio pressed must differ")
	}
	offRadio.Pressed = false
	offRadio.Press()
	if !offRadio.Pressed {
		t.Fatalf("radio Press must set pressed")
	}
	offRadio.Release()
	if offRadio.Pressed {
		t.Fatalf("radio Release must clear pressed")
	}

	offRadio.ShowFocusRing = true
	focus := newImage(ow, oh)
	offRadio.Draw(focus)
	if countNear(focus, theme.Color(ColorAccent), 45, 64) <= 5 {
		t.Fatalf("radio focus ring must draw accent")
	}
	offRadio.ShowFocusRing = false

	disabled := NewRadio(theme, "Disabled", false)
	disabled.Disabled = true
	dw, dh := disabled.PreferredSize()
	disabled.Rect = Rect{0, 0, dw, dh}
	di := newImage(dw, dh)
	disabled.Draw(di)
	if a := maxAlpha(di); a <= 50 || a > 150 {
		t.Fatalf("disabled radio alpha out of range: %d", a)
	}
	disabled.Select()
	if disabled.Selected {
		t.Fatalf("disabled radio must ignore Select")
	}

	// Default/subtle are circular; radius none squares the corners.
	circle := NewRadio(theme, "", false)
	cw, ch := circle.PreferredSize()
	circle.Rect = Rect{0, 0, cw, ch}
	ci := newImage(cw, ch)
	circle.Draw(ci)
	none := RadiusModeNone
	circle.SetRadiusModeOverride(&none)
	sq := newImage(cw, ch)
	circle.Draw(sq)
	cbx, cby := ControlChrome, (ch-radioBoxSize)/2
	if int(sq.NRGBAAt(cbx+1, cby+1).A) <= int(ci.NRGBAAt(cbx+1, cby+1).A) {
		t.Fatalf("radius none radio corner must fill more than circle")
	}
	subtle := RadiusModeSubtle
	circle.SetRadiusModeOverride(&subtle)
	if circle.EffectiveRadius(ShapeMicro) != 3 {
		t.Fatalf("subtle radio micro radius = %d, want 3", circle.EffectiveRadius(ShapeMicro))
	}

	// Radio group mutual exclusion.
	group := NewRadioGroup()
	a := NewRadio(theme, "A", true)
	b := NewRadio(theme, "B", false)
	group.Add(a)
	group.Add(b)
	if group.Selected() != a {
		t.Fatalf("group initial selection wrong")
	}
	b.Select()
	if !b.Selected || a.Selected || group.Selected() != b {
		t.Fatalf("radio group must enforce single selection")
	}
	group.Select(a)
	if !a.Selected || b.Selected || group.Selected() != a {
		t.Fatalf("group Select must move selection")
	}
}

func TestSliderRendering(t *testing.T) {
	theme := DefaultTheme()
	slider := NewSlider(theme, 0, 100, 70)
	w, h := slider.PreferredSize()
	if w != sliderPreferredWidth || h != theme.Density.ControlHeight()+ControlChrome*2 {
		t.Fatalf("slider preferred size wrong: %dx%d", w, h)
	}
	slider.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	slider.Draw(img)
	if a := img.NRGBAAt(0, 0).A; a != 0 {
		t.Fatalf("slider container must stay transparent, alpha=%d", a)
	}
	if countNearOpaque(img, theme.Color(ColorPrimary), 65) <= 30 {
		t.Fatalf("slider played track and thumb must use primary")
	}
	trackSample := img.NRGBAAt(w-20, h/2)
	if trackSample.A != 255 || !near(trackSample, TrackInk(ThemeLight), 70) {
		t.Fatalf("slider unplayed track colour wrong: %+v", trackSample)
	}

	zero := NewSlider(theme, 0, 100, 0)
	zero.Rect = Rect{0, 0, w, h}
	zeroImg := newImage(w, h)
	zero.Draw(zeroImg)
	if diffPixels(img, zeroImg) <= 100 {
		t.Fatalf("slider value must move played fill and thumb")
	}

	// Step snapping and clamping.
	slider.SetStep(5)
	slider.SetValue(73)
	if slider.Value != 75 {
		t.Fatalf("slider step snap = %v, want 75", slider.Value)
	}
	slider.SetValue(-20)
	if slider.Value != 0 {
		t.Fatalf("slider low clamp = %v, want 0", slider.Value)
	}
	slider.SetValue(240)
	if slider.Value != 100 {
		t.Fatalf("slider high clamp = %v, want 100", slider.Value)
	}
	slider.SetRange(0, 50)
	if slider.Value != 50 || slider.Fraction() != 1 {
		t.Fatalf("slider range clamp wrong: value=%v fraction=%v", slider.Value, slider.Fraction())
	}
	slider2 := NewSlider(theme, 0, 100, 50)
	slider2.SetStep(10)
	slider2.Increment()
	if slider2.Value != 60 {
		t.Fatalf("slider Increment = %v, want 60", slider2.Value)
	}
	slider2.Decrement()
	if slider2.Value != 50 {
		t.Fatalf("slider Decrement = %v, want 50", slider2.Value)
	}
	slider2.Adjust(15)
	if slider2.Value != 70 {
		t.Fatalf("slider Adjust snap = %v, want 70", slider2.Value)
	}
	slider2.PageUp()
	if slider2.Value != 100 {
		t.Fatalf("slider PageUp high clamp = %v, want 100", slider2.Value)
	}
	slider2.Home()
	if slider2.Value != 0 {
		t.Fatalf("slider Home = %v, want 0", slider2.Value)
	}
	slider2.End()
	if slider2.Value != 100 {
		t.Fatalf("slider End = %v, want 100", slider2.Value)
	}

	// Displayed fraction drives rendered transition independently of Value.
	transition := NewSlider(theme, 0, 100, 80)
	transition.Rect = Rect{0, 0, w, h}
	tFull := newImage(w, h)
	transition.Draw(tFull)
	transition.SetDisplayedFraction(0.2)
	tMid := newImage(w, h)
	transition.Draw(tMid)
	if diffPixels(tFull, tMid) <= 100 {
		t.Fatalf("displayed fraction must change rendered slider")
	}

	// Press scales the thumb 1.1; reduced motion keeps 1; release resets.
	slider3 := NewSlider(theme, 0, 100, 50)
	slider3.Rect = Rect{0, 0, w, h}
	base := newImage(w, h)
	slider3.Draw(base)
	slider3.Press()
	if !slider3.Pressed || math.Abs(slider3.ThumbScale-sliderPressThumbScale) > 1e-9 {
		t.Fatalf("slider Press thumb scale = %v", slider3.ThumbScale)
	}
	pressed := newImage(w, h)
	slider3.Draw(pressed)
	if diffPixels(base, pressed) <= 20 {
		t.Fatalf("pressed slider must scale thumb")
	}
	slider3.Release()
	if slider3.Pressed || slider3.ThumbScale != 1 {
		t.Fatalf("slider Release must reset thumb scale")
	}
	reduced := NewSlider(theme.WithReducedMotion(true), 0, 100, 50)
	reduced.Press()
	if reduced.ThumbScale != 1 {
		t.Fatalf("reduced motion slider press scale = %v, want 1", reduced.ThumbScale)
	}

	slider3.Hovered = true
	hover := newImage(w, h)
	slider3.Draw(hover)
	if diffPixels(base, hover) <= 20 {
		t.Fatalf("slider hover must differ")
	}
	slider3.Hovered = false
	slider3.ShowFocusRing = true
	focus := newImage(w, h)
	slider3.Draw(focus)
	if countNear(focus, theme.Color(ColorAccent), 45, 64) <= 5 {
		t.Fatalf("slider focus ring must draw accent")
	}
	slider3.ShowFocusRing = false

	disabled := NewSlider(theme, 0, 100, 50)
	disabled.Disabled = true
	disabled.Rect = Rect{0, 0, w, h}
	di := newImage(w, h)
	disabled.Draw(di)
	if a := maxAlpha(di); a <= 50 || a > 150 {
		t.Fatalf("disabled slider alpha out of range: %d", a)
	}
	disabled.Increment()
	if disabled.Value != 50 {
		t.Fatalf("disabled slider must ignore Increment")
	}
}

func TestProgressRendering(t *testing.T) {
	theme := DefaultTheme()
	progress := NewProgress(theme, 0.4)
	w, h := progress.PreferredSize()
	if w != progressPreferredWidth || h != progressBarHeight+ControlChrome*2 {
		t.Fatalf("progress preferred size wrong: %dx%d", w, h)
	}
	progress.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	progress.Draw(img)
	if a := img.NRGBAAt(0, 0).A; a != 0 {
		t.Fatalf("progress chrome area must be transparent, alpha=%d", a)
	}
	if countNearOpaque(img, theme.Color(ColorPrimary), 65) <= 20 {
		t.Fatalf("progress played fill must use primary")
	}
	trackSample := img.NRGBAAt(w-30, h/2)
	if trackSample.A != 255 || !near(trackSample, TrackInk(ThemeLight), 70) {
		t.Fatalf("progress track colour wrong: %+v", trackSample)
	}

	progress.SetValue(0.9)
	ninety := newImage(w, h)
	progress.Draw(ninety)
	if diffPixels(img, ninety) <= 100 {
		t.Fatalf("progress value must change fill width")
	}
	progress.SetValue(2)
	if progress.Value != 1 {
		t.Fatalf("progress must clamp above 1, got %v", progress.Value)
	}
	progress.SetValue(-1)
	if progress.Value != 0 {
		t.Fatalf("progress must clamp below 0, got %v", progress.Value)
	}
	progress.SetDisplayedValue(0.5)
	mid := newImage(w, h)
	progress.Draw(mid)
	progress.SetDisplayedValue(1)
	full := newImage(w, h)
	progress.Draw(full)
	if diffPixels(mid, full) <= 100 {
		t.Fatalf("displayed progress value must drive fill width")
	}

	disabled := NewProgress(theme, 0.6)
	disabled.Disabled = true
	disabled.Rect = Rect{0, 0, w, h}
	di := newImage(w, h)
	disabled.Draw(di)
	if a := maxAlpha(di); a <= 50 || a > 150 {
		t.Fatalf("disabled progress alpha out of range: %d", a)
	}

	// Radius none squares the bar ends; default uses the MICRO bucket capped at half height.
	none := RadiusModeNone
	rounded := NewProgress(theme, 1)
	rounded.Rect = Rect{0, 0, w, h}
	ri := newImage(w, h)
	rounded.Draw(ri)
	rounded.SetRadiusModeOverride(&none)
	si := newImage(w, h)
	rounded.Draw(si)
	barX := ControlChrome
	barY := (h - progressBarHeight) / 2
	if int(si.NRGBAAt(barX, barY).A) <= int(ri.NRGBAAt(barX, barY).A) {
		t.Fatalf("radius none progress corner must fill more than rounded: none=%d rounded=%d",
			si.NRGBAAt(barX, barY).A, ri.NRGBAAt(barX, barY).A)
	}
}

func TestAlertRendering(t *testing.T) {
	theme := DefaultTheme()
	cases := []struct {
		name     string
		tone     AlertTone
		wantText color.NRGBA
		wantBase color.NRGBA
		wantDot  color.NRGBA
	}{
		{"info", AlertInfo, theme.Color(ColorText), theme.Color(ColorSurface), theme.Color(ColorAccent)},
		{"success", AlertSuccess, theme.Color(ColorSuccess), theme.Color(ColorSuccessSoft), theme.Color(ColorSuccess)},
		{"warning", AlertWarning, theme.Color(ColorWarning), theme.Color(ColorWarningSoft), theme.Color(ColorWarning)},
		{"danger", AlertDanger, theme.Color(ColorDanger), theme.Color(ColorDangerSoft), theme.Color(ColorDanger)},
	}
	for _, tc := range cases {
		a := NewAlert(theme, "SYNC FAILED", tc.tone)
		w, h := a.PreferredSize()
		if h < alertMinHeight+ControlChrome*2 {
			t.Fatalf("%s alert height %d below minimum", tc.name, h)
		}
		a.Rect = Rect{0, 0, w, h}
		img := newImage(w, h)
		a.Draw(img)
		if countNearOpaque(img, tc.wantText, 50) <= 2 {
			t.Fatalf("%s alert must draw semantic text colour", tc.name)
		}
		if countNearOpaque(img, tc.wantBase, 50) <= 20 {
			t.Fatalf("%s alert must draw soft semantic fill", tc.name)
		}
		dotX := ControlChrome + alertPaddingH + alertDotSize/2
		dotY := ControlChrome + alertPaddingV + (maxInt(alertMinHeight, RoleControl.LineHeight()+alertPaddingV*2)-alertPaddingV*2)/2
		dot := img.NRGBAAt(dotX, dotY)
		if dot.A != 255 || !near(dot, tc.wantDot, 20) {
			t.Fatalf("%s alert status dot wrong: %+v", tc.name, dot)
		}
		assertNoBorder(t, img, (Rect{0, 0, w, h}).Inset(ControlChrome), theme.Color(ColorBorder))
	}

	// Multi-line message and optional title grow the banner height.
	plain := NewAlert(theme, "ONE LINE", AlertInfo)
	_, plainH := plain.PreferredSize()
	rich := NewAlert(theme, "LINE ONE\nLINE TWO", AlertSuccess)
	rich.Title = "NOTICE"
	rw, rh := rich.PreferredSize()
	if rh <= plainH {
		t.Fatalf("titled multi-line alert height %d must exceed %d", rh, plainH)
	}
	rich.Rect = Rect{0, 0, rw, rh}
	ri := newImage(rw, rh)
	rich.Draw(ri)
	if countNearOpaque(ri, theme.Color(ColorSuccess), 55) <= 5 {
		t.Fatalf("titled multi-line alert must render title and lines")
	}

	// Dark theme uses dark palette semantic colours.
	dark := DarkTheme()
	danger := NewAlert(dark, "FAILED", AlertDanger)
	dw, dh := danger.PreferredSize()
	danger.Rect = Rect{0, 0, dw, dh}
	di := newImage(dw, dh)
	danger.Draw(di)
	if countNearOpaque(di, dark.Color(ColorDangerSoft), 50) <= 20 {
		t.Fatalf("dark alert must use dark dangerSoft fill")
	}
}

func TestTabsRendering(t *testing.T) {
	theme := DefaultTheme().WithContainerMode(ContainerOn)
	tabs := NewTabs(theme)
	if tabs.SelectedIndex != -1 || tabs.SelectionProgress != 1 {
		t.Fatalf("new tabs initial state wrong")
	}
	if i := tabs.AddTab("OVERVIEW"); i != 0 {
		t.Fatalf("first AddTab index = %d", i)
	}
	tabs.AddTab("RECORDS")
	tabs.AddTab("SETTINGS")
	if tabs.TabCount() != 3 || tabs.SelectedIndex != 0 || tabs.SelectedLabel() != "OVERVIEW" {
		t.Fatalf("tabs auto-selection wrong: count=%d selected=%d label=%q",
			tabs.TabCount(), tabs.SelectedIndex, tabs.SelectedLabel())
	}
	w, h := tabs.PreferredSize()
	if h != theme.Density.ControlHeight()+ControlChrome*2 {
		t.Fatalf("tabs preferred height = %d", h)
	}
	tabs.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	tabs.Draw(img)
	if countNearOpaque(img, theme.Color(ColorPrimary), 60) <= 3 {
		t.Fatalf("selected tab must draw primary underline")
	}

	tabs.SetSelectedIndex(2)
	second := newImage(w, h)
	tabs.Draw(second)
	if tabs.SelectedLabel() != "SETTINGS" || diffPixels(img, second) <= 100 {
		t.Fatalf("SetSelectedIndex must move selection and redraw")
	}
	tabs.SetSelectionProgress(0.4)
	mid := newImage(w, h)
	tabs.Draw(mid)
	if diffPixels(second, mid) <= 10 {
		t.Fatalf("tab selection progress must change selected tab chrome")
	}
	tabs.SetSelectionProgress(1)

	tabs.HoverIndex = 1
	hover := newImage(w, h)
	tabs.Draw(hover)
	if diffPixels(second, hover) <= 10 {
		t.Fatalf("tab hover must differ")
	}
	tabs.HoverIndex = -1
	tabs.PressedIndex = 1
	pressed := newImage(w, h)
	tabs.Draw(pressed)
	if diffPixels(second, pressed) <= 10 {
		t.Fatalf("tab pressed must differ")
	}
	tabs.PressedIndex = -1

	tabs.ShowFocusRing = true
	focus := newImage(w, h)
	tabs.Draw(focus)
	if countNear(focus, theme.Color(ColorAccent), 45, 64) <= 5 {
		t.Fatalf("tabs focus ring must draw accent")
	}
	tabs.ShowFocusRing = false

	// Keyboard-equivalent movement wraps and supports Home/End helpers.
	tabs.SetSelectedIndex(0)
	tabs.MoveSelection(-1)
	if tabs.SelectedIndex != 2 {
		t.Fatalf("MoveSelection wrap = %d, want 2", tabs.SelectedIndex)
	}
	tabs.SelectFirst()
	if tabs.SelectedIndex != 0 {
		t.Fatalf("SelectFirst = %d", tabs.SelectedIndex)
	}
	tabs.SelectLast()
	if tabs.SelectedIndex != 2 {
		t.Fatalf("SelectLast = %d", tabs.SelectedIndex)
	}

	// Hit testing matches tab rectangles.
	widths, _ := tabs.tabWidths()
	tr := tabs.tabRect(1, widths)
	tr.H = theme.Density.ControlHeight() - tabsPadding*2
	if idx := tabs.TabIndexAt(tr.X+tr.W/2, tr.Y+tr.H/2); idx != 1 {
		t.Fatalf("TabIndexAt middle = %d, want 1", idx)
	}
	if idx := tabs.TabIndexAt(-5, -5); idx != -1 {
		t.Fatalf("TabIndexAt outside = %d, want -1", idx)
	}

	disabled := NewTabs(theme)
	disabled.AddTab("ONE")
	disabled.AddTab("TWO")
	dw, dh := disabled.PreferredSize()
	disabled.Rect = Rect{0, 0, dw, dh}
	disabled.Disabled = true
	di := newImage(dw, dh)
	disabled.Draw(di)
	if a := maxAlpha(di); a <= 50 || a > 150 {
		t.Fatalf("disabled tabs alpha out of range: %d", a)
	}
	disabled.MoveSelection(1)
	if disabled.SelectedIndex != 0 {
		t.Fatalf("disabled tabs must ignore MoveSelection")
	}

	// Radius none squares the tab list corners.
	none := RadiusModeNone
	rounded := NewTabs(theme)
	rounded.AddTab("A")
	roundW, roundH := rounded.PreferredSize()
	rounded.Rect = Rect{0, 0, roundW, roundH}
	ri := newImage(roundW, roundH)
	rounded.Draw(ri)
	rounded.SetRadiusModeOverride(&none)
	si := newImage(roundW, roundH)
	rounded.Draw(si)
	lx, ly := ControlChrome, ControlChrome
	if int(si.NRGBAAt(lx+1, ly+1).A) <= int(ri.NRGBAAt(lx+1, ly+1).A) {
		t.Fatalf("radius none tabs corner must fill more than rounded")
	}
}

func TestInteractiveControlOverrides(t *testing.T) {
	theme := DefaultTheme().WithBackdropBlurAvailable(true)
	solid := SurfaceSolid
	frostedLevel := TransparencyFrosted
	subtle := RadiusModeSubtle
	components := []struct {
		name string
		c    *Component
	}{
		{"checkbox", &NewCheckbox(theme, "A", false).Component},
		{"radio", &NewRadio(theme, "A", false).Component},
		{"slider", &NewSlider(theme, 0, 100, 30).Component},
		{"progress", &NewProgress(theme, 0.3).Component},
		{"alert", &NewAlert(theme, "A", AlertInfo).Component},
		{"tabs", &NewTabs(theme).Component},
		{"textField", &NewTextField(theme, "A").Component},
		{"textArea", &NewTextArea(theme, "A").Component},
		{"select", &NewSelect(theme, "A").Component},
		{"dialog", &NewDialog(theme, "A", "B").Component},
		{"toast", &NewToast(theme, "A", ToastInfo).Component},
	}
	for _, tc := range components {
		c := tc.c
		c.SetSurfaceModeOverride(&solid)
		c.SetTransparencyOverride(&frostedLevel)
		c.SetRadiusModeOverride(&subtle)
		if c.EffectiveSurfaceMode() != SurfaceSolid ||
			c.EffectiveTransparency() != TransparencyFrosted ||
			c.EffectiveRadiusMode() != RadiusModeSubtle {
			t.Fatalf("%s local overrides not effective", tc.name)
		}
		style := c.ResolveSurfaceStyle()
		if style.Translucent || style.SurfaceMode != SurfaceSolid {
			t.Fatalf("%s local solid surface override must win: %+v", tc.name, style)
		}
		if c.EffectiveRadius(ShapeMicro) != 3 || c.EffectiveRadius(ShapeControl) != 6 ||
			c.EffectiveRadius(ShapePanel) != 10 {
			t.Fatalf("%s local subtle radius mapping wrong", tc.name)
		}
		c.SetSurfaceModeOverride(nil)
		c.SetTransparencyOverride(nil)
		c.SetRadiusModeOverride(nil)
		if c.EffectiveSurfaceMode() != theme.SurfaceMode ||
			c.EffectiveTransparency() != theme.TransparencyLevel ||
			c.EffectiveRadiusMode() != theme.RadiusMode {
			t.Fatalf("%s clearing overrides must follow theme", tc.name)
		}
	}

	// Translucent ordering for checkbox fill: solid > mica > frosted > ultra.
	solidAlpha := checkboxBoxAlpha(theme, SurfaceSolid)
	micaAlpha := checkboxBoxAlpha(theme, SurfaceMica)
	frostedAlpha := checkboxBoxAlpha(theme, SurfaceFrosted)
	ultraAlpha := checkboxBoxAlpha(theme, SurfaceUltra)
	if solidAlpha != 255 {
		t.Fatalf("solid checkbox must be opaque, alpha=%d", solidAlpha)
	}
	if !(solidAlpha > micaAlpha && micaAlpha > frostedAlpha && frostedAlpha > ultraAlpha) {
		t.Fatalf("checkbox translucent ordering wrong: %d,%d,%d,%d",
			solidAlpha, micaAlpha, frostedAlpha, ultraAlpha)
	}
	if ultraAlpha <= 0 || ultraAlpha >= 255 {
		t.Fatalf("ultra checkbox must be translucent, alpha=%d", ultraAlpha)
	}

	// Local reduced transparency override forces opaque even when host offers translucency.
	reduced := TransparencyReduced
	cb := NewCheckbox(theme, "", false)
	cb.SetTransparencyOverride(&reduced)
	w, h := cb.PreferredSize()
	cb.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	cb.Draw(img)
	boxY := (h - checkboxBoxSize) / 2
	if a := img.NRGBAAt(ControlChrome+checkboxBoxSize-4, boxY+checkboxBoxSize-4).A; a != 255 {
		t.Fatalf("reduced transparency override must render opaque, alpha=%d", a)
	}
	// Theme reducedTransparency flag also forces opaque.
	thin := NewCheckbox(theme.WithReducedTransparency(true), "", false)
	thin.Rect = Rect{0, 0, w, h}
	ti := newImage(w, h)
	thin.Draw(ti)
	if a := ti.NRGBAAt(ControlChrome+checkboxBoxSize-4, boxY+checkboxBoxSize-4).A; a != 255 {
		t.Fatalf("reducedTransparency theme must render opaque, alpha=%d", a)
	}
}

func checkboxBoxAlpha(base *Theme, mode SurfaceMode) int {
	cb := NewCheckbox(base, "", true)
	cb.SetSurfaceModeOverride(&mode)
	w, h := cb.PreferredSize()
	cb.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	cb.Draw(img)
	boxY := (h - checkboxBoxSize) / 2
	return int(img.NRGBAAt(ControlChrome+checkboxBoxSize-4, boxY+checkboxBoxSize-4).A)
}

func TestContainerModeRendering(t *testing.T) {
	theme := DefaultTheme()
	if theme.ContainerMode != ContainerOff {
		t.Fatalf("default container mode = %v, want ContainerOff", theme.ContainerMode)
	}
	if ContainerOff.Key() != "off" || ContainerOn.Key() != "on" {
		t.Fatalf("container keys wrong: %q %q", ContainerOff.Key(), ContainerOn.Key())
	}
	if ContainerModeFromKey("ON") != ContainerOn || ContainerModeFromKey("off") != ContainerOff ||
		ContainerModeFromKey("bogus") != ContainerOff {
		t.Fatalf("container mode lookup fallback wrong")
	}
	var on = ContainerOn
	var off = ContainerOff
	if ResolveContainerMode(nil, nil) != ContainerOff ||
		ResolveContainerMode(theme, &on) != ContainerOn ||
		ResolveContainerMode(theme.WithContainerMode(ContainerOn), &off) != ContainerOff ||
		ResolveContainerMode(theme.WithContainerMode(ContainerOn), nil) != ContainerOn {
		t.Fatalf("ResolveContainerMode priority/fallback wrong")
	}
	onTheme := DefaultTheme().WithContainerMode(ContainerOn)
	if onTheme.WithContainerOverride(&off).ContainerMode != ContainerOff || onTheme.ContainerMode != ContainerOn {
		t.Fatalf("WithContainerOverride must not mutate original")
	}
	if onTheme.WithContainerOverride(nil).ContainerMode != ContainerOn {
		t.Fatalf("nil container override must preserve theme value")
	}

	// Default OFF: GlassCard keeps layout and state but paints no shell.
	card := NewGlassCard(theme)
	prefW, prefH := card.PreferredSize()
	card.Rect = Rect{0, 0, 320, 220}
	card.SetTint(ColorIris)
	card.SetNestingDepth(2)
	offImg := newImage(320, 220)
	card.Draw(offImg)
	if maxAlpha(offImg) != 0 {
		t.Fatalf("container off card must paint no shell, maxAlpha=%d", maxAlpha(offImg))
	}
	if card.Rect != (Rect{0, 0, 320, 220}) || card.NestingDepth != 2 || card.Tint != ColorIris {
		t.Fatalf("container off card must preserve layout and state: %+v", card)
	}
	unset := NewGlassCard(theme)
	unsetImg := newImage(prefW+10, prefH+10)
	unset.Draw(unsetImg)
	if unset.Rect.W != prefW || unset.Rect.H != prefH || maxAlpha(unsetImg) != 0 {
		t.Fatalf("container off card must still resolve preferred layout: rect=%+v", unset.Rect)
	}

	// Local ON overrides default OFF and restores full glass shell and shadow.
	card.SetContainerModeOverride(&on)
	cardOnImg := newImage(320, 220)
	card.Draw(cardOnImg)
	if cardOnImg.NRGBAAt(160, 110).A != 255 {
		t.Fatalf("local container on card centre must be opaque")
	}
	if countNearOpaque(cardOnImg, theme.Color(ColorSurface), 25) <= 100 {
		t.Fatalf("local container on card must use surface fill")
	}
	shape := (Rect{0, 0, 320, 220}).Inset(CardChrome)
	shadowBottomRight := cardOnImg.NRGBAAt(shape.X+shape.W-4, shape.Y+shape.H+5).A
	shadowTopLeft := cardOnImg.NRGBAAt(shape.X-6, shape.Y-6).A
	if shadowBottomRight == 0 || shadowBottomRight <= shadowTopLeft {
		t.Fatalf("container on card shadow wrong: bottomRight=%d topLeft=%d", shadowBottomRight, shadowTopLeft)

	}
	card.SetContainerModeOverride(nil)
	restored := newImage(320, 220)
	card.Draw(restored)
	if maxAlpha(restored) != 0 {
		t.Fatalf("clearing local container override must follow theme off")
	}

	// Theme ON renders by default; local OFF overrides theme ON.
	themed := NewGlassCard(onTheme)
	themed.Rect = Rect{0, 0, 320, 220}
	themedImg := newImage(320, 220)
	themed.Draw(themedImg)
	if maxAlpha(themedImg) == 0 {
		t.Fatalf("theme container on must paint card shell")
	}
	themed.SetContainerModeOverride(&off)
	themedOff := newImage(320, 220)
	themed.Draw(themedOff)
	if maxAlpha(themedOff) != 0 {
		t.Fatalf("local container off must suppress theme on card shell")
	}
	themed.SetContainerModeOverride(nil)
	themedAgain := newImage(320, 220)
	themed.Draw(themedAgain)
	if maxAlpha(themedAgain) == 0 {
		t.Fatalf("clearing override must follow theme container on")
	}

	// Tabs: OFF keeps tab strip layout, selected tab surface/underline/text but drops list shell.
	tabs := NewTabs(theme)
	tabs.AddTab("ONE")
	tabs.AddTab("TWO")
	tabs.SetSelectedIndex(0)
	tw, th := tabs.PreferredSize()
	tabs.Rect = Rect{0, 0, tw, th}
	offTabsImg := newImage(tw, th)
	tabs.Draw(offTabsImg)
	if tabs.Rect.W != tw || tabs.Rect.H != th {
		t.Fatalf("container off tabs must preserve layout")
	}
	if countNearOpaque(offTabsImg, theme.Color(ColorPrimary), 60) <= 3 {
		t.Fatalf("container off tabs must keep selected underline")
	}
	if countNearOpaque(offTabsImg, theme.Color(ColorText), 55) <= 2 {
		t.Fatalf("container off tabs must keep tab labels")
	}
	_, listWidth := tabs.tabWidths()
	listHeight := theme.Density.ControlHeight()
	padX := ControlChrome + listWidth - 2
	padY := ControlChrome + listHeight/2
	shadowX := padX
	shadowY := ControlChrome + listHeight + 3
	if offTabsImg.NRGBAAt(padX, padY).A != 0 {
		t.Fatalf("container off tab list padding must be transparent, alpha=%d", offTabsImg.NRGBAAt(padX, padY).A)
	}
	if offTabsImg.NRGBAAt(shadowX, shadowY).A != 0 {
		t.Fatalf("container off tab list must not draw shell shadow")
	}
	onTabs := NewTabs(onTheme)
	onTabs.AddTab("ONE")
	onTabs.AddTab("TWO")
	onTabs.SetSelectedIndex(0)
	onTabs.Rect = Rect{0, 0, tw, th}
	onTabsImg := newImage(tw, th)
	onTabs.Draw(onTabsImg)
	if onTabsImg.NRGBAAt(padX, padY).A == 0 {
		t.Fatalf("container on tab list must paint shell background")
	}
	if onTabsImg.NRGBAAt(shadowX, shadowY).A <= offTabsImg.NRGBAAt(shadowX, shadowY).A {
		t.Fatalf("container on tab list must paint shadow")
	}
	onTabs.SetContainerModeOverride(&off)
	onTabsOffImg := newImage(tw, th)
	onTabs.Draw(onTabsOffImg)
	if onTabsOffImg.NRGBAAt(padX, padY).A != 0 {
		t.Fatalf("local container off must suppress theme on tab list shell")
	}

	// Controls and floating layers keep their own surfaces regardless of container switch.
	renderControls := func(th *Theme) []*image.NRGBA {
		btn := NewButton(th, "OK", ButtonSecondary)
		bw, bh := btn.PreferredSize()
		btn.Rect = Rect{0, 0, bw, bh}
		bi := newImage(bw, bh)
		btn.Draw(bi)

		cb := NewCheckbox(th, "A", true)
		cw, ch := cb.PreferredSize()
		cb.Rect = Rect{0, 0, cw, ch}
		ci := newImage(cw, ch)
		cb.Draw(ci)

		al := NewAlert(th, "HELLO", AlertInfo)
		aw, ah := al.PreferredSize()
		al.Rect = Rect{0, 0, aw, ah}
		ai := newImage(aw, ah)
		al.Draw(ai)

		sel := NewSelect(th, "PICK")
		sel.AddOption("X")
		sel.SelectIndex(0)
		sw, sh := sel.PreferredSize()
		sel.Rect = Rect{0, 0, sw, sh}
		si := newImage(sw, sh)
		sel.Draw(si)
		mw, mh := sel.MenuPreferredSize()
		sel.SetOpen(true)
		sel.MenuRect = Rect{0, 0, mw, mh}
		mi := newImage(mw, mh)
		sel.DrawMenu(mi)
		return []*image.NRGBA{bi, ci, ai, si, mi}
	}
	offControls := renderControls(theme)
	onControls := renderControls(onTheme)
	for i := range offControls {
		if diffPixels(offControls[i], onControls[i]) != 0 {
			t.Fatalf("control %d must ignore container mode", i)
		}
	}
}

func TestTextFieldRendering(t *testing.T) {
	theme := DefaultTheme()
	f := NewTextField(theme, "EMAIL")
	w, h := f.PreferredSize()
	if w != fieldPreferredWidth || h != theme.Density.ControlHeight()+ControlChrome*2 {
		t.Fatalf("text field preferred size wrong: %dx%d", w, h)
	}
	f.Rect = Rect{0, 0, w, h}
	shape := (Rect{0, 0, w, h}).Inset(ControlChrome)

	phImg := newImage(w, h)
	f.Draw(phImg)
	if countNearOpaque(phImg, theme.Color(ColorMuted), 40) <= 3 {
		t.Fatalf("text field placeholder must use muted colour")
	}
	assertNoBorder(t, phImg, shape, theme.Color(ColorBorder))

	f.Text = "HELLO"
	valueImg := newImage(w, h)
	f.Draw(valueImg)
	if countNearOpaque(valueImg, theme.Color(ColorText), 45) <= 4 {
		t.Fatalf("text field value must use text colour")
	}
	if diffPixels(phImg, valueImg) <= 30 {
		t.Fatalf("text field value must differ from placeholder")
	}

	f.Hovered = true
	hoverImg := newImage(w, h)
	f.Draw(hoverImg)
	if diffPixels(valueImg, hoverImg) <= 10 {
		t.Fatalf("hover must change text field render")
	}
	f.Hovered = false

	f.ShowFocusRing = true
	focusImg := newImage(w, h)
	f.Draw(focusImg)
	if countNear(focusImg, theme.Color(ColorAccent), 45, 64) <= 5 {
		t.Fatalf("text field focus ring must draw accent")
	}
	f.ShowFocusRing = false

	f.Invalid = true
	invalidImg := newImage(w, h)
	f.Draw(invalidImg)
	if countNearOpaque(invalidImg, theme.Color(ColorDangerSoft), 35) <= 100 {
		t.Fatalf("invalid text field must use dangerSoft fill")
	}
	f.ShowFocusRing = true
	invalidFocus := newImage(w, h)
	f.Draw(invalidFocus)
	if countNear(invalidFocus, theme.Color(ColorDanger), 45, 64) <= 5 {
		t.Fatalf("invalid text field focus ring must use danger colour")
	}
	f.Invalid = false
	f.ShowFocusRing = false

	disabled := NewTextField(theme, "DISABLED")
	disabled.Disabled = true
	disabled.Rect = Rect{0, 0, w, h}
	di := newImage(w, h)
	disabled.Draw(di)
	if a := maxAlpha(di); a <= 50 || a > 150 {
		t.Fatalf("disabled text field alpha out of range: %d", a)
	}

	// Non-zero placement paints at the absolute Rect offset inside the destination.
	offset := NewTextField(theme, "OFFSET")
	offset.Rect = Rect{40, 30, w, h}
	canvas := newImage(340, 120)
	offset.Draw(canvas)
	if canvas.NRGBAAt(40+ControlChrome+w/2, 30+ControlChrome+h/2).A == 0 ||
		canvas.NRGBAAt(2, 2).A != 0 {
		t.Fatalf("offset text field must paint only at its Rect")
	}

	// Local surface override changes translucent interior alpha.
	translucent := DefaultTheme().WithBackdropBlurAvailable(true).WithSurfaceMode(SurfaceUltra)
	tf := NewTextField(translucent, "")
	tf.Rect = Rect{0, 0, w, h}
	ultraImg := newImage(w, h)
	tf.Draw(ultraImg)
	sampleX, sampleY := shape.X+shape.W/2, shape.Y+4
	ultraAlpha := ultraImg.NRGBAAt(sampleX, sampleY).A
	solid := SurfaceSolid
	tf.SetSurfaceModeOverride(&solid)
	solidImg := newImage(w, h)
	tf.Draw(solidImg)
	solidAlpha := solidImg.NRGBAAt(sampleX, sampleY).A
	if solidAlpha != 255 || ultraAlpha >= solidAlpha {
		t.Fatalf("text field local surface override wrong: ultra=%d solid=%d", ultraAlpha, solidAlpha)
	}

	// Local radius override squares corners.
	tf.SetSurfaceModeOverride(nil)
	tf.SetRadiusModeOverride(nil)
	roundedImg := newImage(w, h)
	tf.Draw(roundedImg)
	none := RadiusModeNone
	tf.SetRadiusModeOverride(&none)
	squareImg := newImage(w, h)
	tf.Draw(squareImg)
	if int(squareImg.NRGBAAt(shape.X+2, shape.Y+2).A) <= int(roundedImg.NRGBAAt(shape.X+2, shape.Y+2).A) {
		t.Fatalf("text field radius none must square corners")
	}
}

func TestTextAreaRendering(t *testing.T) {
	theme := DefaultTheme()
	a := NewTextArea(theme, "NOTES")
	w, h := a.PreferredSize()
	minContent := int(math.Round(float64(theme.Density.ControlHeight()) * textAreaMinHeightFactor))
	expectedContent := maxInt(minContent, textAreaDefaultRows*RoleControl.LineHeight()+textAreaVerticalPadding*2)
	if w != fieldPreferredWidth || h != expectedContent+ControlChrome*2 {
		t.Fatalf("text area preferred size wrong: %dx%d want h=%d", w, h, expectedContent+ControlChrome*2)
	}
	a.Rect = Rect{0, 0, w, h}
	shape := (Rect{0, 0, w, h}).Inset(ControlChrome)

	phImg := newImage(w, h)
	a.Draw(phImg)
	if countNearOpaque(phImg, theme.Color(ColorMuted), 40) <= 3 {
		t.Fatalf("text area placeholder must use muted colour")
	}
	assertNoBorder(t, phImg, shape, theme.Color(ColorBorder))

	a.Text = "FIRST LINE\nSECOND LINE"
	valueImg := newImage(w, h)
	a.Draw(valueImg)
	if countNearOpaque(valueImg, theme.Color(ColorText), 45) <= 6 {
		t.Fatalf("text area must render multi-line text")
	}
	if diffPixels(phImg, valueImg) <= 50 {
		t.Fatalf("text area value must differ from placeholder")
	}
	firstLineText := countNearOpaque(valueImg, theme.Color(ColorText), 45)
	a.Text = "FIRST LINE"
	oneLine := newImage(w, h)
	a.Draw(oneLine)
	if countNearOpaque(oneLine, theme.Color(ColorText), 45) >= firstLineText {
		t.Fatalf("text area second line must add rendered text")
	}

	a.Rows = 6
	if _, h6 := a.PreferredSize(); h6 <= h {
		t.Fatalf("text area rows must increase preferred height: %d <= %d", h6, h)
	}
	a.Rows = 3
	a.Text = ""

	a.Hovered = true
	hoverImg := newImage(w, h)
	a.Draw(hoverImg)
	if diffPixels(phImg, hoverImg) <= 10 {
		t.Fatalf("hover must change text area render")
	}
	a.Hovered = false

	a.ShowFocusRing = true
	focusImg := newImage(w, h)
	a.Draw(focusImg)
	if countNear(focusImg, theme.Color(ColorAccent), 45, 64) <= 5 {
		t.Fatalf("text area focus ring must draw accent")
	}

	a.Invalid = true
	a.Text = "BAD"
	invalidImg := newImage(w, h)
	a.Draw(invalidImg)
	if countNearOpaque(invalidImg, theme.Color(ColorDangerSoft), 35) <= 100 {
		t.Fatalf("invalid text area must use dangerSoft fill")
	}
	a.Invalid = false
	a.ShowFocusRing = false
	a.Text = ""

	disabled := NewTextArea(theme, "DISABLED")
	disabled.Disabled = true
	_, dh := disabled.PreferredSize()
	disabled.Rect = Rect{0, 0, w, dh}
	di := newImage(w, dh)
	disabled.Draw(di)
	if alpha := maxAlpha(di); alpha <= 50 || alpha > 150 {
		t.Fatalf("disabled text area alpha out of range: %d", alpha)
	}

	offsetArea := NewTextArea(theme, "OFFSET")
	offsetArea.Rect = Rect{40, 30, w, h}
	areaCanvas := newImage(340, 200)
	offsetArea.Draw(areaCanvas)
	if areaCanvas.NRGBAAt(40+ControlChrome+w/2, 30+ControlChrome+h/2).A == 0 ||
		areaCanvas.NRGBAAt(2, 2).A != 0 {
		t.Fatalf("offset text area must paint only at its Rect")
	}

	translucent := DefaultTheme().WithBackdropBlurAvailable(true).WithSurfaceMode(SurfaceUltra)
	ta := NewTextArea(translucent, "")
	_, th := ta.PreferredSize()
	ta.Rect = Rect{0, 0, w, th}
	tShape := (Rect{0, 0, w, th}).Inset(ControlChrome)
	ultraImg := newImage(w, th)
	ta.Draw(ultraImg)
	sx, sy := tShape.X+tShape.W/2, tShape.Y+4
	ultraAlpha := ultraImg.NRGBAAt(sx, sy).A
	solid := SurfaceSolid
	ta.SetSurfaceModeOverride(&solid)
	solidImg := newImage(w, th)
	ta.Draw(solidImg)
	solidAlpha := solidImg.NRGBAAt(sx, sy).A
	if solidAlpha != 255 || ultraAlpha >= solidAlpha {
		t.Fatalf("text area local surface override wrong: ultra=%d solid=%d", ultraAlpha, solidAlpha)
	}
}

func TestSelectRendering(t *testing.T) {
	theme := DefaultTheme()
	s := NewSelect(theme, "CHOOSE")
	if s.SelectedIndex != -1 || s.HighlightedIndex != -1 || s.Open {
		t.Fatalf("new select initial state wrong: %+v", s)
	}
	s.AddOption("ALPHA")
	s.AddDisabledOption("BETA")
	s.AddOption("GAMMA")
	if s.OptionCount() != 3 || s.OptionLabel(2) != "GAMMA" {
		t.Fatalf("select option bookkeeping wrong")
	}
	w, h := s.PreferredSize()
	if w != fieldPreferredWidth || h != theme.Density.ControlHeight()+ControlChrome*2 {
		t.Fatalf("select preferred size wrong: %dx%d", w, h)
	}
	s.Rect = Rect{0, 0, w, h}
	shape := (Rect{0, 0, w, h}).Inset(ControlChrome)

	closedImg := newImage(w, h)
	s.Draw(closedImg)
	if countNearOpaque(closedImg, theme.Color(ColorMuted), 40) <= 3 {
		t.Fatalf("select placeholder and chevron must use muted colour")
	}
	assertNoBorder(t, closedImg, shape, theme.Color(ColorBorder))

	if s.SelectIndex(1) {
		t.Fatalf("disabled option must not be selectable")
	}
	if !s.SelectIndex(2) || s.SelectedLabel() != "GAMMA" {
		t.Fatalf("select index selection failed")
	}
	valueImg := newImage(w, h)
	s.Draw(valueImg)
	if countNearOpaque(valueImg, theme.Color(ColorText), 45) <= 3 {
		t.Fatalf("select value must use text colour")
	}
	if diffPixels(closedImg, valueImg) <= 30 {
		t.Fatalf("select selected value must differ from placeholder")
	}
	if s.SelectedIndex != 2 {
		t.Fatalf("select selected index wrong: %d", s.SelectedIndex)
	}

	s.Hovered = true
	hoverImg := newImage(w, h)
	s.Draw(hoverImg)
	if diffPixels(valueImg, hoverImg) <= 10 {
		t.Fatalf("hover must change select render")
	}
	s.Hovered = false

	s.ShowFocusRing = true
	focusImg := newImage(w, h)
	s.Draw(focusImg)
	if countNear(focusImg, theme.Color(ColorAccent), 45, 64) <= 5 {
		t.Fatalf("select focus ring must draw accent")
	}
	s.ShowFocusRing = false

	disabled := NewSelect(theme, "X")
	disabled.AddOption("A")
	disabled.SelectIndex(0)
	disabled.Disabled = true
	disabled.Rect = Rect{0, 0, w, h}
	di := newImage(w, h)
	disabled.Draw(di)
	if alpha := maxAlpha(di); alpha <= 50 || alpha > 150 {
		t.Fatalf("disabled select alpha out of range: %d", alpha)
	}
	disabled.ToggleOpen()
	if disabled.Open {
		t.Fatalf("disabled select must ignore ToggleOpen")
	}
	if disabled.CommitHighlighted() {
		t.Fatalf("disabled select must ignore CommitHighlighted")
	}

	offsetSelect := NewSelect(theme, "OFFSET")
	offsetSelect.AddOption("A")
	offsetSelect.SelectIndex(0)
	offsetSelect.Rect = Rect{40, 30, w, h}
	selectCanvas := newImage(340, 120)
	offsetSelect.Draw(selectCanvas)
	if selectCanvas.NRGBAAt(40+ControlChrome+w/2, 30+ControlChrome+h/2).A == 0 ||
		selectCanvas.NRGBAAt(2, 2).A != 0 {
		t.Fatalf("offset select must paint only at its Rect")
	}

	// Radius none squares closed-field corners.
	rounded := NewSelect(theme, "")
	rounded.AddOption("A")
	rounded.Rect = Rect{0, 0, w, h}
	ri := newImage(w, h)
	rounded.Draw(ri)
	none := RadiusModeNone
	rounded.SetRadiusModeOverride(&none)
	si := newImage(w, h)
	rounded.Draw(si)
	if int(si.NRGBAAt(shape.X+2, shape.Y+2).A) <= int(ri.NRGBAAt(shape.X+2, shape.Y+2).A) {
		t.Fatalf("select radius none must square corners")
	}

	// Dropdown menu metrics and painting.
	mw, mh := s.MenuPreferredSize()
	expectedMenuH := s.visibleRowCount()*selectRowHeight + selectMenuPadding*2 + ControlChrome*2
	if mh != expectedMenuH {
		t.Fatalf("select menu height = %d, want %d", mh, expectedMenuH)
	}
	expectedVisualW := maxInt(selectMenuMinWidth, w-ControlChrome*2)
	if mw != expectedVisualW+ControlChrome*2 {
		t.Fatalf("select menu width = %d, want %d", mw, expectedVisualW+ControlChrome*2)
	}
	s.SetOpen(true)
	if !s.Open || s.OpenProgress != 1 {
		t.Fatalf("SetOpen(true) must set open state and progress")
	}
	s.MenuRect = Rect{0, 0, mw, mh}
	menuImg := newImage(mw, mh)
	s.DrawMenu(menuImg)
	menuShape := (Rect{0, 0, mw, mh}).Inset(ControlChrome)
	if countNearOpaque(menuImg, theme.Color(ColorSurface), 30) <= 100 {
		t.Fatalf("select menu must paint floating surface")
	}
	// Selected row: primary accent bar and primary text.
	rowY := menuShape.Y + selectMenuPadding + 2*selectRowHeight
	barY := rowY + (selectRowHeight-selectSelectedBarHeight)/2
	barSample := menuImg.NRGBAAt(menuShape.X+selectMenuPadding+selectSelectedBarInset+1,
		barY+selectSelectedBarHeight/2)
	if barSample.A < 200 || !near(barSample, theme.Color(ColorPrimary), 50) {
		t.Fatalf("select selected row accent bar wrong: %+v", barSample)
	}
	if countNearOpaque(menuImg, theme.Color(ColorPrimary), 55) <= 5 {
		t.Fatalf("select selected row must use primary text/bar")
	}
	// Disabled option text uses muted at reduced alpha blended over surface.
	disabledText := Mix(theme.Color(ColorSurface), theme.Color(ColorMuted), selectDisabledOptionAlpha)
	if countNearOpaque(menuImg, disabledText, 40) <= 0 {
		t.Fatalf("select disabled option text colour missing")
	}

	beforeHighlight := newImage(mw, mh)
	s.DrawMenu(beforeHighlight)
	s.SetHighlightedIndex(0)
	highlightImg := newImage(mw, mh)
	s.DrawMenu(highlightImg)
	if diffPixels(beforeHighlight, highlightImg) <= 20 {
		t.Fatalf("select highlighted row must differ")
	}

	s.SetOpenProgress(0.5)
	halfImg := newImage(mw, mh)
	s.DrawMenu(halfImg)
	if diffPixels(menuImg, halfImg) <= 20 {
		t.Fatalf("select open progress must change menu render")
	}
	if maxAlpha(halfImg) >= maxAlpha(menuImg) {
		t.Fatalf("select half open progress must reduce alpha: %d vs %d", maxAlpha(halfImg), maxAlpha(menuImg))
	}
	s.SetOpenProgress(1)
	s.SetOpen(false)
	if s.Open || s.OpenProgress != 0 {
		t.Fatalf("SetOpen(false) must clear open state")
	}
	closedMenu := newImage(mw, mh)
	s.DrawMenu(closedMenu)
	if maxAlpha(closedMenu) != 0 {
		t.Fatalf("closed select must not paint menu")
	}

	// Keyboard highlight movement skips disabled options and wraps.
	kb := NewSelect(theme, "")
	kb.AddOption("A")
	kb.AddDisabledOption("B")
	kb.AddOption("C")
	kb.MoveHighlight(1)
	if kb.HighlightedIndex != 0 {
		t.Fatalf("first MoveHighlight = %d, want 0", kb.HighlightedIndex)
	}
	kb.MoveHighlight(1)
	if kb.HighlightedIndex != 2 {
		t.Fatalf("MoveHighlight must skip disabled, got %d", kb.HighlightedIndex)
	}
	kb.MoveHighlight(1)
	if kb.HighlightedIndex != 0 {
		t.Fatalf("MoveHighlight wrap = %d, want 0", kb.HighlightedIndex)
	}
	kb.MoveHighlight(-1)
	if kb.HighlightedIndex != 2 {
		t.Fatalf("MoveHighlight reverse wrap = %d, want 2", kb.HighlightedIndex)
	}
	kb.HighlightFirst()
	if kb.HighlightedIndex != 0 {
		t.Fatalf("HighlightFirst = %d", kb.HighlightedIndex)
	}
	kb.HighlightLast()
	if kb.HighlightedIndex != 2 {
		t.Fatalf("HighlightLast = %d", kb.HighlightedIndex)
	}
	kb.SetHighlightedIndex(1)
	if kb.HighlightedIndex != -1 {
		t.Fatalf("SetHighlightedIndex must reject disabled option")
	}
	kb.SetHighlightedIndex(0)
	kb.OpenList()
	if !kb.CommitHighlighted() || kb.SelectedIndex != 0 || kb.SelectedLabel() != "A" || kb.Open {
		t.Fatalf("CommitHighlighted state wrong: %+v", kb)
	}

	// Local overrides apply to the menu surface as well.
	translucent := DefaultTheme().WithBackdropBlurAvailable(true).WithSurfaceMode(SurfaceUltra)
	ms := NewSelect(translucent, "")
	ms.AddOption("A")
	ms.AddOption("B")
	ms.Rect = Rect{0, 0, w, h}
	ms.SetOpen(true)
	mmw, mmh := ms.MenuPreferredSize()
	ms.MenuRect = Rect{0, 0, mmw, mmh}
	ultraMenu := newImage(mmw, mmh)
	ms.DrawMenu(ultraMenu)
	msShape := (Rect{0, 0, mmw, mmh}).Inset(ControlChrome)
	sampleX, sampleY := msShape.X+msShape.W-12, msShape.Y+msShape.H-4
	ultraAlpha := ultraMenu.NRGBAAt(sampleX, sampleY).A
	solid := SurfaceSolid
	ms.SetSurfaceModeOverride(&solid)
	solidMenu := newImage(mmw, mmh)
	ms.DrawMenu(solidMenu)
	solidAlpha := solidMenu.NRGBAAt(sampleX, sampleY).A
	if solidAlpha != 255 || ultraAlpha >= solidAlpha {
		t.Fatalf("select local surface override wrong for menu: ultra=%d solid=%d", ultraAlpha, solidAlpha)
	}
}

func TestDialogRendering(t *testing.T) {
	theme := DefaultTheme()
	d := NewDialog(theme, "CONFIRM", "DELETE THE ITEM?")
	d.AddAction("CANCEL")
	d.AddAction("DELETE")
	if !d.Open || d.Progress != 1 {
		t.Fatalf("new dialog must be open immediately: %+v", d)
	}
	prefW, prefH := d.PreferredSize()
	if prefW != dialogMaxWidth+dialogEdgeMargin*2 || prefH <= dialogEdgeMargin*2 {
		t.Fatalf("dialog preferred size wrong: %dx%d", prefW, prefH)
	}
	d.Rect = Rect{0, 0, 640, 480}
	img := newImage(640, 480)
	d.Draw(img)

	// Default backdrop follows transparency level (mica 42%).
	corner := img.NRGBAAt(2, 2)
	wantScrim := TransparencyMica.DialogBackdropOpacity()
	if math.Abs(float64(corner.A)-math.Round(wantScrim*255)) > 2 ||
		!near(corner, WithAlpha(ParseHex("#11152d"), wantScrim), 6) {
		t.Fatalf("dialog default backdrop wrong: %+v", corner)
	}

	// Centered panel surface and content.
	card := d.CardBounds()
	pad := theme.Density.CardPadding()
	panelSample := img.NRGBAAt(card.X+pad/2, card.Y+card.H/2)
	if panelSample.A != 255 {
		t.Fatalf("dialog panel must be opaque under fallback: alpha=%d", panelSample.A)
	}
	if countNearOpaque(img, theme.Color(ColorSurface), 30) <= 100 {
		t.Fatalf("dialog panel must use surface fill")
	}
	if countNearOpaque(img, theme.Color(ColorText), 55) <= 5 {
		t.Fatalf("dialog title/message must render text")
	}
	if countNearOpaque(img, theme.Color(ColorPrimary), 60) <= 20 {
		t.Fatalf("dialog primary action must use primary fill")
	}
	if countNearOpaque(img, theme.Color(ColorOnPrimary), 40) <= 2 {
		t.Fatalf("dialog primary action text must use onPrimary")
	}
	closeRect := d.CloseBounds()
	if closeRect.W != dialogCloseSize || closeRect.H != dialogCloseSize {
		t.Fatalf("dialog close bounds wrong: %+v", closeRect)
	}

	// Backdrop presets and exact override clamping.
	for _, tc := range []struct {
		name   string
		preset DialogBackdrop
		want   float64
	}{
		{"default", DialogBackdropDefault, TransparencyMica.DialogBackdropOpacity()},
		{"subtle", DialogBackdropSubtle, 0.24},
		{"strong", DialogBackdropStrong, 0.62},
		{"none", DialogBackdropNone, 0},
	} {
		d.SetBackdrop(tc.preset)
		if got := d.EffectiveBackdropOpacity(); math.Abs(got-tc.want) > 1e-9 {
			t.Fatalf("%s backdrop opacity = %v, want %v", tc.name, got, tc.want)
		}
		if tc.preset == DialogBackdropSubtle || tc.preset == DialogBackdropStrong {
			probe := newImage(640, 480)
			d.Draw(probe)
			wantAlpha := int(math.Round(tc.want * 255))
			if diff := int(probe.NRGBAAt(2, 2).A) - wantAlpha; diff < -2 || diff > 2 {
				t.Fatalf("%s rendered backdrop alpha = %d, want %d", tc.name, probe.NRGBAAt(2, 2).A, wantAlpha)
			}
		}
	}
	d.SetBackdrop(DialogBackdropStrong)
	d.SetBackdropOpacity(0.5)
	if got := d.EffectiveBackdropOpacity(); got != 0.5 {
		t.Fatalf("backdrop override = %v, want 0.5", got)
	}
	d.SetBackdropOpacity(2)
	if got := d.EffectiveBackdropOpacity(); got != 1 {
		t.Fatalf("backdrop override must clamp to 1, got %v", got)
	}
	d.SetBackdropOpacity(-1)
	if got := d.EffectiveBackdropOpacity(); got != 0 {
		t.Fatalf("backdrop override must clamp to 0, got %v", got)
	}
	d.ClearBackdropOpacity()
	if got := d.EffectiveBackdropOpacity(); got != 0.62 {
		t.Fatalf("clearing override must follow preset, got %v", got)
	}
	d.SetBackdrop(DialogBackdropNone)
	noneImg := newImage(640, 480)
	d.Draw(noneImg)
	if noneImg.NRGBAAt(2, 2).A != 0 {
		t.Fatalf("backdrop none must leave corner transparent, alpha=%d", noneImg.NRGBAAt(2, 2).A)
	}
	if countNearOpaque(noneImg, theme.Color(ColorSurface), 30) <= 100 {
		t.Fatalf("backdrop none must still paint dialog panel")
	}

	// Level-derived default for frosted and ultra.
	frosted := NewDialog(theme.WithTransparencyLevel(TransparencyFrosted), "T", "M")
	if math.Abs(frosted.EffectiveBackdropOpacity()-TransparencyFrosted.DialogBackdropOpacity()) > 1e-9 {
		t.Fatalf("frosted default backdrop wrong: %v", frosted.EffectiveBackdropOpacity())
	}

	// Dark theme backdrop ink is black.
	darkD := NewDialog(DarkTheme(), "T", "M")
	darkD.Rect = Rect{0, 0, 640, 480}
	darkD.SetBackdrop(DialogBackdropStrong)
	darkImg := newImage(640, 480)
	darkD.Draw(darkImg)
	darkCorner := darkImg.NRGBAAt(2, 2)
	if math.Abs(float64(darkCorner.A)-math.Round(0.62*255)) > 2 ||
		darkCorner.R > 3 || darkCorner.G > 3 || darkCorner.B > 3 {
		t.Fatalf("dark dialog backdrop ink wrong: %+v", darkCorner)
	}

	// Focus ring, hover and pressed states on close button.
	d.SetBackdrop(DialogBackdropDefault)
	baseImg := newImage(640, 480)
	d.Draw(baseImg)
	d.ShowFocusRing = true
	focusImg := newImage(640, 480)
	d.Draw(focusImg)
	if countNear(focusImg, theme.Color(ColorAccent), 45, 64) <= 5 {
		t.Fatalf("dialog focus ring must draw accent")
	}
	d.ShowFocusRing = false
	d.Hovered = true
	hoverImg := newImage(640, 480)
	d.Draw(hoverImg)
	if diffPixels(baseImg, hoverImg) <= 5 {
		t.Fatalf("dialog close hover must change render")
	}
	d.Pressed = true
	pressedImg := newImage(640, 480)
	d.Draw(pressedImg)
	if diffPixels(hoverImg, pressedImg) <= 2 {
		t.Fatalf("dialog close press must change render")
	}
	d.Hovered = false
	d.Pressed = false

	// Open transition progress.
	d.SetProgress(0.5)
	halfImg := newImage(640, 480)
	d.Draw(halfImg)
	if diffPixels(baseImg, halfImg) <= 100 {
		t.Fatalf("dialog progress must change render")
	}
	if halfImg.NRGBAAt(2, 2).A >= baseImg.NRGBAAt(2, 2).A {
		t.Fatalf("half progress must fade backdrop")
	}
	d.SetProgress(0)
	zeroImg := newImage(640, 480)
	d.Draw(zeroImg)
	if maxAlpha(zeroImg) != 0 {
		t.Fatalf("zero progress dialog must paint nothing")
	}
	d.Show()
	d.Open = false
	closedImg := newImage(640, 480)
	d.Draw(closedImg)
	if maxAlpha(closedImg) != 0 {
		t.Fatalf("closed dialog must paint nothing")
	}
	d.Show()

	// Disabled dims the panel layer.
	disabledPanel := func() int {
		d.Disabled = true
		di := newImage(640, 480)
		d.Draw(di)
		defer func() { d.Disabled = false }()
		return int(di.NRGBAAt(card.X+pad/2, card.Y+card.H/2).A)
	}()
	if disabledPanel >= 255 || disabledPanel <= 100 {
		t.Fatalf("disabled dialog panel alpha out of range: %d", disabledPanel)
	}

	// Local surface override changes panel opacity on translucent hosts.
	ultraTheme := DefaultTheme().WithBackdropBlurAvailable(true).WithSurfaceMode(SurfaceUltra)
	ud := NewDialog(ultraTheme, "T", "M")
	ud.Rect = Rect{0, 0, 640, 480}
	ud.SetBackdrop(DialogBackdropNone)
	ucard := ud.CardBounds()
	ultraImg := newImage(640, 480)
	ud.Draw(ultraImg)
	ux, uy := ucard.X+ud.theme().Density.CardPadding()/2, ucard.Y+ucard.H/2
	ultraAlpha := ultraImg.NRGBAAt(ux, uy).A
	solid := SurfaceSolid
	ud.SetSurfaceModeOverride(&solid)
	solidImg := newImage(640, 480)
	ud.Draw(solidImg)
	solidAlpha := solidImg.NRGBAAt(ux, uy).A
	if solidAlpha != 255 || ultraAlpha >= solidAlpha || ultraAlpha == 0 {
		t.Fatalf("dialog local surface override wrong: ultra=%d solid=%d", ultraAlpha, solidAlpha)
	}

	// Radius none squares the panel corners.
	rd := NewDialog(theme, "T", "M")
	rd.Rect = Rect{0, 0, 640, 480}
	rd.SetBackdrop(DialogBackdropNone)
	rCard := rd.CardBounds()
	roundImg := newImage(640, 480)
	rd.Draw(roundImg)
	roundCorner := roundImg.NRGBAAt(rCard.X+2, rCard.Y+2).A
	none := RadiusModeNone
	rd.SetRadiusModeOverride(&none)
	squareImg := newImage(640, 480)
	rd.Draw(squareImg)
	squareCorner := squareImg.NRGBAAt(rCard.X+2, rCard.Y+2).A
	if squareCorner <= roundCorner || squareCorner <= 200 {
		t.Fatalf("dialog radius none corner wrong: rounded=%d square=%d", roundCorner, squareCorner)
	}

	// Floating layer keeps its surface regardless of ContainerMode.
	renderDialog := func(th *Theme) *image.NRGBA {
		dd := NewDialog(th, "T", "M")
		dd.AddAction("OK")
		dd.Rect = Rect{0, 0, 640, 480}
		im := newImage(640, 480)
		dd.Draw(im)
		return im
	}
	if diffPixels(renderDialog(theme), renderDialog(theme.WithContainerMode(ContainerOn))) != 0 {
		t.Fatalf("dialog must ignore container mode")
	}
	clean := image.NewNRGBA(image.Rect(0, 0, 640, 480))
	rd.BackdropOverride = nil
	rd.Backdrop = DialogBackdropNone
	rd.SetRadiusModeOverride(nil)
	rd.Draw(clean)
	assertNoBorder(t, clean, rCard, theme.Color(ColorBorder))
}

func TestToastRendering(t *testing.T) {
	theme := DefaultTheme()
	toast := NewToast(theme, "SAVED", ToastSuccess)
	if !toast.Active || toast.Progress != 1 || toast.DurationMs != toastDefaultDurationMs ||
		toast.TimerProgress != 0 || toast.RemainingFraction() != 1 {
		t.Fatalf("new toast defaults wrong: %+v", toast)
	}
	w, h := toast.PreferredSize()
	shapeH := maxInt(toastMinHeight, RoleControl.LineHeight()+toastPaddingV*2)
	if w != toastPreferredWidth+ControlChrome*2 || h != shapeH+ControlChrome*2 {
		t.Fatalf("toast preferred size wrong: %dx%d", w, h)
	}
	longText := NewToast(theme, "THIS IS A MUCH LONGER TOAST MESSAGE THAT EXCEEDS THE PREFERRED WIDTH", ToastInfo)
	lw, _ := longText.PreferredSize()
	textW, _ := MeasureText(longText.Text, RoleControl.Size())
	wantLongW := toastDotSize + toastContentGap + textW + toastPaddingH*2 + ControlChrome*2
	if lw != wantLongW {
		t.Fatalf("long toast width = %d, want %d", lw, wantLongW)
	}

	cases := []struct {
		name     string
		tone     ToastTone
		text     string
		wantFill color.NRGBA
		wantText color.NRGBA
		wantDot  color.NRGBA
	}{
		{"info", ToastInfo, "INFO", theme.Color(ColorSurface), theme.Color(ColorText), theme.Color(ColorAccent)},
		{"success", ToastSuccess, "SAVED", theme.Color(ColorSuccessSoft), theme.Color(ColorSuccess), theme.Color(ColorSuccess)},
		{"warning", ToastWarning, "CHECK", theme.Color(ColorWarningSoft), theme.Color(ColorWarning), theme.Color(ColorWarning)},
		{"danger", ToastDanger, "FAILED", theme.Color(ColorDangerSoft), theme.Color(ColorDanger), theme.Color(ColorDanger)},
	}
	for _, tc := range cases {
		tt := NewToast(theme, tc.text, tc.tone)
		tw, th := tt.PreferredSize()
		tt.Rect = Rect{0, 0, tw, th}
		img := newImage(tw, th)
		tt.Draw(img)
		if countNearOpaque(img, tc.wantFill, 30) <= 100 {
			t.Fatalf("%s toast fill wrong", tc.name)
		}
		if countNearOpaque(img, tc.wantText, 45) <= 2 {
			t.Fatalf("%s toast text colour wrong", tc.name)
		}
		if countNearOpaque(img, tc.wantDot, 45) <= 2 {
			t.Fatalf("%s toast dot colour wrong", tc.name)
		}
		assertNoBorder(t, img, (Rect{0, 0, tw, th}).Inset(ControlChrome), theme.Color(ColorBorder))
	}

	// Transition progress and active/leaving state.
	tt := NewToast(theme, "SAVED", ToastSuccess)
	tw, th := tt.PreferredSize()
	tt.Rect = Rect{0, 0, tw, th}
	fullImg := newImage(tw, th)
	tt.Draw(fullImg)
	tt.SetProgress(0.5)
	halfImg := newImage(tw, th)
	tt.Draw(halfImg)
	if diffPixels(fullImg, halfImg) <= 100 {
		t.Fatalf("toast progress must change render")
	}
	if maxAlpha(halfImg) >= maxAlpha(fullImg) {
		t.Fatalf("toast half progress must reduce alpha: %d vs %d", maxAlpha(halfImg), maxAlpha(fullImg))
	}
	tt.SetProgress(2)
	if tt.Progress != 1 {
		t.Fatalf("toast progress clamp high = %v", tt.Progress)
	}
	tt.SetProgress(-1)
	if tt.Progress != 0 {
		t.Fatalf("toast progress clamp low = %v", tt.Progress)
	}
	zeroImg := newImage(tw, th)
	tt.Draw(zeroImg)
	if maxAlpha(zeroImg) != 0 {
		t.Fatalf("zero progress toast must paint nothing")
	}
	tt.Show()
	tt.BeginDismiss()
	if !tt.Leaving || !tt.Active {
		t.Fatalf("BeginDismiss must mark leaving while active")
	}
	leavingImg := newImage(tw, th)
	tt.Draw(leavingImg)
	if maxAlpha(leavingImg) == 0 {
		t.Fatalf("leaving toast with progress must still paint")
	}
	tt.Dismiss()
	if tt.Active || tt.Leaving || tt.Progress != 0 {
		t.Fatalf("Dismiss must clear active state: %+v", tt)
	}
	dismissed := newImage(tw, th)
	tt.Draw(dismissed)
	if maxAlpha(dismissed) != 0 {
		t.Fatalf("inactive toast must paint nothing")
	}

	// Timer progress state fields.
	tt.Show()
	tt.SetDuration(-5)
	if tt.DurationMs != 0 {
		t.Fatalf("negative duration must clamp to 0, got %d", tt.DurationMs)
	}
	tt.SetDuration(3000)
	if tt.DurationMs != 3000 {
		t.Fatalf("duration set failed: %d", tt.DurationMs)
	}
	tt.SetTimerProgress(0.25)
	if tt.TimerProgress != 0.25 || math.Abs(tt.RemainingFraction()-0.75) > 1e-9 {
		t.Fatalf("timer progress wrong: %v remaining=%v", tt.TimerProgress, tt.RemainingFraction())
	}
	tt.SetTimerProgress(2)
	if tt.TimerProgress != 1 || tt.RemainingFraction() != 0 {
		t.Fatalf("timer progress clamp high wrong")
	}
	tt.SetTimerProgress(-1)
	if tt.TimerProgress != 0 || tt.RemainingFraction() != 1 {
		t.Fatalf("timer progress clamp low wrong")
	}

	// Local surface override on translucent hosts.
	ultraTheme := DefaultTheme().WithBackdropBlurAvailable(true).WithSurfaceMode(SurfaceUltra)
	ut := NewToast(ultraTheme, "SAVED", ToastSuccess)
	uw, uh := ut.PreferredSize()
	ut.Rect = Rect{0, 0, uw, uh}
	uShape := (Rect{0, 0, uw, uh}).Inset(ControlChrome)
	ultraImg := newImage(uw, uh)
	ut.Draw(ultraImg)
	sx, sy := uShape.X+uShape.W/2, uShape.Y+5
	ultraAlpha := ultraImg.NRGBAAt(sx, sy).A
	solid := SurfaceSolid
	ut.SetSurfaceModeOverride(&solid)
	solidImg := newImage(uw, uh)
	ut.Draw(solidImg)
	solidAlpha := solidImg.NRGBAAt(sx, sy).A
	if solidAlpha != 255 || ultraAlpha >= solidAlpha || ultraAlpha == 0 {
		t.Fatalf("toast local surface override wrong: ultra=%d solid=%d", ultraAlpha, solidAlpha)
	}

	// Floating layer keeps its surface regardless of ContainerMode.
	renderToast := func(th *Theme) *image.NRGBA {
		tt2 := NewToast(th, "SAVED", ToastSuccess)
		tw2, th2 := tt2.PreferredSize()
		tt2.Rect = Rect{0, 0, tw2, th2}
		im := newImage(tw2, th2)
		tt2.Draw(im)
		return im
	}
	if diffPixels(renderToast(theme), renderToast(theme.WithContainerMode(ContainerOn))) != 0 {
		t.Fatalf("toast must ignore container mode")
	}
}

// ---------- rendering helpers ----------

func renderCardWithMode(base *Theme, mode SurfaceMode) *image.NRGBA {
	card := NewGlassCard(base)
	card.SetSurfaceModeOverride(&mode)
	card.Rect = Rect{0, 0, 320, 220}
	img := newImage(320, 220)
	card.Draw(img)
	return img
}

func alphaButtonPixel(base *Theme, mode SurfaceMode) int {
	b := NewButton(base, "Action", ButtonPrimary)
	b.SetSurfaceModeOverride(&mode)
	w, h := b.PreferredSize()
	b.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	b.Draw(img)
	return int(img.NRGBAAt(ControlChrome+w/5, ControlChrome+8).A)
}

func newImage(w, h int) *image.NRGBA {
	return image.NewNRGBA(image.Rect(0, 0, w, h))
}

func alphaOf(img *image.NRGBA, x, y int) int {
	return int(img.NRGBAAt(x, y).A)
}

func near(a, b color.NRGBA, tol int) bool {
	diff := func(x, y uint8) int {
		d := int(x) - int(y)
		if d < 0 {
			d = -d
		}
		return d
	}
	return diff(a.R, b.R) <= tol && diff(a.G, b.G) <= tol && diff(a.B, b.B) <= tol
}

func countNearOpaque(img *image.NRGBA, want color.NRGBA, tol int) int {
	count := 0
	b := img.Bounds()
	for y := b.Min.Y; y < b.Max.Y; y++ {
		for x := b.Min.X; x < b.Max.X; x++ {
			c := img.NRGBAAt(x, y)
			if c.A >= 200 && near(c, want, tol) {
				count++
			}
		}
	}
	return count
}

func countNear(img *image.NRGBA, want color.NRGBA, tol, minAlpha int) int {
	count := 0
	b := img.Bounds()
	for y := b.Min.Y; y < b.Max.Y; y++ {
		for x := b.Min.X; x < b.Max.X; x++ {
			c := img.NRGBAAt(x, y)
			if int(c.A) >= minAlpha && near(c, want, tol) {
				count++
			}
		}
	}
	return count
}

func maxAlpha(img *image.NRGBA) int {
	max := 0
	b := img.Bounds()
	for y := b.Min.Y; y < b.Max.Y; y++ {
		for x := b.Min.X; x < b.Max.X; x++ {
			if a := int(img.NRGBAAt(x, y).A); a > max {
				max = a
			}
		}
	}
	return max
}

func diffPixels(a, b *image.NRGBA) int {
	if a.Bounds() != b.Bounds() {
		return -1
	}
	diff := 0
	bounds := a.Bounds()
	for y := bounds.Min.Y; y < bounds.Max.Y; y++ {
		for x := bounds.Min.X; x < bounds.Max.X; x++ {
			ca, cb := a.NRGBAAt(x, y), b.NRGBAAt(x, y)
			d := func(p, q uint8) int {
				if p > q {
					return int(p - q)
				}
				return int(q - p)
			}
			if d(ca.R, cb.R) > 2 || d(ca.G, cb.G) > 2 || d(ca.B, cb.B) > 2 || d(ca.A, cb.A) > 2 {
				diff++
			}
		}
	}
	return diff
}

func nonEmpty(img *image.NRGBA) bool {
	return maxAlpha(img) > 0
}

func assertNoBorder(t *testing.T, img *image.NRGBA, shape Rect, border color.NRGBA) {
	t.Helper()
	points := [][2]int{
		{shape.X + shape.W/2, shape.Y + 2},
		{shape.X + shape.W/2, shape.Y + shape.H - 3},
		{shape.X + 2, shape.Y + shape.H/2},
		{shape.X + shape.W - 3, shape.Y + shape.H/2},
	}
	for _, p := range points {
		if p[0] < 0 || p[1] < 0 || p[0] >= img.Bounds().Dx() || p[1] >= img.Bounds().Dy() {
			continue
		}
		c := img.NRGBAAt(p[0], p[1])
		if c.A >= 200 && near(c, border, 12) {
			t.Fatalf("unexpected solid border colour at (%d,%d): %+v", p[0], p[1], c)
		}
	}
}
