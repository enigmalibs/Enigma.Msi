using System;
using System.Collections.Generic;
using System.Text;

namespace Enigma.Msi.Desktop.Services;

/// <summary>
/// The errors one dialog shows: the first, and how many more came while it waited or was open.
/// </summary>
public sealed class UnhandledErrorBatch
{
    /// <summary>How many errors a batch keeps; the ones after them are only counted.</summary>
    /// <remarks>
    /// A failure that repeats while the dialog is open would otherwise hold every exception and its stack
    /// until someone closes it. The first ones are kept, because the first error is usually the cause.
    /// </remarks>
    public const int KeptErrors = 20;

    private readonly List<Exception> _errors = [];
    private int _count = 1;

    /// <summary>Creates a batch opened by <paramref name="first"/>.</summary>
    /// <param name="first">The error that opens it.</param>
    /// <exception cref="ArgumentNullException"><paramref name="first"/> is <see langword="null"/>.</exception>
    public UnhandledErrorBatch(Exception first)
    {
        _errors.Add(first ?? throw new ArgumentNullException(nameof(first)));
    }

    /// <summary>Raised when another error is counted into the batch, so a dialog on screen can follow.</summary>
    public event EventHandler? Changed;

    /// <summary>The error that opened the batch.</summary>
    public Exception First => _errors[0];

    /// <summary>The errors of the batch, the first one first, and no more than <see cref="KeptErrors"/>.</summary>
    public IReadOnlyList<Exception> Errors => _errors;

    /// <summary>What the dialog says went wrong: the first error's message.</summary>
    public string Message => UnhandledErrorPolicy.Summarise(First);

    /// <summary>How many errors came after the first, those that were only counted included.</summary>
    public int More => _count - 1;

    /// <summary>
    /// The details of every error kept, for a bug report: type, message, inner exceptions and stack trace;
    /// then how many were left out.
    /// </summary>
    public string Details
    {
        get
        {
            if (_count == 1)
            {
                return UnhandledErrorPolicy.BuildDetails(First);
            }

            StringBuilder details = new();

            for (int index = 0; index < _errors.Count; index++)
            {
                if (index > 0)
                {
                    _ = details.AppendLine().AppendLine();
                }

                _ = details.Append("Error ").Append(index + 1).Append(" of ").Append(_count).AppendLine();
                _ = details.Append(UnhandledErrorPolicy.BuildDetails(_errors[index]));
            }

            if (_count > _errors.Count)
            {
                _ = details.AppendLine().AppendLine()
                    .Append(_count - _errors.Count).Append(" more error(s) are not shown here; the log file has every one.");
            }

            return details.ToString();
        }
    }

    /// <summary>Counts another error into the batch.</summary>
    /// <param name="error">The error.</param>
    internal void Add(Exception error)
    {
        _count++;

        if (_errors.Count < KeptErrors)
        {
            _errors.Add(error);
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }
}
