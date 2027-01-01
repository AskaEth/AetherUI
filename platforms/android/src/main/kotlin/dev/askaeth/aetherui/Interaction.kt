// SPDX-License-Identifier: Apache-2.0
package dev.askaeth.aetherui

import androidx.compose.animation.core.*
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.selection.selectable
import androidx.compose.foundation.selection.selectableGroup
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.runtime.saveable.rememberSaveableStateHolder
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.focus.FocusRequester
import androidx.compose.ui.focus.focusRequester
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.graphicsLayer
import androidx.compose.ui.semantics.*
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp

data class AetherItem(
    val id: String, val title: String,
    val icon: String = if (title.isEmpty()) "" else String(Character.toChars(title.codePointAt(0))),
    val enabled: Boolean = true, val checked: Boolean = false, val badge: String? = null
)

@Composable
fun AetherSidebar(
    title: String, items: List<AetherItem>, selected: String, onSelected: (String) -> Unit,
    collapsed: Boolean, onCollapsedChange: ((Boolean) -> Unit)?,
    modifier: Modifier = Modifier, container: Boolean? = null,
    fields: (@Composable ColumnScope.() -> Unit)? = null
) {
    val t = LocalAetherTheme.current
    val width by animateFloatAsState(if (collapsed) 64f else 212f, tween(t.slow), label = "sidebar")
    val holder = rememberSaveableStateHolder()
    val shell = if (t.showsContainer(container)) t.color(AetherRole.Surface) else Color.Transparent
    Column(modifier.width(width.dp).fillMaxHeight().clip(RoundedCornerShape(t.panelRadius.dp))
        .background(shell).padding(8.dp)) {
        Row(Modifier.fillMaxWidth().heightIn(min = 48.dp), verticalAlignment = Alignment.CenterVertically) {
            if (onCollapsedChange != null) {
                val label = if (collapsed) "展开侧栏" else "折叠侧栏"
                Box(Modifier.size(48.dp).clip(RoundedCornerShape(t.controlRadius.dp))
                    .clickable(role = Role.Button) { onCollapsedChange(!collapsed) }
                    .semantics { contentDescription = label }, contentAlignment = Alignment.Center) {
                    Text(if (collapsed) "›" else "‹", Modifier.clearAndSetSemantics {},
                        style = MaterialTheme.typography.headlineSmall)
                }
            }
            if (!collapsed) Text(title, maxLines = 1, overflow = TextOverflow.Ellipsis)
        }
        Column(Modifier.verticalScroll(rememberScrollState()), verticalArrangement = Arrangement.spacedBy(4.dp)) {
            Column(Modifier.selectableGroup(), verticalArrangement = Arrangement.spacedBy(4.dp)) {
                items.forEach { item ->
                    key(item.id) {
                        val active = item.id == selected
                        val fg = t.color(if (active) AetherRole.OnPrimary else AetherRole.Text)
                            .copy(alpha = if (item.enabled) 1f else .45f)
                        Row(Modifier.fillMaxWidth().heightIn(min = 48.dp).clip(RoundedCornerShape(t.controlRadius.dp))
                            .background(if (active) t.color(AetherRole.Primary) else Color.Transparent)
                            .selectable(active, enabled = item.enabled, role = Role.Tab) { onSelected(item.id) }
                            .semantics { if (collapsed) contentDescription = item.title },
                            verticalAlignment = Alignment.CenterVertically) {
                            Box(Modifier.size(48.dp), contentAlignment = Alignment.Center) {
                                Text(item.icon, Modifier.clearAndSetSemantics {}, color = fg, maxLines = 1)
                            }
                            if (!collapsed) {
                                Text(item.title, Modifier.weight(1f), color = fg, maxLines = 1,
                                    overflow = TextOverflow.Ellipsis)
                                item.badge?.let { Text(it, Modifier.padding(end = 8.dp), color = fg, maxLines = 1) }
                            }
                        }
                    }
                }
            }
            if (fields != null && !collapsed && width > 208f) {
                holder.SaveableStateProvider("fields") { Column(content = fields) }
            }
        }
    }
}

