// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

#pragma once

#include <QObject>
#include <QUrl>
#include <QColor>
#include <QQuickTextDocument>
#include <QtQml/qqmlregistration.h>

class AetherPlatform : public QObject
{
    Q_OBJECT
    QML_ELEMENT
    QML_SINGLETON
    Q_PROPERTY(bool systemDark READ systemDark NOTIFY schemeChanged)

public:
    explicit AetherPlatform(QObject *parent = nullptr);
    bool systemDark() const;
    Q_INVOKABLE QString keySequence(int key, int modifiers) const;
    Q_INVOKABLE void highlightCode(QQuickTextDocument *source, const QString &language,
                                   const QColor &keyword, const QColor &literal, const QColor &comment) const;
    Q_INVOKABLE QString localName(const QUrl &url) const;

signals:
    void schemeChanged();
};
