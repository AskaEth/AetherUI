// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

#include <QClipboard>
#include <QDir>
#include <QDragEnterEvent>
#include <QInputMethodEvent>
#include <QMimeData>
#include <QQmlApplicationEngine>
#include <QQuickItem>
#include <QQuickStyle>
#include <QQuickWindow>
#include <QSGRendererInterface>
#include <QtTest>

class GalleryTest : public QObject
{
    Q_OBJECT
    QQmlApplicationEngine engine;
    QQuickWindow *window = nullptr;
    QObject *theme = nullptr;
    QStringList errors;

    QQuickItem *find(const QString &name, QQuickItem *parent = nullptr)
    {
        if (!parent)
            parent = window->contentItem();
        if (parent->objectName() == name)
            return parent;
        for (auto *child : parent->childItems())
            if (auto *match = find(name, child))
                return match;
        return nullptr;
    }

    void click(const QString &name, double fraction = 0.5)
    {
        auto *item = find(name);
        QVERIFY2(item && item->isVisible(), qPrintable(name));
        const auto center = item->mapToScene(QPointF(item->width() * fraction, item->height() / 2)).toPoint();
        QVERIFY2(window->contentItem()->boundingRect().contains(center), qPrintable(name));
        QTest::mouseClick(window, Qt::LeftButton, Qt::NoModifier, center);
    }

    void capture(const QString &name)
    {
        const auto dir = qEnvironmentVariable("AETHER_SNAPSHOT_DIR");
        if (dir.isEmpty())
            return;
        QTest::qWait(300);
        const auto image = window->grabWindow();
        QVERIFY(!image.isNull());
        QVERIFY(image.save(QDir(dir).filePath(name + ".png")));
    }

    void settle()
    {
        auto *view = find("view");
        QVERIFY(view);
        QTRY_VERIFY(!view->property("running").toBool());
        // A covered Wayland window may have no compositor frame callbacks.
        // Complete the pending layout before measuring a control for a click.
        QVERIFY(!window->grabWindow().isNull());
    }

    void goTo(int index)
    {
        auto *entry = find(QStringLiteral("navigation-%1").arg(index));
        QVERIFY(entry);
        entry->forceActiveFocus(Qt::TabFocusReason);
        QTest::keyClick(window, Qt::Key_Space);
        settle();
        QCOMPARE(find("sidebar")->property("currentIndex").toInt(), index);
    }

private slots:
    void initTestCase()
    {
        QQuickStyle::setStyle("Basic");
        connect(&engine, &QQmlEngine::warnings, this, [this](const QList<QQmlError> &warnings) {
            for (const auto &warning : warnings)
                errors.append(warning.toString());
        });
        engine.setInitialProperties({
            {"themeMode", QStringLiteral("light")},
            {"platformName", QGuiApplication::platformName()},
            {"qtVersion", QString::fromLatin1(qVersion())}
        });
        engine.loadFromModule("Aether.Gallery", "Main");
        QVERIFY(!engine.rootObjects().isEmpty());
        window = qobject_cast<QQuickWindow *>(engine.rootObjects().first());
        QVERIFY(window);
        window->resize(1160, 770);
        QVERIFY(QTest::qWaitForWindowExposed(window));
        theme = engine.singletonInstance<QObject *>("Aether.UI", "AetherTheme");
        QVERIFY(theme);
        settle();
    }

    void appearance()
    {
        capture("overview");
        QCOMPARE(theme->property("languageVersion").toString(), QString("0.1.0"));
        QCOMPARE(theme->property("primaryInk").value<QColor>(), QColor(Qt::white));
        for (const auto &name : {"default", "ice", "blush", "twilight", "midnight"}) {
            theme->setProperty("paletteName", name);
            for (bool dark : {false, true}) {
                theme->setProperty("dark", dark);
                const auto ink = theme->property("ink").value<QColor>();
                const auto bg = theme->property("background").value<QColor>();
                QVERIFY(ink.isValid() && bg.isValid());
                QCOMPARE(ink.lightness() > bg.lightness(), dark);
            }
        }
        theme->setProperty("paletteName", "default");
        theme->setProperty("dark", false);
        click("themeButton");
        QVERIFY(theme->property("dark").toBool());
        capture("dark");
        click("themeButton");
        click("collapseButton");
        QVERIFY(find("sidebar")->property("collapsed").toBool());
        click("collapseButton");
        click("radii");
        QCOMPARE(theme->property("panelRadius").toInt(), 10);
        QCOMPARE(theme->property("controlRadius").toInt(), 6);
        click("radii", .85);
        QCOMPARE(theme->property("panelRadius").toInt(), 0);
        click("radii", .15);
        QCOMPARE(theme->property("panelRadius").toInt(), 24);
    }

    void sidebarMotion()
    {
        auto *rail = find("sidebar");
        QVERIFY(rail);
        QTRY_VERIFY(!rail->property("transitioning").toBool());
        settle();
        QCOMPARE(rail->width(), 212);
        QSignalSpy progress(rail, SIGNAL(expansionChanged()));
        click("collapseButton", .12);
        QVERIFY(rail->property("transitioning").toBool());
        QTest::qWait(65);
        settle();
        const auto intermediate = rail->property("expansion").toReal();
        QVERIFY(intermediate >= 0 && intermediate < 1);
        click("collapseButton", .12);
        QTRY_VERIFY(!rail->property("transitioning").toBool());
        settle();
        QCOMPARE(rail->width(), 212);
        QVERIFY(progress.count() > 2);
        click("collapseButton", .12);
        QTRY_VERIFY(!rail->property("transitioning").toBool());
        settle();
        QCOMPARE(rail->width(), 72);
        capture("collapsed");
        click("collapseButton");
        QVERIFY(rail->property("transitioning").toBool());
        theme->setProperty("reducedMotion", true);
        settle();
        QCOMPARE(rail->width(), 212);
        click("collapseButton", .12);
        QVERIFY(!rail->property("transitioning").toBool());
        settle();
        QCOMPARE(rail->width(), 72);
        click("collapseButton");
        settle();
        QCOMPARE(rail->width(), 212);
        theme->setProperty("reducedMotion", false);
    }

