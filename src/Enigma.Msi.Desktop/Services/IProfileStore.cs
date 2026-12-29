using System;
using System.IO;
using System.Text.Json;
using Enigma.Msi.Model;

namespace Enigma.Msi.Desktop.Services;

/// <summary>Reads and writes saved package profiles.</summary>
public interface IProfileStore
{
    /// <summary>Reads a profile.</summary>
    /// <param name="path">The profile's full path.</param>
    /// <returns>
    /// The package, with every section present. It may still be incomplete: a half-filled form can be saved,
    /// so it can be opened again.
    /// </returns>
    /// <exception cref="JsonException">The file does not hold a package, or one of its sections is null.</exception>
    /// <exception cref="IOException">The file could not be read.</exception>
    /// <exception cref="UnauthorizedAccessException">The file may not be read.</exception>
    MsiPackage Load(string path);

    /// <summary>Writes a profile, replacing the file if there is one.</summary>
    /// <param name="path">The profile's full path.</param>
    /// <param name="package">The package to save.</param>
    /// <exception cref="IOException">The file could not be written.</exception>
    /// <exception cref="UnauthorizedAccessException">The file may not be written.</exception>
    void Save(string path, MsiPackage package);
}
