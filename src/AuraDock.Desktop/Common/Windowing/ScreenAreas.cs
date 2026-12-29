using System.Windows;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Desktop.Common.Windowing;

// The screens in the units of WPF, which follow the scale of each one.
internal static class ScreenAreas
{
    public static Rect Main => new(0, 0, PrimaryScreen.Width, PrimaryScreen.Height);

    public static Rect Find(Point point)
    {
        var main = Main;
        if (main.Contains(point)) return main;
        foreach (var screen in WindowPlatform.Screens.GetOthers())
        {
            var bounds = ToUnits(screen);
            if (bounds.Contains(point)) return bounds;
        }
        return main;
    }

    public static Rect Find(Rect area) => Find(new Point(area.X + (area.Width / 2), area.Y + (area.Height / 2)));

    public static Rect Find(FrameworkElement element)
    {
        // In pixels, because the units of screens with different scales overlap.
        var center = element.PointToScreen(new Point(element.ActualWidth / 2, element.ActualHeight / 2));
        return WindowPlatform.Screens.GetOthers().FirstOrDefault(screen => screen.Contains(center.X, center.Y)) is { } other ? ToUnits(other) : Main;
    }

    public static Rect ToUnits(ScreenArea screen)
    {
        var units = screen.BoundsInUnits;
        return new Rect(units.Left, units.Top, units.Width, units.Height);
    }
}
