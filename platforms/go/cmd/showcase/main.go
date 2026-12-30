// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

// Command showcase renders the Aether UI Go showcase to a PNG file or stdout.
//
// Usage:
//
//	go run ./cmd/showcase --out build/showcase.png
//	go run ./cmd/showcase --out - > showcase.png
//	go run ./cmd/showcase --dark --palette ice --fallback build/showcase.png
package main

import (
	"fmt"
	"image"
	"image/png"
	"os"
	"path/filepath"
	"strings"

	"github.com/AskaEth/AetherUI/platforms/go"
)

const (
	showcaseWidth  = 980
	showcaseHeight = 5480
)

func main() {
	outPath := ""
	dark := false
	fallback := false
	palette := aetherui.PaletteDefault
	args := os.Args[1:]
	for i := 0; i < len(args); i++ {
		switch args[i] {
		case "--out", "-o":
			if i+1 >= len(args) {
				fail("missing path after " + args[i])
			}
			i++
			outPath = args[i]
		case "--dark":
			dark = true
		case "--fallback":
			fallback = true
		case "--palette":
			if i+1 >= len(args) {
				fail("missing palette after --palette")
			}
			i++
			palette = aetherui.PaletteNameFromKey(args[i])
		case "--help", "-h":
			usage()
			return
		default:
			if strings.HasPrefix(args[i], "-") && args[i] != "-" {
				fail("unknown flag " + args[i])
			}
			outPath = args[i]
		}
	}

	theme := aetherui.DefaultTheme().
		WithPaletteName(palette).
		WithBackdropBlurAvailable(!fallback).
		WithContainerMode(aetherui.ContainerOn)
	if dark {
		theme = theme.WithThemeMode(aetherui.ThemeDark)
	}
	img := renderShowcase(theme)

	if outPath == "" || outPath == "-" {
		if err := png.Encode(os.Stdout, img); err != nil {
			fail("encode PNG: " + err.Error())
		}
		return
	}
	if dir := filepath.Dir(outPath); dir != "" && dir != "." {
		if err := os.MkdirAll(dir, 0o755); err != nil {
			fail("create output directory: " + err.Error())
		}
	}
	f, err := os.Create(outPath)
	if err != nil {
		fail("create output file: " + err.Error())
	}
	if err := png.Encode(f, img); err != nil {
		f.Close()
		fail("encode PNG: " + err.Error())
	}
	if err := f.Close(); err != nil {
		fail("close output file: " + err.Error())
	}
	abs, _ := filepath.Abs(outPath)
	fmt.Println("Exported showcase to " + abs)
}

func fail(message string) {
	fmt.Fprintln(os.Stderr, "showcase: "+message)
	os.Exit(1)
}

func usage() {
	fmt.Fprintln(os.Stderr, "Usage: showcase [--out <path|->] [--dark] [--fallback] [--palette <default|ice|blush|twilight|midnight>]")
}

func renderShowcase(theme *aetherui.Theme) *image.NRGBA {
	img := image.NewNRGBA(image.Rect(0, 0, showcaseWidth, showcaseHeight))
	aetherui.PaintAmbientBackground(img, showcaseWidth, showcaseHeight, theme)

	label(img, theme, "Aether UI - Go "+aetherui.LibraryVersion, aetherui.RolePageTitle, aetherui.ColorText, 40, 18, false)
	label(img, theme, "Zero-dep stdlib glass - top-left light - no borders", aetherui.RoleCaption, aetherui.ColorMuted, 40, 54, false)

	drawFocusCard(img, theme)
	drawSurfaceCard(img, theme)
	drawStateCard(img, theme)
	drawControlsCard(img, theme)
	drawAdvancedCard(img, theme)
	drawLayoutCard(img, theme)
	drawDataCard(img, theme)
	drawCodeChartCard(img, theme)
	drawContentCard(img, theme)
	drawDetailLoadingCard(img, theme)
	drawDrawerCard(img, theme)
	return img
}

