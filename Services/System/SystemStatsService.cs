using System;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace SwitchMosaic_new.Services.System
{
    public class SystemStatsService : IDisposable
    {
        private CancellationTokenSource _cts;
        private readonly object _syncLock = new();
        private float _cachedCpuPercent = 0f;
        private float _cachedRamPercent = 0f;
        private int? _cachedFanRpm = null;
        private const float EmaAlpha = 0.3f;

        // CPU sampling state
        private ulong _prevIdleTime = 0;
        private ulong _prevKernelTime = 0;
        private ulong _prevUserTime = 0;

        public SystemStatsService()
        {
            _cts = new CancellationTokenSource();

            // Prime GetSystemTimes
            if (GetSystemTimes(out var idle, out var kernel, out var user))
            {
                _prevIdleTime = idle;
                _prevKernelTime = kernel;
                _prevUserTime = user;
            }

            // Start background sampling
            _ = Task.Run(() => SamplingLoop(_cts.Token), _cts.Token);
        }

        private async Task SamplingLoop(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    // Sample CPU
                    float cpuPercent = SampleCpuPercent();

                    // Sample RAM
                    float ramPercent = SampleRamPercent();

                    // Sample Fan
                    int? fanRpm = SampleFanRpm();

                    // Update cache with EMA smoothing
                    lock (_syncLock)
                    {
                        _cachedCpuPercent = (_cachedCpuPercent * (1f - EmaAlpha)) + (cpuPercent * EmaAlpha);
                        _cachedRamPercent = (_cachedRamPercent * (1f - EmaAlpha)) + (ramPercent * EmaAlpha);
                        if (fanRpm.HasValue)
                            _cachedFanRpm = fanRpm;
                    }

                    await Task.Delay(500, ct);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch
                {
                    // Swallow errors and continue sampling
                }
            }
        }

        private float SampleCpuPercent()
        {
            try
            {
                if (!GetSystemTimes(out var idle, out var kernel, out var user))
                    return 0f;

                ulong idleTime = idle;
                ulong kernelTime = kernel;
                ulong userTime = user;

                ulong idleDelta = idleTime - _prevIdleTime;
                ulong kernelDelta = kernelTime - _prevKernelTime;
                ulong userDelta = userTime - _prevUserTime;

                _prevIdleTime = idleTime;
                _prevKernelTime = kernelTime;
                _prevUserTime = userTime;

                ulong systemDelta = kernelDelta + userDelta;
                if (systemDelta == 0)
                    return 0f;

                float cpuUsage = (float)((systemDelta - idleDelta) * 100.0 / systemDelta);
                cpuUsage = Math.Max(0f, Math.Min(100f, cpuUsage));
                return cpuUsage;
            }
            catch
            {
                return 0f;
            }
        }

        private float SampleRamPercent()
        {
            try
            {
                var memStatus = new MemoryStatusEx();
                if (!GlobalMemoryStatusEx(ref memStatus))
                    return 0f;

                double total = (double)memStatus.TotalPhys;
                double available = (double)memStatus.AvailPhys;

                if (total <= 0)
                    return 0f;

                float usage = (float)(((total - available) / total) * 100.0);
                return Math.Max(0f, Math.Min(100f, usage));
            }
            catch
            {
                return 0f;
            }
        }

        private int? SampleFanRpm()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_Fan"))
                {
                    foreach (ManagementObject mo in searcher.Get())
                    {
                        try
                        {
                            object speedObj = mo["DesiredSpeed"] ?? mo["CurrentSpeed"];
                            if (speedObj != null && int.TryParse(speedObj.ToString(), out var speed))
                                return speed;
                        }
                        catch { }
                    }
                }
            }
            catch { }

            return null;
        }

        public float GetCpuUsage()
        {
            lock (_syncLock)
                return _cachedCpuPercent;
        }

        public float GetRamUsagePercent()
        {
            lock (_syncLock)
                return _cachedRamPercent;
        }

        public int? GetFanSpeedRpm()
        {
            lock (_syncLock)
                return _cachedFanRpm;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetSystemTimes(out ulong lpIdleTime, out ulong lpKernelTime, out ulong lpUserTime);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx lpBuffer);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct MemoryStatusEx
        {
            public uint Size;
            public uint MemoryLoad;
            public ulong TotalPhys;
            public ulong AvailPhys;
            public ulong TotalPageFile;
            public ulong AvailPageFile;
            public ulong TotalVirtual;
            public ulong AvailVirtual;
            public ulong AvailExtendedVirtual;

            public MemoryStatusEx()
            {
                Size = (uint)Marshal.SizeOf(typeof(MemoryStatusEx));
                MemoryLoad = 0;
                TotalPhys = 0;
                AvailPhys = 0;
                TotalPageFile = 0;
                AvailPageFile = 0;
                TotalVirtual = 0;
                AvailVirtual = 0;
                AvailExtendedVirtual = 0;
            }
        }

        public void Dispose()
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }
    }
}
