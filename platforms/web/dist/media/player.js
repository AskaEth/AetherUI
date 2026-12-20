/*!
 * Aether UI · Web 0.1.1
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

    function notify() {
      listeners.forEach(fn => fn(player));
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
      const ids = new Set();
      const queue = [];
      for (const track of list || []) {
        if (!track || typeof track.id !== 'string' || ids.has(track.id) ||
            typeof track.src !== 'string' || !track.src.trim()) continue;
        ids.add(track.id);
        queue.push(Object.freeze({ ...track }));
      }
      tracks = Object.freeze(queue);
      select(tracks[0] || null);
      resetOrder();
      releaseUnused();
      notify();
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
      audio.removeEventListener('ended', onEnded);
      audio.removeEventListener('error', onError);
      audio.removeEventListener('playing', onPlaying);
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
      subscribe(fn) {
        if (!destroyed && typeof fn === 'function') listeners.add(fn);
        return () => listeners.delete(fn);
      },
      setTracks, updateTrack, addFiles, play, pause, seek, remove, destroy,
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
    audio.addEventListener('ended', onEnded);
    audio.addEventListener('error', onError);
    audio.addEventListener('playing', onPlaying);
    audio.addEventListener('volumechange', handleVolumeChange);
    return player;
  }

  window.Aether = window.Aether || {};
  window.Aether.media = window.Aether.media || {};
  window.Aether.media.createPlayer = createPlayer;
}());
