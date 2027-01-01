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
  static const pages = [
    AetherItem('plan', '计划', icon: '✎'),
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
    super.dispose();
  }

  Future<void> _menu(BuildContext context, String id) async {
    if (id == 'help') {
      await showAetherDialog(
        context,
        '使用说明',
        content: const Text('编辑任务和时长，切换到概览查看进度。'),
      );
    } else if (id == 'reset') {
      final reset = await showAetherConfirmDialog(
        context,
        '重置计划？',
        message: '清空任务和进度，保留外观。',
        confirm: '重置',
        danger: true,
      );
      if (!mounted || !reset) return;
      setState(() {
        task.clear();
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
                  active == 'plan' ? '专注计划' : '专注概览',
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
          ] else ...[
            Text(task.text.trim().isEmpty ? '未命名' : task.text),
            Text('$duration 分钟'),
          ],
          AetherProgress('完成比例', value: progress),
          AetherNotice('已完成 ${(progress * 100).round()}%'),
          if (active == 'plan')
            AetherButton(
              '保存计划',
              onPressed: task.text.trim().isEmpty
                  ? null
                  : () => setState(() => saved = true),
            ),
        ],
      ),
    ),
  );
}
