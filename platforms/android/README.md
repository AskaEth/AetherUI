# AetherUI · Android Jetpack Compose 开发预览

Android 库模块使用 JDK 17、Gradle 9.9.3、AGP 9.5.3、Kotlin Compose 插件 2.5.0、Android SDK 37.1，最低 API 23。使用 AGP 的[内置 Kotlin](https://developer.android.com/build/migrate-to-built-in-kotlin)。在本目录执行 `gradle testDebugUnitTest assembleDebug assembleRelease`。AAR 输出在 `build/outputs/aar/`，没有发布到 Maven。

在兼容构建配置的应用中将这个目录作为库模块引入并添加项目依赖。单独复制 AAR 时宿主需另行声明 [build.gradle](build.gradle) 中的 Compose 依赖。

```kotlin
import dev.askaeth.aetherui.*

// 在 setContent 或 @Composable 中
AetherProvider(AetherTheme(palette = AetherPalette.Ice, containers = true)) {
    AetherCard { AetherBadge("在线", tone = AetherTone.Success) }
}
```

调试版可用 `setContent { AetherStudio() }` 运行[示例](src/debug/kotlin/dev/askaeth/aetherui/Studio.kt)。示例不进入 Release。`dark = null` 跟随系统。通过 `LocalAetherTheme.current` 读取解析值。卡片表面默认关闭，`AetherCard(container = true)` 局部开启。表面以令牌色预混为不透明色，不采样应用背景。输入和开关使用 Material 3，`reducedMotion` 控制进度、侧栏宽度和页面过渡。

## 导航与弹窗

`AetherSidebar` 的 `onCollapsedChange` 传 `null` 可隐藏折叠按钮。尾随闭包用于添加开关等可滚动内容。`AetherSelect` 可以复用侧栏的 `AetherItem` 列表和选中项，适合窄屏布局。

```kotlin
var page by rememberSaveable { mutableStateOf("plan") }
val pages = listOf(AetherItem("plan", "计划"), AetherItem("summary", "概览"))
Column {
    AetherSelect("页面", pages, page) { page = it }
    AetherView(page) { current ->
        Text(if (current == "plan") "专注计划" else "专注概览")
    }
}
```

将草稿保存在 `AetherView` 外。`AetherMenu` 回调返回操作 ID，宿主按需显示 `AetherDialog` 或 `AetherConfirmDialog`，在 `onDismiss` 与 `onConfirm` 中更新显示状态。确认弹窗默认聚焦取消按钮。

本机验证范围为 AAR 编译和 JVM 单测。TalkBack、系统字体、软键盘和真机触控仍需验证。参见[跨端进度](../../docs/native-preview.md)。
