using System.Windows;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Theming;

namespace AuraDock.Desktop.Features.Docking;

internal static class DockPlacement
{
    private const double LabelRoom = 60;
    private const double SideLabelRoom = 240;

    // The top bar is only on the main screen, which is the one used when there is no other.
    public static Rect GetWindowBounds(ShellTheme theme, Rect? otherScreen = null)
    {
        var screen = otherScreen ?? ScreenAreas.Main;
        var barRoom = otherScreen is null ? theme.BarRoom : 0;
        var dock = theme.Dock;
        var depth = dock.EffectiveMagnifiedSize + dock.EdgeDistance + theme.Animation.BounceHeight + 18;

        if (dock.Position == DockPosition.Bottom)
        {
            var windowHeight = depth + LabelRoom;
            return new Rect(screen.Left, screen.Bottom - windowHeight, screen.Width, windowHeight);
        }

        var windowWidth = depth + SideLabelRoom;
        var left = dock.Position == DockPosition.Left ? screen.Left : screen.Right - windowWidth;
        return new Rect(left, screen.Top + barRoom, windowWidth, screen.Height - barRoom);
    }

    public static Rect GetGlassRegion(ShellTheme theme, Rect? otherScreen = null)
    {
        var window = GetWindowBounds(theme, otherScreen);
        var dock = theme.Dock;
        return dock.Position switch
        {
            DockPosition.Left => new Rect(window.X + dock.EdgeDistance, window.Y, dock.Thickness, window.Height),
            DockPosition.Right => new Rect(window.Right - dock.EdgeDistance - dock.Thickness, window.Y, dock.Thickness, window.Height),
            _ => new Rect(window.X + (theme.HasPanel ? dock.EdgeDistance : 0), window.Bottom - dock.EdgeDistance - dock.Thickness, window.Width - (theme.HasPanel ? 2 * dock.EdgeDistance : 0), dock.Thickness)
        };
    }

    // The panel goes to the edge when a window comes near, so its distance from the edge is not taken from the windows.
    public static double GetReservedThickness(ShellTheme theme)
    {
        if (theme.Dock.AutoHide) return 0;
        return theme.Dock.Thickness + (theme.HasPanel ? 0 : 2 * theme.Dock.EdgeDistance);
    }
}
