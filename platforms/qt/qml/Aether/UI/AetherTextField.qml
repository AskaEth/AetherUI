// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Templates as T

T.TextField {
    id: field
    property bool invalid: false
    implicitWidth: 230
    implicitHeight: Math.max(AetherTheme.metrics.controlHeight, contentHeight + 16)
    leftPadding: 14
    rightPadding: 14
    topPadding: 8
    bottomPadding: 8
    font.pixelSize: AetherTheme.type.control.size
    color: AetherTheme.ink
    selectionColor: AetherTheme.primary
    selectedTextColor: AetherTheme.primaryInk
    placeholderTextColor: AetherTheme.muted
    verticalAlignment: TextInput.AlignVCenter
    opacity: enabled ? 1 : .46
    selectByMouse: true
    background: Rectangle {
        radius: AetherTheme.controlRadius
        color: field.invalid ? AetherTheme.colors.dangerSoft
            : field.activeFocus ? AetherTheme.paper : AetherTheme.soft
        AetherFocus {
            visible: field.activeFocus || field.invalid
            ink: field.invalid ? AetherTheme.colors.danger : AetherTheme.primary
        }
    }
    Text {
        x: field.leftPadding
        width: Math.max(0, field.width - field.leftPadding - field.rightPadding)
        anchors.verticalCenter: parent.verticalCenter
        visible: !field.length && !field.preeditText && !field.inputMethodComposing
        text: field.placeholderText
        textFormat: Text.PlainText
        elide: Text.ElideRight
        color: field.placeholderTextColor
        font: field.font
        Accessible.ignored: true
    }
}
