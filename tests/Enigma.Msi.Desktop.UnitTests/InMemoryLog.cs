using System;
using System.Collections.Generic;
using System.Linq;
using Enigma.Msi.Desktop.UnitTests;
using NLog;
using NLog.Config;
using NLog.Targets;
using Xunit;

[assembly: AssemblyFixture(typeof(InMemoryLog))]

namespace Enigma.Msi.Desktop.UnitTests;

/// <summary>
/// NLog for the whole test process, in memory. The app's own <c>NLog.config</c> lies beside the tests, and
/// the first test to log through <see cref="LogManager"/> would load it and write to the user's real log.
/// </summary>
public sealed class InMemoryLog : IDisposable
{
    private readonly MemoryTarget _target = new("memory")
    {
        Layout = "${level}|${message}|${exception:format=toString}"
    };

    public InMemoryLog()
    {
        var configuration = new LoggingConfiguration();
        configuration.AddRuleForAllLevels(_target);
        LogManager.Configuration = configuration;
    }

    /// <summary>The lines written so far that contain <paramref name="text"/>.</summary>
    /// <param name="text">What to look for: other tests write to the same log.</param>
    /// <returns>The lines, oldest first.</returns>
    public IReadOnlyList<string> LinesWith(string text)
        => [.. _target.Logs.Where(line => line.Contains(text, StringComparison.Ordinal))];

    /// <inheritdoc />
    public void Dispose() => LogManager.Configuration = null;
}
