/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.component;

import aether.ui.render.AetherColors;
import aether.ui.render.AetherPainter;
import aether.ui.render.Easing;
import aether.ui.render.SurfaceStyle;
import aether.ui.token.AetherTheme;
import aether.ui.token.ColorRole;
import aether.ui.token.Motion;
import aether.ui.token.Palette;
import aether.ui.token.RadiusMode;
import aether.ui.token.RadiusShape;
import aether.ui.token.SurfaceMode;
import aether.ui.token.ThemeMode;
import aether.ui.token.Tokens;
import aether.ui.token.TransparencyLevel;
import aether.ui.token.Typography;

import javax.swing.AbstractAction;
import javax.swing.ActionMap;
import javax.swing.BorderFactory;
import javax.swing.InputMap;
import javax.swing.JButton;
import javax.swing.JComponent;
import javax.swing.JPanel;
import javax.swing.JScrollBar;
import javax.swing.JScrollPane;
import javax.swing.KeyStroke;
import javax.swing.Scrollable;
import javax.swing.SwingConstants;
import javax.swing.Timer;
import javax.swing.plaf.basic.BasicScrollBarUI;
import java.awt.AlphaComposite;
import java.awt.Color;
import java.awt.Dimension;
import java.awt.Font;
import java.awt.FontMetrics;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.Point;
import java.awt.Rectangle;
import java.awt.event.ActionEvent;
import java.awt.event.ActionListener;
import java.awt.event.FocusAdapter;
import java.awt.event.FocusEvent;
import java.awt.event.KeyEvent;
import java.awt.event.MouseAdapter;
import java.awt.event.MouseEvent;
import java.awt.geom.Rectangle2D;
import java.awt.geom.RoundRectangle2D;
import java.awt.image.BufferedImage;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.concurrent.CopyOnWriteArrayList;

/**
 * Code card with title, language badge, optional meta, line numbers, wrap toggle and a
 * copy action/button. Uses a monospaced logical font measured per glyph, editor-like line
 * heights, subtle odd/even line stripes and a quiet vertical gutter divider. The card
 * surface follows ContainerMode (OFF by default: no card background/blur/shadow while the
 * header and code area stay rendered) plus local surface/transparency/radius overrides.
 * When wrap is off the code area scrolls horizontally; when on, lines wrap while keeping
 * the gutter column. No solid border and no inner shadow.
 */
public class AetherCodeCard extends AetherComponent {
    private static final long serialVersionUID = 1L;

    /** Web .ae-code-card pre font ui-monospace / Consolas / monospace → JVM logical Monospaced. */
    public static final String CODE_FONT_FAMILY = Font.MONOSPACED;
    /** Web .ae-code-card pre font-size .875rem = 14px. */
    public static final int CODE_FONT_SIZE = 14;
    /** Web .ae-code-card pre line-height 1.45 → 20px (aligns with Typography.Role.CONTROL line height). */
    public static final int CODE_LINE_HEIGHT = 20;
    /** Web .ae-code-line[data-line] content padding-inline-start 1ch → tokens.spacing[1] (8px). */
    private static final int CODE_HORIZONTAL_PADDING = Tokens.SPACING[1];
    /** tokens.spacing[1] (8): gap between line number and gutter divider. */
    private static final int GUTTER_NUMBER_PADDING = Tokens.SPACING[1];
    /** Web code card header row height (32px). */
    public static final int HEADER_HEIGHT = Tokens.SPACING[4] + Tokens.SPACING[1];
    /** Web .ae-code-card pre margin-top 1rem → tokens.spacing[3] (16px). */
    private static final int CODE_TOP_GAP = Tokens.SPACING[3];
    /** tokens.spacing[1] (8): gap between header items. */
    private static final int HEADER_GAP = Tokens.SPACING[1];
    /** Web .ae-badge min-height 24px. */
    private static final int BADGE_HEIGHT = 24;
    /** Web .ae-badge horizontal padding 9px (see AetherBadge). */
    private static final int BADGE_PADDING_H = 9;
    /** Copy button height aligned with the language badge. */
    private static final int COPY_HEIGHT = BADGE_HEIGHT;
    /** tokens.spacing[2] (12): copy button horizontal padding. */
    private static final int COPY_PADDING_H = Tokens.SPACING[2];
    /** tokens.spacing[6] × 8 (384px): minimum content width / max code viewport height. */
    private static final int MIN_CONTENT_WIDTH = Tokens.SPACING[6] * 8;
    /** tokens.spacing[6] × 8 (384px): Web .ae-data-scroll max-height 24rem. */
    public static final int MAX_CODE_HEIGHT = Tokens.SPACING[6] * 8;
    /** tokens.spacing[6] × 10 (480px): preferred wrapped code width. */
    private static final int PREFERRED_CODE_WIDTH = Tokens.SPACING[6] * 10;
    /** tokens.spacing[1] (8): minimal scrollbar thickness. */
    private static final int SCROLLBAR_SIZE = Tokens.SPACING[1];
    /** tokens.spacing[0] (4): scrollbar thumb inset. */
    private static final int SCROLLBAR_THUMB_INSET = Tokens.SPACING[0];
    /** Scrollbar thumb alpha over the muted role. */
    private static final double SCROLLBAR_THUMB_ALPHA = 0.45;
    /** Existing control disabled opacity. */
    private static final double DISABLED_ALPHA = 0.55;
    /** Tab width matching Web tab-size: 4. */
    private static final int TAB_SIZE = 4;
    /** Web :root --ae-code-row-stripe light rgb(74 88 124 / 3%) (platforms/web/dist/aether.css). */
    private static final int STRIPE_LIGHT_RGB = 0x4A587C;
    private static final double STRIPE_LIGHT_ALPHA = 0.03;
    /** Web [data-ae-theme="dark"] --ae-code-row-stripe rgb(230 234 255 / 4%). */
    private static final int STRIPE_DARK_RGB = 0xE6EAFF;
    private static final double STRIPE_DARK_ALPHA = 0.04;
    /** Web :root --ae-code-gutter-line light rgb(83 90 120 / 18%). */
    private static final int GUTTER_LINE_LIGHT_RGB = 0x535A78;
    /** Web [data-ae-theme="dark"] --ae-code-gutter-line rgb(224 230 255 / 18%). */
    private static final int GUTTER_LINE_DARK_RGB = 0xE0E6FF;
    /** Web --ae-code-gutter-line uses 18% alpha in both themes. */
    private static final double GUTTER_LINE_ALPHA = 0.18;

