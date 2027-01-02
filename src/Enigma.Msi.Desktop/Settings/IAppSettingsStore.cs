namespace Enigma.Msi.Desktop.Settings;

/// <summary>Keeps the app's settings between runs.</summary>
/// <remarks>
/// Neither method throws for what is wrong with the file: settings are not worth an app that does not start.
/// What cannot be read gives the defaults, what cannot be written is dropped, and the log says so.
/// </remarks>
public interface IAppSettingsStore
{
    /// <summary>Reads the settings.</summary>
    /// <returns>What is stored, or the defaults when nothing usable is.</returns>
    AppSettings Load();

    /// <summary>Stores the settings in place of those before.</summary>
    /// <param name="settings">The settings to keep.</param>
    void Save(AppSettings settings);
}
