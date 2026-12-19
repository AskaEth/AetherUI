(() => {
  'use strict';
  const byId = id => document.getElementById(id);
  const settings = document.documentElement.dataset;
  const duration = Number(settings.duration) * 60;
  const goal = Number(settings.goal);
  const date = new Date();
  const today = date.toLocaleDateString('zh-CN');
  const key = 'aether.flow.workspace';
  const data = {
    tasks: [
      { name: '整理访谈笔记', done: false },
      { name: '绘制首页线框图', done: false },
      { name: '复核本周排期', done: false },
      { name: '归档调研资料', done: true }
    ],
    day: today,
    minutes: 75,
    end: 0,
    left: 0,
    total: 0
  };
  try {
    const saved = JSON.parse(localStorage.getItem(key));
    if (Array.isArray(saved?.tasks)) {
      data.tasks = saved.tasks;
      if (saved.day === today) Object.assign(data, saved);
    }
  } catch {}
  function save() {
    try { localStorage.setItem(key, JSON.stringify(data)); }
    catch { byId('storage').textContent = '浏览器已限制保存，任务和计时仅在当前页面有效。'; }
  }
  byId('date').textContent = date.toLocaleDateString('zh-CN', { month: 'long', day: 'numeric', weekday: 'long' });

  function showTasks() {
    const list = byId('list');
    list.replaceChildren();
    data.tasks.forEach(task => {
      const row = document.createElement('li');
      const label = document.createElement('label');
      const check = document.createElement('input');
      check.type = 'checkbox';
      check.className = 'ae-check';
      check.checked = task.done;
      check.addEventListener('change', () => {
        task.done = check.checked;
        updateCount();
        save();
      });
      const title = document.createElement('span');
      title.textContent = task.name;
      label.append(check, title);
      row.append(label);
      list.append(row);
    });
    if (!data.tasks.length) {
      const empty = document.createElement('li');
      empty.textContent = '清单已清空，添加一件想做的事吧。';
      list.append(empty);
    }
    updateCount();
  }
  function updateCount() {
    const done = data.tasks.filter(task => task.done).length;
    byId('count').textContent = `已完成 ${done} / ${data.tasks.length}`;
    byId('clear').disabled = done === 0;
  }
  byId('task-form').addEventListener('submit', event => {
    event.preventDefault();
    data.tasks.unshift({ name: byId('task').value.trim(), done: false });
    showTasks();
    save();
    byId('new-task').close();
    Aether.toast('已加入任务清单');
  });
  byId('new-task').addEventListener('close', () => byId('task-form').reset());
  byId('clear').addEventListener('click', () => {
    data.tasks = data.tasks.filter(task => !task.done);
    showTasks();
    save();
    Aether.toast('已清除完成的任务');
  });

  function showStats() {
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
      bar.style.height = `${144 * minutes / Math.max(...days)}px`;
      const label = i === 6 ? '今天' : `${day.getMonth() + 1}/${day.getDate()}`;
      item.setAttribute('role', 'img');
      item.setAttribute('aria-label', `${label}专注 ${minutes} 分钟`);
      item.append(String(minutes), bar, label);
      byId('trend').append(item);
    });
  }

  const remaining = () => Math.max(0, Math.ceil((data.end - Date.now()) / 1000));
  function reset() {
    data.end = data.left = data.total = 0;
    save();
    render();
  }
  let tick;
  function render() {
    clearTimeout(tick);
    const seconds = data.end ? remaining() : data.left || duration;
    if (seconds === 0) {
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
    if (data.end) {
      if (!remaining()) return render();
      data.left = remaining();
      data.end = 0;
    } else {
      data.total = data.total || duration;
      data.end = Date.now() + (data.left || duration) * 1000;
      data.left = 0;
    }
    save();
    render();
  });
  byId('reset').addEventListener('click', reset);
  showTasks();
  showStats();
  render();
})();
