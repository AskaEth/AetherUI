// SPDX-License-Identifier: Apache-2.0
part of 'gallery.dart';

class _Directory {
  static const root = AetherTreeNode(
    'all',
    '全部任务',
    children: [
      AetherTreeNode(
        'work',
        '工作',
        children: [
          AetherTreeNode('design', '设计评审'),
          AetherTreeNode('notes', '整理笔记'),
        ],
      ),
      AetherTreeNode(
        'study',
        '学习',
        children: [
          AetherTreeNode('book', '晨间阅读'),
          AetherTreeNode('practice', '写作练习'),
        ],
      ),
      AetherTreeNode('archive', '归档', enabled: false),
    ],
  );
  Set<String> expanded = {'all', 'work'};
  String selected = 'design';
  String? section = 'keys';

  List<AetherTreeNode> get path {
    for (final group in root.children) {
      if (selected == group.id) return [root, group];
      for (final node in group.children) {
        if (selected == node.id) return [root, group, node];
      }
    }
    return [root];
  }
}

class _StructureSample extends StatelessWidget {
  const _StructureSample(this.data, this.update, this.navigate);
  final _Directory data;
  final StateSetter update;
  final ValueChanged<String> navigate;

  @override
  Widget build(BuildContext context) {
    Future<void> commands() async {
      final id = await showAetherCommandPalette(
        context,
        commands: _GalleryState.categories,
      );
      if (context.mounted && id != null) navigate(id);
    }

    return CallbackShortcuts(
      bindings: {
        const SingleActivator(LogicalKeyboardKey.keyK, control: true): commands,
        const SingleActivator(LogicalKeyboardKey.keyK, meta: true): commands,
      },
      child: Focus(
        autofocus: true,
        skipTraversal: true,
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          spacing: 12,
          children: [
            AetherToolBar(
              children: [
                AetherButton('搜索命令', onPressed: commands),
                TextButton(
                  onPressed: () =>
                      update(() => data.expanded = {'all', 'work', 'study'}),
                  child: const Text('全部展开'),
                ),
                TextButton(
                  onPressed: () => update(() {
                    data.expanded = {};
                    data.selected = 'all';
                  }),
                  child: const Text('全部折叠'),
                ),
              ],
            ),
            AetherBreadcrumb(
              items: [for (final n in data.path) AetherItem(n.id, n.title)],
              onSelected: (id) => update(() {
                data.selected = id;
                data.expanded = {
                  ...data.expanded,
                  ...data.path.map((n) => n.id),
                };
              }),
            ),
            AetherTreeView(
              nodes: const [_Directory.root],
              expanded: data.expanded,
              selected: data.selected,
              onExpandedChanged: (ids) => update(() => data.expanded = ids),
              onSelected: (id) => update(() => data.selected = id),
            ),
            AetherAccordion(
              expanded: data.section,
              onChanged: (id) => update(() => data.section = id),
              sections: const [
                AetherSection(
                  'keys',
                  '键盘导航',
                  child: Text('上下键移动，左右键展开或收起，回车选中任务。按 Ctrl 或 ⌘ 加 K 搜索画廊分类。'),
                ),
                AetherSection(
                  'help',
                  '目录说明',
                  child: Text('点击路径中的上级目录返回对应位置。已归档的任务不可选。'),
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }
}
