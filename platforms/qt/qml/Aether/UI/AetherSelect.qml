// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Controls.Basic as Basic
import QtQuick.Templates as T

Basic.ComboBox {
    id: box
    implicitWidth: 220
    implicitHeight: AetherTheme.metrics.controlHeight
    hoverEnabled: true
    focusPolicy: Qt.StrongFocus
    flat: true
    font.pixelSize: AetherTheme.type.control.size
    leftPadding: mirrored ? 40 : 0
    rightPadding: mirrored ? 0 : 40
    palette.text: AetherTheme.ink
    palette.buttonText: AetherTheme.ink
    palette.highlight: AetherTheme.primary
    palette.highlightedText: AetherTheme.primaryInk
    opacity: enabled ? 1 : .46
    indicator: AetherIcon {
        x: box.mirrored ? 12 : box.width - width - 12
        anchors.verticalCenter: parent.verticalCenter
        path: "M6 9L12 15L18 9"
        ink: AetherTheme.primary
        rotation: box.popup.visible ? 180 : 0
        Behavior on rotation { NumberAnimation { duration: AetherTheme.fast } }
    }
    background: Rectangle {
        radius: AetherTheme.controlRadius
        color: box.activeFocus ? AetherTheme.paper : AetherTheme.soft
        AetherFocus { visible: box.visualFocus || (box.editable && box.activeFocus) }
    }
    delegate: Basic.ItemDelegate {
        id: choice
        required property int index
        width: box.popup.availableWidth
        height: AetherTheme.metrics.controlHeight
        text: box.textAt(index)
        highlighted: index === box.highlightedIndex
        hoverEnabled: true
        contentItem: Text {
            text: choice.text
            textFormat: Text.PlainText
            elide: Text.ElideRight
            verticalAlignment: Text.AlignVCenter
            color: choice.index === box.currentIndex ? AetherTheme.primary : AetherTheme.ink
            font.pixelSize: AetherTheme.type.control.size
            font.bold: choice.index === box.currentIndex
        }
        background: Rectangle {
            radius: AetherTheme.microRadius
            color: AetherTheme.alpha(AetherTheme.primary, choice.highlighted ? .14 : choice.hovered ? .07 : 0)
        }
    }
    popup: T.Popup {
        enter: Transition { NumberAnimation { property: "opacity"; from: 0; to: 1; duration: AetherTheme.fast } }
        exit: Transition { NumberAnimation { property: "opacity"; to: 0; duration: AetherTheme.exit } }
        width: box.width
        y: box.height + 5
        margins: 8
        padding: 6
        height: Math.min(availableHeightLimit, list.contentHeight + 2 * padding)
        readonly property real availableHeightLimit: Math.min(300, T.Overlay.overlay ? Math.max(0, T.Overlay.overlay.height - 16) : 0)
        background: AetherSurface { surface: "solid"; radius: AetherTheme.controlRadius }
        contentItem: ListView {
            id: list
            clip: true
            model: box.delegateModel
            currentIndex: box.highlightedIndex
            highlightMoveDuration: 0
            boundsBehavior: Flickable.StopAtBounds
            Basic.ScrollBar.vertical: AetherScrollBar {}
        }
    }
}
