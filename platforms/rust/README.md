# Aether UI · Rust / Iced

适用于 Iced 0.14 桌面应用的本地 Cargo 库。当前为开发预览，包名 `aether-iced`，尚未发布到 crates.io。应用持有主题、表单和导航状态，控件通过 Iced 消息报告操作。

[浏览 12 组宽窄屏预览](https://askaeth.github.io/AetherUI/studio/#rust) · [画廊源码](examples/gallery/main.rs) · [组件用法](examples/gallery/pages.rs) · [跨端对照](../../docs/native-preview.md)

## 运行画廊

从本目录运行。使用 Rust 2024 工具链，中文界面需要系统安装可显示中文的字体。首次构建需下载 Cargo 依赖。

```sh
cargo run --locked --example gallery
cargo run --locked --example gallery -- --dark --narrow
cargo run --locked --no-default-features --example gallery
```

默认启用 wgpu 和 tiny-skia。可用 `ICED_BACKEND=wgpu` 或 `ICED_BACKEND=tiny-skia` 指定后端。第三条命令只构建软件后端。画廊会把实际后端输出到终端，也可在「外观与动效」查看。

- 宽屏侧栏可折叠，窗口宽度低于 740 逻辑像素时改用顶部分类选择器。按 Ctrl/Cmd + K 搜索分类，回车选择首个匹配项。按 Ctrl/Cmd + B 切换侧栏，Esc 关闭浮层或退出全屏。
- 在「表单输入」选择工作日、修改时长，切换到「浮层反馈」打开计划。半选状态下全选工作日，周末选择保持不变。表单和外观只保存在当前应用内存里。
- 在「图表趋势」用鼠标或左右键选点。「桌面布局」支持拖动分栏，用右键或 Shift + F10 打开布局菜单。媒体页可用空格播放或暂停，左右键跳转五秒。

## 接入

在应用的 `Cargo.toml` 添加路径依赖，按实际目录修改路径。库重新导出 `iced`，宿主与组件使用相同类型。

```toml
[dependencies]
aether-iced = { path = "../AetherUI/platforms/rust" }
```

下面的 `src/main.rs` 演示如何同步应用主题、卡片和开关。

```rust
use aether_iced::{Aether, iced};
use iced::{Element, widget::container};

#[derive(Debug, Clone)]
enum Message {
    Dark(bool),
}

fn update(ui: &mut Aether, message: Message) {
    match message {
        Message::Dark(value) => ui.dark = value,
    }
}

fn view(ui: &Aether) -> Element<'_, Message> {
    let control = ui.switch("深色模式", ui.dark, Message::Dark);
    container(ui.card(control)).padding(24).into()
}

fn main() -> iced::Result {
    iced::application(
        || Aether { containers: true, ..Aether::default() },
        update,
        view,
    )
    .theme(|ui: &Aether| ui.theme())
    .run()
}
```

## 组件清单

按用途与 Flutter 的 66 项对照。下表都是 `Aether` 上的方法。辅助构造器、状态类型和同一控件的样式变体不另计。各端的交互细节与系统集成范围有差异。

| 分类 | 数量 | 方法 |
| --- | ---: | --- |
| 基础控件 | 10 | `card`、`button`、`badge`、`notice`、`text_field`、`switch`、`slider`、`progress`、`divider`、`tabs` |
| 导航与浮层 | 6 | `sidebar`、`menu`、`select`、`dialog`、`confirm_dialog`、`view` |
| 表单 | 6 | `check_box`、`radio`、`text_area`、`input_number`、`multi_select`、`form_field` |
| 浮层与反馈 | 6 | `drawer`、`toast`、`tooltip`、`popover`、`skeleton`、`spinner` |
| 数据展示与内容状态 | 5 | `list`、`table`、`pagination`、`empty_state`、`error_state` |
| 内容与导航 | 10 | `stat_card`、`summary`、`detail_header`、`content_panel`、`code_card`、`breadcrumb`、`accordion`、`tree_view`、`command_palette`、`tool_bar` |
| 图表与媒体 | 4 | `chart`、`sparkline`、`video_player`、`media_queue` |
| 高级输入与文件 | 7 | `combo_box`、`date_picker`、`time_picker`、`color_picker`、`key_sequence_edit`、`path_list_editor`、`drop_zone` |
| 桌面布局与动效 | 12 | `action_group`、`switch_group`、`top_bar`、`bottom_bar`、`status_bar`、`menu_bar`、`context_menu`、`split_view`、`surface`、`scroll_bar`、`focus`、`motion` |

## 主题与动效

- `Aether::default()` 使用浅色、标准色卡、标准圆角、舒适密度和磨砂档位。`containers` 默认关闭。画廊显式开启容器表面。`surface(child, Some(true))` 只为该容器开启外壳，`None` 跟随主题。
- 五套色卡各自包含明暗两套、每套 26 个颜色角色。三档圆角、三档密度和四档表面可独立切换。由宿主将系统偏好传入 `reduced_motion` 与 `reduced_transparency`。
- `glass` 可使用 `Frost::prepare(ui, width, height, rgba)` 生成的应用内背景缓存。输入为宿主提供的不透明 RGBA 像素。背景变化后重新生成，避免每帧计算。普通卡片使用预混色。缺少缓存、圆角或模糊档位不匹配、减少透明度时，磨砂卡片回退到普通卡片。组件不读取桌面或其他窗口。
- `sidebar` 接受可选的折叠消息与自定义表单区域。展开后表单与导航一起滚动，收起时只显示短标记。`Slide` 控制可反向的宽度动画。
- `Transition::request` 记录目标，`advance` 接收经过的毫秒数。`view` 只构建活动页，旧页退场 140 毫秒，新页入场 220 毫秒。连续操作以最后一次选择为准。画廊在退场时丢弃旧页消息，切页后保留数据、表单与外观。没有动画、播放或加载任务时停止帧计时。

## 数据与宿主职责

- `check_box` 接受布尔值或 `None`（半选）。`multi_select` 使用可换行的选项组。`ColorInput::edit` 接受 `#RRGGBB` 和 `#AARRGGBB`，保留未完成的草稿与最后一次有效颜色。日期、时间、颜色和快捷键的状态类型见 [inputs.rs](src/inputs.rs)。快捷键冲突与系统级注册由宿主处理。
- `Item` 可设置选中或禁用。表格排序与分页数据由宿主持有。`TreeNode` 只展示已展开的子树。弹层的关闭消息、焦点和快捷键由应用管理。`focus` 接受宿主传入的聚焦状态。
- `drop_zone` 展示文件名与校验结果。画廊接收窗口拖放事件，「选择文件」使用示例列表。`DropSelection` 检查数量和扩展名。系统选取器、权限管理和内容读取由宿主负责。
- `video_player` 接受画面和播放状态，向宿主发出 `MediaAction`。`Player::apply` 可处理本地状态。画廊用 [Canvas 绘制无声动画](examples/gallery/visual.rs)，支持进度、字幕、音量状态、全屏、模拟直播回看及队列。实际解码、音频输出和网络缓冲由应用接入。

## 重新生成 Studio 截图

从本目录运行。命令直接用 Iced 的 tiny-skia 渲染画廊组件树，无需桌面窗口。图像按 1.5 倍输出，宽屏为 1500 × 1200，窄屏为 588 × 1200。

```sh
cargo run --locked --example gallery -- --capture ../../.tmp/rust-gallery
cargo run --locked --example gallery -- --dark --narrow --capture ../../.tmp/rust-gallery
```

核对两套各 12 个分类后，将 `rust-*.png` 同步至 [Studio 图片目录](../../studio/images/)。

## 验证

```sh
cargo fmt --check
cargo test --locked --all-targets
cargo test --locked --all-targets --no-default-features
cargo clippy --locked --all-targets -- -D warnings
python3 ../../tools/token-check/native_tokens.py --platform rust
```

ARM64 Linux、Rust 1.101.0 上两种构建配置均通过 32 项测试，包括[模型与边界](tests/models.rs)、[画廊与 Iced 事件](examples/gallery/tests.rs)和渲染测试。覆盖 320、392、740 和 1000 逻辑像素宽度。Release 画廊在 Wayland 下分别使用 Vulkan（Adreno 840）与 tiny-skia 显示首帧。

中文预编辑与提交使用模拟输入法事件。系统候选窗口、实际文件拖放、读屏、跨屏缩放、X11 会话、Windows 与 macOS 仍待实测。

[设计令牌](src/tokens.rs)通过[共享生成器](../../tools/token-check/native_tokens.py)生成并随库提交。更新共享值后用 `python3 ../../tools/token-check/native_tokens.py --platform rust --write` 同步。运行应用时无需 Python。
