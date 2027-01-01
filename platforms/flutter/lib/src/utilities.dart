// SPDX-License-Identifier: Apache-2.0
import 'package:flutter/foundation.dart' show listEquals;
import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'input_style.dart';
import 'theme.dart';
import 'tokens.dart';
import 'widgets.dart';

/// Edits a short list of paths. Paths are opaque strings, not filesystem requests.
class AetherPathListEditor extends StatefulWidget {
  const AetherPathListEditor({
    super.key,
    required this.items,
    required this.onChanged,
    this.placeholder = '输入路径',
    this.emptyText = '暂无路径',
  });
  final List<String> items;
  final ValueChanged<List<String>>? onChanged;
  final String placeholder, emptyText;

  @override
  State<AetherPathListEditor> createState() => _PathsState();
}

class _PathsState extends State<AetherPathListEditor> {
  final controller = TextEditingController();
  final focus = FocusNode();
  String? error;
  int? editing;
  String draft = '';

  @override
  void dispose() {
    controller.dispose();
    focus.dispose();
    super.dispose();
  }

  @override
  void didUpdateWidget(AetherPathListEditor oldWidget) {
    super.didUpdateWidget(oldWidget);
    final index = editing;
    if (index == null) return;
    // A reordered or removed row must never redirect an edit to another path.
    if (widget.onChanged == null ||
        index >= widget.items.length ||
        oldWidget.items[index] != widget.items[index]) {
      _reset();
    }
  }

  void _reset() {
    controller.text = editing == null ? '' : draft;
    editing = null;
    error = null;
    draft = '';
  }

  void _edit(int index) {
    draft = controller.text;
    setState(() {
      editing = index;
      error = null;
      controller.text = widget.items[index];
      controller.selection = TextSelection(
        baseOffset: 0,
        extentOffset: controller.text.length,
      );
    });
    focus.requestFocus();
  }

  void _commit() {
    if (widget.onChanged == null) return;
    final path = controller.text.trim();
    final next = List.of(widget.items);
    final index = editing;
    if (path.isEmpty) {
      setState(() => error = '路径不能为空');
    } else if (next.indexed.any(
      (entry) => entry.$1 != index && entry.$2 == path,
    )) {
      setState(() => error = '路径已存在');
    } else {
      if (index == null) {
        next.add(path);
      } else {
        next[index] = path;
      }
      setState(_reset);
      widget.onChanged!(List.unmodifiable(next));
    }
    focus.requestFocus();
  }

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final enabled = widget.onChanged != null;
    final idle = enabled && editing == null;
    return Column(
      mainAxisSize: MainAxisSize.min,
      crossAxisAlignment: CrossAxisAlignment.stretch,
      spacing: 8,
      children: [
        CallbackShortcuts(
          bindings: {
            if (enabled)
              const SingleActivator(LogicalKeyboardKey.escape): () =>
                  setState(_reset),
          },
          child: TextField(
            controller: controller,
            focusNode: focus,
            enabled: enabled,
            decoration: inputDecoration(
              t,
              editing == null ? widget.placeholder : '编辑路径',
              error: error,
            ),
            onChanged: (_) {
              if (error != null) setState(() => error = null);
            },
            onSubmitted: (_) => _commit(),
          ),
        ),
        Wrap(
          alignment: WrapAlignment.end,
          spacing: 8,
          children: [
            if (editing != null)
              TextButton(
                onPressed: () => setState(_reset),
                child: const Text('取消'),
              ),
            AetherButton(
              editing == null ? '添加' : '保存',
              onPressed: enabled ? _commit : null,
            ),
          ],
        ),
        if (widget.items.isEmpty)
          Text(
            widget.emptyText,
            style: TextStyle(color: t.color(AetherRole.muted)),
          ),
        for (final (i, path) in widget.items.indexed)
          AnimatedContainer(
            duration: t.fast,
            decoration: BoxDecoration(
              color: i == editing
                  ? t.color(AetherRole.soft)
                  : Colors.transparent,
              borderRadius: BorderRadius.circular(t.controlRadius),
            ),
            child: Row(
              children: [
                Expanded(child: Text(path)),
                IconButton(
                  tooltip: '编辑 $path',
                  onPressed: idle ? () => _edit(i) : null,
                  icon: const Icon(Icons.edit_outlined),
                ),
                IconButton(
                  tooltip: '移除 $path',
                  onPressed: idle
                      ? () => widget.onChanged!(
                          List.unmodifiable(List.of(widget.items)..removeAt(i)),
                        )
                      : null,
                  icon: const Icon(Icons.close),
                ),
              ],
            ),
          ),
      ],
    );
  }
}

