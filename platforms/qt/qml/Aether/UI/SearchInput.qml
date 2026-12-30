// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Templates as T
import QtQuick.Controls.Basic as Basic

AetherTextField {
    id: field
    required property var model
    property var marked: []
    property bool multiple: false
    property string display
    property string query
    readonly property bool expanded: popup.visible
    signal picked(int index)
    signal eraseLast()
    rightPadding: height + 2
    implicitWidth: 220
    Accessible.role: Accessible.ComboBox

    function label(index: int): string {
        const option = model[index]
        return typeof option === "string" ? option : option?.text ?? ""
    }
    function available(index: int): bool {
        return index >= 0 && index < model.length && model[index].enabled !== false
    }
    readonly property var matches: {
        const term = query.trim().toLowerCase()
        const result = []
        for (let i = 0; i < model.length; ++i) {
            if (!term || (label(i) + " " + (model[i].keywords ?? "")).toLowerCase().includes(term))
                result.push(i)
        }
        return result
    }
    function move(direction: int, start: int): void {
        for (let n = 1; n <= matches.length; ++n) {
            const pos = (start + n * direction + matches.length) % matches.length
            if (available(matches[pos])) {
                results.currentIndex = pos
                results.positionViewAtIndex(pos, ListView.Contain)
                return
            }
        }
        results.currentIndex = -1
    }
    function reveal(): void {
        if (!enabled || !visible) return
        forceActiveFocus()
        if (!expanded) {
            // Keep the committed label separate from the text used for filtering.
            if (!query) text = ""
            popup.open()
        }
        const initial = query ? -1 : matches.indexOf(marked[0])
        move(1, initial < 0 ? -1 : initial - 1)
    }
    function choose(index: int): void {
        if (!available(index)) return
        field.picked(index)
        if (multiple) {
            query = ""
            clear()
            forceActiveFocus()
            results.currentIndex = index
        } else popup.close()
    }
    function restore(): void {
        query = ""
        text = display
        deselect()
        cursorPosition = 0
    }
    onDisplayChanged: if (!expanded) restore()
    Component.onCompleted: restore()
    onActiveFocusChanged: {
        if (!activeFocus) popup.close()
        else if (!expanded) selectAll()
    }
    onTextEdited: {
        query = text
        reveal()
    }
    TapHandler {
        onTapped: point => {
            if (point.position.x >= field.width - field.rightPadding) return
            if (!field.expanded) {
                field.reveal()
                field.selectAll()
            }
        }
    }
    Keys.onPressed: event => {
        if (inputMethodComposing) return
        if ([Qt.Key_Down, Qt.Key_Up].includes(event.key)) {
            if (!expanded) {
                reveal()
                selectAll()
            } else move(event.key === Qt.Key_Down ? 1 : -1, results.currentIndex)
        } else if (event.key === Qt.Key_Escape && expanded) {
            popup.close()
        } else if ([Qt.Key_Return, Qt.Key_Enter].includes(event.key)) {
            if (!expanded) reveal()
            else if (results.currentIndex >= 0) choose(matches[results.currentIndex])
        } else if (event.key === Qt.Key_Backspace && multiple && !length) {
            eraseLast()
        } else return
        event.accepted = true
    }
    AetherButton {
        anchors.right: parent.right
        anchors.verticalCenter: parent.verticalCenter
        focusPolicy: Qt.NoFocus
        variant: AetherButton.Quiet
        glyph: field.expanded ? "M6 15L12 9L18 15" : "M6 9L12 15L18 9"
        Accessible.name: field.expanded ? qsTr("收起选项") : qsTr("展开选项")
        onClicked: {
            if (field.expanded) popup.close()
            else {
                field.reveal()
                field.selectAll()
            }
        }
    }
    T.Popup {
        id: popup
        enter: Transition { NumberAnimation { property: "opacity"; from: 0; to: 1; duration: AetherTheme.fast } }
        y: field.height + 5
        margins: 8
        width: field.width
        padding: 6
        height: Math.min(5, Math.max(1, field.matches.length)) * AetherTheme.metrics.controlHeight + padding * 2
        closePolicy: T.Popup.CloseOnEscape | T.Popup.CloseOnPressOutsideParent
        onClosed: field.restore()
        background: AetherSurface { surface: "solid"; radius: AetherTheme.controlRadius }
        contentItem: ListView {
            id: results
            objectName: field.objectName + "-results"
            clip: true
            model: field.matches
            highlightMoveDuration: 0
            boundsBehavior: Flickable.StopAtBounds
            Basic.ScrollBar.vertical: AetherScrollBar {}
            delegate: AetherListItem {
                required property int modelData
                objectName: field.objectName + "-choice-" + modelData
                height: AetherTheme.metrics.controlHeight
                width: results.width - (results.contentHeight > results.height ? 10 : 0)
                enabled: field.available(modelData)
                text: field.label(modelData)
                glyph: field.marked.includes(modelData) ? "M4 12L10 18L20 6" : ""
                highlighted: ListView.isCurrentItem
                focusPolicy: Qt.NoFocus
                onClicked: field.choose(modelData)
            }
            Text {
                anchors.centerIn: parent
                visible: !results.count
                text: qsTr("没有匹配项")
                color: AetherTheme.muted
            }
        }
    }
}
