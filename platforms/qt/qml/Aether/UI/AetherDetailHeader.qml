// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts

AetherCard {
    id: header
    required property string title
    property string eyebrow
    property string description
    property list<string> meta
    property url cover
    property string glyph
    default property alias actions: actions.actions
    readonly property bool compact: availableWidth < 410
    padding: 18
    contentItem: GridLayout {
        columns: header.compact ? 1 : 2
        columnSpacing: 18
        rowSpacing: 10
        Rectangle {
            visible: !!header.glyph || !!header.cover.toString()
            Layout.alignment: Qt.AlignTop
            implicitWidth: header.compact ? 52 : 104
            implicitHeight: implicitWidth
            radius: AetherTheme.controlRadius
            color: AetherTheme.alpha(AetherTheme.primary, .09)
            Image {
                anchors.fill: parent
                anchors.margins: 6
                source: header.cover
                sourceSize.width: 208
                sourceSize.height: 208
                fillMode: Image.PreserveAspectFit
                visible: !!source.toString()
                Accessible.ignored: true
            }
            AetherIcon {
                anchors.centerIn: parent
                width: parent.width * .55
                height: width
                visible: !header.cover.toString() && !!path
                path: header.glyph
                ink: AetherTheme.primary
            }
        }
        ColumnLayout {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            spacing: 7
            Text {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                visible: !!text
                text: header.eyebrow
                textFormat: Text.PlainText
                font.pixelSize: 12
                font.bold: true
                font.letterSpacing: 1
                color: AetherTheme.primary
                elide: Text.ElideRight
            }
            Text {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                text: header.title
                textFormat: Text.PlainText
                wrapMode: Text.Wrap
                font.pixelSize: header.compact ? 21 : 25
                font.bold: true
                color: AetherTheme.ink
                Accessible.role: Accessible.Heading
            }
            Text {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                visible: !!text
                text: header.description
                textFormat: Text.PlainText
                wrapMode: Text.Wrap
                font.pixelSize: AetherTheme.type.control.size
                color: AetherTheme.muted
            }
            Text {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                visible: !!text
                text: header.meta.join("  ·  ")
                textFormat: Text.PlainText
                wrapMode: Text.Wrap
                color: AetherTheme.muted
            }
            AetherActionGroup {
                id: actions
                alignment: Qt.AlignLeft
                visible: populated
                Layout.topMargin: 5
            }
        }
    }
}
