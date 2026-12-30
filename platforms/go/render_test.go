// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"image"
	"image/color"
	"math"
	"strings"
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
	if countNear(fi, theme.Color(ColorPrimary), 45, 64) <= 10 {
		t.Fatalf("focus ring must draw primary outline")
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
	if countNear(fi, theme.Color(ColorPrimary), 45, 64) <= 5 {
		t.Fatalf("switch focus ring must draw primary")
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
	if countNear(focus, theme.Color(ColorPrimary), 45, 64) <= 5 {
		t.Fatalf("checkbox focus ring must use primary")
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
	if countNear(focus, theme.Color(ColorPrimary), 45, 64) <= 5 {
		t.Fatalf("radio focus ring must draw primary")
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
	if countNear(focus, theme.Color(ColorPrimary), 45, 64) <= 5 {
		t.Fatalf("slider focus ring must draw primary")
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
	if countNear(focus, theme.Color(ColorPrimary), 45, 64) <= 5 {
		t.Fatalf("tabs focus ring must draw primary")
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

func TestOrientationControls(t *testing.T) {
	theme := DefaultTheme().WithContainerMode(ContainerOn)
	if OrientationHorizontal.Key() != "horizontal" || OrientationVertical.Key() != "vertical" {
		t.Fatalf("orientation keys wrong")
	}
	if OrientationFromKey("vertical") != OrientationVertical || OrientationFromKey(" HORIZONTAL ") != OrientationHorizontal || OrientationFromKey("bogus") != OrientationHorizontal {
		t.Fatalf("OrientationFromKey fallback wrong")
	}

	// Vertical tabs: column geometry, hit testing, keyboard and narrow clamping.
	horizontal := NewTabs(theme)
	horizontal.AddTab("OVERVIEW")
	horizontal.AddTab("RECORDS")
	horizontal.AddTab("SETTINGS")
	_, horizontalH := horizontal.PreferredSize()

	vertical := NewTabs(theme)
	if vertical.Orientation != OrientationHorizontal {
		t.Fatalf("tabs default orientation must be horizontal")
	}
	vertical.AddTab("OVERVIEW")
	vertical.AddTab("RECORDS")
	vertical.AddTab("SETTINGS")
	vertical.SetOrientation(OrientationVertical)
	if vertical.Orientation != OrientationVertical || vertical.Orientation.Key() != "vertical" {
		t.Fatalf("SetOrientation vertical failed")
	}
	w, h := vertical.PreferredSize()
	if h <= horizontalH {
		t.Fatalf("vertical tabs height %d must exceed horizontal %d", h, horizontalH)
	}
	vertical.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	vertical.Draw(img)
	if countNearOpaque(img, theme.Color(ColorPrimary), 60) <= 3 {
		t.Fatalf("vertical selected tab must draw primary underline")
	}

	widths, listWidth, listHeight := vertical.layoutGeometry(w)
	if listWidth <= 0 || listHeight != h-ControlChrome*2 {
		t.Fatalf("vertical list geometry wrong: listWidth=%d listHeight=%d", listWidth, listHeight)
	}
	for i := range widths {
		rect := vertical.tabRect(i, widths)
		if rect.X != ControlChrome+tabsPadding {
			t.Fatalf("vertical tab %d x = %d, want column x", i, rect.X)
		}
		if i > 0 && rect.Y <= vertical.tabRect(i-1, widths).Y {
			t.Fatalf("vertical tab %d must stack below previous", i)
		}
		if idx := vertical.TabIndexAt(rect.X+rect.W/2, rect.Y+rect.H/2); idx != i {
			t.Fatalf("vertical TabIndexAt(%d) = %d, want %d", i, idx, i)
		}
	}
	if idx := vertical.TabIndexAt(-1, 5); idx != -1 {
		t.Fatalf("vertical TabIndexAt outside = %d", idx)
	}
	if idx := vertical.TabIndexAt(ControlChrome+1, ControlChrome+1); idx != -1 {
		t.Fatalf("vertical TabIndexAt padding = %d", idx)
	}

	if !vertical.HandleKey("ArrowDown") || vertical.SelectedIndex != 1 {
		t.Fatalf("vertical ArrowDown selection = %d", vertical.SelectedIndex)
	}
	if !vertical.HandleKey("ArrowUp") || vertical.SelectedIndex != 0 {
		t.Fatalf("vertical ArrowUp selection = %d", vertical.SelectedIndex)
	}
	if !vertical.HandleKey("ArrowUp") || vertical.SelectedIndex != 2 {
		t.Fatalf("vertical ArrowUp wrap = %d", vertical.SelectedIndex)
	}
	if !vertical.HandleKey("Home") || vertical.SelectedIndex != 0 {
		t.Fatalf("vertical Home = %d", vertical.SelectedIndex)
	}
	if !vertical.HandleKey("End") || vertical.SelectedIndex != 2 {
		t.Fatalf("vertical End = %d", vertical.SelectedIndex)
	}
	if vertical.HandleKey("ArrowRight") || vertical.HandleKey("ArrowLeft") {
		t.Fatalf("vertical tabs must ignore horizontal arrows")
	}
	if !horizontal.HandleKey("ArrowRight") || horizontal.SelectedIndex != 1 {
		t.Fatalf("horizontal ArrowRight = %d", horizontal.SelectedIndex)
	}
	if horizontal.HandleKey("ArrowDown") {
		t.Fatalf("horizontal tabs must ignore vertical arrows")
	}

	vertical.Disabled = true
	vertical.SetSelectedIndex(0)
	if vertical.HandleKey("ArrowDown") || vertical.SelectedIndex != 0 {
		t.Fatalf("disabled vertical tabs must ignore keys")
	}
	vertical.Disabled = false

	// Narrow width clamps the tab column and keeps hit tests/drawing in bounds.
	narrow := NewTabs(theme)
	narrow.SetOrientationKey("vertical")
	narrow.AddTab("A VERY LONG TAB LABEL")
	narrow.AddTab("ANOTHER LONG LABEL")
	narrow.Rect = Rect{0, 0, 64, 140}
	narrowW, _ := narrow.PreferredSize()
	_ = narrowW
	nw, nlistW, _ := narrow.layoutGeometry(64)
	if nlistW > 64-ControlChrome*2 || nlistW <= 0 {
		t.Fatalf("narrow vertical list width = %d", nlistW)
	}
	first := narrow.tabRect(0, nw)
	if first.W > nlistW-tabsPadding*2 {
		t.Fatalf("narrow vertical tab width = %d exceeds inner %d", first.W, nlistW-tabsPadding*2)
	}
	narrowImg := newImage(64, 140)
	narrow.Draw(narrowImg)
	if maxAlpha(narrowImg) == 0 {
		t.Fatalf("narrow vertical tabs must render")
	}
	if idx := narrow.TabIndexAt(63, 139); idx >= 0 && idx > 1 {
		t.Fatalf("narrow hit test returned invalid index %d", idx)
	}

	// Radio group vertical stack.
	group := NewRadioGroup()
	r0 := NewRadio(theme, "5 MIN", true)
	r1 := NewRadio(theme, "10 MIN", false)
	r2 := NewRadio(theme, "15 MIN", false)
	group.Add(r0)
	group.Add(r1)
	group.Add(r2)
	if group.Orientation != OrientationHorizontal || group.Gap != 8 {
		t.Fatalf("radio group defaults wrong")
	}
	group.SetOrientationKey("vertical")
	gw, gh := group.PreferredSize()
	group.Layout(Rect{0, 0, gw, gh})
	if r0.Rect.X != 0 || r1.Rect.X != 0 || r2.Rect.X != 0 {
		t.Fatalf("vertical radio group must align left")
	}
	if r1.Rect.Y != r0.Rect.Y+r0.Rect.H+group.Gap || r2.Rect.Y != r1.Rect.Y+r1.Rect.H+group.Gap {
		t.Fatalf("vertical radio group gap wrong: %+v %+v %+v", r0.Rect, r1.Rect, r2.Rect)
	}
	group.Layout(Rect{0, 0, 50, gh})
	if r0.Rect.W > 50 || r1.Rect.W > 50 || r2.Rect.W > 50 {
		t.Fatalf("narrow radio group must clamp radio widths")
	}
	group.Layout(Rect{0, 0, gw, gh})
	groupImg := newImage(gw, gh)
	for _, radio := range group.Radios {
		radio.Draw(groupImg)
	}
	if maxAlpha(groupImg) == 0 {
		t.Fatalf("vertical radio group must render radios")
	}

	// Field group vertical stack for checkbox/radio/switch.
	fields := NewFieldGroup(theme)
	check := NewCheckbox(theme, "REMEMBER", true)
	radio := NewRadio(theme, "ONCE", false)
	sw := NewSwitch(theme, true)
	if fields.Add(check) != 0 || fields.Add(radio) != 1 || fields.Add(sw) != 2 {
		t.Fatalf("field group Add indices wrong")
	}
	if fields.Orientation != OrientationHorizontal || fields.Gap != 8 {
		t.Fatalf("field group defaults wrong")
	}
	fhW, fhH := fields.PreferredSize()
	fields.SetOrientation(OrientationVertical)
	fvW, fvH := fields.PreferredSize()
	if fvH <= fhH || fvW > fhW {
		t.Fatalf("vertical field group size wrong: %dx%d vs %dx%d", fvW, fvH, fhW, fhH)
	}
	fields.Rect = Rect{0, 0, fvW, fvH}
	fields.Layout()
	if check.Rect.X != 0 || radio.Rect.X != 0 || sw.Rect.X != 0 {
		t.Fatalf("vertical field group must align left")
	}
	if radio.Rect.Y != check.Rect.Y+check.Rect.H+fields.Gap || sw.Rect.Y != radio.Rect.Y+radio.Rect.H+fields.Gap {
		t.Fatalf("vertical field group gap wrong: %+v %+v %+v", check.Rect, radio.Rect, sw.Rect)
	}
	fields.Rect = Rect{0, 0, 48, fvH}
	fields.Layout()
	if check.Rect.W > 48 || radio.Rect.W > 48 || sw.Rect.W > 48 {
		t.Fatalf("narrow field group must clamp widths")
	}
	fields.Rect = Rect{0, 0, fvW, fvH}
	fields.Layout()
	fieldImg := newImage(fvW, fvH)
	fields.Draw(fieldImg)
	if maxAlpha(fieldImg) == 0 {
		t.Fatalf("vertical field group must render fields")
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
		{"topbar", &NewTopbar(theme).Component},
		{"bottombar", &NewBottombar(theme).Component},
		{"sidebar", &NewSidebar(theme).Component},
		{"menu", &NewMenu(theme).Component},
		{"table", &NewTable(theme).Component},
		{"emptyState", &NewEmptyState(theme, "T", "D").Component},
		{"stat", &NewStat(theme, "L", "V").Component},
		{"summary", &NewSummary(theme, "T").Component},
		{"pathEditor", &NewPathListEditor(theme).Component},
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
	if countNear(focusImg, theme.Color(ColorPrimary), 45, 64) <= 5 {
		t.Fatalf("text field focus ring must draw primary")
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
	if countNear(focusImg, theme.Color(ColorPrimary), 45, 64) <= 5 {
		t.Fatalf("text area focus ring must draw primary")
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
	if countNear(focusImg, theme.Color(ColorPrimary), 45, 64) <= 5 {
		t.Fatalf("select focus ring must draw primary")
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
	if countNear(focusImg, theme.Color(ColorPrimary), 45, 64) <= 5 {
		t.Fatalf("dialog focus ring must draw primary")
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

func shellLabelWidth(label string) int {
	w, _ := MeasureText(label, RoleControl.Size())
	return maxInt(shellChildMinWidth, w+shellChildPadding*2)
}

func TestLayoutShellRendering(t *testing.T) {
	theme := DefaultTheme()
	top := NewTopbar(theme)
	if top.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("topbar container default must be ContainerOff")
	}
	i0 := top.AddChild("AETHER", 0, 0)
	i1 := top.AddChild("DOCS", 0, 0)
	i2 := top.AddChild("SETTINGS", 0, 0)
	if i0 != 0 || i1 != 1 || i2 != 2 || top.ChildCount() != 3 {
		t.Fatalf("topbar AddChild bookkeeping wrong: %d %d %d %d", i0, i1, i2, top.ChildCount())
	}
	labelW := []int{shellLabelWidth("AETHER"), shellLabelWidth("DOCS"), shellLabelWidth("SETTINGS")}
	contentW := labelW[0] + labelW[1] + labelW[2] + top.Gap*2
	pw, ph := top.PreferredSize()
	wantSurfaceH := maxInt(top.MinHeight, theme.Density.ControlHeight()+top.PaddingBlock*2)
	if pw != contentW+top.PaddingInline*2+CardChrome*2 ||
		ph != wantSurfaceH+CardChrome*2 {
		t.Fatalf("topbar preferred size = %dx%d, want %dx%d", pw, ph,
			contentW+top.PaddingInline*2+CardChrome*2, wantSurfaceH+CardChrome*2)
	}
	top.Rect = Rect{0, 0, pw, ph}
	bounds := top.ChildBounds()
	surface := (Rect{0, 0, pw, ph}).Inset(CardChrome)
	startX := surface.X + top.PaddingInline
	rowY := surface.Y + top.PaddingBlock
	if bounds[0].X != startX || bounds[0].Y != rowY || bounds[0].W != labelW[0] ||
		bounds[0].H != theme.Density.ControlHeight() {
		t.Fatalf("topbar first child bounds wrong: %+v", bounds[0])
	}
	if bounds[1].X != bounds[0].X+bounds[0].W+top.Gap ||
		bounds[2].X != bounds[1].X+bounds[1].W+top.Gap {
		t.Fatalf("topbar child gap layout wrong: %+v", bounds)
	}
	if top.Children[0].Rect != bounds[0] {
		t.Fatalf("ChildBounds must update LayoutChild.Rect: %+v vs %+v", top.Children[0].Rect, bounds[0])
	}
	if top.ChildBoundsAt(1) != bounds[1] || top.ChildBoundsAt(9) != (Rect{}) ||
		top.ChildBoundsAt(-1) != (Rect{}) {
		t.Fatalf("ChildBoundsAt wrong: %+v", top.ChildBoundsAt(1))
	}

	// Wrapping rows center each row horizontally.
	top.Rect = Rect{0, 0, 300, 148}
	wrapped := top.ChildBounds()
	wShape := (Rect{0, 0, 300, 148}).Inset(CardChrome)
	availW := wShape.W - top.PaddingInline*2
	row1W := labelW[0] + labelW[1] + top.Gap
	row2W := labelW[2]
	if wrapped[0].Y == wrapped[2].Y {
		t.Fatalf("narrow topbar must wrap children into multiple rows: %+v", wrapped)
	}
	if wrapped[0].X != wShape.X+top.PaddingInline+(availW-row1W)/2 {
		t.Fatalf("wrapped row1 must be centered: x=%d want %d", wrapped[0].X,
			wShape.X+top.PaddingInline+(availW-row1W)/2)
	}
	if wrapped[2].X != wShape.X+top.PaddingInline+(availW-row2W)/2 {
		t.Fatalf("wrapped row2 must be centered: x=%d want %d", wrapped[2].X,
			wShape.X+top.PaddingInline+(availW-row2W)/2)
	}

	// Bottombar shares horizontal centered behavior and defaults.
	bottom := NewBottombar(theme)
	bottom.AddChild("READY", 0, 0)
	bottom.AddChild("V0.1.0", 72, 28)
	bw, bh := bottom.PreferredSize()
	bottom.Rect = Rect{0, 0, bw, bh}
	bb := bottom.ChildBounds()
	if bb[1].W != 72 || bb[1].H != 28 {
		t.Fatalf("bottombar custom child size wrong: %+v", bb[1])
	}
	if bb[0].X < CardChrome || bb[1].X <= bb[0].X || bb[1].Y+bh <= 0 {
		t.Fatalf("bottombar child order wrong: %+v", bb)
	}

	// Sidebar stacks children vertically and stretches them to content width.
	side := NewSidebar(theme)
	side.AddChild("OVERVIEW", 0, 0)
	side.AddChild("PROJECTS", 0, 0)
	sw, sh := side.PreferredSize()
	sContentH := theme.Density.ControlHeight()*2 + side.Gap
	if sw != side.SidebarWidth+CardChrome*2 ||
		sh != sContentH+side.PaddingBlock*2+CardChrome*2 {
		t.Fatalf("sidebar preferred size = %dx%d, want %dx%d", sw, sh,
			side.SidebarWidth+CardChrome*2,
			sContentH+side.PaddingBlock*2+CardChrome*2)
	}
	side.Rect = Rect{0, 0, sw, sh}
	sb := side.ChildBounds()
	sShape := (Rect{0, 0, sw, sh}).Inset(CardChrome)
	sContentW := sShape.W - side.PaddingInline*2
	if sb[0].X != sShape.X+side.PaddingInline || sb[0].W != sContentW ||
		sb[1].Y != sb[0].Y+sb[0].H+side.Gap || sb[1].W != sContentW {
		t.Fatalf("sidebar stacking/stretch wrong: %+v", sb)
	}
	// Custom gap, padding, min height and sidebar width drive size calculation.
	side.SetGap(4)
	side.SetPadding(8, 10)
	side.SetMinHeight(160)
	side.SetSidebarWidth(320)
	side.SidebarWidth = 320
	sw2, sh2 := side.PreferredSize()
	if sw2 != 320+CardChrome*2 || sh2 != 160+CardChrome*2 {
		t.Fatalf("custom sidebar sizing wrong: %dx%d", sw2, sh2)
	}
	top.SetGap(-5)
	top.SetPadding(-1, -2)
	top.SetMinHeight(-4)
	if top.Gap != 0 || top.PaddingBlock != 0 || top.PaddingInline != 0 || top.MinHeight != 0 {
		t.Fatalf("negative shell metrics must clamp to zero")
	}
	top.SetGap(12)
	top.SetPadding(12, 16)
	top.SetMinHeight(56)

	// Rendering: ContainerOn paints directional glass surface, no solid border/inner shadow.
	onTheme := theme.WithContainerMode(ContainerOn)
	pixelTop := NewTopbar(onTheme)
	pixelTop.AddChild("", 40, 20)
	pixelTop.Rect = Rect{0, 0, 320, 140}
	img := newImage(320, 140)
	pixelTop.Draw(img)
	pShape := (Rect{0, 0, 320, 140}).Inset(CardChrome)
	center := img.NRGBAAt(pShape.X+pShape.W/2, pShape.Y+pShape.H/2)
	if center.A != 255 || !near(center, theme.Color(ColorSurface), 35) {
		t.Fatalf("container-on shell surface wrong: %+v", center)
	}
	shadowBR := int(img.NRGBAAt(pShape.X+pShape.W-4, pShape.Y+pShape.H+5).A)
	shadowTL := int(img.NRGBAAt(pShape.X-6, pShape.Y-6).A)
	if shadowBR <= 0 || shadowBR <= shadowTL {
		t.Fatalf("shell shadow must be outward directional: br=%d tl=%d", shadowBR, shadowTL)
	}
	assertNoBorder(t, img, pShape, theme.Color(ColorBorder))

	// ContainerOff removes shell surface but keeps child layout and child text.
	offTop := NewTopbar(theme)
	offTop.AddChild("AETHER", 0, 0)
	offTop.Rect = Rect{0, 0, 320, 140}
	offImg := newImage(320, 140)
	offTop.Draw(offImg)
	if a := offImg.NRGBAAt(pShape.X+pShape.W/2, pShape.Y+4).A; a != 0 {
		t.Fatalf("container-off shell must not paint background, alpha=%d", a)
	}
	if countNear(offImg, theme.Color(ColorText), 40, 64) <= 5 {
		t.Fatalf("container-off shell must keep child labels")
	}
	emptyOff := NewTopbar(theme)
	emptyOff.AddChild("", 40, 20)
	emptyOff.Rect = Rect{0, 0, 320, 140}
	emptyOffImg := newImage(320, 140)
	emptyOff.Draw(emptyOffImg)
	if diffPixels(offImg, emptyOffImg) <= 20 {
		t.Fatalf("container-off shell child text must be painted")
	}
	// Local container override on/off and theme inheritance keep layout identical.
	before := offTop.ChildBounds()
	onMode := ContainerOn
	offTop.SetContainerModeOverride(&onMode)
	onLocal := newImage(320, 140)
	offTop.Draw(onLocal)
	if a := onLocal.NRGBAAt(pShape.X+pShape.W/2, pShape.Y+4).A; a == 0 {
		t.Fatalf("local container on override must paint shell surface")
	}
	if after := offTop.ChildBounds(); after[0] != before[0] {
		t.Fatalf("container mode must keep child bounds: %+v vs %+v", after[0], before[0])
	}
	offTop.SetContainerModeOverride(nil)
	if offTop.ChildBounds()[0] != before[0] || offTop.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("clearing container override must restore theme off and keep layout")
	}

	// Radius override squares corners; tint changes wash; local surface/transparency overrides win.
	none := RadiusModeNone
	pixelTop.SetRadiusModeOverride(&none)
	square := newImage(320, 140)
	pixelTop.Draw(square)
	if int(square.NRGBAAt(pShape.X+2, pShape.Y+2).A) <= int(img.NRGBAAt(pShape.X+2, pShape.Y+2).A) {
		t.Fatalf("radius none must fill shell corners more than default")
	}
	pixelTop.SetRadiusModeOverride(nil)

	tintA := NewTopbar(onTheme)
	tintA.AddChild("", 40, 20)
	tintA.Rect = Rect{0, 0, 320, 140}
	tintB := NewTopbar(onTheme)
	tintB.AddChild("", 40, 20)
	tintB.Rect = tintA.Rect
	tintB.SetTint(ColorIris)
	ia, ib := newImage(320, 140), newImage(320, 140)
	tintA.Draw(ia)
	tintB.Draw(ib)
	if diffPixels(ia, ib) <= 50 {
		t.Fatalf("shell tint must change rendered wash, diff=%d", diffPixels(ia, ib))
	}

	translucent := DefaultTheme().WithBackdropBlurAvailable(true).WithSurfaceMode(SurfaceUltra).WithContainerMode(ContainerOn)
	glassy := NewTopbar(translucent)
	glassy.AddChild("", 40, 20)
	glassy.Rect = Rect{0, 0, 320, 140}
	glassImg := newImage(320, 140)
	glassy.Draw(glassImg)
	glassSample := glassImg.NRGBAAt(pShape.X+pShape.W-12, pShape.Y+pShape.H-20)
	solid := SurfaceSolid
	glassy.SetSurfaceModeOverride(&solid)
	solidImg := newImage(320, 140)
	glassy.Draw(solidImg)
	solidSample := solidImg.NRGBAAt(pShape.X+pShape.W-12, pShape.Y+pShape.H-20)
	if glassSample.A >= 255 || solidSample.A != 255 {
		t.Fatalf("shell local surface override wrong: ultra=%d solid=%d", glassSample.A, solidSample.A)
	}
	reduced := TransparencyReduced
	glassy.SetSurfaceModeOverride(nil)
	glassy.SetTransparencyOverride(&reduced)
	reducedImg := newImage(320, 140)
	glassy.Draw(reducedImg)
	if a := reducedImg.NRGBAAt(pShape.X+pShape.W/2, pShape.Y+pShape.H/2).A; a != 255 {
		t.Fatalf("shell reduced transparency must be opaque, alpha=%d", a)
	}

	// Offset shell paints only inside its Rect.
	offset := NewTopbar(onTheme)
	offset.AddChild("", 40, 20)
	offset.Rect = Rect{32, 24, 200, 100}
	canvas := newImage(300, 180)
	offset.Draw(canvas)
	if canvas.NRGBAAt(2, 2).A != 0 || canvas.NRGBAAt(32+CardChrome+20, 24+CardChrome+20).A == 0 {
		t.Fatalf("offset shell must paint only at Rect")
	}
}

func TestBottombarSidebarPixels(t *testing.T) {
	onTheme := DefaultTheme().WithContainerMode(ContainerOn)
	cases := []struct {
		name  string
		shell *AetherLayoutShell
	}{
		{"bottombar", &NewBottombar(onTheme).AetherLayoutShell},
		{"sidebar", &NewSidebar(onTheme).AetherLayoutShell},
	}
	off := ContainerOff
	for _, tc := range cases {
		shell := tc.shell
		shell.AddChild("ITEM", 0, 0)
		w, h := shell.PreferredSize()
		shell.Rect = Rect{0, 0, w, h}
		shape := (Rect{0, 0, w, h}).Inset(CardChrome)
		img := newImage(w, h)
		shell.Draw(img)
		if countNearOpaque(img, onTheme.Color(ColorSurface), 35) <= 50 {
			t.Fatalf("%s container-on surface missing", tc.name)
		}
		shadowBR := int(img.NRGBAAt(shape.X+shape.W-4, shape.Y+shape.H+5).A)
		shadowTL := int(img.NRGBAAt(shape.X-6, shape.Y-6).A)
		if shadowBR <= 0 || shadowBR <= shadowTL {
			t.Fatalf("%s shadow must be directional: br=%d tl=%d", tc.name, shadowBR, shadowTL)
		}
		assertNoBorder(t, img, shape, onTheme.Color(ColorBorder))

		shell.SetContainerModeOverride(&off)
		offImg := newImage(w, h)
		shell.Draw(offImg)
		if a := offImg.NRGBAAt(shape.X+2, shape.Y+shape.H/2).A; a != 0 {
			t.Fatalf("%s container-off must omit shell surface, alpha=%d", tc.name, a)
		}
		if countNear(offImg, onTheme.Color(ColorText), 40, 64) <= 5 {
			t.Fatalf("%s container-off must keep child text", tc.name)
		}
	}
}

func TestMenuRendering(t *testing.T) {
	theme := DefaultTheme() // ContainerOff is the default; menu must keep its own surface.
	menu := NewMenu(theme)
	if menu.ItemCount() != 0 || menu.SelectedIndex != -1 || menu.HoverIndex != -1 ||
		menu.FocusIndex != -1 || !menu.Open || menu.OpenProgress != 1 {
		t.Fatalf("new menu initial state wrong: %+v", menu)
	}
	menu.AddItem("COPY LINK")
	menu.AddDisabledItem("ARCHIVE")
	menu.AddItem("EXPORT")
	menu.AddItem("DELETE")
	if menu.ItemCount() != 4 || menu.ItemLabel(2) != "EXPORT" || !menu.ItemDisabled(1) ||
		menu.ItemDisabled(0) || menu.ItemLabel(-1) != "" {
		t.Fatalf("menu item bookkeeping wrong")
	}
	if menu.Select(1) {
		t.Fatalf("disabled menu item must not be selectable")
	}
	if !menu.Select(2) || menu.SelectedLabel() != "EXPORT" || menu.SelectedIndex != 2 {
		t.Fatalf("menu Select failed")
	}
	menu.ClearSelection()
	if menu.SelectedIndex != -1 || menu.SelectedLabel() != "" {
		t.Fatalf("menu ClearSelection failed")
	}
	menu.SetHoveredIndex(1)
	if menu.HoverIndex != -1 {
		t.Fatalf("disabled item must be rejected for hover")
	}
	menu.SetHoveredIndex(3)
	menu.SetFocusIndex(1)
	if menu.HoverIndex != 3 || menu.FocusIndex != -1 {
		t.Fatalf("menu hover/focus index state wrong")
	}
	menu.FocusFirst()
	if menu.FocusIndex != 0 {
		t.Fatalf("FocusFirst = %d", menu.FocusIndex)
	}
	menu.MoveFocus(1)
	if menu.FocusIndex != 2 {
		t.Fatalf("MoveFocus must skip disabled item, got %d", menu.FocusIndex)
	}
	menu.MoveFocus(-1)
	if menu.FocusIndex != 0 {
		t.Fatalf("MoveFocus reverse = %d", menu.FocusIndex)
	}
	menu.MoveFocus(-1)
	if menu.FocusIndex != 3 {
		t.Fatalf("MoveFocus wrap = %d", menu.FocusIndex)
	}
	menu.FocusLast()
	if menu.FocusIndex != 3 {
		t.Fatalf("FocusLast = %d", menu.FocusIndex)
	}

	mw, mh := menu.PreferredSize()
	expectedH := 4*menuDefaultRowHeight + menuDefaultPadding*2 + ControlChrome*2
	maxText := 0
	for _, item := range menu.Items {
		if w, _ := MeasureText(item.Label, RoleControl.Size()); w > maxText {
			maxText = w
		}
	}
	expectedW := maxInt(menuDefaultMinWidth,
		maxText+menuDefaultPadding*2+menuItemLeftInset+menuItemRightPadding) + ControlChrome*2
	if mw != expectedW || mh != expectedH {
		t.Fatalf("menu preferred size = %dx%d, want %dx%d", mw, mh, expectedW, expectedH)
	}
	menu.FocusIndex = -1
	menu.HoverIndex = -1
	menu.Rect = Rect{0, 0, mw, mh}
	shape := (Rect{0, 0, mw, mh}).Inset(ControlChrome)

	base := newImage(mw, mh)
	menu.Draw(base)
	if countNearOpaque(base, theme.Color(ColorSurface), 35) <= 100 {
		t.Fatalf("menu must paint its own floating surface")
	}
	assertNoBorder(t, base, shape, theme.Color(ColorBorder))

	// Floating surface is unaffected by ContainerMode.
	onTheme := DefaultTheme().WithContainerMode(ContainerOn)
	floatingOff := NewMenu(theme)
	floatingOff.AddItem("ONE")
	floatingOff.AddItem("TWO")
	floatingOff.Rect = Rect{0, 0, 220, 116}
	floatingOn := NewMenu(onTheme)
	floatingOn.AddItem("ONE")
	floatingOn.AddItem("TWO")
	floatingOn.Rect = floatingOff.Rect
	fOff := newImage(220, 116)
	fOn := newImage(220, 116)
	floatingOff.Draw(fOff)
	floatingOn.Draw(fOn)
	if diffPixels(fOff, fOn) != 0 {
		t.Fatalf("menu surface must ignore ContainerMode, diff=%d", diffPixels(fOff, fOn))
	}

	// Selected row accent bar + primary text, disabled text alpha.
	menu.Select(2)
	selected := newImage(mw, mh)
	menu.Draw(selected)
	rowY := shape.Y + menuDefaultPadding + 2*menuDefaultRowHeight
	barY := rowY + (menuDefaultRowHeight-menuSelectedBarHeight)/2
	barSample := selected.NRGBAAt(shape.X+menuDefaultPadding+menuSelectedBarInset+1,
		barY+menuSelectedBarHeight/2)
	if barSample.A < 200 || !near(barSample, theme.Color(ColorPrimary), 50) {
		t.Fatalf("menu selected row accent bar wrong: %+v", barSample)
	}
	if countNearOpaque(selected, theme.Color(ColorPrimary), 55) <= 5 {
		t.Fatalf("menu selected row must use primary bar/text")
	}
	disabledText := Mix(theme.Color(ColorSurface), theme.Color(ColorMuted), menuDisabledItemAlpha)
	if countNearOpaque(selected, disabledText, 45) == 0 {
		t.Fatalf("menu disabled item text colour missing")
	}

	// Hover and focus change row rendering; focus ring draws primary.
	menu.HoverIndex = 0
	menu.FocusIndex = -1
	hoverImg := newImage(mw, mh)
	menu.Draw(hoverImg)
	if diffPixels(selected, hoverImg) <= 20 {
		t.Fatalf("menu hover must change rendering")
	}
	menu.HoverIndex = -1
	menu.FocusIndex = 3
	focusText := newImage(mw, mh)
	menu.Draw(focusText)
	if diffPixels(selected, focusText) <= 20 {
		t.Fatalf("menu focus must change rendering")
	}
	if countNear(focusText, theme.Color(ColorAccent), 45, 64) <= 3 {
		t.Fatalf("menu focused item must use accent text")
	}
	menu.ShowFocusRing = true
	focusRing := newImage(mw, mh)
	menu.Draw(focusRing)
	if countNear(focusRing, theme.Color(ColorPrimary), 45, 64) <= countNear(focusText, theme.Color(ColorPrimary), 45, 64) {
		t.Fatalf("menu ShowFocusRing must add primary focus ring")
	}
	menu.ShowFocusRing = false
	menu.FocusIndex = 0
	hit := menu.ItemIndexAt(shape.X+menuDefaultPadding+10,
		shape.Y+menuDefaultPadding+10)
	if hit != 0 {
		t.Fatalf("ItemIndexAt first row = %d, want 0", hit)
	}
	if menu.ItemIndexAt(-4, -4) != -1 {
		t.Fatalf("ItemIndexAt outside must return -1")
	}

	// Open transition and disabled whole-menu.
	menu.SetOpenProgress(0.5)
	half := newImage(mw, mh)
	menu.Draw(half)
	if diffPixels(base, half) <= 20 || maxAlpha(half) >= maxAlpha(base) {
		t.Fatalf("menu open progress must change alpha/offset: half=%d full=%d",
			maxAlpha(half), maxAlpha(base))
	}
	menu.SetOpen(false)
	if menu.Open || menu.OpenProgress != 0 {
		t.Fatalf("SetOpen(false) must clear menu open state")
	}
	closed := newImage(mw, mh)
	menu.Draw(closed)
	if maxAlpha(closed) != 0 {
		t.Fatalf("closed menu must not paint")
	}
	menu.Show()
	if !menu.Open || menu.OpenProgress != 1 {
		t.Fatalf("menu Show must reopen")
	}
	disabledMenu := NewMenu(theme)
	disabledMenu.AddItem("A")
	disabledMenu.Disabled = true
	disabledMenu.ToggleOpen()
	if !disabledMenu.Open || disabledMenu.Select(0) {
		t.Fatalf("disabled menu must ignore ToggleOpen/Select")
	}
	disabledMenu.Rect = Rect{0, 0, 220, 64}
	di := newImage(220, 64)
	disabledMenu.Draw(di)
	if a := maxAlpha(di); a <= 40 || a > 150 {
		t.Fatalf("disabled menu alpha out of range: %d", a)
	}

	// Custom min width, row height and padding drive size; many items cap at max height.
	custom := NewMenu(theme)
	custom.MinWidth = 240
	custom.RowHeight = 40
	custom.Padding = 8
	custom.AddItem("A")
	custom.AddItem("B")
	cw, ch := custom.PreferredSize()
	if cw != 240+ControlChrome*2 || ch != 2*40+8*2+ControlChrome*2 {
		t.Fatalf("custom menu size = %dx%d", cw, ch)
	}
	many := NewMenu(theme)
	for i := 0; i < 20; i++ {
		many.AddItem("ITEM")
	}
	_, manyH := many.PreferredSize()
	if manyH > menuDefaultMaxHeight+ControlChrome*2 {
		t.Fatalf("menu height exceeds max: %d", manyH)
	}
	many.SetFocusIndex(19)
	if many.RowBounds(19) == (Rect{}) || many.RowBounds(0) != (Rect{}) {
		t.Fatalf("menu scroll window must reveal focused item: start=%d", many.visibleStartRow())
	}
	centerRow := many.RowBounds(19)
	if idx := many.ItemIndexAt(centerRow.X+4, centerRow.Y+4); idx != 19 {
		t.Fatalf("scrolled menu ItemIndexAt = %d, want 19", idx)
	}

	// Radius override squares menu corners; local surface override wins over theme.
	none := RadiusModeNone
	rounded := NewMenu(theme)
	rounded.AddItem("A")
	rounded.AddItem("B")
	rw, rh := rounded.PreferredSize()
	rounded.Rect = Rect{0, 0, rw, rh}
	ri := newImage(rw, rh)
	rounded.Draw(ri)
	rounded.SetRadiusModeOverride(&none)
	si := newImage(rw, rh)
	rounded.Draw(si)
	mShape := (Rect{0, 0, rw, rh}).Inset(ControlChrome)
	if int(si.NRGBAAt(mShape.X+1, mShape.Y+1).A) <= int(ri.NRGBAAt(mShape.X+1, mShape.Y+1).A) {
		t.Fatalf("menu radius none must square corners")
	}
	translucent := DefaultTheme().WithBackdropBlurAvailable(true).WithSurfaceMode(SurfaceUltra)
	ms := NewMenu(translucent)
	ms.AddItem("A")
	ms.AddItem("B")
	mw2, mh2 := ms.PreferredSize()
	ms.Rect = Rect{0, 0, mw2, mh2}
	ultraImg := newImage(mw2, mh2)
	ms.Draw(ultraImg)
	msShape := (Rect{0, 0, mw2, mh2}).Inset(ControlChrome)
	sampleX, sampleY := msShape.X+msShape.W-12, msShape.Y+msShape.H-4
	ultraAlpha := ultraImg.NRGBAAt(sampleX, sampleY).A
	solid := SurfaceSolid
	ms.SetSurfaceModeOverride(&solid)
	solidImg := newImage(mw2, mh2)
	ms.Draw(solidImg)
	solidAlpha := solidImg.NRGBAAt(sampleX, sampleY).A
	if solidAlpha != 255 || ultraAlpha >= solidAlpha {
		t.Fatalf("menu local surface override wrong: ultra=%d solid=%d", ultraAlpha, solidAlpha)
	}
}

func TestTableRendering(t *testing.T) {
	theme := DefaultTheme()
	table := NewTable(theme)
	if table.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("table container default must be ContainerOff")
	}
	table.AddColumn("TASK", 160, TableAlignLeft)
	table.AddColumn("TIME", 100, TableAlignRight)
	table.AddColumn("STATE", 0, TableAlignCenter)
	table.AddRow("WRITE DOCS", "45 MIN", "DONE")
	table.AddRow("REVIEW PR", "20 MIN", "OPEN")
	table.AddRowWithDisabled(true, "ARCHIVED", "0 MIN", "SKIP")
	table.AddRow("SHIP", "10 MIN")
	if table.ColumnCount() != 3 || table.RowCount() != 4 || !table.Rows[2].Disabled {
		t.Fatalf("table bookkeeping wrong")
	}
	if table.SelectRow(2) {
		t.Fatalf("disabled row must not be selectable")
	}
	if !table.SelectRow(1) || table.SelectedRow != 1 {
		t.Fatalf("SelectRow failed")
	}
	table.ClearSelectedRow()
	table.SetHoverRow(9)
	if table.HoverRow != -1 {
		t.Fatalf("out-of-range hover must clear to -1")
	}
	table.SetHoverRow(3)
	if table.HoverRow != 3 {
		t.Fatalf("SetHoverRow failed")
	}
	table.HoverRow = -1

	headerH := RoleCaption.LineHeight() + tableCellPaddingBlock*2
	rowH := RoleControl.LineHeight() + tableCellPaddingBlock*2
	autoW := 0
	{
		maxText := 0
		if tw, _ := MeasureText("STATE", RoleCaption.Size()); tw > maxText {
			maxText = tw
		}
		for _, row := range table.Rows {
			if len(row.Cells) > 2 {
				if tw, _ := MeasureText(row.Cells[2], RoleControl.Size()); tw > maxText {
					maxText = tw
				}
			}
		}
		autoW = maxInt(tableMinColumnWidth, maxText+tableCellPaddingInline*2)
	}
	wantW := 160 + 100 + autoW + CardChrome*2
	wantH := headerH + 4*rowH + CardChrome*2
	w, h := table.PreferredSize()
	if w != wantW || h != wantH {
		t.Fatalf("table preferred size = %dx%d, want %dx%d", w, h, wantW, wantH)
	}
	table.Rect = Rect{0, 0, w, h}
	cols := table.ColumnWidths()
	if len(cols) != 3 || cols[0] != 160 || cols[1] != 100 || cols[2] != autoW {
		t.Fatalf("table column widths wrong: %v", cols)
	}
	shape := (Rect{0, 0, w, h}).Inset(CardChrome)
	row0 := table.RowBounds(0)
	if row0 != (Rect{shape.X, shape.Y + headerH, shape.W, rowH}) {
		t.Fatalf("RowBounds(0) = %+v", row0)
	}
	if table.RowBounds(9) != (Rect{}) || table.RowBounds(-1) != (Rect{}) {
		t.Fatalf("invalid RowBounds must be empty")
	}
	cell := table.CellBounds(1, 1)
	if cell != (Rect{shape.X + 160, shape.Y + headerH + rowH, 100, rowH}) {
		t.Fatalf("CellBounds(1,1) = %+v", cell)
	}
	if table.RowAt(shape.X+10, row0.Y+4) != 0 || table.RowAt(shape.X+10, shape.Y+4) != -1 {
		t.Fatalf("RowAt hit testing wrong")
	}

	// Column widths expand across available width and shrink when constrained.
	expanded := NewTable(theme)
	expanded.AddColumn("A", 160, TableAlignLeft)
	expanded.AddColumn("B", 100, TableAlignLeft)
	expanded.AddColumn("C", 90, TableAlignLeft)
	expanded.Rect = Rect{0, 0, 600, 200}
	expCols := expanded.ColumnWidths()
	sumExp := 0
	for _, cw := range expCols {
		sumExp += cw
	}
	if sumExp != 600-CardChrome*2 || expCols[0] < 160 || expCols[1] < 100 || expCols[2] < 90 {
		t.Fatalf("table expanded columns wrong: %v (sum %d)", expCols, sumExp)
	}
	expanded.Rect = Rect{0, 0, 300, 200}
	shrunk := expanded.ColumnWidths()
	sumShrunk := 0
	for _, cw := range shrunk {
		sumShrunk += cw
		if cw < 1 {
			t.Fatalf("shrunk column width must stay positive: %v", shrunk)
		}
	}
	if sumShrunk != 300-CardChrome*2 {
		t.Fatalf("table shrunk columns sum = %d, want %d", sumShrunk, 300-CardChrome*2)
	}

	// ContainerOff keeps text but omits surface, header and row fills.
	offImg := newImage(w, h)
	table.Draw(offImg)
	if a := offImg.NRGBAAt(shape.X+shape.W-3, row0.Y+rowH/2).A; a != 0 {
		t.Fatalf("container-off table must not paint row/background fill, alpha=%d", a)
	}
	if countNear(offImg, theme.Color(ColorText), 40, 64) <= 5 ||
		countNear(offImg, theme.Color(ColorMuted), 40, 64) <= 5 {
		t.Fatalf("container-off table must keep header and cell text")
	}
	layoutBefore := table.RowBounds(1)
	offMode := ContainerOff
	table.SetContainerModeOverride(&offMode)
	if table.RowBounds(1) != layoutBefore {
		t.Fatalf("layout must not depend on container mode")
	}
	table.SetContainerModeOverride(nil)

	onTheme := theme.WithContainerMode(ContainerOn)
	onTable := NewTable(onTheme)
	onTable.AddColumn("TASK", 160, TableAlignLeft)
	onTable.AddColumn("TIME", 100, TableAlignRight)
	onTable.AddColumn("STATE", 0, TableAlignCenter)
	onTable.Rows = append(onTable.Rows, table.Rows...)
	onTable.Rect = Rect{0, 0, w, h}
	onImg := newImage(w, h)
	onTable.Draw(onImg)
	bodySample := onImg.NRGBAAt(shape.X+shape.W-6, row0.Y+rowH/2)
	if bodySample.A != 255 {
		t.Fatalf("container-on table surface/body must be opaque in fallback, alpha=%d", bodySample.A)
	}
	shadowBR := int(onImg.NRGBAAt(shape.X+shape.W-4, shape.Y+shape.H+5).A)
	shadowTL := int(onImg.NRGBAAt(shape.X-6, shape.Y-6).A)
	if shadowBR <= 0 || shadowBR <= shadowTL {
		t.Fatalf("table shadow must be outward directional: br=%d tl=%d", shadowBR, shadowTL)
	}
	assertNoBorder(t, onImg, shape, theme.Color(ColorBorder))
	headerSample := onImg.NRGBAAt(shape.X+shape.W-6, shape.Y+headerH/2)
	if headerSample.A != 255 || !near(headerSample, theme.Color(ColorMist), 35) {
		t.Fatalf("table header fill must use mist: %+v", headerSample)
	}

	// Hover, selected and disabled row states change rendering with visible fills.
	baseRowSample := onImg.NRGBAAt(shape.X+shape.W-6, table.RowBounds(1).Y+rowH/2)
	onTable.SetHoverRow(1)
	hoverImg := newImage(w, h)
	onTable.Draw(hoverImg)
	if diffPixels(onImg, hoverImg) <= 20 {
		t.Fatalf("table hover row must change rendering")
	}
	hoverRowSample := hoverImg.NRGBAAt(shape.X+shape.W-6, table.RowBounds(1).Y+rowH/2)
	if hoverRowSample == baseRowSample {
		t.Fatalf("table hover row fill missing: %+v", hoverRowSample)
	}
	onTable.HoverRow = -1
	if !onTable.SelectRow(1) {
		t.Fatalf("table SelectRow(1) failed")
	}
	selectedImg := newImage(w, h)
	onTable.Draw(selectedImg)
	if diffPixels(onImg, selectedImg) <= 20 {
		t.Fatalf("table selected row must change rendering")
	}
	selectedRowSample := selectedImg.NRGBAAt(shape.X+shape.W-6, table.RowBounds(1).Y+rowH/2)
	if selectedRowSample == baseRowSample || selectedRowSample == hoverRowSample {
		t.Fatalf("table selected row fill must differ from base and hover: base=%+v hover=%+v selected=%+v",
			baseRowSample, hoverRowSample, selectedRowSample)
	}
	onTable.ClearSelectedRow()

	// Zebra: odd (second) row paints a surface fill over the glass root.
	row0Sample := onImg.NRGBAAt(shape.X+shape.W-6, onTable.RowBounds(0).Y+rowH/2)
	row1Sample := onImg.NRGBAAt(shape.X+shape.W-6, onTable.RowBounds(1).Y+rowH/2)
	if row0Sample == row1Sample {
		t.Fatalf("table zebra stripe must differ between rows: %+v vs %+v", row0Sample, row1Sample)
	}
	// Disabled row text is muted compared with an enabled copy.
	enabledCopy := NewTable(onTheme)
	enabledCopy.Columns = append(enabledCopy.Columns, onTable.Columns...)
	enabledCopy.Rows = append(enabledCopy.Rows, onTable.Rows...)
	enabledCopy.Rows[2].Disabled = false
	enabledCopy.Rect = onTable.Rect
	enabledImg := newImage(w, h)
	enabledCopy.Draw(enabledImg)
	if diffPixels(onImg, enabledImg) <= 10 {
		t.Fatalf("disabled row state must change rendering")
	}

	// Empty state paints header + centered muted message; ContainerOff keeps text only.
	empty := NewTable(onTheme)
	empty.AddColumn("NAME", 0, TableAlignLeft)
	empty.EmptyText = "NO RECORDS"
	ew, eh := empty.PreferredSize()
	emptyAutoW := 0
	{
		maxText := 0
		tw, _ := MeasureText("NAME", RoleCaption.Size())
		if tw > maxText {
			maxText = tw
		}
		emptyAutoW = maxInt(tableMinColumnWidth, maxText+tableCellPaddingInline*2)
	}
	if ew != emptyAutoW+CardChrome*2 || eh != headerH+tableEmptyHeight+CardChrome*2 {
		t.Fatalf("empty table preferred size = %dx%d, want %dx%d", ew, eh,
			emptyAutoW+CardChrome*2, headerH+tableEmptyHeight+CardChrome*2)
	}
	empty.Rect = Rect{0, 0, ew, eh}
	emptyImg := newImage(ew, eh)
	empty.Draw(emptyImg)
	if countNearOpaque(emptyImg, theme.Color(ColorMuted), 45) <= 5 {
		t.Fatalf("empty table must draw muted empty-state/header text")
	}
	if empty.RowBounds(0) != (Rect{}) || empty.RowAt(CardChrome+10, CardChrome+headerH+10) != -1 {
		t.Fatalf("empty table must have no row bounds")
	}
	emptyOffMode := ContainerOff
	empty.SetContainerModeOverride(&emptyOffMode)
	emptyOffImg := newImage(ew, eh)
	empty.Draw(emptyOffImg)
	emptyShape := (Rect{0, 0, ew, eh}).Inset(CardChrome)
	if a := emptyOffImg.NRGBAAt(emptyShape.X+emptyShape.W/2, emptyShape.Y+2).A; a != 0 {
		t.Fatalf("container-off empty table must omit fills, alpha=%d", a)
	}
	if countNear(emptyOffImg, theme.Color(ColorMuted), 45, 64) <= 3 {
		t.Fatalf("container-off empty table must keep text")
	}

	// Alignment moves cell text horizontally.
	alignTable := func(align TableAlign) *image.NRGBA {
		tb := NewTable(theme)
		tb.AddColumn("", 200, align)
		tb.AddRow("AB")
		tb.Rect = Rect{0, 0, 232, 118}
		im := newImage(232, 118)
		tb.Draw(im)
		return im
	}
	leftImg := alignTable(TableAlignLeft)
	rightImg := alignTable(TableAlignRight)
	centerImg := alignTable(TableAlignCenter)
	if diffPixels(leftImg, rightImg) <= 5 || diffPixels(leftImg, centerImg) <= 5 {
		t.Fatalf("table alignment must move rendered text")
	}
	minTextX := func(im *image.NRGBA) int {
		b := im.Bounds()
		for x := b.Min.X; x < b.Max.X; x++ {
			for y := b.Min.Y; y < b.Max.Y; y++ {
				if im.NRGBAAt(x, y).A > 32 {
					return x
				}
			}
		}
		return -1
	}
	leftX, centerX, rightX := minTextX(leftImg), minTextX(centerImg), minTextX(rightImg)
	if !(leftX < centerX && centerX < rightX) {
		t.Fatalf("table align x positions wrong: left=%d center=%d right=%d", leftX, centerX, rightX)
	}

	// Radius mapping and corners; local radius override wins.
	none := RadiusModeNone
	subtle := RadiusModeSubtle
	rounded := NewTable(onTheme)
	rounded.AddColumn("A", 120, TableAlignLeft)
	rounded.AddRow("B")
	rounded.Rect = Rect{0, 0, 160, 120}
	roundedImg := newImage(160, 120)
	rounded.Draw(roundedImg)
	rShape := (Rect{0, 0, 160, 120}).Inset(CardChrome)
	rounded.SetRadiusModeOverride(&subtle)
	subtleImg := newImage(160, 120)
	rounded.Draw(subtleImg)
	rounded.SetRadiusModeOverride(&none)
	squareImg := newImage(160, 120)
	rounded.Draw(squareImg)
	rCorner := int(roundedImg.NRGBAAt(rShape.X+2, rShape.Y+2).A)
	sCorner := int(subtleImg.NRGBAAt(rShape.X+2, rShape.Y+2).A)
	qCorner := int(squareImg.NRGBAAt(rShape.X+2, rShape.Y+2).A)
	if qCorner <= rCorner || qCorner <= sCorner {
		t.Fatalf("table radius corners wrong: default=%d subtle=%d none=%d", rCorner, sCorner, qCorner)
	}

	// Reduced transparency and local surface overrides.
	translucent := DefaultTheme().WithBackdropBlurAvailable(true).
		WithSurfaceMode(SurfaceFrosted).WithContainerMode(ContainerOn)
	thinTable := NewTable(translucent)
	thinTable.AddColumn("A", 160, TableAlignLeft)
	thinTable.AddRow("ROW")
	thinTable.Rect = Rect{0, 0, 220, 128}
	thinImg := newImage(220, 128)
	thinTable.Draw(thinImg)
	tShape := (Rect{0, 0, 220, 128}).Inset(CardChrome)
	sampleBase := thinImg.NRGBAAt(tShape.X+tShape.W-6, tShape.Y+headerH+rowH/2).A
	reduced := TransparencyReduced
	thinTable.SetTransparencyOverride(&reduced)
	reducedImg := newImage(220, 128)
	thinTable.Draw(reducedImg)
	sampleReduced := reducedImg.NRGBAAt(tShape.X+tShape.W-6, tShape.Y+headerH+rowH/2).A
	if sampleBase >= 255 || sampleReduced != 255 {
		t.Fatalf("table reduced transparency/surface override wrong: base=%d reduced=%d",
			sampleBase, sampleReduced)
	}
	solid := SurfaceSolid
	thinTable.SetTransparencyOverride(nil)
	thinTable.SetSurfaceModeOverride(&solid)
	solidImg := newImage(220, 128)
	thinTable.Draw(solidImg)
	if a := solidImg.NRGBAAt(tShape.X+tShape.W-6, tShape.Y+headerH+rowH/2).A; a != 255 {
		t.Fatalf("table solid surface override must be opaque, alpha=%d", a)
	}
}

func TestCodeCardRendering(t *testing.T) {
	theme := DefaultTheme()
	card := NewCodeCard(theme)
	if card.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("code card container default must be ContainerOff")
	}
	if card.Title != "CODE" || card.Language != "text" || !card.LineNumbers || card.Wrap || card.Copied {
		t.Fatalf("code card defaults wrong: %+v", card)
	}
	if card.LineCount() != 1 || card.GutterWidth() != card.CharWidth()+codeGutterNumberPadding*2 {
		t.Fatalf("empty code card line count/gutter wrong: lines=%d gutter=%d", card.LineCount(), card.GutterWidth())
	}
	card.SetLanguage("  go  ")
	if card.Language != "go" {
		t.Fatalf("language trim failed: %q", card.Language)
	}
	card.SetLanguage("   ")
	if card.Language != "text" {
		t.Fatalf("blank language must normalise to text, got %q", card.Language)
	}

	code := "const value = 42;\nconsole.log(value);\n"
	card = NewCodeCardWithCode(theme, "PULSE.JS", "js", code)
	if card.LineCount() != 3 {
		t.Fatalf("trailing newline must keep empty line, lines=%d", card.LineCount())
	}
	inset := CardChrome + theme.Density.CardPadding()
	maxText := 0
	for _, line := range card.lines() {
		tw, _ := MeasureText(card.expandTabs(line), codeFontSize)
		if tw > maxText {
			maxText = tw
		}
	}
	wantContentW := maxInt(codeMinContentWidth, card.headerRequiredWidth())
	wantContentW = maxInt(wantContentW, card.GutterWidth()+codeHorizontalPadding*2+maxText)
	wantCodeH := minInt(codeMaxCodeHeight, maxInt(codeLineHeight, card.LineCount()*codeLineHeight))
	wantW := wantContentW + inset*2
	wantH := inset*2 + codeHeaderHeight + codeTopGap + wantCodeH
	w, h := card.PreferredSize()
	if w != wantW || h != wantH {
		t.Fatalf("code card preferred size = %dx%d, want %dx%d", w, h, wantW, wantH)
	}
	card.Rect = Rect{0, 0, w, h}
	codeBounds := card.CodeBounds()
	copyBounds := card.CopyBounds()
	if codeBounds.W <= 0 || codeBounds.H != wantCodeH {
		t.Fatalf("code bounds wrong: %+v", codeBounds)
	}
	if copyBounds.W <= 0 || copyBounds.X+copyBounds.W > w-inset ||
		copyBounds.Y < inset || copyBounds.Y+copyBounds.H > inset+codeHeaderHeight {
		t.Fatalf("copy bounds outside header: %+v", copyBounds)
	}

	// ContainerOff draws text, stripes, gutter divider and pills without card surface.
	offImg := newImage(w, h)
	card.Draw(offImg)
	shape := (Rect{0, 0, w, h}).Inset(CardChrome)
	paddingX := shape.X + (inset-CardChrome)/2
	if a := offImg.NRGBAAt(paddingX, shape.Y+shape.H/2).A; a != 0 {
		t.Fatalf("container-off code card must omit card surface, alpha=%d", a)
	}
	if countNear(offImg, theme.Color(ColorText), 40, 64) <= 5 ||
		countNear(offImg, theme.Color(ColorMuted), 10, 64) <= 5 {
		t.Fatalf("container-off code card must keep header/code and line-number text")
	}
	gutter := card.GutterWidth()
	dividerX := codeBounds.X + gutter
	dividerY := codeBounds.Y + codeLineHeight/2
	if a := offImg.NRGBAAt(dividerX, dividerY).A; a < 20 {
		t.Fatalf("gutter divider missing at (%d,%d): alpha=%d", dividerX, dividerY, a)
	}
	row0Sample := alphaOf(offImg, codeBounds.X+codeBounds.W-2, codeBounds.Y+codeLineHeight/2)
	row1Sample := alphaOf(offImg, codeBounds.X+codeBounds.W-2, codeBounds.Y+codeLineHeight+codeLineHeight/2)
	if row0Sample <= 0 || row1Sample != 0 {
		t.Fatalf("odd/even row stripe wrong: row0=%d row1=%d", row0Sample, row1Sample)
	}
	if row0Sample >= 40 {
		t.Fatalf("row stripe must stay subtle, alpha=%d", row0Sample)
	}

	// Line numbers false removes the gutter and divider and narrows long unwrapped code.
	longLine := strings.Repeat("A", 40)
	numberedLong := NewCodeCardWithCode(theme, "LONG", "go", longLine)
	numberedW, numberedH := numberedLong.PreferredSize()
	noNums := NewCodeCardWithCode(theme, "LONG", "go", longLine)
	noNums.LineNumbers = false
	nw, nh := noNums.PreferredSize()
	if nw != numberedW-noNums.GutterWidth() {
		t.Fatalf("disabling line numbers must narrow the card by the gutter: %d vs %d (gutter %d)",
			nw, numberedW, noNums.GutterWidth())
	}
	numberedLong.Rect = Rect{0, 0, numberedW, numberedH}
	numberedImg := newImage(numberedW, numberedH)
	numberedLong.Draw(numberedImg)
	numberedCode := numberedLong.CodeBounds()
	numberedDividerX := numberedCode.X + numberedLong.GutterWidth()
	numberedDividerY := numberedCode.Y + codeLineHeight/2
	if a := numberedImg.NRGBAAt(numberedDividerX, numberedDividerY).A; a < 20 {
		t.Fatalf("numbered long card must draw gutter divider, alpha=%d", a)
	}
	noNums.Rect = Rect{0, 0, nw, nh}
	noNumsImg := newImage(nw, nh)
	noNums.Draw(noNumsImg)
	noNumsCode := noNums.CodeBounds()
	if a := noNumsImg.NRGBAAt(noNumsCode.X+codeHorizontalPadding/2, noNumsCode.Y+codeLineHeight+codeLineHeight/2).A; a != 0 {
		t.Fatalf("line numbers off must start code after inline padding only, alpha=%d", a)
	}
	if countNear(numberedImg, theme.Color(ColorMuted), 10, 64) <= 2 {
		t.Fatalf("numbered card must draw muted gutter numbers")
	}
	if countNear(noNumsImg, theme.Color(ColorMuted), 10, 64) != 0 {
		t.Fatalf("line numbers off must omit muted gutter numbers")
	}

	// Wrap reflows long lines while keeping the gutter; scroll shifts unwrapped text.
	longCard := NewCodeCardWithCode(theme, "LONG.LINE", "go", "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ")
	longCard.Rect = Rect{0, 0, 280, 260}
	if longCard.Wrap {
		t.Fatalf("wrap must default off")
	}
	if longCard.VisualRowCount() != 1 {
		t.Fatalf("unwrapped single line must have one visual row, got %d", longCard.VisualRowCount())
	}
	if maxScroll := longCard.MaxScrollX(); maxScroll <= 0 {
		t.Fatalf("long unwrapped line must expose horizontal scroll, max=%d", maxScroll)
	}
	longCard.SetScrollX(10000)
	if longCard.ScrollX != longCard.MaxScrollX() {
		t.Fatalf("scroll must clamp to MaxScrollX: got %d want %d", longCard.ScrollX, longCard.MaxScrollX())
	}
	longCard.SetScrollX(0)
	scroll0 := newImage(280, 260)
	longCard.Draw(scroll0)
	longCard.SetScrollX(longCard.MaxScrollX())
	scrollMax := newImage(280, 260)
	longCard.Draw(scrollMax)
	if diffPixels(scroll0, scrollMax) <= 20 {
		t.Fatalf("horizontal scroll offset must change clipped code rendering")
	}
	longCard.ScrollX = 0
	longCard.Wrap = true
	wrappedRows := longCard.VisualRowCount()
	if wrappedRows <= 1 {
		t.Fatalf("wrapped long line must use multiple visual rows, got %d", wrappedRows)
	}
	longCard.SetScrollX(40)
	if longCard.ScrollX != 0 || longCard.MaxScrollX() != 0 {
		t.Fatalf("wrap mode must pin scroll to zero: scroll=%d max=%d", longCard.ScrollX, longCard.MaxScrollX())
	}
	wrap0 := newImage(280, 260)
	longCard.Draw(wrap0)
	if diffPixels(scroll0, wrap0) <= 20 {
		t.Fatalf("wrap toggle must change code layout")
	}
	wrapCard := NewCodeCardWithCode(theme, "LONG.LINE", "go", "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ")
	wrapCard.Wrap = true
	ww, wh := wrapCard.PreferredSize()
	if ww < codePreferredWidth+inset*2 {
		t.Fatalf("wrapped preferred width too small: %d", ww)
	}
	wantWrappedCodeH := minInt(codeMaxCodeHeight, maxInt(codeLineHeight, wrapCard.VisualRowCount()*codeLineHeight))
	if wh != inset*2+codeHeaderHeight+codeTopGap+wantWrappedCodeH {
		t.Fatalf("wrapped preferred height = %d, want %d", wh, inset*2+codeHeaderHeight+codeTopGap+wantWrappedCodeH)
	}
	manyLines := NewCodeCardWithCode(theme, "MANY", "text", "A\nB\nC\nD\nE\nF\nG\nH\nI\nJ\nK\nL\nM\nN\nO\nP\nQ\nR\nS\nT\nU\nV\nW\nX\nY")
	if _, mh := manyLines.PreferredSize(); mh != inset*2+codeHeaderHeight+codeTopGap+codeMaxCodeHeight {
		t.Fatalf("code viewport height must cap at %d, got %d", codeMaxCodeHeight, mh-inset*2-codeHeaderHeight-codeTopGap)
	}

	// Copy state, callback helper, hover/focus and disabled rendering.
	card = NewCodeCardWithCode(theme, "PULSE.JS", "js", code)
	w, h = card.PreferredSize()
	card.Rect = Rect{0, 0, w, h}
	called := 0
	card.SetCopyAction(func() { called++ })
	if !card.PerformCopy() || !card.Copied || called != 1 {
		t.Fatalf("PerformCopy must set copied and invoke callback: copied=%v called=%d", card.Copied, called)
	}
	copiedImg := newImage(w, h)
	card.Draw(copiedImg)
	plainCard := NewCodeCardWithCode(theme, "PULSE.JS", "js", code)
	plainCard.Rect = card.Rect
	plainImg := newImage(w, h)
	plainCard.Draw(plainImg)
	if diffPixels(plainImg, copiedImg) <= 20 {
		t.Fatalf("copied state must change copy pill rendering")
	}
	card.CopyHovered = true
	hoverImg := newImage(w, h)
	card.Draw(hoverImg)
	if diffPixels(copiedImg, hoverImg) <= 10 {
		t.Fatalf("copy hover state must change rendering")
	}
	card.CopyHovered = false
	card.ResetCopied()
	if card.Copied {
		t.Fatalf("ResetCopied must clear copied state")
	}
	card.CopyFocus = true
	focusImg := newImage(w, h)
	card.Draw(focusImg)
	if diffPixels(plainImg, focusImg) <= 10 {
		t.Fatalf("copy focus state must change rendering")
	}
	if countNear(focusImg, theme.Color(ColorPrimary), 45, 64) <= countNear(plainImg, theme.Color(ColorPrimary), 45, 64) {
		t.Fatalf("code card copy focus ring must draw primary")
	}
	card.CopyFocus = false
	card.Disabled = true
	called = 0
	if card.PerformCopy() || called != 0 {
		t.Fatalf("disabled code card must ignore PerformCopy")
	}
	disabledImg := newImage(w, h)
	card.Draw(disabledImg)
	if diffPixels(plainImg, disabledImg) <= 20 {
		t.Fatalf("disabled code card must render faded")
	}
	if maxAlpha(disabledImg) >= 240 {
		t.Fatalf("disabled code card must fade content, max alpha=%d", maxAlpha(disabledImg))
	}

	// ContainerOn paints glass surface, directional shadow and panel radius; no border.
	onTheme := theme.WithContainerMode(ContainerOn)
	onCard := NewCodeCardWithCode(onTheme, "PULSE.JS", "js", code)
	onCard.Rect = Rect{0, 0, w, h}
	onImg := newImage(w, h)
	onCard.Draw(onImg)
	marginSample := onImg.NRGBAAt(paddingX, shape.Y+shape.H/2)
	if marginSample.A != 255 {
		t.Fatalf("container-on code card surface must be opaque in fallback, alpha=%d", marginSample.A)
	}
	shadowBR := alphaOf(onImg, shape.X+shape.W-4, shape.Y+shape.H+5)
	shadowTL := alphaOf(onImg, shape.X-6, shape.Y-6)
	if shadowBR <= 0 || shadowBR <= shadowTL {
		t.Fatalf("code card shadow must be outward directional: br=%d tl=%d", shadowBR, shadowTL)
	}
	assertNoBorder(t, onImg, shape, theme.Color(ColorBorder))

	// Local container override wins over theme in both directions.
	offMode := ContainerOff
	onCard.SetContainerModeOverride(&offMode)
	overriddenOff := newImage(w, h)
	onCard.Draw(overriddenOff)
	if a := overriddenOff.NRGBAAt(paddingX, shape.Y+shape.H/2).A; a != 0 {
		t.Fatalf("local container off override must omit surface, alpha=%d", a)
	}
	onCard.SetContainerModeOverride(nil)
	offCard := NewCodeCardWithCode(theme, "PULSE.JS", "js", code)
	offCard.Rect = Rect{0, 0, w, h}
	onMode := ContainerOn
	offCard.SetContainerModeOverride(&onMode)
	overriddenOn := newImage(w, h)
	offCard.Draw(overriddenOn)
	if a := overriddenOn.NRGBAAt(paddingX, shape.Y+shape.H/2).A; a != 255 {
		t.Fatalf("local container on override must draw surface, alpha=%d", a)
	}

	// Radius mapping across default/subtle/none and local radius override.
	rounded := NewCodeCardWithCode(onTheme, "PULSE.JS", "js", code)
	rounded.Rect = Rect{0, 0, w, h}
	roundedImg := newImage(w, h)
	rounded.Draw(roundedImg)
	subtle := RadiusModeSubtle
	rounded.SetRadiusModeOverride(&subtle)
	subtleImg := newImage(w, h)
	rounded.Draw(subtleImg)
	none := RadiusModeNone
	rounded.SetRadiusModeOverride(&none)
	squareImg := newImage(w, h)
	rounded.Draw(squareImg)
	corner := func(im *image.NRGBA) int { return alphaOf(im, shape.X+2, shape.Y+2) }
	if !(corner(squareImg) > corner(subtleImg) && corner(subtleImg) > corner(roundedImg)) {
		t.Fatalf("code card radius corners wrong: default=%d subtle=%d none=%d",
			corner(roundedImg), corner(subtleImg), corner(squareImg))
	}

	// Surface/transparency overrides and reduced transparency fallback.
	translucent := DefaultTheme().WithBackdropBlurAvailable(true).
		WithSurfaceMode(SurfaceFrosted).WithContainerMode(ContainerOn)
	thin := NewCodeCardWithCode(translucent, "PULSE.JS", "js", code)
	thin.Rect = Rect{0, 0, w, h}
	thinImg := newImage(w, h)
	thin.Draw(thinImg)
	baseAlpha := thinImg.NRGBAAt(paddingX, shape.Y+shape.H/2).A
	if baseAlpha >= 255 {
		t.Fatalf("translucent code card should be see-through, alpha=%d", baseAlpha)
	}
	solid := SurfaceSolid
	thin.SetSurfaceModeOverride(&solid)
	solidImg := newImage(w, h)
	thin.Draw(solidImg)
	if a := solidImg.NRGBAAt(paddingX, shape.Y+shape.H/2).A; a != 255 {
		t.Fatalf("solid surface override must be opaque, alpha=%d", a)
	}
	thin.SetSurfaceModeOverride(nil)
	reduced := TransparencyReduced
	thin.SetTransparencyOverride(&reduced)
	reducedImg := newImage(w, h)
	thin.Draw(reducedImg)
	if a := reducedImg.NRGBAAt(paddingX, shape.Y+shape.H/2).A; a != 255 {
		t.Fatalf("reduced transparency override must be opaque, alpha=%d", a)
	}
	reducedThemeCard := NewCodeCardWithCode(translucent.WithReducedTransparency(true), "PULSE.JS", "js", code)
	reducedThemeCard.Rect = Rect{0, 0, w, h}
	reducedThemeImg := newImage(w, h)
	reducedThemeCard.Draw(reducedThemeImg)
	if a := reducedThemeImg.NRGBAAt(paddingX, shape.Y+shape.H/2).A; a != 255 {
		t.Fatalf("WithReducedTransparency must force opaque code card, alpha=%d", a)
	}
}

func TestChartRendering(t *testing.T) {
	theme := DefaultTheme()
	chart := NewChart(theme, ChartLine)
	if chart.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("chart container default must be ContainerOff")
	}
	if chart.Title != "TREND" || chart.SelectedIndex != -1 || chart.SeriesCount() != 0 {
		t.Fatalf("chart defaults wrong: %+v", chart)
	}
	if chart.SummaryText() != "NO DATA" || chart.SelectedLabel() != "" || chart.EffectiveSelectedIndex() != -1 {
		t.Fatalf("empty chart summary wrong: %q label=%q", chart.SummaryText(), chart.SelectedLabel())
	}
	if ChartTypeFromKey("area") != ChartArea || ChartTypeFromKey(" BAR ") != ChartBar ||
		ChartTypeFromKey("sparkline") != ChartSparkline || ChartTypeFromKey("bogus") != ChartLine {
		t.Fatalf("ChartTypeFromKey mapping wrong")
	}
	if ChartLine.Key() != "line" || ChartArea.Key() != "area" || ChartBar.Key() != "bar" ||
		ChartSparkline.Key() != "sparkline" {
		t.Fatalf("ChartType.Key mapping wrong")
	}
	if !ChartValueMissing(ChartMissing) || !ChartValueMissing(math.NaN()) ||
		!ChartValueMissing(math.Inf(1)) || ChartValueMissing(1.5) {
		t.Fatalf("ChartValueMissing predicate wrong")
	}

	// Series length validation is unconditional, even with empty labels.
	preLabels := NewChart(theme, ChartLine)
	if idx := preLabels.AddSeries("NO_LABELS", 1); idx != -1 {
		t.Fatalf("series values must be rejected when labels are empty")
	}
	if idx := preLabels.AddSeries("NO_LABELS"); idx != 0 {
		t.Fatalf("empty values should match empty labels, got index %d", idx)
	}
	if preLabels.SetSeriesValues(0, 1) {
		t.Fatalf("SetSeriesValues must reject values when labels are empty")
	}
	if !preLabels.SetSeriesValues(0) {
		t.Fatalf("SetSeriesValues with empty values should match empty labels")
	}

	labels := []string{"09:00", "09:05", "09:10", "09:15"}
	chart.SetLabels(labels...)
	if idx := chart.AddSeries("", 1, 2, 3, 4); idx != -1 {
		t.Fatalf("blank series name must be rejected")
	}
	if idx := chart.AddSeries("SEARCH", 1, 2, 3); idx != -1 {
		t.Fatalf("length-mismatched series must be rejected")
	}
	if idx := chart.AddSeries("SEARCH", 120, 132, ChartMissing, 144); idx != 0 {
		t.Fatalf("first series index = %d, want 0", idx)
	}
	if idx := chart.AddSeries("SEARCH", 1, 2, 3, 4); idx != -1 {
		t.Fatalf("duplicate series name must be rejected")
	}
	if idx := chart.AddSeries("AUTH", 88, 91, 95, 89); idx != 1 {
		t.Fatalf("second series index = %d", idx)
	}
	if idx := chart.AddSeries("CACHE", 10, math.NaN(), 12, 14); idx != 2 {
		t.Fatalf("third series index = %d", idx)
	}
	if idx := chart.AddSeries("EDGE", 1, 2, 3, math.Inf(1)); idx != 3 {
		t.Fatalf("fourth series index = %d", idx)
	}
	if idx := chart.AddSeries("EXTRA", 1, 2, 3, 4); idx != -1 {
		t.Fatalf("fifth series must be rejected (max 4)")
	}
	if chart.SeriesCount() != 4 {
		t.Fatalf("series count = %d, want 4", chart.SeriesCount())
	}
	if v, ok := chart.ValueAt(0, 0); !ok || v != 120 {
		t.Fatalf("ValueAt(0,0) = %v,%v", v, ok)
	}
	if _, ok := chart.ValueAt(0, 2); ok {
		t.Fatalf("NaN sample must report missing")
	}
	if _, ok := chart.ValueAt(3, 3); ok {
		t.Fatalf("infinite sample must report missing")
	}
	if _, ok := chart.ValueAt(9, 0); ok {
		t.Fatalf("out-of-range series must report missing")
	}
	if chart.SetSeriesValues(0, 1, 2, 3) {
		t.Fatalf("SetSeriesValues must reject mismatched label length")
	}
	if !chart.SetSeriesValues(0, 120, 132, ChartMissing, 144) {
		t.Fatalf("SetSeriesValues with matching label length should succeed")
	}

	chart.SetSelectedIndex(2)
	if chart.SelectedLabel() != "09:10" || chart.EffectiveSelectedIndex() != 2 {
		t.Fatalf("SetSelectedIndex(2) wrong: %q", chart.SelectedLabel())
	}
	summary := chart.SummaryText()
	for _, want := range []string{"09:10", "SEARCH: MISSING", "AUTH: 95", "CACHE: 12", "EDGE: 3"} {
		if !strings.Contains(summary, want) {
			t.Fatalf("summary %q missing %q", summary, want)
		}
	}
	chart.SetSelectedIndex(3)
	tailSummary := chart.SummaryText()
	if !strings.Contains(tailSummary, "09:15") || !strings.Contains(tailSummary, "SEARCH: 144") ||
		!strings.Contains(tailSummary, "EDGE: MISSING") {
		t.Fatalf("tail summary wrong: %q", tailSummary)
	}
	chart.SetSelectedIndex(99)
	if chart.SelectedIndex != 3 {
		t.Fatalf("SetSelectedIndex must clamp: got %d", chart.SelectedIndex)
	}
	chart.SetSelectedIndex(-1)
	if chart.EffectiveSelectedIndex() != 3 || chart.SelectedLabel() != "09:15" {
		t.Fatalf("SelectedIndex -1 must select last label")
	}

	// Series visibility keeps at least one visible and updates legend/summary.
	if !chart.ToggleSeries(0) || !chart.IsSeriesHidden(0) {
		t.Fatalf("ToggleSeries(0) failed")
	}
	hiddenSummary := chart.SummaryText()
	if strings.Contains(hiddenSummary, "SEARCH") || !strings.Contains(hiddenSummary, "AUTH") {
		t.Fatalf("hidden series must leave summary: %q", hiddenSummary)
	}
	if chart.SetSeriesHidden(9, true) {
		t.Fatalf("out-of-range series hide must fail")
	}
	chart.SetSeriesHidden(0, false)
	chart.SetSeriesHidden(1, true)
	chart.SetSeriesHidden(2, true)
	chart.SetSeriesHidden(0, true)
	if chart.SetSeriesHidden(3, true) {
		t.Fatalf("last visible series must not be hidden")
	}
	chart.Hidden = nil
	if chart.IsSeriesHidden(0) {
		t.Fatalf("nil hidden slice must mean visible")
	}

	// Preferred size formulas for line vs sparkline and legend presence.
	inset := CardChrome + theme.Density.CardPadding()
	chart.Title = "LATENCY"
	chart.Unit = "MS"
	w, h := chart.PreferredSize()
	wantH := inset*2 + RoleBody.LineHeight() + chartLegendTopGap + RoleCaption.LineHeight() +
		chartFrameGap + chartPlotHeight + chartTimesGap + RoleCaption.LineHeight() +
		chartSummaryGap + RoleControl.LineHeight()
	if w != chartPreferredWidth+inset*2 || h != wantH {
		t.Fatalf("line chart preferred size = %dx%d, want %dx%d", w, h, chartPreferredWidth+inset*2, wantH)
	}
	single := NewChart(theme, ChartSparkline)
	single.Title = "LATENCY"
	single.SetLabels("A", "B", "C")
	single.AddSeries("P95", 10, 20, 15)
	sw, sh := single.PreferredSize()
	wantSparkH := inset*2 + RoleBody.LineHeight() + chartSparklineFrameGap + chartSparklinePlotHeight +
		chartSummaryGap + RoleControl.LineHeight()
	if sw != chartPreferredWidth+inset*2 || sh != wantSparkH {
		t.Fatalf("sparkline preferred size = %dx%d, want %dx%d", sw, sh, chartPreferredWidth+inset*2, wantSparkH)
	}
	if sh >= h {
		t.Fatalf("sparkline must be shorter than a line chart: spark=%d line=%d", sh, h)
	}
	twoSeries := NewChart(theme, ChartLine)
	twoSeries.SetLabels("A", "B")
	twoSeries.AddSeries("ONE", 1, 2)
	if _, twoH := twoSeries.PreferredSize(); twoH >= h-10 {
		t.Fatalf("chart legend space expected for multi-series, got %d vs %d", twoH, h)
	}

	// Draw line chart container-off: no surface, series colours, legend and summary text.
	chart.Hidden = nil
	chart.SelectedIndex = 1
	chart.Rect = Rect{0, 0, w, h}
	lineImg := newImage(w, h)
	chart.Draw(lineImg)
	shape := (Rect{0, 0, w, h}).Inset(CardChrome)
	paddingX := shape.X + (inset-CardChrome)/2
	if a := lineImg.NRGBAAt(paddingX, shape.Y+shape.H/2).A; a != 0 {
		t.Fatalf("container-off chart must omit card surface, alpha=%d", a)
	}
	dataRoles := []ColorRole{ColorDataBlue, ColorDataRose, ColorDataTeal, ColorDataSlate}
	for i, role := range dataRoles {
		if countNear(lineImg, theme.Color(role), 45, 100) <= 0 {
			t.Fatalf("chart series %d colour missing", i)
		}
	}
	if countNear(lineImg, theme.Color(ColorText), 40, 64) <= 5 ||
		countNear(lineImg, theme.Color(ColorMuted), 10, 64) <= 5 {
		t.Fatalf("chart must draw title/axis/legend/summary text")
	}

	// Bottom time labels draw labels[0] left and labels[n-1] right in the reserved band.
	timesChart := NewChart(theme, ChartLine)
	timesChart.Title = chart.Title
	timesChart.Unit = chart.Unit
	timesChart.SetLabels("XS00", "09:05", "09:10", "XS15")
	timesChart.AddSeries("SEARCH", 120, 132, ChartMissing, 144)
	timesChart.AddSeries("AUTH", 88, 91, 95, 89)
	timesChart.AddSeries("CACHE", 10, math.NaN(), 12, 14)
	timesChart.AddSeries("EDGE", 1, 2, 3, math.Inf(1))
	timesChart.SelectedIndex = chart.SelectedIndex
	timesChart.Rect = chart.Rect
	timesImg := newImage(w, h)
	timesChart.Draw(timesImg)
	contentY := inset
	timesY := contentY + RoleBody.LineHeight() + chartLegendTopGap + RoleCaption.LineHeight() +
		chartFrameGap + chartPlotHeight + chartTimesGap
	timesBand := Rect{inset, timesY, w - inset*2, RoleCaption.LineHeight()}
	regionDiff := func(a, b *image.NRGBA, r Rect) int {
		count := 0
		for y := r.Y; y < r.Y+r.H && y < a.Bounds().Dy(); y++ {
			for x := r.X; x < r.X+r.W && x < a.Bounds().Dx(); x++ {
				ca, cb := a.NRGBAAt(x, y), b.NRGBAAt(x, y)
				delta := func(p, q uint8) int {
					if p > q {
						return int(p - q)
					}
					return int(q - p)
				}
				if delta(ca.R, cb.R) > 2 || delta(ca.G, cb.G) > 2 ||
					delta(ca.B, cb.B) > 2 || delta(ca.A, cb.A) > 2 {
					count++
				}
			}
		}
		return count
	}
	if regionDiff(lineImg, timesImg, timesBand) <= 5 {
		t.Fatalf("chart must draw bottom time labels in reserved band")
	}
	if regionDiff(lineImg, timesImg, Rect{0, 0, w, timesBand.Y}) != 0 ||
		regionDiff(lineImg, timesImg, Rect{0, timesBand.Y + timesBand.H, w, h - timesBand.Y - timesBand.H}) != 0 {
		t.Fatalf("changing first/last labels should only change the bottom time band")
	}
	axisWidth := 0
	for _, axisLabel := range []string{formatChartNumber(144), formatChartNumber(72), formatChartNumber(0)} {
		tw, _ := MeasureText(axisLabel, RoleCaption.Size())
		if tw > axisWidth {
			axisWidth = tw
		}
	}
	if axisWidth > 0 {
		axisWidth += chartAxisGap
	}
	minTimeX, maxTimeX := w, -1
	for y := timesBand.Y; y < timesBand.Y+timesBand.H; y++ {
		for x := timesBand.X; x < timesBand.X+timesBand.W; x++ {
			c := lineImg.NRGBAAt(x, y)
			if int(c.A) >= 64 && near(c, theme.Color(ColorMuted), 10) {
				if x < minTimeX {
					minTimeX = x
				}
				if x > maxTimeX {
					maxTimeX = x
				}
			}
		}
	}
	expectedLeftX := inset + axisWidth
	if minTimeX < expectedLeftX || minTimeX > expectedLeftX+4 {
		t.Fatalf("first time label must be left aligned to plot: minX=%d want ~%d", minTimeX, expectedLeftX)
	}
	if maxTimeX < w-inset-2 {
		t.Fatalf("last time label must be right aligned to content: maxX=%d want ~%d", maxTimeX, w-inset-1)
	}

	// Hiding a series changes rendering and selection changes the summary.
	chart.SetSeriesHidden(1, true)
	hiddenImg := newImage(w, h)
	chart.Draw(hiddenImg)
	if diffPixels(lineImg, hiddenImg) <= 20 {
		t.Fatalf("hiding series must change rendering")
	}
	chart.SetSeriesHidden(1, false)
	chart.SelectedIndex = 0
	selectedImg := newImage(w, h)
	chart.Draw(selectedImg)
	if diffPixels(lineImg, selectedImg) <= 5 {
		t.Fatalf("changing selected label must change summary rendering")
	}

	// Missing NaN breaks the line; continuous line has more trace pixels.
	broken := NewChart(theme, ChartLine)
	broken.Title = "GAP"
	broken.SetLabels("A", "B", "C")
	broken.AddSeries("SERIES", 100, ChartMissing, 100)
	broken.Rect = Rect{0, 0, 360, 360}
	brokenImg := newImage(360, 360)
	broken.Draw(brokenImg)
	continuous := NewChart(theme, ChartLine)
	continuous.Title = "GAP"
	continuous.SetLabels("A", "B", "C")
	continuous.AddSeries("SERIES", 100, 100, 100)
	continuous.Rect = broken.Rect
	continuousImg := newImage(360, 360)
	continuous.Draw(continuousImg)
	brokenCount := countNear(brokenImg, theme.Color(ColorDataBlue), 45, 100)
	continuousCount := countNear(continuousImg, theme.Color(ColorDataBlue), 45, 100)
	if brokenCount <= 0 || brokenCount >= continuousCount {
		t.Fatalf("NaN must break the trace: broken=%d continuous=%d", brokenCount, continuousCount)
	}
	broken.SetSelectedIndex(1)
	if !strings.Contains(broken.SummaryText(), "MISSING") {
		t.Fatalf("missing sample summary wrong: %q", broken.SummaryText())
	}

	// Chart types: area adds fill, bar changes plot, sparkline drops axis/times.
	typeChart := NewChart(theme, ChartLine)
	typeChart.Title = "TYPES"
	typeChart.SetLabels("A", "B", "C", "D")
	typeChart.AddSeries("ONE", 40, 80, 30, 90)
	typeChart.AddSeries("TWO", 20, 50, 60, 35)
	typeChart.Rect = Rect{0, 0, 420, 400}
	typeLine := newImage(420, 400)
	typeChart.Draw(typeLine)
	typeChart.Type = ChartArea
	typeArea := newImage(420, 400)
	typeChart.Draw(typeArea)
	if diffPixels(typeLine, typeArea) <= 20 {
		t.Fatalf("area chart must add fill over line chart")
	}
	if countNear(typeArea, theme.Color(ColorDataBlue), 45, 20) <= countNear(typeLine, theme.Color(ColorDataBlue), 45, 20) {
		t.Fatalf("area fill must not reduce series pixels")
	}
	typeChart.Type = ChartBar
	typeBar := newImage(420, 400)
	typeChart.Draw(typeBar)
	if diffPixels(typeLine, typeBar) <= 50 {
		t.Fatalf("bar chart must differ from line chart")
	}
	if countNear(typeBar, theme.Color(ColorDataBlue), 45, 100) <= countNear(typeLine, theme.Color(ColorDataBlue), 45, 100) {
		t.Fatalf("bar chart should paint wider series bars")
	}
	typeChart.Type = ChartSparkline
	typeSpark := newImage(420, 400)
	typeChart.Draw(typeSpark)
	if diffPixels(typeLine, typeSpark) <= 20 {
		t.Fatalf("sparkline must differ from line chart")
	}
	if countNear(typeSpark, theme.Color(ColorMuted), 10, 64) != 0 {
		t.Fatalf("sparkline must not draw axis or bottom time labels")
	}

	// Empty/all-missing data still draws title and NO DATA state.
	empty := NewChart(theme, ChartLine)
	empty.SetLabels("A", "B")
	empty.AddSeries("SERIES", ChartMissing, math.Inf(1))
	empty.Rect = Rect{0, 0, 360, 320}
	emptyImg := newImage(360, 320)
	empty.Draw(emptyImg)
	if empty.SummaryText() != "NO DATA" {
		t.Fatalf("all-missing summary = %q", empty.SummaryText())
	}
	if countNear(emptyImg, theme.Color(ColorMuted), 10, 64) <= 3 {
		t.Fatalf("empty chart must draw NO DATA text")
	}
	zero := NewChart(theme, ChartLine)
	zero.Draw(newImage(10, 10))
	if zero.Rect.W == 0 || zero.Rect.H == 0 {
		t.Fatalf("chart Draw must allocate PreferredSize when Rect is empty")
	}

	// ContainerOn surface, directional shadow, radius, overrides and reduced fallback.
	onTheme := theme.WithContainerMode(ContainerOn)
	onChart := NewChart(onTheme, ChartLine)
	onChart.Title = "LATENCY"
	onChart.SetLabels(labels...)
	onChart.AddSeries("SEARCH", 120, 132, 140, 144)
	onChart.AddSeries("AUTH", 88, 91, 95, 89)
	onChart.Rect = Rect{0, 0, w, h}
	onImg := newImage(w, h)
	onChart.Draw(onImg)
	if a := onImg.NRGBAAt(paddingX, shape.Y+shape.H/2).A; a != 255 {
		t.Fatalf("container-on chart surface must be opaque in fallback, alpha=%d", a)
	}
	shadowBR := alphaOf(onImg, shape.X+shape.W-4, shape.Y+shape.H+5)
	shadowTL := alphaOf(onImg, shape.X-6, shape.Y-6)
	if shadowBR <= 0 || shadowBR <= shadowTL {
		t.Fatalf("chart shadow must be outward directional: br=%d tl=%d", shadowBR, shadowTL)
	}
	assertNoBorder(t, onImg, shape, theme.Color(ColorBorder))

	offMode := ContainerOff
	onChart.SetContainerModeOverride(&offMode)
	offImg := newImage(w, h)
	onChart.Draw(offImg)
	if a := offImg.NRGBAAt(paddingX, shape.Y+shape.H/2).A; a != 0 {
		t.Fatalf("local container off override must omit chart surface, alpha=%d", a)
	}
	onChart.SetContainerModeOverride(nil)

	rounded := NewChart(onTheme, ChartLine)
	rounded.SetLabels("A", "B")
	rounded.AddSeries("S", 1, 2)
	rounded.Rect = Rect{0, 0, 420, 360}
	rShape := (Rect{0, 0, 420, 360}).Inset(CardChrome)
	roundedImg := newImage(420, 360)
	rounded.Draw(roundedImg)
	subtle := RadiusModeSubtle
	rounded.SetRadiusModeOverride(&subtle)
	subtleImg := newImage(420, 360)
	rounded.Draw(subtleImg)
	none := RadiusModeNone
	rounded.SetRadiusModeOverride(&none)
	squareImg := newImage(420, 360)
	rounded.Draw(squareImg)
	corner := func(im *image.NRGBA) int { return alphaOf(im, rShape.X+2, rShape.Y+2) }
	if !(corner(squareImg) > corner(subtleImg) && corner(subtleImg) > corner(roundedImg)) {
		t.Fatalf("chart radius corners wrong: default=%d subtle=%d none=%d",
			corner(roundedImg), corner(subtleImg), corner(squareImg))
	}

	translucent := DefaultTheme().WithBackdropBlurAvailable(true).
		WithSurfaceMode(SurfaceFrosted).WithContainerMode(ContainerOn)
	thin := NewChart(translucent, ChartLine)
	thin.Title = "LATENCY"
	thin.SetLabels("A", "B")
	thin.AddSeries("S", 1, 2)
	thin.Rect = Rect{0, 0, 420, 360}
	thinShape := (Rect{0, 0, 420, 360}).Inset(CardChrome)
	thinPaddingX := thinShape.X + (inset-CardChrome)/2
	thinImg := newImage(420, 360)
	thin.Draw(thinImg)
	baseAlpha := thinImg.NRGBAAt(thinPaddingX, thinShape.Y+thinShape.H/2).A
	if baseAlpha >= 255 {
		t.Fatalf("translucent chart should be see-through, alpha=%d", baseAlpha)
	}
	solid := SurfaceSolid
	thin.SetSurfaceModeOverride(&solid)
	solidImg := newImage(420, 360)
	thin.Draw(solidImg)
	if a := solidImg.NRGBAAt(thinPaddingX, thinShape.Y+thinShape.H/2).A; a != 255 {
		t.Fatalf("chart solid surface override must be opaque, alpha=%d", a)
	}
	thin.SetSurfaceModeOverride(nil)
	reduced := TransparencyReduced
	thin.SetTransparencyOverride(&reduced)
	reducedImg := newImage(420, 360)
	thin.Draw(reducedImg)
	if a := reducedImg.NRGBAAt(thinPaddingX, thinShape.Y+thinShape.H/2).A; a != 255 {
		t.Fatalf("chart reduced transparency override must be opaque, alpha=%d", a)
	}
	reducedTheme := NewChart(translucent.WithReducedTransparency(true), ChartLine)
	reducedTheme.Title = "LATENCY"
	reducedTheme.SetLabels("A", "B")
	reducedTheme.AddSeries("S", 1, 2)
	reducedTheme.Rect = Rect{0, 0, 420, 360}
	reducedThemeImg := newImage(420, 360)
	reducedTheme.Draw(reducedThemeImg)
	if a := reducedThemeImg.NRGBAAt(thinPaddingX, thinShape.Y+thinShape.H/2).A; a != 255 {
		t.Fatalf("WithReducedTransparency must force opaque chart, alpha=%d", a)
	}
}

func TestEmptyStateRendering(t *testing.T) {
	theme := DefaultTheme()
	e := NewEmptyState(theme, "NO FILES", "ADD A FILE TO BEGIN")
	if len(e.Actions) != 0 || e.Icon != EmptyStateIconInbox || e.Tone != StatusNeutral {
		t.Fatalf("empty state defaults wrong: %+v", e)
	}
	if i := e.AddAction("BROWSE", ButtonPrimary); i != 0 {
		t.Fatalf("first AddAction index = %d", i)
	}
	e.AddAction("RETRY", ButtonSecondary)
	if len(e.Actions) != 2 {
		t.Fatalf("action count = %d, want 2", len(e.Actions))
	}
	w, h := e.PreferredSize()
	inset := CardChrome + theme.Density.CardPadding()
	if w < emptyStatePreferredWidth+inset*2 || h <= emptyStateIconSize+inset*2 {
		t.Fatalf("empty state preferred size too small: %dx%d", w, h)
	}
	e.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	e.Draw(img)
	if countNearOpaque(img, theme.Color(ColorText), 30) <= 10 {
		t.Fatalf("empty state title must render text colour")
	}
	if countNearOpaque(img, theme.Color(ColorMuted), 20) <= 4 {
		t.Fatalf("empty state description must render muted colour")
	}
	if countNear(img, theme.Color(ColorAccent), 45, 64) <= 2 {
		t.Fatalf("neutral empty state icon must use accent glyph")
	}
	if countNearOpaque(img, theme.Color(ColorPrimary), 45) <= 40 {
		t.Fatalf("primary empty-state action must draw primary button shape")
	}
	if countNearOpaque(img, theme.Color(ColorOnPrimary), 35) <= 2 {
		t.Fatalf("primary empty-state action must draw onPrimary label")
	}
	shape := (Rect{0, 0, w, h}).Inset(CardChrome)
	assertNoBorder(t, img, shape, theme.Color(ColorBorder))

	// Description lines grow the preferred height and actions are laid out in shapes.
	oneLine := NewEmptyState(theme, "NO FILES", "LINE ONE")
	_, oneH := oneLine.PreferredSize()
	twoLine := NewEmptyState(theme, "NO FILES", "LINE ONE\nLINE TWO")
	_, twoH := twoLine.PreferredSize()
	if twoH <= oneH {
		t.Fatalf("multi-line description height %d must exceed %d", twoH, oneH)
	}
	withAction := NewEmptyState(theme, "NO FILES", "LINE ONE")
	withAction.AddAction("BROWSE", ButtonPrimary)
	twoLine.AddAction("BROWSE", ButtonPrimary)
	if _, wh := withAction.PreferredSize(); wh <= oneH {
		t.Fatalf("action row must grow empty-state height")
	}
	narrow := NewEmptyState(theme, "NO FILES", "CHOOSE AN OPTION")
	narrow.AddAction("ONE", ButtonPrimary)
	narrow.AddAction("TWO", ButtonSecondary)
	narrow.AddAction("THREE", ButtonDanger)
	if nw, _ := narrow.PreferredSize(); nw < emptyStatePreferredWidth+inset*2 {
		t.Fatalf("action row width wrong: %d", nw)
	}
	narrow.Rect = Rect{0, 0, 260, 300}
	narrowImg := newImage(260, 300)
	narrow.Draw(narrowImg)
	if !nonEmpty(narrowImg) {
		t.Fatalf("wrapped empty-state actions must render")
	}

	// Semantic icon tones: success / warning / danger and icon glyph variants.
	for _, tc := range []struct {
		name string
		tone StatusTone
		icon EmptyStateIcon
		want color.NRGBA
	}{
		{"success", StatusSuccess, EmptyStateIconCheck, theme.Color(ColorSuccess)},
		{"warning", StatusWarning, EmptyStateIconAlert, theme.Color(ColorWarning)},
		{"danger", StatusDanger, EmptyStateIconAlert, theme.Color(ColorDanger)},
	} {
		es := NewEmptyState(theme, "STATE", "DESCRIPTION")
		es.Tone = tc.tone
		es.Icon = tc.icon
		ew, eh := es.PreferredSize()
		es.Rect = Rect{0, 0, ew, eh}
		im := newImage(ew, eh)
		es.Draw(im)
		if countNear(im, tc.want, 45, 64) <= 2 {
			t.Fatalf("%s empty state icon must use semantic colour", tc.name)
		}
	}
	search := NewEmptyState(theme, "SEARCH", "")
	search.Icon = EmptyStateIconSearch
	sw, sh := search.PreferredSize()
	search.Rect = Rect{0, 0, sw, sh}
	simg := newImage(sw, sh)
	search.Draw(simg)
	if !nonEmpty(simg) {
		t.Fatalf("search icon must render")
	}

	// ContainerMode: default OFF paints no root shell but keeps content; ON paints surface
	// and directional shadow; local override wins; radius none squares the corners.
	sampleX, sampleY := shape.X+shape.W/2, shape.Y+2
	if a := alphaOf(img, sampleX, sampleY); a != 0 {
		t.Fatalf("container off empty state must not paint root shell, alpha=%d", a)
	}
	onTheme := DefaultTheme().WithContainerMode(ContainerOn)
	on := NewEmptyState(onTheme, "NO FILES", "ADD A FILE TO BEGIN")
	on.AddAction("BROWSE", ButtonPrimary)
	on.Rect = Rect{0, 0, w, h}
	onImg := newImage(w, h)
	on.Draw(onImg)
	if a := alphaOf(onImg, sampleX, sampleY); a != 255 {
		t.Fatalf("container on empty state must paint root surface, alpha=%d", a)
	}
	if countNearOpaque(onImg, onTheme.Color(ColorSurface), 10) <= 100 {
		t.Fatalf("container on empty state must use surface fill")
	}
	shadowBR := alphaOf(onImg, shape.X+shape.W-4, shape.Y+shape.H+5)
	shadowTL := alphaOf(onImg, shape.X-6, shape.Y-6)
	if shadowBR <= 0 || shadowBR <= shadowTL {
		t.Fatalf("empty state shadow must be outward directional: br=%d tl=%d", shadowBR, shadowTL)
	}
	assertNoBorder(t, onImg, shape, onTheme.Color(ColorBorder))
	offMode := ContainerOff
	on.SetContainerModeOverride(&offMode)
	offImg := newImage(w, h)
	on.Draw(offImg)
	if a := alphaOf(offImg, sampleX, sampleY); a != 0 {
		t.Fatalf("local container off override must omit empty-state shell, alpha=%d", a)
	}
	if countNearOpaque(offImg, onTheme.Color(ColorText), 30) <= 10 {
		t.Fatalf("container off empty state must keep content")
	}
	on.SetContainerModeOverride(nil)
	none := RadiusModeNone
	on.SetRadiusModeOverride(&none)
	squareImg := newImage(w, h)
	on.Draw(squareImg)
	if alphaOf(squareImg, shape.X+2, shape.Y+2) <= alphaOf(onImg, shape.X+2, shape.Y+2) {
		t.Fatalf("radius none empty state must square corners")
	}
	on.SetRadiusModeOverride(nil)

	// Local surface/transparency overrides and reduced-transparency fallback.
	translucent := DefaultTheme().WithBackdropBlurAvailable(true).WithContainerMode(ContainerOn).
		WithSurfaceMode(SurfaceUltra)
	te := NewEmptyState(translucent, "NO FILES", "")
	tw, th := te.PreferredSize()
	te.Rect = Rect{0, 0, tw, th}
	tShape := (Rect{0, 0, tw, th}).Inset(CardChrome)
	tsx, tsy := tShape.X+tShape.W/2, tShape.Y+2
	ultraImg := newImage(tw, th)
	te.Draw(ultraImg)
	ultraAlpha := alphaOf(ultraImg, tsx, tsy)
	if ultraAlpha >= 255 || ultraAlpha == 0 {
		t.Fatalf("translucent empty state alpha = %d, want 0<alpha<255", ultraAlpha)
	}
	solid := SurfaceSolid
	te.SetSurfaceModeOverride(&solid)
	solidImg := newImage(tw, th)
	te.Draw(solidImg)
	if alphaOf(solidImg, tsx, tsy) != 255 {
		t.Fatalf("empty state local solid override must be opaque")
	}
	te.SetSurfaceModeOverride(nil)
	reduced := TransparencyReduced
	te.SetTransparencyOverride(&reduced)
	reducedImg := newImage(tw, th)
	te.Draw(reducedImg)
	if alphaOf(reducedImg, tsx, tsy) != 255 {
		t.Fatalf("empty state local reduced transparency must be opaque")
	}
	te.SetTransparencyOverride(nil)
	reducedTheme := NewEmptyState(translucent.WithReducedTransparency(true), "NO FILES", "")
	reducedTheme.Rect = Rect{0, 0, tw, th}
	rtImg := newImage(tw, th)
	reducedTheme.Draw(rtImg)
	if alphaOf(rtImg, tsx, tsy) != 255 {
		t.Fatalf("empty state WithReducedTransparency must be opaque")
	}
}

func TestStatRendering(t *testing.T) {
	theme := DefaultTheme()
	s := NewStat(theme, "TRACKS", "1280")
	if s.TrendTone != StatusNeutral {
		t.Fatalf("stat default trend tone = %v, want neutral", s.TrendTone)
	}
	s.Trend = "+12"
	s.TrendTone = StatusSuccess
	s.Meta = "THIS SCAN"
	s.Footer = "UPDATED 2 MIN AGO"
	w, h := s.PreferredSize()
	inset := CardChrome + theme.Density.CardPadding()
	if w < statPreferredWidth+inset*2 || h <= RolePageTitle.LineHeight()+inset*2 {
		t.Fatalf("stat preferred size too small: %dx%d", w, h)
	}
	s.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	s.Draw(img)
	if countNearOpaque(img, theme.Color(ColorMuted), 20) <= 10 {
		t.Fatalf("stat label/meta/footer must use muted colour")
	}
	if countNearOpaque(img, theme.Color(ColorText), 25) <= 20 {
		t.Fatalf("stat value must use text colour")
	}
	if countNearOpaque(img, theme.Color(ColorSuccess), 35) <= 2 {
		t.Fatalf("success trend must use success text colour")
	}
	if countNearOpaque(img, theme.Color(ColorSuccessSoft), 8) <= 20 {
		t.Fatalf("success trend pill must use successSoft fill")
	}
	shape := (Rect{0, 0, w, h}).Inset(CardChrome)
	assertNoBorder(t, img, shape, theme.Color(ColorBorder))

	// Layout grows with optional sections.
	plain := NewStat(theme, "TRACKS", "1280")
	_, plainH := plain.PreferredSize()
	if h <= plainH {
		t.Fatalf("stat optional sections must grow height: %d <= %d", h, plainH)
	}
	metaOnly := NewStat(theme, "TRACKS", "1280")
	metaOnly.Meta = "THIS SCAN"
	_, metaH := metaOnly.PreferredSize()
	footerOnly := NewStat(theme, "TRACKS", "1280")
	footerOnly.Footer = "UPDATED"
	_, footerH := footerOnly.PreferredSize()
	if metaH <= plainH || footerH <= plainH || metaOnly.Meta == "" {
		t.Fatalf("stat meta/footer heights wrong: plain=%d meta=%d footer=%d", plainH, metaH, footerH)
	}

	// Trend tones.
	for _, tc := range []struct {
		name     string
		tone     StatusTone
		wantText color.NRGBA
		wantSoft color.NRGBA
	}{
		{"neutral", StatusNeutral, theme.Color(ColorText), theme.Color(ColorSoft)},
		{"success", StatusSuccess, theme.Color(ColorSuccess), theme.Color(ColorSuccessSoft)},
		{"warning", StatusWarning, theme.Color(ColorWarning), theme.Color(ColorWarningSoft)},
		{"danger", StatusDanger, theme.Color(ColorDanger), theme.Color(ColorDangerSoft)},
	} {
		st := NewStat(theme, "LABEL", "42")
		st.Trend = "TREND"
		st.TrendTone = tc.tone
		sw, sh := st.PreferredSize()
		st.Rect = Rect{0, 0, sw, sh}
		im := newImage(sw, sh)
		st.Draw(im)
		if countNear(im, tc.wantText, 35, 64) <= 2 {
			t.Fatalf("%s stat trend must use semantic text", tc.name)
		}
		if countNearOpaque(im, tc.wantSoft, 8) <= 20 {
			t.Fatalf("%s stat trend pill must use soft fill", tc.name)
		}
	}

	// ContainerMode OFF/ON, local override, shadow and radius.
	sampleX, sampleY := shape.X+shape.W/2, shape.Y+2
	if alphaOf(img, sampleX, sampleY) != 0 {
		t.Fatalf("container off stat must not paint root shell")
	}
	onTheme := DefaultTheme().WithContainerMode(ContainerOn)
	on := NewStat(onTheme, "TRACKS", "1280")
	on.Trend = "+12"
	on.TrendTone = StatusSuccess
	on.Meta = "THIS SCAN"
	on.Footer = "UPDATED"
	on.Rect = Rect{0, 0, w, h}
	onImg := newImage(w, h)
	on.Draw(onImg)
	if alphaOf(onImg, sampleX, sampleY) != 255 {
		t.Fatalf("container on stat must paint root surface")
	}
	if countNearOpaque(onImg, onTheme.Color(ColorSurface), 10) <= 100 {
		t.Fatalf("container on stat must use surface fill")
	}
	shadowBR := alphaOf(onImg, shape.X+shape.W-4, shape.Y+shape.H+5)
	shadowTL := alphaOf(onImg, shape.X-6, shape.Y-6)
	if shadowBR <= 0 || shadowBR <= shadowTL {
		t.Fatalf("stat shadow must be outward directional: br=%d tl=%d", shadowBR, shadowTL)
	}
	offMode := ContainerOff
	on.SetContainerModeOverride(&offMode)
	offImg := newImage(w, h)
	on.Draw(offImg)
	if alphaOf(offImg, sampleX, sampleY) != 0 {
		t.Fatalf("local container off override must omit stat shell")
	}
	if countNearOpaque(offImg, onTheme.Color(ColorText), 25) <= 20 {
		t.Fatalf("container off stat must keep value text")
	}
	on.SetContainerModeOverride(nil)
	none := RadiusModeNone
	on.SetRadiusModeOverride(&none)
	squareImg := newImage(w, h)
	on.Draw(squareImg)
	if alphaOf(squareImg, shape.X+2, shape.Y+2) <= alphaOf(onImg, shape.X+2, shape.Y+2) {
		t.Fatalf("radius none stat must square corners")
	}
	on.SetRadiusModeOverride(nil)

	// Local overrides and reduced fallback.
	translucent := DefaultTheme().WithBackdropBlurAvailable(true).WithContainerMode(ContainerOn).
		WithSurfaceMode(SurfaceUltra)
	ts := NewStat(translucent, "TRACKS", "1280")
	tw, th := ts.PreferredSize()
	ts.Rect = Rect{0, 0, tw, th}
	tShape := (Rect{0, 0, tw, th}).Inset(CardChrome)
	tsx, tsy := tShape.X+tShape.W/2, tShape.Y+2
	ultraImg := newImage(tw, th)
	ts.Draw(ultraImg)
	ultraAlpha := alphaOf(ultraImg, tsx, tsy)
	if ultraAlpha >= 255 || ultraAlpha == 0 {
		t.Fatalf("translucent stat alpha = %d, want 0<alpha<255", ultraAlpha)
	}
	solid := SurfaceSolid
	ts.SetSurfaceModeOverride(&solid)
	solidImg := newImage(tw, th)
	ts.Draw(solidImg)
	if alphaOf(solidImg, tsx, tsy) != 255 {
		t.Fatalf("stat local solid override must be opaque")
	}
	ts.SetSurfaceModeOverride(nil)
	reduced := TransparencyReduced
	ts.SetTransparencyOverride(&reduced)
	reducedImg := newImage(tw, th)
	ts.Draw(reducedImg)
	if alphaOf(reducedImg, tsx, tsy) != 255 {
		t.Fatalf("stat local reduced transparency must be opaque")
	}
	ts.SetTransparencyOverride(nil)
	reducedTheme := NewStat(translucent.WithReducedTransparency(true), "TRACKS", "1280")
	reducedTheme.Rect = Rect{0, 0, tw, th}
	rtImg := newImage(tw, th)
	reducedTheme.Draw(rtImg)
	if alphaOf(rtImg, tsx, tsy) != 255 {
		t.Fatalf("stat WithReducedTransparency must be opaque")
	}
}

func TestSummaryRendering(t *testing.T) {
	theme := DefaultTheme()
	s := NewSummary(theme, "SCAN SUMMARY")
	if s.ItemCount() != 0 || len(s.Items) != 0 {
		t.Fatalf("new summary must start empty")
	}
	s.Note = "JUST NOW"
	if i := s.AddItem("IMPORTED", "128"); i != 0 {
		t.Fatalf("first AddItem index = %d", i)
	}
	s.AddItemWithMeta("SKIPPED", "3", "UNREADABLE", StatusWarning)
	s.AddItemWithMeta("FAILED", "1", "PERMISSION", StatusDanger)
	s.AddItemWithMeta("DONE", "99", "", StatusSuccess)
	if s.ItemCount() != 4 || len(s.Items) != 4 {
		t.Fatalf("summary item count wrong: %d", s.ItemCount())
	}
	w, h := s.PreferredSize()
	inset := CardChrome + theme.Density.CardPadding()
	if w < summaryPreferredWidth+inset*2 || h <= inset*2 {
		t.Fatalf("summary preferred size too small: %dx%d", w, h)
	}
	s.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	s.Draw(img)
	if countNearOpaque(img, theme.Color(ColorText), 25) <= 10 {
		t.Fatalf("summary title/value must render text colour")
	}
	if countNearOpaque(img, theme.Color(ColorMuted), 20) <= 10 {
		t.Fatalf("summary note/keys/meta must render muted colour")
	}
	if countNearOpaque(img, theme.Color(ColorWarning), 35) <= 1 {
		t.Fatalf("warning summary value must use warning colour")
	}
	if countNearOpaque(img, theme.Color(ColorDanger), 35) <= 1 {
		t.Fatalf("danger summary value must use danger colour")
	}
	if countNearOpaque(img, theme.Color(ColorSuccess), 35) <= 1 {
		t.Fatalf("success summary value must use success colour")
	}
	shape := (Rect{0, 0, w, h}).Inset(CardChrome)
	assertNoBorder(t, img, shape, theme.Color(ColorBorder))

	// Item rows are laid out as flat soft key/value rows; meta grows item height.
	row0 := s.ItemBounds(0)
	row1 := s.ItemBounds(1)
	if row0.W != w-inset*2 || row0.H <= 0 || row1.Y <= row0.Y+row0.H {
		t.Fatalf("summary item bounds wrong: row0=%+v row1=%+v", row0, row1)
	}
	if row1.H <= row0.H {
		t.Fatalf("meta item height %d must exceed plain item height %d", row1.H, row0.H)
	}
	if s.ItemBounds(-1) != (Rect{}) || s.ItemBounds(99) != (Rect{}) {
		t.Fatalf("out-of-range ItemBounds must be empty")
	}
	sample := img.NRGBAAt(row0.X+20, row0.Y+summaryItemPaddingV-4)
	if sample.A != 255 || !near(sample, theme.Color(ColorSoft), 8) {
		t.Fatalf("summary item row fill wrong: %+v want %+v", sample, theme.Color(ColorSoft))
	}
	// Title + note header wraps when width is tight and pushes item rows down.
	wrap := NewSummary(theme, "LONG SCAN SUMMARY TITLE")
	wrap.Note = "A VERY LONG NOTE THAT WILL WRAP"
	wrap.AddItem("KEY", "VALUE")
	wrap.Rect = Rect{0, 0, 300, 400}
	narrowRowY := wrap.ItemBounds(0).Y
	wrap.Rect = Rect{0, 0, 800, 400}
	wideRowY := wrap.ItemBounds(0).Y
	if narrowRowY <= wideRowY {
		t.Fatalf("summary wrapped header must push rows down: narrow=%d wide=%d", narrowRowY, wideRowY)
	}

	// ContainerMode OFF/ON, local override, shadow and radius.
	sampleX, sampleY := shape.X+shape.W/2, shape.Y+2
	if alphaOf(img, sampleX, sampleY) != 0 {
		t.Fatalf("container off summary must not paint root shell")
	}
	onTheme := DefaultTheme().WithContainerMode(ContainerOn)
	on := NewSummary(onTheme, "SCAN SUMMARY")
	on.Note = "JUST NOW"
	on.AddItem("IMPORTED", "128")
	on.AddItemWithMeta("SKIPPED", "3", "UNREADABLE", StatusWarning)
	on.Rect = Rect{0, 0, w, h}
	onImg := newImage(w, h)
	on.Draw(onImg)
	if alphaOf(onImg, sampleX, sampleY) != 255 {
		t.Fatalf("container on summary must paint root surface")
	}
	if countNearOpaque(onImg, onTheme.Color(ColorSurface), 10) <= 100 {
		t.Fatalf("container on summary must use surface fill")
	}
	shadowBR := alphaOf(onImg, shape.X+shape.W-4, shape.Y+shape.H+5)
	shadowTL := alphaOf(onImg, shape.X-6, shape.Y-6)
	if shadowBR <= 0 || shadowBR <= shadowTL {
		t.Fatalf("summary shadow must be outward directional: br=%d tl=%d", shadowBR, shadowTL)
	}
	offMode := ContainerOff
	on.SetContainerModeOverride(&offMode)
	offImg := newImage(w, h)
	on.Draw(offImg)
	if alphaOf(offImg, sampleX, sampleY) != 0 {
		t.Fatalf("local container off override must omit summary shell")
	}
	if countNearOpaque(offImg, onTheme.Color(ColorText), 25) <= 10 {
		t.Fatalf("container off summary must keep content")
	}
	if row := on.ItemBounds(0); row.W <= 0 {
		t.Fatalf("container off summary must keep item layout")
	}
	on.SetContainerModeOverride(nil)
	none := RadiusModeNone
	on.SetRadiusModeOverride(&none)
	squareImg := newImage(w, h)
	on.Draw(squareImg)
	if alphaOf(squareImg, shape.X+2, shape.Y+2) <= alphaOf(onImg, shape.X+2, shape.Y+2) {
		t.Fatalf("radius none summary must square corners")
	}
	on.SetRadiusModeOverride(nil)

	// Local overrides and reduced fallback.
	translucent := DefaultTheme().WithBackdropBlurAvailable(true).WithContainerMode(ContainerOn).
		WithSurfaceMode(SurfaceUltra)
	ts := NewSummary(translucent, "SCAN SUMMARY")
	ts.AddItem("IMPORTED", "128")
	tw, th := ts.PreferredSize()
	ts.Rect = Rect{0, 0, tw, th}
	tShape := (Rect{0, 0, tw, th}).Inset(CardChrome)
	tsx, tsy := tShape.X+tShape.W/2, tShape.Y+2
	ultraImg := newImage(tw, th)
	ts.Draw(ultraImg)
	ultraAlpha := alphaOf(ultraImg, tsx, tsy)
	if ultraAlpha >= 255 || ultraAlpha == 0 {
		t.Fatalf("translucent summary alpha = %d, want 0<alpha<255", ultraAlpha)
	}
	solid := SurfaceSolid
	ts.SetSurfaceModeOverride(&solid)
	solidImg := newImage(tw, th)
	ts.Draw(solidImg)
	if alphaOf(solidImg, tsx, tsy) != 255 {
		t.Fatalf("summary local solid override must be opaque")
	}
	ts.SetSurfaceModeOverride(nil)
	reduced := TransparencyReduced
	ts.SetTransparencyOverride(&reduced)
	reducedImg := newImage(tw, th)
	ts.Draw(reducedImg)
	if alphaOf(reducedImg, tsx, tsy) != 255 {
		t.Fatalf("summary local reduced transparency must be opaque")
	}
	ts.SetTransparencyOverride(nil)
	reducedTheme := NewSummary(translucent.WithReducedTransparency(true), "SCAN SUMMARY")
	reducedTheme.AddItem("IMPORTED", "128")
	reducedTheme.Rect = Rect{0, 0, tw, th}
	rtImg := newImage(tw, th)
	reducedTheme.Draw(rtImg)
	if alphaOf(rtImg, tsx, tsy) != 255 {
		t.Fatalf("summary WithReducedTransparency must be opaque")
	}
}

func TestPathListEditorRendering(t *testing.T) {
	theme := DefaultTheme()
	ed := NewPathListEditor(theme)
	if ed.EditingIndex != -1 || ed.RemovingIndex != -1 || ed.HoverIndex != -1 ||
		ed.EnterProgress != 1 || ed.EditProgress != 1 || ed.RemoveProgress != 1 ||
		ed.ErrorProgress != 0 || ed.ErrorVisible || ed.Adding || ed.Editing || ed.Removing {
		t.Fatalf("path editor defaults wrong: %+v", ed)
	}
	if !ed.EmptyVisible() || ed.ItemCount() != 0 {
		t.Fatalf("new path editor must be empty and visible")
	}
	if ed.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("path editor container default must be ContainerOff")
	}
	w, h := ed.PreferredSize()
	inset := CardChrome + theme.Density.CardPadding()
	if w < pathEditorMinWidth+inset*2 || h <= inset*2 {
		t.Fatalf("path editor preferred size too small: %dx%d", w, h)
	}
	ed.Rect = Rect{0, 0, w, h}
	emptyImg := newImage(w, h)
	ed.Draw(emptyImg)
	if countNearOpaque(emptyImg, theme.Color(ColorText), 25) <= 10 {
		t.Fatalf("path editor header/empty title must render text")
	}
	if countNearOpaque(emptyImg, theme.Color(ColorMuted), 20) <= 5 {
		t.Fatalf("path editor count/empty description must render muted")
	}
	softPixels := 0
	b := emptyImg.Bounds()
	for y := b.Min.Y; y < b.Max.Y; y++ {
		for x := b.Min.X; x < b.Max.X; x++ {
			c := emptyImg.NRGBAAt(x, y)
			if c.A >= 200 && near(c, theme.Color(ColorSoft), 8) {
				softPixels++
			}
		}
	}
	if softPixels <= 100 {
		t.Fatalf("path editor empty state/count must use flat soft fill")
	}
	emptyBounds := ed.EmptyBounds()
	if emptyBounds.W <= 0 || emptyBounds.H <= 0 {
		t.Fatalf("empty bounds missing: %+v", emptyBounds)
	}
	addBtn := ed.AddButtonBounds()
	if addBtn.W <= 0 || addBtn.H <= 0 {
		t.Fatalf("add button bounds missing: %+v", addBtn)
	}
	if countNearOpaque(emptyImg, theme.Color(ColorPrimary), 45) <= 40 {
		t.Fatalf("add button must draw primary shape")
	}
	if countNearOpaque(emptyImg, theme.Color(ColorOnPrimary), 35) <= 2 {
		t.Fatalf("add button must draw onPrimary label")
	}
	shape := (Rect{0, 0, w, h}).Inset(CardChrome)

	// Blank add shows the error state with a transition progress field.
	if ed.Add("   ") {
		t.Fatalf("blank path must be rejected")
	}
	if !ed.ErrorVisible || ed.ErrorMessage != pathEditorDefaultEmptyError || ed.ErrorProgress != 1 {
		t.Fatalf("blank add error state wrong: visible=%v msg=%q progress=%v",
			ed.ErrorVisible, ed.ErrorMessage, ed.ErrorProgress)
	}
	if _, eh := ed.PreferredSize(); eh <= h {
		t.Fatalf("error line must grow the preferred height")
	}
	errImg := newImage(w, h)
	ed.Draw(errImg)
	if countNearOpaque(errImg, theme.Color(ColorDanger), 35) <= 2 {
		t.Fatalf("error message must use danger colour")
	}
	if diffPixels(emptyImg, errImg) <= 20 {
		t.Fatalf("error state must change the render")
	}
	ed.SetErrorProgress(0.5)
	halfErr := newImage(w, h)
	ed.Draw(halfErr)
	if diffPixels(errImg, halfErr) <= 10 {
		t.Fatalf("error progress must change the render")
	}
	ed.SetErrorProgress(0)
	if ed.ErrorVisible || ed.ErrorMessage != "" || ed.ErrorProgress != 0 {
		t.Fatalf("zero error progress must clear the error state")
	}

	// Add and SubmitAdd manage items, buffers and the Adding/EnterProgress fields.
	if !ed.Add("/data/library") {
		t.Fatalf("Add trimmed path failed")
	}
	if ed.ItemCount() != 1 || ed.Items[0] != "/data/library" || ed.EmptyVisible() {
		t.Fatalf("added item bookkeeping wrong: %+v", ed)
	}
	if !ed.Adding || ed.EnterProgress != 1 {
		t.Fatalf("normal Add must mark Adding at settled progress: adding=%v progress=%v",
			ed.Adding, ed.EnterProgress)
	}
	ed.Input = "  /mnt/archive  "
	if !ed.SubmitAdd() || ed.Input != "" || ed.ItemCount() != 2 || ed.Items[1] != "/mnt/archive" {
		t.Fatalf("SubmitAdd must append trimmed input and clear buffer: %+v", ed)
	}
	if ed.CountText() != "2 ITEMS" {
		t.Fatalf("count text = %q", ed.CountText())
	}
	ed.FinishTransitions()
	if ed.Adding || ed.EnterProgress != 1 {
		t.Fatalf("FinishTransitions must settle enter state")
	}
	rowBounds := ed.RowBounds(0)
	if rowBounds.W <= 0 || rowBounds.H != ed.rowHeight() {
		t.Fatalf("row bounds wrong: %+v", rowBounds)
	}
	editBtn := ed.EditButtonBounds(0)
	removeBtn := ed.RemoveButtonBounds(0)
	if editBtn.W <= 0 || removeBtn.W <= 0 || removeBtn.X <= editBtn.X {
		t.Fatalf("row action button bounds wrong: edit=%+v remove=%+v", editBtn, removeBtn)
	}
	if ed.RowBounds(-1) != (Rect{}) || ed.RowBounds(5) != (Rect{}) {
		t.Fatalf("out-of-range row bounds must be empty")
	}
	baseRow := newImage(w, h)
	ed.Draw(baseRow)
	if countNearOpaque(baseRow, theme.Color(ColorText), 25) <= 10 {
		t.Fatalf("row values must render text colour")
	}
	if countNearOpaque(baseRow, theme.Color(ColorDanger), 35) <= 2 {
		t.Fatalf("remove button must use danger text")
	}
	ed.HoverIndex = 0
	hoverImg := newImage(w, h)
	ed.Draw(hoverImg)
	if diffPixels(baseRow, hoverImg) <= 20 {
		t.Fatalf("row hover must change fill")
	}
	ed.HoverIndex = -1
	ed.Adding = true
	ed.SetEnterProgress(0.5)
	if ed.EnterProgress != 0.5 || !ed.Adding {
		t.Fatalf("enter progress state wrong: %+v", ed)
	}
	enterImg := newImage(w, h)
	ed.Draw(enterImg)
	if diffPixels(baseRow, enterImg) <= 20 {
		t.Fatalf("enter progress must change the entering row render")
	}
	ed.SetEnterProgress(1)
	if ed.Adding || ed.EnterProgress != 1 {
		t.Fatalf("completed enter progress must clear Adding")
	}

	// Inline editing: state fields, input buffer, edit progress, invalid blank rejection.
	if !ed.StartEdit(1) {
		t.Fatalf("StartEdit(1) failed")
	}
	if !ed.Editing || !ed.IsEditing() || ed.EditingIndex != 1 ||
		ed.EditBuffer != "/mnt/archive" || ed.EditProgress != 1 || ed.EditInvalid {
		t.Fatalf("StartEdit state wrong: %+v", ed)
	}
	inputRect := ed.EditInputBounds()
	saveRect := ed.SaveButtonBounds()
	cancelRect := ed.CancelButtonBounds()
	if inputRect.W <= 0 || saveRect.W <= 0 || cancelRect.W <= 0 {
		t.Fatalf("edit bounds missing: input=%+v save=%+v cancel=%+v", inputRect, saveRect, cancelRect)
	}
	if ed.StartEdit(99) {
		t.Fatalf("StartEdit out of range must fail")
	}
	editImg := newImage(w, h)
	ed.Draw(editImg)
	if diffPixels(baseRow, editImg) <= 100 {
		t.Fatalf("editing row must differ from view row")
	}
	ed.SetEditProgress(0.5)
	halfEdit := newImage(w, h)
	ed.Draw(halfEdit)
	if diffPixels(editImg, halfEdit) <= 5 {
		t.Fatalf("edit progress must change row fill/shadow")
	}
	ed.SetEditProgress(1)
	ed.EditBuffer = "   "
	if ed.CommitEdit() {
		t.Fatalf("blank edit must be rejected")
	}
	if !ed.EditInvalid || !ed.Editing || !ed.ErrorVisible || ed.ErrorMessage != pathEditorDefaultEmptyError {
		t.Fatalf("blank edit invalid state wrong: %+v", ed)
	}
	invalidImg := newImage(w, h)
	ed.Draw(invalidImg)
	if countNearOpaque(invalidImg, theme.Color(ColorDangerSoft), 8) <= 20 {
		t.Fatalf("invalid edit input must use dangerSoft fill")
	}
	ed.CancelEdit()
	if ed.Editing || ed.EditingIndex != -1 || ed.EditBuffer != "" || ed.EditInvalid {
		t.Fatalf("CancelEdit must reset edit state: %+v", ed)
	}
	if ed.ErrorVisible {
		t.Fatalf("cancelling a rejected edit must clear its error")
	}
	if !ed.StartEdit(0) {
		t.Fatalf("StartEdit(0) failed")
	}
	ed.EditBuffer = "  /data/new  "
	if !ed.CommitEdit() {
		t.Fatalf("CommitEdit failed")
	}
	if ed.Items[0] != "/data/new" || ed.Editing || ed.EditingIndex != -1 || ed.EditProgress != 1 {
		t.Fatalf("commit edit state wrong: %+v", ed)
	}

	// Removing keeps a leaving snapshot; RemoveProgress drives the leaving row.
	if !ed.Remove(1) {
		t.Fatalf("Remove(1) failed")
	}
	if ed.ItemCount() != 1 || ed.Items[0] != "/data/new" {
		t.Fatalf("remove item bookkeeping wrong: %+v", ed.Items)
	}
	if !ed.Removing || ed.RemovingIndex != 1 || ed.RemovingValue != "/mnt/archive" || ed.RemoveProgress != 1 {
		t.Fatalf("remove snapshot state wrong: %+v", ed)
	}
	if ed.EmptyVisible() {
		t.Fatalf("non-empty editor must not show empty state")
	}
	noLeaving := newImage(w, h)
	ed.Draw(noLeaving)
	ed.SetRemoveProgress(0.5)
	if !ed.Removing || ed.RemoveProgress != 0.5 {
		t.Fatalf("remove progress state wrong: %+v", ed)
	}
	leavingImg := newImage(w, h)
	ed.Draw(leavingImg)
	if diffPixels(noLeaving, leavingImg) <= 20 {
		t.Fatalf("leaving row transition must change the render")
	}
	ed.SetRemoveProgress(1)
	if ed.Removing || ed.RemovingIndex != -1 || ed.RemovingValue != "" || ed.RemoveProgress != 1 {
		t.Fatalf("completed remove progress must clear leaving state: %+v", ed)
	}
	if !ed.Remove(0) {
		t.Fatalf("Remove(0) failed")
	}
	if len(ed.Items) != 0 || !ed.EmptyVisible() {
		t.Fatalf("removing the last item must show empty state")
	}
	ed.FinishTransitions()

	// SetItems cleans values and resets transient state.
	seeded := NewPathListEditorWithItems(theme, []string{" /a ", "", "   ", "/b"})
	if seeded.ItemCount() != 2 || seeded.Items[0] != "/a" || seeded.Items[1] != "/b" {
		t.Fatalf("seeded items cleaning wrong: %+v", seeded.Items)
	}
	seeded.Input = "/c"
	if !seeded.SubmitAdd() || seeded.ItemCount() != 3 {
		t.Fatalf("seeded SubmitAdd failed")
	}
	seeded.StartEdit(0)
	seeded.SetItems([]string{" /x ", "/y"})
	if seeded.ItemCount() != 2 || seeded.Items[0] != "/x" || seeded.Editing || seeded.Adding {
		t.Fatalf("SetItems must clean and reset transitions: %+v", seeded)
	}

	// Disabled dims the whole editor and blocks mutation helpers.
	disabled := NewPathListEditorWithItems(theme, []string{"/a"})
	disabled.Disabled = true
	dw, dh := disabled.PreferredSize()
	disabled.Rect = Rect{0, 0, dw, dh}
	disImg := newImage(dw, dh)
	disabled.Draw(disImg)
	if a := maxAlpha(disImg); a <= 50 || a > 150 {
		t.Fatalf("disabled path editor alpha out of range: %d", a)
	}
	if disabled.Add("/b") || disabled.StartEdit(0) || disabled.Remove(0) {
		t.Fatalf("disabled path editor must block mutations")
	}
	if disabled.ItemCount() != 1 || disabled.Editing || disabled.Removing {
		t.Fatalf("disabled mutation guards changed state: %+v", disabled)
	}

	// ContainerMode OFF/ON, local override, directional shadow, radius and local overrides.
	sampleX, sampleY := shape.X+shape.W/2, shape.Y+2
	if alphaOf(emptyImg, sampleX, sampleY) != 0 {
		t.Fatalf("container off path editor must not paint root shell")
	}
	onTheme := DefaultTheme().WithContainerMode(ContainerOn)
	onEd := NewPathListEditorWithItems(onTheme, []string{"/a", "/b"})
	ow, oh := onEd.PreferredSize()
	onEd.Rect = Rect{0, 0, ow, oh}
	onShape := (Rect{0, 0, ow, oh}).Inset(CardChrome)
	onSampleX, onSampleY := onShape.X+onShape.W/2, onShape.Y+2
	onImg := newImage(ow, oh)
	onEd.Draw(onImg)
	if alphaOf(onImg, onSampleX, onSampleY) != 255 {
		t.Fatalf("container on path editor must paint root surface")
	}
	if countNearOpaque(onImg, onTheme.Color(ColorSurface), 10) <= 100 {
		t.Fatalf("container on path editor must use surface fill")
	}
	shadowBR := alphaOf(onImg, onShape.X+onShape.W-4, onShape.Y+onShape.H+5)
	shadowTL := alphaOf(onImg, onShape.X-6, onShape.Y-6)
	if shadowBR <= 0 || shadowBR <= shadowTL {
		t.Fatalf("path editor shadow must be outward directional: br=%d tl=%d", shadowBR, shadowTL)
	}
	assertNoBorder(t, onImg, onShape, onTheme.Color(ColorBorder))
	offMode := ContainerOff
	onEd.SetContainerModeOverride(&offMode)
	offImg := newImage(ow, oh)
	onEd.Draw(offImg)
	if alphaOf(offImg, onSampleX, onSampleY) != 0 {
		t.Fatalf("local container off override must omit path editor shell")
	}
	if countNearOpaque(offImg, onTheme.Color(ColorText), 25) <= 10 {
		t.Fatalf("container off path editor must keep rows and controls")
	}
	onEd.SetContainerModeOverride(nil)
	none := RadiusModeNone
	onEd.SetRadiusModeOverride(&none)
	squareImg := newImage(ow, oh)
	onEd.Draw(squareImg)
	if alphaOf(squareImg, onShape.X+2, onShape.Y+2) <= alphaOf(onImg, onShape.X+2, onShape.Y+2) {
		t.Fatalf("radius none path editor must square corners")
	}
	onEd.SetRadiusModeOverride(nil)

	// Local surface/transparency overrides and reduced fallback.
	translucent := DefaultTheme().WithBackdropBlurAvailable(true).WithContainerMode(ContainerOn).
		WithSurfaceMode(SurfaceUltra)
	thin := NewPathListEditorWithItems(translucent, []string{"/a"})
	tw, th := thin.PreferredSize()
	thin.Rect = Rect{0, 0, tw, th}
	tShape := (Rect{0, 0, tw, th}).Inset(CardChrome)
	tsx, tsy := tShape.X+tShape.W/2, tShape.Y+2
	ultraImg := newImage(tw, th)
	thin.Draw(ultraImg)
	ultraAlpha := alphaOf(ultraImg, tsx, tsy)
	if ultraAlpha >= 255 || ultraAlpha == 0 {
		t.Fatalf("translucent path editor alpha = %d, want 0<alpha<255", ultraAlpha)
	}
	solid := SurfaceSolid
	thin.SetSurfaceModeOverride(&solid)
	solidImg := newImage(tw, th)
	thin.Draw(solidImg)
	if alphaOf(solidImg, tsx, tsy) != 255 {
		t.Fatalf("path editor local solid override must be opaque")
	}
	thin.SetSurfaceModeOverride(nil)
	reduced := TransparencyReduced
	thin.SetTransparencyOverride(&reduced)
	reducedImg := newImage(tw, th)
	thin.Draw(reducedImg)
	if alphaOf(reducedImg, tsx, tsy) != 255 {
		t.Fatalf("path editor local reduced transparency must be opaque")
	}
	thin.SetTransparencyOverride(nil)
	reducedTheme := NewPathListEditorWithItems(translucent.WithReducedTransparency(true), []string{"/a"})
	reducedTheme.Rect = Rect{0, 0, tw, th}
	rtImg := newImage(tw, th)
	reducedTheme.Draw(rtImg)
	if alphaOf(rtImg, tsx, tsy) != 255 {
		t.Fatalf("path editor WithReducedTransparency must be opaque")
	}

	// Interior rows use flat fills only on translucent hosts (no stacked glass blur/wash).
	flatEd := NewPathListEditorWithItems(
		DefaultTheme().WithBackdropBlurAvailable(true).WithSurfaceMode(SurfaceFrosted),
		[]string{"/flat"})
	fw, fh := flatEd.PreferredSize()
	flatEd.Rect = Rect{0, 0, fw, fh}
	flatImg := newImage(fw, fh)
	flatEd.Draw(flatImg)
	flatRow := flatEd.RowBounds(0)
	flatStyle := flatEd.ResolveSurfaceStyle()
	wantRow := WithAlpha(flatEd.Color(ColorSoft), flatStyle.SoftOpacity)
	gotRow := flatImg.NRGBAAt(flatRow.X+24, flatRow.Y+2)
	if !near(gotRow, wantRow, 2) {
		t.Fatalf("row fill must be flat soft colour: got %+v want %+v", gotRow, wantRow)
	}
	if d := int(gotRow.A) - int(wantRow.A); d < -1 || d > 1 {
		t.Fatalf("row alpha must be flat soft opacity without blur: got %d want %d", gotRow.A, wantRow.A)
	}

	// Reduced motion skips transitions while keeping state and content.
	reducedMotion := NewPathListEditor(DefaultTheme().WithReducedMotion(true))
	if !reducedMotion.Add("/a") {
		t.Fatalf("reduced Add failed")
	}
	if reducedMotion.Adding || reducedMotion.EnterProgress != 1 {
		t.Fatalf("reduced Add must settle enter state: %+v", reducedMotion)
	}
	if !reducedMotion.StartEdit(0) {
		t.Fatalf("reduced StartEdit failed")
	}
	if !reducedMotion.Editing || reducedMotion.EditProgress != 1 {
		t.Fatalf("reduced StartEdit must settle edit progress")
	}
	if !reducedMotion.CommitEdit() {
		t.Fatalf("reduced CommitEdit failed")
	}
	if !reducedMotion.Add("/b") {
		t.Fatalf("reduced second Add failed")
	}
	if !reducedMotion.Remove(1) {
		t.Fatalf("reduced Remove failed")
	}
	if reducedMotion.Removing || reducedMotion.RemoveProgress != 1 || reducedMotion.RemovingValue != "" {
		t.Fatalf("reduced Remove must skip leaving transition: %+v", reducedMotion)
	}
	if reducedMotion.Add("   ") {
		t.Fatalf("reduced blank Add must be rejected")
	}
	if !reducedMotion.ErrorVisible || reducedMotion.ErrorProgress != 1 {
		t.Fatalf("reduced error state wrong: %+v", reducedMotion)
	}
	if rw, rh := reducedMotion.PreferredSize(); rw <= 0 || rh <= 0 {
		t.Fatalf("reduced path editor preferred size wrong")
	}
	reducedMotion.Rect = Rect{}
	reducedMotion.Draw(newImage(10, 10))
	if reducedMotion.Rect.W == 0 || reducedMotion.Rect.H == 0 {
		t.Fatalf("path editor Draw must allocate PreferredSize when Rect is empty")
	}
}

func TestDetailHeaderRendering(t *testing.T) {
	theme := DefaultTheme()
	d := NewDetailHeader(theme, "COASTAL LIGHT", "FOUR ORIGINAL PIECES AND SYNCED POEMS.")
	d.Eyebrow = "ALBUM"
	d.SetMeta("2026", "4 TRACKS")
	d.AddAction("PLAY ALL", ButtonPrimary)
	d.AddAction("SHARE", ButtonSecondary)
	if d.EffectiveContainerMode() != ContainerOff || d.ActionCount() != 2 || d.MetaCount() != 2 {
		t.Fatalf("detail header setup wrong: %+v", d)
	}
	inset := CardChrome + theme.Density.CardPadding()
	w, h := d.PreferredSize()
	if w != detailPreferredInnerWidth+inset*2 {
		t.Fatalf("detail header preferred width = %d, want %d", w, detailPreferredInnerWidth+inset*2)
	}
	if h < detailCoverSize+inset*2 {
		t.Fatalf("detail header preferred height too small: %d", h)
	}
	if d.IsStackedLayout() {
		t.Fatalf("preferred width should use the wide layout")
	}
	d.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	d.Draw(img)
	cover := d.CoverBounds()
	content := d.ContentBounds()
	if cover.W != detailCoverSize || cover.H != detailCoverSize {
		t.Fatalf("wide cover bounds wrong: %+v", cover)
	}
	if content.W <= 0 || content.X <= cover.X+cover.W {
		t.Fatalf("wide content bounds wrong: %+v", content)
	}
	if countNearOpaque(img, theme.Color(ColorText), 30) <= 20 {
		t.Fatalf("detail header title must render text colour")
	}
	if countNearOpaque(img, theme.Color(ColorMuted), 20) <= 10 {
		t.Fatalf("detail header eyebrow/description/meta must render muted colour")
	}
	if countNearOpaque(img, theme.Color(ColorPrimary), 45) <= 40 {
		t.Fatalf("detail header primary action must draw button shape")
	}
	if countNearOpaque(img, theme.Color(ColorOnPrimary), 35) <= 2 {
		t.Fatalf("detail header primary action must draw label")
	}
	// Cover placeholder prism uses muted facets over the soft glass fill.
	coverCenter := img.NRGBAAt(cover.X+cover.W/2, cover.Y+cover.H/2)
	if near(coverCenter, theme.Color(ColorSoft), 2) {
		t.Fatalf("cover placeholder must paint folded prism decoration")
	}
	shape := (Rect{0, 0, w, h}).Inset(CardChrome)

	// Narrow widths stack the cover above the content column and shrink the cover.
	d.Rect = Rect{0, 0, 400, h}
	if !d.IsStackedLayout() {
		t.Fatalf("narrow detail header must use stacked layout")
	}
	stackedCover := d.CoverBounds()
	stackedContent := d.ContentBounds()
	if stackedCover.W != detailCoverSizeSmall || stackedCover.H != detailCoverSizeSmall {
		t.Fatalf("stacked cover bounds wrong: %+v", stackedCover)
	}
	if stackedContent.Y < stackedCover.Y+stackedCover.H+detailContentGap {
		t.Fatalf("stacked content must sit below cover: cover=%+v content=%+v",
			stackedCover, stackedContent)
	}
	stackedImg := newImage(400, h)
	d.Draw(stackedImg)
	if !nonEmpty(stackedImg) {
		t.Fatalf("stacked detail header must render")
	}

	// Cover image replaces the placeholder with cover-fit and host-driven fade progress.
	imgHeader := NewDetailHeader(theme, "TITLE", "")
	_, imgH := imgHeader.PreferredSize()
	imgHeader.Rect = Rect{0, 0, w, imgH}
	placeholderImg := newImage(imgHeader.Rect.W, imgHeader.Rect.H)
	imgHeader.Draw(placeholderImg)
	red := image.NewNRGBA(image.Rect(0, 0, 4, 4))
	for y := 0; y < 4; y++ {
		for x := 0; x < 4; x++ {
			red.SetNRGBA(x, y, color.NRGBA{R: 255, A: 255})
		}
	}
	imgHeader.SetCoverImage(red)
	if imgHeader.CoverProgress != 0 {
		t.Fatalf("normal motion cover image must start at progress 0")
	}
	imgHeader.SetCoverProgress(1)
	fullImg := newImage(imgHeader.Rect.W, imgHeader.Rect.H)
	imgHeader.Draw(fullImg)
	ic := imgHeader.CoverBounds()
	center := fullImg.NRGBAAt(ic.X+ic.W/2, ic.Y+ic.H/2)
	if !near(center, color.NRGBA{R: 255, A: 255}, 6) || center.A != 255 {
		t.Fatalf("full cover image must draw source pixels, got %+v", center)
	}
	imgHeader.SetCoverProgress(0.5)
	halfImg := newImage(imgHeader.Rect.W, imgHeader.Rect.H)
	imgHeader.Draw(halfImg)
	halfCenter := halfImg.NRGBAAt(ic.X+ic.W/2, ic.Y+ic.H/2)
	if near(halfCenter, color.NRGBA{R: 255, A: 255}, 6) ||
		diffPixels(fullImg, halfImg) <= 20 {
		t.Fatalf("half cover progress must fade over placeholder: %+v", halfCenter)
	}
	if diffPixels(placeholderImg, fullImg) <= 20 {
		t.Fatalf("cover image must replace placeholder render")
	}
	reducedImgHeader := NewDetailHeader(DefaultTheme().WithReducedMotion(true), "TITLE", "")
	reducedImgHeader.SetCoverImage(red)
	if reducedImgHeader.CoverProgress != 1 {
		t.Fatalf("reduced motion cover image must settle at progress 1")
	}

	// Wrapping: long title, description, meta and actions grow the preferred height.
	short := NewDetailHeader(theme, "TITLE", "SHORT")
	short.AddAction("PLAY", ButtonPrimary)
	short.SetMeta("2026")
	_, shortH := short.PreferredSize()
	long := NewDetailHeader(theme, "A MUCH LONGER TITLE THAT NEEDS MULTIPLE LINES TO FIT",
		"THIS DESCRIPTION IS LONG ENOUGH TO WRAP ACROSS SEVERAL LINES IN THE CONTENT COLUMN.")
	long.SetMeta("2026", "FOUR TRACKS", "ORIGINAL SCORE", "SYNCED POEMS", "HIGH FIDELITY")
	for i := 0; i < 5; i++ {
		long.AddAction("ACTION BUTTON", ButtonSecondary)
	}
	_, longH := long.PreferredSize()
	if longH <= shortH+60 {
		t.Fatalf("wrapped detail content must grow preferred height: short=%d long=%d", shortH, longH)
	}

	// ContainerMode: default OFF, shell ON with local override, radius and translucency.
	base := NewDetailHeader(theme, "TITLE", "SHORT")
	base.Eyebrow = "EYEBROW"
	base.SetMeta("2026")
	base.AddAction("PLAY", ButtonPrimary)
	bw, bh := base.PreferredSize()
	base.Rect = Rect{0, 0, bw, bh}
	offImg := newImage(bw, bh)
	base.Draw(offImg)
	shape = (Rect{0, 0, bw, bh}).Inset(CardChrome)
	bgX := shape.X + shape.W - 16
	bgY := shape.Y + 20
	if a := alphaOf(offImg, bgX, bgY); a != 0 {
		t.Fatalf("container off detail header must not paint shell, alpha=%d", a)
	}
	if countNearOpaque(offImg, theme.Color(ColorOnPrimary), 35) <= 2 {
		t.Fatalf("container off detail header must keep actions")
	}
	onTheme := theme.WithContainerMode(ContainerOn)
	onHeader := NewDetailHeader(onTheme, "TITLE", "SHORT")
	onHeader.Eyebrow = "EYEBROW"
	onHeader.SetMeta("2026")
	onHeader.AddAction("PLAY", ButtonPrimary)
	onHeader.Rect = Rect{0, 0, bw, bh}
	onImg := newImage(bw, bh)
	onHeader.Draw(onImg)
	if a := alphaOf(onImg, bgX, bgY); a < 250 {
		t.Fatalf("container on detail header must paint shell, alpha=%d", a)
	}
	if countNearOpaque(onImg, theme.Color(ColorText), 30) <= 20 {
		t.Fatalf("container on detail header must keep content")
	}
	assertNoBorder(t, onImg, shape, theme.Color(ColorBorder))
	offOverride := ContainerOff
	onHeader.SetContainerModeOverride(&offOverride)
	overrideImg := newImage(bw, bh)
	onHeader.Draw(overrideImg)
	if a := alphaOf(overrideImg, bgX, bgY); a != 0 {
		t.Fatalf("local container off override must omit detail shell, alpha=%d", a)
	}
	onHeader.SetContainerModeOverride(nil)
	noneRadius := RadiusModeNone
	onHeader.SetRadiusModeOverride(&noneRadius)
	squareImg := newImage(bw, bh)
	onHeader.Draw(squareImg)
	defaultCorner := alphaOf(onImg, shape.X+2, shape.Y+2)
	noneCorner := alphaOf(squareImg, shape.X+2, shape.Y+2)
	if noneCorner <= defaultCorner || noneCorner <= 200 {
		t.Fatalf("radius none must square detail header corners: default=%d none=%d",
			defaultCorner, noneCorner)
	}
	onHeader.SetRadiusModeOverride(nil)

	blurTheme := theme.WithBackdropBlurAvailable(true).WithContainerMode(ContainerOn)
	thin := NewDetailHeader(blurTheme, "TITLE", "SHORT")
	thin.Eyebrow = "EYEBROW"
	thin.SetMeta("2026")
	thin.AddAction("PLAY", ButtonPrimary)
	thin.Rect = Rect{0, 0, bw, bh}
	thinImg := newImage(bw, bh)
	thin.Draw(thinImg)
	thinAlpha := alphaOf(thinImg, bgX, bgY)
	if thinAlpha <= 0 || thinAlpha >= 255 {
		t.Fatalf("translucent detail header shell alpha = %d", thinAlpha)
	}
	solid := SurfaceSolid
	thin.SetSurfaceModeOverride(&solid)
	solidImg := newImage(bw, bh)
	thin.Draw(solidImg)
	if alphaOf(solidImg, bgX, bgY) != 255 {
		t.Fatalf("local solid override must make detail shell opaque")
	}
	thin.SetSurfaceModeOverride(nil)
	reducedLevel := TransparencyReduced
	thin.SetTransparencyOverride(&reducedLevel)
	reducedImg := newImage(bw, bh)
	thin.Draw(reducedImg)
	if alphaOf(reducedImg, bgX, bgY) != 255 {
		t.Fatalf("local reduced transparency must make detail shell opaque")
	}
	thin.SetTransparencyOverride(nil)
	reducedThemeHeader := NewDetailHeader(blurTheme.WithReducedTransparency(true), "TITLE", "SHORT")
	reducedThemeHeader.Eyebrow = "EYEBROW"
	reducedThemeHeader.SetMeta("2026")
	reducedThemeHeader.AddAction("PLAY", ButtonPrimary)
	reducedThemeHeader.Rect = Rect{0, 0, bw, bh}
	rtImg := newImage(bw, bh)
	reducedThemeHeader.Draw(rtImg)
	if alphaOf(rtImg, bgX, bgY) != 255 {
		t.Fatalf("WithReducedTransparency must make detail shell opaque")
	}
}

func TestRadioGroupMove(t *testing.T) {
	old, next := NewRadioGroup(), NewRadioGroup()
	a := NewRadio(DefaultTheme(), "A", true)
	b := NewRadio(DefaultTheme(), "B", false)
	old.Add(a)
	old.Add(b)
	next.Add(a)
	old.Select(b)
	old.Select(a)
	if len(old.Radios) != 1 || old.Selected() != b || next.Selected() != a {
		t.Fatal("moving a radio must isolate group selection")
	}
	next.Remove(a)
	if next.Selected() != nil || !a.Selected {
		t.Fatal("removal must detach without changing the radio's value")
	}
}

func TestNarrowHorizontalTabs(t *testing.T) {
	tabs := NewTabs(DefaultTheme())
	for _, label := range []string{"Overview", "Records", "Settings"} {
		tabs.AddTab(label)
	}
	for _, width := range []int{200, 80} {
		tabs.Rect = Rect{0, 0, width, 56}
		for _, key := range []string{"End", "Home"} {
			tabs.HandleKey(key)
			tabs.Draw(newImage(width, 56))
			hits := make(map[int]bool)
			for x := 0; x < width; x++ {
				hits[tabs.TabIndexAt(x, 25)] = true
			}
			if !hits[tabs.SelectedIndex] || (width == 200 && !(hits[0] && hits[1] && hits[2])) {
				t.Fatalf("width %d after %s: tab hits %v", width, key, hits)
			}
		}
	}
}

func TestConstrainedContentPanel(t *testing.T) {
	p := NewContentPanel(DefaultTheme(), "SLEEVES", "LINER NOTES AND CREDITS STAY CENTERED IN THE PANEL.")
	p.AddAction("SAVE", ButtonPrimary)
	p.AddAction("MORE", ButtonSecondary)
	p.Rect = Rect{0, 0, 300, 200}
	content := p.ContentBounds()
	for i := range p.Actions {
		r := p.ActionBounds(i)
		if r.H != p.actionHeight() || r.Y+r.H > content.Y+content.H {
			t.Fatalf("clipped action %d: %+v within %+v", i, r, content)
		}
	}
	body := p.BodyBounds()
	if body.Y+body.H > p.ActionBounds(0).Y {
		t.Fatal("text overlaps action row")
	}
	p.Rect.H = 0
	h := p.HeightForWidth(300)
	p.Draw(newImage(300, h))
	if p.Rect.W != 300 || p.Rect.H != h || p.BodyBounds().H <= body.H {
		t.Fatal("auto height must preserve width and show all text")
	}
	p.Rect.H = 100
	if p.ActionBounds(0) != (Rect{}) {
		t.Fatal("partial rows must not expose action bounds")
	}
}

func TestContentPanelRendering(t *testing.T) {
	theme := DefaultTheme()
	p := NewContentPanel(theme, "TITLE", "BODY TEXT")
	if p.Align != ContentAlignLeft || p.ActionCount() != 0 || p.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("content panel defaults wrong: %+v", p)
	}
	if idx := p.AddAction("PRIMARY", ButtonPrimary); idx != 0 {
		t.Fatalf("first content action index = %d", idx)
	}
	p.AddAction("SECOND", ButtonSecondary)
	inset := CardChrome + theme.Density.CardPadding()
	w, h := p.PreferredSize()
	if w != contentPanelPreferredWidth+inset*2 {
		t.Fatalf("content panel preferred width = %d, want %d",
			w, contentPanelPreferredWidth+inset*2)
	}
	if h <= inset*2+contentPanelTitleLineHeight {
		t.Fatalf("content panel preferred height too small: %d", h)
	}
	p.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	p.Draw(img)
	if countNearOpaque(img, theme.Color(ColorText), 30) <= 10 {
		t.Fatalf("content panel title must render text colour")
	}
	if countNearOpaque(img, theme.Color(ColorMuted), 20) <= 5 {
		t.Fatalf("content panel body must render muted colour")
	}
	if countNearOpaque(img, theme.Color(ColorPrimary), 45) <= 40 {
		t.Fatalf("content panel primary action must draw button shape")
	}
	if countNearOpaque(img, theme.Color(ColorOnPrimary), 35) <= 2 {
		t.Fatalf("content panel primary action must draw label")
	}
	content := p.ContentBounds()
	if content.W <= 0 || content.H <= 0 {
		t.Fatalf("content panel content bounds missing: %+v", content)
	}
	if tb := p.TitleBounds(); tb.H != contentPanelTitleLineHeight {
		t.Fatalf("content panel title bounds wrong: %+v", tb)
	}
	if bb := p.BodyBounds(); bb.H != contentPanelBodyLineHeight {
		t.Fatalf("content panel body bounds wrong: %+v", bb)
	}
	leftBounds := p.ActionBounds(0)
	if leftBounds.W <= 0 || leftBounds.X != content.X {
		t.Fatalf("left-aligned action bounds wrong: %+v content=%+v", leftBounds, content)
	}
	if p.ActionBounds(99).W != 0 {
		t.Fatalf("out-of-range action bounds must be empty")
	}
	shape := (Rect{0, 0, w, h}).Inset(CardChrome)
	assertNoBorder(t, img, shape, theme.Color(ColorBorder))

	// Alignment moves the action row and changes title/body/action pixels.
	p.Align = ContentAlignCenter
	centerImg := newImage(w, h)
	p.Draw(centerImg)
	centerBounds := p.ActionBounds(0)
	if centerBounds.X <= leftBounds.X {
		t.Fatalf("center alignment must shift actions: left=%+v center=%+v", leftBounds, centerBounds)
	}
	p.Align = ContentAlignRight
	rightImg := newImage(w, h)
	p.Draw(rightImg)
	rightBounds := p.ActionBounds(0)
	rightLast := p.ActionBounds(1)
	if rightBounds.X <= centerBounds.X ||
		rightLast.X+rightLast.W != content.X+content.W {
		t.Fatalf("right alignment must end at content edge: center=%+v right=%+v last=%+v content=%+v",
			centerBounds, rightBounds, rightLast, content)
	}
	if diffPixels(img, centerImg) <= 20 || diffPixels(centerImg, rightImg) <= 20 {
		t.Fatalf("content alignment must change rendered pixels")
	}
	p.Align = ContentAlignLeft

	// Wrapping grows the body bounds when the panel is narrower.
	narrow := NewContentPanel(theme, "TITLE",
		"WRAPPED BODY TEXT THAT IS LONGER THAN THE NARROW CONTENT WIDTH AND MUST BREAK LINES")
	narrow.Rect = Rect{0, 0, 280, 400}
	narrowImg := newImage(280, 400)
	narrow.Draw(narrowImg)
	if !nonEmpty(narrowImg) {
		t.Fatalf("narrow content panel must render")
	}
	if nb := narrow.BodyBounds(); nb.H <= contentPanelBodyLineHeight {
		t.Fatalf("narrow content panel body must wrap: %+v", nb)
	}

	// ContainerMode: default OFF shell, ON shell, local overrides, radius, translucency.
	p.Align = ContentAlignLeft
	offImg := newImage(w, h)
	p.Draw(offImg)
	shape = (Rect{0, 0, w, h}).Inset(CardChrome)
	bgX := shape.X + shape.W - 20
	bgY := shape.Y + shape.H - 20
	if a := alphaOf(offImg, bgX, bgY); a != 0 {
		t.Fatalf("container off content panel must not paint shell, alpha=%d", a)
	}
	if countNearOpaque(offImg, theme.Color(ColorText), 30) <= 10 {
		t.Fatalf("container off content panel must keep title")
	}
	onTheme := theme.WithContainerMode(ContainerOn)
	onPanel := NewContentPanel(onTheme, "TITLE", "BODY TEXT")
	onPanel.AddAction("PRIMARY", ButtonPrimary)
	onPanel.AddAction("SECOND", ButtonSecondary)
	onPanel.Rect = Rect{0, 0, w, h}
	onImg := newImage(w, h)
	onPanel.Draw(onImg)
	if a := alphaOf(onImg, bgX, bgY); a < 250 {
		t.Fatalf("container on content panel must paint shell, alpha=%d", a)
	}
	if countNearOpaque(onImg, theme.Color(ColorOnPrimary), 35) <= 2 {
		t.Fatalf("container on content panel must keep actions")
	}
	assertNoBorder(t, onImg, shape, theme.Color(ColorBorder))
	offOverride := ContainerOff
	onPanel.SetContainerModeOverride(&offOverride)
	overrideImg := newImage(w, h)
	onPanel.Draw(overrideImg)
	if a := alphaOf(overrideImg, bgX, bgY); a != 0 {
		t.Fatalf("local container off override must omit content panel shell, alpha=%d", a)
	}
	onPanel.SetContainerModeOverride(nil)
	noneRadius := RadiusModeNone
	onPanel.SetRadiusModeOverride(&noneRadius)
	squareImg := newImage(w, h)
	onPanel.Draw(squareImg)
	defaultCorner := alphaOf(onImg, shape.X+2, shape.Y+2)
	noneCorner := alphaOf(squareImg, shape.X+2, shape.Y+2)
	if noneCorner <= defaultCorner || noneCorner <= 200 {
		t.Fatalf("radius none must square content panel corners: default=%d none=%d",
			defaultCorner, noneCorner)
	}
	onPanel.SetRadiusModeOverride(nil)

	blurTheme := theme.WithBackdropBlurAvailable(true).WithContainerMode(ContainerOn)
	thin := NewContentPanel(blurTheme, "TITLE", "BODY TEXT")
	thin.AddAction("PRIMARY", ButtonPrimary)
	thin.AddAction("SECOND", ButtonSecondary)
	thin.Rect = Rect{0, 0, w, h}
	thinImg := newImage(w, h)
	thin.Draw(thinImg)
	thinAlpha := alphaOf(thinImg, bgX, bgY)
	if thinAlpha <= 0 || thinAlpha >= 255 {
		t.Fatalf("translucent content panel shell alpha = %d", thinAlpha)
	}
	solid := SurfaceSolid
	thin.SetSurfaceModeOverride(&solid)
	solidImg := newImage(w, h)
	thin.Draw(solidImg)
	if alphaOf(solidImg, bgX, bgY) != 255 {
		t.Fatalf("local solid override must make content panel shell opaque")
	}
	thin.SetSurfaceModeOverride(nil)
	reducedLevel := TransparencyReduced
	thin.SetTransparencyOverride(&reducedLevel)
	reducedImg := newImage(w, h)
	thin.Draw(reducedImg)
	if alphaOf(reducedImg, bgX, bgY) != 255 {
		t.Fatalf("local reduced transparency must make content panel shell opaque")
	}
	thin.SetTransparencyOverride(nil)
	reducedThemePanel := NewContentPanel(blurTheme.WithReducedTransparency(true), "TITLE", "BODY TEXT")
	reducedThemePanel.AddAction("PRIMARY", ButtonPrimary)
	reducedThemePanel.AddAction("SECOND", ButtonSecondary)
	reducedThemePanel.Rect = Rect{0, 0, w, h}
	rtImg := newImage(w, h)
	reducedThemePanel.Draw(rtImg)
	if alphaOf(rtImg, bgX, bgY) != 255 {
		t.Fatalf("WithReducedTransparency must make content panel shell opaque")
	}
}

func TestDrawerRendering(t *testing.T) {
	theme := DefaultTheme()
	blank := NewDrawer(theme, "", "")
	if blank.Side != DrawerSideRight || !blank.Open {
		t.Fatalf("empty drawer initial state wrong: %+v", blank)
	}
	if blank.OpenProgress != 1 || blank.Disabled || blank.ShowFocusRing ||
		blank.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("drawer defaults wrong: %+v", blank)
	}
	if blank.AccessibleName() != "Drawer" || blank.AccessibleDescription() != "Aether drawer" ||
		blank.CloseAccessibleName() != "Close drawer" ||
		blank.CloseAccessibleDescription() != "Aether drawer close button" {
		t.Fatalf("blank drawer accessible helpers wrong")
	}
	for _, tc := range []struct {
		side DrawerSide
		key  string
	}{
		{DrawerSideRight, "right"},
		{DrawerSideLeft, "left"},
	} {
		if tc.side.Key() != tc.key || DrawerSideFromKey(tc.key) != tc.side ||
			DrawerSideFromKey(" "+strings.ToUpper(tc.key)+" ") != tc.side {
			t.Fatalf("drawer side mapping wrong for %q", tc.key)
		}
	}
	if DrawerSideFromKey("bogus") != DrawerSideRight {
		t.Fatalf("unknown drawer side must fall back to right")
	}

	d := NewDrawer(theme, "QUEUE", "TRACK ONE\nTRACK TWO")
	if d.AccessibleName() != "QUEUE" || d.CloseAccessibleName() != "Close QUEUE" {
		t.Fatalf("drawer accessible names must use title: %q / %q",
			d.AccessibleName(), d.CloseAccessibleName())
	}
	if idx := d.AddFooterAction("PRIMARY", ButtonPrimary); idx != 0 {
		t.Fatalf("first drawer footer action index = %d", idx)
	}
	d.AddFooterAction("SECONDARY", ButtonSecondary)
	if d.FooterActionCount() != 2 {
		t.Fatalf("drawer footer action count = %d", d.FooterActionCount())
	}
	w, h := d.PreferredSize()
	if w != drawerWidth+CardChrome*2 {
		t.Fatalf("drawer preferred width = %d, want %d", w, drawerWidth+CardChrome*2)
	}
	inset := CardChrome + theme.Density.CardPadding()
	wantH := inset*2 + drawerCloseSize + drawerGap + 2*drawerBodyLineHeight + drawerGap + theme.Density.ControlHeight()
	if h != wantH {
		t.Fatalf("drawer preferred height = %d, want %d", h, wantH)
	}
	d.Rect = Rect{0, 0, w, h}
	img := newImage(w, h)
	d.Draw(img)
	if !nonEmpty(img) {
		t.Fatalf("drawer must render")
	}

	// Layout: header title plus close button, body between gaps and right-aligned footer.
	shape := (Rect{0, 0, w, h}).Inset(CardChrome)
	if got := d.DrawerBounds(); got != shape || got.W != drawerWidth {
		t.Fatalf("drawer bounds wrong: %+v want %+v", got, shape)
	}
	contentW := w - inset*2
	closeRect := d.CloseBounds()
	if closeRect != (Rect{w - inset - drawerCloseSize, inset, drawerCloseSize, drawerCloseSize}) {
		t.Fatalf("drawer close bounds wrong: %+v", closeRect)
	}
	titleRect := d.TitleBounds()
	if titleRect.X != inset || titleRect.W != contentW-drawerCloseSize-drawerHeaderGap ||
		titleRect.H != drawerTitleLineHeight {
		t.Fatalf("drawer title bounds wrong: %+v", titleRect)
	}
	bodyRect := d.BodyBounds()
	if bodyRect.X != inset || bodyRect.W != contentW || bodyRect.H != 2*drawerBodyLineHeight ||
		bodyRect.Y != inset+drawerCloseSize+drawerGap {
		t.Fatalf("drawer body bounds wrong: %+v", bodyRect)
	}
	footerRect := d.FooterBounds()
	if footerRect.X != inset || footerRect.W != contentW || footerRect.H != theme.Density.ControlHeight() ||
		footerRect.Y != bodyRect.Y+bodyRect.H+drawerGap {
		t.Fatalf("drawer footer bounds wrong: %+v", footerRect)
	}
	firstAction := d.FooterActionBounds(0)
	lastAction := d.FooterActionBounds(1)
	if firstAction.Y != footerRect.Y || lastAction.Y != footerRect.Y ||
		lastAction.X != firstAction.X+firstAction.W+drawerFooterGap ||
		lastAction.X+lastAction.W != inset+contentW {
		t.Fatalf("drawer footer actions must right-align and wrap: first=%+v last=%+v footer=%+v",
			firstAction, lastAction, footerRect)
	}
	if d.FooterActionBounds(99).W != 0 {
		t.Fatalf("out-of-range drawer action bounds must be empty")
	}

	// Content is drawn in both header and body; body wraps on narrow widths.
	if countNearOpaque(img, theme.Color(ColorText), 30) <= 15 {
		t.Fatalf("drawer title/body must render text colour")
	}
	if countNearOpaque(img, theme.Color(ColorMuted), 20) <= 2 {
		t.Fatalf("drawer close glyph must use muted colour")
	}
	if countNearOpaque(img, theme.Color(ColorPrimary), 45) <= 40 {
		t.Fatalf("drawer primary footer action must draw button shape")
	}
	if countNearOpaque(img, theme.Color(ColorOnPrimary), 35) <= 2 {
		t.Fatalf("drawer primary footer action must draw label")
	}
	noBody := NewDrawer(theme, "QUEUE", "")
	noBody.AddFooterAction("PRIMARY", ButtonPrimary)
	noBody.AddFooterAction("SECONDARY", ButtonSecondary)
	nbw, nbh := noBody.PreferredSize()
	noBody.Rect = Rect{0, 0, nbw, nbh}
	if nbh >= h {
		t.Fatalf("body text must grow drawer preferred height: %d vs %d", nbh, h)
	}
	narrow := NewDrawer(theme, "A VERY LONG DRAWER TITLE THAT MUST WRAP ACROSS LINES",
		"A LONG BODY LINE THAT WRAPS SEVERAL TIMES IN A NARROW DRAWER PANEL")
	narrow.AddFooterAction("PRIMARY", ButtonPrimary)
	narrow.AddFooterAction("SECONDARY", ButtonSecondary)
	narrow.Rect = Rect{0, 0, 260, 420}
	narrowImg := newImage(260, 420)
	narrow.Draw(narrowImg)
	if !nonEmpty(narrowImg) {
		t.Fatalf("narrow drawer must render")
	}
	if narrow.TitleBounds().H <= drawerTitleLineHeight {
		t.Fatalf("narrow drawer title must wrap: %+v", narrow.TitleBounds())
	}
	if narrow.BodyBounds().H <= drawerBodyLineHeight {
		t.Fatalf("narrow drawer body must wrap: %+v", narrow.BodyBounds())
	}
	if narrow.FooterActionBounds(1).Y <= narrow.FooterActionBounds(0).Y {
		t.Fatalf("narrow drawer footer actions must wrap to a new row: %+v %+v",
			narrow.FooterActionBounds(0), narrow.FooterActionBounds(1))
	}

	// Close button hover, press and focus ring.
	baseImg := newImage(w, h)
	d.Draw(baseImg)
	d.Hovered = true
	hoverImg := newImage(w, h)
	d.Draw(hoverImg)
	if diffPixels(baseImg, hoverImg) <= 5 {
		t.Fatalf("drawer close hover must change render")
	}
	d.Pressed = true
	pressedImg := newImage(w, h)
	d.Draw(pressedImg)
	if diffPixels(hoverImg, pressedImg) <= 2 {
		t.Fatalf("drawer close press must change render")
	}
	d.Hovered = false
	d.Pressed = false
	d.ShowFocusRing = true
	focusImg := newImage(w, h)
	d.Draw(focusImg)
	if countNear(focusImg, theme.Color(ColorPrimary), 45, 64) <= 5 {
		t.Fatalf("drawer close focus ring must draw primary")
	}
	d.ShowFocusRing = false

	// Open transition: progress slides and fades the panel; reduced helpers jump to final.
	d.SetOpenProgress(0.5)
	midImg := newImage(w, h)
	d.Draw(midImg)
	if diffPixels(baseImg, midImg) <= 100 {
		t.Fatalf("drawer open progress must change render")
	}
	if midMax := maxAlpha(midImg); midMax <= 0 || midMax >= 255 {
		t.Fatalf("half progress drawer max alpha out of range: %d", midMax)
	}
	d.SetOpenProgress(2)
	if d.OpenProgress != 1 {
		t.Fatalf("drawer open progress must clamp to 1")
	}
	d.SetOpenProgress(-1)
	if d.OpenProgress != 0 {
		t.Fatalf("drawer open progress must clamp to 0")
	}
	zeroImg := newImage(w, h)
	d.Draw(zeroImg)
	if maxAlpha(zeroImg) != 0 {
		t.Fatalf("zero progress drawer must paint nothing")
	}
	d.Show()
	if !d.Open || d.OpenProgress != 1 {
		t.Fatalf("drawer Show must open at final state: %+v", d)
	}
	d.Hide()
	if d.Open || d.OpenProgress != 0 {
		t.Fatalf("drawer Hide must close: %+v", d)
	}
	d.SetOpen(true)
	normal := NewDrawer(theme, "QUEUE", "BODY")
	normal.SetOpenProgress(0.25)
	normal.StartOpen()
	if !normal.Open || normal.OpenProgress != 0.25 {
		t.Fatalf("non-reduced StartOpen must leave progress for the host: %+v", normal)
	}
	normal.SetOpenProgress(1)
	normal.StartClose()
	if normal.Open || normal.OpenProgress != 1 {
		t.Fatalf("non-reduced StartClose must leave progress for the host: %+v", normal)
	}
	reduced := NewDrawer(theme.WithReducedMotion(true), "QUEUE", "BODY")
	reduced.SetOpenProgress(0)
	reduced.StartOpen()
	if !reduced.Open || reduced.OpenProgress != 1 {
		t.Fatalf("reduced motion StartOpen must jump to final state: %+v", reduced)
	}
	reduced.SetOpenProgress(0.4)
	reduced.StartClose()
	if reduced.Open || reduced.OpenProgress != 0 {
		t.Fatalf("reduced motion StartClose must jump to closed state: %+v", reduced)
	}

	// Side controls the slide direction at mid transition.
	onTheme := theme.WithContainerMode(ContainerOn)
	right := NewDrawer(onTheme, "QUEUE", "BODY")
	right.AddFooterAction("DONE", ButtonPrimary)
	rw, rh := right.PreferredSize()
	right.Rect = Rect{0, 0, rw, rh}
	right.SetOpenProgress(0.5)
	rightImg := newImage(rw, rh)
	right.Draw(rightImg)
	if alphaOf(rightImg, rw-4, rh/2) == 0 {
		t.Fatalf("right drawer must slide in from the right edge")
	}
	if alphaOf(rightImg, 4, rh/2) != 0 {
		t.Fatalf("right drawer must not occupy left edge mid transition")
	}
	right.SetSide(DrawerSideLeft)
	leftImg := newImage(rw, rh)
	right.Draw(leftImg)
	if alphaOf(leftImg, 4, rh/2) == 0 || alphaOf(leftImg, rw-4, rh/2) != 0 {
		t.Fatalf("left drawer must slide in from the left edge")
	}
	if diffPixels(rightImg, leftImg) <= 1000 {
		t.Fatalf("drawer side must change mid transition render")
	}
	right.SetSide(DrawerSideRight)
	right.SetOpenProgress(1)

	// ContainerMode: OFF default paints no shell/shadow but keeps content; ON paints glass
	// surface and float shadow with PANEL corners.
	offDrawer := NewDrawer(theme, "QUEUE", "TRACK ONE\nTRACK TWO")
	offDrawer.AddFooterAction("PRIMARY", ButtonPrimary)
	offDrawer.AddFooterAction("SECONDARY", ButtonSecondary)
	offDrawer.Rect = Rect{0, 0, w, h}
	offImg := newImage(w, h)
	offDrawer.Draw(offImg)
	bgX := shape.X + shape.W/2
	bgY := shape.Y + shape.H - 10
	if alphaOf(offImg, bgX, bgY) != 0 {
		t.Fatalf("container off drawer must paint no shell, alpha=%d", alphaOf(offImg, bgX, bgY))
	}
	if alphaOf(offImg, shape.X+shape.W-4, shape.Y+shape.H+5) != 0 {
		t.Fatalf("container off drawer must paint no shadow")
	}
	if countNearOpaque(offImg, theme.Color(ColorOnPrimary), 35) <= 2 {
		t.Fatalf("container off drawer must keep footer action shapes")
	}
	if countNearOpaque(offImg, theme.Color(ColorText), 30) <= 15 {
		t.Fatalf("container off drawer must keep title and body")
	}

	onDrawer := NewDrawer(onTheme, "QUEUE", "TRACK ONE\nTRACK TWO")
	onDrawer.AddFooterAction("PRIMARY", ButtonPrimary)
	onDrawer.AddFooterAction("SECONDARY", ButtonSecondary)
	onDrawer.Rect = Rect{0, 0, w, h}
	if onDrawer.DrawerBounds() != offDrawer.DrawerBounds() ||
		onDrawer.FooterActionBounds(1) != offDrawer.FooterActionBounds(1) {
		t.Fatalf("container switch must keep drawer layout bounds")
	}
	onImg := newImage(w, h)
	onDrawer.Draw(onImg)
	if alphaOf(onImg, bgX, bgY) != 255 {
		t.Fatalf("container on drawer surface must be opaque under fallback, alpha=%d",
			alphaOf(onImg, bgX, bgY))
	}
	shadowBR := alphaOf(onImg, shape.X+shape.W-4, shape.Y+shape.H+5)
	shadowTL := alphaOf(onImg, shape.X-6, shape.Y-6)
	if shadowBR <= 0 || shadowBR <= shadowTL {
		t.Fatalf("container on drawer must paint outward float shadow: br=%d tl=%d",
			shadowBR, shadowTL)
	}
	assertNoBorder(t, onImg, shape, theme.Color(ColorBorder))

	localOn := NewDrawer(theme, "QUEUE", "BODY")
	localOn.Rect = Rect{0, 0, w, h}
	on := ContainerOn
	localOn.SetContainerModeOverride(&on)
	localOnImg := newImage(w, h)
	localOn.Draw(localOnImg)
	if alphaOf(localOnImg, bgX, bgY) != 255 {
		t.Fatalf("drawer local container on must override theme off")
	}
	localOff := NewDrawer(onTheme, "QUEUE", "BODY")
	localOff.Rect = Rect{0, 0, w, h}
	off := ContainerOff
	localOff.SetContainerModeOverride(&off)
	localOffImg := newImage(w, h)
	localOff.Draw(localOffImg)
	if alphaOf(localOffImg, bgX, bgY) != 0 {
		t.Fatalf("drawer local container off must clear theme on surface")
	}
	localOff.SetContainerModeOverride(nil)
	restoredImg := newImage(w, h)
	localOff.Draw(restoredImg)
	if alphaOf(restoredImg, bgX, bgY) != 255 {
		t.Fatalf("clearing drawer container override must follow theme on")
	}

	// Radius modes follow the PANEL bucket: default > subtle > none in corner fill.
	drawerWithRadius := func(mode RadiusMode) *image.NRGBA {
		dd := NewDrawer(onTheme, "QUEUE", "BODY")
		dd.Rect = Rect{0, 0, w, h}
		rm := mode
		dd.SetRadiusModeOverride(&rm)
		im := newImage(w, h)
		dd.Draw(im)
		return im
	}
	defaultRadiusImg := drawerWithRadius(RadiusModeDefault)
	subtleImg := drawerWithRadius(RadiusModeSubtle)
	noneImg := drawerWithRadius(RadiusModeNone)
	if alphaOf(noneImg, shape.X+1, shape.Y+1) <= alphaOf(subtleImg, shape.X+1, shape.Y+1) {
		t.Fatalf("none radius must square drawer corner: subtle=%d none=%d",
			alphaOf(subtleImg, shape.X+1, shape.Y+1), alphaOf(noneImg, shape.X+1, shape.Y+1))
	}
	if alphaOf(subtleImg, shape.X+6, shape.Y+6) <= alphaOf(defaultRadiusImg, shape.X+6, shape.Y+6) {
		t.Fatalf("subtle radius must fill more drawer corner than default: default=%d subtle=%d",
			alphaOf(defaultRadiusImg, shape.X+6, shape.Y+6),
			alphaOf(subtleImg, shape.X+6, shape.Y+6))
	}
	if onDrawer.EffectiveRadius(ShapePanel) != RadiusXL ||
		func() int {
			d := NewDrawer(onTheme, "", "")
			r := RadiusModeSubtle
			d.SetRadiusModeOverride(&r)
			return d.EffectiveRadius(ShapePanel)
		}() != RadiusSubtlePanel ||
		func() int {
			d := NewDrawer(onTheme, "", "")
			r := RadiusModeNone
			d.SetRadiusModeOverride(&r)
			return d.EffectiveRadius(ShapePanel)
		}() != RadiusNone {
		t.Fatalf("drawer PANEL radius buckets wrong")
	}

	// Local surface / transparency overrides and reduced transparency fallback.
	blurTheme := theme.WithBackdropBlurAvailable(true).WithContainerMode(ContainerOn)
	glass := NewDrawer(blurTheme, "QUEUE", "TRACK ONE\nTRACK TWO")
	glass.AddFooterAction("PRIMARY", ButtonPrimary)
	glass.Rect = Rect{0, 0, w, h}
	glassImg := newImage(w, h)
	glass.Draw(glassImg)
	glassAlpha := alphaOf(glassImg, bgX, bgY)
	if glassAlpha <= 0 || glassAlpha >= 255 {
		t.Fatalf("translucent drawer surface alpha = %d", glassAlpha)
	}
	solid := SurfaceSolid
	glass.SetSurfaceModeOverride(&solid)
	solidDrawerImg := newImage(w, h)
	glass.Draw(solidDrawerImg)
	if alphaOf(solidDrawerImg, bgX, bgY) != 255 {
		t.Fatalf("drawer local solid override must make surface opaque")
	}
	glass.SetSurfaceModeOverride(nil)
	reducedLevel := TransparencyReduced
	glass.SetTransparencyOverride(&reducedLevel)
	reducedDrawerImg := newImage(w, h)
	glass.Draw(reducedDrawerImg)
	if alphaOf(reducedDrawerImg, bgX, bgY) != 255 {
		t.Fatalf("drawer local reduced transparency must make surface opaque")
	}
	glass.SetTransparencyOverride(nil)
	reducedThemeDrawer := NewDrawer(blurTheme.WithReducedTransparency(true), "QUEUE", "BODY")
	reducedThemeDrawer.Rect = Rect{0, 0, w, h}
	rtImg := newImage(w, h)
	reducedThemeDrawer.Draw(rtImg)
	if alphaOf(rtImg, bgX, bgY) != 255 {
		t.Fatalf("WithReducedTransparency must make drawer surface opaque")
	}

	// Disabled dims the whole layer and suppresses close button hover feedback.
	d.Disabled = true
	d.Hovered = true
	disabledHoverImg := newImage(w, h)
	d.Draw(disabledHoverImg)
	d.Hovered = false
	disabledImg := newImage(w, h)
	d.Draw(disabledImg)
	if diffPixels(disabledImg, disabledHoverImg) != 0 {
		t.Fatalf("disabled drawer close button must ignore hover")
	}
	if diffPixels(baseImg, disabledImg) <= 20 {
		t.Fatalf("disabled drawer must dim its content")
	}
	if maxA := maxAlpha(disabledImg); maxA >= 200 || maxA <= 80 {
		t.Fatalf("disabled drawer max alpha out of range: %d", maxA)
	}
	d.Disabled = false

	// Empty Rect allocates PreferredSize; footer actions clear cleanly.
	empty := NewDrawer(theme, "QUEUE", "BODY")
	empty.AddFooterAction("DONE", ButtonPrimary)
	empty.Draw(newImage(20, 20))
	ew, eh := empty.PreferredSize()
	if empty.Rect.W != ew || empty.Rect.H != eh {
		t.Fatalf("drawer Draw must allocate PreferredSize when Rect is empty: %+v", empty.Rect)
	}
	empty.ClearFooterActions()
	if empty.FooterActionCount() != 0 {
		t.Fatalf("drawer ClearFooterActions failed")
	}
}

func TestSkeletonRendering(t *testing.T) {
	theme := DefaultTheme()
	text := NewSkeleton(theme, SkeletonText)
	block := NewSkeleton(theme, SkeletonBlock)
	circle := NewSkeleton(theme, SkeletonCircle)
	for _, tc := range []struct {
		name   string
		sk     *AetherSkeleton
		center bool
	}{
		{"text", text, true},
		{"block", block, true},
		{"circle", circle, true},
	} {
		w, h := tc.sk.PreferredSize()
		tc.sk.Rect = Rect{0, 0, w, h}
		img := newImage(w, h)
		tc.sk.Draw(img)
		if !nonEmpty(img) {
			t.Fatalf("%s skeleton must render", tc.name)
		}
		centerPixel := img.NRGBAAt(w/2, h/2)
		if !near(centerPixel, theme.Color(ColorSoft), 2) || centerPixel.A != 255 {
			t.Fatalf("%s skeleton fallback must fill with soft colour opaque: %+v", tc.name, centerPixel)
		}
		if corner := alphaOf(img, 0, 0); corner > 80 {
			t.Fatalf("%s skeleton corner must be rounded, alpha=%d", tc.name, corner)
		}
	}
	// Circle remains round under the none radius grade.
	noneRadius := RadiusModeNone
	circle.SetRadiusModeOverride(&noneRadius)
	centerImg := newImage(40, 40)
	circle.Rect = Rect{0, 0, 40, 40}
	circle.Draw(centerImg)
	if alphaOf(centerImg, 0, 0) > 80 {
		t.Fatalf("circle skeleton must stay circular under radius none")
	}
	if !near(centerImg.NRGBAAt(20, 20), theme.Color(ColorSoft), 2) {
		t.Fatalf("circle skeleton centre fill wrong")
	}

	// Radius overrides change text/block corners following Web radius buckets.
	block.Rect = Rect{0, 0, 240, 120}
	defaultBlock := newImage(240, 120)
	block.Draw(defaultBlock)
	subtle := RadiusModeSubtle
	block.SetRadiusModeOverride(&subtle)
	subtleBlock := newImage(240, 120)
	block.Draw(subtleBlock)
	block.SetRadiusModeOverride(&noneRadius)
	squareBlock := newImage(240, 120)
	block.Draw(squareBlock)
	if alphaOf(subtleBlock, 4, 4) <= alphaOf(defaultBlock, 4, 4) {
		t.Fatalf("subtle block radius must fill more corner: default=%d subtle=%d",
			alphaOf(defaultBlock, 4, 4), alphaOf(subtleBlock, 4, 4))
	}
	if alphaOf(squareBlock, 1, 1) <= alphaOf(subtleBlock, 1, 1)+80 {
		t.Fatalf("none block radius must square corners: subtle=%d none=%d",
			alphaOf(subtleBlock, 1, 1), alphaOf(squareBlock, 1, 1))
	}
	block.SetRadiusModeOverride(nil)
	text.Rect = Rect{0, 0, 192, 12}
	defaultText := newImage(192, 12)
	text.Draw(defaultText)
	text.SetRadiusModeOverride(&noneRadius)
	squareText := newImage(192, 12)
	text.Draw(squareText)
	if alphaOf(squareText, 0, 0) <= alphaOf(defaultText, 0, 0)+80 {
		t.Fatalf("radius none must square text skeleton corners: default=%d none=%d",
			alphaOf(defaultText, 0, 0), alphaOf(squareText, 0, 0))
	}
	text.SetRadiusModeOverride(nil)

	// Shimmer progress sweeps a host-driven highlight across the placeholder.
	shimmer := NewSkeleton(theme, SkeletonBlock)
	shimmer.Rect = Rect{0, 0, 240, 120}
	p0 := newImage(240, 120)
	shimmer.ShimmerProgress = 0
	shimmer.Draw(p0)
	shimmer.ShimmerProgress = 0.5
	pMid := newImage(240, 120)
	shimmer.Draw(pMid)
	if diffPixels(p0, pMid) <= 20 {
		t.Fatalf("shimmer progress must change skeleton render")
	}
	shimmer.ShimmerProgress = 0.25
	p25 := newImage(240, 120)
	shimmer.Draw(p25)
	shimmer.ShimmerProgress = 0.75
	p75 := newImage(240, 120)
	shimmer.Draw(p75)
	if diffPixels(p25, p75) <= 20 {
		t.Fatalf("shimmer band must move with progress")
	}

	// ReducedMotion renders a static flat fallback independent of shimmer progress.
	reduced := NewSkeleton(theme.WithReducedMotion(true), SkeletonBlock)
	reduced.Rect = Rect{0, 0, 240, 120}
	reduced.ShimmerProgress = 0.5
	rMid := newImage(240, 120)
	reduced.Draw(rMid)
	reduced.ShimmerProgress = 0
	rZero := newImage(240, 120)
	reduced.Draw(rZero)
	if diffPixels(rMid, rZero) != 0 {
		t.Fatalf("reduced motion skeleton must ignore shimmer progress")
	}
	if countNearOpaque(rMid, theme.Color(ColorSoft), 2) <= 1000 {
		t.Fatalf("reduced motion skeleton must keep static flat fill")
	}
	if diffPixels(rMid, pMid) <= 20 {
		t.Fatalf("reduced motion skeleton must differ from animated shimmer")
	}

	// Local surface/transparency overrides and reduced transparency fallback.
	blurTheme := DefaultTheme().WithBackdropBlurAvailable(true)
	thin := NewSkeleton(blurTheme, SkeletonBlock)
	thin.Rect = Rect{0, 0, 240, 120}
	thinImg := newImage(240, 120)
	thin.Draw(thinImg)
	thinAlpha := alphaOf(thinImg, 120, 60)
	if thinAlpha <= 0 || thinAlpha >= 255 {
		t.Fatalf("translucent skeleton alpha = %d", thinAlpha)
	}
	solid := SurfaceSolid
	thin.SetSurfaceModeOverride(&solid)
	solidImg := newImage(240, 120)
	thin.Draw(solidImg)
	if alphaOf(solidImg, 120, 60) != 255 {
		t.Fatalf("local solid override must make skeleton opaque")
	}
	thin.SetSurfaceModeOverride(nil)
	reducedLevel := TransparencyReduced
	thin.SetTransparencyOverride(&reducedLevel)
	reducedImg := newImage(240, 120)
	thin.Draw(reducedImg)
	if alphaOf(reducedImg, 120, 60) != 255 {
		t.Fatalf("local reduced transparency must make skeleton opaque")
	}
	thin.SetTransparencyOverride(nil)
	reducedTheme := NewSkeleton(blurTheme.WithReducedTransparency(true), SkeletonBlock)
	reducedTheme.Rect = Rect{0, 0, 240, 120}
	rtImg := newImage(240, 120)
	reducedTheme.Draw(rtImg)
	if alphaOf(rtImg, 120, 60) != 255 {
		t.Fatalf("WithReducedTransparency must make skeleton opaque")
	}
}

func TestSpinnerRendering(t *testing.T) {
	theme := DefaultTheme()
	variants := []SpinnerVariant{SpinnerOrbit, SpinnerPrism, SpinnerFold, SpinnerEcho}
	for _, variant := range variants {
		name := variant.Key()
		s := NewSpinner(theme, variant)
		w, h := s.PreferredSize()
		if w != spinnerDefaultSize || h != spinnerDefaultSize {
			t.Fatalf("%s spinner preferred size = %dx%d", name, w, h)
		}
		s.Rect = Rect{0, 0, w, h}
		base := newImage(w, h)
		s.Draw(base)
		if !nonEmpty(base) {
			t.Fatalf("%s spinner must render", name)
		}
		if countNear(base, theme.Color(ColorPrimary), 45, 30) <= 4 {
			t.Fatalf("%s spinner must use primary ink", name)
		}

		// Angle rotates geometry and Progress drives the variant animation phase.
		s.Angle = 0
		s.Progress = 0.25
		a0 := newImage(w, h)
		s.Draw(a0)
		s.Angle = 120
		a120 := newImage(w, h)
		s.Draw(a120)
		if diffPixels(a0, a120) <= 2 {
			t.Fatalf("%s spinner Angle state must rotate render", name)
		}
		s.Angle = 0
		s.Progress = 0
		pr0 := newImage(w, h)
		s.Draw(pr0)
		s.Progress = 0.5
		prMid := newImage(w, h)
		s.Draw(prMid)
		if diffPixels(pr0, prMid) <= 4 {
			t.Fatalf("%s spinner Progress state must change render", name)
		}

		// ReducedMotion keeps a static silhouette regardless of Angle/Progress.
		reduced := NewSpinner(theme.WithReducedMotion(true), variant)
		reduced.Rect = Rect{0, 0, w, h}
		reduced.Angle = 130
		reduced.Progress = 0.7
		r1 := newImage(w, h)
		reduced.Draw(r1)
		reduced.Angle = 0
		reduced.Progress = 0
		r0 := newImage(w, h)
		reduced.Draw(r0)
		if diffPixels(r1, r0) != 0 {
			t.Fatalf("%s reduced spinner must stay static across Angle/Progress", name)
		}
		if countNear(r1, theme.Color(ColorPrimary), 45, 30) <= 2 {
			t.Fatalf("%s reduced spinner must keep a visible static silhouette", name)
		}

		// Local surface/transparency overrides scale ink opacity; reduced forces full.
		blurTheme := DefaultTheme().WithBackdropBlurAvailable(true)
		thin := NewSpinner(blurTheme, variant)
		thin.Rect = Rect{0, 0, w, h}
		thin.Progress = 0
		thinImg := newImage(w, h)
		thin.Draw(thinImg)
		thinMax := maxAlpha(thinImg)
		if thinMax <= 0 || thinMax >= 255 {
			t.Fatalf("%s translucent spinner max alpha = %d", name, thinMax)
		}
		solid := SurfaceSolid
		thin.SetSurfaceModeOverride(&solid)
		solidImg := newImage(w, h)
		thin.Draw(solidImg)
		if maxAlpha(solidImg) <= thinMax {
			t.Fatalf("%s local solid override must strengthen ink: thin=%d solid=%d",
				name, thinMax, maxAlpha(solidImg))
		}
		thin.SetSurfaceModeOverride(nil)
		reducedLevel := TransparencyReduced
		thin.SetTransparencyOverride(&reducedLevel)
		levelImg := newImage(w, h)
		thin.Draw(levelImg)
		if maxAlpha(levelImg) <= thinMax {
			t.Fatalf("%s local reduced transparency must strengthen ink", name)
		}
		thin.SetTransparencyOverride(nil)
		reducedTheme := NewSpinner(blurTheme.WithReducedTransparency(true), variant)
		reducedTheme.Rect = Rect{0, 0, w, h}
		rtImg := newImage(w, h)
		reducedTheme.Draw(rtImg)
		if maxAlpha(rtImg) <= thinMax {
			t.Fatalf("%s WithReducedTransparency must strengthen ink", name)
		}
	}

	// Fold panels use the MICRO radius bucket so local radius overrides square corners.
	fold := NewSpinner(theme, SpinnerFold)
	fold.Rect = Rect{0, 0, 24, 24}
	defaultFold := newImage(24, 24)
	fold.Draw(defaultFold)
	noneRadius := RadiusModeNone
	fold.SetRadiusModeOverride(&noneRadius)
	squareFold := newImage(24, 24)
	fold.Draw(squareFold)
	if alphaOf(squareFold, 0, 0) <= alphaOf(defaultFold, 0, 0)+20 {
		t.Fatalf("radius none must square fold panels: default=%d none=%d",
			alphaOf(defaultFold, 0, 0), alphaOf(squareFold, 0, 0))
	}
	subtle := RadiusModeSubtle
	fold.SetRadiusModeOverride(&subtle)
	subtleFold := newImage(24, 24)
	fold.Draw(subtleFold)
	if diffPixels(defaultFold, subtleFold) <= 2 {
		t.Fatalf("subtle radius must change fold panel corners")
	}

	// Sizes and empty Rect allocation.
	small := NewSpinner(theme, SpinnerOrbit)
	small.SetSize(16)
	if sw, sh := small.PreferredSize(); sw != 16 || sh != 16 || small.StrokeWidth != 2 {
		t.Fatalf("small spinner size wrong: %+v", small)
	}
	large := NewSpinner(theme, SpinnerEcho)
	large.SetSize(32)
	if lw, lh := large.PreferredSize(); lw != 32 || lh != 32 || large.StrokeWidth != 4 {
		t.Fatalf("large spinner size wrong: %+v", large)
	}
	empty := NewSpinner(theme, SpinnerPrism)
	empty.Draw(newImage(10, 10))
	if empty.Rect.W != spinnerDefaultSize || empty.Rect.H != spinnerDefaultSize {
		t.Fatalf("spinner Draw must allocate PreferredSize when Rect is empty")
	}
}

func TestFocusRingStyling(t *testing.T) {
	theme := DefaultTheme()
	shape := Rect{40, 40, 160, 48}
	radius := 12.0
	renderRing := func(th *Theme, r float64) *image.NRGBA {
		img := newImage(240, 140)
		PaintFocusRing(img, shape, r, th.Color(ColorPrimary), th)
		return img
	}
	xLeft := shape.X - 1
	yBottom := shape.Y + shape.H
	xMid := shape.X + shape.W/2
	yMid := shape.Y + shape.H/2
	yArcStart := shape.Y + shape.H - int(radius)

	// Light/dark + five palettes + ReducedMotion keep a visible static primary L,
	// with no four-sided ring, outline or glow.
	for _, mode := range []ThemeMode{ThemeLight, ThemeDark} {
		for _, palette := range []PaletteName{PaletteDefault, PaletteIce, PaletteBlush, PaletteTwilight, PaletteMidnight} {
			th := DefaultTheme().WithThemeMode(mode).WithPaletteName(palette)
			primary := th.Color(ColorPrimary)
			img := renderRing(th, radius)
			corner := img.NRGBAAt(43, 85)
			if int(corner.A) < 200 || !near(corner, primary, 20) {
				t.Fatalf("focus L corner %s/%s = %+v, want primary %+v",
					mode.Key(), palette.Key(), corner, primary)
			}
			for _, pt := range [][2]int{
				{xMid, shape.Y - 2},
				{xMid, shape.Y - 1},
				{shape.X + 40, yBottom + 2},
				{shape.X + shape.W + 1, yMid},
				{shape.X + shape.W + 2, yMid},
				{xMid + 2, yBottom + 1},
				{xLeft, yMid - 2},
			} {
				if a := int(img.NRGBAAt(pt[0], pt[1]).A); a != 0 {
					t.Fatalf("focus L %s/%s must not draw at (%d,%d), alpha=%d",
						mode.Key(), palette.Key(), pt[0], pt[1], a)
				}
			}
			if rm := renderRing(th.WithReducedMotion(true), radius); diffPixels(img, rm) != 0 {
				t.Fatalf("ReducedMotion must keep the same static focus L")
			}
		}
	}

	// Focus L is continuous along the lower half of the left edge (no dashes) and fades
	// toward the edge midpoints.
	ring := renderRing(theme, radius)
	accent := theme.Color(ColorPrimary)
	firstLeft := int(ring.NRGBAAt(xLeft, yMid+2).A)
	lastLeft := int(ring.NRGBAAt(xLeft, yArcStart-1).A)
	for y := yMid + 2; y <= yArcStart-1; y++ {
		c := ring.NRGBAAt(xLeft, y)
		if c.A == 0 || !near(c, accent, 20) {
			t.Fatalf("left focus L must be continuous primary at y=%d, got %+v", y, c)
		}
	}
	if lastLeft <= firstLeft*2 {
		t.Fatalf("left focus L must fade toward the edge midpoint: first=%d last=%d", firstLeft, lastLeft)
	}
	if a := int(ring.NRGBAAt(xLeft, yMid-1).A); a != 0 {
		t.Fatalf("left focus L must fade to zero above the midpoint, alpha=%d", a)
	}

	// Bottom edge lower-left half is continuous and fades toward the midpoint.
	firstBottom := int(ring.NRGBAAt(shape.X+int(radius)+2, yBottom).A)
	lastBottom := int(ring.NRGBAAt(xMid-2, yBottom).A)
	for x := shape.X + int(radius) + 2; x <= xMid-2; x++ {
		c := ring.NRGBAAt(x, yBottom)
		if c.A == 0 || !near(c, accent, 20) {
			t.Fatalf("bottom focus L must be continuous primary at x=%d, got %+v", x, c)
		}
	}
	if lastBottom >= firstBottom {
		t.Fatalf("bottom focus L must fade toward the edge midpoint: first=%d last=%d", firstBottom, lastBottom)
	}
	if a := int(ring.NRGBAAt(xMid+1, yBottom).A); a != 0 {
		t.Fatalf("bottom focus L must stop at the edge midpoint, alpha=%d", a)
	}

	// Rounding follows the component radius: a square shape keeps the corner highlight.
	square := renderRing(theme, 0)
	if a := int(square.NRGBAAt(shape.X-1, yBottom).A); a < 180 {
		t.Fatalf("square focus L corner alpha = %d, want visible highlight", a)
	}
	if a := int(ring.NRGBAAt(shape.X-1, yBottom).A); a != 0 {
		t.Fatalf("rounded focus L must not fill the outer square corner, alpha=%d", a)
	}

	// ReducedTransparency falls back to a solid, opaque L without the fade.
	rt := renderRing(theme.WithReducedTransparency(true), radius)
	if a := int(rt.NRGBAAt(xLeft, yMid).A); a < 200 {
		t.Fatalf("reduced transparency focus L must be solid at midpoint, alpha=%d", a)
	}
	if a := int(rt.NRGBAAt(xMid+5, yBottom).A); a != 0 {
		t.Fatalf("reduced transparency focus indicator must still be the lower-left L, alpha=%d", a)
	}

	// High contrast keeps a clear solid text-colour outline around the shape, no glow.
	hcTheme := theme.WithHighContrast(true)
	hcRing := renderRing(hcTheme, radius)
	hcText := hcTheme.Color(ColorText)
	for _, pt := range [][2]int{
		{xMid, shape.Y - 4},
		{xMid, yBottom + 3},
		{shape.X - 4, yMid},
		{shape.X + shape.W + 3, yMid},
	} {
		c := hcRing.NRGBAAt(pt[0], pt[1])
		if int(c.A) < 240 || !near(c, hcText, 12) {
			t.Fatalf("high contrast focus outline at (%d,%d) = %+v, want solid %+v",
				pt[0], pt[1], c, hcText)
		}
	}
	if a := int(hcRing.NRGBAAt(xMid, shape.Y-7).A); a != 0 {
		t.Fatalf("high contrast focus outline must not draw a glow, alpha=%d", a)
	}

	// Component integration: Button adds only the lower-left L (no focus shadow/ring).
	btn := NewButton(theme, "Focus", ButtonSecondary)
	bw, bh := btn.PreferredSize()
	btn.Rect = Rect{0, 0, bw, bh}
	baseImg := newImage(bw, bh)
	btn.Draw(baseImg)
	btn.ShowFocusRing = true
	focusImg := newImage(bw, bh)
	btn.Draw(focusImg)
	bshape := (Rect{0, 0, bw, bh}).Inset(ControlChrome)
	bradius := float64(btn.EffectiveRadius(ShapeControl))
	if diffPixels(baseImg, focusImg) <= 10 {
		t.Fatalf("button focus must draw the lower-left L highlight")
	}
	cornerCX := float64(bshape.X) + bradius
	cornerCY := float64(bshape.Y+bshape.H) - bradius
	for y := 0; y < bh; y++ {
		for x := 0; x < bw; x++ {
			ba, fa := baseImg.NRGBAAt(x, y), focusImg.NRGBAAt(x, y)
			if ba == fa {
				continue
			}
			// The L sits on the lower-left edges and rounded corner, with
			// anti-aliasing straddling the boundary pixel.
			inLeftLeg := x >= bshape.X-2 && x <= bshape.X+2 &&
				y >= bshape.Y+bshape.H/2-2 && y <= bshape.Y+bshape.H+2
			inBottomLeg := y >= bshape.Y+bshape.H-2 && y <= bshape.Y+bshape.H+2 &&
				x >= bshape.X-2 && x <= bshape.X+bshape.W/2+2
			rad := math.Hypot(float64(x)+0.5-cornerCX, float64(y)+0.5-cornerCY)
			inCorner := x <= bshape.X+int(bradius)+2 &&
				y >= bshape.Y+bshape.H-int(bradius)-2 &&
				rad >= bradius-2 && rad <= bradius+2
			if !inLeftLeg && !inBottomLeg && !inCorner {
				t.Fatalf("button focus changed pixel outside lower-left L at (%d,%d)", x, y)
			}
		}
	}

	// High contrast reaches input controls through the theme.
	field := NewTextField(hcTheme, "EMAIL")
	fw, fh := field.PreferredSize()
	field.Rect = Rect{0, 0, fw, fh}
	field.ShowFocusRing = true
	fieldImg := newImage(fw, fh)
	field.Draw(fieldImg)
	if countNear(fieldImg, hcText, 20, 230) < 100 {
		t.Fatalf("high contrast text field focus outline must be clearly visible")
	}
}

func TestFillFocusHighlightAdaptive(t *testing.T) {
	palettes := []PaletteName{PaletteDefault, PaletteIce, PaletteBlush, PaletteTwilight, PaletteMidnight}
	white := color.NRGBA{R: 0xff, G: 0xff, B: 0xff, A: 0xff}
	black := color.NRGBA{R: 0x00, G: 0x00, B: 0x00, A: 0xff}

	// Five palettes x light/dark: dark fills pair with the light on-colour, light fills
	// pair with the dark on-colour at reduced opacity, independent of the theme mode.
	for _, mode := range []ThemeMode{ThemeLight, ThemeDark} {
		for _, palette := range palettes {
			th := DefaultTheme().WithThemeMode(mode).WithPaletteName(palette)
			for _, pair := range []struct {
				fill, on ColorRole
			}{
				{ColorPrimary, ColorOnPrimary},
				{ColorDanger, ColorOnDanger},
			} {
				fill := th.Color(pair.fill)
				onFill := th.Color(pair.on)
				c, alpha := focusHighlightForFill(fill, onFill)
				if mode == ThemeLight {
					if !near(c, white, 0) || c.A != 0xff || alpha != focusHighlightAlpha {
						t.Fatalf("%s/%s %s fill wants light highlight: color=%+v alpha=%v",
							mode.Key(), palette.Key(), pair.fill.JSONKey(), c, alpha)
					}
					if ContrastRatio(c, fill) < 3 {
						t.Fatalf("%s/%s %s light highlight contrast too low", mode.Key(), palette.Key(), pair.fill.JSONKey())
					}
				} else {
					want := color.NRGBA{R: onFill.R, G: onFill.G, B: onFill.B, A: 0xff}
					if c != want || alpha != focusFillDarkAlpha {
						t.Fatalf("%s/%s %s fill wants dark translucent on-colour highlight: color=%+v alpha=%v want=%+v",
							mode.Key(), palette.Key(), pair.fill.JSONKey(), c, alpha, want)
					}
					if alpha <= 0 || alpha >= 1 {
						t.Fatalf("%s/%s %s dark highlight must be translucent: alpha=%v",
							mode.Key(), palette.Key(), pair.fill.JSONKey(), alpha)
					}
					comp := CompositeOver(WithAlpha(c, alpha), fill)
					if ContrastRatio(comp, fill) < 3 {
						t.Fatalf("%s/%s %s dark highlight contrast too low", mode.Key(), palette.Key(), pair.fill.JSONKey())
					}
				}
			}
		}
	}
	if c, alpha := focusHighlightForFill(color.NRGBA{R: 0xff, G: 0xff, B: 0xff, A: 0xff}, white); !near(c, black, 0) || alpha != focusFillDarkAlpha {
		t.Fatalf("light fill with light on-colour must fall back to dark highlight: %+v %v", c, alpha)
	}
	if c, alpha := focusHighlightForFill(color.NRGBA{R: 0x10, G: 0x10, B: 0x10, A: 0xff}, color.NRGBA{R: 0x10, G: 0x10, B: 0x10, A: 0xff}); !near(c, white, 0) || alpha != focusHighlightAlpha {
		t.Fatalf("dark fill with dark on-colour must fall back to light highlight: %+v %v", c, alpha)
	}

	// Primary/danger filled buttons adapt the L highlight to their fill across five palettes
	// and both themes.
	for _, mode := range []ThemeMode{ThemeLight, ThemeDark} {
		for _, palette := range palettes {
			th := DefaultTheme().WithThemeMode(mode).WithPaletteName(palette)
			for _, variant := range []ButtonVariant{ButtonPrimary, ButtonDanger} {
				btn := NewButton(th, "GO", variant)
				w, h := btn.PreferredSize()
				btn.Rect = Rect{0, 0, w, h}
				base := newImage(w, h)
				btn.Draw(base)
				btn.ShowFocusRing = true
				focus := newImage(w, h)
				btn.Draw(focus)
				shape := (Rect{0, 0, w, h}).Inset(ControlChrome)
				radius := int(btn.EffectiveRadius(ShapeControl))
				x := shape.X + radius + 4
				y := shape.Y + shape.H
				onFill := th.Color(ColorOnPrimary)
				if variant == ButtonDanger {
					onFill = th.Color(ColorOnDanger)
				}
				bp, fp := base.NRGBAAt(x, y), focus.NRGBAAt(x, y)
				if mode == ThemeLight && !near(onFill, white, 0) {
					t.Fatalf("%s/%s light button on-colour must be light: %+v", mode.Key(), palette.Key(), onFill)
				}
				if mode == ThemeDark && RelativeLuminance(onFill) >= focusFillDarkThreshold {
					t.Fatalf("%s/%s dark button on-colour must be dark: %+v", mode.Key(), palette.Key(), onFill)
				}
				if !near(fp, onFill, 40) {
					t.Fatalf("%s/%s filled button %d focus must use fill on-colour: base=%+v focus=%+v want=%+v",
						mode.Key(), palette.Key(), variant, bp, fp, onFill)
				}
			}
		}
	}

	// Secondary button keeps the original primary highlight.
	light := DefaultTheme()
	secondary := NewButton(light, "EDIT", ButtonSecondary)
	sw, sh := secondary.PreferredSize()
	secondary.Rect = Rect{0, 0, sw, sh}
	secondary.ShowFocusRing = true
	secImg := newImage(sw, sh)
	secondary.Draw(secImg)
	secShape := (Rect{0, 0, sw, sh}).Inset(ControlChrome)
	secRadius := int(secondary.EffectiveRadius(ShapeControl))
	secPx := secImg.NRGBAAt(secShape.X+secRadius+4, secShape.Y+secShape.H)
	if !near(secPx, light.Color(ColorPrimary), 12) {
		t.Fatalf("secondary button focus must keep primary highlight: got %+v", secPx)
	}

	// Checked switch uses the adaptive highlight; unchecked keeps primary.
	for _, mode := range []ThemeMode{ThemeLight, ThemeDark} {
		th := DefaultTheme().WithThemeMode(mode)
		for _, checked := range []bool{true, false} {
			sw := NewSwitch(th, checked)
			w, h := sw.PreferredSize()
			sw.Rect = Rect{0, 0, w, h}
			base := newImage(w, h)
			sw.Draw(base)
			sw.ShowFocusRing = true
			focus := newImage(w, h)
			sw.Draw(focus)
			trackX := (w - switchTrackWidth) / 2
			trackY := (h - switchTrackHeight) / 2
			radius := int(sw.EffectiveRadius(ShapeMicro))
			x := trackX + radius + 3
			y := trackY + switchTrackHeight
			bp, fp := base.NRGBAAt(x, y), focus.NRGBAAt(x, y)
			if checked {
				if !near(fp, th.Color(ColorOnPrimary), 35) {
					t.Fatalf("%s checked switch focus must use fill on-colour: base=%+v focus=%+v", mode.Key(), bp, fp)
				}
			} else if !near(fp, th.Color(ColorPrimary), 70) {
				t.Fatalf("%s unchecked switch focus must keep primary highlight: base=%+v focus=%+v", mode.Key(), bp, fp)
			}
		}
	}

	// Checked/indeterminate checkbox uses adaptive highlight; unchecked keeps primary.
	for _, mode := range []ThemeMode{ThemeLight, ThemeDark} {
		th := DefaultTheme().WithThemeMode(mode)
		for _, state := range []struct {
			name          string
			checked       bool
			indeterminate bool
		}{
			{"checked", true, false},
			{"indeterminate", false, true},
			{"unchecked", false, false},
		} {
			cb := NewCheckbox(th, "", false)
			if state.indeterminate {
				cb.SetIndeterminate(true)
			} else {
				cb.SetChecked(state.checked)
			}
			w, h := cb.PreferredSize()
			cb.Rect = Rect{0, 0, w, h}
			base := newImage(w, h)
			cb.Draw(base)
			cb.ShowFocusRing = true
			focus := newImage(w, h)
			cb.Draw(focus)
			boxX := ControlChrome
			boxY := (h - checkboxBoxSize) / 2
			x := boxX + 2
			y := boxY + checkboxBoxSize - 2
			bp, fp := base.NRGBAAt(x, y), focus.NRGBAAt(x, y)
			if state.checked || state.indeterminate {
				if !near(fp, th.Color(ColorOnPrimary), 35) {
					t.Fatalf("%s %s checkbox focus must use fill on-colour: base=%+v focus=%+v",
						mode.Key(), state.name, bp, fp)
				}
			} else if !near(fp, th.Color(ColorPrimary), 25) {
				t.Fatalf("%s unchecked checkbox focus must keep primary highlight: base=%+v focus=%+v",
					mode.Key(), bp, fp)
			}
		}
	}

	// Selected radio uses adaptive highlight; unselected keeps primary.
	for _, mode := range []ThemeMode{ThemeLight, ThemeDark} {
		th := DefaultTheme().WithThemeMode(mode)
		for _, selected := range []bool{true, false} {
			radio := NewRadio(th, "", selected)
			w, h := radio.PreferredSize()
			radio.Rect = Rect{0, 0, w, h}
			base := newImage(w, h)
			radio.Draw(base)
			radio.ShowFocusRing = true
			focus := newImage(w, h)
			radio.Draw(focus)
			boxX := ControlChrome
			boxY := (h - radioBoxSize) / 2
			x := boxX + 2
			y := boxY + radioBoxSize - 2
			bp, fp := base.NRGBAAt(x, y), focus.NRGBAAt(x, y)
			if selected {
				if !near(fp, th.Color(ColorOnPrimary), 25) {
					t.Fatalf("%s selected radio focus must use fill on-colour: base=%+v focus=%+v", mode.Key(), bp, fp)
				}
			} else if !near(fp, th.Color(ColorPrimary), 25) {
				t.Fatalf("%s unselected radio focus must keep primary highlight: base=%+v focus=%+v", mode.Key(), bp, fp)
			}
		}
	}

	// Adaptive fallbacks: a light fill over the dark theme renders a translucent dark
	// onPrimary highlight normally, solid under ReducedTransparency, static under
	// ReducedMotion, and uses the text-colour outline under HighContrast.
	dark := DarkTheme()
	shape := Rect{40, 40, 160, 48}
	radius := 12.0
	x := shape.X + int(radius) + 3
	y := shape.Y + shape.H
	darkOnPrimary := dark.Color(ColorOnPrimary)
	normal := newImage(240, 140)
	paintFocusRingOnFill(normal, shape, radius, dark.Color(ColorPrimary), darkOnPrimary, dark)
	px := normal.NRGBAAt(x, y)
	if !near(px, darkOnPrimary, 0) || px.A == 0 || px.A >= 220 {
		t.Fatalf("dark highlight must be translucent dark onPrimary, got %+v", px)
	}
	reduced := newImage(240, 140)
	paintFocusRingOnFill(reduced, shape, radius, dark.Color(ColorPrimary), darkOnPrimary, dark.WithReducedTransparency(true))
	if rpx := reduced.NRGBAAt(x, y); !near(rpx, darkOnPrimary, 0) || rpx.A < 240 {
		t.Fatalf("reduced transparency must keep a solid L, got %+v", rpx)
	}
	still := newImage(240, 140)
	paintFocusRingOnFill(still, shape, radius, dark.Color(ColorPrimary), darkOnPrimary, dark.WithReducedMotion(true))
	if diffPixels(normal, still) != 0 {
		t.Fatalf("ReducedMotion must keep the same static adaptive highlight")
	}
	hc := newImage(240, 140)
	paintFocusRingOnFill(hc, shape, radius, dark.Color(ColorPrimary), darkOnPrimary, dark.WithHighContrast(true))
	hcRef := newImage(240, 140)
	PaintFocusRing(hcRef, shape, radius, dark.Color(ColorPrimary), dark.WithHighContrast(true))
	if diffPixels(hc, hcRef) != 0 {
		t.Fatalf("HighContrast must keep the same solid outline independent of fill")
	}
	if c := hc.NRGBAAt(shape.X+shape.W/2, shape.Y-4); int(c.A) < 240 || !near(c, dark.Color(ColorText), 12) {
		t.Fatalf("high contrast adaptive fill outline = %+v, want text colour", c)
	}
}
