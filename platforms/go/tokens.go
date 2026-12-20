// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import "image/color"

// Platform-neutral Aether Mist design values mirrored from foundations/tokens.json.
// Every constant cites its source section so the mapping stays auditable.
const (
	// tokens.name / tokens.version
	DesignLanguageName    = "Aether Mist"
	DesignLanguageVersion = "0.1.0"
	LibraryVersion        = "0.1.0"
	// Shared source of truth for this mapping.
	TokensSource = "foundations/tokens.json"
)

// tokens.radius
const (
	RadiusSM = 8
	RadiusMD = 12
	RadiusLG = 16
	RadiusXL = 24
)

// tokens.radiusModes.subtle / none
const (
	RadiusSubtlePanel   = 10
	RadiusSubtleControl = 6
	RadiusSubtleMicro   = 3
	RadiusNone          = 0
)

// tokens.spacing
var Spacing = []int{4, 8, 12, 16, 24, 32, 48}

// tokens.themes.light.highlight / dark.highlight
var (
	HighlightColorLight   = ParseHex("#ffffff")
	HighlightOpacityLight = 0.18
	HighlightColorDark    = ParseHex("#e6eaff")
	HighlightOpacityDark  = 0.04
)

// tokens.lighting
const (
	HighlightEnd   = 0.56
	LightingSource = "topLeft"
)

// tokens.ambient
const (
	AmbientBlurReference = 48
	AmbientWashStart     = 0.12
	AmbientWashMiddle    = 0.05
	AmbientWashEnd       = 0.14
)

// tokens.controlGlass
const (
	ControlGlassActionOpacity = 0.84
	ControlGlassStatusOpacity = 0.86
	ControlGlassTrackOpacity  = 0.84
)

var (
	ControlGlassLightActionInk = ParseHex("#042a53")
	ControlGlassLightDangerInk = ParseHex("#891939")
	ControlGlassLightTrackInk  = ParseHex("#111b33")
	ControlGlassDarkActionInk  = ParseHex("#d3edff")
	ControlGlassDarkDangerInk  = ParseHex("#ffa9b7")
	ControlGlassDarkTrackInk   = ParseHex("#f2f5ff")
)

// tokens.reducedTransparency
const (
	ReducedBlur        = 0
	ReducedFillOpacity = 1.0
)

// tokens.surfaceModes.nestedLayers
const NestedMaxDepth = 3

var (
	NestedTints = []ColorRole{ColorMist, ColorIris, ColorPeach}
	NestedMixes = []float64{0.12, 0.18, 0.22}
)

// ThemeMode is tokens.defaults.theme / paletteApi.themes.
type ThemeMode int

const (
	ThemeLight ThemeMode = iota
	ThemeDark
)

func (m ThemeMode) Key() string {
	if m == ThemeDark {
		return "dark"
	}
	return "light"
}

func ThemeModeFromKey(key string) ThemeMode {
	if key == "dark" || key == "DARK" || key == "Dark" {
		return ThemeDark
	}
	return ThemeLight
}

// PaletteName lists the five paired palettes (tokens.paletteApi.values).
type PaletteName int

const (
	PaletteDefault PaletteName = iota
	PaletteIce
	PaletteBlush
	PaletteTwilight
	PaletteMidnight
)

var paletteKeys = [5]string{"default", "ice", "blush", "twilight", "midnight"}
var paletteLabels = [5]string{"蓝白粉", "冰雾蓝", "粉紫雾", "红蓝暮光", "深夜蓝粉"}

func (p PaletteName) Key() string {
	if p < 0 || int(p) >= len(paletteKeys) {
		return paletteKeys[PaletteDefault]
	}
	return paletteKeys[p]
}

func (p PaletteName) Label() string {
	if p < 0 || int(p) >= len(paletteLabels) {
		return paletteLabels[PaletteDefault]
	}
	return paletteLabels[p]
}

// PaletteNameFromKey resolves unknown or empty keys to the default palette (paletteApi.unknownValue).
func PaletteNameFromKey(key string) PaletteName {
	for i, k := range paletteKeys {
		if equalFoldASCII(k, key) {
			return PaletteName(i)
		}
	}
	return PaletteDefault
}

// ColorRole enumerates the 26 semantic colour roles in tokens.palettes.* order.
type ColorRole int

