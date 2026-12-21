// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import (
	"encoding/json"
	"image"
	"image/color"
	"math"
	"os"
	"path/filepath"
	"strings"
	"testing"
)

func TestTokensAlignWithFoundations(t *testing.T) {
	raw, err := os.ReadFile(filepath.Join("..", "..", "foundations", "tokens.json"))
	if err != nil {
		t.Fatalf("read ../../foundations/tokens.json: %v", err)
	}
	var tokens map[string]any
	if err := json.Unmarshal(raw, &tokens); err != nil {
		t.Fatalf("parse tokens.json: %v", err)
	}

	checkStr(t, "tokens.name", str(t, get(tokens, "name")), DesignLanguageName)
	checkStr(t, "tokens.version", str(t, get(tokens, "version")), DesignLanguageVersion)

	defaults := obj(t, tokens["defaults"])
	if ThemeModeFromKey(str(t, defaults["theme"])) != ThemeLight {
		t.Fatalf("default theme mismatch: %v", defaults["theme"])
	}
	if PaletteNameFromKey(str(t, defaults["palette"])) != PaletteDefault {
		t.Fatalf("default palette mismatch: %v", defaults["palette"])
	}
	if DensityFromKey(str(t, defaults["density"])) != DensityComfortable {
		t.Fatalf("default density mismatch: %v", defaults["density"])
	}
	if SurfaceModeFromKey(str(t, defaults["surface"])) != SurfaceFrosted {
		t.Fatalf("default surface mismatch: %v", defaults["surface"])
	}
	if TransparencyLevelFromKey(str(t, defaults["transparency"])) != TransparencyMica {
		t.Fatalf("default transparency mismatch: %v", defaults["transparency"])
	}
	if RadiusModeFromKey(str(t, defaults["radius"])) != RadiusModeDefault {
		t.Fatalf("default radius mismatch: %v", defaults["radius"])
	}

	// Themes: semantic colours, highlight, shadows and shadowFloat.
	for _, mode := range []ThemeMode{ThemeLight, ThemeDark} {
		modeKey := mode.Key()
		colors := obj(t, get(tokens, "themes", modeKey, "color"))
		for key, value := range colors {
			role, ok := ColorRoleFromJSONKey(key)
			if !ok {
				t.Fatalf("unknown colour role in tokens.json: %s", key)
			}
			checkColor(t, "themes."+modeKey+".color."+key,
				PaletteColor(PaletteDefault, mode, role), str(t, value))
		}
		hl := obj(t, get(tokens, "themes", modeKey, "highlight"))
		checkColor(t, "themes."+modeKey+".highlight.color", HighlightColor(mode), str(t, hl["color"]))
		checkClose(t, "themes."+modeKey+".highlight.opacity", HighlightOpacity(mode), num(t, hl["opacity"]))

		checkShadows(t, "themes."+modeKey+".shadow", arr(t, get(tokens, "themes", modeKey, "shadow")), Shadows(mode))
		checkShadows(t, "themes."+modeKey+".shadowFloat",
			arr(t, get(tokens, "themes", modeKey, "shadowFloat")), ShadowsFloat(mode))
	}

	// Five palettes x two themes x 26 roles.
	palettes := obj(t, tokens["palettes"])
	paletteNames := []PaletteName{PaletteDefault, PaletteIce, PaletteBlush, PaletteTwilight, PaletteMidnight}
	if len(paletteNames) != 5 {
		t.Fatalf("expected five palettes")
	}
	for _, name := range paletteNames {
		expectedLabel := str(t, get(tokens, "palettes", name.Key(), "label"))
		checkStr(t, "palettes."+name.Key()+".label", name.Label(), expectedLabel)
		for _, mode := range []ThemeMode{ThemeLight, ThemeDark} {
			values := obj(t, get(palettes, name.Key(), mode.Key()))
			if len(values) != int(ColorRoleCount) {
				t.Fatalf("palette %s/%s has %d roles, want %d", name.Key(), mode.Key(), len(values), ColorRoleCount)
			}
			for i := 0; i < int(ColorRoleCount); i++ {
				role := ColorRole(i)
				value, ok := values[role.JSONKey()]
				if !ok {
					t.Fatalf("missing role %s in palette %s/%s", role.JSONKey(), name.Key(), mode.Key())
				}
				checkColor(t, "palettes."+name.Key()+"."+mode.Key()+"."+role.JSONKey(),
					PaletteColor(name, mode, role), str(t, value))
			}
		}
	}
	if PaletteNameFromKey("unknown-palette") != PaletteDefault {
		t.Fatalf("unknown palette must resolve to default")
	}
	if PaletteNameFromKey("ICE") != PaletteIce {
		t.Fatalf("palette lookup must be case-insensitive")
	}

	// Radius scales and modes.
	radius := obj(t, tokens["radius"])
	checkInt(t, "radius.sm", RadiusSM, int(num(t, radius["sm"])))
	checkInt(t, "radius.md", RadiusMD, int(num(t, radius["md"])))
	checkInt(t, "radius.lg", RadiusLG, int(num(t, radius["lg"])))
	checkInt(t, "radius.xl", RadiusXL, int(num(t, radius["xl"])))
	subtle := obj(t, get(tokens, "radiusModes", "subtle"))
	checkInt(t, "radiusModes.subtle.panel", RadiusSubtlePanel, int(num(t, subtle["panel"])))
	checkInt(t, "radiusModes.subtle.control", RadiusSubtleControl, int(num(t, subtle["control"])))
	checkInt(t, "radiusModes.subtle.micro", RadiusSubtleMicro, int(num(t, subtle["micro"])))
	checkInt(t, "radiusModes.none", RadiusNone, int(num(t, get(tokens, "radiusModes", "none"))))
	for _, tc := range []struct {
		shape  RadiusShape
		mode   RadiusMode
		expect int
	}{
		{ShapePanel, RadiusModeDefault, 24},
		{ShapeControl, RadiusModeDefault, 12},
		{ShapeMicro, RadiusModeDefault, 8},
		{ShapePanel, RadiusModeSubtle, 10},
		{ShapeControl, RadiusModeSubtle, 6},
		{ShapeMicro, RadiusModeSubtle, 3},
		{ShapePanel, RadiusModeNone, 0},
		{ShapeControl, RadiusModeNone, 0},
		{ShapeMicro, RadiusModeNone, 0},
	} {
		checkInt(t, "RadiusShape."+tc.mode.Key(), tc.expect, tc.shape.Radius(tc.mode))
	}

	// Spacing and density.
	spacing := arr(t, tokens["spacing"])
	if len(spacing) != len(Spacing) {
		t.Fatalf("spacing length %d, want %d", len(spacing), len(Spacing))
	}
	for i := range spacing {
		checkInt(t, "spacing", Spacing[i], int(num(t, spacing[i])))
	}
	for _, d := range []Density{DensityCompact, DensityComfortable, DensitySpacious} {
		entry := obj(t, get(tokens, "density", d.Key()))
		checkInt(t, "density."+d.Key()+".controlHeight", d.ControlHeight(), int(num(t, entry["controlHeight"])))
		checkInt(t, "density."+d.Key()+".cardPadding", d.CardPadding(), int(num(t, entry["cardPadding"])))
	}

	// Surface modes and nested layers.
	surfaceModes := obj(t, tokens["surfaceModes"])
	checkStr(t, "surfaceModes.default", str(t, surfaceModes["default"]), SurfaceFrosted.Key())
	checkStr(t, "surfaceModes.overrideAttribute", str(t, surfaceModes["overrideAttribute"]), "data-ae-surface")
	for _, key := range []string{"solid", "mica", "frosted", "ultra"} {
		mode := SurfaceModeFromKey(key)
		checkStr(t, "surfaceModes mode key", mode.Key(), key)
		m := obj(t, get(surfaceModes, "modes", key))
		checkClose(t, "surfaceModes."+key+".opacity.light", mode.Opacity(ThemeLight), num(t, get(m, "opacity", "light")))
		checkClose(t, "surfaceModes."+key+".opacity.dark", mode.Opacity(ThemeDark), num(t, get(m, "opacity", "dark")))
		checkInt(t, "surfaceModes."+key+".blur", mode.BlurRadius(), int(num(t, m["blur"])))
		checkClose(t, "surfaceModes."+key+".controlOpacity.action",
			mode.ActionControlOpacity(), num(t, get(m, "controlOpacity", "action")))
		checkClose(t, "surfaceModes."+key+".controlOpacity.status",
			mode.StatusControlOpacity(), num(t, get(m, "controlOpacity", "status")))
		checkStr(t, "surfaceModes."+key+".label.zh", mode.LabelZh(), str(t, get(m, "label", "zh")))
		checkStr(t, "surfaceModes."+key+".label.en", mode.LabelEn(), str(t, get(m, "label", "en")))
	}
	nested := obj(t, surfaceModes["nestedLayers"])
	checkInt(t, "nestedLayers.maxDepth", NestedMaxDepth, int(num(t, nested["maxDepth"])))
	steps := obj(t, nested["opacityStep"])
	for _, mode := range []SurfaceMode{SurfaceSolid, SurfaceMica, SurfaceFrosted, SurfaceUltra} {
		checkClose(t, "nestedLayers.opacityStep."+mode.Key(),
			mode.LayerOpacityStep(), num(t, steps[mode.Key()]))
	}
	levels := arr(t, nested["levels"])
	if len(levels) != 3 {
		t.Fatalf("nestedLayers.levels length %d, want 3", len(levels))
	}
	for i, raw := range levels {
		level := obj(t, raw)
		depth := int(num(t, level["depth"]))
		checkInt(t, "nestedLayers.levels.depth", i+1, depth)
		checkStr(t, "nestedLayers.levels.tint", NestedTint(depth).JSONKey(), str(t, level["tint"]))
		checkClose(t, "nestedLayers.levels.mix", NestedMix(depth), num(t, level["mix"]))
	}

	// Transparency levels and reduced fallback.
	tl := obj(t, get(tokens, "transparencyLevels", "levels"))
	for _, key := range []string{"mica", "frosted", "ultra"} {
		level := TransparencyLevelFromKey(key)
		entry := obj(t, tl[key])
		fill := obj(t, entry["fillOpacity"])
		state := obj(t, entry["stateOpacity"])
		for _, mode := range []ThemeMode{ThemeLight, ThemeDark} {
			mk := mode.Key()
			f := obj(t, fill[mk])
			checkClose(t, key+".fillOpacity."+mk+".soft", level.SoftOpacity(mode), num(t, f["soft"]))
			checkClose(t, key+".fillOpacity."+mk+".frosted", level.FrostedOpacity(mode), num(t, f["frosted"]))
			checkClose(t, key+".fillOpacity."+mk+".glass", level.GlassOpacity(mode), num(t, f["glass"]))
			s := obj(t, state[mk])
			checkClose(t, key+".stateOpacity."+mk+".action", level.ActionOpacity(mode), num(t, s["action"]))
			checkClose(t, key+".stateOpacity."+mk+".status", level.StatusOpacity(mode), num(t, s["status"]))
			checkClose(t, key+".stateOpacity."+mk+".track", level.TrackOpacity(mode), num(t, s["track"]))
			checkClose(t, key+".stateOpacity."+mk+".tableHead", level.TableHeadOpacity(mode), num(t, s["tableHead"]))
			checkClose(t, key+".stateOpacity."+mk+".tableRow", level.TableRowOpacity(mode), num(t, s["tableRow"]))
			checkClose(t, key+".stateOpacity."+mk+".tableHover", level.TableHoverOpacity(mode), num(t, s["tableHover"]))
		}
		wash := obj(t, entry["washOpacity"])
		checkClose(t, key+".washOpacity.start", level.WashStartOpacity(), num(t, wash["start"]))
		checkClose(t, key+".washOpacity.middle", level.WashMiddleOpacity(), num(t, wash["middle"]))
		checkClose(t, key+".washOpacity.end", level.WashEndOpacity(), num(t, wash["end"]))
		checkClose(t, key+".dialogBackdropOpacity", level.DialogBackdropOpacity(), num(t, entry["dialogBackdropOpacity"]))
		checkStr(t, key+".label.zh", level.LabelZh(), str(t, get(entry, "label", "zh")))
		checkStr(t, key+".label.en", level.LabelEn(), str(t, get(entry, "label", "en")))
	}
	reduced := obj(t, tokens["reducedTransparency"])
	checkInt(t, "reducedTransparency.blur", ReducedBlur, int(num(t, reduced["blur"])))
	checkClose(t, "reducedTransparency.fillOpacity", ReducedFillOpacity, num(t, reduced["fillOpacity"]))
	if !TransparencyLevelFromKey(str(t, reduced["attributeValue"])).IsReduced() {
		t.Fatalf("reduced attribute value must map to reduced level")
	}
	if !TransparencyReduced.IsReduced() || TransparencyMica.IsReduced() {
		t.Fatalf("IsReduced mismatch")
	}

	// Control glass.
	cg := obj(t, tokens["controlGlass"])
	checkClose(t, "controlGlass.actionOpacity", ControlGlassActionOpacity, num(t, cg["actionOpacity"]))
	for _, mode := range []ThemeMode{ThemeLight, ThemeDark} {
		mk := mode.Key()
		checkClose(t, "controlGlass.statusOpacity."+mk, ControlGlassStatusOpacity,
			num(t, get(cg, "statusOpacity", mk)))
		checkClose(t, "controlGlass.trackOpacity."+mk, ControlGlassTrackOpacity,
			num(t, get(cg, "trackOpacity", mk)))
		ink := obj(t, cg[mk])
		checkColor(t, "controlGlass."+mk+".actionInk", ActionInk(mode), str(t, ink["actionInk"]))
		checkColor(t, "controlGlass."+mk+".dangerInk", DangerInk(mode), str(t, ink["dangerInk"]))
		checkColor(t, "controlGlass."+mk+".trackInk", TrackInk(mode), str(t, ink["trackInk"]))
	}

	// Typography.
	fontStack := arr(t, get(tokens, "typography", "font"))
	if len(fontStack) != len(FontCandidates) {
		t.Fatalf("typography.font length %d, want %d", len(fontStack), len(FontCandidates))
	}
	for i := range fontStack {
		checkStr(t, "typography.font", FontCandidates[i], str(t, fontStack[i]))
	}
	for _, role := range []TypographyRole{RoleDisplay, RolePageTitle, RoleSectionTitle, RoleBody, RoleControl, RoleCaption} {
		metrics := obj(t, get(tokens, "typography", "roles", role.Key()))
		checkInt(t, "typography."+role.Key()+".size", role.Size(), int(num(t, metrics["size"])))
		checkInt(t, "typography."+role.Key()+".lineHeight", role.LineHeight(), int(num(t, metrics["lineHeight"])))
		checkInt(t, "typography."+role.Key()+".weight", role.Weight(), int(num(t, metrics["weight"])))
	}

	// Motion.
	motion := obj(t, tokens["motion"])
	checkInt(t, "motion.fast", MotionFastMs, int(num(t, motion["fast"])))
	checkInt(t, "motion.slow", MotionSlowMs, int(num(t, motion["slow"])))
	checkInt(t, "motion.reduced", MotionReducedMs, int(num(t, motion["reduced"])))
	checkCurve(t, "motion.ease", MotionEase[:], arr(t, motion["ease"]))
	press := obj(t, motion["press"])
	checkClose(t, "motion.press.scale", MotionPressScale, num(t, press["scale"]))
	checkInt(t, "motion.press.duration", MotionPressDuration, int(num(t, press["duration"])))
	checkCurve(t, "motion.press.releaseEase", MotionReleaseEase[:], arr(t, press["releaseEase"]))

	// Lighting, ambient, directional shadow.
	checkStr(t, "lighting.source", str(t, get(tokens, "lighting", "source")), LightingSource)
	checkClose(t, "lighting.highlightEnd", HighlightEnd, num(t, get(tokens, "lighting", "highlightEnd")))
	ambientRoles := arr(t, get(tokens, "ambient", "colorRoles"))
	if len(ambientRoles) != 2 {
		t.Fatalf("ambient.colorRoles length %d, want 2", len(ambientRoles))
	}
	for i, key := range []ColorRole{ColorMist, ColorPeach} {
		checkStr(t, "ambient.colorRoles", key.JSONKey(), str(t, ambientRoles[i]))
	}
	checkInt(t, "ambient.blurReference", AmbientBlurReference, int(num(t, get(tokens, "ambient", "blurReference"))))
	checkClose(t, "ambient.tintOpacity.start", AmbientWashStart, num(t, get(tokens, "ambient", "tintOpacity", "start")))
	checkClose(t, "ambient.tintOpacity.middle", AmbientWashMiddle, num(t, get(tokens, "ambient", "tintOpacity", "middle")))
	checkClose(t, "ambient.tintOpacity.end", AmbientWashEnd, num(t, get(tokens, "ambient", "tintOpacity", "end")))
	tintPairs := obj(t, get(tokens, "ambient", "tintPairs"))
	for _, key := range []string{"mist", "iris", "peach", "mint"} {
		role, _ := ColorRoleFromJSONKey(key)
		checkStr(t, "ambient.tintPairs."+key, TintPair(role).JSONKey(), str(t, tintPairs[key]))
	}
	directional := obj(t, tokens["shadowDirectional"])
	for _, mode := range []ThemeMode{ThemeLight, ThemeDark} {
		s := obj(t, directional[mode.Key()])
		spec := ShadowDirectional(mode)
		checkClose(t, "shadowDirectional."+mode.Key()+".x", spec.X, num(t, s["x"]))
		checkClose(t, "shadowDirectional."+mode.Key()+".y", spec.Y, num(t, s["y"]))
		checkClose(t, "shadowDirectional."+mode.Key()+".blur", spec.Blur, num(t, s["blur"]))
		checkClose(t, "shadowDirectional."+mode.Key()+".spread", spec.Spread, num(t, s["spread"]))
		checkClose(t, "shadowDirectional."+mode.Key()+".opacity", spec.Opacity, num(t, s["opacity"]))
		checkColor(t, "shadowDirectional."+mode.Key()+".color", spec.Color, str(t, s["color"]))
	}
}

