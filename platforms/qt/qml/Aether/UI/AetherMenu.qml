// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Controls.Basic as Basic

Basic.Menu {
    padding: 6
    margins: 8
    delegate: AetherMenuItem {}
    enter: Transition { NumberAnimation { property: "opacity"; from: 0; to: 1; duration: AetherTheme.fast } }
    exit: Transition { NumberAnimation { property: "opacity"; to: 0; duration: AetherTheme.exit } }
    background: AetherSurface {
        implicitWidth: 184
        surface: "solid"
        radius: AetherTheme.controlRadius
    }
}
