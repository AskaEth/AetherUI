# Aether Media · 通用媒体组件与音乐流媒体示例

[返回 README](../README.md) · [打开听音室](../showcase/examples/music-streaming/index.html) · [展示中心](../showcase/index.html#examples)

通用媒体组件分布在 `platforms/web/dist/media/`，提供播放控制条、媒体列表/队列与时间同步文本面板；下面的音乐流媒体场景是它们的一个组合示例。在文件管理器双击 `showcase/examples/music-streaming/index.html` 即可离线试听。四首原创器乐由页面合成，配有封面和按小节同步的短诗。在「音乐库 → 添加音乐」里多选本地文件，点曲目开始播放。导入只在当前页面有效，文件留在本机。

桌面用「迷你模式」腾出浏览空间；手机切到「音乐库」或「歌词」时，底部显示同一音源的迷你播放带。点「播放队列」切歌或移除曲目。库和队列来自同一列表，移除也会从库里消失。点歌词行定位，键盘可用上下键浏览、回车或空格定位。

## 独立快速上手

通用媒体组件现已随发行包分发到 `platforms/web/dist/media/`（npm 包内为 `@askaeth/aether-ui/media/*`），发行包同时包含 [README](../platforms/web/README.md) 与 [COMPONENTS.md](../platforms/web/COMPONENTS.md) 组件目录，但不包含 `showcase/` 展示页、快速上手页或本示例项目；中英文快速上手页位于 `showcase/quickstart.html` 与 `showcase/quickstart.en.html`。新建空目录，从 `platforms/web/dist/` 复制 `aether.css`、`aether.js` 到页面根目录，并把 `platforms/web/dist/media/` 复制为同级的 `media/` 目录，按下图布局摆放；在它们**同级**新建 `listen.html`：

```text
听音室/
  listen.html
  aether.css  aether.js
  media/
    player.js  transport.css  transport.js
```

将以下内容完整粘贴到 `listen.html`，保存为 UTF-8，双击打开并选择本地音频。首曲默认暂停，点播放即可听。这个最小页面只加载播放核心与传输组件。

```html
<!doctype html>
<html lang="zh-CN" data-ae-theme="light" data-ae-radius="subtle">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>我的播放器</title>
  <link rel="stylesheet" href="./aether.css">
  <link rel="stylesheet" href="./media/transport.css">
  <script src="./aether.js" defer></script>
  <script src="./media/player.js" defer></script>
  <script src="./media/transport.js" defer></script>
</head>
<body>
  <label>添加音乐 <input id="files" type="file" accept="audio/*" multiple></label>
  <audio id="audio" preload="metadata"></audio>
  <div id="player"></div>
  <script>
    document.addEventListener('DOMContentLoaded', () => {
      const m = Aether.media;
      const p = m.createPlayer(document.getElementById('audio'));
      const cleanup = [m.mountTransport(document.getElementById('player'), p)];
      const files = document.getElementById('files');
      files.addEventListener('change', () => {
        p.addFiles(files.files);
        files.value = '';
      });
      window.addEventListener('pagehide', event => {
        if (event.persisted) return p.pause();
        cleanup.forEach(dispose => dispose());
        p.destroy();
      });
    });
  </script>
</body>
</html>
```

## 按需组合

基础依赖是公共 `dist/aether.css`、`dist/aether.js` 与 `dist/media/player.js`。播放控制条、通用列表/队列和时间同步文本面板均分布在 `platforms/web/dist/media/`（npm 子路径 `@askaeth/aether-ui/media/*`），在加载时注册到 `window.Aether.media`；示例目录 `showcase/examples/music-streaming/` 只保留页面专用的 `index.html`、`demo.js`、`demo.css` 与 `art/`，其中 `demo.js` 引用分发组件并按音乐场景传入文案与数据。按上例先加载 `aether.css`、`aether.js`，再加载 `player.js`，随后按需加载各组件的同名 `.css` 与经典 `defer` 脚本，最后挂载。各工厂接收空容器元素，自带玻璃卡片，返回清理函数；网格子项建议 `min-width: 0`。

| `dist/media/` 内的组件文件 | 调用 | 用途 |
| --- | --- | --- |
| `transport.css`、`transport.js` | `m.mountTransport(root, p)` | 封面、进度、音量、上下一条、循环与随机 |
| 同上 | `m.mountTransport(root, p, { compact: true })` | 迷你播放条，定位与安全区由宿主负责 |
| `list.css`、`list.js` | `m.mountList(root, p)` | 通用媒体列表：搜索、分组、文件选择、当前项 |
| 同上 | `m.mountList(root, p, { variant: 'queue', heading, ... })` | 播放队列模式：移除条目与稳定顺序；标题、单位、文案等通过选项覆盖 |
| `timed-text.css`、`timed-text.js` | `m.mountTimedText(root, p, { textKey, heading, ... })` | 时间同步文本跟随与定位、纯文本或空状态；默认读取 `track.timedText` |

例如在 `listen.html` 的 `<head>` 中增加 `./media/timed-text.css` 和 `./media/timed-text.js`，在正文放 `<div id="words"></div>`，在 `cleanup` 声明之后追加 `cleanup.push(m.mountTimedText(document.getElementById('words'), p, { heading: '歌词', textKey: 'lyrics' }))`。通用组件不绑定内容类型：音乐示例在 `demo.js` 中传入 `textKey: 'lyrics'` 与音乐文案。所有视图传入同一个 `p`，切换显示时保留挂载。需要独立播放会话时再用另一个 `<audio>` 创建播放器。

## 已有音频或流媒体 URL

在上例创建 `p` 后调用 `setTracks()`。下面的 `media` 目录由接入方提供，与 `listen.html` 同级。也可以把 `src` 换成本地音乐服务提供的、浏览器 `<audio>` 能直接解码的媒体 URL；相对路径以 **HTML 页面** 为基准。

```js
p.setTracks([{
  id: 'coast-01', title: '潮汐之门', artist: 'Aether Sound', album: '向海的一面',
  src: './media/coast.wav', cover: './media/cover.svg',
  timedText: '[00:00.00]一扇门浮在海上\n[00:03.00]把蓝分成两半'
}]);
```

`Track` 必填字符串 `id`（队列内唯一）、`title` 和 `src`；可选字符串 `artist`、`album`、`cover`（图片 URL）、`timedText`（时间同步文本，LRC 格式）。`mountTimedText` 默认读取 `timedText`，音乐示例通过 `textKey: 'lyrics'` 读取 `lyrics` 字段。时间标记如 `[00:03.50]` 表示 3.5 秒。独立一行的 `[offset:+500]` 会将整段文本延后 500 毫秒，负值则提前。文件导入使用文件名作为标题；需要封面或同步文本时由宿主提供完整条目数据。示例全部使用本地资源；改用网络地址后，浏览器会请求对应的媒体和封面。实际播放、跳转和缓冲取决于浏览器支持的格式、媒体访问权限和服务端是否支持范围请求。

## 状态、控制和清理

- `p.audio` 是传入的原生元素。`p.tracks` 是有序只读快照；`p.current` 是当前条目或 `null`。`p.setTracks(tracks)` 替换队列并选中首条，`p.addFiles(fileListOrArray)` 追加本地文件；空队列首次添加同样暂停。`p.remove(id)` 移除指定条目。
- `p.play(id?)` 返回 Promise；应由用户操作触发。播放拒绝或解码失败时读 `p.error`（正常为空字符串）。可用 `p.pause()`、`p.toggle()`、`p.seek(seconds)` 控制播放。手动 `p.next()`、`p.previous()` 会切曲播放，可首尾绕回。
- `p.setRepeat(mode)` 设置 `p.repeat`：`'off'` 播完末首停止，`'all'` 列表循环，`'one'` 单曲循环。`p.setShuffle(true)` 启用随机播放，`p.shuffle` 为布尔值，队列显示顺序保持稳定。
- `const stop = p.subscribe(render)` 订阅队列、当前项、模式、错误变化，回调接收 `p`，首次需自行 `render(p)`。播放时序监听 `p.audio` 的 `play`、`pause`、`timeupdate`、`ended` 等原生事件。
- 卸载时调用 `stop()`、移除宿主事件监听、依次调用各挂载清理函数，最后 `p.destroy()`。核心回收 `addFiles()` 生成的对象 URL；宿主通过 `setTracks()` 传入的 Blob URL 由宿主在停止使用后 `URL.revokeObjectURL(url)`。前进后退缓存保留挂载与 URL，真正离页再释放。

完整示例见 [index.html](../showcase/examples/music-streaming/index.html)、[demo.js](../showcase/examples/music-streaming/demo.js) 和 [demo.css](../showcase/examples/music-streaming/demo.css)，其页面引用 `platforms/web/dist/media/` 下的通用媒体组件。示例使用目录内的 `art/`、`showcase/gallery/mark.svg` 和展示中心导航；`demo.js` 在内存中生成 PCM16 WAV 与同步时间戳。
