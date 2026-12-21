// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Aether.UI
{
    /// <summary>Live UI mode for AetherVideoPlayer: auto-detect, force on or force off.</summary>
    public enum AetherVideoLiveMode
    {
        Auto = 0,
        True = 1,
        False = 2,
    }

    public static class AetherVideoLiveModes
    {
        public static readonly string[] Keys = { "auto", "true", "false" };

        public static string Key(AetherVideoLiveMode mode)
        {
            int index = (int)mode;
            return index >= 0 && index < Keys.Length ? Keys[index] : "auto";
        }

        /// <summary>
        /// Accepts auto, true/on/live/dvr/1 and false/off/0; unknown values fall back to auto.
        /// </summary>
        public static AetherVideoLiveMode FromKey(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return AetherVideoLiveMode.Auto;
            }
            string folded = key.Trim().ToLowerInvariant();
            if (folded == "true" || folded == "on" || folded == "live" || folded == "dvr" || folded == "1")
            {
                return AetherVideoLiveMode.True;
            }
            if (folded == "false" || folded == "off" || folded == "vod" || folded == "0")
            {
                return AetherVideoLiveMode.False;
            }
            return AetherVideoLiveMode.Auto;
        }
    }

    public enum AetherVideoSourceKind
    {
        None = 0,
        Url = 1,
        Clip = 2,
    }

    public enum AetherVideoPlaybackState
    {
        Idle = 0,
        Preparing = 1,
        Paused = 2,
        Playing = 3,
        Ended = 4,
        Error = 5,
    }

    /// <summary>Formatted video time, rate and volume helpers shared by the player UI and tests.</summary>
    public static class AetherVideoFormat
    {
        public static readonly float[] DefaultRates = { 0.5f, 0.75f, 1f, 1.25f, 1.5f, 2f };

        /// <summary>Formats seconds as mm:ss, or h:mm:ss past one hour; invalid times read --:--.</summary>
        public static string FormatTime(double seconds)
        {
            if (double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < 0.0)
            {
                return "--:--";
            }
            long total = (long)Math.Floor(seconds + 1e-6);
            long hours = total / 3600;
            long minutes = (total % 3600) / 60;
            long secs = total % 60;
            if (hours > 0)
            {
                return hours.ToString(CultureInfo.InvariantCulture)
                    + ":" + minutes.ToString("00", CultureInfo.InvariantCulture)
                    + ":" + secs.ToString("00", CultureInfo.InvariantCulture);
            }
            return minutes.ToString("00", CultureInfo.InvariantCulture)
                + ":" + secs.ToString("00", CultureInfo.InvariantCulture);
        }

        public static string FormatRate(float rate)
        {
            float safe = float.IsNaN(rate) || float.IsInfinity(rate) || rate <= 0f ? 1f : rate;
            return safe.ToString("0.##", CultureInfo.InvariantCulture) + "×";
        }

        public static string FormatVolume(float volume)
        {
            float clamped = float.IsNaN(volume) ? 0f : Mathf.Clamp01(volume);
            return Mathf.RoundToInt(clamped * 100f).ToString(CultureInfo.InvariantCulture) + "%";
        }

        /// <summary>Filters non-positive/duplicate rates, sorts ascending and guarantees the 1× entry.</summary>
        public static List<float> NormalizeRates(IEnumerable<float> input)
        {
            List<float> values = new List<float>();
            if (input != null)
            {
                foreach (float rate in input)
                {
                    if (float.IsNaN(rate) || float.IsInfinity(rate) || rate <= 0f)
                    {
                        continue;
                    }
                    bool duplicate = false;
                    for (int i = 0; i < values.Count; i++)
                    {
                        if (Mathf.Abs(values[i] - rate) < 1e-5f)
                        {
                            duplicate = true;
                            break;
                        }
                    }
                    if (!duplicate)
                    {
                        values.Add(rate);
                    }
                }
            }
            if (values.Count == 0)
            {
                values.AddRange(DefaultRates);
            }
            bool hasOne = false;
            for (int i = 0; i < values.Count; i++)
            {
                if (Mathf.Abs(values[i] - 1f) < 1e-5f)
                {
                    hasOne = true;
                    break;
                }
            }
            if (!hasOne)
            {
                values.Add(1f);
            }
            values.Sort();
            return values;
        }
    }

    /// <summary>
    /// URL-level live source detection with no playback library: streaming schemes
    /// (rtmp/rtsp/srt/udp/mms/webrtc) and adaptive-streaming extensions (m3u8/flv/ts/mpd/ism)
    /// mark a source as live. Query strings and fragments are ignored.
    /// </summary>
    public static class AetherVideoLiveDetector
    {
        public static readonly string[] StreamSchemes =
        {
            "rtmp", "rtmps", "rtmpe", "rtmpt", "rtmpte", "rtmpts",
            "rtsp", "rtsps", "rtp", "srt", "udp", "mms", "mmsh", "mmst", "webrtc",
        };

        public static readonly string[] StreamExtensions =
        {
            ".m3u8", ".flv", ".ts", ".mpd", ".rtmp", ".rtsp", ".ism", ".isml",
        };

        public static bool IsLiveUrl(string url)
        {
            return !string.IsNullOrEmpty(LiveUrlReason(url));
        }

        /// <summary>Returns "live-url-scheme", "live-url-extension" or an empty string.</summary>
        public static string LiveUrlReason(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return string.Empty;
            }
            string trimmed = url.Trim();
            string withoutQuery = trimmed;
            int query = withoutQuery.IndexOfAny(new[] { '?', '#' });
            if (query >= 0)
            {
                withoutQuery = withoutQuery.Substring(0, query);
            }
            int schemeIndex = withoutQuery.IndexOf("://", StringComparison.Ordinal);
            if (schemeIndex > 0)
            {
                string scheme = withoutQuery.Substring(0, schemeIndex).ToLowerInvariant();
                for (int i = 0; i < StreamSchemes.Length; i++)
                {
                    if (scheme == StreamSchemes[i])
                    {
                        return "live-url-scheme";
                    }
                }
            }
            int slash = withoutQuery.LastIndexOf('/');
            int dot = withoutQuery.LastIndexOf('.');
            if (dot > slash)
            {
                string extension = withoutQuery.Substring(dot).ToLowerInvariant();
                for (int i = 0; i < StreamExtensions.Length; i++)
                {
                    if (extension == StreamExtensions[i])
                    {
                        return "live-url-extension";
                    }
                }
            }
            return string.Empty;
        }
    }

    /// <summary>Default UI strings used by AetherVideoPlayer; hosts may override title/live labels.</summary>
    public static class AetherVideoMessages
    {
        public const string NoSource = "尚未设置视频来源。";
        public const string ModuleUnavailable = "未启用 UnityEngine.Video 模块，无法播放视频。";
        public const string InvalidClip = "SetVideoClip 需要 UnityEngine.Video.VideoClip 实例。";
        public const string PlaybackFailed = "视频播放失败，请重试。";
        public const string ErrorTitle = "播放失败";
        public const string Preparing = "正在准备…";
        public const string LiveNoDvr = "直播中 · 无回看";
        public const string Play = "播放";
        public const string Pause = "暂停";
        public const string Replay = "重新播放";
        public const string Mute = "静音";
        public const string Unmute = "取消静音";
        public const string Loop = "循环";
        public const string LoopOn = "循环：开";
        public const string Fullscreen = "全屏";
        public const string ExitFullscreen = "退出全屏";
        public const string Retry = "重试";
        public const string RateLiveHint = "直播中不可调整播放速度";
        public const string PlayerName = "视频播放器";
        public const string DefaultLiveLabel = "LIVE";
        public const string SourceClipExpected = "SetVideoClip expects a UnityEngine.Video.VideoClip instance.";
    }

    /// <summary>
    /// Explicit Unity/UI Toolkit capability notes for the media component set. They are
    /// recorded as code constants and verified by the Editor runner so the differences stay
    /// visible without editing the shared README.
    /// </summary>
    public static class AetherVideoLimitations
    {
        public const string BackdropBlurNote = AetherStyle.BackdropBlurFallbackNote;
        public const string ModuleNote =
            "UnityEngine.Video is a built-in Unity module (com.unity.modules.video). AetherVideoPlayer binds UnityEngine.Video.VideoPlayer by reflection when the module is enabled and reports an explicit error when it is missing instead of silently simulating playback.";
        public const string DvrNote =
            "UnityEngine.Video.VideoPlayer exposes no seekable DVR window, live-edge position or behind-live measurement; live mode disables progress seeking and playback-rate switching and shows a no-DVR status instead of faking a DVR window.";
        public const string LiveDetectionNote =
            "Live sources are detected from URL schemes and streaming extensions (.m3u8/.flv/.ts/.mpd/.rtmp/.rtsp) or a backend live flag, with live:auto/true/false and runtime SetLive(bool). No HLS/DASH/DRM player library is bundled.";
        public const string RenderTextureNote =
            "Video frames render into an owned RenderTexture displayed by a UI Toolkit Image; Dispose stops the backend, releases and destroys the RenderTexture and destroys the hidden VideoPlayer host object.";
        public const string FullscreenNote =
            "Fullscreen uses Screen.fullScreen or the host FullscreenHandler callback; UI Toolkit elements cannot enter native fullscreen on their own.";
        public const string SourceClipNote =
            "SetVideoClip accepts UnityEngine.Video.VideoClip as object so the assembly compiles when the Video module is not enabled; the value is assigned to VideoPlayer.clip when the module is available.";
        public const string SubtitleNote =
            "Subtitles, captions and multi-source fallback are not implemented; playback exposes video/audio, loop, volume, mute, rate and live UI only.";
        public const string ReentrancyNote =
            "Public mutations ignore reentrant calls from callbacks and no-op after Dispose; backend event handlers are detached before the backend is released.";
    }
}
