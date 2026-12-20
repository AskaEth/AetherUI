/*!
 * Aether UI · Web 0.1.2_b
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */
(function () {
  'use strict';

  const paths = {
    add: 'M12 5v14M5 12h14',
    search: 'M17 10a7 7 0 1 1-14 0 7 7 0 1 1 14 0Zm-2 5 6 6',
    items: 'M3 5h12M3 11h8M3 17h5M19 16V4l3 2M19 16a3 3 0 1 1-6 0 3 3 0 1 1 6 0Z',
    groups: 'M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h7v7h-7z',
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
    const tile = element('span', 'ae-media-list-art ae-radius-micro');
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
    const row = element('li', 'ae-media-list-item ae-radius-control');
    row.dataset.key = key;
    const main = button('ae-media-list-open ae-radius-control');
    const text = element('span', 'ae-media-list-copy');
    text.append(element('strong', '', title), element('span', '', detail));
    main.append(cover(url), text);
    row.append(main);
    return row;
  }

  function trackItem(track, queue, text) {
    const title = track.title || text.untitled;
    const detail = [track.artist || text.unknownBy, track.album].filter(Boolean).join(' · ');
    const row = item(track.id, title, detail, track.cover);
    const main = row.firstElementChild;
    main.title = `${title} · ${detail}`;
    main.setAttribute('aria-label', `播放 ${main.title}`);
    const action = element('span', 'ae-media-list-action');
    action.append(icon('play'), icon('pause'));
    main.append(action);
    if (queue) {
      const remove = button('ae-media-list-remove ae-radius-control', 'remove');
      remove.title = text.remove;
      remove.setAttribute('aria-label', `${text.remove} ${main.title}`);
      row.append(remove);
    }
    return row;
  }

  function groupItem(name, tracks, text) {
    const artists = new Set(tracks.map(track => track.artist || text.unknownBy));
    const artist = artists.size > 1 ? text.multipleBy : artists.values().next().value;
    const detail = `${tracks.length} ${text.itemUnit} · ${artist}`;
    const row = item(name, name, detail, tracks.find(track => track.cover)?.cover);
    const main = row.firstElementChild;
    main.title = `${name} · ${detail}`;
    main.setAttribute('aria-label', `查看${text.group} ${main.title}`);
    main.append(element('span', 'ae-media-list-current ae-radius-micro', text.current));
    return row;
  }

  function mountList(root, player, options = {}) {
    const queue = options.variant === 'queue';
    const text = {
      heading: options.heading ?? (queue ? '播放队列' : '媒体列表'),
      add: options.addLabel ?? '添加媒体',
      search: options.searchPlaceholder ?? '搜索标题、作者或分类',
      item: options.itemLabel ?? '条目',
      group: options.groupLabel ?? '分组',
      itemUnit: options.itemUnit ?? '条',
      groupUnit: options.groupUnit ?? '个',
      untitled: options.untitledLabel ?? '未命名条目',
      current: options.currentLabel ?? '当前',
      remove: options.removeLabel ?? '从队列移除',
      unknownBy: options.unknownBy ?? '未知作者',
      unknownGroup: options.unknownGroup ?? '未知分组',
      multipleBy: options.multipleBy ?? '多位作者',
      empty: options.emptyText ?? (queue ? '播放队列为空' : '暂无内容。'),
      emptyFilter: options.emptyFilterText ?? '没有匹配的结果，请换个关键词。',
      partialAdd: options.partialAddText ?? (added => `已添加 ${added} ${text.itemUnit}，部分文件无法导入。`)
    };
    const groupOf = track => track.album || text.unknownGroup;
    const controller = new AbortController();
    const { signal } = controller;
    const panel = element('section', `ae-card ae-media-list ${queue ? 'ae-media-list-queue' : 'ae-media-list-library'}`);
    const heading = element('h2', '', text.heading);
    heading.tabIndex = -1;
    panel.setAttribute('aria-label', heading.textContent);
    const head = element('div', 'ae-media-list-head');
    const count = element('span', 'ae-media-list-count');
    count.setAttribute('role', 'status');
    const list = element('ol', 'ae-media-list-list');
    list.setAttribute('role', 'list');
    const empty = element('p', 'ae-media-list-empty');
    head.append(heading, count);
    panel.append(head);

    let tracks = [];
    let query = '';
    let grouped = false;
    let selected = null;
    let back;
    const rows = new Map();
    let current;

    if (!queue) {
      const picker = element('input', 'ae-media-list-files');
      picker.type = 'file';
      picker.accept = 'audio/*,.mp3,.m4a,.flac,.wav,.ogg,.oga,.opus,.aac,.webm,.aif,.aiff';
      picker.multiple = true;
      picker.hidden = true;
      const add = button('ae-btn ae-media-list-add', 'add', text.add);
      const result = element('div', 'ae-media-list-result');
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
          if (query || grouped) {
            query = '';
            switchView(false);
          }
          list.scrollTop = list.scrollHeight;
        }
        result.textContent = added < files.length ? text.partialAdd(added, files.length) : '';
      }, { signal });

      const search = element('div', 'ae-media-list-search');
      const input = element('input', 'ae-input');
      input.type = 'search';
      input.placeholder = text.search;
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

      const toolbar = element('div', 'ae-media-list-tools');
      const itemsTab = button('ae-btn ae-btn-ghost', 'items', text.item);
      const groupsTab = button('ae-btn ae-btn-ghost', 'groups', text.group);
      function switchView(showGroups) {
        grouped = showGroups;
        selected = null;
        itemsTab.setAttribute('aria-pressed', String(!grouped));
        groupsTab.setAttribute('aria-pressed', String(grouped));
        render(true);
      }
      itemsTab.addEventListener('click', () => switchView(false), { signal });
      groupsTab.addEventListener('click', () => switchView(true), { signal });
      itemsTab.setAttribute('aria-pressed', 'true');
      groupsTab.setAttribute('aria-pressed', 'false');
      toolbar.append(itemsTab, groupsTab);
      back = button('ae-btn ae-btn-ghost ae-media-list-back', 'back');
      back.append(element('span', ''));
      back.addEventListener('click', () => {
        const name = selected;
        switchView(true);
        (rows.get(name) || groupsTab).focus();
      }, { signal });
      panel.append(search, toolbar, back);
    }

    function markCurrent() {
      const track = player.current;
      const grid = grouped && selected === null;
      const next = track && rows.get(grid ? groupOf(track) : track.id);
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
      current.setAttribute('aria-label', `${playing ? '暂停' : '播放'}当前${text.item} ${current.title}`);
    }

    function render(reset) {
      const focused = list.contains(document.activeElement) && document.activeElement.closest('li');
      const index = focused && Array.prototype.indexOf.call(list.children, focused);
      const removing = focused && document.activeElement.classList.contains('ae-media-list-remove');
      const scroll = reset ? 0 : list.scrollTop;
      let visible = query ? tracks.filter(track =>
        [track.title, track.artist, track.album].some(value => value && value.toLowerCase().includes(query))
      ) : tracks;
      if (selected !== null && !visible.some(track => groupOf(track) === selected)) selected = null;
      const grid = grouped && selected === null;
      const groups = new Map();
      if (grid) {
        for (const track of visible) {
          const name = groupOf(track);
          if (!groups.has(name)) groups.set(name, []);
          groups.get(name).push(track);
        }
      } else if (selected !== null) {
        visible = visible.filter(track => groupOf(track) === selected);
      }
      if (back) {
        const restoreBack = document.activeElement === back && !selected;
        back.hidden = selected === null;
        back.lastElementChild.textContent = selected || '';
        back.setAttribute('aria-label', `返回${text.group}列表，当前${text.group} ${selected || ''}`);
        if (restoreBack) heading.focus();
      }
      rows.clear();
      current = null;
      const items = grid ? Array.from(groups, ([name, group]) => groupItem(name, group, text))
        : visible.map(track => trackItem(track, queue, text));
      const fragment = document.createDocumentFragment();
      for (const row of items) {
        rows.set(row.dataset.key, row.firstElementChild);
        fragment.append(row);
      }
      list.classList.toggle('ae-media-list-grid', grid);
      list.replaceChildren(fragment);
      list.hidden = !items.length;
      empty.hidden = !!items.length;
      empty.textContent = !tracks.length ? text.empty : text.emptyFilter;
      count.textContent = grid ? `${items.length} ${text.groupUnit}` : `${items.length} ${text.itemUnit}`;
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
      if (grouped && selected === null) {
        selected = key;
        render(true);
        back.focus();
      } else if (control.classList.contains('ae-media-list-remove')) {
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
  const media = aether.media = aether.media || {};
  media.mountList = mountList;
}());