const (
	ColorBG ColorRole = iota
	ColorSurface
	ColorText
	ColorMuted
	ColorBorder
	ColorLine
	ColorPrimary
	ColorOnPrimary
	ColorSoft
	ColorAccent
	ColorSuccess
	ColorSuccessSoft
	ColorWarning
	ColorWarningSoft
	ColorDanger
	ColorDangerSoft
	ColorOnDanger
	ColorMist
	ColorIris
	ColorPeach
	ColorMint
	ColorActionTint
	ColorDataBlue
	ColorDataRose
	ColorDataTeal
	ColorDataSlate
	ColorRoleCount
)

var colorRoleKeys = [26]string{
	"bg", "surface", "text", "muted", "border", "line", "primary", "onPrimary",
	"soft", "accent", "success", "successSoft", "warning", "warningSoft", "danger", "dangerSoft",
	"onDanger", "mist", "iris", "peach", "mint", "actionTint", "dataBlue", "dataRose",
	"dataTeal", "dataSlate",
}

func (r ColorRole) JSONKey() string {
	if r < 0 || int(r) >= len(colorRoleKeys) {
		return ""
	}
	return colorRoleKeys[r]
}

func ColorRoleFromJSONKey(key string) (ColorRole, bool) {
	for i, k := range colorRoleKeys {
		if k == key {
			return ColorRole(i), true
		}
	}
	return ColorBG, false
}

// SurfaceMode is the surface material axis (tokens.surfaceModes.modes).
type SurfaceMode int

const (
	SurfaceSolid SurfaceMode = iota
	SurfaceMica
	SurfaceFrosted
	SurfaceUltra
)

type surfaceModeInfo struct {
	key, labelZh, labelEn        string
	blur                         int
	lightOpacity, darkOpacity    float64
	actionOpacity, statusOpacity float64
	layerOpacityStep             float64
	lightHover, darkHover        float64
}

var surfaceModeInfos = [4]surfaceModeInfo{
	{"solid", "纯色", "Solid", 0, 1.0, 1.0, 1.0, 1.0, 0.0, 0.12, 0.14},
	{"mica", "云母", "Mica", 10, 0.84, 0.88, 0.92, 0.92, 0.06, 0.12, 0.14},
	{"frosted", "磨砂玻璃", "Frosted glass", 20, 0.40, 0.52, 0.86, 0.86, 0.08, 0.08, 0.10},
	{"ultra", "高透玻璃", "Ultra-clear glass", 28, 0.18, 0.30, 0.82, 0.82, 0.06, 0.06, 0.07},
}

func (m SurfaceMode) info() surfaceModeInfo {
	if m < 0 || int(m) >= len(surfaceModeInfos) {
		return surfaceModeInfos[SurfaceFrosted]
	}
	return surfaceModeInfos[m]
}

func (m SurfaceMode) Key() string                   { return m.info().key }
func (m SurfaceMode) LabelZh() string               { return m.info().labelZh }
func (m SurfaceMode) LabelEn() string               { return m.info().labelEn }
func (m SurfaceMode) BlurRadius() int               { return m.info().blur }
func (m SurfaceMode) ActionControlOpacity() float64 { return m.info().actionOpacity }
func (m SurfaceMode) StatusControlOpacity() float64 { return m.info().statusOpacity }
func (m SurfaceMode) LayerOpacityStep() float64     { return m.info().layerOpacityStep }

func (m SurfaceMode) Opacity(mode ThemeMode) float64 {
	info := m.info()
	if mode == ThemeDark {
		return info.darkOpacity
	}
	return info.lightOpacity
}

func (m SurfaceMode) HoverOverlayOpacity(mode ThemeMode) float64 {
	info := m.info()
	if mode == ThemeDark {
		return info.darkHover
	}
	return info.lightHover
}

func SurfaceModeFromKey(key string) SurfaceMode {
	for i := range surfaceModeInfos {
		if equalFoldASCII(surfaceModeInfos[i].key, key) {
			return SurfaceMode(i)
		}
	}
	return SurfaceFrosted
}

// TransparencyLevel is the transparency profile axis (tokens.transparencyLevels + reducedTransparency).
type TransparencyLevel int

const (
	TransparencyMica TransparencyLevel = iota
	TransparencyFrosted
	TransparencyUltra
	TransparencyReduced
)

type transparencyInfo struct {
	key, labelZh, labelEn       string
	soft                        [2]float64
	frosted                     [2]float64
	glass                       [2]float64
	action                      [2]float64
	status                      [2]float64
	track                       [2]float64
	tableHead                   [2]float64
	tableRow                    [2]float64
	tableHover                  [2]float64
	washStart, washMid, washEnd float64
	dialogBackdrop              float64
}

