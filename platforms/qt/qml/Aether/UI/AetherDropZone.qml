// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Dialogs
import QtQuick.Layouts

AetherCard {
    id: zone
    property bool multiple: true
    property list<string> extensions
    property list<url> files
    property string error
    signal accepted()
    signal cleared()
    signal rejected(string reason)
    function choose(urls: list<url>): bool {
        if (!enabled || !urls.length) return false
        error = ""
        if (!multiple && urls.length > 1) error = qsTr("每次请选择一个文件")
        for (const url of urls) {
            const name = AetherPlatform.localName(url)
            if (!name || (extensions.length && !extensions.some(ext =>
                    name.toLowerCase().endsWith("." + ext.toLowerCase())))) {
                error = qsTr("请选择支持的本地文件")
                break
            }
        }
        if (error) {
            rejected(error)
            return false
        }
        files = urls
        accepted()
        return true
    }
    padding: 12
    contentItem: ColumnLayout {
        spacing: 8
        AetherButton {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            text: area.containsDrag ? qsTr("松开以添加文件") : qsTr("拖入文件或点击选择")
            glyph: "M12 16V3M6 9L12 3L18 9M4 15V21H20V15"
            variant: area.containsDrag ? AetherButton.Primary : AetherButton.Neutral
            onClicked: dialog.open()
        }
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            visible: !!text
            text: zone.error || zone.files.map(url => AetherPlatform.localName(url)).join(" · ")
            textFormat: Text.PlainText
            maximumLineCount: 3
            elide: Text.ElideRight
            wrapMode: Text.Wrap
            color: zone.error ? AetherTheme.colors.danger : AetherTheme.muted
        }
        AetherButton {
            objectName: "clearFiles"
            text: qsTr("清除")
            visible: zone.files.length > 0 || !!zone.error
            variant: AetherButton.Quiet
            onClicked: { zone.files = []; zone.error = ""; zone.cleared() }
        }
    }
    DropArea {
        id: area
        parent: zone
        anchors.fill: parent
        onEntered: drag => drag.accepted = zone.enabled && drag.hasUrls
        onDropped: drop => {
            if (zone.choose(drop.urls)) drop.accept(Qt.CopyAction)
            else drop.accepted = false
        }
    }
    FileDialog {
        id: dialog
        title: qsTr("选择文件")
        fileMode: zone.multiple ? FileDialog.OpenFiles : FileDialog.OpenFile
        nameFilters: zone.extensions.length
            ? [qsTr("支持的文件 (%1)").arg(zone.extensions.map(ext => "*." + ext).join(" "))] : []
        onAccepted: zone.choose(selectedFiles)
    }
}
