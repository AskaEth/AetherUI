// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts
import QtMultimedia
import Aether.UI

Item {
    id: viewer
    property alias source: controls.source
    property alias title: controls.title
    property alias muted: controls.muted
    property alias volume: controls.volume
    property alias live: controls.live
    property alias playbackRate: controls.playbackRate
    readonly property alias transport: controls
    property url poster
    property bool fullScreen: false
    readonly property bool audioOnly: GraphicsInfo.api === GraphicsInfo.Software
    property bool captions: false
    property var cues: []
    readonly property string caption: {
        if (!captions) return ""
        const pos = controls.position
        return cues.find(cue => pos >= cue.start && pos < cue.end)?.text ?? ""
    }
    implicitWidth: 520
    implicitHeight: Math.max(140, Math.min(360, width * 9 / 16)) + controls.implicitHeight + 24
    onFullScreenChanged: {
        if (fullScreen) cinema.showFullScreen()
        else {
            cinema.hide()
            viewer.Window.window?.requestActivate()
        }
        screen.forceActiveFocus(Qt.TabFocusReason)
    }
    Window {
        id: cinema
        color: "#11151d"
        title: viewer.title
        onClosing: viewer.fullScreen = false
    }
    AetherCard {
        parent: viewer.fullScreen ? cinema.contentItem : viewer
        anchors.fill: parent
        container: viewer.fullScreen || AetherTheme.containers
        padding: 8
        contentItem: ColumnLayout {
            spacing: 8
            Rectangle {
                id: screen
                objectName: viewer.objectName + "-screen"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                Layout.fillHeight: true
                Layout.minimumHeight: 90
                color: "#11151d"
                activeFocusOnTab: true
                Accessible.name: viewer.title
                Accessible.role: Accessible.Graphic
                VideoOutput {
                    id: video
                    anchors.fill: parent
                    fillMode: VideoOutput.PreserveAspectFit
                }
                Image {
                    anchors.fill: parent
                    fillMode: Image.PreserveAspectFit
                    source: viewer.poster
                    visible: !!source.toString() && (viewer.audioOnly || (!controls.playing && controls.position === 0))
                    opacity: viewer.audioOnly ? .15 : 1
                }
                Text {
                    objectName: viewer.objectName + "-audioOnly"
                    anchors.centerIn: parent
                    width: Math.max(0, parent.width - 24)
                    visible: viewer.audioOnly
                    color: "white"
                    horizontalAlignment: Text.AlignHCenter
                    wrapMode: Text.Wrap
                    text: qsTr("软件渲染模式，仅播放音轨")
                }
                Item {
                    anchors.fill: parent
                    TapHandler {
                        onTapped: {
                            screen.forceActiveFocus(Qt.MouseFocusReason)
                            controls.toggle()
                        }
                    }
                }
                Rectangle {
                    anchors.horizontalCenter: parent.horizontalCenter
                    anchors.bottom: parent.bottom
                    anchors.bottomMargin: 10
                    width: Math.min(screen.width - 18, textLine.implicitWidth + 24)
                    height: textLine.implicitHeight + 12
                    visible: !!viewer.caption
                    color: "#cc0c0f15"
                    radius: AetherTheme.microRadius
                    Text {
                        id: textLine
                        anchors.centerIn: parent
                        width: parent.width - 24
                        text: viewer.caption
                        textFormat: Text.PlainText
                        wrapMode: Text.Wrap
                        horizontalAlignment: Text.AlignHCenter
                        color: "white"
                    }
                }
                Row {
                    anchors.right: parent.right
                    anchors.top: parent.top
                    anchors.margins: 8
                    spacing: 6
                    AetherButton {
                        objectName: viewer.objectName + "-captions"
                        visible: viewer.cues.length > 0
                        checked: viewer.captions
                        text: qsTr("字幕")
                        variant: checked ? AetherButton.Primary : AetherButton.Neutral
                        onClicked: viewer.captions = !viewer.captions
                    }
                    AetherButton {
                        objectName: viewer.objectName + "-fullscreen"
                        glyph: viewer.fullScreen ? "M9 3V9H3 M15 3V9H21 M9 21V15H3 M15 21V15H21"
                                                 : "M3 9V3H9 M15 3H21V9 M3 15V21H9 M15 21H21V15"
                        Accessible.name: viewer.fullScreen ? qsTr("退出全屏") : qsTr("全屏")
                        onClicked: viewer.fullScreen = !viewer.fullScreen
                    }
                }
                AetherFocus { visible: screen.activeFocus }
                Keys.onPressed: event => {
                    if (event.key === Qt.Key_Space || event.key === Qt.Key_K) controls.toggle()
                    else if (event.key === Qt.Key_F) viewer.fullScreen = !viewer.fullScreen
                    else if (event.key === Qt.Key_M) viewer.muted = !viewer.muted
                    else if (event.key === Qt.Key_C && viewer.cues.length) viewer.captions = !viewer.captions
                    else if (event.key === Qt.Key_Left) controls.seek(controls.position - 5000)
                    else if (event.key === Qt.Key_Right) controls.seek(controls.position + 5000)
                    else if (event.key === Qt.Key_Up) viewer.volume = Math.min(1, viewer.volume + .05)
                    else if (event.key === Qt.Key_Down) viewer.volume = Math.max(0, viewer.volume - .05)
                    else return
                    event.accepted = true
                }
            }
            AetherMediaPlayer {
                id: controls
                objectName: viewer.objectName + "-transport"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                compact: true
                container: false
                videoOutput: viewer.audioOnly ? null : video
            }
        }
        Shortcut {
            enabled: viewer.fullScreen
            sequence: "Escape"
            onActivated: viewer.fullScreen = false
        }
    }
}
