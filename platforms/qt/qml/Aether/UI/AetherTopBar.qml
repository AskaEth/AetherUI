// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts

AetherCard {
    id: bar
    property string title
    property list<string> labels
    property alias currentIndex: tabs.currentIndex
    property bool footer: false
    default property alias actions: tools.actions
    signal activated(int index)
    readonly property bool stacked: availableWidth < heading.implicitWidth + tabs.implicitWidth + tools.naturalWidth + 36
    padding: 12
    Accessible.role: Accessible.ToolBar
    Accessible.name: title
    contentItem: GridLayout {
        columns: 3
        columnSpacing: 12
        rowSpacing: 10
        Text {
            id: heading
            Layout.row: 0
            Layout.column: 0
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            text: bar.title
            textFormat: Text.PlainText
            elide: Text.ElideRight
            color: bar.footer ? AetherTheme.muted : AetherTheme.ink
            font.pixelSize: bar.footer ? AetherTheme.type.control.size : 18
            font.bold: !bar.footer
        }
        AetherTabs {
            id: tabs
            objectName: bar.objectName + "-nav"
            Layout.row: bar.stacked ? 1 : 0
            Layout.column: bar.stacked ? 0 : 1
            Layout.columnSpan: bar.stacked ? 3 : 1
            Layout.fillWidth: bar.stacked
            Layout.minimumWidth: 0
            visible: bar.labels.length > 0
            labels: bar.labels
            Accessible.name: bar.title
            onCurrentIndexChanged: if (currentIndex >= 0) bar.activated(currentIndex)
        }
        AetherActionGroup {
            id: tools
            Layout.row: 0
            Layout.column: 2
            Layout.fillWidth: false
            Layout.maximumWidth: Math.max(0, bar.availableWidth - 60)
            visible: populated
        }
    }
}
