(() => {
  'use strict';
  const byId = id => document.getElementById(id);
  const theme = byId('theme');
  const root = document.documentElement;
  const params = new URLSearchParams(location.search);
  const palette = params.get('palette');
  if (['default', 'ice', 'blush', 'twilight', 'midnight'].includes(palette)) root.dataset.aePalette = palette;
  const radius = byId('radius');
  function syncGalleryLinks() {
    const query = new URLSearchParams();
    if (root.dataset.aeTheme === 'dark') query.set('theme', 'dark');
    if (root.dataset.aePalette && root.dataset.aePalette !== 'default') query.set('palette', root.dataset.aePalette);
    if (root.dataset.aeRadius && root.dataset.aeRadius !== 'default') query.set('radius', root.dataset.aeRadius);
    document.querySelectorAll('a[href^="../index.html"]').forEach(link => { link.search = query.toString(); });
  }
  if (['default', 'subtle', 'none'].includes(params.get('radius'))) radius.value = params.get('radius');
  function applyRadius() {
    root.dataset.aeRadius = radius.value;
    syncGalleryLinks();
  }
  function setTheme(dark) {
    root.dataset.aeTheme = dark ? 'dark' : 'light';
    theme.title = dark ? '切换浅色模式' : '切换深色模式';
    theme.setAttribute('aria-label', theme.title);
    syncGalleryLinks();
  }
  setTheme(params.get('theme') === 'dark');
  theme.addEventListener('click', () => setTheme(root.dataset.aeTheme !== 'dark'));
  applyRadius();
  radius.addEventListener('change', applyRadius);

  const samples = {
    '搜索': [120, 135, 142, 130, 166, 205, 160, 130, 125, 152, 158, 170, 135, 114, 162, 183, 167, 144, 130, 128, 156, 148, 129, 117, 122],
    '同步': [89, 98, 110, 121, 132, 163, 134, 111, 129, 114, 106, 120, 110, 123, 142, 155, 135, 102, 83, 101, 134, 166, 145, 110, 93],
    '登录': [65, 63, 68, 65, 78, 123, 89, 82, 71, 66, 72, 81, 75, 78, 97, 128, 80, 93, 76, 60, 73, 92, 88, 78, 72],
    '请求': [342, 405, 430, 366, 476, 603, 531, 426, 446, 412, 416, 469, 392, 368, 451, 526, 486, 457, 380, 323, 427, 495, 441, 384, 351],
    '错误': [6, 7, 8, 5, 9, 25, 13, 8, 9, 6, 5, 10, 7, 5, 9, 19, 14, 11, 6, 4, 8, 13, 11, 7, 5]
  };
  const times = samples['请求'].map((_, i) => {
    const minutes = 9 * 60 + i * 5;
    return [Math.floor(minutes / 60), minutes % 60].map(n => String(n).padStart(2, '0')).join(':');
  });
  const endpoints = ['搜索', '同步', '登录'];
  const metrics = endpoints.map(name => {
    const metric = document.createElement('article');
    metric.className = 'ae-stat ae-tint-mist';
    metric.innerHTML = `<div class="ae-stat-main">
        <div class="ae-stat-header"><h2 class="ae-stat-label">${name} · P95 峰值</h2></div>
        <div class="ae-stat-value"><strong></strong> <span class="ae-stat-meta">ms</span></div>
        <div class="ae-stat-meta"><small></small></div>
      </div>
      <div class="trend ae-tint-mist"></div>`;
    byId('peaks').append(metric);
    return metric;
  });

  function example({title, unit, labels, series}) {
    const rows = series.map(({name, values}) =>
      `      { name: '${name}', values: [${values.join(', ')}] }`);
    return `<!doctype html>
<html lang="zh-CN" data-ae-theme="light" data-ae-palette="${root.dataset.aePalette || 'default'}">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>${title}</title>
<link rel="stylesheet" href="aether.css">
<link rel="stylesheet" href="aether-palettes.css">
<script src="aether.js" defer></script>
</head>
<body>
<main>
<div id="latency">本地模拟数据 · ${labels[0]} – ${labels.at(-1)}</div>
</main>
<script>
document.addEventListener('DOMContentLoaded', () => {
  Aether.chart(document.getElementById('latency'), {
    type: 'line', title: '${title}', unit: '${unit}',
    labels: ['${labels.join("', '")}'],
    series: [
${rows.join(',\n')}
    ]
  });
});
</script>
</body>
</html>`;
  }

  const charts = new Map();
  let codeCard;
  function chart(host, data) {
    if (charts.has(host)) charts.get(host).update({labels: data.labels, series: data.series});
    else charts.set(host, Aether.chart(host, {...data, animate: true}));
  }

  let end = times.length - 1;
  function showRange() {
    const steps = Number(byId('range').value) / 5;
    end = Math.max(steps, Math.min(times.length - 1, end));
    const start = end - steps;
    const labels = times.slice(start, end + 1);
    const period = `${labels[0]} – ${labels.at(-1)}`;
    byId('previous').disabled = start === 0;
    byId('next').disabled = end === times.length - 1;
    byId('window').textContent = `${period} · 每 5 分钟采样 · ${labels.length} 个时间点`;
    const series = endpoints.map(name => ({name, values: samples[name].slice(start, end + 1)}));
    series.forEach(({name, values}, i) => {
      const peak = Math.max(...values);
      const metric = metrics[i];
      metric.querySelector('strong').textContent = peak;
      metric.querySelector('small').textContent = labels[values.indexOf(peak)];
      chart(metric.querySelector('.trend'), {
        type: 'sparkline', title: `${name}趋势`, unit: 'ms', labels, series: [series[i]]
      });
    });
    const line = {type: 'line', title: '接口 P95', unit: 'ms', labels, series};
    chart(byId('latency'), line);
    const requests = samples['请求'].slice(start, end + 1);
    const sum = values => values.reduce((a, b) => a + b, 0);
    byId('average').textContent = `采样均值 ${Math.round(sum(requests) / requests.length)} 次/秒`;
    chart(byId('throughput'), {
      type: 'area', title: '请求速率', unit: '次/秒', labels, series: [{name: '请求', values: requests}]
    });
    const errors = samples['错误'].slice(start + 1, end + 1);
    byId('total').textContent = `共 ${sum(errors)} 次 · 每柱为截至该时刻的 5 分钟`;
    chart(byId('errors'), {
      type: 'bar', title: '5xx 响应', unit: '次', labels: labels.slice(1), series: [{name: '5xx', values: errors}]
    });
    const patch = {meta: period, code: example(line)};
    if (codeCard) codeCard.update(patch);
    else codeCard = Aether.codeCard(byId('code'), {
      title: 'pulse.html', language: 'html', lineNumbers: true, wrap: true, ...patch
    });
  }
  byId('range').addEventListener('change', showRange);
  byId('previous').addEventListener('click', () => { end--; showRange(); });
  byId('next').addEventListener('click', () => { end++; showRange(); });
  showRange();
})();
