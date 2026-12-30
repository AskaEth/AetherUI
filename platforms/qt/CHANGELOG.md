# Aether UI for Qt 更新日志

## 0.1.0 — qt/v0.1.0

2026-12-31 · 设计语言 `language/v0.1.0` · [发布说明与下载](https://github.com/AskaEth/AetherUI/releases/tag/qt/v0.1.0)

首个 Qt Quick 源码发行版。可在[画廊截图](https://askaeth.github.io/AetherUI/showcase/qt/)中预览原生界面，或按[构建说明](README.md)在本机运行画廊。

- `Aether.UI` 提供 68 个公开 QML 类型，覆盖表单、导航、弹层、桌面操作、图表、代码和状态展示。可滚动侧栏支持导航列表和自定义表单，折叠时保留控件状态。
- `AetherTheme` 支持跟随系统配色、浅色和深色模式，提供五套色卡、三档圆角、三档密度和四种表面。可关闭动效、降低透明度。
- `AetherView` 在切页时先退出旧内容，再加载新页面。`AetherMotion` 支持淡入、上移、缩放、错峰和退场移除。
- 可选模块 `Aether.Media` 提供音频和视频两个播放器，支持播放队列、进度定位、倍速、定时字幕和全屏。常规控件可单独构建。
- 随包附带 13 页原生画廊、离线演示片和 Qt Test 回归用例。各项能力与平台差异见[组件清单](COMPONENTS.md)。
