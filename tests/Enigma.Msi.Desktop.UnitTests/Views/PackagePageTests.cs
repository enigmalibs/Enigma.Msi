using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Desktop.Views;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Views;

/// <summary>The package's page, through the real markup and its real ViewModel.</summary>
[Collection(HeadlessCollection.Name)]
public sealed class PackagePageTests(HeadlessAvaloniaFixture headless)
{
    [Fact]
    public void TheBuildButton_FollowsThePackage()
    {
        headless.Run(() =>
        {
            PackagePage page = Show(out PackagePageViewModel viewModel, out Window window);

            try
            {
                Button build = page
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
    public void ALongLog_RealisesOnlyAScreenful_AndEndsAtTheLastLine()
    {
        headless.Run(() =>
        {
            PackagePage page = Show(out PackagePageViewModel viewModel, out Window window);

            try
            {
                ScrollViewer scroller = LogScroller(page);

                for (var i = 1; i <= 5000; i++)
                {
                    // Lines of two heights, as an error that spans several is.
                    viewModel.BuildLog.Add(i % 7 == 0 ? $"line {i}\nand more" : $"line {i}");
                }

                Dispatcher.UIThread.RunJobs();

                string[] visible =
                [
                    .. page.FindControl<ItemsControl>("LogLines")!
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
            PackagePage page = Show(out PackagePageViewModel viewModel, out Window window);

            try
            {
                ScrollViewer scroller = LogScroller(page);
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
            PackagePage page = Show(out PackagePageViewModel viewModel, out Window window);

            try
            {
                viewModel.BuildLog.Add(new string('x', 1000));
                Dispatcher.UIThread.RunJobs();

                ScrollViewer scroller = LogScroller(page);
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
    public void TheSharedStyles_ReachThePage()
    {
        headless.Run(() =>
        {
            PackagePage page = Show(out PackagePageViewModel viewModel, out Window window);

            try
            {
                TextBlock empty = page
                    .GetVisualDescendants()
                    .OfType<TextBlock>()
                    .Single(text => text.Text == "Nothing to report yet — press Validate.");
                Assert.Equal(1d, empty.Opacity);
                Assert.True(page.TryFindResource("EnigmaForegroundSecondaryBrush", page.ActualThemeVariant, out object? secondary));
                Assert.Same(secondary, empty.Foreground);

                Button clear = page
                    .GetVisualDescendants()
                    .OfType<Button>()
                    .Single(button => button.Command == viewModel.ClearLogCommand);
                Assert.Equal(new Thickness(6, 2), clear.Padding);

                Assert.Equal(
                    ["Consolas", "Menlo", "monospace"],
                    page.FindControl<ItemsControl>("LogLines")!.FontFamily.FamilyNames);
            }
            finally
            {
                window.Close();
            }
        });
    }

    private static ScrollViewer LogScroller(PackagePage page) => page.FindControl<ScrollViewer>("LogScroller")!;

    private static PackagePage Show(out PackagePageViewModel viewModel, out Window window)
    {
        viewModel = TestViewModels.CreatePackagePage(Substitute.For<IMainWindowDialogs>());

        var page = new PackagePage { DataContext = viewModel };
        window = new Window { Width = 1200, Height = 800, Content = page };
        window.Show();

        return page;
    }
}
