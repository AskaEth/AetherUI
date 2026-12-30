// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

import QtQuick

AetherChart {
    property var values: []
    compact: true
    series: [{name: title, values: values}]
}
