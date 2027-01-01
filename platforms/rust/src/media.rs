// SPDX-License-Identifier: Apache-2.0
use crate::{Aether, Item, Role, Tone};
use iced::{
    Center, Element, Fill,
    widget::{column, row, slider, text},
};

#[derive(Debug, Clone, Copy, Default, Eq, PartialEq)]
pub enum Playback {
    #[default]
    Paused,
    Playing,
    Buffering,
    Failed,
}
#[derive(Debug, Clone, Copy, PartialEq)]
pub enum MediaAction {
    Toggle,
    Seek(u32),
    Volume(u8),
    Mute,
    Captions,
    Fullscreen,
    Retry,
    Live,
}
#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub struct Player {
    pub state: Playback,
    pub position: u32,
    pub duration: u32,
    pub live: bool,
    pub volume: u8,
    pub muted: bool,
    pub captions: bool,
    pub fullscreen: bool,
}
impl Default for Player {
    fn default() -> Self {
        Self {
            state: Playback::Paused,
            position: 0,
            duration: 0,
            live: false,
            volume: 75,
            muted: false,
            captions: false,
            fullscreen: false,
        }
    }
}

pub fn media_time(seconds: u32) -> String {
    if seconds >= 3600 {
        format!(
            "{}:{:02}:{:02}",
            seconds / 3600,
            seconds / 60 % 60,
            seconds % 60
        )
    } else {
        format!("{:02}:{:02}", seconds / 60, seconds % 60)
    }
}
impl Player {
    pub fn at_edge(self) -> bool {
        self.live && self.duration.saturating_sub(self.position) <= 2
    }
    /// Optional reducer for local controls. A decoding host can instead use
    /// the actions as requests and report confirmed playback state.
    pub fn apply(&mut self, action: MediaAction) {
        use MediaAction::*;
        match action {
            Toggle if self.state == Playback::Paused => {
                if !self.live && self.position >= self.duration {
                    self.position = 0;
                }
                self.state = Playback::Playing;
            }
            Toggle if self.state == Playback::Playing => self.state = Playback::Paused,
            Seek(t) if self.duration > 0 => self.position = t.min(self.duration),
            Volume(v) => {
                self.volume = v.min(100);
                self.muted = false;
            }
            Mute => self.muted = !self.muted,
            Captions => self.captions = !self.captions,
            Fullscreen => self.fullscreen = !self.fullscreen,
            Retry if self.state == Playback::Failed => self.state = Playback::Buffering,
            Live if self.live => self.position = self.duration,
            _ => {}
        }
    }
}
impl Aether {
    /// The host supplies the video surface and implements all media requests.
    pub fn video_player<'a, M: Clone + 'a>(
        self,
        video: Element<'a, M>,
        player: Player,
        send: impl Fn(MediaAction) -> M + Copy + 'a,
    ) -> Element<'a, M> {
        use MediaAction::*;
        let mut body = column![video].spacing(12);
        let t = player.position.min(player.duration);
        if player.duration > 0 {
            let thumb = slider(0..=player.duration, t, move |t| send(Seek(t)));
            body = body.push(
                row![
                    text(media_time(t)).size(13),
                    thumb,
                    text(media_time(player.duration)).size(13)
                ]
                .spacing(12)
                .align_y(Center),
            );
        }
        let play = match player.state {
            Playback::Playing => self.button("暂停", Some(send(Toggle))),
            Playback::Paused => self.button("播放", Some(send(Toggle))),
            Playback::Buffering => self.soft("缓冲中", None),
            Playback::Failed => self.button("重试", Some(send(Retry))),
        };
        let mut controls = row![
            play,
            self.soft(
                if player.muted {
                    "恢复声音"
                } else {
                    "静音"
                },
                Some(send(Mute))
            ),
            slider(
                0u8..=100,
                if player.muted {
                    0
                } else {
                    player.volume.min(100)
                },
                move |v| send(Volume(v))
            )
            .width(88),
            self.soft(
                if player.captions {
                    "关闭字幕"
                } else {
                    "字幕"
                },
                Some(send(Captions))
            ),
            self.soft(
                if player.fullscreen {
                    "退出全屏"
                } else {
                    "全屏"
                },
                Some(send(Fullscreen))
            )
        ]
        .spacing(8)
        .align_y(Center);
        if player.live {
            controls = if player.at_edge() {
                controls.push(self.badge("直播中", Tone::Danger))
            } else {
                controls.push(self.soft("回到直播", Some(send(Live))))
            };
        }
        body.push(controls.wrap()).into()
    }
    pub fn media_queue<'a, M: Clone + 'a>(
        self,
        tracks: impl IntoIterator<Item = Item<M>>,
        query: &str,
        input: impl Fn(String) -> M + 'a,
    ) -> Element<'a, M> {
        let tracks: Vec<_> = tracks
            .into_iter()
            .filter(|t| crate::matches_query(&t.label, query))
            .collect();
        column![
            self.text_field("搜索播放队列", query, input),
            if tracks.is_empty() {
                text("未找到片段")
                    .color(self.color(Role::Muted))
                    .width(Fill)
                    .into()
            } else {
                self.list(tracks)
            }
        ]
        .spacing(8)
        .into()
    }
}
