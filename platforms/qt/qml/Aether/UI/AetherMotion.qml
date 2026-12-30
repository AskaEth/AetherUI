// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts

// The wrapper owns the animation, so children's position, opacity and bindings stay intact.
Item {
    id: motion
    enum Effect { Fade, Rise, Scale }
    property int effect: AetherMotion.Rise
    property bool shown: true
    property bool appear: false
    property bool collapse: true
    property int delay: 0
    property real progress: 1
    readonly property bool running: sequence.running
    readonly property bool removing: sequence.removing
    default property alias content: body.data
    signal entered()
    signal exited()
    signal removed()

    implicitWidth: body.implicitWidth
    implicitHeight: body.implicitHeight * (collapse ? progress : 1)
    visible: shown || progress > 0
    clip: collapse && progress < 1

    function enter(): void {
        sequence.removing = false
        if (!shown) shown = true
        else if (!running) {
            progress = 0
            sequence.play()
        }
    }
    function exit(): void { shown = false }
    // Destruction belongs to the host, including for model-owned delegates.
    function remove(): void {
        if (sequence.removing) return
        sequence.removing = true
        if (shown) shown = false
        else if (!running) sequence.finish()
    }
    onShownChanged: if (sequence.ready) sequence.play()
    Component.onCompleted: {
        progress = shown && !appear ? 1 : 0
        sequence.ready = true
        if (shown && appear) sequence.play()
    }
    Connections {
        target: AetherTheme
        function onReducedMotionChanged() {
            if (AetherTheme.reducedMotion && sequence.running) {
                sequence.stop()
                sequence.finish()
            }
        }
    }
    SequentialAnimation {
        id: sequence
        property bool ready: false
        property bool removing: false
        function play(): void {
            stop()
            if (motion.shown) removing = false
            const target = motion.shown ? 1 : 0
            if (AetherTheme.reducedMotion || motion.progress === target) {
                finish()
                return
            }
            wait.duration = motion.shown && motion.progress === 0 ? Math.max(0, motion.delay) : 0
            tween.to = target
            tween.duration = motion.shown ? AetherTheme.enter : AetherTheme.exit
            tween.easing.type = motion.shown ? Easing.OutCubic : Easing.InCubic
            start()
        }
        function finish(): void {
            motion.progress = motion.shown ? 1 : 0
            if (motion.shown) motion.entered()
            else if (removing) {
                removing = false
                motion.removed()
            } else motion.exited()
        }
        PauseAnimation { id: wait }
        NumberAnimation { id: tween; target: motion; property: "progress" }
        onFinished: finish()
    }
    ColumnLayout {
        id: body
        spacing: 0
        width: motion.width
        height: motion.collapse ? implicitHeight : motion.height
        enabled: motion.shown
        opacity: motion.progress
        y: motion.effect === AetherMotion.Rise ? (1 - motion.progress) * AetherTheme.tokens.motion.dynamic.rise : 0
        scale: motion.effect === AetherMotion.Scale
            ? 1 - (1 - motion.progress) * (1 - AetherTheme.tokens.motion.dynamic.scale) : 1
    }
}
