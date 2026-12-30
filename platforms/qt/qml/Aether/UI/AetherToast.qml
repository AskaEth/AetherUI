// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

pragma ComponentBehavior: Bound
import QtQuick
import QtQuick.Templates as T

// Own the messages in the caller's lifetime, even though they render above the page.
Column {
    id: stack
    property int timeout: 3600
    readonly property int count: messages.count
    parent: T.Overlay.overlay
    z: 1
    spacing: 8
    width: parent ? Math.max(0, Math.min(340, parent.width - 32)) : 0
    x: parent ? parent.width - width - 16 : 0
    y: parent ? parent.height - height - 16 : 0

    function show(text, tone = "info") {
        if (messages.count >= 3) messages.remove(0)
        messages.append({body: text, severity: tone})
    }

    ListModel { id: messages }
    Repeater {
        model: messages
        AetherAlert {
            id: message
            required property int index
            required property string body
            required property string severity
            width: stack.width
            text: body
            tone: severity
            dismissible: true
            onDismissed: if (index >= 0) messages.remove(index)
            HoverHandler { id: hover }
            Timer {
                interval: stack.timeout
                running: stack.timeout > 0 && !hover.hovered && !message.activeFocus
                onTriggered: message.dismissed()
            }
            NumberAnimation on opacity {
                from: 0
                to: 1
                duration: AetherTheme.fast
            }
        }
    }
}
