(function () {
  'use strict';

  const paths = {
    add: 'M12 5v14M5 12h14',
    search: 'M17 10a7 7 0 1 1-14 0 7 7 0 1 1 14 0Zm-2 5 6 6',
    tracks: 'M3 5h12M3 11h8M3 17h5M19 16V4l3 2M19 16a3 3 0 1 1-6 0 3 3 0 1 1 6 0Z',
    albums: 'M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h7v7h-7z',
    note: 'M17 16V3L9 5v13M17 7 9 9M9 18a3 3 0 1 1-6 0 3 3 0 1 1 6 0ZM17 16a3 3 0 1 1-6 0 3 3 0 1 1 6 0Z',
    back: 'M10 5 3 12l7 7M3 12h18',
    play: 'M6 4v16l13-8Z',
    pause: 'M7 5v14M17 5v14',
    remove: 'M5 5l14 14M19 5 5 19'
  };

  function element(tag, classes, text) {
    const node = document.createElement(tag);
    node.className = classes;
    if (text) node.textContent = text;
    return node;
  }

  function icon(name) {
    const svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
    const path = document.createElementNS(svg.namespaceURI, 'path');
    svg.setAttribute('viewBox', '0 0 24 24');
    svg.setAttribute('aria-hidden', 'true');
    path.setAttribute('d', paths[name]);
    svg.append(path);
    return svg;
  }

  function button(classes, symbol, label) {
    const control = element('button', classes, label);
    control.type = 'button';
    if (symbol) control.prepend(icon(symbol));
    return control;
  }

  function cover(url) {
    const tile = element('span', 'ae-collection-art ae-radius-micro');
    tile.setAttribute('aria-hidden', 'true');
    tile.append(icon('note'));
    if (url) {
      const image = document.createElement('img');
      image.alt = '';
      image.loading = 'lazy';
      image.addEventListener('error', () => image.remove(), { once: true });
      image.src = url;
      tile.append(image);
    }
    return tile;
  }

  function item(key, title, detail, url) {
    const row = element('li', 'ae-collection-item ae-radius-control');
    row.dataset.key = key;
    const main = button('ae-collection-open ae-radius-control');
    const text = element('span', 'ae-collection-copy');
    text.append(element('strong', '', title), element('span', '', detail));
    main.append(cover(url), text);
    row.append(main);
    return row;
  }

  function trackItem(track, queue) {
    const title = track.title || '未命名曲目';
    const detail = [track.artist || '未知艺术家', track.album].filter(Boolean).join(' · ');
    const row = item(track.id, title, detail, track.cover);
    const main = row.firstElementChild;
    main.title = `${title} · ${detail}`;
    main.setAttribute('aria-label', `播放 ${main.title}`);
    const action = element('span', 'ae-collection-action');
    action.append(icon('play'), icon('pause'));
    main.append(action);
    if (queue) {
      const remove = button('ae-collection-remove ae-radius-control', 'remove');
      remove.title = '从队列移除';
      remove.setAttribute('aria-label', `从队列移除 ${main.title}`);
      row.append(remove);
    }
    return row;
  }

  function albumItem(name, tracks) {
    const artists = new Set(tracks.map(track => track.artist || '未知艺术家'));
    const artist = artists.size > 1 ? '多位艺术家' : artists.values().next().value;
    const detail = `${tracks.length} 首 · ${artist}`;
    const row = item(name, name, detail, tracks.find(track => track.cover)?.cover);
    const main = row.firstElementChild;
    main.title = `${name} · ${detail}`;
    main.setAttribute('aria-label', `查看专辑 ${main.title}`);
    main.append(element('span', 'ae-collection-current ae-radius-micro', '当前'));
    return row;
  }

  function albumOf(track) {
    return track.album || '未知专辑';
  }

  function mount(root, player, queue) {
    const controller = new AbortController();
    const { signal } = controller;
    const panel = element('section', `ae-card ae-collection ${queue ? 'ae-queue' : 'ae-library'}`);
    const heading = element('h2', '', queue ? '播放队列' : '音乐库');
    heading.tabIndex = -1;
    panel.setAttribute('aria-label', heading.textContent);
    const head = element('div', 'ae-collection-head');
    const count = element('span', 'ae-collection-count');
    count.setAttribute('role', 'status');
    const list = element('ol', 'ae-collection-list');
    list.setAttribute('role', 'list');
    const empty = element('p', 'ae-collection-empty');
    head.append(heading, count);
    panel.append(head);

    let tracks = [];
    let query = '';
    let albums = false;
    let selected = null;
    let back;
    const rows = new Map();
    let current;

    if (!queue) {
      const picker = element('input', 'ae-collection-files');
      picker.type = 'file';
      picker.accept = 'audio/*,.mp3,.m4a,.flac,.wav,.ogg,.oga,.opus,.aac,.webm,.aif,.aiff';
      picker.multiple = true;
      picker.hidden = true;
      const add = button('ae-btn ae-collection-add', 'add', '添加音乐');
      const result = element('div', 'ae-collection-result');
      result.setAttribute('role', 'status');
      head.append(add, picker);
      panel.append(result);
      add.addEventListener('click', () => picker.click(), { signal });
      picker.addEventListener('change', () => {
        const files = Array.from(picker.files);
        picker.value = '';
        if (!files.length) return;
        const before = player.tracks.length;
        player.addFiles(files);
        const added = player.tracks.length - before;
        if (added) {
          input.value = '';
          if (query || albums) {
            query = '';
            switchView(false);
          }
          list.scrollTop = list.scrollHeight;
        }
        result.textContent = added < files.length ? `已添加 ${added} 首，部分文件无法导入，请检查音频格式。` : '';
      }, { signal });

      const search = element('div', 'ae-collection-search');
      const input = element('input', 'ae-input');
      input.type = 'search';
      input.placeholder = '搜索曲目、艺术家或专辑';
      input.setAttribute('aria-label', input.placeholder);
      input.addEventListener('keydown', event => {
        if (event.key === 'Enter' && !event.isComposing) event.preventDefault();
      }, { signal });
      input.addEventListener('input', () => {
        query = input.value.trim().toLowerCase();
        selected = null;
        render(true);
      }, { signal });
      search.append(input, icon('search'));

      const toolbar = element('div', 'ae-collection-tools');
      const songs = button('ae-btn ae-btn-ghost', 'tracks', '曲目');
      const records = button('ae-btn ae-btn-ghost', 'albums', '专辑');
      function switchView(showAlbums) {
        albums = showAlbums;
        selected = null;
        songs.setAttribute('aria-pressed', String(!albums));
        records.setAttribute('aria-pressed', String(albums));
        render(true);
      }
      songs.addEventListener('click', () => switchView(false), { signal });
      records.addEventListener('click', () => switchView(true), { signal });
      songs.setAttribute('aria-pressed', 'true');
      records.setAttribute('aria-pressed', 'false');
      toolbar.append(songs, records);
      back = button('ae-btn ae-btn-ghost ae-collection-back', 'back');
      back.append(element('span', ''));
      back.addEventListener('click', () => {
        const name = selected;
        switchView(true);
        (rows.get(name) || records).focus();
      }, { signal });
      panel.append(search, toolbar, back);
    }

    function markCurrent() {
      const track = player.current;
      const grid = albums && selected === null;
      const next = track && rows.get(grid ? albumOf(track) : track.id);
      if (current && current !== next) {
        current.removeAttribute('aria-current');
        current.classList.remove('is-playing');
        if (!grid) current.setAttribute('aria-label', `播放 ${current.title}`);
      }
      current = next;
      if (!current) return;
      current.setAttribute('aria-current', 'true');
      if (grid) return;
      const playing = !player.audio.paused && !player.audio.ended && !player.audio.error;
      current.classList.toggle('is-playing', playing);
      current.setAttribute('aria-label', `${playing ? '暂停' : '播放'}当前曲目 ${current.title}`);
    }

    function render(reset) {
      const focused = list.contains(document.activeElement) && document.activeElement.closest('li');
      const index = focused && Array.prototype.indexOf.call(list.children, focused);
      const removing = focused && document.activeElement.classList.contains('ae-collection-remove');
      const scroll = reset ? 0 : list.scrollTop;
      let visible = query ? tracks.filter(track =>
        [track.title, track.artist, track.album].some(value => value && value.toLowerCase().includes(query))
      ) : tracks;
      if (selected !== null && !visible.some(track => albumOf(track) === selected)) selected = null;
      const grid = albums && selected === null;
      const groups = new Map();
      if (grid) {
        for (const track of visible) {
          const name = albumOf(track);
          if (!groups.has(name)) groups.set(name, []);
          groups.get(name).push(track);
        }
      } else if (selected !== null) {
        visible = visible.filter(track => albumOf(track) === selected);
      }
      if (back) {
        const restoreBack = document.activeElement === back && !selected;
        back.hidden = selected === null;
        back.lastElementChild.textContent = selected || '';
        back.setAttribute('aria-label', `返回专辑列表，当前专辑 ${selected || ''}`);
        if (restoreBack) heading.focus();
      }
      rows.clear();
      current = null;
      const items = grid ? Array.from(groups, ([name, group]) => albumItem(name, group))
        : visible.map(track => trackItem(track, queue));
      const fragment = document.createDocumentFragment();
      for (const row of items) {
        rows.set(row.dataset.key, row.firstElementChild);
        fragment.append(row);
      }
      list.classList.toggle('ae-collection-grid', grid);
      list.replaceChildren(fragment);
      list.hidden = !items.length;
      empty.hidden = !!items.length;
      empty.textContent = !tracks.length ? (queue ? '播放队列为空' : '选择本地音频，可一次添加多首。') : '没有匹配的结果，请换个关键词。';
      count.textContent = grid ? `${items.length} 张` : `${items.length} 首`;
      markCurrent();
      list.scrollTop = scroll;
      if (focused && !reset) {
        const next = rows.get(focused.dataset.key) || list.children[Math.min(index, items.length - 1)]?.firstElementChild;
        if (!next) heading.focus();
        else (removing ? next.nextElementSibling : next).focus();
      }
    }

    list.addEventListener('click', event => {
      const control = event.target.closest('button');
      if (!control) return;
      const key = control.parentElement.dataset.key;
      if (albums && selected === null) {
        selected = key;
        render(true);
        back.focus();
      } else if (control.classList.contains('ae-collection-remove')) {
        player.remove(key);
      } else if (control.classList.contains('is-playing')) {
        player.pause();
      } else {
        player.play(key).catch(() => {});
      }
    }, { signal });

    panel.append(list, empty);
    root.append(panel);
    // 模式和播放状态变化时保留列表节点、滚动位置与键盘焦点。
    function sync() {
      const next = player.tracks;
      if (tracks.length === next.length && tracks.every((track, i) => track === next[i])) {
        markCurrent();
        return;
      }
      tracks = next.slice();
      render(false);
    }
    tracks = player.tracks.slice();
    render(true);
    const unsubscribe = player.subscribe(sync);
    for (const name of ['play', 'pause', 'ended', 'emptied', 'error']) {
      player.audio.addEventListener(name, markCurrent, { signal });
    }
    return () => {
      if (signal.aborted) return;
      controller.abort();
      unsubscribe();
      panel.remove();
    };
  }

  const aether = window.Aether = window.Aether || {};
  const music = aether.music = aether.music || {};
  music.mountLibrary = (root, player) => mount(root, player, false);
  music.mountQueue = (root, player) => mount(root, player, true);
}());
