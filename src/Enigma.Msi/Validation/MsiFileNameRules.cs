using System;

namespace Enigma.Msi.Validation;

/// <summary>
/// What the MSI's file name may be: a plain Windows file name, without the <c>.msi</c> extension the build
/// appends.
/// </summary>
/// <remarks>
/// The characters are stated here and not taken from <see cref="System.IO.Path.GetInvalidFileNameChars"/>,
/// which answers for the OS it runs on: a package edited on Linux is still built, and installed, on Windows.
/// </remarks>
public static class MsiFileNameRules
{
    /// <summary>The extension the build appends, including the leading dot.</summary>
    public const string Extension = ".msi";

    // Together with the control characters U+0000 to U+001F, what Windows refuses in a file name.
    private const string ReservedCharacters = "\"<>|:*?\\/";

    /// <summary>Whether Windows refuses <paramref name="character"/> in a file name.</summary>
    /// <param name="character">The character to check.</param>
    /// <returns><see langword="true"/> for a directory separator, a reserved or a control character.</returns>
    public static bool IsInvalidCharacter(char character)
        => character < ' ' || ReservedCharacters.IndexOf(character) >= 0;

    /// <summary>Whether <paramref name="fileName"/> holds a character Windows refuses in a file name.</summary>
    /// <param name="fileName">The name to check.</param>
    /// <returns><see langword="true"/> when at least one character is invalid.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileName"/> is <see langword="null"/>.</exception>
    public static bool HasInvalidCharacter(string fileName)
    {
        if (fileName is null)
        {
            throw new ArgumentNullException(nameof(fileName));
        }

        foreach (char character in fileName)
        {
            if (IsInvalidCharacter(character))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Whether <paramref name="fileName"/> already ends with <see cref="Extension"/>, in any casing.</summary>
    /// <param name="fileName">The name to check.</param>
    /// <returns><see langword="true"/> when the build would append the extension a second time.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileName"/> is <see langword="null"/>.</exception>
    public static bool HasMsiExtension(string fileName)
    {
        if (fileName is null)
        {
            throw new ArgumentNullException(nameof(fileName));
        }

        return fileName.EndsWith(Extension, StringComparison.OrdinalIgnoreCase);
    }
}
