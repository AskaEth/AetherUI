// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick

Flickable {
    id: trail
    required property list<string> labels
    signal activated(int index)
    clip: true
    implicitWidth: row.implicitWidth
    implicitHeight: AetherTheme.metrics.controlHeight
    contentWidth: row.implicitWidth
    contentHeight: height
    boundsBehavior: Flickable.StopAtBounds
    onContentWidthChanged: contentX = Math.max(0, contentWidth - width)
    Row {
        id: row
        Repeater {
            model: trail.labels
            Row {
                id: crumb
                required property string modelData
                required property int index
                AetherIcon {
                    visible: crumb.index > 0
                    path: "M9 6L15 12L9 18"
                    ink: AetherTheme.muted
                    anchors.verticalCenter: parent.verticalCenter
                }
                AetherButton {
                    objectName: "crumb-" + crumb.index
                    text: crumb.modelData
                    width: Math.min(implicitWidth, trail.width)
                    padding: 9
                    variant: AetherButton.Quiet
                    checked: crumb.index === trail.labels.length - 1
                    onClicked: trail.activated(crumb.index)
                    onActiveFocusChanged: {
                        if (!activeFocus) return
                        if (crumb.x < trail.contentX) trail.contentX = crumb.x
                        else if (crumb.x + crumb.width > trail.contentX + trail.width)
                            trail.contentX = crumb.x + crumb.width - trail.width
                    }
                }
            }
        }
    }
}
