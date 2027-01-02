using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Msi.Desktop.Services;

namespace Enigma.Msi.Desktop.ViewModels;

/// <summary>The window around the pages: its title bar and its status bar.</summary>
public sealed class MainWindowViewModel : ObservableObject
{
    private readonly IPageNavigator _navigator;

    /// <summary>Creates the window's ViewModel.</summary>
    /// <param name="packagePage">The package's page, whose title and status line are the window's.</param>
    /// <param name="settings">The settings page, whose theme and About commands the title bar has too.</param>
    /// <param name="navigator">Shows the settings page.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public MainWindowViewModel(
        PackagePageViewModel packagePage,
        SettingsPageViewModel settings,
        IPageNavigator navigator)
    {
        PackagePage = packagePage ?? throw new ArgumentNullException(nameof(packagePage));
        Settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _navigator = navigator ?? throw new ArgumentNullException(nameof(navigator));

        ShowSettingsCommand = new RelayCommand(OnShowSettings);
    }

    /// <summary>The package's page.</summary>
    public PackagePageViewModel PackagePage { get; }

    /// <summary>The settings page.</summary>
    public SettingsPageViewModel Settings { get; }

    /// <summary>Shows the settings page, as its entry in the navigation bar does.</summary>
    public RelayCommand ShowSettingsCommand { get; }

    private void OnShowSettings() => _navigator.ShowSettings();
}
