// Aether UI · Qt
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

#include "platform.h"

#include <QGuiApplication>
#include <QKeySequence>
#include <QPalette>
#include <QRegularExpression>
#include <QSyntaxHighlighter>
#include <QTextDocument>
#include <QStyleHints>

AetherPlatform::AetherPlatform(QObject *parent) : QObject(parent)
{
    connect(QGuiApplication::styleHints(), &QStyleHints::colorSchemeChanged,
            this, &AetherPlatform::schemeChanged);
}

bool AetherPlatform::systemDark() const
{
    const auto scheme = QGuiApplication::styleHints()->colorScheme();
    if (scheme == Qt::ColorScheme::Unknown)
        return QGuiApplication::palette().color(QPalette::Window).lightnessF() < 0.5;
    return scheme == Qt::ColorScheme::Dark;
}

QString AetherPlatform::keySequence(int key, int modifiers) const
{
    if (key == Qt::Key_unknown || (key >= Qt::Key_Shift && key <= Qt::Key_ScrollLock)
        || key == Qt::Key_AltGr || key == 0)
        return {};
    return QKeySequence(QKeyCombination::fromCombined(key | modifiers))
        .toString(QKeySequence::PortableText);
}

QString AetherPlatform::localName(const QUrl &url) const
{
    return url.isLocalFile() ? url.fileName() : QString();
}

namespace {
// Highlight plain text in place. The document and clipboard keep the original source.
class CodeColors final : public QSyntaxHighlighter
{
public:
    explicit CodeColors(QTextDocument *source) : QSyntaxHighlighter(source) {}
    QString language;
    QColor keyword, literal, comment;
    void highlightBlock(const QString &line) override
    {
        if (language != "js" && language != "javascript" && language != "qml"
            && language != "cpp" && language != "json")
            return;
        static const QRegularExpression token(QStringLiteral(
            R"re((//.*|/\*)|("(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*'|\b(?:\d+(?:\.\d+)?|true|false|null)\b)|\b(?:import|property|signal|readonly|function|let|const|var|if|else|return|switch|for|while|class|new|auto|int|void|bool|public|private|struct|namespace|export|async|await)\b)re"));
        setCurrentBlockState(0);
        qsizetype pos = 0;
        bool inComment = previousBlockState() == 1;
        while (pos < line.size() || inComment) {
            if (inComment) {
                const auto end = line.indexOf(QStringLiteral("*/"), pos);
                if (end < 0) {
                    setFormat(pos, line.size() - pos, comment);
                    setCurrentBlockState(1);
                    return;
                }
                setFormat(pos, end + 2 - pos, comment);
                pos = end + 2;
                inComment = false;
                continue;
            }
            const auto match = token.match(line, pos);
            if (!match.hasMatch()) break;
            const bool note = match.capturedStart(1) >= 0;
            const bool value = match.capturedStart(2) >= 0;
            setFormat(match.capturedStart(), match.capturedLength(), note ? comment : value ? literal : keyword);
            pos = match.capturedEnd();
            inComment = note && match.capturedView(1) == u"/*";
        }
    }
};
}

void AetherPlatform::highlightCode(QQuickTextDocument *source, const QString &language,
                                   const QColor &keyword, const QColor &literal, const QColor &comment) const
{
    if (!source || !source->textDocument()) return;
    auto *document = source->textDocument();
    CodeColors *colors = nullptr;
    for (auto *child : document->children()) {
        if ((colors = dynamic_cast<CodeColors *>(child))) break;
    }
    if (!colors) colors = new CodeColors(document);
    colors->language = language.toLower();
    colors->keyword = keyword;
    colors->literal = literal;
    colors->comment = comment;
    colors->rehighlight();
}
