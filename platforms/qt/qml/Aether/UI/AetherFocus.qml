// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick

// Keyboard focus follows the lower-left corner, even at zero radius.
Canvas {
    id: mark
    property color ink: AetherTheme.primary
    property int radius: AetherTheme.controlRadius
    anchors.fill: parent
    z: 5
    onInkChanged: requestPaint()
    onRadiusChanged: requestPaint()
    onVisibleChanged: if (visible) requestPaint()
    onPaint: {
        const p = getContext("2d")
        p.reset()
        const r = Math.max(0, Math.min(radius - 1, width / 2 - 2, height / 2 - 2))
        const glow = p.createRadialGradient(0, height, 0, 0, height, Math.max(width, height) / 2)
        glow.addColorStop(0, ink.toString())
        glow.addColorStop(1, AetherTheme.alpha(ink, 0).toString())
        p.strokeStyle = glow
        p.lineWidth = 2
        p.lineCap = "round"
        p.beginPath()
        p.moveTo(1, height / 2)
        p.lineTo(1, height - 1 - r)
        p.quadraticCurveTo(1, height - 1, 1 + r, height - 1)
        p.lineTo(width / 2, height - 1)
        p.stroke()
    }
}
