using AuraDock.Domain.Theming.Docking;
using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Tests.Windowing;

public sealed class ClearDockSideTests
{
    private static readonly ScreenRect Main = new(0, 0, 1920, 1080);
    private static readonly ScreenRect Other = new(-1366, 200, 1366, 768);

    [Fact]
    public void AWindowUnderTheDockOfTheMainScreenShrinks() =>
        Assert.Equal(new ScreenRect(100, 100, 800, 900), Clear(new ScreenRect(100, 100, 800, 960), DockPosition.Bottom, Main));

    [Fact]
    public void AWindowUnderTheDockOfAnotherScreenStaysOnThatScreen()
    {
        Assert.Equal(new ScreenRect(-1000, 300, 500, 588), Clear(new ScreenRect(-1000, 300, 500, 650), DockPosition.Bottom, Other));
        Assert.Equal(new ScreenRect(-1286, 300, 480, 400), Clear(new ScreenRect(-1346, 300, 540, 400), DockPosition.Left, Other));
        Assert.Equal(new ScreenRect(-600, 300, 520, 400), Clear(new ScreenRect(-600, 300, 590, 400), DockPosition.Right, Other));
    }

    [Fact]
    public void AWindowAwayFromTheDockIsNotMoved() => Assert.Null(Clear(new ScreenRect(-1000, 300, 500, 300), DockPosition.Bottom, Other));

    private static ScreenRect? Clear(ScreenRect window, DockPosition position, ScreenRect screen)
    {
        var placement = new FakePlacement();
        new ClearDockSide(placement).Execute([new AppWindow(1, "editor", @"C:\Apps\editor.exe", false, false, false, window)], position, 80, screen);
        return placement.Placed;
    }

    private sealed class FakePlacement : IWindowPlacement
    {
        public ScreenRect? Placed { get; private set; }

        public bool CanResize(nint window) => true;

        public bool IsMaximized(nint window) => false;

        public bool IsArranged(nint window) => false;

        public ScreenRect GetBounds(nint window) => default;

        public ScreenRect GetFreeArea(int x, int y) => default;

        public void Maximize(nint window) => throw new NotSupportedException();

        public void Place(nint window, ScreenRect bounds) => Placed = bounds;
    }
}
