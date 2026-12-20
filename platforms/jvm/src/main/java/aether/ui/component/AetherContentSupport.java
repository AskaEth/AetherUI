/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.render.AetherPainter;

import java.awt.Color;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics2D;
import java.util.ArrayList;
import java.util.List;

/**
 * Shared text wrapping and clipped drawing helpers for the content surface components
 * (EmptyState, Stat, Summary, DetailHeader, ContentPanel and Drawer). Wraps CJK text per
 * character and Latin text on the last space when available, and never draws beyond the
 * supplied clip.
 */
final class AetherContentSupport {
    private AetherContentSupport() {}

    static List<String> wrapText(String text, FontMetrics fm, int maxWidth) {
        List<String> lines = new ArrayList<>();
        if (text == null || text.isEmpty()) {
            return lines;
        }
        int limit = Math.max(1, maxWidth);
        String[] paragraphs = text.split("\\n", -1);
        for (String paragraph : paragraphs) {
            if (paragraph.isEmpty()) {
                lines.add("");
                continue;
            }
            String remaining = paragraph;
            while (!remaining.isEmpty()) {
                int fit = 0;
                int lastSpace = -1;
                int width = 0;
                while (fit < remaining.length()) {
                    char ch = remaining.charAt(fit);
                    int chWidth = fm.charWidth(ch);
                    if (width + chWidth > limit && fit > 0) {
                        break;
                    }
                    if (ch == ' ') {
                        lastSpace = fit;
                    }
                    width += chWidth;
                    fit++;
                }
                if (fit >= remaining.length()) {
                    lines.add(remaining);
                    break;
                }
                int breakAt = lastSpace > 0 ? lastSpace : fit;
                if (breakAt <= 0) {
                    breakAt = 1;
                }
                lines.add(remaining.substring(0, breakAt));
                int next = breakAt;
                while (next < remaining.length() && remaining.charAt(next) == ' ') {
                    next++;
                }
                remaining = remaining.substring(Math.min(next, remaining.length()));
            }
        }
        return lines;
    }

    static String ellipsize(FontMetrics fm, String text, int maxWidth) {
        if (text == null || text.isEmpty()) {
            return "";
        }
        if (maxWidth <= 0) {
            return "";
        }
        if (fm.stringWidth(text) <= maxWidth) {
            return text;
        }
        String ellipsis = "…";
        int ellipsisWidth = fm.stringWidth(ellipsis);
        if (ellipsisWidth > maxWidth) {
            return "";
        }
        int low = 0;
        int high = text.length();
        while (low < high) {
            int mid = (low + high + 1) / 2;
            if (fm.stringWidth(text.substring(0, mid)) + ellipsisWidth <= maxWidth) {
                low = mid;
            } else {
                high = mid - 1;
            }
        }
        return text.substring(0, low) + ellipsis;
    }

    static void drawLine(Graphics2D g2, String text, Font font, Color color,
                         int x, int baseline, int clipX, int clipWidth, int clipY, int clipHeight) {
        if (text == null || text.isEmpty() || clipWidth <= 0) {
            return;
        }
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        gg.clipRect(clipX, clipY, clipWidth, Math.max(1, clipHeight));
        gg.setFont(font);
        gg.setColor(color);
        gg.drawString(text, x, baseline);
        gg.dispose();
    }

    static void drawLeftClipped(Graphics2D g2, String text, Font font, Color color,
                                int x, int baseline, int maxWidth, int clipY, int clipHeight) {
        if (text == null || text.isEmpty() || maxWidth <= 0) {
            return;
        }
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        gg.clipRect(x, clipY, maxWidth, Math.max(1, clipHeight));
        gg.setFont(font);
        gg.setColor(color);
        FontMetrics fm = gg.getFontMetrics();
        String shown = ellipsize(fm, text, maxWidth);
        if (!shown.isEmpty()) {
            gg.drawString(shown, x, baseline);
        }
        gg.dispose();
    }

    static void drawRightClipped(Graphics2D g2, String text, Font font, Color color,
                                 int rightX, int baseline, int maxWidth, int clipY, int clipHeight) {
        if (text == null || text.isEmpty() || maxWidth <= 0) {
            return;
        }
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        int clipX = rightX - maxWidth;
        gg.clipRect(clipX, clipY, maxWidth, Math.max(1, clipHeight));
        gg.setFont(font);
        gg.setColor(color);
        FontMetrics fm = gg.getFontMetrics();
        String shown = ellipsize(fm, text, maxWidth);
        if (!shown.isEmpty()) {
            int textWidth = fm.stringWidth(shown);
            gg.drawString(shown, rightX - textWidth, baseline);
        }
        gg.dispose();
    }

    static void drawCenteredClipped(Graphics2D g2, String text, Font font, Color color,
                                    int areaX, int areaWidth, int baseline, int maxWidth,
                                    int clipY, int clipHeight) {
        if (text == null || text.isEmpty() || maxWidth <= 0 || areaWidth <= 0) {
            return;
        }
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        gg.clipRect(areaX, clipY, areaWidth, Math.max(1, clipHeight));
        gg.setFont(font);
        gg.setColor(color);
        FontMetrics fm = gg.getFontMetrics();
        String shown = ellipsize(fm, text, maxWidth);
        if (!shown.isEmpty()) {
            int x = areaX + (areaWidth - fm.stringWidth(shown)) / 2;
            gg.drawString(shown, x, baseline);
        }
        gg.dispose();
    }
}
