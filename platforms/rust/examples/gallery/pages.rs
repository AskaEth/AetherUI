// SPDX-License-Identifier: Apache-2.0
use super::*;
use iced::widget::column;

impl App {
    fn tabs<'a>(&self, labels: &[&str], selected: usize, send: impl Fn(usize) -> Msg) -> View<'a> {
        self.ui.tabs(
            labels
                .iter()
                .enumerate()
                .map(|(i, label)| Item::new(*label, send(i)).selected(i == selected)),
        )
    }
    fn section<'a>(&self, title: &str, content: impl Into<View<'a>>) -> View<'a> {
        self.ui
            .card(column![text(title.to_owned()).size(18), content.into()].spacing(15))
    }
    fn pair<'a>(&self, left: View<'a>, right: View<'a>) -> View<'a> {
        if self.width < 890. {
            column![left, right].spacing(16).into()
        } else {
            row![container(left).width(Fill), container(right).width(Fill)]
                .spacing(16)
                .into()
        }
    }
    fn header(&self) -> View<'_> {
        let ui = self.ui;
        let title: View = if self.narrow() {
            ui.select(&PAGES_TITLES, Some(PAGES[self.page.target()].1), |label| {
                Msg::Go(PAGES.iter().position(|p| p.1 == label).unwrap_or_default())
            })
        } else {
            row![
                text("组件画廊").size(14).color(ui.color(Role::Muted)),
                text("/").color(ui.color(Role::Line)),
                text(PAGES[self.page.target()].1).size(16)
            ]
            .spacing(12)
            .align_y(Center)
            .into()
        };
        let actions = ui.action_group([
            ui.tooltip(
                ui.soft(
                    if self.narrow() { "⌘" } else { "搜索命令" },
                    Some(Msg::Overlay(Overlay::Commands)),
                )
                .padding([9, 12]),
                "搜索命令   Ctrl+K",
            ),
            ui.soft(if ui.dark { "浅色" } else { "深色" }, Some(Msg::Dark))
                .padding([9, 12])
                .into(),
        ]);
        row![container(title).width(Fill), actions]
            .spacing(10)
            .align_y(Center)
            .into()
    }
    pub(super) fn view(&self) -> View<'_> {
        let ui = self.ui;
        if self.player.fullscreen {
            return self.media();
        }
        let mut layout = row![].spacing(22);
        if !self.narrow() {
            let nav = PAGES.iter().enumerate().map(|(i, &(_, title))| NavItem {
                glyph: format!("{:02}", i + 1),
                item: Item::new(title, Msg::Go(i)).selected(i == self.page.target()),
            });
            layout = layout.push(ui.sidebar(
                "Aether  /  Iced",
                nav,
                self.side,
                Some(Msg::ToggleSide),
                None,
            ));
        }
        let content = ui.view(&self.page, |id| {
            let page = match id {
                0 => self.charts(),
                1 => self.controls(),
                2 => self.forms(),
                3 => self.pickers(),
                4 => self.data(),
                5 => self.content(),
                6 => self.structure(),
                7 => self.layout(),
                8 => self.feedback(),
                9 => self.media(),
                10 => self.files(),
                _ => self.appearance(),
            };
            ui.scroll_bar(
                container(page)
                    .width(Fill)
                    .padding(iced::Padding::default().right(10).bottom(20)),
            )
            .id("content")
            .height(Fill)
            .into()
        });
        let content = if self.page.phase() == Phase::Exit {
            content.map(|_| Msg::Ignore)
        } else {
            content
        };
        let right = column![self.header(), content]
            .spacing(20)
            .width(Fill)
            .height(Fill);
        let base: View = container(layout.push(right))
            .padding(if self.narrow() { 13 } else { 20 })
            .width(Fill)
            .height(Fill)
            .into();
        let base = if self.overlay == Overlay::None {
            base
        } else {
            base.map(|_| Msg::Ignore)
        };
        let close = Msg::Overlay(Overlay::None);
        let base = match self.overlay {
            Overlay::None => base,
            Overlay::Menu => ui.popover(
                base,
                ui.menu([
                    Item::new("左右分栏", Msg::Vertical(false)).selected(!self.vertical),
                    Item::new("上下分栏", Msg::Vertical(true)).selected(self.vertical),
                    Item::disabled("导出工作区"),
                ]),
                close,
            ),
            Overlay::Commands => ui.dialog(
                base,
                "前往分类",
                ui.command_palette(
                    &self.query,
                    PAGES
                        .iter()
                        .enumerate()
                        .map(|(i, p)| Item::new(p.1, Msg::Go(i))),
                    Msg::Command,
                ),
                close,
            ),
            Overlay::Dialog => ui.dialog(
                base,
                "专注计划",
                column![
                    ui.detail_header(&self.title, &self.plan_detail(), "进行中"),
                    ui.progress(self.goals[self.group].progress),
                    ui.button("编辑计划", Some(Msg::Go(2)))
                ]
                .spacing(18)
                .into(),
                close,
            ),
            Overlay::Confirm => ui.confirm_dialog(
                base,
                "重置目标",
                "进度将归零，任务和安排会保留。",
                Msg::Reset,
                close,
            ),
            Overlay::Drawer => ui.drawer(base, "计划明细", self.content(), close),
            Overlay::Files => ui.dialog(
                base,
                "选择示例文件",
                ui.list(
                    ["读书笔记.md", "章节摘要.txt", "封面.png"]
                        .map(|name| Item::new(name, Msg::AddFile(name))),
                ),
                close,
            ),
        };
        if let Some(note) = &self.toast {
            ui.toast(base, note, Tone::Success, Msg::Dismiss(self.toast_id))
        } else {
            base
        }
    }

    fn charts(&self) -> View<'_> {
        let u = self.ui;
        let current = &[45., 82., 60., 105., 120., 72., 96.];
        let last = &[30., 42., 76., 48., 75., 52., 65.];
        let day = self.selected;
        let change = (current[day] - last[day]) as i32;
        let style = self.tabs(&["折线", "面积", "柱状"], self.chart as usize, |i| {
            Msg::Bar([ChartKind::Line, ChartKind::Area, ChartKind::Bar][i])
        });
        let plot = u.chart(
            self.chart,
            vec![
                Series {
                    label: "本周",
                    values: current,
                    color: Role::DataBlue,
                },
                Series {
                    label: "上周",
                    values: last,
                    color: Role::DataTeal,
                },
            ],
            &WEEKS,
            Some(day),
            Msg::Sample,
        );
        let header = row![u.heading("每周专注", "最近两周的每日时长 · 分钟"), style]
            .spacing(22)
            .align_y(Center)
            .wrap();
        column![
            u.card(column![header, plot].spacing(16)),
            self.pair(
                u.stat_card(
                    &format!("{}专注时长", WEEKS[day]),
                    &format!("{} 分钟", current[day]),
                    Some((
                        &format!("{change:+} 分钟"),
                        if change >= 0 {
                            Tone::Success
                        } else {
                            Tone::Warning
                        }
                    )),
                    Some(u.sparkline(current, Role::DataBlue))
                ),
                u.stat_card(
                    "本周累计",
                    "580 分钟",
                    Some(("完成 83%", Tone::Primary)),
                    Some(u.sparkline(&[45., 127., 187., 292., 412., 484., 580.], Role::DataTeal))
                )
            ),
            u.status_bar("图表", "移动指针、点按或使用方向键切换日期", Tone::Primary),
        ]
        .spacing(16)
        .into()
    }
    fn controls(&self) -> View<'_> {
        let u = self.ui;
        let Goal { enabled, progress } = self.goals[self.group];
        let pct = format!("{:.0}%", progress * 100.);
        let mut goal = column![
            self.tabs(&["日目标", "周目标"], self.group, Msg::Group),
            u.switch("启用目标", enabled, Msg::Enabled),
            u.divider()
        ]
        .spacing(18);
        if enabled {
            goal = goal
                .push(u.slider(progress, Msg::Progress))
                .push(u.progress(progress));
        }
        goal = goal.push(u.notice(
            if enabled {
                format!("目标已完成 {pct}")
            } else {
                "目标已暂停".into()
            },
            Tone::Primary,
            None,
        ));
        let actions = u.action_group([
            u.button(
                "保存进度",
                enabled.then(|| Msg::Notify("进度已保存".into())),
            )
            .into(),
            u.soft("重置", Some(Msg::Overlay(Overlay::Confirm))).into(),
            u.button("禁用", None).into(),
        ]);
        column![
            u.content_panel(
                "目标进度",
                "拖动滑块同步调整进度条和提示内容。",
                goal.push(actions)
            ),
            self.section(
                "状态徽标",
                u.action_group([
                    u.badge("计划中", Tone::Primary),
                    u.badge("已完成", Tone::Success),
                    u.badge("即将到期", Tone::Warning),
                    u.badge("未同步", Tone::Danger)
                ])
            ),
            u.bottom_bar(
                "外观设置也会应用到这些控件。",
                u.soft("查看外观", Some(Msg::Go(11))).into()
            )
        ]
        .spacing(16)
        .into()
    }
    fn forms(&self) -> View<'_> {
        let u = self.ui;
        let rest = NumberRange::new(0, 30, 1).unwrap();
        let duration = NumberRange::new(5, 180, 5).unwrap();
        let invalid = duration.parse(&self.draft).is_none();
        let mut freq = column![
            row![
                u.radio("仅本次", false, Some(self.repeat), Msg::Repeat),
                u.radio("每周", true, Some(self.repeat), Msg::Repeat)
            ]
            .spacing(18)
        ]
        .spacing(14);
        if self.repeat {
            freq = freq
                .push(
                    u.multi_select(
                        WEEKS
                            .iter()
                            .enumerate()
                            .map(|(i, day)| (*day, self.days[i], Msg::Day(i))),
                    ),
                )
                .push(u.check_box("全选工作日", self.workdays(), Msg::Workdays));
        }
        let missing = self.repeat && !self.days.contains(&true);
        let fields = column![
            u.form_field(
                "任务名称",
                u.text_field("输入任务", &self.title, Msg::Title),
                self.title.trim().is_empty().then_some("请输入名称")
            ),
            self.pair(
                u.form_field(
                    "专注时长 · 分钟",
                    u.input_number(&self.draft, duration, Msg::Draft),
                    invalid.then_some("请输入 5 到 180 的整数")
                ),
                u.form_field(
                    "休息时长 · 分钟",
                    u.input_number(&self.rest, rest, Msg::Rest),
                    rest.parse(&self.rest)
                        .is_none()
                        .then_some("请输入 0 到 30 的整数")
                )
            ),
            u.form_field("重复日期", freq, missing.then_some("请至少选择一天")),
            u.form_field("专注备注", u.text_area(&self.notes, Msg::Edit), None),
            u.button(
                "保存安排",
                (!invalid
                    && !missing
                    && !self.title.trim().is_empty()
                    && rest.parse(&self.rest).is_some())
                .then(|| Msg::Notify("安排已保存".into()))
            ),
        ]
        .spacing(16);
        self.section("专注安排", fields)
    }
    fn pickers(&self) -> View<'_> {
        let u = self.ui;
        let calendar = u.date_picker(
            self.month,
            self.date,
            Date::new(2026, 1, 1).unwrap()..=Date::new(2030, 12, 31).unwrap(),
            Msg::Month,
            Msg::Date,
        );
        let time = TimeRange::new(21600, 79200, 300).unwrap();
        self.pair(
            u.content_panel(
                "生效日期",
                &self.date.to_string(),
                column![
                    calendar,
                    u.divider(),
                    u.form_field(
                        "开始时间 · 每次调整 5 分钟",
                        u.time_picker(time, self.seconds, Msg::Time),
                        None
                    )
                ]
                .spacing(18),
            ),
            self.section(
                "任务标记",
                column![
                    u.color_picker(&self.color, Msg::Color),
                    u.divider(),
                    u.form_field(
                        "搜索环境",
                        u.combo_box(
                            &self.choices,
                            "选择环境",
                            Some(&self.location),
                            Msg::Location
                        ),
                        None
                    ),
                    u.form_field(
                        "录入快捷键",
                        u.focus(
                            self.shortcut.recording,
                            u.key_sequence_edit(&self.shortcut, Msg::Record)
                        ),
                        None
                    ),
                    text("Esc 取消，退格键清空。这里只记录组合键。")
                        .size(13)
                        .color(u.color(Role::Muted))
                ]
                .spacing(18),
            ),
        )
    }
    fn data(&self) -> View<'_> {
        let u = self.ui;
        let page = Page::new(RECORDS.len(), 5, self.index);
        let mut ids: Vec<_> = (0..RECORDS.len()).collect();
        ids.sort_by(|&a, &b| {
            let x = RECORDS[a];
            let y = RECORDS[b];
            let order = match self.sort {
                0 => x.0.cmp(y.0),
                1 => x.1.cmp(&y.1),
                _ => x.2.cmp(y.2),
            };
            if self.ascending {
                order
            } else {
                order.reverse()
            }
        });
        let visible = &ids[page.range()];
        let body = if self.table {
            let headers = ["任务", "分钟", "分类"]
                .into_iter()
                .enumerate()
                .map(|(i, s)| {
                    Item::new(
                        if self.sort == i {
                            format!("{} {}", s, if self.ascending { "↑" } else { "↓" })
                        } else {
                            s.into()
                        },
                        Msg::Sort(i),
                    )
                    .selected(i == self.sort)
                })
                .collect();
            u.table(
                headers,
                visible.iter().map(|&i| {
                    let (name, n, kind) = RECORDS[i];
                    TableRow {
                        cells: vec![name.into(), n.to_string(), kind.into()],
                        selected: self.row == i,
                        select: Some(Msg::Row(i)),
                    }
                }),
            )
        } else {
            u.list(visible.iter().map(|&i| {
                Item::new(
                    format!("{}    ·    {} 分钟", RECORDS[i].0, RECORDS[i].1),
                    Msg::Row(i),
                )
                .selected(i == self.row)
            }))
        };
        column![
            u.card(
                column![
                    u.top_bar(
                        "专注记录",
                        self.tabs(&["表格", "列表"], usize::from(!self.table), |i| {
                            Msg::Table(i == 0)
                        })
                    ),
                    body,
                    u.pagination(page, Msg::Page)
                ]
                .spacing(14)
            ),
            u.card(
                row![
                    u.detail_header(
                        RECORDS[self.row].0,
                        &format!("{} 分钟", RECORDS[self.row].1),
                        RECORDS[self.row].2
                    ),
                    u.soft("查看详情", Some(Msg::Go(5)))
                ]
                .spacing(20)
                .align_y(Center)
                .wrap()
            )
        ]
        .spacing(16)
        .into()
    }
    fn content(&self) -> View<'_> {
        let u = self.ui;
        let (title, minutes, kind) = RECORDS[self.row];
        let code = format!(
            "let minutes = {minutes};\nlet ratio = minutes as f32 / 120.0;\nui.progress(ratio)"
        );
        column![
            u.card(
                column![
                    u.detail_header(title, "专注记录  /  任务详情", kind),
                    u.divider(),
                    u.summary(&[
                        ("时长", &format!("{minutes} 分钟")),
                        ("专注地点", self.location),
                        ("日期", &self.date.to_string())
                    ]),
                    u.progress(minutes as f32 / 120.)
                ]
                .spacing(18)
            ),
            u.code_card("Rust · 进度条", &code, Msg::Copy),
            u.soft("返回数据展示", Some(Msg::Go(4)))
        ]
        .spacing(16)
        .into()
    }
    fn structure(&self) -> View<'_> {
        let u = self.ui;
        let names = [
            "工作",
            "设计评审",
            "整理笔记",
            "学习",
            "晨间阅读",
            "写作练习",
        ];
        let make = |i: usize| Item::new(names[i], Msg::Tree(i)).selected(i == self.tree);
        let roots = [0, 3].map(|id| TreeNode {
            item: make(id),
            expanded: self.branches[id / 3],
            children: vec![TreeNode::leaf(make(id + 1)), TreeNode::leaf(make(id + 2))],
        });
        let mut path = vec![Item::new("全部任务", Msg::Go(4)), make(self.tree / 3 * 3)];
        if !self.tree.is_multiple_of(3) {
            path.push(make(self.tree));
        }
        column![
            u.content_panel(
                "任务目录",
                "展开分组或选择任务，下方面包屑会同步更新。",
                column![
                    u.tool_bar(
                        [
                            u.button("搜索命令", Some(Msg::Overlay(Overlay::Commands)))
                                .into(),
                            u.soft("专注记录", Some(Msg::Go(4))).into()
                        ],
                        false
                    ),
                    u.tree_view(&roots),
                    u.breadcrumb(path)
                ]
                .spacing(14)
            ),
            u.card(u.accordion(
                "键盘操作",
                Msg::Expand(!self.expanded),
                self.expanded.then(|| {
                    text(
                        "Ctrl + K 搜索分类，Ctrl + B 折叠侧栏。使用 Tab 切换输入框，Esc 关闭浮层。",
                    )
                    .size(14)
                    .into()
                })
            ))
        ]
        .spacing(16)
        .into()
    }
    fn layout(&self) -> View<'_> {
        let u = self.ui;
        let pane = u
            .split_view(
                &self.panes,
                |notes| {
                    let inner = if *notes {
                        u.heading("笔记", "阅读第三章，记下三个要点。右键此区域可调整布局。")
                    } else {
                        u.heading("任务", "晨间阅读\n\n整理书摘")
                    };
                    let panel = container(u.scroll_bar(inner))
                        .width(Fill)
                        .height(Fill)
                        .padding(16)
                        .style(move |_| {
                            iced::widget::container::background(u.color(if *notes {
                                Role::SuccessSoft
                            } else {
                                Role::Soft
                            }))
                            .border(iced::border::rounded(u.radii()[1]))
                        });
                    u.context_menu(panel, Msg::Overlay(Overlay::Menu))
                },
                Msg::Split,
            )
            .height(205);
        u.card(
            column![
                u.top_bar(
                    "工作空间",
                    u.menu_bar([
                        Item::new("计划", Msg::Overlay(Overlay::Dialog)),
                        Item::new("视图", Msg::Overlay(Overlay::Menu))
                    ])
                ),
                pane,
                u.switch("上下分栏", self.vertical, Msg::Vertical),
                u.bottom_bar(
                    "拖动中间的分隔条调整比例",
                    u.soft("还原布局", Some(Msg::Vertical(false))).into()
                ),
                u.status_bar("已同步", "工作区  /  阅读计划", Tone::Success)
            ]
            .spacing(18),
        )
    }
    fn feedback(&self) -> View<'_> {
        let u = self.ui;
        let status = match self.status {
            0 => column![
                u.spinner(self.phase, "正在刷新"),
                u.skeleton(Fill, 17., self.phase),
                u.skeleton(176, 17., self.phase),
                u.skeleton(Fill, 46., self.phase)
            ]
            .spacing(13)
            .into(),
            1 => u.empty_state("暂无记录", "完成一次专注后在这里查看记录。"),
            2 => u.error_state("加载失败，请检查连接。", Msg::Status(3)),
            _ => u.notice("已更新全部记录", Tone::Success, None),
        };
        column![
            u.content_panel(
                "计划操作",
                "Esc 可关闭浮层。",
                u.action_group([
                    u.button("查看计划", Some(Msg::Overlay(Overlay::Dialog)))
                        .into(),
                    u.soft("确认弹窗", Some(Msg::Overlay(Overlay::Confirm)))
                        .into(),
                    u.soft("打开抽屉", Some(Msg::Overlay(Overlay::Drawer)))
                        .into(),
                    u.soft("轻提示", Some(Msg::Notify("计划已保存".into())))
                        .into(),
                    u.tooltip(
                        u.soft("?", Some(Msg::Overlay(Overlay::Commands))),
                        "打开命令面板"
                    )
                ])
            ),
            self.section(
                "内容状态",
                column![
                    self.tabs(&["加载", "空态", "错误", "完成"], self.status, Msg::Status),
                    status
                ]
                .spacing(19)
            ),
            u.notice(
                "状态演示使用本地数据，不发起网络请求。",
                Tone::Primary,
                None
            )
        ]
        .spacing(16)
        .into()
    }
    pub(super) fn media(&self) -> View<'_> {
        let u = self.ui;
        let body = u.video_player(visual::scene(self), self.player, Msg::Player);
        if self.player.fullscreen {
            return container(body).padding(22).center(Fill).into();
        }
        let queue = TITLES.iter().enumerate().map(|(i, title)| {
            Item::new(format!("0{}   {title}     00:24", i + 1), Msg::Track(i))
                .selected(i == self.track)
        });
        column![
            u.card(
                column![body, u.switch("模拟直播回看", self.player.live, Msg::Live)].spacing(14)
            ),
            self.section("播放队列", u.media_queue(queue, &self.filter, Msg::Filter))
        ]
        .spacing(16)
        .into()
    }
    fn files(&self) -> View<'_> {
        let u = self.ui;
        column![
            u.content_panel(
                "导入笔记",
                "可拖入本地文件，或从示例中选择。这里只校验文件名。",
                u.drop_zone(
                    &self.drop,
                    self.hover,
                    "支持 MD 和 TXT",
                    Some(Msg::Overlay(Overlay::Files)),
                    Msg::Clear
                )
            ),
            self.section("搜索路径", u.path_list_editor(&self.paths, Msg::Path))
        ]
        .spacing(16)
        .into()
    }
    fn appearance(&self) -> View<'_> {
        let u = self.ui;
        let hero = u.glass(
            column![
                text("Aether Mist").size(27),
                text(&self.backend).size(14),
                u.badge(
                    if u.blur() > 0 && u.containers {
                        "应用内背景采样"
                    } else {
                        "关闭背景采样"
                    },
                    Tone::Primary
                )
            ]
            .spacing(10),
            self.frost.as_ref(),
        );
        let opts = u.switch_group([
            u.switch("容器表面", u.containers, Msg::Surface),
            u.switch("减少透明度", u.reduced_transparency, Msg::Opaque),
            u.switch("减少动效", u.reduced_motion, Msg::Reduced),
        ]);
        column![
            hero,
            self.section(
                "主题与排版",
                column![
                    opts,
                    u.divider(),
                    self.tabs(
                        &["默认", "冰蓝", "浅绯", "暮色", "午夜"],
                        u.palette as usize,
                        Msg::Palette
                    ),
                    self.tabs(
                        &["默认圆角", "柔和圆角", "直角"],
                        u.radius as usize,
                        Msg::Radius
                    ),
                    self.tabs(&["紧凑", "舒适", "宽松"], u.density as usize, Msg::Density),
                    self.tabs(
                        &["实色", "云母", "磨砂", "轻透"],
                        u.surface as usize,
                        Msg::Finish
                    )
                ]
                .spacing(16)
            ),
            u.status_bar("Iced 0.14", "外观设置在切换分类后保留", Tone::Success)
        ]
        .spacing(16)
        .into()
    }
}
const PAGES_TITLES: [&str; 12] = {
    let mut list = [""; 12];
    let mut i = 0;
    while i < 12 {
        list[i] = PAGES[i].1;
        i += 1;
    }
    list
};
