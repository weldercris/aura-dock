using System.Runtime.InteropServices;
using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Display;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Infrastructure.Windowing.Placement;

public sealed class Screens : IScreens
{
    private const uint PrimaryFlag = 1;
    private const int EffectiveDpi = 0;
    private const double DefaultDpi = 96;

    public IReadOnlyList<ScreenArea> GetOthers()
    {
        var monitors = new List<nint>();
        User32.EnumDisplayMonitors(0, 0, (monitor, _, _, _) =>
        {
            monitors.Add(monitor);
            return true;
        }, 0);

        var result = new List<ScreenArea>();
        foreach (var monitor in monitors)
        {
            if (Read(monitor) is not { } info || (info.Flags & PrimaryFlag) != 0) continue;
            var scale = ShCore.GetDpiForMonitor(monitor, EffectiveDpi, out _, out var dpi) == 0 ? dpi / DefaultDpi : 1;
            result.Add(new ScreenArea(ToRect(info.Bounds), scale));
        }
        return result;
    }

    private static MonitorInfo? Read(nint monitor)
    {
        var info = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        return User32.GetMonitorInfoW(monitor, ref info) ? info : null;
    }

    private static ScreenRect ToRect(NativeRect rect) => new(rect.Left, rect.Top, rect.Right - rect.Left, rect.Bottom - rect.Top);
}
