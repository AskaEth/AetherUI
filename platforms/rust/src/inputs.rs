// SPDX-License-Identifier: Apache-2.0
use crate::{Aether, ButtonKind, Role, Tone};
use iced::{
    Center, Color, Element, Fill, border,
    keyboard::{Key, Modifiers, key::Named},
    widget::{column, container, row, slider, space, text},
};
use std::{fmt, path::PathBuf};

#[derive(Clone, Copy, Debug, PartialEq, Eq, PartialOrd, Ord)]
pub struct Date {
    year: u16,
    month: u8,
    day: u8,
}
impl Date {
    pub fn new(year: u16, month: u8, day: u8) -> Option<Self> {
        if !(1..=9999).contains(&year) || !(1..=12).contains(&month) || day == 0 {
            return None;
        }
        let date = Self { year, month, day };
        (day <= date.days()).then_some(date)
    }
    pub fn ymd(self) -> (u16, u8, u8) {
        (self.year, self.month, self.day)
    }
    pub fn days(self) -> u8 {
        let y = self.year;
        match self.month {
            2 if y.is_multiple_of(400) || (y.is_multiple_of(4) && !y.is_multiple_of(100)) => 29,
            2 => 28,
            4 | 6 | 9 | 11 => 30,
            _ => 31,
        }
    }
    pub fn shift_month(self, months: i32) -> Option<Self> {
        let n = (i32::from(self.year) * 12 + i32::from(self.month) - 1).checked_add(months)?;
        let mut result = Self::new((n / 12).try_into().ok()?, (n % 12 + 1) as u8, 1)?;
        result.day = self.day.min(result.days());
        Some(result)
    }
    /// Monday is zero.
    pub fn weekday(self) -> u8 {
        let y = i32::from(self.year) - i32::from(self.month < 3);
        let offsets = [0, 3, 2, 5, 0, 3, 5, 1, 4, 6, 2, 4];
        ((y + y / 4 - y / 100
            + y / 400
            + offsets[self.month as usize - 1]
            + i32::from(self.day)
            + 6)
            % 7) as u8
    }
}
impl fmt::Display for Date {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "{:04}-{:02}-{:02}", self.year, self.month, self.day)
    }
}

#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub struct TimeRange {
    start: u32,
    end: u32,
    step: u32,
}
impl TimeRange {
    pub fn new(start: u32, end: u32, step: u32) -> Option<Self> {
        if start > end || end >= 86400 || step == 0 {
            return None;
        }
        Some(Self {
            start,
            end: start + (end - start) / step * step,
            step,
        })
    }
    pub fn accepts(self, t: u32) -> bool {
        (self.start..=self.end).contains(&t) && (t - self.start).is_multiple_of(self.step)
    }
    pub fn change(self, t: u32, forward: bool) -> Option<u32> {
        let next = if forward {
            t.checked_add(self.step)?
        } else {
            t.checked_sub(self.step)?
        };
        self.accepts(next).then_some(next)
    }
    pub fn parse(self, value: &str) -> Option<u32> {
        let mut parts = value.trim().split(':');
        let pair = |v: &str| {
            if v.len() == 2 && v.bytes().all(|b| b.is_ascii_digit()) {
                v.parse::<u32>().ok()
            } else {
                None
            }
        };
        let h = pair(parts.next()?)?;
        let m = pair(parts.next()?)?;
        let s = if let Some(v) = parts.next() {
            pair(v)?
        } else {
            0
        };
        if parts.next().is_some() || h >= 24 || m >= 60 || s >= 60 {
            return None;
        }
        let t = h * 3600 + m * 60 + s;
        self.accepts(t).then_some(t)
    }
    pub fn format(self, t: u32) -> String {
        let mut result = format!("{:02}:{:02}", t / 3600, t / 60 % 60);
        if !self.step.is_multiple_of(60) || !t.is_multiple_of(60) {
            result.push_str(&format!(":{:02}", t % 60));
        }
        result
    }
}

/// Hex input follows #RRGGBB / #AARRGGBB. Internal channel order is RGBA.
#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub struct ColorValue(pub [u8; 4]);
impl ColorValue {
    pub fn parse(hex: &str) -> Option<Self> {
        let value = hex.trim();
        let value = value.strip_prefix('#').unwrap_or(value);
        if !matches!(value.len(), 6 | 8) || !value.bytes().all(|c| c.is_ascii_hexdigit()) {
            return None;
        }
        let [a, r, g, b] = u32::from_str_radix(value, 16).ok()?.to_be_bytes();
        Some(Self([r, g, b, if value.len() == 6 { 255 } else { a }]))
    }
    pub fn color(self) -> Color {
        let [r, g, b, a] = self.0;
        Color::from_rgba8(r, g, b, a as f32 / 255.)
    }
}
impl fmt::Display for ColorValue {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        let [r, g, b, a] = self.0;
        write!(f, "#{a:02X}{r:02X}{g:02X}{b:02X}")
    }
}

