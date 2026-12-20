(() => {
  'use strict';
  const byId = id => document.getElementById(id);
  const settings = document.documentElement.dataset;
  const duration = () => Number(settings.duration) * 60;
  const date = new Date();
  const today = date.toLocaleDateString('zh-CN');
  const taskKey = 'aether.flow.tasks';
  const timerKey = 'aether.flow.timer';
  let localOnly = false;
  function read(key) {
    if (localOnly) return null;
    try { return JSON.parse(localStorage.getItem(key)); } catch { return null; }
  }
  function save(key, value) {
    try { localStorage.setItem(key, JSON.stringify(value)); }
    catch {
      localOnly = true;
      byId('storage').textContent = '浏览器已限制保存，任务和计时仅在当前页面有效。';
    }
  }
  // 分开保存，避免后台计时结束时覆盖其他窗口的任务。
  const legacy = read('aether.flow.workspace');
  let tasks = read(taskKey) ?? legacy?.tasks ?? [
    { name: '整理访谈笔记', done: false },
    { name: '绘制首页线框图', done: false },
    { name: '复核本周排期', done: false },
    { name: '归档调研资料', done: true }
  ];
  const saved = read(timerKey) ?? legacy;
  const data = { day: today, minutes: 75, end: 0, left: 0, total: 0 };
  if (saved?.day === today) {
    for (const name of Object.keys(data)) data[name] = saved[name];
  }
  byId('date').textContent = date.toLocaleDateString('zh-CN', { month: 'long', day: 'numeric', weekday: 'long' });

  function showTasks() {
    const list = byId('list');
    list.replaceChildren();
    tasks.forEach((task, index) => {
      const row = document.createElement('li');
      row.className = 'ae-list-item';
      const id = `task-${index}`;
      const check = document.createElement('input');
      check.type = 'checkbox';
      check.className = 'ae-check';
      check.id = id;
      check.checked = task.done;
      check.addEventListener('change', () => {
        task.done = check.checked;
        updateCount();
        save(taskKey, tasks);
      });
      const label = document.createElement('label');
      label.className = 'ae-list-item-body';
      label.htmlFor = id;
      const title = document.createElement('span');
      title.className = 'ae-list-item-title';
      title.textContent = task.name;
      label.append(title);
      row.append(check, label);
      list.append(row);
    });
    list.hidden = !tasks.length;
    byId('list-empty').hidden = tasks.length > 0;
    updateCount();
  }
  function updateCount() {
    const done = tasks.filter(task => task.done).length;
    byId('count').textContent = `已完成 ${done} / ${tasks.length}`;
    byId('clear').disabled = done === 0;
  }
  byId('task-form').addEventListener('submit', event => {
    event.preventDefault();
    tasks.unshift({ name: byId('task').value.trim(), done: false });
    showTasks();
    save(taskKey, tasks);
    byId('new-task').close();
    Aether.toast('已加入任务清单');
  });
  byId('new-task').addEventListener('close', () => byId('task-form').reset());
  byId('clear').addEventListener('click', () => {
    tasks = tasks.filter(task => !task.done);
    showTasks();
    save(taskKey, tasks);
    Aether.toast('已清除完成的任务');
  });

  function showStats() {
    const goal = Number(settings.goal);
    byId('minutes').textContent = data.minutes;
    byId('progress').max = goal;
    byId('progress').value = data.minutes;
    byId('remaining').textContent = data.minutes >= goal ? '今天的目标已达成！' : `距离目标还有 ${goal - data.minutes} 分钟`;
    const days = [60, 105, 45, 90, 135, 120, data.minutes];
    byId('trend').replaceChildren();
    days.forEach((minutes, i) => {
      const day = new Date(date);
      day.setDate(day.getDate() + i - 6);
      const item = document.createElement('div');
      const bar = document.createElement('i');
      bar.className = 'ae-radius-micro';
      bar.style.height = `${144 * minutes / Math.max(...days)}px`;
      const label = i === 6 ? '今天' : `${day.getMonth() + 1}/${day.getDate()}`;
      item.setAttribute('role', 'img');
      item.setAttribute('aria-label', `${label}专注 ${minutes} 分钟`);
      item.append(String(minutes), bar, label);
      byId('trend').append(item);
    });
  }

  const remaining = () => Math.max(0, Math.ceil((data.end - Date.now()) / 1000));
  function syncTimer() {
    const current = read(timerKey);
    if (current?.day !== today || Object.keys(data).every(name => data[name] === current[name])) return false;
    Object.assign(data, current);
    showStats();
    return true;
  }
  function reset() {
    data.end = data.left = data.total = 0;
    save(timerKey, data);
    render();
  }
  let tick;
  function render() {
    clearTimeout(tick);
    const seconds = data.end ? remaining() : data.left || duration();
    if (seconds === 0) {
      // 后台页的 storage 事件可能延迟，结算前核对当前计时段。
      if (syncTimer()) return render();
      data.minutes += data.total / 60;
      showStats();
      reset();
      byId('state').textContent = '本段完成';
      if (settings.notice === '1') Aether.toast('完成一段专注，起来走走吧。');
      return;
    }
    const pad = n => String(n).padStart(2, '0');
    byId('timer').textContent = `${pad(Math.floor(seconds / 60))}:${pad(seconds % 60)}`;
    byId('reset').disabled = !data.total;
    byId('start').textContent = data.end ? '暂停' : data.left ? '继续专注' : '开始专注';
    byId('state').textContent = data.end ? '专注中' : data.left ? '已暂停' : '准备开始';
    if (data.end) tick = setTimeout(render, 500);
  }
  byId('start').addEventListener('click', () => {
    if (syncTimer()) return render();
    if (data.end) {
      const left = remaining();
      if (!left) return render();
      data.left = left;
      data.end = 0;
    } else {
      data.total = data.total || duration();
      data.end = Date.now() + (data.left || duration()) * 1000;
      data.left = 0;
    }
    save(timerKey, data);
    render();
  });
  byId('reset').addEventListener('click', () => {
    if (syncTimer()) render();
    else reset();
  });
  function syncTasks() {
    tasks = read(taskKey) ?? tasks;
    showTasks();
  }
  window.addEventListener('storage', event => {
    if (event.key === taskKey) syncTasks();
    if (event.key === timerKey && syncTimer()) render();
  });
  window.addEventListener('flow:preferences', () => {
    showStats();
    if (!data.total) render();
  });
  window.addEventListener('pageshow', event => {
    if (!event.persisted) return;
    syncTasks();
    syncTimer();
    showStats();
    render();
  });
  showTasks();
  showStats();
  render();
})();