var transparencyInfos = [4]transparencyInfo{
	{"mica", "默认 · 云母", "Mica · Default",
		[2]float64{0.94, 0.94}, [2]float64{0.78, 0.84}, [2]float64{0.68, 0.76},
		[2]float64{0.84, 0.88}, [2]float64{0.86, 0.86}, [2]float64{0.84, 0.84},
		[2]float64{0.76, 0.82}, [2]float64{0.72, 0.76}, [2]float64{0.12, 0.14},
		0.12, 0.05, 0.14, 0.42},
	{"frosted", "半透明磨砂", "Frosted",
		[2]float64{0.90, 0.92}, [2]float64{0.52, 0.62}, [2]float64{0.42, 0.54},
		[2]float64{0.65, 0.72}, [2]float64{0.64, 0.70}, [2]float64{0.62, 0.66},
		[2]float64{0.58, 0.64}, [2]float64{0.48, 0.56}, [2]float64{0.08, 0.10},
		0.10, 0.04, 0.12, 0.34},
	{"ultra", "超高透明磨砂", "Ultra-clear frosted",
		[2]float64{0.82, 0.86}, [2]float64{0.28, 0.38}, [2]float64{0.20, 0.30},
		[2]float64{0.40, 0.46}, [2]float64{0.38, 0.44}, [2]float64{0.36, 0.42},
		[2]float64{0.36, 0.42}, [2]float64{0.28, 0.34}, [2]float64{0.06, 0.07},
		0.08, 0.03, 0.10, 0.26},
	{"reduced", "降低透明", "Reduced transparency",
		[2]float64{1, 1}, [2]float64{1, 1}, [2]float64{1, 1},
		[2]float64{1, 1}, [2]float64{1, 1}, [2]float64{1, 1},
		[2]float64{1, 1}, [2]float64{1, 1}, [2]float64{0.12, 0.14},
		0.12, 0.05, 0.14, 0.42},
}

func (l TransparencyLevel) info() transparencyInfo {
	if l < 0 || int(l) >= len(transparencyInfos) {
		return transparencyInfos[TransparencyMica]
	}
	return transparencyInfos[l]
}

func (l TransparencyLevel) Key() string                    { return l.info().key }
func (l TransparencyLevel) LabelZh() string                { return l.info().labelZh }
func (l TransparencyLevel) LabelEn() string                { return l.info().labelEn }
func (l TransparencyLevel) IsReduced() bool                { return l == TransparencyReduced }
func (l TransparencyLevel) WashStartOpacity() float64      { return l.info().washStart }
func (l TransparencyLevel) WashMiddleOpacity() float64     { return l.info().washMid }
func (l TransparencyLevel) WashEndOpacity() float64        { return l.info().washEnd }
func (l TransparencyLevel) DialogBackdropOpacity() float64 { return l.info().dialogBackdrop }

func modeIndex(mode ThemeMode) int {
	if mode == ThemeDark {
		return 1
	}
	return 0
}

func (l TransparencyLevel) SoftOpacity(mode ThemeMode) float64 { return l.info().soft[modeIndex(mode)] }
func (l TransparencyLevel) FrostedOpacity(mode ThemeMode) float64 {
	return l.info().frosted[modeIndex(mode)]
}
func (l TransparencyLevel) GlassOpacity(mode ThemeMode) float64 {
	return l.info().glass[modeIndex(mode)]
}
func (l TransparencyLevel) ActionOpacity(mode ThemeMode) float64 {
	return l.info().action[modeIndex(mode)]
}
func (l TransparencyLevel) StatusOpacity(mode ThemeMode) float64 {
	return l.info().status[modeIndex(mode)]
}
func (l TransparencyLevel) TrackOpacity(mode ThemeMode) float64 {
	return l.info().track[modeIndex(mode)]
}

// TableHeadOpacity / TableRowOpacity / TableHoverOpacity mirror
// tokens.transparencyLevels.levels.*.stateOpacity.{tableHead,tableRow,tableHover}.
func (l TransparencyLevel) TableHeadOpacity(mode ThemeMode) float64 {
	return l.info().tableHead[modeIndex(mode)]
}

func (l TransparencyLevel) TableRowOpacity(mode ThemeMode) float64 {
	return l.info().tableRow[modeIndex(mode)]
}

func (l TransparencyLevel) TableHoverOpacity(mode ThemeMode) float64 {
	return l.info().tableHover[modeIndex(mode)]
}

