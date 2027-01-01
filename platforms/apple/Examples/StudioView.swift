import AetherUI
import SwiftUI

struct StudioView: View {
    @State private var theme = AetherTheme(containers: true)
    @State private var title = "晨间阅读"
    @State private var progress = 0.4
    @State private var saved = false
    @State private var radius = 0
    @State private var page = "plan"
    @State private var collapsed = false
    @State private var showHelp = false
    @State private var showReset = false
    @State private var duration = "25"
    private let pages = [AetherItem("plan", "计划", icon: "✎"), AetherItem("summary", "概览", icon: "◎")]
    private let durations = [AetherItem("15", "15 分钟"), AetherItem("25", "25 分钟"), AetherItem("45", "45 分钟")]

    var body: some View {
        GeometryReader { bounds in
            HStack(spacing: 12) {
                if bounds.size.width >= 600 {
                    AetherSidebar("专注", items: pages, selection: $page, collapsed: $collapsed) {
                        AetherSwitch("减少动效", isOn: $theme.reducedMotion)
                    }
                }
                VStack(spacing: 12) {
                    HStack {
                        if bounds.size.width < 600 {
                            AetherSelect("页面", items: pages, selection: $page)
                        }
                        Spacer()
                        AetherMenu("更多", items: [
                            AetherItem("help", "使用说明"),
                            AetherItem("reset", "重置计划"),
                            AetherItem("export", "导出", enabled: false)
                        ]) { id in
                            if id == "help" { showHelp = true }
                            if id == "reset" { showReset = true }
                        }
                    }
                    AetherView(page: page) { key in
                        ScrollView {
                            AetherCard {
                                VStack(alignment: .leading, spacing: 16) {
                                    HStack {
                                        Text(key == "plan" ? "专注计划" : "专注概览").font(.title2.bold())
                                        Spacer()
                                        AetherBadge(saved ? "已保存" : "编辑中", tone: saved ? .success : .primary)
                                    }
                                    if key == "plan" {
                                        AetherTabs("圆角", options: ["默认", "柔和", "直角"], selection: $radius)
                                        AetherSwitch("容器表面", isOn: $theme.containers)
                                        AetherDivider()
                                        AetherTextField("任务", text: $title, error: title.isEmpty ? "请输入任务" : nil)
                                        AetherSelect("专注时长", items: durations, selection: $duration)
                                        AetherSlider("进度", value: $progress)
                                    } else {
                                        Text(title.isEmpty ? "未命名" : title)
                                        Text("\(duration) 分钟")
                                    }
                                    AetherProgress("完成比例", value: progress)
                                    AetherNotice("已完成 " + progress.formatted(.percent))
                                    if key == "plan" {
                                        AetherButton("保存计划") { saved = true }.disabled(title.isEmpty)
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        .padding()
        .sheet(isPresented: $showHelp) {
            AetherDialog("使用说明") { Text("编辑任务和时长，切换到概览查看进度。") }
                .frame(minWidth: 240, minHeight: 220)
        }
        .aetherConfirmDialog("重置计划？", message: "清除任务和进度，保留外观设置。",
                             isPresented: $showReset, confirm: "重置", danger: true) {
            title = ""
            duration = "25"
            progress = 0
            saved = false
            page = "plan"
        }
        .aetherTheme(theme)
        .onChange(of: radius) { theme.radius = AetherRadius(rawValue: $0) ?? .standard }
        .onChange(of: title) { _ in saved = false }
        .onChange(of: duration) { _ in saved = false }
        .onChange(of: progress) { _ in saved = false }
    }
}
