/*
 * Aether UI · JVM 0.1.0
 * Copyright 2026 AskaEth
 * SPDX-License-Identifier: Apache-2.0
 */

package aether.ui.demo;

import aether.ui.Aether;
import aether.ui.component.AetherBadge;
import aether.ui.component.AetherButton;
import aether.ui.component.AetherLabel;
import aether.ui.component.AetherSwitch;
import aether.ui.component.GlassCard;
import aether.ui.render.AetherPainter;
import aether.ui.render.SurfaceResolver;
import aether.ui.render.SurfaceStyle;
import aether.ui.token.AetherTheme;
import aether.ui.token.ColorRole;
import aether.ui.token.ContainerMode;
import aether.ui.token.PaletteName;
import aether.ui.token.SurfaceMode;
import aether.ui.token.ThemeMode;
import aether.ui.token.Typography;

import javax.imageio.ImageIO;
import javax.swing.BorderFactory;
import javax.swing.JFrame;
import javax.swing.JPanel;
import javax.swing.SwingUtilities;
import java.awt.BorderLayout;
import java.awt.Component;
import java.awt.Container;
import java.awt.Dimension;
import java.awt.Graphics;
import java.awt.Graphics2D;
import java.awt.GraphicsEnvironment;
import java.awt.image.BufferedImage;
import java.io.File;

/**
 * Runnable showcase for the Aether JVM Swing base package.
 * Interactive in a desktop environment; supports {@code --export <png>} for headless rendering.
 */
public final class AetherDemo {
    private AetherDemo() {}

    public static void main(String[] args) throws Exception {
        String exportPath = null;
        boolean fallback = false;
        boolean dark = false;
        for (int i = 0; i < args.length; i++) {
            String arg = args[i];
            if ("--export".equals(arg) && i + 1 < args.length) {
                exportPath = args[++i];
            } else if ("--fallback".equals(arg)) {
                fallback = true;
            } else if ("--dark".equals(arg)) {
                dark = true;
            }
        }

        AetherTheme theme = AetherTheme.defaults()
                .withBackdropBlurAvailable(!fallback)
                .withThemeMode(dark ? ThemeMode.DARK : ThemeMode.LIGHT);
        ShowcasePanel panel = new ShowcasePanel(theme);

        if (exportPath != null) {
            BufferedImage image = render(panel, panel.getPreferredSize().width, panel.getPreferredSize().height);
            File out = new File(exportPath);
            File parent = out.getAbsoluteFile().getParentFile();
            if (parent != null) {
                parent.mkdirs();
            }
            ImageIO.write(image, "png", out);
            System.out.println("Exported showcase to " + out.getAbsolutePath());
        }

        if (GraphicsEnvironment.isHeadless()) {
            if (exportPath == null) {
                System.out.println("Headless environment detected. Use --export <path.png> to render the showcase.");
            }
            return;
        }

        SwingUtilities.invokeLater(() -> {
            JFrame frame = new JFrame("Aether UI · JVM Swing");
            frame.setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
            frame.setContentPane(panel);
            frame.pack();
            frame.setLocationRelativeTo(null);
            frame.setVisible(true);
        });
    }

    /** Lays out the panel tree and paints it into an ARGB image (headless-safe). */
    public static BufferedImage render(JPanel panel, int width, int height) {
        panel.setSize(width, height);
        panel.doLayout();
        layoutTree(panel);
        BufferedImage image = new BufferedImage(width, height, BufferedImage.TYPE_INT_ARGB);
        Graphics2D g2 = image.createGraphics();
        panel.paint(g2);
        g2.dispose();
        return image;
    }

    private static void layoutTree(Container container) {
        container.doLayout();
        for (Component child : container.getComponents()) {
            if (child instanceof Container nested) {
                layoutTree(nested);
            }
        }
    }

    /** Fixed-size showcase used both in the window and for offscreen rendering. */
    public static final class ShowcasePanel extends JPanel {
        private static final long serialVersionUID = 1L;
        public static final int WIDTH = 980;
        public static final int HEIGHT = 760;

        private AetherTheme theme;
        private AetherButton paletteButton;
        private AetherSwitch darkSwitch;
        private AetherSwitch reducedSwitch;
        private AetherLabel statusLabel;
        private AetherLabel actionStatus;

        public ShowcasePanel(AetherTheme theme) {
            this.theme = theme;
            setOpaque(false);
            setLayout(null);
            setPreferredSize(new Dimension(WIDTH, HEIGHT));
            build();
        }

