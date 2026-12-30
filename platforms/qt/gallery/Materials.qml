// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts
import Aether.UI

ColumnLayout {
    id: page
    spacing: 18
    Section {
        title: qsTr("表面")
        caption: "Surface"
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        AetherTabs {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            readonly property var modes: AetherTheme.tokens.surfaceModes.values
            labels: [qsTr("纯色"), qsTr("云母"), qsTr("磨砂"), qsTr("高透")]
            currentIndex: modes.indexOf(AetherTheme.surface)
            Accessible.name: qsTr("容器材质")
            onCurrentIndexChanged: if (currentIndex >= 0) AetherTheme.surface = modes[currentIndex]
        }
        Item {
            Layout.fillWidth: true
            Layout.preferredHeight: 218
            Rectangle {
                id: tiles
                anchors.fill: parent
                color: AetherTheme.soft
                radius: AetherTheme.controlRadius
                Terrace { anchors.fill: parent }
            }
            AetherSurface {
                id: pane
                objectName: "surfacePreview"
                anchors.centerIn: parent
                width: Math.min(parent.width, 280)
                height: 128
                backdrop: tiles
                sampleRect: Qt.rect(x, y, width, height)
                Column {
                    anchors.centerIn: parent
                    spacing: 8
                    Text {
                        anchors.horizontalCenter: parent.horizontalCenter
                        text: pane.opaque ? qsTr("纯色") : pane.material.label.zh
                        color: AetherTheme.ink
                        font.pixelSize: 22
                        font.bold: true
                    }
                    Text {
                        anchors.horizontalCenter: parent.horizontalCenter
                        color: AetherTheme.muted
                        font.pixelSize: 13
                        text: !pane.accelerated && pane.material.blur > 0 ? qsTr("软件渲染 · 实色回退")
                            : qsTr("背景模糊 %1  ·  填充 %2%").arg(pane.material.blur)
                                .arg(Math.round(pane.material.opacity[AetherTheme.tone] * 100))
                    }
                }
            }
        }
        RowLayout {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            AetherSwitch {
                text: qsTr("降低透明度")
                checked: AetherTheme.reducedTransparency
                onToggled: AetherTheme.reducedTransparency = checked
            }
            Item { Layout.fillWidth: true }
            AetherBadge {
                objectName: "renderBackend"
                Layout.minimumWidth: 0
                Accessible.name: qsTr("渲染后端 %1").arg(text)
                text: {
                    switch (GraphicsInfo.api) {
                    case GraphicsInfo.Software: return qsTr("软件渲染")
                    case GraphicsInfo.OpenGL: return "OpenGL"
                    case GraphicsInfo.Vulkan: return "Vulkan"
                    case GraphicsInfo.Metal: return "Metal"
                    case GraphicsInfo.Direct3D11: return "Direct3D 11"
                    case GraphicsInfo.Direct3D12: return "Direct3D 12"
                    default: return qsTr("未知后端")
                    }
                }
            }
        }
    }
    Section {
        title: qsTr("主题色卡")
        caption: "Palette"
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        Flow {
            Layout.fillWidth: true
            Layout.preferredHeight: implicitHeight
            spacing: 10
            Repeater {
                model: AetherTheme.palettes
                AetherButton {
                    id: swatch
                    objectName: "palette-" + modelData
                    required property string modelData
                    readonly property var paletteData: AetherTheme.tokens.palettes[modelData]
                    width: 132
                    height: 78
                    text: paletteData.label
                    checked: AetherTheme.paletteName === modelData
                    onClicked: AetherTheme.paletteName = modelData
                    contentItem: Column {
                        spacing: 6
                        Row {
                            anchors.horizontalCenter: parent.horizontalCenter
                            spacing: 3
                            Repeater {
                                model: ["mist", "iris", "peach", "primary"]
                                Rectangle {
                                    required property string modelData
                                    width: 21
                                    height: 26
                                    radius: AetherTheme.microRadius
                                    color: swatch.paletteData[AetherTheme.tone][modelData]
                                }
                            }
                        }
                        Text {
                            anchors.horizontalCenter: parent.horizontalCenter
                            text: swatch.text
                            color: AetherTheme.ink
                            font.bold: swatch.checked
                            font.pixelSize: 14
                        }
                    }
                }
            }
        }
    }
}
