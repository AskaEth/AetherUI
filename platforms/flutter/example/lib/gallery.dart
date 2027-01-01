// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:aether_ui/aether_ui.dart';
import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

part 'gallery_content.dart';
part 'gallery_goals.dart';

part 'gallery_structure.dart';

part 'gallery_charts.dart';

part 'gallery_media.dart';

part 'gallery_pickers.dart';

part 'gallery_layout.dart';

part 'gallery_utilities.dart';

/// Only the active category is mounted. Drafts and appearance live above it.
class ComponentGallery extends StatefulWidget {
  const ComponentGallery({super.key, required this.theme});
  final AetherTheme theme;

  @override
  State<ComponentGallery> createState() => _GalleryState();
}

class _GalleryState extends State<ComponentGallery> {
  static const categories = [
    AetherItem('records', '数据展示', icon: '▤'),
    AetherItem('content', '内容展示', icon: '▥'),
    AetherItem('structure', '结构导航', icon: '⌘'),
    AetherItem('charts', '图表趋势', icon: '↗'),
    AetherItem('media', '媒体播放', icon: '▷'),
    AetherItem('pickers', '高级输入', icon: '✧'),
    AetherItem('layout', '桌面布局', icon: '▦'),
    AetherItem('utilities', '路径与导入', icon: '⇧'),
    AetherItem('states', '内容状态', icon: '◎'),
    AetherItem('controls', '基础控件', icon: '◈'),
    AetherItem('forms', '表单输入', icon: '✎'),
    AetherItem('overlays', '导航与浮层', icon: '▣'),
  ];
  late AetherTheme theme = widget.theme;
  String category = 'records';
  bool collapsed = false;
  int status = 0, group = 0;
  double progress = .6, minutes = 25;
  bool enabled = true, remind = true;
  String frequency = 'once';
  Set<String> labels = {'work'};
  final title = TextEditingController(text: '晨间阅读');
  final notes = TextEditingController();
  final records = _Records();
  final library = _Library();
  final workspace = _Workspace();
  final settings = _Settings();
  final playback = _Playback();
  int chartKind = 0, day = 4;
  final directory = _Directory();
  bool wrapCode = true;

  @override
  void dispose() {
    title.dispose();
    notes.dispose();
    super.dispose();
  }

  void _navigate(String id) => setState(() => category = id);

  Widget _appearance(BuildContext context) {
    final dark = AetherTheme.of(context).dark!;
    return AetherMenu(
      '外观',
      items: [
        AetherItem('dark', '深色模式', checked: dark),
        AetherItem('surface', '容器表面', checked: theme.containers),
        AetherItem('motion', '减少动效', checked: theme.reducedMotion),
        for (final r in AetherRadius.values)
          AetherItem(
            r.name,
            const ['默认圆角', '柔和圆角', '直角'][r.index],
            checked: theme.radius == r,
          ),
      ],
      onSelected: (id) => setState(() {
        theme = switch (id) {
          'dark' => theme.copyWith(dark: !dark),
          'surface' => theme.copyWith(containers: !theme.containers),
          'motion' => theme.copyWith(reducedMotion: !theme.reducedMotion),
          _ => theme.copyWith(radius: AetherRadius.values.byName(id)),
        };
      }),
    );
  }

