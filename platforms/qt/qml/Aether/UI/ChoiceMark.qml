// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Templates as T

Rectangle {
    id: mark
    required property T.AbstractButton control
    property bool radio: false
    property bool partial: false
    readonly property bool active: control.checked || partial
    implicitWidth: 21
    implicitHeight: 21
    x: control.mirrored ? control.width - width : 0
    y: (control.height - height) / 2
    radius: radio ? width / 2 : AetherTheme.radius(6, "micro")
    color: active ? AetherTheme.primary : AetherTheme.alpha(AetherTheme.primary, control.hovered ? .26 : .14)
    Behavior on color { ColorAnimation { duration: AetherTheme.fast } }
    Rectangle {
        visible: mark.radio && mark.active
        width: 9
        height: 9
        radius: 5
        anchors.centerIn: parent
        color: AetherTheme.primaryInk
    }
    AetherIcon {
        anchors.centerIn: parent
        visible: !mark.radio && mark.active
        path: mark.partial ? "M6 12H18" : "M5 12L10 17L19 7"
        ink: AetherTheme.primaryInk
    }
}