    void timerModeAndDensity()
    {
        click("timerMode", .85);
        QCOMPARE(find("timerMode")->property("currentIndex").toInt(), 2);
        auto *timer = find("startTimer");
        QVERIFY(timer);
        QCOMPARE(timer->property("text").toString(), QStringLiteral("开始休息"));
        click("navigation-1");
        settle();
        click("navigation-0");
        settle();
        QCOMPARE(find("timerMode")->property("currentIndex").toInt(), 2);
        click("timerMode", .15);
        QCOMPARE(find("timerMode")->property("currentIndex").toInt(), 0);
        QCOMPARE(find("startTimer")->property("text").toString(), QStringLiteral("开始专注"));
        for (const auto &density : {"spacious", "compact", "comfortable"}) {
            theme->setProperty("density", density);
            const int expected = theme->property("metrics").toMap()["controlHeight"].toInt();
            QCOMPARE(find("timerMode")->implicitHeight(), expected);
            // Force a layout pass even if a Wayland compositor withholds frames
            // from a fully covered test window.
            QVERIFY(!window->grabWindow().isNull());
            QCOMPARE(find("timerMode")->height(), expected);
        }
    }

    void inputAndNavigation()
    {
        click("taskField");
        auto *field = find("taskField");
        QVERIFY(field && field->hasActiveFocus());
        QInputMethodEvent preedit("zhuan", {});
        QCoreApplication::sendEvent(field, &preedit);
        QCOMPARE(field->property("preeditText").toString(), QString("zhuan"));
        QInputMethodEvent commit;
        commit.setCommitString(QStringLiteral("专注"));
        QCoreApplication::sendEvent(field, &commit);
        QCOMPARE(field->property("text").toString(), QStringLiteral("专注"));
        click("startTimer");
        QPointer<QQuickItem> old = field;
        click("navigation-1");
        QVERIFY(find("view")->property("running").toBool());
        settle();
        QVERIFY(!old);
        QVERIFY(find("nameField"));
        QCOMPARE(find("nameField")->property("text").toString(), QStringLiteral("专注"));
        capture("input");
        find("navigation-1")->forceActiveFocus(Qt::TabFocusReason);
        QTest::keyClick(window, Qt::Key_Down);
        settle();
        QCOMPARE(find("sidebar")->property("currentIndex").toInt(), 2);
        QVERIFY(find("categorySelect"));
        click("navigation-4");
        settle();
        auto *surface = find("surfacePreview");
        QVERIFY(surface);
        const auto graphics = window->rendererInterface()->graphicsApi();
        QCOMPARE(surface->property("blurred").toBool(), graphics != QSGRendererInterface::Software);
        auto *badge = find("renderBackend");
        QVERIFY(badge && badge->isVisible());
        if (graphics == QSGRendererInterface::Software)
            QCOMPARE(badge->property("text").toString(), QString("软件渲染"));
        if (graphics == QSGRendererInterface::OpenGL)
            QCOMPARE(badge->property("text").toString(), QString("OpenGL"));
        capture("materials");
        click("palette-blush");
        QCOMPARE(theme->property("paletteName").toString(), QString("blush"));
        theme->setProperty("reducedTransparency", true);
        QVERIFY(surface->property("opaque").toBool());
        QVERIFY(!surface->property("blurred").toBool());
        theme->setProperty("reducedTransparency", false);
        theme->setProperty("paletteName", "default");
        click("navigation-0");
        settle();
        QCOMPARE(find("taskField")->property("text").toString(), QStringLiteral("专注"));
        QCOMPARE(find("startTimer")->property("text").toString(), QStringLiteral("暂停"));
        click("startTimer");
    }

    void interruptedTransitions()
    {
        click("navigation-4");
        settle();
        click("navigation-0");
        click("navigation-1");
        click("navigation-5");
        settle();
        QVERIFY(find("motionTabs"));
        QVERIFY(!find("nameField"));
        capture("motion");
        click("navigation-1");
        click("navigation-5");
        settle();
        QVERIFY(find("motionTabs"));
        click("navigation-1");
        theme->setProperty("reducedMotion", true);
        QVERIFY(!find("view")->property("running").toBool());
        QVERIFY(find("nameField"));
        click("navigation-0");
        QVERIFY(!find("view")->property("running").toBool());
        QVERIFY(find("taskField"));
        theme->setProperty("reducedMotion", false);
    }

    void editNotesAndDuration()
    {
        click("navigation-1");
        settle();
        click("taskNotes");
        auto *notes = find("taskNotes");
        QVERIFY(notes && notes->hasActiveFocus());
        auto *number = find("durationNumber");
        auto *slider = find("durationSlider");
        QVERIFY(number && slider);
        const auto numberPosition = number->mapToScene(QPointF());
        QInputMethodEvent paste;
        paste.setCommitString(QStringLiteral("一行很长的备注\n").repeated(45));
        QCoreApplication::sendEvent(notes, &paste);
        settle();
        QCOMPARE(notes->property("lineCount").toInt(), 46);
        QCOMPARE(number->mapToScene(QPointF()), numberPosition);
        QVERIFY(QMetaObject::invokeMethod(notes, "selectAll"));

        const auto text = QStringLiteral("第一行\n第二行");
        QInputMethodEvent commit;
        commit.setCommitString(text);
        QCoreApplication::sendEvent(notes, &commit);
        QCOMPARE(notes->property("text").toString(), text);

        click("durationNumber", .87);
        QCOMPARE(number->property("value").toInt(), 26);
        QCOMPARE(slider->property("value").toInt(), 26);
        click("durationNumber");
        QTest::keyClick(window, Qt::Key_Down);
        QCOMPARE(slider->property("value").toInt(), 25);
        click("durationSlider", .99);
        QCOMPARE(number->property("value").toInt(), 60);
        click("durationNumber");
        QTest::keyClick(window, Qt::Key_Up);
        QCOMPARE(number->property("value").toInt(), 60);
        click("navigation-0");
        settle();
        click("navigation-1");
        settle();
        QCOMPARE(find("taskNotes")->property("text").toString(), text);
        // An unapplied draft must not reset a running timer.
        QCOMPARE(find("durationNumber")->property("value").toInt(), 25);
        click("navigation-0");
        settle();
    }