func drawDetailLoadingCard(img *image.NRGBA, theme *aetherui.Theme) {
	card := aetherui.NewGlassCard(theme)
	card.Rect = aetherui.Rect{X: 32, Y: 4320, W: 916, H: 660}
	card.Draw(img)

	x, y := card.Rect.X+40, card.Rect.Y+40
	label(img, theme, "Detail, content & loading", aetherui.RoleSectionTitle, aetherui.ColorText, x, y, false)
	label(img, theme, "Detail header, content panel, skeleton and spinner variants.",
		aetherui.RoleCaption, aetherui.ColorMuted, x, y+32, false)

	detail := aetherui.NewDetailHeader(theme, "COASTAL LIGHT", "FOUR ORIGINAL PIECES AND SYNCED POEMS.")
	detail.Eyebrow = "ALBUM"
	detail.SetMeta("2026", "4 TRACKS", "32 MIN")
	detail.AddAction("PLAY ALL", aetherui.ButtonPrimary)
	detail.AddAction("SHARE", aetherui.ButtonSecondary)
	detail.Rect = aetherui.Rect{X: x, Y: y + 64, W: 836, H: 280}
	detail.Draw(img)

	panel := aetherui.NewContentPanel(theme, "SLEEVES", "CENTERED LINER NOTES AND CREDITS.")
	panel.Align = aetherui.ContentAlignCenter
	panel.AddAction("SAVE", aetherui.ButtonPrimary)
	panel.AddAction("MORE", aetherui.ButtonSecondary)
	panel.Rect = aetherui.Rect{X: x, Y: y + 360, W: 300, H: panel.HeightForWidth(300)}
	panel.Draw(img)

	label(img, theme, "SKELETON", aetherui.RoleCaption, aetherui.ColorMuted, x+330, y+360, true)
	textSkel := aetherui.NewSkeleton(theme, aetherui.SkeletonText)
	textSkel.Width = 220
	textSkel.Rect = aetherui.Rect{X: x + 330, Y: y + 384, W: 220, H: 12}
	textSkel.Draw(img)

	blockSkel := aetherui.NewSkeleton(theme, aetherui.SkeletonBlock)
	blockSkel.Width = 220
	blockSkel.Height = 80
	blockSkel.ShimmerProgress = 0.5
	blockSkel.Rect = aetherui.Rect{X: x + 330, Y: y + 408, W: 220, H: 80}
	blockSkel.Draw(img)

	circleSkel := aetherui.NewSkeleton(theme, aetherui.SkeletonCircle)
	circleSkel.Rect = aetherui.Rect{X: x + 566, Y: y + 384, W: 40, H: 40}
	circleSkel.Draw(img)

	variants := []struct {
		name    string
		variant aetherui.SpinnerVariant
		angle   float64
		prog    float64
	}{
		{"ORBIT", aetherui.SpinnerOrbit, 35, 0.35},
		{"PRISM", aetherui.SpinnerPrism, 20, 0.25},
		{"FOLD", aetherui.SpinnerFold, 0, 0.35},
		{"ECHO", aetherui.SpinnerEcho, 40, 0.25},
	}
	for i, item := range variants {
		spin := aetherui.NewSpinner(theme, item.variant)
		spin.Angle = item.angle
		spin.Progress = item.prog
		spin.Rect = aetherui.Rect{X: x + 660, Y: y + 384 + i*44, W: 24, H: 24}
		spin.Draw(img)
		label(img, theme, item.name, aetherui.RoleCaption, aetherui.ColorMuted, x+696, y+387+i*44, false)
	}
}

