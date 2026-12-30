// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts
import Aether.UI

ColumnLayout {
    id: page
    required property Session stateModel
    spacing: 16

    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("活动安排")
        caption: qsTr("在本次会话中保留")
        AetherFormField {
            label: qsTr("所在城市")
            orientation: Qt.Horizontal
            AetherComboBox {
                id: city
                objectName: "city"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                Accessible.name: qsTr("所在城市")
                placeholderText: qsTr("搜索城市…")
                model: [
                    {text: "杭州", keywords: "hangzhou hz"},
                    {text: "南京", keywords: "nanjing nj"},
                    {text: "上海", keywords: "shanghai sh"},
                    {text: "北京", keywords: "beijing bj"},
                    {text: "苏州", keywords: "suzhou sz", enabled: false},
                    {text: "成都", keywords: "chengdu cd"}
                ]
                currentIndex: page.stateModel.city
                onActivated: index => page.stateModel.city = index
            }
        }
        AetherFormField {
            label: qsTr("任务标签")
            mandatory: true
            orientation: Qt.Horizontal
            error: tags.selectedIndexes.length ? "" : qsTr("请至少选择一个标签")
            AetherMultiSelect {
                id: tags
                objectName: "tags"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                Accessible.name: qsTr("任务标签")
                invalid: !selectedIndexes.length
                model: [qsTr("设计"), qsTr("开发"), qsTr("测试"), qsTr("文档"), qsTr("动效")]
                selectedIndexes: page.stateModel.tags
                onEdited: indexes => page.stateModel.tags = indexes
            }
        }
        GridLayout {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            columns: page.width < 620 ? 1 : 2
            columnSpacing: 18
            rowSpacing: 14
            AetherFormField {
                label: qsTr("开始日期")
                AetherDatePicker {
                    id: datePicker
                    objectName: "scheduledDate"
                    Layout.fillWidth: true
                    Layout.minimumWidth: 0
                    value: page.stateModel.scheduledDate
                    minimumDate: new Date(2024, 0, 1)
                    maximumDate: new Date(2035, 11, 31)
                    Accessible.name: qsTr("开始日期 %1").arg(text)
                    onEdited: day => page.stateModel.scheduledDate = day
                }
            }
            AetherFormField {
                label: qsTr("开始时间")
                AetherTimePicker {
                    id: timePicker
                    objectName: "scheduledTime"
                    Layout.fillWidth: true
                    Layout.minimumWidth: 0
                    value: page.stateModel.scheduledTime
                    minimum: 8 * 3600
                    maximum: 21 * 3600
                    stepSize: 15 * 60
                    Accessible.name: qsTr("开始时间 %1").arg(text)
                    onEdited: seconds => page.stateModel.scheduledTime = seconds
                }
            }
        }
        AetherSwitchGroup {
            objectName: "reminders"
            Accessible.name: qsTr("提醒设置")
            AetherSwitch {
                id: reminders
                objectName: "enableReminder"
                text: qsTr("开始前提醒")
                checked: page.stateModel.remind
                onToggled: page.stateModel.remind = checked
            }
            AetherSwitch {
                id: weekly
                text: qsTr("每周重复")
                checked: page.stateModel.repeatWeekly
                onToggled: page.stateModel.repeatWeekly = checked
            }
        }
    }
    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("计划预览")
        caption: qsTr("示例不会创建系统提醒")
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            text: qsTr("%1  ·  %2  %3").arg(city.display).arg(datePicker.text).arg(timePicker.text)
            wrapMode: Text.Wrap
            font.pixelSize: 21
            font.bold: true
            color: AetherTheme.primary
        }
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            text: [
                tags.selectedIndexes.map(i => tags.model[i]).join("、") || qsTr("未选择标签"),
                reminders.checked ? qsTr("提前提醒") : qsTr("不提醒"),
                weekly.checked ? qsTr("每周重复") : qsTr("仅一次")
            ].join("  ·  ")
            wrapMode: Text.Wrap
            color: AetherTheme.muted
        }
    }
}
