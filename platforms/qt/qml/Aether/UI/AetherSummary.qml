// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts

AetherContentPanel {
    id: summary
    required property var items
    property int minimumColumnWidth: 158
    property int maximumColumns: 4
    readonly property int columns: Math.max(1, Math.min(items.length, maximumColumns,
        Math.floor((availableWidth + 12) / (Math.max(1, minimumColumnWidth) + 12))))
    GridLayout {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        columns: summary.columns
        columnSpacing: 12
        rowSpacing: 14
        Repeater {
            model: summary.items
            ColumnLayout {
                required property var modelData
                id: field
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                Layout.preferredWidth: 1
                spacing: 5
                Text {
                    Layout.fillWidth: true
                    Layout.minimumWidth: 0
                    text: field.modelData.key
                    textFormat: Text.PlainText
                    wrapMode: Text.Wrap
                    color: AetherTheme.muted
                }
                Text {
                    Layout.fillWidth: true
                    Layout.minimumWidth: 0
                    text: String(field.modelData.value ?? "—")
                    textFormat: Text.PlainText
                    wrapMode: Text.Wrap
                    color: field.modelData.tone ? AetherTheme.statusInk(field.modelData.tone) : AetherTheme.ink
                    font.pixelSize: 16
                    font.bold: true
                }
            }
        }
    }
}
