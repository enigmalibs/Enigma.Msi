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
        // the safety net rather than ending the process unrecorded. An exception that escapes this method
        // does too, which is why nothing here catches it.
        UnhandledExceptionHooks.Install();

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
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
