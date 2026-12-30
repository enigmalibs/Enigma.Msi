using System;
using System.IO;
using System.Threading.Tasks;
using Enigma.Msi.Build;
using Enigma.Msi.Model;
using Xunit;

namespace Enigma.Msi.UnitTests.Build;

/// <summary>Covers a build whose request file has nowhere to go.</summary>
[Collection(TemporaryFolderCollection.Name)]
public sealed class UnwritableTemporaryFolderTests : IDisposable
{
    private static readonly string Variable = OperatingSystem.IsWindows() ? "TMP" : "TMPDIR";

    private readonly string? _previous = Environment.GetEnvironmentVariable(Variable);
    private readonly string _root = Path.Combine(Path.GetTempPath(), "enigma-msi-temp-" + Guid.NewGuid().ToString("N"));

    /// <inheritdoc />
    public void Dispose()
    {
        Environment.SetEnvironmentVariable(Variable, _previous);
        Directory.Delete(_root, recursive: true);
    }

    [Fact]
    public async Task Build_WhenTheTemporaryFolderCannotBeWritten_SaysSoRatherThanThrowing()
    {
        string release = Directory.CreateDirectory(Path.Combine(_root, "release")).FullName;
        File.WriteAllText(Path.Combine(release, "stub.directive"), "succeed");
        MsiPackage package = TestPackages.CreateMinimalValid();
        package.Install.ReleasePath = release;
        package.Output.OutputPath = Directory.CreateDirectory(Path.Combine(_root, "artifacts")).FullName;

        // A file where the temporary folder should be: nothing can be created under it, on any system and
        // for any user.
        string notAFolder = Path.Combine(_root, "not-a-folder");
        File.WriteAllText(notAFolder, string.Empty);
        Environment.SetEnvironmentVariable(Variable, notAFolder);

        MsiBuildResult result = await new MsiBuildService(
                new MsiBuildServiceOptions { WorkerPath = StubWorker.ExecutablePath })
            .BuildAsync(package, null, TestContext.Current.CancellationToken);

        Assert.False(result.Success);
        string error = Assert.Single(result.Errors);
        Assert.Contains(notAFolder, error, StringComparison.Ordinal);
        Assert.Contains("could not be written", error, StringComparison.Ordinal);
    }
}
