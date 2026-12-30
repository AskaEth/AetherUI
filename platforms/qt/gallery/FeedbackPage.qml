// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts
import Aether.UI

ColumnLayout {
    id: page
    required property Session stateModel
    spacing: 18

    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("状态反馈")
        caption: qsTr("徽标与行内提示")
        Flow {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            spacing: 10
            AetherBadge { text: qsTr("待开始") }
            AetherBadge { text: qsTr("已完成"); tone: "success" }
            AetherBadge { text: qsTr("已暂停"); tone: "warning" }
            AetherBadge { text: qsTr("已取消"); tone: "danger" }
        }
        AetherAlert {
            id: notice
            objectName: "notice"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            tone: "warning"
            text: qsTr("任务只保留在当前窗口，退出画廊后会清空。")
            dismissible: true
            onDismissed: visible = false
        }
        RowLayout {
            spacing: 10
            AetherButton {
                objectName: "toastButton"
                text: qsTr("发送通知")
                variant: AetherButton.Primary
                onClicked: toast.show(qsTr("专注提醒 · 剩余 %1").arg(page.stateModel.display), "success")
            }
            AetherButton {
                text: qsTr("恢复提示")
                enabled: !notice.visible
                onClicked: notice.visible = true
            }
        }
    }
    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("任务操作")
        caption: qsTr("按 Esc 关闭浮层")
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            text: page.stateModel.task.trim() || qsTr("未命名任务")
            textFormat: Text.PlainText
            elide: Text.ElideRight
            color: AetherTheme.ink
            font.pixelSize: 20
        }
        Text {
            text: qsTr("重复日期 · %1").arg(page.stateModel.schedule)
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            wrapMode: Text.Wrap
            color: AetherTheme.muted
        }
        GridLayout {
            columns: page.width >= 530 ? 4 : 2
            columnSpacing: 10
            rowSpacing: 10
            AetherButton {
                text: qsTr("任务详情")
                objectName: "detailsButton"
                onClicked: details.open()
            }
            AetherButton {
                text: qsTr("修改名称")
                objectName: "renameButton"
                onClicked: rename.open()
            }
            AetherButton {
                text: qsTr("查看分类")
                objectName: "popoverButton"
                onClicked: category.visible ? category.close() : category.open()
                AetherPopover {
                    id: category
                    contentItem: Column {
                        objectName: "categorySummary"
                        spacing: 8
                        AetherBadge { text: page.stateModel.categories[page.stateModel.category] }
                        Text {
                            color: AetherTheme.ink
                            text: qsTr("%1优先级").arg(page.stateModel.priorities[page.stateModel.priority])
                        }
                    }
                }
            }
            AetherButton {
                objectName: "clearButton"
                text: qsTr("清除重复")
                variant: AetherButton.Danger
                enabled: page.stateModel.weekdays !== 0
                onClicked: clearDays.open()
            }
        }
    }
    AetherToast { id: toast; objectName: "toasts" }

    AetherDialog {
        id: rename
        title: qsTr("修改任务名称")
        onAboutToShow: {
            name.text = page.stateModel.task
            name.selectAll()
        }
        onAccepted: page.stateModel.task = name.text
        contentItem: ColumnLayout {
            spacing: 18
            AetherTextField {
                id: name
                objectName: "renameField"
                focus: true
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                maximumLength: 80
                Accessible.name: qsTr("任务名称")
                onAccepted: rename.accept()
            }
            RowLayout {
                Layout.alignment: Qt.AlignRight
                spacing: 10
                AetherButton { text: qsTr("取消"); onClicked: rename.reject() }
                AetherButton {
                    text: qsTr("保存")
                    variant: AetherButton.Primary
                    onClicked: rename.accept()
                }
            }
        }
    }
    AetherConfirmDialog {
        id: clearDays
        title: qsTr("清除重复日期？")
        text: qsTr("将取消这项任务的所有重复日期。任务名称、备注和计时进度会保留。")
        destructive: true
        confirmText: qsTr("清除")
        onAccepted: {
            page.stateModel.weekdays = 0
            toast.show(qsTr("已取消任务重复"), "success")
        }
    }
    AetherDrawer {
        id: details
        onOpened: closeDrawer.forceActiveFocus(Qt.TabFocusReason)
        contentItem: ColumnLayout {
            spacing: 18
            RowLayout {
                Layout.fillWidth: true
                Text {
                    text: qsTr("任务详情")
                    color: AetherTheme.ink
                    font.bold: true
                    font.pixelSize: 19
                    Layout.fillWidth: true
                }
                AetherButton {
                    id: closeDrawer
                    objectName: "closeDrawer"
                    glyph: "M6 6L18 18M18 6L6 18"
                    variant: AetherButton.Quiet
                    Accessible.name: qsTr("关闭抽屉")
                    onClicked: details.close()
                }
            }
            AetherBadge { text: page.stateModel.categories[page.stateModel.category] }
            Text {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                text: page.stateModel.task.trim() || qsTr("未命名任务")
                textFormat: Text.PlainText
                wrapMode: Text.Wrap
                color: AetherTheme.ink
                font.pixelSize: 18
            }
            Text {
                text: qsTr("%1 分钟 · %2").arg(page.stateModel.minutes).arg(page.stateModel.schedule)
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                wrapMode: Text.Wrap
                color: AetherTheme.muted
            }
            Flickable {
                Layout.fillWidth: true
                Layout.fillHeight: true
                contentHeight: notes.implicitHeight
                clip: true
                Text {
                    id: notes
                    width: parent.width
                    text: page.stateModel.notes.trim() || qsTr("暂无备注")
                    textFormat: Text.PlainText
                    wrapMode: Text.Wrap
                    color: AetherTheme.muted
                }
            }
        }
    }
}
