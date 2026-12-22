(() => {
  'use strict';
  const root = document.documentElement;
  const themeToggle = document.getElementById('theme');

  function setThemeIcon(dark) {
    themeToggle.dataset.aeIcon = dark ? 'dark' : 'light';
    const icon = dark
      ? '<circle cx="12" cy="12" r="4"/><path d="M12 2v2m0 16v2M2 12h2m16 0h2M5 5l1.5 1.5m11 11L19 19M5 19l1.5-1.5m11-11L19 5"/>'
      : '<path d="M20.8 14A9 9 0 0 1 10 3.2 9 9 0 1 0 20.8 14Z"/>';
    themeToggle.innerHTML = `<svg class="icon" style="width:20px;height:20px" viewBox="0 0 24 24" aria-hidden="true">${icon}</svg>`;
  }

  function applyTheme(theme) {
    root.dataset.aeTheme = theme;
    const dark = theme === 'dark';
    themeToggle.title = dark ? '切换浅色模式' : '切换深色模式';
    themeToggle.setAttribute('aria-label', themeToggle.title);
    setThemeIcon(dark);
    const themeSelect = document.getElementById('theme-select');
    if (themeSelect) themeSelect.value = theme;
  }

  themeToggle.addEventListener('click', () => {
    applyTheme(root.dataset.aeTheme === 'dark' ? 'light' : 'dark');
  });
  applyTheme(root.dataset.aeTheme === 'dark' ? 'dark' : 'light');

  const selects = [
    ['theme-select', 'aeTheme', ['light', 'dark']],
    ['palette-select', 'aePalette', ['default', 'ice', 'blush', 'twilight', 'midnight']],
    ['radius-select', 'aeRadius', ['default', 'subtle', 'none']],
    ['surface-select', 'aeSurface', ['solid', 'mica', 'frosted', 'ultra']],
    ['container-select', 'aeContainer', ['on', 'off']]
  ];
  selects.forEach(([id, key, allowed]) => {
    const select = document.getElementById(id);
    if (!select) return;
    select.value = allowed.includes(root.dataset[key]) ? root.dataset[key] : allowed[0];
    select.addEventListener('change', () => {
      if (key === 'aeTheme') applyTheme(select.value);
      else root.dataset[key] = select.value;
    });
  });

  document.addEventListener('click', event => {
    const button = event.target instanceof Element ? event.target.closest('[data-orientation-value]') : null;
    if (!button) return;
    const demo = button.closest('[data-orientation-demo]');
    if (!demo) return;
    const orientation = button.dataset.orientationValue;
    demo.querySelectorAll('[data-orientation-target]').forEach(target => {
      target.dataset.aeOrientation = orientation;
    });
    demo.querySelectorAll('[data-orientation-value]').forEach(control => {
      const active = control === button;
      control.setAttribute('aria-pressed', String(active));
      control.classList.toggle('ae-btn-primary', active);
    });
  });
})();
