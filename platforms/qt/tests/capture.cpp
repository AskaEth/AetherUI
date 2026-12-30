// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

#include <QDir>
#include <QImageWriter>
#include <QQmlApplicationEngine>
#include <QQuickItem>
#include <QQuickStyle>
#include <QQuickWindow>
#include <QTest>

// Use the same compiled gallery as the desktop executable, with a fresh session.
int main(int argc, char **argv)
{
    QGuiApplication app(argc, argv);
    if (argc != 2)
        qFatal("Usage: aether-qt-capture <output-directory>");
    const QDir output(app.arguments().at(1));
    if (!output.mkpath("thumbs"))
        qFatal("Cannot create the screenshot directory");
    QQuickStyle::setStyle("Basic");
    QQmlApplicationEngine engine;
    engine.setInitialProperties({
        {"themeMode", QStringLiteral("light")},
        {"width", 1160}, {"height", 896},
        {"platformName", app.platformName()},
        {"qtVersion", QString::fromLatin1(qVersion())}
    });
    engine.loadFromModule("Aether.Gallery", "Main");
    auto *window = qobject_cast<QQuickWindow *>(engine.rootObjects().value(0));
    if (!window || !QTest::qWaitForWindowExposed(window))
        qFatal("Cannot show the gallery");
    auto item = [window](const QString &name) {
        auto *control = window->findChild<QQuickItem *>(name);
        if (!control)
            qFatal("Missing control %s", qPrintable(name));
        return control;
    };
    auto *sidebar = item("sidebar");
    auto *view = item("view");
    auto page = [&](int index) {
        sidebar->setProperty("currentIndex", index);
        if (!QTest::qWaitFor([&] { return !view->property("running").toBool(); }))
            qFatal("Page transition did not finish");
        window->grabWindow();
    };
    auto click = [&](const QString &name, double x = .5) {
        auto *control = item(name);
        const auto point = control->mapToScene({control->width() * x, control->height() / 2}).toPoint();
        if (!control->isVisible() || !window->contentItem()->contains(point))
            qFatal("Control out of view: %s", qPrintable(name));
        QTest::mouseClick(window, Qt::LeftButton, Qt::NoModifier, point);
        QTest::mouseMove(window, QPoint(1, 1));
    };
    auto capture = [&](const QString &name) {
        for (const QString mode : {QStringLiteral("light"), QStringLiteral("dark")}) {
            window->setProperty("themeMode", mode);
            QTest::qWait(420);
            const auto frame = window->grabWindow();
            if (frame.isNull() || qAbs(window->width() - 1160) > 4 || qAbs(window->height() - 896) > 4)
                qFatal("Unexpected capture size %dx%d, check the desktop scale", window->width(), window->height());
            // Qt's WebP plugin uses lossless encoding at quality 100.
            QImageWriter writer(output.filePath(name + "-" + mode + ".webp"), "webp");
            writer.setQuality(100);
            if (!writer.write(frame))
                qFatal("%s", qPrintable(writer.errorString()));
            QImageWriter thumb(output.filePath("thumbs/" + name + "-" + mode + ".webp"), "webp");
            thumb.setQuality(85);
            if (!thumb.write(frame.scaledToWidth(400, Qt::SmoothTransformation)))
                qFatal("%s", qPrintable(thumb.errorString()));
            qInfo() << name << mode << frame.size();
        }
        window->setProperty("themeMode", "light");
    };

    QTest::mouseMove(window, QPoint(1, 1));
    page(0);
    capture("controls");
    page(1);
    capture("form");
    page(2);
    capture("selection");
    page(3);
    click("toastButton");
    capture("feedback");
    page(4);
    capture("materials");
    page(5);
    capture("motion");
    page(6);
    capture("table");
    page(7);
    capture("desktop");
    click("commandButton");
    capture("commands");
    QTest::keyClick(window, Qt::Key_Escape);
    page(8);
    capture("files");
    page(9);
    item("scheduledDate")->setProperty("value", QDate(2026, 12, 18).startOfDay());
    click("scheduledDate");
    capture("calendar");
    QTest::keyClick(window, Qt::Key_Escape);
    page(10);
    capture("dashboard");
    click("dashboardSections-nav", .8);
    QTest::qWait(520);
    capture("inspector");
    page(11);
    capture("charts");
    click("chartTypes", .85);
    click("toggleChartData");
    capture("bars");
    page(12);
    item("movie-screen");
    capture("media");
}
