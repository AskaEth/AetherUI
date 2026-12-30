// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Templates as T

T.Drawer {
    parent: T.Overlay.overlay
    edge: Qt.RightEdge
    width: parent ? Math.min(384, parent.width * .9) : 384
    height: parent ? parent.height : 0
    dragMargin: 0
    modal: true
    focus: true
    padding: 22
    closePolicy: T.Popup.CloseOnEscape | T.Popup.CloseOnPressOutside
    background: AetherSurface { surface: "solid"; radius: 0 }
    T.Overlay.modal: Rectangle { color: AetherTheme.scrim }
    enter: Transition { NumberAnimation { duration: AetherTheme.enter; easing.type: Easing.OutCubic } }
    exit: Transition { NumberAnimation { duration: AetherTheme.exit; easing.type: Easing.InCubic } }
}
