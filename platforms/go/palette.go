// Aether UI · Go 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

package aetherui

import "image/color"

// PaletteColor resolves a semantic role from tokens.palettes[palette][theme].
func PaletteColor(palette PaletteName, mode ThemeMode, role ColorRole) color.NRGBA {
	pi := int(palette)
	if pi < 0 || pi >= len(paletteValues) {
		pi = int(PaletteDefault)
	}
	mi := modeIndex(mode)
	ri := int(role)
	if ri < 0 || ri >= int(ColorRoleCount) {
		return color.NRGBA{}
	}
	return paletteValues[pi][mi][ri]
}
