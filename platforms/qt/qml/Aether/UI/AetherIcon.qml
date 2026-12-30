// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Shapes

// Accept any stroked path on a 24 × 24 grid.
Item {
    id: icon
    property string path
    property color ink: AetherTheme.ink
    implicitWidth: 20
    implicitHeight: 20
    Accessible.ignored: true
    // The software Shape renderer can paint past a scrolling ancestor's clip.
    layer.enabled: GraphicsInfo.api === GraphicsInfo.Software && path.length > 0
    Shape {
        width: 24
        height: 24
        anchors.centerIn: parent
        scale: Math.min(icon.width, icon.height) / 24
        ShapePath {
            strokeWidth: 1.8
            strokeColor: icon.ink
            fillColor: "transparent"
            capStyle: ShapePath.RoundCap
            joinStyle: ShapePath.RoundJoin
            PathSvg { path: icon.path }
        }
    }
}
