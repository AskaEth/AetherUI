// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Templates as T

T.Button {
    id: control
    enum Variant { Neutral, Primary, Danger, Quiet }
    property int variant: AetherButton.Neutral
    property string glyph: ""
    readonly property bool filled: variant === AetherButton.Primary || variant === AetherButton.Danger
    readonly property color foreground: variant === AetherButton.Danger ? AetherTheme.colors.onDanger
        : variant === AetherButton.Primary ? AetherTheme.primaryInk : AetherTheme.ink
    implicitWidth: Math.max(implicitHeight, implicitContentWidth + 2 * padding)
    implicitHeight: Math.max(AetherTheme.metrics.controlHeight, implicitContentHeight + 12)
    padding: text ? 16 : 8
    verticalPadding: 6
    font.pixelSize: AetherTheme.type.control.size
    font.weight: Font.DemiBold
    focusPolicy: Qt.StrongFocus
    hoverEnabled: true
    opacity: enabled ? 1 : .46
    scale: down && !AetherTheme.reducedMotion ? AetherTheme.tokens.motion.press.scale : 1
    Behavior on scale { NumberAnimation { duration: control.down ? AetherTheme.press : AetherTheme.fast; easing.type: Easing.OutCubic } }
    background: Rectangle {
        radius: AetherTheme.controlRadius
        color: control.variant === AetherButton.Primary ? AetherTheme.primary
             : control.variant === AetherButton.Danger ? AetherTheme.colors.danger
             : control.variant === AetherButton.Quiet ? "transparent" : AetherTheme.soft
        Rectangle {
            anchors.fill: parent
            radius: parent.radius
            color: control.filled ? control.foreground : AetherTheme.primary
            opacity: control.down ? .19 : control.hovered || control.checked ? .1 : 0
            Behavior on opacity { NumberAnimation { duration: AetherTheme.fast } }
        }
        AetherFocus {
            visible: control.visualFocus
            ink: control.filled ? AetherTheme.alpha(control.foreground, .65) : AetherTheme.primary
        }
    }
    contentItem: Item {
        implicitWidth: label.implicitWidth + (control.glyph ? (control.text ? 28 : 20) : 0)
        implicitHeight: row.implicitHeight
        Row {
            id: row
            anchors.centerIn: parent
            spacing: 8
            AetherIcon {
                anchors.verticalCenter: parent.verticalCenter
                visible: control.glyph !== ""
                path: control.glyph
                ink: control.foreground
            }
            Text {
                id: label
                anchors.verticalCenter: parent.verticalCenter
                visible: text !== ""
                font: control.font
                text: control.text
                textFormat: Text.PlainText
                color: control.foreground
                width: Math.max(0, Math.min(implicitWidth, control.availableWidth - (control.glyph ? 28 : 0)))
                elide: Text.ElideRight
            }
        }
    }
}