func TransparencyLevelFromKey(key string) TransparencyLevel {
	for i := range transparencyInfos {
		if equalFoldASCII(transparencyInfos[i].key, key) {
			return TransparencyLevel(i)
		}
	}
	return TransparencyMica
}

// ContainerMode mirrors the Web data-ae-container switch: container shells render only
// when enabled. The default is ContainerOff; component-level overrides win over the theme.
type ContainerMode int

const (
	ContainerOff ContainerMode = iota
	ContainerOn
)

func (m ContainerMode) Key() string {
	if m == ContainerOn {
		return "on"
	}
	return "off"
}

func ContainerModeFromKey(key string) ContainerMode {
	if equalFoldASCII(key, "on") {
		return ContainerOn
	}
	return ContainerOff
}

// RadiusMode is the global/local radius grade (tokens.radiusModes).
type RadiusMode int

const (
	RadiusModeDefault RadiusMode = iota
	RadiusModeSubtle
	RadiusModeNone
)

func (m RadiusMode) Key() string {
	switch m {
	case RadiusModeSubtle:
		return "subtle"
	case RadiusModeNone:
		return "none"
	}
	return "default"
}

func RadiusModeFromKey(key string) RadiusMode {
	switch {
	case equalFoldASCII(key, "subtle"):
		return RadiusModeSubtle
	case equalFoldASCII(key, "none"):
		return RadiusModeNone
	}
	return RadiusModeDefault
}

// RadiusShape selects the radius bucket used by components.
type RadiusShape int

const (
	ShapePanel RadiusShape = iota
	ShapeControl
	ShapeMicro
)

func (s RadiusShape) Radius(mode RadiusMode) int {
	switch mode {
	case RadiusModeSubtle:
		switch s {
		case ShapePanel:
			return RadiusSubtlePanel
		case ShapeControl:
			return RadiusSubtleControl
		default:
			return RadiusSubtleMicro
		}
	case RadiusModeNone:
		return RadiusNone
	}
	switch s {
	case ShapePanel:
		return RadiusXL
	case ShapeControl:
		return RadiusMD
	default:
		return RadiusSM
	}
}

// Density controls spacing metrics (tokens.density).
type Density int

const (
	DensityCompact Density = iota
	DensityComfortable
	DensitySpacious
)

type densityInfo struct {
	key                    string
	controlHeight, padding int
}

var densityInfos = [3]densityInfo{
	{"compact", 36, 16},
	{"comfortable", 40, 24},
	{"spacious", 44, 32},
}

func (d Density) info() densityInfo {
	if d < 0 || int(d) >= len(densityInfos) {
		return densityInfos[DensityComfortable]
	}
	return densityInfos[d]
}

func (d Density) Key() string        { return d.info().key }
func (d Density) ControlHeight() int { return d.info().controlHeight }
func (d Density) CardPadding() int   { return d.info().padding }

func DensityFromKey(key string) Density {
	for i := range densityInfos {
		if equalFoldASCII(densityInfos[i].key, key) {
			return Density(i)
		}
	}
	return DensityComfortable
}

// Typography roles (tokens.typography).
var FontCandidates = []string{
	"system-ui", "-apple-system", "Segoe UI", "PingFang SC", "Microsoft YaHei", "sans-serif",
}

type TypographyRole int

const (
	RoleDisplay TypographyRole = iota
	RolePageTitle
	RoleSectionTitle
	RoleBody
	RoleControl
	RoleCaption
)

type typographyInfo struct {
	key                      string
	size, lineHeight, weight int
}

var typographyInfos = [6]typographyInfo{
	{"display", 40, 52, 700},
	{"pageTitle", 28, 38, 650},
	{"sectionTitle", 20, 28, 650},
	{"body", 16, 26, 400},
	{"control", 14, 20, 500},
	{"caption", 12, 18, 400},
}

func (r TypographyRole) info() typographyInfo {
	if r < 0 || int(r) >= len(typographyInfos) {
		return typographyInfos[RoleBody]
	}
	return typographyInfos[r]
}

func (r TypographyRole) Key() string     { return r.info().key }
func (r TypographyRole) Size() int       { return r.info().size }
func (r TypographyRole) LineHeight() int { return r.info().lineHeight }
func (r TypographyRole) Weight() int     { return r.info().weight }

// Motion constants (tokens.motion). Durations are milliseconds.
const (
	MotionFastMs        = 140
	MotionSlowMs        = 220
	MotionReducedMs     = 0
	MotionPressScale    = 0.98
	MotionPressDuration = 80
)

