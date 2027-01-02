using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Enigma.Msi.Desktop.Settings;

namespace Enigma.Msi.Desktop.ViewModels;

/// <summary>What the window has around the page. The settings page changes it, and the window follows it.</summary>
/// <remarks>Keeps nothing: each property reads and changes <see cref="CurrentSettings"/>.</remarks>
public sealed class ShellSettingsViewModel : ObservableObject
{
    private readonly CurrentSettings _settings;

    /// <summary>Creates the ViewModel.</summary>
    /// <param name="settings">The settings in use.</param>
    /// <exception cref="ArgumentNullException"><paramref name="settings"/> is <see langword="null"/>.</exception>
    public ShellSettingsViewModel(CurrentSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));

        // Without a name: any of them may have changed.
        _settings.PropertyChanged += (_, _) => OnPropertyChanged(string.Empty);
    }

    /// <summary>Whether the title bar shows the app's icon.</summary>
    public bool ShowIcon
    {
        get => Shell.ShowIcon;
        set => Change(Shell with { ShowIcon = value });
    }

    /// <summary>Whether the title bar shows the title.</summary>
    public bool ShowTitle
    {
        get => Shell.ShowTitle;
        set => Change(Shell with { ShowTitle = value });
    }

    /// <summary>Whether the title bar has the theme's button.</summary>
    public bool ShowThemeButton
    {
        get => Shell.ShowThemeButton;
        set => Change(Shell with { ShowThemeButton = value });
    }

    /// <summary>Whether the title bar has the button for About.</summary>
    public bool ShowAboutButton
    {
        get => Shell.ShowAboutButton;
        set => Change(Shell with { ShowAboutButton = value });
    }

    /// <summary>Whether the title bar has the button for the settings.</summary>
    public bool ShowSettingsButton
    {
        get => Shell.ShowSettingsButton;
        set => Change(Shell with { ShowSettingsButton = value });
    }

    /// <summary>Whether the window has its status bar.</summary>
    public bool ShowStatusBar
    {
        get => Shell.ShowStatusBar;
        set => Change(Shell with { ShowStatusBar = value });
    }

    /// <summary>The side of the page that the navigation bar is on.</summary>
    public NavigationSide NavigationSide => Shell.NavigationSide;

    /// <summary>How the navigation bar shows its entries.</summary>
    public NavigationDisplay NavigationDisplay => Shell.NavigationDisplay;

    /// <summary>The sides on offer.</summary>
    public IReadOnlyList<SettingOption<NavigationSide>> NavigationSides { get; } =
    [
        new(NavigationSide.Left, "Left"),
        new(NavigationSide.Right, "Right"),
        new(NavigationSide.Top, "Top"),
        new(NavigationSide.Bottom, "Bottom")
    ];

    /// <summary>The side chosen.</summary>
    public SettingOption<NavigationSide>? SelectedNavigationSide
    {
        get => NavigationSides.First(option => option.Value == NavigationSide);
        set => Change(Shell with { NavigationSide = value?.Value ?? NavigationSide });
    }

    /// <summary>The ways to show the entries on offer.</summary>
    public IReadOnlyList<SettingOption<NavigationDisplay>> NavigationDisplays { get; } =
    [
        new(NavigationDisplay.SmallIcon, "Small icons"),
        new(NavigationDisplay.SmallIconAndName, "Small icons and names"),
        new(NavigationDisplay.LargeIcon, "Large icons"),
        new(NavigationDisplay.LargeIconAndName, "Large icons and names")
    ];

    /// <summary>The way chosen.</summary>
    public SettingOption<NavigationDisplay>? SelectedNavigationDisplay
    {
        get => NavigationDisplays.First(option => option.Value == NavigationDisplay);
        set => Change(Shell with { NavigationDisplay = value?.Value ?? NavigationDisplay });
    }

    /// <summary>The radii on offer.</summary>
    public IReadOnlyList<int> CornerRadii { get; } = [.. Enumerable.Range(0, ShellSettings.MaxCornerRadius + 1)];

    /// <summary>The radius of the window's corners. A selector without a selection changes nothing.</summary>
    public int? CornerRadius
    {
        get => Shell.CornerRadius;
        set => Change(Shell with { CornerRadius = value ?? Shell.CornerRadius });
    }

    /// <summary>
    /// Whether <see cref="CornerRadius"/> changes anything: the app draws the window's frame on Linux, and the
    /// system draws it elsewhere.
    /// </summary>
    public bool OffersCornerRadius { get; } = OperatingSystem.IsLinux();

    private ShellSettings Shell => _settings.Value.Shell;

    private void Change(ShellSettings shell) => _settings.Change(settings => settings with { Shell = shell });
}
