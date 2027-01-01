// SPDX-License-Identifier: Apache-2.0
part of 'gallery.dart';

class _Workspace {
  int day = 0;
  double fraction = .4;
  bool vertical = false, showNotes = true;
  String status = '已同步';
}

class _LayoutSample extends StatelessWidget {
  const _LayoutSample(this.data, this.update);
  final _Workspace data;
  final StateSetter update;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final view = [
      AetherItem('notes', '显示笔记', checked: data.showNotes),
      AetherItem('vertical', '上下分栏', checked: data.vertical),
      const AetherItem('reset', '还原布局'),
    ];
    void apply(String id) => update(() {
      switch (id) {
        case 'notes':
          data.showNotes = !data.showNotes;
        case 'vertical':
          data.vertical = !data.vertical;
        case 'reset':
          data.fraction = .4;
          data.vertical = false;
          data.showNotes = true;
        case 'save':
          data.status = '已保存';
      }
      if (id != 'save') data.status = '布局已更新';
    });
    Widget pane(String title, String text, Color color) => DecoratedBox(
      decoration: BoxDecoration(
        color: color,
        borderRadius: BorderRadius.circular(t.controlRadius),
      ),
      child: SingleChildScrollView(
        primary: false,
        padding: const EdgeInsets.all(12),
        child: Column(
          spacing: 10,
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(title, style: const TextStyle(fontWeight: FontWeight.w700)),
            Text(text),
          ],
        ),
      ),
    );
    final tasks = pane(
      '任务',
      data.day == 0 ? '晨间阅读\n\n整理书摘' : '复习笔记\n\n绘制导图',
      t.color(AetherRole.soft),
    );
    return AetherCard(
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        spacing: 12,
        children: [
          AetherMenuBar(
            menus: [
              AetherMenu(
                '文件',
                items: const [
                  AetherItem('save', '保存工作区'),
                  AetherItem('export', '导出', enabled: false),
                ],
                onSelected: apply,
              ),
              AetherMenu('视图', items: view, onSelected: apply),
            ],
          ),
          AetherTopBar(
            '阅读计划',
            options: const ['今天', '明天'],
            selected: data.day,
            onSelected: (day) => update(() => data.day = day),
          ),
          SizedBox(
            height: 182,
            child: AetherContextMenu(
              items: view,
              onSelected: apply,
              child: data.showNotes
                  ? AetherSplitView(
                      first: tasks,
                      second: pane(
                        '笔记',
                        data.day == 0
                            ? '读完第三章，再用自己的话写下三个要点。'
                            : '回顾昨日的书摘，连接相近的观点。',
                        t.color(AetherRole.successSoft),
                      ),
                      fraction: data.fraction,
                      direction: data.vertical
                          ? Axis.vertical
                          : Axis.horizontal,
                      minimumFirst: 68,
                      minimumSecond: 68,
                      onChanged: (v) => update(() {
                        data.fraction = v;
                        data.status = '布局已更新';
                      }),
                    )
                  : tasks,
            ),
          ),
          const Text('拖动分隔条调整大小，双击均分。右键或长按内容区可更改视图。'),
          AetherSwitchGroup(
            children: [
              AetherSwitch(
                '显示笔记',
                value: data.showNotes,
                onChanged: (_) => apply('notes'),
              ),
              AetherSwitch(
                '上下分栏',
                value: data.vertical,
                onChanged: data.showNotes ? (_) => apply('vertical') : null,
              ),
            ],
          ),
          AetherBottomBar(
            '工作区',
            actions: [
              TextButton(
                onPressed: () => apply('reset'),
                child: const Text('还原布局'),
              ),
              AetherButton('保存', onPressed: () => apply('save')),
            ],
          ),
          AetherStatusBar(
            data.status,
            tone: AetherTone.success,
            detail: data.showNotes
                ? '任务区 ${(data.fraction * 100).round()}%'
                : '仅任务',
          ),
        ],
      ),
    );
  }
}
