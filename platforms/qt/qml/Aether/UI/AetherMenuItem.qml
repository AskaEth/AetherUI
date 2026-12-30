// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Controls.Basic as Basic

Basic.MenuItem {
    id: item
    implicitHeight: AetherTheme.metrics.controlHeight
    padding: 10
    font.pixelSize: AetherTheme.type.control.size
    palette.windowText: highlighted ? AetherTheme.primary : AetherTheme.ink
    opacity: enabled ? 1 : .48
    background: Rectangle {
        implicitWidth: 172
        radius: AetherTheme.microRadius
        color: AetherTheme.alpha(AetherTheme.primary, item.down ? .2 : item.highlighted ? .13 : 0)
        AetherFocus { visible: item.visualFocus; radius: parent.radius }
    }
}
