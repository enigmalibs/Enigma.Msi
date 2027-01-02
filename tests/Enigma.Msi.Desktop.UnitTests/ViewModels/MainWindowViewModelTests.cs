using System;
using System.Threading.Tasks;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.ViewModels;

/// <summary>Covers the window's ViewModel: the page it holds and its About command.</summary>
public sealed class MainWindowViewModelTests
{
    private readonly IMainWindowDialogs _dialogs = Substitute.For<IMainWindowDialogs>();

    [Fact]
    public async Task ShowAbout_OpensTheAboutDialog()
    {
        var viewModel = new MainWindowViewModel(TestViewModels.CreatePackagePage(_dialogs), _dialogs);

        await viewModel.ShowAboutCommand.ExecuteAsync(null);

        _ = _dialogs.Received(1).ShowAboutAsync();
    }

    [Fact]
    public void ThePage_IsTheOneGiven()
    {
        PackagePageViewModel page = TestViewModels.CreatePackagePage(_dialogs);

        Assert.Same(page, new MainWindowViewModel(page, _dialogs).PackagePage);
    }

    [Fact]
    public void AMissingCollaborator_IsRefused()
    {
        _ = Assert.Throws<ArgumentNullException>(() => new MainWindowViewModel(null!, _dialogs));
        _ = Assert.Throws<ArgumentNullException>(
            () => new MainWindowViewModel(TestViewModels.CreatePackagePage(_dialogs), null!));
    }
}
