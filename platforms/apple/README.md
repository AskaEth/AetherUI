# AetherUI · SwiftUI 开发预览

通过 Xcode 的 Add Local Package 选择 `platforms/apple`，将 `AetherUI` 链接到 iOS 16+ 或 macOS 13+ 的应用。把 [StudioView.swift](Examples/StudioView.swift) 加到应用目标，在根视图中显示 `StudioView()`。尚未发布。

```swift
import AetherUI
import SwiftUI

struct Welcome: View {
    var body: some View {
        AetherCard { AetherBadge("在线", tone: .success) }
            .aetherTheme(AetherTheme(palette: .ice, containers: true))
    }
}
```

`dark: nil` 跟随系统。`@AetherAppearance` 可读取解析后的主题。`AetherCard(container: false)` 只覆盖当前卡片，布局间距保持不变。卡片使用系统材质与令牌透明度，减少透明度时回退到实色。减少动效时停用自定义按压与进度过渡。开关、滑块和分段选择器沿用系统交互及形状。

## 导航与弹窗

`AetherSidebar` 和 `AetherSelect` 可共用同一个 `Binding<String>` 作为选中项。侧栏设置 `collapsible: false` 可隐藏折叠按钮，尾随闭包接收可滚动的自定义内容。`AetherMenu` 将操作项 ID 交给调用方。三者均使用 `AetherItem` 数组。

```swift
@State private var page = "plan"
@State private var collapsed = false
private let pages = [AetherItem("plan", "计划"), AetherItem("summary", "概览")]

var body: some View {
    HStack {
        AetherSidebar("专注", items: pages, selection: $page, collapsed: $collapsed)
        AetherView(page: page) { current in
            Text(current == "plan" ? "专注计划" : "专注概览")
        }
    }
}
```

切页期间使用闭包传入的 `current` 绘制内容。需持久保留的草稿放在 `AetherView` 外。`.sheet` 中放入 `AetherDialog` 显示说明，自定义确认操作使用 `.aetherConfirmDialog`，仅确认后执行回调。系统或主题要求减少动效时跳过页面过渡。

在本目录运行 `swift test`。Linux 编译主题、令牌与导航状态。Apple 平台还会编译 SwiftUI 组件。示例需在应用中验证动态字体、VoiceOver、输入法与焦点。参见[跨端进度](../../docs/native-preview.md)。
