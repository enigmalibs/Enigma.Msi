using System.Text.Json.Serialization;

namespace Enigma.Msi.Desktop.Settings;

/// <summary>Everything the app remembers between runs. A new instance is a first run.</summary>
/// <remarks>
/// A new key needs no new <see cref="FormatVersion"/>: an older app ignores it, and a file without it has the
/// default. The number changes when a key changes its meaning.
/// </remarks>
public sealed record AppSettings
{
    /// <summary>The shape this version writes, and the highest it reads.</summary>
    public const int CurrentFormatVersion = 1;

    /// <summary>The shape of the file these settings came from.</summary>
    public int FormatVersion { get; init; } = CurrentFormatVersion;

    /// <summary>The colours the app is painted in.</summary>
    [JsonConverter(typeof(JsonStringEnumConverter<AppTheme>))]
    public AppTheme Theme { get; init; } = AppTheme.System;

    /// <summary>What the window has around the page. A file that says <c>null</c> has the defaults.</summary>
    public ShellSettings Shell { get; init => field = value ?? new ShellSettings(); } = new();
}
