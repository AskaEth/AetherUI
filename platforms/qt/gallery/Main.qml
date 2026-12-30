// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts
import QtQuick.Controls.Basic as Basic
import Aether.UI

AetherWindow {
    id: window
    required property string platformName
    required property string qtVersion
    readonly property string windowSystem: platformName === "xcb" ? "X11"
        : platformName.startsWith("wayland") ? "Wayland" : platformName.toUpperCase()
    property string themeMode: "system"
    Binding {
        target: AetherTheme
        property: "dark"
        value: window.themeMode === "system" ? AetherTheme.systemDark : window.themeMode === "dark"
    }
    width: Math.min(1160, Screen.desktopAvailableWidth || 1160)
    height: Math.min(770, Screen.desktopAvailableHeight || 770)
    minimumWidth: 440
    minimumHeight: 510
    visible: true
    title: qsTr("Aether UI · Qt 组件画廊")
    readonly property bool compact: width < 880
    readonly property var pages: [
        {text: qsTr("基础控件"), glyph: "M3 3H10V10H3Z M14 3H21V10H14Z M3 14H10V21H3Z M14 14H21V21H14Z", page: overview},
        {text: qsTr("表单输入"), glyph: "M4 7V4H20V7 M12 4V20 M8 20H16", page: form},
        {text: qsTr("选择控件"), glyph: "M4 4H20V20H4Z M8 12L11 15L17 9", page: choices},
        {text: qsTr("反馈与浮层"), glyph: "M3 4H21V17H11L6 21V17H3Z M8 9H16 M8 13H12", page: feedback},
        {text: qsTr("材质与色彩"), glyph: "M2 7L12 2L22 7L12 12Z M2 12L12 17L22 12 M2 17L12 22L22 17", page: materials},
        {text: qsTr("页面动效"), glyph: "M3 8H8 M3 12H6 M3 16H8 M12 4L22 12L12 20Z", page: motion},
        {text: qsTr("数据与状态"), glyph: "M3 4H21V20H3Z M3 9H21 M3 14H21 M10 9V20", page: dataPage},
        {text: qsTr("桌面控件"), glyph: "M3 4H21V17H3Z M12 17V21 M8 21H16 M9 4V17", page: desktop},
        {text: qsTr("输入与文件"), glyph: "M4 5H10L13 8H20V20H4Z M4 11H20", page: utilities},
        {text: qsTr("计划与筛选"), glyph: "M4 5H20V21H4Z M4 10H20 M8 3V7 M16 3V7 M9 15L11 17L15 13", page: schedule},
        {text: qsTr("布局与概览"), glyph: "M3 4H21V20H3Z M3 10H21 M11 10V20", page: dashboard},
        {text: qsTr("图表与代码"), glyph: "M3 4V20H21 M6 15L11 10L15 13L21 6", page: charts},
        {text: qsTr("媒体播放"), glyph: "M3 5H21V19H3Z M10 9L15 12L10 15Z", page: media}
    ]
    Component.onCompleted: AetherTheme.containers = true

    // Keyboard navigation must also reveal controls below a short viewport.
    onActiveFocusItemChanged: {
        let target = activeFocusItem
        let node = target
        while (node && node !== view) {
            // An editor can be much taller than its own scrolling viewport.
            if (node instanceof Basic.ScrollView) target = node
            node = node.parent
        }
        if (!node || !target) return
        const y = target.mapToItem(scroll.contentItem, 0, 0).y
        if (y < scroll.contentY) scroll.contentY = Math.max(0, y - 10)
        else if (y + target.height > scroll.contentY + scroll.height)
            scroll.contentY = Math.min(scroll.contentHeight - scroll.height,
                                       y + target.height + 10 - scroll.height)
    }

    Session { id: session }
    Component { id: overview; Overview { stateModel: session } }
    Component { id: form; FormPage { stateModel: session } }
    Component { id: choices; SelectionPage { stateModel: session } }
    Component { id: feedback; FeedbackPage { stateModel: session } }
    Component { id: materials; Materials {} }
    Component { id: motion; MotionPage {} }
    Component { id: dataPage; DataPage {} }
    Component { id: desktop; DesktopPage { stateModel: session } }
    Component { id: utilities; UtilityPage { stateModel: session } }
    Component { id: schedule; SchedulePage { stateModel: session } }
    Component { id: dashboard; DashboardPage { stateModel: session } }
    Component { id: charts; ChartsPage {} }
    Component {
        id: media
        ColumnLayout {
            Loader {
                id: playerPage
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                source: "MediaPage.qml"
            }
            AetherAlert {
                Layout.fillWidth: true
                visible: playerPage.status === Loader.Error
                text: qsTr("无法加载播放器。请检查 Qt Multimedia 模块是否已安装。")
                tone: "warning"
            }
        }
    }

    RowLayout {
        anchors.fill: parent
        anchors.margins: window.compact ? 12 : 22
        spacing: window.compact ? 4 : 16
        AetherSidebar {
            id: sidebar
            objectName: "sidebar"
            Layout.fillHeight: true
            title: "Aether UI"
            logo: "qrc:/gallery/mark.svg"
            heading: qsTr("组件画廊")
            model: window.pages
            collapsible: !window.compact
            footer: "Qt " + window.qtVersion + "   ·   " + window.windowSystem
            Binding on collapsed { when: window.compact; value: true }
        }
        ColumnLayout {
            Layout.fillWidth: true
            Layout.fillHeight: true
            Layout.minimumWidth: 0
            spacing: 0
            GridLayout {
                Layout.fillWidth: true
                Layout.leftMargin: 14
                Layout.rightMargin: 14
                Layout.topMargin: 6
                Layout.bottomMargin: 6
                columns: window.width < 680 ? 2 : 3
                columnSpacing: 14
                rowSpacing: 10
                Text {
                    Layout.fillWidth: true
                    text: window.pages[sidebar.currentIndex].text
                    font.pixelSize: AetherTheme.type.pageTitle.size
                    font.bold: true
                    color: AetherTheme.ink
                    Accessible.role: Accessible.Heading
                }
                AetherTabs {
                    id: radii
                    objectName: "radii"
                    Layout.row: window.width < 680 ? 1 : 0
                    Layout.column: window.width < 680 ? 0 : 1
                    Layout.columnSpan: window.width < 680 ? 2 : 1
                    Layout.fillWidth: window.width < 680
                    labels: [qsTr("大圆角"), qsTr("小圆角"), qsTr("直角")]
                    Accessible.name: qsTr("全局圆角")
                    onCurrentIndexChanged: if (currentIndex >= 0)
                        AetherTheme.radiusMode = ["default", "subtle", "none"][currentIndex]
                }
                RowLayout {
                    Layout.row: 0
                    Layout.column: window.width < 680 ? 1 : 2
                    spacing: 4
                    AetherButton {
                        id: themeButton
                        objectName: "themeButton"
                        glyph: AetherTheme.dark
                            ? "M16 12A4 4 0 1 1 8 12A4 4 0 1 1 16 12 M12 2V4 M12 20V22 M2 12H4 M20 12H22 M5 5L6 6 M18 18L19 19 M5 19L6 18 M18 6L19 5"
                            : "M21 14A9 9 0 1 1 10 3A8 8 0 0 0 21 14Z"
                        Accessible.name: AetherTheme.dark ? qsTr("切换浅色") : qsTr("切换深色")
                        AetherToolTip {
                            visible: themeButton.hovered
                            text: themeButton.Accessible.name
                        }
                        onClicked: window.themeMode = AetherTheme.dark ? "light" : "dark"
                    }
                    AetherButton {
                        id: appearanceButton
                        objectName: "appearanceButton"
                        glyph: "M6 9L12 15L18 9"
                        variant: AetherButton.Quiet
                        Accessible.name: qsTr("主题模式")
                        onClicked: appearance.open()
                        AetherToolTip { visible: appearanceButton.hovered; text: qsTr("主题模式") }
                        AetherMenu {
                            id: appearance
                            x: parent.width - width
                            y: parent.height + 6
                            AetherMenuItem {
                                objectName: "themeSystem"
                                text: qsTr("跟随系统")
                                checkable: true
                                autoExclusive: true
                                checked: window.themeMode === "system"
                                onTriggered: window.themeMode = "system"
                            }
                            AetherMenuItem {
                                objectName: "themeLight"
                                text: qsTr("浅色")
                                checkable: true
                                autoExclusive: true
                                checked: window.themeMode === "light"
                                onTriggered: window.themeMode = "light"
                            }
                            AetherMenuItem {
                                objectName: "themeDark"
                                text: qsTr("深色")
                                checkable: true
                                autoExclusive: true
                                checked: window.themeMode === "dark"
                                onTriggered: window.themeMode = "dark"
                            }
                        }
                    }
                }
            }
            Flickable {
                id: scroll
                Layout.fillWidth: true
                Layout.fillHeight: true
                Layout.minimumWidth: 0
                clip: true
                contentWidth: width
                contentHeight: view.height + 34
                boundsBehavior: Flickable.StopAtBounds
                Basic.ScrollBar.vertical: AetherScrollBar {}
                AetherView {
                    id: view
                    objectName: "view"
                    x: 14
                    y: 14
                    width: Math.max(0, scroll.width - 28)
                    height: item ? item.implicitHeight : 0
                    page: window.pages[sidebar.currentIndex].page
                    onItemChanged: if (item) scroll.contentY = 0
                }
            }
            AetherBottomBar {
                objectName: "dashboardFooter"
                Layout.fillWidth: true
                Layout.minimumWidth: 0
                Layout.leftMargin: 14
                Layout.rightMargin: 14
                visible: view.item instanceof DashboardPage
                title: session.starred ? qsTr("项目已收藏") : qsTr("项目未收藏")
                AetherButton {
                    objectName: "openCharts"
                    text: qsTr("查看趋势")
                    variant: AetherButton.Primary
                    onClicked: sidebar.select(11)
                }
            }
        }
    }
}
