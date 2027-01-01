// SPDX-License-Identifier: Apache-2.0
package dev.askaeth.aetherui

import androidx.compose.animation.core.animateFloatAsState
import androidx.compose.animation.core.tween
import androidx.compose.foundation.background
import androidx.compose.foundation.horizontalScroll
import androidx.compose.foundation.isSystemInDarkTheme
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.selection.selectable
import androidx.compose.foundation.selection.selectableGroup
import androidx.compose.foundation.selection.toggleable
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.draw.shadow
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.graphics.compositeOver
import androidx.compose.ui.semantics.Role
import androidx.compose.ui.semantics.contentDescription
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.unit.dp

val LocalAetherTheme = staticCompositionLocalOf { AetherTheme() }

fun AetherTheme.color(role: AetherRole): Color = Color(rgb(role) or 0xff000000.toInt())
private val AetherTheme.primary get() = color(AetherRole.Primary)
private val AetherTheme.ink get() = color(AetherRole.Text)
private val AetherTheme.shape get() = RoundedCornerShape(controlRadius.dp)

@Composable
fun AetherProvider(theme: AetherTheme = AetherTheme(), content: @Composable () -> Unit) {
    val dark = theme.dark ?: isSystemInDarkTheme()
    val resolved = theme.copy(dark = dark)
    val base = if (dark) darkColorScheme() else lightColorScheme()
    val scheme = base.copy(
        primary = resolved.primary, onPrimary = resolved.color(AetherRole.OnPrimary),
        surface = resolved.color(AetherRole.Surface), onSurface = resolved.ink,
        background = resolved.color(AetherRole.Bg), onBackground = resolved.ink,
        error = resolved.color(AetherRole.Danger), onError = resolved.color(AetherRole.OnDanger)
    )
    CompositionLocalProvider(LocalAetherTheme provides resolved, LocalContentColor provides resolved.ink) {
        MaterialTheme(colorScheme = scheme, content = content)
    }
}

@Composable
fun AetherCard(
    modifier: Modifier = Modifier, container: Boolean? = null,
    content: @Composable ColumnScope.() -> Unit
) {
    val t = LocalAetherTheme.current
    val shape = RoundedCornerShape(t.panelRadius.dp)
    val panel = if (t.showsContainer(container)) {
        // Composite against a known color, never a translucent layer over arbitrary text.
        val fill = t.color(AetherRole.Surface).copy(alpha = t.opacity).compositeOver(t.color(AetherRole.Soft))
        Modifier.shadow(4.dp, shape).background(fill, shape)
    } else Modifier
    Column(modifier.then(panel).padding(t.padding.dp), content = content)
}

@Composable
fun AetherButton(
    title: String, modifier: Modifier = Modifier, enabled: Boolean = true,
    danger: Boolean = false, onClick: () -> Unit
) {
    val t = LocalAetherTheme.current
    Button(
        onClick = onClick, enabled = enabled, shape = t.shape,
        modifier = modifier.heightIn(min = maxOf(48, t.controlHeight).dp),
        colors = ButtonDefaults.buttonColors(
            containerColor = if (danger) t.color(AetherRole.Danger) else t.primary,
            contentColor = t.color(if (danger) AetherRole.OnDanger else AetherRole.OnPrimary)
        )
    ) { Text(title) }
}

@Composable
fun AetherBadge(text: String, modifier: Modifier = Modifier, tone: AetherTone = AetherTone.Primary) {
    val t = LocalAetherTheme.current
    Text(text, color = t.color(tone.ink), style = MaterialTheme.typography.labelMedium,
        modifier = modifier.background(t.color(tone.fill), RoundedCornerShape(t.microRadius.dp))
            .padding(horizontal = 10.dp, vertical = 5.dp))
}

@Composable
fun AetherNotice(message: String, modifier: Modifier = Modifier, tone: AetherTone = AetherTone.Primary) {
    val t = LocalAetherTheme.current
    Text(message, color = t.color(tone.ink), modifier = modifier.fillMaxWidth()
        .background(t.color(tone.fill), t.shape).padding(12.dp))
}

@Composable
fun AetherTextField(
    title: String, value: String, onValueChange: (String) -> Unit,
    modifier: Modifier = Modifier, error: String? = null, enabled: Boolean = true
) {
    val t = LocalAetherTheme.current
    val fill = t.color(if (error == null) AetherRole.Soft else AetherRole.DangerSoft)
    TextField(value, onValueChange, modifier = modifier, label = { Text(title) },
        enabled = enabled, singleLine = true, shape = t.shape, isError = error != null,
        supportingText = if (error != null) ({ Text(error) }) else null,
        colors = TextFieldDefaults.colors(
            focusedContainerColor = fill, unfocusedContainerColor = fill, errorContainerColor = fill,
            unfocusedIndicatorColor = Color.Transparent, focusedIndicatorColor = t.primary
        ))
}

@Composable
fun AetherSwitch(
    title: String, checked: Boolean, onCheckedChange: (Boolean) -> Unit,
    modifier: Modifier = Modifier, enabled: Boolean = true
) {
    val t = LocalAetherTheme.current
    Row(modifier.heightIn(min = 48.dp).toggleable(
        value = checked, enabled = enabled, role = Role.Switch, onValueChange = onCheckedChange
    ), verticalAlignment = Alignment.CenterVertically) {
        Text(title, color = t.ink.copy(alpha = if (enabled) 1f else .5f), modifier = Modifier.weight(1f))
        Switch(checked, onCheckedChange = null, enabled = enabled,
            colors = SwitchDefaults.colors(checkedTrackColor = t.primary,
                checkedThumbColor = t.color(AetherRole.OnPrimary)))
    }
}

@Composable
fun AetherSlider(
    title: String, value: Float, onValueChange: (Float) -> Unit,
    modifier: Modifier = Modifier, enabled: Boolean = true
) {
    val t = LocalAetherTheme.current
    val state = rememberSliderState()
    state.value = value.coerceIn(0f, 1f)
    Slider(state, onValueChange = onValueChange, enabled = enabled,
        modifier = modifier.semantics { contentDescription = title },
        colors = SliderDefaults.colors(thumbColor = t.primary, activeTrackColor = t.primary))
}

@Composable
fun AetherProgress(title: String, value: Float, modifier: Modifier = Modifier) {
    val t = LocalAetherTheme.current
    val current by animateFloatAsState(value.coerceIn(0f, 1f), tween(t.slow), label = "progress")
    LinearProgressIndicator(progress = { current }, color = t.primary, trackColor = t.color(AetherRole.Soft),
        modifier = modifier.fillMaxWidth().semantics { contentDescription = title })
}

@Composable
fun AetherDivider(modifier: Modifier = Modifier) {
    HorizontalDivider(modifier = modifier, color = LocalAetherTheme.current.color(AetherRole.Border))
}

@Composable
fun AetherTabs(
    options: List<String>, selected: Int, onSelected: (Int) -> Unit, modifier: Modifier = Modifier
) {
    val t = LocalAetherTheme.current
    Row(modifier.selectableGroup().horizontalScroll(rememberScrollState()),
        horizontalArrangement = Arrangement.spacedBy(4.dp)) {
        options.forEachIndexed { index, title ->
            val active = selected == index
            Box(Modifier.clip(t.shape).background(if (active) t.primary else t.color(AetherRole.Soft))
                .selectable(active, role = Role.Tab) { onSelected(index) }
                .heightIn(min = 48.dp).padding(horizontal = 14.dp), contentAlignment = Alignment.Center) {
                Text(title, color = if (active) t.color(AetherRole.OnPrimary) else t.ink)
            }
        }
    }
}
