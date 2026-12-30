// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts

AetherButton {
    id: picker
    property date value: new Date()
    property date minimumDate: new Date(1900, 0, 1)
    property date maximumDate: new Date(2100, 11, 31)
    readonly property bool acceptableInput: allowed(value)
    signal edited(date day)
    glyph: "M4 5H20V21H4Z M4 10H20 M8 3V7 M16 3V7"
    text: Qt.formatDate(value, "yyyy-MM-dd")
    onClicked: calendar.visible ? calendar.close() : calendar.open()

    // Use local calendar components so daylight saving changes never shift a day.
    function key(day: date): int {
        return day.getFullYear() * 10000 + (day.getMonth() + 1) * 100 + day.getDate()
    }
    function allowed(day: date): bool {
        return key(day) >= key(minimumDate) && key(day) <= key(maximumDate)
    }
    function choose(day: date): void {
        if (!allowed(day)) return
        value = day
        edited(day)
        calendar.close()
    }

    AetherPopover {
        id: calendar
        width: 320
        padding: 14
        property date cursor: picker.value
        readonly property int year: cursor.getFullYear()
        readonly property int month: cursor.getMonth()
        readonly property int offset: (new Date(year, month, 1).getDay() + 6) % 7

        function move(day: date): void {
            if (picker.key(day) < picker.key(picker.minimumDate)) cursor = picker.minimumDate
            else if (picker.key(day) > picker.key(picker.maximumDate)) cursor = picker.maximumDate
            else cursor = day
        }
        function shiftMonth(delta: int): void {
            const last = new Date(year, month + delta + 1, 0).getDate()
            move(new Date(year, month + delta, Math.min(last, cursor.getDate())))
        }
        onAboutToShow: move(picker.value)
        onOpened: days.forceActiveFocus(Qt.TabFocusReason)
        contentItem: ColumnLayout {
            spacing: 8
            RowLayout {
                Layout.fillWidth: true
                AetherButton {
                    objectName: picker.objectName + "-previous"
                    glyph: "M15 6L9 12L15 18"
                    variant: AetherButton.Quiet
                    Accessible.name: qsTr("上个月")
                    enabled: picker.key(new Date(calendar.year, calendar.month, 0)) >= picker.key(picker.minimumDate)
                    onClicked: calendar.shiftMonth(-1)
                }
                Text {
                    Layout.fillWidth: true
                    horizontalAlignment: Text.AlignHCenter
                    text: Qt.formatDate(calendar.cursor, qsTr("yyyy 年 M 月"))
                    color: AetherTheme.ink
                    font.pixelSize: 16
                    font.bold: true
                }
                AetherButton {
                    objectName: picker.objectName + "-next"
                    glyph: "M9 6L15 12L9 18"
                    variant: AetherButton.Quiet
                    Accessible.name: qsTr("下个月")
                    enabled: picker.key(new Date(calendar.year, calendar.month + 1, 1)) <= picker.key(picker.maximumDate)
                    onClicked: calendar.shiftMonth(1)
                }
            }
            Row {
                Repeater {
                    model: [qsTr("一"), qsTr("二"), qsTr("三"), qsTr("四"), qsTr("五"), qsTr("六"), qsTr("日")]
                    Text {
                        required property string modelData
                        width: calendar.availableWidth / 7
                        horizontalAlignment: Text.AlignHCenter
                        text: modelData
                        color: AetherTheme.muted
                        font.pixelSize: AetherTheme.type.caption.size
                    }
                }
            }
            Grid {
                id: days
                columns: 7
                focus: true
                activeFocusOnTab: true
                objectName: picker.objectName + "-calendar"
                Accessible.role: Accessible.Table
                Accessible.name: Qt.formatDate(calendar.cursor, "yyyy-MM-dd")
                Keys.onPressed: event => {
                    const weekday = (calendar.cursor.getDay() + 6) % 7
                    let delta = 0
                    switch (event.key) {
                    case Qt.Key_Left: delta = -1; break
                    case Qt.Key_Right: delta = 1; break
                    case Qt.Key_Up: delta = -7; break
                    case Qt.Key_Down: delta = 7; break
                    case Qt.Key_Home: delta = -weekday; break
                    case Qt.Key_End: delta = 6 - weekday; break
                    case Qt.Key_PageUp: calendar.shiftMonth(-1); break
                    case Qt.Key_PageDown: calendar.shiftMonth(1); break
                    case Qt.Key_Return:
                    case Qt.Key_Enter:
                    case Qt.Key_Space: picker.choose(calendar.cursor); break
                    default: return
                    }
                    if (delta) calendar.move(new Date(calendar.year, calendar.month, calendar.cursor.getDate() + delta))
                    event.accepted = true
                }
                Repeater {
                    model: 42
                    AetherButton {
                        required property int index
                        readonly property date day: new Date(calendar.year, calendar.month, index - calendar.offset + 1)
                        objectName: picker.objectName + "-day-" + picker.key(day)
                        width: calendar.availableWidth / 7
                        height: Math.min(40, AetherTheme.metrics.controlHeight)
                        padding: 0
                        text: String(day.getDate())
                        focusPolicy: Qt.NoFocus
                        enabled: picker.allowed(day)
                        opacity: !enabled ? .28 : day.getMonth() === calendar.month ? 1 : .57
                        checked: picker.key(day) === picker.key(picker.value)
                        variant: picker.key(day) === picker.key(calendar.cursor) ? AetherButton.Primary : AetherButton.Quiet
                        Accessible.name: Qt.formatDate(day, "yyyy-MM-dd")
                        Accessible.selected: checked
                        onClicked: picker.choose(day)
                    }
                }
            }
            AetherButton {
                Layout.fillWidth: true
                variant: AetherButton.Quiet
                text: qsTr("今天")
                enabled: picker.allowed(new Date())
                onClicked: picker.choose(new Date())
            }
        }
    }
}
