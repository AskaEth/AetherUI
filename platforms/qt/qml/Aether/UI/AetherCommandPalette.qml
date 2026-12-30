// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts

AetherDialog {
    id: palette
    required property var commands
    signal triggered(string key)
    title: qsTr("搜索命令")
    readonly property var matches: {
        const terms = search.text.toLowerCase().trim().split(/\s+/)
        return commands.filter(item => {
            const words = (item.text + " " + (item.keywords ?? "")).toLowerCase()
            return item.enabled !== false && terms.every(term => words.includes(term))
        })
    }
    function execute(index: int): void {
        if (index < 0 || index >= matches.length || !visible) return
        const command = matches[index].key
        accept()
        triggered(command)
    }
    onAboutToShow: {
        search.clear()
        results.currentIndex = matches.length ? 0 : -1
    }
    contentItem: ColumnLayout {
        spacing: 12
        AetherTextField {
            id: search
            objectName: "commandSearch"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            focus: true
            placeholderText: qsTr("输入名称或关键词…")
            Accessible.name: palette.title
            onTextChanged: results.currentIndex = palette.matches.length ? 0 : -1
            onAccepted: palette.execute(results.currentIndex)
            Keys.onDownPressed: event => {
                if (inputMethodComposing) event.accepted = false
                else if (results.count) results.currentIndex = (results.currentIndex + 1) % results.count
            }
            Keys.onUpPressed: event => {
                if (inputMethodComposing) event.accepted = false
                else if (results.count) results.currentIndex = (results.currentIndex + results.count - 1) % results.count
            }
        }
        AetherList {
            id: results
            objectName: "commandResults"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            // Keep the search field stationary as the filtered list gets shorter.
            Layout.preferredHeight: Math.max(60, Math.min(240, palette.parent ? palette.parent.height - 190 : 240,
                (AetherTheme.metrics.controlHeight + spacing) * palette.commands.length))
            model: palette.matches
            onActivated: index => palette.execute(index)
            Text {
                anchors.centerIn: parent
                visible: !results.count
                text: qsTr("没有匹配的命令")
                color: AetherTheme.muted
            }
        }
    }
}
