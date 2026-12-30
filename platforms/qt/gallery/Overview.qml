// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts
import Aether.UI

ColumnLayout {
    id: page
    required property Session stateModel
    readonly property bool wide: width >= 684
    spacing: 18
    AetherCard {
        id: hero
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        Layout.preferredHeight: 230
        padding: width < 500 ? 18 : 26
        container: true
        contentItem: Item {
            Terrace {
                anchors.right: parent.right
                width: Math.min(510, parent.width - 240)
                height: parent.height + 36
                anchors.verticalCenter: parent.verticalCenter
                visible: parent.width > 456
            }
            ColumnLayout {
                anchors.verticalCenter: parent.verticalCenter
                spacing: 10
                AetherTabs {
                    id: timerMode
                    objectName: "timerMode"
                    labels: [qsTr("专注"), qsTr("短休息"), qsTr("长休息")]
                    Layout.preferredWidth: Math.min(hero.availableWidth, 248)
                    currentIndex: page.stateModel.mode
                    Accessible.name: qsTr("计时模式")
                    onCurrentIndexChanged: {
                        if (currentIndex < 0 || currentIndex === page.stateModel.mode) return
                        page.stateModel.mode = currentIndex
                        page.stateModel.reset()
                    }
                }
                Text {
                    text: page.stateModel.display
                    font.pixelSize: 54
                    font.weight: Font.DemiBold
                    color: AetherTheme.ink
                    font.letterSpacing: 1
                }
                RowLayout {
                    spacing: 10
                    AetherButton {
                        objectName: "startTimer"
                        variant: AetherButton.Primary
                        text: page.stateModel.running ? qsTr("暂停") : page.stateModel.remaining < page.stateModel.duration
                              && page.stateModel.remaining > 0 ? qsTr("继续")
                              : timerMode.currentIndex === 0 ? qsTr("开始专注") : qsTr("开始休息")
                        glyph: page.stateModel.running ? "M8 5V19 M16 5V19" : "M7 4L19 12L7 20Z"
                        onClicked: page.stateModel.toggle()
                    }
                    AetherButton {
                        glyph: "M3 10A9 9 0 1 1 5 18 M3 4V10H9"
                        Accessible.name: qsTr("重置计时")
                        onClicked: page.stateModel.reset()
                    }
                }
            }
        }
    }

    GridLayout {
        Layout.fillWidth: true
        columns: page.wide ? 2 : 1
        columnSpacing: 18
        rowSpacing: 18
        Section {
            Layout.fillWidth: true
            Layout.preferredWidth: 1
            Layout.minimumWidth: 0
            Layout.fillHeight: true
            title: qsTr("按钮")
            caption: "Button"
            RowLayout {
                spacing: 10
                AetherButton {
                    id: star
                    checkable: true
                    variant: AetherButton.Primary
                    text: checked ? qsTr("已收藏") : qsTr("收藏")
                    glyph: "M12 3L15 9L22 10L17 15L18 22L12 19L6 22L7 15L2 10L9 9Z"
                }
                AetherButton {
                    text: qsTr("重置")
                    onClicked: star.checked = false
                }
                AetherButton {
                    visible: page.width > 390
                    text: qsTr("禁用")
                    enabled: false
                }
            }
        }
        Section {
            Layout.fillWidth: true
            Layout.preferredWidth: 1
            Layout.minimumWidth: 0
            Layout.fillHeight: true
            title: qsTr("开关")
            caption: "Switch"
            RowLayout {
                spacing: 18
                AetherSwitch {
                    text: qsTr("容器表面")
                    checked: AetherTheme.containers
                    onToggled: AetherTheme.containers = checked
                }
                AetherSwitch {
                    text: qsTr("减少动效")
                    checked: AetherTheme.reducedMotion
                    onToggled: AetherTheme.reducedMotion = checked
                }
            }
        }
        Section {
            Layout.fillWidth: true
            Layout.preferredWidth: 1
            Layout.minimumWidth: 0
            Layout.fillHeight: true
            title: qsTr("输入框")
            caption: "TextField"
            AetherTextField {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                objectName: "taskField"
                Accessible.name: qsTr("专注任务")
                placeholderText: qsTr("今天想专注做什么？")
                text: page.stateModel.task
                maximumLength: 80
                onTextEdited: page.stateModel.task = text
            }
        }
        Section {
            Layout.fillWidth: true
            Layout.preferredWidth: 1
            Layout.minimumWidth: 0
            Layout.fillHeight: true
            title: qsTr("滑块")
            caption: "Slider"
            RowLayout {
                Layout.fillWidth: true
                spacing: 16
                AetherSlider {
                    id: amount
                    Layout.fillWidth: true
                    Layout.minimumWidth: 0
                    Accessible.name: qsTr("百分比")
                    from: 0
                    to: 100
                    stepSize: 1
                    value: 65
                }
                Text {
                    text: amount.value + "%"
                    color: AetherTheme.primary
                    font.bold: true
                    Layout.preferredWidth: 46
                }
            }
        }
        Section {
            Layout.fillWidth: true
            Layout.preferredWidth: 1
            Layout.minimumWidth: 0
            Layout.fillHeight: true
            title: qsTr("标签页")
            caption: "Tabs"
            AetherTabs {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                labels: [qsTr("紧凑"), qsTr("舒适"), qsTr("宽松")]
                Accessible.name: qsTr("控件密度")
                readonly property var options: ["compact", "comfortable", "spacious"]
                currentIndex: options.indexOf(AetherTheme.density)
                onCurrentIndexChanged: if (currentIndex >= 0)
                    AetherTheme.density = options[currentIndex]
            }
        }
        Section {
            Layout.fillWidth: true
            Layout.preferredWidth: 1
            Layout.minimumWidth: 0
            Layout.fillHeight: true
            title: qsTr("进度条")
            caption: "ProgressBar"
            RowLayout {
                Layout.fillWidth: true
                Layout.preferredHeight: AetherTheme.metrics.controlHeight
                spacing: 16
                AetherProgressBar {
                    Layout.fillWidth: true
                    Layout.minimumWidth: 0
                    value: amount.position
                    Accessible.name: qsTr("滑块进度")
                }
                Text {
                    text: Math.round(amount.position * 100) + "%"
                    color: AetherTheme.primary
                    font.bold: true
                    Layout.preferredWidth: 46
                }
            }
        }
    }
}
