// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts
import QtQuick.Controls.Basic as Basic

AetherButton {
    id: picker
    // All values are seconds since local midnight. Steps start at minimum.
    property int value: 9 * 3600
    property int minimum: 0
    property int maximum: 86399
    property int stepSize: 60
    readonly property bool showSeconds: stepSize % 60 !== 0 || minimum % 60 !== 0 || value % 60 !== 0
    readonly property bool validRange: minimum >= 0 && maximum < 86400 && maximum >= minimum && stepSize > 0
    readonly property bool acceptableInput: validRange && value >= minimum && value <= maximum
        && (value - minimum) % stepSize === 0
    signal edited(int seconds)
    glyph: "M12 7V12L16 15 M21 12A9 9 0 1 1 3 12A9 9 0 1 1 21 12"
    text: format(value)
    onClicked: panel.visible ? panel.close() : panel.open()

    function digits(number: int): string { return String(number).padStart(2, "0") }
    function format(seconds: int): string {
        if (seconds < 0 || seconds >= 86400) return "—"
        return digits(Math.floor(seconds / 3600)) + ":" + digits(Math.floor(seconds / 60) % 60)
            + (showSeconds ? ":" + digits(seconds % 60) : "")
    }
    // Limit each column to entries with at least one selectable time.
    function nearest(start: int, span: int, preferred: int): int {
        if (!validRange) return -1
        const first = Math.max(0, Math.ceil((start - minimum) / stepSize))
        const last = Math.floor((Math.min(maximum, start + span - 1) - minimum) / stepSize)
        if (last < first) return -1
        return minimum + Math.max(first, Math.min(last, Math.round((preferred - minimum) / stepSize))) * stepSize
    }
    component TimeColumn: ColumnLayout {
        id: col
        required property string caption
        required property int unit
        required property int base
        readonly property int part: Math.floor((panel.draft - base) / unit)
        readonly property var choices: {
            const result = []
            for (let i = 0; i < (unit === 3600 ? 24 : 60); ++i) {
                const start = base + i * unit
                if (picker.nearest(start, unit, start) >= 0) result.push(i)
            }
            return result
        }
        function select(index: int): void {
            if (index < 0 || index >= choices.length) return
            const start = base + choices[index] * unit
            panel.draft = picker.nearest(start, unit, start + panel.draft % unit)
        }
        function focusColumn(): void { view.forceActiveFocus(Qt.TabFocusReason) }
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        spacing: 6
        Text {
            Layout.alignment: Qt.AlignHCenter
            text: col.caption
            color: AetherTheme.muted
            font.pixelSize: AetherTheme.type.caption.size
        }
        ListView {
            id: view
            objectName: picker.objectName + "-unit-" + col.unit
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Layout.preferredHeight: 5 * AetherTheme.metrics.controlHeight
            model: col.choices
            clip: true
            activeFocusOnTab: true
            keyNavigationEnabled: false
            currentIndex: col.choices.indexOf(col.part)
            highlightMoveDuration: 0
            boundsBehavior: Flickable.StopAtBounds
            Accessible.role: Accessible.List
            Accessible.name: col.caption
            Basic.ScrollBar.vertical: AetherScrollBar {}
            Keys.onUpPressed: col.select(currentIndex - 1)
            Keys.onDownPressed: col.select(currentIndex + 1)
            Keys.onPressed: event => {
                if (event.key === Qt.Key_Home) col.select(0)
                else if (event.key === Qt.Key_End) col.select(count - 1)
                else if (event.key === Qt.Key_Enter || event.key === Qt.Key_Return) panel.apply()
                else return
                event.accepted = true
            }
            delegate: AetherButton {
                required property int index
                required property int modelData
                objectName: view.objectName + "-" + modelData
                width: view.width - 10
                padding: 0
                focusPolicy: Qt.NoFocus
                text: picker.digits(modelData)
                variant: modelData === col.part ? AetherButton.Primary : AetherButton.Quiet
                Accessible.selected: modelData === col.part
                onClicked: {
                    col.select(index)
                    view.forceActiveFocus(Qt.MouseFocusReason)
                }
            }
        }
    }
    AetherPopover {
        id: panel
        property int draft: 0
        width: picker.showSeconds ? 310 : 252
        padding: 14
        onAboutToShow: draft = picker.nearest(0, 86400, picker.value)
        onOpened: hours.focusColumn()
        function apply(): void {
            if (draft < 0 || picker.nearest(0, 86400, draft) !== draft) return
            picker.value = draft
            picker.edited(draft)
            close()
        }
        contentItem: ColumnLayout {
            spacing: 12
            RowLayout {
                spacing: 4
                TimeColumn { id: hours; caption: qsTr("时"); unit: 3600; base: 0 }
                TimeColumn { caption: qsTr("分"); unit: 60; base: Math.floor(panel.draft / 3600) * 3600 }
                TimeColumn {
                    visible: picker.showSeconds
                    caption: qsTr("秒")
                    unit: 1
                    base: Math.floor(panel.draft / 60) * 60
                }
            }
            RowLayout {
                Layout.fillWidth: true
                Text {
                    Layout.fillWidth: true
                    text: picker.format(panel.draft)
                    color: AetherTheme.ink
                    font.pixelSize: 15
                }
                AetherButton {
                    objectName: picker.objectName + "-apply"
                    text: qsTr("确定")
                    variant: AetherButton.Primary
                    enabled: panel.draft >= 0 && picker.nearest(0, 86400, panel.draft) === panel.draft
                    onClicked: panel.apply()
                }
            }
        }
    }
}
