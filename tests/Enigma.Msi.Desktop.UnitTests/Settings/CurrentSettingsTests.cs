using System.Collections.Generic;
using Enigma.Msi.Desktop.Settings;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Settings;

/// <summary>The settings in use.</summary>
public sealed class CurrentSettingsTests
{
    [Fact]
    public void TheyStart_WithWhatIsStored()
        => Assert.Equal(
            AppTheme.Dark,
            new CurrentSettings(new InMemorySettingsStore(new AppSettings { Theme = AppTheme.Dark })).Value.Theme);

    [Fact]
    public void AChange_IsStoredAndTold()
    {
        var store = new InMemorySettingsStore();
        var settings = new CurrentSettings(store);
        List<string?> told = [];
        settings.PropertyChanged += (_, e) => told.Add(e.PropertyName);

        settings.Change(present => present with { Theme = AppTheme.Light });

        Assert.Equal(AppTheme.Light, settings.Value.Theme);
        Assert.Equal([settings.Value], store.Saved);
        Assert.Equal([nameof(CurrentSettings.Value)], told);
    }

    [Fact]
    public void AChangeToTheSame_IsNeither()
    {
        var store = new InMemorySettingsStore();
        var settings = new CurrentSettings(store);
        settings.PropertyChanged += (_, _) => Assert.Fail("Nothing changed.");

        settings.Change(present => present with { Theme = AppTheme.System });

        Assert.Empty(store.Saved);
    }
}
