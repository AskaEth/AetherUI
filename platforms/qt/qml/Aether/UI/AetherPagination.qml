// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts

Item {
    id: pager
    property int pageCount: 1
    property int currentPage: 1
    signal activated(int page)
    readonly property int last: Math.max(1, pageCount)
    readonly property bool compact: width < 7 * (AetherTheme.metrics.controlHeight + 6)
    readonly property int first: Math.max(1, Math.min(currentPage - 2, last - 4))
    implicitWidth: (Math.min(5, last) + 2) * (AetherTheme.metrics.controlHeight + 6)
    implicitHeight: AetherTheme.metrics.controlHeight
    onCurrentPageChanged: normalize()
    onPageCountChanged: normalize()
    function normalize(): void {
        const valid = Math.min(last, Math.max(1, currentPage))
        if (currentPage !== valid) currentPage = valid
    }
    function go(page: int): void {
        if (page < 1 || page > last || page === currentPage) return
        currentPage = page
        activated(page)
    }
    Keys.onLeftPressed: go(currentPage - 1)
    Keys.onRightPressed: go(currentPage + 1)
    Keys.onPressed: event => {
        if (event.key === Qt.Key_Home) go(1)
        else if (event.key === Qt.Key_End) go(last)
        else return
        event.accepted = true
    }
    RowLayout {
        anchors.centerIn: parent
        spacing: 6
        AetherButton {
            objectName: "previousPage"
            glyph: "M15 6L9 12L15 18"
            Accessible.name: qsTr("上一页")
            enabled: pager.currentPage > 1
            onClicked: pager.go(pager.currentPage - 1)
        }
        Repeater {
            model: pager.compact ? 0 : Math.min(5, pager.last)
            AetherButton {
                required property int index
                readonly property int number: pager.first + index
                text: String(number)
                padding: 6
                variant: number === pager.currentPage ? AetherButton.Primary : AetherButton.Quiet
                Accessible.name: qsTr("第 %1 页").arg(number)
                Accessible.selected: number === pager.currentPage
                onClicked: pager.go(number)
            }
        }
        Text {
            visible: pager.compact
            text: pager.currentPage + " / " + pager.last
            color: AetherTheme.ink
            horizontalAlignment: Text.AlignHCenter
        }
        AetherButton {
            objectName: "nextPage"
            glyph: "M9 6L15 12L9 18"
            Accessible.name: qsTr("下一页")
            enabled: pager.currentPage < pager.last
            onClicked: pager.go(pager.currentPage + 1)
        }
    }
}
