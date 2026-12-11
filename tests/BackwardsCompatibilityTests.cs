using System.Reflection;
using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace PepperDash.Essentials.Plugins.Tests;

/// <summary>
/// Pins the contract existing configs and SIMPL programs rely on, as released in v3.0.0:
/// every config key, the type names, the minimum Essentials version and the fixed join map.
/// A failure here means a change would break someone's existing system.
/// </summary>
public class BackwardsCompatibilityTests
{
    private static IEnumerable<string> JsonPropertyNames(Type type) =>
        type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .SelectMany(p => p.CustomAttributes)
            .Concat(type.GetFields(BindingFlags.Public | BindingFlags.Instance).SelectMany(f => f.CustomAttributes))
            .Where(a => a.AttributeType.Name == "JsonPropertyAttribute")
            .SelectMany(a => a.ConstructorArguments)
            .Select(arg => arg.Value?.ToString())
            .Where(v => v != null)
            .Select(v => v!);

    // Every [JsonProperty] in v3.0.0 (origin/main at 4ea22a9), class by class.
    [Theory]
    [InlineData("AssetsClass", "analogLinks")]
    [InlineData("AssetsClass", "occupancySensors")]
    [InlineData("AssetsClass", "serialLinks")]
    [InlineData("AssetsClass", "staticAssets")]
    [InlineData("CallStatistics", "devices")]
    [InlineData("CallStatisticsDeviceConfig", "joinNumber")]
    [InlineData("CallStatisticsDeviceConfig", "name")]
    [InlineData("CallStatisticsDeviceConfig", "postMeetingId")]
    [InlineData("CallStatisticsDeviceConfig", "type")]
    [InlineData("CallStatisticsDeviceConfig", "userCallTimer")]
    [InlineData("CustomAttributes", "analogAttributes")]
    [InlineData("CustomAttributes", "digitalAttributes")]
    [InlineData("CustomAttributes", "serialAttributes")]
    [InlineData("CustomProperties", "analogProperties")]
    [InlineData("CustomProperties", "digitalProperties")]
    [InlineData("CustomProperties", "serialProperties")]
    [InlineData("DeviceUsage", "devices")]
    [InlineData("DeviceUsage", "displays")]
    [InlineData("DeviceUsage", "sources")]
    [InlineData("DeviceUsage", "usageMinThreshold")]
    [InlineData("DeviceUsageDevice", "joinNumber")]
    [InlineData("DeviceUsageDevice", "name")]
    [InlineData("DeviceUsageDevice", "type")]
    [InlineData("DeviceUsageSource", "name")]
    [InlineData("DeviceUsageSource", "sourceNumber")]
    [InlineData("DeviceUsageSource", "type")]
    [InlineData("DisplayUsageDevice", "joinNumber")]
    [InlineData("DisplayUsageDevice", "name")]
    [InlineData("DynFusionAttributeBase", "JoinNumber")]
    [InlineData("DynFusionAttributeBase", "LinkDeviceFeedback")]
    [InlineData("DynFusionAttributeBase", "LinkDeviceKey")]
    [InlineData("DynFusionAttributeBase", "LinkDeviceMethod")]
    [InlineData("DynFusionAttributeBase", "Name")]
    [InlineData("DynFusionAttributeBase", "RwType")]
    [InlineData("DynFusionAttributeBase", "SignalType")]
    [InlineData("DynFusionConfigObjectTemplate", "assets")]
    [InlineData("DynFusionConfigObjectTemplate", "callStatistics")]
    [InlineData("DynFusionConfigObjectTemplate", "control")]
    [InlineData("DynFusionConfigObjectTemplate", "customAttributes")]
    [InlineData("DynFusionConfigObjectTemplate", "customProperties")]
    [InlineData("DynFusionConfigObjectTemplate", "deviceUsage")]
    [InlineData("FusionCustomProperty", "id")]
    [InlineData("FusionCustomProperty", "joinNumber")]
    [InlineData("FusionEssentialsAsset", "deviceKey")]
    [InlineData("FusionEssentialsAsset", "feedback")]
    [InlineData("FusionEssentialsAsset", "joinNumber")]
    [InlineData("FusionEssentialsAsset", "name")]
    [InlineData("FusionOccupancyAsset", "LinkToDeviceKey")]
    [InlineData("FusionOccupancyAsset", "key")]
    [InlineData("FusionStaticAssetConfig", "Make")]
    [InlineData("FusionStaticAssetConfig", "Model")]
    [InlineData("FusionStaticAssetConfig", "attributeJoinOffset")]
    [InlineData("FusionStaticAssetConfig", "attributes")]
    [InlineData("FusionStaticAssetConfig", "customAttributeJoinOffset")]
    [InlineData("FusionStaticAssetConfig", "customAttributes")]
    [InlineData("FusionStaticAssetConfig", "name")]
    [InlineData("FusionStaticAssetConfig", "type")]
    public void Existing_Config_Key_Is_Unchanged(string className, string jsonName)
    {
        var types = AssemblyFixture.PluginAssembly.GetTypes().Where(t => t.Name == className).ToList();
        types.Should().NotBeEmpty($"config class {className} must still exist");
        types.SelectMany(JsonPropertyNames).Should().Contain(jsonName,
            $"{className}.{jsonName} is read from existing configs and must not be renamed or removed");
    }

