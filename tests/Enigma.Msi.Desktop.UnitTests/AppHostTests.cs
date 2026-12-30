using System;
using System.IO;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests;

/// <summary>
/// Covers the app's composition: a registration that is missing would otherwise only show as an app that
/// does not start. The host is built and never started, so nothing is logged.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class AppHostTests(HeadlessAvaloniaFixture headless)
{
    [Fact]
    public void TheHost_ResolvesTheWindowAndEverythingBehindIt()
    {
        headless.Run(() =>
        {
            using IHost host = App.CreateHost();

            Assert.NotNull(host.Services.GetRequiredService<MainWindow>());
            Assert.NotNull(host.Services.GetRequiredService<MainWindowViewModel>());
            Assert.NotNull(host.Services.GetRequiredService<IUnhandledErrorReporter>());
        });
    }

    [Fact]
    public void TheQuickStart_GetsAFreshFormEveryTime()
    {
        using IHost host = App.CreateHost();
        Func<QuickStartViewModel> factory = host.Services.GetRequiredService<Func<QuickStartViewModel>>();

        Assert.NotSame(factory(), factory());
    }

    [Fact]
    public void TheContentRoot_IsBesideTheExecutable()
    {
        using IHost host = App.CreateHost();

        Assert.Equal(
            Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory),
            Path.TrimEndingDirectorySeparator(host.Services.GetRequiredService<IHostEnvironment>().ContentRootPath));
    }
}
