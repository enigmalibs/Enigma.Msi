using System;
using Avalonia;
using Avalonia.Styling;
using Enigma.Msi.Desktop.Settings;

namespace Enigma.Msi.Desktop.Services;

/// <summary>Default <see cref="IThemeService"/>, over the application's theme variant.</summary>
public sealed class ThemeService : IThemeService
{
    private readonly Application _application;

    /// <summary>Creates the service over the running application.</summary>
    /// <exception cref="InvalidOperationException">No application is running.</exception>
    public ThemeService()
    {
        _application = Application.Current ?? throw new InvalidOperationException("No application is running.");
        _application.ActualThemeVariantChanged += (_, _) => Changed?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    public event EventHandler? Changed;

    /// <inheritdoc />
    public bool IsDark => _application.ActualThemeVariant == ThemeVariant.Dark;

    /// <inheritdoc />
    public void Apply(AppTheme theme) => _application.RequestedThemeVariant = theme switch
    {
        AppTheme.Light => ThemeVariant.Light,
        AppTheme.Dark => ThemeVariant.Dark,

        // No request at all: Avalonia then follows the system, and goes on following it.
        _ => ThemeVariant.Default
    };
}
