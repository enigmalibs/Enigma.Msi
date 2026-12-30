using System;
using System.Threading.Tasks;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Controls.InfoBar;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Msi.Desktop.Services;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Services;

/// <summary>Covers the window's dialogs seam over substituted control-library services.</summary>
public sealed class MainWindowDialogsTests
{
    private readonly IContentDialogService _contentDialogService = Substitute.For<IContentDialogService>();
    private readonly IInfoBarService _infoBarService = Substitute.For<IInfoBarService>();
    private readonly MainWindowDialogs _dialogs;

    public MainWindowDialogsTests()
        => _dialogs = new MainWindowDialogs(
            _contentDialogService,
            _infoBarService,
            Substitute.For<IAboutDialogService>(),
            Substitute.For<IQuickStartDialogService>());

    [Theory]
    [InlineData(DialogResult.Primary, true)]
    [InlineData(DialogResult.Close, false)]
    [InlineData(DialogResult.None, false)]
    public async Task ConfirmReplacingThePackage_CountsOnlyYes(DialogResult result, bool expected)
    {
        _contentDialogService.ShowAsync(Arg.Any<Action<ContentDialog>>()).Returns(result);

        Assert.Equal(expected, await _dialogs.ConfirmReplacingThePackageAsync());
    }

    // The bar's task ends when the user closes it, so this one leaves it open, as a user reading it does.
    [Fact]
    public void Notify_ReturnsWhileTheBarIsStillOpen()
    {
        _infoBarService.ShowAsync(Arg.Any<Action<InfoBar>>()).Returns(new TaskCompletionSource().Task);

        _dialogs.Notify("Valid", "The package passed every check.", InfoBarSeverity.Success);

        _ = _infoBarService.Received(1).ShowAsync(Arg.Any<Action<InfoBar>>());
    }
}
