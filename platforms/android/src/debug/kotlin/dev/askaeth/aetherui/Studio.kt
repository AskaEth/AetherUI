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
    AetherProvider(AetherTheme(radius = AetherRadius.entries[radius], containers = containers)) {
        Column(Modifier.fillMaxSize().verticalScroll(rememberScrollState()).padding(16.dp)) {
            AetherCard(Modifier.fillMaxWidth()) {
                Column(verticalArrangement = Arrangement.spacedBy(12.dp)) {
                    Text("专注计划")
                    AetherBadge(if (saved) "已保存" else "编辑中",
                        tone = if (saved) AetherTone.Success else AetherTone.Primary)
                    AetherTabs(listOf("默认", "柔和", "直角"), radius, { radius = it })
                    AetherSwitch("容器表面", containers, { containers = it })
                    AetherDivider()
                    AetherTextField("任务", title, { title = it; saved = false }, Modifier.fillMaxWidth(),
                        error = if (title.isBlank()) "请输入任务" else null)
                    AetherSlider("进度", progress, { progress = it; saved = false })
                    AetherProgress("完成比例", progress)
                    AetherNotice("已完成 ${(progress * 100).toInt()}%")
                    AetherButton("保存计划", enabled = title.isNotBlank()) { saved = true }
                }
            }
        }
    }
}
