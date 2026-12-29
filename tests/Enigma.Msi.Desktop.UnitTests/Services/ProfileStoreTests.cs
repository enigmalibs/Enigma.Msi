using System;
using System.IO;
using System.Text.Json;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Model;
using Enigma.Msi.Serialization;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Services;

/// <summary>Covers profiles on disk: the round trip, and what is refused as no profile at all.</summary>
public sealed class ProfileStoreTests : IDisposable
{
    private readonly string _path = Path.Combine(
        Path.GetTempPath(),
        "enigma-msi-profile-" + Guid.NewGuid().ToString("N") + ".msipkg.json");

    private readonly ProfileStore _store = new();

    /// <inheritdoc />
    public void Dispose() => File.Delete(_path);

    [Fact]
    public void Save_ThenLoad_ReturnsTheSamePackage()
    {
        MsiPackage package = TestPackages.CreateFull();

        _store.Save(_path, package);

        Assert.Equal(MsiPackageJson.Serialize(package), File.ReadAllText(_path));
        Assert.Equal(MsiPackageJson.Serialize(package), MsiPackageJson.Serialize(_store.Load(_path)));
    }

    [Theory]
    [InlineData("""{ "install": null }""", "'install'")]
    [InlineData("""{ "output": null }""", "'output'")]
    [InlineData("""{ "shortcuts": null }""", "'shortcuts'")]
    [InlineData("""{ "shortcuts": [{}, null] }""", "'shortcuts[1]'")]
    [InlineData("""{ "ui": { "installDialogs": null } }""", "'ui.installDialogs'")]
    [InlineData("""{ "ui": { "modifyDialogs": null } }""", "'ui.modifyDialogs'")]
    public void Load_ANullSection_NamesIt(string json, string expected)
    {
        File.WriteAllText(_path, json);

        JsonException exception = Assert.Throws<JsonException>(() => _store.Load(_path));

        Assert.Contains(expected, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Load_AnEmptyObject_IsAnIncompletePackage()
    {
        File.WriteAllText(_path, "{}");

        Assert.Equal(string.Empty, _store.Load(_path).AppName);
    }

    [Fact]
    public void Load_AMissingFile_Throws()
        => Assert.Throws<FileNotFoundException>(() => _store.Load(_path));
}
