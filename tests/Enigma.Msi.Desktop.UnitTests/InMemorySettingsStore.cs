using System.Collections.Generic;
using Enigma.Msi.Desktop.Settings;

namespace Enigma.Msi.Desktop.UnitTests;

/// <summary>A settings store that never touches the disk.</summary>
/// <param name="stored">What a run before this one stored.</param>
public sealed class InMemorySettingsStore(AppSettings? stored = null) : IAppSettingsStore
{
    /// <summary>Every save, in order.</summary>
    public List<AppSettings> Saved { get; } = [];

    /// <inheritdoc />
    public AppSettings Load() => Saved.Count > 0 ? Saved[^1] : stored ?? new AppSettings();

    /// <inheritdoc />
    public void Save(AppSettings settings) => Saved.Add(settings);
}
