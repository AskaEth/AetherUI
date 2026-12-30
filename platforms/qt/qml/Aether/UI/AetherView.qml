// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick

FocusScope {
    id: view
    property Component page
    readonly property Item item: loader.item as Item
    readonly property bool running: leave.running || enter.running
    readonly property int status: loader.status
    implicitWidth: loader.implicitWidth
    implicitHeight: loader.implicitHeight

    function switchPage(): void {
        if (loader.sourceComponent === page) {
            if (leave.running) {
                leave.stop()
                loader.y = 0
                loader.opacity = 1
            }
            return
        }
        if (leave.running) return // mount() will read the latest page.
        enter.stop()
        if (loader.item && AetherTheme.exit > 0)
            leave.start()
        else
            mount()
    }

    function mount(): void {
        loader.opacity = 1
        loader.y = 0
        loader.sourceComponent = page
        if (page && AetherTheme.enter > 0)
            enter.start()
    }

    Connections {
        target: AetherTheme
        function onReducedMotionChanged() {
            if (!AetherTheme.reducedMotion) return
            if (leave.running) leave.complete()
            if (enter.running) enter.complete()
        }
    }
    onPageChanged: if (loader.ready) switchPage()
    Component.onCompleted: {
        loader.ready = true
        mount()
    }
    Loader {
        id: loader
        property bool ready: false
        width: view.width
        height: view.height
        focus: true
    }
    NumberAnimation {
        id: leave
        target: loader
        property: "opacity"
        to: 0
        duration: AetherTheme.exit
        easing.type: Easing.InCubic
        onFinished: view.mount()
    }
    ParallelAnimation {
        id: enter
        NumberAnimation {
            target: loader
            property: "opacity"
            from: 0
            to: 1
            duration: AetherTheme.enter
            easing.type: Easing.OutCubic
        }
        NumberAnimation {
            target: loader
            property: "y"
            from: AetherTheme.tokens.motion.dynamic.rise
            to: 0
            duration: AetherTheme.enter
            easing.type: Easing.OutCubic
        }
    }
}
