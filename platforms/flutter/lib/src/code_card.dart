// SPDX-License-Identifier: Apache-2.0
import 'dart:async';

import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'theme.dart';
import 'tokens.dart';
import 'widgets.dart';

/// A selectable snippet. The copy action always writes the original string,
/// including tabs and line endings. Line numbers never enter the clipboard.
class AetherCodeCard extends StatefulWidget {
  const AetherCodeCard(
    this.code, {
    super.key,
    this.title,
    this.language,
    this.lineNumbers = true,
    this.initialWrap = true,
    this.maxHeight = 320,
    this.container,
    this.onCopied,
    this.onWrapChanged,
  }) : assert(maxHeight > 0);
  final String code;
  final String? title, language;
  final bool lineNumbers, initialWrap;
  final double maxHeight;
  final bool? container;
  final VoidCallback? onCopied;
  final ValueChanged<bool>? onWrapChanged;
  @override
  State<AetherCodeCard> createState() => _CodeState();
}

class _CodeState extends State<AetherCodeCard> {
  final vertical = ScrollController(keepScrollOffset: false);
  final horizontal = ScrollController(keepScrollOffset: false);
  late bool wrap = widget.initialWrap;
  String? feedback;
  Timer? timer;
  bool busy = false;

  Future<void> copy() async {
    if (busy || widget.code.isEmpty) return;
    busy = true;
    final source = widget.code;
    var ok = false;
    try {
      await Clipboard.setData(ClipboardData(text: source));
      ok = true;
    } on PlatformException {
      // Clipboard access may be denied by the host.
    } on MissingPluginException {
      // A minimal embedder may have no clipboard implementation.
    } finally {
      busy = false;
    }
    if (!mounted || source != widget.code) return;
    timer?.cancel();
    setState(() => feedback = ok ? '已复制' : '复制失败');
    timer = Timer(const Duration(milliseconds: 1500), () {
      if (mounted) setState(() => feedback = null);
    });
    if (ok) widget.onCopied?.call();
  }

  @override
  void didUpdateWidget(AetherCodeCard oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (widget.code != oldWidget.code) {
      timer?.cancel();
      feedback = null;
    }
  }

  @override
  void dispose() {
    timer?.cancel();
    vertical.dispose();
    horizontal.dispose();
    super.dispose();
  }

  // Lightweight single-line tokens for common snippets, not a parser.
  static final tokens = RegExp(
    r'''"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*'|//.*|#.*|\b(?:true|false|null|const|final|var|let|class|return|import|void|int|double|String|if|else|for|in|def|async|await|function|new|this|extends|[0-9]+(?:\.[0-9]+)?)\b''',
  );
  TextSpan _span(String line, AetherTheme t) {
    if (!const {
      'dart',
      'js',
      'javascript',
      'json',
      'python',
      'py',
    }.contains(widget.language?.toLowerCase())) {
      return TextSpan(text: line);
    }
    final spans = <TextSpan>[];
    var cursor = 0;
    for (final match in tokens.allMatches(line)) {
      if (match.start > cursor)
        spans.add(TextSpan(text: line.substring(cursor, match.start)));
      final token = match[0]!;
      final role = switch (token[0]) {
        '"' || "'" => AetherRole.success,
        '/' || '#' => AetherRole.muted,
        _ => AetherRole.primary,
      };
      spans.add(
        TextSpan(
          text: token,
          style: TextStyle(color: t.color(role)),
        ),
      );
      cursor = match.end;
    }
    spans.add(TextSpan(text: line.substring(cursor)));
    return TextSpan(children: spans);
  }

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final lines = widget.code.split(RegExp(r'\r\n?|\n'));
    final body = Theme.of(context).textTheme.bodyMedium;
    final style = TextStyle(
      fontFamily: 'monospace',
      fontFamilyFallback: [
        if (body?.fontFamily != null) body!.fontFamily!,
        ...?body?.fontFamilyFallback,
      ],
      fontSize: 13,
      height: 1.6,
      color: t.color(AetherRole.text),
    );
    Widget source = SelectionArea(
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        mainAxisSize: MainAxisSize.min,
        children: [
          for (var i = 0; i < lines.length; i++)
            Row(
              mainAxisSize: MainAxisSize.min,
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                if (widget.lineNumbers)
                  SelectionContainer.disabled(
                    child: ExcludeSemantics(
                      child: Text(
                        '${(i + 1).toString().padLeft(lines.length.toString().length)}  ',
                        style: style.copyWith(color: t.color(AetherRole.muted)),
                      ),
                    ),
                  ),
                Flexible(
                  flex: wrap ? 1 : 0,
                  child: Text.rich(
                    _span(lines[i], t),
                    style: style,
                    softWrap: wrap,
                    textDirection: TextDirection.ltr,
                  ),
                ),
              ],
            ),
        ],
      ),
    );
    if (!wrap)
      source = Scrollbar(
        controller: horizontal,
        child: SingleChildScrollView(
          controller: horizontal,
          scrollDirection: Axis.horizontal,
          child: source,
        ),
      );
    return AetherCard(
      container: widget.container,
      child: Column(
        mainAxisSize: MainAxisSize.min,
        crossAxisAlignment: CrossAxisAlignment.stretch,
        spacing: 10,
        children: [
          Wrap(
            alignment: WrapAlignment.spaceBetween,
            crossAxisAlignment: WrapCrossAlignment.center,
            spacing: 8,
            children: [
              Text(
                widget.title ?? widget.language ?? '代码',
                style: Theme.of(context).textTheme.titleMedium,
              ),
              Wrap(
                crossAxisAlignment: WrapCrossAlignment.center,
                children: [
                  IconButton(
                    tooltip: '自动换行',
                    isSelected: wrap,
                    icon: const Icon(Icons.wrap_text),
                    onPressed: () {
                      setState(() => wrap = !wrap);
                      widget.onWrapChanged?.call(wrap);
                    },
                  ),
                  TextButton(
                    onPressed: widget.code.isEmpty ? null : copy,
                    child: Semantics(
                      liveRegion: true,
                      child: Text(feedback ?? '复制'),
                    ),
                  ),
                ],
              ),
            ],
          ),
          Container(
            constraints: BoxConstraints(maxHeight: widget.maxHeight),
            padding: const EdgeInsets.all(12),
            decoration: BoxDecoration(
              color: t.color(AetherRole.soft),
              borderRadius: BorderRadius.circular(t.controlRadius),
            ),
            child: Directionality(
              textDirection: TextDirection.ltr,
              child: ScrollConfiguration(
                behavior: ScrollConfiguration.of(context)
                    .copyWith(scrollbars: false),
                child: Scrollbar(
                  controller: vertical,
                  child: SingleChildScrollView(
                    primary: false,
                    controller: vertical,
                    child: source,
                  ),
                ),
              ),
            ),
          ),
        ],
      ),
    );
  }
}
