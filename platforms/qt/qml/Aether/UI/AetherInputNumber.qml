// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Controls.Basic as Basic

Basic.SpinBox {
    id: spin
    editable: true
    implicitWidth: 148
    implicitHeight: AetherTheme.metrics.controlHeight
    focusPolicy: Qt.StrongFocus
    hoverEnabled: true
    font.pixelSize: AetherTheme.type.control.size
    opacity: enabled ? 1 : .46

    component Step: Rectangle {
        required property bool increment
        required property bool pressed
        required property bool hovered
        implicitWidth: Math.min(spin.height, spin.width / 3)
        height: spin.height
        x: increment !== spin.mirrored ? spin.width - width : 0
        radius: AetherTheme.controlRadius
        color: AetherTheme.alpha(AetherTheme.primary, pressed ? .18 : hovered ? .11 : .04)
        opacity: enabled ? 1 : .4
        AetherIcon {
            anchors.centerIn: parent
            ink: AetherTheme.primary
            path: parent.increment ? "M5 12H19M12 5V19" : "M5 12H19"
        }
    }
    up.indicator: Step {
        increment: true
        pressed: spin.up.pressed
        hovered: spin.up.hovered
    }
    down.indicator: Step {
        increment: false
        pressed: spin.down.pressed
        hovered: spin.down.hovered
    }
    contentItem: TextInput {
        text: spin.displayText
        color: AetherTheme.ink
        selectionColor: AetherTheme.primary
        selectedTextColor: AetherTheme.primaryInk
        horizontalAlignment: Text.AlignHCenter
        verticalAlignment: Text.AlignVCenter
        font: spin.font
        readOnly: !spin.editable
        validator: spin.validator
        inputMethodHints: spin.inputMethodHints
        clip: true
        selectByMouse: true
    }
    background: Rectangle {
        color: spin.activeFocus ? AetherTheme.paper : AetherTheme.soft
        radius: AetherTheme.controlRadius
        AetherFocus { visible: spin.activeFocus }
    }
}
