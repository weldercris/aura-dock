using AuraDock.Domain.Windowing;

namespace AuraDock.UseCases.Windowing.Placement;

public interface IScreenReservations
{
    // Without a screen, the strip is on the main one.
    IScreenReservation Create(nint window, ScreenRect? screen = null);
}
