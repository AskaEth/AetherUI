// SPDX-License-Identifier: Apache-2.0
use super::*;
use iced::{Event, Point, mouse};
use iced_runtime::{
    UserInterface,
    core::{clipboard::Null, input_method, renderer, widget::operation::focusable},
    user_interface::Cache,
};

#[test]
fn navigation_retains_draft_appearance_and_collapsed_state() {
    let (mut app, _) = init(1000., false);
    for action in [
        Msg::Title("清晨".into()),
        Msg::Surface(false),
        Msg::Radius(2),
        Msg::ToggleSide,
        Msg::Go(4),
        Msg::Go(7),
        Msg::Reduced(true),
        Msg::Go(2),
    ] {
        let _ = app.update(action);
    }
    assert_eq!(app.page.active(), 2);
    assert_eq!(app.title, "清晨");
    assert_eq!(app.ui.radius, Radius::None);
    assert!(!app.ui.containers);
    assert!(!app.side.open());
    assert!(!app.moving());
}
#[test]
fn asynchronous_callbacks_cannot_clear_newer_toasts_or_selections() {
    let (mut app, _) = init(392., true);
    let _ = app.notify("第一条".into());
    let old = app.toast_id;
    let _ = app.notify("第二条".into());
    let _ = app.update(Msg::Dismiss(old));
    assert_eq!(app.toast.as_deref(), Some("第二条"));
    let _ = app.update(Msg::Reduced(true));
    let _ = app.go(10);
    for name in ["a.md", "b.txt"] {
        let _ = app.update(Msg::Window(window::Event::FileDropped(name.into())));
    }
    let _ = app.update(Msg::Drop(1));
    assert_eq!(app.drop.files().len(), 1);
    let _ = app.update(Msg::Drop(2));
    assert_eq!(app.drop.files().len(), 2);
    let _ = app.update(Msg::Clear);
    let _ = app.update(Msg::Drop(2));
    assert!(app.drop.files().is_empty());
}
#[test]
fn leaving_media_pauses_playback_and_preserves_time() {
    let (mut app, _) = init(1000., false);
    let _ = app.update(Msg::Reduced(true));
    let _ = app.go(9);
    let _ = app.update(Msg::Player(MediaAction::Seek(12)));
    let _ = app.update(Msg::Player(MediaAction::Toggle));
    assert!(app.moving());
    let _ = app.go(1);
    assert!(!app.moving());
    assert_eq!(app.player.position, 12);
}
#[test]
fn working_day_toggle_does_not_change_weekend() {
    let (mut app, _) = init(320., true);
    let _ = app.update(Msg::Day(6));
    let _ = app.update(Msg::Workdays(true));
    assert_eq!(app.days, [true, true, true, true, true, false, true]);
    let _ = app.update(Msg::Workdays(false));
    assert_eq!(app.days, [false, false, false, false, false, false, true]);
}
#[test]
fn chinese_preedit_is_not_committed_until_the_input_method_commits() {
    let mut renderer = capture::renderer();
    let input = Aether::default()
        .text_field("输入", "", Msg::Title)
        .id("title");
    let mut tree = UserInterface::build(input, Size::new(320., 90.), Cache::new(), &mut renderer);
    tree.operate(&renderer, &mut focusable::focus("title".into()));
    let mut messages = Vec::new();
    let cursor = mouse::Cursor::Unavailable;
    let _ = tree.update(
        &[
            Event::InputMethod(input_method::Event::Opened),
            Event::InputMethod(input_method::Event::Preedit("chen".into(), Some(4..4))),
        ],
        cursor,
        &mut renderer,
        &mut Null,
        &mut messages,
    );
    assert!(messages.is_empty());
    let _ = tree.update(
        &[
            Event::InputMethod(input_method::Event::Preedit(String::new(), None)),
            Event::InputMethod(input_method::Event::Commit("晨间阅读".into())),
        ],
        cursor,
        &mut renderer,
        &mut Null,
        &mut messages,
    );
    assert!(matches!(messages.as_slice(),[Msg::Title(value)] if value=="晨间阅读"));
}
#[test]
fn actual_button_clicks_respect_disabled_and_modal_boundaries() {
    let mut renderer = capture::renderer();
    let ui = Aether::default();
    for mode in 0..3 {
        let base = container(ui.button("操作", (mode != 1).then_some(Msg::Reset)))
            .width(Fill)
            .height(Fill)
            .into();
        let tree = if mode == 2 {
            ui.dialog(base, "标题", text("内容").into(), Msg::Dismiss(4))
        } else {
            base
        };
        let mut tree =
            UserInterface::build(tree, Size::new(700., 450.), Cache::new(), &mut renderer);
        let mut out = vec![];
        let _ = tree.update(
            &[
                Event::Mouse(mouse::Event::ButtonPressed(mouse::Button::Left)),
                Event::Mouse(mouse::Event::ButtonReleased(mouse::Button::Left)),
            ],
            mouse::Cursor::Available(Point::new(12., 12.)),
            &mut renderer,
            &mut Null,
            &mut out,
        );
        match mode {
            0 => assert!(matches!(out.as_slice(), [Msg::Reset])),
            1 => assert!(out.is_empty()),
            _ => assert!(matches!(out.as_slice(), [Msg::Dismiss(4)])),
        }
    }
}
#[test]
fn build_every_category_with_compact_and_expanded_sidebars_and_reduced_motion() {
    let mut renderer = capture::renderer();
    let (mut app, _) = init(320., true);
    for width in [320., 392., 740., 1000.] {
        app.width = width;
        app.ui.dark = width < 740.;
        app.ui.reduced_motion = width < 392.;
        app.ui.density = Density::Spacious;
        app.side = Slide::new(width > 740.);
        let mut cache = Cache::new();
        for i in 0..PAGES.len() {
            app.page = Transition::new(i);
            let mut tree =
                UserInterface::build(app.view(), Size::new(width, 520.), cache, &mut renderer);
            let _ = tree.update(
                &[Event::Window(
                    window::Event::RedrawRequested(Instant::now()),
                )],
                mouse::Cursor::Unavailable,
                &mut renderer,
                &mut Null,
                &mut Vec::new(),
            );
            tree.draw(
                &mut renderer,
                &app.ui.theme(),
                &renderer::Style::default(),
                mouse::Cursor::Unavailable,
            );
            cache = tree.into_cache();
        }
    }
}

