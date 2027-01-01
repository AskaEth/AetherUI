// SPDX-License-Identifier: Apache-2.0
part of 'gallery.dart';

class _ContentSample extends StatelessWidget {
  const _ContentSample(this.record, this.wrap, this.onWrap, this.onRecords);
  final _Session record;
  final bool wrap;
  final ValueChanged<bool> onWrap;
  final VoidCallback onRecords;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final complete = record.percent == 100;
    final minutes = (record.minutes * record.percent / 100).round();
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      spacing: 16,
      children: [
        AetherDetailHeader(
          record.name,
          eyebrow: '专注计划',
          cover: ColoredBox(
            color: t.color(AetherRole.primary),
            child: Icon(
              Icons.timer_outlined,
              size: 42,
              color: t.color(AetherRole.onPrimary),
            ),
          ),
          meta: [record.time, '${record.minutes} 分钟'],
          actions: [AetherButton('选择其他记录', onPressed: onRecords)],
        ),
        LayoutBuilder(
          builder: (context, box) {
            final compact = box.maxWidth < 458;
            return Flex(
              direction: compact ? Axis.vertical : Axis.horizontal,
              mainAxisSize: MainAxisSize.min,
              crossAxisAlignment: CrossAxisAlignment.start,
              spacing: 16,
              children: [
                Flexible(
                  flex: compact ? 0 : 1,
                  child: AetherStatCard(
                    '专注时长',
                    value: '$minutes 分钟',
                    trend: complete ? '已完成' : '进行中',
                    tone: complete ? AetherTone.success : AetherTone.primary,
                    child: AetherProgress('完成比例', value: record.percent / 100),
                  ),
                ),
                Flexible(
                  flex: compact ? 0 : 1,
                  child: AetherSummary(
                    items: [
                      AetherSummaryItem('完成比例', '${record.percent}%'),
                      AetherSummaryItem(
                        '剩余时长',
                        '${record.minutes - minutes} 分钟',
                      ),
                    ],
                    minimumColumnWidth: 98,
                  ),
                ),
              ],
            );
          },
        ),
        AetherContentPanel(
          '配置示例',
          caption: 'Dart',
          child: AetherCodeCard(
            "AetherProgress(\n  '完成比例',\n  value: ${record.percent} / 100,\n);",
            title: '进度条',
            language: 'dart',
            container: false,
            initialWrap: wrap,
            onWrapChanged: onWrap,
          ),
        ),
      ],
    );
  }
}
