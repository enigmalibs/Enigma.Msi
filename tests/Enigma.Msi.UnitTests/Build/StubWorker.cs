using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Enigma.Msi.UnitTests.Build;

/// <summary>
/// Access to the stub worker executable the build-client tests drive, plus the small helpers they all
/// need in order to work with a real child process.
/// </summary>
/// <remarks>
/// The stub is a project of its own (<c>tests/Enigma.Msi.StubWorker</c>), copied next to the test output
/// by <c>build/CopyWorkerOutput.targets</c> — the same target that will place the real worker beside the
/// Desktop app. Testing the build client against a real process is deliberate: process startup, stream
/// pumping, exit codes and killing a process tree are precisely the parts an abstraction over
/// <see cref="Process"/> would have mocked away.
/// </remarks>
internal static class StubWorker
{
    // The build names an executable per platform: only Windows gives it an extension.
    private static readonly string ExecutableName =
        OperatingSystem.IsWindows() ? "Enigma.Msi.StubWorker.exe" : "Enigma.Msi.StubWorker";

    // Generous: a loaded machine may take seconds, and a passing test never waits for it.
    private static readonly TimeSpan ExitLimit = TimeSpan.FromSeconds(30);

    private static readonly string StubDirectory = Path.Combine(AppContext.BaseDirectory, "stub-worker");

    /// <summary>Full path of the stub worker executable.</summary>
    public static string ExecutablePath { get; } = Path.Combine(StubDirectory, ExecutableName);

    /// <summary>A path where no executable lives, for the worker-not-found paths.</summary>
    public static string MissingExecutablePath { get; } = Path.Combine(
        Path.GetTempPath(),
        "enigma-msi-no-such-worker-" + Guid.NewGuid().ToString("N"),
        "Enigma.Msi.Worker.exe");

    /// <summary>
    /// Copies the stub into <paramref name="directory"/> with a directive of its own, to stand in for a
    /// WiX CLI that misbehaves: <c>--version</c> carries no path the stub could read a directive from, so
    /// it looks beside its own executable.
    /// </summary>
    /// <returns>The copy's executable.</returns>
    public static string CreateWixTool(string directory, string directive)
    {
        Directory.CreateDirectory(directory);

        foreach (string file in Directory.GetFiles(StubDirectory))
        {
            File.Copy(file, Path.Combine(directory, Path.GetFileName(file)));
        }

        File.WriteAllText(Path.Combine(directory, "stub.directive"), directive);

        return Path.Combine(directory, ExecutableName);
    }

    /// <summary>
    /// Reads the value the stub announced for <paramref name="prefix"/> (e.g. <c>stub: pid=</c>).
    /// </summary>
    public static string ValueOf(IReadOnlyList<string> log, string prefix)
    {
        string line = Assert.Single(log, l => l.StartsWith(prefix, StringComparison.Ordinal));

        return line.Substring(prefix.Length);
    }

    /// <summary>Reads a process id the stub announced.</summary>
    public static int ProcessIdOf(IReadOnlyList<string> log, string prefix)
        => int.Parse(ValueOf(log, prefix), CultureInfo.InvariantCulture);

    /// <summary>
    /// Waits for a process to disappear. Killing is asynchronous — <see cref="Process.Kill(bool)"/>
    /// returns before the system has finished tearing the tree down — so the assertion waits for the exit
    /// rather than sampling once and flaking.
    /// </summary>
    public static async Task AssertExitedAsync(int processId)
    {
        CancellationToken testCancelled = TestContext.Current.CancellationToken;
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(testCancelled);
        limit.CancelAfter(ExitLimit);

        try
        {
            using Process process = Process.GetProcessById(processId);

            await process.WaitForExitAsync(limit.Token).ConfigureAwait(false);
        }
        catch (ArgumentException)
        {
            // No process carries that id any more: it exited and was reaped.
        }
        catch (OperationCanceledException) when (!testCancelled.IsCancellationRequested)
        {
            Assert.Fail($"Process {processId} was still running {ExitLimit.TotalSeconds:F0} seconds after the build was cancelled.");
        }
    }

    /// <summary>Terminates a process if it is still running — cleanup after a test that went wrong.</summary>
    public static void KillIfRunning(int processId)
    {
        try
        {
            using Process process = Process.GetProcessById(processId);

            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            // Already gone, which is the state we wanted it in.
        }
    }

    /// <summary>
    /// Collects the build log, and optionally signals as each line arrives so a test can act the moment
    /// the worker reaches a known point.
    /// </summary>
    /// <remarks>
    /// Deliberately not <see cref="Progress{T}"/>: that posts through the synchronization context, so a
    /// test would be racing the thread pool to cancel a build at the right moment. This one reports
    /// straight through, on the thread the build client calls it from.
    /// </remarks>
    public sealed class Log : IProgress<string>
    {
        private readonly ConcurrentQueue<string> _lines = new();
        private readonly Action<string>? _onLine;

        public Log(Action<string>? onLine = null) => _onLine = onLine;

        /// <summary>Every line reported so far, in arrival order.</summary>
        public IReadOnlyList<string> Lines => _lines.ToArray();

        public void Report(string value)
        {
            _lines.Enqueue(value);
            _onLine?.Invoke(value);
        }
    }
}
