using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Controls.InfoBar;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Msi.Desktop.Services;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Services;

/// <summary>
/// Covers the window's dialogs seam over substituted control-library services, and over the real dialog where
/// the point is which button the keyboard presses.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class MainWindowDialogsTests
{
    private readonly IContentDialogService _contentDialogService = Substitute.For<IContentDialogService>();
    private readonly IInfoBarService _infoBarService = Substitute.For<IInfoBarService>();
    private readonly HeadlessAvaloniaFixture _headless;
    private readonly MainWindowDialogs _dialogs;

    public MainWindowDialogsTests(HeadlessAvaloniaFixture headless)
    {
        _headless = headless;
        _dialogs = Create(_contentDialogService);
    }

    [Theory]
    [InlineData(DialogResult.Primary, true)]
    [InlineData(DialogResult.Close, false)]
    [InlineData(DialogResult.None, false)]
    public async Task ConfirmReplacingThePackage_CountsOnlyYes(DialogResult result, bool expected)
    {
        _contentDialogService.ShowAsync(Arg.Any<Action<ContentDialog>>()).Returns(result);

        Assert.Equal(expected, await _dialogs.ConfirmReplacingThePackageAsync());
    }

    // The answer that keeps the package: Enter on a question nobody has read must not discard work.
    [Fact]
    public void ConfirmReplacingThePackage_OpensOnNo()
    {
        _headless.Run(() =>
        {
            var host = new ContentDialog();
            var window = new Window { Width = 900, Height = 900, Content = host };
            window.Show();

            try
            {
                var dialogs = new ContentDialogService();
                dialogs.RegisterHost(host);

                _ = Create(dialogs).ConfirmReplacingThePackageAsync();
                Dispatcher.UIThread.RunJobs();

                Assert.Equal("No", Assert.IsType<Button>(window.FocusManager?.GetFocusedElement()).Content);
            }
            finally
            {
                window.Close();
            }
        });
    }

    // The bar's task ends when the user closes it, so this one leaves it open, as a user reading it does.
    [Fact]
    public void Notify_ReturnsWhileTheBarIsStillOpen()
    {
        _infoBarService.ShowAsync(Arg.Any<Action<InfoBar>>()).Returns(new TaskCompletionSource().Task);

        _dialogs.Notify("Valid", "The package passed every check.", InfoBarSeverity.Success);

        _ = _infoBarService.Received(1).ShowAsync(Arg.Any<Action<InfoBar>>());
    }

    private MainWindowDialogs Create(IContentDialogService contentDialogService)
        => new(
            contentDialogService,
            _infoBarService,
            Substitute.For<IAboutDialogService>(),
            Substitute.For<IQuickStartDialogService>());
}
