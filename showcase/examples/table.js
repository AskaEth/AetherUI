(() => {
  'use strict';
  const records = [
    { app: 'Aether Web', version: '0.1.2_b', env: '生产', status: '已发布', tone: 'success', owner: 'Aska', duration: '2 分 14 秒' },
    { app: 'Aether Studio', version: '0.4.0', env: '预发', status: '待审核', tone: 'warning', owner: 'Lin', duration: '3 分 02 秒' },
    { app: 'Aether Docs', version: '0.1.2_b', env: '生产', status: '已发布', tone: 'success', owner: 'Mika', duration: '1 分 48 秒' },
    { app: 'Aether Music', version: '0.3.2', env: '生产', status: '已发布', tone: 'success', owner: 'Aska', duration: '2 分 36 秒' },
    { app: 'Aether Gallery', version: '0.2.5', env: '测试', status: '失败', tone: 'danger', owner: 'Nori', duration: '4 分 10 秒' },
    { app: 'Aether Tokens', version: '0.1.2_b', env: '生产', status: '已发布', tone: 'success', owner: 'Lin', duration: '1 分 12 秒' },
    { app: 'Aether Playground', version: '0.6.0', env: '预发', status: '待审核', tone: 'warning', owner: 'Mika', duration: '2 分 58 秒' },
    { app: 'Aether Docs', version: '0.1.2_b', env: '测试', status: '已发布', tone: 'success', owner: 'Nori', duration: '1 分 55 秒' }
  ];
  const rows = document.getElementById('rows');
  const count = document.getElementById('count');
  const empty = document.getElementById('empty');
  const status = document.getElementById('status');
  const query = document.getElementById('query');

  function cell(text, className) {
    const node = document.createElement('td');
    if (className) node.className = className;
    node.textContent = text;
    return node;
  }

  function visible() {
    const term = query.value.trim().toLowerCase();
    const tone = status.value;
    return records.filter(record => {
      if (tone !== 'all' && record.tone !== tone) return false;
      return !term || `${record.app} ${record.owner}`.toLowerCase().includes(term);
    });
  }

  function render() {
    const list = visible();
    rows.replaceChildren();
    for (const record of list) {
      const row = document.createElement('tr');
      const app = document.createElement('th');
      app.scope = 'row';
      app.textContent = record.app;
      const badge = document.createElement('span');
      badge.className = `ae-badge ae-${record.tone}`;
      badge.textContent = record.status;
      const statusCell = document.createElement('td');
      statusCell.append(badge);
      row.append(app, cell(record.version, 'numeric'), cell(record.env), statusCell, cell(record.owner), cell(record.duration, 'numeric'));
      rows.append(row);
    }
    count.textContent = list.length;
    rows.closest('.ae-data-scroll').hidden = list.length === 0;
    empty.hidden = list.length !== 0;
  }

  status.addEventListener('change', render);
  query.addEventListener('input', render);
  document.getElementById('reset').addEventListener('click', () => {
    status.value = 'all';
    query.value = '';
    render();
    query.focus();
  });
  render();
})();
