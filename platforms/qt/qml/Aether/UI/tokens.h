// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

#pragma once

#include <QObject>
#include <QVariantMap>
#include <QtQml/qqmlregistration.h>

class AetherTokens : public QObject
{
    Q_OBJECT
    QML_ELEMENT
    QML_SINGLETON
    Q_PROPERTY(QVariantMap data READ data CONSTANT)

public:
    explicit AetherTokens(QObject *parent = nullptr);
    QVariantMap data() const { return m_data; }

private:
    QVariantMap m_data;
};
