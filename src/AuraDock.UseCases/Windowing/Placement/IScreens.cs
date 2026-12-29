namespace AuraDock.UseCases.Windowing.Placement;

public interface IScreens
{
    // Every screen but the main one.
    IReadOnlyList<ScreenArea> GetOthers();
}
