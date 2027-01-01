// SPDX-License-Identifier: Apache-2.0
use aether_iced::*;
use iced::keyboard::{Key, Modifiers, key::Named};
use std::path::PathBuf;

#[test]
fn all_palettes_resolve_both_tones_and_26_roles() {
    let mut colors = std::collections::HashSet::new();
    for palette in [
        Palette::Standard,
        Palette::Ice,
        Palette::Blush,
        Palette::Twilight,
        Palette::Midnight,
    ] {
        for dark in [false, true] {
            let ui = Aether {
                palette,
                dark,
                ..Default::default()
            };
            for (i, rgb) in tokens::COLORS[palette as usize * 2 + dark as usize]
                .iter()
                .enumerate()
            {
                assert!(*rgb <= 0xffffff, "{i}");
            }
            assert_ne!(ui.color(Role::Text), ui.color(Role::Bg));
            assert_eq!(ui.theme().palette().primary, ui.color(Role::Primary));
            colors.insert(ui.rgb(Role::Primary));
        }
    }
    assert!(colors.len() >= 5);
    assert_eq!(tokens::COLORS.len() * tokens::COLORS[0].len(), 260);
}
#[test]
fn tokens_follow_density_radius_and_transparency() {
    let mut u = Aether::default();
    assert_eq!(
        (u.radii(), u.height(), u.padding()),
        ([24., 12., 8.], 40., 24.)
    );
    u.radius = Radius::None;
    u.density = Density::Spacious;
    u.surface = Surface::Ultra;
    assert_eq!(u.radii(), [0.; 3]);
    assert_eq!(u.height(), 44.);
    assert_eq!(u.blur(), 28);
    u.reduced_transparency = true;
    assert_eq!(u.blur(), 0);
    assert_eq!(u.fill(), u.color(Role::Surface));
}
#[test]
fn backdrop_requires_valid_dimensions_and_opt_in() {
    let mut u = Aether::default();
    assert!(Frost::prepare(u, 1, 1, vec![0; 4]).is_none());
    u.containers = true;
    assert!(Frost::prepare(u, 1, 1, vec![0; 4]).is_some());
    for (w, h) in [(0, 1), (2, 4), (u32::MAX, u32::MAX)] {
        assert!(Frost::prepare(u, w, h, vec![0; 4]).is_none());
    }
    u.reduced_transparency = true;
    assert!(Frost::prepare(u, 1, 1, vec![0; 4]).is_none());
}
#[test]
fn switch_uses_last_destination_and_exact_boundaries() {
    let mut t = Transition::new(1);
    t.request(2, false);
    t.advance(90, false);
    t.request(3, false);
    assert_eq!(t.active(), 1);
    t.advance(50, false);
    assert_eq!((t.active(), t.phase(), t.opacity()), (3, Phase::Enter, 0.));
    t.advance(220, false);
    assert!(!t.running());
    assert_eq!(t.opacity(), 1.);
}
#[test]
fn rapid_reversal_and_reduced_motion() {
    let mut t = Transition::new('a');
    t.request('b', false);
    t.advance(75, false);
    t.request('a', false);
    assert!(!t.running());
    t.request('b', false);
    t.advance(166, false);
    let p = t.opacity();
    t.request('c', false);
    assert!((p - t.opacity()).abs() < 0.02);
    t.advance(0, true);
    assert_eq!(t.active(), 'c');
    assert_eq!(t.phase(), Phase::Idle);
    t.request('d', false);
    t.advance(u64::MAX, false);
    assert_eq!(t.active(), 'd');
    assert!(!t.running());
}
#[test]
fn slide_reverses_without_snapping() {
    let mut s = Slide::new(true);
    s.set(false, false);
    s.advance(110, false);
    assert_eq!(s.width(40., 180.), 110.);
    s.set(true, false);
    assert_eq!(s.width(40., 180.), 110.);
    s.advance(55, false);
    assert!(s.progress() > 0.5);
    s.set(false, true);
    assert_eq!(s.width(40., 180.), 40.);
    assert!(!s.running());
}
#[test]
fn numeric_bounds_survive_overflow() {
    let r = NumberRange::new(i32::MIN, i32::MAX, 4).unwrap();
    assert_eq!(r.change(i32::MAX - 1, true), i32::MAX);
    assert_eq!(r.change(i32::MIN, false), i32::MIN);
    assert_eq!(r.parse("  -23  "), Some(-23));
    assert_eq!(r.parse("2.1"), None);
    assert_eq!(NumberRange::new(1, 0, 2), None);
    assert_eq!(NumberRange::new(0, 1, 0), None);
}
#[test]
fn empty_and_oversized_pages() {
    let p = Page::new(0, 0, usize::MAX);
    assert_eq!((p.range(), p.previous(), p.next()), (0..0, None, None));
    let p = Page::new(13, 5, 10);
    assert_eq!((p.range(), p.previous(), p.next()), (10..13, Some(1), None));
    assert_eq!(Page::new(usize::MAX, 2, usize::MAX).range().end, usize::MAX);
}
#[test]
fn calendar_leap_days_and_monday_offsets() {
    assert!(Date::new(1900, 2, 29).is_none());
    assert!(Date::new(2000, 2, 29).is_some());
    assert_eq!(Date::new(2027, 1, 1).unwrap().weekday(), 4);
    assert_eq!(Date::new(1, 1, 1).unwrap().weekday(), 0);
    assert!(Date::new(0, 1, 1).is_none());
    assert!(Date::new(2026, 0, 1).is_none());
}
#[test]
fn calendar_crosses_years_and_clamps_months() {
    let d = Date::new(2023, 12, 31).unwrap();
    assert_eq!(d.shift_month(2).unwrap().to_string(), "2024-02-29");
    assert_eq!(d.shift_month(-11).unwrap().ymd(), (2023, 1, 31));
    assert!(d.shift_month(i32::MAX).is_none());
    assert!(d.shift_month(i32::MIN).is_none());
    assert!(Date::new(1, 1, 1).unwrap().shift_month(-1).is_none());
    assert!(Date::new(9999, 12, 1).unwrap().shift_month(1).is_none());
}
#[test]
fn time_steps_anchor_to_minimum() {
    let t = TimeRange::new(5, 66, 15).unwrap();
    assert_eq!(t.parse("00:00:20"), Some(20));
    assert_eq!(t.format(65), "00:01:05");
    assert_eq!(t.change(65, true), None);
    assert_eq!(t.change(5, false), None);
    for value in [
        "00:00:15",
        "0:00:05",
        "24:00",
        "01:60",
        "00:01:05:06",
        "00:00:65",
    ] {
        assert_eq!(t.parse(value), None);
    }
    assert_eq!(TimeRange::new(0, 86400, 60), None);
    assert!(TimeRange::new(0, 300, 0).is_none());
}
#[test]
fn hex_alpha_is_first_and_roundtrips() {
    let initial = ColorValue([25, 50, 75, 128]);
    let mut input = ColorInput::new(initial);
    input.edit("#11".into());
    assert!(!input.valid());
    assert_eq!(input.value(), initial);
    assert_eq!(input.draft(), "#11");
    input.edit("#112233".into());
    assert!(input.valid());
    assert_eq!(input.value(), ColorValue([17, 34, 51, 255]));
    for v in ["#24679b", "24679B", "#0024679B", "aa000011"] {
        let c = ColorValue::parse(v).unwrap();
        assert_eq!(ColorValue::parse(&c.to_string()), Some(c));
    }
    assert_eq!(
        ColorValue::parse("#4024679B").unwrap().0,
        [36, 103, 155, 64]
    );
    for s in ["+0011223", "#XYZ123", "##ffffff", "0xfff111", ""] {
        assert_eq!(ColorValue::parse(s), None);
    }
}
#[test]
fn record_shortcut_preserves_previous_or_clears() {
    let mut s = Shortcut {
        recording: true,
        ..Default::default()
    };
    assert!(s.press(Key::Named(Named::Shift), Modifiers::SHIFT));
    assert!(s.recording);
    s.press(
        Key::Character("k".into()),
        Modifiers::CTRL | Modifiers::SHIFT,
    );
    assert_eq!(s.label(), "Ctrl + Shift + K");
    s.recording = true;
    s.press(Key::Named(Named::Escape), Modifiers::NONE);
    assert_eq!(s.label(), "Ctrl + Shift + K");
    s.recording = true;
    assert!(!s.press(Key::Named(Named::Tab), Modifiers::NONE));
    assert!(!s.recording);
    s.recording = true;
    s.press(Key::Named(Named::Backspace), Modifiers::NONE);
    assert!(s.value.is_none());
}
#[test]
fn path_editor_prevents_duplicate_and_restores_draft() {
    use PathEdit::*;
    let mut p = PathEditor::default();
    for v in ["   ", "  书房  ", "书房", "notes"] {
        p.update(Draft(v.into()));
        p.update(Commit);
    }
    assert_eq!(p.items(), ["书房", "notes"]);
    p.update(Draft("draft".into()));
    p.update(Edit(1));
    p.update(Draft("书房".into()));
    assert!(!p.update(Commit));
    assert!(p.error().is_some());
    assert!(!p.update(Remove(0)));
    p.update(Cancel);
    assert_eq!(p.draft(), "draft");
    p.update(Edit(1));
    p.update(Draft("paper".into()));
    assert!(p.update(Commit));
    assert_eq!(p.draft(), "draft");
    assert!(p.update(Remove(0)));
    assert_eq!(p.items(), ["paper"]);
    assert!(!p.update(Remove(4)));
}
#[test]
fn drop_validates_atomic_batches_and_cancellation() {
    let mut d = DropSelection::default();
    let names = vec![PathBuf::from("笔记.MD"), PathBuf::from("b.TXT")];
    assert!(d.accept(names.clone(), true, &[".md", "txt"]).is_ok());
    assert_eq!(
        d.accept(names.clone(), false, &[]),
        Err(DropError::Multiple)
    );
    assert_eq!(
        d.accept(vec!["a.md".into(), "b.md.exe".into()], true, &["md"]),
        Err(DropError::Unsupported)
    );
    assert!(d.accept(vec![], false, &[]).is_ok());
    assert_eq!(d.files(), names);
    d.clear();
    assert!(d.files().is_empty());
    assert_eq!(d.error(), None);
}
#[test]
fn command_search_uses_all_terms() {
    assert!(matches_query("Iced 组件库", "组件 ICE"));
    assert!(!matches_query("图表趋势", "图表 表单"));
    assert!(matches_query("abc", "  "));
}
#[test]
fn collapsed_tree_hides_only_descendants() {
    let mut tree = TreeNode {
        item: Item::new("root", 0),
        expanded: true,
        children: vec![
            TreeNode::leaf(Item::disabled("a")),
            TreeNode::leaf(Item::new("b", 1)),
        ],
    };
    assert_eq!(tree.visible().len(), 3);
    assert_eq!(tree.visible()[1].1.message, None);
    tree.expanded = false;
    assert_eq!(tree.visible().len(), 1);
    assert_eq!(tree.children.len(), 2);
}
#[test]
fn charts_keep_finite_axis_for_gaps_and_extremes() {
    let bounds = |xs: &[f32]| {
        chart_bounds(&[Series {
            label: "x",
            values: xs,
            color: Role::DataBlue,
        }])
    };
    assert_eq!(bounds(&[f32::NAN, f32::INFINITY]), None);
    assert_eq!(bounds(&[0.]), Some((0., 1.)));
    assert_eq!(bounds(&[f32::NAN, -3., 6.]), Some((-3., 6.)));
    let (a, b) = bounds(&[-f32::MAX, f32::MAX]).unwrap();
    assert!((b - a).is_finite());
}
#[test]
fn media_live_window_and_seek() {
    let mut p = Player {
        live: true,
        ..Default::default()
    };
    p.apply(MediaAction::Seek(70));
    assert!(p.at_edge());
    assert_eq!(p.position, 0);
    p.duration = 3600;
    p.apply(MediaAction::Seek(7));
    assert!(!p.at_edge());
    p.apply(MediaAction::Live);
    assert_eq!(media_time(p.position), "1:00:00");
    assert!(p.at_edge());
    p.apply(MediaAction::Seek(4000));
    assert_eq!(p.position, 3600);
}
#[test]
fn playback_retry_replay_volume_and_captions() {
    let mut p = Player {
        state: Playback::Failed,
        duration: 24,
        position: 24,
        ..Default::default()
    };
    p.apply(MediaAction::Retry);
    p.apply(MediaAction::Toggle);
    assert_eq!(p.state, Playback::Buffering);
    p.state = Playback::Paused;
    p.apply(MediaAction::Toggle);
    assert_eq!(p.position, 0);
    assert_eq!(p.state, Playback::Playing);
    p.apply(MediaAction::Mute);
    assert!(p.muted);
    p.apply(MediaAction::Volume(255));
    assert!(!p.muted);
    assert_eq!(p.volume, 100);
    p.apply(MediaAction::Captions);
    p.apply(MediaAction::Fullscreen);
    assert!(p.captions && p.fullscreen);
}
