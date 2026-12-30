// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick
import QtQuick.Layouts
import QtQuick.Dialogs
import Aether.UI
import Aether.Media

ColumnLayout {
    id: page
    readonly property url example: "qrc:/gallery/aether-demo.mp4"
    property url movie: example
    property list<url> tracks: [example]
    spacing: 12
    RowLayout {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        AetherTabs {
            id: tabs
            objectName: "mediaTabs"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            labels: [qsTr("视频"), qsTr("音频")]
            Accessible.name: qsTr("媒体类型")
            onCurrentIndexChanged: {
                if (currentIndex === 1 && moviePlayer) moviePlayer.transport.pause()
                if (currentIndex === 0 && audioPlayer) audioPlayer.pause()
            }
        }
        AetherButton {
            text: qsTr("打开文件")
            onClicked: files.open()
        }
    }
    AetherVideoPlayer {
        id: moviePlayer
        objectName: "movie"
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        visible: tabs.currentIndex === 0
        source: page.movie
        title: page.movie === page.example ? qsTr("Aether 离线短片") : AetherPlatform.localName(page.movie)
        muted: true
        poster: page.movie === page.example ? "qrc:/gallery/aether-demo-poster.svg" : ""
        cues: page.movie === page.example ? [
            {start: 0, end: 2000, text: qsTr("雾蓝与浅粉在柔彩玻璃后流动。")},
            {start: 2000, end: 4000, text: qsTr("Aether UI 离线演示视频")},
            {start: 4000, end: 6000, text: qsTr("单击画面切换播放。")},
            {start: 6000, end: 8000, text: qsTr("按 F 切换全屏。")}
        ] : []
    }
    AetherMediaPlayer {
        id: audioPlayer
        objectName: "audio"
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        visible: tabs.currentIndex === 1
        muted: true
        queue: page.tracks
        titles: page.tracks[0] === page.example ? [qsTr("离线短片 · 原声音轨")] : []
        showQueue: true
    }
    Text {
        Layout.fillWidth: true
        Layout.minimumWidth: 0
        text: tabs.currentIndex === 0 ? qsTr("默认静音。聚焦画面后，空格播放或暂停，方向键调整进度与音量，F 切换全屏，Esc 退出。")
            : qsTr("可多选本地音频加入队列。播放器默认静音，离开此页将停止播放。")
        color: AetherTheme.muted
        wrapMode: Text.Wrap
    }
    FileDialog {
        id: files
        fileMode: tabs.currentIndex === 0 ? FileDialog.OpenFile : FileDialog.OpenFiles
        nameFilters: tabs.currentIndex === 0 ? [qsTr("视频 (*.mp4 *.mkv *.webm *.mov *.avi)")]
            : [qsTr("音频 (*.mp3 *.wav *.m4a *.ogg *.opus *.flac *.aac)")]
        onAccepted: {
            if (tabs.currentIndex === 0) {
                moviePlayer.transport.stop()
                page.movie = selectedFile
            } else {
                audioPlayer.stop()
                audioPlayer.currentIndex = 0
                page.tracks = selectedFiles
            }
        }
    }
}
