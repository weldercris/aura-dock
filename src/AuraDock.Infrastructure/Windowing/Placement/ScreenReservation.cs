using System.Runtime.InteropServices;
using AuraDock.Domain.Windowing;
using AuraDock.Infrastructure.Native.Display;
using AuraDock.Infrastructure.Native.Drawing;
using AuraDock.Infrastructure.Native.Libraries;
using AuraDock.Infrastructure.Native.Windowing;
using AuraDock.Infrastructure.Shell;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Infrastructure.Windowing.Placement;

internal sealed class ScreenReservation(nint window, ScreenRect? screen) : IScreenReservation
{
    private const int CallbackMessage = 0x0401;
    private const uint PrimaryMonitor = 1;
    private bool isActive;
    private (ScreenEdge Edge, int Thickness)? current;

    public bool Reserve(ScreenEdge edge, int thickness)
    {
        if (current == (edge, thickness)) return false;
        if (thickness <= 0)
        {
            Release();
            current = (edge, thickness);
            return true;
        }

        // Changing the place of the same reservation spares the windows from resizing twice, which some apps do not follow.
        current = (edge, thickness);
        Apply(edge, thickness);
        return true;
    }

    // Asks the system directly, because what WPF knows about the free area can be old.
    public bool IsHonored(out string freeArea)
    {
        var center = screen is { } other ? new NativePoint { X = (int)other.CenterX, Y = (int)other.CenterY } : new NativePoint();
        var monitor = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        User32.GetMonitorInfoW(User32.MonitorFromPoint(center, PrimaryMonitor), ref monitor);
        var area = monitor.WorkArea;
        freeArea = $"{area.Left},{area.Top} a {area.Right},{area.Bottom}";
        if (current is not { Thickness: > 0 } place) return true;
        var distance = place.Edge switch
        {
            ScreenEdge.Left => area.Left - monitor.Bounds.Left,
            ScreenEdge.Top => area.Top - monitor.Bounds.Top,
            ScreenEdge.Right => monitor.Bounds.Right - area.Right,
            _ => monitor.Bounds.Bottom - area.Bottom
        };
        return Math.Abs(distance - place.Thickness) <= 1;
    }

    // Starts over, for when Windows did not follow the change of an existing strip.
    public void Renew()
    {
        if (current is not { } place) return;
        Release();
        Reserve(place.Edge, place.Thickness);
    }

    private void Apply(ScreenEdge edge, int thickness)
    {
        var data = CreateData();
        if (!isActive) AppBar.Send(Shell32.NewAppBar, ref data);
        isActive = true;

        data.Edge = (int)edge;
        data.Bounds = GetScreenBounds();
        Trim(ref data, edge, thickness);
        AppBar.Send(Shell32.QueryAppBarPosition, ref data);
        Trim(ref data, edge, thickness);
        AppBar.Send(Shell32.SetAppBarPosition, ref data);
    }

    private NativeRect GetScreenBounds() => screen is { } other
        ? new NativeRect { Left = (int)other.Left, Top = (int)other.Top, Right = (int)other.Right, Bottom = (int)other.Bottom }
        : new NativeRect { Right = User32.GetSystemMetrics(User32.ScreenWidthMetric), Bottom = User32.GetSystemMetrics(User32.ScreenHeightMetric) };

    private void Release()
    {
        current = null;
        if (!isActive) return;
        var data = CreateData();
        AppBar.Send(Shell32.RemoveAppBar, ref data);
        isActive = false;
    }

    public void Dispose() => Release();

    private AppBarData CreateData() => new()
    {
        Length = Marshal.SizeOf<AppBarData>(),
        Window = window,
        CallbackMessage = CallbackMessage
    };

    private static void Trim(ref AppBarData data, ScreenEdge edge, int thickness)
    {
        switch (edge)
        {
            case ScreenEdge.Left: data.Bounds.Right = data.Bounds.Left + thickness; break;
            case ScreenEdge.Top: data.Bounds.Bottom = data.Bounds.Top + thickness; break;
            case ScreenEdge.Right: data.Bounds.Left = data.Bounds.Right - thickness; break;
            case ScreenEdge.Bottom: data.Bounds.Top = data.Bounds.Bottom - thickness; break;
        }
    }
}
