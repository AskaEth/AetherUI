// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Controls.Basic as Basic
import QtQuick.Templates as T

Basic.Popup {
    y: parent ? parent.height + 6 : 0
    padding: 16
    margins: 10
    focus: true
    closePolicy: T.Popup.CloseOnEscape | T.Popup.CloseOnPressOutsideParent
    background: AetherSurface {
        radius: AetherTheme.controlRadius
        surface: "solid"
    }
    enter: Transition {
        NumberAnimation { property: "opacity"; from: 0; to: 1; duration: AetherTheme.fast }
    }
    exit: Transition {
        NumberAnimation { property: "opacity"; from: 1; to: 0; duration: AetherTheme.exit }
    }
}
