using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.Settings;
using Enigma.Msi.Desktop.ViewModels;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.ViewModels;

/// <summary>Covers the window's ViewModel: the pages it holds and its way to the settings.</summary>
public sealed class MainWindowViewModelTests
{
    [Fact]
    public void ShowSettings_ShowsTheSettingsPage()
    {
        IMainWindowDialogs dialogs = Substitute.For<IMainWindowDialogs>();
        IPageNavigator navigator = Substitute.For<IPageNavigator>();
        PackagePageViewModel package = TestViewModels.CreatePackagePage(dialogs);
        var settings = new SettingsPageViewModel(
            new CurrentSettings(new InMemorySettingsStore()),
            Substitute.For<IThemeService>(),
            dialogs);
        var viewModel = new MainWindowViewModel(package, settings, navigator);

        viewModel.ShowSettingsCommand.Execute(null);

        navigator.Received(1).ShowSettings();
        Assert.Same(package, viewModel.PackagePage);
        Assert.Same(settings, viewModel.Settings);
    }
}
