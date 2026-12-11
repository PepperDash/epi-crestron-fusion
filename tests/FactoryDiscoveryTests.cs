using FluentAssertions;
using Xunit;

namespace PepperDash.Essentials.Plugins.Tests;

/// <summary>
/// The plugin DLL loads and Essentials can discover its factories.
/// </summary>
public class FactoryDiscoveryTests
{
    private const int ExpectedFactoryCount = 2;

    [Fact]
    public void Assembly_Loads_Successfully()
    {
        AssemblyFixture.PluginAssembly.Should().NotBeNull();
        AssemblyFixture.PluginAssembly.GetTypes().Should().NotBeEmpty();
    }

    [Fact]
    public void Assembly_Name_Matches_Expected()
    {
        AssemblyFixture.PluginAssembly.GetName().Name.Should().Be(AssemblyFixture.PluginAssemblyName);
    }

    [Fact]
    public void Factory_Count_Matches_Expected()
    {
        AssemblyFixture.FindFactoryTypes().Should().HaveCount(ExpectedFactoryCount);
    }

    [Theory]
    [InlineData("DynFusionDeviceFactory")]
    [InlineData("DynFusionScheduleFactory")]
    public void Factory_Exists_ByName(string factoryName)
    {
        AssemblyFixture.FindFactoryTypes().Select(t => t.Name).Should().Contain(factoryName);
    }

    [Fact]
    public void All_Factories_Have_Parameterless_Constructor()
    {
        foreach (var factory in AssemblyFixture.FindFactoryTypes())
        {
            factory.GetConstructor(Type.EmptyTypes)
                .Should().NotBeNull($"{factory.Name} needs a public parameterless constructor for plugin discovery");
        }
    }
}
