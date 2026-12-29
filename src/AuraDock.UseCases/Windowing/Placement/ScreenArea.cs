using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Docking;

namespace AuraDock.UseCases.Windowing.Placement;

// In pixels, like the place of the open windows. Our own windows are measured in units, in the scale of the screen where they are.
public sealed record ScreenArea(ScreenRect Bounds, double Scale)
{
    private const double Tolerance = 1;

    public ScreenRect BoundsInUnits => new(Bounds.Left / Scale, Bounds.Top / Scale, Bounds.Width / Scale, Bounds.Height / Scale);

    // The windows that are mostly on this screen, from front to back.
    public IReadOnlyList<AppWindow> Select(IReadOnlyList<AppWindow> windows) => windows
        .Where(window => !window.IsMinimized && AppFilter.IsApp(window) && Contains(window.Bounds.CenterX, window.Bounds.CenterY))
        .ToList();

    // A window in full screen counts even when the person is using another screen. Without room reserved for the dock, a maximized window also takes everything.
    public bool IsCovered(IReadOnlyList<AppWindow> selected, bool isRoomReserved)
    {
        foreach (var window in selected)
        {
            if (Covers(window.Bounds)) return !window.IsMaximized || isRoomReserved;
            // Small windows kept on top, such as a floating video, say nothing about what is behind them.
            if (!window.IsPinned) return false;
        }
        return false;
    }

    public bool Covers(ScreenRect window) =>
        window.Left <= Bounds.Left + Tolerance && window.Top <= Bounds.Top + Tolerance
        && window.Right >= Bounds.Right - Tolerance && window.Bottom >= Bounds.Bottom - Tolerance;

    public bool Contains(double x, double y) => x >= Bounds.Left && x < Bounds.Right && y >= Bounds.Top && y < Bounds.Bottom;
}
