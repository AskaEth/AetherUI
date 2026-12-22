(() => {
  'use strict';

  const ROUTES = ['a', 'b', 'c'];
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

  function init() {
    const view = $('view');
    const stage = $('stage');
    const logList = $('log');
    const routeBadge = $('route-badge');
    const busyState = $('busy-state');
    const busyAttr = $('busy-attr');
    const widthInput = $('width');
    const skipMotion = $('skip-motion');
    const keysNode = $('ka-keys');
    const instanceNode = $('ka-instance');
    const mountNode = $('ka-mount');
    const sizeNode = $('ka-size');
    const noteNode = $('ka-note-value');
    const releaseButton = $('release');
    const destroyButton = $('destroy');
    const remountButton = $('remount');

    let controller = null;
    let widgetInstance = null;
    let widgetSequence = 0;
    let requestedRoute = null;
    let observer = null;
    let destroyed = false;

    function log(message) {
      const item = el('li');
      const now = new Date();
      const stamp = el('time', '', now.toLocaleTimeString('zh-CN', { hour12: false }) + '.' + String(now.getMilliseconds()).padStart(3, '0'));
      item.append(stamp, el('span', '', message));
      logList.append(item);
      while (logList.childElementCount > 90) logList.firstElementChild.remove();
      logList.scrollTop = logList.scrollHeight;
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

    function createWidget() {
      const node = el('section', 'ae-card ae-glass ae-tint-mist ka-widget');
      node.setAttribute('data-ae-keep-alive', 'focus-timer');
      node.setAttribute('data-ae-container', 'on');
      node.setAttribute('aria-labelledby', 'ka-widget-title');
      const head = el('div', 'ka-widget-head');
      const title = el('h2', '', '专注计时器');
      title.id = 'ka-widget-title';
      const badge = el('span', 'ae-badge ka-widget-badge', '运行中');
      head.append(title, badge);
      const grid = el('div', 'ka-widget-grid');
      const clock = el('strong', 'ka-widget-clock', '0.0s');
      clock.setAttribute('aria-live', 'off');
      const field = el('label', 'ka-widget-field', '备注（切换路由后应保留）');
      const input = el('input', 'ae-input ka-widget-note');
      input.type = 'text';
      input.placeholder = '输入一些文字再切换路由';
      input.autocomplete = 'off';
      field.append(input);
      const step = el('button', 'ae-btn ae-btn-primary ka-widget-step', '点击 +1');
      step.type = 'button';
      grid.append(clock, field, step);
      const foot = el('div', 'ka-widget-foot');
      const count = el('span', '', '点击次数：0');
      const idTag = el('code', '', 'DOM 实例 #' + (++widgetSequence));
      foot.append(count, idTag);
      node.append(head, grid, foot);

      const started = performance.now();
      let clicks = 0;
      const timer = window.setInterval(() => {
        clock.textContent = ((performance.now() - started) / 1000).toFixed(1) + 's';
      }, 100);
      node.__ka = {
        get clicks() { return clicks; },
        get input() { return input.value; },
        get clock() { return clock.textContent; },
        get released() { return badge.textContent === '已释放'; }
      };
      step.addEventListener('click', () => {
        clicks += 1;
        count.textContent = '点击次数：' + clicks;
      });
      node.addEventListener('aether:keep-alive:release', () => {
        window.clearInterval(timer);
        badge.textContent = '已释放';
        if (widgetInstance === node) widgetInstance = null;
        log('focus-timer 收到 aether:keep-alive:release，已清理内部计时器');
        updateStatus();
      });
      widgetInstance = node;
      return node;
    }

    function attachWidget(host, context) {
      const slot = host.querySelector('[data-ae-keep-alive="focus-timer"]');
      if (!slot) return;
      if (context.keepAlive && context.keepAlive.has('focus-timer')) {
        log('render 检测到 ctx.keepAlive 已有 focus-timer，保留插槽给编排器替换');
        return;
      }
      log('render 未发现已保留的 focus-timer，创建新实例并放入插槽位置');
      slot.replaceWith(createWidget());
    }

    function buildRoute(route, context) {
      const page = el('article', 'pt-page');
      page.dataset.route = route;
      if (route === 'a') {
        page.append(
          el('h1', '', '路由 A · 工作台'),
          el('p', '', '这是路由 A。计时器组件带 data-ae-keep-alive="focus-timer"；离开 A 时它会被原样取出并缓存，而不是随视图销毁。')
        );
        const slot = el('div', 'ka-slot');
        slot.setAttribute('data-ae-keep-alive', 'focus-timer');
        page.append(slot);
        const info = el('div', 'ae-card');
        info.append(
          el('h2', '', '如何在 render 中写插槽'),
          el('p', '', '先用 ctx.keepAlive.has(key) 判断是否有保留实例：有则返回带同 key 的占位节点，编排器会在挂载后把保留实例替换进来；没有则自行创建组件节点。这样不会重复创建计时器或播放器。')
        );
        page.append(info);
        attachWidget(page, context);
      } else if (route === 'b') {
        page.append(
          el('h1', '', '路由 B · 清单'),
          el('p', '', '这是路由 B，顶部多了清单内容，计时器插槽位置也变了：编排器把同一个 DOM 实例移动到新位置的插槽中，其宽度仍然跟随容器，不使用固定尺寸或绝对定位。')
        );
        const list = el('ul', 'ae-list');
        ['状态连续：计时继续走动', '输入值保留：备注内容不变', '节点引用不变：isSameNode 为 true'].forEach(text => {
          const item = el('li');
          const row = el('div', 'ae-list-item');
          const body = el('span', 'ae-list-item-body');
          body.append(el('span', 'ae-list-item-title', text));
          row.append(body);
          item.append(row);
          list.append(item);
        });
        page.append(list);
        const slot = el('div', 'ka-slot');
        slot.setAttribute('data-ae-keep-alive', 'focus-timer');
        page.append(slot);
        page.append(el('p', '', '切换窗口宽度或拖动上方「容器宽度」滑块，可观察到组件宽度随容器变化，窄容器下布局自动折为单列。'));
        attachWidget(page, context);
      } else {
        page.append(
          el('h1', '', '路由 C · 关于（不含计时器）'),
          el('p', '', '路由 C 没有 focus-timer 插槽。离开路由 B 时计时器已进入缓存并脱离文档继续运行；在此页等待几秒再返回 A 或 B，计时与输入内容会从离开时的状态继续。'),
          el('p', '', '缓存中的节点不会被销毁：控制器保留同一个 DOM 实例，仅在下次出现同 key 插槽时重新插入。调用 releaseKeepAlive() 或 destroy() 才会释放缓存并派发释放事件。')
        );
      }
      return page;
    }

    function renderRoute(route, context) {
      log('render(' + route + ') 开始 · 缓存 keys=' + JSON.stringify(context.keepAliveKeys || []));
      if (context.signal) {
        context.signal.addEventListener('abort', () => {
          log('AbortSignal 触发：陈旧 render(' + route + ') 的结果不会挂载');
        }, { once: true });
      }
      return wait(route === 'c' ? 160 : 240, context.signal).then(() => {
        log('render(' + route + ') 完成');
        return buildRoute(route, context);
      });
    }

    function callbacksFor(route) {
      return {
        onBeforeLeave: () => { busyState.textContent = '切换中…'; log('onBeforeLeave(' + route + ')'); },
        onAfterLeave: () => log('onAfterLeave(' + route + ')'),
        onBeforeEnter: context => log('onBeforeEnter(' + route + ') restored=' + context.restored.length),
        onAfterEnter: context => {
          busyState.textContent = '空闲';
          log('onAfterEnter(' + route + ') restored=' + context.restored.length + ' focus=' + (document.activeElement?.tagName || 'none'));
          updateStatus();
        },
        onError: error => {
          log('onError(' + route + ') ' + error.message);
          busyState.textContent = '错误';
        }
      };
    }

    function start(route, { sync = false } = {}) {
      if (!ROUTES.includes(route)) route = 'a';
      if (destroyed || !controller) {
        log('控制器已销毁，请先重新挂载');
        return Promise.resolve(null);
      }
      requestedRoute = route;
      setCurrentNav(route);
      routeBadge.textContent = route;
      if (sync) syncHash(route);
      log('go(' + route + ') 调用');
      const options = callbacksFor(route);
      options.motion = skipMotion.checked ? false : true;
      return controller.go(context => renderRoute(route, context), options).then(outcome => {
        if (outcome.status === 'cancelled') log('go(' + route + ') 返回 cancelled（' + outcome.reason + '）');
        else {
          log('go(' + route + ') 返回 completed');
          if (route !== 'c') {
            log('focus-timer 为同一 DOM 实例：mounted=' + Boolean(widgetInstance && widgetInstance.isConnected));
          }
        }
        updateStatus();
      }).catch(error => {
        if (/aborted/i.test(error.message)) return;
        log('go(' + route + ') rejected：' + error.message);
      });
    }

    function updateStatus() {
      let keys = [];
      if (controller && !destroyed) {
        try { keys = controller.getKeepAliveKeys(); } catch (error) { keys = []; }
      }
      keysNode.textContent = destroyed ? 'destroyed（控制器已销毁）' : JSON.stringify(keys);
      if (!widgetInstance) {
        instanceNode.textContent = '尚未创建';
        mountNode.textContent = '无';
        sizeNode.textContent = '-';
        noteNode.textContent = '（空）';
        return;
      }
      const node = widgetInstance;
      const tag = node.querySelector('.ka-widget-foot code')?.textContent || 'DOM 实例';
      instanceNode.textContent = tag + ' · 点击 ' + node.__ka.clicks + ' 次';
      mountNode.textContent = node.isConnected ? '已挂载到当前视图' : (node.__ka.released ? '已释放' : '缓存中（脱离文档继续计时）');
      noteNode.textContent = node.__ka.input ? node.__ka.input : '（空）';
      if (node.isConnected) {
        const rect = node.getBoundingClientRect();
        sizeNode.textContent = Math.round(rect.width) + ' × ' + Math.round(rect.height) + ' px（布局跟随容器）';
      } else {
        sizeNode.textContent = '缓存中（未参与布局）';
      }
    }

    function attachController() {
      controller = Aether.transition.mount(view, {
        enter: 'rise',
        exit: 'fade',
        focus: true,
        scroll: 'top',
        keepAlive: true
      });
      if (observer) observer.disconnect();
      observer = new MutationObserver(() => {
        busyAttr.textContent = view.getAttribute('aria-busy') || '无';
      });
      observer.observe(view, { attributes: true, attributeFilter: ['aria-busy'] });
      busyAttr.textContent = view.getAttribute('aria-busy') || '无';
    }

    function setStageWidth() {
      stage.style.setProperty('--ka-width', widthInput.value + 'px');
      updateStatus();
    }

    widthInput.addEventListener('input', setStageWidth);
    skipMotion.addEventListener('change', () => log(skipMotion.checked ? '已开启跳过动画（motion: false）' : '已恢复过渡动画'));

    $('rapid').addEventListener('click', () => {
      if (destroyed) { log('控制器已销毁，请先重新挂载'); return; }
      ['a', 'b', 'a'].forEach((route, index) => {
        window.setTimeout(() => start(route), index * 180);
      });
      syncHash('a');
    });

    releaseButton.addEventListener('click', () => {
      if (destroyed || !controller) { log('控制器已销毁，无缓存可释放'); return; }
      const count = controller.releaseKeepAlive();
      log('releaseKeepAlive() 释放 ' + count + ' 个缓存条目（当前页面上的保留实例不受影响）');
      updateStatus();
    });

    destroyButton.addEventListener('click', () => {
      if (destroyed || !controller) return;
      controller.destroy();
      destroyed = true;
      destroyButton.disabled = true;
      remountButton.hidden = false;
      busyAttr.textContent = view.getAttribute('aria-busy') || '无';
      log('destroy()：已取消进行中的切换，释放缓存并向当前保留实例派发 release 事件');
      widgetInstance = null;
      updateStatus();
    });

    remountButton.addEventListener('click', () => {
      destroyed = false;
      destroyButton.disabled = false;
      remountButton.hidden = true;
      widgetInstance = null;
      attachController();
      log('已重新挂载控制器');
      start(parseHash() || requestedRoute || 'a');
    });

    $('clear-log').addEventListener('click', () => { logList.replaceChildren(); });

    window.addEventListener('hashchange', () => {
      const route = parseHash();
      if (!route || route === requestedRoute) return;
      start(route);
    });
    window.addEventListener('resize', updateStatus);

    const initial = parseHash() || 'a';
    setCurrentNav(initial);
    routeBadge.textContent = initial;
    if (!parseHash()) {
      try { history.replaceState(null, '', '#' + initial); } catch (error) { /* file:// fallback */ }
    }
    attachController();
    setStageWidth();
    start(initial);
    window.setInterval(updateStatus, 120);

    window.keepAliveDemo = {
      get controller() { return controller; },
      get widget() { return widgetInstance; },
      start,
      getState: () => ({
        route: requestedRoute,
        keys: controller && !destroyed ? controller.getKeepAliveKeys() : [],
        connected: Boolean(widgetInstance && widgetInstance.isConnected),
        note: widgetInstance ? widgetInstance.__ka.input : null,
        clock: widgetInstance ? widgetInstance.__ka.clock : null,
        clicks: widgetInstance ? widgetInstance.__ka.clicks : null,
        released: widgetInstance ? widgetInstance.__ka.released : null,
        destroyed
      })
    };
  }

  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', init, { once: true });
  else init();
})();
