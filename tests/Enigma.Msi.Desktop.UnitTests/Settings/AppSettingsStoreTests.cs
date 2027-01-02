using System;
using System.IO;
using System.Linq;
using Enigma.Msi.Desktop.Settings;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Settings;

/// <summary>The settings file, and every way it can be useless: none may stop the app.</summary>
public sealed class AppSettingsStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(
        Path.GetTempPath(),
        "enigma-msi-desktop-tests",
        Guid.NewGuid().ToString("N"));

    private readonly RecordingLogger<AppSettingsStore> _logger = new();

    private string FilePath => Path.Combine(_directory, "Enigma.Msi", "settings.json");

    /// <inheritdoc />
    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, true);
        }
    }

    [Fact]
    public void AFirstRun_HasTheDefaults_AndLogsNothing()
    {
        Assert.Equal(new AppSettings(), Create().Load());
        Assert.Equal(AppTheme.System, new AppSettings().Theme);
        Assert.Empty(_logger.Entries);
    }

    [Theory]
    [InlineData(AppTheme.System)]
    [InlineData(AppTheme.Light)]
    [InlineData(AppTheme.Dark)]
    public void WhatIsSaved_IsLoaded(AppTheme theme)
    {
        var settings = new AppSettings { Theme = theme };

        Create().Save(settings);

        Assert.Equal(settings, Create().Load());
        Assert.Empty(_logger.Entries);
    }

    [Fact]
    public void TheFile_IsReadable_AndAlone()
    {
        AppSettingsStore store = Create();

        store.Save(new AppSettings { Theme = AppTheme.Light });
        store.Save(new AppSettings { Theme = AppTheme.Dark });

        string json = File.ReadAllText(FilePath);
        Assert.Contains("\"formatVersion\": 1", json, StringComparison.Ordinal);
        Assert.Contains("\"theme\": \"Dark\"", json, StringComparison.Ordinal);
        Assert.Equal([FilePath], Directory.GetFiles(Path.GetDirectoryName(FilePath)!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{ \"theme\": ")]
    [InlineData("{ \"theme\": \"Blue\" }")]
    [InlineData("{ \"theme\": 7 }")]
    [InlineData("{ \"formatVersion\": 2, \"theme\": \"Dark\" }")]
    public void AUselessFile_GivesTheDefaults_AndALogLine(string json)
    {
        Write(json);

        Assert.Equal(new AppSettings(), Create().Load());
        Assert.Equal(LogLevel.Warning, Assert.Single(_logger.Entries).Level);
    }

    [Theory]
    [InlineData("{ \"theme\": \"Dark\" }")]
    [InlineData("{ \"Theme\": \"dark\", \"somethingNew\": { \"a\": 1 } }")]
    public void AFileWithLessOrMore_IsRead(string json)
    {
        Write(json);

        Assert.Equal(new AppSettings { Theme = AppTheme.Dark }, Create().Load());
        Assert.Empty(_logger.Entries);
    }

    [Fact]
    public void AFileThatCannotBeWritten_IsOnlyLogged()
    {
        // A folder where the file should be: no platform can move a file over it.
        _ = Directory.CreateDirectory(FilePath);

        Create().Save(new AppSettings { Theme = AppTheme.Dark });

        Assert.Equal(LogLevel.Warning, Assert.Single(_logger.Entries).Level);
    }

    [Fact]
    public void TheAppsFile_IsInTheUsersConfiguration()
        => Assert.Equal(
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Enigma.Msi",
                "settings.json"),
            AppSettingsStore.DefaultPath);

    private AppSettingsStore Create() => new(FilePath, _logger);

    private void Write(string json)
    {
        _ = Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, json);
    }
}
