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

调试版可用 `setContent { AetherStudio() }` 运行[示例](src/debug/kotlin/dev/askaeth/aetherui/Studio.kt)。示例不进入 Release。`dark = null` 跟随系统。通过 `LocalAetherTheme.current` 读取解析值。卡片表面默认关闭，`AetherCard(container = true)` 局部开启。表面以令牌色预混为不透明色，不采样应用背景。输入和开关使用 Material 3，`reducedMotion` 控制自定义进度过渡。

本机验证范围为 AAR 编译和 JVM 单测。TalkBack、系统字体、软键盘和真机触控仍需验证。参见[跨端进度](../../docs/native-preview.md)。