@Composable
private fun Popup(
    label: String, title: String, items: List<AetherItem>, selected: String?,
    modifier: Modifier, enabled: Boolean, onAction: (String) -> Unit
) {
    var open by remember { mutableStateOf(false) }
    val active = enabled && items.any { it.enabled }
    val t = LocalAetherTheme.current
    LaunchedEffect(active) { if (!active) open = false }
    Box(modifier) {
        TextButton(
            onClick = { open = true }, enabled = active,
            modifier = Modifier.heightIn(min = 48.dp).semantics {
                if (selected != null) contentDescription = label
                stateDescription = if (open) "已展开" else "已收起"
            },
            shape = RoundedCornerShape(t.controlRadius.dp),
            colors = ButtonDefaults.textButtonColors(containerColor = t.color(AetherRole.Soft))
        ) {
            Text(title, Modifier.weight(1f, fill = false), maxLines = 1, overflow = TextOverflow.Ellipsis)
            Text(" ▾", Modifier.clearAndSetSemantics {})
        }
        DropdownMenu(expanded = open && active, onDismissRequest = { open = false },
            shape = RoundedCornerShape(t.controlRadius.dp), containerColor = t.color(AetherRole.Surface)) {
            items.forEach { item ->
                val marked = if (selected != null) selected == item.id else item.checked
                key(item.id) {
                    DropdownMenuItem(
                        text = { Text(item.title) }, enabled = item.enabled,
                        modifier = Modifier.semantics { this.selected = marked },
                        trailingIcon = if (marked) ({ Text("✓", Modifier.clearAndSetSemantics {}) }) else null,
                        onClick = { open = false; onAction(item.id) }
                    )
                }
            }
        }
    }
}

@Composable
fun AetherMenu(title: String, items: List<AetherItem>, modifier: Modifier = Modifier,
               enabled: Boolean = true, onAction: (String) -> Unit) =
    Popup(title, title, items, null, modifier, enabled, onAction)

@Composable
fun AetherSelect(title: String, items: List<AetherItem>, selected: String, modifier: Modifier = Modifier,
                 enabled: Boolean = true, onSelected: (String) -> Unit) =
    Popup(title, items.firstOrNull { it.id == selected }?.title ?: title, items, selected,
        modifier, enabled, onSelected)

@Composable
fun AetherDialog(
    title: String, onDismiss: () -> Unit, closeLabel: String = "关闭",
    content: @Composable ColumnScope.() -> Unit
) {
    val t = LocalAetherTheme.current
    AlertDialog(onDismissRequest = onDismiss, title = { Text(title) },
        text = { Column(Modifier.verticalScroll(rememberScrollState()), content = content) },
        shape = RoundedCornerShape(t.panelRadius.dp), containerColor = t.color(AetherRole.Surface),
        confirmButton = { AetherButton(closeLabel, onClick = onDismiss) })
}

@Composable
fun AetherConfirmDialog(
    title: String, message: String, onDismiss: () -> Unit, onConfirm: () -> Unit,
    confirm: String = "确定", cancel: String = "取消", danger: Boolean = false
) {
    val t = LocalAetherTheme.current
    val cancelFocus = remember { FocusRequester() }
    AlertDialog(onDismissRequest = onDismiss, title = { Text(title) }, text = { Text(message) },
        shape = RoundedCornerShape(t.panelRadius.dp), containerColor = t.color(AetherRole.Surface),
        dismissButton = {
            TextButton(onClick = onDismiss, modifier = Modifier.focusRequester(cancelFocus)) { Text(cancel) }
            LaunchedEffect(Unit) { cancelFocus.requestFocus() }
        },
        confirmButton = { AetherButton(confirm, danger = danger, onClick = onConfirm) })
}

internal enum class PageStep { Immediate, Exit, Enter }

internal data class Frame<K>(val page: K, val step: PageStep)

internal fun <K> pageFrame(current: K, target: K, reduced: Boolean) = when {
    reduced -> Frame(target, PageStep.Immediate)
    current != target -> Frame(current, PageStep.Exit)
    else -> Frame(current, PageStep.Enter)
}

/** Keep state that must outlive a page in its caller. Only mount the latest destination. */
@Composable
fun <K : Any> AetherView(page: K, modifier: Modifier = Modifier, content: @Composable (K) -> Unit) {
    val t = LocalAetherTheme.current
    var current by remember { mutableStateOf(page) }
    val latest by rememberUpdatedState(page)
    val opacity = remember { Animatable(1f) }
    var rising by remember { mutableStateOf(false) }
    val frame = pageFrame(current, page, t.reducedMotion)
    // Keep the same job when a different target replaces a pending target.
    LaunchedEffect(frame) {
        when (frame.step) {
            PageStep.Immediate -> {
                current = latest
                rising = false
                opacity.snapTo(1f)
            }
            PageStep.Exit -> {
                rising = false
                opacity.animateTo(0f, tween(AetherTokens.exit, easing = FastOutLinearInEasing))
                current = latest
                rising = true
            }
            PageStep.Enter -> {
                opacity.animateTo(1f, tween(AetherTokens.enter, easing = LinearOutSlowInEasing))
                rising = false
            }
        }
    }
    Box(modifier.graphicsLayer {
        alpha = if (frame.step == PageStep.Immediate) 1f else opacity.value
        translationY = if (rising) AetherTokens.rise.dp.toPx() * (1 - alpha) else 0f
    }) {
        key(frame.page) { content(frame.page) }
    }
}
