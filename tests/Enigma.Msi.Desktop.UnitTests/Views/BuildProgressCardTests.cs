using System.Linq;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Enigma.Msi.Desktop.Views;
using NSubstitute;
using Xunit;

namespace Enigma.Msi.Desktop.UnitTests.Views;

/// <summary>The card over the window while a build runs, through the real markup.</summary>
[Collection(HeadlessCollection.Name)]
public sealed class BuildProgressCardTests(HeadlessAvaloniaFixture headless)
{
    [Fact]
    public void TheCard_ShowsTheLatestLine_AndCancelsTheBuild()
    {
        headless.Run(() =>
        {
            ICommand cancel = Substitute.For<ICommand>();
            cancel.CanExecute(Arg.Any<object?>()).Returns(true);
            var card = new BuildProgressCard { Message = "compiling", CancelCommand = cancel };
            var window = new Window { Content = card };
            window.Show();

            try
            {
                card.Message = "linking";

                Assert.Contains(card.GetVisualDescendants().OfType<TextBlock>(), text => text.Text == "linking");
                Assert.DoesNotContain(card.GetVisualDescendants().OfType<TextBlock>(), text => text.Text == "compiling");
                Assert.Same(cancel, Assert.Single(card.GetVisualDescendants().OfType<Button>()).Command);
            }
            finally
            {
                window.Close();
            }
        });
    }
}