func TestSurfaceResolver(t *testing.T) {
	base := DefaultTheme()
	if base.BackdropBlurAvailable {
		t.Fatalf("default theme must not assume backdrop blur")
	}
	fallback := ResolveSurface(base, nil, nil)
	if fallback.Translucent || fallback.FillOpacity != 1 || fallback.BlurRadius != 0 ||
		fallback.ActionOpacity != 1 || fallback.StatusOpacity != 1 {
		t.Fatalf("default fallback must be opaque/blur 0: %+v", fallback)
	}
	if fallback.WashStartOpacity != 0.12 || fallback.WashMiddleOpacity != 0.05 || fallback.WashEndOpacity != 0.14 {
		t.Fatalf("fallback keeps mica wash: %+v", fallback)
	}

	translucent := base.WithBackdropBlurAvailable(true)
	frosted := ResolveSurface(translucent.WithSurfaceMode(SurfaceFrosted), nil, nil)
	if !frosted.Translucent || frosted.FillOpacity != 0.40 || frosted.BlurRadius != 20 {
		t.Fatalf("frosted light resolved wrong: %+v", frosted)
	}
	if frosted.ActionOpacity != 0.86 || frosted.StatusOpacity != 0.86 {
		t.Fatalf("frosted control opacity wrong: %+v", frosted)
	}
	if frosted.SoftOpacity != 0.94 || frosted.TrackOpacity != 0.84 {
		t.Fatalf("frosted level opacities wrong: %+v", frosted)
	}

	mica := ResolveSurface(translucent.WithSurfaceMode(SurfaceMica), nil, nil)
	frost := ResolveSurface(translucent.WithSurfaceMode(SurfaceFrosted), nil, nil)
	ultra := ResolveSurface(translucent.WithSurfaceMode(SurfaceUltra), nil, nil)
	solid := ResolveSurface(translucent.WithSurfaceMode(SurfaceSolid), nil, nil)
	if solid.Translucent || solid.FillOpacity != 1 || solid.BlurRadius != 0 {
		t.Fatalf("solid must stay opaque even with backdrop capability: %+v", solid)
	}
	if !(mica.FillOpacity > frost.FillOpacity && frost.FillOpacity > ultra.FillOpacity) {
		t.Fatalf("fill ordering mica>frosted>ultra violated: %v %v %v",
			mica.FillOpacity, frost.FillOpacity, ultra.FillOpacity)
	}
	if mica.ActionOpacity != 0.92 || ultra.ActionOpacity != 0.84 {
		t.Fatalf("control opacity resolution wrong: mica=%v ultra=%v", mica.ActionOpacity, ultra.ActionOpacity)
	}
	// Local transparency override composes with surface mode.
	level := TransparencyFrosted
	custom := ResolveSurface(translucent.WithSurfaceMode(SurfaceFrosted), nil, &level)
	if custom.FillOpacity != 0.40 || custom.SoftOpacity != 0.90 || custom.TrackOpacity != 0.62 ||
		custom.ActionOpacity != 0.86 || custom.StatusOpacity != 0.86 {
		t.Fatalf("transparency override composition wrong: %+v", custom)
	}
	ultraLevel := TransparencyUltra
	customUltra := ResolveSurface(translucent.WithSurfaceMode(SurfaceUltra), nil, &ultraLevel)
	if customUltra.WashStartOpacity != 0.08 || customUltra.TrackOpacity != 0.36 || customUltra.ActionOpacity != 0.82 {
		t.Fatalf("ultra transparency override wrong: %+v", customUltra)
	}

	reducedFlag := ResolveSurface(translucent.WithReducedTransparency(true), nil, nil)
	if reducedFlag.Translucent || reducedFlag.FillOpacity != 1 || reducedFlag.BlurRadius != 0 {
		t.Fatalf("reduced flag must force opaque fallback: %+v", reducedFlag)
	}
	reducedLevel := ResolveSurface(translucent, nil, &[]TransparencyLevel{TransparencyReduced}[0])
	if reducedLevel.Translucent || reducedLevel.FillOpacity != 1 || reducedLevel.WashStartOpacity != 0.12 {
		t.Fatalf("reduced level must force opaque fallback with mica wash: %+v", reducedLevel)
	}
	// Local surface override wins over theme.
	solidOverride := SurfaceSolid
	over := ResolveSurface(translucent, &solidOverride, nil)
	if over.Translucent || over.SurfaceMode != SurfaceSolid {
		t.Fatalf("local solid override must win: %+v", over)
	}
	// Dark values.
	darkFrosted := ResolveSurface(translucent.WithThemeMode(ThemeDark).WithSurfaceMode(SurfaceFrosted), nil, nil)
	if darkFrosted.FillOpacity != 0.52 || darkFrosted.BlurRadius != 20 {
		t.Fatalf("dark frosted values wrong: %+v", darkFrosted)
	}
	darkMica := ResolveSurface(translucent.WithThemeMode(ThemeDark).WithSurfaceMode(SurfaceMica), nil, nil)
	if darkMica.FillOpacity != 0.88 {
		t.Fatalf("dark mica fill wrong: %v", darkMica.FillOpacity)
	}
	// Nested opacity step ordering.
	if !(SurfaceFrosted.LayerOpacityStep() > SurfaceMica.LayerOpacityStep() &&
		SurfaceMica.LayerOpacityStep() > SurfaceSolid.LayerOpacityStep()) {
		t.Fatalf("nested layer step ordering wrong")
	}
}

func TestEasing(t *testing.T) {
	if Ease(0) != 0 || Ease(1) != 1 {
		t.Fatalf("Ease endpoints wrong: %v %v", Ease(0), Ease(1))
	}
	if ReleaseEase(0) != 0 || ReleaseEase(1) != 1 {
		t.Fatalf("ReleaseEase endpoints wrong")
	}
	prev := 0.0
	for i := 1; i <= 10; i++ {
		v := Ease(float64(i) / 10.0)
		if v < prev-1e-6 {
			t.Fatalf("Ease not monotonic at %v", float64(i)/10.0)
		}
		prev = v
	}
	if Ease(0.5) <= 0.5 {
		t.Fatalf("Ease(0.5)=%v should accelerate past linear", Ease(0.5))
	}
	if got := CubicBezier(0.2, 0.8, 0.2, 1, 0.25); math.Abs(got-Ease(0.25)) > 1e-9 {
		t.Fatalf("CubicBezier mismatch: %v vs %v", got, Ease(0.25))
	}
	// Release ease overshoots above 1 somewhere (spring-like release curve).
	overshoot := false
	for i := 0; i <= 100; i++ {
		if ReleaseEase(float64(i)/100.0) > 1.001 {
			overshoot = true
			break
		}
	}
	if !overshoot {
		t.Fatalf("release ease should overshoot")
	}
}

