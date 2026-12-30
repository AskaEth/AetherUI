(() => {
  'use strict';
  const root = document.documentElement;
  const toggle = document.getElementById('theme');
  if (toggle) {
    const sync = () => {
      const dark = root.dataset.aeTheme === 'dark';
      toggle.title = dark ? '切换到浅色模式' : '切换到深色模式';
      toggle.setAttribute('aria-label', toggle.title);
      toggle.innerHTML = `<svg viewBox="0 0 24 24" aria-hidden="true">${dark
        ? '<circle cx="12" cy="12" r="4"/><path d="M12 2v2m0 16v2M2 12h2m16 0h2M5 5l1.5 1.5m11 11L19 19M5 19l1.5-1.5m11-11L19 5"/>'
        : '<path d="M20.8 14A9 9 0 0 1 10 3.2 9 9 0 1 0 20.8 14Z"/>'}</svg>`;
    };
    sync();
    toggle.addEventListener('click', () => {
      root.dataset.aeTheme = root.dataset.aeTheme === 'dark' ? 'light' : 'dark';
      sync();
    });
  }
  const links = document.querySelectorAll('.shell-page nav a[href^="#"]');
  if (links.length) {
    function syncNavigation() {
      for (const link of links) {
        if (link.hash === (location.hash || '#overview')) link.setAttribute('aria-current', 'page');
        else link.removeAttribute('aria-current');
      }
    }
    window.addEventListener('hashchange', syncNavigation);
    syncNavigation();
  }
  const radius = document.getElementById('radius');
  if (radius) {
    radius.value = root.dataset.aeRadius || 'default';
    radius.addEventListener('change', () => { root.dataset.aeRadius = radius.value; });
  }
})();
