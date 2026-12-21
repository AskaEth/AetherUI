// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI.Tests
{
    /// <summary>
    /// Editor-only verification runner for the media component (AetherVideoPlayer and its
    /// backend seam/types). Uses the simulated backend for deterministic playback checks and
    /// verifies graceful behaviour when the built-in UnityEngine.Video module is absent.
    /// Invoke from Tuanjie/Unity batchmode:
    /// -executeMethod Aether.UI.Tests.AetherMediaTestRunner.Run
    /// </summary>
    public static class AetherMediaTestRunner
    {
        public static void Run()
        {
            AetherTestSuite.Run("media component", suite =>
            {
                TestTypesAndFormat(suite);
                TestLimitations(suite);
                TestDefaults(suite);
                TestTitlePosterAndVisuals(suite);
                TestThemeSurfaceAndContainer(suite);
                TestPlaybackFlow(suite);
                TestSeekAndEvents(suite);
                TestVolumeMuteRateLoop(suite);
                TestRateMenuAndFullscreen(suite);
                TestSourceAndClipSwitching(suite);
                TestRenderResolution(suite);
                TestErrorsAndRetry(suite);
                TestReentrancyAndDispose(suite);
                TestLiveMode(suite);
                TestBackendAvailability(suite);
            });
        }

        private static void TestTypesAndFormat(AetherTestSuite s)
        {
            s.EqualString("types.live.autoKey", AetherVideoLiveModes.Key(AetherVideoLiveMode.Auto), "auto");
            s.EqualString("types.live.trueKey", AetherVideoLiveModes.Key(AetherVideoLiveMode.True), "true");
            s.EqualString("types.live.falseKey", AetherVideoLiveModes.Key(AetherVideoLiveMode.False), "false");
            s.EqualBool("types.live.fromOn", AetherVideoLiveModes.FromKey("on") == AetherVideoLiveMode.True);
            s.EqualBool("types.live.fromLive", AetherVideoLiveModes.FromKey(" LIVE ") == AetherVideoLiveMode.True);
            s.EqualBool("types.live.fromOff", AetherVideoLiveModes.FromKey("off") == AetherVideoLiveMode.False);
            s.EqualBool("types.live.from0", AetherVideoLiveModes.FromKey("0") == AetherVideoLiveMode.False);
            s.EqualBool("types.live.fromNull", AetherVideoLiveModes.FromKey(null) == AetherVideoLiveMode.Auto);
            s.EqualBool("types.live.fromUnknown", AetherVideoLiveModes.FromKey("banana") == AetherVideoLiveMode.Auto);

            s.EqualString("format.time.zero", AetherVideoFormat.FormatTime(0.0), "00:00");
            s.EqualString("format.time.minutes", AetherVideoFormat.FormatTime(125.9), "02:05");
            s.EqualString("format.time.hour", AetherVideoFormat.FormatTime(3723.0), "1:02:03");
            s.EqualString("format.time.negative", AetherVideoFormat.FormatTime(-1.0), "--:--");
            s.EqualString("format.time.nan", AetherVideoFormat.FormatTime(double.NaN), "--:--");
            s.EqualString("format.time.infinity", AetherVideoFormat.FormatTime(double.PositiveInfinity), "--:--");
            s.EqualString("format.rate.one", AetherVideoFormat.FormatRate(1f), "1×");
            s.EqualString("format.rate.half", AetherVideoFormat.FormatRate(0.5f), "0.5×");
            s.EqualString("format.rate.quarter", AetherVideoFormat.FormatRate(1.25f), "1.25×");
            s.EqualString("format.rate.invalid", AetherVideoFormat.FormatRate(-2f), "1×");
            s.EqualString("format.volume.half", AetherVideoFormat.FormatVolume(0.5f), "50%");
            s.EqualString("format.volume.clamp", AetherVideoFormat.FormatVolume(3f), "100%");
            s.EqualString("format.volume.nan", AetherVideoFormat.FormatVolume(float.NaN), "0%");

            List<float> defaults = AetherVideoFormat.NormalizeRates(null);
            s.EqualInt("rates.default.count", defaults.Count, 6);
            s.EqualBool("rates.default.sorted", defaults[0] == 0.5f && defaults[1] == 0.75f && defaults[2] == 1f
                && defaults[3] == 1.25f && defaults[4] == 1.5f && defaults[5] == 2f);
            List<float> custom = AetherVideoFormat.NormalizeRates(new[] { 2f, -1f, 0f, float.NaN, 0.5f, 2f, 1.5f });
            s.EqualInt("rates.custom.count", custom.Count, 4);
            s.EqualBool("rates.custom.containsOne", custom.Contains(1f));
            s.EqualBool("rates.custom.sorted", custom[0] == 0.5f && custom[1] == 1f && custom[2] == 1.5f && custom[3] == 2f);
            List<float> empty = AetherVideoFormat.NormalizeRates(new[] { -1f, 0f });
            s.EqualInt("rates.emptyFallback.count", empty.Count, 6);

            s.EqualBool("live.url.m3u8", AetherVideoLiveDetector.IsLiveUrl("https://example.com/live/stream.m3u8"));
            s.EqualBool("live.url.m3u8Query", AetherVideoLiveDetector.IsLiveUrl("https://example.com/live/stream.m3u8?token=1#x"));
            s.EqualBool("live.url.m3u8Upper", AetherVideoLiveDetector.IsLiveUrl("HTTPS://EXAMPLE.COM/STREAM.M3U8"));
            s.EqualBool("live.url.flv", AetherVideoLiveDetector.IsLiveUrl("https://example.com/a.flv"));
            s.EqualBool("live.url.ts", AetherVideoLiveDetector.IsLiveUrl("https://example.com/segment.ts"));
            s.EqualBool("live.url.mpd", AetherVideoLiveDetector.IsLiveUrl("https://example.com/manifest.mpd"));
            s.EqualBool("live.url.rtmp", AetherVideoLiveDetector.IsLiveUrl("rtmp://example.com/app/key"));
            s.EqualBool("live.url.rtsp", AetherVideoLiveDetector.IsLiveUrl("rtsp://example.com/stream"));
            s.EqualBool("live.url.srt", AetherVideoLiveDetector.IsLiveUrl("srt://example.com:9000"));
            s.EqualBool("live.url.mp4NotLive", AetherVideoLiveDetector.IsLiveUrl("https://example.com/movie.mp4"), false);
            s.EqualBool("live.url.webmNotLive", AetherVideoLiveDetector.IsLiveUrl("https://example.com/movie.webm"), false);
            s.EqualBool("live.url.pageNotLive", AetherVideoLiveDetector.IsLiveUrl("https://example.com/live/watch"), false);
            s.EqualBool("live.url.emptyNotLive", AetherVideoLiveDetector.IsLiveUrl(""), false);
            s.EqualBool("live.url.nullNotLive", AetherVideoLiveDetector.IsLiveUrl(null), false);
            s.EqualString("live.url.m3u8Reason", AetherVideoLiveDetector.LiveUrlReason("https://x/a.m3u8"), "live-url-extension");
            s.EqualString("live.url.rtspReason", AetherVideoLiveDetector.LiveUrlReason("rtsp://x/a"), "live-url-scheme");
            s.EqualString("live.url.vodReason", AetherVideoLiveDetector.LiveUrlReason("https://x/a.mp4"), "");
        }

        private static void TestLimitations(AetherTestSuite s)
        {
            s.Check("limits.moduleNote", AetherVideoLimitations.ModuleNote.Contains("UnityEngine.Video")
                && AetherVideoLimitations.ModuleNote.Contains("reflection"));
            s.Check("limits.dvrNote", AetherVideoLimitations.DvrNote.Contains("DVR")
                && AetherVideoLimitations.DvrNote.Contains("VideoPlayer"));
            s.Check("limits.liveNote", AetherVideoLimitations.LiveDetectionNote.Contains("m3u8")
                && AetherVideoLimitations.LiveDetectionNote.Contains("No HLS/DASH/DRM"));
            s.Check("limits.renderTextureNote", AetherVideoLimitations.RenderTextureNote.Contains("RenderTexture")
                && AetherVideoLimitations.RenderTextureNote.Contains("Dispose"));
            s.Check("limits.fullscreenNote", AetherVideoLimitations.FullscreenNote.Contains("Screen.fullScreen"));
            s.Check("limits.clipNote", AetherVideoLimitations.SourceClipNote.Contains("SetVideoClip"));
            s.Check("limits.subtitleNote", AetherVideoLimitations.SubtitleNote.Contains("Subtitles"));
            s.Check("limits.reentrancyNote", AetherVideoLimitations.ReentrancyNote.Contains("Dispose"));
            s.Check("limits.blurNote", AetherVideoLimitations.BackdropBlurNote.Contains("backdrop blur"));
        }

        private static void TestDefaults(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherVideoPlayer player = new AetherVideoPlayer(light);
            try
            {
                s.EqualBool("default.containerOff", player.ContainerShellEnabled, false);
                s.EqualBool("default.surfaceShellOff", player.SurfaceShellVisible, false);
                s.Close("default.fillAlpha", player.AppliedFillColor.a, 0.0);
                s.EqualBool("default.washOff", player.SurfaceWash.WashEnabled, false);
                s.EqualInt("default.rootRadius", player.AppliedRadiusPx, 24);
                s.EqualInt("default.stageRadius", player.StageRadiusPx, 24);
                s.EqualInt("default.controlRadius", player.ControlBarRadiusPx, 12);
                s.EqualInt("default.liveBadgeRadius", player.LiveBadgeRadiusPx, 8);
                s.EqualInt("default.controlPadding", player.ControlBarPaddingPx, 10);
                s.EqualInt("default.controlGap", player.ControlBarGapPx, 6);
                s.EqualInt("default.transitionMs", player.EffectiveTransitionMs, 140);
                s.EqualBool("default.focusableOff", player.focusable, false);
                s.EqualString("default.role", player.AccessibleRole, "group");
                s.EqualString("default.accessibleName", player.AccessibleName, "视频播放器");
                s.EqualBool("default.notLive", player.IsLive, false);
                s.EqualBool("default.noDvr", player.HasDvrWindow, false);
                s.EqualBool("default.notPlaying", player.IsPlaying, false);
                s.EqualBool("default.notPrepared", player.IsPrepared, false);
                s.EqualBool("default.notPreparing", player.IsPreparing, false);
                s.EqualBool("default.notEnded", player.IsEnded, false);
                s.EqualBool("default.noError", player.HasError, false);
                s.EqualString("default.errorEmpty", player.Error, "");
                s.Close("default.time", player.CurrentTime, 0.0);
                s.Close("default.duration", player.Duration, 0.0);
                s.EqualBool("default.stateIdle", player.PlaybackState == AetherVideoPlaybackState.Idle);
                s.EqualString("default.sourceKindNone", player.SourceKind.ToString(), "None");
                s.EqualString("default.sourceUrlEmpty", player.SourceUrl, "");
                s.EqualBool("default.clipNull", player.VideoClip == null);
                s.EqualBool("default.rateMenuExists", player.RateMenu != null);
                s.EqualInt("default.rateMenuItems", player.RateMenu.ItemCount, 6);
                s.EqualString("default.rateMenuItem0", player.RateMenu.ItemLabel(0), "0.5×");
                s.EqualString("default.rateMenuItem2", player.RateMenu.ItemLabel(2), "1×");
                s.EqualBool("default.rateMenuClosed", player.RateMenu.IsOpen == false);
                s.EqualBool("default.rateMenuContainerIndependent", player.RateMenu.ContainerIndependent, true);
                s.EqualBool("default.backendSet", player.Backend != null, true);
                s.EqualString("default.backendName", player.BackendName, "unity-video");

                s.EqualBool("default.stageFocusable", player.StageElement.focusable, true);
                s.EqualInt("default.stageTabIndex", player.StageElement.tabIndex, 0);
                s.EqualBool("default.stagePicking", player.StageElement.pickingMode == PickingMode.Position);
                s.EqualBool("default.stageOverflowHidden", player.StageElement.style.overflow.value == Overflow.Hidden);
                s.Close("default.stageMinHeight", player.StageElement.style.minHeight.value.value, 220.0);
                s.EqualBool("default.stageRingInside", player.StageFocusRing.Placement == AetherFocusPlacement.Inside);
                s.EqualBool("default.stageRingIgnore", player.StageFocusRing.pickingMode == PickingMode.Ignore);
                s.EqualBool("default.stageRingMesh", player.StageFocusRing.HasMeshGenerator);
                s.EqualBool("default.stageRingHidden", player.StageFocusRing.FocusVisible == false);
                s.EqualBool("default.videoHidden", player.VideoVisible == false);
                s.EqualBool("default.videoImageHidden", player.VideoImage.style.display.value == DisplayStyle.None);
                s.EqualBool("default.posterVisible", player.PosterVisible == true);
                s.EqualBool("default.placeholderVisible", player.PosterPlaceholderElement.style.display.value == DisplayStyle.Flex);
                s.EqualBool("default.posterImageHidden", player.PosterImageElement.style.display.value == DisplayStyle.None);
                s.EqualBool("default.posterPlaceholderMesh", !player.BuildPlaceholderMesh(new Rect(0f, 0f, 320f, 180f)).IsEmpty);
                s.EqualBool("default.posterPlaceholderEmpty", player.BuildPlaceholderMesh(new Rect(0f, 0f, 0f, 0f)).IsEmpty);

                s.EqualBool("default.titleEmpty", player.Title == "");
                s.EqualBool("default.titleHidden", player.TitleLabel.style.display.value == DisplayStyle.None);
                s.EqualBool("default.topBarHidden", player.TopBarElement.style.display.value == DisplayStyle.None);
                s.EqualBool("default.liveBadgeHidden", player.LiveBadgeElement.style.display.value == DisplayStyle.None);
                s.EqualBool("default.liveStatusHidden", player.LiveStatusLabel.style.display.value == DisplayStyle.None);
                s.EqualString("default.liveLabel", player.LiveLabel, "LIVE");
                s.EqualString("default.liveStatusText", player.LiveStatusText, "直播中 · 无回看");

                s.EqualBool("default.centerVisible", player.CenterPlayButton.style.display.value == DisplayStyle.Flex);
                s.EqualInt("default.centerSize", AetherVideoCenterButton.ButtonSize, 64);
                s.EqualBool("default.centerFocusable", player.CenterPlayButton.focusable, true);
                s.EqualInt("default.centerRadius", player.CenterPlayButton.EffectiveRadiusPx, 32);
                s.EqualString("default.centerName", player.CenterPlayButton.AccessibleName, "播放");
                s.EqualBool("default.centerRingOutside", player.CenterPlayButton.FocusRing.Placement == AetherFocusPlacement.Outside);
                s.EqualBool("default.centerIconMesh", !player.CenterPlayButton.BuildIconMesh(new Rect(0f, 0f, 64f, 64f)).IsEmpty);
                s.EqualBool("default.centerReplayFaceOff", player.CenterPlayButton.IsReplayFace == false);
                player.CenterPlayButton.SetReplayFace(true);
                s.EqualBool("default.centerReplayFaceOn", player.CenterPlayButton.IsReplayFace == true);
                s.EqualString("default.centerReplayName", player.CenterPlayButton.AccessibleName, "重新播放");
                AetherMeshData replayMesh = player.CenterPlayButton.BuildIconMesh(new Rect(0f, 0f, 64f, 64f));
                s.EqualBool("default.centerReplayMesh", !replayMesh.IsEmpty);
                s.EqualBool("default.centerReplayMeshVerts", replayMesh.VertexCount > 20);
                player.CenterPlayButton.SetReplayFace(false);

                s.EqualBool("default.waitingHidden", player.WaitingElement.style.display.value == DisplayStyle.None);
                s.EqualString("default.waitingText", player.WaitingLabel.text, "正在准备…");
                s.EqualBool("default.waitingSpinner", player.WaitingSpinner != null);
                s.EqualBool("default.errorOverlayHidden", player.ErrorOverlayElement.style.display.value == DisplayStyle.None);
                s.EqualString("default.errorAlertTitle", player.ErrorAlert.Title, "播放失败");
                s.EqualBool("default.retryButton", player.RetryButton != null);
                s.EqualString("default.retryText", player.RetryButton.Text, "重试");

                s.EqualBool("default.controlBarVisible", player.ControlBarElement.style.display.value == DisplayStyle.Flex);
                s.Close("default.controlFillAlpha", player.ControlBarFillColor.a, 1.0);
                s.Check("default.controlFillTinted", player.ControlBarFillColor != light.Color(AetherColorRole.Surface));
                s.EqualBool("default.controlWashOn", player.ControlWash.WashEnabled, true);
                s.Check("default.stageColorOpaque", Mathf.Approximately(player.StageColor.a, 1f));
                s.EqualBool("default.seekTrack", player.SeekSlider.TrackElement != null);
                s.EqualInt("default.seekTrackChildren", player.SeekSlider.TrackElement.childCount, 2);
                s.EqualBool("default.seekBufferChild0", player.SeekSlider.TrackElement[0] == player.SeekBufferElement);
                s.EqualBool("default.seekBufferIgnore", player.SeekBufferElement.pickingMode == PickingMode.Ignore);
                s.EqualBool("default.seekDisabledNoSource", player.SeekSlider.enabledSelf == false);
                s.Close("default.seekDisabledOpacity", player.SeekSlider.style.opacity.value, 0.55f);
                s.EqualBool("default.seekRingMode", player.SeekSlider.FocusRing != null);
                s.EqualString("default.elapsedText", player.ElapsedLabel.text, "--:--");
                s.EqualString("default.totalText", player.TotalLabel.text, "--:--");
                s.EqualString("default.seekAccessibleName", player.SeekSlider.AccessibleName, "播放进度");
                s.Check("default.seekAccessibleDesc", player.SeekSlider.AccessibleDescription.Contains("时长未知"));

                s.EqualString("default.toggleText", player.ToggleButton.Text, "播放");
                s.EqualString("default.toggleAccessible", player.ToggleButton.AccessibleName, "播放");
                s.EqualString("default.muteText", player.MuteButton.Text, "静音");
                s.Close("default.volumeSliderValue", player.VolumeSlider.Value, 100.0);
                s.Close("default.volumeSliderMin", player.VolumeSlider.Min, 0.0);
                s.Close("default.volumeSliderMax", player.VolumeSlider.Max, 100.0);
                s.Close("default.volumeSliderStep", player.VolumeSlider.Step, 1.0);
                s.Close("default.volumeSliderStyleWidth", AetherTestSuite.LengthOf(player.VolumeSlider.style.width), 96.0);
                s.EqualString("default.volumeLabel", player.VolumeLabel.text, "100%");
                s.EqualString("default.rateButtonText", player.RateButton.Text, "1×");
                s.EqualBool("default.rateButtonEnabled", player.RateButton.enabledSelf, true);
                s.EqualString("default.loopText", player.LoopButton.Text, "循环");
                s.EqualString("default.loopAccessible", player.LoopButton.AccessibleName, "循环");
                s.EqualString("default.fullscreenText", player.FullscreenButton.Text, "全屏");
                s.EqualBool("default.fullscreenOff", player.IsFullscreen == false);
                s.Close("default.volume", player.Volume, 1.0);
                s.EqualBool("default.mutedOff", player.Muted == false);
                s.Close("default.rate", player.PlaybackRate, 1.0);
                s.EqualBool("default.loopOff", player.Loop == false);
                s.EqualInt("default.playbackRates", player.PlaybackRates.Count, 6);
                s.EqualBool("default.fullscreenHandlerNull", player.FullscreenHandler == null);
                s.EqualString("default.autoLiveMode", AetherVideoLiveModes.Key(player.LiveMode), "auto");
            }
            finally
            {
                player.Dispose();
            }
        }

        private static void TestTitlePosterAndVisuals(AetherTestSuite s)
        {
            AetherTheme dark = AetherTheme.Dark();
            AetherVideoPlayer player = new AetherVideoPlayer(dark);
            try
            {
                player.Title = "演示视频";
                s.EqualString("title.text", player.Title, "演示视频");
                s.EqualString("title.label", player.TitleLabel.text, "演示视频");
                s.EqualBool("title.visible", player.TitleLabel.style.display.value == DisplayStyle.Flex);
                s.EqualBool("title.topBarVisible", player.TopBarElement.style.display.value == DisplayStyle.Flex);
                s.EqualString("title.accessibleName", player.AccessibleName, "演示视频 · 视频播放器");
                player.SetTitle("第二个");
                s.EqualString("title.set", player.TitleLabel.text, "第二个");
                player.Title = "";
                s.EqualBool("title.hiddenAgain", player.TitleLabel.style.display.value == DisplayStyle.None);
                s.EqualBool("title.topBarHiddenAgain", player.TopBarElement.style.display.value == DisplayStyle.None);
                s.EqualString("title.accessibleReset", player.AccessibleName, "视频播放器");

                Texture2D texture = new Texture2D(4, 4);
                try
                {
                    player.SetPoster(texture);
                    s.EqualBool("poster.stored", player.PosterTexture == texture);
                    s.EqualBool("poster.imageVisible", player.PosterImageElement.style.display.value == DisplayStyle.Flex);
                    s.EqualBool("poster.placeholderHidden", player.PosterPlaceholderElement.style.display.value == DisplayStyle.None);
                    player.SetPoster(null);
                    s.EqualBool("poster.cleared", player.PosterTexture == null);
                    s.EqualBool("poster.imageHiddenAgain", player.PosterImageElement.style.display.value == DisplayStyle.None);
                    s.EqualBool("poster.placeholderShownAgain", player.PosterPlaceholderElement.style.display.value == DisplayStyle.Flex);
                }
                finally
                {
                    Object.DestroyImmediate(texture);
                }

                Rect rect = new Rect(0f, 0f, 320f, 180f);
                AetherMeshData mesh = player.BuildPlaceholderMesh(rect);
                s.Check("placeholder.vertices", mesh.VertexCount >= 16);
                bool inBounds = true;
                for (int i = 0; i < mesh.VertexCount; i++)
                {
                    Vector3 p = mesh.Vertices[i].position;
                    if (p.x < -1f || p.x > 321f || p.y < -1f || p.y > 181f)
                    {
                        inBounds = false;
                    }
                }
                s.EqualBool("placeholder.bounds", inBounds);

                bool focusShown = false;
                int focusChanges = 0;
                player.StageFocusRing.SetFocus(false, Color.white, false, Color.white, 24, false);
                player.SetShowStageFocusRing(true);
                focusShown = player.StageFocusRing.FocusVisible;
                focusChanges++;
                s.EqualBool("stage.focusRingShown", focusShown);
                s.EqualBool("stage.focusRingDisplay", player.StageFocusRing.style.display.value == DisplayStyle.Flex);
                s.EqualInt("stage.focusRingRadius", player.StageFocusRing.RadiusPx, 24);
                s.EqualInt("stage.focusRingChanges", focusChanges, 1);
                player.SetShowStageFocusRing(false);
                s.EqualBool("stage.focusRingHidden", player.StageFocusRing.FocusVisible == false);

                s.EqualBool("dark.stageColorNotSurface", player.StageColor != dark.Color(AetherColorRole.Surface));
                s.EqualInt("dark.effectiveRadius", player.EffectiveRadiusMode == AetherRadiusMode.Default ? 24 : 0, 24);
                s.Check("dark.stageColorOpaque", Mathf.Approximately(player.StageColor.a, 1f));
                s.Check("dark.placeholderColorOpaque", Mathf.Approximately(player.PlaceholderColor.a, 1f));
            }
            finally
            {
                player.Dispose();
            }
        }

        private static void TestThemeSurfaceAndContainer(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherTheme dark = AetherTheme.Dark();
            AetherVideoPlayer player = new AetherVideoPlayer(light);
            try
            {
                s.EqualBool("container.defaultOff", player.ContainerShellEnabled == false);
                s.Close("container.offFillAlpha", player.AppliedFillColor.a, 0.0);
                s.EqualBool("container.offWash", player.SurfaceWash.WashEnabled == false);
                player.SetContainerModeOverride(AetherContainerMode.On);
                s.EqualBool("container.on", player.ContainerShellEnabled == true);
                s.EqualBool("container.onVisible", player.SurfaceShellVisible == true);
                s.EqualRoleColorAlpha("container.onFill", player.AppliedFillColor, light, AetherColorRole.Surface, 1f);
                s.EqualBool("container.onWash", player.SurfaceWash.WashEnabled == true);
                s.EqualInt("container.radiusKept", player.AppliedRadiusPx, 24);
                s.Close("container.controlFillAlpha", player.ControlBarFillColor.a, 1.0);
                player.SetContainerModeOverride(AetherContainerMode.Off);
                s.Close("container.offAgain", player.AppliedFillColor.a, 0.0);
                s.EqualBool("container.offWashAgain", player.SurfaceWash.WashEnabled == false);

                AetherVideoPlayer themeOn = new AetherVideoPlayer(light.WithContainerMode(AetherContainerMode.On));
                try
                {
                    s.EqualBool("container.themeOn", themeOn.ContainerShellEnabled == true);
                    s.EqualBool("container.themeOnVisible", themeOn.SurfaceShellVisible == true);
                    themeOn.SetContainerModeOverride(AetherContainerMode.Off);
                    s.EqualBool("container.themeOn.localOff", themeOn.ContainerShellEnabled == false);
                    themeOn.ClearLocalOverrides();
                    s.EqualBool("container.themeOn.cleared", themeOn.ContainerShellEnabled == true);
                }
                finally
                {
                    themeOn.Dispose();
                }

                AetherVideoPlayer radiusPlayer = new AetherVideoPlayer(light.WithRadiusMode(AetherRadiusMode.Subtle));
                try
                {
                    s.EqualInt("radius.subtle.root", radiusPlayer.AppliedRadiusPx, 10);
                    s.EqualInt("radius.subtle.stage", radiusPlayer.StageRadiusPx, 10);
                    s.EqualInt("radius.subtle.control", radiusPlayer.ControlBarRadiusPx, 6);
                    s.EqualInt("radius.subtle.badge", radiusPlayer.LiveBadgeRadiusPx, 3);
                    s.Close("radius.subtle.buffer", radiusPlayer.SeekBufferElement.style.borderTopLeftRadius.value.value, 3.0);
                    radiusPlayer.SetRadiusModeOverride(AetherRadiusMode.None);
                    s.EqualInt("radius.none.root", radiusPlayer.AppliedRadiusPx, 0);
                    s.EqualInt("radius.none.stage", radiusPlayer.StageRadiusPx, 0);
                    s.EqualInt("radius.none.control", radiusPlayer.ControlBarRadiusPx, 0);
                    s.EqualInt("radius.none.badge", radiusPlayer.LiveBadgeRadiusPx, 0);
                    s.EqualInt("radius.none.centerStaysRound", radiusPlayer.CenterPlayButton.EffectiveRadiusPx, 32);
                }
                finally
                {
                    radiusPlayer.Dispose();
                }

                AetherVideoPlayer densityCompact = new AetherVideoPlayer(light.WithDensity(AetherDensity.Compact));
                AetherVideoPlayer densitySpacious = new AetherVideoPlayer(light.WithDensity(AetherDensity.Spacious));
                try
                {
                    s.EqualInt("density.compact.padding", densityCompact.ControlBarPaddingPx, 8);
                    s.EqualInt("density.compact.gap", densityCompact.ControlBarGapPx, 4);
                    s.EqualInt("density.compact.controlHeight", densityCompact.ControlHeight, 36);
                    s.Close("density.compact.controlPaddingStyle", densityCompact.ControlBarElement.style.paddingLeft.value.value, 8.0);
                    s.Close("density.compact.toggleMargin", densityCompact.ToggleButton.style.marginRight.value.value, 4.0);
                    s.EqualInt("density.spacious.padding", densitySpacious.ControlBarPaddingPx, 14);
                    s.EqualInt("density.spacious.gap", densitySpacious.ControlBarGapPx, 8);
                    s.EqualInt("density.spacious.controlHeight", densitySpacious.ControlHeight, 44);
                    s.Close("density.spacious.controlPaddingStyle", densitySpacious.ControlBarElement.style.paddingLeft.value.value, 14.0);
                    s.Close("density.spacious.toggleMargin", densitySpacious.ToggleButton.style.marginRight.value.value, 8.0);
                }
                finally
                {
                    densityCompact.Dispose();
                    densitySpacious.Dispose();
                }

                AetherVideoPlayer palettePlayer = new AetherVideoPlayer(light.WithPalette(AetherPaletteName.Ice));
                try
                {
                    s.EqualBool("palette.ice.theme", palettePlayer.Theme.PaletteName == AetherPaletteName.Ice);
                    s.EqualRoleColor("palette.ice.centerFill", palettePlayer.CenterPlayButton.FillColor, palettePlayer.Theme, AetherColorRole.Primary);
                    s.EqualColor("palette.ice.bufferPrimary", palettePlayer.SeekBufferColor, AetherColor.ToHex(palettePlayer.Theme.Color(AetherColorRole.Primary)));
                    palettePlayer.SetColorOverride(AetherColorRole.Primary, "#123456");
                    s.EqualColorAlpha("palette.localPrimaryBuffer", palettePlayer.SeekBufferColor, "#123456", 0.35f, 0.01f);
                }
                finally
                {
                    palettePlayer.Dispose();
                }

                AetherTheme blurTheme = light.WithBackdropBlurAvailable(true);
                AetherVideoPlayer blurPlayer = new AetherVideoPlayer(blurTheme);
                try
                {
                    s.EqualBool("blur.fallbackActive", blurPlayer.BackdropBlurFallbackActive == true);
                    s.EqualString("blur.fallbackReason", blurPlayer.SurfaceApplication.FallbackReason, "ui-toolkit-no-backdrop-blur");
                    s.Close("blur.appliedRadius", blurPlayer.AppliedBlurRadius, 0.0);
                    s.EqualInt("blur.translucent", blurPlayer.SurfaceApplication.Translucent ? 1 : 0, 1);
                    s.Check("blur.controlFillTranslucent", blurPlayer.ControlBarFillColor.a < 0.999f);
                    s.Check("blur.glassTextLight", blurPlayer.GlassTextColor != light.Color(AetherColorRole.Text));
                    s.Check("blur.liveBadgeFillTranslucent", blurPlayer.LiveBadgeFillColor.a < 0.999f);
                }
                finally
                {
                    blurPlayer.Dispose();
                }

                AetherVideoPlayer reducedTransparency = new AetherVideoPlayer(light.WithBackdropBlurAvailable(true).WithReducedTransparency(true));
                try
                {
                    s.EqualString("reducedTransparency.reason", reducedTransparency.SurfaceApplication.FallbackReason, "reduced-transparency");
                    s.Close("reducedTransparency.controlFillAlpha", reducedTransparency.ControlBarFillColor.a, 1.0);
                    s.Close("reducedTransparency.liveBadgeAlpha", reducedTransparency.LiveBadgeFillColor.a, 1.0);
                    s.Close("reducedTransparency.seekBufferAlpha", reducedTransparency.SeekBufferColor.a, 0.35f, 0.01f);
                }
                finally
                {
                    reducedTransparency.Dispose();
                }

                AetherVideoPlayer highContrast = new AetherVideoPlayer(light.WithHighContrast(true).WithBackdropBlurAvailable(true));
                try
                {
                    s.EqualBool("highContrast.fallback", highContrast.SurfaceApplication.Resolution.HighContrastFallback == true);
                    s.EqualBool("highContrast.highContrast", highContrast.HighContrast == true);
                    s.EqualBool("highContrast.controlWashOff", highContrast.ControlWash.WashEnabled == false);
                    s.Close("highContrast.controlFillAlpha", highContrast.ControlBarFillColor.a, 1.0);
                    s.EqualRoleColorAlpha("highContrast.controlFill", highContrast.ControlBarFillColor, highContrast.Theme, AetherColorRole.Surface, 1f);
                    highContrast.SetShowStageFocusRing(true);
                    s.EqualBool("highContrast.focusRingHigh", highContrast.StageFocusRing.HighContrast == true);
                    s.Close("highContrast.focusStroke", highContrast.StageFocusRing.StrokeWidth, 3.0);
                    highContrast.SetShowStageFocusRing(false);
                }
                finally
                {
                    highContrast.Dispose();
                }

                AetherVideoPlayer reducedMotion = new AetherVideoPlayer(light.WithReducedMotion(true));
                try
                {
                    s.EqualBool("reducedMotion.flag", reducedMotion.ReducedMotion == true);
                    s.EqualInt("reducedMotion.transitionMs", reducedMotion.EffectiveTransitionMs, 0);
                    s.Close("reducedMotion.pressScale", reducedMotion.PressScale, 1.0);
                    s.Close("reducedMotion.centerPressScale", reducedMotion.CenterPlayButton.PressScale, 1.0);
                    reducedMotion.CenterPlayButton.SetPressed(true);
                    s.Close("reducedMotion.centerScaleStyle", reducedMotion.CenterPlayButton.style.scale.value.value.x, 1.0);
                    reducedMotion.CenterPlayButton.SetPressed(false);
                    s.Close("reducedMotion.spinnerAngle", reducedMotion.WaitingSpinner.Angle, 0.0);
                }
                finally
                {
                    reducedMotion.Dispose();
                }

                player.SetTheme(dark);
                s.EqualBool("theme.darkApplied", player.Theme == dark);
                s.EqualBool("theme.seekUpdated", player.SeekSlider.Theme == dark);
                s.EqualBool("theme.volumeUpdated", player.VolumeSlider.Theme == dark);
                s.EqualBool("theme.toggleUpdated", player.ToggleButton.Theme == dark);
                s.EqualBool("theme.menuUpdated", player.RateMenu.Theme == dark);
                s.EqualBool("theme.alertUpdated", player.ErrorAlert.Theme == dark);
                s.EqualBool("theme.spinnerUpdated", player.WaitingSpinner.Theme == dark);
                s.EqualBool("theme.centerUpdated", player.CenterPlayButton.Theme == dark);
                s.Close("theme.darkControlFillAlpha", player.ControlBarFillColor.a, 1.0);
                s.Close("theme.darkMutedLabel", player.MutedLabelColor.r, dark.Color(AetherColorRole.Muted).r, 0.01f);

                player.SetContainerModeOverride(null);
                AetherOverrides overrides = new AetherOverrides().WithSurfaceMode(AetherSurfaceMode.Solid).WithContainerMode(AetherContainerMode.On);
                player.SetOverrides(overrides);
                s.EqualBool("overrides.container", player.ContainerShellEnabled == true);
                s.EqualBool("overrides.surfaceSolid", player.ResolvedSurface.SurfaceMode == AetherSurfaceMode.Solid);
                s.EqualBool("overrides.controlFillVisible", player.SurfaceShellVisible == true);
                player.ClearLocalOverrides();
                s.EqualBool("overrides.cleared", player.ContainerShellEnabled == false);

                player.SetEnabled(false);
                s.Close("disabled.opacity", player.style.opacity.value, 0.55f);
                bool playedWhileDisabled = player.Play();
                s.EqualBool("disabled.playBlocked", playedWhileDisabled, false);
                player.SetEnabled(true);
                s.Close("disabled.reenabledOpacity", player.style.opacity.value, 1.0f);
                s.EqualString("disabled.disabledOpacityConstant", AetherStyle.DisabledOpacity.ToString("0.##"), "0.55");
            }
            finally
            {
                player.Dispose();
            }
        }

        private static void TestPlaybackFlow(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherVideoPlayer player = new AetherVideoPlayer(light);
            AetherSimulatedVideoBackend sim = new AetherSimulatedVideoBackend();
            try
            {
                player.SetBackend(sim);
                s.EqualBool("playback.backendAvailable", player.BackendAvailable == true);
                s.EqualString("playback.backendName", player.BackendName, "simulated");
                s.EqualBool("playback.setSourceOk", player.SetSource("https://example.com/demo.mp4") == true);
                s.EqualString("playback.sourceKind", player.SourceKind.ToString(), "Url");
                s.EqualString("playback.sourceUrl", player.SourceUrl, "https://example.com/demo.mp4");
                s.EqualBool("playback.simUrl", sim.SourceUrl == "https://example.com/demo.mp4");
                s.EqualBool("playback.notPrepared", player.IsPrepared == false);
                sim.SetDuration(125.0);

                int preparedEvents = 0;
                player.Prepared += () => preparedEvents++;
                int playEvents = 0;
                bool lastPlayEvent = false;
                player.PlaybackChanged += playing =>
                {
                    playEvents++;
                    lastPlayEvent = playing;
                };
                player.Title = "示例";

                s.EqualBool("playback.prepareOk", player.Prepare() == true);
                s.EqualBool("playback.preparing", player.IsPreparing == true);
                s.EqualBool("playback.notPreparedYet", player.IsPrepared == false);
                s.EqualBool("playback.statePreparing", player.PlaybackState == AetherVideoPlaybackState.Preparing);
                s.EqualBool("playback.waitingVisible", player.WaitingElement.style.display.value == DisplayStyle.Flex);
                s.EqualBool("playback.centerHiddenPreparing", player.CenterPlayButton.style.display.value == DisplayStyle.None);
                s.EqualBool("playback.simPreparing", sim.IsPreparing == true);
                s.EqualInt("playback.preparedEvents0", preparedEvents, 0);

                sim.CompletePreparation();
                s.EqualBool("playback.prepared", player.IsPrepared == true);
                s.EqualBool("playback.preparingFalse", player.IsPreparing == false);
                s.EqualBool("playback.statePaused", player.PlaybackState == AetherVideoPlaybackState.Paused);
                s.EqualInt("playback.preparedEvents1", preparedEvents, 1);
                s.EqualBool("playback.waitingHidden", player.WaitingElement.style.display.value == DisplayStyle.None);
                s.Close("playback.duration", player.Duration, 125.0);
                s.Close("playback.buffered", player.BufferedEnd, 125.0);
                s.EqualString("playback.totalText", player.TotalLabel.text, "02:05");
                s.EqualString("playback.elapsedText", player.ElapsedLabel.text, "00:00");
                s.EqualBool("playback.seekEnabled", player.SeekSlider.enabledSelf == true);
                s.Close("playback.seekMax", player.SeekSlider.Max, 125.0);
                s.EqualBool("playback.centerVisible", player.CenterPlayButton.style.display.value == DisplayStyle.Flex);
                s.EqualBool("playback.videoVisible", player.VideoVisible == true);
                s.EqualBool("playback.videoImageShown", player.VideoImage.style.display.value == DisplayStyle.Flex);
                s.EqualBool("playback.posterHidden", player.PosterVisible == false);
                s.EqualBool("playback.renderTextureCreated", player.RenderTexture != null);
                s.EqualBool("playback.videoImageAssigned", player.VideoImage.image == player.RenderTexture);
                s.EqualBool("playback.simTargetAssigned", sim.TargetTexture == player.RenderTexture);
                s.Close("playback.bufferWidth", AetherTestSuite.PercentOf(player.SeekBufferElement.style.width), 100.0, 0.5);

                s.EqualBool("playback.playOk", player.Play() == true);
                s.EqualBool("playback.playing", player.IsPlaying == true);
                s.EqualBool("playback.simPlaying", sim.IsPlaying == true);
                s.EqualBool("playback.statePlaying", player.PlaybackState == AetherVideoPlaybackState.Playing);
                s.EqualInt("playback.playEvents1", playEvents, 1);
                s.EqualBool("playback.lastPlayEventTrue", lastPlayEvent == true);
                s.EqualString("playback.toggleTextPause", player.ToggleButton.Text, "暂停");
                s.EqualBool("playback.centerHiddenPlaying", player.CenterPlayButton.style.display.value == DisplayStyle.None);
                s.Check("playback.accessiblePlaying", player.AccessibleDescription.StartsWith("正在播放"));

                s.EqualBool("playback.pauseOk", player.Pause() == true);
                s.EqualBool("playback.paused", player.IsPlaying == false);
                s.EqualBool("playback.simPaused", sim.IsPlaying == false);
                s.EqualInt("playback.playEvents2", playEvents, 2);
                s.EqualBool("playback.lastPlayEventFalse", lastPlayEvent == false);
                s.EqualString("playback.toggleTextPlay", player.ToggleButton.Text, "播放");
                s.EqualBool("playback.centerVisiblePaused", player.CenterPlayButton.style.display.value == DisplayStyle.Flex);

                s.EqualBool("playback.togglePlay", player.Toggle() == true);
                s.EqualBool("playback.togglePlaying", player.IsPlaying == true);
                s.EqualBool("playback.togglePause", player.Toggle() == true);
                s.EqualBool("playback.togglePaused", player.IsPlaying == false);
                s.EqualInt("playback.playEvents4", playEvents, 4);

                // Clicking controls through their public API wires to the player.
                player.ToggleButton.PerformClick();
                s.EqualBool("playback.buttonToggle", player.IsPlaying == true);
                player.ToggleButton.PerformClick();
                s.EqualBool("playback.buttonToggleBack", player.IsPlaying == false);
                player.CenterPlayButton.PerformClick();
                s.EqualBool("playback.centerClick", player.IsPlaying == true);
                player.CenterPlayButton.PerformClick();
                s.EqualBool("playback.centerClickPlayingTogglesPause", player.IsPlaying == false);

                s.EqualBool("playback.stopOk", player.Stop() == true);
                s.EqualBool("playback.stopPaused", player.IsPlaying, false);
                s.Close("playback.stopTime", player.CurrentTime, 0.0);
                s.Close("playback.simStopTime", sim.CurrentTime, 0.0);
                s.EqualString("playback.stopElapsed", player.ElapsedLabel.text, "00:00");
                s.Check("playback.stopAccessible", player.AccessibleDescription.Length > 0);
            }
            finally
            {
                player.Dispose();
            }
        }

        private static void TestSeekAndEvents(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherVideoPlayer player = new AetherVideoPlayer(light);
            AetherSimulatedVideoBackend sim = new AetherSimulatedVideoBackend();
            try
            {
                player.SetBackend(sim);
                sim.AutoPrepare = true;
                player.SetSource("https://example.com/vod.mp4");
                sim.SetDuration(100.0);
                player.Prepare();
                s.EqualBool("seek.prepared", player.IsPrepared == true);
                s.Close("seek.duration", player.Duration, 100.0);

                int timeEvents = 0;
                double lastTime = -1.0;
                int seekEvents = 0;
                double lastSeek = -1.0;
                player.TimeChanged += value =>
                {
                    timeEvents++;
                    lastTime = value;
                };
                player.SeekCompleted += value =>
                {
                    seekEvents++;
                    lastSeek = value;
                };

                s.EqualBool("seek.to10", player.Seek(10.5) == true);
                s.Close("seek.time10", player.CurrentTime, 10.5);
                s.Close("seek.simTime10", sim.CurrentTime, 10.5);
                s.EqualInt("seek.timeEvents1", timeEvents, 1);
                s.Close("seek.lastTime10", lastTime, 10.5);
                s.EqualInt("seek.seekEvents1", seekEvents, 1);
                s.Close("seek.lastSeek10", lastSeek, 10.5);
                s.EqualString("seek.elapsed10", player.ElapsedLabel.text, "00:10");
                s.Close("seek.sliderValue10", player.SeekSlider.Value, 10.5);

                s.EqualBool("seek.negativeClamp", player.Seek(-25.0) == true);
                s.Close("seek.timeZero", player.CurrentTime, 0.0);
                s.EqualString("seek.elapsedZero", player.ElapsedLabel.text, "00:00");

                s.EqualBool("seek.overClamp", player.Seek(9999.0) == true);
                s.Close("seek.timeEnd", player.CurrentTime, 100.0);
                s.EqualString("seek.elapsedEnd", player.ElapsedLabel.text, "01:40");
                s.Close("seek.sliderEnd", player.SeekSlider.Value, 100.0);

                int timeEventsBeforeInvalid = timeEvents;
                s.EqualBool("seek.nanRejected", player.Seek(double.NaN) == false);
                s.EqualBool("seek.infRejected", player.Seek(double.PositiveInfinity) == false);
                s.EqualInt("seek.invalidNoEvents", timeEvents, timeEventsBeforeInvalid);
                s.Close("seek.timeUnchanged", player.CurrentTime, 100.0);

                s.EqualBool("seek.backTo20", player.Seek(20.0) == true);
                s.EqualBool("seek.seekByPlus5", player.SeekBy(5.0) == true);
                s.Close("seek.time25", player.CurrentTime, 25.0);
                s.EqualBool("seek.seekByMinus50", player.SeekBy(-50.0) == true);
                s.Close("seek.timeZero2", player.CurrentTime, 0.0);
                s.EqualBool("seek.nanDelta", player.SeekBy(double.NaN) == false);

                // Keyboard seeking.
                s.EqualBool("seek.keyRight", player.HandleKeyDown(KeyCode.RightArrow) == true);
                s.Close("seek.keyRightTime", player.CurrentTime, 5.0);
                s.EqualBool("seek.keyLeft", player.HandleKeyDown(KeyCode.LeftArrow) == true);
                s.Close("seek.keyLeftTime", player.CurrentTime, 0.0);
                s.EqualBool("seek.keyEnd", player.HandleKeyDown(KeyCode.End) == true);
                s.Close("seek.keyEndTime", player.CurrentTime, 100.0);
                s.EqualBool("seek.keyHome", player.HandleKeyDown(KeyCode.Home) == true);
                s.Close("seek.keyHomeTime", player.CurrentTime, 0.0);
                s.EqualBool("seek.keyUnknown", player.HandleKeyDown(KeyCode.Z) == false);

                // Time updates while playing and loop point end (non-loop).
                int loopEvents = 0;
                player.LoopPointReached += () => loopEvents++;
                player.Play();
                sim.Advance(3.5);
                player.Sync();
                s.Close("seek.advancedTime", player.CurrentTime, 3.5);
                s.EqualString("seek.advancedElapsed", player.ElapsedLabel.text, "00:03");
                s.Check("seek.advancedTimeEvent", timeEvents > 3);
                s.Close("seek.advancedSlider", player.SeekSlider.Value, 3.5);

                int playEvents = 0;
                bool lastPlay = true;
                player.PlaybackChanged += value =>
                {
                    playEvents++;
                    lastPlay = value;
                };
                sim.SetBufferedEnd(50.0);
                player.Sync();
                s.Close("seek.bufferHalf", AetherTestSuite.PercentOf(player.SeekBufferElement.style.width), 50.0, 0.5);

                sim.Advance(100.0);
                s.EqualInt("seek.loopEvents1", loopEvents, 1);
                s.EqualBool("seek.ended", player.IsEnded == true);
                s.EqualBool("seek.notPlayingAtEnd", player.IsPlaying == false);
                s.EqualBool("seek.stateEnded", player.PlaybackState == AetherVideoPlaybackState.Ended);
                s.EqualInt("seek.playEventsEnded", playEvents, 1);
                s.EqualBool("seek.lastPlayFalse", lastPlay == false);
                s.Close("seek.timeAtEnd", player.CurrentTime, 100.0);
                s.EqualString("seek.toggleReplay", player.ToggleButton.Text, "重新播放");
                s.EqualBool("seek.centerReplayFace", player.CenterPlayButton.IsReplayFace == true);
                s.Check("seek.accessibleEnded", player.AccessibleDescription.StartsWith("播放结束"));

                // Replay restarts from 0.
                s.EqualBool("seek.replayPlay", player.Play() == true);
                s.Close("seek.replayTimeZero", player.CurrentTime, 0.0);
                s.EqualBool("seek.replayPlaying", player.IsPlaying == true);
                s.EqualBool("seek.replayFaceCleared", player.CenterPlayButton.IsReplayFace == false);

                // Loop enabled wraps time and fires loop point while staying playing.
                s.EqualBool("seek.setLoop", player.SetLoop(true) == true);
                s.EqualBool("seek.simLoop", sim.Loop == true);
                int loopBefore = loopEvents;
                double current = player.CurrentTime;
                sim.Advance(105.0);
                s.EqualInt("seek.loopFired", loopEvents, loopBefore + 1);
                s.EqualBool("seek.loopStillPlaying", player.IsPlaying == true);
                s.Check("seek.loopWrapped", player.CurrentTime < 10.0 && current >= 0.0);
                s.EqualBool("seek.loopNotEnded", player.IsEnded == false);

                // Drag preview: SetDragging + SetValue does not seek until commit.
                double beforeDrag = player.CurrentTime;
                player.SeekSlider.SetDragging(true);
                player.SeekSlider.SetValue(40.0, false);
                s.Close("seek.dragNoSeekYet", player.CurrentTime, beforeDrag);
                s.EqualString("seek.dragPreviewLabel", player.ElapsedLabel.text, "00:40");
                player.SeekSlider.SetDragging(false);
                s.EqualBool("seek.dragCommit", player.CommitSeekPreview() == true);
                s.Close("seek.dragCommitted", player.CurrentTime, 40.0);
                s.Close("seek.simDragCommitted", sim.CurrentTime, 40.0);
                s.EqualBool("seek.dragCommitAgainFalse", player.CommitSeekPreview() == false);

                // Clicking slider (not dragging) seeks directly.
                player.SeekSlider.SetValue(60.0, false);
                s.Close("seek.sliderClickSeek", player.CurrentTime, 60.0);
                s.Close("seek.sliderClickTime", player.SeekSlider.Value, 60.0);

                // Sync detects drag end too.
                player.SeekSlider.SetDragging(true);
                player.SeekSlider.SetValue(70.0, false);
                player.SeekSlider.SetDragging(false);
                player.Sync();
                s.Close("seek.syncDragCommit", player.CurrentTime, 70.0);
            }
            finally
            {
                player.Dispose();
            }
        }

        private static void TestVolumeMuteRateLoop(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherVideoPlayer player = new AetherVideoPlayer(light);
            AetherSimulatedVideoBackend sim = new AetherSimulatedVideoBackend();
            try
            {
                player.SetBackend(sim);
                int volumeEvents = 0;
                float lastVolume = -1f;
                player.VolumeChanged += value =>
                {
                    volumeEvents++;
                    lastVolume = value;
                };
                player.SetVolume(0.5f);
                s.Close("volume.half", player.Volume, 0.5f);
                s.Close("volume.simHalf", sim.Volume, 0.5f);
                s.EqualInt("volume.events1", volumeEvents, 1);
                s.Close("volume.last", lastVolume, 0.5f);
                s.EqualString("volume.label", player.VolumeLabel.text, "50%");
                s.Close("volume.slider", player.VolumeSlider.Value, 50.0);
                s.Check("volume.sliderAccessible", player.VolumeSlider.AccessibleDescription.StartsWith("50%"));
                player.SetVolume(0.5f);
                s.EqualInt("volume.sameNoEvent", volumeEvents, 1);
                player.SetVolume(-1f);
                s.Close("volume.clampLow", player.Volume, 0.0f);
                s.EqualString("volume.labelZero", player.VolumeLabel.text, "0%");
                player.SetVolume(2f);
                s.Close("volume.clampHigh", player.Volume, 1.0f);
                s.EqualString("volume.labelFull", player.VolumeLabel.text, "100%");
                int eventsBeforeNaN = volumeEvents;
                player.SetVolume(float.NaN);
                s.EqualInt("volume.nanIgnored", volumeEvents, eventsBeforeNaN);
                s.Close("volume.nanKept", player.Volume, 1.0f);

                // Volume slider interaction routes to the player.
                player.VolumeSlider.SetValue(25.0, false);
                s.Close("volume.sliderRoutes", player.Volume, 0.25f);
                s.Close("volume.simSlider", sim.Volume, 0.25f);
                s.EqualString("volume.sliderLabel", player.VolumeLabel.text, "25%");

                int muteEvents = 0;
                bool lastMuted = false;
                player.MutedChanged += muted =>
                {
                    muteEvents++;
                    lastMuted = muted;
                };
                s.EqualBool("mute.setTrue", player.SetMuted(true) == true);
                s.EqualBool("mute.muted", player.Muted == true);
                s.EqualBool("mute.simMuted", sim.Muted == true);
                s.EqualInt("mute.events1", muteEvents, 1);
                s.EqualBool("mute.lastTrue", lastMuted == true);
                s.EqualString("mute.buttonUnmute", player.MuteButton.Text, "取消静音");
                s.Check("mute.accessible", player.VolumeSlider.AccessibleDescription.Contains("已静音"));
                s.EqualBool("mute.sameNoEvent", player.SetMuted(true) == true);
                s.EqualInt("mute.sameEvents", muteEvents, 1);
                s.EqualBool("mute.toggleUnmute", player.ToggleMute() == false);
                s.EqualBool("mute.unmuted", player.Muted == false);
                s.EqualInt("mute.events2", muteEvents, 2);
                s.EqualString("mute.buttonMute", player.MuteButton.Text, "静音");
                player.MuteButton.PerformClick();
                s.EqualBool("mute.buttonClick", player.Muted == true);
                player.MuteButton.PerformClick();
                s.EqualBool("mute.buttonClickBack", player.Muted == false);
                player.SetVolume(0f);
                player.ToggleMute();
                s.Close("mute.zeroVolumeRestores", player.Volume, 0.5f);
                s.EqualBool("mute.zeroVolumeUnmuted", player.Muted == false);

                int rateEvents = 0;
                float lastRate = 0f;
                player.RateChanged += rate =>
                {
                    rateEvents++;
                    lastRate = rate;
                };
                player.SetPlaybackRate(1.5f);
                s.Close("rate.oneFive", player.PlaybackRate, 1.5f);
                s.Close("rate.sim", sim.PlaybackRate, 1.5f);
                s.EqualInt("rate.events1", rateEvents, 1);
                s.Close("rate.last", lastRate, 1.5f);
                s.EqualString("rate.buttonText", player.RateButton.Text, "1.5×");
                s.EqualInt("rate.menuSelected", player.RateMenu.SelectedIndex, 4);
                s.EqualString("rate.menuSelectedLabel", player.RateMenu.SelectedLabel, "1.5×");
                int eventsBeforeInvalidRate = rateEvents;
                player.SetPlaybackRate(0f);
                player.SetPlaybackRate(-1f);
                player.SetPlaybackRate(float.NaN);
                player.SetPlaybackRate(float.PositiveInfinity);
                s.EqualInt("rate.invalidIgnored", rateEvents, eventsBeforeInvalidRate);
                s.Close("rate.kept", player.PlaybackRate, 1.5f);
                player.SetPlaybackRate(100f);
                s.Close("rate.clampedHigh", player.PlaybackRate, 10f);
                player.SetPlaybackRate(0.01f);
                s.Close("rate.clampedLow", player.PlaybackRate, 0.1f);
                player.SetPlaybackRate(1f);
                s.Close("rate.one", player.PlaybackRate, 1f);
                s.EqualString("rate.oneText", player.RateButton.Text, "1×");

                int loopEvents = 0;
                bool lastLoop = false;
                player.LoopChanged += value =>
                {
                    loopEvents++;
                    lastLoop = value;
                };
                s.EqualBool("loop.setTrue", player.SetLoop(true) == true);
                s.EqualBool("loop.loop", player.Loop == true);
                s.EqualBool("loop.simLoop", sim.Loop == true);
                s.EqualInt("loop.events1", loopEvents, 1);
                s.EqualBool("loop.lastTrue", lastLoop == true);
                s.EqualString("loop.buttonOn", player.LoopButton.Text, "循环：开");
                s.Check("loop.accessibleOn", player.LoopButton.AccessibleDescription.Contains("已开启"));
                s.EqualBool("loop.sameNoEvent", player.SetLoop(true) == true);
                s.EqualInt("loop.sameEvents", loopEvents, 1);
                s.EqualBool("loop.toggleOff", player.ToggleLoop() == false);
                s.EqualBool("loop.loopOff", player.Loop == false);
                s.EqualString("loop.buttonOff", player.LoopButton.Text, "循环");
                s.EqualInt("loop.events2", loopEvents, 2);
                s.EqualBool("loop.lastFalse", lastLoop == false);
                player.LoopButton.PerformClick();
                s.EqualBool("loop.buttonClick", player.Loop == true);
                player.LoopButton.PerformClick();
                s.EqualBool("loop.buttonClickBack", player.Loop == false);

                // Keyboard volume/mute.
                player.SetVolume(0.5f);
                player.SetMuted(false);
                s.EqualBool("keys.up", player.HandleKeyDown(KeyCode.UpArrow) == true);
                s.Close("keys.upVolume", player.Volume, 0.55f, 0.001f);
                s.EqualBool("keys.down", player.HandleKeyDown(KeyCode.DownArrow) == true);
                s.Close("keys.downVolume", player.Volume, 0.5f, 0.001f);
                player.SetVolume(0f);
                player.HandleKeyDown(KeyCode.UpArrow);
                s.Close("keys.upUnmutes", player.Volume, 0.05f, 0.001f);
                s.EqualBool("keys.muteM", player.HandleKeyDown(KeyCode.M) == true);
                s.EqualBool("keys.muted", player.Muted == true);
            }
            finally
            {
                player.Dispose();
            }
        }

        private static void TestRateMenuAndFullscreen(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherVideoPlayer player = new AetherVideoPlayer(light);
            AetherSimulatedVideoBackend sim = new AetherSimulatedVideoBackend();
            try
            {
                player.SetBackend(sim);
                player.SetSource("https://example.com/movie.mp4");
                sim.SetDuration(60.0);
                sim.AutoPrepare = true;
                player.Prepare();

                player.RateButton.PerformClick();
                s.EqualBool("menu.open", player.RateMenu.IsOpen == true);
                s.EqualBool("menu.toggleClose", player.ToggleRateMenu() == false);
                s.EqualBool("menu.closed", player.RateMenu.IsOpen == false);
                s.EqualBool("menu.toggleOpen", player.ToggleRateMenu() == true);
                s.EqualBool("menu.opened", player.RateMenu.IsOpen == true);
                s.EqualBool("menu.activateItem", player.RateMenu.Activate(5) == true);
                s.Close("menu.activatedRate", player.PlaybackRate, 2f);
                s.EqualString("menu.activatedLabel", player.RateButton.Text, "2×");
                s.EqualBool("menu.closedAfterActivate", player.RateMenu.IsOpen == false);
                s.EqualBool("menu.open2", player.OpenRateMenu() == true);
                s.EqualBool("menu.escapeCloses", player.HandleKeyDown(KeyCode.Escape) == true);
                s.EqualBool("menu.closedByEscape", player.RateMenu.IsOpen == false);
                s.EqualBool("menu.escapeAgainFalse", player.HandleKeyDown(KeyCode.Escape) == false);
                s.EqualBool("menu.open3", player.OpenRateMenu() == true);
                s.EqualBool("menu.close", player.CloseRateMenu(true) == true);
                s.EqualBool("menu.closeAgainFalse", player.CloseRateMenu(true) == false);

                int fullscreenEvents = 0;
                bool lastFullscreen = false;
                bool? handlerTarget = null;
                player.FullscreenChanged += value =>
                {
                    fullscreenEvents++;
                    lastFullscreen = value;
                };
                player.FullscreenHandler = target =>
                {
                    handlerTarget = target;
                    return true;
                };
                s.EqualBool("fullscreen.toggleOn", player.ToggleFullscreen() == true);
                s.EqualBool("fullscreen.on", player.IsFullscreen == true);
                s.EqualBool("fullscreen.handlerOn", handlerTarget.HasValue && handlerTarget.Value == true);
                s.EqualInt("fullscreen.events1", fullscreenEvents, 1);
                s.EqualBool("fullscreen.lastTrue", lastFullscreen == true);
                s.EqualString("fullscreen.buttonExit", player.FullscreenButton.Text, "退出全屏");
                s.EqualBool("fullscreen.same", player.SetFullscreen(true) == true);
                s.EqualInt("fullscreen.sameNoEvent", fullscreenEvents, 1);
                s.EqualBool("fullscreen.toggleOff", player.ToggleFullscreen() == false);
                s.EqualBool("fullscreen.off", player.IsFullscreen == false);
                s.EqualBool("fullscreen.handlerOff", handlerTarget.HasValue && handlerTarget.Value == false);
                s.EqualInt("fullscreen.events2", fullscreenEvents, 2);
                s.EqualString("fullscreen.buttonOn", player.FullscreenButton.Text, "全屏");
                player.FullscreenButton.PerformClick();
                s.EqualBool("fullscreen.buttonClick", player.IsFullscreen == true);
                player.FullscreenButton.PerformClick();
                s.EqualBool("fullscreen.buttonClickBack", player.IsFullscreen == false);
                s.EqualBool("fullscreen.request", player.RequestFullscreen() == true);
                s.EqualBool("fullscreen.exit", player.ExitFullscreen() == false);
                s.EqualBool("fullscreen.keyF", player.HandleKeyDown(KeyCode.F) == true);
                s.EqualBool("fullscreen.keyFToggled", player.IsFullscreen == true);
                player.ExitFullscreen();

                player.FullscreenHandler = target => false;
                s.EqualBool("fullscreen.fallbackSet", player.SetFullscreen(true) == true);
                s.EqualBool("fullscreen.fallbackState", player.IsFullscreen == true);
                player.SetFullscreen(false);

                player.FullscreenHandler = target => { throw new System.InvalidOperationException("x"); };
                s.EqualBool("fullscreen.handlerThrowsSafe", player.SetFullscreen(true) == true);
                s.EqualBool("fullscreen.thrownState", player.IsFullscreen == true);
                player.SetFullscreen(false);
            }
            finally
            {
                player.Dispose();
            }
        }

        private static void TestSourceAndClipSwitching(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherVideoPlayer player = new AetherVideoPlayer(light);
            AetherSimulatedVideoBackend sim = new AetherSimulatedVideoBackend();
            try
            {
                player.SetBackend(sim);
                s.EqualBool("source.blankRejected", player.SetSource("") == false);
                s.EqualBool("source.whitespaceRejected", player.SetSource("   ") == false);
                s.EqualBool("source.nullRejected", player.SetSource(null) == false);
                s.EqualString("source.none", player.SourceKind.ToString(), "None");

                int sourceEvents = 0;
                player.SourceChanged += () => sourceEvents++;
                int playEvents = 0;
                player.PlaybackChanged += value => playEvents++;
                s.EqualBool("source.set1", player.SetSource(" https://example.com/one.mp4 ") == true);
                s.EqualString("source.trimmed", player.SourceUrl, "https://example.com/one.mp4");
                s.EqualInt("source.events1", sourceEvents, 1);
                sim.SetDuration(30.0);
                sim.AutoPrepare = true;
                player.Prepare();
                player.Play();
                s.EqualBool("source.playing1", player.IsPlaying == true);
                s.EqualString("source.reset1", player.TotalLabel.text, "00:30");

                int playEventsBeforeSwitch = playEvents;
                s.EqualBool("source.set2", player.SetSource("https://example.com/two.mp4") == true);
                s.EqualString("source.url2", player.SourceUrl, "https://example.com/two.mp4");
                s.EqualInt("source.events2", sourceEvents, 2);
                s.EqualBool("source.resetNotPlaying", player.IsPlaying == false);
                s.EqualBool("source.resetNotPrepared", player.IsPrepared == false);
                s.Close("source.resetTime", player.CurrentTime, 0.0);
                s.Close("source.resetDuration", player.Duration, 0.0);
                s.EqualString("source.resetTotal", player.TotalLabel.text, "--:--");
                s.EqualInt("source.playEventOnSwitch", playEvents, playEventsBeforeSwitch + 1);
                s.EqualString("source.simUrl", sim.SourceUrl, "https://example.com/two.mp4");

                object clipObject = new object();
                s.EqualBool("source.setClip", player.SetVideoClip(clipObject) == true);
                s.EqualString("source.kindClip", player.SourceKind.ToString(), "Clip");
                s.EqualBool("source.clipStored", player.VideoClip == clipObject);
                s.EqualString("source.urlCleared", player.SourceUrl, "");
                s.EqualBool("source.simClip", sim.Clip == clipObject);
                s.EqualInt("source.events3", sourceEvents, 3);
                sim.SetDuration(15.0);
                player.Prepare();
                s.EqualBool("source.clipPrepared", player.IsPrepared == true);
                s.EqualString("source.clipTotal", player.TotalLabel.text, "00:15");

                player.Play();
                s.EqualBool("source.clipPlaying", player.IsPlaying == true);
                s.EqualBool("source.clipSimPlaying", sim.IsPlaying == true);
                s.EqualBool("source.clipTargetAttached", sim.TargetTexture == player.RenderTexture);
                int playEventsBeforeClear = playEvents;
                s.EqualBool("source.clearClip", player.SetVideoClip(null) == true);
                s.EqualString("source.kindNone", player.SourceKind.ToString(), "None");
                s.EqualBool("source.clipCleared", player.VideoClip == null);
                s.EqualInt("source.events4", sourceEvents, 4);
                s.EqualBool("source.clipSimClipCleared", sim.Clip == null);
                s.EqualString("source.clipSimUrlCleared", sim.SourceUrl, "");
                s.EqualBool("source.clipSimStopped", sim.IsPlaying == false);
                s.EqualBool("source.clipSimUnprepared", sim.IsPrepared == false);
                s.Close("source.clipSimTimeReset", sim.CurrentTime, 0.0);
                s.Close("source.clipSimDurationReset", sim.Duration, 0.0);
                s.EqualBool("source.clipSimTargetCleared", sim.TargetTexture == null);
                s.EqualBool("source.clipPlayerStopped", player.IsPlaying == false);
                s.EqualBool("source.clipPlayerUnprepared", player.IsPrepared == false);
                s.Close("source.clipPlayerTime", player.CurrentTime, 0.0);
                s.EqualBool("source.clipVideoHidden", player.VideoVisible == false);
                s.EqualInt("source.clipPlaybackEvent", playEvents, playEventsBeforeClear + 1);
                player.Sync();
                s.EqualBool("source.clipSyncNotResurrected", player.IsPlaying == false);
                s.EqualBool("source.clipSyncStillUnprepared", player.IsPrepared == false);
                s.Close("source.clipSyncNoTime", player.CurrentTime, 0.0);
                s.EqualBool("source.clearSource", player.ClearSource() == true);
                s.EqualString("source.kindNone2", player.SourceKind.ToString(), "None");
                s.EqualInt("source.events5", sourceEvents, 5);
                s.EqualBool("source.clearSourceSimStopped", sim.IsPlaying == false);
                s.EqualBool("source.clearSourceSimPrepared", sim.IsPrepared == false);
                s.EqualBool("source.clearSourceSimTarget", sim.TargetTexture == null);
                s.EqualString("source.clearSourceSimUrl", sim.SourceUrl, "");
                s.EqualBool("source.clearSourceSimClip", sim.Clip == null);

                player.Title = "Source Test";
                s.EqualBool("source.clearAgain", player.ClearSource() == true);
                s.EqualString("source.titleKept", player.Title, "Source Test");
            }
            finally
            {
                player.Dispose();
            }
        }

        private static void TestRenderResolution(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherVideoPlayer player = new AetherVideoPlayer(light);
            AetherSimulatedVideoBackend sim = new AetherSimulatedVideoBackend();
            try
            {
                player.SetBackend(sim);
                s.EqualInt("render.default.width", player.RenderWidth, AetherVideoPlayer.DefaultRenderWidth);
                s.EqualInt("render.default.height", player.RenderHeight, AetherVideoPlayer.DefaultRenderHeight);
                s.EqualBool("render.default.rtNull", player.RenderTexture == null);
                player.SetSource("https://example.com/res.mp4");
                sim.SetDuration(10.0);
                sim.AutoPrepare = true;
                player.Prepare();
                RenderTexture first = player.RenderTexture;
                s.EqualBool("render.firstCreated", first != null);
                s.EqualBool("render.firstTarget", sim.TargetTexture == first);
                s.EqualBool("render.firstImage", player.VideoImage.image == first);
                s.EqualBool("render.firstVisible", player.VideoVisible == true);
                player.SetRenderResolution(640, 360);
                s.EqualInt("render.changed.width", player.RenderWidth, 640);
                s.EqualInt("render.changed.height", player.RenderHeight, 360);
                RenderTexture second = player.RenderTexture;
                s.EqualBool("render.changed.newRt", second != null && second != first);
                s.EqualBool("render.changed.oldReleased", first == null);
                s.EqualBool("render.changed.target", sim.TargetTexture == second);
                s.EqualBool("render.changed.image", player.VideoImage.image == second);
                s.EqualBool("render.changed.visible", player.VideoVisible == true);
                player.SetRenderResolution(640, 360);
                s.EqualBool("render.sameNoop", player.RenderTexture == second);
                player.SetRenderResolution(0, -5);
                s.EqualInt("render.clamp.width", player.RenderWidth, 1);
                s.EqualInt("render.clamp.height", player.RenderHeight, 1);
                RenderTexture third = player.RenderTexture;
                s.EqualBool("render.clamp.newRt", third != null && third != second);
                s.EqualBool("render.clamp.oldReleased", second == null);
                s.EqualBool("render.clamp.target", sim.TargetTexture == third);
                player.ClearSource();
                s.EqualBool("render.clear.detached", sim.TargetTexture == null);
                s.EqualBool("render.clear.rtKept", player.RenderTexture == third);
            }
            finally
            {
                player.Dispose();
            }
        }

        private static void TestErrorsAndRetry(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherVideoPlayer player = new AetherVideoPlayer(light);
            AetherSimulatedVideoBackend sim = new AetherSimulatedVideoBackend();
            try
            {
                player.SetBackend(sim);
                int errors = 0;
                string lastError = "";
                player.ErrorOccurred += message =>
                {
                    errors++;
                    lastError = message;
                };

                s.EqualBool("error.noSourcePrepare", player.Prepare() == false);
                s.EqualInt("error.noSourceEvents", errors, 1);
                s.EqualString("error.noSourceMessage", player.Error, AetherVideoMessages.NoSource);
                s.EqualString("error.noSourceLast", lastError, AetherVideoMessages.NoSource);
                s.EqualBool("error.overlayVisible", player.ErrorOverlayElement.style.display.value == DisplayStyle.Flex);
                s.EqualBool("error.alertText", player.ErrorAlert.Text == AetherVideoMessages.NoSource);
                s.EqualBool("error.state", player.PlaybackState == AetherVideoPlaybackState.Error);
                s.EqualBool("error.centerHidden", player.CenterPlayButton.style.display.value == DisplayStyle.None);
                s.Check("error.accessible", player.AccessibleDescription.Contains("尚未设置"));

                s.EqualBool("error.noSourcePlay", player.Play() == false);
                s.EqualInt("error.sameErrorNoDup", errors, 1);

                s.EqualBool("error.setSource", player.SetSource("https://example.com/a.mp4") == true);
                s.EqualBool("error.clearedBySource", player.HasError == false);
                s.EqualString("error.clearedMessage", player.Error, "");
                s.EqualBool("error.overlayHidden", player.ErrorOverlayElement.style.display.value == DisplayStyle.None);
                sim.SetDuration(80.0);
                sim.AutoPrepare = true;
                s.EqualBool("error.prepareOk", player.Prepare() == true);
                s.EqualBool("error.prepared", player.IsPrepared == true);
                player.Play();
                s.EqualBool("error.playing", player.IsPlaying == true);

                sim.RaiseError("boom");
                s.EqualInt("error.backendEvents", errors, 2);
                s.EqualString("error.backendMessage", player.Error, "boom");
                s.EqualString("error.backendLast", lastError, "boom");
                s.EqualBool("error.backendOverlay", player.ErrorOverlayElement.style.display.value == DisplayStyle.Flex);
                s.EqualBool("error.backendNotPlaying", player.IsPlaying == false);
                s.EqualBool("error.backendNotPrepared", player.IsPrepared == false);
                s.EqualBool("error.backendState", player.PlaybackState == AetherVideoPlaybackState.Error);
                s.Check("error.retryButtonEnabled", player.RetryButton.enabledSelf == true);

                int playEvents = 0;
                player.PlaybackChanged += value => playEvents++;
                s.EqualBool("error.retry", player.Retry() == true);
                s.EqualBool("error.retryCleared", player.HasError == false);
                s.EqualBool("error.retryPlayed", player.IsPlaying == true);
                s.EqualBool("error.retryOverlayHidden", player.ErrorOverlayElement.style.display.value == DisplayStyle.None);
                s.EqualInt("error.retryPlayEvent", playEvents, 1);

                player.Pause();
                sim.RaiseError("second");
                s.EqualInt("error.secondEvents", errors, 3);
                player.RetryButton.PerformClick();
                s.EqualBool("error.retryButtonClick", player.IsPlaying == true);
                s.EqualBool("error.retryButtonCleared", player.HasError == false);

                // Error cleared by Play also retries.
                sim.RaiseError("third");
                s.EqualBool("error.thirdSet", player.HasError == true);
                s.EqualBool("error.playClearsAndRetries", player.Play() == true);
                s.EqualBool("error.playRetried", player.IsPlaying == true);
            }
            finally
            {
                player.Dispose();
            }
        }

        private static void TestReentrancyAndDispose(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherVideoPlayer player = new AetherVideoPlayer(light);
            AetherSimulatedVideoBackend sim = new AetherSimulatedVideoBackend();
            try
            {
                player.SetBackend(sim);
                player.SetSource("https://example.com/reentrant.mp4");
                sim.SetDuration(50.0);
                sim.AutoPrepare = true;
                player.Prepare();

                int reentrantCalls = 0;
                bool reentrantAccepted = false;
                player.PlaybackChanged += playing =>
                {
                    if (playing && reentrantCalls == 0)
                    {
                        reentrantCalls++;
                        reentrantAccepted = player.Pause();
                    }
                };
                s.EqualBool("reentrant.play", player.Play() == true);
                s.EqualBool("reentrant.pauseBlocked", reentrantAccepted == false);
                s.EqualInt("reentrant.calls", reentrantCalls, 1);
                s.EqualBool("reentrant.stillPlaying", player.IsPlaying == true);

                AetherVideoPlayer errorPlayer = new AetherVideoPlayer(light);
                AetherSimulatedVideoBackend errorSim = new AetherSimulatedVideoBackend();
                errorPlayer.SetBackend(errorSim);
                int errorReentrant = 0;
                bool seekAccepted = true;
                bool sourceAccepted = true;
                errorPlayer.ErrorOccurred += message =>
                {
                    errorReentrant++;
                    seekAccepted = errorPlayer.Seek(10.0);
                    sourceAccepted = errorPlayer.SetSource("https://example.com/ignored.mp4");
                };
                errorPlayer.Prepare();
                s.EqualInt("reentrant.errorCalled", errorReentrant, 1);
                s.EqualBool("reentrant.seekBlocked", seekAccepted == false);
                s.EqualBool("reentrant.sourceBlocked", sourceAccepted == false);
                s.EqualString("reentrant.sourceStaysEmpty", errorPlayer.SourceUrl, "");
                s.EqualBool("reentrant.errorStays", errorPlayer.HasError == true);
                s.EqualString("reentrant.errorMessage", errorPlayer.Error, AetherVideoMessages.NoSource);
                errorPlayer.SetSource("https://example.com/after.mp4");
                s.EqualBool("reentrant.setSourceAfterReturns", errorPlayer.HasError == false);
                s.EqualString("reentrant.setSourceAfterUrl", errorPlayer.SourceUrl, "https://example.com/after.mp4");
                errorPlayer.Dispose();

                // Dispose from an event callback.
                AetherVideoPlayer callbackDisposePlayer = new AetherVideoPlayer(light);
                AetherSimulatedVideoBackend callbackSim = new AetherSimulatedVideoBackend();
                callbackDisposePlayer.SetBackend(callbackSim);
                callbackDisposePlayer.SetSource("https://example.com/a.mp4");
                callbackSim.SetDuration(10.0);
                callbackSim.AutoPrepare = true;
                callbackDisposePlayer.Prepare();
                int disposedEvents = 0;
                callbackDisposePlayer.PlaybackChanged += playing =>
                {
                    disposedEvents++;
                    callbackDisposePlayer.Dispose();
                };
                callbackDisposePlayer.Play();
                s.EqualBool("reentrant.disposeInCallback", callbackDisposePlayer.IsDisposed == true);
                s.EqualBool("reentrant.disposeInCallbackNoThrow", callbackDisposePlayer.IsPlaying == false);
                s.EqualBool("reentrant.disposeInCallbackEvents", disposedEvents == 1);
                float volumeAfter = callbackDisposePlayer.SetVolume(0.2f);
                s.Close("reentrant.disposeInCallbackVolume", volumeAfter, 1.0f);
                s.EqualBool("reentrant.disposeInCallbackSimDisposed", callbackSim.IsDisposed == true);
            }
            finally
            {
                player.Dispose();
            }

            AetherVideoPlayer cleanup = new AetherVideoPlayer(light);
            AetherSimulatedVideoBackend cleanupSim = new AetherSimulatedVideoBackend();
            cleanup.SetBackend(cleanupSim);
            cleanup.SetSource("https://example.com/cleanup.mp4");
            cleanupSim.SetDuration(20.0);
            cleanupSim.AutoPrepare = true;
            cleanup.Prepare();
            cleanup.Play();
            RenderTexture rt = cleanup.RenderTexture;
            s.EqualBool("dispose.rtCreated", rt != null);
            s.EqualBool("dispose.imageAssigned", cleanup.VideoImage.image == rt);
            int eventCount = 0;
            cleanup.PlaybackChanged += value => eventCount++;
            cleanup.TimeChanged += value => eventCount++;
            cleanup.ErrorOccurred += value => eventCount++;
            cleanup.LiveStateChanged += value => eventCount++;

            cleanup.Dispose();
            s.EqualBool("dispose.flag", cleanup.IsDisposed == true);
            s.EqualBool("dispose.backendNull", cleanup.Backend == null);
            s.EqualBool("dispose.backendUnavailable", cleanup.BackendAvailable == false);
            s.EqualString("dispose.backendNameEmpty", cleanup.BackendName, "");
            s.EqualBool("dispose.simDisposed", cleanupSim.IsDisposed == true);
            s.EqualBool("dispose.rtNull", cleanup.RenderTexture == null);
            s.EqualBool("dispose.imageNull", cleanup.VideoImage.image == null);
            s.EqualBool("dispose.rtDestroyed", rt == null);
            s.EqualBool("dispose.notPlaying", cleanup.IsPlaying == false);
            s.EqualBool("dispose.notPrepared", cleanup.IsPrepared == false);
            s.EqualBool("dispose.notPreparing", cleanup.IsPreparing == false);
            s.EqualBool("dispose.playRejected", cleanup.Play() == false);
            s.EqualBool("dispose.pauseRejected", cleanup.Pause() == false);
            s.EqualBool("dispose.toggleRejected", cleanup.Toggle() == false);
            s.EqualBool("dispose.prepareRejected", cleanup.Prepare() == false);
            s.EqualBool("dispose.retryRejected", cleanup.Retry() == false);
            s.EqualBool("dispose.stopRejected", cleanup.Stop() == false);
            s.EqualBool("dispose.seekRejected", cleanup.Seek(5.0) == false);
            s.EqualBool("dispose.seekByRejected", cleanup.SeekBy(5.0) == false);
            s.EqualBool("dispose.setSourceRejected", cleanup.SetSource("https://example.com/after.mp4") == false);
            s.EqualBool("dispose.setClipRejected", cleanup.SetVideoClip(new object()) == false);
            s.EqualBool("dispose.clearSourceRejected", cleanup.ClearSource() == false);
            s.EqualBool("dispose.setLiveRejected", cleanup.SetLive(true) == cleanup.IsLive);
            s.EqualBool("dispose.toggleFullscreenRejected", cleanup.ToggleFullscreen() == cleanup.IsFullscreen);
            s.EqualBool("dispose.toggleRateMenuRejected", cleanup.ToggleRateMenu() == false);
            s.EqualBool("dispose.openRateMenuRejected", cleanup.OpenRateMenu() == false);
            s.EqualBool("dispose.keyRejected", cleanup.HandleKeyDown(KeyCode.Space) == false);
            float afterVolume = cleanup.SetVolume(0.3f);
            s.Close("dispose.volumeUnchanged", afterVolume, 1.0f);
            bool afterMute = cleanup.SetMuted(true);
            s.EqualBool("dispose.muteUnchanged", afterMute == false);
            float afterRate = cleanup.SetPlaybackRate(2f);
            s.Close("dispose.rateUnchanged", afterRate, 1.0f);
            bool afterLoop = cleanup.SetLoop(true);
            s.EqualBool("dispose.loopUnchanged", afterLoop == false);
            cleanup.Dispose();
            s.EqualInt("dispose.idempotentEvents", eventCount, 0);

            AetherVideoPlayer defaultBackendPlayer = new AetherVideoPlayer(light);
            s.EqualBool("dispose.defaultBackendAvailableProp", defaultBackendPlayer.BackendAvailable == AetherUnityVideoBackend.IsSupported);
            defaultBackendPlayer.SetSource("https://example.com/default.mp4");
            if (!defaultBackendPlayer.BackendAvailable)
            {
                int moduleErrors = 0;
                string moduleMessage = "";
                defaultBackendPlayer.ErrorOccurred += message =>
                {
                    moduleErrors++;
                    moduleMessage = message;
                };
                s.EqualBool("module.unavailablePrepareFails", defaultBackendPlayer.Prepare() == false);
                s.EqualInt("module.unavailableEvent", moduleErrors, 1);
                s.EqualString("module.unavailableMessage", moduleMessage, AetherVideoMessages.ModuleUnavailable);
                s.EqualString("module.errorProperty", defaultBackendPlayer.Error, AetherVideoMessages.ModuleUnavailable);
                s.EqualBool("module.overlay", defaultBackendPlayer.ErrorOverlayElement.style.display.value == DisplayStyle.Flex);
                s.EqualBool("module.playFails", defaultBackendPlayer.Play() == false);
            }
            defaultBackendPlayer.Dispose();
        }

        private static void TestLiveMode(AetherTestSuite s)
        {
            AetherTheme light = AetherTheme.Light();
            AetherVideoPlayer player = new AetherVideoPlayer(light);
            AetherSimulatedVideoBackend sim = new AetherSimulatedVideoBackend();
            try
            {
                player.SetBackend(sim);
                int liveEvents = 0;
                bool lastLive = false;
                player.LiveStateChanged += live =>
                {
                    liveEvents++;
                    lastLive = live;
                };

                s.EqualBool("live.setHls", player.SetSource("https://example.com/live/stream.m3u8") == true);
                s.EqualBool("live.detected", player.IsLive == true);
                s.EqualString("live.reasonExtension", player.LiveDetectionReason, "live-url-extension");
                s.EqualInt("live.events1", liveEvents, 1);
                s.EqualBool("live.lastTrue", lastLive == true);
                s.EqualBool("live.badgeVisible", player.LiveBadgeElement.style.display.value == DisplayStyle.Flex);
                s.EqualBool("live.liveBadgeFlag", player.LiveBadgeVisible == true);
                s.EqualString("live.badgeText", player.LiveBadgeLabel.text, "LIVE");
                s.EqualBool("live.topBarVisible", player.TopBarElement.style.display.value == DisplayStyle.Flex);
                s.EqualBool("live.statusVisible", player.LiveStatusLabel.style.display.value == DisplayStyle.Flex);
                s.EqualString("live.statusText", player.LiveStatusLabel.text, "直播中 · 无回看");
                s.EqualBool("live.runText", player.TotalLabel.text == "LIVE");
                s.EqualBool("live.seekDisabled", player.SeekSlider.enabledSelf == false);
                s.Close("live.seekOpacity", player.SeekSlider.style.opacity.value, 0.55f);
                s.EqualBool("live.rateDisabled", player.RateButton.enabledSelf == false);
                s.Close("live.rateOpacity", player.RateButton.style.opacity.value, 0.55f);
                s.Check("live.rateHint", player.RateButton.AccessibleDescription.Contains("直播中不可调整"));
                s.EqualBool("live.rateMenuDisabled", player.RateMenu.enabledSelf == false);
                s.EqualBool("live.toggleRateMenuRejected", player.ToggleRateMenu() == false);
                s.EqualBool("live.openRateMenuRejected", player.OpenRateMenu() == false);
                s.EqualBool("live.seekRejected", player.Seek(10.0) == false);
                s.EqualBool("live.seekByRejected", player.SeekBy(10.0) == false);
                float rateAfter = player.SetPlaybackRate(2f);
                s.Close("live.rateIgnored", rateAfter, 1.0f);
                s.EqualBool("live.menuNoOpen", player.RateMenu.IsOpen == false);
                s.Check("live.accessible", player.AccessibleDescription.Contains("直播"));
                s.EqualBool("live.toggleEnabled", player.ToggleButton.enabledSelf == true);
                s.EqualBool("live.muteEnabled", player.MuteButton.enabledSelf == true);
                s.EqualBool("live.volumeEnabled", player.VolumeSlider.enabledSelf == true);
                s.EqualBool("live.fullscreenEnabled", player.FullscreenButton.enabledSelf == true);
                s.EqualBool("live.loopEnabled", player.LoopButton.enabledSelf == true);
                s.EqualBool("live.dvrFalse", player.HasDvrWindow == false);

                sim.SetDuration(0.0);
                sim.AutoPrepare = true;
                player.Prepare();
                player.Play();
                s.EqualBool("live.canPlay", player.IsPlaying == true);
                s.EqualBool("live.totalStillLive", player.TotalLabel.text == "LIVE");
                s.EqualBool("live.seekStillDisabled", player.SeekSlider.enabledSelf == false);
                s.EqualInt("live.loopEventsPre", liveEvents, 1);

                player.LiveLabel = "直播";
                s.EqualString("live.customLabelBadge", player.LiveBadgeLabel.text, "直播");
                s.EqualString("live.customLabelTotal", player.TotalLabel.text, "直播");
                player.LiveLabel = "   ";
                s.EqualString("live.blankLabelFallback", player.LiveLabel, "LIVE");
                player.LiveStatusText = "无回看窗口";
                s.EqualString("live.customStatus", player.LiveStatusLabel.text, "无回看窗口");
                player.LiveStatusText = "";
                s.EqualBool("live.emptyStatusHidden", player.LiveStatusLabel.style.display.value == DisplayStyle.None);
                player.LiveStatusText = "直播中 · 无回看";

                // VOD URL auto mode keeps full VOD UI.
                s.EqualBool("live.setVod", player.SetSource("https://example.com/movie.mp4") == true);
                s.EqualBool("live.vodNotLive", player.IsLive == false);
                s.EqualString("live.vodReason", player.LiveDetectionReason, "vod");
                s.EqualInt("live.events2", liveEvents, 2);
                s.EqualBool("live.lastFalse", lastLive == false);
                s.EqualBool("live.badgeHiddenVod", player.LiveBadgeElement.style.display.value == DisplayStyle.None);
                s.EqualBool("live.statusHiddenVod", player.LiveStatusLabel.style.display.value == DisplayStyle.None);
                s.EqualBool("live.rateEnabledVod", player.RateButton.enabledSelf == true);
                sim.AutoPrepare = true;
                sim.SetDuration(90.0);
                player.Prepare();
                s.EqualBool("live.vodSeekEnabled", player.SeekSlider.enabledSelf == true);
                s.Close("live.vodSeekMax", player.SeekSlider.Max, 90.0);
                s.EqualString("live.vodTotal", player.TotalLabel.text, "01:30");
                s.EqualBool("live.vodSeekWorks", player.Seek(30.0) == true);
                s.Close("live.vodSeekTime", player.CurrentTime, 30.0);

                // Runtime SetLive(true) forces live UI, SetLive(false) restores VOD.
                s.EqualBool("live.forceOn", player.SetLive(true) == true);
                s.EqualBool("live.forcedLive", player.IsLive == true);
                s.EqualString("live.forcedReason", player.LiveDetectionReason, "forced-true");
                s.EqualInt("live.events3", liveEvents, 3);
                s.EqualBool("live.forcedSeekDisabled", player.SeekSlider.enabledSelf == false);
                s.EqualBool("live.forcedRateDisabled", player.RateButton.enabledSelf == false);
                s.EqualBool("live.forcedSeekRejected", player.Seek(10.0) == false);
                s.Close("live.forcedTimeKept", player.CurrentTime, 30.0);
                s.EqualBool("live.forceSame", player.SetLive(true) == true);
                s.EqualInt("live.forceSameNoEvent", liveEvents, 3);
                s.EqualBool("live.forceOff", player.SetLive(false) == false);
                s.EqualBool("live.forcedOff", player.IsLive == false);
                s.EqualString("live.forcedOffReason", player.LiveDetectionReason, "forced-false");
                s.EqualInt("live.events4", liveEvents, 4);
                s.EqualBool("live.vodAgainSeekEnabled", player.SeekSlider.enabledSelf == true);
                s.EqualBool("live.vodAgainSeek", player.Seek(12.0) == true);
                s.Close("live.vodAgainTime", player.CurrentTime, 12.0);
                s.EqualBool("live.clearOverride", player.ClearLiveOverride() == false);
                s.EqualString("live.autoAgainReason", player.LiveDetectionReason, "vod");

                // Forced off keeps RTSP URL as VOD.
                player.SetSource("rtsp://example.com/stream");
                s.EqualBool("live.rtspAuto", player.IsLive == true);
                s.EqualString("live.rtspReason", player.LiveDetectionReason, "live-url-scheme");
                player.SetLive(false);
                s.EqualBool("live.rtspForcedOff", player.IsLive == false);
                s.EqualString("live.rtspForcedOffReason", player.LiveDetectionReason, "forced-false");
                player.SetLiveMode(AetherVideoLiveMode.Auto);
                s.EqualBool("live.rtspAutoBack", player.IsLive == true);

                // Backend-reported live flag under auto mode.
                player.SetSource("https://example.com/vod-backend-live.mp4");
                s.EqualBool("live.backendFlagVodUrl", player.IsLive == false);
                sim.SetLive(true);
                player.Sync();
                s.EqualBool("live.backendFlagLive", player.IsLive == true);
                s.EqualString("live.backendFlagReason", player.LiveDetectionReason, "backend-live");
                s.Close("live.backendFlagSeekRejected", player.Seek(5.0) ? 1 : 0, 0);

                // SetLiveMode invalid enum falls back to auto.
                player.SetLiveMode((AetherVideoLiveMode)99);
                s.EqualBool("live.invalidModeAuto", player.LiveMode == AetherVideoLiveMode.Auto);
                s.EqualBool("live.autoBackendStillLive", player.IsLive == true);
                sim.SetLive(false);
                player.Sync();
                s.EqualBool("live.backendFlagRemoved", player.IsLive == false);
                s.EqualBool("live.setLiveStringTrue", player.SetLive("on") == true);
                s.EqualBool("live.setLiveStringOff", player.SetLive("off") == false);
                player.ClearLiveOverride();

                // Constructor overload with liveMode and source.
                AetherVideoPlayer constructed = new AetherVideoPlayer(light, "https://example.com/live.m3u8", AetherVideoLiveMode.True);
                try
                {
                    s.EqualBool("live.ctorLive", constructed.IsLive == true);
                    s.EqualString("live.ctorSource", constructed.SourceUrl, "https://example.com/live.m3u8");
                    s.EqualBool("live.ctorReason", constructed.LiveDetectionReason == "forced-true");
                }
                finally
                {
                    constructed.Dispose();
                }

                AetherVideoPlayer sourceCtor = new AetherVideoPlayer(light, "https://example.com/movie.mp4");
                try
                {
                    s.EqualString("source.ctorUrl", sourceCtor.SourceUrl, "https://example.com/movie.mp4");
                    s.EqualBool("source.ctorNotLive", sourceCtor.IsLive == false);
                }
                finally
                {
                    sourceCtor.Dispose();
                }
            }
            finally
            {
                player.Dispose();
            }
        }

        private static void TestBackendAvailability(AetherTestSuite s)
        {
            s.EqualBool("backend.supportedQuery", AetherUnityVideoBackend.IsSupported == (AetherUnityVideoBackend.IsSupported));
            s.EqualBool("backend.isVideoClipNullAllowed", AetherUnityVideoBackend.IsVideoClip(null) == true);
            s.EqualString("backend.renderMode.withTarget", AetherUnityVideoBackend.RenderModeName(true), "RenderTexture");
            s.EqualString("backend.renderMode.noTarget", AetherUnityVideoBackend.RenderModeName(false), "APIOnly");
            s.Check("backend.renderMode.notNone", AetherUnityVideoBackend.RenderModeName(false) != "None");
            if (!AetherUnityVideoBackend.IsSupported)
            {
                s.EqualBool("backend.unavailableInTestProject", AetherUnityVideoBackend.IsSupported == false);
                AetherUnityVideoBackend backend = new AetherUnityVideoBackend();
                s.EqualBool("backend.availableFalse", backend.IsAvailable == false);
                s.EqualString("backend.name", backend.Name, "unity-video");
                backend.SetSourceUrl("https://example.com/a.mp4");
                backend.Prepare();
                backend.Play();
                backend.Pause();
                backend.Stop();
                backend.Seek(5.0);
                backend.SetTarget(null);
                backend.ClearSource();
                s.EqualBool("backend.notPlaying", backend.IsPlaying == false);
                s.EqualBool("backend.notPrepared", backend.IsPrepared == false);
                s.Close("backend.timeZero", backend.CurrentTime, 0.0);
                backend.Dispose();
                backend.Dispose();
                s.EqualBool("backend.disposedUnavailable", backend.IsAvailable == false);
            }

            AetherSimulatedVideoBackend sim = new AetherSimulatedVideoBackend();
            s.EqualBool("sim.available", sim.IsAvailable == true);
            s.EqualString("sim.name", sim.Name, "simulated");
            s.EqualBool("sim.liveDefault", sim.IsLive == false);
            sim.SetLive(true);
            s.EqualBool("sim.liveSet", sim.IsLive == true);
            sim.SetSourceUrl("https://example.com/a.mp4");
            s.EqualString("sim.url", sim.SourceUrl, "https://example.com/a.mp4");
            s.EqualBool("sim.notPrepared", sim.IsPrepared == false);
            sim.Prepare();
            s.EqualBool("sim.preparing", sim.IsPreparing == true);
            int prepared = 0;
            int started = 0;
            int seeked = 0;
            int looped = 0;
            int errored = 0;
            sim.Prepared += () => prepared++;
            sim.Started += () => started++;
            sim.SeekCompleted += () => seeked++;
            sim.LoopPointReached += () => looped++;
            sim.ErrorReceived += message => errored++;
            sim.SetDuration(10.0);
            sim.CompletePreparation();
            s.EqualInt("sim.preparedEvent", prepared, 1);
            s.EqualBool("sim.prepared", sim.IsPrepared == true);
            s.Close("sim.bufferedAuto", sim.BufferedEnd, 10.0);
            sim.Play();
            s.EqualBool("sim.playing", sim.IsPlaying == true);
            s.EqualInt("sim.startedEvent", started, 1);
            sim.Volume = 0.4f;
            s.Close("sim.volume", sim.Volume, 0.4f, 0.001f);
            sim.Volume = float.NaN;
            s.Close("sim.volumeNaN", sim.Volume, 0.4f, 0.001f);
            sim.Volume = 2f;
            s.Close("sim.volumeClamp", sim.Volume, 1f, 0.001f);
            sim.Muted = true;
            s.EqualBool("sim.muted", sim.Muted == true);
            sim.PlaybackRate = 0f;
            s.Close("sim.rateInvalid", sim.PlaybackRate, 1f, 0.001f);
            sim.PlaybackRate = 1.5f;
            s.Close("sim.rate", sim.PlaybackRate, 1.5f, 0.001f);
            sim.Loop = true;
            s.EqualBool("sim.loop", sim.Loop == true);
            sim.Seek(4.0);
            s.Close("sim.seekTime", sim.CurrentTime, 4.0);
            s.EqualInt("sim.seekEvent", seeked, 1);
            sim.Advance(2.0);
            s.Close("sim.advanceTime", sim.CurrentTime, 6.0);
            sim.Advance(5.0);
            s.Close("sim.loopWrap", sim.CurrentTime, 1.0);
            s.EqualInt("sim.loopEvent", looped, 1);
            s.EqualBool("sim.loopStillPlaying", sim.IsPlaying == true);
            sim.Loop = false;
            sim.Advance(20.0);
            s.Close("sim.endTime", sim.CurrentTime, 10.0);
            s.EqualBool("sim.endStopped", sim.IsPlaying == false);
            s.EqualInt("sim.loopEventEnd", looped, 2);
            sim.RaiseError("x");
            s.EqualInt("sim.errorEvent", errored, 1);
            sim.RaiseError("");
            s.EqualInt("sim.errorEvent2", errored, 2);
            sim.SetClip(new object());
            s.EqualString("sim.clipEmptyUrl", sim.SourceUrl, "");
            sim.SetSourceUrl("https://example.com/clear.mp4");
            sim.SetTarget(null);
            sim.ClearSource();
            s.EqualString("sim.clearSourceUrl", sim.SourceUrl, "");
            s.EqualBool("sim.clearSourceClip", sim.Clip == null);
            s.EqualBool("sim.clearSourceTarget", sim.TargetTexture == null);
            s.EqualBool("sim.clearSourcePrepared", sim.IsPrepared == false);
            s.EqualBool("sim.clearSourcePlaying", sim.IsPlaying == false);
            sim.Dispose();
            s.EqualBool("sim.disposed", sim.IsDisposed == true);
            s.EqualBool("sim.unavailableAfterDispose", sim.IsAvailable == false);
            sim.SetSourceUrl("x");
            sim.Prepare();
            s.EqualBool("sim.disposedOperationsIgnored", sim.IsPrepared == false);
            sim.Dispose();
        }
    }
}