    void selection()
    {
        click("navigation-2");
        settle();
        auto *all = find("allDays");
        auto *select = find("categorySelect");
        QVERIFY(all && select && find("priority-2") && find("day-0"));
        QCOMPARE(all->property("checkState").toInt(), int(Qt::PartiallyChecked));
        click("allDays");
        QCOMPARE(all->property("checkState").toInt(), int(Qt::Checked));
        QVERIFY(find("day-6")->property("checked").toBool());
        click("allDays");
        QCOMPARE(all->property("checkState").toInt(), int(Qt::Unchecked));
        QVERIFY(!find("day-0")->property("checked").toBool());
        find("day-0")->forceActiveFocus(Qt::TabFocusReason);
        QTest::keyClick(window, Qt::Key_Space);
        QCOMPARE(all->property("checkState").toInt(), int(Qt::PartiallyChecked));
        click("priority-2");
        QVERIFY(!find("priority-1")->property("checked").toBool());
        QVERIFY(find("priority-2")->property("checked").toBool());
        capture("selection");

        click("categorySelect");
        auto *popup = select->property("popup").value<QObject *>();
        QVERIFY(popup);
        QTRY_VERIFY(popup->property("visible").toBool());
        capture("dropdown");
        QTest::keyClick(window, Qt::Key_Down);
        QTest::keyClick(window, Qt::Key_Return);
        QTRY_VERIFY(!popup->property("visible").toBool());
        QCOMPARE(select->property("currentIndex").toInt(), 1);
        click("navigation-0");
        settle();
        click("navigation-2");
        settle();
        QCOMPARE(find("categorySelect")->property("currentIndex").toInt(), 1);
        QVERIFY(find("priority-2")->property("checked").toBool());
        QVERIFY(find("day-0")->property("checked").toBool());
        click("navigation-0");
        settle();
    }

    void feedback()
    {
        click("navigation-3");
        settle();
        auto *toasts = find("toasts");
        QVERIFY(toasts && find("clearButton"));
        capture("feedback");

        click("popoverButton");
        QTRY_VERIFY(find("categorySummary") && find("categorySummary")->isVisible());
        QTest::keyClick(window, Qt::Key_Escape);
        QTRY_VERIFY(!find("categorySummary"));
        click("detailsButton");
        QTRY_VERIFY(find("closeDrawer") && find("closeDrawer")->hasActiveFocus());
        capture("drawer");
        QTest::keyClick(window, Qt::Key_Escape);
        QTRY_VERIFY(!find("closeDrawer"));
        QVERIFY(find("detailsButton")->hasActiveFocus());

        click("renameButton");
        QTRY_VERIFY(find("renameField") && find("renameField")->hasActiveFocus());
        const auto original = find("renameField")->property("text").toString();
        QCOMPARE(find("renameField")->property("selectedText").toString(), original);
        QTest::keyClick(window, Qt::Key_A);
        QTest::keyClick(window, Qt::Key_Escape);
        QTRY_VERIFY(!find("renameField"));
        click("renameButton");
        QTRY_VERIFY(find("renameField") && find("renameField")->hasActiveFocus());
        QCOMPARE(find("renameField")->property("text").toString(), original);
        QCOMPARE(find("renameField")->property("selectedText").toString(), original);
        QTest::keyClick(window, Qt::Key_B);
        QTest::keyClick(window, Qt::Key_Return);
        QTRY_VERIFY(!find("renameField"));

        click("clearButton");
        QTRY_VERIFY(find("cancelButton") && find("cancelButton")->hasActiveFocus());
        capture("confirm");
        QTest::keyClick(window, Qt::Key_Escape);
        QTRY_VERIFY(!find("confirmButton"));
        QVERIFY(find("clearButton")->isEnabled());
        click("clearButton");
        QTRY_VERIFY(find("cancelButton") && find("cancelButton")->hasActiveFocus());
        settle();
        click("confirmButton");
        QTRY_VERIFY(!find("confirmButton"));
        QVERIFY(!find("clearButton")->isEnabled());
        QCOMPARE(toasts->property("count").toInt(), 1);

        toasts->setProperty("timeout", 0);
        for (int i = 0; i < 4; ++i)
            click("toastButton");
        QCOMPARE(toasts->property("count").toInt(), 3);
        QVERIFY(find("toastButton")->hasActiveFocus());
        capture("toasts");
        toasts->setProperty("timeout", 150);
        QTRY_COMPARE(toasts->property("count").toInt(), 0);
        click("navigation-2");
        settle();
        QVERIFY(!find("day-0")->property("checked").toBool());
        click("navigation-0");
        settle();
        QCOMPARE(find("taskField")->property("text").toString(), QString("b"));
    }

    void themeModes()
    {
        for (const auto &mode : {"Dark", "Dark", "System", "Light"}) {
            click("appearanceButton");
            const QString item = QStringLiteral("theme") + mode;
            QTRY_VERIFY(find(item) && find(item)->isVisible());
            settle();
            if (window->property("themeMode").toString() == QStringLiteral("dark")) {
                QVERIFY(find("themeDark")->property("checked").toBool());
                QVERIFY(!find("themeLight")->property("checked").toBool());
                capture("darkMenu");
            }
            click(item);
            QTRY_VERIFY(!find(item));
            QCOMPARE(window->property("themeMode").toString(), QString(mode).toLower());
            const bool dark = QString(mode) == "System" ? theme->property("systemDark").toBool()
                                                       : QString(mode) == "Dark";
            QCOMPARE(theme->property("dark").toBool(), dark);
        }
    }

    void dataAndStates()
    {
        click("navigation-6");
        settle();
        auto *table = find("tasksTable");
        auto *pager = find("taskPager");
        auto *list = find("taskIndex");
        QVERIFY(table && pager && list);
        QCOMPARE(table->property("count").toInt(), 4);
        QCOMPARE(pager->property("pageCount").toInt(), 10);
        capture("data");
        click("nextPage");
        QCOMPARE(pager->property("currentPage").toInt(), 2);
        QCOMPARE(list->property("currentIndex").toInt(), 4);
        click("sort-minutes");
        QCOMPARE(table->property("sortKey").toString(), QString("minutes"));
        QCOMPARE(pager->property("currentPage").toInt(), 1);
        click("sort-minutes");
        QVERIFY(table->property("descending").toBool());
        list->forceActiveFocus(Qt::TabFocusReason);
        QTest::keyClick(window, Qt::Key_End);
        QTest::keyClick(window, Qt::Key_Return);
        QCOMPARE(pager->property("currentPage").toInt(), 10);
        QCOMPARE(table->property("count").toInt(), 1);
        QVERIFY(!find("nextPage")->isEnabled());

        click("dataModes", .375);
        settle();
        QVERIFY(find("loadingRing") && find("loadingRing")->isVisible());
        capture("loading");
        click("dataModes", .625);
        settle();
        click("emptyTasks-action");
        QVERIFY(table->isVisible());
        click("dataModes", .875);
        settle();
        capture("error");
        click("failedTasks-action");
        QVERIFY(find("loadingRing")->isVisible());
        QTRY_VERIFY(table->isVisible());
        click("navigation-0");
        settle();
    }