var (
	MotionEase        = [4]float64{0.2, 0.8, 0.2, 1.0}
	MotionReleaseEase = [4]float64{0.22, 1.4, 0.42, 1.0}
)

func MotionFastMsFor(reduced bool) int {
	if reduced {
		return MotionReducedMs
	}
	return MotionFastMs
}

func MotionSlowMsFor(reduced bool) int {
	if reduced {
		return MotionReducedMs
	}
	return MotionSlowMs
}

func MotionPressDurationFor(reduced bool) int {
	if reduced {
		return MotionReducedMs
	}
	return MotionPressDuration
}

func MotionPressScaleFor(reduced bool) float64 {
	if reduced {
		return 1.0
	}
	return MotionPressScale
}

// ShadowSpec describes one shadow layer from themes.*.shadow, shadowFloat or shadowDirectional.
type ShadowSpec struct {
	X, Y, Blur, Spread, Opacity float64
	Color                       color.NRGBA
}

var shadowLight = []ShadowSpec{
	{1, 3, 8, 0, 0.04, ParseHex("#272c5f")},
	{4, 12, 32, -8, 0.09, ParseHex("#272c5f")},
}
var shadowDark = []ShadowSpec{
	{1, 3, 8, 0, 0.12, ParseHex("#040618")},
	{4, 12, 32, -8, 0.22, ParseHex("#040618")},
}
var shadowFloatLight = []ShadowSpec{
	{2, 5, 14, 0, 0.06, ParseHex("#272c5f")},
	{6, 20, 56, -10, 0.15, ParseHex("#272c5f")},
}
var shadowFloatDark = []ShadowSpec{
	{2, 5, 14, 0, 0.18, ParseHex("#040618")},
	{6, 20, 56, -10, 0.38, ParseHex("#040618")},
}
var shadowDirectionalLight = ShadowSpec{2, 6, 16, -8, 0.22, ParseHex("#2a4870")}
var shadowDirectionalDark = ShadowSpec{2, 6, 16, -8, 0.42, ParseHex("#030c19")}

func Shadows(mode ThemeMode) []ShadowSpec {
	if mode == ThemeDark {
		return shadowDark
	}
	return shadowLight
}

func ShadowsFloat(mode ThemeMode) []ShadowSpec {
	if mode == ThemeDark {
		return shadowFloatDark
	}
	return shadowFloatLight
}

func ShadowDirectional(mode ThemeMode) ShadowSpec {
	if mode == ThemeDark {
		return shadowDirectionalDark
	}
	return shadowDirectionalLight
}

func HighlightColor(mode ThemeMode) color.NRGBA {
	if mode == ThemeDark {
		return HighlightColorDark
	}
	return HighlightColorLight
}

func HighlightOpacity(mode ThemeMode) float64 {
	if mode == ThemeDark {
		return HighlightOpacityDark
	}
	return HighlightOpacityLight
}

func ActionInk(mode ThemeMode) color.NRGBA {
	if mode == ThemeDark {
		return ControlGlassDarkActionInk
	}
	return ControlGlassLightActionInk
}

func DangerInk(mode ThemeMode) color.NRGBA {
	if mode == ThemeDark {
		return ControlGlassDarkDangerInk
	}
	return ControlGlassLightDangerInk
}

func TrackInk(mode ThemeMode) color.NRGBA {
	if mode == ThemeDark {
		return ControlGlassDarkTrackInk
	}
	return ControlGlassLightTrackInk
}

// TintPair mirrors tokens.ambient.tintPairs.
func TintPair(tint ColorRole) ColorRole {
	switch tint {
	case ColorMist:
		return ColorPeach
	case ColorIris:
		return ColorIris
	case ColorPeach:
		return ColorPeach
	case ColorMint:
		return ColorMint
	default:
		return ColorPeach
	}
}

func NestedTint(depth int) ColorRole {
	if depth < 1 || depth > NestedMaxDepth {
		return ColorMist
	}
	return NestedTints[depth-1]
}

func NestedMix(depth int) float64 {
	if depth < 1 || depth > NestedMaxDepth {
		return 0
	}
	return NestedMixes[depth-1]
}

func equalFoldASCII(a, b string) bool {
	if len(a) != len(b) {
		return false
	}
	for i := 0; i < len(a); i++ {
		ca, cb := a[i], b[i]
		if ca >= 'A' && ca <= 'Z' {
			ca += 'a' - 'A'
		}
		if cb >= 'A' && cb <= 'Z' {
			cb += 'a' - 'A'
		}
		if ca != cb {
			return false
		}
	}
	return true
}
