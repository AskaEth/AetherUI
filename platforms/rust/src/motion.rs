// SPDX-License-Identifier: Apache-2.0
use crate::{Aether, Role, tokens};
use iced::{
    Element, Fill,
    widget::{container, opaque, space, stack},
};

#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub enum Phase {
    Idle,
    Exit,
    Enter,
}

/// A retargetable transition in milliseconds. Only the active page is built.
/// Time comes from the host so animations need no permanent subscriptions.
#[derive(Debug, Clone)]
pub struct Transition<T> {
    active: T,
    target: T,
    phase: Phase,
    elapsed: u64,
}
impl<T: Copy + Eq> Transition<T> {
    pub fn new(page: T) -> Self {
        Self {
            active: page,
            target: page,
            phase: Phase::Idle,
            elapsed: 0,
        }
    }
    pub fn active(&self) -> T {
        self.active
    }
    pub fn target(&self) -> T {
        self.target
    }
    pub fn phase(&self) -> Phase {
        self.phase
    }
    pub fn running(&self) -> bool {
        self.phase != Phase::Idle
    }
    pub fn request(&mut self, next: T, reduced: bool) {
        self.target = next;
        if reduced {
            self.finish();
            return;
        }
        if self.active == next {
            if self.phase == Phase::Exit {
                self.finish();
            }
        } else if self.phase != Phase::Exit {
            let start = self.opacity();
            self.phase = Phase::Exit;
            self.elapsed = ((1. - start).cbrt() * tokens::EXIT as f32).round() as u64;
        }
    }
    fn finish(&mut self) {
        self.active = self.target;
        self.phase = Phase::Idle;
        self.elapsed = 0;
    }
    pub fn advance(&mut self, delta_ms: u64, reduced: bool) {
        if reduced {
            self.finish();
            return;
        }
        if !self.running() {
            return;
        }
        self.elapsed = self.elapsed.saturating_add(delta_ms);
        if self.phase == Phase::Exit && self.elapsed >= tokens::EXIT {
            self.elapsed -= tokens::EXIT;
            self.active = self.target;
            self.phase = Phase::Enter;
        }
        if self.phase == Phase::Enter && self.elapsed >= tokens::ENTER {
            self.finish();
        }
    }
    pub fn opacity(&self) -> f32 {
        let e = self.elapsed as f32;
        match self.phase {
            Phase::Idle => 1.,
            Phase::Exit => 1. - (e / tokens::EXIT as f32).powi(3),
            Phase::Enter => 1. - (1. - e / tokens::ENTER as f32).powi(3),
        }
    }
}

/// Reversible width/visibility animation with continuous progress.
#[derive(Debug, Clone, Copy)]
pub struct Slide {
    fraction: f32,
    open: bool,
}
impl Slide {
    pub fn new(open: bool) -> Self {
        Self {
            fraction: u8::from(open) as f32,
            open,
        }
    }
    pub fn open(self) -> bool {
        self.open
    }
    pub fn set(&mut self, open: bool, reduced: bool) {
        self.open = open;
        if reduced {
            self.advance(0, true);
        }
    }
    pub fn running(self) -> bool {
        self.fraction != u8::from(self.open) as f32
    }
    pub fn advance(&mut self, ms: u64, reduced: bool) {
        let delta = if reduced {
            1.
        } else {
            ms as f32 / tokens::SLOW as f32
        };
        self.fraction = (self.fraction + if self.open { delta } else { -delta }).clamp(0., 1.);
    }
    pub fn progress(self) -> f32 {
        let t = self.fraction;
        t * t * (3. - 2. * t)
    }
    pub fn width(self, small: f32, large: f32) -> f32 {
        small + (large - small) * self.progress()
    }
}

impl Aether {
    /// Fades against the page background, while preserving the child's size.
    pub fn motion<'a, M: 'a>(
        self,
        body: Element<'a, M>,
        progress: f32,
        rise: bool,
    ) -> Element<'a, M> {
        let p = progress.clamp(0., 1.);
        let dy = if rise && !self.reduced_motion {
            (1. - p) * tokens::RISE as f32
        } else {
            0.
        };
        let shade = self.color(Role::Bg).scale_alpha(1. - p);
        let layers = stack![container(body).padding(iced::Padding::default().top(dy))];
        if p >= 1. {
            return layers.into();
        }
        layers
            .push(opaque(
                container(space())
                    .width(Fill)
                    .height(Fill)
                    .style(move |_| container::background(shade)),
            ))
            .into()
    }
    pub fn view<'a, T: Eq + Copy + 'static, M: 'a>(
        self,
        transition: &Transition<T>,
        build: impl FnOnce(T) -> Element<'a, M>,
    ) -> Element<'a, M> {
        let id = if self.reduced_motion {
            transition.target()
        } else {
            transition.active()
        };
        let page = iced::widget::keyed_column([(id, build(id))]);
        self.motion(
            page.into(),
            if self.reduced_motion {
                1.
            } else {
                transition.opacity()
            },
            transition.phase() == Phase::Enter,
        )
    }
}
