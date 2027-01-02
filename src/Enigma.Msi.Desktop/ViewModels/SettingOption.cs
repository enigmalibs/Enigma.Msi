namespace Enigma.Msi.Desktop.ViewModels;

/// <summary>One entry of a selector on the settings page: a value, and the words that offer it.</summary>
/// <typeparam name="T">What is chosen.</typeparam>
/// <param name="Value">The value.</param>
/// <param name="Label">The words.</param>
public sealed record SettingOption<T>(T Value, string Label)
{
    /// <summary>The words, which is what a selector shows.</summary>
    public override string ToString() => Label;
}
