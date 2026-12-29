using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Enigma.Avalonia.Desktop.Controls.Editors;
using Enigma.Msi.Desktop.Services;
using Enigma.Msi.Desktop.ViewModels;
using Enigma.Msi.Desktop.Views;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Views;

/// <summary>The quick start's form, through the real markup.</summary>
[Collection(HeadlessCollection.Name)]
public sealed class QuickStartCardTests(HeadlessAvaloniaFixture headless)
{
    [Fact]
    public void TheCard_AsksTheEightQuestionsInOrder()
    {
        headless.Run(() =>
        {
            Window window = Show(new QuickStartViewModel(Substitute.For<IPathPickerService>()));

            try
            {
                Assert.Equal(
                    [
                        "Application name", "Version", "MSI file name", "Manufacturer",
                        "Release folder", "Output folder", "Icon", "Main executable"
                    ],
                    window.GetVisualDescendants().OfType<TextEditor>().Select(editor => editor.Title));
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void TheMsiFileName_FollowsTheNameOnScreen_AndSaysWhatIsWrongWithIt()
    {
        headless.Run(() =>
        {
            var viewModel = new QuickStartViewModel(Substitute.For<IPathPickerService>());
            Window window = Show(viewModel);

            try
            {
                Editor(window, "Application name").Text = "Contoso Widget";
                Assert.Equal("Contoso.Widget.1.0.0", Editor(window, "MSI file name").Text);
                Assert.False(Warning(window).IsVisible);

                Editor(window, "MSI file name").Text = "Widget.msi";
                Assert.True(Warning(window).IsVisible);
                Assert.Equal(QuickStartViewModel.MsiFilenameExtensionMessage, Warning(window).Text);
            }
            finally
            {
                window.Close();
            }
        });

        // The first message of the card that is not a hint: it sits right under the file-name field.
        static TextBlock Warning(Window window)
            => ((StackPanel)Editor(window, "MSI file name").Parent!).Children.OfType<TextBlock>().Last();
    }

    [Fact]
    public void TheSharedStyles_ReachTheCard()
    {
        headless.Run(() =>
        {
            Window window = Show(new QuickStartViewModel(Substitute.For<IPathPickerService>()));

            try
            {
                Assert.All(
                    window.GetVisualDescendants().OfType<TextBlock>().Where(text => text.Classes.Contains("hint")),
                    hint => Assert.Equal(11d, hint.FontSize),
                    throwIfEmpty: true);
                Assert.All(
                    window.GetVisualDescendants().OfType<Button>().Where(button => button.Content as string == "Browse…"),
                    browse => Assert.Equal(new Thickness(4, 2), browse.Padding),
                    throwIfEmpty: true);
            }
            finally
            {
                window.Close();
            }
        });
    }

    private static TextEditor Editor(Window window, string title)
        => window.GetVisualDescendants().OfType<TextEditor>().Single(editor => editor.Title == title);

    private static Window Show(QuickStartViewModel viewModel)
    {
        var window = new Window { Width = 700, Height = 900, Content = new QuickStartCard { DataContext = viewModel } };
        window.Show();

        return window;
    }
}
