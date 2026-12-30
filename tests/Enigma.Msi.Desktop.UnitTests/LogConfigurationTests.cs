using System;
using System.IO;
using NLog;
using NLog.Config;
using NLog.Targets;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests;

/// <summary>
/// Covers the shipped <c>NLog.config</c>: where the log goes and how large it can grow. NLog drops what it
/// cannot write without a word, so a wrong path is invisible until the log is needed.
/// </summary>
public sealed class LogConfigurationTests : IDisposable
{
    private readonly LogFactory _factory = new();
    private readonly FileTarget _target;

    public LogConfigurationTests()
    {
        var configuration = new XmlLoggingConfiguration(
            Path.Combine(AppContext.BaseDirectory, "NLog.config"),
            _factory);

        _target = Assert.IsType<FileTarget>(Assert.Single(configuration.AllTargets));
    }

    /// <inheritdoc />
    public void Dispose() => _factory.Dispose();

    [Fact]
    public void FileTarget_WritesUnderTheUsersLocalApplicationData()
    {
        string path = Path.GetFullPath(_target.FileName.Render(LogEventInfo.CreateNullEvent()));

        Assert.Equal(
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Enigma.Msi",
                "logs",
                "Enigma.Msi.Desktop.log"),
            path);
    }

    [Fact]
    public void FileTarget_BoundsWhatItKeeps()
    {
        Assert.Equal(5 * 1024 * 1024, _target.ArchiveAboveSize);
        Assert.Equal(5, _target.MaxArchiveFiles);
    }
}
