using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Extensions.Logging;

namespace Enigma.Msi.Desktop;

/// <summary>
/// The Avalonia application, and the app's composition root: under the desktop lifetime it builds and starts
/// the host, resolves the window from it, and hands the control library its three hosts and the window's
/// storage provider. The host ends with the lifetime.
/// </summary>
public partial class App : Application
{
    /// <inheritdoc />
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    /// <summary>Builds the app's host: its logging and every service, view and ViewModel.</summary>
    /// <param name="args">The process's command line, which the host reads as configuration.</param>
    /// <returns>The host, not started.</returns>
    public static IHost CreateHost(string[]? args = null)
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            Args = args,

            // Not the default, the working directory: for an installed app that is whatever the shortcut or
            // the shell happened to set.
            ContentRootPath = AppContext.BaseDirectory
        });

        builder.Logging.ClearProviders();
        builder.Logging.AddNLog();

        builder.Services.AddEnigmaAvaloniaServices();
        builder.Services.AddMsiServices();
        builder.Services.AddViewsAndViewModels();

        return builder.Build();
    }

    /// <inheritdoc />
    public override void OnFrameworkInitializationCompleted()
    {
        // Under the desktop lifetime only: the XAML designer and the headless tests have none, need no
        // services, and keep their own exceptions.
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Compose(desktop);
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void Compose(IClassicDesktopStyleApplicationLifetime desktop)
    {
        IHost host = CreateHost(desktop.Args);
        host.Start();

        IServiceProvider services = host.Services;

        // The platform is up by now, which the dispatcher hook needs.
        UnhandledExceptionHooks.InstallDispatcher();

        var reporter = services.GetRequiredService<IUnhandledErrorReporter>();
        UnhandledExceptionHooks.Attach(reporter);

        var mainWindow = services.GetRequiredService<MainWindow>();
        mainWindow.DataContext = services.GetRequiredService<MainWindowViewModel>();

        // Before the window is shown: a service whose host is still unregistered throws the moment a
        // ViewModel asks it for anything.
        services.GetRequiredService<IContentDialogService>().RegisterHost(mainWindow.HostDialog);
        services.GetRequiredService<IOverlayService>().RegisterHost(mainWindow.HostOverlay);
        services.GetRequiredService<IInfoBarService>().RegisterHost(mainWindow.HostInfoBar);
        services.GetRequiredService<IFileDialogService>().SetStorageProvider(mainWindow.StorageProvider);
        services.GetRequiredService<IFolderDialogService>().SetStorageProvider(mainWindow.StorageProvider);

        // One window: once it has closed, the application is closing, and a cancellation that arrives late is
        // the shutdown's, not an error.
        mainWindow.Closed += (_, _) => reporter.ShutdownStarted();

        desktop.Exit += (_, _) => Stop(host);

        // The lifetime shows the initial MainWindow itself once framework initialization returns.
        desktop.MainWindow = mainWindow;
    }

    private static void Stop(IHost host)
    {
        // Before the container goes: a late report must not log through a disposed logger.
        UnhandledExceptionHooks.Detach();

        // The process's edge, where blocking is acceptable — but off this thread: a continuation posted to the
        // dispatcher this handler is blocking would never run.
        Task.Run(() => host.StopAsync()).GetAwaiter().GetResult();
        host.Dispose();
    }
}
