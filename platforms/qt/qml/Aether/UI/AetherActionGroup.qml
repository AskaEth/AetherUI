// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts

Item {
    id: group
    default property alias actions: row.data
    property int orientation: Qt.Horizontal
    property int alignment: Qt.AlignRight
    property int spacing: 10
    readonly property bool populated: row.children.length > 0
    readonly property bool stacked: orientation === Qt.Vertical || width < naturalWidth
    readonly property real naturalWidth: {
        const items = Array.from(row.children).filter(item => item.visible)
        return items.reduce((sum, item) => sum + item.implicitWidth, 0) + Math.max(0, items.length - 1) * spacing
    }
    implicitWidth: orientation === Qt.Vertical ? row.implicitWidth : naturalWidth
    implicitHeight: row.implicitHeight
    Layout.fillWidth: true
    Layout.minimumWidth: 0
    Accessible.role: Accessible.Grouping
    GridLayout {
        id: row
        width: Math.min(group.width, implicitWidth)
        x: group.alignment === Qt.AlignRight ? group.width - width
           : group.alignment === Qt.AlignHCenter ? (group.width - width) / 2 : 0
        columns: group.stacked ? 1 : -1
        rowSpacing: group.spacing
        columnSpacing: group.spacing
    }
}
