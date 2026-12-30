// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts
import QtQuick.Templates as T

T.ItemDelegate {
    id: row
    property string description
    property string meta
    property string glyph
    implicitHeight: Math.max(AetherTheme.metrics.controlHeight, implicitContentHeight + 16)
    implicitWidth: implicitContentWidth + 24
    padding: 8
    horizontalPadding: 12
    hoverEnabled: true
    opacity: enabled ? 1 : .5
    Accessible.name: [text, description, meta].filter(Boolean).join(" ")
    Accessible.selected: highlighted
    background: Rectangle {
        radius: AetherTheme.controlRadius
        color: AetherTheme.alpha(AetherTheme.primary, row.down ? .2 : row.highlighted ? .13 : row.hovered ? .07 : 0)
        Behavior on color { enabled: !row.ListView.view || !row.ListView.view.moving; ColorAnimation { duration: AetherTheme.fast } }
        AetherFocus { visible: row.visualFocus }
    }
    contentItem: RowLayout {
        spacing: 10
        AetherIcon { visible: !!row.glyph; path: row.glyph; ink: AetherTheme.primary }
        ColumnLayout {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            spacing: 3
            Text {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                textFormat: Text.PlainText
                text: row.text
                font.pixelSize: AetherTheme.type.control.size
                font.weight: row.highlighted ? Font.DemiBold : Font.Normal
                color: row.highlighted ? AetherTheme.primary : AetherTheme.ink
                elide: Text.ElideRight
            }
            Text {
                visible: !!row.description
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                text: row.description
                textFormat: Text.PlainText
                color: AetherTheme.muted
                font.pixelSize: AetherTheme.type.caption.size
                elide: Text.ElideRight
            }
        }
        Text {
            visible: !!row.meta
            Layout.maximumWidth: row.availableWidth * .35
            text: row.meta
            textFormat: Text.PlainText
            color: AetherTheme.muted
            font.pixelSize: AetherTheme.type.caption.size
            elide: Text.ElideRight
        }
    }
}
