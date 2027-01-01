// SPDX-License-Identifier: Apache-2.0
use crate::{Aether, Role};
use iced::widget::{
    canvas::{self, Action, Event, Frame, Path, Stroke},
    column, row, text,
};
use iced::{Color, Element, Fill, Point, Rectangle, Renderer, Size, Theme, mouse, touch};
#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub enum ChartKind {
    Line,
    Area,
    Bar,
}

#[derive(Debug, Clone, Copy)]
pub struct Series<'a> {
    pub label: &'a str,
    pub values: &'a [f32],
    pub color: Role,
}

/// Non-finite samples are gaps. Include zero and avoid overflowing the
/// difference of opposite finite f32 extremes.
pub fn chart_bounds(series: &[Series<'_>]) -> Option<(f64, f64)> {
    let (mut low, mut high) = (0f64, 0f64);
    let mut any = false;
    for &v in series
        .iter()
        .flat_map(|s| s.values)
        .filter(|v| v.is_finite())
    {
        any = true;
        low = low.min(v as f64);
        high = high.max(v as f64);
    }
    if low == high {
        high = 1.;
    }
    any.then_some((low, high))
}

struct Plot<'a, M> {
    ui: Aether,
    kind: ChartKind,
    series: Vec<Series<'a>>,
    selected: Option<usize>,
    pick: Option<Box<dyn Fn(usize) -> M + 'a>>,
    compact: bool,
    labels: Vec<String>,
}
impl<M> Plot<'_, M> {
    fn len(&self) -> usize {
        self.series
            .iter()
            .map(|s| s.values.len())
            .max()
            .unwrap_or_default()
    }
    fn margin(&self) -> f32 {
        if self.compact { 3. } else { 12. }
    }
    fn left(&self) -> f32 {
        if self.compact { self.margin() } else { 38. }
    }
    fn x(&self, i: usize, width: f32) -> f32 {
        let n = self.len();
        let fraction = if self.compact && n > 1 {
            i as f32 / (n - 1) as f32
        } else {
            (i as f32 + 0.5) / n.max(1) as f32
        };
        self.left() + fraction * (width - self.margin() - self.left())
    }
}
fn line(frame: &mut Frame, a: Point, b: Point, color: Color, width: f32) {
    frame.stroke(
        &Path::line(a, b),
        Stroke::default().with_color(color).with_width(width),
    );
}
impl<M> canvas::Program<M> for Plot<'_, M> {
    type State = ();
    fn update(
        &self,
        _: &mut (),
        event: &Event,
        bounds: Rectangle,
        cursor: mouse::Cursor,
    ) -> Option<Action<M>> {
        let pick = self.pick.as_ref()?;
        let x = match event {
            Event::Mouse(
                mouse::Event::CursorMoved { .. } | mouse::Event::ButtonPressed(mouse::Button::Left),
            ) => cursor.position_in(bounds)?.x,
            Event::Touch(
                touch::Event::FingerPressed { position, .. }
                | touch::Event::FingerMoved { position, .. },
            ) if bounds.contains(*position) => position.x - bounds.x,
            _ => return None,
        };
        let n = self.len();
        if n == 0 {
            return None;
        }
        let frac = ((x - self.left()) / (bounds.width - self.left() - self.margin()).max(1.))
            .clamp(0., 1.);
        let index = ((n as f32 * frac) as usize).min(n - 1);
        (Some(index) != self.selected).then(|| Action::publish(pick(index)))
    }
    fn draw(
        &self,
        _: &(),
        renderer: &Renderer,
        _: &Theme,
        bounds: Rectangle,
        _: mouse::Cursor,
    ) -> Vec<canvas::Geometry> {
        let Some((lo, hi)) = chart_bounds(&self.series) else {
            return Vec::new();
        };
        let mut frame = Frame::new(renderer, bounds.size());
        let w = frame.width();
        let h = frame.height() - if self.compact { 0. } else { 24. };
        let inset = self.margin();
        if w <= self.left() + inset || h <= 2. * inset {
            return Vec::new();
        }
        let y = |v: f32| inset + (h - 2. * inset) * ((hi - v as f64) / (hi - lo)) as f32;
        let axis = y(0.);
        let n = self.len();
        if !self.compact {
            let stride = ((n as f32 * 34.) / (w - self.left() - inset))
                .ceil()
                .max(1.) as usize;
            for (i, label) in self.labels.iter().take(n).enumerate().step_by(stride) {
                frame.fill_text(canvas::Text {
                    content: label.clone(),
                    position: Point::new(self.x(i, w), h + 3.),
                    align_x: text::Alignment::Center,
                    shaping: text::Shaping::Advanced,
                    size: 12.into(),
                    color: self.ui.color(if self.selected == Some(i) {
                        Role::Primary
                    } else {
                        Role::Muted
                    }),
                    ..Default::default()
                });
            }
            for i in 0..=4 {
                let yy = inset + (h - 2. * inset) * i as f32 / 4.;
                let value = hi - (hi - lo) * i as f64 / 4.;
                let label = if value.abs() >= 10000. || (value.abs() > 0. && value.abs() < 0.01) {
                    format!("{value:.0e}")
                } else if hi - lo < 4. {
                    format!("{value:.2}")
                } else {
                    format!("{value:.0}")
                };
                frame.fill_text(canvas::Text {
                    content: label,
                    position: Point::new(self.left() - 7., yy - 7.),
                    align_x: text::Alignment::Right,
                    size: 11.into(),
                    color: self.ui.color(Role::Muted),
                    ..Default::default()
                });
                line(
                    &mut frame,
                    Point::new(self.left(), yy),
                    Point::new(w - inset, yy),
                    self.ui.color(Role::Border),
                    1.,
                );
            }
            if lo < 0. {
                line(
                    &mut frame,
                    Point::new(self.left(), axis),
                    Point::new(w - inset, axis),
                    self.ui.color(Role::Line),
                    1.,
                );
            }
            if let Some(i) = self.selected.filter(|&v| v < n) {
                let x = self.x(i, w);
                line(
                    &mut frame,
                    Point::new(x, inset),
                    Point::new(x, h - inset),
                    self.ui.color(Role::Primary).scale_alpha(0.35),
                    1.,
                );
            }
        }
        for (k, s) in self.series.iter().enumerate() {
            let ink = self.ui.color(s.color);
            let mut previous = None;
            for (i, &v) in s.values.iter().enumerate() {
                if !v.is_finite() {
                    previous = None;
                    continue;
                }
                let point = Point::new(self.x(i, w), y(v));
                let active = self.selected == Some(i);
                if self.kind == ChartKind::Bar {
                    let group = ((w - inset - self.left()) / n as f32 * 0.7).min(90.);
                    let unit = group / self.series.len() as f32;
                    frame.fill_rectangle(
                        Point::new(point.x - group / 2. + k as f32 * unit, point.y.min(axis)),
                        Size::new(unit * 0.85, (point.y - axis).abs()),
                        ink.scale_alpha(if active { 1. } else { 0.69 }),
                    );
                } else {
                    if let Some(prev) = previous {
                        if self.kind == ChartKind::Area {
                            let area = Path::new(|b| {
                                b.move_to(prev);
                                b.line_to(point);
                                b.line_to(Point::new(point.x, axis));
                                b.line_to(Point::new(prev.x, axis));
                                b.close();
                            });
                            frame.fill(&area, ink.scale_alpha(0.14));
                        }
                        line(
                            &mut frame,
                            prev,
                            point,
                            ink,
                            if self.compact { 2. } else { 2.6 },
                        );
                    }
                    if (!self.compact && !active) || n == 1 {
                        frame.fill(&Path::circle(point, 3.5), ink);
                    }
                    previous = Some(point);
                }
            }
        }
        if self.kind != ChartKind::Bar
            && let Some(i) = self.selected.filter(|&i| i < n)
        {
            for s in &self.series {
                if let Some(&v) = s.values.get(i).filter(|v| v.is_finite()) {
                    let point = Point::new(self.x(i, w), y(v));
                    frame.fill(&Path::circle(point, 6.), self.ui.color(s.color));
                    frame.fill(&Path::circle(point, 2.8), self.ui.color(Role::Surface));
                }
            }
        }
        vec![frame.into_geometry()]
    }
}

