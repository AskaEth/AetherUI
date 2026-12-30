// Aether UI · Unity 0.1.1
// Copyright 2026 AskaEth
// SPDX-License-Identifier: Apache-2.0

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;

namespace Aether.UI
{
    /// <summary>
    /// Minimal playback backend seam used by AetherVideoPlayer. The default implementation
    /// wraps UnityEngine.Video.VideoPlayer; hosts that need a custom live transport (without
    /// bundling a player library) or deterministic tests can inject their own implementation.
    /// The component owns and disposes the backend passed to it.
    /// </summary>
    public interface IAetherVideoBackend : IDisposable
    {
        bool IsAvailable { get; }
        string Name { get; }
        bool IsLive { get; }
        bool IsPlaying { get; }
        bool IsPrepared { get; }
        bool IsPreparing { get; }
        double CurrentTime { get; }
        double Duration { get; }
        double BufferedEnd { get; }
        float Volume { get; set; }
        bool Muted { get; set; }
        float PlaybackRate { get; set; }
        bool Loop { get; set; }

        void SetSourceUrl(string url);
        void SetClip(object videoClip);
        void ClearSource();
        void SetTarget(RenderTexture target);
        void Prepare();
        void Play();
        void Pause();
        void Stop();
        void Seek(double seconds);

        event Action Prepared;
        event Action Started;
        event Action LoopPointReached;
        event Action SeekCompleted;
        event Action<string> ErrorReceived;
    }

    /// <summary>
    /// Managed in-memory backend with deterministic time/state for Editor tests and hosts
    /// that drive time themselves. Prepare stays pending until CompletePreparation() unless
    /// AutoPrepare is set, so the preparing state and prepareCompleted flow can be verified.
    /// </summary>
    public sealed class AetherSimulatedVideoBackend : IAetherVideoBackend
    {
        private string _url = string.Empty;
        private object _clip;
        private RenderTexture _target;
        private double _duration;
        private double _currentTime;
        private double _bufferedEnd;
        private float _volume = 1f;
        private bool _muted;
        private float _playbackRate = 1f;
        private bool _loop;
        private bool _live;
        private bool _prepared;
        private bool _preparing;
        private bool _playing;
        private bool _playRequested;
        private bool _disposed;

        public bool IsAvailable
        {
            get { return !_disposed; }
        }

        public string Name
        {
            get { return "simulated"; }
        }

        public bool IsDisposed
        {
            get { return _disposed; }
        }

        public bool AutoPrepare { get; set; }

        public bool IsLive
        {
            get { return _live; }
        }

        public bool IsPlaying
        {
            get { return _playing; }
        }

        public bool IsPrepared
        {
            get { return _prepared; }
        }

