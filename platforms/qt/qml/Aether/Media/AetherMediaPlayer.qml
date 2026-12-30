// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts
import QtMultimedia
import Aether.UI

AetherCard {
    id: transport
    property url source
    property string title
    property list<url> queue
    property list<string> titles
    property int currentIndex: 0
    property bool compact: false
    property bool showQueue: false
    property bool live: false
    property alias muted: output.muted
    property alias volume: output.volume
    property alias playbackRate: player.playbackRate
    property alias videoOutput: player.videoOutput
    readonly property alias backend: player
    readonly property int duration: player.duration
    readonly property int position: player.position
    readonly property bool playing: player.playbackState === MediaPlayer.PlayingState
    readonly property bool seekable: !live && player.seekable && duration > 0
    readonly property bool failed: player.mediaStatus === MediaPlayer.InvalidMedia
    readonly property bool busy: player.mediaStatus === MediaPlayer.LoadingMedia
        || player.mediaStatus === MediaPlayer.StalledMedia
    readonly property bool loaded: !!player.source.toString()
    readonly property url currentSource: queue.length ? queue[currentIndex] ?? "" : source
    readonly property string displayTitle: queue.length ? labelAt(currentIndex)
        : title || AetherPlatform.localName(source) || qsTr("未选择媒体")
    signal ended()
    signal trackChanged(int index)
    padding: compact ? 6 : 16
    Accessible.role: Accessible.Grouping
    Accessible.name: displayTitle
    onQueueChanged: if (currentIndex >= queue.length || currentIndex < 0) currentIndex = 0

    function labelAt(i: int): string {
        return titles[i] || AetherPlatform.localName(queue[i] ?? "") || qsTr("媒体 %1").arg(i + 1)
    }
    function clock(ms: int): string {
        const secs = Math.floor(Math.max(0, ms) / 1000)
        const hh = Math.floor(secs / 3600)
        const mm = Math.floor(secs / 60) % 60
        const ss = String(secs % 60).padStart(2, "0")
        return (hh ? hh + ":" + String(mm).padStart(2, "0") : String(mm)) + ":" + ss
    }
    function seek(ms: int): void {
        if (seekable) player.position = Math.max(0, Math.min(duration, ms))
    }
    function play(): void {
        if (!loaded) return
        if (failed) {
            player.source = ""
            player.source = currentSource
        }
        player.play()
    }
    function pause(): void { if (playing) player.pause() }
    function stop(): void { player.stop() }
    function toggle(): void { if (playing) pause(); else play() }
    function select(index: int, start: bool): void {
        if (index < 0 || index >= queue.length) return
        stop()
        currentIndex = index
        trackChanged(index)
        if (start) play()
    }
    onCurrentSourceChanged: if (player) player.source = currentSource
    Component.onCompleted: player.source = currentSource

    AudioOutput { id: output }
    MediaPlayer {
        id: player
        audioOutput: output
        onMediaStatusChanged: {
            if (mediaStatus !== MediaPlayer.EndOfMedia) return
            if (transport.currentIndex + 1 < transport.queue.length)
                transport.select(transport.currentIndex + 1, true)
            else transport.ended()
        }
    }
    contentItem: ColumnLayout {
        spacing: 6
        RowLayout {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            visible: !transport.compact || transport.live || transport.busy
            Text {
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                text: transport.displayTitle
                textFormat: Text.PlainText
                font.bold: true
                font.pixelSize: 16
                color: AetherTheme.ink
                elide: Text.ElideMiddle
            }
            AetherBadge { visible: transport.live; tone: "danger"; text: qsTr("直播") }
            AetherSpinner { visible: transport.busy; implicitWidth: 22; implicitHeight: 22 }
            AetherButton {
                visible: transport.queue.length > 1
                text: transport.showQueue ? qsTr("收起列表") : qsTr("播放列表")
                variant: AetherButton.Quiet
                onClicked: transport.showQueue = !transport.showQueue
            }
        }
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            visible: transport.failed
            text: qsTr("无法播放。%1").arg(player.errorString)
            textFormat: Text.PlainText
            wrapMode: Text.Wrap
            color: AetherTheme.colors.danger
            Accessible.role: Accessible.AlertMessage
        }
        RowLayout {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            visible: !transport.live
            Text {
                text: transport.clock(progress.pressed ? Math.round(progress.value) : transport.position)
                color: AetherTheme.muted
            }
            AetherSlider {
                id: progress
                objectName: transport.objectName + "-seek"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                from: 0
                to: Math.max(1, transport.duration)
                enabled: transport.seekable
                Binding on value {
                    when: !progress.pressed
                    value: transport.position
                    restoreMode: Binding.RestoreNone
                }
                stepSize: Math.min(1000, Math.max(1, to / 100))
                Accessible.name: qsTr("播放进度")
                onMoved: if (!pressed) transport.seek(Math.round(value))
                onPressedChanged: if (!pressed) transport.seek(Math.round(value))
            }
            Text {
                text: transport.clock(transport.duration)
                color: AetherTheme.muted
            }
        }
        RowLayout {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            spacing: 4
            AetherButton {
                objectName: transport.objectName + "-previous"
                visible: transport.queue.length > 1
                enabled: transport.currentIndex > 0
                glyph: "M5 5V19 M19 5L8 12L19 19Z"
                Accessible.name: qsTr("上一项")
                onClicked: transport.select(transport.currentIndex - 1, transport.playing)
            }
            AetherButton {
                objectName: transport.objectName + "-play"
                enabled: transport.loaded
                glyph: transport.playing ? "M8 5V19 M16 5V19" : "M7 4L20 12L7 20Z"
                variant: AetherButton.Primary
                Accessible.name: transport.failed ? qsTr("重试") : transport.playing ? qsTr("暂停") : qsTr("播放")
                onClicked: transport.toggle()
            }
            AetherButton {
                objectName: transport.objectName + "-next"
                visible: transport.queue.length > 1
                enabled: transport.currentIndex + 1 < transport.queue.length
                glyph: "M19 5V19 M5 5L16 12L5 19Z"
                Accessible.name: qsTr("下一项")
                onClicked: transport.select(transport.currentIndex + 1, transport.playing)
            }
            Item { Layout.fillWidth: true }
            AetherButton {
                objectName: transport.objectName + "-mute"
                glyph: "M3 9H7L12 5V19L7 15H3Z " + (transport.muted ? "M16 10L21 15 M16 15L21 10" : "M16 9Q19 12 16 15 M19 6Q24 12 19 18")
                variant: AetherButton.Quiet
                Accessible.name: transport.muted ? qsTr("取消静音") : qsTr("静音")
                onClicked: transport.muted = !transport.muted
            }
            AetherSlider {
                objectName: transport.objectName + "-volume"
                Layout.preferredWidth: Math.max(46, Math.min(132, transport.availableWidth - 210))
                Layout.minimumWidth: 32
                from: 0
                to: 1
                stepSize: .05
                value: transport.volume
                Accessible.name: qsTr("音量")
                onMoved: {
                    transport.volume = value
                    transport.muted = !value
                }
            }
            AetherButton {
                objectName: transport.objectName + "-speed"
                visible: !transport.live && (transport.availableWidth > 330 || transport.queue.length < 2)
                text: transport.playbackRate + "×"
                padding: 8
                Accessible.name: qsTr("播放速度 %1").arg(text)
                onClicked: speedMenu.open()
                AetherMenu {
                    id: speedMenu
                    y: -height - 6
                    x: parent.width - width
                    Repeater {
                        model: [.5, 1, 1.25, 1.5, 2]
                        AetherMenuItem {
                            required property real modelData
                            text: modelData + "×"
                            onTriggered: transport.playbackRate = modelData
                        }
                    }
                }
            }
        }
        AetherList {
            id: playlist
            objectName: transport.objectName + "-queue"
            visible: transport.showQueue && transport.queue.length > 1
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Layout.preferredHeight: Math.min(180, contentHeight)
            model: transport.queue.map((url, index) => transport.labelAt(index))
            currentIndex: transport.currentIndex
            onActivated: index => transport.select(index, true)
        }
    }
}
