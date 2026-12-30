// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Controls.Basic as Basic

Basic.ApplicationWindow {
    id: window
    color: AetherTheme.background
    font.pixelSize: AetherTheme.type.control.size
    palette.text: AetherTheme.ink
    palette.windowText: AetherTheme.ink
    palette.highlight: AetherTheme.primary
    palette.highlightedText: AetherTheme.primaryInk

    background: Rectangle {
        gradient: Gradient {
            orientation: Gradient.Horizontal
            GradientStop { position: 0; color: Qt.tint(AetherTheme.background, AetherTheme.alpha(AetherTheme.mist, .74)) }
            GradientStop { position: .56; color: AetherTheme.background }
            GradientStop { position: 1; color: Qt.tint(AetherTheme.background, AetherTheme.alpha(AetherTheme.peach, .5)) }
        }
        Rectangle {
            anchors.fill: parent
            gradient: Gradient {
                GradientStop { position: 0; color: AetherTheme.alpha(AetherTheme.background, .68) }
                GradientStop { position: .55; color: "transparent" }
                GradientStop { position: 1; color: AetherTheme.alpha(AetherTheme.iris, .38) }
            }
        }
    }
}
