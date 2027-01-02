using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Validation;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Enigma.Msi.Desktop.UnitTests;

/// <summary>The real ViewModels for a test of the markup, over services that touch nothing outside it.</summary>
public static class TestViewModels
{
    /// <summary>Creates the package's page on an empty form.</summary>
    /// <param name="dialogs">What the page says and asks through.</param>
    /// <returns>The page's ViewModel.</returns>
    public static PackagePageViewModel CreatePackagePage(IMainWindowDialogs dialogs)
    {
        IPathPickerService pathPicker = Substitute.For<IPathPickerService>();

        return new PackagePageViewModel(
            new PackageEditorViewModel(pathPicker),
            new MsiPackageValidator(),
            new ProfileStore(),
            new BuildCoordinator(
                new FakeBuildService(),
                Substitute.For<IBuildProgressService>(),
                new InlineUiDispatcher(),
                NullLogger<BuildCoordinator>.Instance),
            pathPicker,
            dialogs,
            NullLogger<PackagePageViewModel>.Instance);
    }
}
