/* Aether Web 0.1.0 · 经典脚本，使用 defer 加载 */
(function () {
  'use strict';

  const enabled = element => !element.matches(':disabled, [hidden], [aria-disabled="true"]');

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
    function activate(target) {
      panels.forEach((panel, tab) => {
        const selected = target === tab;
        tab.setAttribute('aria-selected', String(selected));
        tab.tabIndex = selected ? 0 : -1;
        panel.hidden = !selected;
      });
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
          dialog.close();
        } else if (event.target === dialog && event.detail) {
          const box = dialog.getBoundingClientRect();
          if (event.clientX < box.left || event.clientX > box.right ||
              event.clientY < box.top || event.clientY > box.bottom) dialog.close();
        }
      });
    });
  }

  function setupDropdown(dropdown) {
    const summary = dropdown.querySelector(':scope > summary');
    const menu = dropdown.querySelector(':scope > .ae-menu');
    if (!summary || !menu) return;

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
    function outside(event) {
      if (!dropdown.contains(event.target)) dropdown.open = false;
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
    dropdown.addEventListener('toggle', sync);
    if (dropdown.open) sync();
    menu.addEventListener('click', event => {
      const button = event.target.closest('button');
      if (button && enabled(button)) {
        dropdown.open = false;
        if (dropdown.contains(document.activeElement)) summary.focus();
      }
    });
    dropdown.addEventListener('keydown', event => {
      if (event.key === 'Escape' && dropdown.open) {
        event.preventDefault();
        dropdown.open = false;
        summary.focus();
        return;
      }
      if (!dropdown.open && !['ArrowUp', 'ArrowDown'].includes(event.key)) return;
      const target = navigationTarget(event, Array.from(menu.querySelectorAll('button')).filter(enabled), true);
      if (target) {
        event.preventDefault();
        dropdown.open = true;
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
  function toast(message) {
    const item = document.createElement('div');
    item.className = 'ae-toast';
    item.textContent = String(message);
    if (region.childElementCount >= 3) region.firstElementChild.remove();
    region.append(item);
    window.setTimeout(() => item.remove(), 4000);
  }

  function init() {
    document.body.append(region);
    document.querySelectorAll('.ae-tabs [role="tablist"]').forEach(setupTabs);
    document.querySelectorAll('details.ae-dropdown').forEach(setupDropdown);
    document.querySelectorAll('input.ae-switch[type="checkbox"]:not([role])').forEach(input => input.setAttribute('role', 'switch'));
    setupDialogs();
  }
  window.Aether = window.Aether || {};
  window.Aether.toast = toast;
  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', init, { once: true });
  else init();
}());