func TestControlMetricsAlignWithTokens(t *testing.T) {
	raw, err := os.ReadFile(filepath.Join("..", "..", "foundations", "tokens.json"))
	if err != nil {
		t.Fatalf("read ../../foundations/tokens.json: %v", err)
	}
	var tokens map[string]any
	if err := json.Unmarshal(raw, &tokens); err != nil {
		t.Fatalf("parse tokens.json: %v", err)
	}
	spacing := arr(t, tokens["spacing"])
	sp := func(i int) int {
		t.Helper()
		if i < 0 || i >= len(spacing) {
			t.Fatalf("spacing index %d out of range", i)
		}
		return int(num(t, spacing[i]))
	}
	checkInt(t, "checkboxLabelGap=spacing[1]", checkboxLabelGap, sp(1))
	checkInt(t, "radioLabelGap=spacing[1]", radioLabelGap, sp(1))
	checkInt(t, "alertMinHeight=spacing[6]", alertMinHeight, sp(6))
	checkInt(t, "alertPaddingV=spacing[2]", alertPaddingV, sp(2))
	checkInt(t, "alertPaddingH=spacing[3]", alertPaddingH, sp(3))
	checkInt(t, "alertContentGap=spacing[2]", alertContentGap, sp(2))
	checkInt(t, "alertDotSize=spacing[1]", alertDotSize, sp(1))
	checkInt(t, "alertTitleGap=spacing[0]", alertTitleGap, sp(0))
	checkInt(t, "tabsPadding=spacing[0]", tabsPadding, sp(0))
	checkInt(t, "tabsGap=spacing[0]", tabsGap, sp(0))
	checkInt(t, "tabsHorizontalPadding=spacing[2]", tabsHorizontalPadding, sp(2))
	checkInt(t, "tabsMinWidth=spacing[6]", tabsMinWidth, sp(6))
	checkInt(t, "sliderPreferredWidth=spacing[6]*5", sliderPreferredWidth, sp(6)*5)
	checkInt(t, "progressPreferredWidth=spacing[6]*5", progressPreferredWidth, sp(6)*5)

	density := obj(t, tokens["density"])
	for _, tc := range []struct {
		key     string
		density Density
	}{
		{"compact", DensityCompact},
		{"comfortable", DensityComfortable},
		{"spacious", DensitySpacious},
	} {
		info := obj(t, density[tc.key])
		controlHeight := int(num(t, info["controlHeight"]))
		theme := DefaultTheme().WithDensity(tc.density)
		slider := NewSlider(theme, 0, 100, 0)
		_, sliderH := slider.PreferredSize()
		checkInt(t, "sliderPreferredHeight."+tc.key, sliderH, controlHeight+ControlChrome*2)
		tabs := NewTabs(theme)
		tabs.AddTab("A")
		_, tabsH := tabs.PreferredSize()
		checkInt(t, "tabsPreferredHeight."+tc.key, tabsH, controlHeight+ControlChrome*2)
		checkbox := NewCheckbox(theme, "A", false)
		_, checkboxH := checkbox.PreferredSize()
		expectedCheckboxH := maxInt(checkboxBoxSize, RoleControl.LineHeight()) + ControlChrome*2
		checkInt(t, "checkboxPreferredHeight."+tc.key, checkboxH, expectedCheckboxH)
	}

	// Advanced control metrics derived from tokens.spacing and density.
	checkInt(t, "inputHorizontalPadding=spacing[2]", inputHorizontalPadding, sp(2))
	checkInt(t, "textAreaVerticalPadding=spacing[2]", textAreaVerticalPadding, sp(2))
	checkInt(t, "fieldPreferredWidth=spacing[6]*5", fieldPreferredWidth, sp(6)*5)
	checkInt(t, "selectMenuMinWidth=spacing[6]*4", selectMenuMinWidth, sp(6)*4)
	checkInt(t, "selectItemRightPadding=spacing[2]", selectItemRightPadding, sp(2))
	checkInt(t, "selectTextLeftInset=spacing[2]+spacing[1]", selectTextLeftInset, sp(2)+sp(1))
	checkInt(t, "selectSelectedBarInset=spacing[0]", selectSelectedBarInset, sp(0))
	checkInt(t, "selectSelectedBarWidth=spacing[0]-1", selectSelectedBarWidth, sp(0)-1)
	checkInt(t, "selectSelectedBarHeight=spacing[4]", selectSelectedBarHeight, sp(4))
	checkInt(t, "selectRowHeight", selectRowHeight, 36)
	checkInt(t, "selectMenuPadding", selectMenuPadding, 6)
	checkInt(t, "selectMaxMenuHeight", selectMaxMenuHeight, 320)
	checkClose(t, "selectMenuOffsetY=spacing[0]", selectMenuOffsetY, float64(sp(0)))
	checkClose(t, "selectMenuScaleStart=motion.press.scale", selectMenuScaleStart, MotionPressScale)
	checkInt(t, "dialogEdgeMargin=spacing[3]", dialogEdgeMargin, sp(3))
	checkInt(t, "dialogCloseSize=spacing[4]", dialogCloseSize, sp(4))
	checkInt(t, "dialogHeaderBodyGap=spacing[2]", dialogHeaderBodyGap, sp(2))
	checkInt(t, "dialogActionsGap=spacing[3]", dialogActionsGap, sp(3))
	checkInt(t, "dialogActionGap=spacing[0]", dialogActionGap, sp(0))
	checkInt(t, "dialogOffsetY=spacing[1]", dialogOffsetY, sp(1))
	checkClose(t, "dialogScaleStart=motion.press.scale", dialogScaleStart, MotionPressScale)
	checkInt(t, "toastPreferredWidth=spacing[6]*8", toastPreferredWidth, sp(6)*8)
	checkInt(t, "toastMinHeight=spacing[6]", toastMinHeight, sp(6))
	checkInt(t, "toastPaddingV=spacing[2]", toastPaddingV, sp(2))
	checkInt(t, "toastPaddingH=spacing[3]", toastPaddingH, sp(3))
	checkInt(t, "toastContentGap=spacing[2]", toastContentGap, sp(2))
	checkInt(t, "toastDotSize=spacing[1]", toastDotSize, sp(1))
	checkInt(t, "toastEnterOffsetY=spacing[1]", toastEnterOffsetY, sp(1))
	checkClose(t, "toastEnterScaleStart=motion.press.scale", toastEnterScaleStart, MotionPressScale)

	// Height pairing per density for new controls.
	for _, tc := range []struct {
		key     string
		density Density
	}{
		{"compact", DensityCompact},
		{"comfortable", DensityComfortable},
		{"spacious", DensitySpacious},
	} {
		info := obj(t, density[tc.key])
		controlHeight := int(num(t, info["controlHeight"]))
		cardPadding := int(num(t, info["cardPadding"]))
		theme := DefaultTheme().WithDensity(tc.density)

		fieldW, fieldH := NewTextField(theme, "").PreferredSize()
		checkInt(t, "textFieldPreferredWidth."+tc.key, fieldW, sp(6)*5)
		checkInt(t, "textFieldPreferredHeight."+tc.key, fieldH, controlHeight+ControlChrome*2)

		area := NewTextArea(theme, "")
		areaW, areaH := area.PreferredSize()
		checkInt(t, "textAreaPreferredWidth."+tc.key, areaW, sp(6)*5)
		minContent := int(math.Round(float64(controlHeight) * textAreaMinHeightFactor))
		expectedAreaContent := maxInt(minContent,
			textAreaDefaultRows*RoleControl.LineHeight()+textAreaVerticalPadding*2)
		checkInt(t, "textAreaPreferredHeight."+tc.key, areaH, expectedAreaContent+ControlChrome*2)

		sel := NewSelect(theme, "")
		selW, selH := sel.PreferredSize()
		checkInt(t, "selectPreferredWidth."+tc.key, selW, sp(6)*5)
		checkInt(t, "selectPreferredHeight."+tc.key, selH, controlHeight+ControlChrome*2)

		dialog := NewDialog(theme, "T", "M")
		dialog.AddAction("OK")
		_, dialogH := dialog.PreferredSize()
		expectedDialogH := cardPadding*2 + dialogCloseSize + dialogHeaderBodyGap +
			RoleBody.LineHeight() + dialogActionsGap + controlHeight + dialogEdgeMargin*2
		checkInt(t, "dialogPreferredHeight."+tc.key, dialogH, expectedDialogH)

		toast := NewToast(theme, "OK", ToastInfo)
		toastW, toastH := toast.PreferredSize()
		checkInt(t, "toastPreferredWidth."+tc.key, toastW, sp(6)*8+ControlChrome*2)
		checkInt(t, "toastPreferredHeight."+tc.key, toastH,
			maxInt(sp(6), RoleControl.LineHeight()+sp(2)*2)+ControlChrome*2)
	}

	// Select menu caps visible rows to the Web 320px max height.
	many := NewSelect(DefaultTheme(), "")
	for i := 0; i < 20; i++ {
		many.AddOption("OPTION")
	}
	_, menuH := many.MenuPreferredSize()
	maxRows := (selectMaxMenuHeight - selectMenuPadding*2) / selectRowHeight
	checkInt(t, "selectMenuMaxHeight", menuH, maxRows*selectRowHeight+selectMenuPadding*2+ControlChrome*2)
	if menuH > selectMaxMenuHeight+ControlChrome*2 {
		t.Fatalf("select menu exceeds max height: %d", menuH)
	}
}

func TestContainerModeTokens(t *testing.T) {
	if DefaultTheme().ContainerMode != ContainerOff {
		t.Fatalf("default container mode must be ContainerOff")
	}
	if ContainerOff.Key() != "off" || ContainerOn.Key() != "on" {
		t.Fatalf("container mode keys must align with Web data-ae-container: %q %q",
			ContainerOff.Key(), ContainerOn.Key())
	}
	if ContainerModeFromKey("on") != ContainerOn || ContainerModeFromKey("ON") != ContainerOn ||
		ContainerModeFromKey("off") != ContainerOff || ContainerModeFromKey("bogus") != ContainerOff {
		t.Fatalf("container mode key lookup wrong")
	}
	on := ContainerOn
	off := ContainerOff
	base := DefaultTheme()
	if ResolveContainerMode(nil, nil) != ContainerOff || ResolveContainerMode(base, nil) != ContainerOff {
		t.Fatalf("container mode default fallback must be off")
	}
	if ResolveContainerMode(base, &on) != ContainerOn {
		t.Fatalf("local container on override must win")
	}
	onTheme := base.WithContainerMode(ContainerOn)
	if onTheme.ContainerMode != ContainerOn || base.ContainerMode != ContainerOff {
		t.Fatalf("WithContainerMode must return a copy")
	}
	if ResolveContainerMode(onTheme, &off) != ContainerOff {
		t.Fatalf("local container off override must win over theme on")
	}
	if ResolveContainerMode(onTheme, nil) != ContainerOn {
		t.Fatalf("nil override must follow theme container mode")
	}
	if onTheme.WithContainerOverride(&off).ContainerMode != ContainerOff {
		t.Fatalf("WithContainerOverride must replace container mode")
	}
	if onTheme.WithContainerOverride(nil).ContainerMode != ContainerOn {
		t.Fatalf("nil WithContainerOverride must keep theme value")
	}

	// Component local override and fallback for both container components.
	card := NewGlassCard(base)
	if card.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("default card container mode wrong")
	}
	card.SetContainerModeOverride(&on)
	if card.EffectiveContainerMode() != ContainerOn {
		t.Fatalf("card local container on override wrong")
	}
	card.SetContainerModeOverride(nil)
	if card.EffectiveContainerMode() != base.ContainerMode {
		t.Fatalf("clearing card container override must follow theme")
	}
	tabs := NewTabs(onTheme)
	if tabs.EffectiveContainerMode() != ContainerOn {
		t.Fatalf("tabs must inherit theme container on")
	}
	tabs.SetContainerModeOverride(&off)
	if tabs.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("tabs local container off override wrong")
	}
	tabs.SetContainerModeOverride(nil)
	if tabs.EffectiveContainerMode() != ContainerOn {
		t.Fatalf("clearing tabs container override must follow theme")
	}

	// Container switch must not alter surface/transparency/radius resolution or fallback.
	translucent := base.WithBackdropBlurAvailable(true)
	styleOff := ResolveSurface(translucent, nil, nil)
	styleOn := ResolveSurface(translucent.WithContainerMode(ContainerOn), nil, nil)
	if styleOff != styleOn {
		t.Fatalf("container mode must not change resolved surface: %+v vs %+v", styleOff, styleOn)
	}
	solid := SurfaceSolid
	offRadius := RadiusModeSubtle
	c := NewComponent(onTheme)
	c.SetSurfaceModeOverride(&solid)
	c.SetRadiusModeOverride(&offRadius)
	if c.ResolveSurfaceStyle().SurfaceMode != SurfaceSolid ||
		c.EffectiveRadius(ShapeControl) != RadiusSubtleControl {
		t.Fatalf("container mode must coexist with local surface/radius overrides")
	}
}