func drawContentCard(img *image.NRGBA, theme *aetherui.Theme) {
	card := aetherui.NewGlassCard(theme)
	card.Rect = aetherui.Rect{X: 32, Y: 3426, W: 916, H: 870}
	card.Draw(img)

	x, y := card.Rect.X+40, card.Rect.Y+40
	label(img, theme, "Content & path editor", aetherui.RoleSectionTitle, aetherui.ColorText, x, y, false)
	label(img, theme, "Empty state, stat cards, summary and path list editor.",
		aetherui.RoleCaption, aetherui.ColorMuted, x, y+32, false)

	empty := aetherui.NewEmptyState(theme, "NO FILES", "ADD A PATH TO START")
	empty.AddAction("BROWSE", aetherui.ButtonPrimary)
	empty.Rect = aetherui.Rect{X: x, Y: y + 64, W: 248, H: 252}
	empty.Draw(img)

	summary := aetherui.NewSummary(theme, "SCAN SUMMARY")
	summary.Note = "JUST NOW"
	summary.AddItem("IMPORTED", "128")
	summary.AddItemWithMeta("SKIPPED", "3", "UNREADABLE", aetherui.StatusWarning)
	summary.AddItemWithMeta("FAILED", "1", "PERMISSION", aetherui.StatusDanger)
	summary.AddItemWithMeta("DONE", "99", "", aetherui.StatusSuccess)
	summary.Rect = aetherui.Rect{X: x + 264, Y: y + 64, W: 288, H: 338}
	summary.Draw(img)

	stat1 := aetherui.NewStat(theme, "TRACKS", "1280")
	stat1.Trend = "+12"
	stat1.TrendTone = aetherui.StatusSuccess
	stat1.Meta = "THIS SCAN"
	stat1.Rect = aetherui.Rect{X: x + 568, Y: y + 64, W: 268, H: 172}
	stat1.Draw(img)

	stat2 := aetherui.NewStat(theme, "SKIPPED", "3")
	stat2.Trend = "-1"
	stat2.TrendTone = aetherui.StatusWarning
	stat2.Rect = aetherui.Rect{X: x + 568, Y: y + 64 + 172 + 12, W: 268, H: 150}
	stat2.Draw(img)

	editor := aetherui.NewPathListEditorWithItems(theme, []string{
		"/data/library", "/mnt/archive", "/media/incoming", "/srv/backup",
	})
	editor.HoverIndex = 2
	editor.StartEdit(1)
	editor.EditBuffer = "/mnt/archive-2026"
	editor.ShowError(editor.EmptyError)
	editor.Rect = aetherui.Rect{X: x, Y: y + 418, W: 836, H: 370}
	editor.Draw(img)
}

func drawFocusCard(img *image.NRGBA, theme *aetherui.Theme) {
	card := aetherui.NewGlassCard(theme)
	card.Rect = aetherui.Rect{X: 32, Y: 78, W: 430, H: 400}
	card.Draw(img)

	x, y, w := card.Rect.X+40, card.Rect.Y+40, card.Rect.W-80
	label(img, theme, "Today's focus", aetherui.RoleSectionTitle, aetherui.ColorText, x, y, false)
	label(img, theme, "Completed rounds only.", aetherui.RoleCaption, aetherui.ColorMuted, x, y+32, false)

	// Badges row.
	bx := x
	for _, b := range []*aetherui.AetherBadge{
		aetherui.NewBadge(theme, "DONE", aetherui.BadgeSuccess),
		aetherui.NewBadge(theme, "DUE SOON", aetherui.BadgeWarning),
		aetherui.NewBadge(theme, "ACTION", aetherui.BadgeDanger),
	} {
		bw, bh := b.PreferredSize()
		b.Rect = aetherui.Rect{X: bx, Y: y + 68, W: bw, H: bh}
		b.Draw(img)
		bx += bw + 8
	}

	// Label + switch row.
	label(img, theme, "Sound cues", aetherui.RoleControl, aetherui.ColorText, x, y+124, false)
	sw := aetherui.NewSwitch(theme, true)
	sw.Rect = aetherui.Rect{X: x + w - 60, Y: y + 116, W: 60, H: 40}
	sw.Draw(img)

	// Buttons row.
	btnX := x
	for _, b := range []*aetherui.AetherButton{
		aetherui.NewButton(theme, "Start", aetherui.ButtonPrimary),
		aetherui.NewButton(theme, "Edit", aetherui.ButtonSecondary),
		aetherui.NewButton(theme, "Delete", aetherui.ButtonDanger),
	} {
		bw, bh := b.PreferredSize()
		b.Rect = aetherui.Rect{X: btnX, Y: y + 168, W: bw, H: bh}
		b.Draw(img)
		btnX += bw + 8
	}

	label(img, theme, "Try buttons and switches.", aetherui.RoleCaption, aetherui.ColorMuted, x, y+232, false)
	label(img, theme, "No inner shadow or border", aetherui.RoleCaption, aetherui.ColorMuted, x, y+260, false)

	// A nested surface demonstrating depth differentiation.
	nested := aetherui.NewGlassCard(theme)
	nested.SetNestingDepth(2)
	nested.Rect = aetherui.Rect{X: x - 16, Y: y + 294, W: w + 32, H: 46}
	nested.Draw(img)
	label(img, theme, "Nested layer (depth 2)", aetherui.RoleCaption, aetherui.ColorText, x+10, y+307, true)
}

