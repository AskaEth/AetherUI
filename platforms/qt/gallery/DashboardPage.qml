// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts
import Aether.UI

ColumnLayout {
    id: page
    required property Session stateModel
    spacing: 14
    AetherTopBar {
        id: sections
        objectName: "dashboardSections"
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("我的工作区")
        labels: [qsTr("概览"), qsTr("详情")]
        AetherButton {
            objectName: "starProject"
            glyph: "M12 3L15 9L22 10L17 15L18 22L12 19L6 22L7 15L2 10L9 9Z"
            variant: checked ? AetherButton.Primary : AetherButton.Neutral
            checked: page.stateModel.starred
            Accessible.name: checked ? qsTr("取消收藏") : qsTr("收藏项目")
            onClicked: page.stateModel.starred = !page.stateModel.starred
        }
    }
    AetherDetailHeader {
        objectName: "projectHeader"
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        eyebrow: "AETHER FLOW   /   01"
        title: page.stateModel.task.trim() || qsTr("专注工作台")
        description: qsTr("整理任务，安排专注时段，回顾一周的进度。")
        meta: [page.stateModel.categories[page.stateModel.category], page.stateModel.schedule]
        cover: "qrc:/gallery/mark.svg"
    }
    AetherView {
        objectName: "dashboardView"
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        page: sections.currentIndex === 1 ? details : overview
    }
    Component {
        id: overview
        ColumnLayout {
            spacing: 14
            GridLayout {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                columns: page.width < 470 ? 1 : 2
                columnSpacing: 14
                rowSpacing: 14
                AetherStatCard {
                    objectName: "weeklyStat"
                    Layout.fillWidth: true
                    Layout.preferredWidth: 1
                    Layout.minimumWidth: 0
                    label: qsTr("本周专注")
                    trend: "+12%"
                    tone: "success"
                    value: qsTr("8 小时 30 分钟")
                    AetherSparkline {
                        objectName: "weeklyTrend"
                        Layout.fillWidth: true
                        Layout.minimumWidth: 0
                        title: qsTr("专注分钟")
                        values: [45, 80, 65, 70, 90, 60, 100]
                    }
                }
                AetherStatCard {
                    Layout.fillWidth: true
                    Layout.preferredWidth: 1
                    Layout.minimumWidth: 0
                    label: qsTr("完成任务")
                    trend: qsTr("目标 15 项")
                    value: qsTr("12 项")
                    AetherSparkline {
                        Layout.fillWidth: true
                        Layout.minimumWidth: 0
                        title: qsTr("任务数量")
                        values: [1, 2, 1, 3, 1, 2, 2]
                    }
                }
            }
            AetherSummary {
                objectName: "weeklySummary"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                title: qsTr("本周概览")
                caption: qsTr("示例数据")
                items: [
                    {key: qsTr("单日最长"), value: qsTr("100 分钟")},
                    {key: qsTr("完成率"), value: "80%", tone: "success"},
                    {key: qsTr("连续专注"), value: qsTr("7 天")}
                ]
            }
        }
    }
    Component {
        id: details
        GridLayout {
            columns: page.width < 605 ? 1 : 2
            columnSpacing: 14
            rowSpacing: 14
            AetherContentPanel {
                objectName: "projectPanel"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                Layout.alignment: Qt.AlignTop
                title: qsTr("任务备注")
                description: page.stateModel.notes.trim() || qsTr("完成一段专注后，记下下一步要做的事。")
                alignment: [Qt.AlignLeft, Qt.AlignHCenter, Qt.AlignRight][alignTabs.currentIndex] ?? Qt.AlignLeft
                Rectangle {
                    Layout.fillWidth: true
                    Layout.minimumWidth: 0
                    implicitHeight: 82
                    color: AetherTheme.alpha(accent.value, strength.value)
                    radius: AetherTheme.controlRadius
                    AetherIcon {
                        visible: showMark.checked
                        anchors.centerIn: parent
                        width: 38
                        height: 38
                        path: "M5 12L10 17L19 7"
                        ink: AetherTheme.ink
                    }
                }
                actions: [
                    AetherButton {
                        objectName: "backToOverview"
                        text: qsTr("返回概览")
                        onClicked: sections.currentIndex = 0
                    }
                ]
            }
            AetherSidebar {
                objectName: "inspector"
                Layout.alignment: Qt.AlignTop | Qt.AlignLeft
                Layout.preferredHeight: 300
                expandedWidth: 252
                title: qsTr("外观")
                AetherFormField {
                    label: qsTr("内容对齐")
                    AetherTabs {
                        id: alignTabs
                        objectName: "panelAlignment"
                        Layout.fillWidth: true
                        Layout.minimumWidth: 0
                        labels: [qsTr("居左"), qsTr("居中"), qsTr("居右")]
                        Accessible.name: qsTr("内容对齐")
                    }
                }
                AetherFormField {
                    label: qsTr("背景浓度")
                    AetherSlider {
                        id: strength
                        objectName: "previewAlpha"
                        Layout.fillWidth: true
                        Layout.minimumWidth: 0
                        from: .05
                        to: .65
                        value: .32
                        Accessible.name: qsTr("背景浓度")
                    }
                }
                AetherFormField {
                    label: qsTr("背景色")
                    AetherColorPicker {
                        id: accent
                        Layout.fillWidth: true
                        Layout.minimumWidth: 0
                        value: page.stateModel.sampleColor
                        onEdited: colorValue => page.stateModel.sampleColor = colorValue
                    }
                }
                AetherSwitch {
                    id: showMark
                    objectName: "previewMark"
                    text: qsTr("显示图标")
                    checked: true
                }
            }
        }
    }
}
