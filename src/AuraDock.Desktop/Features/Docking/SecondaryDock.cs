using System.Windows;
using System.Windows.Threading;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming;
using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Docking;
using AuraDock.UseCases.Shell;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Desktop.Features.Docking;

// The dock of one screen other than the main one.
internal sealed class SecondaryDock : IDisposable
{
    private const int MaximumRenewals = 3;

    private readonly IScreenReservation reservation;
    private readonly ClearDockSide clearDockSide;
    private readonly DispatcherTimer clearanceTimer = new() { Interval = TimeSpan.FromMilliseconds(500) };
    private ShellTheme chosenTheme = new();
    private ShellTheme theme = new();
    private IReadOnlyList<AppWindow> windows = [];
    private int renewals;

    public SecondaryDock(ScreenArea screen, DockWindow window, IScreenReservation reservation, ClearDockSide clearDockSide)
    {
        Screen = screen;
        Window = window;
        this.reservation = reservation;
        this.clearDockSide = clearDockSide;
        window.OtherScreen = screen;
        clearanceTimer.Tick += (_, _) => ClearSide();
    }

    public ScreenArea Screen { get; }
    public DockWindow Window { get; }

    private int Thickness => (int)Math.Ceiling(DockPlacement.GetReservedThickness(theme) * Screen.Scale);

    public void Apply(ShellTheme newTheme, IReadOnlyList<DockEntry> entries, DockIconFactory icons, GlassRenderer glass)
    {
        chosenTheme = newTheme;
        theme = FitDock();
        Window.Apply(theme, entries, icons);
        if (!Window.IsLoaded)
        {
            Window.Show();
            // Only an open window is placed in the pixels of a screen with another scale.
            Window.RestorePosition();
        }
        PaintGlass(glass);
        Reserve();
    }

    public void Update(ShellSnapshot snapshot, GlassRenderer glass)
    {
        windows = Screen.Select(snapshot.OpenWindows);
        var fitted = FitDock();
        if (fitted.Dock != theme.Dock)
        {
            theme = fitted;
            Window.Fit(theme);
            PaintGlass(glass);
        }
        Window.Update(snapshot);
        var visibility = Screen.IsCovered(windows, Thickness > 0) ? Visibility.Hidden : Visibility.Visible;
        if (Window.Visibility != visibility) Window.Visibility = visibility;
    }

    public void PaintGlass(GlassRenderer glass) =>
        Window.SetGlass(glass.CreateBrush(DockPlacement.GetGlassRegion(theme, Window.OtherBounds), theme.Dock.Blur));

    public void Dispose()
    {
        clearanceTimer.Stop();
        reservation.Dispose();
        Window.Close();
    }

    private ShellTheme FitDock()
    {
        var scale = Screen.Scale;
        var panel = DockPlacement.GetGlassRegion(chosenTheme, Window.OtherBounds);
        return chosenTheme.WithFittedDock(PanelContact.IsTouched(windows, new ScreenRect(panel.X * scale, panel.Y * scale, panel.Width * scale, panel.Height * scale)));
    }

    private void Reserve()
    {
        var edge = theme.Dock.Position switch
        {
            DockPosition.Left => ScreenEdge.Left,
            DockPosition.Right => ScreenEdge.Right,
            _ => ScreenEdge.Bottom
        };
        if (!reservation.Reserve(edge, Thickness)) return;
        renewals = 0;
        clearanceTimer.Stop();
        clearanceTimer.Start();
    }

    // The windows get a moment to follow the new free area by themselves.
    private void ClearSide()
    {
        clearanceTimer.Stop();
        if (!reservation.IsHonored(out _) && renewals < MaximumRenewals)
        {
            renewals++;
            reservation.Renew();
            clearanceTimer.Start();
            return;
        }
        var movable = windows.Where(window => window.IsMaximized || !Screen.Covers(window.Bounds)).ToList();
        clearDockSide.Execute(movable, theme.Dock.Position, Thickness, Screen.Bounds);
    }
}
