namespace Enigma.Msi.Desktop.Services;

/// <summary>Where an exception reached the safety net from.</summary>
public enum UnhandledErrorSource
{
    /// <summary>A command, an event handler or a posted callback threw on the UI thread.</summary>
    Dispatcher,

    /// <summary>A task faulted and nothing ever looked at it.</summary>
    UnobservedTask,

    /// <summary>An exception escaped on a thread with nothing above it; the process ends after it.</summary>
    AppDomain,

    /// <summary>A page of the window could not be shown.</summary>
    Navigation,
}
