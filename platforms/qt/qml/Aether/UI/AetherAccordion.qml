// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts

ColumnLayout {
    id: stack
    required property var model
    property int currentIndex: -1
    spacing: 4
    Repeater {
        id: entries
        model: stack.model
        ColumnLayout {
            id: section
            required property var modelData
            required property int index
            readonly property bool expanded: stack.currentIndex === index
            spacing: 0
            property real openness: 0
            NumberAnimation {
                id: slide
                property bool ready: false
                target: section
                property: "openness"
                duration: AetherTheme.slow
                easing.type: Easing.OutCubic
                function sync(animate: bool): void {
                    stop()
                    to = section.expanded ? 1 : 0
                    if (animate && section.openness !== to) start()
                    else section.openness = to
                }
                Component.onCompleted: { sync(false); ready = true }
            }
            onExpandedChanged: if (slide.ready) slide.sync(!AetherTheme.reducedMotion)
            Connections {
                target: AetherTheme
                function onReducedMotionChanged() {
                    if (AetherTheme.reducedMotion) slide.sync(false)
                }
            }
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            onActiveFocusChanged: if (activeFocus) heading.forceActiveFocus(Qt.TabFocusReason)
            AetherButton {
                id: heading
                objectName: "accordion-" + section.index
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                variant: AetherButton.Quiet
                checked: section.expanded
                text: section.modelData.title
                onClicked: stack.currentIndex = checked ? -1 : section.index
                Keys.onPressed: event => {
                    let next = section.index
                    if (event.key === Qt.Key_Down) next = (next + 1) % entries.count
                    else if (event.key === Qt.Key_Up) next = (next + entries.count - 1) % entries.count
                    else if (event.key === Qt.Key_Home) next = 0
                    else if (event.key === Qt.Key_End) next = entries.count - 1
                    else return
                    entries.itemAt(next).forceActiveFocus(Qt.TabFocusReason)
                    event.accepted = true
                }
                contentItem: RowLayout {
                    Text {
                        Layout.fillWidth: true
                        Layout.minimumWidth: 0
                        text: heading.text
                        textFormat: Text.PlainText
                        color: section.expanded ? AetherTheme.primary : AetherTheme.ink
                        font: heading.font
                        elide: Text.ElideRight
                    }
                    AetherIcon {
                        path: "M9 6L15 12L9 18"
                        ink: AetherTheme.primary
                        rotation: section.openness * 90
                    }
                }
            }
            Item {
                objectName: "accordionBody-" + section.index
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                Layout.preferredHeight: (copy.implicitHeight + 14) * section.openness
                opacity: section.openness
                visible: section.openness > 0
                clip: true
                Text {
                    id: copy
                    x: 14
                    y: 6
                    width: Math.max(0, parent.width - 28)
                    text: section.modelData.body
                    textFormat: Text.PlainText
                    wrapMode: Text.Wrap
                    color: AetherTheme.muted
                }
            }
        }
    }
}
