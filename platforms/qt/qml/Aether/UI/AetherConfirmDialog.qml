// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts
import QtQuick.Templates as T

AetherDialog {
    id: dialog
    property string text
    property string confirmText: qsTr("确认")
    property string cancelText: qsTr("取消")
    property bool destructive: false
    closePolicy: T.Popup.CloseOnEscape
    onOpened: cancel.forceActiveFocus(Qt.TabFocusReason)
    contentItem: ColumnLayout {
        spacing: 22
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            text: dialog.text
            textFormat: Text.PlainText
            wrapMode: Text.Wrap
            color: AetherTheme.muted
            font.pixelSize: AetherTheme.type.control.size
        }
        RowLayout {
            Layout.alignment: Qt.AlignRight
            spacing: 10
            AetherButton {
                id: cancel
                objectName: "cancelButton"
                text: dialog.cancelText
                onClicked: dialog.reject()
            }
            AetherButton {
                objectName: "confirmButton"
                text: dialog.confirmText
                variant: dialog.destructive ? AetherButton.Danger : AetherButton.Primary
                onClicked: dialog.accept()
            }
        }
    }
}