    void desktopControls()
    {
        click("navigation-7");
        settle();
        auto *tree = find("projectTree");
        auto *pin = find("pinTool");
        QVERIFY(tree && pin && find("workspaceSplit"));
        capture("desktop");
        auto *handle = find("splitHandle");
        QVERIFY(handle);
        const qreal initialWidth = tree->width();
        handle->forceActiveFocus(Qt::TabFocusReason);
        QTest::keyClick(window, Qt::Key_Right);
        settle();
        QCOMPARE(tree->width(), initialWidth + 8);
        QTest::keyClick(window, Qt::Key_Left);
        settle();
        QCOMPARE(tree->width(), initialWidth);
        QTest::mouseClick(window, Qt::LeftButton, Qt::NoModifier,
                          tree->mapToScene(QPointF(76, 60)).toPoint());
        QTRY_VERIFY(find("workspaceStatus")->property("detail").toString().contains("柔彩色卡"));
        click("collapseTool");
        QCOMPARE(find("workspaceStatus")->property("text").toString(), QString("已全部收起"));
        settle();
        QTRY_COMPARE(tree->property("rows").toInt(), 3);
        click("expandTool");
        QCOMPARE(find("workspaceStatus")->property("text").toString(), QString("已全部展开"));
        settle();
        QTRY_COMPARE(tree->property("rows").toInt(), 8);
        find("expandTool")->forceActiveFocus(Qt::TabFocusReason);
        QTest::keyClick(window, Qt::Key_Right);
        QVERIFY(find("collapseTool")->hasActiveFocus());

        click("commandButton");
        QTRY_VERIFY(find("commandSearch") && find("commandSearch")->hasActiveFocus());
        QTest::keyClick(window, Qt::Key_P);
        QTest::keyClick(window, Qt::Key_I);
        QTest::keyClick(window, Qt::Key_N);
        QTRY_COMPARE(find("commandResults")->property("count").toInt(), 1);
        capture("commands");
        QTest::keyClick(window, Qt::Key_Return);
        QTRY_VERIFY(!find("commandSearch"));
        QVERIFY(pin->property("checked").toBool());
        auto *context = find("contextButton");
        QVERIFY(context);
        QTest::mouseClick(window, Qt::RightButton, Qt::NoModifier,
                          context->mapToScene(context->boundingRect().center()).toPoint());
        QTRY_VERIFY(find("pinMenuItem") && find("pinMenuItem")->isVisible());
        settle();
        click("pinMenuItem");
        QTRY_VERIFY(!find("pinMenuItem"));
        QVERIFY(!pin->property("checked").toBool());
        click("crumb-0");
        settle();
        QTRY_COMPARE(tree->property("rows").toInt(), 3);
        click("desktopMenuBar", .22);
        QTRY_VERIFY(find("expandMenuItem") && find("expandMenuItem")->isVisible());
        settle();
        click("expandMenuItem");
        settle();
        QTRY_COMPARE(tree->property("rows").toInt(), 8);
        click("navigation-0");
        settle();
    }

    void desktopInput()
    {
        click("navigation-8");
        settle();
        auto *shortcut = find("shortcutInput");
        auto *hex = find("hexField");
        auto *zone = find("localFiles");
        QVERIFY(shortcut && hex && zone && find("helpTopics"));
        capture("utilities");
        click("shortcutInput");
        QTest::keyClick(window, Qt::Key_J, Qt::ControlModifier);
        QCOMPARE(shortcut->property("text").toString(), QString("Ctrl+J"));
        QTest::keyClick(window, Qt::Key_Escape);
        QCOMPARE(shortcut->property("text").toString(), QString("Ctrl+Shift+P"));
        QTest::keyClick(window, Qt::Key_J, Qt::ControlModifier);

        click("hexField");
        QVERIFY(QMetaObject::invokeMethod(hex, "selectAll"));
        QTest::keyClick(window, Qt::Key_Z);
        QTest::keyClick(window, Qt::Key_Return);
        QVERIFY(hex->property("invalid").toBool());
        QTest::keyClick(window, Qt::Key_Escape);
        QVERIFY(!hex->property("invalid").toBool());
        QVERIFY(QMetaObject::invokeMethod(hex, "selectAll"));
        for (auto key : {Qt::Key_A, Qt::Key_B, Qt::Key_C, Qt::Key_Return})
            QTest::keyClick(window, key);
        QCOMPARE(find("colorPicker")->property("value").value<QColor>(), QColor("#aabbcc"));

        // Deliver normal window drag events so we also exercise hit testing on the drop target.
        const auto dropFiles = [this, zone](const QList<QUrl> &urls) {
            QMimeData mime;
            mime.setUrls(urls);
            const auto pos = zone->mapToScene(zone->boundingRect().center()).toPoint();
            QDragEnterEvent enter(pos, Qt::CopyAction, &mime, Qt::LeftButton, Qt::NoModifier);
            QCoreApplication::sendEvent(window, &enter);
            if (!enter.isAccepted())
                return false;
            QDropEvent drop(pos, Qt::CopyAction, &mime, Qt::LeftButton, Qt::NoModifier);
            QCoreApplication::sendEvent(window, &drop);
            return drop.isAccepted();
        };
        const auto asset = QUrl::fromLocalFile(QDir::current().absoluteFilePath("sample.PNG"));
        QSignalSpy accepted(zone, SIGNAL(accepted()));
        QSignalSpy rejected(zone, SIGNAL(rejected(QString)));
        QVERIFY(dropFiles({asset, QUrl::fromLocalFile("brief.pdf")}));
        QCOMPARE(accepted.count(), 1);
        settle();
        QVERIFY(!dropFiles({QUrl("https://example.invalid/file.png")}));
        QVERIFY(!dropFiles({asset, QUrl::fromLocalFile("note.txt")}));
        QCOMPARE(rejected.count(), 2);
        QVERIFY(!zone->property("error").toString().isEmpty());
        settle();
        click("clearFiles");
        settle();
        QVERIFY(!find("clearFiles")->isVisible());
        find("accordion-1")->forceActiveFocus(Qt::TabFocusReason);
        settle();
        click("accordion-1");
        QCOMPARE(find("helpTopics")->property("currentIndex").toInt(), 1);
        auto *body = find("accordionBody-1");
        QVERIFY(body);
        QTRY_VERIFY(body->opacity() == 1 && body->isVisible());
        settle();
        QVERIFY(body->height() > 0);
        QVERIFY(!find("accordionBody-0")->isVisible());
        QTest::keyClick(window, Qt::Key_End);
        QVERIFY(find("accordion-2")->hasActiveFocus());
        click("navigation-7");
        settle();
        QTest::keyClick(window, Qt::Key_J, Qt::ControlModifier);
        QTRY_VERIFY(find("commandSearch") && find("commandSearch")->hasActiveFocus());
        QTest::keyClick(window, Qt::Key_Escape);
        QTRY_VERIFY(!find("commandSearch"));
        click("navigation-0");
        settle();
    }

