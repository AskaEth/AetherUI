# Aether UI for Qt 0.1.0

首个 Qt Quick 源码发行版，标签为 `qt/v0.1.0`，对应设计语言 `language/v0.1.0`。可先浏览[原生画廊截图](https://askaeth.github.io/AetherUI/showcase/qt/)。

## 主要功能

- `Aether.UI` 提供 68 个公开 QML 类型，包括桌面菜单、树形视图、可折叠属性侧栏、日期与时间选择器、图表和代码卡片。
- 支持跟随系统配色、明暗主题、圆角与密度切换、磨砂表面、页面过渡和减少动效。
- 可选的 `Aether.Media` 提供音频和视频两个播放器。13 页原生画廊包含离线演示片，默认静音。

## 下载与使用

在 [Qt 0.1.0 Release](https://github.com/AskaEth/AetherUI/releases/tag/qt/v0.1.0) 下载 `askaeth-aether-ui-qt-0.1.0.tar.gz`。压缩包内含源码、设计令牌、画廊、测试、文档和许可文件。请保留解压后的目录结构。

需要 CMake 3.21 以上、C++20 编译器、Qt 6.5 以上及 Qt Quick Controls。使用播放器时还需 Qt Multimedia 的 QML 模块和多媒体后端。Linux 下从解压目录运行画廊。

```sh
./platforms/qt/run.sh
```

也可以用 Qt Creator 打开 `platforms/qt/CMakeLists.txt`。接入已有应用时，通过 `add_subdirectory` 引入 `platforms/qt`，链接 `AetherUIplugin`，再在 QML 中使用 `import Aether.UI`。完整接入示例见包内 `platforms/qt/README.md`。

## 验证与限制

在 Linux ARM64、Qt 6.10.2 下，Wayland / OpenGL 和 100%、150% 两组离屏软件渲染回归各通过 23 项检查。XWayland 已验证 OpenGL 离屏出图。独立 X11 会话、Windows 和 macOS 仍待验证。纯软件渲染时磨砂背景回退到纯色，视频播放器只播放音轨。

[使用说明](https://github.com/AskaEth/AetherUI/blob/qt/v0.1.0/platforms/qt/README.md) · [组件清单](https://github.com/AskaEth/AetherUI/blob/qt/v0.1.0/platforms/qt/COMPONENTS.md) · [更新日志](https://github.com/AskaEth/AetherUI/blob/qt/v0.1.0/platforms/qt/CHANGELOG.md)
