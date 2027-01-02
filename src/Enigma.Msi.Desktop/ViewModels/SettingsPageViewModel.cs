using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.Settings;

namespace Enigma.Msi.Desktop.ViewModels;

/// <summary>The settings page. A choice made here takes effect and is stored at once.</summary>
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

        ShowAboutCommand = new AsyncRelayCommand(OnShowAboutAsync);

        _settings.PropertyChanged += (_, _) => OnPropertyChanged(nameof(SelectedTheme));
    }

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

            _theme.Apply(value.Value);
            _settings.Change(settings => settings with { Theme = value.Value });
        }
    }

    /// <summary>The app's name and version.</summary>
    public string About { get; } = $"{AppInfo.Name} {AppInfo.Version}";

    /// <summary>Shows the About dialog.</summary>
    public AsyncRelayCommand ShowAboutCommand { get; }

    private Task OnShowAboutAsync() => _dialogs.ShowAboutAsync();
}
