using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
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
    public async Task Save_ThenLoad_ReturnsTheSamePackage()
    {
        MsiPackage package = TestPackages.CreateFull();

        await _store.SaveAsync(_path, package, TestContext.Current.CancellationToken);

        Assert.Equal(MsiPackageJson.Serialize(package), File.ReadAllText(_path));
        Assert.Equal(MsiPackageJson.Serialize(package), MsiPackageJson.Serialize(await LoadAsync()));
    }

    [Theory]
    [InlineData("""{ "install": null }""", "'install'")]
    [InlineData("""{ "output": null }""", "'output'")]
    [InlineData("""{ "shortcuts": null }""", "'shortcuts'")]
    [InlineData("""{ "shortcuts": [{}, null] }""", "'shortcuts[1]'")]
    [InlineData("""{ "ui": { "installDialogs": null } }""", "'ui.installDialogs'")]
    [InlineData("""{ "ui": { "modifyDialogs": null } }""", "'ui.modifyDialogs'")]
    public async Task Load_ANullSection_NamesIt(string json, string expected)
    {
        File.WriteAllText(_path, json);

        JsonException exception = await Assert.ThrowsAsync<JsonException>(LoadAsync);

        Assert.Contains(expected, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Load_AnEmptyObject_IsAnIncompletePackage()
    {
        File.WriteAllText(_path, "{}");

        Assert.Equal(string.Empty, (await LoadAsync()).AppName);
    }

    [Fact]
    public async Task Load_AMissingFile_Throws()
        => await Assert.ThrowsAsync<FileNotFoundException>(LoadAsync);

    [Fact]
    public async Task ACancelledToken_ReadsAndWritesNothing()
    {
        var cancelled = new CancellationToken(canceled: true);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _store.SaveAsync(_path, TestPackages.CreateMinimalValid(), cancelled));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _store.LoadAsync(_path, cancelled));

        Assert.False(File.Exists(_path));
    }

    private Task<MsiPackage> LoadAsync() => _store.LoadAsync(_path, TestContext.Current.CancellationToken);
}
