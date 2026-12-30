// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Controls.Basic as Basic

TreeView {
    id: tree
    signal activated(int row)
    clip: true
    implicitHeight: 240
    implicitWidth: 260
    activeFocusOnTab: true
    selectionModel: ItemSelectionModel {}
    selectionBehavior: TableView.SelectRows
    editTriggers: TableView.NoEditTriggers
    boundsBehavior: Flickable.StopAtBounds
    columnWidthProvider: column => Math.max(1, tree.width - 12)
    onWidthChanged: forceLayout()
    Basic.ScrollBar.vertical: AetherScrollBar {}
    Keys.onPressed: event => {
        const row = currentRow
        if (row < 0) return
        if (event.key === Qt.Key_Right && !isExpanded(row)) expand(row)
        else if (event.key === Qt.Key_Left && isExpanded(row)) collapse(row)
        else if ([Qt.Key_Return, Qt.Key_Enter, Qt.Key_Space].includes(event.key)) {
            toggleExpanded(row)
            activated(row)
        } else return
        event.accepted = true
    }
    delegate: Basic.TreeViewDelegate {
        id: entry
        implicitHeight: AetherTheme.metrics.controlHeight
        indentation: 18
        leftMargin: 6
        palette.windowText: AetherTheme.primary
        onClicked: tree.activated(row)
        indicator: Item {
            implicitWidth: 20
            implicitHeight: entry.height
            x: entry.mirrored ? entry.width - entry.leftMargin - entry.depth * entry.indentation - width
                              : entry.leftMargin + entry.depth * entry.indentation
            AetherIcon {
                anchors.centerIn: parent
                path: "M8 5L15 12L8 19"
                ink: AetherTheme.primary
                rotation: entry.expanded ? 90 : entry.mirrored ? 180 : 0
                Behavior on rotation { NumberAnimation { duration: AetherTheme.fast; easing.type: Easing.OutCubic } }
            }
        }
        contentItem: Text {
            text: entry.model.display
            textFormat: Text.PlainText
            elide: Text.ElideRight
            verticalAlignment: Text.AlignVCenter
            color: entry.highlighted ? AetherTheme.primary : AetherTheme.ink
            font.pixelSize: AetherTheme.type.control.size
            font.bold: entry.highlighted
        }
        background: Rectangle {
            radius: AetherTheme.controlRadius
            color: AetherTheme.alpha(AetherTheme.primary, entry.highlighted ? .13 : entry.hovered ? .07 : 0)
            AetherFocus { visible: entry.current && tree.activeFocus }
        }
    }
}
