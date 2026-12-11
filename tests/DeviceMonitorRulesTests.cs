using FluentAssertions;
using Xunit;

namespace PepperDash.Essentials.Plugins.Tests;

/// <summary>
/// Device monitoring rules, checked against DynFusion's behaviour.
/// </summary>
public class DeviceMonitorRulesTests
{
    [Theory]
    [InlineData(30, 10, 30)]   // device timeout wins
    [InlineData(0, 10, 10)]    // then the section default
    [InlineData(0, 0, 180)]    // then DynFusion's 180 seconds
    [InlineData(-5, -1, 180)]
    public void Timeout_Precedence_Matches_DynFusion(int device, int section, int expected)
    {
        DeviceMonitorRules.ResolveTimeoutSeconds(device, section).Should().Be(expected);
    }

    [Theory]
    [InlineData(0u, 1401u, 1401u)]
    [InlineData(1500u, 1401u, 1500u)]
    [InlineData(0u, 0u, 0u)]
    public void Input_Join_Is_InputJoin_Else_JoinNumber(uint inputJoin, uint joinNumber, uint expected)
    {
        DeviceMonitorRules.ResolveInputJoin(inputJoin, joinNumber).Should().Be(expected);
    }

    [Theory]
    [InlineData(0u, 1401u, 1401u)]   // output defaults to the input join
    [InlineData(1601u, 1401u, 1601u)]
    public void Output_Join_Defaults_To_Input_Join(uint outputJoin, uint inputJoin, uint expected)
    {
        DeviceMonitorRules.ResolveOutputJoin(outputJoin, inputJoin).Should().Be(expected);
    }

    [Theory]
    [InlineData(DeviceMonitorStatus.Ok, DeviceMonitorStatus.Warning)]
    [InlineData(DeviceMonitorStatus.Unknown, DeviceMonitorStatus.Warning)]
    [InlineData(DeviceMonitorStatus.Warning, DeviceMonitorStatus.Error)]
    public void First_Expiry_Warns_Second_Errors(DeviceMonitorStatus current, DeviceMonitorStatus expected)
    {
        DeviceMonitorRules.StatusAfterTimeout(current).Should().Be(expected);
    }

    [Fact]
    public void Status_Values_Match_DynFusion_For_SIMPL()
    {
        ((int)DeviceMonitorStatus.Unknown).Should().Be(0);
        ((int)DeviceMonitorStatus.Warning).Should().Be(1);
        ((int)DeviceMonitorStatus.Error).Should().Be(2);
        ((int)DeviceMonitorStatus.Ok).Should().Be(3);
    }

    [Fact]
    public void Room_Ok_When_No_Room_Health_Device_Is_In_Error()
    {
        DeviceMonitorRules.BuildRoomHealthMessage(new[]
        {
            ("Touchpanel A", true, DeviceMonitorStatus.Ok),
            ("Touchpanel A Wireless", false, DeviceMonitorStatus.Error),  // not in room health
            ("DSP", true, DeviceMonitorStatus.Warning),
        }).Should().Be("0:Room OK");
    }

    [Fact]
    public void Room_Error_Lists_Room_Health_Devices_In_Error_In_Order()
    {
        DeviceMonitorRules.BuildRoomHealthMessage(new[]
        {
            ("Touchpanel A", true, DeviceMonitorStatus.Error),
            ("Touchpanel B", false, DeviceMonitorStatus.Error),
            ("DSP", true, DeviceMonitorStatus.Error),
        }).Should().Be("3: Error! Touchpanel A,DSP offline.");
    }

    [Fact]
    public void Room_Ok_With_No_Devices()
    {
        DeviceMonitorRules.BuildRoomHealthMessage(Array.Empty<(string, bool, DeviceMonitorStatus)>())
            .Should().Be(DeviceMonitorRules.RoomOkMessage);
    }
}
