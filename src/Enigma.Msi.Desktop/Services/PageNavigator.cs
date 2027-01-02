using System;
using Avalonia.Controls;
using Enigma.Avalonia.Desktop.Controls.Navigation;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Icons.Avalonia;
using Enigma.Icons.Phosphor;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;

namespace Enigma.Msi.Desktop.Services;

/// <summary>
/// Default <see cref="IPageNavigator"/>, over the control library's navigation service: it gives the service the
/// entries of the navigation bar and creates their pages.
/// </summary>
/// <remarks>
/// A page is created when it is first shown, and kept: the form comes back with its sections, its scroll
/// position and its log as they were.
/// </remarks>
public sealed class PageNavigator : IPageNavigator
{
    private readonly INavigationService _navigation;
    private readonly IServiceProvider _services;
    private readonly NavigationItem _package;
    private readonly NavigationItem _settings;

    /// <summary>Creates the navigator and fills the navigation bar. Shows no page yet.</summary>
    /// <param name="navigation">The service the window's navigation bar follows.</param>
    /// <param name="services">Holds the pages and their ViewModels.</param>
    /// <param name="reporter">Reports a page that could not be shown.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public PageNavigator(INavigationService navigation, IServiceProvider services, IUnhandledErrorReporter reporter)
    {
        _navigation = navigation ?? throw new ArgumentNullException(nameof(navigation));
        _services = services ?? throw new ArgumentNullException(nameof(services));
        ArgumentNullException.ThrowIfNull(reporter);

        _package = CreateItem("Package", PhosphorIcon.Package, typeof(PackagePage), typeof(PackagePageViewModel));
        _settings = CreateItem("Settings", PhosphorIcon.Gear, typeof(SettingsPage), typeof(SettingsPageViewModel));

        // The navigation service throws nothing. Without this, a page that fails would be an empty window.
        _navigation.NavigationFailed += (_, e) => reporter.Report(e.Exception, UnhandledErrorSource.Navigation);
        _navigation.PageFactory = CreatePage;
        _navigation.Items.Add(_package);
        _navigation.FooterItems.Add(_settings);
    }

    /// <inheritdoc />
    public void ShowPackage() => _navigation.SelectedItem = _package;

    /// <inheritdoc />
    public void ShowSettings() => _navigation.SelectedItem = _settings;

    private static NavigationItem CreateItem(string header, PhosphorIcon icon, Type page, Type viewModel) => new()
    {
        Header = header,
        IconData = PhosphorIconSet.Instance.GetGlyph(icon, PhosphorWeight.Regular).ToGeometry(),
        PageType = page,
        PageViewModelType = viewModel
    };

    // The container keeps both as singletons, which is what keeps a page.
    private Control CreatePage(NavigationItem item)
    {
        var page = (Control)_services.GetRequiredService(item.PageType);
        page.DataContext = _services.GetRequiredService(item.PageViewModelType);

        return page;
    }
}
