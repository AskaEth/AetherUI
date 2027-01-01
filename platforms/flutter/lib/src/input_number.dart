// SPDX-License-Identifier: Apache-2.0
import 'dart:math' as math;

import 'package:flutter/services.dart';
import 'package:material_ui/material_ui.dart';

import 'input_style.dart';
import 'theme.dart';
import 'tokens.dart';

/// Numeric drafts commit on blur, submit, or stepping. Invalid drafts revert.
class AetherInputNumber extends StatefulWidget {
  const AetherInputNumber(
    this.title, {
    super.key,
    required this.value,
    required this.onChanged,
    this.min = double.negativeInfinity,
    this.max = double.infinity,
    this.step = 1,
    this.error,
  }) : assert(value > double.negativeInfinity && value < double.infinity),
       assert(min <= value && value <= max),
       assert(step > 0 && step < double.infinity);

  final String title;
  final String? error;
  final double value, min, max, step;
  final ValueChanged<double>? onChanged;

  @override
  State<AetherInputNumber> createState() => _AetherInputNumberState();
}

class _AetherInputNumberState extends State<AetherInputNumber> {
  late final _text = TextEditingController(text: _format(widget.value));
  late final _focus = FocusNode(onKeyEvent: _key)..addListener(_focusChanged);

  static String _format(double value) =>
      value == 0 ? '0' : value.toString().replaceFirst(RegExp(r'\.0$'), '');

  double get _draft {
    final parsed = double.tryParse(_text.text.trim().replaceAll(',', '.'));
    if (parsed == null || !parsed.isFinite) return widget.value;
    return parsed.clamp(widget.min, widget.max);
  }

  void _display(double value) {
    final text = _format(value);
    _text.value = TextEditingValue(
      text: text,
      selection: TextSelection.collapsed(offset: text.length),
    );
  }

  @override
  void didUpdateWidget(AetherInputNumber oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (oldWidget.value != widget.value || widget.onChanged == null) {
      if (_text.text != _format(widget.value)) _display(widget.value);
    }
  }

  void _focusChanged() {
    if (!_focus.hasFocus && widget.onChanged != null) _commit();
  }

  static int _decimals(double value) {
    final parts = value.toString().split('e');
    final dot = parts.first.indexOf('.');
    final fraction = dot < 0 ? 0 : parts.first.length - dot - 1;
    return math.max(
      0,
      fraction - (parts.length > 1 ? int.parse(parts.last) : 0),
    );
  }

  double _step(int direction) {
    final value = _draft;
    final next = (value + direction * widget.step).clamp(
      widget.min,
      widget.max,
    );
    if (!next.isFinite) return value;
    if (next == widget.min || next == widget.max) return next;
    // Round at the operands' decimal scale, preserving all integer digits.
    final places = math.max(_decimals(value), _decimals(widget.step));
    return places > 20 ? next : double.parse(next.toStringAsFixed(places));
  }

  void _commit([int direction = 0]) {
    if (widget.onChanged == null) return;
    final value = direction == 0 ? _draft : _step(direction);
    _display(value);
    if (value != widget.value) widget.onChanged!(value);
  }

  KeyEventResult _key(FocusNode _, KeyEvent event) {
    if (event is KeyUpEvent || !_text.value.composing.isCollapsed) {
      return KeyEventResult.ignored;
    }
    final key = event.logicalKey;
    if (key == LogicalKeyboardKey.escape) {
      _display(widget.value);
    } else if (key == LogicalKeyboardKey.arrowUp ||
        key == LogicalKeyboardKey.arrowDown) {
      _commit(key == LogicalKeyboardKey.arrowUp ? 1 : -1);
    } else {
      return KeyEventResult.ignored;
    }
    return KeyEventResult.handled;
  }

  Widget _button(int direction) => ValueListenableBuilder<TextEditingValue>(
    valueListenable: _text,
    builder: (context, _, _) => IconButton(
      tooltip: direction > 0 ? '增加${widget.title}' : '减少${widget.title}',
      onPressed: widget.onChanged != null && _step(direction) != _draft
          ? () => _commit(direction)
          : null,
      icon: Icon(direction > 0 ? Icons.add : Icons.remove, size: 20),
    ),
  );

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return TextField(
      enabled: widget.onChanged != null,
      focusNode: _focus,
      controller: _text,
      textAlign: TextAlign.center,
      keyboardType: TextInputType.numberWithOptions(
        signed: widget.min < 0,
        decimal: true,
      ),
      textInputAction: TextInputAction.done,
      onTapOutside: (_) => _focus.unfocus(),
      style: TextStyle(color: t.color(AetherRole.text)),
      decoration: inputDecoration(
        t,
        widget.title,
        error: widget.error,
      ).copyWith(prefixIcon: _button(-1), suffixIcon: _button(1)),
    );
  }

  @override
  void dispose() {
    _focus.dispose();
    _text.dispose();
    super.dispose();
  }
}
