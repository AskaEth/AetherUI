// SPDX-License-Identifier: Apache-2.0
part of 'gallery.dart';

class _GoalHistory extends StatefulWidget {
  const _GoalHistory({required this.weekly});
  final bool weekly;
  @override
  State<_GoalHistory> createState() => _GoalHistoryState();
}

class _GoalHistoryState extends State<_GoalHistory> {
  final scroll = ScrollController();
  @override
  void dispose() {
    scroll.dispose();
    super.dispose();
  }

  @override
  void didUpdateWidget(_GoalHistory oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.weekly != widget.weekly && scroll.hasClients)
      scroll.jumpTo(0);
  }

  @override
  Widget build(BuildContext context) {
    final values = widget.weekly
        ? const [88, 92, 65, 75, 100, 80, 72, 85]
        : const [95, 70, 80, 100, 65, 75, 94, 88];
    final t = AetherTheme.of(context);
    return AetherSurfaceBox(
      child: Padding(
        padding: EdgeInsets.all(t.padding),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          spacing: 10,
          children: [
            Text(
              '往期完成率',
              style: Theme.of(context).textTheme.titleMedium
                  ?.copyWith(fontWeight: FontWeight.w700),
            ),
            SizedBox(
              height: 152,
              child: AetherScrollBar(
                controller: scroll,
                alwaysVisible: true,
                child: ListView.builder(
                  controller: scroll,
                  padding: const EdgeInsetsDirectional.only(end: 18),
                  itemCount: values.length,
                  itemBuilder: (context, i) {
                    final label = widget.weekly ? '${i + 1} 周前' : '${i + 1} 天前';
                    return Padding(
                      padding: const EdgeInsets.symmetric(vertical: 8),
                      child: Row(
                        spacing: 10,
                        children: [
                          Flexible(child: Text(label)),
                          Expanded(
                            flex: 2,
                            child: AetherProgress(
                              label,
                              value: values[i] / 100,
                            ),
                          ),
                          Text('${values[i]}%'),
                        ],
                      ),
                    );
                  },
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }
}
