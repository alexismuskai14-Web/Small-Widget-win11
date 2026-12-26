using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Threading;

namespace SmallWidget;

public partial class MainWindow : System.Windows.Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly List<PerformanceCounter> _gpuCounters = [];
    private PerformanceCounter? _cpuCounter;

    public MainWindow()
    {
        InitializeComponent();
        SetupCounters();

        _timer.Tick += (_, _) => RefreshReadings();
        _timer.Start();
        RefreshReadings();
    }

    private void SetupCounters()
    {
        try
        {
            _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            _cpuCounter.NextValue();
        }
        catch
        {
            _cpuCounter?.Dispose();
            _cpuCounter = null;
        }

        try
        {
            var category = new PerformanceCounterCategory("GPU Engine");
            foreach (var name in category.GetInstanceNames())
            {
                if (name.Contains("engtype_3D", StringComparison.OrdinalIgnoreCase))
                {
                    var counter = new PerformanceCounter("GPU Engine", "Utilization Percentage", name);
                    counter.NextValue();
                    _gpuCounters.Add(counter);
                }
            }
        }
        catch
        {
            DisposeGpuCounters();
        }
    }

    private void RefreshReadings()
    {
        CpuValue.Text = ReadCpu();
        RamValue.Text = ReadRam();
        GpuValue.Text = ReadGpu();
        BatteryValue.Text = ReadBattery();
        UpdatedValue.Text = $"Updated {DateTime.Now:HH:mm:ss}";
    }

    private string ReadCpu()
    {
        try
        {
            return _cpuCounter is null ? "N/A" : $"{Math.Clamp(_cpuCounter.NextValue(), 0, 100):0}%";
        }
        catch
        {
            return "N/A";
        }
    }

    private static string ReadRam()
    {
        var status = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
        if (!GlobalMemoryStatusEx(ref status) || status.TotalPhysical == 0)
        {
            return "N/A";
        }

        var usedPercent = (status.TotalPhysical - status.AvailablePhysical) * 100.0 / status.TotalPhysical;
        return $"{Math.Clamp(usedPercent, 0, 100):0}%";
    }

    private string ReadGpu()
    {
        try
        {
            if (_gpuCounters.Count == 0)
            {
                return "N/A";
            }

            var total = _gpuCounters.Sum(counter => counter.NextValue());
            return $"{Math.Clamp(total, 0, 100):0}%";
        }
        catch
        {
            return "N/A";
        }
    }

    private static string ReadBattery()
    {
        if (!GetSystemPowerStatus(out var status) || status.BatteryLifePercent > 100)
        {
            return "N/A";
        }

        return $"{status.BatteryLifePercent}%";
    }

    private void DisposeGpuCounters()
    {
        foreach (var counter in _gpuCounters)
        {
            counter.Dispose();
        }

        _gpuCounters.Clear();
    }

    protected override void OnClosed(EventArgs e)
    {
        _timer.Stop();
        _cpuCounter?.Dispose();
        DisposeGpuCounters();
        base.OnClosed(e);
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetSystemPowerStatus(out SystemPowerStatus status);

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatusEx
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhysical;
        public ulong AvailablePhysical;
        public ulong TotalPageFile;
        public ulong AvailablePageFile;
        public ulong TotalVirtual;
        public ulong AvailableVirtual;
        public ulong AvailableExtendedVirtual;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SystemPowerStatus
    {
        public byte ACLineStatus;
        public byte BatteryFlag;
        public byte BatteryLifePercent;
        public byte SystemStatusFlag;
        public uint BatteryLifeTime;
        public uint BatteryFullLifeTime;
    }
}
