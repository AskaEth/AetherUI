// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Templates as T

T.Slider {
    id: slider
    implicitWidth: horizontal ? 220 : AetherTheme.metrics.controlHeight
    implicitHeight: horizontal ? AetherTheme.metrics.controlHeight : 160
    padding: 6
    focusPolicy: Qt.StrongFocus
    hoverEnabled: true
    opacity: enabled ? 1 : .46
    background: Rectangle {
        x: slider.horizontal ? slider.leftPadding : (slider.width - width) / 2
        y: slider.horizontal ? (slider.height - height) / 2 : slider.topPadding
        width: slider.horizontal ? slider.availableWidth : 8
        height: slider.horizontal ? 8 : slider.availableHeight
        color: AetherTheme.colors.border
        radius: AetherTheme.radius(4, "micro")
        Rectangle {
            x: slider.horizontal && slider.mirrored ? parent.width - width : 0
            y: slider.horizontal ? 0 : parent.height - height
            width: slider.horizontal ? slider.position * parent.width : parent.width
            height: slider.horizontal ? parent.height : slider.position * parent.height
            color: AetherTheme.primary
            radius: parent.radius
        }
    }
    handle: Rectangle {
        x: slider.horizontal ? slider.leftPadding + slider.visualPosition * (slider.availableWidth - width)
                             : (slider.width - width) / 2
        y: slider.horizontal ? (slider.height - height) / 2
                             : slider.topPadding + slider.visualPosition * (slider.availableHeight - height)
        implicitWidth: slider.horizontal ? 18 : 24
        implicitHeight: slider.horizontal ? 24 : 18
        color: slider.pressed ? AetherTheme.accent : AetherTheme.primary
        radius: AetherTheme.microRadius
        AetherFocus {
            visible: slider.visualFocus
            radius: parent.radius
            ink: AetherTheme.primaryInk
        }
    }
}
