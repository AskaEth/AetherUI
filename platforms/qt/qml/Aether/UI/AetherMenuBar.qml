// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Controls.Basic as Basic

Basic.MenuBar {
    spacing: 4
    padding: 0
    background: null
    delegate: Basic.MenuBarItem {
        id: item
        implicitHeight: AetherTheme.metrics.controlHeight
        horizontalPadding: 14
        font.pixelSize: AetherTheme.type.control.size
        palette.buttonText: highlighted ? AetherTheme.primary : AetherTheme.ink
        background: Rectangle {
            radius: AetherTheme.controlRadius
            color: AetherTheme.alpha(AetherTheme.primary, item.highlighted ? .14 : item.hovered ? .07 : 0)
            AetherFocus { visible: item.visualFocus }
        }
    }
}