    // DynFusionJoinMap as released in v3.0.0 (offsets from joinStart).
    [Theory]
    [InlineData("DeviceName", 1, "Serial", "ToSIMPL")]
    [InlineData("Online", 1, "Digital", "ToSIMPL")]
    [InlineData("SystemPowerOn", 3, "Digital", "ToFromSIMPL")]
    [InlineData("SystemPowerOff", 4, "Digital", "ToSIMPL")]
    [InlineData("DisplayPowerOn", 5, "Digital", "ToFromSIMPL")]
    [InlineData("DisplayPowerOff", 6, "Digital", "ToSIMPL")]
    [InlineData("MsgBroadcastEnabled", 21, "Digital", "FromSIMPL")]
    [InlineData("AuthenticationSucceeded", 30, "Digital", "ToSIMPL")]
    [InlineData("AuthenticationFailed", 31, "Digital", "ToSIMPL")]
    [InlineData("DisplayUsage", 2, "Analog", "FromSIMPL")]
    [InlineData("BoradcasetMsgType", 22, "Analog", "ToSIMPL")]
    [InlineData("HelpMsg", 1, "Serial", "ToFromSIMPL")]
    [InlineData("ErrorMsg", 2, "Serial", "FromSIMPL")]
    [InlineData("LogText", 3, "Serial", "FromSIMPL")]
    [InlineData("DeviceUsage", 5, "Serial", "FromSIMPL")]
    [InlineData("TextMessage", 6, "Serial", "ToFromSIMPL")]
    [InlineData("BroadcastMsg", 22, "Serial", "ToFromSIMPL")]
    [InlineData("FreeBusyStatus", 23, "Serial", "FromSIMPL")]
    [InlineData("GroupMembership", 31, "Serial", "ToSIMPL")]
    [InlineData("SchedulingQuery", 32, "Serial", "ToFromSIMPL")]
    [InlineData("SchedulingCreate", 33, "Serial", "ToFromSIMPL")]
    [InlineData("SchedulingRemove", 34, "Serial", "ToFromSIMPL")]
    [InlineData("TimeClockQuery", 21, "Serial", "ToFromSIMPL")]
    [InlineData("ActionQuery", 35, "Serial", "ToFromSIMPL")]
    [InlineData("RoomConfig", 14, "Serial", "ToFromSIMPL")]
    public void Fixed_Join_Is_Unchanged(string name, int join, string type, string capability)
    {
        var source = File.ReadAllText(Path.Combine(AssemblyFixture.SourceDirectory, "DynFusionJoinMap.cs"));
        var match = Regex.Match(source,
            @"JoinDataComplete\s+" + name + @"\s*=\s*new\s+JoinDataComplete\s*\((?<body>.*?)\)\s*;",
            RegexOptions.Singleline);

        match.Success.Should().BeTrue($"join {name} must still exist");
        var body = match.Groups["body"].Value;
        Regex.Match(body, @"JoinNumber\s*=\s*(\d+)").Groups[1].Value.Should().Be(join.ToString());
        Regex.Match(body, @"eJoinType\.(\w+)").Groups[1].Value.Should().Be(type);
        Regex.Match(body, @"eJoinCapabilities\.(\w+)").Groups[1].Value.Should().Be(capability);
    }

    [Fact]
    public void New_Config_Sections_Are_Optional()
    {
        // Existing configs have no deviceMonitor/systemInfo: the sections must not be required.
        var template = AssemblyFixture.PluginAssembly.GetTypes().Single(t => t.Name == "DynFusionConfigObjectTemplate");

        foreach (var name in new[] { "DeviceMonitor", "SystemInfo" })
        {
            var property = template.GetProperty(name);
            property.Should().NotBeNull();

            var jsonProperty = property!.CustomAttributes.Single(a => a.AttributeType.Name == "JsonPropertyAttribute");
            jsonProperty.NamedArguments.Select(n => n.MemberName).Should().NotContain("Required",
                $"{name} must stay optional so existing configs keep loading");
            property.CustomAttributes.Select(a => a.AttributeType.Name).Should().NotContain("JsonRequiredAttribute");
        }
    }
}
