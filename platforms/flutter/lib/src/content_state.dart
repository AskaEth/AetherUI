// SPDX-License-Identifier: Apache-2.0
import 'package:material_ui/material_ui.dart';

import 'theme.dart';
import 'tokens.dart';
import 'widgets.dart';

/// A placeholder for a collection with no results. Omit the action for a
/// read-only state, or provide a way to create content or clear a filter.
class AetherEmptyState extends StatelessWidget {
  const AetherEmptyState(
    this.title, {
    super.key,
    this.description,
    this.icon = Icons.inbox_outlined,
    this.action,
    this.container,
  });

  final String title;
  final String? description;
  final IconData icon;
  final Widget? action;
  final bool? container;

  @override
  Widget build(BuildContext context) =>
      _Message(title, description, icon, action, container, error: false);
}

/// A failed operation. Only offer retry when the host can perform it.
class AetherErrorState extends StatelessWidget {
  const AetherErrorState(
    this.title, {
    super.key,
    this.description,
    this.onRetry,
    this.retryLabel = '重试',
    this.container,
  });

  final String title, retryLabel;
  final String? description;
  final VoidCallback? onRetry;
  final bool? container;

  @override
  Widget build(BuildContext context) => _Message(
    title,
    description,
    Icons.error_outline,
    onRetry == null ? null : AetherButton(retryLabel, onPressed: onRetry),
    container,
    error: true,
  );
}

class _Message extends StatelessWidget {
  const _Message(
    this.title,
    this.description,
    this.icon,
    this.action,
    this.container, {
    required this.error,
  });

  final String title;
  final String? description;
  final IconData icon;
  final Widget? action;
  final bool? container;
  final bool error;

  @override
  Widget build(BuildContext context) {
    final t = AetherTheme.of(context);
    final tone = error ? AetherTone.danger : AetherTone.primary;
    return AetherCard(
      container: container,
      child: Column(
        mainAxisSize: MainAxisSize.min,
        spacing: 12,
        children: [
          Container(
            decoration: BoxDecoration(
              color: t.color(tone.fill),
              borderRadius: BorderRadius.circular(t.controlRadius),
            ),
            padding: const EdgeInsets.all(12),
            child: Icon(icon, color: t.color(tone.ink), size: 28),
          ),
          Semantics(
            liveRegion: error,
            container: true,
            child: Column(
              spacing: 6,
              crossAxisAlignment: CrossAxisAlignment.stretch,
              children: [
                Text(
                  title,
                  textAlign: TextAlign.center,
                  style: Theme.of(context).textTheme.titleMedium
                      ?.copyWith(fontWeight: FontWeight.w600),
                ),
                if (description != null && description!.isNotEmpty)
                  Text(
                    description!,
                    textAlign: TextAlign.center,
                    style: TextStyle(color: t.color(AetherRole.muted)),
                  ),
              ],
            ),
          ),
          if (action != null) action!,
        ],
      ),
    );
  }
}
