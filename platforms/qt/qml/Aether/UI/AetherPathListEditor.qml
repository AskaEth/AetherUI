// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts

ColumnLayout {
    id: editor
    property list<string> items
    property string placeholderText: qsTr("输入路径…")
    property string emptyText: qsTr("暂无路径")
    property int editingIndex: -1
    property int removingIndex: -1
    property int arrivingIndex: -1
    signal edited(list<string> paths)
    spacing: 8

    function commitPaths(next: var): void {
        editingIndex = -1
        items = next
        edited(items)
    }
    function add(path: string): bool {
        if (!enabled || editingIndex >= 0 || !path.trim()) return false
        arrivingIndex = items.length
        commitPaths([...items, path.trim()])
        arrivingIndex = -1
        return true
    }
    function remove(index: int): void {
        if (!enabled || index < 0 || index >= items.length) return
        const next = [...items]
        next.splice(index, 1)
        commitPaths(next)
    }
    onItemsChanged: { editingIndex = -1; removingIndex = -1 }
    onEnabledChanged: if (!enabled) { editingIndex = -1; removingIndex = -1 }

    RowLayout {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        enabled: editor.editingIndex < 0 && editor.removingIndex < 0
        AetherTextField {
            id: input
            objectName: editor.objectName + "-input"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            placeholderText: editor.placeholderText
            Accessible.name: qsTr("新路径")
            onTextEdited: invalid = false
            onAccepted: appendPath()
            function appendPath(): void {
                invalid = !editor.add(text)
                if (!invalid) clear()
                forceActiveFocus()
            }
        }
        AetherButton {
            objectName: editor.objectName + "-add"
            text: qsTr("添加")
            variant: AetherButton.Primary
            onClicked: input.appendPath()
        }
    }
    Text {
        visible: input.invalid
        text: qsTr("路径不能为空")
        color: AetherTheme.colors.danger
        Accessible.role: Accessible.AlertMessage
    }
    Text {
        Layout.fillWidth: true
        objectName: editor.objectName + "-empty"
        visible: !editor.items.length
        textFormat: Text.PlainText
        text: editor.emptyText
        color: AetherTheme.muted
        padding: 12
        horizontalAlignment: Text.AlignHCenter
    }
    Repeater {
        model: editor.items.length
        AetherMotion {
            id: entry
            objectName: editor.objectName + "-row-" + index
            appear: index === editor.arrivingIndex
            shown: editor.removingIndex !== index
            onExited: if (editor.removingIndex === index) editor.remove(index)
            readonly property string modelData: editor.items[index] ?? ""
            required property int index
            readonly property bool editing: editor.editingIndex === index
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            enabled: editor.removingIndex < 0 && (editor.editingIndex < 0 || editing)
            function save(): void {
                const path = draft.text.trim()
                if (!path) {
                    draft.invalid = true
                    draft.forceActiveFocus()
                    return
                }
                const next = [...editor.items]
                next[index] = path
                editor.editingIndex = -1
                input.forceActiveFocus()
                editor.commitPaths(next)
            }
            function cancel(): void {
                editor.editingIndex = -1
                editButton.forceActiveFocus(Qt.TabFocusReason)
            }
            RowLayout {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                Text {
                    visible: !entry.editing
                    Layout.fillWidth: true
                    Layout.minimumWidth: 0
                    text: entry.modelData
                    textFormat: Text.PlainText
                    elide: Text.ElideMiddle
                    color: AetherTheme.ink
                }
                AetherTextField {
                    id: draft
                    objectName: editor.objectName + "-draft-" + entry.index
                    visible: entry.editing
                    Layout.fillWidth: true
                    Layout.minimumWidth: 0
                    Accessible.name: qsTr("编辑路径")
                    onTextEdited: invalid = false
                    onAccepted: entry.save()
                    Keys.onEscapePressed: entry.cancel()
                }
                AetherButton {
                    id: editButton
                    objectName: editor.objectName + "-edit-" + entry.index
                    glyph: entry.editing ? "M4 12L10 18L20 6" : "M4 16L16 4L20 8L8 20H4Z M14 6L18 10"
                    Accessible.name: entry.editing ? qsTr("保存路径") : qsTr("编辑 %1").arg(entry.modelData)
                    variant: entry.editing ? AetherButton.Primary : AetherButton.Neutral
                    onClicked: {
                        if (entry.editing) entry.save()
                        else {
                            editor.editingIndex = entry.index
                            draft.invalid = false
                            draft.text = entry.modelData
                            draft.forceActiveFocus()
                            draft.selectAll()
                        }
                    }
                }
                AetherButton {
                    objectName: editor.objectName + "-remove-" + entry.index
                    glyph: entry.editing ? "M6 6L18 18M6 18L18 6" : "M4 7H20 M9 7V4H15V7 M6 7L7 20H17L18 7 M10 10V17 M14 10V17"
                    Accessible.name: entry.editing ? qsTr("取消编辑") : qsTr("移除 %1").arg(entry.modelData)
                    variant: AetherButton.Quiet
                    onClicked: {
                        if (entry.editing) entry.cancel()
                        else editor.removingIndex = entry.index
                    }
                }
            }
            Text {
                visible: entry.editing && draft.invalid
                text: qsTr("路径不能为空")
                color: AetherTheme.colors.danger
                Accessible.role: Accessible.AlertMessage
            }
        }
    }
}
