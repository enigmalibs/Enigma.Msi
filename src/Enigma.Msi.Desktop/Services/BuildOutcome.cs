using System.Collections.Generic;

namespace Enigma.Msi.Desktop.Services;

/// <summary>What came of a build.</summary>
/// <param name="Kind">How it ended.</param>
/// <param name="MsiPath">The MSI, when it was built.</param>
/// <param name="Problems">Why there is none, one reason per entry; empty when it was built or cancelled.</param>
public sealed record BuildOutcome(BuildOutcomeKind Kind, string? MsiPath, IReadOnlyList<string> Problems);
