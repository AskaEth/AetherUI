(() => {
  'use strict';
  const root = document.documentElement;
  const pageParams = new URLSearchParams(location.search);
  if (['light', 'dark'].includes(pageParams.get('theme'))) root.dataset.aeTheme = pageParams.get('theme');
  if (['default', 'ice', 'blush', 'twilight', 'midnight'].includes(pageParams.get('palette'))) root.dataset.aePalette = pageParams.get('palette');
  const $ = selector => document.querySelector(selector);
  const query = $('#query');
  const samples = [];
  const titles = {
    components: ['组件总览', '预览柔彩磨砂组件，复制示例代码。'],
    spatial: ['空间 2D', '同一套原生控件，两种视角。对照平面与透视。'],
    foundations: ['设计基础', '在明暗主题间，观察色彩、几何和材质的变化。'],
    examples: ['产品示例', '体验服务监控、专注工具等场景中的组件组合。']
  };

  const snippetCode = $('#snippet-code');
  const wrapControls = [...document.querySelectorAll('[data-code-wrap]')];
  let snippetCard;
  let snippetWrap = true;
  function setSnippetWrap(wrap) {
    snippetWrap = wrap;
    wrapControls.forEach(control => control.setAttribute('aria-pressed', String(control.dataset.codeWrap === String(wrap))));
    if (!snippetCard) return;
    const pre = snippetCode.querySelector('.ae-data-scroll');
    const scrollTop = pre?.scrollTop || 0;
    const scrollLeft = pre?.scrollLeft || 0;
    snippetCard.update({wrap});
    const updatedPre = snippetCode.querySelector('.ae-data-scroll');
    updatedPre.scrollTop = scrollTop;
    updatedPre.scrollLeft = scrollLeft;
  }
  wrapControls.forEach(control => control.addEventListener('click', () => setSnippetWrap(control.dataset.codeWrap === 'true')));

  function snippet(button, title, source) {
    button.addEventListener('click', () => {
      $('#snippet-title').textContent = title;
      const radius = root.dataset.aeRadius || 'default';
      const surface = root.dataset.aeSurface || 'frosted';
      const container = root.dataset.aeContainer === 'on' ? 'on' : 'off';
      const options = {
        title: /^zh\b/i.test(root.lang) ? '示例代码' : 'Code sample',
        language: 'html',
        meta: '',
        lineNumbers: true,
        wrap: snippetWrap,
        code: `<!-- 全局：data-ae-surface="${surface}"、data-ae-radius="${radius}"、data-ae-container="${container}"；局部显式设置优先。 -->\n${source()}`
      };
      if (snippetCard) snippetCard.update(options);
      else snippetCard = Aether.codeCard(snippetCode, options);
    });
  }

  // Appearance belongs to the whole gallery, independently of the active category.
  const preferenceKey = 'aether.gallery.appearance';
  const corners = document.querySelectorAll('.corners input');
  const containerToggle = $('#container-toggle');
  const showCollapse = $('#show-collapse');
  const collapse = $('#catalog-sidebar .ae-sidebar-collapse');
  const appearance = {radius: 'default', container: 'off', collapse: 'on'};

  function readAppearance(params) {
    if (['default', 'subtle', 'none'].includes(params.get('radius'))) appearance.radius = params.get('radius');
    for (const key of ['container', 'collapse']) {
      if (['on', 'off'].includes(params.get(key))) appearance[key] = params.get(key);
    }
  }
  function applyAppearance() {
    if (root.dataset.aeRadius !== appearance.radius) root.dataset.aeRadius = appearance.radius;
    if (root.dataset.aeContainer !== appearance.container) root.dataset.aeContainer = appearance.container;
    for (const radio of corners) radio.checked = radio.value === appearance.radius;
    containerToggle.checked = appearance.container === 'on';
    showCollapse.checked = appearance.collapse === 'on';
    if (collapse) collapse.hidden = !showCollapse.checked;
  }
  function saveAppearance() {
    applyAppearance();
    const snapshot = new URLSearchParams(appearance).toString();
    try { sessionStorage.setItem(preferenceKey, snapshot); } catch { /* Storage may be blocked on file: pages. */ }
    if (history.state?.galleryAppearance !== snapshot) {
      history.replaceState({...history.state, galleryAppearance: snapshot}, '');
    }
  }
  // URL parameters seed a new visit. Reloads keep edits made after opening that URL.
  const previous = history.state?.galleryAppearance;
  let stored;
  try { stored = sessionStorage.getItem(preferenceKey); } catch { /* Use history instead. */ }
  readAppearance(new URLSearchParams(stored || previous || ''));
  if (!previous) readAppearance(pageParams);
  saveAppearance();
  window.addEventListener('pageshow', applyAppearance);
  $('.corners').addEventListener('change', event => {
    appearance.radius = event.target.value;
    saveAppearance();
    pulseLink();
  });
  containerToggle.addEventListener('change', () => {
    appearance.container = containerToggle.checked ? 'on' : 'off';
    saveAppearance();
  });
  showCollapse.addEventListener('change', () => {
    appearance.collapse = showCollapse.checked ? 'on' : 'off';
    saveAppearance();
  });

  function orientationToggle(label) {
    return `<div class="orientation-switch" role="group" aria-label="${label}">
      <button class="ae-btn ae-btn-sm ae-btn-primary" type="button" data-orientation-value="horizontal" aria-pressed="true">横向</button>
      <button class="ae-btn ae-btn-sm" type="button" data-orientation-value="vertical" aria-pressed="false">竖向</button>
    </div>`;
  }

  function orientationDemo(label, content) {
    return `<div class="orientation-demo" data-orientation-demo>${orientationToggle(label)}${content}</div>`;
  }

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

  function sample(name, english, category, html, aliases = '', preview = html, mount) {
    const keywords = `${name} ${english} ${category} ${aliases}`.toLowerCase();
    samples.push({name, english, category, html, keywords, preview, mount});
  }

  function createCard({name, english, category, html, preview}) {
    const card = document.createElement('article');
    card.className = 'ae-card ae-glass tile';
    card.dataset.aeContainer = 'on';
    card.dataset.category = category;
    card.innerHTML = `
      <div class="between">
        <h2>${name}<small lang="en">${english}</small></h2>
        <button class="tool ae-btn ae-btn-icon ae-tint-mist" data-ae-open="snippet" aria-label="查看${name}代码" title="查看代码">
          <svg class="icon" aria-hidden="true"><use href="#code"/></svg>
        </button>
      </div>
      <div class="preview">${preview}</div>`;
    snippet(card.querySelector('button'), `${name} · ${english}`, () => html);
    return card;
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
  sample('文字提示', 'Tooltip', '浮层', `<button class="ae-btn" type="button" data-ae-tooltip="保留原件，创建一份可编辑的副本">另存副本</button>
<button class="ae-btn ae-btn-icon" type="button" aria-label="帮助" data-ae-tooltip="按 Esc 关闭提示">?</button>`, '提示气泡 悬停 键盘 弹出 hover hint');
  sample('气泡卡片', 'Popover', '浮层', `<button class="ae-btn ae-btn-soft" type="button" data-ae-popover="share-info">共享设置</button>
<div class="ae-popover" id="share-info" aria-label="共享设置" hidden>
  <strong>访问权限</strong>
  <p>仅持有链接的成员可以查看。</p>
  <label class="ae-field-row">允许评论 <input type="checkbox" class="ae-switch" checked></label>
  <button class="ae-btn ae-btn-sm ae-btn-primary" type="button" data-ae-dismiss>完成</button>
</div>`, '浮窗 弹出 气泡 锚点 面板');
  sample('组合框', 'ComboBox', '选择控件', `<select class="ae-select ae-combobox" aria-label="城市" name="city" data-ae-placeholder="搜索城市…">
  <option value="hz">杭州</option>
  <option value="nj">南京</option>
  <option value="sh">上海</option>
  <option value="bj">北京</option>
  <option value="sz" disabled>苏州</option>
  <option value="cd">成都</option>
</select>`, '表单 搜索 下拉 单选 自动完成 autocomplete filter');
  sample('多选框', 'MultiSelect', '选择控件', `<select class="ae-select ae-multiselect" multiple name="tags" aria-label="标签" data-ae-placeholder="添加标签…">
  <option selected>设计</option><option selected>开发</option>
  <option>测试</option><option>文档</option><option>动效</option>
</select>`, '表单 搜索 下拉 标签 chips 多选选择器');
  sample('数字输入框', 'InputNumber', '表单输入', `<input class="ae-input ae-input-number" type="number" aria-label="缩放倍数"
  name="scale" min="0.5" max="3" step="0.25" value="1">`, '步进器 计数器 数值 加减 stepper spinbutton');
  sample('日期选择器', 'DatePicker', '选择控件', `<input class="ae-input ae-date-picker" type="date" aria-label="开始日期"
  name="start" min="2024-01-01" max="2030-12-31" value="2026-12-24">`, '表单 日历 年月日 calendar');
  sample('时间选择器', 'TimePicker', '选择控件', `<input class="ae-input ae-time-picker" type="time" aria-label="提醒时间"
  name="reminder" min="08:00" max="21:00" value="09:30">`, '表单 时间 时分 闹钟 clock');
  sample('分页', 'Pagination', '导航', `<nav class="ae-pagination" aria-label="任务分页" data-ae-pages="20" data-ae-page="4"
  onchange="this.nextElementSibling.textContent = '第 ' + this.dataset.aePage + ' 页'"></nav>
<output style="width:100%; text-align:center">第 4 页</output>`, '页码 翻页 上一页 下一页 pager');

  sample('输入框', 'Input', '表单输入', `<label style="position:relative;display:block;width:100%">
  <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" aria-hidden="true"
    style="position:absolute;z-index:1;pointer-events:none;left:14px;top:50%;transform:translateY(-50%);color:var(--ae-muted)">
    <circle cx="10" cy="10" r="7"/><path d="m15 15 6 6"/>
  </svg>
  <input class="ae-input" type="search" style="padding-left:42px" aria-label="搜索内容" placeholder="搜索内容…">
</label>`, 'search 搜索 SearchField 搜索框 搜索字段 搜索输入框');
  sample('开关', 'Switch', '选择控件', `<div style="display:grid;gap:18px;width:100%">
  <label style="display:flex;justify-content:space-between;align-items:center">消息通知
    <input class="ae-switch" type="checkbox" checked>
  </label>
  <label style="display:flex;justify-content:space-between;align-items:center">勿扰模式
    <input class="ae-switch" type="checkbox">
  </label>
</div>`, 'toggle');
  sample('右下角消息', 'Toast', '反馈', `<button class="ae-btn ae-btn-soft" onclick="Aether.toast('修改已保存，可以继续编辑。')">弹出消息</button>`, '通知 弹出 弹层 弹窗 页面角落 轻提示 提示 消息');
  sample('居中弹窗', 'Dialog', '反馈', `<button class="ae-btn ae-btn-primary" data-ae-open="demo-dialog">打开对话框</button>
<dialog class="ae-dialog" id="demo-dialog" aria-labelledby="demo-title">
  <h2 id="demo-title">专注结束</h2>
  <p>花几分钟离开屏幕，休息一下眼睛。</p>
  <button class="ae-btn ae-btn-primary" data-ae-close>知道了</button>
</dialog>`, '弹出 弹层 弹窗 对话框 窗口 屏幕中间 叠加 模态框 modal');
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
</details>`, '弹出 弹层 弹窗 锚点 菜单 menu');
  sample('徽标', 'Badge', '基础', `<span class="ae-badge">默认</span>
<span class="ae-badge ae-success">已完成</span>
<span class="ae-badge ae-warning">待处理</span>
<span class="ae-badge ae-danger">失败</span>`, '状态 徽章 状态徽章 StatusBadge tag 标签');
  sample('选项卡', 'Tabs', '导航', `<!-- 排列方向：data-ae-orientation="horizontal"（默认）或 "vertical"；竖向时 aether.js 同步 aria-orientation 与上下键 -->
<div class="ae-tabs" data-ae-orientation="horizontal">
  <div role="tablist" aria-label="统计周期">
    <button class="ae-tab" id="day" role="tab" aria-selected="true" aria-controls="today">今日</button>
    <button class="ae-tab" id="week" role="tab" aria-selected="false" aria-controls="weekly">本周</button>
    <button class="ae-tab" id="month" role="tab" aria-selected="false" aria-controls="monthly">本月</button>
  </div>
  <div id="today" role="tabpanel" aria-labelledby="day">已专注 2 小时 20 分钟</div>
  <div id="weekly" role="tabpanel" aria-labelledby="week" hidden>已专注 12 小时 40 分钟</div>
  <div id="monthly" role="tabpanel" aria-labelledby="month" hidden>已专注 48 小时 20 分钟</div>
</div>`, '标签页 竖向 vertical 横向 horizontal orientation 排列方向', orientationDemo('选项卡排列方向', `<div class="ae-tabs" data-orientation-target data-ae-orientation="horizontal">
  <div role="tablist" aria-label="统计周期">
    <button class="ae-tab" id="day" role="tab" aria-selected="true" aria-controls="today">今日</button>
    <button class="ae-tab" id="week" role="tab" aria-selected="false" aria-controls="weekly">本周</button>
    <button class="ae-tab" id="month" role="tab" aria-selected="false" aria-controls="monthly">本月</button>
  </div>
  <div id="today" role="tabpanel" aria-labelledby="day">已专注 2 小时 20 分钟</div>
  <div id="weekly" role="tabpanel" aria-labelledby="week" hidden>已专注 12 小时 40 分钟</div>
  <div id="monthly" role="tabpanel" aria-labelledby="month" hidden>已专注 48 小时 20 分钟</div>
</div>`));
  sample('滑块', 'Range', '表单输入', `<label style="width:100%">
  音量 <output style="float:right;color:var(--ae-primary)">64%</output>
  <input class="ae-range" type="range" min="0" max="100" value="64" aria-label="音量"
    style="display:block;margin-top:10px" oninput="this.previousElementSibling.value = this.value + '%'">
</label>`, 'slider 滑动条 进度 拖动');
  const checkboxGroup = `<div class="ae-field-group" data-orientation-target data-ae-orientation="horizontal">
    <label><input class="ae-check" type="checkbox" checked> 阅读</label>
    <label><input class="ae-check" type="checkbox"> 写作</label>
    <label><input class="ae-check" type="checkbox"> 运动</label>
  </div>`;
  sample('复选框', 'Checkbox', '选择控件', `<!-- 默认横向；竖向改为 data-ae-orientation="vertical"（逐项堆叠、左对齐） -->
<div class="ae-field-group" data-ae-orientation="horizontal">
  <label><input class="ae-check" type="checkbox" checked> 阅读</label>
  <label><input class="ae-check" type="checkbox"> 写作</label>
  <label><input class="ae-check" type="checkbox"> 运动</label>
</div>`, '多选 复选框组 CheckboxGroup 竖向 vertical 横向 horizontal orientation 排列方向', orientationDemo('复选框组排列方向', checkboxGroup));
  const radioGroup = `<fieldset class="ae-fieldset" data-orientation-target data-ae-orientation="horizontal">
    <legend>尺寸</legend>
    <div class="ae-field-group">
      <label><input class="ae-radio" name="size" type="radio"> 小</label>
      <label><input class="ae-radio" name="size" type="radio" checked> 中</label>
      <label><input class="ae-radio" name="size" type="radio"> 大</label>
    </div>
  </fieldset>`;
  sample('单选框', 'Radio', '选择控件', `<!-- 竖向：在 fieldset 或 .ae-field-group 上设置 data-ae-orientation="vertical" -->
<fieldset class="ae-fieldset" data-ae-orientation="horizontal">
  <legend>尺寸</legend>
  <div class="ae-field-group">
    <label><input class="ae-radio" name="size" type="radio"> 小</label>
    <label><input class="ae-radio" name="size" type="radio" checked> 中</label>
    <label><input class="ae-radio" name="size" type="radio"> 大</label>
  </div>
</fieldset>`, '单选框组 RadioGroup 竖向 vertical 横向 horizontal orientation 排列方向', orientationDemo('单选框组排列方向', radioGroup));
  const switchGroup = `<div class="ae-field-group" data-orientation-target data-ae-orientation="horizontal">
    <label><input class="ae-switch" type="checkbox" role="switch" checked> 消息通知</label>
    <label><input class="ae-switch" type="checkbox" role="switch"> 自动保存</label>
    <label><input class="ae-switch" type="checkbox" role="switch"> 勿扰模式</label>
  </div>`;
  sample('开关组', 'SwitchGroup', '选择控件', `<!-- 选择控件组同样支持 data-ae-orientation="vertical" -->
<div class="ae-field-group" data-ae-orientation="horizontal">
  <label><input class="ae-switch" type="checkbox" role="switch" checked> 消息通知</label>
  <label><input class="ae-switch" type="checkbox" role="switch"> 自动保存</label>
  <label><input class="ae-switch" type="checkbox" role="switch"> 勿扰模式</label>
</div>`, '开关组 SwitchGroup 开关 竖向 vertical 横向 horizontal orientation 排列方向', orientationDemo('开关组排列方向', switchGroup));
  sample('选择器', 'Select', '选择控件', `<select class="ae-select" aria-label="专注时长">
  <option>25 分钟 · 番茄钟</option>
  <option>50 分钟 · 深度专注</option>
  <option>90 分钟 · 心流</option>
</select>`, '选择框 下拉框');
  sample('文本域', 'Textarea', '表单输入', `<textarea class="ae-textarea" rows="2" aria-label="笔记" placeholder="写下灵感…"></textarea>`, '多行输入框');
  const motionDemoPreview = `<div class="motion-demo" data-motion-demo>
  <ul class="ae-list ae-tint-mist motion-demo-list" aria-label="动态列表" aria-live="polite">
    <li class="ae-list-item motion-demo-item">设计令牌</li>
    <li class="ae-list-item motion-demo-item">组件样式</li>
  </ul>
  <div class="motion-demo-actions">
    <button class="ae-btn ae-btn-primary ae-btn-sm" type="button" data-motion-add>添加条目</button>
    <button class="ae-btn ae-btn-sm" type="button" data-motion-remove>删除末项</button>
    <button class="ae-btn ae-btn-soft ae-btn-sm" type="button" data-motion-clear>清空</button>
  </div>
</div>`;
  const motionDemoSource = `${motionDemoPreview}
<script>
document.addEventListener('DOMContentLoaded', () => {
  const root = document.querySelector('[data-motion-demo]');
  const list = root.querySelector('.motion-demo-list');
  let seq = list.children.length;
  root.querySelector('[data-motion-add]').addEventListener('click', () => {
    const item = document.createElement('li');
    item.className = 'ae-list-item motion-demo-item';
    item.textContent = '新条目 ' + (++seq);
    list.append(item);
    Aether.motion.enter(item, 'rise');
  });
  root.querySelector('[data-motion-remove]').addEventListener('click', () => {
    const last = list.lastElementChild;
    if (last) Aether.motion.remove(last, 'fade');
  });
  root.querySelector('[data-motion-clear]').addEventListener('click', () => {
    [...list.children].forEach(item => Aether.motion.remove(item, 'collapse'));
  });
});
</script>`;
  sample('动态动效', 'Motion', '基础', motionDemoSource, 'motion 动效 动画 动态 创建 删除 进入 退出 enter exit remove collapse', motionDemoPreview, card => {
    const root = card.querySelector('[data-motion-demo]');
    const list = root.querySelector('.motion-demo-list');
    let seq = list.children.length;
    root.querySelector('[data-motion-add]').addEventListener('click', () => {
      const item = document.createElement('li');
      item.className = 'ae-list-item motion-demo-item';
      item.textContent = '新条目 ' + (++seq);
      list.append(item);
      Aether.motion.enter(item, 'rise');
    });
    root.querySelector('[data-motion-remove]').addEventListener('click', () => {
      const last = list.lastElementChild;
      if (last) Aether.motion.remove(last, 'fade');
    });
    root.querySelector('[data-motion-clear]').addEventListener('click', () => {
      [...list.children].forEach(item => Aether.motion.remove(item, 'collapse'));
    });
  });
  function dataDemo(name, english, aliases, options, summary) {
    const method = options.type ? 'chart' : 'codeCard';
    const id = `pulse-demo-${options.type || 'code'}`;
    const preview = `<div id="${id}" class="pulse-demo" lang="zh-CN">${summary}</div>`;
    const config = Object.entries(options).map(([key, value]) =>
      `    ${key}: ${JSON.stringify(value).replaceAll('<', '\\u003c')}`).join(',\n');
    const source = `${preview}\n<script>\ndocument.addEventListener('DOMContentLoaded', () => {\n  Aether.${method}(document.getElementById('${id}'), {\n${config}\n  });\n});\n</script>`;
    sample(name, english, '图表与代码', source, aliases, preview,
      card => Aether[method](card.querySelector('#' + id), options));
  }
  const labels = ['10:30', '10:35', '10:40', '10:45', '10:50', '10:55', '11:00'];
  dataDemo('折线图', 'Line Chart', '监控 图表 时序 趋势 多序列 曲线 linechart', {
    type: 'line', title: '接口响应时间', unit: 'ms', labels,
    series: [
      {name: '搜索', values: [130, 128, 156, 148, 129, 117, 122]},
      {name: '同步', values: [83, 101, 134, 166, 145, 110, 93]}
    ]
  }, '11:00 · 搜索 122 ms，同步 93 ms');
  dataDemo('面积图', 'Area Chart', '监控 图表 时序 趋势 areachart', {
    type: 'area', title: '网关吞吐量', unit: '次/秒', labels,
    series: [{name: '请求', values: [380, 323, 427, 495, 441, 384, 351]}]
  }, '10:45 吞吐量达到峰值 495 次/秒');
  dataDemo('柱状图', 'Bar Chart', '监控 图表 柱图 条形图 barchart', {
    type: 'bar', title: '网关错误', unit: '次', labels,
    series: [{name: '5xx', values: [6, 4, 8, 13, 11, 7, 5]}]
  }, '10:45 网关错误最多，计 13 次');
  dataDemo('迷你趋势图', 'Sparkline', '监控 图表 迷你图 微型 折线 迷你趋势', {
    type: 'sparkline', title: '登录响应时间', unit: 'ms', labels,
    series: [{name: '登录', values: [76, 60, 73, 92, 88, 78, 72]}]
  }, '登录响应时间 · 11:00 为 72 ms');
  dataDemo('代码卡片', 'Code Card', '代码块 codecard snippet 高亮 行号 复制 javascript', {
    language: 'js', title: 'pulse.js', lineNumbers: true, wrap: true,
    code: `const delays = [122, 93, 72];\nconst peak = Math.max(...delays);\nif (peak < 150) {\n  console.log('响应正常');\n}`
  }, 'pulse.js · 检查请求是否在 150 ms 内响应');
  const desktopIcon = path => `<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="${path}"/></svg>`;
  const folderIcon = desktopIcon('M3 5h7l2 3h9v11H3Z');
  const pageIcon = desktopIcon('M5 3h9l5 5v13H5Z M14 3v6h5M9 13h6M9 17h4');

  sample('树形视图', 'TreeView', '桌面控件', `<ul class="ae-tree" aria-label="项目文件">
  <li aria-expanded="true" data-value="src"><span>${folderIcon}设计资源</span>
    <ul>
      <li data-value="palette" aria-selected="true"><span>${pageIcon}柔彩色卡</span></li>
      <li data-value="icons"><span>${pageIcon}图标集</span></li>
    </ul>
  </li>
  <li data-value="archive"><span>${folderIcon}归档</span>
    <ul><li data-value="draft"><span>${pageIcon}初版草图</span></li></ul>
  </li>
</ul>`, '目录 文件树 树列表 tree view 展开 折叠');
  sample('可拖动分栏', 'SplitView', '桌面控件', `<div class="ae-split" data-ae-position="40" data-ae-min="20" data-ae-max="80" style="width:100%;height:164px">
  <div class="ae-card ae-tint-mist" data-ae-container="on" style="padding:14px">
    <strong>文件</strong>
    <p>色卡</p><p>图标</p>
  </div>
  <div class="ae-splitter" aria-label="文件栏宽度"></div>
  <div class="ae-card ae-tint-iris" data-ae-container="on" style="padding:14px">
    <strong>预览</strong>
    <p>拖动中间的分隔条调整宽度，双击还原。</p>
  </div>
</div>`, '面板 分割线 分割器 splitter resize split pane');
  sample('菜单栏', 'MenuBar', '桌面控件', `<div class="ae-menubar" aria-label="文档菜单">
  <button type="button" class="ae-btn ae-btn-ghost" aria-controls="file-menu">文件</button>
  <div class="ae-menu" id="file-menu" hidden>
    <button type="button" onclick="Aether.toast('已新建文档')">新建文档</button>
    <button type="button" onclick="Aether.toast('已保存草稿')">保存草稿</button>
    <button type="button" disabled>打印</button>
  </div>
  <button type="button" class="ae-btn ae-btn-ghost" aria-controls="edit-menu">编辑</button>
  <div class="ae-menu" id="edit-menu" hidden>
    <button type="button" onclick="Aether.toast('已撤销')">撤销</button>
    <button type="button" onclick="Aether.toast('已重做')">重做</button>
  </div>
  <button type="button" class="ae-btn ae-btn-ghost" aria-controls="view-menu">视图</button>
  <div class="ae-menu" id="view-menu" hidden>
    <button type="button" onclick="Aether.toast('已切换到列表')">列表</button>
    <button type="button" onclick="Aether.toast('已切换到网格')">网格</button>
  </div>
</div>`, '顶部菜单 menu bar 文件 编辑 视图');
  sample('工具栏', 'ToolBar', '桌面控件', `<div class="ae-toolbar" aria-label="文本格式">
  <button type="button" class="ae-btn ae-btn-icon ae-btn-ghost" aria-label="加粗" aria-pressed="true">${desktopIcon('M6 4h7a4 4 0 0 1 0 8H6ZM6 12h8a4 4 0 0 1 0 8H6Z')}</button>
  <button type="button" class="ae-btn ae-btn-icon ae-btn-ghost" aria-label="斜体" aria-pressed="false">${desktopIcon('M11 4h9M4 20h9M15 4 9 20')}</button>
  <button type="button" class="ae-btn ae-btn-icon ae-btn-ghost" aria-label="下划线" aria-pressed="false">${desktopIcon('M6 4v7a6 6 0 0 0 12 0V4M5 21h14')}</button>
  <span role="separator"></span>
  <button type="button" class="ae-btn ae-btn-ghost" onclick="Aether.toast('格式已保存')">保存</button>
</div>`, '编辑器 格式 toolbar 工具条');
  sample('右键菜单', 'ContextMenu', '桌面控件', `<button class="ae-btn" type="button" data-ae-context-menu="item-menu" data-ae-context-click>
  ${pageIcon}右键或点按文件
</button>
<div class="ae-menu" id="item-menu" hidden>
  <button type="button" onclick="Aether.toast('打开预览')">预览</button>
  <button type="button" onclick="Aether.toast('已创建副本')">创建副本</button>
  <button type="button" disabled>移至废纸篓</button>
</div>`, '上下文菜单 鼠标 context menu Shift F10');
  sample('命令面板', 'CommandPalette', '桌面控件', `<button type="button" class="ae-btn ae-btn-primary" data-ae-open="commands" aria-keyshortcuts="Control+Shift+P Meta+Shift+P" title="Ctrl / ⌘ + Shift + P">
  ${desktopIcon('M4 6l6 6-6 6M13 18h7')}搜索命令
</button>
<dialog class="ae-dialog ae-command-palette" id="commands" aria-label="命令面板" data-ae-command-shortcut>
  <input type="search" class="ae-input" aria-label="搜索命令" placeholder="搜索命令…" autofocus>
  <div class="ae-command-list" aria-label="可用命令">
    <button type="button" data-ae-keywords="new create" onclick="Aether.toast('新建文档')">新建文档</button>
    <button type="button" data-ae-keywords="open file" onclick="Aether.toast('打开文件')">打开文件</button>
    <button type="button" data-ae-keywords="save" onclick="Aether.toast('已保存草稿')">保存草稿</button>
    <button type="button" data-ae-keywords="export pdf" onclick="Aether.toast('导出预览')">导出为 PDF</button>
  </div>
  <div style="margin-top:12px;text-align:end">
    <button type="button" class="ae-btn ae-btn-sm" data-ae-close>取消</button>
  </div>
</dialog>`, '命令搜索 快捷面板 搜索框 command palette');
  sample('快捷键录入', 'KeySequenceEdit', '桌面控件', `<label class="ae-field">
  <span class="ae-field-label">快速打开</span>
  <input type="text" class="ae-input ae-key-sequence" name="shortcut" value="Ctrl+K"
    aria-describedby="shortcut-tip" placeholder="按下快捷键…" readonly>
  <span class="ae-field-hint" id="shortcut-tip">退格清空，Esc 还原，Tab 离开</span>
</label>`, '快捷键录入框 按键绑定 键盘 组合键 hotkey shortcut');
  sample('状态栏', 'StatusBar', '桌面控件', `<div class="ae-statusbar" style="width:100%">
  <span role="status" class="ae-badge ae-success">已同步</span>
  <span>行 24，列 8</span>
  <span>UTF-8</span>
</div>`, '编辑器 底部信息 状态 status bar');

  sample('面包屑导航', 'Breadcrumb', '导航', `<nav class="ae-breadcrumb" aria-label="当前位置">
  <a href="#components/basic">组件</a>
  <a href="#components/navigation">导航</a>
  <span aria-current="page">面包屑</span>
</nav>`, '桌面 路径 层级 面包屑 breadcrumbs');
  sample('折叠面板', 'Accordion', '布局', `<div class="ae-accordion" data-ae-single>
  <details open><summary>项目概览</summary><p>整理图标、色卡与页面模板。</p></details>
  <details><summary>协作设置</summary><p>邀请成员并管理访问权限。</p></details>
  <details><summary>版本记录</summary><p>最近更新了三份设计稿。</p></details>
</div>`, '桌面 手风琴 可折叠面板 展开 收起 disclosure');
  sample('颜色选择器', 'ColorPicker', '表单输入', `<input type="color" class="ae-color-picker" name="accent" value="#417ca3" aria-label="强调色">`, '桌面 取色 色板 色值 十六进制 hex color picker');
  sample('文件拖放区', 'DropZone', '表单输入', `<div class="ae-dropzone">
  <label>
    ${desktopIcon('M12 16V3M6 9l6-6 6 6M4 15v5h16v-5')}
    将图片拖到这里，或点击选择
    <input type="file" name="images" accept="image/*" multiple>
  </label>
</div>`, '桌面 文件选择 上传 拖拽 drop zone file upload');


  sample('进度条', 'Progress', '数据展示', `<div style="width:100%">
  已用空间 <strong style="float:right">72%</strong>
  <progress class="ae-progress" style="margin-top:16px" aria-label="已用空间" value="72" max="100">72%</progress>
</div>`);
  sample('提示条', 'Alert', '反馈', `<div class="ae-alert ae-success" role="status">
  <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="var(--ae-success)" stroke-width="2" aria-hidden="true">
    <circle cx="12" cy="12" r="10"/><path d="m7 12 3 3 7-7"/>
  </svg>所有更改已保存
</div>`, '警告');
  sample('表格', 'Table', '数据展示', `<table class="ae-table" aria-label="任务分配">
  <thead><tr><th>任务</th><th>时长</th></tr></thead>
  <tbody><tr><td>阅读</td><td>25 分钟</td></tr></tbody>
</table>`);
  sample('卡片', 'Card', '基础', `<article class="ae-card ae-tint-mist" data-ae-container="on" style="width:100%">
  <strong>专注清单</strong>
  <div style="color:var(--ae-muted)">今日共 4 项任务</div>
</article>`, '容器 磨砂 frosted');
  sample('玻璃面板', 'Glass', '基础', `<div class="ae-card" data-ae-container="on" style="width:100%;background:linear-gradient(125deg,var(--ae-mist),var(--ae-peach));padding:14px">
  <div class="ae-card ae-glass ae-tint-mist" data-ae-container="on">Aether Mist</div>
</div>`, '材质 面板 glass card');
  sample('顶栏', 'Topbar', '布局', `<header class="ae-topbar" style="justify-content:space-between">
  <strong>Aether</strong>
  <nav aria-label="顶栏导航" style="display:flex;align-items:center;flex-wrap:wrap;gap:4px">
    <a class="ae-btn ae-btn-ghost ae-btn-sm" href="#components" aria-current="page">组件</a>
    <a class="ae-btn ae-btn-ghost ae-btn-sm" href="#examples">示例</a>
  </nav>
  <label style="display:flex;align-items:center;gap:8px;font-size:14px">免打扰
    <input class="ae-switch" type="checkbox" role="switch" aria-label="免打扰"
      onchange="Aether.toast(this.checked ? '已开启免打扰' : '已关闭免打扰')">
  </label>
  <button class="ae-btn ae-btn-primary ae-btn-sm" type="button" onclick="Aether.toast('已新建项目')">新建</button>
</header>`, '顶栏 Topbar header navbar 顶部 导航栏 横向 头部', `<header class="ae-topbar" data-ae-sticky="off" style="width:100%">
  <strong>Aether</strong>
  <nav aria-label="顶栏示例导航" style="display:flex;align-items:center;flex-wrap:wrap;gap:4px">
    <a class="ae-btn ae-btn-ghost ae-btn-sm" href="#components" aria-current="page">组件</a>
    <a class="ae-btn ae-btn-ghost ae-btn-sm" href="#examples">示例</a>
  </nav>
  <label style="display:flex;align-items:center;gap:8px;font-size:14px">免打扰
    <input class="ae-switch" type="checkbox" role="switch" aria-label="免打扰"
      onchange="Aether.toast(this.checked ? '已开启免打扰' : '已关闭免打扰')">
  </label>
  <button class="ae-btn ae-btn-primary ae-btn-sm" type="button" onclick="Aether.toast('已新建项目')">新建</button>
</header>`);
  sample('底栏', 'Bottombar', '布局', `<footer class="ae-bottombar" style="justify-content:space-between">
  <span style="font-size:14px;color:var(--ae-muted)">3 项待办</span>
  <label style="display:flex;align-items:center;gap:8px;font-size:14px">自动保存
    <input class="ae-switch" type="checkbox" role="switch" aria-label="自动保存" checked
      onchange="Aether.toast(this.checked ? '自动保存已开启' : '自动保存已关闭')">
  </label>
  <button class="ae-btn ae-btn-primary ae-btn-sm" type="button" onclick="Aether.toast('已同步全部更改')">同步</button>
</footer>`, '底栏 Bottombar BottomNavigation footer 底部 导航栏 横向 底部栏', `<footer class="ae-bottombar" data-ae-sticky="off" style="width:100%">
  <span style="font-size:14px;color:var(--ae-muted)">3 项待办</span>
  <label style="display:flex;align-items:center;gap:8px;font-size:14px">自动保存
    <input class="ae-switch" type="checkbox" role="switch" aria-label="自动保存" checked
      onchange="Aether.toast(this.checked ? '自动保存已开启' : '自动保存已关闭')">
  </label>
  <button class="ae-btn ae-btn-primary ae-btn-sm" type="button" onclick="Aether.toast('已同步全部更改')">同步</button>
</footer>`);
  sample('侧边栏', 'Sidebar', '导航', `<aside class="ae-sidebar ae-radius-panel" data-ae-container="on" style="--ae-sidebar-width:248px">
  <div class="ae-sidebar-header">
    <span class="ae-sidebar-heading">工作区</span>
    <button type="button" class="ae-sidebar-collapse" aria-label="折叠侧边栏"></button>
  </div>
  <button type="button" class="ae-sidebar-toggle">工作区导航</button>
  <nav class="ae-sidebar-nav" aria-label="工作区">
    <a class="ae-sidebar-item" href="#components/navigation" aria-current="page">
      <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" aria-hidden="true">
        <rect x="3" y="4" width="18" height="16" rx="3"/><path d="M9 4v16"/>
      </svg>
      导航 <span class="ae-sidebar-meta">4</span>
    </a>
    <a class="ae-sidebar-item" href="#foundations">设计基础</a>
    <a class="ae-sidebar-item" href="#examples">产品示例</a>
    <button type="button" class="ae-sidebar-item" disabled>回收站</button>
  </nav>
</aside>`, '侧边栏 Sidebar 侧栏 纵向 aside 导航栏 布局 NavigationRail');
  sample('滚动条', 'Scrollbar', '布局', `<div class="scroll-demo" style="display:grid;gap:10px;width:100%;max-width:100%;min-width:0">
  <small style="margin:0;color:var(--ae-muted)">滚动时 0.3s 渐显，停止 1s 后 0.3s 渐隐；大圆角容器内轨道两端自动内缩，避免 thumb 被圆角裁切（Firefox 以即时显隐回退）。</small>
  <div style="display:grid;gap:5px;min-width:0">
    <small style="margin:0">纵向滚动 · Vertical</small>
    <div class="ae-card ae-tint-mist scroll-frame" style="padding:0;overflow:hidden">
      <div class="ae-scroll" tabindex="0" role="region" aria-label="纵向滚动示例"
        style="max-height:112px;padding:10px 12px;display:grid;gap:8px;align-content:start;font-size:13px">
        <div style="display:flex;justify-content:space-between;gap:10px"><span>同步任务</span><span style="color:var(--ae-muted)">09:00</span></div>
        <div style="display:flex;justify-content:space-between;gap:10px"><span>整理笔记</span><span style="color:var(--ae-muted)">09:30</span></div>
        <div style="display:flex;justify-content:space-between;gap:10px"><span>绘制线框</span><span style="color:var(--ae-muted)">10:00</span></div>
        <div style="display:flex;justify-content:space-between;gap:10px"><span>代码评审</span><span style="color:var(--ae-muted)">10:30</span></div>
        <div style="display:flex;justify-content:space-between;gap:10px"><span>专注计时</span><span style="color:var(--ae-muted)">11:00</span></div>
        <div style="display:flex;justify-content:space-between;gap:10px"><span>每日回顾</span><span style="color:var(--ae-muted)">11:30</span></div>
      </div>
    </div>
  </div>
  <div style="display:grid;gap:5px;min-width:0">
    <small style="margin:0">横向滚动 · Horizontal</small>
    <div class="ae-card ae-tint-mist scroll-frame" style="padding:0;overflow:hidden">
      <div class="ae-data-scroll" tabindex="0" role="region" aria-label="横向滚动示例" style="padding:10px 12px">
        <div style="display:flex;gap:8px;width:max-content">
          <span class="ae-badge">专注</span>
          <span class="ae-badge ae-success">已完成</span>
          <span class="ae-badge ae-warning">待处理</span>
          <span class="ae-badge">阅读</span>
          <span class="ae-badge">写作</span>
          <span class="ae-badge ae-tint-mist">整理</span>
          <span class="ae-badge">归档</span>
          <span class="ae-badge ae-tint-iris">计划</span>
        </div>
      </div>
    </div>
  </div>
</div>`, '滚动 滚动条 scrollbar scroll 滚动容器 滚动区域 纵向 横向 vertical horizontal 自动隐藏 渐显 渐隐 内缩 圆角 裁切 0.3s 1s Firefox');
  sample('抽屉', 'Drawer', '浮层', `<button class="ae-btn ae-btn-primary" type="button" data-ae-open="demo-drawer">打开抽屉</button>
<dialog class="ae-dialog ae-drawer" id="demo-drawer" aria-labelledby="demo-drawer-title">
  <div class="ae-drawer-header">
    <h2 id="demo-drawer-title">筛选条件</h2>
    <button class="ae-btn ae-btn-icon ae-btn-ghost" type="button" data-ae-close aria-label="关闭抽屉">×</button>
  </div>
  <div class="ae-drawer-body">
    <label class="ae-field">
      <span class="ae-field-label">任务状态</span>
      <select class="ae-select">
        <option>全部</option><option>进行中</option><option>已完成</option>
      </select>
    </label>
  </div>
  <div class="ae-drawer-footer">
    <button class="ae-btn" type="button" data-ae-close>取消</button>
    <button class="ae-btn ae-btn-primary" type="button" data-ae-close onclick="Aether.toast('已应用筛选')">应用</button>
  </div>
</dialog>`, 'Drawer 抽屉 侧拉 侧滑 面板 弹层 弹出 offcanvas');
  sample('空状态', 'EmptyState', '状态与加载', `<div class="ae-empty-state ae-card ae-tint-mist" style="width:100%">
  <span class="ae-empty-state-icon" aria-hidden="true">
    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><path d="M4 7h16v13H4zM4 7l2-4h12l2 4M9 12h6"/></svg>
  </span>
  <h3 class="ae-empty-state-title">还没有任务</h3>
  <p class="ae-empty-state-description">新建一件想做的事，开始今天的专注。</p>
  <div class="ae-empty-state-actions">
    <button class="ae-btn ae-btn-primary" type="button" onclick="Aether.toast('已创建任务')">新建任务</button>
  </div>
</div>`, 'EmptyState 空状态 空列表 无数据 占位 empty 状态 加载');
  sample('错误状态', 'ErrorState', '状态与加载', `<div class="ae-empty-state ae-card ae-tint-mist ae-danger" role="alert">
  <span class="ae-empty-state-icon" aria-hidden="true">
    <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><circle cx="12" cy="12" r="9"/><path d="M12 7v6M12 16.5v.5"/></svg>
  </span>
  <h3 class="ae-empty-state-title">加载失败</h3>
  <p class="ae-empty-state-description">网络暂时不可用，请稍后重试。</p>
  <div class="ae-empty-state-actions">
    <button class="ae-btn" type="button" onclick="Aether.toast('正在重试')">重试</button>
  </div>
</div>`, 'ErrorState 错误状态 失败状态 异常 重试 empty error 状态 加载');
  sample('骨架屏', 'Skeleton', '状态与加载', `<div class="ae-card ae-tint-mist" aria-hidden="true" style="display:grid;gap:10px;width:100%">
  <div style="display:flex;align-items:center;gap:12px">
    <span class="ae-skeleton ae-skeleton-circle"></span>
    <div style="display:grid;gap:6px;flex:1;min-width:0">
      <span class="ae-skeleton ae-skeleton-text" style="width:46%"></span>
      <span class="ae-skeleton ae-skeleton-text" style="width:70%"></span>
    </div>
  </div>
  <span class="ae-skeleton ae-skeleton-block" style="--ae-skeleton-height:72px"></span>
</div>`, 'Skeleton 骨架屏 加载占位 占位 loading placeholder 状态 加载');
  sample('加载指示器', 'Spinner', '状态与加载', `<div role="status" aria-label="加载中" style="display:flex;align-items:center;justify-content:center;gap:14px 18px;flex-wrap:wrap">
  <span style="display:grid;justify-items:center;gap:8px;font-size:12px;color:var(--ae-muted)">
    <span class="ae-spinner"></span>经典
  </span>
  <span style="display:grid;justify-items:center;gap:8px;font-size:12px;color:var(--ae-muted)">
    <span class="ae-spinner ae-spinner-orbit"></span>轨道
  </span>
  <span style="display:grid;justify-items:center;gap:8px;font-size:12px;color:var(--ae-muted)">
    <span class="ae-spinner ae-spinner-prism"></span>棱镜
  </span>
  <span style="display:grid;justify-items:center;gap:8px;font-size:12px;color:var(--ae-muted)">
    <span class="ae-spinner ae-spinner-fold"></span>折板
  </span>
  <span style="display:grid;justify-items:center;gap:8px;font-size:12px;color:var(--ae-muted)">
    <span class="ae-spinner ae-spinner-echo"></span>回声
  </span>
</div>`, 'Spinner 加载 旋转 进度指示 loading 状态 加载 轨道 行星 orbit 棱镜 折面 prism 折板 折叠 fold 回声 同心 相位 echo');
  sample('指标卡', 'StatCard', '数据展示', `<article class="ae-stat ae-tint-mist" style="width:100%">
  <div class="ae-stat-header">
    <span class="ae-stat-label">本周专注</span>
    <span class="ae-stat-trend ae-success">+12%</span>
  </div>
  <strong class="ae-stat-value">8.5 小时</strong>
  <p class="ae-stat-meta">较上周多 55 分钟</p>
</article>`, 'StatCard 指标卡 统计卡 数据卡 概览 KPI metric 数据展示');
  sample('列表', 'List', '数据展示', `<ul class="ae-list ae-tint-mist" aria-label="今日任务" style="width:100%">
  <li>
    <button class="ae-list-item" type="button" aria-current="true" onclick="Aether.toast('打开：整理访谈笔记')">
      <span class="ae-list-item-body">
        <span class="ae-list-item-title">整理访谈笔记</span>
        <span class="ae-list-item-meta">25 分钟 · 进行中</span>
      </span>
      <span class="ae-list-item-trailing"><span class="ae-badge ae-success">进行中</span></span>
    </button>
  </li>
  <li>
    <button class="ae-list-item" type="button" onclick="Aether.toast('打开：绘制首页线框图')">
      <span class="ae-list-item-body">
        <span class="ae-list-item-title">绘制首页线框图</span>
        <span class="ae-list-item-meta">50 分钟 · 待开始</span>
      </span>
      <span class="ae-list-item-trailing"><span class="ae-badge ae-warning">待处理</span></span>
    </button>
  </li>
</ul>`, 'List DataList 列表 数据列表 列表项 列表行 list item 数据展示');
  sample('表单字段', 'Form', '表单输入', `<form class="ae-form ae-card ae-tint-mist" style="width:100%" onsubmit="event.preventDefault();Aether.toast('偏好已保存')">
  <div class="ae-field">
    <label class="ae-field-label" for="demo-email">邮箱地址</label>
    <input class="ae-input" id="demo-email" type="email" placeholder="you@example.com" aria-describedby="demo-email-hint">
    <small class="ae-field-hint" id="demo-email-hint">用于接收专注提醒。</small>
  </div>
  <div class="ae-field ae-field-row">
    <label class="ae-field-label" for="demo-frequency">提醒频率<small>工作日有效</small></label>
    <select class="ae-select" id="demo-frequency">
      <option>每天</option><option>仅工作日</option>
    </select>
  </div>
  <div class="ae-form-actions">
    <button class="ae-btn ae-btn-primary" type="submit">保存设置</button>
  </div>
</form>`, 'Form Field FormField SettingsForm 表单 字段 设置行 输入 表单');
  const actionGroupPreview = `<div class="orientation-demo" data-orientation-demo>
    ${orientationToggle('操作组排列方向')}
    <div style="display:grid;gap:12px;width:100%;min-width:0">
      <div class="ae-form-actions" data-orientation-target data-ae-orientation="horizontal" style="margin-top:0">
        <button class="ae-btn" type="button">取消</button>
        <button class="ae-btn ae-btn-primary" type="button" onclick="Aether.toast('已保存')">保存</button>
      </div>
      <div class="ae-empty-state-actions" data-orientation-target data-ae-orientation="horizontal" style="margin-top:0">
        <button class="ae-btn ae-btn-soft" type="button">稍后处理</button>
        <button class="ae-btn ae-btn-primary" type="button">立即开始</button>
      </div>
    </div>
  </div>`;
  sample('操作组', 'ActionGroup', '表单输入', `<!-- 表单、确认、抽屉、详情、内容面板与空状态操作组均支持 data-ae-orientation="vertical" -->
<div class="ae-form-actions" data-ae-orientation="horizontal">
  <button class="ae-btn" type="button">取消</button>
  <button class="ae-btn ae-btn-primary" type="button">保存</button>
</div>
<div class="ae-empty-state-actions" data-ae-orientation="horizontal">
  <button class="ae-btn ae-btn-soft" type="button">稍后处理</button>
  <button class="ae-btn ae-btn-primary" type="button">立即开始</button>
</div>`, '操作组 ActionGroup 表单操作 确认操作 详情操作 内容面板操作 空状态操作 竖向 vertical 横向 horizontal orientation 排列方向', actionGroupPreview);
  const pathEditorPreview = `<div data-path-editor-demo style="display:grid;gap:10px;width:100%;max-width:100%">
  <div class="ae-tint-mist" data-demo-path-editor style="width:100%;--ae-card-padding:16px"></div>
  <label style="display:flex;align-items:center;justify-content:flex-start;gap:8px;font-size:13px;margin:0">
    <input class="ae-switch" type="checkbox" role="switch" aria-label="禁用路径编辑"> 禁用编辑
  </label>
</div>`;
  sample('路径列表编辑器', 'PathListEditor', '表单输入', `<div id="demo-path-list" class="ae-tint-mist" lang="zh-CN"></div>
<script>
document.addEventListener('DOMContentLoaded', () => {
  Aether.pathListEditor(document.getElementById('demo-path-list'), {
    label: '扫描路径',
    items: ['/data/library', '/mnt/archive'],
    onChange: items => console.log(items)
  });
});
</script>`, 'CollectionEditor PathListEditor 路径编辑器 路径列表 媒体库路径 目录列表 添加路径 路径 path list collection editor 表单', pathEditorPreview, card => {
    const host = card.querySelector('[data-demo-path-editor]');
    const editor = Aether.pathListEditor(host, {
      label: '扫描路径',
      items: ['/data/library', '/mnt/archive']
    });
    const toggle = card.querySelector('input[type="checkbox"]');
    toggle.addEventListener('change', () => editor.setDisabled(toggle.checked));
    return editor;
  });
  sample('详情页头', 'DetailHeader', '数据展示', `<header class="ae-detail-header ae-tint-mist" style="width:100%">
  <div class="ae-detail-cover" aria-hidden="true">
    <svg viewBox="0 0 64 64" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linejoin="round" stroke-linecap="round">
      <path d="M32 7 55 20v24L32 57 9 44V20Z" fill="currentColor" fill-opacity=".16"/>
      <path d="M32 7 55 20 32 33 9 20Z" fill="currentColor" fill-opacity=".34"/>
      <path d="M9 20 32 33v24L9 44Z" fill="currentColor" fill-opacity=".22"/>
      <path d="M55 20 32 33v24l23-13Z" fill="currentColor" fill-opacity=".44"/>
      <path d="M32 7v13M9 20l23 13 23-13M32 33v24"/>
    </svg>
  </div>
  <div class="ae-detail-content">
    <p class="ae-detail-eyebrow">AETHER FLOW · 示例项目</p>
    <h2 class="ae-detail-title">专注工作台</h2>
    <p class="ae-detail-description">整理任务、计时专注，并回看七天的专注趋势。</p>
    <ul class="ae-detail-meta">
      <li>4 项任务</li><li>更新于今日</li>
    </ul>
    <div class="ae-detail-actions">
      <button class="ae-btn ae-btn-primary" type="button" onclick="Aether.toast('打开详情')">查看详情</button>
    </div>
  </div>
</header>`, 'DetailHeader DetailView Hero 详情头 详情页 头图 标题 hero 详情 数据展示');
  sample('摘要卡', 'Summary', '数据展示', `<section class="ae-summary ae-tint-mist" aria-labelledby="demo-summary-title" style="width:100%">
  <div class="ae-summary-header">
    <h3 class="ae-summary-title" id="demo-summary-title">本周概览</h3>
    <span class="ae-summary-note">6 月 2 日 – 6 月 8 日</span>
  </div>
  <ul class="ae-summary-list">
    <li class="ae-summary-item"><span class="ae-summary-key">专注时长</span><span class="ae-summary-value">8.5 小时</span></li>
    <li class="ae-summary-item"><span class="ae-summary-key">完成任务</span><span class="ae-summary-value">12</span></li>
    <li class="ae-summary-item"><span class="ae-summary-key">连续天数</span><span class="ae-summary-value ae-success">6 天</span></li>
  </ul>
</section>`, 'Summary 摘要 汇总 概览 总计 统计 summary 数据展示');
  sample('媒体播放器', 'MediaPlayer', '媒体', `<article class="ae-card ae-tint-mist" style="width:100%;display:grid;gap:12px">
  <div style="display:flex;align-items:center;gap:12px;min-width:0">
    <img src="gallery/mark.svg" alt="" width="52" height="52" class="ae-radius-control">
    <div style="display:grid;gap:2px;min-width:0">
      <strong>潮汐之门</strong>
      <small style="margin:0">Aether Sound</small>
    </div>
  </div>
  <label style="display:grid;gap:6px;width:100%">
    <input class="ae-range" type="range" min="0" max="150" value="63" step="1" aria-label="播放进度" aria-valuetext="1:03 / 2:30"
      oninput="const t=Math.floor(+this.value), f=s=>Math.floor(s/60)+':'+String(s%60).padStart(2,'0'); this.setAttribute('aria-valuetext', f(t)+' / 2:30'); this.nextElementSibling.firstElementChild.value=f(t)">
    <span style="display:flex;justify-content:space-between;gap:8px;font-size:12px;color:var(--ae-muted);font-variant-numeric:tabular-nums">
      <output>1:03</output><span>2:30</span>
    </span>
  </label>
  <div style="display:flex;align-items:center;justify-content:center;gap:8px;flex-wrap:wrap">
    <button class="ae-btn ae-btn-sm" type="button">上一首</button>
    <button class="ae-btn ae-btn-primary ae-btn-sm" type="button" onclick="Aether.toast('正在播放潮汐之门')">播放</button>
    <button class="ae-btn ae-btn-sm" type="button">下一首</button>
  </div>
</article>`, 'MediaPlayer 媒体播放器 播放器 音乐 音频 transport 播放 媒体 播放进度 数据展示 进度条 拖动 可点击');

  const videoVtt = [
    'WEBVTT', '',
    '00:00.000 --> 00:02.000', '雾蓝与浅粉在柔彩磨砂玻璃后缓慢流动。', '',
    '00:02.000 --> 00:04.000', '这是 Aether UI 离线演示视频，无需网络即可播放。', '',
    '00:04.000 --> 00:06.000', '桌面点击画面切换播放，触屏点按切换控制栏。', '',
    '00:06.000 --> 00:08.000', '空格或 K 播放，方向键定位与调节音量。', ''
  ].join('\n');
  const videoTrackSrc = () => location.protocol === 'file:'
    ? 'data:text/vtt;charset=utf-8,' + encodeURIComponent(videoVtt)
    : 'examples/media/aether-demo.vtt';
  const videoSources = [
    { src: 'examples/media/aether-demo.webm', type: 'video/webm' },
    { src: 'examples/media/aether-demo.mp4', type: 'video/mp4' }
  ];
  const videoPreview = `<div class="video-player-preview">
    <div class="video-player-host" data-demo-video-player></div>
    <label class="video-player-live-toggle">
      <span>Live UI</span>
      <input class="ae-switch" type="checkbox" role="switch" aria-label="切换视频播放器 Live UI" aria-checked="false" data-demo-video-live>
    </label>
    <label class="video-player-live-toggle">
      <span>弹幕输入</span>
      <input class="ae-switch" type="checkbox" role="switch" aria-label="切换视频播放器弹幕输入框" aria-checked="false" data-demo-video-danmaku>
    </label>
  </div>`;
  const videoSource = [
    '<!-- 运行时：aether.css + aether.js + media/video.css + media/video.js -->',
    '<link rel="stylesheet" href="./media/video.css">',
    '<script src="./media/video.js" defer><\/script>',
    '<div id="demo-video-player"></div>',
    '<script>',
    "document.addEventListener('DOMContentLoaded', () => {",
    "  const player = Aether.media.mountVideoPlayer(document.getElementById('demo-video-player'), {",
    "    sources: [",
    "      { src: 'examples/media/aether-demo.webm', type: 'video/webm' },",
    "      { src: 'examples/media/aether-demo.mp4', type: 'video/mp4' }",
    "    ],",
    "    poster: 'examples/media/aether-demo-poster.svg',",
    "    title: 'Aether 柔彩演示片',",
    "    tracks: [{ src: 'examples/media/aether-demo.vtt', kind: 'subtitles', srclang: 'zh', label: '中文', default: true }],",
    "    live: 'auto',",
    "    liveLabel: 'LIVE',",
    "    initialVolume: 0.8,",
    "    autoHide: 1000,",
    "    overflowMenu: true,",
    "    danmakuInput: true,",
    "    placeholder: '发一条弹幕…',",
    "    onDanmaku: (text, player) => console.log('danmaku', text),",
    "    onPlay: () => console.log('play'),",
    "    onPause: () => console.log('pause'),",
    "    onEnded: () => console.log('ended'),",
    "    onError: snapshot => console.log(snapshot.error)",
    '  });',
    '});',
    '<\/script>'
  ].join('\n');
  sample('视频播放器', 'VideoPlayer', '媒体', videoSource, '视频 视频播放器 video player 播放器 播放 字幕 全屏 音量 进度条 直播 live', videoPreview, mountVideo);
  let videoModule;
  function loadVideo() {
    if (!videoModule) {
      videoModule = new Promise((resolve, reject) => {
        const script = document.createElement('script');
        script.src = '../platforms/web/dist/media/video.js';
        script.onload = resolve;
        script.onerror = () => { videoModule = null; reject(new Error('视频组件加载失败')); };
        document.head.append(script);
      });
    }
    return videoModule;
  }

  function mountVideo(card) {
    const host = card.querySelector('[data-demo-video-player]');
    let player;
    loadVideo().then(() => {
      if (card.isConnected) player = startVideo(card, host);
    }).catch(error => { host.textContent = error.message; });
    return {destroy() { player?.destroy(); }};
  }

  function startVideo(card, host) {
    const player = Aether.media.mountVideoPlayer(host, {
      sources: videoSources,
      poster: 'examples/media/aether-demo-poster.svg',
      title: 'Aether 柔彩演示片',
      tracks: [{ src: videoTrackSrc(), kind: 'subtitles', srclang: 'zh', label: '中文', default: true }],
      initialVolume: 0.8,
      muted: true,
      initialMuted: true,
      autoplay: false,
      autoHide: 1000,
      overflowMenu: true,
      danmakuInput: false,
      placeholder: '发一条弹幕…'
    });
    const liveToggle = card.querySelector('[data-demo-video-live]');
    if (liveToggle) {
      liveToggle.addEventListener('change', () => {
        liveToggle.setAttribute('aria-checked', String(liveToggle.checked));
        player.setLiveMode(liveToggle.checked ? true : false);
      });
    }
    const danmakuToggle = card.querySelector('[data-demo-video-danmaku]');
    if (danmakuToggle) {
      danmakuToggle.addEventListener('change', () => {
        danmakuToggle.setAttribute('aria-checked', String(danmakuToggle.checked));
        player.setDanmakuInputEnabled(danmakuToggle.checked);
      });
    }
    return player;
  }
  sample('内容面板', 'ContentPanel', '数据展示', `<div data-content-demo style="display:grid;justify-items:center;gap:10px;width:100%">
  <div role="group" aria-label="内容对齐" style="display:flex;flex-wrap:wrap;justify-content:center;gap:6px">
    <button class="ae-btn ae-btn-sm ae-btn-primary" type="button" aria-pressed="true"
      onclick="const d=this.closest('[data-content-demo]'); d.querySelector('.ae-content-panel').dataset.aeAlign='left'; this.parentElement.querySelectorAll('button').forEach(b=>{const on=b===this; b.setAttribute('aria-pressed', String(on)); b.classList.toggle('ae-btn-primary', on)})">居左</button>
    <button class="ae-btn ae-btn-sm" type="button" aria-pressed="false"
      onclick="const d=this.closest('[data-content-demo]'); d.querySelector('.ae-content-panel').dataset.aeAlign='center'; this.parentElement.querySelectorAll('button').forEach(b=>{const on=b===this; b.setAttribute('aria-pressed', String(on)); b.classList.toggle('ae-btn-primary', on)})">居中</button>
    <button class="ae-btn ae-btn-sm" type="button" aria-pressed="false"
      onclick="const d=this.closest('[data-content-demo]'); d.querySelector('.ae-content-panel').dataset.aeAlign='right'; this.parentElement.querySelectorAll('button').forEach(b=>{const on=b===this; b.setAttribute('aria-pressed', String(on)); b.classList.toggle('ae-btn-primary', on)})">居右</button>
  </div>
  <section class="ae-content-panel ae-card ae-tint-mist" data-ae-align="left" aria-label="歌词面板" style="width:100%">
    <small style="margin:0">歌词</small>
    <p class="ae-content-panel-body">雨落在松针上</p>
    <p class="ae-content-panel-title">山路变得柔软</p>
    <p class="ae-content-panel-body">沿溪寻一盏灯</p>
    <div class="ae-content-panel-actions">
      <button class="ae-btn ae-btn-sm ae-btn-primary" type="button" onclick="Aether.toast('已收藏')">收藏</button>
      <button class="ae-btn ae-btn-sm" type="button">分享</button>
    </div>
  </section>
</div>`, 'ContentPanel 内容面板 文本面板 歌词 面板 timed text lyrics 内容 数据展示 对齐 align 居左 居中 居右 left center right');
  sample('确认对话框', 'ConfirmDialog', '反馈', `<button class="ae-btn ae-btn-danger" type="button" onclick="Aether.confirm({title:'删除这项任务？', message:'删除后无法恢复。', confirmText:'删除', cancelText:'取消', danger:true}).then(ok => { if (ok) Aether.toast('已删除任务'); })">删除任务</button>`, 'ConfirmDialog confirm 确认框 确认对话框 危险操作 二次确认 删除 alertdialog 弹出');

  // 两个视角共用内容模板；取码包含局部开关，在独立页面也能切换同一棵子树。
  function compare(name, english, pose, tint, width, content, aliases) {
    const panel = spatial => `<div class="ae-card ae-tint-${tint}${spatial ? ' ae-spatial-panel' : ''}"${spatial ? ` data-ae-pose="${pose}"` : ''}
    style="display:grid;grid-template-columns:minmax(0,1fr);gap:16px;padding:18px;max-width:${width}px;margin:auto">
${content}
  </div>`;
    const poseOverride = pose === 'sidebar' ? ' style="--ae-spatial-tilt: matrix(.9034, .0934, 0, 1.0052, 0, 0); --ae-spatial-shift: -3.2%; --ae-spatial-depth-x: .4384"' : '';
    const html = `<div style="color:var(--ae-text);font:15px/1.5 var(--ae-font)">
  <div role="group" aria-label="${name}视角" style="display:flex;justify-content:center;gap:16px;flex-wrap:wrap;margin-bottom:32px">
    <label>透视 <input type="checkbox" class="ae-switch" checked
      onchange="const scene = this.closest('[role=group]').nextElementSibling;
        const breathe = this.parentElement.nextElementSibling.querySelector('input');
        scene.dataset.aeSpatial = this.checked ? 'on' : 'off';
        breathe.disabled = !this.checked;
        scene.dataset.aeBreathe = !breathe.disabled && breathe.checked ? 'on' : 'off'"></label>
    <label>呼吸 <input type="checkbox" class="ae-switch"
      onchange="this.closest('[role=group]').nextElementSibling.dataset.aeBreathe = this.checked ? 'on' : 'off'"></label>
  </div>
  <div class="ae-spatial-scene" data-ae-spatial="on"${poseOverride}>
  ${panel(true)}
  </div>
</div>`;
    sample(name, english, '空间', html, `spatial 2d 空间 2d 立体 透视 呼吸 磨砂 ${pose} ${aliases}`, `
        <div class="view" role="group" aria-label="常规${name}">
          <strong>常规 2D</strong>
          ${panel(false)}
        </div>
        <div class="view" role="group" aria-label="空间${name}">
          <strong>Spatial 2D</strong>
          ${html}
        </div>`);
  }

  const horizon = encodeURIComponent(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 240 80">
    <defs><linearGradient id="sky" x2=".7" y2="1"><stop stop-color="#accee9"/><stop offset=".55" stop-color="#eadfea"/><stop offset="1" stop-color="#f4dae3"/></linearGradient></defs>
    <rect width="240" height="80" fill="url(#sky)"/><circle cx="166" cy="34" r="20" fill="#fff8e5"/>
    <path fill="#7c99b8" d="M0 48Q42 9 97 42T240 29V80H0Z"/>
    <path fill="#d2ecff" d="M0 52Q80 66 156 48T240 45V80H0Z"/>
    <path fill="#517496" d="M0 42Q54 39 127 80H0ZM240 49Q209 51 174 80H240Z"/>
  </svg>`);
  compare('导航侧栏', 'Sidebar', 'sidebar', 'mist', 268, `    <img class="ae-radius-control" data-ae-depth="far" alt="" style="width:100%" src="data:image/svg+xml,${horizon}">
    <strong style="font-size:18px">归雨工作室</strong>
    <!-- 替换为你的页面链接 -->
    <nav data-ae-depth="near" aria-label="工作室" style="display:grid;gap:10px">
      <a class="ae-btn ae-tint-mist" href="#foundations">设计基础　↗</a>
      <a class="ae-btn ae-tint-mist" href="#examples">产品示例　↗</a>
    </nav>
    <label style="display:flex;align-items:center;justify-content:space-between;min-height:36px">显示封面
      <input class="ae-switch" type="checkbox" checked onchange="this.closest('.ae-card').querySelector('img').style.visibility = this.checked ? 'visible' : 'hidden'">
    </label>`, '导航 图片 图文');
  compare('专注卡片', 'Focus Card', 'card', 'peach', 330, `    <strong>今日专注</strong>
    <output data-ae-depth="near" style="font-size:32px;font-weight:700">75 分钟</output>
    <input class="ae-range" type="range" aria-label="专注分钟数" min="0" max="120" value="75" step="5"
      oninput="this.previousElementSibling.value = this.value + ' 分钟'; this.nextElementSibling.value = this.value">
    <progress class="ae-progress" data-ae-depth="far" aria-label="每日目标" value="75" max="120"></progress>`, '滑块 进度条 range');
  compare('阅读工具栏', 'Reading Dock', 'dock', 'mist', 360, `    <output data-ae-depth="far" style="text-align:center;font-size:18px">云散，山色如新。</output>
    <div role="group" aria-label="阅读字号" data-ae-depth="near" style="display:flex;justify-content:center;flex-wrap:wrap;gap:6px">
      <button class="ae-btn" style="padding-inline:12px" type="button" aria-label="减小字号" onclick="const text = this.parentElement.previousElementSibling; text.style.fontSize = Math.max(14, parseInt(text.style.fontSize) - 2) + 'px'">A−</button>
      <button class="ae-btn ae-tint-mist" style="padding-inline:12px" type="button" onclick="this.parentElement.previousElementSibling.style.fontSize = '18px'">还原</button>
      <button class="ae-btn" style="padding-inline:12px" type="button" aria-label="增大字号" onclick="const text = this.parentElement.previousElementSibling; text.style.fontSize = Math.min(28, parseInt(text.style.fontSize) + 2) + 'px'">A+</button>
    </div>`, '按钮 toolbar');

  // Category links are also deep links. Keep only metadata until a page is selected.
  const groups = [
    ['basic', '基础', 'M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h7v7h-7z'],
    ['input', '表单输入', 'M3 5h18v14H3zM8 9v6M12 15h5'],
    ['selection', '选择控件', 'M3 6h5m4 0h9M3 12h10m4 0h4M3 18h3m4 0h11M8 4v4m9 2v4M6 16v4'],
    ['navigation', '导航', 'M3 4h18v16H3zM10 4v16M6 9h1m-1 4h1'],
    ['layout', '布局', 'M3 4h18v16H3zM3 10h18M12 10v10'],
    ['desktop', '桌面控件', 'M3 4h18v13H3zM8 21h8m-4-4v4M8 4v13'],
    ['overlay', '浮层', 'M3 4h18v13h-6l-5 4v-4H3zM8 10h8'],
    ['data', '数据展示', 'M3 5h18v14H3zM3 10h18M3 15h18M9 5v14'],
    ['charts', '图表与代码', 'M4 4v16h16M9 15v-4m5 4V6m5 9V9'],
    ['feedback', '反馈', 'M18 10a6 6 0 0 0-12 0c0 5-2 5-2 7h16c0-2-2-2-2-7M10 20q2 2 4 0'],
    ['states', '状态与加载', 'M21 12a9 9 0 1 1-9-9M12 8v4l3 2M19 4v4m-2-2h4'],
    ['media', '媒体', 'M3 5h18v14H3zM10 9l5 3-5 3z']
  ];
  const sidebar = $('#catalog-sidebar');
  const categoryToggle = sidebar.querySelector('.ae-sidebar-toggle');
  const categories = $('#categories');
  const results = $('#results');
  const pager = $('#search-pages');
  const pageSize = 6;
  const library = samples.filter(item => item.category !== '空间');
  $('#library-size').textContent = library.length;
  for (const [id, label, path] of groups) {
    const count = library.filter(item => item.category === label).length;
    const link = document.createElement('a');
    link.className = 'ae-sidebar-item';
    link.href = '#components/' + id;
    link.title = label;
    link.setAttribute('aria-label', `${label}，${count} 个组件`);
    link.innerHTML = `<svg class="icon" aria-hidden="true" viewBox="0 0 24 24"><path d="${path}"/></svg><span class="ae-sidebar-label">${label}</span><span class="ae-sidebar-meta">${count}</span>`;
    categories.append(link);
  }

  // Filtering keeps catalog order. Leave surviving nodes in place so refining
  // a search doesn't restart a video or discard changes to a visible control.
  const displayed = new Map();
  function render(items) {
    for (const [item, view] of displayed) {
      if (items.includes(item)) continue;
      view.controller?.destroy?.();
      view.card.remove();
      displayed.delete(item);
    }
    const fresh = [];
    items.forEach((item, index) => {
      if (displayed.has(item)) return;
      const card = createCard(item);
      const view = {item, card};
      displayed.set(item, view);
      fresh.push(view);
      results.insertBefore(card, results.children[index] || null);
    });
    for (const view of fresh) view.controller = view.item.mount?.(view.card);
    if (fresh.length) Aether.enhance(results);
  }

  const components = $('#components');
  const intro = $('.hero .intro');
  const pageLinks = document.querySelectorAll('body > header nav a');
  const reducedMotion = matchMedia('(prefers-reduced-motion: reduce)');
  let currentPage;
  let currentHash;
  let leaving;

  // The same section handles multiple routes. Keep its DOM mounted until the
  // exit ends and replace only the destination if more clicks arrive meanwhile.
  function finishLeave() {
    if (!leaving) return;
    const {node, targets} = leaving;
    leaving = null;
    node.removeAttribute('aria-busy');
    node.classList.remove('gallery-leaving');
    for (const target of targets) Aether.motion.enter(target, 'fade', {duration: 0});
  }

  function switchView(node, commit, pageChange) {
    if (node && leaving?.node === node) {
      leaving.commit = commit;
      return;
    }
    finishLeave();
    if (!node || reducedMotion.matches || document.hidden) {
      commit();
      return;
    }
    const targets = pageChange ? [node, intro] : [node];
    const run = {node, targets, commit};
    leaving = run;
    // Sample current opacity before invalidating the navigation styles.
    const exits = targets.map(target => Aether.motion.exit(target, 'fade', {
      duration: 100, easing: 'ease-out'
    }));
    node.setAttribute('aria-busy', 'true');
    node.classList.add('gallery-leaving');
    Promise.all(exits).then(() => {
      if (run !== leaving) return;
      finishLeave();
      run.commit();
    });
  }

  function markCurrent(links, hash) {
    for (const link of links) {
      if (link.hash === hash) {
        if (!link.hasAttribute('aria-current')) link.setAttribute('aria-current', 'page');
      } else if (link.hasAttribute('aria-current')) link.removeAttribute('aria-current');
    }
  }

  function navigate({instant = false} = {}) {
    const hash = location.hash;
    const [route, search] = hash.slice(1).split('?');
    const [section, category] = route.split('/');
    const page = Object.hasOwn(titles, section) ? section : 'components';
    const spatial = page === 'spatial';
    const group = groups.find(([id]) => id === category) || groups[0];
    const params = new URLSearchParams(search);
    const value = page === 'components' ? params.get('q') || '' : '';
    if (query.value !== value) query.value = value;
    const term = value.trim().toLowerCase();
    const pageChange = page !== currentPage;
    const first = currentPage == null;
    const same = hash === currentHash;
    const matches = spatial ? samples.filter(item => item.category === '空间') :
      library.filter(item => term ? item.keywords.includes(term) : item.category === group[1]);
    const pages = term ? Math.ceil(matches.length / pageSize) : 1;
    const current = Math.max(1, Math.min(pages, parseInt(params.get('page'), 10) || 1));
    const start = (current - 1) * pageSize;
    const visible = term ? matches.slice(start, start + pageSize) : matches;
    const label = term ? '搜索结果' : group[1];

    const oldSection = currentPage === 'spatial' ? components : document.getElementById(currentPage);
    const outgoing = pageChange ? oldSection : displayed.size ? results : $('#empty');
    switchView(first || instant || same ? null : outgoing, () => {
      // Read the old geometry before changing the grid. Leave an already
      // visible toolbar exactly where it is, even when the new list is short.
      if (scrollY && !first) {
        if (pageChange) window.scrollTo(0, 0);
        else if (page === 'components') {
          const delta = components.getBoundingClientRect().top - parseFloat(getComputedStyle(sidebar).top);
          if (delta < -1) window.scrollBy(0, delta);
        }
      }
      if (same) return;
      currentHash = hash;
      currentPage = page;
      if (pageChange) {
        for (const section of document.querySelectorAll('main > section')) {
          section.hidden = section.id !== (spatial ? 'components' : page);
        }
        sidebar.hidden = spatial;
        $('#spatial-guide').hidden = !spatial;
        $('#category-title').hidden = spatial;
        $('h1').textContent = titles[page][0];
        $('#subtitle').textContent = titles[page][1];
      }
      document.title = (page === 'components' ? label + ' · ' : '') + titles[page][0] + ' · Aether UI';
      if (!components.hidden) {
        $('#category-title').textContent = label;
        $('#mobile-category').textContent = label;
        $('#count').textContent = `${matches.length} 个${spatial ? '示例' : '组件'}`;
        $('#empty').hidden = matches.length !== 0;
        pager.hidden = pages < 2;
        if (!pager.hidden) {
          pager.dataset.aePages = pages;
          pager.dataset.aePage = current;
        }
      }
      results.classList.toggle('ae-enter-stagger', !instant);
      render(components.hidden ? [] : visible);
      if (pageChange && !first && !instant && !reducedMotion.matches && !document.hidden) {
        Aether.motion.enter(intro, 'rise', {duration: 175, distance: 5});
        // Components and Spatial reuse the same grid with different columns.
        // Reveal its new layout only after the sidebar has moved into place.
        if (!components.hidden) Aether.motion.enter(components, 'fade', {duration: 140});
      }
    }, pageChange);
    markCurrent(pageLinks, '#' + page);
    markCurrent(categories.children, term ? null : '#components/' + group[0]);
    if (categoryToggle?.getAttribute('aria-expanded') === 'true') categoryToggle.setAttribute('aria-expanded', 'false');
  }

  // The narrow-screen menu floats over the catalog instead of pushing it down.
  categoryToggle?.addEventListener('click', () => {
    if (categoryToggle.getAttribute('aria-expanded') !== 'true') return;
    const box = sidebar.getBoundingClientRect();
    let room = innerHeight - box.bottom - 14;
    if (room < 150) {
      const delta = box.top - parseFloat(getComputedStyle(sidebar).top);
      if (delta > 0) window.scrollBy(0, delta);
      room += Math.max(0, delta);
    }
    sidebar.style.setProperty('--catalog-room', Math.max(48, room) + 'px');
  });
  function dismissCategories(event) {
    if (categoryToggle?.getAttribute('aria-expanded') === 'true' && !sidebar.contains(event.target)) {
      categoryToggle.setAttribute('aria-expanded', 'false');
    }
  }
  document.addEventListener('pointerdown', dismissCategories);
  document.addEventListener('focusin', dismissCategories);

  function go(hash, {replace = false, instant = false} = {}) {
    if (hash !== location.hash) history[replace ? 'replaceState' : 'pushState'](history.state, '', hash);
    navigate({instant});
  }
  window.addEventListener('hashchange', () => {
    applyAppearance();
    navigate();
  });
  for (const nav of [$('body > header nav'), categories]) {
    nav.addEventListener('click', event => {
      const link = event.target.closest('a[href^="#"]');
      if (!link || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
      event.preventDefault();
      go(link.hash);
    });
  }
  function search(page) {
    const [route, previousSearch] = location.hash.split('?');
    const base = route.split('/')[0] === '#components' ? route : '#components';
    const params = new URLSearchParams();
    if (query.value) params.set('q', query.value);
    if (page > 1) params.set('page', page);
    go(base + (params.size ? '?' + params : ''), {replace: previousSearch != null && page == null, instant: page == null});
  }
  pager.addEventListener('change', () => search(Number(pager.dataset.aePage)));
  query.addEventListener('input', event => { if (!event.isComposing) search(); });
  query.addEventListener('compositionend', () => search());
  $('#empty button').addEventListener('click', () => {
    query.value = '';
    search();
    query.focus();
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

  const radiusOptions = { default: '大圆角', subtle: '小圆角', none: '无圆角' };
  function localRadius(select, target) {
    select.addEventListener('change', () => {
      if (select.value) target.dataset.aeRadius = select.value;
      else delete target.dataset.aeRadius;
    });
  }
  for (const [initial, label] of Object.entries(radiusOptions)) {
    const example = document.createElement('article');
    const options = '<option value="">跟随全局</option>' + Object.entries(radiusOptions).map(([value, name]) =>
      `<option value="${value}" ${value === initial ? 'selected' : ''}>${name}</option>`).join('');
    example.innerHTML = `
      <div class="ae-card ae-tint-mist" data-ae-container="on" data-ae-radius="${initial}" style="display:flex;align-items:center;justify-content:space-between;gap:12px;flex-wrap:wrap">
        <strong>专注计划</strong>
        <button class="ae-btn ae-btn-primary" data-ae-radius="${initial}" type="button" onclick="Aether.toast('计划已保存')">保存</button>
      </div>
      <div>
        <label>卡片<select class="ae-select" aria-label="${label}组卡片圆角">${options}</select></label>
        <label>按钮<select class="ae-select" aria-label="${label}组按钮圆角">${options}</select></label>
      </div>
      <button class="ae-btn ae-tint-mist" data-ae-open="snippet" aria-label="查看${label}组代码">查看代码</button>`;
    const card = example.querySelector('.ae-card');
    const [outer, inner] = example.querySelectorAll('select');
    localRadius(outer, card);
    localRadius(inner, card.querySelector('button'));
    snippet(example.lastElementChild, '逐元素圆角 · Radius', () => card.outerHTML);
    $('#radii').append(example);
  }

  function palette() {
    const colors = {primary: '主色', soft: '浅底', surface: '表面', bg: '背景', text: '正文', muted: '次要文字',
      mist: '雾蓝', iris: '鸢尾紫', peach: '淡桃', mint: '薄荷', dataBlue: '数据蓝', dataRose: '数据粉', dataTeal: '数据青', dataSlate: '数据石墨'};
    const tokens = getComputedStyle(root);
    $('#palette').replaceChildren();
    for (const [key, name] of Object.entries(colors)) {
      const token = '--ae-' + key.replace(/[A-Z]/g, character => '-' + character.toLowerCase());
      const swatch = document.createElement('div');
      swatch.className = 'ae-card swatch ae-tint-mist';
      swatch.dataset.aeContainer = 'on';
      swatch.innerHTML = `<i class="ae-radius-control" style="background:var(${token})"></i><div>${name} · ${tokens.getPropertyValue(token).trim()}<br><code>${token}</code></div>`;
      $('#palette').append(swatch);
    }
  }
  $('#theme').addEventListener('click', () => {
    const dark = root.dataset.aeTheme !== 'dark';
    root.dataset.aeTheme = dark ? 'dark' : 'light';
    $('#theme').title = dark ? '切换至浅色模式' : '切换至深色模式';
    $('#theme').setAttribute('aria-label', $('#theme').title);
    palette();
    pulseLink();
  });
  $('#density').addEventListener('change', event => root.dataset.aeDensity = event.target.value);
  $('#palette-select').value = root.dataset.aePalette || 'default';
  $('#palette-select').addEventListener('change', event => {
    root.dataset.aePalette = event.target.value;
    palette();
    pulseLink();
  });
  const surfaceModes = ['solid', 'mica', 'frosted', 'ultra'];
  if (!surfaceModes.includes(root.dataset.aeSurface)) root.dataset.aeSurface = 'frosted';
  $('#surface-select').value = root.dataset.aeSurface;
  $('#surface-select').addEventListener('change', event => {
    root.dataset.aeSurface = event.target.value;
  });
  const localSurface = $('#transparency-local-sample');
  const surfaceOverride = $('#surface-override');
  surfaceOverride.value = localSurface.dataset.aeSurface || '';
  surfaceOverride.addEventListener('change', event => {
    if (event.target.value) localSurface.dataset.aeSurface = event.target.value;
    else delete localSurface.dataset.aeSurface;
  });
  const transparencyLabels = {mica: '默认 · 云母', frosted: '半透明磨砂', ultra: '超高透明磨砂'};
  let selectedTransparency = ['mica', 'frosted', 'ultra'].includes(root.dataset.aeTransparency)
    ? root.dataset.aeTransparency : 'mica';
  function setTransparency(level) {
    selectedTransparency = level;
    root.dataset.aeTransparency = level;
    document.querySelectorAll('[data-transparency-level]').forEach(button => {
      button.setAttribute('aria-pressed', button.dataset.transparencyLevel === level);
    });
    $('#transparency-value').textContent = transparencyLabels[level];
    $('#opaque').checked = false;
    pulseLink();
  }
  const reducedTransparency = root.dataset.aeTransparency === 'reduced';
  document.querySelectorAll('[data-transparency-level]').forEach(button => {
    button.setAttribute('aria-pressed', button.dataset.transparencyLevel === selectedTransparency);
    button.addEventListener('click', () => setTransparency(button.dataset.transparencyLevel));
  });
  $('#transparency-value').textContent = `${reducedTransparency ? '实色回退 · ' : ''}${transparencyLabels[selectedTransparency]}`;
  $('#opaque').checked = reducedTransparency;
  $('#transparency-override').addEventListener('change', event => {
    $('#transparency-local-sample').dataset.aeTransparency = event.target.value;
  });
  $('#opaque').addEventListener('change', event => {
    root.dataset.aeTransparency = event.target.checked ? 'reduced' : selectedTransparency;
    pulseLink();
  });
  function pulseLink() {
    const {aeTheme, aePalette, aeRadius} = root.dataset;
    const params = new URLSearchParams();
    if (aeTheme === 'dark') params.set('theme', aeTheme);
    if (aePalette && aePalette !== 'default') params.set('palette', aePalette);
    if (aeRadius && aeRadius !== 'default') params.set('radius', aeRadius);
    for (const link of document.querySelectorAll('a[href]')) {
      const path = new URL(link.href, location.href).pathname;
      if (path.endsWith('/qt/index.html')) {
        link.setAttribute('href', 'qt/index.html' + (aeTheme === 'dark' ? '?theme=dark' : ''));
      }
      if (/\/examples\/(?:dashboard|landing|settings|monitoring)\.html$/.test(path)) {
        link.search = params.toString();
      }
    }
  }
  pulseLink();

  navigate();
  palette();
  Aether.enhance($('#radii'));
})();
