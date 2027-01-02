using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.Settings;
using Enigma.Msi.Desktop.ViewModels;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.ViewModels;

/// <summary>The settings page, without its markup.</summary>
public sealed class SettingsPageViewModelTests
{
    private readonly IThemeService _theme = Substitute.For<IThemeService>();
    private readonly IMainWindowDialogs _dialogs = Substitute.For<IMainWindowDialogs>();

    [Fact]
    public void ThePage_ShowsTheStoredTheme_AndPaintsNothing()
    {
        var store = new InMemorySettingsStore(new AppSettings { Theme = AppTheme.Dark });
        SettingsPageViewModel viewModel = Create(store);

        Assert.Equal("Dark", viewModel.SelectedTheme?.Label);
        Assert.Empty(store.Saved);
        _theme.DidNotReceiveWithAnyArgs().Apply(default);
    }

    [Theory]
    [InlineData("Light", AppTheme.Light)]
    [InlineData("Dark", AppTheme.Dark)]
    public void AChosenTheme_IsPaintedAndStored(string label, AppTheme theme)
    {
        var store = new InMemorySettingsStore();
        SettingsPageViewModel viewModel = Create(store);
        List<string?> told = [];
        viewModel.PropertyChanged += (_, e) => told.Add(e.PropertyName);

        viewModel.SelectedTheme = viewModel.Themes.Single(option => option.Label == label);

        _theme.Received(1).Apply(theme);
        Assert.Equal(theme, Assert.Single(store.Saved).Theme);
        Assert.Equal(theme, viewModel.SelectedTheme.Value);
        Assert.Contains(nameof(viewModel.SelectedTheme), told);
    }

    [Fact]
    public void ASelectorWithoutASelection_ChoosesNothing()
    {
        var store = new InMemorySettingsStore(new AppSettings { Theme = AppTheme.Dark });
        SettingsPageViewModel viewModel = Create(store);

        viewModel.SelectedTheme = null;

        Assert.Equal(AppTheme.Dark, viewModel.SelectedTheme?.Value);
        Assert.Empty(store.Saved);
    }

    // The opposite of what is on screen, whatever was chosen: following the system shows one of the two as well.
    [Theory]
    [InlineData(AppTheme.System, false, AppTheme.Dark)]
    [InlineData(AppTheme.System, true, AppTheme.Light)]
    [InlineData(AppTheme.Light, false, AppTheme.Dark)]
    [InlineData(AppTheme.Dark, true, AppTheme.Light)]
    public void TheSwitch_BringsTheOtherTheme(AppTheme stored, bool dark, AppTheme expected)
    {
        var store = new InMemorySettingsStore(new AppSettings { Theme = stored });
        _ = _theme.IsDark.Returns(dark);
        SettingsPageViewModel viewModel = Create(store);

        viewModel.SwitchThemeCommand.Execute(null);

        _theme.Received(1).Apply(expected);
        Assert.Equal(expected, Assert.Single(store.Saved).Theme);
        Assert.Equal(expected, viewModel.SelectedTheme?.Value);
    }

    [Fact]
    public void TheThemeOnScreen_IsFollowed()
    {
        SettingsPageViewModel viewModel = Create(new InMemorySettingsStore());
        List<string?> told = [];
        viewModel.PropertyChanged += (_, e) => told.Add(e.PropertyName);
        Assert.False(viewModel.IsDarkTheme);
        Assert.Equal("Switch to the dark theme", viewModel.SwitchThemeText);

        _ = _theme.IsDark.Returns(true);
        _theme.Changed += Raise.Event();

        Assert.True(viewModel.IsDarkTheme);
        Assert.Equal("Switch to the light theme", viewModel.SwitchThemeText);
        Assert.Equal([nameof(viewModel.IsDarkTheme), nameof(viewModel.SwitchThemeText)], told);
    }

    [Fact]
    public async Task About_NamesTheApp_AndOpensTheDialog()
    {
        SettingsPageViewModel viewModel = Create(new InMemorySettingsStore());
        Assert.Equal($"Enigma.Msi {AppInfo.Version}", viewModel.About);

        await viewModel.ShowAboutCommand.ExecuteAsync(null);

        _ = _dialogs.Received(1).ShowAboutAsync();
    }

    private SettingsPageViewModel Create(InMemorySettingsStore store)
        => new(new CurrentSettings(store), _theme, _dialogs);
}
