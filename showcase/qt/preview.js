// Aether UI · Qt gallery
(() => {
  'use strict';
  const scenes = [
    ['controls', '基础控件', '专注计时器下方，按钮、开关、滑块和进度条共享同一套柔彩表面。'],
    ['materials', '材质与色彩', '透过磨砂玻璃观察背景的模糊与透色，再对照五套主题色卡。'],
    ['dashboard', '工作区概览', '详情页头、指标卡与迷你趋势图组合成一周的专注报告。'],
    ['inspector', '属性侧栏', '侧栏内的表单独立滚动，标题与折叠按钮保持可见。'],
    ['charts', '图表与代码', '折线对比接口响应时间，缺测处留空。下方展示带行号的代码。'],
    ['bars', '柱状图与表格', '柱状图显示任务增减，选中的时间点在图表和表格中同时高亮。'],
    ['table', '数据与状态', '任务记录支持列排序和分页。选择一行时，下方列表也会定位到对应的任务。'],
    ['desktop', '桌面工作区', '项目树与文件预览并排显示，拖动分隔条可调整两侧宽度。'],
    ['commands', '命令面板', '输入关键词查找命令，用键盘展开目录、固定预览或还原分栏。'],
    ['form', '表单输入', '任务名称、备注和时长组成一张表单，数字输入框与滑块同步调整。'],
    ['selection', '选择控件', '用下拉框选择分类，单选按钮标注优先级，三态复选框管理重复日期。'],
    ['calendar', '计划与筛选', '展开月历选择日期，标签与时间选择器保留在原位。'],
    ['files', '输入与文件', '同一页可选取颜色、录入快捷键、拖入本地文件和编辑路径列表。'],
    ['feedback', '状态反馈', '状态徽标与行内提示常驻页面。短时通知出现在窗口右下角。'],
    ['motion', '页面动效', '在原生画廊中重放三种动效，或打开“减少动效”直接切页。'],
    ['media', '媒体播放', 'Aether.Media 支持视频与音频播放，可切换字幕、倍速和全屏。']
  ];
  const $ = selector => document.querySelector(selector);
  const dialog = $('dialog');
  const viewport = $('.viewport');
  const reduced = matchMedia('(prefers-reduced-motion: reduce)');
  const pad = n => String(n).padStart(2, '0');
  const thumb = (name, mode) => 'images/thumbs/' + name + '-' + mode + '.webp';
  let index = 0;
  let mode;
  const tiles = scenes.map(([id, name], i) => {
    const button = document.createElement('button');
    button.className = 'tile';
    const img = new Image(400, 309);
    img.alt = '';
    img.loading = 'lazy';
    const count = document.createElement('span');
    count.textContent = pad(i + 1);
    button.append(img, count, name);
    button.onclick = () => {
      show(i, mode);
      $('#expand-shot').focus({preventScroll: true});
      window.scrollTo({top: 0, behavior: reduced.matches ? 'instant' : 'smooth'});
    };
    $('#grid').append(button);
    return button;
  });
  $('.total').textContent = scenes.length;

  function zoom(full) {
    viewport.classList.toggle('full', full);
    $('#zoom').textContent = full ? '适应' : '原图';
    $('#zoom').setAttribute('aria-pressed', String(full));
    viewport.scrollTop = 0;
    viewport.scrollLeft = full ? (viewport.scrollWidth - viewport.clientWidth) / 2 : 0;
  }
  function updateDetail() {
    $('#detail').src = $('#photo').src;
    $('#detail').alt = $('#photo').alt;
    $('#viewer-title').textContent = scenes[index][1];
    zoom(false);
  }
  function show(i, theme, save = true) {
    index = (i + scenes.length) % scenes.length;
    const [id, name, description] = scenes[index];
    const dark = theme === 'dark';
    if (mode !== theme) {
      mode = theme;
      document.documentElement.dataset.aeTheme = mode;
      document.querySelectorAll('[data-mode]').forEach(button =>
        button.setAttribute('aria-pressed', String(button.dataset.mode === mode)));
      document.querySelectorAll('[data-sync]').forEach(link => { link.search = dark ? 'theme=dark' : ''; });
      tiles.forEach((tile, j) => { tile.firstChild.src = thumb(scenes[j][0], mode); });
    }
    tiles.forEach((tile, j) => {
      if (j === index) tile.setAttribute('aria-current', 'true');
      else tile.removeAttribute('aria-current');
    });
    $('#name').textContent = name;
    $('#description').textContent = description;
    $('#number').textContent = pad(index + 1);
    $('.line').style.setProperty('--position', (index + 1) / scenes.length * 100 + '%');
    const photo = $('#photo');
    photo.alt = 'Qt ' + name + (dark ? '，深色主题' : '，浅色主题');
    $('#expand-shot').setAttribute('aria-label', '放大查看 ' + photo.alt);
    photo.src = 'images/' + id + '-' + theme + '.webp';
    if (dialog.open) updateDetail();
    if (save) {
      history.replaceState(null, '', '#' + id + '/' + mode);
      if (!reduced.matches && !dialog.open) {
        photo.getAnimations().forEach(animation => animation.cancel());
        photo.animate([{opacity: .5, transform: 'translateY(4px)'}, {opacity: 1, transform: 'none'}], {duration: 220, easing: 'ease-out'});
      }
    }
  }
  function fromUrl() {
    const [id, theme] = location.hash.slice(1).split('/');
    const preferred = theme || new URLSearchParams(location.search).get('theme');
    show(Math.max(0, scenes.findIndex(scene => scene[0] === id)), preferred === 'dark' ? 'dark' : 'light', false);
  }
  window.addEventListener('hashchange', fromUrl);
  document.querySelectorAll('[data-mode]').forEach(button => {
    button.onclick = () => show(index, button.dataset.mode);
  });
  document.querySelectorAll('[data-step]').forEach(button => {
    button.onclick = () => show(index + Number(button.dataset.step), mode);
  });
  $('#expand-shot').onclick = () => {
    updateDetail();
    dialog.showModal();
  };
  $('#zoom').onclick = $('#detail').onclick = () => zoom(!viewport.classList.contains('full'));
  $('#dismiss').onclick = () => dialog.close();
  dialog.onclick = event => { if ([dialog, viewport].includes(event.target)) dialog.close(); };
  document.addEventListener('keydown', event => {
    if (event.altKey || event.ctrlKey || event.metaKey || event.shiftKey) return;
    if (dialog.open && viewport.classList.contains('full') && event.target === viewport) return;
    if (event.key === 'ArrowLeft' || event.key === 'ArrowRight') {
      if (!dialog.open && $('.stage').getBoundingClientRect().bottom < 80) return;
      event.preventDefault();
      show(index + (event.key === 'ArrowLeft' ? -1 : 1), mode);
    }
  });
  fromUrl();
})();
