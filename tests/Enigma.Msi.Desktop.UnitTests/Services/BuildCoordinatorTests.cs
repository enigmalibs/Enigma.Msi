using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Enigma.Msi.Build;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Model;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Services;

/// <summary>
/// Covers a build from the pre-flight check to its outcome: what it hands back, what it logs, and that the
/// progress card always comes down.
/// </summary>
public sealed class BuildCoordinatorTests
{
    private readonly FakeBuildService _buildService = new();
    private readonly IBuildProgressService _buildProgress = Substitute.For<IBuildProgressService>();
    private readonly RecordingLogger<BuildCoordinator> _logger = new();
    private readonly ICommand _cancelCommand = Substitute.For<ICommand>();
    private readonly MsiPackage _package = TestPackages.CreateMinimalValid();

    [Fact]
    public async Task Build_Succeeding_ReturnsTheMsiPathAndLogsIt()
    {
        BuildCoordinator coordinator = CreateCoordinator();
        _buildService.Result = MsiBuildResult.Succeeded(@"C:\out\Widget.msi");

        BuildOutcome outcome = await BuildAsync(coordinator);

        Assert.Equal(BuildOutcomeKind.Succeeded, outcome.Kind);
        Assert.Equal(@"C:\out\Widget.msi", outcome.MsiPath);
        Assert.Empty(outcome.Problems);
        Assert.Same(_package, _buildService.LastPackage);
        Assert.Equal(@"Built C:\out\Widget.msi.", coordinator.Log[^1]);
        AssertLogged(LogLevel.Information, @"Built C:\out\Widget.msi.");
    }

    [Fact]
    public async Task Build_Failing_ReturnsAndLogsEveryReason()
    {
        BuildCoordinator coordinator = CreateCoordinator();
        _buildService.Result = MsiBuildResult.Failed(["wix said no", "and also this"]);

        BuildOutcome outcome = await BuildAsync(coordinator);

        Assert.Equal(BuildOutcomeKind.Failed, outcome.Kind);
        Assert.Null(outcome.MsiPath);
        Assert.Equal(["wix said no", "and also this"], outcome.Problems);
        Assert.Equal(["wix said no", "and also this"], coordinator.Log.TakeLast(2));
        Assert.Equal(LogLevel.Warning, Assert.Single(_logger.Entries).Level);
    }

    [Fact]
    public async Task Build_WithoutItsPrerequisites_NeverStartsTheWorker()
    {
        BuildCoordinator coordinator = CreateCoordinator();
        _buildService.Prerequisites = new MsiPrerequisites { Problems = ["no worker", "no wix"] };

        BuildOutcome outcome = await BuildAsync(coordinator);

        Assert.Equal(BuildOutcomeKind.EnvironmentNotReady, outcome.Kind);
        Assert.Equal(["no worker", "no wix"], outcome.Problems);
        Assert.Equal(["no worker", "no wix"], coordinator.Log);
        Assert.Equal(0, _buildService.BuildCount);
        AssertLogged(LogLevel.Warning, "Nothing was built: the environment is not ready. no worker, no wix");
    }

    [Fact]
    public async Task Build_Cancelled_IsAnOutcomeNotAnException()
    {
        BuildCoordinator coordinator = CreateCoordinator();
        _buildService.WaitForCancellation = true;
        using var cancellation = new CancellationTokenSource();

        Task<BuildOutcome> build = coordinator.BuildAsync(_package, _cancelCommand, cancellation.Token);
        await _buildService.BuildStarted.Task.WaitAsync(
            TimeSpan.FromSeconds(30),
            TestContext.Current.CancellationToken);
        await cancellation.CancelAsync();
        BuildOutcome outcome = await build;

        Assert.Equal(BuildOutcomeKind.Cancelled, outcome.Kind);
        Assert.Equal("Build cancelled.", coordinator.Log[^1]);
        AssertLogged(LogLevel.Information, $"The build of {_package.AppName} was cancelled.");
        _ = _buildProgress.Received().HideAsync();
    }

    [Fact]
    public async Task Build_ThatThrows_TakesTheProgressCardDownAndLetsTheErrorThrough()
    {
        BuildCoordinator coordinator = CreateCoordinator();
        _buildService.Failure = new InvalidOperationException("a defect");

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => BuildAsync(coordinator));

        Assert.Same(_buildService.Failure, exception);
        _ = _buildProgress.Received().HideAsync();
    }

    [Fact]
    public async Task Build_StreamsTheWorkersOutputIntoTheLogInOrder()
    {
        BuildCoordinator coordinator = CreateCoordinator();
        string[] lines = [.. Enumerable.Range(0, 500).Select(index => $"line {index}")];
        _buildService.LogLines = lines;

        await BuildAsync(coordinator);

        // Append-only: every line arrives once, in order, with the worker-path line ahead of them.
        Assert.Equal(lines, coordinator.Log.Where(line => line.StartsWith("line ", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task Build_FeedsEveryStreamedLineToTheProgressCard()
    {
        BuildCoordinator coordinator = CreateCoordinator();
        _buildService.LogLines = ["compiling", "linking", "done"];

        await BuildAsync(coordinator);

        // The card shows the latest line, so every line has to reach it — in the same post that appends it
        // to the log, which is what keeps the marshalling to one hop.
        _buildProgress.Received(1).ReportMessage("compiling");
        _buildProgress.Received(1).ReportMessage("linking");
        _buildProgress.Received(1).ReportMessage("done");
    }

    [Fact]
    public async Task Build_ShowsTheProgressCardAroundTheWork()
    {
        BuildCoordinator coordinator = CreateCoordinator();

        await BuildAsync(coordinator);

        Received.InOrder(() =>
        {
            _buildProgress.ShowAsync(_cancelCommand, Arg.Any<CancellationToken>());
            _buildProgress.HideAsync();
        });
    }

    private Task<BuildOutcome> BuildAsync(BuildCoordinator coordinator)
        => coordinator.BuildAsync(_package, _cancelCommand, TestContext.Current.CancellationToken);

    // One line per operation, and no other: the streamed output goes to the log pane, not to the log file.
    private void AssertLogged(LogLevel level, string message)
    {
        (LogLevel actualLevel, _, string actualMessage) = Assert.Single(_logger.Entries);
        Assert.Equal(level, actualLevel);
        Assert.Equal(message, actualMessage);
    }

    private BuildCoordinator CreateCoordinator()
        => new(_buildService, _buildProgress, new InlineUiDispatcher(), _logger);
}
