using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Shell;
using Enigma.Icons.Avalonia;
using Enigma.Icons.Phosphor;
using Enigma.Msi.Desktop.Settings;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Desktop.Views;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Views;

/// <summary>The title bar's three buttons, clicked in the app's own window.</summary>
[Collection(HeadlessCollection.Name)]
public sealed class TitleBarTests(HeadlessAvaloniaFixture headless)
{
    private const string ToDark = "Switch to the dark theme";
    private const string ToLight = "Switch to the light theme";
    private const string About = "About Enigma.Msi";
    private const string Settings = "Settings";

    [Fact]
    public void TheButtons_AreNamed_AndInOrder()
    {
        headless.Run(() =>
        {
            using TestShell shell = new(new AppSettings { Theme = AppTheme.Light });

            ShellTitleBarButton[] buttons = [.. Buttons(shell).OrderBy(button => button.TranslatePoint(default, shell.Window)!.Value.X)];

            Assert.Equal([ToDark, About, Settings], buttons.Select(AutomationProperties.GetName));
            Assert.Equal([ToDark, About, Settings], buttons.Select(ToolTip.GetTip));
        });
    }

    [Fact]
    public void TheThemeButton_SwitchesBackAndForth_AndThePageAgrees()
    {
        headless.Run(() =>
        {
            using TestShell shell = new(new AppSettings { Theme = AppTheme.Light });
            shell.Click(shell.Entry(Settings));
            ComboBox themes = shell.Find<ComboBox>(box => AutomationProperties.GetName(box) == "Theme");
            Assert.Equal(PhosphorIcon.Moon, IconOf(Button(shell, ToDark)));

            shell.Click(Button(shell, ToDark));
            Assert.Equal(ThemeVariant.Dark, shell.Window.ActualThemeVariant);
            Assert.Equal("Dark", themes.SelectedItem?.ToString());
            Assert.Equal(PhosphorIcon.Sun, IconOf(Button(shell, ToLight)));

            shell.Click(Button(shell, ToLight));
            Assert.Equal(ThemeVariant.Light, shell.Window.ActualThemeVariant);
            Assert.Equal("Light", themes.SelectedItem?.ToString());

            Assert.Equal([AppTheme.Dark, AppTheme.Light], shell.Store.Saved.Select(settings => settings.Theme));
        });
    }

    [Fact]
    public void TheThemeButton_FromTheSystemsTheme_BringsTheOther()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            ThemeVariant before = shell.Window.ActualThemeVariant;

            shell.Click(Button(shell, before == ThemeVariant.Dark ? ToLight : ToDark));

            Assert.NotEqual(before, shell.Window.ActualThemeVariant);
            Assert.NotEqual(AppTheme.System, Assert.Single(shell.Store.Saved).Theme);
        });
    }

    [Fact]
    public void TheAboutButton_OpensTheDialog_AndIsTheOnlyOneOnThePackagesPage()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            _ = Assert.Single(
                shell.Window.GetVisualDescendants().OfType<Button>(),
                button => button.Command == shell.Get<SettingsPageViewModel>().ShowAboutCommand);

            shell.Click(Button(shell, About));

            Assert.True(shell.Window.DialogHost.IsOpen);
            _ = Assert.IsType<AboutCard>(shell.Window.DialogHost.Content);
        });
    }

    [Fact]
    public void TheSettingsButton_ShowsThePage_AsTheBarDoes()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();

            shell.Click(Button(shell, Settings));
            Control? page = Assert.IsType<SettingsPage>(shell.Window.Content);
            Assert.Equal("Settings", shell.NavigationBar.SelectedItem?.Header);

            // Once more, when it is already there.
            shell.Click(Button(shell, Settings));
            Assert.Same(page, shell.Window.Content);

            shell.Click(shell.Entry("Package"));
            _ = Assert.IsType<PackagePage>(shell.Window.Content);
        });
    }

    [Fact]
    public void TheButtons_WaitWhileADialogOrABuildIsOpen()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();

            shell.Window.OverlayHost.IsOpen = true;
            TestShell.Settle();
            Assert.All(Buttons(shell), button => Assert.False(button.IsEffectivelyEnabled));

            shell.Click(Button(shell, Settings));
            _ = Assert.IsType<PackagePage>(shell.Window.Content);

            shell.Window.OverlayHost.IsOpen = false;
            shell.Window.DialogHost.IsOpen = true;
            TestShell.Settle();
            Assert.All(Buttons(shell), button => Assert.False(button.IsEffectivelyEnabled));

            shell.Window.DialogHost.IsOpen = false;
            TestShell.Settle();
            Assert.All(Buttons(shell), button => Assert.True(button.IsEffectivelyEnabled));
        });
    }

    private static ShellTitleBarButton[] Buttons(TestShell shell)
        => [.. ((Visual)shell.Window.TitleBarTrailingContent!).GetVisualDescendants().OfType<ShellTitleBarButton>()];

    private static ShellTitleBarButton Button(TestShell shell, string name)
        => Buttons(shell).Single(button => AutomationProperties.GetName(button) == name);

    private static object? IconOf(ShellTitleBarButton button)
        => button.GetVisualDescendants().OfType<Icon>().Single(icon => icon.IsEffectivelyVisible).Kind;
}
