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
    spacing: 18

    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("任务分类")
        caption: qsTr("下拉选择与单选")
        AetherSelect {
            id: category
            objectName: "categorySelect"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            model: page.stateModel.categories
            currentIndex: page.stateModel.category
            Accessible.name: qsTr("分类")
            onActivated: index => page.stateModel.category = index
        }
        Text {
            text: qsTr("优先级")
            color: AetherTheme.muted
        }
        RowLayout {
            spacing: 24
            Repeater {
                model: page.stateModel.priorities
                AetherRadioButton {
                    required property int index
                    required property string modelData
                    objectName: "priority-" + index
                    text: modelData
                    checked: index === page.stateModel.priority
                    onClicked: page.stateModel.priority = index
                }
            }
        }
    }

    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("重复日期")
        caption: qsTr("全选、部分选中与取消")
        AetherCheckBox {
            objectName: "allDays"
            text: qsTr("每天")
            tristate: true
            checkState: page.stateModel.weekdays === 127 ? Qt.Checked
                : page.stateModel.weekdays ? Qt.PartiallyChecked : Qt.Unchecked
            nextCheckState: () => checkState === Qt.Checked ? Qt.Unchecked : Qt.Checked
            onClicked: page.stateModel.weekdays = checked ? 127 : 0
        }
        GridLayout {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            columns: width >= 590 ? 7 : width >= 340 ? 4 : 3
            columnSpacing: 10
            rowSpacing: 4
            Repeater {
                model: page.stateModel.days
                AetherCheckBox {
                    required property int index
                    required property string modelData
                    objectName: "day-" + index
                    Layout.fillWidth: true
                    text: modelData
                    checked: Boolean(page.stateModel.weekdays & (1 << index))
                    onClicked: page.stateModel.weekdays ^= 1 << index
                }
            }
        }
        AetherAlert {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            text: qsTr("%1 · %2优先级 · %3").arg(category.currentText)
                .arg(page.stateModel.priorities[page.stateModel.priority]).arg(page.stateModel.schedule)
        }
    }
}
