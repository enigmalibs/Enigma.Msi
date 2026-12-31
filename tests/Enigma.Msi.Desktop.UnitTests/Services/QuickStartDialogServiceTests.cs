using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Controls.Editors;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;
using NSubstitute;
using Xunit;
using static Enigma.Msi.Desktop.UnitTests.Services.DialogHost;

namespace Enigma.Msi.Desktop.UnitTests.Services;

/// <summary>
/// Covers the quick-start dialog over the control library's real service and host: that Apply is gated on
/// the answers, that the gate goes with the dialog — the host is shared, so a binding left on it would
/// disable the next dialog's button — and where the keyboard focus lands.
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

    // Apply is disabled on an empty form, so the dialog's own choice would be Cancel.
    [Fact]
    public void TheFocus_GoesStraightToTheFirstField()
    {
        headless.Run(() =>
        {
            var focused = new List<object?>();
            (Window window, _, _) = Show(
                window => window.AddHandler(
                    InputElement.GotFocusEvent,
                    (_, e) => focused.Add(e.Source),
                    RoutingStrategies.Bubble,
                    handledEventsToo: true));

            try
            {
                Assert.Equal(
                    "Application name",
                    Assert.IsType<TextEditor>(Assert.Single(focused)).Title);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TheNextDialog_FocusesItsMainButtonAgain()
    {
        headless.Run(() =>
        {
            var dialogs = new ContentDialogService();
            (Window window, ContentDialog host, _) = Show(dialogs: dialogs);

            try
            {
                Click(host, "Cancel");
                _ = dialogs.ShowMessageAsync("Could not open the profile", "It is not there.");
                Dispatcher.UIThread.RunJobs();

                Assert.Equal("OK", Assert.IsType<Button>(window.FocusManager?.GetFocusedElement()).Content);
            }
            finally
            {
                window.Close();
            }
        });
    }

    private (Window Window, ContentDialog Host, Task<QuickStartSettings?> Shown) Show(
        Action<Window>? beforeShowing = null,
        ContentDialogService? dialogs = null)
    {
        var host = new ContentDialog();
        var window = new Window { Width = 900, Height = 900, Content = host };
        window.Show();
        beforeShowing?.Invoke(window);

        dialogs ??= new ContentDialogService();
        dialogs.RegisterHost(host);

        Task<QuickStartSettings?> shown = new QuickStartDialogService(dialogs, () => _viewModel).ShowAsync();
        Dispatcher.UIThread.RunJobs();

        return (window, host, shown);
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
