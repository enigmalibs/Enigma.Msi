namespace Enigma.Msi.Desktop.Services;

/// <summary>Shows one of the app's pages in the window.</summary>
public interface IPageNavigator
{
    /// <summary>Shows the package's page.</summary>
    void ShowPackage();

    /// <summary>Shows the settings page.</summary>
    void ShowSettings();
}
