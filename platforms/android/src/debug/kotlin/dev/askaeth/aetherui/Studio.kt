// SPDX-License-Identifier: Apache-2.0
package dev.askaeth.aetherui

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.Text
import androidx.compose.runtime.*
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp

@Composable
fun AetherStudio() {
    var radius by rememberSaveable { mutableIntStateOf(0) }
    var containers by rememberSaveable { mutableStateOf(true) }
    var title by rememberSaveable { mutableStateOf("晨间阅读") }
    var progress by rememberSaveable { mutableFloatStateOf(.4f) }
    var saved by rememberSaveable { mutableStateOf(false) }
    var duration by rememberSaveable { mutableStateOf("25") }
    var page by rememberSaveable { mutableStateOf("plan") }
    var collapsed by rememberSaveable { mutableStateOf(false) }
    var reduced by rememberSaveable { mutableStateOf(false) }
    var dialog by rememberSaveable { mutableStateOf("") }
    val pages = listOf(AetherItem("plan", "计划", "✎"), AetherItem("summary", "概览", "◎"))
    val durations = listOf("15", "25", "45").map { AetherItem(it, "$it 分钟") }
    AetherProvider(AetherTheme(radius = AetherRadius.entries[radius], containers = containers,
        reducedMotion = reduced)) {
        BoxWithConstraints(Modifier.fillMaxSize().padding(12.dp)) {
            val wide = maxWidth >= 600.dp
            Row(horizontalArrangement = Arrangement.spacedBy(12.dp)) {
                if (wide) {
                    AetherSidebar("专注", pages, page, { page = it }, collapsed, { collapsed = it }) {
                        AetherSwitch("减少动效", reduced, { reduced = it })
                    }
                }
                Column(Modifier.weight(1f)) {
                    Row(Modifier.fillMaxWidth(), horizontalArrangement = Arrangement.SpaceBetween) {
                        if (!wide) AetherSelect("页面", pages, page) { page = it }
                        else Spacer(Modifier.weight(1f))
                        AetherMenu("更多", listOf(
                            AetherItem("help", "使用说明"), AetherItem("reset", "重置计划"),
                            AetherItem("export", "导出", enabled = false)
                        )) { dialog = it }
                    }
                    Spacer(Modifier.height(12.dp))
                    AetherView(page, Modifier.weight(1f)) { key ->
                        Column(Modifier.verticalScroll(rememberScrollState())) {
                            AetherCard(Modifier.fillMaxWidth()) {
                                Column(verticalArrangement = Arrangement.spacedBy(12.dp)) {
                                    Text(if (key == "plan") "专注计划" else "专注概览")
                                    AetherBadge(if (saved) "已保存" else "编辑中",
                                        tone = if (saved) AetherTone.Success else AetherTone.Primary)
                                    if (key == "plan") {
                                        AetherTabs(listOf("默认", "柔和", "直角"), radius, { radius = it })
                                        AetherSwitch("容器表面", containers, { containers = it })
                                        AetherDivider()
                                        AetherTextField("任务", title, { title = it; saved = false },
                                            Modifier.fillMaxWidth(), error = if (title.isBlank()) "请输入任务" else null)
                                        AetherSelect("专注时长", durations, duration) { duration = it; saved = false }
                                        AetherSlider("进度", progress, { progress = it; saved = false })
                                    } else {
                                        Text(title.ifBlank { "未命名" })
                                        Text("$duration 分钟")
                                    }
                                    AetherProgress("完成比例", progress)
                                    AetherNotice("已完成 ${(progress * 100).toInt()}%")
                                    if (key == "plan") AetherButton("保存计划", enabled = title.isNotBlank()) {
                                        saved = true
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        when (dialog) {
            "help" -> AetherDialog("使用说明", { dialog = "" }) {
                Text("编辑任务和时长，切换到概览查看进度。")
            }
            "reset" -> AetherConfirmDialog("重置计划？", "清除任务和进度，保留外观设置。",
                onDismiss = { dialog = "" }, confirm = "重置", danger = true,
                onConfirm = {
                    dialog = ""; title = ""; duration = "25"; progress = 0f; saved = false; page = "plan"
                })
        }
    }
}
