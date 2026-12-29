using AuraDock.Domain.Windowing;
using AuraDock.UseCases.Windowing.Placement;

namespace AuraDock.Infrastructure.Windowing.Placement;

public sealed class ScreenReservations : IScreenReservations
{
    public IScreenReservation Create(nint window, ScreenRect? screen = null) => new ScreenReservation(window, screen);
}