func TestLayoutMenuTableTokens(t *testing.T) {
	// Layout shell metrics derive from tokens.spacing and shared Web/JVM values.
	metricChecks := []struct {
		name      string
		got, want int
	}{
		{"shellDefaultGap", shellDefaultGap, Spacing[2]},
		{"shellBarPaddingBlock", shellBarPaddingBlock, Spacing[2]},
		{"shellBarPaddingInline", shellBarPaddingInline, Spacing[3]},
		{"shellSidebarPadding", shellSidebarPadding, Spacing[3]},
		{"shellBarMinHeight", shellBarMinHeight, Spacing[6] + Spacing[1]},
		{"shellSidebarDefaultWidth", shellSidebarDefaultWidth, Spacing[6]*5 + Spacing[4]},
		{"shellChildMinWidth", shellChildMinWidth, Spacing[6]},
		{"shellChildPadding", shellChildPadding, Spacing[2]},
		{"menuDefaultMinWidth", menuDefaultMinWidth, Spacing[6] * 4},
		{"menuItemRightPadding", menuItemRightPadding, Spacing[2]},
		{"menuItemLeftInset", menuItemLeftInset, Spacing[2] + Spacing[1]},
		{"menuSelectedBarInset", menuSelectedBarInset, Spacing[0]},
		{"menuSelectedBarHeight", menuSelectedBarHeight, Spacing[4]},
		{"menuDefaultRowHeight", menuDefaultRowHeight, 36},
		{"menuDefaultPadding", menuDefaultPadding, 6},
		{"menuDefaultMaxHeight", menuDefaultMaxHeight, 320},
		{"tableCellPaddingBlock", tableCellPaddingBlock, Spacing[2]},
		{"tableCellPaddingInline", tableCellPaddingInline, Spacing[3]},
		{"tableMinColumnWidth", tableMinColumnWidth, Spacing[6]},
	}
	for _, mc := range metricChecks {
		if mc.got != mc.want {
			t.Fatalf("%s metric drift: got %d, want %d", mc.name, mc.got, mc.want)
		}
	}
	if RadiusLG != 16 || RadiusSubtlePanel != 10 {
		t.Fatalf("table radius tokens changed: radiusLG=%d subtlePanel=%d", RadiusLG, RadiusSubtlePanel)
	}

	// Shell constructors: defaults, sidebar width, container default OFF.
	theme := DefaultTheme()
	top := NewTopbar(theme)
	if top.Gap != shellDefaultGap || top.PaddingBlock != shellBarPaddingBlock ||
		top.PaddingInline != shellBarPaddingInline || top.MinHeight != shellBarMinHeight ||
		top.EffectiveContainerMode() != ContainerOff || top.vertical {
		t.Fatalf("topbar defaults wrong: %+v", top)
	}
	bottom := NewBottombar(theme)
	if bottom.Gap != shellDefaultGap || bottom.PaddingBlock != shellBarPaddingBlock ||
		bottom.PaddingInline != shellBarPaddingInline || bottom.MinHeight != shellBarMinHeight ||
		bottom.EffectiveContainerMode() != ContainerOff || bottom.vertical {
		t.Fatalf("bottombar defaults wrong: %+v", bottom)
	}
	side := NewSidebar(theme)
	if side.Gap != shellDefaultGap || side.PaddingBlock != shellSidebarPadding ||
		side.PaddingInline != shellSidebarPadding || side.MinHeight != 0 ||
		side.SidebarWidth != shellSidebarDefaultWidth ||
		side.EffectiveContainerMode() != ContainerOff || !side.vertical {
		t.Fatalf("sidebar defaults wrong: %+v", side)
	}

	// Menu defaults: floating, min width/row height/padding/max height.
	menu := NewMenu(theme)
	if menu.MinWidth != menuDefaultMinWidth || menu.RowHeight != menuDefaultRowHeight ||
		menu.Padding != menuDefaultPadding || menu.MaxHeight != menuDefaultMaxHeight ||
		menu.SelectedIndex != -1 || menu.HoverIndex != -1 || menu.FocusIndex != -1 ||
		!menu.Open || menu.OpenProgress != 1 {
		t.Fatalf("menu defaults wrong: %+v", menu)
	}
	// Table defaults: no active rows, default empty text and radius mapping.
	table := NewTable(theme)
	if table.HoverRow != -1 || table.SelectedRow != -1 || table.EmptyText != "NO DATA" {
		t.Fatalf("table defaults wrong: %+v", table)
	}
	if table.tableRadius() != RadiusLG || table.headerHeight() != RoleCaption.LineHeight()+Spacing[2]*2 ||
		table.rowHeight() != RoleControl.LineHeight()+Spacing[2]*2 {
		t.Fatalf("table default metrics wrong: radius=%v", table.tableRadius())
	}
	subtle := RadiusModeSubtle
	none := RadiusModeNone
	table.SetRadiusModeOverride(&subtle)
	if table.tableRadius() != RadiusSubtlePanel {
		t.Fatalf("table subtle radius = %v, want %d", table.tableRadius(), RadiusSubtlePanel)
	}
	table.SetRadiusModeOverride(&none)
	if table.tableRadius() != RadiusNone {
		t.Fatalf("table none radius = %v, want 0", table.tableRadius())
	}
	table.SetRadiusModeOverride(nil)
	if table.tableRadius() != RadiusLG {
		t.Fatalf("clearing table radius override must follow default, got %v", table.tableRadius())
	}

	// Reduced transparency collapses table fills to opaque while keeping hover visible.
	if TransparencyReduced.TableHeadOpacity(ThemeLight) != 1 ||
		TransparencyReduced.TableRowOpacity(ThemeLight) != 1 ||
		TransparencyReduced.TableHoverOpacity(ThemeLight) <= 0 {
		t.Fatalf("reduced table opacity fallback wrong")
	}

	// Container-mode inheritance and local overrides for shells, table and floating menu.
	onTheme := theme.WithContainerMode(ContainerOn)
	off := ContainerOff
	shells := []struct {
		name string
		c    *Component
	}{
		{"topbar", &NewTopbar(onTheme).Component},
		{"bottombar", &NewBottombar(onTheme).Component},
		{"sidebar", &NewSidebar(onTheme).Component},
		{"table", &NewTable(onTheme).Component},
	}
	for _, tc := range shells {
		if tc.c.EffectiveContainerMode() != ContainerOn {
			t.Fatalf("%s must inherit theme container on", tc.name)
		}
		tc.c.SetContainerModeOverride(&off)
		if tc.c.EffectiveContainerMode() != ContainerOff {
			t.Fatalf("%s local container off override wrong", tc.name)
		}
		tc.c.SetContainerModeOverride(nil)
		if tc.c.EffectiveContainerMode() != ContainerOn {
			t.Fatalf("%s clearing container override must follow theme", tc.name)
		}
		if tc.c.EffectiveContainerMode() == ContainerOff {
			t.Fatalf("%s container resolution broken", tc.name)
		}
	}
	if NewMenu(onTheme).EffectiveContainerMode() != ContainerOn {
		t.Fatalf("menu component should still track component overrides")
	}
}

// ---------- helpers ----------

func get(v any, path ...string) any {
	cur := v
	for _, key := range path {
		m, ok := cur.(map[string]any)
		if !ok {
			return nil
		}
		cur = m[key]
	}
	return cur
}

func obj(t *testing.T, v any) map[string]any {
	t.Helper()
	m, ok := v.(map[string]any)
	if !ok {
		t.Fatalf("expected JSON object, got %T", v)
	}
	return m
}

func arr(t *testing.T, v any) []any {
	t.Helper()
	a, ok := v.([]any)
	if !ok {
		t.Fatalf("expected JSON array, got %T", v)
	}
	return a
}

func str(t *testing.T, v any) string {
	t.Helper()
	s, ok := v.(string)
	if !ok {
		t.Fatalf("expected JSON string, got %T (%v)", v, v)
	}
	return s
}

func num(t *testing.T, v any) float64 {
	t.Helper()
	f, ok := v.(float64)
	if !ok {
		t.Fatalf("expected JSON number, got %T (%v)", v, v)
	}
	return f
}

func checkStr(t *testing.T, label, got, want string) {
	t.Helper()
	if got != want {
		t.Errorf("%s: got %q, want %q", label, got, want)
	}
}

func checkInt(t *testing.T, label string, got, want int) {
	t.Helper()
	if got != want {
		t.Errorf("%s: got %d, want %d", label, got, want)
	}
}

func checkClose(t *testing.T, label string, got, want float64) {
	t.Helper()
	if math.Abs(got-want) > 1e-9 {
		t.Errorf("%s: got %v, want %v", label, got, want)
	}
}

func checkColor(t *testing.T, label string, got color.NRGBA, wantHex string) {
	t.Helper()
	want := ParseHex(wantHex)
	if got != want {
		t.Errorf("%s: got #%02x%02x%02x%02x, want %s", label, got.R, got.G, got.B, got.A, wantHex)
	}
}

func checkShadows(t *testing.T, label string, raw []any, specs []ShadowSpec) {
	t.Helper()
	if len(raw) != len(specs) {
		t.Fatalf("%s: got %d layers, want %d", label, len(raw), len(specs))
	}
	for i, item := range raw {
		s := obj(t, item)
		spec := specs[i]
		checkClose(t, label+".x", spec.X, num(t, s["x"]))
		checkClose(t, label+".y", spec.Y, num(t, s["y"]))
		checkClose(t, label+".blur", spec.Blur, num(t, s["blur"]))
		checkClose(t, label+".spread", spec.Spread, num(t, s["spread"]))
		checkClose(t, label+".opacity", spec.Opacity, num(t, s["opacity"]))
		checkColor(t, label+".color", spec.Color, str(t, s["color"]))
	}
}

func checkCurve(t *testing.T, label string, got []float64, raw []any) {
	t.Helper()
	if len(raw) != len(got) {
		t.Fatalf("%s: length %d, want %d", label, len(raw), len(got))
	}
	for i := range got {
		checkClose(t, label, got[i], num(t, raw[i]))
	}
}

