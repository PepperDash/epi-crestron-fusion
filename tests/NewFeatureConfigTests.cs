using System.Reflection;
using FluentAssertions;
using Xunit;

namespace PepperDash.Essentials.Plugins.Tests;

/// <summary>
/// The config contract of the new optional deviceMonitor and systemInfo sections.
/// </summary>
public class NewFeatureConfigTests
{
    private static Type ConfigType(string name) =>
        AssemblyFixture.PluginAssembly.GetTypes().Single(t => t.Name == name);

    private static IEnumerable<string> JsonPropertyNames(Type type) =>
        type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .SelectMany(p => p.CustomAttributes)
            .Where(a => a.AttributeType.Name == "JsonPropertyAttribute")
            .SelectMany(a => a.ConstructorArguments)
            .Select(arg => arg.Value?.ToString())
            .Where(v => v != null)
            .Select(v => v!);

    [Theory]
    [InlineData("DynFusionConfigObjectTemplate", "deviceMonitor")]
    [InlineData("DynFusionConfigObjectTemplate", "systemInfo")]
    [InlineData("DeviceMonitorConfig", "defaultTimeout")]
    [InlineData("DeviceMonitorConfig", "devices")]
    [InlineData("DeviceMonitorDeviceConfig", "name")]
    [InlineData("DeviceMonitorDeviceConfig", "joinNumber")]
    [InlineData("DeviceMonitorDeviceConfig", "inputJoin")]
    [InlineData("DeviceMonitorDeviceConfig", "outputJoin")]
    [InlineData("DeviceMonitorDeviceConfig", "useInRoomHealth")]
    [InlineData("DeviceMonitorDeviceConfig", "timeout")]
    [InlineData("SystemInfoConfig", "formatData")]
    [InlineData("SystemInfoConfig", "systemUptime")]
    [InlineData("SystemInfoConfig", "firmwareVersion")]
    [InlineData("SystemInfoConfig", "firmwareDate")]
    [InlineData("SystemInfoConfig", "hostname")]
    [InlineData("SystemInfoConfig", "serialNumber")]
    [InlineData("SystemInfoConfig", "model")]
    [InlineData("SystemInfoConfig", "ipAddressMain")]
    [InlineData("SystemInfoConfig", "ipAddressControlSubnet")]
    [InlineData("SystemInfoConfig", "defaultRouter")]
    [InlineData("SystemInfoConfig", "domain")]
    [InlineData("SystemInfoConfig", "dnsServers")]
    [InlineData("SystemInfoConfig", "macAddressMain")]
    [InlineData("SystemInfoConfig", "macAddressControlSubnet")]
    [InlineData("SystemInfoConfig", "subnetMaskMain")]
    [InlineData("SystemInfoConfig", "subnetMaskControlSubnet")]
    [InlineData("SystemInfoConfig", "programInfo")]
    [InlineData("ProgramInfoConfig", "name")]
    [InlineData("ProgramInfoConfig", "crestronDb")]
    [InlineData("ProgramInfoConfig", "environment")]
    [InlineData("ProgramInfoConfig", "compileDate")]
    [InlineData("ProgramInfoConfig", "programmer")]
    [InlineData("ProgramInfoConfig", "uptime")]
    [InlineData("SystemInfoFieldConfig", "name")]
    [InlineData("SystemInfoFieldConfig", "joinNumber")]
    [InlineData("FusionOccupancyAsset", "joinNumber")]
    [InlineData("FusionOccupancyAsset", "name")]
    [InlineData("FusionCustomProperty", "defaultValue")]
    public void Config_Property_Has_JsonPropertyAttribute(string className, string jsonName)
    {
        JsonPropertyNames(ConfigType(className)).Should().Contain(jsonName);
    }

    [Theory]
    [InlineData("DeviceMonitorConfig")]
    [InlineData("DeviceMonitorDeviceConfig")]
    [InlineData("SystemInfoConfig")]
    [InlineData("ProgramInfoConfig")]
    [InlineData("SystemInfoFieldConfig")]
    public void Config_Has_Parameterless_Constructor(string className)
    {
        ConfigType(className).GetConstructor(Type.EmptyTypes)
            .Should().NotBeNull($"{className} needs a parameterless constructor for Newtonsoft.Json");
    }

    [Fact]
    public void Device_Exposes_The_New_Features()
    {
        var device = ConfigType("DynFusionDevice");
        device.GetProperty("DeviceMonitor")!.PropertyType.Name.Should().Be("DynFusionDeviceMonitor");
        device.GetProperty("SystemInfo")!.PropertyType.Name.Should().Be("DynFusionSystemInfo");
    }
}
