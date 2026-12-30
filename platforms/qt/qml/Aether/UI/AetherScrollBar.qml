// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Controls.Basic as Basic

Basic.ScrollBar {
    id: bar
    policy: Basic.ScrollBar.AsNeeded
    visible: policy === Basic.ScrollBar.AlwaysOn || (policy === Basic.ScrollBar.AsNeeded && size < 1)
    hoverEnabled: true
    padding: 2
    background: null
    contentItem: Rectangle {
        implicitWidth: 6
        implicitHeight: 6
        radius: AetherTheme.radius(3, "micro")
        color: AetherTheme.primary
        opacity: bar.pressed ? .85 : bar.hovered ? .65 : bar.active ? .48 : .22
        Behavior on opacity { NumberAnimation { duration: AetherTheme.fast } }
    }
}
