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

在本目录运行 `swift test`。Linux 只编译主题与令牌。Apple 平台还会编译 SwiftUI 组件。示例需在应用中验证动态字体、VoiceOver、输入法与焦点。参见[跨端进度](../../docs/native-preview.md)。
