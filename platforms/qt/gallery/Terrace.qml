// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import Aether.UI

// The same isometric plates serve as a live background in the material preview.
Canvas {
    id: scene
    property color blue: AetherTheme.mist
    property color rose: AetherTheme.peach
    property color lilac: AetherTheme.iris
    property bool night: AetherTheme.dark
    property real light: pointer.hovered && !AetherTheme.reducedMotion ? pointer.point.position.x / width : .42
    onBlueChanged: requestPaint()
    onRoseChanged: requestPaint()
    onLilacChanged: requestPaint()
    onNightChanged: requestPaint()
    onLightChanged: requestPaint()
    onWidthChanged: requestPaint()
    onHeightChanged: requestPaint()
    Accessible.ignored: true
    HoverHandler { id: pointer }
    onPaint: {
        if (width < 1 || height < 1) return
        const p = getContext("2d")
        p.reset()
        p.translate(width / 2, height / 2)
        const zoom = Math.min(width / 470, height / 218)
        p.scale(zoom, zoom)
        function face(points, gradient) {
            p.beginPath()
            p.moveTo(points[0], points[1])
            for (let i = 2; i < points.length; i += 2)
                p.lineTo(points[i], points[i + 1])
            p.closePath()
            p.fillStyle = gradient
            p.fill()
        }
        function pane(cx, cy, w, depth, tint, edge) {
            p.save()
            p.translate(cx, cy)
            const h = w * .405
            const top = [0, -h, w, 0, 0, h, -w, 0]
            const left = p.createLinearGradient(-w, 0, 0, h)
            left.addColorStop(0, AetherTheme.alpha(tint, .94).toString())
            left.addColorStop(.6, AetherTheme.alpha(edge, .5).toString())
            left.addColorStop(1, AetherTheme.alpha(edge, .84).toString())
            const right = p.createLinearGradient(0, h, w, 0)
            right.addColorStop(0, AetherTheme.alpha(edge, .88).toString())
            right.addColorStop(.65, AetherTheme.alpha(tint, .74).toString())
            right.addColorStop(1, AetherTheme.alpha(edge, .44).toString())
            face([-w, 0, 0, h, 0, h+depth, -w, depth], left)
            face([0, h, w, 0, w, depth, 0, h+depth], right)
            const glass = p.createLinearGradient(-w, -h, w, h)
            glass.addColorStop(0, AetherTheme.alpha(tint, .78).toString())
            glass.addColorStop(.35, AetherTheme.alpha(edge, .3).toString())
            glass.addColorStop(.93, AetherTheme.alpha(tint, .84).toString())
            face(top, glass)
            const shine = p.createLinearGradient(-w, 0, w, 0)
            const mid = Math.max(.12, Math.min(.88, scene.light - cx / 600))
            shine.addColorStop(mid-.12, "transparent")
            shine.addColorStop(mid, scene.night ? "#40f7fcff" : "#90ffffff")
            shine.addColorStop(mid+.12, "transparent")
            face(top, shine)
            p.strokeStyle = scene.night ? "#55ffffff" : "#e0ffffff"
            p.lineWidth = 1.5
            p.stroke()
            p.restore()
        }
        pane(-145, -20, 76, 17, rose, "#cb92c9")
        pane(130, -43, 90, 15, blue, "#72afdf")
        pane(127, 19, 105, 16, lilac, "#939be8")
        pane(-92, 37, 106, 19, blue, "#59adcf")
        pane(12, 37, 130, 16, rose, "#e693bd")
        pane(12, -11, 130, 17, lilac, "#968be4")
        pane(12, -56, 130, 18, blue, "#65b6e6")
    }
}
