// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts

AetherCard {
    id: state
    property string title: qsTr("暂无内容")
    property string description
    property string actionText
    property string tone: "info"
    property string glyph: "M3 13L7 5H17L21 13V20H3Z M3 13H9L10 16H14L15 13H21"
    signal triggered()
    padding: 18
    contentItem: ColumnLayout {
        spacing: 10
        AetherIcon {
            Layout.alignment: Qt.AlignHCenter
            implicitWidth: 32
            implicitHeight: 32
            ink: AetherTheme.statusInk(state.tone)
            path: state.glyph
        }
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            text: state.title
            textFormat: Text.PlainText
            horizontalAlignment: Text.AlignHCenter
            wrapMode: Text.Wrap
            color: AetherTheme.ink
            font.pixelSize: 17
            font.bold: true
        }
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            visible: !!text
            text: state.description
            textFormat: Text.PlainText
            horizontalAlignment: Text.AlignHCenter
            wrapMode: Text.Wrap
            color: AetherTheme.muted
        }
        AetherButton {
            objectName: state.objectName + "-action"
            Layout.alignment: Qt.AlignHCenter
            visible: !!text
            text: state.actionText
            variant: AetherButton.Primary
            onClicked: state.triggered()
        }
    }
}