    void searchAndTags()
    {
        click("navigation-9");
        settle();
        auto *city = find("city");
        auto *editor = find("tags-input");
        QVERIFY(city && editor);
        QCOMPARE(city->property("text").toString(), QString("杭州"));
        capture("schedule");
        click("city", .97);
        QTRY_VERIFY(find("city-results"));
        click("city", .97);
        QTRY_VERIFY(!find("city-results"));
        click("city");
        QTRY_VERIFY(find("city-results"));
        settle();
        QVERIFY(find("city-choice-4") && !find("city-choice-4")->isEnabled());
        QTest::keyClick(window, Qt::Key_S);
        QCOMPARE(city->property("query").toString().toLower(), QString("s"));
        QTRY_COMPARE(find("city-results")->property("count").toInt(), 2);
        capture("filtered");
        QTest::keyClick(window, Qt::Key_Down);
        QTest::keyClick(window, Qt::Key_Return);
        QTRY_VERIFY(!find("city-results"));
        QCOMPARE(city->property("currentIndex").toInt(), 2);
        QCOMPARE(city->property("text").toString(), QString("上海"));
        click("city");
        QTest::keyClick(window, Qt::Key_D);
        QTest::keyClick(window, Qt::Key_Escape);
        QTRY_VERIFY(!find("city-results"));
        QCOMPARE(city->property("text").toString(), QString("上海"));
        click("city");
        QInputMethodEvent preedit("nan", {});
        QCoreApplication::sendEvent(city, &preedit);
        QCOMPARE(city->property("currentIndex").toInt(), 2);
        QInputMethodEvent commit;
        commit.setCommitString(QStringLiteral("南京"));
        QCoreApplication::sendEvent(city, &commit);
        QTRY_COMPARE(find("city-results")->property("count").toInt(), 1);
        settle();
        click("city-choice-1");
        QTRY_VERIFY(!find("city-results"));
        QCOMPARE(city->property("currentIndex").toInt(), 1);

        click("tags-input");
        QTRY_VERIFY(find("tags-input-results"));
        settle();
        click("tags-input-choice-1");
        QTRY_VERIFY(find("tags-tag-1"));
        QVERIFY(editor->hasActiveFocus());
        capture("multi");
        QTest::keyClick(window, Qt::Key_Backspace);
        QTRY_VERIFY(!find("tags-tag-1"));
        QTest::keyClick(window, Qt::Key_Escape);
        QTRY_VERIFY(!find("tags-input-results"));
        settle();
        click("tags-tag-0");
        QVERIFY(!find("tags-tag-0"));
        QTest::keyClick(window, Qt::Key_Backspace);
        QVERIFY(editor->property("invalid").toBool());
        QTest::keyClick(window, Qt::Key_Down);
        QTest::keyClick(window, Qt::Key_Return);
        QVERIFY(find("tags-tag-0"));
        QTest::keyClick(window, Qt::Key_Escape);
        click("navigation-0");
        settle();
        click("navigation-9");
        settle();
        QVERIFY(find("city"));
        QCOMPARE(find("city")->property("text").toString(), QString("南京"));
        QVERIFY(find("tags-tag-0") && !find("tags-tag-2"));
        click("navigation-0");
        settle();
    }

