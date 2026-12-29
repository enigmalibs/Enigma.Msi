using System;
using System.IO;
using System.Linq;
using Enigma.Msi.Build;
using Enigma.Msi.Model;
using Enigma.Msi.Validation;
using Xunit;

namespace Enigma.Msi.Worker.UnitTests;

/// <summary>
/// Covers the runner's validation gate, and what it makes of a build that fails and of a defect of its own.
/// The build itself is not exercised here: it needs Windows and the <c>wix</c> CLI, so a real MSI build
/// stays a manual acceptance step.
/// </summary>
public sealed class MsiBuildRunnerTests : IDisposable
{
    private readonly string _releaseDirectory = Path.Combine(
        Path.GetTempPath(),
        "enigma-msi-runner-" + Guid.NewGuid().ToString("N"));

    private readonly StringWriter _error = new();

    public MsiBuildRunnerTests()
    {
        Directory.CreateDirectory(_releaseDirectory);
        File.WriteAllText(Path.Combine(_releaseDirectory, "Widget.exe"), string.Empty);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _error.Dispose();
        Directory.Delete(_releaseDirectory, recursive: true);
    }

    [Fact]
    public void Run_ReturnsThePathOfTheMsi()
    {
        MsiBuildResult result = MsiBuildRunner.Run(CreateBuildable(), _ => () => "Widget.msi", _error);

        Assert.True(result.Success);
        Assert.Equal("Widget.msi", result.MsiPath);
        Assert.Empty(_error.ToString());
    }

    [Fact]
    public void Run_WhenTheBuildThrows_ReturnsEveryMessageAndWritesTheStackToTheLog()
    {
        MsiBuildResult result = MsiBuildRunner.Run(CreateBuildable(), _ => FailToBuild, _error);

        Assert.False(result.Success);
        Assert.Equal(["InvalidOperationException: The build failed.", "IOException: wix.exe is gone."], result.Errors);
        Assert.Contains(nameof(FailToBuild), _error.ToString());
    }

    [Fact]
    public void Run_WhenTheTranslationThrows_LetsTheDefectThrough()
    {
        var defect = new InvalidOperationException("a defect");

        InvalidOperationException thrown = Assert.Throws<InvalidOperationException>(
            () => MsiBuildRunner.Run(CreateBuildable(), _ => throw defect, _error));

        Assert.Same(defect, thrown);
    }

    [Fact]
    public void Run_RejectsNull()
        => Assert.Throws<ArgumentNullException>(() => MsiBuildRunner.Run(null!));

    [Fact]
    public void Run_ReportsEveryValidationViolationWithoutBuilding()
    {
        // An untouched package violates every required-member rule at once.
        var package = new MsiPackage();

        MsiBuildResult result = MsiBuildRunner.Run(package);

        Assert.False(result.Success);
        Assert.Null(result.MsiPath);
        Assert.True(result.Errors.Count > 1, "the runner must aggregate violations, not stop at the first");
    }

    [Fact]
    public void Run_ReportsViolationsInTheValidatorsPathAndMessageForm()
    {
        var package = new MsiPackage();
        MsiValidationResult expected = new MsiPackageValidator().ValidateAll(package);

        MsiBuildResult result = MsiBuildRunner.Run(package);

        Assert.Equal(expected.Errors.Select(error => error.ToString()), result.Errors);
    }

    [Fact]
    public void Run_AppliesTheEnvironmentRulesToo()
    {
        // Everything the in-memory rules check is present; only the release folder is missing from disk,
        // which is exactly what the worker must catch before handing the package to WixSharp.
        MsiPackage package = TestPackages.CreateMinimal();

        MsiBuildResult result = MsiBuildRunner.Run(package);

        Assert.False(result.Success);
        Assert.Contains(result.Errors, error => error.StartsWith("install.releasePath:", StringComparison.Ordinal));
    }

    private static string FailToBuild()
        => throw new InvalidOperationException("The build failed.", new IOException("wix.exe is gone."));

    // Minimal, over folders that exist: what gets past the validation gate.
    private MsiPackage CreateBuildable()
    {
        MsiPackage package = TestPackages.CreateMinimal();
        package.Install.ReleasePath = _releaseDirectory;
        package.Output.OutputPath = _releaseDirectory;

        return package;
    }
}