        private void build() {
            GlassCard focusCard = card(40, 40, 420, 400);
            JPanel focus = content(focusCard);
            AetherLabel focusTitle = new AetherLabel(theme, "今日专注", Typography.Role.SECTION_TITLE, ColorRole.TEXT);
            focusTitle.setBounds(0, 0, 340, 28);
            AetherLabel focusSub = new AetherLabel(theme, "只统计已完成的轮次。", Typography.Role.CAPTION, ColorRole.MUTED);
            focusSub.setBounds(0, 34, 340, 20);
            focus.add(focusTitle);
            focus.add(focusSub);
            placeRow(focus, 64, 8,
                    new AetherBadge(theme, "已完成", AetherBadge.Tone.SUCCESS),
                    new AetherBadge(theme, "即将到期", AetherBadge.Tone.WARNING),
                    new AetherBadge(theme, "需要处理", AetherBadge.Tone.DANGER));

            AetherLabel soundLabel = new AetherLabel(theme, "播放提示音", Typography.Role.CONTROL, ColorRole.TEXT);
            soundLabel.setBounds(0, 128, 160, 24);
            AetherSwitch soundSwitch = new AetherSwitch(theme, true);
            soundSwitch.setBounds(280, 116, 60, 40);
            soundSwitch.getAccessibleContext().setAccessibleName("播放提示音");
            focus.add(soundLabel);
            focus.add(soundSwitch);

            AetherButton start = new AetherButton(theme, "开始专注", AetherButton.Variant.PRIMARY);
            AetherButton edit = new AetherButton(theme, "修改目标", AetherButton.Variant.SECONDARY);
            AetherButton delete = new AetherButton(theme, "删除记录", AetherButton.Variant.DANGER);
            placeRow(focus, 168, 8, start, edit, delete);
            start.addActionListener(e -> {
                actionStatus.setText("已开始专注 · 25:00");
            });
            edit.addActionListener(e -> actionStatus.setText("正在修改目标"));
            delete.addActionListener(e -> actionStatus.setText("删除前需确认"));

            actionStatus = new AetherLabel(theme, "点击按钮或开关体验状态反馈。", Typography.Role.CAPTION, ColorRole.MUTED);
            actionStatus.setBounds(0, 240, 340, 20);
            focus.add(actionStatus);

            AetherLabel nestedHint = new AetherLabel(theme, "左上柔光 · 无内阴影 · 无实线边框", Typography.Role.CAPTION, ColorRole.MUTED);
            nestedHint.setBounds(0, 276, 340, 20);
            focus.add(nestedHint);

            GlassCard surfaceCard = card(500, 40, 440, 400);
            JPanel surfaces = content(surfaceCard);
            AetherLabel surfaceTitle = new AetherLabel(theme, "表面模式与色卡", Typography.Role.SECTION_TITLE, ColorRole.TEXT);
            surfaceTitle.setBounds(0, 0, 360, 28);
            AetherLabel surfaceSub = new AetherLabel(theme, "同一套语义色，四档表面与五套色卡。", Typography.Role.CAPTION, ColorRole.MUTED);
            surfaceSub.setBounds(0, 34, 360, 20);
            surfaces.add(surfaceTitle);
            surfaces.add(surfaceSub);

            SurfaceMode[] modes = SurfaceMode.values();
            for (int i = 0; i < modes.length; i++) {
                SurfaceMode mode = modes[i];
                GlassCard swatch = new GlassCard(theme);
                swatch.setContainerModeOverride(ContainerMode.ON);
                swatch.setSurfaceModeOverride(mode);
                swatch.setBorder(BorderFactory.createEmptyBorder(
                        AetherPainter.CARD_CHROME + 2, AetherPainter.CARD_CHROME + 10,
                        AetherPainter.CARD_CHROME + 2, AetherPainter.CARD_CHROME + 10));
                int col = i % 2;
                int row = i / 2;
                swatch.setBounds(col * 186, 64 + row * 84, 174, 76);
                AetherLabel label = new AetherLabel(theme, mode.key() + " · " + mode.labelZh(),
                        Typography.Role.CAPTION, ColorRole.TEXT);
                label.setBold(true);
                swatch.add(label, BorderLayout.CENTER);
                surfaces.add(swatch);
            }

            darkSwitch = new AetherSwitch(theme, theme.themeMode() == ThemeMode.DARK);
            darkSwitch.setBounds(76, 248, 60, 40);
            darkSwitch.getAccessibleContext().setAccessibleName("深色主题");
            AetherLabel darkLabel = new AetherLabel(theme, "深色主题", Typography.Role.CONTROL, ColorRole.TEXT);
            darkLabel.setBounds(0, 256, 72, 24);
            darkSwitch.addChangeListener(e -> setTheme(theme.withThemeMode(darkSwitch.isChecked() ? ThemeMode.DARK : ThemeMode.LIGHT)));

            paletteButton = new AetherButton(theme, paletteButtonText(), AetherButton.Variant.SECONDARY);
            paletteButton.setBounds(152, 240, 208, 56);
            paletteButton.addActionListener(e -> cyclePalette());

            statusLabel = new AetherLabel(theme, "", Typography.Role.CAPTION, ColorRole.MUTED);
            statusLabel.setBounds(0, 302, 360, 20);
            surfaces.add(darkLabel);
            surfaces.add(darkSwitch);
            surfaces.add(paletteButton);
            surfaces.add(statusLabel);

            GlassCard stateCard = card(40, 452, 900, 264);
            JPanel states = content(stateCard);
            AetherLabel stateTitle = new AetherLabel(theme, "组件状态", Typography.Role.SECTION_TITLE, ColorRole.TEXT);
            stateTitle.setBounds(0, 0, 820, 28);
            AetherLabel stateSub = new AetherLabel(theme, "主 / 次 / 危险按钮、焦点轮廓、禁用态与状态徽标。",
                    Typography.Role.CAPTION, ColorRole.MUTED);
            stateSub.setBounds(0, 34, 820, 20);
            states.add(stateTitle);
            states.add(stateSub);

            AetherButton primaryFocus = new AetherButton(theme, "主操作 · 聚焦", AetherButton.Variant.PRIMARY);
            primaryFocus.setShowFocusRing(true);
            AetherButton secondary = new AetherButton(theme, "次操作", AetherButton.Variant.SECONDARY);
            AetherButton danger = new AetherButton(theme, "危险操作", AetherButton.Variant.DANGER);
            AetherButton disabled = new AetherButton(theme, "禁用", AetherButton.Variant.SECONDARY);
            disabled.setEnabled(false);
            placeRow(states, 64, 12, primaryFocus, secondary, danger, disabled);

            placeRow(states, 132, 8,
                    new AetherBadge(theme, "草稿", AetherBadge.Tone.NEUTRAL),
                    new AetherBadge(theme, "已完成", AetherBadge.Tone.SUCCESS),
                    new AetherBadge(theme, "即将到期", AetherBadge.Tone.WARNING),
                    new AetherBadge(theme, "需要处理", AetherBadge.Tone.DANGER));

            reducedSwitch = new AetherSwitch(theme, theme.reducedTransparency());
            reducedSwitch.setBounds(760, 132, 60, 40);
            reducedSwitch.getAccessibleContext().setAccessibleName("降低透明度回退");
            reducedSwitch.addChangeListener(e ->
                    setTheme(theme.withReducedTransparency(reducedSwitch.isChecked())));
            AetherLabel reducedLabel = new AetherLabel(theme, "降低透明度回退", Typography.Role.CONTROL, ColorRole.TEXT);
            reducedLabel.setBounds(600, 140, 150, 24);
            states.add(reducedLabel);
            states.add(reducedSwitch);
            updateStatus();
        }

