namespace Enigma.Msi.Desktop.Settings;

/// <summary>How the navigation bar shows its entries.</summary>
public enum NavigationDisplay
{
    /// <summary>A small icon, with the name as a tooltip. The default.</summary>
    SmallIcon,

    /// <summary>A small icon, with the name beside it.</summary>
    SmallIconAndName,

    /// <summary>A large icon, with the name as a tooltip.</summary>
    LargeIcon,

    /// <summary>A large icon, with the name below it.</summary>
    LargeIconAndName,
}
