/*!
 * Aether UI · Web 0.1.2_b
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */
(function () {
  'use strict';

  function parseStamp(value) {
    // LRC 常用 mm:ss.xx；长音频可写成带小数的 hh:mm:ss.xxx。
    const long = /^(\d+):([0-5]?\d):([0-5]?\d)[.,](\d{1,3})$/.exec(value);
    const stamp = long || /^(\d+):([0-5]?\d)(?:[.,:](\d{1,3}))?$/.exec(value);
    if (!stamp) return null;
    const [minutes, seconds, fraction = ''] = stamp.slice(-3);
    const hours = long ? long[1] : 0;
    const total = hours * 3600000 + minutes * 60000 + seconds * 1000 + Number(fraction.padEnd(3, '0'));
    return Number.isSafeInteger(total) ? total : null;
  }

  function parseTimedText(source) {
    const rows = [];
    const plain = [];
    let offset = 0;
    for (let line of source.split(/\r\n?|\n/)) {
      line = line.trim();
      const shift = /^\[offset\s*:\s*([+-]?\d+)\]$/i.exec(line);
      if (shift) {
        if (Number.isSafeInteger(+shift[1])) offset = +shift[1];
        continue;
      }
      if (/^\[(?:ar|al|ti|au|by|re|ve|length|tool|language):.*\]$/i.test(line)) continue;
      const tags = [];
      while (line.startsWith('[')) {
        const end = line.indexOf(']');
        if (end < 0) break;
        const ms = parseStamp(line.slice(1, end));
        if (ms === null) break;
        tags.push(ms);
        line = line.slice(end + 1).replace(/^\s*/, '');
      }
      if (tags.length) {
        // 同步译文使用自己的时间戳；逐字标记只保留正文。
        const text = line.replace(/<\d+:[0-5]?\d(?:[.:]\d{1,3})?>/g, '').trim();
        if (text) tags.forEach(ms => rows.push({ ms, text }));
      } else {
        plain.push(line);
      }
    }

    const cues = [];
    for (const row of rows.sort((a, b) => a.ms - b.ms)) {
      // 正偏移延后，负偏移提前。保留零点前的时间，避免不同文本被合并。
      const ms = row.ms + offset;
      const last = cues[cues.length - 1];
      if (last && last.ms === ms) last.text += '\n' + row.text;
      else cues.push({ ms, text: row.text });
    }
    return { cues, text: plain.join('\n').trim() };
  }

  function element(tag, classes, text = '') {
    const node = document.createElement(tag);
    node.className = classes;
    node.textContent = text;
    return node;
  }

  function lineButton(cue, index) {
    const button = element('button', 'ae-timed-text-line ae-radius-control');
    button.type = 'button';
    button.tabIndex = index ? -1 : 0;
    button.dataset.index = index;
    const seconds = Math.floor(Math.max(0, cue.ms) / 1000);
    const time = Math.floor(seconds / 60) + ':' + String(seconds % 60).padStart(2, '0');
    button.append(element('span', 'ae-timed-text-time', time), element('span', 'ae-timed-text-words', cue.text));
    return button;
  }

  function mountTimedText(root, player, options = {}) {
    const {
      align: requestedAlign = 'left',
      textKey = 'timedText',
      heading = '同步文本',
      ariaLabel = heading,
      emptyText = '暂无同步文本',
      idleText = '选择一个条目查看同步文本',
      followOn = '暂停跟随',
      followOff = '回到当前行'
    } = options;
    const audio = player.audio;
    const card = element('section', 'ae-timed-text ae-card');
    card.setAttribute('data-ae-align', ['left', 'center', 'right'].includes(requestedAlign) ? requestedAlign : 'left');
    const header = element('div', 'ae-timed-text-header');
    const follow = element('button', 'ae-btn ae-btn-sm ae-btn-ghost');
    follow.type = 'button';
    card.setAttribute('aria-label', ariaLabel);
    const mode = element('span', 'ae-timed-text-mode', '纯文本');
    const viewport = element('div', 'ae-timed-text-window ae-radius-control');
    const view = element('div', 'ae-timed-text-view ae-radius-control');
    view.setAttribute('role', 'group');
    viewport.append(view);
    const announcements = element('span', 'ae-timed-text-announcements');
    announcements.setAttribute('role', 'status');
    announcements.setAttribute('aria-live', 'polite');
    announcements.setAttribute('aria-atomic', 'true');
    header.append(element('h2', 'ae-timed-text-title', heading), mode, follow);
    card.append(header, viewport, announcements);
    root.append(card);

    let track;
    let cues = [];
    let current = -1;
    let cursor = 0;
    let following = true;
    let followScroll = false;
    let scrollPosition = 0;
    let nextAnnouncement = 0;
    const reducedMotion = window.matchMedia?.('(prefers-reduced-motion: reduce)');

    function setFollowing(value) {
      following = value;
      if (!value) followScroll = false;
      view.classList.toggle('is-browsing', !value);
      follow.textContent = value ? followOn : followOff;
      follow.setAttribute('aria-pressed', String(value));
      follow.classList.toggle('ae-btn-ghost', value);
    }

    function setCursor(index) {
      if (cursor === index) return;
      view.children[cursor]?.setAttribute('tabindex', '-1');
      cursor = index;
      view.children[cursor]?.setAttribute('tabindex', '0');
    }

    function center() {
      if (!following || !cues.length) return;
      setCursor(Math.max(0, current));
      const line = view.children[cursor];
      if (!line) return;
      // 保留上方阅读空间，让活动行靠近阅读锚点而非占据视窗中心。
      const anchor = Math.max(24, view.clientHeight * .32);
      const max = Math.max(0, view.scrollHeight - view.clientHeight);
      scrollPosition = Math.max(0, Math.min(max, line.offsetTop - anchor));
      followScroll = !reducedMotion?.matches && Math.abs(view.scrollTop - scrollPosition) > 1;
      if (typeof view.scrollTo === 'function') {
        view.scrollTo({ top: scrollPosition, behavior: reducedMotion?.matches ? 'auto' : 'smooth' });
      } else {
        view.scrollTop = scrollPosition;
        followScroll = false;
      }
      if (!followScroll) scrollPosition = view.scrollTop;
    }

    function updateHierarchy() {
      const active = current;
      for (let index = 0; index < cues.length; index++) {
        const line = view.children[index];
        if (!line) continue;
        const distance = active < 0 ? 0 : Math.min(4, Math.abs(index - active));
        line.dataset.timedTextDistance = String(distance);
      }
    }

    function updateCurrent(index) {
      const next = index >= 0 && index < cues.length ? index : -1;
      if (current === next) return;
      if (current >= 0) view.children[current]?.removeAttribute('aria-current');
      current = next;
      if (current >= 0) view.children[current]?.setAttribute('aria-current', 'time');
      updateHierarchy();
      center();
    }

    function sync() {
      const ms = Math.round(audio.currentTime * 1000);
      let lo = 0;
      let hi = cues.length;
      while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        if (cues[mid].ms <= ms) lo = mid + 1;
        else hi = mid;
      }
      updateCurrent(lo - 1);
      // 快速拖动或密集换行时只读最新一句，手动浏览时由焦点朗读。
      if (!following || current < 0 || audio.paused || audio.seeking || audio.ended || audio.error) return;
      const text = cues[current].text;
      const now = performance.now();
      if (text !== announcements.textContent && now >= nextAnnouncement) {
        announcements.textContent = text;
        nextAnnouncement = now + 1200;
      }
    }

    function render() {
      if (track === player.current) return;
      track = player.current;
      announcements.textContent = '';
      const source = track && typeof track[textKey] === 'string' ? track[textKey] : '';
      const parsed = parseTimedText(source);
      cues = parsed.cues;
      cursor = 0;
      current = -1;
      setFollowing(true);
      viewport.classList.toggle('is-plain', !cues.length && !!parsed.text);
      follow.hidden = !cues.length;
      mode.hidden = !!cues.length || !parsed.text;
      view.replaceChildren();
      view.scrollTop = scrollPosition = 0;
      if (cues.length) {
        view.removeAttribute('tabindex');
        view.setAttribute('aria-label', `${heading}，上下键浏览，回车定位`);
        const fragment = document.createDocumentFragment();
        cues.forEach((cue, i) => fragment.append(lineButton(cue, i)));
        view.append(fragment);
        sync();
      } else {
        view.tabIndex = parsed.text ? 0 : -1;
        view.setAttribute('aria-label', `${heading}正文`);
        const empty = track ? emptyText : idleText;
        view.append(element('p', parsed.text ? 'ae-timed-text-plain' : 'ae-timed-text-empty', parsed.text || empty));
      }
    }

    const listeners = new AbortController();
    const listenerOptions = { signal: listeners.signal };
    function userScroll() {
      if (!cues.length) return;
      followScroll = false;
      if (following) setFollowing(false);
      scrollPosition = view.scrollTop;
    }
    view.addEventListener('wheel', userScroll, { signal: listenerOptions.signal, passive: true });
    view.addEventListener('pointerdown', userScroll, listenerOptions);
    view.addEventListener('touchstart', userScroll, { signal: listenerOptions.signal, passive: true });
    view.addEventListener('scroll', () => {
      if (followScroll) {
        if (Math.abs(view.scrollTop - scrollPosition) <= 1) {
          followScroll = false;
          scrollPosition = view.scrollTop;
        }
        return;
      }
      if (following && cues.length && Math.abs(view.scrollTop - scrollPosition) > 1) setFollowing(false);
    }, listenerOptions);
    view.addEventListener('focusin', event => {
      if (event.target === view) return;
      setCursor(Number(event.target.dataset.index));
      setFollowing(false);
    }, listenerOptions);
    view.addEventListener('keydown', event => {
      if (!cues.length || event.altKey || event.ctrlKey || event.metaKey) return;
      const last = cues.length - 1;
      let index;
      switch (event.key) {
        case 'ArrowUp': index = Math.max(0, cursor - 1); break;
        case 'ArrowDown': index = Math.min(last, cursor + 1); break;
        case 'Home': index = 0; break;
        case 'End': index = last; break;
        default: return;
      }
      event.preventDefault();
      view.children[index].focus();
    }, listenerOptions);
    view.addEventListener('click', event => {
      const line = event.target.closest('.ae-timed-text-line');
      if (!line) return;
      const index = Number(line.dataset.index);
      player.seek(Math.max(0, cues[index].ms) / 1000);
      follow.focus({ preventScroll: true });
      setFollowing(true);
      updateCurrent(index);
      sync();
      center();
    }, listenerOptions);
    follow.addEventListener('click', () => {
      setFollowing(!following);
      center();
    }, listenerOptions);
    for (const type of ['timeupdate', 'seeking', 'seeked', 'loadedmetadata', 'play', 'pause', 'ended']) {
      audio.addEventListener(type, sync, listenerOptions);
    }
    const observer = window.ResizeObserver && new ResizeObserver(center);
    observer?.observe(view);
    const unsubscribe = player.subscribe(render);
    render();
    return () => {
      unsubscribe();
      observer?.disconnect();
      listeners.abort();
      card.remove();
    };
  }

  const aether = window.Aether = window.Aether || {};
  const media = aether.media = aether.media || {};
  media.mountTimedText = mountTimedText;
}());
