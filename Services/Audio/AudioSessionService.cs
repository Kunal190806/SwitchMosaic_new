using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using NAudio.CoreAudioApi;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Threading;

namespace SwitchMosaic_new.Services.Audio
{
    public class AudioSessionInfo : INotifyPropertyChanged
    {
        private string _sessionIdentifier = "";
        private string _displayName = "";
        private float _volume;
        private bool _isMuted;
        private int _processId;

        public string SessionIdentifier { get => _sessionIdentifier; set { _sessionIdentifier = value; OnPropertyChanged(nameof(SessionIdentifier)); } }
        public string DisplayName { get => _displayName; set { _displayName = value; OnPropertyChanged(nameof(DisplayName)); } }
        public float Volume { get => _volume; set { _volume = value; OnPropertyChanged(nameof(Volume)); } }
        public bool IsMuted { get => _isMuted; set { _isMuted = value; OnPropertyChanged(nameof(IsMuted)); } }
        public int ProcessId { get => _processId; set { _processId = value; OnPropertyChanged(nameof(ProcessId)); } }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class AudioSessionService : IDisposable
    {
        private readonly MMDeviceEnumerator _enumerator = new();
        private readonly MMDevice _device;
        private readonly AudioSessionManager _sessionManager;
        private readonly Timer _timer;
        private float _lastMaster = -1f;
        private bool _lastMute = false;
        private float _lastPeak = -1f;

        public ObservableCollection<AudioSessionInfo> Sessions { get; } = new();

        public event Action<float, bool>? MasterVolumeChanged;
        public event Action<float>? MasterPeakChanged;

        public AudioSessionService()
        {
            _device = _enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            _sessionManager = _device.AudioSessionManager;
            RefreshSessions();

            // start periodic refresh every 300ms for smoother peak response
            _timer = new Timer(_ => PeriodicRefresh(), null, 300, 300);
        }

        private void PeriodicRefresh()
        {
            try
            {
                RefreshSessions();

                var v = GetMasterVolume();
                var m = GetMasterMute();
                if (Math.Abs(v - _lastMaster) > 0.001f || m != _lastMute)
                {
                    _lastMaster = v;
                    _lastMute = m;
                    try
                    {
                        MasterVolumeChanged?.Invoke(v, m);
                    }
                    catch { }
                }

                // read audio peak for pulsing
                try
                {
                    var peak = _device.AudioMeterInformation?.MasterPeakValue ?? 0f; // 0..1
                    if (Math.Abs(peak - _lastPeak) > 0.001f)
                    {
                        _lastPeak = peak;
                        try { MasterPeakChanged?.Invoke(peak); } catch { }
                    }
                }
                catch { }
            }
            catch { }
        }

        public void RefreshSessions()
        {
            try
            {
                var current = new global::System.Collections.Generic.List<AudioSessionInfo>();
                var sessionEnumerator = _session_manager_sessions_delegate();
                var foundPids = new global::System.Collections.Generic.HashSet<int>();

                for (int i = 0; i < sessionEnumerator.Count; i++)
                {
                    var session = sessionEnumerator[i];
                    try
                    {
                        var simpleVol = session.SimpleAudioVolume;
                        var pid = (int)session.GetProcessID;
                        foundPids.Add(pid);
                        string display = session.DisplayName;
                        if (string.IsNullOrEmpty(display))
                        {
                            try
                            {
                                var p = Process.GetProcessById(pid);
                                if (p != null) display = p.ProcessName;
                            }
                            catch { }
                        }

                        current.Add(new AudioSessionInfo
                        {
                            SessionIdentifier = string.Empty,
                            DisplayName = display ?? string.Empty,
                            Volume = simpleVol?.Volume ?? 0f,
                            IsMuted = simpleVol?.Mute ?? false,
                            ProcessId = pid
                        });
                    }
                    catch
                    {
                        // ignore individual session errors
                    }
                }

                // Update Sessions collection in-place to avoid cross-thread and binding issues
                // Add or update existing
                foreach (var s in current)
                {
                    var existing = Sessions.FirstOrDefault(x => x.ProcessId == s.ProcessId);
                    if (existing != null)
                    {
                        existing.DisplayName = s.DisplayName;
                        existing.Volume = s.Volume;
                        existing.IsMuted = s.IsMuted;
                    }
                    else
                    {
                        Sessions.Add(s);
                    }
                }

                // Remove sessions that are no longer present
                var toRemove = Sessions.Where(x => !foundPids.Contains(x.ProcessId)).ToList();
                foreach (var r in toRemove)
                    Sessions.Remove(r);
            }
            catch
            {
                // ignore overall errors
            }
        }

        // helper to access session manager sessions in a way that avoids name conflicts
        private SessionCollection _session_manager_sessions_delegate()
        {
            return _sessionManager.Sessions;
        }

        public void SetSessionVolume(int processId, float volume)
        {
            try
            {
                var sa = GetSimpleAudioVolumeForProcess(processId);
                if (sa != null)
                    sa.Volume = volume;
            }
            catch { }
        }

        public void SetSessionMute(int processId, bool mute)
        {
            try
            {
                var sa = GetSimpleAudioVolumeForProcess(processId);
                if (sa != null)
                    sa.Mute = mute;
            }
            catch { }
        }

        private SimpleAudioVolume? GetSimpleAudioVolumeForProcess(int pid)
        {
            var sessionEnumerator = _sessionManager.Sessions;
            for (int i = 0; i < sessionEnumerator.Count; i++)
            {
                var session = sessionEnumerator[i];
                try
                {
                    var p = (int)session.GetProcessID;
                    if (p == pid)
                    {
                        return session.SimpleAudioVolume;
                    }
                }
                catch { }
            }
            return null;
        }

        // System/master volume helpers
        public float GetMasterVolume()
        {
            try
            {
                return _device.AudioEndpointVolume?.MasterVolumeLevelScalar ?? 0f;
            }
            catch { return 0f; }
        }

        public void SetMasterVolume(float level)
        {
            try
            {
                if (_device.AudioEndpointVolume != null)
                    _device.AudioEndpointVolume.MasterVolumeLevelScalar = level;
            }
            catch { }
        }

        public bool GetMasterMute()
        {
            try
            {
                return _device.AudioEndpointVolume?.Mute ?? false;
            }
            catch { return false; }
        }

        public void SetMasterMute(bool mute)
        {
            try
            {
                if (_device.AudioEndpointVolume != null)
                    _device.AudioEndpointVolume.Mute = mute;
            }
            catch { }
        }

        public void Dispose()
        {
            try { _timer?.Dispose(); } catch { }
            _device?.Dispose();
            _enumerator?.Dispose();
        }
    }
}
