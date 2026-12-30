// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Controls.Basic as Basic

Basic.TextArea {
    id: field
    property bool invalid: false
    implicitWidth: 280
    implicitHeight: Math.max(96, contentHeight + topPadding + bottomPadding)
    padding: 12
    leftPadding: 14
    rightPadding: 14
    font.pixelSize: AetherTheme.type.control.size
    wrapMode: TextEdit.Wrap
    textFormat: TextEdit.PlainText
    color: AetherTheme.ink
    selectionColor: AetherTheme.primary
    selectedTextColor: AetherTheme.primaryInk
    placeholderTextColor: AetherTheme.muted
    opacity: enabled ? 1 : .46
    selectByMouse: true
    background: Rectangle {
        color: field.invalid ? AetherTheme.colors.dangerSoft
            : field.activeFocus ? AetherTheme.paper : AetherTheme.soft
        radius: AetherTheme.controlRadius
        AetherFocus {
            visible: field.activeFocus || field.invalid
            ink: field.invalid ? AetherTheme.colors.danger : AetherTheme.primary
        }
    }
}
