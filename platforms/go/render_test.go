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
