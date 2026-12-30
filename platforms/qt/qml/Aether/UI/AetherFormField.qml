// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts

GridLayout {
    id: field
    required property string label
    property string hint
    property string error
    property bool mandatory: false
    property int orientation: Qt.Vertical
    property int labelWidth: 116
    readonly property bool stacked: orientation === Qt.Vertical || width < labelWidth + columnSpacing + 200
    default property alias controls: slot.data
    columns: stacked ? 1 : 2
    columnSpacing: 16
    rowSpacing: 7
    Layout.fillWidth: true
    Layout.minimumWidth: 0
    Text {
        Layout.fillWidth: field.stacked
        Layout.minimumWidth: 0
        Layout.preferredWidth: field.stacked ? -1 : field.labelWidth
        Layout.alignment: Qt.AlignTop
        Layout.topMargin: field.stacked ? 0 : Math.max(0, (AetherTheme.metrics.controlHeight - implicitHeight) / 2)
        text: field.label + (field.mandatory ? " *" : "")
        textFormat: Text.PlainText
        wrapMode: Text.Wrap
        font.pixelSize: AetherTheme.type.control.size
        color: field.error ? AetherTheme.colors.danger : AetherTheme.ink
    }
    ColumnLayout {
        id: slot
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        spacing: 6
    }
    Text {
        Layout.column: field.stacked ? 0 : 1
        Layout.row: field.stacked ? 2 : 1
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        visible: !!text
        text: field.error || field.hint
        textFormat: Text.PlainText
        wrapMode: Text.Wrap
        font.pixelSize: AetherTheme.type.caption.size
        color: field.error ? AetherTheme.colors.danger : AetherTheme.muted
        Accessible.role: field.error ? Accessible.AlertMessage : Accessible.StaticText
    }
}