        public bool IsPreparing
        {
            get { return _preparing && !_prepared; }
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

        public float Volume
        {
            get { return _volume; }
            set
            {
                if (float.IsNaN(value) || float.IsInfinity(value))
                {
                    return;
                }
                _volume = Mathf.Clamp01(value);
            }
        }

        public bool Muted
        {
            get { return _muted; }
            set { _muted = value; }
        }

        public float PlaybackRate
        {
            get { return _playbackRate; }
            set
            {
                if (float.IsNaN(value) || float.IsInfinity(value) || value <= 0f)
                {
                    return;
                }
                _playbackRate = value;
            }
        }

        public bool Loop
        {
            get { return _loop; }
            set { _loop = value; }
        }

        public RenderTexture TargetTexture
        {
            get { return _target; }
        }

        public string SourceUrl
        {
            get { return _url; }
        }

        public object Clip
        {
            get { return _clip; }
        }

        public event Action Prepared;
        public event Action Started;
        public event Action LoopPointReached;
        public event Action SeekCompleted;
        public event Action<string> ErrorReceived;

        public void SetDuration(double duration)
        {
            _duration = double.IsNaN(duration) || double.IsInfinity(duration) || duration < 0.0 ? 0.0 : duration;
        }

        public void SetBufferedEnd(double bufferedEnd)
        {
            _bufferedEnd = double.IsNaN(bufferedEnd) || double.IsInfinity(bufferedEnd) || bufferedEnd < 0.0 ? 0.0 : bufferedEnd;
        }

        public void SetLive(bool live)
        {
            _live = live;
        }

        public void SetSourceUrl(string url)
        {
            if (_disposed)
            {
                return;
            }
            _url = url ?? string.Empty;
            _clip = null;
            ResetForSource();
        }

        public void SetClip(object videoClip)
        {
            if (_disposed)
            {
                return;
            }
            _clip = videoClip;
            _url = string.Empty;
            ResetForSource();
        }

        public void ClearSource()
        {
            if (_disposed)
            {
                return;
            }
            _url = string.Empty;
            _clip = null;
            _target = null;
            ResetForSource();
        }

        private void ResetForSource()
        {
            _duration = 0.0;
            _bufferedEnd = 0.0;
            _currentTime = 0.0;
            _prepared = false;
            _preparing = false;
            _playing = false;
            _playRequested = false;
        }

        public void SetTarget(RenderTexture target)
        {
            _target = target;
        }

        public void Prepare()
        {
            if (_disposed)
            {
                return;
            }
            _preparing = true;
            _prepared = false;
            if (AutoPrepare)
            {
                CompletePreparation();
            }
        }

        public void CompletePreparation()
        {
            if (_disposed)
            {
                return;
            }
            _preparing = false;
            _prepared = true;
            if (_bufferedEnd <= 0.0 && _duration > 0.0)
            {
                _bufferedEnd = _duration;
            }
            if (Prepared != null)
            {
                Prepared();
            }
            if (_playRequested && !_disposed)
            {
                _playRequested = false;
                Play();
            }
        }

        public void Play()
        {
            if (_disposed || _playing)
            {
                return;
            }
            if (!_prepared)
            {
                _playRequested = true;
                Prepare();
                if (!_prepared)
                {
                    return;
                }
            }
            _playing = true;
            if (Started != null)
            {
                Started();
            }
        }

        public void Pause()
        {
            if (_disposed)
            {
                return;
            }
            _playing = false;
            _playRequested = false;
        }

        public void Stop()
        {
            if (_disposed)
            {
                return;
            }
            _playing = false;
            _playRequested = false;
            _preparing = false;
            _currentTime = 0.0;
        }

        public void Seek(double seconds)
        {
            if (_disposed || double.IsNaN(seconds) || double.IsInfinity(seconds))
            {
                return;
            }
            double clamped = Math.Max(0.0, seconds);
            if (_duration > 0.0)
            {
                clamped = Math.Min(clamped, _duration);
            }
            _currentTime = clamped;
            if (SeekCompleted != null)
            {
                SeekCompleted();
            }
        }

        /// <summary>Advances simulated playback time while playing and fires loopPointReached at the end.</summary>
        public void Advance(double seconds)
        {
            if (_disposed || !_playing || double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds <= 0.0)
            {
                return;
            }
            _currentTime += seconds;
            if (_duration > 0.0 && _currentTime >= _duration)
            {
                if (_loop)
                {
                    _currentTime = _currentTime % _duration;
                }
                else
                {
                    _currentTime = _duration;
                    _playing = false;
                }
                if (LoopPointReached != null)
                {
                    LoopPointReached();
                }
            }
        }

        public void RaiseLoopPointReached()
        {
            if (!_disposed && LoopPointReached != null)
            {
                LoopPointReached();
            }
        }

        public void RaiseSeekCompleted()
        {
            if (!_disposed && SeekCompleted != null)
            {
                SeekCompleted();
            }
        }

        public void RaiseError(string message)
        {
            if (!_disposed && ErrorReceived != null)
            {
                ErrorReceived(string.IsNullOrEmpty(message) ? AetherVideoMessages.PlaybackFailed : message);
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            _playing = false;
            _preparing = false;
            _prepared = false;
            _playRequested = false;
            _target = null;
            Prepared = null;
            Started = null;
            LoopPointReached = null;
            SeekCompleted = null;
            ErrorReceived = null;
        }
    }

    /// <summary>
    /// Default backend that wraps UnityEngine.Video.VideoPlayer. The Video module is a
    /// built-in module (com.unity.modules.video) that host projects opt into; to keep the
    /// package compilable in projects (and the Editor test project) where it is not enabled,
    /// the VideoPlayer type, properties, methods and events are bound by reflection. When the
    /// module is available the backend creates a hidden host GameObject, drives
    /// VideoSource.Url/VideoClip, Direct audio volume/mute, playbackSpeed and isLooping, and
    /// forwards prepareCompleted/loopPointReached/seekCompleted/errorReceived/started.
    /// Unity VideoPlayer exposes no DVR seekable window or live edge; live UI is handled by
    /// the component from source detection. Dispose detaches events and destroys the host.
    /// </summary>
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
#endif
    public sealed partial class AetherUnityVideoBackend : IAetherVideoBackend
    {
        private static Type _playerType;
        private static Type _sourceType;
        private static Type _renderModeType;
        private static Type _audioOutputModeType;
        private static Type _clipType;

        private object _player;
        private GameObject _host;
        private RenderTexture _target;
        private string _url = string.Empty;
        private object _clip;
        private bool _hasUrl;
        private bool _hasClip;
        private float _volume = 1f;
        private bool _muted;
        private float _playbackRate = 1f;
        private bool _loop;
        private bool _preparing;
        private bool _disposed;
        private readonly List<BoundEvent> _boundEvents = new List<BoundEvent>();

        private struct BoundEvent
        {
            public EventInfo Info;
            public Delegate Handler;
        }

        private static void EnsureTypes()
        {
            if (_playerType != null)
            {
                return;
            }
            Type player = Type.GetType("UnityEngine.Video.VideoPlayer, UnityEngine.VideoModule", false);
            if (player == null)
            {
#if UNITY_6000_7_OR_NEWER
                var assemblies = UnityEngine.Assemblies.CurrentAssemblies.GetLoadedAssemblies();
#else
                var assemblies = AppDomain.CurrentDomain.GetAssemblies();
#endif
                foreach (Assembly loaded in assemblies)
                {
                    Type candidate = loaded.GetType("UnityEngine.Video.VideoPlayer", false);
                    if (candidate != null)
                    {
                        player = candidate;
                        break;
                    }
                }
            }
            _playerType = player;
            if (player == null)
            {
                return;
            }
            Assembly assembly = player.Assembly;
            _sourceType = assembly.GetType("UnityEngine.Video.VideoSource", false);
            _renderModeType = assembly.GetType("UnityEngine.Video.VideoRenderMode", false);
            _audioOutputModeType = assembly.GetType("UnityEngine.Video.VideoAudioOutputMode", false);
            _clipType = assembly.GetType("UnityEngine.Video.VideoClip", false);
        }

        public const string RenderModeWithTarget = "RenderTexture";
        public const string RenderModeWithoutTarget = "APIOnly";

        /// <summary>
        /// VideoRenderMode has no None value: detaching a target switches the player back to
        /// APIOnly so targetTexture can be cleared independently without throwing.
        /// </summary>
        public static string RenderModeName(bool hasTarget)
        {
            return hasTarget ? RenderModeWithTarget : RenderModeWithoutTarget;
        }

        /// <summary>True when UnityEngine.Video is enabled in the host project.</summary>
        public static bool IsSupported
        {
            get
            {
                EnsureTypes();
                return _playerType != null && _sourceType != null && _renderModeType != null;
            }
        }

        public static bool IsVideoClip(object value)
        {
            EnsureTypes();
            if (value == null)
            {
                return true;
            }
            return _clipType != null && _clipType.IsInstanceOfType(value);
        }

        public AetherUnityVideoBackend()
        {
            EnsureTypes();
        }

        public bool IsAvailable
        {
            get { return !_disposed && IsSupported; }
        }

        public string Name
        {
            get { return "unity-video"; }
        }

        public bool IsLive
        {
            get { return false; }
        }

        public bool IsPlaying
        {
            get { return ReadBool("isPlaying"); }
        }

        public bool IsPrepared
        {
            get { return ReadBool("isPrepared"); }
        }

        public bool IsPreparing
        {
            get { return _preparing && !IsPrepared; }
        }

        public double CurrentTime
        {
            get { return ReadDouble("time"); }
        }

        public double Duration
        {
            get
            {
                double length = ReadDouble("length");
                if (length > 0.0 && !double.IsInfinity(length))
                {
                    return length;
                }
                double frames = ReadDouble("frameCount");
                double rate = ReadDouble("frameRate");
                if (frames > 0.0 && rate > 0.0)
                {
                    return frames / rate;
                }
                return 0.0;
            }
        }

        public double BufferedEnd
        {
            get { return IsPrepared ? Duration : 0.0; }
        }

        public float Volume
        {
            get { return _volume; }
            set
            {
                if (float.IsNaN(value) || float.IsInfinity(value))
                {
                    return;
                }
                _volume = Mathf.Clamp01(value);
                ApplyAudio();
            }
        }

        public bool Muted
        {
            get { return _muted; }
            set
            {
                _muted = value;
                ApplyAudio();
            }
        }

        public float PlaybackRate
        {
            get { return _playbackRate; }
            set
            {
                if (float.IsNaN(value) || float.IsInfinity(value) || value <= 0f)
                {
                    return;
                }
                _playbackRate = value;
                SetProperty("playbackSpeed", _playbackRate);
            }
        }

        public bool Loop
        {
            get { return _loop; }
            set
            {
                _loop = value;
                SetProperty("isLooping", _loop);
            }
        }

        public event Action Prepared;
        public event Action Started;
        public event Action LoopPointReached;
        public event Action SeekCompleted;
        public event Action<string> ErrorReceived;

        public void SetSourceUrl(string url)
        {
            if (_disposed)
            {
                return;
            }
            _url = url ?? string.Empty;
            _clip = null;
            _hasUrl = true;
            _hasClip = false;
            _preparing = false;
            ApplySource();
        }

        public void SetClip(object videoClip)
        {
            if (_disposed)
            {
                return;
            }
            _clip = videoClip;
            _url = string.Empty;
            _hasUrl = false;
            _hasClip = true;
            _preparing = false;
            if (videoClip != null && !IsVideoClip(videoClip))
            {
                RaiseError(AetherVideoMessages.SourceClipExpected);
                return;
            }
            ApplySource();
        }

        public void ClearSource()
        {
            if (_disposed)
            {
                return;
            }
            _url = string.Empty;
            _clip = null;
            _hasUrl = false;
            _hasClip = false;
            _preparing = false;
            _target = null;
            if (_player != null)
            {
                Invoke("Stop");
                SetProperty("clip", null);
                SetProperty("url", string.Empty);
                ApplyTarget();
            }
        }

        public void SetTarget(RenderTexture target)
        {
            _target = target;
            ApplyTarget();
        }

        public void Prepare()
        {
            if (_disposed || !EnsurePlayer())
            {
                return;
            }
            _preparing = true;
            Invoke("Prepare");
        }

        public void Play()
        {
            if (_disposed || !EnsurePlayer())
            {
                return;
            }
            Invoke("Play");
        }

        public void Pause()
        {
            if (_disposed)
            {
                return;
            }
            Invoke("Pause");
        }

        public void Stop()
        {
            if (_disposed)
            {
                return;
            }
            _preparing = false;
            Invoke("Stop");
        }

        public void Seek(double seconds)
        {
            if (_disposed || double.IsNaN(seconds) || double.IsInfinity(seconds))
            {
                return;
            }
            SetProperty("time", Math.Max(0.0, seconds));
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }
            _disposed = true;
            _preparing = false;
            if (_player != null)
            {
                for (int i = 0; i < _boundEvents.Count; i++)
                {
                    try
                    {
                        _boundEvents[i].Info.RemoveEventHandler(_player, _boundEvents[i].Handler);
                    }
                    catch
                    {
                    }
                }
                _boundEvents.Clear();
                try
                {
                    Invoke("Stop");
                }
                catch
                {
                }
                _player = null;
            }
            if (_host != null)
            {
                try
                {
                    if (Application.isPlaying)
                    {
                        UnityEngine.Object.Destroy(_host);
                    }
                    else
                    {
                        UnityEngine.Object.DestroyImmediate(_host);
                    }
                }
                catch
                {
                }
                _host = null;
            }
            _target = null;
            Prepared = null;
            Started = null;
            LoopPointReached = null;
            SeekCompleted = null;
            ErrorReceived = null;
        }

        private bool EnsurePlayer()
        {
            if (_disposed || !IsSupported)
            {
                return false;
            }
            if (_player != null)
            {
                return true;
            }
            try
            {
                GameObject host = new GameObject("AetherVideoPlayerBackend");
                host.hideFlags = HideFlags.HideAndDontSave;
                Component component = host.AddComponent(_playerType);
                if (component == null)
                {
                    UnityEngine.Object.DestroyImmediate(host);
                    return false;
                }
                _host = host;
                _player = component;
                SetProperty("playOnAwake", false);
                SetProperty("waitForFirstFrame", true);
                SetProperty("isLooping", _loop);
                SetProperty("playbackSpeed", _playbackRate);
                if (_audioOutputModeType != null)
                {
                    SetProperty("audioOutputMode", Enum.Parse(_audioOutputModeType, "Direct"));
                }
                ApplyTarget();
                ApplySource();
                BindEvents();
                return true;
            }
            catch
            {
                if (_host != null)
                {
                    try
                    {
                        UnityEngine.Object.DestroyImmediate(_host);
                    }
                    catch
                    {
                    }
                    _host = null;
                }
                _player = null;
                return false;
            }
        }

        private void ApplySource()
        {
            if (_player == null || _sourceType == null)
            {
                return;
            }
            try
            {
                if (_hasClip && _clip != null)
                {
                    SetProperty("source", Enum.Parse(_sourceType, "VideoClip"));
                    SetProperty("clip", _clip);
                }
                else if (_hasUrl)
                {
                    SetProperty("source", Enum.Parse(_sourceType, "Url"));
                    SetProperty("url", _url ?? string.Empty);
                }
            }
            catch
            {
            }
        }

        private void ApplyTarget()
        {
            if (_player == null)
            {
                return;
            }
            // Clear/assign targetTexture independently so a renderMode failure can never
            // leave a stale RenderTexture attached.
            SetProperty("targetTexture", _target);
            if (_renderModeType != null)
            {
                try
                {
                    SetProperty("renderMode", Enum.Parse(_renderModeType, RenderModeName(_target != null)));
                }
                catch
                {
                }
            }
        }

        private void ApplyAudio()
        {
            if (_player == null)
            {
                return;
            }
            try
            {
                object count = GetProperty("audioTrackCount");
                int tracks = count != null ? Convert.ToInt32(count, CultureInfo.InvariantCulture) : 0;
                if (tracks <= 0)
                {
                    return;
                }
                InvokeMethod("SetDirectAudioMute", (ushort)0, _muted);
                InvokeMethod("SetDirectAudioVolume", (ushort)0, _volume);
            }
            catch
            {
            }
        }

        private void BindEvents()
        {
            BindEvent("prepareCompleted", "HandlePrepareCompleted");
            BindEvent("started", "HandleStarted");
            BindEvent("loopPointReached", "HandleLoopPointReached");
            BindEvent("seekCompleted", "HandleSeekCompleted");
            if (!BindEvent("errorReceived", "HandleErrorReceived"))
            {
                BindEvent("errorReceived", "HandleErrorReceivedSingle");
            }
        }

        private bool BindEvent(string eventName, string methodName)
        {
            if (_player == null || _playerType == null)
            {
                return false;
            }
            try
            {
                EventInfo info = _playerType.GetEvent(eventName, BindingFlags.Public | BindingFlags.Instance);
                if (info == null || info.EventHandlerType == null)
                {
                    return false;
                }
                MethodInfo helper = typeof(AetherUnityVideoBackend).GetMethod(
                    methodName, BindingFlags.Instance | BindingFlags.NonPublic);
                if (helper == null)
                {
                    return false;
                }
                if (helper.IsGenericMethodDefinition)
                {
                    helper = helper.MakeGenericMethod(_playerType);
                }
                Delegate handler = Delegate.CreateDelegate(info.EventHandlerType, this, helper);
                info.AddEventHandler(_player, handler);
                BoundEvent bound = new BoundEvent();
                bound.Info = info;
                bound.Handler = handler;
                _boundEvents.Add(bound);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void HandlePrepareCompleted<T>(T source)
        {
            _preparing = false;
            ApplyAudio();
            if (Prepared != null)
            {
                Prepared();
            }
        }

        private void HandleStarted<T>(T source)
        {
            _preparing = false;
            ApplyAudio();
            if (Started != null)
            {
                Started();
            }
        }

        private void HandleLoopPointReached<T>(T source)
        {
            if (LoopPointReached != null)
            {
                LoopPointReached();
            }
        }

        private void HandleSeekCompleted<T>(T source)
        {
            if (SeekCompleted != null)
            {
                SeekCompleted();
            }
        }

        private void HandleErrorReceived<T>(T source, string message)
        {
            _preparing = false;
            RaiseError(message);
        }

        private void HandleErrorReceivedSingle<T>(T source)
        {
            _preparing = false;
            RaiseError(AetherVideoMessages.PlaybackFailed);
        }

        private void RaiseError(string message)
        {
            if (ErrorReceived != null)
            {
                ErrorReceived(string.IsNullOrEmpty(message) ? AetherVideoMessages.PlaybackFailed : message);
            }
        }

        private PropertyInfo FindProperty(string name)
        {
            if (_playerType == null)
            {
                return null;
            }
            return _playerType.GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
        }

        private object GetProperty(string name)
        {
            if (_player == null)
            {
                return null;
            }
            try
            {
                PropertyInfo property = FindProperty(name);
                return property != null ? property.GetValue(_player, null) : null;
            }
            catch
            {
                return null;
            }
        }

        private void SetProperty(string name, object value)
        {
            if (_player == null)
            {
                return;
            }
            try
            {
                PropertyInfo property = FindProperty(name);
                if (property != null && property.CanWrite)
                {
                    property.SetValue(_player, value, null);
                }
            }
            catch
            {
            }
        }

        private bool ReadBool(string name)
        {
            object value = GetProperty(name);
            if (value is bool)
            {
                return (bool)value;
            }
            return false;
        }

        private double ReadDouble(string name)
        {
            object value = GetProperty(name);
            if (value == null)
            {
                return 0.0;
            }
            try
            {
                double result = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                return double.IsNaN(result) || double.IsInfinity(result) ? 0.0 : result;
            }
            catch
            {
                return 0.0;
            }
        }

        private void Invoke(string methodName, params object[] args)
        {
            if (_player == null || _playerType == null)
            {
                return;
            }
            try
            {
                MethodInfo method = _playerType.GetMethod(
                    methodName, BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null);
                if (method != null)
                {
                    method.Invoke(_player, null);
                }
            }
            catch
            {
            }
        }

        private void InvokeMethod(string methodName, params object[] args)
        {
            if (_player == null || _playerType == null || args == null)
            {
                return;
            }
            try
            {
                Type[] types = new Type[args.Length];
                for (int i = 0; i < args.Length; i++)
                {
                    types[i] = args[i] != null ? args[i].GetType() : typeof(object);
                }
                MethodInfo method = _playerType.GetMethod(
                    methodName, BindingFlags.Public | BindingFlags.Instance, null, types, null);
                if (method != null)
                {
                    method.Invoke(_player, args);
                }
            }
            catch
            {
            }
        }
    }
}
