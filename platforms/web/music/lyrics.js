/* Aether Music 0.1.0 · 同步歌词 */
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

  function parseLyrics(source) {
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
      // 正偏移延后，负偏移提前。保留零点前的时间，避免不同歌词被合并。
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

  function lyricButton(cue, index) {
    const button = element('button', 'ae-lyrics-line ae-radius-control');
    button.type = 'button';
    button.tabIndex = index ? -1 : 0;
    button.dataset.index = index;
    const seconds = Math.floor(Math.max(0, cue.ms) / 1000);
    const time = Math.floor(seconds / 60) + ':' + String(seconds % 60).padStart(2, '0');
    button.append(element('span', 'ae-lyrics-time', time), element('span', 'ae-lyrics-words', cue.text));
    return button;
  }

  function mountLyrics(root, player) {
    const audio = player.audio;
    const card = element('section', 'ae-lyrics ae-card');
    const header = element('div', 'ae-lyrics-header');
    const follow = element('button', 'ae-btn ae-btn-sm ae-btn-ghost');
    follow.type = 'button';
    card.setAttribute('aria-label', '歌词');
    const mode = element('span', 'ae-lyrics-mode', '纯文本');
    const view = element('div', 'ae-lyrics-view ae-radius-control');
    view.setAttribute('role', 'group');
    const announcements = element('span', 'ae-lyrics-announcements');
    announcements.setAttribute('role', 'status');
    announcements.setAttribute('aria-live', 'polite');
    announcements.setAttribute('aria-atomic', 'true');
    header.append(element('h2', 'ae-lyrics-title', '歌词'), mode, follow);
    card.append(header, view, announcements);
    root.append(card);

    let track;
    let cues = [];
    let current = -1;
    let cursor = 0;
    let following = true;
    let scrollPosition = 0;
    let nextAnnouncement = 0;

    function setFollowing(value) {
      following = value;
      follow.textContent = value ? '暂停跟随' : '回到当前行';
      follow.classList.toggle('ae-btn-ghost', value);
    }

    function setCursor(index) {
      if (cursor === index) return;
      view.children[cursor].tabIndex = -1;
      cursor = index;
      view.children[cursor].tabIndex = 0;
    }

    function center() {
      if (!following || !cues.length) return;
      setCursor(Math.max(0, current));
      const line = view.children[cursor];
      // 只滚动歌词区，长段落从头阅读，避免牵动宿主页面。
      view.scrollTop = line.offsetTop - Math.max(6, (view.clientHeight - line.offsetHeight) / 2);
      scrollPosition = view.scrollTop;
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
      if (current !== lo - 1) {
        if (current >= 0) view.children[current].removeAttribute('aria-current');
        current = lo - 1;
        if (current >= 0) view.children[current].setAttribute('aria-current', 'time');
        center();
      }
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
      const source = typeof track?.lyrics === 'string' ? track.lyrics : '';
      const parsed = parseLyrics(source);
      cues = parsed.cues;
      cursor = 0;
      current = -1;
      setFollowing(true);
      follow.hidden = !cues.length;
      mode.hidden = !!cues.length || !parsed.text;
      view.replaceChildren();
      view.scrollTop = scrollPosition = 0;
      if (cues.length) {
        view.removeAttribute('tabindex');
        view.setAttribute('aria-label', '同步歌词，上下键浏览，回车定位');
        const fragment = document.createDocumentFragment();
        cues.forEach((cue, i) => fragment.append(lyricButton(cue, i)));
        view.append(fragment);
        sync();
      } else {
        view.tabIndex = parsed.text ? 0 : -1;
        view.setAttribute('aria-label', '歌词正文');
        const empty = track ? '暂无歌词' : '选一首歌查看歌词';
        view.append(element('p', parsed.text ? 'ae-lyrics-plain' : 'ae-lyrics-empty', parsed.text || empty));
      }
    }

    const listeners = new AbortController();
    const options = { signal: listeners.signal };
    view.addEventListener('scroll', () => {
      if (following && cues.length && view.scrollTop !== scrollPosition) setFollowing(false);
    }, options);
    view.addEventListener('focusin', event => {
      if (event.target === view) return;
      setCursor(Number(event.target.dataset.index));
      setFollowing(false);
    }, options);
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
    }, options);
    view.addEventListener('click', event => {
      const line = event.target.closest('.ae-lyrics-line');
      if (!line) return;
      player.seek(Math.max(0, cues[line.dataset.index].ms) / 1000);
      follow.focus({ preventScroll: true });
      setFollowing(true);
      sync();
      center();
    }, options);
    follow.addEventListener('click', () => {
      setFollowing(!following);
      center();
    }, options);
    for (const type of ['timeupdate', 'seeking', 'seeked', 'loadedmetadata', 'play', 'pause', 'ended']) {
      audio.addEventListener(type, sync, options);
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

  window.Aether = window.Aether || {};
  window.Aether.music = window.Aether.music || {};
  window.Aether.music.mountLyrics = mountLyrics;
}());
