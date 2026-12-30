// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Controls.Basic as Basic

Basic.ToolTip {
    id: tip
    delay: 550
    padding: 10
    font.pixelSize: AetherTheme.type.caption.size
    contentItem: Text {
        text: tip.text
        textFormat: Text.PlainText
        font: tip.font
        color: AetherTheme.ink
        wrapMode: Text.Wrap
    }
    background: AetherSurface {
        surface: "solid"
        radius: AetherTheme.controlRadius
    }
}
