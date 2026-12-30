using System;
using System.IO;
using System.Linq;
using Enigma.Msi.Validation;
using Xunit;

namespace Enigma.Msi.UnitTests.Validation;

/// <summary>Covers the MSI file-name rule, whose answer must not depend on the OS running it.</summary>
public sealed class MsiFileNameRulesTests
{
    [Theory]
    [InlineData(@"sub\Widget")]
    [InlineData("sub/Widget")]
    [InlineData("a:b")]
    [InlineData("a*b")]
    [InlineData("a?b")]
    [InlineData("a\"b")]
    [InlineData("a<b")]
    [InlineData("a>b")]
    [InlineData("a|b")]
    [InlineData("a\0b")]
    [InlineData("a\tb")]
    [InlineData("a\u001fb")]
    public void HasInvalidCharacter_RefusesWhatWindowsRefuses(string fileName)
        => Assert.True(MsiFileNameRules.HasInvalidCharacter(fileName));

    [Theory]
    [InlineData("")]
    [InlineData("Contoso Widget-1.2.3_x64 (beta) é")]
    public void HasInvalidCharacter_AcceptsAPlainName(string fileName)
        => Assert.False(MsiFileNameRules.HasInvalidCharacter(fileName));

    // The set is written out in the library, so on Windows it is checked against the system's own.
    [Fact]
    public void IsInvalidCharacter_AgreesWithWindows()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows can say what Windows refuses.");

        Assert.Equal(
            Path.GetInvalidFileNameChars().Order(),
            Enumerable.Range(0, char.MaxValue + 1).Select(code => (char)code).Where(MsiFileNameRules.IsInvalidCharacter));
    }

    [Theory]
    [InlineData("Widget.msi", true)]
    [InlineData("Widget.MSI", true)]
    [InlineData("Widget", false)]
    [InlineData("Widget.msix", false)]
    public void HasMsiExtension_IgnoresCasing(string fileName, bool expected)
        => Assert.Equal(expected, MsiFileNameRules.HasMsiExtension(fileName));

    [Fact]
    public void Rules_RejectNull()
    {
        Assert.Throws<ArgumentNullException>(() => MsiFileNameRules.HasInvalidCharacter(null!));
        Assert.Throws<ArgumentNullException>(() => MsiFileNameRules.HasMsiExtension(null!));
    }
}