    private final Font codeFont;
    private final CodeArea codeArea;
    private final CopyButton copyButton;
    private final JScrollPane scrollPane;
    private final List<ActionListener> actionListeners = new CopyOnWriteArrayList<>();

    private String title = "代码";
    private String language = "text";
    private String meta = "";
    private String code = "";
    private boolean lineNumbers = true;
    private boolean wrap;
    private boolean copied;
    private Runnable copyAction;

    public AetherCodeCard(AetherTheme theme) {
        super(theme);
        setLayout(null);
        this.codeFont = new Font(CODE_FONT_FAMILY, Font.PLAIN, CODE_FONT_SIZE);
        this.codeArea = new CodeArea();
        this.copyButton = new CopyButton();
        this.scrollPane = new JScrollPane(codeArea,
                JScrollPane.VERTICAL_SCROLLBAR_AS_NEEDED,
                JScrollPane.HORIZONTAL_SCROLLBAR_AS_NEEDED);
        scrollPane.setOpaque(false);
        scrollPane.getViewport().setOpaque(false);
        scrollPane.setBorder(BorderFactory.createEmptyBorder());
        scrollPane.setViewportBorder(null);
        configureScrollBar(scrollPane.getVerticalScrollBar(), true);
        configureScrollBar(scrollPane.getHorizontalScrollBar(), false);
        add(scrollPane);
        add(copyButton);
        updateAccessible();
    }

    public AetherCodeCard(AetherTheme theme, String title, String language, String code) {
        this(theme);
        setTitle(title);
        setLanguage(language);
        setCode(code);
    }

    private void configureScrollBar(JScrollBar bar, boolean vertical) {
        bar.setOpaque(false);
        bar.setBorder(BorderFactory.createEmptyBorder());
        bar.setPreferredSize(vertical ? new Dimension(SCROLLBAR_SIZE, 0)
                : new Dimension(0, SCROLLBAR_SIZE));
        bar.setUI(new AetherScrollBarUI());
    }

    private void updateAccessible() {
        getAccessibleContext().setAccessibleName(title.isEmpty() ? "Code" : title);
        getAccessibleContext().setAccessibleDescription(title + " · " + language);
        if (codeArea.getAccessibleContext() != null) {
            codeArea.getAccessibleContext().setAccessibleName(title + " · " + language);
            codeArea.getAccessibleContext().setAccessibleDescription("Aether code area");
        }
    }

    // ------------------------------------------------------------------ content API

    public String title() {
        return title;
    }

    public void setTitle(String title) {
        this.title = Objects.requireNonNullElse(title, "");
        updateAccessible();
        revalidate();
        repaintAll();
    }

    public String language() {
        return language;
    }

    /** Trims the language label; blank labels normalise to {@code text} (Web default). */
    public void setLanguage(String language) {
        String trimmed = language == null ? "" : language.trim();
        this.language = trimmed.isEmpty() ? "text" : trimmed;
        updateAccessible();
        revalidate();
        repaintAll();
    }

    public String meta() {
        return meta;
    }

    public void setMeta(String meta) {
        this.meta = Objects.requireNonNullElse(meta, "");
        revalidate();
        repaintAll();
    }

    public String code() {
        return code;
    }

    public void setCode(String code) {
        this.code = Objects.requireNonNullElse(code, "");
        copied = false;
        updateAccessible();
        revalidate();
        repaintAll();
    }

    public boolean lineNumbers() {
        return lineNumbers;
    }

    public void setLineNumbers(boolean lineNumbers) {
        this.lineNumbers = lineNumbers;
        revalidate();
        repaintAll();
    }

