// SPDX-License-Identifier: Apache-2.0
use crate::{Density, Palette, Radius, Role, Surface, tokens};
use iced::widget::{container, image, stack};
use iced::{Color, Element, Fill, Shadow, Theme, Vector, border};

#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub struct Aether {
    pub palette: Palette,
    pub dark: bool,
    pub radius: Radius,
    pub density: Density,
    pub surface: Surface,
    pub containers: bool,
    pub reduced_transparency: bool,
    pub reduced_motion: bool,
}
impl Default for Aether {
    fn default() -> Self {
        Self {
            palette: Palette::Standard,
            dark: false,
            radius: Radius::Standard,
            density: Density::Comfortable,
            surface: Surface::Frosted,
            containers: false,
            reduced_transparency: false,
            reduced_motion: false,
        }
    }
}

#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub enum Tone {
    Primary,
    Success,
    Warning,
    Danger,
}
impl Tone {
    pub fn roles(self) -> (Role, Role) {
        use Role::*;
        match self {
            Self::Primary => (Primary, Soft),
            Self::Success => (Success, SuccessSoft),
            Self::Warning => (Warning, WarningSoft),
            Self::Danger => (Danger, DangerSoft),
        }
    }
}

pub(crate) fn mix(a: Color, b: Color, amount: f32) -> Color {
    let blend = |x: f32, y: f32| x + (y - x) * amount;
    Color::from_rgb(blend(a.r, b.r), blend(a.g, b.g), blend(a.b, b.b))
}

impl Aether {
    pub fn rgb(self, role: Role) -> u32 {
        tokens::COLORS[self.palette as usize * 2 + usize::from(self.dark)][role as usize]
    }
    pub fn color(self, role: Role) -> Color {
        let n = self.rgb(role);
        Color::from_rgb8((n >> 16) as u8, (n >> 8) as u8, n as u8)
    }
    pub fn theme(self) -> Theme {
        use Role::*;
        Theme::custom(
            "Aether",
            iced::theme::Palette {
                background: self.color(Bg),
                text: self.color(Text),
                primary: self.color(Primary),
                success: self.color(Success),
                warning: self.color(Warning),
                danger: self.color(Danger),
            },
        )
    }
    pub fn radii(self) -> [f32; 3] {
        tokens::RADII[self.radius as usize].map(f32::from)
    }
    pub fn height(self) -> f32 {
        tokens::SIZES[self.density as usize][0] as f32
    }
    pub fn padding(self) -> f32 {
        tokens::SIZES[self.density as usize][1] as f32
    }
    pub fn opacity(self) -> f32 {
        if self.reduced_transparency {
            1.0
        } else {
            tokens::OPACITY[self.surface as usize][self.dark as usize] as f32 / 100.0
        }
    }
    pub fn blur(self) -> u8 {
        if self.reduced_transparency {
            0
        } else {
            tokens::BLUR[self.surface as usize]
        }
    }
    pub fn fill(self) -> Color {
        mix(
            self.color(Role::Soft),
            self.color(Role::Surface),
            self.opacity(),
        )
    }
    pub(crate) fn panel(self, shade: Color, floating: bool) -> container::Style {
        container::Style {
            background: Some(shade.into()),
            text_color: Some(self.color(Role::Text)),
            border: border::rounded(self.radii()[0])
                .color(self.color(Role::Border))
                .width(1),
            shadow: if floating {
                Shadow {
                    color: Color::BLACK.scale_alpha(if self.dark { 0.28 } else { 0.09 }),
                    offset: Vector::new(0., 6.),
                    blur_radius: 20.,
                }
            } else {
                Shadow::default()
            },
            ..Default::default()
        }
    }
    /// A bare surface, with an optional per-instance visibility override.
    pub fn surface<'a, M: 'a>(
        self,
        child: impl Into<Element<'a, M>>,
        visible: Option<bool>,
    ) -> Element<'a, M> {
        container(child)
            .width(Fill)
            .style(move |_| {
                if visible.unwrap_or(self.containers) {
                    self.panel(self.fill(), false)
                } else {
                    container::Style::default()
                }
            })
            .into()
    }
    pub fn card<'a, M: 'a>(self, child: impl Into<Element<'a, M>>) -> Element<'a, M> {
        self.surface(container(child).padding(self.padding()), None)
    }
    /// Supply a cached region of the host's own opaque backdrop. The content
    /// determines layout. Missing/stale captures use the opaque fallback.
    pub fn glass<'a, M: 'a>(
        self,
        child: impl Into<Element<'a, M>>,
        capture: Option<&Frost>,
    ) -> Element<'a, M> {
        let Some(frost) = capture.filter(|f| {
            self.containers && self.blur() > 0 && f.blur == self.blur() && f.radius == self.radius
        }) else {
            return self.card(child);
        };
        let fill = self.color(Role::Surface).scale_alpha(self.opacity());
        stack![
            container(child)
                .width(Fill)
                .padding(self.padding())
                .style(move |_| self.panel(fill, false))
        ]
        .push_under(
            image(frost.handle.clone())
                .width(Fill)
                .height(Fill)
                .content_fit(iced::ContentFit::Fill)
                .border_radius(self.radii()[0]),
        )
        .into()
    }
}

