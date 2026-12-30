// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Templates as T

T.Switch {
    id: control
    implicitWidth: implicitContentWidth + leftPadding + rightPadding
    implicitHeight: Math.max(AetherTheme.metrics.controlHeight, implicitContentHeight + 8)
    leftPadding: mirrored && text ? 0 : text ? 54 : 44
    rightPadding: mirrored && text ? 54 : 0
    font.pixelSize: AetherTheme.type.control.size
    focusPolicy: Qt.StrongFocus
    hoverEnabled: true
    opacity: enabled ? 1 : .46
    indicator: Rectangle {
        width: 44
        height: 26
        x: control.mirrored && control.text ? control.width - width : 0
        anchors.verticalCenter: parent.verticalCenter
        radius: AetherTheme.microRadius
        color: control.checked ? AetherTheme.primary : AetherTheme.colors.line
        Behavior on color { ColorAnimation { duration: AetherTheme.fast } }
        Rectangle {
            x: 4 + control.visualPosition * (parent.width - width - 8)
            y: 4
            width: control.down ? 21 : 18
            height: 18
            radius: AetherTheme.radius(5, "micro")
            color: control.checked ? AetherTheme.primaryInk : AetherTheme.paper
            Behavior on x {
                enabled: !control.down
                NumberAnimation { duration: AetherTheme.fast; easing.type: Easing.OutCubic }
            }
        }
        AetherFocus {
            visible: control.visualFocus
            radius: parent.radius
            ink: control.checked ? AetherTheme.primaryInk : AetherTheme.paper
        }
    }
    contentItem: Text {
        text: control.text
        textFormat: Text.PlainText
        font: control.font
        elide: Text.ElideRight
        verticalAlignment: Text.AlignVCenter
        color: AetherTheme.ink
    }
}
