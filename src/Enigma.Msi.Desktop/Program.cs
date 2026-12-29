using System;
using Avalonia;
using Enigma.Msi.Desktop.Services;

namespace Enigma.Msi.Desktop;

internal sealed class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        // First: anything that fails from here on — the host, the platform, a task nobody awaits — reaches
        // the safety net rather than ending the process unrecorded.
        UnhandledExceptionHooks.Install();

        try
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        catch (Exception exception)
        {
            // What escapes here is a failure to start or a crash the dispatcher hook could not catch. The
            // safety net cannot show a dialog without a window, and a WinExe has no console: the log file
            // is the only place left to say it.
            UnhandledExceptionHooks.Detach();
            NLog.LogManager.GetCurrentClassLogger().Fatal(exception, "The application ended on an unhandled exception");
            NLog.LogManager.Flush();
            throw;
        }
    }

    // Avalonia configuration, don't remove; also used by the visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
