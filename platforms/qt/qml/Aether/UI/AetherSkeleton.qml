// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick

Rectangle {
    id: placeholder
    property bool circle: false
    implicitWidth: circle ? 40 : 160
    implicitHeight: circle ? width : 14
    radius: circle ? Math.min(width, height) / 2 : AetherTheme.microRadius
    color: AetherTheme.alpha(AetherTheme.primary, .14)
    Accessible.ignored: true
    SequentialAnimation on opacity {
        running: placeholder.visible && !AetherTheme.reducedMotion
        loops: Animation.Infinite
        NumberAnimation { from: 1; to: .45; duration: 780; easing.type: Easing.InOutSine }
        NumberAnimation { to: 1; duration: 780; easing.type: Easing.InOutSine }
        onStopped: placeholder.opacity = 1
    }
}
