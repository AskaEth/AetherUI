// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Effects

Item {
    id: root
    property int radius: AetherTheme.panelRadius
    property string surface: AetherTheme.surface
    property color tint: AetherTheme.mist
    property bool raised: true
    // A sibling scene, never an ancestor of this surface. Coordinates are
    // explicit so a scrolling consumer can bind them without a frame timer.
    property Item backdrop: null
    property rect sampleRect: Qt.rect(0, 0, width, height)
    readonly property var material: AetherTheme.material(surface)
    readonly property bool accelerated: GraphicsInfo.api !== GraphicsInfo.Software
        && GraphicsInfo.api !== GraphicsInfo.Unknown
    readonly property bool blurred: backdrop !== null && material.blur > 0 && accelerated
    readonly property bool opaque: material.blur === 0 || (backdrop !== null && !accelerated)
    readonly property var shadow: AetherTheme.tokens.shadowDirectional[AetherTheme.tone]

    // A small set of low-alpha contours also works on Qt's raster backend.
    Repeater {
        model: root.raised ? 6 : 0
        Rectangle {
            required property int index
            readonly property real spread: index * root.shadow.blur / 10
            x: root.shadow.x - spread
            y: root.shadow.y - spread
            width: root.width + 2 * spread
            height: root.height + 2 * spread
            radius: root.radius + spread
            color: AetherTheme.alpha(root.shadow.color, root.shadow.opacity * (6 - index) / 68)
        }
    }

    Loader {
        anchors.fill: parent
        active: root.blurred
        sourceComponent: Component {
            Item {
                ShaderEffectSource {
                    id: sample
                    anchors.fill: parent
                    sourceItem: root.backdrop
                    sourceRect: root.sampleRect
                    visible: false
                }
                Rectangle {
                    id: mask
                    anchors.fill: parent
                    radius: root.radius
                    layer.enabled: true
                    visible: false
                }
                MultiEffect {
                    anchors.fill: parent
                    source: sample
                    autoPaddingEnabled: false
                    blurEnabled: true
                    blurMax: 32
                    blur: Math.min(1, root.material.blur / blurMax)
                    maskEnabled: true
                    maskSource: mask
                }
            }
        }
    }
    Rectangle {
        anchors.fill: parent
        radius: root.radius
        color: AetherTheme.alpha(AetherTheme.paper, root.opaque ? 1 : root.material.opacity[AetherTheme.tone])
    }
    Rectangle {
        anchors.fill: parent
        radius: root.radius
        gradient: Gradient {
            GradientStop { position: 0; color: AetherTheme.alpha(root.tint, AetherTheme.tokens.ambient.tintOpacity.start) }
            GradientStop { position: .5; color: AetherTheme.alpha(root.tint, AetherTheme.tokens.ambient.tintOpacity.middle) }
            GradientStop { position: 1; color: AetherTheme.alpha(AetherTheme.peach, AetherTheme.tokens.ambient.tintOpacity.end) }
        }
    }
}
