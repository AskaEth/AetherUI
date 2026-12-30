// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

#include "tokens.h"

#include <QFile>
#include <QJsonDocument>
#include <QJsonObject>

AetherTokens::AetherTokens(QObject *parent) : QObject(parent)
{
    QFile file(QStringLiteral(":/aether/tokens.json"));
    if (!file.open(QIODevice::ReadOnly))
        qFatal("Cannot open Aether design tokens");
    const auto root = QJsonDocument::fromJson(file.readAll()).object();
    if (!root.value("palettes").isObject() || !root.value("motion").isObject())
        qFatal("Malformed Aether design tokens");
    m_data = root.toVariantMap();
}
