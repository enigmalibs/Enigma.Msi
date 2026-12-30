using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.Views;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Services;

/// <summary>Covers when the build card is put over the window, and that it always comes off again.</summary>
[Collection(HeadlessCollection.Name)]
public sealed class BuildProgressServiceTests(HeadlessAvaloniaFixture headless)
{
    private readonly IOverlayService _overlay = Substitute.For<IOverlayService>();
    private readonly ICommand _cancel = Substitute.For<ICommand>();

    [Fact]
    public void ACancelledToken_ShowsNoCard()
    {
        headless.Run(() =>
        {
            Task shown = new BuildProgressService(_overlay).ShowAsync(_cancel, new CancellationToken(canceled: true));

            Assert.True(shown.IsCanceled);
            Assert.Empty(_overlay.ReceivedCalls());
        });
    }

    [Fact]
    public void ABuildCancelledWhileTheCardIsUp_StillTakesItDown()
    {
        headless.Run(() =>
        {
            using var cancellation = new CancellationTokenSource();
            var progress = new BuildProgressService(_overlay);

            _ = progress.ShowAsync(_cancel, cancellation.Token);
            cancellation.Cancel();
            _ = progress.HideAsync();

            _ = _overlay.Received(1).ShowAsync(Arg.Any<BuildProgressCard>());
            _ = _overlay.Received(1).HideAsync();
        });
    }
}
