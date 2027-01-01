// SPDX-License-Identifier: Apache-2.0
import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'input_style.dart';
import 'theme.dart';
import 'tokens.dart';
import 'widgets.dart';

class _Field extends StatelessWidget {
  const _Field(this.title, this.value, this.icon, this.open, {this.node});
  final FocusNode? node;
  final String title, value;
  final Widget icon;
  final VoidCallback? open;
  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return TextButton(
      focusNode: node,
      onPressed: open,
      style: TextButton.styleFrom(
        minimumSize: Size(48, t.controlHeight),
        animationDuration: t.fast,
        backgroundColor: t.color(AetherRole.soft),
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(t.controlRadius),
        ),
      ),
      child: Row(
        mainAxisSize: MainAxisSize.min,
        spacing: 10,
        children: [
          icon,
          Flexible(
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              mainAxisSize: MainAxisSize.min,
              children: [
                Text(title, style: Theme.of(context).textTheme.labelSmall),
                Text(value),
              ],
            ),
          ),
        ],
      ),
    );
  }
}

String _digits(int value) => value.toString().padLeft(2, '0');

/// Compares calendar days, ignoring hours and minutes.
class AetherDatePicker extends StatelessWidget {
  const AetherDatePicker(
    this.title, {
    super.key,
    required this.value,
    required this.onChanged,
    this.firstDate,
    this.lastDate,
  });
  final String title;
  final DateTime value;
  final DateTime? firstDate, lastDate;
  final ValueChanged<DateTime>? onChanged;

  @override
  Widget build(BuildContext context) {
    final day = DateUtils.dateOnly(value);
    final first = DateUtils.dateOnly(firstDate ?? DateTime(1900));
    final last = DateUtils.dateOnly(lastDate ?? DateTime(2100, 12, 31));
    final initial = day.isBefore(first)
        ? first
        : day.isAfter(last)
        ? last
        : day;
    final t = AetherTheme.of(context);
    return _Field(
      title,
      '${day.year}-${_digits(day.month)}-${_digits(day.day)}',
      const Icon(Icons.calendar_today_outlined),
      onChanged == null || last.isBefore(first)
          ? null
          : () async {
              final picked = await showDatePicker(
                context: context,
                initialDate: initial,
                firstDate: first,
                lastDate: last,
                helpText: title,
                confirmText: '确定',
                cancelText: '取消',
                builder: (context, child) => DatePickerTheme(
                  data: DatePickerTheme.of(context).copyWith(
                    backgroundColor: t.color(AetherRole.surface),
                    shape: RoundedRectangleBorder(
                      borderRadius: BorderRadius.circular(t.panelRadius),
                    ),
                  ),
                  child: child!,
                ),
              );
              if (context.mounted && picked != null && picked != day)
                onChanged?.call(picked);
            },
    );
  }
}

String _time(int value, bool seconds) => [
  _digits(value ~/ 3600),
  _digits(value ~/ 60 % 60),
  if (seconds) _digits(value % 60),
].join(':');

/// All values are in seconds since midnight. Steps are anchored at minimum.
class AetherTimePicker extends StatelessWidget {
  const AetherTimePicker(
    this.title, {
    super.key,
    required this.value,
    required this.onChanged,
    this.minimum = 0,
    this.maximum = 86399,
    this.step = 60,
  }) : assert(
         minimum >= 0 &&
             minimum <= value &&
             value <= maximum &&
             maximum < 86400,
       ),
       assert(step > 0);
  final String title;
  final int value, minimum, maximum, step;
  final ValueChanged<int>? onChanged;
  bool get seconds => value % 60 != 0 || minimum % 60 != 0 || step % 60 != 0;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return _Field(
      title,
      _time(value, seconds),
      const Icon(Icons.schedule),
      onChanged == null
          ? null
          : () async {
              final result = await showDialog<int>(
                context: context,
                animationStyle: t.reducedMotion
                    ? AnimationStyle.noAnimation
                    : null,
                builder: (_) => _TimeDialog(this),
              );
              if (context.mounted && result != null && result != value)
                onChanged?.call(result);
            },
    );
  }
}

class _TimeDialog extends StatefulWidget {
  const _TimeDialog(this.input);
  final AetherTimePicker input;
  @override
  State<_TimeDialog> createState() => _TimeState();
}

class _TimeState extends State<_TimeDialog> {
  AetherTimePicker get spec => widget.input;
  late final text = TextEditingController(
    text: _time(spec.value, spec.seconds),
  );
  int? get parsed {
    final parts = text.text.trim().split(':');
    if (parts.length != (spec.seconds ? 3 : 2) ||
        parts.any((s) => !RegExp(r'^\d{1,2}$').hasMatch(s)))
      return null;
    final n = parts.map(int.parse).toList();
    if (n.first >= 24 || n.skip(1).any((x) => x >= 60)) return null;
    final result = n.first * 3600 + n[1] * 60 + (spec.seconds ? n.last : 0);
    return result >= spec.minimum && result <= spec.maximum ? result : null;
  }

