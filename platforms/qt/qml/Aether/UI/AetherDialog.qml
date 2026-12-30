// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Controls.Basic as Basic
import QtQuick.Templates as T

Basic.Dialog {
    id: dialog
    parent: T.Overlay.overlay
    anchors.centerIn: parent
    width: parent ? Math.min(440, Math.max(0, parent.width - 32)) : 440
    modal: true
    focus: true
    padding: 22
    topPadding: title ? 12 : padding
    closePolicy: T.Popup.CloseOnEscape | T.Popup.CloseOnPressOutside
    header: Basic.Label {
        visible: dialog.title.length > 0
        text: dialog.title
        textFormat: Text.PlainText
        wrapMode: Text.Wrap
        color: AetherTheme.ink
        font.pixelSize: 19
        font.bold: true
        leftPadding: dialog.padding
        rightPadding: dialog.padding
        topPadding: dialog.padding
    }
    background: AetherSurface { surface: "solid" }
    T.Overlay.modal: Rectangle { color: AetherTheme.scrim }
    enter: Transition {
        NumberAnimation { property: "opacity"; from: 0; to: 1; duration: AetherTheme.enter }
    }
    exit: Transition {
        NumberAnimation { property: "opacity"; from: 1; to: 0; duration: AetherTheme.exit }
    }
}
