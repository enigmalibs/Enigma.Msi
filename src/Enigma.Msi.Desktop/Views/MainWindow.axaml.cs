using System;
using Avalonia.Controls;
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
            // The shadow is part of the window's size there. Without this, what is inside would be smaller
            // than on Windows by that much.
            Width += 2 * ShadowRoom;
            Height += 2 * ShadowRoom;
            MinWidth += 2 * ShadowRoom;
            MinHeight += 2 * ShadowRoom;
        }
    }

    /// <summary>Adds the navigation bar: the service's entries, with its page as the window's content.</summary>
    /// <param name="navigation">The service to follow until the window closes.</param>
    public void FollowNavigation(INavigationService navigation) => this.AddNavigationBar(options =>
    {
        options.Service = navigation;
        options.Placement = Dock.Left;
        options.View.DisplayMode = NavigationDisplayMode.SmallIconWithTooltip;
    });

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
