// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick

AetherTextField {
    id: field
    property string original
    signal recorded(string value)
    placeholderText: qsTr("按下快捷键…")
    readOnly: true
    horizontalAlignment: TextInput.AlignHCenter
    activeFocusOnTab: true
    onActiveFocusChanged: if (activeFocus) original = text
    Keys.onShortcutOverride: event => {
        event.accepted = event.key !== Qt.Key_Tab && event.key !== Qt.Key_Backtab
    }
    Keys.onPressed: event => {
        if (event.key === Qt.Key_Tab || event.key === Qt.Key_Backtab) return
        event.accepted = true
        if (event.isAutoRepeat) return
        let value = AetherPlatform.keySequence(event.key, event.modifiers)
        if (event.key === Qt.Key_Escape) value = original
        else if (event.key === Qt.Key_Backspace || event.key === Qt.Key_Delete) value = ""
        else if (!value) return
        if (value !== text) {
            text = value
            recorded(value)
        }
    }
}
