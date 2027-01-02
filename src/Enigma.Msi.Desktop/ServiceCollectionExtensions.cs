using System;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Msi.Build;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.Settings;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Desktop.Views;
using Enigma.Msi.Validation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Enigma.Msi.Desktop;

/// <summary>
/// The app's composition, split by origin: the control library's services, the MSI library's, and this
/// app's own views and ViewModels.
/// </summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers the Enigma.Avalonia.Desktop services this app uses, as singletons — the lifetime
        /// they require, since three of them own a host control registered once at startup.
        /// </summary>
        public void AddEnigmaAvaloniaServices()
        {
            _ = services.AddSingleton<IFileDialogService, FileDialogService>();
            _ = services.AddSingleton<IFolderDialogService, FolderDialogService>();
            _ = services.AddSingleton<IContentDialogService, ContentDialogService>();
            _ = services.AddSingleton<IInfoBarService, InfoBarService>();
            _ = services.AddSingleton<IOverlayService, OverlayService>();
            _ = services.AddSingleton<INavigationService, NavigationService>();
        }

        /// <summary>
        /// Registers the MSI library's services, this app's thin seams over the UI framework, the main
        /// window's collaborators, the settings, and the unhandled-error safety net.
        /// </summary>
        /// <remarks>
        /// The library ships no <c>AddEnigmaMsi()</c> extension of its own — registration is the
        /// consumer's choice — so the wiring lives here. <c>MsiBuildService</c>'s default options are
        /// what this app wants: the worker sits in <c>worker/</c> beside the executable, which is
        /// exactly where <c>build/CopyWorkerOutput.targets</c> puts it.
        /// </remarks>
        public void AddMsiServices()
        {
            _ = services.AddSingleton<IMsiPackageValidator, MsiPackageValidator>();
            _ = services.AddSingleton<IMsiBuildService>(
                provider => new MsiBuildService(validator: provider.GetRequiredService<IMsiPackageValidator>()));
            _ = services.AddSingleton<IPathPickerService, PathPickerService>();
            _ = services.AddSingleton<IUiDispatcher, UiDispatcher>();
            _ = services.AddSingleton<IBuildProgressService, BuildProgressService>();
            _ = services.AddSingleton<IAboutDialogService, AboutDialogService>();
            _ = services.AddSingleton<IQuickStartDialogService, QuickStartDialogService>();
            _ = services.AddSingleton<IMainWindowDialogs, MainWindowDialogs>();
            _ = services.AddSingleton<IProfileStore, ProfileStore>();
            _ = services.AddSingleton<IBuildCoordinator, BuildCoordinator>();
            _ = services.AddSingleton<IAppSettingsStore>(provider => new AppSettingsStore(
                AppSettingsStore.DefaultPath,
                provider.GetRequiredService<ILogger<AppSettingsStore>>()));
            _ = services.AddSingleton<CurrentSettings>();
            _ = services.AddSingleton<IThemeService, ThemeService>();
            _ = services.AddSingleton<IPageNavigator, PageNavigator>();
            _ = services.AddSingleton(TimeProvider.System);
            _ = services.AddSingleton<IUnhandledErrorDialogService, UnhandledErrorDialogService>();
            _ = services.AddSingleton<IUnhandledErrorReporter, UnhandledErrorReporter>();
        }

        /// <summary>Registers the window, its pages, their ViewModels and those of the dialogs.</summary>
        /// <remarks>
        /// The pages are singletons, so that each comes back as it was left. The quick-start form is
        /// transient: it is shown <em>repeatedly</em>, and a shared instance would open the second run on the
        /// first run's answers — which is why its service takes a factory rather than the ViewModel itself.
        /// </remarks>
        public void AddViewsAndViewModels()
        {
            _ = services.AddSingleton<MainWindow>();
            _ = services.AddSingleton<MainWindowViewModel>();
            _ = services.AddSingleton<PackagePage>();
            _ = services.AddSingleton<PackagePageViewModel>();
            _ = services.AddSingleton<SettingsPage>();
            _ = services.AddSingleton<SettingsPageViewModel>();
            _ = services.AddSingleton<PackageEditorViewModel>();
            _ = services.AddTransient<QuickStartViewModel>();
            _ = services.AddSingleton<Func<QuickStartViewModel>>(
                provider => provider.GetRequiredService<QuickStartViewModel>);
        }
    }
}
