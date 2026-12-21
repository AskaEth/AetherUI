(() => {
  'use strict';
  const root = document.documentElement;
  const toggle = document.getElementById('theme');
  const form = document.getElementById('preferences');
  const storage = document.getElementById('storage');
  const key = 'aether.flow.preferences';
  const spatial = document.getElementById('spatial');
  const breathe = document.getElementById('breathe');
  const scene = document.querySelector('.ae-spatial-scene');
  const defaults = {
    theme: 'light', palette: 'default', radius: 'default', density: 'comfortable', reduced: '0', goal: '120', duration: '25', notice: '1',
    spatial: '1', breathe: '0'
  };
  const values = { ...defaults };
  const options = {
    theme: ['light', 'dark'], palette: ['default', 'ice', 'blush', 'twilight', 'midnight'], radius: ['default', 'subtle', 'none'], density: ['compact', 'comfortable', 'spacious'],
    spatial: ['0', '1'], breathe: ['0', '1'],
    reduced: ['0', '1'], notice: ['0', '1'], duration: ['15', '25', '45', '60'],
    goal: Array.from({ length: 19 }, (_, i) => String(30 + i * 15))
  };

  // file:// 的存储可能按文件隔离，示例间的链接显式携带显示和计时偏好。
  function load(params) {
    for (const name in options) {
      if (options[name].includes(params.get(name))) values[name] = params.get(name);
    }
  }
  // 首次进入才消费链接参数。file:// 不能随意改写 URL，用历史项在禁用存储时保留快照。
  function restore() {
    const snapshot = history.state?.flow;
    let saved;
    try { saved = localStorage.getItem(key); } catch {}
    load(new URLSearchParams(saved || snapshot || ''));
    if (!snapshot) load(new URLSearchParams(location.search));
    apply(!snapshot);
  }

  function apply(save = true) {
    const params = new URLSearchParams(values);
    const snapshot = params.toString();
    if (history.state?.flow !== snapshot) history.replaceState({ flow: snapshot }, '');
    try {
      if (save) localStorage.setItem(key, snapshot);
    } catch {
      if (storage) storage.textContent = '浏览器已限制保存，偏好将随示例链接传递。';
    }
    for (const link of document.querySelectorAll('a[href]')) {
      const page = link.getAttribute('href').split(/[?#]/)[0];
      if (/^(dashboard|landing|settings)\.html$/.test(page)) link.setAttribute('href', `${page}?${params}`);
      else if (page === '../index.html') {
        const appearance = new URLSearchParams({theme: values.theme, palette: values.palette, radius: values.radius});
        link.search = appearance.toString();
      }
    }
    const dark = values.theme === 'dark';
    root.dataset.aeTheme = values.theme;
    root.dataset.aePalette = values.palette;
    root.dataset.aeRadius = values.radius;
    root.dataset.aeDensity = values.density;
    root.dataset.aeTransparency = values.reduced === '1' ? 'reduced' : 'normal';
    root.dataset.duration = values.duration;
    root.dataset.notice = values.notice;
    root.dataset.goal = values.goal;
    toggle.title = dark ? '切换浅色模式' : '切换深色模式';
    toggle.setAttribute('aria-label', toggle.title);
    if (toggle.dataset.aeIcon !== values.theme) {
      toggle.dataset.aeIcon = values.theme;
      const icon = dark
        ? '<circle cx="12" cy="12" r="4"/><path d="M12 2v2m0 16v2M2 12h2m16 0h2M5 5l1.5 1.5m11 11L19 19M5 19l1.5-1.5m11-11L19 5"/>'
        : '<path d="M20.8 14A9 9 0 0 1 10 3.2 9 9 0 1 0 20.8 14Z"/>';
      toggle.innerHTML = `<svg class="icon" style="width:20px;height:20px" viewBox="0 0 24 24" aria-hidden="true">${icon}</svg>`;
    }
    document.querySelectorAll('[data-goal]:not(html)').forEach(el => { el.textContent = values.goal; });
    spatial.checked = values.spatial === '1';
    breathe.checked = values.breathe === '1';
    breathe.disabled = !spatial.checked;
    scene.dataset.aeSpatial = spatial.checked ? 'on' : 'off';
    scene.dataset.aeBreathe = spatial.checked && breathe.checked ? 'on' : 'off';
    if (!form) return;
    for (const name in values) {
      const control = form.elements.namedItem(name);
      if (!control) continue;
      if (control.type === 'checkbox') {
        control.checked = values[name] === '1';
        control.setAttribute('aria-checked', String(control.checked));
      } else control.value = values[name];
    }
    document.getElementById('sessions').textContent = Math.ceil(values.goal / values.duration);
    document.getElementById('length').textContent = values.duration;
  }

  toggle.addEventListener('click', () => {
    values.theme = values.theme === 'dark' ? 'light' : 'dark';
    apply();
  });
  for (const control of [spatial, breathe]) {
    control.addEventListener('change', () => {
      values[control.id] = control.checked ? '1' : '0';
      apply();
    });
  }
  const simulate = document.getElementById('simulate');
  simulate?.addEventListener('click', () => {
    const progress = scene.querySelector('progress');
    const complete = progress.value === 75;
    progress.value = complete ? 100 : 75;
    document.getElementById('total').textContent = progress.value;
    scene.querySelector('[role="status"]').textContent = complete ? '已完成' : '专注中';
    scene.querySelector('.dial b').textContent = complete ? '00:00' : '18:42';
    scene.querySelector('.dial').style.setProperty('--remaining', complete ? '0%' : '75%');
    simulate.textContent = complete ? '重播演示' : '模拟完成一段';
  });
  if (form) {
    form.addEventListener('input', event => {
      const field = event.target;
      values[field.name] = field.type === 'checkbox' ? Number(field.checked).toString() : field.value;
      apply();
    });
    document.getElementById('defaults').addEventListener('click', () => {
      Object.assign(values, defaults);
      apply();
      Aether.toast('已恢复默认设置');
    });
  }
  function syncPreferences() {
    let saved;
    try { saved = localStorage.getItem(key); } catch { return; }
    if (!saved || saved === history.state?.flow) return;
    load(new URLSearchParams(saved));
    apply(false);
    window.dispatchEvent(new Event('flow:preferences'));
  }

  restore();
  window.addEventListener('storage', event => {
    if (event.key === key) syncPreferences();
  });
  window.addEventListener('focus', syncPreferences);
  // 后台标签的 storage 事件可能延迟，跟随链接前再核对一次。
  document.addEventListener('click', event => {
    if (event.target.closest('a[href]')) syncPreferences();
  }, true);
  window.addEventListener('pageshow', event => {
    if (event.persisted) restore();
  });
})();
