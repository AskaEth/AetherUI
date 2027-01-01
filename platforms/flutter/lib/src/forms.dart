// SPDX-License-Identifier: Apache-2.0
import 'package:material_ui/material_ui.dart';

import 'input_style.dart';
import 'theme.dart';
import 'tokens.dart';

/// Pass null as the value for a mixed selection when tristate is enabled.
class AetherCheckBox extends StatelessWidget {
  const AetherCheckBox(
    this.title, {
    super.key,
    required this.value,
    required this.onChanged,
    this.tristate = false,
  }) : assert(tristate || value != null);

  final String title;
  final bool? value;
  final bool tristate;
  final ValueChanged<bool?>? onChanged;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return CheckboxListTile(
      value: value,
      tristate: tristate,
      onChanged: onChanged,
      title: Text(title),
      activeColor: t.color(AetherRole.primary),
      checkColor: t.color(AetherRole.onPrimary),
      contentPadding: EdgeInsets.zero,
      controlAffinity: ListTileControlAffinity.leading,
      checkboxShape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(t.microRadius.clamp(0, 6)),
      ),
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(t.controlRadius),
      ),
    );
  }
}

/// Place related buttons inside one Flutter RadioGroup<T> for keyboard navigation.
class AetherRadioButton<T> extends StatelessWidget {
  const AetherRadioButton(
    this.title, {
    super.key,
    required this.value,
    this.enabled = true,
  });

  final String title;
  final T value;
  final bool enabled;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return RadioListTile<T>(
      value: value,
      enabled: enabled,
      title: Text(title),
      activeColor: t.color(AetherRole.primary),
      contentPadding: EdgeInsets.zero,
      controlAffinity: ListTileControlAffinity.leading,
      shape: RoundedRectangleBorder(
        borderRadius: BorderRadius.circular(t.controlRadius),
      ),
    );
  }
}

class AetherTextArea extends StatelessWidget {
  const AetherTextArea(
    this.title, {
    super.key,
    this.controller,
    this.initialValue,
    this.onChanged,
    this.focusNode,
    this.hint,
    this.error,
    this.validator,
    this.enabled = true,
    this.readOnly = false,
    this.minLines = 3,
    this.maxLines = 6,
    this.maxLength,
  }) : assert(controller == null || initialValue == null),
       assert(minLines > 0 && (maxLines == null || maxLines >= minLines)),
       assert(maxLength == null || maxLength > 0);

  final String title;
  final String? hint, error, initialValue;
  final TextEditingController? controller;
  final FocusNode? focusNode;
  final ValueChanged<String>? onChanged;
  final FormFieldValidator<String>? validator;
  final bool enabled, readOnly;
  final int minLines;
  final int? maxLines, maxLength;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    return TextFormField(
      controller: controller,
      initialValue: initialValue,
      focusNode: focusNode,
      onChanged: onChanged,
      validator: validator,
      enabled: enabled,
      readOnly: readOnly,
      minLines: minLines,
      maxLines: maxLines,
      maxLength: maxLength,
      keyboardType: TextInputType.multiline,
      textInputAction: TextInputAction.newline,
      textAlignVertical: TextAlignVertical.top,
      style: TextStyle(color: t.color(AetherRole.text)),
      decoration: inputDecoration(
        t,
        title,
        hint: hint,
        error: error,
      ).copyWith(alignLabelWithHint: true),
    );
  }
}

/// Layout for a label, any child control, and one validation or help message.
/// Keep the same child subtree when a horizontal field wraps on narrow screens.
class AetherFormField extends StatelessWidget {
  const AetherFormField(
    this.label, {
    super.key,
    required this.child,
    this.hint,
    this.error,
    this.mandatory = false,
    this.direction = Axis.vertical,
    this.labelWidth = 116,
  }) : assert(labelWidth > 0);

  final String label;
  final String? hint, error;
  final bool mandatory;
  final Axis direction;
  final double labelWidth;
  final Widget child;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final invalid = error?.isNotEmpty ?? false;
    final message = invalid ? error : hint;
    return LayoutBuilder(
      builder: (context, size) {
        final horizontal =
            direction == Axis.horizontal &&
            size.maxWidth.isFinite &&
            size.maxWidth >= labelWidth + 16 + 200;
        return Flex(
          direction: horizontal ? Axis.horizontal : Axis.vertical,
          crossAxisAlignment: CrossAxisAlignment.start,
          mainAxisSize: MainAxisSize.min,
          spacing: horizontal ? 16 : 6,
          children: [
            SizedBox(
              width: horizontal ? labelWidth : null,
              child: Padding(
                padding: EdgeInsets.only(top: horizontal ? 12 : 0),
                child: Text(
                  mandatory ? '$label *' : label,
                  semanticsLabel: mandatory ? '$label，必填' : label,
                  style: TextStyle(
                    fontWeight: FontWeight.w600,
                    color: t.color(
                      invalid ? AetherRole.danger : AetherRole.text,
                    ),
                  ),
                ),
              ),
            ),
            Flexible(
              flex: horizontal ? 1 : 0,
              fit: FlexFit.tight,
              child: Column(
                mainAxisSize: MainAxisSize.min,
                crossAxisAlignment: CrossAxisAlignment.stretch,
                spacing: 6,
                children: [
                  child,
                  if (message != null && message.isNotEmpty)
                    Semantics(
                      liveRegion: invalid,
                      child: Text(
                        message,
                        style: TextStyle(
                          fontSize: 13,
                          color: t.color(
                            invalid ? AetherRole.danger : AetherRole.muted,
                          ),
                        ),
                      ),
                    ),
                ],
              ),
            ),
          ],
        );
      },
    );
  }
}
