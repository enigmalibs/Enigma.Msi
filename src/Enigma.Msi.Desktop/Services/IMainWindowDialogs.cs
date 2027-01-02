using System.Threading.Tasks;
using Enigma.Avalonia.Desktop.Controls.InfoBar;
using Enigma.Msi.Desktop.ViewModels;

namespace Enigma.Msi.Desktop.Services;

/// <summary>Everything the main window and its page say or ask on top of themselves.</summary>
/// <remarks>
/// One seam for their ViewModels over the control library's dialog and notification services, so that a
/// ViewModel decides <em>what</em> to say and never configures a control.
/// </remarks>
public interface IMainWindowDialogs
{
    /// <summary>Shows the About dialog.</summary>
    /// <returns>A task that completes when the dialog is closed.</returns>
    Task ShowAboutAsync();

    /// <summary>Asks the quick-start questions.</summary>
    /// <returns>The answers, or <see langword="null"/> when the user did not give a complete set.</returns>
    Task<QuickStartSettings?> ShowQuickStartAsync();

    /// <summary>Asks whether the package in the form may be replaced.</summary>
    /// <returns><see langword="true"/> only when the user said yes; a dismissal is a no.</returns>
    Task<bool> ConfirmReplacingThePackageAsync();

    /// <summary>Reports a failure the user has to acknowledge.</summary>
    /// <param name="title">What failed.</param>
    /// <param name="message">What is known about it.</param>
    /// <returns>A task that completes when the message is closed.</returns>
    Task ReportFailureAsync(string title, string message);

    /// <summary>
    /// Shows a message in the notification bar and returns at once. There is nothing to await on purpose:
    /// the bar stays until the user closes it, and a command waiting for that would keep its button disabled.
    /// </summary>
    /// <param name="title">The outcome, in a word or two.</param>
    /// <param name="message">The detail.</param>
    /// <param name="severity">How the bar is coloured.</param>
    void Notify(string title, string message, InfoBarSeverity severity);
}
