// SPDX-License-Identifier: Apache-2.0
part of 'gallery.dart';

class _ChartsSample extends StatelessWidget {
  const _ChartsSample(this.kind, this.day, this.changeKind, this.select);
  final int kind, day;
  final ValueChanged<int> changeKind, select;
  static const labels = ['周一', '周二', '周三', '周四', '周五', '周六', '周日'];
  static const minutes = [45, 72, 58, 93, 120, 84, 105];
  static const series = [
    AetherSeries('本周', minutes),
    AetherSeries('上周', [30, 53, 46, 67, 75, 52, 82]),
  ];

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      spacing: 16,
      children: [
        AetherTabs(
          const ['折线', '面积', '柱状'],
          selected: kind,
          onSelected: changeKind,
        ),
        AetherChart(
          '每日专注时长',
          kind: AetherChartKind.values[kind],
          labels: labels,
          series: series,
          unit: ' 分钟',
          selectedIndex: day,
          onChanged: select,
          onActivated: (i) =>
              AetherToast.show(context, '${labels[i]}专注 ${minutes[i]} 分钟'),
        ),
        AetherStatCard(
          '${labels[day]}专注时长',
          value: '${minutes[day]} 分钟',
          trend: '比上周多 ${minutes[day] - series[1].values[day]!} 分钟',
          tone: AetherTone.success,
          child: const AetherSparkline(
            minutes,
            label: '本周专注趋势',
            kind: AetherChartKind.area,
          ),
        ),
      ],
    );
  }
}
