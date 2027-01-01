// SPDX-License-Identifier: Apache-2.0
part of 'gallery.dart';

class _Settings {
  DateTime date = DateTime(2027, 1, 1);
  int start = 9 * 3600;
  Color color = const Color(0xff24679b);
  String location = 'study';
  SingleActivator? shortcut = const SingleActivator(
    LogicalKeyboardKey.keyJ,
    control: true,
  );
}

class _PickerSample extends StatelessWidget {
  const _PickerSample(this.settings, this.update);
  final _Settings settings;
  final StateSetter update;
  @override
  Widget build(BuildContext context) => AetherContentPanel(
    '专注时间',
    caption: '每日安排',
    description: '可选时间为早上 6 点到晚上 10 点，每次间隔 5 分钟。',
    child: Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      spacing: 14,
      children: [
        AetherDatePicker(
          '生效日期',
          value: settings.date,
          onChanged: (v) => update(() => settings.date = v),
        ),
        AetherTimePicker(
          '开始时间',
          value: settings.start,
          minimum: 6 * 3600,
          maximum: 22 * 3600,
          step: 300,
          onChanged: (v) => update(() => settings.start = v),
        ),
        AetherComboBox(
          '环境',
          items: const [
            AetherItem('study', '书房'),
            AetherItem('library', '图书馆'),
            AetherItem('lobby', '大厅'),
            AetherItem('desk', '办公桌'),
          ],
          selected: settings.location,
          onSelected: (id) => update(() => settings.location = id),
        ),
        AetherColorPicker(
          '任务标记',
          value: settings.color,
          onChanged: (c) => update(() => settings.color = c),
        ),
        AetherKeySequenceEdit(
          '开始快捷键',
          value: settings.shortcut,
          onChanged: (v) => update(() => settings.shortcut = v),
        ),
        const Text('点击快捷键后按下组合键，Esc 取消，退格键清空。这里仅记录组合键。'),
      ],
    ),
  );
}
