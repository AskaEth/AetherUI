// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts
import Aether.UI

ColumnLayout {
    id: page
    readonly property var times: ["10:30", "10:35", "10:40", "10:45", "10:50", "10:55", "11:00"]
    readonly property var samples: [
        {title: qsTr("接口响应时间"), unit: " ms", series: [
            {name: qsTr("搜索"), values: [130, 128, 156, 148, 129, 117, 122]},
            {name: qsTr("同步"), values: [83, 101, null, 166, 145, 110, 93]}]},
        {title: qsTr("网关吞吐量"), unit: qsTr(" 次/秒"), series: [
            {name: qsTr("请求"), values: [380, 323, 427, 495, 441, 384, 351]}]},
        {title: qsTr("队列变化"), unit: qsTr(" 项"), series: [
            {name: qsTr("新增"), values: [6, 4, 8, 13, 11, 7, 5]},
            {name: qsTr("处理"), values: [-3, -5, -2, -7, -6, -4, -5]}]}
    ]
    readonly property var sample: samples[Math.max(0, types.currentIndex)]
    spacing: 14
    RowLayout {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        AetherTabs {
            id: types
            objectName: "chartTypes"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            labels: [qsTr("折线图"), qsTr("面积图"), qsTr("柱状图")]
            Accessible.name: qsTr("图表类型")
        }
        AetherButton {
            objectName: "toggleChartData"
            glyph: "M4 4H20V20H4Z M4 10H20 M4 15H20 M11 4V20"
            checked: dataView.shown
            Accessible.name: qsTr("显示数据表")
            onClicked: dataView.shown = !dataView.shown
        }
    }
    AetherChart {
        id: graph
        objectName: "performance"
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: page.sample.title
        kind: Math.max(0, types.currentIndex)
        unit: page.sample.unit
        labels: page.times
        series: page.sample.series
    }
    AetherMotion {
        id: dataView
        objectName: "chartDataView"
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        shown: false
        AetherTable {
            objectName: "chartTable"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            sortable: false
            columns: [{key: "time", title: qsTr("时间"), width: 84}].concat(
                graph.series.map((line, j) => ({key: String(j), title: line.name, width: 86})))
            model: page.times.map((time, i) => {
                const row = {time: time}
                graph.series.forEach((line, j) => row[String(j)] = line.values[i] ?? "—")
                return row
            })
            id: table
            function syncSelection(): void { currentIndex = graph.cursor }
            onModelChanged: Qt.callLater(syncSelection)
            onVisibleChanged: if (visible) Qt.callLater(syncSelection)
            Connections {
                target: graph
                function onCursorChanged() { table.syncSelection() }
            }
            onActivated: index => graph.currentIndex = index
        }
    }
    AetherCodeCard {
        id: snippet
        objectName: "codeSample"
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: "monitor.js"
        language: "js"
        code: "// " + graph.title + "\nconst samples = " + JSON.stringify(graph.series[0]?.values ?? []) +
            ";\nconst peak = Math.max(...samples);\nconsole.log('峰值', peak);"
    }
    AetherSwitch {
        objectName: "lineNumbers"
        text: qsTr("显示行号")
        checked: snippet.lineNumbers
        onToggled: snippet.lineNumbers = checked
    }
}
