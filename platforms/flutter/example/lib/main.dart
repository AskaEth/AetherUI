import 'package:aether_ui/aether_ui.dart';
import 'package:material_ui/material_ui.dart';

void main() => runApp(
  MaterialApp(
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
  var title = '晨间阅读';
  var progress = .4;
  bool saved = false;
  @override
  Widget build(BuildContext context) => AetherProvider(
    theme: theme,
    child: Scaffold(
      body: SafeArea(
        child: ListView(
          padding: const EdgeInsets.all(16),
          children: [
            Center(
              child: ConstrainedBox(
                constraints: const BoxConstraints(maxWidth: 520),
                child: AetherCard(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    spacing: 12,
                    children: [
                      const Text(
                        '专注计划',
                        style: TextStyle(
                          fontSize: 24,
                          fontWeight: FontWeight.bold,
                        ),
                      ),
                      AetherBadge(
                        saved ? '已保存' : '编辑中',
                        tone: saved ? AetherTone.success : AetherTone.primary,
                      ),
                      AetherTabs(
                        const ['默认', '柔和', '直角'],
                        selected: theme.radius.index,
                        onSelected: (i) => setState(
                          () => theme = theme.copyWith(
                            radius: AetherRadius.values[i],
                          ),
                        ),
                      ),
                      AetherSwitch(
                        '容器表面',
                        value: theme.containers,
                        onChanged: (v) => setState(
                          () => theme = theme.copyWith(containers: v),
                        ),
                      ),
                      const AetherDivider(),
                      AetherTextField(
                        '任务',
                        initialValue: title,
                        error: title.trim().isEmpty ? '请输入任务' : null,
                        onChanged: (v) => setState(() {
                          title = v;
                          saved = false;
                        }),
                      ),
                      AetherSlider(
                        '进度',
                        value: progress,
                        onChanged: (v) => setState(() {
                          progress = v;
                          saved = false;
                        }),
                      ),
                      AetherProgress('完成比例', value: progress),
                      AetherNotice('已完成 ${(progress * 100).round()}%'),
                      AetherButton(
                        '保存计划',
                        onPressed: title.trim().isEmpty
                            ? null
                            : () => setState(() => saved = true),
                      ),
                    ],
                  ),
                ),
              ),
            ),
          ],
        ),
      ),
    ),
  );
}
