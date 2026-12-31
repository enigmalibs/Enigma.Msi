using Avalonia.Controls;

namespace Enigma.Msi.Desktop.Views;

/// <summary>
/// The About dialog's content: the app's icon, its name, which build is running, and its copyright —
/// every Enigma app's About layout. Shown inside the control library's shared <c>ContentDialog</c> by
/// <see cref="Services.AboutDialogService"/>, which is where the Close button comes from — the card
/// carries none of its own.
/// </summary>
public partial class AboutCard : UserControl
{
    /// <summary>Creates the card.</summary>
    public AboutCard() => InitializeComponent();
}
