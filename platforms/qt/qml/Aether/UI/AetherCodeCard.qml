// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts
import QtQuick.Controls.Basic as Basic

AetherCard {
    id: card
    property string title
    property string language
    required property string code
    property bool lineNumbers: true
    property bool wrap: true
    property int maximumHeight: 320
    signal copied()
    padding: 14

    function copy(): void {
        const first = source.selectionStart
        const last = source.selectionEnd
        source.selectAll()
        source.copy()
        source.select(first, last)
        copied()
    }
    function highlight(): void {
        if (source) AetherPlatform.highlightCode(source.textDocument, language,
            AetherTheme.primary, AetherTheme.colors.success, AetherTheme.muted)
    }
    Component.onCompleted: highlight()
    onLanguageChanged: Qt.callLater(highlight)
    Connections {
        target: AetherTheme
        function onColorsChanged() { card.highlight() }
    }
    contentItem: ColumnLayout {
        spacing: 10
        RowLayout {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Text {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                text: card.title || card.language
                textFormat: Text.PlainText
                elide: Text.ElideMiddle
                font.pixelSize: 16
                font.bold: true
                color: AetherTheme.ink
            }
            AetherButton {
                objectName: card.objectName + "-wrap"
                glyph: "M4 6H20 M4 11H16A4 4 0 0 1 16 19H10 M13 16L10 19L13 22 M4 16H6"
                Accessible.name: qsTr("自动换行")
                checked: card.wrap
                variant: AetherButton.Quiet
                onClicked: card.wrap = !card.wrap
            }
            AetherButton {
                objectName: card.objectName + "-copy"
                text: feedback.running ? qsTr("已复制") : qsTr("复制")
                enabled: !!card.code
                onClicked: { card.copy(); feedback.restart() }
                Timer { id: feedback; interval: 1500 }
            }
        }
        Rectangle {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Layout.preferredHeight: Math.max(68, Math.min(card.maximumHeight, source.contentHeight + 36))
            color: AetherTheme.soft
            radius: AetherTheme.controlRadius
            Flickable {
                id: viewport
                anchors.fill: parent
                anchors.margins: 8
                boundsBehavior: Flickable.StopAtBounds
                clip: true
                contentWidth: card.wrap ? width : Math.max(width, source.x + source.contentWidth + 14)
                contentHeight: Math.max(height, source.contentHeight + 16)
                Basic.ScrollBar.vertical: AetherScrollBar {}
                Basic.ScrollBar.horizontal: AetherScrollBar {}
                TextEdit {
                    id: source
                    objectName: card.objectName + "-source"
                    x: card.lineNumbers ? 46 : 6
                    y: 6
                    width: Math.max(1, viewport.width - x - 12)
                    text: card.code
                    textFormat: TextEdit.PlainText
                    wrapMode: card.wrap ? TextEdit.Wrap : TextEdit.NoWrap
                    readOnly: true
                    activeFocusOnTab: true
                    selectByMouse: true
                    font.family: "monospace"
                    font.pixelSize: 14
                    color: AetherTheme.ink
                    selectionColor: AetherTheme.primary
                    selectedTextColor: AetherTheme.primaryInk
                    Accessible.name: card.title || card.language
                    Keys.onPressed: event => {
                        if (event.key === Qt.Key_PageDown || event.key === Qt.Key_PageUp) {
                            const next = viewport.contentY + (event.key === Qt.Key_PageUp ? -1 : 1) * viewport.height
                            viewport.contentY = Math.min(viewport.contentHeight - viewport.height, Math.max(0, next))
                            event.accepted = true
                        }
                    }
                }
                Repeater {
                    model: {
                        if (!card.lineNumbers) return []
                        const offsets = [0]
                        for (let i = 0; i < card.code.length; ++i)
                            if (card.code[i] === "\n") offsets.push(i + 1)
                        return offsets
                    }
                    Text {
                        required property int index
                        required property int modelData
                        width: 32
                        y: {
                            // Re-evaluate wrapped line positions after each layout change.
                            if (source.width <= 0 || source.contentHeight <= 0 || modelData > source.length) return 0
                            return source.y + source.positionToRectangle(modelData).y
                        }
                        horizontalAlignment: Text.AlignRight
                        text: String(index + 1)
                        color: AetherTheme.muted
                        font: source.font
                        Accessible.ignored: true
                    }
                }
            }
            AetherFocus { visible: source.activeFocus }
        }
    }
}
