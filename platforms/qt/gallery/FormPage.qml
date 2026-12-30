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
    property int draft: stateModel.minutes
    spacing: 18
    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("专注设置")
        caption: qsTr("调整时长会重置本轮计时")
        AetherFormField {
            label: qsTr("任务名称")
            hint: field.inputMethodComposing ? qsTr("输入法正在组字") : qsTr("已输入 %1 / 80").arg(field.length)
            AetherTextField {
                id: field
                objectName: "nameField"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                text: page.stateModel.task
                Accessible.name: qsTr("任务名称")
                placeholderText: qsTr("试试中文输入、选中和粘贴")
                maximumLength: 80
                onTextEdited: page.stateModel.task = text
            }
        }
        Basic.ScrollView {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Layout.preferredHeight: 96
            contentWidth: availableWidth
            clip: true
            AetherTextArea {
                objectName: "taskNotes"
                placeholderText: qsTr("添加多行备注…")
                Accessible.name: qsTr("任务备注")
                text: page.stateModel.notes
                onTextChanged: if (activeFocus) page.stateModel.notes = text
            }
        }
        RowLayout {
            Layout.fillWidth: true
            Text {
                Layout.fillWidth: true
                text: qsTr("专注时长（分钟）")
                color: AetherTheme.ink
            }
            AetherInputNumber {
                objectName: "durationNumber"
                Layout.preferredWidth: 140
                from: 5
                to: 60
                value: page.draft
                Accessible.name: qsTr("专注分钟数")
                onValueModified: page.draft = value
            }
        }
        AetherSlider {
            objectName: "durationSlider"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            from: 5
            to: 60
            stepSize: 1
            snapMode: AetherSlider.SnapAlways
            value: page.draft
            Accessible.name: qsTr("调整专注时长")
            onMoved: page.draft = Math.round(value)
        }
        AetherActionGroup {
            objectName: "formActions"
            alignment: Qt.AlignLeft
            spacing: 12
            AetherButton {
                text: qsTr("应用时长")
                variant: AetherButton.Primary
                enabled: page.draft !== page.stateModel.minutes
                onClicked: {
                    page.stateModel.minutes = page.draft
                    page.stateModel.mode = 0
                    page.stateModel.reset()
                }
            }
            AetherButton {
                text: qsTr("清空名称")
                enabled: field.length > 0
                onClicked: {
                    page.stateModel.task = ""
                    field.forceActiveFocus()
                }
            }
        }
    }
    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("本轮任务")
        caption: qsTr("与基础控件页同步")
        Text {
            Layout.fillWidth: true
            text: page.stateModel.task.trim() || qsTr("未命名任务")
            textFormat: Text.PlainText
            wrapMode: Text.Wrap
            font.pixelSize: 20
            color: AetherTheme.ink
        }
        Text {
            text: qsTr("剩余 %1").arg(page.stateModel.display)
            color: AetherTheme.primary
            font.pixelSize: 16
        }
    }
}
