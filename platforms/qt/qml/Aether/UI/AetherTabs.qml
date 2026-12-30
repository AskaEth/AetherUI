// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Controls.Basic as Basic
import QtQuick.Templates as T

Basic.TabBar {
    id: bar
    required property list<string> labels
    implicitHeight: AetherTheme.metrics.controlHeight
    implicitWidth: Math.max(1, labels.length) * 86
    padding: 3
    spacing: 2
    background: Rectangle {
        radius: AetherTheme.controlRadius
        color: AetherTheme.alpha(AetherTheme.primary, .065)
    }
    Repeater {
        model: bar.labels
        T.TabButton {
            id: tab
            required property string modelData
            width: (bar.availableWidth - (bar.count - 1) * bar.spacing) / Math.max(1, bar.count)
            implicitHeight: bar.availableHeight
            text: modelData
            hoverEnabled: true
            focusPolicy: Qt.StrongFocus
            activeFocusOnTab: checked
            Keys.onPressed: event => {
                if (event.key === Qt.Key_Home || event.key === Qt.Key_End) {
                    bar.setCurrentIndex(event.key === Qt.Key_Home ? 0 : bar.count - 1)
                    bar.itemAt(bar.currentIndex).forceActiveFocus(Qt.TabFocusReason)
                    event.accepted = true
                }
            }
            background: Rectangle {
                radius: AetherTheme.microRadius
                color: tab.checked ? AetherTheme.paper
                    : tab.hovered ? AetherTheme.alpha(AetherTheme.paper, .5) : "transparent"
                Behavior on color { ColorAnimation { duration: AetherTheme.fast } }
                AetherFocus { visible: tab.visualFocus; radius: parent.radius }
            }
            contentItem: Text {
                text: tab.text
                textFormat: Text.PlainText
                font.pixelSize: AetherTheme.type.control.size
                font.weight: tab.checked ? Font.DemiBold : Font.Normal
                horizontalAlignment: Text.AlignHCenter
                verticalAlignment: Text.AlignVCenter
                elide: Text.ElideRight
                color: tab.checked ? AetherTheme.primary : AetherTheme.muted
            }
        }
    }
}
