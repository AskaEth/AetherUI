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
        title: qsTr("工作区偏好")
        caption: qsTr("本次会话有效")
        GridLayout {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            columns: page.width < 500 ? 1 : 2
            rowSpacing: 10
            columnSpacing: 22
            Text { text: qsTr("示例色"); color: AetherTheme.ink }
            AetherColorPicker {
                objectName: "colorPicker"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                value: page.stateModel.sampleColor
                onEdited: colorValue => page.stateModel.sampleColor = colorValue
            }
            Text { text: qsTr("打开桌面命令面板"); color: AetherTheme.ink }
            AetherKeySequenceEdit {
                id: keys
                objectName: "shortcutInput"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                text: page.stateModel.commandSequence
                Accessible.name: qsTr("打开桌面命令面板")
                onRecorded: value => page.stateModel.commandSequence = value
            }
        }
    }
    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("本地文件")
        caption: qsTr("图片和 PDF，可多选")
        AetherDropZone {
            objectName: "localFiles"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            container: false
            padding: 0
            extensions: ["png", "jpg", "jpeg", "webp", "pdf"]
            files: page.stateModel.files
            onAccepted: page.stateModel.files = files
            onCleared: page.stateModel.files = []
        }
    }
    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("路径列表")
        caption: qsTr("仅编辑文本，不访问磁盘")
        AetherPathListEditor {
            objectName: "paths"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            items: page.stateModel.paths
            onEdited: paths => page.stateModel.paths = paths
        }
    }
    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("使用说明")
        caption: qsTr("折叠面板")
        AetherAccordion {
            objectName: "helpTopics"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            currentIndex: 0
            model: [
                {title: qsTr("如何编辑颜色？"), body: qsTr("点击色块，或输入三位、六位十六进制值后按回车。Esc 可还原。")},
                {title: qsTr("如何设置快捷键？"), body: qsTr("聚焦后按下组合键。退格清除，Esc 还原。在桌面控件页试用新快捷键。")},
                {title: qsTr("文件会上传吗？"), body: qsTr("画廊只显示文件名。关闭窗口后清空本次选择。")}
            ]
        }
    }
}
