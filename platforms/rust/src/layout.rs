// SPDX-License-Identifier: Apache-2.0
use crate::{Aether, ButtonKind, Role, Slide, Tone};
use iced::widget::{
    column, container, mouse_area, opaque, pane_grid, row, scrollable, space, stack, text, tooltip,
};
use iced::{Center, Color, Element, Fill, Length, border};

/// An absent message disables the item without reserving a sentinel value.
#[derive(Debug, Clone)]
pub struct Item<M> {
    pub label: String,
    pub message: Option<M>,
    pub active: bool,
}
impl<M> Item<M> {
    pub fn new(label: impl Into<String>, message: M) -> Self {
        Self {
            label: label.into(),
            message: Some(message),
            active: false,
        }
    }
    pub fn disabled(label: impl Into<String>) -> Self {
        Self {
            label: label.into(),
            message: None,
            active: false,
        }
    }
    pub fn selected(mut self, active: bool) -> Self {
        self.active = active;
        self
    }
}

pub struct NavItem<M> {
    pub glyph: String,
    pub item: Item<M>,
}

impl Aether {
    pub fn tabs<'a, M: Clone + 'a>(
        self,
        items: impl IntoIterator<Item = Item<M>>,
    ) -> Element<'a, M> {
        row(items.into_iter().map(|x| {
            self.action(
                x.label,
                x.message,
                if x.active {
                    ButtonKind::Primary
                } else {
                    ButtonKind::Soft
                },
            )
            .into()
        }))
        .spacing(5)
        .wrap()
        .into()
    }
    pub fn action_group<'a, M: 'a>(
        self,
        actions: impl IntoIterator<Item = Element<'a, M>>,
    ) -> Element<'a, M> {
        row(actions).spacing(9).align_y(Center).wrap().into()
    }
    pub fn switch_group<'a, M: 'a>(
        self,
        switches: impl IntoIterator<Item = Element<'a, M>>,
    ) -> Element<'a, M> {
        row(switches).spacing(18).align_y(Center).wrap().into()
    }
    pub fn tool_bar<'a, M: 'a>(
        self,
        tools: impl IntoIterator<Item = Element<'a, M>>,
        vertical: bool,
    ) -> Element<'a, M> {
        if vertical {
            column(tools).spacing(8).into()
        } else {
            self.action_group(tools)
        }
    }
    pub fn top_bar<'a, M: 'a>(
        self,
        title: impl Into<String>,
        actions: Element<'a, M>,
    ) -> Element<'a, M> {
        column![
            row![text(title.into()).size(21), actions]
                .spacing(18)
                .wrap(),
            self.divider()
        ]
        .spacing(12)
        .into()
    }
    pub fn bottom_bar<'a, M: 'a>(
        self,
        hint: impl Into<String>,
        actions: Element<'a, M>,
    ) -> Element<'a, M> {
        column![
            self.divider(),
            row![
                text(hint.into()).color(self.color(Role::Muted)).size(14),
                actions
            ]
            .spacing(14)
            .align_y(Center)
            .wrap()
        ]
        .spacing(12)
        .into()
    }
    pub fn status_bar<'a, M: 'a>(
        self,
        label: impl Into<String>,
        detail: impl Into<String>,
        tone: Tone,
    ) -> Element<'a, M> {
        row![
            self.badge(label, tone),
            text(detail.into()).color(self.color(Role::Muted)).size(13)
        ]
        .align_y(Center)
        .spacing(12)
        .wrap()
        .into()
    }
    pub fn scroll_bar<'a, M: 'a>(
        self,
        content: impl Into<Element<'a, M>>,
    ) -> scrollable::Scrollable<'a, M> {
        scrollable(content)
            .direction(scrollable::Direction::Vertical(
                scrollable::Scrollbar::new()
                    .width(7)
                    .scroller_width(6)
                    .margin(2),
            ))
            .style(move |theme, status| {
                let mut s = scrollable::default(theme, status);
                s.vertical_rail.background = None;
                s.vertical_rail.scroller.background =
                    self.color(Role::Primary).scale_alpha(0.55).into();
                s.vertical_rail.scroller.border = border::rounded(self.radii()[2]);
                s
            })
    }
    /// Optional fields share the internal scroll area and remain separate
    /// from the heading and collapse button. An empty item list is valid.
    pub fn sidebar<'a, M: Clone + 'a>(
        self,
        title: &str,
        entries: impl IntoIterator<Item = NavItem<M>>,
        slide: Slide,
        toggle: Option<M>,
        fields: Option<Element<'a, M>>,
    ) -> Element<'a, M> {
        let width = slide.width(74., 211.);
        let compact = width < 188.;
        let mut head = row![].align_y(Center).spacing(4);
        if !compact {
            head = head.push(text(title.to_owned()).size(18).width(Fill));
        }
        if let Some(msg) = toggle {
            head = head.push(
                self.soft(if slide.open() { "‹" } else { "›" }, Some(msg))
                    .padding([8, 15]),
            );
        }
        let mut content = column![].spacing(5).width(Fill);
        for NavItem { glyph, item } in entries {
            let label = if compact {
                glyph
            } else {
                format!("{glyph}    {}", item.label)
            };
            let kind = if item.active {
                ButtonKind::Primary
            } else {
                ButtonKind::Quiet
            };
            let entry = self
                .action(label, item.message, kind)
                .width(Fill)
                .padding([11, 10]);
            content = if compact {
                content.push(self.tooltip(entry, item.label))
            } else {
                content.push(entry)
            };
        }
        if !compact && let Some(slot) = fields {
            content = content.push(slot);
        }
        container(column![head, self.scroll_bar(content).height(Fill)].spacing(16))
            .padding(12)
            .width(width)
            .height(Fill)
            .clip(true)
            .style(move |_| {
                if self.containers {
                    self.panel(self.color(Role::Surface), false)
                } else {
                    container::Style::default()
                }
            })
            .into()
    }
    pub fn split_view<'a, T: 'a, M: Clone + 'a>(
        self,
        state: &'a pane_grid::State<T>,
        view: impl Fn(&'a T) -> Element<'a, M>,
        resize: impl Fn(pane_grid::ResizeEvent) -> M + 'a,
    ) -> pane_grid::PaneGrid<'a, M> {
        pane_grid(state, |_, state, _| pane_grid::Content::new(view(state)))
            .spacing(12)
            .min_size(65)
            .on_resize(10, resize)
    }
    pub fn menu_bar<'a, M: Clone + 'a>(
        self,
        items: impl IntoIterator<Item = Item<M>>,
    ) -> Element<'a, M> {
        row(items.into_iter().map(|i| {
            self.action(
                i.label,
                i.message,
                if i.active {
                    ButtonKind::Soft
                } else {
                    ButtonKind::Quiet
                },
            )
            .padding([8, 12])
            .into()
        }))
        .spacing(4)
        .wrap()
        .into()
    }
    pub fn menu<'a, M: Clone + 'a>(
        self,
        items: impl IntoIterator<Item = Item<M>>,
    ) -> Element<'a, M> {
        let body = column(items.into_iter().map(|i| {
            self.action(
                if i.active {
                    format!("✓  {}", i.label)
                } else {
                    i.label
                },
                i.message,
                ButtonKind::Quiet,
            )
            .width(Fill)
            .into()
        }))
        .spacing(3);
        container(body)
            .padding(7)
            .max_width(250)
            .style(move |_| self.panel(self.color(Role::Surface), true))
            .into()
    }
    /// Right click requests a menu. The application owns its location and state.
    pub fn context_menu<'a, M: Clone + 'a>(
        self,
        child: impl Into<Element<'a, M>>,
        open: M,
    ) -> Element<'a, M> {
        mouse_area(child).on_right_press(open).into()
    }
    pub fn breadcrumb<'a, M: Clone + 'a>(
        self,
        path: impl IntoIterator<Item = Item<M>>,
    ) -> Element<'a, M> {
        let mut result = row![].align_y(Center).spacing(5);
        for (i, item) in path.into_iter().enumerate() {
            if i > 0 {
                result = result.push(text("/").color(self.color(Role::Line)));
            }
            result = result.push(
                self.action(
                    item.label,
                    item.message,
                    if item.active {
                        ButtonKind::Soft
                    } else {
                        ButtonKind::Quiet
                    },
                )
                .padding([6, 10]),
            );
        }
        result.wrap().into()
    }
    pub fn accordion<'a, M: Clone + 'a>(
        self,
        title: &str,
        toggle: M,
        content: Option<Element<'a, M>>,
    ) -> Element<'a, M> {
        let mut parts = column![
            self.soft(
                format!("{}   {title}", if content.is_some() { "−" } else { "+" }),
                Some(toggle)
            )
            .width(Fill)
        ]
        .spacing(12);
        if let Some(body) = content {
            parts = parts.push(body);
        }
        parts.into()
    }
    pub fn tooltip<'a, M: 'a>(
        self,
        child: impl Into<Element<'a, M>>,
        hint: impl Into<String>,
    ) -> Element<'a, M> {
        tooltip(child, text(hint.into()).size(13), tooltip::Position::Top)
            .gap(6)
            .padding(10)
            .snap_within_viewport(true)
            .style(move |_| self.panel(self.color(Role::Surface), true))
            .into()
    }
    pub fn toast<'a, M: Clone + 'a>(
        self,
        base: Element<'a, M>,
        message: impl Into<String>,
        tone: Tone,
        close: M,
    ) -> Element<'a, M> {
        let note = container(self.notice(message, tone, Some(close))).max_width(360);
        stack![
            base,
            container(note)
                .padding(16)
                .align_right(Fill)
                .align_bottom(Fill)
        ]
        .into()
    }
    fn overlay<'a, M: Clone + 'a>(
        self,
        base: Element<'a, M>,
        layer: Element<'a, M>,
        dismiss: M,
        dim: bool,
    ) -> Element<'a, M> {
        let scrim = container(space()).width(Fill).height(Fill).style(move |_| {
            container::background(Color::BLACK.scale_alpha(if dim { 0.32 } else { 0. }))
        });
        stack![base, opaque(mouse_area(scrim).on_press(dismiss)), layer].into()
    }
    pub fn popover<'a, M: Clone + 'a>(
        self,
        base: Element<'a, M>,
        bubble: Element<'a, M>,
        dismiss: M,
    ) -> Element<'a, M> {
        let panel = container(opaque(bubble)).align_right(Fill).padding(12);
        self.overlay(base, panel.into(), dismiss, false)
    }
    fn modal_body<'a, M: Clone + 'a>(
        self,
        title: &str,
        body: Element<'a, M>,
        close: M,
    ) -> Element<'a, M> {
        column![
            row![
                text(title.to_owned()).size(22).width(Fill),
                self.soft("×", Some(close)).padding([6, 12])
            ]
            .align_y(Center),
            body
        ]
        .spacing(18)
        .into()
    }
    pub fn dialog<'a, M: Clone + 'a>(
        self,
        base: Element<'a, M>,
        title: &str,
        body: Element<'a, M>,
        close: M,
    ) -> Element<'a, M> {
        let panel = container(self.modal_body(title, body, close.clone()))
            .padding(22)
            .max_width(440)
            .width(Fill)
            .style(move |_| self.panel(self.color(Role::Surface), true));
        self.overlay(
            base,
            container(opaque(panel)).padding(18).center(Fill).into(),
            close,
            true,
        )
    }
    pub fn confirm_dialog<'a, M: Clone + 'a>(
        self,
        base: Element<'a, M>,
        title: &str,
        prompt: &str,
        confirm: M,
        cancel: M,
    ) -> Element<'a, M> {
        let body = column![
            text(prompt.to_owned()),
            self.action_group([
                self.soft("取消", Some(cancel.clone())).into(),
                self.action("确认", Some(confirm), ButtonKind::Danger)
                    .into()
            ])
        ]
        .spacing(22);
        self.dialog(base, title, body.into(), cancel)
    }
    pub fn drawer<'a, M: Clone + 'a>(
        self,
        base: Element<'a, M>,
        title: &str,
        body: Element<'a, M>,
        close: M,
    ) -> Element<'a, M> {
        let content = self.modal_body(
            title,
            self.scroll_bar(body).height(Fill).into(),
            close.clone(),
        );
        let panel = container(content)
            .padding(20)
            .height(Fill)
            .width(Length::Fill)
            .max_width(385)
            .style(move |_| self.panel(self.color(Role::Surface), true));
        self.overlay(
            base,
            container(opaque(panel))
                .align_right(Fill)
                .padding(10)
                .into(),
            close,
            true,
        )
    }
}
