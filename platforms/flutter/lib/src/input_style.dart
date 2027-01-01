// SPDX-License-Identifier: Apache-2.0
import 'package:material_ui/material_ui.dart';

import 'theme.dart';
import 'tokens.dart';

InputDecoration inputDecoration(
  AetherTheme theme,
  String label, {
  String? error,
  String? hint,
}) {
  final shape = OutlineInputBorder(
    borderRadius: BorderRadius.circular(theme.controlRadius),
    borderSide: BorderSide.none,
  );
  final danger = theme.color(AetherRole.danger);
  return InputDecoration(
    labelText: label,
    hintText: hint,
    errorText: error,
    errorMaxLines: 3,
    filled: true,
    fillColor: theme.color(
      error == null ? AetherRole.soft : AetherRole.dangerSoft,
    ),
    border: shape,
    focusedBorder: shape.copyWith(
      borderSide: BorderSide(color: theme.color(AetherRole.primary), width: 2),
    ),
    errorBorder: shape.copyWith(borderSide: BorderSide(color: danger)),
    focusedErrorBorder: shape.copyWith(
      borderSide: BorderSide(color: danger, width: 2),
    ),
  );
}
