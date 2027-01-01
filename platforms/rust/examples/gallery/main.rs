// SPDX-License-Identifier: Apache-2.0
use aether_iced::*;
use iced::{
    Center, Element, Fill, Size, Subscription, Task, clipboard,
    keyboard::{self, Key, key::Named},
    system,
    time::{self, Duration, Instant},
    widget::{combo_box, container, operation, pane_grid, row, text, text_editor},
    window,
};
use std::path::PathBuf;

mod capture;
mod pages;
mod visual;
type View<'a> = Element<'a, Msg>;
const PAGES: [(&str, &str); 12] = [
    ("charts", "图表趋势"),
    ("controls", "基础控件"),
    ("forms", "表单输入"),
    ("pickers", "日期与颜色"),
    ("data", "数据展示"),
    ("content", "内容展示"),
    ("structure", "结构导航"),
    ("layout", "桌面布局"),
    ("overlays", "浮层反馈"),
    ("media", "媒体播放"),
    ("files", "路径与导入"),
    ("appearance", "外观与动效"),
];
const LOCATIONS: [&str; 4] = ["书房", "图书馆", "工作室", "咖啡馆"];
const TITLES: [&str; 3] = ["行星轨迹", "海上日落", "山间薄雾"];
const WEEKS: [&str; 7] = ["周一", "周二", "周三", "周四", "周五", "周六", "周日"];
const RECORDS: [(&str, u32, &str); 10] = [
    ("晨间阅读", 45, "阅读"),
    ("设计评审", 65, "设计"),
    ("整理书摘", 30, "阅读"),
    ("绘制导图", 55, "创作"),
    ("夜间复盘", 25, "记录"),
    ("规划页面", 50, "设计"),
    ("修改文稿", 80, "创作"),
    ("书房整理", 15, "生活"),
    ("资料归档", 35, "记录"),
    ("调研笔记", 70, "设计"),
];
#[derive(Debug, Clone, Copy, PartialEq, Eq)]
enum Overlay {
    None,
    Menu,
    Commands,
    Dialog,
    Confirm,
    Drawer,
    Files,
}
#[derive(Debug, Clone)]
enum Msg {
    Ignore,
    Info(system::Information),
    Tick(Instant),
    Window(window::Event),
    Key(keyboard::Event),
    Go(usize),
    ToggleSide,
    Dark,
    Surface(bool),
    Reduced(bool),
    Opaque(bool),
    Radius(usize),
    Density(usize),
    Palette(usize),
    Finish(usize),
    Overlay(Overlay),
    Notify(String),
    Dismiss(u64),
    Copy(String),
    Command(String),
    Progress(f32),
    Enabled(bool),
    Group(usize),
    Title(String),
    Draft(String),
    Edit(text_editor::Action),
    Rest(String),
    Repeat(bool),
    Day(usize),
    Workdays(bool),
    Location(&'static str),
    Month(Date),
    Date(Date),
    Time(u32),
    Color(String),
    Record,
    Bar(ChartKind),
    Sample(usize),
    Table(bool),
    Sort(usize),
    Page(usize),
    Row(usize),
    Tree(usize),
    Expand(bool),
    Split(pane_grid::ResizeEvent),
    Vertical(bool),
    Reset,
    Status(usize),
    Path(PathEdit),
    AddFile(&'static str),
    Clear,
    Drop(u64),
    Player(MediaAction),
    Track(usize),
    Filter(String),
    Live(bool),
}
#[derive(Debug, Clone, Copy)]
struct Goal {
    enabled: bool,
    progress: f32,
}
struct App {
    ui: Aether,
    side: Slide,
    page: Transition<usize>,
    width: f32,
    overlay: Overlay,
    query: String,
    last: Option<Instant>,
    phase: f32,
    toast: Option<String>,
    toast_id: u64,
    goals: [Goal; 2],
    group: usize,
    title: String,
    draft: String,
    notes: text_editor::Content,
    rest: String,
    repeat: bool,
    days: [bool; 7],
    choices: combo_box::State<&'static str>,
    location: &'static str,
    date: Date,
    month: Date,
    seconds: u32,
    color: ColorInput,
    shortcut: Shortcut,
    chart: ChartKind,
    selected: usize,
    table: bool,
    sort: usize,
    ascending: bool,
    index: usize,
    row: usize,
    tree: usize,
    branches: [bool; 2],
    expanded: bool,
    panes: pane_grid::State<bool>,
    vertical: bool,
    status: usize,
    paths: PathEditor,
    drop: DropSelection,
    hover: bool,
    pending: Vec<PathBuf>,
    batch: u64,
    player: Player,
    track: usize,
    play_time: f32,
    filter: String,
    backend: String,
    frost: Option<Frost>,
}
fn split(vertical: bool) -> pane_grid::State<bool> {
    use pane_grid::{Axis, Configuration::*};
    pane_grid::State::with_configuration(Split {
        axis: if vertical {
            Axis::Horizontal
        } else {
            Axis::Vertical
        },
        ratio: 0.4,
        a: Box::new(Pane(false)),
        b: Box::new(Pane(true)),
    })
}
fn init(width: f32, dark: bool) -> (App, Task<Msg>) {
    let ui = Aether {
        dark,
        containers: true,
        ..Default::default()
    };
    let date = Date::new(2027, 1, 6).unwrap();
    let mut paths = PathEditor::default();
    for name in ["Documents/Reading", "Notes/Focus"] {
        paths.update(PathEdit::Draft(name.into()));
        paths.update(PathEdit::Commit);
    }
    let mut drop = DropSelection::default();
    let _ = drop.accept(vec!["读书笔记.md".into()], true, &["md", "txt"]);
    (
        App {
            ui,
            side: Slide::new(true),
            page: Transition::new(0),
            width,
            overlay: Overlay::None,
            query: String::new(),
            last: None,
            phase: 0.,
            toast: None,
            toast_id: 0,
            goals: [
                Goal {
                    enabled: true,
                    progress: 0.65,
                },
                Goal {
                    enabled: true,
                    progress: 0.83,
                },
            ],
            group: 0,
            title: "晨间阅读".into(),
            draft: "25".into(),
            notes: text_editor::Content::with_text("读完第三章，写下三个要点。"),
            rest: "5".into(),
            repeat: true,
            days: [true, false, true, false, true, false, false],
            choices: combo_box::State::new(LOCATIONS.to_vec()),
            location: LOCATIONS[0],
            date,
            month: date,
            seconds: 32400,
            color: ColorInput::new(ColorValue([37, 113, 159, 255])),
            shortcut: Shortcut {
                value: Some((Key::Character("j".into()), keyboard::Modifiers::COMMAND)),
                recording: false,
            },
            chart: if dark {
                ChartKind::Bar
            } else {
                ChartKind::Area
            },
            selected: 4,
            table: true,
            sort: 1,
            ascending: false,
            index: 0,
            row: 1,
            tree: 1,
            branches: [true, true],
            expanded: true,
            panes: split(false),
            vertical: false,
            status: 0,
            paths,
            drop,
            hover: false,
            pending: vec![],
            batch: 0,
            player: Player {
                duration: 24,
                position: 6,
                captions: true,
                ..Default::default()
            },
            track: 0,
            play_time: 6.,
            filter: String::new(),
            backend: "Iced".into(),
            frost: visual::backdrop(ui),
        },
        system::information().map(Msg::Info),
    )
}

impl App {
    fn workdays(&self) -> Option<bool> {
        let first = self.days[0];
        self.days[..5].iter().all(|d| *d == first).then_some(first)
    }
    fn plan_detail(&self) -> String {
        let frequency = if self.repeat {
            let count = self.days.iter().filter(|d| **d).count();
            if count == 0 {
                return "待选择重复日期".into();
            }
            format!("每周 {count} 次")
        } else {
            "仅本次".to_owned()
        };
        match NumberRange::new(5, 180, 5).unwrap().parse(&self.draft) {
            Some(minutes) => format!("{frequency} · {minutes} 分钟"),
            None => format!("{frequency} · 待填写时长"),
        }
    }
    fn narrow(&self) -> bool {
        self.width < 740.
    }
    fn subscription(&self) -> Subscription<Msg> {
        let mut events = vec![
            window::events().map(|(_, event)| Msg::Window(event)),
            keyboard::listen().map(Msg::Key),
        ];
        if self.moving() {
            events.push(time::every(Duration::from_millis(16)).map(Msg::Tick));
        }
        Subscription::batch(events)
    }
    fn moving(&self) -> bool {
        self.side.running()
            || self.page.running()
            || (self.page.active() == 8 && self.status == 0 && !self.ui.reduced_motion)
            || (self.page.active() == 9 && self.player.state == Playback::Playing)
    }
    fn go(&mut self, id: usize) -> Task<Msg> {
        if id >= PAGES.len() {
            return Task::none();
        }
        self.overlay = Overlay::None;
        self.shortcut.recording = false;
        self.hover = false;
        if id != 9 {
            self.player.state = Playback::Paused;
        }
        self.page.request(id, self.ui.reduced_motion);
        Task::none()
    }
    fn notify(&mut self, message: String) -> Task<Msg> {
        self.toast_id += 1;
        let id = self.toast_id;
        self.toast = Some(message);
        Task::perform(
            async { tokio::time::sleep(Duration::from_secs(3)).await },
            move |_| Msg::Dismiss(id),
        )
    }
    fn keyboard(&mut self, event: keyboard::Event) -> Task<Msg> {
        let keyboard::Event::KeyPressed {
            key,
            modifiers,
            repeat,
            ..
        } = event
        else {
            return Task::none();
        };
        if self.shortcut.recording && !repeat && self.shortcut.press(key.clone(), modifiers) {
            return Task::none();
        }
        if key == Key::Named(Named::Escape) {
            if self.overlay != Overlay::None {
                self.overlay = Overlay::None;
            } else if self.player.fullscreen {
                return self.update(Msg::Player(MediaAction::Fullscreen));
            } else if self.page.active() == 10 {
                self.paths.update(PathEdit::Cancel);
            } else {
                self.toast = None;
            }
            return Task::none();
        }
        if key == Key::Named(Named::Tab) {
            return if modifiers.shift() {
                operation::focus_previous()
            } else {
                operation::focus_next()
            };
        }
        if self.overlay != Overlay::None {
            return Task::none();
        }
        if self.player.fullscreen && modifiers.command() {
            return Task::none();
        }
        if modifiers.command() && key.as_ref() == Key::Character("k") {
            return self.update(Msg::Overlay(Overlay::Commands));
        }
        if modifiers.command() && key.as_ref() == Key::Character("b") {
            return self.update(Msg::ToggleSide);
        }
        if self.page.running() {
            return Task::none();
        }
        match (self.page.active(), key) {
            (0, Key::Named(Named::ArrowLeft)) => self.selected = self.selected.saturating_sub(1),
            (0, Key::Named(Named::ArrowRight)) => self.selected = (self.selected + 1).min(6),
            (7, Key::Named(Named::ContextMenu)) => self.overlay = Overlay::Menu,
            (7, Key::Named(Named::F10)) if modifiers.shift() => self.overlay = Overlay::Menu,
            (9, Key::Named(Named::Space)) if !repeat => {
                return self.update(Msg::Player(MediaAction::Toggle));
            }
            (9, Key::Named(Named::ArrowLeft)) => {
                return self.update(Msg::Player(MediaAction::Seek(
                    self.player.position.saturating_sub(5),
                )));
            }
            (9, Key::Named(Named::ArrowRight)) => {
                return self.update(Msg::Player(MediaAction::Seek(
                    self.player.position.saturating_add(5),
                )));
            }
            _ => {}
        }
        Task::none()
    }
    fn update(&mut self, msg: Msg) -> Task<Msg> {
        match msg {
            Msg::Ignore => {}
            Msg::Info(i) => {
                self.backend = format!("{} · {}", i.graphics_backend, i.graphics_adapter);
                println!("{}", self.backend);
            }
            Msg::Window(e) => match e {
                window::Event::Opened { size, .. } | window::Event::Resized(size) => {
                    self.width = size.width
                }
                window::Event::FileHovered(_) if self.page.active() == 10 => self.hover = true,
                window::Event::FilesHoveredLeft => self.hover = false,
                window::Event::FileDropped(path)
                    if self.page.active() == 10 && self.overlay == Overlay::None =>
                {
                    self.hover = false;
                    self.pending.push(path);
                    self.batch += 1;
                    let id = self.batch;
                    return Task::perform(
                        async { tokio::time::sleep(Duration::from_millis(80)).await },
                        move |_| Msg::Drop(id),
                    );
                }
                _ => {}
            },
            Msg::Key(event) => return self.keyboard(event),
            Msg::Tick(now) => {
                let ms = self.last.map_or(16, |last| {
                    now.saturating_duration_since(last).as_millis().min(250) as u64
                });
                self.last = Some(now);
                self.page.advance(ms, self.ui.reduced_motion);
                self.side.advance(ms, self.ui.reduced_motion);
                self.phase = (self.phase + ms as f32 / 1200.) % 1.;
                if self.player.state == Playback::Playing {
                    self.play_time += ms as f32 / 1000.;
                    if self.play_time >= self.player.duration as f32 {
                        self.play_time = self.player.duration as f32;
                        if !self.player.live {
                            self.player.state = Playback::Paused;
                        }
                    }
                    self.player.position = self.play_time as u32;
                }
            }
            Msg::Go(id) => return self.go(id),
            Msg::ToggleSide => self.side.set(!self.side.open(), self.ui.reduced_motion),
            Msg::Dark => {
                self.ui.dark = !self.ui.dark;
                self.frost = visual::backdrop(self.ui);
            }
            Msg::Surface(v) => {
                self.ui.containers = v;
                self.frost = visual::backdrop(self.ui);
            }
            Msg::Reduced(v) => {
                self.ui.reduced_motion = v;
                self.page.advance(0, v);
                self.side.advance(0, v);
            }
            Msg::Opaque(v) => {
                self.ui.reduced_transparency = v;
                self.frost = visual::backdrop(self.ui);
            }
            Msg::Radius(i) => {
                self.ui.radius = [Radius::Standard, Radius::Subtle, Radius::None][i];
                self.frost = visual::backdrop(self.ui);
            }
            Msg::Density(i) => {
                self.ui.density = [Density::Compact, Density::Comfortable, Density::Spacious][i]
            }
            Msg::Palette(i) => {
                self.ui.palette = [
                    Palette::Standard,
                    Palette::Ice,
                    Palette::Blush,
                    Palette::Twilight,
                    Palette::Midnight,
                ][i];
                self.frost = visual::backdrop(self.ui);
            }
            Msg::Finish(i) => {
                self.ui.surface = [
                    Surface::Solid,
                    Surface::Mica,
                    Surface::Frosted,
                    Surface::Ultra,
                ][i];
                self.frost = visual::backdrop(self.ui);
            }
            Msg::Overlay(v) => {
                self.overlay = v;
                if v == Overlay::Commands {
                    self.query.clear();
                    return operation::focus("aether-command");
                }
            }
            Msg::Notify(msg) => return self.notify(msg),
            Msg::Dismiss(id) => {
                if id == self.toast_id {
                    self.toast = None;
                }
            }
            Msg::Copy(source) => {
                return clipboard::write(source).chain(self.notify("已请求复制代码".into()));
            }
            Msg::Command(v) => self.query = v,
            Msg::Enabled(v) => self.goals[self.group].enabled = v,
            Msg::Progress(v) => self.goals[self.group].progress = v,
            Msg::Group(i) => self.group = i,
            Msg::Title(s) => self.title = s,
            Msg::Draft(s) => self.draft = s,
            Msg::Rest(s) => self.rest = s,
            Msg::Edit(action) => self.notes.perform(action),
            Msg::Repeat(v) => self.repeat = v,
            Msg::Workdays(b) => self.days[..5].fill(b),
            Msg::Day(i) => self.days[i] = !self.days[i],
            Msg::Location(v) => self.location = v,
            Msg::Month(v) => self.month = v,
            Msg::Date(v) => {
                self.date = v;
                self.month = v;
            }
            Msg::Time(v) => self.seconds = v,
            Msg::Color(v) => self.color.edit(v),
            Msg::Record => self.shortcut.recording = !self.shortcut.recording,
            Msg::Bar(v) => self.chart = v,
            Msg::Sample(i) => self.selected = i.min(6),
            Msg::Table(v) => self.table = v,
            Msg::Sort(i) => {
                self.ascending = self.sort != i || !self.ascending;
                self.sort = i;
                self.index = 0;
            }
            Msg::Page(i) => self.index = i,
            Msg::Row(i) => self.row = i,
            Msg::Tree(i) => {
                self.tree = i;
                if i == 0 || i == 3 {
                    self.branches[i / 3] = !self.branches[i / 3];
                }
            }
            Msg::Expand(v) => self.expanded = v,
            Msg::Split(event) => self
                .panes
                .resize(event.split, event.ratio.clamp(0.15, 0.85)),
            Msg::Vertical(v) => {
                self.vertical = v;
                self.panes = split(v);
                self.overlay = Overlay::None;
            }
            Msg::Reset => {
                self.overlay = Overlay::None;
                self.goals[self.group].progress = 0.;
                return self.notify("已重置目标进度".into());
            }
            Msg::Status(v) => self.status = v,
            Msg::Path(edit) => {
                let editing = matches!(edit, PathEdit::Edit(_));
                self.paths.update(edit);
                if editing {
                    return operation::focus("aether-path");
                }
            }
            Msg::Clear => {
                self.batch += 1;
                self.pending.clear();
                self.drop.clear();
            }
            Msg::AddFile(name) => {
                self.batch += 1;
                self.pending.clear();
                self.overlay = Overlay::None;
                let _ = self.drop.accept(vec![name.into()], true, &["md", "txt"]);
            }
            Msg::Drop(id) => {
                if id == self.batch {
                    let _ =
                        self.drop
                            .accept(std::mem::take(&mut self.pending), true, &["md", "txt"]);
                }
            }
            Msg::Player(action) => {
                let previous = self.player.position;
                self.player.apply(action);
                if self.player.position != previous || matches!(action, MediaAction::Seek(_)) {
                    self.play_time = self.player.position as f32;
                }
                if action == MediaAction::Fullscreen {
                    let mode = if self.player.fullscreen {
                        window::Mode::Fullscreen
                    } else {
                        window::Mode::Windowed
                    };
                    return window::oldest().then(move |id| {
                        id.map_or_else(Task::none, |id| window::set_mode(id, mode))
                    });
                }
            }
            Msg::Track(i) => {
                self.track = i;
                self.player.position = 0;
                self.play_time = 0.;
            }
            Msg::Filter(v) => self.filter = v,
            Msg::Live(live) => self.player.live = live,
        }
        if !self.moving() {
            self.last = None;
        }
        Task::none()
    }
}

fn main() -> iced::Result {
    let mut args = std::env::args().skip(1);
    let (mut narrow, mut dark, mut capture) = (false, false, None);
    while let Some(arg) = args.next() {
        match arg.as_str() {
            "--narrow" => narrow = true,
            "--dark" => dark = true,
            "--capture" => capture = Some(PathBuf::from(args.next().expect("output directory"))),
            _ => panic!("usage: gallery [--dark] [--narrow] [--capture DIR]"),
        }
    }
    let width = if narrow { 392. } else { 1000. };
    if let Some(dir) = capture {
        capture::generate(&dir, width, dark).expect("render Studio screenshots");
        return Ok(());
    }
    iced::application(move || init(width, dark), App::update, App::view)
        .title("Aether UI · Rust / Iced")
        .theme(|app: &App| app.ui.theme())
        .subscription(App::subscription)
        .antialiasing(true)
        .window(window::Settings {
            size: Size::new(width, 680.),
            min_size: Some(Size::new(320., 400.)),
            ..Default::default()
        })
        .run()
}

#[cfg(test)]
mod tests;
