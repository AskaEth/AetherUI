// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts

AetherCard {
    id: bar
    property string text
    property string detail
    property string tone: "info"
    padding: 10
    Accessible.role: Accessible.StatusBar
    Accessible.name: text + " " + detail
    contentItem: RowLayout {
        spacing: 12
        AetherBadge {
            Layout.maximumWidth: bar.availableWidth * .55
            text: bar.text
            tone: bar.tone
        }
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            text: bar.detail
            textFormat: Text.PlainText
            elide: Text.ElideLeft
            horizontalAlignment: Text.AlignRight
            color: AetherTheme.muted
            font.pixelSize: AetherTheme.type.caption.size
        }
    }
}
