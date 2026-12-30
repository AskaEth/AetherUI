// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts

ColumnLayout {
    id: multi
    required property var model
    property var selectedIndexes: []
    property alias placeholderText: editor.placeholderText
    property alias invalid: editor.invalid
    signal edited(var indexes)
    spacing: 7
    function toggle(index: int): void {
        if (!enabled || !editor.available(index)) return
        selectedIndexes = selectedIndexes.includes(index)
            ? selectedIndexes.filter(i => i !== index) : selectedIndexes.concat([index])
        edited(selectedIndexes)
    }
    SearchInput {
        id: editor
        objectName: multi.objectName + "-input"
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        multiple: true
        model: multi.model
        marked: multi.selectedIndexes
        placeholderText: qsTr("添加标签…")
        Accessible.name: multi.Accessible.name
        onPicked: index => multi.toggle(index)
        onEraseLast: {
            for (let i = marked.length - 1; i >= 0; --i) {
                if (available(marked[i])) {
                    multi.toggle(marked[i])
                    break
                }
            }
        }
    }
    Flow {
        id: chips
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        spacing: 6
        visible: multi.selectedIndexes.length > 0
        Repeater {
            model: multi.selectedIndexes
            AetherButton {
                required property int modelData
                objectName: multi.objectName + "-tag-" + modelData
                text: editor.label(modelData)
                visible: !!text
                width: Math.min(implicitWidth, chips.width)
                enabled: editor.available(modelData)
                glyph: enabled ? "M7 7L17 17 M7 17L17 7" : ""
                Accessible.name: enabled ? qsTr("移除 %1").arg(text) : text
                padding: 10
                onClicked: {
                    editor.forceActiveFocus()
                    multi.toggle(modelData)
                }
            }
        }
    }
}
