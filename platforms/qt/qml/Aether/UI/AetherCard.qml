// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Templates as T

T.Pane {
    id: card
    property bool container: AetherTheme.containers
    property string surface: AetherTheme.surface
    property Item backdrop: null
    property rect sampleRect: Qt.rect(0, 0, width, height)
    padding: AetherTheme.metrics.cardPadding
    implicitWidth: implicitContentWidth + leftPadding + rightPadding
    implicitHeight: implicitContentHeight + topPadding + bottomPadding
    background: AetherSurface {
        visible: card.container
        surface: card.surface
        backdrop: card.container ? card.backdrop : null
        sampleRect: card.sampleRect
    }
}
