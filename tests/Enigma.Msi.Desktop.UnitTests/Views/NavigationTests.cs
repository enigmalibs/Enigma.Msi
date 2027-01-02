using System;
using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.Settings;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Views;

/// <summary>The navigation bar and the two pages, in the app's own window.</summary>
[Collection(HeadlessCollection.Name)]
public sealed class NavigationTests(HeadlessAvaloniaFixture headless)
{
    [Fact]
    public void TheBar_IsOnTheLeft_WithSmallIcons()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();

            Assert.Equal(Dock.Left, shell.Window.NavigationBarPlacement);
            Assert.Equal(NavigationDisplayMode.SmallIconWithTooltip, shell.NavigationBar.DisplayMode);

            NavigationItem package = shell.Entry("Package");
            NavigationItem settings = shell.Entry("Settings");
            Assert.All([package, settings], item =>
            {
                Assert.NotNull(item.IconData);
                Assert.Equal(item.Header, AutomationProperties.GetName(item));
                Assert.Contains(
                    item.GetSelfAndVisualAncestors().Concat(item.GetVisualDescendants()).OfType<Control>(),
                    control => ToolTip.GetTip(control) as string == item.Header);
            });

            // Settings is at the foot of the bar.
            Assert.True(Top(settings, shell.Window) > Top(package, shell.Window) + 200);
        });
    }

    [Fact]
    public void TheApp_StartsOnThePackage()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();

            PackagePage page = Assert.IsType<PackagePage>(shell.Window.Content);
            Assert.Same(shell.Get<PackagePageViewModel>(), page.DataContext);
            Assert.Equal("Package", shell.NavigationBar.SelectedItem?.Header);
        });
    }

    [Fact]
    public void TheForm_ComesBackAsItWas()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            shell.Get<PackageEditorViewModel>().AppName = "Widget";

            var page = (PackagePage)shell.Window.Content!;
            SettingsCardExpander[] sections = [.. page.GetVisualDescendants().OfType<SettingsCardExpander>()];
            bool[] expanded = [.. sections.Select(section => !section.IsExpanded)];

            for (var i = 0; i < sections.Length; i++)
            {
                sections[i].IsExpanded = expanded[i];
            }

            TestShell.Settle();
            ScrollViewer form = sections[0].GetVisualAncestors().OfType<ScrollViewer>().First();
            form.Offset = new Vector(0, 150);
            TestShell.Settle();
            Assert.Equal(150, form.Offset.Y);

            shell.Click(shell.Entry("Settings"));
            Assert.IsType<SettingsPage>(shell.Window.Content);

            shell.Click(shell.Entry("Package"));
            Assert.Same(page, shell.Window.Content);
            Assert.Equal(expanded, sections.Select(section => section.IsExpanded));
            Assert.Equal(150, form.Offset.Y);
            Assert.Equal("Widget", shell.Get<PackageEditorViewModel>().AppName);
        });
    }

    [Fact]
    public void AThemeChosenOnThePage_ShowsAtOnce_AndAfterARestart()
    {
        headless.Run(() =>
        {
            AppSettings stored;

            using (TestShell shell = new())
            {
                shell.Click(shell.Entry("Settings"));
                ComboBox themes = shell.Find<ComboBox>(box => AutomationProperties.GetName(box) == "Theme");
                Assert.Equal("System", themes.SelectedItem?.ToString());

                themes.SelectedIndex = 2;
                TestShell.Settle();

                Assert.Equal(ThemeVariant.Dark, shell.Window.ActualThemeVariant);
                stored = Assert.Single(shell.Store.Saved);
            }

            Assert.NotEqual(ThemeVariant.Dark, Application.Current!.ActualThemeVariant);

            using (TestShell shell = new(stored))
            {
                Assert.Equal(ThemeVariant.Dark, shell.Window.ActualThemeVariant);
                Assert.Empty(shell.Store.Saved);
            }
        });
    }

    [Fact]
    public void LeavingTheSettings_ChangesNothing()
    {
        headless.Run(() =>
        {
            using TestShell shell = new(new AppSettings { Theme = AppTheme.Light });

            shell.Click(shell.Entry("Settings"));
            shell.Click(shell.Entry("Package"));
            shell.Click(shell.Entry("Settings"));

            Assert.Empty(shell.Store.Saved);
            Assert.Equal("Light", shell.Get<SettingsPageViewModel>().SelectedTheme?.Label);
        });
    }

    [Fact]
    public void TheAboutRow_OpensTheDialog()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();

            shell.Click(shell.Entry("Settings"));
            shell.Click(shell.Find<Button>(button => button.Content as string == "About Enigma.Msi"));

            Assert.True(shell.Window.DialogHost.IsOpen);
            _ = Assert.IsType<AboutCard>(shell.Window.DialogHost.Content);
        });
    }

    [Fact]
    public void ADialog_CoversTheBar()
    {
        headless.Run(() =>
        {
            using TestShell shell = new();
            shell.Window.OverlayHost.IsOpen = true;
            TestShell.Settle();

            shell.Click(shell.Entry("Settings"));

            _ = Assert.IsType<PackagePage>(shell.Window.Content);
        });
    }

    [Fact]
    public void APageThatCannotBeCreated_IsReported()
    {
        headless.Run(() =>
        {
            IUnhandledErrorReporter reporter = Substitute.For<IUnhandledErrorReporter>();
            using TestShell shell = new(configure: services =>
            {
                _ = services.AddSingleton(reporter);
                _ = services.AddSingleton<SettingsPage>(_ => throw new InvalidOperationException("No page."));
            });

            shell.Click(shell.Entry("Settings"));

            reporter.Received(1).Report(
                Arg.Is<InvalidOperationException>(exception => exception.Message == "No page."),
                UnhandledErrorSource.Navigation);
        });
    }

    private static double Top(Visual control, Visual window) => control.TranslatePoint(default, window)!.Value.Y;
}
