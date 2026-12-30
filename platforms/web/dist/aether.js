/*!
 * Aether UI · Web 0.2.0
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

  function normalizeOrientation(value) {
    return value === 'vertical' || value === 'horizontal' ? value : null;
  }

  function readTabsOrientation(tabs, list, syncedAria) {
    const explicit = normalizeOrientation(tabs.getAttribute('data-ae-orientation'))
      || normalizeOrientation(list.getAttribute('data-ae-orientation'));
    if (explicit) return explicit;
    if (list.getAttribute('aria-orientation') === 'vertical' && syncedAria !== 'vertical') return 'vertical';
    return 'horizontal';
  }

  function setupTabs(list) {
    const tabs = list.closest('.ae-tabs');
    const panels = new Map();
    const panelTimers = new Map();
    const inlineTabsHeight = tabs.style.getPropertyValue('height');
    const inlineTabsHeightPriority = tabs.style.getPropertyPriority('height');
    const canAnimateTabsHeight = !inlineTabsHeight || inlineTabsHeight.trim() === 'auto';
    let tabsHeightTimer = null;
    let syncedAria = null;
    const readOrientation = () => readTabsOrientation(tabs, list, syncedAria);
    const isVertical = () => readOrientation() === 'vertical';
    function syncOrientation() {
      const orientation = readOrientation();
      if (list.getAttribute('aria-orientation') !== orientation) {
        syncedAria = orientation;
        list.setAttribute('aria-orientation', orientation);
      }
    }
    function clearPanelPosition(panel) {
      panel.style.removeProperty('top');
      panel.style.removeProperty('left');
      panel.style.removeProperty('width');
      panel.style.removeProperty('right');
    }
    syncOrientation();
    if (typeof MutationObserver === 'function') {
      const orientationObserver = new MutationObserver(syncOrientation);
      orientationObserver.observe(tabs, { attributes: true, attributeFilter: ['data-ae-orientation'] });
      orientationObserver.observe(list, { attributes: true, attributeFilter: ['data-ae-orientation', 'aria-orientation'] });
    }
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
      tabs.style.height = `${fromHeight}px`;
      tabs.classList.add('ae-tab-height-transitioning');
      tabs.getBoundingClientRect();
      tabs.style.height = `${toHeight}px`;
      tabsHeightTimer = window.setTimeout(() => {
        restoreTabsHeight();
        tabsHeightTimer = null;
      }, duration);
    }
    function hidePanel(panel) {
      panel.hidden = true;
      panel.classList.remove('ae-tabpanel-leaving');
      clearPanelPosition(panel);
      panelTimers.delete(panel);
    }
    function activate(target) {
      const incoming = panels.get(target);
      if (target.getAttribute('aria-selected') === 'true' && !incoming.hidden) return;
      const duration = cssMilliseconds(tabs, '--ae-slow', 220);
      const animateHeight = duration > 0 && canAnimateTabsHeight;
      const vertical = isVertical();
      const tabsRect = duration > 0 ? tabs.getBoundingClientRect() : null;
      const outgoing = Array.from(panels.values()).find(panel => !panel.hidden && panel.getAttribute('aria-hidden') !== 'true');
      // Read the outgoing position while the original layout is still intact.
      const rect = tabsRect && outgoing && vertical ? outgoing.getBoundingClientRect() : null;
      const top = rect ? rect.top - tabsRect.top : tabsRect && outgoing ? outgoing.offsetTop : 0;
      clearTabsHeightTimer();
      restoreTabsHeight();
      panels.forEach((panel, tab) => {
        const selected = target === tab;
        tab.setAttribute('aria-selected', String(selected));
        tab.tabIndex = selected ? 0 : -1;
        panel.setAttribute('aria-hidden', String(!selected));
        clearPanelTimer(panel);
        if (selected) {
          panel.hidden = false;
          panel.classList.remove('ae-tabpanel-leaving');
          clearPanelPosition(panel);
          if (duration > 0) panel.classList.add('ae-tabpanel-entering');
        } else if (panel === outgoing && duration > 0) {
          panel.style.top = top + 'px';
          if (rect) {
            panel.style.left = (rect.left - tabsRect.left) + 'px';
            panel.style.width = rect.width + 'px';
            panel.style.right = 'auto';
          }
          panel.classList.add('ae-tabpanel-leaving');
          panelTimers.set(panel, window.setTimeout(() => hidePanel(panel), duration));
        } else if (!panel.hidden) {
          hidePanel(panel);
        }
      });
      if (duration <= 0) return;
      // This measurement also establishes the starting style. Both phases
      // now share one CSS timeline, even on a slow frame or rapid reselect.
      const toHeight = tabs.getBoundingClientRect().height;
      incoming.classList.remove('ae-tabpanel-entering');
      if (animateHeight && Math.abs(toHeight - tabsRect.height) > 0.5) {
        transitionTabsHeight(tabsRect.height, toHeight, duration);
      }
    }
    const first = buttons.find(tab => enabled(tab) && tab.getAttribute('aria-selected') === 'true') || buttons.find(enabled);
    // Initial markup has no outgoing view. Avoid measuring and animating
    // the entire tab set while its containing page is still being built.
    if (first) {
      panels.forEach((panel, tab) => {
        const selected = tab === first;
        tab.setAttribute('aria-selected', String(selected));
        tab.tabIndex = selected ? 0 : -1;
        panel.hidden = !selected;
        panel.setAttribute('aria-hidden', String(!selected));
      });
    }
    buttons.forEach(tab => {
      tab.addEventListener('click', event => {
        event.preventDefault();
        if (enabled(tab)) activate(tab);
      });
      tab.addEventListener('keydown', event => {
        const vertical = isVertical();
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

  function setupLiveControls() {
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
        if (openAnchors.size) {
          for (const [node, layer] of openAnchors) {
            if (!node.isConnected || !layer.anchor.isConnected) layer.close();
          }
        }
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

  function setupScrollbarAutoHide() {
    const root = document.documentElement;
    const timers = new WeakMap();
    const hold = cssMilliseconds(root, '--ae-scrollbar-hold', 1000);
    function reveal(host) {
      if (host.getAttribute('data-ae-scrollbar') !== 'visible') {
        host.setAttribute('data-ae-scrollbar', 'visible');
      }
      const pending = timers.get(host);
      if (pending) window.clearTimeout(pending);
      timers.set(host, window.setTimeout(() => {
        timers.delete(host);
        host.setAttribute('data-ae-scrollbar', 'idle');
      }, hold));
    }
    document.addEventListener('scroll', event => {
      const target = event.target;
      const host = target === document || target === root
        ? root
        : target instanceof Element ? target : null;
      if (host) reveal(host);
    }, { capture: true, passive: true });
  }

  function setupDialogTrigger(trigger) {
    const dialog = document.getElementById(trigger.dataset.aeOpen);
    if (!dialog || !dialog.matches('dialog.ae-dialog')) return false;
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
  }

  function setupDialog(dialog) {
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
        openAnchors.set(dropdown, {anchor: dropdown, close: finishClose});
        window.addEventListener('resize', position);
        document.addEventListener('click', outside);
        document.addEventListener('focusin', outside);
      } else {
        openAnchors.delete(dropdown);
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

  // Only open overlays keep document listeners. The DOM observer releases detached anchors.
  const openAnchors = new Map();
  const enhancements = [
    ['.ae-tabs [role="tablist"]', setupTabs],
    ['details.ae-dropdown', setupDropdown],
    ['input.ae-switch[type="checkbox"]:not([role])', node => node.setAttribute('role', 'switch')],
    ['button[data-ae-open]', setupDialogTrigger],
    ['dialog.ae-dialog', setupDialog],
    ['.ae-sidebar-nav', setupSidebar],
    ['[data-ae-tooltip]', setupTooltip],
    ['button[data-ae-popover]', setupPopover],
    ['select.ae-combobox, select.ae-multiselect', setupCombo],
    ['input.ae-input-number[type="number"]', setupNumber],
    ['input.ae-date-picker[type="date"], input.ae-time-picker[type="time"]', setupPicker],
    ['.ae-pagination', setupPagination],
    ['.ae-tree', setupTree],
    ['.ae-split', setupSplit],
    ['.ae-accordion', setupAccordion],
    ['.ae-menubar, .ae-toolbar', setupBar],
    ['[data-ae-context-menu]', setupContextMenu],
    ['dialog.ae-command-palette', setupCommandPalette],
    ['input.ae-color-picker[type="color"]', setupColorPicker],
    ['input.ae-key-sequence', setupKeySequence],
    ['.ae-dropzone', setupDropZone]
  ].map(([selector, setup]) => ({selector, setup, seen: new WeakSet()}));

  function enhance(scope = document) {
    for (const {selector, setup, seen} of enhancements) {
      function apply(node) {
        if (!seen.has(node) && setup(node) !== false) seen.add(node);
      }
      if (scope.matches?.(selector)) apply(scope);
      scope.querySelectorAll(selector).forEach(apply);
    }
  }

  function init() {
    document.body.append(region);
    enhance();
    setupLiveControls();
    setupRangePressFeedback();
    setupScrollbarAutoHide();
    document.addEventListener('keydown', commandShortcut);
  }
  window.Aether = window.Aether || {};
  let resolveReady;
  window.Aether.ready = new Promise(resolve => { resolveReady = resolve; });
  window.Aether.enhance = enhance;
  window.Aether.toast = toast;
  window.Aether.confirm = confirmDialog;

  const motion = (() => {
    const variants = ['fade', 'rise', 'scale', 'collapse'];
    const defaults = { enter: 'rise', exit: 'fade', remove: 'fade' };
    const tracked = ['opacity', 'translate', 'scale', 'height', 'overflow'];
    const records = new WeakMap();
    const bases = new WeakMap();

    const reducedMotion = () => typeof window.matchMedia === 'function'
      && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    function readMs(el, property, fallback) {
      const raw = getComputedStyle(el).getPropertyValue(property).trim();
      if (!raw) return fallback;
      const value = Number.parseFloat(raw);
      if (!Number.isFinite(value)) return fallback;
      if (raw.endsWith('ms')) return value;
      return raw.endsWith('s') ? value * 1000 : fallback;
    }

    function readNumber(el, property, fallback) {
      const raw = getComputedStyle(el).getPropertyValue(property).trim();
      if (!raw) return fallback;
      const value = Number.parseFloat(raw);
      return Number.isFinite(value) ? value : fallback;
    }

    function readEase(el, property, fallback) {
      return getComputedStyle(el).getPropertyValue(property).trim() || fallback;
    }

    function snapshotBase(el) {
      if (bases.has(el)) return;
      const snapshot = {};
      for (const property of tracked) {
        snapshot[property] = [el.style.getPropertyValue(property), el.style.getPropertyPriority(property)];
      }
      bases.set(el, snapshot);
    }

    function restoreBase(el) {
      const snapshot = bases.get(el);
      if (!snapshot) return;
      for (const property of tracked) {
        const [value, priority] = snapshot[property];
        if (value) el.style.setProperty(property, value, priority);
        else el.style.removeProperty(property);
      }
      bases.delete(el);
    }

    function cancelRecord(el) {
      const record = records.get(el);
      if (!record) return null;
      records.delete(el);
      if (record.timer) window.clearTimeout(record.timer);
      if (record.animation) {
        try { record.animation.cancel(); } catch (error) { /* ignore */ }
      }
      record.settled = true;
      record.resolve();
      return record;
    }

    function normalize(kind, variant, options) {
      if (variant && typeof variant === 'object') {
        options = variant;
        variant = undefined;
      }
      return {
        variant: variants.includes(variant) ? variant : defaults[kind],
        options: options && typeof options === 'object' ? options : {}
      };
    }

    function timingFor(el, kind, options) {
      const entering = kind === 'enter';
      const duration = options.duration != null && Number.isFinite(Number(options.duration))
        ? Math.max(0, Number(options.duration))
        : readMs(el, entering ? '--ae-motion-enter-duration' : '--ae-motion-exit-duration', entering ? 220 : 140);
      const easing = typeof options.easing === 'string' && options.easing.trim()
        ? options.easing.trim()
        : readEase(el, entering ? '--ae-motion-enter-ease' : '--ae-motion-exit-ease', entering ? 'cubic-bezier(.2, .8, .2, 1)' : 'cubic-bezier(.4, 0, 1, 1)');
      const delay = options.delay != null && Number.isFinite(Number(options.delay))
        ? Math.max(0, Number(options.delay))
        : 0;
      return { duration, easing, delay };
    }

    function readState(el, variant) {
      const cs = getComputedStyle(el);
      const opacity = Number.isFinite(Number.parseFloat(cs.opacity)) ? cs.opacity : '1';
      const translate = variant === 'rise' && cs.translate && cs.translate !== 'none' ? cs.translate : '0px 0px';
      const scale = variant === 'scale' && cs.scale && cs.scale !== 'none' ? cs.scale : '1';
      return { opacity, translate, scale, height: variant === 'collapse' ? cs.height : null };
    }

    function isHidden(el) {
      if (!el.isConnected) return true;
      if (el.hidden || el.hasAttribute('hidden')) return true;
      return getComputedStyle(el).display === 'none';
    }

    function applyTerminal(el, variant, rise, scale) {
      snapshotBase(el);
      if (variant === 'collapse') {
        el.style.setProperty('height', '0px');
        el.style.setProperty('overflow', 'hidden');
        return;
      }
      el.style.setProperty('opacity', '0');
      if (variant === 'rise') el.style.setProperty('translate', `0px ${-rise}px`);
      else if (variant === 'scale') el.style.setProperty('scale', String(scale));
    }

    function start(kind, el, variantInput, optionsInput) {
      const { variant, options } = normalize(kind, variantInput, optionsInput);
      const timing = timingFor(el, kind, options);
      const rise = options.distance != null && Number.isFinite(Number(options.distance))
        ? Math.max(0, Number(options.distance))
        : readNumber(el, '--ae-motion-rise', 8);
      const scale = options.scale != null && Number.isFinite(Number(options.scale)) && Number(options.scale) > 0
        ? Number(options.scale)
        : readNumber(el, '--ae-motion-scale', 0.96);

      return new Promise(resolve => {
        const immediate = reducedMotion() || timing.duration <= 0;
        const current = immediate ? null : readState(el, variant);
        const prior = records.get(el);
        const priorSettled = Boolean(prior && prior.settled);
        const previous = cancelRecord(el);
        if (kind === 'exit' && previous && previous.kind === 'exit' && priorSettled) {
          resolve();
          return;
        }

        if (immediate || isHidden(el)) {
          if (kind === 'enter') {
            restoreBase(el);
          } else if (kind === 'exit') {
            if (el.isConnected) {
              restoreBase(el);
              applyTerminal(el, variant, rise, scale);
            }
          } else {
            restoreBase(el);
            if (el.isConnected) el.remove();
          }
          resolve();
          return;
        }

        restoreBase(el);
        let keyframes;
        if (kind === 'enter') {
          const natural = readState(el, variant);
          const useCurrent = previous?.kind === 'exit';
          if (variant === 'fade') {
            keyframes = [
              { opacity: useCurrent ? current.opacity : '0' },
              { opacity: natural.opacity }
            ];
          } else if (variant === 'rise') {
            keyframes = [
              { opacity: useCurrent ? current.opacity : '0', translate: useCurrent ? current.translate : `0px ${rise}px` },
              { opacity: natural.opacity, translate: natural.translate }
            ];
          } else if (variant === 'scale') {
            keyframes = [
              { opacity: useCurrent ? current.opacity : '0', scale: useCurrent ? current.scale : String(scale) },
              { opacity: natural.opacity, scale: natural.scale }
            ];
          } else {
            keyframes = [
              { height: useCurrent ? current.height : '0px', overflow: 'hidden' },
              { height: natural.height, overflow: 'hidden' }
            ];
          }
        } else if (variant === 'fade') {
          keyframes = [{ opacity: current.opacity }, { opacity: '0' }];
        } else if (variant === 'rise') {
          keyframes = [
            { opacity: current.opacity, translate: current.translate },
            { opacity: '0', translate: `0px ${-rise}px` }
          ];
        } else if (variant === 'scale') {
          keyframes = [
            { opacity: current.opacity, scale: current.scale },
            { opacity: '0', scale: String(scale) }
          ];
        } else {
          keyframes = [
            { height: current.height, overflow: 'hidden' },
            { height: '0px', overflow: 'hidden' }
          ];
        }

        const animationOptions = {
          duration: timing.duration,
          delay: timing.delay,
          easing: timing.easing,
          fill: kind === 'enter' ? 'backwards' : 'both'
        };

        const record = { kind, variant, settled: false, resolve, animation: null, timer: null };
        function finish() {
          if (record.settled || records.get(el) !== record) return;
          record.settled = true;
          if (record.timer) window.clearTimeout(record.timer);
          record.timer = null;
          if (record.animation) {
            try { record.animation.cancel(); } catch (error) { /* ignore */ }
          }
          if (kind === 'enter') {
            restoreBase(el);
          } else if (kind === 'exit') {
            applyTerminal(el, variant, rise, scale);
          } else {
            restoreBase(el);
            if (el.isConnected) el.remove();
          }
          resolve();
        }

        let animation;
        try {
          animation = el.animate(keyframes, animationOptions);
        } catch (error) {
          if (kind === 'exit') applyTerminal(el, variant, rise, scale);
          else if (kind === 'remove') {
            restoreBase(el);
            if (el.isConnected) el.remove();
          }
          resolve();
          return;
        }
        record.animation = animation;
        records.set(el, record);
        record.timer = window.setTimeout(finish, timing.duration + timing.delay + 120);
        if (animation.finished) {
          animation.finished.then(finish, () => { /* canceled or interrupted */ });
        } else {
          animation.onfinish = finish;
        }
      });
    }

    function requireElement(el, method) {
      if (el instanceof Element) return null;
      return Promise.reject(new TypeError(`Aether.motion.${method} expects an Element`));
    }

    return {
      enter(el, variant, options) {
        return requireElement(el, 'enter') || start('enter', el, variant, options);
      },
      exit(el, variant, options) {
        return requireElement(el, 'exit') || start('exit', el, variant, options);
      },
      remove(el, variant, options) {
        return requireElement(el, 'remove') || start('remove', el, variant, options);
      }
    };
  })();
  window.Aether.motion = motion;

  const transition = (() => {
    const CANCELLED = {};
    const reducedMotion = () => typeof window.matchMedia === 'function'
      && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const baseDefaults = {
      enter: 'rise',
      exit: 'fade',
      motion: true,
      focus: true,
      scroll: 'top',
      ariaBusy: true,
      keepAlive: true,
      onBeforeLeave: null,
      onAfterLeave: null,
      onBeforeEnter: null,
      onAfterEnter: null,
      onError: null
    };
    const optionKeys = Object.keys(baseDefaults);

    function motionConfig(value, fallback) {
      if (value === false) return null;
      if (typeof value === 'string') return { variant: value, options: {} };
      if (value && typeof value === 'object') {
        const { variant, ...options } = value;
        return { variant: typeof variant === 'string' ? variant : fallback, options };
      }
      return { variant: fallback, options: {} };
    }

    function restoreElement(el) {
      if (!(el instanceof Element)) return;
      motion.enter(el, 'fade', { duration: 0 });
    }

    function normalizeKeepAlive(value) {
      if (value === false) return null;
      const config = value && typeof value === 'object' ? value : {};
      if (config.enabled === false) return null;
      return {
        selector: typeof config.selector === 'string' && config.selector.trim()
          ? config.selector.trim()
          : '[data-ae-keep-alive]',
        keyAttribute: typeof config.keyAttribute === 'string' && config.keyAttribute.trim()
          ? config.keyAttribute.trim()
          : 'data-ae-keep-alive',
        animate: config.animate === true
      };
    }

    function keepAliveKey(node, index, attribute) {
      const raw = node.getAttribute(attribute);
      if (raw && raw.trim()) return raw.trim();
      if (node.id) return '#' + node.id;
      return 'auto:' + index;
    }

    function normalizeNode(rendered) {
      if (rendered == null) return { node: null, view: null };
      if (rendered instanceof Element) return { node: rendered, view: rendered };
      if (rendered instanceof Node) {
        const wrapper = document.createElement('div');
        wrapper.className = 'ae-transition-view';
        wrapper.append(rendered);
        return { node: wrapper, view: wrapper };
      }
      throw new TypeError('Aether.transition render must return a Node, DocumentFragment or null');
    }

    function resolveConfig(base, overrides) {
      const next = { ...base };
      if (overrides && typeof overrides === 'object') {
        for (const key of optionKeys) {
          if (key in overrides) next[key] = overrides[key];
        }
      }
      return next;
    }

    function makeAbort(run) {
      if (typeof AbortController === 'function') {
        const abort = new AbortController();
        run.abortHandle = reason => abort.abort(reason);
        return abort.signal;
      }
      const listeners = new Set();
      const signal = {
        aborted: false,
        reason: undefined,
        onabort: null,
        addEventListener(type, listener) { if (type === 'abort') listeners.add(listener); },
        removeEventListener(type, listener) { if (type === 'abort') listeners.delete(listener); }
      };
      run.abortHandle = reason => {
        if (signal.aborted) return;
        signal.aborted = true;
        signal.reason = reason;
        for (const listener of Array.from(listeners)) {
          try { listener({ type: 'abort', target: signal }); } catch (error) { /* ignore */ }
        }
      };
      return signal;
    }

    function mount(container, options) {
      if (!(container instanceof Element)) {
        throw new TypeError('Aether.transition.mount expects a container Element');
      }
      const config = resolveConfig(baseDefaults, options);
      const doc = container.ownerDocument || document;
      const win = doc.defaultView || window;
      const hadBusy = container.hasAttribute('aria-busy');
      const originalBusy = hadBusy ? container.getAttribute('aria-busy') : null;
      let current = null;
      let active = null;
      let destroyed = false;
      let waiters = [];
      const cache = new Map();

      function restoreBusy() {
        if (hadBusy) container.setAttribute('aria-busy', originalBusy);
        else container.removeAttribute('aria-busy');
      }

      function syncBusy() {
        if (active && active.config.ariaBusy !== false) {
          if (container.getAttribute('aria-busy') !== 'true') container.setAttribute('aria-busy', 'true');
          return;
        }
        restoreBusy();
      }

      function settleWaiters() {
        if (active || !waiters.length) return;
        const pending = waiters;
        waiters = [];
        for (const resolve of pending) resolve();
      }

      function whenIdle() {
        if (!active) return Promise.resolve();
        return new Promise(resolve => waiters.push(resolve));
      }

      function captureScroll() {
        return {
          containerTop: container.scrollTop,
          containerLeft: container.scrollLeft,
          x: typeof win.scrollX === 'number' ? win.scrollX : 0,
          y: typeof win.scrollY === 'number' ? win.scrollY : 0
        };
      }

      function scrollToTop() {
        container.scrollTop = 0;
        container.scrollLeft = 0;
        let parent = container.parentElement;
        while (parent) {
          const style = win.getComputedStyle(parent);
          if (/(auto|scroll)/.test(style.overflowY)) parent.scrollTop = 0;
          parent = parent.parentElement;
        }
        if (typeof win.scrollTo === 'function') win.scrollTo(0, 0);
        else {
          doc.documentElement.scrollTop = 0;
          if (doc.body) doc.body.scrollTop = 0;
        }
      }

      function restoreScroll(saved) {
        container.scrollTop = saved.containerTop;
        container.scrollLeft = saved.containerLeft;
        if (typeof win.scrollTo === 'function') win.scrollTo(saved.x, saved.y);
      }

      function focusView(view, option) {
        if (option === false || !view || !view.isConnected) return;
        if (option && typeof option === 'object' && option.enabled === false) return;
        const custom = typeof option === 'string' && option.trim()
          ? option.trim()
          : option && typeof option === 'object' && typeof option.selector === 'string' && option.selector.trim()
            ? option.selector.trim()
            : '';
        let target;
        if (custom) target = view.matches(custom) ? view : view.querySelector(custom);
        else target = view.querySelector('[data-ae-autofocus]')
          || view.querySelector('h1, h2, h3, h4, h5, h6, [role="heading"]');
        if (!target) target = view;
        if (typeof target.focus !== 'function') return;
        const focusable = target.matches('a[href], button, input, select, textarea, summary, [tabindex], [contenteditable=""], [contenteditable="true"]');
        if (!focusable && !target.hasAttribute('tabindex')) target.setAttribute('tabindex', '-1');
        try { target.focus({ preventScroll: true }); }
        catch (error) { try { target.focus(); } catch (ignored) { /* ignore */ } }
      }

      function callCallback(run, name, context) {
        const callback = run.config[name];
        if (typeof callback !== 'function') return;
        callback(context);
      }

      function reportError(run, error, context) {
        const handler = run.config.onError;
        if (typeof handler !== 'function') return;
        try { handler(error, context); } catch (ignored) { /* ignore */ }
      }

      function notifyRelease(node) {
        if (!(node instanceof Element)) return;
        const ownerWindow = node.ownerDocument && node.ownerDocument.defaultView;
        const EventCtor = (ownerWindow && ownerWindow.CustomEvent)
          || (typeof CustomEvent === 'function' ? CustomEvent : null);
        if (!EventCtor) return;
        try {
          node.dispatchEvent(new EventCtor('aether:keep-alive:release', { bubbles: false }));
        } catch (error) { /* ignore */ }
      }

      function releaseEntry(entry) {
        const node = entry.node;
        cache.delete(entry.key);
        if (!(node instanceof Element)) return;
        notifyRelease(node);
        if (node.parentNode) node.parentNode.removeChild(node);
      }

      function releaseKeepAlive(key) {
        if (key == null) {
          const entries = Array.from(cache.values());
          for (const entry of entries) releaseEntry(entry);
          return entries.length;
        }
        const entry = cache.get(String(key));
        if (!entry) return false;
        releaseEntry(entry);
        return true;
      }

      function getKeepAliveKeys() {
        return Array.from(cache.keys());
      }

      function restoreCaptured(run) {
        const records = run.captured || [];
        run.captured = [];
        for (let index = records.length - 1; index >= 0; index -= 1) {
          const record = records[index];
          const entry = cache.get(record.key);
          if (!entry || entry.node !== record.node) {
            if (record.placeholder && record.placeholder.isConnected) record.placeholder.remove();
            continue;
          }
          cache.delete(record.key);
          if (record.placeholder && record.placeholder.isConnected) {
            record.placeholder.replaceWith(record.node);
          }
        }
      }

      function restorePendingKeepAlive(run) {
        const node = run.pendingKeepAlive;
        if (!(node instanceof Element)) return;
        restoreElement(node);
      }

      async function captureKeepAlive(run, old, keepAlive, motionEnabled) {
        const nodes = [];
        if (old.matches(keepAlive.selector)) nodes.push(old);
        for (const node of old.querySelectorAll(keepAlive.selector)) nodes.push(node);
        if (!nodes.length) return;
        const seen = new Set();
        const exit = motionEnabled && keepAlive.animate
          ? motionConfig(run.config.exit, baseDefaults.exit)
          : null;
        for (let index = 0; index < nodes.length; index += 1) {
          const node = nodes[index];
          if (run.cancelled) return;
          if (!(node instanceof Element) || !node.isConnected) continue;
          const key = keepAliveKey(node, index, keepAlive.keyAttribute);
          if (seen.has(key)) continue;
          seen.add(key);
          const existing = cache.get(key);
          if (existing && existing.node !== node) releaseEntry(existing);
          if (run.cancelled) return;
          if (exit) {
            run.pendingKeepAlive = node;
            await motion.exit(node, exit.variant, exit.options);
            if (run.pendingKeepAlive === node) run.pendingKeepAlive = null;
            if (run.cancelled) return;
            // Only undo the properties Aether.motion changed during this exit.
            restoreElement(node);
          }
          const placeholder = doc.createComment('ae-keep-alive:' + key);
          node.replaceWith(placeholder);
          const record = { key, node, placeholder };
          run.captured.push(record);
          cache.set(key, { key, node });
        }
      }

      function restoreKeepAlive(view, keepAlive) {
        const restored = [];
        if (!cache.size) return restored;
        for (const [key, entry] of Array.from(cache)) {
          if (entry.node === view || view.contains(entry.node)) {
            cache.delete(key);
            restored.push(entry.node);
          }
        }
        const groups = new Map();
        const candidates = Array.from(view.querySelectorAll(keepAlive.selector));
        candidates.forEach((node, index) => {
          const key = keepAliveKey(node, index, keepAlive.keyAttribute);
          if (!groups.has(key)) groups.set(key, []);
          groups.get(key).push(node);
        });
        for (const [key, elements] of groups) {
          const entry = cache.get(key);
          if (!entry) continue;
          const retained = entry.node;
          if (retained === view || view.contains(retained)) continue;
          cache.delete(key);
          let placed = false;
          for (const slot of elements) {
            if (!placed && slot.parentNode) {
              slot.replaceWith(retained);
              placed = true;
            } else if (slot.parentNode) {
              slot.remove();
            }
          }
          if (placed) restored.push(retained);
          else cache.set(key, entry);
        }
        return restored;
      }

      function cleanupRun(run) {
        if (run.phase === 'leaving') {
          if (run.leaving) restoreElement(run.leaving);
          restorePendingKeepAlive(run);
          restoreCaptured(run);
        }
        if (run.phase === 'entering') {
          if (run.view) restoreElement(run.view);
          if (run.restored) {
            for (const node of run.restored) restoreElement(node);
          }
        }
      }

      function cancelActive(reason, replacement = null) {
        const run = active;
        // Abort listeners can call go(), cancel() or destroy() synchronously.
        // Publish the replacement first so those calls always see the latest run.
        active = replacement;
        if (!run) return false;
        run.cancelled = true;
        cleanupRun(run);
        run.abortHandle(reason || 'cancelled');
        if (run.cancelWait) run.cancelWait();
        if (!run.settled) {
          run.settled = true;
          run.resolve({
            status: 'cancelled',
            cancelled: true,
            reason: reason || 'cancelled',
            view: current
          });
        }
        if (!active) {
          restoreBusy();
          settleWaiters();
        }
        return true;
      }

      function finishRun(run, outcome) {
        if (run.settled) return;
        run.settled = true;
        if (active === run) active = null;
        restoreBusy();
        settleWaiters();
        run.resolve(outcome);
      }

      function failRun(run, error, context) {
        if (run.settled) return;
        if (run.phase === 'leaving') {
          restorePendingKeepAlive(run);
          restoreCaptured(run);
        }
        if (run.view) {
          restoreElement(run.view);
          if (run.restored) {
            for (const node of run.restored) restoreElement(node);
          }
          if (run.view.isConnected) current = run.view;
          else if (current === run.view) current = null;
        } else if (run.leaving && run.leaving.isConnected) {
          restoreElement(run.leaving);
          current = run.leaving;
        }
        run.settled = true;
        if (active === run) active = null;
        restoreBusy();
        settleWaiters();
        reportError(run, error, context);
        run.reject(error);
      }

      async function execute(run, render) {
        const runConfig = run.config;
        const signal = run.signal;
        const baseContext = { container, controller, signal };
        const keepAlive = normalizeKeepAlive(runConfig.keepAlive);
        const old = current;
        const motionEnabled = runConfig.motion !== false && !reducedMotion();
        run.leaving = old;
        try {
          run.scroll = runConfig.scroll === 'keep' ? captureScroll() : null;
          run.phase = 'before-leave';
          callCallback(run, 'onBeforeLeave', {
            ...baseContext, previous: old, next: null, keepAliveKeys: keepAlive ? getKeepAliveKeys() : []
          });
          if (run.cancelled) return;
          run.phase = 'leaving';
          if (old && old.isConnected && keepAlive) {
            await captureKeepAlive(run, old, keepAlive, motionEnabled);
            if (run.cancelled) return;
          }
          if (old && old.isConnected) {
            if (motionEnabled) {
              const exit = motionConfig(runConfig.exit, baseDefaults.exit);
              if (exit) await motion.exit(old, exit.variant, exit.options);
            }
            if (run.cancelled) return;
            restoreElement(old);
            if (old.isConnected) old.remove();
            if (run.cancelled) return;
          }
          for (const record of run.captured) {
            if (record.placeholder.isConnected) record.placeholder.remove();
          }
          run.captured = [];
          run.leaving = null;
          if (current === old) current = null;
          for (const child of Array.from(container.childNodes)) child.remove();
          run.phase = 'left';
          callCallback(run, 'onAfterLeave', {
            ...baseContext, previous: old, next: null, keepAliveKeys: keepAlive ? getKeepAliveKeys() : []
          });
          if (run.cancelled) return;
          run.phase = 'rendering';
          const keepAliveNodes = new Map();
          if (keepAlive) {
            for (const [key, entry] of cache) keepAliveNodes.set(key, entry.node);
          }
          const keepAliveKeys = Array.from(keepAliveNodes.keys());
          const renderContext = {
            ...baseContext,
            previous: old,
            keepAlive: keepAliveNodes,
            keepAliveKeys
          };
          const renderPromise = Promise.resolve().then(() =>
            active === run ? render(renderContext) : CANCELLED);
          renderPromise.catch(() => { /* stale or reported via race */ });
          const rendered = await Promise.race([renderPromise, run.cancelPromise]);
          if (active !== run || rendered === CANCELLED) return;
          const normalized = normalizeNode(rendered);
          let node = normalized.node;
          let view = normalized.view;
          let restoredRoot = null;
          if (view && keepAlive && view.matches(keepAlive.selector)) {
            const key = keepAliveKey(view, 0, keepAlive.keyAttribute);
            const entry = cache.get(key);
            if (entry && entry.node !== view) {
              cache.delete(key);
              view = entry.node;
              node = entry.node;
              restoredRoot = view;
            } else if (entry && entry.node === view) {
              cache.delete(key);
              restoredRoot = view;
            }
          }
          run.node = node;
          run.phase = 'mounting';
          for (const child of Array.from(container.childNodes)) {
            if (child !== view) child.remove();
          }
          let restored = [];
          if (view) {
            // Connected callbacks may immediately start another transition or destroy us.
            current = view;
            run.view = view;
            container.append(view);
            if (active !== run) return;
            if (keepAlive) {
              restored = restoreKeepAlive(view, keepAlive);
              if (restoredRoot && !restored.includes(restoredRoot)) restored.push(restoredRoot);
            }
          } else {
            current = null;
          }
          if (active !== run) return;
          run.restored = restored;
          run.phase = 'entering';
          callCallback(run, 'onBeforeEnter', {
            ...baseContext, previous: old, view, node,
            keepAlive: keepAliveNodes, keepAliveKeys, restored
          });
          if (run.cancelled) return;
          let enter = null;
          if (view && motionEnabled) {
            enter = motionConfig(runConfig.enter, baseDefaults.enter);
            if (enter) await motion.enter(view, enter.variant, enter.options);
          }
          if (run.cancelled) return;
          if (keepAlive && keepAlive.animate && motionEnabled && enter && restored.length) {
            for (const retained of restored) {
              if (run.cancelled) return;
              if (retained.isConnected) await motion.enter(retained, enter.variant, enter.options);
            }
          }
          if (run.cancelled) return;
          if (runConfig.scroll === 'top') scrollToTop();
          else if (runConfig.scroll === 'keep' && run.scroll) restoreScroll(run.scroll);
          if (view) focusView(view, runConfig.focus);
          if (active !== run) return;
          callCallback(run, 'onAfterEnter', {
            ...baseContext, previous: old, view, node,
            keepAlive: keepAliveNodes, keepAliveKeys, restored
          });
          if (run.cancelled) return;
          run.phase = 'done';
          finishRun(run, { status: 'completed', cancelled: false, view, node, restored });
        } catch (error) {
          if (run.cancelled) return;
          failRun(run, error, {
            ...baseContext, previous: old, view: run.view, node: run.node
          });
        }
      }

      function go(render, overrides) {
        if (destroyed) {
          return Promise.reject(new Error('Aether.transition controller has been destroyed'));
        }
        if (typeof render !== 'function') {
          return Promise.reject(new TypeError('Aether.transition go expects a render function'));
        }
        const runConfig = resolveConfig(config, overrides);
        const run = {
          config: runConfig,
          signal: null,
          cancelled: false,
          settled: false,
          phase: 'idle',
          leaving: null,
          view: null,
          node: null,
          captured: [],
          restored: [],
          pendingKeepAlive: null,
          scroll: null,
          abortHandle: null,
          cancelWait: null,
          resolve: null,
          reject: null
        };
        run.signal = makeAbort(run);
        run.cancelPromise = new Promise(resolve => { run.cancelWait = () => resolve(CANCELLED); });
        const promise = new Promise((resolve, reject) => {
          run.resolve = resolve;
          run.reject = reject;
        });
        cancelActive('superseded', run);
        if (active === run) {
          syncBusy();
          execute(run, render);
        }
        return promise;
      }

      function cancel(reason) {
        if (destroyed) return false;
        return cancelActive(reason || 'cancelled');
      }

      function destroy() {
        if (destroyed) return;
        destroyed = true;
        cancelActive('destroyed');
        const liveKeepAlive = normalizeKeepAlive(config.keepAlive);
        if (current && liveKeepAlive) {
          const nodes = [];
          if (current.matches(liveKeepAlive.selector)) nodes.push(current);
          for (const node of current.querySelectorAll(liveKeepAlive.selector)) nodes.push(node);
          for (const node of nodes) notifyRelease(node);
        }
        releaseKeepAlive();
        if (current) restoreElement(current);
        current = null;
        restoreBusy();
        const pending = waiters;
        waiters = [];
        for (const resolve of pending) resolve();
      }

      const controller = {
        get container() { return container; },
        get current() { return current; },
        get isTransitioning() { return Boolean(active); },
        go,
        cancel,
        destroy,
        whenIdle,
        releaseKeepAlive,
        getKeepAliveKeys
      };
      return controller;
    }

    return { mount };
  })();
  window.Aether.transition = transition;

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

  let controlId = 0;
  function ensureId(node) {
    if (!node.id) {
      let id;
      do { id = 'ae-control-' + ++controlId; } while (document.getElementById(id));
      node.id = id;
    }
    return node.id;
  }

  function setupSidebar(nav) {
    const sidebar = nav.closest('.ae-sidebar');
    // The desktop width and the narrow-screen disclosure are independent.
    const collapse = sidebar?.querySelector(':scope > .ae-sidebar-header > .ae-sidebar-collapse');
    if (collapse) {
      const t = localText(sidebar);
      collapse.setAttribute('aria-controls', ensureId(nav));
      if (!collapse.childElementCount && !collapse.textContent.trim()) {
        const icon = svg('svg', {viewBox: '0 0 24 24', width: 19, height: 19, fill: 'none',
          stroke: 'currentColor', 'stroke-width': 1.7, 'stroke-linecap': 'round',
          'stroke-linejoin': 'round', 'aria-hidden': 'true'});
        icon.append(svg('rect', {x: 3, y: 4, width: 18, height: 16, rx: 3}),
          svg('path', {d: 'M9 4v16m7-11-3 3 3 3'}));
        collapse.append(icon);
      }
      function setExpanded(open) {
        collapse.setAttribute('aria-expanded', String(open));
        collapse.title = open ? t('折叠侧边栏', 'Collapse sidebar') : t('展开侧边栏', 'Expand sidebar');
        collapse.setAttribute('aria-label', collapse.title);
      }
      setExpanded(collapse.getAttribute('aria-expanded') !== 'false');
      collapse.addEventListener('click', () => setExpanded(collapse.getAttribute('aria-expanded') !== 'true'));
    }
    const toggle = sidebar?.querySelector(':scope > .ae-sidebar-toggle');
    function expand(open) {
      toggle.setAttribute('aria-expanded', String(open));
    }
    if (toggle) {
      toggle.setAttribute('aria-controls', ensureId(nav));
      expand(toggle.getAttribute('aria-expanded') === 'true');
      toggle.addEventListener('click', () => expand(toggle.getAttribute('aria-expanded') !== 'true'));
      toggle.addEventListener('keydown', event => {
        if (event.key === 'Escape' && toggle.getAttribute('aria-expanded') === 'true') {
          event.preventDefault();
          expand(false);
        }
      });
      nav.addEventListener('click', event => {
        const item = event.target.closest('.ae-sidebar-item');
        if (item && enabled(item) && toggle.getClientRects().length) {
          expand(false);
          toggle.focus({preventScroll: true});
        }
      });
    }
    nav.addEventListener('keydown', event => {
      if (event.key === 'Escape' && toggle?.getClientRects().length) {
        event.preventDefault();
        expand(false);
        toggle.focus();
        return;
      }
      if (!['Home', 'End', 'ArrowUp', 'ArrowDown'].includes(event.key)) return;
      const items = Array.from(nav.querySelectorAll('.ae-sidebar-item')).filter(item => enabled(item) && item.getClientRects().length);
      const target = navigationTarget(event, items, true);
      if (target && items.includes(event.target)) {
        event.preventDefault();
        target.focus();
      }
    });
  }

  const floatingStack = [];
  // Native top layer preserves local theme inheritance and escapes clipping ancestors.
  // Browsers without it temporarily host the panel in the nearest modal or body.
  function floating(anchor, panel, {above, matchWidth, onClose} = {}) {
    panel.classList.add('ae-floating', 'ae-radius-panel');
    panel.hidden = true;
    const topLayer = typeof panel.showPopover === 'function';
    if (topLayer) panel.setAttribute('popover', 'manual');
    let events, observer, marker, frame, point;
    function position() {
      frame = 0;
      if (!events) return;
      const box = anchor.getBoundingClientRect();
      const view = window.visualViewport;
      const x = view?.offsetLeft || 0;
      const y = view?.offsetTop || 0;
      const width = view?.width || document.documentElement.clientWidth;
      const height = view?.height || document.documentElement.clientHeight;
      if (!anchor.isConnected || !box.width || box.bottom < y || box.top > y + height ||
          box.right < x || box.left > x + width) return close();
      panel.style.maxWidth = Math.max(0, width - 16) + 'px';
      if (point) {
        panel.style.maxHeight = Math.max(0, Math.min(360, height - 16)) + 'px';
        panel.style.left = Math.max(x + 8, Math.min(point.x, x + width - panel.offsetWidth - 8)) + 'px';
        panel.style.top = Math.max(y + 8, Math.min(point.y, y + height - panel.offsetHeight - 8)) + 'px';
        return;
      }
      if (matchWidth) panel.style.width = box.width + 'px';
      const before = box.top - y - 16;
      const after = y + height - box.bottom - 16;
      const wanted = Math.min(panel.scrollHeight + 2, 360);
      const up = above ? before >= wanted || before > after : after < wanted && before > after;
      panel.style.maxHeight = Math.min(360, Math.max(0, up ? before : after)) + 'px';
      const left = above ? box.left + (box.width - panel.offsetWidth) / 2 : box.left;
      panel.style.left = Math.max(x + 8, Math.min(left, x + width - panel.offsetWidth - 8)) + 'px';
      panel.style.top = (up ? box.top - panel.offsetHeight - 8 : box.bottom + 8) + 'px';
    }
    function schedule(event) {
      if (event.target instanceof Node && panel.contains(event.target)) return;
      if (point && event.type === 'scroll') return close();
      if (!frame) frame = requestAnimationFrame(position);
    }
    function close(restore = false) {
      if (!events) return;
      events.abort();
      events = null;
      openAnchors.delete(panel);
      floatingStack.splice(floatingStack.indexOf(panel), 1);
      observer?.disconnect();
      cancelAnimationFrame(frame);
      frame = 0;
      if (topLayer && panel.matches(':popover-open')) panel.hidePopover();
      panel.hidden = true;
      marker?.replaceWith(panel);
      onClose?.();
      if (restore === true && anchor.isConnected) anchor.focus({preventScroll: true});
    }
    function outside(event) {
      if (!panel.contains(event.target) && !anchor.contains(event.target)) close();
    }
    function open(at) {
      if (events || !anchor.isConnected) return;
      point = at;
      events = new AbortController();
      const {signal} = events;
      floatingStack.push(panel);
      openAnchors.set(panel, {anchor, close});
      if (!topLayer) {
        marker = document.createComment('ae-panel');
        panel.replaceWith(marker);
        (anchor.closest('dialog[open]') || document.body).append(panel);
      }
      panel.hidden = false;
      if (topLayer) panel.showPopover();
      position();
      if (signal.aborted) return;
      if (typeof ResizeObserver === 'function') {
        observer = new ResizeObserver(() => position());
        observer.observe(anchor);
        observer.observe(panel);
      }
      window.addEventListener('resize', schedule, {signal});
      document.addEventListener('scroll', schedule, {capture: true, signal});
      window.visualViewport?.addEventListener('resize', schedule, {signal});
      window.visualViewport?.addEventListener('scroll', schedule, {signal});
      document.addEventListener('pointerdown', outside, {capture: true, signal});
      document.addEventListener('focusin', outside, {signal});
      document.addEventListener('keydown', event => {
        if (!event.defaultPrevented && event.key === 'Escape' && !event.isComposing && floatingStack.at(-1) === panel) {
          event.preventDefault();
          close(panel.contains(document.activeElement));
        }
      }, {signal});
    }
    return {open, close, get visible() { return !!events; }};
  }

  function setupTooltip(trigger) {
    const tip = element('span', 'ae-tooltip', trigger.dataset.aeTooltip);
    trigger.after(tip);
    tip.setAttribute('role', 'tooltip');
    const ids = [trigger.getAttribute('aria-describedby'), ensureId(tip)].filter(Boolean);
    trigger.setAttribute('aria-describedby', ids.join(' '));
    const layer = floating(trigger, tip, {above: true});
    let timer;
    function show(delay) {
      clearTimeout(timer);
      timer = setTimeout(() => {
        if (!enabled(trigger) || !trigger.dataset.aeTooltip) return;
        tip.textContent = trigger.dataset.aeTooltip;
        layer.open();
      }, delay);
    }
    function leave() {
      clearTimeout(timer);
      timer = setTimeout(() => {
        if (!trigger.matches(':focus-visible, :hover') && !tip.matches(':hover')) layer.close();
      }, 120);
    }
    trigger.addEventListener('pointerenter', event => { if (event.pointerType !== 'touch') show(300); });
    trigger.addEventListener('pointerleave', leave);
    tip.addEventListener('pointerenter', () => clearTimeout(timer));
    tip.addEventListener('pointerleave', leave);
    trigger.addEventListener('focus', () => show(0));
    trigger.addEventListener('blur', leave);
  }

  function bindPanel(trigger, panel, prepare) {
    panel.setAttribute('role', 'dialog');
    panel.tabIndex = -1;
    trigger.setAttribute('aria-haspopup', 'dialog');
    trigger.setAttribute('aria-controls', ensureId(panel));
    trigger.setAttribute('aria-expanded', 'false');
    const layer = floating(trigger, panel, {onClose: () => trigger.setAttribute('aria-expanded', 'false')});
    trigger.addEventListener('click', () => {
      if (layer.visible) return layer.close();
      if (!enabled(trigger)) return;
      prepare?.();
      layer.open();
      if (!layer.visible) return;
      trigger.setAttribute('aria-expanded', 'true');
      const focus = panel.querySelector('[autofocus], [tabindex="0"]') ||
        panel.querySelector('button:enabled, input:enabled, select:enabled, a[href]') || panel;
      focus.focus({preventScroll: true});
      if (panel.scrollHeight > panel.clientHeight) focus.scrollIntoView({block: 'nearest'});
    });
    panel.addEventListener('click', event => {
      const dismiss = event.target.closest('[data-ae-dismiss]');
      if (dismiss?.closest('.ae-floating') === panel) layer.close(true);
    });
    return layer;
  }

  function setupPopover(trigger) {
    const panel = document.getElementById(trigger.dataset.aePopover);
    if (!panel) return false;
    panel.classList.add('ae-popover');
    if (!panel.hasAttribute('aria-label') && !panel.hasAttribute('aria-labelledby')) {
      panel.setAttribute('aria-labelledby', ensureId(trigger));
    }
    bindPanel(trigger, panel);
  }

  function commit(control) {
    for (const type of ['input', 'change']) control.dispatchEvent(new Event(type, {bubbles: true}));
  }

  // Keep the original form control as the submitted value, also for form="..." owners.
  const resetControls = new WeakMap();
  function syncControl(control, sync) {
    resetControls.set(control, sync);
    if (control instanceof HTMLInputElement) control.addEventListener('input', sync);
    control.addEventListener('change', sync);
    new MutationObserver(sync).observe(control, {
      childList: true, subtree: true, characterData: true, attributes: true,
      attributeFilter: ['selected', 'disabled', 'readonly', 'min', 'max', 'step', 'value', 'label', 'required', 'aria-invalid']
    });
    sync();
  }
  document.addEventListener('reset', event => {
    queueMicrotask(() => {
      if (!event.defaultPrevented && event.target instanceof HTMLFormElement) {
        for (const control of event.target.elements) resetControls.get(control)?.();
      }
    });
  }, true);

  // Desktop controls. Keep the focus stop on a visible, enabled item.
  function rove(items, current) {
    const target = items.includes(current) ? current : items.find(item => item.tabIndex === 0) || items[0];
    for (const item of items) item.tabIndex = item === target ? 0 : -1;
    return target;
  }

  function setupTree(tree) {
    const group = item => item.querySelector(':scope > ul');
    const rows = () => Array.from(tree.querySelectorAll('li')).filter(item => item.closest('.ae-tree') === tree);
    const visible = items => items.filter(item => enabled(item) && !item.closest('ul[hidden], li[hidden], li[aria-disabled="true"]'));
    const rowAt = node => node.closest('li[role="treeitem"]');
    let prefix = '', lastKey = 0;
    tree.setAttribute('role', 'tree');
    function refresh() {
      const items = rows();
      for (const item of items) {
        item.setAttribute('role', 'treeitem');
        const label = item.querySelector(':scope > span');
        if (label && !item.hasAttribute('aria-label')) item.setAttribute('aria-labelledby', ensureId(label));
        const children = group(item);
        if (children) {
          children.setAttribute('role', 'group');
          if (!item.hasAttribute('aria-expanded')) item.setAttribute('aria-expanded', 'false');
          const collapsed = item.getAttribute('aria-expanded') !== 'true';
          if (children.hidden !== collapsed) children.hidden = collapsed;
        } else item.removeAttribute('aria-expanded');
        if (!item.hasAttribute('aria-selected')) item.setAttribute('aria-selected', 'false');
      }
      const active = visible(items);
      const current = rove(active, active.find(item => item === document.activeElement)
        || active.find(item => item.tabIndex === 0) || active.find(item => item.getAttribute('aria-selected') === 'true'));
      for (const item of items) if (item !== current) item.tabIndex = -1;
    }
    function expand(item, open) {
      item.setAttribute('aria-expanded', String(open));
      group(item).hidden = !open;
    }
    function activate(item) {
      if (group(item)) expand(item, group(item).hidden);
      const items = rows();
      const changed = item.getAttribute('aria-selected') !== 'true';
      for (const row of items) row.setAttribute('aria-selected', String(row === item));
      rove(items, item).focus({preventScroll: true});
      if (changed) tree.dispatchEvent(new CustomEvent('change', {bubbles: true, detail: {item, value: item.dataset.value}}));
    }
    tree.addEventListener('click', event => {
      const item = rowAt(event.target);
      if (visible(rows()).includes(item) && !event.target.matches('ul')) activate(item);
    });
    tree.addEventListener('keydown', event => {
      if (event.altKey || event.metaKey || event.ctrlKey || event.isComposing) return;
      const items = visible(rows());
      const item = event.target;
      if (!items.includes(item)) return;
      const index = items.indexOf(item);
      const children = group(item);
      let target;
      switch (event.key) {
        case 'ArrowDown': target = items[index + 1]; break;
        case 'ArrowUp': target = items[index - 1]; break;
        case 'Home': target = items[0]; break;
        case 'End': target = items.at(-1); break;
        case 'ArrowRight':
          if (children?.hidden) expand(item, true);
          else if (children) target = items.find(row => row.parentElement === children);
          break;
        case 'ArrowLeft':
          if (children && !children.hidden) expand(item, false);
          else target = rowAt(item.parentElement);
          break;
        case 'Enter': case ' ': activate(item); break;
        default: {
          if (event.key.length !== 1) return;
          const key = event.key.toLocaleLowerCase();
          prefix = event.timeStamp - lastKey < 650 && prefix !== key ? prefix + key : key;
          lastKey = event.timeStamp;
          const ordered = items.slice(index + 1).concat(items.slice(0, index + 1));
          target = ordered.find(row => row.querySelector(':scope > span')?.textContent.trim()
            .toLocaleLowerCase().startsWith(prefix));
        }
      }
      event.preventDefault();
      if (target && items.includes(target)) rove(items, target).focus();
    });
    refresh();
    new MutationObserver(refresh).observe(tree, {childList: true, subtree: true,
      attributes: true, attributeFilter: ['aria-expanded', 'aria-disabled', 'hidden']});
  }

  function setupSplit(view) {
    const grip = view.querySelector(':scope > .ae-splitter');
    if (!grip || !grip.previousElementSibling || !grip.nextElementSibling) return false;
    const vertical = () => view.dataset.aeOrientation === 'vertical';
    const reversed = () => !vertical() && getComputedStyle(view).direction === 'rtl';
    const percent = (value, fallback) => Number.isFinite(parseFloat(value)) ? Math.round(parseFloat(value)) : fallback;
    const clamp = (value, min, max) => Math.min(max, Math.max(min, value));
    const initial = percent(view.dataset.aePosition, 50);
    let position, min, max, start, pointer, origin, span;
    grip.tabIndex = 0;
    grip.setAttribute('role', 'separator');
    grip.setAttribute('aria-controls', ensureId(grip.previousElementSibling));
    function set(value, input) {
      const next = clamp(value, min, max);
      const changed = next !== position;
      position = next;
      if (view.dataset.aePosition !== String(next)) view.dataset.aePosition = next;
      grip.setAttribute('aria-valuenow', next);
      grip.setAttribute('aria-valuetext', next + '%');
      view.style.setProperty('--ae-split-ratio', next / 100);
      if (changed && input) view.dispatchEvent(new Event('input', {bubbles: true}));
    }
    function sync() {
      min = clamp(percent(view.dataset.aeMin, 15), 0, 100);
      max = clamp(percent(view.dataset.aeMax, 85), min, 100);
      grip.setAttribute('aria-valuemin', min);
      grip.setAttribute('aria-valuemax', max);
      grip.setAttribute('aria-orientation', vertical() ? 'horizontal' : 'vertical');
      set(percent(view.dataset.aePosition, initial));
    }
    function finish(before) {
      if (before !== position) view.dispatchEvent(new Event('change', {bubbles: true}));
    }
    sync();
    new MutationObserver(sync).observe(view, {attributes: true,
      attributeFilter: ['data-ae-min', 'data-ae-max', 'data-ae-position', 'data-ae-orientation']});
    grip.addEventListener('pointerdown', event => {
      if (!event.isPrimary || event.button !== 0 || !enabled(grip)) return;
      pointer = event.pointerId;
      start = position;
      origin = vertical() ? event.clientY : event.clientX;
      const dimension = vertical() ? 'height' : 'width';
      span = grip.previousElementSibling.getBoundingClientRect()[dimension]
        + grip.nextElementSibling.getBoundingClientRect()[dimension];
      grip.setPointerCapture(pointer);
      grip.focus({preventScroll: true});
    });
    grip.addEventListener('pointermove', event => {
      if (pointer !== event.pointerId || span <= 0) return;
      const delta = (vertical() ? event.clientY : event.clientX) - origin;
      set(start + Math.round(delta / span * (reversed() ? -100 : 100)), true);
    });
    grip.addEventListener('lostpointercapture', event => {
      if (pointer === event.pointerId) {
        pointer = null;
        finish(start);
      }
    });
    grip.addEventListener('keydown', event => {
      if (!enabled(grip) || event.ctrlKey || event.metaKey || event.altKey) return;
      const before = position;
      const step = (event.shiftKey ? 10 : 1) * (reversed() ? -1 : 1);
      if (event.key === 'Home') set(min, true);
      else if (event.key === 'End') set(max, true);
      else if (event.key === (vertical() ? 'ArrowDown' : 'ArrowRight')) set(position + step, true);
      else if (event.key === (vertical() ? 'ArrowUp' : 'ArrowLeft')) set(position - step, true);
      else return;
      event.preventDefault();
      finish(before);
    });
    grip.addEventListener('dblclick', () => {
      if (!enabled(grip)) return;
      const before = position;
      set(initial, true);
      finish(before);
    });
  }

  function setupAccordion(root) {
    const sections = () => Array.from(root.querySelectorAll(':scope > details'));
    function exclusive(open) {
      if (!open.open || !root.hasAttribute('data-ae-single')) return;
      for (const other of sections()) if (other !== open) other.open = false;
    }
    const first = sections().find(section => section.open);
    if (first) exclusive(first);
    root.addEventListener('toggle', event => {
      if (event.target.parentElement === root) exclusive(event.target);
    }, true);
    root.addEventListener('keydown', event => {
      const items = sections().map(section => section.querySelector(':scope > summary')).filter(item => item && enabled(item));
      if (!items.includes(event.target)) return;
      const target = navigationTarget(event, items, true);
      if (target) {
        event.preventDefault();
        target.focus();
      }
    });
  }

  function setupBar(bar) {
    const menu = bar.classList.contains('ae-menubar');
    const buttons = () => Array.from(bar.querySelectorAll(':scope > button'));
    const vertical = () => !menu && bar.dataset.aeOrientation === 'vertical';
    const available = () => buttons().filter(enabled);
    const panels = new WeakMap();
    bar.setAttribute('role', menu ? 'menubar' : 'toolbar');
    function refresh() {
      bar.setAttribute('aria-orientation', vertical() ? 'vertical' : 'horizontal');
      for (const btn of buttons()) {
        if (!enabled(btn)) btn.tabIndex = -1;
        if (!menu) continue;
        btn.setAttribute('role', 'menuitem');
        const panel = document.getElementById(btn.getAttribute('aria-controls'));
        if (!panels.has(btn) && panel?.matches('.ae-menu')) {
          panels.set(btn, setupActionMenu(btn, panel, false, step => move(btn, step)));
        }
      }
      rove(available(), document.activeElement);
    }
    function move(btn, step) {
      const items = available();
      const target = items[(items.indexOf(btn) + step + items.length) % items.length];
      if (!target) return;
      rove(items, target).focus();
      panels.get(target)?.open();
    }
    bar.addEventListener('focusin', event => {
      if (available().includes(event.target)) rove(available(), event.target);
    });
    bar.addEventListener('keydown', event => {
      const items = available();
      if (!items.includes(event.target)) return;
      const target = navigationTarget(event, items, vertical());
      if (target) {
        event.preventDefault();
        target.focus();
      }
    });
    bar.addEventListener('click', event => {
      const btn = event.target.closest('button');
      if (!btn || btn.parentElement !== bar) return;
      if (!enabled(btn)) event.preventDefault();
      else if (!menu && btn.hasAttribute('aria-pressed')) {
        btn.setAttribute('aria-pressed', String(btn.getAttribute('aria-pressed') !== 'true'));
        bar.dispatchEvent(new CustomEvent('change', {bubbles: true, detail: {button: btn}}));
      }
    });
    refresh();
    new MutationObserver(refresh).observe(bar, {childList: true, subtree: true, attributes: true,
      attributeFilter: ['disabled', 'aria-disabled', 'hidden', 'data-ae-orientation', 'aria-controls']});
  }

  // Menu bars and context menus share the top layer, dismissal and keyboard handling.
  function setupActionMenu(trigger, panel, context, adjacent) {
    const items = () => Array.from(panel.querySelectorAll(':scope > button')).filter(enabled);
    panel.setAttribute('role', 'menu');
    panel.tabIndex = -1;
    if (!panel.hasAttribute('aria-label')) panel.setAttribute('aria-labelledby', ensureId(trigger));
    trigger.setAttribute('aria-haspopup', 'menu');
    trigger.setAttribute('aria-expanded', 'false');
    if (context) trigger.setAttribute('aria-controls', ensureId(panel));
    const layer = floating(trigger, panel, {onClose: () => trigger.setAttribute('aria-expanded', 'false')});
    function open(last = false, point) {
      if (!enabled(trigger)) return;
      if (layer.visible) layer.close();
      for (const item of panel.querySelectorAll(':scope > button')) {
        item.tabIndex = -1;
        item.setAttribute('role', 'menuitem');
      }
      layer.open(point);
      if (!layer.visible) return;
      trigger.setAttribute('aria-expanded', 'true');
      (items().at(last ? -1 : 0) || panel).focus({preventScroll: true});
      panel.scrollTop = last ? panel.scrollHeight : 0;
    }
    trigger.addEventListener('click', event => {
      if (panel.contains(event.target) || (context && !trigger.hasAttribute('data-ae-context-click'))) return;
      if (layer.visible) layer.close(true);
      else open();
    });
    if (context) {
      if (trigger.tabIndex < 0 && !trigger.hasAttribute('tabindex')) trigger.tabIndex = 0;
      trigger.addEventListener('contextmenu', event => {
        if (!enabled(trigger) || event.target.closest('input,textarea,[contenteditable="true"]')) return;
        event.preventDefault();
        open(false, event.clientX || event.clientY ? {x: event.clientX, y: event.clientY} : null);
      });
    }
    trigger.addEventListener('keydown', event => {
      if (event.target !== trigger || !enabled(trigger)) return;
      const match = context ? event.key === 'ContextMenu' || (event.shiftKey && event.key === 'F10')
        : ['ArrowDown', 'ArrowUp'].includes(event.key);
      if (match) {
        event.preventDefault();
        open(event.key === 'ArrowUp');
      }
    });
    panel.addEventListener('keydown', event => {
      const target = navigationTarget(event, items(), true);
      if (target) {
        event.preventDefault();
        target.focus();
      } else if (adjacent && ['ArrowLeft', 'ArrowRight'].includes(event.key)) {
        event.preventDefault();
        layer.close();
        adjacent(event.key === 'ArrowLeft' ? -1 : 1);
      } else if (event.key === 'Tab') layer.close(true);
    });
    panel.addEventListener('click', event => {
      const item = event.target.closest('button');
      if (item && enabled(item)) layer.close(panel.contains(document.activeElement));
    });
    return {open};
  }

  function setupContextMenu(trigger) {
    const panel = document.getElementById(trigger.dataset.aeContextMenu);
    if (!panel?.matches('.ae-menu')) return false;
    setupActionMenu(trigger, panel, true);
  }

  function commandShortcut(event) {
    if (event.defaultPrevented || event.isComposing || event.repeat || event.altKey || !event.shiftKey ||
        !(event.ctrlKey || event.metaKey) || event.key.toLowerCase() !== 'p' || document.querySelector('dialog[open]')) return;
    const dialog = document.querySelector('dialog.ae-command-palette[data-ae-command-shortcut]');
    if (!dialog || dialog.closest('[inert], [hidden]')) return;
    event.preventDefault();
    // The native dialog restores the previously focused control when opened from the keyboard.
    dialog.showModal();
  }

  function setupCommandPalette(dialog) {
    const search = dialog.querySelector('input[type="search"]');
    const list = dialog.querySelector('.ae-command-list');
    if (!search || !list) return false;
    const empty = element('div', 'ae-command-empty', localText(dialog)('没有匹配的命令', 'No matching commands'));
    empty.setAttribute('role', 'status');
    list.after(empty);
    list.setAttribute('role', 'listbox');
    search.setAttribute('role', 'combobox');
    search.setAttribute('aria-controls', ensureId(list));
    search.setAttribute('aria-autocomplete', 'list');
    search.setAttribute('aria-expanded', 'false');
    let current;
    function activate(option) {
      current?.setAttribute('aria-selected', 'false');
      current = option;
      if (current) {
        current.setAttribute('aria-selected', 'true');
        search.setAttribute('aria-activedescendant', ensureId(current));
        if (dialog.open) current.scrollIntoView({block: 'nearest'});
      } else search.removeAttribute('aria-activedescendant');
    }
    function filter() {
      const terms = search.value.toLowerCase().trim().split(/\s+/);
      for (const item of list.querySelectorAll(':scope > button')) {
        item.tabIndex = -1;
        item.setAttribute('role', 'option');
        const words = (item.textContent + ' ' + (item.dataset.aeKeywords || '')).toLowerCase();
        item.hidden = !terms.every(term => words.includes(term));
      }
      const matches = Array.from(list.querySelectorAll(':scope > button:not([hidden])'));
      empty.hidden = !!matches.length;
      activate(matches.find(enabled));
    }
    function reset() {
      search.value = '';
      filter();
    }
    search.addEventListener('input', filter);
    search.addEventListener('keydown', event => {
      if (event.isComposing) return;
      const items = Array.from(list.querySelectorAll(':scope > button')).filter(enabled);
      const index = items.indexOf(current);
      if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
        event.preventDefault();
        if (items.length) activate(items[(index + (event.key === 'ArrowDown' ? 1 : -1) + items.length) % items.length]);
      } else if (event.key === 'Enter') {
        event.preventDefault();
        if (current && enabled(current)) current.click();
      }
    });
    list.addEventListener('click', event => {
      const item = event.target.closest('button');
      if (item && enabled(item)) animateDialogClose(dialog);
    });
    // An action must not run a second time during the dialog's exit animation.
    list.addEventListener('click', event => {
      if (dialog.dataset.aeClosing === 'true') {
        event.preventDefault();
        event.stopPropagation();
      }
    }, true);
    dialog.addEventListener('close', () => {
      search.setAttribute('aria-expanded', 'false');
      reset();
    });
    new MutationObserver(() => {
      if (!dialog.open) return;
      search.setAttribute('aria-expanded', 'true');
      reset();
      search.focus();
    }).observe(dialog, {attributes: true, attributeFilter: ['open']});
    reset();
  }

  function setupColorPicker(input) {
    const t = localText(input);
    const wrapper = element('span', 'ae-color-field');
    const hex = element('input', 'ae-input');
    if (input.hasAttribute('form')) hex.setAttribute('form', input.getAttribute('form'));
    hex.type = 'text';
    hex.autocomplete = 'off';
    hex.spellcheck = false;
    hex.maxLength = 7;
    hex.setAttribute('aria-label', t('十六进制颜色值', 'Hex color'));
    input.before(wrapper);
    wrapper.append(input, hex);
    function sync() {
      hex.disabled = input.disabled;
      hex.value = input.value.toUpperCase();
      hex.setCustomValidity('');
      hex.removeAttribute('aria-invalid');
    }
    function apply() {
      const raw = hex.value.trim().replace(/^#/, '');
      if (!/^(?:[a-f\d]{3}|[a-f\d]{6})$/i.test(raw)) {
        hex.setCustomValidity(t('请输入三位或六位十六进制颜色值', 'Enter a three- or six-digit hex color'));
        hex.setAttribute('aria-invalid', 'true');
        return;
      }
      const color = '#' + (raw.length === 3 ? raw.replace(/./g, '$&$&') : raw).toLowerCase();
      if (color === input.value) return sync();
      input.value = color;
      commit(input);
    }
    hex.addEventListener('input', event => {
      event.stopPropagation();
      hex.setCustomValidity('');
      hex.removeAttribute('aria-invalid');
    });
    hex.addEventListener('change', event => { event.stopPropagation(); apply(); });
    hex.addEventListener('keydown', event => {
      if (event.isComposing) return;
      if (event.key === 'Enter') { event.preventDefault(); apply(); }
      if (event.key === 'Escape') { event.preventDefault(); sync(); }
    });
    syncControl(input, sync);
  }

  function setupKeySequence(input) {
    input.readOnly = true;
    let previous = input.value;
    input.addEventListener('focus', () => { previous = input.value; });
    input.addEventListener('keydown', event => {
      if (event.key === 'Tab' || event.isComposing || event.keyCode === 229) return;
      event.preventDefault();
      if (event.repeat || ['Control', 'Shift', 'Alt', 'Meta', 'AltGraph', 'Process', 'Dead', 'Unidentified'].includes(event.key)) return;
      let value;
      if (event.key === 'Escape') value = previous;
      else if (['Backspace', 'Delete'].includes(event.key)) value = '';
      else {
        const key = event.key === ' ' ? 'Space' : event.key === '+' ? 'Plus'
          : event.key.length === 1 ? event.key.toUpperCase() : event.key;
        value = [event.ctrlKey && 'Ctrl', event.altKey && 'Alt', event.shiftKey && 'Shift', event.metaKey && 'Meta', key]
          .filter(Boolean).join('+');
      }
      if (value !== input.value) {
        input.value = value;
        commit(input);
      }
    });
  }

  function setupDropZone(zone) {
    const input = zone.querySelector('input[type="file"]');
    if (!input) return false;
    const t = localText(zone);
    const report = element('span', 'ae-drop-report');
    report.setAttribute('role', 'status');
    const clear = button(t('清除', 'Clear'));
    clear.classList.add('ae-btn-sm', 'ae-btn-ghost');
    zone.append(report, clear);
    function sync() {
      const files = Array.from(input.files);
      report.textContent = files.map(file => file.name).join(' · ');
      report.hidden = clear.hidden = !files.length;
      report.removeAttribute('data-error');
      clear.disabled = input.disabled;
    }
    function reject(message) {
      report.hidden = false;
      report.dataset.error = '';
      report.textContent = message;
      zone.dispatchEvent(new CustomEvent('ae-file-reject', {bubbles: true, detail: {message}}));
    }
    function accepts(file) {
      const rules = input.accept.toLowerCase().split(',').map(rule => rule.trim()).filter(Boolean);
      return !rules.length || rules.some(rule => {
        if (rule.startsWith('.')) return file.name.toLowerCase().endsWith(rule);
        if (rule.endsWith('/*')) return file.type.startsWith(rule.slice(0, -1));
        return file.type === rule;
      });
    }
    function validate(files) {
      if (!input.multiple && files.length > 1) return t('请一次选择一个文件', 'Choose only one file');
      if (!files.every(accepts)) return t('不支持该文件类型', 'Unsupported file type');
    }
    clear.addEventListener('click', () => {
      input.value = '';
      commit(input);
      input.focus();
    });
    syncControl(input, sync);
    input.addEventListener('change', () => {
      const error = validate(Array.from(input.files));
      if (error) {
        input.value = '';
        sync();
        reject(error);
      }
    });
    zone.addEventListener('dragover', event => {
      if (!event.dataTransfer.types.includes('Files')) return;
      event.preventDefault();
      event.dataTransfer.dropEffect = enabled(input) ? 'copy' : 'none';
      zone.toggleAttribute('data-dragging', enabled(input));
    });
    zone.addEventListener('dragleave', event => {
      if (!zone.contains(event.relatedTarget)) zone.removeAttribute('data-dragging');
    });
    zone.addEventListener('drop', event => {
      event.preventDefault();
      zone.removeAttribute('data-dragging');
      if (!enabled(input)) return;
      const files = Array.from(event.dataTransfer.files);
      if (!files.length) return;
      const error = validate(files);
      if (error) return reject(error);
      input.files = event.dataTransfer.files;
      commit(input);
    });
  }

  function setupCombo(select) {
    const t = localText(select);
    const multiple = select.multiple;
    const box = element('div', 'ae-combo ae-input');
    const input = element('input', 'ae-combo-search');
    const chips = element('span', 'ae-combo-chips');
    const list = element('div', 'ae-combo-options');
    const label = select.getAttribute('aria-label') || select.labels[0]?.textContent.trim() || t('选择', 'Select');
    const placeholder = select.dataset.aePlaceholder || t('搜索选项…', 'Search…');
    select.before(box);
    box.append(select, chips, input, list);
    select.classList.add('ae-combo-native');
    select.tabIndex = -1;
    select.setAttribute('aria-hidden', 'true');
    select.addEventListener('focus', () => input.focus());
    input.autocomplete = 'off';
    input.setAttribute('role', 'combobox');
    input.setAttribute('aria-autocomplete', 'list');
    input.setAttribute('aria-controls', ensureId(list));
    input.setAttribute('aria-expanded', 'false');
    input.setAttribute('aria-label', label);
    for (const attr of ['aria-labelledby', 'aria-describedby']) {
      if (select.hasAttribute(attr)) input.setAttribute(attr, select.getAttribute(attr));
    }
    list.setAttribute('role', 'listbox');
    list.setAttribute('aria-label', label);
    if (multiple) list.setAttribute('aria-multiselectable', 'true');
    let matches = [];
    let active = -1;
    let filter = '';
    const layer = floating(box, list, {
      matchWidth: true,
      onClose() {
        input.setAttribute('aria-expanded', 'false');
        input.removeAttribute('aria-activedescendant');
        filter = '';
        sync();
      }
    });

    function highlight(index) {
      list.querySelector('[data-active]')?.removeAttribute('data-active');
      active = index;
      const item = matches[active]?.item;
      if (!item) return input.removeAttribute('aria-activedescendant');
      item.dataset.active = '';
      input.setAttribute('aria-activedescendant', item.id);
      if (layer.visible) {
        if (item.offsetTop < list.scrollTop) list.scrollTop = item.offsetTop;
        if (item.offsetTop + item.offsetHeight > list.scrollTop + list.clientHeight) {
          list.scrollTop = item.offsetTop + item.offsetHeight - list.clientHeight;
        }
      }
    }
    function render() {
      matches = [];
      const fragment = document.createDocumentFragment();
      const term = filter.trim().toLowerCase();
      for (const option of select.options) {
        if (option.hidden || !option.label.toLowerCase().includes(term)) continue;
        const item = element('div', 'ae-combo-option ae-radius-control', option.label);
        item.setAttribute('role', 'option');
        item.setAttribute('aria-selected', String(option.selected));
        item.id = list.id + '-' + option.index;
        item.dataset.index = option.index;
        if (option.matches(':disabled')) item.setAttribute('aria-disabled', 'true');
        else matches.push({option, item});
        fragment.append(item);
      }
      if (!fragment.childElementCount) fragment.append(element('div', 'ae-combo-empty', t('没有匹配项', 'No matches')));
      list.replaceChildren(fragment);
      if (!layer.visible) layer.open();
      if (!layer.visible) return;
      input.setAttribute('aria-expanded', 'true');
      const index = matches.findIndex(row => row.option.selected);
      highlight(matches.length ? Math.max(0, index) : -1);
    }
    function toggle(option) {
      if (!option || option.matches(':disabled') || select.matches(':disabled')) return;
      const changed = multiple || !option.selected;
      option.selected = multiple ? !option.selected : true;
      filter = '';
      if (!multiple) layer.close();
      input.focus({preventScroll: true});
      if (changed) commit(select);
      if (multiple && layer.visible) highlight(matches.findIndex(row => row.option === option));
    }
    function sync() {
      input.disabled = select.disabled;
      input.setAttribute('aria-required', String(select.required));
      input.setAttribute('aria-invalid', String(select.matches(':user-invalid') || select.getAttribute('aria-invalid') === 'true'));
      if (input.disabled && layer.visible) return layer.close();
      const selected = [...select.selectedOptions];
      const value = multiple ? '' : selected[0]?.label || '';
      input.value = layer.visible ? filter : value;
      input.placeholder = layer.visible && value ? value : placeholder;
      chips.replaceChildren();
      if (multiple) {
        for (const option of selected) {
          const chip = element('button', 'ae-combo-chip ae-radius-control', option.label);
          chip.type = 'button';
          chip.disabled = input.disabled || option.matches(':disabled');
          chip.setAttribute('aria-label', t('移除 ', 'Remove ') + option.label);
          chip.addEventListener('click', () => toggle(option));
          chips.append(chip);
        }
      }
      if (layer.visible) render();
    }
    function open() {
      if (input.disabled || layer.visible) return;
      input.focus({preventScroll: true});
      render();
      if (layer.visible) {
        input.placeholder = input.value || placeholder;
        input.value = filter;
      }
    }
    box.addEventListener('click', event => {
      if (event.target === box || event.target === input) open();
    });
    list.addEventListener('pointerdown', event => { if (event.pointerType === 'mouse') event.preventDefault(); });
    list.addEventListener('click', event => {
      const item = event.target.closest('[data-index]');
      if (item) toggle(select.options[item.dataset.index]);
    });
    input.addEventListener('focus', () => input.select());
    input.addEventListener('input', event => {
      event.stopPropagation();
      filter = input.value;
      render();
    });
    input.addEventListener('change', event => event.stopPropagation());
    input.addEventListener('keydown', event => {
      if (event.isComposing || event.ctrlKey || event.metaKey) return;
      const key = event.key;
      if (key === 'Backspace' && multiple && !input.value) {
        const last = [...select.selectedOptions].reverse().find(option => !option.matches(':disabled'));
        if (last) toggle(last);
        return;
      }
      if (key === 'Tab') { layer.close(); return; }
      if (key === 'ArrowDown' || key === 'ArrowUp') {
        event.preventDefault();
        if (!layer.visible) return open();
        if (matches.length) highlight((active + (key === 'ArrowDown' ? 1 : -1) + matches.length) % matches.length);
      } else if (layer.visible && key === 'Enter') {
        event.preventDefault();
        toggle(matches[active]?.option);
      } else if (layer.visible && matches.length && ['Home', 'End'].includes(key)) {
        event.preventDefault();
        highlight(key === 'Home' ? 0 : matches.length - 1);
      }
    });
    select.addEventListener('invalid', () => input.setAttribute('aria-invalid', 'true'));
    syncControl(select, sync);
  }

  function setupNumber(input) {
    const t = localText(input);
    const group = element('div', 'ae-number');
    const minus = button('−');
    const plus = button('+');
    minus.setAttribute('aria-label', t('减少', 'Decrease'));
    plus.setAttribute('aria-label', t('增加', 'Increase'));
    input.before(group);
    input.classList.add('ae-input');
    group.append(minus, input, plus);
    // Use native stepping on a copy so a partial final step also disables the button.
    function candidate(action) {
      const probe = input.cloneNode();
      const up = action === plus;
      if (probe.step === 'any') {
        probe.valueAsNumber = Number(input.value) + (up ? 1 : -1);
        if (probe.validity.rangeOverflow) probe.value = input.max;
        if (probe.validity.rangeUnderflow) probe.value = input.min;
      } else if (up) probe.stepUp();
      else probe.stepDown();
      return probe.value;
    }
    for (const action of [minus, plus]) {
      action.classList.add('ae-btn-icon');
      action.addEventListener('click', () => {
        if (input.readOnly || input.matches(':disabled')) return;
        const next = candidate(action);
        if (input.value === next) return;
        input.value = next;
        commit(input);
      });
    }
    syncControl(input, () => {
      for (const action of [minus, plus]) {
        action.disabled = input.readOnly || input.disabled || candidate(action) === input.value;
      }
    });
  }

  function setupPicker(input) {
    const date = input.type === 'date';
    if (!date && input.type !== 'time') return;
    const t = localText(input);
    const group = element('div', 'ae-picker');
    const panel = element('div', date ? 'ae-calendar' : 'ae-clock');
    const trigger = button();
    const label = date ? t('选择日期', 'Choose date') : t('选择时间', 'Choose time');
    trigger.classList.add('ae-btn-icon');
    trigger.setAttribute('aria-label', label);
    panel.setAttribute('aria-label', label);
    const icon = svg('svg', {viewBox: '0 0 24 24', width: 19, height: 19, fill: 'none', stroke: 'currentColor',
      'stroke-width': 1.7, 'stroke-linecap': 'round', 'stroke-linejoin': 'round', 'aria-hidden': 'true'});
    icon.append(svg('path', {d: date ? 'M4 5h16v16H4zM8 3v4m8-4v4M4 10h16' :
      'M12 7v5l3 2M21 12a9 9 0 1 1-18 0 9 9 0 1 1 18 0'}));
    trigger.append(icon);
    input.before(group);
    input.classList.add('ae-input');
    group.append(input, trigger, panel);
    function choose(value) {
      const previous = input.value;
      layer.close(true);
      if (input.matches(':disabled') || input.readOnly) return;
      input.value = value;
      if (previous !== input.value) commit(input);
    }
    const layer = bindPanel(trigger, panel, () => {
      panel.replaceChildren();
      const clear = button(t('清空', 'Clear'));
      clear.classList.add('ae-btn-sm', 'ae-btn-ghost');
      clear.addEventListener('click', () => choose(''));
      // Delegate min, max and step calculations to the same native input type.
      const probe = input.cloneNode();
      probe.removeAttribute('id');
      if (date) calendar(input, panel, probe, clear, choose);
      else clock(input, panel, probe, clear, choose);
    });
    syncControl(input, () => {
      trigger.disabled = input.disabled || input.readOnly;
      if (layer.visible) layer.close();
    });
  }

  function calendar(input, panel, probe, clear, choose) {
    const t = localText(input);
    const now = new Date();
    const day = 86400000;
    const today = Date.UTC(now.getFullYear(), now.getMonth(), now.getDate());
    const iso = stamp => new Date(stamp).toISOString().slice(0, 10);
    function bound(raw, fallback) {
      probe.value = raw;
      return probe.value && probe.value.length === 10 ? probe.valueAsNumber : Date.parse(fallback);
    }
    const min = bound(input.min, '0001-01-01');
    const max = Math.max(min, bound(input.max, '9999-12-31'));
    const clamp = stamp => Math.min(max, Math.max(min, stamp));
    const head = element('div', 'ae-picker-row');
    const title = element('strong');
    title.setAttribute('aria-live', 'polite');
    const back = button('‹');
    const next = button('›');
    back.setAttribute('aria-label', t('上个月', 'Previous month'));
    next.setAttribute('aria-label', t('下个月', 'Next month'));
    for (const control of [back, next]) control.classList.add('ae-btn-sm', 'ae-btn-icon', 'ae-btn-ghost');
    head.append(back, title, next);
    const days = element('div', 'ae-calendar-days');
    const foot = element('div', 'ae-picker-row');
    const jump = button(t('今天', 'Today'));
    jump.classList.add('ae-btn-sm', 'ae-btn-soft');
    probe.value = iso(today);
    jump.disabled = !probe.validity.valid;
    jump.addEventListener('click', () => choose(iso(today)));
    foot.append(clear, jump);
    panel.append(head, days, foot);
    let cursor = clamp(Number.isFinite(input.valueAsNumber) ? input.valueAsNumber : today);
    function shift(delta) {
      const month = new Date(cursor);
      const number = month.getUTCDate();
      month.setUTCMonth(month.getUTCMonth() + delta, 1);
      const end = new Date(month);
      end.setUTCMonth(end.getUTCMonth() + 1, 0);
      return clamp(Math.min(month.getTime() + (number - 1) * day, end.getTime()));
    }
    function draw(stamp, focus) {
      cursor = clamp(stamp);
      const month = new Date(cursor);
      const first = month.setUTCDate(1);
      const start = (month.getUTCDay() + 6) % 7;
      const end = month.setUTCMonth(month.getUTCMonth() + 1);
      title.textContent = new Date(first).toLocaleDateString(t('zh-CN', 'en'), {timeZone: 'UTC', year: 'numeric', month: 'long'});
      back.disabled = first <= min;
      next.disabled = end > max;
      days.replaceChildren();
      for (const text of t('一 二 三 四 五 六 日', 'Mo Tu We Th Fr Sa Su').split(' ')) days.append(element('span', '', text));
      for (let time = first; time < end; time += day) {
        const date = iso(time);
        const item = button((time - first) / day + 1);
        item.className = 'ae-day ae-radius-control';
        if (time === first) item.style.gridColumnStart = start + 1;
        item.setAttribute('aria-label', date);
        item.setAttribute('aria-pressed', String(input.value === date));
        if (time === today) item.setAttribute('aria-current', 'date');
        item.tabIndex = time === cursor ? 0 : -1;
        probe.value = date;
        if (!probe.validity.valid) item.setAttribute('aria-disabled', 'true');
        item.addEventListener('click', () => { if (enabled(item)) choose(date); });
        days.append(item);
      }
      if (focus) days.querySelector('[tabindex="0"]').focus();
    }
    back.addEventListener('click', () => draw(shift(-1), false));
    next.addEventListener('click', () => draw(shift(1), false));
    days.addEventListener('keydown', event => {
      const offset = (new Date(cursor).getUTCDay() + 6) % 7;
      const delta = {ArrowLeft: -1, ArrowRight: 1, ArrowDown: 7, ArrowUp: -7, Home: -offset, End: 6 - offset};
      const key = event.key;
      if (Object.hasOwn(delta, key)) draw(cursor + delta[key] * day, true);
      else if (key === 'PageUp' || key === 'PageDown') draw(shift(key === 'PageUp' ? -1 : 1), true);
      else return;
      event.preventDefault();
    });
    draw(cursor, false);
  }

  function clock(input, panel, probe, clear, choose) {
    const t = localText(input);
    const fields = element('div', 'ae-picker-row');
    const foot = element('div', 'ae-picker-row');
    const hint = element('div', 'ae-clock-hint');
    hint.setAttribute('role', 'status');
    const apply = button(t('确定', 'Apply'));
    apply.classList.add('ae-btn-primary', 'ae-btn-sm');
    probe.value = input.min;
    const parts = (input.value || probe.value || '00:00').split(':');
    const labels = [t('时', 'Hour'), t('分', 'Minute')];
    if (parts.length === 3 || (input.step && Number(input.step) % 60)) labels.push(t('秒', 'Second'));
    const selects = labels.map((label, index) => {
      const select = element('select', 'ae-select');
      select.setAttribute('aria-label', label);
      if (!index) select.tabIndex = 0;
      for (let i = 0; i < (index ? 60 : 24); i++) select.add(new Option(String(i).padStart(2, '0')));
      select.selectedIndex = Math.floor(Number(parts[index] || 0));
      if (index) fields.append(':');
      fields.append(select);
      return select;
    });
    function check() {
      probe.value = selects.map(select => select.value).join(':');
      apply.disabled = !probe.validity.valid;
      hint.textContent = probe.validationMessage;
    }
    fields.addEventListener('change', event => { event.stopPropagation(); check(); });
    fields.addEventListener('input', event => event.stopPropagation());
    apply.addEventListener('click', () => choose(probe.value));
    foot.append(clear, apply);
    panel.append(fields, hint, foot);
    check();
  }

  function setupPagination(nav) {
    const t = localText(nav);
    if (!nav.hasAttribute('aria-label') && !nav.hasAttribute('aria-labelledby')) nav.setAttribute('aria-label', t('分页', 'Pagination'));
    const positive = raw => Number.isSafeInteger(+raw) && +raw > 0 ? +raw : 1;
    function draw() {
      const pages = positive(nav.dataset.aePages);
      const current = Math.min(pages, positive(nav.dataset.aePage));
      if (nav.dataset.aePage !== String(current)) nav.dataset.aePage = current;
      const focused = nav.contains(document.activeElement);
      nav.replaceChildren();
      function add(page, text, label) {
        const target = button(text);
        target.classList.add('ae-btn-sm', page === current ? 'ae-btn-primary' : 'ae-btn-ghost');
        target.dataset.page = page;
        target.setAttribute('aria-label', label);
        target.disabled = page < 1 || page > pages;
        if (page === current) {
          target.setAttribute('aria-current', 'page');
          target.dataset.total = pages;
        }
        nav.append(target);
      }
      add(current - 1, '‹', t('上一页', 'Previous page'));
      let last = 0;
      // Bound the number of buttons even for very large result sets.
      const numbers = pages <= 7 ? Array.from({length: pages}, (_, i) => i + 1)
        : current <= 4 ? [1, 2, 3, 4, 5, pages]
        : current >= pages - 3 ? [1, pages - 4, pages - 3, pages - 2, pages - 1, pages]
        : [1, current - 1, current, current + 1, pages];
      for (const page of numbers) {
        if (page - last > 1) nav.append(element('span', '', '…'));
        add(page, page, t('第 ' + page + ' 页', 'Page ' + page));
        last = page;
      }
      add(current + 1, '›', t('下一页', 'Next page'));
      if (focused) nav.querySelector('[aria-current]').focus({preventScroll: true});
    }
    const observer = new MutationObserver(draw);
    nav.addEventListener('click', event => {
      const target = event.target.closest('button[data-page]');
      if (!target || target.disabled || target.dataset.page === nav.dataset.aePage) return;
      nav.dataset.aePage = target.dataset.page;
      draw();
      observer.takeRecords();
      nav.dispatchEvent(new Event('change', {bubbles: true}));
    });
    draw();
    observer.observe(nav, {attributes: true, attributeFilter: ['data-ae-page', 'data-ae-pages']});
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


  let pathListSequence = 0;
  const pathListTextKeys = [
    'label', 'placeholder', 'addLabel', 'listLabel', 'editLabel', 'removeLabel',
    'saveLabel', 'cancelLabel', 'emptyTitle', 'emptyDescription', 'emptyError'
  ];

  function pathListItems(value) {
    if (value == null) return [];
    if (!Array.isArray(value) || value.some(item => typeof item !== 'string')) {
      throw new TypeError('Path list items must be an array of strings');
    }
    return value.map(item => item.trim()).filter(Boolean);
  }

  function pathListConfig(input, defaults) {
    if (input == null) return { ...defaults, items: defaults.items.slice() };
    if (typeof input !== 'object' || Array.isArray(input)) {
      throw new TypeError('Path list options must be an object');
    }
    const next = { ...defaults, items: defaults.items.slice() };
    if ('items' in input) next.items = pathListItems(input.items);
    if ('disabled' in input) {
      if (typeof input.disabled !== 'boolean') {
        throw new TypeError('Path list disabled must be a boolean');
      }
      next.disabled = input.disabled;
    }
    for (const key of pathListTextKeys) {
      if (!(key in input)) continue;
      if (typeof input[key] !== 'string') {
        throw new TypeError(`Path list ${key} must be a string`);
      }
      next[key] = input[key];
    }
    if ('onChange' in input) {
      if (input.onChange != null && typeof input.onChange !== 'function') {
        throw new TypeError('Path list onChange must be a function');
      }
      next.onChange = input.onChange || null;
    }
    return next;
  }

  function pathListIdBase() {
    let base;
    do {
      base = 'ae-path-editor-' + (++pathListSequence);
    } while (document.getElementById(base + '-input') || document.getElementById(base + '-label'));
    return base;
  }

  window.Aether.pathListEditor = function pathListEditor(host, options = {}) {
    if (!(host instanceof Element)) throw new TypeError('pathListEditor expects a host element');
    const t = localText(host);
    const defaults = {
      label: t('路径', 'Paths'),
      placeholder: t('输入目录或文件路径', 'Enter a folder or file path'),
      addLabel: t('添加', 'Add'),
      listLabel: t('路径列表', 'Path list'),
      editLabel: t('编辑', 'Edit'),
      removeLabel: t('移除', 'Remove'),
      saveLabel: t('保存', 'Save'),
      cancelLabel: t('取消', 'Cancel'),
      emptyTitle: t('还没有路径', 'No paths yet'),
      emptyDescription: t('输入目录或文件路径后点击「添加」。', 'Enter a folder or file path, then choose Add.'),
      emptyError: t('请输入路径。', 'Enter a path first.'),
      items: [],
      disabled: false,
      onChange: null
    };
    let config = pathListConfig(options, defaults);
    const state = { items: config.items.slice(), disabled: config.disabled, editing: null };
    let destroyed = false;
    const timers = new Set();
    const controller = typeof AbortController === 'function' ? new AbortController() : null;
    const listen = (target, type, handler, opts) => {
      if (controller) target.addEventListener(type, handler, { ...opts, signal: controller.signal });
      else target.addEventListener(type, handler, opts);
    };

    const hadClass = host.classList.contains('ae-path-editor');
    const hadDisabledAttr = host.hasAttribute('aria-disabled');
    const originalDisabledValue = hadDisabledAttr ? host.getAttribute('aria-disabled') : null;
    host.classList.add('ae-path-editor');
    const addedAttributes = [];

    const baseId = pathListIdBase();
    const header = element('div', 'ae-path-editor-header');
    const label = element('label', 'ae-path-editor-label', config.label);
    label.id = baseId + '-label';
    label.htmlFor = baseId + '-input';
    const count = element('span', 'ae-path-editor-count');
    count.setAttribute('aria-hidden', 'true');
    header.append(label, count);

    const adder = element('div', 'ae-path-editor-adder');
    const input = element('input', 'ae-input ae-path-editor-input');
    input.type = 'text';
    input.id = baseId + '-input';
    input.autocomplete = 'off';
    input.spellcheck = false;
    input.placeholder = config.placeholder;
    const error = element('p', 'ae-path-editor-error');
    error.id = baseId + '-error';
    error.hidden = true;
    input.setAttribute('aria-describedby', error.id);
    const addButton = button(config.addLabel);
    addButton.classList.add('ae-btn-primary', 'ae-path-editor-add');
    adder.append(input, addButton);

    const list = element('ul', 'ae-path-editor-list');
    list.setAttribute('aria-label', config.listLabel);
    const empty = element('div', 'ae-path-editor-empty');
    const emptyTitle = element('p', 'ae-path-editor-empty-title', config.emptyTitle);
    const emptyDescription = element('p', 'ae-path-editor-empty-description', config.emptyDescription);
    empty.append(emptyTitle, emptyDescription);
    const status = element('div', 'ae-path-editor-status ae-sr-only');
    status.setAttribute('role', 'status');
    status.setAttribute('aria-live', 'polite');
    status.setAttribute('aria-atomic', 'true');

    if (!host.hasAttribute('role')) {
      host.setAttribute('role', 'group');
      addedAttributes.push('role');
    }
    if (!host.hasAttribute('aria-label') && !host.hasAttribute('aria-labelledby')) {
      host.setAttribute('aria-labelledby', label.id);
      addedAttributes.push('aria-labelledby');
    }
    host.replaceChildren(header, adder, error, list, empty, status);

    function activeRows() {
      return Array.from(list.children).filter(row =>
        row.classList.contains('ae-path-editor-row') &&
        !row.classList.contains('ae-path-editor-row-leaving'));
    }

    function setStatus(message) {
      if (!destroyed) status.textContent = message;
    }

    function notify() {
      if (typeof config.onChange === 'function') config.onChange(state.items.slice());
    }

    function formatCount() {
      const total = state.items.length;
      return total === 1 ? t('1 项', '1 item') : t(total + ' 项', total + ' items');
    }

    function updateMeta() {
      const rows = activeRows();
      rows.forEach((row, index) => {
        const number = row.querySelector('.ae-path-editor-index');
        if (number) number.textContent = String(index + 1);
      });
      count.textContent = formatCount();
      const leaving = list.querySelector('.ae-path-editor-row-leaving') != null;
      empty.hidden = state.items.length > 0 || leaving;
      list.hidden = rows.length === 0 && !leaving;
    }

    let errorTimer = null;

    function showInputError(message) {
      if (errorTimer != null) {
        window.clearTimeout(errorTimer);
        errorTimer = null;
      }
      error.textContent = message;
      error.hidden = false;
      input.setAttribute('aria-invalid', 'true');
      void error.offsetWidth;
      error.classList.add('ae-path-editor-error-visible');
    }

    function clearInputError() {
      if (error.hidden && !error.classList.contains('ae-path-editor-error-visible')) return;
      input.removeAttribute('aria-invalid');
      error.classList.remove('ae-path-editor-error-visible');
      if (errorTimer != null) {
        window.clearTimeout(errorTimer);
        errorTimer = null;
      }
      const duration = cssMilliseconds(host, '--ae-fast', 140);
      if (duration <= 0 || error.hidden) {
        error.hidden = true;
        error.textContent = '';
        return;
      }
      errorTimer = window.setTimeout(() => {
        errorTimer = null;
        if (destroyed || error.classList.contains('ae-path-editor-error-visible')) return;
        error.hidden = true;
        error.textContent = '';
      }, duration);
    }

    function indexNode(index) {
      const node = element('span', 'ae-path-editor-index', String(index + 1));
      node.setAttribute('aria-hidden', 'true');
      return node;
    }

    function fillRowView(row, value, index) {
      row.classList.remove('ae-path-editor-row-editing');
      row.replaceChildren();
      const valueNode = element('span', 'ae-path-editor-value', value);
      valueNode.dir = 'auto';
      const actions = element('div', 'ae-path-editor-actions');
      const edit = button(config.editLabel);
      edit.classList.add('ae-btn-sm', 'ae-btn-ghost', 'ae-path-editor-edit');
      edit.setAttribute('aria-label', `${config.editLabel} ${value}`);
      const remove = button(config.removeLabel);
      remove.classList.add('ae-btn-sm', 'ae-btn-ghost', 'ae-path-editor-remove');
      remove.setAttribute('aria-label', `${config.removeLabel} ${value}`);
      edit.disabled = remove.disabled = state.disabled;
      actions.append(edit, remove);
      row.append(indexNode(index), valueNode, actions);
    }

    function fillRowEdit(row, value, index) {
      row.classList.add('ae-path-editor-row-editing');
      row.replaceChildren();
      const editInput = element('input', 'ae-input ae-path-editor-edit-input');
      editInput.type = 'text';
      editInput.value = value;
      editInput.autocomplete = 'off';
      editInput.spellcheck = false;
      editInput.dir = 'auto';
      editInput.setAttribute('aria-label', `${config.editLabel} ${value}`);
      const actions = element('div', 'ae-path-editor-actions');
      const save = button(config.saveLabel);
      save.classList.add('ae-btn-sm', 'ae-btn-primary', 'ae-path-editor-save');
      save.setAttribute('aria-label', `${config.saveLabel} ${value}`);
      const cancel = button(config.cancelLabel);
      cancel.classList.add('ae-btn-sm', 'ae-btn-ghost', 'ae-path-editor-cancel');
      actions.append(save, cancel);
      row.append(indexNode(index), editInput, actions);
    }

    function buildRow(value, index, isNew) {
      const row = element('li', 'ae-path-editor-row');
      if (isNew) row.classList.add('ae-path-editor-row-new');
      fillRowView(row, value, index);
      return row;
    }

    function commitEdit({ focus = true } = {}) {
      if (state.editing == null) return true;
      const index = state.editing;
      const row = activeRows()[index];
      if (!row) { state.editing = null; return true; }
      const editInput = row.querySelector('.ae-path-editor-edit-input');
      if (!editInput) { state.editing = null; return true; }
      const nextValue = editInput.value.trim();
      if (!nextValue) {
        editInput.setAttribute('aria-invalid', 'true');
        if (focus) editInput.focus({ preventScroll: true });
        setStatus(config.emptyError);
        return false;
      }
      const previous = state.items[index];
      state.editing = null;
      state.items[index] = nextValue;
      fillRowView(row, nextValue, index);
      updateMeta();
      if (focus) {
        const editButton = row.querySelector('.ae-path-editor-edit');
        if (editButton) editButton.focus({ preventScroll: true });
      }
      if (nextValue !== previous) {
        setStatus(t('已更新', 'Updated') + ' ' + nextValue);
        notify();
      }
      return true;
    }

    function cancelEdit({ focus = true } = {}) {
      if (state.editing == null) return;
      const index = state.editing;
      const row = activeRows()[index];
      state.editing = null;
      if (!row) return;
      fillRowView(row, state.items[index], index);
      updateMeta();
      if (focus) {
        const editButton = row.querySelector('.ae-path-editor-edit');
        if (editButton) editButton.focus({ preventScroll: true });
      }
    }

    function settleEdit() {
      if (state.editing == null) return;
      if (!commitEdit({ focus: false })) cancelEdit({ focus: false });
    }

    function startEdit(index) {
      if (state.disabled || index < 0 || index >= state.items.length) return;
      if (state.editing === index) return;
      if (state.editing != null && !commitEdit({ focus: true })) return;
      const row = activeRows()[index];
      if (!row) return;
      state.editing = index;
      fillRowEdit(row, state.items[index], index);
      const editInput = row.querySelector('.ae-path-editor-edit-input');
      if (editInput) {
        editInput.focus({ preventScroll: true });
        editInput.select();
      }
    }

    function pushValue(raw) {
      const value = String(raw == null ? '' : raw).trim();
      if (!value) return null;
      state.items.push(value);
      list.append(buildRow(value, state.items.length - 1, true));
      updateMeta();
      return value;
    }

    function handleAdd() {
      if (state.disabled) return;
      if (state.editing != null) settleEdit();
      const value = pushValue(input.value);
      if (!value) {
        showInputError(config.emptyError);
        setStatus(config.emptyError);
        input.focus({ preventScroll: true });
        return;
      }
      clearInputError();
      input.value = '';
      input.focus({ preventScroll: true });
      setStatus(t('已添加', 'Added') + ' ' + value);
      notify();
    }

    function add(value) {
      if (destroyed) return false;
      const added = pushValue(value);
      if (!added) return false;
      notify();
      return true;
    }

    function removeAt(index, { user = false } = {}) {
      if (!Number.isInteger(index) || index < 0 || index >= state.items.length) return false;
      if (state.editing != null) {
        if (state.editing === index) cancelEdit({ focus: false });
        else settleEdit();
      }
      const rows = activeRows();
      const row = rows[index];
      if (!row) return false;
      const value = state.items[index];
      const neighbor = rows[index + 1] || rows[index - 1] || null;
      const focusTarget = user && !state.disabled && neighbor
        ? neighbor.querySelector('.ae-path-editor-remove')
        : null;
      state.items.splice(index, 1);
      row.classList.add('ae-path-editor-row-leaving');
      row.setAttribute('aria-hidden', 'true');
      row.querySelectorAll('button, input').forEach(control => {
        control.disabled = true;
        control.tabIndex = -1;
      });
      let timer = null;
      const finish = () => {
        if (timer != null) timers.delete(timer);
        if (row.isConnected) row.remove();
        updateMeta();
      };
      const duration = cssMilliseconds(host, '--ae-slow', 220);
      if (duration <= 0) finish();
      else {
        timer = window.setTimeout(finish, duration);
        timers.add(timer);
      }
      updateMeta();
      if (user) {
        if (focusTarget && focusTarget.isConnected && !focusTarget.disabled) {
          focusTarget.focus({ preventScroll: true });
        } else if (!state.disabled) {
          input.focus({ preventScroll: true });
        }
        setStatus(t('已移除', 'Removed') + ' ' + value);
        notify();
      }
      return true;
    }

    function remove(index) {
      if (destroyed) return false;
      const removed = removeAt(index, { user: false });
      if (removed) notify();
      return removed;
    }

    function renderList() {
      for (const timer of timers) window.clearTimeout(timer);
      timers.clear();
      state.editing = null;
      list.replaceChildren(...state.items.map((value, index) => buildRow(value, index, false)));
      updateMeta();
    }

    function setItems(items) {
      if (destroyed) return;
      const nextItems = pathListItems(items);
      if (state.editing != null) cancelEdit({ focus: false });
      state.items = nextItems;
      renderList();
      notify();
    }

    function applyDisabled() {
      const disabled = state.disabled;
      input.disabled = disabled;
      addButton.disabled = disabled;
      if (disabled) {
        host.setAttribute('aria-disabled', 'true');
      } else if (hadDisabledAttr) {
        host.setAttribute('aria-disabled', originalDisabledValue);
      } else {
        host.removeAttribute('aria-disabled');
      }
      activeRows().forEach(row => {
        row.querySelectorAll('button, input').forEach(control => { control.disabled = disabled; });
      });
    }

    function setDisabled(value) {
      const next = Boolean(value);
      if (next === state.disabled) {
        applyDisabled();
        return;
      }
      if (next && state.editing != null) cancelEdit({ focus: false });
      state.disabled = next;
      config.disabled = next;
      applyDisabled();
    }

    function update(patch) {
      if (!patch || typeof patch !== 'object' || Array.isArray(patch)) {
        throw new TypeError('Path list updates must be an object');
      }
      const itemsChanged = 'items' in patch;
      const textsChanged = pathListTextKeys.some(key => key in patch);
      const disabledChanged = 'disabled' in patch;
      const next = pathListConfig(patch, { ...config, items: state.items.slice() });
      config = next;
      label.textContent = config.label;
      input.placeholder = config.placeholder;
      addButton.textContent = config.addLabel;
      list.setAttribute('aria-label', config.listLabel);
      emptyTitle.textContent = config.emptyTitle;
      emptyDescription.textContent = config.emptyDescription;
      if (disabledChanged) setDisabled(config.disabled);
      if (itemsChanged) {
        if (state.editing != null) cancelEdit({ focus: false });
        state.items = config.items.slice();
        renderList();
        notify();
      } else if (textsChanged) {
        if (state.editing != null) settleEdit();
        renderList();
      }
    }

    function destroy() {
      if (destroyed) return;
      destroyed = true;
      if (controller) controller.abort();
      for (const timer of timers) window.clearTimeout(timer);
      timers.clear();
      if (errorTimer != null) {
        window.clearTimeout(errorTimer);
        errorTimer = null;
      }
      state.editing = null;
      host.replaceChildren();
      if (!hadClass) host.classList.remove('ae-path-editor');
      for (const name of addedAttributes) host.removeAttribute(name);
      addedAttributes.length = 0;
      if (hadDisabledAttr) host.setAttribute('aria-disabled', originalDisabledValue);
      else host.removeAttribute('aria-disabled');
    }

    listen(input, 'input', clearInputError);
    listen(input, 'keydown', event => {
      if (event.key !== 'Enter' || event.isComposing || event.keyCode === 229) return;
      event.preventDefault();
      handleAdd();
    });
    listen(addButton, 'click', () => handleAdd());
    listen(list, 'click', event => {
      if (state.disabled) return;
      const target = event.target instanceof Element ? event.target : null;
      const control = target ? target.closest('button') : null;
      if (!control || !list.contains(control)) return;
      const row = control.closest('.ae-path-editor-row');
      if (!row || row.classList.contains('ae-path-editor-row-leaving')) return;
      const index = activeRows().indexOf(row);
      if (index < 0) return;
      if (control.classList.contains('ae-path-editor-edit')) {
        event.preventDefault();
        startEdit(index);
      } else if (control.classList.contains('ae-path-editor-save')) {
        event.preventDefault();
        commitEdit();
      } else if (control.classList.contains('ae-path-editor-cancel')) {
        event.preventDefault();
        cancelEdit();
      } else if (control.classList.contains('ae-path-editor-remove')) {
        event.preventDefault();
        removeAt(index, { user: true });
      }
    });
    listen(list, 'input', event => {
      const target = event.target;
      if (target instanceof Element && target.classList.contains('ae-path-editor-edit-input')) {
        target.removeAttribute('aria-invalid');
      }
    });
    listen(list, 'keydown', event => {
      if (state.disabled || event.isComposing || event.keyCode === 229) return;
      const target = event.target;
      if (!(target instanceof Element) || !target.classList.contains('ae-path-editor-edit-input')) return;
      if (event.key === 'Enter') {
        event.preventDefault();
        commitEdit();
      } else if (event.key === 'Escape') {
        event.preventDefault();
        event.stopPropagation();
        cancelEdit();
      }
    });

    applyDisabled();
    renderList();

    return {
      update,
      add,
      remove,
      getItems: () => state.items.slice(),
      setItems,
      setDisabled,
      destroy
    };
  };

  window.Aether.collectionEditor = window.Aether.pathListEditor;

  function finishReady() {
    init();
    resolveReady(window.Aether);
  }
  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', finishReady, { once: true });
  else {
    init();
    Promise.resolve().then(() => resolveReady(window.Aether));
  }
}());
