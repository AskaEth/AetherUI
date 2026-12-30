// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts
import QtQuick.Templates as T

T.Control {
    id: alert
    property string text
    property string tone: "info"
    property bool dismissible: false
    signal dismissed()
    implicitWidth: implicitContentWidth + leftPadding + rightPadding
    implicitHeight: implicitContentHeight + topPadding + bottomPadding
    leftPadding: 14
    rightPadding: dismissible ? 6 : 14
    verticalPadding: dismissible ? 6 : 14
    Accessible.role: Accessible.AlertMessage
    Accessible.name: text
    background: Rectangle {
        color: AetherTheme.statusFill(alert.tone)
        radius: AetherTheme.controlRadius
    }
    contentItem: RowLayout {
        spacing: 10
        AetherIcon {
            ink: AetherTheme.statusInk(alert.tone)
            path: alert.tone === "success" ? "M3 12L9 18L21 6"
                : alert.tone === "warning" ? "M12 3L22 21H2Z M12 9V13 M12 17V17.5"
                : alert.tone === "danger" ? "M8 8L16 16M8 16L16 8 M22 12A10 10 0 1 1 2 12A10 10 0 1 1 22 12"
                : "M12 11V17 M12 7V7.5 M22 12A10 10 0 1 1 2 12A10 10 0 1 1 22 12"
        }
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            text: alert.text
            textFormat: Text.PlainText
            wrapMode: Text.Wrap
            color: AetherTheme.statusInk(alert.tone)
            font.pixelSize: AetherTheme.type.control.size
        }
        AetherButton {
            visible: alert.dismissible
            glyph: "M6 6L18 18M18 6L6 18"
            variant: AetherButton.Quiet
            Accessible.name: qsTr("关闭提示")
            onClicked: alert.dismissed()
        }
    }
}
