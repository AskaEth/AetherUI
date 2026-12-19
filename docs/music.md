# Aether Music · 本地听音室

`platforms/web/music/` 是 Aether UI 的原生离线音乐流媒体示例。页面可以从文件管理器直接双击打开；不需要服务器、Node、构建步骤、CDN 或网络。示例内置四首由页面运行时合成的原创短曲，也可以添加本机音频或接入已有媒体 URL。

## 直接打开

打开 [`platforms/web/music/index.html`](../platforms/web/music/index.html)。页面会同时挂载：

- 左侧主播放器：封面、播放进度、音量、上下首、随机与循环。
- 中间音乐库：搜索、曲目/专辑切换、`添加音乐` 多文件选择器。
- 右侧同步歌词：LRC 时间标记、当前行跟随、点击定位和键盘浏览。
- 队列对话框和底部轻薄迷你播放带：两者共享同一个 `HTMLAudioElement`，切换视图不会重置音源。

窄屏宽度下，播放器、音乐库和歌词变为三个视图按钮；播放其他视图时迷你播放带保留在页面底部。右上角可以切换浅色/深色和大圆角、小圆角、无圆角。`../index.html#examples` 返回展示中心，品牌图标统一使用 `../gallery/mark.svg`。

## 最小接入

页面按下面顺序加载共享样式、核心、组件样式和脚本。路径以调用页面所在目录为基准：

```html
<link rel="stylesheet" href="../dist/aether.css">
<link rel="stylesheet" href="transport.css">
<link rel="stylesheet" href="collection.css">
<link rel="stylesheet" href="lyrics.css">
<script src="../dist/aether.js" defer></script>
<script src="player.js" defer></script>
<script src="transport.js" defer></script>
<script src="collection.js" defer></script>
<script src="lyrics.js" defer></script>
```

```html
<audio id="audio" preload="metadata"></audio>
<div id="player"></div>
<div id="library"></div>
<div id="queue"></div>
<div id="lyrics"></div>
<script src="app.js" defer></script>
```

```js
const audio = document.querySelector('#audio');
const p = Aether.music.createPlayer(audio);
p.setTracks([
  {
    id: 'tide',
    title: '潮汐之门',
    artist: 'Aether Sound',
    album: '向海的一面',
    cover: 'art/tide.svg',
    src: 'audio/tide.ogg',
    lyrics: '[00:00.00]一扇门浮在海上\n[00:04.00]把蓝分成两半'
  }
]);
Aether.music.mountPlayer(document.querySelector('#player'), p);
Aether.music.mountLibrary(document.querySelector('#library'), p);
Aether.music.mountQueue(document.querySelector('#queue'), p);
Aether.music.mountLyrics(document.querySelector('#lyrics'), p);
```

各工厂在根元素内追加自己的卡片并返回清理函数。根元素保持空块即可；同一页面可创建多个 `audio`、播放器和挂载组，实例之间不会共享监听器。

## 数据契约

`Track` 是普通对象：

```js
{
  id: 'unique-string',
  title: '显示名称',
  artist: '可选艺术家',
  album: '可选专辑',
  cover: '可选图片 URL 或相对路径',
  src: '可播放媒体 URL 或 Blob URL',
  lyrics: '[mm:ss.xx]可选 LRC 文本'
}
```

`p.audio` 永远是传入的同一个原生 `HTMLAudioElement`。`p.tracks` 是有序只读快照，`p.current` 是当前 `Track` 或 `null`，`p.repeat` 为 `off`、`all` 或 `one`，`p.shuffle` 是布尔值，`p.error` 是给界面显示的错误文本或空字符串。

```js
const stop = p.subscribe(player => {
  console.log(player.current?.id, player.audio.paused, player.error);
});
p.play('tide');       // Promise，媒体拒绝会写入 p.error
p.pause();
p.toggle();
p.next();            // 手动上下首会切曲并播放，可从队首/队尾绕回
p.previous();
p.seek(12.5);
p.setRepeat('all');  // 自然结束时才按模式处理；手动 next 总是切曲
p.setShuffle(true);  // 仅改变播放顺序，p.tracks 的显示顺序不变
p.remove('tide');
```

`setTracks()` 初次选择第一首但不自动播放。`addFiles(fileListOrArray)` 会过滤音频文件、生成本地 Blob URL 并追加到队列；导入结果通过 `p.tracks.length` 观察。调用者负责在自己的页面显示 `p.error`，并用原生 `play`、`pause`、`timeupdate`、`ended` 等事件读取时序和播放状态。

## 本地文件与已有流媒体 URL

文件导入走浏览器文件选择器，不上传内容：

```js
input.addEventListener('change', () => {
  p.addFiles(input.files);
  input.value = '';
});
```

已有的页面提供可播放 URL 可以直接成为 `src`，包括相对文件 URL、`file://` 下可访问的媒体文件，以及浏览器允许的 `https://` 或同源流媒体 URL。页面没有 `fetch`、网络请求或跨域代理；远程服务是否允许播放由浏览器媒体策略、响应头和用户手势决定。音频错误会留在 `p.error`，不会产生未捕获异常。

## 示例曲和资源清理

`demo.js` 用原生 `Blob` 写出 PCM16 WAV，并将四首旋律绑定到 `URL.createObjectURL()`。合成音源只为本页演示，离开页面时调用每个示例 URL 的 `URL.revokeObjectURL()`；回到 bfcache 时只暂停并等待页面恢复。`p.addFiles()` 生成的文件 URL 由播放核心在曲目移除或 `p.destroy()` 时回收，页面不重复回收这些 URL。

销毁一个页面实例：

```js
const unmount = [
  Aether.music.mountPlayer(playerRoot, p),
  Aether.music.mountLibrary(libraryRoot, p)
];
window.addEventListener('pagehide', event => {
  if (event.persisted) return;
  unmount.forEach(cleanup => cleanup());
  p.destroy();
});
```

销毁前若仍需保留宿主音频的 `src`、`loop` 或 `autoplay`，由页面先记下这些属性；`destroy()` 会移除本播放器监听并恢复创建播放器前的音频属性。

## 离线验收要点

用 Chrome 直接打开 `index.html`，断网后确认：

1. 初次加载显示四首原创曲，主播放器状态为“已暂停”。
2. 点击播放，进度滑轨、歌词当前行和库/队列高亮同步；点击歌词行能定位。
3. 切换音乐库、歌词和迷你模式时音频不中断；手动上一首/下一首会继续播放。
4. 选择一个本地 WAV 后队列追加，选择无法解码的文件后显示可恢复错误；重新选择正常曲目后错误消失。
5. 浅色/深色、三档圆角、手机安全区和键盘焦点均可用。

示例页面和组件均为原生 HTML/CSS/经典 JavaScript IIFE；宿主可以只加载需要的挂载工厂，卸载时使用对应清理函数。
