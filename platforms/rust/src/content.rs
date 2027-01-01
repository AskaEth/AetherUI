// SPDX-License-Identifier: Apache-2.0
use crate::{Aether, ButtonKind, Item, Role, Tone};
use iced::widget::{button, column, container, row, scrollable, space, text};
use iced::{Center, Element, Fill, Font, Length, border};

/// Zero-based pages. Invalid sizes become 1 and out-of-range pages clamp.
#[derive(Clone, Copy, Debug, Eq, PartialEq)]
pub struct Page {
    index: usize,
    pages: usize,
    start: usize,
    end: usize,
}
impl Page {
    pub fn new(total: usize, per_page: usize, requested: usize) -> Self {
        let size = per_page.max(1);
        let pages = total.div_ceil(size).max(1);
        let index = requested.min(pages - 1);
        let start = index * size;
        Self {
            index,
            pages,
            start,
            end: start.saturating_add(size).min(total),
        }
    }
    pub fn index(self) -> usize {
        self.index
    }
    pub fn count(self) -> usize {
        self.pages
    }
    pub fn range(self) -> std::ops::Range<usize> {
        self.start..self.end
    }
    pub fn next(self) -> Option<usize> {
        (self.index + 1 < self.pages).then_some(self.index + 1)
    }
    pub fn previous(self) -> Option<usize> {
        self.index.checked_sub(1)
    }
}

pub fn matches_query(haystack: &str, query: &str) -> bool {
    let lower = haystack.to_lowercase();
    query
        .split_whitespace()
        .all(|term| lower.contains(&term.to_lowercase()))
}

pub struct TableRow<M> {
    pub cells: Vec<String>,
    pub selected: bool,
    pub select: Option<M>,
}
pub struct TreeNode<M> {
    pub item: Item<M>,
    pub expanded: bool,
    pub children: Vec<TreeNode<M>>,
}
impl<M> TreeNode<M> {
    pub fn leaf(item: Item<M>) -> Self {
        Self {
            item,
            expanded: false,
            children: Vec::new(),
        }
    }
    pub fn visible(&self) -> Vec<(usize, &Item<M>, bool, bool)> {
        let mut pending = vec![(0, self)];
        let mut result = vec![];
        while let Some((depth, node)) = pending.pop() {
            result.push((depth, &node.item, !node.children.is_empty(), node.expanded));
            if node.expanded {
                pending.extend(node.children.iter().rev().map(|n| (depth + 1, n)));
            }
        }
        result
    }
}

