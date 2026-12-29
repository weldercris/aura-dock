using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Docking;

namespace AuraDock.UseCases.Windowing.Placement;

public sealed class ClearDockSide(IWindowPlacement placement)
{
    // Maximized windows keep their borders a little outside the free area.
    private const double FrameLength = 16;

    public void Execute(IReadOnlyList<AppWindow> windows, DockPosition position, double thickness, ScreenRect screen)
    {
        if (thickness <= 0) return;
        foreach (var window in windows.Where(window => !window.IsMinimized && !window.IsFullscreen && AppFilter.IsApp(window)))
        {
            // Measured from the corner of the screen, which only for the main one is zero.
            var local = Move(window.Bounds, -screen.Left, -screen.Top);
            var canResize = placement.CanResize(window.Handle);
            var place = position switch
            {
                DockPosition.Left => SideClearance.FromLeft(local, thickness, canResize),
                DockPosition.Right => SideClearance.FromRight(local, screen.Width - thickness, canResize),
                _ => SideClearance.FromBottom(local, screen.Height - thickness, screen.Height, canResize)
            };
            if (place is not { } bounds || (window.IsMaximized && IsFrameOnly(local, position, thickness, screen.Width, screen.Height))) continue;
            // A maximized window that missed the change of the free area takes it when it is maximized again.
            placement.Place(window.Handle, Move(bounds, screen.Left, screen.Top));
            if (window.IsMaximized) placement.Maximize(window.Handle);
        }
    }

    private static ScreenRect Move(ScreenRect bounds, double x, double y) => bounds with { Left = bounds.Left + x, Top = bounds.Top + y };

    private static bool IsFrameOnly(ScreenRect bounds, DockPosition position, double thickness, double screenWidth, double screenHeight) => position switch
    {
        DockPosition.Left => bounds.Left >= thickness - FrameLength,
        DockPosition.Right => bounds.Right <= screenWidth - thickness + FrameLength,
        _ => bounds.Bottom <= screenHeight - thickness + FrameLength
    };
}
