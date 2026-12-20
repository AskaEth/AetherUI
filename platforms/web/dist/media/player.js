/*!
 * Aether UI · Web 0.1.2_b
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */
(function () {
  'use strict';

  function randomize(items) {
    for (let i = items.length - 1; i > 0; i--) {
      const j = Math.floor(Math.random() * (i + 1));
      [items[i], items[j]] = [items[j], items[i]];
    }
    return items;
  }

  function clampVolume(value) {
    if (typeof value !== 'number' && (typeof value !== 'string' || !value.trim())) return null;
    const number = Number(value);
    if (!Number.isFinite(number)) return null;
    return Math.min(1, Math.max(0, number));
  }

  function normalizeTracks(list, ids = new Set()) {
    const queue = [];
    for (const track of list || []) {
      if (!track || typeof track.id !== 'string' || ids.has(track.id) ||
          typeof track.src !== 'string' || !track.src.trim()) continue;
      ids.add(track.id);
      queue.push(Object.freeze({ ...track }));
    }
    return queue;
  }

  function createPlayer(audio, options = {}) {
    const listeners = new Set();
    const localURLs = new Set();
    const onVolumeChange = typeof options.onVolumeChange === 'function' ? options.onVolumeChange : null;
    if (options.initialVolume !== undefined) {
      const volume = clampVolume(options.initialVolume);
      if (volume !== null) audio.volume = volume;
    }
    if (options.initialMuted !== undefined) audio.muted = Boolean(options.initialMuted);
    let tracks = Object.freeze([]);
    let order = [];
    let current = null;
    let repeat = 'off';
    let shuffle = false;
    let error = '';
    let original = null;
    let serial = 0;
    let request = 0;
    let destroyed = false;
    const HAVE_FUTURE_DATA = 3;
    const playbackEvents = ['play', 'pause', 'playing', 'waiting', 'canplay', 'loadedmetadata', 'ended', 'error'];

    function isPlaying() {
      return !!current && !audio.paused && !audio.ended && !audio.error;
    }

    function isWaiting() {
      return isPlaying() && audio.readyState < HAVE_FUTURE_DATA;
    }

    /**
     * 返回当前状态的冻结快照，包含 tracks、current、repeat、shuffle、error、
     * volume、muted、playing、waiting 与只读 audio 引用。
     */
    function getSnapshot() {
      return Object.freeze({
        tracks,
        current,
        repeat,
        shuffle,
        error,
        volume: audio.volume,
        muted: audio.muted,
        playing: isPlaying(),
        waiting: isWaiting(),
        audio
      });
    }

    function notify() {
      if (destroyed) return;
      const snapshot = getSnapshot();
      listeners.forEach(fn => fn(player, snapshot));
    }

    function setError(message) {
      if (error === message) return;
      error = message;
      notify();
    }

    function releaseUnused() {
      const keep = new Set(tracks.map(track => track.src));
      localURLs.forEach(url => {
        if (keep.has(url)) return;
        URL.revokeObjectURL(url);
        localURLs.delete(url);
      });
    }

    function select(track) {
      request++;
      current = track;
      error = '';
      if (!original) {
        if (!track) return;
        original = { src: audio.getAttribute('src'), loop: audio.loop, autoplay: audio.autoplay };
        audio.autoplay = false;
        audio.loop = false;
      }
      audio.pause();
      if (track) audio.src = track.src;
      else audio.removeAttribute('src');
      audio.load();
    }

    function resetOrder() {
      order = shuffle && current
        ? [current, ...randomize(tracks.filter(track => track !== current))]
        : tracks;
    }

    function setTracks(list) {
      if (destroyed) return;
      tracks = Object.freeze(normalizeTracks(list));
      select(tracks[0] || null);
      resetOrder();
      releaseUnused();
      notify();
    }

    /**
     * 追加曲目到列表末尾，沿用 setTracks 的校验与去重规则并跳过已存在的 id。
     * 不改变当前曲目与播放位置；无当前曲目时选中新增首条。
     * 返回本次实际追加的曲目数量。
     */
    function appendTracks(list) {
      if (destroyed) return 0;
      const ids = new Set(tracks.map(track => track.id));
      const added = normalizeTracks(list, ids);
      if (!added.length) return 0;
      tracks = Object.freeze(tracks.concat(added));
      if (!current) {
        select(added[0]);
        resetOrder();
      } else if (shuffle) {
        const start = order.indexOf(current) + 1;
        order = order.slice(0, start).concat(randomize(order.slice(start).concat(added)));
      } else {
        order = tracks;
      }
      notify();
      return added.length;
    }

    /**
     * 整体替换曲目列表。默认按 id 保留当前曲目：id 与 src 均未变时保留播放位置并更新
     * 元数据对象，src 改变时重新加载并保留播放意图，当前曲目不在新列表时回退首条。
     * preserveCurrent 为 false 时等同 setTracks。
     * 返回是否已应用。
     */
    function updateTracks(list, options = {}) {
      if (destroyed) return false;
      const { preserveCurrent = true } = options || {};
      if (!preserveCurrent) {
        setTracks(list);
        return true;
      }
      const queue = normalizeTracks(list);
      const previous = current;
      const next = previous ? queue.find(track => track.id === previous.id) : null;
      tracks = Object.freeze(queue);
      if (next) {
        current = next;
        if (next.src !== previous.src) {
          const resume = !audio.paused && !audio.ended && !audio.error;
          request++;
          audio.pause();
          audio.src = next.src;
          audio.load();
          error = '';
          if (resume) play();
        }
      } else {
        select(queue[0] || null);
      }
      resetOrder();
      releaseUnused();
      notify();
      return true;
    }

    function updateTrack(id, patch) {
      if (destroyed || typeof id !== 'string' || !patch || typeof patch !== 'object' || Array.isArray(patch)) return false;
      const track = tracks.find(item => item.id === id);
      if (!track) return false;
      if ('src' in patch && (typeof patch.src !== 'string' || !patch.src.trim())) return false;
      const next = Object.freeze({ ...track, ...patch, id: track.id });
      const nextTracks = tracks.slice();
      nextTracks[tracks.indexOf(track)] = next;
      tracks = Object.freeze(nextTracks);
      const orderIndex = order.indexOf(track);
      if (orderIndex >= 0) {
        const nextOrder = order.slice();
        nextOrder[orderIndex] = next;
        order = nextOrder;
      }
      if (track === current) {
        current = next;
        if (next.src !== track.src) {
          const resume = !audio.paused && !audio.ended && !audio.error;
          request++;
          audio.pause();
          audio.src = next.src;
          audio.load();
          error = '';
          if (resume) play();
        }
      }
      releaseUnused();
      notify();
      return true;
    }

    function addFiles(files) {
      if (destroyed) return;
      const ids = new Set(tracks.map(track => track.id));
      const added = [];
      for (const file of Array.from(files || [])) {
        if (!file || typeof file.name !== 'string') continue;
        if (!/^audio\//i.test(file.type) && !/\.(mp3|wav|flac|m4a|aac|ogg|oga|opus|webm|aiff?)$/i.test(file.name)) continue;
        let src;
        try {
          src = URL.createObjectURL(file);
        } catch {
          continue;
        }
        localURLs.add(src);
        let id;
        do { id = 'local-' + (++serial); } while (ids.has(id));
        const title = file.name.replace(/\.[^.]+$/, '') || file.name;
        added.push(Object.freeze({ id, title, src }));
      }
      if (!added.length) return;
      tracks = Object.freeze(tracks.concat(added));
      if (!current) {
        select(tracks[0]);
        resetOrder();
      } else if (shuffle) {
        const start = order.indexOf(current) + 1;
        order = order.slice(0, start).concat(randomize(order.slice(start).concat(added)));
      } else {
        order = tracks;
      }
      notify();
    }

    function onError() {
      if (!current || !audio.error) return;
      setError(audio.error.code === 2 ? '网络中断，请重试。' : '无法播放，请检查音频地址或格式。');
    }

    function onPlaying() {
      if (current && !audio.paused && !audio.error) setError('');
    }

    function onAudioEvent(event) {
      if (destroyed) return;
      const previousError = error;
      const previousCurrent = current;
      if (event.type === 'playing') onPlaying();
      else if (event.type === 'error') onError();
      else if (event.type === 'ended') onEnded();
      if (error === previousError && current === previousCurrent) notify();
    }

    async function start() {
      const token = ++request;
      try {
        await audio.play();
      } catch (reason) {
        // 暂停或切曲可能在旧的 play() 返回前发生。
        if (token !== request || reason?.name === 'AbortError') return;
        if (audio.error) onError();
        else setError(reason?.name === 'NotAllowedError' ? '浏览器已阻止播放，请点击播放重试。' : '无法播放，请重试。');
      }
    }

    function play(id) {
      const track = id === undefined ? current : tracks.find(item => item.id === id);
      if (!track) return Promise.resolve();
      const changed = track !== current || !!error;
      if (track !== current || audio.error) select(track);
      error = '';
      const started = start();
      if (changed) notify();
      return started;
    }

    function pause() {
      if (!current) return;
      request++;
      audio.pause();
    }

    function seek(seconds) {
      if (!current || !Number.isFinite(seconds)) return;
      const end = Number.isFinite(audio.duration) ? audio.duration : Infinity;
      try {
        audio.currentTime = Math.max(0, Math.min(seconds, end));
      } catch {
        setError('当前音频暂时无法跳转。');
      }
    }

    function step(direction, automatic = false) {
      if (!current) return;
      let index = order.indexOf(current) + direction;
      if (automatic && repeat === 'one') index = order.indexOf(current);
      if (automatic && repeat === 'off' && index === order.length) return;
      const track = order[(index + order.length) % order.length];
      if (track === current) seek(0);
      return play(track.id);
    }

    function onEnded() {
      if (audio.ended) step(1, true);
    }

    function remove(id) {
      if (destroyed) return;
      const track = tracks.find(item => item.id === id);
      if (!track) return;
      const index = order.indexOf(track);
      tracks = Object.freeze(tracks.filter(item => item !== track));
      order = shuffle ? order.filter(item => item !== track) : tracks;
      const resume = track === current && !audio.paused && !audio.ended && !audio.error;
      if (track === current) select(order[index] || order[0] || null);
      releaseUnused();
      if (resume && current) play();
      notify();
    }

    function handleVolumeChange() {
      if (!destroyed && onVolumeChange) onVolumeChange({ volume: audio.volume, muted: audio.muted });
    }

    function destroy() {
      if (destroyed) return;
      destroyed = true;
      listeners.clear();
      playbackEvents.forEach(name => audio.removeEventListener(name, onAudioEvent));
      audio.removeEventListener('volumechange', handleVolumeChange);
      tracks = Object.freeze([]);
      order = [];
      select(null);
      releaseUnused();
      if (original) {
        if (original.src !== null) audio.setAttribute('src', original.src);
        audio.loop = original.loop;
        audio.autoplay = original.autoplay;
      }
    }

    const player = {
      audio,
      get tracks() { return tracks; },
      get current() { return current; },
      get repeat() { return repeat; },
      get shuffle() { return shuffle; },
      get error() { return error; },
      get volume() { return audio.volume; },
      get muted() { return audio.muted; },
      get playing() { return isPlaying(); },
      get waiting() { return isWaiting(); },
      getSnapshot,
      subscribe(fn) {
        if (!destroyed && typeof fn === 'function') listeners.add(fn);
        return () => listeners.delete(fn);
      },
      setTracks, appendTracks, updateTracks, updateTrack, addFiles, play, pause, seek, remove, destroy,
      setVolume(value) {
        if (destroyed) return;
        const volume = clampVolume(value);
        if (volume !== null) audio.volume = volume;
      },
      setMuted(value) {
        if (destroyed) return;
        audio.muted = Boolean(value);
      },
      toggle() {
        return audio.paused || audio.ended || audio.error ? play() : pause();
      },
      next() { return step(1); },
      previous() { return step(-1); },
      setRepeat(mode) {
        if (destroyed || repeat === mode || !['off', 'all', 'one'].includes(mode)) return;
        repeat = mode;
        notify();
      },
      setShuffle(value) {
        if (destroyed || shuffle === Boolean(value)) return;
        shuffle = Boolean(value);
        resetOrder();
        notify();
      }
    };
    playbackEvents.forEach(name => audio.addEventListener(name, onAudioEvent));
    audio.addEventListener('volumechange', handleVolumeChange);
    return player;
  }

  window.Aether = window.Aether || {};
  window.Aether.media = window.Aether.media || {};
  window.Aether.media.createPlayer = createPlayer;
}());