    void calendarAndClock()
    {
        click("navigation-9");
        settle();
        auto *date = find("scheduledDate");
        auto *time = find("scheduledTime");
        QVERIFY(date && time);
        date->setProperty("value", QDate(2024, 1, 31).startOfDay());
        click("scheduledDate");
        QTRY_VERIFY(find("scheduledDate-calendar") && find("scheduledDate-calendar")->hasActiveFocus());
        QVERIFY(!find("scheduledDate-previous")->isEnabled());
        QTest::keyClick(window, Qt::Key_PageDown);
        settle();
        capture("calendar");
        QTest::keyClick(window, Qt::Key_Return);
        QTRY_VERIFY(!find("scheduledDate-calendar"));
        QCOMPARE(date->property("text").toString(), QString("2024-02-29"));
        click("scheduledDate");
        QTRY_VERIFY(find("scheduledDate-calendar") && find("scheduledDate-calendar")->hasActiveFocus());
        QTest::keyClick(window, Qt::Key_Right);
        QTest::keyClick(window, Qt::Key_Escape);
        QTRY_VERIFY(!find("scheduledDate-calendar"));
        QCOMPARE(date->property("text").toString(), QString("2024-02-29"));
        click("scheduledDate");
        QTRY_VERIFY(find("scheduledDate-calendar") && find("scheduledDate-calendar")->hasActiveFocus());
        QTest::keyClick(window, Qt::Key_End);
        QTest::keyClick(window, Qt::Key_Return);
        QTRY_VERIFY(!find("scheduledDate-calendar"));
        QCOMPARE(date->property("text").toString(), QString("2024-03-03"));

        click("scheduledTime");
        QTRY_VERIFY(find("scheduledTime-unit-3600") && find("scheduledTime-unit-3600")->hasActiveFocus());
        auto *minutes = find("scheduledTime-unit-60");
        QVERIFY(minutes);
        QCOMPARE(minutes->property("count").toInt(), 4);
        capture("time");
        QTest::keyClick(window, Qt::Key_End);
        settle();
        QTRY_COMPARE(minutes->property("count").toInt(), 1);
        QTest::keyClick(window, Qt::Key_Escape);
        QTRY_VERIFY(!find("scheduledTime-unit-60"));
        QCOMPARE(time->property("text").toString(), QString("09:30"));
        click("scheduledTime");
        QTRY_VERIFY(find("scheduledTime-unit-3600") && find("scheduledTime-unit-3600")->hasActiveFocus());
        settle();
        click("scheduledTime-unit-60-45");
        click("scheduledTime-apply");
        QTRY_VERIFY(!find("scheduledTime-unit-60"));
        QCOMPARE(time->property("text").toString(), QString("09:45"));
        time->setProperty("stepSize", 15);
        click("scheduledTime");
        QTRY_VERIFY(find("scheduledTime-unit-3600") && find("scheduledTime-unit-3600")->hasActiveFocus());
        settle();
        QVERIFY(find("scheduledTime-unit-1"));
        QCOMPARE(find("scheduledTime-unit-1")->property("count").toInt(), 4);
        click("scheduledTime-unit-1-15");
        click("scheduledTime-apply");
        QTRY_VERIFY(!find("scheduledTime-unit-60"));
        QCOMPARE(time->property("text").toString(), QString("09:45:15"));
        click("navigation-0");
        settle();
    }

    void pathList()
    {
        click("navigation-8");
        settle();
        auto *input = find("paths-input");
        QVERIFY(input && find("paths-edit-0"));
        click("paths-add");
        QVERIFY(input->property("invalid").toBool());
        QTest::keyClick(window, Qt::Key_X);
        QTest::keyClick(window, Qt::Key_Return);
        settle();
        QVERIFY(find("paths-edit-2"));
        QVERIFY(!input->property("invalid").toBool());
        click("paths-edit-0");
        auto *draft = find("paths-draft-0");
        QVERIFY(draft && draft->hasActiveFocus());
        QTest::keyClick(window, Qt::Key_Backspace);
        QTest::keyClick(window, Qt::Key_Return);
        QVERIFY(draft->property("invalid").toBool());
        QTest::keyClick(window, Qt::Key_Escape);
        QVERIFY(!draft->isVisible());
        click("paths-edit-0");
        QCOMPARE(draft->property("text").toString(), QString("./design"));
        QTest::keyClick(window, Qt::Key_Z);
        QTest::keyClick(window, Qt::Key_Return);
        settle();
        click("paths-remove-1");
        QTRY_VERIFY(!find("paths-edit-2"));
        click("navigation-0");
        settle();
        click("navigation-8");
        settle();
        QVERIFY(find("paths-edit-1") && !find("paths-edit-2"));
        click("paths-edit-0");
        QCOMPARE(find("paths-draft-0")->property("text").toString(), QString("z"));
        capture("paths");
        click("paths-remove-0");
        settle();
        QCOMPARE(find("paths")->property("editingIndex").toInt(), -1);
        click("paths-remove-0");
        QTRY_VERIFY(!find("paths-edit-1"));
        QTRY_VERIFY(!find("paths-row-0")->property("running").toBool());
        settle();
        click("paths-remove-0");
        QTRY_COMPARE(find("paths")->property("items").toStringList().size(), 0);
        settle();
        QVERIFY(!find("paths-edit-0"));
        QVERIFY(find("paths-empty")->isVisible());
        click("navigation-0");
        settle();
    }

    void dashboard()
    {
        goTo(10);
        auto *tabs = find("dashboardSections-nav");
        auto *footer = find("dashboardFooter");
        auto *summary = find("weeklySummary");
        QVERIFY(tabs && summary && footer && find("weeklyTrend"));
        QVERIFY(footer->isVisible());
        QCOMPARE(summary->property("columns").toInt(), 3);
        click("starProject");
        QVERIFY(find("starProject")->property("checked").toBool());
        QCOMPARE(footer->property("title").toString(), QString("项目已收藏"));
        capture("dashboard");

        click("dashboardSections-nav", .8);
        QTRY_VERIFY(find("inspector"));
        QTRY_VERIFY(!find("dashboardView")->property("running").toBool());
        settle();
        auto *panel = find("projectPanel");
        auto *inspector = find("inspector");
        auto *scroll = find("inspector-scroll");
        auto *slider = find("previewAlpha");
        auto *mark = find("previewMark");
        QVERIFY(panel && inspector && scroll && slider && mark);
        capture("inspector");
        click("panelAlignment", .5);
        QCOMPARE(panel->property("alignment").toInt(), int(Qt::AlignHCenter));
        const auto value = slider->property("value").toReal();
        click("previewAlpha", .84);
        QVERIFY(slider->property("value").toReal() > value);
        const auto changed = slider->property("value").toReal();
        QVERIFY(scroll->property("contentHeight").toReal() > scroll->height());
        mark->forceActiveFocus(Qt::TabFocusReason);
        settle();
        QVERIFY(scroll->property("contentY").toReal() > 0);
        const auto scrollBounds = scroll->mapRectToScene(scroll->boundingRect());
        QVERIFY(mark->mapRectToScene(mark->boundingRect()).bottom() <= scrollBounds.bottom() + 1);
        QTest::keyClick(window, Qt::Key_Space);
        QVERIFY(!mark->property("checked").toBool());
        click("inspector-toggle", .12);
        QTRY_VERIFY(!inspector->property("transitioning").toBool());
        settle();
        QVERIFY(!slider->isVisible());
        QCOMPARE(inspector->width(), 72);
        click("inspector-toggle");
        QTRY_VERIFY(!inspector->property("transitioning").toBool());
        settle();
        QVERIFY(slider->isVisible());
        QCOMPARE(slider->property("value").toReal(), changed);
        QCOMPARE(inspector->width(), 252);
        click("backToOverview");
        QTRY_VERIFY(find("weeklySummary"));
        click("openCharts");
        settle();
        QVERIFY(find("performance"));
        goTo(0);
    }