impl Aether {
    pub fn heading<'a, M: 'a>(self, title: &str, subtitle: &str) -> Element<'a, M> {
        column![
            text(title.to_owned())
                .size(22)
                .color(self.color(Role::Text)),
            text(subtitle.to_owned())
                .size(14)
                .color(self.color(Role::Muted))
        ]
        .spacing(6)
        .into()
    }
    pub fn stat_card<'a, M: 'a>(
        self,
        label: &str,
        value: &str,
        trend: Option<(&str, Tone)>,
        chart: Option<Element<'a, M>>,
    ) -> Element<'a, M> {
        let mut header = row![
            text(label.to_owned())
                .color(self.color(Role::Muted))
                .size(14)
        ]
        .spacing(10)
        .align_y(Center);
        if let Some((note, tone)) = trend {
            header = header.push(self.badge(note, tone));
        }
        let mut content = column![
            header.wrap(),
            text(value.to_owned())
                .size(30)
                .color(self.color(Role::Primary))
        ]
        .spacing(9);
        if let Some(c) = chart {
            content = content.push(c);
        }
        self.card(content)
    }
    pub fn summary<'a, M: 'a>(self, items: &[(&str, &str)]) -> Element<'a, M> {
        row(items.iter().map(|&(label, value)| {
            column![
                text(label.to_owned())
                    .color(self.color(Role::Muted))
                    .size(13),
                text(value.to_owned()).size(17)
            ]
            .spacing(6)
            .width(135)
            .into()
        }))
        .spacing(16)
        .wrap()
        .into()
    }
    pub fn detail_header<'a, M: 'a>(self, title: &str, detail: &str, tag: &str) -> Element<'a, M> {
        row![self.badge(tag, Tone::Primary), self.heading(title, detail)]
            .spacing(16)
            .align_y(Center)
            .wrap()
            .into()
    }
    pub fn content_panel<'a, M: 'a>(
        self,
        title: &str,
        subtitle: &str,
        body: impl Into<Element<'a, M>>,
    ) -> Element<'a, M> {
        self.card(column![self.heading(title, subtitle), body.into()].spacing(18))
    }
    /// The copy action receives the original string, including its final newline.
    pub fn code_card<'a, M: Clone + 'a>(
        self,
        language: &str,
        source: &str,
        copy: impl FnOnce(String) -> M,
    ) -> Element<'a, M> {
        let code = source
            .lines()
            .enumerate()
            .map(|(i, s)| format!("{:>2}    {s}", i + 1))
            .collect::<Vec<_>>()
            .join("\n");
        let body = container(
            text(code)
                .font(Font::MONOSPACE)
                .size(14)
                .wrapping(text::Wrapping::None)
                .color(self.color(Role::DataBlue)),
        )
        .padding(16)
        .width(Fill)
        .style(move |_| {
            container::background(self.color(Role::Soft)).border(border::rounded(self.radii()[1]))
        });
        self.card(
            column![
                row![
                    text(language.to_owned()).width(Fill),
                    self.soft("复制", Some(copy(source.to_owned())))
                ]
                .align_y(Center),
                scrollable(body).horizontal()
            ]
            .spacing(12),
        )
    }
    pub fn pagination<'a, M: Clone + 'a>(
        self,
        page: Page,
        change: impl Fn(usize) -> M,
    ) -> Element<'a, M> {
        row![
            self.soft("上一页", page.previous().map(&change)),
            text(format!("{} / {}", page.index + 1, page.pages)).size(14),
            self.soft("下一页", page.next().map(change))
        ]
        .spacing(13)
        .align_y(Center)
        .wrap()
        .into()
    }
    pub fn list<'a, M: Clone + 'a>(
        self,
        items: impl IntoIterator<Item = Item<M>>,
    ) -> Element<'a, M> {
        column(items.into_iter().map(|i| {
            self.action(
                i.label,
                i.message,
                if i.active {
                    ButtonKind::Primary
                } else {
                    ButtonKind::Quiet
                },
            )
            .width(Fill)
            .into()
        }))
        .spacing(5)
        .into()
    }
    /// Columns have equal shares. Supply the visible rows, after sorting and paging.
    pub fn table<'a, M: Clone + 'a>(
        self,
        headers: Vec<Item<M>>,
        rows: impl IntoIterator<Item = TableRow<M>>,
    ) -> Element<'a, M> {
        let n = headers.len();
        if n == 0 {
            return self.empty_state("暂无列", "请先设置表头");
        }
        let head = row(headers.into_iter().map(|item| {
            self.action(
                item.label,
                item.message,
                if item.active {
                    ButtonKind::Primary
                } else {
                    ButtonKind::Soft
                },
            )
            .padding([9, 4])
            .width(Fill)
            .into()
        }))
        .spacing(5);
        let mut body = column![head].spacing(4);
        for mut record in rows {
            record.cells.resize(n, String::new());
            let active = record.selected;
            let cells = row(record
                .cells
                .into_iter()
                .map(|s| text(s).size(14).center().width(Fill).into()))
            .spacing(5)
            .align_y(Center);
            body = body.push(
                button(cells)
                    .padding([13, 0])
                    .width(Fill)
                    .on_press_maybe(record.select)
                    .style(move |_, state| {
                        let fill = if active { Role::Soft } else { Role::Surface };
                        button::Style {
                            background: Some(
                                self.color(if state == button::Status::Hovered {
                                    Role::Border
                                } else {
                                    fill
                                })
                                .into(),
                            ),
                            border: border::rounded(self.radii()[2])
                                .width(if active { 1. } else { 0. })
                                .color(self.color(Role::Primary)),
                            text_color: self.color(if active { Role::Primary } else { Role::Text }),
                            ..Default::default()
                        }
                    }),
            );
        }
        body.into()
    }
    pub fn tree_view<'a, M: Clone + 'a>(self, roots: &[TreeNode<M>]) -> Element<'a, M> {
        column(
            roots
                .iter()
                .flat_map(TreeNode::visible)
                .map(|(depth, item, branch, expanded)| {
                    let icon = if !branch {
                        "·"
                    } else if expanded {
                        "▾"
                    } else {
                        "▸"
                    };
                    let entry = self
                        .action(
                            format!("{icon}    {}", item.label),
                            item.message.clone(),
                            if item.active {
                                ButtonKind::Primary
                            } else {
                                ButtonKind::Soft
                            },
                        )
                        .width(Fill)
                        .padding([9, 14]);
                    row![space().width((depth.min(8) * 16) as f32), entry].into()
                }),
        )
        .spacing(6)
        .into()
    }
    pub fn command_palette<'a, M: Clone + 'a>(
        self,
        query: &str,
        items: impl IntoIterator<Item = Item<M>>,
        input: impl Fn(String) -> M + 'a,
    ) -> Element<'a, M> {
        let choices: Vec<_> = items
            .into_iter()
            .filter(|x| x.message.is_some() && matches_query(&x.label, query))
            .collect();
        let first = choices
            .iter()
            .find(|i| i.active)
            .or(choices.first())
            .and_then(|x| x.message.clone());
        let results = if choices.is_empty() {
            self.empty_state("没有匹配项", "试试其他关键词")
        } else {
            self.scroll_bar(self.list(choices)).height(230).into()
        };
        column![
            self.text_field("搜索命令", query, input)
                .id("aether-command")
                .on_submit_maybe(first),
            results
        ]
        .spacing(10)
        .into()
    }
    pub fn empty_state<'a, M: 'a>(self, title: &str, detail: &str) -> Element<'a, M> {
        container(self.heading(title, detail))
            .padding(24)
            .center_x(Fill)
            .into()
    }
    pub fn error_state<'a, M: Clone + 'a>(self, detail: &str, retry: M) -> Element<'a, M> {
        column![
            self.notice(detail, Tone::Danger, None),
            self.soft("重试", Some(retry))
        ]
        .spacing(10)
        .into()
    }
    pub fn skeleton<'a, M: 'a>(
        self,
        width: impl Into<Length>,
        height: f32,
        phase: f32,
    ) -> Element<'a, M> {
        let glow = if self.reduced_motion {
            0.
        } else {
            (phase * std::f32::consts::TAU).sin() * 0.15
        };
        container(space())
            .width(width)
            .height(height)
            .style(move |_| {
                container::background(self.color(Role::Line).scale_alpha(0.22 + glow))
                    .border(border::rounded(self.radii()[2]))
            })
            .into()
    }
    pub fn spinner<'a, M: 'a>(self, phase: f32, label: &str) -> Element<'a, M> {
        let frame = if self.reduced_motion {
            0
        } else {
            (phase.rem_euclid(1.) * 8.) as usize % 8
        };
        let dots = row((0..8).map(|i| {
            container(space())
                .width(6)
                .height(6)
                .style(move |_| {
                    container::background(
                        self.color(Role::Primary)
                            .scale_alpha(1. - ((frame + 8 - i) % 8) as f32 / 10.),
                    )
                    .border(border::rounded(3))
                })
                .into()
        }))
        .spacing(3);
        row![dots, text(label.to_owned()).size(14)]
            .spacing(12)
            .align_y(Center)
            .into()
    }
}
