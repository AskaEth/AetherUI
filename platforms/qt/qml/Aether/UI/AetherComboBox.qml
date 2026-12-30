// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick

SearchInput {
    property int currentIndex: -1
    signal activated(int index)
    display: label(currentIndex)
    marked: currentIndex < 0 ? [] : [currentIndex]
    placeholderText: qsTr("搜索选项…")
    onPicked: index => {
        currentIndex = index
        activated(index)
    }
}