/// A separable sliding-window blur for opaque sRGB backdrop samples. Prepare it
/// only when the sample, corner radius or blur changes, outside the view function.
#[derive(Debug, Clone)]
pub struct Frost {
    handle: image::Handle,
    blur: u8,
    radius: Radius,
}
impl Frost {
    pub fn prepare(ui: Aether, width: u32, height: u32, mut pixels: Vec<u8>) -> Option<Self> {
        let blur = ui.blur();
        if blur == 0
            || !ui.containers
            || width == 0
            || height == 0
            || (width as usize)
                .checked_mul(height as usize)?
                .checked_mul(4)?
                != pixels.len()
        {
            return None;
        }
        let mut scratch = vec![0; pixels.len()];
        let (w, h) = (width as usize, height as usize);
        let radius = usize::from(blur);
        pass(&pixels, &mut scratch, w, h, radius);
        pass(&scratch, &mut pixels, h, w, radius);
        // Some renderers ignore the image border radius. Mask the four corners
        // of the source in logical pixels so the backdrop cannot leak out.
        let corner = (ui.radii()[0] as usize).min(w / 2).min(h / 2);
        for y in 0..corner {
            for x in 0..corner {
                let r = corner as f32;
                let distance = (r - x as f32 - 0.5).hypot(r - y as f32 - 0.5);
                let alpha = ((r + 0.5 - distance).clamp(0., 1.) * 255.).round() as u8;
                for px in [x, w - 1 - x] {
                    for py in [y, h - 1 - y] {
                        pixels[(py * w + px) * 4 + 3] = alpha;
                    }
                }
            }
        }
        Some(Self {
            radius: ui.radius,
            handle: image::Handle::from_rgba(width, height, pixels),
            blur,
        })
    }
}

// Transpose while writing so that both passes read contiguous rows.
fn pass(src: &[u8], dst: &mut [u8], width: usize, height: usize, r: usize) {
    for y in 0..height {
        let row = &src[y * width * 4..(y + 1) * width * 4];
        let mut sums = [0u32; 3];
        let mut end = 0;
        for x in 0..width {
            while end < (x + r + 1).min(width) {
                for k in 0..3 {
                    sums[k] += u32::from(row[end * 4 + k]);
                }
                end += 1;
            }
            if x > r {
                for k in 0..3 {
                    sums[k] -= u32::from(row[(x - r - 1) * 4 + k]);
                }
            }
            let n = (end - x.saturating_sub(r)) as u32;
            let i = (x * height + y) * 4;
            for k in 0..3 {
                dst[i + k] = ((sums[k] + n / 2) / n) as u8;
            }
            dst[i + 3] = 255;
        }
    }
}

#[cfg(test)]
mod tests {
    use super::*;
    #[test]
    fn blur_is_separable_and_preserves_edges() {
        let mut out = [0; 12];
        pass(
            &[0, 0, 0, 255, 90, 0, 0, 255, 0, 0, 0, 255],
            &mut out,
            3,
            1,
            1,
        );
        assert_eq!([out[0], out[4], out[8]], [45, 30, 45]);
    }
}
