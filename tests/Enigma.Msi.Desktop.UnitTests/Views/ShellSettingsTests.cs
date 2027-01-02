using System;
using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Msi.Desktop.Settings;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Desktop.Views;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Views;

/// <summary>The settings page's Shell section: each setting, changed on the page, in the app's own window.</summary>
[Collection(HeadlessCollection.Name)]
public sealed class ShellSettingsTests(HeadlessAvaloniaFixture headless)
{
    private const string Side = "Navigation bar side";
    private const string Entries = "Navigation bar entries";
    private const string Corners = "Corner radius of the window";

    [Fact]
    public void AFirstRun_IsTheWindowAsItWasPlanned()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            shell.Click(shell.Entry("Settings"));

            Assert.All(
                shell.Window.GetVisualDescendants().OfType<ToggleSwitch>(),
                toggle => Assert.True(toggle.IsChecked));
            Assert.Equal("Left", Selector(shell, Side).SelectedItem?.ToString());
            Assert.Equal("Small icons", Selector(shell, Entries).SelectedItem?.ToString());
            Assert.Empty(shell.Store.Saved);
        });
    }

    [Theory]
    [InlineData("App icon in the title bar", "PART_TitleBarIcon")]
    [InlineData("Title in the title bar", "PART_Title")]
    [InlineData("Status bar", "PART_StatusBar")]
    public void APartOfTheWindow_GoesAndComesBack(string row, string part)
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            shell.Click(shell.Entry("Settings"));
            Control control = Part(shell, part);
            Assert.True(TakesRoom(control));

            shell.Click(Switch(shell, row));
            Assert.False(TakesRoom(control));

            shell.Click(Switch(shell, row));
            Assert.True(TakesRoom(control));
            Assert.Equal(new AppSettings(), shell.Store.Saved[^1]);
            Assert.Equal(2, shell.Store.Saved.Count);
        });
    }

    [Theory]
    [InlineData("Theme button in the title bar", 0)]
    [InlineData("About button in the title bar", 1)]
    [InlineData("Settings button in the title bar", 2)]
    public void AButton_GoesAlone(string row, int index)
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            shell.Click(shell.Entry("Settings"));
            Controls buttons = ((StackPanel)shell.Window.TitleBarTrailingContent!).Children;

            shell.Click(Switch(shell, row));

            Assert.Equal(
                Enumerable.Range(0, 3).Select(i => i != index),
                buttons.Select(button => button.IsEffectivelyVisible));
        });
    }

    [Theory]
    [InlineData("Left", Dock.Left)]
    [InlineData("Right", Dock.Right)]
    [InlineData("Top", Dock.Top)]
    [InlineData("Bottom", Dock.Bottom)]
    public void TheBar_MovesToTheChosenSide_AndStillWorks(string side, Dock expected)
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            shell.Click(shell.Entry("Settings"));

            Choose(shell, Side, side);

            Assert.Equal(expected, shell.Window.NavigationBarPlacement);
            Rect bar = Area(shell.NavigationBar, shell.Window);
            Rect page = Area((Control)shell.Window.Content!, shell.Window);
            Assert.True(expected switch
            {
                Dock.Left => bar.Right <= page.Left,
                Dock.Right => bar.Left >= page.Right,
                Dock.Top => bar.Bottom <= page.Top,
                _ => bar.Top >= page.Bottom
            });

            shell.Click(shell.Entry("Package"));
            _ = Assert.IsType<PackagePage>(shell.Window.Content);
        });
    }

    [Theory]
    [InlineData("Small icons", NavigationDisplayMode.SmallIconWithTooltip)]
    [InlineData("Small icons and names", NavigationDisplayMode.SmallIconWithTitleBeside)]
    [InlineData("Large icons", NavigationDisplayMode.LargeIconWithTooltip)]
    [InlineData("Large icons and names", NavigationDisplayMode.LargeIconWithTitleBelow)]
    public void TheBar_ShowsItsEntriesAsChosen(string display, NavigationDisplayMode expected)
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            shell.Click(shell.Entry("Settings"));

            Choose(shell, Entries, display);

            Assert.Equal(expected, shell.NavigationBar.DisplayMode);
        });
    }

    [Fact]
    public void TheCorners_AreAsRoundAsChosen_WhereTheAppDrawsThem()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            shell.Click(shell.Entry("Settings"));
            ShellSettingsViewModel settings = shell.Get<SettingsPageViewModel>().Shell;
            Assert.Equal(OperatingSystem.IsLinux(), settings.OffersCornerRadius);
            Assert.Equal(
                OperatingSystem.IsLinux(),
                shell.Window.GetVisualDescendants().OfType<ComboBox>()
                    .Single(box => AutomationProperties.GetName(box) == Corners)
                    .IsEffectivelyVisible);
            Assert.Equal(Enumerable.Range(0, 17), settings.CornerRadii);

            settings.CornerRadius = 12;
            TestShell.Settle();

            Assert.Equal(new CornerRadius(12), shell.Window.CornerRadius);
            Assert.Equal(12, Assert.Single(shell.Store.Saved).Shell.CornerRadius);
        });
    }

    [Fact]
    public void EveryChoice_IsThereAfterARestart()
    {
        headless.Run(() =>
        {
            AppSettings stored;

            using (TestShell shell = new())
            {
                shell.Click(shell.Entry("Settings"));
                shell.Click(Switch(shell, "App icon in the title bar"));
                shell.Click(Switch(shell, "Title in the title bar"));
                shell.Click(Switch(shell, "Theme button in the title bar"));
                shell.Click(Switch(shell, "About button in the title bar"));
                shell.Click(Switch(shell, "Settings button in the title bar"));
                shell.Click(Switch(shell, "Status bar"));
                Choose(shell, Side, "Top");
                Choose(shell, Entries, "Large icons and names");
                stored = shell.Store.Saved[^1];
            }

            using (TestShell shell = new(stored))
            {
                Assert.False(TakesRoom(Part(shell, "PART_TitleBarIcon")));
                Assert.False(TakesRoom(Part(shell, "PART_Title")));
                Assert.False(TakesRoom(Part(shell, "PART_StatusBar")));
                Assert.All(
                    ((StackPanel)shell.Window.TitleBarTrailingContent!).Children,
                    button => Assert.False(button.IsEffectivelyVisible));
                Assert.Equal(Dock.Top, shell.Window.NavigationBarPlacement);
                Assert.Equal(NavigationDisplayMode.LargeIconWithTitleBelow, shell.NavigationBar.DisplayMode);

                // The way back is always there.
                shell.Click(shell.Entry("Settings"));
                Assert.Equal("Top", Selector(shell, Side).SelectedItem?.ToString());
                Assert.Empty(shell.Store.Saved);
            }
        });
    }

    [Fact]
    public void ASelectorWithoutASelection_ChangesNothing()
    {
        var store = new InMemorySettingsStore(
            new AppSettings { Shell = new ShellSettings { NavigationSide = NavigationSide.Right, CornerRadius = 3 } });
        var viewModel = new ShellSettingsViewModel(new CurrentSettings(store));

        viewModel.SelectedNavigationSide = null;
        viewModel.SelectedNavigationDisplay = null;
        viewModel.CornerRadius = null;

        Assert.Empty(store.Saved);
        Assert.Equal(NavigationSide.Right, viewModel.NavigationSide);
        Assert.Equal(3, viewModel.CornerRadius);
    }

    private static ToggleSwitch Switch(TestShell shell, string row)
        => shell.Find<ToggleSwitch>(toggle => AutomationProperties.GetName(toggle) == row);

    private static ComboBox Selector(TestShell shell, string row)
        => shell.Find<ComboBox>(box => AutomationProperties.GetName(box) == row);

    private static void Choose(TestShell shell, string row, string option)
    {
        ComboBox selector = Selector(shell, row);
        selector.SelectedItem = selector.Items.Single(item => item?.ToString() == option);
        TestShell.Settle();
    }

    private static Control Part(TestShell shell, string name)
        => shell.Window
            .GetVisualDescendants()
            .OfType<Control>()
            .Single(control => control.Name == name && control.TemplatedParent == shell.Window);

    private static bool TakesRoom(Control control)
        => control.IsEffectivelyVisible
            && control.Bounds is { Width: > 0, Height: > 0 }
            && (control is not ContentPresenter presenter || presenter.Child is { IsEffectivelyVisible: true });

    private static Rect Area(Control control, Visual window)
        => new(control.TranslatePoint(default, window)!.Value, control.Bounds.Size);
}