func TestCodeCardChartTokens(t *testing.T) {
	// Code card metrics derive from tokens.spacing and shared Web/JVM values.
	metricChecks := []struct {
		name      string
		got, want int
	}{
		{"codeFontSize", codeFontSize, 14},
		{"codeLineHeight", codeLineHeight, 20},
		{"codeHorizontalPadding", codeHorizontalPadding, Spacing[1]},
		{"codeGutterNumberPadding", codeGutterNumberPadding, Spacing[1]},
		{"codeHeaderHeight", codeHeaderHeight, Spacing[4] + Spacing[1]},
		{"codeTopGap", codeTopGap, Spacing[3]},
		{"codeHeaderGap", codeHeaderGap, Spacing[1]},
		{"codeBadgeHeight", codeBadgeHeight, 24},
		{"codeCopyHeight", codeCopyHeight, 24},
		{"codeCopyPaddingH", codeCopyPaddingH, Spacing[2]},
		{"codeMinContentWidth", codeMinContentWidth, Spacing[6] * 8},
		{"codeMaxCodeHeight", codeMaxCodeHeight, Spacing[6] * 8},
		{"codePreferredWidth", codePreferredWidth, Spacing[6] * 10},
		{"codeTabSize", codeTabSize, 4},
		{"chartPreferredWidth", chartPreferredWidth, Spacing[6] * 10},
		{"chartPlotHeight", chartPlotHeight, 192},
		{"chartSparklinePlotHeight", chartSparklinePlotHeight, 64},
		{"chartMaxSeries", chartMaxSeries, 4},
		{"chartFrameGap", chartFrameGap, Spacing[3]},
		{"chartSparklineFrameGap", chartSparklineFrameGap, Spacing[1]},
		{"chartLegendTopGap", chartLegendTopGap, Spacing[2]},
		{"chartSummaryGap", chartSummaryGap, Spacing[2]},
		{"chartLegendItemGap", chartLegendItemGap, Spacing[3]},
		{"chartLegendRowGap", chartLegendRowGap, Spacing[0]},
		{"chartTimesGap", chartTimesGap, Spacing[0]},
		{"chartAxisGap", chartAxisGap, Spacing[1]},
		{"chartSwatchWidth", chartSwatchWidth, Spacing[4]},
		{"chartAreaFillAlphaMillis", int(math.Round(chartAreaFillAlpha * 1000)), 120},
		{"chartGridAlphaMillis", int(math.Round(chartGridAlpha * 1000)), 200},
		{"chartSeriesStrokeMillis", int(math.Round(chartSeriesStroke * 10)), 25},
	}
	for _, mc := range metricChecks {
		if mc.got != mc.want {
			t.Fatalf("%s metric drift: got %d, want %d", mc.name, mc.got, mc.want)
		}
	}
	if codeStripeLightRGB != ParseHex("#4a587c") || codeStripeDarkRGB != ParseHex("#e6eaff") ||
		codeGutterLineLight != ParseHex("#535a78") || codeGutterLineDark != ParseHex("#e0e6ff") {
		t.Fatalf("code card stripe/gutter colours drifted from Web CSS variables")
	}
	if math.Abs(codeStripeLightAlpha-0.03) > 1e-9 || math.Abs(codeStripeDarkAlpha-0.04) > 1e-9 ||
		math.Abs(codeGutterLineAlpha-0.18) > 1e-9 {
		t.Fatalf("code card stripe/gutter alphas drifted")
	}

	theme := DefaultTheme()
	card := NewCodeCard(theme)
	if card.Title != codeDefaultTitle || card.Language != codeDefaultLanguage ||
		!card.LineNumbers || card.Wrap || card.Copied || card.Disabled {
		t.Fatalf("code card defaults wrong: %+v", card)
	}
	if card.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("code card container default must be ContainerOff")
	}
	if card.EffectiveRadius(ShapePanel) != RadiusXL ||
		card.GutterWidth() != card.CharWidth()+codeGutterNumberPadding*2 ||
		card.LineHeight() != codeLineHeight {
		t.Fatalf("code card default metrics wrong: radius=%d gutter=%d lineHeight=%d",
			card.EffectiveRadius(ShapePanel), card.GutterWidth(), card.LineHeight())
	}
	if card.LineCount() != 1 || card.VisualRowCount() != 1 || card.MaxScrollX() != 0 {
		t.Fatalf("empty code card layout defaults wrong")
	}
	card.SetLanguage("  ")
	if card.Language != codeDefaultLanguage {
		t.Fatalf("blank language must normalise to %q, got %q", codeDefaultLanguage, card.Language)
	}
	calls := 0
	card.SetCopyAction(func() { calls++ })
	if !card.PerformCopy() || !card.Copied || calls != 1 {
		t.Fatalf("code card copy helper wrong: copied=%v calls=%d", card.Copied, calls)
	}
	card.Disabled = true
	if card.PerformCopy() || calls != 1 {
		t.Fatalf("disabled code card must not invoke copy callback")
	}
	card.Disabled = false
	card.ResetCopied()
	if card.Copied {
		t.Fatalf("ResetCopied failed")
	}

	chart := NewChart(theme, ChartLine)
	if chart.Type != ChartLine || chart.Title != "TREND" || chart.Unit != "" ||
		chart.SelectedIndex != -1 || chart.SeriesCount() != 0 {
		t.Fatalf("chart defaults wrong: %+v", chart)
	}
	if chart.EffectiveContainerMode() != ContainerOff || chart.EffectiveRadius(ShapePanel) != RadiusXL {
		t.Fatalf("chart container/radius defaults wrong: container=%v radius=%d",
			chart.EffectiveContainerMode(), chart.EffectiveRadius(ShapePanel))
	}
	if chart.SummaryText() != "NO DATA" || chart.EffectiveSelectedIndex() != -1 || chart.SelectedLabel() != "" {
		t.Fatalf("empty chart summary defaults wrong")
	}
	typeKeys := []struct {
		typ  ChartType
		key  string
		back ChartType
	}{
		{ChartLine, "line", ChartLine},
		{ChartArea, "area", ChartArea},
		{ChartBar, "bar", ChartBar},
		{ChartSparkline, "sparkline", ChartSparkline},
	}
	for _, tc := range typeKeys {
		if tc.typ.Key() != tc.key || ChartTypeFromKey(tc.key) != tc.back {
			t.Fatalf("chart type key mapping wrong for %q", tc.key)
		}
	}
	if ChartTypeFromKey("unknown") != ChartLine {
		t.Fatalf("unknown chart type must fall back to line")
	}

	noLabels := NewChart(theme, ChartLine)
	if idx := noLabels.AddSeries("S", 1); idx != -1 {
		t.Fatalf("empty labels must reject non-empty series values")
	}
	if idx := noLabels.AddSeries("S"); idx != 0 {
		t.Fatalf("empty labels must accept empty series values, got %d", idx)
	}
	if noLabels.SetSeriesValues(0, 1) {
		t.Fatalf("empty labels must reject non-empty SetSeriesValues")
	}
	if !noLabels.SetSeriesValues(0) {
		t.Fatalf("empty labels must accept empty SetSeriesValues")
	}

	chart.SetLabels("A", "B", "C")
	if idx := chart.AddSeries(" ", 1, 2, 3); idx != -1 {
		t.Fatalf("blank series name must be rejected")
	}
	if idx := chart.AddSeries("S", 1, 2); idx != -1 {
		t.Fatalf("label length mismatch must be rejected")
	}
	for i, name := range []string{"S0", "S1", "S2", "S3"} {
		if idx := chart.AddSeries(name, float64(i), float64(i+1), ChartMissing); idx != i {
			t.Fatalf("AddSeries(%s) index = %d, want %d", name, idx, i)
		}
	}
	if chart.SeriesCount() != chartMaxSeries {
		t.Fatalf("chart series count = %d, want %d", chart.SeriesCount(), chartMaxSeries)
	}
	if idx := chart.AddSeries("S4", 1, 2, 3); idx != -1 {
		t.Fatalf("fifth series must be rejected")
	}
	if idx := chart.AddSeries("S0", 1, 2, 3); idx != -1 {
		t.Fatalf("duplicate series name must be rejected")
	}
	if v, ok := chart.ValueAt(0, 0); !ok || v != 0 {
		t.Fatalf("ValueAt(0,0) = %v,%v", v, ok)
	}
	if _, ok := chart.ValueAt(0, 2); ok {
		t.Fatalf("missing sample must report not ok")
	}
	if chart.SetSeriesValues(0, 1, 2) {
		t.Fatalf("SetSeriesValues must reject wrong length")
	}
	if !chart.SetSeriesValues(0, 7, 8, 9) || !chart.ToggleSeries(0) || !chart.IsSeriesHidden(0) {
		t.Fatalf("chart series mutation helpers wrong")
	}
	for i := 1; i < chart.SeriesCount(); i++ {
		chart.SetSeriesHidden(i, true)
	}
	if chart.SetSeriesHidden(3, true) {
		t.Fatalf("last visible series must stay visible")
	}
	chart.SetSelectedIndex(1)
	if chart.SelectedLabel() != "B" || chart.EffectiveSelectedIndex() != 1 {
		t.Fatalf("SetSelectedIndex wrong")
	}
	if summary := chart.SummaryText(); summary == "" || summary == "NO DATA" {
		t.Fatalf("summary should include visible series: %q", summary)
	}

	// Container-mode inheritance and local overrides for both components.
	onTheme := theme.WithContainerMode(ContainerOn)
	off := ContainerOff
	holders := []struct {
		name string
		c    *Component
	}{
		{"codecard", &NewCodeCard(onTheme).Component},
		{"chart", &NewChart(onTheme, ChartLine).Component},
	}
	for _, tc := range holders {
		if tc.c.EffectiveContainerMode() != ContainerOn {
			t.Fatalf("%s must inherit theme container on", tc.name)
		}
		tc.c.SetContainerModeOverride(&off)
		if tc.c.EffectiveContainerMode() != ContainerOff {
			t.Fatalf("%s local container off override wrong", tc.name)
		}
		tc.c.SetContainerModeOverride(nil)
		if tc.c.EffectiveContainerMode() != ContainerOn {
			t.Fatalf("%s clearing container override must follow theme", tc.name)
		}
	}

	// Local surface/transparency/radius overrides and reduced transparency fallback.
	blurTheme := DefaultTheme().WithBackdropBlurAvailable(true)
	codeThin := NewCodeCard(blurTheme)
	chartThin := NewChart(blurTheme, ChartLine)
	thinComponents := []struct {
		name string
		c    *Component
	}{
		{"codecard", &codeThin.Component},
		{"chart", &chartThin.Component},
	}
	for _, tc := range thinComponents {
		if style := tc.c.ResolveSurfaceStyle(); !style.Translucent {
			t.Fatalf("%s should resolve translucent with backdrop available", tc.name)
		}
		mica := SurfaceMica
		tc.c.SetSurfaceModeOverride(&mica)
		if tc.c.EffectiveSurfaceMode() != SurfaceMica {
			t.Fatalf("%s local surface override wrong", tc.name)
		}
		tc.c.SetSurfaceModeOverride(nil)
		if tc.c.EffectiveSurfaceMode() != SurfaceFrosted {
			t.Fatalf("%s clearing surface override must follow theme", tc.name)
		}
		tr := TransparencyReduced
		tc.c.SetTransparencyOverride(&tr)
		if tc.c.EffectiveTransparency() != TransparencyReduced {
			t.Fatalf("%s local transparency override wrong", tc.name)
		}
		if style := tc.c.ResolveSurfaceStyle(); style.Translucent || style.FillOpacity != 1 || style.BlurRadius != 0 {
			t.Fatalf("%s reduced transparency must force opaque fallback: %+v", tc.name, style)
		}
		tc.c.SetTransparencyOverride(nil)

		subtle := RadiusModeSubtle
		tc.c.SetRadiusModeOverride(&subtle)
		if tc.c.EffectiveRadius(ShapePanel) != RadiusSubtlePanel {
			t.Fatalf("%s subtle radius override wrong: %d", tc.name, tc.c.EffectiveRadius(ShapePanel))
		}
		none := RadiusModeNone
		tc.c.SetRadiusModeOverride(&none)
		if tc.c.EffectiveRadius(ShapePanel) != RadiusNone {
			t.Fatalf("%s none radius override wrong: %d", tc.name, tc.c.EffectiveRadius(ShapePanel))
		}
		tc.c.SetRadiusModeOverride(nil)
		if tc.c.EffectiveRadius(ShapePanel) != RadiusXL {
			t.Fatalf("%s clearing radius override must follow theme", tc.name)
		}
	}
	reducedTheme := blurTheme.WithReducedTransparency(true)
	if style := NewCodeCard(reducedTheme).ResolveSurfaceStyle(); style.Translucent || style.FillOpacity != 1 {
		t.Fatalf("code card ReducedTransparency theme fallback wrong: %+v", style)
	}
	if style := NewChart(reducedTheme, ChartLine).ResolveSurfaceStyle(); style.Translucent || style.FillOpacity != 1 {
		t.Fatalf("chart ReducedTransparency theme fallback wrong: %+v", style)
	}

	// Chart legend wraps within width and reports its height.
	legendChart := NewChart(theme, ChartLine)
	legendChart.SetLabels("A")
	for _, name := range []string{"ALPHA SERIES", "BETA SERIES", "GAMMA SERIES", "DELTA SERIES"} {
		legendChart.AddSeries(name, 1)
	}
	if items, lh := legendChart.legendItems(120); len(items) != 4 || lh <= RoleCaption.LineHeight() {
		t.Fatalf("legend wrapping wrong: items=%d height=%d", len(items), lh)
	}
	if items, lh := legendChart.legendItems(1000); len(items) != 4 || lh != RoleCaption.LineHeight() {
		t.Fatalf("legend single-row layout wrong: items=%d height=%d", len(items), lh)
	}
	if items, lh := NewChart(theme, ChartLine).legendItems(chartPreferredWidth); len(items) != 0 || lh != 0 {
		t.Fatalf("single/zero-series chart must not reserve legend")
	}
}

