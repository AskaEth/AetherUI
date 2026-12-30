// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Controls.Basic as Basic

Basic.Label {
    id: badge
    property string tone: "info"
    leftPadding: 10
    rightPadding: 10
    padding: 4
    textFormat: Text.PlainText
    font.pixelSize: AetherTheme.type.caption.size
    font.weight: Font.DemiBold
    color: AetherTheme.statusInk(tone)
    elide: Text.ElideRight
    background: Rectangle {
        radius: AetherTheme.microRadius
        color: AetherTheme.statusFill(badge.tone)
    }
}
