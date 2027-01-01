import 'package:aether_ui/aether_ui.dart';
import 'package:material_ui/material_ui.dart';

void main() => runApp(
  MaterialApp(
    debugShowCheckedModeBanner: false,
    theme: ThemeData.light(),
    darkTheme: ThemeData.dark(),
    home: const Studio(),
  ),
);

class Studio extends StatefulWidget {
  const Studio({super.key});
  @override
  State<Studio> createState() => _StudioState();
}

class _StudioState extends State<Studio> {
  var theme = const AetherTheme(containers: true);
  var progress = .4;
  bool saved = false;
  String page = 'plan', duration = '25';
  bool collapsed = false;
  final task = TextEditingController(text: '晨间阅读');
  final notes = TextEditingController();
  String repeat = 'weekly';
  double rest = 5;
  static const initialDays = {'mon', 'wed', 'fri'};
  Set<String> days = initialDays;
  static const weekdays = {'mon', 'tue', 'wed', 'thu', 'fri'};
  static const week = [
    AetherItem('mon', '周一'),
    AetherItem('tue', '周二'),
    AetherItem('wed', '周三'),
    AetherItem('thu', '周四'),
    AetherItem('fri', '周五'),
    AetherItem('sat', '周六'),
    AetherItem('sun', '周日'),
  ];
  bool get missingDays => repeat == 'weekly' && days.isEmpty;
  bool get canSave => task.text.trim().isNotEmpty && !missingDays;
  static const pages = [
    AetherItem('plan', '计划', icon: '✎'),
    AetherItem('schedule', '安排', icon: '◷'),
    AetherItem('summary', '概览', icon: '◎'),
  ];
  static const durations = [
    AetherItem('15', '15 分钟'),
    AetherItem('25', '25 分钟'),
    AetherItem('45', '45 分钟'),
  ];

  @override
  void dispose() {
    task.dispose();
    notes.dispose();
    super.dispose();
  }

  Future<void> _menu(BuildContext context, String id) async {
    if (id == 'help') {
      await showAetherDialog(
        context,
        '使用说明',
        content: const Text('在计划中编辑任务，前往安排设置重复日期和休息时长，在概览中查看进度。'),
      );
    } else if (id == 'reset') {
      final reset = await showAetherConfirmDialog(
        context,
        '重置计划？',
        message: '清空任务、进度和备注，恢复默认安排。外观设置会保留。',
        confirm: '重置',
        danger: true,
      );
      if (!mounted || !reset) return;
      setState(() {
        task.clear();
        notes.clear();
        repeat = 'weekly';
        days = initialDays;
        rest = 5;
        duration = '25';
        progress = 0;
        saved = false;
        page = 'plan';
      });
    }
  }

  void _selectPage(String id) => setState(() => page = id);

  @override
  Widget build(BuildContext context) => AetherProvider(
    theme: theme,
    child: Scaffold(
      body: SafeArea(
        child: Padding(
          padding: const EdgeInsets.all(12),
          child: LayoutBuilder(
            builder: (context, size) {
              final wide = size.maxWidth >= 600;
              return Row(
                spacing: 12,
                children: [
                  if (wide)
                    AetherSidebar(
                      '专注',
                      items: pages,
                      selected: page,
                      onSelected: _selectPage,
                      collapsed: collapsed,
                      onCollapsedChanged: (v) => setState(() => collapsed = v),
                      fields: AetherSwitch(
                        '减少动效',
                        value: theme.reducedMotion,
                        onChanged: (v) => setState(
                          () => theme = theme.copyWith(reducedMotion: v),
                        ),
                      ),
                    ),
                  Expanded(
                    child: Center(
                      child: ConstrainedBox(
                        constraints: const BoxConstraints(maxWidth: 520),
                        child: Column(
                          spacing: 12,
                          children: [
                            Row(
                              mainAxisAlignment: MainAxisAlignment.spaceBetween,
                              children: [
                                if (!wide)
                                  Flexible(
                                    child: AetherSelect(
                                      '页面',
                                      items: pages,
                                      selected: page,
                                      onSelected: _selectPage,
                                    ),
                                  )
                                else
                                  const Spacer(),
                                AetherMenu(
                                  '更多',
                                  items: const [
                                    AetherItem('help', '使用说明'),
                                    AetherItem('reset', '重置计划'),
                                    AetherItem('export', '导出', enabled: false),
                                  ],
                                  onSelected: (id) => _menu(context, id),
                                ),
                              ],
                            ),
                            Expanded(
                              child: AetherView<String>(
                                page: page,
                                builder: _page,
                              ),
                            ),
                          ],
                        ),
                      ),
                    ),
                  ),
                ],
              );
            },
          ),
        ),
      ),
    ),
  );

