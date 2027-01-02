using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Enigma.Msi.Desktop.Settings;

/// <summary>The settings in use: read once, changed here, and stored at each change. UI thread only.</summary>
/// <remarks>
/// One holder, because the settings are one file: whoever changes a setting changes it in what is here, and so
/// never writes an old value of another one.
/// </remarks>
public sealed class CurrentSettings : ObservableObject
{
    private readonly IAppSettingsStore _store;

    /// <summary>Creates the holder with what is stored.</summary>
    /// <param name="store">Keeps the settings between runs.</param>
    /// <exception cref="ArgumentNullException"><paramref name="store"/> is <see langword="null"/>.</exception>
    public CurrentSettings(IAppSettingsStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        Value = _store.Load();
    }

    /// <summary>The settings. Another object after each change.</summary>
    public AppSettings Value { get; private set => SetProperty(ref field, value); }

    /// <summary>Changes the settings and stores them. Does nothing when nothing differs.</summary>
    /// <param name="change">Makes the new settings from the present ones.</param>
    /// <exception cref="ArgumentNullException"><paramref name="change"/> is <see langword="null"/>.</exception>
    public void Change(Func<AppSettings, AppSettings> change)
    {
        ArgumentNullException.ThrowIfNull(change);

        AppSettings changed = change(Value);

        if (changed == Value)
        {
            return;
        }

        _store.Save(changed);
        Value = changed;
    }
}