/// Keeps the last valid color while a hexadecimal value is being edited.
#[derive(Clone, Debug, PartialEq, Eq)]
pub struct ColorInput {
    draft: String,
    value: ColorValue,
}
impl ColorInput {
    pub fn new(value: ColorValue) -> Self {
        Self {
            draft: value.to_string(),
            value,
        }
    }
    pub fn edit(&mut self, draft: String) {
        if let Some(value) = ColorValue::parse(&draft) {
            self.value = value;
        }
        self.draft = draft;
    }
    pub fn value(&self) -> ColorValue {
        self.value
    }
    pub fn draft(&self) -> &str {
        &self.draft
    }
    pub fn valid(&self) -> bool {
        ColorValue::parse(&self.draft).is_some()
    }
}

#[derive(Clone, Debug, Default)]
pub struct Shortcut {
    pub value: Option<(Key, Modifiers)>,
    pub recording: bool,
}
impl Shortcut {
    /// Returns true when recording handled the key. Tab cancels and passes through.
    pub fn press(&mut self, key: Key, modifiers: Modifiers) -> bool {
        if !self.recording {
            return false;
        }
        match key {
            Key::Named(
                Named::Control
                | Named::Shift
                | Named::Alt
                | Named::AltGraph
                | Named::Super
                | Named::Meta,
            )
            | Key::Unidentified => return true,
            Key::Named(Named::Escape) => {}
            Key::Named(Named::Tab) => {
                self.recording = false;
                return false;
            }
            Key::Named(Named::Delete | Named::Backspace) => self.value = None,
            _ => self.value = Some((key, modifiers)),
        }
        self.recording = false;
        true
    }
    pub fn label(&self) -> String {
        if self.recording {
            return "请按下组合键…".into();
        }
        let Some((key, m)) = &self.value else {
            return "未设置".into();
        };
        let mut parts = vec![];
        for (set, label) in [
            (m.control(), "Ctrl"),
            (m.alt(), "Alt"),
            (m.shift(), "Shift"),
            (m.logo(), "Meta"),
        ] {
            if set {
                parts.push(label.to_owned());
            }
        }
        parts.push(match key {
            Key::Character(c) => c.to_uppercase(),
            Key::Named(k) => format!("{k:?}"),
            _ => "?".into(),
        });
        parts.join(" + ")
    }
}

