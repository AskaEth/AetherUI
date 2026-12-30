// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

#pragma once

#include <QStandardItemModel>
#include <QtQml/qqmlregistration.h>

// Only the example owns these records. AetherTreeView accepts a standard item model.
class ProjectModel : public QStandardItemModel
{
    Q_OBJECT
    QML_ELEMENT
public:
    explicit ProjectModel(QObject *parent = nullptr) : QStandardItemModel(parent)
    {
        for (const QString &title : {tr("设计资源"), tr("项目文档"), tr("归档")}) {
            auto *folder = new QStandardItem(title);
            appendRow(folder);
            const QStringList labels = folder->row() == 0 ? QStringList{tr("柔彩色卡"), tr("图标集")}
                : folder->row() == 1 ? QStringList{tr("使用指南"), tr("更新记录")} : QStringList{tr("初版草图")};
            for (const QString &label : labels)
                folder->appendRow(new QStandardItem(label));
        }
    }
};
