// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick

QtObject {
    id: session
    property string commandSequence: "Ctrl+Shift+P"
    property color sampleColor: "#417ca3"
    property list<url> files
    property bool starred: false
    property int city: 0
    property var tags: [0, 2]
    property date scheduledDate: new Date()
    property int scheduledTime: 9 * 3600 + 30 * 60
    property bool remind: true
    property bool repeatWeekly: false
    property list<string> paths: ["./design", "./archive"]
    property string task: ""
    property string notes: ""
    property int category: 0
    property int priority: 1
    property int weekdays: 31
    readonly property list<string> categories: [qsTr("工作"), qsTr("学习"), qsTr("个人项目"), qsTr("生活")]
    readonly property list<string> priorities: [qsTr("低"), qsTr("普通"), qsTr("高")]
    readonly property list<string> days: [qsTr("周一"), qsTr("周二"), qsTr("周三"), qsTr("周四"),
                                          qsTr("周五"), qsTr("周六"), qsTr("周日")]
    readonly property string schedule: {
        if (!weekdays) return qsTr("不重复")
        if (weekdays === 31) return qsTr("工作日")
        if (weekdays === 127) return qsTr("每天")
        return days.filter((day, index) => weekdays & (1 << index)).join("、")
    }
    property int minutes: 25
    property int mode: 0
    property int remaining: 1500
    property double deadline: 0
    readonly property bool running: ticker.running
    readonly property int duration: (mode === 0 ? minutes : mode === 1 ? 5 : 15) * 60
    readonly property string display: String(Math.floor(remaining / 60)).padStart(2, "0")
        + ":" + String(remaining % 60).padStart(2, "0")

    function reset(): void {
        ticker.stop()
        remaining = duration
    }
    function toggle(): void {
        if (running) {
            ticker.stop()
        } else {
            if (!remaining) reset()
            deadline = Date.now() + remaining * 1000
            ticker.start()
        }
    }
    readonly property Timer ticker: Timer {
        interval: 250
        repeat: true
        onTriggered: {
            session.remaining = Math.max(0, Math.ceil((session.deadline - Date.now()) / 1000))
            if (!session.remaining) stop()
        }
    }
}