    public boolean wrap() {
        return wrap;
    }

    public void setWrap(boolean wrap) {
        if (this.wrap == wrap) {
            return;
        }
        this.wrap = wrap;
        scrollPane.setHorizontalScrollBarPolicy(wrap
                ? JScrollPane.HORIZONTAL_SCROLLBAR_NEVER
                : JScrollPane.HORIZONTAL_SCROLLBAR_AS_NEEDED);
        if (wrap) {
            scrollPane.getViewport().setViewPosition(new Point(0,
                    scrollPane.getViewport().getViewPosition().y));
        }
        revalidate();
        repaintAll();
    }

    public boolean isCopied() {
        return copied;
    }

    public void resetCopied() {
        copied = false;
        copyButton.repaint();
        repaint();
    }

    public void setCopyAction(Runnable copyAction) {
        this.copyAction = copyAction;
    }

    public void addActionListener(ActionListener listener) {
        actionListeners.add(Objects.requireNonNull(listener, "listener"));
    }

    public void removeActionListener(ActionListener listener) {
        actionListeners.remove(listener);
    }

    /** Triggers the copy callback and semantic copied state. */
    public void performCopy() {
        if (!isEnabled()) {
            return;
        }
        copied = true;
        copyButton.repaint();
        repaint();
        ActionEvent event = new ActionEvent(this, ActionEvent.ACTION_PERFORMED, "copy");
        for (ActionListener listener : actionListeners) {
            listener.actionPerformed(event);
        }
        if (copyAction != null) {
            copyAction.run();
        }
    }

    /** Exposes the accessible copy button (role PUSH_BUTTON) for hosts and tests. */
    public JComponent copyButton() {
        return copyButton;
    }

    /** Exposes the transparent scroll pane hosting the code lines. */
    public JScrollPane scrollPane() {
        return scrollPane;
    }

    /** Monospaced font used to measure and draw code and line numbers. */
    public Font codeFont() {
        return codeFont;
    }

    public int lineHeight() {
        return CODE_LINE_HEIGHT;
    }

    public int lineCount() {
        return lines().length;
    }

    /** Visual rows after wrapping at the current code area width. */
    public int visualRowCount() {
        int width = codeArea.getWidth() > 0 ? codeArea.getWidth() : wrapTargetWidth();
        return countVisualRows(width);
    }

    /** Width of the line-number gutter based on the widest line number (digits + 2ch). */
    public int gutterWidth() {
        int digits = Math.max(1, String.valueOf(Math.max(1, lineCount())).length());
        return charWidth() * digits + GUTTER_NUMBER_PADDING * 2;
    }

    public int charWidth() {
        return getFontMetrics(codeFont).charWidth('M');
    }

    public double copyHoverProgress() {
        return copyButton.hoverProgress();
    }

    public boolean isAnimating() {
        return copyButton.isAnimating();
    }

    private void repaintAll() {
        repaint();
        scrollPane.repaint();
        codeArea.repaint();
        copyButton.repaint();
    }

    private String[] lines() {
        if (code.isEmpty()) {
            return new String[] {""};
        }
        return code.split("\\r\\n|\\r|\\n", -1);
    }

    private String expandTabs(String line) {
        if (line.indexOf('\t') < 0) {
            return line;
        }
        StringBuilder sb = new StringBuilder(line.length() + TAB_SIZE);
        for (int i = 0; i < line.length(); i++) {
            char ch = line.charAt(i);
            if (ch == '\t') {
                sb.append(" ".repeat(TAB_SIZE));
            } else {
                sb.append(ch);
            }
        }
        return sb.toString();
    }

    private List<String> wrapSegments(String line, int maxWidth, FontMetrics fm) {
        List<String> segments = new ArrayList<>();
        if (line.isEmpty()) {
            segments.add("");
            return segments;
        }
        int limit = Math.max(1, maxWidth);
        StringBuilder current = new StringBuilder();
        int currentWidth = 0;
        for (int i = 0; i < line.length(); i++) {
            char ch = line.charAt(i);
            int chWidth = fm.charWidth(ch);
            if (currentWidth > 0 && currentWidth + chWidth > limit) {
                segments.add(current.toString());
                current.setLength(0);
                currentWidth = 0;
            }
            current.append(ch);
            currentWidth += chWidth;
        }
        segments.add(current.toString());
        return segments;
    }

    private int codeTextWidth(int areaWidth) {
        int gutter = lineNumbers ? gutterWidth() : 0;
        return Math.max(1, areaWidth - gutter - CODE_HORIZONTAL_PADDING);
    }

    private int countVisualRows(int areaWidth) {
        if (!wrap) {
            return lineCount();
        }
        FontMetrics fm = getFontMetrics(codeFont);
        int textWidth = codeTextWidth(areaWidth);
        int rows = 0;
        for (String line : lines()) {
            rows += wrapSegments(expandTabs(line), textWidth, fm).size();
        }
        return Math.max(1, rows);
    }

