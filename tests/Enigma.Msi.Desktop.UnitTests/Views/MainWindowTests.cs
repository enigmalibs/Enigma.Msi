using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Desktop.Views;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Views;

/// <summary>The window around the pages, as the app puts it together.</summary>
[Collection(HeadlessCollection.Name)]
public sealed class MainWindowTests(HeadlessAvaloniaFixture headless)
{
    [Fact]
    public void Opening_OffersTheQuickStartOnce()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();

            _ = shell.Get<IQuickStartDialogService>().Received(1).ShowAsync();
        });
    }

    [Fact]
    public void TheTitleBar_ShowsTheIconAndTheOpenProfile()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            MainWindow window = shell.Window;

            shell.Get<PackagePageViewModel>().CurrentFilePath = "Widget.msipkg.json";

            Assert.Equal("Enigma.Msi — Widget.msipkg.json", window.Title);

            TextBlock title = Part<TextBlock>(window, "PART_Title");
            Assert.Equal(window.Title, title.Text);
            Assert.True(title.IsEffectivelyVisible);

            Image icon = Assert.IsType<Image>(window.TitleBarIcon);
            Assert.NotNull(icon.Source);
            Assert.True(icon.IsEffectivelyVisible);
        });
    }

    [Fact]
    public void TheStatusBar_ShowsWhatHappenedLast()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            MainWindow window = shell.Window;

            shell.Get<PackagePageViewModel>().StatusMessage = "Opened Widget.msipkg.json.";

            ShellStatusBar statusBar = Assert.IsType<ShellStatusBar>(window.StatusBar);
            TextBlock message = Assert.Single(statusBar.GetVisualDescendants().OfType<TextBlock>());
            Assert.Equal("Opened Widget.msipkg.json.", message.Text);
            Assert.True(message.IsEffectivelyVisible);
        });
    }

    [Fact]
    public void TheShell_HasNoMenuBarAndNoRightPanel()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            MainWindow window = shell.Window;

            Assert.Null(window.MenuBar);
            Assert.Null(window.RightPanel);
            Assert.False(Part<Button>(window, "PART_RightPanelToggleButton").IsVisible);
        });
    }

    [Fact]
    public void TheHosts_CoverThePageAndLeaveTheTitleBarFree()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            MainWindow window = shell.Window;

            window.OverlayHost.IsOpen = true;
            TestShell.Settle();

            PackagePage page = window.GetVisualDescendants().OfType<PackagePage>().Single();
            Border titleBar = Part<Border>(window, "PART_TitleBar");
            Assert.Equal(
                titleBar.TranslatePoint(new Point(0, titleBar.Bounds.Height), window),
                window.OverlayHost.TranslatePoint(default, window));
            Assert.True(window.OverlayHost.Bounds.Height > page.Bounds.Height);
            Assert.Equal(titleBar.Bounds.Width, window.OverlayHost.Bounds.Width);
        });
    }

    [Fact]
    public void TheSmallestSize_CountsTheShadowOnLinux_AndTheSizeDoesNot()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            double shadow = OperatingSystem.IsLinux() ? 80 : 0;

            Assert.Equal(new Size(1248, 844), shell.Window.ClientSize);
            Assert.Equal(948 + shadow, shell.Window.MinWidth);
            Assert.Equal(644 + shadow, shell.Window.MinHeight);
        });
    }

    [Fact]
    public void TheCorners_AreSlightlyRounded()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();

            Assert.Equal(new CornerRadius(6), shell.Window.CornerRadius);
        });
    }

    // A part of the window's own template: other controls name theirs alike.
    private static T Part<T>(MainWindow window, string name)
        where T : Control
        => window
            .GetVisualDescendants()
            .OfType<T>()
            .Single(control => control.Name == name && control.TemplatedParent == window);
}
