using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace PepperDash.Essentials.Plugins.Tests;

/// <summary>
/// TypeNames and MinimumEssentialsFrameworkVersion are assigned in factory constructors, which
/// MetadataLoadContext cannot run, so these read the factory source.
/// </summary>
public class FactoryMetadataTests
{
    private static readonly Regex MinimumVersionRegex =
        new(@"MinimumEssentialsFrameworkVersion\s*=\s*""(?<v>[^""]*)""", RegexOptions.Compiled);

    private static readonly Regex TypeNamesBlockRegex =
        new(@"TypeNames\s*=\s*new\s+List<string>\s*(\(\s*\))?\s*\{(?<body>[^}]*)\}", RegexOptions.Compiled);

    private static readonly Regex QuotedStringRegex = new(@"""(?<s>[^""]+)""", RegexOptions.Compiled);

    private static string FactorySource(string factoryName)
    {
        var source = AssemblyFixture.FindSourceForClass(factoryName);
        source.Should().NotBeNull($"source for {factoryName} should be found under src/");
        return source!;
    }

    private static string PinnedEssentialsVersion()
    {
        var csproj = Directory.GetFiles(AssemblyFixture.SourceDirectory, "*.csproj").Single();
        var match = Regex.Match(File.ReadAllText(csproj),
            @"<PackageReference\s+Include=""PepperDashEssentials""\s+Version=""(?<v>[^""]+)""");
        match.Success.Should().BeTrue("the plugin csproj should reference PepperDashEssentials");
        return match.Groups["v"].Value;
    }

    [Fact]
    public void All_Factory_Sources_Set_MinimumEssentialsFrameworkVersion()
    {
        var pinCore = PinnedEssentialsVersion().Split('-', '+')[0];

        foreach (var factory in AssemblyFixture.FindFactoryTypes())
        {
            var match = MinimumVersionRegex.Match(FactorySource(factory.Name));
            match.Success.Should().BeTrue($"{factory.Name} must set MinimumEssentialsFrameworkVersion");

            var minimum = match.Groups["v"].Value;

            // The loader parses this with System.Version; a "-rc.N" style suffix makes it skip the plugin silently.
            Regex.IsMatch(minimum, @"^\d+\.\d+\.\d+$").Should()
                .BeTrue($"{factory.Name} minimum version '{minimum}' must be plain major.minor.patch");
            minimum.Should().Be(pinCore,
                $"{factory.Name} minimum version should equal the numeric core of the PepperDashEssentials pin");
        }
    }

    [Theory]
    [InlineData("DynFusionDeviceFactory", "DynFusion")]
    [InlineData("DynFusionScheduleFactory", "DynFusionSchedule")]
    public void Factory_Source_Contains_TypeName(string factoryName, string typeName)
    {
        var block = TypeNamesBlockRegex.Match(FactorySource(factoryName));
        block.Success.Should().BeTrue();

        QuotedStringRegex.Matches(block.Groups["body"].Value)
            .Select(m => m.Groups["s"].Value)
            .Should().Contain(typeName);
    }

    [Fact]
    public void No_Duplicate_TypeNames_Across_Factory_Sources()
    {
        var allTypeNames = AssemblyFixture.FindFactoryTypes()
            .SelectMany(f => TypeNamesBlockRegex.Matches(FactorySource(f.Name)))
            .SelectMany(b => QuotedStringRegex.Matches(b.Groups["body"].Value))
            .Select(m => m.Groups["s"].Value.ToLowerInvariant())
            .ToList();

        allTypeNames.Should().NotBeEmpty();
        allTypeNames.Should().OnlyHaveUniqueItems("Essentials matches type names case-insensitively");
    }
}
