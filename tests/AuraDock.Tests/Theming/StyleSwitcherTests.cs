using AuraDock.Domain.Theming;
using AuraDock.Domain.Theming.Input;
using AuraDock.Domain.Theming.Presets;
using AuraDock.UseCases.Theming;

namespace AuraDock.Tests.Theming;

public sealed class StyleSwitcherTests
{
    private readonly StyleSwitcher switcher = new(new StyleRepositoryStub());
    private readonly ShellTheme mac = CreateMac();

    [Fact]
    public void KeepsWhatBelongsToThePerson()
    {
        var gnome = switcher.Switch(mac, ShellStyle.Gnome);

        Assert.Equal([@"C:\work"], gnome.Files.Favorites);
        Assert.False(gnome.Files.ShowTransfers);
        Assert.True(gnome.Dock.ShowOnAllScreens);
    }

    [Fact]
    public void OnlyTheMainScreenHasTheDockUntilThePersonChooses() => Assert.False(new ShellTheme().Dock.ShowOnAllScreens);

    [Fact]
    public void AVariationKeepsTheMonitorsOfThePerson() =>
        Assert.All(ThemePresets.Get(ShellStyle.Mac), preset => Assert.True(ThemePresets.Apply(preset, mac).Dock.ShowOnAllScreens));

    [Fact]
    public void EachStyleRemembersItsOwnLook()
    {
        var gnome = switcher.Switch(mac, ShellStyle.Gnome);
        Assert.Equal(48d, gnome.Dock.IconSize);

        var back = switcher.Switch(gnome with { Dock = gnome.Dock with { IconSize = 55 } }, ShellStyle.Mac);
        Assert.Equal(61d, back.Dock.IconSize);

        Assert.Equal(55d, switcher.Switch(back, ShellStyle.Gnome).Dock.IconSize);
    }

    [Fact]
    public void TheKeysFollowTheStyleAndTheMouseBelongsToIt()
    {
        var kde = switcher.Switch(mac, ShellStyle.Kde);

        Assert.Equal(ShortcutKeys.Automatic, kde.Shortcuts.Keys);
        Assert.True(kde.Mouse.ClickMinimizes);
    }

    private static ShellTheme CreateMac()
    {
        var theme = new ShellTheme();
        return theme with { Dock = theme.Dock with { IconSize = 61, ShowOnAllScreens = true }, Files = theme.Files with { Favorites = [@"C:\work"], ShowTransfers = false } };
    }
}
