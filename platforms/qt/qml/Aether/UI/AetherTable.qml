// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Controls.Basic as Basic

// Column widths are minimums. Spare space is shared, narrow views scroll horizontally.
AetherCard {
    id: table
    required property var columns
    required property var model
    property alias currentIndex: rows.currentIndex
    property alias count: rows.count
    property string sortKey
    property bool descending: false
    property bool sortable: true
    signal activated(int index)
    signal sortRequested(string key, bool descending)
    readonly property real minimum: columns.reduce((sum, col) => sum + (col.width ?? 112), 0)
    readonly property real extra: Math.max(0, availableWidth - minimum) / Math.max(1, columns.length)
    padding: 0
    implicitHeight: 260
    implicitWidth: minimum
    Accessible.role: Accessible.Table
    contentItem: Flickable {
        id: viewport
        clip: true
        boundsBehavior: Flickable.StopAtBounds
        contentWidth: Math.max(width, table.minimum)
        contentHeight: height
        Basic.ScrollBar.horizontal: AetherScrollBar {}
        Row {
            id: header
            Repeater {
                model: table.columns
                AetherButton {
                    required property var modelData
                    objectName: "sort-" + modelData.key
                    width: (modelData.width ?? 112) + table.extra
                    padding: 8
                    text: modelData.title
                    glyph: table.sortKey !== modelData.key ? "" : table.descending ? "M7 10L12 15L17 10" : "M7 14L12 9L17 14"
                    variant: AetherButton.Quiet
                    enabled: table.sortable
                    opacity: 1
                    Accessible.role: Accessible.ColumnHeader
                    onActiveFocusChanged: {
                        if (!activeFocus) return
                        if (x < viewport.contentX) viewport.contentX = x
                        else if (x + width > viewport.contentX + viewport.width)
                            viewport.contentX = x + width - viewport.width
                    }
                    onClicked: {
                        table.descending = table.sortKey === modelData.key && !table.descending
                        table.sortKey = modelData.key
                        table.sortRequested(table.sortKey, table.descending)
                    }
                }
            }
        }
        AetherList {
            id: rows
            y: header.height + 4
            width: viewport.contentWidth
            height: Math.max(0, viewport.height - y - (viewport.contentWidth > viewport.width ? 12 : 0))
            model: table.model
            onModelChanged: if (visible && !AetherTheme.reducedMotion) refresh.restart()
            NumberAnimation {
                id: refresh
                target: rows
                property: "opacity"
                from: .5
                to: 1
                duration: AetherTheme.fast
            }
            Connections {
                target: AetherTheme
                function onReducedMotionChanged() {
                    if (AetherTheme.reducedMotion && refresh.running) refresh.complete()
                }
            }
            onActivated: index => table.activated(index)
            delegate: AetherListItem {
                id: record
                required property int index
                required property var modelData
                implicitHeight: AetherTheme.metrics.controlHeight
                padding: 0
                horizontalPadding: 0
                width: rows.width
                highlighted: ListView.isCurrentItem
                Accessible.name: table.columns.map(column => String(modelData[column.key] ?? "")).join(" ")
                onClicked: {
                    rows.forceActiveFocus(Qt.MouseFocusReason)
                    rows.currentIndex = index
                    rows.activated(index)
                }
                contentItem: Row {
                    Repeater {
                        model: table.columns
                        Text {
                            required property var modelData
                            width: (modelData.width ?? 112) + table.extra
                            height: AetherTheme.metrics.controlHeight
                            leftPadding: 10
                            rightPadding: 10
                            horizontalAlignment: Text.AlignHCenter
                            verticalAlignment: Text.AlignVCenter
                            text: String(record.modelData[modelData.key] ?? "")
                            textFormat: Text.PlainText
                            elide: Text.ElideRight
                            font.pixelSize: AetherTheme.type.control.size
                            color: record.highlighted ? AetherTheme.primary : AetherTheme.ink
                        }
                    }
                }
            }
        }
    }
}
