using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Shell;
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
    public void TheTitleBar_ShowsTheIconAndTheOpenProfile()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out MainWindowViewModel viewModel);

            try
            {
                viewModel.PackagePage.CurrentFilePath = "Widget.msipkg.json";

                Assert.Equal("Enigma.Msi — Widget.msipkg.json", window.Title);

                TextBlock title = Part<TextBlock>(window, "PART_Title");
                Assert.Equal(window.Title, title.Text);
                Assert.True(title.IsEffectivelyVisible);

                Image icon = Assert.IsType<Image>(window.TitleBarIcon);
                Assert.NotNull(icon.Source);
                Assert.True(icon.IsEffectivelyVisible);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TheStatusBar_ShowsWhatHappenedLast()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out MainWindowViewModel viewModel);

            try
            {
                viewModel.PackagePage.StatusMessage = "Opened Widget.msipkg.json.";

                ShellStatusBar statusBar = Assert.IsType<ShellStatusBar>(window.StatusBar);
                TextBlock message = Assert.Single(statusBar.GetVisualDescendants().OfType<TextBlock>());
                Assert.Equal("Opened Widget.msipkg.json.", message.Text);
                Assert.True(message.IsEffectivelyVisible);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TheShell_HasNoMenuBarAndNoRightPanel()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out _);

            try
            {
                Assert.Null(window.MenuBar);
                Assert.Null(window.RightPanel);
                Assert.False(Part<Button>(window, "PART_RightPanelToggleButton").IsVisible);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TheHosts_CoverThePageAndLeaveTheTitleBarFree()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out _);

            try
            {
                window.OverlayHost.IsOpen = true;
                Dispatcher.UIThread.RunJobs();

                PackagePage page = window.GetVisualDescendants().OfType<PackagePage>().Single();
                Border titleBar = Part<Border>(window, "PART_TitleBar");
                Assert.Equal(
                    titleBar.TranslatePoint(new Point(0, titleBar.Bounds.Height), window),
                    window.OverlayHost.TranslatePoint(default, window));
                Assert.True(window.OverlayHost.Bounds.Height > page.Bounds.Height);
                Assert.Equal(page.Bounds.Width, window.OverlayHost.Bounds.Width);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TheCorners_AreSlightlyRounded()
    {
        headless.Run(() => Assert.Equal(new CornerRadius(6), new MainWindow().CornerRadius));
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

    // A part of the window's own template: other controls name theirs alike.
    private static T Part<T>(MainWindow window, string name)
        where T : Control
        => window
            .GetVisualDescendants()
            .OfType<T>()
            .Single(control => control.Name == name && control.TemplatedParent == window);

    private MainWindow Show(out MainWindowViewModel viewModel)
    {
        viewModel = new MainWindowViewModel(TestViewModels.CreatePackagePage(_dialogs), _dialogs);

        var window = new MainWindow { DataContext = viewModel };
        window.Show();

        return window;
    }
}
