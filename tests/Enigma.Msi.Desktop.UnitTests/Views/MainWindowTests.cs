using System.Linq;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Desktop.Views;
using Enigma.Msi.Validation;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Views;

/// <summary>The window, through the real markup and its real ViewModel.</summary>
[Collection(HeadlessCollection.Name)]
public sealed class MainWindowTests(HeadlessAvaloniaFixture headless)
{
    private readonly IMainWindowDialogs _dialogs = Substitute.For<IMainWindowDialogs>();

    [Fact]
    public void Opening_OffersTheQuickStartOnce()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out _);

            try
            {
                _ = _dialogs.Received(1).ShowQuickStartAsync();
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TheBuildButton_FollowsThePackage()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out MainWindowViewModel viewModel);

            try
            {
                Button build = window
                    .GetVisualDescendants()
                    .OfType<Button>()
                    .Single(button => button.Command == viewModel.BuildCommand);
                Assert.False(build.IsEffectivelyEnabled);

                viewModel.Package.LoadFrom(TestPackages.CreateMinimalValid());
                Dispatcher.UIThread.RunJobs();

                Assert.True(build.IsEffectivelyEnabled);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TheTitleAndTheStatus_ComeFromTheViewModel()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out MainWindowViewModel viewModel);

            try
            {
                viewModel.CurrentFilePath = "Widget.msipkg.json";
                viewModel.StatusMessage = "Opened Widget.msipkg.json.";

                Assert.Equal("Enigma.Msi — Widget.msipkg.json", window.Title);
                Assert.Contains(
                    window.GetVisualDescendants().OfType<TextBlock>(),
                    text => text.Text == "Opened Widget.msipkg.json.");
            }
            finally
            {
                window.Close();
            }
        });
    }

    private MainWindow Show(out MainWindowViewModel viewModel)
    {
        IPathPickerService pathPicker = Substitute.For<IPathPickerService>();
        viewModel = new MainWindowViewModel(
            new PackageEditorViewModel(pathPicker),
            new MsiPackageValidator(),
            new ProfileStore(),
            new BuildCoordinator(
                new FakeBuildService(),
                Substitute.For<IBuildProgressService>(),
                new InlineUiDispatcher(),
                NullLogger<BuildCoordinator>.Instance),
            pathPicker,
            _dialogs,
            NullLogger<MainWindowViewModel>.Instance);

        var window = new MainWindow { DataContext = viewModel };
        window.Show();

        return window;
    }
}
