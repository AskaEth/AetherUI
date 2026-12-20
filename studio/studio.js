/* Aether Studio read-only renderer · classic script, no fetch, no external resources */
(function () {
  'use strict';

  const T = window.AETHER_STUDIO_TOKENS;
  if (!T) {
    document.body.insertAdjacentHTML('afterbegin', '<p class="ae-alert ae-warning">未找到嵌入的 token 快照 studio-tokens.js，无法渲染 Studio。</p>');
    return;
  }

  const root = document.documentElement;
  const $ = (selector, scope = document) => scope.querySelector(selector);

  function deepFreeze(value) {
    if (!value || typeof value !== 'object' || Object.isFrozen(value)) return value;
    Object.freeze(value);
    Object.keys(value).forEach(key => deepFreeze(value[key]));
    return value;
  }
  deepFreeze(T);

  function esc(value) {
    return String(value).replace(/[&<>"']/g, ch => ({
      '&': '&amp;',
      '<': '&lt;',
      '>': '&gt;',
      '"': '&quot;',
      "'": '&#39;'
    }[ch]));
  }

  function cssVar(name) {
    return '--ae-' + String(name).replace(/([a-z0-9])([A-Z])/g, '$1-$2').toLowerCase();
  }

  const fmtPct = value => Math.round(Number(value) * 100) + '%';

  const COLOR_ROLE_LABELS = {
    bg: '画布背景',
    surface: '阅读表面',
    text: '正文',
    muted: '次要文字',
    border: '边界底线',
    line: '强提示线',
    primary: '主要操作',
    onPrimary: '主操作前景',
    soft: '柔和底色',
    accent: '强调文字',
    success: '成功',
    successSoft: '成功底色',
    warning: '警告',
    warningSoft: '警告底色',
    danger: '危险',
    dangerSoft: '危险底色',
    onDanger: '危险前景',
    mist: '雾蓝',
    iris: '鸢尾紫',
    peach: '淡桃',
    mint: '薄荷',
    dataBlue: '数据蓝',
    dataRose: '数据粉',
    dataTeal: '数据青',
    dataSlate: '数据灰紫',
    actionTint: '操作染色'
  };

  function alertBox(message, tone) {
    const cls = 'ae-alert callout' + (tone ? ' ' + tone : '');
    const stroke = tone ? 'var(--ae-status)' : 'var(--ae-primary)';
    return `<div class="${cls}">` +
      `<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="${stroke}" stroke-width="2" aria-hidden="true">` +
      '<circle cx="12" cy="12" r="9"/><path d="M12 8v5m0 3h.01"/></svg>' +
      `<p>${message}</p></div>`;
  }

  function kvGrid(items) {
    return '<dl class="kv-grid">' + items.map(([term, value]) =>
      `<div class="kv"><dt>${esc(term)}</dt><dd>${value}</dd></div>`
    ).join('') + '</dl>';
  }

  function fmtShadowLayer(layer) {
    return `x ${layer.x} · y ${layer.y} · blur ${layer.blur} · spread ${layer.spread} · ${layer.color} · ${fmtPct(layer.opacity)}`;
  }

  function fmtShadowList(list) {
    return list.map((layer, index) => `第 ${index + 1} 层：${fmtShadowLayer(layer)}`).join('；');
  }

  function colorTile(role, lightHex, darkHex) {
    return `<div class="color-tile">` +
      `<span class="color-chip" style="--chip:${esc(lightHex)}" aria-hidden="true"></span>` +
      '<div class="color-meta">' +
      `<span class="role-name">${esc(COLOR_ROLE_LABELS[role] || role)} <span class="muted small">${esc(role)}</span> <code>${esc(cssVar(role))}</code></span>` +
      `<span class="hex-pair"><span class="mini-chip" style="--chip:${esc(lightHex)}" aria-hidden="true"></span>浅 ${esc(lightHex)}</span>` +
      `<span class="hex-pair"><span class="mini-chip" style="--chip:${esc(darkHex)}" aria-hidden="true"></span>深 ${esc(darkHex)}</span>` +
      '</div></div>';
  }

  /* ---------- Overview ---------- */

  function renderOverview() {
    const colorCount = Object.keys(T.themes.light.color).length;
    const paletteCount = Object.keys(T.palettes).length;
    const typographyCount = Object.keys(T.typography.roles).length;
    const surfaceCount = T.surfaceModes.values.length;
    const transparencyCount = Object.keys(T.transparencyLevels.levels).length;

    const versionRows = [
      ['设计语言', `<code>language/v${esc(T.version)}</code>`, '<span class="ae-badge ae-tint-mist">基线</span>', `<code>foundations/tokens.json</code>（${esc(T.name)}）与 <code>docs/</code> 语义契约`],
      ['Web / HTML、CSS、JS', '<code>web/v0.1.2_b</code>', '<span class="ae-badge ae-success">已实现</span>', '<code>platforms/web/dist/</code> 静态运行时（离线 file://）'],
      ['Apple / Swift、SwiftUI', '—', '<span class="ae-badge ae-warning">规划中 · 未开发</span>', '仅有设计方向映射示例，无源码 / 包 / 版本 / 测试'],
      ['Android / Kotlin、Compose', '—', '<span class="ae-badge ae-warning">规划中 · 未开发</span>', '仅有设计方向映射示例，无源码 / 包 / 版本 / 测试'],
      ['Windows / C#、WinUI', '—', '<span class="ae-badge ae-warning">规划中 · 未开发</span>', '仅有设计方向映射示例，无源码 / 包 / 版本 / 测试'],
      ['Flutter / Dart', '—', '<span class="ae-badge ae-warning">规划中 · 未开发</span>', '仅有设计方向映射示例，无源码 / 包 / 版本 / 测试']
    ].map(row => `<div class="tile platform-status-item">
      <div class="platform-status-main"><strong>${esc(row[0])}</strong>${row[1]}${row[2]}</div>
      <p class="small muted">${row[3]}</p>
    </div>`).join('');

    const axes = [
      ['主题 theme', `light / dark，选择明暗语义色角色；默认 ${T.defaults.theme}。`],
      ['色卡 palette', `${Object.keys(T.palettes).join(' / ')}；只替换配对语义色与数据色，与主题独立；默认 ${T.defaults.palette}。`],
      ['表面材质 surface', `${T.surfaceModes.values.join(' / ')}；纯色、云母、磨砂玻璃、高透玻璃；根级应用、局部可覆盖；默认 ${T.surfaceModes.default}。`],
      ['透明度配置 transparency', `${T.transparencyLevels.overrideValues.join(' / ')}；控制表面填充强度；与表面材质叠加，命名相似但语义不同；默认 ${T.transparencyLevels.default}。`],
      ['减少透明度 reduced', `<code>${T.reducedTransparency.attributeValue}</code> 无障碍回退：blur ${T.reducedTransparency.blur}、fillOpacity ${T.reducedTransparency.fillOpacity}，优先于普通表面与透明度选择。`],
      ['折射强度', '可选屏幕空间/三维效果，不属于 surface 或 transparency；Web 侧仅 H5 玻璃方砖探索方向，不能宣称跨端通用实现。'],
      ['密度 / 圆角 / 空间姿态', `密度 ${Object.keys(T.density).join(' / ')}；圆角 ${Object.keys(T.radiusModes).join(' / ')}；空间姿态 Spatial 2D 默认关闭（spatial.enabled = ${String(T.spatial.enabled)}）。`]
    ].map((axis, index) => `<div class="axis-card"><h4><span class="axis-num" aria-hidden="true">${index + 1}</span>${esc(axis[0])}</h4><p>${esc(axis[1])}</p></div>`).join('');

    return `<div class="view-stack">
      <header class="view-head">
        <h2>概览</h2>
        <p>Aether Studio 只读版集中展示跨端设计语言基线、已实现平台与规划方向。Studio 本身不成为任何平台的运行时依赖；当前阶段只读，不提供编辑或导出。</p>
      </header>
      <div class="stat-grid">
        <div class="tile">
          <p class="stat-label">版本对应</p>
          <p class="stat-value">language/v${esc(T.version)} → web/v0.1.2_b</p>
          <p class="stat-note">设计语言与平台库独立采用语义版本；Web 是首个已实现参考。</p>
        </div>
        <div class="tile">
          <p class="stat-label">已实现平台</p>
          <p class="stat-value">1 / 5</p>
          <p class="stat-note">Web / HTML、CSS、JavaScript v0.1.2_b；其余四个平台规划中、未开发。</p>
        </div>
        <div class="tile">
          <p class="stat-label">嵌入快照内容</p>
          <p class="stat-value">${colorCount} 色 × 2 主题</p>
          <p class="stat-note">${paletteCount} 套色卡 · ${surfaceCount} 档表面 · ${transparencyCount} 档透明 · ${typographyCount} 个排版角色。</p>
        </div>
        <div class="tile">
          <p class="stat-label">当前阶段</p>
          <p class="stat-value">只读预览</p>
          <p class="stat-note">仅切换本页查看状态；不编辑共享 token、不导出、不替代原生库发布验证。</p>
        </div>
      </div>

      <section class="ae-card ae-tint-mist studio-section">
        <div class="section-heading"><h3>版本对应</h3><span class="ae-badge">language/v${esc(T.version)}</span></div>
        <p class="section-intro">共享的设计语言版本与平台库版本分别声明，例如 <code>language/v${esc(T.version)}</code> 对应 <code>web/v0.1.2_b</code>；后续平台可按需采纳，不要求同时发布。</p>
        <div class="platform-status-list" aria-label="版本对应与平台状态">${versionRows}</div>
      </section>

      <section class="ae-card studio-section">
        <div class="section-heading"><h3>默认值与单位</h3><span class="ae-badge ae-tint-mist">${esc(T.name)}</span></div>
        <p class="section-intro">以下默认值决定初始主题、密度、透明度、表面、圆角与色卡；单位分别为逻辑长度、毫秒、sRGB 与 0..1 不透明度。</p>
        ${kvGrid([
          ['名称 / 版本', `${esc(T.name)} · v${esc(T.version)}`],
          ['单位 units', `length: ${esc(T.units.length)} · time: ${esc(T.units.time)} · color: ${esc(T.units.color)} · opacity: ${esc(T.units.opacity)}`],
          ['默认主题 / 色卡', `theme ${esc(T.defaults.theme)} · palette ${esc(T.defaults.palette)}`],
          ['默认表面 / 材质', `surface ${esc(T.defaults.surface)} · material ${esc(T.defaults.material)}`],
          ['默认透明度 / 圆角', `transparency ${esc(T.defaults.transparency)} · radius ${esc(T.defaults.radius)}`],
          ['默认密度', esc(T.defaults.density)],
          ['间距刻度', T.spacing.map(v => esc(v)).join(' · ')],
          ['圆角尺度', `sm ${T.radius.sm} · md ${T.radius.md} · lg ${T.radius.lg} · xl ${T.radius.xl}`]
        ])}
      </section>

      <section class="ae-card ae-tint-peach studio-section">
        <div class="section-heading"><h3>七个独立外观控制轴</h3><span class="ae-badge">不得互为别名</span></div>
        <p class="section-intro">这些控制轴相互独立，一个轴的值变化不应意外改变其他轴；显式局部设置优先于对应全局视觉设置，系统/应用级无障碍回退优先于两者。</p>
        <div class="axis-grid">${axes}</div>
      </section>

      <section class="ae-card studio-section">
        <div class="section-heading"><h3>如何阅读本 Studio</h3><span class="ae-badge ae-success">只读</span></div>
        ${alertBox('只读阶段不提供编辑、导出或 token 转换。顶部的主题、色卡、表面、透明度、圆角与密度只切换本页查看状态（写入根级 <code>data-ae-*</code> 属性），不会修改嵌入快照、共享 token 或任何平台实现。')}
        <ul class="plain-list" style="margin-top:.8rem">
          <li><span>令牌</span><span>浏览颜色、五套色卡、材质与光照、表面模式、透明度档位、圆角、密度、字体排版与动效；点击色卡可立即预览。</span></li>
          <li><span>平台映射</span><span>查看 Web 已实现映射与 Apple / Android / Windows / Flutter 的规划方向示例及原生 API 对应，明确未开发状态。</span></li>
          <li><span>差异与边界</span><span>查看共享语义契约与平台适配层边界、Web 属性/CSS 变量映射、无障碍与降级差异、Spatial 与透明折砖实验轴，以及只读阶段范围。</span></li>
        </ul>
      </section>
    </div>`;
  }

  /* ---------- Tokens ---------- */

  function renderColorSection() {
    const light = T.themes.light;
    const dark = T.themes.dark;
    const roles = Object.keys(light.color);
    const fillPair = key => `${fmtPct(light.fillOpacity[key])} / ${fmtPct(dark.fillOpacity[key])}`;
    return `<section class="ae-card ae-tint-mist studio-section">
      <div class="section-heading"><h3>颜色语义</h3><span class="ae-badge ae-tint-mist">${roles.length} 个角色 × 2 主题</span></div>
      <p class="section-intro">基线取自 <code>themes.light.color</code> 与 <code>themes.dark.color</code>。Web 将驼峰角色名转为短横线并加 <code>--ae-</code> 前缀（例如 <code>onPrimary</code> → <code>--ae-on-primary</code>）。五套色卡会覆盖对应语义色与数据色，见下一节。</p>
      <div class="color-grid">${roles.map(role => colorTile(role, light.color[role], dark.color[role])).join('')}</div>
      <h4 class="subheading">主题扩展值</h4>
      ${kvGrid([
        ['高光 highlight（浅 / 深）', `${esc(light.highlight.color)} @ ${fmtPct(light.highlight.opacity)} / ${esc(dark.highlight.color)} @ ${fmtPct(dark.highlight.opacity)}`],
        ['填充不透明度 fillOpacity（浅 / 深）', `solid ${fillPair('solid')} · soft ${fillPair('soft')} · frosted ${fillPair('frosted')} · glass ${fillPair('glass')}`],
        ['阴影 shadow（浅）', esc(fmtShadowList(light.shadow))],
        ['浮层阴影 shadowFloat（浅）', esc(fmtShadowList(light.shadowFloat))],
        ['阴影 shadow（深）', esc(fmtShadowList(dark.shadow))],
        ['浮层阴影 shadowFloat（深）', esc(fmtShadowList(dark.shadowFloat))],
        ['方向阴影 shadowDirectional', `浅 ${esc(fmtShadowLayer(T.shadowDirectional.light))}；深 ${esc(fmtShadowLayer(T.shadowDirectional.dark))}`]
      ])}
    </section>`;
  }

  function paletteMini(palette, theme, title) {
    const c = palette[theme];
    const dots = (T.paletteApi.dataColorTokens || []).map(token =>
      `<span style="--dot:${esc(c[token])}" title="${esc(token)}"></span>`
    ).join('');
    return `<div class="palette-mini" style="--mini-bg:${esc(c.bg)};--mini-surface:${esc(c.surface)};--mini-text:${esc(c.text)};--mini-primary:${esc(c.primary)};--mini-on-primary:${esc(c.onPrimary)};--mini-accent:${esc(c.accent)}">
      <strong>${esc(title)}</strong>
      <div class="mini-surface">
        <span>${esc(c.text)} / ${esc(c.muted)}</span>
        <span class="mini-primary">主要操作</span>
        <span class="mini-accent">强调文字</span>
        <span>${esc(c.mist)} · ${esc(c.peach)}</span>
      </div>
      <div class="mini-data" aria-label="数据系列色">${dots}</div>
    </div>`;
  }

  function renderPaletteCard(id, palette) {
    const keys = Object.keys(palette.light);
    const full = ['light', 'dark'].map(theme =>
      `<div class="palette-full-col"><h4>${theme}</h4>` +
      keys.map(key =>
        `<div class="full-row"><span class="full-chip" style="--chip:${esc(palette[theme][key])}" aria-hidden="true"></span><code>${esc(COLOR_ROLE_LABELS[key] || key)} ${esc(key)} ${esc(palette[theme][key])}</code></div>`
      ).join('') + '</div>'
    ).join('');
    return `<article class="palette-card" data-palette-card="${esc(id)}">
      <div class="palette-head">
        <h4 class="palette-title">${esc(palette.label)} <span class="ae-badge ae-tint-mist">${esc(id)}</span></h4>
        <span class="ae-badge ae-success" data-palette-active hidden>当前预览</span>
      </div>
      <div class="palette-preview">
        ${paletteMini(palette, 'light', '浅色 light')}
        ${paletteMini(palette, 'dark', '深色 dark')}
      </div>
      <div class="palette-actions">
        <button type="button" class="ae-btn ae-btn-primary" data-apply-palette="${esc(id)}" aria-pressed="false">预览此色卡</button>
        ${id === T.paletteApi.default ? '<span class="small muted">默认色卡</span>' : ''}
      </div>
      <details class="palette-details">
        <summary>展开全部 ${keys.length} 个色值（light / dark）</summary>
        <div class="palette-full">${full}</div>
      </details>
    </article>`;
  }

  function renderPaletteSection() {
    const api = T.paletteApi;
    const ids = Object.keys(T.palettes);
    const loadAfter = (api.loadAfter || []).map(name => `<code>${esc(name)}</code>`).join('、');
    return `<section class="ae-card studio-section" id="palettes">
      <div class="section-heading"><h3>五套色卡</h3><span class="ae-badge">${ids.length} 套</span></div>
      <p class="section-intro">色卡在 <code>&lt;html ${esc(api.attribute)}="..."&gt;</code> 上选择；<code>${esc(api.stylesheet)}</code> 需在 ${loadAfter} 之后加载。主题（<code>${esc(api.themeAttribute)}</code>）与色卡独立（themePaletteIndependent = ${String(api.themePaletteIndependent)}）；未知色卡值回退为 <code>${esc(api.unknownValue)}</code>。点击「预览此色卡」只改变本页查看状态。</p>
      <div class="palette-grid">${ids.map(id => renderPaletteCard(id, T.palettes[id])).join('')}</div>
    </section>`;
  }

  function renderMaterialsSection() {
    const use = {
      solid: '隔绝干扰，复杂底图上的长文与精确辨色',
      soft: '短摘要、辅助说明、次级容器',
      frosted: '卡片、按钮、表单、表格、标签栏、菜单与对话框（默认）',
      glass: '背景可控的悬浮工具条、小型展示'
    };
    const rows = Object.entries(T.materials).map(([key, material]) =>
      `<tr><td><code>${esc(key)}</code></td><td><code>${esc(material.colorRole)}</code></td><td>${material.blur}</td><td>${esc(use[key] || '')}</td></tr>`
    ).join('');
    const amb = T.ambient;
    const cg = T.controlGlass;
    const tintPairs = Object.entries(amb.tintPairs).map(([from, to]) => `${from} → ${to}`).join(' · ');
    return `<section class="ae-card studio-section">
      <div class="section-heading"><h3>材质与光照</h3><span class="ae-badge">blur 为逻辑单位</span></div>
      <p class="section-intro">材质只控制表面填充与背景模糊，不改变业务语义色、字体透明度或焦点语义。光照统一来自左上，阴影只辅助定位，保持短、柔、向一个方向。</p>
      <div class="table-wrap">
        <table class="ae-table" aria-label="材质定义">
          <thead><tr><th scope="col">材质</th><th scope="col">colorRole</th><th scope="col">blur</th><th scope="col">推荐用途</th></tr></thead>
          <tbody>${rows}</tbody>
        </table>
      </div>
      <h4 class="subheading">光照、环境染色与控件玻璃</h4>
      ${kvGrid([
        ['lighting', `source ${esc(T.lighting.source)} · direction ${esc(T.lighting.direction)} · edgeBlur ${T.lighting.edgeBlur} · highlightEnd ${T.lighting.highlightEnd}`],
        ['ambient', `colorRoles ${esc(amb.colorRoles.join(' / '))} · blurReference ${amb.blurReference} · tintPairs ${esc(tintPairs)} · tintOpacity ${fmtPct(amb.tintOpacity.start)} / ${fmtPct(amb.tintOpacity.middle)} / ${fmtPct(amb.tintOpacity.end)}`],
        ['controlGlass 不透明度', `action ${fmtPct(cg.actionOpacity)} · status 浅/深 ${fmtPct(cg.statusOpacity.light)} / ${fmtPct(cg.statusOpacity.dark)} · track 浅/深 ${fmtPct(cg.trackOpacity.light)} / ${fmtPct(cg.trackOpacity.dark)}`],
        ['controlGlass 墨色', `浅 action ${esc(cg.light.actionInk)} · danger ${esc(cg.light.dangerInk)} · track ${esc(cg.light.trackInk)}；深 action ${esc(cg.dark.actionInk)} · danger ${esc(cg.dark.dangerInk)} · track ${esc(cg.dark.trackInk)}`],
        ['默认材质', `<code>${esc(T.defaults.material)}</code> · 各主题 fillOpacity 见颜色语义`]
      ])}
    </section>`;
  }

  function renderSurfaceDemo() {
    return `<div class="demo-stage">
      <p class="demo-stage-title">实时预览：局部 data-ae-surface 覆盖（受当前主题、色卡与减少透明度回退影响）</p>
      <div class="demo-grid">
        ${T.surfaceModes.values.map(key => {
          const mode = T.surfaceModes.modes[key];
          return `<div class="ae-card ae-tint-mist demo-item" data-ae-surface="${esc(key)}">
            <strong>${esc(mode.label.zh)} <span class="muted small">${esc(key)}</span></strong>
            <span>填充 ${fmtPct(mode.opacity.light)} / ${fmtPct(mode.opacity.dark)} · 模糊 ${mode.blur}</span>
            <span class="ae-badge ae-tint-mist">Aether</span>
          </div>`;
        }).join('')}
      </div>
    </div>`;
  }

  function renderSurfaceSection() {
    const sm = T.surfaceModes;
    const rows = sm.values.map(key => {
      const mode = sm.modes[key];
      return `<tr><td><code>${esc(key)}</code></td><td>${esc(mode.label.zh)} <span class="muted small">${esc(mode.label.en)}</span></td><td>${fmtPct(mode.opacity.light)} / ${fmtPct(mode.opacity.dark)}</td><td>${mode.blur}</td><td>${fmtPct(mode.controlOpacity.action)} / ${fmtPct(mode.controlOpacity.status)}</td></tr>`;
    }).join('');
    const nl = sm.nestedLayers;
    return `<section class="ae-card ae-tint-peach studio-section">
      <div class="section-heading"><h3>表面模式 surfaceModes</h3><span class="ae-badge">${sm.values.length} 档 · 默认 ${esc(sm.default)}</span></div>
      <p class="section-intro">根级写作 <code>&lt;html ${esc(sm.attribute)}="solid|mica|frosted|ultra"&gt;</code>，省略时默认 <code>${esc(sm.default)}</code>；单个组件可用同名属性覆盖（localOverridePriority = ${String(sm.localOverridePriority)}）。${esc(sm.semanticPaint)} ${esc(sm.transparencyProfile)}</p>
      <div class="table-wrap">
        <table class="ae-table" aria-label="表面模式定义">
          <thead><tr><th scope="col">模式</th><th scope="col">标签</th><th scope="col">填充不透明度（浅 / 深）</th><th scope="col">背景模糊</th><th scope="col">控件最低填充 action / status</th></tr></thead>
          <tbody>${rows}</tbody>
        </table>
      </div>
      <h4 class="subheading">实时预览（局部 data-ae-surface 覆盖）</h4>
      ${renderSurfaceDemo()}
      <h4 class="subheading">嵌套层次、回退与折射边界</h4>
      ${kvGrid([
        ['嵌套表面', `maxDepth ${nl.maxDepth} · ${esc(nl.algorithm)}`],
        ['opacityStep', Object.entries(nl.opacityStep).map(([key, value]) => `${esc(key)} ${value}`).join(' · ')],
        ['层级染色', nl.levels.map(level => `depth ${level.depth} → ${esc(level.tint)} ${fmtPct(level.mix)}`).join(' · ')],
        ['显式覆盖', `局部 <code>${esc(nl.explicitOverride)}</code> 优先于自动层次`],
        ['无障碍回退', `<code>${esc(sm.reducedFallback.attribute)}="${esc(sm.reducedFallback.value)}"</code> → ${esc(sm.reducedFallback.result)}，优先级 ${esc(sm.reducedFallback.priority)}`],
        ['折射 refraction', esc(sm.refraction)]
      ])}
    </section>`;
  }

  function renderTransparencyDemo() {
    return `<div class="demo-stage">
      <p class="demo-stage-title">实时预览：局部 data-ae-transparency 覆盖（reduced 与系统回退优先）</p>
      <div class="demo-grid">
        ${T.transparencyLevels.overrideValues.map(key => {
          const level = T.transparencyLevels.levels[key];
          return `<div class="ae-card ae-tint-peach demo-item" data-ae-surface="frosted" data-ae-transparency="${esc(key)}">
            <strong>${esc(level.label.zh)} <span class="muted small">${esc(key)}</span></strong>
            <span>磨砂填充 ${fmtPct(level.fillOpacity.light.frosted)} / ${fmtPct(level.fillOpacity.dark.frosted)}</span>
            <span class="ae-badge ae-tint-peach">Aether</span>
          </div>`;
        }).join('')}
      </div>
    </div>`;
  }

  function renderTransparencySection() {
    const tl = T.transparencyLevels;
    const rt = T.reducedTransparency;
    const cards = Object.entries(tl.levels).map(([key, level]) => {
      const fill = level.fillOpacity;
      const state = level.stateOpacity;
      return `<div class="tile">
        <div class="section-heading"><h4 style="margin:0;font-size:.98rem">${esc(level.label.zh)} <span class="muted small">${esc(level.label.en)}</span></h4><span class="ae-badge ae-tint-peach">${esc(key)}</span></div>
        <ul class="plain-list">
          <li><span>表面填充（浅 / 深）</span><code>soft ${fmtPct(fill.light.soft)} / ${fmtPct(fill.dark.soft)} · frosted ${fmtPct(fill.light.frosted)} / ${fmtPct(fill.dark.frosted)} · glass ${fmtPct(fill.light.glass)} / ${fmtPct(fill.dark.glass)}</code></li>
          <li><span>状态面（浅 / 深）</span><code>action ${fmtPct(state.light.action)} / ${fmtPct(state.dark.action)} · status ${fmtPct(state.light.status)} / ${fmtPct(state.dark.status)} · track ${fmtPct(state.light.track)} / ${fmtPct(state.dark.track)}</code></li>
          <li><span>表格与标签（浅 / 深）</span><code>tableHead ${fmtPct(state.light.tableHead)} / ${fmtPct(state.dark.tableHead)} · tableRow ${fmtPct(state.light.tableRow)} / ${fmtPct(state.dark.tableRow)} · tableHover ${fmtPct(state.light.tableHover)} / ${fmtPct(state.dark.tableHover)} · tabHover ${fmtPct(state.light.tabHover)} / ${fmtPct(state.dark.tabHover)}</code></li>
          <li><span>洗色与遮罩</span><code>wash ${fmtPct(level.washOpacity.start)} / ${fmtPct(level.washOpacity.middle)} / ${fmtPct(level.washOpacity.end)} · dialogBackdrop ${fmtPct(level.dialogBackdropOpacity)}</code></li>
        </ul>
      </div>`;
    }).join('');
    return `<section class="ae-card studio-section">
      <div class="section-heading"><h3>透明度档位 transparencyLevels</h3><span class="ae-badge">默认 ${esc(tl.default)}</span></div>
      <p class="section-intro">属性 <code>${esc(tl.attribute)}</code> 的可选值为 <code>${esc(tl.overrideValues.join(' | '))}</code>（局部同样可覆盖）。透明度配置与表面材质是叠加的两个独立配置：命名相似，语义不同。</p>
      <div class="grid-cards">${cards}</div>
      <h4 class="subheading">实时预览（局部 data-ae-transparency 覆盖）</h4>
      ${renderTransparencyDemo()}
      <h4 class="subheading">减少透明度回退 reduced</h4>
      ${alertBox(`<code>${esc(tl.attribute)}="${esc(rt.attributeValue)}"</code>：blur ${rt.blur}，fillOpacity ${rt.fillOpacity}，优先级 <strong>${esc(rt.priority)}</strong>；系统 <code>prefers-reduced-transparency: reduce</code>、高对比与强制颜色同样优先回退为实色并关闭模糊。局部玻璃选择不能覆盖该回退。`)}
    </section>`;
  }

  function renderRadiusSection() {
    const radius = T.radius;
    const modes = T.radiusModes;
    const boxes = ['sm', 'md', 'lg', 'xl'].map(key =>
      `<div class="radius-demo"><span class="radius-box" style="border-radius:${Number(radius[key])}px" aria-hidden="true"></span><code>${esc(key)}</code><span class="muted">${Number(radius[key])} px</span></div>`
    ).join('');
    const rows = [
      ['default', 'component', `使用组件原有几何：主卡片 ${radius.xl}、常规按钮 ${radius.md}；单行输入与选择器默认胶囊，多行文本域默认圆角矩形`],
      ['subtle', `panel ${modes.subtle.panel} · control ${modes.subtle.control} · micro ${modes.subtle.micro}`, '大面板 / 表格 / 菜单收至 10，常规控件 6，徽标 / 勾选框等微型元素 3'],
      ['none', String(modes.none), '统一取 0（克制直角）']
    ].map(row => `<tr><td><code>${esc(row[0])}</code></td><td><code>${esc(row[1])}</code></td><td>${esc(row[2])}</td></tr>`).join('');
    return `<section class="ae-card studio-section">
      <div class="section-heading"><h3>圆角 radius 与 radiusModes</h3><span class="ae-badge">默认 ${esc(T.defaults.radius)}</span></div>
      <p class="section-intro">页面设置一个全局等级，省略时为 <code>${esc(T.defaults.radius)}</code>；控件有显式等级时优先使用该等级，移除后恢复跟随。父卡片、内嵌控件与相邻组件各自取值，密度、点击区域、焦点与状态反馈独立于圆角。</p>
      <div class="radius-grid">${boxes}</div>
      <div class="table-wrap" style="margin-top:.75rem">
        <table class="ae-table" aria-label="圆角模式定义">
          <thead><tr><th scope="col">模式</th><th scope="col">值</th><th scope="col">说明</th></tr></thead>
          <tbody>${rows}</tbody>
        </table>
      </div>
    </section>`;
  }

  function renderDensitySection() {
    const use = { compact: '键鼠、多行数据', comfortable: '默认工作区', spacious: '触控、低信息量' };
    const rows = Object.entries(T.density).map(([key, density]) =>
      `<tr><td><code>${esc(key)}</code></td><td>${density.controlHeight}</td><td>${density.cardPadding}</td><td>${esc(use[key] || '')}</td></tr>`
    ).join('');
    return `<section class="ae-card ae-tint-mist studio-section">
      <div class="section-heading"><h3>密度 density</h3><span class="ae-badge">默认 ${esc(T.defaults.density)}</span></div>
      <p class="section-intro">密度改变留白，字号与平台触控热区单独校验。单位为逻辑长度（Web 按 CSS px 读取）。</p>
      <div class="table-wrap">
        <table class="ae-table" aria-label="密度定义">
          <thead><tr><th scope="col">密度</th><th scope="col">常规控件基准高度</th><th scope="col">卡片内边距</th><th scope="col">适用</th></tr></thead>
          <tbody>${rows}</tbody>
        </table>
      </div>
    </section>`;
  }

  function renderTypographySection() {
    const typography = T.typography;
    const samples = {
      display: 'Aether 柔彩磨砂',
      pageTitle: '页面标题',
      sectionTitle: '区块标题',
      body: '正文：安静的中性画布承托蓝白粉柔彩。',
      control: '控件标签与按钮',
      caption: '注释与时间戳'
    };
    const rows = Object.entries(typography.roles).map(([role, spec]) =>
      `<div class="type-row">
        <div class="type-meta"><strong>${esc(role)}</strong><span>${spec.size} / ${spec.lineHeight}</span><span>字重 ${spec.weight}</span></div>
        <div class="type-sample" style="font-size:${Number(spec.size)}px;line-height:${Number(spec.lineHeight)}px;font-weight:${Number(spec.weight)}">${esc(samples[role] || role)}</div>
      </div>`
    ).join('');
    const spacing = T.spacing.map(value =>
      `<div class="spacing-item"><span class="spacing-bar" style="width:${Number(value)}px" aria-hidden="true"></span><span>${Number(value)}</span></div>`
    ).join('');
    return `<section class="ae-card studio-section">
      <div class="section-heading"><h3>字体、排版与间距</h3><span class="ae-badge">${Object.keys(typography.roles).length} 个排版角色</span></div>
      <p class="section-intro">尺寸为逻辑单位，Web 按 CSS px 读取；原生端保留平台字号缩放与安全区。使用系统界面无衬线体，中文按本机字体回退。字体候选：${typography.font.map(font => `<code>${esc(font)}</code>`).join(' → ')}。</p>
      <div class="type-list">${rows}</div>
      <h4 class="subheading">间距刻度 spacing</h4>
      <div class="spacing-list" aria-label="间距刻度">${spacing}</div>
    </section>`;
  }

  function renderMotionSection() {
    const motion = T.motion;
    const barWidth = value => `${Math.max(4, Math.min(100, (Number(value) / 220) * 100))}%`;
    const cards = [
      ['fast', motion.fast, '短过渡与状态变化'],
      ['slow', motion.slow, '浮层淡入、标签面板过渡'],
      ['reduced', motion.reduced, '减少动效回退，保留终态'],
      ['press.duration', motion.press.duration, `按下反馈：scale ${motion.press.scale}`]
    ].map(([name, value, note]) =>
      `<div class="motion-card"><strong>${esc(name)} <span class="muted small">${Number(value)} ms</span></strong><span class="motion-bar" style="width:${barWidth(value)}" aria-hidden="true"></span><p>${esc(note)}</p></div>`
    ).join('');
    return `<section class="ae-card ae-tint-peach studio-section">
      <div class="section-heading"><h3>动效 motion</h3><span class="ae-badge">时间单位 ms</span></div>
      <p class="section-intro">状态在触发时更新，键盘焦点与读屏通知不等待动画完成；开启减少动态效果时取消非必要位移、弹跳、循环与平滑滚动，仍给出清楚终态。快速反向切换从当前视觉位置平滑接续。</p>
      <div class="motion-grid">${cards}</div>
      <h4 class="subheading">曲线与按压参数</h4>
      ${kvGrid([
        ['ease', `<code>cubic-bezier(${esc(motion.ease.join(', '))})</code>`],
        ['press.scale', String(motion.press.scale)],
        ['press.releaseEase', `<code>cubic-bezier(${esc(motion.press.releaseEase.join(', '))})</code>`],
        ['reduced', `${motion.reduced} ms（减少动效）`]
      ])}
    </section>`;
  }

  function renderTokens() {
    return `<div class="view-stack">
      <header class="view-head">
        <h2>令牌</h2>
        <p>浏览嵌入快照中的共享语义值：颜色、五套色卡、材质与光照、表面模式、透明度档位、圆角、密度、字体排版与动效。这里的切换仅影响本页查看状态。</p>
      </header>
      ${renderColorSection()}
      ${renderPaletteSection()}
      ${renderMaterialsSection()}
      ${renderSurfaceSection()}
      ${renderTransparencySection()}
      ${renderRadiusSection()}
      ${renderDensitySection()}
      ${renderTypographySection()}
      ${renderMotionSection()}
    </div>`;
  }

  /* ---------- Platform mappings ---------- */

  const PLATFORM_SUMMARY = [
    { name: 'Web / HTML、CSS、JavaScript', version: 'web/v0.1.2_b', status: 'implemented', note: 'platforms/web/dist/ 静态分发，可直接 file:// 打开' },
    { name: 'Apple / Swift、SwiftUI', version: '—', status: 'planned', note: '仅设计方向映射示例；未开发、未发布' },
    { name: 'Android / Kotlin、Compose', version: '—', status: 'planned', note: '仅设计方向映射示例；未开发、未发布' },
    { name: 'Windows / C#、WinUI', version: '—', status: 'planned', note: '仅设计方向映射示例；未开发、未发布' },
    { name: 'Flutter / Dart', version: '—', status: 'planned', note: '仅设计方向映射示例；未开发、未发布' }
  ];

  const WEB_MAPPINGS = [
    ['颜色 <code>themes.*.color</code>', '<code>--ae-&lt;role&gt;</code> CSS 自定义属性，驼峰转短横线（<code>onPrimary</code> → <code>--ae-on-primary</code>）', '<code>aether.css</code> 与 <code>aether-palettes.css</code> 提供 light / dark 与五套色卡'],
    ['主题与色卡', '<code>&lt;html data-ae-theme="light|dark" data-ae-palette="default|ice|blush|twilight|midnight"&gt;</code>', '主题与色卡独立；色卡只替换语义色与数据色，不改变透明度与模糊职责'],
    ['尺寸、密度与圆角', 'CSS px；<code>--ae-control-height</code> 36 / 40 / 44px、<code>--ae-card-padding</code> 16 / 24 / 32px、<code>--ae-radius-*</code>；<code>data-ae-density</code> / <code>data-ae-radius</code>', '全局默认与局部显式覆盖；圆角档位 default / subtle / none'],
    ['排版', '<code>--ae-font</code> 系统字体候选栈；各角色字号 / 行高 / 字重用于组件 CSS', '使用 CSS px，可随浏览器缩放；中文按本机字体回退'],
    ['材质、表面与透明度', '<code>data-ae-surface</code>、<code>data-ae-transparency</code>；<code>--ae-fill-*</code>、<code>--ae-surface-opacity-*</code>；<code>backdrop-filter</code> 与 <code>color-mix</code> 可用时启用', 'reduced / 系统减少透明 / 高对比 / 强制颜色 / 能力缺失 → 实色回退'],
    ['动效', '<code>--ae-fast</code> 140ms、<code>--ae-slow</code> 220ms、<code>--ae-ease</code>、<code>--ae-press-*</code>；<code>prefers-reduced-motion</code> → 0ms', '状态即时更新，减少动效保留静态终态'],
    ['组件与交互', '原生 <code>button</code> / <code>input</code> / <code>select</code> / <code>textarea</code> / <code>dialog</code> / <code>details</code>；<code>.ae-btn</code>、<code>.ae-card</code>、<code>.ae-tabs</code>、<code>.ae-table</code> 等组件样式', '<code>aether.js</code>（经典脚本）提供 tabs、dialog、dropdown、toast、chart、codeCard'],
    ['无障碍与验证', '键盘焦点、读屏、<code>prefers-reduced-motion</code>、<code>prefers-reduced-transparency</code>、<code>prefers-contrast: more</code>、<code>forced-colors</code>、无模糊 / 无色混合降级', '真实 file:// 离线、键盘、触屏与缩放检查']
  ];

  const PLANNED_PLATFORMS = [
    {
      id: 'apple',
      name: 'Apple',
      stack: 'Swift · SwiftUI',
      meta: '方向示例来自《Aether 跨平台设计基础》；尚未选定交付顺序，当前没有源码、包、版本或测试。',
      delivery: '未来方向：Swift Package（platforms/apple/，目录尚不存在）。',
      checks: 'VoiceOver、动态字体、Reduce Motion / Transparency、安全区与键盘焦点',
      rows: [
        ['颜色语义角色', 'SwiftUI <code>Color</code> / Asset Catalog 颜色集，按 light / dark 成对定义', '共享角色 → 原生颜色；示例未实现'],
        ['长度、间距与圆角', 'point；<code>RoundedRectangle(cornerRadius:)</code> / <code>clipShape</code>', '保留系统字号缩放与安全区；示例未实现'],
        ['排版', '系统字体与 Dynamic Type 文本样式', '本地字体回退与动态字体；示例未实现'],
        ['表面与透明度', '系统 <code>Material</code>（如 <code>.regularMaterial</code> / <code>.ultraThinMaterial</code>）；Reduce Transparency 回退实色', '无可靠材质时保持可读实色；示例未实现'],
        ['动效', '<code>withAnimation</code> / <code>.animation(.easeOut(duration:))</code>；Reduce Motion 取消非必要位移', '140 / 220 ms 映射；示例未实现'],
        ['组件与弹层', '<code>Button</code>、<code>Toggle</code>、<code>sheet</code> 等原生控件', '组件族按语义映射；示例未实现'],
        ['无障碍与验证', 'VoiceOver、动态字体、Reduce Motion / Transparency、安全区、键盘焦点', '需模拟器 + 至少一类目标真机；尚未执行']
      ]
    },
    {
      id: 'android',
      name: 'Android',
      stack: 'Kotlin · Jetpack Compose',
      meta: '方向示例来自《Aether 跨平台设计基础》与架构文档；尚未选定交付顺序，当前没有源码、包、版本或测试。',
      delivery: '未来方向：AAR 组件库（platforms/android/，目录尚不存在）。',
      checks: 'TalkBack、系统返回、触控热区、字体缩放、低端设备降级',
      rows: [
        ['颜色语义角色', 'Compose <code>Color</code> 与主题颜色角色，light / dark 成对定义', '共享角色 → 原生颜色；示例未实现'],
        ['长度与排版', 'dp（长度 / 间距 / 圆角）、sp（文字）；<code>RoundedCornerShape(12.dp)</code>', '遵循系统字体缩放；示例未实现'],
        ['圆角与间距', 'dp 逻辑单位；按 radiusModes 的 default / subtle / none 映射', '局部覆盖优先；示例未实现'],
        ['表面与透明度', 'Compose 原生表面；模糊能力有限或低端设备回退实色；reduced → 不透明', '减少透明 / 高对比 → 实色；示例未实现'],
        ['动效', '<code>tween</code> / <code>CubicBezierEasing</code>；系统减少动效时直接呈现终态', '140 / 220 ms 映射；示例未实现'],
        ['组件与弹层', '<code>Button</code>、<code>Switch</code>、<code>AlertDialog</code>、<code>ModalBottomSheet</code> 等 Compose 原生组件；系统返回', '组件族按语义映射；示例未实现'],
        ['无障碍与验证', 'TalkBack、系统返回、平台触控热区（方向示例 48 dp）、字体缩放、低端设备降级', '需模拟器 + 至少一类目标真机；尚未执行']
      ]
    },
    {
      id: 'windows',
      name: 'Windows',
      stack: 'C# · WinUI',
      meta: '方向示例来自《Aether 跨平台设计基础》与架构文档；尚未选定交付顺序，当前没有源码、包、版本或测试。',
      delivery: '未来方向：NuGet 包（platforms/windows/，目录尚不存在）。',
      checks: 'Narrator、高 DPI / 缩放、高对比与透明效果设置、键盘导航',
      rows: [
        ['颜色语义角色', 'WinUI 主题资源 <code>ThemeResource</code> / <code>ResourceDictionary</code>（Light / Dark）', '共享角色 → 主题资源；示例未实现'],
        ['长度与排版', '有效像素（effective pixels）；高 DPI 与系统缩放', '字体与控件随缩放调整；示例未实现'],
        ['圆角与间距', '<code>CornerRadius</code>；间距使用有效像素', '按 radiusModes 映射；示例未实现'],
        ['表面与透明度', '系统材质（如 Acrylic / Mica 方向）；透明效果关闭或高对比 → 实色 / 系统画刷', '遵循系统透明效果设置；示例未实现'],
        ['动效', 'XAML <code>Storyboard</code> / 系统过渡；减少动态效果保留静态终态', '时长映射到 140 / 220 ms；示例未实现'],
        ['组件与弹层', '<code>Button</code>、<code>ToggleSwitch</code>、<code>ContentDialog</code> 等原生控件', '组件族按语义映射；示例未实现'],
        ['无障碍与验证', 'Narrator（讲述人）、高 DPI / 缩放、高对比、透明效果设置、键盘导航', '需目标设备验证；尚未执行']
      ]
    },
    {
      id: 'flutter',
      name: 'Flutter',
      stack: 'Dart',
      meta: '方向示例来自《Aether 跨平台设计基础》与架构文档；尚未选定交付顺序，当前没有源码、包、版本或测试。',
      delivery: '未来方向：Dart 包（platforms/flutter/，目录尚不存在）。',
      checks: '文本缩放、语义树、系统返回、像素密度与快照差异',
      rows: [
        ['颜色语义角色', '<code>ThemeExtension</code> 扩展共享语义颜色角色（light / dark）', '共享角色 → ThemeExtension；示例未实现'],
        ['长度与排版', '逻辑像素；<code>TextStyle</code> 字号 / 行高 / 字重；平台文本缩放', '遵循宿主文本缩放；示例未实现'],
        ['圆角与间距', '逻辑像素；<code>BorderRadius.circular(12)</code> 等', '按 radiusModes 映射；示例未实现'],
        ['表面与透明度', '<code>BackdropFilter</code> / <code>ImageFilter.blur</code> 与降级实色；低端设备 / 减少透明 → 不透明', '宿主机渲染差异需记录；示例未实现'],
        ['动效', '<code>Duration(milliseconds: 140)</code> + <code>Curve</code> / 自定义三次曲线；减少动效保留终态', '140 / 220 ms 映射；示例未实现'],
        ['组件与弹层', '<code>FilledButton</code> / <code>Switch</code> / <code>showDialog</code> 等；平台路由与弹层；系统返回', '组件族按语义映射；示例未实现'],
        ['无障碍与验证', '<code>Semantics</code> 语义树、文本缩放、系统返回、像素密度与 golden 快照差异', '需多平台设备 / 模拟器验证；尚未执行']
      ]
    }
  ];

  function renderPlannedPlatform(platform) {
    const rows = platform.rows.map(row =>
      `<tr><td>${row[0]}</td><td>${row[1]}</td><td>${row[2]}</td></tr>`
    ).join('');
    return `<section class="ae-card ae-tint-peach studio-section platform-section">
      <div class="platform-top">
        <h3>${esc(platform.name)} <span class="muted small">${esc(platform.stack)}</span></h3>
        <span class="ae-badge ae-warning">规划中 · 未开发</span>
      </div>
      <p class="platform-meta">${esc(platform.meta)} ${esc(platform.delivery)}</p>
      <div class="table-wrap table-wrap--wide" role="region" aria-label="${esc(platform.name)} 规划映射示例" tabindex="0">
        <table class="ae-table">
          <thead><tr><th scope="col">共享语义</th><th scope="col">原生映射方向示例</th><th scope="col">状态 / 平台检查</th></tr></thead>
          <tbody>${rows}</tbody>
        </table>
      </div>
      <p class="platform-meta" style="margin:.65rem 0 0">平台专项检查方向：${esc(platform.checks)}。当前没有可导入的包、版本号、源码目录或测试记录。</p>
    </section>`;
  }

  function renderPlatforms() {
    const summaryRows = PLATFORM_SUMMARY.map(platform =>
      `<div class="tile platform-status-item">
        <div class="platform-status-main">
          <strong>${esc(platform.name)}</strong>
          ${platform.version === '—' ? '<span class="muted small">版本 —</span>' : `<code>${esc(platform.version)}</code>`}
          ${platform.status === 'implemented' ? '<span class="ae-badge ae-success">已实现</span>' : '<span class="ae-badge ae-warning">规划中 · 未开发</span>'}
        </div>
        <p class="small muted">${esc(platform.note)}</p>
      </div>`
    ).join('');
    const webRows = WEB_MAPPINGS.map(row => `<tr><td>${row[0]}</td><td>${row[1]}</td><td>${row[2]}</td></tr>`).join('');
    return `<div class="view-stack">
      <header class="view-head">
        <h2>平台映射</h2>
        <p>各平台用自己的语言、工具链和系统原语实现共享语义。当前只有 Web 参考实现已交付并实测；其余平台仅列出设计方向示例与原生 API 对应，尚未开发。</p>
      </header>
      <section class="ae-card ae-tint-mist studio-section">
        <div class="section-heading"><h3>平台状态总览</h3><span class="ae-badge ae-success">已实现 1 / ${PLATFORM_SUMMARY.length}</span></div>
        <div class="platform-status-list" aria-label="平台实现状态">${summaryRows}</div>
        ${alertBox('只有 Web（HTML、CSS、JavaScript）已实现并实测为 <code>web/v0.1.2_b</code>。Apple、Android、Windows、Flutter 的条目是设计方向示例，不代表已开发、已发布或已选定交付顺序。', 'warning')}
      </section>
      <section class="ae-card studio-section platform-section">
        <div class="platform-top">
          <h3>Web <span class="muted small">HTML · CSS · JavaScript</span></h3>
          <span class="ae-badge ae-success">已实现 · web/v0.1.2_b</span>
        </div>
        <p class="platform-meta">对应设计语言 <code>language/v${esc(T.version)}</code>；交付为静态分发文件 <code>platforms/web/dist/</code>：<code>aether.css</code>、<code>aether-palettes.css</code>、<code>aether-tokens.css</code>、<code>aether.js</code>。无需 Node、构建步骤、CDN、服务器或模块加载；<code>aether-palettes.css</code> 在 <code>aether.css</code> 之后加载。</p>
        <div class="table-wrap table-wrap--wide" role="region" aria-label="Web 映射表" tabindex="0">
          <table class="ae-table">
            <thead><tr><th scope="col">共享语义</th><th scope="col">Web 映射与实现</th><th scope="col">说明 / 验证</th></tr></thead>
            <tbody>${webRows}</tbody>
          </table>
        </div>
        ${alertBox('本 Studio 页面自身引用 <code>../platforms/web/dist/aether.css</code>、<code>aether-palettes.css</code> 与 <code>aether.js</code>，可直接通过 <code>file://</code> 离线打开。')}
      </section>
      ${PLANNED_PLATFORMS.map(renderPlannedPlatform).join('')}
    </div>`;
  }

  /* ---------- Differences & boundaries ---------- */

  function renderBoundaries() {
    const sm = T.surfaceModes;
    const tl = T.transparencyLevels;
    const rt = T.reducedTransparency;
    const sp = T.spatial;
    const paletteApi = T.paletteApi;

    const axes = [
      [`主题 <code>${esc(paletteApi.themeAttribute)}</code>`, `light / dark；默认 ${esc(T.defaults.theme)}；只选择明暗语义色角色。`],
      [`色卡 <code>${esc(paletteApi.attribute)}</code>`, `${paletteApi.values.join(' / ')}；默认 ${esc(paletteApi.default)}；未知值回退 ${esc(paletteApi.unknownValue)}；与主题独立（themePaletteIndependent = ${String(paletteApi.themePaletteIndependent)}）。`],
      [`表面材质 <code>${esc(sm.attribute)}</code>`, `${sm.values.join(' / ')}；默认 ${esc(sm.default)}；根级选择应用于所有组件，局部可覆盖（localOverridePriority = ${String(sm.localOverridePriority)}）。`],
      [`透明度配置 <code>${esc(tl.attribute)}</code>`, `${tl.overrideValues.join(' / ')}；默认 ${esc(tl.default)}；与表面材质叠加（${esc(sm.transparencyProfile)}）；二者命名相似但语义不同。`],
      [`减少透明度 <code>${esc(rt.attributeValue)}</code>`, `blur ${rt.blur}、fillOpacity ${rt.fillOpacity}、priority ${esc(rt.priority)}；优先于普通表面与透明度选择，局部玻璃选择不能覆盖。`],
      ['折射强度', `${esc(sm.refraction)}；可选的屏幕空间 / 三维效果，不属于 surface 或 transparency，Web 侧仅 H5 玻璃方砖探索方向。`],
      ['密度、圆角、空间姿态', `密度 ${Object.keys(T.density).join(' / ')}；圆角 ${Object.keys(T.radiusModes).join(' / ')}；空间姿态 spatial.enabled = ${String(sp.enabled)}（可选实验轴，默认关闭）。`]
    ].map((axis, index) =>
      `<div class="axis-card"><h4><span class="axis-num" aria-hidden="true">${index + 1}</span>${axis[0]}</h4><p>${axis[1]}</p></div>`
    ).join('');

    const attrRows = [
      ['<code>data-ae-theme</code>', '<code>html</code>', 'light / dark', `选择明暗语义色角色；默认 light。`],
      ['<code>data-ae-palette</code>', '<code>html</code>', paletteApi.values.join(' / '), `覆盖配对语义色与数据色；默认 ${paletteApi.default}；未知值回退 ${paletteApi.unknownValue}；aether-palettes.css 在 aether.css 之后加载；与主题独立。`],
      ['<code>data-ae-surface</code>', 'html 或局部组件', sm.values.join(' / '), `表面填充与背景模糊；默认 ${sm.default}；局部显式覆盖优先于全局。`],
      ['<code>data-ae-transparency</code>', 'html 或局部组件', `${tl.overrideValues.join(' / ')}；reduced`, `透明度档位与无障碍实色回退；默认 ${tl.default}；reduced 优先级 ${rt.priority}，优先于普通表面与透明度选择。`],
      ['<code>data-ae-radius</code>', 'html 或局部组件', Object.keys(T.radiusModes).join(' / '), `全局圆角等级与局部覆盖；默认 ${T.defaults.radius}。`],
      ['<code>data-ae-density</code>', 'html（根级）', Object.keys(T.density).join(' / '), `控件高度与卡片内边距；默认 ${T.defaults.density}。`],
      ['<code>data-ae-spatial</code>、<code>data-ae-pose</code>、<code>data-ae-depth</code>、<code>data-ae-breathe</code>', '<code>.ae-spatial-scene</code>（实验展示）', 'on / off、sidebar / card / dock 等', `可选 Spatial 2D 展示原型；spatial.enabled = ${String(sp.enabled)}（默认关闭），不属于跨端通用实现。`]
    ].map(row => `<tr><td>${row[0]}</td><td>${row[1]}</td><td>${row[2]}</td><td>${esc(row[3])}</td></tr>`).join('');

    const varRows = [
      ['<code>themes.light.color.onPrimary</code>', esc(T.themes.light.color.onPrimary), '<code>--ae-on-primary</code>'],
      ['<code>themes.dark.color.dataBlue</code>', esc(T.themes.dark.color.dataBlue), '<code>--ae-data-blue</code>'],
      ['<code>radius.md</code>', `${T.radius.md} px`, '<code>--ae-radius-md</code>'],
      ['<code>radius.xl</code>', `${T.radius.xl} px`, '<code>--ae-radius-xl</code>'],
      ['<code>radiusModes.subtle</code>', `panel ${T.radiusModes.subtle.panel} / control ${T.radiusModes.subtle.control} / micro ${T.radiusModes.subtle.micro}`, '<code>--ae-radius-subtle-panel</code> · <code>--ae-radius-subtle-control</code> · <code>--ae-radius-subtle-micro</code>'],
      ['<code>shadow</code>', '2 层（近 / 远）', '<code>--ae-shadow</code>'],
      ['<code>shadowDirectional.light</code>', esc(fmtShadowLayer(T.shadowDirectional.light)), '<code>--ae-shadow-directional</code>'],
      ['<code>typography.font</code>', `${T.typography.font.slice(0, 3).map(esc).join(', ')} …`, '<code>--ae-font</code>'],
      ['<code>motion.fast</code> / <code>motion.slow</code>', `${T.motion.fast} / ${T.motion.slow} ms`, '<code>--ae-fast</code> / <code>--ae-slow</code>'],
      ['<code>motion.ease</code>', `cubic-bezier(${esc(T.motion.ease.join(', '))})`, '<code>--ae-ease</code>'],
      ['<code>density.comfortable</code>', `controlHeight ${T.density.comfortable.controlHeight} / cardPadding ${T.density.comfortable.cardPadding}`, '<code>--ae-control-height</code> / <code>--ae-card-padding</code>'],
      ['<code>surfaceModes.modes.*.opacity</code>', 'solid 100% · mica 84/88% · frosted 40/52% · ultra 18/30%', '<code>--ae-surface-opacity-*</code> 与 <code>--ae-fill-*</code>（与 <code>--ae-transparency-*</code> 组合）']
    ].map(row => `<tr><td>${row[0]}</td><td>${row[1]}</td><td>${row[2]}</td></tr>`).join('');

    const a11yRows = [
      ['Web / HTML、CSS、JS', '键盘焦点、读屏、<code>prefers-reduced-motion</code>、<code>prefers-reduced-transparency: reduce</code>、<code>prefers-contrast: more</code>、<code>forced-colors: active</code>、浏览器缩放与触屏', '无 <code>backdrop-filter</code> / <code>color-mix</code> → 实色；减少透明 / 高对比 / 强制颜色 → 关闭模糊使用实色；减少动效 → 0ms 与静态终态；<code>file://</code> 离线可用。'],
      ['Apple / SwiftUI', 'VoiceOver、动态字体（Dynamic Type）、Reduce Motion、Reduce Transparency、安全区与键盘焦点', 'Reduce Transparency → 实色系统颜色；Reduce Motion → 取消非必要位移 / 弹跳 / 循环；空间能力不足 → 平面版。'],
      ['Android / Compose', 'TalkBack、系统返回、触控热区（方向示例 48 dp）、系统字号缩放、低端设备降级', '模糊 / 透明不受支持 → 实色回退；减少透明 → 不透明；减少动效 → 直接呈现终态。'],
      ['Windows / WinUI', 'Narrator（讲述人）、高 DPI / 缩放、高对比、系统透明效果设置、键盘导航', '透明效果关闭或高对比 → 实色 / 系统画刷；减少动态效果 → 静态终态。'],
      ['Flutter / Dart', '文本缩放、<code>Semantics</code> 语义树、系统返回、像素密度与 golden / 快照差异', '宿主渲染差异记录到发行说明；模糊 / 玻璃不可用 → 实色；语义树与返回行为保持一致。']
    ].map(row => `<tr><td>${row[0]}</td><td>${row[1]}</td><td>${esc(row[2])}</td></tr>`).join('');

    const plannedRows = PLANNED_PLATFORMS.map(platform =>
      `<tr>
        <td>${esc(platform.name)} <span class="muted small">${esc(platform.stack)}</span></td>
        <td><span class="ae-badge ae-warning">未开发</span></td>
        <td>无 <code>platforms/${esc(platform.id)}/</code> 源码 / 包 / 版本 / 测试</td>
        <td>${platform.rows.map(row => row[0]).slice(0, 3).join('、')} 等映射方向示例</td>
      </tr>`
    ).join('');

    const poseText = Object.entries(sp.poseDegrees).map(([part, pose]) =>
      `${part}: ${Object.entries(pose).map(([axis, deg]) => `${axis} ${deg}°`).join(' ')}`
    ).join(' · ');

    return `<div class="view-stack">
      <header class="view-head">
        <h2>差异与边界</h2>
        <p>说明共享语义契约与平台适配层的分工、Web 属性与 CSS 变量映射、未实现平台边界、无障碍与降级差异，以及 Spatial 与透明折砖等实验轴。只读阶段不提供编辑 / 导出。</p>
      </header>

      <section class="ae-card ae-tint-mist studio-section">
        <div class="section-heading"><h3>共享语义契约与平台适配层</h3><span class="ae-badge">边界</span></div>
        <p class="section-intro">Aether 是跨平台设计语言，不等于 Web CSS 主题，也不绑定某一种编程语言。共享层定义“各端必须表达什么”，不要求各端使用相同控件实现、渲染技术或像素值；一致性来自语义、状态和结果一致。</p>
        <div class="stat-grid">
          <div class="tile">
            <h4 class="subheading" style="margin-top:0">共享设计语言层</h4>
            <ul class="plain-list">
              <li>设计角色及关系：颜色、排版、间距、密度、圆角、材质、光照、层级和动效。</li>
              <li>组件意图、组成、状态、触发条件、禁用规则、键盘 / 触控行为及可访问名称。</li>
              <li>主题、色卡、表面材质、透明度与减少透明度回退的独立语义。</li>
              <li>跨端一致性测试规则、版本兼容策略与变更记录。</li>
            </ul>
            <p class="small muted" style="margin:.6rem 0 0">不得要求运行时依赖 Web API、浏览器 DOM、某个 UI 框架或某一端独有的单位与导航模型。</p>
          </div>
          <div class="tile">
            <h4 class="subheading" style="margin-top:0">平台适配层</h4>
            <ul class="plain-list">
              <li>用本平台的语言、工具链和系统原语实现共享语义。</li>
              <li>可改变布局细节、点击热区、转场形式或控件外观。</li>
              <li>必须保持任务意图、状态反馈、可访问性与结果一致。</li>
              <li>应能回答：token 来自什么语义角色、按什么平台规则映射、什么系统条件会覆盖、如何验证最终合成效果。</li>
            </ul>
            <p class="small muted" style="margin:.6rem 0 0">平台不能直接导入另一个平台的运行时；适配层不得悄悄重定义共享语义。</p>
          </div>
        </div>
      </section>

      <section class="ae-card studio-section">
        <div class="section-heading"><h3>独立外观控制轴与优先级</h3><span class="ae-badge">不得互为别名</span></div>
        <p class="section-intro">显式局部设置优先于对应全局视觉设置；系统 / 应用级无障碍回退优先于两者。一个轴的值变化不应意外改变其他轴，例如折射强度不能改变文字色或透明度档位。</p>
        <div class="axis-grid">${axes}</div>
        ${alertBox('优先级：<strong>系统 / 应用级无障碍回退</strong>（<code>reduced</code>、<code>prefers-reduced-transparency</code>、<code>prefers-contrast</code>、<code>forced-colors</code>）&gt; <strong>显式局部设置</strong>（组件上的同名属性）&gt; <strong>全局默认 / 主题</strong>。')}
      </section>

      <section class="ae-card ae-tint-peach studio-section">
        <div class="section-heading"><h3>Web 属性与 CSS 变量映射</h3><span class="ae-badge">Web v0.1.2_b</span></div>
        <p class="section-intro">Web 参考实现通过根级与局部 <code>data-ae-*</code> 属性暴露共享控制轴；颜色角色与设计值以 <code>--ae-*</code> CSS 自定义属性提供。变量名规则：角色驼峰转短横线并加 <code>--ae-</code> 前缀（<code>onPrimary</code> → <code>--ae-on-primary</code>）。</p>
        <div class="table-wrap table-wrap--wide" role="region" aria-label="Web data-ae 属性映射" tabindex="0">
          <table class="ae-table">
            <thead><tr><th scope="col">属性</th><th scope="col">位置</th><th scope="col">取值</th><th scope="col">语义与优先级</th></tr></thead>
            <tbody>${attrRows}</tbody>
          </table>
        </div>
        <h4 class="subheading">Token → CSS 变量映射示例</h4>
        <div class="table-wrap table-wrap--wide" role="region" aria-label="CSS 变量映射示例" tabindex="0">
          <table class="ae-table">
            <thead><tr><th scope="col">Token 路径</th><th scope="col">快照值 / 说明</th><th scope="col">Web CSS 变量</th></tr></thead>
            <tbody>${varRows}</tbody>
          </table>
        </div>
        <p class="section-intro small" style="margin:.75rem 0 0">完整独立变量表见 <code>platforms/web/dist/aether-tokens.css</code>；共享角色名以 <code>foundations/tokens.json</code> 为准，CSS 变量名不是跨端共享规范。</p>
      </section>

      <section class="ae-card studio-section">
        <div class="section-heading"><h3>未实现平台边界</h3><span class="ae-badge ae-warning">4 个规划中平台</span></div>
        <p class="section-intro">当前已落地并实测的参考实现只有 Web。以下平台没有任何可导入的实现；设计方向示例不代表已开发或已选定交付顺序。</p>
        <div class="table-wrap table-wrap--wide" role="region" aria-label="未实现平台清单" tabindex="0">
          <table class="ae-table">
            <thead><tr><th scope="col">平台 / 语言</th><th scope="col">状态</th><th scope="col">仓库与交付</th><th scope="col">现有资料</th></tr></thead>
            <tbody>${plannedRows}</tbody>
          </table>
        </div>
        ${alertBox('未更新平台继续声明其所实现的语言版本。修改共享契约前需列出受影响平台；各适配层可独立采纳，但不得悄悄重定义共享语义。')}
      </section>

      <section class="ae-card ae-tint-mist studio-section">
        <div class="section-heading"><h3>无障碍与降级差异</h3><span class="ae-badge">平台质量底线</span></div>
        <p class="section-intro">各端共享以下质量底线，再由平台原生能力实现对应检查与降级；不得以一次桌面浏览器截图代表跨平台验收。</p>
        <ul class="plain-list">
          <li><span>可读性与对比</span><span>正文文字对比至少 4.5:1；大字与重要非文本界面边界 / 焦点至少 3:1，按最终合成背景测量。</span></li>
          <li><span>键盘与焦点</span><span>纯键盘用户必须在状态变化首帧看到焦点；焦点清楚且不会被遮挡；重要操作不依赖颜色单独表达。</span></li>
          <li><span>系统偏好</span><span>支持系统字号、减少动态效果、减少透明度、高对比 / 强制颜色、方向 / 安全区、输入法与返回导航。</span></li>
          <li><span>能力降级</span><span>玻璃、位移、动画或模糊不受支持时功能仍完整；视觉回退不得删掉内容或交互；材质 / 色彩切换不重置业务数据、输入值、焦点或导航状态。</span></li>
          <li><span>验收记录</span><span>报告须标明实际设备、操作系统、浏览器 / 运行时版本、显示缩放 / 像素密度与未测场景；原生端使用模拟器和至少一类目标真机。</span></li>
          <li><span>三类等价性</span><span>值等价（角色与 token 集合、默认值、单位与系统覆盖可追溯）、行为等价（同一操作同一语义结果、焦点与返回一致）、结果等价（层次、目标操作、对比度与性能达到底线）。</span></li>
        </ul>
        <div class="table-wrap table-wrap--wide" role="region" aria-label="各平台无障碍与降级差异" tabindex="0" style="margin-top:.9rem">
          <table class="ae-table">
            <thead><tr><th scope="col">平台</th><th scope="col">系统级覆盖与检查</th><th scope="col">降级重点</th></tr></thead>
            <tbody>${a11yRows}</tbody>
          </table>
        </div>
      </section>

      <section class="ae-card ae-tint-peach studio-section">
        <div class="section-heading"><h3>实验轴：Spatial 2D 与透明折砖折射</h3><span class="ae-badge ae-warning">可选探索</span></div>
        <div class="grid-cards">
          <div class="tile">
            <h4 class="subheading" style="margin-top:0">Spatial 2D 空间姿态</h4>
            <p class="small muted">先做能独立完成任务的平面版，再给单个场景打开透视；文字、图片与原生控件随面板一起投影并保留原有阅读和操作次序。</p>
            ${kvGrid([
              ['enabled', String(sp.enabled)],
              ['perspective', `${sp.perspective} px`],
              ['poseDegrees', esc(poseText)],
              ['depth', `near ${sp.depth.near} · far ${sp.depth.far}`],
              ['breathe', `enabled ${String(sp.breathe.enabled)} · lift ${sp.breathe.lift} · period ${sp.breathe.period} ms`]
            ])}
            <p class="small muted" style="margin:.6rem 0 0">边界：长文、密集数据和精确输入优先平面版；给投影、柔影与键盘焦点留足空间；空间能力不足、高对比或强制颜色时回到平面；减少动效保留静态姿态；降低透明度使用不透明底；切换视角保留输入值与焦点。快照中 <code>spatial.enabled = ${String(sp.enabled)}</code>，默认关闭。</p>
          </div>
          <div class="tile">
            <h4 class="subheading" style="margin-top:0">透明折砖折射（独立实验轴）</h4>
            <ul class="plain-list">
              <li><span>不是材质别名</span><span>移动 H5 玻璃方砖不是普通 <code>.ae-card.ae-glass</code> 的同义词；若单独实现应使用独立原语。</span></li>
              <li><span>轴职责独立</span><span>透明度轴决定表面填充；折射轴决定背后像素位移。<code>surfaceModes.refraction</code> 明确为 separate axis，不受 surface 模式控制。</span></li>
              <li><span>技术限制</span><span>CSS <code>backdrop-filter</code> 只做模糊 / 滤镜，不提供完整物理折射；SVG displacement 可能局限于同源片段，并需在 Safari / WKWebView / X5 等真机实测。</span></li>
              <li><span>使用边界</span><span>强折射只适合品牌演示，不应默认附加到文本或所有卡片；不可用时回退静态折面 / 高光，不伪称为真实位移。</span></li>
              <li><span>当前状态</span><span>仅 H5 技术调研与实验原型记录（M39），不代表已通过所有移动设备验收；不能宣称已是跨端通用实现或现成平台能力。</span></li>
            </ul>
          </div>
        </div>
        <p class="section-intro small" style="margin:.75rem 0 0">Web 已落地的表面四档与透明三档属于常规运行时能力；Spatial 面板与 H5 玻璃方砖折射属于可选展示 / 实验方向，不可混同为跨端默认能力。</p>
      </section>

      <section class="ae-card studio-section">
        <div class="section-heading"><h3>只读阶段范围与后续规划</h3><span class="ae-badge ae-success">只读</span></div>
        ${alertBox('当前阶段只读：不提供编辑、导出、对比度编辑或 token 转换。Studio 与 Web 静态运行时保持独立，不成为运行时依赖，也不替代各原生库的发布与验证。')}
        <div class="stat-grid" style="margin-top:.85rem">
          <div class="tile">
            <h4 class="subheading" style="margin-top:0">当前可做</h4>
            <ul class="plain-list">
              <li>只读浏览共享语义、平台映射与差异边界。</li>
              <li>切换本页明暗主题、色卡、表面模式、透明度档位、圆角与密度查看状态。</li>
              <li>离线 <code>file://</code> 打开，无 Node、构建、CDN、<code>fetch</code> 或外部资源。</li>
            </ul>
          </div>
          <div class="tile">
            <h4 class="subheading" style="margin-top:0">后续阶段（需 Web 首版用户确认后评估）</h4>
            <ul class="plain-list">
              <li>先确定需要编辑的角色与预览范围。</li>
              <li>在副本上编辑，查看差异与对比度，导出新版本 JSON。</li>
              <li>按已实现平台引入转换预览与快照回归。</li>
              <li>变更经规范评审后进入共享层；各端仍走各自发布流程。</li>
            </ul>
          </div>
        </div>
        <p class="section-intro small" style="margin:.75rem 0 0">版本与发布边界：设计语言与平台库独立语义版本；语义不变修复升补丁，新增兼容角色 / 组件升次版本，破坏性变化需迁移说明；<code>0.x</code> 阶段至少升次版本并标明破坏性变更。回退时整套恢复上一已验证版本，避免混用不同版本的 CSS 与脚本。</p>
      </section>
    </div>`;
  }

  /* ---------- Preview state controls ---------- */

  const DEFAULT_STATE = {
    theme: T.defaults.theme,
    palette: T.defaults.palette,
    surface: T.defaults.surface,
    transparency: T.defaults.transparency,
    radius: T.defaults.radius,
    density: T.defaults.density
  };

  const controls = {
    dark: $('#preview-dark'),
    palette: $('#preview-palette'),
    surface: $('#preview-surface'),
    transparency: $('#preview-transparency'),
    radius: $('#preview-radius'),
    density: $('#preview-density'),
    reset: $('#preview-reset'),
    status: $('#preview-status')
  };

  function readState() {
    return {
      theme: controls.dark.checked ? 'dark' : 'light',
      palette: controls.palette.value,
      surface: controls.surface.value,
      transparency: controls.transparency.value,
      radius: controls.radius.value,
      density: controls.density.value
    };
  }

  function syncPaletteControls(palette) {
    document.querySelectorAll('[data-apply-palette]').forEach(button => {
      const active = button.dataset.applyPalette === palette;
      button.setAttribute('aria-pressed', String(active));
      button.classList.toggle('ae-btn-primary', !active);
      button.classList.toggle('ae-btn-soft', active);
      button.textContent = active ? '已选中预览' : '预览此色卡';
    });
    document.querySelectorAll('[data-palette-card]').forEach(card => {
      const active = card.dataset.paletteCard === palette;
      const badge = card.querySelector('[data-palette-active]');
      if (badge) badge.hidden = !active;
    });
  }

  function updateStatus(state) {
    const paletteLabel = (T.palettes[state.palette] && T.palettes[state.palette].label) || state.palette;
    const surfaceLabel = (T.surfaceModes.modes[state.surface] && T.surfaceModes.modes[state.surface].label.zh) || state.surface;
    const transparencyLabel = state.transparency === T.reducedTransparency.attributeValue
      ? 'reduced · 无障碍实色回退'
      : `${(T.transparencyLevels.levels[state.transparency] && T.transparencyLevels.levels[state.transparency].label.zh) || state.transparency}（${state.transparency}）`;
    const radiusLabel = { default: 'default · 组件默认', subtle: 'subtle · 小圆角', none: 'none · 无圆角' }[state.radius] || state.radius;
    const densityLabel = { compact: 'compact · 紧凑', comfortable: 'comfortable · 舒适', spacious: 'spacious · 宽松' }[state.density] || state.density;
    controls.status.textContent = `当前查看：${state.theme === 'dark' ? '深色 dark' : '浅色 light'} · 色卡 ${paletteLabel}（${state.palette}）· 表面 ${surfaceLabel}（${state.surface}）· 透明度 ${transparencyLabel} · 圆角 ${radiusLabel} · 密度 ${densityLabel}。仅本页预览，快照未修改。`;
  }

  function applyState() {
    const state = readState();
    root.dataset.aeTheme = state.theme;
    root.dataset.aePalette = state.palette;
    root.dataset.aeSurface = state.surface;
    root.dataset.aeTransparency = state.transparency;
    root.dataset.aeRadius = state.radius;
    root.dataset.aeDensity = state.density;
    syncPaletteControls(state.palette);
    updateStatus(state);
  }

  function initControls() {
    controls.dark.checked = DEFAULT_STATE.theme === 'dark';
    controls.palette.value = DEFAULT_STATE.palette;
    controls.surface.value = DEFAULT_STATE.surface;
    controls.transparency.value = DEFAULT_STATE.transparency;
    controls.radius.value = DEFAULT_STATE.radius;
    controls.density.value = DEFAULT_STATE.density;

    [controls.dark, controls.palette, controls.surface, controls.transparency, controls.radius, controls.density].forEach(control => {
      control.addEventListener('change', applyState);
    });

    controls.reset.addEventListener('click', () => {
      controls.dark.checked = DEFAULT_STATE.theme === 'dark';
      controls.palette.value = DEFAULT_STATE.palette;
      controls.surface.value = DEFAULT_STATE.surface;
      controls.transparency.value = DEFAULT_STATE.transparency;
      controls.radius.value = DEFAULT_STATE.radius;
      controls.density.value = DEFAULT_STATE.density;
      applyState();
    });

    $('#view-tokens').addEventListener('click', event => {
      const button = event.target.closest('[data-apply-palette]');
      if (!button) return;
      controls.palette.value = button.dataset.applyPalette;
      applyState();
    });
  }

  function setVersionText() {
    const badge = $('#studio-version-badge');
    if (badge) badge.textContent = `只读 · v${T.version}`;
    const footer = $('#footer-version');
    if (footer) footer.textContent = `v${T.version}`;
  }

  setVersionText();
  $('#view-overview').innerHTML = renderOverview();
  $('#view-tokens').innerHTML = renderTokens();
  $('#view-platforms').innerHTML = renderPlatforms();
  $('#view-boundaries').innerHTML = renderBoundaries();
  initControls();
  applyState();
}());
