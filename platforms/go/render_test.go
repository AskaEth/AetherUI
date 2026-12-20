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
	theme := DefaultTheme()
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
	translucent := DefaultTheme().WithBackdropBlurAvailable(true)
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
	dark := NewGlassCard(DarkTheme())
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
		c := NewGlassCard(DefaultTheme().WithRadiusMode(mode))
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
	theme := DefaultTheme()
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
