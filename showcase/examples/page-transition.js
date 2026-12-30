(() => {
  'use strict';

  const ROUTES = ['overview', 'deployments', 'activity', 'reports', 'broken'];
  const $ = id => document.getElementById(id);

  function el(tag, className, text) {
    const node = document.createElement(tag);
    if (className) node.className = className;
    if (text != null) node.textContent = text;
    return node;
  }

  function wait(ms, signal) {
    return new Promise((resolve, reject) => {
      if (signal && signal.aborted) {
        reject(new Error('aborted'));
        return;
      }
      let timer = 0;
      function cleanup() {
        if (signal) signal.removeEventListener('abort', abort);
      }
      function abort() {
        window.clearTimeout(timer);
        cleanup();
        reject(new Error('aborted'));
      }
      timer = window.setTimeout(() => {
        cleanup();
        resolve();
      }, ms);
      if (signal) signal.addEventListener('abort', abort, { once: true });
    });
  }

  function stat(label, value, meta) {
    const card = el('article', 'ae-stat ae-tint-mist');
    const header = el('div', 'ae-stat-header');
    header.append(el('span', 'ae-stat-label', label), el('span', 'ae-stat-trend ae-success', '+'));
    card.append(header, el('strong', 'ae-stat-value', value), el('p', 'ae-stat-meta', meta));
    return card;
  }

  function buildRoute(route) {
    const page = el('article', 'pt-page');
    page.dataset.route = route;
    if (route === 'overview') {
      page.append(
        el('h1', '', '控制台概览'),
        el('p', '', '这是路由 overview 的视图。顶栏、侧栏与日志属于常驻外壳，位于过渡容器之外，在页面切换期间不会被销毁或重绘。')
      );
      const grid = el('div', 'pt-grid');
      grid.append(
        stat('活跃部署', '24', '本周新增 3 个环境'),
        stat('请求速率', '1,280 /s', '近 1 小时平均'),
        stat('P95 延迟', '148 ms', '三条主要接口')
      );
      page.append(grid);
      const list = el('ul', 'ae-list');
      [
        ['路由切换时序', '旧视图退出 → 等待完成 → render → 新视图进入'],
        ['常驻外壳', '顶栏、侧栏、状态栏与日志都在 #view 容器之外'],
        ['错误与取消', 'render 抛错或取消后容器保持干净，不留下残留节点']
      ].forEach(([title, meta]) => {
        const item = el('li');
        const row = el('div', 'ae-list-item');
        const body = el('span', 'ae-list-item-body');
        body.append(el('span', 'ae-list-item-title', title), el('span', 'ae-list-item-meta', meta));
        row.append(body);
        item.append(row);
        list.append(item);
      });
      page.append(list);
    } else if (route === 'deployments') {
      page.append(
        el('h1', '', '发布记录'),
        el('p', '', '这是路由 deployments 的视图。每次进入都会重新调用 render 构建新节点，并模拟一次异步数据加载。')
      );
      const scroll = el('div', 'ae-data-scroll');
      scroll.tabIndex = 0;
      scroll.setAttribute('role', 'region');
      scroll.setAttribute('aria-label', '发布记录表格');
      const table = el('table', 'ae-table');
      const caption = table.createCaption();
      caption.textContent = '最近四次部署：应用、版本、环境与状态';
      const head = table.createTHead().insertRow();
      ['应用', '版本', '环境', '状态'].forEach(label => {
        const th = el('th', '', label);
        th.scope = 'col';
        head.append(th);
      });
      const body = table.createTBody();
      [
        ['Aether Web', '0.1.6', '生产', '已发布', 'ae-success'],
        ['Aether Studio', '0.4.0', '预发', '待审核', 'ae-warning'],
        ['Aether Music', '0.3.2', '生产', '已发布', 'ae-success'],
        ['Aether Gallery', '0.2.5', '测试', '失败', 'ae-danger']
      ].forEach(([name, version, env, status, tone]) => {
        const row = body.insertRow();
        const th = el('th', '', name);
        th.scope = 'row';
        row.append(th, el('td', '', version), el('td', '', env));
        const cell = el('td');
        cell.append(el('span', 'ae-badge ' + tone, status));
        row.append(cell);
      });
      scroll.append(table);
      page.append(scroll);
    } else if (route === 'activity') {
      page.append(
        el('h1', '', '最近活动'),
        el('p', '', '这是路由 activity 的视图。点击侧栏链接快速连续切换时，只有最后一次 go 调用的结果会被挂载。')
      );
      const list = el('ul', 'ae-list');
      [
        ['Aether Web 0.1.6 已发布', '2 分钟前 · 生产'],
        ['Aether Studio 0.4.0 等待审核', '18 分钟前 · 预发'],
        ['Aether Gallery 构建失败', '1 小时前 · 测试'],
        ['偏好设置已更新', '今天 09:20']
      ].forEach(([title, meta]) => {
        const item = el('li');
        const row = el('div', 'ae-list-item');
        const body = el('span', 'ae-list-item-body');
        body.append(el('span', 'ae-list-item-title', title), el('span', 'ae-list-item-meta', meta));
        row.append(body);
        item.append(row);
        list.append(item);
      });
      page.append(list);
    } else if (route === 'reports') {
      page.append(
        el('h1', '', '年度报告'),
        el('p', '', '这是路由 reports 的视图，加载时间略长，便于在 render 进行中尝试取消或再次切换。滚动处理默认为 top：新视图挂载完成后回到页面顶部。')
      );
      ['请求量', '延迟分布', '错误预算'].forEach((label, index) => {
        const block = el('div', 'ae-card', '');
        block.append(el('h2', '', label), el('p', '', '示例报告段落 ' + (index + 1) + '：此处内容用于撑开页面高度，验证切换后滚动位置回到顶部以及焦点落在新视图标题上。'));
        const bar = el('div', 'pt-bar');
        const track = el('div', 'pt-bar-track');
        const fill = el('span');
        fill.style.setProperty('--pt-value', (42 + index * 17) + '%');
        track.append(fill);
        bar.append(track);
        block.append(bar);
        page.append(block);
      });
      for (let index = 0; index < 4; index += 1) {
        page.append(el('p', '', '补充说明 ' + (index + 1) + '：报告内容按宿主路由渲染，编排器不读取也不修改任何路由状态。'));
      }
    }
    return page;
  }

  function init() {
    const view = $('view');
    const logList = $('log');
    const errorPanel = $('error-panel');
    const errorText = $('error-text');
    const routeBadge = $('route-badge');
    const busyState = $('busy-state');
    const busyAttr = $('busy-attr');
    const skipMotion = $('skip-motion');
    let requestedRoute = null;

    function log(message) {
      const item = el('li');
      const now = new Date();
      const stamp = el('time', '', now.toLocaleTimeString('zh-CN', { hour12: false }) + '.' + String(now.getMilliseconds()).padStart(3, '0'));
      item.append(stamp, el('span', '', message));
      logList.append(item);
      while (logList.childElementCount > 90) logList.firstElementChild.remove();
      logList.scrollTop = logList.scrollHeight;
    }

    function clearError() {
      errorPanel.hidden = true;
      errorText.textContent = '';
    }

    function showError(route, error) {
      errorText.textContent = '路由 ' + route + ' 渲染失败：' + error.message + '。旧视图已清理，容器保持为空，未留下半透明或残留节点。';
      errorPanel.hidden = false;
      busyState.textContent = '错误';
    }

    function parseHash() {
      const raw = location.hash.replace(/^#\/?/, '');
      return ROUTES.includes(raw) ? raw : null;
    }

    function setCurrentNav(route) {
      document.querySelectorAll('[data-route]').forEach(link => {
        if (link.dataset.route === route) link.setAttribute('aria-current', 'page');
        else link.removeAttribute('aria-current');
      });
    }

    function syncHash(route) {
      const target = '#' + route;
      if (location.hash === target) return;
      try {
        history.replaceState(null, '', target);
      } catch (error) {
        location.hash = route;
      }
    }

    const controller = Aether.transition.mount(view, {
      enter: 'rise',
      exit: 'fade',
      focus: true,
      scroll: 'top',
      keepAlive: true
    });

    const busyObserver = new MutationObserver(() => {
      busyAttr.textContent = view.getAttribute('aria-busy') || '无';
    });
    busyObserver.observe(view, { attributes: true, attributeFilter: ['aria-busy'] });
    busyAttr.textContent = view.getAttribute('aria-busy') || '无';

    function renderRoute(route, context) {
      log('render(' + route + ') 开始 · signal=' + (context.signal ? 'AbortSignal' : 'none'));
      if (context.signal) {
        context.signal.addEventListener('abort', () => {
          log('AbortSignal 触发：陈旧 render(' + route + ') 的结果不会挂载');
        }, { once: true });
      }
      const delay = route === 'broken' ? 140 : route === 'reports' ? 360 : 280;
      return wait(delay, context.signal).then(() => {
        if (route === 'broken') throw new Error('模拟数据加载失败（reports.json 不可用）');
        log('render(' + route + ') 完成，返回新视图节点');
        return buildRoute(route);
      });
    }

    function callbacksFor(route) {
      return {
        onBeforeLeave: context => {
          busyState.textContent = '切换中…';
          log('onBeforeLeave(' + route + ') previous=' + (context.previous?.dataset.route || 'none'));
        },
        onAfterLeave: context => {
          log('onAfterLeave(' + route + ') previous=' + (context.previous?.dataset.route || 'none'));
        },
        onBeforeEnter: context => {
          log('onBeforeEnter(' + route + ') view=' + (context.view?.dataset.route || 'none'));
        },
        onAfterEnter: () => {
          busyState.textContent = '空闲';
          const active = document.activeElement;
          log('onAfterEnter(' + route + ') focus=' + (active ? active.tagName + (active.getAttribute('tabindex') === '-1' ? '[tabindex=-1]' : '') : 'none'));
        },
        onError: error => {
          log('onError(' + route + ') ' + error.message);
          showError(route, error);
        }
      };
    }

    function start(route, { sync = false } = {}) {
      if (!ROUTES.includes(route)) route = 'overview';
      requestedRoute = route;
      clearError();
      setCurrentNav(route);
      routeBadge.textContent = route;
      if (sync) syncHash(route);
      log('go(' + route + ') 调用');
      const options = callbacksFor(route);
      options.motion = skipMotion.checked ? false : true;
      return controller.go(context => renderRoute(route, context), options).then(outcome => {
        if (outcome.status === 'cancelled') {
          log('go(' + route + ') 返回 cancelled（' + outcome.reason + '）');
          if (outcome.reason !== 'superseded' && errorPanel.hidden) busyState.textContent = '已取消';
        } else {
          log('go(' + route + ') 返回 completed');
        }
      }).catch(error => {
        if (/aborted/i.test(error.message)) return;
        log('go(' + route + ') rejected：' + error.message);
      });
    }

    function rapid() {
      clearError();
      ['deployments', 'activity', 'overview'].forEach((route, index) => {
        window.setTimeout(() => start(route), index * 180);
      });
      syncHash('overview');
    }

    $('rapid').addEventListener('click', rapid);
    $('cancel').addEventListener('click', () => {
      const cancelled = controller.cancel('user');
      log(cancelled ? 'cancel(user) 已取消进行中的切换' : 'cancel(user)：当前没有进行中的切换');
      if (cancelled) busyState.textContent = '已取消';
    });
    $('clear-log').addEventListener('click', () => { logList.replaceChildren(); });
    $('retry').addEventListener('click', () => {
      syncHash('overview');
      start('overview');
    });
    window.addEventListener('hashchange', () => {
      const route = parseHash();
      if (!route || route === requestedRoute) return;
      start(route);
    });

    const initial = parseHash() || 'overview';
    setCurrentNav(initial);
    routeBadge.textContent = initial;
    if (!parseHash()) {
      try { history.replaceState(null, '', '#' + initial); } catch (error) { /* file:// fallback */ }
    }
    start(initial);

    window.pageTransitionDemo = {
      controller,
      start,
      rapid,
      get requestedRoute() { return requestedRoute; },
      log
    };
  }

  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', init, { once: true });
  else init();
})();