func TestContentAndPathEditorTokens(t *testing.T) {
	raw, err := os.ReadFile(filepath.Join("..", "..", "foundations", "tokens.json"))
	if err != nil {
		t.Fatalf("read ../../foundations/tokens.json: %v", err)
	}
	var tokens map[string]any
	if err := json.Unmarshal(raw, &tokens); err != nil {
		t.Fatalf("parse tokens.json: %v", err)
	}
	spacing := arr(t, tokens["spacing"])
	sp := func(i int) int {
		t.Helper()
		if i < 0 || i >= len(spacing) {
			t.Fatalf("spacing index %d out of range", i)
		}
		return int(num(t, spacing[i]))
	}

	// Content component metrics derive from tokens.spacing and shared Web/JVM values.
	metricChecks := []struct {
		name      string
		got, want int
	}{
		{"emptyStatePreferredWidth=spacing[6]*8", emptyStatePreferredWidth, sp(6) * 8},
		{"emptyStateIconSize=spacing[6]", emptyStateIconSize, sp(6)},
		{"emptyStateGap=spacing[2]", emptyStateGap, sp(2)},
		{"emptyStateActionGap=spacing[1]", emptyStateActionGap, sp(1)},
		{"emptyStateMinActionWidth=spacing[6]", emptyStateMinActionWidth, sp(6)},
		{"emptyStateActionPaddingH=spacing[3]", emptyStateActionPaddingH, sp(3)},
		{"statPreferredWidth=spacing[6]*5", statPreferredWidth, sp(6) * 5},
		{"statTrendHeight=spacing[4]", statTrendHeight, sp(4)},
		{"statTrendPaddingH=spacing[1]", statTrendPaddingH, sp(1)},
		{"statHeaderGap=spacing[1]", statHeaderGap, sp(1)},
		{"statGap=spacing[0]", statGap, sp(0)},
		{"summaryPreferredWidth=spacing[6]*7", summaryPreferredWidth, sp(6) * 7},
		{"summaryHeaderGap=spacing[2]", summaryHeaderGap, sp(2)},
		{"summaryKeyGap=spacing[2]", summaryKeyGap, sp(2)},
		{"summaryItemGap=spacing[1]", summaryItemGap, sp(1)},
		{"summaryItemPaddingV=spacing[1]", summaryItemPaddingV, sp(1)},
		{"summaryItemPaddingH=spacing[2]", summaryItemPaddingH, sp(2)},
		{"summaryMetaGap=spacing[0]", summaryMetaGap, sp(0)},
		{"summaryHeaderWrapGap=spacing[0]", summaryHeaderWrapGap, sp(0)},
		{"pathEditorMinWidth=spacing[6]*10", pathEditorMinWidth, sp(6) * 10},
		{"pathEditorSectionGap=spacing[2]", pathEditorSectionGap, sp(2)},
		{"pathEditorAdderGap=spacing[1]", pathEditorAdderGap, sp(1)},
		{"pathEditorRowGap=spacing[0]", pathEditorRowGap, sp(0)},
		{"pathEditorActionGap=spacing[0]", pathEditorActionGap, sp(0)},
		{"pathEditorRowInlineGap=spacing[2]", pathEditorRowInlineGap, sp(2)},
		{"pathEditorRowPaddingLeft=spacing[2]", pathEditorRowPaddingLeft, sp(2)},
		{"pathEditorRowPaddingRight=spacing[1]", pathEditorRowPaddingRight, sp(1)},
		{"pathEditorHeaderHeight=spacing[4]", pathEditorHeaderHeight, sp(4)},
		{"pathEditorIndexHeight=spacing[4]", pathEditorIndexHeight, sp(4)},
		{"pathEditorIndexMinWidth=spacing[4]", pathEditorIndexMinWidth, sp(4)},
		{"pathEditorInputPaddingH=spacing[2]", pathEditorInputPaddingH, sp(2)},
		{"pathEditorEmptyPaddingH=spacing[3]", pathEditorEmptyPaddingH, sp(3)},
		{"pathEditorEmptyGap=spacing[0]", pathEditorEmptyGap, sp(0)},
		{"pathEditorRowButtonMinH=spacing[4]", pathEditorRowButtonMinH, sp(4)},
		{"pathEditorRowButtonPadH=spacing[2]", pathEditorRowButtonPadH, sp(2)},
		{"pathEditorMinButtonWidth=spacing[6]", pathEditorMinButtonWidth, sp(6)},
		{"pathEditorRowTranslate=spacing[0]", pathEditorRowTranslate, sp(0)},
		{"pathEditorErrorTranslate=spacing[0]", pathEditorErrorTranslate, sp(0)},
		{"pathEditorEmptyPaddingV", pathEditorEmptyPaddingV, 20},
		{"pathEditorCountPaddingH", pathEditorCountPaddingH, 9},
		{"pathEditorIndexPaddingH", pathEditorIndexPaddingH, 5},
		{"pathEditorValueFontSize", pathEditorValueFontSize, 13},
		{"pathEditorButtonFontSize", pathEditorButtonFontSize, 13},
		{"emptyStateIconSizeWeb", emptyStateIconSize, 48},
	}
	for _, mc := range metricChecks {
		if mc.got != mc.want {
			t.Fatalf("%s metric drift: got %d, want %d", mc.name, mc.got, mc.want)
		}
	}
	if math.Abs(pathEditorDisabledOpacity-disabledAlpha) > 1e-9 {
		t.Fatalf("path editor disabled opacity drifted from disabledAlpha")
	}

	// Tone and icon enumerations round-trip with case-insensitive keys and fallbacks.
	for _, tc := range []struct {
		tone StatusTone
		key  string
	}{
		{StatusNeutral, "neutral"},
		{StatusSuccess, "success"},
		{StatusWarning, "warning"},
		{StatusDanger, "danger"},
	} {
		if tc.tone.Key() != tc.key {
			t.Fatalf("tone key = %q, want %q", tc.tone.Key(), tc.key)
		}
		if StatusToneFromKey(tc.key) != tc.tone || StatusToneFromKey(" "+strings.ToUpper(tc.key)+" ") != tc.tone {
			t.Fatalf("tone lookup failed for %q", tc.key)
		}
	}
	if StatusToneFromKey("bogus") != StatusNeutral {
		t.Fatalf("unknown tone must fall back to neutral")
	}
	for _, tc := range []struct {
		icon EmptyStateIcon
		key  string
	}{
		{EmptyStateIconInbox, "inbox"},
		{EmptyStateIconSearch, "search"},
		{EmptyStateIconAlert, "alert"},
		{EmptyStateIconCheck, "check"},
	} {
		if tc.icon.Key() != tc.key || EmptyStateIconFromKey(tc.key) != tc.icon {
			t.Fatalf("empty state icon key mapping wrong for %q", tc.key)
		}
	}
	if EmptyStateIconFromKey("success") != EmptyStateIconCheck ||
		EmptyStateIconFromKey("warning") != EmptyStateIconAlert ||
		EmptyStateIconFromKey("bogus") != EmptyStateIconInbox {
		t.Fatalf("empty state icon alias/fallback mapping wrong")
	}

	// Defaults for the content and path editor components.
	theme := DefaultTheme()
	es := NewEmptyState(theme, "TITLE", "DESC")
	if es.Title != "TITLE" || es.Description != "DESC" || es.Icon != EmptyStateIconInbox ||
		es.Tone != StatusNeutral || len(es.Actions) != 0 {
		t.Fatalf("empty state defaults wrong: %+v", es)
	}
	st := NewStat(theme, "LABEL", "VALUE")
	if st.Label != "LABEL" || st.Value != "VALUE" || st.Trend != "" || st.Meta != "" ||
		st.Footer != "" || st.TrendTone != StatusNeutral {
		t.Fatalf("stat defaults wrong: %+v", st)
	}
	sm := NewSummary(theme, "SUMMARY")
	if sm.Title != "SUMMARY" || sm.Note != "" || sm.ItemCount() != 0 {
		t.Fatalf("summary defaults wrong: %+v", sm)
	}
	pe := NewPathListEditor(theme)
	if pe.Label != pathEditorDefaultLabel || pe.Placeholder != pathEditorDefaultPlaceholder ||
		pe.AddLabel != pathEditorDefaultAddLabel || pe.EmptyTitle != pathEditorDefaultEmptyTitle ||
		pe.EmptyDescription != pathEditorDefaultEmptyDescription || pe.EmptyError != pathEditorDefaultEmptyError ||
		pe.EditLabel != pathEditorDefaultEditLabel || pe.RemoveLabel != pathEditorDefaultRemoveLabel ||
		pe.SaveLabel != pathEditorDefaultSaveLabel || pe.CancelLabel != pathEditorDefaultCancelLabel {
		t.Fatalf("path editor default labels wrong: %+v", pe)
	}
	if pe.ItemCount() != 0 || !pe.EmptyVisible() || pe.Disabled || pe.Adding || pe.Editing || pe.Removing ||
		pe.EditingIndex != -1 || pe.RemovingIndex != -1 || pe.HoverIndex != -1 ||
		pe.EnterProgress != 1 || pe.EditProgress != 1 || pe.RemoveProgress != 1 ||
		pe.ErrorProgress != 0 || pe.ErrorVisible || pe.ErrorMessage != "" ||
		pe.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("path editor default state wrong: %+v", pe)
	}

	// Density pairing: path editor rows and empty padding follow card/control metrics.
	density := obj(t, tokens["density"])
	for _, tc := range []struct {
		key     string
		density Density
	}{
		{"compact", DensityCompact},
		{"comfortable", DensityComfortable},
		{"spacious", DensitySpacious},
	} {
		info := obj(t, density[tc.key])
		controlHeight := int(num(t, info["controlHeight"]))
		cardPadding := int(num(t, info["cardPadding"]))
		th := DefaultTheme().WithDensity(tc.density)
		editor := NewPathListEditorWithItems(th, []string{"/a"})
		w, h := editor.PreferredSize()
		editor.Rect = Rect{0, 0, w, h}
		row := editor.RowBounds(0)
		checkInt(t, "pathEditorRowHeight."+tc.key, row.H, controlHeight)
		checkInt(t, "pathEditorMinWidth."+tc.key, w, pathEditorMinWidth+2*(CardChrome+cardPadding))
		editor.SetItems(nil)
		ew, eh := editor.PreferredSize()
		checkInt(t, "pathEditorEmptyWidth."+tc.key, ew, pathEditorMinWidth+2*(CardChrome+cardPadding))
		expectedEmptyH := 2*(CardChrome+cardPadding) + pathEditorHeaderHeight + pathEditorSectionGap +
			controlHeight + pathEditorSectionGap +
			pathEditorEmptyPaddingV*2 + RoleControl.LineHeight() + pathEditorEmptyGap + RoleCaption.LineHeight()
		checkInt(t, "pathEditorEmptyHeight."+tc.key, eh, expectedEmptyH)
		esTheme := NewEmptyState(th, "TITLE", "DESC")
		ew, eh = esTheme.PreferredSize()
		checkInt(t, "emptyStatePreferredHeight."+tc.key, eh,
			emptyStateIconSize+emptyStateGap+RoleSectionTitle.LineHeight()+
				emptyStateGap+RoleControl.LineHeight()+2*(CardChrome+cardPadding))
		if ew <= 0 {
			t.Fatalf("empty state preferred width wrong for density %s", tc.key)
		}
		stat := NewStat(th, "LABEL", "42")
		_, sh := stat.PreferredSize()
		checkInt(t, "statPreferredHeight."+tc.key, sh,
			RoleControl.LineHeight()+statHeaderGap+RolePageTitle.LineHeight()+2*(CardChrome+cardPadding))
		summary := NewSummary(th, "TITLE")
		summary.Note = "NOTE"
		_, sumH := summary.PreferredSize()
		checkInt(t, "summaryPreferredHeight."+tc.key, sumH,
			RoleBody.LineHeight()+2*(CardChrome+cardPadding))
		if sumH <= 2*(CardChrome+cardPadding) {
			t.Fatalf("summary height wrong for density %s", tc.key)
		}
	}

	// ContainerMode inheritance and local override for all four components.
	onTheme := theme.WithContainerMode(ContainerOn)
	off := ContainerOff
	holders := []struct {
		name string
		c    *Component
	}{
		{"emptyState", &NewEmptyState(onTheme, "T", "D").Component},
		{"stat", &NewStat(onTheme, "L", "V").Component},
		{"summary", &NewSummary(onTheme, "T").Component},
		{"pathEditor", &NewPathListEditor(onTheme).Component},
	}
	for _, tc := range holders {
		if tc.c.EffectiveContainerMode() != ContainerOn {
			t.Fatalf("%s must inherit theme container on", tc.name)
		}
		tc.c.SetContainerModeOverride(&off)
		if tc.c.EffectiveContainerMode() != ContainerOff {
			t.Fatalf("%s local container off override wrong", tc.name)
		}
		tc.c.SetContainerModeOverride(nil)
		if tc.c.EffectiveContainerMode() != ContainerOn {
			t.Fatalf("%s clearing container override must follow theme", tc.name)
		}
		if tc.c.EffectiveContainerMode() == ContainerOff {
			t.Fatalf("%s container resolution broken", tc.name)
		}
	}

	// Local surface/transparency/radius overrides and reduced fallback.
	blurTheme := DefaultTheme().WithBackdropBlurAvailable(true)
	components := []struct {
		name string
		c    *Component
	}{
		{"emptyState", &NewEmptyState(blurTheme, "T", "D").Component},
		{"stat", &NewStat(blurTheme, "L", "V").Component},
		{"summary", &NewSummary(blurTheme, "T").Component},
		{"pathEditor", &NewPathListEditor(blurTheme).Component},
	}
	for _, tc := range components {
		if style := tc.c.ResolveSurfaceStyle(); !style.Translucent {
			t.Fatalf("%s should resolve translucent with backdrop available", tc.name)
		}
		mica := SurfaceMica
		tc.c.SetSurfaceModeOverride(&mica)
		if tc.c.EffectiveSurfaceMode() != SurfaceMica {
			t.Fatalf("%s local surface override wrong", tc.name)
		}
		tc.c.SetSurfaceModeOverride(nil)
		if tc.c.EffectiveSurfaceMode() != SurfaceFrosted {
			t.Fatalf("%s clearing surface override must follow theme", tc.name)
		}
		tr := TransparencyReduced
		tc.c.SetTransparencyOverride(&tr)
		if tc.c.EffectiveTransparency() != TransparencyReduced {
			t.Fatalf("%s local transparency override wrong", tc.name)
		}
		if style := tc.c.ResolveSurfaceStyle(); style.Translucent || style.FillOpacity != 1 || style.BlurRadius != 0 {
			t.Fatalf("%s reduced transparency must force opaque fallback: %+v", tc.name, style)
		}
		tc.c.SetTransparencyOverride(nil)
		subtle := RadiusModeSubtle
		tc.c.SetRadiusModeOverride(&subtle)
		if tc.c.EffectiveRadius(ShapePanel) != RadiusSubtlePanel {
			t.Fatalf("%s subtle radius override wrong: %d", tc.name, tc.c.EffectiveRadius(ShapePanel))
		}
		none := RadiusModeNone
		tc.c.SetRadiusModeOverride(&none)
		if tc.c.EffectiveRadius(ShapePanel) != RadiusNone {
			t.Fatalf("%s none radius override wrong: %d", tc.name, tc.c.EffectiveRadius(ShapePanel))
		}
		tc.c.SetRadiusModeOverride(nil)
		if tc.c.EffectiveRadius(ShapePanel) != RadiusXL {
			t.Fatalf("%s clearing radius override must follow theme", tc.name)
		}
	}
	reducedTheme := blurTheme.WithReducedTransparency(true)
	reducedComps := []struct {
		name string
		c    *Component
	}{
		{"emptyState", &NewEmptyState(reducedTheme, "T", "D").Component},
		{"stat", &NewStat(reducedTheme, "L", "V").Component},
		{"summary", &NewSummary(reducedTheme, "T").Component},
		{"pathEditor", &NewPathListEditor(reducedTheme).Component},
	}
	for _, tc := range reducedComps {
		style := tc.c.ResolveSurfaceStyle()
		if style.Translucent || style.FillOpacity != 1 || style.BlurRadius != 0 {
			t.Fatalf("%s ReducedTransparency theme fallback wrong: %+v", tc.name, style)
		}
	}

	// Container switch must not alter resolved surface or fallback.
	offStyle := NewEmptyState(blurTheme, "T", "D").ResolveSurfaceStyle()
	onStyle := NewEmptyState(blurTheme.WithContainerMode(ContainerOn), "T", "D").ResolveSurfaceStyle()
	if offStyle != onStyle {
		t.Fatalf("container mode must not change content surface resolution: %+v vs %+v", offStyle, onStyle)
	}
	offPath := NewPathListEditor(blurTheme).ResolveSurfaceStyle()
	onPath := NewPathListEditor(blurTheme.WithContainerMode(ContainerOn)).ResolveSurfaceStyle()
	if offPath != onPath {
		t.Fatalf("container mode must not change path editor surface resolution: %+v vs %+v", offPath, onPath)
	}
}

