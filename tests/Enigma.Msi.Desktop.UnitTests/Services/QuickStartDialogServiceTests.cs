using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Services;

/// <summary>
/// Covers the quick-start dialog over the control library's real service and host: that Apply is gated on
/// the answers, and that the gate goes with the dialog — the host is shared, so a binding left on it would
/// disable the next dialog's button.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class QuickStartDialogServiceTests(HeadlessAvaloniaFixture headless)
{
    private readonly QuickStartViewModel _viewModel = new(Substitute.For<IPathPickerService>());

    [Fact]
    public void Apply_IsGatedOnTheAnswers_AndHandsThemOver()
    {
        headless.Run(() =>
        {
            (Window window, ContentDialog host, Task<QuickStartSettings?> shown) = Show();

            try
            {
                Assert.False(host.IsPrimaryButtonEnabled);

                Complete(_viewModel);
                Assert.True(host.IsPrimaryButtonEnabled);

                Click(host, "Apply");

                Assert.True(shown.IsCompletedSuccessfully);
                Assert.Equal("Widget", shown.Result?.AppName);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void Cancel_ReturnsNothing()
    {
        headless.Run(() =>
        {
            (Window window, ContentDialog host, Task<QuickStartSettings?> shown) = Show();

            try
            {
                Complete(_viewModel);
                Click(host, "Cancel");

                Assert.True(shown.IsCompletedSuccessfully);
                Assert.Null(shown.Result);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TheGate_IsGoneOnceTheDialogHasClosed()
    {
        headless.Run(() =>
        {
            (Window window, ContentDialog host, _) = Show();

            try
            {
                Complete(_viewModel);
                Click(host, "Cancel");

                // The next dialog's button, on the same host.
                host.IsPrimaryButtonEnabled = true;
                _viewModel.AppName = string.Empty;
                Dispatcher.UIThread.RunJobs();

                Assert.False(_viewModel.CanApply);
                Assert.True(host.IsPrimaryButtonEnabled);
            }
            finally
            {
                window.Close();
            }
        });
    }

    private (Window Window, ContentDialog Host, Task<QuickStartSettings?> Shown) Show()
    {
        var host = new ContentDialog();
        var window = new Window { Width = 900, Height = 900, Content = host };
        window.Show();

        var dialogs = new ContentDialogService();
        dialogs.RegisterHost(host);

        Task<QuickStartSettings?> shown = new QuickStartDialogService(dialogs, () => _viewModel).ShowAsync();
        Dispatcher.UIThread.RunJobs();

        return (window, host, shown);
    }

    private static void Click(ContentDialog host, string text)
    {
        Button button = host
            .GetVisualDescendants()
            .OfType<Button>()
            .Single(candidate => candidate.Content as string == text);
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }

    private static void Complete(QuickStartViewModel viewModel)
    {
        viewModel.AppName = "Widget";
        viewModel.Version = "2.1.0";
        viewModel.Manufacturer = "Contoso AG";
        viewModel.ReleasePath = @"C:\payload\release";
        viewModel.OutputPath = @"C:\payload";
        viewModel.IconPath = @"C:\art\app.ico";
        viewModel.ExecutablePath = @"C:\payload\release\Widget.exe";
    }
}
