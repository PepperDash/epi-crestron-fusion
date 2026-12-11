using FluentAssertions;
using Xunit;

namespace PepperDash.Essentials.Plugins.Tests;

/// <summary>
/// Parsing of a custom property's optional config "defaultValue".
/// </summary>
public class CustomPropertyDefaultsTests
{
    [Theory]
    [InlineData("true", true)]
    [InlineData("TRUE", true)]
    [InlineData(" false ", false)]
    [InlineData("1", true)]
    [InlineData("0", false)]
    public void Digital_Default_Parses(string value, bool expected)
    {
        CustomPropertyDefaults.TryParseDigital(value, out var result).Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("yes")]
    [InlineData("2")]
    public void Digital_Default_Absent_Or_Invalid_Sends_Nothing(string? value)
    {
        CustomPropertyDefaults.TryParseDigital(value!, out _).Should().BeFalse();
    }

    [Theory]
    [InlineData("0", 0u)]
    [InlineData(" 42 ", 42u)]
    [InlineData("65535", 65535u)]
    public void Analog_Default_Parses(string value, uint expected)
    {
        CustomPropertyDefaults.TryParseAnalog(value, out var result).Should().BeTrue();
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("-1")]
    [InlineData("65536")]
    [InlineData("abc")]
    public void Analog_Default_Absent_Or_Invalid_Sends_Nothing(string? value)
    {
        CustomPropertyDefaults.TryParseAnalog(value!, out _).Should().BeFalse();
    }
}
