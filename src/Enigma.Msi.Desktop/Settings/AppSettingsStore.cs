using System;
using System.IO;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace Enigma.Msi.Desktop.Settings;

/// <summary>Default <see cref="IAppSettingsStore"/>: one small JSON file in the user's configuration folder.</summary>
public sealed class AppSettingsStore : IAppSettingsStore
{
    // Lenient to read: the file is small enough to be edited by hand.
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private readonly string _path;
    private readonly ILogger<AppSettingsStore> _logger;

    /// <summary>Creates the store.</summary>
    /// <param name="path">The file. The app's own is <see cref="DefaultPath"/>.</param>
    /// <param name="logger">Records what stopped a load or a save.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public AppSettingsStore(string path, ILogger<AppSettingsStore> logger)
    {
        _path = path ?? throw new ArgumentNullException(nameof(path));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// The app's settings file: <c>%APPDATA%\Enigma.Msi\settings.json</c>, or
    /// <c>~/.config/Enigma.Msi/settings.json</c> on Linux.
    /// </summary>
    public static string DefaultPath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Enigma.Msi",
        "settings.json");

    /// <inheritdoc />
    public AppSettings Load()
    {
        try
        {
            if (!File.Exists(_path))
            {
                // A first run.
                return new AppSettings();
            }

            if (JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(_path), JsonOptions) is not { } settings)
            {
                _logger.LogWarning("{Path} holds no settings; the defaults are used", _path);
                return new AppSettings();
            }

            if (settings.FormatVersion > AppSettings.CurrentFormatVersion)
            {
                _logger.LogWarning(
                    "{Path} has format version {Found} and this app reads {Known}; the defaults are used",
                    _path,
                    settings.FormatVersion,
                    AppSettings.CurrentFormatVersion);
                return new AppSettings();
            }

            if (!Enum.IsDefined(settings.Theme)
                || !Enum.IsDefined(settings.Shell.NavigationSide)
                || !Enum.IsDefined(settings.Shell.NavigationDisplay))
            {
                // The converter refuses an unknown name by itself, but takes any number.
                _logger.LogWarning("{Path} names a choice this app does not have; the defaults are used", _path);
                return new AppSettings();
            }

            return settings;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            _logger.LogWarning(exception, "{Path} could not be read; the defaults are used", _path);
            return new AppSettings();
        }
    }

    /// <inheritdoc />
    /// <exception cref="ArgumentNullException"><paramref name="settings"/> is <see langword="null"/>.</exception>
    public void Save(AppSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        try
        {
            if (Path.GetDirectoryName(_path) is { Length: > 0 } directory)
            {
                _ = Directory.CreateDirectory(directory);
            }

            // Beside the file and then moved over it: whatever interrupts this, a whole file is there.
            string temporary = _path + ".tmp";
            File.WriteAllText(temporary, JsonSerializer.Serialize(settings, JsonOptions));
            File.Move(temporary, _path, overwrite: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning(exception, "{Path} could not be written; the change ends with this run", _path);
        }
    }
}
