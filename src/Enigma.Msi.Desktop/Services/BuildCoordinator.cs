using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Enigma.Msi.Build;
using Enigma.Msi.Model;
using Microsoft.Extensions.Logging;

namespace Enigma.Msi.Desktop.Services;

/// <summary>Default <see cref="IBuildCoordinator"/>, over the library's build client.</summary>
public sealed class BuildCoordinator : IBuildCoordinator
{
    private readonly IMsiBuildService _buildService;
    private readonly IBuildProgressService _buildProgress;
    private readonly IUiDispatcher _uiDispatcher;
    private readonly ILogger<BuildCoordinator> _logger;

    /// <summary>Creates the coordinator.</summary>
    /// <param name="buildService">Runs the pre-flight check and the build.</param>
    /// <param name="buildProgress">Shows the modal build card while a build runs.</param>
    /// <param name="uiDispatcher">Marshals streamed log lines onto the UI thread.</param>
    /// <param name="logger">Records what failed.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public BuildCoordinator(
        IMsiBuildService buildService,
        IBuildProgressService buildProgress,
        IUiDispatcher uiDispatcher,
        ILogger<BuildCoordinator> logger)
    {
        _buildService = buildService ?? throw new ArgumentNullException(nameof(buildService));
        _buildProgress = buildProgress ?? throw new ArgumentNullException(nameof(buildProgress));
        _uiDispatcher = uiDispatcher ?? throw new ArgumentNullException(nameof(uiDispatcher));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public ObservableCollection<string> Log { get; } = [];

    /// <inheritdoc />
    public async Task<BuildOutcome> BuildAsync(
        MsiPackage package,
        ICommand cancelCommand,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Up before the pre-flight check, so even the fast failures are shown as "something is
            // happening" rather than as a window that ignored the button.
            await _buildProgress.ShowAsync(cancelCommand, cancellationToken);

            return await RunAsync(package, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            Append("Build cancelled.");
            _logger.LogInformation("The build of {AppName} was cancelled.", package.AppName);
            return new BuildOutcome(BuildOutcomeKind.Cancelled, null, []);
        }
        finally
        {
            // On every path, an unexpected exception included: the overlay is modal, so leaving it up would
            // lock the window.
            await _buildProgress.HideAsync();
        }
    }

    private async Task<BuildOutcome> RunAsync(MsiPackage package, CancellationToken cancellationToken)
    {
        MsiPrerequisites prerequisites = await _buildService.CheckPrerequisitesAsync(cancellationToken);

        if (!prerequisites.IsSatisfied)
        {
            foreach (string problem in prerequisites.Problems)
            {
                Append(problem);
            }

            _logger.LogWarning("Nothing was built: the environment is not ready. {Problems}", prerequisites.Problems);
            return new BuildOutcome(BuildOutcomeKind.EnvironmentNotReady, null, prerequisites.Problems);
        }

        Append($"Building with worker {prerequisites.WorkerPath}.");

        MsiBuildResult result = await _buildService.BuildAsync(package, new LogSink(Append), cancellationToken);

        if (result.Success)
        {
            Append($"Built {result.MsiPath}.");
            _logger.LogInformation("Built {MsiPath}.", result.MsiPath);
            return new BuildOutcome(BuildOutcomeKind.Succeeded, result.MsiPath, []);
        }

        foreach (string error in result.Errors)
        {
            Append(error);
        }

        _logger.LogWarning("The build failed with {ErrorCount} error(s).", result.Errors.Count);
        return new BuildOutcome(BuildOutcomeKind.Failed, null, result.Errors);
    }

    // One post for both consumers: the log pane and the overlay's message line are the same line arriving
    // from the worker's reader thread, so they ride the same marshalling rather than each paying for it.
    private void Append(string line)
        => _uiDispatcher.Post(() =>
        {
            Log.Add(line);
            _buildProgress.ReportMessage(line);
        });

    /// <summary>
    /// Hands each streamed worker line straight to <see cref="Append"/>. Deliberately not
    /// <see cref="Progress{T}"/>: that type posts to the synchronization context captured at
    /// construction, which makes the hand-off asynchronous even when the caller is already on the UI
    /// thread — untestable without a dispatcher, and needless when <see cref="IUiDispatcher"/> already
    /// owns the marshalling decision.
    /// </summary>
    private sealed class LogSink : IProgress<string>
    {
        private readonly Action<string> _append;

        public LogSink(Action<string> append) => _append = append;

        public void Report(string value) => _append(value);
    }
}