        private GlassCard card(int x, int y, int width, int height) {
            GlassCard card = new GlassCard(theme);
            card.setContainerModeOverride(ContainerMode.ON);
            card.setBounds(x, y, width, height);
            add(card);
            return card;
        }

        private JPanel content(GlassCard card) {
            JPanel content = new JPanel(null);
            content.setOpaque(false);
            card.add(content, BorderLayout.CENTER);
            return content;
        }

        private void placeRow(JPanel container, int y, int gap, Component... components) {
            int x = 0;
            for (Component component : components) {
                Dimension preferred = component.getPreferredSize();
                component.setBounds(x, y, preferred.width, preferred.height);
                container.add(component);
                x += preferred.width + gap;
            }
        }

        private String paletteButtonText() {
            return "切换色卡：" + theme.paletteName().label();
        }

        private void cyclePalette() {
            PaletteName[] values = PaletteName.values();
            PaletteName next = values[(theme.paletteName().ordinal() + 1) % values.length];
            setTheme(theme.withPaletteName(next));
        }

        public AetherTheme theme() {
            return theme;
        }

        public void setTheme(AetherTheme updated) {
            this.theme = updated;
            Aether.applyTheme(this, updated);
            if (paletteButton != null) {
                paletteButton.setText(paletteButtonText());
            }
            if (darkSwitch != null) {
                darkSwitch.setCheckedImmediate(updated.themeMode() == ThemeMode.DARK);
            }
            if (reducedSwitch != null) {
                reducedSwitch.setCheckedImmediate(updated.reducedTransparency());
            }
            updateStatus();
            repaint();
        }

        private void updateStatus() {
            if (statusLabel == null) {
                return;
            }
            SurfaceStyle style = SurfaceResolver.resolve(theme, null, null);
            String state = switch (theme.themeMode()) {
                case LIGHT -> "浅色";
                case DARK -> "深色";
            };
            String fallback = style.translucent() ? "" : " · 实色回退";
            statusLabel.setText(state + " · " + theme.paletteName().label() + " · 表面 "
                    + theme.surfaceMode().key() + " · 透明 " + theme.transparencyLevel().key() + fallback);
        }

        @Override
        protected void paintComponent(Graphics g) {
            super.paintComponent(g);
            if (getWidth() <= 0 || getHeight() <= 0) {
                return;
            }
            Graphics2D g2 = (Graphics2D) g.create();
            AetherPainter.paintAmbientBackground(g2, getWidth(), getHeight(), theme);
            g2.dispose();
        }
    }
}
