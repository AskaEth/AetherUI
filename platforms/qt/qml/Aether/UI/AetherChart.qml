// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Layouts

AetherCard {
    id: chart
    enum Kind { Line, Area, Bar }
    property int kind: AetherChart.Line
    property string title
    property string unit
    property list<string> labels
    property var series: []
    property bool compact: false
    property bool animate: true
    property int currentIndex: -1
    signal activated(int index)
    readonly property var inks: [AetherTheme.primary, AetherTheme.colors.success,
                                 AetherTheme.colors.warning, AetherTheme.colors.danger]
    readonly property int count: series.reduce((n, line) => Math.max(n, line.values?.length ?? 0), 0)
    readonly property int cursor: currentIndex < 0 ? count - 1 : Math.min(currentIndex, count - 1)
    readonly property var domain: {
        let low = Infinity
        let high = -Infinity
        for (const line of series) {
            for (const value of line.values ?? []) {
                if (!Number.isFinite(value)) continue
                low = Math.min(low, value)
                high = Math.max(high, value)
            }
        }
        if (low === Infinity) return null
        if (kind !== AetherChart.Line) {
            low = Math.min(0, low)
            high = Math.max(0, high)
        }
        const margin = high > low ? (high - low) * .04 : Math.max(1, Math.abs(low) * .1)
        const lo = low === 0 && high !== 0 ? 0 : low - margin
        const hi = high === 0 && low !== 0 ? 0 : high + margin
        const interval = (hi - lo) / 5
        const power = Math.pow(10, Math.floor(Math.log10(interval)))
        const step = ([1, 2, 2.5, 5, 10].find(tick => tick * power >= interval) ?? 10) * power
        if (!Number.isFinite(step) || step <= 0) return null
        const first = Math.floor(lo / step)
        const last = Math.ceil(hi / step)
        return {low: first * step, high: last * step, ticks: last - first}
    }
    padding: compact ? 0 : 16
    container: !compact && AetherTheme.containers
    implicitWidth: compact ? 140 : 420
    Accessible.role: Accessible.Graphic
    Accessible.name: title + " " + describe(cursor)
    function colorAt(i: int): color { return series[i].color ?? inks[i % inks.length] }
    function labelAt(i: int): string { return labels[i] ?? String(i + 1) }
    function describe(i: int): string {
        if (!domain || i < 0) return qsTr("暂无数据")
        return labelAt(i) + "  ·  " + series.map((line, j) => {
            const value = line.values?.[i]
            return (line.name ?? String(j + 1)) + " " + (Number.isFinite(value) ? value + unit : "—")
        }).join("    ")
    }
    function refresh(): void {
        plot.requestPaint()
        if (plot.ready && animate && !AetherTheme.reducedMotion && visible) reveal.restart()
    }
    onSeriesChanged: {
        if (currentIndex >= count) currentIndex = -1
        refresh()
    }
    onKindChanged: refresh()
    onInksChanged: plot.requestPaint()
    onDomainChanged: plot.requestPaint()
    onLabelsChanged: plot.requestPaint()
    onCursorChanged: plot.requestPaint()
    onCompactChanged: plot.requestPaint()
    NumberAnimation {
        id: reveal
        target: plot
        property: "opacity"
        from: .4
        to: 1
        duration: AetherTheme.enter
    }
    Connections {
        target: AetherTheme
        function onReducedMotionChanged() {
            if (AetherTheme.reducedMotion && reveal.running) reveal.complete()
        }
    }

    contentItem: ColumnLayout {
        spacing: 10
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            visible: !chart.compact && !!text
            text: chart.title
            textFormat: Text.PlainText
            font.pixelSize: 17
            font.bold: true
            color: AetherTheme.ink
            elide: Text.ElideRight
            Accessible.role: Accessible.Heading
        }
        Flow {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            visible: !chart.compact && !!chart.domain
            spacing: 12
            Repeater {
                model: chart.compact ? [] : chart.series
                Row {
                    id: legend
                    required property int index
                    required property var modelData
                    spacing: 6
                    Rectangle {
                        anchors.verticalCenter: parent.verticalCenter
                        width: 9
                        height: 9
                        radius: AetherTheme.radius(3, "micro")
                        color: chart.colorAt(legend.index)
                    }
                    Text {
                        text: legend.modelData.name ?? String(legend.index + 1)
                        textFormat: Text.PlainText
                        color: AetherTheme.muted
                        font.pixelSize: 12
                        elide: Text.ElideRight
                        width: Math.min(implicitWidth, Math.max(1, chart.availableWidth - 20))
                    }
                }
            }
        }
        Canvas {
            id: plot
            objectName: chart.objectName + "-plot"
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Layout.fillHeight: true
            implicitHeight: chart.compact ? 38 : 180
            property bool ready: false
            readonly property real plotLeft: chart.compact ? 3 : Math.min(54, width * .22)
            readonly property real span: Math.max(1, width - plotLeft - (chart.compact ? 3 : 14))
            readonly property color muted: AetherTheme.muted
            readonly property color grid: AetherTheme.alpha(AetherTheme.muted, .16)
            readonly property bool bars: chart.kind === AetherChart.Bar
            activeFocusOnTab: !chart.compact && !!chart.domain
            Accessible.name: chart.Accessible.name
            Accessible.role: Accessible.Graphic
            onMutedChanged: requestPaint()
            onGridChanged: requestPaint()
            onWidthChanged: requestPaint()
            onHeightChanged: requestPaint()
            Component.onCompleted: { ready = true; requestPaint() }
            function xAt(i: int): real {
                if (chart.count <= 1) return plotLeft + span / 2
                return plotLeft + span * (bars ? (i + .5) / chart.count : i / (chart.count - 1))
            }
            function indexAt(x: real): int {
                const fraction = (x - plotLeft) / span
                const i = bars ? Math.floor(fraction * chart.count) : Math.round(fraction * (chart.count - 1))
                return Math.min(chart.count - 1, Math.max(0, i))
            }
            Keys.onPressed: event => {
                if (!chart.domain) return
                if (event.key === Qt.Key_Home) chart.currentIndex = 0
                else if (event.key === Qt.Key_End) chart.currentIndex = chart.count - 1
                else if (event.key === Qt.Key_Left) chart.currentIndex = Math.max(0, chart.cursor - 1)
                else if (event.key === Qt.Key_Right) chart.currentIndex = Math.min(chart.count - 1, chart.cursor + 1)
                else if (event.key === Qt.Key_Return || event.key === Qt.Key_Space) chart.activated(chart.cursor)
                else return
                event.accepted = true
            }
            HoverHandler {
                enabled: !chart.compact && !!chart.domain
                onPointChanged: if (hovered) chart.currentIndex = plot.indexAt(point.position.x)
            }
            TapHandler {
                enabled: !chart.compact && !!chart.domain
                onTapped: point => {
                    plot.forceActiveFocus(Qt.MouseFocusReason)
                    chart.currentIndex = plot.indexAt(point.position.x)
                    chart.activated(chart.cursor)
                }
            }
            Text {
                anchors.centerIn: parent
                visible: !chart.domain
                text: qsTr("暂无数据")
                color: AetherTheme.muted
            }
            AetherFocus { visible: plot.activeFocus }
            onPaint: {
                const p = getContext("2d")
                p.reset()
                if (!chart.domain || width < 10 || height < 10) return
                const top = chart.compact ? 3 : 10
                const bottom = height - (chart.compact ? 3 : 26)
                const range = chart.domain.high - chart.domain.low
                const yAt = v => bottom - (bottom - top) * (v - chart.domain.low) / range
                const baseline = yAt(0)
                const n = chart.count
                if (!chart.compact) {
                    p.font = "11px sans-serif"
                    p.fillStyle = muted
                    p.textAlign = "right"
                    p.textBaseline = "middle"
                    for (let k = 0; k <= chart.domain.ticks; ++k) {
                        const v = chart.domain.low + range * k / chart.domain.ticks
                        const y = yAt(v)
                        p.fillText(String(Number(v.toPrecision(3))), plotLeft - 7, y)
                        p.fillStyle = grid
                        p.fillRect(plotLeft, y, span, 1)
                        p.fillStyle = muted
                    }
                    if (baseline > top && baseline < bottom) p.fillRect(plotLeft, baseline, span, 1)
                    const stride = Math.max(1, Math.ceil(n / Math.max(1, Math.floor(span / 70))))
                    for (let i = 0; i < n; i += stride) {
                        p.textAlign = i === n - 1 ? "right" : i === 0 ? "left" : "center"
                        p.fillText(chart.labelAt(i), xAt(i), bottom + 16)
                    }
                    p.fillStyle = grid
                    p.fillRect(xAt(chart.cursor), top, 1, bottom - top)
                }
                const barWidth = span / n * .72 / chart.series.length
                for (let j = 0; j < chart.series.length; ++j) {
                    const color = chart.colorAt(j)
                    const values = chart.series[j].values ?? []
                    p.strokeStyle = color
                    p.lineWidth = 2.4
                    p.lineJoin = "round"
                    p.lineCap = "round"
                    // Build separate runs to avoid connecting across missing samples.
                    let start = 0
                    for (let i = 0; i <= values.length; ++i) {
                        const v = values[i]
                        if (Number.isFinite(v)) {
                            if (bars) {
                                const x = xAt(i) + (j - chart.series.length / 2) * barWidth
                                p.fillStyle = i === chart.cursor ? color : AetherTheme.alpha(color, .7)
                                p.fillRect(x, Math.min(yAt(v), baseline), barWidth * .94, Math.abs(baseline - yAt(v)))
                            } else {
                                if (start === i) { p.beginPath(); p.moveTo(xAt(i), yAt(v)) }
                                else p.lineTo(xAt(i), yAt(v))
                            }
                            continue
                        }
                        if (!bars && i > start) {
                            p.stroke()
                            if (chart.kind === AetherChart.Area) {
                                p.lineTo(xAt(i - 1), baseline)
                                p.lineTo(xAt(start), baseline)
                                p.closePath()
                                p.fillStyle = AetherTheme.alpha(color, .17)
                                p.fill()
                            }
                            for (let k = start; k < i; ++k) {
                                const selected = k === chart.cursor
                                if ((chart.compact || n > 40) && !selected && i - start > 1) continue
                                p.beginPath()
                                p.arc(xAt(k), yAt(values[k]), selected && !chart.compact ? 4.5 : 2.5, 0, 2 * Math.PI)
                                p.fillStyle = color
                                p.fill()
                            }
                        }
                        start = i + 1
                    }
                }
            }
        }
        Text {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            visible: !chart.compact && !!chart.domain
            text: chart.describe(chart.cursor)
            textFormat: Text.PlainText
            wrapMode: Text.Wrap
            color: AetherTheme.ink
            font.pixelSize: AetherTheme.type.caption.size
        }
    }
}