    void chartsAndCode()
    {
        goTo(11);
        auto *chart = find("performance");
        auto *plot = find("performance-plot");
        auto *code = find("codeSample");
        auto *source = find("codeSample-source");
        QVERIFY(chart && plot && code && source);
        QCOMPARE(chart->property("count").toInt(), 7);
        QCOMPARE(source->property("text").toString(), code->property("code").toString());
        plot->forceActiveFocus(Qt::TabFocusReason);
        QTest::keyClick(window, Qt::Key_Home);
        QTest::keyClick(window, Qt::Key_Right);
        QTest::keyClick(window, Qt::Key_Right);
        QCOMPARE(chart->property("cursor").toInt(), 2);
        QSignalSpy activated(chart, SIGNAL(activated(int)));
        QTest::keyClick(window, Qt::Key_Return);
        QCOMPARE(activated.count(), 1);
        capture("lines");
        click("codeSample-wrap");
        QVERIFY(!code->property("wrap").toBool());
        click("lineNumbers");
        QVERIFY(!code->property("lineNumbers").toBool());
        if (QGuiApplication::platformName() == "offscreen") {
            click("codeSample-copy");
            QCOMPARE(QGuiApplication::clipboard()->text(), code->property("code").toString());
        }
        click("chartTypes", .5);
        QCOMPARE(chart->property("kind").toInt(), 1);
        capture("area");
        click("chartTypes", .85);
        QCOMPARE(chart->property("kind").toInt(), 2);
        click("toggleChartData");
        auto *motion = find("chartDataView");
        QVERIFY(motion && motion->property("shown").toBool());
        QTRY_VERIFY(!motion->property("running").toBool());
        settle();
        QVERIFY(find("chartTable")->isVisible());
        QCOMPARE(find("chartTable")->property("count").toInt(), 7);
        capture("bars");
        click("toggleChartData");
        QTRY_VERIFY(!motion->isVisible());
        chart->setProperty("series", QVariantList{});
        settle();
        QCOMPARE(chart->property("count").toInt(), 0);
        QCOMPARE(chart->property("cursor").toInt(), -1);
        goTo(0);
    }

    void dynamicMotion()
    {
        goTo(5);
        auto *sample = find("motionExample-0");
        auto *last = find("motionExample-2");
        QVERIFY(sample && last);
        QSignalSpy removed(sample, SIGNAL(removed()));
        click("removeExample-0");
        QVERIFY(sample->property("removing").toBool());
        QTRY_COMPARE(removed.count(), 1);
        QVERIFY(!sample->isVisible());
        click("replayMotion");
        QVERIFY(last->property("running").toBool());
        click("hideMotion");
        QTRY_VERIFY(!sample->isVisible() && !last->isVisible());
        click("replayMotion");
        theme->setProperty("reducedMotion", true);
        settle();
        QVERIFY(sample->isVisible() && last->isVisible());
        QVERIFY(!last->property("running").toBool());
        QCOMPARE(last->property("progress").toReal(), 1);
        click("hideMotion");
        QVERIFY(!sample->isVisible() && !last->isVisible());
        theme->setProperty("reducedMotion", false);
        goTo(0);
    }

    void mediaPlayback()
    {
        goTo(12);
        auto *screen = find("movie-screen");
        auto *movie = find("movie");
        auto *transport = find("movie-transport");
        QVERIFY(screen && movie && transport);
        QVERIFY(transport->property("muted").toBool());
        QTRY_VERIFY_WITH_TIMEOUT(transport->property("duration").toInt() > 7500, 8000);
        capture("media");
        click("movie-transport-play");
        QTRY_VERIFY(transport->property("playing").toBool());
        QTRY_VERIFY(transport->property("position").toInt() > 50);
        auto *fallback = find("movie-audioOnly");
        QVERIFY(fallback);
        const bool software = window->rendererInterface()->graphicsApi() == QSGRendererInterface::Software;
        QCOMPARE(fallback->isVisible(), software);
        if (!software) {
            auto *output = transport->property("videoOutput").value<QObject *>();
            QVERIFY(output);
            QTRY_VERIFY(!output->property("sourceRect").toRectF().isEmpty());
        }
        screen->forceActiveFocus(Qt::TabFocusReason);
        QTest::keyClick(window, Qt::Key_Space);
        QTRY_VERIFY(!transport->property("playing").toBool());
        QTest::keyClick(window, Qt::Key_Right);
        QTRY_VERIFY(transport->property("position").toInt() >= 5000);
        QTest::keyClick(window, Qt::Key_Left);
        QTRY_VERIFY(transport->property("position").toInt() < 3000);
        QTest::keyClick(window, Qt::Key_C);
        QVERIFY(movie->property("captions").toBool());
        QVERIFY(!movie->property("caption").toString().isEmpty());
        capture("subtitles");
        auto *seek = find("movie-transport-seek");
        QVERIFY(seek);
        const auto middle = seek->mapToScene(seek->boundingRect().center()).toPoint();
        click("movie-transport-play");
        QTRY_VERIFY(transport->property("playing").toBool());
        QTest::mousePress(window, Qt::LeftButton, Qt::NoModifier, middle - QPoint(60, 0));
        QTest::mouseMove(window, middle);
        QTest::qWait(220);
        QVERIFY(seek->property("pressed").toBool());
        QVERIFY(qAbs(seek->property("position").toReal() - .5) < .05);
        QTest::mouseRelease(window, Qt::LeftButton, Qt::NoModifier, middle);
        QTRY_VERIFY(transport->property("position").toInt() > 3500);
        click("movie-transport-play");
        QTRY_VERIFY(!transport->property("playing").toBool());
        QVERIFY(transport->property("position").toInt() < 5000);
        screen->forceActiveFocus(Qt::TabFocusReason);
        if (QGuiApplication::platformName() == "offscreen") {
            QTest::keyClick(window, Qt::Key_F);
            QTRY_VERIFY(movie->property("fullScreen").toBool());
            QTRY_VERIFY(screen->window() && screen->window() != window);
            QVERIFY(!screen->window()->grabWindow().isNull());
            QTest::keyClick(screen->window(), Qt::Key_Escape);
            QTRY_VERIFY(!movie->property("fullScreen").toBool());
            QTRY_VERIFY(screen->window() == window);
            QTRY_VERIFY(window->isActive());
            QTRY_VERIFY(screen->hasActiveFocus());
        }
        click("mediaTabs", .8);
        settle();
        QPointer<QQuickItem> audio = find("audio");
        QVERIFY(audio && audio->isVisible() && audio->property("muted").toBool());
        QTRY_VERIFY(audio->property("duration").toInt() > 7500);
        const QUrl sample(QStringLiteral("qrc:/gallery/aether-demo.mp4"));
        QVERIFY(audio->setProperty("queue", QVariant::fromValue(QList<QUrl>{sample, sample})));
        settle();
        click("audio-next");
        QCOMPARE(audio->property("currentIndex").toInt(), 1);
        click("audio-previous");
        QCOMPARE(audio->property("currentIndex").toInt(), 0);
        click("audio-play");
        QTRY_VERIFY(audio->property("playing").toBool());
        QTRY_VERIFY(audio->property("position").toInt() > 0);
        capture("audio");
        click("mediaTabs", .25);
        QTRY_VERIFY(!audio->property("playing").toBool());
        click("movie-transport-play");
        QTRY_VERIFY(transport->property("playing").toBool());
        QPointer<QQuickItem> video = transport;
        goTo(0);
        QVERIFY(!audio && !video);
    }