  void adjust(int delta) {
    final value = parsed ?? spec.value;
    final index = (value - spec.minimum) / spec.step;
    final next = (delta > 0 ? index.floor() + 1 : index.ceil() - 1).clamp(
      0,
      (spec.maximum - spec.minimum) ~/ spec.step,
    );
    setState(
      () => text.text = _time(spec.minimum + next * spec.step, spec.seconds),
    );
  }

  @override
  void dispose() {
    text.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final valid = parsed;
    final aligned = valid != null && (valid - spec.minimum) % spec.step == 0;
    final last =
        spec.minimum + ((spec.maximum - spec.minimum) ~/ spec.step) * spec.step;
    final format = spec.seconds ? 'HH:mm:ss' : 'HH:mm';
    void submit() {
      if (aligned) Navigator.pop(context, valid);
    }

    return _Editor(spec.title, aligned ? submit : null, [
      Focus(
        onKeyEvent: (_, e) {
          if (e is KeyUpEvent || !text.value.composing.isCollapsed)
            return KeyEventResult.ignored;
          if (e.logicalKey == LogicalKeyboardKey.arrowUp) {
            adjust(1);
          } else if (e.logicalKey == LogicalKeyboardKey.arrowDown) {
            adjust(-1);
          } else {
            return KeyEventResult.ignored;
          }
          return KeyEventResult.handled;
        },
        child: TextField(
          controller: text,
          autofocus: true,
          keyboardType: TextInputType.datetime,
          decoration: inputDecoration(
            AetherTheme.of(context),
            format,
            error: aligned
                ? null
                : valid == null
                ? '请按 $format 输入范围内的时间'
                : '每次间隔 ${spec.step} 秒',
          ),
          onChanged: (_) => setState(() {}),
          onSubmitted: (_) => submit(),
        ),
      ),
      Wrap(
        crossAxisAlignment: WrapCrossAlignment.center,
        alignment: WrapAlignment.center,
        children: [
          IconButton(
            tooltip: '减少时间',
            onPressed: valid != null && valid <= spec.minimum
                ? null
                : () => adjust(-1),
            icon: const Icon(Icons.remove),
          ),
          Text(
            '${_time(spec.minimum, spec.seconds)} – ${_time(last, spec.seconds)}',
          ),
          IconButton(
            tooltip: '增加时间',
            onPressed: valid != null && valid >= last ? null : () => adjust(1),
            icon: const Icon(Icons.add),
          ),
        ],
      ),
    ]);
  }
}

String _hex(Color c) =>
    '#${c.toARGB32().toRadixString(16).padLeft(8, '0').toUpperCase()}';

Widget _preview(Color c) => Container(
  width: 28,
  height: 28,
  decoration: BoxDecoration(
    color: c,
    shape: BoxShape.circle,
    border: Border.all(color: const Color(0x55808080)),
  ),
);

/// Edits an sRGB color. Eight-digit hex strings are in ARGB order.
class AetherColorPicker extends StatelessWidget {
  const AetherColorPicker(
    this.title, {
    super.key,
    required this.value,
    required this.onChanged,
  });
  final String title;
  final Color value;
  final ValueChanged<Color>? onChanged;
  @override
  Widget build(BuildContext context) => _Field(
    title,
    _hex(value),
    _preview(value),
    onChanged == null
        ? null
        : () async {
            final result = await showDialog<Color>(
              context: context,
              animationStyle: AetherTheme.of(context).reducedMotion
                  ? AnimationStyle.noAnimation
                  : null,
              builder: (_) => _ColorDialog(title, value),
            );
            if (context.mounted &&
                result != null &&
                result.toARGB32() != value.toARGB32())
              onChanged?.call(result);
          },
  );
}

class _ColorDialog extends StatefulWidget {
  const _ColorDialog(this.title, this.value);
  final String title;
  final Color value;
  @override
  State<_ColorDialog> createState() => _ColorState();
}

class _ColorState extends State<_ColorDialog> {
  late Color color = widget.value;
  late final text = TextEditingController(text: _hex(color));
  bool valid = true;
  void parse(String input) {
    final hex = input.trim().replaceFirst(RegExp('^#'), '');
    setState(() {
      valid = RegExp(r'^(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$').hasMatch(hex);
      if (valid)
        color = Color(int.parse(hex.length == 6 ? 'FF$hex' : hex, radix: 16));
    });
  }

  void setChannel(int shift, int v) {
    setState(() {
      valid = true;
      color = Color((color.toARGB32() & ~(255 << shift)) | (v << shift));
      text.text = _hex(color);
    });
  }

