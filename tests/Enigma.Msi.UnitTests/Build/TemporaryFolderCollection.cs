using Xunit;

namespace Enigma.Msi.UnitTests.Build;

/// <summary>
/// Tests that redirect the process's temporary folder. The redirection is an environment variable, which
/// every other test would see, so this collection never runs beside another.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class TemporaryFolderCollection
{
    /// <summary>The collection's name.</summary>
    public const string Name = "Temporary folder";
}