func drawSurfaceCard(img *image.NRGBA, theme *aetherui.Theme) {
	card := aetherui.NewGlassCard(theme)
	card.Rect = aetherui.Rect{X: 494, Y: 78, W: 454, H: 400}
	card.Draw(img)

	x, y, w := card.Rect.X+40, card.Rect.Y+40, card.Rect.W-80
	label(img, theme, "Surfaces & palettes", aetherui.RoleSectionTitle, aetherui.ColorText, x, y, false)
	label(img, theme, "Four modes, five paired palettes.", aetherui.RoleCaption, aetherui.ColorMuted, x, y+32, false)

	modes := []aetherui.SurfaceMode{
		aetherui.SurfaceSolid, aetherui.SurfaceMica, aetherui.SurfaceFrosted, aetherui.SurfaceUltra,
	}
	swatchW := (w - 12) / 2
	swatchH := 82
	for i, mode := range modes {
		col, row := i%2, i/2
		sw := aetherui.NewGlassCard(theme)
		m := mode
		sw.SetSurfaceModeOverride(&m)
		sw.Rect = aetherui.Rect{X: x + col*(swatchW+12), Y: y + 66 + row*(swatchH+12), W: swatchW, H: swatchH}
		sw.Draw(img)
		label(img, theme, strings.ToUpper(mode.Key()), aetherui.RoleControl, aetherui.ColorText,
			sw.Rect.X+24, sw.Rect.Y+18, true)
	}

	label(img, theme, fmt.Sprintf("Palette: %s", theme.PaletteName.Key()),
		aetherui.RoleCaption, aetherui.ColorMuted, x, y+264, false)
	label(img, theme, fmt.Sprintf("Surface: %s - alpha: %s", theme.SurfaceMode.Key(), theme.TransparencyLevel.Key()),
		aetherui.RoleCaption, aetherui.ColorMuted, x, y+284, false)
	label(img, theme, fmt.Sprintf("Density: %s", theme.Density.Key()),
		aetherui.RoleCaption, aetherui.ColorMuted, x, y+304, false)
	if theme.BackdropBlurAvailable {
		label(img, theme, "Backdrop: host static translucency", aetherui.RoleCaption, aetherui.ColorMuted, x, y+324, false)
	} else {
		label(img, theme, "Backdrop: opaque fallback", aetherui.RoleCaption, aetherui.ColorMuted, x, y+324, false)
	}
}

