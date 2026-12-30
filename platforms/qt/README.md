# Aether UI for Qt 0.1.0

本目录提供静态 QML 组件库 `Aether.UI`、可选播放器模块 `Aether.Media` 和一个独立的原生画廊。模块使用 Qt Quick Templates 和 Qt Quick Controls，构建时将 [设计令牌](../../foundations/tokens.json) 嵌入 Qt 资源。程序离线运行，无需浏览器或 Web 服务。

[原生画廊截图](https://askaeth.github.io/AetherUI/showcase/qt/) · [更新日志](CHANGELOG.md) · [Qt 0.1.0 源码下载](https://github.com/AskaEth/AetherUI/releases/tag/qt/v0.1.0)

## 平台与构建

下载并解压 `askaeth-aether-ui-qt-0.1.0.tar.gz`，或使用仓库标签 `qt/v0.1.0` 的源码。以下命令均在解压后的 `askaeth-aether-ui-qt-0.1.0/` 或仓库根目录执行。

Linux、Windows 和 macOS 可以共用同一套 QML 和 C++ 源码。每个目标系统和处理器架构都需要单独构建并部署匹配的 Qt 库、QML 模块和插件。仓库中规划的 SwiftUI 和 WinUI 组件库是独立的原生实现，使用 Qt Quick 无需等待它们发布。

| 目标系统 | 构建工具示例 | Qt Quick 图形后端示例 | Aether UI 0.1.0 验证情况 |
| --- | --- | --- | --- |
| Linux | GCC、CMake、Ninja | OpenGL、Vulkan | ARM64、Qt 6.10.2，已实测 Wayland / OpenGL 和离屏软件渲染 |
| Windows | Visual Studio 2022、MSVC、CMake | Direct3D 11、Vulkan | 待构建和实机验证 |
| macOS | Xcode、Apple Clang、CMake | Metal | 待构建和实机验证 |

工具链以 [Qt 6.10 支持的平台](https://doc.qt.io/qt-6.10/supported-platforms.html) 为例。表中列出[可选的图形后端](https://doc.qt.io/qt-6/qtquick-visualcanvas-adaptations.html)，实际选择取决于 Qt 构建和设备驱动。Linux 上另验证了 XWayland 下的 OpenGL 离屏出图，独立 X11 会话和 Vulkan 尚未验证。移动端的触控热区、软键盘与安全区仍待适配。

### 构建依赖

需要 CMake 3.21 以上、C++20 编译器和 Qt 6.5 以上版本。安装 Qt Base、Declarative 的开发包，以及 Quick、Controls 的 Basic 样式、Templates、Layouts、Shapes、Effects、Qt Quick Dialogs、SVG 图像插件和对应的窗口平台插件。播放器和完整画廊测试还需 Qt Multimedia 的 QML 模块、音频输出插件和可用的多媒体后端。Linux 实测使用 FFmpeg 插件。测试另需 Qt Test。使用单独安装的 Qt 时，可通过 `CMAKE_PREFIX_PATH` 指定 Qt 的安装前缀。

### Linux 快速启动

```sh
./platforms/qt/run.sh
```

首次运行会构建本机程序，默认使用两个编译任务，构建和缓存存放在 `.tmp/aether-qt/`。后续运行复用构建目录。可以显式指定窗口平台和渲染方式。

```sh
QT_QPA_PLATFORM=wayland ./platforms/qt/run.sh
QT_QUICK_BACKEND=software ./platforms/qt/run.sh
```

### Windows 和 macOS 快速启动

在 Qt Creator 中打开 [CMakeLists.txt](CMakeLists.txt)，选择与目标架构匹配的桌面 Qt 套件，构建并运行 `aether-gallery`。下面是命令行构建示例，请按本机安装位置修改 Qt 路径。

**Windows x64** 使用 Visual Studio 2022 的开发者 PowerShell 和 MSVC 版 Qt。将 Qt 的 `bin` 加入当前终端的搜索路径，方便画廊加载运行库。

```powershell
$qtRoot = "C:/Qt/6.10.2/msvc2022_64"
$env:Path = "$qtRoot/bin;$env:Path"
cmake -S platforms/qt -B .tmp/qt-win -G "Visual Studio 17 2022" -A x64 "-DCMAKE_PREFIX_PATH=$qtRoot" -DBUILD_TESTING=OFF
cmake --build .tmp/qt-win --config Release --target aether-gallery
& ".tmp/qt-win/gallery/Release/aether-gallery.exe"
```

**macOS** 使用 Xcode 提供的 Apple Clang 和 Ninja，默认按当前 Mac 的架构构建。

```sh
cmake -S platforms/qt -B .tmp/qt-mac -G Ninja -DCMAKE_BUILD_TYPE=Release -DCMAKE_PREFIX_PATH="$HOME/Qt/6.10.2/macos" -DBUILD_TESTING=OFF
cmake --build .tmp/qt-mac --target aether-gallery
./.tmp/qt-mac/gallery/aether-gallery
```

### 桌面通用构建

已配置 Qt 和编译器的终端可用以下命令构建画廊和测试。只构建组件库时，改用 `-DAETHER_BUILD_GALLERY=OFF -DBUILD_TESTING=OFF` 并略过 `ctest`。

```sh
cmake -S platforms/qt -B .tmp/aether-qt-desktop -DCMAKE_BUILD_TYPE=Release -DBUILD_TESTING=ON
cmake --build .tmp/aether-qt-desktop --config Release --parallel 2
ctest --test-dir .tmp/aether-qt-desktop -C Release --output-on-failure
```

### 确认图形加速

页脚显示应用使用的窗口系统。“材质与色彩”页显示 Qt Quick 实际选择的渲染后端。Wayland 和 X11 都可使用 OpenGL。[Qt 窗口系统插件](https://doc.qt.io/qt-6/qpa.html)中的 `xcb` 用于 X11 客户端，在 Wayland 桌面上也可经 XWayland 连接。

在 Qt Creator 的运行环境中添加 `QSG_INFO=1`，可从应用输出查看[场景图渲染信息](https://doc.qt.io/qt-6/qtquick-visualcanvas-scenegraph.html)。Linux 下也可以在图形会话的终端中运行以下命令。

```sh
QSG_INFO=1 ./platforms/qt/run.sh
```

使用 OpenGL 时，查看日志里的 `OpenGL VENDOR` 与 `RENDERER`。本机验证时为 `freedreno` 和 `Adreno (TM) 840`。若显示 `llvmpipe`，OpenGL 调用走的是 CPU。`QT_QUICK_BACKEND=software` 会让 Qt Quick 使用软件渲染，背景模糊会回退到纯色。视频硬件解码由 Qt Multimedia 后端和系统驱动另行决定。

## 画廊

[Qt 组件清单与实现进度](COMPONENTS.md) 按 Web 画廊分类列出对应的 QML 类型、功能差异和适配范围。

| 页面 | 可以试用的行为 |
| --- | --- |
| 基础控件 | 启动、暂停和重置专注计时，在专注、短休息和长休息间切换。调整密度，开关容器表面，拖动滑块查看进度。 |
| 表单输入 | 编辑名称和多行备注。数字输入框与滑块同步，点击“应用时长”才重置计时。 |
| 选择控件 | 下拉切换分类，单选优先级，用三态复选框全选或取消重复日期。 |
| 反馈与浮层 | 观察状态徽标、行内提示和通知。用抽屉看详情，在对话框里改名，用气泡看分类，确认清除重复日期。 |
| 材质与色彩 | 对比纯色、云母、磨砂和高透，切换五套色卡。指针在玻璃台阶上移动时，高光随之变化。 |
| 页面动效 | 快速切换标签，观察旧视图退出、新视图进入和减少动效时的即时切换。 |
| [数据与状态](gallery/DataPage.qml) | 点击表头排序，翻页或从列表跳到对应记录，切换到加载、空状态和错误示例。点击重试可模拟重新加载。 |
| [桌面控件](gallery/DesktopPage.qml) | 浏览项目树，拖动分隔条，通过菜单、工具栏和命令面板操作同一组数据。右键点击“更多操作”打开上下文菜单。 |
| [输入与文件](gallery/UtilityPage.qml) | 选择颜色，录入桌面页的命令面板快捷键，选择或拖入本地文件，编辑路径列表，展开使用说明。 |
| [计划与筛选](gallery/SchedulePage.qml) | 按城市名称或拼音搜索，增删标签，选择日期和时间，查看开关组与实时预览。此页仅作演示，不会创建系统提醒。 |
| [布局与概览](gallery/DashboardPage.qml) | 查看顶栏、固定底栏、详情页头、指标卡、摘要和迷你趋势。切到“详情”，可用右侧属性栏调整内容面板。 |
| [图表与代码](gallery/ChartsPage.qml) | 在折线、面积与分组柱状图间切换。移动指针或用方向键查看数据，打开表格，试用代码换行和复制。 |
| [媒体播放](gallery/MediaPage.qml) | 在视频和音频间切换，播放项目自带的离线短片或打开本地文件。默认静音，离开页面时释放播放器。 |

侧栏支持上下方向键、Home、End 和滚动，窄窗口自动收起。右上角的日月按钮快速切换明暗，旁边的菜单提供跟随系统、浅色和深色。首次启动默认跟随系统，正常退出后通过 `QSettings` 保存主题模式。右上角还可统一调整圆角。

任务、计时、快捷键、示例色、文件选择、路径列表和计划选项在切换页面时保留，关闭画廊后清空。默认按 `Ctrl+Shift+P` 打开桌面控件页的命令面板。“输入与文件”页只展示本地文件名。“媒体播放”页在本机读取所选文件用于播放，画廊不会上传文件。

## 接入已有 Qt Quick 程序

将源码包解压后的顶层目录或完整仓库放在项目的 `vendor/AetherUI`，确保 `vendor/AetherUI/platforms/qt` 和 `vendor/AetherUI/foundations/tokens.json` 都存在。作为子目录使用时默认只编译控件库，画廊的品牌图形和测试代码不会进入宿主程序。

```cmake
find_package(Qt6 6.5 REQUIRED COMPONENTS Quick QuickControls2)
qt_standard_project_setup(REQUIRES 6.5)
add_subdirectory(vendor/AetherUI/platforms/qt aether-qt)
qt_add_executable(myapp main.cpp)
target_link_libraries(myapp PRIVATE AetherUIplugin Qt6::Quick Qt6::QuickControls2)
```

在应用的 QML 入口中导入模块即可使用。

```qml
import QtQuick
import Aether.UI

AetherWindow {
    width: 420
    height: 320
    visible: true

    AetherCard {
        container: true
        anchors.centerIn: parent

        AetherButton {
            text: "切换主题"
            variant: AetherButton.Primary
            onClicked: AetherTheme.dark = !AetherTheme.dark
        }
    }
}
```

### 控件与状态

- `AetherTheme` 是每个 QML 引擎共享的单例。`paletteName` 支持 `default / ice / blush / twilight / midnight`，`radiusMode` 支持 `default / subtle / none`，`density` 支持 `compact / comfortable / spacious`，`surface` 支持 `solid / mica / frosted / ultra`。`containers` 默认关闭，画廊启动时显式开启。`AetherTheme.systemDark` 反映 Qt 提供的系统配色。应用如需跟随系统，可在根项内设置 `Binding { target: AetherTheme; property: "dark"; value: AetherTheme.systemDark }`。三种主题模式的切换见[主窗口](gallery/Main.qml)。
- `AetherButton`、`AetherSwitch`、`AetherTextField`、`AetherSlider`、`AetherProgressBar` 和 `AetherTabs` 复用 Qt 控件的标准交互。标签用 `labels` 设置文本，监听 `currentIndexChanged`。输入框和纯图标按钮应提供 `Accessible.name`。
- `AetherTextArea` 提供自动换行的纯文本输入。`AetherInputNumber` 是可编辑的整数输入框，用 `from`、`to` 和 `stepSize` 约束范围，监听 `valueModified` 响应用户操作。
- `AetherCheckBox` 支持三态，`AetherRadioButton` 在同一父项内自动互斥。`AetherSelect` 继承 Qt ComboBox 的 `model`、`textRole` 和 `activated`。双向同步示例见 [SelectionPage.qml](gallery/SelectionPage.qml)。
- `AetherFormField` 组合 `label`、`mandatory` 必填标记、`hint` 和 `error`，错误文案优先。将输入控件写在字段内部，设置 `Layout.fillWidth: true` 和对应的 `Accessible.name`。校验逻辑由宿主提供。设为 `orientation: Qt.Horizontal` 可将标签和输入并排，空间不足时自动堆叠。
- `AetherActionGroup` 和 `AetherSwitchGroup` 接收按钮或开关，支持 `orientation`、`alignment` 和 `spacing`。超出可用宽度时改用竖排。参考[表单输入页](gallery/FormPage.qml)与[计划与筛选页](gallery/SchedulePage.qml)。
- `AetherComboBox` 和 `AetherMultiSelect` 的 `model` 接收字符串数组，或带 `text`、可选 `keywords` 和 `enabled` 的对象数组。前者用 `currentIndex` 与 `activated(index)`，后者用 `selectedIndexes` 与 `edited(indexes)`。索引对应未过滤的数组，从 0 开始。搜索时方向键跳过禁用项，回车确认，Esc 关闭。搜索框为空时退格移除最后一个可编辑标签。
- `AetherDatePicker` 用本地日历日期设置 `value`、`minimumDate` 和 `maximumDate`，通过 `edited(day)` 接收选择。日历从周一开始，用方向键按天或周移动，Home 和 End 跳至周首和周末，PageUp 和 PageDown 翻月。回车确认，Esc 取消。
- `AetherTimePicker` 的 `value`、`minimum`、`maximum` 均为从当地零时起算的秒数，范围为 0 至 86399。`stepSize` 为正秒数，以 `minimum` 为起点。面板只提供可选的时间，按需显示秒列，确认后发出 `edited(seconds)`。两个选择器都可读取 `acceptableInput` 检查传入值。
- `AetherPathListEditor.items` 为字符串列表。新增和行内编辑时会去掉首尾空白并拒绝空值，按 Esc 可放弃编辑。监听 `edited(paths)` 接收变更。组件只操作路径文本，不读写磁盘。
- `AetherBadge`、`AetherAlert` 和 `AetherToast` 支持 `info / success / warning / danger`。行内提示设置 `dismissible: true` 后通过 `onDismissed` 处理关闭。通知调用 `show("已保存", "success")`，最多保留三条，悬停暂停自动关闭，`timeout: 0` 可禁用计时。要跨页保留通知，可把实例放在窗口里。
- `AetherDialog`、`AetherConfirmDialog`、`AetherDrawer` 和 `AetherPopover` 使用 `open()` 和 `close()`。确认框默认聚焦取消按钮，清除操作写在 `onAccepted` 里。气泡默认显示在父控件下方，参考 [FeedbackPage.qml](gallery/FeedbackPage.qml)。
- `AetherSidebar` 接收包含 `text` 和 `glyph` 的列表，`glyph` 是 24 × 24 坐标系中的 SVG 描边路径。用 `currentIndex` 选中页面，用 `collapsible` 控制是否提供折叠按钮。每项可设 `meta` 显示计数，`enabled: false` 会禁止点击并让键盘导航跳过该项。
- `AetherList` 的默认委托接受字符串或含 `text`、`description`、`meta`、`glyph`、`enabled` 的对象。`AetherTable` 用 `columns` 描述列的 `key`、`title` 和最小 `width`，用 `model` 提供记录数组。通过 `sortRequested(key, descending)` 处理排序。列表和表格从 0 开始计行，`AetherPagination.currentPage` 从 1 开始计页。
- `AetherTreeView` 接收层级模型，参考 [ProjectModel](gallery/projectmodel.h)。`AetherSplitView` 沿用 Qt 的 `SplitView` 附加属性，双栏时聚焦分隔条按方向键调整 8 个逻辑像素，按住 Shift 调整 40 个。
- `AetherMenuBar` 与 `AetherContextMenu` 可共用 `AetherMenuItem`。`AetherCommandPalette.commands` 接收含 `key`、`text` 和可选 `keywords`、`enabled` 的命令数组，用 `triggered(key)` 执行动作。`AetherKeySequenceEdit.recorded(value)` 返回可用于 `Shortcut.sequence` 的单组快捷键。
- `AetherColorPicker` 用 `value` 设置颜色，监听 `edited` 接收修改。`AetherDropZone.extensions` 接收不带点的扩展名，`multiple` 控制多选。监听 `accepted` 后读取 `files` 中的本地 URL。文件存在性、类型与内容校验由应用负责。
- `AetherView.page` 接收一个 `Component`，先退出旧页面再创建新页面。连续请求以最后一次为准。切换后旧页面会释放，需要保留的模型应放在视图外，参考 [Session.qml](gallery/Session.qml)。
- `AetherSurface` 和 `AetherCard` 可指定独立的背景项 `backdrop` 和该项坐标系中的 `sampleRect`。显式提供背景时才会采样和模糊，避免为每张卡片重复采样。不要将包含当前表面的祖先设为背景。软件后端会将采样面回退为实色。模糊仅用于应用内的内容，不要求桌面合成器支持窗口背景模糊。
- 通过 `AetherTheme.reducedMotion` 和 `AetherTheme.reducedTransparency` 分别关闭动画与透明效果。当前由宿主或画廊设置，尚未自动读取各桌面环境的辅助功能偏好。

### 自定义侧栏与数据展示

`AetherSidebar.model` 默认为空。可以将表单控件直接放在侧栏内，或用 `customContent` 显式指定。导航项和表单共用滚动区，标题、页脚和折叠按钮留在滚动区之外。折叠会保留控件实例和输入值。

```qml
import QtQuick
import QtQuick.Layouts
import Aether.UI

AetherSidebar {
    height: 320
    expandedWidth: 260
    title: "外观"
    AetherFormField {
        label: "浓度"
        AetherSlider {
            Layout.fillWidth: true
            Layout.minimumWidth: 0
            Accessible.name: "浓度"
            value: 0.5
        }
    }
    AetherColorPicker { Layout.fillWidth: true }
}
```

- `AetherTopBar` 和 `AetherBottomBar` 用 `title`、`labels`、`currentIndex` 设置标题和导航。直接写入按钮或开关即可添加操作。固定位置由宿主布局决定，参考[主窗口的底栏](gallery/Main.qml)。
- `AetherDetailHeader` 支持 `cover` 或 `glyph`、标题、说明、元信息与操作。`AetherStatCard` 的附加区域可直接放入 `AetherSparkline`。`AetherSummary.items` 接收含 `key`、`value` 和可选 `tone` 的数组。`AetherContentPanel` 接收正文、控件和 `actions`，`alignment` 控制标题、说明和操作的对齐。
- `AetherChart.kind` 可用 `AetherChart.Line`、`AetherChart.Area` 或 `AetherChart.Bar`。`labels` 为横轴标签，`series` 为含 `name`、`values` 和可选 `color` 的数组。用 `null` 表示缺测。替换整个数组可刷新图表。焦点在图表时可按左右方向键、Home 和 End 查看各点，按回车触发 `activated(index)`。
- `AetherCodeCard` 接收 `code`、`title` 和 `language`。支持 `js`、`javascript`、`qml`、`cpp`、`json` 的基础词法着色，其他语言按纯文本展示。用 `wrap` 和 `lineNumbers` 控制换行和行号，`copy()` 复制完整源码。

### 播放器模块

只使用常规控件时，宿主项目继续链接 `AetherUIplugin`。如需播放器，再链接 `AetherMediaplugin`，在使用它的页面导入 `Aether.Media`。部署时需包含 `QtMultimedia` 的运行时模块。构建系统将播放器设为按需编译，测试媒体只嵌入画廊。

```qml
import QtQuick
import Aether.Media

AetherVideoPlayer {
    width: 560
    title: "本地视频"
    source: Qt.resolvedUrl("demo.mp4")
    muted: true
}
```

- `AetherMediaPlayer` 用 `source` 播放单个 URL，或设置 `queue` 和可选的 `titles`。队列非空时优先使用队列。`select(index, start)` 切换曲目，`play()`、`pause()`、`stop()` 和 `seek(ms)` 控制播放。`compact` 可隐藏标题，`showQueue` 可显示列表。`volume` 取 0 至 1，`muted` 控制静音。
- `AetherVideoPlayer` 可设置 `source`、`poster`、`title`、`muted` 和 `cues`。每条字幕包含以毫秒为单位的 `start`、`end` 以及 `text`，`captions` 控制显示。`transport` 提供同一套播放控制。画面聚焦后，空格或 K 播放和暂停，左右键定位，上下键调节音量，M 静音，C 切换字幕，F 切换全屏，Esc 退出全屏。
- `AetherVideoPlayer.audioOnly` 在 Qt Quick 纯软件渲染模式下为真，此时显示提示并保留音轨、字幕和播放控制。视频画面需要图形后端，例如本机验证的 Wayland / OpenGL。
- `live` 仅改变控制栏，隐藏定位和倍速。支持的媒体格式与网络源取决于目标机器的 Qt Multimedia 后端。播放器没有内置串流协议、画中画、弹幕或数字版权管理实现。

### 动效范围

- 侧栏的折叠和展开共用一个进度值，宽度在 72 和 `expandedWidth`（默认 212）个逻辑像素间过渡，标题、标签和页脚同步淡入淡出。连续点击会从当前位置反向过渡。`AetherSidebar.transitioning` 可用于判断动画是否完成。
- 折叠面板的高度、透明度和箭头角度同步变化。常规菜单与单选下拉框淡入淡出，搜索结果面板淡入，列表项有选中与悬停反馈。展开树节点时指示箭头旋转，表格切换数据时行内容淡入。路径行支持进入与移除过渡。
- `AetherMotion` 用 `shown` 控制显示。可选 `Fade`、`Rise`、`Scale`，可用 `delay` 错峰进入，`appear` 在创建时入场，`collapse` 让高度随进度收起。调用 `enter()`、`exit()` 或 `remove()` 时可以中途反向。`removed` 发出后，由宿主删除模型项或动态对象。示例见[页面动效](gallery/MotionPage.qml)。
- `AetherTheme.reducedMotion` 开启后，侧栏和折叠面板会立即到达目标状态。画廊中可在“基础控件”页切换“减少动效”。

## 验证

```sh
./platforms/qt/run.sh --test
cmake --build .tmp/aether-qt/build --target all_qmllint
QT_QPA_PLATFORM=wayland .tmp/aether-qt/build/tests/aether-qt-tests
```

前一项用 Qt Test 在离屏软件后端运行 100% 和 150% 两组回归，最后一项需要可用的 Wayland 会话。覆盖侧栏动画与反向切换、减少动效、键盘导航、中文预编辑与提交、多行备注、数字与滑块联动、三态选择、通知队列、对话框焦点与取消、窄屏适配、视图释放、计时状态、材质回退与中断过渡。新增回归覆盖明暗模式菜单、排序与翻页、加载和重试、树节点选择、分栏调节、命令搜索、右键菜单、快捷键录入、颜色输入、文件 URL 过滤、折叠面板、搜索与多选、闰日和跨月、时间步长、路径编辑、自定义侧栏、图表取值、代码复制和动态内容。播放器回归使用随画廊打包的演示片，默认静音，覆盖播放、暂停、定位、拖动进度、字幕、队列切换和切页释放。离屏测试另检查全屏切换和焦点恢复。系统文件与颜色对话框、实际跨应用拖放仍需手动检查。测试通过 `QInputMethodEvent` 注入中文组字和提交事件，真实输入法候选窗的位置与选词仍需配合目标桌面环境检查。

## 重建发行包

要复现已发布的归档，请在 `qt/v0.1.0` 标签对应的仓库根目录使用 Python 3 运行[打包脚本](https://github.com/AskaEth/AetherUI/blob/qt/v0.1.0/platforms/qt/tools/package.py)。默认输出目录为 `.tmp/release-qt-v0.1.0/`。归档包含随包文档，主分支的文档更新也会改变归档摘要。脚本检查随包文档的本地链接，按路径排序文件，固定归档时间和权限，并打印 SHA-256。第二条命令会在同一环境中重新生成归档数据，与现有文件逐字节比对。

```sh
python3 platforms/qt/tools/package.py
python3 platforms/qt/tools/package.py --check
```
