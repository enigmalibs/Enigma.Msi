using System;
using System.Threading.Tasks;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Controls.InfoBar;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;

namespace Enigma.Msi.Desktop.Services;

/// <summary>Default <see cref="IMainWindowDialogs"/>, over the control library's services.</summary>
public sealed class MainWindowDialogs : IMainWindowDialogs
{
    // The control library's own defaults for a plain message-sized dialog.
    private const double ConfirmationMinWidth = 320d;

    private const double ConfirmationMaxWidth = 480d;

    private readonly IContentDialogService _contentDialogService;
    private readonly IInfoBarService _infoBarService;
    private readonly IAboutDialogService _aboutDialog;
    private readonly IQuickStartDialogService _quickStartDialog;

    /// <summary>Creates the seam.</summary>
    /// <param name="contentDialogService">Shows the confirmation and the failure message.</param>
    /// <param name="infoBarService">Shows the notifications.</param>
    /// <param name="aboutDialog">Shows the About dialog.</param>
    /// <param name="quickStartDialog">Collects the eight answers the quick start fills the form from.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public MainWindowDialogs(
        IContentDialogService contentDialogService,
        IInfoBarService infoBarService,
        IAboutDialogService aboutDialog,
        IQuickStartDialogService quickStartDialog)
    {
        _contentDialogService = contentDialogService ?? throw new ArgumentNullException(nameof(contentDialogService));
        _infoBarService = infoBarService ?? throw new ArgumentNullException(nameof(infoBarService));
        _aboutDialog = aboutDialog ?? throw new ArgumentNullException(nameof(aboutDialog));
        _quickStartDialog = quickStartDialog ?? throw new ArgumentNullException(nameof(quickStartDialog));
    }

    /// <inheritdoc />
    public Task ShowAboutAsync() => _aboutDialog.ShowAsync();

    /// <inheritdoc />
    public Task<QuickStartSettings?> ShowQuickStartAsync() => _quickStartDialog.ShowAsync();

    /// <inheritdoc />
    public async Task<bool> ConfirmReplacingThePackageAsync()
    {
        DialogResult result = await _contentDialogService.ShowAsync(dialog =>
        {
            dialog.Title = "Replace the current package?";
            dialog.Content = "The package in the form will be replaced. Unsaved changes are lost.";
            dialog.PrimaryButtonText = "Yes";
            dialog.CloseButtonText = "No";
            dialog.DefaultButton = DefaultButton.Close;

            // Stated, not inherited: ShowAsync leaves the six size properties as the previously shown dialog
            // left them, and the quick-start card is a much wider thing than this sentence.
            dialog.DialogWidth = double.NaN;
            dialog.DialogHeight = double.NaN;
            dialog.DialogMinWidth = ConfirmationMinWidth;
            dialog.DialogMaxWidth = ConfirmationMaxWidth;
            dialog.DialogMinHeight = 0d;
            dialog.DialogMaxHeight = double.PositiveInfinity;
        });

        // Only Yes counts: Escape and a click on the scrim both close with None.
        return result == DialogResult.Primary;
    }

    /// <inheritdoc />
    public Task ReportFailureAsync(string title, string message)
        => _contentDialogService.ShowMessageAsync(title, message, "OK");

    /// <inheritdoc />
    public void Notify(string title, string message, InfoBarSeverity severity)
        => _ = _infoBarService.ShowAsync(bar =>
        {
            bar.Title = title;
            bar.Message = message;
            bar.Severity = severity;
        });
}
