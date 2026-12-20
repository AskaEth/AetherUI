(() => {
  'use strict';

  const $ = id => document.getElementById(id);

  function compose(seed, seconds = 16) {
    const rate = 22050;
    const samples = new Float32Array(rate * seconds);
    const scale = [0, 3, 5, 7, 10, 12, 10, 7];
    const base = 196 * 2 ** (seed / 12);
    for (let i = 0; i < samples.length; i++) {
      const t = i / rate;
      const step = Math.floor(t / 2);
      const local = t - step * 2;
      const env = Math.sin(Math.PI * local / 2) ** 2;
      const root = base * 2 ** (scale[step % scale.length] / 12);
      const chord = root * 2 ** (5 / 12);
      const value = (Math.sin(2 * Math.PI * root * t) * 0.16
        + Math.sin(2 * Math.PI * chord * t) * 0.09) * (0.25 + 0.75 * env);
      const fade = Math.min(1, i / 400, (samples.length - i) / (rate * 0.5));
      samples[i] = value * fade;
    }
    const bytes = samples.length * 2;
    const wav = new DataView(new ArrayBuffer(44 + bytes));
    const label = (at, text) => {
      for (let i = 0; i < text.length; i++) wav.setUint8(at + i, text.charCodeAt(i));
    };
    label(0, 'RIFF');
    wav.setUint32(4, 36 + bytes, true);
    label(8, 'WAVEfmt ');
    wav.setUint32(16, 16, true);
    wav.setUint16(20, 1, true);
    wav.setUint16(22, 1, true);
    wav.setUint32(24, rate, true);
    wav.setUint32(28, rate * 2, true);
    wav.setUint16(32, 2, true);
    wav.setUint16(34, 16, true);
    label(36, 'data');
    wav.setUint32(40, bytes, true);
    for (let i = 0; i < samples.length; i++) {
      wav.setInt16(44 + i * 2, Math.round(Math.max(-1, Math.min(1, samples[i])) * 32767), true);
    }
    return URL.createObjectURL(new Blob([wav], { type: 'audio/wav' }));
  }

  const asyncLyrics = {
    tide: {
      delay: 1400,
      text: [
        '[00:00.00]潮水刚漫过门槛',
        '[00:02.00]风把灯影吹成两半',
        '[00:04.00]我在空白的屏幕前',
        '[00:06.00]等一句歌词靠岸',
        '[00:08.00]信号慢慢亮起来',
        '[00:10.00]字句跟着节拍醒来',
        '[00:12.00]不用停下这首歌',
        '[00:14.00]它已经唱到下一拍'
      ].join('\n')
    },
    orbit: {
      delay: 1800,
      text: '绕行夜空的第几圈\n星星在窗外排队\n这一段没有时间戳\n异步到达后按纯文本显示'
    }
  };

  const tracks = [
    { id: 'tide', title: '潮汐之门', artist: 'Aether Sound', album: '向海的一面', cover: 'music-streaming/art/tide.svg', src: compose(0) },
    {
      id: 'dusk', title: '橘色慢车', artist: 'Aether Sound', album: '日落时刻表',
      cover: 'music-streaming/art/dusk.svg', src: compose(2),
      timedText: '橘色慢车驶过高架桥\n山在窗外奔跑\n没有时间戳的这段歌词\n按纯文本模式整段显示'
    },
    { id: 'orbit', title: '绕行夜空', artist: 'Aether Sound', album: '微光轨道', cover: 'music-streaming/art/orbit.svg', src: compose(4) }
  ];

  const m = Aether.media;
  const p = m.createPlayer($('audio'), { initialVolume: 0.6 });
  p.setTracks(tracks);

  const logList = $('log');
  function log(text) {
    const item = document.createElement('li');
    const time = document.createElement('time');
    const body = document.createElement('span');
    time.textContent = new Date().toLocaleTimeString('zh-CN', { hour12: false });
    body.textContent = text;
    item.append(time, body);
    logList.append(item);
    logList.scrollTop = logList.scrollHeight;
  }

  const reload = $('reload');
  let timer = 0;
  let lastId = null;

  function updateReloadButton() {
    const track = p.current;
    const has = !!(track && asyncLyrics[track.id]);
    reload.disabled = !has;
    reload.textContent = has ? '重新模拟异步加载' : '当前曲目没有异步歌词源';
  }

  function scheduleAsync(track) {
    window.clearTimeout(timer);
    const payload = asyncLyrics[track.id];
    if (!payload) return;
    const id = track.id;
    log(`模拟异步请求「${track.title}」歌词，约 ${payload.delay}ms 后到达`);
    timer = window.setTimeout(() => {
      if (!p.current || p.current.id !== id) return;
      const before = { paused: p.audio.paused, time: p.audio.currentTime };
      const ok = p.updateTrack(id, { timedText: payload.text });
      const after = { paused: p.audio.paused, time: p.audio.currentTime };
      const mode = payload.text.includes('[') ? '同步歌词' : '纯文本';
      log(`异步到达：updateTrack('${id}', { timedText }) 返回 ${ok}，面板切到${mode}；`
        + `${before.paused ? '音频保持暂停' : '播放未中断'}（${before.time.toFixed(2)}s → ${after.time.toFixed(2)}s）`);
    }, payload.delay);
  }

  function onTrackChange() {
    const track = p.current;
    const id = track ? track.id : null;
    if (id === lastId) return;
    lastId = id;
    updateReloadButton();
    if (!track) return;
    if (asyncLyrics[track.id]) {
      if (track.timedText) {
        log(`选中「${track.title}」：歌词已由 updateTrack 填充`);
      } else {
        log(`选中「${track.title}」：timedText 为空，歌词面板显示空状态`);
        scheduleAsync(track);
      }
    } else if (track.timedText) {
      log(`选中「${track.title}」：内置纯文本歌词，无时间戳进入纯文本模式`);
    }
  }

  reload.addEventListener('click', () => {
    const track = p.current;
    if (!track || !asyncLyrics[track.id]) return;
    window.clearTimeout(timer);
    const ok = p.updateTrack(track.id, { timedText: '' });
    log(`重新模拟：updateTrack('${track.id}', { timedText: '' }) 返回 ${ok}，歌词回到空状态`);
    updateReloadButton();
    scheduleAsync(p.current);
  });

  const unmount = [
    m.mountTransport($('transport'), p),
    m.mountList($('library'), p, {
      heading: '曲目列表',
      itemLabel: '曲目',
      groupLabel: '专辑',
      itemUnit: '首',
      groupUnit: '张',
      currentLabel: '当前',
      untitledLabel: '未命名曲目',
      addLabel: '添加音乐',
      searchPlaceholder: '搜索曲目、艺术家或专辑',
      emptyText: '选择本地音频，可一次添加多首。'
    }),
    m.mountTimedText($('lyrics'), p, {
      heading: '歌词',
      ariaLabel: '歌词',
      align: 'center',
      emptyText: '歌词加载中，等待异步数据…',
      idleText: '从曲目列表选择一首歌曲'
    })
  ];

  p.subscribe(onTrackChange);
  onTrackChange();

  window.addEventListener('pagehide', event => {
    if (event.persisted) {
      p.pause();
      return;
    }
    window.clearTimeout(timer);
    unmount.forEach(cleanup => cleanup());
    p.destroy();
    tracks.forEach(track => URL.revokeObjectURL(track.src));
  });
})();
