// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Templates as T

T.ProgressBar {
    id: progress
    implicitWidth: 220
    implicitHeight: 10
    opacity: enabled ? 1 : .46
    background: Rectangle {
        radius: AetherTheme.radius(5, "micro")
        color: AetherTheme.colors.border
    }
    contentItem: Item {
        clip: true
        Rectangle {
            id: fill
            height: parent.height
            width: parent.width * (progress.indeterminate ? .35 : progress.position)
            radius: AetherTheme.radius(5, "micro")
            color: AetherTheme.primary
            property real phase: .5
            x: progress.indeterminate ? (parent.width - width) * (AetherTheme.reducedMotion ? .5 : phase)
                : progress.mirrored ? parent.width - width : 0
            Behavior on width { NumberAnimation { duration: AetherTheme.fast } }
            SequentialAnimation on phase {
                running: progress.indeterminate && progress.visible && !AetherTheme.reducedMotion
                loops: Animation.Infinite
                NumberAnimation { from: 0; to: 1; duration: 800; easing.type: Easing.InOutSine }
                NumberAnimation { to: 0; duration: 800; easing.type: Easing.InOutSine }
            }
        }
    }
}
