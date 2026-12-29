using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Enigma.Msi.Desktop.ViewModels;

namespace Enigma.Msi.Desktop.Views;

/// <summary>
/// The content of the safety net's dialog. Shown inside the control library's shared <c>ContentDialog</c>
/// by <see cref="Services.UnhandledErrorDialogService"/>, which is where the Close button comes from.
/// </summary>
public partial class UnhandledErrorCard : UserControl
{
    /// <summary>Creates the card.</summary>
    public UnhandledErrorCard() => InitializeComponent();

    /// <summary>
    /// Copies the details, and says so on the button when the clipboard refuses: this dialog is where errors
    /// end up, so it must not raise one of its own.
    /// </summary>
    /// <param name="clipboard">The clipboard of the window the card is in.</param>
    /// <returns>A task that completes once the clipboard has answered. It never faults.</returns>
    public async Task CopyDetailsAsync(IClipboard clipboard)
    {
        if (DataContext is not UnhandledErrorViewModel viewModel)
        {
            return;
        }

        try
        {
            await clipboard.SetTextAsync(viewModel.Details);
            CopyDetailsLabel.Text = "Copy details";
        }
        catch (Exception)
        {
            // Whatever it is: each platform fails in its own type, and another program holding the clipboard
            // is the usual reason. The text is selectable, which is the way out.
            CopyDetailsLabel.Text = "Could not copy — select the text instead";
        }
    }

    // The clipboard belongs to the window the card is in, which only the view can reach: copying from here
    // keeps a clipboard seam out of a ViewModel that has nothing else to do with the platform.
    private void OnCopyDetailsClick(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
        {
            _ = CopyDetailsAsync(clipboard);
        }
    }
}
