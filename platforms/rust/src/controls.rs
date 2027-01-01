// SPDX-License-Identifier: Apache-2.0
use crate::{Aether, Role::*, Tone, theme::mix};
use iced::widget::{
    self, button, checkbox, column, combo_box, container, pick_list, progress_bar, row, rule, text,
    text_editor, text_input, toggler,
};
use iced::{Center, Color, Element, Fill, border};

#[derive(Clone, Copy, Debug, Eq, PartialEq)]
pub enum ButtonKind {
    Primary,
    Soft,
    Danger,
    Quiet,
}

#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub struct NumberRange {
    min: i32,
    max: i32,
    step: i32,
}
impl NumberRange {
    pub fn new(min: i32, max: i32, step: i32) -> Option<Self> {
        (min <= max && step > 0).then_some(Self { min, max, step })
    }
    pub fn parse(self, draft: &str) -> Option<i32> {
        let n = draft.trim().parse().ok()?;
        (self.min..=self.max).contains(&n).then_some(n)
    }
    pub fn change(self, value: i32, up: bool) -> i32 {
        value
            .saturating_add(if up { self.step } else { -self.step })
            .clamp(self.min, self.max)
    }
}

impl Aether {
    pub fn action<'a, M: Clone + 'a>(
        self,
        label: impl Into<String>,
        message: Option<M>,
        kind: ButtonKind,
    ) -> button::Button<'a, M> {
        let (fill, ink) = match kind {
            ButtonKind::Primary => (Primary, OnPrimary),
            ButtonKind::Soft => (Soft, Text),
            ButtonKind::Danger => (Danger, OnDanger),
            ButtonKind::Quiet => (Bg, Muted),
        };
        button(text(label.into()).size(14).center())
            .padding([(self.height() - 19.) / 2., 15.])
            .on_press_maybe(message)
            .style(move |_, status| {
                let shade = self.color(fill);
                let fg = self.color(ink);
                let (bg, fg) = match status {
                    button::Status::Pressed => (mix(shade, fg, 0.17), fg),
                    button::Status::Hovered => (mix(shade, fg, 0.08), fg),
                    button::Status::Disabled => {
                        (self.color(Soft), self.color(Muted).scale_alpha(0.6))
                    }
                    _ if kind == ButtonKind::Quiet => (Color::TRANSPARENT, fg),
                    _ => (shade, fg),
                };
                button::Style {
                    background: Some(bg.into()),
                    text_color: fg,
                    border: border::rounded(self.radii()[1]),
                    ..Default::default()
                }
            })
    }
    pub fn button<'a, M: Clone + 'a>(
        self,
        label: impl Into<String>,
        message: Option<M>,
    ) -> button::Button<'a, M> {
        self.action(label, message, ButtonKind::Primary)
    }
    pub fn soft<'a, M: Clone + 'a>(
        self,
        label: impl Into<String>,
        message: Option<M>,
    ) -> button::Button<'a, M> {
        self.action(label, message, ButtonKind::Soft)
    }
    pub fn badge<'a, M: 'a>(self, label: impl Into<String>, tone: Tone) -> Element<'a, M> {
        let (ink, base) = tone.roles();
        container(text(label.into()).size(13).color(self.color(ink)))
            .padding([5, 10])
            .style(move |_| {
                container::background(self.color(base)).border(border::rounded(self.radii()[2]))
            })
            .into()
    }
    pub fn notice<'a, M: Clone + 'a>(
        self,
        label: impl Into<String>,
        tone: Tone,
        close: Option<M>,
    ) -> Element<'a, M> {
        let (ink, base) = tone.roles();
        let mut content = row![
            text(label.into())
                .size(14)
                .color(self.color(ink))
                .width(Fill)
        ]
        .align_y(Center)
        .spacing(8);
        if let Some(msg) = close {
            content = content.push(
                self.action("×", Some(msg), ButtonKind::Quiet)
                    .padding([2, 8]),
            );
        }
        container(content)
            .padding([12, 15])
            .width(Fill)
            .style(move |_| {
                container::background(self.color(base)).border(border::rounded(self.radii()[1]))
            })
            .into()
    }
    pub fn divider<'a, M: 'a>(self) -> Element<'a, M> {
        rule::horizontal(1)
            .style(move |theme| rule::Style {
                color: self.color(Border),
                ..rule::default(theme)
            })
            .into()
    }
    pub fn progress<'a, M: 'a>(self, fraction: f32) -> Element<'a, M> {
        let fraction = if fraction.is_finite() {
            fraction.clamp(0., 1.)
        } else {
            0.
        };
        progress_bar(0.0..=1.0, fraction)
            .girth(7)
            .style(move |_| progress_bar::Style {
                background: self.color(Border).into(),
                bar: self.color(Primary).into(),
                border: border::rounded(self.radii()[2]),
            })
            .into()
    }
    pub fn slider<'a, M: Clone + 'a>(
        self,
        value: f32,
        change: impl Fn(f32) -> M + 'a,
    ) -> widget::Slider<'a, f32, M> {
        widget::slider(
            0.0..=1.0,
            if value.is_finite() {
                value.clamp(0., 1.)
            } else {
                0.
            },
            change,
        )
        .step(0.01_f32)
    }
    pub fn switch<'a, M: 'a>(
        self,
        label: impl Into<String>,
        checked: bool,
        change: impl Fn(bool) -> M + 'a,
    ) -> Element<'a, M> {
        toggler(checked)
            .label(label.into())
            .size(22)
            .spacing(10)
            .on_toggle(change)
            .style(move |theme, status| {
                let mut s = toggler::default(theme, status);
                s.background = self.color(if checked { Primary } else { Line }).into();
                s.foreground = self.color(if checked { OnPrimary } else { Surface }).into();
                s.text_color = Some(self.color(Text));
                s
            })
            .into()
    }
    /// Pass a bool, or None for a mixed group. Clicking a mixed group selects all.
    pub fn check_box<'a, M: 'a>(
        self,
        label: impl Into<String>,
        checked: impl Into<Option<bool>>,
        change: impl Fn(bool) -> M + 'a,
    ) -> Element<'a, M> {
        let state = checked.into();
        let marked = state != Some(false);
        let mut control = checkbox(marked)
            .label(label.into())
            .spacing(9)
            .size(20)
            .on_toggle(move |_| change(state != Some(true)))
            .style(move |theme, status| {
                let mut s = checkbox::primary(theme, status);
                s.border.radius = (self.radii()[2] / 2.).into();
                if marked {
                    s.background = self.color(Primary).into();
                    s.icon_color = self.color(OnPrimary);
                }
                s
            });
        if state.is_none() {
            control = control.icon(checkbox::Icon {
                font: iced::Font::DEFAULT,
                code_point: '−',
                size: Some(18.into()),
                line_height: text::LineHeight::default(),
                shaping: text::Shaping::Advanced,
            });
        }
        control.into()
    }
    pub fn radio<'a, T: Copy + Eq, M: Clone + 'a>(
        self,
        label: impl Into<String>,
        value: T,
        current: Option<T>,
        change: impl FnOnce(T) -> M,
    ) -> Element<'a, M> {
        widget::radio(label, value, current, change)
            .size(20)
            .spacing(9)
            .into()
    }
    fn field(self, focus: bool) -> iced::Border {
        border::rounded(self.radii()[1])
            .width(if focus { 2. } else { 1. })
            .color(self.color(if focus { Primary } else { Border }))
    }
    fn input_style(self, status: text_input::Status) -> text_input::Style {
        text_input::Style {
            border: self.field(matches!(status, text_input::Status::Focused { .. })),
            background: self.color(Soft).into(),
            value: self.color(Text),
            placeholder: self.color(Muted),
            icon: self.color(Primary),
            selection: self.color(Primary).scale_alpha(0.3),
        }
    }
    pub fn text_field<'a, M: Clone + 'a>(
        self,
        placeholder: &str,
        value: &str,
        change: impl Fn(String) -> M + 'a,
    ) -> text_input::TextInput<'a, M> {
        text_input(placeholder, value)
            .size(15)
            .padding([(self.height() - 20.) / 2., 12.])
            .on_input(change)
            .style(move |_, status| self.input_style(status))
    }
    pub fn text_area<'a, M: Clone + 'a>(
        self,
        content: &'a text_editor::Content,
        change: impl Fn(text_editor::Action) -> M + 'a,
    ) -> Element<'a, M> {
        text_editor(content)
            .height(106)
            .padding(12)
            .on_action(change)
            .style(move |theme, status| {
                let mut s = text_editor::default(theme, status);
                s.background = self.color(Soft).into();
                s.border = self.field(matches!(status, text_editor::Status::Focused { .. }));
                s
            })
            .into()
    }
    pub fn form_field<'a, M: 'a>(
        self,
        label: impl Into<String>,
        input: impl Into<Element<'a, M>>,
        error: Option<&str>,
    ) -> Element<'a, M> {
        let mut form = column![
            text(label.into()).color(self.color(Muted)).size(14),
            input.into()
        ]
        .spacing(7);
        if let Some(reason) = error {
            form = form.push(text(reason.to_owned()).color(self.color(Danger)).size(13));
        }
        form.into()
    }
    pub fn input_number<'a, M: Clone + 'a>(
        self,
        draft: &str,
        range: NumberRange,
        change: impl Fn(String) -> M + 'a,
    ) -> Element<'a, M> {
        let n = range.parse(draft);
        let adjust = |up| {
            n.and_then(|v| {
                let next = range.change(v, up);
                (v != next).then(|| change(next.to_string()))
            })
        };
        let dec = adjust(false);
        let inc = adjust(true);
        row![
            self.soft("−", dec),
            self.text_field("", draft, change),
            self.soft("+", inc)
        ]
        .spacing(6)
        .align_y(Center)
        .into()
    }
    pub fn select<'a, T: Clone + PartialEq + ToString + 'a, M: Clone + 'a>(
        self,
        options: &'a [T],
        selected: Option<T>,
        change: impl Fn(T) -> M + 'a,
    ) -> Element<'a, M> {
        pick_list(options, selected, change)
            .padding([9, 13])
            .width(Fill)
            .style(move |theme, status| pick_list::Style {
                background: self.color(Soft).into(),
                border: self.field(matches!(status, pick_list::Status::Opened { .. })),
                ..pick_list::default(theme, status)
            })
            .into()
    }
    pub fn combo_box<'a, T: Clone + std::fmt::Display + 'static, M: Clone + 'a>(
        self,
        options: &'a combo_box::State<T>,
        hint: &str,
        selected: Option<&T>,
        change: impl Fn(T) -> M + 'static,
    ) -> Element<'a, M> {
        combo_box(options, hint, selected, change)
            .padding([9, 13])
            .input_style(move |_, s| self.input_style(s))
            .into()
    }
    pub fn multi_select<'a, M: Clone + 'a>(
        self,
        options: impl IntoIterator<Item = (&'a str, bool, M)>,
    ) -> Element<'a, M> {
        row(options.into_iter().map(|(label, selected, msg)| {
            self.action(
                if selected {
                    format!("✓  {label}")
                } else {
                    label.to_owned()
                },
                Some(msg),
                if selected {
                    ButtonKind::Primary
                } else {
                    ButtonKind::Soft
                },
            )
            .into()
        }))
        .spacing(6)
        .wrap()
        .into()
    }
    pub fn focus<'a, M: 'a>(
        self,
        active: bool,
        child: impl Into<Element<'a, M>>,
    ) -> Element<'a, M> {
        container(child)
            .padding(3)
            .style(move |_| container::Style {
                border: border::rounded(self.radii()[1]).width(2).color(if active {
                    self.color(Primary)
                } else {
                    Color::TRANSPARENT
                }),
                ..Default::default()
            })
            .into()
    }
}
