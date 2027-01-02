using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.Settings;
using Enigma.Msi.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace Enigma.Msi.Desktop.UnitTests;

/// <summary>
/// The app's window, put together and shown by the app's own composition. Only what reaches outside it is
/// replaced: the settings file, and the quick start that would open over an empty form.
/// </summary>
/// <remarks>Used inside <see cref="HeadlessAvaloniaFixture.Run(Action)"/>. Disposing closes the window.</remarks>
public sealed class TestShell : IDisposable
{
    private readonly ServiceProvider _services;

    /// <summary>Starts the app, as a run after the one that stored these settings.</summary>
    /// <param name="stored">The settings of the run before, or <see langword="null"/> for a first run.</param>
    /// <param name="configure">Replaces more services.</param>
    public TestShell(AppSettings? stored = null, Action<IServiceCollection>? configure = null)
    {
        Store = new InMemorySettingsStore(stored);

        ServiceCollection services = new();
        _ = services.AddLogging();
        services.AddEnigmaAvaloniaServices();
        services.AddMsiServices();
        services.AddViewsAndViewModels();
        _ = services.AddSingleton<IAppSettingsStore>(Store);
        _ = services.AddSingleton(Substitute.For<IQuickStartDialogService>());
        configure?.Invoke(services);

        _services = services.BuildServiceProvider();
        Window = App.CreateMainWindow(_services);
        Window.Show();
        Settle();
    }

    /// <summary>The window.</summary>
    public MainWindow Window { get; }

    /// <summary>Where the app stores its settings.</summary>
    public InMemorySettingsStore Store { get; }

    /// <summary>The navigation bar.</summary>
    public NavigationView NavigationBar => (NavigationView)Window.NavigationBar!;

    /// <summary>Lets everything that is posted run, layout included.</summary>
    public static void Settle() => Dispatcher.UIThread.RunJobs();

    /// <summary>A service of the running app.</summary>
    /// <typeparam name="T">Its type.</typeparam>
    /// <returns>The service.</returns>
    public T Get<T>()
        where T : notnull
        => _services.GetRequiredService<T>();

    /// <summary>An entry of the navigation bar, by the name it shows.</summary>
    /// <param name="header">The name.</param>
    /// <returns>The entry.</returns>
    public NavigationItem Entry(string header)
        => Window.GetVisualDescendants().OfType<NavigationItem>().Single(item => item.Header == header);

    /// <summary>A control of one type that satisfies a condition, on screen now.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="condition">The condition.</param>
    /// <returns>The only such control.</returns>
    public T Find<T>(Func<T, bool> condition)
        where T : Control
        => Window.GetVisualDescendants().OfType<T>().Single(control => control.IsEffectivelyVisible && condition(control));

    /// <summary>Clicks in the middle of a control, with the mouse, so that what covers it gets the click.</summary>
    /// <param name="control">The control.</param>
    public void Click(Control control)
    {
        Point middle = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), Window)!.Value;
        Window.MouseMove(middle);
        Window.MouseDown(middle, MouseButton.Left);
        Window.MouseUp(middle, MouseButton.Left);
        Settle();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        Window.Close();
        _services.Dispose();

        // The application outlives the test, and the next one starts from the system's theme.
        Application.Current!.RequestedThemeVariant = ThemeVariant.Default;
        Settle();
    }
}
