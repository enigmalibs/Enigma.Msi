using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Enigma.Avalonia.Desktop.Controls.ContentDialog;
using Enigma.Avalonia.Desktop.Services;
using Enigma.Msi.Desktop.Services;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Services;

/// <summary>
/// Covers how the About dialog is left with the keyboard, over the control library's real service and host.
/// </summary>
[Collection(HeadlessCollection.Name)]
public sealed class AboutDialogServiceTests(HeadlessAvaloniaFixture headless)
{
    [Theory]
    [InlineData(PhysicalKey.Enter)]
    [InlineData(PhysicalKey.Escape)]
    public void TheKeyboard_DismissesIt_AsSoonAsItIsOpen(PhysicalKey key)
    {
        headless.Run(() =>
        {
            var host = new ContentDialog();
            var window = new Window { Width = 900, Height = 900, Content = host };
            window.Show();

            try
            {
                var dialogs = new ContentDialogService();
                dialogs.RegisterHost(host);

                Task shown = new AboutDialogService(dialogs).ShowAsync();
                Dispatcher.UIThread.RunJobs();

                Assert.True(host.IsOpen);
                Assert.Equal("Close", Assert.IsType<Button>(window.FocusManager?.GetFocusedElement()).Content);

                window.KeyPressQwerty(key, RawInputModifiers.None);
                window.KeyReleaseQwerty(key, RawInputModifiers.None);
                Dispatcher.UIThread.RunJobs();

                Assert.False(host.IsOpen);
                Assert.True(shown.IsCompletedSuccessfully);
            }
            finally
            {
                window.Close();
            }
        });
    }
}
