using System;
using System.Text.Json.Serialization;

namespace Enigma.Msi.Desktop.Settings;

/// <summary>What the window has around the page. A new instance is a first run.</summary>
/// <remarks>
/// The sides and the displays are the app's own names, not the control library's: what is in a user's file must
/// not change with a package.
/// </remarks>
public sealed record ShellSettings
{
    /// <summary>The roundest corners on offer.</summary>
    public const int MaxCornerRadius = 16;

    /// <summary>Whether the title bar shows the app's icon.</summary>
    public bool ShowIcon { get; init; } = true;

    /// <summary>Whether the title bar shows the title.</summary>
    public bool ShowTitle { get; init; } = true;

    /// <summary>Whether the title bar has the theme's button.</summary>
    public bool ShowThemeButton { get; init; } = true;

    /// <summary>Whether the title bar has the button for About.</summary>
    public bool ShowAboutButton { get; init; } = true;

    /// <summary>Whether the title bar has the button for the settings.</summary>
    public bool ShowSettingsButton { get; init; } = true;

    /// <summary>The side of the page that the navigation bar is on.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<NavigationSide>))]
    public NavigationSide NavigationSide { get; init; } = NavigationSide.Left;

    /// <summary>How the navigation bar shows its entries.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<NavigationDisplay>))]
    public NavigationDisplay NavigationDisplay { get; init; } = NavigationDisplay.SmallIcon;

    /// <summary>Whether the window has its status bar.</summary>
    public bool ShowStatusBar { get; init; } = true;

    /// <summary>
    /// The radius of the window's corners, from 0 (square) to <see cref="MaxCornerRadius"/>; a number outside
    /// becomes the nearest one. Used on Linux, where the app draws the window's frame.
    /// </summary>
    public int CornerRadius { get; init => field = Math.Clamp(value, 0, MaxCornerRadius); } = 6;
}
