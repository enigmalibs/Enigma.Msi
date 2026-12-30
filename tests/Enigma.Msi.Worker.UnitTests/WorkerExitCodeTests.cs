using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Enigma.Msi.Build;
using Enigma.Msi.Serialization;
using Xunit;

namespace Enigma.Msi.Worker.UnitTests;

/// <summary>
/// Runs the built worker and checks its exit codes, which are a contract: 0 success, 1 the operation failed
/// on well-formed input, 2 bad arguments or unreadable input.
/// </summary>
/// <remarks>
/// 0 is not covered: it takes a real MSI build, which needs the WiX CLI and stays a manual acceptance step.
/// </remarks>
public sealed class WorkerExitCodeTests : IDisposable
{
    private static readonly string WorkerPath = Path.Combine(
        typeof(WorkerExitCodeTests).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(attribute => attribute.Key == "EnigmaMsiWorkerOutputDir")
            .Value,
        "Enigma.Msi.Worker.exe");

    private readonly string _root = Path.Combine(
        Path.GetTempPath(),
        "enigma-msi-exit-" + Guid.NewGuid().ToString("N"));

    public WorkerExitCodeTests() => Directory.CreateDirectory(_root);

    /// <inheritdoc />
    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Theory]
    [InlineData("")]
    [InlineData("frobnicate")]
    [InlineData("build")]
    [InlineData("--request only.json")]
    public void BadArguments_Exit2_AndPrintTheUsage(string arguments)
    {
        (int exitCode, string error) = Run(arguments);

        Assert.Equal(2, exitCode);
        Assert.Contains("Usage:", error);
    }

    [Fact]
    public void Build_AProfileThatIsNotThere_Exits2()
        => Assert.Equal(2, Run($"build \"{Path.Combine(_root, "missing.msipkg.json")}\"").ExitCode);

    [Fact]
    public void Build_AProfileThatIsNotJson_Exits2()
        => Assert.Equal(2, Run($"build \"{Write("broken.msipkg.json", "{ this is not JSON")}\"").ExitCode);

    [Fact]
    public void Build_AnInvalidProfile_Exits1_AndListsEveryReason()
    {
        (int exitCode, string error) = Run($"build \"{Write("empty.msipkg.json", "{}")}\"");

        Assert.Equal(1, exitCode);
        Assert.Contains("appName: Required.", error);
        Assert.Contains("output.msiFilename: Required.", error);
    }

    [Fact]
    public void Internal_AnInvalidPackage_Exits1_AndWritesTheResult()
    {
        string result = Path.Combine(_root, "result.json");

        (int exitCode, _) = Run($"--request \"{Write("request.json", "{}")}\" --result \"{result}\"");

        Assert.Equal(1, exitCode);
        MsiBuildResult written = MsiPackageJson.DeserializeResult(File.ReadAllText(result));
        Assert.False(written.Success);
        Assert.Contains("appName: Required.", written.Errors);
    }

    [Fact]
    public void Internal_AnUnreadableRequest_Exits2_AndStillWritesTheReason()
    {
        string result = Path.Combine(_root, "result.json");

        (int exitCode, _) = Run($"--request \"{Write("request.json", "not JSON")}\" --result \"{result}\"");

        Assert.Equal(2, exitCode);
        Assert.NotEmpty(MsiPackageJson.DeserializeResult(File.ReadAllText(result)).Errors);
    }

    private string Write(string fileName, string content)
    {
        string path = Path.Combine(_root, fileName);
        File.WriteAllText(path, content);

        return path;
    }

    private static (int ExitCode, string Error) Run(string arguments)
    {
        using Process worker = Process.Start(new ProcessStartInfo(WorkerPath, arguments)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardError = true
        }) ?? throw new InvalidOperationException("The worker did not start.");

        string error = worker.StandardError.ReadToEnd();
        worker.WaitForExit();

        return (worker.ExitCode, error);
    }
}
