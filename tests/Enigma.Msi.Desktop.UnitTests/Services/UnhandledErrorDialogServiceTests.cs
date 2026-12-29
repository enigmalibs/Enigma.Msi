using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Enigma.Avalonia.Desktop.Controls;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.Views;
using Xunit;
using static Enigma.Msi.Desktop.UnitTests.Services.DialogHost;

namespace Enigma.Msi.Desktop.UnitTests.Services;

/// <summary>
/// Covers the safety net's dialog over the real window: it waits for its turn, takes its icon colour from the
/// theme, and leaves nothing of it on the shared host.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class UnhandledErrorDialogServiceTests(HeadlessAvaloniaFixture headless)
{
    [Fact]
    public void TheIcon_TakesTheThemesWarningColour_InBothVariants()
    {
        headless.Run(() =>
        {
            (MainWindow window, ContentDialog host, UnhandledErrorDialogService service) = Create();

            try
            {
                window.RequestedThemeVariant = ThemeVariant.Dark;
                Task shown = service.ShowAsync(Batch());
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(WarningColour(window, ThemeVariant.Dark), ColourOf(host.IconBrush));

                window.RequestedThemeVariant = ThemeVariant.Light;
                Dispatcher.UIThread.RunJobs();
                Assert.Equal(WarningColour(window, ThemeVariant.Light), ColourOf(host.IconBrush));

                Click(host, "Close");
                Assert.True(shown.IsCompletedSuccessfully);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TheIconColour_IsNotLeftForTheNextDialog()
    {
        headless.Run(() =>
        {
            (MainWindow window, ContentDialog host, UnhandledErrorDialogService service) = Create();

            try
            {
                _ = service.ShowAsync(Batch());
                Dispatcher.UIThread.RunJobs();
                Click(host, "Close");

                // The next dialog's icon, on the same host.
                host.IconBrush = Brushes.Green;
                window.RequestedThemeVariant = ThemeVariant.Light;
                window.RequestedThemeVariant = ThemeVariant.Dark;
                Dispatcher.UIThread.RunJobs();

                Assert.Same(Brushes.Green, host.IconBrush);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TheDialog_WaitsUntilTheBuildOverlayIsGone()
    {
        headless.Run(() =>
        {
            (MainWindow window, ContentDialog host, UnhandledErrorDialogService service) = Create();

            try
            {
                Overlay overlay = window.FindControl<Overlay>("HostOverlay")!;
                overlay.IsOpen = true;

                _ = service.ShowAsync(Batch());
                Dispatcher.UIThread.RunJobs();
                Assert.False(host.IsOpen);

                overlay.IsOpen = false;
                Dispatcher.UIThread.RunJobs();
                Assert.True(host.IsOpen);
                Assert.IsType<UnhandledErrorCard>(host.Content);
            }
            finally
            {
                window.Close();
            }
        });
    }

    private static UnhandledErrorBatch Batch() => new(new IOException("The disk is full."));

    private static Color WarningColour(MainWindow window, ThemeVariant variant)
    {
        Assert.True(window.TryFindResource("EnigmaWarningBrush", variant, out object? brush));

        return ColourOf((IBrush?)brush);
    }

    private static Color ColourOf(IBrush? brush) => Assert.IsAssignableFrom<ISolidColorBrush>(brush).Color;

    private static (MainWindow Window, ContentDialog Host, UnhandledErrorDialogService Service) Create()
    {
        var window = new MainWindow();
        ContentDialog host = window.FindControl<ContentDialog>("HostDialog")!;
        var dialogs = new ContentDialogService();
        dialogs.RegisterHost(host);
        window.Show();

        return (window, host, new UnhandledErrorDialogService(dialogs, window));
    }
}