func drawStateCard(img *image.NRGBA, theme *aetherui.Theme) {
	card := aetherui.NewGlassCard(theme)
	card.Rect = aetherui.Rect{X: 32, Y: 494, W: 916, H: 238}
	card.Draw(img)

	x, y := card.Rect.X+40, card.Rect.Y+40
	label(img, theme, "Component states", aetherui.RoleSectionTitle, aetherui.ColorText, x, y, false)
	label(img, theme, "Variants, focus ring, disabled and badges.",
		aetherui.RoleCaption, aetherui.ColorMuted, x, y+32, false)

	primary := aetherui.NewButton(theme, "Primary - focus", aetherui.ButtonPrimary)
	primary.ShowFocusRing = true
	secondary := aetherui.NewButton(theme, "Secondary", aetherui.ButtonSecondary)
	danger := aetherui.NewButton(theme, "Danger", aetherui.ButtonDanger)
	disabled := aetherui.NewButton(theme, "Disabled", aetherui.ButtonSecondary)
	disabled.Disabled = true
	btnX := x
	for _, b := range []*aetherui.AetherButton{primary, secondary, danger, disabled} {
		bw, bh := b.PreferredSize()
		b.Rect = aetherui.Rect{X: btnX, Y: y + 64, W: bw, H: bh}
		b.Draw(img)
		btnX += bw + 12
	}

	badgeX := x
	for _, b := range []*aetherui.AetherBadge{
		aetherui.NewBadge(theme, "DRAFT", aetherui.BadgeNeutral),
		aetherui.NewBadge(theme, "DONE", aetherui.BadgeSuccess),
		aetherui.NewBadge(theme, "DUE SOON", aetherui.BadgeWarning),
		aetherui.NewBadge(theme, "ACTION", aetherui.BadgeDanger),
	} {
		bw, bh := b.PreferredSize()
		b.Rect = aetherui.Rect{X: badgeX, Y: y + 136, W: bw, H: bh}
		b.Draw(img)
		badgeX += bw + 10
	}

	label(img, theme, "Reduced transparency", aetherui.RoleControl, aetherui.ColorText, x+526, y+142, false)
	sw := aetherui.NewSwitch(theme, theme.ReducedTransparency)
	sw.Rect = aetherui.Rect{X: x + 776, Y: y + 130, W: 60, H: 40}
	sw.Draw(img)
}

func drawControlsCard(img *image.NRGBA, theme *aetherui.Theme) {
	card := aetherui.NewGlassCard(theme)
	card.Rect = aetherui.Rect{X: 32, Y: 756, W: 916, H: 392}
	card.Draw(img)

	x, y := card.Rect.X+40, card.Rect.Y+40
	label(img, theme, "Interactive controls", aetherui.RoleSectionTitle, aetherui.ColorText, x, y, false)
	label(img, theme, "Checkbox, radio, slider, progress, alert and tabs.",
		aetherui.RoleCaption, aetherui.ColorMuted, x, y+32, false)

	checks := []*aetherui.AetherCheckbox{
		aetherui.NewCheckbox(theme, "Remember", true),
		aetherui.NewCheckbox(theme, "Notify", false),
		aetherui.NewCheckbox(theme, "Mixed", false),
	}
	checks[2].SetIndeterminate(true)
	bx := x
	for _, c := range checks {
		cw, ch := c.PreferredSize()
		c.Rect = aetherui.Rect{X: bx, Y: y + 64, W: cw, H: ch}
		c.Draw(img)
		bx += cw + 8
	}

	rx := x + 430
	for _, r := range []*aetherui.AetherRadio{
		aetherui.NewRadio(theme, "5 MIN", true),
		aetherui.NewRadio(theme, "10 MIN", false),
	} {
		rw, rh := r.PreferredSize()
		r.Rect = aetherui.Rect{X: rx, Y: y + 64, W: rw, H: rh}
		r.Draw(img)
		rx += rw + 8
	}

	slider := aetherui.NewSlider(theme, 0, 100, 70)
	sw, sh := slider.PreferredSize()
	slider.Rect = aetherui.Rect{X: x, Y: y + 108, W: sw, H: sh}
	slider.Draw(img)

	label(img, theme, "Progress 60%", aetherui.RoleCaption, aetherui.ColorMuted, x+300, y+100, false)
	progress := aetherui.NewProgress(theme, 0.6)
	pw, ph := progress.PreferredSize()
	progress.Rect = aetherui.Rect{X: x + 300, Y: y + 122, W: pw, H: ph}
	progress.Draw(img)

	alert := aetherui.NewAlert(theme, "Sync failed. Please retry.", aetherui.AlertDanger)
	alert.Title = "Sync notice"
	aw, ah := alert.PreferredSize()
	alert.Rect = aetherui.Rect{X: x, Y: y + 176, W: aw, H: ah}
	alert.Draw(img)

	tabs := aetherui.NewTabs(theme)
	tabs.AddTab("Overview")
	tabs.AddTab("Records")
	tabs.AddTab("Settings")
	tabs.SetSelectedIndex(1)
	tw, th := tabs.PreferredSize()
	tabs.Rect = aetherui.Rect{X: x + 400, Y: y + 176, W: tw, H: th}
	tabs.Draw(img)
}

