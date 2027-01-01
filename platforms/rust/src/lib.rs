// SPDX-License-Identifier: Apache-2.0
//! Aether UI for Iced. Widgets emit application messages, never global state.
//! Set the application's theme to [Aether::theme] and keep [Aether] in its model.
#![forbid(unsafe_code)]
pub use iced;
mod controls;
mod motion;
mod theme;
pub mod tokens;

pub use controls::{ButtonKind, NumberRange};
pub use motion::{Phase, Slide, Transition};
pub use theme::{Aether, Frost, Tone};
pub use tokens::{Density, Palette, Radius, Role, Surface};
mod layout;
pub use layout::{Item, NavItem};
mod content;
pub use content::{Page, TableRow, TreeNode, matches_query};
mod inputs;
pub use inputs::{
    ColorInput, ColorValue, Date, DropError, DropSelection, PathEdit, PathEditor, Shortcut,
    TimeRange,
};
mod chart;
mod media;
pub use chart::{ChartKind, Series, chart_bounds};
pub use media::{MediaAction, Playback, Player, media_time};
