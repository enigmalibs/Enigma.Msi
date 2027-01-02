using System.Linq;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Desktop.Views;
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
    public void TheTitleAndTheStatus_ComeFromThePage()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out MainWindowViewModel viewModel);

            try
            {
                viewModel.PackagePage.CurrentFilePath = "Widget.msipkg.json";
                viewModel.PackagePage.StatusMessage = "Opened Widget.msipkg.json.";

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

    [Fact]
    public void TheWindow_HoldsThePackagesPage()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out MainWindowViewModel viewModel);

            try
            {
                PackagePage page = window.GetVisualDescendants().OfType<PackagePage>().Single();
                Assert.Same(viewModel.PackagePage, page.DataContext);

                Button about = page
                    .GetVisualDescendants()
                    .OfType<Button>()
                    .Single(button => button.Command == viewModel.ShowAboutCommand);
                Assert.True(about.IsEffectivelyEnabled);
            }
            finally
            {
                window.Close();
            }
        });
    }

    private MainWindow Show(out MainWindowViewModel viewModel)
    {
        viewModel = new MainWindowViewModel(TestViewModels.CreatePackagePage(_dialogs), _dialogs);

        var window = new MainWindow { DataContext = viewModel };
        window.Show();

        return window;
    }
}
