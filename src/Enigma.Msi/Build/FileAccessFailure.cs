using System;
using System.IO;
using System.Security;

namespace Enigma.Msi.Build;

/// <summary>
/// Tells a file path that failed from a defect. One source file, compiled into the library and linked into
/// the worker, so that the two sides of the protocol cannot come to disagree about it.
/// </summary>
internal static class FileAccessFailure
{
    /// <summary>
    /// Whether <paramref name="exception"/> is one of the ways a file path can fail to be read, written or
    /// removed. Anything else is a defect, which must reach the caller.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <returns><see langword="true"/> for a failure of the path.</returns>
    public static bool Matches(Exception exception)
        => exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or SecurityException;
}
