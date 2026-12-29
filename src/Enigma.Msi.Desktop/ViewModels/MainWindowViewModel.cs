using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enigma.Avalonia.Desktop.Controls.InfoBar;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Model;
using Enigma.Msi.Validation;
using Microsoft.Extensions.Logging;

namespace Enigma.Msi.Desktop.ViewModels;

/// <summary>
/// The window: the file commands around the form, and the validate/build/cancel cycle. It holds the state and
/// decides; reading files, running a build and showing dialogs are its collaborators' work.
/// </summary>
public sealed partial class MainWindowViewModel : ObservableObject
{
    /// <summary>Extension of a saved package profile, including the leading dot.</summary>
    public const string ProfileExtension = ".msipkg.json";

    private readonly IMsiPackageValidator _validator;
    private readonly IProfileStore _profileStore;
    private readonly IBuildCoordinator _buildCoordinator;
    private readonly IPathPickerService _pathPicker;
    private readonly IMainWindowDialogs _dialogs;
    private readonly ILogger<MainWindowViewModel> _logger;

    private CancellationTokenSource? _buildCancellation;
    private bool _startupQuickStartOffered;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Title))]
    private string? _currentFilePath;

    [ObservableProperty]
    private string _statusMessage = "Ready.";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(BuildCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelBuildCommand))]
    private bool _isBuilding;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(NewCommand))]
    [NotifyCanExecuteChangedFor(nameof(OpenCommand))]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    [NotifyCanExecuteChangedFor(nameof(SaveAsCommand))]
    [NotifyCanExecuteChangedFor(nameof(QuickStartCommand))]
    private bool _isFileBusy;

    /// <summary>Creates the window's ViewModel.</summary>
    /// <param name="package">The form this window edits.</param>
    /// <param name="validator">Checks the package before a build, and on demand.</param>
    /// <param name="profileStore">Reads and writes profiles.</param>
    /// <param name="buildCoordinator">Runs a build and owns its log.</param>
    /// <param name="pathPicker">Answers the open/save file questions.</param>
    /// <param name="dialogs">Shows the window's dialogs and notifications.</param>
    /// <param name="logger">Records what the user did and what failed.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public MainWindowViewModel(
        PackageEditorViewModel package,
        IMsiPackageValidator validator,
        IProfileStore profileStore,
        IBuildCoordinator buildCoordinator,
        IPathPickerService pathPicker,
        IMainWindowDialogs dialogs,
        ILogger<MainWindowViewModel> logger)
    {
        Package = package ?? throw new ArgumentNullException(nameof(package));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _profileStore = profileStore ?? throw new ArgumentNullException(nameof(profileStore));
        _buildCoordinator = buildCoordinator ?? throw new ArgumentNullException(nameof(buildCoordinator));
        _pathPicker = pathPicker ?? throw new ArgumentNullException(nameof(pathPicker));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        ValidationErrors.CollectionChanged += (_, _) => OnPropertyChanged(nameof(HasValidationErrors));

        // As-you-type gating: only the in-memory rules, never the disk ones — that separation is
        // exactly what IMsiPackageValidator's two methods exist for.
        Package.Changed += (_, _) =>
        {
            OnPropertyChanged(nameof(IsPackageValid));
            BuildCommand.NotifyCanExecuteChanged();
        };
    }

    /// <summary>The form holding the package being edited.</summary>
    public PackageEditorViewModel Package { get; }

    /// <summary>The build log, one line per entry.</summary>
    public ObservableCollection<string> BuildLog => _buildCoordinator.Log;

    /// <summary>
    /// Everything wrong with the package as of the last validate or build attempt — input errors
    /// first, then the validator's, each with its member path.
    /// </summary>
    public ObservableCollection<MsiValidationError> ValidationErrors { get; } = [];

    /// <summary>Whether the last validate or build attempt found anything to report.</summary>
    public bool HasValidationErrors => ValidationErrors.Count > 0;

    /// <summary>
    /// Whether the package passes the in-memory rules — what gates <c>BuildCommand</c>. Deliberately
    /// not the environment rules: those touch the disk, so running them on every keystroke would make
    /// typing a path hit the file system. They run when a build actually starts.
    /// </summary>
    public bool IsPackageValid
        => Package.GetInputErrors().Count == 0 && _validator.Validate(Package.ToPackage()).IsValid;

    /// <summary>The window title, showing the open profile.</summary>
    public string Title => CurrentFilePath is null
        ? "Enigma.Msi — new package"
        : $"Enigma.Msi — {Path.GetFileName(CurrentFilePath)}";

    /// <summary>Starts a new, empty package. Discards whatever is in the form.</summary>
    [RelayCommand(CanExecute = nameof(CanReplacePackage))]
    private void New()
    {
        Package.Reset();
        ValidationErrors.Clear();
        BuildLog.Clear();
        CurrentFilePath = null;
        StatusMessage = "New package.";
    }

    /// <summary>Opens a <c>.msipkg.json</c> profile into the form.</summary>
    [RelayCommand(CanExecute = nameof(CanReplacePackage))]
    private async Task OpenAsync()
    {
        if (await _pathPicker.PickProfileToOpenAsync().ConfigureAwait(true) is not { } path)
        {
            return;
        }

        IsFileBusy = true;

        try
        {
            // Loaded in full before the form is touched: a load that failed half-way would leave a mix of two
            // packages under the path of the first, and the next save would write it there.
            Package.LoadFrom(await _profileStore.LoadAsync(path));
            ValidationErrors.Clear();
            CurrentFilePath = path;
            StatusMessage = $"Opened {Path.GetFileName(path)}.";
            _logger.LogInformation("Opened the profile {Path}.", path);
        }
        catch (Exception exception) when (exception is IOException
                                              or UnauthorizedAccessException
                                              or JsonException)
        {
            _logger.LogError(exception, "Could not open the profile {Path}.", path);
            await ReportFileFailureAsync("Could not open the profile", path, exception).ConfigureAwait(true);
        }
        finally
        {
            IsFileBusy = false;
        }
    }

    /// <summary>Saves to the open profile, asking for a path the first time.</summary>
    [RelayCommand(CanExecute = nameof(CanReplacePackage))]
    private async Task SaveAsync()
    {
        if (CurrentFilePath is not { } path)
        {
            await SaveAsAsync().ConfigureAwait(true);
            return;
        }

        await WriteProfileAsync(path).ConfigureAwait(true);
    }

    /// <summary>Saves to a profile path the user chooses.</summary>
    [RelayCommand(CanExecute = nameof(CanReplacePackage))]
    private async Task SaveAsAsync()
    {
        if (await _pathPicker.PickProfileToSaveAsync(SuggestedFileName()).ConfigureAwait(true) is not { } path)
        {
            return;
        }

        await WriteProfileAsync(path).ConfigureAwait(true);
    }

    /// <summary>Reports every problem with the package, without touching the worker.</summary>
    [RelayCommand]
    private void Validate()
    {
        int count = RefreshValidationErrors();

        if (count == 0)
        {
            StatusMessage = "The package is valid.";
            _dialogs.Notify("Valid", "The package passed every check.", InfoBarSeverity.Success);
            return;
        }

        StatusMessage = FormatProblemCount(count);
        _dialogs.Notify("Not valid", FormatProblemCount(count), InfoBarSeverity.Error);
    }

    /// <summary>Validates, runs the pre-flight check, then builds the MSI through the worker.</summary>
    [RelayCommand(CanExecute = nameof(CanBuild))]
    private async Task BuildAsync()
    {
        int problems = RefreshValidationErrors();

        if (problems > 0)
        {
            StatusMessage = FormatProblemCount(problems);
            _dialogs.Notify(
                "Cannot build",
                $"{FormatProblemCount(problems)} Fix them and try again.",
                InfoBarSeverity.Error);
            return;
        }

        BuildOutcome outcome;

        _buildCancellation = new CancellationTokenSource();
        IsBuilding = true;
        StatusMessage = "Building…";

        try
        {
            outcome = await _buildCoordinator
                .BuildAsync(Package.ToPackage(), CancelBuildCommand, _buildCancellation.Token)
                .ConfigureAwait(true);
        }
        catch
        {
            // Not an outcome but a defect: the unhandled-error dialog reports it. The status line must not go
            // on saying that a build is running.
            StatusMessage = "The build failed.";
            throw;
        }
        finally
        {
            IsBuilding = false;
            _buildCancellation.Dispose();
            _buildCancellation = null;
        }

        // Last, when the progress card is down and the window is back in its idle state: no outcome is read
        // through the dimming, and Build is live again whatever the user does with the notification.
        ReportOutcome(outcome);
    }

    /// <summary>Cancels the running build, killing the worker and its children.</summary>
    [RelayCommand(CanExecute = nameof(CanCancelBuild))]
    private void CancelBuild()
    {
        StatusMessage = "Cancelling…";
        _buildCancellation?.Cancel();
    }

    /// <summary>Empties the build log.</summary>
    [RelayCommand]
    private void ClearLog() => BuildLog.Clear();

    /// <summary>Shows the About dialog.</summary>
    [RelayCommand]
    private Task ShowAboutAsync() => _dialogs.ShowAboutAsync();

    /// <summary>
    /// Asks the eight quick-start questions and fills the form from the answers.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReplacePackage))]
    private async Task QuickStartAsync()
    {
        if (await _dialogs.ShowQuickStartAsync().ConfigureAwait(true) is not { } settings)
        {
            return;
        }

        // Deliberately after the dialog, not before: a quick start the user opens and then cancels must
        // never have cost them a "replace the package?" prompt.
        if (Package.HasData && !await _dialogs.ConfirmReplacingThePackageAsync().ConfigureAwait(true))
        {
            return;
        }

        Package.ApplyQuickStart(settings);
        ValidationErrors.Clear();
        CurrentFilePath = null;
        StatusMessage = $"Filled the form for {settings.AppName}.";
        _logger.LogInformation("Applied the quick start for {AppName}.", settings.AppName);
    }

    /// <summary>
    /// Offers the quick start once, when the app opens on nothing.
    /// </summary>
    /// <remarks>
    /// Invoked from the window's <c>Opened</c> event, which is the only honest trigger: a ViewModel has
    /// no notion of being shown. Once only, and never over work — so it cannot interrupt someone who
    /// already has a package in front of them.
    /// </remarks>
    [RelayCommand]
    private async Task ShowQuickStartOnStartupAsync()
    {
        if (_startupQuickStartOffered || Package.HasData || CurrentFilePath is not null)
        {
            return;
        }

        _startupQuickStartOffered = true;

        // The same path as the toolbar command, which on an empty form never asks for confirmation.
        await QuickStartAsync().ConfigureAwait(true);
    }

    // While a profile is being read or written, nothing else may replace the package or the open path: a New
    // during a slow save would end up under the path of the profile that was saved.
    private bool CanReplacePackage => !IsFileBusy;

    private bool CanBuild => !IsBuilding && IsPackageValid;

    private bool CanCancelBuild => IsBuilding;

    private void ReportOutcome(BuildOutcome outcome)
    {
        switch (outcome.Kind)
        {
            case BuildOutcomeKind.Succeeded:
                StatusMessage = $"Built {outcome.MsiPath}.";
                _dialogs.Notify("Build succeeded", outcome.MsiPath ?? string.Empty, InfoBarSeverity.Success);
                break;

            case BuildOutcomeKind.EnvironmentNotReady:
                StatusMessage = "The build environment is not ready.";
                _dialogs.Notify("Cannot build", string.Join(" ", outcome.Problems), InfoBarSeverity.Error);
                break;

            case BuildOutcomeKind.Cancelled:
                StatusMessage = "Build cancelled.";
                _dialogs.Notify("Cancelled", "The build was cancelled.", InfoBarSeverity.Warning);
                break;

            default:
                StatusMessage = "The build failed.";
                _dialogs.Notify(
                    "Build failed",
                    outcome.Problems.Count == 0 ? "The worker reported no reason." : outcome.Problems[0],
                    InfoBarSeverity.Error);
                break;
        }
    }

    private async Task WriteProfileAsync(string path)
    {
        IsFileBusy = true;

        try
        {
            await _profileStore.SaveAsync(path, Package.ToPackage());

            CurrentFilePath = path;
            StatusMessage = $"Saved {Path.GetFileName(path)}.";
            _logger.LogInformation("Saved the profile {Path}.", path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _logger.LogError(exception, "Could not save the profile {Path}.", path);
            await ReportFileFailureAsync("Could not save the profile", path, exception).ConfigureAwait(true);
        }
        finally
        {
            IsFileBusy = false;
        }
    }

    // Both rule sets plus the form's own unrepresentable-text errors, which the validator cannot see.
    private int RefreshValidationErrors()
    {
        ValidationErrors.Clear();

        IEnumerable<MsiValidationError> errors = Package
            .GetInputErrors()
            .Concat(_validator.ValidateAll(Package.ToPackage()).Errors);

        foreach (MsiValidationError error in errors)
        {
            ValidationErrors.Add(error);
        }

        return ValidationErrors.Count;
    }

    private string SuggestedFileName()
    {
        if (CurrentFilePath is { } path)
        {
            return Path.GetFileName(path);
        }

        string stem = string.IsNullOrWhiteSpace(Package.MsiFilename)
            ? string.IsNullOrWhiteSpace(Package.AppName) ? "package" : Package.AppName
            : Package.MsiFilename;

        return stem + ProfileExtension;
    }

    private Task ReportFileFailureAsync(string title, string path, Exception exception)
        => _dialogs.ReportFailureAsync(
            title,
            $"{path}{Environment.NewLine}{Environment.NewLine}{DescribeFileFailure(exception)}");

    // Never the exception's own message: a parser's talks in byte positions, and the system's comes in the
    // system's language. The log has it.
    private static string DescribeFileFailure(Exception exception)
        => exception switch
        {
            FileNotFoundException or DirectoryNotFoundException
                => "The file or its folder does not exist.",
            UnauthorizedAccessException
                => "Access to the file was denied, or it is read-only.",
            JsonException
                => "The file is not a valid Enigma.Msi profile. The log file says what is wrong with it.",
            _ => "The file could not be read or written: another program may be using it, or its drive may be unavailable."
        };

    private static string FormatProblemCount(int count)
        => string.Format(
            CultureInfo.CurrentCulture,
            count == 1 ? "{0} problem found." : "{0} problems found.",
            count);
}
