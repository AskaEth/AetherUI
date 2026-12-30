// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Templates as T

T.CheckBox {
    id: option
    implicitWidth: leftPadding + implicitContentWidth + rightPadding
    implicitHeight: Math.max(AetherTheme.metrics.controlHeight, implicitContentHeight + 8)
    leftPadding: mirrored ? 0 : indicator.width + (text ? 10 : 0)
    rightPadding: mirrored ? indicator.width + (text ? 10 : 0) : 0
    font.pixelSize: AetherTheme.type.control.size
    focusPolicy: Qt.StrongFocus
    hoverEnabled: true
    opacity: enabled ? 1 : .46
    indicator: ChoiceMark {
        control: option
        partial: option.checkState === Qt.PartiallyChecked
    }
    contentItem: ChoiceLabel { control: option }
    background: AetherFocus { visible: option.visualFocus }
}
