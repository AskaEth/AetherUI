// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts

AetherCard {
    id: stat
    required property string label
    required property string value
    property string trend
    property string tone: "info"
    property string meta
    default property alias extras: extra.data
    padding: 16
    Accessible.role: Accessible.Grouping
    Accessible.name: [label, value, trend, meta].filter(Boolean).join(" ")
    contentItem: ColumnLayout {
        spacing: 8
        RowLayout {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Text {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                text: stat.label
                textFormat: Text.PlainText
                elide: Text.ElideRight
                color: AetherTheme.muted
                font.pixelSize: AetherTheme.type.control.size
            }
            AetherBadge {
                visible: !!text
                Layout.maximumWidth: stat.availableWidth * .5
                text: stat.trend
                tone: stat.tone
            }
        }
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            text: stat.value
            textFormat: Text.PlainText
            font.pixelSize: 26
            font.bold: true
            fontSizeMode: Text.HorizontalFit
            minimumPixelSize: 15
            elide: Text.ElideRight
            color: AetherTheme.ink
        }
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            visible: !!text
            text: stat.meta
            textFormat: Text.PlainText
            color: AetherTheme.muted
            wrapMode: Text.Wrap
        }
        ColumnLayout {
            id: extra
            visible: children.length > 0
            Layout.minimumWidth: 0
            Layout.fillWidth: true
        }
    }
}
