(() => {
  'use strict';

  function compose(pitches) {
    const rate = 22050;
    const beat = .45;
    const samples = new Float32Array(Math.round(rate * (pitches.length * beat + .6)));
    pitches.forEach((pitch, index) => {
      const start = Math.round(rate * index * beat);
      const length = Math.round(rate * beat * 1.9);
      const wave = 2 * Math.PI * 440 * 2 ** ((pitch - 69) / 12) / rate;
      for (let i = 0; i < length && start + i < samples.length; i++) {
        const t = i / length;
        const phase = i * wave;
        samples[start + i] += Math.min(1, i / 160) * (1 - t) ** 3 * (.28 * Math.sin(phase) + .12 * Math.sin(phase * 2) + .06 * Math.sin(phase * 3));
      }
    });
    const bytes = samples.length * 2;
    const wav = new DataView(new ArrayBuffer(44 + bytes));
    const write = (at, text) => {
      for (let i = 0; i < text.length; i++) wav.setUint8(at + i, text.charCodeAt(i));
    };
    write(0, 'RIFF');
    wav.setUint32(4, 36 + bytes, true);
    write(8, 'WAVEfmt ');
    wav.setUint32(16, 16, true);
    wav.setUint16(20, 1, true);
    wav.setUint16(22, 1, true);
    wav.setUint32(24, rate, true);
    wav.setUint32(28, rate * 2, true);
    wav.setUint16(32, 2, true);
    wav.setUint16(34, 16, true);
    write(36, 'data');
    wav.setUint32(40, bytes, true);
    samples.forEach((sample, i) => {
      const fade = Math.min(1, (samples.length - 1 - i) / (rate * .3));
      wav.setInt16(44 + i * 2, Math.round(Math.max(-1, Math.min(1, sample * fade)) * 32767), true);
    });
    return URL.createObjectURL(new Blob([wav], { type: 'audio/wav' }));
  }

  const $ = id => document.getElementById(id);
  const player = Aether.media.createPlayer($('audio'));
  player.setTracks([
    {
      id: 'dock-tide', title: '底栏潮汐', artist: 'Aether Dock', album: '嵌入式示例',
      cover: 'music-streaming/art/tide.svg',
      src: compose([64, 67, 71, 76, 74, 71, 69, 64, 67, 71, 72, 76, 74, 71, 69, 67])
    },
    {
      id: 'dock-dusk', title: '底栏暮色', artist: 'Aether Dock', album: '嵌入式示例',
      cover: 'music-streaming/art/dusk.svg',
      src: compose([62, 66, 69, 74, 71, 69, 66, 62, 64, 67, 69, 74, 71, 66, 64, 62])
    }
  ]);

  Aether.media.mountTransport($('dock'), player, {
    variant: 'dock',
    surface: 'none',
    onOpenQueue: () => Aether.toast('播放队列入口（示例）')
  });
  Aether.media.mountTransport($('card-dock'), player, {
    variant: 'dock',
    onOpenQueue: () => Aether.toast('播放队列入口（示例）')
  });
})();
