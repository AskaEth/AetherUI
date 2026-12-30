// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Controls.Basic as Basic

ListView {
    id: list
    signal activated(int index)
    implicitWidth: 300
    implicitHeight: Math.min(280, contentHeight)
    clip: true
    spacing: 3
    activeFocusOnTab: true
    boundsBehavior: Flickable.StopAtBounds
    keyNavigationEnabled: true
    highlightMoveDuration: AetherTheme.fast
    reuseItems: true
    Accessible.role: Accessible.List
    Basic.ScrollBar.vertical: AetherScrollBar {}
    Keys.onPressed: event => {
        if (event.key === Qt.Key_Home) currentIndex = 0
        else if (event.key === Qt.Key_End) currentIndex = count - 1
        else if ([Qt.Key_Return, Qt.Key_Enter, Qt.Key_Space].includes(event.key)) {
            if (currentItem && currentItem.enabled) activated(currentIndex)
        } else return
        event.accepted = true
    }
    delegate: AetherListItem {
        required property int index
        required property var modelData
        width: Math.max(0, list.width - (list.contentHeight > list.height ? 12 : 0))
        text: typeof modelData === "string" ? modelData : modelData.text
        description: modelData.description ?? ""
        meta: modelData.meta ?? ""
        glyph: modelData.glyph ?? ""
        enabled: modelData.enabled !== false
        highlighted: ListView.isCurrentItem
        onClicked: {
            list.forceActiveFocus(Qt.MouseFocusReason)
            list.currentIndex = index
            list.activated(index)
        }
    }
}
