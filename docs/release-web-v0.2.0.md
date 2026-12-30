# Aether UI Web 0.2.0

本版基于 [Web 0.1.6](https://github.com/AskaEth/AetherUI/releases/tag/web/v0.1.6)，对应设计语言 `language/v0.1.0`。可在[组件画廊](https://askaeth.github.io/AetherUI/showcase/)体验新控件和页面过渡。

## 主要变化

- 新增 Tooltip、Popover、ComboBox、MultiSelect、InputNumber、DatePicker、TimePicker 和 Pagination。动态插入控件后可调用 `Aether.enhance(container)` 初始化。
- Sidebar 支持分组、导航项、计数和键盘导航，可选桌面折叠按钮。窄屏下可展开分类菜单。
- 画廊将 53 个组件分为 11 类，按需加载当前分类。按 `/` 可跨分类搜索。切换分类保留圆角和容器表面设置。
- Tabs 和画廊切换时先淡出旧内容，再显示新内容。修复切换长短列表时侧栏、工具条和顶栏链接跳动的问题。
- `.ae-enter-stagger` 让直接子元素分批入场。新增可选的 `aether-navigation.css`，用于同源页面之间的浏览器原生过渡。开启系统减少动态效果后跳过动画。

## 安装和升级

从 [Web 0.2.0 Release](https://github.com/AskaEth/AetherUI/releases/tag/web/v0.2.0) 选择一种安装方式。

| 文件 | 用法 |
| --- | --- |
| `aether-ui-web-v0.2.0-dist.tar.gz` | 解压后引用 `aether.css` 和 `aether.js`，按需加载 `media/` 中的组件。共 19 个文件。 |
| `askaeth-aether-ui-0.2.0.tgz` | 下载到项目根目录，运行 `npm install ./askaeth-aether-ui-0.2.0.tgz`。包名为 `@askaeth/aether-ui`，共 20 个文件。 |

升级时请整套替换样式和脚本。要启用跨 URL 过渡，请在同源的起点页和目标页都紧接 `aether.css` 加载 `aether-navigation.css`。保留普通链接即可。跨源跳转、离线文件或浏览器不支持时，目标页仍可使用独立的分组入场动画。组件状态由各页面自行管理。

## 验证

在 Chrome 中检查 20 个 Web 页面，覆盖组件画廊的窄屏布局、快速连点、键盘导航、前进后退、跨源回退与减少动态效果。核对两份发行包中 14 个运行时文件的一致性，并在离线项目中安装 npm 压缩包。跨平台令牌校验通过 1814 项，其中 Web 474 项。

[使用说明](https://github.com/AskaEth/AetherUI/blob/web/v0.2.0/platforms/web/README.md) · [组件目录](https://github.com/AskaEth/AetherUI/blob/web/v0.2.0/platforms/web/COMPONENTS.md) · [更新日志](https://github.com/AskaEth/AetherUI/blob/web/v0.2.0/platforms/web/CHANGELOG.md)
