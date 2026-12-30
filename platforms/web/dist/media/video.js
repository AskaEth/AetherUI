/*!
 * Aether UI · Web 0.1.5
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */
(function () {
  'use strict';

  const SVG_NS = 'http://www.w3.org/2000/svg';
  const DEFAULT_RATES = [0.5, 0.75, 1, 1.25, 1.5, 2];
  const DEFAULT_AUTO_HIDE = 1000;
  const DEFAULT_LIVE_TOLERANCE = 1;
  const icons = {
    play: { d: 'M7 4.5 19 12 7 19.5Z', fill: true },
    pause: { d: 'M6.5 5h3v14h-3z M14.5 5h3v14h-3z', fill: true },
    replay: { d: 'M12 5a7 7 0 1 1-6.1 3.6 M5 4.5V10h5.5' },
    volume: { d: 'M3 9h4l5-4v14l-5-4H3Z M16 9q2 3 0 6 M19 6q5 6 0 12' },
    muted: { d: 'M3 9h4l5-4v14l-5-4H3Z M16 10l5 5m0-5-5 5' },
    captions: { d: 'M4 5h16a2 2 0 0 1 2 2v10a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V7a2 2 0 0 1 2-2Z M7.5 11.5a2.2 2.2 0 0 1 3.4-1.2 M13.1 11.5a2.2 2.2 0 0 1 3.4-1.2 M7.5 15.2c.9 1 2.3 1 3.1.2 M13.1 15.2c.9 1 2.3 1 3.1.2' },
    fullscreen: { d: 'M4 9V4h5 M20 9V4h-5 M4 15v5h5 M20 15v5h-5' },
    exitFullscreen: { d: 'M9 4v5H4 M15 4v5h5 M9 20v-5H4 M15 20v-5h5' },
    pip: { d: 'M3 5h18v14H3Z M12 12h7v4h-7Z' },
    chevron: { d: 'm6 15 6-6 6 6' },
    retry: { d: 'M23 4v6h-6 M20.49 15a9 9 0 1 1-2.12-9.36L23 10' },
    warning: { d: 'M12 3 22 20H2Z M12 9v5 M12 17v.5' },
    more: { d: 'M5 12h.01 M12 12h.01 M19 12h.01', width: 2.8 }
  };
  let serial = 0;

  function element(tag, classes, text) {
    const node = document.createElement(tag);
    if (classes) node.className = classes;
    if (text !== undefined) node.textContent = text;
    return node;
  }

  function icon(name) {
    const spec = icons[name];
    const svg = document.createElementNS(SVG_NS, 'svg');
    svg.setAttribute('viewBox', '0 0 24 24');
    svg.setAttribute('aria-hidden', 'true');
    svg.setAttribute('focusable', 'false');
    const path = document.createElementNS(SVG_NS, 'path');
    path.setAttribute('d', spec.d);
    if (spec.fill) {
      path.setAttribute('fill', 'currentColor');
      path.setAttribute('stroke', 'none');
    } else {
      path.setAttribute('fill', 'none');
      path.setAttribute('stroke', 'currentColor');
      path.setAttribute('stroke-width', String(spec.width || 1.8));
      path.setAttribute('stroke-linecap', 'round');
      path.setAttribute('stroke-linejoin', 'round');
    }
    svg.append(path);
    return svg;
  }

  function setIcon(button, name) {
    const spec = icons[name];
    const path = button.querySelector('path');
    path.setAttribute('d', spec.d);
    if (spec.fill) {
      path.setAttribute('fill', 'currentColor');
      path.setAttribute('stroke', 'none');
    } else {
      path.setAttribute('fill', 'none');
      path.setAttribute('stroke', 'currentColor');
      path.setAttribute('stroke-width', String(spec.width || 1.8));
      path.setAttribute('stroke-linecap', 'round');
      path.setAttribute('stroke-linejoin', 'round');
    }
  }

  function iconButton(name, label, extra) {
    const button = element('button', 'ae-btn ae-btn-icon ae-btn-ghost ae-video-player-btn' + (extra ? ' ' + extra : ''));
    button.type = 'button';
    button.setAttribute('aria-label', label);
    button.title = label;
    button.append(icon(name));
    return button;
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

  function clock(time) {
    if (!Number.isFinite(time) || time < 0) time = 0;
    const total = Math.floor(time);
    const pad = n => String(n).padStart(2, '0');
    const hours = Math.floor(total / 3600);
    return (hours ? hours + ':' : '') + pad(Math.floor(total / 60) % 60) + ':' + pad(total % 60);
  }

  function formatRate(rate) {
    const value = Number(rate);
    const text = Number.isInteger(value) ? String(value) : String(Number(value.toFixed(2)));
    return text + '×';
  }

  function clampVolume(value) {
    if (typeof value !== 'number' && (typeof value !== 'string' || !value.trim())) return null;
    const number = Number(value);
    if (!Number.isFinite(number)) return null;
    return Math.min(1, Math.max(0, number));
  }

  function normalizeSources(input) {
    const list = Array.isArray(input) ? input : input ? [input] : [];
    const result = [];
    for (const item of list) {
      if (typeof item === 'string' && item.trim()) {
        result.push(Object.freeze({ src: item.trim(), type: '' }));
      } else if (item && typeof item === 'object' && typeof item.src === 'string' && item.src.trim()) {
        const type = typeof item.type === 'string' ? item.type.trim() : '';
        result.push(Object.freeze({ src: item.src.trim(), type }));
      }
    }
    return Object.freeze(result);
  }

  function normalizeTracks(input) {
    const result = [];
    for (const item of Array.isArray(input) ? input : []) {
      if (!item || typeof item.src !== 'string' || !item.src.trim()) continue;
      const kind = ['subtitles', 'captions', 'descriptions', 'chapters', 'metadata'].includes(item.kind)
        ? item.kind : 'subtitles';
      const lang = typeof item.srclang === 'string' ? item.srclang
        : typeof item.lang === 'string' ? item.lang : '';
      result.push(Object.freeze({
        src: item.src.trim(),
        kind,
        srclang: lang,
        label: typeof item.label === 'string' ? item.label : '',
        default: Boolean(item.default)
      }));
    }
    return Object.freeze(result);
  }

  function normalizeLiveMode(value) {
    if (value === true || value === 'true' || value === 'on' || value === 'live') return true;
    if (value === false || value === 'false' || value === 'off') return false;
    return 'auto';
  }

  function normalizeRates(input) {
    const list = Array.isArray(input) && input.length ? input : DEFAULT_RATES;
    const result = [];
    for (const item of list) {
      const value = typeof item === 'number' ? item : Number(item);
      if (!Number.isFinite(value) || value <= 0) continue;
      const rounded = Math.round(value * 100) / 100;
      if (!result.includes(rounded)) result.push(rounded);
    }
    if (!result.length) result.push(...DEFAULT_RATES);
    if (!result.includes(1)) result.push(1);
    result.sort((a, b) => a - b);
    return Object.freeze(result);
  }

  function fill(input, value) {
    const min = Number(input.min) || 0;
    const max = Number(input.max) || 100;
    const clamped = Math.max(min, Math.min(max, value));
    input.value = String(clamped);
    const span = max - min;
    input.style.setProperty('--played', (span > 0 ? (100 * (clamped - min) / span) : 0) + '%');
  }

  // 与 Transport 一致的指针范围交互：按下即定位，拖动捕获指针，松手提交 change。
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

  function mountVideoPlayer(host, options) {
    if (!host || typeof host.append !== 'function') {
      throw new TypeError('mountVideoPlayer 需要一个容器元素。');
    }
    options = options && typeof options === 'object' ? options : {};

    const life = new AbortController();
    const { signal } = life;
    const listeners = new Set();

    function listen(target, events, fn, opts) {
      events.split(' ').forEach(type => target.addEventListener(type, fn, { ...(opts || {}), signal }));
    }

    let destroyed = false;
    let ready = false;
    let error = '';
    let errorCode = 0;
    let idle = false;
    let hideTimer = 0;
    let hoverControls = false;
    let menuDismissUntil = 0;
    let overflowCollapsed = false;
    let overflowRaf = 0;
    let overflowSettlingUntil = 0;
    let resizeObserver = null;
    const overflowSecondaryWidths = { captions: 0, rate: 0, pip: 0 };
    const coarseQuery = typeof window.matchMedia === 'function'
      ? window.matchMedia('(hover: none), (pointer: coarse)')
      : null;
    let pointerMode = coarseQuery && coarseQuery.matches ? 'touch' : 'mouse';
    let preview = false;
    let errorTimer = 0;
    let title = typeof options.title === 'string' ? options.title : '';
    let poster = typeof options.poster === 'string' ? options.poster : '';
    const initialStream = options.srcObject && typeof options.srcObject === 'object' ? options.srcObject : null;
    let sources = initialStream ? Object.freeze([]) : normalizeSources(options.sources !== undefined ? options.sources : options.src);
    let tracks = normalizeTracks(options.tracks);
    let activeTrack = tracks.findIndex(item => item.default);
    if (activeTrack < 0) activeTrack = 0;
    let captionsOn = tracks.length > 0;
    let fullscreen = false;
    let pictureInPicture = false;
    let rate = 1;
    let trackEls = [];
    const rates = normalizeRates(options.playbackRates);
    const autoHideMs = options.autoHide === false ? 0
      : Number.isFinite(Number(options.autoHide)) ? Math.max(0, Number(options.autoHide)) : DEFAULT_AUTO_HIDE;
    const minExpandedWidth = 420;
    const overflowMode = options.overflowMenu === false || options.overflowMenu === 'off' || options.overflowMenu === 'never' ? 'off'
      : options.overflowMenu === 'always' || options.overflowMenu === 'on' || options.overflowMenu === 'force' ? 'always'
        : 'auto';
    let danmakuEnabled = Boolean(options.danmakuInput);
    const danmakuPlaceholder = typeof options.danmakuPlaceholder === 'string' && options.danmakuPlaceholder.trim()
      ? options.danmakuPlaceholder.trim()
      : typeof options.placeholder === 'string' && options.placeholder.trim()
        ? options.placeholder.trim()
        : '发一条弹幕…';
    const initialVolume = clampVolume(options.initialVolume);
    const initialMuted = options.initialMuted !== undefined ? Boolean(options.initialMuted) : Boolean(options.muted);
    let pendingStart = Number.isFinite(Number(options.startTime)) ? Math.max(0, Number(options.startTime)) : null;
    let liveMode = normalizeLiveMode(options.live);
    const liveLabel = typeof options.liveLabel === 'string' && options.liveLabel.trim() ? options.liveLabel.trim() : 'LIVE';
    const rawLiveTolerance = options.liveEdgeTolerance === undefined || options.liveEdgeTolerance === null
      ? NaN : Number(options.liveEdgeTolerance);
    const liveEdgeTolerance = Number.isFinite(rawLiveTolerance) && rawLiveTolerance >= 0
      ? rawLiveTolerance : DEFAULT_LIVE_TOLERANCE;
    let liveState = {
      active: false,
      liveEdge: 0,
      seekableStart: 0,
      seekableEnd: 0,
      behindLive: 0,
      atLiveEdge: false,
      hasDvr: false
    };
    let lastLiveSignature = null;

    const root = element('div', 'ae-card ae-video-player');
    root.setAttribute('role', 'group');
    root.dataset.aeControls = 'visible';
    if (options.surface === 'none') {
      root.classList.add('ae-video-player-surface-none');
      root.setAttribute('data-ae-container', 'off');
    }

    const stage = element('div', 'ae-video-player-stage');
    stage.setAttribute('data-ae-slot', 'stage');
    const video = document.createElement('video');
    video.className = 'ae-video-player-video';
    video.setAttribute('data-ae-slot', 'video');
    video.playsInline = true;
    video.setAttribute('playsinline', '');
    video.preload = 'metadata';
    video.controls = false;
    video.tabIndex = 0;
    if (poster) video.poster = poster;

    const top = element('div', 'ae-video-player-top');
    top.setAttribute('data-ae-slot', 'top');
    const liveBtn = element('button', 'ae-btn ae-btn-ghost ae-video-player-live');
    liveBtn.type = 'button';
    liveBtn.setAttribute('data-ae-slot', 'live');
    liveBtn.setAttribute('data-ae-live-state', 'off');
    liveBtn.hidden = true;
    const liveDot = element('span', 'ae-video-player-live-dot');
    liveDot.setAttribute('aria-hidden', 'true');
    const liveText = element('span', 'ae-video-player-live-label', liveLabel);
    liveBtn.append(liveDot, liveText);
    const titleNode = element('span', 'ae-video-player-title');
    titleNode.dir = 'auto';
    top.append(liveBtn, titleNode);

    const center = element('button', 'ae-btn ae-btn-primary ae-video-player-center');
    center.type = 'button';
    center.setAttribute('data-ae-slot', 'center-play');
    center.append(icon('play'));

    const waiting = element('div', 'ae-video-player-waiting');
    waiting.setAttribute('data-ae-slot', 'waiting');
    waiting.setAttribute('role', 'status');
    waiting.setAttribute('aria-live', 'polite');
    waiting.hidden = true;
    const spinner = element('span', 'ae-spinner ae-spinner-lg');
    spinner.setAttribute('aria-hidden', 'true');
    waiting.append(spinner, element('span', 'ae-sr-only', '正在加载视频'));

    const errorBox = element('div', 'ae-video-player-error');
    errorBox.setAttribute('data-ae-slot', 'error');
    errorBox.setAttribute('role', 'alert');
    errorBox.hidden = true;
    const errorIcon = element('span', 'ae-video-player-error-icon');
    errorIcon.setAttribute('aria-hidden', 'true');
    errorIcon.append(icon('warning'));
    const errorText = element('p', 'ae-video-player-error-text');
    const retryBtn = element('button', 'ae-btn ae-btn-primary ae-video-player-retry');
    retryBtn.type = 'button';
    retryBtn.setAttribute('data-ae-slot', 'retry');
    retryBtn.append(icon('retry'), element('span', '', '重试'));
    errorBox.append(errorIcon, errorText, retryBtn);

    const captionsView = element('div', 'ae-video-player-captions');
    captionsView.setAttribute('data-ae-slot', 'captions-view');
    captionsView.hidden = true;

    const controls = element('div', 'ae-video-player-controls');
    controls.setAttribute('data-ae-slot', 'controls');

    const danmakuForm = element('form', 'ae-video-player-danmaku');
    danmakuForm.setAttribute('data-ae-slot', 'danmaku');
    danmakuForm.noValidate = true;
    const danmakuInput = element('input', 'ae-input ae-video-player-danmaku-input');
    danmakuInput.type = 'text';
    danmakuInput.autocomplete = 'off';
    danmakuInput.setAttribute('data-ae-slot', 'danmaku-input');
    danmakuInput.placeholder = danmakuPlaceholder;
    danmakuInput.setAttribute('aria-label', danmakuPlaceholder);
    const danmakuSend = element('button', 'ae-btn ae-btn-primary ae-btn-sm ae-video-player-danmaku-send', '发送');
    danmakuSend.type = 'submit';
    danmakuSend.setAttribute('data-ae-slot', 'danmaku-send');
    danmakuForm.append(danmakuInput, danmakuSend);

    const timeline = element('div', 'ae-video-player-timeline');
    timeline.setAttribute('data-ae-slot', 'progress');
    timeline.dir = 'ltr';
    const elapsed = element('span', 'ae-video-player-time ae-video-player-elapsed', '00:00');
    elapsed.setAttribute('data-ae-slot', 'elapsed');
    const seekRange = range('播放进度', 1, 'any');
    seekRange.classList.add('ae-video-player-seek');
    seekRange.setAttribute('data-ae-slot', 'seek');
    seekRange.disabled = true;
    seekRange.value = '0';
    const total = element('span', 'ae-video-player-time ae-video-player-total', '--:--');
    total.setAttribute('data-ae-slot', 'total');
    timeline.append(elapsed, seekRange, total);

    const buttons = element('div', 'ae-video-player-buttons');
    const leftGroup = element('div', 'ae-video-player-group');
    const rightGroup = element('div', 'ae-video-player-group ae-video-player-group-end');

    const toggleBtn = iconButton('play', '播放', 'ae-video-player-toggle');
    toggleBtn.setAttribute('data-ae-slot', 'toggle');

    const volumeGroup = element('div', 'ae-video-player-volume');
    volumeGroup.setAttribute('data-ae-slot', 'volume-group');
    volumeGroup.dir = 'ltr';
    const muteBtn = iconButton('volume', '静音', 'ae-video-player-mute');
    muteBtn.setAttribute('data-ae-slot', 'mute');
    muteBtn.setAttribute('aria-pressed', 'false');
    const volumeRange = range('音量', 100, 1);
    volumeRange.classList.add('ae-video-player-volume-range');
    volumeRange.setAttribute('data-ae-slot', 'volume');
    volumeRange.value = String(Math.round((initialVolume === null ? 1 : initialVolume) * 100));
    const percent = element('span', 'ae-video-player-percent');
    percent.setAttribute('data-ae-slot', 'volume-value');
    volumeGroup.append(muteBtn, volumeRange, percent);

    const captionsBtn = iconButton('captions', '字幕', 'ae-video-player-captions-toggle');
    captionsBtn.setAttribute('data-ae-slot', 'captions');
    captionsBtn.setAttribute('aria-pressed', 'false');
    captionsBtn.hidden = tracks.length === 0;

    const rateGroup = element('div', 'ae-video-player-rate');
    rateGroup.setAttribute('data-ae-slot', 'rate');
    const rateBtn = element('button', 'ae-btn ae-btn-ghost ae-video-player-rate-toggle');
    rateBtn.type = 'button';
    rateBtn.setAttribute('data-ae-slot', 'rate-toggle');
    rateBtn.setAttribute('aria-haspopup', 'menu');
    rateBtn.setAttribute('aria-expanded', 'false');
    const rateValue = element('span', 'ae-video-player-rate-value', formatRate(1));
    rateBtn.append(rateValue, icon('chevron'));
    const menu = element('div', 'ae-menu ae-video-player-menu');
    menu.id = 'ae-video-player-rate-' + (++serial);
    menu.setAttribute('data-ae-slot', 'rate-menu');
    menu.setAttribute('role', 'menu');
    menu.setAttribute('aria-label', '播放速度');
    menu.hidden = true;
    rateBtn.setAttribute('aria-controls', menu.id);
    const rateItems = [];
    rates.forEach(value => {
      const item = element('button', '', formatRate(value));
      item.type = 'button';
      item.setAttribute('role', 'menuitemradio');
      item.setAttribute('aria-checked', String(value === 1));
      item.setAttribute('aria-label', '播放速度 ' + formatRate(value));
      item.dataset.rate = String(value);
      rateItems.push(item);
      menu.append(item);
    });
    rateGroup.append(rateBtn, menu);

    const pipBtn = iconButton('pip', '画中画', 'ae-video-player-pip');
    pipBtn.setAttribute('data-ae-slot', 'pip');
    pipBtn.setAttribute('aria-pressed', 'false');
    const pipSupported = Boolean(document.pictureInPictureEnabled && typeof video.requestPictureInPicture === 'function');
    pipBtn.hidden = !pipSupported;

    const fullscreenBtn = iconButton('fullscreen', '全屏', 'ae-video-player-fullscreen');
    fullscreenBtn.setAttribute('data-ae-slot', 'fullscreen');
    fullscreenBtn.setAttribute('aria-pressed', 'false');
    const fullscreenSupported = typeof stage.requestFullscreen === 'function' || typeof stage.webkitRequestFullscreen === 'function';
    fullscreenBtn.hidden = !fullscreenSupported;

    const moreGroup = element('div', 'ae-video-player-more-wrap');
    moreGroup.setAttribute('data-ae-slot', 'more-group');
    moreGroup.hidden = true;
    const moreBtn = iconButton('more', '更多', 'ae-video-player-more');
    moreBtn.setAttribute('data-ae-slot', 'more');
    moreBtn.setAttribute('aria-haspopup', 'menu');
    moreBtn.setAttribute('aria-expanded', 'false');
    const moreMenu = element('div', 'ae-menu ae-video-player-menu ae-video-player-more-menu');
    moreMenu.id = 'ae-video-player-more-' + (++serial);
    moreMenu.setAttribute('data-ae-slot', 'more-menu');
    moreMenu.setAttribute('role', 'menu');
    moreMenu.setAttribute('aria-label', '更多控件');
    moreMenu.hidden = true;
    moreBtn.setAttribute('aria-controls', moreMenu.id);
    const moreRates = element('div', 'ae-video-player-more-rates');
    moreRates.setAttribute('role', 'group');
    moreRates.setAttribute('aria-label', '播放速度');
    moreRates.append(element('span', 'ae-video-player-more-label', '倍速'));
    const moreRateButtons = rates.map(value => {
      const item = element('button', 'ae-btn ae-btn-ghost ae-btn-sm ae-video-player-more-rate', formatRate(value));
      item.type = 'button';
      item.setAttribute('role', 'menuitemradio');
      item.setAttribute('aria-checked', String(value === 1));
      item.setAttribute('aria-label', '播放速度 ' + formatRate(value));
      item.dataset.rate = String(value);
      moreRates.append(item);
      return item;
    });
    const moreCaptions = element('button', 'ae-video-player-more-item', '字幕：关');
    moreCaptions.type = 'button';
    moreCaptions.setAttribute('role', 'menuitemcheckbox');
    moreCaptions.setAttribute('aria-checked', 'false');
    moreCaptions.setAttribute('data-ae-slot', 'more-captions');
    const morePip = element('button', 'ae-video-player-more-item', '画中画');
    morePip.type = 'button';
    morePip.setAttribute('role', 'menuitemcheckbox');
    morePip.setAttribute('aria-checked', 'false');
    morePip.setAttribute('data-ae-slot', 'more-pip');
    const moreLive = element('button', 'ae-video-player-more-item', liveLabel);
    moreLive.type = 'button';
    moreLive.setAttribute('role', 'menuitem');
    moreLive.setAttribute('data-ae-slot', 'more-live');
    moreLive.hidden = true;
    moreMenu.append(moreRates, moreCaptions, morePip, moreLive);
    moreGroup.append(moreBtn, moreMenu);

    leftGroup.append(toggleBtn, volumeGroup);
    rightGroup.append(captionsBtn, rateGroup, pipBtn, fullscreenBtn, moreGroup);
    buttons.append(leftGroup, rightGroup);
    controls.append(timeline, buttons);

    const status = element('div', 'ae-sr-only ae-video-player-status');
    status.setAttribute('role', 'status');
    status.setAttribute('aria-live', 'polite');

    stage.append(video, top, center, waiting, errorBox, captionsView, controls);
    root.append(stage, status);

    video.loop = Boolean(options.loop);
    video.volume = initialVolume === null ? 1 : initialVolume;
    video.muted = initialMuted;

    function isPlaying() {
      return !video.paused && !video.ended && !video.error && !error;
    }

    function isWaiting() {
      return isPlaying() && video.readyState < 3;
    }

    function bufferedSegments() {
      const duration = video.duration;
      const segments = [];
      if (Number.isFinite(duration) && duration > 0) {
        for (let i = 0; i < video.buffered.length; i++) {
          const start = video.buffered.start(i);
          const end = video.buffered.end(i);
          if (end > start) segments.push(Object.freeze({ start, end }));
        }
      }
      return Object.freeze(segments);
    }

    function resolveSrc(src) {
      try {
        return new URL(src, document.baseURI).href;
      } catch {
        return src;
      }
    }

    function readSeekable() {
      const list = video.seekable;
      let start = 0;
      let end = 0;
      let found = false;
      if (list && list.length) {
        for (let i = 0; i < list.length; i++) {
          const from = list.start(i);
          const to = list.end(i);
          if (!Number.isFinite(from) || !Number.isFinite(to) || to <= from) continue;
          if (!found || from < start) start = from;
          if (!found || to > end) end = to;
          found = true;
        }
      }
      return found ? { start, end } : { start: 0, end: 0 };
    }

    function detectedLive() {
      if (video.srcObject) return true;
      if (video.readyState < 1) return false;
      return !Number.isFinite(video.duration);
    }

    function liveMetrics() {
      const active = liveMode === true ? true : liveMode === false ? false : detectedLive();
      const seekable = readSeekable();
      const duration = video.duration;
      const hasDvr = active && seekable.end > seekable.start && seekable.end > 0;
      let edge = 0;
      if (active) {
        if (hasDvr) edge = seekable.end;
        else if (Number.isFinite(duration) && duration > 0) edge = duration;
      }
      const current = Number.isFinite(video.currentTime) ? Math.max(0, video.currentTime) : 0;
      let behind = 0;
      let atEdge = false;
      if (active) {
        if (edge > 0) {
          behind = Math.max(0, edge - current);
          atEdge = behind <= liveEdgeTolerance;
        } else {
          atEdge = true;
        }
      }
      return {
        active,
        liveEdge: edge,
        seekableStart: seekable.start,
        seekableEnd: seekable.end,
        behindLive: behind,
        atLiveEdge: atEdge,
        hasDvr
      };
    }

    function syncLive() {
      const next = liveMetrics();
      liveState = next;
      root.classList.toggle('is-live', next.active);
      root.classList.toggle('is-live-behind', next.active && !next.atLiveEdge);
      root.classList.toggle('is-live-dvr', next.active && next.hasDvr);
      root.classList.toggle('is-live-no-dvr', next.active && !next.hasDvr);
      root.dataset.aeLive = next.active ? (next.hasDvr ? 'dvr' : 'live') : 'off';
      liveBtn.hidden = !next.active;
      if (next.active) {
        const behind = !next.atLiveEdge;
        const seconds = Math.max(1, Math.round(next.behindLive));
        liveText.textContent = behind ? '回到直播 · ' + seconds + 's' : liveLabel;
        liveBtn.dataset.aeLiveState = behind ? 'behind' : 'live';
        const label = behind
          ? '已落后直播 ' + seconds + ' 秒，点击回到直播'
          : liveLabel + '，点击回到直播边缘';
        liveBtn.setAttribute('aria-label', label);
        liveBtn.title = label;
      } else {
        liveText.textContent = liveLabel;
        liveBtn.dataset.aeLiveState = 'off';
        liveBtn.setAttribute('aria-label', liveLabel);
        liveBtn.title = liveLabel;
      }
      top.hidden = !title && !next.active;
      if (next.active && rateMenuOpen()) closeMenu(false);
      updateRate();
      const signature = [
        next.active ? 1 : 0,
        next.atLiveEdge ? 1 : 0,
        next.hasDvr ? 1 : 0,
        next.active ? Math.round(next.behindLive) : 0,
        next.liveEdge
      ].join('|');
      if (lastLiveSignature !== null && signature !== lastLiveSignature) emit('onLiveStateChange');
      lastLiveSignature = signature;
    }

    function getSnapshot() {
      const currentSrc = video.currentSrc || '';
      const currentSource = sources.find(item => item.src === currentSrc || resolveSrc(item.src) === currentSrc)?.src
        || sources[0]?.src || currentSrc || '';
      const live = liveMetrics();
      return Object.freeze({
        title,
        src: currentSource,
        sources,
        poster,
        tracks,
        playing: isPlaying(),
        paused: video.paused,
        ended: video.ended,
        waiting: isWaiting(),
        ready,
        currentTime: Number.isFinite(video.currentTime) ? video.currentTime : 0,
        duration: Number.isFinite(video.duration) ? video.duration : 0,
        buffered: bufferedSegments(),
        volume: video.volume,
        muted: video.muted,
        playbackRate: video.playbackRate || 1,
        playbackRates: rates,
        captions: captionsOn,
        fullscreen,
        pictureInPicture,
        error,
        errorCode,
        isLive: live.active,
        liveEdge: live.liveEdge,
        seekableStart: live.seekableStart,
        seekableEnd: live.seekableEnd,
        behindLive: live.behindLive,
        atLiveEdge: live.atLiveEdge,
        video,
        root
      });
    }

    let controller;
    function notify() {
      if (destroyed) return;
      const snapshot = getSnapshot();
      listeners.forEach(fn => fn(controller, snapshot));
    }

    function emit(name) {
      const handler = options[name];
      if (typeof handler === 'function') handler(getSnapshot());
    }

    function rateMenuOpen() {
      return !menu.hidden;
    }

    function moreMenuOpen() {
      return !moreMenu.hidden;
    }

    function menuOpen() {
      return rateMenuOpen() || moreMenuOpen();
    }

    function isTouchPointer(event) {
      return Boolean(event && event.pointerType === 'touch');
    }

    function touchInteraction(event) {
      const type = event && event.pointerType;
      if (type === 'touch') return true;
      if (type === 'mouse' || type === 'pen') return false;
      return pointerMode === 'touch';
    }

    function canAutoHide() {
      if (destroyed || autoHideMs <= 0) return false;
      if (pointerMode === 'touch' || hoverControls) return false;
      if (!isPlaying() || isWaiting() || menuOpen()) return false;
      if (danmakuEnabled && document.activeElement === danmakuInput) return false;
      const active = document.activeElement;
      if (active && active !== video && active !== stage && root.contains(active)) {
        try {
          if (active.matches(':focus-visible')) return false;
        } catch {}
      }
      return true;
    }

    function clearHideTimer() {
      if (hideTimer) {
        window.clearTimeout(hideTimer);
        hideTimer = 0;
      }
    }

    function setIdle(value) {
      if (idle === value) return;
      idle = value;
      root.classList.toggle('is-idle', idle);
      root.dataset.aeControls = idle ? 'hidden' : 'visible';
    }

    function scheduleHide() {
      clearHideTimer();
      if (!canAutoHide()) return;
      hideTimer = window.setTimeout(() => {
        hideTimer = 0;
        if (canAutoHide()) setIdle(true);
      }, autoHideMs);
    }

    function showControls() {
      if (destroyed) return;
      if (idle) setIdle(false);
      scheduleHide();
    }

    function toggleControls() {
      if (destroyed) return;
      clearHideTimer();
      setIdle(!idle);
    }

    function focusMenuItem(panel, item) {
      if (!item) return;
      item.focus({ preventScroll: true });
      const viewport = panel.getBoundingClientRect();
      const box = item.getBoundingClientRect();
      const top = viewport.top + panel.clientTop;
      const bottom = top + panel.clientHeight;
      if (box.top < top) panel.scrollTop -= Math.ceil(top - box.top);
      else if (box.bottom > bottom) panel.scrollTop += Math.ceil(box.bottom - bottom);
    }

    function openMenu() {
      if (destroyed || rateMenuOpen()) return;
      if (moreMenuOpen()) closeMoreMenu(false);
      clearHideTimer();
      setIdle(false);
      menu.hidden = false;
      menu.classList.add('is-open');
      root.classList.add('is-menu-open');
      rateBtn.setAttribute('aria-expanded', 'true');
      const active = rateItems.find(item => item.getAttribute('aria-checked') === 'true') || rateItems[0];
      focusMenuItem(menu, active);
    }

    function closeMenu(returnFocus) {
      if (!rateMenuOpen()) return;
      menu.hidden = true;
      menu.classList.remove('is-open');
      root.classList.remove('is-menu-open');
      rateBtn.setAttribute('aria-expanded', 'false');
      if (returnFocus && !destroyed) rateBtn.focus({ preventScroll: true });
      scheduleHide();
    }

    function toggleMenu() {
      if (rateMenuOpen()) closeMenu(true);
      else openMenu();
    }

    function updateMoreMenu() {
      const live = liveState.active;
      moreCaptions.hidden = tracks.length === 0;
      moreCaptions.setAttribute('aria-checked', String(captionsOn && tracks.length > 0));
      moreCaptions.textContent = '字幕：' + (captionsOn && tracks.length > 0 ? '开' : '关');
      morePip.hidden = !pipSupported;
      morePip.setAttribute('aria-checked', String(pictureInPicture));
      morePip.textContent = pictureInPicture ? '退出画中画' : '画中画';
      moreLive.hidden = !live;
      moreLive.textContent = live ? liveText.textContent : liveLabel;
      const liveLabelText = live ? liveBtn.getAttribute('aria-label') || liveLabel : liveLabel;
      moreLive.setAttribute('aria-label', liveLabelText);
      moreRateButtons.forEach(item => {
        item.disabled = live;
        item.setAttribute('aria-checked', String(Number(item.dataset.rate) === Number(video.playbackRate || rate || 1)));
      });
    }

    function openMoreMenu() {
      if (destroyed || moreMenuOpen() || !overflowCollapsed) return;
      if (rateMenuOpen()) closeMenu(false);
      clearHideTimer();
      setIdle(false);
      updateMoreMenu();
      moreMenu.hidden = false;
      moreMenu.classList.add('is-open');
      root.classList.add('is-more-menu-open');
      moreBtn.setAttribute('aria-expanded', 'true');
      const first = moreMenu.querySelector('button:not([hidden]):not(:disabled), input:not(:disabled)');
      focusMenuItem(moreMenu, first);
    }

    function closeMoreMenu(returnFocus) {
      if (!moreMenuOpen()) return;
      moreMenu.hidden = true;
      moreMenu.classList.remove('is-open');
      root.classList.remove('is-more-menu-open');
      moreBtn.setAttribute('aria-expanded', 'false');
      if (returnFocus && !destroyed) moreBtn.focus({ preventScroll: true });
      scheduleHide();
    }

    function toggleMoreMenu() {
      if (moreMenuOpen()) closeMoreMenu(true);
      else openMoreMenu();
    }

    function syncDanmakuInput() {
      const inline = danmakuEnabled && !overflowCollapsed;
      root.classList.toggle('has-danmaku-input', inline);
      if (!danmakuEnabled) {
        if (danmakuForm.parentNode) danmakuForm.remove();
        return;
      }
      danmakuForm.hidden = false;
      const parent = overflowCollapsed ? moreMenu : controls;
      if (danmakuForm.parentNode !== parent) {
        if (parent === controls) controls.insertBefore(danmakuForm, buttons);
        else moreMenu.append(danmakuForm);
      }
    }

    function sendDanmaku() {
      if (destroyed || !danmakuEnabled) return false;
      const text = String(danmakuInput.value || '').trim();
      if (!text) return false;
      danmakuInput.value = '';
      try {
        root.dispatchEvent(new CustomEvent('aether:video:danmaku', {
          bubbles: true,
          detail: Object.freeze({ text, player: controller, video, root })
        }));
      } catch {}
      if (typeof options.onDanmaku === 'function') options.onDanmaku(text, controller);
      showControls();
      if (pointerMode !== 'touch') {
        try { danmakuInput.blur(); } catch {}
      }
      scheduleHide();
      return true;
    }

    function setDanmakuInputEnabled(value) {
      if (destroyed) return false;
      const next = Boolean(value);
      if (danmakuEnabled === next) {
        syncDanmakuInput();
        return danmakuEnabled;
      }
      danmakuEnabled = next;
      syncDanmakuInput();
      if (danmakuEnabled) {
        showControls();
      } else {
        if (document.activeElement === danmakuInput) {
          try { danmakuInput.blur(); } catch {}
        }
        scheduleHide();
      }
      notify();
      return danmakuEnabled;
    }

    function isDanmakuInputEnabled() {
      return danmakuEnabled;
    }

    function setOverflowCollapsed(value) {
      const next = Boolean(value);
      if (overflowCollapsed === next) {
        moreGroup.hidden = !overflowCollapsed;
        return;
      }
      overflowCollapsed = next;
      root.classList.toggle('is-overflow-collapsed', overflowCollapsed);
      root.dataset.aeOverflow = overflowCollapsed ? 'collapsed' : 'expanded';
      if (!overflowCollapsed) {
        overflowSettlingUntil = Date.now() + 320;
        window.setTimeout(() => { if (!destroyed) scheduleOverflowUpdate(); }, 340);
      }
      if (overflowCollapsed && rateMenuOpen()) closeMenu(false);
      if (!overflowCollapsed && moreMenuOpen()) closeMoreMenu(false);
      moreGroup.hidden = !overflowCollapsed;
      syncDanmakuInput();
      updateMoreMenu();
    }

    function updateOverflow() {
      if (destroyed) return;
      if (overflowMode === 'off') {
        if (overflowCollapsed) setOverflowCollapsed(false);
        else moreGroup.hidden = true;
        return;
      }
      const now = Date.now();
      if (!overflowCollapsed && now >= overflowSettlingUntil) {
        overflowSecondaryWidths.captions = captionsBtn.offsetWidth;
        overflowSecondaryWidths.rate = rateBtn.offsetWidth;
        overflowSecondaryWidths.pip = pipBtn.offsetWidth;
      }
      const gapStyle = window.getComputedStyle(buttons);
      const gap = parseFloat(gapStyle.columnGap || gapStyle.gap) || 6;
      const leftGap = parseFloat(window.getComputedStyle(leftGroup).columnGap || window.getComputedStyle(leftGroup).gap) || 2;
      const rightGap = parseFloat(window.getComputedStyle(rightGroup).columnGap || window.getComputedStyle(rightGroup).gap) || 2;
      const toggleW = toggleBtn.offsetWidth || 0;
      const volumeW = volumeGroup.offsetWidth || 0;
      const fullscreenW = fullscreenBtn.offsetWidth || 0;
      const leftW = toggleW + volumeW + leftGap;
      const secondaryWidths = [];
      if (!captionsBtn.hidden) secondaryWidths.push(overflowSecondaryWidths.captions || captionsBtn.offsetWidth);
      if (!pipBtn.hidden) secondaryWidths.push(overflowSecondaryWidths.pip || pipBtn.offsetWidth);
      secondaryWidths.push(overflowSecondaryWidths.rate || rateGroup.offsetWidth);
      const rightExpandedCount = secondaryWidths.filter(w => w > 0).length + 1;
      const rightExpandedW = secondaryWidths.reduce((sum, w) => sum + w, 0)
        + fullscreenW + rightGap * Math.max(0, rightExpandedCount - 1);
      const expandedNeed = leftW + gap + rightExpandedW;
      const available = buttons.clientWidth;
      if (overflowMode === 'always') {
        if (!overflowCollapsed) setOverflowCollapsed(true);
        return;
      }
      const threshold = Math.max(expandedNeed, minExpandedWidth);
      if (overflowCollapsed) {
        if (available >= threshold + 12) setOverflowCollapsed(false);
      } else if (available < threshold) {
        setOverflowCollapsed(true);
      }
    }

    function scheduleOverflowUpdate() {
      if (destroyed || overflowRaf) return;
      overflowRaf = window.requestAnimationFrame(() => {
        overflowRaf = 0;
        if (!destroyed) updateOverflow();
      });
    }

    function updateTitle() {
      root.setAttribute('aria-label', title ? title + ' · 视频播放器' : '视频播放器');
      video.setAttribute('aria-label', title ? title + ' 视频' : '视频画面');
      titleNode.textContent = title;
      top.hidden = !title && !liveState.active;
    }

    function updateToggle() {
      const playing = isPlaying();
      const ended = video.ended && !error;
      const label = playing ? '暂停' : ended ? '重新播放' : '播放';
      setIcon(toggleBtn, playing ? 'pause' : 'play');
      toggleBtn.setAttribute('aria-label', label);
      toggleBtn.title = label;
      setIcon(center, ended ? 'replay' : 'play');
      center.setAttribute('aria-label', label);
      center.title = label;
    }

    function updateVolume() {
      const silent = video.muted || video.volume === 0;
      setIcon(muteBtn, silent ? 'muted' : 'volume');
      muteBtn.setAttribute('aria-pressed', String(silent));
      muteBtn.title = silent ? '取消静音' : '静音';
      const value = Math.round(video.volume * 100);
      fill(volumeRange, value);
      percent.textContent = value + '%';
      volumeRange.setAttribute('aria-valuetext', percent.textContent + (silent ? '，已静音' : ''));
      volumeGroup.classList.toggle('is-muted', silent);
      root.classList.toggle('is-muted', silent);
    }

    function updateBuffer() {
      syncLive();
      const stops = [];
      if (liveState.active) {
        if (liveState.hasDvr) {
          const startBound = liveState.seekableStart;
          const endBound = liveState.seekableEnd;
          const span = endBound - startBound;
          if (span > 0) {
            for (let i = 0; i < video.buffered.length; i++) {
              const from = Math.max(startBound, video.buffered.start(i));
              const to = Math.min(endBound, video.buffered.end(i));
              if (to <= from) continue;
              const start = 100 * (from - startBound) / span;
              const end = 100 * (to - startBound) / span;
              stops.push('transparent ' + start + '%, var(--ae-buffer-ink, var(--ae-line)) ' + start + '% ' + end + '%, transparent ' + end + '%');
            }
          }
        }
      } else {
        const duration = video.duration;
        if (Number.isFinite(duration) && duration > 0) {
          for (let i = 0; i < video.buffered.length; i++) {
            const start = 100 * video.buffered.start(i) / duration;
            const end = 100 * video.buffered.end(i) / duration;
            if (end <= start) continue;
            stops.push('transparent ' + start + '%, var(--ae-buffer-ink, var(--ae-line)) ' + start + '% ' + end + '%, transparent ' + end + '%');
          }
        }
      }
      seekRange.style.setProperty('--buffered', stops.length ? 'linear-gradient(to right, ' + stops.join(',') + ')' : 'none');
    }

    function updateTime() {
      syncLive();
      const duration = video.duration;
      const known = Number.isFinite(duration) && duration > 0;
      if (liveState.active) {
        if (liveState.hasDvr) {
          const startBound = liveState.seekableStart;
          const endBound = liveState.seekableEnd;
          seekRange.disabled = !!error;
          seekRange.min = String(startBound);
          seekRange.max = String(endBound);
          if (seekRange.disabled) preview = false;
          const raw = preview ? (Number(seekRange.valueAsNumber) || 0) : (video.currentTime || 0);
          const position = Math.min(endBound, Math.max(startBound, Number.isFinite(raw) ? raw : startBound));
          fill(seekRange, position);
          elapsed.textContent = clock(position);
          total.textContent = liveLabel;
          const behindSeconds = liveState.atLiveEdge ? 0 : Math.max(1, Math.ceil(liveState.behindLive));
          seekRange.setAttribute('aria-valuetext', clock(position) + ' / ' + liveLabel
            + (behindSeconds > 0 ? '，落后直播 ' + behindSeconds + ' 秒' : '，直播中'));
        } else {
          seekRange.disabled = true;
          preview = false;
          seekRange.min = '0';
          seekRange.max = '1';
          seekRange.value = '0';
          seekRange.style.removeProperty('--played');
          const position = Number.isFinite(video.currentTime) ? Math.max(0, video.currentTime) : 0;
          elapsed.textContent = clock(position);
          total.textContent = liveLabel;
          seekRange.setAttribute('aria-valuetext', clock(position) + ' / ' + liveLabel + '，直播进度不可拖动');
        }
        return;
      }
      seekRange.min = 0;
      seekRange.disabled = !known || !!error;
      if (seekRange.disabled) preview = false;
      seekRange.max = known ? duration : 1;
      const position = preview ? (Number(seekRange.valueAsNumber) || 0) : (video.currentTime || 0);
      fill(seekRange, known ? Math.min(position, duration) : 0);
      elapsed.textContent = clock(position);
      total.textContent = known ? clock(duration) : '--:--';
      seekRange.setAttribute('aria-valuetext', elapsed.textContent + (known ? ' / ' + total.textContent : '，时长未知'));
    }

    function updateRate() {
      const current = video.playbackRate || rate || 1;
      const label = formatRate(current);
      const live = liveState.active;
      rateValue.textContent = label;
      rateBtn.disabled = live;
      rateBtn.setAttribute('aria-label', live ? '播放速度（直播中不可用）' : '播放速度 ' + label);
      rateBtn.title = live ? '直播中不可调整播放速度' : '播放速度';
      rateItems.forEach(item => {
        item.setAttribute('aria-checked', String(Number(item.dataset.rate) === Number(current)));
      });
      updateMoreMenu();
    }

    function updateCaptionsButton() {
      captionsBtn.hidden = tracks.length === 0;
      captionsBtn.setAttribute('aria-pressed', String(captionsOn && tracks.length > 0));
      captionsBtn.title = captionsOn ? '隐藏字幕' : '显示字幕';
      captionsBtn.setAttribute('aria-label', '字幕');
      root.classList.toggle('is-captions-on', captionsOn && tracks.length > 0);
      updateMoreMenu();
      scheduleOverflowUpdate();
    }

    function updateCaptionDisplay() {
      let text = '';
      if (captionsOn && tracks.length) {
        const lines = [];
        const list = video.textTracks;
        for (let i = 0; i < list.length; i++) {
          if (i !== activeTrack) continue;
          const active = list[i] && list[i].activeCues;
          if (!active) continue;
          for (let j = 0; j < active.length; j++) {
            const raw = active[j] && typeof active[j].text === 'string' ? active[j].text : '';
            const clean = raw.replace(/<[^>]*>/g, '').trim();
            if (clean) lines.push(clean);
          }
        }
        text = lines.join('\n');
      }
      if (captionsView.textContent !== text) captionsView.textContent = text;
      captionsView.hidden = !text;
      root.classList.toggle('has-captions', !!text);
    }

    function updateFullscreen() {
      setIcon(fullscreenBtn, fullscreen ? 'exitFullscreen' : 'fullscreen');
      fullscreenBtn.setAttribute('aria-pressed', String(fullscreen));
      fullscreenBtn.title = fullscreen ? '退出全屏' : '全屏';
      fullscreenBtn.setAttribute('aria-label', '全屏');
      root.classList.toggle('is-fullscreen', fullscreen);
    }

    function updatePip() {
      pipBtn.setAttribute('aria-pressed', String(pictureInPicture));
      pipBtn.title = pictureInPicture ? '退出画中画' : '画中画';
      pipBtn.setAttribute('aria-label', '画中画');
      root.classList.toggle('is-picture-in-picture', pictureInPicture);
      updateMoreMenu();
    }

    function updateState() {
      const playing = isPlaying();
      const ended = video.ended && !error;
      const waitingNow = isWaiting();
      const hasError = !!error;
      root.classList.toggle('is-playing', playing);
      root.classList.toggle('is-paused', !playing && !ended && !hasError);
      root.classList.toggle('is-ended', ended);
      root.classList.toggle('is-waiting', waitingNow && !hasError);
      root.classList.toggle('is-error', hasError);
      root.dataset.aeState = hasError ? 'error' : ended ? 'ended' : playing ? (waitingNow ? 'waiting' : 'playing') : 'paused';
      waiting.hidden = !(waitingNow && !hasError);
      errorBox.hidden = !hasError;
      if (hasError) {
        errorText.textContent = error;
        errorBox.dataset.aeErrorCode = String(errorCode || 0);
      }
      root.setAttribute('aria-busy', waitingNow && !hasError ? 'true' : 'false');
      updateToggle();
      updateTime();
      updateBuffer();
      updateCaptionDisplay();
      const message = hasError ? error
        : ended ? '播放结束'
          : waitingNow ? '正在加载'
            : playing ? '正在播放' : '已暂停';
      if (status.textContent !== message) status.textContent = message;
    }

    function clearErrorTimer() {
      if (errorTimer) {
        window.clearTimeout(errorTimer);
        errorTimer = 0;
      }
    }

    function clearErrorState() {
      clearErrorTimer();
      error = '';
      errorCode = 0;
      errorBox.hidden = true;
      delete errorBox.dataset.aeErrorCode;
    }

    function errorMessageForCode(code) {
      code = Number(code) || 0;
      if (code === 1) return '播放已中止，请重试。';
      if (code === 2) return '网络中断，视频加载失败，请重试。';
      if (code === 3) return '视频解码失败，文件可能已损坏。';
      if (code === 4) return '无法播放该视频，请检查地址或格式。';
      return '视频加载失败，请重试。';
    }

    function errorMessage(mediaError) {
      return errorMessageForCode(mediaError && mediaError.code);
    }

    function setError(message, code) {
      if (destroyed) return;
      if (error === message && errorCode === (code || 0)) return;
      error = message;
      errorCode = code || 0;
      preview = false;
      clearHideTimer();
      setIdle(false);
      updateState();
      emit('onError');
      notify();
    }

    function handleMediaError() {
      if (destroyed) return;
      const mediaError = video.error;
      if (!mediaError) return;
      clearErrorTimer();
      setError(errorMessage(mediaError), mediaError.code || 0);
    }

    function handleSourceError(event) {
      if (destroyed) return;
      const node = event && event.currentTarget;
      if (!node || !video.contains(node)) return;
      const mediaError = video.error;
      if (mediaError) {
        handleMediaError();
        return;
      }
      if (video.networkState !== 3) return;
      clearErrorTimer();
      errorTimer = window.setTimeout(() => {
        errorTimer = 0;
        if (destroyed) return;
        const finalError = video.error;
        if (finalError) {
          setError(errorMessage(finalError), finalError.code || 0);
        } else if (video.networkState === 3) {
          setError(errorMessageForCode(4), 4);
        }
      }, 0);
    }

    function applySources() {
      clearErrorTimer();
      try { video.srcObject = null; } catch {}
      video.querySelectorAll('source').forEach(node => node.remove());
      if (sources.length > 1 || (sources.length === 1 && sources[0].type)) {
        for (const item of sources) {
          const node = document.createElement('source');
          node.src = item.src;
          if (item.type) node.type = item.type;
          listen(node, 'error', handleSourceError);
          video.append(node);
        }
        video.removeAttribute('src');
      } else if (sources.length === 1) {
        video.setAttribute('src', sources[0].src);
      } else {
        video.removeAttribute('src');
      }
      try { video.load(); } catch {}
    }

    function applyStreamObject(stream) {
      clearErrorTimer();
      clearErrorState();
      ready = false;
      preview = false;
      pendingStart = null;
      clearHideTimer();
      setIdle(false);
      try { video.pause(); } catch {}
      sources = Object.freeze([]);
      video.querySelectorAll('source').forEach(node => node.remove());
      video.removeAttribute('src');
      if (stream) {
        try {
          video.srcObject = stream;
        } catch {
          return false;
        }
      } else {
        try { video.srcObject = null; } catch {}
        try { video.load(); } catch {}
      }
      return true;
    }

    function syncCaptionModes() {
      trackEls.forEach((node, index) => {
        node.default = index === activeTrack;
        const textTrack = node.track || video.textTracks[index];
        if (textTrack) textTrack.mode = index === activeTrack ? 'hidden' : 'disabled';
      });
      updateCaptionDisplay();
    }

    function applyTracks() {
      trackEls = [];
      video.querySelectorAll('track').forEach(node => node.remove());
      for (let i = 0; i < tracks.length; i++) {
        const item = tracks[i];
        const node = document.createElement('track');
        node.kind = item.kind;
        if (item.label) node.label = item.label;
        if (item.srclang) node.srclang = item.srclang;
        node.src = item.src;
        node.default = i === activeTrack;
        video.append(node);
        trackEls.push(node);
      }
      syncCaptionModes();
      trackEls.forEach((node, index) => {
        const textTrack = node.track || video.textTracks[index];
        if (textTrack && typeof textTrack.addEventListener === 'function') {
          listen(textTrack, 'cuechange', updateCaptionDisplay);
        }
      });
    }

    function syncFullscreen() {
      if (destroyed) return;
      const fs = document.fullscreenElement || document.webkitFullscreenElement || null;
      const next = fs === stage;
      if (fullscreen === next) {
        updateFullscreen();
        return;
      }
      fullscreen = next;
      updateFullscreen();
      if (fullscreen) showControls();
      emit('onFullscreenChange');
      notify();
    }

    function syncPip() {
      if (destroyed) return;
      const next = Boolean(document.pictureInPictureElement && document.pictureInPictureElement === video);
      if (pictureInPicture === next) {
        updatePip();
        return;
      }
      pictureInPicture = next;
      updatePip();
      notify();
    }

    function play() {
      if (destroyed) return Promise.resolve(false);
      if (error) {
        clearErrorState();
        ready = false;
        try { video.load(); } catch {}
        updateState();
      }
      showControls();
      let result;
      try {
        result = video.play();
      } catch {
        setError('无法播放，请重试。', video.error && video.error.code || 0);
        return Promise.resolve(false);
      }
      if (!result || typeof result.then !== 'function') return Promise.resolve(true);
      return result.then(() => true).catch(reason => {
        if (destroyed) return false;
        if (reason && (reason.name === 'AbortError' || reason.name === 'NotAllowedError')) {
          showControls();
          return false;
        }
        if (video.error) handleMediaError();
        else setError('无法播放，请重试。', 0);
        return false;
      });
    }

    function pause() {
      if (destroyed) return;
      clearHideTimer();
      setIdle(false);
      try { video.pause(); } catch {}
    }

    function toggle() {
      if (destroyed) return Promise.resolve(false);
      if (video.paused || video.ended || error) return play();
      pause();
      return Promise.resolve(true);
    }

    function seek(seconds) {
      if (destroyed) return null;
      const value = Number(seconds);
      if (!Number.isFinite(value)) return null;
      const live = liveMetrics();
      if (live.active) {
        if (!live.hasDvr) {
          updateTime();
          return null;
        }
        const next = Math.max(live.seekableStart, Math.min(value, live.seekableEnd));
        try { video.currentTime = next; } catch {}
        if (!preview) updateTime();
        updateState();
        showControls();
        return next;
      }
      const duration = video.duration;
      const end = Number.isFinite(duration) && duration > 0 ? duration : Infinity;
      const next = Math.max(0, Math.min(value, end));
      try { video.currentTime = next; } catch {}
      if (!preview) updateTime();
      updateState();
      showControls();
      return next;
    }

    function seekBy(delta) {
      const step = Number(delta);
      if (!Number.isFinite(step)) return null;
      return seek((video.currentTime || 0) + step);
    }

    function jumpToLive() {
      if (destroyed) return Promise.resolve(false);
      const live = liveMetrics();
      syncLive();
      if (!live.active) return Promise.resolve(false);
      preview = false;
      if (live.liveEdge > 0) {
        const duration = video.duration;
        const target = Number.isFinite(duration) && duration > 0
          ? Math.min(live.liveEdge, Math.max(0, duration - 0.05))
          : live.liveEdge;
        try { video.currentTime = target; } catch {}
      }
      updateTime();
      updateBuffer();
      updateState();
      showControls();
      if (video.paused || video.ended || error) {
        return play().then(ok => {
          notify();
          return ok;
        });
      }
      notify();
      return Promise.resolve(true);
    }

    function setLiveMode(mode) {
      if (destroyed) return null;
      liveMode = normalizeLiveMode(mode);
      preview = false;
      updateTime();
      updateBuffer();
      updateState();
      showControls();
      notify();
      return liveMode;
    }

    function setVolume(value) {
      if (destroyed) return null;
      const volume = clampVolume(value);
      if (volume === null) return null;
      video.volume = volume;
      updateVolume();
      return volume;
    }

    function setMuted(value) {
      if (destroyed) return false;
      video.muted = Boolean(value);
      updateVolume();
      return video.muted;
    }

    function toggleMute() {
      if (destroyed) return false;
      if (video.muted || video.volume === 0) {
        if (video.volume === 0) video.volume = 0.5;
        video.muted = false;
      } else {
        video.muted = true;
      }
      updateVolume();
      return video.muted;
    }

    function setPlaybackRate(value) {
      if (destroyed) return null;
      const next = Number(value);
      if (!Number.isFinite(next) || next <= 0) return null;
      rate = next;
      video.playbackRate = next;
      updateRate();
      notify();
      return next;
    }

    function toggleCaptions() {
      if (destroyed || !tracks.length) return false;
      captionsOn = !captionsOn;
      if (captionsOn && activeTrack < 0) activeTrack = 0;
      syncCaptionModes();
      updateCaptionsButton();
      updateCaptionDisplay();
      showControls();
      notify();
      return captionsOn;
    }

    function requestFullscreen() {
      if (destroyed) return Promise.resolve(false);
      const current = document.fullscreenElement || document.webkitFullscreenElement || null;
      if (current === stage) return Promise.resolve(true);
      const request = stage.requestFullscreen || stage.webkitRequestFullscreen;
      if (typeof request !== 'function') return Promise.resolve(false);
      try {
        const result = request.call(stage);
        if (result && typeof result.then === 'function') {
          return result.then(() => {
            syncFullscreen();
            return fullscreen;
          }).catch(() => false);
        }
        syncFullscreen();
        return Promise.resolve(fullscreen);
      } catch {
        return Promise.resolve(false);
      }
    }

    function exitFullscreen() {
      if (destroyed) return Promise.resolve(false);
      const exit = document.exitFullscreen || document.webkitExitFullscreen;
      if (typeof exit !== 'function') return Promise.resolve(false);
      const current = document.fullscreenElement || document.webkitFullscreenElement || null;
      if (!current) {
        syncFullscreen();
        return Promise.resolve(true);
      }
      try {
        const result = exit.call(document);
        if (result && typeof result.then === 'function') {
          return result.then(() => {
            syncFullscreen();
            return true;
          }).catch(() => false);
        }
        syncFullscreen();
        return Promise.resolve(true);
      } catch {
        return Promise.resolve(false);
      }
    }

    function toggleFullscreen() {
      return fullscreen ? exitFullscreen() : requestFullscreen();
    }

    function requestPictureInPicture() {
      if (destroyed || !pipSupported) return Promise.resolve(false);
      if (document.pictureInPictureElement === video) return Promise.resolve(true);
      try {
        const result = video.requestPictureInPicture();
        if (result && typeof result.then === 'function') {
          return result.then(() => {
            syncPip();
            return true;
          }).catch(() => false);
        }
        syncPip();
        return Promise.resolve(true);
      } catch {
        return Promise.resolve(false);
      }
    }

    function setSource(input) {
      if (destroyed) return false;
      let nextSources = null;
      let nextStream;
      const patch = {};
      if (typeof input === 'string') {
        nextSources = normalizeSources(input);
        if (!nextSources.length) return false;
      } else if (input && typeof input === 'object' && !Array.isArray(input)) {
        if (Array.isArray(input.sources) || typeof input.sources === 'string' || typeof input.src === 'string') {
          nextSources = normalizeSources(Array.isArray(input.sources) || typeof input.sources === 'string' ? input.sources : input.src);
          if (!nextSources.length) return false;
        }
        if ('srcObject' in input) {
          nextStream = input.srcObject && typeof input.srcObject === 'object' ? input.srcObject : null;
        }
        if ('poster' in input) patch.poster = typeof input.poster === 'string' ? input.poster : '';
        if ('title' in input) patch.title = typeof input.title === 'string' ? input.title : '';
        if ('tracks' in input) patch.tracks = normalizeTracks(input.tracks);
        if ('startTime' in input) patch.startTime = Number.isFinite(Number(input.startTime)) ? Math.max(0, Number(input.startTime)) : null;
        if (!nextSources && nextStream === undefined && !Object.keys(patch).length) return false;
      } else {
        return false;
      }
      if (nextSources) nextStream = null;

      if (nextSources) {
        sources = nextSources;
        pendingStart = 'startTime' in patch ? patch.startTime : null;
      } else if ('startTime' in patch) {
        pendingStart = patch.startTime;
      }
      if ('poster' in patch) {
        poster = patch.poster;
        if (poster) video.poster = poster;
        else video.removeAttribute('poster');
      }
      if ('title' in patch) {
        title = patch.title;
        updateTitle();
      }
      if ('tracks' in patch) {
        tracks = patch.tracks;
        activeTrack = tracks.findIndex(item => item.default);
        if (activeTrack < 0) activeTrack = 0;
        captionsOn = tracks.length > 0;
        applyTracks();
        updateCaptionsButton();
      }
      if (nextSources) {
        clearErrorState();
        ready = false;
        preview = false;
        clearHideTimer();
        setIdle(false);
        try { video.pause(); } catch {}
        applySources();
      } else if (nextStream !== undefined) {
        if (nextStream) {
          if (!applyStreamObject(nextStream)) return false;
        } else if (video.srcObject) {
          if (!applyStreamObject(null)) return false;
          if (sources.length) applySources();
        }
      } else if (pendingStart !== null && ready) {
        seek(pendingStart);
        pendingStart = null;
      }
      updateState();
      updateVolume();
      updateRate();
      showControls();
      notify();
      return true;
    }

    function setSourceObject(stream) {
      if (destroyed) return false;
      if (stream === undefined || stream === null) {
        if (!video.srcObject) return true;
        if (!applyStreamObject(null)) return false;
        updateState();
        showControls();
        notify();
        return true;
      }
      if (typeof stream !== 'object') return false;
      if (!applyStreamObject(stream)) return false;
      updateState();
      showControls();
      notify();
      return true;
    }

    function retry() {
      if (destroyed) return Promise.resolve(false);
      clearErrorState();
      ready = false;
      preview = false;
      try { video.load(); } catch {}
      updateState();
      notify();
      return play();
    }

    function onKeydown(event) {
      if (destroyed || event.defaultPrevented || event.isComposing) return;
      showControls();
      const key = event.key;
      if (key === 'Escape') {
        if (moreMenuOpen()) {
          event.preventDefault();
          event.stopPropagation();
          closeMoreMenu(true);
        } else if (rateMenuOpen()) {
          event.preventDefault();
          event.stopPropagation();
          closeMenu(true);
        }
        return;
      }
      if (menuOpen()) return;
      const target = event.target;
      const tag = target && target.tagName;
      if (tag === 'INPUT' || tag === 'SELECT' || tag === 'TEXTAREA' || (target && target.isContentEditable)) return;
      const interactive = target && target.closest && target.closest('button, a, [role="button"], [role="menuitem"]');
      const lower = key.length === 1 ? key.toLowerCase() : '';
      if (key === ' ' || key === 'Spacebar' || lower === 'k') {
        if (interactive) return;
        event.preventDefault();
        toggle();
      } else if (key === 'ArrowLeft') {
        event.preventDefault();
        seekBy(-5);
      } else if (key === 'ArrowRight') {
        event.preventDefault();
        seekBy(5);
      } else if (key === 'ArrowUp') {
        event.preventDefault();
        adjustVolume(0.05);
      } else if (key === 'ArrowDown') {
        event.preventDefault();
        adjustVolume(-0.05);
      } else if (lower === 'm') {
        event.preventDefault();
        toggleMute();
      } else if (lower === 'f') {
        event.preventDefault();
        toggleFullscreen();
      } else if (key === 'Home') {
        event.preventDefault();
        const live = liveMetrics();
        if (live.active) {
          if (live.hasDvr) seek(live.seekableStart);
        } else {
          seek(0);
        }
      } else if (key === 'End') {
        const live = liveMetrics();
        if (live.active) {
          event.preventDefault();
          jumpToLive();
        } else if (Number.isFinite(video.duration) && video.duration > 0) {
          event.preventDefault();
          seek(video.duration);
        }
      }
    }

    function adjustVolume(delta) {
      const next = Math.max(0, Math.min(1, (video.volume || 0) + delta));
      setVolume(next);
      if (next > 0) setMuted(false);
      showControls();
    }

    function onMoreMenuKeydown(event) {
      if (!moreMenuOpen()) return;
      if (event.key === 'Escape') {
        event.preventDefault();
        event.stopPropagation();
        closeMoreMenu(true);
        return;
      }
      if (event.key === 'Tab') {
        closeMoreMenu(false);
        return;
      }
      if (event.key === 'ArrowDown' || event.key === 'ArrowUp' || event.key === 'Home' || event.key === 'End') {
        const target = event.target;
        if (target && target.tagName === 'INPUT') return;
        const items = Array.from(moreMenu.querySelectorAll('button:not([hidden]):not(:disabled), input:not(:disabled)'));
        if (!items.length) return;
        event.preventDefault();
        event.stopPropagation();
        const index = items.indexOf(document.activeElement);
        let next = index;
        if (event.key === 'ArrowDown') next = index < 0 ? 0 : (index + 1) % items.length;
        else if (event.key === 'ArrowUp') next = index < 0 ? items.length - 1 : (index - 1 + items.length) % items.length;
        else if (event.key === 'Home') next = 0;
        else next = items.length - 1;
        focusMenuItem(moreMenu, items[next]);
      }
    }

    function onMenuKeydown(event) {
      if (menu.hidden) return;
      const keys = ['ArrowDown', 'ArrowUp', 'Home', 'End'];
      if (keys.includes(event.key)) {
        event.preventDefault();
        event.stopPropagation();
        const items = rateItems;
        const index = items.indexOf(document.activeElement);
        let next = index;
        if (event.key === 'ArrowDown') next = (index + 1 + items.length) % items.length;
        else if (event.key === 'ArrowUp') next = (index - 1 + items.length) % items.length;
        else if (event.key === 'Home') next = 0;
        else if (event.key === 'End') next = items.length - 1;
        focusMenuItem(menu, items[next]);
      } else if (event.key === 'Escape') {
        event.preventDefault();
        event.stopPropagation();
        closeMenu(true);
      } else if (event.key === 'Tab') {
        closeMenu(false);
      }
    }

    listen(seekRange, 'input', () => {
      preview = true;
      updateTime();
    });
    listen(seekRange, 'change', () => {
      const live = liveMetrics();
      if (preview && !seekRange.disabled && (live.hasDvr || Number.isFinite(video.duration))) seek(Number(seekRange.valueAsNumber));
      preview = false;
      updateTime();
    });
    listen(seekRange, 'pointercancel blur', () => {
      preview = false;
      updateTime();
    });

    listen(volumeRange, 'input', () => {
      setVolume(Number(volumeRange.valueAsNumber) / 100);
      setMuted(false);
      updateVolume();
    });
    listen(volumeRange, 'change', updateVolume);

    listen(toggleBtn, 'click', () => { toggle(); showControls(); });
    listen(liveBtn, 'click', event => { event.stopPropagation(); jumpToLive(); showControls(); });
    listen(center, 'click', event => { event.stopPropagation(); if (video.paused || video.ended || error) play(); else toggle(); });
    listen(muteBtn, 'click', () => { toggleMute(); showControls(); });
    listen(captionsBtn, 'click', () => { toggleCaptions(); });
    listen(pipBtn, 'click', () => { requestPictureInPicture().then(() => showControls()); });
    listen(fullscreenBtn, 'click', () => { toggleFullscreen(); showControls(); });
    listen(moreBtn, 'click', event => { event.stopPropagation(); toggleMoreMenu(); });
    listen(moreMenu, 'keydown', onMoreMenuKeydown);
    moreRateButtons.forEach(item => {
      listen(item, 'click', () => {
        setPlaybackRate(Number(item.dataset.rate));
        closeMoreMenu(true);
      });
    });
    listen(moreCaptions, 'click', () => { toggleCaptions(); closeMoreMenu(true); });
    listen(morePip, 'click', () => { requestPictureInPicture().then(() => { showControls(); closeMoreMenu(true); }); });
    listen(moreLive, 'click', event => { event.stopPropagation(); jumpToLive(); closeMoreMenu(true); });
    listen(danmakuForm, 'submit', event => {
      event.preventDefault();
      sendDanmaku();
    });
    listen(danmakuInput, 'keydown', event => {
      if (event.key !== 'Enter' || event.isComposing || event.keyCode === 229) return;
      event.preventDefault();
      sendDanmaku();
    });
    listen(retryBtn, 'click', () => { retry(); });
    listen(rateBtn, 'click', event => { event.stopPropagation(); toggleMenu(); });
    listen(menu, 'keydown', onMenuKeydown);
    rateItems.forEach(item => {
      listen(item, 'click', () => {
        setPlaybackRate(Number(item.dataset.rate));
        closeMenu(true);
      });
    });

    listen(stage, 'click', event => {
      if (event.target.closest('button, input, .ae-video-player-controls, .ae-video-player-error, .ae-menu')) return;
      if (error) return;
      if (Date.now() < menuDismissUntil) return;
      if (touchInteraction(event)) {
        toggleControls();
        return;
      }
      toggle();
    });
    listen(stage, 'dblclick', event => {
      if (event.target.closest('button, input, .ae-video-player-controls, .ae-video-player-error, .ae-menu')) return;
      if (touchInteraction(event)) return;
      event.preventDefault();
      toggleFullscreen();
    });

    listen(root, 'pointermove', event => {
      if (isTouchPointer(event)) return;
      pointerMode = 'mouse';
      showControls();
    });
    listen(root, 'pointerdown', event => {
      if (isTouchPointer(event)) {
        pointerMode = 'touch';
        const target = event.target;
        if (target && target.closest && target.closest('.ae-video-player-controls, .ae-video-player-top, .ae-video-player-center, .ae-video-player-error')) {
          showControls();
        }
        return;
      }
      pointerMode = 'mouse';
      showControls();
    });
    listen(root, 'pointerenter', event => {
      if (isTouchPointer(event)) return;
      pointerMode = 'mouse';
      showControls();
    });
    listen(root, 'pointerleave', event => {
      if (isTouchPointer(event)) return;
      pointerMode = 'mouse';
      hoverControls = false;
      scheduleHide();
    });
    listen(root, 'touchstart', event => {
      pointerMode = 'touch';
      const target = event.target;
      if (target && target.closest && target.closest('.ae-video-player-controls, .ae-video-player-top, .ae-video-player-center, .ae-video-player-error')) {
        showControls();
      }
    }, { passive: true });
    listen(controls, 'pointerenter', event => {
      if (isTouchPointer(event)) return;
      hoverControls = true;
      clearHideTimer();
      setIdle(false);
    });
    listen(controls, 'pointerleave', event => {
      if (isTouchPointer(event)) return;
      hoverControls = false;
      scheduleHide();
    });
    listen(root, 'focusin', () => {
      if (pointerMode === 'touch') {
        const active = document.activeElement;
        try {
          if (active && !active.matches(':focus-visible')) return;
        } catch {}
      }
      showControls();
    });
    listen(root, 'focusout', () => {
      window.setTimeout(() => { if (!destroyed && !root.contains(document.activeElement)) scheduleHide(); }, 0);
    });
    listen(root, 'keydown', onKeydown);
    listen(document, 'pointerdown', event => {
      let closed = false;
      if (rateMenuOpen() && !rateGroup.contains(event.target)) {
        closeMenu(false);
        closed = true;
      }
      if (moreMenuOpen() && !moreGroup.contains(event.target)) {
        closeMoreMenu(false);
        closed = true;
      }
      if (closed) menuDismissUntil = Date.now() + 500;
    }, true);
    listen(document, 'keydown', event => {
      if (event.key !== 'Escape') return;
      if (moreMenuOpen()) {
        event.preventDefault();
        closeMoreMenu(true);
      } else if (rateMenuOpen()) {
        event.preventDefault();
        closeMenu(true);
      }
    });
    listen(document, 'fullscreenchange webkitfullscreenchange', syncFullscreen);
    listen(document, 'pointerup pointercancel', event => {
      if (isTouchPointer(event)) return;
      if (!root.contains(event.target)) return;
      pointerMode = 'mouse';
      showControls();
    });
    if (coarseQuery) {
      const onPointerPreference = event => {
        pointerMode = event.matches ? 'touch' : 'mouse';
        hoverControls = false;
        if (pointerMode === 'touch') clearHideTimer();
        else showControls();
      };
      if (typeof coarseQuery.addEventListener === 'function') listen(coarseQuery, 'change', onPointerPreference);
      else if (typeof coarseQuery.addListener === 'function') {
        coarseQuery.addListener(onPointerPreference);
        signal.addEventListener('abort', () => coarseQuery.removeListener(onPointerPreference));
      }
    }

    listen(video, 'loadedmetadata', () => {
      ready = true;
      if (pendingStart !== null) {
        const start = pendingStart;
        pendingStart = null;
        seek(start);
      }
      updateState();
      emit('onReady');
      notify();
    });
    listen(video, 'durationchange', () => {
      updateTime();
      if (liveState.active) updateBuffer();
    });
    listen(video, 'timeupdate', () => {
      if (!preview) updateTime();
      updateCaptionDisplay();
      emit('onTimeUpdate');
    });
    listen(video, 'progress', () => {
      updateBuffer();
      if (liveState.active) updateTime();
    });
    listen(video, 'play', () => {
      showControls();
      updateState();
      emit('onPlay');
      notify();
    });
    listen(video, 'playing canplay', () => {
      showControls();
      updateState();
      notify();
    });
    listen(video, 'pause', () => {
      clearHideTimer();
      setIdle(false);
      updateState();
      emit('onPause');
      notify();
    });
    listen(video, 'ended', () => {
      clearHideTimer();
      setIdle(false);
      updateState();
      emit('onEnded');
      notify();
    });
    listen(video, 'waiting', () => {
      showControls();
      updateState();
      notify();
    });
    listen(video, 'seeking seeked', () => {
      updateTime();
      if (video.readyState >= 1) updateBuffer();
      updateCaptionDisplay();
    });
    listen(video, 'volumechange', () => {
      updateVolume();
      emit('onVolumeChange');
      notify();
    });
    listen(video, 'ratechange', updateRate);
    listen(video, 'error', handleMediaError);
    listen(video, 'emptied', () => {
      updateTime();
      updateBuffer();
    });
    listen(video, 'enterpictureinpicture leavepictureinpicture', syncPip);

    pointerRange(seekRange);
    pointerRange(volumeRange);

    updateTitle();
    updateVolume();
    updateRate();
    updateCaptionsButton();
    applyTracks();
    syncDanmakuInput();
    root.dataset.aeOverflow = 'expanded';
    // Start narrow players collapsed so the first paint never shows a squeezed rate button.
    const initialWidth = host.clientWidth;
    if (overflowMode === 'always' || (overflowMode === 'auto' && initialWidth > 0 && initialWidth < minExpandedWidth)) {
      setOverflowCollapsed(true);
    }
    host.append(root);
    if (typeof ResizeObserver === 'function') {
      resizeObserver = new ResizeObserver(scheduleOverflowUpdate);
      try {
        [controls, buttons, leftGroup, rightGroup, toggleBtn, volumeGroup, captionsBtn, rateGroup, pipBtn, fullscreenBtn, moreGroup]
          .forEach(node => resizeObserver.observe(node));
      } catch {}
    }
    scheduleOverflowUpdate();
    if (initialStream) {
      sources = Object.freeze([]);
      try { video.srcObject = initialStream; } catch {}
    } else {
      applySources();
    }
    updateState();
    if (options.autoplay) play();

    controller = {
      root,
      video,
      get title() { return title; },
      get sources() { return sources; },
      get tracks() { return tracks; },
      get poster() { return poster; },
      get playing() { return isPlaying(); },
      get waiting() { return isWaiting(); },
      get error() { return error; },
      get volume() { return video.volume; },
      get muted() { return video.muted; },
      get playbackRate() { return video.playbackRate || 1; },
      get fullscreen() { return fullscreen; },
      get pictureInPicture() { return pictureInPicture; },
      get captions() { return captionsOn; },
      get liveMode() { return liveMode; },
      get isLive() { return liveMetrics().active; },
      getSnapshot,
      subscribe(fn) {
        if (!destroyed && typeof fn === 'function') listeners.add(fn);
        return () => listeners.delete(fn);
      },
      play,
      pause,
      toggle,
      seek,
      seekBy,
      setVolume,
      setMuted,
      toggleMute,
      setPlaybackRate,
      toggleCaptions,
      setDanmakuInputEnabled,
      isDanmakuInputEnabled,
      requestFullscreen,
      exitFullscreen,
      toggleFullscreen,
      requestPictureInPicture,
      setSource,
      setSourceObject,
      setLiveMode,
      jumpToLive,
      retry,
      destroy() {
        if (destroyed) return;
        destroyed = true;
        clearHideTimer();
        clearErrorTimer();
        if (overflowRaf) {
          window.cancelAnimationFrame(overflowRaf);
          overflowRaf = 0;
        }
        if (resizeObserver) {
          resizeObserver.disconnect();
          resizeObserver = null;
        }
        listeners.clear();
        life.abort();
        menu.hidden = true;
        menu.classList.remove('is-open');
        root.classList.remove('is-menu-open');
        rateBtn.setAttribute('aria-expanded', 'false');
        moreMenu.hidden = true;
        moreMenu.classList.remove('is-open');
        root.classList.remove('is-more-menu-open');
        moreBtn.setAttribute('aria-expanded', 'false');
        try { video.pause(); } catch {}
        video.querySelectorAll('source, track').forEach(node => node.remove());
        try { video.srcObject = null; } catch {}
        video.removeAttribute('src');
        try { video.load(); } catch {}
        const fs = document.fullscreenElement || document.webkitFullscreenElement || null;
        if (fs === stage) {
          try {
            const exit = document.exitFullscreen || document.webkitExitFullscreen;
            if (typeof exit === 'function') exit.call(document);
          } catch {}
        }
        root.remove();
      }
    };

    return controller;
  }

  const aether = window.Aether = window.Aether || {};
  const media = aether.media = aether.media || {};
  media.mountVideoPlayer = mountVideoPlayer;
}());