    private int naturalCodeWidth() {
        FontMetrics fm = getFontMetrics(codeFont);
        int maxText = 0;
        for (String line : lines()) {
            maxText = Math.max(maxText, fm.stringWidth(expandTabs(line)));
        }
        int gutter = lineNumbers ? gutterWidth() : 0;
        return gutter + CODE_HORIZONTAL_PADDING * 2 + maxText;
    }

    private int wrapTargetWidth() {
        int inside = getWidth() - (AetherPainter.CARD_CHROME + padding()) * 2;
        if (inside > 0) {
            return inside;
        }
        return PREFERRED_CODE_WIDTH;
    }

    private int padding() {
        return theme().density().cardPadding();
    }

    private int headerRequiredWidth() {
        FontMetrics badgeFont = getFontMetrics(Typography.bold(Typography.Role.CAPTION));
        FontMetrics titleFont = getFontMetrics(Typography.bold(Typography.Role.BODY));
        FontMetrics metaFont = getFontMetrics(Typography.Role.CAPTION.font());
        int badge = Math.max(40, badgeFont.stringWidth(language) + BADGE_PADDING_H * 2);
        int width = badge + HEADER_GAP + titleFont.stringWidth(title);
        if (!meta.isEmpty()) {
            width += HEADER_GAP + metaFont.stringWidth(meta);
        }
        width += HEADER_GAP + copyButton.getPreferredSize().width;
        return width;
    }

