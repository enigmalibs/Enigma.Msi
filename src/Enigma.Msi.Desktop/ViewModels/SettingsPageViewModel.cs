using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.Settings;

namespace Enigma.Msi.Desktop.ViewModels;

/// <summary>
/// The settings page. A choice made here takes effect and is stored at once. The title bar's buttons for the
/// theme and for About are this ViewModel's too, so the page and the title bar always agree.
/// </summary>
public sealed class SettingsPageViewModel : ObservableObject
{
    private readonly CurrentSettings _settings;
    private readonly IThemeService _theme;
    private readonly IMainWindowDialogs _dialogs;

    /// <summary>Creates the page's ViewModel.</summary>
    /// <param name="settings">The settings in use.</param>
    /// <param name="theme">Paints the app in the chosen theme.</param>
    /// <param name="dialogs">Shows the About dialog.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public SettingsPageViewModel(CurrentSettings settings, IThemeService theme, IMainWindowDialogs dialogs)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _theme = theme ?? throw new ArgumentNullException(nameof(theme));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));

        Shell = new ShellSettingsViewModel(_settings);
        SwitchThemeCommand = new RelayCommand(OnSwitchTheme);
        ShowAboutCommand = new AsyncRelayCommand(OnShowAboutAsync);

        _settings.PropertyChanged += (_, _) => OnPropertyChanged(nameof(SelectedTheme));
        _theme.Changed += (_, _) =>
        {
            OnPropertyChanged(nameof(IsDarkTheme));
            OnPropertyChanged(nameof(SwitchThemeText));
        };
    }

    /// <summary>What the window has around the page.</summary>
    public ShellSettingsViewModel Shell { get; }

    /// <summary>The themes on offer.</summary>
    public IReadOnlyList<SettingOption<AppTheme>> Themes { get; } =
    [
        new(AppTheme.System, "System"),
        new(AppTheme.Light, "Light"),
        new(AppTheme.Dark, "Dark")
    ];

    /// <summary>The theme chosen.</summary>
    public SettingOption<AppTheme>? SelectedTheme
    {
        get => Themes.First(option => option.Value == _settings.Value.Theme);
        set
        {
            // A selector without a selection, as one leaving the screen can be, has chosen nothing.
            if (value is null)
            {
                return;
            }

            ChooseTheme(value.Value);
        }
    }

    /// <summary>Whether the dark theme is on screen, chosen or the system's.</summary>
    public bool IsDarkTheme => _theme.IsDark;

    /// <summary>What <see cref="SwitchThemeCommand"/> does now.</summary>
    public string SwitchThemeText => IsDarkTheme ? "Switch to the light theme" : "Switch to the dark theme";

    /// <summary>
    /// Chooses the light theme while the dark one is on screen, and the other way round. This ends following
    /// the system, which the page offers again.
    /// </summary>
    public RelayCommand SwitchThemeCommand { get; }

    /// <summary>The app's name and version.</summary>
    public string About { get; } = $"{AppInfo.Name} {AppInfo.Version}";

    /// <summary>Shows the About dialog.</summary>
    public AsyncRelayCommand ShowAboutCommand { get; }

    private void OnSwitchTheme() => ChooseTheme(IsDarkTheme ? AppTheme.Light : AppTheme.Dark);

    private void ChooseTheme(AppTheme theme)
    {
        _theme.Apply(theme);
        _settings.Change(settings => settings with { Theme = theme });
    }

    private Task OnShowAboutAsync() => _dialogs.ShowAboutAsync();
}
