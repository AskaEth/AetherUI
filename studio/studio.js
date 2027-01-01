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
      ['Web / HTML、CSS、JS', '<code>web/v0.2.0</code>', '<span class="ae-badge ae-success">已实现</span>', '<code>platforms/web/dist/</code> 离线运行时与 <code>@askaeth/aether-ui@0.2.0</code> 同步，支持侧栏导航、选择与日期控件、分组入场和同源跨文档过渡'],
      ['JVM / Java 17、Swing', '<code>v0.1.0</code>', '<span class="ae-badge ae-success">已实现</span>', '<code>platforms/jvm/</code> 零外部依赖源码包（包名 <code>aether.ui</code>），含 <code>AetherChart</code> / <code>AetherPathListEditor</code>、<code>AetherEmptyState</code> / <code>AetherStat</code> / <code>AetherSummary</code> / <code>AetherDetailHeader</code>、<code>AetherContentPanel</code> / <code>AetherDrawer</code> 与 <code>AetherSkeleton</code> / <code>AetherSpinner</code> 等组件，headless 验证 2361 项通过'],
      ['Go / Go 1.27 标准库', '<code>v0.1.0</code>', '<span class="ae-badge ae-success">已实现</span>', '<code>platforms/go/</code> 零外部依赖源码包（包名 <code>aetherui</code>），含 <code>AetherDrawer</code> 等组件，<code>go vet</code> / <code>go test</code> 通过'],
      ['Python / Python 3 标准库', '<code>v0.1.0</code>', '<span class="ae-badge ae-success">已实现</span>', '<code>platforms/python/aether_ui/</code> 零外部依赖源码包（包名 <code>aether_ui</code>，标准库即时绘制），含 <code>GlassCard</code> / <code>AetherButton</code> / <code>AetherBadge</code> / <code>AetherSwitch</code> / <code>AetherLabel</code> / <code>AetherCheckbox</code> / <code>AetherRadio</code> / <code>AetherRadioGroup</code> / <code>AetherSlider</code> / <code>AetherProgress</code> / <code>AetherAlert</code> / <code>AetherTabs</code> / <code>AetherTextField</code> / <code>AetherTextArea</code> / <code>AetherSelect</code> / <code>AetherDialog</code> / <code>AetherToast</code> / <code>AetherEmptyState</code> / <code>AetherStat</code> / <code>AetherSummary</code> / <code>AetherDetailHeader</code> / <code>AetherContentPanel</code> / <code>AetherPathListEditor</code> / <code>AetherMenu</code> / <code>AetherTable</code> / <code>AetherCodeCard</code> / <code>AetherChart</code> / <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code> / <code>AetherDrawer</code> / <code>AetherSkeleton</code> / <code>AetherSpinner</code>，140 tests 通过'],
      ['Unity / C#、UI Toolkit', '<code>v0.1.1</code>', '<span class="ae-badge ae-success">已实现</span>', '<code>platforms/unity/</code> UPM 包 <code>com.askaeth.aether-ui</code>（Unity 2022.3，零外部依赖，命名空间 <code>Aether.UI</code>）；<code>Runtime/Core</code> 令牌 / 五套色卡 / 主题与覆盖 / 表面解析 / 圆角 / 动效与 <code>Runtime/Components</code> 完整 UI Toolkit 组件集（首批控件 <code>AetherCard</code> / <code>AetherButton</code> / <code>AetherBadge</code> / <code>AetherAlert</code> / <code>AetherSwitch</code> / <code>AetherCheckbox</code> / <code>AetherRadio</code> / <code>AetherSlider</code> / <code>AetherProgress</code> / <code>AetherTextField</code> / <code>AetherTextArea</code> / <code>AetherSelect</code> / <code>AetherTabs</code> / <code>AetherList</code>；浮层 <code>AetherDialog</code> / <code>AetherDrawer</code> / <code>AetherToast</code> / <code>AetherMenu</code>；布局外壳 <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>；加载 <code>AetherSkeleton</code> / <code>AetherSpinner</code>；数据展示 <code>AetherTable</code> / <code>AetherCodeCard</code> / <code>AetherChart</code>；内容表面 <code>AetherEmptyState</code> / <code>AetherStat</code> / <code>AetherSummary</code> / <code>AetherDetailHeader</code> / <code>AetherContentPanel</code>；路径 <code>AetherPathListEditor</code>、媒体 <code>AetherVideoPlayer</code>（含直播 UI）与动态动效辅助 <code>AetherMotion</code>），Unity Editor 6000.7.1f1 本地批处理通过 11 个套件共 9869 项检查；<code>AetherVideoPlayer</code> 需宿主启用 <code>com.unity.modules.video</code>（不捆绑播放库，直播无 DVR）'],
      ['Qt / Qt Quick、QML', '<code>qt/v0.1.0</code>', '<span class="ae-badge ae-success">已实现</span>', '<a href="../showcase/qt/index.html">Qt 原生画廊截图</a> · <code>Aether.UI</code> 组件库与可选的 <code>Aether.Media</code> 播放器模块'],
      ['tools / token-check', '<code>v0.1.0</code>', '<span class="ae-badge ae-tint-mist">工具 · 已实现</span>', 'Python 3 标准库只读令牌对齐校验；Web 474 + JVM 323 + Go 471 + Python 546 + 预览端 5 = 1819 项全部通过；Unity 与 Qt 目录暂无校验器，动态跳过并报告'],
      ...PREVIEW_SUMMARY.map(platform => [
        platform.name, '—', '<span class="ae-badge ae-tint-mist">开发预览</span>', esc(platform.note)
      ]),
      ...PLANNED_SUMMARY.map(platform => [
        platform.name, '—', `<span class="ae-badge ae-warning">${esc(platform.badge)}</span>`, esc(platform.note)
      ])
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
      ['密度 / 圆角 / 空间姿态', `密度 ${Object.keys(T.density).join(' / ')}；圆角 ${Object.keys(T.radiusModes).join(' / ')}；空间姿态 Spatial 2D 默认关闭（spatial.enabled = ${String(T.spatial.enabled)}）。`],
      ['容器表面 container', 'Web data-ae-container="on|off"（默认 off）；JVM ContainerMode OFF/ON（容器含 AetherContentPanel / AetherDrawer）；Go ContainerOff/ContainerOn（容器含 AetherDetailHeader / AetherContentPanel / AetherDrawer）；Python ContainerMode OFF/ON（默认 OFF，容器含 GlassCard、AetherTabs 标签栏、布局外壳 AetherTopbar / AetherBottombar / AetherSidebar、AetherDrawer、AetherEmptyState / AetherStat / AetherSummary / AetherDetailHeader / AetherContentPanel / AetherPathListEditor、AetherTable / AetherCodeCard / AetherChart）；Unity AetherContainerMode Off/On（默认 Off，容器含 AetherCard、AetherTabs 标签栏、AetherList、AetherDrawer、AetherTopbar / AetherBottombar / AetherSidebar、AetherTable、AetherCodeCard、AetherChart、AetherEmptyState、AetherStat、AetherSummary、AetherDetailHeader（封面始终保留）、AetherContentPanel、AetherPathListEditor 与 AetherVideoPlayer，AetherMotion 为纯辅助类不读取容器轴，不改变表面 / 透明 / 圆角解析）；JVM / Go / Python 的骨架与加载指示器为平面元素不绘制容器外壳（Python 仅响应局部 surface / transparency / radius 覆盖）；Python 的控件与 AetherSelect 下拉列表 / AetherDialog / AetherToast / AetherMenu 浮层保持自身表面；Unity 的控件与 AetherSelect 下拉菜单、AetherDialog / AetherToast / AetherMenu 浮层保持自身表面，AetherSkeleton / AetherSpinner 为平面加载元素不读取容器轴；Qt 使用 AetherTheme.containers 和卡片的 container 属性。只控制容器型组件外壳，局部覆盖优先且不向普通子组件继承；不改变 surface / transparency / radius 与色卡。']
    ].map((axis, index) => `<div class="axis-card"><h4><span class="axis-num" aria-hidden="true">${index + 1}</span>${esc(axis[0])}</h4><p>${esc(axis[1])}</p></div>`).join('');

    return `<div class="view-stack">
      <header class="view-head">
        <h2>概览</h2>
        <p>Aether Studio 只读版集中展示跨端设计语言基线、已交付组件库、开发预览与规划方向。Studio 本身不成为任何平台的运行时依赖；当前阶段只读，不提供编辑或导出。</p>
      </header>
      <div class="stat-grid">
        <div class="tile">
          <p class="stat-label">发行基线</p>
          <p class="stat-value">language/v${esc(T.version)} → web/v0.2.0 · Unity 0.1.1 · JVM / Go / Python / Qt 0.1.0</p>
          <p class="stat-note">平台库独立发版。当前 Web 和 Unity 均支持页面切换、跨页保留与排列方向。</p>
        </div>
        <div class="tile">
          <p class="stat-label">已交付组件库</p>
          <p class="stat-value">${IMPLEMENTED_PLATFORMS.length} / ${PLATFORM_TOTAL_COUNT}</p>
          <p class="stat-note">另有 ${PREVIEWS.length} 套开发预览和 ${PLANNED_PLATFORMS.length} 套待开发。Qt 的三个桌面目标共用一套组件库。</p>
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
        <p class="section-intro">共享的设计语言版本与平台库版本分别声明，例如 <code>language/v${esc(T.version)}</code> 对应 <code>web/v0.2.0</code> 与 Unity 的 <code>unity/v0.1.1</code> 及 JVM / Go / Python 的 <code>0.1.0</code>；各端可按需采纳，不要求同时发布。JVM、Go、Python 与 tools 当前版本 <code>0.1.0</code> 以源码包交付，Unity 当前版本 <code>0.1.1</code> 以 UPM 包 <code>com.askaeth.aether-ui</code>（<code>platforms/unity/</code>）交付，对应标签 <code>unity/v0.1.1</code> 与 <a href="https://github.com/AskaEth/AetherUI/releases/tag/unity/v0.1.1">GitHub Release</a>，UPM 安装使用 Git URL <code>https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1</code> 或 Release 提供的 tarball <code>com.askaeth.aether-ui-0.1.1.tgz</code>（发布说明见 <a href="../docs/release-unity-v0.1.1.md">docs/release-unity-v0.1.1.md</a>）。</p>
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
        <div class="section-heading"><h3>独立外观控制轴与容器表面开关</h3><span class="ae-badge">不得互为别名</span></div>
        <p class="section-intro">这些控制轴相互独立，一个轴的值变化不应意外改变其他轴；显式局部设置优先于对应全局视觉设置，系统/应用级无障碍回退优先于两者。已交付平台及五个开发预览的容器表面默认关闭；Studio 本页为保持结构卡片、表格与表面预览可见，在根级设置 <code>data-ae-container="on"</code>，不属于共享默认值。</p>
        <div class="axis-grid">${axes}</div>
      </section>

      <section class="ae-card studio-section">
        <div class="section-heading"><h3>如何阅读本 Studio</h3><span class="ae-badge ae-success">只读</span></div>
        ${alertBox('只读阶段不提供编辑、导出或 token 转换。顶部的主题、色卡、表面、透明度、圆角与密度只切换本页查看状态（写入根级 <code>data-ae-*</code> 属性），不会修改嵌入快照、共享 token 或任何平台实现。')}
        <ul class="plain-list" style="margin-top:.8rem">
          <li><span>令牌</span><span>浏览颜色、五套色卡、材质与光照、表面模式、透明度档位、圆角、密度、字体排版与动效；点击色卡可立即预览。</span></li>
          <li><span>平台映射</span><span>查看已交付组件库和开发预览的覆盖范围、验证结果，以及待开发平台的设计示例。</span></li>
          <li><span>差异与边界</span><span>查看共享语义契约与平台适配层边界、容器表面开关的跨端语义、Web 属性与 CSS 变量映射、无障碍与降级差异、Spatial 与透明折砖实验轴，以及只读阶段范围。</span></li>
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

  const IMPLEMENTED_PLATFORMS = [
    { name: 'Web / HTML、CSS、JavaScript', version: 'web/v0.2.0', status: 'implemented', note: 'platforms/web/dist/ 静态分发与 npm 包 @askaeth/aether-ui@0.2.0，可直接 file:// 打开' },
    { name: 'JVM / Java 17、Swing', version: 'v0.1.0', status: 'implemented', note: 'platforms/jvm/ 零外部依赖源码包（aether.ui）；ContainerMode、布局外壳、Menu / Table / CodeCard / Chart / PathListEditor、EmptyState / Stat / Summary / DetailHeader、ContentPanel / Drawer、Skeleton / Spinner 与高级控件；headless 验证 2361 项通过' },
    { name: 'Go / Go 1.27 标准库', version: 'v0.1.0', status: 'implemented', note: 'platforms/go/ 零外部依赖源码包（aetherui）；ContainerMode、布局外壳、Menu、Table、CodeCard / Chart、EmptyState / Stat / Summary / DetailHeader / ContentPanel / Drawer / PathListEditor、Skeleton / Spinner 与基础/高级绘制控件；go vet / go test 通过' },
    { name: 'Python / Python 3 标准库', version: 'v0.1.0', status: 'implemented', note: 'platforms/python/aether_ui/ 零外部依赖源码包（aether_ui）；ContainerMode、tokens / theme / palette / surface / render / font / inputs / overlays / content / contentpanel / patheditor / menu / table / codecard / chart / layout / drawer / skeleton / spinner、GlassCard / Button / Badge / Switch / Label / Checkbox / Radio / RadioGroup / Slider / Progress / Alert / Tabs / TextField / TextArea / Select / Dialog / Toast / EmptyState / Stat / Summary / DetailHeader / ContentPanel / PathListEditor / Menu / Table / CodeCard / Chart / Topbar / Bottombar / Sidebar / Drawer / Skeleton / Spinner、showcase PNG 导出；140 tests 通过' },
    { name: 'Unity / C#、UI Toolkit', version: 'v0.1.1', status: 'implemented', note: 'platforms/unity/ UPM 包 com.askaeth.aether-ui（Unity 2022.3，零外部依赖，命名空间 Aether.UI）；Runtime/Core token / 五套色卡 / 主题与覆盖 / 表面解析 / 圆角 / 动效 + Runtime/Components 完整 UI Toolkit 组件集（首批控件 Card / Button / Badge / Alert / Switch / Checkbox / Radio / Slider / Progress / TextField / TextArea / Select / Tabs / List；浮层 Dialog / Drawer / Toast / Menu；布局外壳 Topbar / Bottombar / Sidebar；加载 Skeleton / Spinner；数据 Table / CodeCard / Chart；内容 EmptyState / Stat / Summary / DetailHeader / ContentPanel；路径 PathListEditor；媒体 VideoPlayer（含直播 UI）；动态动效 Motion）；Unity Editor 6000.7.1f1 本地批处理通过 11 个套件共 9869 项检查；无真实 backdrop blur/阴影/UXML·USS 资源，无语法高亮与图表指针 tooltip，无障碍读屏节点与系统偏好需宿主接入；VideoPlayer 反射后端需宿主启用 com.unity.modules.video（不捆绑播放库）、直播无 DVR/直播边缘/无字幕轨道解析；Spatial 2D 与其余通用媒体组件（媒体列表等）未实现' },
    { name: 'Qt / Qt Quick、QML', version: 'qt/v0.1.0', status: 'implemented', note: '同一套 QML 和 C++ 源码可在 Linux、Windows 和 macOS 上分别构建，目前仅在 ARM64 Linux 上实测。' },
  ];

  const WEB_MAPPINGS = [
    ['颜色 <code>themes.*.color</code>', '<code>--ae-&lt;role&gt;</code> CSS 自定义属性，驼峰转短横线（<code>onPrimary</code> → <code>--ae-on-primary</code>）', '<code>aether.css</code> 与 <code>aether-palettes.css</code> 提供 light / dark 与五套色卡'],
    ['主题与色卡', '<code>&lt;html data-ae-theme="light|dark" data-ae-palette="default|ice|blush|twilight|midnight"&gt;</code>', '主题与色卡独立；色卡只替换语义色与数据色，不改变透明度与模糊职责'],
    ['尺寸、密度与圆角', 'CSS px；<code>--ae-control-height</code> 36 / 40 / 44px、<code>--ae-card-padding</code> 16 / 24 / 32px、<code>--ae-radius-*</code>；<code>data-ae-density</code> / <code>data-ae-radius</code>', '全局默认与局部显式覆盖；圆角档位 default / subtle / none'],
    ['排版', '<code>--ae-font</code> 系统字体候选栈；各角色字号 / 行高 / 字重用于组件 CSS', '使用 CSS px，可随浏览器缩放；中文按本机字体回退'],
    ['材质、表面与透明度', '<code>data-ae-surface</code>、<code>data-ae-transparency</code>；<code>--ae-fill-*</code>、<code>--ae-surface-opacity-*</code>；<code>backdrop-filter</code> 与 <code>color-mix</code> 可用时启用', 'reduced / 系统减少透明 / 高对比 / 强制颜色 / 能力缺失 → 实色回退'],
    ['容器表面开关', '<code>&lt;html data-ae-container="on|off"&gt;</code>（默认 <code>off</code>）；元素级 <code>data-ae-container="on|off"</code> 局部覆盖且不向普通子元素继承', '只控制容器型组件外壳；按钮、输入等控件与菜单、对话框、Toast 浮层保持表面；不改变 surface / transparency / radius 与色卡'],
    ['动效', '<code>--ae-fast</code> 140ms、<code>--ae-slow</code> 220ms、<code>--ae-ease</code>、<code>--ae-press-*</code>；<code>prefers-reduced-motion</code> → 0ms', '状态即时更新，减少动效保留静态终态'],
    ['组件与交互', '原生 <code>button</code> / <code>input</code> / <code>select</code> / <code>textarea</code> / <code>dialog</code> / <code>details</code>；<code>.ae-btn</code>、<code>.ae-card</code>、<code>.ae-tabs</code>、<code>.ae-table</code> 等组件样式', '<code>aether.js</code>（经典脚本）提供 tabs、dialog、dropdown、toast、chart、codeCard'],
    ['焦点高光', '左下角 L 形半边长渐隐高光（2px，无整圈环 / 阴影）；非填充控件保持 <code>primary</code>（非法输入切 <code>danger</code>），主 / 危险填充按钮与选中 / 开启的复选框、单选、开关设置 <code>--ae-focus-ring: var(--ae-focus-on-primary)</code> / <code>var(--ae-focus-on-danger)</code>：深色填充配浅色 <code>onPrimary</code> / <code>onDanger</code> 高光，浅色填充配深色约 55% 半透明高光', '五套色卡与深浅主题一致；高对比 / 强制颜色下焦点由系统轮廓表达；次按钮与非填充控件保持 primary / danger'],
    ['无障碍与验证', '键盘焦点、读屏、<code>prefers-reduced-motion</code>、<code>prefers-reduced-transparency</code>、<code>prefers-contrast: more</code>、<code>forced-colors</code>、无模糊 / 无色混合降级', '真实 file:// 离线、键盘、触屏与缩放检查']
  ];

  const JVM_PLATFORM = {
    id: 'jvm',
    name: 'JVM',
    stack: 'Java 17 · Swing',
    version: 'v0.1.0',
    tint: 'ae-tint-mist',
    meta: `对应设计语言 <code>language/v${esc(T.version)}</code>，本包版本 <code>0.1.0</code>；<code>platforms/jvm/</code> 源码包，包名 <code>aether.ui</code>，Java 17 + Swing，零外部依赖。独立实现，不导入 Web 运行时；所有数值在 Java 常量中标注 token 来源路径，验证程序解析 <code>foundations/tokens.json</code> 逐项核对。`,
    rows: [
      ['语言与工具链', 'Java 17 + Swing，包名 <code>aether.ui</code>，零外部依赖；<code>platforms/jvm/src/</code> 源码包', '使用 JDK 17 <code>java</code> / <code>javac</code> 直接编译；无 Gradle / Maven、无外部依赖'],
      ['默认值与外观轴', '<code>Tokens.DEFAULT_*</code>、<code>AetherTheme.defaults()</code>；<code>ThemeMode</code> light / dark；主题含 surface、transparency、radius、density、container 与无障碍标志', '默认 light / default / comfortable / frosted / mica / default；<code>Aether.applyTheme</code> 递归应用到组件树'],
      ['颜色与色卡', '<code>PaletteName</code>（default / ice / blush / twilight / midnight）、<code>Palette</code>、<code>ColorRole</code>（26 个角色）；<code>PaletteValues</code> 由 tokens.json 生成', '5 色卡 × 2 主题 × 26 角色 = 260 色值；含 <code>actionTint</code> 与 4 个数据色；未知色卡回退 <code>default</code>；主题与色卡独立'],
      ['表面模式与嵌套', '<code>SurfaceMode</code> solid / mica / frosted / ultra；填充 1/1、.84/.88、.40/.52、.18/.30；模糊参考 0/10/20/28；<code>controlOpacity</code> action/status 1/1、.92、.86、.82', '<code>GlassCard.setNestingDepth</code> 最多 3 层：Mist/Iris/Peach 混 12%/18%/22%；显式局部 surface 覆盖时跳过自动分层'],
      ['透明度与无障碍回退', '<code>TransparencyLevel</code> mica / frosted / ultra / reduced；<code>AetherTheme.withReducedTransparency(true)</code>、<code>withHighContrast(true)</code>', 'Swing 默认 <code>backdropBlurAvailable=false</code> → 实色填充、模糊 0，保留面内洗色/高光/状态；<code>withBackdropBlurAvailable(true)</code> 仅静态 alpha 近似；reduced / 高对比优先于局部覆盖'],
      ['容器表面开关', '<code>ContainerMode</code> OFF / ON（默认 OFF）；<code>AetherTheme.withContainerMode</code> 全局；<code>AetherComponent.setContainerModeOverride</code> 局部覆盖，<code>null</code> 恢复跟随', '仅 <code>GlassCard</code>、<code>AetherTabs</code> 标签栏、布局外壳 <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>、<code>AetherTable</code>、<code>AetherCodeCard</code>、<code>AetherChart</code>、<code>AetherPathListEditor</code>、<code>AetherEmptyState</code>、<code>AetherStat</code>、<code>AetherSummary</code>、<code>AetherDetailHeader</code>、<code>AetherContentPanel</code> 与 <code>AetherDrawer</code> 遵循；OFF 时不绘制背景 / 渐变 / 模糊 / 阴影，表格表头与斑马行填充同步透明，代码卡片 / 图表 / 路径列表编辑器 / 内容组件 / 内容面板 / 抽屉保留内容层与布局；不改变 surface / transparency / radius 与色卡；不向普通子组件继承；控件与 <code>AetherMenu</code> / 对话框 / Toast 浮层保持自身表面；<code>AetherSkeleton</code> 与 <code>AetherSpinner</code> 为平面元素不绘制容器外壳（忽略 <code>ContainerMode</code>）'],
      ['圆角与密度', '<code>RadiusMode</code> default / subtle / none；<code>RadiusShape</code> panel/control/micro：24/12/8、10/6/3、0/0/0；<code>Density</code> compact 36/16、comfortable 40/24、spacious 44/32；<code>Tokens.SPACING</code> 4/8/12/16/24/32/48', '局部 <code>setRadiusModeOverride</code> 等优先于全局；<code>none</code> 统一直角；密度、点击区域、焦点与状态反馈独立于圆角'],
      ['排版与动效', '<code>Typography.Role</code> 6 角色；Java 逻辑字体 <code>SansSerif</code>（字重 ≥600 取 BOLD，其余 PLAIN）；<code>Motion</code> fast 140ms / slow 220ms / reduced 0 / 按压缩放 .98 · 80ms / <code>releaseEase</code>；<code>Easing</code> 三次贝塞尔', '未实现系统字号缩放与动态字体；减少动效直接到达终态'],
      ['光照、阴影与材质', '<code>Tokens.highlightColor/Opacity</code>、<code>HIGHLIGHT_END</code>、<code>AetherPainter.paintHighlight</code>；<code>ShadowSpec</code>、<code>Tokens.shadows/shadowsFloat/shadowDirectional</code>；<code>ambient</code> tintPairs 与 <code>controlGlass</code> 墨色', '左上受光渐隐至 56%；卡片双层次投影与单向柔影；柔彩磨砂、无实线边框、无内阴影'],
      ['焦点高光', '左下角 L 形半边长渐隐高光（2px，无整圈环 / 阴影）；非填充控件保持 <code>primary</code>（非法输入 <code>danger</code>），主 / 危险填充按钮与选中 / 开启时 primary 填充的控件经 <code>AetherPainter.focusHighlightColor</code> 按填充亮度自适应：深色填充配浅色 <code>onPrimary</code> / <code>onDanger</code> 高光，浅色填充配深色约 55% 半透明高光（覆盖主 / 危险按钮、选中 / 半选复选框、选中单选、开启开关与路径列表编辑器保存按钮）', '高对比模式回退为 3px <code>text</code> 色完整实线轮廓；紧凑控件内嵌 1px 绘制避免被组件边界裁切'],
      ['组件覆盖', '容器与外壳：<code>GlassCard</code>、布局外壳 <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>（独立基类 <code>AetherLayoutShell</code>）、<code>AetherTable</code>、<code>AetherCodeCard</code>、<code>AetherChart</code>（line / area / bar / sparkline）、<code>AetherPathListEditor</code>、<code>AetherEmptyState</code>、<code>AetherStat</code>、<code>AetherSummary</code>、<code>AetherDetailHeader</code>、<code>AetherContentPanel</code>（LEFT / CENTER / RIGHT 对齐）、<code>AetherDrawer</code>（header / body / footer、RIGHT / LEFT 滑入、内部滚动）；加载元素：<code>AetherSkeleton</code>（TEXT / BLOCK / CIRCLE、shimmer / 静态、减少动效回退）、<code>AetherSpinner</code>（ORBIT / PRISM / FOLD / ECHO、SMALL / MEDIUM / LARGE、角度 / 进度）；控件：<code>AetherButton</code>、<code>AetherBadge</code>、<code>AetherSwitch</code>、<code>AetherLabel</code>、<code>AetherTextField</code>、<code>AetherTextArea</code>、<code>AetherSelect</code>、<code>AetherCheckbox</code>、<code>AetherRadio</code> / <code>AetherRadioGroup</code>、<code>AetherSlider</code>、<code>AetherProgress</code>、<code>AetherAlert</code>、<code>AetherTabs</code>；浮层：<code>AetherMenu</code>、<code>AetherDialog</code>、<code>AetherToast</code>（3 条队列）', 'Spatial 2D 尚未实现，<code>spatial</code> token 暂未映射；选择器为单值列表，未实现多选、分组与搜索过滤；菜单为扁平操作列表（无分组标题语义、子菜单与分隔线）；表格未实现排序、分页、列固定与行内编辑；代码卡片为纯文本绘制，未实现 Web 的 js/html/css 词法着色与手动复制文本域回退；图表为 Java2D 自绘，数据表投影随展开纵向增长，未实现 Web 的 SVG 布局细节、触控缩放与完整读屏遍历；路径列表编辑器使用 Swing 行组件与紧凑按钮，默认中文文案（可由 setter 覆盖），未提供 <code>destroy()</code> 生命周期与按页面语言自动切换文案；空状态 / 统计卡 / 摘要 / 详情头 / 内容面板为 Java2D 自绘（字形与 wrap 对齐逻辑字体，未实现 Web 的 SVG 占位与 <code>letter-spacing</code> / <code>clamp()</code> 视口缩放），摘要条目单行省略不自动换行，状态与趋势胶囊固定 12px 字号，内容面板 <code>Align</code> 无过渡动画；抽屉为内联 Swing 面板（不是原生 <code>JDialog</code>，不接管系统窗口层级 / 焦点陷阱，默认完整 PANEL 圆角而非 Web 贴边单侧圆角，正文滚动用透明 <code>JScrollPane</code> + 自绘无箭头滚动条，关闭与页脚按钮为真实 Swing 按钮）；加载骨架与加载指示器均为 Java2D 自绘近似（骨架扫光为线性渐变条带，非 CSS background-position；指示器不读取 CSS perspective / 3D 变换，折叠变体以水平缩放与透明度近似 rotateY），减少动效由宿主 <code>withReducedMotion(true)</code> 设置'],
      ['验证方式', 'JDK 17 <code>javac -Xlint:all</code> 编译；headless 运行 <code>aether.ui.verify.AetherUiVerification</code>，结果 <code>PASSED (2361 checks)</code>', '解析 <code>foundations/tokens.json</code> 逐项校验（260 色值、主题、阴影、圆角、密度、排版、动效、表面/透明/嵌套/容器模式），并用 <code>BufferedImage</code> 对 GlassCard、布局外壳、Menu、Table、CodeCard、Chart、PathListEditor、EmptyState、Stat、Summary、DetailHeader、ContentPanel、Drawer、Skeleton、Spinner 等组件做无头渲染断言，含非填充主色/危险焦点高光与填充控件对比自适应焦点高光断言'],
      ['已知限制', '无真实背景模糊/采样；字体仅逻辑 <code>SansSerif</code>；无障碍与系统偏好需宿主设置，未做完整读屏遍历；布局外壳不内置 sticky/fixed、安全区或 720px 断点自动堆叠；表格未实现排序、分页与列固定，代码卡片未实现词法着色；图表为 Java2D 自绘（无 Web SVG 布局细节、触控缩放与完整读屏遍历）；路径列表编辑器未提供 <code>destroy()</code> 生命周期与自动语言切换；空状态 / 统计卡 / 摘要 / 详情头 / 内容面板为 Java2D 自绘（未实现 Web 的 SVG 占位与 <code>letter-spacing</code> / <code>clamp()</code> 视口缩放），详情头封面图像需宿主以 <code>BufferedImage</code> 提供，摘要条目单行省略不自动换行，状态胶囊与趋势胶囊固定 12px 字号而非响应式缩放，内容面板 <code>Align</code> 无过渡动画；抽屉为内联 Swing 面板而非原生 <code>JDialog</code>，默认完整 PANEL 圆角而非 Web 贴边单侧圆角；加载骨架 / 加载指示器为 Java2D 自绘近似（扫光为线性渐变条带，指示器折叠以水平缩放与透明度近似 rotateY），减少动效需宿主设置 <code>withReducedMotion(true)</code>', '<code>AetherDialog</code> 为组件叠层而非原生 <code>JDialog</code>；<code>AetherToast</code> 无全局定位容器；<code>AetherSelect</code> 真实窗口通过轻量 <code>JPopupMenu</code>；代码卡片复制到系统剪贴板需宿主在 <code>setCopyAction</code> 回调中完成；图表数据表投影未做独立最大高度滚动区；路径列表编辑器编辑 / 查看切换会重建行内控件，宿主需通过 <code>editButton</code> / <code>removeButton</code> / <code>editInput</code> 重新获取；内容组件仅绘制视觉层、不提供点击事件，详情头窄宽叠排需宿主在宽度变化后重新校验首选高度；抽屉不接管系统窗口层级 / 焦点陷阱，正文滚动使用透明 <code>JScrollPane</code> 与自绘无箭头滚动条；加载骨架 / 加载指示器不读取 CSS background-position / perspective / 3D 变换，加载指示器变体仅 2D 近似；未提供 Maven/Gradle 或 JAR 发布元数据']
    ],
    note: '验证记录：OpenJDK 17.0.21.1 headless；<code>build/</code> 产物已忽略并清理，不提交。详细映射与用法见 <code>platforms/jvm/README.md</code>。'
  };

  const GO_PLATFORM = {
    id: 'go',
    name: 'Go',
    stack: 'Go 1.27 · 标准库',
    version: 'v0.1.0',
    tint: 'ae-tint-peach',
    meta: `对应设计语言 <code>language/v${esc(T.version)}</code>，本包版本 <code>0.1.0</code>；<code>platforms/go/</code> 源码包，模块 <code>github.com/AskaEth/AetherUI/platforms/go</code>，包名 <code>aetherui</code>，Go 1.27 + 仅标准库，零外部依赖。独立实现，不导入 Web / JVM 运行时；所有数值在 Go 常量中标注 token 来源路径。`,
    rows: [
      ['语言与工具链', 'Go 1.27 + 仅标准库，零外部依赖；模块 <code>github.com/AskaEth/AetherUI/platforms/go</code>，包名 <code>aetherui</code>；<code>platforms/go/</code> 源码包', '独立模块，不导入 Web / JVM 运行时；测试要求工作树内存在 <code>../../foundations/tokens.json</code>'],
      ['默认值与外观轴', '<code>DefaultTheme()</code> / <code>LightTheme()</code> / <code>DarkTheme()</code>；<code>ThemeMode</code> light / dark；<code>Theme</code> 含主题、色卡、密度、表面、透明、圆角、容器开关与无障碍标志', '默认 light / default / comfortable / frosted / mica / default；主题不可变，<code>With*</code> 返回副本'],
      ['颜色与色卡', '<code>PaletteName</code>（5 套）、<code>PaletteColor</code> / <code>Palette</code>、<code>ColorRole</code>（26 个角色）；<code>palette_data.go</code> 为 <code>[5][2][26]</code> 色值表', '5 色卡 × 2 主题 × 26 角色 = 260 色值；含 <code>actionTint</code> 与 4 个数据色；未知色卡回退 <code>default</code>；主题与色卡独立'],
      ['表面解析与嵌套', '<code>SurfaceMode</code> solid / mica / frosted / ultra；<code>ResolveSurface</code> 组合表面模式 × 透明档 × 无障碍回退；<code>NestedMaxDepth</code> 3 层（12%/18%/22%）', '半透明需同时满足 <code>BackdropBlurAvailable</code>、未开启 <code>ReducedTransparency</code>、透明档非 <code>reduced</code>、表面模式非 <code>solid</code>；否则实色回退（fill 1、blur 0）'],
      ['透明度与回退', '<code>TransparencyLevel</code> mica / frosted / ultra 与 <code>TransparencyReduced</code>；<code>Theme.WithReducedTransparency(true)</code>', '<code>reduced</code> 使用 mica 洗色参数；语义操作/状态面取 <code>max(mode.controlOpacity, level.stateOpacity)</code>；局部覆盖置 <code>nil</code> 恢复跟随'],
      ['容器表面开关', '<code>ContainerMode</code>：<code>ContainerOff</code>（默认）/ <code>ContainerOn</code>（键 <code>off</code> / <code>on</code>）；<code>Theme.WithContainerMode</code>、<code>Theme.WithContainerOverride</code>、<code>ResolveContainerMode(theme, override)</code>；<code>Component.SetContainerModeOverride</code> 局部覆盖', '仅 <code>GlassCard</code>、<code>AetherTabs</code> 标签栏、布局外壳 <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>、<code>AetherTable</code>、<code>AetherCodeCard</code>、<code>AetherChart</code>、<code>AetherEmptyState</code>、<code>AetherStat</code>、<code>AetherSummary</code>、<code>AetherDetailHeader</code>、<code>AetherContentPanel</code>、<code>AetherDrawer</code> 与 <code>AetherPathListEditor</code> 遵循；OFF 不绘制背景、115° 洗色/高光、模糊与阴影，保留 <code>Rect</code>/<code>PreferredSize</code>、内部状态、选中标签表面与下划线，表格表头/斑马行/悬停/选中填充同步透明，代码卡片保留标题、徽标、复制按钮、代码、行号与分隔线，图表保留标题、图例、网格/轴、数据线与摘要，内容组件保留图标圆盘/标题/描述/操作按钮与键值条目，详情头保留封面/眉标/标题/描述/元信息与操作按钮形状，内容面板保留标题/正文与操作按钮形状，抽屉保留标题、折行正文、关闭按钮形状（含悬停/焦点高光）与页脚操作按钮形状，路径列表编辑器保留标题/计数、输入与按钮、行列表及空/错误状态；不参与 <code>ResolveSurface</code>，不改变其他轴与回退；控件与 <code>AetherMenu</code> / <code>AetherSelect</code> 浮层菜单 / 对话框 / Toast 保持自身表面；<code>AetherSkeleton</code> 与 <code>AetherSpinner</code> 为平面加载元素不绘制容器外壳（仅响应局部 surface / transparency / radius 覆盖）'],
      ['圆角与密度', '<code>RadiusSM/MD/LG/XL</code>；<code>RadiusMode</code> default / subtle / none；<code>RadiusShape</code> panel/control/micro：24/12/8、10/6/3、0；<code>Density</code> compact 36/16、comfortable 40/24、spacious 44/32；<code>Spacing</code> 4/8/12/16/24/32/48', '滑块/标签页高度随控件高变化；局部 <code>RadiusOverride</code> 优先于主题；<code>AetherTable</code> 默认取 <code>RadiusLG</code>(16) / subtle 10 / none 0'],
      ['排版与动效', '<code>TypographyRole</code> 6 角色、<code>FontCandidates</code>；内置 5×7 位图字体（ASCII，小写映射大写；非 ASCII 占位方框）；<code>Motion*</code>、<code>Ease</code> / <code>ReleaseEase</code>：fast 140ms、slow 220ms、reduced 0、按压缩放 .98 · 80ms', '标准库不含字体光栅器；无自动换行；过渡进度由宿主驱动'],
      ['绘制核心与材质', '基于 <code>image/draw</code>：抗锯齿 SDF 圆角蒙版、单向柔影（按 <code>ShadowSpec</code> 多层叠加）、115° 三停靠 wash、左上高光、左下角 L 形对比自适应焦点高光、环境背景；<code>HighlightColor/Opacity</code>、<code>Ambient*</code>、<code>TintPair</code>、<code>ControlGlass*</code>、<code>ActionInk/DangerInk/TrackInk</code>', '无实线边框与内阴影；<code>BlurRadius</code> 作为逻辑参考值保留'],
      ['焦点高光', '左下角 L 形半边长渐隐高光（2px，无整圈环 / 阴影）；非填充控件与未选中 / 未开启状态保持 <code>primary</code>（非法输入 <code>danger</code>）；主 / 危险填充按钮与开启开关、选中 / 半选复选框、选中单选等 primary 填充控件按实际填充亮度自适应：深色填充配浅色 <code>onPrimary</code> / <code>onDanger</code> 高光，浅色填充配深色约 55% 半透明高光', '深浅主题与五套色卡一致；<code>ReducedTransparency</code> 回退为不透明实线 L；高对比模式回退为 3px 偏移 3px 的 <code>text</code> 实线轮廓'],
      ['组件覆盖', '<code>GlassCard</code>、布局外壳 <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>、<code>AetherButton</code>、<code>AetherBadge</code>、<code>AetherSwitch</code>、<code>AetherLabel</code>、<code>AetherCheckbox</code>/<code>AetherCheck</code>、<code>AetherRadio</code>/<code>AetherRadioGroup</code>、<code>AetherSlider</code>、<code>AetherProgress</code>、<code>AetherAlert</code>、<code>AetherTabs</code>（仅标签栏）、<code>AetherTextField</code>、<code>AetherTextArea</code>、<code>AetherSelect</code>（闭合框 + <code>DrawMenu</code> 浮层列表）、<code>AetherMenu</code>、<code>AetherTable</code>、<code>AetherCodeCard</code>、<code>AetherChart</code>（line / area / bar / sparkline）、<code>AetherEmptyState</code>、<code>AetherStat</code>、<code>AetherSummary</code>、<code>AetherDetailHeader</code>（折面棱镜 / 可选 <code>image.Image</code> 封面、宽 / 窄叠排）、<code>AetherContentPanel</code>（LEFT / CENTER / RIGHT 对齐）、<code>AetherDrawer</code>（左右侧滑入、header / body / footer、<code>OpenProgress</code> 开合进度、关闭按钮）、<code>AetherSkeleton</code>（text / block / circle、宿主驱动 <code>ShimmerProgress</code>）、<code>AetherSpinner</code>（orbit / prism / fold / echo、<code>Angle</code> / <code>Progress</code>）、<code>AetherPathListEditor</code>、<code>AetherDialog</code>、<code>AetherToast</code>', '所有控件内嵌 <code>Component</code>，支持局部 surface / transparency / radius / container 覆盖；布局外壳持有轻量 <code>LayoutChild</code>；另有 <code>cmd/showcase</code> PNG 导出示例'],
      ['验证方式', '<code>go vet ./...</code> 与 <code>go test ./...</code> 通过（含布局外壳 / Menu / Table / CodeCard / Chart / 内容组件 / 详情头 / 内容面板 / 抽屉 / 骨架 / 加载指示器 / PathListEditor 渲染与状态断言）', '<code>tokens_test.go</code> 直接读取 <code>../../foundations/tokens.json</code> 校验 260 色值与 token 参数（含内容组件、代码卡片、图表、详情头、内容面板、抽屉、骨架与加载指示器指标）；<code>render_test.go</code> 做颜色工具、渲染像素、控件状态、局部覆盖、半透明回退以及代码卡片 / 图表 / 内容组件 / 详情头 / 内容面板 / 抽屉 / 骨架 / 加载指示器 / 路径编辑器布局与状态断言'],
      ['已知限制', '即时绘制库，无事件循环与动画计时器；输入框/文本域/下拉列表/对话框/Toast 为绘制层，不含原生输入、光标/IME、滚动、模态焦点陷阱或真实定时器；代码卡片、图表、内容组件、详情头、内容面板、抽屉、骨架、加载指示器与路径列表编辑器为即时绘制视图，无文本选择、指针查值/键盘导航、可展开数据表或动画', '位图字体仅 ASCII（非 ASCII 占位方框）；无真实背景模糊与背景采样（仅 <code>WithBackdropBlurAvailable(true)</code> 静态近似）；<code>AetherTabs</code> 不内嵌内容面板；<code>AetherAlert</code> 为静态提示条；布局外壳不内嵌任意组件树，不提供 sticky/fixed、安全区或 720px 断点自动堆叠；<code>AetherMenu</code> 为即时绘制浮层（无真实滚动条/子菜单/点击外部收起）；<code>AetherTable</code> 单元格为单行文本（无换行、排序、分页、列宽拖拽与点击事件，滚动由宿主承载）；<code>AetherCodeCard</code> 为纯文本绘制（无 Web 的 js/html/css 词法着色，横向滚动仅维护 <code>ScrollX</code> 裁剪偏移，复制只调用宿主 <code>CopyAction</code>）；<code>AetherChart</code> 不自动计算刻度、不提供缩放/平移与十字参考线，固定 max/mid/min 轴标与三条网格，静态栅格不保证与 Web SVG 逐像素一致；<code>AetherEmptyState</code> / <code>AetherStat</code> / <code>AetherSummary</code> 为静态即时绘制（图标为内置几何装饰 Inbox/Search/Alert/Check，描述按 <code>\\n</code> 换行不自动折词，条目单行截断，不内嵌子控件、图表或点击事件）；<code>AetherDetailHeader</code> 封面占位为内置折面三角几何，<code>CoverImage</code> 接受任意 <code>image.Image</code> 并 cover-fit 裁切（不含解码/缓存/裁剪交互），排版按位图字体折行，操作区仅绘制按钮形状；<code>AetherContentPanel</code> 仅绘制标题/正文/对齐操作形状，不内嵌子组件树，窄屏折行与对齐由 <code>Rect</code> 宽度决定；<code>AetherDrawer</code> 为即时绘制面板，不启动计时器或动画循环（<code>Open</code> / <code>OpenProgress</code> 由宿主写入，<code>StartOpen</code> / <code>StartClose</code> 仅标记开合并于减少动效时直达终态），<code>Body</code> 为位图折行文本而非子组件树、超出可用高度只绘制完整可见行，内部滚动/裁剪与子控件由宿主在 <code>BodyBounds()</code> 内承担，关闭按钮与页脚操作只绘制形状与可访问辅助字符串，不含点击事件/焦点陷阱/键盘分发，宿主经 <code>CloseBounds()</code> / <code>FooterActionBounds(index)</code> 命中测试；<code>AetherSkeleton</code> 与 <code>AetherSpinner</code> 不启动动画或计时器，<code>ShimmerProgress</code> / <code>Angle</code> / <code>Progress</code> 仅保存宿主写入状态，指示器色带/折板投影/同心环用 2D 栅格近似 Web CSS conic-gradient/3D rotateY/perspective，不保证与 Web 或 JVM 逐像素一致；<code>AetherPathListEditor</code> 为即时绘制状态机（无原生输入框、光标/选区/IME/滚动或键盘事件，过渡进度字段由宿主推进，默认文案为 ASCII，行超出 <code>Rect</code> 时裁切）；Spatial 2D 尚未实现']
    ],
    note: '详细 API、绘制核心与用法见 <code>platforms/go/README.md</code>。'
  };

  const PYTHON_PLATFORM = {
    id: 'python',
    name: 'Python',
    stack: 'Python 3 · 标准库',
    version: 'v0.1.0',
    tint: 'ae-tint-mist',
    meta: `对应设计语言 <code>language/v${esc(T.version)}</code>，本包版本 <code>0.1.0</code>；<code>platforms/python/aether_ui/</code> 源码包，包名 <code>aether_ui</code>，Python 3 + 仅标准库，零第三方依赖。独立实现，不导入 Web / JVM / Go 运行时；所有数值在 <code>tokens.py</code> / <code>palette.py</code> 中标注 token 来源，测试用 <code>unittest</code> 直接读取 <code>../../foundations/tokens.json</code> 逐项校验。`,
    rows: [
      ['语言与工具链', 'Python 3 + 仅标准库，零第三方依赖；包名 <code>aether_ui</code>；<code>platforms/python/aether_ui/</code> 源码包', '模块：<code>tokens</code> / <code>theme</code> / <code>palette</code> / <code>color</code> / <code>surface</code> / <code>render</code> / <code>font</code> / <code>easing</code> / <code>components</code> / <code>controls</code> / <code>inputs</code> / <code>overlays</code> / <code>content</code> / <code>contentpanel</code> / <code>patheditor</code> / <code>menu</code> / <code>table</code> / <code>codecard</code> / <code>chart</code> / <code>layout</code> / <code>drawer</code> / <code>skeleton</code> / <code>spinner</code> / <code>showcase</code>；无需安装，直接 <code>from aether_ui import ...</code>；测试要求工作树内存在 <code>../../foundations/tokens.json</code>，并含 SPDX 头与零第三方依赖检查'],
      ['默认值与外观轴', '<code>default_theme()</code> / <code>DarkTheme()</code> / <code>Theme</code> 不可变配置；<code>ThemeMode</code> light / dark；含主题、色卡、密度、表面、透明、圆角、容器开关与无障碍标志', '默认 light / default / comfortable / frosted / mica / default；<code>container_mode</code> 默认 <code>ContainerMode.OFF</code>；<code>with_*</code> 返回副本'],
      ['颜色与色卡', '<code>PaletteName</code>（5 套）、<code>Palette</code> / <code>PaletteColor</code> / <code>palette_color</code>、<code>ColorRole</code>（26 个角色）；<code>PALETTE_HEX</code> 为 5×2×26 色值表', '5 色卡 × 2 主题 × 26 角色 = 260 色值；含 <code>actionTint</code> 与 4 个数据色；未知色卡回退 <code>default</code>；主题与色卡独立；<code>color.py</code> 提供 <code>Color</code>、<code>parse_hex</code>、<code>with_alpha</code>、<code>mix</code>、<code>composite_over</code> 与 WCAG 对比度'],
      ['表面解析与嵌套', '<code>SurfaceMode</code> solid / mica / frosted / ultra；<code>resolve_surface</code>（别名 <code>ResolveSurface</code>）组合表面模式 × 透明档 × 无障碍回退；<code>NESTED_MAX_DEPTH</code> 3 层（12%/18%/22%）', '半透明需同时满足 <code>backdrop_blur_available</code>、未开启 <code>reduced_transparency</code>、透明档非 <code>reduced</code>、表面模式非 <code>solid</code>；否则实色回退（fill 1、blur 0）；<code>GlassCard.nesting_depth</code> 最多 3 层，局部 surface 覆盖时跳过自动分层'],
      ['透明度与回退', '<code>TransparencyLevel</code> mica / frosted / ultra / <code>REDUCED</code>；<code>Theme.with_reduced_transparency(True)</code>、<code>with_backdrop_blur_available(...)</code>', '<code>reduced</code> 使用 mica 洗色参数；语义操作/状态面取 <code>max(mode.controlOpacity, level.stateOpacity)</code>；局部覆盖置 <code>None</code> 恢复跟随；默认 <code>backdrop_blur_available=False</code> → 实色填充'],
      ['容器表面开关', '<code>ContainerMode</code>：<code>OFF</code>（默认）/ <code>ON</code>（键 <code>off</code> / <code>on</code>，<code>IntEnum</code>）；<code>Theme.with_container_mode(ContainerMode.ON)</code>、<code>Theme.with_container_override(mode)</code>、<code>resolve_container_mode(theme, override)</code>（别名 <code>ResolveContainerMode</code>）；<code>Component.set_container_mode_override(mode)</code> 局部覆盖，<code>None</code> 恢复跟随', '<code>GlassCard</code>、<code>AetherTabs</code> 标签栏、布局外壳（<code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>）、<code>AetherDrawer</code>、内容与路径组件（<code>AetherEmptyState</code> / <code>AetherStat</code> / <code>AetherSummary</code> / <code>AetherDetailHeader</code> / <code>AetherContentPanel</code> / <code>AetherPathListEditor</code>）以及数据展示组件（<code>AetherTable</code> / <code>AetherCodeCard</code> / <code>AetherChart</code>）的根容器外壳遵循容器开关；OFF 时不绘制背景 / 115° 洗色 / 高光 / 模糊与阴影，保留 <code>Rect</code> / <code>preferred_size()</code>、内部状态与内容层（<code>AetherTabs</code> 选中标签自身表面与主色下划线、布局外壳子项文字与布局、抽屉标题 / 正文 / 关闭按钮 / 页脚操作、内容组件图标 / 标题 / 描述 / 操作按钮 / 条目、内容面板标题 / 折行正文 / 对齐操作按钮、表格文字与布局、代码卡片头部 / 徽章 / 复制胶囊 / 代码区、图表标题 / 图例 / 网格 / 数据线与摘要、路径列表编辑器输入 / 行列表 / 空与错误状态）；不参与 <code>resolve_surface</code>，不改变 surface / transparency / radius 与色卡；不向嵌套容器或普通子组件继承；<code>AetherButton</code> / <code>AetherBadge</code> / <code>AetherSwitch</code> / <code>AetherLabel</code> / 交互控件与输入控件保持自身表面；<code>AetherSelect</code> 下拉列表、<code>AetherDialog</code>、<code>AetherToast</code> 与 <code>AetherMenu</code> 浮层忽略容器开关（OFF/ON 输出一致，保持自身表面）；<code>AetherSkeleton</code> 与 <code>AetherSpinner</code> 为平面加载元素不绘制容器外壳（仅响应局部 surface / transparency / radius 覆盖）'],
      ['圆角与密度', '<code>RadiusMode</code> default / subtle / none；<code>RadiusShape</code> panel/control/micro：24/12/8、10/6/3、0；<code>Density</code> compact 36/16、comfortable 40/24、spacious 44/32；<code>SPACING</code> 4/8/12/16/24/32/48', '局部 <code>set_radius_mode_override</code> 等优先于主题，<code>None</code> 恢复跟随；控件尺寸从 token 派生（如 <code>CHECKBOX_*</code> / <code>RADIO_*</code> / <code>SLIDER_*</code> / <code>PROGRESS_*</code> / <code>ALERT_*</code> / <code>TABS_*</code> / <code>FIELD_*</code> / <code>SELECT_*</code> / <code>DIALOG_*</code> / <code>TOAST_*</code> / <code>EMPTY_STATE_*</code> / <code>STAT_*</code> / <code>SUMMARY_*</code> / <code>DETAIL_*</code> / <code>CONTENT_PANEL_*</code> / <code>PATH_EDITOR_*</code> / <code>MENU_*</code> / <code>TABLE_*</code> / <code>CODE_*</code> / <code>CHART_*</code> / <code>SHELL_*</code> / <code>DRAWER_*</code> / <code>SKELETON_*</code> / <code>SPINNER_*</code>）'],
      ['排版与动效', '<code>TypographyRole</code> 6 角色、<code>FONT_CANDIDATES</code>；内置 5×7 位图字体（ASCII，小写映射大写；非 ASCII 占位方框）；<code>MOTION_*</code>、<code>ease</code> / <code>release_ease</code> 三次贝塞尔：fast 140ms、slow 220ms、reduced 0、按压缩放 .98 · 80ms', '标准库不含字体光栅器；无 CJK 断行规则，超宽文本按 <code>fit_text_width</code> / <code>wrap_text_lines</code> / <code>wrap_text_width</code> 截断或折行；<code>press()</code> / <code>release()</code> / <code>toggle()</code> / <code>move_selection()</code> 等只做确定性状态切换，过渡进度由宿主驱动'],
      ['绘制核心与材质', '基于纯标准库：<code>Canvas</code> RGBA <code>bytearray</code>、抗锯齿圆角 SDF 蒙版、单向柔影、115° 三停靠 wash、左上高光、左下角 L 形对比自适应焦点高光、环境背景，<code>zlib</code> / <code>struct</code> 手写 PNG 编码器；<code>HIGHLIGHT_*</code>、<code>AMBIENT_*</code>、<code>tint_pair</code>、<code>CONTROL_GLASS_*</code>、<code>action_ink</code> / <code>danger_ink</code> / <code>track_ink</code>', '无实线边框与内阴影；<code>blur_radius</code> 作为逻辑参考值保留；<code>Canvas.save_png</code> / <code>encode_png</code> 输出标准 PNG'],
      ['焦点高光', '左下角 L 形半边长渐隐高光（2px，无整圈环 / 阴影）；非填充控件保持 <code>primary</code>（非法输入 <code>danger</code>）；<code>focus_highlight_color(fill, on_fill)</code> 为填充控件按相对亮度自适应：深色填充配不透明浅色 <code>onPrimary</code> / <code>onDanger</code> 高光，浅色填充配约 55% 深色半透明高光（覆盖主 / 危险按钮、开启开关、选中 / 半选复选框、选中单选与滑块拇指）', '五套色卡与深浅主题一致；<code>ReducedMotion</code> 保持静态高光；高对比 / 强制颜色由宿主保留系统实线轮廓'],
      ['组件覆盖', '基础：<code>GlassCard</code>、<code>AetherButton</code>（PRIMARY / SECONDARY / DANGER）、<code>AetherBadge</code>（NEUTRAL / SUCCESS / WARNING / DANGER）、<code>AetherSwitch</code>、<code>AetherLabel</code>；交互控件：<code>AetherCheckbox</code>（别名 <code>AetherCheck</code>）、<code>AetherRadio</code> + <code>AetherRadioGroup</code>、<code>AetherSlider</code>、<code>AetherProgress</code>、<code>AetherAlert</code>（INFO / SUCCESS / WARNING / DANGER）、<code>AetherTabs</code>；高级输入与浮层：<code>AetherTextField</code>、<code>AetherTextArea</code>、<code>AetherSelect</code>（含 <code>SelectOption</code> 与 <code>draw_menu</code> 下拉浮层）、<code>AetherDialog</code>（<code>DialogBackdrop</code> 遮罩档）、<code>AetherToast</code>（<code>ToastTone</code> 与定时进度状态）；内容与路径：<code>AetherEmptyState</code>（<code>StatusTone</code> / <code>EmptyStateIcon</code> / <code>EmptyStateAction</code>）、<code>AetherStat</code>、<code>AetherSummary</code>（<code>SummaryItem</code>）、<code>AetherDetailHeader</code>（<code>DetailHeaderAction</code> / <code>CoverImage</code>、折面棱镜占位）、<code>AetherContentPanel</code>（<code>ContentAlign</code> LEFT / CENTER / RIGHT、<code>ContentPanelAction</code>、<code>disabled</code>、可访问辅助）、<code>AetherPathListEditor</code>；数据展示：<code>AetherMenu</code>（<code>MenuItem</code>）、<code>AetherTable</code>（<code>TableAlign</code> / <code>TableColumn</code> / <code>TableRow</code>）、<code>AetherCodeCard</code>、<code>AetherChart</code>（<code>ChartType</code> line / area / bar / sparkline、<code>ChartSeries</code>、缺测断线）；布局与加载：<code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>（共享基类 <code>AetherLayoutShell</code> 与 <code>LayoutChild</code>，子项换行居中 / 纵向堆叠、染色与自定义间距）、<code>AetherDrawer</code>（<code>DrawerSide</code> 左右侧、<code>DrawerAction</code> 页脚操作、<code>open_progress</code> 位移与淡入、折行标题 / 正文与关闭按钮）、<code>AetherSkeleton</code>（<code>SkeletonKind</code> text / block / circle、<code>shimmer_progress</code> 扫光与 <code>ReducedMotion</code> 静态回退）、<code>AetherSpinner</code>（<code>SpinnerVariant</code> orbit / prism / fold / echo、<code>set_size</code> 描边推导、<code>angle</code> / <code>progress</code> 与 <code>ReducedMotion</code> 静态轮廓）', '所有组件内嵌 <code>Component</code>，支持局部 surface / transparency / radius / container 覆盖；根容器外壳遵循 <code>ContainerMode</code>（默认 OFF）；<code>AetherSkeleton</code> 与 <code>AetherSpinner</code> 为平面加载元素不绘制容器外壳（仅响应局部 surface / transparency / radius 覆盖）；控件与 <code>AetherSelect</code> 下拉列表 / <code>AetherDialog</code> / <code>AetherToast</code> / <code>AetherMenu</code> 浮层保持自身表面；另提供 showcase 导出：<code>python3 -m aether_ui.showcase --out build/showcase.png</code>（支持 <code>--out/-o &lt;path|-&gt;</code>、<code>--dark</code>、<code>--fallback</code>、<code>--palette &lt;default|ice|blush|twilight|midnight&gt;</code>，等价入口 <code>python3 -m aether_ui</code>，默认开启静态半透明近似）'],
      ['验证方式', '<code>PYTHONDONTWRITEBYTECODE=1 python3 -m unittest discover -s tests -v</code>，140 tests 通过', '<code>test_tokens.py</code> / <code>test_render.py</code> / <code>test_controls.py</code> / <code>test_inputs.py</code> / <code>test_overlays.py</code> / <code>test_content.py</code> / <code>test_contentpanel.py</code> / <code>test_patheditor.py</code> / <code>test_data.py</code> / <code>test_layout.py</code> / <code>test_loading.py</code> 直接读取 <code>../../foundations/tokens.json</code> 校验 5×2×26 = 260 色值与 token 参数（含表面、透明、嵌套、<code>ContainerMode</code>、SPDX 头与零第三方依赖检查），并做组件像素、状态字段、局部覆盖、浮层表面、reduced 回退、焦点高光几何 / 主题 / 色卡与填充对比自适应、内容面板布局 / 对齐 / 折行 / 禁用 / 可访问辅助、布局外壳 / 抽屉 / 骨架 / 加载指示器布局、过渡与尺寸对齐、showcase 参数与 PNG 编码断言'],
      ['已知限制', '即时绘制库，无事件循环与动画计时器；无鼠标 / 键盘事件分发、焦点遍历或拖拽；位图字体仅 ASCII（小写映射大写，非 ASCII 占位方框），超宽文本按 <code>fit_text_width</code> 截断或 <code>wrap_text_lines</code> / <code>wrap_text_width</code> 折行（无 CJK 断行规则）；无真实背景模糊与背景采样（<code>with_backdrop_blur_available(True)</code> 仅静态近似，默认实色回退）', '组件子集：<code>AetherContentPanel</code> 为即时绘制（不内嵌子组件树或点击事件，标题 / 正文与操作按钮按 <code>ContentAlign</code> 左 / 中 / 右对齐，仅绘制形状与可访问辅助字符串，点击由宿主经 <code>action_bounds(index)</code> 命中测试，<code>disabled</code> 整体 55% 透明并保持布局）；布局外壳 <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code> 只持有轻量 <code>LayoutChild</code> 标签与可设宽高，不内嵌任意组件树（宿主按 <code>child_bounds()</code> 自绘子控件），不提供 sticky / fixed 定位、安全区或断点自动堆叠，单个子项超宽时不收缩；<code>AetherDrawer</code> 为即时绘制面板，<code>open_progress</code> 由宿主驱动（<code>start_open</code> / <code>start_close</code> 仅标记开合并于减少动效时直达终态），<code>body</code> 为位图折行文本而非子组件树、超出可用高度只绘完整可见行，内部滚动 / 裁剪与子控件由宿主在 <code>body_bounds()</code> 内承担，关闭按钮与页脚操作只绘形状与可访问辅助字符串，点击由宿主经 <code>close_bounds()</code> / <code>footer_action_bounds(index)</code> 命中，<code>disabled</code> 仅 55% 透明并抑制关闭按钮悬停 / 按压反馈；<code>AetherSkeleton</code> 与 <code>AetherSpinner</code> 不启动动画或计时器，<code>shimmer_progress</code> / <code>angle</code> / <code>progress</code> 仅保存宿主写入状态，<code>ReducedMotion</code> 忽略进度 / 角度并保留静态轮廓，Spinner 的 prism 色带 / fold 折板投影 / echo 同心环用 2D 栅格近似 Web CSS conic-gradient / 3D rotateY / perspective，不保证与 Web 或 JVM 逐像素一致；<code>Canvas</code> 无撤销、图层树、文本选择、滚动或通用命中测试（仅 <code>AetherTabs.tab_index_at</code> 局部坐标命中）；<code>AetherAlert</code> 为静态提示条；<code>AetherTabs</code> 不内嵌内容面板；高阶组件为宿主驱动即时绘制：<code>AetherSelect</code> 只绘制下拉列表并提供键位高亮辅助（无滚轮 / 点击外部收起），<code>AetherDialog</code> / <code>AetherToast</code> 无模态焦点陷阱与真实计时器（<code>progress</code> / <code>timer_progress</code> / <code>duration_ms</code> 由宿主驱动），<code>AetherMenu</code> 不受 <code>ContainerMode</code> 控制（无子菜单 / 分隔线 / 真实滚动条）；<code>AetherTable</code> 单元格单行文本（无排序、分页、列宽拖拽与点击事件，滚动由宿主承载）；<code>AetherCodeCard</code> 纯文本绘制（无 Web 的 js/html/css 词法着色，横向滚动仅 <code>scroll_x</code> 裁剪，复制只调用宿主 <code>copy_action</code>）；<code>AetherChart</code> 固定 max/mid/min 轴标与三条网格、最多 4 条系列、不提供缩放 / 平移 / 十字参考线，静态栅格不保证与 Web SVG 逐像素一致；<code>AetherDetailHeader</code> 的 <code>CoverImage</code> 只接收原始 RGBA 像素（标准库不含图片解码器）；<code>AetherPathListEditor</code> 默认 ASCII 文案、<code>remove</code> 默认立即结算移除进度、行超出 <code>Rect</code> 时裁切；不保证与 Web / JVM / Go 逐像素一致；Spatial 2D 尚未实现']
    ],
    note: '验证记录：<code>PYTHONDONTWRITEBYTECODE=1 python3 -m unittest discover -s tests -v</code> → <code>Ran 140 tests ... OK</code>；<code>build/</code> 与 <code>__pycache__</code> 产物已忽略并清理，不提交。详细映射与用法见 <code>platforms/python/README.md</code>。'
  };

  const UNITY_PLATFORM = {
    id: 'unity',
    name: 'Unity',
    stack: 'C# · UI Toolkit',
    version: 'v0.1.1',
    tint: 'ae-tint-peach',
    meta: `对应设计语言 <code>language/v${esc(T.version)}</code>，本包版本 <code>0.1.1</code>，标签 <code>unity/v0.1.1</code>；<code>platforms/unity/</code> UPM 包 <code>com.askaeth.aether-ui</code>，Unity <code>2022.3</code>，命名空间 <code>Aether.UI</code>，零外部依赖。运行时含 <code>AetherUI.Core</code>（<code>Runtime/Core/</code>）与 <code>AetherUI.Components</code>（<code>Runtime/Components/</code>）两个程序集，组件仅依赖核心与内置 <code>UnityEngine.UIElements</code>（视频播放经反射按需绑定内置 <code>UnityEngine.Video</code>，不捆绑播放库），不依赖 UXML/USS 资源或额外包；独立实现，不导入 Web / JVM / Go / Python 运行时。安装方式：UPM Git URL <code>https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1</code>，或从 <a href="https://github.com/AskaEth/AetherUI/releases/tag/unity/v0.1.1">GitHub Release <code>unity/v0.1.1</code></a> 下载 UPM tarball <code>com.askaeth.aether-ui-0.1.1.tgz</code>；发行包由 <code>files</code> 白名单限定为 <code>Runtime/</code>、<code>README.md</code>、<code>CHANGELOG.md</code>、<code>LICENSE.md</code> 与 <code>NOTICE.md</code>（不含 <code>Tests/</code> 与 <code>tools/</code>）。`,
    rows: [
      ['语言与工具链', 'Unity <code>2022.3</code> + C# + UI Toolkit，命名空间 <code>Aether.UI</code>，零外部依赖；UPM 清单 <code>platforms/unity/package.json</code>（<code>com.askaeth.aether-ui</code> 0.1.1，<code>dependencies: {}</code>）；<code>Runtime/Core/AetherUI.Core.asmdef</code> 与 <code>Runtime/Components/AetherUI.Components.asmdef</code>（引用核心）', '源码包位于 <code>platforms/unity/</code>，不提供 UXML/USS 预制资源；<code>Tests/Editor/AetherUI.Tests.Editor.asmdef</code> 仅 Editor 并引用 Core + Components，不依赖 Test Framework 包；使用 UI Toolkit 组件需启用内置 <code>com.unity.modules.uielements</code>（Unity 2022.3 工程通常默认启用），<code>AetherVideoPlayer</code> 实际播放需宿主启用内置 <code>com.unity.modules.video</code>（验证脚本临时工程未启用该模块，用于验证缺失模块时的明确错误），验证脚本在临时工程显式启用 uielements'],
      ['默认值与外观轴', '<code>AetherTokens</code> 常量与查表；<code>AetherTheme</code> 不可变配置（<code>With*</code> 返回新实例）：<code>Mode</code> Light / Dark、<code>PaletteName</code>、<code>Density</code>、<code>RadiusMode</code>、<code>SurfaceMode</code>、<code>TransparencyLevel</code>、<code>ContainerMode</code>、<code>ReducedTransparency</code>、<code>HighContrast</code>、<code>ReducedMotion</code>、<code>BackdropBlurAvailable</code>；<code>AetherOverrides</code> 局部覆盖', '默认 light / default / comfortable / frosted / mica / default / container off；组件通过 <code>AetherElement.SetTheme</code> 刷新自身与内部子组件；局部覆盖优先级：显式参数 &gt; <code>AetherOverrides</code> &gt; 主题全局值，颜色局部覆盖 &gt; 主题 <code>WithColorOverride</code> &gt; 色卡'],
      ['颜色与色卡', '<code>AetherColor</code>（<code>FromHex</code> / <code>ToHex</code> / <code>ToColor32</code> / <code>FromColor32</code> / <code>WithAlpha</code> / <code>Mix</code> / <code>Over</code> / <code>RelativeLuminance</code> / <code>ContrastRatio</code>，26 个语义色角色）；<code>AetherPaletteName</code>（default / ice / blush / twilight / midnight）、<code>AetherPalette</code> / <code>AetherPaletteData</code>（5×2×26 = 260 色值表）', '含 <code>actionTint</code> 与 4 个数据色；未知色卡回退 <code>default</code>、未知主题回退 <code>light</code>；主题与色卡独立；组件通过 <code>SetColorOverride</code> 局部覆盖并可用 <code>ClearLocalOverrides</code> 恢复跟随'],
      ['表面解析与回退', '<code>AetherSurfaceResolver.Resolve(theme, surfaceOverride, transparencyOverride, containerOverride, overrides)</code> 返回 <code>AetherSurfaceResolution</code>（表面四档 × 透明档 × 无障碍实色回退、<code>ContainerMode</code>、<code>FillOpacity</code>、<code>BlurRadius</code>、<code>SurfaceColor</code> / <code>FillColor</code> 与回退标志）；<code>AetherStyle.ApplySurface</code> 返回 <code>AetherSurfaceApplication</code>（<code>RequestedBlurRadius</code>、<code>AppliedBlurRadius = 0</code>、<code>BackdropBlurSupported = false</code>、<code>TranslucentFillUsed</code>、<code>OpaqueFallback</code>、<code>FallbackReason</code>）', 'UI Toolkit 无背景模糊回退：主题声明 <code>WithBackdropBlurAvailable(true)</code> 且表面半透明时使用解析出的半透明填充（模糊半径实际为 0），并显式标记 <code>BackdropBlurFallbackActive = true</code>、<code>FallbackReason = "ui-toolkit-no-backdrop-blur"</code>；宿主未声明背景模糊、减少透明度或高对比时由解析器回退为不透明填充（<code>host-backdrop-unavailable</code> / <code>reduced-transparency</code> / <code>high-contrast</code>）；组件从不假装已绘制背景模糊'],
      ['透明度与无障碍回退', '<code>TransparencyLevel</code> mica / frosted / ultra / reduced；<code>AetherTheme.WithReducedTransparency(true)</code>、<code>WithHighContrast(true)</code>、<code>WithReducedMotion(true)</code>；局部 <code>SetTransparencyOverride</code> / <code>SetSurfaceModeOverride</code> / <code>SetRadiusModeOverride</code>', '减少透明度、<code>reduced</code> 透明档、高对比或宿主无背景采样时 <code>FillOpacity = 1</code>、<code>BlurRadius = 0</code>、<code>Translucent = false</code>，局部覆盖无法绕过；高对比关闭洗色并使用 3px <code>text</code> 实色轮廓；减少动效时过渡时长 0、按压缩放 1.0、进入位移 0'],
      ['容器表面开关', '<code>AetherContainerMode</code>：<code>Off</code>（默认）/ <code>On</code>（键 <code>off</code> / <code>on</code>）；<code>AetherTheme.WithContainerMode(...)</code> 全局；<code>AetherElement.SetContainerModeOverride(...)</code> 局部覆盖，传 <code>null</code> 恢复跟随；<code>AetherSurfaceResolver.ResolveContainerMode</code> 按局部覆盖 &gt; <code>AetherOverrides</code> &gt; 主题 &gt; 默认解析', '当前容器范围为 <code>AetherCard</code>、<code>AetherTabs</code> 标签栏、<code>AetherList</code>、<code>AetherDrawer</code>、<code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>、<code>AetherTable</code>、<code>AetherCodeCard</code>、<code>AetherChart</code>、<code>AetherEmptyState</code>、<code>AetherStat</code>、<code>AetherSummary</code>、<code>AetherDetailHeader</code>（封面始终保留）、<code>AetherContentPanel</code>、<code>AetherPathListEditor</code> 与 <code>AetherVideoPlayer</code>（根表面遵循开关）；OFF 时不绘制背景、洗色 / 高光、模糊与阴影，保留布局、内边距、圆角、色卡与内部状态，选中页签保持自身表面与主色下划线；不向普通子元素继承；<code>AetherDialog</code>、<code>AetherToast</code> / <code>AetherToastRegion</code> 与 <code>AetherMenu</code> 浮层及按钮、徽标、提示条、开关、复选框、单选、滑块、进度条、输入框、文本域、选择器及其下拉菜单保持自身表面；<code>AetherSkeleton</code> / <code>AetherSpinner</code> 为平面加载元素、<code>AetherMotion</code> 为纯 opt-in 辅助类，均不读取容器轴；不改变表面 / 透明 / 圆角解析与无障碍回退'],
      ['圆角与密度', '<code>AetherRadiusMode</code> default / subtle / none；<code>AetherRadius</code> panel / control / micro = 24/12/8、10/6/3、0/0/0；<code>AetherDensity</code> compact 36/16、comfortable 40/24、spacious 44/32；<code>AetherTokens</code> 间距 4/8/12/16/24/32/48', '局部 <code>SetRadiusModeOverride</code> 优先于主题；<code>AetherRadius.Resolve(theme, shape, localOverride)</code> 与 <code>ResolveWithOverrides</code>；密度驱动控件高度与卡片内边距；控件尺寸从 token 派生（如文本域按行数计算高度、单行输入盒胶囊半径 default = 高度 / 2）'],
      ['排版与动效', '<code>AetherTokens</code> 排版 6 角色（display 40/52/700、pageTitle 28/38/650、sectionTitle 20/28/650、body 16/26/400、control 14/20/500、caption 12/18/400）；<code>AetherEasing</code> 三次贝塞尔（<code>Ease</code> / <code>EnterEase</code> / <code>ExitEase</code> / <code>ReleaseEase</code>）；时长 fast 140ms / slow 220ms / reduced 0 / 按压缩放 0.98 · 80ms / enter 220ms / exit 140ms / rise 8 / scale 0.96', '全部样式以内联 <code>style</code> 在 C# 中设置；过渡使用 <code>IStyle.transitionDuration</code> / <code>transitionProperty</code> 与 UI Toolkit 调度器（<code>AetherAnimation</code>）；减少动效时过渡时长 0、按压缩放 1.0、进入位移 0；元素未挂接 Panel 时动画直接到达终态；动态进出场由纯 opt-in 的 <code>AetherMotion</code> 提供（fade/rise/scale/collapse、<code>Enter</code>/<code>Exit</code>/<code>Remove</code>、可取消/等待的 <code>AetherMotionHandle</code>、延迟/错峰、减少动效；仅动画目标元素自身、不触碰子元素；与 Web 差异：无 Web Animations API / 合成器 CSS keyframes / CSS class 层叠，帧由调度器约 16ms 或 <code>handle.Advance</code> 驱动，减少动效来自 <code>AetherTheme.ReducedMotion</code> 而非 <code>prefers-reduced-motion</code>，<code>Collapse</code> 需内联像素或已挂接解析高度、未知时立即 no-op，已分离元素 Exit 仍应用终态内联样式）'],
      ['视觉基础与材质', '<code>AetherStyle</code>、<code>AetherElement</code>（继承 <code>VisualElement</code>，主题 / 覆盖 / 表面 / 容器 / 禁用 / 无障碍）、<code>AetherSurfaceWashElement</code>（<code>generateVisualContent</code> 绘制 115° 雾蓝 / 浅粉洗色与左上高光网格）、<code>AetherMeshBuilder</code>（L 形高光、轮廓、圆角渐变洗色、折线）、<code>AetherAnimation</code>；<code>AetherTokens.HighlightColor/Opacity</code>、<code>Ambient*</code>、<code>TintPair</code>、<code>ControlGlass*</code>', '无实线边框与内阴影；UI Toolkit 不提供 CSS <code>box-shadow</code>，层级通过填充、半透明、圆角与 <code>AetherSurfaceWashElement</code> 的渐变洗色 / 左上高光近似；无 UXML/USS 或 <code>Runtime/Resources</code> 资源；半透明表面显式标记模糊回退'],
      ['焦点高光', '左下角 L 形半边长渐隐高光（2px，左边缘下半 50% + 底边缘左半 50%，沿圆角衔接、向中点渐隐，无整圈环 / 虚线 / 四边阴影），由 <code>AetherFocusRingElement</code> 经 <code>generateVisualContent</code> 与 <code>AetherMeshBuilder.BuildFocusHighlight</code> 网格绘制；非填充控件 <code>primary</code>、非法输入 <code>danger</code>；主 / 危险填充按钮与选中 / 开启的开关、复选框、单选按填充相对亮度自适应——深色填充使用 <code>onPrimary</code> / <code>onDanger</code> 浅色高光（约 95%），浅色填充使用深色约 55% 半透明高光', '按钮外置（<code>Outside</code>，向外扩展 2px）；输入框 / 文本域 / 选择器与复选 / 单选 / 开关 / 标签页内置（<code>Inside</code>，向内收缩 2px）；滑块焦点高光落在拇指；高对比改为 3px 实色圆角轮廓（<code>text</code> 色）；减少动效保持静态高光且过渡归零；焦点环图层 <code>pickingMode = Ignore</code>、绝对定位，不改变布局、不拦截点击；键盘 <code>FocusInEvent</code> 显示，鼠标按下聚焦不显示，<code>SetShowFocusRing</code> 可显式控制'],
      ['组件覆盖', '<code>Runtime/Core</code>：<code>AetherTokens</code>、<code>AetherColor</code>、<code>AetherPaletteData</code>、<code>AetherPalette</code>、<code>AetherTheme</code> / <code>AetherOverrides</code>、<code>AetherSurfaceResolver</code>、<code>AetherRadiusMode</code>、<code>AetherEasing</code>；<code>Runtime/Components</code>：共享基类与辅助 <code>AetherStyle</code>、<code>AetherElement</code>、<code>AetherFocusHighlight</code>、<code>AetherMeshBuilder</code>、<code>AetherSurfaceWashElement</code>、<code>AetherAnimation</code>；首批控件 <code>AetherCard</code>（可选标题、染色）、<code>AetherButton</code>（Primary / Secondary / Danger / Ghost / Soft / Icon）、<code>AetherBadge</code>（Neutral / Success / Warning / Danger）、<code>AetherAlert</code>（Info / Success / Warning / Danger）、<code>AetherSwitch</code>、<code>AetherCheckbox</code>（含半选）、<code>AetherRadio</code> / <code>AetherRadioGroup</code>、<code>AetherSlider</code>、<code>AetherProgress</code>、<code>AetherTextField</code>、<code>AetherTextArea</code>、<code>AetherSelect</code>（树内浮层菜单）、<code>AetherTabs</code> / <code>AetherTabItem</code>、<code>AetherList</code> / <code>AetherListItem</code>；浮层 <code>AetherDialog</code>（含 <code>AetherDialogAction</code>）、<code>AetherDrawer</code>（含 <code>AetherDrawerAction</code>）、<code>AetherToast</code> / <code>AetherToastRegion</code>、<code>AetherMenu</code> / <code>AetherMenuItem</code>；布局外壳 <code>AetherLayoutShell</code> / <code>AetherLayoutItem</code> 与 <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>；加载 <code>AetherSkeleton</code>（Text / Block / Circle）、<code>AetherSpinner</code>（Orbit / Prism / Fold / Echo）；数据展示 <code>AetherTable</code>、<code>AetherCodeCard</code>、<code>AetherChart</code>（Line / Area / Bar / Sparkline，含图例与可展开数据表）；内容表面 <code>AetherEmptyState</code>、<code>AetherStat</code>、<code>AetherSummary</code>、<code>AetherDetailHeader</code>、<code>AetherContentPanel</code>；路径 <code>AetherPathListEditor</code>；媒体 <code>AetherVideoPlayer</code>（含 <code>AetherVideoCenterButton</code>、<code>IAetherVideoBackend</code> / <code>AetherSimulatedVideoBackend</code> / <code>AetherUnityVideoBackend</code> 反射后端、自有 RenderTexture 生命周期、玻璃控制栏、进度/时间/音量/静音/倍速菜单/循环/全屏/等待层/错误重试、<code>LiveMode</code> auto/true/false 与 <code>SetLive</code>、LIVE 徽标/标签、禁用 seek 与倍速、无 DVR）与 <code>AetherVideoTypes</code>（格式化、直播检测、文案、能力说明）；<code>Runtime/Components/Motion</code>：<code>AetherMotion</code>（纯 opt-in 动态动效辅助：fade/rise/scale/collapse、<code>Enter</code>/<code>Exit</code>/<code>Remove</code>、<code>AetherMotionOptions</code>、<code>AetherMotionHandle</code> 可取消/等待、延迟/错峰、减少动效、仅动画目标元素自身）', '剩余限制：Spatial 2D 与其余通用媒体组件（媒体列表等）尚未实现；<code>AetherVideoPlayer</code> 的 Unity 反射后端依赖宿主启用内置 <code>com.unity.modules.video</code>（不捆绑播放库）、直播无 DVR/直播边缘/无字幕轨道解析，全屏依赖 <code>Screen.fullScreen</code> 或宿主回调；<code>AetherMotion</code> 与 Web 差异为无 WAAPI/CSS keyframes，仅动画目标元素自身；嵌套表面自动分层混色与 CSS <code>letter-spacing</code> / <code>clamp()</code> 未实现；<code>AetherTabs</code> 仅标签栏与可选内容宿主；<code>AetherSelect</code> 菜单与 <code>AetherDialog</code> / <code>AetherToast</code> / <code>AetherMenu</code> 为同树元素 / 绝对定位子元素，无原生弹层窗口与系统级焦点陷阱；代码卡片无语法高亮（复制走宿主回调）；图表为网格绘制，无指针 tooltip / 缩放平移；表格单元格单行且无排序 / 分页 / 列宽拖拽 / 行内编辑；布局外壳不提供 <code>sticky/fixed</code> 定位（侧栏 720px 窄屏需宿主驱动）；无内置 SVG 渲染器与等宽 / CJK 字体；无障碍仅提供 <code>focusable</code> / <code>tabIndex</code> 与 <code>AccessibleName</code> / <code>AccessibleDescription</code> / <code>AccessibleRole</code> 字段，读屏节点由宿主接入；长度使用 UI Toolkit 逻辑像素，未实现系统字体缩放、安全区适配或通用响应式断点自动重排（仅侧栏 720px 与详情头 436px 宽窄叠排）'],
      ['验证方式', '<code>platforms/unity/tools/verify-unity.sh</code>：将包、测试与 <code>foundations/tokens.json</code> 同步到 <code>ml</code> 的 <code>D:\\tmp\\aether-unity-&lt;id&gt;</code>（不写入 <code>C:\\Users</code> 家目录），以 Tuanjie 2022.3 <code>-batchmode -nographics</code> 编译并运行 Editor 组合测试 <code>Aether.UI.Tests.AetherAllTestRunner.Run</code>（默认依次运行 11 个套件），结束后清理远端临时目录', 'Unity Editor 6000.7.1f1 本地批处理通过 11 个套件共 9869 项检查；测试读取 <code>foundations/tokens.json</code> 校验 token / 主题 / 表面 / 色卡 / 容器模式，并覆盖首批 14 个组件、浮层（遮罩档位 / 开合 / 键盘 / 无障碍角色）、布局外壳（含 720px 窄屏切换）、加载（形态 / 扫光 / 变体）、数据展示（表格 / 代码卡片 / 图表几何与键盘）、内容表面（图标 / 色调 / 封面 / 436px 叠排 / 对齐）、路径列表编辑器与媒体播放器（控制栏、直播 UI、后端接缝、RenderTexture 生命周期、重入/Dispose 与限制说明）的默认态、变体、交互状态、事件、无障碍、主题传播、局部覆盖与优先级、焦点 L 形网格几何与填充对比自适应、高对比 / 减少透明度 / 减少动效 / 无背景模糊回退、表面洗色与圆角边界，以及动态动效辅助（Enter/Exit/Remove、取消/反转、减少动效、子元素隔离）；支持 <code>AETHER_UNITY_METHOD</code> 单独运行任一单套件或中间组合入口'],
      ['已知限制', 'UI Toolkit 2022.3 无真实背景模糊 / 背景采样：半透明表面只绘制解析后的半透明填充（模糊半径 0），并显式标记 <code>BackdropBlurFallbackActive</code> 与 <code>FallbackReason</code>；宿主关闭背景模糊、减少透明度或高对比时回退为实色；无 CSS 阴影 / 滤镜：不绘制 <code>box-shadow</code> 柔影层与内阴影（从不绘制内阴影与实线边框）；无 UXML/USS 资源或 <code>Runtime/Resources</code> 预制资源，样式以内联 <code>style</code> 设置；无内置 SVG 渲染器，空状态图标与详情头封面占位为生成几何网格；无内置等宽 / CJK 字体，代码卡片使用项目字体 14px', '输入控件（含路径编辑器）包装 Unity 内置 <code>TextField</code> 以保留原生输入、光标、选区与输入法，占位符为叠加 <code>Label</code>，极旧版本内部输入子元素 USS 类若变化可能需宿主补充透明样式；<code>AetherSelect</code> 下拉、<code>AetherDialog</code>、<code>AetherMenu</code> 与 <code>AetherToast</code> 为同树元素 / 绝对定位子元素，宿主需保证父级 <code>overflow</code> 可见与合适层级，菜单不内置滚动 / 虚拟化，对话框不接管系统级焦点陷阱；<code>AetherTabs</code> 仅标签栏与可选内容宿主，无固定页脚 / 懒加载 / 滚动容器与选中进度动画；布局外壳无 <code>sticky/fixed</code> 定位（侧栏 720px 窄屏需宿主驱动）；表格单元格单行且无排序 / 分页 / 列宽拖拽 / 固定表头 / 行内编辑；代码卡片无语法高亮，复制走宿主回调；图表为网格绘制，无指针 tooltip / 十字参考线 / 缩放平移 / 自动刻度，最多 4 条系列；骨架 shimmer 为裁剪网格带、指示器为 2D 网格折线近似且无内置计时器；路径编辑器行仅平面填充、允许重复条目、无持久化 / 拖拽排序；焦点 L 高光网格覆盖层不参与命中与布局；Unity 2022.3 UI Toolkit 未提供完整运行时读屏节点 API，读屏节点由宿主接入，高对比 / 减少动效 / 减少透明度由宿主读取系统偏好后通过 <code>AetherTheme.With...</code> 传入；过渡依赖调度器，元素未挂接 Panel 时直接到达终态；<code>AetherMotion</code> 为纯 opt-in 动态进出场辅助（fade/rise/scale/collapse、Enter/Exit/Remove、可取消/等待；无 Web Animations API / 合成器 CSS keyframes / CSS class 层叠，减少动效来自 <code>AetherTheme.ReducedMotion</code>，<code>Collapse</code> 未知高度时 Enter 立即 no-op，已分离元素 Exit 仍应用终态内联样式，仅动画目标元素自身）；<code>AetherVideoPlayer</code> 的 Unity 反射后端依赖宿主启用内置 <code>com.unity.modules.video</code>（未启用时组件可构造但 <code>Prepare</code>/<code>Play</code> 返回 false 并明确报错，不模拟播放），不捆绑播放库，直播判定仅基于 URL 协议/流式扩展名或后端标志，直播无 DVR 窗口/直播边缘/落后量测量且无字幕/多音轨/多来源回退，全屏依赖 <code>Screen.fullScreen</code> 或宿主 <code>FullscreenHandler</code>，<code>SetVideoClip(object)</code> 以 object 接收，<code>Dispose</code> 后公开修改 no-op 并清理事件与 RenderTexture，舞台/控制栏半透明填充显式标记模糊回退；Spatial 2D 与其余通用媒体组件（媒体列表/播放队列/时间同步文本等）尚未实现；嵌套表面自动分层混色与 <code>letter-spacing</code> / <code>clamp()</code> 未实现；未实现系统字体缩放、安全区适配或通用响应式断点自动重排（仅侧栏 720px 与详情头 436px 宽窄叠排），溢出滚动由内置 <code>ScrollView</code> 或宿主容器承担']
    ],
    note: 'Unity 0.1.1 支持页面切换、跨页保留、排列方向和字段分组。Unity Editor 6000.7.1f1 本地批处理通过 11 个套件共 9869 项检查。源文件保留 SPDX 版权头（<code>Aether UI · Unity 0.1.1</code> / <code>Copyright 2026 AskaEth</code> / <code>Apache-2.0</code>）。详细 API、用法与限制见 <code>platforms/unity/README.md</code>；发布说明见 <a href="../docs/release-unity-v0.1.1.md"><code>docs/release-unity-v0.1.1.md</code></a>，更新日志见 <code>platforms/unity/CHANGELOG.md</code>，安装使用 UPM Git URL <code>https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1</code> 或 Release 提供的 <code>com.askaeth.aether-ui-0.1.1.tgz</code>。'
  };

  const QT_PLATFORM = {
    id: 'qt',
    name: 'Qt',
    stack: 'Qt Quick · QML · C++20',
    version: 'qt/v0.1.0',
    tint: 'ae-tint-mist',
    meta: '<a href="../showcase/qt/index.html">查看 Qt 原生画廊截图</a> · <a href="../platforms/qt/README.md">接入说明</a> · <a href="../platforms/qt/COMPONENTS.md">组件清单</a>',
    rows: [
      ['组件与工具链', 'Qt 6.5 及以上、CMake 3.21 及以上、C++20', '<code>Aether.UI</code> 提供 68 个公开 QML 类型，另有 2 个播放器类型由 <code>Aether.Media</code> 提供。'],
      ['主题与材质', '<code>AetherTheme</code> 管理明暗、色卡、圆角和容器表面。', '<code>AetherSurface</code> 可采样指定背景，纯软件渲染时以实色代替模糊。'],
      ['构建目标', 'Linux、Windows、macOS', '三端共用 QML 和 C++ 源码，分别编译并部署对应的 Qt 库及插件。'],
      ['交互与验证', '原生画廊使用 <code>AetherView</code> 切换页面，支持键盘导航和减少动效。', 'ARM64 Linux 上验证了 Wayland / OpenGL 和离屏软件渲染。']
    ],
    note: 'Windows 和 macOS 尚待实机验证。播放器依赖 Qt Multimedia，纯软件渲染时只播放音轨。'
  };

  const TOOL_CHECK = {
    id: 'token-check',
    name: 'tools/token-check',
    stack: 'Python 3 标准库 · 只读校验',
    version: 'v0.1.0',
    meta: '跨平台令牌对齐校验工具 <code>tools/token-check/check.py</code>：读取 <code>foundations/tokens.json</code>，检查 <code>platforms/</code> 下各平台实现文件中的关键令牌、角色色值与共享令牌一致。仅使用 Python 3 标准库，零第三方依赖，无需网络，只读校验，不修改被检查文件，也不在仓库内生成临时文件。',
    rows: [
      ['Web', '<code>platforms/web/dist/aether-tokens.css</code>、<code>aether-palettes.css</code>', '474 项', '主题色角色与 <code>--ae-*</code> 变量、圆角、spatial、动效、密度、高光/光照/环境染色、控制玻璃、减少透明度、透明度三档、表面四档与嵌套层、五套色卡 260 色值、定向阴影'],
      ['JVM', '<code>Tokens.java</code>、<code>PaletteValues.java</code>', '323 项', '名称/版本/默认常量、圆角、间距、高光、光照、环境染色、控制玻璃、减少透明度、嵌套层、明暗/浮起/定向阴影、角色顺序与 260 色值'],
      ['Go', '<code>tokens.go</code>、<code>palette_data.go</code>', '471 项', '版本、默认回退值、枚举顺序、圆角/间距/高光/光照/环境染色/控制玻璃/减少透明度/嵌套层、表面四档、密度、排版、动效、阴影、透明度三档与 <code>reduced</code>、260 色值'],
      ['Python', '<code>platforms/python/aether_ui/tokens.py</code>、<code>theme.py</code>', '546 项', '基于标准库 <code>ast</code> 静态解析（不导入执行）；版本与 <code>tokens.json</code> 对齐、枚举顺序、回退值、圆角/间距/高光/光照/环境染色/控制玻璃/减少透明度/嵌套层、表面四档、密度、排版、动效、阴影、透明度三档与 <code>reduced</code>、<code>ContainerMode</code>（<code>off</code> / <code>on</code>）与 <code>Theme</code> 默认字段、260 色值'],
      ['五端开发预览', 'Tokens.swift、Tokens.kt、Tokens.g.cs、tokens.dart、tokens.rs', '5 项', '从共享令牌在内存中生成预期源码，逐文件比较。'],
      ['汇总', '<code>python3 tools/token-check/check.py</code>', '1819 项', 'Web 474 + JVM 323 + Go 471 + Python 546 + 预览端 5 = 1819 项全部通过，失败 0 项。跳过 2 个平台（Qt、Unity），退出码 0。']
    ],
    note: '支持 <code>--json</code> 输出完整 JSON 报告、<code>--root PATH</code> 指定仓库根；发现不一致或目标文件缺失时退出码为 1。Unity 与 Qt 目录暂无校验器，工具动态跳过并报告；Unity 自身由 <code>AetherAllTestRunner</code> 的 11 个套件单独校验。Studio 只读展示该工具的检查项与结果，不执行脚本、不写文件。'
  };

  const PREVIEWS = [
    {
      id: 'apple', name: 'SwiftUI', stack: 'Apple · Swift Package',
      theme: '通过 .aetherTheme 设置环境主题，卡片用系统材质。',
      checks: '6 组 Swift 主题与导航测试通过。视图和示例已做语法检查。',
      pending: 'Apple SDK 编译、iOS 和 macOS 实机、动态字体与 VoiceOver'
    },
    {
      id: 'android', name: 'Jetpack Compose', stack: 'Android · Kotlin',
      theme: 'AetherProvider 提供 Material 3 主题，卡片采用不透明混色。',
      checks: 'Debug、Release AAR 构建通过，6 组 JVM 测试通过。',
      pending: 'Android 真机触控、输入法、字体缩放与 TalkBack'
    },
    {
      id: 'windows', name: 'WinUI 3', stack: 'Windows · C#',
      theme: '每个视图由 AetherControls 管理主题，卡片采用不透明混色。',
      checks: '控件与示例通过 C# 编译，324 项主题与导航断言通过。',
      pending: 'Windows PRI 资源生成、窗口运行、缩放和讲述人'
    },
    {
      id: 'flutter', name: 'Flutter', stack: 'Dart · material_ui',
      theme: '用 ThemeExtension 传递主题，卡片可按需启用背景采样。',
      checks: '静态分析和 98 项测试通过。Linux ARM64 Release 示例已在 Wayland 显示首帧。',
      pending: '移动端输入法、读屏和不同 GPU 的背景滤镜效果'
    },
    {
      id: 'rust', name: 'Rust / Iced', stack: 'Rust 2024 · Iced 0.14',
      theme: 'Aether 管理主题与控件样式，可用应用内背景生成磨砂卡片。',
      checks: '32 项测试通过。ARM64 Linux 的 Wayland 会话已验证 Vulkan 和 tiny-skia 首帧。',
      pending: 'X11、Windows、macOS、系统输入法候选窗口与读屏'
    }
  ];

  const PREVIEW_SUMMARY = PREVIEWS.map(p => ({
    name: p.name, status: 'preview', version: '—', badge: '开发预览', note: p.checks
  }));

  const PLANNED_PLATFORMS = [
    {
      id: 'unreal',
      label: 'Unreal Engine 4/5 / C++、Blueprint、UMG / Slate',
      name: 'Unreal Engine 4/5',
      summary: '仅有设计映射示例，含材质 HLSL 方向，尚未开发或发布。',
      stack: 'C++ · Blueprint · UMG / Slate',
      meta: '方向示例来自《Aether 跨平台设计基础》与架构文档；尚未选定交付顺序，当前没有源码、包、版本或测试。',
      delivery: '未来方向：Unreal 插件 / 模块（platforms/unreal/，目录尚不存在）。',
      checks: 'UIAccessibility / 屏幕阅读器、键盘与手柄焦点导航、DPI 与文本缩放、高对比与减少动效回退',
      rows: [
        ['颜色语义角色', 'C++ / Blueprint 主题资产（<code>UDataAsset</code> / <code>FLinearColor</code>），light / dark 成对；UMG 样式集与 Slate <code>FSlateColor</code> 样式', '共享角色 → 原生颜色资产；示例未实现'],
        ['长度与排版', 'Slate 与 UMG 逻辑单位（DPI Scale）；<code>SlateFontInfo</code> / <code>FSlateFontInfo</code> 字体样式与动态字号', '遵循 DPI 缩放与系统字号；示例未实现'],
        ['圆角与间距', 'Slate <code>FSlateBrush</code> / <code>SBorder</code> 圆角与 <code>FMargin</code> / <code>UPanelSlot</code> 内边距；按 radiusModes 映射 default / subtle / none', '局部覆盖优先；示例未实现'],
        ['表面与透明度', '材质 HLSL 柔彩与模糊近似（UI Material / PostProcess 采样）；移动渲染器或无法背景采样 → 实色回退；reduced → 不透明', '减少透明 / 高对比 → 实色；不伪称真实背景模糊；示例未实现'],
        ['动效', '<code>UWidgetAnimation</code>、Slate <code>FCurveSequence</code>；减少动效时 140 / 220 ms 映射到 0 ms 直达终态', '状态即时更新；示例未实现'],
        ['组件与弹层', 'UMG <code>UButton</code> / <code>UUserWidget</code> 与 Slate <code>SButton</code> / <code>STextBlock</code> / <code>SOverlay</code>；模态与浮层由 <code>UUserWidget</code> / Slate 窗口承载', '组件族按语义映射；示例未实现'],
        ['无障碍与验证', 'UIAccessibility / 屏幕阅读器、路标、键盘与手柄焦点导航、DPI 与文本缩放、高对比与减少动效回退', '需 UE 4 / UE 5 目标平台（桌面 / 移动）验证；尚未执行']
      ]
    },
    {
      id: 'gtk4',
      label: 'GTK 4 / Linux',
      name: 'GTK 4',
      stack: 'Linux 桌面',
      stage: '后续规划',
      summary: '拟以 GTK 控件和 CSS 样式类适配 Linux 桌面。',
      meta: '计划以 GTK 4 控件为基础，保留桌面应用的键盘和输入法交互。',
      delivery: '源码目录暂定为 platforms/gtk4/，语言绑定与分发方式待定。',
      checks: 'Wayland 与 X11 下的输入法、焦点、缩放及高对比度',
      rows: [
        ['颜色语义角色', '将明暗色卡映射到 GTK CSS 样式类和控件状态', '切换主题时核对选中、禁用与焦点提示'],
        ['长度与排版', '遵循系统字体和控件尺寸请求', '放大字体后检查中文标签与按钮高度'],
        ['圆角与间距', '用样式类区分圆角档位，布局保留控件间距', '检查紧凑布局中的焦点提示是否完整'],
        ['表面与透明度', '分别设计普通容器与菜单浮层的背景', '无背景采样或高对比度时使用实色'],
        ['动效', '评估侧栏展开与收起的布局过渡', '系统关闭动画时直接显示终态'],
        ['组件与弹层', '从按钮、文本框和弹出菜单验证输入与焦点管理', '比较 Wayland 和 X11 下的中文候选定位'],
        ['无障碍与验证', '检查键盘遍历、读屏标签与高对比度主题', '确认弹层关闭后焦点返回触发控件']
      ]
    },
    {
      id: 'godot',
      label: 'Godot / Control',
      name: 'Godot',
      stack: 'Control · Theme',
      stage: '后续规划',
      summary: '拟为游戏菜单和 HUD 提供可复用的界面主题与控件。',
      meta: '计划用 Theme 资源为 Control 节点提供共享外观。',
      delivery: '源码目录暂定为 platforms/godot/，引擎版本和交付形式待定。',
      checks: '多分辨率布局、手柄与键盘导航、输入设备切换和焦点恢复',
      rows: [
        ['颜色语义角色', '将各状态的文字和背景颜色映射到 Theme 资源', '比较明暗场景下的文字对比度'],
        ['长度与排版', '按视口和界面缩放调整字体与最小尺寸', '检查宽屏、窄屏与长文本'],
        ['圆角与间距', '使用 StyleBox 表达控件外壳与内容边距', '缩放后检查圆角和焦点标记'],
        ['表面与透明度', '分开控制 HUD 面板与暂停菜单的背景', '采样成本过高时使用实色'],
        ['动效', '验证菜单进出及快速返回时的过渡', '减少动效时立即完成切换'],
        ['组件与弹层', '组合按钮、设置滑块和确认弹窗', '模态弹窗打开时避免输入落到游戏场景'],
        ['无障碍与验证', '为手柄和键盘规划焦点顺序', '切换输入设备时保留当前选中项']
      ]
    },
    {
      id: 'avalonia',
      label: 'Avalonia / .NET',
      name: 'Avalonia',
      stack: 'C# · XAML',
      stage: '后续规划',
      summary: '拟提供独立的跨平台 .NET 桌面组件库。',
      meta: '计划用 XAML 样式与控件主题映射 Aether 的外观和交互状态。',
      delivery: '源码目录暂定为 platforms/avalonia/，与 Windows 的 WinUI 方向分开适配。',
      checks: '跨屏缩放、明暗主题切换、输入法、键盘与读屏操作',
      rows: [
        ['颜色语义角色', '将语义色映射为主题资源，控件样式引用资源', '切换深浅主题时检查已打开的弹层'],
        ['长度与排版', '以逻辑尺寸表达字号和间距', '窗口跨屏后检查混合缩放与文本裁切'],
        ['圆角与间距', '在控件主题中提供默认圆角和紧凑布局', '保留单个控件的局部覆盖'],
        ['表面与透明度', '区分普通容器、窗口和弹层的背景资源', '无法采样时回退到高对比度实色'],
        ['动效', '用状态变化驱动按钮反馈和侧栏开合', '连续切换时检查终态尺寸与焦点'],
        ['组件与弹层', '从表单、下拉菜单与对话框验证数据绑定', '检查输入法候选和跨屏弹层定位'],
        ['无障碍与验证', '评估读屏名称、键盘导航和系统缩放', '确保验证错误可通过文字识别']
      ]
    },
    {
      id: 'javafx',
      label: 'JavaFX / Java',
      name: 'JavaFX',
      stack: 'Java · OpenJFX',
      stage: '后续规划',
      summary: '独立于已交付的 Java Swing 组件库，尚未开发。',
      meta: '计划以 JavaFX 控件与 CSS 样式实现共享视觉规范。',
      delivery: '源码目录暂定为 platforms/javafx/，与现有 platforms/jvm/ 下的 Swing 包分别交付。',
      checks: '字体与窗口缩放、中文输入法、弹层定位和键盘焦点',
      rows: [
        ['颜色语义角色', '通过 JavaFX CSS 样式类和伪类表达交互状态', '对照禁用、悬停、聚焦和选中状态'],
        ['长度与排版', '按场景和字体尺寸调整布局', '检查大字号输入框和多行标签'],
        ['圆角与间距', '用样式表设置背景圆角与内边距', '验证全局档位和局部样式优先级'],
        ['表面与透明度', '按容器和弹层分别设置背景填充', '减少透明度时保留实色背景'],
        ['动效', '评估标签页和侧栏切换时的进出动画', '关闭动效后检查布局与交互终态'],
        ['组件与弹层', '以文本框、选项列表和菜单验证事件处理', '检查输入法组合文本、候选窗口及菜单位置'],
        ['无障碍与验证', '验证焦点遍历、快捷键和读屏名称', '与 Swing 分别运行交互测试']
      ]
    }
  ];

  function plannedBadge(platform) {
    return `${platform.stage || '规划中'} · 未开发`;
  }

  const PLANNED_SUMMARY = PLANNED_PLATFORMS.map(platform => ({
    name: platform.label,
    version: '—',
    status: 'planned',
    badge: plannedBadge(platform),
    note: platform.summary || '仅有设计映射示例，尚未开发或发布。'
  }));
  const PLATFORM_TOTAL_COUNT = IMPLEMENTED_PLATFORMS.length + PREVIEWS.length + PLANNED_PLATFORMS.length;
  const PLATFORM_SUMMARY = [
    ...IMPLEMENTED_PLATFORMS,
    ...PREVIEW_SUMMARY,
    ...PLANNED_SUMMARY,
    { name: 'tools/token-check / Python 3', version: 'v0.1.0', status: 'tool', note: '只读令牌对齐校验工具；Web 474 + JVM 323 + Go 471 + Python 546 + 预览端 5 = 1819 项全部通过；Unity 与 Qt 目录暂无校验器，动态跳过并报告' }
  ];

  function renderPlannedPlatform(platform) {
    const rows = platform.rows.map(row =>
      `<tr><td>${row[0]}</td><td>${row[1]}</td><td>${row[2]}</td></tr>`
    ).join('');
    return `<section class="ae-card ae-tint-peach studio-section platform-section">
      <div class="platform-top">
        <h3>${esc(platform.name)} <span class="muted small">${esc(platform.stack)}</span></h3>
        <span class="ae-badge ae-warning">${esc(plannedBadge(platform))}</span>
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

  function renderImplementedPlatform(platform, noteLabel) {
    const rows = platform.rows.map(row =>
      `<tr><td>${row[0]}</td><td>${row[1]}</td><td>${row[2]}</td></tr>`
    ).join('');
    return `<section class="ae-card ${platform.tint} studio-section platform-section">
      <div class="platform-top">
        <h3>${esc(platform.name)} <span class="muted small">${esc(platform.stack)}</span></h3>
        <span class="ae-badge ae-success">已实现 · ${esc(platform.version)}</span>
      </div>
      <p class="platform-meta">${platform.meta}</p>
      <div class="table-wrap table-wrap--wide" role="region" aria-label="${esc(platform.name)} 映射表" tabindex="0">
        <table class="ae-table">
          <thead><tr><th scope="col">共享语义</th><th scope="col">${esc(platform.name)} 映射与实现</th><th scope="col">说明 / 验证</th></tr></thead>
          <tbody>${rows}</tbody>
        </table>
      </div>
      ${alertBox(`${esc(noteLabel)}：${platform.note}`)}
    </section>`;
  }

  const FLUTTER_EXAMPLES = [
    {
      id: 'charts', label: '图表',
      note: '切换折线、面积和柱状图可对比两周的专注时长。用鼠标、触摸或方向键选中一天，下方的统计卡会同步更新。',
      light: '浅色宽屏下的双系列折线图，周五的两个数据点突出显示，下方是本周的迷你趋势图',
      dark: '深色窄屏下的分组柱状图，选中周五，本周比上周多专注 45 分钟'
    },
    {
      id: 'media', label: '媒体',
      note: '拖动时间轴预览画面，在播放队列中搜索和切换条目。示例用 Flutter 绘制无声动画，接入视频时由宿主提供播放画面。',
      light: '桌面画廊中的环行轨迹动画和播放控制条，进度停在 24 秒片段的开头',
      dark: '窄屏播放器下方是可搜索的三项队列，当前选中环行轨迹'
    },
    {
      id: 'content', label: '内容',
      note: '记录详情沿用数据页的选中项，展示时长、完成比例和进度条代码。代码可以换行，复制时保留原文。',
      light: '设计评审的详情头、专注时长统计、摘要和带行号的 Dart 代码卡片',
      dark: '窄屏下封面和标题上下排列，统计卡与摘要依次展示'
    },
    {
      id: 'structure', label: '导航',
      note: '用面包屑返回上级目录，或在树状视图中展开任务。命令面板支持按多个关键词筛选画廊分类。',
      light: '任务目录的操作栏、面包屑、树状视图和键盘导航折叠面板',
      dark: '窄屏命令面板，搜索框下方列出可前往的画廊分类'
    },
    {
      id: 'data', label: '数据',
      note: '在「更多」里打开组件画廊。点表头排序，切到列表后仍保留当前页和选中的记录。',
      light: '浅色组件画廊，数据展示分类中按开始时间降序排列专注记录，选中设计评审',
      dark: '深色窄屏画廊用列表展示相同记录，分页切换为上一页和下一页按钮'
    },
    {
      id: 'layout', label: '布局',
      note: '拖动分隔条调整任务区和笔记区，双击均分。用视图菜单、右键或长按切换到上下分栏。',
      light: '桌面工作区显示菜单栏、阅读计划和左右分栏，任务区占四成，底部显示同步状态',
      dark: '窄屏下打开视图菜单，可以隐藏笔记、上下分栏或还原布局'
    },
    {
      id: 'pickers', label: '选取',
      note: '选择日期和时间，搜索专注环境，调整任务标记颜色。点击快捷键后可录入组合键，按 Esc 取消。',
      light: '计划设置中显示生效日期、开始时间、环境、任务标记颜色和 Ctrl 加 J 快捷键',
      dark: '深色取色面板包含十六进制输入框和红、绿、蓝、透明度四个滑块'
    },
    {
      id: 'utilities', label: '导入',
      note: '将示例文件拖入导入区，或从列表中选择文件名。下方可添加、编辑和移除搜索路径，示例不会读写磁盘。',
      light: '资料库中提供三个拖放示例、文件选择区和两条可编辑的搜索路径',
      dark: '深色窄屏下示例文件名自动换行，已选中读书笔记，下方可输入路径'
    },
    {
      id: 'controls', label: '控件',
      note: '拖动滑块查看完成率，滚动下方列表查看往期记录。关闭目标时，历史记录会收起，开启减少动效后立即切换。',
      light: '目标进度页选择日目标，滑块和进度条同步显示百分之六十，下方列出每日完成率',
      dark: '深色窄屏下的目标开关、重置按钮和可以单独滚动的往期记录'
    },
    {
      id: 'overlays', label: '浮层',
      note: '点「查看明细」展开计划抽屉。点问号查看进度说明，气泡会根据剩余空间调整位置。',
      light: '计划明细抽屉从右侧展开，显示当前任务、时长和重复日期，底部可编辑安排',
      dark: '窄屏下的进度说明气泡，提供调整进度的入口'
    },
    {
      id: 'feedback', label: '反馈',
      note: '保存计划后，右下角会出现轻提示。刷新概览时，骨架屏和加载指示器会暂时代替原内容。',
      light: '专注计划保存成功，右下角的轻提示带有关闭按钮',
      dark: '概览正在刷新，加载指示器下方是三块骨架占位'
    },
    {
      id: 'schedule', label: '表单',
      note: '用单选按钮设置重复方式，在多选框里搜索星期。切换到窄屏时，字段名移到控件上方。',
      light: '浅色专注安排，侧栏展开，周一、周三和周五已选中，全选工作日为半选状态',
      dark: '深色窄屏下展开的星期多选菜单，勾选的日期与宽屏同步'
    }
  ];

  const RUST_EXAMPLES = [
    {
      id: 'charts', label: '图表', note: '切换折线、面积与柱状图，选中一天，对照两周的专注时长。',
      light: '浅色面积图选中周五，本周 120 分钟，比上周多 45 分钟，下方有两张趋势卡',
      dark: '深色窄屏柱状图将两周的时长按天并排，周五的两根柱子高亮'
    },
    {
      id: 'controls', label: '控件', note: '拖动滑块调整目标进度，进度条与百分比同步更新。日目标和周目标分别保留进度。',
      light: '已启用日目标，进度为 65%，下方并列四种状态徽标',
      dark: '窄屏下的日目标、进度滑块和保存、重置与禁用按钮'
    },
    {
      id: 'forms', label: '表单', note: '设置专注与休息时长，选择每周的重复日期，记下阅读计划。',
      light: '晨间阅读计划中专注与休息时长并排显示，选择了周一、周三和周五',
      dark: '窄屏下两个时长输入框纵向排列，星期选择随宽度换行'
    },
    {
      id: 'pickers', label: '选择', note: '在日历里选日期，用滑块或十六进制色值设置标记，也可以录入快捷键。',
      light: '浅色日历选中 2027 年 1 月 6 日，右侧是颜色、地点和快捷键输入',
      dark: '深色窄屏日历下面依次显示开始时间和任务标记'
    },
    {
      id: 'data', label: '数据', note: '按专注分钟数排序，翻页查看记录，或切换到列表后打开详情。',
      light: '表格按分钟降序排列，选中 65 分钟的设计评审记录',
      dark: '深色三列表格，下方显示分页按钮和所选记录摘要'
    },
    {
      id: 'content', label: '内容', note: '查看任务时长、地点和日期，复制下方的 Rust 进度条示例。',
      light: '设计评审详情及进度条，下方是带行号的 Rust 代码卡',
      dark: '深色详情面板和可横向滚动的代码区'
    },
    {
      id: 'structure', label: '导航', note: '展开任务树，选中任务后查看下方路径。命令面板可以搜索分类。',
      light: '工作与学习两组任务已展开，面包屑显示工作下的设计评审',
      dark: '窄屏导航下的任务树、路径和键盘操作提示'
    },
    {
      id: 'layout', label: '布局', note: '拖动分隔条分配任务和笔记的空间，也可以切成上下分栏。',
      light: '浅色工作区的任务和笔记左右排列，底部显示同步状态',
      dark: '深色窄屏保留双栏，笔记文字随分栏宽度换行'
    },
    {
      id: 'overlays', label: '浮层', note: '从计划操作打开详情、确认框或抽屉，按 Esc 关闭浮层。',
      light: '浅色页面覆盖遮罩，中央弹窗显示晨间阅读计划与编辑按钮',
      dark: '深色详情弹窗在窄屏中保留两侧边距和关闭按钮'
    },
    {
      id: 'media', label: '媒体', note: '拖动时间轴或搜索播放队列。示例用 Iced 画布绘制无声动画，视频解码由宿主接入。',
      light: '行星轨迹停在第 6 秒，下面排列播放、字幕、全屏和队列控件',
      dark: '深色小窗中的轨迹画面与换行后的媒体控件，下方为三条队列记录'
    },
    {
      id: 'files', label: '路径', note: '拖入 Markdown 或文本文件查看文件名，也可以增删和编辑搜索路径。示例不读取文件内容。',
      light: '导入区域已选读书笔记文件，下面有两条搜索路径',
      dark: '深色拖放区下方是路径输入框、编辑和删除操作'
    },
    {
      id: 'appearance', label: '外观', note: '调整色卡、圆角、密度与表面，切换分类后保留选择。磨砂示例使用应用自己的背景。',
      light: '浅色渐变背景卡片，容器表面已开启，下方是主题与动效选项',
      dark: '深色磨砂背景卡片和随窄屏自动换行的外观选项'
    }
  ];

  const GALLERIES = [
    { key: 'rust', name: 'Rust / Iced', renderer: 'Iced 的 tiny-skia 后端', examples: RUST_EXAMPLES, wide: 1000, narrow: 392, height: 800 },
    { key: 'flutter', name: 'Flutter', renderer: 'Flutter 组件测试', examples: FLUTTER_EXAMPLES, wide: 856, narrow: 320, height: 820 }
  ];

  function renderGalleryPreview({ key, name, renderer, examples, wide, narrow, height }) {
    const tabs = examples.map(({id, label}, i) => `
      <button class="ae-tab" id="${key}-tab-${id}" role="tab" aria-selected="${i === 0}" aria-controls="${key}-panel-${id}">${label}</button>`).join('');
    const panels = examples.map(({id, note, light, dark}, i) => `
      <div id="${key}-panel-${id}" role="tabpanel" aria-labelledby="${key}-tab-${id}"${i ? ' hidden' : ''}>
        <p class="section-intro">${esc(note)}</p>
        <div class="native-shots">
          <a href="./images/${key}-${id}-light.png">
            <img src="./images/${key}-${id}-light.png" alt="${esc(light)}" width="${wide * 1.5}" height="${height * 1.5}" loading="lazy">
            宽屏 · ${wide} × ${height}
          </a>
          <a href="./images/${key}-${id}-dark.png">
            <img src="./images/${key}-${id}-dark.png" alt="${esc(dark)}" width="${narrow * 1.5}" height="${height * 1.5}" loading="lazy">
            窄屏 · ${narrow} × ${height}
          </a>
        </div>
      </div>`).join('');
    return `<figure class="native-preview" style="--wide: ${wide}fr; --narrow: ${narrow}fr" id="${key}">
      <figcaption>
        <div class="section-heading"><h4>${name} · 组件画廊</h4><span class="ae-badge">66 个组件</span></div>
        <p class="section-intro">以下截图由 ${renderer}渲染，点击可查看原图。</p>
      </figcaption>
      <div class="ae-tabs">
        <div role="tablist" aria-label="${name} 示例">${tabs}</div>
        ${panels}
      </div>
    </figure>`;
  }

  function renderPreviews() {
    const cards = PREVIEWS.map(p => `<article class="tile platform-status-item">
      <div class="platform-status-main">
        <strong>${esc(p.name)}</strong>
        <span class="small muted">${esc(p.stack)}</span>
      </div>
      <p>${esc(p.theme)}</p>
      <p class="small">${esc(p.checks)}</p>
      <p class="small muted">仍需验证${esc(p.pending)}。</p>
      <a href="../platforms/${esc(p.id)}/README.md">${esc(p.name)} 接入与示例</a>
    </article>`).join('');
    return `<section class="ae-card ae-tint-mist studio-section" aria-label="组件库开发预览">
      <div class="section-heading"><h3>开发预览</h3><span class="ae-badge">尚未发版</span></div>
      <p class="section-intro">SwiftUI、Compose 与 WinUI 3 各提供 16 个组件。<a href="#rust">Rust / Iced</a> 和 <a href="#flutter">Flutter</a> 各提供 66 个组件，可在下方对照宽屏与窄屏效果。<a href="../docs/native-preview.md">查看组件对照与测试范围</a></p>
      <div class="platform-status-list">${cards}</div>
      ${GALLERIES.map(renderGalleryPreview).join('')}
    </section>`;
  }

  function renderToolCheckCard() {
    const tool = TOOL_CHECK;
    const rows = tool.rows.map(row =>
      `<tr><td>${row[0]}</td><td>${row[1]}</td><td class="cell-nowrap">${row[2]}</td><td>${row[3]}</td></tr>`
    ).join('');
    return `<section class="ae-card studio-section platform-section">
      <div class="platform-top">
        <h3>${esc(tool.name)} <span class="muted small">${esc(tool.stack)}</span></h3>
        <span class="ae-badge ae-tint-mist">工具 · 已实现 · ${esc(tool.version)}</span>
      </div>
      <p class="platform-meta">${tool.meta}</p>
      <div class="table-wrap table-wrap--wide" role="region" aria-label="token-check 校验范围" tabindex="0">
        <table class="ae-table">
          <thead><tr><th scope="col">平台</th><th scope="col">检查文件</th><th scope="col">检查项</th><th scope="col">检查范围</th></tr></thead>
          <tbody>${rows}</tbody>
        </table>
      </div>
      <p class="platform-meta" style="margin:.65rem 0 0">${tool.note}</p>
    </section>`;
  }

  function renderPlatforms() {
    const summaryRows = PLATFORM_SUMMARY.map(platform => {
      const badgeClass = platform.status === 'implemented' ? 'ae-success' : platform.status === 'planned' ? 'ae-warning' : 'ae-tint-mist';
      const badgeText = platform.status === 'implemented' ? '已实现' : platform.status === 'tool' ? '工具 · 已实现' : esc(platform.badge);
      return `<div class="tile platform-status-item">
        <div class="platform-status-main">
          <strong>${esc(platform.name)}</strong>
          ${platform.version === '—' ? '<span class="muted small">版本 —</span>' : `<code>${esc(platform.version)}</code>`}
          <span class="ae-badge ${badgeClass}">${badgeText}</span>
        </div>
        <p class="small muted">${esc(platform.note)}</p>
      </div>`;
    }).join('');
    const webRows = WEB_MAPPINGS.map(row => `<tr><td>${row[0]}</td><td>${row[1]}</td><td>${row[2]}</td></tr>`).join('');
    return `<div class="view-stack">
      <header class="view-head">
        <h2>平台映射</h2>
        <p>Web、JVM、Go、Python、Unity 与 Qt 已交付。Qt Quick 可面向 Linux、Windows 和 macOS 分别构建，目前仅在 ARM64 Linux 上实测。SwiftUI、Jetpack Compose、WinUI 3、Flutter 和 Rust / Iced 已进入开发预览。</p>
      </header>
      <section class="ae-card ae-tint-mist studio-section">
        <div class="section-heading"><h3>平台状态总览</h3><span class="ae-badge ae-success">已交付 ${IMPLEMENTED_PLATFORMS.length} / ${PLATFORM_TOTAL_COUNT} · 预览 ${PREVIEWS.length}</span></div>
        <div class="platform-status-list" aria-label="平台实现状态">${summaryRows}</div>
        ${alertBox('Qt Quick <code>qt/v0.1.0</code> 提供桌面源码包。其他已实现平台为 Web（HTML、CSS、JavaScript）<code>web/v0.2.0</code>、JVM / Java 17 Swing <code>v0.1.0</code>（headless 验证 <code>PASSED (2361 checks)</code>，含 <code>AetherChart</code> / <code>AetherPathListEditor</code> / <code>AetherEmptyState</code> / <code>AetherStat</code> / <code>AetherSummary</code> / <code>AetherDetailHeader</code> / <code>AetherContentPanel</code> / <code>AetherDrawer</code> / <code>AetherSkeleton</code> / <code>AetherSpinner</code>）、Go 1.27 标准库 <code>v0.1.0</code>（<code>go vet ./...</code> 与 <code>go test ./...</code> 通过（含布局外壳 / Menu / Table / CodeCard / Chart / 内容组件 / 详情头 / 内容面板 / 抽屉 / 骨架 / 加载指示器 / PathListEditor 渲染与状态断言））、Python 3 标准库 <code>v0.1.0</code>（零第三方依赖 <code>aether_ui</code>，<code>PYTHONDONTWRITEBYTECODE=1 python3 -m unittest discover -s tests -v</code> 140 tests 通过（含 <code>test_contentpanel.py</code> 12 项与焦点高光对比自适应校验），含 260 色值、输入 / 浮层 / 内容 / 内容面板 / 路径 / 数据展示 / 布局外壳 / 抽屉 / 骨架 / 加载指示器组件像素与状态字段 / 局部覆盖 / 浮层表面 / reduced 回退 / showcase 参数断言）以及 Unity / C#（UPM 包 <code>com.askaeth.aether-ui</code> <code>v0.1.1</code>，Unity 2022.3，零外部依赖，<code>Runtime/Core</code> 令牌 / 五套色卡 / 主题与覆盖 / 表面解析 / 圆角 / 动效 + <code>Runtime/Components</code> 完整 UI Toolkit 组件集（首批控件 Card / Button / Badge / Alert / Switch / Checkbox / Radio / Slider / Progress / TextField / TextArea / Select / Tabs / List；浮层 Dialog / Drawer / Toast / Menu；布局外壳 Topbar / Bottombar / Sidebar；加载 Skeleton / Spinner；数据 Table / CodeCard / Chart；内容 EmptyState / Stat / Summary / DetailHeader / ContentPanel；路径 PathListEditor；媒体 VideoPlayer（含直播 UI）；动态动效 Motion），Unity Editor 6000.7.1f1 本地批处理通过 11 个套件共 9869 项检查，无真实 backdrop blur / 阴影 / UXML·USS 资源，无代码语法高亮与图表指针 tooltip；VideoPlayer 反射后端需宿主启用 com.unity.modules.video（不捆绑播放库）、直播无 DVR/直播边缘/无字幕轨道解析）；<code>tools/token-check</code> 只读核对 Web 474 + JVM 323 + Go 471 + Python 546 + 预览端 5 = 1819 项全部通过（Unity 与 Qt 目录暂无校验器，动态跳过并报告）。未开发的组件库仅提供设计示例。JavaFX 与已交付的 Java Swing 包分别统计。')}
      </section>
      <section class="ae-card studio-section platform-section">
        <div class="platform-top">
          <h3>Web <span class="muted small">HTML · CSS · JavaScript</span></h3>
          <span class="ae-badge ae-success">已实现 · web/v0.2.0</span>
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
      ${renderImplementedPlatform(JVM_PLATFORM, 'JVM 验证与已知限制')}
      ${renderImplementedPlatform(GO_PLATFORM, 'Go 验证与已知限制')}
      ${renderImplementedPlatform(PYTHON_PLATFORM, 'Python 验证与已知限制')}
      ${renderImplementedPlatform(UNITY_PLATFORM, 'Unity 验证与已知限制')}
      ${renderImplementedPlatform(QT_PLATFORM, 'Qt 已知限制')}
      ${renderPreviews()}
      ${renderToolCheckCard()}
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
      ['密度、圆角、空间姿态', `密度 ${Object.keys(T.density).join(' / ')}；圆角 ${Object.keys(T.radiusModes).join(' / ')}；空间姿态 spatial.enabled = ${String(sp.enabled)}（可选实验轴，默认关闭）。`],
      [`容器表面 <code>data-ae-container</code> / ContainerMode`, `Web <code>data-ae-container="on|off"</code>（默认 <code>off</code>）；JVM <code>ContainerMode</code> OFF / ON；Go <code>ContainerOff</code> / <code>ContainerOn</code>；Python <code>ContainerMode</code> <code>OFF</code> / <code>ON</code>（默认 OFF；容器含布局外壳 <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>、<code>AetherContentPanel</code> 与 <code>AetherDrawer</code>，<code>AetherSkeleton</code> / <code>AetherSpinner</code> 为平面元素）；Unity <code>AetherContainerMode</code> <code>Off</code> / <code>On</code>（默认 Off；容器含 <code>AetherCard</code>、<code>AetherTabs</code> 标签栏、<code>AetherList</code>、<code>AetherDrawer</code>、布局外壳、<code>AetherTable</code>、<code>AetherCodeCard</code>、<code>AetherChart</code>、<code>AetherEmptyState</code> / <code>AetherStat</code> / <code>AetherSummary</code> / <code>AetherDetailHeader</code> / <code>AetherContentPanel</code>、<code>AetherPathListEditor</code> 与 <code>AetherVideoPlayer</code>，<code>AetherDialog</code> / <code>AetherToast</code> / <code>AetherMenu</code> 浮层与控件保持自身表面，<code>AetherSkeleton</code> / <code>AetherSpinner</code> 为平面加载元素、<code>AetherMotion</code> 为纯辅助类不读取容器轴）。Qt 使用 AetherTheme.containers 和卡片的 container 属性。只控制容器型组件外壳，默认关闭；局部覆盖优先且不向普通子组件继承；控件与浮层保持自身表面；不影响 surface / transparency / radius 与色卡。`]
    ].map((axis, index) =>
      `<div class="axis-card"><h4><span class="axis-num" aria-hidden="true">${index + 1}</span>${axis[0]}</h4><p>${axis[1]}</p></div>`
    ).join('');

    const attrRows = [
      ['<code>data-ae-theme</code>', '<code>html</code>', 'light / dark', `选择明暗语义色角色；默认 light。`],
      ['<code>data-ae-palette</code>', '<code>html</code>', paletteApi.values.join(' / '), `覆盖配对语义色与数据色；默认 ${paletteApi.default}；未知值回退 ${paletteApi.unknownValue}；aether-palettes.css 在 aether.css 之后加载；与主题独立。`],
      ['<code>data-ae-surface</code>', 'html 或局部组件', sm.values.join(' / '), `表面填充与背景模糊；默认 ${sm.default}；局部显式覆盖优先于全局。`],
      ['<code>data-ae-container</code>', '<code>html</code> 或容器元素自身', 'on / off', `容器表面开关；默认 off；局部 on / off 覆盖根级设置且不向普通子元素继承；只控制容器型组件外壳，不改变 surface / transparency / radius 与色卡；控件、菜单、对话框、Toast 保持自身表面。`],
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
      ['Web / HTML、CSS、JS', '键盘焦点（左下角 L 形高光；非填充控件保持 primary / 非法输入 danger，填充控件按填充对比自适应）、读屏、<code>prefers-reduced-motion</code>、<code>prefers-reduced-transparency: reduce</code>、<code>prefers-contrast: more</code>、<code>forced-colors: active</code>、浏览器缩放与触屏', '无 <code>backdrop-filter</code> / <code>color-mix</code> → 实色；减少透明 / 高对比 / 强制颜色 → 关闭模糊使用实色；减少动效 → 0ms 与静态终态；容器表面开关默认 off，关闭时只移除容器外壳并保留布局 / 焦点 / 状态；<code>file://</code> 离线可用。'],
      ['JVM / Java 17、Swing', '宿主设置 <code>reducedTransparency</code> / <code>reducedMotion</code> / <code>highContrast</code>；组件提供键盘焦点（非填充 primary / 非法 danger，填充控件按填充对比自适应：深色填充浅色高光、浅色填充深色约 55% 半透明高光）、可访问名称与触发支持；headless 断言语义文字 / 底色对比 ≥ 4.5:1', 'Swing 无背景模糊：默认实色填充、模糊 0，保留面内洗色 / 高光 / 状态；<code>reducedTransparency</code> 与高对比强制实色、模糊 0（高对比关闭洗色、高光与柔影，焦点回退为 3px <code>text</code> 实线轮廓）；均不能绕过容器 OFF 的透明语义；未做完整读屏遍历验证。'],
      ['Go / Go 1.27 标准库', '无事件循环、读屏或系统偏好自动探测；焦点、键盘与读屏由宿主应用负责；渲染断言覆盖对比度、禁用、焦点（非填充 primary / 非法 danger，填充控件按填充对比自适应）与非法状态', '默认 <code>BackdropBlurAvailable=false</code> → 实色填充、模糊 0，保留 wash / 高光 / 状态；<code>WithBackdropBlurAvailable(true)</code> 仅静态近似；<code>reduced</code> 强制实色且模糊 0；容器 OFF 不改变表面回退。'],
      ['Python / Python 3 标准库', '无事件循环、读屏或系统偏好自动探测；焦点、键盘与读屏由宿主应用负责；测试覆盖 260 色值与全部已实现组件（含布局外壳 / 内容面板 / 抽屉 / 骨架 / 加载指示器）像素 / 状态字段 / 局部覆盖 / 浮层表面 / reduced 回退 / 焦点高光对比自适应与 PNG 编码', '默认 <code>backdrop_blur_available=False</code> → 实色填充、模糊 0，保留面内 wash / 高光 / 状态；<code>with_backdrop_blur_available(True)</code> 仅静态近似；<code>reduced</code> 强制实色且模糊 0；容器 OFF 不改变表面回退。'],
      ['Unity / C#、UI Toolkit', '宿主设置 <code>ReducedTransparency</code> / <code>ReducedMotion</code> / <code>HighContrast</code> / <code>BackdropBlurAvailable</code>；组件提供键盘焦点（左下角 L 形高光；非填充控件 <code>primary</code> / 非法输入 <code>danger</code>，填充控件按填充对比自适应，媒体播放器舞台/中央按钮/控制栏同样支持）、<code>focusable</code> / <code>tabIndex</code> 与 <code>AccessibleName</code> / <code>AccessibleDescription</code> / <code>AccessibleRole</code> 字段（直播状态与禁用的 seek/倍速在可访问描述中说明）；<code>AetherMotion</code> 在 <code>AetherTheme.ReducedMotion</code> / 选项减少动效时立即完成；Unity 2022.3 UI Toolkit 未提供完整运行时读屏节点 API，读屏节点由宿主按平台接入', 'UI Toolkit 2022.3 无真实背景模糊 / 背景采样：半透明表面只绘制解析后的半透明填充、模糊半径 0，并显式标记 <code>BackdropBlurFallbackActive</code> 与 <code>FallbackReason</code>（媒体播放器舞台/玻璃控制栏/LIVE 徽标同样标记）；宿主未声明背景模糊、减少透明度或高对比 → 实色回退；高对比改为 3px <code>text</code> 实色轮廓并关闭洗色；减少动效 → 过渡 0ms、按压缩放 1.0、进入位移 0；容器 OFF 不改变表面回退；视频播放器不捆绑播放库，反射后端依赖宿主启用 <code>com.unity.modules.video</code>，直播无 DVR/直播边缘/字幕解析。'],
      ['Qt / Qt Quick', '支持键盘焦点、减少动效和降低透明度。', '软件渲染时背景模糊回退为实色，视频仅播放音轨。'],
      ['SwiftUI · 开发预览', '待验证 VoiceOver、动态字体和安全区', '读取系统减少透明度与减少动效设置，卡片可回退为实色。'],
      ['Compose · 开发预览', '待验证 TalkBack、系统字体、触控热区与输入法', '卡片使用实色预混，可关闭自定义进度与页面过渡。'],
      ['WinUI 3 · 开发预览', '待验证讲述人、高 DPI、系统高对比度与键盘导航', '卡片使用实色预混，可关闭背景与页面过渡。'],
      ['Rust / Iced · 开发预览', '已测试中文预编辑与提交事件，待验证系统输入法和读屏', '减少透明度时用实色，减少动效时侧栏与页面直接完成切换。'],
      ['Flutter · 开发预览', '组件测试覆盖高对比度、减少动效与局部深色，待读屏实测', '高对比度下关闭背景滤镜，减少动效时直接显示进度和目标页。'],
      ['Unreal Engine 4/5 / C++、Blueprint、UMG / Slate', 'UIAccessibility / 屏幕阅读器、键盘与手柄焦点导航、DPI 与文本缩放、高对比、减少动效', '材质 HLSL 模糊近似不可用或低性能 → 实色回退；减少透明 → 不透明；减少动效 → 直接呈现终态。'],
      ['GTK 4（后续规划）', '拟检查键盘遍历、读屏、文本缩放和高对比度主题', '关闭动效时直接完成切换，高对比度下使用实色。'],
      ['Godot（后续规划）', '拟检查手柄、键盘和指针切换时的焦点顺序与可见性', '保留选中项，低性能设备使用实色菜单。'],
      ['Avalonia（后续规划）', '拟检查跨屏缩放、读屏名称和键盘操作', '保留可见焦点和文字错误提示，必要时使用实色。'],
      ['JavaFX（后续规划）', '拟检查读屏、快捷键、中文输入法和大字号布局', '减少动效时直接完成布局，保持焦点可见。'],
    ].map(row => `<tr><td>${row[0]}</td><td>${row[1]}</td><td>${esc(row[2])}</td></tr>`).join('');

    const plannedRows = PLANNED_PLATFORMS.map(platform =>
      `<tr>
        <td>${esc(platform.name)} <span class="muted small">${esc(platform.stack)}</span></td>
        <td><span class="ae-badge ae-warning">${esc(plannedBadge(platform))}</span></td>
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
        <p>说明共享语义契约与平台适配层的分工、容器表面开关的跨端语义、Web 属性与 CSS 变量映射、未实现平台边界、无障碍与降级差异，以及 Spatial 与透明折砖等实验轴。只读阶段不提供编辑 / 导出。</p>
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
        <div class="section-heading"><h3>Web 属性与 CSS 变量映射</h3><span class="ae-badge">Web v0.2.0</span></div>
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

      <section class="ae-card ae-tint-peach studio-section">
        <div class="section-heading"><h3>容器表面开关跨端语义</h3><span class="ae-badge">默认关闭 · 含开发预览</span></div>
        <p class="section-intro">已交付平台与开发预览共享容器开关语义：默认关闭；开启后只让容器型组件绘制外壳（背景、渐变、模糊与阴影）；局部设置优先于全局且不向普通子组件继承；控件与浮层保持自身表面；开关不改变 surface / transparency / radius 与色卡，也不改变无障碍回退。</p>
        <div class="table-wrap table-wrap--wide" role="region" aria-label="容器表面开关跨端映射" tabindex="0">
          <table class="ae-table">
            <thead><tr><th scope="col">平台</th><th scope="col">全局开关与默认</th><th scope="col">局部覆盖与继承</th><th scope="col">容器范围</th><th scope="col">控件与浮层例外 / 差异</th></tr></thead>
            <tbody>
              <tr>
                <td>Web <span class="muted small">v0.2.0</span></td>
                <td><code>&lt;html data-ae-container="on|off"&gt;</code>；默认 <code>off</code></td>
                <td>元素自身 <code>data-ae-container="on"</code> / <code>"off"</code> 覆盖根级；只作用于命中容器类或角色的元素自身，不向普通子元素继承</td>
                <td><code>.ae-card</code>、<code>.ae-content-panel</code>、<code>.ae-topbar</code>、<code>.ae-bottombar</code>、<code>.ae-sidebar</code>、<code>.ae-stat</code>、<code>.ae-list</code>、<code>.ae-path-editor</code>、<code>.ae-empty-state</code>、<code>.ae-detail-header</code>、<code>.ae-summary</code>、<code>.ae-table</code>、<code>.ae-tabs [role="tablist"]</code>；表格表头/行填充与空间版 <code>.ae-spatial-panel.ae-card</code> 背景伪元素同步透明</td>
                <td>按钮、输入、选择、开关、滑块、徽标、提示条等控件与菜单、对话框、Toast 浮层保持表面；脚本生成的图表、代码卡片、媒体卡片按根级开关决定；Transport 卡片可用 <code>mountTransport(..., { surface: 'none' })</code> 或局部 <code>off</code> 单独关闭</td>
              </tr>
              <tr>
                <td>JVM <span class="muted small">v0.1.0</span></td>
                <td><code>AetherTheme.withContainerMode(ContainerMode.ON)</code> 全局开启；默认 <code>ContainerMode.OFF</code></td>
                <td><code>AetherComponent.setContainerModeOverride(OFF / ON)</code> 局部覆盖优先于全局；传 <code>null</code> 恢复跟随全局；不向普通子组件或嵌套容器继承</td>
                <td><code>GlassCard</code>、<code>AetherTabs</code> 标签栏、布局外壳 <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>、<code>AetherTable</code>、<code>AetherCodeCard</code>、<code>AetherChart</code>、<code>AetherPathListEditor</code>、<code>AetherEmptyState</code>、<code>AetherStat</code>、<code>AetherSummary</code>、<code>AetherDetailHeader</code>、<code>AetherContentPanel</code>、<code>AetherDrawer</code>；OFF 时不绘制背景 / 渐变 / 模糊 / 阴影（表格表头与斑马行填充同步透明，代码卡片 / 图表 / 路径列表编辑器 / 内容组件 / 内容面板 / 抽屉保留内容层与布局），保留布局、内边距、PANEL 圆角、染色状态与子组件</td>
                <td>按钮、徽标、开关、标签、输入框、文本域、选择器、复选框、单选、滑块、进度条、提示条等控件与 <code>AetherMenu</code> / <code>AetherDialog</code> / <code>AetherToast</code> 浮层保持自身表面；<code>AetherSkeleton</code> 与 <code>AetherSpinner</code> 为平面元素不绘制容器外壳（忽略容器开关）；不改变表面 / 透明 / 圆角解析与色卡；<code>AetherDialog</code> 是组件叠层，布局外壳不内置 sticky / fixed，<code>AetherDrawer</code> 为内联 Swing 面板而非原生 <code>JDialog</code></td>
              </tr>
              <tr>
                <td>Go <span class="muted small">v0.1.0</span></td>
                <td><code>DefaultTheme()</code> 默认 <code>ContainerOff</code>；<code>Theme.WithContainerMode(ContainerOn)</code> 全局开启，<code>Theme.WithContainerOverride(&amp;mode)</code> 返回覆盖副本</td>
                <td><code>Component.SetContainerModeOverride(&amp;mode)</code> 局部覆盖，置 <code>nil</code> 恢复跟随；<code>ResolveContainerMode(theme, override)</code> 按“局部 override &gt; 主题 &gt; 默认 OFF”解析；不向嵌套容器或普通子组件继承</td>
                <td><code>GlassCard</code>、<code>AetherTabs</code> 标签栏（tab list 外壳）、布局外壳 <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>、<code>AetherTable</code>、<code>AetherCodeCard</code>、<code>AetherChart</code>、<code>AetherEmptyState</code>、<code>AetherStat</code>、<code>AetherSummary</code>、<code>AetherDetailHeader</code>、<code>AetherContentPanel</code>、<code>AetherDrawer</code> 与 <code>AetherPathListEditor</code>；OFF 时不绘制背景、115° 洗色 / 高光、模糊与阴影，保留 <code>Rect</code> / <code>PreferredSize</code>、内部状态、布局子项、选中标签自身表面与主色下划线；表格表头 / 斑马 / 悬停 / 选中行填充同步透明，代码卡片保留标题、徽标、复制按钮、代码、行号与分隔线，图表保留标题、图例、网格/轴、数据线与摘要，内容组件保留图标圆盘 / 标题 / 描述 / 操作按钮 / 键值条目，详情头保留封面 / 眉标 / 标题 / 描述 / 元信息与操作按钮形状，内容面板保留标题 / 正文与操作按钮形状，抽屉保留标题、折行正文、关闭按钮形状与页脚操作按钮形状，路径列表编辑器保留标题 / 计数、输入与按钮、行列表及空 / 错误状态</td>
                <td>按钮、复选框、单选、滑块、进度条、徽标、开关、提示条、输入框 / 文本域等控件，以及 <code>AetherSelect</code> / <code>AetherMenu</code> 浮层菜单、<code>AetherDialog</code>、<code>AetherToast</code> 保持自身表面；代码卡片徽标与复制胶囊、内容组件图标 / 按钮 / 条目填充、详情头封面与操作按钮形状、内容面板内容、抽屉关闭按钮与页脚操作形状与路径编辑器输入 / 按钮 / 行均属内容层，容器关闭时继续绘制；<code>AetherSkeleton</code> 与 <code>AetherSpinner</code> 为平面加载元素不绘制容器外壳（仅响应局部 surface / transparency / radius 覆盖）；Container 不参与 <code>ResolveSurface</code></td>
              </tr>
              <tr>
                <td>Python <span class="muted small">v0.1.0</span></td>
                <td><code>default_theme()</code> 默认 <code>ContainerMode.OFF</code>（键 <code>off</code>）；<code>Theme.with_container_mode(ContainerMode.ON)</code> 全局开启，<code>Theme.with_container_override(mode)</code> 返回覆盖副本</td>
                <td><code>Component.set_container_mode_override(mode)</code> 局部覆盖，置 <code>None</code> 恢复跟随；<code>resolve_container_mode(theme, override)</code>（别名 <code>ResolveContainerMode</code>）按“局部 override &gt; 主题 &gt; 默认 OFF”解析；不向嵌套容器或普通子组件继承</td>
                <td><code>GlassCard</code>、<code>AetherTabs</code> 标签栏（tab list 外壳）、布局外壳 <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>、<code>AetherDrawer</code>、内容与路径组件 <code>AetherEmptyState</code> / <code>AetherStat</code> / <code>AetherSummary</code> / <code>AetherDetailHeader</code> / <code>AetherContentPanel</code> / <code>AetherPathListEditor</code> 以及数据展示组件 <code>AetherTable</code> / <code>AetherCodeCard</code> / <code>AetherChart</code> 的根容器外壳；OFF 时不绘制背景、115° 洗色 / 高光、模糊与阴影，保留 <code>Rect</code> / <code>preferred_size()</code>、内部状态与内容层（选中标签自身表面 / 主色下划线、布局外壳子项文字与布局、抽屉标题 / 正文 / 关闭按钮 / 页脚操作、内容组件图标 / 文本 / 按钮 / 条目、内容面板标题 / 折行正文 / 对齐操作按钮、表格文字与布局、代码卡片头部 / 徽章 / 复制胶囊 / 代码区、图表标题 / 图例 / 网格 / 数据线 / 摘要、路径列表编辑器输入 / 行 / 空与错误状态）；不参与 <code>resolve_surface</code>，不改变其他轴与回退</td>
                <td><code>AetherButton</code> / <code>AetherBadge</code> / <code>AetherSwitch</code> / <code>AetherLabel</code> / <code>AetherCheckbox</code> / <code>AetherRadio</code> / <code>AetherSlider</code> / <code>AetherProgress</code> / <code>AetherAlert</code> 与输入控件 <code>AetherTextField</code> / <code>AetherTextArea</code> / <code>AetherSelect</code> 保持自身表面；<code>AetherSelect</code> 下拉列表、<code>AetherDialog</code>、<code>AetherToast</code> 与 <code>AetherMenu</code> 浮层忽略容器开关（OFF/ON 输出一致，保持自身表面）；<code>AetherTabs</code> 选中标签自身表面与下划线始终绘制；<code>AetherSkeleton</code> 与 <code>AetherSpinner</code> 为平面加载元素不绘制容器外壳（仅响应局部 surface / transparency / radius 覆盖）</td>
              </tr>
              <tr>
                <td>Unity <span class="muted small">v0.1.1</span></td>
                <td><code>AetherTheme.WithContainerMode(AetherContainerMode.On)</code> 全局开启；默认 <code>AetherContainerMode.Off</code></td>
                <td><code>AetherElement.SetContainerModeOverride(Off / On)</code> 局部覆盖优先于全局；传 <code>null</code> 恢复跟随；<code>AetherOverrides</code> 亦可提供容器覆盖，显式参数优先；不向普通子元素继承</td>
                <td><code>AetherCard</code>、<code>AetherTabs</code> 标签栏、<code>AetherList</code>、<code>AetherDrawer</code>、<code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>、<code>AetherTable</code>、<code>AetherCodeCard</code>、<code>AetherChart</code>、<code>AetherEmptyState</code>、<code>AetherStat</code>、<code>AetherSummary</code>、<code>AetherDetailHeader</code>（封面始终保留）、<code>AetherContentPanel</code>、<code>AetherPathListEditor</code> 与 <code>AetherVideoPlayer</code>（根表面遵循开关）；OFF 时不绘制背景、洗色 / 高光、模糊与阴影，保留布局、内边距、圆角、色卡与内部状态，选中页签保持自身表面与主色下划线；不改变表面 / 透明 / 圆角解析</td>
                <td><code>AetherDialog</code>、<code>AetherToast</code> / <code>AetherToastRegion</code>、<code>AetherMenu</code> 浮层及按钮、徽标、提示条、开关、复选框、单选、滑块、进度条、输入框、文本域、选择器及其下拉菜单保持自身表面；<code>AetherSkeleton</code> / <code>AetherSpinner</code> 为平面加载元素、<code>AetherMotion</code> 为纯 opt-in 辅助类，均不读取容器轴；UI Toolkit 无真实背景模糊，半透明表面标记显式回退</td>
              </tr>
              <tr>
                <td>Qt <span class="muted small">v0.1.0</span></td>
                <td><code>AetherTheme.containers</code> 默认为 <code>false</code>，画廊启动时开启。</td>
                <td>通过 <code>AetherCard.container</code> 单独设置。</td>
                <td>卡片、指标卡和内容面板等容器。</td>
                <td>按钮、输入框和菜单等控件保留自身表面。</td>
              </tr>
              ${PREVIEWS.map(p => `<tr>
                <td>${esc(p.name)} <span class="muted small">开发预览</span></td>
                <td><code>${p.id === 'rust' ? 'Aether' : 'AetherTheme'}.${p.id === 'windows' ? 'Containers' : 'containers'}</code> 默认为 <code>false</code>。</td>
                <td>${p.id === 'rust' ? '<code>surface</code> 接受可选的可见性参数。' : '卡片的 <code>container</code> 参数可局部覆盖，省略时跟随主题。'}</td>
                <td><code>${p.id === 'windows' ? 'AetherControls.Card' : p.id === 'rust' ? 'Aether::card' : 'AetherCard'}</code></td>
                <td>按钮、输入框、徽标和提示条保留各自的表面。</td>
              </tr>`).join('')}
            </tbody>
          </table>
        </div>
        ${alertBox('共同语义：默认关闭；全局启用后可局部覆盖且局部优先；不向普通子组件继承；只决定容器外壳是否绘制，不改变 surface / transparency / radius 与色卡取值和回退；控件与菜单 / 对话框 / Toast 浮层保持自身表面；reducedTransparency 与高对比回退不能绕过容器 OFF。各端差异：Qt 可在卡片上覆盖全局容器开关。Web 由 CSS 属性与选择器实现，覆盖容器角色最广并含表格与脚本生成 Transport 开关；JVM 通过不可变主题与组件覆盖，容器集合纳入顶栏 / 底栏 / 侧栏布局外壳、表格、代码卡片、图表、路径列表编辑器、空状态 / 统计卡 / 摘要 / 详情头、内容面板与抽屉，骨架 / 加载指示器为平面元素不绘制容器外壳；Go 为即时绘制库，容器集合纳入 <code>GlassCard</code>、<code>AetherTabs</code> 标签栏、顶栏 / 底栏 / 侧栏布局外壳、<code>AetherTable</code>、<code>AetherCodeCard</code>、<code>AetherChart</code>、<code>AetherEmptyState</code>、<code>AetherStat</code>、<code>AetherSummary</code>、<code>AetherDetailHeader</code>、<code>AetherContentPanel</code>、<code>AetherDrawer</code> 与 <code>AetherPathListEditor</code>，骨架 / 加载指示器为平面加载元素不绘制容器外壳；Python 为纯标准库即时绘制库，容器集合纳入 <code>GlassCard</code>、<code>AetherTabs</code> 标签栏、布局外壳 <code>AetherTopbar</code> / <code>AetherBottombar</code> / <code>AetherSidebar</code>、<code>AetherDrawer</code>、<code>AetherEmptyState</code> / <code>AetherStat</code> / <code>AetherSummary</code> / <code>AetherDetailHeader</code> / <code>AetherContentPanel</code> / <code>AetherPathListEditor</code> 与 <code>AetherTable</code> / <code>AetherCodeCard</code> / <code>AetherChart</code> 根容器，<code>AetherSkeleton</code> / <code>AetherSpinner</code> 为平面加载元素不绘制容器外壳，控件与 <code>AetherSelect</code> 下拉列表 / <code>AetherDialog</code> / <code>AetherToast</code> / <code>AetherMenu</code> 浮层保持自身表面；Unity 通过不可变 <code>AetherTheme</code> 与 <code>AetherElement</code> 局部覆盖，容器集合纳入 <code>AetherCard</code>、<code>AetherTabs</code> 标签栏、<code>AetherList</code>、<code>AetherDrawer</code>、布局外壳、<code>AetherTable</code>、<code>AetherCodeCard</code>、<code>AetherChart</code>、<code>AetherEmptyState</code> / <code>AetherStat</code> / <code>AetherSummary</code> / <code>AetherDetailHeader</code>（封面始终保留） / <code>AetherContentPanel</code>、<code>AetherPathListEditor</code> 与 <code>AetherVideoPlayer</code>，OFF 时保留布局 / 内边距 / 圆角与内容层，控件与 <code>AetherDialog</code> / <code>AetherToast</code> / <code>AetherMenu</code> 浮层保持自身表面，<code>AetherSkeleton</code> / <code>AetherSpinner</code> 为平面加载元素、<code>AetherMotion</code> 为纯辅助类，均不读取容器轴。')}
        <p class="section-intro small" style="margin:.75rem 0 0">本 Studio 页面自身在 <code>&lt;html&gt;</code> 上设置 <code>data-ae-container="on"</code>，用于保持结构卡片、表格与表面模式实时预览可见；Web 共享默认仍为 <code>off</code>，与 <code>showcase/</code> 展示页一致。</p>
      </section>

      <section class="ae-card studio-section">
        <div class="section-heading"><h3>未实现平台边界</h3><span class="ae-badge ae-warning">${PLANNED_PLATFORMS.length} 个规划中平台</span></div>
        <p class="section-intro">下表只列待开发的方向。<a href="../docs/native-preview.md">五端开发预览</a>另列。macOS 和 Windows 应用可使用已发布的 Qt Quick 源码分别构建，两个系统均待实机验证。</p>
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
          <li><span>键盘与焦点</span><span>纯键盘用户必须在状态变化首帧看到焦点；焦点清楚且不会被遮挡；重要操作不依赖颜色单独表达。五端（Web / JVM / Go / Python / Unity）焦点高光为左下角 L 形渐隐线：非填充控件保持 <code>primary</code>（非法输入 <code>danger</code>）；主 / 危险填充按钮与选中 / 开启等填充控件按填充明暗自适应——深色填充配浅色 <code>onPrimary</code> / <code>onDanger</code> 高光，浅色填充配深色约 55% 半透明高光。</span></li>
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
        ${alertBox('当前阶段只读：不提供编辑、导出、对比度编辑或 token 转换。Studio 与 Web 静态运行时、JVM / Go / Python 源码包、Unity UPM 包、Qt Quick 源码包和 token-check 保持独立，不成为任何平台运行时依赖，也不替代各平台的发布与验证。')}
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
  GALLERIES.forEach(({ key }) => window.Aether.enhance($(`#${key}`)));
  $('#view-boundaries').innerHTML = renderBoundaries();
  initControls();
  applyState();

  function showGalleryPreview() {
    const gallery = GALLERIES.find(({ key }) => location.hash === `#${key}` || location.hash.startsWith(`#${key}-`));
    if (!gallery) return;
    const { key, examples } = gallery;
    const example = location.hash === `#${key}` ? examples[0]
      : examples.find(({ id }) => location.hash === `#${key}-${id}`);
    if (!example) return;
    // A direct link needs the full panel height before the browser can scroll.
    const tabs = $('.studio-tabs');
    tabs.style.setProperty('--ae-slow', '0ms');
    $('#tab-platforms').click();
    $(`#${key}-tab-${example.id}`).click();
    tabs.style.removeProperty('--ae-slow');
    requestAnimationFrame(() => $(`#${key}`).scrollIntoView({ block: 'start' }));
  }
  window.addEventListener('load', showGalleryPreview);
  window.addEventListener('hashchange', showGalleryPreview);
}());