func label(img *image.NRGBA, theme *aetherui.Theme, text string, role aetherui.TypographyRole,
	colorRole aetherui.ColorRole, x, y int, bold bool) {
	l := aetherui.NewLabelWithRole(theme, text, role, colorRole)
	l.Bold = bold
	w, h := l.PreferredSize()
	l.Rect = aetherui.Rect{X: x, Y: y, W: w, H: h}
	l.Draw(img)
}

func drawAdvancedCard(img *image.NRGBA, theme *aetherui.Theme) {
	card := aetherui.NewGlassCard(theme)
	card.Rect = aetherui.Rect{X: 32, Y: 1172, W: 916, H: 760}
	card.Draw(img)

	x, y := card.Rect.X+40, card.Rect.Y+40
	label(img, theme, "Advanced controls & containers", aetherui.RoleSectionTitle, aetherui.ColorText, x, y, false)
	label(img, theme, "Text fields, select menu, dialog, toast tones and container switch.",
		aetherui.RoleCaption, aetherui.ColorMuted, x, y+32, false)

	field := aetherui.NewTextField(theme, "EMAIL ADDRESS")
	field.Rect = aetherui.Rect{X: x, Y: y + 64, W: 240, H: 56}
	field.Draw(img)

	valueField := aetherui.NewTextField(theme, "")
	valueField.Text = "HELLO AETHER"
	valueField.ShowFocusRing = true
	valueField.Rect = aetherui.Rect{X: x + 252, Y: y + 64, W: 240, H: 56}
	valueField.Draw(img)

	selectBox := aetherui.NewSelect(theme, "CHOOSE...")
	selectBox.AddOption("ALPHA")
	selectBox.AddOption("BETA")
	selectBox.AddOption("GAMMA")
	selectBox.SelectIndex(1)
	selectBox.Rect = aetherui.Rect{X: x + 504, Y: y + 64, W: 240, H: 56}
	selectBox.Draw(img)

	area := aetherui.NewTextArea(theme, "WRITE A NOTE...")
	area.Rect = aetherui.Rect{X: x, Y: y + 134, W: 340, H: 116}
	area.Draw(img)

	selectBox.SetOpen(true)
	selectBox.SetHighlightedIndex(2)
	mw, mh := selectBox.MenuPreferredSize()
	selectBox.MenuRect = aetherui.Rect{X: x + 368, Y: y + 134, W: mw, H: mh}
	selectBox.DrawMenu(img)

	dialog := aetherui.NewDialog(theme, "CONFIRM", "APPLY CHANGES?")
	dialog.AddAction("CANCEL")
	dialog.AddAction("APPLY")
	dialog.Rect = aetherui.Rect{X: x, Y: y + 292, W: 420, H: 220}
	dialog.Draw(img)

	toasts := []*aetherui.AetherToast{
		aetherui.NewToast(theme, "INFO: SYNC STARTED", aetherui.ToastInfo),
		aetherui.NewToast(theme, "SUCCESS: SAVED", aetherui.ToastSuccess),
		aetherui.NewToast(theme, "WARNING: CHECK INPUT", aetherui.ToastWarning),
		aetherui.NewToast(theme, "DANGER: SYNC FAILED", aetherui.ToastDanger),
	}
	for i, toast := range toasts {
		toast.Rect = aetherui.Rect{X: x + 436, Y: y + 292 + i*68, W: 384, H: 64}
		toast.Draw(img)
	}

	label(img, theme, "CONTAINER ON", aetherui.RoleCaption, aetherui.ColorMuted, x, y+580, true)
	onCard := aetherui.NewGlassCard(theme)
	onCard.Rect = aetherui.Rect{X: x, Y: y + 602, W: 260, H: 76}
	onCard.Draw(img)
	label(img, theme, "GLASS SHELL", aetherui.RoleCaption, aetherui.ColorText, x+24, y+630, true)

	label(img, theme, "CONTAINER OFF (DEFAULT)", aetherui.RoleCaption, aetherui.ColorMuted, x+288, y+580, true)
	offCard := aetherui.NewGlassCard(theme)
	offMode := aetherui.ContainerOff
	offCard.SetContainerModeOverride(&offMode)
	offCard.Rect = aetherui.Rect{X: x + 288, Y: y + 602, W: 260, H: 76}
	offCard.Draw(img)
	label(img, theme, "NO SHELL - LAYOUT KEPT", aetherui.RoleCaption, aetherui.ColorMuted, x+312, y+630, true)
}

