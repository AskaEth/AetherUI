// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Templates as T

Text {
    required property T.AbstractButton control
    text: control.text
    textFormat: Text.PlainText
    font: control.font
    color: AetherTheme.ink
    horizontalAlignment: control.mirrored ? Text.AlignRight : Text.AlignLeft
    verticalAlignment: Text.AlignVCenter
    elide: Text.ElideRight
}