func TestDetailContentLoadingTokens(t *testing.T) {
	raw, err := os.ReadFile(filepath.Join("..", "..", "foundations", "tokens.json"))
	if err != nil {
		t.Fatalf("read ../../foundations/tokens.json: %v", err)
	}
	var tokens map[string]any
	if err := json.Unmarshal(raw, &tokens); err != nil {
		t.Fatalf("parse tokens.json: %v", err)
	}
	spacing := arr(t, tokens["spacing"])
	sp := func(i int) int {
		t.Helper()
		if i < 0 || i >= len(spacing) {
			t.Fatalf("spacing index %d out of range", i)
		}
		return int(num(t, spacing[i]))
	}

	metricChecks := []struct {
		name      string
		got, want int
	}{
		{"detailCoverSize", detailCoverSize, 160},
		{"detailCoverSizeSmall", detailCoverSizeSmall, 112},
		{"detailContentGap", detailContentGap, 20},
		{"detailMinContentWidth=spacing[6]*5+spacing[3]", detailMinContentWidth, sp(6)*5 + sp(3)},
		{"detailPreferredInnerWidth=spacing[6]*10", detailPreferredInnerWidth, sp(6) * 10},
		{"detailEyebrowFontSize", detailEyebrowFontSize, 12},
		{"detailEyebrowLineHeight", detailEyebrowLineHeight, 17},
		{"detailTitleFontSize", detailTitleFontSize, 28},
		{"detailTitleLineHeight", detailTitleLineHeight, 34},
		{"detailDescriptionFontSize", detailDescriptionFontSize, 15},
		{"detailDescriptionLineHeight", detailDescriptionLineHeight, 23},
		{"detailDescriptionMaxWidth=spacing[6]*16", detailDescriptionMaxWidth, sp(6) * 16},
		{"detailMetaFontSize", detailMetaFontSize, 14},
		{"detailMetaLineHeight", detailMetaLineHeight, 20},
		{"detailMetaColumnGap=spacing[2]", detailMetaColumnGap, sp(2)},
		{"detailMetaRowGap", detailMetaRowGap, 6},
		{"detailContentBlockGap=spacing[1]", detailContentBlockGap, sp(1)},
		{"detailActionsGap=spacing[1]", detailActionsGap, sp(1)},
		{"detailActionsExtraTop=spacing[0]", detailActionsExtraTop, sp(0)},
		{"detailActionPaddingH=spacing[3]", detailActionPaddingH, sp(3)},
		{"detailMinActionWidth=spacing[6]", detailMinActionWidth, sp(6)},
		{"contentPanelPreferredWidth=spacing[6]*8", contentPanelPreferredWidth, sp(6) * 8},
		{"contentPanelGap=spacing[1]", contentPanelGap, sp(1)},
		{"contentPanelActionsGap=spacing[1]", contentPanelActionsGap, sp(1)},
		{"contentPanelActionsExtraTop=spacing[0]", contentPanelActionsExtraTop, sp(0)},
		{"contentPanelTitleFontSize", contentPanelTitleFontSize, 17},
		{"contentPanelTitleLineHeight", contentPanelTitleLineHeight, 24},
		{"contentPanelBodyFontSize=RoleBody.Size", contentPanelBodyFontSize, RoleBody.Size()},
		{"contentPanelBodyLineHeight", contentPanelBodyLineHeight, 25},
		{"contentPanelActionPaddingH=spacing[3]", contentPanelActionPaddingH, sp(3)},
		{"contentPanelMinActionWidth=spacing[6]", contentPanelMinActionWidth, sp(6)},
		{"drawerWidth", drawerWidth, 380},
		{"drawerGap=spacing[3]", drawerGap, sp(3)},
		{"drawerHeaderGap=spacing[2]", drawerHeaderGap, sp(2)},
		{"drawerHeaderRowGap=spacing[1]", drawerHeaderRowGap, sp(1)},
		{"drawerFooterGap=spacing[1]", drawerFooterGap, sp(1)},
		{"drawerTitleFontSize", drawerTitleFontSize, 18},
		{"drawerTitleLineHeight", drawerTitleLineHeight, 24},
		{"drawerBodyFontSize=RoleBody.Size", drawerBodyFontSize, RoleBody.Size()},
		{"drawerBodyLineHeight=RoleBody.LineHeight", drawerBodyLineHeight, RoleBody.LineHeight()},
		{"drawerCloseSize=spacing[4]", drawerCloseSize, sp(4)},
		{"drawerActionPaddingH=spacing[3]", drawerActionPaddingH, sp(3)},
		{"drawerMinActionWidth=spacing[6]", drawerMinActionWidth, sp(6)},
		{"skeletonTextWidth=spacing[6]*4", skeletonTextWidth, sp(6) * 4},
		{"skeletonTextHeight", skeletonTextHeight, 12},
		{"skeletonBlockWidth=spacing[6]*5", skeletonBlockWidth, sp(6) * 5},
		{"skeletonBlockHeight", skeletonBlockHeight, 120},
		{"skeletonCircleSize", skeletonCircleSize, 40},
		{"skeletonShimmerDurationMs", skeletonShimmerDurationMs, 1600},
		{"spinnerDefaultSize", spinnerDefaultSize, 24},
		{"spinnerSmallSize", spinnerSmallSize, 16},
		{"spinnerLargeSize", spinnerLargeSize, 32},
		{"spinnerDefaultStroke", spinnerDefaultStroke, 3},
		{"spinnerSmallStroke", spinnerSmallStroke, 2},
		{"spinnerLargeStroke", spinnerLargeStroke, 4},
		{"spinnerSpinCycleMs", spinnerSpinCycleMs, 900},
		{"spinnerOrbitCycleMs", spinnerOrbitCycleMs, 1300},
		{"spinnerPrismCycleMs", spinnerPrismCycleMs, 1700},
		{"spinnerFoldCycleMs", spinnerFoldCycleMs, 1250},
		{"spinnerEchoCycleMs", spinnerEchoCycleMs, 1600},
	}
	for _, mc := range metricChecks {
		if mc.got != mc.want {
			t.Fatalf("%s metric drift: got %d, want %d", mc.name, mc.got, mc.want)
		}
	}
	checkClose(t, "skeletonShimmerPeakAlpha", skeletonShimmerPeakAlpha, 0.09)
	checkClose(t, "drawerDisabledOpacity", drawerDisabledOpacity, disabledAlpha)
	checkClose(t, "drawerCloseIconSize", drawerCloseIconSize, 10.0)
	checkClose(t, "drawerCloseStroke", drawerCloseStroke, 1.8)

	// Alignment, skeleton kind and spinner variant keys round-trip with fallbacks.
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
	for _, tc := range []struct {
		align ContentAlign
		key   string
	}{
		{ContentAlignLeft, "left"},
		{ContentAlignCenter, "center"},
		{ContentAlignRight, "right"},
	} {
		if tc.align.Key() != tc.key || ContentAlignFromKey(tc.key) != tc.align ||
			ContentAlignFromKey(" "+strings.ToUpper(tc.key)+" ") != tc.align {
			t.Fatalf("content align mapping wrong for %q", tc.key)
		}
	}
	if ContentAlignFromKey("bogus") != ContentAlignLeft {
		t.Fatalf("unknown content align must fall back to left")
	}
	for _, tc := range []struct {
		kind SkeletonKind
		key  string
	}{
		{SkeletonText, "text"},
		{SkeletonBlock, "block"},
		{SkeletonCircle, "circle"},
	} {
		if tc.kind.Key() != tc.key || SkeletonKindFromKey(tc.key) != tc.kind ||
			SkeletonKindFromKey(" "+strings.ToUpper(tc.key)+" ") != tc.kind {
			t.Fatalf("skeleton kind mapping wrong for %q", tc.key)
		}
	}
	if SkeletonKindFromKey("bogus") != SkeletonText {
		t.Fatalf("unknown skeleton kind must fall back to text")
	}
	for _, tc := range []struct {
		variant SpinnerVariant
		key     string
	}{
		{SpinnerOrbit, "orbit"},
		{SpinnerPrism, "prism"},
		{SpinnerFold, "fold"},
		{SpinnerEcho, "echo"},
	} {
		if tc.variant.Key() != tc.key || SpinnerVariantFromKey(tc.key) != tc.variant ||
			SpinnerVariantFromKey(" "+strings.ToUpper(tc.key)+" ") != tc.variant {
			t.Fatalf("spinner variant mapping wrong for %q", tc.key)
		}
	}
	if SpinnerVariantFromKey("bogus") != SpinnerOrbit {
		t.Fatalf("unknown spinner variant must fall back to orbit")
	}

	// Component defaults.
	theme := DefaultTheme()
	detail := NewDetailHeader(theme, "TITLE", "DESC")
	if detail.Title != "TITLE" || detail.Description != "DESC" || detail.Eyebrow != "" ||
		detail.CoverImage != nil || detail.CoverProgress != 0 ||
		detail.MetaCount() != 0 || detail.ActionCount() != 0 ||
		detail.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("detail header defaults wrong: %+v", detail)
	}
	detail.SetMeta("2026", "", "4 TRACKS")
	if detail.MetaCount() != 2 || detail.Meta[0] != "2026" || detail.Meta[1] != "4 TRACKS" {
		t.Fatalf("SetMeta must skip empty entries: %+v", detail.Meta)
	}
	detail.AddMeta("")
	if detail.MetaCount() != 2 {
		t.Fatalf("AddMeta must ignore empty items")
	}
	detail.AddMeta("EXTRA")
	if detail.MetaCount() != 3 {
		t.Fatalf("AddMeta failed: %+v", detail.Meta)
	}
	detail.ClearMeta()
	if detail.MetaCount() != 0 {
		t.Fatalf("ClearMeta failed")
	}
	if idx := detail.AddAction("PLAY", ButtonPrimary); idx != 0 {
		t.Fatalf("first AddAction index = %d", idx)
	}
	if idx := detail.AddAction("SHARE", ButtonSecondary); idx != 1 || detail.ActionCount() != 2 {
		t.Fatalf("second AddAction wrong: %+v", detail.Actions)
	}
	detail.ClearActions()
	if detail.ActionCount() != 0 {
		t.Fatalf("ClearActions failed")
	}
	coverImg := image.NewNRGBA(image.Rect(0, 0, 2, 2))
	detail.SetCoverImage(coverImg)
	if detail.CoverImage != coverImg || detail.CoverProgress != 0 {
		t.Fatalf("SetCoverImage default progress must wait for host: %+v", detail)
	}
	detail.SetCoverProgress(2)
	if detail.CoverProgress != 1 {
		t.Fatalf("cover progress must clamp to 1")
	}
	detail.SetCoverProgress(-1)
	if detail.CoverProgress != 0 {
		t.Fatalf("cover progress must clamp to 0")
	}
	reducedDetail := NewDetailHeader(DefaultTheme().WithReducedMotion(true), "T", "D")
	reducedDetail.SetCoverImage(coverImg)
	if reducedDetail.CoverProgress != 1 {
		t.Fatalf("reduced motion must settle cover progress to 1")
	}
	reducedDetail.SetCoverImage(nil)
	if reducedDetail.CoverImage != nil || reducedDetail.CoverProgress != 0 {
		t.Fatalf("clearing cover image must restore placeholder state")
	}

	panel := NewContentPanel(theme, "TITLE", "BODY")
	if panel.Title != "TITLE" || panel.Body != "BODY" || panel.Align != ContentAlignLeft ||
		panel.ActionCount() != 0 || panel.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("content panel defaults wrong: %+v", panel)
	}
	if idx := panel.AddAction("PRIMARY", ButtonPrimary); idx != 0 || panel.ActionCount() != 1 {
		t.Fatalf("content panel AddAction wrong")
	}
	panel.ClearActions()
	if panel.ActionCount() != 0 {
		t.Fatalf("content panel ClearActions failed")
	}

	drawer := NewDrawer(theme, "QUEUE", "BODY")
	if drawer.Title != "QUEUE" || drawer.Body != "BODY" || drawer.Side != DrawerSideRight ||
		drawer.FooterActionCount() != 0 || !drawer.Open || drawer.OpenProgress != 1 ||
		drawer.Disabled || drawer.ShowFocusRing ||
		drawer.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("drawer defaults wrong: %+v", drawer)
	}
	if drawer.AccessibleName() != "QUEUE" || drawer.AccessibleDescription() != "Aether drawer" ||
		drawer.CloseAccessibleName() != "Close QUEUE" ||
		drawer.CloseAccessibleDescription() != "Aether drawer close button" {
		t.Fatalf("drawer accessible helpers wrong")
	}
	if idx := drawer.AddFooterAction("DONE", ButtonPrimary); idx != 0 ||
		drawer.FooterActionCount() != 1 {
		t.Fatalf("drawer AddFooterAction wrong")
	}
	drawer.ClearFooterActions()
	if drawer.FooterActionCount() != 0 {
		t.Fatalf("drawer ClearFooterActions failed")
	}
	drawer.SetOpenProgress(2)
	if drawer.OpenProgress != 1 {
		t.Fatalf("drawer open progress must clamp to 1")
	}
	drawer.SetOpenProgress(-1)
	if drawer.OpenProgress != 0 {
		t.Fatalf("drawer open progress must clamp to 0")
	}
	drawer.SetSide(DrawerSideLeft)
	if drawer.Side != DrawerSideLeft {
		t.Fatalf("drawer SetSide left failed")
	}
	if empty := NewDrawer(theme, "", ""); empty.AccessibleName() != "Drawer" ||
		empty.CloseAccessibleName() != "Close drawer" {
		t.Fatalf("empty drawer accessible fallbacks wrong")
	}

	text := NewSkeleton(theme, SkeletonText)
	block := NewSkeleton(theme, SkeletonBlock)
	circle := NewSkeleton(theme, SkeletonCircle)
	if text.Kind != SkeletonText || text.ShimmerProgress != 0 || text.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("skeleton defaults wrong: %+v", text)
	}
	if tw, th := text.PreferredSize(); tw != skeletonTextWidth || th != skeletonTextHeight {
		t.Fatalf("text skeleton preferred size = %dx%d", tw, th)
	}
	if bw, bh := block.PreferredSize(); bw != skeletonBlockWidth || bh != skeletonBlockHeight {
		t.Fatalf("block skeleton preferred size = %dx%d", bw, bh)
	}
	if cw, ch := circle.PreferredSize(); cw != skeletonCircleSize || ch != skeletonCircleSize {
		t.Fatalf("circle skeleton preferred size = %dx%d", cw, ch)
	}
	text.Width = 120
	text.Height = 20
	if tw, th := text.PreferredSize(); tw != 120 || th != 20 {
		t.Fatalf("skeleton explicit size override wrong: %dx%d", tw, th)
	}
	circle.Width = 64
	if cw, ch := circle.PreferredSize(); cw != 64 || ch != 64 {
		t.Fatalf("circle width-only override must stay square: %dx%d", cw, ch)
	}
	if r := skeletonRadius(SkeletonText, RadiusModeDefault, 100, 12); r != float64(RadiusSM) {
		t.Fatalf("text skeleton default radius = %v", r)
	}
	if r := skeletonRadius(SkeletonText, RadiusModeSubtle, 100, 12); r != float64(RadiusSubtleControl) {
		t.Fatalf("text skeleton subtle radius = %v", r)
	}
	if r := skeletonRadius(SkeletonText, RadiusModeNone, 100, 12); r != 0 {
		t.Fatalf("text skeleton none radius = %v", r)
	}
	if r := skeletonRadius(SkeletonBlock, RadiusModeDefault, 200, 100); r != float64(RadiusLG) {
		t.Fatalf("block skeleton default radius = %v", r)
	}
	if r := skeletonRadius(SkeletonBlock, RadiusModeSubtle, 200, 100); r != float64(RadiusSubtlePanel) {
		t.Fatalf("block skeleton subtle radius = %v", r)
	}
	if r := skeletonRadius(SkeletonCircle, RadiusModeNone, 40, 40); r != 20 {
		t.Fatalf("circle skeleton must stay circular, got %v", r)
	}
	text.SetShimmerProgress(2)
	if text.ShimmerProgress != 1 {
		t.Fatalf("shimmer progress must clamp to 1")
	}
	text.SetShimmerProgress(-1)
	if text.ShimmerProgress != 0 {
		t.Fatalf("shimmer progress must clamp to 0")
	}

	spinner := NewSpinner(theme, SpinnerPrism)
	if spinner.Variant != SpinnerPrism || spinner.Size != spinnerDefaultSize ||
		spinner.StrokeWidth != spinnerDefaultStroke || spinner.Angle != 0 ||
		spinner.Progress != 0 || spinner.EffectiveContainerMode() != ContainerOff {
		t.Fatalf("spinner defaults wrong: %+v", spinner)
	}
	if sw, sh := spinner.PreferredSize(); sw != 24 || sh != 24 {
		t.Fatalf("spinner preferred size = %dx%d", sw, sh)
	}
	spinner.SetSize(16)
	if sw, sh := spinner.PreferredSize(); spinner.Size != 16 ||
		spinner.StrokeWidth != spinnerSmallStroke || sw != 16 || sh != 16 {
		t.Fatalf("spinner small size wrong: %+v", spinner)
	}
	spinner.SetSize(32)
	if spinner.Size != spinnerLargeSize || spinner.StrokeWidth != spinnerLargeStroke {
		t.Fatalf("spinner large size wrong: %+v", spinner)
	}
	if spinnerStrokeForSize(20) != 3 || spinnerStrokeForSize(0) != 1 {
		t.Fatalf("spinner derived stroke wrong")
	}

	// ContainerMode inheritance and local overrides for detail header and content panel.
	onTheme := theme.WithContainerMode(ContainerOn)
	off := ContainerOff
	holders := []struct {
		name string
		c    *Component
	}{
		{"detailHeader", &NewDetailHeader(onTheme, "T", "D").Component},
		{"contentPanel", &NewContentPanel(onTheme, "T", "B").Component},
		{"drawer", &NewDrawer(onTheme, "T", "B").Component},
	}
	for _, tc := range holders {
		if tc.c.EffectiveContainerMode() != ContainerOn {
			t.Fatalf("%s must inherit theme container on", tc.name)
		}
		tc.c.SetContainerModeOverride(&off)
		if tc.c.EffectiveContainerMode() != ContainerOff {
			t.Fatalf("%s local container off override wrong", tc.name)
		}
		tc.c.SetContainerModeOverride(nil)
		if tc.c.EffectiveContainerMode() != ContainerOn {
			t.Fatalf("%s clearing container override must follow theme", tc.name)
		}
	}

	// Local surface/transparency/radius overrides and reduced fallback for all four.
	blurTheme := DefaultTheme().WithBackdropBlurAvailable(true)
	components := []struct {
		name string
		c    *Component
	}{
		{"detailHeader", &NewDetailHeader(blurTheme, "T", "D").Component},
		{"contentPanel", &NewContentPanel(blurTheme, "T", "B").Component},
		{"drawer", &NewDrawer(blurTheme, "T", "B").Component},
		{"skeleton", &NewSkeleton(blurTheme, SkeletonBlock).Component},
		{"spinner", &NewSpinner(blurTheme, SpinnerPrism).Component},
	}
	for _, tc := range components {
		if style := tc.c.ResolveSurfaceStyle(); !style.Translucent {
			t.Fatalf("%s should resolve translucent with backdrop available", tc.name)
		}
		mica := SurfaceMica
		tc.c.SetSurfaceModeOverride(&mica)
		if tc.c.EffectiveSurfaceMode() != SurfaceMica {
			t.Fatalf("%s local surface override wrong", tc.name)
		}
		tc.c.SetSurfaceModeOverride(nil)
		if tc.c.EffectiveSurfaceMode() != SurfaceFrosted {
			t.Fatalf("%s clearing surface override must follow theme", tc.name)
		}
		tr := TransparencyReduced
		tc.c.SetTransparencyOverride(&tr)
		if tc.c.EffectiveTransparency() != TransparencyReduced {
			t.Fatalf("%s local transparency override wrong", tc.name)
		}
		if style := tc.c.ResolveSurfaceStyle(); style.Translucent || style.FillOpacity != 1 || style.BlurRadius != 0 {
			t.Fatalf("%s reduced transparency must force opaque fallback: %+v", tc.name, style)
		}
		tc.c.SetTransparencyOverride(nil)
		subtle := RadiusModeSubtle
		tc.c.SetRadiusModeOverride(&subtle)
		if tc.c.EffectiveRadius(ShapePanel) != RadiusSubtlePanel ||
			tc.c.EffectiveRadius(ShapeControl) != RadiusSubtleControl ||
			tc.c.EffectiveRadius(ShapeMicro) != RadiusSubtleMicro {
			t.Fatalf("%s subtle radius override wrong", tc.name)
		}
		none := RadiusModeNone
		tc.c.SetRadiusModeOverride(&none)
		if tc.c.EffectiveRadius(ShapePanel) != RadiusNone {
			t.Fatalf("%s none radius override wrong", tc.name)
		}
		tc.c.SetRadiusModeOverride(nil)
		if tc.c.EffectiveRadius(ShapePanel) != RadiusXL {
			t.Fatalf("%s clearing radius override must follow theme", tc.name)
		}
	}
	reducedTheme := blurTheme.WithReducedTransparency(true)
	reducedComps := []struct {
		name string
		c    *Component
	}{
		{"detailHeader", &NewDetailHeader(reducedTheme, "T", "D").Component},
		{"contentPanel", &NewContentPanel(reducedTheme, "T", "B").Component},
		{"drawer", &NewDrawer(reducedTheme, "T", "B").Component},
		{"skeleton", &NewSkeleton(reducedTheme, SkeletonBlock).Component},
		{"spinner", &NewSpinner(reducedTheme, SpinnerPrism).Component},
	}
	for _, tc := range reducedComps {
		style := tc.c.ResolveSurfaceStyle()
		if style.Translucent || style.FillOpacity != 1 || style.BlurRadius != 0 {
			t.Fatalf("%s ReducedTransparency theme fallback wrong: %+v", tc.name, style)
		}
	}
	if NewDetailHeader(blurTheme, "T", "D").ResolveSurfaceStyle() !=
		NewDetailHeader(blurTheme.WithContainerMode(ContainerOn), "T", "D").ResolveSurfaceStyle() {
		t.Fatalf("container switch must not change detail header surface resolution")
	}
	if NewContentPanel(blurTheme, "T", "B").ResolveSurfaceStyle() !=
		NewContentPanel(blurTheme.WithContainerMode(ContainerOn), "T", "B").ResolveSurfaceStyle() {
		t.Fatalf("container switch must not change content panel surface resolution")
	}
	if NewDrawer(blurTheme, "T", "B").ResolveSurfaceStyle() !=
		NewDrawer(blurTheme.WithContainerMode(ContainerOn), "T", "B").ResolveSurfaceStyle() {
		t.Fatalf("container switch must not change drawer surface resolution")
	}

	// Density pairing: container padding affects preferred sizes, cover size stays fixed.
	density := obj(t, tokens["density"])
	for _, tc := range []struct {
		key     string
		density Density
	}{
		{"compact", DensityCompact},
		{"comfortable", DensityComfortable},
		{"spacious", DensitySpacious},
	} {
		info := obj(t, density[tc.key])
		cardPadding := int(num(t, info["cardPadding"]))
		th := DefaultTheme().WithDensity(tc.density)
		inset := CardChrome + cardPadding
		dh := NewDetailHeader(th, "TITLE", "SHORT")
		dhw, dhh := dh.PreferredSize()
		checkInt(t, "detailPreferredWidth."+tc.key, dhw, detailPreferredInnerWidth+inset*2)
		if dhh < detailCoverSize+inset*2 {
			t.Fatalf("detail preferred height too small for %s: %d", tc.key, dhh)
		}
		cp := NewContentPanel(th, "TITLE", "BODY")
		cpw, cph := cp.PreferredSize()
		checkInt(t, "contentPanelPreferredWidth."+tc.key, cpw, contentPanelPreferredWidth+inset*2)
		if cph <= inset*2 {
			t.Fatalf("content panel preferred height too small for %s: %d", tc.key, cph)
		}
		dr := NewDrawer(th, "TITLE", "SHORT")
		dr.AddFooterAction("DONE", ButtonPrimary)
		drw, drh := dr.PreferredSize()
		checkInt(t, "drawerPreferredWidth."+tc.key, drw, drawerWidth+CardChrome*2)
		if want := inset*2 + drawerCloseSize + drawerGap + drawerBodyLineHeight + drawerGap + th.Density.ControlHeight(); drh != want {
			t.Fatalf("drawer preferred height for %s = %d, want %d", tc.key, drh, want)
		}
	}
}

