// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma Singleton
import QtQuick

QtObject {
    id: theme
    readonly property var tokens: AetherTokens.data
    readonly property string languageVersion: tokens.version
    readonly property bool systemDark: AetherPlatform.systemDark
    property bool dark: tokens.defaults.theme === "dark"
    property string paletteName: tokens.defaults.palette
    property string radiusMode: tokens.defaults.radius
    property string density: tokens.defaults.density
    property string surface: tokens.defaults.surface
    property bool containers: false
    property bool reducedMotion: false
    property bool reducedTransparency: false

    readonly property string tone: dark ? "dark" : "light"
    readonly property var palettes: tokens.paletteApi.values
    readonly property var colors: (palettes.includes(paletteName)
        ? tokens.palettes[paletteName] : tokens.palettes.default)[tone]
    readonly property color background: colors.bg
    readonly property color paper: colors.surface
    readonly property color ink: colors.text
    readonly property color muted: colors.muted
    readonly property color primary: colors.primary
    readonly property color primaryInk: colors["onPrimary"]
    readonly property color accent: colors.accent
    readonly property color mist: colors.mist
    readonly property color peach: colors.peach
    readonly property color iris: colors.iris
    readonly property color soft: colors.soft
    readonly property var metrics: tokens.density[density] || tokens.density.comfortable
    readonly property var type: tokens.typography.roles
    readonly property int panelRadius: radius(tokens.radius.xl, "panel")
    readonly property int controlRadius: radius(tokens.radius.md, "control")
    readonly property int microRadius: radius(tokens.radius.sm, "micro")
    readonly property int fast: reducedMotion ? 0 : tokens.motion.fast
    readonly property int slow: reducedMotion ? 0 : tokens.motion.slow
    readonly property int enter: reducedMotion ? 0 : tokens.motion.dynamic.enter
    readonly property int exit: reducedMotion ? 0 : tokens.motion.dynamic.exit
    readonly property int press: reducedMotion ? 0 : tokens.motion.press.duration

    readonly property color scrim: alpha("#121c2c", tokens.transparencyLevels.levels.mica.dialogBackdropOpacity)

    function statusInk(status: string): color {
        return ["success", "warning", "danger"].includes(status) ? colors[status] : primary
    }

    function statusFill(status: string): color {
        return ["success", "warning", "danger"].includes(status) ? colors[status + "Soft"] : soft
    }

    function radius(normal: real, role: string): real {
        if (radiusMode === "none") return 0
        if (radiusMode === "subtle") return tokens.radiusModes.subtle[role]
        return normal
    }

    function material(name: string): var {
        const table = tokens.surfaceModes
        return table.modes[reducedTransparency ? "solid"
            : table.values.includes(name) ? name : table.default]
    }

    function alpha(c: color, opacity: real): color {
        return Qt.rgba(c.r, c.g, c.b, opacity)
    }
}
