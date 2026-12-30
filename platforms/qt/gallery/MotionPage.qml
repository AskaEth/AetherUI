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
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("视图切换")
        caption: "AetherView"
        AetherTabs {
            id: tabs
            objectName: "motionTabs"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            labels: [qsTr("雾蓝"), qsTr("鸢尾"), qsTr("浅粉")]
            Accessible.name: qsTr("切换示例")
        }
        AetherView {
            Layout.fillWidth: true
            Layout.preferredHeight: 230
            page: [mist, iris, peach][tabs.currentIndex] ?? null
        }
        Text {
            Layout.fillWidth: true
            text: qsTr("退场 %1 ms   /   入场 %2 ms").arg(AetherTheme.exit).arg(AetherTheme.enter)
            color: AetherTheme.muted
        }
        AetherSwitch {
            text: qsTr("减少动效")
            checked: AetherTheme.reducedMotion
            onToggled: AetherTheme.reducedMotion = checked
        }
    }
    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("动态内容")
        caption: "AetherMotion"
        AetherActionGroup {
            alignment: Qt.AlignLeft
            AetherButton {
                objectName: "replayMotion"
                text: qsTr("依次进入")
                variant: AetherButton.Primary
                onClicked: {
                    for (let i = 0; i < samples.count; ++i) (samples.itemAt(i) as AetherMotion).enter()
                }
            }
            AetherButton {
                objectName: "hideMotion"
                text: qsTr("全部退出")
                onClicked: {
                    for (let i = 0; i < samples.count; ++i) (samples.itemAt(i) as AetherMotion).exit()
                }
            }
        }
        Repeater {
            id: samples
            model: [qsTr("淡入"), qsTr("上移"), qsTr("缩放")]
            AetherMotion {
                id: example
                required property int index
                required property string modelData
                objectName: "motionExample-" + index
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                effect: index
                delay: index * 70
                onRemoved: notice.show(qsTr("已移除“%1”").arg(modelData))
                AetherButton {
                    objectName: "removeExample-" + example.index
                    Layout.fillWidth: true
                    Layout.minimumWidth: 0
                    text: qsTr("%1  ·  点击移除").arg(example.modelData)
                    onClicked: example.remove()
                }
            }
        }
    }
    AetherToast { id: notice }
    component Scene: Rectangle {
        required property string label
        radius: AetherTheme.panelRadius
        Text {
            anchors.centerIn: parent
            text: parent.label
            color: AetherTheme.ink
            font.pixelSize: AetherTheme.type.pageTitle.size
            font.bold: true
        }
    }
    Component { id: mist; Scene { color: AetherTheme.mist; label: "Mist" } }
    Component { id: iris; Scene { color: AetherTheme.iris; label: "Iris" } }
    Component { id: peach; Scene { color: AetherTheme.peach; label: "Peach" } }
}
