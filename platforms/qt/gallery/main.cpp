// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

#include <QGuiApplication>
#include <QIcon>
#include <QQmlApplicationEngine>
#include <QQuickStyle>
#include <QSettings>

int main(int argc, char *argv[])
{
    QGuiApplication app(argc, argv);
    app.setApplicationName(QStringLiteral("Aether UI"));
    app.setWindowIcon(QIcon(QStringLiteral(":/gallery/mark.svg")));
    QQuickStyle::setStyle(QStringLiteral("Basic"));

    QSettings preferences(QStringLiteral("AskaEth"), QStringLiteral("AetherGallery"));
    const auto mode = preferences.value(QStringLiteral("themeMode"), QStringLiteral("system")).toString();
    QQmlApplicationEngine engine;
    engine.setInitialProperties({
        {"themeMode", mode == "dark" || mode == "light" ? mode : QStringLiteral("system")},
        {"platformName", QGuiApplication::platformName()},
        {"qtVersion", QString::fromLatin1(qVersion())}
    });
    engine.loadFromModule("Aether.Gallery", "Main");
    if (engine.rootObjects().isEmpty())
        return 1;
    auto *window = engine.rootObjects().first();
    QObject::connect(&app, &QCoreApplication::aboutToQuit, window, [&preferences, window] {
        preferences.setValue(QStringLiteral("themeMode"), window->property("themeMode"));
    });
    return app.exec();
}
