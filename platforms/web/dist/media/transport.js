/*!
 * Aether UI · Web 0.1.2_b
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */
(function () {
  'use strict';

  const paths = {
    previous: 'M5 5v14 M19 5 9 12l10 7Z',
    play: 'M7 4.5 19 12 7 19.5Z',
    pause: 'M6.5 5h3v14h-3z M14.5 5h3v14h-3z',
    next: 'M19 5v14 M5 5l10 7-10 7Z',
    shuffle: 'M3 6h2q2 0 4 2 M15 17q1 1 3 1h3m-3-3 3 3-3 3 M3 18h2C11 18 12 6 18 6h3m-3-3 3 3-3 3',
    repeat: 'M3 11V9a3 3 0 0 1 3-3h14m-3-3 3 3-3 3 M21 13v2a3 3 0 0 1-3 3H4m3-3-3 3 3 3',
    volume: 'M3 9h4l5-4v14l-5-4H3Z M16 9q2 3 0 6 M19 6q5 6 0 12',
    muted: 'M3 9h4l5-4v14l-5-4H3Z M16 10l5 5m0-5-5 5',
    queue: 'M4 6h12 M4 12h12 M4 18h7 M16 14v6l6-3Z'
  };
  paths.one = paths.repeat + ' M11 11l1.5-1.5v5';
  const modes = { off: '关闭循环', all: '列表循环', one: '单曲循环' };
  const nextMode = { off: 'all', all: 'one', one: 'off' };

  function element(tag, classes) {
    const node = document.createElement(tag);
    node.className = classes;
    return node;
  }

  function label(button, text, icon) {
    button.setAttribute('aria-label', text);
    button.title = text;
    button.querySelector('path').setAttribute('d', paths[icon]);
  }

  function clock(time) {
    const pad = n => String(Math.floor(n)).padStart(2, '0');
    const hours = Math.floor(time / 3600);
    return (hours ? hours + ':' : '') + pad(time / 60 % 60) + ':' + pad(time % 60);
  }

  function range(name, max, step) {
    const input = element('input', 'ae-range');
    input.type = 'range';
    input.setAttribute('aria-label', name);
    input.min = 0;
    input.max = max;
    input.step = step;
    return input;
  }

  function fill(input, value) {
    input.value = value;
    input.style.setProperty('--played', (100 * input.valueAsNumber / input.max) + '%');
  }

  // 直接接管 range 的指针交互：点击轨道任意位置即预览定位，拖动期间捕获指针，松手提交。
  function pointerRange(input) {
    let active = null;
    function valueAt(clientX) {
      const min = Number(input.min) || 0;
      const max = Number(input.max);
      if (!Number.isFinite(max) || max <= min) return min;
      const rect = input.getBoundingClientRect();
      const pad = Math.min(7, rect.width / 2);
      const span = Math.max(1, rect.width - pad * 2);
      const ratio = Math.min(1, Math.max(0, (clientX - rect.left - pad) / span));
      let value = min + ratio * (max - min);
      const step = Number(input.step);
      if (input.step !== 'any' && Number.isFinite(step) && step > 0) {
        value = min + Math.round((value - min) / step) * step;
      }
      return Math.max(min, Math.min(max, value));
    }
    function apply(clientX) {
      const value = String(valueAt(clientX));
      if (input.value === value) return;
      input.value = value;
      input.dispatchEvent(new Event('input', { bubbles: true }));
    }
    input.addEventListener('pointerdown', event => {
      if (input.disabled || event.isPrimary === false || event.button > 0) return;
      event.preventDefault();
      active = event.pointerId;
      input.focus({ preventScroll: true });
      try { input.setPointerCapture(event.pointerId); } catch {}
      apply(event.clientX);
    });
    input.addEventListener('pointermove', event => {
      if (event.pointerId !== active) return;
      event.preventDefault();
      apply(event.clientX);
    });
    input.addEventListener('pointerup', event => {
      if (event.pointerId !== active) return;
      active = null;
      try { input.releasePointerCapture(event.pointerId); } catch {}
      apply(event.clientX);
      input.dispatchEvent(new Event('change', { bubbles: true }));
    });
    input.addEventListener('pointercancel', event => {
      if (event.pointerId !== active) return;
      active = null;
      try { input.releasePointerCapture(event.pointerId); } catch {}
    });
  }

  function mountTransport(root, player, { compact = false, variant, surface = 'card', onOpenTrack, trackHref, onOpenQueue, queueLabel } = {}) {
    const audio = player.audio;
    const mode = variant === undefined
      ? (compact ? 'mini' : 'full')
      : variant === 'full' || variant === 'mini' || variant === 'dock' ? variant : 'full';
    const mini = mode === 'mini';
    const dock = mode === 'dock';
    const embedded = surface === 'none';
    const openAs = typeof trackHref === 'function' ? 'a' : typeof onOpenTrack === 'function' ? 'button' : '';
    const life = new AbortController();
    function listen(target, events, fn) {
      events.split(' ').forEach(type => target.addEventListener(type, fn, { signal: life.signal }));
    }

    function button(icon, name, action) {
      const primary = icon === 'play';
      const node = element('button', 'ae-btn ae-btn-icon ' + (primary ? 'ae-btn-primary' : 'ae-btn-ghost'));
      node.type = 'button';
      const ns = 'http://www.w3.org/2000/svg';
      const svg = document.createElementNS(ns, 'svg');
      svg.setAttribute('viewBox', '0 0 24 24');
      svg.setAttribute('aria-hidden', 'true');
      svg.setAttribute('fill', primary ? 'currentColor' : 'none');
      svg.append(document.createElementNS(ns, 'path'));
      node.append(svg);
      label(node, name, icon);
      listen(node, 'click', action);
      return node;
    }

    const card = element('div', 'ae-card ae-transport' + (mini ? ' ae-transport-mini' : dock ? ' ae-transport-dock' : '') + (embedded ? ' ae-transport-surface-none' : ''));
    card.setAttribute('role', 'group');
    card.setAttribute('aria-label', mini ? '迷你播放器' : dock ? '停靠播放器' : '媒体播放器');
    if (embedded) card.setAttribute('data-ae-container', 'off');
    const deck = element('div', 'ae-transport-deck');
    const cover = element(openAs || 'div', 'ae-transport-cover ae-radius-control' + (openAs ? ' ae-transport-open' : ''));
    cover.setAttribute('data-ae-slot', 'cover');
    if (openAs === 'button') cover.type = 'button';
    if (!openAs) cover.setAttribute('aria-hidden', 'true');
    for (let i = 0; i < 5; i++) cover.append(element('span', 'ae-transport-prism'));
    const image = element('img', 'ae-transport-image');
    image.alt = '';
    image.hidden = true;
    listen(image, 'load', () => { image.hidden = false; });
    listen(image, 'error', () => { image.hidden = true; });
    cover.append(image);

    const info = element(openAs || 'div', 'ae-transport-info' + (openAs ? ' ae-transport-open' : ''));
    info.setAttribute('data-ae-slot', 'info');
    if (openAs === 'button') info.type = 'button';
    const title = element('strong', 'ae-transport-title');
    const artist = element('span', 'ae-transport-artist');
    title.dir = artist.dir = 'auto';
    info.setAttribute('aria-live', 'polite');
    info.setAttribute('aria-atomic', 'true');
    info.append(title, artist);
    const status = element('div', 'ae-transport-status');
    status.setAttribute('role', 'status');
    status.setAttribute('data-ae-slot', 'status');

    const timeline = element('div', 'ae-transport-time');
    timeline.setAttribute('data-ae-slot', 'progress');
    const elapsed = element('span', 'ae-transport-elapsed');
    const total = element('span', 'ae-transport-total');
    const seek = range('播放进度', 1, 'any');
    pointerRange(seek);
    timeline.dir = 'ltr';
    timeline.append(elapsed, seek, total);

    const controls = element('div', 'ae-transport-controls');
    controls.setAttribute('data-ae-slot', 'controls');
    const previous = button('previous', '上一首', () => player.previous());
    const toggle = button('play', '播放', () => player.toggle());
    const next = button('next', '下一首', () => player.next());
    controls.append(previous, toggle, next);
    deck.append(cover, status, info, timeline, controls);
    card.append(deck);

    let shuffle, repeat, sound;
    if (!mini) {
      shuffle = button('shuffle', '随机播放', () => player.setShuffle(!player.shuffle));
      repeat = button('repeat', '循环模式', () => player.setRepeat(nextMode[player.repeat]));
      controls.prepend(shuffle);
      controls.append(repeat);

      sound = element('div', 'ae-transport-sound');
      sound.setAttribute('data-ae-slot', 'sound');
      const volume = range('音量', 100, 1);
      pointerRange(volume);
      volume.setAttribute('data-ae-slot', 'volume');
      const percent = element('span', 'ae-transport-percent');
      percent.setAttribute('data-ae-slot', 'volume-value');
      function changeVolume(value) {
        if (typeof player.setVolume === 'function') player.setVolume(value);
        else audio.volume = value;
      }
      function changeMuted(value) {
        if (typeof player.setMuted === 'function') player.setMuted(value);
        else audio.muted = value;
      }
      const mute = button('volume', '静音', () => {
        if (audio.volume === 0) {
          changeVolume(.5);
          changeMuted(false);
        } else changeMuted(!audio.muted);
      });
      mute.setAttribute('data-ae-slot', 'mute');
      sound.dir = 'ltr';
      sound.append(mute, volume, percent);
      deck.append(sound);

      function updateVolume() {
        const silent = audio.muted || audio.volume === 0;
        label(mute, silent ? '取消静音' : '静音', silent ? 'muted' : 'volume');
        fill(volume, Math.round(audio.volume * 100));
        percent.textContent = volume.value + '%';
        volume.setAttribute('aria-valuetext', percent.textContent + (silent ? '，已静音' : ''));
        sound.classList.toggle('is-muted', silent);
      }
      listen(volume, 'input', () => {
        changeVolume(volume.valueAsNumber / 100);
        changeMuted(false);
        updateVolume();
      });
      listen(audio, 'volumechange', updateVolume);
      updateVolume();
    }

    if (typeof onOpenQueue === 'function' && (mini || dock)) {
      const queue = button('queue', queueLabel || '播放队列', () => onOpenQueue(player));
      queue.classList.add('ae-transport-queue');
      queue.setAttribute('data-ae-slot', 'queue');
      if (mini) controls.append(queue);
      else sound.append(queue);
    }

    let track = null;
    let preview = false;
    let coverSrc = '';
    if (openAs === 'button') {
      const open = () => { if (track) onOpenTrack(track); };
      listen(cover, 'click', open);
      listen(info, 'click', open);
    }
    function updateTime() {
      const duration = audio.duration;
      const known = track && Number.isFinite(duration) && duration > 0;
      seek.disabled = !known || !!audio.error;
      if (seek.disabled) preview = false;
      seek.max = known ? duration : 1;
      const position = preview ? seek.valueAsNumber : (track && audio.currentTime) || 0;
      fill(seek, known ? position : 0);
      elapsed.textContent = clock(position);
      total.textContent = known ? clock(duration) : '--:--';
      seek.setAttribute('aria-valuetext', elapsed.textContent + (known ? ' / ' + total.textContent : '，时长未知'));
    }

    function updateBuffer() {
      const buffered = audio.buffered;
      const stops = [];
      if (!seek.disabled) {
        for (let i = 0; i < buffered.length; i++) {
          const start = 100 * buffered.start(i) / audio.duration;
          const end = 100 * buffered.end(i) / audio.duration;
          stops.push(`transparent ${start}%, var(--ae-buffer-ink, var(--ae-line)) ${start}% ${end}%, transparent ${end}%`);
        }
      }
      seek.style.setProperty('--buffered', stops.length ? `linear-gradient(to right, ${stops.join(',')})` : 'none');
    }

    // 拖动期间只预览当前位置，松手或键盘提交时再定位，避免 timeupdate 把滑块拉回。
    listen(seek, 'input', () => {
      preview = true;
      updateTime();
    });
    listen(seek, 'change', () => {
      if (preview && !seek.disabled) player.seek(seek.valueAsNumber);
      preview = false;
      updateTime();
    });
    listen(seek, 'pointercancel blur', () => {
      preview = false;
      updateTime();
    });

    function updateState() {
      const playing = track && !audio.paused && !audio.ended && !audio.error;
      const waiting = playing && audio.readyState < audio.HAVE_FUTURE_DATA;
      const error = player.error || (track && audio.error ? '媒体无法播放，请切换条目。' : '');
      const state = !track ? '等待添加媒体' : audio.ended ? '播放结束' : waiting ? '缓冲中' : playing ? '正在播放' : '已暂停';
      const message = error || state;
      if (status.textContent !== message) status.textContent = message;
      status.classList.toggle('is-error', !!error);
      status.hidden = mini && !error && !waiting;
      label(toggle, playing ? '暂停' : '播放', playing ? 'pause' : 'play');
      updateTime();
      updateBuffer();
    }

    function render() {
      if (track !== player.current) {
        track = player.current;
        preview = false;
        const nextCover = track?.cover || '';
        if (nextCover !== coverSrc) {
          coverSrc = nextCover;
          image.hidden = true;
          if (nextCover) image.src = nextCover;
          else image.removeAttribute('src');
        }
      }
      const trackName = track ? (track.title || '未命名条目') : '';
      const name = trackName || '暂无条目';
      const byline = track ? [track.artist, track.album].filter(Boolean).join(' · ') : '从媒体列表选择';
      if (title.textContent !== name) title.textContent = title.title = name;
      if (artist.textContent !== byline) artist.textContent = artist.title = byline;
      if (openAs) {
        const label = track ? `打开 ${trackName}` : '打开当前条目';
        cover.setAttribute('aria-label', label);
        info.setAttribute('aria-label', track && byline ? `${label}，${byline}` : label);
        if (openAs === 'a') {
          const href = track && trackHref(track);
          const url = href === undefined || href === null || href === false ? '' : String(href);
          for (const node of [cover, info]) {
            if (url) {
              node.setAttribute('href', url);
              node.removeAttribute('aria-disabled');
              node.removeAttribute('tabindex');
            } else {
              node.removeAttribute('href');
              node.setAttribute('aria-disabled', 'true');
              node.tabIndex = -1;
            }
          }
        } else {
          cover.disabled = info.disabled = !track;
        }
      }
      previous.disabled = toggle.disabled = next.disabled = !track;
      if (!mini) {
        shuffle.setAttribute('aria-pressed', String(player.shuffle));
        const mode = player.repeat;
        label(repeat, `${modes[mode]}，切换为${modes[nextMode[mode]]}`, mode === 'one' ? 'one' : 'repeat');
        repeat.classList.toggle('is-active', mode !== 'off');
      }
      updateState();
    }

    listen(audio, 'timeupdate', updateTime);
    listen(audio, 'progress', updateBuffer);
    listen(audio, 'play playing pause ended waiting seeking seeked canplay error emptied loadedmetadata durationchange', updateState);
    const unsubscribe = player.subscribe(render);
    render();
    root.append(card);
    return () => {
      life.abort();
      unsubscribe();
      card.remove();
    };
  }

  const aether = window.Aether = window.Aether || {};
  const media = aether.media = aether.media || {};
  media.mountTransport = mountTransport;
}());
