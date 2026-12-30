namespace Enigma.Msi.Desktop.Services;

/// <summary>How a build that was started ended.</summary>
public enum BuildOutcomeKind
{
    /// <summary>The MSI was built.</summary>
    Succeeded,

    /// <summary>The build ran and failed.</summary>
    Failed,

    /// <summary>The build did not start: the worker or the WiX CLI is missing.</summary>
    EnvironmentNotReady,

    /// <summary>The user cancelled the build.</summary>
    Cancelled
}
