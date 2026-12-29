using System.Windows;
using AuraDock.Desktop.Common.Drawing;
using AuraDock.Desktop.Common.Windowing;
using AuraDock.Domain.Docking;
using AuraDock.Domain.Theming;
using AuraDock.UseCases.Shell;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Desktop.Features.Docking;

// Keeps one dock in each screen other than the main one, following the monitors that are connected.
internal sealed class SecondaryDocks(IScreenReservations reservations, ClearDockSide clearDockSide, DockIconFactory icons, GlassRenderer glass) : IDisposable
{
    private readonly List<SecondaryDock> docks = [];
    private Func<DockWindow, nint> prepare = _ => 0;
    private ShellTheme theme = new();
    private IReadOnlyList<DockEntry> entries = [];

    public void Attach(Func<DockWindow, nint> prepareWindow) => prepare = prepareWindow;

    public void Apply(ShellTheme newTheme, IReadOnlyList<DockEntry> newEntries)
    {
        theme = newTheme;
        entries = newEntries;
        MatchScreens();
        foreach (var dock in docks) dock.Apply(theme, entries, icons, glass);
    }

    public void SetEntries(IReadOnlyList<DockEntry> newEntries)
    {
        entries = newEntries;
        foreach (var dock in docks) dock.Window.SetEntries(entries, icons);
    }

    public void Update(ShellSnapshot snapshot)
    {
        foreach (var dock in docks) dock.Update(snapshot, glass);
    }

    public void ShowPreview(nint window, ScaledImage? preview)
    {
        foreach (var dock in docks) dock.Window.ShowPreview(window, preview);
    }

    public void PaintGlass()
    {
        foreach (var dock in docks) dock.PaintGlass(glass);
    }

    // Runs from time to time, because a monitor can be connected, removed or moved at any moment.
    public void Refresh()
    {
        if (MatchScreens())
        {
            foreach (var dock in docks) dock.Apply(theme, entries, icons, glass);
        }
        foreach (var dock in docks) dock.Window.RestorePosition();
    }

    public void Dispose() => Clear();

    private bool MatchScreens()
    {
        var screens = theme.Dock.ShowOnAllScreens ? WindowPlatform.Screens.GetOthers() : [];
        if (screens.SequenceEqual(docks.Select(dock => dock.Screen))) return false;
        Clear();
        foreach (var screen in screens)
        {
            var window = new DockWindow { WindowStartupLocation = WindowStartupLocation.Manual };
            var handle = prepare(window);
            docks.Add(new SecondaryDock(screen, window, reservations.Create(handle, screen.Bounds), clearDockSide));
        }
        return true;
    }

    private void Clear()
    {
        foreach (var dock in docks) dock.Dispose();
        docks.Clear();
    }
}
