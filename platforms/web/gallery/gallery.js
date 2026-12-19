(() => {
  'use strict';
  const root = document.documentElement;
  const $ = selector => document.querySelector(selector);
  const query = $('#query');
  const filters = [...document.querySelectorAll('.filters button')];
  const titles = {
    components: ['组件总览', '探索原生 Web 组件，实时预览交互并复制代码。'],
    foundations: ['设计基础', '在明暗主题间，观察色彩、几何和材质的变化。'],
    examples: ['产品示例', '通过 Aether Flow，体验组件在专注工具中的组合。']
  };

  function sample(name, english, category, html, aliases = '') {
    const card = document.createElement('article');
    card.className = 'ae-card ae-solid tile';
    card.dataset.category = category;
    card.dataset.keywords = `${name} ${english} ${category} ${aliases}`.toLowerCase();
    card.innerHTML = `
      <div class="between">
        <h2>${name}<small lang="en">${english}</small></h2>
        <button class="tool" data-ae-open="snippet" aria-label="查看${name}代码" title="查看代码">
          <svg class="icon" aria-hidden="true"><use href="#code"/></svg>
        </button>
      </div>
      <div class="preview">${html}</div>`;
    card.querySelector('button').addEventListener('click', () => {
      $('#snippet-title').textContent = `${name} · ${english}`;
      $('#source').value = html;
      $('#copy-result').textContent = '';
    });
    $('#results').append(card);
  }

  sample('按钮', 'Button', '基础', `<button class="ae-btn ae-btn-primary" type="button" onclick="Aether.toast('已点击新建')">
  <svg aria-hidden="true" width="17" height="17" viewBox="0 0 16 16">
    <path d="M8 2v12M2 8h12" stroke="currentColor" stroke-width="1.7" stroke-linecap="round"/>
  </svg>新建
</button>
<button class="ae-btn" type="button" onclick="Aether.toast('已取消')">取消</button>
<button class="ae-btn ae-btn-icon ae-btn-soft" type="button" aria-label="收藏" aria-pressed="false"
  onclick="this.setAttribute('aria-pressed', this.getAttribute('aria-pressed') !== 'true'); this.firstElementChild.setAttribute('fill', this.getAttribute('aria-pressed') === 'true' ? 'currentColor' : 'none')">
  <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" aria-hidden="true">
    <path d="M12 21S2 15 2 8.5C2 3 8.5 1 12 6c3.5-5 10-3 10 2.5C22 15 12 21 12 21Z"/>
  </svg>
</button>`, 'icon 图标');
  sample('输入框', 'Input', '表单', `<label style="position:relative;display:block;width:100%">
  <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" aria-hidden="true"
    style="position:absolute;left:14px;top:50%;transform:translateY(-50%);color:var(--ae-muted)">
    <circle cx="10" cy="10" r="7"/><path d="m15 15 6 6"/>
  </svg>
  <input class="ae-input" type="search" style="padding-left:42px" aria-label="搜索内容" placeholder="搜索内容…">
</label>`, 'search 搜索');
  sample('开关', 'Switch', '表单', `<div style="display:grid;gap:18px;width:100%">
  <label style="display:flex;justify-content:space-between;align-items:center">消息通知
    <input class="ae-switch" type="checkbox" checked>
  </label>
  <label style="display:flex;justify-content:space-between;align-items:center">勿扰模式
    <input class="ae-switch" type="checkbox">
  </label>
</div>`, 'toggle');
  sample('徽标', 'Badge', '数据展示', `<span class="ae-badge">默认</span>
<span class="ae-badge ae-success">已完成</span>
<span class="ae-badge ae-warning">待处理</span>
<span class="ae-badge ae-danger">失败</span>`, '状态 徽章 tag 标签');
  sample('选项卡', 'Tabs', '导航', `<div class="ae-tabs">
  <div role="tablist" aria-label="统计周期">
    <button class="ae-tab" id="day" role="tab" aria-selected="true" aria-controls="today">今日</button>
    <button class="ae-tab" id="week" role="tab" aria-selected="false" aria-controls="weekly">本周</button>
    <button class="ae-tab" id="month" role="tab" aria-selected="false" aria-controls="monthly">本月</button>
  </div>
  <div id="today" role="tabpanel" aria-labelledby="day">已专注 2 小时 20 分钟</div>
  <div id="weekly" role="tabpanel" aria-labelledby="week" hidden>已专注 12 小时 40 分钟</div>
  <div id="monthly" role="tabpanel" aria-labelledby="month" hidden>已专注 48 小时 20 分钟</div>
</div>`, '标签页');
  sample('滑块', 'Range', '表单', `<label style="width:100%">
  音量 <output style="float:right;color:var(--ae-primary)">64%</output>
  <input class="ae-range" type="range" min="0" max="100" value="64" aria-label="音量"
    style="display:block;margin-top:10px" oninput="this.previousElementSibling.value = this.value + '%'">
</label>`, 'slider 滑动条');
  sample('复选框', 'Checkbox', '表单', `<label><input class="ae-check" type="checkbox" checked> 阅读</label>
<label><input class="ae-check" type="checkbox"> 写作</label>
<label><input class="ae-check" type="checkbox"> 运动</label>`, '多选');
  sample('单选框', 'Radio', '表单', `<label><input class="ae-radio" name="size" type="radio"> 小</label>
<label><input class="ae-radio" name="size" type="radio" checked> 中</label>
<label><input class="ae-radio" name="size" type="radio"> 大</label>`);
  sample('选择器', 'Select', '表单', `<select class="ae-select" aria-label="专注时长">
  <option>25 分钟 · 番茄钟</option>
  <option>50 分钟 · 深度专注</option>
  <option>90 分钟 · 心流</option>
</select>`, '选择框 下拉框');
  sample('文本域', 'Textarea', '表单', `<textarea class="ae-textarea" rows="2" aria-label="笔记" placeholder="写下灵感…"></textarea>`, '多行输入框');
  sample('进度条', 'Progress', '数据展示', `<div style="width:100%">
  已用空间 <strong style="float:right">72%</strong>
  <progress class="ae-progress" style="margin-top:16px" aria-label="已用空间" value="72" max="100">72%</progress>
</div>`);
  sample('提示条', 'Alert', '反馈', `<div class="ae-alert ae-success" role="status">
  <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="var(--ae-success)" stroke-width="2" aria-hidden="true">
    <circle cx="12" cy="12" r="10"/><path d="m7 12 3 3 7-7"/>
  </svg>所有更改已保存
</div>`, '警告');
  sample('对话框', 'Dialog', '反馈', `<button class="ae-btn ae-btn-primary" data-ae-open="demo-dialog">打开对话框</button>
<dialog class="ae-dialog" id="demo-dialog" aria-labelledby="demo-title">
  <h2 id="demo-title">专注结束</h2>
  <p>花几分钟离开屏幕，休息一下眼睛。</p>
  <button class="ae-btn ae-btn-primary" data-ae-close>知道了</button>
</dialog>`, '弹窗 modal');
  sample('下拉菜单', 'Dropdown', '导航', `<details class="ae-dropdown">
  <summary class="ae-btn">更多操作
    <svg width="16" height="16" viewBox="0 0 16 16" aria-hidden="true">
      <path d="m3 6 5 5 5-5" fill="none" stroke="currentColor" stroke-width="1.6"/>
    </svg>
  </summary>
  <div class="ae-menu">
    <button onclick="Aether.toast('已选择编辑');this.closest('details').open=false">编辑</button>
    <button onclick="Aether.toast('已选择归档');this.closest('details').open=false">归档</button>
  </div>
</details>`, 'menu');
  sample('轻提示', 'Toast', '反馈', `<button class="ae-btn ae-btn-soft" onclick="Aether.toast('这是一条来自 Aether UI 的消息')">显示消息</button>`, '通知');
  sample('表格', 'Table', '数据展示', `<table class="ae-table" aria-label="任务分配">
  <thead><tr><th>任务</th><th>时长</th></tr></thead>
  <tbody><tr><td>阅读</td><td>25 分钟</td></tr></tbody>
</table>`);
  sample('卡片', 'Card', '基础', `<article class="ae-card ae-soft" style="width:100%">
  <strong>专注清单</strong>
  <div style="color:var(--ae-muted)">今日共 4 项任务</div>
</article>`, '容器 soft solid');
  sample('玻璃面板', 'Glass', '基础', `<div style="width:100%;background:linear-gradient(125deg,#99d3ff,#a496fd,#ffd5df);border-radius:20px;padding:14px">
  <div class="ae-card ae-glass">Aether Mist</div>
</div>`, '材质 面板 glass card');

  const cards = [...$('#results').children];
  function filter(selected = $('.filters [aria-pressed="true"]')) {
    filters.forEach(button => button.setAttribute('aria-pressed', button === selected));
    const term = query.value.trim().toLowerCase();
    let count = 0;
    for (const card of cards) {
      const group = selected === filters[0] || selected.textContent === card.dataset.category;
      card.hidden = !group || !card.dataset.keywords.includes(term);
      if (!card.hidden) count++;
    }
    $('#count').textContent = `${count} 个组件`;
    $('#empty').hidden = count !== 0;
  }
  filters.forEach(button => button.addEventListener('click', () => filter(button)));
  $('#empty button').addEventListener('click', () => {
    query.value = '';
    filter(filters[0]);
    query.focus();
  });
  function navigate() {
    const hash = location.hash.slice(1);
    const page = Object.hasOwn(titles, hash) ? hash : 'components';
    document.querySelectorAll('nav a').forEach(link => {
      if (link.hash === '#' + page) link.setAttribute('aria-current', 'page');
      else link.removeAttribute('aria-current');
    });
    for (const id of Object.keys(titles)) $('#' + id).hidden = id !== page;
    $('h1').textContent = titles[page][0];
    $('#subtitle').textContent = titles[page][1];
    document.title = titles[page][0] + ' · Aether UI';
    window.scrollTo(0, 0);
  }
  window.addEventListener('hashchange', navigate);
  document.querySelectorAll('nav a').forEach(link => link.addEventListener('click', event => {
    if (event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
    event.preventDefault();
    if (link.hash !== location.hash) history.pushState(null, '', link.hash);
    query.value = '';
    filter(filters[0]);
    navigate();
  }));
  query.addEventListener('input', () => {
    if ($('#components').hidden) {
      history.pushState(null, '', '#components');
      navigate();
    }
    filter(filters[0]);
    window.scrollTo(0, 0);
  });
  document.addEventListener('keydown', event => {
    if (event.defaultPrevented || $('dialog[open]') || event.isComposing) return;
    if (event.key === '/' && (event.target.matches('input,textarea,select') || event.target.isContentEditable)) return;
    if (event.key === '/' || ((event.metaKey || event.ctrlKey) && event.key.toLowerCase() === 'k')) {
      event.preventDefault();
      query.focus();
      query.select();
    }
  });

  function palette() {
    const colors = {primary: '主色', soft: '浅底', surface: '表面', bg: '背景', text: '正文', muted: '次要文字'};
    const tokens = getComputedStyle(root);
    $('#palette').replaceChildren();
    for (const [key, name] of Object.entries(colors)) {
      const token = '--ae-' + key;
      const swatch = document.createElement('div');
      swatch.className = 'ae-card swatch';
      swatch.innerHTML = `<i style="background:var(${token})"></i><div>${name} · ${tokens.getPropertyValue(token).trim()}<br><code>${token}</code></div>`;
      $('#palette').append(swatch);
    }
  }
  $('#theme').addEventListener('click', () => {
    const dark = root.dataset.aeTheme !== 'dark';
    root.dataset.aeTheme = dark ? 'dark' : 'light';
    $('#theme use').setAttribute('href', dark ? '#sun' : '#moon');
    $('#theme').title = dark ? '切换至浅色模式' : '切换至深色模式';
    $('#theme').setAttribute('aria-label', $('#theme').title);
    palette();
  });
  $('#density').addEventListener('change', event => root.dataset.aeDensity = event.target.value);
  $('#opaque').addEventListener('change', event => {
    if (event.target.checked) root.dataset.aeTransparency = 'reduced';
    else delete root.dataset.aeTransparency;
  });
  $('#copy').addEventListener('click', async () => {
    const source = $('#source');
    let copied = false;
    try {
      await navigator.clipboard.writeText(source.value);
      copied = true;
    } catch {
      source.focus();
      source.select();
      try { copied = document.execCommand('copy'); } catch { /* 保留选区，方便手动复制。 */ }
    }
    $('#copy-result').textContent = copied ? '代码已复制' : '已选中代码，请手动复制';
  });
  filter();
  navigate();
  palette();
})();
