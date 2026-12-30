// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts
import Aether.UI

ColumnLayout {
    id: page
    spacing: 16
    readonly property int pageSize: 4
    readonly property var records: Array.from({length: 37}, (_, i) => ({
        name: [qsTr("设计评审"), qsTr("原型制作"), qsTr("图标整理"), qsTr("交互验证"), qsTr("文档校对")][i % 5]
            + " " + String(i + 1).padStart(2, "0"),
        owner: ["林宁", "周雨", "罗鸣", "叶澜"][(i * 3) % 4],
        minutes: 10 + ((i * 7 + 3) % 11) * 5,
        status: [qsTr("已完成"), qsTr("处理中"), qsTr("待确认")][i % 3]
    }))
    readonly property var sorted: {
        const key = table.sortKey
        if (!key) return records
        const dir = table.descending ? -1 : 1
        return records.slice().sort((a, b) => a[key] === b[key] ? 0 : a[key] < b[key] ? -dir : dir)
    }
    readonly property int start: (pager.currentPage - 1) * pageSize

    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("任务记录")
        caption: qsTr("共 %1 项，点击表头排序").arg(page.records.length)
        AetherTabs {
            id: modes
            objectName: "dataModes"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            labels: [qsTr("数据"), qsTr("加载中"), qsTr("空状态"), qsTr("错误")]
            Accessible.name: qsTr("展示状态")
        }
        Item {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Layout.preferredHeight: Math.max(230, AetherTheme.metrics.controlHeight * 5 + 32)
            AetherTable {
                id: table
                objectName: "tasksTable"
                anchors.fill: parent
                container: false
                visible: modes.currentIndex === 0
                columns: [{key: "name", title: qsTr("任务名称"), width: 128},
                          {key: "owner", title: qsTr("负责人"), width: 94},
                          {key: "minutes", title: qsTr("时长（分）"), width: 120},
                          {key: "status", title: qsTr("状态"), width: 96}]
                model: page.sorted.slice(page.start, page.start + page.pageSize)
                onSortRequested: {
                    pager.currentPage = 1
                    currentIndex = 0
                    indexList.currentIndex = 0
                }
                onActivated: index => {
                    indexList.currentIndex = page.start + index
                    toast.show(qsTr("已选择 %1").arg(model[index].name))
                }
            }
            ColumnLayout {
                anchors.fill: parent
                anchors.margins: 10
                visible: modes.currentIndex === 1
                RowLayout {
                    AetherSpinner { objectName: "loadingRing" }
                    Text { text: qsTr("正在加载任务…"); color: AetherTheme.muted }
                }
                Repeater {
                    model: 3
                    RowLayout {
                        spacing: 14
                        AetherSkeleton { circle: true }
                        ColumnLayout {
                            Layout.fillWidth: true
                            Layout.minimumWidth: 0
                            AetherSkeleton { Layout.fillWidth: true; Layout.minimumWidth: 0 }
                            AetherSkeleton { Layout.preferredWidth: parent.width * .56 }
                        }
                    }
                }
            }
            AetherEmptyState {
                objectName: "emptyTasks"
                anchors.fill: parent
                visible: modes.currentIndex === 2
                container: false
                title: qsTr("没有符合条件的任务")
                description: qsTr("试试查看所有任务。")
                actionText: qsTr("查看全部")
                onTriggered: modes.currentIndex = 0
            }
            AetherErrorState {
                objectName: "failedTasks"
                anchors.fill: parent
                visible: modes.currentIndex === 3
                container: false
                description: qsTr("无法获取任务，请重新加载。")
                onTriggered: {
                    modes.currentIndex = 1
                    retry.restart()
                }
            }
            Timer {
                id: retry
                interval: 800
                onTriggered: if (modes.currentIndex === 1) modes.currentIndex = 0
            }
        }
        AetherPagination {
            id: pager
            objectName: "taskPager"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            enabled: modes.currentIndex === 0
            pageCount: Math.ceil(page.records.length / page.pageSize)
            onActivated: number => {
                table.currentIndex = 0
                indexList.currentIndex = (number - 1) * page.pageSize
            }
        }
    }
    Section {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        title: qsTr("任务索引")
        caption: qsTr("选择一项跳到对应页")
        AetherList {
            id: indexList
            objectName: "taskIndex"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Layout.preferredHeight: currentItem ? 2 * currentItem.height + spacing : 116
            model: page.sorted.map(record => ({
                text: record.name, description: record.owner + " · " + record.status,
                meta: qsTr("%1 分钟").arg(record.minutes), glyph: "M4 4H20V20H4Z M8 12L11 15L17 9"
            }))
            onActivated: index => {
                modes.currentIndex = 0
                pager.currentPage = Math.floor(index / page.pageSize) + 1
                table.currentIndex = index % page.pageSize
            }
        }
    }
    AetherToast { id: toast }
}