  @override
  void dispose() {
    text.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return _Editor(
      widget.title,
      valid ? () => Navigator.pop(context, color) : null,
      [
        Row(
          spacing: 10,
          children: [
            _preview(color),
            Expanded(
              child: TextField(
                controller: text,
                decoration: inputDecoration(
                  AetherTheme.of(context),
                  '十六进制',
                  error: valid ? null : '请输入 RRGGBB 或 AARRGGBB',
                ),
                onChanged: parse,
              ),
            ),
          ],
        ),
        for (final (label, shift) in const [
          ('红', 16),
          ('绿', 8),
          ('蓝', 0),
          ('透明度', 24),
        ])
          Builder(
            builder: (_) {
              final v = (color.toARGB32() >> shift) & 255;
              return Column(
                crossAxisAlignment: CrossAxisAlignment.stretch,
                children: [
                  Text('$label  $v'),
                  Semantics(
                    label: label,
                    child: Slider(
                      value: v.toDouble(),
                      max: 255,
                      divisions: 255,
                      onChanged: (n) => setChannel(shift, n.round()),
                    ),
                  ),
                ],
              );
            },
          ),
      ],
    );
  }
}

class _Editor extends StatelessWidget {
  const _Editor(this.title, this.apply, this.children);
  final String title;
  final VoidCallback? apply;
  final List<Widget> children;
  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return AlertDialog(
      title: Text(title),
      scrollable: true,
      insetPadding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
      backgroundColor: t.color(AetherRole.surface),
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(t.panelRadius),
      ),
      content: SizedBox(
        width: 340,
        child: Column(
          mainAxisSize: MainAxisSize.min,
          spacing: 12,
          children: children,
        ),
      ),
      actions: [
        TextButton(
          onPressed: () => Navigator.pop(context),
          child: const Text('取消'),
        ),
        AetherButton('确定', onPressed: apply),
      ],
    );
  }
}

String _format(SingleActivator? shortcut) {
  if (shortcut == null) return '未设置';
  return [
    if (shortcut.control) 'Ctrl',
    if (shortcut.alt) 'Alt',
    if (shortcut.shift) 'Shift',
    if (shortcut.meta) 'Meta',
    shortcut.trigger.keyLabel,
  ].join(' + ');
}

/// Records one logical key and its modifiers. The host registers the result.
class AetherKeySequenceEdit extends StatefulWidget {
  const AetherKeySequenceEdit(
    this.title, {
    super.key,
    required this.value,
    required this.onChanged,
  });
  final String title;
  final SingleActivator? value;
  final ValueChanged<SingleActivator?>? onChanged;
  @override
  State<AetherKeySequenceEdit> createState() => _Recorder();
}

class _Recorder extends State<AetherKeySequenceEdit> {
  bool recording = false;
  final node = FocusNode();
  @override
  void dispose() {
    node.dispose();
    super.dispose();
  }

  @override
  void didUpdateWidget(AetherKeySequenceEdit oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (widget.onChanged == null) recording = false;
  }

  static final modifiers = {
    LogicalKeyboardKey.controlLeft,
    LogicalKeyboardKey.controlRight,
    LogicalKeyboardKey.shiftLeft,
    LogicalKeyboardKey.shiftRight,
    LogicalKeyboardKey.altLeft,
    LogicalKeyboardKey.altRight,
    LogicalKeyboardKey.metaLeft,
    LogicalKeyboardKey.metaRight,
  };

  KeyEventResult record(FocusNode _, KeyEvent e) {
    if (!recording ||
        widget.onChanged == null ||
        e.logicalKey == LogicalKeyboardKey.tab)
      return KeyEventResult.ignored;
    if (e is! KeyDownEvent || modifiers.contains(e.logicalKey))
      return KeyEventResult.handled;
    final key = e.logicalKey;
    setState(() => recording = false);
    if (key != LogicalKeyboardKey.escape) {
      final keys = HardwareKeyboard.instance;
      widget.onChanged!(
        key == LogicalKeyboardKey.backspace || key == LogicalKeyboardKey.delete
            ? null
            : SingleActivator(
                key,
                control: keys.isControlPressed,
                shift: keys.isShiftPressed,
                alt: keys.isAltPressed,
                meta: keys.isMetaPressed,
              ),
      );
    }
    return KeyEventResult.handled;
  }

  @override
  Widget build(BuildContext context) => Focus(
    canRequestFocus: false,
    onKeyEvent: record,
    onFocusChange: (hasFocus) {
      if (!hasFocus && recording) setState(() => recording = false);
    },
    child: _Field(
      widget.title,
      recording ? '请按快捷键…' : _format(widget.value),
      const Icon(Icons.keyboard_outlined),
      widget.onChanged == null
          ? null
          : () {
              node.requestFocus();
              setState(() => recording = true);
            },
      node: node,
    ),
  );
}