#[derive(Clone, Debug)]
pub enum PathEdit {
    Draft(String),
    Edit(usize),
    Remove(usize),
    Commit,
    Cancel,
}
#[derive(Debug, Default)]
pub struct PathEditor {
    items: Vec<String>,
    draft: String,
    editing: Option<usize>,
    previous: String,
    error: Option<&'static str>,
}
impl PathEditor {
    pub fn items(&self) -> &[String] {
        &self.items
    }
    pub fn draft(&self) -> &str {
        &self.draft
    }
    pub fn error(&self) -> Option<&'static str> {
        self.error
    }
    pub fn editing(&self) -> Option<usize> {
        self.editing
    }
    fn cancel(&mut self) {
        self.editing = None;
        self.draft = std::mem::take(&mut self.previous);
    }
    /// Returns true only for a committed change to the list.
    pub fn update(&mut self, event: PathEdit) -> bool {
        self.error = None;
        match event {
            PathEdit::Draft(s) => self.draft = s,
            PathEdit::Edit(i) if self.editing.is_none() && i < self.items.len() => {
                self.previous = std::mem::replace(&mut self.draft, self.items[i].clone());
                self.editing = Some(i);
            }
            PathEdit::Remove(i) if self.editing.is_none() && i < self.items.len() => {
                self.items.remove(i);
                return true;
            }
            PathEdit::Cancel => self.cancel(),
            PathEdit::Commit => {
                let name = self.draft.trim();
                if name.is_empty() {
                    self.error = Some("路径不能为空");
                } else if self
                    .items
                    .iter()
                    .enumerate()
                    .any(|(i, item)| Some(i) != self.editing && item == name)
                {
                    self.error = Some("路径已存在");
                } else {
                    let changed = if let Some(i) = self.editing {
                        let different = self.items[i] != name;
                        self.items[i] = name.into();
                        different
                    } else {
                        self.items.push(name.into());
                        true
                    };
                    self.cancel();
                    return changed;
                }
            }
            _ => {}
        }
        false
    }
}
#[derive(Debug, Clone, Copy, Eq, PartialEq)]
pub enum DropError {
    Multiple,
    Unsupported,
}
#[derive(Debug, Default)]
pub struct DropSelection {
    files: Vec<PathBuf>,
    error: Option<DropError>,
}
impl DropSelection {
    pub fn files(&self) -> &[PathBuf] {
        &self.files
    }
    pub fn error(&self) -> Option<DropError> {
        self.error
    }
    pub fn clear(&mut self) {
        *self = Self::default();
    }
    /// Validates names only. An empty picker response means cancellation.
    pub fn accept(
        &mut self,
        files: Vec<PathBuf>,
        multiple: bool,
        extensions: &[&str],
    ) -> Result<(), DropError> {
        if files.is_empty() {
            return Ok(());
        }
        self.error = if !multiple && files.len() > 1 {
            Some(DropError::Multiple)
        } else if files.iter().any(|path| {
            let Some(name) = path.file_name() else {
                return true;
            };
            let name = name.to_string_lossy().to_ascii_lowercase();
            name.trim().is_empty()
                || (!extensions.is_empty()
                    && !extensions.iter().any(|ext| {
                        let ext = ext.trim_start_matches('.').to_ascii_lowercase();
                        !ext.is_empty()
                            && name.len() > ext.len() + 1
                            && name.ends_with(&format!(".{ext}"))
                    }))
        }) {
            Some(DropError::Unsupported)
        } else {
            None
        };
        if let Some(error) = self.error {
            return Err(error);
        }
        self.files = files;
        Ok(())
    }
}
impl Aether {
    /// month controls what is visible independently of the confirmed selection.
    pub fn date_picker<'a, M: Clone + 'a>(
        self,
        month: Date,
        selected: Date,
        range: std::ops::RangeInclusive<Date>,
        browse: impl Fn(Date) -> M,
        choose: impl Fn(Date) -> M,
    ) -> Element<'a, M> {
        let mut first = month;
        first.day = 1;
        let offset = first.weekday();
        let prev = first
            .shift_month(-1)
            .filter(|_| first > *range.start())
            .map(&browse);
        let next = first
            .shift_month(1)
            .filter(|d| d <= range.end())
            .map(browse);
        let mut grid = column![
            row![
                self.soft("‹", prev),
                text(format!("{} 年 {} 月", month.year, month.month))
                    .center()
                    .width(Fill),
                self.soft("›", next)
            ]
            .align_y(Center),
            row(["一", "二", "三", "四", "五", "六", "日"]
                .into_iter()
                .map(|s| text(s)
                    .color(self.color(Role::Muted))
                    .size(13)
                    .width(Fill)
                    .center()
                    .into()))
            .spacing(3)
        ]
        .spacing(6);
        for week in 0..(month.days() + offset).div_ceil(7) {
            grid = grid.push(
                row((0..7).map(|i| {
                    let Some(day) = Date::new(
                        month.year,
                        month.month,
                        (week * 7 + i + 1).saturating_sub(offset),
                    ) else {
                        return space().width(Fill).into();
                    };
                    self.action(
                        day.day.to_string(),
                        range.contains(&day).then(|| choose(day)),
                        if day == selected {
                            ButtonKind::Primary
                        } else {
                            ButtonKind::Quiet
                        },
                    )
                    .padding([7, 0])
                    .width(Fill)
                    .into()
                }))
                .spacing(3),
            );
        }
        grid.into()
    }
    pub fn time_picker<'a, M: Clone + 'a>(
        self,
        range: TimeRange,
        t: u32,
        change: impl Fn(u32) -> M,
    ) -> Element<'a, M> {
        row![
            self.soft("−", range.change(t, false).map(&change)),
            text(range.format(t)).size(22).center().width(Fill),
            self.soft("+", range.change(t, true).map(change))
        ]
        .align_y(Center)
        .spacing(8)
        .into()
    }
    pub fn color_picker<'a, M: Clone + 'a>(
        self,
        input: &ColorInput,
        change: impl Fn(String) -> M + Copy + 'a,
    ) -> Element<'a, M> {
        let color = input.value();
        let sample = container(space()).width(45).height(32).style(move |_| {
            container::background(color.color()).border(
                border::rounded(self.radii()[2])
                    .width(1)
                    .color(self.color(Role::Border)),
            )
        });
        let mut body = column![
            row![sample, self.text_field("#AARRGGBB", input.draft(), change)]
                .spacing(12)
                .align_y(Center)
        ]
        .spacing(14);
        if !input.valid() {
            body = body.push(
                text("请输入 #RRGGBB 或 #AARRGGBB")
                    .color(self.color(Role::Danger))
                    .size(13),
            );
        }
        for (i, name) in ["红", "绿", "蓝", "透明度"].into_iter().enumerate() {
            let value = color.0[i];
            body = body.push(
                row![
                    text(name).size(14).width(50),
                    slider(0..=255, value, move |v| {
                        let mut c = color;
                        c.0[i] = v;
                        change(c.to_string())
                    }),
                    text(value).width(32)
                ]
                .spacing(12)
                .align_y(Center),
            );
        }
        body.into()
    }
    pub fn key_sequence_edit<'a, M: Clone + 'a>(
        self,
        state: &Shortcut,
        record: M,
    ) -> Element<'a, M> {
        self.action(
            state.label(),
            Some(record),
            if state.recording {
                ButtonKind::Primary
            } else {
                ButtonKind::Soft
            },
        )
        .width(Fill)
        .into()
    }
    pub fn path_list_editor<'a, M: Clone + 'a>(
        self,
        state: &'a PathEditor,
        edit: impl Fn(PathEdit) -> M + Copy + 'a,
    ) -> Element<'a, M> {
        let idle = state.editing.is_none();
        let mut buttons = row![self.button(
            if idle { "添加" } else { "保存" },
            Some(edit(PathEdit::Commit))
        )]
        .spacing(6);
        if !idle {
            buttons = buttons.push(self.soft("取消", Some(edit(PathEdit::Cancel))));
        }
        let mut fields = column![
            self.text_field("输入路径", &state.draft, move |s| edit(
                PathEdit::Draft(s)
            ))
            .id("aether-path")
            .on_submit(edit(PathEdit::Commit)),
            buttons
        ]
        .spacing(9);
        if let Some(reason) = state.error {
            fields = fields.push(self.notice(reason, Tone::Danger, None));
        }
        if state.items.is_empty() {
            fields = fields.push(text("暂无路径").color(self.color(Role::Muted)));
        }
        for (i, name) in state.items.iter().enumerate() {
            fields = fields.push(
                row![
                    text(name).width(Fill).size(14),
                    self.soft("编辑", idle.then(|| edit(PathEdit::Edit(i))))
                        .padding([7, 12]),
                    self.soft("×", idle.then(|| edit(PathEdit::Remove(i))))
                        .padding([7, 12])
                ]
                .spacing(6)
                .align_y(Center),
            );
        }
        fields.into()
    }
    pub fn drop_zone<'a, M: Clone + 'a>(
        self,
        state: &DropSelection,
        hover: bool,
        hint: &str,
        choose: Option<M>,
        clear: M,
    ) -> Element<'a, M> {
        let mut body = column![
            text(if hover {
                "松开以导入文件"
            } else {
                "拖入文件"
            })
            .size(19),
            text(hint.to_owned())
                .size(14)
                .color(self.color(Role::Muted))
        ]
        .spacing(12)
        .align_x(Center);
        for file in &state.files {
            body = body.push(text(
                file.file_name()
                    .unwrap_or_default()
                    .to_string_lossy()
                    .into_owned(),
            ));
        }
        if let Some(reason) = state.error {
            body = body.push(self.notice(
                match reason {
                    DropError::Multiple => "请选择单个文件",
                    DropError::Unsupported => "不支持的文件名或扩展名",
                },
                Tone::Danger,
                None,
            ));
        }
        let mut actions = row![].spacing(8);
        if let Some(msg) = choose {
            actions = actions.push(self.button("选择文件", Some(msg)));
        }
        if !state.files.is_empty() || state.error.is_some() {
            actions = actions.push(self.soft("清除", Some(clear)));
        }
        container(body.push(actions.wrap()))
            .padding(22)
            .center_x(Fill)
            .style(move |_| {
                container::background(self.color(Role::Soft)).border(
                    border::rounded(self.radii()[1])
                        .width(2)
                        .color(self.color(if hover { Role::Primary } else { Role::Border })),
                )
            })
            .into()
    }
}
