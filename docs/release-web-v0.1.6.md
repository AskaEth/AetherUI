# Aether UI Web 0.1.6

本版基于 [Web 0.1.5](https://github.com/AskaEth/AetherUI/releases/tag/web/v0.1.5)，对应设计语言 `language/v0.1.0`。静态包和 npm 压缩包使用相同的 CSS 与 JavaScript。

## 主要变化

- 用 `Aether.transition.mount` 编排页面退出、渲染和进入。连续导航时保留最后一次请求。用 `data-ae-keep-alive` 标记播放器等需要保留的节点。取消切换会恢复节点及其原有样式，销毁时会释放缓存。
- 标签页和选择组支持 `data-ae-orientation="vertical"`。纵向标签页可用上、下方向键导航。
- 视频播放器在桌面端空闲时默认等待 1 秒再隐藏控件。触屏轻点画面可以切换控件显隐。窄容器会把次要操作折叠到“更多”菜单，键盘移动焦点时菜单会滚动到当前选项。
- 可选的 `danmakuInput` 接收弹幕文本。宿主通过 `onDanmaku` 或 `aether:video:danmaku` 事件处理发送和展示。

## 选择安装方式

从 [Web 0.1.6 Release](https://github.com/AskaEth/AetherUI/releases/tag/web/v0.1.6) 下载对应文件。

| 文件 | 用法 |
| --- | --- |
| `aether-ui-web-v0.1.6-dist.tar.gz` | 解压后直接引用 `aether.css` 和 `aether.js`，按需加载 `media/` 下的组件。共 18 个文件。 |
| `askaeth-aether-ui-0.1.6.tgz` | 放入项目根目录，执行 `npm install ./askaeth-aether-ui-0.1.6.tgz`。包名为 `@askaeth/aether-ui`，共 19 个文件。 |

升级时请整套替换样式和脚本。使用旧版播放器的项目若要保持原来的隐藏延迟，可显式设置 `autoHide: 2600`。路由、历史记录和数据加载由宿主负责。视频解码、全屏和画中画受浏览器能力限制。

## 验证

在不同窗口尺寸和缩放设置下用 Chrome 检查了画廊、示例和 Studio。发布前核对静态包与 npm 包中的 13 个运行时文件，并在离线项目中安装 npm 压缩包。跨平台令牌校验通过 1814 项，其中 Web 474 项。

[使用说明](https://github.com/AskaEth/AetherUI/blob/web/v0.1.6/platforms/web/README.md) · [组件目录](https://github.com/AskaEth/AetherUI/blob/web/v0.1.6/platforms/web/COMPONENTS.md) · [更新日志](https://github.com/AskaEth/AetherUI/blob/web/v0.1.6/platforms/web/CHANGELOG.md)
