// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts
import QtQuick.Controls.Basic as Basic
import Aether.UI

ColumnLayout {
    id: page
    required property Session stateModel
    readonly property bool narrow: width < 560
    property string selected: qsTr("设计资源")
    property bool pinned: false
    property string message: qsTr("已就绪")
    spacing: 14

    function execute(key: string): void {
        if (key === "expand") {
            tree.expandRecursively()
            message = qsTr("已全部展开")
        } else if (key === "collapse") {
            tree.collapseRecursively()
            message = qsTr("已全部收起")
        } else if (key === "pin") {
            pinned = !pinned
            message = pinned ? qsTr("预览已固定") : qsTr("已取消固定")
        } else if (key === "reset") {
            tree.Basic.SplitView.preferredWidth = 220
            tree.Basic.SplitView.preferredHeight = 164
            message = qsTr("已还原分栏")
        }
    }

    AetherCard {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        padding: 14
        contentItem: ColumnLayout {
            spacing: 14
            RowLayout {
                Layout.fillWidth: true
                AetherMenuBar {
                    objectName: "desktopMenuBar"
                    AetherMenu {
                        title: qsTr("视图")
                        AetherMenuItem {
                            objectName: "expandMenuItem"
                            text: qsTr("全部展开")
                            onTriggered: page.execute("expand")
                        }
                        AetherMenuItem { text: qsTr("全部收起"); onTriggered: page.execute("collapse") }
                        AetherMenuItem { text: qsTr("还原分栏"); onTriggered: page.execute("reset") }
                    }
                    AetherMenu {
                        title: qsTr("预览")
                        AetherMenuItem {
                            text: page.pinned ? qsTr("取消固定") : qsTr("固定预览")
                            onTriggered: page.execute("pin")
                        }
                    }
                }
                Item { Layout.fillWidth: true }
                AetherButton {
                    id: commandButton
                    objectName: "commandButton"
                    glyph: "M4 6L10 12L4 18 M12 18H20"
                    text: page.narrow ? qsTr("命令") : qsTr("搜索命令")
                    variant: AetherButton.Primary
                    onClicked: commands.open()
                    AetherToolTip {
                        visible: commandButton.hovered && !!page.stateModel.commandSequence
                        text: page.stateModel.commandSequence
                    }
                }
            }
            AetherBreadcrumb {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                labels: [qsTr("工作区"), qsTr("设计项目"), page.selected]
                onActivated: index => {
                    if (index === 0) page.execute("collapse")
                    if (index === 1) page.execute("expand")
                }
            }
            AetherSplitView {
                id: split
                objectName: "workspaceSplit"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                Layout.preferredHeight: page.narrow ? 360 : 244
                orientation: page.narrow ? Qt.Vertical : Qt.Horizontal
                AetherTreeView {
                    id: tree
                    objectName: "projectTree"
                    Basic.SplitView.preferredWidth: 220
                    Basic.SplitView.minimumWidth: 120
                    Basic.SplitView.preferredHeight: 164
                    Basic.SplitView.minimumHeight: 100
                    model: ProjectModel {}
                    Component.onCompleted: expand(0)
                    onActivated: row => {
                        if (page.pinned) return
                        page.selected = tree.model.data(tree.index(row, 0), Qt.DisplayRole)
                        page.message = qsTr("已选择")
                    }
                }
                Rectangle {
                    Basic.SplitView.fillWidth: true
                    Basic.SplitView.fillHeight: true
                    Basic.SplitView.minimumWidth: 160
                    Basic.SplitView.minimumHeight: 140
                    color: AetherTheme.soft
                    radius: AetherTheme.controlRadius
                    ColumnLayout {
                        anchors.centerIn: parent
                        width: parent.width - 20
                        spacing: 10
                        AetherIcon {
                            Layout.alignment: Qt.AlignHCenter
                            implicitWidth: 32
                            implicitHeight: 32
                            path: "M3 5H10L13 8H21V20H3Z M3 10H21"
                            ink: AetherTheme.primary
                        }
                        Text {
                            Layout.fillWidth: true
                            text: page.selected
                            elide: Text.ElideRight
                            horizontalAlignment: Text.AlignHCenter
                            font.pixelSize: 18
                            font.bold: true
                            color: AetherTheme.ink
                        }
                        AetherButton {
                            id: contextButton
                            objectName: "contextButton"
                            Layout.alignment: Qt.AlignHCenter
                            text: qsTr("更多操作")
                            onClicked: context.popup(Qt.point(0, height))
                            AetherContextMenu {
                                id: context
                                AetherMenuItem {
                                    objectName: "pinMenuItem"
                                    text: page.pinned ? qsTr("取消固定") : qsTr("固定预览")
                                    onTriggered: page.execute("pin")
                                }
                                AetherMenuItem { text: qsTr("还原分栏"); onTriggered: page.execute("reset") }
                            }
                        }
                    }
                }
            }
            AetherToolBar {
                objectName: "projectTools"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                container: false
                AetherButton {
                    objectName: "expandTool"
                    text: qsTr("展开")
                    onClicked: page.execute("expand")
                }
                AetherButton {
                    objectName: "collapseTool"
                    text: qsTr("收起")
                    onClicked: page.execute("collapse")
                }
                Item { Layout.fillWidth: true }
                AetherButton {
                    objectName: "pinTool"
                    glyph: "M9 3H15V8L18 13H6L9 8Z M12 13V21"
                    Accessible.name: qsTr("固定预览")
                    checked: page.pinned
                    variant: checked ? AetherButton.Primary : AetherButton.Neutral
                    onClicked: page.execute("pin")
                }
            }
        }
    }
    AetherStatusBar {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        objectName: "workspaceStatus"
        text: page.message
        detail: qsTr("%1 行 · %2").arg(tree.rows).arg(page.selected)
        tone: "success"
    }
    Text {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        text: qsTr("拖动分隔条调整预览大小。右键点击“更多操作”，或聚焦后按 Shift+F10。")
        color: AetherTheme.muted
        wrapMode: Text.Wrap
    }

    AetherCommandPalette {
        id: commands
        commands: [
            {key: "expand", text: qsTr("全部展开"), keywords: "expand open"},
            {key: "collapse", text: qsTr("全部收起"), keywords: "collapse close"},
            {key: "pin", text: page.pinned ? qsTr("取消固定") : qsTr("固定预览"), keywords: "pin lock"},
            {key: "reset", text: qsTr("还原分栏"), keywords: "reset split"}
        ]
        onTriggered: key => page.execute(key)
    }
    Shortcut {
        sequence: page.stateModel.commandSequence
        enabled: !commands.visible && !!page.stateModel.commandSequence
        onActivated: commands.open()
    }
}
