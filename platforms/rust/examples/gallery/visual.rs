// SPDX-License-Identifier: Apache-2.0
use super::*;
use iced::{
    Color, Point, Rectangle, Renderer, Size, Theme, mouse,
    widget::canvas::{self, Frame, Geometry, Path, Stroke},
};

pub(super) fn backdrop(ui: Aether) -> Option<Frost> {
    if !ui.containers || ui.blur() == 0 {
        return None;
    }
    let mut pixels = Vec::with_capacity(360 * 100 * 4);
    for y in 0..100 {
        for x in 0..360 {
            let role = if x + y < 126 {
                Role::Mist
            } else if x < 182 {
                Role::Iris
            } else if x + y < 334 {
                Role::Peach
            } else {
                Role::Mint
            };
            pixels.extend_from_slice(&ui.color(role).into_rgba8());
        }
    }
    Frost::prepare(ui, 360, 100, pixels)
}
struct Scene {
    index: usize,
    phase: f32,
    captions: bool,
}
pub(super) fn scene(app: &App) -> View<'_> {
    let scene = Scene {
        index: app.track,
        phase: if app.ui.reduced_motion {
            0.25
        } else {
            app.play_time / 24.
        },
        captions: app.player.captions,
    };
    iced::widget::canvas(scene)
        .width(Fill)
        .height(if app.player.fullscreen {
            Fill
        } else {
            iced::Length::Fixed(194.)
        })
        .into()
}
impl canvas::Program<Msg> for Scene {
    type State = ();
    fn draw(
        &self,
        _: &(),
        renderer: &Renderer,
        _: &Theme,
        bounds: Rectangle,
        _: mouse::Cursor,
    ) -> Vec<Geometry> {
        let mut f = Frame::new(renderer, bounds.size());
        let (w, h) = (f.width(), f.height());
        let t = self.phase * std::f32::consts::TAU;
        let bg = [(18, 37, 62), (92, 56, 79), (28, 72, 85)][self.index];
        f.fill_rectangle(
            Point::ORIGIN,
            Size::new(w, h),
            Color::from_rgb8(bg.0, bg.1, bg.2),
        );
        let sun = Color::from_rgb8(255, 211, 158);
        if self.index == 0 {
            let c = Point::new(w * 0.5, h * 0.48);
            for i in 1..=65 {
                let p = Point::new(
                    (i * 163 % 317) as f32 / 317. * w,
                    (i * 67 % 113) as f32 / 113. * h,
                );
                f.fill(
                    &Path::circle(p, if i % 4 == 0 { 1.3 } else { 0.8 }),
                    Color::WHITE.scale_alpha(0.5),
                );
            }
            for i in 0..3 {
                let r = h * (0.18 + 0.115 * i as f32);
                f.stroke(
                    &Path::circle(c, r),
                    Stroke::default().with_color(Color::WHITE.scale_alpha(0.25)),
                );
                let a = t * (3 - i) as f32 + i as f32 * 1.2;
                f.fill(
                    &Path::circle(
                        Point::new(c.x + a.cos() * r, c.y + a.sin() * r),
                        5. + i as f32,
                    ),
                    [
                        Color::WHITE,
                        Color::from_rgb8(118, 194, 255),
                        Color::from_rgb8(122, 218, 200),
                    ][i],
                );
            }
            for i in (1..=5).rev() {
                f.fill(
                    &Path::circle(c, h * (0.08 + i as f32 * 0.014)),
                    sun.scale_alpha(0.07),
                );
            }
            f.fill(&Path::circle(c, h * 0.09), sun);
        } else {
            f.fill(
                &Path::circle(Point::new(w * 0.55, h * (0.42 + 0.17 * t.sin())), h * 0.24),
                sun,
            );
            for i in 0..6 {
                let y = h * (0.48 + i as f32 * 0.084);
                let path = Path::new(|b| {
                    b.move_to(Point::new(0., h));
                    for j in 0..=80 {
                        let q = j as f32 / 80.;
                        let wave = (q * 11. + i as f32 * 0.8 + t).sin()
                            * if self.index == 1 { 0.016 } else { 0.10 };
                        b.line_to(Point::new(q * w, y + wave * h));
                    }
                    b.line_to(Point::new(w, h));
                    b.close();
                });
                f.fill(
                    &path,
                    Color::from_rgb8(64 - i * 6, 120 - i * 12, 149 - i * 13),
                );
            }
        }
        if self.captions {
            f.fill_text(canvas::Text {
                content: format!("{}   /   无声演示", TITLES[self.index]),
                position: Point::new(15., h - 30.),
                size: 14.into(),
                color: Color::WHITE,
                shaping: iced::widget::text::Shaping::Advanced,
                ..Default::default()
            });
        }
        vec![f.into_geometry()]
    }
}