    private static Color rgbColor(int rgb, double alpha) {
        return new Color((rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF,
                (int) Math.round(Math.max(0.0, Math.min(1.0, alpha)) * 255));
    }

    // ------------------------------------------------------------------ layout & sizing

    @Override
    public Dimension getPreferredSize() {
        int contentWidth = Math.max(MIN_CONTENT_WIDTH, headerRequiredWidth());
        if (!wrap) {
            contentWidth = Math.max(contentWidth, naturalCodeWidth());
        } else {
            contentWidth = Math.max(contentWidth, PREFERRED_CODE_WIDTH);
        }
        int rows = wrap ? countVisualRows(contentWidth) : lineCount();
        int codeHeight = Math.min(MAX_CODE_HEIGHT, Math.max(CODE_LINE_HEIGHT, rows * CODE_LINE_HEIGHT));
        int inset = AetherPainter.CARD_CHROME + padding();
        int height = inset * 2 + HEADER_HEIGHT + CODE_TOP_GAP + codeHeight;
        return new Dimension(contentWidth + inset * 2, height);
    }

    @Override
    public void doLayout() {
        int inset = AetherPainter.CARD_CHROME + padding();
        int contentX = inset;
        int contentY = inset;
        int contentWidth = Math.max(0, getWidth() - inset * 2);
        int contentHeight = Math.max(0, getHeight() - inset * 2);

        Dimension copyPref = copyButton.getPreferredSize();
        int copyX = contentX + contentWidth - copyPref.width;
        int copyY = contentY + Math.max(0, (HEADER_HEIGHT - copyPref.height) / 2);
        copyButton.setBounds(copyX, copyY, copyPref.width, copyPref.height);

        int codeY = contentY + HEADER_HEIGHT + CODE_TOP_GAP;
        int codeHeight = Math.max(0, contentY + contentHeight - codeY);
        scrollPane.setBounds(contentX, codeY, contentWidth, codeHeight);
        codeArea.setWrapWidthHint(contentWidth);
    }

    @Override
    public void setTheme(AetherTheme theme) {
        super.setTheme(theme);
        revalidate();
        repaintAll();
    }

    @Override
    public void setSurfaceModeOverride(SurfaceMode mode) {
        super.setSurfaceModeOverride(mode);
        repaintAll();
    }

    @Override
    public void setTransparencyOverride(TransparencyLevel level) {
        super.setTransparencyOverride(level);
        repaintAll();
    }

    @Override
    public void setRadiusModeOverride(RadiusMode mode) {
        super.setRadiusModeOverride(mode);
        revalidate();
        repaintAll();
    }

    @Override
    public void setContainerModeOverride(aether.ui.token.ContainerMode mode) {
        super.setContainerModeOverride(mode);
        repaintAll();
    }

    @Override
    public void setEnabled(boolean enabled) {
        super.setEnabled(enabled);
        scrollPane.setEnabled(enabled);
        codeArea.setEnabled(enabled);
        copyButton.setEnabled(enabled);
        repaintAll();
    }

    // ------------------------------------------------------------------ painting

    @Override
    protected void paintComponent(Graphics g) {
        super.paintComponent(g);
        int width = getWidth();
        int height = getHeight();
        if (width <= 0 || height <= 0) {
            return;
        }
        Graphics2D g2 = (Graphics2D) g.create();
        AetherPainter.enableQuality(g2);
        SurfaceStyle style = resolveSurfaceStyle();
        Palette palette = palette();
        double radius = effectiveRadius(RadiusShape.PANEL);
        RoundRectangle2D.Double shape = AetherPainter.insetRounded(
                new Rectangle2D.Double(0, 0, width, height), AetherPainter.CARD_CHROME, radius);
        if (isContainerSurfaceVisible()) {
            AetherPainter.paintShadows(g2, shape, radius,
                    Tokens.shadows(theme().themeMode()), theme());
            AetherPainter.paintGlassSurface(g2, shape, theme(), style,
                    palette.color(ColorRole.SURFACE), palette.color(ColorRole.MIST),
                    palette.color(ColorRole.PEACH), style.fillOpacity(), true);
        }
        paintHeader(g2, style, palette, width);
        g2.dispose();
    }

    private void paintHeader(Graphics2D g2, SurfaceStyle style, Palette palette, int width) {
        int inset = AetherPainter.CARD_CHROME + padding();
        int contentX = inset;
        int contentY = inset;
        int contentWidth = Math.max(0, width - inset * 2);
        if (contentWidth <= 0) {
            return;
        }
        Font badgeFont = Typography.bold(Typography.Role.CAPTION);
        FontMetrics badgeFm = getFontMetrics(badgeFont);
        int badgeWidth = Math.max(40, badgeFm.stringWidth(language) + BADGE_PADDING_H * 2);
        double microRadius = effectiveRadius(RadiusShape.MICRO);
        RoundRectangle2D.Double badge = AetherPainter.rounded(contentX,
                contentY + (HEADER_HEIGHT - BADGE_HEIGHT) / 2.0, badgeWidth, BADGE_HEIGHT,
                microRadius);
        AetherPainter.paintGlassSurface(g2, badge, theme(), style,
                palette.color(ColorRole.SURFACE), palette.color(ColorRole.MIST),
                palette.color(ColorRole.PEACH), style.fillOpacity(), true);
        AetherPainter.drawCenteredText(g2, language, badgeFont, palette.color(ColorRole.TEXT), badge);

        Font titleFont = Typography.bold(Typography.Role.BODY);
        FontMetrics titleFm = getFontMetrics(titleFont);
        Font metaFont = Typography.Role.CAPTION.font();
        FontMetrics metaFm = getFontMetrics(metaFont);
        Dimension copyPref = copyButton.getPreferredSize();
        int copyLeft = copyButton.getX() > 0 && copyButton.getWidth() > 0
                ? copyButton.getX()
                : contentX + contentWidth - copyPref.width;
        int rightLimit = copyLeft - HEADER_GAP;
        int cursorX = (int) (badge.getMaxX() + HEADER_GAP);
        int metaWidth = meta.isEmpty() ? 0 : metaFm.stringWidth(meta);

        int titleAvailable = Math.max(0, rightLimit - cursorX
                - (meta.isEmpty() ? 0 : metaWidth + HEADER_GAP));
        if (!title.isEmpty() && titleAvailable > 0) {
            drawClippedLine(g2, title, titleFont, palette.color(ColorRole.TEXT), cursorX,
                    contentY + (HEADER_HEIGHT - titleFm.getHeight()) / 2.0, titleAvailable);
        }
        int titleWidth = Math.min(titleFm.stringWidth(title), titleAvailable);
        cursorX += titleWidth + (title.isEmpty() ? 0 : HEADER_GAP);

        if (!meta.isEmpty() && cursorX < rightLimit) {
            drawClippedLine(g2, meta, metaFont, palette.color(ColorRole.MUTED), cursorX,
                    contentY + (HEADER_HEIGHT - metaFm.getHeight()) / 2.0, rightLimit - cursorX);
        }
    }

    private void drawClippedLine(Graphics2D g2, String text, Font font, Color color,
                                 int x, double y, int maxWidth) {
        if (text == null || text.isEmpty() || maxWidth <= 0) {
            return;
        }
        Graphics2D gg = (Graphics2D) g2.create();
        AetherPainter.enableQuality(gg);
        gg.clipRect(x, (int) y, maxWidth, HEADER_HEIGHT);
        gg.setFont(font);
        gg.setColor(color);
        FontMetrics fm = gg.getFontMetrics();
        String shown = text;
        if (fm.stringWidth(shown) > maxWidth) {
            String ellipsis = "…";
            int ellipsisWidth = fm.stringWidth(ellipsis);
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
            shown = text.substring(0, low) + ellipsis;
        }
        gg.drawString(shown, x, (float) (y + fm.getAscent()));
        gg.dispose();
    }

    @Override
    public void paint(Graphics g) {
        if (isEnabled()) {
            super.paint(g);
            return;
        }
        int width = getWidth();
        int height = getHeight();
        if (width <= 0 || height <= 0) {
            return;
        }
        BufferedImage layer = new BufferedImage(width, height, BufferedImage.TYPE_INT_ARGB);
        Graphics2D layerGraphics = layer.createGraphics();
        super.paint(layerGraphics);
        layerGraphics.dispose();
        Graphics2D g2 = (Graphics2D) g.create();
        g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER, (float) DISABLED_ALPHA));
        g2.drawImage(layer, 0, 0, null);
        g2.dispose();
    }

    // ------------------------------------------------------------------ code area

    private final class CodeArea extends JComponent implements Scrollable {
        private static final long serialVersionUID = 1L;
        private int wrapWidthHint = PREFERRED_CODE_WIDTH;

        CodeArea() {
            setOpaque(false);
            setFocusable(false);
        }

        void setWrapWidthHint(int width) {
            if (width > 0 && width != wrapWidthHint) {
                wrapWidthHint = width;
            }
        }

        @Override
        public Dimension getPreferredSize() {
            int width = wrap
                    ? Math.max(1, wrapWidthHint)
                    : Math.max(1, naturalCodeWidth());
            int rows = countVisualRows(width);
            return new Dimension(width, Math.max(1, rows) * CODE_LINE_HEIGHT);
        }

        @Override
        protected void paintComponent(Graphics g) {
            super.paintComponent(g);
            int width = getWidth();
            int height = getHeight();
            if (width <= 0 || height <= 0) {
                return;
            }
            Graphics2D g2 = (Graphics2D) g.create();
            AetherPainter.enableQuality(g2);
            Palette palette = palette();
            ThemeMode mode = theme().themeMode();
            FontMetrics fm = getFontMetrics(codeFont);
            int gutter = lineNumbers ? gutterWidth() : 0;
            int codeStartX = gutter + CODE_HORIZONTAL_PADDING;
            int textWidth = codeTextWidth(width);
            Color stripeColor = mode == ThemeMode.DARK
                    ? rgbColor(STRIPE_DARK_RGB, STRIPE_DARK_ALPHA)
                    : rgbColor(STRIPE_LIGHT_RGB, STRIPE_LIGHT_ALPHA);
            Color gutterLineColor = mode == ThemeMode.DARK
                    ? rgbColor(GUTTER_LINE_DARK_RGB, GUTTER_LINE_ALPHA)
                    : rgbColor(GUTTER_LINE_LIGHT_RGB, GUTTER_LINE_ALPHA);
            Color codeColor = palette.color(ColorRole.TEXT);
            Color mutedColor = palette.color(ColorRole.MUTED);
            int baselineOffset = (CODE_LINE_HEIGHT - fm.getHeight()) / 2 + fm.getAscent();
            String[] sourceLines = lines();
            int rowIndex = 0;
            for (int i = 0; i < sourceLines.length; i++) {
                String expanded = expandTabs(sourceLines[i]);
                List<String> segments = wrap
                        ? wrapSegments(expanded, textWidth, fm)
                        : List.of(expanded);
                int lineTop = rowIndex * CODE_LINE_HEIGHT;
                if (lineTop >= height) {
                    break;
                }
                if (i % 2 == 0 && !theme().highContrast()) {
                    g2.setColor(stripeColor);
                    g2.fillRect(0, lineTop, width,
                            Math.min(height - lineTop, segments.size() * CODE_LINE_HEIGHT));
                }
                if (lineNumbers) {
                    String number = String.valueOf(i + 1);
                    int numberWidth = fm.stringWidth(number);
                    float numberX = gutter - GUTTER_NUMBER_PADDING - numberWidth;
                    Graphics2D ng = (Graphics2D) g2.create();
                    AetherPainter.enableQuality(ng);
                    ng.clipRect(0, lineTop, gutter, CODE_LINE_HEIGHT);
                    ng.setFont(codeFont);
                    ng.setColor(mutedColor);
                    ng.drawString(number, numberX, lineTop + baselineOffset);
                    ng.dispose();
                }
                for (int s = 0; s < segments.size(); s++) {
                    int rowTop = (rowIndex + s) * CODE_LINE_HEIGHT;
                    if (rowTop >= height) {
                        break;
                    }
                    String segment = segments.get(s);
                    if (!segment.isEmpty()) {
                        Graphics2D cg = (Graphics2D) g2.create();
                        AetherPainter.enableQuality(cg);
                        cg.clipRect(codeStartX, rowTop,
                                Math.max(0, width - codeStartX), CODE_LINE_HEIGHT);
                        cg.setFont(codeFont);
                        cg.setColor(codeColor);
                        cg.drawString(segment, codeStartX, rowTop + baselineOffset);
                        cg.dispose();
                    }
                }
                rowIndex += segments.size();
            }
            if (lineNumbers && gutter > 0) {
                int contentHeight = Math.min(height, Math.max(CODE_LINE_HEIGHT,
                        rowIndex * CODE_LINE_HEIGHT));
                g2.setColor(gutterLineColor);
                g2.fillRect(gutter, 0, 1, contentHeight);
            }
            g2.dispose();
        }

        @Override
        public Dimension getPreferredScrollableViewportSize() {
            return getPreferredSize();
        }

        @Override
        public int getScrollableUnitIncrement(Rectangle visibleRect, int orientation, int direction) {
            if (orientation == SwingConstants.VERTICAL) {
                return CODE_LINE_HEIGHT;
            }
            return Math.max(1, charWidth() * TAB_SIZE);
        }

        @Override
        public int getScrollableBlockIncrement(Rectangle visibleRect, int orientation, int direction) {
            if (orientation == SwingConstants.VERTICAL) {
                return Math.max(CODE_LINE_HEIGHT, visibleRect.height - CODE_LINE_HEIGHT);
            }
            return Math.max(16, visibleRect.width - charWidth() * TAB_SIZE);
        }

        @Override
        public boolean getScrollableTracksViewportWidth() {
            if (wrap) {
                return true;
            }
            int hint = getParent() != null && getParent().getWidth() > 0
                    ? getParent().getWidth() : wrapWidthHint;
            return hint >= naturalCodeWidth();
        }

        @Override
        public boolean getScrollableTracksViewportHeight() {
            return false;
        }
    }

    // ------------------------------------------------------------------ copy button

    private final class CopyButton extends JButton {
        private static final long serialVersionUID = 1L;
        private boolean hovered;
        private boolean mouseDown;
        private boolean keyboardFocus;
        private double hoverProgress;
        private double hoverStart;
        private double hoverTarget;
        private long hoverStartNanos;
        private int hoverDurationMs;
        private Timer hoverTimer;

        CopyButton() {
            setOpaque(false);
            setContentAreaFilled(false);
            setBorderPainted(false);
            setFocusPainted(false);
            setRolloverEnabled(false);
            setBorder(BorderFactory.createEmptyBorder());
            setFocusable(true);
            getAccessibleContext().setAccessibleName("复制代码");
            getAccessibleContext().setAccessibleDescription("Aether copy button");
            installListeners();
        }

        private void installListeners() {
            MouseAdapter mouse = new MouseAdapter() {
                @Override
                public void mouseEntered(MouseEvent e) {
                    if (!isEnabled()) {
                        return;
                    }
                    hovered = true;
                    animateHover(1.0);
                }

                @Override
                public void mouseExited(MouseEvent e) {
                    hovered = false;
                    mouseDown = false;
                    animateHover(0.0);
                }

                @Override
                public void mousePressed(MouseEvent e) {
                    if (!isEnabled() || e.getButton() != MouseEvent.BUTTON1) {
                        return;
                    }
                    mouseDown = true;
                    requestFocusInWindow();
                    repaint();
                }

                @Override
                public void mouseReleased(MouseEvent e) {
                    if (e.getButton() != MouseEvent.BUTTON1) {
                        return;
                    }
                    boolean wasDown = mouseDown;
                    mouseDown = false;
                    if (wasDown && contains(e.getPoint()) && isEnabled()) {
                        performCopy();
                    }
                    repaint();
                }
            };
            addMouseListener(mouse);
            addFocusListener(new FocusAdapter() {
                @Override
                public void focusGained(FocusEvent e) {
                    keyboardFocus = true;
                    repaint();
                }

                @Override
                public void focusLost(FocusEvent e) {
                    keyboardFocus = false;
                    repaint();
                }
            });
            InputMap inputMap = getInputMap(JComponent.WHEN_FOCUSED);
            ActionMap actionMap = getActionMap();
            inputMap.put(KeyStroke.getKeyStroke(KeyEvent.VK_SPACE, 0, false), "aether-copy");
            inputMap.put(KeyStroke.getKeyStroke(KeyEvent.VK_ENTER, 0, false), "aether-copy");
            actionMap.put("aether-copy", new AbstractAction() {
                @Override
                public void actionPerformed(ActionEvent e) {
                    if (CopyButton.this.isEnabled()) {
                        performCopy();
                    }
                }
            });
        }

        double hoverProgress() {
            return hoverProgress;
        }

        boolean isAnimating() {
            return hoverTimer != null && hoverTimer.isRunning();
        }

        private void cancelHoverTimer() {
            if (hoverTimer != null) {
                hoverTimer.stop();
                hoverTimer = null;
            }
        }

        private void animateHover(double target) {
            double clamped = Math.max(0.0, Math.min(1.0, target));
            if (Math.abs(hoverProgress - clamped) < 1e-4) {
                hoverProgress = clamped;
                cancelHoverTimer();
                repaint();
                return;
            }
            cancelHoverTimer();
            if (theme().reducedMotion()) {
                hoverProgress = clamped;
                repaint();
                return;
            }
            hoverStart = hoverProgress;
            hoverTarget = clamped;
            double distance = Math.abs(hoverTarget - hoverStart);
            hoverDurationMs = Math.max(1, (int) Math.round(Motion.FAST_MS * distance));
            hoverStartNanos = System.nanoTime();
            hoverTimer = new Timer(16, e -> {
                double elapsed = (System.nanoTime() - hoverStartNanos) / 1_000_000.0;
                double raw = elapsed / hoverDurationMs;
                if (raw >= 1.0) {
                    hoverProgress = hoverTarget;
                    ((Timer) e.getSource()).stop();
                    hoverTimer = null;
                } else {
                    hoverProgress = hoverStart + (hoverTarget - hoverStart) * Easing.ease(raw);
                }
                repaint();
            });
            hoverTimer.setCoalesce(true);
            hoverTimer.start();
        }

        @Override
        public void setEnabled(boolean enabled) {
            super.setEnabled(enabled);
            if (!enabled) {
                hovered = false;
                mouseDown = false;
                keyboardFocus = false;
                cancelHoverTimer();
                hoverProgress = 0.0;
            }
            repaint();
        }

        private String label() {
            return copied ? "已复制" : "复制代码";
        }

        @Override
        public Dimension getPreferredSize() {
            Font font = Typography.bold(Typography.Role.CAPTION);
            FontMetrics fm = getFontMetrics(font);
            int textWidth = Math.max(fm.stringWidth("复制代码"), fm.stringWidth("已复制"));
            return new Dimension(textWidth + COPY_PADDING_H * 2, COPY_HEIGHT);
        }

        @Override
        protected void paintComponent(Graphics g) {
            int width = getWidth();
            int height = getHeight();
            if (width <= 0 || height <= 0) {
                return;
            }
            Graphics2D g2 = (Graphics2D) g.create();
            AetherPainter.enableQuality(g2);
            if (!isEnabled()) {
                g2.setComposite(AlphaComposite.getInstance(AlphaComposite.SRC_OVER,
                        (float) DISABLED_ALPHA));
            }
            SurfaceStyle style = resolveSurfaceStyle();
            Palette palette = palette();
            double radius = effectiveRadius(RadiusShape.MICRO);
            RoundRectangle2D.Double pill = AetherPainter.rounded(0.5, 0.5,
                    width - 1, height - 1, radius);
            Color base = copied ? palette.color(ColorRole.SUCCESS_SOFT)
                    : palette.color(ColorRole.SOFT);
            Color tint = copied ? palette.color(ColorRole.MINT) : palette.color(ColorRole.MIST);
            Color pair = copied ? palette.color(ColorRole.MINT) : palette.color(ColorRole.PEACH);
            double fill = style.translucent() ? style.softOpacity() : 1.0;
            AetherPainter.paintGlassSurface(g2, pill, theme(), style, base, tint, pair, fill, true);
            double emphasis = Math.max(hoverProgress, (hovered || mouseDown) ? 1.0 : 0.0);
            if (emphasis > 0.0) {
                Graphics2D overlay = (Graphics2D) g2.create();
                AetherPainter.enableQuality(overlay);
                overlay.clip(pill);
                overlay.setColor(AetherColors.withAlpha(palette.color(ColorRole.MIST),
                        (mouseDown ? style.pressedOverlayOpacity() : style.hoverOpacity()) * emphasis));
                overlay.fill(pill);
                overlay.dispose();
            }
            Color textColor = copied ? palette.color(ColorRole.SUCCESS)
                    : palette.color(ColorRole.TEXT);
            AetherPainter.drawCenteredText(g2, label(),
                    Typography.bold(Typography.Role.CAPTION), textColor, pill);
            if (keyboardFocus || copied) {
                AetherPainter.paintInsetFocusRing(g2, pill, radius,
                        palette.color(ColorRole.PRIMARY), theme());
            }
            g2.dispose();
        }
    }

    /** Minimal zero-decoration scrollbar so long code scrolls without platform chrome. */
    private final class AetherScrollBarUI extends BasicScrollBarUI {
        @Override
        protected JButton createDecreaseButton(int orientation) {
            return zeroButton();
        }

        @Override
        protected JButton createIncreaseButton(int orientation) {
            return zeroButton();
        }

        private JButton zeroButton() {
            JButton button = new JButton();
            Dimension zero = new Dimension(0, 0);
            button.setPreferredSize(zero);
            button.setMinimumSize(zero);
            button.setMaximumSize(zero);
            return button;
        }

        @Override
        protected void paintTrack(Graphics g, JComponent c, Rectangle trackBounds) {
            // Track stays transparent; only the thumb is painted.
        }

        @Override
        protected void paintThumb(Graphics g, JComponent c, Rectangle bounds) {
            if (bounds.isEmpty() || !c.isEnabled()) {
                return;
            }
            Graphics2D g2 = (Graphics2D) g.create();
            AetherPainter.enableQuality(g2);
            double inset = SCROLLBAR_THUMB_INSET;
            double width = Math.max(2.0, Math.min(bounds.width, bounds.height) - inset * 2.0);
            RoundRectangle2D.Double thumb;
            if (bounds.width <= bounds.height) {
                double x = bounds.x + (bounds.width - width) / 2.0;
                double h = Math.max(0.0, bounds.height - inset * 2.0);
                thumb = AetherPainter.rounded(x, bounds.y + inset, width, h, width / 2.0);
            } else {
                double y = bounds.y + (bounds.height - width) / 2.0;
                double w = Math.max(0.0, bounds.width - inset * 2.0);
                thumb = AetherPainter.rounded(bounds.x + inset, y, w, width, width / 2.0);
            }
            g2.setColor(AetherColors.withAlpha(theme().color(ColorRole.MUTED), SCROLLBAR_THUMB_ALPHA));
            g2.fill(thumb);
            g2.dispose();
        }
    }
}
