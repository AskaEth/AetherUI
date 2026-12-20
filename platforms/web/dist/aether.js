/*!
 * Aether UI · Web 0.1.1
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */
(function () {
  'use strict';

  const enabled = element => !element.matches(':disabled, [hidden], [aria-disabled="true"]');

  function cssMilliseconds(node, property, fallback) {
    const raw = getComputedStyle(node).getPropertyValue(property).trim();
    const value = Number.parseFloat(raw);
    if (!Number.isFinite(value)) return fallback;
    return raw.endsWith('ms') ? value : value * 1000;
  }

  function nextFrame(callback) {
    if (typeof window.requestAnimationFrame === 'function') {
      window.requestAnimationFrame(() => window.requestAnimationFrame(callback));
    } else {
      window.setTimeout(callback, 0);
    }
  }

  function navigationTarget(event, items, vertical) {
    if (event.altKey || event.ctrlKey || event.metaKey || !items.length) return;
    const index = items.indexOf(event.target);
    const last = items.length - 1;
    switch (event.key) {
      case 'Home': return items[0];
      case 'End': return items[last];
      case vertical ? 'ArrowDown' : 'ArrowRight': return items[(index + 1) % items.length];
      case vertical ? 'ArrowUp' : 'ArrowLeft': return items[index <= 0 ? last : index - 1];
    }
  }

  function setupTabs(list) {
    const tabs = list.closest('.ae-tabs');
    const panels = new Map();
    const panelTimers = new Map();
    const inlineTabsHeight = tabs.style.getPropertyValue('height');
    const inlineTabsHeightPriority = tabs.style.getPropertyPriority('height');
    const canAnimateTabsHeight = !inlineTabsHeight || inlineTabsHeight.trim() === 'auto';
    let tabsHeightTimer = null;
    let tabsHeightRevision = 0;
    list.querySelectorAll(':scope > button.ae-tab[role="tab"][aria-controls]').forEach(tab => {
      const panel = document.getElementById(tab.getAttribute('aria-controls'));
      if (!panel || !panel.matches('[role="tabpanel"]') || panel.closest('.ae-tabs') !== tabs) return;
      if (!tab.id) {
        let id = panel.id + '-tab';
        while (document.getElementById(id)) id += '-tab';
        tab.id = id;
      }
      if (!panel.hasAttribute('aria-labelledby') && !panel.hasAttribute('aria-label')) {
        panel.setAttribute('aria-labelledby', tab.id);
      }
      if (!panel.hasAttribute('tabindex')) panel.tabIndex = 0;
      panels.set(tab, panel);
    });
    const buttons = Array.from(panels.keys());
    function clearPanelTimer(panel) {
      const timer = panelTimers.get(panel);
      if (timer) window.clearTimeout(timer);
      panelTimers.delete(panel);
    }
    function clearTabsHeightTimer() {
      tabsHeightRevision += 1;
      if (tabsHeightTimer) window.clearTimeout(tabsHeightTimer);
      tabsHeightTimer = null;
    }
    function restoreTabsHeight() {
      if (inlineTabsHeight) {
        tabs.style.setProperty('height', inlineTabsHeight, inlineTabsHeightPriority);
      } else {
        tabs.style.removeProperty('height');
      }
      tabs.classList.remove('ae-tab-height-transitioning');
    }
    function transitionTabsHeight(fromHeight, toHeight, duration) {
      const revision = ++tabsHeightRevision;
      tabs.style.height = `${fromHeight}px`;
      tabs.classList.add('ae-tab-height-transitioning');
      tabs.getBoundingClientRect();
      nextFrame(() => {
        if (revision !== tabsHeightRevision) return;
        tabs.style.height = `${toHeight}px`;
        tabsHeightTimer = window.setTimeout(() => {
          if (revision !== tabsHeightRevision) return;
          restoreTabsHeight();
          tabsHeightTimer = null;
        }, duration);
      });
    }
    function transitionPanel(panel, selected, leavingTop) {
      clearPanelTimer(panel);
      const duration = cssMilliseconds(panel, '--ae-slow', 220);
      if (selected) {
        const wasHidden = panel.hidden;
        panel.hidden = false;
        panel.setAttribute('aria-hidden', 'false');
        panel.classList.remove('ae-tabpanel-leaving');
        panel.style.removeProperty('top');
        if (!wasHidden) {
          panel.classList.remove('ae-tabpanel-entering');
          return;
        }
        if (duration <= 0) {
          panel.classList.remove('ae-tabpanel-entering');
          return;
        }
        panel.classList.add('ae-tabpanel-entering');
        nextFrame(() => panel.classList.remove('ae-tabpanel-entering'));
        return;
      }
      panel.setAttribute('aria-hidden', 'true');
      if (panel.hidden) {
        panel.classList.remove('ae-tabpanel-entering', 'ae-tabpanel-leaving');
        panel.style.removeProperty('top');
        return;
      }
      if (duration <= 0) {
        panel.hidden = true;
        panel.classList.remove('ae-tabpanel-entering', 'ae-tabpanel-leaving');
        panel.style.removeProperty('top');
        return;
      }
      const top = Number.isFinite(leavingTop) ? leavingTop : panel.offsetTop;
      panel.style.top = top + 'px';
      panel.classList.remove('ae-tabpanel-entering');
      panel.classList.add('ae-tabpanel-leaving');
      panelTimers.set(panel, window.setTimeout(() => {
        if (panel.classList.contains('ae-tabpanel-leaving')) {
          panel.hidden = true;
          panel.classList.remove('ae-tabpanel-leaving');
          panel.style.removeProperty('top');
        }
        panelTimers.delete(panel);
      }, duration));
    }
    function activate(target) {
      const duration = cssMilliseconds(tabs, '--ae-slow', 220);
      const fromHeight = tabs.getBoundingClientRect().height;
      const animateHeight = duration > 0 && canAnimateTabsHeight;
      const leavingTops = new Map();
      panels.forEach((panel, tab) => {
        if (target !== tab && !panel.hidden) leavingTops.set(panel, panel.offsetTop);
      });
      clearTabsHeightTimer();
      if (animateHeight) {
        tabs.style.height = `${fromHeight}px`;
        tabs.getBoundingClientRect();
      } else {
        restoreTabsHeight();
      }
      panels.forEach((panel, tab) => {
        const selected = target === tab;
        tab.setAttribute('aria-selected', String(selected));
        tab.tabIndex = selected ? 0 : -1;
        transitionPanel(panel, selected, leavingTops.get(panel));
      });
      if (animateHeight) {
        const from = tabs.style.height;
        tabs.style.removeProperty('height');
        const toHeight = tabs.getBoundingClientRect().height;
        tabs.style.height = from;
        if (Math.abs(toHeight - fromHeight) > 0.5) {
          transitionTabsHeight(fromHeight, toHeight, duration);
        } else {
          restoreTabsHeight();
        }
      }
    }
    const first = buttons.find(tab => enabled(tab) && tab.getAttribute('aria-selected') === 'true') || buttons.find(enabled);
    if (first) activate(first);
    buttons.forEach(tab => {
      tab.addEventListener('click', event => {
        event.preventDefault();
        if (enabled(tab)) activate(tab);
      });
      tab.addEventListener('keydown', event => {
        const vertical = list.getAttribute('aria-orientation') === 'vertical';
        const target = navigationTarget(event, buttons.filter(enabled), vertical);
        if (target) {
          event.preventDefault();
          activate(target);
          target.focus();
        }
      });
    });
  }

  function animateDialogClose(dialog) {
    if (!dialog.open || dialog.dataset.aeClosing === 'true') return;
    const duration = cssMilliseconds(dialog, '--ae-slow', 220);
    if (duration <= 0) {
      dialog.close();
      return;
    }
    dialog.dataset.aeClosing = 'true';
    dialog.classList.add('ae-dialog-closing');
    window.setTimeout(() => {
      if (dialog.open) dialog.close();
      dialog.classList.remove('ae-dialog-closing');
      delete dialog.dataset.aeClosing;
    }, duration);
  }

  function syncRangeProgress(range) {
    if (!(range instanceof HTMLInputElement) || range.type !== 'range') return;
    const rawMin = Number.parseFloat(range.min);
    const rawMax = Number.parseFloat(range.max);
    const low = Number.isFinite(rawMin) ? rawMin : 0;
    const high = Number.isFinite(rawMax) ? rawMax : 100;
    const value = Number.isFinite(range.valueAsNumber) ? range.valueAsNumber : Number.parseFloat(range.value);
    const span = high - low;
    const ratio = span > 0 && Number.isFinite(value) ? Math.min(1, Math.max(0, (value - low) / span)) : 0;
    range.style.setProperty('--played', `${(ratio * 100).toFixed(2)}%`);
  }

  function setupRangeProgress() {
    const syncAll = root => {
      if (root instanceof Element && root.matches('.ae-range')) syncRangeProgress(root);
      root.querySelectorAll?.('.ae-range').forEach(syncRangeProgress);
    };
    const syncEvent = event => {
      const range = event.target instanceof Element ? event.target.closest('.ae-range[type="range"]') : null;
      if (range) syncRangeProgress(range);
    };
    document.addEventListener('input', syncEvent, true);
    document.addEventListener('change', syncEvent, true);
    syncAll(document);
    if (typeof MutationObserver === 'function' && document.body) {
      new MutationObserver(records => {
        for (const record of records) {
          for (const node of record.addedNodes) {
            if (node instanceof Element) syncAll(node);
          }
        }
      }).observe(document.body, { childList: true, subtree: true });
    }
  }

  function setupRangePressFeedback() {
    function clear(event) {
      document.querySelectorAll('.ae-range[data-ae-pressed]').forEach(range => {
        if (range.dataset.aePressed === String(event.pointerId)) delete range.dataset.aePressed;
      });
    }
    document.addEventListener('pointerdown', event => {
      const range = event.target instanceof Element ? event.target.closest('.ae-range[type="range"]') : null;
      if (!range || !enabled(range) || event.isPrimary === false) return;
      range.dataset.aePressed = String(event.pointerId);
    }, true);
    document.addEventListener('pointerup', clear, true);
    document.addEventListener('pointercancel', clear, true);
    window.addEventListener('blur', () => {
      document.querySelectorAll('.ae-range[data-ae-pressed]').forEach(range => delete range.dataset.aePressed);
    });
  }

  function setupDialogs() {
    document.querySelectorAll('button[data-ae-open]').forEach(trigger => {
      const dialog = document.getElementById(trigger.dataset.aeOpen);
      if (!dialog || !dialog.matches('dialog.ae-dialog')) return;
      trigger.setAttribute('aria-haspopup', 'dialog');
      trigger.addEventListener('click', event => {
        event.preventDefault();
        if (!enabled(trigger) || dialog.open) return;
        // showModal 会记录当前焦点；菜单项折叠后只能回到可见的 summary。
        const dropdown = trigger.closest('details.ae-dropdown > .ae-menu')?.parentElement;
        const summary = dropdown?.querySelector(':scope > summary');
        if (summary) dropdown.open = false;
        (summary || trigger).focus({ preventScroll: true });
        dialog.showModal();
      });
    });
    document.querySelectorAll('dialog.ae-dialog').forEach(dialog => {
      dialog.addEventListener('click', event => {
        const close = event.target.closest('[data-ae-close]');
        if (close && close.closest('dialog') === dialog && enabled(close)) {
          event.preventDefault();
          animateDialogClose(dialog);
        } else if (event.target === dialog && event.detail) {
          const box = dialog.getBoundingClientRect();
          if (event.clientX < box.left || event.clientX > box.right ||
              event.clientY < box.top || event.clientY > box.bottom) animateDialogClose(dialog);
        }
      });
      dialog.addEventListener('cancel', event => {
        event.preventDefault();
        animateDialogClose(dialog);
      });
      dialog.addEventListener('close', () => {
        dialog.classList.remove('ae-dialog-closing');
        delete dialog.dataset.aeClosing;
      });
    });
  }

  function setupDropdown(dropdown) {
    const summary = dropdown.querySelector(':scope > summary');
    const menu = dropdown.querySelector(':scope > .ae-menu');
    if (!summary || !menu) return;
    let closeTimer = 0;

    function position() {
      const box = dropdown.getBoundingClientRect();
      const viewport = document.documentElement;
      const above = box.top - 16;
      const below = viewport.clientHeight - box.bottom - 16;
      const upwards = below < menu.scrollHeight + 2 && above > below;
      menu.style.top = upwards ? 'auto' : '';
      menu.style.bottom = upwards ? 'calc(100% + 8px)' : '';
      menu.style.maxHeight = Math.max(0, Math.min(320, upwards ? above : below)) + 'px';
      const overflow = box.left + menu.offsetWidth + 8 - viewport.clientWidth;
      menu.style.left = Math.max(8 - box.left, -Math.max(0, overflow)) + 'px';
    }
    function sync() {
      if (dropdown.open) {
        position();
        window.addEventListener('resize', position);
        document.addEventListener('click', outside);
        document.addEventListener('focusin', outside);
      } else {
        window.removeEventListener('resize', position);
        document.removeEventListener('click', outside);
        document.removeEventListener('focusin', outside);
      }
    }
    function openDropdown() {
      if (closeTimer) {
        window.clearTimeout(closeTimer);
        closeTimer = 0;
      }
      dropdown.classList.remove('ae-dropdown-closing');
      if (!dropdown.open) dropdown.open = true;
      sync();
    }
    function finishClose() {
      closeTimer = 0;
      dropdown.classList.remove('ae-dropdown-closing');
      dropdown.open = false;
      sync();
    }
    function closeDropdown() {
      if (!dropdown.open) return;
      const duration = cssMilliseconds(dropdown, '--ae-slow', 220);
      if (duration <= 0) {
        finishClose();
        return;
      }
      if (closeTimer) window.clearTimeout(closeTimer);
      dropdown.classList.add('ae-dropdown-closing');
      closeTimer = window.setTimeout(finishClose, duration);
    }
    function outside(event) {
      if (!dropdown.contains(event.target)) closeDropdown();
    }
    summary.addEventListener('click', event => {
      if (!enabled(summary)) return;
      event.preventDefault();
      if (dropdown.open && !dropdown.classList.contains('ae-dropdown-closing')) closeDropdown();
      else openDropdown();
    });
    dropdown.addEventListener('toggle', () => {
      if (!dropdown.open) dropdown.classList.remove('ae-dropdown-closing');
      sync();
    });
    if (dropdown.open) sync();
    menu.addEventListener('click', event => {
      const button = event.target.closest('button');
      if (button && enabled(button)) {
        closeDropdown();
        if (dropdown.contains(document.activeElement)) summary.focus();
      }
    });
    dropdown.addEventListener('keydown', event => {
      if (event.key === 'Escape' && dropdown.open) {
        event.preventDefault();
        closeDropdown();
        summary.focus();
        return;
      }
      if (!dropdown.open && !['ArrowUp', 'ArrowDown'].includes(event.key)) return;
      const target = navigationTarget(event, Array.from(menu.querySelectorAll('button')).filter(enabled), true);
      if (target) {
        event.preventDefault();
        openDropdown();
        position();
        target.focus();
      }
    });
  }

  const region = document.createElement('div');
  region.className = 'ae-toast-region';
  region.setAttribute('role', 'status');
  region.setAttribute('aria-live', 'polite');
  region.setAttribute('aria-atomic', 'false');
  function dismissToast(item) {
    if (!item || !item.isConnected) return 0;
    const duration = cssMilliseconds(item, '--ae-slow', 220);
    if (item.dataset.aeLeaving === 'true') return duration;
    item.dataset.aeLeaving = 'true';
    item.classList.add('ae-toast-leaving');
    window.setTimeout(() => item.remove(), duration);
    return duration;
  }

  function toast(message) {
    const item = document.createElement('div');
    item.className = 'ae-toast';
    item.textContent = String(message);
    function append() {
      if (region.childElementCount >= 3) {
        const wait = dismissToast(region.firstElementChild);
        window.setTimeout(append, wait);
        return;
      }
      region.append(item);
      window.setTimeout(() => dismissToast(item), 4000);
    }
    append();
  }

  function init() {
    document.body.append(region);
    document.querySelectorAll('.ae-tabs [role="tablist"]').forEach(setupTabs);
    document.querySelectorAll('details.ae-dropdown').forEach(setupDropdown);
    document.querySelectorAll('input.ae-switch[type="checkbox"]:not([role])').forEach(input => input.setAttribute('role', 'switch'));
    setupRangeProgress();
    setupRangePressFeedback();
    setupDialogs();
  }
  window.Aether = window.Aether || {};
  window.Aether.toast = toast;
  window.Aether.confirm = confirmDialog;

  function element(tag, className, text) {
    const node = document.createElement(tag);
    if (className) node.className = className;
    if (text != null) node.textContent = text;
    return node;
  }

  function svg(tag, attributes) {
    const node = document.createElementNS('http://www.w3.org/2000/svg', tag);
    for (const [key, value] of Object.entries(attributes)) node.setAttribute(key, value);
    return node;
  }

  function button(text) {
    const node = element('button', 'ae-btn', text);
    node.type = 'button';
    return node;
  }

  function localText(host) {
    const chinese = /^zh\b/i.test(host.closest('[lang]')?.lang);
    return (zh, en) => chinese ? zh : en;
  }

  let confirmSequence = 0;
  function confirmDialog(options) {
    const config = options && typeof options === 'object' ? options : {};
    const t = localText(document.body || document.documentElement);
    const titleText = config.title == null ? t('确认操作', 'Confirm action') : String(config.title);
    const messageText = config.message == null
      ? t('确定要继续吗？', 'Are you sure you want to continue?')
      : String(config.message);
    const confirmText = config.confirmText == null || config.confirmText === ''
      ? t('确认', 'Confirm')
      : String(config.confirmText);
    const cancelText = config.cancelText == null || config.cancelText === ''
      ? t('取消', 'Cancel')
      : String(config.cancelText);
    const danger = Boolean(config.danger);
    const restore = document.activeElement instanceof HTMLElement ? document.activeElement : null;
    const dialog = element('dialog', 'ae-dialog');
    dialog.setAttribute('role', 'alertdialog');
    let baseId;
    do { baseId = 'ae-confirm-' + (++confirmSequence); } while (document.getElementById(baseId));
    const title = element('h2', '', titleText);
    title.id = baseId + '-title';
    dialog.setAttribute('aria-labelledby', title.id);
    dialog.append(title);
    if (messageText) {
      const message = element('p', '', messageText);
      message.id = baseId + '-message';
      dialog.setAttribute('aria-describedby', message.id);
      dialog.append(message);
    }
    const actions = element('div', 'ae-confirm-actions');
    const cancel = button(cancelText);
    const confirm = button(confirmText);
    confirm.classList.add(danger ? 'ae-btn-danger' : 'ae-btn-primary');
    cancel.setAttribute('autofocus', '');
    actions.append(cancel, confirm);
    dialog.append(actions);
    const host = document.body || document.documentElement;
    host.append(dialog);

    let value = false;
    let closing = false;
    let done = false;
    return new Promise(resolve => {
      function finish() {
        if (done) return;
        done = true;
        if (dialog.open) dialog.close();
        dialog.remove();
        if (restore && restore.isConnected && typeof restore.focus === 'function') {
          restore.focus({ preventScroll: true });
        }
        resolve(value);
      }
      function settle(result) {
        if (closing) return;
        closing = true;
        value = result;
        const duration = cssMilliseconds(dialog, '--ae-slow', 220);
        if (dialog.open && duration > 0) {
          dialog.dataset.aeClosing = 'true';
          dialog.classList.add('ae-dialog-closing');
          window.setTimeout(finish, duration);
        } else {
          finish();
        }
      }
      cancel.addEventListener('click', () => settle(false));
      confirm.addEventListener('click', () => settle(true));
      dialog.addEventListener('cancel', event => {
        event.preventDefault();
        settle(false);
      });
      dialog.addEventListener('close', finish);
      dialog.addEventListener('click', event => {
        if (event.target !== dialog || !event.detail) return;
        const box = dialog.getBoundingClientRect();
        if (event.clientX < box.left || event.clientX > box.right ||
            event.clientY < box.top || event.clientY > box.bottom) settle(false);
      });
      const supportsModal = typeof dialog.showModal === 'function';
      if (supportsModal) dialog.showModal();
      else dialog.setAttribute('open', '');
      if (!supportsModal) {
        dialog.addEventListener('keydown', event => {
          if (event.key === 'Escape') {
            event.preventDefault();
            settle(false);
          }
        });
      }
      if (!dialog.contains(document.activeElement)) cancel.focus();
    });
  }

  function chartData(options) {
    const { type, labels, series } = options;
    if (!['line', 'area', 'bar', 'sparkline'].includes(type) ||
        !Array.isArray(labels) || !Array.isArray(series) || series.length > 4) {
      throw new TypeError('Expected chart type, labels and up to four series');
    }
    const names = new Set();
    const rows = Array.from(series, ({ name, values }) => {
      if (typeof name !== 'string' || !name.trim() || names.has(name) ||
          !Array.isArray(values) || values.length !== labels.length) {
        throw new TypeError('Each series needs a unique name and one value per label');
      }
      names.add(name);
      return { name, values: Array.from(values, value => Number.isFinite(value) ? value : null) };
    });
    return { ...options, labels: Array.from(labels, String), series: rows };
  }

  const dashes = ['none', '9 5', '2 5', '10 4 2 4'];
  function trace(index, d) {
    return svg('path', { class: 'ae-trace', d, 'stroke-dasharray': dashes[index] });
  }

  function plotSeries(layer, data, visible, x, y) {
    const { type, labels } = data;
    const zero = y(0);
    const groupWidth = Math.min(90, 440 / labels.length);
    const width = groupWidth / Math.max(1, visible.length);
    const areas = svg('g', {});
    layer.append(areas);
    visible.forEach((index, lane) => {
      const { values } = data.series[index];
      const ink = 'ae-series-' + index;
      const group = svg('g', { class: ink });
      layer.append(group);
      let path = '', start;
      function finish(end, px, py) {
        if (!path) return;
        if (end === start) {
          group.append(svg('circle', { class: 'ae-point', cx: px, cy: py, r: 2.5 }));
        } else {
          group.append(trace(index, path));
          if (type === 'area') areas.append(svg('path', {
            class: 'ae-area ' + ink, d: `${path}L${px} ${zero}H${x(start)}Z`
          }));
        }
        path = '';
      }
      values.forEach((value, i) => {
        if (value === null) return;
        const px = x(i), py = y(value);
        if (type === 'bar') {
          const left = px - groupWidth / 2 + width * (lane + .08);
          group.append(svg('rect', { class: 'ae-bar', x: left, y: Math.min(zero, py),
            width: width * .84, height: Math.abs(py - zero) }));
          return;
        }
        if (!path) start = i;
        path += `${path ? 'L' : 'M'}${px} ${py}`;
        if (values[i + 1] == null) finish(i, px, py);
      });
    });
  }

  window.Aether.chart = function chart(host, options) {
    const t = localText(host);
    const title = element('strong', 'ae-data-title');
    const legend = element('div', 'ae-chart-legend');
    const readout = element('div', 'ae-chart-value');
    const frame = element('div', 'ae-chart-frame');
    const axis = element('div', 'ae-chart-axis');
    const plot = element('div', 'ae-chart-plot');
    const graph = svg('svg', { viewBox: '0 0 600 180', preserveAspectRatio: 'none', 'aria-hidden': true });
    const cursor = svg('g', { class: 'ae-chart-cursor' });
    const times = element('div', 'ae-chart-times');
    const details = element('details');
    const scroll = element('div', 'ae-data-scroll');
    const table = element('table', 'ae-table');
    const missing = t('缺测', 'Missing');
    const empty = t('暂无数据', 'No data');
    let data = { type: 'line', title: t('趋势', 'Trend'), unit: '', labels: [], series: [], animate: false };
    let hidden = new Set(), visible, selected, x, y;
    plot.setAttribute('role', 'slider');
    plot.setAttribute('aria-valuemin', '1');
    plot.append(graph);
    readout.setAttribute('dir', 'auto');
    axis.setAttribute('aria-hidden', 'true');
    times.setAttribute('aria-hidden', 'true');
    frame.append(axis, plot, times);
    scroll.tabIndex = 0;
    scroll.setAttribute('role', 'region');
    scroll.append(table);
    details.append(element('summary', 'ae-chart-data-toggle', t('查看全部数据', 'All data')), scroll);
    details.addEventListener('keydown', event => {
      if (event.target !== details.firstElementChild || event.altKey || event.ctrlKey || event.metaKey || event.repeat) return;
      if (event.key === 'Enter' || event.key === ' ') {
        event.preventDefault();
        details.firstElementChild.click();
      }
    });

    function select(i) {
      selected = Math.max(0, Math.min(data.labels.length - 1, i));
      const px = x(selected);
      const values = [data.labels[selected]];
      cursor.replaceChildren(svg('path', { class: 'ae-guide', d: `M${px} 0V180` }));
      for (const index of visible) {
        const series = data.series[index];
        const value = series.values[selected];
        values.push(`${series.name}: ${value === null ? missing : value + data.unit}`);
        if (value !== null && data.type !== 'bar') cursor.append(svg('path', {
          class: `ae-dot ae-series-${index}`, d: `M${px} ${y(value)}h0`
        }));
      }
      plot.setAttribute('aria-valuenow', selected + 1);
      plot.setAttribute('aria-valuetext', values.join(', '));
      readout.replaceChildren(...values.map(value => element('span', '', value)));
    }

    function draw(animate) {
      visible = [];
      let min = Infinity, max = -Infinity;
      data.series.forEach(({ name, values }, index) => {
        if (hidden.has(name)) return;
        visible.push(index);
        for (const value of values) {
          if (value === null) continue;
          min = Math.min(min, value);
          max = Math.max(max, value);
        }
      });
      frame.hidden = max === -Infinity;
      if (frame.hidden) {
        readout.textContent = empty;
        graph.replaceChildren();
        return;
      }
      const n = data.labels.length;
      const bars = data.type === 'bar';
      const mini = data.type === 'sparkline';
      if (!mini || min === max) {
        min = Math.min(0, min);
        max = Math.max(0, max);
        if (min === max) max = 1;
      }
      const scale = Math.max(Math.abs(min), Math.abs(max));
      y = value => 170 - (value / scale - min / scale) / (max / scale - min / scale) * 160;
      x = index => bars ? (index + .5) * 600 / n : n === 1 ? 300 : 12 + 576 * index / (n - 1);
      axis.replaceChildren(...[max, min / 2 + max / 2, min].map(value =>
        element('span', '', Number(value.toPrecision(4)))));
      times.replaceChildren(element('span', '', data.labels[0]));
      if (n > 1) times.append(element('span', '', data.labels[n - 1]));
      const layer = svg('g', { class: animate ? 'ae-chart-refresh' : '' });
      graph.replaceChildren();
      if (!mini) {
        graph.append(svg('path', { class: 'ae-grid', d: 'M0 10H600M0 90H600M0 170H600' }));
        if (min < 0 && max > 0) graph.append(svg('path', { class: 'ae-base', d: `M0 ${y(0)}H600` }));
      }
      graph.append(layer, cursor);
      plotSeries(layer, data, visible, x, y);
      plot.tabIndex = 0;
      plot.setAttribute('aria-valuemax', n);
      plot.setAttribute('aria-label', `${data.title} · ${t('方向键查值', 'Arrow keys to inspect')}`);
      select(selected);
    }

    function inspect(event) {
      const n = data.labels.length;
      if (!n || !plot.clientWidth) return;
      const px = event.offsetX * 600 / plot.clientWidth;
      const index = data.type === 'bar' ? Math.floor(px * n / 600) : Math.round((px - 12) * (n - 1) / 576);
      if (index !== selected && Number.isFinite(index)) select(index);
    }
    plot.addEventListener('pointerdown', inspect);
    plot.addEventListener('pointermove', inspect);
    plot.addEventListener('keydown', event => {
      if (event.altKey || event.ctrlKey || event.metaKey) return;
      switch (event.key) {
        case 'Home': select(0); break;
        case 'End': select(data.labels.length - 1); break;
        case 'ArrowUp': case 'ArrowRight': select(selected + 1); break;
        case 'ArrowDown': case 'ArrowLeft': select(selected - 1); break;
        default: return;
      }
      event.preventDefault();
    });

    function syncToggles() {
      Array.from(legend.children).forEach((toggle, index) => {
        toggle.setAttribute('aria-disabled', String(visible.length === 1 && visible[0] === index));
      });
    }
    function renderLegend() {
      legend.replaceChildren();
      if (data.series.length < 2) return;
      data.series.forEach(({ name }, index) => {
        const toggle = button();
        const key = svg('svg', { class: `ae-series-${index}`, width: 32, height: 12, 'aria-hidden': true });
        key.append(trace(index, 'M1 6H31'));
        toggle.append(key, element('span', '', name));
        toggle.setAttribute('aria-pressed', String(!hidden.has(name)));
        toggle.addEventListener('click', () => {
          if (hidden.has(name)) hidden.delete(name);
          else if (visible.length > 1) hidden.add(name);
          toggle.setAttribute('aria-pressed', String(!hidden.has(name)));
          draw(false);
          syncToggles();
        });
        legend.append(toggle);
      });
      syncToggles();
    }

    function renderTable() {
      table.replaceChildren();
      table.createCaption().textContent = title.textContent;
      const header = table.createTHead().insertRow();
      for (const label of [t('时间', 'Time'), ...data.series.map(series => series.name)]) {
        const cell = element('th', '', label);
        cell.scope = 'col';
        header.append(cell);
      }
      const body = table.createTBody();
      data.labels.forEach((label, index) => {
        const row = body.insertRow();
        const cell = element('th', '', label);
        cell.scope = 'row';
        row.append(cell);
        for (const series of data.series) {
          const value = series.values[index];
          row.insertCell().textContent = value === null ? missing : value + data.unit;
        }
      });
    }

    function reconcileHidden(previousSeries, nextSeries, previousHidden) {
      const previousNames = new Set(previousSeries.map(series => series.name));
      const nextNames = new Set(nextSeries.map(series => series.name));
      const nextHidden = new Set();
      for (const name of previousHidden) {
        if (previousNames.has(name) && nextNames.has(name)) nextHidden.add(name);
      }
      if (nextHidden.size === nextSeries.length) nextHidden.clear();
      return nextHidden;
    }

    function update(patch) {
      const next = chartData({ ...data, ...patch });
      const sameOrder = next.series.length === data.series.length &&
        next.series.every((series, index) => series.name === data.series[index].name);
      const nextHidden = reconcileHidden(data.series, next.series, hidden);
      const label = document.activeElement === plot ? data.labels[selected] : null;
      const nextSelected = next.labels.indexOf(label);
      data = next;
      hidden = nextHidden;
      selected = nextSelected < 0 ? data.labels.length - 1 : nextSelected;
      host.dataset.aeChart = data.type;
      title.textContent = data.unit ? `${data.title} · ${data.unit}` : data.title;
      host.setAttribute('aria-label', title.textContent);
      scroll.setAttribute('aria-label', title.textContent);
      details.hidden = !data.labels.length || !data.series.length;
      draw(data.animate === true);
      if (!sameOrder) renderLegend();
      renderTable();
    }
    update(options);
    host.classList.add('ae-card', 'ae-chart');
    host.setAttribute('role', 'group');
    host.replaceChildren(title, legend, frame, readout, details);
    return { update };
  };

  const syntax = {
    js: /(\/\/[^\r\n]*|\/\*[\s\S]*?(?:\*\/|$))|("(?:\\[\s\S]|[^"\\])*"|'(?:\\[\s\S]|[^'\\])*'|`(?:\\[\s\S]|[^`\\])*`)|(\b(?:async|await|break|case|catch|class|const|continue|default|else|export|extends|for|from|function|if|import|in|let|new|of|return|switch|this|throw|try|typeof|var|while)\b)|(\b(?:true|false|null|undefined|\d+(?:\.\d+)?)\b)/g,
    html: /(<!--[\s\S]*?(?:-->|$))|("[^"]*"|'[^']*')|(<\/?[\w:-]+|\/?>)|(\b[\w:-]+(?=\s*=))/g,
    css: /(\/\*[\s\S]*?(?:\*\/|$))|("[^"]*"|'[^']*')|((?:[.@#]|\b)[\w-]+(?=\s*[:{]))|(#[\da-f]{3,8}\b|\b\d+(?:\.\d+)?(?:px|em|rem|%|s)?)/gi
  };

  function normalizeCodeCard(data, patch) {
    if (!patch || typeof patch !== 'object' || Array.isArray(patch)) {
      throw new TypeError('Code card updates must be an object');
    }
    const next = { ...data, ...patch };
    if (typeof next.title !== 'string' || typeof next.language !== 'string' ||
        typeof next.meta !== 'string' || typeof next.code !== 'string' ||
        typeof next.lineNumbers !== 'boolean' || typeof next.wrap !== 'boolean') {
      throw new TypeError('Code card fields must use their documented types');
    }
    return {
      title: next.title,
      language: next.language.trim() || 'text',
      meta: next.meta,
      code: next.code,
      lineNumbers: next.lineNumbers,
      wrap: next.wrap
    };
  }

  function renderCode(source, language, numbered) {
    const tokens = language === 'javascript' ? syntax.js : Object.hasOwn(syntax, language) && syntax[language];
    const fragment = document.createDocumentFragment();
    let line, content, count = 0;
    function newLine() {
      line = element('span', 'ae-code-line');
      if (numbered) line.dataset.line = ++count;
      content = element('span', 'ae-code-content');
      line.append(content);
      fragment.append(line);
    }
    function append(text, type) {
      for (const part of text.split(/(\r\n?|\n)/)) {
        if (!part) continue;
        if (/^[\r\n]/.test(part)) {
          content.append('\n');
          newLine();
        } else content.append(type ? element('span', 'ae-code-' + type, part) : part);
      }
    }
    newLine();
    let end = 0;
    if (tokens) {
      for (const match of source.matchAll(tokens)) {
        append(source.slice(end, match.index));
        append(match[0], match[1] ? 'comment' : match[2] ? 'string' : match[3] ? 'key' : 'literal');
        end = match.index + match[0].length;
      }
    }
    append(source.slice(end));
    return { fragment, gutter: numbered ? (String(count).length + 2) + 'ch' : '0px' };
  }

  window.Aether.codeCard = function codeCard(host, options = {}) {
    const t = localText(host);
    const title = element('strong', 'ae-data-title');
    const meta = element('span', 'ae-code-meta');
    const language = element('span', 'ae-badge');
    const copy = button(t('复制代码', 'Copy code'));
    const header = element('div', 'ae-code-header');
    const pre = element('pre', 'ae-data-scroll');
    const code = element('code');
    const manual = element('textarea', 'ae-textarea');
    const status = element('div', 'ae-code-status');
    header.append(language, title, meta, copy);
    pre.tabIndex = 0;
    pre.dir = manual.dir = 'ltr';
    pre.setAttribute('role', 'region');
    pre.append(code);
    manual.readOnly = true;
    manual.spellcheck = false;
    manual.rows = 5;
    manual.setAttribute('aria-label', t('手动复制原文', 'Source for manual copy'));
    status.setAttribute('role', 'status');
    let data = { title: t('代码', 'Code'), language: 'text', meta: '',
      code: host.textContent, lineNumbers: true, wrap: false };
    for (const node of [pre, code]) {
      Object.defineProperty(node, 'innerText', {
        configurable: true,
        get: () => data.code,
        set: value => update({ code: String(value) })
      });
    }

    copy.addEventListener('click', async () => {
      const request = data;
      status.textContent = '';
      try {
        await navigator.clipboard.writeText(request.code);
        if (request !== data) return;
        manual.hidden = true;
        status.textContent = t('已复制。', 'Copied.');
      } catch {
        if (request !== data || !host.contains(manual)) return;
        manual.value = request.code;
        manual.hidden = false;
        manual.focus();
        manual.select();
        status.textContent = t('已选中原文，请按 Ctrl+C、⌘C 或使用系统复制菜单。',
          'Source selected. Press Ctrl+C, ⌘C or use the system copy menu.');
      }
    });

    function update(patch) {
      const next = normalizeCodeCard(data, patch);
      const rendered = renderCode(next.code, next.language.toLowerCase(), next.lineNumbers);
      data = next;
      title.textContent = data.title;
      meta.textContent = data.meta;
      language.textContent = data.language;
      host.setAttribute('aria-label', title.textContent);
      pre.setAttribute('aria-label', `${data.title} · ${data.language}`);
      pre.classList.toggle('ae-code-wrap', data.wrap);
      code.style.setProperty('--ae-gutter', rendered.gutter);
      code.replaceChildren(rendered.fragment);
      manual.hidden = true;
      manual.value = status.textContent = '';
    }
    update(options);
    host.classList.add('ae-card', 'ae-code-card');
    host.setAttribute('role', 'group');
    host.replaceChildren(header, pre, manual, status);
    return { update };
  };

  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', init, { once: true });
  else init();
}());