impl Aether {
    pub fn chart<'a, M: 'a>(
        self,
        kind: ChartKind,
        series: Vec<Series<'a>>,
        labels: &[&str],
        selected: Option<usize>,
        pick: impl Fn(usize) -> M + 'a,
    ) -> Element<'a, M> {
        if chart_bounds(&series).is_none() {
            return self.empty_state("暂无数据", "没有可用的采样点");
        }
        let legend = row(series.iter().map(|s| {
            let value = selected
                .and_then(|i| s.values.get(i))
                .filter(|v| v.is_finite())
                .map(|v| format!("   {v}"))
                .unwrap_or_default();
            text(format!("●  {}{value}", s.label))
                .color(self.color(s.color))
                .size(14)
                .into()
        }))
        .spacing(22)
        .wrap();
        let plot = Plot {
            ui: self,
            kind,
            series,
            selected,
            pick: Some(Box::new(pick)),
            compact: false,
            labels: labels.iter().map(|v| v.to_string()).collect(),
        };
        column![iced::widget::canvas(plot).width(Fill).height(215), legend]
            .spacing(9)
            .into()
    }
    pub fn sparkline<'a, M: 'a>(self, data: &'a [f32], color: Role) -> Element<'a, M> {
        iced::widget::canvas(Plot {
            ui: self,
            kind: ChartKind::Area,
            series: vec![Series {
                label: "",
                values: data,
                color,
            }],
            selected: None,
            pick: None,
            compact: true,
            labels: vec![],
        })
        .width(Fill)
        .height(48)
        .into()
    }
}
