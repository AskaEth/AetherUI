// Aether UI · Unity 0.1.0
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aether.UI
{
    /// <summary>
    /// Self-contained UI Toolkit video player with an Aether glass control bar and a
    /// UnityEngine.Video.VideoPlayer backend. The backend renders into an owned RenderTexture
    /// shown by a UI Toolkit Image; Play/Pause/Seek/Stop, loop, muted/volume, playbackRate,
    /// Prepare and the prepareCompleted/loopPointReached/seekCompleted/errorReceived events are
    /// wrapped through IAetherVideoBackend (the default AetherUnityVideoBackend binds
    /// UnityEngine.Video.VideoPlayer by reflection when the host project enables the built-in
    /// Video module, and reports an explicit error when it is absent).
    ///
    /// The control bar provides a large centre play/replay button, play/pause, a three-layer
    /// clickable/draggable seek bar (base track, buffered layer, primary played fill, thumb and
    /// time labels), mute + volume slider, playback-rate menu, loop and fullscreen (Screen.fullScreen
    /// or FullscreenFunction host callback), plus preparing/waiting and error alerts.
    ///
    /// Live UI (no bundled player library): LiveMode auto/true/false and runtime SetLive(bool);
    /// auto detects streaming URL schemes/extensions (rtmp/rtsp/.m3u8/.flv/.ts/...) or a backend
    /// live flag. Live mode shows a glass LIVE badge, displays the live label in the total-time
    /// position and a no-DVR status, disables the progress bar and playback-rate menu, and keeps
    /// play/pause, volume, mute and fullscreen. VOD keeps full seek/duration/rate/progress.
    ///
    /// Known limitations (also recorded in AetherVideoLimitations): UnityEngine.Video.VideoPlayer
    /// exposes no DVR seekable window, live-edge position or behind-live measurement, so live mode
    /// is a no-DVR presentation; UI Toolkit has no backdrop blur (translucent fill fallback is
    /// marked); subtitles and multi-source fallback are not implemented.
    ///
    /// Root surface follows ContainerMode (OFF by default) with PANEL radius, density padding
    /// and palette/theme/local overrides. Reduced motion zeroes transitions and press scale;
    /// high contrast disables the wash; reduced transparency/high contrast/absent host backdrop
    /// blur fall back to opaque control fills. Dispose detaches backend events, stops playback,
    /// releases the RenderTexture and destroys the hidden VideoPlayer host; mutations ignore
    /// reentrant calls from callbacks and no-op after Dispose.
    /// </summary>
    public sealed class AetherVideoPlayer : AetherElement
    {
        public const int DefaultRenderWidth = 1280;
        public const int DefaultRenderHeight = 720;
        public const int StageMinHeight = 220;
        public const int LiveBadgeHeight = 24;
        public const int LiveBadgePadding = 9;
        public const int LiveDotSize = 8;
        public const int ControlBarPaddingCompact = 8;
        public const int ControlBarPaddingComfortable = 10;
        public const int ControlBarPaddingSpacious = 14;
        public const int ControlBarGapCompact = 4;
        public const int ControlBarGapComfortable = 6;
        public const int ControlBarGapSpacious = 8;
        public const int TimeLabelWidth = 44;
        public const int TotalLabelWidth = 56;
        public const int VolumeLabelWidth = 42;
        public const int VolumeSliderWidth = 96;
        public const float SeekStep = 0.0f;
        public const double VolumeSliderMax = 100.0;
        public const float VolumeStep = 1.0f;
        public const float KeyboardSeekSeconds = 5.0f;
        public const float KeyboardVolumeStep = 0.05f;
        public const float MinimumPlaybackRate = 0.1f;
        public const float MaximumPlaybackRate = 10.0f;

        private readonly VisualElement _stage;
        private readonly AetherSurfaceWashElement _stageWash;
        private readonly Image _videoImage;
        private readonly VisualElement _posterImage;
        private readonly VisualElement _placeholder;
        private readonly AetherVideoCenterButton _centerButton;
        private readonly VisualElement _topBar;
        private readonly VisualElement _liveBadge;
        private readonly VisualElement _liveDot;
        private readonly Label _liveBadgeLabel;
        private readonly Label _liveStatusLabel;
        private readonly Label _titleLabel;
        private readonly VisualElement _waitingOverlay;
        private readonly AetherSpinner _waitingSpinner;
        private readonly Label _waitingLabel;
        private readonly VisualElement _errorOverlay;
        private readonly VisualElement _errorPanel;
        private readonly AetherAlert _errorAlert;
        private readonly AetherButton _retryButton;
        private readonly VisualElement _controlBar;
        private readonly AetherSurfaceWashElement _controlWash;
        private readonly VisualElement _timelineRow;
        private readonly Label _elapsedLabel;
        private readonly AetherSlider _seekSlider;
        private readonly VisualElement _seekBuffer;
        private readonly Label _totalLabel;
        private readonly VisualElement _buttonRow;
        private readonly AetherButton _toggleButton;
        private readonly AetherButton _muteButton;
        private readonly AetherSlider _volumeSlider;
        private readonly Label _volumeLabel;
        private readonly VisualElement _buttonSpacer;
        private readonly AetherButton _rateButton;
        private readonly AetherButton _loopButton;
        private readonly AetherButton _fullscreenButton;
        private readonly AetherMenu _rateMenu;
        private readonly AetherFocusRingElement _stageFocusRing;

        private IAetherVideoBackend _backend;
        private RenderTexture _renderTexture;
        private int _renderWidth = DefaultRenderWidth;
        private int _renderHeight = DefaultRenderHeight;
        private AetherVideoSourceKind _sourceKind;
        private string _sourceUrl = string.Empty;
        private object _videoClip;
        private AetherVideoLiveMode _liveMode = AetherVideoLiveMode.Auto;
        private bool _isLive;
        private string _liveDetectionReason = "vod";
        private string _liveLabel = AetherVideoMessages.DefaultLiveLabel;
        private string _liveStatusText = AetherVideoMessages.LiveNoDvr;
        private string _title = string.Empty;
        private Texture2D _posterTexture;
        private bool _isPlaying;
        private bool _isPrepared;
        private bool _isPreparing;
        private bool _ended;
        private string _error = string.Empty;
        private double _currentTime;
        private double _duration;
        private double _bufferedEnd;
        private float _volume = 1f;
        private bool _muted;
        private float _playbackRate = 1f;
        private bool _loop;
        private readonly List<float> _playbackRates;
        private bool _fullscreen;
        private bool _playWhenPrepared;
        private bool _disposed;
        private bool _reentrant;
        private bool _syncingSeek;
        private bool _syncingVolume;
        private bool _handlingSeekChange;
        private double _pendingSeekPreview = double.NaN;
        private bool _wasSeekingDrag;
        private double _appliedSeekMax = -1.0;
        private bool _stageKeyboardFocus;
        private bool _showStageFocusRing;
        private IVisualElementScheduledItem _pollItem;

        public AetherVideoPlayer(AetherTheme theme = null)
            : base(theme)
        {
            focusable = false;
            style.flexDirection = FlexDirection.Column;
            style.alignItems = Align.Stretch;
            style.overflow = Overflow.Visible;
            _playbackRates = AetherVideoFormat.NormalizeRates(null);

            _stage = new VisualElement();
            _stage.name = "aether-video-stage";
            _stage.pickingMode = PickingMode.Position;
            _stage.focusable = true;
            _stage.tabIndex = 0;
            _stage.style.position = Position.Relative;
            _stage.style.flexGrow = 1f;
            _stage.style.minHeight = StageMinHeight;
            _stage.style.alignItems = Align.Center;
            _stage.style.justifyContent = Justify.Center;
            _stage.style.overflow = Overflow.Hidden;
            Add(_stage);

            _stageWash = new AetherSurfaceWashElement();
            _stageWash.name = "aether-video-stage-wash";
            _stage.Add(_stageWash);

            _placeholder = new VisualElement();
            _placeholder.name = "aether-video-placeholder";
            _placeholder.pickingMode = PickingMode.Ignore;
            _placeholder.style.position = Position.Absolute;
            _placeholder.style.left = 0;
            _placeholder.style.top = 0;
            _placeholder.style.right = 0;
            _placeholder.style.bottom = 0;
            _placeholder.generateVisualContent += OnGeneratePlaceholder;
            _stage.Add(_placeholder);

            _posterImage = new VisualElement();
            _posterImage.name = "aether-video-poster";
            _posterImage.pickingMode = PickingMode.Ignore;
            _posterImage.style.position = Position.Absolute;
            _posterImage.style.left = 0;
            _posterImage.style.top = 0;
            _posterImage.style.right = 0;
            _posterImage.style.bottom = 0;
            _posterImage.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
            _posterImage.style.display = DisplayStyle.None;
            _stage.Add(_posterImage);

            _videoImage = new Image();
            _videoImage.name = "aether-video-frame";
            _videoImage.pickingMode = PickingMode.Ignore;
            _videoImage.style.position = Position.Absolute;
            _videoImage.style.left = 0;
            _videoImage.style.top = 0;
            _videoImage.style.right = 0;
            _videoImage.style.bottom = 0;
            _videoImage.scaleMode = ScaleMode.ScaleAndCrop;
            _videoImage.style.display = DisplayStyle.None;
            _stage.Add(_videoImage);

            _centerButton = new AetherVideoCenterButton(theme);
            _centerButton.name = "aether-video-center-play";
            _centerButton.Clicked += OnCenterClicked;
            _stage.Add(_centerButton);

            _topBar = new VisualElement();
            _topBar.name = "aether-video-topbar";
            _topBar.pickingMode = PickingMode.Ignore;
            _topBar.style.position = Position.Absolute;
            _topBar.style.left = 0;
            _topBar.style.top = 0;
            _topBar.style.right = 0;
            _topBar.style.flexDirection = FlexDirection.Row;
            _topBar.style.alignItems = Align.Center;
            _topBar.style.flexWrap = Wrap.Wrap;
            _topBar.style.paddingTop = 12;
            _topBar.style.paddingBottom = 12;
            _topBar.style.paddingLeft = 12;
            _topBar.style.paddingRight = 12;
            _topBar.style.display = DisplayStyle.None;
            _stage.Add(_topBar);

            _liveBadge = new VisualElement();
            _liveBadge.name = "aether-video-live-badge";
            _liveBadge.pickingMode = PickingMode.Ignore;
            _liveBadge.style.flexDirection = FlexDirection.Row;
            _liveBadge.style.alignItems = Align.Center;
            _liveBadge.style.height = LiveBadgeHeight;
            _liveBadge.style.minHeight = LiveBadgeHeight;
            _liveBadge.style.paddingLeft = LiveBadgePadding;
            _liveBadge.style.paddingRight = LiveBadgePadding;
            _liveBadge.style.flexShrink = 0;
            _liveBadge.style.display = DisplayStyle.None;
            _topBar.Add(_liveBadge);

            _liveDot = new VisualElement();
            _liveDot.name = "aether-video-live-dot";
            _liveDot.pickingMode = PickingMode.Ignore;
            _liveDot.style.width = LiveDotSize;
            _liveDot.style.height = LiveDotSize;
            _liveDot.style.flexShrink = 0;
            _liveDot.style.marginRight = 6;
            _liveBadge.Add(_liveDot);

            _liveBadgeLabel = new Label(AetherVideoMessages.DefaultLiveLabel);
            _liveBadgeLabel.name = "aether-video-live-label";
            _liveBadgeLabel.pickingMode = PickingMode.Ignore;
            _liveBadge.Add(_liveBadgeLabel);

            _liveStatusLabel = new Label(AetherVideoMessages.LiveNoDvr);
            _liveStatusLabel.name = "aether-video-live-status";
            _liveStatusLabel.pickingMode = PickingMode.Ignore;
            _liveStatusLabel.style.paddingLeft = 8;
            _liveStatusLabel.style.paddingRight = 8;
            _liveStatusLabel.style.paddingTop = 4;
            _liveStatusLabel.style.paddingBottom = 4;
            _liveStatusLabel.style.flexShrink = 0;
            _liveStatusLabel.style.display = DisplayStyle.None;
            _topBar.Add(_liveStatusLabel);

            _titleLabel = new Label();
            _titleLabel.name = "aether-video-title";
            _titleLabel.pickingMode = PickingMode.Ignore;
            _titleLabel.style.paddingLeft = 10;
            _titleLabel.style.paddingRight = 10;
            _titleLabel.style.paddingTop = 4;
            _titleLabel.style.paddingBottom = 4;
            _titleLabel.style.maxWidth = 360;
            _titleLabel.style.whiteSpace = WhiteSpace.NoWrap;
            _titleLabel.style.overflow = Overflow.Hidden;
            _titleLabel.style.display = DisplayStyle.None;
            _topBar.Add(_titleLabel);

            _waitingOverlay = new VisualElement();
            _waitingOverlay.name = "aether-video-waiting";
            _waitingOverlay.pickingMode = PickingMode.Ignore;
            _waitingOverlay.style.position = Position.Absolute;
            _waitingOverlay.style.left = 0;
            _waitingOverlay.style.top = 0;
            _waitingOverlay.style.right = 0;
            _waitingOverlay.style.bottom = 0;
            _waitingOverlay.style.alignItems = Align.Center;
            _waitingOverlay.style.justifyContent = Justify.Center;
            _waitingOverlay.style.display = DisplayStyle.None;
            _stage.Add(_waitingOverlay);

            _waitingSpinner = new AetherSpinner(AetherSpinnerVariant.Orbit, theme);
            _waitingSpinner.name = "aether-video-waiting-spinner";
            _waitingOverlay.Add(_waitingSpinner);

            _waitingLabel = new Label(AetherVideoMessages.Preparing);
            _waitingLabel.name = "aether-video-waiting-label";
            _waitingLabel.pickingMode = PickingMode.Ignore;
            _waitingLabel.style.marginTop = 8;
            _waitingOverlay.Add(_waitingLabel);

            _errorOverlay = new VisualElement();
            _errorOverlay.name = "aether-video-error";
            _errorOverlay.pickingMode = PickingMode.Position;
            _errorOverlay.style.position = Position.Absolute;
            _errorOverlay.style.left = 0;
            _errorOverlay.style.top = 0;
            _errorOverlay.style.right = 0;
            _errorOverlay.style.bottom = 0;
            _errorOverlay.style.alignItems = Align.Center;
            _errorOverlay.style.justifyContent = Justify.Center;
            _errorOverlay.style.paddingLeft = 16;
            _errorOverlay.style.paddingRight = 16;
            _errorOverlay.style.paddingTop = 16;
            _errorOverlay.style.paddingBottom = 16;
            _errorOverlay.style.display = DisplayStyle.None;
            _stage.Add(_errorOverlay);

            _errorPanel = new VisualElement();
            _errorPanel.name = "aether-video-error-panel";
            _errorPanel.style.flexDirection = FlexDirection.Column;
            _errorPanel.style.alignItems = Align.Center;
            _errorPanel.style.maxWidth = 420;
            _errorOverlay.Add(_errorPanel);

            _errorAlert = new AetherAlert(string.Empty, AetherAlertTone.Danger, theme);
            _errorAlert.name = "aether-video-error-alert";
            _errorAlert.Title = AetherVideoMessages.ErrorTitle;
            _errorAlert.style.alignSelf = Align.Stretch;
            _errorPanel.Add(_errorAlert);

            _retryButton = new AetherButton(theme, AetherVideoMessages.Retry, AetherButtonVariant.Primary);
            _retryButton.name = "aether-video-retry";
            _retryButton.Clicked += button => Retry();
            _retryButton.style.marginTop = 10;
            _errorPanel.Add(_retryButton);

            _stageFocusRing = new AetherFocusRingElement(AetherFocusPlacement.Inside);
            _stageFocusRing.name = FocusRingName;
            _stage.Add(_stageFocusRing);

            _controlBar = new VisualElement();
            _controlBar.name = "aether-video-controls";
            _controlBar.pickingMode = PickingMode.Position;
            _controlBar.style.flexDirection = FlexDirection.Column;
            _controlBar.style.flexShrink = 0;
            _controlBar.style.position = Position.Relative;
            Add(_controlBar);

            _controlWash = new AetherSurfaceWashElement();
            _controlWash.name = "aether-video-controls-wash";
            _controlBar.Add(_controlWash);
            _controlWash.SendToBack();

            _timelineRow = new VisualElement();
            _timelineRow.name = "aether-video-timeline";
            _timelineRow.style.flexDirection = FlexDirection.Row;
            _timelineRow.style.alignItems = Align.Center;
            _controlBar.Add(_timelineRow);

            _elapsedLabel = new Label("--:--");
            _elapsedLabel.name = "aether-video-elapsed";
            _elapsedLabel.pickingMode = PickingMode.Ignore;
            _elapsedLabel.style.width = TimeLabelWidth;
            _elapsedLabel.style.flexShrink = 0;
            _timelineRow.Add(_elapsedLabel);

            _seekSlider = new AetherSlider(theme, 0.0, 1.0, 0.0, SeekStep);
            _seekSlider.name = "aether-video-seek";
            _seekSlider.AccessibleName = "播放进度";
            _seekSlider.style.flexGrow = 1f;
            _seekSlider.style.flexShrink = 1f;
            _seekSlider.ValueChanged += OnSeekSliderValueChanged;
            _seekSlider.RegisterCallback<PointerUpEvent>(evt => CommitSeekPreview());
            _seekSlider.RegisterCallback<PointerCancelEvent>(evt => CancelSeekPreview());
            _timelineRow.Add(_seekSlider);

            _seekBuffer = new VisualElement();
            _seekBuffer.name = "aether-video-seek-buffer";
            _seekBuffer.pickingMode = PickingMode.Ignore;
            _seekBuffer.style.position = Position.Absolute;
            _seekBuffer.style.left = 0;
            _seekBuffer.style.top = 0;
            _seekBuffer.style.bottom = 0;
            _seekBuffer.style.width = Length.Percent(0f);
            _seekSlider.TrackElement.Insert(0, _seekBuffer);

            _totalLabel = new Label("--:--");
            _totalLabel.name = "aether-video-total";
            _totalLabel.pickingMode = PickingMode.Ignore;
            _totalLabel.style.width = TotalLabelWidth;
            _totalLabel.style.flexShrink = 0;
            _timelineRow.Add(_totalLabel);

            _buttonRow = new VisualElement();
            _buttonRow.name = "aether-video-buttons";
            _buttonRow.style.flexDirection = FlexDirection.Row;
            _buttonRow.style.alignItems = Align.Center;
            _controlBar.Add(_buttonRow);

            _toggleButton = new AetherButton(theme, AetherVideoMessages.Play, AetherButtonVariant.Ghost);
            _toggleButton.name = "aether-video-toggle";
            _toggleButton.Clicked += button => Toggle();
            _buttonRow.Add(_toggleButton);

            _muteButton = new AetherButton(theme, AetherVideoMessages.Mute, AetherButtonVariant.Ghost);
            _muteButton.name = "aether-video-mute";
            _muteButton.Clicked += button => ToggleMute();
            _buttonRow.Add(_muteButton);

            _volumeSlider = new AetherSlider(theme, 0.0, VolumeSliderMax, 100.0, VolumeStep);
            _volumeSlider.name = "aether-video-volume";
            _volumeSlider.AccessibleName = "音量";
            _volumeSlider.style.width = VolumeSliderWidth;
            _volumeSlider.style.flexShrink = 0;
            _volumeSlider.ValueChanged += OnVolumeSliderValueChanged;
            _buttonRow.Add(_volumeSlider);

            _volumeLabel = new Label("100%");
            _volumeLabel.name = "aether-video-volume-label";
            _volumeLabel.pickingMode = PickingMode.Ignore;
            _volumeLabel.style.width = VolumeLabelWidth;
            _volumeLabel.style.flexShrink = 0;
            _buttonRow.Add(_volumeLabel);

            _buttonSpacer = new VisualElement();
            _buttonSpacer.name = "aether-video-buttons-spacer";
            _buttonSpacer.pickingMode = PickingMode.Ignore;
            _buttonSpacer.style.flexGrow = 1f;
            _buttonSpacer.style.flexShrink = 1f;
            _buttonRow.Add(_buttonSpacer);

            _rateButton = new AetherButton(theme, "1×", AetherButtonVariant.Ghost);
            _rateButton.name = "aether-video-rate";
            _rateButton.Clicked += button => ToggleRateMenu();
            _buttonRow.Add(_rateButton);

            _loopButton = new AetherButton(theme, AetherVideoMessages.Loop, AetherButtonVariant.Ghost);
            _loopButton.name = "aether-video-loop";
            _loopButton.Clicked += button => ToggleLoop();
            _buttonRow.Add(_loopButton);

            _fullscreenButton = new AetherButton(theme, AetherVideoMessages.Fullscreen, AetherButtonVariant.Ghost);
            _fullscreenButton.name = "aether-video-fullscreen";
            _fullscreenButton.Clicked += button => ToggleFullscreen();
            _buttonRow.Add(_fullscreenButton);

            _rateMenu = new AetherMenu(theme);
            _rateMenu.name = "aether-video-rate-menu";
            _rateMenu.style.position = Position.Absolute;
            _rateMenu.style.right = 12;
            _rateMenu.style.bottom = 68;
            _rateMenu.MinWidth = 120;
            _rateMenu.RowHeight = 32;
            _rateMenu.MaxHeight = 260;
            _rateMenu.CloseOnEscape = true;
            _rateMenu.CloseOnOutsideClick = true;
            for (int i = 0; i < _playbackRates.Count; i++)
            {
                _rateMenu.AddItem(AetherVideoFormat.FormatRate(_playbackRates[i]));
            }
            _rateMenu.SelectionChanged += OnRateMenuSelectionChanged;
            _rateMenu.OpenedChanged += OnRateMenuOpenedChanged;
            Add(_rateMenu);

            _stage.RegisterCallback<ClickEvent>(evt =>
            {
                if (!_disposed && evt.target == _stage)
                {
                    Toggle();
                }
            });
            _stage.RegisterCallback<FocusInEvent>(evt =>
            {
                _stageKeyboardFocus = true;
                RefreshUI();
            });
            _stage.RegisterCallback<FocusOutEvent>(evt =>
            {
                _stageKeyboardFocus = false;
                RefreshUI();
            });
            _stage.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (HandleKeyDown(evt.keyCode))
                {
                    evt.StopPropagation();
                }
            });
            RegisterCallback<KeyDownEvent>(evt =>
            {
                if (_disposed)
                {
                    return;
                }
                if (_rateMenu != null && _rateMenu.IsOpen && evt.keyCode == KeyCode.Escape)
                {
                    CloseRateMenu(true);
                    evt.StopPropagation();
                    return;
                }
                if (evt.target != _stage && HandleKeyDown(evt.keyCode))
                {
                    evt.StopPropagation();
                }
            });
            RegisterCallback<AttachToPanelEvent>(evt => StartPolling());
            RegisterCallback<DetachFromPanelEvent>(evt => StopPolling());

            AttachBackend(new AetherUnityVideoBackend());
            RefreshLiveStateInternal();
            RefreshStyle();
        }

        public AetherVideoPlayer(AetherTheme theme, string sourceUrl)
            : this(theme)
        {
            if (sourceUrl != null)
            {
                SetSource(sourceUrl);
            }
        }

        public AetherVideoPlayer(AetherTheme theme, string sourceUrl, AetherVideoLiveMode liveMode)
            : this(theme)
        {
            SetLiveMode(liveMode);
            if (sourceUrl != null)
            {
                SetSource(sourceUrl);
            }
        }

        public event Action<bool> PlaybackChanged;
        public event Action<double> TimeChanged;
        public event Action<string> ErrorOccurred;
        public event Action<bool> LiveStateChanged;
        public event Action Prepared;
        public event Action LoopPointReached;
        public event Action<double> SeekCompleted;
        public event Action<float> VolumeChanged;
        public event Action<bool> MutedChanged;
        public event Action<float> RateChanged;
        public event Action<bool> LoopChanged;
        public event Action<bool> FullscreenChanged;
        public event Action SourceChanged;

        public Func<bool, bool> FullscreenHandler { get; set; }

        public string AccessibleRole
        {
            get { return "group"; }
        }

        public IAetherVideoBackend Backend
        {
            get { return _backend; }
        }

        public bool BackendAvailable
        {
            get { return _backend != null && _backend.IsAvailable; }
        }

        public string BackendName
        {
            get { return _backend != null ? _backend.Name : string.Empty; }
        }

        public bool IsPlaying
        {
            get { return _isPlaying; }
        }

        public bool IsPrepared
        {
            get { return _isPrepared; }
        }

        public bool IsPreparing
        {
            get { return _isPreparing; }
        }

        public bool IsEnded
        {
            get { return _ended; }
        }

        public bool IsLive
        {
            get { return _isLive; }
        }

        public bool HasDvrWindow
        {
            get { return false; }
        }

        public AetherVideoLiveMode LiveMode
        {
            get { return _liveMode; }
        }

        public string LiveDetectionReason
        {
            get { return _liveDetectionReason; }
        }

        public string LiveLabel
        {
            get { return _liveLabel; }
            set
            {
                string next = string.IsNullOrWhiteSpace(value) ? AetherVideoMessages.DefaultLiveLabel : value.Trim();
                if (_liveLabel == next)
                {
                    return;
                }
                _liveLabel = next;
                RefreshUI();
            }
        }

        public string LiveStatusText
        {
            get { return _liveStatusText; }
            set
            {
                string next = value ?? string.Empty;
                if (_liveStatusText == next)
                {
                    return;
                }
                _liveStatusText = next;
                RefreshUI();
            }
        }

        public bool LiveBadgeVisible
        {
            get { return _isLive; }
        }

        public double CurrentTime
        {
            get { return _currentTime; }
        }

        public double Duration
        {
            get { return _duration; }
        }

        public double BufferedEnd
        {
            get { return _bufferedEnd; }
        }

        public string Error
        {
            get { return _error; }
        }

        public bool HasError
        {
            get { return !string.IsNullOrEmpty(_error); }
        }

        public bool IsDisposed
        {
            get { return _disposed; }
        }

        public AetherVideoPlaybackState PlaybackState
        {
            get
            {
                if (HasError)
                {
                    return AetherVideoPlaybackState.Error;
                }
                if (_isPreparing)
                {
                    return AetherVideoPlaybackState.Preparing;
                }
                if (_isPlaying)
                {
                    return AetherVideoPlaybackState.Playing;
                }
                if (_ended)
                {
                    return AetherVideoPlaybackState.Ended;
                }
                if (_sourceKind != AetherVideoSourceKind.None)
                {
                    return AetherVideoPlaybackState.Paused;
                }
                return AetherVideoPlaybackState.Idle;
            }
        }

        public float Volume
        {
            get { return _volume; }
        }

        public bool Muted
        {
            get { return _muted; }
        }

        public float PlaybackRate
        {
            get { return _playbackRate; }
        }

        public IReadOnlyList<float> PlaybackRates
        {
            get { return _playbackRates; }
        }

        public bool Loop
        {
            get { return _loop; }
        }

        public bool IsFullscreen
        {
            get { return _fullscreen; }
        }

        public string Title
        {
            get { return _title; }
            set
            {
                string next = value ?? string.Empty;
                if (_title == next)
                {
                    return;
                }
                _title = next;
                RefreshUI();
            }
        }

        public Texture2D PosterTexture
        {
            get { return _posterTexture; }
        }

        public AetherVideoSourceKind SourceKind
        {
            get { return _sourceKind; }
        }

        public string SourceUrl
        {
            get { return _sourceUrl; }
        }

        public object VideoClip
        {
            get { return _videoClip; }
        }

        public RenderTexture RenderTexture
        {
            get { return _renderTexture; }
        }

        public int RenderWidth
        {
            get { return _renderWidth; }
        }

        public int RenderHeight
        {
            get { return _renderHeight; }
        }

        public bool VideoVisible { get; private set; }
        public bool PosterVisible { get; private set; }
        public Color StageColor { get; private set; }
        public Color ControlBarFillColor { get; private set; }
        public Color SeekBufferColor { get; private set; }
        public Color TopBarFillColor { get; private set; }
        public Color GlassTextColor { get; private set; }
        public Color LiveBadgeFillColor { get; private set; }
        public Color LiveBadgeTextColor { get; private set; }
        public Color LiveDotColor { get; private set; }
        public Color LabelColor { get; private set; }
        public Color MutedLabelColor { get; private set; }
        public Color PlaceholderColor { get; private set; }
        public Color PlaceholderTintColor { get; private set; }
        public Color PlaceholderPairColor { get; private set; }
        public int StageRadiusPx { get; private set; }
        public int ControlBarRadiusPx { get; private set; }
        public int ControlBarPaddingPx { get; private set; }
        public int ControlBarGapPx { get; private set; }
        public int LiveBadgeRadiusPx { get; private set; }
        public int EffectiveTransitionMs
        {
            get { return TransitionDurationMs; }
        }

        public VisualElement StageElement
        {
            get { return _stage; }
        }

        public Image VideoImage
        {
            get { return _videoImage; }
        }

        public VisualElement PosterImageElement
        {
            get { return _posterImage; }
        }

        public VisualElement PosterPlaceholderElement
        {
            get { return _placeholder; }
        }

        public AetherVideoCenterButton CenterPlayButton
        {
            get { return _centerButton; }
        }

        public VisualElement TopBarElement
        {
            get { return _topBar; }
        }

        public Label TitleLabel
        {
            get { return _titleLabel; }
        }

        public VisualElement LiveBadgeElement
        {
            get { return _liveBadge; }
        }

        public VisualElement LiveDotElement
        {
            get { return _liveDot; }
        }

        public Label LiveBadgeLabel
        {
            get { return _liveBadgeLabel; }
        }

        public Label LiveStatusLabel
        {
            get { return _liveStatusLabel; }
        }

        public VisualElement ControlBarElement
        {
            get { return _controlBar; }
        }

        public AetherSurfaceWashElement ControlWash
        {
            get { return _controlWash; }
        }

        public AetherSlider SeekSlider
        {
            get { return _seekSlider; }
        }

        public VisualElement SeekBufferElement
        {
            get { return _seekBuffer; }
        }

        public Label ElapsedLabel
        {
            get { return _elapsedLabel; }
        }

        public Label TotalLabel
        {
            get { return _totalLabel; }
        }

        public AetherButton ToggleButton
        {
            get { return _toggleButton; }
        }

        public AetherButton MuteButton
        {
            get { return _muteButton; }
        }

        public AetherSlider VolumeSlider
        {
            get { return _volumeSlider; }
        }

        public Label VolumeLabel
        {
            get { return _volumeLabel; }
        }

        public AetherButton RateButton
        {
            get { return _rateButton; }
        }

        public AetherMenu RateMenu
        {
            get { return _rateMenu; }
        }

        public AetherButton LoopButton
        {
            get { return _loopButton; }
        }

        public AetherButton FullscreenButton
        {
            get { return _fullscreenButton; }
        }

        public VisualElement WaitingElement
        {
            get { return _waitingOverlay; }
        }

        public AetherSpinner WaitingSpinner
        {
            get { return _waitingSpinner; }
        }

        public Label WaitingLabel
        {
            get { return _waitingLabel; }
        }

        public VisualElement ErrorOverlayElement
        {
            get { return _errorOverlay; }
        }

        public AetherAlert ErrorAlert
        {
            get { return _errorAlert; }
        }

        public AetherButton RetryButton
        {
            get { return _retryButton; }
        }

        public AetherFocusRingElement StageFocusRing
        {
            get { return _stageFocusRing; }
        }

        public override void SetTheme(AetherTheme theme)
        {
            base.SetTheme(theme);
            ApplyChildThemes();
            RefreshStyle();
        }

        public override void SetOverrides(AetherOverrides overrides)
        {
            base.SetOverrides(overrides);
            RefreshStyle();
        }

        public bool Prepare()
        {
            if (!Enter())
            {
                return false;
            }
            try
            {
                if (_sourceKind == AetherVideoSourceKind.None)
                {
                    SetErrorInternal(AetherVideoMessages.NoSource);
                    return false;
                }
                if (_backend == null || !_backend.IsAvailable)
                {
                    SetErrorInternal(AetherVideoMessages.ModuleUnavailable);
                    return false;
                }
                ClearErrorInternal();
                EnsureRenderTexture();
                _backend.SetTarget(_renderTexture);
                ApplyBackendAudioAndRate();
                if (_isPreparing)
                {
                    RefreshUI();
                    return true;
                }
                _isPreparing = true;
                _isPrepared = false;
                _ended = false;
                _backend.Prepare();
                SyncStateInternal(true);
                if (_disposed)
                {
                    return false;
                }
                RefreshUI();
                return !HasError;
            }
            finally
            {
                Exit();
            }
        }

        public bool Play()
        {
            if (!Enter())
            {
                return false;
            }
            try
            {
                if (_sourceKind == AetherVideoSourceKind.None)
                {
                    SetErrorInternal(AetherVideoMessages.NoSource);
                    return false;
                }
                if (_backend == null || !_backend.IsAvailable)
                {
                    SetErrorInternal(AetherVideoMessages.ModuleUnavailable);
                    return false;
                }
                if (HasError)
                {
                    ClearErrorInternal();
                }
                EnsureRenderTexture();
                _backend.SetTarget(_renderTexture);
                ApplyBackendAudioAndRate();
                if (_ended)
                {
                    _ended = false;
                    _currentTime = 0.0;
                    _backend.Seek(0.0);
                }
                if (!_isPrepared)
                {
                    _playWhenPrepared = true;
                    if (!_isPreparing)
                    {
                        _isPreparing = true;
                        _backend.Prepare();
                    }
                    SyncStateInternal(true);
                    if (_disposed)
                    {
                        return false;
                    }
                    RefreshUI();
                    return !HasError;
                }
                _playWhenPrepared = false;
                _backend.Play();
                SyncStateInternal(true);
                if (_disposed)
                {
                    return false;
                }
                RefreshUI();
                return !HasError;
            }
            finally
            {
                Exit();
            }
        }

        public bool Pause()
        {
            if (!Enter())
            {
                return false;
            }
            try
            {
                if (_backend == null || !_backend.IsAvailable)
                {
                    return false;
                }
                _playWhenPrepared = false;
                _backend.Pause();
                SyncStateInternal(true);
                if (_disposed)
                {
                    return false;
                }
                RefreshUI();
                return !_isPlaying;
            }
            finally
            {
                Exit();
            }
        }

        public bool Toggle()
        {
            if (_disposed || !enabledSelf)
            {
                return false;
            }
            return _isPlaying ? Pause() : Play();
        }

        public bool Stop()
        {
            if (!Enter())
            {
                return false;
            }
            try
            {
                if (_backend == null || !_backend.IsAvailable)
                {
                    return false;
                }
                _playWhenPrepared = false;
                _ended = false;
                _pendingSeekPreview = double.NaN;
                _wasSeekingDrag = false;
                _backend.Stop();
                SyncStateInternal(true);
                if (_disposed)
                {
                    return false;
                }
                RefreshUI();
                return true;
            }
            finally
            {
                Exit();
            }
        }

        public bool Retry()
        {
            if (!Enter())
            {
                return false;
            }
            try
            {
                if (_sourceKind == AetherVideoSourceKind.None)
                {
                    SetErrorInternal(AetherVideoMessages.NoSource);
                    return false;
                }
                if (_backend == null || !_backend.IsAvailable)
                {
                    SetErrorInternal(AetherVideoMessages.ModuleUnavailable);
                    return false;
                }
                ClearErrorInternal();
                _ended = false;
                EnsureRenderTexture();
                _backend.SetTarget(_renderTexture);
                ApplyBackendAudioAndRate();
                if (_isPrepared || _backend.IsPrepared)
                {
                    _isPrepared = true;
                    _isPreparing = false;
                    _backend.Play();
                }
                else
                {
                    _playWhenPrepared = true;
                    _isPreparing = true;
                    _backend.Prepare();
                }
                SyncStateInternal(true);
                if (_disposed)
                {
                    return false;
                }
                RefreshUI();
                return !HasError;
            }
            finally
            {
                Exit();
            }
        }

        public bool Seek(double seconds)
        {
            if (!Enter())
            {
                return false;
            }
            try
            {
                return SeekInternal(seconds);
            }
            finally
            {
                Exit();
            }
        }

        public bool SeekBy(double delta)
        {
            if (_disposed || double.IsNaN(delta) || double.IsInfinity(delta))
            {
                return false;
            }
            return Seek(_currentTime + delta);
        }

        public bool CommitSeekPreview()
        {
            if (!Enter())
            {
                return false;
            }
            try
            {
                return CommitSeekPreviewInternal();
            }
            finally
            {
                Exit();
            }
        }

        public float SetVolume(float volume)
        {
            if (_disposed)
            {
                return _volume;
            }
            if (!Enter())
            {
                return _volume;
            }
            try
            {
                ApplyVolumeInternal(volume);
                return _volume;
            }
            finally
            {
                Exit();
            }
        }

        public bool SetMuted(bool muted)
        {
            if (_disposed)
            {
                return _muted;
            }
            if (!Enter())
            {
                return _muted;
            }
            try
            {
                ApplyMutedInternal(muted);
                return _muted;
            }
            finally
            {
                Exit();
            }
        }

        public bool ToggleMute()
        {
            if (_disposed)
            {
                return _muted;
            }
            if (!Enter())
            {
                return _muted;
            }
            try
            {
                if (_muted || _volume <= 0f)
                {
                    if (_volume <= 0f)
                    {
                        ApplyVolumeInternal(0.5f);
                    }
                    ApplyMutedInternal(false);
                }
                else
                {
                    ApplyMutedInternal(true);
                }
                RefreshUI();
                return _muted;
            }
            finally
            {
                Exit();
            }
        }

        public float SetPlaybackRate(float rate)
        {
            if (_disposed)
            {
                return _playbackRate;
            }
            if (!Enter())
            {
                return _playbackRate;
            }
            try
            {
                ApplyPlaybackRateInternal(rate);
                return _playbackRate;
            }
            finally
            {
                Exit();
            }
        }

        public bool SetLoop(bool loop)
        {
            if (_disposed)
            {
                return _loop;
            }
            if (!Enter())
            {
                return _loop;
            }
            try
            {
                ApplyLoopInternal(loop);
                return _loop;
            }
            finally
            {
                Exit();
            }
        }

        public bool ToggleLoop()
        {
            if (_disposed)
            {
                return _loop;
            }
            if (!Enter())
            {
                return _loop;
            }
            try
            {
                ApplyLoopInternal(!_loop);
                return _loop;
            }
            finally
            {
                Exit();
            }
        }

        public bool SetSource(string url)
        {
            if (!Enter())
            {
                return false;
            }
            try
            {
                if (string.IsNullOrWhiteSpace(url))
                {
                    return false;
                }
                string next = url.Trim();
                bool wasPlaying = _isPlaying;
                _sourceKind = AetherVideoSourceKind.Url;
                _sourceUrl = next;
                _videoClip = null;
                ResetSourceState();
                if (_backend != null && _backend.IsAvailable)
                {
                    EnsureRenderTexture();
                    _backend.SetTarget(_renderTexture);
                    ApplyBackendAudioAndRate();
                    _backend.SetSourceUrl(next);
                }
                RefreshLiveStateInternal();
                if (_disposed)
                {
                    return false;
                }
                RefreshUI();
                if (wasPlaying && PlaybackChanged != null)
                {
                    PlaybackChanged(false);
                }
                if (SourceChanged != null)
                {
                    SourceChanged();
                }
                return true;
            }
            finally
            {
                Exit();
            }
        }

        public bool SetVideoClip(object videoClip)
        {
            if (!Enter())
            {
                return false;
            }
            try
            {
                if (videoClip != null
                    && _backend is AetherUnityVideoBackend
                    && AetherUnityVideoBackend.IsSupported
                    && !AetherUnityVideoBackend.IsVideoClip(videoClip))
                {
                    SetErrorInternal(AetherVideoMessages.InvalidClip);
                    return false;
                }
                bool wasPlaying = _isPlaying;
                _videoClip = videoClip;
                _sourceUrl = string.Empty;
                _sourceKind = videoClip == null ? AetherVideoSourceKind.None : AetherVideoSourceKind.Clip;
                ResetSourceState();
                if (_backend != null && _backend.IsAvailable)
                {
                    if (videoClip != null)
                    {
                        EnsureRenderTexture();
                        _backend.SetTarget(_renderTexture);
                        ApplyBackendAudioAndRate();
                        _backend.SetClip(videoClip);
                    }
                    else
                    {
                        _backend.ClearSource();
                    }
                }
                RefreshLiveStateInternal();
                if (_disposed)
                {
                    return false;
                }
                RefreshUI();
                if (wasPlaying && PlaybackChanged != null)
                {
                    PlaybackChanged(false);
                }
                if (SourceChanged != null)
                {
                    SourceChanged();
                }
                return true;
            }
            finally
            {
                Exit();
            }
        }

        public bool ClearSource()
        {
            if (!Enter())
            {
                return false;
            }
            try
            {
                bool wasPlaying = _isPlaying;
                _sourceKind = AetherVideoSourceKind.None;
                _sourceUrl = string.Empty;
                _videoClip = null;
                ResetSourceState();
                if (_backend != null && _backend.IsAvailable)
                {
                    _backend.ClearSource();
                }
                RefreshLiveStateInternal();
                if (_disposed)
                {
                    return false;
                }
                RefreshUI();
                if (wasPlaying && PlaybackChanged != null)
                {
                    PlaybackChanged(false);
                }
                if (SourceChanged != null)
                {
                    SourceChanged();
                }
                return true;
            }
            finally
            {
                Exit();
            }
        }

        public bool SetLive(bool live)
        {
            return SetLiveMode(live ? AetherVideoLiveMode.True : AetherVideoLiveMode.False);
        }

        public bool SetLiveMode(AetherVideoLiveMode mode)
        {
            if (!Enter())
            {
                return _isLive;
            }
            try
            {
                if (mode != AetherVideoLiveMode.Auto
                    && mode != AetherVideoLiveMode.True
                    && mode != AetherVideoLiveMode.False)
                {
                    mode = AetherVideoLiveMode.Auto;
                }
                _liveMode = mode;
                RefreshLiveStateInternal();
                if (_disposed)
                {
                    return _isLive;
                }
                RefreshUI();
                return _isLive;
            }
            finally
            {
                Exit();
            }
        }

        public bool SetLive(string key)
        {
            return SetLiveMode(AetherVideoLiveModes.FromKey(key));
        }

        public bool ClearLiveOverride()
        {
            return SetLiveMode(AetherVideoLiveMode.Auto);
        }

        public bool SetFullscreen(bool fullscreen)
        {
            if (!Enter())
            {
                return _fullscreen;
            }
            try
            {
                ApplyFullscreenInternal(fullscreen);
                return _fullscreen;
            }
            finally
            {
                Exit();
            }
        }

        public bool ToggleFullscreen()
        {
            if (!Enter())
            {
                return _fullscreen;
            }
            try
            {
                ApplyFullscreenInternal(!_fullscreen);
                return _fullscreen;
            }
            finally
            {
                Exit();
            }
        }

        public bool RequestFullscreen()
        {
            return SetFullscreen(true);
        }

        public bool ExitFullscreen()
        {
            return SetFullscreen(false);
        }

        public bool ToggleRateMenu()
        {
            if (_disposed || _isLive)
            {
                return false;
            }
            if (!Enter())
            {
                return false;
            }
            try
            {
                if (_rateMenu == null)
                {
                    return false;
                }
                if (_rateMenu.IsOpen)
                {
                    CloseRateMenuInternal();
                }
                else
                {
                    SyncRateMenuSelection();
                    _rateMenu.Open();
                }
                RefreshUI();
                return _rateMenu != null && _rateMenu.IsOpen;
            }
            finally
            {
                Exit();
            }
        }

        public bool OpenRateMenu()
        {
            if (_disposed || _isLive)
            {
                return false;
            }
            if (!Enter())
            {
                return false;
            }
            try
            {
                SyncRateMenuSelection();
                _rateMenu.Open();
                RefreshUI();
                return _rateMenu != null && _rateMenu.IsOpen;
            }
            finally
            {
                Exit();
            }
        }

        public bool CloseRateMenu(bool returnFocus = false)
        {
            if (_disposed)
            {
                return false;
            }
            if (!Enter())
            {
                return false;
            }
            try
            {
                bool wasOpen = _rateMenu != null && _rateMenu.IsOpen;
                CloseRateMenuInternal();
                RefreshUI();
                return wasOpen;
            }
            finally
            {
                Exit();
            }
        }

        public bool HandleKeyDown(KeyCode keyCode)
        {
            if (_disposed || !enabledSelf)
            {
                return false;
            }
            switch (keyCode)
            {
                case KeyCode.Space:
                case KeyCode.K:
                    if (_isPlaying)
                    {
                        Pause();
                    }
                    else
                    {
                        Play();
                    }
                    return true;
                case KeyCode.LeftArrow:
                    SeekBy(-KeyboardSeekSeconds);
                    return true;
                case KeyCode.RightArrow:
                    SeekBy(KeyboardSeekSeconds);
                    return true;
                case KeyCode.UpArrow:
                    AdjustVolume(KeyboardVolumeStep);
                    return true;
                case KeyCode.DownArrow:
                    AdjustVolume(-KeyboardVolumeStep);
                    return true;
                case KeyCode.M:
                    ToggleMute();
                    return true;
                case KeyCode.F:
                    ToggleFullscreen();
                    return true;
                case KeyCode.Home:
                    if (!_isLive)
                    {
                        Seek(0.0);
                    }
                    return true;
                case KeyCode.End:
                    if (!_isLive && _duration > 0.0)
                    {
                        Seek(_duration);
                    }
                    return true;
                case KeyCode.Escape:
                    if (_rateMenu != null && _rateMenu.IsOpen)
                    {
                        CloseRateMenu(true);
                        return true;
                    }
                    return false;
                default:
                    return false;
            }
        }

        public void Sync()
        {
            if (_disposed)
            {
                return;
            }
            if (!Enter())
            {
                return;
            }
            try
            {
                SyncStateInternal(true);
                if (_wasSeekingDrag && _seekSlider != null && !_seekSlider.IsDragging)
                {
                    CommitSeekPreviewInternal();
                }
                if (!_disposed)
                {
                    RefreshUI();
                }
            }
            finally
            {
                Exit();
            }
        }

        public void SetTitle(string title)
        {
            Title = title;
        }

        public void SetPoster(Texture2D texture)
        {
            if (_disposed)
            {
                return;
            }
            _posterTexture = texture;
            if (_posterImage != null)
            {
                if (texture != null)
                {
                    _posterImage.style.backgroundImage = new StyleBackground(texture);
                    _posterImage.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
                }
                else
                {
                    _posterImage.style.backgroundImage = default(StyleBackground);
                }
            }
            RefreshUI();
        }

        public void SetRenderResolution(int width, int height)
        {
            if (_disposed)
            {
                return;
            }
            int nextWidth = Mathf.Max(1, width);
            int nextHeight = Mathf.Max(1, height);
            if (nextWidth == _renderWidth && nextHeight == _renderHeight)
            {
                return;
            }
            _renderWidth = nextWidth;
            _renderHeight = nextHeight;
            if (_renderTexture != null)
            {
                ReleaseRenderTexture();
                EnsureRenderTexture();
                if (_backend != null && _backend.IsAvailable)
                {
                    _backend.SetTarget(_renderTexture);
                }
                RefreshUI();
            }
        }

        public bool SetBackend(IAetherVideoBackend backend)
        {
            if (!Enter())
            {
                return false;
            }
            try
            {
                if (_backend == backend)
                {
                    RefreshUI();
                    return true;
                }
                DetachBackend(true);
                IAetherVideoBackend next = backend ?? new AetherUnityVideoBackend();
                AttachBackend(next);
                _error = string.Empty;
                _isPlaying = next.IsPlaying;
                _isPrepared = next.IsPrepared;
                _isPreparing = next.IsPreparing;
                _ended = false;
                _duration = next.Duration;
                _currentTime = next.CurrentTime;
                _bufferedEnd = next.BufferedEnd;
                RefreshLiveStateInternal();
                if (_disposed)
                {
                    return false;
                }
                RefreshUI();
                return true;
            }
            finally
            {
                Exit();
            }
        }

        public void SetShowStageFocusRing(bool show)
        {
            _showStageFocusRing = show;
            RefreshUI();
        }

        public AetherMeshData BuildPlaceholderMesh(Rect rect)
        {
            AetherMeshAccumulator accumulator = new AetherMeshAccumulator();
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return AetherMeshData.Empty();
            }
            Vector2 tl = new Vector2(rect.x, rect.y);
            Vector2 tr = new Vector2(rect.x + rect.width, rect.y);
            Vector2 br = new Vector2(rect.x + rect.width, rect.y + rect.height);
            Vector2 bl = new Vector2(rect.x, rect.y + rect.height);
            accumulator.AddQuad(tl, PlaceholderColor, tr, PlaceholderColor, br, PlaceholderColor, bl, PlaceholderColor);

            float cx = rect.x + rect.width * 0.5f;
            float cy = rect.y + rect.height * 0.5f;
            Color tint = AetherColor.WithAlpha(PlaceholderTintColor, ThemeMode == AetherThemeMode.Dark ? 0.24f : 0.16f);
            Color pair = AetherColor.WithAlpha(PlaceholderPairColor, ThemeMode == AetherThemeMode.Dark ? 0.20f : 0.14f);
            Vector2 top = new Vector2(cx, rect.y);
            accumulator.AddTriangle(tl, tint, top, Color.clear, bl, Color.clear);
            accumulator.AddTriangle(br, pair, new Vector2(rect.x + rect.width, rect.y), Color.clear, top, Color.clear);
            Vector2 inset = new Vector2(rect.width * 0.12f, rect.height * 0.12f);
            Vector2 p0 = new Vector2(tl.x + inset.x, bl.y - inset.y);
            Vector2 p1 = new Vector2(cx, cy - rect.height * 0.10f);
            Vector2 p2 = new Vector2(br.x - inset.x, tr.y + inset.y);
            Vector2 p3 = new Vector2(cx, cy + rect.height * 0.10f);
            accumulator.AddQuad(p0, tint, p1, pair, p2, tint, p3, pair);
            Vector2 bottom = new Vector2(cx, rect.y + rect.height);
            accumulator.AddTriangle(bl, tint, bottom, Color.clear, br, Color.clear);
            accumulator.AddTriangle(tl, Color.clear, new Vector2(cx, rect.y), pair, tr, Color.clear);
            return accumulator.ToMesh();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            _reentrant = false;
            StopPolling();
            if (_rateMenu != null && _rateMenu.IsOpen)
            {
                _rateMenu.Close();
            }
            if (_centerButton != null)
            {
                _centerButton.SetPressed(false);
            }
            DetachBackend(true);
            ReleaseRenderTexture();
            _isPlaying = false;
            _isPrepared = false;
            _isPreparing = false;
            _ended = false;
            _playWhenPrepared = false;
            _pendingSeekPreview = double.NaN;
            _wasSeekingDrag = false;
            PlaybackChanged = null;
            TimeChanged = null;
            ErrorOccurred = null;
            LiveStateChanged = null;
            Prepared = null;
            LoopPointReached = null;
            SeekCompleted = null;
            VolumeChanged = null;
            MutedChanged = null;
            RateChanged = null;
            LoopChanged = null;
            FullscreenChanged = null;
            SourceChanged = null;
            if (_stage != null)
            {
                _stage.pickingMode = PickingMode.Ignore;
            }
            if (_controlBar != null)
            {
                _controlBar.pickingMode = PickingMode.Ignore;
            }
            RefreshUI();
        }

        protected override void ClearInteractionState()
        {
            if (_rateMenu != null && _rateMenu.IsOpen)
            {
                _rateMenu.Close();
            }
            _pendingSeekPreview = double.NaN;
            _wasSeekingDrag = false;
            if (_centerButton != null)
            {
                _centerButton.SetPressed(false);
            }
            if (_seekSlider != null && _seekSlider.IsDragging)
            {
                _seekSlider.SetDragging(false);
            }
        }

        protected override void OnRefreshStyle()
        {
            ApplyBaseSurface(true, true, ResolveColor(AetherColorRole.Mist), ResolveColor(AetherColorRole.Peach));
            AetherSurfaceApplication application = SurfaceApplication;
            AetherSurfaceResolution resolution = application.Resolution;
            int panelRadius = ResolveRadius(AetherRadiusShape.Panel);
            int controlRadius = ResolveRadius(AetherRadiusShape.Control);
            int microRadius = ResolveRadius(AetherRadiusShape.Micro);
            StageRadiusPx = panelRadius;
            ControlBarRadiusPx = controlRadius;
            LiveBadgeRadiusPx = microRadius;
            switch (Theme.Density)
            {
                case AetherDensity.Compact:
                    ControlBarPaddingPx = ControlBarPaddingCompact;
                    ControlBarGapPx = ControlBarGapCompact;
                    break;
                case AetherDensity.Spacious:
                    ControlBarPaddingPx = ControlBarPaddingSpacious;
                    ControlBarGapPx = ControlBarGapSpacious;
                    break;
                default:
                    ControlBarPaddingPx = ControlBarPaddingComfortable;
                    ControlBarGapPx = ControlBarGapComfortable;
                    break;
            }

            StageColor = AetherColor.Mix(
                ResolveColor(AetherColorRole.Surface),
                Color.black,
                ThemeMode == AetherThemeMode.Dark ? 0.55f : 0.82f);
            PlaceholderTintColor = ResolveColor(AetherColorRole.Mist);
            PlaceholderPairColor = ResolveColor(AetherColorRole.Peach);
            PlaceholderColor = AetherColor.Mix(
                StageColor,
                ResolveColor(AetherColorRole.Mist),
                ThemeMode == AetherThemeMode.Dark ? 0.22f : 0.12f);

            if (_stage != null)
            {
                AetherStyle.SetRadius(_stage, StageRadiusPx);
                AetherStyle.SetBorderless(_stage);
                _stage.style.backgroundColor = StageColor;
            }
            if (_stageWash != null)
            {
                bool showWash = !HighContrast;
                if (showWash)
                {
                    _stageWash.Configure(
                        StageRadiusPx,
                        ResolveColor(AetherColorRole.Mist),
                        ResolveColor(AetherColorRole.Peach),
                        resolution.WashStartOpacity,
                        resolution.WashMiddleOpacity,
                        resolution.WashEndOpacity,
                        AetherTokens.HighlightColor(ThemeMode),
                        AetherTokens.HighlightOpacity(ThemeMode) * 0.7f);
                }
                _stageWash.SetActive(showWash);
            }

            ControlBarFillColor = AetherStyle.Over(
                application.FillColor,
                ResolveColor(AetherColorRole.Mist),
                ThemeMode == AetherThemeMode.Dark ? 0.16f : 0.10f);
            if (HighContrast)
            {
                ControlBarFillColor = AetherColor.WithAlpha(ResolveColor(AetherColorRole.Surface), 1f);
            }
            if (_controlBar != null)
            {
                AetherStyle.SetRadius(_controlBar, ControlBarRadiusPx);
                AetherStyle.SetBorderless(_controlBar);
                _controlBar.style.backgroundColor = ControlBarFillColor;
                _controlBar.style.paddingLeft = ControlBarPaddingPx;
                _controlBar.style.paddingRight = ControlBarPaddingPx;
                _controlBar.style.paddingTop = ControlBarPaddingPx;
                _controlBar.style.paddingBottom = ControlBarPaddingPx;
                AetherStyle.ApplyTransitions(_controlBar, TransitionDurationMs);
            }
            if (_controlWash != null)
            {
                bool showWash = !HighContrast;
                if (showWash)
                {
                    _controlWash.Configure(
                        ControlBarRadiusPx,
                        ResolveColor(AetherColorRole.Mist),
                        ResolveColor(AetherColorRole.Peach),
                        resolution.WashStartOpacity,
                        resolution.WashMiddleOpacity,
                        resolution.WashEndOpacity,
                        AetherTokens.HighlightColor(ThemeMode),
                        AetherTokens.HighlightOpacity(ThemeMode));
                }
                _controlWash.SetActive(showWash);
            }

            bool translucent = resolution.Translucent;
            TopBarFillColor = translucent
                ? AetherColor.WithAlpha(AetherColor.FromHex("#0b1220"), 0.62f)
                : ResolveColor(AetherColorRole.Surface);
            GlassTextColor = translucent
                ? AetherColor.FromHex("#f2f6ff")
                : ResolveColor(AetherColorRole.Text);
            LiveBadgeFillColor = translucent
                ? AetherColor.WithAlpha(AetherColor.FromHex("#0b1220"), 0.62f)
                : AetherColor.WithAlpha(ResolveColor(AetherColorRole.DangerSoft), resolution.StatusOpacity);
            LiveBadgeTextColor = translucent
                ? AetherColor.FromHex("#ffd5dc")
                : ResolveColor(AetherColorRole.Danger);
            LiveDotColor = translucent
                ? AetherColor.FromHex("#ff6b7d")
                : ResolveColor(AetherColorRole.Danger);
            LabelColor = ResolveColor(AetherColorRole.Text);
            MutedLabelColor = ResolveColor(AetherColorRole.Muted);

            if (_liveBadge != null)
            {
                AetherStyle.SetRadius(_liveBadge, LiveBadgeRadiusPx);
                AetherStyle.SetBorderless(_liveBadge);
                _liveBadge.style.backgroundColor = LiveBadgeFillColor;
                _liveBadge.style.marginRight = ControlBarGapPx;
                AetherStyle.ApplyTransitions(_liveBadge, TransitionDurationMs);
            }
            if (_liveDot != null)
            {
                AetherStyle.SetRadius(_liveDot, LiveDotSize / 2);
                AetherStyle.SetBorderless(_liveDot);
                _liveDot.style.backgroundColor = LiveDotColor;
            }
            if (_liveBadgeLabel != null)
            {
                AetherStyle.ApplyText(_liveBadgeLabel, ResolveTypography(AetherTypographyRole.Caption), LiveBadgeTextColor);
                _liveBadgeLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            }
            if (_liveStatusLabel != null)
            {
                AetherStyle.ApplyText(_liveStatusLabel, ResolveTypography(AetherTypographyRole.Caption), GlassTextColor);
                AetherStyle.SetRadius(_liveStatusLabel, LiveBadgeRadiusPx);
                AetherStyle.SetBorderless(_liveStatusLabel);
                _liveStatusLabel.style.backgroundColor = TopBarFillColor;
                _liveStatusLabel.style.marginRight = ControlBarGapPx;
            }
            if (_titleLabel != null)
            {
                AetherStyle.ApplyText(_titleLabel, ResolveTypography(AetherTypographyRole.Control), GlassTextColor);
                _titleLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
                AetherStyle.SetRadius(_titleLabel, ControlBarRadiusPx);
                AetherStyle.SetBorderless(_titleLabel);
                _titleLabel.style.backgroundColor = TopBarFillColor;
                _titleLabel.style.marginRight = ControlBarGapPx;
            }
            if (_waitingLabel != null)
            {
                AetherStyle.ApplyText(_waitingLabel, ResolveTypography(AetherTypographyRole.Body), GlassTextColor);
                _waitingLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            }
            if (_errorPanel != null)
            {
                _errorPanel.style.backgroundColor = TopBarFillColor;
                _errorPanel.style.paddingLeft = 12;
                _errorPanel.style.paddingRight = 12;
                _errorPanel.style.paddingTop = 12;
                _errorPanel.style.paddingBottom = 12;
                AetherStyle.SetRadius(_errorPanel, ControlBarRadiusPx);
                AetherStyle.SetBorderless(_errorPanel);
            }
            if (_elapsedLabel != null)
            {
                AetherStyle.ApplyText(_elapsedLabel, ResolveTypography(AetherTypographyRole.Caption), MutedLabelColor);
                _elapsedLabel.style.unityTextAlign = TextAnchor.MiddleLeft;
                _elapsedLabel.style.marginRight = ControlBarGapPx;
            }
            if (_totalLabel != null)
            {
                AetherStyle.ApplyText(_totalLabel, ResolveTypography(AetherTypographyRole.Caption), MutedLabelColor);
                _totalLabel.style.unityTextAlign = TextAnchor.MiddleRight;
            }
            if (_volumeLabel != null)
            {
                AetherStyle.ApplyText(_volumeLabel, ResolveTypography(AetherTypographyRole.Caption), MutedLabelColor);
                _volumeLabel.style.unityTextAlign = TextAnchor.MiddleLeft;
            }
            if (_timelineRow != null)
            {
                _timelineRow.style.marginBottom = ControlBarGapPx;
            }
            if (_seekSlider != null)
            {
                _seekSlider.style.marginLeft = ControlBarGapPx;
                _seekSlider.style.marginRight = ControlBarGapPx;
            }
            if (_seekBuffer != null)
            {
                SeekBufferColor = AetherColor.WithAlpha(
                    ResolveColor(AetherColorRole.Primary),
                    Mathf.Clamp01(resolution.TrackOpacity * 0.35f));
                AetherStyle.SetRadius(_seekBuffer, Mathf.Min(microRadius, AetherSlider.TrackHeight / 2));
                AetherStyle.SetBorderless(_seekBuffer);
                _seekBuffer.style.backgroundColor = SeekBufferColor;
            }

            int gap = ControlBarGapPx;
            SetMarginRight(_toggleButton, gap);
            SetMarginRight(_muteButton, gap);
            SetMarginRight(_volumeSlider, gap);
            SetMarginRight(_volumeLabel, gap);
            SetMarginRight(_rateButton, gap);
            SetMarginRight(_loopButton, gap);
            SetMarginRight(_fullscreenButton, 0f);

            RefreshUI();
        }

        private bool Enter()
        {
            if (_disposed || !enabledSelf || _reentrant)
            {
                return false;
            }
            _reentrant = true;
            return true;
        }

        private void Exit()
        {
            _reentrant = false;
        }

        private void AttachBackend(IAetherVideoBackend backend)
        {
            _backend = backend;
            if (_backend == null)
            {
                return;
            }
            _backend.Prepared += HandleBackendPrepared;
            _backend.Started += HandleBackendStarted;
            _backend.LoopPointReached += HandleBackendLoopPointReached;
            _backend.SeekCompleted += HandleBackendSeekCompleted;
            _backend.ErrorReceived += HandleBackendErrorReceived;
            _backend.Volume = _volume;
            _backend.Muted = _muted;
            _backend.PlaybackRate = _playbackRate;
            _backend.Loop = _loop;
            if (_sourceKind == AetherVideoSourceKind.Url)
            {
                _backend.SetSourceUrl(_sourceUrl);
            }
            else if (_sourceKind == AetherVideoSourceKind.Clip && _videoClip != null)
            {
                _backend.SetClip(_videoClip);
            }
            if (_renderTexture != null)
            {
                _backend.SetTarget(_renderTexture);
            }
        }

        private void DetachBackend(bool dispose)
        {
            if (_backend == null)
            {
                return;
            }
            IAetherVideoBackend backend = _backend;
            backend.Prepared -= HandleBackendPrepared;
            backend.Started -= HandleBackendStarted;
            backend.LoopPointReached -= HandleBackendLoopPointReached;
            backend.SeekCompleted -= HandleBackendSeekCompleted;
            backend.ErrorReceived -= HandleBackendErrorReceived;
            _backend = null;
            if (dispose)
            {
                try
                {
                    backend.Dispose();
                }
                catch
                {
                }
            }
        }

        private void ApplyBackendAudioAndRate()
        {
            if (_backend == null)
            {
                return;
            }
            _backend.Volume = _volume;
            _backend.Muted = _muted;
            _backend.PlaybackRate = _playbackRate;
            _backend.Loop = _loop;
        }

        private void HandleBackendPrepared()
        {
            if (_disposed)
            {
                return;
            }
            _isPrepared = true;
            _isPreparing = false;
            if (_backend != null)
            {
                _duration = _backend.Duration;
                _bufferedEnd = _backend.BufferedEnd;
            }
            RefreshLiveStateInternal();
            SyncStateInternal(true);
            if (_disposed)
            {
                return;
            }
            RefreshUI();
            if (Prepared != null)
            {
                Prepared();
            }
            if (_disposed)
            {
                return;
            }
            if (_playWhenPrepared)
            {
                _playWhenPrepared = false;
                if (_backend != null && _backend.IsAvailable)
                {
                    _backend.Play();
                }
                SyncStateInternal(true);
            }
            if (!_disposed)
            {
                RefreshUI();
            }
        }

        private void HandleBackendStarted()
        {
            if (_disposed)
            {
                return;
            }
            _isPrepared = true;
            _isPreparing = false;
            _ended = false;
            SyncStateInternal(true);
            if (!_disposed)
            {
                RefreshUI();
            }
        }

        private void HandleBackendLoopPointReached()
        {
            if (_disposed)
            {
                return;
            }
            if (_backend != null)
            {
                double time = _backend.CurrentTime;
                if (!double.IsNaN(time) && !double.IsInfinity(time))
                {
                    double next = Math.Max(0.0, time);
                    if (Math.Abs(next - _currentTime) > 1e-6)
                    {
                        _currentTime = next;
                        if (TimeChanged != null)
                        {
                            TimeChanged(_currentTime);
                        }
                        if (_disposed)
                        {
                            return;
                        }
                    }
                }
            }
            bool playing = _backend != null && _backend.IsAvailable && _backend.IsPlaying;
            if (!playing)
            {
                _ended = true;
            }
            if (_isPlaying != playing)
            {
                _isPlaying = playing;
                if (PlaybackChanged != null)
                {
                    PlaybackChanged(_isPlaying);
                }
                if (_disposed)
                {
                    return;
                }
            }
            RefreshLiveStateInternal();
            if (_disposed)
            {
                return;
            }
            RefreshUI();
            if (LoopPointReached != null)
            {
                LoopPointReached();
            }
            if (!_disposed)
            {
                RefreshUI();
            }
        }

        private void HandleBackendSeekCompleted()
        {
            if (_disposed)
            {
                return;
            }
            UpdateTimeInternal(true);
            if (_disposed)
            {
                return;
            }
            RefreshUI();
            if (SeekCompleted != null)
            {
                SeekCompleted(_currentTime);
            }
        }

        private void HandleBackendErrorReceived(string message)
        {
            if (_disposed)
            {
                return;
            }
            SetErrorInternal(message);
        }

        private void SyncStateInternal(bool notify)
        {
            if (_disposed || _backend == null || !_backend.IsAvailable)
            {
                return;
            }
            double duration = _backend.Duration;
            if (!double.IsNaN(duration) && !double.IsInfinity(duration) && duration >= 0.0)
            {
                _duration = duration;
            }
            _bufferedEnd = _backend.BufferedEnd;
            double time = _backend.CurrentTime;
            if (!double.IsNaN(time) && !double.IsInfinity(time))
            {
                double next = Math.Max(0.0, time);
                if (Math.Abs(next - _currentTime) > 1e-6)
                {
                    _currentTime = next;
                    if (notify && TimeChanged != null)
                    {
                        TimeChanged(_currentTime);
                    }
                    if (_disposed)
                    {
                        return;
                    }
                }
            }
            if (_backend.IsPrepared)
            {
                _isPrepared = true;
                _isPreparing = false;
            }
            else if (_backend.IsPreparing)
            {
                _isPreparing = true;
            }
            bool playing = _backend.IsPlaying;
            if (_isPlaying != playing)
            {
                _isPlaying = playing;
                if (notify && PlaybackChanged != null)
                {
                    PlaybackChanged(_isPlaying);
                }
                if (_disposed)
                {
                    return;
                }
            }
            RefreshLiveStateInternal();
            if (!_disposed)
            {
                RefreshUI();
            }
        }

        private void UpdateTimeInternal(bool notify)
        {
            if (_disposed || _backend == null || !_backend.IsAvailable)
            {
                return;
            }
            double time = _backend.CurrentTime;
            if (!double.IsNaN(time) && !double.IsInfinity(time))
            {
                double next = Math.Max(0.0, time);
                if (Math.Abs(next - _currentTime) > 1e-6)
                {
                    _currentTime = next;
                    if (notify && TimeChanged != null)
                    {
                        TimeChanged(_currentTime);
                    }
                    if (_disposed)
                    {
                        return;
                    }
                }
            }
            double duration = _backend.Duration;
            if (!double.IsNaN(duration) && !double.IsInfinity(duration) && duration >= 0.0)
            {
                _duration = duration;
            }
            _bufferedEnd = _backend.BufferedEnd;
        }

        private void RefreshLiveStateInternal()
        {
            string reason;
            bool live = ComputeLive(out reason);
            _liveDetectionReason = reason;
            if (live == _isLive)
            {
                return;
            }
            _isLive = live;
            if (_isLive)
            {
                _pendingSeekPreview = double.NaN;
                _wasSeekingDrag = false;
                CloseRateMenuInternal();
            }
            if (_disposed)
            {
                return;
            }
            RefreshUI();
            if (LiveStateChanged != null)
            {
                LiveStateChanged(_isLive);
            }
        }

        private bool ComputeLive(out string reason)
        {
            if (_liveMode == AetherVideoLiveMode.True)
            {
                reason = "forced-true";
                return true;
            }
            if (_liveMode == AetherVideoLiveMode.False)
            {
                reason = "forced-false";
                return false;
            }
            string urlReason = AetherVideoLiveDetector.LiveUrlReason(_sourceUrl);
            if (!string.IsNullOrEmpty(urlReason))
            {
                reason = urlReason;
                return true;
            }
            if (_backend != null && _backend.IsLive)
            {
                reason = "backend-live";
                return true;
            }
            if (double.IsInfinity(_duration))
            {
                reason = "live-duration";
                return true;
            }
            reason = "vod";
            return false;
        }

        private void SetErrorInternal(string message)
        {
            if (_disposed)
            {
                return;
            }
            string next = string.IsNullOrEmpty(message) ? AetherVideoMessages.PlaybackFailed : message;
            _isPreparing = false;
            _isPrepared = false;
            _isPlaying = false;
            _ended = false;
            _playWhenPrepared = false;
            bool changed = !string.Equals(_error, next, StringComparison.Ordinal);
            _error = next;
            RefreshLiveStateInternal();
            if (_disposed)
            {
                return;
            }
            RefreshUI();
            if (changed && ErrorOccurred != null)
            {
                ErrorOccurred(_error);
            }
        }

        private void ClearErrorInternal()
        {
            if (string.IsNullOrEmpty(_error))
            {
                return;
            }
            _error = string.Empty;
            if (!_disposed)
            {
                RefreshUI();
            }
        }

        private void ResetSourceState()
        {
            _error = string.Empty;
            _isPrepared = false;
            _isPreparing = false;
            _isPlaying = false;
            _ended = false;
            _currentTime = 0.0;
            _duration = 0.0;
            _bufferedEnd = 0.0;
            _playWhenPrepared = false;
            _pendingSeekPreview = double.NaN;
            _wasSeekingDrag = false;
            _appliedSeekMax = -1.0;
            CloseRateMenuInternal();
        }

        private bool SeekInternal(double seconds)
        {
            if (double.IsNaN(seconds) || double.IsInfinity(seconds))
            {
                return false;
            }
            if (_isLive)
            {
                RefreshUI();
                return false;
            }
            if (_backend == null || !_backend.IsAvailable)
            {
                return false;
            }
            if (_sourceKind == AetherVideoSourceKind.None || HasError)
            {
                return false;
            }
            double target = seconds < 0.0 ? 0.0 : seconds;
            if (_duration > 0.0 && !double.IsInfinity(_duration) && target > _duration)
            {
                target = _duration;
            }
            double old = _currentTime;
            _currentTime = target;
            _ended = false;
            _backend.Seek(target);
            RefreshLiveStateInternal();
            if (_disposed)
            {
                return false;
            }
            RefreshUI();
            if (Math.Abs(_currentTime - old) > 1e-6 && TimeChanged != null)
            {
                TimeChanged(_currentTime);
            }
            return true;
        }

        private bool CommitSeekPreviewInternal()
        {
            double pending = _pendingSeekPreview;
            _pendingSeekPreview = double.NaN;
            _wasSeekingDrag = false;
            if (double.IsNaN(pending) || _isLive)
            {
                return false;
            }
            return SeekInternal(pending);
        }

        private void CancelSeekPreview()
        {
            _pendingSeekPreview = double.NaN;
            _wasSeekingDrag = false;
            if (!_disposed)
            {
                RefreshUI();
            }
        }

        private void ApplyVolumeInternal(float volume)
        {
            if (float.IsNaN(volume) || float.IsInfinity(volume))
            {
                return;
            }
            float next = Mathf.Clamp01(volume);
            bool changed = Mathf.Abs(next - _volume) > 1e-5f;
            _volume = next;
            if (_backend != null && _backend.IsAvailable)
            {
                _backend.Volume = _volume;
            }
            if (!_disposed)
            {
                RefreshUI();
            }
            if (changed && VolumeChanged != null)
            {
                VolumeChanged(_volume);
            }
        }

        private void ApplyMutedInternal(bool muted)
        {
            bool changed = _muted != muted;
            _muted = muted;
            if (_backend != null && _backend.IsAvailable)
            {
                _backend.Muted = _muted;
            }
            if (!_disposed)
            {
                RefreshUI();
            }
            if (changed && MutedChanged != null)
            {
                MutedChanged(_muted);
            }
        }

        private void ApplyPlaybackRateInternal(float rate)
        {
            if (float.IsNaN(rate) || float.IsInfinity(rate) || rate <= 0f)
            {
                return;
            }
            if (_isLive)
            {
                RefreshUI();
                return;
            }
            float next = Mathf.Clamp(rate, MinimumPlaybackRate, MaximumPlaybackRate);
            bool changed = Mathf.Abs(next - _playbackRate) > 1e-5f;
            _playbackRate = next;
            if (_backend != null && _backend.IsAvailable)
            {
                _backend.PlaybackRate = _playbackRate;
            }
            SyncRateMenuSelection();
            if (!_disposed)
            {
                RefreshUI();
            }
            if (changed && RateChanged != null)
            {
                RateChanged(_playbackRate);
            }
        }

        private void ApplyLoopInternal(bool loop)
        {
            bool changed = _loop != loop;
            _loop = loop;
            if (_backend != null && _backend.IsAvailable)
            {
                _backend.Loop = _loop;
            }
            if (!_disposed)
            {
                RefreshUI();
            }
            if (changed && LoopChanged != null)
            {
                LoopChanged(_loop);
            }
        }

        private void ApplyFullscreenInternal(bool fullscreen)
        {
            if (_fullscreen == fullscreen)
            {
                RefreshUI();
                return;
            }
            bool handled = false;
            Func<bool, bool> handler = FullscreenHandler;
            if (handler != null)
            {
                try
                {
                    handled = handler(fullscreen);
                }
                catch
                {
                    handled = false;
                }
            }
            if (!handled)
            {
                try
                {
                    Screen.fullScreen = fullscreen;
                }
                catch
                {
                }
            }
            _fullscreen = fullscreen;
            RefreshUI();
            if (!_disposed && FullscreenChanged != null)
            {
                FullscreenChanged(_fullscreen);
            }
        }

        private void AdjustVolume(float delta)
        {
            if (!Enter())
            {
                return;
            }
            try
            {
                float next = Mathf.Clamp01(_volume + delta);
                ApplyVolumeInternal(next);
                if (next > 0f && _muted)
                {
                    ApplyMutedInternal(false);
                }
                if (!_disposed)
                {
                    RefreshUI();
                }
            }
            finally
            {
                Exit();
            }
        }

        private void CloseRateMenuInternal()
        {
            if (_rateMenu != null && _rateMenu.IsOpen)
            {
                _rateMenu.Close();
            }
        }

        private void SyncRateMenuSelection()
        {
            if (_rateMenu == null)
            {
                return;
            }
            int match = -1;
            for (int i = 0; i < _playbackRates.Count; i++)
            {
                if (Mathf.Abs(_playbackRates[i] - _playbackRate) < 1e-4f)
                {
                    match = i;
                    break;
                }
            }
            if (match >= 0)
            {
                if (_rateMenu.SelectedIndex != match)
                {
                    _rateMenu.Select(match, false);
                }
            }
            else if (_rateMenu.SelectedIndex >= 0)
            {
                _rateMenu.ClearSelection();
            }
        }

        private void OnRateMenuSelectionChanged(int index, AetherMenuItem item)
        {
            if (_disposed || index < 0 || index >= _playbackRates.Count)
            {
                return;
            }
            SetPlaybackRate(_playbackRates[index]);
        }

        private void OnRateMenuOpenedChanged(bool open)
        {
            if (!_disposed)
            {
                RefreshUI();
            }
        }

        private void OnCenterClicked(AetherVideoCenterButton button)
        {
            if (_disposed || !enabledSelf || HasError)
            {
                return;
            }
            Toggle();
        }

        private void OnSeekSliderValueChanged(double value)
        {
            if (_syncingSeek || _handlingSeekChange || _disposed)
            {
                return;
            }
            if (_isLive)
            {
                RefreshUI();
                return;
            }
            if (_seekSlider != null && _seekSlider.IsDragging)
            {
                _wasSeekingDrag = true;
                _pendingSeekPreview = value;
                if (_elapsedLabel != null)
                {
                    _elapsedLabel.text = AetherVideoFormat.FormatTime(value);
                }
                return;
            }
            _handlingSeekChange = true;
            try
            {
                Seek(value);
            }
            finally
            {
                _handlingSeekChange = false;
            }
        }

        private void OnVolumeSliderValueChanged(double value)
        {
            if (_syncingVolume || _disposed)
            {
                return;
            }
            SetVolume((float)(value / 100.0));
        }

        private void StartPolling()
        {
            if (_disposed || _pollItem != null)
            {
                return;
            }
            _pollItem = schedule.Execute(() => Sync()).Every(100);
        }

        private void StopPolling()
        {
            if (_pollItem != null)
            {
                _pollItem.Pause();
                _pollItem = null;
            }
        }

        private void ApplyChildThemes()
        {
            SetChildTheme(_centerButton);
            SetChildTheme(_seekSlider);
            SetChildTheme(_volumeSlider);
            SetChildTheme(_toggleButton);
            SetChildTheme(_muteButton);
            SetChildTheme(_rateButton);
            SetChildTheme(_loopButton);
            SetChildTheme(_fullscreenButton);
            SetChildTheme(_rateMenu);
            SetChildTheme(_errorAlert);
            SetChildTheme(_waitingSpinner);
            SetChildTheme(_retryButton);
        }

        private void SetChildTheme(AetherElement child)
        {
            if (child != null && child.Theme != Theme)
            {
                child.SetTheme(Theme);
            }
        }

        private void EnsureRenderTexture()
        {
            if (_renderTexture != null)
            {
                return;
            }
            try
            {
                RenderTexture texture = new RenderTexture(Mathf.Max(1, _renderWidth), Mathf.Max(1, _renderHeight), 0);
                texture.name = "AetherVideoPlayerRenderTexture";
                texture.wrapMode = TextureWrapMode.Clamp;
                texture.filterMode = FilterMode.Bilinear;
                texture.useMipMap = false;
                texture.autoGenerateMips = false;
                texture.antiAliasing = 1;
                try
                {
                    texture.Create();
                }
                catch
                {
                }
                _renderTexture = texture;
                if (_videoImage != null)
                {
                    _videoImage.image = _renderTexture;
                }
            }
            catch
            {
                _renderTexture = null;
            }
        }

        private void ReleaseRenderTexture()
        {
            if (_videoImage != null)
            {
                _videoImage.image = null;
            }
            if (_renderTexture == null)
            {
                return;
            }
            RenderTexture texture = _renderTexture;
            _renderTexture = null;
            if (_backend != null && _backend.IsAvailable)
            {
                try
                {
                    _backend.SetTarget(null);
                }
                catch
                {
                }
            }
            try
            {
                if (texture.IsCreated())
                {
                    texture.Release();
                }
            }
            catch
            {
            }
            try
            {
                if (Application.isPlaying)
                {
                    UnityEngine.Object.Destroy(texture);
                }
                else
                {
                    UnityEngine.Object.DestroyImmediate(texture);
                }
            }
            catch
            {
            }
        }

        private void OnGeneratePlaceholder(MeshGenerationContext context)
        {
            Rect rect = contentRect;
            if (rect.width <= 0.001f || rect.height <= 0.001f)
            {
                return;
            }
            AetherMeshBuilder.Apply(context, BuildPlaceholderMesh(rect));
        }

        private void RefreshUI()
        {
            if (_stage == null)
            {
                return;
            }
            bool hasTitle = !string.IsNullOrEmpty(_title);
            if (_titleLabel != null)
            {
                _titleLabel.text = _title;
                _titleLabel.style.display = hasTitle ? DisplayStyle.Flex : DisplayStyle.None;
            }
            if (_liveBadgeLabel != null)
            {
                _liveBadgeLabel.text = _liveLabel;
            }
            if (_liveBadge != null)
            {
                _liveBadge.style.display = _isLive ? DisplayStyle.Flex : DisplayStyle.None;
            }
            if (_liveStatusLabel != null)
            {
                _liveStatusLabel.text = _liveStatusText ?? string.Empty;
                _liveStatusLabel.style.display = _isLive && !string.IsNullOrEmpty(_liveStatusText)
                    ? DisplayStyle.Flex
                    : DisplayStyle.None;
            }
            if (_topBar != null)
            {
                _topBar.style.display = (_isLive || hasTitle) ? DisplayStyle.Flex : DisplayStyle.None;
            }

            bool frameVisible = !_disposed
                && _renderTexture != null
                && _sourceKind != AetherVideoSourceKind.None
                && !HasError
                && (_isPrepared || _isPreparing || _isPlaying);
            VideoVisible = frameVisible;
            PosterVisible = !frameVisible;
            if (_videoImage != null)
            {
                _videoImage.style.display = frameVisible ? DisplayStyle.Flex : DisplayStyle.None;
            }
            bool hasPoster = _posterTexture != null;
            if (_posterImage != null)
            {
                _posterImage.style.display = PosterVisible && hasPoster ? DisplayStyle.Flex : DisplayStyle.None;
            }
            if (_placeholder != null)
            {
                _placeholder.style.display = PosterVisible && !hasPoster ? DisplayStyle.Flex : DisplayStyle.None;
                _placeholder.MarkDirtyRepaint();
            }

            bool centerVisible = !_disposed && !_isPlaying && !_isPreparing && !HasError;
            if (_centerButton != null)
            {
                _centerButton.style.display = centerVisible ? DisplayStyle.Flex : DisplayStyle.None;
                _centerButton.SetReplayFace(_ended);
                SetButtonEnabled(_centerButton, !_disposed);
            }
            bool waitingVisible = !_disposed && _isPreparing && !HasError;
            if (_waitingOverlay != null)
            {
                _waitingOverlay.style.display = waitingVisible ? DisplayStyle.Flex : DisplayStyle.None;
            }
            if (_waitingSpinner != null)
            {
                _waitingSpinner.Angle = ReducedMotion ? 0f : 45f;
            }
            if (_waitingLabel != null)
            {
                _waitingLabel.text = AetherVideoMessages.Preparing;
            }

            if (_errorOverlay != null)
            {
                _errorOverlay.style.display = HasError ? DisplayStyle.Flex : DisplayStyle.None;
            }
            if (_errorAlert != null && !string.Equals(_errorAlert.Text, _error, StringComparison.Ordinal))
            {
                _errorAlert.Text = _error;
            }
            SetButtonEnabled(_retryButton, !_disposed);

            bool silent = _muted || _volume <= 0f;
            string playLabel = _isPlaying
                ? AetherVideoMessages.Pause
                : (_ended ? AetherVideoMessages.Replay : AetherVideoMessages.Play);
            SetButtonText(_toggleButton, playLabel);
            SetButtonAccessible(_toggleButton, playLabel, _isPlaying ? "暂停视频" : "播放视频");
            SetButtonEnabled(_toggleButton, !_disposed);

            string muteLabel = silent ? AetherVideoMessages.Unmute : AetherVideoMessages.Mute;
            SetButtonText(_muteButton, muteLabel);
            SetButtonAccessible(_muteButton, muteLabel, silent ? "取消静音" : "静音");
            SetButtonEnabled(_muteButton, !_disposed);

            if (_volumeSlider != null)
            {
                double nextVolume = Mathf.RoundToInt(_volume * 100f);
                _syncingVolume = true;
                try
                {
                    if (Math.Abs(_volumeSlider.Min) > 1e-6 || Math.Abs(_volumeSlider.Max - VolumeSliderMax) > 1e-6)
                    {
                        _volumeSlider.SetRange(0.0, VolumeSliderMax);
                    }
                    if (Math.Abs(_volumeSlider.Value - nextVolume) > 1e-6)
                    {
                        _volumeSlider.SetValueImmediate(nextVolume);
                    }
                }
                finally
                {
                    _syncingVolume = false;
                }
                _volumeSlider.AccessibleName = "音量";
                _volumeSlider.AccessibleDescription = AetherVideoFormat.FormatVolume(_volume)
                    + (silent ? "，已静音" : string.Empty);
                SetSliderEnabled(_volumeSlider, !_disposed);
            }
            if (_volumeLabel != null)
            {
                _volumeLabel.text = AetherVideoFormat.FormatVolume(_volume);
            }

            if (_rateButton != null)
            {
                string rateText = AetherVideoFormat.FormatRate(_playbackRate);
                SetButtonText(_rateButton, rateText);
                SetButtonAccessible(_rateButton, rateText, _isLive ? AetherVideoMessages.RateLiveHint : "倍速");
                SetButtonEnabled(_rateButton, !_disposed && !_isLive);
            }
            if (_rateMenu != null)
            {
                if (_isLive && _rateMenu.IsOpen)
                {
                    _rateMenu.Close();
                }
                SyncRateMenuSelection();
                SetButtonEnabled(_rateMenu, !_disposed && !_isLive);
            }
            if (_loopButton != null)
            {
                SetButtonText(_loopButton, _loop ? AetherVideoMessages.LoopOn : AetherVideoMessages.Loop);
                SetButtonAccessible(_loopButton, AetherVideoMessages.Loop, _loop ? "循环播放已开启" : "循环播放已关闭");
                SetButtonEnabled(_loopButton, !_disposed);
            }
            if (_fullscreenButton != null)
            {
                string fullscreenLabel = _fullscreen ? AetherVideoMessages.ExitFullscreen : AetherVideoMessages.Fullscreen;
                SetButtonText(_fullscreenButton, fullscreenLabel);
                SetButtonAccessible(_fullscreenButton, fullscreenLabel, AetherVideoMessages.Fullscreen);
                SetButtonEnabled(_fullscreenButton, !_disposed);
            }

            bool knownDuration = _duration > 0.0 && !double.IsInfinity(_duration) && !double.IsNaN(_duration);
            double displayTime = _currentTime;
            if (_seekSlider != null)
            {
                if (_isLive)
                {
                    _syncingSeek = true;
                    try
                    {
                        if (Math.Abs(_seekSlider.Min) > 1e-6 || Math.Abs(_seekSlider.Max - 1.0) > 1e-6)
                        {
                            _seekSlider.SetRange(0.0, 1.0);
                        }
                        if (Math.Abs(_seekSlider.Value) > 1e-6)
                        {
                            _seekSlider.SetValueImmediate(0.0);
                        }
                    }
                    finally
                    {
                        _syncingSeek = false;
                    }
                    _appliedSeekMax = 1.0;
                    SetSliderEnabled(_seekSlider, false);
                    _seekSlider.AccessibleName = "播放进度";
                    _seekSlider.AccessibleDescription = AetherVideoFormat.FormatTime(displayTime)
                        + " / " + _liveLabel + "，直播进度不可拖动";
                    if (_seekBuffer != null)
                    {
                        _seekBuffer.style.width = Length.Percent(0f);
                    }
                }
                else
                {
                    double max = knownDuration ? _duration : 1.0;
                    if (_seekSlider.IsDragging)
                    {
                        displayTime = _seekSlider.Value;
                        if (displayTime < 0.0)
                        {
                            displayTime = 0.0;
                        }
                        if (displayTime > max)
                        {
                            displayTime = max;
                        }
                    }
                    _syncingSeek = true;
                    try
                    {
                        if (Math.Abs(_appliedSeekMax - max) > 1e-6
                            || Math.Abs(_seekSlider.Max - max) > 1e-6)
                        {
                            _seekSlider.SetRange(0.0, max);
                            _appliedSeekMax = max;
                        }
                        if (!_seekSlider.IsDragging)
                        {
                            double nextSeek = knownDuration ? Math.Max(0.0, Math.Min(_currentTime, _duration)) : 0.0;
                            if (Math.Abs(_seekSlider.Value - nextSeek) > 1e-6)
                            {
                                _seekSlider.SetValueImmediate(nextSeek);
                            }
                        }
                    }
                    finally
                    {
                        _syncingSeek = false;
                    }
                    bool seekEnabled = !_disposed
                        && _sourceKind != AetherVideoSourceKind.None
                        && knownDuration
                        && !HasError;
                    SetSliderEnabled(_seekSlider, seekEnabled);
                    _seekSlider.AccessibleName = "播放进度";
                    string totalText = knownDuration ? AetherVideoFormat.FormatTime(_duration) : "--:--";
                    _seekSlider.AccessibleDescription = AetherVideoFormat.FormatTime(displayTime)
                        + " / " + totalText + (knownDuration ? string.Empty : "，时长未知");
                    double bufferFraction = 0.0;
                    if (knownDuration && _duration > 0.0)
                    {
                        bufferFraction = Math.Max(0.0, Math.Min(1.0, _bufferedEnd / _duration));
                    }
                    if (_seekBuffer != null)
                    {
                        _seekBuffer.style.width = Length.Percent((float)bufferFraction * 100f);
                    }
                }
            }
            if (_elapsedLabel != null)
            {
                _elapsedLabel.text = _sourceKind == AetherVideoSourceKind.None
                    ? AetherVideoFormat.FormatTime(double.NaN)
                    : AetherVideoFormat.FormatTime(displayTime);
            }
            if (_totalLabel != null)
            {
                if (_isLive)
                {
                    _totalLabel.text = _liveLabel;
                }
                else
                {
                    _totalLabel.text = knownDuration ? AetherVideoFormat.FormatTime(_duration) : "--:--";
                }
            }

            bool stageFocus = (_stageKeyboardFocus || _showStageFocusRing) && enabledSelf && !_disposed;
            if (_stageFocusRing != null)
            {
                _stageFocusRing.SetFocus(
                    stageFocus,
                    ResolveColor(AetherColorRole.Primary),
                    HighContrast,
                    ResolveColor(AetherColorRole.Text),
                    StageRadiusPx,
                    ReducedMotion);
            }

            string playerName = hasTitle ? _title + " · " + AetherVideoMessages.PlayerName : AetherVideoMessages.PlayerName;
            string stateText;
            if (HasError)
            {
                stateText = _error;
            }
            else if (_ended)
            {
                stateText = "播放结束";
            }
            else if (_isPreparing)
            {
                stateText = AetherVideoMessages.Preparing;
            }
            else if (_isPlaying)
            {
                stateText = "正在播放";
            }
            else if (_isLive)
            {
                stateText = "直播";
            }
            else
            {
                stateText = "已暂停";
            }
            string description = stateText;
            if (_isLive && !string.IsNullOrEmpty(_liveStatusText))
            {
                description += "，" + _liveStatusText;
            }
            SetAccessibleText(playerName, description);
        }

        private void SetButtonText(AetherButton button, string text)
        {
            if (button != null && !string.Equals(button.Text, text, StringComparison.Ordinal))
            {
                button.Text = text;
            }
        }

        private void SetButtonAccessible(VisualElement element, string name, string description)
        {
            AetherElement aether = element as AetherElement;
            if (aether == null)
            {
                return;
            }
            aether.AccessibleName = name ?? string.Empty;
            aether.AccessibleDescription = description ?? string.Empty;
        }

        private void SetButtonEnabled(AetherElement element, bool enabled)
        {
            if (element != null && element.enabledSelf != enabled)
            {
                element.SetEnabled(enabled);
            }
        }

        private void SetSliderEnabled(AetherSlider slider, bool enabled)
        {
            if (slider != null && slider.enabledSelf != enabled)
            {
                slider.SetEnabled(enabled);
            }
        }

        private static void SetMarginRight(VisualElement element, float value)
        {
            if (element != null)
            {
                element.style.marginRight = value;
            }
        }
    }
}
