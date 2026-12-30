// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts

AetherCard {
    id: panel
    property string title
    property string caption
    property string description
    property int alignment: Qt.AlignLeft
    property alias actions: actions.actions
    default property alias controls: body.data
    padding: 20
    contentItem: ColumnLayout {
        spacing: 16
        RowLayout {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Layout.alignment: panel.alignment
            spacing: 9
            visible: !!panel.title || !!panel.caption
            Text {
                Layout.minimumWidth: 0
                Layout.fillWidth: !panel.caption
                visible: !!text
                text: panel.title
                textFormat: Text.PlainText
                horizontalAlignment: panel.alignment
                elide: Text.ElideRight
                font.pixelSize: 17
                font.bold: true
                color: AetherTheme.ink
                Accessible.role: Accessible.Heading
            }
            Text {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                visible: !!text
                text: panel.caption
                textFormat: Text.PlainText
                color: AetherTheme.muted
                font.pixelSize: 13
                elide: Text.ElideRight
            }
        }
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            visible: !!text
            text: panel.description
            textFormat: Text.PlainText
            horizontalAlignment: panel.alignment
            wrapMode: Text.Wrap
            color: AetherTheme.muted
            font.pixelSize: AetherTheme.type.control.size
        }
        ColumnLayout {
            id: body
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Layout.alignment: panel.alignment
            spacing: 16
            visible: children.length > 0
        }
        AetherActionGroup {
            id: actions
            alignment: panel.alignment
            visible: populated
        }
    }
}