  Widget _page(BuildContext context, String active) => SingleChildScrollView(
    child: AetherCard(
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        spacing: 12,
        children: [
          Row(
            spacing: 8,
            children: [
              Expanded(
                child: Text(
                  switch (active) {
                    'plan' => '专注计划',
                    'schedule' => '专注安排',
                    _ => '专注概览',
                  },
                  style: const TextStyle(
                    fontSize: 24,
                    fontWeight: FontWeight.bold,
                  ),
                ),
              ),
              AetherBadge(
                saved ? '已保存' : '编辑中',
                tone: saved ? AetherTone.success : AetherTone.primary,
              ),
            ],
          ),
          if (active == 'plan') ...[
            AetherTabs(
              const ['默认', '柔和', '直角'],
              selected: theme.radius.index,
              onSelected: (i) => setState(
                () => theme = theme.copyWith(radius: AetherRadius.values[i]),
              ),
            ),
            AetherSwitch(
              '容器表面',
              value: theme.containers,
              onChanged: (v) =>
                  setState(() => theme = theme.copyWith(containers: v)),
            ),
            const AetherDivider(),
            AetherTextField(
              '任务',
              controller: task,
              error: task.text.trim().isEmpty ? '请输入任务' : null,
              onChanged: (_) => setState(() => saved = false),
            ),
            Row(
              spacing: 8,
              mainAxisAlignment: MainAxisAlignment.spaceBetween,
              children: [
                const Flexible(child: Text('专注时长')),
                Flexible(
                  child: AetherSelect(
                    '专注时长',
                    items: durations,
                    selected: duration,
                    onSelected: (id) => setState(() {
                      duration = id;
                      saved = false;
                    }),
                  ),
                ),
              ],
            ),
            AetherSlider(
              '进度',
              value: progress,
              onChanged: (v) => setState(() {
                progress = v;
                saved = false;
              }),
            ),
          ] else if (active == 'schedule')
            ..._schedule()
          else ...[
            Text(task.text.trim().isEmpty ? '未命名' : task.text),
            Text('$duration 分钟 · 休息 $rest 分钟'),
            Text(
              repeat == 'once'
                  ? '仅本次'
                  : missingDays
                  ? '未选重复日期'
                  : week
                        .where((d) => days.contains(d.id))
                        .map((d) => d.title)
                        .join('、'),
            ),
            if (notes.text.trim().isNotEmpty) Text(notes.text),
          ],
          if (active != 'schedule') ...[
            AetherProgress('完成比例', value: progress),
            AetherNotice('已完成 ${(progress * 100).round()}%'),
          ],
          if (active != 'summary') ...[
            if (active == 'plan' && missingDays)
              const AetherNotice('请先在「安排」中选择重复日期', tone: AetherTone.warning),
            if (active == 'schedule' && task.text.trim().isEmpty)
              const AetherNotice('请先在「计划」中输入任务', tone: AetherTone.warning),
            AetherButton(
              active == 'plan' ? '保存计划' : '保存安排',
              onPressed: canSave ? () => setState(() => saved = true) : null,
            ),
          ],
        ],
      ),
    ),
  );

  void _setDays(Set<String> value) => setState(() {
    days = value;
    saved = false;
  });

  List<Widget> _schedule() {
    final selected = days.intersection(weekdays);
    final all = selected.length == weekdays.length;
    return [
      AetherFormField(
        '重复方式',
        direction: Axis.horizontal,
        child: RadioGroup<String>(
          groupValue: repeat,
          onChanged: (v) => setState(() {
            repeat = v!;
            saved = false;
          }),
          child: const Row(
            children: [
              Expanded(child: AetherRadioButton('单次', value: 'once')),
              Expanded(child: AetherRadioButton('每周', value: 'weekly')),
            ],
          ),
        ),
      ),
      if (repeat == 'weekly') ...[
        AetherFormField(
          '重复日期',
          mandatory: true,
          error: missingDays ? '请至少选择一天' : null,
          hint: '可以搜索星期，点击日期标签移除',
          child: AetherMultiSelect(
            '选择星期',
            items: week,
            selected: days,
            onChanged: _setDays,
          ),
        ),
        AetherCheckBox(
          '全选工作日',
          tristate: true,
          value: all
              ? true
              : selected.isEmpty
              ? false
              : null,
          onChanged: (_) =>
              _setDays(all ? days.difference(weekdays) : days.union(weekdays)),
        ),
      ],
      const AetherDivider(),
      AetherInputNumber(
        '休息时长（分钟）',
        value: rest,
        min: 0,
        max: 30,
        step: .5,
        onChanged: (v) => setState(() {
          rest = v;
          saved = false;
        }),
      ),
      AetherTextArea(
        '专注备注',
        controller: notes,
        minLines: 2,
        maxLength: 180,
        hint: '记下这次想完成的事',
        onChanged: (_) => setState(() => saved = false),
      ),
    ];
  }
}
