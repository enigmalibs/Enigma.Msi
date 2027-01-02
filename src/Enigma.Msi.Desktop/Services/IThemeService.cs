using System;
using Enigma.Msi.Desktop.Settings;

namespace Enigma.Msi.Desktop.Services;

/// <summary>Paints the app in a theme, and says which one is on screen. UI thread only.</summary>
public interface IThemeService
{
    /// <summary>Raised when the theme on screen changes, by a choice or with the system's.</summary>
    event EventHandler? Changed;

    /// <summary>Whether the dark theme is on screen, chosen or the system's.</summary>
    bool IsDark { get; }

    /// <summary>Paints the app, every open window at once.</summary>
    /// <param name="theme">The theme to paint in.</param>
    void Apply(AppTheme theme);
}
