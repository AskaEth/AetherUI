// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick

Item {
    id: ring
    property bool running: true
    implicitWidth: 30
    implicitHeight: 30
    Accessible.role: Accessible.ProgressBar
    Accessible.name: qsTr("加载中")
    Item {
        anchors.fill: parent
        RotationAnimator on rotation {
            running: ring.running && ring.visible && !AetherTheme.reducedMotion
            from: 0
            to: 360
            duration: 1000
            loops: Animation.Infinite
        }
        Repeater {
            model: 10
            Item {
                required property int index
                anchors.fill: parent
                rotation: index * 36
                opacity: .18 + index * .09
                Rectangle {
                    anchors.horizontalCenter: parent.horizontalCenter
                    width: Math.min(ring.width, ring.height) * .115
                    height: width * 2
                    radius: width / 2
                    color: AetherTheme.primary
                }
            }
        }
    }
}