func TestFocusRingTokenAlignment(t *testing.T) {
	base := DefaultTheme()
	if base.HighContrast {
		t.Fatalf("default theme must not enable high contrast")
	}
	hc := base.WithHighContrast(true)
	if !hc.HighContrast || base.HighContrast {
		t.Fatalf("WithHighContrast must return a copy without mutating the receiver")
	}
	if hc.WithHighContrast(false).HighContrast {
		t.Fatalf("WithHighContrast(false) must clear the flag")
	}
	if want := float64(Spacing[0]) / 2.0; focusHighlightWidth != want {
		t.Fatalf("focus highlight width = %v, want spacing[0]/2 = %v", focusHighlightWidth, want)
	}
	if focusHighContrastWidth < 3 {
		t.Fatalf("high contrast focus outline width = %v, want >= 3 px", focusHighContrastWidth)
	}
	if focusHighContrastOffset+focusHighContrastWidth > float64(ControlChrome) {
		t.Fatalf("high contrast focus outline must fit inside ControlChrome")
	}
	if focusHighlightWidth > float64(ControlChrome) {
		t.Fatalf("focus highlight must fit inside ControlChrome")
	}
	if NewTextField(base, "EMAIL").theme().HighContrast {
		t.Fatalf("component theme lookup must keep HighContrast default false")
	}
	for _, palette := range []PaletteName{PaletteDefault, PaletteIce, PaletteBlush, PaletteTwilight, PaletteMidnight} {
		for _, mode := range []ThemeMode{ThemeLight, ThemeDark} {
			if PaletteColor(palette, mode, ColorPrimary) == PaletteColor(palette, mode, ColorAccent) {
				t.Fatalf("focus ring primary colour must differ from accent for %s/%s", mode.Key(), palette.Key())
			}
		}
	}
}