  @override
  Widget build(BuildContext context) => AetherProvider(
    theme: theme,
    child: AetherToast(
      child: Scaffold(
        body: SafeArea(
          child: Padding(
            padding: const EdgeInsets.all(12),
            child: LayoutBuilder(
              builder: (context, size) {
                final wide = size.maxWidth >= 640;
                return Row(
                  spacing: 16,
                  children: [
                    if (wide)
                      AetherSidebar(
                        '组件画廊',
                        items: categories,
                        selected: category,
                        onSelected: _navigate,
                        collapsed: collapsed,
                        onCollapsedChanged: (v) =>
                            setState(() => collapsed = v),
                      ),
                    Expanded(
                      child: Align(
                        alignment: Alignment.topCenter,
                        child: ConstrainedBox(
                          constraints: const BoxConstraints(maxWidth: 820),
                          child: Column(
                            spacing: 16,
                            children: [
                              Row(
                                spacing: 6,
                                children: [
                                  IconButton(
                                    tooltip: '返回专注计划',
                                    onPressed: () =>
                                        Navigator.maybePop(context),
                                    icon: const Icon(Icons.arrow_back),
                                  ),
                                  Expanded(
                                    child: wide
                                        ? Text(
                                            categories
                                                .firstWhere(
                                                  (x) => x.id == category,
                                                )
                                                .title,
                                            style: Theme.of(context)
                                                .textTheme
                                                .titleMedium,
                                          )
                                        : AetherSelect(
                                            '组件分类',
                                            items: categories,
                                            selected: category,
                                            onSelected: _navigate,
                                          ),
                                  ),
                                  _appearance(context),
                                ],
                              ),
                              Expanded(
                                child: AetherView<String>(
                                  page: category,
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
    ),
  );

  Widget _page(BuildContext context, String id) {
    final heading = switch (id) {
      'records' => '专注记录',
      'content' => '记录详情',
      'structure' => '任务目录',
      'charts' => '每周专注',
      'media' => '动态练习',
      'pickers' => '计划设置',
      'layout' => '工作空间',
      'utilities' => '资料库',
      'states' => '记录加载状态',
      'controls' => '目标进度',
      'forms' => '编辑任务',
      _ => '操作与提示',
    };
    return SingleChildScrollView(
      key: PageStorageKey(id),
      padding: const EdgeInsets.fromLTRB(4, 0, 4, 20),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        spacing: 16,
        children: [
          Text(
            heading,
            style: Theme.of(context).textTheme.headlineSmall
                ?.copyWith(fontWeight: FontWeight.w700),
          ),
          switch (id) {
            'records' => _records(context),
            'content' => _ContentSample(
              records.selected,
              wrapCode,
              (v) => setState(() => wrapCode = v),
              () => _navigate('records'),
            ),
            'structure' => _StructureSample(
              directory,
              (fn) => setState(fn),
              _navigate,
            ),
            'charts' => _ChartsSample(
              chartKind,
              day,
              (i) => setState(() => chartKind = i),
              (i) => setState(() => day = i),
            ),
            'media' => _MediaSample(playback),
            'pickers' => _PickerSample(settings, (fn) => setState(fn)),
            'layout' => _LayoutSample(workspace, (fn) => setState(fn)),
            'utilities' => _ImportSample(library, (fn) => setState(fn)),
            'states' => _states(context),
            'controls' => _controls(),
            'forms' => _forms(),
            _ => _overlays(context),
          },
        ],
      ),
    );
  }

  Widget _records(BuildContext context) {
    final r = records;
    final rows = r.visible;
    final selected = r.selected;
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      spacing: 14,
      children: [
        Wrap(
          alignment: WrapAlignment.spaceBetween,
          crossAxisAlignment: WrapCrossAlignment.center,
          spacing: 8,
          runSpacing: 8,
          children: [
            AetherTabs(
              const ['表格', '列表'],
              selected: r.view,
              onSelected: (i) => setState(() => r.view = i),
            ),
            AetherBadge('共 ${r.all.length} 条'),
          ],
        ),
        AnimatedSize(
          alignment: Alignment.topCenter,
          duration: AetherTheme.of(context).slow,
          child: AetherView<int>(
            page: r.view,
            builder: (_, view) => view == 0
                ? AetherTable<_Session>(
                    key: const PageStorageKey('records-table'),
                    columns: _Records.columns,
                    rows: rows,
                    selectedIndex: rows.indexOf(selected),
                    onSelected: (row) => setState(() => r.selected = row),
                    sortKey: r.sort,
                    descending: r.descending,
                    onSort: (id, desc) => setState(() => r.reorder(id, desc)),
                  )
                : AetherList(
                    key: ValueKey(r.page),
                    maxHeight: 360,
                    items: [
                      for (final row in rows)
                        AetherItem(
                          row.time,
                          row.name,
                          description: row.time,
                          badge: '${row.minutes} 分',
                        ),
                    ],
                    selected: selected.time,
                    onSelected: (id) => setState(
                      () => r.selected = rows.firstWhere((e) => e.time == id),
                    ),
                  ),
          ),
        ),
        AetherPagination(
          currentPage: r.page,
          pageCount: r.pages,
          onSelected: (page) => setState(() => r.go(page)),
        ),
        AetherCard(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            spacing: 12,
            children: [
              Wrap(
                alignment: WrapAlignment.spaceBetween,
                spacing: 8,
                runSpacing: 8,
                crossAxisAlignment: WrapCrossAlignment.center,
                children: [
                  Text(
                    selected.name,
                    style: Theme.of(context).textTheme.titleMedium,
                  ),
                  AetherBadge(
                    '完成 ${selected.percent}%',
                    tone: selected.percent == 100
                        ? AetherTone.success
                        : AetherTone.primary,
                  ),
                ],
              ),
              Text('${selected.time}  ·  ${selected.minutes} 分钟'),
              AetherProgress('完成比例', value: selected.percent / 100),
            ],
          ),
        ),
      ],
    );
  }

  Widget _states(BuildContext context) => Column(
    crossAxisAlignment: CrossAxisAlignment.stretch,
    spacing: 16,
    children: [
      AetherTabs(
        const ['空态', '错误', '加载'],
        selected: status,
        onSelected: (i) => setState(() => status = i),
      ),
      AetherView<int>(
        page: status,
        builder: (_, active) => switch (active) {
          0 => AetherEmptyState(
            '没有匹配的记录',
            description: '试试其他日期或查看全部专注记录。',
            action: AetherButton('查看全部', onPressed: () => _navigate('records')),
          ),
          1 => AetherErrorState(
            '读取记录失败',
            description: '这是一次模拟错误。重试可恢复示例数据。',
            onRetry: () {
              _navigate('records');
              AetherToast.show(context, '已恢复专注记录', tone: AetherTone.success);
            },
          ),
          _ => const AetherCard(
            child: Column(
              spacing: 16,
              children: [
                AetherSpinner(label: '正在读取记录'),
                AetherSkeleton(width: double.infinity),
                AetherSkeleton(width: double.infinity),
                AetherSkeleton(width: double.infinity),
              ],
            ),
          ),
        },
      ),
    ],
  );

  Widget _controls() => Column(
    crossAxisAlignment: CrossAxisAlignment.stretch,
    spacing: 16,
    children: [
      AetherCard(
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          spacing: 12,
          children: [
            AetherTabs(
              const ['日目标', '周目标'],
              selected: group,
              onSelected: (i) => setState(() => group = i),
            ),
            AetherSwitch(
              '启用目标',
              value: enabled,
              onChanged: (v) => setState(() => enabled = v),
            ),
            const AetherDivider(),
            AetherFocus(
              child: AetherSlider(
                '目标进度',
                value: progress,
                onChanged: enabled ? (v) => setState(() => progress = v) : null,
              ),
            ),
            AetherProgress('完成比例', value: progress),
            AetherNotice(
              enabled
                  ? '${group == 0 ? '今日' : '本周'}已完成 ${(progress * 100).round()}%'
                  : '目标已暂停',
            ),
            AetherButton(
              '重置进度',
              onPressed: enabled ? () => setState(() => progress = 0) : null,
            ),
          ],
        ),
      ),
      AetherMotion(
        shown: enabled,
        child: _GoalHistory(weekly: group == 1),
      ),
    ],
  );

  Widget _forms() => AetherCard(
    child: Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      spacing: 14,
      children: [
        AetherTextField('任务名称', controller: title),
        AetherInputNumber(
          '时长（分钟）',
          value: minutes,
          min: 5,
          max: 90,
          step: 5,
          onChanged: (v) => setState(() => minutes = v),
        ),
        RadioGroup<String>(
          groupValue: frequency,
          onChanged: (v) => setState(() => frequency = v!),
          child: const Column(
            children: [
              AetherRadioButton('仅本次', value: 'once'),
              AetherRadioButton('每天', value: 'daily'),
            ],
          ),
        ),
        AetherFormField(
          '任务标签',
          mandatory: true,
          error: labels.isEmpty ? '请至少选择一个标签' : null,
          child: AetherMultiSelect(
            '选择标签',
            items: const [
              AetherItem('work', '工作'),
              AetherItem('study', '学习'),
              AetherItem('rest', '休息'),
            ],
            selected: labels,
            onChanged: (ids) => setState(() => labels = ids),
          ),
        ),
        AetherCheckBox(
          '结束时提醒',
          value: remind,
          onChanged: (v) => setState(() => remind = v!),
        ),
        AetherTextArea('备注', controller: notes, minLines: 2),
      ],
    ),
  );

  Widget _overlays(BuildContext context) => AetherCard(
    child: Wrap(
      spacing: 10,
      runSpacing: 12,
      crossAxisAlignment: WrapCrossAlignment.center,
      children: [
        AetherButton(
          '查看说明',
          onPressed: () => showAetherDialog(
            context,
            '使用说明',
            content: const Text('从分类菜单切换示例。在外观中调整主题、圆角和动效。'),
          ),
        ),
        AetherButton(
          '确认操作',
          onPressed: () async {
            final ok = await showAetherConfirmDialog(
              context,
              '恢复默认外观？',
              message: '仅重置画廊外观，保留当前数据与输入。',
            );
            if (ok && mounted) setState(() => theme = widget.theme);
          },
        ),
        AetherButton(
          '打开抽屉',
          onPressed: () => showAetherDrawer<void>(
            context,
            '当前记录',
            builder: (_) => Text(
              '${records.selected.name} · ${records.selected.minutes} 分钟',
            ),
          ),
        ),
        AetherButton(
          '轻提示',
          onPressed: () =>
              AetherToast.show(context, '已保存示例', tone: AetherTone.success),
        ),
        AetherPopover(
          trigger: (_, toggle) => AetherButton('气泡卡片', onPressed: toggle),
          builder: (_, close) => Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              const Text('气泡会跟随触发按钮，按 Esc 可以关闭。'),
              TextButton(onPressed: close, child: const Text('知道了')),
            ],
          ),
        ),
        AetherTooltip(
          '回到数据展示',
          child: IconButton(
            onPressed: () => _navigate('records'),
            icon: const Icon(Icons.table_rows_outlined),
          ),
        ),
      ],
    ),
  );
}

typedef _Session = ({String name, String time, int minutes, int percent});

class _Records {
  static const size = 5;
  static final columns = <AetherColumn<_Session>>[
    AetherColumn('name', '任务', width: 132, text: (r) => r.name),
    AetherColumn('time', '开始时间', width: 132, text: (r) => r.time),
    AetherColumn(
      'minutes',
      '时长',
      width: 102,
      numeric: true,
      text: (r) => '${r.minutes} 分',
    ),
    AetherColumn('percent', '完成度', numeric: true, text: (r) => '${r.percent}%'),
  ];
  final all = [
    for (var day = 12; day >= 7; day--)
      for (final row in [
        ('设计评审', '16:00', 45, day.isEven ? 80 : 100),
        ('整理笔记', '10:30', 15, day.isEven ? 100 : 60),
        ('晨间阅读', '08:00', 25, day.isEven ? 100 : 40),
      ])
        (
          name: row.$1,
          time: '06/${day.toString().padLeft(2, '0')} ${row.$2}',
          minutes: row.$3,
          percent: row.$4,
        ),
  ];
  late _Session selected = all.first;
  int page = 1, view = 0;
  String sort = 'time';
  bool descending = true;
  int get pages => (all.length / size).ceil();
  List<_Session> get visible => all.skip((page - 1) * size).take(size).toList();

  void go(int next) {
    page = next;
    selected = visible.first;
  }

  void reorder(String id, bool desc) {
    sort = id;
    descending = desc;
    all.sort((a, b) {
      final result = switch (id) {
        'time' => a.time.compareTo(b.time),
        'minutes' => a.minutes.compareTo(b.minutes),
        'percent' => a.percent.compareTo(b.percent),
        _ => a.name.compareTo(b.name),
      };
      if (result == 0) return b.time.compareTo(a.time);
      return desc ? -result : result;
    });
    go(1);
  }
}
