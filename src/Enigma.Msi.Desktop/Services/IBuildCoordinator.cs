using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Enigma.Msi.Model;

namespace Enigma.Msi.Desktop.Services;

/// <summary>
/// Runs a build from the pre-flight check to its outcome, with the progress card up and the log filling
/// while it lasts.
/// </summary>
public interface IBuildCoordinator
{
    /// <summary>
    /// The build log, one line per entry. Append-only by construction: a line costs one
    /// <see cref="Collection{T}.Add(T)"/>, never a re-concatenation of everything logged so far — which is
    /// how the predecessor UI turned a long build into quadratic work.
    /// </summary>
    ObservableCollection<string> Log { get; }

    /// <summary>Builds <paramref name="package"/>.</summary>
    /// <param name="package">The package, already validated.</param>
    /// <param name="cancelCommand">What the progress card's Cancel button invokes.</param>
    /// <param name="cancellationToken">Cancels the build, killing the worker and its children.</param>
    /// <returns>
    /// The outcome. Cancellation is one of them, not an exception. The progress card is down again by the
    /// time the task ends, however it ends.
    /// </returns>
    Task<BuildOutcome> BuildAsync(
        MsiPackage package,
        ICommand cancelCommand,
        CancellationToken cancellationToken = default);
}
