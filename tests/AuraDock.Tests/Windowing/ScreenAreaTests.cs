using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Tests.Windowing;

public sealed class ScreenAreaTests
{
    private static readonly ScreenRect Left = new(-1366, 0, 1366, 768);
    private static readonly ScreenArea Screen = new(Left, 1);

    [Fact]
    public void KeepsOnlyTheWindowsThatAreOnIt()
    {
        var here = Create(new ScreenRect(-1000, 100, 500, 400));
        var onMain = Create(new ScreenRect(100, 100, 500, 400));

        Assert.Equal([here], Screen.Select([onMain, here, here with { IsMinimized = true }]));
    }

    [Fact]
    public void ItsUnitsFollowItsOwnScale()
    {
        var scaled = new ScreenArea(new ScreenRect(1920, 0, 1920, 1080), 1.5);

        Assert.Equal(new ScreenRect(1280, 0, 1280, 720), scaled.BoundsInUnits);
    }

    [Fact]
    public void AWindowInFullScreenCoversIt() => Assert.True(Screen.IsCovered([Create(Left)], true));

    [Fact]
    public void AWindowInFrontOfTheOneInFullScreenUncoversIt() =>
        Assert.False(Screen.IsCovered([Create(new ScreenRect(-1000, 100, 500, 400)), Create(Left)], true));

    [Fact]
    public void ASmallWindowKeptOnTopDoesNotUncoverIt() =>
        Assert.True(Screen.IsCovered([Create(new ScreenRect(-400, 500, 300, 200)) with { IsPinned = true }, Create(Left)], true));

    [Fact]
    public void AMaximizedWindowOnlyCoversWhenItTakesTheRoomOfTheDock()
    {
        var maximized = Create(new ScreenRect(-1374, -8, 1382, 784)) with { IsMaximized = true };

        Assert.False(Screen.IsCovered([maximized], false));
        Assert.True(Screen.IsCovered([maximized], true));
    }

    private static AppWindow Create(ScreenRect bounds) => new(1, "editor", @"C:\Apps\editor.exe", false, false, false, bounds);
}