func drawLayoutCard(img *image.NRGBA, theme *aetherui.Theme) {
	card := aetherui.NewGlassCard(theme)
	card.Rect = aetherui.Rect{X: 32, Y: 1948, W: 916, H: 350}
	card.Draw(img)

	x, y := card.Rect.X+40, card.Rect.Y+40
	label(img, theme, "Layout shells", aetherui.RoleSectionTitle, aetherui.ColorText, x, y, false)
	label(img, theme, "Topbar, bottombar and sidebar (ContainerMode on).",
		aetherui.RoleCaption, aetherui.ColorMuted, x, y+32, false)

	topbar := aetherui.NewTopbar(theme)
	topbar.AddChild("AETHER", 0, 0)
	topbar.AddChild("DOCS", 0, 0)
	topbar.AddChild("SETTINGS", 0, 0)
	topbar.Rect = aetherui.Rect{X: x, Y: y + 64, W: 420, H: 96}
	topbar.Draw(img)

	bottombar := aetherui.NewBottombar(theme)
	bottombar.AddChild("READY", 0, 0)
	bottombar.AddChild("V0.1.0", 0, 0)
	bottombar.Rect = aetherui.Rect{X: x, Y: y + 174, W: 420, H: 96}
	bottombar.Draw(img)

	sidebar := aetherui.NewSidebar(theme)
	sidebar.AddChild("OVERVIEW", 0, 0)
	sidebar.AddChild("PROJECTS", 0, 0)
	sidebar.AddChild("SETTINGS", 0, 0)
	sidebar.Rect = aetherui.Rect{X: x + 444, Y: y + 64, W: 380, H: 208}
	sidebar.Draw(img)
}

func drawDataCard(img *image.NRGBA, theme *aetherui.Theme) {
	card := aetherui.NewGlassCard(theme)
	card.Rect = aetherui.Rect{X: 32, Y: 2314, W: 916, H: 480}
	card.Draw(img)

	x, y := card.Rect.X+40, card.Rect.Y+40
	label(img, theme, "Menu & table", aetherui.RoleSectionTitle, aetherui.ColorText, x, y, false)
	label(img, theme, "Floating menu, empty state and data table with zebra/hover/selected rows.",
		aetherui.RoleCaption, aetherui.ColorMuted, x, y+32, false)

	menu := aetherui.NewMenu(theme)
	menu.AddItem("COPY LINK")
	menu.AddItem("EXPORT DATA")
	menu.AddDisabledItem("ARCHIVE")
	menu.AddItem("DELETE")
	menu.Select(1)
	menu.HoverIndex = 0
	menu.FocusIndex = 1
	menu.Rect = aetherui.Rect{X: x, Y: y + 64, W: 224, H: 188}
	menu.Draw(img)

	empty := aetherui.NewTable(theme)
	empty.AddColumn("EMPTY", 0, aetherui.TableAlignLeft)
	empty.EmptyText = "NO RECORDS"
	empty.Rect = aetherui.Rect{X: x, Y: y + 268, W: 224, H: 146}
	empty.Draw(img)

	table := aetherui.NewTable(theme)
	table.AddColumn("TASK", 220, aetherui.TableAlignLeft)
	table.AddColumn("TIME", 100, aetherui.TableAlignRight)
	table.AddColumn("STATE", 0, aetherui.TableAlignCenter)
	table.AddRow("WRITE DOCS", "45 MIN", "DONE")
	table.AddRow("REVIEW PR", "20 MIN", "OPEN")
	table.AddRowWithDisabled(true, "ARCHIVE OLD", "0 MIN", "SKIP")
	table.AddRow("SHIP 0.1.0", "10 MIN", "DONE")
	table.SelectRow(1)
	table.SetHoverRow(0)
	table.Rect = aetherui.Rect{X: x + 248, Y: y + 64, W: 588, H: 250}
	table.Draw(img)
}

