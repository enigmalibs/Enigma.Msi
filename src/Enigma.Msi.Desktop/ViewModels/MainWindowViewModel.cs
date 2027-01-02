using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Msi.Desktop.Services;

namespace Enigma.Msi.Desktop.ViewModels;

/// <summary>The window around the package's page.</summary>
public sealed class MainWindowViewModel : ObservableObject
{
    private readonly IMainWindowDialogs _dialogs;

    /// <summary>Creates the window's ViewModel.</summary>
    /// <param name="packagePage">The page, whose title and status line are the window's.</param>
    /// <param name="dialogs">Shows the About dialog.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public MainWindowViewModel(PackagePageViewModel packagePage, IMainWindowDialogs dialogs)
    {
        PackagePage = packagePage ?? throw new ArgumentNullException(nameof(packagePage));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));

        ShowAboutCommand = new AsyncRelayCommand(OnShowAboutAsync);
    }

    /// <summary>The package's page.</summary>
    public PackagePageViewModel PackagePage { get; }

    /// <summary>Shows the About dialog.</summary>
    public AsyncRelayCommand ShowAboutCommand { get; }

    private Task OnShowAboutAsync() => _dialogs.ShowAboutAsync();
}
