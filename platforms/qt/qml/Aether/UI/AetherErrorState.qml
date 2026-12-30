// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick

AetherEmptyState {
    title: qsTr("加载失败")
    tone: "danger"
    glyph: "M12 3L22 21H2Z M12 9V13 M12 17V17.5"
    actionText: qsTr("重试")
    Accessible.role: Accessible.AlertMessage
    Accessible.name: title + " " + description
}
