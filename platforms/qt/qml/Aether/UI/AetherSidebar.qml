// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts
import QtQuick.Controls.Basic as Basic

AetherCard {
    id: rail
    property var model: []
    default property alias customContent: fields.data
    property int expandedWidth: 212
    property int currentIndex: 0
    property bool collapsed: false
    property bool collapsible: true
    property string title: ""
    property url logo
    property string heading: ""
    property string footer: ""
    signal activated(int index)

    container: true
    padding: 12
    // One progress value keeps the rail, labels and reserved space in sync on reversal.
    readonly property real expansion: resize.progress
    readonly property real labelOpacity: Math.max(0, (expansion - .35) / .65)
    readonly property bool transitioning: resize.running
    implicitWidth: Math.round(72 + Math.max(0, expandedWidth - 72) * expansion)
    NumberAnimation {
        id: resize
        property real progress: 1
        property bool ready: false
        target: resize
        property: "progress"
        duration: AetherTheme.slow
        easing.type: Easing.OutCubic
        function sync(animate: bool): void {
            stop()
            to = rail.collapsed ? 0 : 1
            if (animate && progress !== to) start()
            else progress = to
        }
        Component.onCompleted: { sync(false); ready = true }
    }
    onCollapsedChanged: {
        if (collapsed && customPane.activeFocus && collapsible) toggle.forceActiveFocus(Qt.TabFocusReason)
        if (resize.ready) resize.sync(!AetherTheme.reducedMotion)
    }
    Connections {
        target: AetherTheme
        function onReducedMotionChanged() {
            if (AetherTheme.reducedMotion) resize.sync(false)
        }
    }
    implicitHeight: column.implicitHeight + 2 * padding

    Connections {
        target: rail.Window.window
        function onActiveFocusItemChanged(): void {
            const item = rail.Window.window?.activeFocusItem
            let node = item
            while (node && node !== customPane) node = node.parent
            if (!node || !item || rail.collapsed) return
            const y = item.mapToItem(links, 0, 0).y
            const maximum = Math.max(0, viewport.contentHeight - viewport.height)
            if (y < viewport.contentY) viewport.contentY = Math.max(0, y - 4)
            else if (y + item.height > viewport.contentY + viewport.height)
                viewport.contentY = Math.min(maximum, y + item.height - viewport.height + 4)
        }
    }

    function select(index: int): void {
        if (index < 0 || index >= items.count || !items.itemAt(index).enabled) return
        currentIndex = index
        activated(index)
    }

    ColumnLayout {
        id: column
        anchors.fill: parent
        spacing: 6
        RowLayout {
            Layout.fillWidth: true
            Layout.bottomMargin: 16
            Layout.topMargin: 6
            Layout.leftMargin: 7
            Layout.minimumWidth: 0
            Layout.alignment: Qt.AlignHCenter
            visible: Boolean(rail.title) || rail.logo.toString().length > 0
            Image {
                source: rail.logo
                visible: source.toString().length > 0
                sourceSize: Qt.size(72,72)
                Layout.preferredWidth: 34
                Layout.preferredHeight: 34
                Layout.alignment: Qt.AlignHCenter
            }
            Text {
                Layout.minimumWidth: 0
                opacity: rail.labelOpacity
                text: rail.title
                color: AetherTheme.ink
                font.pixelSize: 20
                font.bold: true
                elide: Text.ElideRight
                Layout.fillWidth: true
            }
        }
        Text {
            visible: rail.heading.length > 0
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Layout.minimumHeight: 0
            Layout.preferredHeight: implicitHeight * rail.expansion
            Layout.leftMargin: 12
            Layout.bottomMargin: 10 * rail.expansion - column.spacing
            opacity: rail.labelOpacity
            elide: Text.ElideRight
            font.pixelSize: AetherTheme.type.caption.size
            text: rail.heading
            color: AetherTheme.muted
        }
        Flickable {
            id: viewport
            objectName: rail.objectName + "-scroll"
            Layout.fillWidth: true
            Layout.fillHeight: true
            Layout.minimumWidth: 0
            Layout.minimumHeight: 46
            implicitHeight: links.implicitHeight
            contentWidth: width
            contentHeight: links.implicitHeight
            boundsBehavior: Flickable.StopAtBounds
            clip: true
            Basic.ScrollBar.vertical: AetherScrollBar {}
            ColumnLayout {
                id: links
                width: viewport.width
                spacing: 6
                Repeater {
                    id: items
                    model: rail.model
                    AetherButton {
                        id: entry
                        objectName: "navigation-" + index
                        required property int index
                        required property var modelData
                        enabled: modelData.enabled !== false
                        onActiveFocusChanged: if (activeFocus) reveal()
                        onSelectedChanged: if (selected) Qt.callLater(reveal)
                        function reveal(): void {
                            if (y < viewport.contentY) viewport.contentY = y
                            else if (y + height > viewport.contentY + viewport.height)
                                viewport.contentY = y + height - viewport.height
                        }
                        readonly property bool selected: index === rail.currentIndex
                        Layout.fillWidth: true
                        Layout.preferredHeight: 46
                        padding: 0
                        variant: AetherButton.Quiet
                        Accessible.name: modelData.text
                        Accessible.role: Accessible.ListItem
                        Accessible.selected: selected
                        AetherToolTip {
                            visible: rail.collapsed && !rail.transitioning && entry.hovered
                            text: entry.modelData.text
                        }
                        onClicked: rail.select(index)
                        function move(to: int, direction: int): void {
                            while (to >= 0 && to < items.count && !items.itemAt(to).enabled) to += direction
                            if (to < 0 || to >= items.count) return
                            items.itemAt(to).forceActiveFocus(Qt.TabFocusReason)
                            rail.select(to)
                        }
                        Keys.onUpPressed: move(index - 1, -1)
                        Keys.onDownPressed: move(index + 1, 1)
                        Keys.onPressed: event => {
                            if (event.key === Qt.Key_Home || event.key === Qt.Key_End) {
                                if (event.key === Qt.Key_Home) move(0, 1)
                                else move(items.count - 1, -1)
                                event.accepted = true
                            }
                        }
                        background: Rectangle {
                            radius: AetherTheme.controlRadius
                            color: AetherTheme.alpha(AetherTheme.primary,
                                entry.selected ? .14 : entry.hovered ? .07 : 0)
                            Behavior on color { ColorAnimation { duration: AetherTheme.fast } }
                            AetherFocus { visible: entry.visualFocus }
                        }
                        contentItem: RowLayout {
                            spacing: 12
                            AetherIcon {
                                Layout.alignment: Qt.AlignHCenter
                                Layout.leftMargin: 14
                                path: entry.modelData.glyph
                                ink: entry.selected ? AetherTheme.primary : AetherTheme.muted
                            }
                            Text {
                                Layout.fillWidth: true
                                Layout.minimumWidth: 0
                                opacity: rail.labelOpacity
                                text: entry.modelData.text
                                elide: Text.ElideRight
                                font.pixelSize: 15
                                font.weight: entry.selected ? Font.DemiBold : Font.Normal
                                color: entry.selected ? AetherTheme.primary : AetherTheme.muted
                            }
                            AetherBadge {
                                visible: text.length > 0 && rail.expansion > .65
                                opacity: Math.max(0, (rail.expansion - .65) / .35)
                                Layout.maximumWidth: Math.max(0, entry.width - 70) * .55
                                Layout.minimumWidth: 0
                                text: String(entry.modelData.meta ?? "")
                                Layout.rightMargin: 8
                            }
                        }
                    }
                }
                FocusScope {
                    id: customPane
                    Layout.fillWidth: true
                    Layout.minimumWidth: 0
                    Layout.preferredHeight: fields.implicitHeight * rail.expansion
                    visible: fields.children.length > 0 && rail.expansion > 0
                    enabled: !rail.collapsed
                    opacity: rail.labelOpacity
                    clip: rail.transitioning
                    ColumnLayout {
                        id: fields
                        spacing: 10
                        width: Math.max(0, customPane.width - 12)
                    }
                }
            }
        }
        Text {
            visible: rail.footer.length > 0
            opacity: rail.labelOpacity
            elide: Text.ElideRight
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Layout.minimumHeight: 0
            Layout.preferredHeight: implicitHeight * rail.expansion
            text: rail.footer
            Layout.leftMargin: 12
            Layout.bottomMargin: 12 * rail.expansion - column.spacing
            color: AetherTheme.muted
            font.pixelSize: 12
        }
        AetherButton {
            id: toggle
            objectName: rail.objectName && rail.objectName !== "sidebar" ? rail.objectName + "-toggle" : "collapseButton"
            Layout.fillWidth: true
            visible: rail.collapsible
            variant: AetherButton.Quiet
            padding: 0
            Accessible.name: rail.collapsed ? qsTr("展开侧栏") : qsTr("收起侧栏")
            contentItem: Item {
                AetherIcon {
                    x: 14
                    anchors.verticalCenter: parent.verticalCenter
                    path: "M4 4H20V20H4Z M9 4V20"
                    AetherIcon {
                        anchors.fill: parent
                        path: "M16 9L13 12L16 15"
                        transform: Scale { origin.x: 12; xScale: 2 * rail.expansion - 1 }
                    }
                }
                Text {
                    x: 46
                    width: Math.max(0, parent.width - x)
                    anchors.verticalCenter: parent.verticalCenter
                    opacity: rail.labelOpacity
                    text: qsTr("收起侧栏")
                    color: AetherTheme.ink
                    font.pixelSize: AetherTheme.type.control.size
                    elide: Text.ElideRight
                }
            }
            onClicked: rail.collapsed = !rail.collapsed
        }
    }
}
