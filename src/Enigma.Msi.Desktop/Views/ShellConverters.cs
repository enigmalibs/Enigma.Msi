using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Msi.Desktop.Settings;

namespace Enigma.Msi.Desktop.Views;

/// <summary>The shell's settings, as the window's controls take them.</summary>
public static class ShellConverters
{
    /// <summary>A side, as the edge the navigation bar is docked to.</summary>
    public static FuncValueConverter<NavigationSide, Dock> ToDock { get; } = new(side => side switch
    {
        NavigationSide.Right => Dock.Right,
        NavigationSide.Top => Dock.Top,
        NavigationSide.Bottom => Dock.Bottom,
        _ => Dock.Left
    });

    /// <summary>A display, as the navigation bar's own mode.</summary>
    public static FuncValueConverter<NavigationDisplay, NavigationDisplayMode> ToDisplayMode { get; } = new(
        display => display switch
        {
            NavigationDisplay.SmallIconAndName => NavigationDisplayMode.SmallIconWithTitleBeside,
            NavigationDisplay.LargeIcon => NavigationDisplayMode.LargeIconWithTooltip,
            NavigationDisplay.LargeIconAndName => NavigationDisplayMode.LargeIconWithTitleBelow,
            _ => NavigationDisplayMode.SmallIconWithTooltip
        });

    /// <summary>A radius, for all four corners.</summary>
    public static FuncValueConverter<int?, CornerRadius> ToCornerRadius { get; } = new(
        radius => new CornerRadius(radius ?? 0));
}