/// Accepts Flutter Draggable<List<String>> data and optional host picker results.
/// The host owns file permissions, native drag integration and file I/O.
class AetherDropZone extends StatefulWidget {
  const AetherDropZone({
    super.key,
    required this.files,
    required this.onChanged,
    this.onPick,
    this.onRejected,
    this.multiple = true,
    this.extensions = const [],
    this.title = '拖入文件',
  });
  final String title;
  final List<String> files, extensions;
  final ValueChanged<List<String>>? onChanged;
  final Future<List<String>> Function()? onPick;
  final ValueChanged<String>? onRejected;
  final bool multiple;

  @override
  State<AetherDropZone> createState() => _DropState();
}

class _DropState extends State<AetherDropZone> {
  String? error;
  bool pending = false;
  int request = 0;
  bool get enabled => widget.onChanged != null && !pending;

  @override
  void didUpdateWidget(AetherDropZone oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (widget.onChanged == null ||
        widget.onPick == null && oldWidget.onPick != null ||
        !listEquals(widget.files, oldWidget.files) ||
        widget.multiple != oldWidget.multiple ||
        !listEquals(widget.extensions, oldWidget.extensions)) {
      request++;
      pending = false;
      error = null;
    }
  }

  String _name(String path) => path.split(RegExp(r'[/\\]')).last;

  void _reject(String reason) {
    setState(() => error = reason);
    widget.onRejected?.call(reason);
  }

  void _accept(List<String> files) {
    if (files.isEmpty || !enabled) return;
    if (!widget.multiple && files.length > 1) return _reject('每次请选择一个文件');
    for (final path in files) {
      final name = _name(path).toLowerCase();
      if (name.trim().isEmpty ||
          name == '.' ||
          name == '..' ||
          (widget.extensions.isNotEmpty &&
              !widget.extensions.any(
                (ext) => name.endsWith(
                  '.${ext.toLowerCase().replaceFirst(RegExp(r"^\."), "")}',
                ),
              ))) {
        return _reject('文件名或扩展名不符合要求');
      }
    }
    setState(() => error = null);
    widget.onChanged!(List.unmodifiable(files));
  }

  Future<void> _pick() async {
    if (!enabled || widget.onPick == null) return;
    final id = ++request;
    setState(() => pending = true);
    List<String> files;
    try {
      files = await widget.onPick!();
    } catch (_) {
      if (!mounted || id != request) return;
      setState(() => pending = false);
      _reject('无法选择文件，请重试');
      return;
    }
    if (!mounted || id != request) return;
    setState(() => pending = false);
    _accept(files);
  }

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return DragTarget<List<String>>(
      onWillAcceptWithDetails: (event) => enabled && event.data.isNotEmpty,
      onAcceptWithDetails: (event) => _accept(event.data),
      builder: (context, candidates, rejected) {
        final active = enabled && candidates.isNotEmpty;
        final ink = t.color(active ? AetherRole.primary : AetherRole.muted);
        return AnimatedContainer(
          duration: t.fast,
          padding: const EdgeInsets.all(14),
          decoration: BoxDecoration(
            color: active ? t.color(AetherRole.soft) : Colors.transparent,
            borderRadius: BorderRadius.circular(t.panelRadius),
            border: Border.all(
              color: t.color(active ? AetherRole.primary : AetherRole.border),
            ),
          ),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            spacing: 8,
            children: [
              Icon(Icons.file_upload_outlined, color: ink, size: 28),
              Text(
                active ? '松开以添加文件' : widget.title,
                style: TextStyle(color: ink),
                textAlign: TextAlign.center,
              ),
              if (widget.extensions.isNotEmpty)
                Text(
                  widget.extensions.join(' · ').toUpperCase(),
                  style: Theme.of(context).textTheme.labelMedium,
                ),
              if (error != null) AetherNotice(error!, tone: AetherTone.danger),
              if (widget.files.isNotEmpty)
                Semantics(
                  liveRegion: true,
                  child: Text(
                    widget.files.map(_name).join(' · '),
                    maxLines: 3,
                    overflow: TextOverflow.ellipsis,
                  ),
                ),
              Wrap(
                alignment: WrapAlignment.center,
                spacing: 8,
                children: [
                  if (widget.onPick != null)
                    AetherButton(
                      pending ? '正在选择' : '选择文件',
                      onPressed: enabled ? _pick : null,
                    ),
                  if (widget.files.isNotEmpty || error != null)
                    TextButton(
                      onPressed: enabled
                          ? () {
                              setState(() => error = null);
                              if (widget.files.isNotEmpty)
                                widget.onChanged!(const []);
                            }
                          : null,
                      child: const Text('清除'),
                    ),
                ],
              ),
            ],
          ),
        );
      },
    );
  }
}