func drawCodeChartCard(img *image.NRGBA, theme *aetherui.Theme) {
	card := aetherui.NewGlassCard(theme)
	card.Rect = aetherui.Rect{X: 32, Y: 2810, W: 916, H: 600}
	card.Draw(img)

	x, y := card.Rect.X+40, card.Rect.Y+40
	label(img, theme, "Code card & chart", aetherui.RoleSectionTitle, aetherui.ColorText, x, y, false)
	label(img, theme, "Gutter, stripes, copy pill, chart grid, legend and data colors.",
		aetherui.RoleCaption, aetherui.ColorMuted, x, y+32, false)

	codeCard := aetherui.NewCodeCard(theme)
	codeCard.Title = "PULSE.GO"
	codeCard.SetLanguage("GO")
	codeCard.Meta = "OFFLINE"
	codeCard.Code = "func draw() {\n  card := New()\n  card.Draw(img)\n}"
	codeCard.Rect = aetherui.Rect{X: x, Y: y + 64, W: 400, H: 216}
	codeCard.Draw(img)

	spark := aetherui.NewChart(theme, aetherui.ChartSparkline)
	spark.Title = "LATENCY"
	spark.Unit = "MS"
	spark.SetLabels("09:00", "09:05", "09:10", "09:15")
	spark.AddSeries("P95", 120, 132, 128, 144)
	spark.SelectedIndex = 3
	spark.Rect = aetherui.Rect{X: x, Y: y + 294, W: 400, H: 216}
	spark.Draw(img)

	line := aetherui.NewChart(theme, aetherui.ChartLine)
	line.Title = "LATENCY"
	line.Unit = "MS"
	line.SetLabels("09:00", "09:05", "09:10", "09:15")
	line.AddSeries("SEARCH", 120, 132, aetherui.ChartMissing, 144)
	line.AddSeries("AUTH", 88, 91, 95, 89)
	line.SelectedIndex = 2
	line.Rect = aetherui.Rect{X: x + 420, Y: y + 64, W: 416, H: 440}
	line.Draw(img)
}

func drawDrawerCard(img *image.NRGBA, theme *aetherui.Theme) {
	card := aetherui.NewGlassCard(theme)
	card.Rect = aetherui.Rect{X: 32, Y: 5010, W: 916, H: 440}
	card.Draw(img)

	x, y := card.Rect.X+40, card.Rect.Y+40
	label(img, theme, "Drawer", aetherui.RoleSectionTitle, aetherui.ColorText, x, y, false)
	label(img, theme, "Side drawer with header, wrapped body, footer actions and container switch.",
		aetherui.RoleCaption, aetherui.ColorMuted, x, y+32, false)

	right := aetherui.NewDrawer(theme, "QUEUE", "TRACK ONE\nTRACK TWO\nTRACK THREE")
	right.AddFooterAction("CLOSE", aetherui.ButtonSecondary)
	right.AddFooterAction("PLAY", aetherui.ButtonPrimary)
	right.Rect = aetherui.Rect{X: x, Y: y + 64, W: 400, H: 320}
	right.Draw(img)
	label(img, theme, "RIGHT - CONTAINER ON", aetherui.RoleCaption, aetherui.ColorMuted, x+16, y+388, true)

	left := aetherui.NewDrawer(theme, "FILTERS", "FILTER OPTIONS STAY VISIBLE WITHOUT THE CONTAINER SHELL.")
	left.Side = aetherui.DrawerSideLeft
	off := aetherui.ContainerOff
	left.SetContainerModeOverride(&off)
	left.AddFooterAction("RESET", aetherui.ButtonSecondary)
	left.AddFooterAction("APPLY", aetherui.ButtonPrimary)
	left.Rect = aetherui.Rect{X: x + 432, Y: y + 64, W: 400, H: 320}
	left.Draw(img)
	label(img, theme, "LEFT - CONTAINER OFF", aetherui.RoleCaption, aetherui.ColorMuted, x+448, y+388, true)
}
