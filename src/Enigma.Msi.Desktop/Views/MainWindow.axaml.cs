using System;
using Avalonia.Data;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;

namespace Enigma.Msi.Desktop.Views;

/// <summary>
/// The application window, in the control library's shell. The shell owns the hosts of the dialogs, the build
/// overlay and the notifications, which <see cref="App"/> hands to their services at startup.
/// </summary>
public partial class MainWindow : ShellWindow
{
    // What the shell keeps for the window's shadow, on each side, where it draws one: on Linux.
    private const double ShadowRoom = 40d;

    /// <summary>Creates the window.</summary>
    public MainWindow()
    {
        InitializeComponent();

        if (OperatingSystem.IsLinux())
        {
            // A window manager counts the shadow in the smallest size it lets the user drag to, and Width and
            // Height do not. Without this, the page could be made that much smaller than on Windows.
            MinWidth += 2 * ShadowRoom;
            MinHeight += 2 * ShadowRoom;
        }
    }

    /// <summary>
    /// Adds the navigation bar: the service's entries, with its page as the window's content. Its side and how
    /// it shows the entries follow the settings.
    /// </summary>
    /// <param name="navigation">The service to follow until the window closes.</param>
    public void FollowNavigation(INavigationService navigation)
    {
        _ = this.AddNavigationBar(options =>
        {
            options.Service = navigation;
            _ = options.View.Bind(
                NavigationView.DisplayModeProperty,
                CompiledBinding.Create(
                    (MainWindowViewModel window) => window.Settings.Shell.NavigationDisplay,
                    converter: ShellConverters.ToDisplayMode));
        });

        // After the bar is added, which sets the side once.
        _ = Bind(
            NavigationBarPlacementProperty,
            CompiledBinding.Create(
                (MainWindowViewModel window) => window.Settings.Shell.NavigationSide,
                converter: ShellConverters.ToDock));
    }

    /// <summary>
    /// Offers the quick start the first time the window appears on an empty form. The window's own
    /// lifecycle event is the only honest trigger for it: a ViewModel has no notion of being shown, and
    /// the command it delegates to carries the once-only and not-over-work guards itself.
    /// </summary>
    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        if (DataContext is MainWindowViewModel viewModel)
        {
            viewModel.PackagePage.ShowQuickStartOnStartupCommand.Execute(null);
        }
    }
}
