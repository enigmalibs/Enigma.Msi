using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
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

    [Fact]
    public void ALongLog_RealisesOnlyAScreenful_AndEndsAtTheLastLine()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out MainWindowViewModel viewModel);

            try
            {
                ScrollViewer scroller = LogScroller(window);

                for (var i = 1; i <= 5000; i++)
                {
                    // Lines of two heights, as an error that spans several is.
                    viewModel.BuildLog.Add(i % 7 == 0 ? $"line {i}\nand more" : $"line {i}");
                }

                Dispatcher.UIThread.RunJobs();

                string[] visible =
                [
                    .. window.FindControl<ItemsControl>("LogLines")!
                        .GetRealizedContainers()
                        .OfType<ContentPresenter>()
                        .Select(line => (string)line.Content!)
                ];
                Assert.InRange(visible.Length, 1, 200);
                Assert.Contains("line 5000", visible);
                Assert.Equal(scroller.Extent.Height - scroller.Viewport.Height, scroller.Offset.Y, 1d);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void ABurstOfLines_ScrollsOnce()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out MainWindowViewModel viewModel);

            try
            {
                ScrollViewer scroller = LogScroller(window);
                var scrolls = 0;
                scroller.PropertyChanged += (_, e) => scrolls += e.Property == ScrollViewer.OffsetProperty ? 1 : 0;

                for (var i = 1; i <= 300; i++)
                {
                    viewModel.BuildLog.Add($"line {i}");
                    window.UpdateLayout();
                }

                Assert.Equal(0, scrolls);

                Dispatcher.UIThread.RunJobs();

                Assert.InRange(scrolls, 1, 3);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void ALineWiderThanThePane_ScrollsSideways()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out MainWindowViewModel viewModel);

            try
            {
                viewModel.BuildLog.Add(new string('x', 1000));
                Dispatcher.UIThread.RunJobs();

                ScrollViewer scroller = LogScroller(window);
                Assert.True(scroller.Extent.Width > scroller.Viewport.Width);
                Assert.Equal(0d, scroller.Offset.X);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TheSharedStyles_ReachTheWindow()
    {
        headless.Run(() =>
        {
            MainWindow window = Show(out MainWindowViewModel viewModel);

            try
            {
                TextBlock empty = window
                    .GetVisualDescendants()
                    .OfType<TextBlock>()
                    .Single(text => text.Text == "Nothing to report yet — press Validate.");
                Assert.Equal(1d, empty.Opacity);
                Assert.True(window.TryFindResource("EnigmaForegroundSecondaryBrush", window.ActualThemeVariant, out object? secondary));
                Assert.Same(secondary, empty.Foreground);

                Button clear = window
                    .GetVisualDescendants()
                    .OfType<Button>()
                    .Single(button => button.Command == viewModel.ClearLogCommand);
                Assert.Equal(new Thickness(6, 2), clear.Padding);

                Assert.Equal(
                    ["Consolas", "Menlo", "monospace"],
                    window.FindControl<ItemsControl>("LogLines")!.FontFamily.FamilyNames);
            }
            finally
            {
                window.Close();
            }
        });
    }

    private static ScrollViewer LogScroller(MainWindow window) => window.FindControl<ScrollViewer>("LogScroller")!;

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
