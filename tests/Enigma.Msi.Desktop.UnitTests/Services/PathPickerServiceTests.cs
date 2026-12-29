using System;
using System.Threading;
using System.Threading.Tasks;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Msi.Desktop.Services;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Services;

/// <summary>Covers that a cancelled operation opens no dialog. What a dialog answers needs a platform.</summary>
public sealed class PathPickerServiceTests
{
    private readonly IFileDialogService _files = Substitute.For<IFileDialogService>();
    private readonly IFolderDialogService _folders = Substitute.For<IFolderDialogService>();

    [Fact]
    public async Task ACancelledToken_OpensNoDialog()
    {
        var picker = new PathPickerService(_files, _folders);
        var cancelled = new CancellationToken(canceled: true);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => picker.PickProfileToOpenAsync(cancelled));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => picker.PickProfileToSaveAsync(null, cancelled));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => picker.PickFolderAsync("Folder", null, cancelled));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => picker.PickIconAsync(null, cancelled));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => picker.PickExecutableAsync(null, cancelled));

        Assert.Empty(_files.ReceivedCalls());
        Assert.Empty(_folders.ReceivedCalls());
    }
}