#[test]
fn plan_summary_follows_form_edits_without_stale_defaults() {
    let (mut app, _) = init(1000., false);
    assert_eq!(app.plan_detail(), "每周 3 次 · 25 分钟");
    let _ = app.update(Msg::Day(1));
    let _ = app.update(Msg::Draft("55".into()));
    assert_eq!(app.plan_detail(), "每周 4 次 · 55 分钟");
    let _ = app.update(Msg::Repeat(false));
    assert_eq!(app.plan_detail(), "仅本次 · 55 分钟");
    let _ = app.update(Msg::Draft(String::new()));
    assert_eq!(app.plan_detail(), "仅本次 · 待填写时长");
}

#[test]
fn mixed_check_box_selects_all_then_clears_the_group() {
    let mut renderer = capture::renderer();
    let (mut app, _) = init(392., true);
    for (initial, expected) in [(None, true), (Some(true), false), (Some(false), true)] {
        assert_eq!(app.workdays(), initial);
        let input = app.ui.check_box("工作日", app.workdays(), Msg::Workdays);
        let mut tree =
            UserInterface::build(input, Size::new(300., 80.), Cache::new(), &mut renderer);
        let mut out = Vec::new();
        let _ = tree.update(
            &[
                Event::Mouse(mouse::Event::ButtonPressed(mouse::Button::Left)),
                Event::Mouse(mouse::Event::ButtonReleased(mouse::Button::Left)),
            ],
            mouse::Cursor::Available(Point::new(9., 10.)),
            &mut renderer,
            &mut Null,
            &mut out,
        );
        assert_eq!(out.len(), 1);
        let _ = app.update(out.remove(0));
        assert_eq!(app.workdays(), Some(expected));
    }
}

#[test]
fn volume_changes_keep_fractional_time_and_playback_ends_at_duration() {
    let (mut app, _) = init(1000., false);
    let _ = app.update(Msg::Reduced(true));
    let _ = app.go(9);
    let _ = app.update(Msg::Player(MediaAction::Toggle));
    let _ = app.update(Msg::Tick(Instant::now()));
    let before = app.play_time;
    assert!(before.fract() > 0.);
    let _ = app.update(Msg::Player(MediaAction::Volume(20)));
    assert_eq!(app.play_time, before);
    app.play_time = app.player.duration as f32 - 0.01;
    let _ = app.update(Msg::Tick(Instant::now() + Duration::from_millis(80)));
    assert_eq!(app.player.position, app.player.duration);
    assert_eq!(app.player.state, Playback::Paused);
    let _ = app.update(Msg::Player(MediaAction::Toggle));
    assert_eq!(app.play_time, 0.);
}

#[test]
fn daily_and_weekly_targets_are_independent() {
    let (mut app, _) = init(392., true);
    let _ = app.update(Msg::Progress(0.45));
    let _ = app.update(Msg::Enabled(false));
    let _ = app.update(Msg::Group(1));
    assert!(app.goals[app.group].enabled);
    let _ = app.update(Msg::Reset);
    assert_eq!(app.goals[1].progress, 0.);
    let _ = app.update(Msg::Group(0));
    assert_eq!(app.goals[app.group].progress, 0.45);
    assert!(!app.goals[app.group].enabled);
}
