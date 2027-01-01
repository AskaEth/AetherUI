import AetherUI
import SwiftUI

struct StudioView: View {
    @State private var theme = AetherTheme(containers: true)
    @State private var title = "晨间阅读"
    @State private var progress = 0.4
    @State private var saved = false
    @State private var radius = 0
    var body: some View {
        ScrollView {
            AetherCard {
                VStack(alignment: .leading, spacing: 16) {
                    HStack {
                        Text("专注计划").font(.title2.bold())
                        Spacer()
                        AetherBadge(saved ? "已保存" : "编辑中", tone: saved ? .success : .primary)
                    }
                    AetherTabs("圆角", options: ["默认", "柔和", "直角"], selection: $radius)
                    AetherSwitch("容器表面", isOn: $theme.containers)
                    AetherDivider()
                    AetherTextField("任务", text: $title, error: title.isEmpty ? "请输入任务" : nil)
                    AetherSlider("进度", value: $progress)
                    AetherProgress("完成比例", value: progress)
                    AetherNotice("已完成 " + progress.formatted(.percent))
                    AetherButton("保存计划") { saved = true }.disabled(title.isEmpty)
                }
            }.padding()
        }
        .aetherTheme(theme)
        .onChange(of: radius) { theme.radius = AetherRadius(rawValue: $0) ?? .standard }
        .onChange(of: title) { _ in saved = false }
        .onChange(of: progress) { _ in saved = false }
    }
}