    void narrowWindow()
    {
        window->resize(460, 680);
        QTRY_VERIFY(find("sidebar")->property("collapsed").toBool());
        QTRY_VERIFY(!find("sidebar")->property("transitioning").toBool());
        settle();
        QTest::mouseMove(window, QPoint(1, 1));
        capture("narrow");
        for (const auto &name : {"radii", "startTimer", "taskField"}) {
            auto *item = find(name);
            QVERIFY(item);
            const auto rect = item->mapRectToScene(item->boundingRect());
            QVERIFY(rect.left() >= 0 && rect.right() <= window->width());
            QVERIFY(rect.width() > 0);
        }
        auto *field = find("taskField");
        field->forceActiveFocus(Qt::TabFocusReason);
        QTRY_VERIFY(field->mapRectToScene(field->boundingRect()).bottom() <= window->height());
    }

    void narrowControls()
    {
        window->resize(440, 510);
        theme->setProperty("density", "spacious");
        theme->setProperty("dark", true);
        theme->setProperty("reducedMotion", true);
        QTRY_VERIFY(find("sidebar")->property("collapsed").toBool());
        settle();
        auto checkWidth = [this](const QString &name) {
            auto *item = find(name);
            QVERIFY2(item && item->isVisible(), qPrintable(name));
            const auto bounds = item->mapRectToScene(item->boundingRect());
            QVERIFY2(bounds.left() >= 0 && bounds.width() > 0 && bounds.right() <= window->width(),
                     qPrintable(name));
        };
        click("navigation-1");
        settle();
        checkWidth("durationNumber");
        checkWidth("taskNotes");
        capture("narrowInput");
        click("navigation-2");
        settle();
        checkWidth("categorySelect");
        checkWidth("priority-2");
        checkWidth("day-6");
        capture("narrowSelection");
        click("navigation-3");
        settle();
        checkWidth("notice");
        checkWidth("clearButton");
        checkWidth("renameButton");
        capture("narrowFeedback");
        find("renameButton")->forceActiveFocus(Qt::TabFocusReason);
        QTest::keyClick(window, Qt::Key_Space);
        QTRY_VERIFY(find("renameField") && find("renameField")->hasActiveFocus());
        settle();
        checkWidth("renameField");
        capture("narrowDialog");
        QTest::keyClick(window, Qt::Key_Escape);
        QTRY_VERIFY(!find("renameField"));
        click("navigation-5");
        settle();
        QVERIFY(find("motionTabs"));
        find("navigation-5")->forceActiveFocus(Qt::TabFocusReason);
        QTest::keyClick(window, Qt::Key_End);
        settle();
        checkWidth("movie-screen");
        checkWidth("movie-transport-play");
        capture("smallMedia");
        QTest::keyClick(window, Qt::Key_Up);
        settle();
        checkWidth("performance-plot");
        checkWidth("codeSample");
        capture("smallChart");
        QTest::keyClick(window, Qt::Key_Up);
        settle();
        checkWidth("projectHeader");
        checkWidth("weeklySummary");
        checkWidth("dashboardFooter");
        QCOMPARE(find("weeklySummary")->property("columns").toInt(), 1);
        capture("smallDashboard");
        QTest::keyClick(window, Qt::Key_Up);
        settle();
        checkWidth("city");
        checkWidth("tags-input");
        checkWidth("scheduledDate");
        checkWidth("scheduledTime");
        capture("smallSchedule");
        find("scheduledDate")->forceActiveFocus(Qt::TabFocusReason);
        QTest::keyClick(window, Qt::Key_Space);
        QTRY_VERIFY(find("scheduledDate-calendar"));
        settle();
        checkWidth("scheduledDate-calendar");
        const auto *grid = find("scheduledDate-calendar");
        const auto gridBounds = grid->mapRectToScene(grid->boundingRect());
        QVERIFY(gridBounds.top() >= 0 && gridBounds.bottom() <= window->height());
        capture("smallCalendar");
        QTest::keyClick(window, Qt::Key_Escape);
        QTRY_VERIFY(!find("scheduledDate-calendar"));
        find("navigation-9")->forceActiveFocus(Qt::TabFocusReason);
        QTest::keyClick(window, Qt::Key_Up);
        settle();
        checkWidth("hexField");
        checkWidth("localFiles");
        checkWidth("shortcutInput");
        capture("smallInputs");
        QTest::keyClick(window, Qt::Key_Up);
        settle();
        checkWidth("projectTree");
        checkWidth("workspaceSplit");
        checkWidth("commandButton");
        capture("smallDesktop");
        QTest::keyClick(window, Qt::Key_Up);
        settle();
        checkWidth("tasksTable");
        checkWidth("taskPager");
        capture("smallData");
    }

    void cleanupTestCase()
    {
        QVERIFY2(errors.empty(), qPrintable(errors.join('\n')));
    }
};

QTEST_MAIN(GalleryTest)
#include "tst_gallery.moc"
