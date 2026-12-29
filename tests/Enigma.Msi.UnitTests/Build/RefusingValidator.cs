using Enigma.Msi.Model;
using Enigma.Msi.Validation;

namespace Enigma.Msi.UnitTests.Build;

/// <summary>A validator that turns every package down for one reason of its own.</summary>
internal sealed class RefusingValidator : IMsiPackageValidator
{
    private static readonly MsiValidationResult Refusal = new([new MsiValidationError("appName", "Not today.")]);

    public MsiValidationResult Validate(MsiPackage package) => Refusal;

    public MsiValidationResult ValidateEnvironment(MsiPackage package) => Refusal;

    public MsiValidationResult ValidateAll(MsiPackage package) => Refusal;
}
