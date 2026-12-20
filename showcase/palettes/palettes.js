(() => {
  const root = document.documentElement;
  const palette = document.getElementById('palette');
  const theme = document.getElementById('dark');
  const transparency = document.getElementById('reduce');
  const container = document.getElementById('container');
  const radius = document.getElementById('radius');
  const localRadius = document.getElementById('local-radius');
  const sample = document.getElementById('sample');
  const source = document.getElementById('source');
  const result = document.getElementById('contrast');
  const copyResult = document.getElementById('copy-result');
  const validPalettes = new Set(['default', 'ice', 'blush', 'twilight', 'midnight']);
  let contrastFrame, contrastTimer;

  function cssColorToRgb(value) {
    if (!CSS.supports('color', value)) return null;
    const canvas = document.createElement('canvas');
    canvas.width = canvas.height = 1;
    const context = canvas.getContext('2d', { willReadFrequently: true });
    if (!context) return null;
    context.fillStyle = value;
    context.fillRect(0, 0, 1, 1);
    return Array.from(context.getImageData(0, 0, 1, 1).data).slice(0, 3).map(channel => channel / 255);
  }

  function luminance(rgb) {
    const channels = rgb.map(channel => channel <= .04045 ? channel / 12.92 : ((channel + .055) / 1.055) ** 2.4);
    return channels[0] * .2126 + channels[1] * .7152 + channels[2] * .0722;
  }

  function ratio(foreground, background) {
    const a = cssColorToRgb(foreground), b = cssColorToRgb(background);
    if (!a || !b) return null;
    const values = [luminance(a), luminance(b)].sort((left, right) => right - left);
    return (values[0] + .05) / (values[1] + .05);
  }

  function currentColor(name) {
    return getComputedStyle(root).getPropertyValue('--ae-' + name).trim();
  }

  function makeSnippet() {
    const local = localRadius.value === 'follow' ? '' : ` data-ae-radius="${localRadius.value}"`;
    const reduced = transparency.checked ? ' data-ae-transparency="reduced"' : '';
    const containerAttr = container.checked ? ' data-ae-container="on"' : '';
    return `<!doctype html>
<html lang="zh-CN" data-ae-palette="${palette.value}" data-ae-theme="${theme.checked ? 'dark' : 'light'}" data-ae-radius="${radius.value}"${reduced}${containerAttr}>
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <link rel="stylesheet" href="./aether.css">
  <link rel="stylesheet" href="./aether-palettes.css">
  <script src="./aether.js" defer></script>
</head>
<body>
  <main class="ae-card ae-tint-mist">
    <h1>本地工作台</h1>
    <p>当前全局色卡与主题分开设置。</p>
    <button class="ae-btn ae-btn-primary" type="button">开始专注</button>
    <article class="ae-card ae-tint-peach"${local}>
      <h2>局部外观</h2>
      <span class="ae-badge ae-success">已完成</span>
    </article>
  </main>
</body>
</html>`;
  }

  function update() {
    const selected = validPalettes.has(palette.value) ? palette.value : 'default';
    palette.value = selected;
    root.dataset.aePalette = selected;
    root.dataset.aeTheme = theme.checked ? 'dark' : 'light';
    root.dataset.aeRadius = radius.value;
    root.dataset.aeContainer = container.checked ? 'on' : 'off';
    if (transparency.checked) root.dataset.aeTransparency = 'reduced';
    else delete root.dataset.aeTransparency;
    if (localRadius.value === 'follow') delete sample.dataset.aeRadius;
    else sample.dataset.aeRadius = localRadius.value;

    for (const [id, key] of [['primary-value', 'primary'], ['accent-value', 'accent'], ['blue-value', 'data-blue'], ['rose-value', 'data-rose']]) {
      document.getElementById(id).textContent = currentColor(key);
    }
    cancelAnimationFrame(contrastFrame);
    clearTimeout(contrastTimer);
    contrastFrame = requestAnimationFrame(() => {
      contrastTimer = window.setTimeout(() => {
        const textRatio = ratio(currentColor('text'), currentColor('bg'));
        const action = getComputedStyle(document.getElementById('sample-action'));
        const actionRatio = ratio(action.color, action.backgroundColor);
        const chartRatio = ratio(currentColor('data-blue'), currentColor('surface'));
        result.textContent = `正文 / 画布 ${textRatio?.toFixed(2)}:1 · 主操作诊断面（不透明、无背景图） computed color / background-color ${actionRatio?.toFixed(2)}:1 · 图表蓝 / 实色面 ${chartRatio?.toFixed(2)}:1。透明玻璃按钮的实际合成对比仍需在目标背景上核验。`;
      }, 220);
    });
    source.value = makeSnippet();
    copyResult.textContent = '';
  }

  document.querySelector('main').addEventListener('change', update);
  document.getElementById('reset').addEventListener('click', () => {
    palette.value = 'default';
    theme.checked = false;
    transparency.checked = false;
    container.checked = false;
    radius.value = 'default';
    localRadius.value = 'follow';
    update();
  });
  document.getElementById('copy').addEventListener('click', async () => {
    try {
      await navigator.clipboard.writeText(source.value);
      copyResult.textContent = '已复制当前 HTML。';
    } catch {
      source.focus();
      source.select();
      copyResult.textContent = '代码已选中，请按 Ctrl+C 或 ⌘C 复制。';
    }
  });
  container.checked = new URLSearchParams(location.search).get('container') === 'on';
  update();
})();
