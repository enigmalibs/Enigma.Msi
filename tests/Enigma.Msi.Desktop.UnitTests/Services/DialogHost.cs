using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;

namespace Enigma.Msi.Desktop.UnitTests.Services;

/// <summary>What a test does to the control library's real dialog, as a user would.</summary>
internal static class DialogHost
{
    /// <summary>Clicks the dialog's button that carries <paramref name="text"/>.</summary>
    /// <param name="host">The dialog.</param>
    /// <param name="text">The button's text.</param>
    public static void Click(ContentDialog host, string text)
    {
        Button button = host
            .GetVisualDescendants()
            .OfType<Button>()
            .Single(candidate => candidate.Content as string == text);
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Dispatcher.UIThread.RunJobs();
    }
}
