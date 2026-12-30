// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts
import QtQuick.Dialogs

RowLayout {
    id: picker
    property color value: AetherTheme.primary
    signal edited(color colorValue)
    readonly property string hex: value.toString().toUpperCase()
    spacing: 10
    function apply(next: color): void {
        field.invalid = false
        if (next !== value) {
            value = next
            edited(value)
        }
        field.text = hex
    }
    onHexChanged: if (!field.activeFocus) field.text = hex
    AetherButton {
        id: swatch
        objectName: "colorSwatch"
        Accessible.name: qsTr("选择颜色 %1").arg(picker.hex)
        background: Rectangle {
            radius: AetherTheme.controlRadius
            color: picker.value
            border.width: swatch.visualFocus ? 2 : 0
            border.color: AetherTheme.ink
        }
        onClicked: {
            dialog.selectedColor = picker.value
            dialog.open()
        }
    }
    AetherTextField {
        id: field
        objectName: "hexField"
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        implicitWidth: 126
        text: picker.hex
        maximumLength: 7
        Accessible.name: qsTr("十六进制颜色值")
        onTextEdited: invalid = false
        onEditingFinished: {
            let raw = text.trim().replace(/^#/, "")
            if (!/^(?:[a-f0-9]{3}|[a-f0-9]{6})$/i.test(raw)) {
                invalid = true
                return
            }
            if (raw.length === 3) raw = raw.replace(/./g, "$&$&")
            picker.apply("#" + raw)
        }
        Keys.onEscapePressed: picker.apply(picker.value)
    }
    ColorDialog {
        id: dialog
        title: qsTr("选择颜色")
        onAccepted: picker.apply(selectedColor)
    }
}
