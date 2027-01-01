// SPDX-License-Identifier: Apache-2.0
part of 'gallery.dart';

class _Library {
  List<String> paths = const ['Documents/Reading', 'Notes/Focus'];
  List<String> files = const ['读书笔记.md'];
}

class _ImportSample extends StatelessWidget {
  const _ImportSample(this.library, this.update);
  final _Library library;
  final StateSetter update;
  static const examples = ['读书笔记.md', '章节摘要.txt', '封面.png'];
  @override
  Widget build(BuildContext context) {
    Future<List<String>> choose() async {
      final selected = await showDialog<String>(
        context: context,
        animationStyle: AetherTheme.of(context).reducedMotion
            ? AnimationStyle.noAnimation
            : null,
        builder: (context) => SimpleDialog(
          title: const Text('选择示例文件'),
          children: [
            for (final name in examples)
              SimpleDialogOption(
                onPressed: () => Navigator.pop(context, name),
                child: Text(name),
              ),
            SimpleDialogOption(
              onPressed: () => Navigator.pop(context),
              child: const Text('取消'),
            ),
          ],
        ),
      );
      return selected == null ? [] : [selected];
    }

    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      spacing: 16,
      children: [
        AetherContentPanel(
          '导入笔记',
          description: '将示例拖入下方区域，或点击选择文件。示例只演示文件名校验。',
          child: Column(
            spacing: 12,
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Wrap(
                spacing: 8,
                runSpacing: 6,
                children: [
                  for (final name in examples)
                    Draggable<List<String>>(
                      data: [name],
                      feedback: Material(
                        color: Colors.transparent,
                        child: AetherBadge(name),
                      ),
                      child: MouseRegion(
                        cursor: SystemMouseCursors.grab,
                        child: AetherBadge(name),
                      ),
                    ),
                ],
              ),
              AetherDropZone(
                files: library.files,
                extensions: const ['md', 'txt'],
                onPick: choose,
                onChanged: (files) => update(() => library.files = files),
              ),
            ],
          ),
        ),
        AetherContentPanel(
          '搜索路径',
          child: AetherPathListEditor(
            items: library.paths,
            onChanged: (paths) => update(() => library.paths = paths),
          ),
        ),
      ],
    );
  }
}
