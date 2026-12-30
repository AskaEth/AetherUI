// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts
import QtQuick.Templates as T

AetherCard {
    id: bar
    default property alias tools: row.data
    property int orientation: Qt.Horizontal
    padding: 6
    Accessible.role: Accessible.ToolBar
    contentItem: GridLayout {
        id: row
        columns: bar.orientation === Qt.Horizontal ? -1 : 1
        columnSpacing: 6
        rowSpacing: 6
    }
    Keys.onPressed: event => {
        const vertical = orientation === Qt.Vertical
        const buttons = Array.from(row.children).filter(item => item instanceof T.AbstractButton && item.enabled && item.visible)
        const current = buttons.findIndex(item => item.activeFocus)
        if (current < 0) return
        let next
        if (event.key === Qt.Key_Home) next = 0
        else if (event.key === Qt.Key_End) next = buttons.length - 1
        else if (event.key === (vertical ? Qt.Key_Down : Qt.Key_Right)) next = (current + 1) % buttons.length
        else if (event.key === (vertical ? Qt.Key_Up : Qt.Key_Left)) next = (current + buttons.length - 1) % buttons.length
        else return
        buttons[next].forceActiveFocus(Qt.TabFocusReason)
        event.accepted = true
    }
}
