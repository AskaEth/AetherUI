// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick

AetherMenu {
    id: menu
    property TapHandler rightClick: TapHandler {
        parent: menu.parent
        acceptedButtons: Qt.RightButton
        onTapped: point => menu.popup(point.position)
    }
    property Shortcut keyboard: Shortcut {
        sequence: "Shift+F10"
        enabled: !!menu.parent && menu.parent.activeFocus && !menu.visible
        onActivated: menu.popup(Qt.point(0, menu.parent.height))
    }
}
