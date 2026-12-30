using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Enigma.Msi.Model;
using Enigma.Msi.Serialization;

namespace Enigma.Msi.Desktop.Services;

/// <summary>Default <see cref="IProfileStore"/>: <c>.msipkg.json</c> files on disk.</summary>
public sealed class ProfileStore : IProfileStore
{
    /// <inheritdoc />
    public async Task<MsiPackage> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        MsiPackage package = MsiPackageJson.Deserialize(await File.ReadAllTextAsync(path, cancellationToken));
        RequireEverySection(package);

        return package;
    }

    /// <inheritdoc />
    public Task SaveAsync(string path, MsiPackage package, CancellationToken cancellationToken = default)
        => File.WriteAllTextAsync(path, MsiPackageJson.Serialize(package), cancellationToken);

    // JSON can say null where the model never does ("install": null). Such a profile is refused rather than
    // patched up: replacing the section would drop what the file held without a word. A blank or missing
    // value is another matter — that is an incomplete package, which opens and is reported by Validate.
    private static void RequireEverySection(MsiPackage package)
    {
        string? missing = package switch
        {
            { Install: null } => "install",
            { Output: null } => "output",
            { Shortcuts: null } => "shortcuts",
            { Ui: { InstallDialogs: null } } => "ui.installDialogs",
            { Ui: { ModifyDialogs: null } } => "ui.modifyDialogs",
            _ => package.Shortcuts.IndexOf(null!) is var index and >= 0
                ? string.Create(CultureInfo.InvariantCulture, $"shortcuts[{index}]")
                : null
        };

        if (missing is not null)
        {
            throw new JsonException($"'{missing}' is null in the profile.");
        }
    }
}
