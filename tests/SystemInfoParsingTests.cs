using FluentAssertions;
using Xunit;

namespace PepperDash.Essentials.Plugins.Tests;

/// <summary>
/// Console parsing ported from DynFusion's PdtSystemInfo.
/// </summary>
public class SystemInfoParsingTests
{
    private const string SimplProgComments =
        "Program Boot Directory : \\SIMPL\\app01\r\n" +
        "Program File: KPMG.SLN101.P01-Main_v01.00.05_CP4.smw\r\n" +
        "System Name: KPMG\r\n" +
        "Programmer: PepperDash\r\n" +
        "Compiled On: 12/10/2026 3:24 PM\r\n" +
        "CrestronDB: 220.00.001.00\r\n" +
        "Source Env: SIMPL Windows 4.32.02\r\n";

    private const string SharpProgComments =
        "Program File: PepperDashEssentials.dll\r\n" +
        "Compiler Revision: 3.3.1.0\r\n" +
        "Compiled On: 11/20/2026 10:00 AM\r\n" +
        "Application Name: PepperDash Essentials\r\n" +
        "Program Tool: Visual Studio\r\n";

    [Fact]
    public void Parses_Simpl_Program()
    {
        var info = SystemInfoParsing.ParseProgramInfo(SimplProgComments,
            "Program 1 has been running for 0 days 2 hours 5 minutes\r\n");

        info.Should().NotBeNull();
        info!.Name.Should().Be("KPMG.SLN101.P01-Main_v01.00.05_CP4.smw");
        info.Programmer.Should().Be("PepperDash");
        info.CompileDate.Should().Be("12/10/2026 3:24 PM");
        info.CrestronDb.Should().Be("220.00.001.00");
        info.Environment.Should().Be("SIMPL Windows 4.32.02");
        info.Uptime.Should().Be("0 days 2 hours 5 minutes");
    }

    [Fact]
    public void Parses_SimplSharp_Program_Like_DynFusion()
    {
        var info = SystemInfoParsing.ParseProgramInfo(SharpProgComments, null!);

        info.Should().NotBeNull();
        info!.Name.Should().Be("PepperDashEssentials.dll_v3.3.1.0");
        info.CompileDate.Should().Be("11/20/2026 10:00 AM");
        info.Environment.Should().Be("Visual Studio");
        info.CrestronDb.Should().BeEmpty();
        info.Uptime.Should().BeEmpty();
    }

    [Theory]
    [InlineData("Bad or Incomplete Command")]
    [InlineData("")]
    public void Empty_Slot_Returns_Null(string progComments)
    {
        SystemInfoParsing.ParseProgramInfo(progComments, "").Should().BeNull();
    }

    [Fact]
    public void Missing_Fields_Become_Empty_Not_Exceptions()
    {
        var info = SystemInfoParsing.ParseProgramInfo("Program File: Only.smw\r\n", "garbage");

        info!.Name.Should().Be("Only.smw");
        info.Programmer.Should().BeEmpty();
        info.CrestronDb.Should().BeEmpty();
    }

    [Theory]
    [InlineData("CP4N Cntrl Eng [v2.8000.00090 (Nov 12 2026), #00000000]", "(", ")", "Nov 12 2026")]
    [InlineData("CP4N Cntrl Eng [v2.8000.00090 (Nov 12 2026), #00000000]", "", " ", "CP4N")]
    [InlineData("The system has been running for 3 days\r\n", "for ", "\r", "3 days")]
    [InlineData("no markers here", "(", ")", "")]
    [InlineData("", "(", ")", "")]
    [InlineData("open (but never closed", "(", ")", "but never closed")]
    public void ParseBetween_Matches_DynFusion_And_Never_Throws(string data, string start, string end, string expected)
    {
        SystemInfoParsing.ParseBetween(data, start, end).Should().Be(expected);
    }

    [Theory]
    [InlineData(1, "Name", "P01.Name")]
    [InlineData(10, "Uptime", "P10.Uptime")]
    public void ProgramKey_Format(int slot, string field, string expected)
    {
        SystemInfoParsing.ProgramKey(slot, field).Should().Be(expected);
        SystemInfoParsing.IsProgramKey(expected).Should().BeTrue();
    }

    [Theory]
    [InlineData("Model")]
    [InlineData("PrimaryName")]
    [InlineData("P1.Name")]
    [InlineData(null)]
    public void Processor_Fields_Are_Not_Program_Keys(string? key)
    {
        SystemInfoParsing.IsProgramKey(key!).Should().BeFalse();
    }
}
