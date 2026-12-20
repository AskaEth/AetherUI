(() => {
  'use strict';

  const scores = [
    {
      id: 'tide', title: '潮汐之门', album: '向海的一面', beat: .75,
      chords: [[41, 57, 60, 64], [43, 55, 59, 62], [40, 55, 59, 64], [45, 57, 60, 64],
               [38, 57, 60, 65], [43, 55, 60, 62], [43, 55, 59, 62], [36, 55, 60, 64]],
      melody: [[76, 79, 81, 84], [83, 79, 74], [71, 74, 76, 79], [81, 76, 72],
               [77, 81, 84, 88], [86, 84, 79], [74, 76, 79, 83], [84, 79, 76]],
      lines: ['一扇门浮在海上', '把蓝分成两半', '云从左边进来', '又从右边走远',
              '我伸手碰了碰光', '指尖落下一场雨', '潮声一层一层', '把天空还给海']
    },
    {
      id: 'dusk', title: '橘色慢车', album: '日落时刻表', beat: .55,
      chords: [[38, 54, 57, 61], [42, 52, 57, 61], [47, 54, 57, 62], [45, 52, 56, 61],
               [43, 55, 59, 62], [38, 54, 57, 62], [45, 55, 57, 61], [38, 54, 57, 62]],
      melody: [[69, 73, 76, 78], [81, 76, 73, 76], [78, 81, 85, 83], [81, 76, 73],
               [71, 74, 78, 79], [78, 74, 69, 74], [76, 73, 69, 73], [74, 78, 81]],
      lines: ['慢车驶过高架桥', '山在窗外奔跑', '一格一格的夕阳', '坐在空座位上',
              '谁把钟拨慢了', '晚风没有回答', '下一站的名字', '正被霞光融化']
    },
    {
      id: 'orbit', title: '绕行夜空', album: '微光轨道', beat: .9,
      chords: [[45, 52, 59, 60], [40, 55, 59, 64], [41, 57, 60, 64], [36, 55, 60, 64],
               [38, 53, 57, 60], [40, 55, 59, 64], [41, 57, 60, 64], [45, 52, 59, 60]],
      melody: [[72, 71, 76], [67, 71, 74], [76, 81, 79], [72, 76, 79],
               [77, 76, 72], [71, 74, 79], [76, 72, 71], [69, 76]],
      lines: ['今晚的星星很近', '像漂浮的玻璃珠', '我听见一颗卫星', '沿着夜色散步',
              '经过安静的山谷', '经过睡着的城市', '也经过我的窗前', '留下小小的回声']
    },
    {
      id: 'mist', title: '雨落松间', album: '雾中来信', beat: .65,
      chords: [[46, 53, 57, 62], [41, 53, 57, 60], [43, 53, 58, 62], [38, 53, 57, 60],
               [46, 53, 57, 62], [43, 53, 58, 62], [36, 52, 55, 60], [41, 53, 57, 60]],
      melody: [[77, 74, 72, 69], [72, 77, 81], [79, 77, 74, 70], [69, 72, 74],
               [77, 81, 84, 86], [82, 79, 77, 74], [72, 76, 79], [81, 77]],
      lines: ['雨落在松针上', '山路变得柔软', '沿溪寻一盏灯', '雾里有人等我',
              '屋檐垂下水线', '炉火烘干信笺', '那些没写完的字', '让春天接着写']
    }
  ];

  function compose({ beat, chords, melody }) {
    const rate = 22050;
    const samples = new Float32Array(Math.round(rate * (chords.length * 4 + 2) * beat));
    const voices = new Map();

    function note(start, pitch, volume, pad = false) {
      const key = pitch + (pad ? 128 : 0);
      if (!voices.has(key)) {
        const voice = new Float32Array(Math.ceil(rate * beat * (pad ? 5 : 3)));
        const wave = 2 * Math.PI * 440 * 2 ** ((pitch - 69) / 12) / rate;
        for (let i = 0; i < voice.length; i++) {
          const t = i / voice.length;
          const phase = i * wave;
          voice[i] = pad
            ? Math.sin(Math.PI * t) * (.68 * Math.sin(phase) + .32 * Math.sin(phase * 1.002))
            : Math.min(1, i / 180) * (1 - t) ** 4 * (Math.sin(phase) + .24 * (1 - t) ** 3 * Math.sin(phase * 2.01));
        }
        voices.set(key, voice);
      }
      const offset = Math.round(start * beat * rate);
      const voice = voices.get(key);
      for (let i = 0; i < Math.min(voice.length, samples.length - offset); i++) samples[offset + i] += volume * voice[i];
    }

    chords.forEach(([root, ...chord], bar) => {
      const start = bar * 4;
      note(start, root, .18, true);
      chord.forEach((pitch, i) => {
        note(start, pitch, .076, true);
        note(start + .5 + i, pitch, .09);
      });
      melody[bar].forEach((pitch, i) => {
        const position = start + [0, 1.5, 2, 3][i];
        note(position, pitch, i === 0 ? .29 : .22);
        note(position + .75, pitch, .045);
      });
    });

    // 单声道 PCM16，显式小端序，末拍淡出。
    const bytes = samples.length * 2;
    const wav = new DataView(new ArrayBuffer(44 + bytes));
    function label(at, text) {
      for (let i = 0; i < text.length; i++) wav.setUint8(at + i, text.charCodeAt(i));
    }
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
    samples.forEach((sample, i) => {
      const fade = Math.min(1, (samples.length - 1 - i) / (rate * beat));
      wav.setInt16(44 + i * 2, Math.round(Math.max(-1, Math.min(1, sample * fade)) * 32767), true);
    });
    return URL.createObjectURL(new Blob([wav], { type: 'audio/wav' }));
  }

  const $ = id => document.getElementById(id);
  const m = Aether.media;
  const p = m.createPlayer($('audio'));
  const tracks = scores.map(score => ({
    id: score.id, title: score.title, artist: 'Aether Sound', album: score.album,
    cover: `art/${score.id}.svg`, src: compose(score),
    lyrics: score.lines.map((line, i) => `[00:${(4 * i * score.beat).toFixed(2).padStart(5, '0')}]${line}`).join('\n')
  }));
  p.setTracks(tracks);
  const mediaText = {
    removeLabel: '从队列移除',
    unknownBy: '未知艺术家',
    unknownGroup: '未知专辑',
    multipleBy: '多位艺术家',
    emptyFilterText: '没有匹配的结果，请换个关键词。'
  };
  const unmount = [
    m.mountTransport($('deck'), p),
    m.mountTransport($('mini'), p, { compact: true }),
    m.mountList($('library'), p, {
      ...mediaText,
      heading: '音乐库',
      addLabel: '添加音乐',
      searchPlaceholder: '搜索曲目、艺术家或专辑',
      itemLabel: '曲目',
      groupLabel: '专辑',
      itemUnit: '首',
      groupUnit: '张',
      untitledLabel: '未命名曲目',
      emptyText: '选择本地音频，可一次添加多首。',
      partialAddText: (added, total) => added < total
        ? `已添加 ${added} 首，部分文件无法导入，请检查音频格式。`
        : ''
    }),
    m.mountList($('queue'), p, {
      ...mediaText,
      variant: 'queue',
      heading: '播放队列',
      itemUnit: '首',
      untitledLabel: '未命名曲目',
      emptyText: '播放队列为空'
    }),
    m.mountTimedText($('lyrics'), p, {
      textKey: 'lyrics',
      heading: '歌词',
      ariaLabel: '歌词',
      emptyText: '暂无歌词',
      idleText: '选一首歌查看歌词'
    })
  ];

  const root = document.documentElement;
  $('theme').addEventListener('click', () => {
    const dark = root.dataset.aeTheme !== 'dark';
    root.dataset.aeTheme = dark ? 'dark' : 'light';
    $('theme').title = dark ? '切换到浅色模式' : '切换到深色模式';
    $('theme').setAttribute('aria-label', $('theme').title);
  });
  $('radius').addEventListener('change', () => { root.dataset.aeRadius = $('radius').value; });

  const narrow = matchMedia('(max-width: 980px)');
  const choices = document.querySelectorAll('[data-view]');
  let compact = false;
  let view = 'deck';
  function layout() {
    const mini = narrow.matches ? view !== 'deck' : compact;
    $('deck').hidden = mini;
    $('mini').hidden = !mini;
    $('library').hidden = narrow.matches && view !== 'library';
    $('lyrics').hidden = narrow.matches && view !== 'lyrics';
    $('layout').textContent = compact ? '展开播放器' : '迷你模式';
    choices.forEach(button => button.setAttribute('aria-pressed', String(button.dataset.view === view)));
  }
  $('mode').addEventListener('click', () => {
    compact = !compact;
    view = compact ? 'library' : 'deck';
    layout();
  });
  choices.forEach(button => button.addEventListener('click', () => {
    view = button.dataset.view;
    layout();
  }));
  narrow.addEventListener('change', layout);
  layout();

  // 后退缓存保留 DOM 和音源，真正离页时才释放本页合成的 URL。
  window.addEventListener('pagehide', event => {
    if (event.persisted) {
      p.pause();
      return;
    }
    unmount.forEach(cleanup => cleanup());
    p.destroy();
    tracks.forEach(track => URL.revokeObjectURL(track.src));
  });
})();
