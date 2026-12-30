// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Controls.Basic as Basic
import QtQuick.Templates as T

Basic.SplitView {
    id: split
    readonly property bool horizontal: orientation === Qt.Horizontal
    handle: Item {
        id: grip
        objectName: "splitHandle"
        implicitWidth: split.horizontal ? 18 : split.width
        implicitHeight: split.horizontal ? split.height : 18
        readonly property bool engaged: T.SplitHandle.hovered || T.SplitHandle.pressed || activeFocus
        activeFocusOnTab: split.count === 2
        Accessible.role: Accessible.Separator
        Accessible.name: qsTr("调整分栏")
        Rectangle {
            anchors.centerIn: parent
            width: split.horizontal ? 4 : Math.min(grip.width * .45, 46)
            height: split.horizontal ? Math.min(grip.height * .45, 46) : 4
            radius: AetherTheme.radius(2, "micro")
            color: AetherTheme.alpha(AetherTheme.primary, grip.engaged ? 1 : .32)
        }
        Keys.onPressed: event => {
            if (split.count !== 2) return
            const first = split.itemAt(0)
            const delta = event.modifiers & Qt.ShiftModifier ? 40 : 8
            if (split.horizontal && [Qt.Key_Left, Qt.Key_Right].includes(event.key))
                first.T.SplitView.preferredWidth = first.width + (event.key === Qt.Key_Right ? delta : -delta)
            else if (!split.horizontal && [Qt.Key_Up, Qt.Key_Down].includes(event.key))
                first.T.SplitView.preferredHeight = first.height + (event.key === Qt.Key_Down ? delta : -delta)
            else return
            event.accepted = true
        }
    }
}
